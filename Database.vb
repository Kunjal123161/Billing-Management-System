
Imports Microsoft.Data.Sqlite

Module Database

    Private ReadOnly connectionString As String = "Data Source=billing.db"

    Public Sub InitializeDatabase()

        Using connection As New SqliteConnection(connectionString)
            connection.Open()

            Dim query As String =
                "CREATE TABLE IF NOT EXISTS Products (" &
                "ProductID INTEGER PRIMARY KEY AUTOINCREMENT, " &
                "ProductName TEXT NOT NULL, " &
                "Price REAL NOT NULL, Stock INTEGER NOT NULL);"

            Using command As New SqliteCommand(query, connection)
                command.ExecuteNonQuery()
            End Using

            Dim billQuery As String =
                "CREATE TABLE IF NOT EXISTS Bills (" &
                "BillID INTEGER PRIMARY KEY AUTOINCREMENT, " &
                "CustomerName TEXT NOT NULL, " &
                "BillDate TEXT NOT NULL, TotalAmount REAL NOT NULL);"

            Using command As New SqliteCommand(billQuery, connection)
                command.ExecuteNonQuery()
            End Using

            Dim itemQuery As String =
                "CREATE TABLE IF NOT EXISTS BillItems (" &
                "ItemID INTEGER PRIMARY KEY AUTOINCREMENT, " &
                "BillID INTEGER NOT NULL, ProductID INTEGER NOT NULL, " &
                "Quantity INTEGER NOT NULL, Price REAL NOT NULL);"

            Using command As New SqliteCommand(itemQuery, connection)
                command.ExecuteNonQuery()
            End Using
        End Using

    End Sub

    Public Sub AddProduct(product As Product)

        Using connection As New SqliteConnection(connectionString)
            connection.Open()

            Dim query As String =
                "INSERT INTO Products (ProductName, Price, Stock) " &
                "VALUES (@name, @price, @stock)"

            Using command As New SqliteCommand(query, connection)
                command.Parameters.AddWithValue("@name", product.ProductName)
                command.Parameters.AddWithValue("@price", product.Price)
                command.Parameters.AddWithValue("@stock", product.Stock)
                command.ExecuteNonQuery()
            End Using
        End Using

    End Sub

    Public Function GetAllProducts() As List(Of Product)

        Dim products As New List(Of Product)

        Using connection As New SqliteConnection(connectionString)
            connection.Open()

            Dim query As String = "SELECT * FROM Products"

            Using command As New SqliteCommand(query, connection)
                Using reader = command.ExecuteReader()

                    While reader.Read()
                        Dim product As New Product With {
                            .ProductID = Convert.ToInt32(reader("ProductID")),
                            .ProductName = reader("ProductName").ToString(),
                            .Price = Convert.ToDecimal(reader("Price")),
                            .Stock = Convert.ToInt32(reader("Stock"))
                        }

                        products.Add(product)
                    End While

                End Using
            End Using
        End Using

        Return products

    End Function


Public Sub UpdateProduct(product As Product)

    Using connection As New SqliteConnection(connectionString)
        connection.Open()

        Dim query As String =
            "UPDATE Products SET ProductName=@name, Price=@price, Stock=@stock " &
            "WHERE ProductID=@id"

        Using command As New SqliteCommand(query, connection)
            command.Parameters.AddWithValue("@name", product.ProductName)
            command.Parameters.AddWithValue("@price", product.Price)
            command.Parameters.AddWithValue("@stock", product.Stock)
            command.Parameters.AddWithValue("@id", product.ProductID)

            command.ExecuteNonQuery()
        End Using
    End Using

End Sub

Public Sub DeleteProduct(productID As Integer)

    Using connection As New SqliteConnection(connectionString)
        connection.Open()

        Dim query As String = "DELETE FROM Products WHERE ProductID=@id"

        Using command As New SqliteCommand(query, connection)
            command.Parameters.AddWithValue("@id", productID)
            command.ExecuteNonQuery()
        End Using
    End Using

End Sub


Public Function SaveBill(customerName As String,
                         items As List(Of BillItem)) As Integer

    Using connection As New SqliteConnection(connectionString)
        connection.Open()

        Using transaction = connection.BeginTransaction()

            Try
                Dim total As Decimal = items.Sum(Function(item) item.SubTotal)

                Dim billQuery As String =
                    "INSERT INTO Bills (CustomerName, BillDate, TotalAmount) " &
                    "VALUES (@name, @date, @total)"

                Using command As New SqliteCommand(billQuery, connection, transaction)
                    command.Parameters.AddWithValue("@name", customerName)
                    command.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                    command.Parameters.AddWithValue("@total", total)
                    command.ExecuteNonQuery()
                End Using

                Dim billID As Integer

                Using command As New SqliteCommand(
                    "SELECT last_insert_rowid()", connection, transaction)

                    billID = Convert.ToInt32(command.ExecuteScalar())
                End Using

                For Each item In items

                    Dim stockQuery As String =
                        "UPDATE Products SET Stock = Stock - @quantity " &
                        "WHERE ProductID = @id AND Stock >= @quantity"

                    Using command As New SqliteCommand(stockQuery, connection, transaction)
                        command.Parameters.AddWithValue("@quantity", item.Quantity)
                        command.Parameters.AddWithValue("@id", item.ProductID)

                        If command.ExecuteNonQuery() = 0 Then
                            Throw New Exception("Insufficient stock for " & item.ProductName)
                        End If
                    End Using

                    Dim itemQuery As String =
                        "INSERT INTO BillItems (BillID, ProductID, Quantity, Price) " &
                        "VALUES (@billID, @productID, @quantity, @price)"

                    Using command As New SqliteCommand(itemQuery, connection, transaction)
                        command.Parameters.AddWithValue("@billID", billID)
                        command.Parameters.AddWithValue("@productID", item.ProductID)
                        command.Parameters.AddWithValue("@quantity", item.Quantity)
                        command.Parameters.AddWithValue("@price", item.Price)
                        command.ExecuteNonQuery()
                    End Using

                Next

                transaction.Commit()
                Return billID

            Catch
                transaction.Rollback()
                Throw
            End Try

        End Using
    End Using

End Function


Public Sub ViewAllBills()

    Using connection As New SqliteConnection(connectionString)
        connection.Open()

        Dim query As String =
            "SELECT BillID, CustomerName, BillDate, TotalAmount " &
            "FROM Bills ORDER BY BillID DESC"

        Using command As New SqliteCommand(query, connection)
            Using reader = command.ExecuteReader()

                Console.WriteLine()
                Console.WriteLine("========== PREVIOUS BILLS ==========")

                If Not reader.HasRows Then
                    Console.WriteLine("No previous bills found.")
                    Return
                End If

                While reader.Read()

                    Console.WriteLine("--------------------------------")
                    Console.WriteLine("Bill ID: " & reader("BillID").ToString())
                    Console.WriteLine("Customer: " & reader("CustomerName").ToString())
                    Console.WriteLine("Date: " & reader("BillDate").ToString())
                    Console.WriteLine("Total: Rs. " & reader("TotalAmount").ToString())

                End While

            End Using
        End Using
    End Using

End Sub


Public Sub ViewBillDetails(billID As Integer)

    Using connection As New SqliteConnection(connectionString)
        connection.Open()

        Dim query As String =
            "SELECT B.BillID, B.CustomerName, B.BillDate, " &
            "P.ProductName, BI.Quantity, BI.Price, " &
            "(BI.Quantity * BI.Price) AS SubTotal, B.TotalAmount " &
            "FROM Bills B " &
            "INNER JOIN BillItems BI ON B.BillID = BI.BillID " &
            "INNER JOIN Products P ON BI.ProductID = P.ProductID " &
            "WHERE B.BillID = @id"

        Using command As New SqliteCommand(query, connection)
            command.Parameters.AddWithValue("@id", billID)

            Using reader = command.ExecuteReader()

                If Not reader.Read() Then
                    Console.WriteLine("Bill not found.")
                    Return
                End If

                Console.WriteLine()
                Console.WriteLine("========== BILL DETAILS ==========")
                Console.WriteLine("Bill ID: " & reader("BillID").ToString())
                Console.WriteLine("Customer: " & reader("CustomerName").ToString())
                Console.WriteLine("Date: " & reader("BillDate").ToString())
                Console.WriteLine("----------------------------------")

                Do
                    Console.WriteLine(
                        reader("ProductName").ToString() &
                        " | Qty: " & reader("Quantity").ToString() &
                        " | Price: Rs. " & reader("Price").ToString() &
                        " | Subtotal: Rs. " & reader("SubTotal").ToString())
                Loop While reader.Read()

                Console.WriteLine("----------------------------------")
                Console.WriteLine("Total: Rs. " & reader("TotalAmount").ToString())

            End Using
        End Using
    End Using

End Sub


End Module
