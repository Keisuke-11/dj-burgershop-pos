Public Class OrderItem
    Public Property OrderItemID As Integer
    Public Property OrderID As Integer
    Public Property ProductName As String
    Public Property Quantity As Integer
    Public Property UnitPrice As Decimal
    Public Property SpecialInstructions As String ' Replacing ItemStatus to match DB
    Public Property Category As String ' Helper property for UI
    Public Property ProductID As Integer
    Public Property PrepTime As Integer ' Helper property for calculation
    ''' <summary>Maximum servings available based on current ingredient stock. 9999 = uncapped.</summary>
    Public Property MaxServings As Integer = 9999
End Class
