Imports C1.Win.C1FlexGrid
Imports RFIDImpinjLibSico

Public Class frmTester

#Region "Definiciones"

    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

    Dim vLoad As Boolean = False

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

        Dim vContinuar As Boolean = True 'D2-246

        Try

            Select Case vIndice
                Case 0 'ATRAS
                    vTraspasa = ""
                    sbCerrar()



                Case 1 'ACEPTAR TESTER

                    vContinuar = fnDatosCompletos() '= False Then Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>


                    If vContinuar Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Grabando Test...", False, Color.Green)

                        'If MsgBox("¿RESULTADO DE TEST CORRECTO?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                        '=========================================================================================
                        'COMUNICACION CON MAQUINA DE LLENADO
                        '(Proceso pendiente con TC)
                        '=========================================================================================
                        'ENVIAR LLENADO A PLC
                        '[...]

                        'ESPERAR RESPUESTA DEL PLC
                        '[...]
                        '=========================================================================================

                        rfidReader.InventoryStop() 'D3-160

                        Try
                            '=========================================================================================
                            'GRABAR RESULTADO TESTER
                            '=========================================================================================
                            If fnGrabarTest(lbNSerie.Text, True, "", True, "", True, "", True, "", True, "", True, "", True, "", "") = False Then
                                sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar test.", True, Color.Red)
                                rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160
                                vContinuar = False
                                'Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                            End If
                            '=========================================================================================



                            '=========================================================================================
                            'GRABAR EMISOR EN [EMISORES]
                            '=========================================================================================
                            Dim vNSerieEmisor As String = ""

                            If vContinuar Then
                                Dim vOperarios() As String = lbNTag.Tag1.Split(",") 'operario de cada fase (0=Identificacion aluminio, 1=Alimentacion, 2=Llenado)
                                vNSerieEmisor = fnGrabarEmisor(lbDesAluminio.Tag, lbNTag.Tag, lbNSerie.Text, vOperarios(0), vOperarios(1), vOperarios(2), vCodOper)
                                If vNSerieEmisor = "" Then
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar Emisor.", True, Color.Red)
                                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160
                                    vContinuar = False
                                    'Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                End If
                            End If
                            '=========================================================================================



                            '=========================================================================================
                            'GRABAR EN [Identificacion_Aluminio] el Operario, Nserie_carenado y NSerie_Emisor
                            '=========================================================================================
                            If vContinuar Then
                                If fnActualizarIdentificacionAluminio(lbNTag.Text.PadLeft(4, "0"), "OperarioTes='" & vCodOper & "', NSerie_Carenado='" & lbNSerie.Text & "', NSerie_Emisor='" & vNSerieEmisor & "', FechaHoraTest='" & Now.ToString("yyyyMMddHHmmss") & "'") = False Then
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar el operario.", True, Color.Red)
                                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160
                                    vContinuar = False
                                    'Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                End If
                            End If
                            '=========================================================================================



                            '=========================================================================================
                            'IMPRIMIR ETIQUETA RFID EMISOR
                            '=========================================================================================
                            Dim vRegArt As DataRow

                            If (vContinuar) Then
                                '---- leer datos de la referencia ----
                                '(para imprimir etiqueta emisor)
                                Dim vSQL As String = "select descripcion,vatios,voltaje,CodBarras FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia='" & lbDesAluminio.Tag & "'"
                                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                                If IsNothing(vRegArt) = True Then
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "No se ha encontrado la referencia del emisor '" & lbDesAluminio.Tag & "'.", True, Color.Red)
                                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160
                                    vContinuar = False
                                    'Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                End If
                                '-------------------------------------
                            End If
                            '=========================================================================================



                            '=====================================================================
                            'CREAR FICHERO "FRHE.ZPL"
                            '=====================================================================
                            If vContinuar = True Then
                                Try

                                    If fnCrearEmisorZPL(lbDesAluminio.Tag, vRegArt("descripcion"), vNSerieEmisor, vRegArt("vatios"), vRegArt("voltaje"), vRegArt("CodBarras"), strTipoTag.Emisor, False) = False Then
                                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160
                                        vContinuar = False
                                        'Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                    End If

                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Creando fichero '" & strTipoTag.Emisor & ".zpl" & "'] - " & ex.ToString)
                                End Try

                                vRegArt = Nothing

                                If vContinuar Then
                                    sbImprimirEtiquetaRFID(strTipoTag.Emisor)

                                    vTraspasa = ""

                                    sbLimpiarPantalla(True, True)
                                End If
                            End If
                            '=====================================================================

                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Aceptar tester] - " & ex.ToString)
                        End Try

                        'sbCerrar() '# Se quita para no pedir identificación de operario para cada test.

                        If vContinuar Then
                            rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160

                            sbMostrarMensaje(eTipoMensaje.Info, False)
                        End If
                    End If

                    txtLecturaCodBarras.Focus()



                Case 2 'RECHAZAR
                    '---- D2-165 -------------
                    'If lbNTag.Text = "" Then
                    '    sbMostrarMensaje(eTipoMensaje.Info, True, "Falta el aluminio.", True, Color.Red)
                    '    Exit Sub
                    'End If
                    '-------------------------

                    vContinuar = True

                    vTraspasa = lbNSerie.Text
                    vTraspasa1 = lbNTag.Text 'D2-165

                    AbreForm(frmRechazoTest, True)
                    frmRechazoTest.Dispose()



                    If vTraspasa = "OK" Then
                        '=========================================================================================
                        'GRABAR EN [Identificacion_Aluminio] el Operario
                        '=========================================================================================
                        If fnActualizarIdentificacionAluminio(lbNTag.Text.PadLeft(4, "0"), "OperarioTes='',NSerie_Carenado='',NSerie_Emisor=''") = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar el operario.", True, Color.Red)
                            vContinuar = False
                            'Exit Sub
                        End If
                        '=========================================================================================


                        If vContinuar Then
                            'Comprobar si el rechazo es de CARENADO / ALUMINIO
                            If vTraspasa1 = "C" Then 'CARENADO
                                '---- Obtener el NumeroOF del carenado -------------
                                Dim vAñoOF_Carenado As String = ""
                                Dim vNumeroOF_Carenado As String = ""
                                Dim vRef_Carenado As String = ""

                                Try
                                    Dim vRegCar As DataRow
                                    vSQL = "select NumeroOF,FechaFabricacion,Referencia from " & lsTablas(iCar).Tabla_Parseada & " where nserie='" & lbNSerie.Text & "'"
                                    vRegCar = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                                    If IsNothing(vRegCar) = False Then
                                        vNumeroOF_Carenado = vRegCar("NumeroOF")
                                        vAñoOF_Carenado = vRegCar("FechaFabricacion").ToString.Substring(0, 4)
                                        vRef_Carenado = vRegCar("Referencia")
                                    End If
                                    vRegCar = Nothing
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Obtener NumeroOF de carenado][vSQL=" & vSQL & "] - " & ex.ToString)
                                End Try
                                '---------------------------------------------------



                                '=========================================================================================
                                'GRABAR MOVIMIENTO DE RECHAZO EN [Movimiento_Fabricacion]                        
                                '=========================================================================================
                                If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida_Rechazo, lbDesCarenado.Tag, 1, vNumeroOF_Carenado) = False Then
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar movimiento de rechazo.", True, Color.Red)
                                    vContinuar = False
                                    'Exit Sub
                                End If
                                '=========================================================================================



                                If vContinuar Then
                                    '=============================================================================
                                    'GRABAR REGISTRO DE RECHAZO
                                    '=============================================================================
                                    Dim vHora As String = Now.ToString("HH:mm:ss")
                                    Dim vTablaEOF As String = "[" & vCodEmpre & vAñoOF_Carenado & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"

                                    vSQL = "SELECT * FROM " & vTablaEOF & " WHERE NumeroOF='" & vNumeroOF_Carenado & "' ORDER BY id"

                                    Try
                                        lsTablas(iEOF).Lector_Cargar(vSQL)

                                        If IsNothing(lsTablas(iEOF).Lector) = False Then
                                            Do Until lsTablas(iEOF).Lector.Read = False
                                                With vRegistroRechazo
                                                    .Fecha = Now.ToString("dd/MM/yyyy")
                                                    .Hora = vHora
                                                    .Referencia = vRef_Carenado
                                                    .Operario = vCodOper
                                                    .FaseRechazo = strFasesRechazo.Tester ' vParametro
                                                    .NumeroOF = vNumeroOF_Carenado
                                                    .NSerie = lbNSerie.Text
                                                    .RefEscandallo = lsTablas(iEOF).Lector("Referencia")
                                                    .Cantidad = lsTablas(iEOF).Lector("CantidadUnidad")
                                                End With

                                                If fnINSERT_Rechazo(vRegistroRechazo) = True Then
                                                    sbGrabarAccionUsuario(Name, "Registro " & lsTablas(iRechazo).Tabla_Parseada & " grabado.", vCodOper, "[RefCarenado=" & vRef_Carenado & "]")
                                                End If
                                            Loop
                                        End If
                                    Catch ex As Exception
                                        sbOnERROR(Name, ex.Message, "[Grabar registro de rechazo][vSQL=" & vSQL & "] - " & ex.ToString)
                                    End Try

                                    lsTablas(iEOF).Lector_Cerrar()
                                    '=============================================================================


                                    sbMostrarMensaje(eTipoMensaje.Info, True, "RECHAZO DE CARENADO GRABADO.", True, Color.Red)

                                    '---- D2-154 ----------------------------------
                                    'lbNSerie.Text = ""
                                    'lbDesCarenado.Tag = ""
                                    'lbDesCarenado.Text = ""
                                    'lbDesCarenado.ForeColor = Color.Green
                                    'lbNSerie.ForeColor = Color.Green

                                    rfidReader.ClearBuffer(pnCarenado.Tag) 'D1-157
                                    '---- D1-206 -----------
                                    rfidReader.ClearBuffer(pnAluminio.Tag)
                                    'sbLimpiarPantalla(False, True)
                                    sbLimpiarPantalla(True, True)
                                    '-------------------
                                    '-----------------------------------------------                            
                                End If
                            Else 'SI SE RECHAZA EL ALUMINIO, SE VACIA TODOS LOS DATOS (SE VUELVE A INICIAR PROCESO COMPLETO).
                                fnGestionarRechazo_Aluminio(lbNTag.Text, False)

                                sbMostrarMensaje(eTipoMensaje.Info, True, "RECHAZO DE ALUMINIO GRABADO.", True, Color.Red)

                                'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.

                                'rfidReader.ClearBuffer() 'D1-154                            
                                vUltimaLectura = "" 'D1-154

                                sbLimpiarPantalla(True, True)

                                '---- D1-154 -----------------------------
                                rfidReader.ClearBuffer(pnAluminio.Tag)
                                rfidReader.ClearBuffer(pnCarenado.Tag)
                                '------------------------------------

                                '---- Crear archivo de aviso de rechazo para puesto de alimentacion -----------
                                sbCrearAvisoRechazo()
                                '------------------------------------------------------------------------------
                            End If

                            vTraspasa = ""
                            vTraspasa1 = ""

                            'sbCerrar() '# Se quita para no pedir identificación de operario para cada test.
                        End If 'Fin: vContinuar

                    Else 'Cancelado/Atras 
                        '---- 'D1-206 -----------------
                        vUltimaLectura = ""
                        rfidReader.ClearBuffer(pnCarenado.Tag)
                        rfidReader.ClearBuffer(pnAluminio.Tag)
                        sbLimpiarPantalla(True, True)
                        '------------------------------
                    End If

                    txtLecturaCodBarras.Focus()



                Case 3 'lecturas ignoradas                    
                    'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.
                    'rfidReader.ClearBuffer()
                    'vUltimaLectura = ""

                    txtLecturaCodBarras.Focus()



                Case 4 'ULTIMOS TEST OK
                    rfidReader.InventoryStop()

                    AbreForm(frmUltimosTestOK, True)
                    frmUltimosTestOK.Dispose()

                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                    txtLecturaCodBarras.Focus()


                Case 5 'vaciar buffer 'D4-206
                    vUltimaLectura = ""
                    rfidReader.ClearBuffer()
                    vTagIgnorados.Clear()

                    txtLecturaCodBarras.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vIndice=" & vIndice & "] - " & ex.ToString)
        End Try

    End Sub

#End Region



#Region "Label"
    ''' <summary>
    ''' Nserie de Carenado.
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub lbNSerie_Click(sender As Object, e As EventArgs) Handles lbNSerie.Click

        If vConfig.Lectura_Carenado_Requerida = False Then
            'Aplicación configurada para trabajar sin etiqueta de carenado.
            MsgBox($"Lectura de carenado no requerida{Environment.NewLine}{Environment.NewLine}(Configurado sin etiqueta de carenado).", MsgBoxStyle.OkOnly)
        Else
            vUltimaLectura = ""

            sbLimpiarPantalla(False, True)

            'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.
            'rfidReader.ClearBuffer()

            'vUltimaLectura = ""        
            rfidReader.ClearBuffer(pnCarenado.Tag) 'D1-154
            sbVaciarBufferIgnorados("Tester_lbNSerie_Click") 'D1-154

            txtLecturaCodBarras.Focus()
        End If

    End Sub

    Private Sub lbNTag_Click(sender As Object, e As EventArgs) Handles lbNTag.Click

        vUltimaLectura = ""

        sbLimpiarPantalla(True, False)

        'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.
        'rfidReader.ClearBuffer()

        'vUltimaLectura = ""
        rfidReader.ClearBuffer(pnAluminio.Tag) 'D1-154
        sbVaciarBufferIgnorados("Tester_lbNTag_Click") 'D1-154

        txtLecturaCodBarras.Focus()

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

        vLoad = True

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            txtLecturaCodBarras.Left = txtLecturaCodBarras.Width * -1

            CheckForIllegalCrossThreadCalls = False 'Permitir acceso a un control desde un subproceso distinto a aquel en que lo creó.

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        'aBtn(3).Width = 0 'se oculta con Width porque con Visible se bloquea.

        '---- D2-250 -------------------------------
        pnCarenado.Text = "CARENADO"
        If vConfig.Lectura_Carenado_Requerida = False Then
            pnCarenado.Text = pnCarenado.Text & vbCrLf & "(sin lectura)"
        End If
        '-------------------------------------------

        sbLimpiarPantalla(True, True)



        '============================================================
        'iniciar lector RFID
        '============================================================
        Try

            '---- enlazar controles a lectura RFID ---------------
            vOrigenLectura = eOrigenLectura.Tester

            With vControlesTester
                .lbDesAluminio = lbDesAluminio
                .lbDesCarenado = lbDesCarenado
                .lbNTag = lbNTag
                .lbNSerie = lbNSerie
                .lbCliente = lbCliente
                .btnLecturasIgnoradas = aBtn(3)
                .pnAluminio = pnAluminio
                .pnCarenado = pnCarenado
            End With
            '------------------------------------------------------

            If fnComprobarConexionRFID().Result = False Then
                sbCerrar()
                Exit Sub
            End If

            sbIniciarLecturaRFID()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '============================================================

        vLoad = False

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

    Private Function fnDatosCompletos() As Boolean

        fnDatosCompletos = False

        Try

            '=========================================================================================
            'COMPROBAR DATOS
            '=========================================================================================
            If lbNTag.Text = "" Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Falta el aluminio.", True, Color.Red)
                Exit Function
            End If


            If vConfig.Lectura_Carenado_Requerida = True Then 'D2-250 (comprobar si se trabaja con etiqueta de carenado)
                If lbNSerie.Text = "" Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Falta el carenado.", True, Color.Red)
                    Exit Function
                End If
            End If

            If lbDesAluminio.Tag1.ToString.ToUpper <> lbDesCarenado.Tag.ToString.ToUpper Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Carenado no valido para esta orden.", True, Color.Red)
                Exit Function
            End If
            '=========================================================================================

            fnDatosCompletos = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Async Sub sbCerrar()

        '=================================================================
        'DESCONECTAR LECTOR RFID
        '=================================================================
        If IsNothing(rfidReader) = False Then
            ' Se para la lectura continua de tags
            If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then Await rfidReader.InventoryStop()

            ' Se cierra conexion de lector RFID
            Await sbDesconectarRFID()
        End If
        '=================================================================                

        Close()

    End Sub

    Private Async Sub sbIniciarLecturaRFID()

        If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then
            vTagIgnorados.Clear()
            vUltimaLectura = ""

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

    Private Sub sbLimpiarPantalla(pLimpiarAluminio As Boolean, pLimpiarCarenado As Boolean)

        If pLimpiarAluminio = True Then
            lbDesAluminio.Text = "ESPERANDO..."
            lbDesAluminio.ForeColor = Color.Gray
            lbDesAluminio.Tag = "" 'Ref.Emisor
            lbDesAluminio.Tag1 = "" 'Ref.Carenado (Identificación aluminio)
            lbNTag.Text = ""
            lbNTag.Tag = "" 'NumeroOF
            lbNTag.Tag1 = "" 'operarios fases
            lbCliente.Text = ""
            lbCliente.Tag = "" 'RefAluminio
            lbCliente.Tag1 = "" 'año OF            
        End If

        If pLimpiarCarenado = True Then
            lbDesCarenado.Text = "ESPERANDO..."
            lbDesCarenado.ForeColor = Color.Gray
            lbDesCarenado.Tag = "" 'Ref.Carenado (leido de Carenados)
            lbNSerie.Text = ""
        End If

        '---- Controlar rfidReader=NOTHING ---------------------------------
        If vLoad = False Then
            sbVaciarBufferIgnorados("Tester_sbLimpiarPantalla") 'D1-154
        End If
        '-------------------------------------------------------------------

    End Sub

    Private Sub frmTester_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += fnProcesarCadenaLeida(e)
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '        lbNSerie.Tag = ""
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub lbNSerie_KeyDown(sender As Object, e As KeyEventArgs) Handles lbNSerie.KeyDown

        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub lbDesCarenado_Click(sender As Object, e As EventArgs) Handles lbDesCarenado.Click

        '========================================================================================================
        'MOSTRAR TECLADO
        '========================================================================================================                
        Try

            frmTecladoNumerico.Text = "Nº de Serie del Carenado"
            vTeclado.CadenaTecleo = ""
            vTeclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico
            vTeclado.TeclaLibre = ""

            AbreForm(frmTecladoNumerico, True)
            frmTecladoNumerico.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Mostrando teclado] - " & ex.ToString)
        End Try



        If (Not String.IsNullOrEmpty(vTeclado.CadenaTecleo)) Then
            'Se quita FRHC (por si se lee con el lector) y se pone por defecto
            lbNSerie.Text = "FRHC" & vTeclado.CadenaTecleo.Replace("FRHC", "")



            '---- D4-246 ---------------------------------------
            sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo datos...", False, Color.Green)

            Try
                sbLecturaCarenado(lbNSerie.Text, True) 'D4-246                
            Catch ex As Exception

            End Try

            sbMostrarMensaje(eTipoMensaje.Info, False)
            '-----------------------------------------------------
        End If
        '========================================================================================================

    End Sub

    Private Sub pnTitulo_KeyDown(sender As Object, e As KeyEventArgs) Handles pnTitulo.KeyDown

        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub pnCentral_KeyDown(sender As Object, e As KeyEventArgs) Handles pnCentral.KeyDown
        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub TLAluminios_KeyDown(sender As Object, e As KeyEventArgs) Handles TLAluminios.KeyDown
        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub TLQuitar_KeyDown(sender As Object, e As KeyEventArgs) Handles TLQuitar.KeyDown
        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub TLBotonera_KeyDown(sender As Object, e As KeyEventArgs) Handles TLBotonera.KeyDown
        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub


    Private Sub pnSuperior_KeyDown(sender As Object, e As KeyEventArgs) Handles pnSuperior.KeyDown
        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Sub frmTester_aBtn_SICOBoton_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aBtn_SICOBoton_KeyDown

        'Try

        '    If (e.KeyCode <> Keys.Enter) Then
        '        lbNSerie.Tag += e.KeyCode.ToString
        '    Else
        '        lbNSerie.Text = lbNSerie.Tag
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[lbNSerie.tag={lbNSerie.Tag}]", True)
        'End Try

    End Sub

    Private Function fnProcesarCadenaLeida(pCadena As String)

        'Dim vRetorno As String = ""

        'Try

        '    If (e.KeyCode >= 32 And e.KeyCode <= 126) Then
        '        Select Case e.KeyCode
        '            Case Keys.Space
        '                vRetorno = vRetorno & " "

        '            Case 48 To 57 'numeros
        '                vRetorno = vRetorno & e.KeyCode.ToString.Substring(e.KeyCode.ToString.Length - 1)

        '            Case Else
        '                vRetorno = vRetorno & e.KeyCode.ToString
        '        End Select
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, $"[vRetorno={vRetorno}]", True)
        'End Try


        'Return vRetorno

    End Function



    Private Sub txtLecturaCodBarras_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles txtLecturaCodBarras.SicoText_KeyDown

        If e.KeyCode = Keys.Enter Then
            lbNSerie.Text = txtLecturaCodBarras.Text
            txtLecturaCodBarras.Text = ""

            '---- D4-246 ---------------------------------------
            sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo datos...", False, Color.Green)

            Try
                sbLecturaCarenado(lbNSerie.Text, True) 'D4-246
            Catch ex As Exception

            End Try

            sbMostrarMensaje(eTipoMensaje.Info, False)
            '-----------------------------------------------------

        End If

    End Sub

#End Region

End Class

