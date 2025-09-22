Public Class ELECTRO
    Private Modelo As String
    Private Descripcion As String
    Private Stock As Integer
    Private PrecioDeCompra As Double

    Public Property Modeloo As String
        Get
            Return Modelo
        End Get
        Set(value As String)
            Dim Longi As Integer
            Dim aux As Integer

            Longi = Len(value)
            For i = 0 To Longi - 1
                If IsNumeric(value(i)) Then
                    aux = aux + 1
                End If
            Next i
            If aux >= 1 Or value = Nothing Then
                MsgBox("Error con el modelo")
            End If
        End Set
    End Property

    Public Property Descripcionn As String
        Get
            Return Descripcion
        End Get
        Set(value As String)
            Dim Longi As Integer
            Dim aux As Integer

            Longi = Len(value)
            For i = 0 To Longi - 1
                If IsNumeric(value(i)) Then
                    aux = aux + 1
                End If
            Next i
            If aux >= 1 Or value = Nothing Then
                MsgBox("Error con la descripcion")
            End If
        End Set
    End Property

    Public Property Stockk As Integer
        Get
            Return Stock
        End Get
        Set(value As Integer)
            If value >= 0 Then
                Stock = value
            Else
                MsgBox("Error con el stock")
            End If
        End Set
    End Property

    Public Property Precio As Double
        Get
            Return PrecioDeCompra
        End Get
        Set(value As Double)
            If value > 0 Then
                PrecioDeCompra = value
            Else

            End If
        End Set
    End Property
    Public Sub New()

    End Sub



    Public Sub New(Modelo As String, Descripcion As String, Stock As Integer, PrecioDeCompra As Double)
        Me.Modeloo = Modelo
        Me.Descripcionn = Descripcion
        Me.Stockk = Stock
        Me.Precio = PrecioDeCompra

    End Sub
    Public Sub Comprar(Cantidad As Integer, PrecioUnitario As Double)
        Stockk = Stockk + Cantidad
        Precio = PrecioUnitario
    End Sub

    Public Function Vender(Cantidad As Integer)
        If (Cantidad <= Stock) Then
            Stockk = Stockk - Cantidad
            Return True

        Else
            Return False
        End If
    End Function

    Public Function PrecioDeVenta()
        Dim PrecioVenta As Double
        PrecioVenta = Precio + (Precio * 0.2)
        Return PrecioVenta
    End Function
    Public Overridable Function DescuentoPorConsumo(Consumo As Integer) As Double
        Dim PrecioVenta As Double
        MsgBox("Descuento por mayoria a 300 en consumo")
        Return PrecioVenta + PrecioVenta * 0.5
    End Function

    Public Overridable Sub Sorteo(cant As Integer)
        MsgBox("Sortea un electrodomestico si se realizan tantas compras en una sola")
    End Sub
End Class
