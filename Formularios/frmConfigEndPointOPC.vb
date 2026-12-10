Imports Opc.Ua
Imports Opc.Ua.Client
Imports Siemens.UAClientHelper

Public Class frmConfigEndPointOPC


#Region "Definiciones"



    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    

    Dim mySession As Session
    Dim mySubscription As Subscription
    Dim myClientHelperAPI As New UAClientHelperAPI
    Dim vEndPoints As New EndpointDescriptionCollection

    Dim IdxActivo As Integer = 0

    ' Para OPC
    Dim WithEvents vOpc As New clsOpc
    Private Delegate Sub KeepAliveInvoker() ' Necesario par que no de erro de Subprocesos
    Private Delegate Sub ResetUIInvoker() ' Necesario par que no de erro de Subprocesos
    Private Delegate Sub StatusInvoker() ' Necesario par que no de erro de Subprocesos
    '-----------------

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


    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'url server
                    Cursor = Cursors.WaitCursor
                    sbCargarEndPoints()
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Private Sub frmConfigEndPointOPC_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        IdxActivo = aAlf.Index(sender)
    End Sub

#End Region


#Region "Botonera"


#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'cancelar
                    Close()



                Case 1 'grabar
                    If pnEndPoint.Text = "" Then
                        MsgBox("No se ha seleccionado 'EndPoint'.", MsgBoxStyle.Exclamation)
                        lstEndPoint.Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Grabar EndPoint seleccionado?" & vbCrLf & vbCrLf & pnEndPoint.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    fnConfigEndPointOPCServer(True, eConfigEndPointOPCServer.URL, aAlf(0).Text)
                    fnConfigEndPointOPCServer(True, eConfigEndPointOPCServer.EndPoint, pnEndPoint.Text)
                    fnConfigEndPointOPCServer(True, eConfigEndPointOPCServer.Interval, aAlf(4).Text) ' Este es el intervalo de refresco de lectua.

                    Close()



                Case 2 'conectar
                    If lstEndPoint.SelectedIndex < 0 Then
                        MsgBox("No se ha seleccionado 'EndPoint'.", MsgBoxStyle.Exclamation)
                        lstEndPoint.Focus()
                        Exit Sub
                    End If

                    If aBtn(2).Text = "Conectar" Then
                        vOpc.ReadInterval = Val(aAlf(4).Text) ' Tiempo de lectura
                        'If vOpc.ConnectToEndpoint(lstEndPoint.SelectedIndex) Then
                        vOpc.EndPoint = lstEndPoint.SelectedItem
                        'If vOpc.ConnectToEndpoint(lstEndPoint.SelectedItem) Then
                        If vOpc.ConnectToEndpoint(vOpc.EndPoint) Then

                            For Each item_ In vOpc.Variables
                                lstVariables.Items.Add(item_)
                            Next
                            aBtn(2).Text = "Desconectar"
                        End If
                    Else
                        If vOpc.DisonnectToEndpoint() Then vOpc_ResetUI()

                    End If

                    Exit Sub

                    Try
                        sbConectarEndPoint(vEndPoints(lstEndPoint.SelectedIndex))
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer valor] - " & ex.ToString, False)
                        MsgBox(ex.Message, MsgBoxStyle.Critical)
                    End Try



                Case 3 'leer variable
                    pnValor.Text = vOpc.Read_Value(aAlf(1).Text)
                    Exit Sub

                    Dim nodeIdString_Read As New List(Of String)
                    Dim values_Read As New List(Of String)

                    nodeIdString_Read.Add(aAlf(1).Text)



                    Try
                        values_Read = myClientHelperAPI.ReadValues(nodeIdString_Read)
                        pnValor.Text = values_Read.ElementAt(0)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer valor] - " & ex.ToString, False)
                        MsgBox(ex.Message, vbCritical)
                    End Try



                Case 4 'escribir valor

                    vOpc.Write_Value(aAlf(2).Text, aAlf(3).Text)
                    Exit Sub

                    Dim nodeIdString_Write As New List(Of String)
                    Dim values_Write As New List(Of String)

                    values_Write.Add(aAlf(3).Text)
                    nodeIdString_Write.Add(aAlf(2).Text)

                    Try
                        myClientHelperAPI.WriteValues(values_Write, nodeIdString_Write)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Escribir valor] - " & ex.ToString, False)
                        MsgBox(ex.Message, vbCritical)
                    End Try
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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

            sbResetUI()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "lstEndPoints"

    Private Sub lstEndPoint_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstEndPoint.SelectedIndexChanged
        pnEndPoint.Text = lstEndPoint.SelectedItem
    End Sub

#End Region

#Region "lstVariables"
    Private Sub lstVariables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstVariables.SelectedIndexChanged
        If IdxActivo < 1 Or IdxActivo > 2 Then Exit Sub
        aAlf(IdxActivo).Text = lstVariables.Text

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

    Private Sub sbCargarEndPoints()

        lstEndPoint.Items.Clear()
        vEndPoints.Clear()

        vOpc.Url = aAlf(0).Text
        If vOpc.ConnectToServer() Then

            For Each item_ In vOpc.EndPoints
                lstEndPoint.Items.Add(item_)
            Next
        End If

        Exit Sub

        Try

            Dim vServers As ApplicationDescriptionCollection = fnFindServers(aAlf(0).Text)

            For Each ad As ApplicationDescription In vServers
                For Each url As String In ad.DiscoveryUrls
                    Try
                        Dim endPoints As EndpointDescriptionCollection = fnGetEndPoints(url)
                        For Each ep As EndpointDescription In endPoints
                            Dim securityPolicy As String = ep.SecurityPolicyUri.Remove(0, 42)
                            'Dim key As String = "[" & ad.ApplicationName.Text & "] " & " [" & ep.SecurityMode.ToString + "] " & " [" & securityPolicy & "] " + " [" & ep.EndpointUrl & "]"
                            Dim key As String = fnComponerNombreEndPoint(ad.ApplicationName.Text, ep.SecurityMode.ToString, securityPolicy, ep.EndpointUrl)
                            If lstEndPoint.Items.Contains(key) = False Then
                                lstEndPoint.Items.Add(key)
                                vEndPoints.Add(ep)
                            End If
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leyendo servidores] - " & ex.ToString)
                    End Try
                Next
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbConectarEndPoint(ep As EndpointDescription)

        Try

            '=====================================================================================
            'DESCONECTAR
            '=====================================================================================
            If IsNothing(mySession) = False Then
                If mySession.Disposed = False Then
                    '//Check if sessions exists; If yes > delete subscriptions And disconnect
                    Try
                        mySubscription.Delete(True)
                    Catch ex As Exception

                    End Try

                    myClientHelperAPI.Disconnect()
                    mySession = myClientHelperAPI.Session

                    sbResetUI()

                    MsgBox("Desconectado.", MsgBoxStyle.Information)



                    Exit Sub
                End If
            End If
            '=====================================================================================



            '=====================================================================================
            'CONECTAR
            '=====================================================================================

            '//Register mandatory events (cert and keep alive)
            'myClientHelperAPI.KeepAliveNotification += New KeepAliveEventHandler(Notification_KeepAlive);
            'myClientHelperAPI.CertificateValidationNotification += New CertificateValidationEventHandler(Notification_ServerCertificate);

            '//Check for a selected endpoint
            Try
                If IsNothing(ep) = False Then
                    '//Call connect
                    myClientHelperAPI.Connect(ep, False, "User name", "Password").Wait()

                    '//Extract the session object for further direct session interactions
                    mySession = myClientHelperAPI.Session

                    '//UI settings
                    aBtn(2).Text = "Desconectar"
                    pnEndPoint.ForeColor = Color.Green

                    MsgBox("Conectado.", MsgBoxStyle.Information)

                    sbObtenerVariables()
                Else
                    MsgBox("Seleccionar EndPoint antes de conectar.", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If

            Catch ex As Exception
                sbResetUI()

                sbOnERROR(Name, ex.Message, "[conectando EndPoint] - " & ex.ToString, False)
                MsgBox("Error al conectar con EndPoint." & vbCrLf & vbCrLf & ex.Message, MsgBoxStyle.Critical)
            End Try
            '=====================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



    End Sub

    Private Sub sbResetUI()

        Try

            aBtn(2).Text = "Conectar"
            pnEndPoint.ForeColor = Color.Red
            pnValor.Text = ""
            aAlf(3).Text = ""
            aAlf(4).Text = "1"
            lstVariables.Items.Clear()


        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region




    'EVENTOS OPC ===================================================
#Region "OpcEventHandlers"

    Private Sub sbNotification_KeepAlive(sender As Session, e As KeepAliveEventArgs)


    End Sub

#End Region

    Private Sub sbObtenerVariables()

        try
        ' Con esto se sacan los elementos Raiz del Endpoint
        Dim myReferenceDescriptionCollection As ReferenceDescriptionCollection
        myReferenceDescriptionCollection = Nothing
        myReferenceDescriptionCollection = myClientHelperAPI.BrowseRoot()

        ' Con esto se obtiene los Elementos del elemento {Objetos} que es por donde estan las variables
        Dim ReferenceDescriptionCollection As ReferenceDescriptionCollection
        Dim refDesc As ReferenceDescription = CType(myReferenceDescriptionCollection(0), ReferenceDescription)
        ReferenceDescriptionCollection = myClientHelperAPI.BrowseNode(refDesc)

        ' Con esto se Obtinene los Elementos del elemento WinCC RT Advanced
        Dim ReferenceDescriptionCollection1 As ReferenceDescriptionCollection
        Dim refDesc1 As ReferenceDescription = CType(ReferenceDescriptionCollection(1), ReferenceDescription)
        ReferenceDescriptionCollection1 = myClientHelperAPI.BrowseNode(refDesc1)

        ' Con esto se obtiene los Elementos del elemento Tags que es  donde estan las variables
        Dim ReferenceDescriptionCollection2 As ReferenceDescriptionCollection
        Dim refDesc2 As ReferenceDescription = CType(ReferenceDescriptionCollection1(1), ReferenceDescription)
        ReferenceDescriptionCollection2 = myClientHelperAPI.BrowseNode(refDesc2) ' Aquí se tiene una coleccion de las variables.

        lstVariables.Items.Clear()

        For Each x In ReferenceDescriptionCollection2
            lstVariables.Items.Add(x.NodeId.ToString)
        Next

        Catch ex As Exception
        sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
    End Sub

    Private Sub vOpc_ResetUI() Handles vOpc.ResetUI
        ' Esto es necesario para que no de error de Subprocesos.
        ' Hay que ponerlo is se modifica algun valor de algun control de pantalla
        If Me.InvokeRequired Then
            Me.Invoke(New KeepAliveInvoker(AddressOf vOpc_ResetUI))
            Exit Sub
        End If
        '----------------------------

        sbResetUI()
    End Sub

    Private Sub vOpc_Status(status As String, showmsgDialog As Boolean, modal As Boolean, backgroudcolor As Color) Handles vOpc.Status
        If showmsgDialog Then
            MsgBox(status, MsgBoxStyle.Information)
        Else
            sbOnERROR(Name, status)
        End If
    End Sub

    Private Sub vOpc_KeepAlive() Handles vOpc.KeepAlive
        ' Esto es necesario para que no de error de Subprocesos.
        ' Hay que ponerlo is se modifica algun valor de algun control de pantalla
        If Me.InvokeRequired Then
            Me.Invoke(New KeepAliveInvoker(AddressOf vOpc_KeepAlive))
            Exit Sub
        End If
        '----------------------------



    End Sub



End Class

