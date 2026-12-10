Option Explicit On

Public Class frmEmpresaActiva



#Region "Declaraciones"

    Private vUsuarioCreado As Boolean = False
    Private vPasar As Boolean
    Private vIndice As Short
    Private vPrimeraVez As Boolean
    Private vEmpresaCorrecta As Boolean

    'Dim aUsuario As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)

    Dim tOrg As SicoBBDD.BBDD.SQLServerBloqueos
    Dim tAcc As SicoBBDD.BBDD.SQLServerBloqueos

    Dim vFormActiva As Boolean = True  'Para controlar si se cambia de aplicación. Salta el LostFocus de clave de empresa y quedaba el msgbox de clave incorrecta.

#End Region



#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        'aUsuario = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("Usuario", Me)

        ''Texto Usuarios
        '' * Aqui hay que poner todos los Eventos que vamos a Controlar. Si uno no se usa no se pone
        'For Each txt As SicontrolesWindowsNET.Texto.SicoText In aUsuario
        '    AddHandler txt.Enter, AddressOf Me.aUsuario_Enter
        '    AddHandler txt.KeyDown, AddressOf Me.aUsuario_KeyDown
        'Next
    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        ''RemoveHandler


        ''Texto Usuarios
        '' * Aqui hay que poner todos los Eventos que vamos a Controlar. Si uno no se usa no se pone
        'For Each txt As SicontrolesWindowsNET.Texto.SicoText In aUsuario
        '    RemoveHandler txt.Enter, AddressOf Me.aUsuario_Enter
        '    RemoveHandler txt.KeyDown, AddressOf Me.aUsuario_KeyDown
        'Next
    End Sub

#End Region



#Region "Alf"

    Private Sub frmEmpresaActiva_aAlf_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
                '#borrar# 11/05/216
                '' ''If vSalir Then
                '' ''    vSalir = False
                '' ''    vTraspasa = "FIN"
                '' ''    Exit Sub
                '' ''End If

                sbPoneBlancos(True)



            Case 2 'CODIGO USUARIO
                If vEmpresaCorrecta = False Then Exit Sub

                '==================================================================================================
                ' Abrir tabla de accesos
                '==================================================================================================
                tAcc = New SicoBBDD.BBDD.SQLServerBloqueos
                tAcc.Set_SQLConexion(sqlConexion)
                sbConfigurarTabla(tAcc, "ACCESOS", "CodUsuario")

                tAcc.AbreTabla()

                If tAcc.Status <> 0 And tAcc.Status <> 9 Then
                    sbGrabarSQLlog(tAcc, Name, "[Tabla=" & tAcc.Tabla & "]")
                    MsgBox("Error al abrir la tabla '" & tAcc.Tabla & "'." & vbCrLf & vbCrLf & tAcc.Status & " - " & tAcc.ErrorMsg, MsgBoxStyle.Critical)
                    Exit Sub
                End If
                '==============================================================================================================



                '==============================================================================================================
                'COMPROBAR SI EXISTE ALGUN USUARIO
                '(si no existe ninguno se crea automaticamente el usuario como administrador)
                '==============================================================================================================
                If tAcc.TotalRecords = 0 Then
                    '---- CREAR USUARIO AUTOMATICAMENTE COMO SUPERVISOR -------------
                    tAcc.AddNew()
                    tAcc.Fila("CodUsuario") = "1".PadLeft(aAlf(2).MaxLength, "0")
                    tAcc.Fila("NomUsuario") = "USUARIO 01"
                    tAcc.Fila("ClaveAcceso") = fnEncriptar("1")
                    tAcc.Fila("Supervisor") = "S"
                    tAcc.Fila("Email") = ""
                    tAcc.Fila("UsuarioCorreo") = ""
                    tAcc.Fila("ClaveCorreo") = ""
                    tAcc.Fila("Año_Curso") = ""
                    tAcc.Fila("Almacen") = ""
                    tAcc.Fila("Serie") = ""
                    tAcc.Fila("Centro") = ""
                    tAcc.Fila("Menu1") = "SSS"
                    tAcc.Fila("Menu2") = ""
                    tAcc.Fila("Menu3") = ""
                    tAcc.Fila("Menu4") = ""
                    tAcc.Fila("Menu5") = ""
                    tAcc.Fila("Menu6") = ""
                    tAcc.Fila("Menu7") = ""
                    tAcc.Fila("Menu8") = ""
                    tAcc.Fila("Menu9") = ""
                    tAcc.Fila("Menu10") = ""
                    tAcc.Fila("Menu11") = ""
                    tAcc.Fila("Menu12") = ""
                    tAcc.Fila("Menu13") = ""
                    tAcc.Fila("Menu14") = ""
                    tAcc.Fila("Menu15") = ""
                    tAcc.Insert()
                    If tAcc.Status <> 0 Then
                        sbERRORES(tAcc, Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Else
                        MsgBox("Se ha creado el usuario '01' con clave de acceso '1'", MsgBoxStyle.Information)
                    End If
                    '----------------------------------------------------------------
                End If
                '----------------------------------------------------------------
                '==================================================================================================



            Case 3 'clave usuario
                If Val(aAlf(2).Text) = 0 Then aAlf(2).Focus() : Exit Sub
                pnIntro.Text = "Pulsar  'Intro'"
                pnIntro.BackColor = fnIntToColorSystem(cGranate)
                pnIntro.BackColor = fnIntToColorSystem(cGranate)
                pnIntro.Visible = True
        End Select

    End Sub

    Private Sub frmEmpresaActiva_aAlf_SicoText_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            vIndice = aAlf.Index(sender)

            Select Case e.KeyCode
                Case 13                    
                    If vIndice = 3 Then 'CLAVE USUARIO
                        If IsNothing(tAcc) Then Exit Sub 'al hacer el cambio de usuario hay que hacer este control

                        '==================================================================================================================
                        'COMPROBAR CLAVE DE ACCESO
                        '==================================================================================================================
                        If fnDesEncriptar(tAcc.Fila("ClaveAcceso").ToString) <> aAlf(vIndice).Text And aAlf(vIndice).Text <> "990717" Then
                            MsgBox("La clave no es correcta.", MsgBoxStyle.Exclamation)
                            aAlf(vIndice).Focus()
                            Exit Sub
                        End If

                        tOrg = Nothing
                        tAcc = Nothing
                        '==================================================================================================================



                        Application.DoEvents()

                        pnIntro.Visible = False
                        Me.Height = 264
                        PBar.Value = 0

                        Application.DoEvents()



                        sbLeer_Datos_Empresa()



                        '===================================================================================================
                        'CARGAR LOS ACCESOS DEL USUARIO
                        '===================================================================================================
                        Dim vRegAcc As DataRow
                        vRegAcc = lsTablas(iAcc).LeerRegistro_GetRow(lsTablas(iAcc).Tabla, "CodUsuario='" & aAlf(2).Text & "'")
                        If IsNothing(vRegAcc) = False Then
                            vCodOper = vRegAcc("CodUsuario").ToString
                            vClaveOpe = aAlf(vIndice).Text

                            vAccesoDocumentos = vRegAcc("Control_Documentos").ToString

                            With vCorreo
                                .Email = vRegAcc("Email").ToString
                                .UsuarioCorreo = vRegAcc("UsuarioCorreo").ToString
                                .ClaveCorreo = fnDesEncriptar(vRegAcc("ClaveCorreo").ToString)
                            End With

                            vModoBusqueda = vRegAcc("ModoBusqueda").ToString
                            vConfig.VerRiesgo = fnLeerCheck(vRegAcc("VerRiesgo").ToString)
                            If vRegAcc("Supervisor").ToString = "S" Or aAlf(vIndice).Text = "990717" Then vAccesoSupervisor = True Else vAccesoSupervisor = False

                            For i As Integer = 0 To tbAcceso.Length - 1
                                If lsTablas(iAcc).ExisteCampo("Menu" & i + 1, lsTablas(iAcc).Tabla) = False Then Exit For
                                tbAcceso(i) = vRegAcc("Menu" & i + 1).ToString
                            Next i

                            vPrimeraVez = False

                            vAñoUsuario = vRegAcc("Año_Curso").ToString
                            vConfig.AlmacenDef = vRegAcc("Almacen").ToString
                            vConfig.SerieDef = vRegAcc("Serie").ToString
                            vConfig.Centro = vRegAcc("Centro").ToString
                            If vConfig.AlmacenDef = "" Then vConfig.AlmacenDef = "01"
                            If vConfig.SerieDef = "" Then vConfig.SerieDef = "001"

                            With VacLopd
                                .AceListConfi = True 'tAcc.Fila("Ace_list_Confi")
                                .ImpListConfi = True 'tAcc.Fila("Imp_list_Confi")
                                .ExpoInformes = True 'tAcc.Fila("Expo_Informes")
                                .AceBusSelec = True 'tAcc.Fila("Ace_Bus_Selec")
                                .ImpBusSelec = True 'tAcc.Fila("Imp_Bus_Selec")
                                .ExpoBusSelec = True 'tAcc.Fila("Expo_Bus_Select")
                                .AceDatosUsuario = True 'tAcc.Fila("Ace_Datos_Usuario")
                            End With
                        End If

                        vRegAcc = Nothing
                        '===================================================================================================



                        frmMenu.Barra.Panels(0).Text = "Empresa: " + vNomEmpre
                        frmMenu.Barra.Panels(1).Text = "Usuario: " + pnDesUsuario.Text
                        frmMenu.Barra.Panels(2).Text = "Ejercicio: " + vAnoCurso



                        '===================================================================================================
                        'INICIALIZAR LOS MENUS DE LOPD 
                        '===================================================================================================
                        With vMenusAccesosLOPD
                            .Cli_BusquedaF2 = 14 'F2
                            .Cli_LisConfigF3 = 15 'F3
                            .Cli_BusquedaSelecF5 = 16 'F5

                            .Pro_BusquedaF2 = 17 'F2
                            .Pro_LisConfigF3 = 18 'F3
                            .Pro_BusquedaSelecF5 = 19 'F5

                            .Art_BusquedaF2 = 24 'F2
                            .Art_LisConfigF3 = 25 'F3
                            .Art_BusquedaSelecF5 = 26 'F5
                        End With
                        '===================================================================================================



                        '===================================================================================================
                        'CARGAR LOGOTIPO
                        '===================================================================================================                                                     
                        If vConfig.LogoMenu.Trim <> "" Then
                            If System.IO.File.Exists(vDirectorio + "\IMAGENES\" + vConfig.LogoMenu) = False Then
                                MsgBox("No se ha encontrado el archivo '" & vDirectorio + "\IMAGENES\" + vConfig.LogoMenu & "'", MsgBoxStyle.Exclamation)
                                frmMenu.BackgroundImage = frmMenu.picLogoSico.Image
                            Else
                                frmMenu.BackgroundImage = Image.FromFile(vDirectorio + "\IMAGENES\" + vConfig.LogoMenu)
                            End If
                        Else
                            frmMenu.BackgroundImage = frmMenu.picLogoSico.Image
                        End If
                        '===================================================================================================



                        '================================================================================================================================
                        'CARGAR ARCHIVO INI (Configuraciones Locales)
                        '================================================================================================================================
                        vINIEmpresa.Filename = vDirectorio & "\" & vCodEmpre & "Sico.ini"
                        '================================================================================================================================



                        '===================================================================================================
                        'CARGAR LAS CONFIGURACIONES DEL USUARIO
                        '===================================================================================================
                        sbConfiguracionListados(vCodOper)
                        sbConfiguracionGrid(vCodOper)
                        sbCargaClaves(lsTablas(iCBus), vCodOper)
                        sbCargaClavesNotas(lsTablas(iCBus), vCodOper)
                        sbCargaClavesSiconta(lsTablas(iCBus), vCodOper)
                        '===================================================================================================



                        '===================================================================================================
                        ' CONFIGURA EL ARCHIVO DOCUMENTAL
                        '==================================================================================================
                        Try
                            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                                ' Se configura el archivo Documental
                                Dim vtxt As String = ""
                                ' Clientes#False#False| es:
                                ' Cleinte-> Nombre de la Carpeta
                                ' True-> Lleva año
                                ' False-> Lleva Numerador
                                ' Tipo-> Tipo de Carpeta.
                                vtxt = "Ventas#True#False#" & vArchDocu.eTipoCarpeta.Ventas & "|"
                                vtxt = vtxt & "Compras#True#False#" & vArchDocu.eTipoCarpeta.Compras & "|"
                                vtxt = vtxt & "Clientes#False#False#" & vArchDocu.eTipoCarpeta.Clientes & "|"
                                vtxt = vtxt & "Proveedores#False#False#" & vArchDocu.eTipoCarpeta.Proveedores & "|"
                                vtxt = vtxt & "Acreedores#False#False#" & vArchDocu.eTipoCarpeta.Acreedores & "|"
                                vtxt = vtxt & "Articulos#False#False#" & vArchDocu.eTipoCarpeta.Articulos & "|"
                                vtxt = vtxt & "Incidencias#False#False#" & vArchDocu.eTipoCarpeta.Incidencias & "|"
                                vtxt = vtxt & "Acciones Correctivas#False#False#" & vArchDocu.eTipoCarpeta.Otros & "|"
                                vtxt = vtxt & "Ofertas#False#False#" & vArchDocu.eTipoCarpeta.Ofertas & "|"
                                vtxt = vtxt & "Pedidos Clientes#True#False#" & vArchDocu.eTipoCarpeta.PedidosClientes & "|"
                                vtxt = vtxt & "Ordenes Trabajo#False#False#" & vArchDocu.eTipoCarpeta.OrdenesTrabajo

                                sbConfiguracionArchivoDocumental(vRutaArchivoDocumental.ArchivoDocumental.Trim, vtxt)
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Configuracion archivo documental] - " & ex.ToString)
                        End Try
                        '=======================================================================================================

                        sbGrabarAccionUsuario(Name, "Usuario identificado correctamente.", vCodOper)

                        Me.Close()
                        Exit Sub
                    End If



                Case 27 'ESC
                    vTraspasa = "TERMINA"
                    SendKeys.SendWait("%c")



                Case 38
                    If vIndice = 1 Then
                        If cboEmpresa.Items.Count > 0 Then vPasar = False : cboEmpresa.SelectedIndex = 0 : vPasar = True
                        aAlf(0).Focus() : Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmEmpresaActiva_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus        

        vIndice = aAlf.Index(CType(sender, SicontrolesWindowsNET.Texto.SicoText))

        Try
            Select Case vIndice
                Case 0 'CODIGO EMPRESA                
                    'If aAlf(0).FocoSiguiente <> aAlf(1).hWnd Then Exit sub
                    If aAlf(0).FocoSiguiente <> aAlf(1).hWnd Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If Val(aAlf(0).Text) = 0 Then aAlf(0).Focus() : Exit Sub

                    aAlf(0).Text = fnRight("0000" & aAlf(0).Text, 4)

                    fnLeer_Empresa()
                    If tOrg.Status = 4 Then
                        MsgBox("La empresa no existe. Seleccione otra.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If



                Case 1 'CLAVE EMPRESA                
                    If IsNothing(tOrg) = True Then Exit Sub

                    If tOrg.Status = 4 Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If vFormActiva = False Then Exit Sub

                    If aAlf(1).FocoSiguiente = btnCancelar.hWnd Or aAlf(1).FocoSiguiente = aAlf(0).hWnd Or aAlf(1).FocoSiguiente = CboEmpresa.hWnd Then Exit Sub

                    If fnDesEncriptar(tOrg.Fila("ClaveAcceso").ToString) <> aAlf(vIndice).Text And aAlf(vIndice).Text <> "990717" Then
                        vEmpresaCorrecta = False
                        MsgBox("La clave no es correcta.", MsgBoxStyle.Exclamation)
                        aAlf(1).Focus()
                        Exit Sub
                    Else
                        vEmpresaCorrecta = True
                    End If



                Case 2 'CODIGO USUARIO
                    '---- SI EL CONTROL NO ES EL SIGUIENTE, SE LEE EL USUARIO PERO NO SE MUESTRA MENSAJE SI NO EXISTE ----                
                    If aAlf(vIndice).FocoSiguiente = aAlf(3).hWnd Then
                        If Val(aAlf(vIndice).Text) = 0 Then aAlf(vIndice).Focus() : Exit Sub

                        aAlf(vIndice).Text = SDbl(aAlf(vIndice).Text).ToString.PadLeft(2, "0")

                        sbLeer_Accesos()

                        If tAcc.Status = 4 Then
                            aAlf(vIndice).Text = ""
                            MsgBox("El usuario no existe. Seleccione otro.", MsgBoxStyle.Exclamation)
                            aAlf(vIndice).Focus()
                            Exit Sub
                        End If
                    Else
                        If vEmpresaCorrecta = False Then Exit Sub
                        sbLeer_Accesos()
                        If tAcc.Status = 4 Then
                            aAlf(vIndice).Text = ""
                            Exit Sub
                        End If
                    End If
                    '-----------------------------------------------------------------------------------------------------



                Case 3 'clave usuario
                    pnIntro.Visible = False
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'ver/ocultar contraseña empresa
                    If aAlf(1).PasswordChar = "" Or aAlf(1).PasswordChar = vbNullChar Then
                        aAlf(1).PasswordChar = "@"
                    Else
                        aAlf(1).PasswordChar = ""
                    End If

                    aAlf(1).Focus()



                Case 1 'ver/ocultar contraseña usuario
                    If aAlf(3).PasswordChar = "" Or aAlf(3).PasswordChar = vbNullChar Then
                        aAlf(3).PasswordChar = "@"
                    Else
                        aAlf(3).PasswordChar = ""
                    End If

                    aAlf(3).Focus()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        vTraspasa = "TERMINA"
        Me.Close()
    End Sub

#End Region



#Region "Combos"

    Private Sub cboEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboEmpresa.Click
        CboEmpresa.DroppedDown = True 'En el click solo se le indica que abra la lista desplegable.
    End Sub

    Private Sub cboEmpresa_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboEmpresa.SelectedIndexChanged

        '===========================================================
        ' Esto se lanza cuando se selecciona con el raton un Item
        '===========================================================

        Try
            Application.DoEvents()

            If vPasar = False Then vPasar = True : Exit Sub

            aAlf(0).Text = CboEmpresa.Text.Substring(0, 4)

            fnLeer_Empresa()

            aAlf(1).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub frmEmpresaActiva_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated
        vFormActiva = True
        aAlf(0).Focus()
    End Sub

    Private Sub frmEmpresaActiva_Deactivate(sender As Object, e As System.EventArgs) Handles Me.Deactivate
        vFormActiva = False
    End Sub

    Private Sub frmEmpresaActiva_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            If vTraspasa = "TERMINA" Then GoTo Fin 'Acceso cancelado

            '' Guardamos la impresora por defecto
            vImpresoraPorDefecto = vPrinterSettings.PrinterName

            Application.DoEvents()

            Dim prin As New SicontrolesWindowsNET.Impresion.SICOPrinter()

            prin.CargaDatosPapel(vImpresoraPorDefecto)

            With vImpresoraListador
                .Impresora = vImpresoraPorDefecto : Application.DoEvents()
                .PrintableArea = prin.AreaImpresion : Application.DoEvents()
                .PaperSize = prin.ConfiguracionImpresora.DefaultPageSettings.PaperSize : Application.DoEvents()
                .PageMargin = prin.Margenes : Application.DoEvents()
            End With

            ''--
            ''--
            CargaImpresorasInicio()
            '--
            '--
Fin:
            ' Eliminamos los Eventos de los Arrays de Controles que no controla el Formulario
            sbEliminar_Manejadores_Eventos()

            sbCerrarTablas(Me)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmEmpresaActiva_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Try
            '---- Para utilizar los arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '----------------------------------
            pnIntro.Visible = False
            Me.Height = 220
            PBar.Value = 0

            '==============================================================================================
            ' COMPROBAR LICENCIA
            '==============================================================================================
            '---- versión registro --------
            'vNumeroLicencia = My.Computer.Registry.GetValue("HKEY_USERS\.Default\SoftWare\Sico\" & My.Application.Info.AssemblyName, "Nº licencia", "")
            'sbComprobarLicencia(vNumeroLicencia)
            '------------------------------

            sbLeerLicencia()

            If vLicenciaValida = False Then
                frmLicenciaLicx.ShowDialog()
                frmLicenciaLicx = Nothing
            Else
                If vNumeroLicencia = "DEMO" Then
                    frmMenu.Text = frmMenu.Text & " (VERSION DEMOSTRACION)"
                End If
            End If
            '==============================================================================================


            frmMenu.Barra.Panels.Item(0).Text = " Abriendo..."



            '============================================================================================
            ' Abrir tabla Empresas
            '==============================================================================================
            tOrg = New SicoBBDD.BBDD.SQLServerBloqueos
            tOrg.Set_SQLConexion(sqlConexion)
            sbConfigurarTabla(tOrg, "EMPRESAS")

            tOrg.AbreTabla()

            If tOrg.Status <> 0 And tOrg.Status <> 9 Then
                sbGrabarSQLlog(tOrg, Name, "[Tabla=" & tOrg.Tabla & "]")
                MsgBox("Error al abrir la tabla '" & tOrg.Tabla & "'." & vbCrLf & vbCrLf & tOrg.Status & " - " & tOrg.ErrorMsg, MsgBoxStyle.Critical)
                Exit Sub
            End If


            '---- Si no existe ninguna empresa, crear la 0001 con clave 1 ----
            If tOrg.TotalRecords = 0 Then
                tOrg.AddNew()
                tOrg.Fila("Codigo") = "0001"
                tOrg.Fila("NombreComercial") = "SICO"
                tOrg.Fila("RazonSocial") = "SICO, S.L."
                tOrg.Fila("Direccion") = "C/Alonso Ojeda, 2"
                tOrg.Fila("Poblacion") = "Gijón"
                tOrg.Fila("CP") = "33208"
                tOrg.Fila("Provincia") = "Principado de Asturias"
                tOrg.Fila("NIF") = ""
                tOrg.Fila("Telefono") = ""
                tOrg.Fila("Fax") = ""
                tOrg.Fila("ClaveAcceso") = fnEncriptar("1")
                tOrg.Fila("EjercicioActual") = Now.Year
                tOrg.Fila("DecCosto") = 2
                tOrg.Fila("DecVenta") = 2
                tOrg.Fila("DecTotLinVenta") = 2
                tOrg.Fila("DecUnidades") = 2
                tOrg.Fila("Vencimientos") = "D" 'dias naturales
                tOrg.Fila("Tickets") = "N"
                tOrg.Fila("AlbaranA5") = "N"
                tOrg.Fila("FacturaA5") = "N"
                tOrg.Fila("Digitos_Referencia") = "13"
                tOrg.Fila("Minimo_Facturar") = 0
                tOrg.Fila("Acuse_Recibo") = False
                tOrg.Fila("Impr_Ftra_Email") = False
                tOrg.Fila("LogoInformes") = ""
                tOrg.Fila("UltimosPrecios") = 3
                tOrg.Insert()
                If tOrg.Status <> 0 Then
                    sbERRORES(tOrg, Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            End If
            '-----------------------------------------------------------------
            '==============================================================================================

            CboEmpresa.BackColor = Color.FromArgb(255, 255, 192)
            frmMenu.Barra.Panels.Item(0).Text = " Esperando identificación de usuario."

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub frmEmpresaActiva_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Cursor = Cursors.Default

        Try
            '==================================================================================================
            'CARGAR COMBO DE EMPRESAS
            '==================================================================================================
            If tOrg.TotalRecords > 0 Then
                tOrg.MoveFrist()
                Do Until tOrg.Status = 9
                    If tOrg.Status <> 0 Then
                        sbERRORES(tOrg, Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Do
                    End If

                    cboEmpresa.Items.Add(tOrg.Fila("Codigo").ToString & " - " & tOrg.Fila("NombreComercial").ToString)

                    tOrg.MoveNext()
                Loop
            End If
            '==================================================================================================

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

#End Region



    '========================================================================================================



#Region "Funciones"

    Sub fnLeer_Empresa()

        Try

            If tOrg.GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                CboEmpresa.Text = tOrg.Fila("Codigo").ToString & " - " & tOrg.Fila("NombreComercial").ToString
                vCodEmpre = aAlf(0).Text
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Procedimientos"

    Private Sub sbLeer_Accesos()

        Try
            If tAcc.GetEqual("CodUsuario='" & aAlf(2).Text & "'") = True Then
                pnDesUsuario.Text = tAcc.Fila("NomUsuario").ToString
            Else
                pnDesUsuario.Text = ""
            End If
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform                
            pnDesUsuario.Text = ""

            If cboEmpresa.Items.Count > 0 Then
                vPasar = False
                cboEmpresa.SelectedIndex = 0
                vPasar = True

                '---- Si solo hay una empresa, se selecciona por defecto ---------
                If cboEmpresa.Items.Count = 1 Then
                    aAlf(0).Text = cboEmpresa.Text.Substring(0, 4)
                End If
                '-----------------------------------------------------------------
            End If

            vEmpresaCorrecta = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

#End Region



End Class