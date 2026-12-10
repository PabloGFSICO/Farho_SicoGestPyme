Imports RFIDImpinjLibSico

Public Class frmPruebasRFID


#Region "Definiciones"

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



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cerrar
                    vTraspasa = ""
                    sbCerrar()



                Case 1 'limpiar
                    rfidReader.InventoryStop()

                    lstLecturas.Items.Clear()
                    pnNTags.Text = "0"
                    vUltimaLectura = ""

                    rfidReader.ClearBuffer()

                    'rfidReader.InventoryStart(True)
                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vIndice=" & vIndice & "]")
        End Try

    End Sub

#End Region


#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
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

            CheckForIllegalCrossThreadCalls = False 'Permitir acceso a un control desde un subproceso distinto a aquel en que lo creó.

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



        pnIP.Text = vConfigRFID.IP
        pnPotencia.Text = vConfigRFID.Potencia & "%"
        pnNTags.Text = "0"


        '============================================================
        'iniciar lector RFID
        '============================================================
        Try

            '---- enlazar controles a lectura RFID ---------------
            vOrigenLectura = eOrigenLectura.PruebasRFID

            With vControlesPruebasRFID
                .lstLecturas = lstLecturas
                .pnNTags = pnNTags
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

    Private Async Sub sbCerrar()

        '=================================================================
        'DESCONECTAR LECTOR RFID
        '=================================================================
        If IsNothing(rfidReader) = False Then
            ' Se para la lectura continua de tags
            If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then Await rfidReader.InventoryStop()

            rfidReader.ClearBuffer()

            ' Se cierra conexion de lector RFID
            Await sbDesconectarRFID()
        End If
        '=================================================================                

        Close()

    End Sub

    Private Async Sub sbIniciarLecturaRFID()

        If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then
            rfidReader.EPC_Filter_Use = False
            'rfidReader.EPC_Filter_Text = fnPasar_A_Hexadecimal(strTipoTag.Aluminio)

            '---- nueva version ----------
            rfidReader.ReadPowerFilter = vConfigRFID.RSSID_Maximo  'potencia de filtrado
            If vConfigRFID.RSSID_Maximo <> 0 Then
                rfidReader.ApplyReadPowerFilter = True 'aplica la potencia de filtrado configurada
            End If
            rfidReader.SecondsInBuffer = 0 'tiempo de no lectura (segundos)
            '------------------------------

            Await rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'TRUE=Solo lee una vez el TAG mientras no se vacie el buffer.
        Else
            ' Si no esta conectado se sale de la pantalla.
            sbCerrar()
        End If

    End Sub

#End Region



End Class
