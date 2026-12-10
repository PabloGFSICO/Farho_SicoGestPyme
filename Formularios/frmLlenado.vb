Imports C1.Win.C1FlexGrid
Imports RFIDImpinjLibSico

Imports Opc.Ua
Imports Opc.Ua.Client
Imports Siemens.UAClientHelper

Public Class frmLlenado

#Region "Definiciones"

    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================
    Dim apnL As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Panel.SicoPanel)
    Dim apnDosiL As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Panel.SicoPanel)
    Dim apnResL As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Panel.SicoPanel)

    ' Para OPC
    Dim WithEvents vOpc As New clsOpc
    Private Delegate Sub KeepAliveInvoker() ' Necesario par que no de erro de Subprocesos
    Private Delegate Sub ResetUIInvoker() ' Necesario par que no de erro de Subprocesos
    Private Delegate Sub StatusInvoker() ' Necesario par que no de erro de Subprocesos

    Dim URL_EndPoint As String = ""
    Dim vEndPoint As String = ""
    Dim vInterval As String = ""

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        apnL = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Panel.SicoPanel)("pnL", Me)
        apnDosiL = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Panel.SicoPanel)("pnDosiL", Me)
        apnResL = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Panel.SicoPanel)("pnResL", Me)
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
                    vTraspasa = ""
                    sbCerrar()



                Case 1 'iniciar llenado
                    If lbDescripcion1.Tag = "" And lbDescripcion2.Tag = "" Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "No se ha leído ningun aluminio.", True, Color.Red)
                        Exit Sub
                    End If

                    If SDbl(lbCantidad.Tag) = 0 Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, lbCantidad.Text, True, Color.Red)
                        Exit Sub
                    Else
                        sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "¿Iniciar llenado?", True)
                        If vRespuesta = MsgBoxResult.Cancel Then Exit Sub
                    End If

                    '=========================================================================================
                    'COMUNICACION CON MAQUINA DE LLENADO
                    '(Proceso pendiente con TC)
                    '=========================================================================================
                    'ENVIAR LLENADO A PLC
                    '[...]

                    'ESPERAR RESPUESTA DEL PLC
                    '[...]
                    '=========================================================================================
                    '=========================================================================================
                    ' Aqui se va a comprobar que haya alguna boca activa y se hayan detectado Radiadores.
                    ' Si es así se inicia el proceso de llenado.
                    If vEndPoint.Trim <> "" And URL_EndPoint.Trim <> "" Then
                        If Not fnIniciarLlenadoOPC() Then Exit Sub

                        ' Este lo pongo para las pruebas. 
                        ' Despues lo que está abajo hay que cambiarlo al proceso de llenado.
                        Exit Sub
                    End If
                    '=========================================================================================



                    '=========================================================================================
                    'GRABAR EN [Identificacion_Aluminio] el Operario
                    '=========================================================================================
                    If lbDescripcion1.Tag <> "" Then
                        If fnActualizarIdentificacionAluminio(lbDescripcion1.Tag1.Substring(strTipoTag.Aluminio.Length * 2, 4), "OperarioLle='" & vCodOper & "'") = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar el operario en Aluminio Nº1.", True, Color.Red)
                            Exit Sub
                        End If
                    End If

                    If lbDescripcion2.Tag <> "" Then
                        If fnActualizarIdentificacionAluminio(lbDescripcion2.Tag1.Substring(strTipoTag.Aluminio.Length * 2, 4), "OperarioLle='" & vCodOper & "'") = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar el operario en Aluminio Nº2.", True, Color.Red)
                            Exit Sub
                        End If
                    End If
                    '=========================================================================================



                    sbMostrarMensaje(eTipoMensaje.Info, True, "Llenado finalizado.", True, Color.Green)

                    sbLimpiarPantalla()



                Case 2 'quitar aluminio n1
                    sbQuitarAluminio1()

                    sbVaciarBufferIgnorados("Llenado_QuitarA1")



                Case 3 'quitar alimunio n2
                    sbQuitarAluminio2()

                    sbVaciarBufferIgnorados("Llenado_QuitarA2")



                Case 4 'rechazo
                    pnRechazo.Dock = DockStyle.Fill

                    rfidReader.InventoryStop()
                    rfidReader.ClearBuffer()
                    vTagIgnorados.Clear()
                    vUltimaLectura = ""

                    'rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
                    rfidReader.InventoryStart(True)



                Case 5 'cancelar
                    pnRechazo.Dock = DockStyle.None
                    pnRechazo.Left = pnRechazo.Width * -1



                Case 6 'lecturas ignoradas                    
                    'lbDescripcion1.Multilinea = True
                    'lbDescripcion1.Dock = DockStyle.None
                    'lbDescripcion1.Dock = DockStyle.Fill
                    'aBtn(6).Width = 0
                    'rfidReader.ClearBuffer()
                    'vUltimaLectura = ""



                Case 7 'ultimos llenados
                    rfidReader.InventoryStop()

                    AbreForm(frmUltimosLeidos_, True)
                    frmUltimosLeidos_.Dispose()

                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                Case 8 'Paso +1
                    If vOpc.IsConnected Then
                        vOpc.Write_Value("P_PASO", "True")
                    End If

                Case 9 ' Abortar Llenado
                    sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "¿Esta Seguro que quiere ABORTAR el Llenado?", True)
                    If vRespuesta = MsgBoxResult.Cancel Then Exit Sub

                    If vOpc.IsConnected Then
                        vOpc.Write_Value("TP_ABORTAR", "True")
                    End If

                    pnLlenado.Dock = DockStyle.None
                    pnLlenado.Left = pnLlenado.Width * -1

                Case 10 ' Finalizar Llenado
                    sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "¿Esta Seguro que quiere FINALIZAR el Llenado?", True)
                    If vRespuesta = MsgBoxResult.Cancel Then Exit Sub
                    'If vOpc.IsConnected Then
                    '    vOpc.Write_Value("TP_ABORTAR", "True")
                    'End If

                    pnLlenado.Dock = DockStyle.None
                    pnLlenado.Left = pnLlenado.Width * -1

                    '=========================================================================================
                    'GRABAR EN [Identificacion_Aluminio] el Operario
                    '=========================================================================================
                    If lbDescripcion1.Tag <> "" Then
                        If fnActualizarIdentificacionAluminio(lbDescripcion1.Tag1.Substring(strTipoTag.Aluminio.Length * 2, 4), "OperarioLle='" & vCodOper & "'") = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar el operario en Aluminio Nº1.", True, Color.Red)
                            Exit Sub
                        End If
                    End If

                    If lbDescripcion2.Tag <> "" Then
                        If fnActualizarIdentificacionAluminio(lbDescripcion2.Tag1.Substring(strTipoTag.Aluminio.Length * 2, 4), "OperarioLle='" & vCodOper & "'") = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar el operario en Aluminio Nº2.", True, Color.Red)
                            Exit Sub
                        End If
                    End If
                    '=========================================================================================



                    sbMostrarMensaje(eTipoMensaje.Info, True, "Llenado finalizado.", True, Color.Green)

                    sbLimpiarPantalla()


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

            If vOpc.IsConnected Then vOpc.DisonnectToEndpoint()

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

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        pnRechazo.Left = pnRechazo.Width * -1

        pnLlenado.Left = pnLlenado.Width * -1

        'aBtn(6).Width = 0 'se oculta con Width porque con Visible se bloquea.

        sbLimpiarPantalla()



        '============================================================
        'iniciar lector RFID
        '============================================================
        Try

            '---- enlazar controles a lectura RFID ---------------
            vOrigenLectura = eOrigenLectura.Llenado

            With vControlesLlenado
                .lbAluminioN1 = lbDescripcion1
                .lbAluminioN1.Multilinea = True
                .lbAluminioN1.Dock = DockStyle.None
                .lbAluminioN1.Dock = DockStyle.Fill
                .lbAluminioN2 = lbDescripcion2
                .lbAluminioN2.Multilinea = True
                .lbAluminioN2.Dock = DockStyle.None
                .lbAluminioN2.Dock = DockStyle.Fill
                .lbCantidad = lbCantidad
                .btnBoton1 = aBtn(2)
                .btnBoton1.Text = ""
                .btnBoton2 = aBtn(3)
                .btnBoton2.Text = ""
                .vCantidadN1 = 0
                .vCantidadN2 = 0
                .pnRechazo = pnRechazo
                .btnLecturasIgnoradas = aBtn(6)
            End With
            '------------------------------------------------------

            If fnComprobarConexionRFID().Result = False Then
                sbCerrar()
                Exit Sub
            End If

            sbIniciarLecturaRFID()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Iniciando lector RFID] - " & ex.ToString)
        End Try
        '============================================================



        '============================================================
        'CONECTAR ENDPOINT OPC_SERVER
        '============================================================        
        pnOPC.Visible = False

        Try
            URL_EndPoint = fnConfigEndPointOPCServer(False, eConfigEndPointOPCServer.URL)
            vEndPoint = fnConfigEndPointOPCServer(False, eConfigEndPointOPCServer.EndPoint)
            vInterval = fnConfigEndPointOPCServer(False, eConfigEndPointOPCServer.Interval) ' Intervalo

            If vEndPoint.Trim <> "" And URL_EndPoint.Trim <> "" Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Conectando con OPC Server...", False, Color.Green)

                pnOPC.Visible = True
                pnOPC.ForeColor = Color.FromArgb(255, 192, 192) 'inicialmente desconectado
                pnOPC.Text = "OPC Server: Desconectado."


                vOpc.Url = URL_EndPoint
                vOpc.EndPoint = vEndPoint
                vOpc.ReadInterval = Val(vInterval)

                sbConectarOpc()

            End If

        Catch ex As Exception
            ' Se puso en la funcion de conexion con end point
            ''sbOnERROR(Name, ex.Message, "[Conectando EndPoint OPC_Server] - " & ex.ToString, False)
            ''sbMostrarMensaje(eTipoMensaje.Info, True, "Error al conectar con OPC Server.", True, Color.Red)
        End Try

        sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)
        '============================================================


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

            rfidReader.EPC_Filter_Use = True
            rfidReader.EPC_Filter_Text = fnPasar_A_Hexadecimal(strTipoTag.Aluminio)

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

    Private Sub sbVaciarAluminio1()
        lbDescripcion1.Text = ""
        lbDescripcion1.Tag = "" 'referencia del aluminio
        lbDescripcion1.Tag1 = "" 'nº de tag leido (completo)        
        aBtn(2).Text = "" 'nº tag (solo ID_Aluminio)
    End Sub

    Private Sub sbVaciarAluminio2()
        lbDescripcion2.Text = ""
        lbDescripcion2.Tag = "" 'referencia del aluminio
        lbDescripcion2.Tag1 = "" 'nº de tag leido        
        aBtn(3).Text = "" 'nº tag (solo ID_Aluminio)       
    End Sub

    Private Sub sbQuitarAluminio1()

        'sbVaciarAluminio1()

        If lbDescripcion2.Tag = "" Then
            lbCantidad.Color_Solido = Color.FromArgb(192, 192, 0)
            lbCantidad.Text = "Esperando lectura de aluminio..."
            lbCantidad.Tag = "" 'cantidad a llenar                                
        Else
            lbCantidad.Color_Solido = Color.Green
            lbCantidad.Text = vControlesLlenado.vCantidadN2 & " ml."
            lbCantidad.Tag = vControlesLlenado.vCantidadN2.ToString  'cantidad a llenar                                
        End If

        'aBtn(6).Width = 0

        'rfidReader.ClearBuffer()

        vUltimaLectura = ""
        rfidReader.ClearBuffer(lbDescripcion1.Tag1) 'D1-154

        sbVaciarAluminio1()

    End Sub

    Private Sub sbQuitarAluminio2()

        'sbVaciarAluminio2()

        If lbDescripcion1.Tag = "" Then
            lbCantidad.Color_Solido = Color.FromArgb(192, 192, 0)
            lbCantidad.Text = "Esperando lectura de aluminio..."
            lbCantidad.Tag = "" 'cantidad a llenar                                
        Else
            lbCantidad.Color_Solido = Color.Green
            lbCantidad.Text = vControlesLlenado.vCantidadN1 & " ml."
            lbCantidad.Tag = vControlesLlenado.vCantidadN1.ToString  'cantidad a llenar                                
        End If

        'aBtn(6).Width = 0

        'rfidReader.ClearBuffer()

        vUltimaLectura = ""
        rfidReader.ClearBuffer(lbDescripcion2.Tag1) 'D1-154

        sbVaciarAluminio2()

    End Sub

    Private Sub sbLimpiarPantalla()

        sbVaciarAluminio1()
        sbVaciarAluminio2()

        lbCantidad.Color_Solido = Color.FromArgb(192, 192, 0)
        lbCantidad.Text = "Esperando lectura de aluminio..."
        lbCantidad.Tag = "" 'cantidad a llenar                        

        sbVaciarBufferIgnorados("Llenado_sbLimpiarPantalla")

        vUltimaLectura = ""

    End Sub




#End Region

#Region "Metodos Relacionados con OPC"

    Private Sub sbConectarOpc()
        Try
            vOpc.EndPoint = vEndPoint
            vOpc.ConnectToServer(vEndPoint) ' Conecta con el Servidor y con el endpoint Seleccionado

            If vOpc.IsConnected Then
                pnOPC.ForeColor = Color.FromArgb(192, 255, 192) 'conectado                    
                pnOPC.Text = "OPC Server: Conectado."
            Else
                sbMostrarMensaje(eTipoMensaje.Info, True, "No se ha podido conectar con OPC Server.", True, Color.Red)
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Conectando EndPoint OPC_Server] - " & ex.ToString, False)
            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al conectar con OPC Server.", True, Color.Red)
        End Try
    End Sub

    Private Function fnIniciarLlenadoOPC() As Boolean

        Dim lstBocaHabilitada As New List(Of String)
        Dim lstRadiadores As New List(Of String)
        Dim bHayBocas As Boolean = False
        Dim bHayRadiadores As Boolean = False

        Dim bIniciado As Boolean = False
        Dim sModelo As String = "SIN MODELO"

        Try

            ' Prinero si no son la misma consiga que avise y no siga
            If vControlesLlenado.vCantidadN1 <> vControlesLlenado.vCantidadN2 Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "La Capacidad de los radiadores es diferente. Retire los radiadores", True, Color.Red)
                Return bIniciado
                Exit Function
            End If

            ' Se comprueba si esta conectado. Si no se intenta conectar.
            ' Si no se pudo se sale del proceso
            If Not vOpc.IsConnected Then
                sbConectarOpc()
                If Not vOpc.IsConnected Then Return bIniciado : Exit Function
            End If
            '------------------

            lstBocaHabilitada.Clear()
            lstRadiadores.Clear()

            For i = 0 To 3
                lstBocaHabilitada.Add(vOpc.Read_Value("TP_HABILITADA_L" & (i + 1).ToString))
                lstRadiadores.Add(vOpc.Read_Value("RADIADOR_L" & (i + 1).ToString))

                If lstBocaHabilitada(i) = "True" Then
                    bHayBocas = True
                    If lstRadiadores(i) = "True" Then bHayRadiadores = True
                End If
            Next

            ' Aquí se mira si hay lineas habilitadas. Si no hay se Avisa y se Sale
            If Not bHayBocas Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "No hay ninguna Boca Habilitada", True, Color.Red)
                ' Aquí se mira si hay detectados Radiadores. Si no hay se avisa y se Sale
            ElseIf Not bHayRadiadores Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "No se detectaron Radiadores para llenar", True, Color.Red)
            Else
                ' Si todo OK. Se envia Modelo Consigna y se Inicia proceso de LLenado


                If lbDescripcion1.Tag.trim <> "" Then
                    sModelo = lbDescripcion1.Tag
                ElseIf lbDescripcion2.Tag.trim <> "" Then
                    sModelo = lbDescripcion2.Tag
                End If

                vOpc.Write_Value("SICO_MODELO", sModelo)
                ''lbCantidad.Text = "960"
                ''lbCantidad.Tag = "840" : lbCantidad.Text = "840 ml."
                'vOpc.Write_Value("SICO_CONSIGNA", lbCantidad.Text)

                vOpc.Write_Value("SICO_CONSIGNA", IIf(lbCantidad.Tag <> "", lbCantidad.Tag, "0"))

                vOpc.Write_Value("TP_INICIAR_A", "True")


                pnLlenado.Dock = DockStyle.Fill
                lbModelo.Text = sModelo
                'lbConsigna.Text = lbCantidad.Text & " ml"
                lbConsigna.Text = IIf(lbCantidad.Tag <> "", lbCantidad.Tag, "0") & " ml"

                'lbPaso.Text = vOpc.StepToString(vOpc.Read_Value("PASO"))

                For i = 0 To apnL.Count - 1
                    apnL(i).Tag = ""
                    apnL(i).Image.Tag = ""
                    apnL(i).Image = ImageList1.Images(0)
                Next

                For i = 0 To apnL.Count - 1
                    apnL(i).Image = ImageList1.Images(0)
                    apnDosiL(i).Texto = "0 ml"
                    'apnResL(i).Texto = lbCantidad.Text & " ml"
                    apnResL(i).Texto = IIf(lbCantidad.Tag <> "", lbCantidad.Tag, "0") & " ml"
                    apnL(i).ImageAlign = ContentAlignment.MiddleCenter


                    If lstBocaHabilitada(i) = "True" Then
                        apnL(i).Color_Form_Ini = Color.Green
                        apnL(i).Color_Form_Fin = Color.Green
                        If lstRadiadores(i) = "True" Then
                            apnL(i).Image = ImageList1.Images(1)
                            apnL(i).ImageAlign = ContentAlignment.MiddleCenter
                        End If
                    Else
                        apnL(i).Color_Form_Ini = Color.Red
                        apnL(i).Color_Form_Fin = Color.Red
                    End If
                Next i

                apnL(1).Image = ImageList1.Images(1)
                apnL(1).ImageAlign = ContentAlignment.MiddleCenter


                bIniciado = True
            End If

        Catch ex As Exception

        End Try

        Return bIniciado

    End Function

    Private Sub vOpc_KeepAlive() Handles vOpc.KeepAlive
        ' Esto es necesario para que no de error de Subprocesos.
        ' Hay que ponerlo is se modifica algun valor de algun control de pantalla
        If Me.InvokeRequired Then
            Me.Invoke(New KeepAliveInvoker(AddressOf vOpc_KeepAlive))
            Exit Sub
        End If
        '----------------------------

        If vOpc.IsConnected Then

            pnOPC.ForeColor = Color.FromArgb(192, 255, 192) 'conectado                    
            pnOPC.Text = "OPC Server: Conectado."

            lbPaso.Text = vOpc.StepToString(vOpc.Read_Value("PASO"))
            For i = 0 To apnL.Count - 1
                If vOpc.Read_Value("TP_HABILITADA_L" & (i + 1).ToString) Then
                    If apnL(i).Tag <> "HABILITADA" Then
                        apnL(i).Color_Form_Ini = Color.Green
                        apnL(i).Color_Form_Fin = Color.Green
                    End If

                    apnL(i).Tag = "HABILITADA"

                    If vOpc.Read_Value("RADIADOR_L" & (i + 1).ToString) = "True" Then
                        If IsNothing(apnL(i).Image) Then
                            apnL(i).Image = ImageList1.Images(1)
                        End If

                        If apnL(i).Image.Tag <> "TRUE" Then apnL(i).Image = ImageList1.Images(1)
                        apnL(i).ImageAlign = ContentAlignment.MiddleCenter
                        apnL(i).Image.Tag = "TRUE"
                        apnDosiL(i).Texto = vOpc.Read_Value("D_CAUDAL_TL" & " ml")
                        apnResL(i).Texto = vOpc.Read_Value("D_DIF_TL" & " ml")
                    Else
                        If IsNothing(apnL(i).Image) Then
                            apnL(i).Image = ImageList1.Images(0)
                        End If
                        If apnL(i).Image.Tag <> "FALSE" Then apnL(i).Image = ImageList1.Images(0)
                        apnL(i).Image.Tag = "FALSE"
                        apnDosiL(i).Texto = "0 ml"
                        'apnResL(i).Texto = lbCantidad.Text & " ml"
                        apnResL(i).Texto = IIf(lbCantidad.Tag <> "", lbCantidad.Tag, "0") & " ml"
                    End If

                Else
                    If apnL(i).Tag <> "DESHABILITADA" Then
                        apnL(i).Color_Form_Ini = Color.Red
                        apnL(i).Color_Form_Fin = Color.Red
                        apnL(i).Image = ImageList1.Images(0)
                        apnDosiL(i).Texto = "0 ml"
                        'apnResL(i).Texto = lbCantidad.Text & " ml"
                        apnResL(i).Texto = IIf(lbCantidad.Tag <> "", lbCantidad.Tag, "0") & " ml"
                    End If

                    apnL(i).Tag = "DESHABILITADA"
                End If
            Next
        Else
            pnOPC.ForeColor = Color.FromArgb(255, 192, 192) 'inicialmente desconectado
            pnOPC.Text = "OPC Server: Desconectado."

        End If
    End Sub

    Private Sub vOpc_Status(status As String, showmsgDialog As Boolean, modal As Boolean, backgroudcolor As Color) Handles vOpc.Status

        If showmsgDialog Then
            'MsgBox(status, MsgBoxStyle.Information)
            sbMostrarMensaje(eTipoMensaje.Info, True, status, modal, backgroudcolor)

            If Not modal Then
                Threading.Thread.Sleep(5000)
                sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)
            End If
        Else
            sbOnERROR(Name, status)
        End If

        If vOpc.IsConnected Then

            pnOPC.ForeColor = Color.FromArgb(192, 255, 192) 'conectado                    
            pnOPC.Text = "OPC Server: Conectado."
        Else
            pnOPC.ForeColor = Color.FromArgb(255, 192, 192) 'inicialmente desconectado
            pnOPC.Text = "OPC Server: Desconectado."
        End If

    End Sub

#End Region

End Class

