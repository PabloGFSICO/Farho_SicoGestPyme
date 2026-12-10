
Module modSicoGest



#Region "Definiciones"
    Public vVersion As String = IO.File.GetLastWriteTime(Application.StartupPath() & "\" & My.Application.Info.AssemblyName & ".exe").Year & "." & IO.File.GetLastWriteTime(Application.StartupPath() & "\" & My.Application.Info.AssemblyName & ".exe").Month & "." & IO.File.GetLastWriteTime(Application.StartupPath() & "\" & My.Application.Info.AssemblyName & ".exe").Day

    'Public frmImpresoras As New frmDialogoImpresion() '#BORRAR#
    Public vRegResiduos As DataRow
    Public vDirectorio As String 'Directorio de la aplicacion
    Public vDirectorioTemp As String = System.IO.Path.GetTempPath() 'Directorio temporal (C:\Documents and Settings\pablo\Configuración local\Temp)
    Public vDirectorioSiconta As String 'Directorio de Siconta
    Public vPosition As Integer
    Public VienedeAlbaranes As Boolean
    Public vEnvioEmail As String = ""
    Public vEmailCliente As String = ""
    Public vEmailProveedor As String = ""
    Public VCodigoEmail As String = ""
    Public vCopiaDtosFam As Boolean = False
    Public listaPreciosActualizados As List(Of String)
    Public vParametro As String = "" 'parametro de inicio 
    '=================================================================================================================================
    'Variables para versión DEMO
    '=================================================================================================================================
    Public Const vRegistrosDEMO = 10 'Nº maximo registros para DEMO
    '=================================================================================================================================

    '=================================================================================================================================
    'Archivos INI
    '=================================================================================================================================
    Public vNombreINIDatos As String = My.Application.Info.AssemblyName & ".ini"
    Public vINIDatos As New SicoClases.Ficheros.clsINIs 'SicoGestPyme.ini
    Public vINIEmpresa As New SicoClases.Ficheros.clsINIs '[EMPRESA]Sico.ini
    Public vINILocal As New SicoClases.Ficheros.clsINIs '[EQUIPO].ini
    Public vINISico As New SicoClases.Ficheros.clsINIs 'Sico.ini
    '=================================================================================================================================

    '=================================================================================================================================
    'VARIABLES PARA TECLADO TACTIL
    '=================================================================================================================================
    Structure strTeclado
        Public CadenaTecleo As String
        Public PulsacionTeclado As Boolean
        Public TeclaLibre As String
        Public TipoTeclado As SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado
    End Structure
    Public vTeclado As strTeclado
    '=================================================================================================================================

    ''=================================================================================================================================
    ''Configuracion del correo del usuario
    ''=================================================================================================================================
    'Structure strConfigEmail
    '    Public Email As String
    '    Public ServidorSMTP As String
    '    Public ConexionSSL As Boolean
    '    Public PuertoSMTP As String
    '    Public Acuserecibo As Boolean
    '    Public UsuarioCorreo As String
    '    Public ClaveCorreo As String
    '    Public DatosEnvioPedidosCliente As strDatosPredefinidosDocEmail
    '    Public DatosEnvioPedProveedores As strDatosPredefinidosDocEmail
    '    Public DatosEnvioAlbaranes As strDatosPredefinidosDocEmail
    '    Public DatosEnvioFacturas As strDatosPredefinidosDocEmail
    '    Public EmailGeneral As String 'email utilizado para enviar avisos LOPD
    '    Public UsuarioGeneral As String 'usuario del email de avisos LOPD
    '    Public PassGeneral As String 'clave del email de avisos LOPD
    'End Structure
    'Public vCorreo As strConfigEmail
    ''=================================================================================================================================




    '=================================================================================================================================
    'Configuraciones Generales
    '=================================================================================================================================
    Structure strConfiguraciones
        Public CadenaConexion As String
        Public VerRiesgo As Boolean
        Public PlazoEntregaOfer As String           'Plazo entrega por defecto para ofertas
        Public PlazoValidezOfer As String           'Plazo validez por defecto para ofertas
        Public ImprimirTickets As Boolean           'Indica si se imprimen Tickets
        Public ImprimirAlbaranA5 As Boolean         'Impresión de albaranes en A5
        Public ImprimirFacturaContadoA5 As Boolean  'Impresión de Facturas de Contado en A5
        Public CargosLineasCompras As Boolean       'Indica si se incluyen los cargos (portes/Dtos) en el importe de cada linea de compra 
        Public UltimosPrecios As Integer            'Nº de últimos Precios Venta a mostrar
        Public AlmacenDef As String                 'Almacén por defecto
        Public SerieDef As String                   'Serie por defecto
        Public SerieReparaciones As String          'Serie para reparaciones
        Public SistemaFiscalInternacional As Boolean 'Sistema fiscal internacional
        Public FechaIniEjercicio As Integer         'Fecha inicio ejercicio fiscal
        Public FechaFinEjercicio As Integer         'Fecha fin ejercicio fiscal
        Public Centro As String                   'Centro de Trabajo
        Public LogoInformes As String
        Public LogoMenu As String
        Public vDisgitosReferencia As String
        Public DigitosCtaContable As Short
        Public vImpominimoFacturar As Double
        Public vTipoVencimientos As String 'D=Dias / M=Meses
        Public GrabarCobros_Remesas As Boolean 'grabar cobros al remesar documentos
        Public ClaveConfig As String 'clave para configuraciones en equipos de fabricacion
        Public ClaveApagado As String 'clave para apagado en equipos de fabricacion

        '---- Locales por equipo -------------
        Public RutaRemoto As String 'ruta aplicación control remoto
        Public ImpresoraRFID As String 'ultima impresora RFID utilizada por cada equipo (para proponerla por defecto)
        Public ImpresionRFID As Boolean  'solo para embalaje 
        '-------------------------------------

        '---- Configuraciones generales (sin empresa) ------
        Public HoraCierreSicoGest As String 'hora para cierre automático de SicoGest (0=Hora inicio cierre | (1)=Hora fin Cierre).
        Public LineasHojaConsignacion As Short 'nº de lineas del detalle de la Hoja de Consignacion
        Public ControlColaEmbalaje As Boolean
        Public GrabarRFID_EtiquetaEmbalaje As Boolean 'Indica si se graba RFID en etiqueta de embalaje
        Public GrabarRFID_EtiquetaCarenado As Boolean 'Indica si se graba RFID en etiqueta de carenado
        Public GrabarRFID_EtiquetaEmisor As Boolean 'Indica si se graba RFID en etiqueta de emisor
        Public GrabarRFID_EtiquetaPcomercial As Boolean 'Indica si se graba RFID en etiqueta de Producto Comercial
        Public Imprimir_Etiqueta_Carenado As Boolean 'indica si se imprime etiqueta para el carenado
        Public Lectura_Carenado_Requerida As Boolean 'indica si se obliga a leer etiqueta de carenado
        '---------------------------------------------------
    End Structure
    Public vConfig As strConfiguraciones
    '=================================================================================================================================

    '=================================================================================================================================
    'Configuracion de Decimales
    '=================================================================================================================================
    Structure strConfigDecimales
        Public Venta As Short
        Public Costo As Short
        Public TotLineaVenta As Short
        Public Unidades As Short
        Public MascaraUnidades As String
    End Structure
    Public vDecimales As strConfigDecimales
    '=================================================================================================================================



    '#borrar# - PASAO A modRutinas
    ''=================================================================================================================================
    ''Datos predefinidos para el envio de documentos por email
    ''=================================================================================================================================
    'Structure strDatosPredefinidosDocEmail
    '    Public NumeroEnAsunto As Boolean
    '    Public CC As String
    '    Public CCO As String
    '    Public Asunto As String
    '    Public Mensaje As String
    'End Structure
    ''=================================================================================================================================

    ''=================================================================================================================================
    ''Configuracion del correo del usuario
    ''=================================================================================================================================
    'Structure strConfigEmail
    '    Public Email As String
    '    Public ServidorSMTP As String
    '    Public ConexionSSL As Boolean
    '    Public PuertoSMTP As String
    '    Public Acuserecibo As Boolean
    '    Public UsuarioCorreo As String
    '    Public ClaveCorreo As String
    '    Public DatosEnvioOfertas As strDatosPredefinidosDocEmail
    '    Public DatosEnvioPedProveedores As strDatosPredefinidosDocEmail
    '    Public DatosEnvioAlbaranes As strDatosPredefinidosDocEmail
    '    Public DatosEnvioFacturas As strDatosPredefinidosDocEmail
    '    Public EmailGeneral As String 'email utilizado para enviar avisos LOPD
    '    Public UsuarioGeneral As String 'usuario del email de avisos LOPD
    '    Public PassGeneral As String 'clave del email de avisos LOPD
    'End Structure
    'Public vCorreo As strConfigEmail
    ''=================================================================================================================================
    '#borrar# - PASAO A modRutinas



    '=================================================================================================================================

    '=================================================================================================================================
    'LOTE SELECCIONADO
    '=================================================================================================================================
    Structure strLote
        Public Lote As String
        Public FechaCad As String
        Public FechaLote As String
        Public BienedeCompras As Boolean
    End Structure
    Public vLote As strLote
    '=================================================================================================================================

    '=================================================================================================================================
    ' RESIDUOS
    '=================================================================================================================================
    Structure TipoVerde
        Public Codigo As String
        Public Descripcion As String
        Public Unidades As Double
        Public Precio As Double
        Public ImporteTipo As Double
    End Structure

    '===============================================================================
    'DEFINICION TIPOS ARTICULOS
    '===============================================================================
    'VALORES
    Structure strTiposProductosConstantes
        Public Const cProductoTerminado = "TR"
        Public Const cProductoComercial = "CO"
        Public Const cProductoIntermedio = "IN"
        Public Const cProductoIntermedioComer = "IC"
        Public Const cMateriaPrima = "MP"
    End Structure

    'ARRAY
    Public Structure strTiposArticulos
        Dim Codigo As String
        Dim Descripcion As String
    End Structure
    Public arrTiposArticulos() As strTiposArticulos
    '===============================================================================


    '===============================================================================
    'DEFINICION SUB-TIPOS ARTICULOS
    '===============================================================================
    'VALORES
    Structure strSubTiposProductosConstantes
        Public Const cComponenteEmbalaje = "CE"
        Public Const cAceite = "A"
        Public Const cCarenado = "C"
        Public Const cOtros = "O"
        Public Const cConjuntoAluminio = "CA"
    End Structure

    'ARRAY
    Public Structure strSubTipoArticulos
        Dim Codigo As String
        Dim Descripcion As String
    End Structure
    Public arrSubTipoArticulos() As strSubTipoArticulos
    '===============================================================================



    ' ====== Variables para Cobros de Facturas =====
    Public Structure eDtosDebito
        Dim Factura As String
        Dim Fecha As String
        Dim Cliente As String
        Dim Importe As Double
        Dim IdDebito As String
        Dim Anio As String
        Dim LetraSerie As String
    End Structure
    Public vDtosDebito As eDtosDebito


    Public Idx As Integer
    Public ImporteRecicla As Double, ImporteAcu As Double, SumaReciclaje As Double, SumaAcumulado As Double, SumaTotalReciclaje As Double
    Public vVaciaReciclaje As Boolean = True
    Public ImprePverde As Boolean

    Public sCsb As String
    Public sAdeudoFinanciado As String

    '=================================================================================================================================
    Public TextoLargo As String
    Public DescriLarga As String
    Public vNumeroOferta As String = ""
    Public vNumeroPedido As String = ""
    Public vDestinoOfertas As String = ""
    Public vNumeroRecepcion As String = ""
    Public TraspasaDestionos() As String
    Public oExcel As Object
    Public oBook As Object
    Public oSheet As Object
    Public vAñoUsuario As String = ""
    Public vArchivosTenmporales As String = "C:\Sicotemporal"

    ' ================================================================================================
    ' Regulariza Almacén
    ' ================================================================================================

    Public vSQLLectura As SqlClient.SqlDataReader
    Public vSQLLectura1 As SqlClient.SqlDataReader
    Public vSQLLecturaDeta As SqlClient.SqlDataReader
    Public vSQLLecturaEsca As SqlClient.SqlDataReader

    Public vSQL As String = ""
    Public vSQL1 As String = ""
    Public vFiltroAlmacen As String = ""
    Public vFiltroReferencia As String = ""
    Public vFiltroCantidad As String = ""
    Public vTipo As Integer
    Public VregInter As DataRow
    Public VregCabeRec As DataRow
    Public VregArticulo As DataRow
    Public vExis As Boolean = False
    Public vPortes As Double, vDescuentos As Double, vTotalDocumento As Double, vCosto As Double, vCto As Double, vPt1 As Double
    Public vSumaCanti As Double
    Public vContador As Integer, vNumeroRegistros As Integer
    Public vAccesoDocumentos As String = ""

    ' ====================================================
    ' Variables para Listador
    ' =====================================================
    Public Structure eListador
        Dim Impresora As String
        Dim PrintableArea As RectangleF
        Dim PaperSize As System.Drawing.Printing.PaperSize
        Dim PageMargin As System.Drawing.Printing.Margins ' Nuevo
    End Structure
    Public vImpresoraListador As eListador

    Public Structure eRiesgoCliente
        Dim ImporteAlbaranes As Double
        Dim ImporteFacturas As Double
        Dim ImporteAcumulado As Double
    End Structure

    Public vExisteSiconta As Boolean = False

    Structure strFacturasRectificativas
        Public Tipo_Ftra As String
        Public Num_Ftra As String
        Public Cliente_Ftra As String
        Public Nombre_Cliente As String
        Public Fecha_Ftra As String
    End Structure
    Public vFacturasReciticativas As strFacturasRectificativas

    Public Enum eEstadoPedidosClientes
        Pendiente = 0 '--Sin enviar a fabricación. Posibles cambios de estado: A Fabricación, A Expedición, Servido, Anulado.
        Servido = 1 '----Servido al cliente. No se permite ningún cambio de estado.
        Anulado = 2 '----No se permite ningún cambio de estado.
        Fabricacion = 3 'Enviado el pedido a Fabricación. No se permite ningún cambio de estado. (Todavía no está creada la O.F.).
        Preparado = 4 '--Listo para la entrega. Posibles cambios de estado (Servido, anulado).
        Expedicion = 5 '-Listo para preparar. Posibles cambios de estado (Preparado, anulado).
        Fabricando = 6 '-Seleccionado desde fabricación para fabricar. Creada la orden de fabricación. Posibles cambios de estado: cuando finaliza la producción=En Expedición.
    End Enum

    Public Enum eEstadoReparaciones
        EnCurso = 0
        Desechado = 1 '(cerrada)
        EnviadoExpedicion = 2 '(cerrada)
        EnviadoAlmacen = 3 '(cerrada)
        Expedida = 4 'Cuando se finaliza la expedición. (Cerrada) 
        Abonada = 5 'documento de abono generado
        Despachada = 6 'Cuando se prefactura        
    End Enum


    Public Structure strDescripcionesEstadosPedidosClientes
        Public Const Pendiente = "PENDIENTE"
        Public Const Servido = "SERVIDO"
        Public Const Anulado = "ANULADO"
        Public Const Fabricacion = "EN FABRICACION"
        Public Const Preparado = "PREPARADO"
        Public Const Expedicion = "EN EXPEDICION"
        Public Const Fabricando = "FABRICANDO"
    End Structure

    Public Structure strParametrosInicio
        Public Const Alimentacion = "AL"
        Public Const Llenado = "LL"
        Public Const Tester = "TE"
        Public Const Embalaje = "EM"
        Public Const Carenados = "CA"
        Public Const VerificaActualizacion = "VERIFICAACT" 'verifica si hay actualizacion pendiente
    End Structure

    Public Structure strFasesRechazo
        Public Const Alimentacion = "AL"
        Public Const Llenado = "LL"
        Public Const Tester = "TE"
        Public Const Embalaje = "EM"
        Public Const Manual = "MA"
        Public Const Reparacion = "RE"
    End Structure

    Public Enum eTiposMovimientosNSerie
        EntradaCompra = 1
        SalidaDevolucionProveedor = 2
        SalidaVenta = 3
        AbonoVenta = 4
        SalidaReparacion_Expedicion = 5
        SalidaReparacion_Stock = 6
        SalidaReparacion_Desecho = 7
    End Enum

    Public Structure eIvas
        Public Codigo As String
        Public Pais As String
        Public DescripcionPais As String
    End Structure

    Public vTrasIva As eIvas

#End Region



#Region "carga papeles"
    Public Sub CargaImpresorasInicio()
        '===================================================================================================
        'CARGAR ETIQUETAS
        '===================================================================================================
        ImpresionEtiquetas.Etiquetas.InicializarEtiquetas()
        '===================================================================================================

    End Sub

#End Region



#Region "Funciones"
    Public Function fnAñoInicialConsulta(pFecha As Date) As Short
        'DEVUELVE EL AÑO INICIAL PARA FILTRAR EN CONSULTAS

        fnAñoInicialConsulta = Year(pFecha)

        Try

            If vConfig.SistemaFiscalInternacional = True Then
                If Month(pFecha) <= 3 Then
                    fnAñoInicialConsulta = Year(pFecha) - 1
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pFecha=" & pFecha & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnLeerTipoDoc(pTipo As String, Optional pImpresion As Boolean = False) As String

        fnLeerTipoDoc = ""

        Try

            If pImpresion = True Then
                Select Case pTipo
                    Case "A" : fnLeerTipoDoc = "ALB.ABONO"
                    Case "B" : fnLeerTipoDoc = "ALBARAN"
                    Case "C" : fnLeerTipoDoc = "CONTADO"
                    Case "D" : fnLeerTipoDoc = "FRA. RECTIFICATIVA"
                    Case "S" : fnLeerTipoDoc = "ALBARAN DEPOSITO"
                    Case "E", "F", "G" : fnLeerTipoDoc = "FACTURA"
                    Case "T" : fnLeerTipoDoc = "FRA. SIMPLIFICADA"
                    Case "R" : fnLeerTipoDoc = "FRA.SIMPLIFICADA RECTIFICATIVA"
                End Select
            Else
                Select Case pTipo
                    Case "A" : fnLeerTipoDoc = "Albarán Abono"
                    Case "B" : fnLeerTipoDoc = "Albarán Crédito"
                    Case "C" : fnLeerTipoDoc = "Albarán Contado"
                    Case "S" : fnLeerTipoDoc = "Albarán Deposito"
                    Case "D" : fnLeerTipoDoc = "Fra. Rectificativa"
                    Case "E" : fnLeerTipoDoc = "Factura Crédito"
                    Case "F" : fnLeerTipoDoc = "Factura Contado"
                    Case "T" : fnLeerTipoDoc = "Fra. Simplificada"
                    Case "R" : fnLeerTipoDoc = "Rectificativa Simp."
                End Select
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString, "[pTipo=" & pTipo & "]")
        End Try

    End Function

    Public Function fnBuscarAluminio(pNOF As String, Optional pCampoDevolver As String = "referencia") As String
        'BUSCAR LA REFERENCIA DEL ALUMINIO DENTRO DEL ESCANDALLO DE LA OF.
        'DEVUELVE LA REFERENCIA O CANTIDAD (según parametro)

        fnBuscarAluminio = ""

        Dim vReg As DataRow
        Dim vSQLSubTipo As String = "(select SubTipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.referencia)"
        'Se hace TOP 1 por si hay más de un aluminio en el escandallo (No debería. Debería estar controlado no permitir introducir más de un aluminio en el escandallo).
        Dim vSQL As String = "select TOP 1 " & pCampoDevolver & " FROM " & lsTablas(iEOF).Tabla_Parseada & " e where numeroOF='" & pNOF & "' and " & vSQLSubTipo & "='" & strSubTiposProductosConstantes.cConjuntoAluminio & "'"

        Try

            vReg = lsTablas(iEOF).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnBuscarAluminio = vReg(pCampoDevolver) 'referencia del conjunto de aluminio
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Public Function fnBuscarComponenteEscandallo(pTipo As String, pNOF As String, pAñoOF As String, Optional pCampoDevolver As String = "referencia") As String
        'BUSCAR LA Referencia/CantidadUnidad (según parametro) DEL TIPO DE COMPONENTE INDICADO DENTRO DEL ESCANDALLO DE LA OF.
        'pTipo = Uno de los valores de strSubTiposProductosConstantes 

        fnBuscarComponenteEscandallo = ""

        Dim vReg As DataRow
        Dim vSQLSubTipo As String = "(select SubTipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.referencia)"
        'Se hace TOP 1 por si hay más de un aluminio en el escandallo (No debería. Debería estar controlado no permitir introducir más de un aluminio en el escandallo).
        Dim vSQL As String = "select TOP 1 " & pCampoDevolver & " FROM [" & vCodEmpre & pAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] e where numeroOF='" & pNOF & "' and " & vSQLSubTipo & "='" & pTipo & "'"

        Try

            vReg = lsTablas(iEOF).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnBuscarComponenteEscandallo = vReg(pCampoDevolver) 'referencia del subTipo indicado
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Function


    Public Function fnHayEscandalloFabricado(pReferencia As String, pModelo As String, pFecha As String) As Boolean

        fnHayEscandalloFabricado = False

        Dim vReg As DataRow
        Dim vSQL As String = "select top 1 id from " & lsTablas(iEArt).Tabla_Parseada & " where Modelo='" & pModelo & "' and fecha=" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & " and referencia='" & pReferencia & "' and fabricado='True'"

        Try
            vReg = lsTablas(iEArt).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnHayEscandalloFabricado = True
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pReferencia=" & pReferencia & "][pFEcha=" & pFecha & "] - " & ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Public Function fnDatosEmpresaImprimibles() As String
        'NOMBRE COMERCIAL|RAZON SOCIAL|DIRECCION|C.POSTAL|POBLACION|PROVINCIA|NIF|TELEFONO|FAX|E-MAIL
        fnDatosEmpresaImprimibles = ""

        Try
            If lsTablas(iOrg).GetEqual("Codigo='" & vCodEmpre & "'") = True Then
                fnDatosEmpresaImprimibles = lsTablas(iOrg).Fila("NombreComercial") & "|" & lsTablas(iOrg).Fila("RazonSocial") & "|" & lsTablas(iOrg).Fila("Direccion") & "|" & lsTablas(iOrg).Fila("CP") & "|" & lsTablas(iOrg).Fila("Poblacion") & "|" & lsTablas(iOrg).Fila("Provincia") & "|" & lsTablas(iOrg).Fila("NIF") & "|" & lsTablas(iOrg).Fila("Telefono") & "|" & lsTablas(iOrg).Fila("Fax") & "|" & lsTablas(iOrg).Fila("EmailGeneral")
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message)
        End Try

    End Function

    'DEVUELVE EL CODIGO DE FORMA DE PAGO
    Public Function fnMirar_FormaPago_Cliente(pCliente As String, pImporte As Double) As String

        fnMirar_FormaPago_Cliente = ""

        Try

            fnAbreTablaAux(iAux3, IBPa, "fnMirar_FormaPago_Cliente")
            lsTablas(iAux3).Lector_Cargar("*", lsTablas(iAux3).Tabla, "cliente='" & pCliente & "' and HastaImporte>=" & Replace(pImporte, ",", "."), "HastaImporte")
            Do Until lsTablas(iAux3).Lector.Read = False
                fnMirar_FormaPago_Cliente = lsTablas(iAux3).Lector("FormaPago")
                Exit Do
            Loop
            lsTablas(iAux3).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message)
        End Try

    End Function

    Public Function fnGraba_Cobros(ByVal vTipo As String, ByVal vTipodoc As String, ByVal vAño As String, ByVal vSerie As String, ByVal vLetra As String, ByVal vNftra As String, ByVal vFechaFtra As Integer, ByVal vCliente As String, ByVal vImporte As Double, ByVal vLiquida As Boolean, ByVal vTipoCobro As String, ByVal vObservaciones As String, ByVal vId As String, Optional pExtGiro As String = "", Optional pCobroRemesa As Boolean = False) As Integer
        ' vId puede traer los siguiente valores:
        ' En blanco. Si es un cobro nuevo hecho desde el Cobro de Facturas Pendientes.
        ' # Si es un cobro que se hacer desde la Grabacion de Albaranes y Factruas.
        ' Un numero. Si es un cobro que existe para modificar desde el Cobro de Facturas Pendientes.

        Dim Inserta As Boolean = False
        Dim iId As Integer = 0

        Try
            If vId.Trim = "" Then
                ' Si viene en Blanco es porque es un cobro nuevo.
                lsTablas(Icobros).AddNew()
                Inserta = True

            ElseIf vId.Trim = "#" Then
                ' Si trae # es porque es un cobro nuevo desde Grabacion de Albaranes o Facturas.
                ' En este caso solo habra un cobro y la manera de buscarlo sera por año, tipo serie y numero
                ' Ya que no tendran la Id si hubiese que modificar la fra de contado directa.
                If lsTablas(Icobros).GetEqual("Tipo_Ftra='" & vTipodoc & "' and Año='" & vAño & "' and Serie='" & vSerie & "' and Numero_Factura='" & vNftra & "'") = False Then
                    lsTablas(Icobros).AddNew()
                    Inserta = True
                Else
                    iId = lsTablas(Icobros).Fila("Id")
                End If

            Else
                ' Si vId trae un numero, es que es el id de un cobro que existe y se buscará para modificarlo.
                ' Si no existe se creará nuevo.
                If lsTablas(Icobros).GetEqual("Id='" & vId & "'") = False Then
                    lsTablas(Icobros).AddNew()
                    Inserta = True
                Else
                    iId = lsTablas(Icobros).Fila("Id")
                End If
            End If

            lsTablas(Icobros).Fila("Tipo") = vTipo
            lsTablas(Icobros).Fila("Año") = vAño
            lsTablas(Icobros).Fila("Tipo_Ftra") = vTipodoc
            lsTablas(Icobros).Fila("Serie") = vSerie
            lsTablas(Icobros).Fila("Letra_Serie") = vLetra
            lsTablas(Icobros).Fila("Numero_Factura") = vNftra
            lsTablas(Icobros).Fila("Cliente") = vCliente
            lsTablas(Icobros).Fila("Fecha_Cobro") = vFechaFtra
            lsTablas(Icobros).Fila("Importe_Cobro") = vImporte
            lsTablas(Icobros).Fila("Liquidar_Ftra") = vLiquida
            lsTablas(Icobros).Fila("Tipo_Cobro") = vTipoCobro
            lsTablas(Icobros).Fila("Observaciones") = vObservaciones
            lsTablas(Icobros).Fila("Extension_Giro") = pExtGiro

            If Inserta = True Then
                lsTablas(Icobros).Fila("Contabilizado") = "False"
                lsTablas(Icobros).Fila("Cobro_Remesa") = pCobroRemesa
                iId = lsTablas(Icobros).Insert(True)
            Else
                lsTablas(Icobros).Update()
            End If

            If lsTablas(Icobros).Status <> 0 Then
                sbERRORES(lsTablas(Icobros), "modSicoGest", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

        fnGraba_Cobros = iId

    End Function

    Public Function fnActualizarLineaPedidoCliente(pAñoPedido As String, pSeriePedido As String, pNumeroPedido As String, pNumeroLinea As Short, Optional pSituacion As String = "", Optional pCantidadPreparada As Double = 0, Optional pUniEntregadas As Double = Nothing, Optional pFechaEntrega As String = "") As String
        'ACTUALIZA LOS DATOS DE LA LINEA DEL PEDIDO PASADOS POR PARAMETRO Y DEVUELVE LA SITUACION DE LA CABECERA EL PEDIDO 
        '-1= si dió algún error al actualizar
        '----------------------------------------------------------------------------------------------------------------------------------------------------
        '0 = PENDIENTE ----> Sin enviar a fabricación. Posibles cambios de estado: A Fabricación, A Expedición, Servido, Anulado.
        '1 = SERVIDO ------> Servido al cliente. No se permite ningún cambio de estado.
        '2 = ANULADO ------> No se permite ningún cambio de estado.
        '3 = FABRICACION --> Enviado el pedido a Fabricación. No se permite ningún cambio de estado. (Todavía no está creada la O.F.). 
        '4 = PREPARADO ----> Listo para la entrega. Posibles cambios de estado (Servido, anulado).
        '5 = EXPEDICION ---> Listo para preparar. Posibles cambios de estado (Preparado, anulado).
        '6 = FABRICANDO ---> Seleccionado desde fabricación para fabricar. Creada la orden de fabricación. Posibles cambios de estado: cuando finaliza la producción=En Expedición.
        '----------------------------------------------------------------------------------------------------------------------------------------------------

        fnActualizarLineaPedidoCliente = "-1"

        Dim vNuevaSituacionCabecera As eEstadoPedidosClientes
        Dim vSQL As String = ""
        Dim vCadena As String = "" 'campos a actualizar
        Dim vTablaDet As String = "[" & vCodEmpre & pAñoPedido & fnQuitarEmpresaAñoTabla(lsTablas(iDPCli).Tabla) & "]"



        '==================================================================================================
        'COMPONER LA CADENA DE CAMPOS A ACTUALIZAR
        '==================================================================================================
        'Cantidad preparada
        vCadena = "CantPrep=CantPrep+(" & Replace(pCantidadPreparada, ",", ".") & ")"

        If pSituacion <> "" Then 'actualizar solo la situación de la línea del pedido
            If vCadena <> "" Then vCadena = vCadena & ","
            vCadena = vCadena & "Situacion='" & pSituacion & "'"
        Else
            If vCadena <> "" Then vCadena = vCadena & ","
            'Fecha 1ª Entrega
            vCadena = vCadena & "Fecha1Entre=(case when UniEntre=0 then " & fnValidaFecha(pFechaEntrega, SentidoFecha.F_Grabar) & " else Fecha1Entre end)"

            'Unidades entregadas
            If IsNothing(pUniEntregadas) = False Then
                If vCadena <> "" Then vCadena = vCadena & ","
                vCadena = vCadena & "UniEntre=UniEntre+(" & Replace(pUniEntregadas, ",", ".") & ")"
            End If

            'Fecha ultima entrega
            If pFechaEntrega <> "" Then
                If vCadena <> "" Then vCadena = vCadena & ","
                vCadena = vCadena & "FechaUltEntre=" & fnValidaFecha(pFechaEntrega, SentidoFecha.F_Grabar)
            End If

            'Situacion
            If vCadena <> "" Then vCadena = vCadena & ","
            'vCadena = vCadena & "Situacion=(case when UniEntre<=UniEntre+(" & Replace(pUniEntregadas, ",", ".") & ") and situacion<>'" & eEstadoPedidosClientes.Anulado & "' then '" & eEstadoPedidosClientes.Servido & "' else situacion end)"
            'vCadena = vCadena & "Situacion=(case when UniEntre<=UniEntre+(" & Replace(pUniEntregadas, ",", ".") & ") and situacion<>'" & eEstadoPedidosClientes.Anulado & "' then '" & eEstadoPedidosClientes.Servido & "' when Unidades>UniEntre+(" & Replace(pUniEntregadas, ",", ".") & ") and situacion<>'" & eEstadoPedidosClientes.Anulado & "' then '" & eEstadoPedidosClientes.Expedicion & "' else situacion end)"
            vCadena = vCadena & "Situacion=(case when Unidades<=UniEntre+(" & Replace(pUniEntregadas, ",", ".") & ") and situacion<>'" & eEstadoPedidosClientes.Anulado & "' then '" & eEstadoPedidosClientes.Servido & "' when Unidades>UniEntre+(" & Replace(pUniEntregadas, ",", ".") & ") and situacion<>'" & eEstadoPedidosClientes.Anulado & "' then '" & eEstadoPedidosClientes.Expedicion & "' else situacion end)"
        End If

        If vCadena = "" Then Exit Function
        '==================================================================================================



        '==================================================================================================
        'ACTUALIZAR LINEA
        '==================================================================================================
        Try

            'vSQL = "UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET " & vCadena & " WHERE Año='" & pAñoPedido & "' AND serie='" & pSeriePedido & "' and numero='" & pNumeroPedido & "' and linea='" & pNumeroLinea & "' and Situacion<>'2'"
            vSQL = "UPDATE " & vTablaDet & " SET " & vCadena & " WHERE Año='" & pAñoPedido & "' AND serie='" & pSeriePedido & "' and numero='" & pNumeroPedido & "' and linea='" & pNumeroLinea & "' and Situacion<>'" & eEstadoPedidosClientes.Anulado & "'"

            If lsTablas(iDPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                fnActualizarLineaPedidoCliente = "-1"
                MsgBox("Error al actualizar la línea del Pedido." & vbCrLf & lsTablas(iDPCli).ErrorDesc, MsgBoxStyle.Critical)
                sbERRORES(lsTablas(iDPCli), "modSicoGest", "[vSQL=" & vSQL & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Function
            End If

        Catch ex As Exception
            fnActualizarLineaPedidoCliente = "-1"
            sbOnERROR("modSicoGest", ex.ToString, "[vSQL=" & vSQL & "]")
            Exit Function
        End Try
        '==================================================================================================

        vNuevaSituacionCabecera = fnSituacionPedidoCliente(pSeriePedido, pNumeroPedido, pAñoPedido)
        fnActualizarLineaPedidoCliente = vNuevaSituacionCabecera

        fnActualizarCabeceraPedidoCliente(pAñoPedido, pSeriePedido, pNumeroPedido, vNuevaSituacionCabecera) 'ACTUALIZAR LA SITUACION DE CABECERA DEL PEDIDO

    End Function

    Public Function fnActualizarCabeceraPedidoCliente(pAñoPedido As String, pSeriePedido As String, pNumeroPedido As String, pSituacion As eEstadoPedidosClientes) As Boolean
        '0 = PENDIENTE --> Todavia no se ha pasado a FABRICACION y no tiene cantidad servida
        '1 = SERVIDO ----> Todo servido
        '2 = ANULADO ----> 
        '3 = EN FABRICACION ---> Enviado a fabricacion
        '4 = PREPARADO --> Listo para servir
        '5 = EN EXPEDICION --> Listo para preparar

        fnActualizarCabeceraPedidoCliente = True

        '==================================================================================================
        'ACTUALIZAR LA SITUACION DE CABECERA DEL PEDIDO
        '==================================================================================================
        Try

            vSQL = "UPDATE " & lsTablas(iCPCli).Tabla_Parseada & " SET Situacion='" & pSituacion & "' WHERE serie='" & pSeriePedido & "' and numero='" & pNumeroPedido & "' and año='" & pAñoPedido & "'"

            If lsTablas(iCPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                fnActualizarCabeceraPedidoCliente = False
                MsgBox("Error al actualizar la situación en cabecera del Pedido." & vbCrLf & lsTablas(iCPCli).ErrorDesc, MsgBoxStyle.Critical)
                sbERRORES(lsTablas(iCPCli), "modSicoGest", "[vSQL=" & vSQL & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            fnActualizarCabeceraPedidoCliente = False
            sbOnERROR("modSicoGest", ex.ToString, "[vSQL=" & vSQL & "]")
        End Try
        '==================================================================================================

    End Function

    Public Function fnSituacionPedidoCliente(pSerie As String, pNumero As String, pAño As String) As String
        'COMPRUEBA LA SITUACION DE LAS LINEAS DEL PEDIDO Y DEVUELVE LA SITUACION PARA ACTUALIZAR EN CABECERA

        '0 = PENDIENTE --> Sin enviar a FABRICACION
        '1 = SERVIDO ----> Todo servido
        '2 = ANULADO ----> 
        '3 = FABRICACION --> Orden enviada a fabricacion
        '4 = PREPARADO --> Listo para servir
        '5 = EN EXPEDICION --> Listo para preparar
        '6 = FABRICANDO

        fnSituacionPedidoCliente = eEstadoPedidosClientes.Pendiente

        Dim vReg As DataRow
        Dim vNombreTabla As String = "[" & vCodEmpre & pAño & fnQuitarEmpresaAñoTabla(lsTablas(iDPCli).Tabla) & "]"

        Try

            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA 'en expedicion' (Lista para entregar)
            '=================================================================================
            vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vNombreTabla, "Serie='" & pSerie & "' AND Numero='" & pNumero & "' AND Año='" & pAño & "' and situacion='" & eEstadoPedidosClientes.Expedicion & "'")
            If IsNothing(vReg) = False Then
                fnSituacionPedidoCliente = eEstadoPedidosClientes.Expedicion
                Exit Function
            End If
            '=================================================================================



            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA 'FABRICANDO' (Orden en fabricación)
            '=================================================================================
            vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vNombreTabla, "Serie='" & pSerie & "' AND Numero='" & pNumero & "' AND Año='" & pAño & "' and situacion='" & eEstadoPedidosClientes.Fabricando & "'")
            If IsNothing(vReg) = False Then
                fnSituacionPedidoCliente = eEstadoPedidosClientes.Fabricando
                Exit Function
            End If
            '=================================================================================



            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA 'EN FABRICACION' (Orden enviada a fabricación)
            '=================================================================================
            vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vNombreTabla, "Serie='" & pSerie & "' AND Numero='" & pNumero & "' AND Año='" & pAño & "' and situacion='" & eEstadoPedidosClientes.Fabricacion & "'")
            If IsNothing(vReg) = False Then
                fnSituacionPedidoCliente = eEstadoPedidosClientes.Fabricacion
                Exit Function
            End If
            '=================================================================================



            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA 'PENDIENTE'
            '=================================================================================
            vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vNombreTabla, "Serie='" & pSerie & "' AND Numero='" & pNumero & "' AND Año='" & pAño & "' and situacion='" & eEstadoPedidosClientes.Pendiente & "'")
            If IsNothing(vReg) = False Then
                fnSituacionPedidoCliente = eEstadoPedidosClientes.Pendiente
                Exit Function
            End If
            '=================================================================================



            '### (NO SE CONTROLA EL ESTADO PREPARADO) ############################################ (25/11/2019)
            ''=================================================================================
            ''COMPROBAR SI HAY ALGUNA LINEA 'PREPARADA'
            ''=================================================================================
            'vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vNombreTabla, "Serie='" & pSerie & "' AND Numero='" & pNumero & "' AND Año='" & pAño & "' and situacion='" & eEstadoPedidosClientes.Preparado & "'")
            'If IsNothing(vReg) = False Then
            '    fnSituacionPedidoCliente = eEstadoPedidosClientes.Preparado
            '    Exit Function
            'End If
            ''=================================================================================
            '#####################################################################################



            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA 'SERVIDA'
            '=================================================================================
            vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vNombreTabla, "Serie='" & pSerie & "' AND Numero='" & pNumero & "' AND Año='" & pAño & "' and situacion='" & eEstadoPedidosClientes.Servido & "'")
            If IsNothing(vReg) = False Then
                fnSituacionPedidoCliente = eEstadoPedidosClientes.Servido
                Exit Function
            End If
            '=================================================================================

            fnSituacionPedidoCliente = eEstadoPedidosClientes.Anulado  'ANULADO

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnTextoEstadoPedidoCliente(pEstado As eEstadoPedidosClientes) As String

        fnTextoEstadoPedidoCliente = ""

        Select Case pEstado
            Case eEstadoPedidosClientes.Pendiente
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Pendiente

            Case eEstadoPedidosClientes.Servido
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Servido

            Case eEstadoPedidosClientes.Anulado
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Anulado

            Case eEstadoPedidosClientes.Fabricacion
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Fabricacion

            Case eEstadoPedidosClientes.Preparado
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Preparado

            Case eEstadoPedidosClientes.Expedicion
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Expedicion

            Case eEstadoPedidosClientes.Fabricando
                fnTextoEstadoPedidoCliente = strDescripcionesEstadosPedidosClientes.Fabricando
        End Select

    End Function

    Public Function fnLeerCamposEtiqueta(pCodigoEtiqueta As String, pTipo As String) As String
        Dim vSQL As String = "select NomCampo from [" & vCodEmpre & "DetalleEtiquetas] where codigo='" & pCodigoEtiqueta & "' and Tipo='" & pTipo & "' order by linea"
        Dim vCadena As String = ""

        fnLeerCamposEtiqueta = ""

        Try
            lsTablas(0).Lector_Cargar(vSQL)

            Do Until lsTablas(0).Lector.Read = False
                If vCadena <> "" Then vCadena = vCadena & "|"
                vCadena = vCadena & lsTablas(0).Lector("NomCampo")
            Loop

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

        lsTablas(0).Lector_Cerrar()

        fnLeerCamposEtiqueta = vCadena

    End Function


    Public Function fnActualizarAsignacionNSerie(pSet As String, pCondicion As String) As Boolean
        Dim vUPDATE_EMISORES As String = "UPDATE " & lsTablas(iEmi).Tabla_Parseada
        Dim vUPDATE_CARENADOS As String = "UPDATE " & lsTablas(iCar).Tabla_Parseada
        Dim vUPDATE_PCOMERCIAL As String = "UPDATE " & lsTablas(iPCo).Tabla_Parseada

        fnActualizarAsignacionNSerie = False



        If pSet.Trim = "" Or pCondicion.Trim = "" Then
            sbGrabarSicoLog("modSicoGest", "Datos incompletos para ejecutar sentencia SQL.", "[pSet=" & pSet & "][pCondicion=" & pCondicion & "]")
            MsgBox("Parametros incompletos en 'fnActualizarAsignacionNSerie'.", MsgBoxStyle.Exclamation)
            Exit Function
        End If



        '=================================================================================================
        'EMISORES
        '=================================================================================================
        Try

            Dim vSQL As String = vUPDATE_EMISORES & " SET " & pSet & " WHERE " & pCondicion
            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), "modSicoGest", "[vSQL=" & vSQL & "]")
                Exit Function
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Function
        End Try
        '=================================================================================================



        '=================================================================================================
        'CARENADOS
        '=================================================================================================
        Try

            Dim vSQL As String = vUPDATE_CARENADOS & " SET " & pSet & " WHERE " & pCondicion
            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), "modSicoGest", "[vSQL=" & vSQL & "]")
                Exit Function
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Function
        End Try
        '=================================================================================================



        '=================================================================================================
        'PRODUCTOS_COMERCIALES
        '=================================================================================================
        Try

            Dim vSQL As String = vUPDATE_PCOMERCIAL & " SET " & pSet & " WHERE " & pCondicion
            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), "modSicoGest", "[vSQL=" & vSQL & "]")
                Exit Function
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Function
        End Try
        '=================================================================================================



        fnActualizarAsignacionNSerie = True

    End Function

    Public Function fnFechaActualEscandallo(pModelo As String, pReferencia As String) As String
        'DEVUELVE LA CADENA PARA OBTENER LA FECHA MAS RECIENTE DE UN ESCANDALLO
        Try
            fnFechaActualEscandallo = "(SELECT top 1 fecha FROM " & lsTablas(iEArt).Tabla_Parseada & " WHERE Modelo=" & pModelo & " and Referencia=" & pReferencia & " order by fecha desc)" 'fecha del escandallo        
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnSQLEscandalloReferencia(pModelo As String, pReferencia As String, Optional pFecha As String = "", Optional pOrden As String = "Orden") As String
        'DEVUELVE EL ESCANDALLO CON LOS PARAMETROS INDICADOS
        '(SI NO SE PASA FECHA, DEVUELVE EL MAS ACTUAL)
        Dim vSQLDes As String = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.refEscandallo),'<< NO EXISTE >>') as Descripcion"
        Dim vSQLActAlmacen As String = "isnull((select ActualizaAlmacen FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.refEscandallo),'N') as ActualizaAlmacen"
        Dim vSQLFechaEsc As String = fnFechaActualEscandallo("'" & pModelo & "'", "'" & pReferencia & "'") 'fecha del escandallo        
        Dim vSQL As String = ""

        fnSQLEscandalloReferencia = ""

        Try

            If pFecha = "" Then
                pFecha = vSQLFechaEsc
            Else
                pFecha = fnValidaFecha(pFecha, SentidoFecha.F_Grabar)
            End If

            vSQL = "SELECT *, " & vSQLDes & ", " & vSQLActAlmacen & " FROM " & lsTablas(iEArt).Tabla_Parseada & " e WHERE Modelo='" & pModelo & "' and Referencia='" & pReferencia & "' AND FECHA=" & pFecha & " ORDER BY " & pOrden

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pReferencia=" & pReferencia & "][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnSQLEscandalloReferencia = vSQL

    End Function

    Public Function fnCostoOF(pNumeroOF As String, pAñoOF As String) As Double
        '**********************************************************************
        ' ESTA FUNCION TAMBIEN SE UTILIZA EN "ServicioFabricacionAluminio.exe"
        '**********************************************************************

        'DEVUELVE EL COSTO DEL ESCANDALLO INDICADO
        Dim vReg As DataRow
        Dim vTabla As String = "[" & vCodEmpre & pAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
        Dim vSQL As String = ""

        fnCostoOF = 0

        If fnExisteTabla(vTabla) = False Then Exit Function 'comprobar si existe la tabla

        vSQL = "select sum(costo) as TotalCosto from " & vTabla & " where NumeroOF='" & pNumeroOF & "'"

        Try
            vReg = lsTablas(iEOF).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then Exit Function

            fnCostoOF = vReg("TotalCosto")

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Public Function fnSQLModelosEscandallo(pReferencia As String) As String
        'DEVUELVE LOS DIFERENTES MODELOS DE ESCANDALLOS DE LA REFERENCIA INDICADA
        Dim vSQL As String = ""

        fnSQLModelosEscandallo = ""

        Try

            vSQL = "SELECT Modelo FROM " & lsTablas(iEArt).Tabla_Parseada & " WHERE Referencia='" & pReferencia & "' group by modelo order by modelo"

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pReferencia=" & pReferencia & "][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnSQLModelosEscandallo = vSQL

    End Function

    Public Function fnSQLOpcionalesReferencia(pReferencia As String) As String
        'LEE LOS OPCIONALES DE LA REFERENCIA INDICADA
        Dim vSQLDes As String = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=o.RefOpcional),'<< NO EXISTE >>') as Descripcion"
        Dim vSQLActAlmacen As String = "isnull((select ActualizaAlmacen FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=o.RefOpcional),'N') as ActualizaAlmacen"
        Dim vSQL As String = ""

        fnSQLOpcionalesReferencia = ""

        Try

            vSQL = "SELECT *, " & vSQLDes & ", " & vSQLActAlmacen & " FROM " & lsTablas(iPOp).Tabla_Parseada & " o WHERE Referencia='" & pReferencia & "'"

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pReferencia=" & pReferencia & "][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnSQLOpcionalesReferencia = vSQL

    End Function

    Public Function fnSQLAdicionalesReferencia(pReferencia As String) As String
        'LEE LOS ADICIONALES DE LA REFERENCIA INDICADA
        Dim vSQLDes As String = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=a.RefAdicional),'<< NO EXISTE >>') as Descripcion"
        Dim vSQLActAlmacen As String = "isnull((select ActualizaAlmacen FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=a.RefAdicional),'N') as ActualizaAlmacen"
        Dim vSQL As String = ""

        fnSQLAdicionalesReferencia = ""

        Try

            vSQL = "SELECT *, " & vSQLDes & ", " & vSQLActAlmacen & " FROM " & lsTablas(iPAd).Tabla_Parseada & " a WHERE Referencia='" & pReferencia & "'"

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pReferencia=" & pReferencia & "][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnSQLAdicionalesReferencia = vSQL

    End Function

    Public Function fnSQLTipoSubTipoArticulo(pReferencia As String) As String

        fnSQLTipoSubTipoArticulo = "isnull((select (Tipo+'-'+SubTipo) FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=" & pReferencia & "),'-')"

    End Function

    Public Function fnINSERT_Rechazo(pRegistroRechazo As strTRechazo) As Boolean
        Dim vSQL As String = "INSERT INTO " & lsTablas(iRechazo).Tabla_Parseada & " (Fecha,
                                                                                     Hora,
                                                                                     Referencia,
                                                                                     Operario,
                                                                                     FaseRechazo,
                                                                                     Motivo,
                                                                                     NumeroOF,
                                                                                     NSerie,
                                                                                     RefEscandallo,
                                                                                     Cantidad,
                                                                                     Tramitado)
                                                                              VALUES('" & fnValidaFecha(pRegistroRechazo.Fecha, SentidoFecha.F_Grabar) & "'," & 'Fecha
                                                                                    "'" & pRegistroRechazo.Hora & "'," & 'Hora
                                                                                    "'" & pRegistroRechazo.Referencia & "'," & 'Referencia
                                                                                    "'" & pRegistroRechazo.Operario & "'," & 'Operario
                                                                                    "'" & pRegistroRechazo.FaseRechazo & "'," & 'FaseRechazo
                                                                                    "'" & pRegistroRechazo.MotivoRechazo & "'," & 'Motivo
                                                                                    "'" & pRegistroRechazo.NumeroOF & "'," & 'NumeroOF
                                                                                    "'" & pRegistroRechazo.NSerie & "'," & 'NSerie
                                                                                    "'" & pRegistroRechazo.RefEscandallo & "'," & 'RefEscandallo
                                                                                    "'" & Replace(pRegistroRechazo.Cantidad, ",", ".") & "'," & 'Cantidad
                                                                                    "'False')" 'Tramitado
        fnINSERT_Rechazo = False

        fnAbreTablaAux(iAux2, iRechazo, "modSicoGest")

        Try
            If lsTablas(iAux2).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iAux2), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iAux2).ErrorDesc)
            Else
                fnINSERT_Rechazo = True
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        If IsNothing(lsTablas(iAux2)) = False Then fnCierraTablaAux(lsTablas(iAux2))

    End Function

    Public Function fnINSERT_Cliente99999(pRegistro As strTClientes99999) As Boolean
        'DEVUELVE 'TRUE' SI GRABA CORRECTAMENTE

        Dim vSQL As String = ""

        fnINSERT_Cliente99999 = False

        vSQL = "INSERT INTO " & lsTablas(iClie99999).Tabla_Parseada & " (nif," &
                                                                        "nombre," &
                                                                        "razonSocial," &
                                                                        "Direccion," &
                                                                        "CP," &
                                                                        "Poblacion," &
                                                                        "Provincia," &
                                                                        "Telefono)" &
                                                             " VALUES ('" & pRegistro.NIF & "'," &
                                                                      "'" & pRegistro.Nombre & "'," &
                                                                      "'" & pRegistro.RazonSocial & "'," &
                                                                      "'" & pRegistro.Direccion & "'," &
                                                                      "'" & pRegistro.CP & "'," &
                                                                      "'" & pRegistro.Poblacion & "'," &
                                                                      "'" & pRegistro.Provincia & "'," &
                                                                      "'" & pRegistro.Telefono & "')"
        Try

            If lsTablas(iClie99999).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iClie99999), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iClie99999).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Cliente99999 = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iClie99999).Tabla & " grabado.", vCodOper, "[NIF=" & pRegistro.NIF & "][Nombre=" & pRegistro.Nombre & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnINSERT_CabTransformacion(pRegistro As strTCabTransformados) As Boolean
        'DEVUELVE 'TRUE' SI GRABA CORRECTAMENTE

        Dim vSQL As String = ""

        fnINSERT_CabTransformacion = False

        vSQL = "INSERT INTO " & lsTablas(iCabTrans).Tabla_Parseada & " (NumeroTrans," &
                                                                       "Fecha," &
                                                                       "Hora," &
                                                                       "Operario," &
                                                                       "Referencia," &
                                                                       "Cantidad," &
                                                                       "NumeroOF," &
                                                                       "NSerie," &
                                                                       "FechaTrans," &
                                                                       "HoraTrans," &
                                                                       "OperarioTrans," &
                                                                       "Almacen)" &
                                                           " VALUES ('" & pRegistro.NumeroTrans & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.Fecha, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.Hora & "'," &
                                                                    "'" & pRegistro.Operario & "'," &
                                                                    "'" & pRegistro.Referencia & "'," &
                                                                    "'" & Replace(pRegistro.Cantidad, ",", ".") & "'," &
                                                                    "'" & pRegistro.NumeroOF & "'," &
                                                                    "'" & pRegistro.NSerie & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.FechaTransformacion, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.HoraTransformacion & "'," &
                                                                    "'" & pRegistro.OperarioTransformacion & "'," &
                                                                    "'" & pRegistro.Almacen & "')"
        Try

            If lsTablas(iCabTrans).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCabTrans), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iCabTrans).ErrorSQL)
                Exit Function
            Else
                fnINSERT_CabTransformacion = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iCabTrans).Tabla & " grabado.", vCodOper, "[NumeroTrans=" & pRegistro.NumeroTrans & "][NumeroOF=" & pRegistro.NumeroOF & "][NSerie=" & pRegistro.NSerie & "][Referencia=" & pRegistro.Referencia & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnINSERT_DetTransformacion(pRegistro As strTDetTransformados) As Boolean
        'DEVUELVE 'TRUE' SI GRABA CORRECTAMENTE

        Dim vSQL As String = ""

        fnINSERT_DetTransformacion = False

        vSQL = "INSERT INTO " & lsTablas(IDetTrans).Tabla_Parseada & " (NumeroTrans," &
                                                                       "Fecha," &
                                                                       "Hora," &
                                                                       "RefNueva," &
                                                                       "CantNueva," &
                                                                       "Almacen)" &
                                                           " VALUES ('" & pRegistro.NumeroTrans & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.Fecha, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.Hora & "'," &
                                                                    "'" & pRegistro.RefNueva & "'," &
                                                                    "'" & Replace(pRegistro.CantNueva, ",", ".") & "'," &
                                                                    "'" & pRegistro.Almacen & "')"
        Try

            If lsTablas(IDetTrans).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(IDetTrans), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(IDetTrans).ErrorSQL)
                Exit Function
            Else
                fnINSERT_DetTransformacion = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(IDetTrans).Tabla & " grabado.", vCodOper, "[NumeroTrans=" & pRegistro.NumeroTrans & "][RefNueva=" & pRegistro.RefNueva & "][CantNueva=" & pRegistro.CantNueva & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnINSERT_DevProveedor(pRegistro As strTDevProveedor) As Boolean
        'DEVUELVE 'TRUE' SI GRABA CORRECTAMENTE

        Dim vSQL As String = ""

        fnINSERT_DevProveedor = False

        vSQL = "INSERT INTO " & lsTablas(iDevPro).Tabla_Parseada & " (NumeroDev," &
                                                                       "Fecha," &
                                                                       "Hora," &
                                                                       "Operario," &
                                                                       "Referencia," &
                                                                       "Cantidad," &
                                                                       "NumeroOF," &
                                                                       "NSerie," &
                                                                       "FechaDev," &
                                                                       "HoraDev," &
                                                                       "OperarioDev," &
                                                                       "Almacen)" &
                                                           " VALUES ('" & pRegistro.NumeroDev & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.Fecha, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.Hora & "'," &
                                                                    "'" & pRegistro.Operario & "'," &
                                                                    "'" & pRegistro.Referencia & "'," &
                                                                    "'" & Replace(pRegistro.Cantidad, ",", ".") & "'," &
                                                                    "'" & pRegistro.NumeroOF & "'," &
                                                                    "'" & pRegistro.NSerie & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.FechaDev, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.HoraDev & "'," &
                                                                    "'" & pRegistro.OperarioDev & "'," &
                                                                    "'" & pRegistro.Almacen & "')"
        Try

            If lsTablas(iDevPro).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iDevPro), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iDevPro).ErrorSQL)
                Exit Function
            Else
                fnINSERT_DevProveedor = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iDevPro).Tabla & " grabado.", vCodOper, "[NumeroDev=" & pRegistro.NumeroDev & "][NumeroOF=" & pRegistro.NumeroOF & "][NSerie=" & pRegistro.NSerie & "][Referencia=" & pRegistro.Referencia & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnINSERT_Cab_Ped_Clientes(pRegistro As strCabPedClientes) As Boolean
        'DEVUELVE 'TRUE' SI GRABA CORRECTAMENTE

        Dim vSQL As String = ""

        fnINSERT_Cab_Ped_Clientes = False

        vSQL = "INSERT INTO " & lsTablas(iCPCli).Tabla_Parseada & " (serie," &
                                                                     "Numero," &
                                                                     "Año," &
                                                                     "Fecha," &
                                                                     "Hora," &
                                                                     "Situacion," &
                                                                     "Cliente," &
                                                                     "TramitadoPor," &
                                                                     "MedioEnvio," &
                                                                     "FormaPago," &
                                                                     "AgenciaTransporte," &
                                                                     "FechaEntrega," &
                                                                     "LugarEntrega," &
                                                                     "DirEntrega," &
                                                                     "PobEntrega," &
                                                                     "CPEntrega," &
                                                                     "ProvEntrega," &
                                                                     "TipoPortes," &
                                                                     "Persona_Contacto," &
                                                                     "Su_Pedido," &
                                                                     "Observaciones," &
                                                                     "Centro," &
                                                                     "Fecha1Entrega," &
                                                                     "FechaUltEntrega," &
                                                                     "NombreCli," &
                                                                     "RazonCli," &
                                                                     "DireccionCli," &
                                                                     "CPCli," &
                                                                     "PoblacionCli," &
                                                                     "ProvinciaCli," &
                                                                     "NIFCli," &
                                                                     "TelefonoCli," &
                                                                     "Expidiendo," &
                                                                     "NReparacion," &
                                                                     "Pais," &
                                                                     "UsarIvaPais)" &
                                                           " VALUES ('" & pRegistro.Serie & "'," &
                                                                    "'" & pRegistro.Numero & "'," &
                                                                    "'" & pRegistro.Año & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.Fecha, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.Hora & "'," &
                                                                    "'" & pRegistro.Situacion & "'," &
                                                                    "'" & pRegistro.Cliente & "'," &
                                                                    "'" & pRegistro.TramitadoPor & "'," &
                                                                    "'" & pRegistro.MedioEnvio & "'," &
                                                                    "'" & pRegistro.FormaPago & "'," &
                                                                    "'" & pRegistro.AgenciaTransporte & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.FechaEntrega, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.LugarEntrega & "'," &
                                                                    "'" & pRegistro.DirEntrega & "'," &
                                                                    "'" & pRegistro.PobEntrega & "'," &
                                                                    "'" & pRegistro.CPEntrega & "'," &
                                                                    "'" & pRegistro.ProvEntrega & "'," &
                                                                    "'" & pRegistro.TipoPortes & "'," &
                                                                    "'" & pRegistro.Persona_Contacto & "'," &
                                                                    "'" & pRegistro.Su_Pedido & "'," &
                                                                    "'" & pRegistro.Observaciones & "'," &
                                                                    "'" & pRegistro.Centro & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.Fecha1Entrega, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.FechaUltEntrega, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & pRegistro.NombreCli & "'," &
                                                                    "'" & pRegistro.RazonCli & "'," &
                                                                    "'" & pRegistro.DireccionCli & "'," &
                                                                    "'" & pRegistro.CPCli & "'," &
                                                                    "'" & pRegistro.PoblacionCli & "'," &
                                                                    "'" & pRegistro.ProvinciaCli & "'," &
                                                                    "'" & pRegistro.NIFCli & "'," &
                                                                    "'" & pRegistro.TelefonoCli & "'," &
                                                                    "'" & pRegistro.Expidiendo & "'," &
                                                                    "'" & pRegistro.NReparacion & "'," &
                                                                    "'" & pRegistro.Pais & "'," &
                                                                    "'" & pRegistro.UsarIvaPais & "')"
        Try

            If lsTablas(iCPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCPCli), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iCPCli).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Cab_Ped_Clientes = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iCPCli).Tabla & " grabado.", vCodOper, "[Serie=" & pRegistro.Serie & "][Numero=" & pRegistro.Numero & "][Año=" & pRegistro.Año & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnINSERT_Det_Ped_Clientes(pRegistro As strDetPedClientes) As Boolean
        'DEVUELVE 'TRUE' SI GRABA CORRECTAMENTE

        Dim vSQL As String = ""

        fnINSERT_Det_Ped_Clientes = False

        vSQL = "INSERT INTO " & lsTablas(iDPCli).Tabla_Parseada & " (serie," &
                                                                     "Numero," &
                                                                     "Año," &
                                                                     "Linea," &
                                                                     "Situacion," &
                                                                     "Referencia," &
                                                                     "Descripcion," &
                                                                     "Unidades," &
                                                                     "Precio," &
                                                                     "Dto," &
                                                                     "Dto2," &
                                                                     "Dto3," &
                                                                     "TotalLinea," &
                                                                     "UniEntre," &
                                                                     "Fecha1Entre," &
                                                                     "FechaUltEntre," &
                                                                     "CantPrep," &
                                                                     "Cliente," &
                                                                     "NReparacion," &
                                                                     "PIVA," &
                                                                     "PREC)" &
                                                           " VALUES ('" & pRegistro.Serie & "'," &
                                                                    "'" & pRegistro.Numero & "'," &
                                                                    "'" & pRegistro.Año & "'," &
                                                                    "'" & pRegistro.Linea & "'," &
                                                                    "'" & pRegistro.Situacion & "'," &
                                                                    "'" & pRegistro.Referencia & "'," &
                                                                    "'" & pRegistro.Descripcion & "'," &
                                                                    "'" & Replace(pRegistro.Unidades, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.Precio, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.Dto, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.Dto2, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.Dto3, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.TotalLinea, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.UniEntre, ",", ".") & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.Fecha1Entre, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & fnValidaFecha(pRegistro.FechaUltEntre, SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & Replace(pRegistro.CantPrep, ",", ".") & "'," &
                                                                    "'" & pRegistro.Cliente & "'," &
                                                                    "'" & pRegistro.NReparacion & "'," &
                                                                    "'" & Replace(pRegistro.PIVA, ",", ".") & "'," &
                                                                    "'" & Replace(pRegistro.PRec, ",", ".") & "')"
        Try

            If lsTablas(iDPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iDPCli), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iDPCli).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Det_Ped_Clientes = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iDPCli).Tabla & " grabado.", vCodOper, "[Serie=" & pRegistro.Serie & "][Numero=" & pRegistro.Numero & "][Año=" & pRegistro.Año & "][Linea=" & pRegistro.Linea & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnCalcularTotalLinea(pCantidad As Double, pPrecio As Double, Optional pDto1 As Double = 0, Optional pDto2 As Double = 0, Optional pDto3 As Double = 0, Optional pDto4 As Double = 0) As Double

        fnCalcularTotalLinea = 0

        Try

            Dim vImpNeto As Double = fnCalcularNetoUnitario(pPrecio, pDto1, pDto2, pDto3, pDto4) 'Neto unitario

            fnCalcularTotalLinea = fnCalculoDecimales(pCantidad * vImpNeto, vDecimales.TotLineaVenta)

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnCalcularNetoUnitario(pPrecio As Double, Optional pDto1 As Double = 0, Optional pDto2 As Double = 0, Optional pDto3 As Double = 0, Optional pDto4 As Double = 0) As Double

        Dim vImpDto As Double = 0
        Dim vImpNeto As Double = pPrecio

        fnCalcularNetoUnitario = pPrecio

        Try

            '---- Dto.1 -------------------------------------
            If pDto1 <> 0 And vImpNeto <> 0 Then
                vImpDto = (vImpNeto * pDto1) / 100
                vImpNeto = vImpNeto - vImpDto 'importe Neto
            End If
            '--------------------------------------------------

            '---- Dto.2 -------------------------------------
            If pDto2 <> 0 And vImpNeto <> 0 Then
                vImpDto = (vImpNeto * pDto2) / 100
                vImpNeto = vImpNeto - vImpDto 'importe Neto
            End If
            '--------------------------------------------------

            '---- Dto.3 -------------------------------------
            If pDto3 <> 0 And vImpNeto <> 0 Then
                vImpDto = (vImpNeto * pDto3) / 100
                vImpNeto = vImpNeto - vImpDto 'importe Neto
            End If
            '--------------------------------------------------

            '---- Dto.4 -------------------------------------
            If pDto4 <> 0 And vImpNeto <> 0 Then
                vImpDto = (vImpNeto * pDto4) / 100
                vImpNeto = vImpNeto - vImpDto 'importe Neto
            End If
            '--------------------------------------------------

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

        fnCalcularNetoUnitario = fnCalculoDecimales(vImpNeto, vDecimales.Venta)

    End Function

    Public Function fnINSERT_Reparacion(pRegistro As strReparaciones) As Boolean
        Dim vSQL As String = ""

        fnINSERT_Reparacion = False

        vSQL = "INSERT INTO " & lsTablas(iRep).Tabla_Parseada & " (Numero_Reparacion,
                                                                    Estado,
                                                                    FechaRecepcion,
                                                                    HoraRecepcion,
                                                                    Operario,
                                                                    FechaFin,
                                                                    HoraFin,
                                                                    TransporteRecepcion,
                                                                    TransporteEnvio,
                                                                    NExpedicion,
                                                                    NAlbaran,
                                                                    Referencia,
                                                                    ModeloEsc,
                                                                    NSerie_anterior,
                                                                    NSerie,
                                                                    Cliente,
                                                                    NombreCli,
                                                                    RazonCli,
                                                                    DireccionCli,
                                                                    CPCli,
                                                                    PoblacionCli,
                                                                    ProvinciaCli,
                                                                    NIFCli,
                                                                    TelefonoCli,
                                                                    MotivoRecepcion,
                                                                    MotivoReparacion,
                                                                    OperarioCierre,
                                                                    Almacen,
                                                                    DocAbono,
                                                                    Observaciones)
                                                             VALUES('" & pRegistro.Numero_Reparacion & "'," & 'Numero_Reparacion
                                                                   "'" & pRegistro.Estado & "'," & 'Estado
                                                                   "'" & fnValidaFecha(pRegistro.FechaRecepcion, SentidoFecha.F_Grabar) & "'," & 'FechaRecepcion
                                                                   "'" & pRegistro.HoraRecepcion & "'," & 'HoraRecepcion
                                                                   "'" & pRegistro.Operario & "'," & 'Operario
                                                                   "'" & fnValidaFecha(pRegistro.FechaFin, SentidoFecha.F_Grabar) & "'," & 'FechaFin
                                                                   "'" & pRegistro.HoraFin & "'," & 'HoraFin
                                                                   "'" & pRegistro.TransporteRecepcion & "'," & 'TransporteRecepcion
                                                                   "'" & pRegistro.TransporteEnvio & "'," & 'TransporteEnvio
                                                                   "'" & pRegistro.NExpedicion & "'," & 'NExpedicion
                                                                   "'" & pRegistro.NAlbaran & "'," & 'NAlbaran
                                                                   "'" & pRegistro.Referencia & "'," & 'Referencia
                                                                   "'" & pRegistro.ModeloEsc & "'," & 'Modelo Escandallo
                                                                   "'" & pRegistro.NSerie_anterior & "'," & 'NSerie_anterior
                                                                   "'" & pRegistro.NSerie & "'," & 'NSerie
                                                                   "'" & pRegistro.Cliente & "'," & 'Cliente
                                                                   "'" & pRegistro.NombreCli & "'," & 'NombreCli
                                                                   "'" & pRegistro.RazonCli & "'," & 'RazonCli
                                                                   "'" & pRegistro.DireccionCli & "'," & 'DireccionCli
                                                                   "'" & pRegistro.CPCli & "'," & 'CPCli
                                                                   "'" & pRegistro.PoblacionCli & "'," & 'PoblacionCli
                                                                   "'" & pRegistro.ProvinciaCli & "'," & 'ProvinciaCli
                                                                   "'" & pRegistro.NIFCli & "'," & 'NIFCli
                                                                   "'" & pRegistro.TelefonoCli & "'," & 'TelefonoCli
                                                                   "'" & pRegistro.MotivoRecepcion & "'," & 'MotivoRecepcion
                                                                   "'" & pRegistro.MotivoReparacion & "'," & 'MotivoReparacion
                                                                   "'" & pRegistro.OperarioCierre & "'," & 'Operario cierre
                                                                   "'" & pRegistro.Almacen & "'," & 'almacen
                                                                   "'" & pRegistro.DocAbono & "'," & 'DocAbono
                                                                   "'" & pRegistro.Observaciones & "')" 'Observaciones

        Try

            If lsTablas(iRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iRep), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iRep).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Reparacion = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iRep).Tabla & " grabado.", vCodOper, "[Numero_Reparacion=" & pRegistro.Numero_Reparacion & "][NSerie=" & pRegistro.NSerie & "][Referencia=" & pRegistro.Referencia & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnINSERT_MovimientoNSerie(pRegistro As strMovimientosNserie) As Boolean
        Dim vSQL As String = ""

        fnINSERT_MovimientoNSerie = False

        vSQL = "INSERT INTO " & lsTablas(iMNSerie).Tabla_Parseada & " (TipoMov,                                                                                                                                        
                                                                    Fecha,
                                                                    Hora,
                                                                    NumeroDoc,
                                                                    NSerie)
                                                             VALUES('" & pRegistro.TipoMov & "'," &
                                                                   "'" & fnValidaFecha(pRegistro.Fecha, SentidoFecha.F_Grabar) & "'," &
                                                                   "'" & pRegistro.Hora & "'," &
                                                                   "'" & pRegistro.NumeroDoc & "'," &
                                                                   "'" & pRegistro.NSerie & "')"

        Try

            If lsTablas(iMNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iMNSerie), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(iMNSerie).ErrorSQL)
                Exit Function
            Else
                fnINSERT_MovimientoNSerie = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(iMNSerie).Tabla & " grabado.", vCodOper, "[TipoMov=" & pRegistro.TipoMov & "][Fecha=" & pRegistro.Fecha & "][Hora=" & pRegistro.Hora & "][NumeroDoc=" & pRegistro.NumeroDoc & "][NSerie=" & pRegistro.NSerie & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnUPDATE_Registro(pIdxTabla As Short, pSET As String) As Boolean
        Dim vSQL As String = ""

        fnUPDATE_Registro = False

        vSQL = "update " & lsTablas(pIdxTabla).Tabla_Parseada & " set " & pSET

        Try

            If lsTablas(pIdxTabla).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(pIdxTabla), "modSicoGest", "[vSQL=" & vSQL & "] - " & lsTablas(pIdxTabla).ErrorSQL)
                Exit Function
            Else
                fnUPDATE_Registro = True
                sbGrabarAccionUsuario("modSicoGest", "Registro de " & lsTablas(pIdxTabla).Tabla & " actualizado.", vCodOper, "[vSQL=" & vSQL & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnExisteNSerie(pTabla As String, pNSerie As String) As Boolean
        'DEVUELVE SI EXISTE UN NUMERO DE SERIE (EMISOR/CARENADO/p.COMERCIAL)

        fnExisteNSerie = False

        Dim vTabla As String = pTabla

        Try

            '---- comprobar si tiene [ -----------
            If vTabla.Substring(0, 1) <> "[" Then vTabla = "[" & vTabla & "]"
            '-------------------------------------

            '---- comprobar si existe NSerie ----
            Dim vReg As DataRow
            vSQL = "select Nserie from " & vTabla & " where nserie='" & pNSerie & "'"
            vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnExisteNSerie = True
            End If
            '------------------------------------

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function
#End Region



#Region "Procedimientos"

    Public Sub sbCrearAvisoRechazo()
        'SE CREA UN ARCHIVO "Rechazo" PARA MOSTRAR AVISO EN PUESTO DE ALIMENTACION

        Try

            '---- Escribir el mensaje en el fichero ----        
            Dim vFic As String = vDirectorio & "\Rechazo"
            Dim vSW As System.IO.StreamWriter
            Dim r As Short = 0 'nº reintentos
            Dim vFichAbierto As Boolean = False

            Do Until r > 6 Or vFichAbierto = True
                Try
                    vSW = New System.IO.StreamWriter(vFic, True)
                    vFichAbierto = True
                Catch ex As Exception
                    Threading.Thread.Sleep(1000)
                    r = r + 1
                End Try
            Loop

            vSW.WriteLine("")

            If IsNothing(vSW) = False Then
                vSW.Close()
                vSW.Dispose()
            End If
            '-------------------------------------------

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString, False)
        End Try

    End Sub

    Public Sub sbImprimirEtiquetaEmbalaje(pNSerie_Emisor As String, pRefEmisor As String, Optional pNCopias As Short = 2)
        Dim objPrint As ImpresionEtiquetas.Etiquetas.clsImprimirEtiquetas
        'Dim VariablesImpresion As String = "varDescripcion|varFechaEntrada|varLote|varCaducidad|varPeso|varProveedor|varConservacion"
        'Dim ValoresImpresionSinFichero As String = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "codigo='" & vRegArt("proveedor") & "'") & "|Texto conservacion|" & pnDesArticulo.Text & "|" & pnElaborado.Text & "|" & lbLote.Text & "|" & pnCaducidad.Text & "|" & lbPeso.Text        
        Dim vImpresora As String = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Impresora, "")
        Dim vEtiqueta As String = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Etiqueta, "")
        Dim ValoresImpresionSinFichero As String = ""
        Dim VariablesImpresion As String = ""



        '===============================================================================================================
        'COMPROBAR SI HAY CONFIGURADO FORMATO ETIQUETA
        '===============================================================================================================        
        If vEtiqueta = "" Then
            sbMostrarMensaje(eTipoMensaje.Info, True, "No hay configurado formato de etiqueta.", True, Color.Red)
            Exit Sub
        End If
        '===============================================================================================================        



        '===============================================================================================================
        'CARGAR LAS VARIABLES DEL DISEÑO DE LA ETIQUETA
        '===============================================================================================================        
        Dim vVariables() As String
        Dim vSQL As String = "select NomCampo FROM [" & vCodEmpre & "DETALLEETIQUETAS] WHERE codigo='" & vEtiqueta & "' and (Tipo='V' or tipo='B') order by tipo desc,linea" 'primero V y lo ultimo B(codigo de barra)

        ReDim vVariables(0)

        lsTablas(0).Lector_Cargar(vSQL)

        Try

            Do Until lsTablas(0).Lector.Read = False
                If vVariables(vVariables.Length - 1) <> "" Then
                    ReDim Preserve vVariables(vVariables.Length)
                    VariablesImpresion = VariablesImpresion & "|"
                End If

                vVariables(vVariables.Length - 1) = lsTablas(0).Lector("NomCampo")
                VariablesImpresion = VariablesImpresion & lsTablas(0).Lector("NomCampo")
            Loop

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[SQL=" & vSQL & "] - " & ex.ToString)
        End Try

        If IsNothing(lsTablas(0).Lector) = False Then lsTablas(0).Lector_Cerrar()
        '===============================================================================================================        



        '===============================================================================================================
        'PASAR LOS VALORES A LA VARIABLE ASIGNADA EN CONFIGURACION
        '===============================================================================================================        
        Dim vRegArt As DataRow
        vSQL = "select descripcion,vatios,voltaje,CodBarras FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE Referencia='" & pRefEmisor & "'"
        vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
        If IsNothing(vRegArt) = True Then
            sbERRORES(lsTablas(iArt), "modSicoGest", "[vSQL=" & vSQL & "]", False)
            Exit Sub
        End If

        Dim vValores() As String
        Dim vValor As String = ""

        ReDim vValores(vVariables.Length - 1)

        '================================================================================
        'GRAFICO COD.BARRAS
        '================================================================================
        '---- CodBarras --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.CodBarras, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.CodBarras, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("codBarras")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable CodBarras] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- CodBarras2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.CodBarras2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.CodBarras2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("codBarras")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable CodBarras2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'EAN
        '================================================================================
        '---- EAN --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.EAN, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.EAN, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("codBarras")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable EAN] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- EAN2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.EAN2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.EAN2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("codBarras")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable EAN2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'Nº SERIE
        '================================================================================
        '---- NSerie --------------------
        '(leer variable asiganda)
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.NSerie, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.NSerie, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = pNSerie_Emisor
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable NSerie] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- NSerie2 --------------------
        '(leer variable asiganda)
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.NSerie2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.NSerie2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = pNSerie_Emisor
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable NSerie2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'REFERENCIA
        '================================================================================
        '---- referencia --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Referencia, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Referencia, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = pRefEmisor
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable referencia] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- referencia2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Referencia2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Referencia2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = pRefEmisor
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable referencia2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'DESCRIPCION
        '================================================================================
        '---- Descripcion --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Descripcion, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Descripcion, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("descripcion")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable descripcion] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- Descripcion2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Descripcion2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Descripcion2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("descripcion")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable descripcion2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'VATIOS
        '================================================================================
        '---- Vatios --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Vatios, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Vatios, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("vatios") & "W"
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable vatios] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- Vatios2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Vatios2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Vatios2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("vatios") & "W"
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable vatios2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'VOLTAJE
        '================================================================================
        '---- Voltaje --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Voltaje, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Voltaje, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("voltaje")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable voltaje] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- Voltaje2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Voltaje2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Voltaje2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    vValores(Idx) = vRegArt("voltaje")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable voltaje2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '================================================================================
        'LOGO OPCIONALES/ADICIONALES
        '(Circulo: Indica que tiene Opcionales)
        '(Triangulo: Indica que tiene Adicionales)
        '================================================================================
        '---- OBTENER SI EL ESCANDALLO DE LA ORDEN TIENE ADICIONALES Y OPCIONALES --------------
        Dim vValorOA As String = ""
        Dim vTablaEscandalloOF As String = ""
        Dim vReg As DataRow
        Dim vSQL_Adicionales As String = ""
        Dim vSQL_Opcionales As String = ""

        For a As Short = vAnoCurso - 1 To vAnoCurso
            vTablaEscandalloOF = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
            vSQL_Adicionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof) as Adicionales"
            vSQL_Opcionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof) as Opcionales"

            If fnExisteTabla(vTablaEscandalloOF) = True Then
                vSQL = "SELECT " & vSQL_Adicionales & "," & vSQL_Opcionales & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & pNSerie_Emisor & "'"
                vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    If vReg("Adicionales") > 0 Then vValorOA = vValorOA & Convert.ToChar(9650) 'triangulo
                    If vReg("Opcionales") > 0 Then vValorOA = vValorOA & Convert.ToChar(11044) 'circulo
                    If vReg("Adicionales") > 0 Or vReg("opcionales") > 0 Then Exit For
                End If
            End If
        Next

        vReg = Nothing
        '----------------------------------------------------------------------------------------

        '---- LogoOA --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.LogoOA, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.LogoOA, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    'vValores(Idx) = Convert.ToChar(11044) & Convert.ToChar(9650)  '11044=circulo / 9650=Triangulo
                    vValores(Idx) = vValorOA   '11044=circulo / 9650=Triangulo
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable LogoOA] - " & ex.ToString)
        End Try
        '------------------------------------

        '---- LogoOA2 --------------------
        '(leer variable asiganda))
        Try
            vValor = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.LogoOA2, "")
            If vValor = "" Then
                vValor = fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.LogoOA2, "") 'grabar campo en .ini (para permitir asignar manualmente en ini el nombre de la variable de diseño)
            Else
                Dim Idx As Short = Array.FindIndex(vVariables, Function(x As String) x.ToUpper = vValor.ToUpper)
                If Idx >= 0 Then
                    'vValores(Idx) = Convert.ToChar(11044) & Convert.ToChar(9650)  '11044=circulo / 9650=Triangulo
                    vValores(Idx) = vValorOA   '11044=circulo / 9650=Triangulo
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Leer variable LogoOA2] - " & ex.ToString)
        End Try
        '------------------------------------
        '================================================================================



        '---- escribir los valores en cadena de impresion ---------------
        For i As Short = 0 To vVariables.Length - 1
            If vValores(i) = "" Then vValores(i) = " "
            ValoresImpresionSinFichero = ValoresImpresionSinFichero & vValores(i)
            If i < vVariables.Length - 1 Then ValoresImpresionSinFichero = ValoresImpresionSinFichero & "|"
        Next
        '------------------------------------------------------------------



        Try

            If vImpresora = "" Then
                If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_ETIQUETAS, pNCopias) = False Then
                    Exit Sub
                End If

                vImpresora = vIMPRESORA_Seleccionada
                vIMPRESORA_Seleccionada = ""
            End If

            '---- INICIALIZAR --------------------------------
            objPrint = New ImpresionEtiquetas.Etiquetas.clsImprimirEtiquetas

            'objPrint.Impresora = vIMPRESORA_Seleccionada
            objPrint.Impresora = vImpresora

            'nombreTabla = GetNombreTabla(DatosEtiquetas.Datos(2))        
            objPrint.Inicializar() '-INICIALIZAR EL OBJETO
            objPrint.CargaImpreso(vEtiqueta)
            objPrint.EtiquetaPagina = 0
            '---------------------------------------------------            

            For c As Short = 1 To pNCopias
                objPrint.ImprimeGrupoEtiqueta(VariablesImpresion, ValoresImpresionSinFichero, "|")
                objPrint.Imprimiendo()
                If pNSerie_Emisor = "FRHE00000000000" Then '#BORRAR# - Puesto para prueba
                    objPrint.NuevaPagina()
                Else
                    objPrint.m_PrintDocument.Print() 'DEJAR ESTE PRINT
                End If
            Next

            If pNSerie_Emisor = "FRHE00000000000" Then '#BORRAR# - Puesto para prueba
                objPrint.m_PrintDocument.Print()
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[Imprimir] - " & ex.ToString)
        End Try

        objPrint = Nothing

    End Sub

    Public Sub sbCargarArrayTiposArticulos()
        Dim idx As Short = 0

        Try

            ReDim arrTiposArticulos(idx)
            arrTiposArticulos(idx).Codigo = strTiposProductosConstantes.cProductoTerminado
            arrTiposArticulos(idx).Descripcion = "Producto terminado" 'no permitir incluir en escandallo - Pedir nº de serie - Permitir configurar "Productos adicionales" y productos opcionales

            idx = idx + 1
            ReDim Preserve arrTiposArticulos(idx)
            arrTiposArticulos(idx).Codigo = strTiposProductosConstantes.cProductoComercial
            arrTiposArticulos(idx).Descripcion = "Producto comercial" 'no permitir incluir en escandallo - no tiene escandallo - pedir nº de serie

            idx = idx + 1
            ReDim Preserve arrTiposArticulos(idx)
            arrTiposArticulos(idx).Codigo = strTiposProductosConstantes.cProductoIntermedio
            arrTiposArticulos(idx).Descripcion = "Producto intermedio"

            idx = idx + 1
            ReDim Preserve arrTiposArticulos(idx)
            arrTiposArticulos(idx).Codigo = strTiposProductosConstantes.cProductoIntermedioComer
            arrTiposArticulos(idx).Descripcion = "Producto intermedio comercial"

            idx = idx + 1
            ReDim Preserve arrTiposArticulos(idx)
            arrTiposArticulos(idx).Codigo = strTiposProductosConstantes.cMateriaPrima
            arrTiposArticulos(idx).Descripcion = "Materia prima"

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

    End Sub

    Public Sub sbCargarArraySubTipoArticulos()
        Dim idx As Short = 0

        Try

            ReDim arrSubTipoArticulos(idx)
            arrSubTipoArticulos(idx).Codigo = strSubTiposProductosConstantes.cComponenteEmbalaje
            arrSubTipoArticulos(idx).Descripcion = "Componente embalaje"

            idx = idx + 1
            ReDim Preserve arrSubTipoArticulos(idx)
            arrSubTipoArticulos(idx).Codigo = strSubTiposProductosConstantes.cAceite
            arrSubTipoArticulos(idx).Descripcion = "Aceite"

            idx = idx + 1
            ReDim Preserve arrSubTipoArticulos(idx)
            arrSubTipoArticulos(idx).Codigo = strSubTiposProductosConstantes.cCarenado
            arrSubTipoArticulos(idx).Descripcion = "Carenado" 'pedir nº de serie

            idx = idx + 1
            ReDim Preserve arrSubTipoArticulos(idx)
            arrSubTipoArticulos(idx).Codigo = strSubTiposProductosConstantes.cConjuntoAluminio
            arrSubTipoArticulos(idx).Descripcion = "Conjunto aluminio" 'conjunto aluminio

            idx = idx + 1
            ReDim Preserve arrSubTipoArticulos(idx)
            arrSubTipoArticulos(idx).Codigo = strSubTiposProductosConstantes.cOtros
            arrSubTipoArticulos(idx).Descripcion = "Otros" 'Para el resto de tipos

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
        End Try

    End Sub

    Public Sub sbActualizaDatosArticulo(pReferencia As String, Optional pFechaVenta As Integer = 0, Optional pFechaCompra As Integer = 0, Optional pUltCosto As Double = 0)

        If pReferencia.Trim = "." Or pReferencia.Trim.ToUpper = "NR" Or pReferencia.Trim.ToUpper = "NRSC" Then Exit Sub

        Try

            '==========================================================================================================
            'actualizar ficha articulo
            '==========================================================================================================        
            Dim vActualizar As String = ""

            If pFechaCompra <> 0 Then
                vActualizar = vActualizar & "[FechaUltCompra]=" & pFechaCompra
            End If

            If pFechaVenta <> 0 Then
                If vActualizar <> "" Then vActualizar = vActualizar & ","
                vActualizar = vActualizar & "[FechaUltVenta]=" & pFechaVenta
            End If

            If pUltCosto <> 0 Then
                If vActualizar <> "" Then vActualizar = vActualizar & ","
                vActualizar = vActualizar & "[UltimoCosto]=" & Replace(pUltCosto, ",", ".")
            End If

            If vActualizar <> "" Then
                Dim vSQLCommand As New SqlClient.SqlCommand("UPDATE " & lsTablas(iArt).Tabla_Parseada &
                                                    " SET " & vActualizar &
                                                    " WHERE referencia='" & pReferencia & "'", sqlConexion)

                If vSQLCommand.ExecuteNonQuery = 0 Then
                    sbGrabarSicoLog("modSicoGest", "Error al actualizar ficha de articulo '" & pReferencia & "'.", "[Referencia=" & pReferencia & "]")
                End If

                vSQLCommand.Dispose()
            End If
            '==========================================================================================================        

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub

    Public Sub sbActualizaStock_NO_SE_USA(pAlmacen As String, pReferencia As String, pUnidades As Double, Optional pLote As String = "", Optional pResta As Boolean = True, Optional pFechaVenta As Integer = 0, Optional pFechaCompra As Integer = 0, Optional pUltCosto As Double = 0)
        Dim vRegArt As DataRow

        If pReferencia.Trim = "." Or pReferencia.Trim.ToUpper = "NR" Or pReferencia.Trim.ToUpper = "NRSC" Then Exit Sub

        '==========================================================================================================
        'COMPROBAR SI HAY QUE ACTUALIZAR ALMACEN
        '==========================================================================================================                
        vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & pReferencia & "'")
        If IsNothing(vRegArt) = True Then
            Exit Sub
        Else
            If vRegArt("ActualizaAlmacen") <> "S" Then Exit Sub
        End If

        vRegArt = Nothing
        vRegArt = lsTablas(iAlm).LeerRegistro_GetRow(lsTablas(iAlm).Tabla, "codigo='" & pAlmacen & "'")
        If IsNothing(vRegArt) = True Then
            Exit Sub
        Else
            If vRegArt("Actualiza") <> "1" Then Exit Sub
        End If
        '==========================================================================================================        


        If pResta = True Then
            pUnidades = pUnidades * -1
        End If

        '==========================================================================================================
        'ACTUALIZAR STOCK DEL ARTICULO
        '==========================================================================================================        



        Dim vSQLCommand As New SqlClient.SqlCommand("UPDATE " & lsTablas(IArAl).Tabla_Parseada &
                                            " SET StockActual=StockActual+" & Replace(pUnidades, ",", ".") &
                                            " WHERE referencia='" & pReferencia & "' and almacen='" & pAlmacen & "'", sqlConexion)

        Try
            If vSQLCommand.ExecuteNonQuery() = 0 Then 'si no existe el registro se crea
                vSQLCommand.CommandText = "INSERT INTO " & lsTablas(IArAl).Tabla_Parseada & " (Referencia, " &
                                                                                             " Almacen, " &
                                                                                             " StockInicial, " &
                                                                                             " StockActual)" &
                                                                                   " VALUES('" & pReferencia & "'," &
                                                                                           "'" & pAlmacen & "'," &
                                                                                           "'0'," &
                                                                                           "'" & pUnidades & "')"
                If vSQLCommand.ExecuteNonQuery = 0 Then
                    sbGrabarSicoLog("modSicoGest", "Error al actualizar stock", "[Almacen=" & pAlmacen & "][Referencia=" & pReferencia & "][Cantidad=" & pUnidades & "]")
                End If
            End If

        Catch ex As Exception
            sbOnERROR("sbActualizaStock", ex.ToString)
        End Try
        '==========================================================================================================


        Try

            '==========================================================================================================
            'actualizar ficha articulo
            '==========================================================================================================        
            Dim vActualizar As String = ""

            If pFechaCompra <> 0 Then
                vActualizar = vActualizar & "[FechaUltCompra]=" & pFechaCompra
            End If

            If pFechaVenta <> 0 Then
                If vActualizar <> "" Then vActualizar = vActualizar & ","
                vActualizar = vActualizar & "[FechaUltVenta]=" & pFechaVenta
            End If

            If pUltCosto <> 0 Then
                If vActualizar <> "" Then vActualizar = vActualizar & ","
                vActualizar = vActualizar & "[UltimoCosto]=" & Replace(pUltCosto, ",", ".")
            End If

            If vActualizar <> "" Then
                vSQLCommand.CommandText = "UPDATE " & lsTablas(iArt).Tabla_Parseada &
                                                    " SET " & vActualizar &
                                                    " WHERE referencia='" & pReferencia & "'"

                If vSQLCommand.ExecuteNonQuery = 0 Then
                    sbGrabarSicoLog("modSicoGest", "Error al actualizar ficha de articulo '" & pReferencia & "'.", "[Referencia=" & pReferencia & "]")
                End If

            End If

            '==========================================================================================================        

        Catch ex As Exception
            sbOnERROR("sbActualizaStock", ex.ToString)
        End Try



        If pLote = "" Then Exit Sub



        '==========================================================================================================
        'ACTUALIZAR STOCK DEL LOTE
        '==========================================================================================================
        vSQLCommand.CommandText = "UPDATE " & lsTablas(iStLot).Tabla_Parseada &
                                                    " SET StockActual=StockActual+" & Replace(pUnidades, ",", ".") &
                                                    " WHERE referencia='" & pReferencia & "' and lote='" & pLote & "' and almacen='" & pAlmacen & "'"

        Try
            If vSQLCommand.ExecuteNonQuery() = 0 Then 'si no existe el registro se crea
                vSQLCommand.CommandText = "INSERT INTO " & lsTablas(iStLot).Tabla_Parseada & " (Referencia," &
                                                                                             " Lote," &
                                                                                             " Almacen," &
                                                                                             " StockActual," &
                                                                                   " VALUES('" & pReferencia & "'," &
                                                                                           "'" & pLote & "'," &
                                                                                           "'" & pAlmacen & "'," &
                                                                                           "'" & pUnidades & "')"
                If vSQLCommand.ExecuteNonQuery = 0 Then
                    sbGrabarSicoLog("modSicoGest", "Error al actualizar stock lote", "[Almacen=" & pAlmacen & "][Referencia=" & pReferencia & "][Lote=" & pLote & "][Cantidad=" & pUnidades & "]")
                End If
            End If
        Catch ex As Exception
            sbOnERROR("sbActualizaStock", ex.ToString)
        End Try
        '==========================================================================================================

        vSQLCommand.Dispose()

    End Sub

    Public Sub sbCarga_Residuos(ByRef pPuntoVerde() As TipoVerde)

        Idx = 0

        Try
            If lsTablas(iRes).TotalRecords > 0 Then
                ReDim pPuntoVerde(0 To lsTablas(iRes).TotalRecords)
                lsTablas(iRes).MoveFrist()
                Do Until lsTablas(iRes).Status = 9
                    pPuntoVerde(Idx).Codigo = lsTablas(iRes).Fila("codigo").ToString.Trim
                    pPuntoVerde(Idx).Descripcion = lsTablas(iRes).Fila("Descripcion").ToString
                    pPuntoVerde(Idx).Unidades = 0
                    pPuntoVerde(Idx).Precio = lsTablas(iRes).Fila("Importe")
                    pPuntoVerde(Idx).ImporteTipo = 0
                    Idx = Idx + 1
                    lsTablas(iRes).MoveNext()
                Loop
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub

    Public Sub SbCalcula_Residuos(ByVal vUnidades As Double, ByRef pPuntoVerde() As TipoVerde, pCodReciclaje As String, pCodAcumula As String, Optional pImporte As Double = 0, Optional vSoloResiduo As Boolean = True, Optional vSoloAcumula As Boolean = True, Optional vVaciaPverde As Boolean = True)
        'SumaReciclaje = 0 : SumaAcumulado = 0

        ImporteRecicla = 0 : ImporteAcu = 0

        If vSoloResiduo = True And vVaciaPverde = True Then
            For i As Short = 0 To UBound(pPuntoVerde)
                pPuntoVerde(i).Unidades = 0
                pPuntoVerde(i).ImporteTipo = 0
            Next i
        End If

        Try
            For j As Short = 0 To UBound(pPuntoVerde)
                If vSoloResiduo = True Then
                    If pCodReciclaje.Trim <> "" Then
                        If pPuntoVerde(j).Codigo = pCodReciclaje.Trim Then
                            pPuntoVerde(j).Unidades = pPuntoVerde(j).Unidades + vUnidades
                            If pImporte <> 0 Then
                                ImporteRecicla = vUnidades * pImporte
                            Else
                                ImporteRecicla = vUnidades * pPuntoVerde(j).Precio
                            End If

                            pPuntoVerde(j).ImporteTipo = pPuntoVerde(j).ImporteTipo + ImporteRecicla
                            'SumaReciclaje = SumaReciclaje + pPuntoVerde(j).ImporteTipo 'D1-147
                            SumaReciclaje = SumaReciclaje + ImporteRecicla  'D1-147
                        End If
                    End If
                End If

                If vSoloAcumula = True Then
                    If pCodAcumula.Trim <> "" Then
                        If pPuntoVerde(j).Codigo = pCodAcumula.Trim Then
                            pPuntoVerde(j).Unidades = pPuntoVerde(j).Unidades + vUnidades
                            If pImporte <> 0 Then
                                ImporteAcu = vUnidades * pImporte
                            Else
                                ImporteAcu = vUnidades * pPuntoVerde(j).Precio
                            End If

                            pPuntoVerde(j).ImporteTipo = pPuntoVerde(j).ImporteTipo + ImporteAcu
                            SumaAcumulado = SumaAcumulado + pPuntoVerde(j).ImporteTipo
                        End If
                    End If
                End If
            Next j

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub

    'GRABAR REGISTRO DE E-MAIL ENVIADO
    Public Sub sbGrabarEnvioEmail(pTipo As String, pNumeroDocumento As String, pCodigoDestino As String, pPara As String, pCC As String, pCCO As String)

        Try

            lsTablas(iEEnv).AddNew()
            lsTablas(iEEnv).Fila("Tipo") = pTipo  'O=Oferta / PP=Pedido Proveedor / A=Albaran / F=Factura
            lsTablas(iEEnv).Fila("FechaEnvio") = fnValidaFecha(Now.ToString("dd/MM/yyyy"), SentidoFecha.F_Grabar)
            lsTablas(iEEnv).Fila("HoraEnvio") = Now.ToString("HH:mm")
            lsTablas(iEEnv).Fila("NumeroDocumento") = pNumeroDocumento
            lsTablas(iEEnv).Fila("Destino") = pCodigoDestino
            lsTablas(iEEnv).Fila("Para") = pPara
            lsTablas(iEEnv).Fila("CC") = pCC
            lsTablas(iEEnv).Fila("CCO") = pCCO
            lsTablas(iEEnv).Fila("Usuario") = vCodOper
            lsTablas(iEEnv).Insert()
            If lsTablas(iEEnv).Status <> 0 Then
                sbERRORES(lsTablas(iEEnv), "modSicoGest", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub

    Public Function fnLeerRiesgoCliente(pCliente As String, Optional pDesdeFecha As Integer = 0, Optional pHastaFecha As Integer = 0) As eRiesgoCliente

        fnLeerRiesgoCliente.ImporteAlbaranes = 0
        fnLeerRiesgoCliente.ImporteAlbaranes = 0
        fnLeerRiesgoCliente.ImporteAcumulado = 0

        If pDesdeFecha = 0 Then Exit Function

        'Dim vSQLImpAlb As String = "(SELECT isnull(sum(liquido),0) FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE cliente='" & pCliente & "' and facturado<>'S' and (TipoDoc='B' or TipoDoc='C') and fecha>=" & pDesdeFecha & " and fecha<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpAlb" 'importe pendiente de albaranes
        'Dim vSQLImpAlbA As String = "(SELECT isnull(sum(liquido),0) FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE cliente='" & pCliente & "' and facturado<>'S' and TipoDoc='A' and fecha>=" & pDesdeFecha & " and fecha<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpAlbA" 'importe pendiente de albaranes        
        'Dim vSQLImpFac As String = "(SELECT isnull(sum(importe_ftra-importe_cobrado),0) FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE cliente='" & pCliente & "' and cobrado=0 and Tipo_Doc='F' and fecha_Ftra>=" & pDesdeFecha & " and fecha_Ftra<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpFac" 'importe pendiente de facturas
        'Dim vSQLImpFacA As String = "(SELECT isnull(sum(importe_ftra-importe_cobrado),0) FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE cliente='" & pCliente & "' and cobrado=0 and Tipo_Doc='A' and fecha_Ftra>=" & pDesdeFecha & " and fecha_Ftra<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpFacA" 'importe pendiente de facturas Abono
        Dim vSQLClienteFact As String = "(SELECT codigo FROM " & lsTablas(iCli).Tabla_Parseada & " where facturarA='" & pCliente & "')"
        Dim vSQLImpAlb As String = "(SELECT isnull(sum(liquido),0) FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE cliente IN " & vSQLClienteFact & " and facturado<>'S' and (TipoDoc='B' or TipoDoc='C') and fecha>=" & pDesdeFecha & " and fecha<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpAlb" 'importe pendiente de albaranes
        Dim vSQLImpAlbA As String = "(SELECT isnull(sum(liquido),0) FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE cliente IN " & vSQLClienteFact & " and facturado<>'S' and TipoDoc='A' and fecha>=" & pDesdeFecha & " and fecha<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpAlbA" 'importe pendiente de albaranes        
        Dim vSQLImpFac As String = "(SELECT isnull(sum(importe_ftra-importe_cobrado),0) FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE cliente IN " & vSQLClienteFact & " and cobrado=0 and Tipo_Doc='F' and fecha_Ftra>=" & pDesdeFecha & " and fecha_Ftra<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpFac" 'importe pendiente de facturas
        Dim vSQLImpFacA As String = "(SELECT isnull(sum(importe_ftra-importe_cobrado),0) FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE cliente IN " & vSQLClienteFact & " and cobrado=0 and Tipo_Doc='A' and fecha_Ftra>=" & pDesdeFecha & " and fecha_Ftra<=" & IIf(pHastaFecha = 0, 99999999, pHastaFecha) & ") as ImpFacA" 'importe pendiente de facturas Abono
        Dim vSQL As String = ""

        Try

            '---- ALBARANES Y FACTURAS PENDIENTES ------------
            fnAbreTablaAux(iAux2, Icab, "modSicoGest") 'para comprobar si existe la tabla de años anteriores
            vSQL = "select " & vSQLImpAlb & "," & vSQLImpAlbA & "," & vSQLImpFac & "," & vSQLImpFacA
            lsTablas(iAux2).Lector_Cargar(vSQL)
            If lsTablas(iAux2).Lector.Read = True Then
                fnLeerRiesgoCliente.ImporteAlbaranes = lsTablas(iAux2).Lector("ImpAlb") - lsTablas(iAux2).Lector("ImpAlbA")
                fnLeerRiesgoCliente.ImporteFacturas = lsTablas(iAux2).Lector("ImpFac") - lsTablas(iAux2).Lector("ImpFacA")
                fnLeerRiesgoCliente.ImporteAcumulado = fnLeerRiesgoCliente.ImporteAlbaranes + fnLeerRiesgoCliente.ImporteFacturas
            End If
            '------------------------------------------------

        Catch ex As Exception
            sbOnERROR("modSicoGest", "Leyendo albaranes/facturas pendientes", "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux2).Lector_Cerrar()
        If IsNothing(lsTablas(iAux2)) = False Then fnCierraTablaAux(lsTablas(iAux2))

    End Function

    Public Sub sbCrearLote(pReferencia As String, pLote As String, pFechaCaducidad As String, pFechaCreacion As String)

        Try

            '===========================================================================
            'CREAR LOTE NUEVO 
            '===========================================================================
            If lsTablas(iLot).GetEqual("Referencia='" & pReferencia & "' AND Lote='" & pLote & "'") = False Then
                lsTablas(iLot).AddNew()
                lsTablas(iLot).Fila("referencia") = pReferencia
                lsTablas(iLot).Fila("lote") = pLote
                lsTablas(iLot).Fila("fechaCad") = fnValidaFecha(pFechaCaducidad, SentidoFecha.F_Grabar)
                lsTablas(iLot).Fila("fechalote") = fnValidaFecha(pFechaCreacion, SentidoFecha.F_Grabar)
                lsTablas(iLot).Insert()
                If lsTablas(iLot).Status <> 0 Then
                    sbERRORES(lsTablas(iLot), "modSicoGest", "[Referencia=" & pReferencia & "][Lote=" & pLote & "][FCaducidad=" & pFechaCaducidad & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If
            '===========================================================================

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString, "[Referencia=" & pReferencia & "][Lote=" & pLote & "][FechaCaducidad=" & pFechaCaducidad & "]")
        End Try


        Try

            '===========================================================================
            'CREAR STOCK LOTE NUEVO 
            '===========================================================================
            'If lsTablas(iStLot).GetEqual("Referencia='" & pReferencia & "' AND Lote='" & pLote & "'") = False Then
            '    lsTablas(iStLot).AddNew()
            '    lsTablas(iStLot).Fila("referencia") = pReferencia
            '    lsTablas(iStLot).Fila("lote") = pLote
            '    lsTablas(iStLot).Fila("StockInicial") = 0
            '    lsTablas(iStLot).Insert()
            '    If lsTablas(iStLot).Status <> 0 Then
            '        sbERRORES(lsTablas(iStLot), "modSicoGest", "[Referencia=" & pReferencia & "][Lote=" & pLote & "]")
            '        Exit Sub
            '    End If
            'End If
            '===========================================================================

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString, "[Referencia=" & pReferencia & "][Lote=" & pLote & "]")
        End Try


    End Sub

    Public Sub sbGraba_Gestion_Documental(ByVal CliPro As String, ByVal vNombre As String, ByVal vTipoDoc As String, ByVal vfechaDocu As Integer, ByVal vDocu As String, ByVal vDescriDocu As String)
        '---- #viejo# ------------------------------------------
        'Try
        '    If lsTablas(iADocu).GetEqual("Documento='" & vDocu & "'") = False Then
        '        lsTablas(iADocu).AddNew()
        '        lsTablas(iADocu).Fila("CliPro") = CliPro
        '        lsTablas(iADocu).Fila("Nombre") = vNombre
        '        lsTablas(iADocu).Fila("TipoDocumento") = vTipoDoc
        '        lsTablas(iADocu).Fila("Documento") = vDocu
        '        lsTablas(iADocu).Fila("FechaDocumento") = vfechaDocu
        '        lsTablas(iADocu).Fila("DescripcionDocumento") = vDescriDocu & "-" & vDocu
        '        lsTablas(iADocu).Fila("NombreDocumento") = vDocu & ".Pdf"
        '        lsTablas(iADocu).Fila("OrdenDocumento") = "00001"
        '        lsTablas(iADocu).Fila("Carpeta") = vAnoCurso
        '        lsTablas(iADocu).Insert()
        '    Else
        '        lsTablas(iADocu).Fila("CliPro") = CliPro
        '        lsTablas(iADocu).Fila("Nombre") = vNombre
        '        lsTablas(iADocu).Fila("FechaDocumento") = vfechaDocu
        '        lsTablas(iADocu).Update()
        '    End If

        '    If lsTablas(iADocu).Status <> 0 Then
        '        sbERRORES(lsTablas(iADocu), "sbGraba_Gestion_Documental", "[CliPro=" & CliPro & "][Nombre=" & vNombre & "][TipoDocumento=" & vTipoDoc & "][Documento=" & vDocu & "][FechaDocumento=" & vfechaDocu & "][DescripcionDocumento=" & vDescriDocu & "-" & vDocu & "][NombreDocumento=" & vDocu & ".pdf][Carpeta=" & vAnoCurso & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
        '    End If

        'Catch ex As Exception
        '    sbOnERROR("sbGraba_Gestion_Documental", ex.ToString)
        'End Try
        '---- #viejo# ------------------------------------------
    End Sub

    Public Sub sbGraba_Debitos(ByVal vTipodoc As String, ByVal vAño As String, ByVal vSerie As String, ByVal vLetra As String, ByVal vNftra As String, ByVal vFechaFtra As Integer, ByVal vCliente As String, ByVal vImporte As Double, ByVal vCobrado As Boolean, Optional ByVal bActualizaCobrado As Boolean = False, Optional ByVal vImporteCobrado As Double = 0)

        '==============================================================================================================================================
        '= bActualizaCobrado solo se tiene que pasar cuando se realizan los cobros de las facturas desde la pantalla de Facturas pendientes de Cobro. =
        '= dImporteCobrado lo mismo.                                                                                                                  =
        '= En grabacion de Albaranes y facturacion estas variables no se le pasa ya que son opcionales.                                               =
        ' =============================================================================================================================================

        Dim Inserta As Boolean = False
        Try
            If lsTablas(Idebitos).GetEqual("Tipo_Doc='" & vTipodoc & "' and Año='" & vAño & "' and Serie='" & vSerie & "' and Numero_Ftra='" & vNftra & "'") = False Then
                lsTablas(Idebitos).AddNew()

                ' Mod 28/04/2017. Si el debito es nuevo el importe cobrado siempre a 0
                lsTablas(Idebitos).Fila("Importe_Cobrado") = 0
                Inserta = True
            End If
            lsTablas(Idebitos).Fila("Tipo_Doc") = vTipodoc
            lsTablas(Idebitos).Fila("Año") = vAño
            lsTablas(Idebitos).Fila("Serie") = vSerie
            lsTablas(Idebitos).Fila("Letra_Serie") = vLetra
            lsTablas(Idebitos).Fila("Numero_Ftra") = vNftra
            lsTablas(Idebitos).Fila("Fecha_Ftra") = vFechaFtra
            lsTablas(Idebitos).Fila("Cliente") = vCliente
            lsTablas(Idebitos).Fila("Importe_Ftra") = vImporte

            If vCobrado = False Then
                lsTablas(Idebitos).Fila("Importe_Cobrado") = 0
            Else
                lsTablas(Idebitos).Fila("Importe_Cobrado") = vImporte
            End If

            If bActualizaCobrado Then
                lsTablas(Idebitos).Fila("Importe_Cobrado") = vImporteCobrado
            End If

            lsTablas(Idebitos).Fila("Cobrado") = vCobrado

            If Inserta = True Then
                lsTablas(Idebitos).Insert()
            Else
                lsTablas(Idebitos).Update()
            End If

            If lsTablas(Idebitos).Status <> 0 Then
                sbERRORES(lsTablas(Idebitos), "sbGraba_Debitos", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR("sbGraba_Debitos", ex.ToString)
        End Try
    End Sub

    Function fnBusca_Nombre(ByVal TipoDocu As String, ByVal Orden As String) As String
        '---- #viejo# ------------------------------------------
        'Dim NumeroOrden As Integer = 0
        'Dim vCadenaSQL As String
        'Dim Vsql As SqlClient.SqlDataReader

        'fnBusca_Nombre = "00001"

        'vCadenaSQL = "Select * from " & lsTablas(iADocu).Tabla_Parseada & " where CliPro ='" & Orden & "' and Tipodocumento='" & TipoDocu & "' ORDER BY OrdenDocumento DESC"

        'Vsql = lsTablas(iADocu).SeleccionarSQLaDataReader(vCadenaSQL)

        'Try

        '    If IsNothing(Vsql) = False Then
        '        Do Until Vsql.Read = False
        '            NumeroOrden = SDbl(fnRight(Vsql.Item("OrdenDocumento").ToString.Trim, 5)) + 1
        '            fnBusca_Nombre = Format(NumeroOrden, "00000")
        '            Exit Do
        '        Loop
        '        Vsql.Close()
        '        Vsql = Nothing
        '    End If

        'Catch ex As Exception
        '    sbOnERROR("modSicogest", ex.ToString)
        'End Try
        '---- #viejo# ------------------------------------------
    End Function

#End Region

#Region "Regulariza Almacén"

    Sub sbRegulariza_Almacen(ByRef Vprogreso As System.Windows.Forms.ProgressBar, ByRef vPanelMensaje As SicontrolesWindowsNET.Panel.SicoPanel, ByRef vRegistrosTotal As SicontrolesWindowsNET.Texto.SicoNum, ByRef vRegistrosActual As SicontrolesWindowsNET.Texto.SicoNum)
        Dim vSQLResta As String = ""
        Dim vSQLSuma As String = ""
        Dim vSQLExiste As String = "isnull((select id from " & lsTablas(iArt).Tabla_Parseada & " where referencia=p.referencia),0) as Existe"

        Application.DoEvents()

        Try

            '  Traspasos

            fnAbreTablaAux(iAux1, iTAl, "sbRegulariza_Almacen")

            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " ORDER BY Fecha,Numero"


            vPanelMensaje.Texto = "Regularizando Traspasos."

            Application.DoEvents()

            vRegistrosTotal.Value = lsTablas(iAux1).TotalRecords

            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0
            vNumeroRegistros = vRegistrosTotal.Value


            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)


            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False

                        vContador = vContador + 1
                        If vContador <= vNumeroRegistros Then Vprogreso.Value = Int(vContador * 100 / vNumeroRegistros)
                        Application.DoEvents()
                        vRegistrosActual.Value = vContador
                        Application.DoEvents()
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

            Catch ex As Exception
                sbOnERROR("sbRegulariza_Almacen", ex.ToString)
            End Try



            fnAbreTablaAux(iAux1, iDRec, "sbRegulariza_Almacen")

            '   Compras
            vSQLResta = "isnull((select sum(unidades) FROM " & lsTablas(iDRec).Tabla_Parseada & " where referencia=p.referencia and almacen=p.almacen and referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' and (anopedido='20' or anopedido='40') group by referencia,almacen),0) as RestaUnidades"
            vSQLSuma = "isnull((select sum(unidades) FROM " & lsTablas(iDRec).Tabla_Parseada & " where referencia=p.referencia and almacen=p.almacen and referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' and  (anopedido='10' or anopedido='30' or tipodocu='R') group by referencia,almacen),0) as SumaUnidades"


            vSQL = "SELECT referencia,almacen," & vSQLExiste & "," & vSQLResta & "," & vSQLSuma & " FROM " & lsTablas(iAux1).Tabla_Parseada & " p group by referencia,almacen having " & vFiltroAlmacen


            vPanelMensaje.Texto = "Regularizando Compras."

            Application.DoEvents()

            If lsTablas(iAux1).RecordCount > 0 Then
                vRegistrosTotal.Value = CInt(lsTablas(iDRec).SeleccionarSQLaDataSet("SELECT TOP 1 referencia," & vSQLExiste & "," & vSQLResta & "," & vSQLSuma & ", row_number() OVER(order by referencia desc) as total" & " FROM " & lsTablas(iAux1).Tabla_Parseada & " p group by referencia,almacen having " & vFiltroAlmacen & " order by referencia asc").Tables(0).Rows(0)("Total"))
            End If

            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0
            vNumeroRegistros = vRegistrosTotal.Value


            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)


            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False

                        vContador = vContador + 1
                        If vContador <= vNumeroRegistros Then Vprogreso.Value = Int(vContador * 100 / vNumeroRegistros)
                        Application.DoEvents()
                        vRegistrosActual.Value = vContador
                        Application.DoEvents()
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

            Catch ex As Exception
                sbOnERROR("sbRegulariza_Almacen", ex.ToString)
            End Try


            '   Ventas

            '   Ventas
            vSQLResta = "isnull((select sum(unidades) FROM " & lsTablas(Idet).Tabla_Parseada & " where referencia=p.referencia and almacen=p.almacen and referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and (tipodoc='B' or tipodoc='C' or tipodoc='F' or tipodoc='E' or tipodoc='T') group by referencia,almacen),0) as RestaUnidades"
            vSQLSuma = "isnull((select sum(unidades) FROM " & lsTablas(Idet).Tabla_Parseada & " where referencia=p.referencia and almacen=p.almacen and referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and (tipodoc='A' or tipodoc='D' or tipodoc='R') group by referencia,almacen),0) as SumaUnidades"

            fnAbreTablaAux(iAux1, Idet, "sbRegulariza_Almacen")

            vSQL = "SELECT referencia,almacen," & vSQLExiste & "," & vSQLResta & "," & vSQLSuma & " FROM " & lsTablas(Idet).Tabla_Parseada & " p where referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' group by referencia,almacen having " & vFiltroAlmacen

            vPanelMensaje.Texto = "Regularizanco Ventas."

            Application.DoEvents()

            If lsTablas(iAux1).RecordCount > 0 Then
                vRegistrosTotal.Value = CInt(lsTablas(Idet).SeleccionarSQLaDataSet("SELECT TOP 1 referencia," & vSQLExiste & "," & vSQLResta & "," & vSQLSuma & ", row_number() OVER(order by referencia desc) as total" & " FROM " & lsTablas(iAux1).Tabla_Parseada & " p group by referencia,almacen having " & vFiltroAlmacen & " order by referencia asc").Tables(0).Rows(0)("Total"))
            End If

            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0
            vNumeroRegistros = vRegistrosTotal.Value


            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        vContador = vContador + 1
                        If vContador <= vNumeroRegistros Then Vprogreso.Value = Int(vContador * 100 / vNumeroRegistros)
                        Application.DoEvents()
                        vRegistrosActual.Value = vContador
                        Application.DoEvents()
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

            Catch ex As Exception
                sbOnERROR("sbRegulariza_Almacen", ex.ToString)
            End Try


            '   Excandallo Ventas
            fnAbreTablaAux(iAux1, iEVta, "sbRegulariza_Almacen")

            vSQLResta = "isnull((select sum(unidadesdesc) FROM " & lsTablas(iEVta).Tabla_Parseada & " where referencia=p.referencia and almacen=p.almacen and referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' and (tipodoc='B' or tipodoc='C' or tipodoc='F' or tipodoc='E' or tipodoc='T') group by referencia,almacen),0) as RestaUnidades"
            vSQLSuma = "isnull((select sum(unidadesdesc) FROM " & lsTablas(iEVta).Tabla_Parseada & " where referencia=p.referencia and almacen=p.almacen and referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' and (tipodoc='A' or tipodoc='D' or tipodoc='R') group by referencia,almacen),0) as SumaUnidades"

            vSQL = "SELECT referencia,almacen," & vSQLExiste & "," & vSQLResta & "," & vSQLSuma & " FROM " & lsTablas(iEVta).Tabla_Parseada & " p where referencia<>'.' and referencia<>'NR' and referencia<>'NRSC' group by referencia,almacen having " & vFiltroAlmacen

            vPanelMensaje.Texto = "Regularizanco Escandallo."

            Application.DoEvents()
            If lsTablas(iAux1).RecordCount > 0 Then
                vRegistrosTotal.Value = CInt(lsTablas(iEVta).SeleccionarSQLaDataSet("SELECT TOP 1 referencia," & vSQLExiste & "," & vSQLResta & "," & vSQLSuma & ", row_number() OVER(order by referencia desc) as total" & " FROM " & lsTablas(iAux1).Tabla_Parseada & " p group by referencia,almacen having " & vFiltroAlmacen & " order by referencia asc").Tables(0).Rows(0)("Total"))
            End If

            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0
            vNumeroRegistros = vRegistrosTotal.Value


            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            If IsNothing(vSQLLectura) = False Then
                Do Until vSQLLectura.Read = False

                    vContador = vContador + 1
                    If vContador <= vNumeroRegistros Then Vprogreso.Value = Int(vContador * 100 / vNumeroRegistros)
                    Application.DoEvents()
                    vRegistrosActual.Value = vContador
                    Application.DoEvents()
                Loop
                vSQLLectura.Close()
                vSQLLectura = Nothing
            End If

        Catch ex As Exception
            sbOnERROR("sbRegulariza_Almacen", ex.ToString)
        End Try

    End Sub


    Sub sbCrea_IPmcmedio(ByRef Vprogreso As System.Windows.Forms.ProgressBar, ByRef vPanelMensaje As SicontrolesWindowsNET.Panel.SicoPanel, ByRef vRegistrosTotal As SicontrolesWindowsNET.Texto.SicoNum, ByRef vRegistrosActual As SicontrolesWindowsNET.Texto.SicoNum)
        Dim VSQLaux As String = ""

        Try

            vFiltroReferencia = "(Referencia <> '.' and Referencia <> 'NR' and referencia <> 'NRSC' "
            vFiltroCantidad = " and Unidades <> '0')"

            fnAbreTablaAux(iAux3, iArt, "sbCrea_IPmcmedio")

            '==========================================================================================================
            'Compras
            '==========================================================================================================
            fnAbreTablaAux(iAux1, iDRec, "sbCrea_IPmcmedio")

            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltroAlmacen & vFiltroReferencia & vFiltroCantidad & " AND (AnoPedido='10' or TipoDocu='R') ORDER BY FechaRecep"

            vPanelMensaje.Texto = "Generando Archivo Intermedio Compras.."

            Application.DoEvents()

            vRegistrosTotal.Value = lsTablas(iAux1).SeleccionarSQLaDataSet(vSQL).Tables(0).Rows.Count

            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0
            vNumeroRegistros = vRegistrosTotal.Value

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False

                        vContador = vContador + 1
                        If vContador <= vNumeroRegistros Then Vprogreso.Value = Int(vContador * 100 / vNumeroRegistros)
                        Application.DoEvents()
                        vRegistrosActual.Value = vContador
                        Application.DoEvents()

                        vTipo = 1

                        'If vSQLLectura("Tipodocu") = "C" Then
                        '    Select Case vSQLLectura("Anopedido")
                        '        Case "10" : vTipo = 1 '   Compra
                        '        Case "20" : vTipo = 6 '   Devolucion
                        '        Case "30" : vTipo = 2 '   Entrada Ajuste
                        '        Case "40" : vTipo = 5 '   Salida Ajuste
                        '    End Select
                        'Else
                        '    vTipo = 1 '   Recepción de Pedido
                        'End If

                        ' Grabo Intermedio
                        sbGrabaIntermedio(vSQLLectura("Referencia"), vSQLLectura("FechaRecep"), vTipo, vSQLLectura("Almacen"), vSQLLectura("Numero"), vSQLLectura("Proveedor"), vSQLLectura("Unidades"), vSQLLectura("NetoUnitario"))
                    Loop

                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

            Catch ex As Exception
                sbOnERROR("modSicoGest", ex.ToString, "[Grabando Compras en " & lsTablas(IregulaPmc).Tabla_Parseada)
            End Try
            '==========================================================================================================



            '==========================================================================================================
            'Ventas
            '==========================================================================================================
            fnAbreTablaAux(iAux1, Idet, "sbCrea_IPmcmedio")

            vSQL = "(SELECT referencia, Fecha ,'3' as Tipo, almacen, sum(unidades) as SumaUnidades,'0' as Costo FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE isnull((select id FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=d.referencia),'0')>'0' AND (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and " & vFiltroAlmacen & vFiltroReferencia & vFiltroCantidad & " GROUP BY referencia,fecha,almacen)"

            vPanelMensaje.Texto = "Generando Archivo Intermedio Ventas.."

            Application.DoEvents()

            Try

                If lsTablas(IregulaPmc).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IregulaPmc).Tabla_Parseada & " (Referencia, " &
                                                                                                                "Fecha," &
                                                                                                                 "Tipo," &
                                                                                                                "Almacen," &
                                                                                                                 "Unidades," &
                                                                                                                 "Precio) " & vSQL) = False Then
                    sbGrabarSQLlog(lsTablas(IregulaPmc), "modSicoGest", "Error al grabar registro de Venta en " & lsTablas(IregulaPmc).Tabla_Parseada & vbCrLf & lsTablas(IregulaPmc).ErrorDesc)
                    MsgBox("Error al Insertar Archivo Intermedio." & vbCrLf & lsTablas(IregulaPmc).ErrorMsg, MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                sbOnERROR("modSicoGest", ex.ToString, "[Grabando Ventas en " & lsTablas(IregulaPmc).Tabla_Parseada)
            End Try
            '==========================================================================================================



            '==========================================================================================================
            'ABONOS
            '==========================================================================================================
            fnAbreTablaAux(iAux1, Idet, "sbCrea_IPmcmedio")

            vSQL = "(SELECT referencia, Fecha ,'4' as Tipo, almacen, sum(unidades) as SumaUnidades,'0' as Costo FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE isnull((select id FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=d.referencia),'0')>'0' AND (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and " & vFiltroAlmacen & vFiltroReferencia & vFiltroCantidad & " GROUP BY referencia,fecha,almacen)"

            Try

                If lsTablas(IregulaPmc).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IregulaPmc).Tabla_Parseada & " (Referencia, " &
                                                                                                                "Fecha," &
                                                                                                                 "Tipo," &
                                                                                                                 "Almacen," &
                                                                                                                 "Unidades," &
                                                                                                                 "Precio) " & vSQL) = False Then
                    sbGrabarSQLlog(lsTablas(IregulaPmc), "modSicoGest", "Error al grabar registro de Abono en " & lsTablas(IregulaPmc).Tabla_Parseada & vbCrLf & lsTablas(IregulaPmc).ErrorDesc)
                    MsgBox("Error al Insertar Archivo Intermedio." & vbCrLf & lsTablas(IregulaPmc).ErrorMsg, MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                sbOnERROR("modSicoGest", ex.ToString, "[Grabando Ventas (Abonos) en " & lsTablas(IregulaPmc).Tabla_Parseada)
            End Try
            '==========================================================================================================



            '==========================================================================================================
            'Escandallo Ventas
            '==========================================================================================================            
            fnAbreTablaAux(iAux1, iEVta, "sbCrea_IPmcmedio")

            vFiltroReferencia = "(RefEscandallo <> '.' and RefEscandallo <> 'NR' and RefEscandallo <> 'NRSC' "
            vFiltroCantidad = " and UnidadesDesc <> '0')"

            vSQL = "(SELECT RefEscandallo,fecha,'3' as tipo, almacen, sum(unidadesDesc) as SumaUnidades,'0' as Costo FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE isnull((select id FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=d.RefEscandallo),'0')>'0' AND (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and " & vFiltroAlmacen & vFiltroReferencia & vFiltroCantidad & " group by RefEscandallo,fecha,almacen)"

            VSQLaux = "MERGE " & lsTablas(IregulaPmc).Tabla_Parseada & " as [TD]" & '[TD] = tabla destino
                     " USING " & vSQL & " as [TO]" & '[TO] = tabla origen
                     " ON ([TD].referencia=[TO].RefEscandallo) AND ([TD].fecha=[TO].fecha) AND ([TD].almacen=[TO].almacen) AND ([TD].tipo=[TO].tipo)" & 'comprobar si existe registro en destino
                     " WHEN MATCHED THEN UPDATE SET [TD].unidades=[TD].unidades+[TO].SumaUnidades" &  'actualizar registro
                     " WHEN NOT MATCHED THEN INSERT (referencia,fecha,tipo,almacen,unidades,precio) VALUES ([TO].RefEscandallo,[TO].fecha,[TO].TIPO,[TO].almacen,[TO].SumaUnidades,[TO].Costo);" 'nuevo registro

            vPanelMensaje.Texto = "Generando Archivo Intermedio Escandallo.."

            Application.DoEvents()

            Try

                If lsTablas(IregulaPmc).Ejecuta_SQL_Conexion(VSQLaux) = False Then
                    sbGrabarSQLlog(lsTablas(IregulaPmc), "modSicoGest", "Error al grabar registro de Escandallo Venta en " & lsTablas(IregulaPmc).Tabla_Parseada & vbCrLf & lsTablas(IregulaPmc).ErrorDesc)
                    MsgBox("Error al Insertar Archivo Intermedio." & vbCrLf & lsTablas(IregulaPmc).ErrorMsg, MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                sbOnERROR("modSicoGest", ex.ToString, "[Grabando Escandallo Ventas en " & lsTablas(IregulaPmc).Tabla_Parseada)
            End Try
            '==========================================================================================================



            '==========================================================================================================
            'Escandallo Ventas Abono
            '==========================================================================================================            
            fnAbreTablaAux(iAux1, iEVta, "sbCrea_IPmcmedio")

            vFiltroReferencia = "(RefEscandallo <> '.' and RefEscandallo <> 'NR' and RefEscandallo <> 'NRSC' "
            vFiltroCantidad = " and UnidadesDesc <> '0')"

            vSQL = "(SELECT RefEscandallo,fecha,'4' as tipo, almacen, sum(unidadesDesc) as SumaUnidades,'0' as Costo FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE isnull((select id FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=d.referencia),'0')>'0' AND (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and " & vFiltroAlmacen & vFiltroReferencia & vFiltroCantidad & " group by RefEscandallo,fecha,almacen)"

            VSQLaux = "MERGE " & lsTablas(IregulaPmc).Tabla_Parseada & " as [TD]" & '[TD] = tabla destino
                     " USING " & vSQL & " as [TO]" & '[TO] = tabla origen
                     " ON ([TD].referencia=[TO].RefEscandallo) AND ([TD].fecha=[TO].fecha) AND ([TD].almacen=[TO].almacen) AND ([TD].tipo=[TO].tipo)" & 'comprobar si existe registro en destino
                     " WHEN MATCHED THEN UPDATE SET [TD].unidades=[TD].unidades+[TO].SumaUnidades" &  'actualizar registro
                     " WHEN NOT MATCHED THEN INSERT (referencia,fecha,tipo,almacen,unidades,precio) VALUES ([TO].RefEscandallo,[TO].fecha,[TO].TIPO,[TO].almacen,[TO].SumaUnidades,[TO].Costo);" 'nuevo registro

            Try

                If lsTablas(IregulaPmc).Ejecuta_SQL_Conexion(VSQLaux) = False Then
                    sbGrabarSQLlog(lsTablas(IregulaPmc), "modSicoGest", "Error al grabar registro de Escandallo Venta Abono en " & lsTablas(IregulaPmc).Tabla_Parseada & vbCrLf & lsTablas(IregulaPmc).ErrorDesc)
                    MsgBox("Error al Insertar Archivo Intermedio." & vbCrLf & lsTablas(IregulaPmc).ErrorMsg, MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                sbOnERROR("modSicoGest", ex.ToString, "[Grabando Escandallo Ventas Abono en " & lsTablas(IregulaPmc).Tabla_Parseada)
            End Try
            '==========================================================================================================

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub



    Sub sbGrabaIntermedio(ByVal vRefe As String, ByVal vFecha As Integer, ByVal vTpo As Integer, ByVal vAlmacen As String, ByVal vNumeroDoc As String, vProve As String, ByVal vUnidades As Double, ByVal vPrecio As Double)

        Try
            ' Compruebo que exista el Articulo
            VregArticulo = lsTablas(iAux3).LeerRegistro_GetRow(lsTablas(iAux3).Tabla_Parseada, "Referencia='" & vRefe & "'")

            If IsNothing(VregArticulo) = True Then Exit Sub

            ' Leo el Fichero Intermedio
            VregInter = lsTablas(IregulaPmc).LeerRegistro_GetRow(lsTablas(IregulaPmc).Tabla_Parseada, "Referencia='" & vRefe & "' and fecha='" & vFecha & "' and Tipo='" & vTipo & "' and Almacen='" & vAlmacen & "'")

            If IsNothing(VregInter) = True Then vExis = False Else vExis = True

            If vExis = False Then
                vSumaCanti = vUnidades
            Else
                vSumaCanti = VregInter("Unidades") + vUnidades
            End If

            vCto = 0

            '===================================================================================================================
            'CALCULAR PMC (SOLO EN COMPRAS)
            '===================================================================================================================
            If vTipo = 1 Then 'COMPRAS
                vPortes = 0 : vDescuentos = 0 : vTotalDocumento = 0 : vCosto = 0
                VregCabeRec = lsTablas(iAux2).LeerRegistro_GetRow(lsTablas(iAux2).Tabla_Parseada, "Numero='" & vNumeroDoc & "' and Proveedor='" & vProve & "'")

                If IsNothing(VregCabeRec) = False Then
                    vPortes = VregCabeRec("Portes") + VregCabeRec("ImpOtrosCargos") '   Portes + Otros Gastos
                    vDescuentos = VregCabeRec("DtoPPago")                           '   Dto.P.P. 
                    'vTotalDocumento = VregCabeRec("TotalDocumento")                  '   Total Importe
                    vTotalDocumento = VregCabeRec("TotalDocumento") - vPortes + vDescuentos '   Total Importe
                End If

                vCosto = vPrecio

                '---- Miro si tiene Portes ------------------------------------------------
                vPt1 = 0
                If vPortes <> 0 Then
                    If vTotalDocumento <> 0 Then vPt1 = vCosto * vPortes / vTotalDocumento
                    vCto = vCosto + vPt1
                End If
                '--------------------------------------------------------------------------

                '---- Miro si tiene Descuentos --------------------------------------------
                vPt1 = 0
                If vDescuentos <> 0 Then
                    If vTotalDocumento <> 0 Then vPt1 = vCosto * vDescuentos / vTotalDocumento
                    If vCto <> 0 Then
                        vCto = vCto - vPt1
                    Else
                        vCto = vCosto - vPt1
                    End If
                End If
                If vPortes + vDescuentos = 0 Then vCto = vCosto
                '--------------------------------------------------------------------------

                If vExis = False Then 'NUEVO REGISTRO
                    If lsTablas(IregulaPmc).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IregulaPmc).Tabla_Parseada & " (Referencia, " &
                                                                                                                "Fecha," &
                                                                                                                 "Tipo," &
                                                                                                                 "Almacen," &
                                                                                                                 "Unidades," &
                                                                                                                 "Precio)" &
                                                                                                         " Values('" & vRefe & "'," &
                                                                                                                 "'" & vFecha & "'," &
                                                                                                                 "'" & vTipo & "'," &
                                                                                                                 "'" & vAlmacen & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vSumaCanti, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vCto, vDecimales.Costo), ",", ".") & "')") = False Then
                        sbGrabarSQLlog(lsTablas(IregulaPmc), "modSicoGest", "Error al insertar registro." & vbCrLf & lsTablas(IregulaPmc).ErrorDesc)
                        MsgBox("Error al Insertar Archivo Intermedio." & vbCrLf & lsTablas(IregulaPmc).ErrorDesc, MsgBoxStyle.Critical)
                    End If
                Else 'ACTUALIZAR REGISTRO
                    If lsTablas(IregulaPmc).Ejecuta_SQL_Conexion("Update  " & lsTablas(IregulaPmc).Tabla_Parseada &
                                                                                                             "Set Unidades = " & Replace(fnCalculoDecimales(vSumaCanti, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Precio= " & Replace(fnCalculoDecimales(vCto, vDecimales.Costo), ",", ".") &
                                                                                                                  " Where Referencia='" & vRefe & "' and fecha='" & vFecha & "' and Tipo='" & vTipo & "' and Almacen='" & vAlmacen & "'") = False Then
                        sbGrabarSQLlog(lsTablas(IregulaPmc), "modSicoGest", "Error al actualizar registro." & vbCrLf & lsTablas(IregulaPmc).ErrorDesc)
                        MsgBox("Error al actualizar Archivo Intermedio." & vbCrLf & lsTablas(IregulaPmc).ErrorDesc, MsgBoxStyle.Critical)
                    End If
                End If
            End If
            '===================================================================================================================

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub


    Sub sbRegulariza_PMC(ByRef Vprogreso As System.Windows.Forms.ProgressBar, ByRef vPanelMensaje As SicontrolesWindowsNET.Panel.SicoPanel, ByRef vRegistrosTotal As SicontrolesWindowsNET.Texto.SicoNum, ByRef vRegistrosActual As SicontrolesWindowsNET.Texto.SicoNum)

        Try
            vPanelMensaje.Texto = "Regularizando Precio Medio de Costo.."

            Application.DoEvents()

            ' Igualo el precio Medio de Costo Actual al Inicial
            sbIguala_Precio_Medio_Costo_Actual_Inicial()

            '============================================================
            'LECTURA FICHERO INTERMEDIO PMC
            '============================================================
            fnAbreTablaAux(iAux1, IregulaPmc, "sbRegulariza_PMC")

            vSQL = "SELECT (select count(id) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE tipo='1') as TotalRegistros, * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE tipo='1' ORDER BY referencia, Fecha, almacen, tipo"

            Application.DoEvents()

            vRegistrosTotal.Value = 0
            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try

                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        If vRegistrosTotal.Value = 0 Then vRegistrosTotal.Value = vSQLLectura("TotalRegistros")
                        vContador = vContador + 1
                        Vprogreso.Value = Int(vContador * 100 / vRegistrosTotal.Value)
                        Application.DoEvents()
                        vRegistrosActual.Value = vContador
                        Application.DoEvents()

                        ' Actualizo el Precio Medio de Costo                        
                        sbActualiza_Precio_Medio_Costo(vSQLLectura("referencia"), vSQLLectura("unidades"), vSQLLectura("Precio"), 0, 0, 0, 0, 0, False)
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR("modSicoGest", ex.ToString)
            End Try

            If IsNothing(vSQLLectura) = False Then
                If vSQLLectura.IsClosed = False Then vSQLLectura.Close()
                vSQLLectura = Nothing
            End If
            '================================================================

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub


    Public Sub sbLeerUltimosPreciosOferta(pReferencia As String, pCliente As String, GridUP As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, vOferta As Integer, vCFecUP As Integer, vCDtoUP As Integer, vCPreUP As Integer)
        Dim vLineaGrid As Integer = 0
        Dim vAñoBusca As Short = vAnoCurso
        Dim vSQL As String = ""
        Dim vLin As Integer = 0

        GridUP.ScrollBars = ScrollBars.None
        GridUP.EndUpdate()
        GridUP.Rows = 100000
        GridUP.BeginUpdate()

        Try

            vLin = 1425
            fnAbreTablaAux(iAux1, iDOfe, "modSicoGest", vAñoBusca)
            vSQL = "SELECT TOP " & vConfig.UltimosPrecios & " d.serie,d.numero,d.sufijo,d.Dto,d.Precio,d.c_V,c.cliente,c.fecha FROM " & lsTablas(iDOfe).Tabla_Parseada & " d, " & lsTablas(iCOfe).Tabla_Parseada & " c where c.serie=d.serie and c.numero=d.numero and c.sufijo=d.sufijo and d.referencia='" & pReferencia & "' and c.cliente='" & pCliente & "' order by c.Fecha DESC"

            lsTablas(iAux1).Lector_Cargar(vSQL)
            vLin = 1429
            If lsTablas(iAux1).Status <> 0 Then
                sbERRORES(lsTablas(iAux1), "modSicoGest", "[pReferencia=" & pReferencia & "][Cliente=" & pCliente & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If

            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False Or vLineaGrid = vConfig.UltimosPrecios
                    vLineaGrid = vLineaGrid + 1
                    GridUP(vLineaGrid, vOferta) = lsTablas(iAux1).Lector("Serie") & "/" & lsTablas(iAux1).Lector("Numero") & "-" & lsTablas(iAux1).Lector("sufijo")
                    GridUP(vLineaGrid, vCFecUP) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha"), SentidoFecha.F_Leer)
                    'GridUP(vLineaGrid, vVtaCto) = lsTablas(iAux1).Lector("c_v")
                    GridUP(vLineaGrid, vCDtoUP) = IIf(lsTablas(iAux1).Lector("dto") = 0, "", lsTablas(iAux1).Lector("dto"))
                    GridUP(vLineaGrid, vCPreUP) = IIf(lsTablas(iAux1).Lector("precio") = 0, "", lsTablas(iAux1).Lector("precio"))
                Loop

                lsTablas(iAux1).Lector_Cerrar()
            End If

            vLin = 1447
            fnCierraTablaAux(lsTablas(iAux1))

            vLin = 1479
            GridUP.EndUpdate()

            GridUP.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString, "[pReferencia=" & pReferencia & "][pCliente=" & pCliente & "][vAñoBusca=" & vAñoBusca & "][vLin=" & vLin & "][vSQL=" & vSQL & "]")
        End Try

        If IsNothing(lsTablas(iAux1)) = False Then fnCierraTablaAux(lsTablas(iAux1))
        If IsNothing(lsTablas(iAux2)) = False Then fnCierraTablaAux(lsTablas(iAux2))

    End Sub


    Public Sub sbLeerUltimosPreciosVenta(pReferencia As String, pCliente As String, GridUP As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, vCNDocV As Integer, vCFecUPV As Integer, vCDtoUPV As Integer, vCPreUPV As Integer)
        Dim vLineaGrid As Integer = 0
        Dim vAñoBusca As Short = vAnoCurso
        Dim vSQL As String = ""


        GridUP.ScrollBars = ScrollBars.None
        GridUP.EndUpdate()
        GridUP.Rows = 100000
        GridUP.BeginUpdate()

        Try
LeeVentas:
            fnAbreTablaAux(iAuxUltp, Idet, "modSicoGest", vAñoBusca)

            'vSQL = "SELECT TOP " & vConfig.UltimosPrecios & " TipoDoc,Serie,Numero,Fecha,Dto,Precio FROM " & lsTablas(iAuxUltp).Tabla_Parseada & " where referencia='" & pReferencia & "' and cliente='" & pCliente & "' order by Fecha DESC"

            vSQL = ""
            For I = 0 To 4
                vSQL = vSQL & "SELECT TipoDoc,Serie,Numero,Fecha,Dto,Precio FROM  [" & vCodEmpre & vAnoCurso - I & fnQuitarEmpresaAñoTabla(lsTablas(iAuxUltp).Tabla) & "] where referencia='" & pReferencia & "' and cliente='" & pCliente & "'"
                If I < 4 Then vSQL = vSQL & " UNION ALL "
            Next

            vSQL = "SELECT TOP " & vConfig.UltimosPrecios & " k.tipodoc,k.serie,k.numero,k.fecha,k.precio,k.dto FROM (" & vSQL & ") as K order by k.fecha desc"

            lsTablas(iAuxUltp).Lector_Cargar(vSQL)

            If lsTablas(iAuxUltp).Status <> 0 Then
                sbERRORES(lsTablas(iAuxUltp), "modSicoGest", "[pReferencia=" & pReferencia & "][Cliente=" & pCliente & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If

            Do Until lsTablas(iAuxUltp).Lector.Read = False Or vLineaGrid = vConfig.UltimosPrecios
                If IsNumeric(lsTablas(iAuxUltp).Lector("numero")) = True Then
                    vLineaGrid = vLineaGrid + 1
                    GridUP(vLineaGrid, vCNDocV) = lsTablas(iAuxUltp).Lector("TipoDoc") & "-" & lsTablas(iAuxUltp).Lector("serie") & "/" & lsTablas(iAuxUltp).Lector("numero")
                    GridUP(vLineaGrid, vCFecUPV) = fnValidaFecha(lsTablas(iAuxUltp).Lector("Fecha"), SentidoFecha.F_Leer)
                    GridUP(vLineaGrid, vCDtoUPV) = IIf(lsTablas(iAuxUltp).Lector("dto") = 0, "", lsTablas(iAuxUltp).Lector("dto"))
                    GridUP(vLineaGrid, vCPreUPV) = IIf(lsTablas(iAuxUltp).Lector("precio") = 0, "", lsTablas(iAuxUltp).Lector("precio"))
                End If
            Loop

            ''=====================================================================================
            ''BUSCAR ULTIMAS VENTAS EN AÑOS ANTERIORES
            ''(Si no hay ventas suficientes en el año en curso para mostrar, buscar en años anteriores hasta llegar al nº de ultimas ventas configurado
            ''=====================================================================================
            'Do Until vLineaGrid >= vConfig.UltimosPrecios
            '    vAñoBusca = vAñoBusca - 1
            '    fnAbreTablaAux(iAux2, Idet, "modSicoGest") 'para comprobar si existe la tabla de años anteriores
            '    If fnExisteTabla(vCodEmpre & vAñoBusca & lsTablas(iAux2).Tabla.Substring(8)) = False Then Exit Do 'comprobar si existe la tabla
            '    GoTo LeeVentas
            'Loop
            ''=====================================================================================

            GridUP.EndUpdate()
            GridUP.Rows = vLineaGrid + 1

            'ESTA LINEA DESPUES DE LA LLAMADA AL SUB
            'If GridUP.Rows > CGridUPV.NumLineas Then GridUPV.ScrollBars = ScrollBars.Vertical

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

        lsTablas(iAuxUltp).Lector_Cerrar()

        'If IsNothing(lsTablas(iAuxUltp)) = False Then fnCierraTablaAux(lsTablas(iAuxUltp))
        'If IsNothing(lsTablas(iAux2)) = False Then fnCierraTablaAux(lsTablas(iAux2))
        fnCierraTablaAux(lsTablas(iAuxUltp))

    End Sub

    Sub sbActualiza_Precio_Medio_Costo(ByVal vReferencia As String, ByVal vUniaddes As Double, ByVal vPrecio As Double, vImporteDto As Double, vImporteCargos As Double, vTotalDocu As Double, Optional vPorAplicado As Double = 0, Optional vPVP As Double = 0, Optional vActPVP As Boolean = True)
        '**********************************************************************
        ' ESTA FUNCION TAMBIEN SE UTILIZA EN "ServicioFabricacionAluminio.exe"
        '**********************************************************************

        Dim vCto As Double = 0 : Dim vX1 As Double = 0 : Dim vX2 As Double = 0 : Dim vY1 As Double = 0 : Dim vY2 As Double = 0 : Dim vPM As Double = 0 : Dim vPMC As Double = 0
        Dim vCantiMedCto As Double = 0
        Dim vActualizarPVP As String = ""
        Dim VregArt As DataRow
        Dim vFiltro As String = ""

        Dim dTotalRecepcion As Double = vTotalDocu - vImporteCargos + vImporteDto
        Dim dCargosLin As Double = 0
        Dim dDtosLin As Double = 0

        Try

            VregArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla_Parseada, "Referencia='" & vReferencia & "'")

            If IsNothing(VregArt) = False Then
                If vActPVP = True And VregArt("ModPVPCompras") = "S" Then
                    vActualizarPVP = ",PrecioVenta=" & Replace(fnCalculoDecimales(vPVP, vDecimales.Venta), ",", ".")
                Else
                    vActualizarPVP = ""
                End If

                If dTotalRecepcion > 0 Then
                    dCargosLin = fnCalculoDecimales(vImporteCargos * vPrecio / dTotalRecepcion, 2)
                    dDtosLin = fnCalculoDecimales(vImporteDto * vPrecio / dTotalRecepcion, 2)
                End If

                'vPrecio = vPrecio + vImporteDto
                vPrecio = vPrecio + dCargosLin - dDtosLin

                ' Sumo las Cantidades del almacén                
                vCantiMedCto = fnDameStock(vReferencia)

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


                'sbGrabarSicoLog("modSicoGest", "Linea.: 1439")

                vSQL = "Update " & lsTablas(iArt).Tabla_Parseada & " Set PMCosto=" & Replace(fnCalculoDecimales(vPMC, vDecimales.Costo), ",", ".") & ",PorcenAplicado=" & Replace(fnCalculoDecimales(vPorAplicado, 2), ",", ".") & vActualizarPVP & " Where Referencia='" & vReferencia & "'"

                If lsTablas(iArt).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbGrabarSQLlog(lsTablas(iArt), "modSicoGest", "[vSQL=" & vSQL & "]")
                    MsgBox("Error al actualizar Archivo Articulos (PMC)." & vbCrLf & vbCrLf & lsTablas(iArt).ErrorDesc, MsgBoxStyle.Critical)
                End If
            End If

        Catch ex As Exception
            sbGrabarSicoLog("modSicoGest", "[vReferencia=" & vReferencia & "][vUnidades=" & vUniaddes & "][vPrecio=" & vPrecio & "][vImporteDto=" & vImporteDto & "][vPorAplicado=" & vPorAplicado & "][vPVP=" & vPVP & "]")
            sbOnERROR("sbActualiza_Precio_Medio_Costo", ex.ToString)
        End Try

    End Sub


    Sub sbPasaAlbaranes(ByRef Vprogreso As System.Windows.Forms.ProgressBar, ByRef vPanelMensaje As SicontrolesWindowsNET.Panel.SicoPanel, ByRef vRegistrosTotal As SicontrolesWindowsNET.Texto.SicoNum, ByRef vRegistrosActual As SicontrolesWindowsNET.Texto.SicoNum, ByRef Lista As System.Windows.Forms.ListBox, ByVal vAñodestino As String)
        Dim vNombreTablaDestino As String = ""
        'Ignorar las series de albaranes que no se facturan (no se pasan)
        Dim vSQL_SeriesPasar As String = "(select serie from " & lsTablas(iNDocE).Tabla_Parseada & " where NoFacturarAlbaranes='False')"
        Dim vFiltroPASE As String = "Facturado<>'S' AND Serie IN " & vSQL_SeriesPasar

        Try
            vPanelMensaje.Texto = "Pasando Cabecera Albaranes..."


            '==============================================================================================
            'CREAR TABLA [CABECERA]
            '==============================================================================================
            vNombreTablaDestino = Replace(lsTablas(Icab).Tabla, vAnoCurso, vAñodestino)

            Dim vSql As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql.ExisteTabla(vNombreTablaDestino) = False Then
                If lsTablas(Icab).Ejecuta_SQL_Conexion(fnCrearTabla("CABECERA_ALBARANES", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If
            '==============================================================================================



            '==============================================================================================
            'CREAR TABLA [DETALLE]
            '==============================================================================================
            vNombreTablaDestino = Replace(lsTablas(Idet).Tabla, vAnoCurso, vAñodestino)

            If vSql.ExisteTabla(vNombreTablaDestino) = False Then
                If lsTablas(Idet).Ejecuta_SQL_Conexion(fnCrearTabla("DETALLE_ALBARANES", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If

            vNombreTablaDestino = Replace(lsTablas(iEVta).Tabla, vAnoCurso, vAñodestino)

            If vSql.ExisteTabla(vNombreTablaDestino) = False Then
                If lsTablas(iEVta).Ejecuta_SQL_Conexion(fnCrearTabla("ESCANDALLO_VENTA", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If
            '==============================================================================================




            Application.DoEvents()

#Region "Pasa Albaranes"
            Lista.Items.Clear()

            Application.DoEvents()

            Dim vSqlDet As String = ""
            Dim vSQLEsc As String = ""
            Dim vCabeceraGrabada As Boolean = False

            fnAbreTablaAux(iAux1, Icab, "Pasa Cabecera", vAñodestino)
            fnAbreTablaAux(iAux2, Idet, "Pasa Detalle", vAñodestino)
            fnAbreTablaAux(iAux3, iEVta, "Pasa Escandallo", vAñodestino)
            fnAbreTablaAux(iAuxDet, Idet, "Pasa Detalle", vAnoCurso)
            fnAbreTablaAux(iAuxEsc, iEVta, "Pasa Escandallo", vAnoCurso)



            vSQL1 = "SELECT * FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE " & vFiltroPASE

            Application.DoEvents()

            vRegistrosTotal.Value = lsTablas(Icab).SeleccionarSQLaDataSet(vSQL1).Tables(0).Rows.Count

            Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0
            vNumeroRegistros = vRegistrosTotal.Value

            If vNumeroRegistros > 0 Then

                vSQLLectura = lsTablas(Icab).SeleccionarSQLaDataReader(vSQL1)

                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False

                            vContador = vContador + 1
                            If vContador <= vNumeroRegistros Then Vprogreso.Value = Int(vContador * 100 / vNumeroRegistros)
                            vRegistrosActual.Value = vContador
                            Application.DoEvents()

                            Lista.Items.Add(vSQLLectura("TipoDoc") & vSQLLectura("Serie") & vSQLLectura("Numero"))

                            '==========================================================================================================================
                            'GRABAR [CABECERA]
                            '==========================================================================================================================
                            vCabeceraGrabada = False
                            If lsTablas(iAux1).Ejecuta_SQL_Conexion("Insert into " & lsTablas(iAux1).Tabla_Parseada & " (Facturado, " &
                                                                                                                    "TipoDoc," &
                                                                                                                    "Serie," &
                                                                                                                    "LetraSerie," &
                                                                                                                    "Numero," &
                                                                                                                    "Fecha," &
                                                                                                                    "Cliente," &
                                                                                                                    "Vendedor," &
                                                                                                                    "TotalNeto," &
                                                                                                                    "Dto," &
                                                                                                                    "ImporteDto," &
                                                                                                                    "Portes," &
                                                                                                                    "Ret," &
                                                                                                                    "ImporteRet," &
                                                                                                                    "Base1," &
                                                                                                                    "IVA1," &
                                                                                                                    "ImporteIVA1," &
                                                                                                                    "Rec1," &
                                                                                                                    "ImporteRec1," &
                                                                                                                    "Base2," &
                                                                                                                    "IVA2," &
                                                                                                                    "ImporteIVA2," &
                                                                                                                    "Rec2," &
                                                                                                                    "ImporteRec2," &
                                                                                                                    "Base3," &
                                                                                                                    "IVA3," &
                                                                                                                    "ImporteIVA3," &
                                                                                                                    "Rec3," &
                                                                                                                    "ImporteRec3," &
                                                                                                                    "Liquido," &
                                                                                                                    "Factura," &
                                                                                                                    "SerieFac," &
                                                                                                                    "Letra_SerieFac," &
                                                                                                                    "NFactura," &
                                                                                                                    "FechaFactura," &
                                                                                                                    "Nombre," &
                                                                                                                    "RazonSocial," &
                                                                                                                    "Direccion," &
                                                                                                                    "CP," &
                                                                                                                    "Poblacion," &
                                                                                                                    "Provincia," &
                                                                                                                    "NIF," &
                                                                                                                    "Telefono," &
                                                                                                                    "Pais," &
                                                                                                                    "UsarIvaPais," &
                                                                                                                    "FPago," &
                                                                                                                    "Dia1," &
                                                                                                                    "Dia2," &
                                                                                                                    "Dia3," &
                                                                                                                    "EnviadoPor," &
                                                                                                                    "LugarEntrega," &
                                                                                                                    "DirEntrega," &
                                                                                                                    "PobEntrega," &
                                                                                                                    "CPEntrega," &
                                                                                                                    "ProvEntrega," &
                                                                                                                    "Pedido," &
                                                                                                                    "Rec," &
                                                                                                                    "Impo_Reclica," &
                                                                                                                    "Impo_Acumula," &
                                                                                                                    "FechaMod," &
                                                                                                                    "HoraMod," &
                                                                                                                    "Numero_Interno," &
                                                                                                                    "PreFacturado," &
                                                                                                                    "VendedorCli)" &
                                                                                                             " Values('" & vSQLLectura("Facturado") & "'," &
                                                                                                                        "'" & vSQLLectura("TipoDoc") & "'," &
                                                                                                                        "'" & vSQLLectura("Serie") & "'," &
                                                                                                                        "'" & vSQLLectura("LetraSerie") & "'," &
                                                                                                                        "'" & vSQLLectura("Numero") & "'," &
                                                                                                                        "'" & vSQLLectura("Fecha") & "'," &
                                                                                                                        "'" & vSQLLectura("Cliente") & "'," &
                                                                                                                        "'" & vSQLLectura("Vendedor") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("TotalNeto"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Dto"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteDto"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Portes"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Ret"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteRet"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Base1"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("IVA1"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteIVA1"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Rec1"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteRec1"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Base2"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("IVA2"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteIVA2"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Rec2"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteRec2"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Base3"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("IVA3"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteIVA3"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Rec3"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ImporteRec3"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Liquido"), ",", ".") & "'," &
                                                                                                                        "'" & vSQLLectura("Factura") & "'," &
                                                                                                                        "'" & vSQLLectura("SerieFac") & "'," &
                                                                                                                        "'" & vSQLLectura("Letra_SerieFac") & "'," &
                                                                                                                        "'" & vSQLLectura("NFactura") & "'," &
                                                                                                                        "'" & vSQLLectura("FechaFactura") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Nombre"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("RazonSocial"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Direccion"), "'", "''") & "'," &
                                                                                                                        "'" & vSQLLectura("CP") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Poblacion"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Provincia"), "'", "''") & "'," &
                                                                                                                        "'" & vSQLLectura("NIF") & "'," &
                                                                                                                        "'" & vSQLLectura("Telefono") & "'," &
                                                                                                                        "'" & vSQLLectura("Pais") & "'," &
                                                                                                                        "'" & vSQLLectura("UsarIvaPais") & "'," &
                                                                                                                        "'" & vSQLLectura("FPago") & "'," &
                                                                                                                        "'" & vSQLLectura("Dia1") & "'," &
                                                                                                                        "'" & vSQLLectura("Dia2") & "'," &
                                                                                                                        "'" & vSQLLectura("Dia3") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("EnviadoPor"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("LugarEntrega"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("DirEntrega"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("PobEntrega"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("CPEntrega"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("ProvEntrega"), "'", "''") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Pedido"), "'", "''") & "'," &
                                                                                                                        "'" & vSQLLectura("Rec") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Impo_Reclica"), ",", ".") & "'," &
                                                                                                                        "'" & Replace(vSQLLectura("Impo_Acumula"), ",", ".") & "'," &
                                                                                                                        "'" & vSQLLectura("FechaMod") & "'," &
                                                                                                                        "'" & vSQLLectura("HoraMod") & "'," &
                                                                                                                        "'" & vSQLLectura("Numero_Interno") & "'," &
                                                                                                                        "'" & vSQLLectura("PreFacturado") & "'," &
                                                                                                                        "'" & vSQLLectura("VendedorCli") & "')") = False Then
                                sbERRORES(lsTablas(iAux1), "modSicoGest", "[ID=" & vSQLLectura("id") & "]", False)
                                MsgBox("Error al Insertar Cabecera Albaranes." & vbCrLf & lsTablas(iAux1).ErrorDesc, MsgBoxStyle.Critical)
                            Else
                                vCabeceraGrabada = True
                            End If
                            '==========================================================================================================================



                            '==========================================================================================================================
                            ' Paso el Detalle
                            '==========================================================================================================================
                            If vCabeceraGrabada = True Then
                                vSqlDet = "SELECT * FROM " & lsTablas(iAuxDet).Tabla_Parseada & " where TipoDoc='" & vSQLLectura("TipoDoc") & "' and Serie='" & vSQLLectura("Serie") & "' and numero='" & vSQLLectura("Numero") & "' order by Linea"

                                Application.DoEvents()

                                vSQLLecturaDeta = lsTablas(iAuxDet).SeleccionarSQLaDataReader(vSqlDet)

                                Try
                                    If IsNothing(vSQLLecturaDeta) = False Then
                                        Do Until vSQLLecturaDeta.Read = False

                                            If lsTablas(iAux2).Ejecuta_SQL_Conexion("Insert into " & lsTablas(iAux2).Tabla_Parseada & " (TipoDoc, " &
                                                                                                                                        "Serie, " &
                                                                                                                                        "LetraSerie, " &
                                                                                                                                        "Numero, " &
                                                                                                                                        "Linea, " &
                                                                                                                                        "Fecha, " &
                                                                                                                                        "Cliente, " &
                                                                                                                                        "Referencia, " &
                                                                                                                                        "Descripcion, " &
                                                                                                                                        "Unidades, " &
                                                                                                                                        "Precio, " &
                                                                                                                                        "Dto, " &
                                                                                                                                        "Dto2, " &
                                                                                                                                        "Dto3, " &
                                                                                                                                        "NetoUnitario, " &
                                                                                                                                        "TotalLinea, " &
                                                                                                                                        "IVA, " &
                                                                                                                                        "Almacen, " &
                                                                                                                                        "AlmacenDeposito, " &
                                                                                                                                        "Etiqueta, " &
                                                                                                                                        "Impo_Recicla, " &
                                                                                                                                        "Impo_Acumula, " &
                                                                                                                                        "Escandallo, " &
                                                                                                                                        "Trazabilidad, " &
                                                                                                                                        "Lote, " &
                                                                                                                                        "FechaCaducidad, " &
                                                                                                                                        "AnoPedido, " &
                                                                                                                                        "NumPedido, " &
                                                                                                                                        "LineaPedido, " &
                                                                                                                                        "NReparacion, " &
                                                                                                                                        "Numero_Interno)" &
                                                                                                                         " Values('" & vSQLLecturaDeta("TipoDoc") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Serie") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("LetraSerie") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Numero") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Linea") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Fecha") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Cliente") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Referencia") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Descripcion"), "'", "''") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Unidades"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Precio"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Dto"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Dto2"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Dto3"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("NetoUnitario"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("TotalLinea"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("IVA"), ",", ".") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Almacen") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("AlmacenDeposito") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Etiqueta") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Impo_Recicla"), ",", ".") & "'," &
                                                                                                                                         "'" & Replace(vSQLLecturaDeta("Impo_Acumula"), ",", ".") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Escandallo") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Trazabilidad") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Lote") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("FechaCaducidad") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("AnoPedido") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("NumPedido") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("LineaPedido") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("NReparacion") & "'," &
                                                                                                                                         "'" & vSQLLecturaDeta("Numero_Interno") & "')") = False Then
                                                sbERRORES(lsTablas(iAux2), "modSicoGest", "[ID=" & vSQLLecturaDeta("id") & "]", False)
                                                MsgBox("Error al Insertar Detalle Albaranes." & vbCrLf & lsTablas(iAux2).ErrorDesc, MsgBoxStyle.Critical)
                                            End If
                                        Loop
                                    End If

                                Catch ex As Exception
                                    sbOnERROR("modSicoGest", "Pasando Detalle Albaranes", ex.ToString)
                                End Try

                                vSQLLecturaDeta.Close()
                                vSQLLecturaDeta = Nothing
                            End If
                            '==========================================================================================================================



                            '==========================================================================================================================
                            ' Paso el Escandallo
                            '==========================================================================================================================
                            vSQLEsc = "Select * FROM " & lsTablas(iAuxEsc).Tabla_Parseada & " where TipoDoc='" & vSQLLectura("TipoDoc") & "' and Serie='" & vSQLLectura("Serie") & "' and numero='" & vSQLLectura("Numero") & "'"

                            Application.DoEvents()

                            vSQLLecturaEsca = lsTablas(iAuxEsc).SeleccionarSQLaDataReader(vSQLEsc)

                            Try
                                If IsNothing(vSQLLecturaEsca) = False Then
                                    Do Until vSQLLecturaEsca.Read = False

                                        If lsTablas(iAux3).Ejecuta_SQL_Conexion("Insert into " & lsTablas(iAux3).Tabla_Parseada & " (TipoDoc, " &
                                                                                                                            "Serie, " &
                                                                                                                            "Numero, " &
                                                                                                                            "LineaDoc, " &
                                                                                                                            "Fecha, " &
                                                                                                                            "Cliente, " &
                                                                                                                            "Referencia, " &
                                                                                                                            "RefEscandallo, " &
                                                                                                                            "Almacen, " &
                                                                                                                            "Unidades, " &
                                                                                                                            "UnidadesDesc)" &
                                                                                                             " Values('" & vSQLLecturaEsca("TipoDoc") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("Serie") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("Numero") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("LineaDoc") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("Fecha") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("Cliente") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("Referencia") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("RefEscandallo") & "'," &
                                                                                                                             "'" & vSQLLecturaEsca("Almacen") & "'," &
                                                                                                                             "'" & Replace(vSQLLecturaEsca("Unidades"), ",", ".") & "'," &
                                                                                                                             "'" & Replace(vSQLLecturaEsca("UnidadesDesc"), ",", ".") & "')") = False Then
                                            sbERRORES(lsTablas(iAux3), "modSicoGest", "[ID=" & vSQLLecturaEsca("id") & "]", False)
                                            MsgBox("Error al Insertar Escandallo Ventas." & vbCrLf & lsTablas(iAux3).ErrorDesc, MsgBoxStyle.Critical)
                                        End If
                                    Loop
                                End If

                            Catch ex As Exception
                                sbOnERROR("Pasando Escandallo Venta", ex.ToString)
                            End Try

                            vSQLLecturaEsca.Close()
                            vSQLLecturaEsca = Nothing
                            '==========================================================================================================================
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR("modSicoGest", "Pasa Cabecera", ex.ToString)
                End Try

                vSQLLectura.Close()
                vSQLLectura = Nothing

                fnCierraTablaAux(lsTablas(iAux1))
                fnCierraTablaAux(lsTablas(iAux2))
                fnCierraTablaAux(lsTablas(iAux3))
                '====================================================================================================
#End Region


#Region "Borra Datos"

                Vprogreso.Minimum = 0 : Vprogreso.Maximum = 100 : vContador = 0

                vPanelMensaje.Texto = "Borrando Albaranes Pasados..."

                Application.DoEvents()

                Dim vSQL_Delete As String = ""

                '===================================================================================================================================
                ' Borrro el Detalle
                '===================================================================================================================================
                vSQL_Delete = "DELETE FROM " & lsTablas(iAuxDet).Tabla_Parseada & " where TipoDoc+serie+numero IN (select TipoDoc+serie+numero from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroPASE & ")"
                If lsTablas(iAuxDet).Ejecuta_SQL_Conexion(vSQL_Delete) = True Then
                    sbGrabarAccionUsuario("Detalle Venta", "Eliminando Detalle Albaranes ( CIERRE )", vCodOper, "[vSQL_Delete=" & vSQL_Delete & "]")
                Else
                    sbERRORES(lsTablas(iAuxDet), "modSicoGest", "[Detalle Venta] - [vSQL_Delete=" & vSQL_Delete & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al eliminar las líneas del Detalle." & vbCrLf & vbCrLf & lsTablas(iAuxDet).ErrorDesc, MsgBoxStyle.Critical)
                End If

                vSQL_Delete = "DELETE FROM " & lsTablas(iAuxEsc).Tabla_Parseada & " where TipoDoc+serie+numero IN (select TipoDoc+serie+numero from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroPASE & ")"
                If lsTablas(iAuxEsc).Ejecuta_SQL_Conexion(vSQL_Delete) = True Then
                    sbGrabarAccionUsuario("modSicoGest", "Eliminando Escandallo Ventas (CIERRE)", vCodOper, "[vSQL_Delete=" & vSQL_Delete & "]")
                Else
                    sbERRORES(lsTablas(iAuxEsc), "modSicoGest", "[Escandallo Venta] - [vSQL_Delete=" & vSQL_Delete & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al eliminar las líneas del Escandallo Ventas." & vbCrLf & vbCrLf & lsTablas(iAuxEsc).ErrorDesc, MsgBoxStyle.Critical)
                End If
                '===================================================================================================================================



                '=====================================================================================================================================
                'Borro la Cabecera
                '=====================================================================================================================================
                vSQL_Delete = "DELETE FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE " & vFiltroPASE
                If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQL_Delete) = True Then
                    sbGrabarAccionUsuario("modSicoGest", "Eliminando Cabecera Albaranes (CIERRE)", vCodOper, "[vSQL_Delete=" & vSQL_Delete & "]")
                Else
                    sbERRORES(lsTablas(Icab), "modSicoGest", "[Cabecera Albaranes] - [vSQL_Delete=" & vSQL_Delete & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al eliminar la Cabeceras del Albaran." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorDesc, MsgBoxStyle.Critical)
                End If
                '=====================================================================================================================================

                fnCierraTablaAux(lsTablas(Icab))
                fnCierraTablaAux(lsTablas(iAuxDet))
                fnCierraTablaAux(lsTablas(iAuxEsc))
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", "sbPasa_Albaranes", ex.ToString)
        End Try

#End Region

    End Sub
    Sub sbIguala_Stock_Inicial_Cero(ByVal vFiltroAlmacen As String)
        Try
            If lsTablas(IArAl).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(IArAl).Tabla_Parseada & " SET StockInicial='0' WHERE " & vFiltroAlmacen) = False Then
                MsgBox("Error al actualizar El Almacén Inicial=0." & vbCrLf & lsTablas(IArAl).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR("sbIguala_Stock_Inicial_Cero", ex.ToString)
        End Try
    End Sub

    Sub sbIguala_Stock_Actual_Cero(ByVal vFiltroAlmacen As String)
        Try

            If lsTablas(IArAl).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(IArAl).Tabla_Parseada & " SET StockActual='0' WHERE  " & vFiltroAlmacen) = False Then
                MsgBox("Error al actualizar El Almacén Actual=0." & vbCrLf & lsTablas(IArAl).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR("sbIguala_Stock_Actual_Cero", ex.ToString)
        End Try
    End Sub

    Sub sbIguala_Precio_Medio_Costo_Inicial_Cero()
        Try

            If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET PMCostoIni='0' WHERE PMCostoIni <> '0'") = False Then
                MsgBox("Error al actualizar El Articulo PMCIncial=0." & vbCrLf & lsTablas(iArt).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR(" sbIguala_Precio_Medio_Costo_Inicial_Cero", ex.ToString)
        End Try
    End Sub

    Sub sbIguala_Stock_Inicial_Actual(ByVal vFiltroAlmacen As String)
        Try
            If lsTablas(IArAl).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(IArAl).Tabla_Parseada & " SET StockInicial=StockActual WHERE " & vFiltroAlmacen) = False Then
                MsgBox("Error al actualizar El Almacén Inicial=Actual. " & vbCrLf & lsTablas(IArAl).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR("sbIguala_Stock_Inicial_Actual", ex.ToString)
        End Try
    End Sub

    Sub sbIguala_Precio_Medio_Costo_Inicial_Actual()
        Try
            If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET PMCostoIni=PMCosto") = False Then
                MsgBox("Error al actualizar El Articulo PMCincial=PMCActual." & vbCrLf & lsTablas(iArt).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR("sbIguala_Precio_Medio_Costo_Inicial_Actual", ex.ToString)
        End Try
    End Sub

    Sub sbIguala_Precio_Medio_Costo_Actual_Inicial()
        Try
            If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET PMCosto=PMCostoIni") = False Then
                MsgBox("Error al actualizar El Articulo PMCActual=PMCincial." & vbCrLf & lsTablas(iArt).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR("sbIguala_Precio_Medio_Costo_Actual_Inicial", ex.ToString)
        End Try
    End Sub

    Public Sub sbActualizarCostosEscandallo(pRefEscandallo As String, pCosto As Double, pVenta As Double)
        'ACTUALIZA EL COSTO DE LOS COMPONENTES DEL ESCANDALLO
        Dim vFechaEscandallo As String = fnFechaActualEscandallo("e.modelo", "e.referencia")
        Dim vSQL_Registros_UPDATE As String = ""
        Dim vSQL As String = ""

        '================================================================================================
        'ACTUALIZAR LA REFERENCIA ACTUAL EN ESCANDALLO
        '================================================================================================
        vSQL_Registros_UPDATE = "(select id from " & lsTablas(iEArt).Tabla_Parseada & " e where refEscandallo='" & pRefEscandallo & "' and Fecha=" & vFechaEscandallo & ")"
        'vSQL = "UPDATE " & lsTablas(iEArt).Tabla_Parseada & " SET Costo=Cantidad*" & Replace(aNum(0).Value, ",", ".") & ",Venta='" & Replace(aNum(2).Value, ",", ".") & "'" & " WHERE id IN " & vSQL_Registros_UPDATE
        vSQL = "Costo=Cantidad*" & Replace(pCosto, ",", ".")

        If pVenta <> 0 Then
            vSQL = vSQL & ",Venta='" & Replace(pVenta, ",", ".") & "'"
        End If

        vSQL = vSQL & " WHERE id IN " & vSQL_Registros_UPDATE

        Try

            '---- #borrar# - 28/12/2020 (unificado en fnUpdate_Registro) ---------------
            'If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = False Then
            '    sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iEArt).ErrorDesc)
            'End If
            '---------------------------------------------------------------------------

            If fnUPDATE_Registro(iEArt, vSQL) = True Then
                sbGrabarAccionUsuario("modSicoGest", "Costo Escandallo actualizado.", vCodOper, "[vSQL=" & vSQL & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '================================================================================================



        '================================================================================================
        'ACTUALIZAR REFERENCIAS QUE TENGAN LA REFERENCIA ACTUAL COMO COMPONENTE DE ESCANDALLO (intermedios)
        '(Ejecutar dos veces, para actualizar intermedios que a su vez esten incluidos en escandallo de otros intermedios)
        '================================================================================================
        'Costo del ultimo escandallo (fecha más reciente) de productos intermedios 
        Dim vSQL_Costo_Intermedio As String = "(select isnull((select top 1 sum(costo) from " & lsTablas(iEArt).Tabla_Parseada & " group by Modelo,Fecha,Referencia having Referencia=a.Referencia order by Fecha desc),0) from " & lsTablas(iArt).Tabla_Parseada & " a where a.Referencia=" & lsTablas(iEArt).Tabla_Parseada & ".RefEscandallo)"
        'Dim vSQL_Intermedios_UPDATE As String = "UPDATE " & lsTablas(iEArt).Tabla_Parseada & " SET Costo=cantidad*" & vSQL_Costo_Intermedio & " where Refescandallo IN (select Referencia from " & lsTablas(iArt).Tabla_Parseada & " where Tipo ='IN')"
        Dim vSQL_Intermedios_UPDATE As String = "Costo=cantidad*" & vSQL_Costo_Intermedio & " where Refescandallo IN (select Referencia from " & lsTablas(iArt).Tabla_Parseada & " where Tipo ='IN')"

        Try

            '---- (Ejecutar dos veces, para actualizar intermedios que a su vez esten incluidos en escandallo de otros intermedios) -------
            '########borrar# - 28/12/2020  (Se unifica en fnUpdate_Registro) #############################
            'If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL_Intermedios_UPDATE) = False Then
            '    sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL_Intermedios_UPDATE & "] - " & lsTablas(iEArt).ErrorDesc)
            'End If

            'If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL_Intermedios_UPDATE) = False Then
            '    sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL_Intermedios_UPDATE & "] - " & lsTablas(iEArt).ErrorDesc)
            'End If
            '########borrar# - 28/12/2020  (Se unifica en fnUpdate_Registro) #############################

            '---- (Ejecutar dos veces, para actualizar intermedios que a su vez esten incluidos en escandallo de otros intermedios) -------
            fnUPDATE_Registro(iEArt, vSQL_Intermedios_UPDATE)

            fnUPDATE_Registro(iEArt, vSQL_Intermedios_UPDATE)
            '------------------------------------------------------------------------------------------------------------------------------

            sbGrabarAccionUsuario("modSicoGest", "Costo Escandallo intermedios actualizado.", vCodOper, "[vSQL=" & vSQL_Intermedios_UPDATE & "]")

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[vSQL=" & vSQL_Intermedios_UPDATE & "] - " & ex.ToString)
        End Try
        '================================================================================================

    End Sub

#End Region

#Region "Datos Empresa-Centros de Empresas"
    Sub sbLeer_Datos_Empresa()

        Try

            Dim tOrg As SicoBBDD.BBDD.SQLServerBloqueos
            tOrg = New SicoBBDD.BBDD.SQLServerBloqueos
            tOrg.Set_SQLConexion(sqlConexion)
            sbConfigurarTabla(tOrg, "EMPRESAS")

            tOrg.AbreTabla()

            If tOrg.Status <> 0 And tOrg.Status <> 9 Then
                MsgBox("Error al abrir la tabla '" & tOrg.Tabla & "'." & vbCrLf & vbCrLf & tOrg.Status & " - " & tOrg.ErrorMsg, MsgBoxStyle.Critical)
                Exit Sub
            End If

            tOrg.GetEqual("Codigo='" & vCodEmpre & "'")
            If tOrg.Status = 0 Then
                vNomEmpre = tOrg.Fila("NombreComercial").ToString
                vRazEmpre = tOrg.Fila("RazonSocial").ToString
                vDirEmpre = tOrg.Fila("Direccion").ToString
                vPobEmpre = tOrg.Fila("Poblacion").ToString
                vPostEmpre = tOrg.Fila("CP").ToString
                vProvEmpre = tOrg.Fila("Provincia").ToString
                vCIFEmpre = tOrg.Fila("NIF").ToString
                vClave = tOrg.Fila("ClaveAcceso").ToString

                If vAñoUsuario.Trim = "" Then
                    vAnoCurso = tOrg.Fila("EjercicioActual").ToString
                Else
                    vAnoCurso = vAñoUsuario.Trim
                End If

                vImprimirFtraEmail = tOrg.Fila("Impr_Ftra_Email")
                vCodEmpreSiconta = tOrg.Fila("Codigo_SiConta")

                With vDecimales
                    .Venta = tOrg.Fila("DecVenta")
                    .Costo = tOrg.Fila("DecCosto")
                    .TotLineaVenta = tOrg.Fila("DecTotLinVenta")
                    .Unidades = tOrg.Fila("DecUnidades")
                    .MascaraUnidades = IIf(.Unidades > 0, "#,##0." & StrDup(.Unidades, "0"), "#.##0")
                End With

                vCorreo.ServidorSMTP = tOrg.Fila("ServidorSMTP").ToString
                vCorreo.ConexionSSL = fnLeerCheck(tOrg.Fila("ConexionSSL").ToString)
                vCorreo.PuertoSMTP = tOrg.Fila("PuertoSMTP").ToString
                vCorreo.Acuserecibo = tOrg.Fila("Acuse_Recibo")
                vCorreo.EmailGeneral = tOrg.Fila("EmailGeneral")
                vCorreo.UsuarioGeneral = tOrg.Fila("UsuarioEmailgeneral")
                vCorreo.PassGeneral = fnDesEncriptar(tOrg.Fila("PassEmailGeneral"))

                With vCorreo.DatosEnvioOfertas
                    .NumeroEnAsunto = fnLeerCheck(tOrg.Fila("OferNAsunto").ToString)
                    .Asunto = tOrg.Fila("OferAsunto").ToString
                    .Mensaje = tOrg.Fila("OferMensaje").ToString
                End With

                With vCorreo.DatosEnvioPedProveedores
                    .NumeroEnAsunto = fnLeerCheck(tOrg.Fila("PProNAsunto").ToString)
                    .CC = ""
                    .CCO = ""
                    .Asunto = tOrg.Fila("PProAsunto").ToString
                    .Mensaje = tOrg.Fila("PProMensaje").ToString
                End With

                With vCorreo.DatosEnvioAlbaranes
                    .NumeroEnAsunto = fnLeerCheck(tOrg.Fila("AlbNAsunto").ToString)
                    .CC = ""
                    .CCO = ""
                    .Asunto = tOrg.Fila("AlbAsunto").ToString
                    .Mensaje = tOrg.Fila("AlbMensaje").ToString
                End With

                With vCorreo.DatosEnvioFacturas
                    .NumeroEnAsunto = fnLeerCheck(tOrg.Fila("FacNAsunto").ToString)
                    .CC = ""
                    .CCO = ""
                    .Asunto = tOrg.Fila("FacAsunto").ToString
                    .Mensaje = tOrg.Fila("FacMensaje").ToString
                End With

                vConfig.PlazoEntregaOfer = tOrg.Fila("PlazoEntrega").ToString
                vConfig.PlazoValidezOfer = tOrg.Fila("PlazoValidez").ToString
                vConfig.ImprimirTickets = fnLeerCheck(tOrg.Fila("Tickets").ToString)
                vConfig.ImprimirAlbaranA5 = fnLeerCheck(tOrg.Fila("AlbaranA5").ToString)
                vConfig.ImprimirFacturaContadoA5 = fnLeerCheck(tOrg.Fila("FacturaA5").ToString)
                vConfig.CargosLineasCompras = fnLeerCheck(tOrg.Fila("CargosLineasCompra").ToString)
                vConfig.UltimosPrecios = SDbl(tOrg.Fila("UltimosPrecios"))
                vConfig.vDisgitosReferencia = tOrg.Fila("Digitos_Referencia").ToString
                vConfig.vImpominimoFacturar = tOrg.Fila("Minimo_Facturar")
                vConfig.vTipoVencimientos = tOrg.Fila("vencimientos").ToString
                vConfig.LogoMenu = tOrg.Fila("LogoMenu").ToString
                vConfig.LogoInformes = tOrg.Fila("LogoInformes").ToString
                vConfig.ClaveConfig = tOrg.Fila("ClaveConfig").ToString
                vConfig.ClaveApagado = tOrg.Fila("ClaveApagado").ToString
                vConfig.SerieReparaciones = tOrg.Fila("SerieReparaciones").ToString
                vConfig.GrabarCobros_Remesas = tOrg.Fila("Cobrar_Remesas").ToString
                vConfig.SistemaFiscalInternacional = tOrg.Fila("SistemaFiscalInternacional")

                If vConfig.SistemaFiscalInternacional = True Then
                    vConfig.FechaIniEjercicio = vAnoCurso & "0401"
                    vConfig.FechaFinEjercicio = SDbl(vAnoCurso) + 1 & "0331"
                Else
                    vConfig.FechaIniEjercicio = vAnoCurso & "0101"
                    vConfig.FechaFinEjercicio = vAnoCurso & "1231"
                End If



                '#No es neceario para el nuevo archivo documental#
                'sbCrearCarpetasArchivoDocumental(tOrg.Fila("RutaArchivoDoc").ToString)

                '---- LEER CONFIGURACION ARCHIVO DOCUMENTAL -----------------------------
                With vRutaArchivoDocumental
                    .ArchivoDocumental = tOrg.Fila("RutaArchivoDoc").ToString
                    .PdfPedProveedores = tOrg.Fila("PdfPedProveedores")
                    .PdfPedClientes = tOrg.Fila("PdfPedClientes")
                    .PdfFacturas = tOrg.Fila("PdfFacturas")
                End With
                '------------------------------------------------------------------------

                sbPoneLocationTablas()

                sbCargarArrayTiposArticulos()
                sbCargarArraySubTipoArticulos()

                If vConfig.LogoMenu.Trim <> "" Then
                    If System.IO.File.Exists(vDirectorio + "\IMAGENES\" + vConfig.LogoMenu) = False Then
                        MsgBox("No se ha encontrado el archivo '" & vDirectorio + "\IMAGENES\" + vConfig.LogoMenu & "'", MsgBoxStyle.Exclamation)
                        frmMenu.BackgroundImage = frmMenu.picLogoSico.Image
                    Else
                        frmMenu.BackgroundImage = Image.FromFile(vDirectorio + "\IMAGENES\" + vConfig.LogoMenu)
                    End If
                Else
                    frmMenu.BackgroundImage = frmMenu.picLogoSico.Image
                End If

                frmMenu.Barra.Panels(2).Text = "Ejercicio: " + vAnoCurso

            End If
            tOrg = Nothing

            ' Creo el fichero Temporal

            If Not System.IO.Directory.Exists(vArchivosTenmporales) Then
                System.IO.Directory.CreateDirectory(vArchivosTenmporales)
            End If


        Catch ex As Exception
            sbOnERROR("modSicoGest", "Leer_Datos_Empresa", ex.ToString)
        End Try



        '===================================================================
        'LEER DATOS DE SICONTA
        '===================================================================
        Try
            vConfig.DigitosCtaContable = 12

            If vExisteSiconta = True Then
                Dim tOrgConta As SicoBBDD.BBDD.SQLServerBloqueos
                tOrgConta = New SicoBBDD.BBDD.SQLServerBloqueos
                tOrgConta.Set_SQLConexion(sqlConexionSiconta)
                sbConfigurarTabla(tOrgConta, "EMPRESAS")

                tOrgConta.AbreTabla()

                If tOrgConta.Status <> 0 And tOrgConta.Status <> 9 Then
                    MsgBox("Error al abrir la tabla de Siconta '" & tOrgConta.Tabla & "'." & vbCrLf & vbCrLf & tOrgConta.Status & " - " & tOrgConta.ErrorMsg, MsgBoxStyle.Critical)
                    Exit Sub
                End If

                tOrgConta.GetEqual("Codigo='" & vCodEmpreSiconta & "'")
                If tOrgConta.Status = 0 Then
                    vConfig.DigitosCtaContable = tOrgConta.Fila("NumeroDigitos")
                End If
                tOrgConta = Nothing
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", "Leer datos Siconta", ex.ToString)
        End Try
        '===================================================================

    End Sub

    Sub sbCarga_Centros_Reparaciones(Combo As ComboBox)
        Try
            Combo.Items.Clear()

            lsTablas(iDirEmpre).Lector_Cargar("Nombre", lsTablas(iDirEmpre).Tabla, "", "Nombre desc")
            Do Until lsTablas(iDirEmpre).Lector.Read = False
                Combo.Items.Add(lsTablas(iDirEmpre).Lector("Nombre"))
            Loop
            lsTablas(iDirEmpre).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR("Carga_Centros", ex.ToString)
        End Try
    End Sub

    Public Sub sbQuitarDatosExpedicionNSerie(pTipoNSerie As String, pNserie As String)
        'QUITAR DATOS DE EXPEDICION AL NSERIE

        Dim vIdxTabla As Short = 0
        Dim vSET As String = "NPedido='',LPedido=0,NDocumento='',LDocumento=0,OperarioExp='',Palet=0 WHERE NSerie='" & pNserie & "'"

#Region "OBTENER TIPO DE NSERIE"
        Try
            'comprobar si no viene el tipo nserie y que el nserie tenga el tamaño minimo
            If String.IsNullOrEmpty(pTipoNSerie) And pNserie.Length > strTipoTag.Emisor.Length Then
                'obtener el tipo nSerie
                pTipoNSerie = pNserie.Substring(0, strTipoTag.Emisor.Length)
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", "[Comprobando tipoNserie]", ex.ToString)
        End Try

#End Region



        Try

            Select Case pTipoNSerie
                Case strTipoTag.Emisor
                    vIdxTabla = iEmi

                Case strTipoTag.Carenado
                    vIdxTabla = iCar

                Case strTipoTag.PComercial
                    vIdxTabla = iPCo
            End Select

            fnUPDATE_Registro(vIdxTabla, vSET)

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub

#End Region

    Public Function fnExisteBD(pNombreBD As String) As Boolean

        fnExisteBD = False

        If fnComprobarServicioSQL() = False Then
            vTraspasa = "ERROR"
            Exit Function
        End If

        If vConfig.CadenaConexion = "" Then Exit Function

        'Dim vCon As New SqlClient.SqlConnection(fnComponerCadena().ToUpper.Replace(";DATABASE=" & pNombreBD & ";", ";DATABASE=MASTER"))
        'Dim vCon As New SqlClient.SqlConnection(vConfig.CadenaConexion.Replace(";DATABASE=" & pNombreBD & ";", ";DATABASE=MASTER;"))
        Dim vCon As New SqlClient.SqlConnection(vConfig.CadenaConexion.Replace(";DATABASE=" & sqlConexion.Database & ";", ";DATABASE=MASTER;"))

        Try
            vCon.Open() 'Abrir conexion para que de error si no conecta

            Dim vProp As New SicoBBDD.BBDD.SQLPropiedades(vCon)
            fnExisteBD = vProp.ExisteBBDD(pNombreBD)

            vProp = Nothing

        Catch ex As Exception
            sbGrabarSicoLog("modSicoGest", ex.ToString)
            MsgBox(ex.Message, MsgBoxStyle.Critical)
            vTraspasa = "ERROR"
        End Try

        If vCon.State = ConnectionState.Open Then vCon.Close()
        vCon.Dispose()

    End Function

    Public Function fnIndexTipoArticulo(pCodigo As String) As Short
        'DEVUELVE EL INDICE EN EL ARRAY DEL TIPO ARTICULO INDICADO

        Dim idx As Short = 0

        Try
            idx = Array.FindIndex(arrTiposArticulos, Function(x As strTiposArticulos) x.Codigo = pCodigo)
            If idx < 0 Then idx = 0
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pCodigo=" & pCodigo & "] - " & ex.ToString)
        End Try

        fnIndexTipoArticulo = idx

    End Function

    Public Function fnIndexSubTipoArticulo(pCodigo As String) As Short
        'DEVUELVE EL INDICE EN EL ARRAY DEL sub-TIPO ARTICULO INDICADO

        Dim idx As Short = 0

        Try
            idx = Array.FindIndex(arrSubTipoArticulos, Function(x As strSubTipoArticulos) x.Codigo = pCodigo)
            If idx < 0 Then idx = 0
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, "[pCodigo=" & pCodigo & "] - " & ex.ToString)
        End Try

        fnIndexSubTipoArticulo = idx

    End Function

    Public Function fnEmailsCliente(pCliente As String) As String
        'EMAILS DE LOS CONTACTOS DE CLIENTES CON "Factura_Email"
        Dim vEmails As String = ""

        fnEmailsCliente = ""

        Try

            lsTablas(iCCli).Lector_Cargar("Email", lsTablas(iCCli).Tabla, "cliente='" & pCliente & "' and Ftra_Email='true'", "")

            Do Until lsTablas(iCCli).Lector.Read = False
                If vEmails <> "" Then vEmails = vEmails & ";"
                vEmails = vEmails & lsTablas(iCCli).Lector("Email")
            Loop

            lsTablas(iCCli).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message)
        End Try

        fnEmailsCliente = vEmails

    End Function

End Module
