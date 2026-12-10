Public Class clsObjetoE

#Region "Declaraciones"
    Private eObjeto_ As Object
    Private eForm_ As Form
    Private PivotesVisibles_ As Boolean
    Private CaracteresCampo_ As Integer
    Private FicheroImagen_ As String
    Private VincularA_ As String
    Private BarCodTexto_ As String
    Private MultiLinea_ As Boolean
    Private ScO As Integer, ScD As Integer
#End Region

#Region "Propiedades"

    Public Property eForm() As Object
        Get
            Return eForm_
        End Get

        Set(vData As Object)
            eForm_ = vData
        End Set
    End Property

    Public Property eObjeto() As Object
        Get
            Return eObjeto_
        End Get

        Set(ByVal vData As Object)
            eObjeto_ = vData
        End Set
    End Property

    Public WriteOnly Property EscalaDestino() As Integer
        Set(ByVal Valor As Integer)
            ScD = Valor
        End Set
    End Property

    Public WriteOnly Property EscalaOrigen() As Integer
        Set(ByVal Valor As Integer)
            ScO = Valor
        End Set
    End Property


#End Region

#Region "Eventos de la Clase"
    Public Sub New()
        ScO = 1 : ScD = 6
    End Sub
#End Region

#Region "Procedimientos"

    Sub sbMueveObjeto(DX As Single, ByVal DY As Single, ByVal X As Single, ByVal Y As Single, Optional ByVal LimAnt As Double = 0, Optional ByVal LimPost As Double = 0, Optional ByVal MoverCon As Object = Nothing)
        Dim DifX As Single, DifY As Single
        ScO = 1
        'DifX = eForm.ScaleX(X - DX, ScO, ScD) : DifY = eForm.ScaleY(Y - DY, ScO, ScD)

        sbMove(eObjeto_, eObjeto.left + DifX, eObjeto_.top + DifY, eObjeto_.width, eObjeto_.height)
        If MoverCon Is Nothing Then Exit Sub

        sbMove(MoverCon, MoverCon.Left + DifX, MoverCon.Top + DifY, MoverCon.width, MoverCon.height)
    End Sub

#End Region

End Class
