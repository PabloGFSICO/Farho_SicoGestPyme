Module modStock

    Public Function fnBuscaStockLotes(ByVal pReferencia As String, ByVal pLote As String) As String

        Dim vSQLLote As String = "Referencia=" & pReferencia & " and Lote=" & pLote

        fnBuscaStockLotes = ""

        Try
            fnBuscaStockLotes = "(" & fnSQLStockInicialLotes(vSQLLote) & "+" & fnSQLStockComprasLotes(vSQLLote) & "-" & fnSQLStockVentasLotes(vSQLLote) & ")"
        Catch ex As Exception
            sbOnERROR("modStockLotes", ex.ToString)
        End Try

    End Function


    'DEVUELVE EL STOCK DEL ALMACEN (SI NO SE PASA ALMACEN, DEVUELVE LA SUMA DE TODOS LOS ALMACENES)
    Public Function fnDameStock(pReferencia As String, Optional pAlmacen As String = "", Optional pIncluirDepositos As Boolean = True) As Double
        '**********************************************************************
        ' ESTA FUNCION TAMBIEN SE UTILIZA EN "ServicioFabricacionAluminio.exe"
        '**********************************************************************

        Dim vResultado As Double = 0
        Dim vFiltroAlmacen As String = IIf(pAlmacen = "", "", " And Almacen='" & pAlmacen & "'") 'Filtro almacen
        Dim vFiltroAlmacenDeposito As String = IIf(pAlmacen = "", "", " And AlmacenDeposito='" & pAlmacen & "'") 'Filtro almacen deposito
        Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, " and Origen='" & pAlmacen & "'", " and Destino='" & pAlmacen & "'", pIncluirDepositos, vFiltroAlmacenDeposito) & " as StockActual"
        Dim vSQL As String = "select referencia," & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " a where referencia='" & pReferencia & "' and actualizaalmacen='S'"

        fnDameStock = vResultado

        Try

            If IsNothing(lsTablas(iAuxStk)) = True Then
                fnAbreTablaAux(iAuxStk, IArAl, "modStock")
            End If

            If lsTablas(iAuxStk).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Abierta Then
                fnAbreTablaAux(iAuxStk, IArAl, "modStock")
            End If

            lsTablas(iAuxStk).Lector_Cargar(vSQL)

            If lsTablas(iAuxStk).Lector.Read = True Then
                vResultado = fnCalculoDecimales(lsTablas(iAuxStk).Lector("StockActual"), vDecimales.Unidades)
            End If

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

        lsTablas(iAuxStk).Lector_Cerrar()

        fnDameStock = vResultado

    End Function

    'DEVUELVE UN ARRAY CON EL STOCK DE CADA ALMACEN
    Public Function fnDameStockArray(pReferencia As String) As Array

        Dim vSQLStock As String = fnSQLStockActual(" and almacen=al.codigo", " and Origen=al.codigo", " and Destino=al.codigo", True, " AND AlmacenDeposito=al.codigo") & " as StockActual"
        Dim vSQL As String = "select al.codigo, a.referencia," & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " a, " & lsTablas(iAlm).Tabla_Parseada & " al where a.referencia='" & pReferencia & "' and a.actualizaalmacen='S' and al.actualiza='true' order by al.codigo DESC"
        Dim vResultado(0) As Double
        Dim vStock As Double = 0
        Dim i As Short = 0

        fnDameStockArray = vResultado

        Try

            If IsNothing(lsTablas(iAuxStk)) = True Then
                fnAbreTablaAux(iAuxStk, IArAl, "modStock")
            End If

            If lsTablas(iAuxStk).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Abierta Then
                fnAbreTablaAux(iAuxStk, IArAl, "modStock")
            End If

            lsTablas(iAuxStk).Lector_Cargar(vSQL)

            Do Until lsTablas(iAuxStk).Lector.Read = False
                '---- asignar tamaño al array -----------------------
                If i = 0 Then
                    i = 1
                    ReDim Preserve vResultado(lsTablas(iAuxStk).Lector("codigo"))
                End If
                '----------------------------------------------------
                vResultado(lsTablas(iAuxStk).Lector("codigo")) = fnCalculoDecimales(lsTablas(iAuxStk).Lector("StockActual"), vDecimales.Unidades)
            Loop

        Catch ex As Exception
            If lsTablas(iAuxStk).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Abierta Then
                MsgBox("Error al leer stock." & vbCrLf & "La conexión de la tabla auxiliar 'iAuxStk' esta cerrada.", MsgBoxStyle.Critical)
                Exit Function
            End If
            sbOnERROR("modStock", ex.ToString)
        End Try

        lsTablas(iAuxStk).Lector_Cerrar()

        fnDameStockArray = vResultado

    End Function

    Public Function fnDameStockInicial(pReferencia As String, Optional pAlmacen As String = "") As Double
        'Filtro almacen
        Dim vFiltroAlmacen As String = IIf(pAlmacen = "", "", " AND Almacen='" & pAlmacen & "'")
        'Stock Inicial
        Dim vSQLStockInicial As String = "(SELECT isnull(SUM(StockInicial),0) FROM " & lsTablas(IArAl).Tabla_Parseada & " WHERE referencia=a.referencia " & vFiltroAlmacen & ") As StockInicial"
        Dim vSQL As String = "select referencia," & vSQLStockInicial & " FROM " & lsTablas(iArt).Tabla_Parseada & " a where referencia='" & pReferencia & "'"

        fnDameStockInicial = 0

        lsTablas(iAuxStk).Lector_Cargar(vSQL)

        Try

            Do Until lsTablas(iAuxStk).Lector.Read = False
                fnDameStockInicial = fnCalculoDecimales(lsTablas(iAuxStk).Lector("StockInicial"), vDecimales.Unidades)
                Exit Do
            Loop

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

        lsTablas(iAuxStk).Lector_Cerrar()

    End Function

    Public Function fnSQLStockActual(pFiltroAlmacen As String, pFiltroOrigen As String, pFiltroDestino As String, pIncluirDepositos As Boolean, pFiltroAlmacenDepositos As String) As String
        'DEVUELVE LA CADENA PARA OBTENER EL STOCK ACTUAL
        '(pIncluirDepositos: Incluye las cantidades en almacenes deposito)
        '(pFiltroAlmacenDepositos: Filtra el almacen deposito por el valor indicado)

        'Stock inicial + Compras + Fabricacion + Traspasos - ventas - escandallo + EntradaDepositos

        Dim vSQLEntrada_Deposito As String = "(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " dp," & lsTablas(iAlm).Tabla_Parseada & " aldp WHERE aldp.actualiza='true' and dp.AlmacenDeposito=aldp.codigo and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and TipoDoc='S' and referencia=a.referencia AND a.ACTUALIZAALMACEN='S' and NReparacion='' " & pFiltroAlmacenDepositos & ")"

        fnSQLStockActual = ""

        Try

            'fnSQLStockActual = "(" & fnSQLStockInicial(pFiltroAlmacen) & "+" & fnSQLStockCompras(pFiltroAlmacen) & "+" & fnSQLMovimientosFabricacion(pFiltroAlmacen) & "+" & fnSQLStockTraspasos(pFiltroOrigen, pFiltroDestino) & "-" & fnSQLStockVentas(pFiltroAlmacen) & "-" & fnSQLStockEscandallo(pFiltroAlmacen) & "+" & fnSQLStockRecuentos(pFiltroAlmacen) & "+" & fnSQLMovimientosReparaciones(pFiltroAlmacen) & ")"
            fnSQLStockActual = fnSQLStockInicial(pFiltroAlmacen) & "+" & fnSQLStockCompras(pFiltroAlmacen) & "+" & fnSQLMovimientosFabricacion(pFiltroAlmacen) & "+" & fnSQLStockTraspasos(pFiltroOrigen, pFiltroDestino) & "-" & fnSQLStockVentas(pFiltroAlmacen) & "-" & fnSQLStockEscandallo(pFiltroAlmacen) & "+" & fnSQLStockRecuentos(pFiltroAlmacen) & "+" & fnSQLMovimientosReparaciones(pFiltroAlmacen)

            If pIncluirDepositos Then
                fnSQLStockActual = fnSQLStockActual & "+" & vSQLEntrada_Deposito
            End If

            fnSQLStockActual = "(" & fnSQLStockActual & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockCompras(pFiltroAlmacen As String) As String

        fnSQLStockCompras = ""

        Try
            fnSQLStockCompras = "((select ISNULL(sum(unidades),0) from " & lsTablas(iDRec).Tabla_Parseada & " dr1," & lsTablas(iAlm).Tabla_Parseada & " al6 WHERE al6.actualiza='true' and dr1.almacen=al6.codigo and FechaRecep>=" & vConfig.FechaIniEjercicio & " and FechaRecep<=" & vConfig.FechaFinEjercicio & " and (AnoPedido ='10' or AnoPedido ='30' or TipoDocu ='R') and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) from " & lsTablas(iDRec).Tabla_Parseada & " dr2," & lsTablas(iAlm).Tabla_Parseada & " al7 WHERE al7.actualiza='true' and dr2.almacen=al7.codigo and FechaRecep>=" & vConfig.FechaIniEjercicio & " and FechaRecep<=" & vConfig.FechaFinEjercicio & " and (AnoPedido ='20' or AnoPedido ='40') and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & "))"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLMovimientosFabricacion(pFiltroAlmacen As String) As String
        '(Entradas fabricacion=TipoMov 1) - (Salidas fabricacion=TipoMov 2)

        fnSQLMovimientosFabricacion = ""

        Try
            Dim vSQLEntradas As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iMFab).Tabla_Parseada & " WHERE TipoMov='" & eTiposMoviminetosFabricacion.Entrada & "' and Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            Dim vSQLSalidas As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iMFab).Tabla_Parseada & " WHERE TipoMov='" & eTiposMoviminetosFabricacion.Salida & "' and Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            Dim vSQLSalida_Rechazos As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iMFab).Tabla_Parseada & " WHERE TipoMov='" & eTiposMoviminetosFabricacion.Salida_Rechazo & "' and Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            Dim vSQLEntrada_Rechazos As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iMFab).Tabla_Parseada & " WHERE TipoMov='" & eTiposMoviminetosFabricacion.Entrada_Rechazo & "' and Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            'Dim vSQLSalida_Transformacion As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iMFab).Tabla_Parseada & " WHERE TipoMov='" & eTiposMoviminetosFabricacion.Salida_Transformacion & "' and Fecha>=" & vAnoCurso & "0101 and Fecha<=" & vAnoCurso & "1231 and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            Dim vSQLSalida_Transformacion As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iCabTrans).Tabla_Parseada & " WHERE Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            'Dim vSQLEntrada_Transformacion As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iMFab).Tabla_Parseada & " WHERE TipoMov='" & eTiposMoviminetosFabricacion.Entrada_Transformacion & "' and Fecha>=" & vAnoCurso & "0101 and Fecha<=" & vAnoCurso & "1231 and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"
            Dim vSQLEntrada_Transformacion As String = "(SELECT ISNULL(sum(CantNueva),0) FROM " & lsTablas(IDetTrans).Tabla_Parseada & " WHERE Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and refNueva=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")"

            '---- No tener en cuenta las devoluciones a proveedor que proceden de reparaciones (no se pueden descontar de stock, porque en reparaciones no hay entrada de stock) -------
            Dim vFiltro_IgnorarReparaciones As String = "(SubString([NumeroOF],1,1)='" & strTiposOF.Stock & "' or SubString([NumeroOF],1,1)='" & strTiposOF.Cliente & "' or NumeroOF='MANUAL' OR CHARINDEX('-',NumeroOF)=0)"
            Dim vSQLDevolucion_Proveedor As String = "(SELECT ISNULL(sum(Cantidad),0) FROM " & lsTablas(iDevPro).Tabla_Parseada & " WHERE Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' and " & vFiltro_IgnorarReparaciones & pFiltroAlmacen & ")"

            fnSQLMovimientosFabricacion = "(" & vSQLEntradas & " + " & vSQLEntrada_Rechazos & " + " & vSQLEntrada_Transformacion & " - " & vSQLSalidas & " - " & vSQLSalida_Rechazos & " - " & vSQLSalida_Transformacion & " - " & vSQLDevolucion_Proveedor & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnSQLMovimientosReparaciones(pFiltroAlmacen As String) As String

        fnSQLMovimientosReparaciones = ""

        Try
            Dim vSQLSalidas As String = "isnull((SELECT sum(cantidad) FROM " & lsTablas(iMRep).Tabla_Parseada & " WHERE Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & " GROUP BY Referencia,Almacen),0)"
            Dim vSQLEntradasReparacion As String = "isnull((select count(id) FROM " & lsTablas(iRep).Tabla_Parseada & " WHERE FechaFin>=" & vConfig.FechaIniEjercicio & " AND FechaFin<=" & vConfig.FechaFinEjercicio & " AND referencia=a.referencia AND a.actualizaAlmacen='S' AND Estado='" & eEstadoReparaciones.EnviadoAlmacen & "' " & pFiltroAlmacen & " GROUP BY Referencia,almacen),0)"
            'Solo se tienen en cuenta los movimientos de entrada por desecho. No se pueden descontar las salidas de desechos porque en reparaciones no se genera movimiento de entrada.
            Dim vSQLEntradasDesechos As String = "isnull((SELECT sum(cantidad) FROM " & lsTablas(iMDes).Tabla_Parseada & " WHERE Fecha>=" & vConfig.FechaIniEjercicio & " and Fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' AND TipoMov='" & eEstadoReparaciones.EnviadoAlmacen & "' " & pFiltroAlmacen & " GROUP BY Referencia,Almacen),0)"

            fnSQLMovimientosReparaciones = "(" & vSQLEntradasReparacion & "+" & vSQLEntradasDesechos & "-" & vSQLSalidas & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockEscandallo(pFiltroAlmacen As String) As String

        fnSQLStockEscandallo = ""

        Try
            fnSQLStockEscandallo = "((select ISNULL(sum(unidadesDesc),0) FROM " & lsTablas(iEVta).Tabla_Parseada & " ev1," & lsTablas(iAlm).Tabla_Parseada & " al4 WHERE al4.actualiza='true' and ev1.almacen=al4.codigo and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and RefEscandallo=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidadesDesc),0) FROM " & lsTablas(iEVta).Tabla_Parseada & " ev2," & lsTablas(iAlm).Tabla_Parseada & " al5 WHERE al5.actualiza='true' and ev2.almacen=al5.codigo and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and RefEscandallo=a.referencia and a.actualizaAlmacen='S' " & pFiltroAlmacen & "))"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockInicial(pFiltroAlmacen As String) As String

        fnSQLStockInicial = ""

        Try
            fnSQLStockInicial = "(SELECT isnull(SUM(StockInicial),0) FROM " & lsTablas(IArAl).Tabla_Parseada & " aral," & lsTablas(iAlm).Tabla_Parseada & " al1 WHERE al1.actualiza='true' and aral.almacen=al1.codigo and referencia=a.referencia and a.ActualizaAlmacen='S' " & pFiltroAlmacen & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockPendienteRecibir(Optional pReferencia As String = "") As String
        'DEVUELVE LA CADENA SQL PARA OBTENER EL STOCK PENDIENTE RECIBIR
        Dim vFiltroReferencia As String = IIf(pReferencia = "", "referencia=a.referencia", "referencia='" & pReferencia & "'")

        fnSQLStockPendienteRecibir = ""

        Try
            fnSQLStockPendienteRecibir = "ISNULL((SELECT isnull(SUM(unidades-uniRecep),0) FROM " & lsTablas(iDPPro).Tabla_Parseada & " WHERE " & vFiltroReferencia & " AND situacion='0' or situacion'3' GROUP BY Referencia),0)"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockTraspasos(pFiltroOrigen As String, pFiltroDestino As String) As String

        fnSQLStockTraspasos = ""

        Try
            fnSQLStockTraspasos = "((Select ISNULL(sum(unidades),0) FROM " & lsTablas(iTAl).Tabla_Parseada & " ta1," & lsTablas(iAlm).Tabla_Parseada & " al8 WHERE al8.actualiza='true' and ta1.destino=al8.codigo and fecha>=" & vConfig.FechaIniEjercicio & " And fecha<=" & vConfig.FechaFinEjercicio & " And referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroDestino & ")-(select ISNULL(sum(unidades),0) FROM " & lsTablas(iTAl).Tabla_Parseada & " ta2," & lsTablas(iAlm).Tabla_Parseada & " al9 WHERE al9.actualiza='true' and ta2.origen=al9.codigo and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and referencia=a.referencia and a.actualizaAlmacen='S' " & pFiltroOrigen & "))"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockVentas(pFiltroAlmacen As String) As String
        'DELVUELVE = (VENTAS+DEPOSITOS) - ABONOS - EntradasDeposito
        Dim vSQLVentas As String = ""
        Dim vSQLAbonos As String = ""
        Dim vSQLEntrada_Deposito As String = ""
        Dim vFiltroAlmacenDeposito As String = IIf(pFiltroAlmacen = "", "", " AND AlmacenDeposito=al.codigo")

        fnSQLStockVentas = ""

        Try

            'fnSQLStockVentas = "((Select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d2," & lsTablas(iAlm).Tabla_Parseada & " al2 WHERE al2.actualiza='true' and d2.almacen=al2.codigo and fecha>=" & vAnoCurso & "0101 And fecha<=" & vAnoCurso & "1231 And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and referencia=a.referencia and Escandallo='FALSE' and a.ActualizaAlmacen='S' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d3," & lsTablas(iAlm).Tabla_Parseada & " al3 WHERE al3.actualiza='true' and d3.almacen=al3.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vAnoCurso & "1231 and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and referencia=a.referencia AND ESCANDALLO='FALSE' AND a.ACTUALIZAALMACEN='S' " & pFiltroAlmacen & "))"
            'se quita comprobación de Escandallo='False'

            '-- D1-174 ----
            'fnSQLStockVentas = "((Select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d2," & lsTablas(iAlm).Tabla_Parseada & " al2 WHERE al2.actualiza='true' and d2.almacen=al2.codigo and fecha>=" & vAnoCurso & "0101 And fecha<=" & vAnoCurso & "1231 And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and referencia=a.referencia and a.ActualizaAlmacen='S' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d3," & lsTablas(iAlm).Tabla_Parseada & " al3 WHERE al3.actualiza='true' and d3.almacen=al3.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vAnoCurso & "1231 and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and referencia=a.referencia AND a.ACTUALIZAALMACEN='S' " & pFiltroAlmacen & "))"

            vSQLVentas = "(Select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d2," & lsTablas(iAlm).Tabla_Parseada & " al2 WHERE al2.actualiza='true' and d2.almacen=al2.codigo and fecha>=" & vConfig.FechaIniEjercicio & " And fecha<=" & vConfig.FechaFinEjercicio & " And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T' or TipoDoc='S') and referencia=a.referencia and a.ActualizaAlmacen='S' and NReparacion='' " & pFiltroAlmacen & ")"
            vSQLAbonos = "(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d3," & lsTablas(iAlm).Tabla_Parseada & " al3 WHERE al3.actualiza='true' and d3.almacen=al3.codigo and fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and referencia=a.referencia AND a.ACTUALIZAALMACEN='S' and NReparacion='' " & pFiltroAlmacen & ")"

            'vSQLEntrada_Deposito = "(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " dp," & lsTablas(iAlm).Tabla_Parseada & " aldp WHERE aldp.actualiza='true' and dp.AlmacenDeposito=aldp.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vAnoCurso & "1231 and TipoDoc='S' and referencia=a.referencia AND a.ACTUALIZAALMACEN='S' and NReparacion=''" & vFiltroAlmacenDeposito & ")"

            fnSQLStockVentas = "(" & vSQLVentas & "-" & vSQLAbonos & ")"

            'fnSQLStockVentas = "(" & vSQLVentas & "-" & vSQLAbonos & "-" & vSQLEntrada_Deposito & ")"
            '---------------------
        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockRecuentos(pFiltroAlmacen As String) As String
        ' Mod Recuentos
        fnSQLStockRecuentos = ""

        Try
            fnSQLStockRecuentos = "((Select ISNULL(sum(unidadesAjuste),0) from " & lsTablas(iRecu).Tabla_Parseada & " re," & lsTablas(iAlm).Tabla_Parseada & " al6 WHERE al6.actualiza='true' and re.almacen=al6.codigo and FechaRecuentoOriginal>=" & vConfig.FechaIniEjercicio & " and FechaRecuentoOriginal<=" & vConfig.FechaFinEjercicio & " and Movimiento ='10'  and referencia=a.referencia " & pFiltroAlmacen & ")-(select ISNULL(sum(unidadesAjuste),0) from " & lsTablas(iRecu).Tabla_Parseada & " re2," & lsTablas(iAlm).Tabla_Parseada & " al7 WHERE al7.actualiza='true' and re2.almacen=al7.codigo and FechaRecuentoOriginal>=" & vConfig.FechaIniEjercicio & " and FechaRecuentoOriginal<=" & vConfig.FechaFinEjercicio & " and Movimiento ='20' and referencia=a.referencia " & pFiltroAlmacen & "))"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnPendienteRecibir(pReferencia As String) As Double
        Dim vReg As DataRow
        'Dim vSQL As String = "SELECT referencia, SUM(unidades-uniRecep) as Unidades FROM " & lsTablas(iDPPro).Tabla_Parseada & " WHERE referencia='" & pReferencia & "' AND situacion='0' GROUP BY Referencia"
        Dim vSQL As String = "select " & fnSQLStockPendienteRecibir(pReferencia) & " as unidades"

        fnPendienteRecibir = 0

        Try

            vReg = lsTablas(iDPPro).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnPendienteRecibir = vReg("Unidades")
            End If

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Public Function fnSQLStockPendienteServir(Optional pReferencia As String = "") As String
        'DEVUELVE LA CADENA SQL PARA OBTENER EL STOCK PENDIENTE SERVIR
        Dim vFiltroReferencia As String = IIf(pReferencia = "", "referencia=a.referencia", "referencia='" & pReferencia & "'")

        fnSQLStockPendienteServir = ""

        Try
            '---- D1-174 ---------
            'fnSQLStockPendienteServir = "(SELECT isnull(SUM(unidades),0) as Unidades FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE " & vFiltroReferencia & " AND (situacion='" & eEstadoPedidosClientes.Pendiente & "' or situacion='" & eEstadoPedidosClientes.Fabricacion & "' or situacion='" & eEstadoPedidosClientes.Fabricando & "' or situacion='" & eEstadoPedidosClientes.Expedicion & "' or situacion='" & eEstadoPedidosClientes.Preparado & "') GROUP BY referencia)"

            '---- D3-246 ---------------
            'fnSQLStockPendienteServir = "(SELECT isnull(SUM(unidades),0) as Unidades FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE " & vFiltroReferencia & " AND NReparacion='' AND (situacion='" & eEstadoPedidosClientes.Pendiente & "' or situacion='" & eEstadoPedidosClientes.Fabricacion & "' or situacion='" & eEstadoPedidosClientes.Fabricando & "' or situacion='" & eEstadoPedidosClientes.Expedicion & "' or situacion='" & eEstadoPedidosClientes.Preparado & "') GROUP BY referencia)"
            fnSQLStockPendienteServir = "(SELECT isnull(SUM(unidades-UniEntre),0) as Unidades FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE " & vFiltroReferencia & " AND NReparacion='' AND (situacion='" & eEstadoPedidosClientes.Pendiente & "' or situacion='" & eEstadoPedidosClientes.Fabricacion & "' or situacion='" & eEstadoPedidosClientes.Fabricando & "' or situacion='" & eEstadoPedidosClientes.Expedicion & "' or situacion='" & eEstadoPedidosClientes.Preparado & "') GROUP BY referencia)"
            '--------------------------
        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnPendienteServir(pReferencia As String) As Double
        Dim vReg As DataRow
        'Dim vSQL As String = "SELECT isnull(SUM(unidades),0) as Unidades FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE referencia='" & pReferencia & "' AND (situacion='" & eEstadoPedidosClientes.Pendiente & "' or situacion='" & eEstadoPedidosClientes.Fabricacion & "' or situacion='" & eEstadoPedidosClientes.Fabricando & "' or situacion='" & eEstadoPedidosClientes.Expedicion & "' or situacion='" & eEstadoPedidosClientes.Preparado & "')"
        Dim vSQL As String = fnSQLStockPendienteServir(pReferencia)

        fnPendienteServir = 0

        Try

            vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnPendienteServir = vReg("unidades")
            End If

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Public Function fnSQLStockPendienteFabricar(Optional pReferencia As String = "", Optional pAño As String = "") As String
        'DEVUELVE LA CADENA SQL PARA OBTENER EL STOCK PENDIENTE DE FABRICAR
        Dim vFiltroReferencia As String = IIf(pReferencia = "", "referencia=a.referencia", "referencia='" & pReferencia & "'")
        Dim vSQL_Pedidos As String = "" 'Pedidos con estado=3 (Pedidos enviados a fabricacion sin orden creada)
        Dim vSQL_OF As String = "" 'Ordenes de fabricación con estado='P', Estado='L', Estado='E' (Cantidad-Fabricadas)
        Dim vTabla As String = ""

        If pAño = "" Then pAño = vAnoCurso

        fnSQLStockPendienteFabricar = ""

        Try

            '---- SUBCONSULTA PEDIDOS_CLIENTES -----------------------
            vTabla = "[" & vCodEmpre & pAño & "DETALLE_PED_CLIENTES]"
            If fnExisteTabla(vTabla) = True Then
                vSQL_Pedidos = "isnull((select isnull(sum(unidades),0) FROM " & vTabla & " where " & vFiltroReferencia & " AND Situacion='" & eEstadoPedidosClientes.Fabricacion & "' GROUP BY Referencia),0)"
            Else
                vSQL_Pedidos = "0"
            End If
            '---------------------------------------------------------

            '---- SUBCONSULTA CABECERA_OF ----------------------------
            vTabla = "[" & vCodEmpre & pAño & "CABECERA_OF]"
            If fnExisteTabla(vTabla) = True Then
                vSQL_OF = "isnull((SELECT isnull(SUM(Cantidad-Fabricadas),0) FROM " & vTabla & " WHERE " & vFiltroReferencia & " AND (Estado='" & strEstadosFabricacion_Codigos.Preparacion & "' or Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "') GROUP BY Referencia),0)"
            Else
                vSQL_OF = "0"
            End If
            '---------------------------------------------------------

            fnSQLStockPendienteFabricar = "(" & vSQL_Pedidos & " + " & vSQL_OF & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[vSQL_Pedidos=" & vSQL_Pedidos & "][vSQL_OF=" & vSQL_OF & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnPendienteFabricar(pReferencia As String) As Double
        '(suma de detalle de pedidos de clientes con Situacion=3) + (suma de [CABECERA_OF] con EStados: P,L,E)

        Dim vReg As DataRow
        Dim vSQL As String = ""
        Dim vCantidadTotal As Double = 0

        fnPendienteFabricar = 0

        Try

            For vAño As Short = vAnoCurso - 1 To vAnoCurso

                '---- D2-160 ----------------------------------------------------------------------
                'Dim vSQL_Pedidos As String = "" 'Pedidos con estado=3 (Pedidos enviados a fabricacion sin orden creada)
                'Dim vSQL_OF As String = "" 'Ordenes de fabricación con estado='P', Estado='L', Estado='E' (Cantidad-Fabricadas)

                'vSQL_Pedidos = "(select isnull(sum(unidades),0) FROM [" & vCodEmpre & vAño & "DETALLE_PED_CLIENTES] where Referencia='" & pReferencia & "' and Situacion='" & eEstadoPedidosClientes.Fabricacion & "')"
                'vSQL_OF = "(SELECT isnull(SUM(Cantidad-Fabricadas),0) FROM [" & vCodEmpre & vAño & "CABECERA_OF] WHERE referencia='" & pReferencia & "' AND (Estado='" & strEstadosFabricacion_Codigos.Preparacion & "' or Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "'))"
                'vSQL = "select " & vSQL_Pedidos & " + " & vSQL_OF & " as Total"

                vSQL = "SELECT " & fnSQLStockPendienteFabricar(pReferencia, vAño) & " AS Total"
                '--------------------------------------------------------------------------------

                vReg = lsTablas(iDPCli).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    vCantidadTotal = vCantidadTotal + vReg("Total")
                End If
            Next

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        vReg = Nothing

        fnPendienteFabricar = vCantidadTotal

    End Function

    Public Function fnSQLStockReservadoFabricacion(Optional pReferencia As String = "", Optional pAño As String = "") As String
        'DEVUELVE LA CADENA SQL PARA OBTENER EL STOCK RESERVADO PARA FABRICACION
        Dim vFiltroReferencia As String = IIf(pReferencia = "", "e.referencia=a.referencia", "e.referencia='" & pReferencia & "'")
        Dim vSQL_OF As String = "" 'Cantidad pendiente de fabricar: ordenes con estado='P', Estado='L', Estado='E' (Cantidad-Fabricadas)        
        Dim vTabla As String = ""
        Dim vTablaE As String = ""

        If pAño = "" Then pAño = vAnoCurso

        fnSQLStockReservadoFabricacion = "0"

        Try
            vTabla = "[" & vCodEmpre & pAño & "CABECERA_OF]"
            vTablaE = "[" & vCodEmpre & pAño & "ESCANDALLO_OF]"

            If fnExisteTabla(vTabla) = True Then
                vSQL_OF = "(select NumeroOF FROM " & vTabla & " where (Estado='" & strEstadosFabricacion_Codigos.Preparacion & "' or Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "'))"
                fnSQLStockReservadoFabricacion = "(select isnull(sum(e.cantidadUnidad * (c.cantidad-c.fabricadas)),0) AS Reservado FROM " & vTabla & " c, " & vTablaE & " e WHERE c.numeroOF=e.numeroOF and " & vFiltroReferencia & " AND c.NumeroOF IN " & vSQL_OF & ")"
            Else
                fnSQLStockReservadoFabricacion = "0"
            End If

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[vSQL_OF=" & vSQL_OF & "] - " & ex.ToString)
        End Try

    End Function

    Public Function fnReservadoFabricacion(pReferencia As String) As Double
        '(cantidad unitaria de escandallo) * (cantidad pendiente de fabricar del producto terminado) 

        Dim vSQL_OF As String = "" 'Cantidad pendiente de fabricar: ordenes con estado='P', Estado='L', Estado='E' (Cantidad-Fabricadas)
        Dim vSQL_Pendiente As String = "" 'cantidad pendiente de referencia de escandallo indicada: ordenes con estado='P', Estado='L', Estado='E' (Cantidad-Fabricadas)
        Dim vSQL As String = ""
        Dim vCantidadTotal As Double = 0

        fnReservadoFabricacion = 0

        Try
            fnAbreTablaAux(iAuxStk, iEOF, "modStock")

            For vAño As Short = vAnoCurso - 1 To vAnoCurso
                '---- D2-160 ------------------                
                'vSQL_Pendiente = "(SELECT isnull((Cantidad-Fabricadas),0) FROM [" & vCodEmpre & vAño & "CABECERA_OF] WHERE NumeroOF=e.NumeroOF)"
                'vSQL_OF = "(select NumeroOF FROM [" & vCodEmpre & vAño & "CABECERA_OF] where (Estado='" & strEstadosFabricacion_Codigos.Preparacion & "' or Estado='" & strEstadosFabricacion_Codigos.Linea & "' or Estado='" & strEstadosFabricacion_Codigos.EnCurso & "'))"
                'vSQL = "select isnull(CantidadUnidad * " & vSQL_Pendiente & ",0) as Reservado FROM [" & vCodEmpre & vAño & "ESCANDALLO_OF] e WHERE Referencia='" & pReferencia & "' and NumeroOF IN " & vSQL_OF

                vSQL = fnSQLStockReservadoFabricacion(pReferencia, vAño)
                '------------------------------------------------------------------------------

                Try
                    lsTablas(iAuxStk).Lector_Cargar(vSQL)
                    If IsNothing(lsTablas(iAuxStk).Lector) = False Then
                        Do Until lsTablas(iAuxStk).Lector.Read = False
                            vCantidadTotal = vCantidadTotal + lsTablas(iAuxStk).Lector("Reservado")
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR("modStock", ex.Message, "[Lectura ordenes pendientes][vSQL=" & vSQL & "] - " & ex.ToString)
                End Try

                lsTablas(iAuxStk).Lector_Cerrar()
            Next

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[Lectura reservado fabricacion][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnCierraTablaAux(lsTablas(iAuxStk))

        fnReservadoFabricacion = vCantidadTotal

    End Function

    Public Function fnPuntoPedido(pReferencia As String) As Double
        'PUNTO PEDIDO = (MINIMO-ACTUAL) - PENDIENTE RECIBIR + PENDIENTE SERVIR - PENDIENTE FABRICAR + RESERVADO FABRICACION

        Dim vSQLReader As SqlClient.SqlDataReader
        Dim vSQL As String = ""
        Dim vDiferencia As String = ""
        Dim vFiltro As String = ""
        Dim vPuntoPedido As Double = 0

        fnPuntoPedido = 0

        '=============================================================================================================
        'LEER LA DIFERENCIA DE STOCK CON EL MINIMO
        '=============================================================================================================
        vDiferencia = "(Minimo-" & fnSQLStockActual("", "", "", True, "") & ") as Diferencia"
        vFiltro = "Minimo>" & fnSQLStockActual("", "", "", True, "")
        vSQL = "Select referencia, minimo, " & vDiferencia & " FROM " & lsTablas(iArt).Tabla_Parseada & " a where referencia='" & pReferencia & "' and " & vFiltro

        vSQLReader = lsTablas(IArAl).SeleccionarSQLaDataReader(vSQL)

        Try

            If IsNothing(vSQLReader) = False Then
                If vSQLReader.Read = True Then
                    vPuntoPedido = vPuntoPedido + vSQLReader("Diferencia")
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

        If IsNothing(vSQLReader) = False Then
            If vSQLReader.IsClosed = False Then vSQLReader.Close()
            vSQLReader = Nothing
        End If
        '=============================================================================================================



        '=============================================================================================================
        'LEER EL STOCK PENDIENTE DE RECIBIR
        '=============================================================================================================
        Try

            Dim vPendRecibir As Double = fnPendienteRecibir(pReferencia)
            vPuntoPedido = vPuntoPedido - vPendRecibir

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try
        '=============================================================================================================



        '=============================================================================================================
        'LEER EL STOCK PENDIENTE DE SERVIR
        '=============================================================================================================
        Try

            Dim vPendServir As Double = fnPendienteServir(pReferencia)
            vPuntoPedido = vPuntoPedido + vPendServir

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try
        '=============================================================================================================



        '=============================================================================================================
        'LEER EL STOCK PENDIENTE DE FABRICAR
        '=============================================================================================================
        Try

            Dim vPendFabricar As Double = fnPendienteFabricar(pReferencia)
            vPuntoPedido = vPuntoPedido - vPendFabricar

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try
        '=============================================================================================================


        '=============================================================================================================
        'LEER EL STOCK RESERVADO FABRICACION
        '=============================================================================================================
        Try

            Dim vReservadoFabricacion As Double = fnReservadoFabricacion(pReferencia)
            vPuntoPedido = vPuntoPedido + vReservadoFabricacion

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try
        '=============================================================================================================

        fnPuntoPedido = vPuntoPedido

    End Function

    Public Function fnComprobarStockPedido(pAñoPed As String, pNumero As String, pSerie As String) As Boolean
        'DEVUELVE 'FALSE' SI NO HAY STOCK EN ALGUNA LINEA DEL PEDIDO

        Dim vTablaDet As String = "[" & vCodEmpre & pAñoPed & fnQuitarEmpresaAñoTabla(lsTablas(iDPCli).Tabla) & "]"
        Dim vSQLStockactual As String = fnSQLStockActual("", "", "", False, "")
        Dim vSQLArticulos As String = "(select " & vSQLStockactual & " FROM " & lsTablas(iArt).Tabla_Parseada & " a WHERE referencia=d.referencia) as StockActual"
        Dim vSQL As String = "SELECT referencia,descripcion,unidades," & vSQLArticulos & " FROM " & vTablaDet & " d WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and año='" & pAñoPed & "'"

        fnComprobarStockPedido = True

        Try

            lsTablas(iDPCli).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iDPCli).Lector) = False Then
                Do Until lsTablas(iDPCli).Lector.Read = False
                    If lsTablas(iDPCli).Lector("unidades") > lsTablas(iDPCli).Lector("StockActual") Then
                        fnComprobarStockPedido = False
                        Exit Do
                    End If
                Loop
            End If

        Catch ex As Exception
            sbOnERROR("modStock", ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iDPCli).Lector_Cerrar()

    End Function


#Region "Stock Lotes"

    Public Function fnDameStockLotes(ByVal pReferencia As String, ByVal pLote As String) As Double
        Dim vResultado As Double = 0

        fnDameStockLotes = vResultado

        If pReferencia.Trim = "NR" Or pLote.Trim = "" Then Exit Function
        Dim vSQLLote As String = fnComponerSQLStockLotes(" Referencia='" & pReferencia & "' and Lote='" & pLote & "'")
        Dim vSQL As String = "select referencia,Lote, " & vSQLLote & " FROM " & lsTablas(iAuxLot).Tabla_Parseada & " a where referencia='" & pReferencia & "' and Lote='" & pLote & "'"

        lsTablas(iAuxLot).Lector_Cargar(vSQL)

        Try

            If lsTablas(iAuxLot).Lector.Read = True Then

                vResultado = fnCalculoDecimales(lsTablas(iAuxLot).Lector("StockActualLote"), vDecimales.Unidades)

            End If

        Catch ex As Exception
            sbOnERROR("modStockLotes", ex.ToString)
        End Try

        lsTablas(iAuxLot).Lector_Cerrar()

        fnDameStockLotes = vResultado

    End Function
    Public Function fnDameStockInicialLotes(pReferencia As String, ByVal pLote As String) As Double

        fnDameStockInicialLotes = 0

        Dim vSQL As String = "SELECT isnull(SUM(StockInicial),0) FROM " & lsTablas(iStLot).Tabla_Parseada & "  WHERE  referencia='" & pReferencia & "' and Lote='" & pLote & "'"


        lsTablas(iAuxStkLot).Lector_Cargar(vSQL)

        Try


            Do Until lsTablas(iAuxStkLot).Lector.Read = False
                fnDameStockInicialLotes = fnCalculoDecimales(lsTablas(iAuxStkLot).Lector("StockInicial"), vDecimales.Unidades)
                Exit Do
            Loop

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

        lsTablas(iAuxStkLot).Lector_Cerrar()

    End Function

    Public Function fnComponerSQLStockLotes(vSQLLote As String) As String

        fnComponerSQLStockLotes = ""

        'Stock Inicial

        Dim vSQLStockInicial As String = fnSQLStockInicialLotes(vSQLLote)
        'Total Ventas = Ventas - Abonos
        Dim vSQLVentas As String = fnSQLStockVentasLotes(vSQLLote)
        'Total Compras = Entradas - Salidas
        Dim vSQLCompras As String = fnSQLStockComprasLotes(vSQLLote)

        Dim vSQLStockActual As String = "(" & vSQLStockInicial & "+" & vSQLCompras & "-" & vSQLVentas & ")"

        Try
            fnComponerSQLStockLotes = vSQLStockInicial & " AS StockInicialLote," & vSQLVentas & " as StockVentasLote," & vSQLCompras & " as StockComprasLote," & vSQLStockActual & " as StockActualLote"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockInicialLotes(vSQLLote As String) As String

        fnSQLStockInicialLotes = ""

        Try
            fnSQLStockInicialLotes = "(SELECT isnull(SUM(StockInicial),0) FROM " & lsTablas(iStLot).Tabla_Parseada & "  WHERE " & vSQLLote & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockVentasLotes(vSQLLote As String) As String

        fnSQLStockVentasLotes = ""

        Try
            fnSQLStockVentasLotes = "((Select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " where fecha>=" & vConfig.FechaIniEjercicio & " And fecha<=" & vConfig.FechaFinEjercicio & " And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and " & vSQLLote & ")-(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE fecha>=" & vConfig.FechaIniEjercicio & " and fecha<=" & vConfig.FechaFinEjercicio & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and " & vSQLLote & "))"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockComprasLotes(vSQLLote As String) As String

        fnSQLStockComprasLotes = ""

        Try
            fnSQLStockComprasLotes = "((select ISNULL(sum(unidades),0) from " & lsTablas(iDRec).Tabla_Parseada & " WHERE  FechaRecep>=" & vConfig.FechaIniEjercicio & " and FechaRecep<=" & vConfig.FechaFinEjercicio & " and (AnoPedido ='10' or AnoPedido ='30' or TipoDocu ='R') and " & vSQLLote & ")-(select ISNULL(sum(unidades),0) from " & lsTablas(iDRec).Tabla_Parseada & " WHERE FechaRecep>=" & vConfig.FechaIniEjercicio & " and FechaRecep<=" & vConfig.FechaFinEjercicio & " and (AnoPedido ='20' or AnoPedido ='40') and " & vSQLLote & "))"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Public Function fnSQLStockActualLotes(vSQLLote As String) As String

        fnSQLStockActualLotes = ""

        Try
            fnSQLStockActualLotes = "(" & fnSQLStockInicialLotes(vSQLLote) & "+" & fnSQLStockComprasLotes(vSQLLote) & "-" & fnSQLStockVentasLotes(vSQLLote) & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

#End Region

End Module
