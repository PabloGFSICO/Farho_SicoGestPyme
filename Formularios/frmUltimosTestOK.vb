Imports C1.Win.C1FlexGrid

Public Class frmUltimosTestOK

#Region "Definiciones"

    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

    Dim aLbCol1 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 1
    Dim aLbCol2 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 2
    Dim aLbCol3 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 3
    'Dim aLbCol4 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 4

    Dim vMax As Short = 5 'indice maximo del ultimo registro mostrado

    Structure strUltimosTestOK
        Dim Index As Short
        Dim Tag As String
        Dim NEmisor As String
        Dim NCarenado As String
    End Structure
    Public arrUltimos() As strUltimosTestOK

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aLbCol1 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol1", Me)
        For Each lbCol1 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol1
            AddHandler lbCol1.Click, AddressOf Me.LbCol1_Click
        Next

        aLbCol2 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol2", Me)
        For Each lbCol2 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol2
            AddHandler lbCol2.Click, AddressOf Me.LbCol2_Click
        Next

        aLbCol3 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol3", Me)
        For Each lbCol3 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol3
            AddHandler lbCol3.Click, AddressOf Me.LbCol3_Click
        Next

        'aLbCol4 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol4", Me)
        'For Each lbCol4 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol4
        '    AddHandler lbCol4.Click, AddressOf Me.LbCol4_Click
        'Next

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()

        For Each lbCol1 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol1
            RemoveHandler lbCol1.Click, AddressOf Me.LbCol1_Click
        Next

        For Each lbCol2 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol2
            RemoveHandler lbCol2.Click, AddressOf Me.LbCol2_Click
        Next

        For Each lbCol3 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol3
            RemoveHandler lbCol3.Click, AddressOf Me.LbCol3_Click
        Next

        'For Each lbCol4 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol4
        '    RemoveHandler lbCol4.Click, AddressOf Me.LbCol4_Click
        'Next

    End Sub

#End Region

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cancelar
                    sbCerrar()



                Case 1 'flecha arriba
                    sbLeerUltimosTest("-")



                Case 2 'flecha abajo                    
                    sbLeerUltimosTest("+")
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vIndice=" & vIndice & "]")
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            sbCargarArrayUltimosTest()
            sbLeerUltimosTest("")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles MyBase.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region


#Region "Label Ordenes"

    Private Sub LbCol1_Click(sender As Object, e As EventArgs)
        'COLUMNA 1

        vIndice = aLbCol1.Index(sender)

    End Sub

    Private Sub LbCol2_Click(sender As Object, e As EventArgs)
        'COLUMNA 2

        vIndice = aLbCol2.Index(sender)

    End Sub

    Private Sub LbCol3_Click(sender As Object, e As EventArgs)
        'COLUMNA 3

        vIndice = aLbCol3.Index(sender)

    End Sub

#End Region

    '==================================================================================================================


#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbLeerUltimosTest(pDireccion As String)
        'pDireccion: ("" = Primeros 6 registros) / (+ = Siguientes 6 registros) / (- = Anteriores 6 registros)
        Dim vIndex As Short = 0

        Try

            Select Case pDireccion
                Case "" 'primeros 6 registros
                    vIndex = 0



                Case "+" 'siguientes 6 registros
                    If arrUltimos.Length - 1 <= SDbl(aLbCol1(vMax).Tag) Then Exit Sub 'no hay más
                    If SDbl(aLbCol1(vMax).Tag) = 0 Then Exit Sub 'no hay más
                    vIndex = SDbl(aLbCol1(vMax).Tag) + 1



                Case "-" 'anteriores 6 registros
                    If SDbl(aLbCol1(0).Tag) = 0 Then Exit Sub
                    vIndex = SDbl(aLbCol1(0).Tag) - (vMax + 1)
            End Select



            For i As Short = 0 To vMax
                If arrUltimos.Length - 1 >= vIndex + i Then
                    aLbCol1(i).Tag = arrUltimos(vIndex + i).Index.ToString
                    aLbCol1(i).Texto = arrUltimos(vIndex + i).Tag   'columna 1
                    aLbCol2(i).Texto = arrUltimos(vIndex + i).NEmisor   'columna 2
                    aLbCol3(i).Texto = arrUltimos(vIndex + i).NCarenado    'columna 3                    
                Else
                    aLbCol1(i).Tag = ""
                    aLbCol1(i).Texto = ""
                    aLbCol2(i).Texto = ""
                    aLbCol3(i).Texto = ""
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[pDireccion=" & pDireccion & "]")
        End Try

    End Sub


    Private Sub sbCerrar()

        vTraspasa = ""
        Me.Close()

    End Sub

    Private Sub sbCargarArrayUltimosTest()
        Dim vSQL As String = ""

        ReDim arrUltimos(0)

        With arrUltimos(0)
            .Index = 0
            .Tag = ""
            .NEmisor = ""
            .NCarenado = ""
        End With

        Try

            vSQL = "Select NTag,Nserie_Emisor,NSerie_Carenado FROM " & lsTablas(iIDAlu).Tabla_Parseada & " WHERE len(FechaHoraTest)=14 order by FechaHoraTest DESC"

            lsTablas(iIDAlu).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iIDAlu).Lector) = False Then
                Do Until lsTablas(iIDAlu).Lector.Read = False
                    If arrUltimos(0).Tag <> "" Then ReDim Preserve arrUltimos(arrUltimos.Length)
                    With arrUltimos(arrUltimos.Length - 1)
                        .Index = arrUltimos.Length - 1
                        .Tag = lsTablas(iIDAlu).Lector("NTag")
                        .NEmisor = lsTablas(iIDAlu).Lector("NSerie_Emisor")
                        .NCarenado = lsTablas(iIDAlu).Lector("NSerie_Carenado")
                    End With
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        If IsNothing(lsTablas(iIDAlu).Lector) = False Then
            lsTablas(iIDAlu).Lector_Cerrar()
        End If

    End Sub

#End Region

End Class

