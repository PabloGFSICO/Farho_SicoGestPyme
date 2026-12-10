Public Class frmHistoricoExpediciones

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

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
    '================================================    

    '================================================
    'Declaraciones para Grid de 'Pedidos'
    '================================================    
    Dim CGridP As New SicoClasesNET2013.clsGrid()
    Dim vCPFac As Short = 0 'columna PreFacturado
    Dim vCFecP As Short = 1 'Columna fecha documento
    Dim vCSuPedP As Short = 2 'columna SuPedido
    Dim vCNumP As Short = 3 'Columna Numero documento (TipoDoc-serie-numero)
    Dim vCNomP As Short = 4 'nombre destinatario
    Dim vCATraP As Short = 5 'agencia transporte
    Dim vCTraP As Short = 6 'Columna tramitado por
    Dim vCAñoTabla As Short = 7 'año tabla documento
    Dim vCCodCliP As Short = 8 'cod.cliente
    Dim vCNPedido As Short = 9 'nº pedido
    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridD As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Short = 0 'Columna Referencia Detalle
    Dim vCDesD As Short = 1 'Columna Descripción Detalle
    Dim vCUniD As Short = 2 'Columna Unidades Detalle pedido
    Dim vCNPedD As Short = 3 'Nº pedido
    Dim vCLPedD As Short = 4 'Linea pedido
    Dim vCTipoD As Short = 5 'tipo producto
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
                Case 0 'reimprimir documentacion
                    vTraspasa = GridPedidos.get_TextMatrix(GridPedidos.Row, vCCodCliP) & "|" & GridPedidos.get_TextMatrix(GridPedidos.Row, vCNPedido) & "|" & GridPedidos.get_TextMatrix(GridPedidos.Row, vCNumP)
                    vTraspasa1 = GridPedidos.get_TextMatrix(GridPedidos.Row, vCAñoTabla)

                    AbreForm(frmEntregaExpedicion, True)
                    frmEntregaExpedicion.Dispose()



                Case 1 'cerrar
                    Close()



                Case 2 'ejecutar
                    sbLeerPedidos()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

            sbLeerDetalle(GridPedidos(e.NewRange.r1, vCAñoTabla), GridPedidos(e.NewRange.r1, vCNumP).ToString.Split("-")(0), GridPedidos(e.NewRange.r1, vCNumP).ToString.Split("-")(1), GridPedidos(e.NewRange.r1, vCNumP).ToString.Split("-")(2), GridPedidos(e.NewRange.r1, vCNPedido))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid DETALLE"

    Private Sub GridDetalle_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDetalle.AfterRowColChange
        Dim vFila As Short = e.NewRange.r1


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

            FocoG.Left = FocoG.Width * -1

            If fnAbrirTablas() = False Then vSalir = True

            vTraspasa = ""

            sbConfiguraTitulosGrid_Pedidos()
            sbConfiguraTitulosGrid_Detalle()
            sbConfiguraTitulosGrid_NSeries()

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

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

#End Region

#Region "Procedimientos"
    Private Sub sbLeerNSeries(pNPedido As String, pLPedido As Long, pTabla As String)
        Dim vSQL As String = ""
        Dim vLineaGrid As Integer = 0

        CGridS.Borra_Grid()
        GridNSeries.Rows = 1000000
        GridNSeries.BeginUpdate()

        pnNSeries.Visible = True

        Try

            vSQL = "select NSerie from " & pTabla & " where NPedido='" & pNPedido.Replace("-", "") & "' and LPedido=" & pLPedido & " and NDocumento='" & GridPedidos(GridPedidos.Row, vCAñoTabla) & GridPedidos(GridPedidos.Row, vCNumP).ToString.Replace("-", "") & "' ORDER BY NSERIE"
            lsTablas(iEmi).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iEmi).Lector) = False Then
                Do Until lsTablas(iEmi).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridNSeries(vLineaGrid, vCNSerS) = lsTablas(iEmi).Lector("NSerie")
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
            '                      0          1         2        3        4           5
            CGridD.Titulos = "Referencia|Descripción|Cantidad|NPedido|LineaPedido|TipoProducto"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2
            CGridD.NumCar = "020040008"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                       
            CGridD.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 012
            CGridD.Alinear = "001"
            CGridD.AlinearCab = "001"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   012
            CGridD.TipoCampo = "AAN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 6
            CGridD.ColInvisible = 3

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
            '                    0     1        2          3           4          5           6           7        8          9
            'CGridP.Titulos = "PreFacturado|Fecha|Nº Documento|Destinatario|Transporte|Tramitado por|NPedido|AñoTabla|Cod.Cliente"
            CGridP.Titulos = "PreFac|Fecha|Nº Pedido|Nº Documento|Destinatario|Transporte|Tramitado por|AñoTabla|Cod.Cliente|NPedido"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4  5  6
            CGridP.NumCar = "002010020012040025012"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4 5 6
            CGridP.Decimales = "00000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123456
            CGridP.Alinear = "2202000"
            CGridP.AlinearCab = "2202000"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123456
            CGridP.TipoCampo = "AFAAAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridP.NumCol = 10
            CGridP.ColInvisible = 3

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGridP.ColorLineaPar = Color.White
            CGridP.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------

            CGridP.Config_Grid()

            GridPedidos.ExtendLastCol = True
            GridPedidos.ScrollBars = ScrollBars.Both

            GridPedidos.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            '-----------------------------------------------------------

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
            CGridS.Titulos = "Nº de Serie"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0
            CGridS.NumCar = "015"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0
            CGridS.Decimales = "00"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0
            CGridS.Alinear = "0"
            CGridS.AlinearCab = "0"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0
            CGridP.TipoCampo = "A"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridS.NumCol = 1
            CGridS.ColInvisible = 0

            CGridS.Config_Grid()

            GridNSeries.ExtendLastCol = True
            GridNSeries.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalle(ByVal pAnoTabla As String, ByVal pTipoDoc As String, ByVal pSerieDoc As String, ByVal pNumeroDoc As String, pNPedido As String)
        Dim vLineaGrid As Short = 0
        Dim vTabla As String = Replace(lsTablas(Idet).Tabla, vAnoCurso, pAnoTabla)
        Dim vAliasTabla As String = "d"
        '------------
        'Dim vSQLTipoProducto As String = "isnull((select (Tipo+'-'+SubTipo) FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=" & vAliasTabla & ".referencia),'-')"
        Dim vSQLTipoProducto As String = fnSQLTipoSubTipoArticulo(vAliasTabla & ".referencia")
        '------------
        Dim vFiltroTipoProducto As String = "(" & vSQLTipoProducto & "='" & strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros & "' OR " & vSQLTipoProducto & "='" & strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros & "' OR " & vSQLTipoProducto & "='" & strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado & "')"

        '--- D1-125 ---------------------------
        '(Se quita filtro de TipoProducto)
        'Dim vSQL As String = "select referencia, descripcion," & vSQLTipoProducto & " as TipoProducto,unidades,uniEntre,CantPrep," & vSQLCantidadPreparada & ",Linea FROM [" & vTabla & "] " & vAliasTabla & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and Año='" & pAnoPed & "' and " & vFiltroTipoProducto & " AND (unidades=0 or (unidades<>0 and uniEntre<unidades)) ORDER BY Linea"
        Dim vSQL As String = "select referencia, descripcion," & vSQLTipoProducto & " as TipoProducto,unidades,Linea FROM [" & vTabla & "] " & vAliasTabla & " WHERE TipoDoc='" & pTipoDoc & "' and serie='" & pSerieDoc & "' and Numero='" & pNumeroDoc & "' ORDER BY Linea"
        '--------------------------------------

        vLeyendoDetalle = True

        CGridD.Borra_Grid()
        GridDetalle.ScrollBars = ScrollBars.None
        GridDetalle.EndUpdate()
        GridDetalle.Rows = 100000
        GridDetalle.BeginUpdate()

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), Idet)

        Try
            lsTablasLocal(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                Do Until lsTablasLocal(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridDetalle(vLineaGrid, vCRefD) = lsTablasLocal(iAux1).Lector("referencia")
                    GridDetalle(vLineaGrid, vCDesD) = lsTablasLocal(iAux1).Lector("descripcion")
                    If lsTablasLocal(iAux1).Lector("referencia") = "." Then
                        GridDetalle(vLineaGrid, vCUniD) = ""
                    Else
                        GridDetalle(vLineaGrid, vCUniD) = lsTablasLocal(iAux1).Lector("unidades")
                    End If

                    GridDetalle(vLineaGrid, vCNPedD) = pNPedido
                    GridDetalle(vLineaGrid, vCLPedD) = lsTablasLocal(iAux1).Lector("linea")
                    GridDetalle(vLineaGrid, vCTipoD) = lsTablasLocal(iAux1).Lector("TipoProducto")
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))

        GridDetalle.EndUpdate()
        GridDetalle.Rows = vLineaGrid + 1

        sbLeerDetalleLinea(1)

        vLeyendoDetalle = False

    End Sub

    Private Sub sbLeerPedidos()
        Dim vLineaGrid As Short = 0
        'Dim vSQLNomCliente As String = "isnull((select NombreComercial FROM " & lsTablas(iCli).Tabla_Parseada & " WHERE codigo=c.cliente ),'') as NomCliente"
        Dim vSQLNPedido As String = ""
        Dim vSQL As String = ""
        Dim vFiltro As String = "(TipoDoc='B' or TipoDoc='T') and Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
        Dim vSQLNombreVendedor As String = "isnull((select Nombre from " & lsTablas(iVen).Tabla_Parseada & " WHERE codigo=c.vendedor),'') as NombreVendedor"

        pnNSeries.Visible = False

        CGridP.Borra_Grid()
        GridPedidos.ScrollBars = ScrollBars.None
        GridPedidos.EndUpdate()
        GridPedidos.Rows = 100000
        GridPedidos.BeginUpdate()

        '==========================================================================================
        'RECORRER DISINTOS AÑOS DE CONSULTA
        '==========================================================================================
        Dim vTablaConsulta As String = ""
        Dim vTablaDet As String = ""

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), Icab)

        For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
            vTablaConsulta = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"
            vTablaDet = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla) & "]"

            If fnExisteTabla(vTablaConsulta) = True Then
                vSQLNPedido = "isnull((select top 1 (AnoPedido+'-'+NumPedido) as NPedido FROM " & vTablaDet & " WHERE TipoDoc=c.TipoDoc and Serie=c.serie and numero=c.numero and NumPedido<>''),'') as NPedido"
                vSQL = "select PreFacturado, cliente, vendedor, " & vSQLNombreVendedor & ", Nombre, (TipoDoc + '-' + serie + '-' + numero) as NDocumento, Fecha, " & vSQLNPedido & ", EnviadoPor, Pedido as SuPedido FROM " & vTablaConsulta & " c WHERE " & vFiltro & " ORDER BY Fecha,Serie,Numero"

                Try
                    lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                        Do Until lsTablasLocal(iAux1).Lector.Read = False
                            If lsTablasLocal(iAux1).Lector("NPedido") <> "" Then 'Solo se cargan los documentos con NPedido 'D1-221
                                vLineaGrid = vLineaGrid + 1

                                GridPedidos(vLineaGrid, vCPFac) = IIf(lsTablasLocal(iAux1).Lector("PreFacturado") = True, "SI", "NO")
                                GridPedidos(vLineaGrid, vCFecP) = fnValidaFecha(lsTablasLocal(iAux1).Lector("fecha"), SentidoFecha.F_Leer)
                                GridPedidos(vLineaGrid, vCSuPedP) = lsTablasLocal(iAux1).Lector("SuPedido")
                                GridPedidos(vLineaGrid, vCNumP) = lsTablasLocal(iAux1).Lector("NDocumento")
                                GridPedidos(vLineaGrid, vCNomP) = lsTablasLocal(iAux1).Lector("Nombre") 'Cliente particular
                                GridPedidos(vLineaGrid, vCATraP) = lsTablasLocal(iAux1).Lector("EnviadoPor")
                                GridPedidos(vLineaGrid, vCTraP) = lsTablasLocal(iAux1).Lector("NombreVendedor")
                                GridPedidos(vLineaGrid, vCAñoTabla) = a
                                GridPedidos(vLineaGrid, vCCodCliP) = lsTablasLocal(iAux1).Lector("cliente")
                                GridPedidos(vLineaGrid, vCNPedido) = lsTablasLocal(iAux1).Lector("NPedido")
                            End If
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
                End Try

                lsTablasLocal(iAux1).Lector_Cerrar()
            End If
        Next
        '==========================================================================================

        fnCierraTablaAux(lsTablasLocal(iAux1))

        GridPedidos.EndUpdate()
        GridPedidos.Rows = vLineaGrid + 1
        GridPedidos.ScrollBars = ScrollBars.Both

        If GridPedidos.Rows > 1 Then
            sbLeerDetalle(GridPedidos(GridPedidos.Row, vCAñoTabla), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(0), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(1), GridPedidos(GridPedidos.Row, vCNumP).ToString.Split("-")(2), GridPedidos(GridPedidos.Row, vCNPedido))
        Else
            sbBorrarDetalle()
        End If

        GridPedidos.Focus()

    End Sub

    Private Sub sbLeerDetalleLinea(pFila As Short)
        Dim vLeerNSeries As Boolean = False
        Dim vTabla As String = ""



        Try
            If pFila < 0 Then Exit Sub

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
                        '---- D2-250 ---------------------------------------
                        'vLeerNSeries = True
                        vLeerNSeries = vConfig.Lectura_Carenado_Requerida
                        '---------------------------------------------------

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
                    pnNSeries.Visible = False
                Else
                    pnNSeries.Visible = False
                End If
            End If
            '----------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As EventArgs) Handles FocoG.Enter

        sbLeerPedidos()

    End Sub


#End Region

End Class
