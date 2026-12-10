Imports C1.Win.C1FlexGrid

Public Class frmUltimosLeidos_

#Region "Definiciones"

    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

    Dim vMax As Short = 6 'indice maximo del ultimo registro mostrado

    Private Structure strUltimosAlimentados
        Dim Index As Short
        Dim NTag As String
    End Structure
    Private arrUltimosAlimentados() As strUltimosAlimentados

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGIna = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGIna", Me)
        'For Each AlfGIna As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    AddHandler AlfGIna.Enter, AddressOf Me.AlfGIna_Enter
        '    AddHandler AlfGIna.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGina As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    RemoveHandler AlfGina.Enter, AddressOf Me.AlfGIna_Enter
        '    RemoveHandler AlfGina.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cerrar                    
                    vTraspasa = ""
                    Close()



                Case 1 'flecha arriba
                    sbLeer("-")



                Case 2 'flecha abajo                    
                    sbLeer("+")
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

            Select Case vParametro
                Case strParametrosInicio.Alimentacion
                    pnTitulo.Text = "ÚLTIMAS LECTURAS"

                Case strParametrosInicio.Llenado
                    pnTitulo.Text = "ÚLTIMOS LLENADOS"

                Case Else
                    vSalir = True
            End Select

            sbCargarArray()
            sbLeer("")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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

    Private Sub sbLeer(pDireccion As String)
        'pDireccion: ("" = Primeros 6 registros) / (+ = Siguientes 6 registros) / (- = Anteriores 6 registros)
        Dim vIndex As Short = 0

        Try

            Select Case pDireccion
                Case "" 'primeros 6 registros
                    vIndex = 0

                Case "+" 'siguientes 6 registros
                    If arrUltimosAlimentados.Length - 1 <= SDbl(aLbl(vMax).Tag) Then Exit Sub 'no hay más
                    If SDbl(aLbl(vMax).Tag) = 0 Then Exit Sub 'no hay más
                    vIndex = SDbl(aLbl(vMax).Tag) + 1

                Case "-" 'anteriores 6 registros
                    If SDbl(aLbl(0).Tag) = 0 Then Exit Sub
                    vIndex = SDbl(aLbl(0).Tag) - (vMax + 1)
            End Select

            For i As Short = 0 To vMax
                If arrUltimosAlimentados.Length - 1 >= vIndex + i Then
                    aLbl(i).Tag = arrUltimosAlimentados(vIndex + i).Index
                    aLbl(i).Texto = arrUltimosAlimentados(vIndex + i).NTag
                Else
                    aLbl(i).Tag = ""
                    aLbl(i).Texto = ""
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[pDireccion=" & pDireccion & "]")
        End Try

    End Sub

    Private Sub sbCargarArray()
        Dim vSQL As String = ""

        ReDim arrUltimosAlimentados(0)

        With arrUltimosAlimentados(0)
            .Index = 0
            .NTag = ""
        End With

        '---- CREAR FILTRO ------------------------------------------
        Select Case vParametro
            Case strParametrosInicio.Alimentacion
                vSQL = "Select NTag FROM " & lsTablas(iIDAlu).Tabla_Parseada & " where NumeroOF<>'' and OperarioLle='' and OperarioTes='' order by FechaHoraAli DESC"

            Case strParametrosInicio.Llenado
                vSQL = "Select NTag FROM " & lsTablas(iIDAlu).Tabla_Parseada & " where NumeroOF<>'' and OPERARIOLLE<>'' AND OPERARIOTES='' order by FechaHoraAli DESC"

            Case Else
                vSalir = True
                Exit Sub
        End Select
        '------------------------------------------------------------

        Try

            lsTablas(iIDAlu).Lector_Cargar(vSQL)
            Do Until lsTablas(iIDAlu).Lector.Read = False
                If arrUltimosAlimentados(0).NTag <> "" Then ReDim Preserve arrUltimosAlimentados(arrUltimosAlimentados.Length)
                With arrUltimosAlimentados(arrUltimosAlimentados.Length - 1)
                    .Index = arrUltimosAlimentados.Length - 1
                    .NTag = lsTablas(iIDAlu).Lector("NTag")
                End With
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
        End Try

        lsTablas(iIDAlu).Lector_Cerrar()

    End Sub

#End Region

End Class

