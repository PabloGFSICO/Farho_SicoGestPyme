Public Class frmProveedores



#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 0
    Dim vAMenu As Short = 3
    Dim peF2 As ePermisosEspeciales
    Dim peF3 As ePermisosEspeciales
    Dim peF5 As ePermisosEspeciales
    '------------------------------

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aBtnGDir As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Otras Direcciones
    Dim aBtnGridC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Contactos    
    Dim aBtnGRC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Baremos Pago
    Dim aAlfCont As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Referencias Clientes
    Dim aAlfDire As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Referencias Clientes
    Dim aAlfGRC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Productos

    '================================================

    '================================================
    'Declaraciones para Grid de 'Contactos'
    '================================================        Dim CGridC As New SicoClasesNET2013.clsGrid()
    Dim CGridC As New SicoClasesNET2013.clsGrid()
    Dim vCNom As Integer = 0 'Columna Nombre    
    Dim vCCar As Integer = 1 'Columna Cargo
    Dim vCTel As Integer = 2 'Columna telefono
    Dim vCEma As Integer = 3 'Columna Email
    Dim vCObs As Integer = 4 'Columna Observaciones
    Dim vCIdC As Integer = 5  'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Otras Direcciones'
    '================================================    
    Dim CGridDir As New SicoClasesNET2013.clsGrid()
    Dim vCDes As Integer = 0 'Columna Descripcion
    Dim vCDir As Integer = 1 'Columna Direccion
    Dim vCTelD As Integer = 2 'Columna Telefono
    Dim vCPob As Integer = 3 'Columna Poblacion
    Dim vCCP As Integer = 4 'Columna CP
    Dim vCPro As Integer = 5 'Columna Provincia
    Dim vCPais As Integer = 6 'Columna Pais
    Dim vCFax As Integer = 7 'Columna Fax
    Dim vCEmaD As Integer = 8 'Columna Email
    Dim vCIdD As Integer = 9 'Columna Id

    Dim CGridRC As New SicoClasesNET2013.clsGrid()
    Dim vCProd As Integer = 0 'Columna Producto
    Dim vCCondi As Integer = 1 'Columna Condiciones
    Dim vCIdRC As Integer = 2 'Columna Id


#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        aAlfCont = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("Alfconta", Me)
        For Each Alfconta As SicontrolesWindowsNET.Texto.SicoText In aAlfCont
            AddHandler Alfconta.SicoText_OnGotFocus, AddressOf Me.aAlfCont_SicoText_OnGotFocus
            AddHandler Alfconta.SicoText_OnLostFocus, AddressOf Me.aAlfCont_SicoText_OnLostFocus
            AddHandler Alfconta.SicoText_OnTextChanged, AddressOf Me.aAlfCont_SicoText_OnTextChanged
            AddHandler Alfconta.KeyDown, AddressOf Me.aAlfCont_KeyDown
        Next

        aAlfDire = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfDire", Me)
        For Each AlfDire As SicontrolesWindowsNET.Texto.SicoText In aAlfDire
            AddHandler AlfDire.SicoText_OnGotFocus, AddressOf Me.aAlfDire_SicoText_OnGotFocus
            AddHandler AlfDire.SicoText_OnLostFocus, AddressOf Me.aAlfdire_SicoText_OnLostFocus
            AddHandler AlfDire.SicoText_OnTextChanged, AddressOf Me.aAlfdire_SicoText_OnTextChanged
            AddHandler AlfDire.KeyDown, AddressOf Me.aAlfdire_KeyDown
        Next

        aAlfGRC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGRC", Me)
        For Each AlfGRC As SicontrolesWindowsNET.Texto.SicoText In aAlfGRC
            AddHandler AlfGRC.SicoText_OnGotFocus, AddressOf Me.aAlfGRC_SicoText_OnGotFocus
            AddHandler AlfGRC.SicoText_OnLostFocus, AddressOf Me.aAlfGRC_SicoText_OnLostFocus
            AddHandler AlfGRC.KeyDown, AddressOf Me.aAlfGRC_KeyDown
            AddHandler AlfGRC.SicoText_OnClick, AddressOf Me.aAlfGRC_SicoText_OnClick
        Next


        aBtnGridC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGridC", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGridC
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGridC_Click
        Next

        aBtnGDir = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGDir", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGDir
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGDir_Click
        Next

        aBtnGRC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGRC", Me)
        For Each BtnGRC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGRC
            AddHandler BtnGRC.SICOBoton_OnClick, AddressOf Me.BtnGRC_Click
        Next


    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each Alfconta As SicontrolesWindowsNET.Texto.SicoText In aAlfCont
            RemoveHandler Alfconta.SicoText_OnGotFocus, AddressOf Me.aAlfCont_SicoText_OnGotFocus
            RemoveHandler Alfconta.SicoText_OnLostFocus, AddressOf Me.aAlfCont_SicoText_OnLostFocus
            RemoveHandler Alfconta.SicoText_OnTextChanged, AddressOf Me.aAlfCont_SicoText_OnTextChanged
            RemoveHandler Alfconta.KeyDown, AddressOf Me.aAlfCont_KeyDown
        Next

        For Each AlfDire As SicontrolesWindowsNET.Texto.SicoText In aAlfDire
            RemoveHandler AlfDire.SicoText_OnGotFocus, AddressOf Me.aAlfDire_SicoText_OnGotFocus
            RemoveHandler AlfDire.SicoText_OnLostFocus, AddressOf Me.aAlfdire_SicoText_OnLostFocus
            RemoveHandler AlfDire.SicoText_OnTextChanged, AddressOf Me.aAlfdire_SicoText_OnTextChanged
            RemoveHandler AlfDire.KeyDown, AddressOf Me.aAlfdire_KeyDown
        Next

        For Each AlfGRC As SicontrolesWindowsNET.Texto.SicoText In aAlfGRC
            RemoveHandler AlfGRC.SicoText_OnGotFocus, AddressOf Me.aAlfGRC_SicoText_OnGotFocus
            RemoveHandler AlfGRC.SicoText_OnLostFocus, AddressOf Me.aAlfGRC_SicoText_OnLostFocus
            RemoveHandler AlfGRC.KeyDown, AddressOf Me.aAlfGRC_KeyDown
            RemoveHandler AlfGRC.SicoText_OnClick, AddressOf Me.aAlfGRC_SicoText_OnClick
        Next

        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGridC
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGridC_Click
        Next

        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGDir
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGDir_Click
        Next

        For Each BtnGRC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGRC
            RemoveHandler BtnGRC.SICOBoton_OnClick, AddressOf Me.BtnGRC_Click
        Next


    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Try
            Select Case vIndice
                Case 0 'codigo
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)



                Case 1 'nombre comercial
                    If aAlf(0).Tag <> "" Then Exit Sub
                    If aAlf(0).Text = "" Then Exit Sub

                    aAlf(0).Text = aAlf(0).Text.PadLeft(aAlf(0).MaxLength, "0")

                    If lsTablas(iPro).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iPro).Status <> 0 And lsTablas(iPro).Status <> 4 Then
                            sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If

                        aAlf(0).Tag = "NO"
                    End If


                Case 25 'Observaciones (contactos)
                    pnInfoContacto.Visible = True
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try
            If vIndice = 25 And e.KeyCode = Keys.Enter Then 'Observaciones (Grabar contacto)                
                If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                    aAlf(21).Focus()
                    Exit Sub
                End If

                sbGrabarContacto()
                aAlf(21).Focus()
                Exit Sub
            End If



            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()



                Case Keys.PageDown
                    sbSiguiente()



                Case Keys.F3 'Listador
                    If Not peF3.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF3.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Listador Configurable [F3] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iPro, "Proveedores")
                    Cursor = Cursors.Default



                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.aAlf_SicoText_KeyPress

        vIndice = aAlf.Index(sender)

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Try

            Select Case vIndice
                Case 5 'cp
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    aAlf(vIndice + 1).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))



                Case 7 'NIF                    
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" And aCbo(0).Text = "ESPAÑA" Then
                        If FnVerificaNif(aAlf(vIndice).Text) = False Then
                            MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                            aAlf(vIndice - 1).Focus()
                            Exit Sub
                        End If
                    End If



                Case 13 'Forma Pago                    
                    If aAlf(vIndice).FocoSiguiente <> aNum(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                        pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iFPa).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            pnDesFPago.Text = ""
                            aAlf(vIndice).Focus() : Exit Sub
                        End If
                    Else
                        pnDesFPago.Text = ""
                    End If

                Case 25 'info Contactos
                    pnInfoContacto.Visible = False
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Codigo=" & aAlf(0).Text & "]")
        End Try

    End Sub

    Private Sub Me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iPro

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 13 'Forma de Pago
                    vIdxTablaBusca = iFPa

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNum(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged



        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 11, 24 'e-mail
                    sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)

                Case 16, 17, 18, 19 'CUENTA BANCARIA
                    If fnVerificarDC(aAlf(16), aAlf(17), aAlf(18), aAlf(19), Color.Red, Color.Black) = True Then
                        pnIBAN.Text = fnCalculaIBAN(aAlf(16).Text & aAlf(17).Text & aAlf(18).Text & aAlf(19).Text, aCbo(0).SelectedValue.ToString).Substring(0, 4)
                    Else
                        pnIBAN.Text = ""
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Cbo"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)

        If fnCamposObligatoriosOK(Me, aCbo(vIndice).hWnd, aCbo(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aCbo_SelectedValueChanged(sender As Object, e As System.EventArgs) Handles Me.aCbo_SelectedValueChanged


        vIndice = aCbo.Index(sender)

        Select Case vIndice
            Case 0
                If fnVerificarDC(aAlf(16), aAlf(17), aAlf(18), aAlf(19), Color.Red, Color.Black) = True Then
                    pnIBAN.Text = fnCalculaIBAN(aAlf(16).Text & aAlf(17).Text & aAlf(18).Text & aAlf(19).Text, aCbo(0).SelectedValue.ToString).Substring(0, 4)
                Else
                    pnIBAN.Text = ""
                End If
        End Select


    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'listador
                    If Not peF3.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF3.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Listador Configurable [F3] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iPro, "Proveedores")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 1 'Busqueda selectiva
                    sbBusquedaSelectiva()



                Case 2 'gestión Documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor

                    '---- viejo -------------------------------
                    'If IsNumeric(aAlf(0).Tag) = True Then vTraspasaEscaner = "PR|" & aAlf(0).Text Else vTraspasaEscaner = "PR|"
                    'AbreForm(New frmGedocumental, True)

                    'frmGedocumental.Dispose()
                    'vTraspasaEscaner = ""
                    'Cursor = Cursors.Default
                    '------------------------------------------

                    Try
                        If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                            If IsNumeric(aAlf(0).Tag) And aAlf(0).Text <> "" Then
                                sbAbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Proveedores, aAlf(0).Text)
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Archivo documental] - " & ex.ToString)
                    End Try

                    Cursor = Cursors.Default

                    aAlf(0).Focus()



                Case 3 'codigo
                    vIdxTablaBusca = iProductos

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 4 'GUARDAR                   
                    sbGrabar()
                    Exit Select



                Case 5 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 6 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 7 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 8 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 9 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 10 'SALIR                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0, 1 'Notas, Avisos
                    '==============================================================================
                    'COMPROBAR SI ESTA EL REGISTRO GRABADO
                    '==============================================================================
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("El registro no esta creado." & vbCrLf & "Grabar primero el registro.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(0).Text : vNombrePasa = aAlf(1).Text

                    vTraspasa = aBtn(vIndice).Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> aBtn(vIndice).Tag Then
                        aBtn(vIndice).Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iPro).GetDirect(SDbl(aAlf(0).Tag))
                        lsTablas(iPro).Fila("Notas") = aBtn(0).Tag
                        lsTablas(iPro).Fila("Avisos") = aBtn(1).Tag
                        lsTablas(iPro).Update()

                        If lsTablas(iPro).Status <> 0 Then
                            sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iPro).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                        End If
                    End If
                    '==============================================================================

                    vTraspasa = ""
                    vClavePasa = ""
                    vNombrePasa = ""

                    If aBtn(vIndice).Tag <> "" Then
                        aBtn(vIndice).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        aBtn(vIndice).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If

                    aAlf(1).Focus()



                Case 2 'Buscar Notas
                    vIdxTablaBusca = iPro

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLNotas, True)
                    frmBusquedaSQLNotas.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(0).Focus()
                        aAlf(0).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iPro).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGridC = Nothing
            CGridDir = Nothing
            CGridRC = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'lopd

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            '==========================================================================================
            'CARGAR COMBO 'PAISES'
            '==========================================================================================
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("(Seleccionar Pais)")
            aCbo(1).Items.Clear()
            aCbo(1).Items.Add("(Seleccionar Pais)")
            Dim vDSet As New DataSet
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(0).DataSource = vDSet.Tables(0)
            aCbo(0).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(0).ValueMember = "Codigo" 'Campo del valor a guardar                        
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(1).DataSource = vDSet.Tables(0)
            aCbo(1).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(1).ValueMember = "Codigo" 'Campo del valor a guardar            
            vDSet.Dispose()
            '==========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aAlf(21).MaxLength = vConfig.DigitosCtaContable

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid_Direcciones()
        sbConfiguraTitulosGrid_Contactos()
        sbConfiguraTitulosGrid_Condiciones()

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "Grid Contactos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfCont_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfCont.Index(sender)
        aAlfCont(vIndice).SelectionStart_Texto = 0

    End Sub

    Private Sub aAlfCont_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfCont.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridC.PrimerText + 5 Then CGridC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridC.PrimerText + 5 Then CGridC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridC.PrimerText + 5 Then ScrollVerticalContactos.Value = ScrollVerticalContactos.Maximum

                Case 36 'Inicio
                    If vIndice = CGridC.PrimerText + 5 Then ScrollVerticalContactos.Value = 1
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfCont_SicoText_OnClick(sender As Object, e As System.EventArgs)


    End Sub

    Private Sub aAlfCont_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aAlfCont.Index(sender)

        Try

            Select Case vIndice
                Case 8 'e-mail
                    sbVerificaEmail(aAlfCont(vIndice), Color.Red, Color.Black)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfCont_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoContactos_Enter(sender As Object, e As EventArgs) Handles FocoContactos.Enter

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El Proveedor no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfCont(5).Focus()
            Exit Sub
        End If
        If aAlfCont(5).Text.Trim = "" Then
            MsgBox("Introducir 'Nombre'.", MsgBoxStyle.Exclamation)
            aAlfCont(5).Focus()
            Exit Sub
        End If

        '---- verificar email -------------
        If aAlfCont(6).ForeColorTexto = Color.Red Then
            MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
            aAlfCont(6).Focus()
            Exit Sub
        End If
        '----------------------------------

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlf(0).Focus() : Exit Sub
        End If

        aAlfCont(CGridC.PrimerText).Text = aAlfCont(5).Text
        aAlfCont(CGridC.PrimerText + 1).Text = aAlfCont(6).Text
        aAlfCont(CGridC.PrimerText + 2).Text = aAlfCont(7).Text
        aAlfCont(CGridC.PrimerText + 3).Text = aAlfCont(8).Text
        aAlfCont(CGridC.PrimerText + 4).Text = aAlfCont(9).Text


        CGridC.BotonGrabarLinea()

        sbGrabarContacto()

        aAlfCont(5).Text = ""
        aAlfCont(6).Text = ""
        aAlfCont(7).Text = ""
        aAlfCont(8).Text = ""
        aAlfCont(9).Text = ""


    End Sub

    Private Sub sbGrabarContacto()

        Try

            If CGridC.Text(ScrollVerticalContactos.Value - 1, vCIdC).ToString = "" Then
                lsTablas(iCPro).AddNew()
            Else
                lsTablas(iCPro).GetDirect(CGridC.Text(ScrollVerticalContactos.Value - 1, vCIdC))
            End If

            lsTablas(iCPro).Fila("Proveedor") = aAlf(0).Text 'codigo proveedor
            lsTablas(iCPro).Fila("Nombre") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCNom).ToString 'Nombre
            lsTablas(iCPro).Fila("Cargo") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCCar).ToString 'Cargo
            lsTablas(iCPro).Fila("Telefono") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCTel).ToString 'Teléfono
            lsTablas(iCPro).Fila("Email") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCEma).ToString 'E-mail
            lsTablas(iCPro).Fila("Observaciones") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCObs).ToString 'Observaciones

            If CGridC.Text(ScrollVerticalContactos.Value - 1, vCIdC).ToString = "" Then
                vPosition = lsTablas(iCPro).Insert(True)
                GridC.set_TextMatrix(ScrollVerticalContactos.Value - 1, vCIdC, vPosition)

            Else
                lsTablas(iCPro).Update()
            End If

            If lsTablas(iCPro).Status <> 0 Then
                sbERRORES(lsTablas(iCPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlfCont(CGridC.PrimerText + 5).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPro).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlfCont(CGridC.PrimerText + 5).Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerContactos()
        Dim vLineaGrid As Integer = 0

        CGridC.Borra_Grid()
        ReDim Gridarray(0 To GridC.Cols - 1)
        GridC.Row = 1
        ScrollVerticalContactos.Maximum = 1
        CGridC.RefrescarScroll = False


        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iCPro).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iCPro).Tabla_Parseada & " WHERE Proveedor='" & aAlf(0).Text & "' ORDER BY Nombre")


        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCNom) = vSQL("Nombre")
                    Gridarray(vCCar) = vSQL("Cargo")
                    Gridarray(vCTel) = vSQL("Telefono")
                    Gridarray(vCEma) = vSQL("Email")
                    Gridarray(vCObs) = vSQL("Observaciones")
                    Gridarray(vCIdC) = vSQL("Id")
                    CGridC.CargaLineas(Gridarray, vLineaGrid)
                Loop
                vSQL.Close()
                vSQL = Nothing

            End If

            CGridC.RefrescarScroll = True
            ScrollVerticalContactos.Value = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Carga_Contactos()
        Try
            ' Asignamos los campos

            aAlfCont(5).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCNom)   ' Nombre
            aAlfCont(6).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCCar)   ' Cargo
            aAlfCont(7).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCTel)   ' Telefono
            aAlfCont(8).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCCP)    ' Email
            aAlfCont(9).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCObs)   ' Observaciones

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGridC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGridC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    ScrollVerticalContactos.Value = 1

                Case 1 'fin                    
                    ScrollVerticalContactos.Value = ScrollVerticalContactos.Maximum

                Case 2 'RePag                             
                    CGridC.LineaAtras()

                Case 3 'AvPag
                    CGridC.LineaAlante()

                Case 4 'Insert
                    CGridC.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfCont(CGridC.PrimerText + 5).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iCPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCPro).Tabla_Parseada & " WHERE Id=" & CGridC.Text(ScrollVerticalContactos.Value, vCIdC)) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPro).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                    End If
                    CGridC.BotonSuprimirLinea()
                    For i As Integer = 5 To 9 : aAlfCont(i).Text = "" : Next i
                Case 6 'Grabar
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("El Proveedor no está grabado.", MsgBoxStyle.Exclamation)
                    Else
                        FocoContactos.Focus()
                    End If

                    aAlfCont(CGridC.PrimerText + 5).Focus()
                    Exit Sub
            End Select

            aAlfCont(CGridC.PrimerText + 5).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#Region "Eventos Grid"
    Private Sub GridC_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridC.AfterRowColChange

        Try
            CGridC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridC_Click(sender As Object, e As System.EventArgs) Handles GridC.Click
        aAlfCont(CGridC.PrimerText + 5).Focus()
    End Sub

    Private Sub ScrollVerticalContactos_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles ScrollVerticalContactos.KeyDown
        Try
            If e.KeyCode < 32 And e.KeyCode > 40 Then aAlfCont(CGridC.PrimerText + 5).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub ScrollVerticalContactos_Scroll(sender As Object, e As System.Windows.Forms.ScrollEventArgs) Handles ScrollVerticalContactos.Scroll
        Try
            ScrollVerticalContactos_ValueChanged(sender, e)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub ScrollVerticalContactos_ValueChanged(sender As Object, e As System.EventArgs) Handles ScrollVerticalContactos.ValueChanged
        Try
            CGridC.MueveScroll()
            Carga_Contactos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region



#End Region

#Region "Grid Otras Direcciones (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfdire_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfDire.Index(sender)
        aAlfDire(vIndice).SelectionStart_Texto = 0

    End Sub

    Private Sub aAlfdire_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfDire.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridDir.PrimerText + 3 Then CGridDir.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridDir.PrimerText + 3 Then CGridDir.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridDir.PrimerText + 3 Then ScrollVerticalDireciones.Value = ScrollVerticalDireciones.Maximum

                Case 36 'Inicio
                    If vIndice = CGridDir.PrimerText + 3 Then ScrollVerticalDireciones.Value = 1
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfdire_SicoText_OnClick(sender As Object, e As System.EventArgs)


    End Sub

    Private Sub aAlfdire_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aAlfDire.Index(sender)

        Try

            Select Case vIndice
                Case 10 'e-mail
                    sbVerificaEmail(aAlfDire(vIndice), Color.Red, Color.Black)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfdire_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        vIndice = aAlfDire.Index(sender)
        Try
            Select Case vIndice
                Case 6
                    If aAlfDire(vIndice).FocoSiguiente <> aAlfDire(vIndice + 1).hWnd Then Exit Sub
                    aAlfDire(vIndice + 1).Text = FnProvincia(fnLeft(aAlfDire(vIndice).Text, 2))
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Focodireciones_Enter(sender As Object, e As EventArgs) Handles FocoDireciones.Enter

        If IsNumeric(aAlf(0).Tag) = False Then
            MsgBox("El Proveedor no está grabado.", MsgBoxStyle.Exclamation)
            aAlfDire(3).Focus()
            Exit Sub
        End If

        '---- Comprobar datos obligatorios -----------------------------------------
        If aAlfDire(3).Text.Trim = "" Then
            MsgBox("Introducir 'Descripción'.", MsgBoxStyle.Exclamation)
            aAlfDire(3).Focus()
            Exit Sub
        End If

        '---- verificar email -------------
        If aAlfDire(10).ForeColorTexto = Color.Red Then
            MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
            aAlfDire(16).Focus()
            Exit Sub
        End If
        '----------------------------------

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlf(0).Focus() : Exit Sub
        End If

        aAlfDire(CGridDir.PrimerText).Text = aAlfDire(3).Text        ' Decripción
        aAlfDire(CGridDir.PrimerText + 1).Text = aAlfDire(4).Text   ' Dirección
        aAlfDire(CGridDir.PrimerText + 2).Text = aAlfDire(8).Text   ' Telefono
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCPob, aAlfDire(5).Text) ' Población
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCCP, aAlfDire(6).Text) ' C.Postal
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCPro, aAlfDire(7).Text) ' Provincia
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCPais, aCbo(1).SelectedValue.ToString) ' Pais
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCFax, aAlfDire(9).Text) ' Fax
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCEmaD, aAlfDire(10).Text) ' Email


        CGridDir.BotonGrabarLinea()

        sbGrabarOtrasDirecciones()

        aAlfDire(3).Text = ""
        aAlfDire(4).Text = ""
        aAlfDire(5).Text = ""
        aAlfDire(6).Text = ""
        aAlfDire(7).Text = ""
        aAlfDire(8).Text = ""
        aAlfDire(9).Text = ""
        aAlfDire(10).Text = ""

        aAlfDire(3).Focus()

    End Sub

    Sub sbGrabarOtrasDirecciones()
        Try


            If CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCIdD).ToString = "" Then
                lsTablas(iDir).AddNew()
            Else
                lsTablas(iDir).GetDirect(CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCIdD))
            End If


            lsTablas(iDir).Fila("Codigo") = aAlf(0).Text 'codigo cliente
            lsTablas(iDir).Fila("Tipo") = "P"  'P=Proveedores
            lsTablas(iDir).Fila("RazonSocial") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCDes).ToString
            lsTablas(iDir).Fila("Direccion") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCDir).ToString
            lsTablas(iDir).Fila("Poblacion") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCPob).ToString
            lsTablas(iDir).Fila("CP") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCCP).ToString
            lsTablas(iDir).Fila("Provincia") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCPro).ToString
            lsTablas(iDir).Fila("Pais") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCPais).ToString
            lsTablas(iDir).Fila("Telefono") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCTelD).ToString
            lsTablas(iDir).Fila("Fax") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCFax).ToString
            lsTablas(iDir).Fila("Email") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCEmaD).ToString

            If CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCIdD).ToString = "" Then
                vPosition = lsTablas(iDir).Insert(True)
                GridDir.set_TextMatrix(ScrollVerticalDireciones.Value - 1, vCIdD, vPosition)
            Else
                lsTablas(iDir).Update()
            End If

            If lsTablas(iDir).Status <> 0 Then
                sbERRORES(lsTablas(iDir), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlfDire(3).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub SbLeerOtrasDirecciones()
        Dim vLineaGrid As Integer = 0

        CGridDir.Borra_Grid()
        ReDim Gridarray(0 To GridDir.Cols - 1)
        GridDir.Row = 1
        ScrollVerticalDireciones.Maximum = 1
        CGridDir.RefrescarScroll = False


        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iDir).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and Tipo='P' ORDER BY Tipo")

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCDes) = vSQL("RazonSocial")
                    Gridarray(vCDir) = vSQL("Direccion")
                    Gridarray(vCTelD) = vSQL("Telefono")
                    Gridarray(vCPob) = vSQL("Poblacion")
                    Gridarray(vCCP) = vSQL("CP")
                    Gridarray(vCPro) = vSQL("Provincia")
                    Gridarray(vCPais) = vSQL("Pais")
                    Gridarray(vCFax) = vSQL("Fax")
                    Gridarray(vCEmaD) = vSQL("Email")
                    Gridarray(vCIdD) = vSQL("Id")

                    CGridDir.CargaLineas(Gridarray, vLineaGrid)
                Loop
                vSQL.Close()
                vSQL = Nothing
            End If

            CGridDir.RefrescarScroll = True
            ScrollVerticalDireciones.Value = vLineaGrid + 1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Carga_Direciones()
        Try
            ' Asignamos los campos

            aAlfDire(3).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCDes)   ' Descripción
            aAlfDire(4).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCDir)   ' Dirección
            aAlfDire(5).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPob)   ' Población
            aAlfDire(6).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCCP)    ' C.Postañ
            aAlfDire(7).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPro)   ' Provincia
            aAlfDire(8).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCTelD)       ' Telefono
            aAlfDire(9).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCFax)   ' FAx
            aAlfDire(10).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCEmaD) ' Email
            If GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPais) <> "" Then
                aCbo(1).SelectedValue = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPais)
            Else
                aCbo(1).SelectedValue = "ES"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGDir_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGDir.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    ScrollVerticalDireciones.Value = 1

                Case 1 'fin                    
                    ScrollVerticalDireciones.Value = ScrollVerticalDireciones.Maximum

                Case 2 'RePag                             
                    CGridDir.LineaAtras()

                Case 3 'AvPag
                    CGridDir.LineaAlante()


                Case 4 'Insert
                    CGridDir.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfDire(CGridDir.PrimerText + 3).Focus()
                        Exit Sub
                    End If


                    If lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Id=" & CGridDir.Text(ScrollVerticalDireciones.Value, vCIdD)) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                    End If
                    CGridDir.BotonSuprimirLinea()
                    For i As Integer = 3 To 10 : aAlfDire(i).Text = "" : Next i
                Case 6 'Grabar
                    FocoDireciones.Focus()
                    aAlfDire(CGridDir.PrimerText + 3).Focus()
                    Exit Sub
            End Select

            aAlfDire(CGridDir.PrimerText + 3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#Region "Eventos Grid"
    Private Sub GridDir_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDir.AfterRowColChange

        Try
            CGridDir.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDir_Click(sender As Object, e As System.EventArgs) Handles GridDir.Click
        aAlfDire(CGridDir.PrimerText + 3).Focus()
    End Sub

    Private Sub ScrollVerticaldireciones_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles ScrollVerticalDireciones.KeyDown
        Try
            If e.KeyCode < 32 And e.KeyCode > 40 Then aAlfDire(CGridDir.PrimerText + 3).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub ScrollVerticaldireciones_Scroll(sender As Object, e As System.Windows.Forms.ScrollEventArgs) Handles ScrollVerticalDireciones.Scroll
        Try
            ScrollVerticaldireciones_ValueChanged(sender, e)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub ScrollVerticaldireciones_ValueChanged(sender As Object, e As System.EventArgs) Handles ScrollVerticalDireciones.ValueChanged
        Try
            CGridDir.MueveScroll()
            Carga_Direciones()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

#End Region

#Region "Grid Condiciones (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGRC_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        vIndice = aAlfGRC.Index(sender)
        aAlfGRC(vIndice).SelectionStart_Texto = 0
    End Sub

    
    Private Sub aAlfGRC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGRC.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridRC.PrimerText Then CGridRC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridRC.PrimerText Then CGridRC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridRC.PrimerText Then svRC.Value = svRC.Maximum

                Case 36 'Inicio
                    If vIndice = CGridRC.PrimerText Then svRC.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGRC_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfGRC.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlfGRC(vIndice).hWnd, aAlfGRC(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub aAlfGRC_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGRC.Index(sender)

            Select Case vIndice
                Case 0 'Referencia
                    ' Compruebo si ya existe en la grid
                    If aAlfGRC(vIndice).FocoSiguiente <> aAlfGRC(vIndice + 1).hWnd Then Exit Sub
                    If aAlfGRC(vIndice).Text = "" Then aAlfGRC(vIndice).Focus() : Exit Sub

                    If GridRC.get_TextMatrix(GridRC.Row, 0) <> aAlfGRC(vIndice).Text Then
                        For i As Integer = 1 To svRC.Maximum - 1
                            If aAlfGRC(vIndice).Text = GridRC.get_TextMatrix(i, 0) Then
                                MsgBox("Este Producto ya Existe")
                                svRC.Value = i
                                aAlfGRC(0).Focus() : Exit Sub
                            End If
                        Next i
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGRC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGRC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svRC.Value = 1

                Case 1 'fin
                    svRC.Value = svRC.Maximum

                Case 2 'RePag                
                    CGridRC.LineaAtras()

                Case 3 'AvPag
                    CGridRC.LineaAlante()

                Case 4 'Insert
                    CGridRC.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGRC(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iProductos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iProductos).Tabla_Parseada & " WHERE Id=" & SDbl(CGridRC.Text(GridRC.Row, vCIdRC))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iRefCli).Tabla & " eliminado.", vCodOper, "[Producto=" & aAlfGRC(0).Text & "]")
                        CGridRC.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                    
                    FocoGRC_Enter(sender, e)
            End Select

            aAlfGRC(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGRC_Enter(sender As Object, e As System.EventArgs) Handles FocoGRC.Enter
        Dim vId As Integer

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El Proveedor no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfGRC(0).Focus()
            Exit Sub
        End If

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGRC(0).Focus()
            Exit Sub
        End If



        'Comprobar si se introdujo 'Referencia'
        If aAlfGRC(CGridRC.PrimerText).Text = "" Then aAlfGRC(CGridRC.PrimerText).Focus() : Exit Sub


        Try
            vId = fnGrabarLineaRC()
            If vId > 0 Then
                CGridRC.BotonGrabarLinea()
                CGridRC.Text(GridRC.Row - 1, vCIdRC) = vId
            End If
            aBtn(2).Tag = ""
            aAlfGRC(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridReferenciasCliente_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridRC.AfterRowColChange

        Try
            CGridRC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridReferenciasCliente_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridRC.Click
        aAlfGRC(0).Focus()
    End Sub

    Private Sub SVRC_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svRC.Scroll
        SVRC_ValueChanged(sender, e)
    End Sub

    Private Sub SVRC_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svRC.ValueChanged
        CGridRC.MueveScroll()
    End Sub


    Private Function fnGrabarLineaRC() As Integer
        Dim vExiste As Boolean = False

        fnGrabarLineaRC = 0

        Try

            If lsTablas(iProductos).GetEqual("Id='" & CGridRC.Text(GridRC.Row, vCIdRC) & "'") = False Then
                lsTablas(iProductos).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iProductos).Fila("Codigo") = aAlf(0).Text
            lsTablas(iProductos).Fila("Producto") = aAlfGRC(0).Text
            lsTablas(iProductos).Fila("Condiciones") = aAlfGRC(1).Text

            If vExiste = False Then
                fnGrabarLineaRC = lsTablas(iProductos).Insert(True)
            Else
                fnGrabarLineaRC = lsTablas(iProductos).Fila("Id")
                lsTablas(iProductos).Update()
            End If

            If lsTablas(iProductos).Status <> 0 Then
                fnGrabarLineaRC = 0
                sbERRORES(lsTablas(iProductos), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Sub sbLeerCondiciones()
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, iProductos, Me.Name) 'Auxiliar para leer la descripción de articulos (porque ya hay un DataReader abierto: vSQL)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' ORDER BY Producto")

        ReDim Gridarray(0 To GridRC.Cols - 1)
        CGridRC.RefrescarScroll = False
        CGridRC.Borra_Grid()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Gridarray(vCProd) = vSQL("Producto")
                    Gridarray(vCCondi) = vSQL("Condiciones")
                    Gridarray(vCIdRC) = vSQL("Id")

                    CGridRC.CargaLineas(Gridarray, vLineaGrid)
                Loop
                vSQL.Close()
                vSQL = Nothing


                CGridRC.RefrescarScroll = True

                GridRC.Row = CGridRC.NumLineasCargadas + 1

            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click
        vIndice = Tab.SelectedIndex
        Try
            Select Case vIndice
                Case 0 'Datos de pago
                    aAlf(13).Focus()

                Case 1 'Direcciones
                    For i As Integer = 3 To 10 : aAlfDire(i).Text = "" : Next i
                    aAlfDire(3).Focus()

                Case 2 'Contactos
                    For i As Integer = 5 To 9 : aAlfCont(i).Text = "" : Next i
                    aAlfCont(5).Focus()

                Case 3 'Condiciones
                    aAlfGRC(0).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



    '=======================================================================================================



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
            If lsTablas(iPro).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iPro).MoveLast()
            Else
                lsTablas(iPro).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iPro).MovePrevious()
            End If

            If lsTablas(iPro).Status <> 0 And lsTablas(iPro).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iPro).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iPro).Delete()

            If lsTablas(iPro).Status <> 0 Then
                sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                'Eliminar Contactos
                lsTablas(iCPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCPro).Tabla_Parseada & " WHERE Proveedor='" & aAlf(0).Text & "'")

                'Eliminar direcciones
                lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and Tipo='P'")

                'Eliminar Productos
                lsTablas(iProductos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iProductos).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "'")

                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iProductos).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        If Not peF5.Acceso Then
            MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If peF5.Email Then
            sbEnvioAlarmaEmail(vCodOper, "Busqueda Selectiva [F5] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
        End If

        Try

            sbAbrirBusquedaSelectiva(iPro, "Proveedores")

            If vTraspasa <> "" Then
                lsTablas(iPro).GetDirect(SDbl(vTraspasa))
                vTraspasa = ""
                sbLeer()
                aAlf(1).Focus()
            Else
                aAlf(0).Focus()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Contactos()

        Try

            CGridC.Tabla = GridC
            CGridC.Forma = Me
            CGridC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridC.Flechas = ScrollVerticalContactos
            CGridC.LabelCont = BotoneraGC
            CGridC.Boton = FocoContactos
            CGridC.MostrarCeroEnColumnas = ""
            CGridC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            CGridC.AparienciaCajasAutomatica = False
            sbInicializacionGrid(CGridC)

            CGridC.CtrlTexto = aAlfCont
            CGridC.PrimerText = 0


            Dim vAlto As Integer = Tab.Height - pnInferiorContactos.Height - Tab.ItemSize.Height - aAlfCont(0).Height
            Dim vNLineas As Integer = Int((vAlto - (BotoneraGC.Height + GridC.get_RowHeight(0))) / GridC.get_RowHeight(1))
            CGridC.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                  0      1       2      3     4   5      6       
            CGridC.Titulos = "Nombre|Cargo|Teléfono|E-mail|Observaciones|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            CGridC.NumCar = "2525203535"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4
            CGridC.Decimales = "0000000075"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridC.Alinear = "00000"
            CGridC.AlinearCab = "22222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridC.TipoCampo = "AAAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridC.NumCol = 6
            CGridC.ColInvisible = 1
            CGridC.Config_Grid()
            GridC.ScrollBars = ScrollBars.None
            BotoneraGC.Left = GridC.Left
            BotoneraGC.Top = GridC.Top + GridC.Height


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Direcciones()

        Try
            CGridDir.Tabla = GridDir
            CGridDir.Forma = Me
            CGridDir.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridDir.Flechas = ScrollVerticalDireciones
            CGridDir.LabelCont = BotoneraGOtrasDir
            CGridDir.Boton = FocoDireciones
            CGridDir.MostrarCeroEnColumnas = ""
            CGridDir.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            CGridDir.AparienciaCajasAutomatica = False
            sbInicializacionGrid(CGridDir)

            CGridDir.CtrlTexto = aAlfDire
            CGridDir.PrimerText = 0


            Dim vAlto As Integer = Tab.Height - pnInferiorDirecciones.Height - Tab.ItemSize.Height - aAlfDire(0).Height
            Dim vNLineas As Integer = Int((vAlto - (BotoneraGOtrasDir.Height + GridDir.get_RowHeight(0))) / GridDir.get_RowHeight(1))
            CGridDir.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                       0           1         2     3      4      5      6      7    8    9
            CGridDir.Titulos = "Descripción|Dirección|Teléfono|CP|Provincia|Pais|Población|Fax|E-mail|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5 6 7 8 9
            CGridDir.NumCar = "505025"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1
            CGridDir.Decimales = "000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   00
            CGridDir.Alinear = "000000"
            CGridDir.AlinearCab = "2222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01
            CGridDir.TipoCampo = "AAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDir.NumCol = 10
            CGridDir.ColInvisible = 7

            CGridDir.Config_Grid()
            GridDir.ScrollBars = ScrollBars.None
            BotoneraGOtrasDir.Left = GridDir.Left
            BotoneraGOtrasDir.Top = GridDir.Top + GridDir.Height

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Condiciones()

        Try
            CGridRC.Tabla = GridRC
            CGridRC.Flechas = svRC
            CGridRC.Boton = FocoGRC
            CGridRC.Forma = Me
            CGridRC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridRC.AparienciaCajasAutomatica = False
            CGridRC.LabelCont = BotoneraGRC
            CGridRC.MostrarCeroEnColumnas = ""

            If CfgGriD.CapturaEnGrid = True Then
                CGridRC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridRC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridRC)

            CGridRC.CtrlTexto = aAlfGRC

            CGridRC.PrimerText = 0

            Dim vNLineas As Integer = Int((Tab.Height - (Tab.ItemSize.Height * 2) - (BotoneraGRC.Height + aAlfGRC(CGridRC.PrimerText).Height + GridRC.get_RowHeight(0))) / GridRC.get_RowHeight(1))
            CGridRC.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                       0          1               2                  3
            CGridRC.Titulos = "Producto|Condiciones|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3
            CGridRC.NumCar = "8555"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3
            CGridRC.Decimales = "0000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridRC.Alinear = "00"
            CGridRC.AlinearCab = "22"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridRC.TipoCampo = "AA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridRC.NumCol = 3
            CGridRC.ColInvisible = 1

            CGridRC.Config_Grid()



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '---- COMPROBAR DEMO ---------------------------------------
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iPro).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------------------------------

            '===================================================================================================
            'COMPROBAR DATOS OBLIGATORIOS
            '===================================================================================================
            '---- NOMBRE COMERCIAL -------------
            If aAlf(1).Text = "" Then
                MsgBox("Introducir 'Nombre Coemrcial'.", MsgBoxStyle.Exclamation)
                aAlf(1).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- verificar NIF ---------------
            If aAlf(7).Text <> "" And aCbo(0).Text = "ESPAÑA" Then
                If FnVerificaNif(aAlf(7).Text) = False Then
                    MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                    aAlf(7).Focus()
                    Exit Sub
                End If
            End If
            '----------------------------------

            '---- verificar email -------------
            If aAlf(11).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(11).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- Cta.Contable ----------------------------------------
            'If aAlf(21).Text = "" Then
            '    aAlf(21).Text = "400" & aAlf(0).Text.PadLeft(vConfig.DigitosCtaContable - 3, "0")
            'End If

            If aAlf(21).Text <> "" Then
                If aAlf(21).Text.Length < vConfig.DigitosCtaContable Then
                    MsgBox("Longitud de 'Cta.Contable' incorrecta.", MsgBoxStyle.Exclamation)
                    aAlf(21).Focus()
                    Exit Sub
                End If
            End If
            '----------------------------------------------------------
            '===================================================================================================



            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If IsNumeric(aAlf(0).Tag) = False Then
                If lsTablas(iPro).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                    '*aAlf(0).Tag = lsTablas(iPro).Fila("Id").ToString
                    aAlf(0).Text = fnProximoCodigo(lsTablas(iPro), "Codigo").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If IsNumeric(aAlf(0).Tag) = False Then
                lsTablas(iPro).AddNew()
            Else
                lsTablas(iPro).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iPro).Fila("Codigo") = aAlf(0).Text
            lsTablas(iPro).Fila("NombreComercial") = aAlf(1).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iPro).Fila("RazonSocial") = aAlf(2).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iPro).Fila("Direccion") = aAlf(3).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iPro).Fila("CP") = aAlf(5).Text
            lsTablas(iPro).Fila("Poblacion") = aAlf(4).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iPro).Fila("Provincia") = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iPro).Fila("Pais") = aCbo(0).SelectedValue.ToString
            lsTablas(iPro).Fila("NIF") = aAlf(7).Text
            lsTablas(iPro).Fila("CodigoCliente") = aAlf(8).Text
            lsTablas(iPro).Fila("Telefono") = aAlf(9).Text
            lsTablas(iPro).Fila("Fax") = aAlf(10).Text
            lsTablas(iPro).Fila("Email") = aAlf(11).Text
            lsTablas(iPro).Fila("Web") = aAlf(12).Text
            lsTablas(iPro).Fila("PedidoMinimo") = aNum(3).Value
            '---- Datos de Pago -----------------------------------
            lsTablas(iPro).Fila("FormaPago") = aAlf(13).Text
            lsTablas(iPro).Fila("Dia1Pago") = aNum(0).Value
            lsTablas(iPro).Fila("Dia2Pago") = aNum(1).Value
            lsTablas(iPro).Fila("Dia3Pago") = aNum(2).Value
            lsTablas(iPro).Fila("Banco") = aAlf(14).Text
            lsTablas(iPro).Fila("Agencia") = aAlf(15).Text
            lsTablas(iPro).Fila("IBAN") = pnIBAN.Text
            lsTablas(iPro).Fila("Entidad") = aAlf(16).Text
            lsTablas(iPro).Fila("Oficina") = aAlf(17).Text
            lsTablas(iPro).Fila("DC") = aAlf(18).Text
            lsTablas(iPro).Fila("NCuenta") = aAlf(19).Text
            lsTablas(iPro).Fila("BIC") = aAlf(20).Text
            '------------------------------------------------------
            lsTablas(iPro).Fila("CtaContable") = aAlf(21).Text
            lsTablas(iPro).Fila("Notas") = aBtn(0).Tag
            lsTablas(iPro).Fila("Avisos") = aBtn(1).Tag

            If IsNumeric(aAlf(0).Tag) = False Then
                lsTablas(iPro).Insert()
            Else
                lsTablas(iPro).Update()
            End If

            If lsTablas(iPro).Status <> 0 Then
                sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPro).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            If vClavePasa <> "" Then
                Me.Close()
                Exit Sub
            End If

            ' -- Archivo Documental. ------------------------
            ' Se genera Pdf de la Ficha y se graba en el archivo documental
            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                vArchDocu.CrearPDF(aAlf(0).Text, vArchDocu.eTipoCarpeta.Proveedores)
                vArchDocu.GrabarArchivoDocumental(aAlf(0).Text & ".pdf", vArchDocu.eTipoCarpeta.Proveedores)
            End If
            ' -------------------------------------------

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try
            If fnControlBloqueos(iPro, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iPro).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iPro).Fila("Codigo")
            aAlf(1).Text = lsTablas(iPro).Fila("NombreComercial")
            aAlf(2).Text = lsTablas(iPro).Fila("RazonSocial")
            aAlf(3).Text = lsTablas(iPro).Fila("Direccion")
            aAlf(4).Text = lsTablas(iPro).Fila("Poblacion")
            aAlf(5).Text = lsTablas(iPro).Fila("CP")
            aAlf(6).Text = lsTablas(iPro).Fila("Provincia")
            aCbo(0).SelectedValue = lsTablas(iPro).Fila("Pais").ToString
            aAlf(7).Text = lsTablas(iPro).Fila("NIF")
            aAlf(8).Text = lsTablas(iPro).Fila("CodigoCliente")
            aAlf(9).Text = lsTablas(iPro).Fila("Telefono")
            aAlf(10).Text = lsTablas(iPro).Fila("Fax")
            aAlf(11).Text = lsTablas(iPro).Fila("Email")
            aAlf(12).Text = lsTablas(iPro).Fila("Web")
            aNum(3).Text = lsTablas(iPro).Fila("PedidoMinimo")
            '---- Datos de Pago -------------------------------------------
            aAlf(13).Text = lsTablas(iPro).Fila("FormaPago")
            pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(13).Text & "'")
            aNum(0).Value = lsTablas(iPro).Fila("Dia1Pago")
            aNum(1).Value = lsTablas(iPro).Fila("Dia2Pago")
            aNum(2).Value = lsTablas(iPro).Fila("Dia3Pago")
            aAlf(14).Text = lsTablas(iPro).Fila("Banco")
            aAlf(15).Text = lsTablas(iPro).Fila("Agencia")
            pnIBAN.Text = lsTablas(iPro).Fila("IBAN")
            aAlf(16).Text = lsTablas(iPro).Fila("Entidad")
            aAlf(17).Text = lsTablas(iPro).Fila("Oficina")
            aAlf(18).Text = lsTablas(iPro).Fila("DC")
            aAlf(19).Text = lsTablas(iPro).Fila("NCuenta")
            aAlf(20).Text = lsTablas(iPro).Fila("BIC")
            '--------------------------------------------------------------
            aAlf(21).Text = lsTablas(iPro).Fila("CtaContable")

            '---- Notas ---------------------------------------------------
            aBtn(0).Tag = lsTablas(iPro).Fila("Notas").ToString.Trim
            aBtn(0).Enabled = True
            If aBtn(0).Tag <> "" Then
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            aBtn(0).Refresh()
            '--------------------------------------------------------------

            '---- Avisos ---------------------------------------------------
            aBtn(1).Tag = lsTablas(iPro).Fila("Avisos").ToString.Trim
            aBtn(1).Enabled = True
            If aBtn(1).Tag <> "" Then
                aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            aBtn(1).Refresh()
            '--------------------------------------------------------------

            sbLeerContactos()
            SbLeerOtrasDirecciones() ' Otras Direcciones
            sbLeerCondiciones()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iPro).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGridC.Borra_Grid()
            CGridDir.Borra_Grid()
            CGridRC.Borra_Grid()
            pnIBAN.Text = ""
            pnDesFPago.Text = ""
            aBtn(0).Enabled = False 'Notas
            aBtn(0).Tag = ""
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aBtn(1).Enabled = False 'Avisos
            aBtn(1).Tag = ""
            aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aCbo(0).SelectedValue = "ES"
            aCbo(1).SelectedValue = "ES"
            vControlObligatorios = False 'se pone esto porque al hacer .SelectTab pierde el foco del control y sale mensaje de 'Obligatorio'
            Tab.SelectTab(0)
            vControlObligatorios = True 'se pone esto porque al hacer .SelectTab pierde el foco del control y sale mensaje de 'Obligatorio'
            aAlf(0).Text = fnProximoCodigo(lsTablas(iPro), "Codigo").ToString
            aAlf(0).SelectionStart_Texto = 0
            aAlf(0).SelectionLenght_Texto = aAlf(0).MaxLength

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iPro).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iPro).MoveFrist()

            If lsTablas(iPro).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iPro).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iPro).MoveFrist()
            Else
                lsTablas(iPro).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iPro).MoveNext()
            End If

            If lsTablas(iPro).Status <> 0 And lsTablas(iPro).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iPro), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbUltimo()

        Try
            If lsTablas(iPro).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iPro).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iPro).MoveLast()

            If lsTablas(iPro).Status <> 0 And lsTablas(iPro).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iPro), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peF3.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_LisConfigF3, False)
        peF3.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 5, False)
        peF5.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaSelecF5, False)
        peF5.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 6, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

    Private Sub sbCrearPDFs()
        Dim vSQL As String = "select codigo from " & lsTablas(iPro).Tabla_Parseada & " order by codigo"
        Dim vCod As Integer = 0

        fnAbreTablaAux(iAux3, iPro, Name)

        Try
            lsTablas(iAux3).Lector_Cargar(vSQL)
            Do Until lsTablas(iAux3).Lector.Read = False
                sbMostrarMensaje(eTipoMensaje.Info, True, "Procesando proveedores..." & lsTablas(iAux3).Lector("codigo"))

                '-- Archivo Documental. ------------------------
                ' Se genera Pdf de la Ficha y se graba en el archivo documental
                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                    vArchDocu.CrearPDF(lsTablas(iAux3).Lector("codigo"), vArchDocu.eTipoCarpeta.Proveedores)
                    vArchDocu.GrabarArchivoDocumental(lsTablas(iAux3).Lector("codigo") & ".pdf", vArchDocu.eTipoCarpeta.Proveedores)
                End If
                '-------------------------------------------
            Loop
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iAux3).Lector_Cerrar()

        fnCierraTablaAux(lsTablas(iAux3))

        sbMostrarMensaje(eTipoMensaje.Info, True, "Proceso finalizado.", True)

    End Sub

#End Region




End Class
