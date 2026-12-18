
Public Class BillItem

    Public Property ProductID As Integer
    Public Property ProductName As String
    Public Property Quantity As Integer
    Public Property Price As Decimal

    Public ReadOnly Property SubTotal As Decimal
        Get
            Return Price * Quantity
        End Get
    End Property

End Class
