Public Class frmAjusteStockInicial

#Region "Definiciones"
    Dim vCancela_Impresion As Boolean

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '===========================================================
    'Indices de columnas para Grid de recepciones por Documento
    '===========================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCRef As Short = 0 'referencia
    Dim vCDes As Short = 1 'descripcion
    Dim vCAl As Short = 2 'almacen
    Dim vCIni As Short = 3 'stock inicial
    Dim vCAct As Short = 4 'stock actual
    Dim vCCant As Short = 5 'cantidad negativos
    Dim vCDif As Short = 6 'diferencia
    Dim vCMov As Short = 7 'cantidad movimiento
    '===========================================================

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'grabar movimientos
                    If MsgBox("¿Grabar movimientos de ajuste?", MsgBoxStyle.Question & MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    Dim vSQL As String = ""

                    '====================================================================================================
                    'GRABAR CABECERA
                    '====================================================================================================
                    vSQL = "INSERT INTO " & lsTablas(iCRec).Tabla_Parseada & " (numero," &
                                                                               "proveedor," &
                                                                               "fecha," &
                                                                               "RecepcionadoPor," &
                                                                               "Portes," &
                                                                               "DesOtrosCargos," &
                                                                               "ImpOtrosCargos," &
                                                                               "DtoPPago," &
                                                                               "TotalDocumento)" &
                                                                      " VALUES('Regu.06052017'," & 'numero
                                                                              "'55555'," & 'proveedor
                                                                              "'20170506'," & 'fecha
                                                                              "'02'," & 'Recepcionado por
                                                                              "'0'," & 'portes
                                                                              "''," & 'DesOtrosCargos
                                                                              "'0'," & 'ImpOtrosCargos
                                                                              "'0'," & 'DtoPPago
                                                                              "'0')" 'total documento
                    If lsTablas(iCRec).Ejecuta_SQL_Conexion(vSQL) = False Then
                        MsgBox("Error al grabar Cabecera Recepción.", MsgBoxStyle.Critical)
                        Exit Sub
                    End If
                    '====================================================================================================



                    '====================================================================================================
                    'GRABAR LINEAS
                    '====================================================================================================
                    Dim vTipoMov As String = ""
                    Dim vCantMov As Double = 0

                    For i As Short = 1 To Grid.Rows - 1
                        'If Grid.get_TextMatrix(i, vCAct) > Grid.get_TextMatrix(i, vCCant) Then
                        '    vTipoMov = "30" 'entrada por ajuste
                        'Else
                        '    vTipoMov = "40" 'salida por ajuste
                        'End If

                        If Grid.get_ValueMatrix(i, vCMov) < 0 Then
                            vTipoMov = "40" 'entrada por ajuste
                            vCantMov = Grid.get_ValueMatrix(i, vCMov) * -1
                        Else
                            vTipoMov = "30" 'entrada por ajuste
                            vCantMov = Grid.get_ValueMatrix(i, vCMov)
                        End If

                        'If Grid.get_TextMatrix(i, vCRef) = "AR12510Z" Then Stop

                        vSQL = "INSERT INTO " & lsTablas(iDRec).Tabla_Parseada & " (numero," &
                                                                                   "proveedor," &
                                                                                   "linea," &
                                                                                   "TipoDocu," &
                                                                                   "AnoPedido," &
                                                                                   "NumPedido," &
                                                                                   "LineaPedido," &
                                                                                   "Referencia," &
                                                                                   "Descripcion," &
                                                                                   "Unidades," &
                                                                                   "Precio," &
                                                                                   "Dto1," &
                                                                                   "Dto2," &
                                                                                   "Dto3," &
                                                                                   "Dto4," &
                                                                                   "NetoUnitario," &
                                                                                   "ImporteLinea," &
                                                                                   "Trazabilidad," &
                                                                                   "Lote," &
                                                                                   "FechaCad," &
                                                                                   "Almacen," &
                                                                                   "PrecioActualizado," &
                                                                                   "FechaRecep," &
                                                                                   "PorcenAplicado," &
                                                                                   "PVP)" &
                                                                          " VALUES('Regu.06052017'," & 'numero
                                                                                  "'55555'," &'proveedor                                                                                                                                                                     
                                                                                  "'" & i * 100 & "'," &'linea
                                                                                  "'C'," &'tipo docu
                                                                                  "'" & vTipoMov & "'," &'ano Pedido
                                                                                  "''," &'NumPedido
                                                                                  "'0'," &'LineaPedido
                                                                                  "'" & Grid.get_TextMatrix(i, vCRef) & "'," &'Referencia
                                                                                  "'" & Replace(Grid.get_TextMatrix(i, vCDes), "'", "''") & "'," &'descripcion
                                                                                  "'" & Replace(vCantMov, ",", ".") & "'," &'unidades
                                                                                  "'0'," &'precio
                                                                                  "'0'," &'dto1
                                                                                  "'0'," &'dto2
                                                                                  "'0'," &'dto3
                                                                                  "'0'," &'dto4
                                                                                  "'0'," &'Neto unitario
                                                                                  "'0'," &'importe linea
                                                                                  "'N'," &'trazabilidad
                                                                                  "''," &'Lote
                                                                                  "'0'," &'fecha cad
                                                                                  "'" & Grid.get_TextMatrix(i, vCAl) & "'," &'almacen
                                                                                  "''," &'precio actualizado
                                                                                  "'20170506'," &'fecha recep
                                                                                  "'0'," & 'PorcenAplicado
                                                                                  "'0')" 'pvp
                        If lsTablas(iDRec).Ejecuta_SQL_Conexion(vSQL) = False Then
                            MsgBox("Error al grabar línea de referencia '" & Grid.get_TextMatrix(i, vCRef) & "' almacén '" & Grid.get_TextMatrix(i, vCAl) & "'.", MsgBoxStyle.Critical)
                            Exit Sub
                        End If

                        Me.Text = "Grabando movimientos de ajuste..." & Grid.get_TextMatrix(i, vCRef)
                        Application.DoEvents()
                    Next
                    '====================================================================================================

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)



                Case 1 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------                        

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid_Documento()

        sbLecturaSQL()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

    '=======================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbConfiguraTitulosGrid_Documento()

        Try
            '---- Para tapar el repintado al configurar grid  ------------
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.Visible = True
            Panel1.BringToFront()
            '--------------------------------------------------------------

            CGrid.Tabla = Grid
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGridPed.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGrid)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            Dim vAlto As Integer = pnInferior.Height - Grid.Top
            Dim vNLineas As Integer = Int((vAlto - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas


            ' Titulos: Cabeceras de la Grid            
            '                    0          1          2          3            4               5              6         7
            CGrid.Titulos = "Referencia|Descripcion|Almacen|Stock Inicial|Stock Actual|Cantidad Negativos|Diferencia|Movimiento"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7
            CGrid.NumCar = "020040002015015015015015"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2                       3                                             4                                             5                                                6                                           7       
            CGrid.Decimales = "000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234567
            CGrid.Alinear = "00211111"
            CGrid.AlinearCab = "22222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234567
            CGrid.TipoCampo = "AAANNNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 8
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = False

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False

    End Sub


    Private Sub sbLecturaSQL()
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroDestino As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroOrigen As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vStockActual As Double = 0
        Dim vStockNegativo As Double = 0

        '===================================================================================
        'CREAR EL FILTRO
        '===================================================================================
        '---- Almacenes -------------------                    
        lsTablas(iAlm).Lector_Cargar("codigo,nombre", lsTablas(iAlm).Tabla, "actualiza='true'", "codigo")
        Do Until lsTablas(iAlm).Lector.Read = False
            If vFiltroAlmacen = "" Then
                vFiltroAlmacen = " AND (almacen='" & lsTablas(iAlm).Lector("Codigo") & "'"
                vFiltroDestino = " AND (Destino='" & lsTablas(iAlm).Lector("Codigo") & "'"
                vFiltroOrigen = " AND (Origen='" & lsTablas(iAlm).Lector("Codigo") & "'"
            Else
                vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lsTablas(iAlm).Lector("Codigo") & "'"
                vFiltroDestino = vFiltroDestino & " OR destino='" & lsTablas(iAlm).Lector("Codigo") & "'"
                vFiltroOrigen = vFiltroOrigen & " OR origen='" & lsTablas(iAlm).Lector("Codigo") & "'"
            End If

        Loop
        lsTablas(iAlm).Lector_Cerrar()

        vFiltroAlmacen = vFiltroAlmacen & ")"
        vFiltroDestino = vFiltroDestino & ")"
        vFiltroOrigen = vFiltroOrigen & ")"
        '----------------------------------
        '===================================================================================

        'Dim vSQL As String = "SELECT a.referencia, " & vSQLStockNegativos & " FROM " & lsTablas(iArt).Tabla_Parseada & " A WHERE a.ActualizaAlmacen='S' and escandallo='false' order by referencia"
        Dim vSQLStockNegativos As String = fnComponerSQLStock_20170506(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino)
        'Dim vSQLNegativos As String = "SELECT a.referencia, al.codigo," & vSQLStock & ", " & vSQLStockNegativos & " FROM " & lsTablas(iArt).Tabla_Parseada & " A," & lsTablas(iAlm).Tabla_Parseada & " Al WHERE a.ActualizaAlmacen='S' and escandallo='false' order by referencia"
        Dim vSQLNegativos As String = "SELECT a.referencia, al.codigo, " & vSQLStockNegativos & " FROM " & lsTablas(iArt).Tabla_Parseada & " A," & lsTablas(iAlm).Tabla_Parseada & " Al WHERE a.ActualizaAlmacen='S' and escandallo='false' order by referencia"

        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        '=====================================================================================================
        'LEER DATOS
        '=====================================================================================================
        fnAbreTablaAux(iAux1, iArt, Me.Name)
        lsTablas(iAux1).Lector_Cargar(vSQLNegativos)
        Dim vLineaGrid As Short = 0

        Try
            Do Until lsTablas(iAux1).Lector.Read = False
                Me.Text = "Cargando referencias..." & lsTablas(iAux1).Lector("referencia")

                Application.DoEvents()

                'vStockActual = fnCalculoDecimales(lsTablas(iAux1).Lector("StockInicial") + lsTablas(iAux1).Lector("TotalCompras") - lsTablas(iAux1).Lector("TotalVenta") - lsTablas(iAux1).Lector("TotalEscandallo") + lsTablas(iAux1).Lector("Traspasos"), vDecimales.Unidades)
                vStockNegativo = fnCalculoDecimales(lsTablas(iAux1).Lector("StockInicialN") + lsTablas(iAux1).Lector("TotalComprasN") - lsTablas(iAux1).Lector("TotalVentaN") - lsTablas(iAux1).Lector("TotalEscandalloN") + lsTablas(iAux1).Lector("TraspasosN"), vDecimales.Unidades)

                If vStockNegativo <> lsTablas(iAux1).Lector("StockArAlN") Then
                    If lsTablas(iAux1).Lector("referencia") <> "." And lsTablas(iAux1).Lector("referencia") <> "NR" And lsTablas(iAux1).Lector("referencia") <> "NRCS" Then
                        vLineaGrid = vLineaGrid + 1

                        Grid(vLineaGrid, vCRef) = lsTablas(iAux1).Lector("referencia")
                        Grid(vLineaGrid, vCDes) = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iAux1).Tabla, "descripcion", "referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                        Grid(vLineaGrid, vCAl) = lsTablas(iAux1).Lector("codigo")
                        Grid(vLineaGrid, vCIni) = lsTablas(iAux1).Lector("StockInicialN")
                        Grid(vLineaGrid, vCAct) = lsTablas(iAux1).Lector("StockArAlN")
                        Grid(vLineaGrid, vCCant) = vStockNegativo
                        Grid(vLineaGrid, vCDif) = vStockNegativo - lsTablas(iAux1).Lector("StockArAlN")
                        Grid(vLineaGrid, vCMov) = (vStockNegativo * (-1)) + lsTablas(iAux1).Lector("StockArAlN")
                    End If
                End If
            Loop
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        '=====================================================================================================

        Grid.EndUpdate()

        If CGrid.NumLineas > vLineaGrid + 1 Then
            Grid.Rows = CGrid.NumLineas
        Else
            Grid.Rows = vLineaGrid + 1
        End If

        '---- scroll -------------------------
        If Grid.Rows > CGrid.NumLineas Then
            Grid.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Grid.Row = 1

        Cursor = Cursors.Default

    End Sub

    Private Function fnComponerSQLStock_20170506(pFiltroAlmacen As String, pFiltroOrigen As String, pFiltroDestino As String) As String
        Dim vFechaLimite As String = "20170506"

        fnComponerSQLStock_20170506 = ""

        'Stock Inicial
        Dim vSQLStockInicial As String = "(SELECT isnull(SUM(StockInicial),0) FROM " & lsTablas(IArAl).Tabla_Parseada & " aral," & lsTablas(iAlm).Tabla_Parseada & " al1 WHERE al1.actualiza='true' and aral.almacen=al1.codigo and referencia=a.referencia and aral.almacen=al.codigo " & pFiltroAlmacen & ") As StockInicialN"
        'stock actual articulos almacen
        Dim vSQLStockAc As String = "(SELECT isnull(SUM(StockActual),0) FROM " & lsTablas(IArAl).Tabla_Parseada & " aral," & lsTablas(iAlm).Tabla_Parseada & " al1 WHERE al1.actualiza='true' and aral.almacen=al1.codigo and referencia=a.referencia and aral.almacen=al.codigo " & pFiltroAlmacen & ") As StockArAlN"
        'Total Ventas = Ventas - Abonos
        Dim vSQLVentas As String = "((Select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d2," & lsTablas(iAlm).Tabla_Parseada & " al2 WHERE al2.actualiza='true' and d2.almacen=al2.codigo and fecha>=" & vAnoCurso & "0101 And fecha<=" & vFechaLimite & " And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and referencia=a.referencia and almacen=al.codigo and Escandallo='FALSE' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " d3," & lsTablas(iAlm).Tabla_Parseada & " al3 WHERE al3.actualiza='true' and d3.almacen=al3.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vFechaLimite & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and referencia=a.referencia AND almacen=al.codigo and ESCANDALLO='FALSE' " & pFiltroAlmacen & ")) As TotalVentaN"
        'Total Escandallo
        Dim vSQLEscandallo As String = "((select ISNULL(sum(unidadesDesc),0) FROM " & lsTablas(iEVta).Tabla_Parseada & " ev1," & lsTablas(iAlm).Tabla_Parseada & " al4 WHERE al4.actualiza='true' and ev1.almacen=al4.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vFechaLimite & " and (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and referencia=a.referencia and almacen=al.codigo " & pFiltroAlmacen & ")-(select ISNULL(sum(unidadesDesc),0) FROM " & lsTablas(iEVta).Tabla_Parseada & " ev2," & lsTablas(iAlm).Tabla_Parseada & " al5 WHERE al5.actualiza='true' and ev2.almacen=al5.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vFechaLimite & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and referencia=a.referencia and almacen=al.codigo " & pFiltroAlmacen & ")) as TotalEscandalloN"
        'Total Compras = Entradas - Salidas
        Dim vSQLCompras As String = "((select ISNULL(sum(unidades),0) from " & lsTablas(iDRec).Tabla_Parseada & " dr1," & lsTablas(iAlm).Tabla_Parseada & " al6 WHERE al6.actualiza='true' and dr1.almacen=al6.codigo and FechaRecep>=" & vAnoCurso & "0101 and FechaRecep<=" & vFechaLimite & " and (AnoPedido ='10' or AnoPedido ='30' or TipoDocu ='R') and referencia=a.referencia and almacen=al.codigo " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) from " & lsTablas(iDRec).Tabla_Parseada & " dr2," & lsTablas(iAlm).Tabla_Parseada & " al7 WHERE al7.actualiza='true' and dr2.almacen=al7.codigo and FechaRecep>=" & vAnoCurso & "0101 and FechaRecep<=" & vFechaLimite & " and (AnoPedido ='20' or AnoPedido ='40') and referencia=a.referencia and almacen=al.codigo " & pFiltroAlmacen & ")) as TotalComprasN"
        '---- Filtro para SQL de Traspasos entre almacenes ----------
        Dim vSQLTraspasos As String = "((Select ISNULL(sum(unidades),0) FROM " & lsTablas(iTAl).Tabla_Parseada & " ta1," & lsTablas(iAlm).Tabla_Parseada & " al8 WHERE al8.actualiza='true' and ta1.destino=al8.codigo and fecha>=" & vAnoCurso & "0101 And fecha<=" & vFechaLimite & " And referencia=a.referencia and destino=al.codigo " & pFiltroDestino & ")-(select ISNULL(sum(unidades),0) FROM " & lsTablas(iTAl).Tabla_Parseada & " ta2," & lsTablas(iAlm).Tabla_Parseada & " al9 WHERE al9.actualiza='true' and ta2.origen=al9.codigo and fecha>=" & vAnoCurso & "0101 and fecha<=" & vFechaLimite & " and referencia=a.referencia and origen=al.codigo " & pFiltroOrigen & ")) as TraspasosN"
        '------------------------------------------------------------

        Try
            fnComponerSQLStock_20170506 = vSQLStockInicial & "," & vSQLStockAc & "," & vSQLVentas & "," & vSQLEscandallo & "," & vSQLCompras & "," & vSQLTraspasos
        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Function

#End Region

End Class
