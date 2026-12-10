Public Class frmFormasPago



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



                Case 1 'nombre
                    If aAlf(0).Tag <> "" Then Exit Sub
                    If aAlf(0).Text = "" Then Exit Sub

                    aAlf(0).Text = aAlf(0).Text.PadLeft(aAlf(0).MaxLength, "0")

                    If lsTablas(iFPa).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iFPa).Status <> 0 And lsTablas(iFPa).Status <> 4 Then
                            sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
                    sbAbrirListador(iFPa, "Formas de Pago")
                    Cursor = Cursors.Default

                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Try

            Select Case vIndice
                Case 2 'Tipo Pago
                    If aAlf(vIndice).FocoSiguiente <> aNum(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then pnDesTipoPago.Texto = "" : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesTipoPago.Texto = lsTablas(iTPag).Leer_Registro_Libre(lsTablas(iTPag).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iTPag).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTipoPago.Texto = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    vIdxTablaBusca = iFPa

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



                Case 2 'Tipo Pago
                    vIdxTablaBusca = iTPag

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
                    sbAbrirListador(iFPa, "Formas de Pago")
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

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick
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
                        lsTablas(iFPa).GetDirect(SDbl(aAlf(0).Tag))
                        lsTablas(iFPa).Fila("Notas") = aBtn(0).Tag
                        lsTablas(iFPa).Update()

                        If lsTablas(iFPa).Status <> 0 Then
                            sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas actualizadas en registro de " & lsTablas(iFPa).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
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



                Case 1 'Archivo de Tipos de Pago
                    Cursor = Cursors.WaitCursor

                    frmTiposPago.MdiParent = frmMenu
                    frmTiposPago.Show()

                    Cursor = Cursors.Default

                Case 2 'Informe de Formas de Pago sin Asignar
                    AbreForm(frmformaspagoobsoletas, True, Me)
                    frmformaspagoobsoletas.Dispose()

                    aAlf(0).Focus()
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iFPa).DesBloquearRegistro()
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
            If lsTablas(iFpa).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iFpa).MoveLast()
            Else
                lsTablas(iFpa).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iFpa).MovePrevious()
            End If

            If lsTablas(iFpa).Status <> 0 And lsTablas(iFpa).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            If fnMira_Acceso(eTipoAcceso.Borrado, 0, 6) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iFpa).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iFpa).Delete()

            If lsTablas(iFpa).Status <> 0 Then
                sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iFpa).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        Try
            sbAbrirBusquedaSelectiva(iFPa, "Formas de Pago")

            If vTraspasa <> "" Then
                lsTablas(iFpa).GetDirect(SDbl(vTraspasa))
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

            If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 6) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '---- COMPROBAR DEMO ---------------------------------------
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iFpa).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------------------------------

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iFpa).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                    'aAlf(0).Tag = lsTablas(iFPa).Fila("Id").ToString
                    aAlf(0).Text = fnProximoCodigo(lsTablas(iFPa), "Codigo").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iFpa).AddNew()
            Else
                lsTablas(iFpa).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iFpa).Fila("Codigo") = aAlf(0).Text
            lsTablas(iFPa).Fila("Nombre") = aAlf(1).Text
            lsTablas(iFPa).Fila("Remesable") = fnGrabarCheck(aChk(0).Checked)
            lsTablas(iFPa).Fila("ImprimirRecibo") = fnGrabarCheck(aChk(1).Checked)
            lsTablas(iFPa).Fila("TipoPago") = aAlf(2).Text
            lsTablas(iFPa).Fila("Vto1") = aNum(0).Value
            lsTablas(iFPa).Fila("Vto2") = aNum(1).Value
            lsTablas(iFPa).Fila("Vto3") = aNum(2).Value
            lsTablas(iFPa).Fila("Vto4") = aNum(3).Value
            lsTablas(iFPa).Fila("Vto5") = aNum(4).Value
            lsTablas(iFPa).Fila("Vto6") = aNum(5).Value
            lsTablas(iFPa).Fila("Vto7") = aNum(6).Value
            lsTablas(iFPa).Fila("Vto8") = aNum(7).Value
            lsTablas(iFPa).Fila("Vto9") = aNum(8).Value
            lsTablas(iFPa).Fila("Vto10") = aNum(9).Value
            lsTablas(iFPa).Fila("Vto11") = aNum(10).Value
            lsTablas(iFPa).Fila("Vto12") = aNum(11).Value
            lsTablas(iFPa).Fila("Notas") = aBtn(0).Tag

            If aAlf(0).Tag = "NO" Then
                lsTablas(iFpa).Insert()
            Else
                lsTablas(iFpa).Update()
            End If

            If lsTablas(iFpa).Status <> 0 Then
                sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iFpa).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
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
            If fnControlBloqueos(iFPa, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iFPa).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iFPa).Fila("Codigo").ToString
            aAlf(1).Text = lsTablas(iFPa).Fila("Nombre").ToString
            aChk(0).Checked = fnLeerCheck(lsTablas(iFPa).Fila("Remesable").ToString)
            aChk(1).Checked = fnLeerCheck(lsTablas(iFPa).Fila("ImprimirRecibo").ToString)
            aAlf(2).Text = lsTablas(iFPa).Fila("TipoPago").ToString
            pnDesTipoPago.Texto = lsTablas(iTPag).Leer_Registro_Libre(lsTablas(iTPag).Tabla, "Nombre", "Codigo='" & aAlf(2).Text & "'")
            aNum(0).Value = lsTablas(iFPa).Fila("Vto1")
            aNum(1).Value = lsTablas(iFPa).Fila("Vto2")
            aNum(2).Value = lsTablas(iFPa).Fila("Vto3")
            aNum(3).Value = lsTablas(iFPa).Fila("Vto4")
            aNum(4).Value = lsTablas(iFPa).Fila("Vto5")
            aNum(5).Value = lsTablas(iFPa).Fila("Vto6")
            aNum(6).Value = lsTablas(iFPa).Fila("Vto7")
            aNum(7).Value = lsTablas(iFPa).Fila("Vto8")
            aNum(8).Value = lsTablas(iFPa).Fila("Vto9")
            aNum(9).Value = lsTablas(iFPa).Fila("Vto10")
            aNum(10).Value = lsTablas(iFPa).Fila("Vto11")
            aNum(11).Value = lsTablas(iFPa).Fila("Vto12")
            aBtn(0).Tag = lsTablas(iFPa).Fila("Notas")

            '---- Notas ---------------------------------------------------
            aBtn(0).Tag = lsTablas(iFPa).Fila("Notas").ToString.Trim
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
            lsTablas(iFPa).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            pnDesTipoPago.Texto = ""
            aBtn(0).Enabled = False 'Notas
            aBtn(0).Tag = ""
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aAlf(0).Text = fnProximoCodigo(lsTablas(iFPa), "Codigo").ToString
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iFpa).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iFpa).MoveFrist()

            If lsTablas(iFpa).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iFpa).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iFpa).MoveFrist()
            Else
                lsTablas(iFpa).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iFpa).MoveNext()
            End If

            If lsTablas(iFpa).Status <> 0 And lsTablas(iFpa).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iFpa).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iFPa).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iFpa).MoveLast()

            If lsTablas(iFpa).Status <> 0 And lsTablas(iFpa).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFPa), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
