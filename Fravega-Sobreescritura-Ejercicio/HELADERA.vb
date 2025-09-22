Imports System.Reflection

Public Class HELADERA
    Inherits ELECTRO
    Private Capacidad As Double
    Private Consumo As Integer
    Private Color As String

    Public Sub New()

    End Sub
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
    Public Property Colorr As String
        Get
            Return Color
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
                MsgBox("Error con el color")
            End If
        End Set
    End Property



    Public Sub New(Capacidad As Double, Consumo As Integer, Color As String, Modelo As String, Descripcion As String, Stock As Integer, PrecioDeCompra As Double)
        MyBase.New(Modelo, Descripcion, Stock, PrecioDeCompra)
        Me.Capacidadd = Capacidad
        Me.Consumoo = Consumo
        Me.Colorr = Color

    End Sub

    Public Function PrecioDeVenta()
        Dim PrecioVenta As Double
        PrecioVenta = Precio + (Precio * 0.4)
        PrecioVenta = PrecioVenta - DescuentoPorConsumo(Consumo)
        Return PrecioVenta
    End Function
    Public Overrides Function DescuentoPorConsumo(Consumo As Integer) As Double

        Dim PrecioVenta As Double
        If (Consumo > 300) Then
            PrecioVenta = (Precio * 0.2)
        End If
        Return PrecioVenta
    End Function
    Public Overrides Sub Sorteo(cant As Integer)


        Dim cont As Integer
        cont = cont + cant
        If (cont >= 30) Then
            MsgBox("Sorteo de " & cant \ 30 & " heladera/s!!!!!")
            Stockk = Stockk - (cant \ 30)

            cont = 0


        End If
    End Sub
End Class
