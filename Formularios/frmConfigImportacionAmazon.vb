Public Class frmConfigImportacionAmazon



#Region "Definiciones"
    Dim peF2Cli As ePermisosEspeciales


    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    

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



#Region "Alf"

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sbLeerCliente()
                        aAlf(vIndice).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub



    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
                If aAlf(vIndice).Text = "" Then aAlf(0).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                sbLeerCliente()
        End Select

    End Sub


#End Region



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                   
                    If MsgBox("¿Grabar configuración?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    sbGrabar()
                    Close()
                    Exit Select

                Case 1 'SALIR                                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSicoEMail = Nothing
            vSalir = False
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            sbMirarPermisosEspeciales() 'lopd

            '---- cargar series --------
            Dim vSQL As String = "select Serie FROM " & lsTablas(iNDocE).Tabla_Parseada & " order by serie"
            Try
                lsTablas(iNDocE).Lector_Cargar(vSQL)
                If IsNothing(lsTablas(iNDocE).Lector) = False Then
                    Do Until lsTablas(iNDocE).Lector.Read = False
                        aCbo(0).Items.Add(lsTablas(iNDocE).Lector("serie"))
                    Loop
                    If aCbo(0).Items.Count > 0 Then aCbo(0).SelectedIndex = 0
                End If
            Catch ex As Exception
                sbOnERROR(Name, "Cargando series.", ex.ToString)
            End Try

            If IsNothing(lsTablas(iNDocE).Lector) = False Then lsTablas(iNDocE).Lector_Cerrar()
            '-----------------------------------------------

            '---- LEER SERIE ------------------------------------------------------------------------------
            Dim vSer As String = fnConfigImportacionAmazon(False, eConfigImportacionAmazon.Serie, "")
            Dim idx As Short = aCbo(0).FindStringExact(vSer)
            If idx >= 0 Then aCbo(0).SelectedIndex = idx
            '------------------------------------------------------------------------------------------------

            '---- LEER CLIENTE -----------------------------------------------------------------
            pnDesCliente.Text = ""
            aAlf(0).Text = fnConfigImportacionAmazon(False, eConfigImportacionAmazon.Cliente).Trim
            sbLeerCliente()
            '--------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



    '==================================================================================================================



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

    Private Sub sbGrabar()

        Try

            '=============================================================================
            'comprobar datos
            '=============================================================================
            If aCbo(0).Text = "" Then
                MsgBox("No hay 'Serie' seleccionada.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            If aAlf(0).Text = "" Then
                MsgBox("No hay 'Cliente' seleccionado.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If
            '=============================================================================

            fnConfigImportacionAmazon(True, eConfigImportacionAmazon.Serie, aCbo(0).Text)
            fnConfigImportacionAmazon(True, eConfigImportacionAmazon.Cliente, aAlf(0).Text)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 15, 4)

    End Sub

    Private Sub sbLeerCliente()

        pnDesCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(0).Text & "'")
        If lsTablas(iCli).Status <> 0 Then aAlf(0).Text = ""

    End Sub
#End Region



End Class
