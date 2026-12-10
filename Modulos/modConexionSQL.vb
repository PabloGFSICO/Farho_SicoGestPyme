Module modConexionSQL



#Region "Declaraciones"
    Public vIndicesTablas As New Collection 'Para crear los Indices de la tabla.

    '========================================================================================================
    'CONTROLAR SERVICIO SQL
    '========================================================================================================
    Public vNombreServicioSQL As String = "MSSQL$SQLEXPRESS"
    Public vEquipoCliente As Boolean 'indica si el equipo es cliente
    '========================================================================================================

    Public sqlConexion As New SqlClient.SqlConnection
    Public lsTablas As New List(Of SicoBBDD.BBDD.SQLServerBloqueos)
    Public lsAperturas As New List(Of String) 'Para guardar en cada indice de tabla los formularios en los que se esta utilizando [Formulario1][Formulario2][Formulario3]...    
    'Public lsAperturasAux As New List(Of String) 'Para guardar en cada indice de tabla los formularios en los que se esta utilizando [Formulario1][Formulario2][Formulario3]...    

    'TABLAS QUE LLEVAN AÑO
    Public vTablasConAño() As String = "ARTICULOS|ARTICULOS_ALMACEN|CABECERA_OF|CABECERA_PED_CLIENTES|CABECERA_PED_PROVEEDORES|CABECERA_RECEPCIONES|DETALLE_PED_CLIENTES|DETALLE_PED_PROVEEDORES|DETALLE_RECEPCIONES|ESCANDALLO_OF|MOVIMIENTOS_FABRICACION|MOVIMIENTOS_NSERIE|NUMERADOR_DOCUMENTOS_EJERCICIO|STOCK_LOTES|TRASPASOS_ALMACEN|CABECERA_ALBARANES|DETALLE_ALBARANES|ESCANDALLO_VENTA|RESUMEN_FACTURACION|VENTAS_VENDEDORES|VENTAS_CLIENTES|VENTAS_ARTICULOS|VENTAS_ARTICULOS_VENDEDORES|VENTAS_ARTICULOS_CLIENTES|COMPRAS_PROVEEDORES|COMPRAS_ARTICULOS_PROVEEDORES|FACTURAS_AEAT|RECUENTOS|RECUENTOS_TEMPORALES".Split("|")

    'TABLAS QUE NO LLEVAN EMPRESA
    Public vTablasSinEmpresa() As String = "Config_Listador|Empresas|Paises|DIRECIONES_EMPRESA|FACE|DIRECIONES_FACE|".Split("|")
    '========================================================================================================
    'DEFINICION DE INDICES PARA LAS TABLAS 
    '========================================================================================================
    Public iAcc As Short          'Accesos
    Public iAcr As Short          'Acreedores
    'Public iADocu As Short        'Archivo documental
    Public iAlm As Short          'Almacenes
    Public iArt As Short          'Articulos
    Public IArAl As Short         'Articulos Almacen    
    Public iATr As Short          'Agencias de Transporte
    Public IBan As Short          'Bancos
    Public IBPa As Short          'Baremos Pago
    Public Icab As Short          'Cabecera Albaranes    
    Public iCabTrans As Short     'Cabecera transformados
    Public iCar As Short          'Carenados
    Public iCBus As Short         'Config_Busquedas
    Public iCCli As Short         'Contactos Clientes
    Public iCert As Short         'Certificados
    Public iCertiII As Short      'Certificados IIS
    Public iCEti As Short         'CAbecera Etiquetas
    Public Icobros As Short       'Cobros
    Public iCPro As Short         'Contactos Proveedores
    Public iCGrid As Short        'Config_Grid
    Public iCImp As Short         'Config_Impresoras
    Public iCInf As Short         'Config_Informes
    Public iCli As Short          'Clientes
    Public iClie99999 As Short    'Clientes 99999
    Public iCLis As Short         'Config_Listador        
    Public iCNSerie As Short      'Contador nserie  
    Public iCOF As Short          'Cabecera OF (Cabecera Orden Fabricación)
    Public iCOfe As Short         'Cabecera Ofertas        
    Public IcomArtProv As Short   'Compras Articulo Proveedor
    Public IcomprasProv As Short  'Compras Proveedores
    Public iConfigSiconta As Short  'Confiruración Pase a Contabilidad
    Public iConRep As Short         'Contactos reparaciones
    Public iCPCli As Short        'Cabecera pedidos clientes
    Public iCPPro As Short        'Cabecera Pedidos Proveedores    
    Public iCRec As Short         'Cabecera Recepciones
    Public iCRech As Short         'Conceptos Rechazos    
    Public iCRep As Short           'Conceptos reparaciones    
    Public iCRi As Short          'Compañias de Riesgo    
    Public Idebitos As Short      'Debitos
    Public iDestinoPedidos As Short ' Destino Pedidos
    Public Idet As Short          'Detalle Albaranes
    Public IDetTrans As Short     'Detalle Transformados
    Public iDevPro As Short       'Devoluciones Proveedor  
    Public iDir As Short          'Direcciones
    Public iDirEmpre As Short     'Direcciones Empresa
    Public iDirFace As Short      'Direcciones Face    
    Public iDOfe As Short         'Detalle Ofertas
    Public iDPCli As Short        'Detalle pedidos clientes
    Public iDPPro As Short        'Detalle Pedidos Proveedores    
    Public iDRec As Short         'Detalle Recepciones    
    Public iDtCan As Short        'Descuentos según cantidad
    Public iDtCliArt As Short     'Descuentos Cliente Articulo
    Public iDtFaCli As Short      'Descuentos Familia Cliente
    Public iEArt As Short         'Escandallo Articulos
    Public iEEnv As Short         'Emails enviados
    Public iEmi As Short          'Emisores (Radiadores)  
    Public iEOF As Short          'Escandallo Ordenes de fabricacion    
    Public iEVta As Short         'Escandallo Venta
    Public iFacAeat As Integer      'Facturas AEAT
    Public iFace As Short         'Face
    Public iFam As Short          'Familias
    Public iFPa As Short          'Forma de Pago
    Public iGiros As Short        'Giros y recibos        
    Public iIDAlu As Short        'Identificacion de aluminios    
    Public iIVA As Short          'IVAS
    Public iIVAa As Short         'IVAS anteriores
    Public iLot As Short          'Lotes
    Public iMailMerge As Short
    Public iMDes As Short         'Movimientos Desechos
    Public iMFab As Short         'Movimientos fabricacion 
    Public iMNSerie As Short      'Movimientos NSerie
    Public iMRep As Short         'Material reparaciones
    Public iImpEti As Short       'Impresión de etiquetas (temporal)  
    Public iNDoc As Short         'Numerador Documentos (Para documentos sin año)
    Public iNDocE As Short        'Numerador Documentos del Ejercicio en curso (Para documentos con año)
    Public iNSerRep As Short      'NSerie Reparaciones
    Public iOfe99999 As Short     'Ofertas Clientes 99999
    Public iOrg As Short          'Empresas
    Public iPAd As Short          'Productos adicionales
    Public iPais As Short         'Paises    
    Public iPCo As Short          'Productos comerciales    
    Public iPCom As Short         'Plantilla Compras
    Public iPOp As Short          'Productos opcionales
    Public iPre As Short          'Precios
    Public iPro As Short          'Proveedores
    Public iProductos As Short    'Productos
    Public iRechazo As Short      'Registro Rechazo
    Public iRecu As Short         'Recuentos
    Public iRecTmp As Short       'Recuentos temporales  
    Public iRefCli As Short       'Referencias Clientes
    Public IregulaPmc As Short    'Regulariza P.M.C.    
    Public iRep As Short          'Reparaciones
    Public iRes As Short          'Residuos
    Public IResu As Short         'Resumen Facruración
    Public iSec As Short          'Sectores
    Public IseguiAlba As Short    'Seguimiento de albaranes
    Public iStLot As Short        'Stock Lotes
    Public iTAl As Short          'Traspaso entre Almacenes
    Public iTar As Short          'Tarifas
    Public ITes As Short          'Tester
    Public iTPag As Short         'Tipos de Pago        
    Public iTRep As Short         'Trabajos reparaciones
    Public iVen As Short          'Vendedores
    Public IvtaArtiCli As Short   'Ventas Articulos Clientes
    Public IvtaArticulos As Short 'Ventas Articulos
    Public IvtaArtiVen As Short   'Ventas Articulos Vendedores
    Public IvtaClientes As Short  'Ventas Clientes
    Public IvtaVendedor As Short  'Ventas Vendedores
    Public iZon As Short          'Zonas

    '---- Auxiliares ---------------------------
    Public vInicioAuxiliares As Short
    Public iAuxStk As Short 'Auxiliar para leer Stock
    Public iAuxStkLot As Short 'Auxiliar para leer Stock Lotes
    Public iAuxLot As Short    'Auxiliar para leer Lotes
    Public iAuxLis As Short 'Auxiliar para listador de maestros
    Public iAuxBusca As Short 'Auxiliar para busqueda
    Public iAuxStkPR As Short ' Auxiliar Pendiente de Recibir
    Public iAuxStkPS As Short  'Auxiliar Pendiente de Servir
    Public iAuxEsc As Short ' Auxiliar Escandallo
    Public iAuxPmc As Short ' Auxiliar Precio Mediod e Costo
    Public iAuxDet As Short ' Auxiliar Detalle albaranes
    Public iAuxRecDet As Short ' Auxiliar Detalle recepciones
    Public iAuxPedDet As Short ' Auxiliar Detalle pedidos Proveedor
    Public iAuxOfeDet As Short ' Auxiliar Detalle Ofertas
    Public iAuxUltp As Short ' Auxiliar Ultimos Precios
    Public iAuxCli As Short
    Public iAux1 As Short
    Public iAux2 As Short
    Public iAux3 As Short
    Public iAuxAeat As Short
    Public iFacAeat1 As Integer     'Facturas Aeat Año Anterior
    '-------------------------------------------

    '===================================================
    'DEFINICIONES PARA TABLAS INTERMEDIAS
    '===================================================
    '---- Indices ------
    Public iABC As Short 'seguimiento articulos
    Public iABCLOTES As Short 'seguimiento Lotes

    '-------------------
    '---- Tipos de tablas intermedias -------------
    Structure strIntermedias
        Public Const tABC = "ABC" 'Seguimiento articulos
        Public Const tABlOTES = "ABCLOTES" 'Seguimiento articulos
    End Structure
    '----------------------------------------------
    '===================================================



    '=================================================================================
    'ESTRUCTURA TABLAS
    '(Para grabar registro)
    '=================================================================================
    Structure strTRechazo
        Dim Fecha As String 'dd/mm/aaaa
        Dim Hora As String 'hh:mm:ss
        Dim Referencia As String 'producto rechazado
        Dim Operario As String 'operario del rechazo
        Dim FaseRechazo As String 'fase del rechazo (AL=Alimentacion / LL=Llenado / TE=Tester / EM=Embalaje / MA=Manual / RE=Reparacion)
        Dim MotivoRechazo As String 'motivo del rechazo
        Dim NumeroOF As String 'Nº de orden de fabricación del elemento rechazado (Aluminio/Carenado).
        Dim NSerie As String 'Nº de tag (aluminio) o Nº serie (Carenado)
        Dim RefEscandallo As String 'elemento del escandallo
        Dim Cantidad As Double
    End Structure
    Public vRegistroRechazo As strTRechazo

    Structure strTClientes99999
        Dim NIF As String
        Dim Nombre As String
        Dim RazonSocial As String
        Dim Direccion As String
        Dim CP As String
        Dim Poblacion As String
        Dim Provincia As String
        Dim Telefono As String
    End Structure
    Public vRegistroCliente99999 As strTClientes99999

    Structure strTCabTransformados
        Dim NumeroTrans As String 'Numero de Transformado (Fecha)+(Hora)+(NLinea rechazo)=YYYYMMDDHHmmss00
        Dim Fecha As String 'dd/mm/yyyy
        Dim Hora As String 'hh:mm:ss
        Dim Operario As String
        Dim Referencia As String 'referencia a transformar
        Dim Cantidad As Double 'cantidad rechazada
        Dim NumeroOF As String 'NumeroOF del elemento rechazado
        Dim NSerie As String 'NTag Aluminio / Nserie carenado
        Dim FechaTransformacion As String 'fecha transformacion (dd/MM/yyyy)
        Dim HoraTransformacion As String  'hora transformacion (HH:mm:ss)
        Dim OperarioTransformacion As String 'operario transformacion
        Dim Almacen As String
    End Structure
    Public vRegistroCabTransformados As strTCabTransformados

    Structure strTDetTransformados
        Dim NumeroTrans As String 'Numero de Transformado (Fecha)+(Hora)+(NLinea rechazo)=YYYYMMDDHHmmss00
        Dim Fecha As String 'dd/MM/yyyy
        Dim Hora As String 'HH:mm:ss
        Dim RefNueva As String
        Dim CantNueva As Double
        Dim Almacen As String
    End Structure
    Public vRegistroDetTransformados As strTDetTransformados

    Structure strTDevProveedor
        Dim NumeroDev As String 'Numero de devolucion (Fecha)+(Hora)
        Dim Fecha As String 'dd/mm/yyyy
        Dim Hora As String 'hh:mm:ss
        Dim Operario As String
        Dim Referencia As String 'referencia a devolver
        Dim Cantidad As Double 'cantidad rechazada
        Dim NumeroOF As String 'NumeroOF del elemento rechazado
        Dim NSerie As String 'NTag Aluminio / Nserie carenado
        Dim FechaDev As String 'fecha devolucion (dd/MM/yyyy)
        Dim HoraDev As String  'hora devolucion (HH:mm:ss)
        Dim OperarioDev As String 'operario devolucion
        Dim Almacen As String
    End Structure
    Public vRegistroDevProveedor As strTDevProveedor

    Structure strReparaciones
        Dim Numero_Reparacion As String
        Dim Estado As eEstadoReparaciones
        Dim FechaRecepcion As String 'dd/mm/yyyy
        Dim HoraRecepcion As String 'HH:mm
        Dim Operario As String
        Dim FechaFin As String 'dd/mm/yyyy
        Dim HoraFin As String 'HH:mm
        Dim TransporteRecepcion As String
        Dim TransporteEnvio As String
        Dim NExpedicion As String
        Dim NAlbaran As String
        Dim Referencia As String
        Dim ModeloEsc As String
        Dim NSerie_anterior As String
        Dim NSerie As String
        Dim Cliente As String
        Dim NombreCli As String
        Dim RazonCli As String
        Dim DireccionCli As String
        Dim CPCli As String
        Dim PoblacionCli As String
        Dim ProvinciaCli As String
        Dim NIFCli As String
        Dim TelefonoCli As String
        Dim MotivoRecepcion As String
        Dim MotivoReparacion As String
        Dim OperarioCierre As String
        Dim Almacen As String
        Dim DocAbono As String
        Dim Observaciones As String
    End Structure
    Public vRegReparacion As strReparaciones

    Structure strMovimientosNserie
        Dim TipoMov As eTiposMovimientosNSerie
        Dim Fecha As String 'dd/mm/yyyy
        Dim Hora As String 'HH:mm:ss
        Dim NumeroDoc As String 'numero documento
        Dim NSerie As String
    End Structure
    Public vRegMovimientosNSerie As strMovimientosNserie

    Structure strCabPedClientes
        Dim Serie As String
        Dim Numero As String
        Dim Año As String
        Dim Fecha As String 'dd/mm/yyyy
        Dim Hora As String 'HH:mm
        Dim Situacion As String
        Dim Cliente As String
        Dim TramitadoPor As String
        Dim MedioEnvio As String
        Dim FormaPago As String
        Dim AgenciaTransporte As String
        Dim FechaEntrega As String 'dd/mm/yyyy
        Dim LugarEntrega As String
        Dim DirEntrega As String
        Dim PobEntrega As String
        Dim CPEntrega As String
        Dim ProvEntrega As String
        Dim TipoPortes As String
        Dim Persona_Contacto As String
        Dim Su_Pedido As String
        Dim Observaciones As String
        Dim Centro As String
        Dim Fecha1Entrega As String 'dd/mm/yyyy
        Dim FechaUltEntrega As String 'dd/mm/yyyy
        Dim NombreCli As String
        Dim RazonCli As String
        Dim DireccionCli As String
        Dim CPCli As String
        Dim PoblacionCli As String
        Dim ProvinciaCli As String
        Dim NIFCli As String
        Dim TelefonoCli As String
        Dim Expidiendo As String
        Dim NReparacion As String
        Dim Pais As String
        Dim UsarIvaPais As Boolean
    End Structure
    Public vRegCabPedClientes As strCabPedClientes

    Structure strDetPedClientes
        Dim Serie As String
        Dim Numero As String
        Dim Año As String
        Dim Linea As Integer
        Dim Situacion As String
        Dim Referencia As String
        Dim Descripcion As String
        Dim Unidades As Double
        Dim Precio As Double
        Dim Dto As Double
        Dim Dto2 As Double
        Dim Dto3 As Double
        Dim TotalLinea As Double
        Dim UniEntre As Double
        Dim Fecha1Entre As String 'dd/mm/yyyy
        Dim FechaUltEntre As String 'dd/mm/yyyy
        Dim CantPrep As Double
        Dim Cliente As String
        Dim NReparacion As String
        Dim PIVA As Double
        Dim PRec As Double
    End Structure
    Public vRegDetPedClientes As strDetPedClientes
    '=================================================================================

#End Region



#Region "Funciones"

    'DEVUELVE SI SE ABRIO CORRECTAMENTE LA TABLA
    Public Function fnAbreTabla(vIndice As Integer, vFormApertura As Form) As Boolean

        fnAbreTabla = False

        Try
            If vIndice > lsTablas.Count - 1 Then
                MsgBox("Indice de tabla excedido en apertura.", MsgBoxStyle.Critical, "Control Errores")
                Exit Function
            End If

            '---- COMPROBAR SI YA ESTA ABIERTA LA TABLA ---------------------------------------------
            If lsAperturas(vIndice).ToString <> "" Then
                fnAbreTabla = True
                lsAperturas(vIndice) = lsAperturas(vIndice).ToString & "[" & vFormApertura.Name & "]"
                Exit Function
            End If
            '----------------------------------------------------------------------------------------

            lsTablas(vIndice).IdBloqueo = vIdentificadorBloqueos
            lsTablas(vIndice).NombrePC = My.Computer.Name

            lsTablas(vIndice).AbreTabla()
            If lsTablas(vIndice).Status <> 0 And lsTablas(vIndice).Status <> 4 And lsTablas(vIndice).Status <> 9 Then
                sbGrabarSQLlog(lsTablas(vIndice), "modConexionSQL", "[Tabla=" & lsTablas(vIndice).Tabla & "]")
                MsgBox("Error al abrir la tabla '" & lsTablas(vIndice).Tabla & "'." & vbCrLf & vbCrLf & lsTablas(vIndice).Status & " - " & lsTablas(vIndice).ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            Else
                lsAperturas(vIndice) = lsAperturas(vIndice).ToString & "[" & vFormApertura.Name & "]"
                fnAbreTabla = True
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.ToString)
        End Try

    End Function

    Public Function fnAbreTablaAux(pIndiceAux As Integer, pIndiceOriginal As Integer, pFormApertura As String, Optional pAno As String = "", Optional pEmpresa As String = "") As Boolean

        fnAbreTablaAux = False

        Try
            '=====================================================================================================
            'COMPROBAR SI YA ESTA ABIERTA LA TABLA 
            '=====================================================================================================
            If IsNothing(lsTablas(pIndiceAux)) = False Then
                If lsTablas(pIndiceAux).ToString <> "" Then
                    '---- Comprobar si el Auxiliar se utilizo con otra tabla ----------------
                    '(para cerrar y abrirlo con la nueva tabla)
                    If lsTablas(pIndiceAux).Tabla <> lsTablas(pIndiceOriginal).Tabla Then
                        fnCierraTablaAux(lsTablas(pIndiceAux))
                        If lsAperturas(pIndiceAux).ToString <> "" Then
                            lsAperturas(pIndiceAux) = Replace(lsAperturas(pIndiceAux), "[" & pFormApertura & "]", "") 'quitar el nombre del formulario de los que tienen el indice abierto
                        End If
                    Else
                        If lsTablas(pIndiceAux).EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Abierta Then
                            fnAbreTablaAux = True
                            If InStr(lsAperturas(pIndiceAux).ToString, "[" & pFormApertura & "]") = 0 Then
                                lsAperturas(pIndiceAux) = lsAperturas(pIndiceAux).ToString & "[" & pFormApertura & "]"
                            End If
                            Exit Function
                        End If
                    End If
                    '-------------------------------------------------------------------------
                End If
            End If

            fnCierraTablaAux(lsTablas(pIndiceAux))  'D2-1.6
            '=====================================================================================================

            lsTablas(pIndiceAux) = New SicoBBDD.BBDD.SQLServerBloqueos()
            lsTablas(pIndiceAux).CadenaConexion = vConfig.CadenaConexion ' vConexionOriginal.CadenaConexion

            lsTablas(pIndiceAux).Tabla = lsTablas(pIndiceOriginal).Tabla

            If pEmpresa <> "" Then
                lsTablas(pIndiceAux).Tabla = lsTablas(pIndiceOriginal).Tabla.Replace(vCodEmpre, pEmpresa)
            End If

            If pAno <> "" Then
                If pEmpresa <> "" Then
                    lsTablas(pIndiceAux).Tabla = lsTablas(pIndiceOriginal).Tabla.Replace(pEmpresa & vAnoCurso, pEmpresa & pAno)
                Else
                    lsTablas(pIndiceAux).Tabla = lsTablas(pIndiceOriginal).Tabla.Replace(vCodEmpre & vAnoCurso, vCodEmpre & pAno)
                End If
            End If

            lsTablas(pIndiceAux).CampoCodigo = lsTablas(pIndiceOriginal).CampoCodigo
            lsTablas(pIndiceAux).Campos = lsTablas(pIndiceOriginal).Campos
            lsTablas(pIndiceAux).Filtro = lsTablas(pIndiceOriginal).Filtro
            lsTablas(pIndiceAux).Ordenacion = lsTablas(pIndiceOriginal).Ordenacion

            lsTablas(pIndiceAux).AbrirCon()

            lsTablas(pIndiceAux).AbreTabla()
            If lsTablas(pIndiceAux).Status <> 0 And lsTablas(pIndiceAux).Status <> 4 And lsTablas(pIndiceAux).Status <> 9 Then
                sbGrabarSQLlog(lsTablas(pIndiceAux), "modConexionSQL", "[Tabla=" & lsTablas(pIndiceAux).Tabla & "]")
                MsgBox("Error al abrir la tabla '" & lsTablas(pIndiceAux).Tabla & "'." & vbCrLf & vbCrLf & lsTablas(pIndiceAux).Status & " - " & lsTablas(pIndiceAux).ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            Else
                lsAperturas(pIndiceAux) = ""
                lsAperturas(pIndiceAux) = lsAperturas(pIndiceAux).ToString & "[" & pFormApertura & "]"
                fnAbreTablaAux = True
            End If
        Catch ex As Exception
            sbOnERROR("modCoenxionSQL", ex.ToString)
        End Try

    End Function

    Public Function fnAbreTablaAuxLocal(ByRef vConexion As SicoBBDD.BBDD.SQLServerBloqueos, pIndiceOriginal As Integer, Optional pAno As String = "", Optional pEmpresa As String = "") As Boolean

        fnAbreTablaAuxLocal = False

        Try
            '=====================================================================================================
            'COMPROBAR SI YA ESTA ABIERTA LA TABLA 
            '=====================================================================================================
            fnCierraTablaAux(vConexion)
            '=====================================================================================================

            vConexion = New SicoBBDD.BBDD.SQLServerBloqueos()
            vConexion.CadenaConexion = vConfig.CadenaConexion ' vConexionOriginal.CadenaConexion

            vConexion.Tabla = lsTablas(pIndiceOriginal).Tabla

            If pEmpresa <> "" Then
                vConexion.Tabla = lsTablas(pIndiceOriginal).Tabla.Replace(vCodEmpre, pEmpresa)
            End If

            If pAno <> "" Then
                If pEmpresa <> "" Then
                    vConexion.Tabla = lsTablas(pIndiceOriginal).Tabla.Replace(pEmpresa & vAnoCurso, pEmpresa & pAno)
                Else
                    vConexion.Tabla = lsTablas(pIndiceOriginal).Tabla.Replace(vCodEmpre & vAnoCurso, vCodEmpre & pAno)
                End If
            End If

            vConexion.CampoCodigo = lsTablas(pIndiceOriginal).CampoCodigo
            vConexion.Campos = lsTablas(pIndiceOriginal).Campos
            vConexion.Filtro = lsTablas(pIndiceOriginal).Filtro
            vConexion.Ordenacion = lsTablas(pIndiceOriginal).Ordenacion

            vConexion.AbrirCon()

            vConexion.AbreTabla()

            If vConexion.Status <> 0 And vConexion.Status <> 4 And vConexion.Status <> 9 Then
                sbGrabarSQLlog(vConexion, "modConexionSQL", "[Tabla=" & vConexion.Tabla & "]")
                MsgBox("Error al abrir la tabla '" & vConexion.Tabla & "'." & vbCrLf & vbCrLf & vConexion.Status & " - " & vConexion.ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            Else
                fnAbreTablaAuxLocal = True
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.Message, ex.ToString)
        End Try

    End Function

    Public Sub fnCierraTablaAux(ByRef vConexion As SicoBBDD.BBDD.SQLServerBloqueos)

        Try
            If IsNothing(vConexion) = False Then
                If vConexion.EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                    vConexion.CerrarCon()
                End If
                vConexion = Nothing
            End If
        Catch ex As Exception
            sbGrabarSicoLog("modConexionSQL", ex.ToString)
        End Try

    End Sub

    Public Function fnAbrirConexionGeneral() As Boolean

        Try
            If sqlConexion.State = ConnectionState.Closed Then
                sqlConexion.ConnectionString = vConfig.CadenaConexion
                sqlConexion.Open()
            End If

            Return True
        Catch ex As Exception
            MsgBox("Error al abrir la conexión." & vbCrLf & vbCrLf & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try

    End Function

    Public Function fnCerrarConexionGeneral() As Boolean

        Try
            sqlConexion.Close()
            sqlConexion = Nothing
            Return True
        Catch ex As Exception
            MsgBox("Error al cerrar la conexión." & vbCrLf & vbCrLf & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try

    End Function

    'COMPRUEBA EL ESTADO DE LA CONEXION Y SI ESTA CERRADA LA ABRE
    '   - FALSE: NO SE PUDO ABRIR LA CONEXION
    '   - TRUE: ABIERTA
    Public Function fnComprobarEstadoConexion() As Boolean

        fnComprobarEstadoConexion = False

        '================================================================================================================================
        'COMPROBAR SERVICIO SQL        
        '================================================================================================================================        
        If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Estado) <> SicoClases.Servicios.ServiceState.Run Then
            If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Iniciar) <> SicoClases.Servicios.ServiceState.Run Then Exit Function
        End If
        '================================================================================================================================

        Try

            If IsNothing(sqlConexion) = True Then
                sqlConexion = New SqlClient.SqlConnection
            End If

            If sqlConexion.State = ConnectionState.Open Then
                fnComprobarEstadoConexion = True
            Else
                fnComprobarEstadoConexion = fnAbrirConexionGeneral()
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try

    End Function

    Public Function fnComprobarServicioSQL() As Boolean
        Dim vNombre As String = ""
        Dim vUsuario As String = "" 'usuario para controlar el servicio
        Dim vContraseña As String = "" 'contraseña del usuario

        fnComprobarServicioSQL = True

        If IO.File.Exists(vINIDatos.Filename) = True Then
            vNombre = vINIDatos.ReadString("Control Servicios", "Servicio SQL Server")
        End If

        If vNombre.Trim = "" Then
            '=================================================================================
            'CONFIGURAR SERVICIO SQL
            '=================================================================================
            frmConfigServicioSQL.ShowDialog()
            frmConfigServicioSQL.Dispose()
            vNombreServicioSQL = vINIDatos.ReadString("Control Servicios", "Servicio SQL Server")
            '=================================================================================
        Else
            vNombreServicioSQL = vNombre
        End If

        If vNombreServicioSQL = "" Then
            fnComprobarServicioSQL = False
            Exit Function
        End If

        Try
            Dim c As String = vINIDatos.ReadString("Control Servicios", "Iniciar desde equipo remoto", "").ToUpper

            If vEquipoCliente = False Or c = "S" Or c = "SI" Then
                If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Iniciar) <> SicoClases.Servicios.ServiceState.Run Then
                    fnComprobarServicioSQL = False
                    MsgBox("Error al iniciar el servicio '" & vNombreServicioSQL & "'.", MsgBoxStyle.Critical)
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.Message, "[NombreServicio=" & vNombreServicioSQL & "]")
            fnComprobarServicioSQL = False
            Application.Exit()
            Exit Function
        End Try

    End Function


    Public Function fnCrearTabla(NombreTabla As String, NombreTablaAnoEmpresa As String) As String
        Dim oSQL As String = ""

        Try
            vIndicesTablas.Clear()

            oSQL = "CREATE TABLE " & NombreTablaAnoEmpresa & " ("
            oSQL = oSQL & "Id int IDENTITY(1,1) NOT NULL,"

            vIndicesTablas.Add("[Id] ON " & NombreTablaAnoEmpresa & " ([Id] Asc)")

            Select Case NombreTabla.ToUpper
                Case "ACCESOS"
                    oSQL = oSQL & "CodUsuario char(2) NOT NULL,"
                    oSQL = oSQL & "NomUsuario nvarchar(30),"
                    oSQL = oSQL & "ClaveAcceso nvarchar(100),"
                    oSQL = oSQL & "VerRiesgo nchar(1)," '(S/N)
                    oSQL = oSQL & "Supervisor char(1)," '(S/N)
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "UsuarioCorreo nvarchar(50),"
                    oSQL = oSQL & "ClaveCorreo nvarchar(100),"
                    oSQL = oSQL & "ModoBusqueda nchar(1)," '(I=Inicio de campo / C=Cualquier parte del campo)
                    oSQL = oSQL & "Año_Curso char(4),"
                    oSQL = oSQL & "Almacen nvarchar(2),"  ' Almacén
                    oSQL = oSQL & "Serie nvarchar(3),"    ' Serie
                    oSQL = oSQL & "Centro nvarchar(15),"  ' Centro de Trabajo para la impresión de tiqkets
                    oSQL = oSQL & "Control_Documentos nvarchar(50),"  ' Documentos a los que no puede acceder
                    oSQL = oSQL & "Menu1 char(150),"
                    oSQL = oSQL & "Menu2 char(150),"
                    oSQL = oSQL & "Menu3 char(150),"
                    oSQL = oSQL & "Menu4 char(150),"
                    oSQL = oSQL & "Menu5 char(150),"
                    oSQL = oSQL & "Menu6 char(150),"
                    oSQL = oSQL & "Menu7 char(150),"
                    oSQL = oSQL & "Menu8 char(150),"
                    oSQL = oSQL & "Menu9 char(150),"
                    oSQL = oSQL & "Menu10 char(150),"
                    oSQL = oSQL & "Menu11 char(150),"
                    oSQL = oSQL & "Menu12 char(150),"
                    oSQL = oSQL & "Menu13 char(150),"
                    oSQL = oSQL & "Menu14 char(150),"
                    oSQL = oSQL & "Menu15 char(150),"
                    oSQL = oSQL & "Menu16 char(150),"
                    oSQL = oSQL & "Menu17 char(150),"
                    oSQL = oSQL & "Menu18 char(150))"



                Case "ACREEDORES"
                    oSQL = oSQL & "Codigo nchar(5) NOT NULL,"
                    oSQL = oSQL & "NombreComercial nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "CodigoCliente nvarchar(5),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Fax nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "Web nvarchar(50),"
                    oSQL = oSQL & "CtaContable nvarchar(12),"
                    '---- Datos Bancarios -----------------------------------
                    oSQL = oSQL & "Banco nvarchar(50),"
                    oSQL = oSQL & "Agencia nvarchar(50),"
                    oSQL = oSQL & "IBAN nvarchar(4),"
                    oSQL = oSQL & "Entidad nvarchar(4),"
                    oSQL = oSQL & "Oficina nvarchar(4),"
                    oSQL = oSQL & "DC nvarchar(2),"
                    oSQL = oSQL & "NCuenta nvarchar(30),"
                    oSQL = oSQL & "BIC nvarchar(11),"
                    '--------------------------------------------------------
                    '---- Datos Representante --------------------------------
                    oSQL = oSQL & "NombreRep nvarchar(50),"
                    oSQL = oSQL & "DireccionRep nvarchar(50),"
                    oSQL = oSQL & "CPRep nvarchar(7),"
                    oSQL = oSQL & "PoblacionRep nvarchar(50),"
                    oSQL = oSQL & "ProvinciaRep nvarchar(40),"
                    oSQL = oSQL & "TelefonoRep nvarchar(25),"
                    oSQL = oSQL & "EmailRep nvarchar(50),"
                    '----------------------------------------------------------
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "AGENCIASTRANSPORTE"
                    oSQL = oSQL & "Codigo nchar(4) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Fax nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "PersonaContacto nvarchar(30),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "ALMACENES"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(30),"
                    oSQL = oSQL & "Actualiza Bit)"



                Case "ARTICULOS"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Tipo nchar(2),"
                    oSQL = oSQL & "SubTipo nvarchar(2),"
                    oSQL = oSQL & "Familia nvarchar(10),"
                    oSQL = oSQL & "Proveedor nvarchar(5),"
                    oSQL = oSQL & "RefProveedor nvarchar(20),"
                    oSQL = oSQL & "CodBarras nvarchar(20),"
                    oSQL = oSQL & "Embalaje nvarchar(20),"
                    oSQL = oSQL & "Ubicacion nvarchar(20),"
                    oSQL = oSQL & "IVA nchar(1),"
                    oSQL = oSQL & "Reciclaje nvarchar(6),"
                    oSQL = oSQL & "Acumula nvarchar(6),"
                    oSQL = oSQL & "Arti_Mini_Clientes nvarchar(2),"
                    oSQL = oSQL & "Obsoleto nchar(1),"
                    oSQL = oSQL & "ModDescripcion nchar(1),"
                    oSQL = oSQL & "FechaUltCompra numeric(8,0),"
                    oSQL = oSQL & "FechaUltVenta numeric(8,0),"
                    oSQL = oSQL & "FechaModificado numeric(8,0),"
                    oSQL = oSQL & "TotalCompras numeric(9,3),"
                    oSQL = oSQL & "TotalVentas numeric(9,3),"
                    oSQL = oSQL & "Trazabilidad nchar(1),"
                    oSQL = oSQL & "UltimoCosto numeric(11,6),"
                    oSQL = oSQL & "PMCostoIni numeric(11,6),"
                    oSQL = oSQL & "PMCosto numeric(11,6),"
                    oSQL = oSQL & "PrecioVenta numeric(11,5),"
                    oSQL = oSQL & "PorcenAplicado numeric(6,2),"
                    oSQL = oSQL & "Costo_Volumen numeric(11,6),"
                    oSQL = oSQL & "Minimo numeric(8,2),"
                    oSQL = oSQL & "Maximo numeric(8,2),"
                    oSQL = oSQL & "ModPVPCompras nchar(1),"
                    oSQL = oSQL & "BenefSobreVenta nchar(1),"
                    oSQL = oSQL & "ActualizaAlmacen nchar(1),"
                    oSQL = oSQL & "Cbarras_Etiquetas nvarchar(13),"
                    oSQL = oSQL & "Descri_Larga nvarchar(200),"
                    oSQL = oSQL & "Escandallo bit,"
                    oSQL = oSQL & "Unidad_Medida nvarchar(10),"
                    oSQL = oSQL & "Unidades_Caja numeric(3,0),"
                    oSQL = oSQL & "PesoArticulo numeric(8,3),"
                    oSQL = oSQL & "PesoEmbalaje numeric(8,3),"
                    oSQL = oSQL & "Vatios nvarchar(5),"
                    oSQL = oSQL & "Voltaje nvarchar(20),"
                    oSQL = oSQL & "SaltarLlenado bit,"
                    oSQL = oSQL & "TextoEti_Adicionales nvarchar(3),"
                    oSQL = oSQL & "TextoEti_Opcionales nvarchar(3),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "ARTICULOS_ALMACEN"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Almacen nchar(2) NOT NULL,"
                    oSQL = oSQL & "StockInicial numeric(14,3))"



                Case "BANCOS"
                    oSQL = oSQL & "Codigo nvarchar(8) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Agencia nvarchar(50),"
                    oSQL = oSQL & "IBAN nvarchar(4),"
                    oSQL = oSQL & "Entidad nvarchar(4),"
                    oSQL = oSQL & "Oficina nvarchar(4),"
                    oSQL = oSQL & "DC nvarchar(2),"
                    oSQL = oSQL & "NCuenta nvarchar(30),"
                    oSQL = oSQL & "BIC nvarchar(11),"
                    oSQL = oSQL & "Sufijo nvarchar(3),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Fax nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "PersonaContacto nvarchar(30),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "BAREMOS_PAGO"
                    oSQL = oSQL & "Cliente nchar(5) NOT NULL,"
                    oSQL = oSQL & "HastaImporte numeric(8,2),"
                    oSQL = oSQL & "FormaPago nvarchar(2))"



                Case "CABECERA_ALBARANES"
                    oSQL = oSQL & "Facturado nchar(1) NOT NULL,"
                    oSQL = oSQL & "TipoDoc nchar(1) NOT NULL,"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "LetraSerie nchar(1),"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "Vendedor nvarchar(2),"
                    oSQL = oSQL & "TotalNeto numeric(10,2),"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "ImporteDto numeric(8,2),"
                    oSQL = oSQL & "Portes numeric(8,2),"
                    oSQL = oSQL & "Ret numeric(5,2),"
                    oSQL = oSQL & "ImporteRet numeric(8,2),"
                    oSQL = oSQL & "Base1 numeric(10,2),"
                    oSQL = oSQL & "IVA1 numeric(5,2),"
                    oSQL = oSQL & "ImporteIVA1 numeric(8,2),"
                    oSQL = oSQL & "Rec1 numeric(5,2),"
                    oSQL = oSQL & "ImporteRec1 numeric(8,2),"
                    oSQL = oSQL & "Base2 numeric(10,2),"
                    oSQL = oSQL & "IVA2 numeric(5,2),"
                    oSQL = oSQL & "ImporteIVA2 numeric(8,2),"
                    oSQL = oSQL & "Rec2 numeric(5,2),"
                    oSQL = oSQL & "ImporteRec2 numeric(8,2),"
                    oSQL = oSQL & "Base3 numeric(10,2),"
                    oSQL = oSQL & "IVA3 numeric(5,2),"
                    oSQL = oSQL & "ImporteIVA3 numeric(8,2),"
                    oSQL = oSQL & "Rec3 numeric(5,2),"
                    oSQL = oSQL & "ImporteRec3 numeric(8,2),"
                    oSQL = oSQL & "Liquido numeric(10,2),"
                    oSQL = oSQL & "Factura nvarchar(1),"
                    oSQL = oSQL & "SerieFac nvarchar(3),"
                    oSQL = oSQL & "Letra_SerieFac char(1),"
                    oSQL = oSQL & "NFactura numeric(6,0),"
                    oSQL = oSQL & "FechaFactura numeric(8,0),"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "Telefono nvarchar(40),"
                    oSQL = oSQL & "Pais nvarchar(2),"
                    oSQL = oSQL & "UsarIvaPais bit,"
                    oSQL = oSQL & "FPago nvarchar(2),"
                    oSQL = oSQL & "Dia1 nvarchar(2),"
                    oSQL = oSQL & "Dia2 nvarchar(2),"
                    oSQL = oSQL & "Dia3 nvarchar(2),"
                    oSQL = oSQL & "EnviadoPor nvarchar(50),"
                    oSQL = oSQL & "LugarEntrega nvarchar(50),"
                    oSQL = oSQL & "DirEntrega nvarchar(50),"
                    oSQL = oSQL & "PobEntrega nvarchar(50),"
                    oSQL = oSQL & "CPEntrega nvarchar(7),"
                    oSQL = oSQL & "ProvEntrega nvarchar(40),"
                    oSQL = oSQL & "Pedido nvarchar(50),"
                    oSQL = oSQL & "Rec char(1),"
                    oSQL = oSQL & "Impo_Reclica numeric(8,2),"
                    oSQL = oSQL & "Impo_Acumula numeric(8,2),"
                    oSQL = oSQL & "FechaMod numeric(8,0),"
                    oSQL = oSQL & "HoraMod nvarchar(5),"
                    oSQL = oSQL & "Numero_Interno nvarchar(10),"
                    oSQL = oSQL & "PreFacturado bit,"
                    oSQL = oSQL & "VendedorCli nvarchar(2))"



                Case "CABECERA_OF"
                    oSQL = oSQL & "Estado nchar(1) NOT NULL," 'P=PREPARACION / L=LINEA / E=EN CURSO / T=TERMINADO
                    oSQL = oSQL & "NumeroOF nvarchar(16),"
                    oSQL = oSQL & "FechaOF numeric(8,0),"
                    oSQL = oSQL & "HoraOF nvarchar(5),"
                    oSQL = oSQL & "TipoProducto nvarchar(2),"
                    oSQL = oSQL & "TipoOF nvarchar(1),"
                    oSQL = oSQL & "NombreCliente nvarchar(50),"
                    oSQL = oSQL & "NPedido nvarchar(15),"
                    oSQL = oSQL & "LPedido numeric(8,0),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Alimentadas numeric(9,3),"
                    oSQL = oSQL & "Fabricadas numeric(9,3))"



                Case "CABECERA_OFERTAS"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Sufijo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Situacion nchar(1)," 'P=Pendiente / A=Aceptada / R=Rechazada
                    oSQL = oSQL & "FechaSituacion numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "IdDirEnvio int,"
                    oSQL = oSQL & "Tramitado_Por nvarchar(2),"
                    oSQL = oSQL & "Referencia nvarchar(30),"
                    oSQL = oSQL & "Departamento nvarchar(30),"
                    oSQL = oSQL & "Atencion nvarchar(20),"
                    oSQL = oSQL & "PlazoEntrega nvarchar(50),"
                    oSQL = oSQL & "PlazoValidez nvarchar(50),"
                    oSQL = oSQL & "Lugar_destino nvarchar(30),"
                    oSQL = oSQL & "MedioEnvio nchar(1)," 'F=Fax / T=Teléfono / E=Email / C=Correo / P=En Persona
                    oSQL = oSQL & "Centro nvarchar(15),"
                    oSQL = oSQL & "TipoPortes nchar(1)," 'P=Pagados / D=Debidos
                    oSQL = oSQL & "FormaPago nvarchar(200),"
                    oSQL = oSQL & "Observaciones nvarchar(200),"
                    oSQL = oSQL & "Reciclaje numeric(11,5),"
                    oSQL = oSQL & "Acumulado numeric(11,5),"
                    oSQL = oSQL & "TotalNeto numeric(10,2),"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Imp_Dto numeric(10,2),"
                    oSQL = oSQL & "Portes numeric(10,2),"
                    oSQL = oSQL & "Total numeric(10,2),"
                    oSQL = oSQL & "Rec nchar(1),"
                    oSQL = oSQL & "NombreCli nvarchar(50),"
                    oSQL = oSQL & "RazonCli nvarchar(50),"
                    oSQL = oSQL & "DireccionCli nvarchar(50),"
                    oSQL = oSQL & "CPCli nvarchar(15),"
                    oSQL = oSQL & "PoblacionCli nvarchar(50),"
                    oSQL = oSQL & "ProvinciaCli nvarchar(40),"
                    oSQL = oSQL & "NIFCli nvarchar(15),"
                    oSQL = oSQL & "TelefonoCli nvarchar(40),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "CABECERA_PED_CLIENTES"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Año nchar(4) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Hora nvarchar(5),"
                    oSQL = oSQL & "Situacion nchar(1)," '0=PENDIENTE / 1=SERVIDO / 2=ANULADO / 3=EN CURSO / 4=PREPARADO
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "TramitadoPor nvarchar(2),"
                    oSQL = oSQL & "MedioEnvio nchar(1)," 'F=Fax / T=Teléfono / E=Email / C=Correo / P=En Persona
                    oSQL = oSQL & "FormaPago nvarchar(2),"
                    oSQL = oSQL & "AgenciaTransporte nvarchar(4),"
                    oSQL = oSQL & "FechaEntrega numeric(8,0),"
                    oSQL = oSQL & "LugarEntrega nvarchar(50),"
                    oSQL = oSQL & "DirEntrega nvarchar(50),"
                    oSQL = oSQL & "PobEntrega nvarchar(50),"
                    oSQL = oSQL & "CPEntrega nvarchar(20),"
                    oSQL = oSQL & "ProvEntrega nvarchar(40),"
                    oSQL = oSQL & "TipoPortes nchar(1)," 'P=Pagados / D=Debidos / C=Cargo factura                                        
                    oSQL = oSQL & "Persona_Contacto nvarchar(40),"
                    oSQL = oSQL & "Su_Pedido nvarchar(40),"
                    oSQL = oSQL & "Observaciones nvarchar(200),"
                    oSQL = oSQL & "Centro nvarchar(15),"
                    oSQL = oSQL & "Fecha1Entrega numeric(8,0),"
                    oSQL = oSQL & "FechaUltEntrega numeric(8,0),"
                    oSQL = oSQL & "NombreCli nvarchar(50),"
                    oSQL = oSQL & "RazonCli nvarchar(50),"
                    oSQL = oSQL & "DireccionCli nvarchar(50),"
                    oSQL = oSQL & "CPCli nvarchar(7),"
                    oSQL = oSQL & "PoblacionCli nvarchar(50),"
                    oSQL = oSQL & "ProvinciaCli nvarchar(40),"
                    oSQL = oSQL & "NIFCli nvarchar(15),"
                    oSQL = oSQL & "TelefonoCli nvarchar(40),"
                    oSQL = oSQL & "Pais nvarchar(2),"
                    oSQL = oSQL & "UsarIvaPais bit,"
                    oSQL = oSQL & "Expidiendo nvarchar(1),"
                    oSQL = oSQL & "NReparacion nvarchar(16))"



                Case "CABECERA_PED_PROVEEDORES"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Año nchar(4) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Situacion nchar(1)," '0=Pendiente / 1=Recibido / 2=Anulado / 3=En curso
                    oSQL = oSQL & "FechaSituacion numeric(8,0),"
                    oSQL = oSQL & "Proveedor nvarchar(5),"
                    oSQL = oSQL & "TramitadoPor nvarchar(2),"
                    oSQL = oSQL & "MedioEnvio nchar(1)," 'F=Fax / T=Teléfono / E=Email / C=Correo / P=En Persona
                    oSQL = oSQL & "FormaPago nvarchar(2),"
                    oSQL = oSQL & "AgenciaTransporte nvarchar(4),"
                    oSQL = oSQL & "Urgente nchar(1),"
                    oSQL = oSQL & "FechaEntrega numeric(8,0),"
                    oSQL = oSQL & "LugarEntrega nvarchar(50),"
                    oSQL = oSQL & "DirEntrega nvarchar(50),"
                    oSQL = oSQL & "PobEntrega nvarchar(50),"
                    oSQL = oSQL & "CPEntrega nvarchar(7),"
                    oSQL = oSQL & "ProvEntrega nvarchar(40),"
                    oSQL = oSQL & "TipoPortes nchar(1)," 'P=Pagados / D=Debidos / C=Cargo factura
                    oSQL = oSQL & "Fecha1Recep numeric(8,0),"
                    oSQL = oSQL & "FechaUltRecep numeric(8,0),"
                    oSQL = oSQL & "AtencionDe nvarchar(40),"
                    oSQL = oSQL & "Observaciones nvarchar(200),"
                    oSQL = oSQL & "ObservaSituacion nvarchar(50),"
                    oSQL = oSQL & "Centro nvarchar(15),"
                    oSQL = oSQL & "Total numeric(10,2))"



                Case "CABECERA_RECEPCIONES"
                    oSQL = oSQL & "Numero nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "Proveedor nchar(5) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "RecepcionadoPor nvarchar(2),"
                    oSQL = oSQL & "Portes numeric(8,2),"
                    oSQL = oSQL & "DesOtrosCargos nvarchar(20),"
                    oSQL = oSQL & "ImpOtrosCargos numeric(8,2),"
                    oSQL = oSQL & "DtoPPago numeric(5,2),"
                    oSQL = oSQL & "TotalDocumento numeric(8,2))"



                Case "CABECERA_TRANSFORMADOS"
                    oSQL = oSQL & "NumeroTrans nvarchar(16) NOT NULL," 'Numero de Transformado (Fecha)+(Hora)+(NLinea rechazo)=YYYYMMDDHHmmss00
                    oSQL = oSQL & "Fecha numeric(8,0) NOT NULL," 'fecha gestión del rechazo
                    oSQL = oSQL & "Hora nvarchar(8) NOT NULL," 'hora gestión rechazo
                    oSQL = oSQL & "Operario nvarchar(2) NOT NULL," 'Operario TRAMITACION
                    oSQL = oSQL & "Referencia nvarchar(20)," 'producto rechazado
                    oSQL = oSQL & "Cantidad numeric(9,3)," 'cantidad rechazada
                    oSQL = oSQL & "NumeroOF nvarchar(16) NOT NULL," 'Nº de orden de fabricación del elemento rechazado (Aluminio/Carenado).
                    oSQL = oSQL & "NSerie nvarchar(15)," '- Nº de tag (aluminio) o Nº serie (Carenado)                    
                    oSQL = oSQL & "FechaTrans numeric(8,0)," 'fecha transformacion
                    oSQL = oSQL & "HoraTrans nvarchar(8)," 'hora transformacion
                    oSQL = oSQL & "OperarioTrans nvarchar(2)," 'Operario Transformacion
                    oSQL = oSQL & "Almacen char(2))" 'almacen



                Case "CARENADOS"
                    oSQL = oSQL & "NSerie nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "NumeroOF nvarchar(29) NOT NULL,"
                    oSQL = oSQL & "FechaFabricacion numeric(8,0) NOT NULL,"
                    oSQL = oSQL & "HoraFabricacion nvarchar(8),"
                    oSQL = oSQL & "Operario nchar(2),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "NPedido nvarchar(13),"
                    oSQL = oSQL & "LPedido numeric(8,0),"
                    oSQL = oSQL & "NDocumento nvarchar(14)," '[año][Tipo][serie][numero]
                    oSQL = oSQL & "LDocumento numeric(8,0),"
                    oSQL = oSQL & "OperarioExp nvarchar(2),"
                    oSQL = oSQL & "Palet numeric(2,0))"



                Case "CERTIFICADOS"
                    oSQL = oSQL & "Nombre nvarchar(200) NOT NULL,"
                    oSQL = oSQL & "Clave nchar(200),"
                    oSQL = oSQL & "Validacion nchar(200),"
                    oSQL = oSQL & "Visualizacion nchar(200))"



                Case "CLIENTES"
                    '---- Datos de cliente -------------------------------------------------------------------------
                    oSQL = oSQL & "Codigo nchar(5) NOT NULL,"
                    oSQL = oSQL & "NombreComercial nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(15),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "Pais nvarchar(10),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Fax nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "Web nvarchar(50),"
                    oSQL = oSQL & "CodProveedor nvarchar(10),"
                    oSQL = oSQL & "Zona nvarchar(3),"
                    oSQL = oSQL & "Sector nvarchar(2),"
                    oSQL = oSQL & "ClientePrecios nvarchar(5),"
                    '----------------------------------------------------------------------------------------------
                    '---- Datos de Facturación --------------------------------------------------------------------
                    oSQL = oSQL & "Vendedor nvarchar(2),"
                    oSQL = oSQL & "FacturarA nvarchar(5),"
                    oSQL = oSQL & "Tarifa nvarchar(2),"
                    oSQL = oSQL & "RecEq nchar(1)," '(S/N)                    
                    oSQL = oSQL & "Dto numeric(5,2)," '%
                    oSQL = oSQL & "Portes numeric(8,2),"
                    oSQL = oSQL & "CopiasAlb numeric(1,0),"
                    oSQL = oSQL & "CopiasFac numeric(1,0),"
                    oSQL = oSQL & "AgruparRecibos nchar(1)," '(S/N)
                    oSQL = oSQL & "FacturaAlb nchar(1)," '(S/N)
                    oSQL = oSQL & "PedirDatosAlb nchar(1)," '(S/N)
                    oSQL = oSQL & "TipoFacturacion nchar(1)," '(D=Diaria / S=Semanal / Q=Quincenal / M=Mensual)
                    oSQL = oSQL & "FraIvaPais Bit," '(D=Diaria / S=Semanal / Q=Quincenal / M=Mensual)
                    '----------------------------------------------------------------------------------------------
                    '---- Datos de Pago ----------------------------------------------------------------------------
                    oSQL = oSQL & "FormaPago nvarchar(2),"
                    oSQL = oSQL & "Dia1Pago numeric(2,0),"
                    oSQL = oSQL & "Dia2Pago numeric(2,0),"
                    oSQL = oSQL & "Dia3Pago numeric(2,0),"
                    oSQL = oSQL & "Banco nvarchar(50),"
                    oSQL = oSQL & "Agencia nvarchar(50),"
                    oSQL = oSQL & "IBAN nvarchar(4),"
                    oSQL = oSQL & "Entidad nvarchar(4),"
                    oSQL = oSQL & "Oficina nvarchar(4),"
                    oSQL = oSQL & "DC nvarchar(2),"
                    oSQL = oSQL & "NCuenta nvarchar(30),"
                    oSQL = oSQL & "BIC nvarchar(11),"
                    oSQL = oSQL & "TextoMoneda nvarchar(15)," 'Texto moneda
                    '----------------------------------------------------------------------------------------------
                    '---- Riesgo Cliente --------------------------------------------------------------------------
                    oSQL = oSQL & "ClienteClasificado nchar(1)," '(S/N)
                    oSQL = oSQL & "Compañia nvarchar(2),"
                    oSQL = oSQL & "NumCESCE nvarchar(5),"
                    oSQL = oSQL & "FechaIniRiesgo numeric(8,0),"
                    oSQL = oSQL & "FechaFinRiesgo numeric(8,0),"
                    oSQL = oSQL & "ImporteRiesgo numeric(8,2),"
                    oSQL = oSQL & "DocRiesgo numeric(2,0),"
                    oSQL = oSQL & "CompañiaAd nvarchar(2),"
                    oSQL = oSQL & "FechaIniRiesgoAd numeric(8,0),"
                    oSQL = oSQL & "FechaFinRiesgoAd numeric(8,0),"
                    oSQL = oSQL & "ImporteRiesgoAd numeric(8,2),"
                    oSQL = oSQL & "DocRiesgoAd numeric(2,0),"
                    '----------------------------------------------------------------------------------------------
                    '---- Factura Electronica ---------------------------------------------------------------------
                    oSQL = oSQL & "Persona nchar(1)," '(J=Juridica / F=Fisica)
                    oSQL = oSQL & "TipoResidencia nvarchar(1)," '(R=Residente / E=Extranjero / U=Residente U.E.)
                    '----------------------------------------------------------------------------------------------
                    oSQL = oSQL & "NoVender nchar(1)," '(S/N)
                    oSQL = oSQL & "ConsultarVender nchar(1)," '(S/N)
                    oSQL = oSQL & "Facturas_Email Bit,"
                    oSQL = oSQL & "Impr_Escan Bit,"
                    oSQL = oSQL & "Ref_Propia Bit,"
                    oSQL = oSQL & "Plataforma Bit,"
                    oSQL = oSQL & "Inactivo nchar(1)," 'solo se usa para Archivo documental nuevo (01/04/2020)
                    oSQL = oSQL & "ExentoReciclaje Bit,"
                    oSQL = oSQL & "CtaContable nvarchar(12),"
                    oSQL = oSQL & "TipoCuenta nvarchar(1)," '"" / I=Intracomunitaria / E=Extracomunitaria
                    oSQL = oSQL & "Notas nvarchar(Max),"
                    oSQL = oSQL & "Avisos nvarchar(Max))"



                Case "CERTIFICADOS_IIS"
                    oSQL = oSQL & "Codigo nchar(1) NOT NULL,"
                    oSQL = oSQL & "Version nvarchar(4),"
                    oSQL = oSQL & "Wsdl_Emitidas nvarchar(255),"
                    oSQL = oSQL & "Wsdl_Recibidas nvarchar(255),"
                    oSQL = oSQL & "Wsdl_Rec_Intracomunitarias nvarchar(255),"
                    oSQL = oSQL & "Wsdl_Inversión nvarchar(255),"
                    oSQL = oSQL & "Certificado nvarchar(255),"
                    oSQL = oSQL & "Almacen nvarchar(1))"



                Case "CLIENTES_99999"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "Telefono nvarchar(40))"



                Case "COMPAÑIAS_RIESGO"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "CONCEPTOS_RECHAZOS"
                    oSQL = oSQL & "Codigo nvarchar(10) NOT NULL,"
                    oSQL = oSQL & "Descripcion nvarchar(50))"



                Case "CONCEPTOS_REPARACIONES"
                    oSQL = oSQL & "Codigo nvarchar(10) NOT NULL,"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Recepcion bit,"
                    oSQL = oSQL & "Reparacion bit,"
                    oSQL = oSQL & "CBarras nvarchar(20))"



                Case "CONFIG_BUSQUEDAS"
                    oSQL = oSQL & "Usuario nchar(2) NOT NULL,"
                    oSQL = oSQL & "Tabla nvarchar(30),"
                    oSQL = oSQL & "Campo nvarchar(30))"



                Case "CONFIG_GRID"
                    oSQL = oSQL & "Usuario nchar(2) NOT NULL,"
                    oSQL = oSQL & "CapturaGrid char(1),"
                    oSQL = oSQL & "BCCabecera numeric(18,0),"
                    oSQL = oSQL & "FCCabecera numeric(18,0),"
                    oSQL = oSQL & "BCColFija numeric(18,0),"
                    oSQL = oSQL & "FCColFija numeric(18,0),"
                    oSQL = oSQL & "BCLinPar numeric(18,0),"
                    oSQL = oSQL & "BCLinImpar numeric(18,0),"
                    oSQL = oSQL & "FCGrid numeric(18,0),"
                    oSQL = oSQL & "BCCaptGrid numeric(18,0),"
                    oSQL = oSQL & "FCCaptGrid numeric(18,0))"



                Case "CONFIG_IMPRESORAS"
                    oSQL = oSQL & "Indice nchar(4) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Opciones nvarchar(50),"
                    oSQL = oSQL & "Impresora nvarchar(50),"
                    oSQL = oSQL & "Confirmar char(1),"
                    oSQL = oSQL & "Margen int NOT NULL,"
                    oSQL = oSQL & "Usuario char(2))"



                Case "CONFIG_INFORMES"
                    oSQL = oSQL & "Usuario nchar(2) NOT NULL,"
                    oSQL = oSQL & "Letra nvarchar(40),"
                    oSQL = oSQL & "Negrita char(1),"
                    oSQL = oSQL & "Italica char(1),"
                    oSQL = oSQL & "ColorFondoPantalla nvarchar(15),"
                    oSQL = oSQL & "ColorPautado nvarchar(15),"
                    oSQL = oSQL & "TipoCabecera nvarchar(20),"
                    oSQL = oSQL & "TipoDetalle nvarchar(20),"
                    oSQL = oSQL & "ColorearCabecera char(1))"



                Case "CONFIG_LISTADOR"
                    oSQL = oSQL & "TablaMaestro nvarchar(30),"
                    oSQL = oSQL & "NombreCampo nvarchar(30),"
                    oSQL = oSQL & "TablaSubMaestro nvarchar(30),"
                    oSQL = oSQL & "CampoCodigoSubMaestro nvarchar(30))"



                Case "CONTACTOS_CLIENTES"
                    oSQL = oSQL & "Cliente nchar(5) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(40),"
                    oSQL = oSQL & "Cargo nvarchar(40),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "Ftra_Email Bit,"
                    oSQL = oSQL & "Observaciones nvarchar(Max))"



                Case "CONTACTOS_PROVEEDORES"
                    oSQL = oSQL & "Proveedor nchar(5) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(40),"
                    oSQL = oSQL & "Cargo nvarchar(40),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "Observaciones nvarchar(Max))"



                Case "COMPRAS_ARTICULOS_PROVEEDORES"
                    oSQL = oSQL & "Codigo char(5) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Familia nvarchar(10),"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Unidades_Reg numeric(14, 5),"
                    oSQL = oSQL & "Unidades_Cto numeric(14, 5),"
                    oSQL = oSQL & "Costo numeric(14, 5))"



                Case "COMPRAS_PROVEEDORES"
                    oSQL = oSQL & "Codigo char(5) NOT NULL,"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Costo numeric(14, 5))"



                Case "COBROS"
                    oSQL = oSQL & "Tipo char(1) NOT NULL,"
                    oSQL = oSQL & "Año nvarchar(4),"
                    oSQL = oSQL & "Tipo_Ftra nvarchar(1),"
                    oSQL = oSQL & "Serie nvarchar(3),"
                    oSQL = oSQL & "Letra_Serie nvarchar(4),"
                    oSQL = oSQL & "Numero_Factura nvarchar(6),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "Fecha_Cobro numeric(8, 0),"
                    oSQL = oSQL & "Importe_Cobro numeric(14, 4),"
                    oSQL = oSQL & "Liquidar_Ftra bit,"
                    oSQL = oSQL & "Tipo_Cobro nvarchar(1),"
                    oSQL = oSQL & "Observaciones nvarchar(25),"
                    oSQL = oSQL & "Extension_Giro nvarchar(2),"
                    oSQL = oSQL & "Cobro_Remesa bit,"
                    oSQL = oSQL & "Contabilizado bit)"



                Case "CONFIGURACION_PASE_SICONTA"
                    oSQL = oSQL & "Codigo nchar(1) NOT NULL,"
                    oSQL = oSQL & "Concepto_Facturas nvarchar(50),"
                    oSQL = oSQL & "Concepto_Abonos nvarchar(50),"
                    oSQL = oSQL & "Concepto_Tickets nvarchar(50),"
                    oSQL = oSQL & "Concepto_Tickets_Abono nvarchar(50),"
                    oSQL = oSQL & "Concepto_Caja nvarchar(50),"
                    oSQL = oSQL & "Concepto_Remesas nvarchar(50),"
                    oSQL = oSQL & "Concepto_Retenciones nvarchar(50),"
                    oSQL = oSQL & "Concepto_Pagares nvarchar(50),"
                    oSQL = oSQL & "Cta_Ventas nvarchar(20),"
                    oSQL = oSQL & "Cta_Dtos_Ventas nvarchar(20),"
                    oSQL = oSQL & "Cta_Abonos nvarchar(20),"
                    oSQL = oSQL & "Cta_Iva_Repercutido nvarchar(20),"
                    oSQL = oSQL & "Cta_Portes nvarchar(20),"
                    oSQL = oSQL & "Cta_Rec_Equivalencia nvarchar(20),"
                    oSQL = oSQL & "Cta_Retenciones nvarchar(20),"
                    oSQL = oSQL & "Cta_Residuos nvarchar(20),"
                    oSQL = oSQL & "Cta_Caja nvarchar(20),"
                    oSQL = oSQL & "Tipo_Iva_1 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva1 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva1 numeric(5,2),"
                    oSQL = oSQL & "Tipo_Iva_2 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva2 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva2 numeric(5,2),"
                    oSQL = oSQL & "Tipo_Iva_3 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva3 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva3 numeric(5,2),"
                    oSQL = oSQL & "Tipo_Iva_4 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva4 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva4 numeric(5,2),"
                    oSQL = oSQL & "Tipo_Iva_5 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva5 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva5 numeric(5,2),"
                    oSQL = oSQL & "Tipo_Iva_6 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva6 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva6 numeric(5,2),"
                    oSQL = oSQL & "Tipo_Iva_7 nvarchar(2),"
                    oSQL = oSQL & "Porce_Iva7 numeric(5,2),"
                    oSQL = oSQL & "Reca_Iva7 numeric(5,2))"



                Case "CONTACTOS_REPARACIONES"
                    oSQL = oSQL & "Numero_Reparacion nvarchar(16) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Hora nvarchar(5),"
                    oSQL = oSQL & "Operario nvarchar(2),"
                    oSQL = oSQL & "Notas nvarchar(100))"



                Case "CONTADOR_NSERIE"
                    oSQL = oSQL & "Tipo nchar(4) NOT NULL,"
                    oSQL = oSQL & "AñoSemanaDia nchar(7),"
                    oSQL = oSQL & "Contador nchar(4) NOT NULL)"



                Case "DEBITOS"
                    oSQL = oSQL & "Tipo_Doc nchar(1) NOT NULL,"
                    oSQL = oSQL & "Año nchar(4),"
                    oSQL = oSQL & "Serie char(3),"
                    oSQL = oSQL & "Letra_Serie char(1),"
                    oSQL = oSQL & "Numero_Ftra nvarchar(6),"
                    oSQL = oSQL & "Fecha_Ftra numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "Importe_Ftra numeric(14,4),"
                    oSQL = oSQL & "Importe_Cobrado numeric(14,4),"
                    oSQL = oSQL & "Cobrado Bit)"



                Case "DESTINO_PEDIDOS"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Año nchar(4) NOT NULL,"
                    oSQL = oSQL & "Linea_Pedido numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "Numero_Oferta nvarchar(6),"
                    oSQL = oSQL & "Serie_Oferta nvarchar(3),"
                    oSQL = oSQL & "Sufijo_Oferta nvarchar(2),"
                    oSQL = oSQL & "Pedido_Cliente nvarchar(15),"
                    oSQL = oSQL & "Cantidad numeric(10,2))"



                Case "DETALLE_ALBARANES"
                    oSQL = oSQL & "TipoDoc nchar(1) NOT NULL,"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "LetraSerie nvarchar(1),"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Linea numeric(8,0),"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "Precio numeric(13,5),"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "NetoUnitario numeric(13,5),"
                    oSQL = oSQL & "TotalLinea numeric(13,5),"
                    oSQL = oSQL & "IVA numeric(5,2),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Etiqueta numeric(3,0),"
                    oSQL = oSQL & "Impo_Recicla numeric(8,3),"
                    oSQL = oSQL & "Impo_Acumula numeric(8,3),"
                    oSQL = oSQL & "Escandallo bit,"
                    oSQL = oSQL & "Trazabilidad bit,"
                    oSQL = oSQL & "Lote nvarchar(20),"
                    oSQL = oSQL & "FechaCaducidad numeric(8,0),"
                    oSQL = oSQL & "AnoPedido nvarchar(4),"
                    oSQL = oSQL & "NumPedido nvarchar(10)," 'serie-numero
                    oSQL = oSQL & "LineaPedido numeric(8,0),"
                    oSQL = oSQL & "NReparacion nvarchar(16),"
                    oSQL = oSQL & "Numero_Interno nvarchar(10),"
                    oSQL = oSQL & "AlmacenDeposito nvarchar(2))"



                Case "DETALLE_PED_CLIENTES"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Año nchar(4) NOT NULL,"
                    oSQL = oSQL & "Linea numeric(8,0),"
                    oSQL = oSQL & "Situacion nchar(1)," '0=PENDIENTE / 1=SERVIDO / 2=ANULADO / 3=EN CURSO / 4=PREPARADO
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "Precio numeric(11,5),"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "TotalLinea numeric(11,5),"
                    oSQL = oSQL & "UniEntre numeric(9,3),"
                    oSQL = oSQL & "Fecha1Entre numeric(8,0),"
                    oSQL = oSQL & "FechaUltEntre numeric(8,0),"
                    oSQL = oSQL & "CantPrep numeric(9,3),"
                    oSQL = oSQL & "Cliente nchar(5),"
                    oSQL = oSQL & "NReparacion nvarchar(16),"
                    oSQL = oSQL & "PIVA numeric(5,2),"
                    oSQL = oSQL & "PRec numeric(5,2))"



                Case "DETALLE_OFERTAS"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Sufijo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Linea numeric(8,0),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "C_V char(1),"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "Precio numeric(12,5),"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "Importe numeric(12,5),"
                    oSQL = oSQL & "ImpoLinea numeric(12,5),"
                    oSQL = oSQL & "Aceptado Bit,"
                    oSQL = oSQL & "Iva numeric(5,2),"
                    oSQL = oSQL & "Etiqueta numeric(4,0))"



                Case "DETALLE_PED_PROVEEDORES"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Año nchar(4) NOT NULL,"
                    oSQL = oSQL & "Linea numeric(8,0),"
                    oSQL = oSQL & "Situacion nchar(1)," '0=Pendiente de Recibir / 1=Recibida / 2=Anulada                    
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "Precio numeric(11,5),"
                    oSQL = oSQL & "Dto1 numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "Dto4 numeric(5,2),"
                    oSQL = oSQL & "NetoUnitario numeric(11,5),"
                    oSQL = oSQL & "TotalLinea numeric(11,5),"
                    oSQL = oSQL & "FechaEntrega numeric(8,0),"
                    oSQL = oSQL & "UniRecep numeric(9,3),"
                    oSQL = oSQL & "Fecha1Recep numeric(8,0),"
                    oSQL = oSQL & "FechaUltRecep numeric(8,0),"
                    oSQL = oSQL & "Proveedor nchar(5),"
                    oSQL = oSQL & "RefProveedor nvarchar(20),"
                    oSQL = oSQL & "Vendedor nvarchar(2),"
                    oSQL = oSQL & "Oferta char(1))"



                Case "DETALLE_RECEPCIONES"
                    oSQL = oSQL & "Numero nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "Proveedor nchar(5) NOT NULL,"
                    oSQL = oSQL & "Linea numeric(8,0)," 'Línea del documento
                    oSQL = oSQL & "TipoDocu nchar(1)," 'C=Compra / R=Recepción Pedido
                    oSQL = oSQL & "AnoPedido nvarchar(4)," 'Año Pedido / Tipo Movimiento (10/20/30/40)
                    oSQL = oSQL & "NumPedido nvarchar(10)," 'Nº del pedido (serie/numero)
                    oSQL = oSQL & "LineaPedido numeric(8,0)," 'Línea del Pedido
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "Precio numeric(11,6),"
                    oSQL = oSQL & "Dto1 numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "Dto4 numeric(5,2),"
                    oSQL = oSQL & "NetoUnitario numeric(11,6),"
                    oSQL = oSQL & "ImporteLinea numeric(15,6),"
                    oSQL = oSQL & "Trazabilidad nchar(1)," 'S/N
                    oSQL = oSQL & "Lote nvarchar(20),"
                    oSQL = oSQL & "FechaCad numeric(8,0),"
                    oSQL = oSQL & "Almacen nchar(2),"
                    oSQL = oSQL & "PrecioActualizado nchar(1)," 'S/N
                    oSQL = oSQL & "FechaRecep numeric(8,0),"
                    oSQL = oSQL & "PorcenAplicado numeric(5,2)," '% aplicado
                    oSQL = oSQL & "PVP numeric(11,5),"
                    oSQL = oSQL & "Cerrado bit)"'linea cerrada (no se va a recibir más mercancia)



                Case "DETALLE_TRANSFORMADOS"
                    oSQL = oSQL & "NumeroTrans nvarchar(16) NOT NULL," 'Numero de Transformado (Fecha)+(Hora)+(NLinea rechazo)=YYYYMMDDHHmmss00
                    oSQL = oSQL & "Fecha numeric(8,0))" 'fecha
                    oSQL = oSQL & "Hora numeric(9,3))" 'hora (HH:mm:ss)
                    oSQL = oSQL & "RefNueva nvarchar(20)," 'Referencia nueva
                    oSQL = oSQL & "CantNueva numeric(9,3)," 'cantidad nueva
                    oSQL = oSQL & "Almacen char(2))"'almacen



                Case "DEVOLUCIONES_PROVEEDOR"
                    oSQL = oSQL & "NumeroDev nvarchar(16) NOT NULL," 'Numero de devolucion (Fecha)+(Hora)+(NLinea rechazo)=YYYYMMDDHHmmss00
                    oSQL = oSQL & "Fecha numeric(8,0) NOT NULL," 'fecha gestión del rechazo
                    oSQL = oSQL & "Hora nvarchar(8) NOT NULL," 'hora gestión rechazo
                    oSQL = oSQL & "Operario nvarchar(2) NOT NULL," 'Operario gestion rechazo
                    oSQL = oSQL & "Referencia nvarchar(20)," 'producto rechazado
                    oSQL = oSQL & "Cantidad numeric(9,3)," 'cantidad rechazada
                    oSQL = oSQL & "NumeroOF nvarchar(16) NOT NULL," 'Nº de orden de fabricación del elemento rechazado (Aluminio/Carenado).
                    oSQL = oSQL & "NSerie nvarchar(15)," '- Nº de tag (aluminio) o Nº serie (Carenado)                    
                    oSQL = oSQL & "FechaDev numeric(8,0)," 'fecha devolucion
                    oSQL = oSQL & "HoraDev nvarchar(8)," 'hora devolución
                    oSQL = oSQL & "OperarioDev nvarchar(2)," 'Operario devolucion
                    oSQL = oSQL & "Proveedor nvarchar(5)," 'Proveedor
                    oSQL = oSQL & "Almacen char(2))" 'almacen



                Case "DIRECCIONES"
                    oSQL = oSQL & "Codigo nchar(5) NOT NULL,"
                    oSQL = oSQL & "Tipo char(1) NOT NULL," 'A=Albaranes / F=Facturas / R=Recibos / O=Otras
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "Pais nvarchar(10),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Fax nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50))"



                Case "DIRECIONES_EMPRESA"
                    oSQL = oSQL & "Nombre nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "Nombre_Empresa nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "C_Postal nvarchar(8),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(50),"
                    oSQL = oSQL & "Telefono nvarchar(50),"
                    oSQL = oSQL & "Fax nvarchar(50))"



                Case "DIRECIONES_FACE"
                    oSQL = oSQL & "Tipo char(1) NOT NULL,"
                    oSQL = oSQL & "Codigo nvarchar(9),"
                    oSQL = oSQL & "Direccion nvarchar(100),"
                    oSQL = oSQL & "C_Postal nvarchar(8),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(50),"
                    oSQL = oSQL & "Pais nvarchar(3),"
                    oSQL = oSQL & "Nombre_Responsable nvarchar(50),"
                    oSQL = oSQL & "Apellido1_Responsable nvarchar(50),"
                    oSQL = oSQL & "Apellido2_Responsable nvarchar(50),"
                    oSQL = oSQL & "Telefono_Contacto nvarchar(15),"
                    oSQL = oSQL & "Fax_Contacto nvarchar(15),"
                    oSQL = oSQL & "Web_Contacto nvarchar(60),"
                    oSQL = oSQL & "Email_Contacto nvarchar(60),"
                    oSQL = oSQL & "Persona_Contacto nvarchar(50),"
                    oSQL = oSQL & "Cno_Cne_Contacto nvarchar(5),"
                    oSQL = oSQL & "Poblacion_Ine nvarchar(9),"
                    oSQL = oSQL & "Otros_Datos nvarchar(60),"
                    oSQL = oSQL & "Gnl_Fisico nvarchar(14),"
                    oSQL = oSQL & "Punto_Log_Oper nvarchar(14))"



                Case "DTOS_CANTIDAD"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "HastaCantidad numeric(9,3),"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Precio numeric(8,2))"



                Case "DTOS_CLIENTE_ARTICULO"
                    oSQL = oSQL & "Cliente nchar(5) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "Precio numeric(11,5))"



                Case "DTOS_FAMILIA_CLIENTE"
                    oSQL = oSQL & "Cliente nchar(5) NOT NULL,"
                    oSQL = oSQL & "Proveedor nchar(5) NOT NULL,"
                    oSQL = oSQL & "Familia nvarchar(10) NOT NULL,"
                    oSQL = oSQL & "Dto numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "Precio numeric(11,5))"



                Case "EMAILS_ENVIADOS"
                    oSQL = oSQL & "Tipo nvarchar(2) NOT NULL,"
                    oSQL = oSQL & "FechaEnvio numeric(8,0),"
                    oSQL = oSQL & "HoraEnvio nvarchar(8),"
                    oSQL = oSQL & "NumeroDocumento nvarchar(15),"
                    oSQL = oSQL & "Destino nvarchar(5),"
                    oSQL = oSQL & "Para nvarchar(100),"
                    oSQL = oSQL & "CC nvarchar(100),"
                    oSQL = oSQL & "CCO nvarchar(100),"
                    oSQL = oSQL & "Usuario nvarchar(2))"



                Case "EMISORES"
                    oSQL = oSQL & "NSerie nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "NSerie_Carenado nvarchar(15),"
                    oSQL = oSQL & "NumeroOF nvarchar(29),"
                    oSQL = oSQL & "Fecha_Fab numeric(8,0),"
                    oSQL = oSQL & "Hora_Fab nvarchar(5),"
                    oSQL = oSQL & "OperarioAlu nvarchar(2),"
                    oSQL = oSQL & "OperarioAli nvarchar(2),"
                    oSQL = oSQL & "OperarioLle nvarchar(2),"
                    oSQL = oSQL & "OperarioTes nvarchar(2),"
                    oSQL = oSQL & "OperarioEmb nvarchar(2),"
                    oSQL = oSQL & "NPedido nvarchar(13),"
                    oSQL = oSQL & "LPedido numeric(8,0),"
                    oSQL = oSQL & "NDocumento nvarchar(14)," '[año][Tipo][serie][numero]
                    oSQL = oSQL & "LDocumento numeric(8,0),"
                    oSQL = oSQL & "OperarioExp nvarchar(2),"
                    oSQL = oSQL & "Palet numeric(2,0),"
                    oSQL = oSQL & "Rechazado bit,"
                    oSQL = oSQL & "NumeroOF_Aluminio nvarchar(16))"



                Case "EMPRESAS"
                    oSQL = oSQL & "Codigo nchar(4) NOT NULL,"
                    oSQL = oSQL & "NombreComercial nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "Poblacion nvarchar(40),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "Telefono nvarchar(15),"
                    oSQL = oSQL & "Fax nvarchar(15),"
                    oSQL = oSQL & "ClaveAcceso nvarchar(100),"
                    oSQL = oSQL & "EjercicioActual nchar(4),"
                    oSQL = oSQL & "Codigo_SiConta nchar(4),"

                    '============================================================================
                    'Configuraciones
                    '============================================================================
                    '---- Configuración decimales ----------------------------
                    oSQL = oSQL & "DecCosto numeric(1,0) NOT NULL,"
                    oSQL = oSQL & "DecVenta numeric(1,0) NOT NULL,"
                    oSQL = oSQL & "DecTotLinVenta numeric(1,0) NOT NULL,"
                    oSQL = oSQL & "DecUnidades numeric(1,0) NOT NULL,"
                    '---------------------------------------------------------

                    oSQL = oSQL & "Vencimientos nchar(1)," 'D=Dias / M=Meses

                    '---- Configuraciones para ofertas -----------------------
                    oSQL = oSQL & "PlazoEntrega nvarchar(50),"
                    oSQL = oSQL & "PlazoValidez nvarchar(50),"
                    '---------------------------------------------------------

                    '---- Otras configuraciones ------------------------------
                    oSQL = oSQL & "Tickets nchar(1)," 'Imprimir tickets (S/N)
                    oSQL = oSQL & "AlbaranA5 nchar(1)," 'Imprimir albaran en formato A5 (S/N)
                    oSQL = oSQL & "FacturaA5 nchar(1)," 'Imprimir factura de contado en A5 (S/N)
                    oSQL = oSQL & "CargosLineasCompra nchar(1)," 'Repartir Portes, Cargos, Dto.P.Pago proporcionalmente en cada línea de compra
                    oSQL = oSQL & "UltimosPreciosVenta numeric(1,0)," 'Nº de últimos precios de venta a mostrar                    
                    oSQL = oSQL & "RutaArchivoDoc nvarchar(100)," 'Ruta Archivo documental
                    oSQL = oSQL & "PdfPedProveedores bit," 'Archivo documental proveedores
                    oSQL = oSQL & "PdfPedClientes bit," 'Archivo documental clientes
                    oSQL = oSQL & "PdfFacturas bit," 'Archivo documental facturas
                    oSQL = oSQL & "Digitos_Referencia char(2),"   'Dogitos Referencia
                    oSQL = oSQL & "Minimo_Facturar numeric(10,2)," 'Minimo Facturar
                    oSQL = oSQL & "SerieReparaciones nvarchar(3)," 'serie para reparaciones
                    oSQL = oSQL & "SistemaFiscalInternacional bit," 'Sistema fiscal internacional
                    '---------------------------------------------------------
                    '============================================================================

                    '============================================================================
                    'Configuraciones para envios de correos
                    '============================================================================
                    oSQL = oSQL & "ServidorSMTP nvarchar(50),"
                    oSQL = oSQL & "ConexionSSL char(1)," '(S/N)
                    oSQL = oSQL & "PuertoSMTP nvarchar(5),"
                    oSQL = oSQL & "EmailGeneral nvarchar(50),"
                    oSQL = oSQL & "UsuarioEmailGeneral nvarchar(50),"
                    oSQL = oSQL & "PassEmailGeneral nvarchar(100),"

                    '(Ofertas a Clientes)
                    oSQL = oSQL & "OferNAsunto nchar(1),"
                    oSQL = oSQL & "OferCC nvarchar(50),"
                    oSQL = oSQL & "OferCCO nvarchar(50),"
                    oSQL = oSQL & "OferAsunto nvarchar(50),"
                    oSQL = oSQL & "OferMensaje nvarchar(Max),"

                    '(Pedidos a Proveedores)
                    oSQL = oSQL & "PProNAsunto nchar(1),"
                    oSQL = oSQL & "PProCC nvarchar(50),"
                    oSQL = oSQL & "PProCCO nvarchar(50),"
                    oSQL = oSQL & "PProAsunto nvarchar(50),"
                    oSQL = oSQL & "PProMensaje nvarchar(Max),"

                    '(Albaranes)
                    oSQL = oSQL & "AlbNAsunto nchar(1),"
                    oSQL = oSQL & "AlbCC nvarchar(50),"
                    oSQL = oSQL & "AlbCCO nvarchar(50),"
                    oSQL = oSQL & "AlbAsunto nvarchar(50),"
                    oSQL = oSQL & "AlbMensaje nvarchar(Max),"

                    '(Facturas)
                    oSQL = oSQL & "FacNAsunto nchar(1),"
                    oSQL = oSQL & "FacCC nvarchar(50),"
                    oSQL = oSQL & "FacCCO nvarchar(50),"
                    oSQL = oSQL & "FacAsunto nvarchar(50),"
                    oSQL = oSQL & "FacMensaje nvarchar(Max),"
                    '============================================================================

                    oSQL = oSQL & "UltimosPrecios numeric(1,0),"
                    oSQL = oSQL & "Acuse_Recibo Bit,"
                    oSQL = oSQL & "Impr_Ftra_Email Bit,"
                    oSQL = oSQL & "ClaveConfig nvarchar(10),"
                    oSQL = oSQL & "ClaveApagado nvarchar(10),"
                    oSQL = oSQL & "LogoMenu nvarchar(50),"
                    oSQL = oSQL & "LogoInformes nvarchar(50))"



                Case "ESCANDALLO_ARTICULOS"
                    oSQL = oSQL & "Fecha numeric(8,0) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "RefEscandallo nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Costo numeric(15,5),"
                    oSQL = oSQL & "Venta numeric(15,5),"
                    oSQL = oSQL & "Orden numeric(6,0),"
                    oSQL = oSQL & "Fabricado bit)" 'indica si ya fue enviado a fabricación alguna vez (para no permitir modificar el escandallo).



                Case "ESCANDALLO_OF"
                    oSQL = oSQL & "NumeroOF nvarchar(16) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "CantidadUnidad numeric(9,3),"
                    oSQL = oSQL & "Tipo nvarchar(1)," 'O=Opcional / A=Adicional / ""=Vacio
                    oSQL = oSQL & "ModeloEsc nvarchar(10)," 'Modelo escandallo
                    oSQL = oSQL & "Costo numeric(15,5))" 'Costo total



                Case "ESCANDALLO_VENTA"
                    oSQL = oSQL & "TipoDoc nchar(1) NOT NULL,"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "LineaDoc numeric(8,0),"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "RefEscandallo nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Almacen nchar(2) NOT NULL,"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "UnidadesDesc numeric(9,3))"



                Case "FACTURAS_AEAT"
                    oSQL = oSQL & "Tipo_Ftra nchar(2) NOT NULL,"
                    oSQL = oSQL & "Numero_ftra nvarchar(20),"
                    oSQL = oSQL & "Fecha_Ftra numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(12),"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Enviada Bit,"
                    oSQL = oSQL & "Fecha_Envio numeric(8,0),"
                    oSQL = oSQL & "Hora_Envio nvarchar(5),"
                    oSQL = oSQL & "Aceptada Bit,"
                    oSQL = oSQL & "Fecha_Aceptada numeric(8,0),"
                    oSQL = oSQL & "Hora_Aceptada nvarchar(5),"
                    oSQL = oSQL & "Documento_Rectificativa nvarchar(20),"
                    oSQL = oSQL & "Fecha_Rectificativa numeric(8,0),"
                    oSQL = oSQL & "Base_Rectificativa numeric(15,4),"
                    oSQL = oSQL & "Cuota_Rectificativa numeric(15,4),"
                    oSQL = oSQL & "Recargo_Rectificativa numeric(15,4),"
                    oSQL = oSQL & "Extension_Fichero nvarchar(4))"



                Case "FAMILIAS"
                    oSQL = oSQL & "Codigo nvarchar(10) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Proveedor nvarchar(5),"
                    oSQL = oSQL & "Porce numeric(4,2),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "FACE"
                    oSQL = oSQL & "Unidad_Tramitacion nchar(9) NOT NULL,"
                    oSQL = oSQL & "Organo_Gestor nvarchar(9),"
                    oSQL = oSQL & "Oficina_Contable nvarchar(9),"
                    oSQL = oSQL & "Descripcion_Unidad nvarchar(100),"
                    oSQL = oSQL & "Descripcion_Organo nvarchar(100),"
                    oSQL = oSQL & "Descripcion_Oficina nvarchar(100),"
                    oSQL = oSQL & "Extension_Fichero nvarchar(4))"



                Case "FORMAS_PAGO"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Vto1 numeric(3,0),"
                    oSQL = oSQL & "Vto2 numeric(3,0),"
                    oSQL = oSQL & "Vto3 numeric(3,0),"
                    oSQL = oSQL & "Vto4 numeric(3,0),"
                    oSQL = oSQL & "Vto5 numeric(3,0),"
                    oSQL = oSQL & "Vto6 numeric(3,0),"
                    oSQL = oSQL & "Vto7 numeric(3,0),"
                    oSQL = oSQL & "Vto8 numeric(3,0),"
                    oSQL = oSQL & "Vto9 numeric(3,0),"
                    oSQL = oSQL & "Vto10 numeric(3,0),"
                    oSQL = oSQL & "Vto11 numeric(3,0),"
                    oSQL = oSQL & "Vto12 numeric(3,0),"
                    oSQL = oSQL & "Remesable nchar(1),"
                    oSQL = oSQL & "ImprimirRecibo nchar(1),"
                    oSQL = oSQL & "TipoPago nvarchar(2),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "IDENTIFICACION_ALUMINIO"
                    oSQL = oSQL & "NTag nchar(4) NOT NULL,"
                    oSQL = oSQL & "Estado nvarchar(1),"
                    oSQL = oSQL & "AñoOF_Aluminio nvarchar(4)," 'Año OF de aluminio   
                    oSQL = oSQL & "NumeroOF_Aluminio nvarchar(16)," 'Numero de OF de aluminio
                    oSQL = oSQL & "RefAluminio nvarchar(20)," 'Ref.Aluminio                    
                    oSQL = oSQL & "FechaHoraAli nvarchar(14)," 'Fecha+Hora de alimentacion
                    oSQL = oSQL & "AñoOF nvarchar(4)," 'Año OF   
                    oSQL = oSQL & "NumeroOF nvarchar(16)," 'Numero de OF
                    oSQL = oSQL & "RefEmisor nvarchar(20)," 'Ref.Emisor
                    oSQL = oSQL & "RefCarenado nvarchar(20)," 'Ref.Carenado
                    oSQL = oSQL & "Operario nvarchar(2)," 'operario asignacion aluminios
                    oSQL = oSQL & "OperarioAli nvarchar(2)," 'operario fase alimentacion
                    oSQL = oSQL & "OperarioLle nvarchar(2)," 'operario fase llenado
                    oSQL = oSQL & "OperarioTes nvarchar(2)," 'operario fase tester
                    oSQL = oSQL & "NSerie_Carenado nvarchar(15)," 'Nº serie carenado
                    oSQL = oSQL & "NSerie_Emisor nvarchar(15)," 'Nº serie emisor
                    oSQL = oSQL & "SaltarLlenado bit," 'Saltar fase de llenado
                    oSQL = oSQL & "FechaHoraTest nvarchar(14))" 'fecha hora para control de orden de cola de embalaje



                Case "IMPRESION_ETIQUETAS"
                    oSQL = oSQL & "CodBarras nvarchar(20),"
                    oSQL = oSQL & "NSerieEmisor nvarchar(15),"
                    oSQL = oSQL & "RefEmisor nvarchar(20),"
                    oSQL = oSQL & "Vatios nvarchar(5),"
                    oSQL = oSQL & "Voltaje nvarchar(20))"



                Case "IVAS"
                    oSQL = oSQL & "Codigo nchar(1) NOT NULL,"
                    oSQL = oSQL & "Pais nchar(2) NOT NULL,"
                    oSQL = oSQL & "IVA numeric(4,2),"
                    oSQL = oSQL & "REC numeric(4,2),"
                    oSQL = oSQL & "Codigo_Contabilidad nvarchar(2),"
                    oSQL = oSQL & "Codigo_ContabilidadRec nvarchar(2))"




                Case "IVAS_ANTERIORES"
                    oSQL = oSQL & "Codigo nchar(1) NOT NULL,"
                    oSQL = oSQL & "Pais nchar(2) NOT NULL,"
                    oSQL = oSQL & "IVA numeric(4,2),"
                    oSQL = oSQL & "REC numeric(4,2),"
                    oSQL = oSQL & "Codigo_Contabilidad nvarchar(2),"
                    oSQL = oSQL & "Codigo_ContabilidadRec nvarchar(2),"
                    oSQL = oSQL & "FechaFin numeric(8,0))"



                Case "LOTES"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Lote nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "FechaCad numeric(8,0),"
                    oSQL = oSQL & "FechaLote numeric(8,0))"



                Case "MATERIAL_REPARACIONES"
                    oSQL = oSQL & "Numero_Reparacion nvarchar(16) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "NSerie nvarchar(15))"



                Case "MOVIMIENTOS_DESECHOS"
                    oSQL = oSQL & "TipoMov nchar(1) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Numero_Reparacion nvarchar(16),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Almacen nvarchar(2))"



                Case "MOVIMIENTOS_FABRICACION"
                    oSQL = oSQL & "TipoMov nchar(2) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "NumeroOF nvarchar(29),"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Almacen nvarchar(2))"



                Case "MOVIMIENTOS_NSERIE"
                    oSQL = oSQL & "TipoMov numeric(2,0) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Hora nvarchar(8)," 'HH:mm:ss
                    oSQL = oSQL & "NumeroDoc nvarchar(25),"
                    oSQL = oSQL & "NSerie nvarchar(20))"



                Case "NUMERADOR_DOCUMENTOS"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Letra nchar(1) NOT NULL,"
                    oSQL = oSQL & "UltNumOferta nchar(6) NOT NULL)"



                Case "NUMERADOR_DOCUMENTOS_EJERCICIO"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "Letra nchar(1) NOT NULL,"
                    oSQL = oSQL & "UltNumPPro nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumA nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumB nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumC nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumS nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumD nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumF nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumT nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumR nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumFGir nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumDGir nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "UltNumPCli nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "NumPProIni bit,"
                    oSQL = oSQL & "NumPCliIni bit,"
                    oSQL = oSQL & "NumAIni bit,"
                    oSQL = oSQL & "NumBIni bit,"
                    oSQL = oSQL & "NumCIni bit,"
                    oSQL = oSQL & "NumSIni bit,"
                    oSQL = oSQL & "NumDIni bit,"
                    oSQL = oSQL & "NumFIni bit,"
                    oSQL = oSQL & "NumTIni bit,"
                    oSQL = oSQL & "NumRIni bit,"
                    oSQL = oSQL & "NumFGirIni bit,"
                    oSQL = oSQL & "NumDGirIni bit,"
                    oSQL = oSQL & "NOFacturarAlbaranes bit,"
                    oSQL = oSQL & "AlmacenDeposito nvarchar(2))"



                Case "OFERTAS_99999"
                    oSQL = oSQL & "IdOferta numeric(8,0),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(7),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "Provincia nvarchar(40))"



                Case "PAISES"
                    oSQL = oSQL & "Codigo nvarchar(10) NOT NULL,"
                    oSQL = oSQL & "Descripcion nvarchar(60),"
                    oSQL = oSQL & "IsoNumerico nvarchar(3),"
                    oSQL = oSQL & "IsoAlfa nvarchar(3))"



                Case "PLANTILLA_COMPRAS"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Proveedor nchar(5) NOT NULL,"
                    oSQL = oSQL & "RefProveedor nvarchar(20),"
                    oSQL = oSQL & "CodBarras nvarchar(20),"
                    oSQL = oSQL & "Dto1 numeric(5,2),"
                    oSQL = oSQL & "Dto2 numeric(5,2),"
                    oSQL = oSQL & "Dto3 numeric(5,2),"
                    oSQL = oSQL & "Dto4 numeric(5,2),"
                    oSQL = oSQL & "Neto numeric(11,5))"



                Case "PRODUCTOS_ADICIONALES"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "RefAdicional nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Costo numeric(15,5))"



                Case "PRODUCTOS_COMERCIALES"
                    oSQL = oSQL & "NSerie nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "NDocCompra nvarchar(15),"
                    oSQL = oSQL & "Proveedor nvarchar(5),"
                    oSQL = oSQL & "LDocCompra numeric(8,0),"
                    oSQL = oSQL & "NPedido nvarchar(13),"
                    oSQL = oSQL & "LPedido numeric(8,0),"
                    oSQL = oSQL & "NDocumento nvarchar(14)," '[año][Tipo][serie][numero]
                    oSQL = oSQL & "LDocumento numeric(8,0),"
                    oSQL = oSQL & "OperarioExp nvarchar(2),"
                    oSQL = oSQL & "NPedPro nvarchar(13),"
                    oSQL = oSQL & "LPedPro numeric(8,0),"
                    oSQL = oSQL & "OperarioRecep nvarchar(2),"
                    oSQL = oSQL & "Palet numeric(2,0))"



                Case "PRODUCTOS_OPCIONALES"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "RefOpcional nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Cantidad numeric(9,3))"



                Case "PROVEEDORES"
                    oSQL = oSQL & "Codigo nchar(5) NOT NULL,"
                    oSQL = oSQL & "NombreComercial nvarchar(50),"
                    oSQL = oSQL & "RazonSocial nvarchar(50),"
                    oSQL = oSQL & "Direccion nvarchar(50),"
                    oSQL = oSQL & "Poblacion nvarchar(50),"
                    oSQL = oSQL & "CP nvarchar(15),"
                    oSQL = oSQL & "Provincia nvarchar(40),"
                    oSQL = oSQL & "Pais nvarchar(10),"
                    oSQL = oSQL & "NIF nvarchar(15),"
                    oSQL = oSQL & "CodigoCliente nvarchar(10),"
                    oSQL = oSQL & "Telefono nvarchar(25),"
                    oSQL = oSQL & "Fax nvarchar(25),"
                    oSQL = oSQL & "Email nvarchar(50),"
                    oSQL = oSQL & "Web nvarchar(50),"
                    oSQL = oSQL & "PedidoMinimo numeric(8,2),"
                    '---- Datos de Pago ----------------------------------------------------------------------------
                    oSQL = oSQL & "FormaPago nvarchar(2),"
                    oSQL = oSQL & "Dia1Pago numeric(2,0),"
                    oSQL = oSQL & "Dia2Pago numeric(2,0),"
                    oSQL = oSQL & "Dia3Pago numeric(2,0),"
                    oSQL = oSQL & "Banco nvarchar(50),"
                    oSQL = oSQL & "Agencia nvarchar(50),"
                    oSQL = oSQL & "IBAN nvarchar(4),"
                    oSQL = oSQL & "Entidad nvarchar(4),"
                    oSQL = oSQL & "Oficina nvarchar(4),"
                    oSQL = oSQL & "DC nvarchar(2),"
                    oSQL = oSQL & "NCuenta nvarchar(30),"
                    oSQL = oSQL & "BIC nvarchar(11),"
                    '----------------------------------------------------------------------------------------------
                    oSQL = oSQL & "CtaContable nvarchar(12),"
                    oSQL = oSQL & "Notas nvarchar(Max),"
                    oSQL = oSQL & "Avisos nvarchar(Max))"



                Case "PRODUCTOS"
                    oSQL = oSQL & "Codigo nchar(5) NOT NULL,"
                    oSQL = oSQL & "Producto nvarchar(100),"
                    oSQL = oSQL & "Condiciones nvarchar(100))"



                Case "RECIBOS"
                    oSQL = oSQL & "Documento nchar(1) NOT NULL,"
                    oSQL = oSQL & "Numero_Giro nvarchar(15) NOT NULL,"
                    oSQL = oSQL & "LetraSerie char(1),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "TipoDoc char(1),"
                    oSQL = oSQL & "Fecha_Expedi numeric(8,0),"
                    oSQL = oSQL & "Fecha_Vto numeric(8,0),"
                    oSQL = oSQL & "Importe numeric(10,2),"
                    oSQL = oSQL & "Codigo_Banco nvarchar(8),"
                    oSQL = oSQL & "Fecha_Remesa numeric(8,0),"
                    oSQL = oSQL & "Forma_Pago nvarchar(2),"
                    oSQL = oSQL & "Num_Remesa char(1),"
                    oSQL = oSQL & "PasadoConta bit,"
                    oSQL = oSQL & "Año char(4))"



                Case "RECUENTOS"
                    oSQL = oSQL & "Fecha numeric(8,0) not NULL,"
                    oSQL = oSQL & "Linea numeric(5,0) Not NULL,"
                    oSQL = oSQL & "Almacen nchar(2),"
                    oSQL = oSQL & "Operario nchar(2),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Unidades numeric(9,3),"
                    oSQL = oSQL & "FechaRecuentoOriginal numeric(8,0) not NULL,"
                    oSQL = oSQL & "LineaOriginal numeric(5,0) Not NULL,"
                    oSQL = oSQL & "Movimiento nchar(2),"
                    oSQL = oSQL & "UnidadesAjuste numeric(9,3))"



                Case "RECUENTOS_TEMPORALES"
                    oSQL = oSQL & "Fecha numeric(8,0) Not NULL,"
                    oSQL = oSQL & "Linea numeric(5,0) Not NULL,"
                    oSQL = oSQL & "Almacen nchar(2),"
                    oSQL = oSQL & "Operario nchar(2),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Unidades numeric(9,3))"



                Case "REFERENCIAS_CLIENTES"
                    oSQL = oSQL & "Cliente nchar(5) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "RefCliente nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "DesCli nvarchar(100))"



                Case "REGISTRO_RECHAZOS"
                    oSQL = oSQL & "Fecha numeric(8,0) NOT NULL,"
                    oSQL = oSQL & "Hora nvarchar(8) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20)," 'producto rechazado
                    oSQL = oSQL & "Operario nvarchar(2) NOT NULL," 'Operario del rechazo
                    oSQL = oSQL & "FaseRechazo nvarchar(2) NOT NULL," 'Fase del rechazo
                    oSQL = oSQL & "Motivo nvarchar(40)," 'Motivo del rechazo
                    oSQL = oSQL & "NumeroOF nvarchar(16) NOT NULL," 'Nº de orden de fabricación del elemento rechazado (Aluminio/Carenado).
                    oSQL = oSQL & "NSerie nvarchar(15)," '- Nº de tag (aluminio) o Nº serie (Carenado)
                    oSQL = oSQL & "RefEscandallo nvarchar(20)," 'elemento del escandallo
                    oSQL = oSQL & "Cantidad numeric(9,3),"
                    oSQL = oSQL & "Tramitado bit)"



                Case "REGULARIZA_PMC"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Tipo char(1),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Unidades numeric(14,5),"
                    oSQL = oSQL & "Precio numeric(14,5))"



                Case "REPARACIONES"
                    oSQL = oSQL & "Numero_Reparacion nvarchar(16) NOT NULL,"
                    oSQL = oSQL & "Estado nchar(1),"
                    oSQL = oSQL & "FechaRecepcion numeric(8,0),"
                    oSQL = oSQL & "HoraRecepcion nvarchar(5),"
                    oSQL = oSQL & "Operario nvarchar(2),"
                    oSQL = oSQL & "FechaFin numeric(8,0),"
                    oSQL = oSQL & "HoraFin nvarchar(5),"
                    oSQL = oSQL & "TransporteRecepcion nvarchar(4),"
                    oSQL = oSQL & "TransporteEnvio nvarchar(4),"
                    oSQL = oSQL & "NExpedicion nvarchar(30),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "NSerie_anterior nvarchar(15),"
                    oSQL = oSQL & "NSerie nvarchar(15),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "NombreCli nvarchar(50),"
                    oSQL = oSQL & "RazonCli nvarchar(50),"
                    oSQL = oSQL & "DireccionCli nvarchar(50),"
                    oSQL = oSQL & "CPCli nvarchar(7),"
                    oSQL = oSQL & "PoblacionCli nvarchar(50),"
                    oSQL = oSQL & "ProvinciaCli nvarchar(40),"
                    oSQL = oSQL & "NIFCli nvarchar(15),"
                    oSQL = oSQL & "TelefonoCli nvarchar(40),"
                    oSQL = oSQL & "MotivoRecepcion nvarchar(100),"
                    oSQL = oSQL & "MotivoReparacion nvarchar(100),"
                    oSQL = oSQL & "OperarioCierre nvarchar(2),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "DocAbono nvarchar(12),"
                    oSQL = oSQL & "Observaciones nvarchar(Max))"



                Case "RESIDUOS"
                    oSQL = oSQL & "Codigo nvarchar(6) NOT NULL,"
                    oSQL = oSQL & "Descripcion nvarchar(50),"
                    oSQL = oSQL & "Importe numeric(9,3),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "RESUMEN_FACTURACION"
                    oSQL = oSQL & "TipoDoc nchar(1) NOT NULL,"
                    oSQL = oSQL & "Serie nchar(3) NOT NULL,"
                    oSQL = oSQL & "LetraSerie nvarchar(1),"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Cliente nvarchar(5),"
                    oSQL = oSQL & "ImporteNeto numeric(10,2),"
                    oSQL = oSQL & "ImporteDto numeric(10,2),"
                    oSQL = oSQL & "ImportePortes numeric(10,2),"
                    oSQL = oSQL & "Base1 numeric(10,2),"
                    oSQL = oSQL & "IVA1 numeric(5,2),"
                    oSQL = oSQL & "ImporteIVA1 numeric(10,2),"
                    oSQL = oSQL & "Rec1 numeric(5,2),"
                    oSQL = oSQL & "ImporteRec1 numeric(10,2),"
                    oSQL = oSQL & "Base2 numeric(10,2),"
                    oSQL = oSQL & "IVA2 numeric(5,2),"
                    oSQL = oSQL & "ImporteIVA2 numeric(10,2),"
                    oSQL = oSQL & "Rec2 numeric(5,2),"
                    oSQL = oSQL & "ImporteRec2 numeric(10,2),"
                    oSQL = oSQL & "Base3 numeric(10,2),"
                    oSQL = oSQL & "IVA3 numeric(5,2),"
                    oSQL = oSQL & "ImporteIVA3 numeric(10,2),"
                    oSQL = oSQL & "Rec3 numeric(5,2),"
                    oSQL = oSQL & "ImporteRec3 numeric(10,2),"
                    oSQL = oSQL & "FPago nvarchar(2),"
                    oSQL = oSQL & "PorceRet numeric(5,2),"
                    oSQL = oSQL & "ImporteRet numeric(8,2),"
                    oSQL = oSQL & "Impo_Recicla numeric(8,2),"
                    oSQL = oSQL & "Impo_Acumula numeric(8,2),"
                    oSQL = oSQL & "PasadoConta bit,"
                    oSQL = oSQL & "NRecibo nvarchar(15),"
                    oSQL = oSQL & "Firmada bit,"
                    oSQL = oSQL & "SujetoPasivo bit,"
                    oSQL = oSQL & "Pais nvarchar(2),"
                    oSQL = oSQL & "UsarIvaPais bit)"



                Case "SECTORES"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "SEGUIMIENTO_ALBARANES"
                    oSQL = oSQL & "Tipo_Doc nchar(10),"
                    oSQL = oSQL & "Serie nvarchar(10),"
                    oSQL = oSQL & "Numero nvarchar(10),"
                    oSQL = oSQL & "Numero_Interno nvarchar(10),"
                    oSQL = oSQL & "Fecha nvarchar(10),"
                    oSQL = oSQL & "Hora nvarchar(8),"
                    oSQL = oSQL & "Operario nvarchar(2),"
                    oSQL = oSQL & "Accion nvarchar(Max))"



                Case "STOCK_LOTES"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Lote nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "StockInicial numeric(9,5))"



                Case "TARIFAS"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(30),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "TARIFAS_PRECIOS"
                    oSQL = oSQL & "Tarifa nchar(2) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Precio numeric(8,2),"
                    oSQL = oSQL & "Dto numeric(5,2))"



                Case "TESTER" 'RESULTADOS DE TESTER
                    oSQL = oSQL & "NSerie nvarchar(15),"
                    oSQL = oSQL & "Fecha_Test numeric(8,0),"
                    oSQL = oSQL & "Hora_Test nvarchar(5),"
                    oSQL = oSQL & "Operario nchar(2),"
                    oSQL = oSQL & "Tierra bit,"
                    oSQL = oSQL & "TierraMotivo nvarchar(40),"
                    oSQL = oSQL & "Fuga bit,"
                    oSQL = oSQL & "FugaMotivo nvarchar(40),"
                    oSQL = oSQL & "Aislamiento bit,"
                    oSQL = oSQL & "AislamientoMotivo nvarchar(40),"
                    oSQL = oSQL & "Rigidez bit,"
                    oSQL = oSQL & "RigidezMotivo nvarchar(40),"
                    oSQL = oSQL & "Potencia bit,"
                    oSQL = oSQL & "PotenciaMotivo nvarchar(40),"
                    oSQL = oSQL & "PerdidaAceite bit,"
                    oSQL = oSQL & "PerdidaAceiteMotivo nvarchar(40),"
                    oSQL = oSQL & "AluminioMal bit,"
                    oSQL = oSQL & "AluminioMalMotivo nvarchar(40),"
                    oSQL = oSQL & "CarenadoMotivo nvarchar(40))"



                Case "TIPOSPAGO"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Banco nchar(1)," 'P=Banco Propio / C=Banco Cliente                    
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "TRABAJOS_REPARACIONES"
                    oSQL = oSQL & "Numero_Reparacion nvarchar(16) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0) NOT NULL,"
                    oSQL = oSQL & "HoraInicio nvarchar(5),"
                    oSQL = oSQL & "HoraFin nvarchar(5),"
                    oSQL = oSQL & "Operario nvarchar(2),"
                    oSQL = oSQL & "TrabajoRealizado nvarchar(100),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Almacen nvarchar(2))"



                Case "TRASPASOS_ALMACEN"
                    oSQL = oSQL & "Numero nchar(6) NOT NULL,"
                    oSQL = oSQL & "Linea numeric(5,0) NOT NULL,"
                    oSQL = oSQL & "Fecha numeric(8,0),"
                    oSQL = oSQL & "Origen nchar(2),"
                    oSQL = oSQL & "Destino nchar(2),"
                    oSQL = oSQL & "Operario nchar(2),"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Lote nvarchar(20),"
                    oSQL = oSQL & "Unidades numeric(9,3))"



                Case "VENDEDORES"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Produccion bit,"
                    oSQL = oSQL & "PIN nvarchar(4),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case "VENTAS_VENDEDORES"
                    oSQL = oSQL & "Codigo nchar(2) NOT NULL,"
                    oSQL = oSQL & "Zona nvarchar(3),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Costo numeric(14, 5),"
                    oSQL = oSQL & "Venta numeric(14, 5))"



                Case "VENTAS_CLIENTES"
                    oSQL = oSQL & "Codigo nchar(5) NOT NULL,"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Costo numeric(14, 5),"
                    oSQL = oSQL & "Venta numeric(14, 5))"



                Case "VENTAS_ARTICULOS"
                    oSQL = oSQL & "Referencia nvarchar(20) NOT NULL,"
                    oSQL = oSQL & "Familia nvarchar(10),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Unidades_Reg numeric(14, 5),"
                    oSQL = oSQL & "Unidades_Vta numeric(14, 5),"
                    oSQL = oSQL & "Costo numeric(14, 5),"
                    oSQL = oSQL & "Venta numeric(14, 5))"



                Case "VENTAS_ARTICULOS_VENDEDORES"
                    oSQL = oSQL & "Codigo char(2) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Familia nvarchar(10),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Unidades_Reg numeric(14, 5),"
                    oSQL = oSQL & "Unidades_Vta numeric(14, 5),"
                    oSQL = oSQL & "Costo numeric(14, 5),"
                    oSQL = oSQL & "Venta numeric(14, 5))"



                Case "VENTAS_ARTICULOS_CLIENTES"
                    oSQL = oSQL & "Codigo char(5) NOT NULL,"
                    oSQL = oSQL & "Referencia nvarchar(20),"
                    oSQL = oSQL & "Familia nvarchar(10),"
                    oSQL = oSQL & "Almacen nvarchar(2),"
                    oSQL = oSQL & "Mes nvarchar(2),"
                    oSQL = oSQL & "Unidades_Reg numeric(14, 5),"
                    oSQL = oSQL & "Unidades_Vta numeric(14, 5),"
                    oSQL = oSQL & "Costo numeric(14, 5),"
                    oSQL = oSQL & "Venta numeric(14, 5))"



                Case "ZONAS"
                    oSQL = oSQL & "Codigo nchar(3) NOT NULL,"
                    oSQL = oSQL & "Nombre nvarchar(50),"
                    oSQL = oSQL & "Notas nvarchar(Max))"



                Case Else
                    MsgBox("Estructura no definida para la tabla '" & NombreTabla & "'.", MsgBoxStyle.Critical)
            End Select

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.Message, ex.ToString)
        End Try

        fnCrearTabla = oSQL

    End Function

    Public Function fnEquipoCliente() As Boolean
        Dim ips As New SicoClases.General.Red.clsRedLocal()

        fnEquipoCliente = True

        Try

            Dim vNombreServer As String = fnNombreServer(vConfig.CadenaConexion)
            If vNombreServer = My.Computer.Name.ToUpper Or vNombreServer = ips.ConfiguracionTarjetaRed_Default("") Then fnEquipoCliente = False

        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

        ips = Nothing

    End Function

    'COMPROBAR SI LA TABLA LLEVA AÑO
    Public Function fnLlevaAño(vNombreTabla As String) As Boolean

        fnLlevaAño = False

        Try
            For i As Integer = 0 To vTablasConAño.Length - 1
                If vTablasConAño(i).ToString.ToUpper = vNombreTabla.ToUpper Then
                    fnLlevaAño = True
                    Exit For
                End If
            Next
        Catch ex As Exception
            sbOnERROR("modConexionSQL")
        End Try

    End Function

    'COMPROBAR SI LA TABLA LLEVA EMPRESA
    Public Function fnLlevaEmpresa(vNombreTabla As String) As Boolean

        fnLlevaEmpresa = True

        Try
            For i As Integer = 0 To vTablasSinEmpresa.Length - 1
                If vTablasSinEmpresa(i).ToString.ToUpper = vNombreTabla.ToUpper Then
                    fnLlevaEmpresa = False
                    Exit For
                End If
            Next
        Catch ex As Exception
            sbOnERROR("modConexionSQL")
        End Try

    End Function

    Public Function fnNombreServer(pCadenaConexion As String) As String

        fnNombreServer = ""

        Try
            Dim vParametrosConexion() As String = pCadenaConexion.ToUpper.Split(";")
            Dim vNombreServer As String = vParametrosConexion(0).Replace("SERVER=", "")

            If vNombreServer.Contains("\") = True Then
                vNombreServer = vNombreServer.Substring(0, vNombreServer.IndexOf("\"))
            End If

            If vNombreServer.Contains(",") = True Then 'lleva , cuando se pone el puerto
                vNombreServer = vNombreServer.Substring(0, vNombreServer.IndexOf(","))
            End If

            fnNombreServer = vNombreServer

        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

    End Function

    Public Function fnExisteTabla(pTabla As String) As Boolean
        Dim lsTablaAux As New SicoBBDD.BBDD.SQLServerBloqueos

        fnExisteTabla = False

        Try
            fnAbreTablaAuxLocal(lsTablaAux, iAcc)
            fnExisteTabla = lsTablaAux.ExisteTabla(pTabla)
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

        fnCierraTablaAux(lsTablaAux)

        lsTablaAux = Nothing

    End Function

#End Region



#Region "Procedimientos"

    Public Sub sbCerrarTablas(vFormCierre As Form)
        Dim IndiApertura As Integer = vInicioAuxiliares

        Try

            Do Until IndiApertura > lsAperturas.Count - 1
                If lsAperturas(IndiApertura).ToString <> "" Then
                    If vFormCierre.Name.ToUpper = "FRMMENU" Then 'cerrar todas las conexiones auxiliares
                        lsAperturas(IndiApertura) = ""
                    Else
                        lsAperturas(IndiApertura) = Replace(lsAperturas(IndiApertura), "[" & vFormCierre.Name & "]", "") 'quitar el nombre del formulario de los que tienen el indice abierto
                    End If
                End If

                '====================================================================================
                'CERRAR LAS CONEXIONES AUXILIARES
                '====================================================================================
                If IsNothing(lsTablas(IndiApertura)) = False Then
                    If lsAperturas(IndiApertura).ToString = "" Then
                        If lsTablas(IndiApertura).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                            fnCierraTablaAux(lsTablas(IndiApertura))
                        End If
                    End If
                End If
                '====================================================================================

                IndiApertura = IndiApertura + 1
            Loop

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.ToString)
        End Try

        vSalir = False

    End Sub
    Public Sub sbAbreTabla(vIndice As Integer)

        Try

            If vIndice > lsTablas.Count - 1 Then
                MsgBox("Indice de tabla excedido en apertura.", MsgBoxStyle.Critical, "Control Errores")
                Exit Sub
            End If

            lsTablas(vIndice).IdBloqueo = vIdentificadorBloqueos
            lsTablas(vIndice).NombrePC = My.Computer.Name

            lsTablas(vIndice).AbreTabla()
            If lsTablas(vIndice).Status <> 0 And lsTablas(vIndice).Status <> 4 And lsTablas(vIndice).Status <> 9 Then
                sbGrabarSQLlog(lsTablas(vIndice), "modConexionSQL", "[Tabla=" & lsTablas(vIndice).Tabla & "]")
                MsgBox("Error al abrir la tabla '" & lsTablas(vIndice).Tabla & "'." & vbCrLf & vbCrLf & lsTablas(vIndice).Status & " - " & lsTablas(vIndice).ErrorMsg, MsgBoxStyle.Critical)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.ToString)
        End Try

    End Sub
    'Public Sub sbConfigurarTabla(ByRef vConexion As SicoBBDD.BBDD.SQLServerBloqueos, vNombreTabla As String, Optional vCampoCodigo As String = "Id", Optional vCampoOrden As String = "", Optional vCampos As String = "*", Optional vFiltro As String = "", Optional vAno As String = "")
    '    Dim vNombre As String = vNombreTabla

    '    Try

    '        If vNombreTabla.ToUpper <> "AUXILIAR" Then
    '            '===================================================================================================================
    '            'ABRIR CONEXION
    '            '===================================================================================================================
    '            If vConexion.EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
    '                vConexion.CadenaConexion = vConfig.CadenaConexion
    '                Try
    '                    vConexion.sqlConn = sqlConexion
    '                Catch ex As Exception
    '                    sbGrabarSQLlog(vConexion, "modConexionSQL")
    '                    MsgBox("Error al abrir la conexión." & vbCrLf & vbCrLf & vConexion.Status & " - " & vConexion.ErrorMsg, MsgBoxStyle.Critical)
    '                    Exit Sub
    '                End Try
    '            End If
    '            '===================================================================================================================



    '            '===================================================================================================================                
    '            'COMPONER EL NOMBRE DE LA TABLA CON EMPRESA Y AÑO
    '            '===================================================================================================================
    '            vNombre = fnComponerNombreTabla(vNombreTabla, vAno)
    '            '===================================================================================================================


    '            '===================================================================================================================
    '            'CREAR LA TABLA
    '            '===================================================================================================================
    '            If vConexion.ExisteTabla(vNombre) = False Then 'Comprobar si existe la tabla
    '                If vConexion.Ejecuta_SQL_Conexion(fnCrearTabla(vNombreTabla, vConexion.Get_NombreTabla_Parseada(vNombre))) = True Then
    '                    vConexion.Add_VersionTabla(vNombre, "0")
    '                    '---- Crear los Indices -------------------------------------------
    '                    For i As Integer = 1 To vIndicesTablas.Count
    '                        vConexion.Ejecuta_SQL_Conexion("CREATE UNIQUE CLUSTERED INDEX " & vIndicesTablas.Item(i))
    '                        If vConexion.Status <> 0 Then
    '                            MsgBox(vConexion.Status & " - " & vConexion.ErrorMsg)
    '                        End If
    '                    Next
    '                    '------------------------------------------------------------------

    '                    '---- Rellenar la tabla de Paises --------------------------------
    '                    If vNombreTabla.ToUpper = "PAISES" Then
    '                        If IO.File.Exists(vDirectorio & "\Paises") = True Then
    '                            Dim sProp As New SicoBBDD.BBDD.SQLPropiedades(sqlConexion)
    '                            sProp.Ejecutar_Script_Fichero(vDirectorio & "\Paises")
    '                            sProp = Nothing
    '                        End If
    '                    End If
    '                    '-----------------------------------------------------------------
    '                Else
    '                    MsgBox(vConexion.Status & " - " & vConexion.ErrorMsg)
    '                End If
    '            Else
    '                '---- COMPROBAR SI HAY ACTUALIZACION PARA LA TABLA---------------------
    '                'vConexion.Get_VersionTabla(vNombre)                    
    '                '----------------------------------------------------------------------
    '            End If
    '            '===================================================================================================================
    '        End If

    '        With vConexion
    '            .Tabla = vNombre
    '            .CampoCodigo = vCampoCodigo
    '            .IdBloqueo = vIdentificadorBloqueos
    '            If vCampoOrden = "" Then
    '                .Ordenacion = vCampoCodigo
    '            Else
    '                .Ordenacion = vCampoOrden
    '            End If
    '            .Campos = vCampos
    '            .Filtro = vFiltro
    '        End With

    '    Catch ex As Exception
    '        sbOnERROR("modConexionSQL")
    '    End Try

    'End Sub
    Public Sub sbConfigurarTabla(ByRef vConexion As SicoBBDD.BBDD.SQLServerBloqueos, vNombreTabla As String, Optional vCampoCodigo As String = "Id", Optional vCampoOrden As String = "", Optional vCampos As String = "*", Optional vFiltro As String = "", Optional vAno As String = "", Optional vSiconta As Boolean = False, Optional vCodEmpresiconta As String = "")
        Dim vNombre As String = vNombreTabla

        Try

            If vNombreTabla.ToUpper <> "AUXILIAR" Then
                '===================================================================================================================
                'ABRIR CONEXION
                '===================================================================================================================
                If vConexion.EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                    Try
                        If vSiconta = False Then
                            vConexion.CadenaConexion = vConfig.CadenaConexion
                            vConexion.sqlConn = sqlConexion
                        Else
                            vConexion.CadenaConexion = vCadenaConexionSiconta
                            vConexion.sqlConn = sqlConexionSiconta
                        End If


                    Catch ex As Exception
                        sbGrabarSQLlog(vConexion, "modConexionSQL")
                        MsgBox("Error al abrir la conexión." & vbCrLf & vbCrLf & vConexion.Status & " - " & vConexion.ErrorMsg, MsgBoxStyle.Critical)
                        Exit Sub
                    End Try
                End If
                '===================================================================================================================



                '===================================================================================================================                
                'COMPONER EL NOMBRE DE LA TABLA CON EMPRESA Y AÑO
                '===================================================================================================================
                If vSiconta = False Then
                    vNombre = fnComponerNombreTabla(vNombreTabla, vAno)
                Else
                    vNombre = fnComponerNombreTablasSiconta(vNombreTabla, vCodEmpresiconta, vAno)
                End If
                '===================================================================================================================


                '===================================================================================================================
                'CREAR LA TABLA
                '===================================================================================================================
                If vConexion.ExisteTabla(vNombre) = False And vSiconta = False Then 'Comprobar si existe la tabla
                    If vConexion.Ejecuta_SQL_Conexion(fnCrearTabla(vNombreTabla, vConexion.Get_NombreTabla_Parseada(vNombre))) = True Then
                        vConexion.Add_VersionTabla(vNombre, "0")
                        '---- Crear los Indices -------------------------------------------
                        For i As Integer = 1 To vIndicesTablas.Count
                            vConexion.Ejecuta_SQL_Conexion("CREATE UNIQUE CLUSTERED INDEX " & vIndicesTablas.Item(i))
                            If vConexion.Status <> 0 Then
                                MsgBox(vConexion.Status & " - " & vConexion.ErrorMsg)
                            End If
                        Next
                        '------------------------------------------------------------------

                        '---- Rellenar la tabla de Paises --------------------------------
                        If vNombreTabla.ToUpper = "PAISES" Then
                            If IO.File.Exists(vDirectorio & "\Paises") = True Then
                                Dim sProp As New SicoBBDD.BBDD.SQLPropiedades(sqlConexion)
                                sProp.Ejecutar_Script_Fichero(vDirectorio & "\Paises")
                                sProp = Nothing
                            End If
                        End If
                        '-----------------------------------------------------------------
                    Else
                        MsgBox(vConexion.Status & " - " & vConexion.ErrorMsg)
                    End If
                Else
                    '---- COMPROBAR SI HAY ACTUALIZACION PARA LA TABLA---------------------
                    'vConexion.Get_VersionTabla(vNombre)                    
                    '----------------------------------------------------------------------
                End If
                '===================================================================================================================
            End If

            With vConexion
                .Tabla = vNombre
                .CampoCodigo = vCampoCodigo
                .IdBloqueo = vIdentificadorBloqueos
                If vCampoOrden = "" Then
                    .Ordenacion = vCampoCodigo
                Else
                    .Ordenacion = vCampoOrden
                End If
                .Campos = vCampos
                .Filtro = vFiltro
            End With

        Catch ex As Exception
            sbOnERROR("modConexionSQL")
        End Try

    End Sub



    'LEER LA CADENA DE CONEXION
    Public Sub sbLeerCadenaConexion()

        Try

            vConfig.CadenaConexion = vINIDatos.ReadString("Datos", "Cadena conexion", "")
            If vConfig.CadenaConexion = "" Then Exit Sub

            vConfig.CadenaConexion = fnDesEncriptar(vConfig.CadenaConexion)

            vEquipoCliente = fnEquipoCliente()

            '================================================================================================================================
            'COMPROBAR SERVICIO SQL            
            '================================================================================================================================
            If fnComprobarServicioSQL() = False Then End
            '================================================================================================================================

            If fnAbrirConexionGeneral() = False Then End 'Si no se abre la conexion, cerramos la aplicación

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneLocation(pTabla As String, Optional pCampoOrden As String = "", Optional Vano As String = "")
        Dim tmpTabla As SicoBBDD.BBDD.SQLServerBloqueos

        tmpTabla = New SicoBBDD.BBDD.SQLServerBloqueos()

        sbConfigurarTabla(tmpTabla, pTabla, "Id", pCampoOrden, , , Vano)
        lsTablas.Add(tmpTabla)
        lsAperturas.Add("") 'Para indicar en que formularios esta en uso cada tabla                        
        tmpTabla = Nothing

        If pTabla.ToUpper <> "AUXILIAR" Then
            sbAbreTabla(lsTablas.Count - 1)
        End If

        If frmEmpresaActiva.PBar.Maximum > frmEmpresaActiva.PBar.Value Then
            frmEmpresaActiva.PBar.Value = frmEmpresaActiva.PBar.Value + 1
        End If


    End Sub

    Public Sub sbPoneLocationTablas()
        Dim tmpTablas As New SicoBBDD.BBDD.SQLServerBloqueos
        Dim tmpTabla As SicoBBDD.BBDD.SQLServerBloqueos
        Dim vListaTablasBD As New List(Of SicoBBDD.BBDD.TablaBBDD)
        Dim vCampoOrden As String = "" 'Campo por el que se ordena la tabla al abrirla
        Dim i As Integer

        Try
            tmpTablas.Set_SQLConexion(sqlConexion)
            tmpTablas.UsarParticiones = True 'False = SQL Azure

            lsTablas.Clear()
            lsAperturas.Clear()



            '---- Crear filtro para cargar las tablas sin empresa y año -------------------------------------------
            Dim lstFiltro As New List(Of String)

            For i = 1 To 10 'filtrar de empresa 0001 a 0010
                lstFiltro.Add(i.ToString.PadLeft(4, "0"))
            Next
            For i = 0 To 30 'filtrar los ultimos 30 años
                lstFiltro.Add(Now.Year - i)
            Next

            vListaTablasBD = tmpTablas.GetTablas(lstFiltro)
            '------------------------------------------------------------------------------------------------------



            '=======================================================================================================================
            'OBTENER EL Nº DE TABLAS DE LA EMPRESA Y AÑO
            '(Para la barra de progreso de inicio)
            '=======================================================================================================================
            Dim vreg As DataRow
            Dim vNumTablas As Short = 0
            vreg = tmpTablas.LeerRegistro_GetRow("SELECT count(table_name) FROM INFORMATION_SCHEMA.TABLES  WHERE TABLE_NAME>'" & vCodEmpre & vAnoCurso & "'")
            If IsNothing(vreg) = False Then
                vNumTablas = vreg(0)
            End If
            vreg = Nothing
            '=======================================================================================================================



            'frmEmpresaActiva.PBar.Maximum = vListaTablasBD.Count - 1
            frmEmpresaActiva.PBar.Maximum = vNumTablas
            frmEmpresaActiva.PBar.Value = 0



            '=======================================================================================================================
            'CONFIGURAR LAS TABLAS 
            '=======================================================================================================================
            If tmpTablas.Status <> 0 And tmpTablas.Status <> 4 Then
                MsgBox("Error al cargar tablas." & vbCrLf & vbCrLf & tmpTablas.Status & " - " & tmpTablas.ErrorMsg, MsgBoxStyle.Critical)
                Exit Sub
            End If

            tmpTablas.CrearTablaVersiones(False)

            sbPoneLocation("ACCESOS", "CodUsuario") : iAcc = lsTablas.Count - 1
            sbPoneLocation("ACREEDORES", "Codigo") : iAcr = lsTablas.Count - 1
            sbPoneLocation("AGENCIASTRANSPORTE", "Codigo") : iATr = lsTablas.Count - 1
            sbPoneLocation("ALMACENES", "Codigo") : iAlm = lsTablas.Count - 1
            sbPoneLocation("ARTICULOS", "Referencia") : iArt = lsTablas.Count - 1
            sbPoneLocation("ARTICULOS_ALMACEN") : IArAl = lsTablas.Count - 1
            sbPoneLocation("BANCOS", "Codigo") : IBan = lsTablas.Count - 1
            sbPoneLocation("BAREMOS_PAGO") : IBPa = lsTablas.Count - 1
            sbPoneLocation("CABECERA_ALBARANES", "TipoDoc,Serie,LetraSerie,Numero") : Icab = lsTablas.Count - 1
            sbPoneLocation("CABECERA_OF", "NumeroOF") : iCOF = lsTablas.Count - 1
            sbPoneLocation("CABECERA_OFERTAS", "Serie,Numero,Sufijo") : iCOfe = lsTablas.Count - 1
            sbPoneLocation("CABECERA_PED_CLIENTES", "Año,Serie,Numero") : iCPCli = lsTablas.Count - 1
            sbPoneLocation("CABECERA_PED_PROVEEDORES", "Año,Serie,Numero") : iCPPro = lsTablas.Count - 1
            sbPoneLocation("CABECERA_RECEPCIONES", "Numero,Proveedor") : iCRec = lsTablas.Count - 1
            sbPoneLocation("CABECERA_TRANSFORMADOS", "") : iCabTrans = lsTablas.Count - 1
            sbPoneLocation("CABECERAETIQUETAS") : iCEti = lsTablas.Count - 1
            sbPoneLocation("CARENADOS") : iCar = lsTablas.Count - 1
            sbPoneLocation("CERTIFICADOS") : iCert = lsTablas.Count - 1
            sbPoneLocation("CERTIFICADOS_IIS") : iCertiII = lsTablas.Count - 1
            sbPoneLocation("CLIENTES", "Codigo") : iCli = lsTablas.Count - 1
            sbPoneLocation("CLIENTES_99999") : iClie99999 = lsTablas.Count - 1
            sbPoneLocation("COBROS") : Icobros = lsTablas.Count - 1
            sbPoneLocation("COMPAÑIAS_RIESGO", "Codigo") : iCRi = lsTablas.Count - 1
            sbPoneLocation("COMPRAS_ARTICULOS_PROVEEDORES", "Codigo,Referencia") : IcomArtProv = lsTablas.Count - 1
            sbPoneLocation("COMPRAS_PROVEEDORES", "Codigo") : IcomprasProv = lsTablas.Count - 1
            sbPoneLocation("CONCEPTOS_RECHAZOS") : iCRech = lsTablas.Count - 1
            sbPoneLocation("CONCEPTOS_REPARACIONES") : iCRep = lsTablas.Count - 1
            sbPoneLocation("CONFIG_BUSQUEDAS") : iCBus = lsTablas.Count - 1
            sbPoneLocation("CONFIG_GRID") : iCGrid = lsTablas.Count - 1
            sbPoneLocation("CONFIG_IMPRESORAS") : iCImp = lsTablas.Count - 1
            sbPoneLocation("CONFIG_INFORMES") : iCInf = lsTablas.Count - 1
            sbPoneLocation("CONFIG_LISTADOR") : iCLis = lsTablas.Count - 1
            sbPoneLocation("CONFIGURACION_PASE_SICONTA") : iConfigSiconta = lsTablas.Count - 1
            sbPoneLocation("CONTACTOS_CLIENTES") : iCCli = lsTablas.Count - 1
            sbPoneLocation("CONTACTOS_PROVEEDORES") : iCPro = lsTablas.Count - 1
            sbPoneLocation("CONTACTOS_REPARACIONES") : iConRep = lsTablas.Count - 1
            sbPoneLocation("CONTADOR_NSERIE") : iCNSerie = lsTablas.Count - 1
            sbPoneLocation("DEBITOS") : Idebitos = lsTablas.Count - 1
            sbPoneLocation("DESTINO_PEDIDOS") : iDestinoPedidos = lsTablas.Count - 1
            sbPoneLocation("DETALLE_ALBARANES") : Idet = lsTablas.Count - 1
            sbPoneLocation("DETALLE_OFERTAS") : iDOfe = lsTablas.Count - 1
            sbPoneLocation("DETALLE_PED_CLIENTES") : iDPCli = lsTablas.Count - 1
            sbPoneLocation("DETALLE_PED_PROVEEDORES") : iDPPro = lsTablas.Count - 1
            sbPoneLocation("DETALLE_RECEPCIONES") : iDRec = lsTablas.Count - 1
            sbPoneLocation("DETALLE_TRANSFORMADOS") : IDetTrans = lsTablas.Count - 1
            sbPoneLocation("DEVOLUCIONES_PROVEEDOR") : iDevPro = lsTablas.Count - 1
            sbPoneLocation("DIRECIONES_FACE") : iDirFace = lsTablas.Count - 1
            sbPoneLocation("DIRECCIONES") : iDir = lsTablas.Count - 1
            sbPoneLocation("DIRECIONES_EMPRESA") : iDirEmpre = lsTablas.Count - 1
            sbPoneLocation("DTOS_CANTIDAD") : iDtCan = lsTablas.Count - 1
            sbPoneLocation("DTOS_CLIENTE_ARTICULO") : iDtCliArt = lsTablas.Count - 1
            sbPoneLocation("DTOS_FAMILIA_CLIENTE") : iDtFaCli = lsTablas.Count - 1
            sbPoneLocation("EMAILS_ENVIADOS") : iEEnv = lsTablas.Count - 1
            sbPoneLocation("EMISORES") : iEmi = lsTablas.Count - 1
            sbPoneLocation("EMPRESAS", "Codigo") : iOrg = lsTablas.Count - 1
            sbPoneLocation("ESCANDALLO_ARTICULOS") : iEArt = lsTablas.Count - 1
            sbPoneLocation("ESCANDALLO_OF") : iEOF = lsTablas.Count - 1
            sbPoneLocation("ESCANDALLO_VENTA") : iEVta = lsTablas.Count - 1
            sbPoneLocation("FACE") : iFace = lsTablas.Count - 1
            sbPoneLocation("FACTURAS_AEAT") : iFacAeat = lsTablas.Count - 1
            sbPoneLocation("FACTURAS_AEAT", "", vAnoCurso - 1) : iFacAeat1 = lsTablas.Count - 1
            sbPoneLocation("FAMILIAS", "Codigo") : iFam = lsTablas.Count - 1
            sbPoneLocation("FORMAS_PAGO", "Codigo") : iFPa = lsTablas.Count - 1
            sbPoneLocation("IDENTIFICACION_ALUMINIO") : iIDAlu = lsTablas.Count - 1
            sbPoneLocation("IMPRESION_ETIQUETAS") : iImpEti = lsTablas.Count - 1
            sbPoneLocation("IVAS", "Codigo") : iIVA = lsTablas.Count - 1
            sbPoneLocation("IVAS_ANTERIORES", "Codigo") : iIVAa = lsTablas.Count - 1
            sbPoneLocation("LOTES") : iLot = lsTablas.Count - 1
            sbPoneLocation("MATERIAL_REPARACIONES") : iMRep = lsTablas.Count - 1
            sbPoneLocation("MOVIMIENTOS_DESECHOS") : iMDes = lsTablas.Count - 1
            sbPoneLocation("MOVIMIENTOS_FABRICACION") : iMFab = lsTablas.Count - 1
            sbPoneLocation("MOVIMIENTOS_NSERIE") : iMNSerie = lsTablas.Count - 1
            sbPoneLocation("NUMERADOR_DOCUMENTOS") : iNDoc = lsTablas.Count - 1
            sbPoneLocation("NUMERADOR_DOCUMENTOS_EJERCICIO") : iNDocE = lsTablas.Count - 1
            sbPoneLocation("NSERIE_REPARACIONES") : iNSerRep = lsTablas.Count - 1
            sbPoneLocation("OFERTAS_99999") : iOfe99999 = lsTablas.Count - 1
            sbPoneLocation("PAISES", "Codigo") : iPais = lsTablas.Count - 1
            sbPoneLocation("PLANTILLA_COMPRAS") : iPCom = lsTablas.Count - 1
            sbPoneLocation("PRODUCTOS", "Codigo") : iProductos = lsTablas.Count - 1
            sbPoneLocation("PRODUCTOS_ADICIONALES") : iPAd = lsTablas.Count - 1
            sbPoneLocation("PRODUCTOS_COMERCIALES") : iPCo = lsTablas.Count - 1
            sbPoneLocation("PRODUCTOS_OPCIONALES") : iPOp = lsTablas.Count - 1
            sbPoneLocation("PROVEEDORES", "Codigo") : iPro = lsTablas.Count - 1
            sbPoneLocation("RECIBOS") : iGiros = lsTablas.Count - 1
            sbPoneLocation("RECUENTOS") : iRecu = lsTablas.Count - 1
            sbPoneLocation("RECUENTOS_TEMPORALES") : iRecTmp = lsTablas.Count - 1
            sbPoneLocation("REFERENCIAS_CLIENTES") : iRefCli = lsTablas.Count - 1
            sbPoneLocation("REGISTRO_RECHAZOS", "") : iRechazo = lsTablas.Count - 1
            sbPoneLocation("REGULARIZA_PMC") : IregulaPmc = lsTablas.Count - 1
            sbPoneLocation("REPARACIONES") : iRep = lsTablas.Count - 1
            sbPoneLocation("RESIDUOS") : iRes = lsTablas.Count - 1
            sbPoneLocation("RESUMEN_FACTURACION") : IResu = lsTablas.Count - 1
            sbPoneLocation("SECTORES", "Codigo") : iSec = lsTablas.Count - 1
            sbPoneLocation("SEGUIMIENTO_ALBARANES") : IseguiAlba = lsTablas.Count - 1
            sbPoneLocation("STOCK_LOTES") : iStLot = lsTablas.Count - 1
            sbPoneLocation("TARIFAS", "Codigo") : iTar = lsTablas.Count - 1
            sbPoneLocation("TARIFAS_PRECIOS") : iPre = lsTablas.Count - 1
            sbPoneLocation("TESTER") : ITes = lsTablas.Count - 1
            sbPoneLocation("TIPOSPAGO", "Codigo") : iTPag = lsTablas.Count - 1
            sbPoneLocation("TRABAJOS_REPARACIONES", "") : iTRep = lsTablas.Count - 1
            sbPoneLocation("TRASPASOS_ALMACEN", "Numero,Linea") : iTAl = lsTablas.Count - 1
            sbPoneLocation("VENDEDORES", "Codigo") : iVen = lsTablas.Count - 1
            sbPoneLocation("VENTAS_ARTICULOS") : IvtaArticulos = lsTablas.Count - 1
            sbPoneLocation("VENTAS_ARTICULOS_CLIENTES", "Codigo,Referencia,Almacen") : IvtaArtiCli = lsTablas.Count - 1
            sbPoneLocation("VENTAS_ARTICULOS_VENDEDORES", "Codigo,Referencia,Almacen") : IvtaArtiVen = lsTablas.Count - 1
            sbPoneLocation("VENTAS_CLIENTES", "Codigo,Almacen") : IvtaClientes = lsTablas.Count - 1
            sbPoneLocation("VENTAS_VENDEDORES", "Codigo,Almacen") : IvtaVendedor = lsTablas.Count - 1
            sbPoneLocation("ZONAS", "Codigo") : iZon = lsTablas.Count - 1
            '=======================================================================================================================



            '=======================================================================================================================
            'Inicializar los tambores auxiliares 
            '=======================================================================================================================
            vInicioAuxiliares = lsTablas.Count
            sbPoneLocation("Auxiliar") : iAux1 = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAux2 = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAux3 = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxBusca = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxLis = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxStk = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxStkLot = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxLot = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxCli = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxStkPR = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxStkPS = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxEsc = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxPmc = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxDet = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxRecDet = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxPedDet = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxOfeDet = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxUltp = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iABC = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iAuxAeat = lsTablas.Count - 1
            sbPoneLocation("Auxiliar") : iMailMerge = lsTablas.Count - 1
            '=======================================================================================================================

            tmpTabla = Nothing

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.Message, ex.ToString)
        End Try

        tmpTablas = Nothing
        vListaTablasBD = Nothing

        lsTablas(iOrg).DesBloquearRegistro_PorIdentificador_Todas(vIdentificadorBloqueos)



        '====================================================================================================
        'COMPROBAR SI HAY ACTUALIZACIONES DE TABLAS
        '====================================================================================================
        Try
            sbActualizarTablas()
        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.Message, "[Actualizar tablas] - " & ex.ToString)
        End Try
        '====================================================================================================

    End Sub

    'DEVUELVE 'FALSE' SI NO SE PUDO CREAR LA TABLA
    Public Function fnCrearTablaIntermedia(pTipoTabla As String) As Boolean
        Dim ips As New SicoClases.General.Red.clsRedLocal()
        Dim vSQL As String = ""
        Dim vNombreTabla As String = "[" & vCodEmpre & pTipoTabla & ips.ConfiguracionTarjetaRed_Default("") & "]"
        Dim vIndiceTabla As Short = 0

        ips = Nothing

        fnCrearTablaIntermedia = False

        vNombreTabla = vNombreTabla.Replace(".", "")

        Try

            '================================================================================================================
            'ELIMINAR LA TABLA EXISTENTE
            '================================================================================================================
            If fnExisteTabla(vNombreTabla) = True Then 'Comprobar si existe la tabla
                If lsTablas(0).Ejecuta_SQL_Conexion("TRUNCATE TABLE " & vNombreTabla) = False Then
                    sbGrabarSicoLog("modConexionSQL", lsTablas(0).ErrorMsg, "[vNombreTabla=" & vNombreTabla & "]")
                    MsgBox("Error al eliminar la tabla intermedia '" & vNombreTabla & "'.", MsgBoxStyle.Critical)
                    Exit Function
                End If

                If lsTablas(0).Ejecuta_SQL_Conexion("DROP TABLE " & vNombreTabla) = False Then
                    sbGrabarSicoLog("modConexionSQL", lsTablas(0).ErrorMsg, "[vNombreTabla=" & vNombreTabla & "]")
                    MsgBox("Error al eliminar la tabla intermedia '" & vNombreTabla & "'.", MsgBoxStyle.Critical)
                    Exit Function
                End If
            End If
            '================================================================================================================



            '================================================================================================================
            'CREAR LA TABLA
            '================================================================================================================
            vSQL = "CREATE TABLE " & vNombreTabla & " ("
            vSQL = vSQL & "Id int IDENTITY(1,1) NOT NULL,"

            Select Case pTipoTabla
                Case strIntermedias.tABC 'seguimiento articulos                                                        
                    vIndiceTabla = iABC
                    vSQL = vSQL & "Fecha numeric(8,0),"
                    vSQL = vSQL & "Movimiento nchar(2),"
                    vSQL = vSQL & "Documento nvarchar(20),"
                    vSQL = vSQL & "Unidades numeric(14,4),"
                    vSQL = vSQL & "Almacen nChar(2))"

                Case strIntermedias.tABlOTES 'seguimiento lotes
                    vIndiceTabla = iABCLOTES
                    vSQL = vSQL & "Referencia nvarchar(15),"
                    vSQL = vSQL & "Descripcion nvarchar(60),"
                    vSQL = vSQL & "Lote nvarchar(20),"
                    vSQL = vSQL & "Entradas numeric(14,4),"
                    vSQL = vSQL & "Salidas numeric(14,4),"
                    vSQL = vSQL & "Ventas numeric(14,4),"
                    vSQL = vSQL & "Abonos numeric(14,4),"
                    vSQL = vSQL & "Stock_Inicial numeric(14,4))"


                Case Else
                    vSQL = ""
                    MsgBox("Estructura no definida para la tabla intermedia '" & pTipoTabla & "'.", MsgBoxStyle.Critical)
            End Select

            If vSQL <> "" Then

                If IsNothing(lsTablas(vIndiceTabla)) Then
                    lsTablas(vIndiceTabla) = New SicoBBDD.BBDD.SQLServerBloqueos()
                    sbConfigurarTabla(lsTablas(vIndiceTabla), "Auxiliar", "Id", "")
                End If

                If lsTablas(0).Ejecuta_SQL_Conexion(vSQL) = True Then
                    fnCrearTablaIntermedia = True
                    sbConfigurarTablaInternmedia(vIndiceTabla, vNombreTabla, "Id")

                Else
                    fnCrearTablaIntermedia = False
                    sbGrabarSQLlog(lsTablas(0), "modConexionSQL", "[vNombreTabla=" & vNombreTabla & "]")
                    MsgBox("Error al crear tabla intermedia '" & vNombreTabla & "'." & vbCrLf & lsTablas(0).ErrorMsg)
                End If
            End If
            '================================================================================================================

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.ToString, "[pTipoTabla=" & pTipoTabla & "]")
        End Try

    End Function

    Public Sub sbConfigurarTablaInternmedia(ByRef vIndexConexion As Integer, vNombreTabla As String, Optional vCampoCodigo As String = "Id", Optional vCampoOrden As String = "", Optional vCampos As String = "*", Optional vFiltro As String = "")

        Try

            '===================================================================================================================
            'ESTABLECER CONEXION
            '===================================================================================================================
            If lsTablas(vIndexConexion).EstadoConexion = SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                lsTablas(vIndexConexion).CadenaConexion = vConfig.CadenaConexion
                Try
                    lsTablas(vIndexConexion).sqlConn = sqlConexion
                Catch ex As Exception
                    sbGrabarSQLlog(lsTablas(vIndexConexion), "modConexionSQL")
                    MsgBox("Error al abrir la conexión." & vbCrLf & vbCrLf & lsTablas(vIndexConexion).Status & " - " & lsTablas(vIndexConexion).ErrorMsg, MsgBoxStyle.Critical)
                    Exit Sub
                End Try
            End If
            '===================================================================================================================

            With lsTablas(vIndexConexion)
                .Tabla = vNombreTabla
                .CampoCodigo = vCampoCodigo
                .IdBloqueo = vIdentificadorBloqueos
                If vCampoOrden = "" Then
                    .Ordenacion = vCampoCodigo
                Else
                    .Ordenacion = vCampoOrden
                End If
                .Campos = vCampos
                .Filtro = vFiltro
            End With

            sbAbreTabla(vIndexConexion)

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.ToString)
        End Try

    End Sub

    'EJECUTAR ACTUALIZACIONES DE TABLAS
    Public Sub sbActualizarTablas()

        '=======================================================================================================================
        'BUSCAR ACTUALIZACIONES DE TABLAS
        '=======================================================================================================================
        Try

            Dim vActualizaciones As String() = IO.Directory.GetFiles(vDirectorio, "*.sic", IO.SearchOption.TopDirectoryOnly)
            Array.Sort(vActualizaciones)
            Dim sProp As New SicoBBDD.BBDD.SQLPropiedades(sqlConexion)
            For a As Short = 0 To vActualizaciones.Length - 1
                If sProp.Ejecutar_Script_Fichero(vActualizaciones(a)) = False Then
                    sbGrabarSicoLog("modConexionSQL", "Error al ejecutar actualización " & sProp.ErrorMsg, "[archivo=" & vActualizaciones(a) & "]")
                    MsgBox("Error al ejecutar archivo de actualización" & vbCrLf & "'" & vActualizaciones(a) & "'" & vbCrLf & vbCrLf & sProp.ErrorMsg, MsgBoxStyle.Critical)
                Else
                    sbGrabarAccionUsuario("modConexionSQL", "Actualización ejecutada correctamente.", vCodOper, "[Archivo=" & vActualizaciones(a) & "]")
                End If
                IO.File.Delete(vActualizaciones(a))
            Next
            sProp = Nothing

        Catch ex As Exception
            sbOnERROR("modRutinasSQL", ex.Message, ex.ToString)
        End Try
        '=======================================================================================================================



        '=======================================================================================================================
        'ACTUALIZAR CAMPOS
        '=======================================================================================================================        
        sbCrearCampo(lsTablas(iCli).Tabla_Parseada, "TipoCuenta", eTiposDatos.nVarchar, 1, 0, "") 'D1-98
        sbCrearCampo(lsTablas(iArt).Tabla_Parseada, "ExentoExpedicion", eTiposDatos.Bit, 0, 0, "false") 'D1-99
        sbCrearCampo(lsTablas(iRep).Tabla_Parseada, "Numero_Reparacion", eTiposDatos.nVarchar, 16, 0, "") 'D-202
        sbCrearCampo(lsTablas(iNDocE).Tabla_Parseada, "UltNumS", eTiposDatos.nVarchar, 6, 0, "")
        sbCrearCampo(lsTablas(iNDocE).Tabla_Parseada, "NumSIni", eTiposDatos.Bit, 0, 0, "false")
        sbCrearCampo(lsTablas(iNDocE).Tabla_Parseada, "AlmacenDeposito", eTiposDatos.nVarchar, 2, 0, "")
        sbCrearCampo(lsTablas(Idet).Tabla_Parseada, "AlmacenDeposito", eTiposDatos.nVarchar, 2, 0, "")
        sbCrearCampo(lsTablas(iIDAlu).Tabla_Parseada, "FechaHoraTest", eTiposDatos.nVarchar, 15, 0, "")
        sbCrearCampo(lsTablas(Icobros).Tabla_Parseada, "Extension_Giro", eTiposDatos.nVarchar, 2, 0, "")
        sbCrearCampo(lsTablas(Icobros).Tabla_Parseada, "Cobro_Remesa", eTiposDatos.Bit, 0, 0, "false")
        sbCrearCampo(lsTablas(iOrg).Tabla_Parseada, "Cobrar_Remesas", eTiposDatos.Bit, 0, 0, "false")
        sbCrearCampo(lsTablas(iArt).Tabla_Parseada, "TextoEti_Adicionales", eTiposDatos.nVarchar, 3, 0, "") 'Eduardo
        sbCrearCampo(lsTablas(iArt).Tabla_Parseada, "TextoEti_Opcionales", eTiposDatos.nVarchar, 3, 0, "") 'Eduardo
        sbCrearCampo(lsTablas(iCli).Tabla_Parseada, "FraIvaPais", eTiposDatos.Bit, 0, 0, "false") 'Eduardo
        sbCrearCampo(lsTablas(iIVA).Tabla_Parseada, "Pais", eTiposDatos.nChar, 2, 0, "ES") 'Eduardo
        sbCrearCampo(lsTablas(iIVA).Tabla_Parseada, "Codigo_Contabilidad", eTiposDatos.nVarchar, 2, 0, "") 'Eduardo
        sbCrearCampo(lsTablas(iIVA).Tabla_Parseada, "Codigo_ContabilidadRec", eTiposDatos.nVarchar, 2, 0, "") 'Eduardo
        sbCrearCampo(lsTablas(iIVAa).Tabla_Parseada, "Pais", eTiposDatos.nChar, 2, 0, "ES") 'Eduardo
        sbCrearCampo(lsTablas(iIVAa).Tabla_Parseada, "Codigo_Contabilidad", eTiposDatos.nVarchar, 2, 0, "") 'Eduardo
        sbCrearCampo(lsTablas(iIVAa).Tabla_Parseada, "Codigo_ContabilidadRec", eTiposDatos.nVarchar, 2, 0, "") 'Eduardo
        sbCrearCampo(lsTablas(Icab).Tabla_Parseada, "Pais", eTiposDatos.nVarchar, 2, 0, "ES") 'Eduardo
        sbCrearCampo(lsTablas(Icab).Tabla_Parseada, "UsarIvaPais", eTiposDatos.Bit, 0, 0, "false") 'Eduardo
        sbCrearCampo(lsTablas(IResu).Tabla_Parseada, "Pais", eTiposDatos.nVarchar, 2, 0, "ES") 'Eduardo
        sbCrearCampo(lsTablas(IResu).Tabla_Parseada, "UsarIvaPais", eTiposDatos.Bit, 0, 0, "false") 'Eduardo
        sbCrearCampo(lsTablas(iCPCli).Tabla_Parseada, "Pais", eTiposDatos.nVarchar, 2, 0, "ES") 'Eduardo
        sbCrearCampo(lsTablas(iCPCli).Tabla_Parseada, "UsarIvaPais", eTiposDatos.Bit, 0, 0, "false") 'Eduardo
        '=======================================================================================================================

    End Sub

#End Region



End Module
