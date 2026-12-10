Imports C1.Win.C1FlexGrid

'Imports System.Threading.Tasks

Public Class frmEmbalaje

#Region "Definiciones"


    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()


    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()


    End Sub

#End Region

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cancelar
                    'If lbAluminio.Tag1 <> "" Then
                    Try
                        If lbNTag.Tag <> "" Then
                            rfidReader.InventoryStop() 'D1-154

                            sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "No se contabilizará la lectura actual. ¿Cancelar lectura actual?", True)
                            If vRespuesta = MsgBoxResult.Cancel Then
                                rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D1-154
                                Exit Sub
                            End If

                            sbGrabarAccionUsuario(Name, "Embalaje cancelado manualmente.", vCodOper, "[NTag=" & lbNTag.Tag & "][NumeroOF=" & vControlesEmbalaje.pnTitulo.Tag & "][NSerie_Emisor=" & lbEmisor.Tag1 & "]")

                            'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.
                            rfidReader.ClearBuffer()
                            vUltimaLectura = ""

                            sbLimpiarPantalla()

                            rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D1-154
                            Exit Sub
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Cancelar embalaje] - " & ex.ToString)
                    End Try

                    vTraspasa = ""
                    sbCerrar()



                Case 1 'FINALIZAR EMBALAJE
                    '=====================================================================
                    'COMPROBAR DATOS
                    '=====================================================================
                    If lbEmisor.Tag = "" Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Falta emisor.", True, Color.Red)
                        Exit Sub
                    End If

                    If lbAluminio.Tag = "" Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Falta aluminio.", True, Color.Red)
                        Exit Sub
                    End If

                    If lbCarenado.Tag = "" Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Falta carenado.", True, Color.Red)
                        Exit Sub
                    End If
                    '=====================================================================



                    '=========================================================================================================
                    'GRABAMOS EL EMBALAJE QUE TENEMOS EN PANTALLA
                    '=========================================================================================================
                    If vGrabandoEmbalaje = True Then Exit Sub

                    rfidReader.InventoryStop() 'D1-154

                    vGrabandoEmbalaje = True

                    Try

                        If pnTitulo.Tag <> "" Then
                            If fnGrabarEmbalaje(lbNTag.Tag, vControlesEmbalaje.lbEmisor.Tag, lbEmisor.Tag1, vControlesEmbalaje.pnTitulo.Tag, pnTitulo.Tag1) = False Then 'error al grabar embalaje
                                sbMostrarMensaje(eTipoMensaje.Info, False)
                                rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D1-154
                                Exit Sub
                            Else
                                sbGrabarAccionUsuario(Name, "Embalaje finalizado manualmente.", vCodOper, "[NTag=" & lbNTag.Tag & "][NumeroOF=" & vControlesEmbalaje.pnTitulo.Tag & "][NSerie_Emisor=" & lbEmisor.Tag1 & "]")
                                sbMostrarMensaje(eTipoMensaje.Info, True, "Embalaje finalizado.", True, Color.Green)
                                rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D1-154
                            End If
                        End If

                    Catch ex As Exception
                        sbOnERROR("modRFID", ex.Message, "[NumeroOF=" & pnTitulo.Tag & "][Grabar embalaje][NSerie_Emisor=" & lbEmisor.Tag1 & "][NTag=" & lbAluminio.Tag1 & "][NSerie_Carenado=" & lbCarenado.Tag1 & "]", False)
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar embalaje.", True, Color.Red)
                        vGrabandoEmbalaje = False
                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D1-154
                        Exit Sub
                    End Try

                    vGrabandoEmbalaje = False
                    '==========================================================================================================



                    '---- D1-140 ---------
                    sbLimpiarPantalla()
                    'sbCerrar()
                    '---------------------



                    sbVaciarBufferIgnorados("Embalaje_FinalizarEmbalaje") 'D1-154

                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D1-154



                Case 2 'rechazar
                    Dim vRegEmisor As DataRow
                    Dim vNSerie As String = ""
                    Dim vReferencia As String = ""
                    Dim vNumeroOF As String = ""
                    Dim vSQL As String = ""

                    '========================================================================================================
                    'MOSTRAR TECLADO
                    '========================================================================================================                
                    Try

                        frmTecladoNumerico.Text = "Nº de Serie del Emisor a rechazar"
                        vTeclado.CadenaTecleo = ""
                        vTeclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico
                        vTeclado.TeclaLibre = ""

                        AbreForm(frmTecladoNumerico, True)
                        frmTecladoNumerico.Dispose()

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Mostrando teclado] - " & ex.ToString)
                    End Try
                    '========================================================================================================



                    If vTeclado.CadenaTecleo.Trim <> "" Then
                        '=========================================================================================
                        'BUSCAR EL NSERIE INTRODUCIDO
                        '=========================================================================================
                        vNSerie = strTipoTag.Emisor & vTeclado.CadenaTecleo
                        vSQL = "select referencia, numeroOF from " & lsTablas(iEmi).Tabla_Parseada & " where nserie='" & vNSerie & "'"
                        vRegEmisor = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegEmisor) = True Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Nº de serie no encontrado." & vbCrLf & vNSerie, True, Color.Red)
                            Exit Sub
                        Else
                            vReferencia = vRegEmisor("Referencia")
                            vNumeroOF = vRegEmisor("NumeroOF")
                            sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "¿Rechazar emisor?" & vbCrLf & vbCrLf & vNSerie, True)
                        End If

                        vRegEmisor = Nothing

                        If vRespuesta = MsgBoxResult.Cancel Then Exit Sub
                        '=========================================================================================                        



                        '=========================================================================================
                        'GRABAR MOVIMIENTO DE RECHAZO EN [Movimiento_Fabricacion]                        
                        '=========================================================================================
                        If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida_Rechazo, vReferencia, 1, vNumeroOF) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar movimiento de rechazo.", True, Color.Red)
                            Exit Sub
                        End If
                        '=========================================================================================



                        '=====================================================================
                        'ACTUALIZAR EMISOR EN [EMISORES]
                        '=====================================================================
                        If fnActualizarEmisor(vNSerie, "NPedido='', LPedido='0', NDocumento='', LDocumento='0', OperarioExp='', Palet='0', Rechazado='True'") = False Then
                            sbGrabarSicoLog(Name, "Error al grabar rechazo de emisor.", "[NSerie=" & vNSerie & "][vCodOper=" & vCodOper & "]")
                        End If
                        '=====================================================================



                        '=============================================================================
                        'GRABAR REGISTRO DE RECHAZO
                        '=============================================================================
                        Dim vHora As String = Now.ToString("HH:mm:ss")
                        Dim vTablaEOF As String = "[" & vCodEmpre & "20" & vNumeroOF.Substring(1, 2) & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"

                        If fnExisteTabla(vTablaEOF) = False Then
                            sbGrabarSicoLog(Name, "Error al grabar rechazo de emisor.", "No existe la tabla. [vTablaEOF=" & vTablaEOF & "][vNSerie=" & vNSerie & "]")
                            Exit Sub
                        End If

                        vSQL = "SELECT * FROM " & vTablaEOF & " WHERE NumeroOF='" & vNumeroOF & "' ORDER BY id"

                        Try
                            lsTablas(iEOF).Lector_Cargar(vSQL)

                            If IsNothing(lsTablas(iEOF).Lector) = False Then
                                Do Until lsTablas(iEOF).Lector.Read = False
                                    With vRegistroRechazo
                                        .Fecha = Now.ToString("dd/MM/yyyy")
                                        .Hora = vHora
                                        .Referencia = vReferencia
                                        .Operario = vCodOper
                                        .FaseRechazo = strFasesRechazo.Embalaje ' vParametro
                                        .NumeroOF = vNumeroOF
                                        .NSerie = vNSerie
                                        .RefEscandallo = lsTablas(iEOF).Lector("Referencia")
                                        .Cantidad = lsTablas(iEOF).Lector("CantidadUnidad")
                                    End With

                                    If fnINSERT_Rechazo(vRegistroRechazo) = True Then
                                        sbGrabarAccionUsuario(Name, "Registro " & lsTablas(iRechazo).Tabla_Parseada & " grabado.", vCodOper, "[Referencia=" & vReferencia & "]")
                                    End If
                                Loop
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Grabar registro de rechazo][vSQL=" & vSQL & "] - " & ex.ToString)
                        End Try

                        lsTablas(iEOF).Lector_Cerrar()
                        '=============================================================================
                    End If



                Case 3 'lecturas ignoradas                    
                    'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.
                    'rfidReader.ClearBuffer()
                    'vUltimaLectura = ""



                Case 4 'SALTAR / INSERTAR LECTURA
                    rfidReader.InventoryStop() 'DETENER LECTURAS RFID

                    aBtn(7).Text = "SALTAR LECTURA " & lbSiguiente.Text

                    pnSaltarInsertarLectura.Top = 0
                    pnSaltarInsertarLectura.Left = 0
                    pnSaltarInsertarLectura.Width = Me.Width
                    pnSaltarInsertarLectura.Height = Me.Height



                Case 5 'ATRAS (SALTAR / INSERTAR LECTURA)
                    pnSaltarInsertarLectura.Left = pnSaltarInsertarLectura.Width * -1
                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'ACTIVAR LECTURA RFID



                Case 6 'INSERTAR LECTURA
                    pnSaltarInsertarLectura.Left = pnSaltarInsertarLectura.Width * -1

                    '========================================================================================================
                    'MOSTRAR TECLADO
                    '========================================================================================================                
                    Try

                        frmTecladoNumerico.Text = "Nº Tag o Nº de Serie del Emisor"
                        vTeclado.CadenaTecleo = ""
                        vTeclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico
                        vTeclado.TeclaLibre = ""

                        AbreForm(frmTecladoNumerico, True)
                        frmTecladoNumerico.Dispose()

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Mostrando teclado] - " & ex.ToString)
                    End Try

                    If vTeclado.CadenaTecleo.Trim = "" Then
                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If
                    '========================================================================================================



                    '========================================================================================================
                    'COMPROBAR LA CADENA TECLEADA
                    '========================================================================================================                
                    Dim vMensaje As String = ""
                    Dim vCadena As String = ""
                    Dim vNTag As String = ""
                    Dim vNSerie_Emisor As String = ""

                    vCadena = vTeclado.CadenaTecleo.Trim
                    vTeclado.CadenaTecleo = ""

                    If vCadena <> "" Then
                        If Len(vCadena) > 4 Then
                            vNSerie_Emisor = "FRHE" & vCadena
                            vMensaje = "Nº Serie: " & vNSerie_Emisor
                        Else
                            vNTag = vCadena.PadLeft(4, "0")
                            vMensaje = "Tag: " & SDbl(vNTag)
                        End If
                    End If

                    sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "¿Grabar embalaje?" & vbCrLf & vbCrLf & vMensaje, True)

                    If vRespuesta = MsgBoxResult.Cancel Then
                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If
                    '========================================================================================================                



                    '========================================================================================================                
                    'GRABAR EMBALAJE
                    '========================================================================================================                                    
                    Try
                        If fnFaseEmbalaje(vNTag, vNSerie_Emisor) = False Then
                            rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
                            Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabar Embalaje manualmente][vNTag=" & vNTag & "][vNSerie_Emisor=" & vNSerie_Emisor & "]")
                    End Try

                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                    sbGrabarAccionUsuario(Name, "Embalaje leído manualmente.", vCodOper, "[vNTag=" & vNTag & "][vNSerie_Emisor=" & vNSerie_Emisor & "]")
                    '========================================================================================================                



                Case 7 'SALTAR LECTURA
                    pnSaltarInsertarLectura.Left = pnSaltarInsertarLectura.Width * -1

                    If vColaEmbalaje.NSerie_Aluminio = "" Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "No hay más lecturas.", True)
                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If



                    '================================================================================
                    'CONFIRMAR SALTO DE LECTURA
                    '================================================================================
                    sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "¿Saltar lectura?" & vbCrLf & vbCrLf & "Nº Tag: " & vColaEmbalaje.NSerie_Aluminio, True)

                    If vRespuesta = MsgBoxResult.Cancel Then
                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If
                    '================================================================================

                    sbMostrarMensaje(eTipoMensaje.Info, True, "Saltando siguiente lectura...", False)

                    '================================================================================
                    'ACTUALIZAR "FechaHoraTest" (se pone '-' por el final) PARA SALTAR ORDEN DE COLA
                    '================================================================================
                    Try
                        If fnActualizarIdentificacionAluminio(vColaEmbalaje.NSerie_Aluminio, "FechaHoraTest=FechaHoraTest+'-'") = True Then
                            sbGrabarAccionUsuario(Name, "Orden de cola saltado.", vCodOper, "[NTag=" & vColaEmbalaje.NSerie_Aluminio & "][NSerie_Emisor=" & vColaEmbalaje.NSerie_Emisor & "]")
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[NTag=" & vColaEmbalaje.NSerie_Aluminio & "][NSerie_Emisor=" & vColaEmbalaje.NSerie_Emisor & "] - " & ex.ToString)
                    End Try
                    '================================================================================

                    sbLeerColaEmbalaje(lbNTag.Tag, "Salto lectura")
                    vControlesEmbalaje.lbSiguiente.Text = "(Siguiente: " & SDbl(vColaEmbalaje.NSerie_Aluminio) & ")"

                    sbMostrarMensaje(eTipoMensaje.Info, False)

                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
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

            CheckForIllegalCrossThreadCalls = False 'Permitir acceso a un control desde un subproceso distinto a aquel en que lo creó.

            If fnAbrirTablas() = False Then vSalir = True

            'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea
            sbLimpiarPantalla()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        vTraspasa = ""



        '============================================================
        'iniciar lector RFID
        '============================================================
        '---- enlazar controles a lectura RFID ---------------
        vOrigenLectura = eOrigenLectura.Embalaje

        With vControlesEmbalaje
            .pnTitulo = pnTitulo
            .lbEmisor = lbEmisor
            .lbCarenado = lbCarenado
            .lbAluminio = lbAluminio
            .lbNTag = lbNTag
            .lbSiguiente = lbSiguiente
            .lbOpcional1 = lbOpcional1
            .lbOpcional2 = lbOpcional2
            .lbOpcional3 = lbOpcional3
            .lbOpcional4 = lbOpcional4
            .lbOpcional5 = lbOpcional5
            .lbAdicional1 = lbAdicional1
            .lbAdicional2 = lbAdicional2
            .lbAdicional3 = lbAdicional3
            .lbAdicional4 = lbAdicional4
            .lbAdicional5 = lbAdicional5
            .btnLecturasIgnoradas = aBtn(3)
        End With
        '------------------------------------------------------

        Try
            If fnComprobarConexionRFID().Result = False Then
                sbCerrar()
                Exit Sub
            End If

            sbIniciarLecturaRFID()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '============================================================



        '===================================================================================================
        'INICIALIZAR IMPRESION DE ETIQUETAS
        '===================================================================================================
        sbCargaClavesEtiquetas()
        ImpresionEtiquetas.Etiquetas.Inicializar_Imprime_Etiquetas_Barras(vConfig.CadenaConexion, "", vCodEmpre & "CabeceraEtiquetas", vCodEmpre & "DetalleEtiquetas")
        ImpresionEtiquetas.Etiquetas.sbCargaClaves(tbClaveEtiquetas)
        ImpresionEtiquetas.Etiquetas.Tablas_Disenador.Add(New SicoClases.General.ValorPar(vCodEmpre & vAnoCurso & "Articulos", "Articulos"))
        ImpresionEtiquetas.Etiquetas.vModoBusqueda = vModoBusqueda
        'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.vDirectorio = vDirectorio
        'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Iart = iArt
        'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Asignar_lsTablas(lsTablas)
        'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Show()
        '===================================================================================================

        vConfig.ImpresionRFID = fnLeerCheck(fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.ImpresionRFID))

        sbLeerColaEmbalaje("", "Form_Load") 'D2-209
        lbSiguiente.Text = "(Siguiente: " & SDbl(vColaEmbalaje.NSerie_Aluminio) & ")"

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

    Private Sub sbLimpiarPantalla()

        pnSaltarInsertarLectura.Left = pnSaltarInsertarLectura.Width * -1

        pnTitulo.Tag = "" 'NumeroOF
        pnTitulo.Tag1 = "" 'AÑO OF
        lbEmisor.Text = "ESPERANDO LECTURA..."
        lbEmisor.Tag = "" 'referencia
        lbEmisor.Tag1 = "" 'nº serie
        lbCarenado.Text = "ESPERANDO LECTURA..."
        lbCarenado.Tag = "" 'referencia
        lbCarenado.Tag1 = "" 'nº serie
        lbAluminio.Text = "ESPERANDO LECTURA..."
        lbAluminio.Tag = "" 'referencia
        lbAluminio.Tag1 = "" 'Nº SERIE EMISOR ASIGANDO
        lbNTag.Text = "- - -" 'Nº TAG ALUMINIO
        lbNTag.Tag = "" 'Nº TAG ALUMINIO
        lbSiguiente.Text = "" 'siguiente TAG para lectura

        lbOpcional1.Text = ""
        lbOpcional2.Text = ""
        lbOpcional3.Text = ""
        lbOpcional4.Text = ""
        lbOpcional5.Text = ""

        lbAdicional1.Text = ""
        lbAdicional2.Text = ""
        lbAdicional3.Text = ""
        lbAdicional4.Text = ""
        lbAdicional5.Text = ""

    End Sub

    Private Async Sub sbIniciarLecturaRFID()

        If rfidReader.ConectionStatusRFID = RFIDImpinjLibSico.Models.RFID.EEstadoConexionRFID.Conectado Then
            vTagIgnorados.Clear()
            vUltimaLectura = ""

            '---- APLICAR FILTRO PARA LEER SOLO TAGS DE ALUIMINIOS ------------------------
            'rfidReader.EPC_Filter_Use = False
            rfidReader.EPC_Filter_Use = True
            rfidReader.EPC_Filter_Text = fnPasar_A_Hexadecimal(strTipoTag.Aluminio.Substring(0, strTipoTag.Aluminio.Length - 1)) 'FRH
            '-------------------------------------------------------------------------------

            '---- nueva version ----------
            rfidReader.ReadPowerFilter = vConfigRFID.RSSID_Maximo  'potencia de filtrado
            If vConfigRFID.RSSID_Maximo <> 0 Then
                rfidReader.ApplyReadPowerFilter = True 'aplica la potencia de filtrado configurada
            End If
            rfidReader.SecondsInBuffer = 0 'tiempo de no lectura (segundos)
            '-----------------------------

            Await rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'TRUE=Solo lee una vez el TAG mientras no se vacie el buffer.            
        Else
            ' Si no esta conectado se sale de la pantalla.
            sbCerrar()
        End If

    End Sub

    Private Async Sub sbCerrar()


        '=================================================================
        'DESCONECTAR LECTOR RFID
        '=================================================================
        If IsNothing(rfidReader) = False Then
            ' Se para la lectura continua de tags
            If rfidReader.ConectionStatusRFID = RFIDImpinjLibSico.Models.RFID.EEstadoConexionRFID.Conectado Then Await rfidReader.InventoryStop()

            ' Se cierra conexion de lector RFID
            Await sbDesconectarRFID()
        End If
        '=================================================================                

        Close()

    End Sub


#End Region



End Class


