Public Class frmAcreedores


#Region "Definiciones"

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region



#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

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

                    If lsTablas(iAcr).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iAcr).Status <> 0 And lsTablas(iAcr).Status <> 4 Then
                            sbERRORES(lsTablas(iAcr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If

                        aAlf(0).Tag = "NO"
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()

                Case Keys.PageDown
                    sbSiguiente()

                Case Keys.F3 'Listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iAcr, "Acreedores")
                    Cursor = Cursors.Default

                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Select Case vIndice
            Case 5, 23 'cp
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
        End Select

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    vIdxTablaBusca = iAcr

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
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 11, 26 'e-mail
                    sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)

                Case 15, 16, 17, 18
                    If fnVerificarDC(aAlf(15), aAlf(16), aAlf(17), aAlf(18), Color.Red, Color.Black) = True Then
                        pnIBAN.Text = fnCalculaIBAN(aAlf(15).Text & aAlf(16).Text & aAlf(17).Text & aAlf(18).Text).Substring(0, 4)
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



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iAcr, "Acreedores")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 1 'Busqueda selectiva
                    sbBusquedaSelectiva()



                Case 2 'archivo documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub

                    Cursor = Cursors.WaitCursor

                    Try
                        If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                            If IsNumeric(aAlf(0).Tag) And aAlf(0).Text <> "" Then
                                sbAbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Acreedores, aAlf(0).Text, True)
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Archivo documental] - " & ex.ToString)
                    End Try

                    Cursor = Cursors.Default

                    aAlf(0).Focus()



                Case 3 'GUARDAR                   
                    sbGrabar()
                    Exit Select



                Case 4 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 5 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 6 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 7 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 8 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 9 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Alf_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Notas                                   
                    '==============================================================================
                    'COMPROBAR SI ESTA EL REGISTRO GRABADO
                    '==============================================================================
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("El registro no esta creado." & vbCrLf & "Grabar primero el registro.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(0).Text : vNombrePasa = aAlf(1).Text

                    vTraspasa = aBtn(0).Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> aBtn(vIndice).Tag Then
                        aBtn(vIndice).Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iAcr).GetDirect(SDbl(aAlf(0).Tag))
                        lsTablas(iAcr).Fila("Notas") = aBtn(0).Tag
                        lsTablas(iAcr).Update()

                        If lsTablas(iAcr).Status <> 0 Then
                            sbERRORES(lsTablas(iAcr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas actualizadas en registro de " & lsTablas(iAcr).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                        End If
                    End If
                    '==============================================================================

                    vTraspasa = ""
                    vClavePasa = ""
                    vNombrePasa = ""

                    If aBtn(0).Tag <> "" Then
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If

                    aAlf(1).Focus()



                Case 1 'Buscar Notas
                    vIdxTablaBusca = iAcr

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
            lsTablas(iAcr).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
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

            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True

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



#Region "Tabs"

    Private Sub tbOtrosDatos_Click(sender As Object, e As System.EventArgs) Handles tbOtrosDatos.Click

        Select Case tbOtrosDatos.SelectedIndex
            Case 0 'Datos bancarios
                aAlf(13).Focus()

            Case 1 'Datos representante
                aAlf(20).Focus()
        End Select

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
            If lsTablas(iAcr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iAcr).MoveLast()
            Else
                lsTablas(iAcr).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iAcr).MovePrevious()
            End If

            If lsTablas(iAcr).Status <> 0 And lsTablas(iAcr).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            If fnMira_Acceso(eTipoAcceso.Borrado, 0, 4) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iAcr).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iAcr).Delete()

            If lsTablas(iAcr).Status <> 0 Then
                sbERRORES(lsTablas(iAcr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iAcr).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        Try
            sbAbrirBusquedaSelectiva(iAcr, "Acreedores")

            If vTraspasa <> "" Then
                lsTablas(iAcr).GetDirect(SDbl(vTraspasa))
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

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 4) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '---- COMPROBAR DEMO ---------------------------------------
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iAcr).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------------------------------

            '---- verificar nif ----------------
            If aAlf(7).Text <> "" Then
                If fnVerificaNif(aAlf(7).Text) = False Then
                    MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                    aAlf(7).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------

            '---- verificar email -------------
            If aAlf(11).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(11).Focus()
                Exit Sub
            End If

            If aAlf(26).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(26).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iAcr).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                    'aAlf(0).Tag = lsTablas(iAcr).Fila("Id").ToString
                    aAlf(0).Text = fnProximoCodigo(lsTablas(iAcr), "Codigo").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iAcr).AddNew()
            Else
                lsTablas(iAcr).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iAcr).Fila("Codigo") = aAlf(0).Text
            lsTablas(iAcr).Fila("NombreComercial") = aAlf(1).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("RazonSocial") = aAlf(2).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("Direccion") = aAlf(3).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("CP") = aAlf(5).Text
            lsTablas(iAcr).Fila("Poblacion") = aAlf(4).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("Provincia") = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("NIF") = aAlf(7).Text
            lsTablas(iAcr).Fila("CodigoCliente") = aAlf(8).Text
            lsTablas(iAcr).Fila("Telefono") = aAlf(9).Text
            lsTablas(iAcr).Fila("Fax") = aAlf(10).Text
            lsTablas(iAcr).Fila("Email") = aAlf(11).Text
            lsTablas(iAcr).Fila("Web") = aAlf(12).Text
            lsTablas(iAcr).Fila("Banco") = aAlf(13).Text
            lsTablas(iAcr).Fila("Agencia") = aAlf(14).Text
            lsTablas(iAcr).Fila("IBAN") = pnIBAN.Text
            lsTablas(iAcr).Fila("Entidad") = aAlf(15).Text
            lsTablas(iAcr).Fila("Oficina") = aAlf(16).Text
            lsTablas(iAcr).Fila("DC") = aAlf(17).Text
            lsTablas(iAcr).Fila("NCuenta") = aAlf(18).Text
            lsTablas(iAcr).Fila("BIC") = aAlf(19).Text
            lsTablas(iAcr).Fila("NombreRep") = aAlf(20).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("DireccionRep") = aAlf(21).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("CPRep") = aAlf(23).Text
            lsTablas(iAcr).Fila("PoblacionRep") = aAlf(22).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("ProvinciaRep") = aAlf(24).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iAcr).Fila("TelefonoRep") = aAlf(25).Text
            lsTablas(iAcr).Fila("EmailRep") = aAlf(26).Text
            lsTablas(iAcr).Fila("Notas") = aBtn(0).Tag

            If aAlf(0).Tag = "NO" Then
                lsTablas(iAcr).Insert()
            Else
                lsTablas(iAcr).Update()
            End If

            If lsTablas(iAcr).Status <> 0 Then
                sbERRORES(lsTablas(iAcr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iAcr).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            If vClavePasa <> "" Then
                Me.Close()
                Exit Sub
            End If

            ' -- Archivo Documental. ------------------------
            ' Se genera Pdf de la Ficha y se graba en el archivo documental
            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                vArchDocu.CrearPDF(aAlf(0).Text, vArchDocu.eTipoCarpeta.Acreedores)
                vArchDocu.GrabarArchivoDocumental(aAlf(0).Text & ".pdf", vArchDocu.eTipoCarpeta.Acreedores)
            End If
            ' -------------------------------------------

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try
            If fnControlBloqueos(iAcr, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iAcr).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iAcr).Fila("Codigo")
            aAlf(1).Text = lsTablas(iAcr).Fila("NombreComercial")
            aAlf(2).Text = lsTablas(iAcr).Fila("RazonSocial")
            aAlf(3).Text = lsTablas(iAcr).Fila("Direccion")
            aAlf(4).Text = lsTablas(iAcr).Fila("Poblacion")
            aAlf(5).Text = lsTablas(iAcr).Fila("CP")
            aAlf(6).Text = lsTablas(iAcr).Fila("Provincia")
            aAlf(7).Text = lsTablas(iAcr).Fila("NIF")
            aAlf(8).Text = lsTablas(iAcr).Fila("CodigoCliente")
            aAlf(9).Text = lsTablas(iAcr).Fila("Telefono")
            aAlf(10).Text = lsTablas(iAcr).Fila("Fax")
            aAlf(11).Text = lsTablas(iAcr).Fila("Email")
            aAlf(12).Text = lsTablas(iAcr).Fila("Web")

            '---- Datos Bancarios -----------------------------------------
            aAlf(13).Text = lsTablas(iAcr).Fila("Banco")
            aAlf(14).Text = lsTablas(iAcr).Fila("Agencia")
            pnIBAN.Text = lsTablas(iAcr).Fila("IBAN")
            aAlf(15).Text = lsTablas(iAcr).Fila("Entidad")
            aAlf(16).Text = lsTablas(iAcr).Fila("Oficina")
            aAlf(17).Text = lsTablas(iAcr).Fila("DC")
            aAlf(18).Text = lsTablas(iAcr).Fila("NCuenta")
            aAlf(19).Text = lsTablas(iAcr).Fila("BIC")
            '--------------------------------------------------------------

            '---- Datos Representante -------------------------------------
            aAlf(20).Text = lsTablas(iAcr).Fila("NombreRep")
            aAlf(21).Text = lsTablas(iAcr).Fila("DireccionRep")
            aAlf(22).Text = lsTablas(iAcr).Fila("CPRep")
            aAlf(23).Text = lsTablas(iAcr).Fila("PoblacionRep")
            aAlf(24).Text = lsTablas(iAcr).Fila("ProvinciaRep")
            aAlf(25).Text = lsTablas(iAcr).Fila("TelefonoRep")
            aAlf(26).Text = lsTablas(iAcr).Fila("EmailRep")
            '--------------------------------------------------------------

            '---- Notas ---------------------------------------------------
            aBtn(0).Tag = lsTablas(iAcr).Fila("Notas").ToString.Trim
            aBtn(0).Enabled = True
            If aBtn(0).Tag <> "" Then
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            aBtn(0).Refresh()
            '--------------------------------------------------------------

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iAcr).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            pnIBAN.Text = ""
            aBtn(0).Enabled = False 'Notas
            aBtn(0).Tag = ""
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aAlf(0).Text = fnProximoCodigo(lsTablas(iAcr), "Codigo").ToString
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iAcr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iAcr).MoveFrist()

            If lsTablas(iAcr).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iAcr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iAcr).MoveFrist()
            Else
                lsTablas(iAcr).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iAcr).MoveNext()
            End If

            If lsTablas(iAcr).Status <> 0 And lsTablas(iAcr).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcr), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iAcr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iAcr).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iAcr).MoveLast()

            If lsTablas(iAcr).Status <> 0 And lsTablas(iAcr).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iAcr), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbCrearPDFs()
        Dim vSQL As String = "select codigo from " & lsTablas(iAcr).Tabla_Parseada & " order by codigo"
        Dim vCod As Integer = 0

        fnAbreTablaAux(iAux3, iAcr, Name)

        Try
            lsTablas(iAux3).Lector_Cargar(vSQL)
            Do Until lsTablas(iAux3).Lector.Read = False
                sbMostrarMensaje(eTipoMensaje.Info, True, "Procesando acreedores..." & lsTablas(iAux3).Lector("codigo"))

                ' -- Archivo Documental. ------------------------
                ' Se genera Pdf de la Ficha y se graba en el archivo documental
                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                    vArchDocu.CrearPDF(lsTablas(iAux3).Lector("codigo"), vArchDocu.eTipoCarpeta.Acreedores)
                    vArchDocu.GrabarArchivoDocumental(lsTablas(iAux3).Lector("codigo") & ".pdf", vArchDocu.eTipoCarpeta.Acreedores)
                End If
                ' -------------------------------------------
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
