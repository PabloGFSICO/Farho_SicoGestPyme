Public Class frmAccesoUsuarios


#Region "Definiciones"
    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim aAlfGS As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aBtnGrid As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '************************************************

    Private CGrid As New SicoClasesNET2013.clsGrid()
    Private CGrid1 As New SicoClasesNET2013.clsGrid()
    Private CGrid2 As New SicoClasesNET2013.clsGrid()
    Private CGSim As New SicoClasesNET2013.clsGrid()

    Dim Pone As String = "2"
    Dim LineaMenu As String(,)    
    Dim VanocursoAcceosos As String = ""
    Dim vGridConfigurada As Boolean = False
    Dim vVarialbleDocumentos As String

#End Region



#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
            AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        Next

        aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
            RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        Next

        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next
    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()

                Case Keys.PageDown
                    sbSiguiente()
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Try

            If vIndice = 3 Then 'email
                sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)
            End If

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Try
            If Me.Tag = "CERRAR" Then Exit Sub 'Porque si se cierra el formulario en la X vuelve a pasar por aquí

            Select Case aAlf.Index(sender)
                Case 0
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    If lsTablas(iAcc).GetEqual("CodUsuario='" & aAlf(vIndice).Text & "'") = True Then
                        sbLeer()
                    Else
                        aAlf(vIndice).Tag = "NO"
                        'aBtn(15).Visible = False 'Config correo

                        sbCargaClaves(lsTablas(iCBus), aAlf(vIndice).Text) 'cargar claves de busqueda
                        sbCargaGridClaves() 'cargar grid de claves de busqueda
                        sbLeerConfigGrid(aAlf(vIndice).Text) 'Leer configuración de Grid        

                        ListaMenus.SelectedIndex = 0
                        sbCargaGridMenus()
                        sbCargaGridImpresoras() 'Cargar Impresoras del usuario            
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter
        On Error GoTo HayError
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                If Me.Tag = "CERRAR" Then Exit Sub
                sbPoneBlancos(True)
        End Select

        Exit Sub
HayError:
        sbOnERROR(Name, "[Alf=" & aAlf.Index(sender) & "]")
    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)

        'if fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



#Region "AlfGS"

    Private Sub AlfGS_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        vIndice = aAlfGS.Index(sender)
    End Sub

#End Region



#Region "BtnGrid"

    Private Sub BtnGrid_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGrid.Index(sender)

        Try

            Select Case vIndice
                Case 0 'inicio
                    ScrollVertical.Value = 1

                Case 1 'fin
                    ScrollVertical.Value = ScrollVertical.Maximum

                Case 2 'RePag
                    CGSim.LineaAtras()

                Case 3 'AvPag
                    CGSim.LineaAlante()

                Case 4 'Insert
                    CGSim.BotonInsertarLinea(1)

                Case 5 'Sup
                    CGSim.BotonSuprimirLinea()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles obar.SICOBoton_OnClick
        On Error GoTo HayError

        Select Case obar.SelectedIndex
            Case 0 'GUARDAR                   
                sbGrabar()
                Exit Select

            Case 1 'BORRAR
                sbBorrar()
                Exit Select

            Case 2 'PRIMERO                
                sbPrimero()
                Exit Select

            Case 3 'ANTERIOR                
                sbAnterior()
                Exit Select

            Case 4 'SIGUIENTE                
                sbSiguiente()
                Exit Select

            Case 5 'ULTIMO                
                sbUltimo()
                Exit Select

            Case 6 'SALIR                                
                Close()
                Exit Select
        End Select

        Exit Sub
HayError:
        sbOnERROR(Name, "Opcion=" & obar.SelectedIndex & "]")
    End Sub

#End Region



#Region "Botones"

    Private Sub frmAccesoUsuarios_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick
        Dim vSelecColor As New ColorDialog

        If ListaMenus.SelectedItems.Count < 0 Then Exit Sub
        Try
            Select Case aBtn.Index(sender)
                Case 0 'marcar todo
                    For i As Integer = 1 To TablaListado.Rows - 1
                        If Trim(LineaMenu(ListaMenus.SelectedIndex, i - 1)) = "" Then Exit For
                        If Trim(CGrid.Text(i, 1)) <> "" Then CGrid.Text(i, 1) = "1" : Mid(LineaMenu(ListaMenus.SelectedIndex, i - 1), 3, 1) = CGrid.Text(i, 1)
                        If Trim(CGrid.Text(i, 2)) <> "" Then CGrid.Text(i, 2) = "1" : Mid(LineaMenu(ListaMenus.SelectedIndex, i - 1), 4, 1) = CGrid.Text(i, 2)
                        If Trim(CGrid.Text(i, 3)) <> "" Then CGrid.Text(i, 3) = "1" : Mid(LineaMenu(ListaMenus.SelectedIndex, i - 1), 5, 1) = CGrid.Text(i, 3)
                    Next i



                Case 1 'desmarcar todo
                    For i As Integer = 1 To TablaListado.Rows - 1
                        If Trim(LineaMenu(ListaMenus.SelectedIndex, i - 1)) = "" Then Exit For
                        If Trim(CGrid.Text(i, 1)) <> "" Then CGrid.Text(i, 1) = "0" : Mid(LineaMenu(ListaMenus.SelectedIndex, i - 1), 3, 1) = CGrid.Text(i, 1)
                        If Trim(CGrid.Text(i, 2)) <> "" Then CGrid.Text(i, 2) = "0" : Mid(LineaMenu(ListaMenus.SelectedIndex, i - 1), 4, 1) = CGrid.Text(i, 2)
                        If Trim(CGrid.Text(i, 3)) <> "" Then CGrid.Text(i, 3) = "0" : Mid(LineaMenu(ListaMenus.SelectedIndex, i - 1), 5, 1) = CGrid.Text(i, 3)
                    Next i



                Case 2 'Color fondo pantalla
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorPantalla.Color_Solido = vSelecColor.Color
                    End If



                Case 3 'Color pautado
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorPautado.Color_Solido = vSelecColor.Color
                    End If



                Case 4 'Vista Previa Configuración Informes
                    sbSimulacionConfigInformes()



                Case 5 'Color de Fondo cabecera
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorFondoCab.Color_Solido = vSelecColor.Color
                    End If



                Case 6 'Color de Letra cabecera
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorLetraCab.Color_Solido = vSelecColor.Color
                    End If



                Case 7 'Color de fondo de columna fija
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorFondoCol.Color_Solido = vSelecColor.Color
                    End If



                Case 8 'Color de letra de columna fija
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorLetraCol.Color_Solido = vSelecColor.Color
                    End If



                Case 9 'Color de fondo lineas pares
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorFondoPar.Color_Solido = vSelecColor.Color
                    End If



                Case 10 'Color de letra grid
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorLetra.Color_Solido = vSelecColor.Color
                    End If



                Case 11 'Color de fondo lineas impares
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorFondoImp.Color_Solido = vSelecColor.Color
                    End If



                Case 12 'Color de fondo linea actual
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorFondoAct.Color_Solido = vSelecColor.Color
                    End If



                Case 13 'Color de letra linea actual
                    If vSelecColor.ShowDialog() = Windows.Forms.DialogResult.OK Then
                        pnColorLetraAct.Color_Solido = vSelecColor.Color
                    End If



                Case 14 'Vista Previa simulación Grid
                    sbConfiguraTitulosGridSimulacion()



                Case 15 'Configurar correo
                    If aAlf(3).Text.Trim = "" Then
                        MsgBox("Introducir 'E-mail'.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    If aAlf(3).ForeColorTexto = Color.Red Then
                        MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    vTraspasa = aAlf(0).Tag
                    vTraspasa1 = aAlf(3).Text.Trim

                    AbreForm(frmConfigEmail, True)
                    frmConfigEmail.Dispose()
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region



#Region "Check"

    Private Sub Me_aChk_SicoCheck_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.aChk_SicoCheck_KeyDown

        Select Case aChk.Index(sender)
            Case 0 'Supervisor
                If e.KeyCode = 13 Then
                    tab.Enabled = True
                    ListaMenus.Focus()
                End If
        End Select

    End Sub

    Private Sub Me_aChk_SicoCheck_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        vIndice = aChk.Index(sender)

        ' If fnCamposObligatoriosOK(Me, aChk(vIndice).hWnd, aChk(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            '---- Leer la configuración del correo del usuario activo -----------
            If lsTablas(iAcc).GetEqual("CodUsuario='" & vCodOper & "'") = True Then
                vCorreo.Email = lsTablas(iAcc).Fila("Email").ToString
                vCorreo.UsuarioCorreo = lsTablas(iAcc).Fila("UsuarioCorreo").ToString
                vCorreo.ClaveCorreo = fnDesEncriptar(lsTablas(iAcc).Fila("ClaveCorreo").ToString)
            End If
            '--------------------------------------------------------------------

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

            sbCerrarTablas(Me)


            CGrid = Nothing
            CGrid1 = Nothing
            CGrid2 = Nothing
            CGSim = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try            

            Me.UsarArrysControles = True
            Me.InicializarArraysControles()

            sbConfigurar_ArraysCtrl()

            sbConfiguraTitulosGrid()
            sbConfigurarPantalla()
            sbCargaTablas(LineaMenu, ListaMenus, True)

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGridSimulacion()

            sbCarga_Centros_Reparaciones(Centro)
            If Centro.Items.Count > 0 Then Centro.SelectedIndex = 0

            VanocursoAcceosos = ""

            CentraForm()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

    End Sub

#End Region



#Region "Grid Claves"

    Private Sub GridClaves_CellButtonClick(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RowColEventArgs) Handles GridClaves.CellButtonClick

        Try
            sbMostrarSeleccionClaves(e.Row)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridClaves_KeyPressEdit(sender As Object, e As C1.Win.C1FlexGrid.KeyPressEditEventArgs) Handles GridClaves.KeyPressEdit
        e.Handled = True
        GridClaves.Col = 1
    End Sub

    Private Sub GridClaves_DoubleClick(sender As Object, e As System.EventArgs) Handles GridClaves.DoubleClick

        GridClaves.Col = 1

        Try
            If GridClaves.Col = 1 Then sbMostrarSeleccionClaves(GridClaves.Row)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "GridImpresoras"

    Private Sub GridImpresoras_BeforeEdit(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RowColEventArgs) Handles GridImpresoras.BeforeEdit

        If e.Col <> 1 AndAlso e.Col <> 3 Then
            e.Cancel = True
        End If

        If e.Col = 3 Then
            GridImpresoras.EditSelLength = 2
        End If

    End Sub

    Private Sub GridImpresoras_CellButtonClick(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RowColEventArgs) Handles GridImpresoras.CellButtonClick

        PanelImpresoras.Texto_SimilForm = "Impresora para " & CGrid1.Text(e.Row, 0)
        sbCargaListaImpresoras()
        PanelImpresoras.Visible = True
        PanelImpresoras.BringToFront()        

    End Sub

    Private Sub GridImpresoras_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridImpresoras.DoubleClick
        Try
            If String.IsNullOrEmpty(aAlf(0).Text) Then
                aAlf(0).Focus()
                Exit Sub
            End If

            If GridImpresoras.Col < 1 Then Exit Sub

            If CGrid1.Text(GridImpresoras.Row, GridImpresoras.Col).ToString().ToString().Equals("0") OrElse CGrid1.Text(GridImpresoras.Row, GridImpresoras.Col).ToString().Equals("1") Then
                CGrid1.Text(GridImpresoras.Row, GridImpresoras.Col) = (If(CGrid1.Text(GridImpresoras.Row, GridImpresoras.Col).ToString().Equals("0"), "1", "0"))
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridImpresoras_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles GridImpresoras.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If (GridImpresoras.Row + 1) <= (GridImpresoras.Rows - 1) Then
                    GridImpresoras.Row += 1
                End If
                Exit Select
        End Select
    End Sub

    Private Sub GridImpresoras_KeyDownEdit(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.KeyEditEventArgs) Handles GridImpresoras.KeyDownEdit
        Select Case e.KeyCode
            Case Keys.Enter
                If (GridImpresoras.Row + 1) <= (GridImpresoras.Rows - 1) Then
                    GridImpresoras.Row += 1
                End If
                Exit Select
        End Select
    End Sub

#End Region



#Region "ListImpresoras"

    Private Sub ListImpresoras_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListImpresoras.DoubleClick
        If ListImpresoras.SelectedIndex < 0 Then Exit Sub

        If ListImpresoras.SelectedIndex = 0 Then
            CGrid1.Text(GridImpresoras.Row, 1) = ""
        Else
            CGrid1.Text(GridImpresoras.Row, 1) = ListImpresoras.SelectedItem.ToString()
        End If

        PanelImpresoras.Visible = False
        PanelImpresoras.SendToBack()
    End Sub

#End Region



#Region "ListaMenus"

    Private Sub ListaMenus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListaMenus.SelectedIndexChanged
        Try
            sbCargaGridMenus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

#End Region



#Region "lstClave"

    Private Sub lstClave_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstClave.DoubleClick
        If lstClave.SelectedIndex < 0 Then Exit Sub

        Try
            CGrid2.Text(GridClaves.Row, 1) = lstClave.SelectedItem.ToString()

            PanelClave.Visible = False
            PanelClave.SendToBack()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try


    End Sub

#End Region



#Region "PanelClave"

    Private Sub PanelClave_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PanelClave.Boton_OnClick
        PanelClave.Visible = False
        PanelClave.SendToBack()
    End Sub

#End Region



#Region "PanelImpresoras"

    Private Sub PanelImpresoras_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PanelImpresoras.Boton_OnClick
        PanelImpresoras.Visible = False
        PanelImpresoras.SendToBack()
    End Sub

#End Region



#Region "ScrollVertical"

    Private Sub ScrollVertical_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ScrollVertical.ValueChanged
        CGSim.MueveScroll()
    End Sub

    Private Sub ScrollVertical_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles ScrollVertical.Scroll
        ScrollVertical_ValueChanged(sender, e)
    End Sub

#End Region



#Region "Tab"

    Private Sub tab_Click(sender As Object, e As System.EventArgs) Handles tab.Click

        '---- Configurar la Grid Simulación -----------------------
        '(Se pone aquí para no relentizar la lectura)
        If vGridConfigurada = True Then Exit Sub
        vGridConfigurada = True
        sbConfiguraTitulosGridSimulacion()
        '----------------------------------------------------------

    End Sub

#End Region



#Region "TablaListado"

    Private Sub TablaListado_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TablaListado.Click
        If String.IsNullOrEmpty(aAlf(0).Text) Then
            aAlf(0).Focus()
            Exit Sub
        End If

        If TablaListado.Col < 1 Then Exit Sub
        Try
            If CGrid.Text(TablaListado.Row, TablaListado.Col).ToString().ToString().Equals("0") OrElse CGrid.Text(TablaListado.Row, TablaListado.Col).ToString().Equals("1") Then
                CGrid.Text(TablaListado.Row, TablaListado.Col) = IIf(CGrid.Text(TablaListado.Row, TablaListado.Col).ToString().Equals("0"), "1", "0")
                LineaMenu(ListaMenus.SelectedIndex, TablaListado.Row - 1) = LineaMenu(ListaMenus.SelectedIndex, TablaListado.Row - 1).Substring(0, 2) + CGrid.Text(TablaListado.Row, 1).ToString() + CGrid.Text(TablaListado.Row, 2).ToString() + CGrid.Text(TablaListado.Row, 3).ToString() + LineaMenu(ListaMenus.SelectedIndex, TablaListado.Row - 1).Substring(5)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

#End Region



    '=================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try


            fnAbrirTablas = True

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbAnterior()
        Try
            If lsTablas(iAcc).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iAcc).MoveLast()
            Else
                lsTablas(iAcc).MovePrevious()
            End If

            If lsTablas(iAcc).Status <> 0 And lsTablas(iAcc).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcc), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try


    End Sub

    Private Sub sbBorrar()
        If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub
        Try
            If aAlf(0).Text = vCodOper Then
                MsgBox("¡¡No puede eliminar al usuario activo!!", MsgBoxStyle.Information, Me.Text)
                aAlf(1).Focus()
                Exit Sub
            End If

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iAcc).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iAcc).Delete()
            lsTablas(iAcc).MoveFrist()

            If lsTablas(iAcc).Status <> 0 Then
                sbERRORES(lsTablas(iAcc), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                '---- Eliminar impresoras del usuario ------------------------------------------
                lsTablas(iCImp).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCImp).Tabla & " WHERE Usuario='" & aAlf(0).Text & "'")
                '-------------------------------------------------------------------------------

                '---- Eliminar claves de busquedas del usuario ---------------------------------
                lsTablas(iCBus).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCBus).Tabla & " WHERE Usuario='" & aAlf(0).Text & "'")
                '-------------------------------------------------------------------------------

                '---- Eliminar Configuracion de Grid del usuario -------------------------------
                lsTablas(iCGrid).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCGrid).Tabla & " WHERE Usuario='" & aAlf(0).Text & "'")
                '------------------------------------------------------------------------------- 

                '---- Eliminar configuracion de informes ---------------------------------------
                lsTablas(iCInf).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCInf).Tabla & " WHERE Usuario='" & aAlf(0).Text & "'")
                '-------------------------------------------------------------------------------

                sbGrabarAccionUsuario(Name, "Usuario eliminado", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub sbCargaFuentes()
        Try
            aCbo(0).Items.Clear()
            aCbo(1).Items.Clear()
            aCbo(2).Items.Clear()

            For Each FuentesSistema As FontFamily In System.Drawing.FontFamily.Families
                aCbo(0).Items.Add(FuentesSistema.Name)
            Next

            aCbo(0).SelectedItem = "Arial"

            'Tipo Cabecera Informes
            aCbo(1).Items.Add("Normal")
            aCbo(1).Items.Add("Encuadrado")
            aCbo(1).Items.Add("Sombreado")
            aCbo(1).SelectedIndex = 0

            'Tipo Detalle Informes
            aCbo(2).Items.Add("Normal")
            aCbo(2).Items.Add("Rayado Horizontal")
            aCbo(2).Items.Add("Encuadrado")
            aCbo(2).Items.Add("Pautado")
            aCbo(2).SelectedIndex = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub sbCargaGridClaves()
        Try
            Dim Gridarray As String() = New String(3) {}
            Dim indi As Integer = 0
            Dim posi As Integer = 0
            Dim posi1 As Integer = 0

            CGrid2.Borra_Grid()

            'Claves
            For i As Integer = 0 To UBound(tbClave, 2)
                If String.IsNullOrEmpty(tbClave(0, 0)) Then Exit For

                Gridarray(0) = tbClave(0, i) 'Nombre de la tabla
                Gridarray(1) = tbClave(1, i) 'Nombre de la clave
                Gridarray(2) = tbClave(5, i) 'Claves            

                indi += 1
                CGrid2.CargaLineas(Gridarray, indi)
            Next i

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbCargaListaImpresoras()
        Dim tbImpresoras = New SicontrolesWindowsNET.Impresion.SICOPrinter
        Try
            ListImpresoras.Items.Clear()

            ListImpresoras.Items.Add("...Eliminar Impresora...")

            tbImpresoras.Impresoras.Sort()

            For i As Integer = 0 To tbImpresoras.Impresoras.Count - 1
                ' Mod 06/05/2017. Porque si se pone una impresora de red a un documento
                'If tbImpresoras.Impresoras(i).ToString.StartsWith("\\") Then
                ' Continue For
                ' End If

                If tbImpresoras.Impresoras(i).ToString.StartsWith("\\") Then
                    Dim iposi As Integer = 0
                    iposi = InStr(3, tbImpresoras.Impresoras(i).ToString, "\")

                    ListImpresoras.Items.Add(tbImpresoras.Impresoras(i).ToString.Substring(iposi))
                    Continue For
                End If

                ListImpresoras.Items.Add(tbImpresoras.Impresoras(i).ToString())

            Next i

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub sbCargaGridMenus()
        Dim Gridarray As String() = New String() {"", "", "", ""}
        Try
            CGrid.Borra_Grid()

            If ListaMenus.SelectedIndex < 0 Then
                Return
            End If

            'Clases.Accesos.CargaTablas(ref LineasMenus, ref ListaMenus, true);

            For i As Integer = 0 To UBound(LineaMenu, 2)
                If String.IsNullOrEmpty(LineaMenu(ListaMenus.SelectedIndex, i)) Then Exit For

                Gridarray(0) = LineaMenu(ListaMenus.SelectedIndex, i).ToString().Substring(5)
                If LineaMenu(ListaMenus.SelectedIndex, i)(2) = "A" OrElse LineaMenu(ListaMenus.SelectedIndex, i)(2) = "*" Then 'ACCESO                
                    LineaMenu(ListaMenus.SelectedIndex, i) = LineaMenu(ListaMenus.SelectedIndex, i).Substring(0, 2) + "0" + LineaMenu(ListaMenus.SelectedIndex, i).Substring(3)
                    Gridarray(1) = "0"
                Else
                    Gridarray(1) = LineaMenu(ListaMenus.SelectedIndex, i)(2).ToString()
                End If
                '
                If LineaMenu(ListaMenus.SelectedIndex, i)(3) = "M" OrElse LineaMenu(ListaMenus.SelectedIndex, i)(3) = "*" Then 'Modificacion                
                    LineaMenu(ListaMenus.SelectedIndex, i) = LineaMenu(ListaMenus.SelectedIndex, i).Substring(0, 3) + "0" + LineaMenu(ListaMenus.SelectedIndex, i).Substring(4)
                    Gridarray(2) = "0"
                Else
                    Gridarray(2) = LineaMenu(ListaMenus.SelectedIndex, i)(3).ToString()
                End If
                '
                If LineaMenu(ListaMenus.SelectedIndex, i)(4) = "B" OrElse LineaMenu(ListaMenus.SelectedIndex, i)(4) = "*" Then 'BORRADO                
                    LineaMenu(ListaMenus.SelectedIndex, i) = LineaMenu(ListaMenus.SelectedIndex, i).Substring(0, 4) + "0" + LineaMenu(ListaMenus.SelectedIndex, i).Substring(5)
                    Gridarray(3) = "0"
                Else
                    Gridarray(3) = LineaMenu(ListaMenus.SelectedIndex, i)(4).ToString()
                End If

                CGrid.CargaLineas(Gridarray, i + 1)
            Next i

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbCargaGridImpresoras()        
        Dim indi As Integer = 0
        Dim Gridarray As String() = New String(4) {}
        Dim _LineaMenu As String(,)

        ReDim _LineaMenu(0, 0)

        Try
            sbCargaTablas(_LineaMenu, ListaMenus, False)

            For i As Integer = 0 To UBound(_LineaMenu) - 1
                For j As Integer = 0 To UBound(_LineaMenu, 2) - 1
                    If String.IsNullOrEmpty(_LineaMenu(i, j)) Then Exit For
                    If fnLeft(_LineaMenu(i, j), 1) = "S" Then
                        'LLEVA IMPRESORA                                        
                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & "00"
                        Gridarray(0) = _LineaMenu(i, j).ToString().Substring(6).Trim
                        sbLeeImpresora(Gridarray)
                        indi += 1
                        CGrid1.CargaLineas(Gridarray, indi)
                    End If

                    If fnLeft(_LineaMenu(i, j), 1) = "M" Then   'Listador Maestros y Busqueda Selectiva
                        ' Mod 06/05/2017. Porque si se pone una impresora de red a un documento
                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & "99" ' "00". Si es 00 es el mismo que Albaranes
                        Gridarray(0) = "Listador de Maestros y Búsqueda Selectiva"
                        sbLeeImpresora(Gridarray)
                        indi = indi + 1
                        CGrid1.CargaLineas(Gridarray, indi)

                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & CInt(ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL).ToString.PadLeft(2, "0")
                        Gridarray(0) = "Documentos por E-mail"
                        sbLeeImpresora(Gridarray)
                        indi = indi + 1
                        CGrid1.CargaLineas(Gridarray, indi)

                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & CInt(ID_DOC_IMPRESORA.ID_IMPRESORA_ALBARAN).ToString.PadLeft(2, "0")
                        Gridarray(0) = "Impresora de Albaranes"
                        sbLeeImpresora(Gridarray)
                        indi = indi + 1
                        CGrid1.CargaLineas(Gridarray, indi)

                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & CInt(ID_DOC_IMPRESORA.ID_IMPRESORA_FACTURA).ToString.PadLeft(2, "0")
                        Gridarray(0) = "Impresora de Facturas"
                        sbLeeImpresora(Gridarray)
                        indi = indi + 1
                        CGrid1.CargaLineas(Gridarray, indi)

                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & CInt(ID_DOC_IMPRESORA.ID_IMPRESORA_TICKET).ToString.PadLeft(2, "0")
                        Gridarray(0) = "Impresora de Tickets"
                        sbLeeImpresora(Gridarray)
                        indi = indi + 1
                        CGrid1.CargaLineas(Gridarray, indi)

                        Gridarray(4) = i.ToString.PadLeft(2, "0") & _LineaMenu(i, j).Substring(1, 2) & CInt(ID_DOC_IMPRESORA.ID_IMPRESORA_ETIQUETAS).ToString.PadLeft(2, "0")
                        Gridarray(0) = "Impresora de Etiquetas"
                        sbLeeImpresora(Gridarray)
                        indi = indi + 1
                        CGrid1.CargaLineas(Gridarray, indi)
                    End If

                Next j
            Next i
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfigurarPantalla()
        Try
            PanelImpresoras.Visible = False
            PanelImpresoras.SendToBack()
            PanelClave.Visible = False
            PanelClave.SendToBack()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            '==================================================================================================
            'ACCESOS
            '==================================================================================================
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.Tabla = TablaListado
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna

            CGrid.Titulos = "Descripción| A | M | B "
            CGrid.NumCar = "060001001001"
            CGrid.Alinear = "0222"
            CGrid.AlinearCab = "0222"
            CGrid.TipoCampo = "AAAA"
            CGrid.Decimales = "00000000"
            CGrid.NumLineas = 15
            CGrid.NumCol = 4
            CGrid.ColInvisible = 0

            sbInicializacionGrid(CGrid)

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(0, Nothing)
            CGrid.ListaDeImagenes(1, imageList1)
            CGrid.ListaDeImagenes(2, imageList1)
            CGrid.ListaDeImagenes(3, imageList1)

            TablaListado.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            TablaListado.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionFree '   Bookmar por Linea
            TablaListado.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Light '   No Muestra el foco en la celda
            TablaListado.ScrollBars = ScrollBars.Vertical
            '==================================================================================================



            '==================================================================================================
            'IMPRESORAS 
            '==================================================================================================
            CGrid1.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid1.Tabla = GridImpresoras
            CGrid1.Forma = Me
            CGrid1.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid1.Titulos = "Opción|Impresora Seleccionada|Confirma|Margen|Acceso a Opcion"
            'CGrid1.NumCar = "034030001002"
            CGrid1.NumCar = "045040001002"
            CGrid1.Alinear = "0021"
            CGrid1.AlinearCab = "0022"
            CGrid1.TipoCampo = "AAAN"
            CGrid1.Decimales = "00000000"
            CGrid1.NumLineas = 11
            CGrid1.NumCol = 5
            CGrid1.ColInvisible = 1

            sbInicializacionGrid(CGrid1)

            CGrid1.Config_Grid()

            'CGrid1.ListaDeImagenes(0,Nothing)
            'CGrid1.ListaDeImagenes(1, Nothing)
            CGrid1.ListaDeImagenes(2, imageList1)
            'CGrid1.ListaDeImagenes(3, Nothing)
            'CGrid1.ListaDeImagenes(4, Nothing)
            GridImpresoras.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            GridImpresoras.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionFree 'Bookmar por Linea
            GridImpresoras.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Light 'No Muestra el foco en la celda
            GridImpresoras.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
            GridImpresoras.ScrollBars = ScrollBars.Vertical            
            GridImpresoras.set_ColComboList(1, "...")            
            '==================================================================================================



            '==================================================================================================
            'CLAVES 
            '==================================================================================================
            CGrid2.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid2.Tabla = GridClaves
            CGrid2.Forma = Me
            CGrid2.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid2.Titulos = "Ficheros|Clave Seleccionada|Claves"
            CGrid2.NumCar = "025021"
            CGrid2.Alinear = "00"
            CGrid2.AlinearCab = "00"
            CGrid2.TipoCampo = "AA"
            CGrid2.Decimales = "0000"
            CGrid2.NumLineas = 16
            CGrid2.NumCol = 3
            CGrid2.ColInvisible = 1

            sbInicializacionGrid(CGrid2)

            CGrid2.Config_Grid()

            GridClaves.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            GridClaves.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionFree
            GridClaves.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Light
            GridClaves.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse            
            GridClaves.set_ColComboList(1, "...")
            '==================================================================================================            
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridSimulacion()
        Try
            CGSim.Tabla = Me.GridSimulacion
            CGSim.Boton = Me.picFocoSimul
            CGSim.Forma = Me
            CGSim.Flechas = Me.ScrollVertical
            CGSim.LabelCont = Me.BotoneraGrid
            CGSim.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaConNumero
            CGSim.AnchoColumnaFija = 30
            CGSim.ImagenColumnaFija = Nothing
            CGSim.AlineaImagen = SicoClasesNET2013.clsGrid.Alineaciones.AlineaDerecha
            CGSim.MostrarCeroEnColumnas = ""

            '---- Configurar Colores ----
            CGSim.BackColorCabecera = pnColorFondoCab.Color_Solido
            CGSim.BackColorCapturaEnGrid = pnColorFondoAct.Color_Solido
            CGSim.BackColorColFija = pnColorFondoCol.Color_Solido
            CGSim.ColorLineaImpar = pnColorFondoImp.Color_Solido
            CGSim.ColorLineaPar = pnColorFondoPar.Color_Solido
            CGSim.ForeColorCabecera = pnColorLetraCab.Color_Solido
            CGSim.ForeColorCapturaEnGrid = pnColorLetraAct.Color_Solido
            CGSim.ForeColorColFija = pnColorLetraCol.Color_Solido
            CGSim.ForeColorGrid = pnColorLetra.Color_Solido
            '----------------------------

            If aChk(3).Checked Then
                CGSim.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGSim.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            CGSim.CtrlTexto = aAlfGS

            CGSim.PrimerText = 0
            'CGSim.PrimerNum = 0
            'CGSim.PrimerFecha = 0

            ' Titulos: Cabeceras de la Grid
            CGSim.Titulos = "Col.1|Col.2|Col.3"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            CGSim.NumCar = "121212"
            CGSim.Decimales = "000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            CGSim.Alinear = "201"
            CGSim.AlinearCab = "222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            CGSim.TipoCampo = "AAA"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox

            ' Número de columnas de la Grid. Va desde 0 hasta madj - 1
            CGSim.NumCol = 3
            CGSim.NumLineas = 5 'Nº de lineas de la grid
            CGSim.ColInvisible = 0

            ' Configura la Grid y la Captura de datos
            CGSim.Config_Grid()
            'CGSim.CentrarGrid(SicoGroupBox3)

            '---- Rellenar Grid ----
            CGSim.Borra_Grid()

            ReDim Gridarray(0 To GridSimulacion.Cols - 1)

            For i = 1 To 4
                For j = 1 To GridSimulacion.Cols - 1
                    Gridarray(j) = "Cel." + i.ToString.PadLeft(1, "0") + ", " + j.ToString.PadLeft(1, "0")
                Next j
                CGSim.CargaLineas(Gridarray, ScrollVertical.Maximum)
            Next i
            '-----------------------

            ScrollVertical.Value = ScrollVertical.Maximum

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbGrabar()
        Dim CargaAccesos As String = ""
        Dim Texto As String = ""
        Dim IndiAcceso As Integer = 0
        Dim i As Integer

        Try
            If aAlf(0).Tag = "" Then aAlf(0).Focus() : Exit Sub

            ' If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '---- verificar email -------------
            If aAlf(3).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(3).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iAcc).GetEqual("CodUsuario='" & aAlf(0).Text & "'") = True Then
                    aAlf(0).Tag = lsTablas(iAcc).Fila("Id").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iAcc).AddNew() 'NUEVO
            Else
                lsTablas(iAcc).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iAcc).Fila("CodUsuario") = aAlf(0).Text
            lsTablas(iAcc).Fila("NomUsuario") = aAlf(1).Text
            lsTablas(iAcc).Fila("ClaveAcceso") = fnEncriptar(aAlf(2).Text)
            lsTablas(iAcc).Fila("Email") = aAlf(3).Text
            If aAlf(0).Text = vCodOper Then vCorreo.Email = aAlf(3).Text
            lsTablas(iAcc).Fila("VerRiesgo") = fnGrabarCheck(aChk(5).Checked)
            If aAlf(0).Text = vCodOper Then vConfig.VerRiesgo = aChk(5).Checked
            lsTablas(iAcc).Fila("Supervisor") = fnGrabarCheck(aChk(0).Checked)

            If aOpt(0).Checked = True Then 'Buscar por inicio del campo
                lsTablas(iAcc).Fila("ModoBusqueda") = "I"
                vModoBusqueda = "I"
            Else 'Buscar por cualquier parte del campo
                lsTablas(iAcc).Fila("ModoBusqueda") = "C"
                vModoBusqueda = "C"
            End If

            lsTablas(iAcc).Fila("Año_Curso") = aAlf(4).Text
            lsTablas(iAcc).Fila("Almacen") = fnLeft(aCbo(3).Text, 2)
            lsTablas(iAcc).Fila("Serie") = aCbo(4).Text
            lsTablas(iAcc).Fila("Centro") = Centro.Text

            vVarialbleDocumentos = "|"
            If ChkDocu_00.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "A|"
            If ChkDocu_01.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "B|"
            If ChkDocu_02.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "C|"
            If ChkDocu_03.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "T|"
            If ChkDocu_04.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "D|"
            If ChkDocu_05.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "E|"
            If ChkDocu_06.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "F|"
            If ChkDocu_07.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "R|"
            If ChkDocu_08.Checked = True Then vVarialbleDocumentos = vVarialbleDocumentos + "S|"

            lsTablas(iAcc).Fila("Control_Documentos") = vVarialbleDocumentos

            VanocursoAcceosos = aAlf(4).Text

            '==============================================================================================
            'GRABAR ACCESOS MENUS 
            '==============================================================================================
            For i = 0 To UBound(LineaMenu) - 1
                CargaAccesos = "*".PadLeft(150, "*")
                IndiAcceso = 1

                For j As Integer = 0 To UBound(LineaMenu, 2)
                    If LineaMenu(i, j) = "" Then Exit For

                    IndiAcceso = Convert.ToInt32(LineaMenu(i, j).Substring(0, 2)) - 1
                    Texto = LineaMenu(i, j).Substring(2, 3)
                    Texto = Texto.Replace("0", "N")
                    Texto = Texto.Replace("1", "S")
                    Texto = Texto.Replace("A", "N")
                    Texto = Texto.Replace("M", "N")
                    Texto = Texto.Replace("B", "N")
                    CargaAccesos = CargaAccesos.Substring(0, IndiAcceso * 3) & Texto & CargaAccesos.Substring((IndiAcceso * 3) + 3)
                Next j
                lsTablas(iAcc).Fila("Menu" & i + 1) = CargaAccesos.PadRight(150, "*")

                '---- Actualizar los accesos del usuario en curso -------------------------
                If aAlf(0).Text = vCodOper Then
                    tbAcceso(i) = CargaAccesos.PadRight(150, "*")
                End If
                '--------------------------------------------------------------------------
            Next i

            If aAlf(0).Tag = "NO" Then
                lsTablas(iAcc).Insert()
            Else
                lsTablas(iAcc).Update()
            End If

            If lsTablas(iAcc).Status <> 0 Then
                sbERRORES(lsTablas(iAcc), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Grabación de accesos de usuario: " & aAlf(0).Text, vCodOper)
            End If
            '==============================================================================================



            '==============================================================================================
            'GRABAR IMPRESORAS
            '==============================================================================================
            For i = 1 To GridImpresoras.Rows - 1
                lsTablas(iCImp).GetEqual("Usuario='" & aAlf(0).Text & "' AND Indice='" & (i - 1).ToString.PadLeft(4, "0") & "'")
                If CGrid1.Text(i, 0) <> "" Then
                    If lsTablas(iCImp).Status = 4 Then
                        lsTablas(iCImp).AddNew()
                    End If

                    lsTablas(iCImp).Fila("Indice") = (i - 1).ToString.PadLeft(4, "0")
                    lsTablas(iCImp).Fila("Numero") = CGrid1.Text(i, 4)
                    lsTablas(iCImp).Fila("Opciones") = CGrid1.Text(i, 0)
                    lsTablas(iCImp).Fila("Impresora") = CGrid1.Text(i, 1)
                    lsTablas(iCImp).Fila("Confirmar") = If(CGrid1.Text(i, 2).ToString() = "0", "N", "S")
                    lsTablas(iCImp).Fila("Margen") = If(String.IsNullOrEmpty(CGrid1.Text(i, 3).ToString().Trim()), "0", CGrid1.Text(i, 3))
                    lsTablas(iCImp).Fila("Usuario") = aAlf(0).Text

                    If lsTablas(iCImp).Status = 4 Then
                        lsTablas(iCImp).Insert()
                    Else
                        lsTablas(iCImp).Update()
                    End If

                    If lsTablas(iCImp).Status <> 0 Then
                        sbGrabarSQLlog(lsTablas(iCImp), Me.Name, "[Usuario=" & aAlf(0).Text & "]")
                    End If
                End If
            Next i
            '==============================================================================================



            '==============================================================================================
            'GRABAR CLAVES
            '==============================================================================================
            For i = 1 To GridClaves.Rows - 1
                If i - 1 > UBound(tbClave, 2) Then Exit For
                tbClave(1, i - 1) = CGrid2.Text(i, 1).ToString() 'Campo

                lsTablas(iCBus).GetEqual("Tabla='" & tbClave(0, i - 1).ToString() & "' AND Usuario='" & aAlf(0).Text & "'")

                If lsTablas(iCBus).Status <> 0 And lsTablas(iCBus).Status <> 4 Then
                    sbGrabarSQLlog(lsTablas(iCBus), Name)
                Else
                    If lsTablas(iCBus).Status = 4 Then
                        lsTablas(iCBus).AddNew()
                    End If

                    lsTablas(iCBus).Fila("Usuario") = aAlf(0).Text
                    lsTablas(iCBus).Fila("Tabla") = tbClave(0, i - 1).ToString()
                    lsTablas(iCBus).Fila("Campo") = tbClave(1, i - 1)

                    If lsTablas(iCBus).Status = 4 Then
                        lsTablas(iCBus).Insert()
                    Else
                        lsTablas(iCBus).Update()
                    End If

                    If lsTablas(iCBus).Status <> 0 Then
                        sbGrabarSQLlog(lsTablas(iCBus), Me.Name, "[Usuario=" & aAlf(0).Text & "]")
                    End If
                End If
            Next i

            If aAlf(0).Text = vCodOper Then 'ACTUALIZAR LA CONFIGURACION DE LAS BUSQUEDAS DEL USUARIO ACTUAL
                sbCargaClaves(lsTablas(iCBus), vCodOper)
            End If
            '==============================================================================================



            '==============================================================================================
            'GRABAR CONFIGURACION INFORMES
            '==============================================================================================
            lsTablas(iCInf).GetEqual("Usuario='" & aAlf(0).Text & "'")
            If lsTablas(iCInf).Status <> 0 And lsTablas(iCInf).Status <> 4 Then
                sbGrabarSQLlog(lsTablas(iCInf), Me.Name)
            Else
                If lsTablas(iCInf).Status = 4 Then
                    lsTablas(iCInf).AddNew()
                End If

                lsTablas(iCInf).Fila("Usuario") = aAlf(0).Text
                lsTablas(iCInf).Fila("Letra") = aCbo(0).Text
                lsTablas(iCInf).Fila("Negrita") = fnGrabarCheck(aChk(1).Checked)
                lsTablas(iCInf).Fila("Italica") = fnGrabarCheck(aChk(2).Checked)
                lsTablas(iCInf).Fila("ColorFondoPantalla") = fnColorSystemToInt(pnColorPantalla.Color_Solido)
                lsTablas(iCInf).Fila("ColorPautado") = fnColorSystemToInt(pnColorPautado.Color_Solido)
                lsTablas(iCInf).Fila("TipoCabecera") = aCbo(1).Text
                lsTablas(iCInf).Fila("TipoDetalle") = aCbo(2).Text
                lsTablas(iCInf).Fila("ColorearCabecera") = fnGrabarCheck(aChk(4).Checked)

                If lsTablas(iCInf).Status = 4 Then
                    lsTablas(iCInf).Insert()
                Else
                    lsTablas(iCInf).Update()
                End If

                If lsTablas(iCInf).Status <> 0 Then
                    sbGrabarSQLlog(lsTablas(iCInf), Me.Name, "[Usuario=" & aAlf(0).Text & "]")
                End If

                If aAlf(0).Text = vCodOper Then 'ACTUALIZAR LA CONFIGURACION DE LOS INFORMES DEL USUARIO ACTUAL
                    sbConfiguracionListados(vCodOper)
                End If
            End If
            '==============================================================================================



            '==============================================================================================
            'GRABAR CONFIGURACION GRID 
            '==============================================================================================
            lsTablas(iCGrid).GetEqual("Usuario='" & aAlf(0).Text & "'")
            If lsTablas(iCGrid).Status <> 0 And lsTablas(iCGrid).Status <> 4 Then
                sbGrabarSQLlog(lsTablas(iCGrid), Name)
            Else
                If lsTablas(iCGrid).Status = 4 Then
                    lsTablas(iCGrid).AddNew()
                End If

                lsTablas(iCGrid).Fila("Usuario") = aAlf(0).Text
                lsTablas(iCGrid).Fila("CapturaGrid") = fnGrabarCheck(aChk(3).Checked)
                lsTablas(iCGrid).Fila("BCCabecera") = fnColorSystemToInt(pnColorFondoCab.Color_Solido)
                lsTablas(iCGrid).Fila("FCCabecera") = fnColorSystemToInt(pnColorLetraCab.Color_Solido)
                lsTablas(iCGrid).Fila("BCColFija") = fnColorSystemToInt(pnColorFondoCol.Color_Solido)
                lsTablas(iCGrid).Fila("FCColFija") = fnColorSystemToInt(pnColorLetraCol.Color_Solido)
                lsTablas(iCGrid).Fila("BCLinPar") = fnColorSystemToInt(pnColorFondoPar.Color_Solido)
                lsTablas(iCGrid).Fila("BCLinImPar") = fnColorSystemToInt(pnColorFondoImp.Color_Solido)
                lsTablas(iCGrid).Fila("FCGrid") = fnColorSystemToInt(pnColorLetra.Color_Solido)
                lsTablas(iCGrid).Fila("BCCaptGrid") = fnColorSystemToInt(pnColorFondoAct.Color_Solido)
                lsTablas(iCGrid).Fila("FCCaptGrid") = fnColorSystemToInt(pnColorLetraAct.Color_Solido)

                If lsTablas(iCGrid).Status = 4 Then
                    lsTablas(iCGrid).Insert()
                Else
                    lsTablas(iCGrid).Update()
                End If

                If lsTablas(iCGrid).Status <> 0 Then
                    sbGrabarSQLlog(lsTablas(iCGrid), Me.Name, "[Usuario=" & aAlf(0).Text & "]")
                End If

                If aAlf(0).Text = vCodOper Then 'ACTUALIZAR LA CONFIGURACION DE LA GRID DEL USUARIO ACTUAL
                    sbConfiguracionGrid(vCodOper)
                End If

            End If
            '==============================================================================================



            sbConfigurarPantalla()
            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()        

        Try
            'aBtn(15).Visible = True  'Config correo

            aAlf(0).Tag = lsTablas(iAcc).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iAcc).Fila("CodUsuario").ToString
            aAlf(1).Text = lsTablas(iAcc).Fila("NomUsuario").ToString
            aAlf(2).Text = fnDesEncriptar(lsTablas(iAcc).Fila("ClaveAcceso").ToString)
            aAlf(3).Text = lsTablas(iAcc).Fila("Email").ToString
            aAlf(4).Text = lsTablas(iAcc).Fila("Año_Curso").ToString.Trim
            If lsTablas(iAcc).Fila("Almacen").trim <> "" Then
                For I = 0 To aCbo(3).Items.Count - 1
                    If lsTablas(iAcc).Fila("Almacen").trim = fnLeft(aCbo(3).Items(I), 2) Then aCbo(3).SelectedIndex = I : Exit For
                Next I
            End If

            If lsTablas(iAcc).Fila("Serie").trim <> "" Then
                For I = 0 To aCbo(4).Items.Count - 1
                    If lsTablas(iAcc).Fila("Serie").trim = aCbo(4).Items(I) Then aCbo(4).SelectedIndex = I : Exit For
                Next I
            End If

            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|A|") = 0 Then ChkDocu_00.Checked = False Else ChkDocu_00.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|B|") = 0 Then ChkDocu_01.Checked = False Else ChkDocu_01.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|C|") = 0 Then ChkDocu_02.Checked = False Else ChkDocu_02.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|T|") = 0 Then ChkDocu_03.Checked = False Else ChkDocu_03.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|D|") = 0 Then ChkDocu_04.Checked = False Else ChkDocu_04.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|E|") = 0 Then ChkDocu_05.Checked = False Else ChkDocu_05.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|F|") = 0 Then ChkDocu_06.Checked = False Else ChkDocu_06.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|R|") = 0 Then ChkDocu_07.Checked = False Else ChkDocu_07.Checked = True
            If InStr(lsTablas(iAcc).Fila("Control_Documentos"), "|S|") = 0 Then ChkDocu_08.Checked = False Else ChkDocu_08.Checked = True

            Centro.Text = lsTablas(iAcc).Fila("Centro")
            aChk(5).Checked = fnLeerCheck(lsTablas(iAcc).Fila("VerRiesgo").ToString) 'Ver Riesgo
            aChk(0).Checked = fnLeerCheck(lsTablas(iAcc).Fila("Supervisor").ToString) 'supervisor        
            vCorreo.UsuarioCorreo = lsTablas(iAcc).Fila("UsuarioCorreo").ToString
            vCorreo.ClaveCorreo = fnDesEncriptar(lsTablas(iAcc).Fila("ClaveCorreo").ToString)
            Application.DoEvents()

            If lsTablas(iAcc).Fila("ModoBusqueda") = "I" Then 'Buscar por inicio del campo
                aOpt(0).Checked = True
            Else 'Buscar por cualquier parte del campo
                aOpt(1).Checked = True
            End If
            vModoBusqueda = lsTablas(iAcc).Fila("ModoBusqueda")

            tab.Enabled = True

            sbLeerAccesos() 'leer accesos
            sbLeerConfigInforme() 'Leer configuracion de informes        
            sbLeerConfigGrid(aAlf(0).Text) 'Leer configuración de Grid        
            sbCargaClaves(lsTablas(iCBus), aAlf(0).Text) 'cargar claves de busqueda
            sbCargaGridClaves() 'cargar grid de claves de busqueda

            ListaMenus.SelectedIndex = 0
            sbCargaGridMenus()
            sbCargaGridImpresoras() 'Cargar Impresoras del usuario            

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerAccesos()        
        Dim indi As Integer = 1
        Dim IndiAcceso As Integer = 0
        Dim CargaAccesos As String = ""

        Try
            For i As Short = 0 To UBound(LineaMenu) - 1
                indi = 1
                For j As Integer = 0 To UBound(LineaMenu, 2)
                    If String.IsNullOrEmpty(LineaMenu(i, j)) Then Exit For

                    'Obtener los dos primeros caracteres de la cadena                
                    IndiAcceso = Convert.ToInt32(LineaMenu(i, j).Substring(0, 2)) - 1

                    CargaAccesos = lsTablas(iAcc).Fila("Menu" & i + 1).ToString()

                    If CargaAccesos.Length < 150 Then
                        CargaAccesos = CargaAccesos.PadRight(150, "*")
                    End If

                    'COMPROBAR SI HAY DATOS
                    If Not String.IsNullOrEmpty(LineaMenu(i, j).Substring(2, 1).Trim()) Then
                        'ACCESO
                        Select Case Trim(CargaAccesos.Substring(IndiAcceso * 3, 1))
                            Case "S"
                                Pone = "1"
                                Exit Select

                            Case "N", ""
                                Pone = "0"
                                Exit Select

                            Case "*"
                                Pone = "0"
                                Exit Select
                        End Select

                        LineaMenu(i, j) = LineaMenu(i, j).Substring(0, 2) + Pone + LineaMenu(i, j).Substring(3)
                    End If

                    If Not String.IsNullOrEmpty(LineaMenu(i, j).Substring(3, 1).Trim()) Then
                        'MODIFICAR
                        Select Case CargaAccesos.Substring((IndiAcceso * 3) + 1, 1)
                            Case "S"
                                Pone = "1"
                                Exit Select

                            Case "N", " "
                                Pone = "0"
                                Exit Select

                            Case "*"
                                Pone = "0"
                                Exit Select
                        End Select
                        LineaMenu(i, j) = LineaMenu(i, j).Substring(0, 3) + Pone + LineaMenu(i, j).Substring(4)
                    End If

                    'MODIFICAR
                    If Not String.IsNullOrEmpty(LineaMenu(i, j).Substring(4, 1).Trim()) Then
                        'BORRAR
                        Select Case CargaAccesos.Substring((IndiAcceso * 3) + 2, 1)
                            Case "S"
                                Pone = "1"
                                Exit Select

                            Case "N", " "
                                Pone = "0"
                                Exit Select

                            Case "*"
                                Pone = "0"
                                Exit Select
                        End Select
                        LineaMenu(i, j) = LineaMenu(i, j).Substring(0, 4) + Pone + LineaMenu(i, j).Substring(5)
                    End If
                Next j
            Next i
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerConfigGrid(Optional Usuario As String = "")        

        Try
            If lsTablas(iCGrid).GetEqual("Usuario='" & Usuario & "'") = True Then
                aChk(3).Checked = fnLeerCheck(lsTablas(iCGrid).Fila("CapturaGrid").ToString) 'captura en grid
                pnColorFondoCab.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("BCCabecera").ToString) 'color fondo cabecera
                pnColorLetraCab.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("FCCabecera").ToString) 'color letra cabecera
                pnColorFondoCol.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("BCColFija").ToString) 'color fondo columna fija
                pnColorLetraCol.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("FCColFija").ToString) 'color letra columna fija
                pnColorFondoPar.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("BCLinPar").ToString) 'color fondo linea par
                pnColorFondoImp.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("BCLinImpar").ToString) 'color fondo linea impar
                pnColorLetra.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("FCGrid").ToString) 'color letra Grid
                pnColorFondoAct.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("BCCaptGrid").ToString) 'color fondo linea actual
                pnColorLetraAct.Color_Solido = fnIntToColorSystem(lsTablas(iCGrid).Fila("FCCaptGrid").ToString) 'color letra linea actual
            Else
                If lsTablas(iCGrid).Status <> 0 And lsTablas(iCGrid).Status <> 4 Then
                    sbGrabarSQLlog(lsTablas(iCGrid), Name, "[Usuario=" & Usuario & "]")
                End If

                pnColorFondoCab.Color_Solido = fnIntToColorSystem(CfgGriD.BackColorCabecera) 'color fondo cabecera
                pnColorLetraCab.Color_Solido = fnIntToColorSystem(CfgGriD.ForeColorCabecera) 'color letra cabecera
                pnColorFondoCol.Color_Solido = fnIntToColorSystem(CfgGriD.BackColorColFija) 'color fondo columna fija
                pnColorLetraCol.Color_Solido = fnIntToColorSystem(CfgGriD.ForeColorColFija) 'color letra columna fija
                pnColorFondoPar.Color_Solido = fnIntToColorSystem(CfgGriD.ColorLineaPar) 'color fondo linea par
                pnColorFondoImp.Color_Solido = fnIntToColorSystem(CfgGriD.ColorLineaImpar) 'color fondo linea impar
                pnColorLetra.Color_Solido = fnIntToColorSystem(CfgGriD.ForeColorGrid) 'color letra Grid
                pnColorFondoAct.Color_Solido = fnIntToColorSystem(CfgGriD.BackColorCapturaEnGrid) 'color fondo linea actual
                pnColorLetraAct.Color_Solido = fnIntToColorSystem(CfgGriD.ForeColorCapturaEnGrid) 'color letra linea actual
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerConfigInforme()
        Try
            If lsTablas(iCInf).GetEqual("Usuario='" & aAlf(0).Text & "'") = True Then
                aCbo(0).SelectedItem = lsTablas(iCInf).Fila("Letra").ToString  'letra impresora
                aChk(1).Checked = fnLeerCheck(lsTablas(iCInf).Fila("Negrita").ToString) 'negrita impresora
                aChk(2).Checked = fnLeerCheck(lsTablas(iCInf).Fila("Italica").ToString) 'italica impresora
                pnColorPantalla.Color_Solido = fnIntToColorSystem(lsTablas(iCInf).Fila("ColorFondoPantalla").ToString) 'color fondo pantalla            
                pnColorPautado.Color_Solido = fnIntToColorSystem(lsTablas(iCInf).Fila("ColorPautado").ToString) 'color pautado
                aCbo(1).SelectedItem = lsTablas(iCInf).Fila("TipoCabecera").ToString 'tipo cabecera
                aCbo(2).SelectedItem = lsTablas(iCInf).Fila("TipoDetalle").ToString 'tipo detalle
                aChk(4).Checked = fnLeerCheck(lsTablas(iCInf).Fila("ColorearCabecera").ToString)
            Else
                If lsTablas(iCInf).Status <> 4 Then
                    sbGrabarSQLlog(lsTablas(iCInf), Me.Name, "[Usuario=" & aAlf(0).Text & "]")
                End If
            End If

            Picture1.BackgroundImage = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbLeeImpresora(ByRef Gridarray As String())        

        Try
            If lsTablas(iCImp).GetEqual("Usuario='" & aAlf(0).Text & "' and Numero='" & Gridarray(4) & "'") = True Then
                Gridarray(1) = lsTablas(iCImp).Fila("Impresora").ToString
                If lsTablas(iCImp).Fila("Confirmar").ToString = "S" Then
                    Gridarray(2) = "1"
                Else
                    Gridarray(2) = "0"
                End If
                Gridarray(3) = SDbl(lsTablas(iCImp).Fila("Margen").ToString)
            Else
                Gridarray(1) = ""
                Gridarray(2) = "1"
                Gridarray(3) = ""
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMostrarSeleccionClaves(vFila As Integer)

        Dim vClaves() As String
        Dim i As Integer
        Try
            If tbClave.GetLength(1) < vFila Then Exit Sub

            lstClave.Items.Clear()

            vClaves = Split(CGrid2.Text(vFila, 2).ToString, "|")

            For i = 0 To vClaves.Length - 1
                lstClave.Items.Add(vClaves(i))
            Next i

            PanelClave.Texto_SimilForm = "Clave para " & CGrid2.Text(vFila, 0)
            PanelClave.Left = GridClaves.CellLeft
            PanelClave.Visible = True
            PanelClave.BringToFront()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            lsTablas(iAcc).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            vGridConfigurada = False

            pnColorPantalla.Color_Solido = Color.White
            pnColorPautado.Color_Solido = Color.White

            sbCargaTablas(LineaMenu, ListaMenus, True)
            ChkDocu_00.Checked = False
            ChkDocu_01.Checked = False
            ChkDocu_02.Checked = False
            ChkDocu_03.Checked = False
            ChkDocu_04.Checked = False
            ChkDocu_05.Checked = False
            ChkDocu_06.Checked = False
            ChkDocu_07.Checked = False

            aAlf(0).Tag = ""
            'aBtn(15).Visible = False 'Config correo
            ListaMenus.SelectedIndex = 0

            tab.SelectTab(0)
            'tab.Enabled = False
            Picture1.BackgroundImage = Nothing

            If Centro.Items.Count > 0 Then Centro.SelectedIndex = 0

            sbCargaFuentes()

            Carga_Datos()

        Catch ex As Exception
            sbOnERROR(Name, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()
        Try
            If lsTablas(iAcc).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iAcc).MoveFrist()

            If lsTablas(iAcc).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcc), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()
        Try
            If lsTablas(iAcc).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iAcc).MoveFrist()
            Else
                lsTablas(iAcc).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iAcc).MoveNext()
            End If

            If lsTablas(iAcc).Status <> 0 And lsTablas(iAcc).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcc), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub sbSimulacionConfigInformes()

        Dim vPincel As Brush
        Dim vObjGraph As Graphics
        Dim vObjBMP As Bitmap
        Dim vObjFuente As Font
        Dim vPosTexto As Rectangle ' Rectangulo posicion de impresion
        Dim vPosIniLinea As System.Drawing.Point
        Dim vPosFinLinea As System.Drawing.Point
        Dim vEstiloFuente As FontStyle
        Dim vTexto As String
        Dim vAncho As Integer
        Dim vAlto As Integer
        Dim vXLinea1 As Integer 'Posicion X de la linea vertical 1
        Dim vXLinea2 As Integer 'Posicion X de la linea vertical 2

        vXLinea1 = 80
        vXLinea2 = 265
        Try
            vObjBMP = New Bitmap(Picture1.Width, Picture1.Height)
            vObjGraph = Graphics.FromImage(vObjBMP)
            vObjGraph.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit

            'pnSimulacion.BackgroundImage = vObjBMP

            'Color Fondo Pantalla
            Picture1.BackColor = pnColorPantalla.Color_Solido

            '---- Configurar Tipo de Fuente -----------------------------------
            If aChk(1).Checked Then 'Negrita
                vEstiloFuente = FontStyle.Bold
            Else
                vEstiloFuente = FontStyle.Regular
            End If

            If aChk(2).Checked Then 'Cursiva
                vEstiloFuente = vEstiloFuente + FontStyle.Italic
            End If
            '------------------------------------------------------------------

            '=========================================================================================
            ' Imprimir TITULO 
            '=========================================================================================
            vObjFuente = New Font(aCbo(0).Text, 10, vEstiloFuente)
            vTexto = "CONFIGURACION DE INFORMES"
            vAncho = vObjGraph.MeasureString(vTexto, vObjFuente).Width
            vAlto = vObjGraph.MeasureString(vTexto, vObjFuente).Height

            vPosTexto.X = (Picture1.Width - vAncho) / 2
            vPosTexto.Y = 30
            vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

            If UCase(aCbo(1).Text) = "ENCUADRADO" Then
                vObjGraph.DrawRectangle(Pens.Black, vPosTexto.X - 30, vPosTexto.Y - 5, vAncho + 60, vAlto + 10)
            End If

            If UCase(aCbo(1).Text) = "SOMBREADO" Then
                vObjGraph.DrawRectangle(Pens.Black, vPosTexto.X - 30, vPosTexto.Y - 5, vAncho + 60, vAlto + 10)
                vObjGraph.DrawRectangle(Pens.Black, vPosTexto.X - 30, vPosTexto.Y - 5, vAncho + 61, vAlto + 11)
                vObjGraph.DrawRectangle(Pens.Black, vPosTexto.X - 30, vPosTexto.Y - 5, vAncho + 62, vAlto + 12)
            End If
            '=========================================================================================

            '=========================================================================================
            ' Imprimir CABECERAS 
            '=========================================================================================
            vPosIniLinea.X = 5
            vPosIniLinea.Y = 100
            vPosFinLinea.X = Picture1.Width - 10
            vPosFinLinea.Y = 100

            If aChk(4).Checked = True Then 'Cabecera coloreada
                vObjGraph.FillRectangle(Brushes.LightGray, 5, 100 - vAlto - 8, Picture1.Width - 10, vAlto + 8)
            End If

            vTexto = "Código"
            vAncho = vObjGraph.MeasureString(vTexto, vObjFuente).Width
            vAlto = vObjGraph.MeasureString(vTexto, vObjFuente).Height
            vPosTexto.X = vPosIniLinea.X + (vXLinea1 - vAncho) / 2
            vPosTexto.Y = vPosIniLinea.Y - vAlto - 4
            vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

            vTexto = "Descripción"
            vAncho = vObjGraph.MeasureString(vTexto, vObjFuente).Width
            vAlto = vObjGraph.MeasureString(vTexto, vObjFuente).Height
            vPosTexto.X = vXLinea1 + (vXLinea2 - vXLinea1 - vAncho) / 2
            vPosTexto.Y = vPosIniLinea.Y - vAlto - 4
            vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

            vTexto = "Importe"
            vAncho = vObjGraph.MeasureString(vTexto, vObjFuente).Width
            vAlto = vObjGraph.MeasureString(vTexto, vObjFuente).Height
            vPosTexto.X = vXLinea2 + (Picture1.Width - vXLinea2 - vAncho) / 2
            vPosTexto.Y = vPosIniLinea.Y - vAlto - 4
            vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

            If aChk(4).Checked = False Then 'Si no se colorea la cabecera, se configura según tipo
                If UCase(aCbo(1).Text) = "NORMAL" Then
                    vPosIniLinea.X = 5
                    vPosIniLinea.Y = 100
                    vPosFinLinea.X = Picture1.Width - 5
                    vPosFinLinea.Y = 100
                    vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)
                End If

                If UCase(aCbo(1).Text) = "ENCUADRADO" Then
                    'rectangulo exterior de cabeceras
                    vObjGraph.DrawRectangle(Pens.Black, 5, 100 - vAlto - 8, Picture1.Width - 10, vAlto + 8)

                    'linea vertical de Código|Descripción
                    vPosIniLinea.X = vXLinea1
                    vPosIniLinea.Y = 100 - vAlto - 8
                    vPosFinLinea.X = vXLinea1
                    vPosFinLinea.Y = 100
                    vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)

                    'linea vertical de Descripción|Importe
                    vPosIniLinea.X = vXLinea2
                    vPosIniLinea.Y = 100 - vAlto - 8
                    vPosFinLinea.X = vXLinea2
                    vPosFinLinea.Y = 100
                    vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)
                End If

                If UCase(aCbo(1).Text) = "SOMBREADO" Then
                    vObjGraph.DrawRectangle(Pens.Black, 5, 100 - vAlto - 8, Picture1.Width - 10, vAlto + 8)
                    vObjGraph.DrawRectangle(Pens.Black, 5, 100 - vAlto - 8, Picture1.Width - 11, vAlto + 9)
                    vObjGraph.DrawRectangle(Pens.Black, 5, 100 - vAlto - 8, Picture1.Width - 12, vAlto + 10)

                    'linea vertical de Código|Descripción
                    vPosIniLinea.X = vXLinea1
                    vPosIniLinea.Y = 100 - vAlto - 8
                    vPosFinLinea.X = vXLinea1
                    vPosFinLinea.Y = 100
                    vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)

                    'linea vertical de Descripción|Importe
                    vPosIniLinea.X = vXLinea2
                    vPosIniLinea.Y = 100 - vAlto - 8
                    vPosFinLinea.X = vXLinea2
                    vPosFinLinea.Y = 100
                    vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)
                End If
            End If
            '=========================================================================================



            '=========================================================================================
            ' IMPRIMIR DETALLE
            '=========================================================================================        
            vPincel = New SolidBrush(pnColorPautado.Color_Solido)

            vPosTexto.Y = 105

            For i As Integer = 1 To 10
                vTexto = "Cód." & i
                vPosTexto.X = 7
                vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

                vTexto = "Descripción. " & i
                vPosTexto.X = vXLinea1 + 2
                vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

                vTexto = "Importe. " & i
                vAncho = vObjGraph.MeasureString(vTexto, vObjFuente).Width
                vAlto = vObjGraph.MeasureString(vTexto, vObjFuente).Height
                vPosTexto.X = Picture1.Width - vAncho - 2
                vObjGraph.DrawString(vTexto, vObjFuente, Brushes.Black, vPosTexto)

                vPosTexto.Y = vPosTexto.Y + vAlto

                If UCase(aCbo(2).Text) = "RAYADO HORIZONTAL" Then
                    vPosIniLinea.X = 5
                    vPosIniLinea.Y = vPosTexto.Y
                    vPosFinLinea.X = Picture1.Width - 10
                    vPosFinLinea.Y = vPosTexto.Y
                    vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)
                End If

                If i Mod 2 Then
                    If UCase(aCbo(2).Text) = "PAUTADO" Then
                        vPosTexto.X = 5
                        vPosTexto.Height = vAlto
                        vPosTexto.Width = Picture1.Width - 10
                        vObjGraph.FillRectangle(vPincel, vPosTexto)
                    End If
                End If
            Next i

            If UCase(aCbo(2).Text) = "ENCUADRADO" Then
                'Borde exterior izquiero
                vPosIniLinea.X = 5
                vPosIniLinea.Y = 100
                vPosFinLinea.X = 5
                vPosFinLinea.Y = vPosTexto.Y
                vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)

                'linea vertical 1
                vPosIniLinea.X = vXLinea1
                vPosIniLinea.Y = 100
                vPosFinLinea.X = vXLinea1
                vPosFinLinea.Y = vPosTexto.Y
                vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)

                'linea vertical 2
                vPosIniLinea.X = vXLinea2
                vPosIniLinea.Y = 100
                vPosFinLinea.X = vXLinea2
                vPosFinLinea.Y = vPosTexto.Y
                vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)

                'Borde exterior derecho
                vPosIniLinea.X = Picture1.Width - 5
                vPosIniLinea.Y = 100
                vPosFinLinea.X = Picture1.Width - 5
                vPosFinLinea.Y = vPosTexto.Y

                vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)

                'linea horizontal inferior
                vPosIniLinea.X = 5
                vPosIniLinea.Y = vPosTexto.Y
                vPosFinLinea.X = Picture1.Width - 5
                vPosFinLinea.Y = vPosTexto.Y
                vObjGraph.DrawLine(Pens.Black, vPosIniLinea, vPosFinLinea)
            End If
            '=========================================================================================


            Picture1.BackgroundImage = vObjBMP


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try
    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(iAcc).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iAcc).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iAcc).MoveLast()

            If lsTablas(iAcc).Status <> 0 And lsTablas(iAcc).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcc), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region


    Sub Carga_Datos()
        aCbo(3).Items.Clear()
        Try
            ' Cargo los Almacenes
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    aCbo(3).Items.Add(lsTablas(iAlm).Fila("Codigo") & "-" & lsTablas(iAlm).Fila("Nombre"))
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            If aCbo(3).Items.Count > 0 Then aCbo(3).SelectedIndex = 0

            aCbo(4).Items.Clear()

            ' Cargo las series
            If lsTablas(iNDocE).TotalRecords > 0 Then
                lsTablas(iNDocE).MoveFrist()
                Do Until lsTablas(iNDocE).Status = 9
                    aCbo(4).Items.Add(lsTablas(iNDocE).Fila("Serie"))
                    lsTablas(iNDocE).MoveNext()
                Loop
            End If

            aCbo(0).Sorted = True
            If aCbo(4).Items.Count > 0 Then aCbo(4).SelectedIndex = 0


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

End Class
