Imports C1.Win.C1FlexGrid

'Imports System.Threading.Tasks

Public Class frmLecturaAluminio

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
                    vTraspasa = ""
                    sbCerrar()



                Case 1 'RECHAZO
                    pnRechazo.Dock = DockStyle.Fill
                    vUltimaLectura = ""

                    rfidReader.InventoryStop()
                    rfidReader.ClearBuffer()

                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica)



                Case 2 'cancelar rechazo
                    pnRechazo.Dock = DockStyle.None
                    pnRechazo.Left = pnRechazo.Width * -1



                Case 3 'lecturas ignoradas                    
                    sbEliminarArchivoRechazo()



                Case 4 'ultimas alimentados                    
                    rfidReader.InventoryStop()

                    AbreForm(frmUltimosLeidos_, True)
                    frmUltimosLeidos_.Dispose()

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


            pnRechazo.Left = pnRechazo.Width * -1
            'aBtn(3).Width = 0 'se oculta con Width por que con Visible se bloquea.



            CheckForIllegalCrossThreadCalls = False 'Permitir acceso a un control desde un subproceso distinto a aquel en que lo creó.



            If fnAbrirTablas() = False Then vSalir = True



            '======================================================================
            'MOSTRAR DATOS SELECCIONADOS
            '======================================================================
            Dim vIdx As Short = SDbl(vTraspasa) 'indice de la OF en el array

            lbNOrden.Text = arrAlimentacion(vIdx).NumeroOF
            lbNOrden.Tag = arrAlimentacion(vIdx).Referencia  'referencia emisor
            lbNOrden.Tag1 = arrAlimentacion(vIdx).AñoOF   'año OF
            'lbNPedido.Text = arrAlimentacion(vIdx).NPedido
            'If lbNPedido.Text = "" Then lbCol1_00.Text = ""
            lbNTag.Text = ""
            lbNTag.Tag = ""
            lbNTag2.Text = ""
            lbNTag2.Tag = ""
            lbCliente.Text = arrAlimentacion(vIdx).Cliente
            lbAluminio.Text = vTraspasa2   'descripcion del aluminio
            lbAluminio.Tag = vTraspasa1 'referencia del aluminio
            lbUniFab.Text = arrAlimentacion(vIdx).Cantidad
            lbUniAli.Text = arrAlimentacion(vIdx).Alimentadas
            lbUniAli.Tag = vTraspasa3 'ref.Carenado
            lbUniResto.Text = SDbl(lbUniFab.Text) - SDbl(lbUniAli.Text)
            '======================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Mostrando datos] - " & ex.ToString)
        End Try



        vTraspasa = ""
        vTraspasa1 = ""
        vTraspasa2 = ""
        vTraspasa3 = ""



        sbEliminarArchivoRechazo()



        '============================================================
        'iniciar lector RFID
        '============================================================
        '---- enlazar controles a lectura RFID ---------------
        vOrigenLectura = eOrigenLectura.Alimentacion

        With vControlesAlimentacion
            .lbNOrden = lbNOrden
            .lbAluminio = lbAluminio
            .lbUniAli = lbUniAli
            .lbUniResto = lbUniResto
            .pnRechazo = pnRechazo
            .lbNTag = lbNTag
            .lbNTag2 = lbNTag2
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
            sbOnERROR(Name, ex.Message, "[Iniciando lector RFID] - " & ex.ToString)
        End Try
        '============================================================



        '=============================================================
        'iniciar timer para avisar si hay rechazos
        '=============================================================
        timerReloj.Interval = 5000
        timerReloj.Enabled = True
        '=============================================================

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles MyBase.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub


#Region "Timer"

    Private Sub timerReloj_Tick(sender As Object, e As EventArgs) Handles timerReloj.Tick

        sbComprobarRechazos()

    End Sub

#End Region

#End Region

    Private Sub lbQuitaLeido_Click(sender As Object, e As EventArgs) Handles lbQuitaLeido.Click

        If lbNTag.Text = "" Then Exit Sub

        sbGrabarAccionUsuario(Name, "Quitando ultimo leido...", vCodOper, "[lbNTag=" & lbNTag.Text & "][lbNTag2=" & lbNTag2.Text & "]")

        '---- GrABAR EN [Identificacion_Aluminio] el NumeroOF y Operario --------                
        Try

            If fnActualizarIdentificacionAluminio(lbNTag.Text, "AñoOF='', NumeroOF='', RefEmisor='', RefCarenado='', OperarioAli=''") = False Then
                sbGrabarAccionUsuario(Name, "Quitando ultimo leido...[IdentificacionAluminio actualizado]", vCodOper, "[lbNTag=" & lbNTag.Text & "][lbNTag2=" & lbNTag2.Text & "]")
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar [IdentificacionAluminio] - " & ex.ToString)
            Exit Sub
        End Try
        '--------------------------------------------------------------



        '---- ACTUALIZAR LAS UNIDADES ALIMENTADAS EN [CABECERA_OF] --------                
        Try

            If fnActualizarCabeceraOF(lbNOrden.Text, lbNOrden.Tag1, "Alimentadas=Alimentadas-1") = False Then
                sbGrabarAccionUsuario(Name, "Quitando ultimo leido...[Unidades alimentadas actualizadas]", vCodOper, "[lbNTag=" & lbNTag.Text & "][lbNTag2=" & lbNTag2.Text & "]")
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar Unidades alimentadas en [CABECERA_OF] - " & ex.ToString)
        End Try
        '------------------------------------------------------------------

        vUltimaLectura = ""
        lbUniAli.Text = SDbl(vControlesAlimentacion.lbUniAli.Text) - 1
        lbUniResto.Text = SDbl(vControlesAlimentacion.lbUniResto.Text) + 1

        '---- D1-155 ------------------------------------------------------
        ''rfidReader.ClearBuffer() 'D1-154
        'rfidReader.ClearBuffer(lbNTag.Tag) 'D1-154
        'lbNTag.Text = ""
        'lbNTag.Tag = ""

        If lbNTag2.Text <> "" Then 'quitar ultima lectura
            rfidReader.ClearBuffer(lbNTag2.Tag)
            lbNTag2.Text = ""
            lbNTag2.Tag = ""
            sbGrabarAccionUsuario(Name, "Quitando ultimo leido...[Quitada ultima lectura]", vCodOper, "[lbNTag=" & lbNTag.Text & "][lbNTag2=" & lbNTag2.Text & "]")
        Else 'quitar penultima lectura
            rfidReader.ClearBuffer(lbNTag.Tag)
            lbNTag.Text = ""
            lbNTag.Tag = ""
            sbGrabarAccionUsuario(Name, "Quitando ultimo leido...[Quitada penultima lectura]", vCodOper, "[lbNTag=" & lbNTag.Text & "][lbNTag2=" & lbNTag2.Text & "]")
        End If

        lbNTag.Text = lbNTag2.Text
        lbNTag.Tag = lbNTag2.Tag
        lbNTag2.Text = ""
        lbNTag2.Tag = ""

        'aBtn(3).Width = 0 'se oculta con Width por que con Visible se bloquea.
        'rfidReader.ClearBuffer()

    End Sub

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

    Private Sub sbComprobarRechazos()

        '=====================================================================================
        'CARGAR CLIENTES
        '(Cargar primero los Clientes para crear los clientes nuevos antes de recepcionar las ventas)
        '=====================================================================================
        Try

            If IO.File.Exists(vDirectorio & "\Rechazo") = True Then
                'crear el archivo
                aBtn(3).Visible = True
                timerReloj.Enabled = False
            End If

        Catch ex As Exception
            sbGrabarSicoLog(Name, ex.ToString)
        End Try
        '=====================================================================================

    End Sub

#End Region

#Region "Procedimientos"

    Private Sub sbEliminarArchivoRechazo()

        '============================================================
        'ELIMINAR ARCHIVO DE AVISO RECHAZO
        '============================================================
        Try
            IO.File.Delete(vDirectorio & "\rechazo")
        Catch ex As Exception
            sbGrabarSicoLog(Name, ex.ToString, "[Eliminar archivo aviso rechazo: " & vDirectorio & "\rechazo]")
        End Try
        '============================================================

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

    Private Async Sub sbIniciarLecturaRFID()

        If rfidReader.ConectionStatusRFID = RFIDImpinjLibSico.Models.RFID.EEstadoConexionRFID.Conectado Then
            vTagIgnorados.Clear()
            vUltimaLectura = ""

            '---- APLICAR FILTRO PARA LEER SOLO TAGS DE ALUIMINIOS ------------------------
            'rfidReader.EPC_Filter_Use = False
            rfidReader.EPC_Filter_Use = True
            rfidReader.EPC_Filter_Text = fnPasar_A_Hexadecimal(strTipoTag.Aluminio)
            '-------------------------------------------------------------------------------          

            '---- nueva version ----------
            rfidReader.ReadPowerFilter = vConfigRFID.RSSID_Maximo  'potencia de filtrado
            If vConfigRFID.RSSID_Maximo <> 0 Then
                rfidReader.ApplyReadPowerFilter = True 'aplica la potencia de filtrado configurada
            End If
            rfidReader.SecondsInBuffer = 0 'tiempo de no lectura (segundos)
            '-----------------------------

            'Await rfidReader.InventoryStart(True) 'TRUE=Solo lee una vez el TAG mientras no se vacie el buffer.
            Await rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'TRUE=Solo lee una vez el TAG mientras no se vacie el buffer.
        Else
            ' Si no esta conectado se sale de la pantalla.
            sbCerrar()
        End If

    End Sub


#End Region


End Class


