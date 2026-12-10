Imports System
Imports System.Collections.Generic
Imports Opc.Ua
Imports Opc.Ua.Client


Module OPCUAClient
    Dim vNombreModulo As String = "UAClientHelperAPI"



#Region "Discovery"
    '/// <summary>Finds Servers based on a discovery url</summary>
    '/// <param name="discoveryUrl">The discovery url</param>
    '/// <returns>ApplicationDescriptionCollection containing found servers</returns>
    '/// <exception cref="Exception">Throws And forwards any exception with short error description.</exception>

    Public Function fnFindServers(pDiscoveryUrl As String) As ApplicationDescriptionCollection

        fnFindServers = Nothing

        Try

            Dim Uri As New Uri(pDiscoveryUrl) 'Create a URI using the discovery URL
            Dim client As DiscoveryClient = DiscoveryClient.Create(Uri) 'Ceate a DiscoveryClient

            'Find servers
            'ApplicationDescriptionCollection servers = client.FindServers(null);
            Dim Servers As ApplicationDescriptionCollection = client.FindServers(Nothing)

            client.Close()
            client.Dispose()

            fnFindServers = Servers

        Catch ex As Exception
            sbOnERROR(vNombreModulo, ex.Message, ex.ToString)
        End Try

    End Function


    Public Function fnGetEndPoints(pServerURL As String) As EndpointDescriptionCollection
        '/// <summary>Finds Endpoints based on a server's url</summary>
        '/// <param name="discoveryUrl">The server's url</param>
        '/// <returns>EndpointDescriptionCollection containing found Endpoints</returns>
        '/// <exception cref="Exception">Throws And forwards any exception with short error description.</exception>

        fnGetEndPoints = Nothing

        Try

            Dim Uri As New Uri(pServerURL) 'Create a URI using the server's URL
            Dim client As DiscoveryClient = DiscoveryClient.Create(Uri) 'Ceate a DiscoveryClient

            'Search for available endpoints
            Dim EndPoints As EndpointDescriptionCollection = client.GetEndpoints(Nothing)

            client.Close()
            client.Dispose()

            fnGetEndPoints = EndPoints

        Catch ex As Exception
            sbOnERROR(vNombreModulo, ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnComponerNombreEndPoint(pAppName As String, pSecurityMode As String, pSecurityPolicy As String, pEndPointURL As String) As String
        fnComponerNombreEndPoint = "[" & pAppName & "] " & " [" & pSecurityMode + "] " & " [" & pSecurityPolicy & "] " + " [" & pEndPointURL & "]"
    End Function

#End Region




End Module
