Imports Opc.Ua
Imports Opc.Ua.Client
Imports Siemens.UAClientHelper

Imports System
Imports System.Collections.Generic


Public Class clsOpc
#Region "Declaraciones"

#Region "Estructuras"
    Public Structure strVariables
        Public Property Tag As String
        Public Property Value As String

        Sub New(pTag As String, pValue As String)
            Me.Tag = pTag
            Me.Value = pValue
        End Sub
    End Structure
#End Region

    Private ip_ As String
    Private port_ As String
    Private url_ As String
    Private urlHead_ As String
    Private lstendpoits_ As New List(Of String)
    Private lstvariables_ As New List(Of String)
    Private lstvariablesId_ As New List(Of String)
    Private ReadInterval_ As Integer
    Private KeepAlive_ As System.Threading.Timer
    Private prevValue_ As Integer
    Private counterVal_ As String
    Private IsConnected_ As Boolean
    Private retries_ As Integer
    Private connecting_ As Boolean
    Private endPoint_ As String


    '-- Declaracion de Variables Opc--
    Private mySession As Session
    Private mySubscription As Subscription
    Private myClientHelperAPI As New UAClientHelperAPI
    Private vEndPoints As New EndpointDescriptionCollection
    '-------------------------------------------

    Public Sub New()
        ip_ = "192.168.0.1" ' Ip por defecto
        port_ = "4870"      ' Puerto por defecto
        urlHead_ = "opc.tcp://"
        url_ = urlHead_
        ReadInterval_ = 1 ' Segundos de intervalo entre lecturas de datos
        prevValue_ = 999 ' Valor anterior de Sico_COm. Para inicializarlo se pone a 999
        CounterVal_ = "" ' Variable que se usa de contador para saber si hay cmunicacion con PLC
        IsConnected_ = False
        retries_ = 0
        connecting_ = False
        endPoint_ = ""

        lstendpoits_.Clear() ' Lista de Endpoints
        lstvariables_.Clear()   ' Lista de Variables del endpoint Nombres. Este es el que se muestra al usuario
        lstvariablesId_.Clear()   ' Lista de Variables del endpoint Ids (Namespace+Nombres). Este es el que se pasa a las funciones

        KeepAlive_ = Nothing

    End Sub

#End Region

#Region "Propiedades"

    ''' <summary>
    ''' Ip del Servidor Opc al que se tiene que conectar
    ''' </summary>
    ''' <returns></returns>
    Public Property Ip As String
        Get
            Ip = ip_
        End Get
        Set(value As String)
            ip_ = value
            url_ = urlHead_ & Ip & ":" & port_
        End Set
    End Property

    ''' <summary>
    ''' Puerto de conexion con Servidor Opc
    ''' </summary>
    ''' <returns></returns>
    Public Property Port As String
        Get
            Port = port_
        End Get
        Set(value As String)
            port_ = value
            url_ = urlHead_ & Ip & ":" & port_
        End Set
    End Property

    ''' <summary>
    ''' Url Completa de conexion
    ''' </summary>
    ''' <returns></returns>
    Public Property Url As String
        Get
            Url = url_
        End Get
        Set(value As String)
            url_ = value

        End Set
    End Property

    ''' <summary>
    ''' EndPoint Sleccionado
    ''' </summary>
    ''' <returns></returns>
    Public Property EndPoint As String
        Get
            EndPoint = endPoint_
        End Get
        Set(value As String)
            endPoint_ = value
        End Set
    End Property

    ''' <summary>
    ''' Lista de Endpoints disponibles en el servidor Opc
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property EndPoints As List(Of String)
        Get
            EndPoints = lstendpoits_
        End Get
    End Property

    ''' <summary>
    ''' Lista de los nombre de variables disponibles en Endpoint
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property Variables As List(Of String)
        Get
            Variables = lstvariables_
        End Get

    End Property

    Public Property ReadInterval As Integer
        Get
            ReadInterval = ReadInterval_
        End Get
        Set(value As Integer)
            ReadInterval_ = value

        End Set
    End Property

    ''' <summary>
    ''' Indica si está conectado con el servidor Opc
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property IsConnected As Boolean
        Get
            IsConnected = IsConnected_
        End Get
    End Property

#End Region

#Region "Eventos"
    Public Event ResetUI()
    Public Event Status(ByVal status As String, ByVal showmsgDialog As Boolean, ByVal modal As Boolean, ByVal backgroundcolor As Color)
    Public Event KeepAlive()


#End Region

#Region "Metodos Publicos"
    ''' <summary>
    ''' Realiza conexion con Servidor Opc
    ''' pEndPoint: Si se le pasa algun valor se intentará recuperar las variables de ese Endpoint.
    ''' </summary>
    ''' <param name="pEndpoint"></param>
    Public Function ConnectToServer(ByVal Optional pEndpoint As String = "") As Boolean

        Dim bConnectionOk As Boolean = False

        IsConnected_ = False

        If Connecting_ Then Exit Function

        Connecting_ = True

        Try

            Dim vServers As ApplicationDescriptionCollection = FindServers(url_)

            For Each ad As ApplicationDescription In vServers
                For Each url As String In ad.DiscoveryUrls
                    Try
                        Dim endPoints As EndpointDescriptionCollection = fnGetEndPoints(url)
                        For Each ep As EndpointDescription In endPoints
                            Dim securityPolicy As String = ep.SecurityPolicyUri.Remove(0, 42)
                            Dim key As String = GetEndPointName(ad.ApplicationName.Text, ep.SecurityMode.ToString, securityPolicy, ep.EndpointUrl)
                            If lstendpoits_.Contains(key) = False Then
                                lstendpoits_.Add(key)
                                vEndPoints.Add(ep)
                            End If
                        Next
                        bConnectionOk = True

                    Catch ex As Exception
                        'sbOnERROR(Name, ex.Message, "[Leyendo servidores] - " & ex.ToString)
                        RaiseEvent Status("Error Leyendo Servidores", False, True, Color.Red)

                    End Try
                Next
            Next

        Catch ex As Exception
            If Not IsConnected_ Then Connecting_ = False : Exit Function
            'sbOnERROR(Name, ex.Message, ex.ToString)
            RaiseEvent Status("Error al connectar con Servidor. " & ex.Message, False, True, Color.Red)

        End Try

        If bConnectionOk And pEndpoint.Trim <> "" Then
            ' Si se conecto con el servidor y se le paso un endpoint.
            ' Se intenta conectar con el Endpoint y recuperar las Variables
            ''ConnectToEndpoint(vEndPoints(pEndpoint))
            ConnectToEndpoint(pEndpoint)

        End If

        Connecting_ = False
        Return bConnectionOk
    End Function

    ''' <summary>
    ''' Realiza conexion con Servidor Opc
    ''' pEndPoint: Si se le pasa algun valor se intentará recuperar las variables de ese Endpoint.
    ''' </summary>
    ''' <param name="pEndpoint"></param>
    Public Function ConnectToEndpoint(ByVal Optional pEndpoint As String = "") As Boolean

        Dim bConnectionOk As Boolean = False

        Try
            bConnectionOk = ConnectToEndpoint(vEndPoints(lstendpoits_.IndexOf(pEndpoint)))
        Catch ex As Exception
            'sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        If bConnectionOk Then IsConnected_ = True

        Return bConnectionOk
    End Function

    ''' <summary>
    ''' Realiza la desconexion con el servidor Opc
    ''' </summary>
    ''' <returns></returns>
    Public Function DisonnectToEndpoint() As Boolean

        Dim bDisonnectionOk As Boolean = False


        Try
            ' Primero paro el timer.
            If Not IsNothing(KeepAlive_) Then
                KeepAlive_.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite)
                KeepAlive_ = Nothing
            End If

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

                    RaiseEvent ResetUI()
                    RaiseEvent Status("Desconectado del Servidor OPC", True, False, Color.Green)
                    'MsgBox("Desconectado.", MsgBoxStyle.Information)

                    bDisonnectionOk = True
                    IsConnected_ = False

                End If
            End If
            '=====================================================================================

        Catch ex As Exception
            RaiseEvent Status("Error." & vbCrLf & vbCrLf & ex.Message, False, True, Color.Red)
        End Try

        ' Si no desconmecto activo el timer
        If Not bDisonnectionOk Then
            If IsNothing(KeepAlive_) Then
                KeepAlive_ = New System.Threading.Timer(AddressOf TickKeepAlive, Nothing, 0, ReadInterval_ * 1000)
            Else
                KeepAlive_.Change(0, ReadInterval_ * 1000)
            End If
        End If

        Return bDisonnectionOk
    End Function

    ''' <summary>
    ''' Lee el valor de una variable del servidor opc
    ''' </summary>
    ''' <param name="pValue"></param>
    ''' <returns></returns>
    Public Function Read_Value(ByVal pValue As String) As String

        Return ReadAllValues(pValue)

    End Function

    ''' <summary>
    ''' Graba el valor en la variable del servidor opc
    ''' </summary>
    ''' <param name="pTag"></param>
    ''' <param name="pValue"></param>
    ''' <returns></returns>
    Public Function Write_Value(ByVal pTag As String, ByVal pValue As String) As Boolean

        Dim bCorrect As Boolean = False

        Dim nodeIdString_Write As New List(Of String)
        Dim values_Write As New List(Of String)

        Try
            values_Write.Add(pValue)

            ' Esto es porque el tag que viene es el nombre que se muestra y al write hay que pasarle el nodeId que es el namespace y display name
            'nodeIdString_Write.Add(pTag)
            nodeIdString_Write.Add(lstvariablesId_(lstvariables_.IndexOf(pTag)))

            myClientHelperAPI.WriteValues(values_Write, nodeIdString_Write)
            bCorrect = True
        Catch ex As Exception
            'sbOnERROR(Name, ex.Message, "[Escribir valor] - " & ex.ToString, False)
            'MsgBox(ex.Message, vbCritical)
            ' Esto es que se perdio la conexion

            If ex.Message.ToUpper.Contains("BAD") Then
                If IsConnected_ Then
                    IsConnected_ = False
                    RaiseEvent Status("Se perdio conexion con el Servidor OPC", True, True, Color.Red)
                End If

            Else
                RaiseEvent Status("[Escribir valor] - " & ex.ToString, False, True, Color.Red)
                RaiseEvent Status(ex.Message, True, True, Color.Red)
            End If


        End Try

        Return bCorrect

    End Function

    ''' <summary>
    ''' Devuelve el texto asociado al paso indicado
    ''' </summary>
    ''' <param name="pStep"></param>
    ''' <returns></returns>
    Public Function StepToString(ByVal pStep As Integer) As String
        Dim sValue As String = ""
        Select Case pStep
            Case 0 : sValue = "REVISE CONDICIONES INICIALES DE OPERACION. MESA NO DISPUESTA"
            Case 1 : sValue = "FIN DE CICLO PULSE <PASO +1> BAJAR TOPES. BAJAR PISTOLA"
            Case 2 : sValue = "BAJANDO TOPES Y PISTOLAS"
            Case 3 : sValue = "PULSE <PASO +1> AVANCE CARRO E INCLINACION DE MESA"
            Case 4 : sValue = "AVANCE CARRO E INCLINACION DE MESA"
            Case 5 : sValue = "MESA DISPUESTA PARA DOSIFICACION <INICIO> O <ABORTAR>"
            Case 6 : sValue = "DOSIFICANDO"
            Case 7 : sValue = "FIN DOSIFICACION PULSE <PASO +1> CARRO ATRAS"
            Case 8 : sValue = "CARRO ATRAS"
            Case 9 : sValue = "PISTOLAS ARRIBA"
            Case 10 : sValue = "RADIADOR CON ACEITE. COLOQUE TAPONES PULSE <PASO +1> FIN DE CIERRE"
            Case 11 : sValue = "SI CONFIRMA CIERRE. MESA EN HORIZONTAL"
            Case 12 : sValue = "VOLTEADO MESA PARA DESCARGA"
            Case 13 : sValue = "SUBIENDO TOPES"
            Case 14 : sValue = "PULSE <PASO +1> SUBIR TIJERA"
            Case 15 : sValue = "SUBIENDO TIJERA"
            Case 16 : sValue = "EVACUACION DE CARGA A CADENA 1"
            Case 17 : sValue = "EVACUACION DE CARGA A CADENA 2"
            Case 18 : sValue = "BAJANDO TIJERA"
        End Select

        Return sValue
    End Function

    Public Sub TickKeepAlive(ByVal state As Object)
        Dim iValue As Integer = 0

        Try
            ' Si se perdio la conexion se intenta volver a conectar
            If Not IsConnected_ Then
                ConnectToServer(endPoint_)
                prevValue_ = "999"
                retries_ = 0
                Exit Sub
            End If


            If prevValue_ <> 999 Then ' Si no es 999 valor inicial. Se mira si el valor es el mismo que 
                iValue = Val(Read_Value(counterVal_))

                If iValue = prevValue_ Then
                    retries_ += 1
                Else
                    retries_ = 0
                End If

                If retries_ = 3 Then
                    ' Si es el mismo valor hay un error

                    If IsConnected_ Then
                        IsConnected_ = False ' Indico que no hay conexion
                        RaiseEvent Status("Error de Comunicacion con Maquina de Llenado", True, True, Color.Red)
                    End If

                    retries_ = 0
                    End If
                End If

            Try
                Write_Value(CounterVal_, "0")
                prevValue_ = Val(Read_Value(counterVal_))
            Catch ex As Exception

            End Try

            RaiseEvent KeepAlive()

        Catch ex As Exception
            'Console.Write(ex.ToString)
            RaiseEvent Status(ex.Message, False, True, Color.Red)
        End Try

    End Sub


#End Region


#Region "Metodos Privados"

#Region "Discovery"
    '/// <summary>Finds Servers based on a discovery url</summary>
    '/// <param name="discoveryUrl">The discovery url</param>
    '/// <returns>ApplicationDescriptionCollection containing found servers</returns>
    '/// <exception cref="Exception">Throws And forwards any exception with short error description.</exception>

    Private Function FindServers(pDiscoveryUrl As String) As ApplicationDescriptionCollection

        FindServers = Nothing

        Try

            Dim Uri As New Uri(pDiscoveryUrl) 'Create a URI using the discovery URL
            Dim client As DiscoveryClient = DiscoveryClient.Create(Uri) 'Ceate a DiscoveryClient

            'Find servers
            'ApplicationDescriptionCollection servers = client.FindServers(null);
            Dim Servers As ApplicationDescriptionCollection = client.FindServers(Nothing)

            client.Close()
            client.Dispose()

            FindServers = Servers

        Catch ex As Exception
            ''sbOnERROR(vNombreModulo, ex.Message, ex.ToString)
            If Not IsConnected_ Then Exit Function

            RaiseEvent Status(ex.Message, False, True, Color.Red)
        End Try

    End Function


    Private Function GetEndPoints(pServerURL As String) As EndpointDescriptionCollection
        '/// <summary>Finds Endpoints based on a server's url</summary>
        '/// <param name="discoveryUrl">The server's url</param>
        '/// <returns>EndpointDescriptionCollection containing found Endpoints</returns>
        '/// <exception cref="Exception">Throws And forwards any exception with short error description.</exception>

        GetEndPoints = Nothing

        Try

            Dim Uri As New Uri(pServerURL) 'Create a URI using the server's URL
            Dim client As DiscoveryClient = DiscoveryClient.Create(Uri) 'Ceate a DiscoveryClient

            'Search for available endpoints
            Dim EndPoints As EndpointDescriptionCollection = client.GetEndpoints(Nothing)

            client.Close()
            client.Dispose()

            GetEndPoints = EndPoints

        Catch ex As Exception
            ''sbOnERROR(vNombreModulo, ex.Message, ex.ToString)
            RaiseEvent Status(ex.Message, False, True, Color.Red)
        End Try

    End Function

    Private Function GetEndPointName(pAppName As String, pSecurityMode As String, pSecurityPolicy As String, pEndPointURL As String) As String
        GetEndPointName = "[" & pAppName & "] " & " [" & pSecurityMode + "] " & " [" & pSecurityPolicy & "] " + " [" & pEndPointURL & "]"
    End Function


    Private Function ConnectToEndpoint(ep As EndpointDescription) As Boolean

        Dim bConnectionOk As Boolean = False

        Try
            Try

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
                        'aBtn(2).Text = "Desconectar"
                        'pnEndPoint.ForeColor = Color.Green

                        'MsgBox("Conectado.", MsgBoxStyle.Information)
                        RaiseEvent Status("Conectado al Servidor OPC", True, False, Color.Green)

                        GetVariablesList()
                        bConnectionOk = True

                        If IsNothing(KeepAlive_) Then
                            KeepAlive_ = New System.Threading.Timer(AddressOf TickKeepAlive, Nothing, 0, ReadInterval_ * 1000)
                        Else
                            KeepAlive_.Change(0, ReadInterval_ * 1000)
                        End If
                    Else
                        'MsgBox("Seleccionar EndPoint antes de conectar.", MsgBoxStyle.Exclamation)
                        RaiseEvent Status("Seleccionar EndPoint antes de conectar.", True, True, Color.Green)
                        Exit Function
                    End If

                Catch ex As Exception
                    RaiseEvent ResetUI()
                    RaiseEvent Status("[conectando EndPoint] - " & ex.ToString, False, True, Color.Red)
                    RaiseEvent Status("Error al conectar con EndPoint." & vbCrLf & vbCrLf & ex.Message, True, True, Color.Red)
                    'sbOnERROR(Name, ex.Message, "[conectando EndPoint] - " & ex.ToString, False)
                    'MsgBox("Error al conectar con EndPoint." & vbCrLf & vbCrLf & ex.Message, MsgBoxStyle.Critical)
                End Try
                '=====================================================================================

            Catch ex As Exception
                'sbOnERROR(Name, ex.Message, ex.ToString)
                RaiseEvent Status("Error." & vbCrLf & vbCrLf & ex.Message, False, True, Color.Red)
            End Try

        Catch ex As Exception
            RaiseEvent Status("Error." & vbCrLf & vbCrLf & ex.Message, False, True, Color.Red)
        End Try

        Return bConnectionOk

    End Function


    Private Sub GetVariablesList()
        Try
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

            lstvariables_.Clear()
            lstvariablesId_.Clear()

            For Each x In ReferenceDescriptionCollection2
                ''If Not x.NodeId.ToString.Contains("@") Then lstvariables_.Add(New strVariables(x.NodeId.ToString, "")) ' Si lle @ no es variable util.
                If Not x.NodeId.ToString.Contains("@") Then
                    lstvariables_.Add(x.DisplayName.ToString) ' Si lle @ no es variable util.
                    lstvariablesId_.Add(x.NodeId.ToString) ' Si lle @ no es variable util.
                End If
                If x.NodeId.ToString.Contains("SICO_COM") Then
                    CounterVal_ = (x.DisplayName.ToString) ' Aquí se mira si la variable es SICO_COM que es la que se usa para saber si hay conexion con PLC
                End If
            Next

        Catch ex As Exception
            'sbOnERROR(Name, ex.Message, ex.ToString)
            RaiseEvent Status(ex.Message, False, True, Color.Red)
        End Try
    End Sub
#End Region

    Private Function ReadAllValues(ByVal Optional pValue As String = "") As String

        Dim sValueToReturn As String = ""
        Dim values_Read As New List(Of String)

        Try
            values_Read = myClientHelperAPI.ReadValues(lstvariablesId_)

            ' Con esto se encuentra el elemento sin tener que hacer bucle.
            If pValue.Trim <> "" Then
                sValueToReturn = values_Read.ElementAt(lstvariables_.IndexOf(pValue))
            End If

            'If pValue.Trim <> "" Then
            '    For i = 0 To values_Read.Count - 1
            '        If lstvariables_(i) = pValue Then
            '            sValueToReturn = values_Read.ElementAt(i)
            '            Exit For
            '        End If
            '    Next

            'End If

        Catch ex As Exception
            'If ex.Message.ToUpper = "BADCONNECTIONCLOSED" Then
            If ex.Message.ToUpper.Contains("BAD") Then
                If IsConnected_ Then
                    IsConnected_ = False
                    RaiseEvent Status("Se perdio conexion con el Servidor OPC", True, True, Color.Red)
                End If

            Else
                RaiseEvent Status(ex.Message, False, True, Color.Red)
            End If
        End Try

        Return sValueToReturn

    End Function

#End Region

End Class
