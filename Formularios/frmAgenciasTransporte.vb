Public Class frmAgenciasTransporte


#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 0
    Dim vAMenu As Short = 10
    '------------------------------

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



                Case 1 'nombre
                    If aAlf(0).Tag <> "" Then Exit Sub
                    If aAlf(0).Text = "" Then Exit Sub

                    aAlf(0).Text = aAlf(0).Text.PadLeft(aAlf(0).MaxLength, "0")

                    If lsTablas(iATr).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iATr).Status <> 0 And lsTablas(iATr).Status <> 4 Then
                            sbERRORES(lsTablas(iATr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
                    sbAbrirListador(iATr, "Agencias de Transporte")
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
            Case 4 'cp
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice + 1).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))

            Case 6 'nif
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text <> "" Then
                    If fnVerificaNif(aAlf(vIndice).Text) = False Then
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
                    vIdxTablaBusca = iATr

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
            If vIndice = 9 Then 'email
                sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)
            End If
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
                    sbAbrirListador(iATr, "Agencias de Transporte")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()


                Case 1 'Busqueda selectiva
                    sbBusquedaSelectiva()



                Case 2 'GUARDAR                   
                    sbGrabar()
                    Exit Select



                Case 3 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 4 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 5 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 6 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 7 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 8 'SALIR                                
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
                        lsTablas(iATr).GetDirect(SDbl(aAlf(0).Tag))
                        lsTablas(iATr).Fila("Notas") = aBtn(0).Tag
                        lsTablas(iATr).Update()

                        If lsTablas(iATr).Status <> 0 Then
                            sbERRORES(lsTablas(iATr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas actualizados en registro de " & lsTablas(iATr).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                        End If
                    End If
                    '==============================================================================

                    aBtn(0).Tag = vTraspasa
                    vTraspasa = ""
                    vClavePasa = ""
                    vNombrePasa = ""

                    If aBtn(0).Tag <> "" Then
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If

                    aAlf(1).Focus()
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Formulario_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iATr).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Formulario_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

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
            If lsTablas(iATr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iATr).MoveLast()
            Else
                lsTablas(iATr).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iATr).MovePrevious()
            End If

            If lsTablas(iATr).Status <> 0 And lsTablas(iATr).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iATr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            lsTablas(iATr).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iATr).Delete()

            If lsTablas(iATr).Status <> 0 Then
                sbERRORES(lsTablas(iATr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iATr).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        Try
            sbAbrirBusquedaSelectiva(iATr, "Agencias de Transporte")

            If vTraspasa <> "" Then
                lsTablas(iATr).GetDirect(SDbl(vTraspasa))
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

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '---- COMPROBAR DEMO ---------------------------------------
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iATr).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------------------------------

            '---- verificar NIF ---------------
            If aAlf(6).Text <> "" Then
                If fnVerificaNif(aAlf(6).Text) = False Then
                    MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                    aAlf(6).Focus()
                    Exit Sub
                End If
            End If
            '----------------------------------

            '---- verificar email -------------
            If aAlf(9).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(9).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iATr).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                    'aAlf(0).Tag = lsTablas(iATr).Fila("Id").ToString
                    aAlf(0).Text = fnProximoCodigo(lsTablas(iATr), "Codigo").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iATr).AddNew()
            Else
                lsTablas(iATr).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iATr).Fila("Codigo") = aAlf(0).Text
            lsTablas(iATr).Fila("Nombre") = aAlf(1).Text
            lsTablas(iATr).Fila("Direccion") = aAlf(2).Text
            lsTablas(iATr).Fila("Poblacion") = aAlf(3).Text
            lsTablas(iATr).Fila("CP") = aAlf(4).Text
            lsTablas(iATr).Fila("Provincia") = aAlf(5).Text
            lsTablas(iATr).Fila("NIF") = aAlf(6).Text
            lsTablas(iATr).Fila("Telefono") = aAlf(7).Text
            lsTablas(iATr).Fila("Fax") = aAlf(8).Text
            lsTablas(iATr).Fila("Email") = aAlf(9).Text
            lsTablas(iATr).Fila("PersonaContacto") = aAlf(10).Text
            lsTablas(iATr).Fila("Notas") = aBtn(0).Tag

            If aAlf(0).Tag = "NO" Then
                lsTablas(iATr).Insert()
            Else
                lsTablas(iATr).Update()
            End If

            If lsTablas(iATr).Status <> 0 Then
                sbERRORES(lsTablas(iATr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iATr).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            If vClavePasa <> "" Then
                Me.Close()
                Exit Sub
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try
            If fnControlBloqueos(iATr, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iATr).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iATr).Fila("Codigo")
            aAlf(1).Text = lsTablas(iATr).Fila("Nombre")
            aAlf(2).Text = lsTablas(iATr).Fila("Direccion")
            aAlf(3).Text = lsTablas(iATr).Fila("Poblacion")
            aAlf(4).Text = lsTablas(iATr).Fila("CP")
            aAlf(5).Text = lsTablas(iATr).Fila("Provincia")
            aAlf(6).Text = lsTablas(iATr).Fila("NIF")
            aAlf(7).Text = lsTablas(iATr).Fila("Telefono")
            aAlf(8).Text = lsTablas(iATr).Fila("Fax")
            aAlf(9).Text = lsTablas(iATr).Fila("Email")
            aAlf(10).Text = lsTablas(iATr).Fila("PersonaContacto")

            '---- Notas ---------------------------------------------------
            aBtn(0).Tag = lsTablas(iATr).Fila("Notas").ToString.Trim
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
            lsTablas(iATr).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            aBtn(0).Enabled = False 'Notas
            aBtn(0).Tag = ""
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aAlf(0).Text = fnProximoCodigo(lsTablas(iATr), "Codigo").ToString
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iATr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iATr).MoveFrist()

            If lsTablas(iATr).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iATr), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iATr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iATr).MoveFrist()
            Else
                lsTablas(iATr).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iATr).MoveNext()
            End If

            If lsTablas(iATr).Status <> 0 And lsTablas(iATr).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iATr), Name,, , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iATr).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iATr).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iATr).MoveLast()

            If lsTablas(iATr).Status <> 0 And lsTablas(iATr).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iATr), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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



End Class
