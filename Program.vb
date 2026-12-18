
Module Program

    Sub Main()

        Database.InitializeDatabase()

        Dim choice As Integer

        Do
            Console.Clear()
            Console.WriteLine("================================")
            Console.WriteLine("     BILLING MANAGEMENT SYSTEM")
            Console.WriteLine("================================")
            Console.WriteLine("1. Add Product")
            Console.WriteLine("2. View Products")
            Console.WriteLine("3. Update Product")
            Console.WriteLine("4. Delete Product")
            Console.WriteLine("5. Generate Customer Bill")
            Console.WriteLine("6. View Previous Bills")
           Console.WriteLine("7. View Individual Bill Details")
           Console.WriteLine("8. Exit")
            Console.WriteLine("================================")
            Console.Write("Enter your choice: ")

            Integer.TryParse(Console.ReadLine(), choice)

           Select Case choice

            Case 1
                 AddNewProduct()

            Case 2
                ViewProducts()

             Case 3
                UpdateExistingProduct()

             Case 4
                DeleteExistingProduct()

             Case 5
                     GenerateBill()

            Case 6
                     Database.ViewAllBills()

            Case 7
                Console.Write("Enter Bill ID: ")
                Dim id As Integer

                If Integer.TryParse(Console.ReadLine(), id) AndAlso id > 0 Then
                    Database.ViewBillDetails(id)
                Else
                    Console.WriteLine("Invalid Bill ID.")
                End If

            Case 8
                Console.WriteLine("Thank you!")
            End Select

            If choice <> 8 Then
                Console.WriteLine()
                Console.WriteLine("Press Enter to continue...")
                Console.ReadLine()
            End If

        Loop Until choice = 8

    End Sub

    Sub AddNewProduct()

        Console.Write("Enter Product Name: ")
        Dim name As String = Console.ReadLine()

        Console.Write("Enter Price: ")
        Dim price As Decimal

        If Not Decimal.TryParse(Console.ReadLine(), price) OrElse price <= 0 Then
            Console.WriteLine("Enter a valid positive price.")
            Return
        End If

        Console.Write("Enter Stock Quantity: ")
        Dim stock As Integer

        If Not Integer.TryParse(Console.ReadLine(), stock) OrElse stock < 0 Then
            Console.WriteLine("Enter a valid stock quantity.")
            Return
        End If

        Dim product As New Product With {
            .ProductName = name,
            .Price = price,
            .Stock = stock
        }

        Database.AddProduct(product)

        Console.WriteLine("Product added successfully!")

    End Sub

    Sub ViewProducts()

        Dim products = Database.GetAllProducts()

        Console.WriteLine()
        Console.WriteLine("========== AVAILABLE PRODUCTS ==========")

        If products.Count = 0 Then
            Console.WriteLine("No products found.")
            Return
        End If

        For Each product In products
            Console.WriteLine(
                "ID: " & product.ProductID &
                " | Name: " & product.ProductName &
                " | Price: Rs. " & product.Price &
                " | Stock: " & product.Stock)
        Next

    End Sub


Sub UpdateExistingProduct()

    Console.Write("Enter Product ID to update: ")
    Dim id As Integer

    If Not Integer.TryParse(Console.ReadLine(), id) OrElse id <= 0 Then
        Console.WriteLine("Invalid Product ID.")
        Return
    End If

    Dim products = Database.GetAllProducts()
    Dim existing = products.Find(Function(p) p.ProductID = id)

    If existing Is Nothing Then
        Console.WriteLine("Product not found.")
        Return
    End If

    Console.Write("Enter New Product Name: ")
    Dim name As String = Console.ReadLine()

    Console.Write("Enter New Price: ")
    Dim price As Decimal

    If Not Decimal.TryParse(Console.ReadLine(), price) OrElse price <= 0 Then
        Console.WriteLine("Invalid price.")
        Return
    End If

    Console.Write("Enter New Stock: ")
    Dim stock As Integer

    If Not Integer.TryParse(Console.ReadLine(), stock) OrElse stock < 0 Then
        Console.WriteLine("Invalid stock.")
        Return
    End If

    Dim product As New Product With {
        .ProductID = id,
        .ProductName = name,
        .Price = price,
        .Stock = stock
    }

    Database.UpdateProduct(product)

    Console.WriteLine("Product updated successfully!")

End Sub


Sub DeleteExistingProduct()

    Console.Write("Enter Product ID to delete: ")
    Dim id As Integer

    If Not Integer.TryParse(Console.ReadLine(), id) OrElse id <= 0 Then
        Console.WriteLine("Invalid Product ID.")
        Return
    End If

    Dim products = Database.GetAllProducts()
    Dim existing = products.Find(Function(p) p.ProductID = id)

    If existing Is Nothing Then
        Console.WriteLine("Product not found.")
        Return
    End If

    Console.Write("Are you sure? (Y/N): ")
    Dim confirmation As String = Console.ReadLine()

    If confirmation IsNot Nothing AndAlso
       confirmation.Trim().ToUpper() = "Y" Then

        Database.DeleteProduct(id)
        Console.WriteLine("Product deleted successfully!")

    Else
        Console.WriteLine("Deletion cancelled.")
    End If

End Sub


Sub GenerateBill()

    Console.WriteLine()
    Console.WriteLine("========== GENERATE CUSTOMER BILL ==========")

    Console.Write("Enter Customer Name: ")
    Dim customerName As String = Console.ReadLine()

    If String.IsNullOrWhiteSpace(customerName) Then
        Console.WriteLine("Customer name cannot be empty.")
        Return
    End If

    Dim items As New List(Of BillItem)
    Dim addMore As String = "Y"

    While addMore.Trim().ToUpper() = "Y"

        ViewProducts()

        Console.WriteLine()
        Console.Write("Enter Product ID: ")

        Dim productID As Integer

        If Not Integer.TryParse(Console.ReadLine(), productID) OrElse productID <= 0 Then
            Console.WriteLine("Invalid Product ID.")
            Continue While
        End If

        Dim products = Database.GetAllProducts()
        Dim selectedProduct = products.Find(Function(p) p.ProductID = productID)

        If selectedProduct Is Nothing Then
            Console.WriteLine("Product not found.")
            Continue While
        End If

        Console.Write("Enter Quantity: ")
        Dim quantity As Integer

        If Not Integer.TryParse(Console.ReadLine(), quantity) OrElse quantity <= 0 Then
            Console.WriteLine("Enter a valid quantity.")
            Continue While
        End If

        Dim alreadyAdded = items.Find(Function(i) i.ProductID = productID)
        Dim previousQuantity As Integer = 0

        If alreadyAdded IsNot Nothing Then
            previousQuantity = alreadyAdded.Quantity
        End If

        If quantity + previousQuantity > selectedProduct.Stock Then
            Console.WriteLine("Insufficient stock.")
            Continue While
        End If

        If alreadyAdded Is Nothing Then

            items.Add(New BillItem With {
                .ProductID = selectedProduct.ProductID,
                .ProductName = selectedProduct.ProductName,
                .Price = selectedProduct.Price,
                .Quantity = quantity
            })

        Else
            alreadyAdded.Quantity += quantity
        End If

        Console.Write("Add another product? (Y/N): ")
        addMore = Console.ReadLine()

        If addMore Is Nothing Then
            addMore = "N"
        End If

    End While

    If items.Count = 0 Then
        Console.WriteLine("No products added. Bill cancelled.")
        Return
    End If

    Console.WriteLine()
    Console.WriteLine("=============== BILL SUMMARY ===============")
    Console.WriteLine("Customer: " & customerName)
    Console.WriteLine("---------------------------------------------")

    For Each item In items
        Console.WriteLine(
            item.ProductName &
            " | Quantity: " & item.Quantity &
            " | Price: Rs. " & item.Price &
            " | Subtotal: Rs. " & item.SubTotal)
    Next

    Dim total As Decimal = items.Sum(Function(i) i.SubTotal)

    Console.WriteLine("---------------------------------------------")
    Console.WriteLine("TOTAL AMOUNT: Rs. " & total)

    Console.Write("Confirm and save bill? (Y/N): ")
    Dim confirm As String = Console.ReadLine()

    If confirm IsNot Nothing AndAlso confirm.Trim().ToUpper() = "Y" Then

        Try
            Dim billID As Integer = Database.SaveBill(customerName, items)

            Console.WriteLine("Bill saved successfully!")
            Console.WriteLine("Bill ID: " & billID)

        Catch ex As Exception
            Console.WriteLine("Unable to save bill: " & ex.Message)
        End Try

    Else
        Console.WriteLine("Bill cancelled.")
    End If

End Sub


End Module
