Public Class frmDirempre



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



                Case 1 'Nombre
                    If lsTablas(iDirEmpre).GetEqual("Nombre='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iDirEmpre).Status <> 0 And lsTablas(iDirEmpre).Status <> 4 Then
                            sbERRORES(lsTablas(iDirEmpre), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
                    sbAbrirListador(iDirEmpre, "Direcciones Empresa")
                    Cursor = Cursors.Default

                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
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
                    vIdxTablaBusca = iDirEmpre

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

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)
        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub
        Select Case vIndice
            Case 4
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice + 1).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))

        End Select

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
                    sbAbrirListador(iDirEmpre, "Direcciones Centros")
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

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iDirEmpre).DesBloquearRegistro()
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
            If lsTablas(iDirEmpre).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iDirEmpre).MoveLast()
            Else
                lsTablas(iDirEmpre).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iDirEmpre).MovePrevious()
            End If

            If lsTablas(iDirEmpre).Status <> 0 And lsTablas(iDirEmpre).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iDirEmpre), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            If fnMira_Acceso(eTipoAcceso.Borrado, 0, 13) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iDirEmpre).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iDirEmpre).Delete()

            If lsTablas(iDirEmpre).Status <> 0 Then
                sbERRORES(lsTablas(iDirEmpre), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDirEmpre).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        Try
            sbAbrirBusquedaSelectiva(iDirEmpre, "Direcciones Empresa")

            If vTraspasa <> "" Then
                lsTablas(iDirEmpre).GetDirect(SDbl(vTraspasa))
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

            If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 13) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '---- COMPROBAR DEMO ---------------------------------------
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iDirEmpre).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------------------------------

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iDirEmpre).GetEqual("Nombre='" & aAlf(0).Text & "'") = True Then
                    aAlf(0).Tag = lsTablas(iDirEmpre).Fila("Id").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iDirEmpre).AddNew()
            Else
                lsTablas(iDirEmpre).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iDirEmpre).Fila("Nombre") = aAlf(0).Text
            lsTablas(iDirEmpre).Fila("Nombre_Empresa") = aAlf(1).Text
            lsTablas(iDirEmpre).Fila("Direccion") = aAlf(2).Text
            lsTablas(iDirEmpre).Fila("Poblacion") = aAlf(3).Text
            lsTablas(iDirEmpre).Fila("C_Postal") = aAlf(4).Text
            lsTablas(iDirEmpre).Fila("Provincia") = aAlf(5).Text
            lsTablas(iDirEmpre).Fila("Telefono") = aAlf(6).Text
            lsTablas(iDirEmpre).Fila("Fax") = aAlf(7).Text


            If aAlf(0).Tag = "NO" Then
                lsTablas(iDirEmpre).Insert()
            Else
                lsTablas(iDirEmpre).Update()
            End If

            If lsTablas(iDirEmpre).Status <> 0 Then
                sbERRORES(lsTablas(iDirEmpre), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDirEmpre).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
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
            If fnControlBloqueos(iDirEmpre, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iDirEmpre).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iDirEmpre).Fila("Nombre").ToString
            aAlf(1).Text = lsTablas(iDirEmpre).Fila("Nombre_Empresa").ToString
            aAlf(2).Text = lsTablas(iDirEmpre).Fila("Direccion").ToString
            aAlf(3).Text = lsTablas(iDirEmpre).Fila("Poblacion").ToString
            aAlf(4).Text = lsTablas(iDirEmpre).Fila("C_Postal").ToString
            aAlf(5).Text = lsTablas(iDirEmpre).Fila("Provincia").ToString
            aAlf(6).Text = lsTablas(iDirEmpre).Fila("Telefono").ToString
            aAlf(7).Text = lsTablas(iDirEmpre).Fila("Fax").ToString

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iDirEmpre).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iDirEmpre).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iDirEmpre).MoveFrist()

            If lsTablas(iDirEmpre).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iDirEmpre), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iDirEmpre).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iDirEmpre).MoveFrist()
            Else
                lsTablas(iDirEmpre).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iDirEmpre).MoveNext()
            End If

            If lsTablas(iDirEmpre).Status <> 0 And lsTablas(iDirEmpre).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iDirEmpre), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iDirEmpre).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iDirEmpre).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iDirEmpre).MoveLast()

            If lsTablas(iDirEmpre).Status <> 0 And lsTablas(iDirEmpre).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iDirEmpre), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
