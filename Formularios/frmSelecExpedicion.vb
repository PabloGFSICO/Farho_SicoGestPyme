Public Class frmSelecExpedicion

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 17
    Dim vAMenu As Short = 1
    '------------------------------
    Dim vIndice As Short
    Dim vLoad As Boolean = False
    Dim vLeyendoDetalle As Boolean = False

    '================================================
    'Declaraciones para Grid de 'Pedidos'
    '================================================    
    Dim CGridS As New SicoClasesNET2013.clsGrid()
    Dim vCNSerS As Short = 0 'NSERIE
    Dim vCxS As Short = 1 'x
    '================================================    

    '================================================
    'Declaraciones para Grid de 'Pedidos'
    '================================================    
    Dim CGridP As New SicoClasesNET2013.clsGrid()
    Dim vCRep As Short = 0 'icono reparacion
    Dim vCCli As Short = 1 'cliente    
    Dim vCNumP As Short = 2 'Columna Numero Pedido (año-serie-numero)
    Dim vCFecP As Short = 3 'Columna fecha pedido
    Dim vCFEnP As Short = 4 'Columna fecha entrega    
    Dim vCTranP As Short = 5 'Columna transporte
    Dim vCObsP As Short = 6 'Columna observaciones
    Dim vCExp As Short = 7
    Dim vCCodCli As Short = 8 'codigo cliente
    Dim vCNRep As Short = 9 'Nº reparacion

    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridD As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Short = 0 'Columna Referencia Detalle
    Dim vCDesD As Short = 1 'Columna Descripción Detalle
    Dim vCUniD As Short = 2 'Columna Unidades Detalle pedido
    Dim vCSerD As Short = 3 'cantidad servida
    Dim vCPrepD As Short = 4 'cantidad preparada    
    Dim vCNPedD As Short = 5 'Nº pedido
    Dim vCLPedD As Short = 6 'Linea pedido
    Dim vCTipoD As Short = 7 'tipo producto
    '================================================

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

#Region "Botonera"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'crear documentacion
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    '---- Comprobar si hay cantidad preparada -----------------
                    Dim vHayCantidad As Boolean = False
                    For r As Short = 1 To GridDetalle.Rows - 1
                        If GridDetalle.get_ValueMatrix(r, vCPrepD) > 0 Then
                            vHayCantidad = True
                            Exit For
                        End If
                    Next

                    If vHayCantidad = False Then
                        MsgBox("No hay cantidad preparada.", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    '----------------------------------------------------------

                    'Cod.Cliente|Nº Pedido
                    vTraspasa = GridPedidos.get_TextMatrix(GridPedidos.Row, vCCodCli) & "|" & GridPedidos.get_TextMatrix(GridPedidos.Row, vCNumP)

                    AbreForm(frmEntregaExpedicion, True)
                    frmEntregaExpedicion.Dispose()

                    sbLeerPedidos()



                Case 1 'cerrar
                    Close()



                Case 2 'actualizar linea
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    sbActualizarLinea(GridDetalle.Row)



                Case 3 'marcar todos
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To GridNSeries.Rows - 1
                        'CGridS.Text(f, vCxS) = "1"
                        'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCxS) = imageList1.Images(1)
                        'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, f, vCxS) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                        sbClickSeleccionar(f, "1")
                    Next

                    If GridNSeries.Rows > 1 Then aBtn(2).Visible = True

                    Cursor = Cursors.Default
                    GridNSeries.Focus()



                Case 4 'desmarcar todos
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To GridNSeries.Rows - 1
                        'CGridS.Text(f, vCxS) = "0"
                        'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCxS) = imageList1.Images(0)
                        'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, f, vCxS) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                        sbClickSeleccionar(f, "0")
                    Next

                    aBtn(2).Visible = False

                    Cursor = Cursors.Default
                    GridNSeries.Focus()



                Case 5 'refrescar pedidos
                    sbLeerPedidos()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Num"

    Private Sub Me_aNum_OnTextChanged(sender As Object, e As EventArgs) Handles Me.aNum_SicoText_OnTextChanged

        vIndice = aNum.Index(sender)

        Select Case vIndice
            Case 0 'cantidad preparada                
                aBtn(2).Visible = True
        End Select

    End Sub

#End Region

#Region "Grid PEDIDOS"

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridPedidos.AfterRowColChange

        Try
            If e.NewRange.r1 < 0 Then Exit Sub
            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GridPedidos(e.NewRange.r1, vCNumP) = "" Then
                sbBorrarDetalle()
                Exit Sub
            End If

            sbLeerDetalle(GridPedidos(e.NewRange.r1, vCNumP).ToString.Split("-")(0), GridPedidos(e.NewRange.r1, vCNumP).ToString.Split("-")(1), GridPedidos(e.NewRange.r1, vCNumP).ToString.Split("-")(2))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPedidos_Click(sender As Object, e As EventArgs) Handles GridPedidos.Click

        Try
            If GridPedidos.Row <= 0 Then Exit Sub

            If GridPedidos(GridPedidos.Row, vCNumP) = "" Then Exit Sub

            If GridPedidos.Col = vCExp Then
                sbClickExpidiendo(GridPedidos.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub GridPedidos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridPedidos.KeyDown

        If GridPedidos.Row <= 0 Then Exit Sub

        If GridPedidos(GridPedidos.Row, vCNumP) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickExpidiendo(GridPedidos.Row)
        End If

    End Sub

#End Region

#Region "Grid DETALLE"

    Private Sub GridDetalle_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDetalle.AfterRowColChange
        Dim vFila As Short = e.NewRange.r1

        'aBtn(2).Color_Solido = SystemColors.Control
        aBtn(2).Visible = False

        If vLeyendoDetalle = True Then Exit Sub

        Try
            If vFila < 0 Then Exit Sub
            If vFila = e.OldRange.r1 Then Exit Sub

            sbLeerDetalleLinea(vFila)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid NSERIES"

    Private Sub GridNSeries_Click(sender As Object, e As EventArgs) Handles GridNSeries.Click

        Try

            If GridNSeries.Row <= 0 Then Exit Sub

            If GridNSeries(GridNSeries.Row, vCNSerS) = "" Then Exit Sub

            If GridNSeries.Col = vCxS Then
                sbClickSeleccionar(GridNSeries.Row)
                aBtn(2).Visible = fnHayMarcados()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub GridNseries_KeyDown(sender As Object, e As KeyEventArgs) Handles GridNSeries.KeyDown

        If GridNSeries.Row <= 0 Then Exit Sub

        If GridNSeries(GridNSeries.Row, vCNSerS) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickSeleccionar(GridNSeries.Row)
            aBtn(2).Visible = fnHayMarcados()
        End If

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            vSalir = False

            CGridP = Nothing
            CGridD = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            vLoad = True

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            vTraspasa = ""

            sbConfiguraTitulosGrid_Pedidos()
            sbConfiguraTitulosGrid_Detalle()
            sbConfiguraTitulosGrid_NSeries()

            sbLeerPedidos()

            'sbLeerDetalleLinea(1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vLoad = False

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

    Private Function fnHayMarcados() As Boolean

        fnHayMarcados = False

        Try
            '---- comprobar si hay alguno marcado ----------
            For f As Short = 1 To GridNSeries.Rows - 1
                If CGridS.Text(f, vCxS) = "1" Then
                    fnHayMarcados = True
                    Exit For
                End If
            Next
            '-----------------------------------------------
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"
    Private Sub sbLeerNSeries(pNPedido As String, pLPedido As Long, pTabla As String)
        Dim vSQL As String = ""
        Dim vLineaGrid As Integer = 0

        CGridS.Borra_Grid()
        GridNSeries.Rows = 1000000
        GridNSeries.BeginUpdate()

        pnCantPreparada.Visible = False
        pnNSeries.Visible = True

        Try

            vSQL = "select NSerie from " & pTabla & " where NPedido='" & pNPedido & "' and LPedido=" & pLPedido & " and NDocumento='' ORDER BY NSERIE"
            lsTablas(iEmi).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iEmi).Lector) = False Then
                Do Until lsTablas(iEmi).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridNSeries(vLineaGrid, vCNSerS) = lsTablas(iEmi).Lector("NSerie")
                    GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCxS) = imageList1.Images(0)
                    GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCxS) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iEmi).Lector_Cerrar()

        GridNSeries.EndUpdate()
        GridNSeries.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbBorrarDetalle()

        CGridD.Borra_Grid()
        GridDetalle.Rows = 1

    End Sub

    Private Sub sbConfiguraTitulosGrid_Detalle()

        Try
            sbInicializacionGrid(CGridD)

            CGridD.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridD.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridD.Tabla = GridDetalle
            CGridD.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridD.NumLineas = 1



            ' Titulos: Cabeceras de la Grid            
            '                      0          1         2      3        4         5       6        7            8
            CGridD.Titulos = "Referencia|Descripción|Pedido|Servido|Expedición|Entregar|NPedido|LineaPedido|TipoProducto"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4  5
            CGridD.NumCar = "020040008008008001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                                          3                                          4                                   5
            CGridD.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 012345
            CGridD.Alinear = "001112"
            CGridD.AlinearCab = "002222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   012345
            CGridD.TipoCampo = "AANNNC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 9
            CGridD.ColInvisible = 4

            CGridD.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridDetalle.ExtendLastCol = True
            GridDetalle.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------

            GridDetalle.Rows = 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Pedidos()

        Try
            sbInicializacionGrid(CGridP)

            CGridP.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridP.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridP.Tabla = GridPedidos
            CGridP.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridP.NumLineas = 8



            ' Titulos: Cabeceras de la Grid            
            '                 0    1        2       3       4          5           6        7     8           9
            CGridP.Titulos = " |Cliente|Nº Pedido|Fecha|F.Entrega|Transporte|Observaciones|Exp|CodCliente|NReparacion"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4  5  6  7
            CGridP.NumCar = "003040015010010020035001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4 5 6 7
            CGridP.Decimales = "0000000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234567
            CGridP.Alinear = "00222002"
            CGridP.AlinearCab = "00222002"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234567
            CGridP.TipoCampo = "CAAFFAAC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridP.NumCol = 10
            CGridP.ColInvisible = 2

            CGridP.Config_Grid()

            GridPedidos.ExtendLastCol = True
            GridPedidos.ScrollBars = ScrollBars.Vertical

            CGridP.ListaDeImagenes(vCRep, imageList1)
            CGridP.ListaDeImagenes(vCExp, imageList1)
            '-----------------------------------------------------------

            GridPedidos.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_NSeries()

        Try
            sbInicializacionGrid(CGridS)

            CGridS.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridS.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridS.Tabla = GridNSeries
            CGridS.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridS.NumLineas = 1



            ' Titulos: Cabeceras de la Grid            
            '                     0         1 
            CGridS.Titulos = "Nº de Serie|Quitar"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1
            CGridS.NumCar = "015001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1
            CGridS.Decimales = "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01
            CGridS.Alinear = "02"
            CGridS.AlinearCab = "02"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01
            CGridP.TipoCampo = "AC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridS.NumCol = 2
            CGridS.ColInvisible = 0

            CGridS.Config_Grid()

            GridNSeries.ExtendLastCol = True
            GridNSeries.ScrollBars = ScrollBars.Vertical

            CGridS.ListaDeImagenes(vCxS, imageList1)
            '-----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalle(ByVal pAnoPed As String, ByVal pSerie As String, ByVal pNumero As String)
        Dim vLineaGrid As Short = 0
        Dim vTabla As String = Replace(lsTablas(iDPCli).Tabla, vAnoCurso, pAnoPed)
        Dim vAliasTabla As String = "d"
        Dim vSQLCantidadPreparada As String = fnSQLCantidadPreparada(pAnoPed & pSerie & pNumero, vAliasTabla) & " as NSeriesPrep"
        '------------
        'Dim vSQLTipoProducto As String = "isnull((select (Tipo+'-'+SubTipo) FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=" & vAliasTabla & ".referencia),'-')"
        Dim vSQLTipoProducto As String = fnSQLTipoSubTipoArticulo(vAliasTabla & ".referencia")
        '------------
        Dim vFiltroTipoProducto As String = "(" & vSQLTipoProducto & "='" & strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros & "' OR " & vSQLTipoProducto & "='" & strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros & "' OR " & vSQLTipoProducto & "='" & strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado & "')"

        '---- D1-199 ---------
        Dim vFiltro_ExentoExpedicion As String = fnSQL_ExentoExpedicion(vAliasTabla & ".referencia") & "='False'"
        '---------------------

        '--- D1-125 ---------------------------
        '(Se quita filtro de TipoProducto)
        'Dim vSQL As String = "select referencia, descripcion," & vSQLTipoProducto & " as TipoProducto,unidades,uniEntre,CantPrep," & vSQLCantidadPreparada & ",Linea FROM [" & vTabla & "] " & vAliasTabla & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and Año='" & pAnoPed & "' and " & vFiltroTipoProducto & " AND (unidades=0 or (unidades<>0 and uniEntre<unidades)) ORDER BY Linea"
        'Dim vSQL As String = "select referencia, descripcion," & vSQLTipoProducto & " as TipoProducto,unidades,uniEntre,CantPrep," & vSQLCantidadPreparada & ",Linea FROM [" & vTabla & "] " & vAliasTabla & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and Año='" & pAnoPed & "' AND (unidades = 0 Or (unidades <> 0 And uniEntre < unidades)) ORDER BY Linea"
        Dim vSQL As String = "select referencia, descripcion," & vSQLTipoProducto & " as TipoProducto,unidades,uniEntre,CantPrep," & vSQLCantidadPreparada & ",Linea FROM [" & vTabla & "] " & vAliasTabla & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and Año='" & pAnoPed & "' AND " & vFiltro_ExentoExpedicion & " AND Situacion='" & eEstadoPedidosClientes.Expedicion & "' and (unidades = 0 Or (unidades <> 0 And uniEntre < unidades)) ORDER BY Linea"
        '--------------------------------------

        vLeyendoDetalle = True

        CGridD.Borra_Grid()
        GridDetalle.ScrollBars = ScrollBars.None
        GridDetalle.EndUpdate()
        GridDetalle.Rows = 100000
        GridDetalle.BeginUpdate()

        fnAbreTablaAux(iAux1, iDPCli, Me.Name)
        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try
            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                GridDetalle(vLineaGrid, vCRefD) = lsTablas(iAux1).Lector("referencia")
                GridDetalle(vLineaGrid, vCDesD) = lsTablas(iAux1).Lector("descripcion")
                If lsTablas(iAux1).Lector("referencia") = "." Then
                    GridDetalle(vLineaGrid, vCUniD) = ""
                    GridDetalle(vLineaGrid, vCSerD) = ""
                    GridDetalle(vLineaGrid, vCPrepD) = ""
                Else
                    GridDetalle(vLineaGrid, vCUniD) = lsTablas(iAux1).Lector("unidades")
                    GridDetalle(vLineaGrid, vCSerD) = lsTablas(iAux1).Lector("uniEntre")
                    If lsTablas(iAux1).Lector("tipoProducto") = strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros Or
                        lsTablas(iAux1).Lector("tipoProducto") = strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros Or
                        lsTablas(iAux1).Lector("tipoProducto") = strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado Then

                        GridDetalle(vLineaGrid, vCPrepD) = lsTablas(iAux1).Lector("NSeriesPrep")
                    Else
                        GridDetalle(vLineaGrid, vCPrepD) = lsTablas(iAux1).Lector("CantPrep")
                    End If
                End If

                GridDetalle(vLineaGrid, vCNPedD) = pAnoPed & pSerie & pNumero
                GridDetalle(vLineaGrid, vCLPedD) = lsTablas(iAux1).Lector("linea")
                GridDetalle(vLineaGrid, vCTipoD) = lsTablas(iAux1).Lector("TipoProducto")
            Loop
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, $"[vSQL={vSQL}]")
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        GridDetalle.EndUpdate()
        GridDetalle.Rows = vLineaGrid + 1

        If GridDetalle.Rows > 1 Then sbLeerDetalleLinea(1)

        vLeyendoDetalle = False

    End Sub

    Private Sub sbLeerPedidos()
        Dim vLineaGrid As Short = 0
        Dim vSQLNomCliente As String = "isnull((Select NombreComercial FROM " & lsTablas(iCli).Tabla_Parseada & " WHERE codigo=c.cliente ),'') as NomCliente"
        Dim vSQL As String = ""

        pnNSeries.Visible = False
        pnCantPreparada.Visible = False

        CGridP.Borra_Grid()
        GridPedidos.ScrollBars = ScrollBars.None
        GridPedidos.EndUpdate()
        GridPedidos.Rows = 100000
        GridPedidos.BeginUpdate()

        '==========================================================================================
        'COMPROBAR SI HAY PEDIDOS PENDIENTES EN AÑO ANTERIOR
        '==========================================================================================
        Dim vTablaConsulta As String = ""
        Dim vSQLDesTransporte As String = "isnull((select nombre from " & lsTablas(iATr).Tabla_Parseada & " where codigo=c.agenciatransporte),'') as Transporte"

        For a As Short = SDbl(vAnoCurso) - 1 To vAnoCurso
            vTablaConsulta = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iCPCli).Tabla) & "]"

            If fnExisteTabla(vTablaConsulta) = True Then
                vSQL = "select NReparacion, cliente, " & vSQLNomCliente & ", NombreCli, (Año + '-' + serie + '-' + numero) as NPedido, Fecha, FechaEntrega, Observaciones, expidiendo, " & vSQLDesTransporte & " FROM " & vTablaConsulta & " c WHERE situacion='" & eEstadoPedidosClientes.Expedicion & "' ORDER BY Fecha,Año,Serie,Numero"

                fnAbreTablaAux(iAux1, iCPCli, Me.Name)
                lsTablas(iAux1).Lector_Cargar(vSQL)

                Try

                    Do Until lsTablas(iAux1).Lector.Read = False
                        vLineaGrid = vLineaGrid + 1
                        If lsTablas(iAux1).Lector("Nombrecli") <> "" Then
                            GridPedidos(vLineaGrid, vCCli) = lsTablas(iAux1).Lector("NombreCli") 'Cliente particular
                        Else
                            GridPedidos(vLineaGrid, vCCli) = lsTablas(iAux1).Lector("cliente") & " - " & lsTablas(iAux1).Lector("NomCliente")
                        End If

                        GridPedidos(vLineaGrid, vCNumP) = lsTablas(iAux1).Lector("NPedido")
                        GridPedidos(vLineaGrid, vCFecP) = IIf(lsTablas(iAux1).Lector("fecha") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer))
                        GridPedidos(vLineaGrid, vCFEnP) = IIf(lsTablas(iAux1).Lector("fechaEntrega") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fechaEntrega"), SentidoFecha.F_Leer))
                        GridPedidos(vLineaGrid, vCTranP) = lsTablas(iAux1).Lector("Transporte")
                        GridPedidos(vLineaGrid, vCObsP) = lsTablas(iAux1).Lector("observaciones")
                        GridPedidos(vLineaGrid, vCCodCli) = lsTablas(iAux1).Lector("cliente")
                        GridPedidos(vLineaGrid, vCNRep) = lsTablas(iAux1).Lector("NReparacion")

                        If lsTablas(iAux1).Lector("NReparacion") <> "" Then
                            CGridP.Text(vLineaGrid, vCRep) = "2"
                            GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCRep) = imageList1.Images(2)
                        Else
                            CGridP.Text(vLineaGrid, vCRep) = ""
                            GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCRep) = Nothing
                        End If

                        If lsTablas(iAux1).Lector("expidiendo") <> "" Then
                            CGridP.Text(vLineaGrid, vCExp) = "1"
                            GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCExp) = imageList1.Images(1)
                        Else
                            CGridP.Text(vLineaGrid, vCExp) = "0"
                            GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCExp) = imageList1.Images(0)
                        End If

                        GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCRep) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                        GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCExp) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    Loop

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
                End Try

                lsTablas(iAux1).Lector_Cerrar()
                fnCierraTablaAux(lsTablas(iAux1))
            End If
        Next
        '==========================================================================================

        GridPedidos.EndUpdate()
        GridPedidos.Rows = vLineaGrid + 1
        GridPedidos.ScrollBars = ScrollBars.Vertical

        If GridPedidos.Rows > 1 Then
            sbLeerDetalle(GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(0), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(1), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(2))
        Else
            sbBorrarDetalle()
        End If

        GridPedidos.Focus()

    End Sub

    Private Sub sbClickSeleccionar(pFila As Short, Optional pSET_Valor As String = "")

        Try

            If pSET_Valor = "" Then 'cambiar el valor actual
                If CGridS.Text(pFila, vCxS) = "1" Then
                    CGridS.Text(pFila, vCxS) = "0"
                    'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCxS) = imageList1.Images(0)
                Else
                    CGridS.Text(pFila, vCxS) = "1"
                    'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCxS) = imageList1.Images(1)
                End If
            Else 'establecer el valor indicado
                CGridS.Text(pFila, vCxS) = pSET_Valor
                'GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCxS) = imageList1.Images(0)
            End If

            GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCxS) = imageList1.Images(CGridS.Text(pFila, vCxS))
            GridNSeries.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCxS) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbClickExpidiendo(pFila As Short)

        Try

            If CGridP.Text(pFila, vCExp) = "1" Then
                '---- COMPROBAR DI EXISTE LA TABLA CON EL AÑO DEL PEDIDO ---------------------
                Dim vTablaPed As String = "[" & vCodEmpre & CGridP.Text(pFila, vCNumP).ToString.Split("-")(0) & "CABECERA_PED_CLIENTES]"
                If fnExisteTabla(vTablaPed) = False Then Exit Sub
                '-----------------------------------------------------------------------------

                Dim vSQL As String = "UPDATE " & vTablaPed & " SET expidiendo='' WHERE Año='" & CGridP.Text(pFila, vCNumP).ToString.Split("-")(0) & "' and serie='" & CGridP.Text(pFila, vCNumP).ToString.Split("-")(1) & "' and numero='" & CGridP.Text(pFila, vCNumP).ToString.Split("-")(2) & "'"
                If lsTablas(iCPCli).Ejecuta_SQL_Conexion(vSQL) = True Then
                    CGridP.Text(pFila, vCExp) = "0"
                    GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCExp) = imageList1.Images(0)
                    GridPedidos.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCExp) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Else
                    sbERRORES(lsTablas(iCPCli), Name, "[vSQL=" & vSQL & "]")
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalleLinea(pFila As Short)
        Dim vLeerNSeries As Boolean = False
        Dim vTabla As String = ""

        Try
            If pFila < 0 Then Exit Sub

            If GridDetalle.Rows <= 1 Then Exit Sub 'D4-209

            If GridDetalle(pFila, vCRefD) = "" Then Exit Sub

            If GridDetalle(pFila, vCRefD) = "." Or GridDetalle(pFila, vCRefD) = "NR" Then
                vLeerNSeries = False
            Else
                Select Case GridDetalle(pFila, vCTipoD)
                    Case strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros
                        vLeerNSeries = True
                        vTabla = lsTablas(iPCo).Tabla_Parseada

                    Case strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros
                        vLeerNSeries = True
                        vTabla = lsTablas(iEmi).Tabla_Parseada

                    Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado
                        '---- D2-250 ----------------------------
                        'vLeerNSeries = True
                        vLeerNSeries = vConfig.Lectura_Carenado_Requerida
                        '----------------------------------------
                        vTabla = lsTablas(iCar).Tabla_Parseada

                    Case Else
                        vLeerNSeries = False
                End Select
            End If

            '---- leer numeros de serie -------------
            If vLeerNSeries = True Then
                sbLeerNSeries(GridDetalle(pFila, vCNPedD), GridDetalle(pFila, vCLPedD), vTabla)
            Else
                If GridDetalle(pFila, vCRefD) = "." Then
                    pnCantPreparada.Visible = False
                    pnNSeries.Visible = False
                Else
                    pnCantPreparada.Visible = True
                    pnNSeries.Visible = False
                    aNum(0).Value = GridDetalle(pFila, vCPrepD)
                End If
            End If
            '----------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[pFila=" & pFila & "][GridDetalle.Rows=" & GridDetalle.Rows & "] - " & ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarLinea(pFila As Short)
        Dim vSQL As String = ""
        Dim vFiltro As String = ""
        Dim vTabla As String = ""
        Dim vQuitados As Short = 0 'cantidad de Nseries a quitados

        '============================================================
        'NOMBRE DE LA TABLA A ACTUALIZAR
        '============================================================
        Try

            Select Case GridDetalle(pFila, vCTipoD)
                Case strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros
                    vTabla = lsTablas(iPCo).Tabla_Parseada

                Case strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros
                    vTabla = lsTablas(iEmi).Tabla_Parseada

                Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado
                    vTabla = lsTablas(iCar).Tabla_Parseada
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Nombre de tabla a actualizar] - " & ex.ToString)
            Exit Sub
        End Try
        '============================================================



        '============================================================
        'CREAR SENTENCIA SQL PARA ACTUALIZAR
        '============================================================
        Try

            If pnNSeries.Visible = True Then
                vSQL = "UPDATE " & vTabla & " SET NPedido='', LPedido='0', Palet='0' WHERE "
                For r As Short = 1 To GridNSeries.Rows - 1
                    If CGridS.Text(r, vCxS) = "1" Then
                        vQuitados = vQuitados + 1
                        If vFiltro <> "" Then vFiltro = vFiltro & " or "
                        vFiltro = vFiltro & "NSerie='" & GridNSeries(r, vCNSerS) & "'"
                    End If
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Creando sentencia SQL para actualizar][pFila=" & pFila & "] - " & ex.ToString)
            Exit Sub
        End Try
        '============================================================



        '============================================================
        'ACTUALIZAR LINEA
        '============================================================
        Try
            If pnNSeries.Visible = True Then
                vSQL = vSQL & vFiltro
                If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = True Then
                    '---- actualizar Catnidad preparada de la línea --------------
                    '(actualmente la cantidad preparada de productos con Nserie solo se actualiza al crear el albaran. Lo ideal sería actualizarla al preparar la expedición desde la pistola.)
                    fnActualizarLineaPedidoCliente(GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(0), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(1), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(2), SDbl(GridDetalle(pFila, vCLPedD)), "", vQuitados * -1)
                    '-------------------------------------------------------------

                    sbLeerDetalle(GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(0), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(1), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(2))
                    aBtn(2).Visible = False
                Else
                    sbERRORES(lsTablas(iEmi), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iEmi).ErrorDesc)
                End If
            Else
                If fnActualizarLineaPedidoCliente(GridDetalle(GridDetalle.Row, vCNPedD).ToString.Substring(0, 4), GridDetalle(GridDetalle.Row, vCNPedD).ToString.Substring(4, 3), GridDetalle(GridDetalle.Row, vCNPedD).ToString.Substring(7, 6), GridDetalle(GridDetalle.Row, vCLPedD), "", aNum(0).Value - SDbl(GridDetalle(GridDetalle.Row, vCPrepD))) <> -1 Then
                    GridDetalle(pFila, vCPrepD) = aNum(0).Value
                    MsgBox("Línea actualizada.", MsgBoxStyle.Information)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizando línea][pFila=" & pFila & "] - " & ex.ToString)
        End Try
        '============================================================

    End Sub

#End Region

End Class
