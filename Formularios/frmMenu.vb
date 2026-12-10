
Public Class frmMenu



#Region "Declaraciones"
    Dim WithEvents vSicoEMail As New SicoRed.Inet.SicoEmail
    Dim vIcoNo As Icon
    Dim vIconoLeido As IntPtr
    Dim vSumaAnchoBarra As Double
    Dim vIndice As Integer = 0

#End Region



#Region "Cambios para portada"

    'MOD PORTADA
    Private WithEvents tmrPortada As New Timer()    
    Private portadaFin As DateTime
    Private WithEvents frm_Portada As frmPortada
    Private bCerradoSplash As Boolean = False    
    Private bVerMensajesEnPortada As Boolean = True

    Sub InicializaSplash()

        Try
            bCerradoSplash = False

            sbConfiguracionInicialVariables()

            Me.Visible = False

            portadaFin = DateTime.Now.AddSeconds(2)

            '-CREAR UN OBJETO PARA EL FRMPORTADA (EVITAR LLAMAR AL FORMULARIO, LEVANTA EL MDI)
            frm_Portada = New frmPortada()

            '***************************************************
            'PARA QUE SE CARGEN LAS IMPRESORAS Y ESTEN YA EN MEMORIA
            'frmDialogoImpresion.RecuperarImpresoras(True, False)
            'frmImpresoras.RecuperarImpresoras_Portada(True, False) #descomentar#
            '***************************************************

            frm_Portada.Show()
            Application.DoEvents()

            tmrPortada.Interval = 1000
            tmrPortada.Enabled = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub FinalizaSplash()

        Try            
            bCerradoSplash = True
            tmrPortada.Enabled = False
            frm_Portada.Dispose()

            Timer1.Enabled = True

            '========================================================================================================================================
            'SI HACEIS ESTO, Y LA BARRA DE WINDOWS NO ESTA ABAJO, NO SE COLOCA BIEN, SE ESCONDE LA BARRA DE ARRIBA Y NO SE PUEDE MOVER EL FORMULARIO        
            '========================================================================================================================================
            Me.Visible = True
            'Me.Moveable = False
            'Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedSingle
            '========================================================================================================================================

            '========================================================================================================================================
            'CON ESTO SE AJUSTA AL ESPACIO DEL ESCRITORIO
            '========================================================================================================================================
            Me.Height = Screen.PrimaryScreen.WorkingArea.Height
            Me.Width = Screen.PrimaryScreen.WorkingArea.Width
            Me.Location = Screen.PrimaryScreen.WorkingArea.Location
            '========================================================================================================================================

            sbCreateStatusBarPanels()

            picLogoSico.Visible = False

            '====================================================================================================
            'COMPROBAR SI ESTA CONFIGURADA LA CADENA DE CONEXION
            '====================================================================================================
            If vConfig.CadenaConexion.Trim = "" Then
                vTraspasa2 = "INICIO"
                frmConfigConexionDatos.ShowDialog(Me)
                frmConfigConexionDatos = Nothing
                vTraspasa2 = ""
                If vConfig.CadenaConexion.Trim = "" Then End
            End If
            '====================================================================================================



            '''''====================================================================================================
            '''''COMPROBAR SI HAY ACTUALIZACIONES DE TABLAS
            '''''====================================================================================================
            ''''Try
            ''''    sbActualizarTablas()
            ''''Catch ex As Exception
            ''''    sbOnERROR(Name, ex.Message, "[Actualizar tablas] - " & ex.ToString)
            ''''End Try
            '''''====================================================================================================



            '====================================================================================================
            'COMPROBAR SI SE EJECUTA CON ALGUN PARAMETRO
            '====================================================================================================
            If My.Application.CommandLineArgs.Count > 0 Then
                sbLeer_Datos_Empresa()

                vParametro = My.Application.CommandLineArgs.Item(0).ToString.Trim.ToUpper

                Select Case vParametro
                    Case strParametrosInicio.Alimentacion, strParametrosInicio.Llenado, strParametrosInicio.Tester, strParametrosInicio.Embalaje, strParametrosInicio.Embalaje & "2"
                        Me.Visible = False

                        AbreForm(frmSelecOperario, True)
                        frmSelecOperario.Dispose()
                        End



                    Case strParametrosInicio.Carenados 'FABRICACION DE CARENADOS
                        AbreForm(frmSelecCarenados, True)
                        frmSelecCarenados.Dispose()



                    Case strParametrosInicio.VerificaActualizacion 'verifica si hay actualizacion del .exe pendiente 'D2-162
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Comprobando actualizaciones disponibles...", False)

                        Dim vEstadoActualizacion As String = fnComprobarActualizacion()

                        If vEstadoActualizacion = strEstadoActualizacion.Pendiente Or vEstadoActualizacion = strEstadoActualizacion.Actualizado Then
                            With vSicoEMail
                                .ServidorSMTP = "smtp.sico.es"
                                .SSL = False
                                .PuertoSMTP = 25
                                .Usuario = "sbp0854"
                                .Codigo = "sicojafg"
                                .De = "internet@sico.es"
                                .Para = "pablo.soporte@sico.es"
                                .CC = ""
                                .CCO = ""
                                .ContentType = ""
                                .ConfirmacionLectura = False

                                If vEstadoActualizacion = strEstadoActualizacion.Pendiente Then
                                    .TituloCorreo = "Actualizacion de FARHO pendiente"
                                    .CuerpoCorreo = "Actualizacion pendiente de SicoGestPyme.exe"
                                Else
                                    .TituloCorreo = "Actualizacion de FARHO realizada"
                                    .CuerpoCorreo = "Actualizacion de SicoGestPyme.exe realizada."
                                End If

                                .CuerpoCorreoHTML = .CuerpoCorreo.Replace(ControlChars.CrLf, "<BR>")

                                .EnviarCorreo()
                            End With
                        End If

                        Threading.Thread.Sleep(2000)

                        sbMostrarMensaje(eTipoMensaje.Info, False)

                        End



                    Case Else
                        MsgBox("Parámetro '" & vParametro & "' no valido." & vbCrLf & vbCrLf & "Parámetros admitidos:" & vbCrLf & "      [" & strParametrosInicio.Carenados & "]: Fabricación de Carenados." & vbCrLf &
                                                                                                                                  "      [" & strParametrosInicio.Alimentacion & "]: Fase de Alimentación." & vbCrLf &
                                                                                                                                  "      [" & strParametrosInicio.Llenado & "]: Fase de Llenado." & vbCrLf &
                                                                                                                                  "      [" & strParametrosInicio.Tester & "]: Fase de Tester." & vbCrLf &
                                                                                                                                  "      [" & strParametrosInicio.Embalaje & "]: Fase de Embalaje.", MsgBoxStyle.Information)
                        End
                End Select
            Else
                '                '======================================================================================================            
                '                'INICIAR EL SERVICIO "FabricacionAluminio"
                '                '======================================================================================================
                '                If Environment.UserName().ToUpper = "ADMINISTRADOR" Then
                '                    If fnControlServicios("FabricacionAluminio", eAccionesServicios.Iniciar) = "0" Then 'no existe el servicio
                '                        Dim vInstalarServicioConexiones As Boolean = True

                '                        If IO.File.Exists(vDirectorio & "\InstallUtil.exe") = False Then
                '                            vInstalarServicioConexiones = False
                '                            sbGrabarSicoLog(Name, "Error al instalar el servicio 'Fabricacion de aluminio'. Falta el archivo 'InstallUtil.exe'.")
                '                            MsgBox("Error al instalar el servicio 'Fabricación de aluminio'." & vbCrLf & "Falta el archivo 'InstallUtil.exe'.", MsgBoxStyle.Critical)
                '                        End If

                '                        If IO.File.Exists(vDirectorio & "\ServicioFabricacionAluminio.exe") = False Then
                '                            vInstalarServicioConexiones = False
                '                            sbGrabarSicoLog(Name, "Error al instalar el servicio 'Fabricación de aluminio'. Falta el archivo 'ServicioFabricacionAluminio.exe'.")
                '                            MsgBox("Error al instalar el servicio 'Fabricacion de aluminio'." & vbCrLf & "Falta el archivo 'ServicioFabricacionAluminio.exe'.", MsgBoxStyle.Critical)
                '                        End If

                '                        If vInstalarServicioConexiones = True Then
                '                            Shell(vDirectorio & "\InstallUtil ServicioFabricacionAluminio.exe")
                '                            'fnEsperarFinEjecucion(vDirectorio & "\InstallUtil ServicioConexionesSicolares.exe")
                '                            'fnEsperarFinEjecucion(vDirectorio & "\InstallUtil.exe")
                '                            Dim vIntentosEspera As Integer = 5
                'gtEsperarServicio:
                '                            Threading.Thread.Sleep(3000)

                '                            If fnControlServicios("FabricacionAluminio", eAccionesServicios.Iniciar) = "0" Then
                '                                vIntentosEspera = vIntentosEspera - 1
                '                                If vIntentosEspera > 0 Then GoTo gtEsperarServicio
                '                                MsgBox("El servicio 'Fabricación de aluminio' no se pudo iniciar." & vbCrLf & vbCrLf & "Probar una de las siguientes opciones:" & vbCrLf & "  1.- Ejecutar SicoGestPyme en modo administrador." & vbCrLf & "  2.- Configurar el servico 'Fabricación de aluminio' de la siguiente manera:" & vbCrLf & "      - Tipo de inicio: Automático" & vbCrLf & "      - Iniciar sesión: Con una cuenta de administrador." & vbCrLf & "      - (Esta opción requiere reiniciar el equipo).", MsgBoxStyle.Exclamation)
                '                                End
                '                            End If
                '                        End If
                '                    End If
                '                End If
                '                '======================================================================================================

                Application.DoEvents()
                frmEmpresaActiva.ShowDialog()
                Application.DoEvents()
            End If
            '====================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Private Sub tmrPortada_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles tmrPortada.Tick
        If DateTime.Compare(DateTime.Now, portadaFin) >= 0 Then
            If bCerradoSplash Then Exit Sub 'lo ha cerrado el usuario            
            FinalizaSplash()
        End If
    End Sub

    Private Sub frm_Portada_Formulario_Cerrando() Handles frm_Portada.Formulario_Cerrando
        If bCerradoSplash Then Exit Sub 'lo ha cerrado el timer
        FinalizaSplash()
    End Sub

#End Region



#Region "Formulario"

    Private Sub frmMenu_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        '' NOTA. Eduardo (12/06/2013)
        ' Lo que en Vb6 haciamos en el Activate de los formularios, ahora hay que hacerlo en el Shown.
        ' Si se pone aqui, se ejecuta antes de que se muestre el formulario.
        ' si se pone en el Shown, se ejecuta cuando se muestra el formulario.

        If vTraspasa = "TERMINA" Then Me.Close()

    End Sub

    Private Sub frmMenu_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed

        Try
            sbCerrarTablas(Me)
            fnCerrarConexionGeneral()
            sbGrabarAccionUsuario(Name, "Aplicación cerrada.", vCodOper)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmMenu_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

        Try
            '---- controlar si hay algun formulario abierto ------------------------------        
            If Application.OpenForms.Count > 1 Then Exit Sub
            '-----------------------------------------------------------------------------



            '==================================================================================
            'CONFIGURADOR DEL LISTADOR DE MAESTROS
            '==================================================================================
            If e.KeyCode = Keys.L And e.Control Then 'Control+L
                AbreForm(frmConfigListadorMaestros, True)
                frmConfigListadorMaestros.Dispose()
                Exit Sub
            End If
            '==================================================================================



            '===========================================     
            'SQLHelp
            '==================================================================================
            If e.KeyCode = Keys.H And e.Control And e.Alt Then 'Control+Alt+H
                Cursor = Cursors.WaitCursor
                Dim frmSHConfigConexionDatos_ As New SQLHelp.frmSHConfigConexionDatos()
                AbreForm(frmSHConfigConexionDatos_, True)
                frmSHConfigConexionDatos_.Dispose()
                Cursor = Cursors.Default
            End If
            '==================================================================================


            '==================================================================================

            If e.KeyCode = Keys.S And e.Control And e.Alt Then 'Control+Alt+H
                AbreForm(frmAjusteStockInicial, False, True, Me)
                Exit Sub
            End If



            If e.KeyCode = 20 Or e.KeyCode = 144 Then
                sbPon_Teclas()
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmMenu_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.Visible = False

        Try

            'Try
            '    If Not SicoClases.Servicios.ServiceInstaller.ServicioEnEjecucion("MSSQL$SQLEXPRESS") Then
            '        SicoClases.Servicios.ServiceInstaller.StartService("MSSQL$SQLEXPRESS")
            '    End If
            'Catch ex As Exception
            '    MessageBox.Show("No se puede iniciar el servicio de la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    Application.Exit()
            '    Exit Sub
            'End Try



            '******************************************
            'CONFIGURACION MDI
            'PARA VER LAS CONFIGURACIONES DEL MDI, EN EL DISEÑADOR, AGRUPAR LAS PROPIEDADES POR GRUPO,Y NO POR ORDEN ALFABETICO
            '*IconoDefecto = True 'Pone por defecto el icono de SICO en la ventana de windows, o si no se puede llamar a AsignaIconoDefecto() para hacer los mismo
            '*ContendorForms_AnchoBorde = 1 'Ancho del borde para el recuadro del contendor de MDI (Valor defecto)
            '*ContendorForms_ColorBorde = Color.Black 'Color del borde (Valor defecto)
            '*ContendorForms_DibujaBevel = True ' Dibuja el border (Valor defecto)
            PanelIzquierdo_Ancho = 50 'Ancho de la barra lateral
            '-----------------------------------------------------------
            'METODOS DEL FORMULARIO
            'AsignaIconoDefecto() 'Pone por defecto el icono de SICO en la ventana de windows, HACE LO MISMO QUE IconoDefecto si asigna a true no hace falta usar esta
            'AbreForm(formulario,False) 'ABRE EL FORMULARIO PASADO Y LO CONFIGURA DENTRO DEL MDI            
            'SetBevel(Me,False) 'SE PUEDE AJUSTAR EL BEVEL DEL MDI ASI, AUNQUE ASIGNANDO LA PROPIEDAD HACE LO MISMO
            'CierraFormularios() 'CIERRAR TODOS LOS FORMULARIO
            'CierraFormularios("Clientes") 'CIERRA LOS FORMULARIOS QUE CONTENGAN "Clientes"
            'CierraFormularios("","Clientes") 'CIERRA TODOS LOS FORMULARIOS, MENOS LO QUE CONTENGAS "Clientes"

            'PosicionaVerticalFormulario() 'ORGANIZA TODAS LAS VENTANAS DEL MDI DE FORMA VERTICAL
            'PosicionaHorizontalFormulario() 'ORGANIZA TODAS LAS VENTANAS DE POSICION HORIZONTAL
            '-----------------------------------------------------------
            'EVENTOS DEL FORMULARIO
            'Hay 4 eventos. Click y DobleClick en la barra de tareas y Abrir y Cerrar formularios
            'SICOMDIForm_FormAbierto 'EVENTO AL ABRIR UN FORMULARIO
            'SICOMDIForm_FormCerrado 'EVENTO AL CERRAR UN FORMULARIO
            'SICOMDIForm_PanelIzquiedo_OnClick 'CLICK PANEL
            'SICOMDIForm_PanelIzquiedo_OnDoubleClick 'DOBLECLICK EN EL PANEL
            '
            '******************************************


            ' ** Esto devuelve donde esta el Exe pero en fuente va a bin/debug que no vale
            'vDirectorio = System.Environment.CurrentDirectory()

            'vTempDirectorio = System.IO.Path.GetTempPath() ' Obtiene el directorio temporal        


            ' * Si se hace como en vb6 el visible=false, no se ejecuta el form_load del formulario.
            ' * Hay que hacer el Show y ocultarlo    



            '********************************
            'MOD PORTADA

            Me.Size = New Size(0, 0)
            Me.Location = New Point(-1000, -1000)


            InicializaSplash()
            '********************************

            sbCarga_Provincias()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmMenu_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        If Not bCerradoSplash Then
            Me.Visible = False
        End If
        Exit Sub
    End Sub

#End Region



#Region "Timer"

    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Barra.Panels(5).Text = DateTime.Now.ToString("HH:mm")

        '---- Comprobar cierre automático de SicoGest -----------------------
        Try

            If IsNothing(vConfig.HoraCierreSicoGest) = False Then
                If vConfig.HoraCierreSicoGest.Split("|").Count > 1 Then
                    If Now.ToString("HH:mm") >= vConfig.HoraCierreSicoGest.Split("|")(0) And Now.ToString("HH:mm") <= vConfig.HoraCierreSicoGest.Split("|")(1) Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Ejecutando tareas de mantenimiento..." & vbCrLf & vbCrLf & "Hora fin: " & vConfig.HoraCierreSicoGest.Split("|")(1) & "h.", False, Color.Red)
                        Threading.Thread.Sleep(10000)
                        sbMostrarMensaje(eTipoMensaje.Info, False)
                        End
                    End If
                End If
            Else
                Timer1.Enabled = False
                sbGrabarSicoLog(Name, "Error al leer HoraCierreSicoGest.", "[vConfig.HoraCierreSicoGest=Nothing]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '--------------------------------------------------------------------

    End Sub

#End Region



#Region "Eventos Barra Status"
    Private Sub Barra_PanelClick(ByVal sender As Object, ByVal e As System.Windows.Forms.StatusBarPanelClickEventArgs) Handles Barra.PanelClick
        Select Case Barra.Panels.IndexOf(e.StatusBarPanel)
            Case 3
                ' Pulsar Imagen de Cambio de Año
                '---- controlar si hay algun formulario abierto ------------------------------        
                If Application.OpenForms.Count > 1 Then
                    MsgBox("No es posible el cambio de año con ventanas abiertas.", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If
                '-----------------------------------------------------------------------------

                AbreForm(frmCambiaAno, True)
                frmCambiaAno.Dispose()

                Application.DoEvents()
                Cursor = Cursors.WaitCursor
                Barra.Panels(2).Text = "Ejercicio: " + vAnoCurso

                sbPoneLocationTablas()
                Cursor = Cursors.Default

                If vConfig.SistemaFiscalInternacional = True Then
                    vConfig.FechaIniEjercicio = vAnoCurso & "0401"
                    vConfig.FechaFinEjercicio = SDbl(vAnoCurso) + 1 & "0331"
                Else
                    vConfig.FechaIniEjercicio = vAnoCurso & "0101"
                    vConfig.FechaFinEjercicio = vAnoCurso & "1231"
                End If

        End Select

    End Sub
#End Region



#Region "Menus"

    Private Sub menuMaestros_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMaestros_00.Click, mnuMaestros_01.Click, mnuMaestros_02.Click, mnuMaestros_03.Click, mnuMaestros_04.Click, mnuMaestros_05.Click, mnuMaestros_06.Click, mnuMaestros_07.Click, mnuMaestros_08.Click, mnuMaestros_09.Click, mnuMaestros_10.Click, mnuMaestros_11.Click, mnuMaestros_12.Click, mnuMaestros_13.Click, mnuMaestros_14.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuMaestros(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuAlmacen_Click(sender As System.Object, e As System.EventArgs) Handles mnuAlmacen_00.Click, mnuAlmacen_01.Click, mnuAlmacen_02.Click, mnuAlmacen_03.Click, mnuAlmacen_04.Click, mnuAlmacen_05.Click, mnuAlmacen_06.Click, mnuAlmacen_07.Click, mnuAlmacen_09.Click, mnuAlmacen_10.Click, mnuAlmacen_11.Click, mnuAlmacen_13.Click, mnuAlmacen_14.Click, mnuAlmacen_15.Click, mnuAlmacen_16.Click, mnuAlmacen_17.Click, mnuAlmacen_18.Click, mnuAlmacen_19.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuAlmacen(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuRecuentos_Click(sender As System.Object, e As System.EventArgs) Handles mnuRecuentos_00.Click, mnuRecuentos_01.Click, mnuRecuentos_02.Click, mnuRecuentos_03.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuRecuentos(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub menuTrazabilidad_Click(sender As System.Object, e As System.EventArgs) Handles mnuTrazabilidad_00.Click, mnuTrazabilidad_01.Click, mnuTrazabilidad_02.Click, mnuTrazabilidad_03.Click, mnuTrazabilidad_04.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuTrazabilidad(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub menuOfertas_Click(sender As System.Object, e As System.EventArgs) Handles mnuOfertas_00.Click, mnuOfertas_01.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuOfertas(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub menuPProveedores_Click(sender As System.Object, e As System.EventArgs) Handles menuPProveedores_00.Click, menuPProveedores_01.Click, menuPProveedores_02.Click, menuPProveedores_03.Click, menuPProveedores_04.Click, menuPProveedores_05.Click, menuPProveedores_06.Click, menuPProveedores_07.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuPedProveedores(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuPCli_Click(sender As System.Object, e As System.EventArgs) Handles mnuPCli_00.Click, mnuPCli_01.Click, mnuPCli_02.Click, mnuPCli_03.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuPedClientes(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuFacturacion_Click(sender As Object, e As EventArgs) Handles mnuFacturacion_00.Click, mnuFacturacion_01.Click, mnuFacturacion_02.Click, mnuFacturacion_03.Click, mnuFacturacion_04.Click, mnuFacturacion_05.Click, mnuFacturacion_06.Click, mnuFacturacion_07.Click, mnuFacturacion_08.Click, mnuFacturacion_09.Click, mnuFacturacion_10.Click, mnuFacturacion_11.Click, mnuFacturacion_12.Click, mnuFacturacion_13.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuFacturacion(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuRecibos_Click(sender As Object, e As EventArgs) Handles mnurecibos_00.Click, mnurecibos_01.Click, mnurecibos_02.Click, mnurecibos_03.Click, mnurecibos_04.Click, mnurecibos_05.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuRecibos(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub mnuventas_Click(sender As Object, e As EventArgs) Handles mnuAlbaranes_00.Click, mnuAlbaranes_01.Click, mnuAlbaranes_02.Click, mnuAlbaranes_03.Click, mnuAlbaranes_04.Click, mnuAlbaranes_05.Click, mnuAlbaranes_06.Click, mnuAlbaranes_07.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuVentas(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuCaja_Click(sender As Object, e As EventArgs) Handles menuCaja_00.Click, menuCaja_01.Click, menuCaja_02.Click, menuCaja_03.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuCaja(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuFABRICACION_Click(sender As Object, e As EventArgs) Handles menuFabricacion_00.Click, menuFabricacion_01.Click, menuFabricacion_02.Click, menuFabricacion_03.Click, menuFabricacion_04.Click, menuFabricacion_05.Click, menuFabricacion_06.Click, menuFabricacion_07.Click, menuFabricacion_08.Click

        Try

            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuFabricacion(vIndice)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuExpedicion_Click(sender As Object, e As EventArgs) Handles mnuExpediciones_00.Click, mnuExpediciones_01.Click, mnuExpediciones_02.Click

        Try

            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuExpedicion(vIndice)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuReparaciones_Click(sender As Object, e As EventArgs) Handles mnuReparaciones_00.Click, mnuReparaciones_01.Click

        Try

            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuReparaciones(vIndice)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuEstadisticas_Click(sender As Object, e As EventArgs) Handles mnuEstadistica_00.Click, mnuEstadistica_01.Click, mnuEstadistica_02.Click, mnuEstadistica_03.Click, mnuEstadistica_04.Click, mnuEstadistica_05.Click, mnuEstadistica_06.Click, mnuEstadistica_07.Click, mnuEstadistica_08.Click, mnuEstadistica_09.Click, mnuEstadistica_10.Click, mnuEstadistica_11.Click, mnuEstadistica_12.Click, mnuEstadistica_13.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuEstadisticas(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuUtilidades_Click(sender As System.Object, e As System.EventArgs) Handles mnuUtilidades_00.Click, mnuUtilidades_03.Click, mnuUtilidades_04.Click, mnuUtilidades_05.Click, mnuUtilidades_06.Click, mnuUtilidades_07.Click, mnuUtilidades_08.Click, mnuUtilidades_09.Click, mnuUtilidades_10.Click, mnuUtilidades_11.Click, mnuUtilidades_12.Click, mnuUtilidades_13.Click, mnuUtilidades_14.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuUtilidades(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuCierre_Click(sender As System.Object, e As System.EventArgs) Handles mnuCeirre_00.Click, mnuCeirre_01.Click
        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuCierre(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuConfiguracionDocumentos_Click(sender As System.Object, e As System.EventArgs) Handles mnuConfigDoc_00.Click, mnuConfigDoc_01.Click, mnuConfigDoc_02.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuConfigDocumentos(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuEtiquetas_Click(sender As System.Object, e As System.EventArgs) Handles mnuetiquetas_00.Click, mnuetiquetas_01.Click

        Try
            vIndice = CInt(Val(fnRight(CType(sender, ToolStripMenuItem).Name, 2)))
            sbMenuEtiquetas(vIndice)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuSalir_Click(sender As System.Object, e As System.EventArgs) Handles menuSalir.Click
        Me.Close()
    End Sub

    Private Sub menuAcercaDe_Click(sender As System.Object, e As System.EventArgs) Handles menuAcercaDe.Click

        Try

            Cursor = Cursors.WaitCursor
            AbreForm(frmAcercaDe, True, True)
            frmAcercaDe.Dispose()
            Cursor = Cursors.Default

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "SicoMail"

    Private Sub vSicoEMail_SendFail(Mensaje As String) Handles vSicoEMail.SendFail
        sbGrabarSicoLog(Name, "Error al enviar email de aviso de seguridad", Mensaje)
    End Sub

    Private Sub vSicoEMail_SendSuccesfull(Mensaje As String) Handles vSicoEMail.SendSuccesfull
        sbGrabarSicoLog(Name, "Email de aviso de seguridad enviado.", "[Para=" & vSicoEMail.Para & "]")
    End Sub

#End Region



    '============================================================================================



#Region "Funciones"


#End Region



#Region " Procedimientos"

    Private Sub sbConfiguracionInicialVariables()

        Try
            vDirectorio = Application.StartupPath() 'Ruta aplicacion
            vDirectorioTemp = System.IO.Path.GetTempPath() 'Directorio temporal            
            vINIDatos.Filename = vDirectorio & "\" & vNombreINIDatos

            sbLeerCadenaConexion()



            '================================================================================================================================
            'COMPROBAR SI TIENE SICONTA
            '================================================================================================================================
            vExisteSiconta = fnExisteBD("Sicontapyme")
            menuSiconta.Visible = vExisteSiconta

            If vExisteSiconta = True Then
                vDirectorioSiconta = My.Computer.Registry.GetValue("HKEY_USERS\.Default\SoftWare\Sico\SicontaPyme", "Directorio SicontaPyme", "")
                fnAbrirConexionSiconta()
            End If
            '================================================================================================================================



            '=========================================================================================================================
            'CARGAR CONFIGURACIONES LOCALES DEL EQUIPO
            '=========================================================================================================================
            Try

                sbLeerConfigLocales()

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString, "[LeerConfigLocales]")
            End Try
            '=========================================================================================================================



            '================================================================================================================================
            'LEER CONFIGURACIONES GENERALES
            '(Para todas las empresas)
            '================================================================================================================================
            Try

                sbLeerConfigGenerales()

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString, "[LeerConfigGenerales]")
            End Try
            '================================================================================================================================



            ObtenerIdentificadorBloqueos()

            Me.Visible = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCreateStatusBarPanels()

        Try
            '---- Establecer el ancho de los paneles ---------------------------
            'Establecer la propiedad AutoSize de los paneles.
            Barra.Panels(1).Width = 300
            Barra.Panels(2).Width = 100
            Barra.Panels(3).Width = 30
            Barra.Panels(4).Width = 100
            Barra.Panels(5).Width = 80
            Barra.Panels(6).Width = 50
            Barra.Panels(7).Width = 35

            ' Alinea el texto
            Barra.Panels(0).Alignment = HorizontalAlignment.Left
            Barra.Panels(1).Alignment = HorizontalAlignment.Left
            Barra.Panels(2).Alignment = HorizontalAlignment.Center
            Barra.Panels(3).Alignment = HorizontalAlignment.Center
            Barra.Panels(4).Alignment = HorizontalAlignment.Center
            Barra.Panels(5).Alignment = HorizontalAlignment.Center
            Barra.Panels(6).Alignment = HorizontalAlignment.Center
            Barra.Panels(7).Alignment = HorizontalAlignment.Center

            'Establecer la propiedad BorderStyle de los paneles.
            Barra.Panels(0).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(1).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(2).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(3).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(4).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(5).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(6).BorderStyle = StatusBarPanelBorderStyle.Raised
            Barra.Panels(7).BorderStyle = StatusBarPanelBorderStyle.Raised

            Barra.Panels(0).Text = "Empresa Activa: "
            Barra.Panels(1).Text = "Usuario: "
            Barra.Panels(2).Text = "Ejercicio: "


            Barra.Panels(4).Text = DateTime.Now.ToString("dd/MM/yyyy")
            Barra.Panels(5).Text = DateTime.Now.ToString("HH:mm")

            sbPon_Teclas()

            vSumaAnchoBarra = 0
            For i = 1 To Barra.Panels.Count - 1 : vSumaAnchoBarra = vSumaAnchoBarra + Barra.Panels(i).Width : Next i
            Barra.Panels(0).Width = CInt(Barra.Width - vSumaAnchoBarra - 25)
            Barra.Panels(7).Width = Barra.Panels(7).Width + 25

            Barra.ShowPanels = True

            Barra.Panels.Item(0).ToolTipText = vDirectorio

            Barra.ShowPanels = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuAlmacen(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Articulos                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmArticulos, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Familias                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFamilias, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Almacenes                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmAlmacenes, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'Residuos                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmResiduos, False, True, Me)
                    Cursor = Cursors.Default



                Case 4 'Tarifas                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmTarifas, False, True, Me)
                    Cursor = Cursors.Default



                Case 5 'Listado PVP                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmListadoPVP, False, True, Me)
                    Cursor = Cursors.Default



                Case 6 'Descuentos de Clientes                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmDescuentosClientes, False, True, Me)
                    Cursor = Cursors.Default



                Case 7 'Traspaso almacenes                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmTraspasoAlmacenes, False, True, Me)
                    Cursor = Cursors.Default



                Case 9 'Informe inventario                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 14) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfInventario, False, True, Me)
                    Cursor = Cursors.Default


                Case 10 'Inventario para pedidos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 15) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfInventarioParaPedidos, False, True, Me)
                    Cursor = Cursors.Default


                Case 11 'Artículos en situación mínima o máxima                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 16) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfMinimoMaximo, False, True, Me)
                    Cursor = Cursors.Default

                Case 13 'Variación de Precios                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 18) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmVariacionPrecios, False, True, Me)
                    Cursor = Cursors.Default



                Case 14 ' Supresión de Referencias
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 22) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmSupresionreferencia, False, True, Me)
                    Cursor = Cursors.Default



                Case 15 ' Impresión Etiquetas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 20) = False Then Exit Sub
                    sbCargaClavesEtiquetas()
                    ImpresionEtiquetas.Etiquetas.Inicializar_Imprime_Etiquetas_Barras(vConfig.CadenaConexion, "", vCodEmpre & "CabeceraEtiquetas", vCodEmpre & "DetalleEtiquetas")
                    ImpresionEtiquetas.Etiquetas.sbCargaClaves(tbClaveEtiquetas)
                    ImpresionEtiquetas.Etiquetas.Tablas_Disenador.Add(New SicoClases.General.ValorPar(vCodEmpre & vAnoCurso & "Articulos", "Articulos"))
                    ImpresionEtiquetas.Etiquetas.vModoBusqueda = vModoBusqueda
                    ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.vDirectorio = vDirectorio
                    ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Iart = iArt
                    ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Asignar_lsTablas(lsTablas)
                    ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Show()



                Case 16 ' Seguimiento de Articulos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 17) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfABC, False, True, Me)
                    Cursor = Cursors.Default



                Case 17 'Modificación de Precios                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 19) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmModificaPrecios, False, True, Me)
                    Cursor = Cursors.Default



                Case 18 'informe de reciclaje
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 23) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfReciclaje, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuRecuentos(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'asignacion de recuentos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 27) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmAsignacionRecuento, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Validación de recuentos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 28) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmValidacionRecuentos, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'informe de recuentos validados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 29) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfRecuentosValidados, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'borrar recuentos validados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 30) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBorrarRecuentoValidado, False, True, Me)
                    Cursor = Cursors.Default

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuConfigDocumentos(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Configuracion de Documentos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 3) = False Then Exit Sub

                    Informes.Impresos.Inicializar_Configura_Documentos(vConfig.CadenaConexion, "", True, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto) ' "PDFCreator")                    
                    sbCargaTablaImpresos()
                    Try
                        Informes.Impresos.Configura_Documentos.Show()
                    Catch ex As Exception

                    End Try




                Case 1 'Configuración de Ticket
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 4) = False Then Exit Sub
                    CargaTablaTickets()
                    ImpresionTickets.ImpresionTickets.NombreTablasCabecera = vCodEmpre & ImpresionTickets.ImpresionTickets.TablaCabecera_NombreDefecto
                    ImpresionTickets.ImpresionTickets.NombreTablasDetalles = vCodEmpre & ImpresionTickets.ImpresionTickets.TablaDetalle_NombreDefecto
                    ImpresionTickets.ImpresionTickets.NombreTablasTextos = vCodEmpre & ImpresionTickets.ImpresionTickets.TablaTextos_NombreDefecto

                    ImpresionTickets.ImpresionTickets.Inicializar_Configura_Documentos(vConfig.CadenaConexion, "", True)

                    ImpresionTickets.ImpresionTickets.Configura_Documentos.Show()



                Case 2 'Duplicación de documentos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 5) = False Then Exit Sub
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuEtiquetas(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Configuracion de Etiquetas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 6) = False Then Exit Sub
                    ImpresionEtiquetas.Etiquetas.Inicializar_Configura_Etiquetas(vConfig.CadenaConexion, vImpresoraPorDefecto, True, vCodEmpre & "CabeceraEtiquetas", vCodEmpre & "DetalleEtiquetas")

                    ImpresionEtiquetas.Etiquetas.Tablas_Disenador = vTablasEtiquetas
                    ImpresionEtiquetas.Etiquetas.Configura_Etiquetas.Show()


                Case 1 'Impresión Etiquetas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 7) = False Then Exit Sub
                    sbCargaClavesEtiquetas()
                    ImpresionEtiquetas.Etiquetas.Inicializar_Imprime_Etiquetas(vConfig.CadenaConexion, vImpresoraPorDefecto, vCodEmpre & "CabeceraEtiquetas", vCodEmpre & "DetalleEtiquetas")
                    ImpresionEtiquetas.Etiquetas.sbCargaClaves(tbClaveEtiquetas)
                    ImpresionEtiquetas.Etiquetas.Tablas_Disenador = vTablasEtiquetas
                    ImpresionEtiquetas.Etiquetas.vRestarLineasGrid = vRestarLineasGrid
                    ImpresionEtiquetas.Etiquetas.vModoBusqueda = vModoBusqueda
                    ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas.Show()


            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuMaestros(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Cambio de Empresa
                    '---- controlar si hay algun formulario abierto ------------------------------        
                    If Application.OpenForms.Count > 1 Then
                        MsgBox("No es posible el cambio de Empresa/Usuario con ventanas abiertas.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '-----------------------------------------------------------------------------

                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmEmpresaActiva, True, False, Me)
                    frmEmpresaActiva.Dispose()
                    Cursor = Cursors.Default



                Case 1 'Acceso de Usuarios
                    If vAccesoSupervisor = False Then
                        MsgBox("Acceso no permitido a usuario.", MsgBoxStyle.Exclamation, "Control de Accesos")
                        Exit Sub
                    End If

                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmAccesoUsuarios, True, True, Me)
                    frmAccesoUsuarios.Dispose()
                    Cursor = Cursors.Default



                Case 2 'Empresas                    
                    '---- controlar si hay algun formulario abierto ------------------------------        
                    If Application.OpenForms.Count > 1 Then
                        MsgBox("No es posible entrar en Empresas. Cerrar las ventanas abiertas.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '-----------------------------------------------------------------------------

                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmEmpresas, True, False, Me)
                    frmEmpresas.Dispose()
                    Cursor = Cursors.Default



                Case 3 'Clientes                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmClientes, False, True, Me)
                    Cursor = Cursors.Default



                Case 4 'Proveedores                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    Try
                        AbreForm(frmProveedores, False, True, Me)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.ToString, "Lin:890")
                    End Try
                    Cursor = Cursors.Default


                Case 5 'Acreedores                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmAcreedores, False, True, Me)
                    Cursor = Cursors.Default



                Case 6 'Operarios y Vendedores                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmVendedores, False, True, Me)
                    Cursor = Cursors.Default



                Case 7 'Formas de Pago                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFormasPago, False, True, Me)
                    Cursor = Cursors.Default



                Case 8 'Bancos                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBancos, False, True, Me)
                    Cursor = Cursors.Default



                Case 9 'Zonas                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmZonas, False, True, Me)
                    Cursor = Cursors.Default



                Case 10 'Sectores                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 9) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    'AbreForm(New frmSectores, False)
                    AbreForm(frmSectores, False, True, Me)
                    Cursor = Cursors.Default



                Case 11 'Agencias de Transporte                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 10) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmAgenciasTransporte, False, True, Me)
                    Cursor = Cursors.Default



                Case 12 'Compañias de Riesgo                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 11) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmCompRiesgo, False, True, Me)
                    Cursor = Cursors.Default



                Case 13 'Tipos de IVA                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 12) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmIVAS, False, True, Me)
                    Cursor = Cursors.Default

                Case 14 'Direcciones Empresa
                    If fnMira_Acceso(eTipoAcceso.Acceso, 0, 13) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmDirempre, False, True, Me)
                    Cursor = Cursors.Default

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuOfertas(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Ofertas                 
                    If fnMira_Acceso(eTipoAcceso.Acceso, 2, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    vNumeroOferta = ""
                    AbreForm(frmOfertas, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Informe Ofertas                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 2, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfOfertas, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuPedProveedores(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Pedidos Proveedores
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPedidosProveedores, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Consulta de Pedidos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConsultaPedidosPro, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Consulta de articulos pendientes de recibir
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmArticulosPendRec, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'Necesidades de compra
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmNecesidadesCompra, False, True, Me)
                    Cursor = Cursors.Default



                Case 4 'Informe de Pedidos realizados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfPedidosPro, False, True, Me)
                    Cursor = Cursors.Default



                Case 5 'Informe de Pedidos en Cartera
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfPedidosProCartera, False, True, Me)
                    Cursor = Cursors.Default



                Case 6 'Recepción de Compras / Pedidos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmRecepciones, False, True, Me)
                    Cursor = Cursors.Default

                Case 7 'Consulta Recepciones
                    If fnMira_Acceso(eTipoAcceso.Acceso, 3, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConsultaRecepciones, False, True, Me)
                    Cursor = Cursors.Default



            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuPedClientes(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Gestión de Pedidos de clientes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 15, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPedidosClientes, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Informe de pedidos de clientes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 15, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfPedidosCli, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Informe de pedidos de  clientes en cartera
                    If fnMira_Acceso(eTipoAcceso.Acceso, 15, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfPedidosCliCartera, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'importar pedidos de amazon
                    If fnMira_Acceso(eTipoAcceso.Acceso, 15, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmImportacionPedidosAmazon, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuVentas(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Ventas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmGrabacionAlbaranes, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Informe Albaranes sin Facturar
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfalbaranessinfacturar, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Informe Alparanes por Vendedor
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfalbaranesvendedor, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'Informe articulos no Valorados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfArtinovalorados, False, True, Me)
                    Cursor = Cursors.Default

                Case 4 'Informe Albaranes Descuadrados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfdescuadrados, False, True, Me)
                    Cursor = Cursors.Default


                Case 5 'Informe Clientes a Facturra
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfclientesfacturar, False, True, Me)
                    Cursor = Cursors.Default


                Case 6 'Generar albaranes archivo Documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmAlbaranesPDF, False, True, Me)
                    Cursor = Cursors.Default

                Case 7 'Informe Albaranes Descuadrados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 4, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfalbaranessindeta, False, True, Me)
                    Cursor = Cursors.Default

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbMenuFacturacion(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 ' Facturación Albaranes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFacturacionAlbaranes, False, True, Me)
                    Cursor = Cursors.Default

                Case 1 ' Facturación Albaranes Selectivo
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFacturacionSelectiva, False, True, Me)
                    Cursor = Cursors.Default


                Case 2 ' Reimpresión Facturas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmReimpresionFacturas, False, True, Me)
                    Cursor = Cursors.Default

                Case 3 ' Supresión de Facturas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmsuprimefacturas, False, True, Me)
                    Cursor = Cursors.Default

                Case 4 ' Desfacturar Albatanes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmDesfacturaalbaranes, False, True, Me)
                    Cursor = Cursors.Default

                Case 5 ' Resumen de Facturación
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInforesumenfacturacion, False, True, Me)
                    Cursor = Cursors.Default

                Case 6 ' Informe de Retenciones
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfretenciones, False, True, Me)
                    Cursor = Cursors.Default

                Case 7 ' Informe de Reciclajes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfMensualReciclajes, False, True, Me)
                    Cursor = Cursors.Default

                Case 8 ' Informe Facturas por Cliente
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 9) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfacturasclientes, False, True, Me)
                    Cursor = Cursors.Default

                Case 9 ' Generar Facturas PDF
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 10) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFacturasPDF, False, True, Me)
                    Cursor = Cursors.Default


                Case 10 ' Factura Electronica
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 11) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFacturaE, False, True, Me)
                    Cursor = Cursors.Default

                Case 11 ' Pase Facturas a Contabilidad
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 12) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPasafacturas, False, True, Me)
                    Cursor = Cursors.Default

                Case 12 ' suministro inmediato informacion IAEAT
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 13) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFacturainfAeat, False, True, Me)
                    Cursor = Cursors.Default

                Case 13 'informe facturación por vendedor
                    If fnMira_Acceso(eTipoAcceso.Acceso, 5, 14) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfVentas, False, True, Me)
                    Cursor = Cursors.Default

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbMenuRecibos(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'calculo Recibos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 6, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmCalculoRecibos, False, True, Me)
                    Cursor = Cursors.Default

                Case 1 ' Impresión de Giros y Recibos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 6, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmImpresionrecibos, False, True, Me)
                    Cursor = Cursors.Default

                Case 2 ' Modifica de Giros y Recibos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 6, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmModificarecibos, False, True, Me)
                    Cursor = Cursors.Default

                Case 3 ' Informe de Recibos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 6, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInforesumenrecibos, False, True, Me)
                    Cursor = Cursors.Default

                Case 4 ' Remesa Bancaria
                    If fnMira_Acceso(eTipoAcceso.Acceso, 6, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmRemesas, False, True, Me)
                    Cursor = Cursors.Default

                Case 5 ' Pase Remesas a Contabilidad
                    If fnMira_Acceso(eTipoAcceso.Acceso, 6, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPasaremesas, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbMenuCaja(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            '=================================================================================================

            Select Case vIdx
                Case 0 'Gestión de Cobros
                    If fnMira_Acceso(eTipoAcceso.Acceso, 7, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmFrasPdteCobro, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Informe Gestión de Cobros
                    If fnMira_Acceso(eTipoAcceso.Acceso, 7, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfCobros, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Borrar Facturas Cobradas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 7, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(FrmBorrarFrasCobradas, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'Pase de cobros a contabilidad
                    If fnMira_Acceso(eTipoAcceso.Acceso, 7, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPasacobros, False, True, Me)
                    Cursor = Cursors.Default

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbMenuFabricacion(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            '=================================================================================================

            Select Case vIdx
                Case 0 'Gestión de ordenes de fabricación
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmOrdenesFabricacion, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Impresión de etiquetas RFID
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmImpresionEtiquetasRFID, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Eliminar aluminios asignados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEliminarAluminiosAsignados, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'conceptos rechazos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConceptosRechazos, False, True, Me)
                    Cursor = Cursors.Default



                Case 4 'Consulta fabricación
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfConsultaFabricacion, False, True, Me)
                    Cursor = Cursors.Default



                Case 5 'Historico de ordenes de fabricacion
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConsultaHistoricoOF, False, True, Me)
                    Cursor = Cursors.Default



                Case 6 'Gestión de rechazos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmGestionRechazos, False, True, Me)
                    Cursor = Cursors.Default



                Case 7 'Gestión de Transformados
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 9) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmGestionTransformados, False, True, Me)
                    Cursor = Cursors.Default



                Case 8 'Devoluciones a proveedor
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 10) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmGestionDevProveedor, False, True, Me)
                    Cursor = Cursors.Default

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try


    End Sub

    Private Sub sbMenuExpedicion(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""



            Select Case vIdx
                Case 0 'servir expedicion
                    If fnMira_Acceso(eTipoAcceso.Acceso, 17, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmSelecExpedicion, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Pre-Facturacion
                    If fnMira_Acceso(eTipoAcceso.Acceso, 17, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPreFacturarExpediciones, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'historico de expediciones
                    If fnMira_Acceso(eTipoAcceso.Acceso, 17, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmHistoricoExpediciones, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuReparaciones(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""



            Select Case vIdx
                Case 0 'Gestión de Reparaciones
                    If fnMira_Acceso(eTipoAcceso.Acceso, 8, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmGestionReparaciones, False, True, Me)
                    Cursor = Cursors.Default




                Case 1 'Conceptos de Reparaciones
                    If fnMira_Acceso(eTipoAcceso.Acceso, 8, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConceptosReparaciones, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuTrazabilidad(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Lotes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 10) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmLotes, False, True, Me)
                    Cursor = Cursors.Default



                Case 1 'Libro de movimientos con proveedores                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 11) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmLibroMovimientosProveedores, False, True, Me)
                    Cursor = Cursors.Default



                Case 2 'Libro de Movimientos con Clientes                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 12) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmLibroMovimientosClientes, False, True, Me)
                    Cursor = Cursors.Default



                Case 3 'Informe de Caducidades Proximas                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 13) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfCaducidades, False, True, Me)
                    Cursor = Cursors.Default

                Case 4 'Informe de Lotes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 1, 20) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInfMoviLotes, False, True, Me)
                    Cursor = Cursors.Default


            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuEstadisticas(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Pase Mensual Estadisticas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPasaestadisticas, False, True, Me)
                    Cursor = Cursors.Default

                Case 1 'VAciado Mensual Estadisticas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmVaciaestadisticas, False, True, Me)
                    Cursor = Cursors.Default

                Case 2 'Estadistica Vendedores
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 3) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstaVendedor, False, True, Me)
                    Cursor = Cursors.Default

                Case 3 'Estadistica Clientes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 4) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstacliente, False, True, Me)
                    Cursor = Cursors.Default

                Case 4 'Estadistica Articulos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 5) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstaarticulos, False, True, Me)
                    Cursor = Cursors.Default

                Case 5 'Estadistica Articulos y Cliente
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstaclientearticulos, False, True, Me)
                    Cursor = Cursors.Default


                Case 6 'Estadistica Articulos y Vendedores
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 7) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstavendedorarticulos, False, True, Me)
                    Cursor = Cursors.Default


                Case 7 'Consulta ventas de Clientes y Articulos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConsultaventas, False, True, Me)
                    Cursor = Cursors.Default

                Case 8 'Pase Mensual de Compras
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 9) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmPasaestadisticascompras, False, True, Me)
                    Cursor = Cursors.Default

                Case 9 'Vacia Mensual de Compras
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 10) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmVaciaestadisticascompras, False, True, Me)
                    Cursor = Cursors.Default

                Case 10 'Informe Mensual Compras Proveedor
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 11) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstaProveedor, False, True, Me)
                    Cursor = Cursors.Default

                Case 11 'Informe Mensual Compras Proveedor y Articulos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 12) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmEstaproveedorticulos, False, True, Me)
                    Cursor = Cursors.Default

                Case 12 'Informe Compra-Ventas Articulos
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 13) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmInCompasVentas, False, True, Me)
                    Cursor = Cursors.Default

                Case 13 'Informe Ventas de Clientes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 14) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(FrmInfVtasClientes, False, True, Me)
                    Cursor = Cursors.Default


            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuUtilidades(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Numeradores
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmNumeradores, False, True, Me)
                    Cursor = Cursors.Default

                Case 3 'Archivo documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor

                    '---- #viejo# ------------------------------------------
                    'AbreForm(New frmGedocumental, True, False, Me)
                    'frmGedocumental.Dispose()
                    '---- #viejo# ------------------------------------------



                    Cursor = Cursors.Default

                Case 5 'Regulariza Almacén
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 8) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmRegularizapmc, True, False, Me)
                    frmRegularizapmc.Dispose()
                    Cursor = Cursors.Default

                Case 6 'Alacén a Cero
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 9) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmalmacencero, True, False, Me)
                    frmalmacencero.Dispose()
                    Cursor = Cursors.Default

                Case 7 'Informe Articulos en Negativo
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 10) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmInnegativos, True, False, Me)
                    frmInnegativos.Dispose()
                    Cursor = Cursors.Default

                Case 8 ' Comprobación Almacen
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 11) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmCompruebaAlmacen, False, True, Me)
                    Cursor = Cursors.Default

                Case 9 ' Consulta Emails
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 12) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConsultaemails, False, True, Me)
                    Cursor = Cursors.Default



                Case 10 ' Informe Clientes sin Ventas
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 13) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmSinmovimientos, False, True, Me)
                    Cursor = Cursors.Default



                Case 11 ' Log
                    If vAccesoSupervisor = False Then
                        MsgBox("Acceso no permitido a usuario." & vbCrLf & "(Solo usuarios 'Supervisores').", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 16) = False Then Exit Sub

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmVisorAccionesUsuarios, False, True, Me)
                    Cursor = Cursors.Default



                Case 12 ' Pase Datos a Contabilidad
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 14) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(FrmPasaDatosConta, False, True, Me)
                    Cursor = Cursors.Default



                Case 13 'abrir control remoto
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 15) = False Then Exit Sub

                    Dim Proceso As New System.Diagnostics.Process

                    If vConfig.RutaRemoto = "" Then
                        AbrirDialogo.Title = "Seleccionar aplicación"
                        AbrirDialogo.FileName = ""
                        AbrirDialogo.Filter = "Aplicación (*.exe)|*.exe"
                        AbrirDialogo.InitialDirectory = vDirectorio
                        AbrirDialogo.ShowDialog()
                        If AbrirDialogo.FileName.Trim <> "" Then
                            vConfig.RutaRemoto = fnConfigVarias(True, eConfigVariasLocales.RutaRemoto, AbrirDialogo.FileName)
                        End If
                    End If

                    If vConfig.RutaRemoto <> "" Then
                        If IO.File.Exists(vConfig.RutaRemoto) = False Then
                            MsgBox("No se ha encontrado el archivo:" & vbCrLf & "'" & vConfig.RutaRemoto & "'", MsgBoxStyle.Critical)
                        Else
                            Proceso.StartInfo.FileName = vConfig.RutaRemoto
                            Proceso.Start()
                        End If
                    End If

                    Proceso.Dispose()



                Case 14 'configuraciones locales
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 17) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmConfigGenerales, False, True, Me)
                    Cursor = Cursors.Default
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMenuCierre(ByVal vIdx As Short)

        Try
            vTraspasa = ""
            vClavePasa = ""

            Select Case vIdx
                Case 0 'Cierre
                    '---- controlar si hay algun formulario abierto ------------------------------        
                    If Application.OpenForms.Count > 1 Then
                        MsgBox("No es posible realizar el cierre de ejercicio con ventanas abiertas.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '-----------------------------------------------------------------------------

                    If fnMira_Acceso(eTipoAcceso.Acceso, 11, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmCierreAño, True, False, Me)
                    frmCierreAño.Dispose()
                    Cursor = Cursors.Default

                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmEmpresaActiva, True, False, Me)
                    frmEmpresaActiva.Dispose()
                    Cursor = Cursors.Default



                Case 1 'Pase Albaranes de un año a Otro
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 2) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmPasaalbaranes, True, False, Me)
                    frmPasaalbaranes.Dispose()
                    Cursor = Cursors.Default
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuTextos_Click(sender As Object, e As EventArgs) Handles menuTextos.Click

        Cursor = Cursors.WaitCursor

        '------------------------------- EDITOR VIEJO ------------------
        'CargaCampos(iCli, "Codigo")
        'CargaCampos(iPro, "Codigo")
        'CargaCampos(iAcr, "Codigo")

        'AbreForm(New frmEditor, False)
        '----------------------------------------------------------------


        Dim vCampos As String = ""
        'Dim vCamposAdicionales As String = ""
        'vCamposAdicionales = "Fecha Carta|Impo1ºTri|Impo2ºTri|Impo3ºTri|Impo4ºTri|Importe"

        vCampos = "Codigo|NombreComercial|RazonSocial|Direccion|Poblacion|CP|Provincia|NIF"
        frmeditorsico.Editor.CargarTablaConCampos("ACREEDORES", vCampos, "")

        vCampos = "Codigo|NombreComercial|RazonSocial|Direccion|Poblacion|CP|Provincia|Pais|NIF"
        frmeditorsico.Editor.CargarTablaConCampos("CLIENTES", vCampos, "")

        vCampos = "Codigo|NombreComercial|RazonSocial|Direccion|Poblacion|CP|Provincia|NIF"
        frmeditorsico.Editor.CargarTablaConCampos("PROVEEDORES", vCampos, "")

        AbreForm(frmeditorsico, False, True, Me)

        Cursor = Cursors.Default

    End Sub

    Private Sub menuSiconta_Click(sender As Object, e As EventArgs) Handles menuSiconta.Click

        Try

            If IO.File.Exists(vDirectorioSiconta & "\SicontaPyme.exe") = False Then
                MsgBox("Error al abrir Siconta." & vbCrLf & vbCrLf & "No se ha encontrado el archivo:" & vbCrLf & "'" & vDirectorioSiconta & "\SicontaPyme.exe'", MsgBoxStyle.Critical)
                Exit Sub
            End If

            Me.WindowState = FormWindowState.Minimized
            fnEjecutarProceso(vDirectorioSiconta & "\SicontaPyme.exe")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub menuCopia_Click(sender As Object, e As EventArgs) Handles menuCopia.Click
        Try
            If fnMira_Acceso(eTipoAcceso.Acceso, 13, 1) = False Then Exit Sub

            Cursor = Cursors.WaitCursor
            AbreForm(New Copiaseguridad, True, False, Me)
            Copiaseguridad.Dispose()
            Cursor = Cursors.Default

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbPon_Teclas()

        If My.Computer.Keyboard.CapsLock Then
            Barra.Panels(6).Text = "Mayús"
        Else
            Barra.Panels(6).Text = ""
        End If

        If My.Computer.Keyboard.NumLock Then
            Barra.Panels(7).Text = "Num"
        Else
            Barra.Panels(7).Text = ""
        End If
    End Sub


#Region "Procedimiento para Cargar Tablas en Editor"

    Sub CargaCampos(ByVal IFic As Integer, ByVal CampoBusqueda As String, Optional ByVal NombreTabla As String = "", Optional ByVal CamposLibres As String = "")
        Dim txtCampos As String
        Dim Lista As List(Of SicoBBDD.BBDD.CampoBBDD)
        Dim ExisteTabla As Integer
        Dim sNombreTabla As String

        sNombreTabla = ""

        If NombreTabla = "" Then
            NombreTabla = lsTablas(IFic).Get_NombreTabla_Parseada
            sNombreTabla = NombreTabla
        Else
            sNombreTabla = NombreTabla
            NombreTabla = lsTablas(IFic).Get_NombreTabla_Parseada
        End If

        txtCampos = ""

        ' Cargo la tabla sin corchetes
        ExisteTabla = Editor.CargaTabla(lsTablas(IFic).Get_NombreTabla_Parseada_SinQuottes(sNombreTabla))


        Lista = lsTablas(IFic).GetColumns_Info(NombreTabla)


        For Each Lis As SicoBBDD.BBDD.CampoBBDD In Lista
            '**txtCampos = txtCampos & LIS.NombreCampo & "," & LIS.Tipo.ToString & "," & lsTablas(IFic).FieldDec & ", |"
            '*txtCampos = txtCampos & Lis.NombreCampo & "," & Lis.Tipo.ToString & "," & Lis.LonCampo & ", |"

            ' Con esto saco del campo diversa informacion
            txtCampos = txtCampos & lsTablas(IFic).GetColumn_Info(NombreTabla, Lis.NombreCampo).Item(3) & "," & lsTablas(IFic).GetColumn_Info(NombreTabla, Lis.NombreCampo).Item(7) & "," & lsTablas(IFic).GetColumn_Info(NombreTabla, Lis.NombreCampo).Item(12) & ", |"
        Next

        txtCampos = txtCampos & CamposLibres

        If Len(txtCampos) <> 0 Then
            txtCampos = fnLeft(txtCampos, Len(txtCampos) - 1)
            Editor.CamposTabla(ExisteTabla, txtCampos, CampoBusqueda)
        End If

    End Sub

#End Region



#End Region




End Class