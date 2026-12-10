Module modFabricacion

#Region "DEFINICIONES"

    '---- TIPOS DE MOVIMIENTOS DE FABRICACION --------
    Enum eTiposMoviminetosFabricacion
        Entrada = 1
        Salida = 2
        Salida_Rechazo = 3
        Entrada_Rechazo = 4
        'Salida_Transformacion = 5
        'Entrada_Transformacion = 6
        'Devolucion_Proveedor = 7
    End Enum
    '------------------------------------------------

    '---- ESTADOS FABRICACION -------------

    Structure strEstadosFabricacion_Codigos
        Public Const Preparacion = "P" 'Enviado a preparación (Pero no es visible en los puestos de la cadena).
        Public Const Linea = "L" 'En preparación y visible en los puestos de la cadena.
        Public Const EnCurso = "E" 'Alguna cantidad producida
        Public Const Terminado = "T" 'Toda la cantidad producida
    End Structure

    Structure strEstadosFabricacion_Textos
        Public Const Preparacion = "PREPARACION"
        Public Const Linea = "FABRICANDO"
        Public Const EnCurso = "EN CURSO"
        Public Const Terminado = "TERMINADO"
    End Structure
    '--------------------------------------

    Structure strTiposOF
        Public Const Cliente = "C" 'Orden de fabricación de un pedido de cliente
        Public Const Stock = "S" 'Orden de fabricación para stock
    End Structure

    Structure strTrabajadores
        Dim Index As Short
        Dim Codigo As String
        Dim Nombre As String
        Dim PIN As String
    End Structure
    Public arrTrabajadores() As strTrabajadores

    Structure strAlimentacion
        Dim Index As Short
        Dim AñoOF As String
        Dim NumeroOF As String
        Dim TipoOF As String
        Dim NPedido As String
        Dim Cliente As String
        Dim Referencia As String
        Dim Descripcion As String
        Dim Cantidad As Short
        Dim Alimentadas As Short
    End Structure
    Public arrAlimentacion() As strAlimentacion

#End Region



#Region "FUNCIONES"

    Public Function fnGrabarOF(pEstado As String, pFechaOF As Integer, pHoraOF As String, pTipoProducto As String, pTipoOF As String, pNPedido As String, pLPedido As Integer, pReferencia As String, pCantidad As Double, Optional pNombreCliente As String = "") As String
        Dim vSQL As String = ""
        Dim vNumeroOF As String = ""

        fnGrabarOF = vNumeroOF

        '=====================================================================================
        'GRABAR [CABECERA_OF]
        '=====================================================================================
        Try

            '---- COMPONER EL NUMERO DE ORDEN ---------------------------------------
            vNumeroOF = pTipoOF

            '### ANTES ########################################## (25/11/2019)
            'Select Case pTipoOF
            '    Case strTiposOF.Cliente
            '        vNumeroOF = vNumeroOF & Replace(pNPedido, "-", "").Substring(2) & pLPedido.ToString.PadLeft(4, "0")

            '    Case strTiposOF.Stock
            '        Dim DMA() As String = fnValidaFecha(pFechaOF, SentidoFecha.F_Leer).Split("/") 'array de Dia / MES / AÑO para componer el nº de orden                    
            '        vNumeroOF = vNumeroOF & Right(DMA(2), 2) & DMA(1).PadLeft(2, "0") & DMA(0).PadLeft(2, "0") & Now.Hour.ToString.PadLeft(2, "0") & Now.Minute.ToString.PadLeft(2, "0") & Now.Second.ToString.PadLeft(2, "0")
            'End Select
            '### ANTES ##########################################

            '### AHORA ##########################################
            '(La misma formula para los dos tipos)
            Dim DMA() As String = fnValidaFecha(pFechaOF, SentidoFecha.F_Leer).Split("/") 'array de Dia / MES / AÑO para componer el nº de orden                    
            vNumeroOF = vNumeroOF & Right(DMA(2), 2) & DMA(1).PadLeft(2, "0") & DMA(0).PadLeft(2, "0") & Now.Hour.ToString.PadLeft(2, "0") & Now.Minute.ToString.PadLeft(2, "0") & Now.Second.ToString.PadLeft(2, "0")
            '### AHORA ##########################################
            '--------------------------------------------------------------------------            

            vSQL = "INSERT INTO " & lsTablas(iCOF).Tabla_Parseada & " (Estado," &
                                                                    " NumeroOF," &
                                                                    " FechaOF," &
                                                                    " HoraOF," &
                                                                    " TipoProducto," &
                                                                    " TipoOF," &
                                                                    " NombreCliente," &
                                                                    " NPedido," &
                                                                    " LPedido," &
                                                                    " Referencia," &
                                                                    " Cantidad," &
                                                                    " Alimentadas," &
                                                                    " Fabricadas)" &
                                                          " VALUES ('" & pEstado & "'," &
                                                                    "'" & vNumeroOF & "'," &
                                                                    "'" & pFechaOF & "'," &
                                                                    "'" & pHoraOF & "'," &
                                                                    "'" & pTipoProducto & "'," &
                                                                    "'" & pTipoOF & "'," &
                                                                    "'" & pNombreCliente & "'," &
                                                                    "''," & 'pNPedido & "'," & '#borrar# (queda en desuso)
                                                                    "'0'," & 'pLPedido & "'," & '#borrar# (queda en desuso)
                                                                    "'" & pReferencia & "'," &
                                                                    "'" & Replace(pCantidad, ",", ".") & "'," &
                                                                    "'0'," &
                                                                    "'0')"
            If lsTablas(iCOF).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCOF), "modFabricacion", "[pEstado=" & pEstado & "][pFechaOF=" & pFechaOF & "][pTipoProducto=" & pTipoProducto & "][pTipoOF=" & pTipoOF & "][pNPedido=" & pNPedido & "][pLPedido=" & pLPedido & "][pReferencia=" & pReferencia & "][pCantidad=" & pCantidad & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", lsTablas(iCOF).Tabla_Parseada & " grabada.", vCodOper, "[pEstado=" & pEstado & "][pFechaOF=" & pFechaOF & "][pTipoProducto=" & pTipoProducto & "][pTipoOF=" & pTipoOF & "][pNPedido=" & pNPedido & "][pLPedido=" & pLPedido & "][pReferencia=" & pReferencia & "][pCantidad=" & pCantidad & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[pEstado=" & pEstado & "][pFechaOF=" & pFechaOF & "][pTipoProducto=" & pTipoProducto & "][pTipoOF=" & pTipoOF & "][pNPedido=" & pNPedido & "][pLPedido=" & pLPedido & "][pReferencia=" & pReferencia & "][pCantidad=" & pCantidad & "] - " & ex.ToString)
            Exit Function
        End Try
        '=====================================================================================

        fnGrabarOF = vNumeroOF

    End Function

    Public Function fnGrabarCarenado(pOperario As String, pReferencia As String, pNumeroOF As String, Optional pNSerie As String = "") As String
        'DEVUELVE EL Nº DE SERIE DEL CARENADO
        Dim vSQL As String = ""
        Dim vNSerie As String = pNSerie

        fnGrabarCarenado = ""



        '=====================================================================================
        'CREAR Nº DE SERIE CARENADO
        '=====================================================================================
        If vNSerie = "" Then
            Try
                vNSerie = fnCrearNSerieCarenado()
                If vNSerie = "" Then Exit Function
            Catch ex As Exception
                sbOnERROR("modFabricacion", ex.Message, "[Creando NSerie Carenado] - [NSerie=" & vNSerie & "][Referencia=" & pReferencia & "] - " & ex.ToString, False)
                Exit Function
            End Try
        End If
        '=====================================================================================



        '=====================================================================================
        'GRABAR [CARENADOS]
        '=====================================================================================
        Try

            vSQL = "INSERT INTO " & lsTablas(iCar).Tabla_Parseada & " (NSerie," &
                                                                    " NumeroOF," &
                                                                    " FechaFabricacion," &
                                                                    " HoraFabricacion," &
                                                                    " Operario," &
                                                                    " Referencia," &
                                                                    " NPedido," &
                                                                    " LPedido," &
                                                                    " NDocumento," &
                                                                    " LDocumento," &
                                                                    " OperarioExp," &
                                                                    " Palet)" &
                                                          " VALUES ('" & vNSerie & "'," &
                                                                    "'" & pNumeroOF & "'," &
                                                                    "'" & fnValidaFecha(Now.ToString("dd/MM/yyyy"), SentidoFecha.F_Grabar) & "'," &
                                                                    "'" & Now.ToString("HH:mm:ss") & "'," &
                                                                    "'" & pOperario & "'," &
                                                                    "'" & pReferencia & "'," &
                                                                    "''," &
                                                                    "'0'," &
                                                                    "''," &
                                                                    "'0'," &
                                                                    "''," &
                                                                    "'0')"
            If lsTablas(iCar).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCar), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", "Registro de " & lsTablas(iCar).Tabla_Parseada & " grabado.", pOperario, "[NSerie=" & vNSerie & "][Referencia=" & pReferencia & "][NumeroOF=" & pNumeroOF & "]")
            End If

            fnGrabarCarenado = vNSerie

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Grabando Carenado] - [NSerie=" & vNSerie & "][Referencia=" & pReferencia & "][NumeroOF=" & pNumeroOF & "] - " & ex.ToString, False)
            Exit Function
        End Try
        '=====================================================================================

    End Function

    Public Function fnCrearNSerieCarenado() As String
        Dim vSQL As String = "select AñoSemanaDia,contador FROM " & lsTablas(iCNSerie).Tabla_Parseada & " WHERE Tipo='" & strTipoTag.Carenado & "'"
        Dim vReg As DataRow
        Dim vAño As String = Right(Now.Year.ToString, 2)
        Dim vSemana As String = (Math.Abs(DateDiff(DateInterval.WeekOfYear, DateTime.Now, New DateTime(DateTime.Now.Year, 1, 1))) + 1).ToString.PadLeft(2, "0")
        Dim vDiaAño As String = Now.DayOfYear.ToString.PadLeft(3, "0")
        Dim vContador As String = "0001" 'valor contador        
        Dim vActualizar As String = "" 'campos a actualizar


        fnCrearNSerieCarenado = ""

        Try

            vReg = lsTablas(iCNSerie).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then 'CREAR CONTADOR
                vSQL = "INSERT INTO " & lsTablas(iCNSerie).Tabla_Parseada & " (Tipo," &
                                                                            " AñoSemanaDia," &
                                                                            " Contador)" &
                                                                   " VALUES ('" & strTipoTag.Carenado & "'," &
                                                                            "'" & vAño & vSemana & vDiaAño & "'," & 'año+semana+dia
                                                                            "'" & vContador & "')"
                If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                    Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            Else 'ACTUALIZAR CONTADOR
                If vReg("AñoSemanaDia") <> vAño & vSemana & vDiaAño Then
                    vActualizar = "AñoSemanaDia='" & vAño & vSemana & vDiaAño & "',Contador='" & vContador & "'"
                Else
                    vContador = (SDbl(vReg("contador")) + 1).ToString.PadLeft(4, "0")
                    vActualizar = "Contador='" & vContador & "'"
                End If

                vSQL = "UPDATE " & lsTablas(iCNSerie).Tabla_Parseada & " SET " & vActualizar & " WHERE Tipo='" & strTipoTag.Carenado & "'"

                If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                    Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "]")
            Exit Function
        End Try

        fnCrearNSerieCarenado = strTipoTag.Carenado & vAño & vSemana & vDiaAño & vContador

    End Function

    Public Function fnCrearNSerieProductoComercial() As String
        Dim vSQL As String = "select AñoSemanaDia,contador FROM " & lsTablas(iCNSerie).Tabla_Parseada & " WHERE Tipo='" & strTipoTag.PComercial & "'"
        Dim vReg As DataRow
        Dim vAño As String = Right(Now.Year.ToString, 2)
        Dim vDiaAño As String = Now.DayOfYear.ToString.PadLeft(3, "0")
        Dim vContador As String = "0001" 'valor contador        
        Dim vActualizar As String = "" 'campos a actualizar

        fnCrearNSerieProductoComercial = ""

        Try

            vReg = lsTablas(iCNSerie).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then 'CREAR CONTADOR
                vSQL = "INSERT INTO " & lsTablas(iCNSerie).Tabla_Parseada & " (Tipo," &
                                                                            " AñoSemanaDia," &
                                                                            " Contador)" &
                                                                   " VALUES ('" & strTipoTag.PComercial & "'," &
                                                                            "'" & vAño & vDiaAño & "'," & 'año+dia año
                                                                            "'" & vContador & "')"
                If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                    Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            Else 'ACTUALIZAR CONTADOR
                If vReg("AñoSemanaDia") <> vAño & vDiaAño Then
                    vActualizar = "AñoSemanaDia='" & vAño & vDiaAño & "',Contador='" & vContador & "'"
                Else
                    vContador = (SDbl(vReg("contador")) + 1).ToString.PadLeft(4, "0")
                    vActualizar = "Contador='" & vContador & "'"
                End If

                vSQL = "UPDATE " & lsTablas(iCNSerie).Tabla_Parseada & " SET " & vActualizar & " WHERE Tipo='" & strTipoTag.PComercial & "'"

                If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                    Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "]")
            Exit Function
        End Try

        fnCrearNSerieProductoComercial = strTipoTag.PComercial & vAño & vDiaAño & vContador

    End Function

    Public Function fnGrabar_PComercial(pReferencia As String, pNSerie As String, pNDocumento As String, pProveedor As String, pLDocumento As Integer) As Boolean

        fnGrabar_PComercial = False

        '=================================================================================================
        'PRODUCTOS_COMERCIALES
        '=================================================================================================
        Try

            Dim vINSERT_PCOMERCIAL As String = "INSERT INTO " & lsTablas(iPCo).Tabla_Parseada & " (NSerie," & '
                                                                                             "Referencia," &'
                                                                                             "NPedido," &'
                                                                                             "LPedido," &'
                                                                                             "NDocumento," &'
                                                                                             "LDocumento," &'
                                                                                             "OperarioExp," &'
                                                                                             "NDocCompra," &'
                                                                                             "Proveedor," &'
                                                                                             "LDocCompra," &'
                                                                                             "NPedPro," &'
                                                                                             "LPedPro," &'
                                                                                             "OperarioRecep," &'
                                                                                             "Palet)" &'
                                                                                    " VALUES('" & pNSerie & "'," &
                                                                                            "'" & pReferencia & "'," &
                                                                                            "''," &'NPedido cliente (para expedicion)
                                                                                            "'0'," &'LPedido cliente (para expedicion)
                                                                                            "''," &'NDocumento (venta)
                                                                                            "'0'," &'LDocumento (venta)
                                                                                            "''," &'Operario expedicion
                                                                                            "'" & pNDocumento & "'," &'NDocCompra
                                                                                            "'" & pProveedor & "'," &
                                                                                            "'" & pLDocumento & "'," &'LDocCompra
                                                                                            "''," &'NPedPro (para asignar recepcion de pedido proveedor)
                                                                                            "'0'," &'LPedPro (linea de ped. proveedor)
                                                                                            "''," &'Operario Recepcion
                                                                                            "'0')" 'palet
            If lsTablas(iPCo).Ejecuta_SQL_Conexion(vINSERT_PCOMERCIAL) = False Then
                sbERRORES(lsTablas(iPCo), "modSicoGest", "[vSQL=" & vINSERT_PCOMERCIAL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", "Registro de " & lsTablas(iPCo).Tabla_Parseada & " grabado.", vCodOper, "[NSerie=" & pNSerie & "][Referencia=" & pReferencia & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.Message, ex.ToString)
            Exit Function
        End Try
        '=================================================================================================


        fnGrabar_PComercial = True

    End Function

    Public Function fnCrearNSerieEmisor() As String
        Dim vSQL As String = "select AñoSemanaDia,contador FROM " & lsTablas(iCNSerie).Tabla_Parseada & " WHERE Tipo='" & strTipoTag.Emisor & "'"
        Dim vReg As DataRow
        Dim vAño As String = Right(Now.Year.ToString, 2)
        Dim vSemana As String = (Math.Abs(DateDiff(DateInterval.WeekOfYear, DateTime.Now, New DateTime(DateTime.Now.Year, 1, 1))) + 1).ToString.PadLeft(2, "0")
        Dim vDiaAño As String = Now.DayOfYear.ToString.PadLeft(3, "0")
        Dim vContador As String = "0001" 'valor contador        
        Dim vActualizar As String = "" 'campos a actualizar

        fnCrearNSerieEmisor = ""

        Try

            vReg = lsTablas(iCNSerie).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then 'CREAR CONTADOR
                vSQL = "INSERT INTO " & lsTablas(iCNSerie).Tabla_Parseada & " (Tipo," &
                                                                            " AñoSemanaDia," &
                                                                            " Contador)" &
                                                                   " VALUES ('" & strTipoTag.Emisor & "'," &
                                                                            "'" & vAño & vSemana & vDiaAño & "'," & 'año+semana+dia
                                                                            "'" & vContador & "')"
                If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                    Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            Else 'ACTUALIZAR CONTADOR
                If vReg("AñoSemanaDia") <> vAño & vSemana & vDiaAño Then
                    vActualizar = "AñoSemanaDia='" & vAño & vSemana & vDiaAño & "',Contador='" & vContador & "'"
                Else
                    vContador = (SDbl(vReg("contador")) + 1).ToString.PadLeft(4, "0")
                    vActualizar = "Contador='" & vContador & "'"
                End If

                vSQL = "UPDATE " & lsTablas(iCNSerie).Tabla_Parseada & " SET " & vActualizar & " WHERE Tipo='" & strTipoTag.Emisor & "'"

                If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                    Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "]")
            Exit Function
        End Try

        fnCrearNSerieEmisor = strTipoTag.Emisor & vAño & vSemana & vDiaAño & vContador

    End Function

    Public Function fnCrearNSerieAluminio(Optional pCodigo As String = "") As String
        'pCodigo = Si se pasa vacio se lee el contador

        Dim vSQL As String = "select Tipo,Contador FROM " & lsTablas(iCNSerie).Tabla_Parseada & " WHERE Tipo='" & strTipoTag.Aluminio & "'"
        Dim vReg As DataRow
        Dim vContador As String = ""   'valor contador        
        Dim vActualizar As String = "" 'campos a actualizar



        fnCrearNSerieAluminio = ""



        Try

            If pCodigo = "" Then
                '============================================================================
                'leer contador de la base de datos
                '============================================================================            
                vContador = "0001"

                vReg = lsTablas(iCNSerie).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = True Then 'CREAR CONTADOR
                    vSQL = "INSERT INTO " & lsTablas(iCNSerie).Tabla_Parseada & " (Tipo," &
                                                                            " AñoSemanaDia," &
                                                                            " Contador)" &
                                                                   " VALUES ('" & strTipoTag.Aluminio & "'," &
                                                                            "''," & 'año+semana+dia
                                                                            "'" & vContador & "')"
                    If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                        Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If
                Else 'ACTUALIZAR CONTADOR
                    vContador = (SDbl(vReg("contador")) + 1).ToString.PadLeft(4, "0")
                    vActualizar = "Contador='" & vContador & "'"

                    vSQL = "UPDATE " & lsTablas(iCNSerie).Tabla_Parseada & " SET " & vActualizar & " WHERE Tipo='" & strTipoTag.Aluminio & "'"

                    If lsTablas(iCNSerie).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(iCNSerie), "modFabricacion", "[vSQL=" & vSQL & "]")
                        Exit Function '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If
                End If
                '============================================================================
            Else
                vContador = pCodigo
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "]")
            Exit Function
        End Try

        fnCrearNSerieAluminio = strTipoTag.Aluminio & vContador.PadLeft(4, "0")

    End Function

    Public Function fnActualizarCabeceraOF(pNumeroOF As String, pAñoOF As String, pSET As String) As Boolean
        'pSET = Campo/s y valor/es a actualizar

        Dim vTabla As String = "[" & vCodEmpre & pAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"
        Dim vSQL As String = ""

        fnActualizarCabeceraOF = False

        If fnExisteTabla(vTabla) = False Then Exit Function 'comprobar si existe la tabla

        Try

            vSQL = "UPDATE " & vTabla & " SET " & pSET & " WHERE NumeroOF='" & pNumeroOF & "'"

            If lsTablas(iCOF).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCOF), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", vTabla & " Actualizado.", vCodOper, "[pNumeroOF=" & pNumeroOF & "][pAñoOF=" & pAñoOF & "][pSET=" & pSET & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Function
        End Try

        fnActualizarCabeceraOF = True

    End Function

    Public Function fnActualizarIdentificacionAluminio(pIdTag As String, pSET As String) As Boolean
        'pSET = Campo/s y valor/es a actualizar

        Dim vSQL As String = ""

        fnActualizarIdentificacionAluminio = False

        Try

            vSQL = "UPDATE " & lsTablas(iIDAlu).Tabla_Parseada & " SET " & pSET & " WHERE NTag='" & pIdTag & "'"

            If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iIDAlu), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", lsTablas(iIDAlu).Tabla_Parseada & " Actualizado.", vCodOper, "[pIdTag=" & pIdTag & "][pSET=" & pSET & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Function
        End Try

        fnActualizarIdentificacionAluminio = True

    End Function

    Public Function fnGrabarDetalleOF(pNumeroOF As Integer, pFechaFab As Integer, pNSerie As String) As Boolean
        'Dim vSQL As String = ""

        'fnGrabarDetalleOF = False

        'Try

        '    vSQL = "INSERT INTO " & lsTablas(iDOF).Tabla_Parseada & " (NumeroOF," &
        '                                                            " LineaOF," &
        '                                                            " FechaFab," &
        '                                                            " NSerie)" &
        '                                                  " VALUES ('" & pNumeroOF & "'," &
        '                                                           "'" & pLineaOF & "'," &
        '                                                           "'" & pFechaFab & "'," &
        '                                                           "'" & pNSerie & "')"
        '    If lsTablas(iDOF).Ejecuta_SQL_Conexion(vSQL) = False Then
        '        sbERRORES(lsTablas(iDOF), "modFabricacion", "[pNumeroOF=" & pNumeroOF & "][pLineaOF=" & pLineaOF & "][pFechaFab=" & pFechaFab & "][pNSerie=" & pNSerie & "]")
        '        Exit Function
        '    Else
        '        fnGrabarDetalleOF = True
        '    End If

        'Catch ex As Exception
        '    sbOnERROR("modFabricacion", ex.Message, "[pNumeroOF=" & pNumeroOF & "][pLineaOF=" & pLineaOF & "][pFechaFab=" & pFechaFab & "][pNSerie=" & pNSerie & "] - " & ex.ToString)
        'End Try

    End Function

    Public Function fnGrabarEscandalloOF(pNumeroOF As String, pReferencia As String, pCantidad As Double, pCantidadUnidad As Double, pTipo As String, pModeloEscandallo As String, pCosto As Double) As Boolean
        'pTipo (A=Adicional / O=Opcional / ""=Escandallo)
        Dim vSQL As String = ""

        fnGrabarEscandalloOF = False

        Try

            vSQL = "INSERT INTO " & lsTablas(iEOF).Tabla_Parseada & " (NumeroOF," &
                                                                    " Referencia," &
                                                                    " Cantidad," &
                                                                    " CantidadUnidad," &
                                                                    " Tipo," &
                                                                    " ModeloEsc," &
                                                                    " Costo)" &
                                                          " VALUES ('" & pNumeroOF & "'," &
                                                                   "'" & pReferencia & "'," &
                                                                   "'" & Replace(pCantidad, ",", ".") & "'," &
                                                                   "'" & Replace(pCantidadUnidad, ",", ".") & "'," &
                                                                   "'" & pTipo & "'," &
                                                                   "'" & pModeloEscandallo & "'," &
                                                                   "'" & Replace(pCosto, ",", ".") & "')"
            If lsTablas(iEOF).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEOF), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                fnGrabarEscandalloOF = True
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnGestionarRechazo_Aluminio(pNTag As String, Optional pConfirmar As Boolean = True) As Boolean
        'DEVUELVE 'TRUE' SI SE RECHAZO

        '1.- Se graba movimiento de rechazo en [Movimientos_Fabricacion]
        '- Se graban Movimientos_Fabricacion del escandallo.
        '2.- Se resta una unidad de "Alimentadas" en [Cabecera_OF]
        '3.- Se elimina el registro de Tag de [IDENTIFICACION_ALUMINIO]

        Dim vNTag As String = pNTag.PadLeft(4, "0")

        fnGestionarRechazo_Aluminio = False

        Try

            If pConfirmar = True Then
                sbMostrarMensaje(eTipoMensaje.AceptarCancelar, True, "Confirmar rechazo:" & vbCrLf & vbCrLf & "Tag '" & vNTag & "'", True)
            Else
                vRespuesta = MsgBoxResult.Ok
            End If

            If vRespuesta = MsgBoxResult.Ok Then
                'Dim vSQL As String = "select FROM " & lsTablas(iIDAlu).Tabla_Parseada & " where "
                Dim vReg As DataRow = lsTablas(iIDAlu).LeerRegistro_GetRow(lsTablas(iIDAlu).Tabla, "NTag='" & vNTag & "'")
                If IsNothing(vReg) = True Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Tag '" & vNTag & "' no encontrado.", True, Color.Red)
                Else
                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida_Rechazo, vReg("RefAluminio"), 1, vReg("NumeroOF_Aluminio")) = True Then
                        '=============================================================================
                        'Actualizar en Cabecera_OF las unidades alimentadas 
                        '=============================================================================
                        If fnActualizarCabeceraOF(vReg("NumeroOF"), vReg("AñoOF"), "[Alimentadas]=[Alimentadas]-1") = True Then
                            '---- liberar tag aluminio ---------------
                            Try

                                vSQL = "DELETE FROM " & lsTablas(iIDAlu).Tabla_Parseada & " WHERE NTag='" & vNTag & "'"

                                If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                                    sbERRORES(lsTablas(iIDAlu), "modRFIFD", "[vSQL=" & vSQL & "]")
                                    Exit Function
                                Else
                                    fnGestionarRechazo_Aluminio = True
                                    sbGrabarAccionUsuario("modFabricacion", lsTablas(iIDAlu).Tabla_Parseada & " rechazado.", vCodOper, "[vNTag=" & vNTag & "]")
                                End If

                            Catch ex As Exception
                                sbOnERROR("modFabricacion", ex.Message, "[Eliminar Tag de IDAluminio][vSQL=" & vSQL & "] - " & ex.ToString)
                                Exit Function
                            End Try
                            '------------------------------------------------                            
                        End If
                        '=============================================================================



                        '=============================================================================
                        'GRABAR REGISTRO DE RECHAZO
                        '=============================================================================
                        Dim vHora As String = Now.ToString("HH:mm:ss") 'D3-162
                        Dim vTablaEOF As String = "[" & vCodEmpre & vReg("añoOF_Aluminio") & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"

                        vSQL = "SELECT * FROM " & vTablaEOF & " WHERE NumeroOF='" & vReg("NumeroOF_Aluminio") & "' ORDER BY id"

                        Try
                            lsTablas(iEOF).Lector_Cargar(vSQL)

                            If IsNothing(lsTablas(iEOF).Lector) = False Then
                                Do Until lsTablas(iEOF).Lector.Read = False
                                    With vRegistroRechazo
                                        .Fecha = Now.ToString("dd/MM/yyyy")
                                        .Hora = vHora
                                        .Referencia = vReg("RefAluminio")
                                        .Operario = vCodOper
                                        .FaseRechazo = vParametro
                                        .NumeroOF = vReg("NumeroOF_Aluminio")
                                        .NSerie = vNTag
                                        .RefEscandallo = lsTablas(iEOF).Lector("Referencia")
                                        .Cantidad = lsTablas(iEOF).Lector("CantidadUnidad")
                                    End With

                                    If fnINSERT_Rechazo(vRegistroRechazo) = True Then
                                        sbGrabarAccionUsuario("modFabricacion", "Registro " & lsTablas(iRechazo).Tabla_Parseada & " grabado.", vCodOper, "[RefAluminio=" & vRegistroRechazo.Referencia & "]")
                                    End If
                                Loop
                            End If
                        Catch ex As Exception
                            sbOnERROR("modFabricacion", ex.Message, "[Grabar registro de rechazo][vSQL=" & vSQL & "] - " & ex.ToString)
                        End Try

                        lsTablas(iEOF).Lector_Cerrar()
                        '=============================================================================
                    End If
                End If
            End If

        Catch ex As Exception
            sbGrabarSicoLog("modFabricacion", ex.Message, ex.ToString)
        End Try

    End Function

    Public Sub sbCargarArrayTrabajadores()
        Dim vSQL As String = "Select codigo, nombre, PIN FROM " & lsTablas(iVen).Tabla_Parseada & " where produccion='true' order by nombre"

        ReDim arrTrabajadores(0)

        With arrTrabajadores(0)
            .Index = 0
            .Codigo = ""
            .Nombre = ""
            .PIN = ""
        End With

        Try

            lsTablas(iVen).Lector_Cargar(vSQL)
            Do Until lsTablas(iVen).Lector.Read = False
                If arrTrabajadores(0).Codigo <> "" Then ReDim Preserve arrTrabajadores(arrTrabajadores.Length)
                With arrTrabajadores(arrTrabajadores.Length - 1)
                    .Index = arrTrabajadores.Length - 1
                    .Codigo = lsTablas(iVen).Lector("codigo")
                    .Nombre = lsTablas(iVen).Lector("nombre")
                    .PIN = lsTablas(iVen).Lector("PIN")
                End With
            Loop

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.ToString, "[vSQL=" & vSQL & "]")
        End Try

        lsTablas(iVen).Lector_Cerrar()

    End Sub

    Public Sub sbCargarArrayOrdenesAlimentacion()
        'ORDENES DE FABRICACION PARA MOSTRAR EN FASE ALIMENTACION
        Dim vSQLDescripcion As String = ""
        Dim vSQL As String = ""
        Dim vTablaCOF As String = fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla)
        Dim vTablaArt As String = fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla)
        Dim vTablaLectura As String = ""

        ReDim arrAlimentacion(0)

        With arrAlimentacion(0)
            .Index = 0
            .AñoOF = ""
            .NumeroOF = ""
            .TipoOF = ""
            .NPedido = ""
            .Cliente = ""
            .Referencia = ""
            .Descripcion = ""
            .Cantidad = 0
            .Alimentadas = 0
        End With

        Try

            For a As Short = Now.Year - 1 To Now.Year 'LEER ORDENES PENDIENTES AÑO ANTERIOR                
                vTablaLectura = "[" & vCodEmpre & a & vTablaCOF & "]"
                If fnExisteTabla(vTablaLectura) = True Then
                    vSQLDescripcion = "isnull((SELECT Descripcion FROM [" & vCodEmpre & a & vTablaArt & "] where referencia=c.referencia),'<< NO EXISTE >>') as Descripcion"
                    vSQL = "Select NumeroOF,FechaOF,TipoOF,NombreCliente,NPedido,Referencia," & vSQLDescripcion & ",Cantidad,Alimentadas from " & vTablaLectura & " c WHERE Alimentadas<cantidad and (Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "') and (TipoProducto='" & strTiposProductosConstantes.cProductoTerminado & "' or TipoProducto='" & strTiposProductosConstantes.cProductoIntermedio & "') order by id"

                    lsTablas(iCOF).Lector_Cargar(vSQL)

                    If IsNothing(lsTablas(iCOF).Lector) = False Then
                        Do Until lsTablas(iCOF).Lector.Read = False
                            If arrAlimentacion(0).NumeroOF <> "" Then ReDim Preserve arrAlimentacion(arrAlimentacion.Length)
                            With arrAlimentacion(arrAlimentacion.Length - 1)
                                .Index = arrAlimentacion.Length - 1
                                '.AñoOF = lsTablas(iCOF).Lector("FechaOF").ToString.Substring(0, 4)
                                .AñoOF = a
                                .NumeroOF = lsTablas(iCOF).Lector("NumeroOF")
                                .TipoOF = lsTablas(iCOF).Lector("TipoOF")
                                .NPedido = lsTablas(iCOF).Lector("NPedido") '#borrar# (queda en desuso)
                                If lsTablas(iCOF).Lector("TipoOF") = strTiposOF.Stock Then
                                    .Cliente = "STOCK"
                                Else
                                    .Cliente = lsTablas(iCOF).Lector("NombreCliente")
                                End If
                                .Referencia = lsTablas(iCOF).Lector("Referencia")
                                .Descripcion = lsTablas(iCOF).Lector("Descripcion")
                                .Cantidad = lsTablas(iCOF).Lector("Cantidad")
                                .Alimentadas = lsTablas(iCOF).Lector("Alimentadas")
                            End With
                        Loop
                    End If
                End If
            Next a

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.ToString, "[vSQL=" & vSQL & "]")
        End Try

        If IsNothing(lsTablas(iCOF).Lector) = False Then
            lsTablas(iCOF).Lector_Cerrar()
        End If

    End Sub

    Public Sub sbCargarArrayOrdenesCarenados()
        'ORDENES DE FABRICACION DE CARENADOS PARA MOSTRAR EN FASE ALIMENTACION
        Dim vSQLDescripcion As String = ""
        Dim vSQL As String = ""
        Dim vTablaCOF As String = fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla)
        Dim vTablaArt As String = fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla)
        Dim vTablaLectura As String = ""



        ReDim arrAlimentacion(0)

        With arrAlimentacion(0)
            .Index = 0
            .AñoOF = ""
            .NumeroOF = ""
            .TipoOF = ""
            .NPedido = ""
            .Cliente = ""
            .Referencia = ""
            .Descripcion = ""
            .Cantidad = 0
            .Alimentadas = 0
        End With

        Try
            For a As Short = Now.Year - 1 To Now.Year
                vTablaLectura = "[" & vCodEmpre & a & vTablaCOF & "]"
                If fnExisteTabla(vTablaLectura) = True Then
                    vSQLDescripcion = "isnull((SELECT Descripcion FROM [" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla) & "] where referencia=c.referencia),'<< NO EXISTE >>') as Descripcion"
                    vSQL = "Select NumeroOF,FechaOF,TipoOF,NombreCliente,NPedido,Referencia," & vSQLDescripcion & ",Cantidad,Alimentadas from " & vTablaLectura & " c where (Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "') and TipoProducto='" & strSubTiposProductosConstantes.cCarenado & "' order by id"

                    lsTablas(iCOF).Lector_Cargar(vSQL)

                    If IsNothing(lsTablas(iCOF).Lector) = False Then
                        Do Until lsTablas(iCOF).Lector.Read = False
                            If arrAlimentacion(0).NumeroOF <> "" Then ReDim Preserve arrAlimentacion(arrAlimentacion.Length)
                            With arrAlimentacion(arrAlimentacion.Length - 1)
                                .Index = arrAlimentacion.Length - 1
                                .NumeroOF = lsTablas(iCOF).Lector("NumeroOF")
                                '.AñoOF = lsTablas(iCOF).Lector("FechaOF").ToString.Substring(0, 4)
                                .AñoOF = a
                                .TipoOF = lsTablas(iCOF).Lector("TipoOF")
                                .NPedido = lsTablas(iCOF).Lector("NPedido") '#borrar# (queda en desuso)
                                If lsTablas(iCOF).Lector("TipoOF") = strTiposOF.Stock Then
                                    .Cliente = "STOCK"
                                Else
                                    .Cliente = lsTablas(iCOF).Lector("NombreCliente")
                                End If
                                .Referencia = lsTablas(iCOF).Lector("Referencia")
                                .Descripcion = lsTablas(iCOF).Lector("Descripcion")
                                .Cantidad = lsTablas(iCOF).Lector("Cantidad")
                                .Alimentadas = lsTablas(iCOF).Lector("Alimentadas")
                            End With
                        Loop
                    End If
                End If
            Next a

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        If IsNothing(lsTablas(iCOF).Lector) = False Then
            lsTablas(iCOF).Lector_Cerrar()
        End If

    End Sub


    Public Function fnGrabarMovimientosFabricacion(pTipoMov As eTiposMoviminetosFabricacion, pReferencia As String, pCantidad As Double, pNumeroOF As String) As Boolean

        fnGrabarMovimientosFabricacion = False

        '=====================================================================================
        'GRABAR [MOVIMIENTOS_FABRICACION]
        '=====================================================================================
        Dim vSQL As String = ""
        Dim vTablaMFab As String = "[" & vCodEmpre & vAnoCurso & fnQuitarEmpresaAñoTabla(lsTablas(iMFab).Tabla) & "]"

        Try

            vSQL = "INSERT INTO " & vTablaMFab & " (TipoMov," &
                                                " Fecha," &
                                                " NumeroOF," &
                                                " Referencia," &
                                                " Cantidad," &
                                                " Almacen)" &
                                    " VALUES ('" & pTipoMov & "'," &
                                            "'" & fnValidaFecha(Now.ToString("dd/MM/yyyy"), SentidoFecha.F_Grabar) & "'," &
                                            "'" & pNumeroOF & "'," &
                                            "'" & pReferencia & "'," &
                                            "'" & Replace(pCantidad, ",", ".") & "'," &
                                            "'01')"
            If lsTablas(iMFab).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iMFab), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", vTablaMFab & " grabada.", vCodOper, "[TipoMov=" & pTipoMov & "][Referencia=" & pReferencia & "][Cantidad=" & pCantidad & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[TipoMov=" & pTipoMov & "][Referencia=" & pReferencia & "][Cantidad=" & pCantidad & "][pNumeroOF=" & pNumeroOF & "] - " & ex.ToString)
            Exit Function
        End Try
        '=====================================================================================        

        fnGrabarMovimientosFabricacion = True

    End Function

    Public Function fnGrabarMovimientosDesechos(pTipoMov As eEstadoReparaciones, pReferencia As String, pCantidad As Double, pNumero_Reparacion As String) As Boolean

        fnGrabarMovimientosDesechos = False

        '=====================================================================================
        'GRABAR [MOVIMIENTOS_FABRICACION]
        '=====================================================================================
        Dim vSQL As String = ""

        Try

            vSQL = "INSERT INTO " & lsTablas(iMDes).Tabla_Parseada & " (TipoMov," &
                                                                     " Fecha," &
                                                                     " Numero_Reparacion," &
                                                                     " Referencia," &
                                                                     " Cantidad," &
                                                                     " Almacen)" &
                                                          " VALUES ('" & pTipoMov & "'," &
                                                                   "'" & fnValidaFecha(Now.ToString("dd/MM/yyyy"), SentidoFecha.F_Grabar) & "'," &
                                                                   "'" & pNumero_Reparacion & "'," &
                                                                   "'" & pReferencia & "'," &
                                                                   "'" & Replace(pCantidad, ",", ".") & "'," &
                                                                   "'01')"
            If lsTablas(iMDes).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iMDes), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", lsTablas(iMDes).Tabla_Parseada & " grabado.", vCodOper, "[TipoMov=" & pTipoMov & "][Referencia=" & pReferencia & "][Cantidad=" & pCantidad & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[TipoMov=" & pTipoMov & "][Referencia=" & pReferencia & "][Cantidad=" & pCantidad & "][pNumero_Reparacion=" & pNumero_Reparacion & "] - " & ex.ToString)
            Exit Function
        End Try
        '=====================================================================================        

        fnGrabarMovimientosDesechos = True

    End Function

    Public Function fnGrabarTest(pNSerie As String, pTierra As Boolean, pTierraMotivo As String, pFuga As Boolean, pFugaMotivo As String, pAislamiento As Boolean, pAislamientoMotivo As String, pRigidez As Boolean, pRigidezMotivo As String, pPotencia As Boolean, pPotenciaMotivo As String, pPerdidaAceite As Boolean, pPerdidaAceiteMotivo As String, pAluminioMal As Boolean, pAluminioMalMotivo As String, pCarenadoMotivo As String) As Boolean
        'DEVUELVE SI SE GRABO CORRECTAMENTE 
        Dim vSQL As String = ""

        fnGrabarTest = False

        Try

            '=====================================================================================
            'GRABAR [TESTER]
            '=====================================================================================
            vSQL = "INSERT INTO " & lsTablas(ITes).Tabla_Parseada & " (NSerie," &
                                                                     " Fecha_Test," &
                                                                     " Hora_Test," &
                                                                     " Operario," &
                                                                     " Tierra," &
                                                                     " TierraMotivo," &
                                                                     " Fuga," &
                                                                     " FugaMotivo," &
                                                                     " Aislamiento," &
                                                                     " AislamientoMotivo," &
                                                                     " Rigidez," &
                                                                     " RigidezMotivo," &
                                                                     " Potencia," &
                                                                     " PotenciaMotivo," &
                                                                     " PerdidaAceite," &
                                                                     " PerdidaAceiteMotivo," &
                                                                     " AluminioMal," &
                                                                     " AluminioMalMotivo," &
                                                                    " CarenadoMotivo)" &
                                                          " VALUES ('" & pNSerie & "'," &
                                                                    "'" & Now.ToString("yyyyMMdd") & "'," &
                                                                    "'" & Now.ToString("HH:mm") & "'," &
                                                                    "'" & vCodOper & "'," &
                                                                    "'" & pTierra & "'," &
                                                                    "'" & pTierraMotivo & "'," &
                                                                    "'" & pFuga & "'," &
                                                                    "'" & pFugaMotivo & "'," &
                                                                    "'" & pAislamiento & "'," &
                                                                    "'" & pAislamientoMotivo & "'," &
                                                                    "'" & pRigidez & "'," &
                                                                    "'" & pRigidezMotivo & "'," &
                                                                    "'" & pPotencia & "'," &
                                                                    "'" & pPotenciaMotivo & "'," &
                                                                    "'" & pPerdidaAceite & "'," &
                                                                    "'" & pPerdidaAceiteMotivo & "'," &
                                                                    "'" & pAluminioMal & "'," &
                                                                    "'" & pAluminioMalMotivo & "'," &
                                                                    "'" & pCarenadoMotivo & "')"
            If lsTablas(ITes).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(ITes), "modFabricacion", "[vSQL=" & vSQL & "]", False)
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", lsTablas(ITes).Tabla_Parseada & " grabada.", vCodOper, "[NSerie=" & pNSerie & "][Tierra=" & pTierra & "][Fuga=" & pFuga & "][Aislamiento=" & pAislamiento & "][Rigidez=" & pRigidez & "][Potencia=" & pPotencia & "][PerdidaAceite=" & pPerdidaAceite & "][CarenadoMotivo=" & pCarenadoMotivo & "]")
            End If
            '=====================================================================================        

            fnGrabarTest = True

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString, False)
        End Try

    End Function

    Public Function fnGrabarEmisor(pReferencia As String, pNumeroOF As String, pNSerie_Carenado As String, pOperarioAlu As String, pOperarioAli As String, pOperarioLle As String, pOperarioTes As String, Optional pNSerie As String = "") As String
        'SI SE GRABO CORRECTAMENTE: DEVUELVE EL Nº DE SERIE DEL EMISOR
        Dim vSQL As String = ""
        Dim vNSerie As String = pNSerie



        fnGrabarEmisor = ""



        '=====================================================================================
        'CREAR Nº DE SERIE DE EMISOR
        '=====================================================================================
        If vNSerie = "" Then
            Try
                vNSerie = fnCrearNSerieEmisor()
                If vNSerie = "" Then Exit Function
            Catch ex As Exception
                sbOnERROR("modFabricacion", ex.Message, "[Creando NSerie Emisor] - [vSQL=" & vSQL & "] - " & ex.ToString, False)
                Exit Function
            End Try
        End If
        '=====================================================================================



        '=====================================================================================
        'GRABAR [EMISORES]
        '=====================================================================================
        Try

            vSQL = "INSERT INTO " & lsTablas(iEmi).Tabla_Parseada & " (NSerie," &
                                                                     " Referencia," &
                                                                     " NSerie_Carenado," &
                                                                     " NumeroOF," &
                                                                     " Fecha_Fab," &
                                                                     " Hora_Fab," &
                                                                     " OperarioAlu," &
                                                                     " OperarioAli," &
                                                                     " OperarioLle," &
                                                                     " OperarioTes," &
                                                                     " OperarioEmb," &
                                                                     " NPedido," &
                                                                     " LPedido," &
                                                                     " NDocumento," &
                                                                     " LDocumento," &
                                                                     " OperarioExp," &
                                                                     " Palet," &
                                                                     " Rechazado," &
                                                                     " NumeroOF_Aluminio)" &
                                                          " VALUES ('" & vNSerie & "'," &
                                                                   "'" & pReferencia & "'," &
                                                                   "'" & pNSerie_Carenado & "'," &
                                                                   "'" & pNumeroOF & "'," &
                                                                    "'" & Now.ToString("yyyyMMdd") & "'," &
                                                                    "'" & Now.ToString("HH:mm") & "'," &
                                                                    "'" & pOperarioAlu & "'," &
                                                                    "'" & pOperarioAli & "'," &
                                                                    "'" & pOperarioLle & "'," &
                                                                    "'" & pOperarioTes & "'," &
                                                                    "''," & 'operario Embalaje
                                                                    "''," &
                                                                    "'0'," &
                                                                    "''," &
                                                                    "'0'," &
                                                                    "''," &
                                                                    "'0'," &
                                                                    "'False'," &
                                                                    "'')"
            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), "modFabricacion", "[vSQL=" & vSQL & "]", False)
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", "Registro de " & lsTablas(iEmi).Tabla_Parseada & " grabado.", vCodOper, "[Referencia=" & pReferencia & "][NumeroOF=" & pNumeroOF & "][NSerie=" & vNSerie & "][NSerie_Carenado=" & pNSerie_Carenado & "]")
            End If

            fnGrabarEmisor = vNSerie

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Grabando Emisor] - [vSQL=" & vSQL & "] - " & ex.ToString, False)
        End Try
        '=====================================================================================        

    End Function

    Public Function fnActualizarEmisor(pNSerie As String, pSET As String) As Boolean
        'pSET = Campo/s y valor/es a actualizar

        Dim vSQL As String = ""

        fnActualizarEmisor = False

        Try

            vSQL = "UPDATE " & lsTablas(iEmi).Tabla_Parseada & " SET " & pSET & " WHERE NSerie='" & pNSerie & "'"

            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), "modFabricacion", "[vSQL=" & vSQL & "]")
                Exit Function
            Else
                sbGrabarAccionUsuario("modFabricacion", lsTablas(iEmi).Tabla_Parseada & " Actualizado.", vCodOper, "[pNSerie=" & pNSerie & "][pSET=" & pSET & "]")
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Function
        End Try

        fnActualizarEmisor = True

    End Function


    Public Function fnGrabarEmbalaje(pTagAluminio As String, pRefEmisor As String, pNSerie_Emisor As String, pNumeroOF As String, pAñoOF As String) As Boolean
        'DEVUELVE 'TRUE' SI SE GRABA CORRECTAMENTE
        Dim vReferencia As String = "" 'referencia fabricada (para actualizar el PMC)



        fnGrabarEmbalaje = False



        sbMostrarMensaje(eTipoMensaje.Info, True, "Grabando embalaje...", False, Color.Green)



        '=====================================================================
        'GRABAR MOVIMIENTOS DE FABRICACION
        '=====================================================================
        Try
            '---- MOVIMIENTO DE ENTRADA DEL EMISOR FABRICADO -------------
            If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada, pRefEmisor, 1, pNumeroOF) = False Then
                Exit Function
            End If
            '-------------------------------------------------------------

            '---- MOVIMIENTOS DE SALIDA DEL ESCANDALLO_OF  -----------------------------
            Dim vSQL As String = "select referencia,cantidadUnidad from [" & vCodEmpre & pAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] where numeroOF='" & pNumeroOF & "'"
            fnAbreTablaAux(iAux1, iEOF, "modFabricacion")

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida, lsTablas(iAux1).Lector("referencia"), lsTablas(iAux1).Lector("cantidadUnidad"), pNumeroOF)
                    Loop
                End If

            Catch ex As Exception
                If IsNothing(lsTablas(iAux1).Lector) = False Then lsTablas(iAux1).Lector_Cerrar()

                sbOnERROR("modFabricacion", ex.Message, "[Grabando movimientos de salida del escandallo] - [vSQL=" & vSQL & "]", False)
                sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar movimientos de escandallo.", True, Color.Red)
                Exit Function
            End Try

            If IsNothing(lsTablas(iAux1).Lector) = False Then lsTablas(iAux1).Lector_Cerrar()
            '-------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Grabando movimientos de fabricacion] - " & ex.ToString, False)
            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar movimientos de fabricación.", True, Color.Red)
            Exit Function
        End Try
        '=====================================================================



        '=====================================================================
        'ACTUALIZAR "Cantidad fabricada" y "Estado" en [CABECERA_OF]                
        '=====================================================================
        If fnActualizarCabeceraOF(pNumeroOF, pAñoOF, "Fabricadas=Fabricadas+1, Estado=CASE WHEN Fabricadas+1>=Cantidad THEN '" & strEstadosFabricacion_Codigos.Terminado & "' ELSE '" & strEstadosFabricacion_Codigos.EnCurso & "' END") = False Then
            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al actualizar orden de fabricación.", True, Color.Red)
            Exit Function
        End If
        '=====================================================================



        '===================================================================== 'D1-164
        'ACTUALIZAR PMC DEL ARTICULO
        '=====================================================================
        Dim vCostoOF As Double = 0
        Try
            vCostoOF = fnCostoOF(pNumeroOF, pAñoOF)
            sbActualiza_Precio_Medio_Costo(pRefEmisor, 1, vCostoOF, 0, 0, vCostoOF)
        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Actualizando PMC][NumeroOF=" & pNumeroOF & "][RefEmisor=" & pRefEmisor & "][CostoOF=" & vCostoOF & "] - " & ex.ToString, False)
        End Try
        '=====================================================================



        '=====================================================================
        'GRABAR EN EMISOR EL OPERARIO DE EMBALAJE
        '=====================================================================
        If fnActualizarEmisor(pNSerie_Emisor, "OperarioEmb='" & vCodOper & "'") = False Then
            sbGrabarSicoLog("modFabricacion", "Error al grabar OperarioEmb en EMISORES.", "[pNSerie_Emisor=" & pNSerie_Emisor & "][vCodOper=" & vCodOper & "]")
        End If
        '=====================================================================



        '===============================================================================================
        'SI ES UN PEDIDO DE CLIENTE
        'ACTUALIZAR "ESTADO=EXPEDICION" EN LINEA DEL PEDIDO (SOLO SI [CABECERA_OF] ESTA TERMINADA)
        '===============================================================================================
        '### (NO SE CONTROLA EL PEDIDO EN FABRICACION) ####################### (25/11/2019)
        'If pNumeroOF.Substring(0, 1) = strTiposOF.Cliente Then
        '    If pNumeroOF.Length <> 16 Then
        '        sbGrabarSicoLog("modFabricacion", "NumeroOF con longitud no valida.", "[NTag=" & pTagAluminio & "][RefEmisor=" & pRefEmisor & "][NumeroOF=" & pNumeroOF & "]")
        '        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al actualizar pedido de cliente.", True, Color.Red)
        '        Exit Function
        '    End If

        '    'COMPROBAR SI [CABECERA_OF] ESTA TERMINADA
        '    Dim vEstadoOF As String = lsTablas(iCOF).Leer_Registro_Libre(vCodEmpre & pAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla), "Estado", "NumeroOF='" & pNumeroOF & "'")

        '    If vEstadoOF = strEstadosFabricacion_Codigos.Terminado Then
        '        '---- Descomponer el NumeroOF ----
        '        Dim vAñoPed As String = "20" & pNumeroOF.Substring(1, 2) 'año del pedido
        '        Dim vSeriePed As String = pNumeroOF.Substring(3, 3) 'serie del pedido
        '        Dim vNumeroPed As String = pNumeroOF.Substring(6, 6) 'numero del pedido
        '        Dim vLineaPed As String = pNumeroOF.Substring(12, 4) 'linea del pedido
        '        '---------------------------------

        '        If fnActualizarLineaPedidoCliente(vAñoPed, vSeriePed, vNumeroPed, vLineaPed, eEstadoPedidosClientes.Expedicion) = "-1" Then
        '            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al actualizar estado de pedido.", True, Color.Red)
        '            Exit Function
        '        End If
        '    End If
        'End If
        '#####################################################################
        '============================================================================================



        '=========================================================================================
        'ELIMINAR EL TAG DE [IDENTIFICACION_ALUMINIO]
        '=========================================================================================
        Try
            vSQL = "delete from " & lsTablas(iIDAlu).Tabla_Parseada & " where nTag='" & pTagAluminio & "'"
            If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iIDAlu), "modFabricacion", "[NTag=" & pTagAluminio & "]")
                Exit Function
            End If
        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Eliminando tag de Identificacion Aluminio] - [NTag=" & pTagAluminio & "]", False)
            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al eliminar tag de aluminio.", True, Color.Red)
            Exit Function
        End Try
        '=========================================================================================



        '=====================================================================
        'IMPRIMIR ETIQUETA
        '=====================================================================
        Try

            If vConfig.ImpresionRFID = True Then
                '=========================================================================================
                'IMPRIMIR ETIQUETA RFID EMISOR
                '=========================================================================================
                '---- leer datos de la referencia ----
                '(para imprimir etiqueta emisor)
                Dim vRegArt As DataRow
                Dim vSQL As String = "select descripcion,vatios,voltaje,CodBarras FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia='" & pRefEmisor & "'"
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                If IsNothing(vRegArt) = True Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "No se ha encontrado la referencia del emisor '" & pRefEmisor & "'.", True, Color.Red)
                    rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160                    
                End If
                '-------------------------------------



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

                ' Eduardo 23/09/2021
                ' Para sacar Letras que van cuando sean adicionales u opcionales en vez de la A y la O
                Dim vSQL_TxtEtiAdicionales As String = ""
                Dim vSQL_TxtEtiOpcionales As String = ""
                Dim vSQL_TxtEtiAdicionales2 As String = "" 'D1-245
                Dim vSQL_TxtEtiOpcionales2 As String = "" 'D1-245
                ' ********************

                '---- D1-215 ----------------------------------------------------- Se quita porque no es necesario leer año anterior al pasar por parametro el AñoOF 
                'For a As Short = vAnoCurso - 1 To vAnoCurso
                '    vTablaEscandalloOF = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
                '    vSQL_Adicionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof) as Adicionales"
                '    vSQL_Opcionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof) as Opcionales"

                '    If fnExisteTabla(vTablaEscandalloOF) = True Then
                '        vSQL = "SELECT " & vSQL_Adicionales & "," & vSQL_Opcionales & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & pNSerie_Emisor & "'"
                '        vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                '        If IsNothing(vReg) = False Then
                '            If vReg("Adicionales") > 0 Then vValorOA = vValorOA & "[A]" 'triangulo
                '            If vReg("Opcionales") > 0 Then vValorOA = vValorOA & "[O]" 'circulo
                '            If vReg("Adicionales") > 0 Or vReg("opcionales") > 0 Then Exit For
                '        End If
                '    End If
                'Next

                vTablaEscandalloOF = "[" & vCodEmpre & pAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
                vSQL_Adicionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof) as Adicionales"
                vSQL_Opcionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof) as Opcionales"

                ' Eduardo 23/09/2021
                'vSQL_TxtEtiAdicionales = "(select TextoEti_Adicionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=e.Referencia) as TxtAdicionales"
                'vSQL_TxtEtiOpcionales = "(select TextoEti_Opcionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=e.Referencia) as TxtOpcionales"

                ' Saco solo el primero
                vSQL_TxtEtiAdicionales = "isnull((select TextoEti_Adicionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=(Select Top 1 Referencia FROM " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof ORDER BY Referencia)),'') As TxtAdicionales"
                vSQL_TxtEtiOpcionales = "isnull((Select TextoEti_Opcionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=(Select Top 1 Referencia FROM " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof ORDER BY Referencia)),'') As TxtOpcionales"
                vSQL_TxtEtiAdicionales2 = "isnull((select TextoEti_Adicionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=(Select Top 1 Referencia FROM " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof ORDER BY Referencia DESC)),'') As TxtAdicionales2" 'D1-245
                vSQL_TxtEtiOpcionales2 = "isnull((Select TextoEti_Opcionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=(Select Top 1 Referencia FROM " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof ORDER BY Referencia DESC)),'') As TxtOpcionales2" 'D1-245
                '*****

                If fnExisteTabla(vTablaEscandalloOF) = True Then
                    'vSQL = "Select " & vSQL_Adicionales & "," & vSQL_Opcionales & "," & vSQL_TxtEtiAdicionales & "," & vSQL_TxtEtiOpcionales & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & pNSerie_Emisor & "'"  'D1-245
                    vSQL = "Select " & vSQL_Adicionales & "," & vSQL_Opcionales & "," & vSQL_TxtEtiAdicionales & "," & vSQL_TxtEtiOpcionales & "," & vSQL_TxtEtiAdicionales2 & "," & vSQL_TxtEtiOpcionales2 & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & pNSerie_Emisor & "'" 'D1-245
                    vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = False Then
                        ' Eduardo 23/09/2021
                        'If vReg("Adicionales") > 0 Then vValorOA = vValorOA & "[A]" 'triangulo
                        'If vReg("Opcionales") > 0 Then vValorOA = vValorOA & "[O]" 'circulo                        
                        If vReg("Adicionales") > 0 Then
                            If vReg("TxtAdicionales").ToString.Trim <> "" Then
                                vValorOA = vValorOA & "[" & vReg("TxtAdicionales") & "]"

                                If vReg("TxtAdicionales2").ToString.Trim <> vReg("TxtAdicionales").ToString.Trim Then 'segundo adicional 'D1-245
                                    vValorOA = vValorOA & "[" & vReg("TxtAdicionales2") & "]"
                                End If
                            Else
                                vValorOA = vValorOA & "[A]" 'triangulo
                            End If
                        End If

                        If vReg("Opcionales") > 0 Then
                            If vReg("TxtOpcionales").ToString.Trim <> "" Then
                                vValorOA = vValorOA & "[" & vReg("TxtOpcionales") & "]"
                                If vReg("TxtOpcionales2").ToString.Trim <> vReg("TxtOpcionales").ToString.Trim Then 'segundo opcional 'D1-245
                                    vValorOA = vValorOA & "[" & vReg("TxtOpcionales2") & "]"
                                End If
                            Else
                                vValorOA = vValorOA & "[O]" 'circulo                        
                            End If
                        End If
                        ' ***************
                    End If
                End If
                '---- D1-215 ----------------------------------------------------------------------------

                vReg = Nothing
                '----------------------------------------------------------------------------------------
                '================================================================================



                '=====================================================================
                'CREAR FICHERO "EMBALAJE.ZPL"
                '=====================================================================
                Try

                    If fnCrearEmisorZPL(pRefEmisor, vRegArt("descripcion"), pNSerie_Emisor, vRegArt("vatios"), vRegArt("voltaje"), vRegArt("CodBarras"), "EMBALAJE", False, True, vValorOA) = False Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica) 'D3-160                        
                    Else
                        sbImprimirEtiquetaRFID("EMBALAJE")
                    End If

                Catch ex As Exception
                    sbOnERROR("modFabricacion", ex.Message, "[Creando fichero '" & strTipoTag.Emisor & "E.zpl" & "'] - " & ex.ToString)
                End Try
                '=====================================================================

                vRegArt = Nothing
            Else
                sbImprimirEtiquetaEmbalaje(pNSerie_Emisor, pRefEmisor)
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Imprimiendo etiqueta] - [NTag=" & pTagAluminio & "]")
        End Try
        '=====================================================================

        fnGrabarEmbalaje = True

    End Function


    Public Function fnSQLCantidadPreparada(pNPedido As String, pAliasTabla As String) As String
        'DEVUELVE SENTENCIA SQL PARA OBTENER LA CANTIDAD PREPARADA DE cada linea de UN PEDIDO (EMISORES, PRODUCXTOS_COMERCIALES, CARENADOS)        
        '(Se suman los tres tipos, porque en la SQL no se sabe el tipo de linea que es)
        fnSQLCantidadPreparada = ""

        Try
            Dim vSQLEmisores As String = "(select count(NSERIE) FROM " & lsTablas(iEmi).Tabla_Parseada & " where NPedido='" & pNPedido & "' and LPedido=" & pAliasTabla & ".Linea AND NDocumento='')" 'EMISORES PREPARADOS
            Dim vSQLPComer As String = "(select count(NSERIE) FROM " & lsTablas(iPCo).Tabla_Parseada & " where NPedido='" & pNPedido & "' and LPedido=" & pAliasTabla & ".Linea AND NDocumento='')" 'P.COMERCXIALES PREPARADOS
            Dim vSQLCarenados As String = "(select count(NSERIE) FROM " & lsTablas(iCar).Tabla_Parseada & " where NPedido='" & pNPedido & "' and LPedido=" & pAliasTabla & ".Linea AND NDocumento='')" 'carenados preparados

            fnSQLCantidadPreparada = "(" & vSQLEmisores & " + " & vSQLPComer & " + " & vSQLCarenados & ")"

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[pNPedido=" & pNPedido & "][pAliasTabla=" & pAliasTabla & "] - " & ex.ToString)
        End Try

    End Function


    Public Function fnSQL_ExentoExpedicion(pReferencia As String) As String
        'DEVUELVE SENTENCIA SQL PARA OBTENER SI LA REFERENCIA ESTA EXENTA DE EXPEDICION
        '(Si se pasa referencia por parametro: pasarla entre 'XX')
        '(Si se pasa con alias pasar sin comillas: a.referencia)

        fnSQL_ExentoExpedicion = ""

        Try

            fnSQL_ExentoExpedicion = "isnull((select ExentoExpedicion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=" & pReferencia & "),'True')"

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[pReferencia=" & pReferencia & "] - " & ex.ToString)
        End Try

    End Function

#End Region



#Region "IMPRESION DE ETIQUETAS RFID"

    Public Sub sbImprimirEtiquetaRFID(pTipo As String)
        'pTipo = (Uno de los valores de strTipoTag)

        sbMostrarMensaje(eTipoMensaje.Info, True, "Imprimiendo...", False, Color.Green)

        Threading.Thread.Sleep(2000)

        '=====================================================================
        'EJECUTAR ARCHIVO ".BAT"
        '=====================================================================
        Dim vMensaje As String = ""

        'sbGrabarAccionUsuario("modFabricacion", "P1", vCodOper, "[pTipo=" & pTipo & "]") 'D1-1741

        Try

            If IO.File.Exists(vDirectorio & "\" & pTipo & ".zpl") = True Then
                Dim vArchivoBAT As String = pTipo & ".bat"

                If IO.File.Exists(vDirectorio & "\" & vArchivoBAT) = False Then
                    vMensaje = "No se ha encontrado el archivo '" & vDirectorio & "\" & vArchivoBAT & "'"
                    sbGrabarSicoLog("modFabricacion", vMensaje)
                    MsgBox(vMensaje, vbCritical)
                    sbMostrarMensaje(eTipoMensaje.Info, False)
                    Exit Sub
                Else
                    'sbGrabarAccionUsuario("modFabricacion", "BAT a ejecutar", vCodOper, "[vDirectorio=" & vDirectorio & "\" & vArchivoBAT & "]") 'D1-1741

                    Dim Proceso As New System.Diagnostics.Process
                    Proceso.StartInfo.FileName = vDirectorio & "\" & vArchivoBAT
                    Proceso.StartInfo.WindowStyle = ProcessWindowStyle.Hidden
                    Proceso.StartInfo.UseShellExecute = False

                    'Dim vShell As MsgBoxResult = MsgBox("¿UseShellExecute?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) 'D1-1741
                    'If vShell = MsgBoxResult.No Then
                    '    Proceso.StartInfo.UseShellExecute = False
                    'Else
                    '    Proceso.StartInfo.UseShellExecute = True
                    'End If

                    'Dim vAdmin As MsgBoxResult = MsgBox("¿Administrador?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) 'D1-1741
                    'If vAdmin = MsgBoxResult.Yes Then
                    '    Proceso.StartInfo.Verb = "runas" 'D1-1741
                    'Else
                    '    Proceso.StartInfo.Verb = "" 'D1-1741
                    'End If

                    'sbGrabarAccionUsuario("modFabricacion", "Orden preparada para enviar a impresora", vCodOper, "[UseShellExecute=" & Proceso.StartInfo.UseShellExecute & "][Admin=" & Proceso.StartInfo.Verb & "][vDirectorio=" & vDirectorio & "\" & vArchivoBAT & "]") 'D1-1741

                    Proceso.Start()

                    Proceso.WaitForExit()

                    ''---- 'D1-1741 ------
                    'Dim vErr As String = ""
                    'vErr = Proceso.StandardError.ReadToEnd
                    'If vErr <> "" Or String.IsNullOrEmpty(vErr) = False Then
                    '    MsgBox("Error al ejecutar:" & vbCrLf & "'" & Proceso.StartInfo.FileName & "'" & vbCrLf & vbCrLf & vErr, MsgBoxStyle.Critical)
                    'End If
                    ''--------------------

                    Proceso.Dispose()

                    'sbGrabarAccionUsuario("modFabricacion", "Orden enviada a impresora", vCodOper, "[UseShellExecute=" & vShell & "][Admin=" & vAdmin & "][vDirectorio=" & vDirectorio & "\" & vArchivoBAT & "]") 'D1-1741
                End If
            Else
                vMensaje = "No se ha encontrado el archivo '" & vDirectorio & "\" & pTipo & ".zpl" & "'"
                sbGrabarSicoLog("modFabricacion", vMensaje)
                MsgBox(vMensaje, vbCritical)
                sbMostrarMensaje(eTipoMensaje.Info, False)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, "[Ejecutar fichero '" & pTipo & ".bat" & "'] - " & ex.ToString)
        End Try
        '=====================================================================

        sbMostrarMensaje(eTipoMensaje.Info, False)

    End Sub

    Public Function fnCrearCarenadoZPL(pReferencia As String, pDescripcion As String, pNSerie As String, Optional pNombreArchivo As String = strTipoTag.Carenado, Optional pAñadir As Boolean = False) As Boolean
        'DEVUELVE 'TRUE' SI SE GENERO CORRECTAMENTE

        'FRHCAASSDDD0000
        '    FRHC = Caracteres fijos (convertidos a hexadecimal).
        '    AA   = Año
        '    SS   = Semana del año
        '    DDD  = Dia del año
        '    0000 = Contador

        fnCrearCarenadoZPL = False

        Try
            fnCrearNSerieProductoComercial()
            '=====================================================================
            'COMPROBAR Nº DE SERIE
            '=====================================================================
            If pNSerie.Length < strTipoTag.Carenado.Length Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "NO SE PUEDE IMPRIMIR LA ETIQUETA." & vbCrLf & "Nº DE SERIE NO VALIDO.", True, Color.Red)
                Exit Function
            End If

            If pNSerie.Substring(0, strTipoTag.Carenado.Length) <> strTipoTag.Carenado Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "NO SE PUEDE IMPRIMIR LA ETIQUETA." & vbCrLf & "Nº DE SERIE NO VALIDO.", True, Color.Red)
                Exit Function
            End If
            '=====================================================================



            Dim vCadenaRFID As String = fnPasar_A_Hexadecimal(pNSerie.Substring(0, strTipoTag.Carenado.Length)) & pNSerie.Substring(strTipoTag.Carenado.Length)



            '===========================================================================
            'LEER CONFIGURACIONES DE ETIQUETA
            '===========================================================================
            Dim vReferencia_XY As String = fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.Referencia_XY)
            Dim vReferencia_Size As Double = SDbl(fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.Referencia_Size))
            Dim vDescripcion_XY As String = fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.Descripcion_XY)
            Dim vDescripcion_Size As Double = SDbl(fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.Descripcion_Size))
            Dim vNSerie_XY As String = fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.NSerie_XY)
            Dim vNSerie_Size As Double = SDbl(fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.NSerie_Size))

            Dim vCodBarras_XY = fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.CodBarras_XY)
            Dim vCodBarras_Alto = SDbl(fnConfigEtiquetaCarenado(False, eConfigEtiquetaCarenado.CodBarras_Alto))
            '===========================================================================



            '===========================================================================
            'Escribir el mensaje en el fichero
            '===========================================================================
            Dim vFic As String = vDirectorio & "\" & pNombreArchivo & ".zpl"
            Dim vSW As New System.IO.StreamWriter(vFic, pAñadir)

            vSW.WriteLine("^XA") 'inicio de formato de etiqueta
            vSW.WriteLine("^FO40,20^IME:LOGOP.GRF^FS") 'IMPRESION DE LOGOTIPOS            
            vSW.WriteLine("^RS" & vConfigRFID.TipoTag)
            vSW.WriteLine("^FO" & vReferencia_XY & "^A0N," & vReferencia_Size & "^FD" & pReferencia & "^FS")
            vSW.WriteLine("^FO" & vDescripcion_XY & "^A0N," & vDescripcion_Size & "^FD" & pDescripcion & "^FS")
            vSW.WriteLine("^FO" & vNSerie_XY & "^A0N," & vNSerie_Size & "^FDS/N: " & pNSerie & "^FS")

            If (vConfig.GrabarRFID_EtiquetaCarenado) Then
                vSW.WriteLine("^RFW,H")
                vSW.WriteLine("^FD" & vCadenaRFID)
            End If

            vSW.WriteLine("^FS")

            '---- IMPRIMIR CODIGO DE BARRAS (CODE128) ---------------- D1-246
            vSW.WriteLine($"^FO{vCodBarras_XY}") 'Posición XY
            vSW.WriteLine($"^BCN,{vCodBarras_Alto},N,N,N") '[BCN: Requiere que se imprima un código de barras Code 128 sin rotación], [Alto barras], [N: Imprimir codigo], [N: Debajo del Cod.Barras], [N: Sin UCC digito control]
            vSW.WriteLine($"^FD{pNSerie}^FS")
            '---------------------------------------------------------

            vSW.WriteLine("^XZ") 'fin de formato de etiqueta

            vSW.Close()
            vSW = Nothing
            '===========================================================================

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, ex.ToString)
            Exit Function
        End Try

        fnCrearCarenadoZPL = True

    End Function

    Public Function fnCrearPComercialZPL(pAñadir As Boolean, pReferencia As String, pDescripcion As String, pNSerie As String, Optional pNombreArchivo As String = strTipoTag.Carenado) As Boolean
        'DEVUELVE 'TRUE' SI SE GENERO CORRECTAMENTE

        'FRHCAASSDDD0000
        '    FRHC = Caracteres fijos (convertidos a hexadecimal).
        '    AA   = Año
        '    DDD  = Dia del año
        '    0000 = Contador

        fnCrearPComercialZPL = False

        Try

            '=====================================================================
            'COMPROBAR Nº DE SERIE
            '=====================================================================
            If pNSerie.Length < strTipoTag.PComercial.Length Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "NO SE PUEDE IMPRIMIR LA ETIQUETA." & vbCrLf & "Nº DE SERIE NO VALIDO.", True, Color.Red)
                Exit Function
            End If

            If pNSerie.Substring(0, strTipoTag.PComercial.Length) <> strTipoTag.PComercial Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "NO SE PUEDE IMPRIMIR LA ETIQUETA." & vbCrLf & "Nº DE SERIE NO VALIDO.", True, Color.Red)
                Exit Function
            End If
            '=====================================================================



            Dim vCadenaRFID As String = fnPasar_A_Hexadecimal(pNSerie.Substring(0, strTipoTag.PComercial.Length)) & pNSerie.Substring(strTipoTag.PComercial.Length)



            '===========================================================================
            'LEER CONFIGURACIONES DE ETIQUETA
            '===========================================================================
            Dim vReferencia_XY As String = fnConfigEtiquetaPComercial(False, eConfigEtiquetaPComercial.Referencia_XY)
            Dim vReferencia_Size As Double = SDbl(fnConfigEtiquetaPComercial(False, eConfigEtiquetaPComercial.Referencia_Size))
            Dim vDescripcion_XY As String = fnConfigEtiquetaPComercial(False, eConfigEtiquetaPComercial.Descripcion_XY)
            Dim vDescripcion_Size As Double = SDbl(fnConfigEtiquetaPComercial(False, eConfigEtiquetaPComercial.Descripcion_Size))
            Dim vNSerie_XY As String = fnConfigEtiquetaPComercial(False, eConfigEtiquetaPComercial.NSerie_XY)
            Dim vNSerie_Size As Double = SDbl(fnConfigEtiquetaPComercial(False, eConfigEtiquetaPComercial.NSerie_Size))
            '===========================================================================



            '===========================================================================
            'Escribir el mensaje en el fichero
            '===========================================================================
            Dim vFic As String = vDirectorio & "\" & pNombreArchivo & ".zpl"
            Dim vSW As New System.IO.StreamWriter(vFic, pAñadir)

            vSW.WriteLine("^XA") 'inicio de formato de etiqueta
            vSW.WriteLine("^FO40,20^IME:LOGOP.GRF^FS") 'IMPRESION DE LOGOTIPOS
            vSW.WriteLine("^RS" & vConfigRFID.TipoTag)
            vSW.WriteLine("^FO" & vReferencia_XY & "^A0N," & vReferencia_Size & "^FD" & pReferencia & "^FS")
            vSW.WriteLine("^FO" & vDescripcion_XY & "^A0N," & vDescripcion_Size & "^FD" & pDescripcion & "^FS")
            vSW.WriteLine("^FO" & vNSerie_XY & "^A0N," & vNSerie_Size & "^FDS/N: " & pNSerie & "^FS")

            If (vConfig.GrabarRFID_EtiquetaPcomercial) Then
                vSW.WriteLine("^RFW,H")
                vSW.WriteLine("^FD" & vCadenaRFID)
            End If

            vSW.WriteLine("^FS")
            vSW.WriteLine("^XZ") 'fin de formato de etiqueta

            vSW.Close()
            vSW = Nothing
            '===========================================================================

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, ex.ToString)
            Exit Function
        End Try

        fnCrearPComercialZPL = True

    End Function


    Public Function fnCrearEmisorZPL(pReferencia As String, pDescripcion As String, pNSerie As String, pVatios As String, pVoltaje As String, pCodBarras As String, Optional pNombreArchivo As String = strTipoTag.Emisor, Optional pAñadir As Boolean = False, Optional pEmbalaje As Boolean = False, Optional pAdicionalOpcional As String = "") As Boolean
        'DEVUELVE 'TRUE' SI SE GENERO CORRECTAMENTE

        'FRHCAASSDDD0000
        '    FRHE = Caracteres fijos (convertidos a hexadecimal).
        '    AA   = Año
        '    SS   = Semana del año
        '    DDD  = Dia del año
        '    0000 = Contador

        fnCrearEmisorZPL = False

        Try

            '=====================================================================
            'COMPROBAR Nº DE SERIE
            '=====================================================================
            If pNSerie.Length < strTipoTag.Emisor.Length Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "NO SE PUEDE IMPRIMIR LA ETIQUETA." & vbCrLf & "Nº DE SERIE NO VALIDO.", True, Color.Red)
                Exit Function
            End If

            If pNSerie.Substring(0, strTipoTag.Emisor.Length) <> strTipoTag.Emisor Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "NO SE PUEDE IMPRIMIR LA ETIQUETA." & vbCrLf & "Nº DE SERIE NO VALIDO.", True, Color.Red)
                Exit Function
            End If
            '=====================================================================



            Dim vCadenaRFID As String = fnPasar_A_Hexadecimal(pNSerie.Substring(0, strTipoTag.Emisor.Length)) & pNSerie.Substring(strTipoTag.Emisor.Length)



            '===========================================================================
            'LEER CONFIGURACIONES DE ETIQUETA
            '===========================================================================
            Dim vReferencia_XY As String = ""
            Dim vReferencia_Size As Double = 20
            Dim vDescripcion_XY As String = ""
            Dim vDescripcion_Size As Double = 20
            Dim vNSerie_XY As String = ""
            Dim vNSerie_Size As Double = 20
            Dim vVatios_XY As String = ""
            Dim vVatios_Size As Double = 20
            Dim vVoltaje_XY As String = ""
            Dim vVoltaje_Size As Double = 20
            Dim vCodBarras_XY As String = ""
            Dim vCodBarras_Proporcion As Short = 2
            Dim vCodBarras_Ancho As Short = 50
            Dim vCodBarras_VerTexto As String = "S"
            Dim vAdicionalOpcional_XY As String = ""
            Dim vAdicionalOpcional_Size As Double = 0
            Dim vNCopias As Short = 1
            Dim vMadeInSpain_XY As String = ""
            Dim vMadeInSpain_Size As Double = 20

            If pEmbalaje = True Then
                vReferencia_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Referencia_XY)
                vReferencia_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Referencia_Size))
                vDescripcion_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Descripcion_XY)
                vDescripcion_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Descripcion_Size))
                vNSerie_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.NSerie_XY)
                vNSerie_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.NSerie_Size))
                vVatios_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Vatios_XY)
                vVatios_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Vatios_Size))
                vVoltaje_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Voltaje_XY)
                vVoltaje_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Voltaje_Size))
                vCodBarras_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.CodBarras_XY)
                vCodBarras_Proporcion = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.CodBarras_Proporcion))
                vCodBarras_Ancho = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.CodBarras_Ancho))
                vCodBarras_VerTexto = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.CodBarras_VerTexto)
                vAdicionalOpcional_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.ID_AdicionalOpcional_XY)
                vAdicionalOpcional_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.ID_AdicionalOpcional_Size))
                vNCopias = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.NCopias, "2"))
                vMadeInSpain_XY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.MadeInSpain_XY)
                vMadeInSpain_Size = SDbl(fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.MadeInSpain_Size))
            Else
                vReferencia_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Referencia_XY)
                vReferencia_Size = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Referencia_Size))
                vDescripcion_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Descripcion_XY)
                vDescripcion_Size = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Descripcion_Size))
                vNSerie_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.NSerie_XY)
                vNSerie_Size = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.NSerie_Size))
                vVatios_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Vatios_XY)
                vVatios_Size = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Vatios_Size))
                vVoltaje_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Voltaje_XY)
                vVoltaje_Size = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Voltaje_Size))
                vCodBarras_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.CodBarras_XY)
                vCodBarras_Proporcion = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.CodBarras_Proporcion))
                vCodBarras_Ancho = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.CodBarras_Ancho))
                vCodBarras_VerTexto = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.CodBarras_VerTexto)
                vMadeInSpain_XY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.MadeInSpain_XY)
                vMadeInSpain_Size = SDbl(fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.MadeInSpain_Size))
            End If
            '===========================================================================



            '===========================================================================
            'Escribir el mensaje en el fichero
            '===========================================================================
            Dim vFic As String = vDirectorio & "\" & pNombreArchivo & ".zpl"
            Dim vSW As New System.IO.StreamWriter(vFic, pAñadir)

            For c As Short = 1 To vNCopias
                vSW.WriteLine("^XA") 'inicio de formato de etiqueta
                vSW.WriteLine("^FO40,20^IME:LOGOP.GRF^FS") 'LOGOTIPO FARHO            
                vSW.WriteLine("^FO660,130^IME:BASURA.GRF^FS") 'LOGOTIPO BASURA

                If pEmbalaje = True Then
                    vSW.WriteLine("^FO580,160^IME:CE.GRF^FS") 'LOGOTIPO CE
                    vSW.WriteLine("^FO" & SDbl(vVatios_XY.Split(",")(0)) - 10 & "," & SDbl(vVatios_XY.Split(",")(1)) - 10 & "^GB260,35,2^FS") 'recuadro vatios
                    vSW.WriteLine("^FO" & SDbl(vReferencia_XY.Split(",")(0)) - 10 & "," & SDbl(vReferencia_XY.Split(",")(1)) - 10 & "^GB260,35,2^FS") 'recuadro referencia
                    'vSW.WriteLine("^FO400,20^A1N,20^FD" & pCodBarras & "^FS") 'texto cod.barras
                Else
                    vSW.WriteLine("^FO680,65^IME:CE.GRF^FS") 'LOGOTIPO CE
                    vSW.WriteLine("^FO245,40^A1N,20^FDAsturias +34 985 514 082^FS") 'texto Teléfono
                End If

                vSW.WriteLine("^RS" & vConfigRFID.TipoTag)
                vSW.WriteLine("^FO" & vReferencia_XY & "^A1N," & vReferencia_Size & "^FDRef: " & pReferencia & "^FS") 'referencia

                If SDbl(vDescripcion_Size) > 0 Then 'descripcion
                    vSW.WriteLine("^FO" & vDescripcion_XY & "^A0N," & vDescripcion_Size & "^FD" & pDescripcion & "^FS")
                End If

                vSW.WriteLine("^FO" & vNSerie_XY & "^A0N," & vNSerie_Size & "^FDS/N: " & pNSerie & "^FS")
                vSW.WriteLine("^FO" & vVatios_XY & "^A1N," & vVatios_Size & "^FDPot: " & pVatios & "W^FS")
                vSW.WriteLine("^FO" & vVoltaje_XY & "^A1N," & vVoltaje_Size & "^FD" & pVoltaje & "^FS")
                vSW.WriteLine("^FO" & vMadeInSpain_XY & "^A1N," & vMadeInSpain_Size & "^FDMade in Spain^FS") 'D1-249

                If pEmbalaje = True Then
                    vSW.WriteLine("^FO" & vAdicionalOpcional_XY & "^A0N," & vAdicionalOpcional_Size & "^FD" & pAdicionalOpcional & "^FS")
                End If

                If pEmbalaje Then
                    If (vConfig.GrabarRFID_EtiquetaEmbalaje) Then 'Comprobar si se graba el RFID en la etiqueta de Embalaje
                        vSW.WriteLine("^RFW,H")
                        vSW.WriteLine("^FD" & vCadenaRFID)
                    End If
                Else
                    If (vConfig.GrabarRFID_EtiquetaEmisor) Then 'Comprobar si se graba el RFID en la etiqueta del Emisor
                        vSW.WriteLine("^RFW,H")
                        vSW.WriteLine("^FD" & vCadenaRFID)
                    End If
                End If

                vSW.WriteLine("^FS")
                vSW.WriteLine("^FO" & vCodBarras_XY & "^BY" & vCodBarras_Proporcion) 'codBarras (BYx=Proporcion barras (Values: 1 to 10))
                vSW.WriteLine("^BEN," & vCodBarras_Ancho & "," & vCodBarras_VerTexto & ",N") 'codBarras (BYa,b,c,d) a=Orientacion (N=normal) / b=Ancho / c=muestra texto (S/N) / d=print interpretation line above code (S/N))            
                vSW.WriteLine("^FD" & pCodBarras & "^FS")

                vSW.WriteLine("^XZ") 'fin de formato de etiqueta
            Next

            vSW.Close()
            vSW = Nothing
            '===========================================================================

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, ex.ToString)
            Exit Function
        End Try

        fnCrearEmisorZPL = True

    End Function

    Public Function fnCrearAluminioZPL(pAñadir As Boolean, pNSerie As String, Optional pNombreArchivo As String = strTipoTag.Aluminio) As Boolean
        'DEVUELVE 'TRUE' SI SE GENERO CORRECTAMENTE
        'pAñadir = Indica si se crea archivo nuevo o se añade a existente
        'pNSerie = Nº de3 serie completo

        Dim vCadenaRFID As String = ""

        fnCrearAluminioZPL = False

        Try

            '===========================================================================
            'VERIFICAR Nº DE SERIE
            '===========================================================================
            If pNSerie.Length < 8 Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta." & vbCrLf & "Nº de serie incorrecto.", True, Color.Red)
                Exit Function
            End If
            '===========================================================================



            vCadenaRFID = fnPasar_A_Hexadecimal(strTipoTag.Aluminio) & pNSerie.Substring(strTipoTag.Aluminio.Length)



            '===========================================================================
            'LEER CONFIGURACIONES DE ETIQUETA
            '===========================================================================
            Dim vCodigo_XY As String = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Codigo_XY)
            Dim vCodigoInv_XY As String = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.CodigoInv_XY)
            Dim vCodigo_Size As Double = SDbl(fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Codigo_Size))
            Dim vDescripcion_XY As String = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Texto_XY)
            Dim vDescripcion_Size As Double = SDbl(fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Texto_Size))
            Dim vTexto As String = "FARHO - ALUMINIO"
            '===========================================================================



            '===========================================================================
            'Escribir el mensaje en el fichero
            '===========================================================================
            Dim vFic As String = vDirectorio & "\" & pNombreArchivo & ".zpl"
            Dim vSW As New System.IO.StreamWriter(vFic, pAñadir)

            vSW.WriteLine("^XA") 'inicio de formato de etiqueta

            '---- IMPRESION DE LOGOTIPOS --------------------------------------------
            'vSW.WriteLine("^FO50,0^IME:LOGOP.GRF^FS")
            'vSW.WriteLine("^FO600,0^IME:LOGOP.GRF^FS")  
            '------------------------------------------------------------------------

            vSW.WriteLine("^RS" & vConfigRFID.TipoTag)
            vSW.WriteLine("^FO50,0^IME:LOGOP.GRF^FS") 'IMPRESION DE LOGOTIPOS
            vSW.WriteLine("^FO" & vDescripcion_XY & "^A0N," & vDescripcion_Size & "^FD" & vTexto & "^FS") 'texto
            vSW.WriteLine("^FO" & vCodigo_XY & "^A0N," & vCodigo_Size & "^FD" & SDbl(pNSerie.Substring(strTipoTag.Aluminio.Length)) & "^FS") 'codigo
            'vSW.WriteLine("^FO400,25") 'xy de línea vertical
            vSW.WriteLine("^FO400," & (25 + SDbl(vDescripcion_XY.Split(",")(1))).ToString) 'xy de línea vertical (cojemos Y del texto y le sumamos 25
            'vSW.WriteLine("^GB0,200,20^FS") 'línea vertical (GB0,altura,ancho).
            vSW.WriteLine("^GB0," & (200 - SDbl(vDescripcion_XY.Split(",")(1))).ToString & ",20^FS") 'línea vertical (0, altura=le retamos la Y del texto, ancho).
            vSW.WriteLine("^FO" & vCodigoInv_XY & "^A0I," & vCodigo_Size & "^FD" & SDbl(pNSerie.Substring(strTipoTag.Aluminio.Length)) & "^FS") 'código invertido
            vSW.WriteLine("^RFW,H")
            vSW.WriteLine("^FD" & vCadenaRFID) 'codigo RFID
            vSW.WriteLine("^FS")
            vSW.WriteLine("^XZ") 'fin de formato de etiqueta

            vSW.Close()
            vSW = Nothing
            '===========================================================================

        Catch ex As Exception
            sbOnERROR("modFabricacion", ex.Message, ex.ToString)
            Exit Function
        End Try

        fnCrearAluminioZPL = True

    End Function

#End Region

End Module
