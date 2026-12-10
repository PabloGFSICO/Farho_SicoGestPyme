Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Net.Sockets


Public Class FabricacionAluminio



#Region "Declaraciones"
    '---- TIPOS DE MOVIMIENTOS DE FABRICACION --------
    Enum eTiposMoviminetosFabricacion
        Entrada = 1
        Salida = 2
    End Enum
    '------------------------------------------------

    '---- ESTADOS FABRICACION -------------
    Structure strEstadosFabricacion_Codigos
        Public Const Preparacion = "P" 'Enviado a preparación (Pero no es visible en los puestos de la cadena).
        Public Const Linea = "L" 'En preparación y visible en los puestos de la cadena.
        Public Const EnCurso = "E" 'Alguna cantidad producida
        Public Const Terminado = "T" 'Toda la cantidad producida
    End Structure
    '--------------------------------------

    Dim vINIDatos As New SicoClases.Ficheros.clsINIs
    Dim vINILocal As New SicoClases.Ficheros.clsINIs
    Dim vCadenaConexion As String = ""

    Dim sqlConexion As New SqlClient.SqlConnection
    Dim sqlConexion2 As New SqlClient.SqlConnection
    Dim sqlConexionAux As New SqlClient.SqlConnection
    Dim sqlConexionPMC As New SqlClient.SqlConnection
    Dim sqlConexionStock As New SqlClient.SqlConnection

    Dim vTabla1 As SicoBBDD.BBDD.SQLServerBloqueos
    Dim vTabla2 As SicoBBDD.BBDD.SQLServerBloqueos
    Dim vTablaAux As SicoBBDD.BBDD.SQLServerBloqueos
    Dim vTablaPMC As SicoBBDD.BBDD.SQLServerBloqueos
    Dim vTablaStock As SicoBBDD.BBDD.SQLServerBloqueos

#End Region



#Region "Procedimientos del Servicio"

    Protected Overrides Sub OnStart(ByVal args() As String)
        'Dim vSplit() As String

        ' Agregue el código aquí para iniciar el servicio. Este método debería poner
        ' en movimiento los elementos para que el servicio pueda funcionar.
        'Diagnostics.EventLog.WriteEntry(Log1.Source, "Servicio iniciado.", EventLogEntryType.Information)        
        sbGrabarLog("Servicio iniciado")



        '===================================================================================================
        'LEER .INI
        '===================================================================================================
        vINIDatos.Filename = System.Windows.Forms.Application.StartupPath() & "\SicoGestPyme.ini"
        vCadenaConexion = vINIDatos.ReadString("Datos", "Cadena conexion", "")
        '===================================================================================================



        sbComprobarAluminios()



        '===================================================================================================
        'INICIAR TIMER
        '===================================================================================================        
        Dim Timer As System.Timers.Timer = New System.Timers.Timer()
        Timer.Interval = 60000
        AddHandler Timer.Elapsed, AddressOf Me.OnTimer
        Timer.Start()
        '===================================================================================================

    End Sub

    'Agregue el código aquí para realizar cualquier anulación necesaria para detener el servicio.
    Protected Overrides Sub OnStop()

        sbCerrarConexion()

        vINIDatos = Nothing
        vINILocal = Nothing

        sqlConexion.Dispose()
        sqlConexion2.Dispose()
        sqlConexionAux.Dispose()

        sbGrabarLog("Servicio detenido")

    End Sub

    Public Sub New()

        MyBase.New()

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        '        If System.Diagnostics.EventLog.SourceExists("ServicioConexionesSicolares") = False Then
        'System.Diagnostics.EventLog.CreateEventSource("ServicioConexionesSicolares", "SicoLares")
        'End If

        'Log1.Source = "ServicioConexionesSicoLares"
        'Log1.Log = "SicoLares"

    End Sub

    Private Sub OnTimer(ByVal sender As Object, ByVal e As Timers.ElapsedEventArgs)

        sbComprobarAluminios()

        ' TODO: Insert monitoring activities here.
        'Diagnostics.EventLog.WriteEntry(Log1.Source, "Monitoring the System", EventLogEntryType.Information)

    End Sub

#End Region

    '====================================================================================================================================

#Region "Funciones"

    Public Function fnDesEncriptar(ByVal vCadena As String) As String

        Try
            If vCadena = "" Then
                fnDesEncriptar = vCadena
            Else
                fnDesEncriptar = SicoClases.Encriptacion.clsAES.DecryptStringAES(vCadena, "SICO1986")
            End If
        Catch ex As Exception
            fnDesEncriptar = vCadena
        End Try

    End Function

    'LEER LA CADENA DE CONEXION
    Private Function fnAbrirConexion() As Boolean
        'DEVUELVE TRUE SI INICIO LA CONEXION CORRECTAMENTE

        fnAbrirConexion = False

        Try

            '=============================================================================
            'LEER CADENA DE CONEXION
            '=============================================================================           
            If vCadenaConexion = "" Then Exit Function
            vCadenaConexion = fnDesEncriptar(vCadenaConexion)
            '=============================================================================



            '=============================================================================
            'ABRIR CONEXION
            '=============================================================================
            If sqlConexion.State = ConnectionState.Closed Then
                sqlConexion.ConnectionString = vCadenaConexion
                sqlConexion.Open()
            End If

            If sqlConexion2.State = ConnectionState.Closed Then
                sqlConexion2.ConnectionString = vCadenaConexion
                sqlConexion2.Open()
            End If

            If sqlConexion2.State = ConnectionState.Closed Then
                sqlConexion2.ConnectionString = vCadenaConexion
                sqlConexion2.Open()
            End If

            If sqlConexionAux.State = ConnectionState.Closed Then
                sqlConexionAux.ConnectionString = vCadenaConexion
                sqlConexionAux.Open()
            End If

            If sqlConexionPMC.State = ConnectionState.Closed Then
                sqlConexionPMC.ConnectionString = vCadenaConexion
                sqlConexionPMC.Open()
            End If

            If sqlConexionStock.State = ConnectionState.Closed Then
                sqlConexionStock.ConnectionString = vCadenaConexion
                sqlConexionStock.Open()
            End If
            '=============================================================================



            vTabla1 = New SicoBBDD.BBDD.SQLServerBloqueos
            If vTabla1.EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                vTabla1.CadenaConexion = vCadenaConexion
                vTabla1.sqlConn = sqlConexion
            End If

            vTabla2 = New SicoBBDD.BBDD.SQLServerBloqueos
            If vTabla2.EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                vTabla2.CadenaConexion = vCadenaConexion
                vTabla2.sqlConn = sqlConexion2
            End If

            vTablaPMC = New SicoBBDD.BBDD.SQLServerBloqueos
            If vTablaPMC.EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                vTablaPMC.CadenaConexion = vCadenaConexion
                vTablaPMC.sqlConn = sqlConexionPMC
            End If

            vTablaStock = New SicoBBDD.BBDD.SQLServerBloqueos
            If vTablaStock.EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                vTablaStock.CadenaConexion = vCadenaConexion
                vTablaStock.sqlConn = sqlConexionStock
            End If

            vTablaAux = New SicoBBDD.BBDD.SQLServerBloqueos
            vTablaAux.CadenaConexion = vCadenaConexion
            vTablaAux.sqlConn = sqlConexionAux

            If sqlConexion.State = ConnectionState.Open And sqlConexion2.State = ConnectionState.Open And sqlConexionAux.State = ConnectionState.Open And sqlConexionPMC.State = ConnectionState.Open Then
                fnAbrirConexion = True
            Else
                sbGrabarLog("[Conexion cerrada]")
            End If

        Catch ex As Exception
            sbGrabarLog(ex.Message)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCerrarConexion()

        Try

            If sqlConexion.State <> ConnectionState.Closed Then
                sqlConexion.Close()
            End If

            If sqlConexion2.State <> ConnectionState.Closed Then
                sqlConexion2.Close()
            End If

            If sqlConexionAux.State <> ConnectionState.Closed Then
                sqlConexionAux.Close()
            End If

            If sqlConexionPMC.State <> ConnectionState.Closed Then
                sqlConexionPMC.Close()
            End If

            If sqlConexionStock.State <> ConnectionState.Closed Then
                sqlConexionStock.Close()
            End If

        Catch ex As Exception
            sbGrabarLog("[sbCerrarConexion] - " & ex.Message)
        End Try

    End Sub

    Private Sub sbComprobarAluminios()
        Dim vSQL As String = ""
        Dim vTablaLectura As String = ""
        Dim vCantidad As Short = 0
        Dim vTablaIDAluminio As String = ""
        Dim vTablaEscandalloOF As String = ""
        Dim vTablaMovimientos As String = ""
        Dim vEmpresas As New List(Of String)
        Dim vCodEmpresa As String = ""

        vEmpresas.Clear()

        '===================================================================================
        'ABRIR CONEXIONES
        '===================================================================================
        Try

            If fnAbrirConexion() = False Then Exit Sub

        Catch ex As Exception
            sbGrabarLog(ex.Message)
        End Try
        '===================================================================================



        '===================================================================================
        'CARGAR EMPRESAS
        '===================================================================================        
        Try
            vSQL = "select codigo FROM [EMPRESAS] ORDER BY codigo"
            vTabla1.Lector_Cargar(vSQL)
            Do Until vTabla1.Lector.Read = False
                vEmpresas.Add(vTabla1.Lector("codigo"))
            Loop
        Catch ex As Exception
            sbGrabarLog("[Cargar empresas] - " & ex.Message)
        End Try
        vTabla1.Lector_Cerrar()
        '===================================================================================



        '===================================================================================
        'RECORRER TODAS LAS EMPRESAS
        '===================================================================================
        For e As Short = 0 To vEmpresas.Count - 1
            vCodEmpresa = vEmpresas(e).ToString
            Try
                vTablaIDAluminio = "[" & vCodEmpresa & "IDENTIFICACION_ALUMINIO]"

                '===================================================================================
                'LEER tags CON ALUMINIOS ASIGNADOS
                '===================================================================================
                vSQL = "select count(id) as Cantidad, refAluminio FROM " & vTablaIDAluminio & " WHERE Estado='E' group by refAluminio"
                vTabla1.Lector_Cargar(vSQL)

                If IsNothing(vTabla1.Lector) = True Then Exit Sub

                Do Until vTabla1.Lector.Read = False
                    Dim vCantidadPendiente As Short = vTabla1.Lector("cantidad")  'indica si se completo la fabricacion de todas las unidades de la referencia del aluminio 'D3-242

                    For a As Short = Now.Year - 1 To Now.Year
                        vTablaLectura = "[" & vCodEmpresa & a & "CABECERA_OF]"
                        If vTablaAux.ExisteTabla(vTablaLectura) = True Then
                            '==============================================================================
                            'leer [CABECERA_OF] y actualizar unidades alimentadas
                            '==============================================================================
                            vSQL = "select NumeroOF,FechaOF,cantidad,alimentadas from " & vTablaLectura & " WHERE Referencia='" & vTabla1.Lector("RefAluminio") & "' and Alimentadas<Cantidad and (Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "') ORDER BY id"
                            vTabla2.Lector_Cargar(vSQL)

                            Try
                                If IsNothing(vTabla2.Lector) = False Then
                                    Do Until vTabla2.Lector.Read = False
                                        If vCantidadPendiente > 0 Then 'D3-242
                                            'If vTabla1.Lector("cantidad") <= vTabla2.Lector("cantidad") - vTabla2.Lector("alimentadas") Then 'D3-242
                                            If vCantidadPendiente <= vTabla2.Lector("cantidad") - vTabla2.Lector("alimentadas") Then 'D3-242
                                                'vCantidad = vTabla1.Lector("cantidad") 'D3-242
                                                vCantidad = vCantidadPendiente 'D3-242
                                            Else
                                                vCantidad = vTabla2.Lector("cantidad") - vTabla2.Lector("alimentadas")
                                            End If

                                            '---- actualizar "Alimentadas" en [Cabecera_OF] --------------------
                                            vSQL = "UPDATE " & vTablaLectura & " SET Alimentadas=Alimentadas+" & vCantidad & ", Fabricadas=Fabricadas+" & vCantidad & ", Estado='" & strEstadosFabricacion_Codigos.EnCurso & "' WHERE NumeroOF='" & vTabla2.Lector("NumeroOF") & "'"
                                            If vTablaAux.Ejecuta_SQL_Conexion(vSQL) = True Then
                                                vCantidadPendiente = vCantidadPendiente - vCantidad 'D3-242

                                                '---- grabar [MOVIMIENTOS_FABRICACION] ------
                                                vTablaMovimientos = "[" & vCodEmpresa & a & "MOVIMIENTOS_FABRICACION]"

                                                'Entrada del Aluminio
                                                vSQL = "INSERT INTO " & vTablaMovimientos & " (TipoMov,Fecha,NumeroOF,Referencia,Cantidad,Almacen) VALUES('" & eTiposMoviminetosFabricacion.Entrada & "','" & Now.ToString("yyyyMMdd") & "','" & vTabla2.Lector("NumeroOF") & "','" & vTabla1.Lector("RefAluminio") & "','" & Replace(vCantidad, ",", ".") & "','01')"
                                                If vTablaAux.Ejecuta_SQL_Conexion(vSQL) = True Then
                                                    'Salida de referencias del [Escandallo_OF]
                                                    vTablaEscandalloOF = "[" & vCodEmpresa & a & "ESCANDALLO_OF]"
                                                    vSQL = "INSERT INTO " & vTablaMovimientos & " (TipoMov,Fecha,NumeroOF,Referencia,Cantidad,Almacen) select '" & eTiposMoviminetosFabricacion.Salida & "','" & Now.ToString("yyyyMMdd") & "','" & vTabla2.Lector("NumeroOF") & "', referencia, (cantidadUnidad*" & vCantidad & "),'01' FROM " & vTablaEscandalloOF & " WHERE NumeroOF='" & vTabla2.Lector("NumeroOF") & "'"
                                                    If vTablaAux.Ejecuta_SQL_Conexion(vSQL) = False Then
                                                        sbGrabarLog(vTablaAux.ErrorMsg)
                                                    End If
                                                Else
                                                    sbGrabarLog(vTablaAux.ErrorMsg)
                                                End If
                                            Else
                                                sbGrabarLog(vTablaAux.ErrorMsg)
                                            End If
                                            '-------------------------------------------------------------------

                                            '---- Actualizar [IDENTIFICACION_ALUMINIO] -----                                                                    
                                            'vSQL = "UPDATE " & vTablaIDAluminio & " SET ESTADO='F' WHERE NTAG IN (SELECT TOP " & vCantidad & " NTAG FROM " & vTablaIDAluminio & " WHERE ESTADO='E' AND REFALUMINIO='" & vTabla1.Lector("RefAluminio") & "' ORDER BY NTAG)" 'D1-112
                                            'vSQL = "UPDATE " & vTablaIDAluminio & " SET SaltarLlenado=isnull((select SaltarLlenado FROM [" & vCodEmpresa & a & "ARTICULOS] WHERE referencia='" & vTabla1.Lector("RefAluminio") & "' ),'False'), ESTADO='F', AñoOF_Aluminio='" & vTabla2.Lector("FechaOF").ToString.Substring(0, 4) & "', NumeroOF_Aluminio='" & vTabla2.Lector("NumeroOF") & "', NSerie_carenado='', NSerie_Emisor='', FechaHoraTest='0' WHERE NTAG IN (SELECT TOP " & vCantidad & " NTAG FROM " & vTablaIDAluminio & " WHERE ESTADO='E' AND REFALUMINIO='" & vTabla1.Lector("RefAluminio") & "' ORDER BY NTAG)" 'D1-112 / D1-228
                                            vSQL = "UPDATE " & vTablaIDAluminio & " SET SaltarLlenado=isnull((select SaltarLlenado FROM [" & vCodEmpresa & a & "ARTICULOS] WHERE referencia='" & vTabla1.Lector("RefAluminio") & "' ),'False'), ESTADO='F', AñoOF_Aluminio='" & a & "', NumeroOF_Aluminio='" & vTabla2.Lector("NumeroOF") & "', NSerie_carenado='', NSerie_Emisor='', FechaHoraTest='0' WHERE NTAG IN (SELECT TOP " & vCantidad & " NTAG FROM " & vTablaIDAluminio & " WHERE ESTADO='E' AND REFALUMINIO='" & vTabla1.Lector("RefAluminio") & "' ORDER BY NTAG)" 'D1-112 / D1-228
                                            If vTablaAux.Ejecuta_SQL_Conexion(vSQL) = False Then
                                                sbGrabarLog(vTablaAux.ErrorMsg & " - [vSQL=" & vSQL & "]")
                                            End If
                                            '-----------------------------------------------

                                            '===================================================================== 'D1-164
                                            'ACTUALIZAR PMC DEL ARTICULO
                                            '=====================================================================
                                            'vTabla2.Lector("FechaOF").ToString.Substring(0, 4) & "', NumeroOF_Aluminio='" & vTabla2.Lector("NumeroOF")
                                            Dim vCostoOF As Double = 0
                                            Try
                                                'vCostoOF = fnCostoOF(vTabla2.Lector("NumeroOF"), vTabla2.Lector("FechaOF").ToString.Substring(0, 4), vCodEmpresa) 'D1-228
                                                vCostoOF = fnCostoOF(vTabla2.Lector("NumeroOF"), a, vCodEmpresa) 'D1-228
                                                sbActualiza_Precio_Medio_Costo(vCodEmpresa, a, vTabla1.Lector("RefAluminio"), vCantidad, vCostoOF)
                                            Catch ex As Exception
                                                sbGrabarLog(ex.Message & " - [NumeroOF=" & vTabla2.Lector("NumeroOF") & "]")
                                            End Try
                                            '=====================================================================
                                        End If
                                    Loop 'Cabecera_OF
                                End If

                            Catch ex As Exception
                                sbGrabarLog(ex.Message)
                            End Try

                            vTabla2.Lector_Cerrar()
                            '==============================================================================



                            '==============================================================================
                            'Actualizar Estado en [CABECERA_OF] de las ordenes fabricadas  
                            '==============================================================================
                            Try

                                vSQL = "UPDATE " & vTablaLectura & " SET ESTADO='" & strEstadosFabricacion_Codigos.Terminado & "' WHERE TipoProducto='CA' and Estado<>'" & strEstadosFabricacion_Codigos.Terminado & "' and Cantidad<=Alimentadas"
                                If vTablaAux.Ejecuta_SQL_Conexion(vSQL) = False Then
                                    sbGrabarLog(vTablaAux.ErrorMsg)
                                End If

                            Catch ex As Exception
                                sbGrabarLog(ex.Message)
                            End Try
                            '==============================================================================                            
                        End If
                    Next a 'año
                Loop

            Catch ex As Exception
                sbGrabarLog(ex.Message)
            End Try
            '===================================================================================

            vTabla1.Lector_Cerrar()
            vTabla2.Lector_Cerrar()
        Next e
        '===================================================================================

        vEmpresas = Nothing
        sbCerrarConexion()

    End Sub

    Public Function fnCostoOF(pNumeroOF As String, pAñoOF As String, pEmpresa As String) As Double
        '**********************************************************************
        ' ESTA FUNCION TAMBIEN SE UTILIZA EN "ServicioFabricacionAluminio.exe"
        '**********************************************************************

        'DEVUELVE EL COSTO DEL ESCANDALLO INDICADO
        Dim vReg As DataRow
        Dim vTabla As String = "[" & pEmpresa & pAñoOF & "ESCANDALLO_OF]"
        Dim vSQL As String = ""

        fnCostoOF = 0

        vSQL = "select sum(costo) as TotalCosto from " & vTabla & " where NumeroOF='" & pNumeroOF & "'"

        Try

            vReg = vTablaPMC.LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then Exit Function

            fnCostoOF = vReg("TotalCosto")

        Catch ex As Exception
            sbGrabarLog(ex.Message & vbCrLf & "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Sub sbActualiza_Precio_Medio_Costo(pEmpresa As String, pAño As String, ByVal vReferencia As String, ByVal vUniaddes As Double, ByVal vPrecio As Double, Optional vImporteDto As Double = 0, Optional vPorAplicado As Double = 0, Optional vPVP As Double = 0, Optional vActPVP As Boolean = True)
        '**********************************************************************
        ' ESTA FUNCION TAMBIEN SE UTILIZA EN "ServicioFabricacionAluminio.exe"
        '**********************************************************************

        Dim vCto As Double = 0 : Dim vX1 As Double = 0 : Dim vX2 As Double = 0 : Dim vY1 As Double = 0 : Dim vY2 As Double = 0 : Dim vPM As Double = 0 : Dim vPMC As Double = 0
        Dim vCantiMedCto As Double = 0
        Dim vActualizarPVP As String = ""
        Dim VregArt As DataRow
        Dim vFiltro As String = ""
        Dim vTablaART As String = "[" & pEmpresa & pAño & "ARTICULOS]"

        Try

            VregArt = vTablaPMC.LeerRegistro_GetRow(vTablaART, "Referencia='" & vReferencia & "'")

            If IsNothing(VregArt) = False Then
                If vActPVP = True And VregArt("ModPVPCompras") = "S" Then
                    vActualizarPVP = ",PrecioVenta=" & Replace(vPVP, ",", ".")
                Else
                    vActualizarPVP = ""
                End If

                vPrecio = vPrecio + vImporteDto

                ' Sumo las Cantidades del almacén                
                vCantiMedCto = fnDameStock(pEmpresa, pAño, vReferencia)

                ' Reso a las Cantidades del Almacén la unidad de Compra
                vCantiMedCto = vCantiMedCto - vUniaddes

                ' Cogo el PMC
                vX1 = vCantiMedCto * VregArt("PMCosto")
                vX2 = vUniaddes * vPrecio
                vY1 = vX1 + vX2
                vY2 = vCantiMedCto + vUniaddes
                If vX1 = 0 Then
                    vPMC = vPrecio
                Else
                    If vY1 = 0 Or vY2 = 0 Then vPMC = vPrecio Else vPMC = vY1 / vY2
                End If
                If vX1 <= 0 Then vPMC = vPrecio

                Dim vSQL As String = "UPDATE [" & pEmpresa & pAño & "ARTICULOS] SET PMCosto=" & Replace(vPMC, ",", ".") & ",PorcenAplicado=" & Replace(vPorAplicado, ",", ".") & vActualizarPVP & " Where Referencia='" & vReferencia & "'"

                If vTablaPMC.Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbGrabarLog("Error al actualizar Archivo Articulos (PMC). - [vSQL=" & vSQL & "]")
                End If
            End If

        Catch ex As Exception
            sbGrabarLog("Error al actualizar Archivo Articulos (PMC). - [vReferencia=" & vReferencia & "][vUnidades=" & vUniaddes & "][vPrecio=" & vPrecio & "][vImporteDto=" & vImporteDto & "][vPorAplicado=" & vPorAplicado & "][vPVP=" & vPVP & "]")
        End Try

    End Sub

    'DEVUELVE EL STOCK DEL ALMACEN (SI NO SE PASA ALMACEN, DEVUELVE LA SUMA DE TODOS LOS ALMACENES)
    Public Function fnDameStock(pEmpresa As String, pAño As String, pReferencia As String, Optional pAlmacen As String = "") As Double
        '**********************************************************************
        ' ESTA FUNCION TAMBIEN SE UTILIZA EN "ServicioFabricacionAluminio.exe"
        '**********************************************************************

        Dim vResultado As Double = 0

        ' fnSQLStockActual(vFiltroAlmacen, " and Origen='" & pAlmacen & "'", " and Destino='" & pAlmacen & "'") & " as StockActual"
        'Se pone fijo el string devuelto por fnSQLStockActual (para no tener que incluir todas las funciones de stock aquí en el servicio) y se cambia EMPRESA y AÑO por el indicado                
        Dim vSQLStock As String = "((SELECT isnull(SUM(StockInicial),0) FROM [" & pEmpresa & pAño & "ARTICULOS_ALMACEN] aral,[" & pEmpresa & "ALMACENES] al1 WHERE al1.actualiza='true' and aral.almacen=al1.codigo and referencia=a.referencia and a.ActualizaAlmacen='S' )+((select ISNULL(sum(unidades),0) from [" & pEmpresa & pAño & "DETALLE_RECEPCIONES] dr1,[" & pEmpresa & "ALMACENES] al6 WHERE al6.actualiza='true' and dr1.almacen=al6.codigo and FechaRecep>=20200101 and FechaRecep<=20201231 and (AnoPedido ='10' or AnoPedido ='30' or TipoDocu ='R') and referencia=a.referencia and a.actualizaAlmacen='S' )-(select ISNULL(sum(unidades),0) from [" & pEmpresa & pAño & "DETALLE_RECEPCIONES] dr2,[" & pEmpresa & "ALMACENES] al7 WHERE al7.actualiza='true' and dr2.almacen=al7.codigo and FechaRecep>=20200101 and FechaRecep<=20201231 and (AnoPedido ='20' or AnoPedido ='40') and referencia=a.referencia and a.actualizaAlmacen='S' ))+((SELECT ISNULL(sum(Cantidad),0) FROM [" & pEmpresa & pAño & "MOVIMIENTOS_FABRICACION] WHERE TipoMov='1' and Fecha>=20200101 and Fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S' ) + (SELECT ISNULL(sum(Cantidad),0) FROM [" & pEmpresa & pAño & "MOVIMIENTOS_FABRICACION] WHERE TipoMov='4' and Fecha>=20200101 and Fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S' ) + (SELECT ISNULL(sum(CantNueva),0) FROM [" & pEmpresa & "DETALLE_TRANSFORMADOS] WHERE Fecha>=20200101 and Fecha<=20201231 and refNueva=a.referencia and a.actualizaAlmacen='S' ) - (SELECT ISNULL(sum(Cantidad),0) FROM [" & pEmpresa & pAño & "MOVIMIENTOS_FABRICACION] WHERE TipoMov='2' and Fecha>=20200101 and Fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S' ) - (SELECT ISNULL(sum(Cantidad),0) FROM [" & pEmpresa & pAño & "MOVIMIENTOS_FABRICACION] WHERE TipoMov='3' and Fecha>=20200101 and Fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S' ) - (SELECT ISNULL(sum(Cantidad),0) FROM [" & pEmpresa & "CABECERA_TRANSFORMADOS] WHERE Fecha>=20200101 and Fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S' ) - (SELECT ISNULL(sum(Cantidad),0) FROM [" & pEmpresa & "DEVOLUCIONES_PROVEEDOR] WHERE Fecha>=20200101 and Fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S' ))+((Select ISNULL(sum(unidades),0) FROM [" & pEmpresa & pAño & "TRASPASOS_ALMACEN] ta1,[" & pEmpresa & "ALMACENES] al8 WHERE al8.actualiza='true' and ta1.destino=al8.codigo and fecha>=20200101 And fecha<=20201231 And referencia=a.referencia and a.actualizaAlmacen='S'  and Destino='')-(select ISNULL(sum(unidades),0) FROM [" & pEmpresa & pAño & "TRASPASOS_ALMACEN] ta2,[" & pEmpresa & "ALMACENES] al9 WHERE al9.actualiza='true' and ta2.origen=al9.codigo and fecha>=20200101 and fecha<=20201231 and referencia=a.referencia and a.actualizaAlmacen='S'  and Origen=''))-((Select ISNULL(sum(unidades),0) FROM [" & pEmpresa & pAño & "DETALLE_ALBARANES] d2,[" & pEmpresa & "ALMACENES] al2 WHERE al2.actualiza='true' and d2.almacen=al2.codigo and fecha>=20200101 And fecha<=20201231 And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and referencia=a.referencia and a.ActualizaAlmacen='S' )-(select ISNULL(sum(unidades),0) FROM [" & pEmpresa & pAño & "DETALLE_ALBARANES] d3,[" & pEmpresa & "ALMACENES] al3 WHERE al3.actualiza='true' and d3.almacen=al3.codigo and fecha>=20200101 and fecha<=20201231 and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and referencia=a.referencia AND a.ACTUALIZAALMACEN='S' ))-((select ISNULL(sum(unidadesDesc),0) FROM [" & pEmpresa & pAño & "ESCANDALLO_VENTA] ev1,[" & pEmpresa & "ALMACENES] al4 WHERE al4.actualiza='true' and ev1.almacen=al4.codigo and fecha>=20200101 and fecha<=20201231 and (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and RefEscandallo=a.referencia and a.actualizaAlmacen='S' )-(select ISNULL(sum(unidadesDesc),0) FROM [" & pEmpresa & pAño & "ESCANDALLO_VENTA] ev2,[" & pEmpresa & "ALMACENES] al5 WHERE al5.actualiza='true' and ev2.almacen=al5.codigo and fecha>=20200101 and fecha<=20201231 and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and RefEscandallo=a.referencia and a.actualizaAlmacen='S' ))+((select ISNULL(sum(unidadesAjuste),0) from [" & pEmpresa & pAño & "RECUENTOS] re,[" & pEmpresa & "ALMACENES] al6 WHERE al6.actualiza='true' and re.almacen=al6.codigo and FechaRecuentoOriginal>=20200101 and FechaRecuentoOriginal<=20201231 and Movimiento ='10'  and referencia=a.referencia )-(select ISNULL(sum(unidadesAjuste),0) from [" & pEmpresa & pAño & "RECUENTOS] re2,[" & pEmpresa & "ALMACENES] al7 WHERE al7.actualiza='true' and re2.almacen=al7.codigo and FechaRecuentoOriginal>=20200101 and FechaRecuentoOriginal<=20201231 and Movimiento ='20' and referencia=a.referencia ))) as StockActual"
        Dim vSQL As String = "select referencia," & vSQLStock & " FROM [" & pEmpresa & pAño & "ARTICULOS] a where referencia='" & pReferencia & "' and actualizaalmacen='S'"



        fnDameStock = vResultado

        Try

            vTablaStock.Lector_Cargar(vSQL)

            If vTablaStock.Lector.Read = True Then
                vResultado = vTablaStock.Lector("StockActual")
            End If

        Catch ex As Exception
            sbGrabarLog(ex.Message & " - [vSQL=" & vSQL & "]")
        End Try

        vTablaStock.Lector_Cerrar()

        fnDameStock = vResultado

    End Function

    Private Sub sbGrabarLog(pTexto As String)

        Dim vRutaFichero As String = Windows.Forms.Application.StartupPath() & "\log\" & Now.Year & "\" & Now.Year & "ServicioFabricacionAluminio.log"
        Dim vFic As New SicoClases.Ficheros.clsArchivos
        Dim vCadena As String = Today.ToString("dd/MM/yyyy") & " - " & TimeOfDay.ToString("HH:mm:ss") & " ----> " & pTexto 'fecha - hora

        If FileIO.FileSystem.DirectoryExists(Windows.Forms.Application.StartupPath() & "\log\" & Now.Year) = False Then FileIO.FileSystem.CreateDirectory(System.Windows.Forms.Application.StartupPath() & "\log\" & Now.Year)

        vFic.EscribirTexto(vCadena, vRutaFichero, False)

        vFic = Nothing

    End Sub


#End Region



End Class
