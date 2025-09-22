Public Class LAVARROPAS
    Inherits ELECTRO
    Private Capacidad As Double
    Private Consumo As Integer

    Public Property Capacidadd As Double
        Get
            Return Capacidad
        End Get
        Set(value As Double)
            If value > 0 Then
                Capacidad = value
            Else
                MsgBox("Error con la capacidad")
            End If

        End Set
    End Property
    Public Property Consumoo As Double
        Get
            Return Consumo
        End Get
        Set(value As Double)
            If value > 0 Then
                Consumo = value
            Else
                MsgBox("Error con el consumo")
            End If

        End Set
    End Property

    Public Sub New()

    End Sub
    Public Sub New(Capacidad As Double, Consumo As Integer, Color As String, Modelo As String, Descripcion As String, Stock As Integer, PrecioDeCompra As Double)
        MyBase.New(Modelo, Descripcion, Stock, PrecioDeCompra)
        Me.Capacidadd = Capacidad
        Me.Consumoo = Consumo


    End Sub

    Public Function PrecioDeVenta(Stock As Integer)
        Dim PrecioVenta As Double
        If (Stock <= 100) Then
            PrecioVenta = Precio + (Precio * 0.3)
            PrecioVenta = PrecioVenta - DescuentoPorConsumo(Consumo)
            Return PrecioVenta
        End If
    End Function
    Public Overrides Function DescuentoPorConsumo(Consumo As Integer) As Double
        Dim PrecioVenta As Double

        If (Consumo > 300) Then
            PrecioVenta = (precio * 0.1)
        End If
        Return PrecioVenta

    End Function
    Public Overrides Sub Sorteo(cant As Integer)

        Dim cont As Integer
        cont = cont + cant
        If (cont >= 20) Then
            MsgBox("Sorteo de " & cant \ 20 & " lavarropas!!!!!")
            Stockk = Stockk - (cant \ 20)

            cont = 0

        End If
    End Sub
End Class
