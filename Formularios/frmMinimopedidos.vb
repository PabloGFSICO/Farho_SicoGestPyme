Imports C1.Win.C1FlexGrid
Public Class frmMinimopedidos

#Region "Definiciones"
    Dim vStock As Double = 0
    Dim vCancela_Impresion As Boolean
    Dim vValorAlmacen As New ComboBox

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================
    'Declaraciones para Grid Proveedores
    '================================================    
    Dim CGridPro As New SicoClasesNET2013.clsGrid()
    Dim vCCodP As Integer = 0 'Col. Codigo Proveedor
    Dim vCNomP As Integer = 1 'Col. Nombre Proveedor
    '================================================

    '================================================
    'Declaraciones para Grid Articulos
    '================================================    
    Dim CGridArt As New SicoClasesNET2013.clsGrid()
    Dim vCRefA As Integer = 0 'Col. Referencia
    Dim vCDesA As Integer = 1 'Col. Descripción
    Dim vCActA As Integer = 2 'Col. Stock Actual
    Dim vCMinA As Integer = 3 'Col. stock mínimo
    Dim vCMaxA As Integer = 4 'Col. stock máximo
    Dim vCBajA As Integer = 5 'Col. bajo mínimo
    Dim vCRecA As Integer = 6 'Col. stock recibir
    Dim vCPedA As Integer = 7 'Col. stock a pedir
    Dim vCPedi As Integer = 8 'Col. Marcar como pedido
    '================================================

    Dim vNodos As New List(Of Integer)
    Dim vRef As String = ""
    Dim L1, L2 As String
    Dim vDescriProveedor, vAñoPedido, vSeriePedido, vNumeroPedido, vCodPro, vCodVen As String
    Dim TestArray() As String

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
                Case 0 ' Marca todos
                    Marca_Todos()
                Case 1 ' Desmarca Todos
                    Desmarca_Todos()
                Case 2 'Ejecuta proceso
                    sbCargarArticulos()

                Case 3 'Graba para pedidos
                    sbLecturaSeleccionado()
                    Close()
                    Exit Select

                Case 4 'SALIR                                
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

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGridArt = Nothing
            vSQLLectura = Nothing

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
            Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
            Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
            Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
            Me.Left = frmMenu.PanelIzquierdo_Ancho + 5
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            
            TestArray = Split(vClavePasa.Trim, "|")
            vDescriProveedor = TestArray(0)
            vAñoPedido = TestArray(1)
            vSeriePedido = TestArray(2)
            vNumeroPedido = TestArray(3)
            vCodPro = TestArray(4)
            vCodVen = TestArray(5)



            lbArticulos.Text = lbArticulos.Text & " " & vDescriProveedor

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

        sbConfiguraTitulosGridArticulos()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region



    '=======================================================================================================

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
    Private Function fnConstruirSQLArticulos() As String
        Dim vSQL As String = ""

        fnConstruirSQLArticulos = ""

        Try

            '=====================================================================================================================
            'COMPONER SENTENCIA SQL
            'FILTRAR SEGUN CONTROL DE STOCK (UNIDADES/KG)
            '=====================================================================================================================
            '---- Subconsultas -----------------
            Dim vSQLPendRecibir As String = "(select sum(Unidades-UniRecep)"
            vSQLPendRecibir = vSQLPendRecibir & " FROM " & lsTablas(iDPPro).Tabla_Parseada & " d WHERE Situacion='0' and d.Referencia=a.Referencia group by Referencia) as PendienteRecibir"
            Dim vSQLStock As String = fnSQLStockActual("", "", "", False, "") & " as StockActual"
            '-----------------------------------            

            vSQL = "SELECT a.Referencia, a.Descripcion, a.Minimo as StockMinimo, a.Maximo as StockMaximo, " & vSQLPendRecibir & ", " & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " a WHERE a.Obsoleto<>'S' AND a.Proveedor='" & vCodPro & "' ORDER BY a.Referencia"
            '=====================================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        fnConstruirSQLArticulos = vSQL

    End Function


    Private Sub sbCargarArticulos()
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, iArt, Me.Name)
        Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader(fnConstruirSQLArticulos())

        CGridArt.Borra_Grid()

        Cursor = Cursors.WaitCursor

        '-------------------------------------------
        GridArt.ScrollBars = ScrollBars.None
        GridArt.EndUpdate()
        GridArt.Rows = 200000
        GridArt.BeginUpdate()

        Try
            If IsNothing(vReaderSQL) = False Then
                Dim vCambioRef As String = ""
                Do Until vReaderSQL.Read = False
                    vLineaGrid = vLineaGrid + 1

                    vStock = fnCalculoDecimales(vReaderSQL("StockActual"), vDecimales.Unidades)

                    '==============================================================================
                    'Cargar línea de Referencia
                    '==============================================================================
                    vCambioRef = vReaderSQL("referencia")
                    GridArt(vLineaGrid, vCRefA) = vReaderSQL("referencia")
                    GridArt(vLineaGrid, vCDesA) = vReaderSQL("descripcion")
                    GridArt(vLineaGrid, vCActA) = vStock

                    GridArt(vLineaGrid, vCMinA) = 0
                    If IsDBNull(vReaderSQL("StockMinimo")) = False Then
                        GridArt(vLineaGrid, vCMinA) = vReaderSQL("StockMinimo")
                    End If

                    GridArt(vLineaGrid, vCMaxA) = 0
                    If IsDBNull(vReaderSQL("StockMaximo")) = False Then
                        GridArt(vLineaGrid, vCMaxA) = vReaderSQL("StockMaximo")
                    End If

                    GridArt(vLineaGrid, vCBajA) = 0
                    If vStock < vReaderSQL("StockMinimo") Then
                        GridArt(vLineaGrid, vCBajA) = vReaderSQL("StockMinimo") - vStock
                    End If

                    GridArt(vLineaGrid, vCRecA) = 0
                    If IsDBNull(vReaderSQL("PendienteRecibir")) = False Then
                        GridArt(vLineaGrid, vCRecA) = vReaderSQL("PendienteRecibir")
                    End If

                    '---- Calcular stock A Pedir ---------------                        
                    GridArt(vLineaGrid, vCPedA) = 0
                    If GridArt(vLineaGrid, vCRecA) - GridArt(vLineaGrid, vCBajA) < 0 Then
                        GridArt(vLineaGrid, vCPedA) = (GridArt(vLineaGrid, vCRecA) - GridArt(vLineaGrid, vCBajA)) * -1
                    End If
                    '-------------------------------------

                    GridArt.set_Cell(Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCPedi, imageList1.Images(0))
                    GridArt.set_Cell(Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCPedi, Classic.PictureAlignmentSettings.flexPicAlignCenterCenter)
                Loop

                GridArt.EndUpdate()
                GridArt.Tree.Column = 0
                GridArt.Rows = vLineaGrid + 1
                If GridArt.Rows > CGridArt.NumLineas Then GridArt.ScrollBars = ScrollBars.Vertical


                vReaderSQL.Close()
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vReaderSQL) = False Then
            If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
        End If

        Cursor = Cursors.Default

    End Sub


    Private Sub sbConfiguraTitulosGridArticulos()

        Try
            CGridArt.Tabla = GridArt
            CGridArt.Forma = Me
            CGridArt.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridArt.MostrarCeroEnColumnas = ""
            CGridArt.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridArt)

            Dim vNLineas As Integer = Int(pnGridArt.Height / GridArt.get_RowHeight(1))
            CGridArt.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                       0          1          2      3     4         5        6       7      
            CGridArt.Titulos = "Referencia|Descripción|Actual|Mínimo|Máximo|Bajo Mínimo|Recibir|A Pedir| Pedir "



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5  6  7
            CGridArt.NumCar = "020040010010010010010010001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1                          2                                              3                                            4                                               5                                            6                                                     7                  
            CGridArt.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345678
            CGridArt.Alinear = "001111112"
            CGridArt.AlinearCab = "222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345678
            CGridArt.TipoCampo = "AANNNNNNA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridArt.NumCol = 9
            CGridArt.ColInvisible = 0

            CGridArt.Config_Grid()

            '---- Colocar label Stock ------------------------------------
            lbStock.Left = GridArt.ColumnCollection(vCActA).Left
            lbStock.Width = GridArt.ColumnCollection(vCActA).Width + GridArt.ColumnCollection(vCMinA).Width + GridArt.ColumnCollection(vCMaxA).Width + 1
            lbPendiente.Left = GridArt.ColumnCollection(vCRecA).Left
            lbPendiente.Width = GridArt.ColumnCollection(vCRecA).Width
            '-------------------------------------------------------------

            '---- Ancho Grid --------------------------------------------
            GridArt.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GridArt.Cols - (CGridArt.ColInvisible + 1)
                vAncho = vAncho + GridArt.ColumnCollection(i).Width
            Next
            GridArt.Width = vAncho + 18
            '------------------------------------------------------------
            CGridArt.ListaDeImagenes(8, imageList1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLecturaSeleccionado()
        Dim vNLinea As Integer = 100
        Dim vTotLinea As Double = 0
        Cursor = Cursors.WaitCursor
        Application.DoEvents()

        Try

            '=====================================================================================================
            'Leer Grid Articulos
            '=====================================================================================================

            For r As Integer = 1 To GridArt.Rows - 1
                If CGridArt.Text(r, 8) = "1" Then
                    lsTablas(iDPPro).AddNew()
                    lsTablas(iDPPro).Fila("Serie") = vSeriePedido
                    lsTablas(iDPPro).Fila("Numero") = vNumeroPedido
                    lsTablas(iDPPro).Fila("Año") = vAñoPedido
                    lsTablas(iDPPro).Fila("Linea") = vNLinea
                    lsTablas(iDPPro).Fila("Situacion") = "0" 'PENDIENTE DE RECIBIR            
                    lsTablas(iDPPro).Fila("Referencia") = GridArt.get_TextMatrix(r, 0)
                    lsTablas(iDPPro).Fila("Descripcion") = GridArt.get_TextMatrix(r, 1)
                    lsTablas(iDPPro).Fila("Unidades") = GridArt.get_ValueMatrix(r, 7)
                    lsTablas(iArt).GetEqual("Referencia='" & GridArt.get_TextMatrix(r, 0) & "'")
                    If lsTablas(iArt).Status = 0 Then
                        lsTablas(iDPPro).Fila("Precio") = lsTablas(iArt).Fila("UltimoCosto")
                        lsTablas(iDPPro).Fila("RefProveedor") = lsTablas(iArt).Fila("RefProveedor")
                        lsTablas(iDPPro).Fila("NetoUnitario") = lsTablas(iArt).Fila("UltimoCosto")
                        vTotLinea = fnCalculoDecimales(GridArt.get_ValueMatrix(r, 7) * lsTablas(iArt).Fila("UltimoCosto"), vDecimales.TotLineaVenta.ToString)
                    Else
                        lsTablas(iDPPro).Fila("Precio") = 0
                        lsTablas(iDPPro).Fila("RefProveedor") = ""
                        lsTablas(iDPPro).Fila("NetoUnitario") = 0
                        vTotLinea = 0
                    End If
                    lsTablas(iDPPro).Fila("Dto1") = 0
                    lsTablas(iDPPro).Fila("Dto2") = 0
                    lsTablas(iDPPro).Fila("Dto3") = 0
                    lsTablas(iDPPro).Fila("Dto4") = 0
                    lsTablas(iDPPro).Fila("TotalLinea") = vTotLinea
                    lsTablas(iDPPro).Fila("FechaEntrega") = 0
                    lsTablas(iDPPro).Fila("UniRecep") = 0
                    lsTablas(iDPPro).Fila("Fecha1Recep") = 0
                    lsTablas(iDPPro).Fila("FechaUltRecep") = 0
                    lsTablas(iDPPro).Fila("Proveedor") = vCodPro
                    lsTablas(iDPPro).Fila("Vendedor") = vCodVen
                    lsTablas(iDPPro).Fila("Oferta") = ""

                    lsTablas(iDPPro).Insert()

                    If lsTablas(iDPPro).Status <> 0 Then
                        sbERRORES(lsTablas(iDPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit For
                    End If

                    vNLinea = vNLinea + 100

                End If

            Next


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        Cursor = Cursors.Default

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGridArt.Borra_Grid()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Sub Marca_Todos()

        If GridArt.Rows < 1 Then Exit Sub

        Cursor = Cursors.WaitCursor
        Application.DoEvents()
        Try

            For I = 1 To GridArt.Rows - 1
                CGridArt.Text(I, 8) = "1"
            Next I

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default
    End Sub

    Sub Desmarca_Todos()

        If GridArt.Rows < 1 Then Exit Sub

        Cursor = Cursors.WaitCursor
        Application.DoEvents()

        Try
            For I = 1 To GridArt.Rows - 1
                CGridArt.Text(I, 8) = "0"
            Next I

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Private Sub GridArt_DoubleClick(sender As Object, e As EventArgs) Handles GridArt.DoubleClick
        Try

            If GridArt.Rows < 1 Then Exit Sub

            Select Case GridArt.Col
                Case 8
                    If CGridArt.Text(GridArt.Row, GridArt.Col).ToString = "0" Then
                        CGridArt.Text(GridArt.Row, GridArt.Col) = "1"
                    ElseIf CGridArt.Text(GridArt.Row, GridArt.Col).ToString = "1" Then
                        CGridArt.Text(GridArt.Row, GridArt.Col) = "0"
                    End If
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub


#End Region

End Class
