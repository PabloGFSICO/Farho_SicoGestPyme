Public Class frmNecesidadesCompra

#Region "Definiciones"
    Dim peImpr As ePermisosEspeciales

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vCancela_Impresion As Boolean
    Dim vValorAlmacen As New ComboBox
    Dim vReg As DataRow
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
    '================================================

    Dim vNodos As New List(Of Integer)
    Dim vRef As String = ""
    Dim L1, L2 As String
    Dim vStockAlmacen As Double = 0
    Dim vStock As Double = 0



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
                Case 0 'imprimir todo
                    If aCbo(0).SelectedIndex = 0 Then aCbo(0).Focus() : Exit Sub
                    sbLectura()



                Case 1 'imprimir proveedor seleccionado
                    If aCbo(0).SelectedIndex = 0 Then aCbo(0).Focus() : Exit Sub
                    sbLecturaSeleccionado()



                Case 2 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Ejecutar consulta
                    sbCargarProveedores(vValorAlmacen.Items(aCbo(0).SelectedIndex))
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Combo"

    Private Sub Me_aCbo_SelectedValueChanged(sender As Object, e As System.EventArgs) Handles Me.aCbo_SelectedValueChanged

        If aCbo(0).SelectedIndex = 0 Then
            sbPoneBlancos(True)
        End If

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGridPro = Nothing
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

            sbMirarPermisosEspeciales()

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            sbInicializacionListado(LP)

            If fnAbrirTablas() = False Then vSalir = True

            FocoG.Left = FocoG.Width * -1

            '---- Cargar almacenes ---------------------------------------
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("(Seleccionar almacén)") : vValorAlmacen.Items.Add("")
            aCbo(0).Items.Add(" * - Todos los almacenes") : vValorAlmacen.Items.Add("*")
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        aCbo(0).Items.Add(lsTablas(iAlm).Fila("codigo") & " - " & lsTablas(iAlm).Fila("Nombre")) : vValorAlmacen.Items.Add(lsTablas(iAlm).Fila("codigo"))
                    End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            aCbo(0).SelectedIndex = 0
            '-------------------------------------------------------------

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGridProveedores()
        sbConfiguraTitulosGridArticulos()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid Proveedores (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GridProveedores_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridPro.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GridPro.get_TextMatrix(e.NewRange.r1, vCCodP) & GridPro.get_TextMatrix(e.NewRange.r1, vCNomP) <> "" Then
                Cursor = Cursors.WaitCursor
                sbCargarArticulos(vValorAlmacen.Items(aCbo(0).SelectedIndex), GridPro.get_TextMatrix(e.NewRange.r1, vCCodP).Trim)
                Cursor = Cursors.Default
            Else
                CGridArt.Borra_Grid()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
        GridArt.Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(3, 4) = True Then
                    LP.Impresora = vIMPRESORA_Seleccionada
                Else
                    LP.CancelaListado = True
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region
    Private Sub LP_DespuesSaltoPagina() Handles LP.DespuesSaltoPagina
        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, L1 & "-" & L2, "300000000C1", "", "10SNN", 0, False)
    End Sub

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

    Private Function fnConstruirSQLArticulos(pAlmacen As String, pProveedor As String) As String
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroOrigen As String = ""
        Dim vFiltroDestino As String = ""
        Dim vFiltroAlmacenTotal As String = ""
        Dim vSQL As String = ""

        fnConstruirSQLArticulos = ""

        Try

            '=====================================================================================================================
            'FILTRAR ALMACEN
            '=====================================================================================================================
            If pAlmacen = "*" Then
                vFiltroAlmacen = ""
                vFiltroOrigen = ""
                vFiltroDestino = ""
                vFiltroAlmacenTotal = ""
            Else
                vFiltroAlmacen = " AND Almacen='" & pAlmacen & "' "
                vFiltroDestino = " and Destino='" & pAlmacen & "'"
                vFiltroOrigen = " and Origen='" & pAlmacen & "'"
                vFiltroAlmacenTotal = vFiltroAlmacen
            End If
            '=====================================================================================================================

            '=====================================================================================================================
            'COMPONER SENTENCIA SQL
            'FILTRAR SEGUN CONTROL DE STOCK (UNIDADES/KG)
            '=====================================================================================================================
            Dim vSQLPendRecibir As String = "isnull((select sum(Unidades-UniRecep)"
            vSQLPendRecibir = vSQLPendRecibir & " FROM " & lsTablas(iDPPro).Tabla_Parseada & " d WHERE Situacion='0' and d.Referencia=a.Referencia group by Referencia),0) as PendienteRecibir"

            Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, False, "") & " as StockActual"
            vSQL = "SELECT a.Referencia, a.Descripcion, a.Minimo as StockMinimo, a.Maximo as StockMaximo,a.proveedor as Codpro, " & vSQLStock & "," & vSQLPendRecibir & " FROM " & lsTablas(iArt).Tabla_Parseada & " a WHERE a.Obsoleto<>'S' AND a.Proveedor='" & pProveedor & "' AND  a.referencia<>'NR'" & vFiltroAlmacen & " ORDER BY a.Referencia"
            '=====================================================================================================================            


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnConstruirSQLArticulos = vSQL

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCabecera(pTodos As Boolean)

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 8
            LP.Columnas(0) = 8
            LP.MuestraCero = False

            '---- Cargo los textos ----------------------------
            LP.Col(vCRefA, 0).Cabecera = "Referencia"
            LP.Col(vCRefA, 0).Caracteres = 20

            LP.Col(vCDesA, 0).Cabecera = "Descripción"
            LP.Col(vCDesA, 0).Caracteres = 50

            LP.Col(vCActA, 0).Cabecera = "Actual"
            LP.Col(vCActA, 0).Caracteres = 8
            LP.Col(vCActA, 0).Decimales = vDecimales.Unidades
            LP.Col(vCActA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCActA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCMinA, 0).Cabecera = "Mínimo"
            LP.Col(vCMinA, 0).Caracteres = 8
            LP.Col(vCMinA, 0).Decimales = vDecimales.Unidades
            LP.Col(vCMinA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCMinA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCMaxA, 0).Cabecera = "Máximo"
            LP.Col(vCMaxA, 0).Caracteres = 8
            LP.Col(vCMaxA, 0).Decimales = vDecimales.Unidades
            LP.Col(vCMaxA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCMaxA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCBajA, 0).Cabecera = "    Bajo Mínimo   "
            LP.Col(vCBajA, 0).Caracteres = 8
            LP.Col(vCBajA, 0).Decimales = vDecimales.Unidades
            LP.Col(vCBajA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCBajA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCRecA, 0).Cabecera = "Recibir"
            LP.Col(vCRecA, 0).Caracteres = 8
            LP.Col(vCRecA, 0).Decimales = vDecimales.Unidades
            LP.Col(vCRecA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCRecA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCPedA, 0).Cabecera = "A Pedir"
            LP.Col(vCPedA, 0).Caracteres = 8
            LP.Col(vCPedA, 0).Decimales = vDecimales.Unidades
            LP.Col(vCPedA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCPedA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Stock|Pendiente", "0204|06")

            If vValorAlmacen.Items(aCbo(0).SelectedIndex) = "*" Then
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: Todos", "0000000000", "Consolas", "08SNN")
            Else
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & aCbo(0).Text, "0000000000", "Consolas", "08SNN")
            End If

            If pTodos = False Then
                If GridPro.get_TextMatrix(GridPro.Row, vCCodP) = "" Then
                    LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor: " & GridPro.get_TextMatrix(GridPro.Row, vCNomP), "0000000000", "Consolas", "08SNN")
                Else
                    LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor: " & GridPro.get_TextMatrix(GridPro.Row, vCCodP) & " - " & GridPro.get_TextMatrix(GridPro.Row, vCNomP), "0000000000", "Consolas", "08SNN")
                End If
            End If

            LP.Titulo = "ANALISIS DE NECESIDADES DE COMPRA"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCargarArticulos(pAlmacen As String, pProveedor As String)
        Dim vLineaGrid As Integer = 0
        vStockAlmacen = 0
        vStock = 0

        fnAbreTablaAux(iAux1, iArt, Me.Name)
        Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader(fnConstruirSQLArticulos(pAlmacen, pProveedor))

        If lsTablas(iAux1).Status <> 0 Then sbERRORES(lsTablas(iAux1), Name, "[pAlmacen=" & pAlmacen & "][pProveedor=" & pProveedor & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
        CGridArt.Borra_Grid()

        '---- Quitar los nodos ----------------------
        For i As Integer = 0 To GridArt.Rows - 1
            GridArt.set_IsSubtotal(i, False)
        Next
        vNodos.Clear()        
        '-------------------------------------------

        GridArt.ScrollBars = ScrollBars.None
        GridArt.EndUpdate()
        GridArt.Rows = 200000
        GridArt.BeginUpdate()

        Try
            If IsNothing(vReaderSQL) = False Then
                Dim vCambioRef As String = ""
                Do Until vReaderSQL.Read = False
                    If (vReaderSQL("StockMinimo") - vStock) > vReaderSQL("PendienteRecibir") Then
                        vLineaGrid = vLineaGrid + 1

                        vStock = vReaderSQL("StockActual")

                        GridArt(vLineaGrid, vCRefA) = vReaderSQL("referencia")
                        GridArt(vLineaGrid, vCDesA) = vReaderSQL("descripcion")

                        GridArt(vLineaGrid, vCActA) = 0
                        If vStock <> 0 Then
                            GridArt(vLineaGrid, vCActA) = vStock
                        End If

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

                        If aChk(0).Checked = True Then
                            Dim vArr() As Double = fnDameStockArray(vReaderSQL("referencia"))

                            If vArr.Length > 0 Then
                                '---- Configurar nodos --------------                        
                                GridArt.set_IsSubtotal(vLineaGrid, True)
                                GridArt.set_RowOutlineLevel(vLineaGrid, 0)
                                GridArt.set_IsCollapsed(vLineaGrid, False)

                                vNodos.Add(vLineaGrid) 'guardar el indice del Nodo, para cerrarlos cuando finalice la carga
                                '------------------------------------
                            End If

                            For i As Short = 0 To vArr.Length - 1
                                If vArr(i) <> 0 Then
                                    If vFiltroAlmacen = "" Or SDbl(vFiltroAlmacen) = i Then
                                        '==============================================================================
                                        'Cargar linea almacen
                                        '==============================================================================                    
                                        vLineaGrid = vLineaGrid + 1
                                        GridArt(vLineaGrid, vCRefA) = ""
                                        vReg = lsTablas(iAlm).LeerRegistro_GetRow(lsTablas(iAlm).Tabla, "Codigo='" & i.ToString.PadLeft(2, "0") & "'")
                                        If IsNothing(vReg) = False Then
                                            GridArt(vLineaGrid, vCDesA) = vReg("Nombre")
                                        Else
                                            GridArt(vLineaGrid, vCDesA) = ""
                                        End If
                                        GridArt(vLineaGrid, vCActA) = vArr(i)
                                        GridArt(vLineaGrid, vCMinA) = ""
                                        GridArt(vLineaGrid, vCMaxA) = ""
                                        GridArt(vLineaGrid, vCBajA) = ""
                                        GridArt(vLineaGrid, vCRecA) = ""
                                        GridArt(vLineaGrid, vCPedA) = ""
                                        '==============================================================================
                                    End If
                                End If
                            Next
                        End If
                    End If
                Loop

                GridArt.EndUpdate()
                GridArt.Tree.Column = 0
                GridArt.Rows = vLineaGrid + 1

                If GridArt.Rows > CGridArt.NumLineas Then GridArt.ScrollBars = ScrollBars.Vertical

                If aChk(0).Checked = True Then
                    '---- Cerrar los Nodos ------------------------
                    For i As Integer = 0 To vNodos.Count - 1
                        GridArt.set_IsCollapsed(vNodos(i), True)
                    Next
                    '----------------------------------------------
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vReaderSQL) = False Then
            If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
        End If

    End Sub

    Private Sub sbCargarProveedores(Almacen As String)
        Dim vLineaGrid As Integer = 0
        Dim vFiltroAlmacen As String

        Dim vFiltroDestino As String = ""
        Dim vFiltroOrigen As String = ""

        '=====================================================================================================================
        'FILTRAR ALMACEN
        '=====================================================================================================================
        If Almacen = "*" Then
            vFiltroAlmacen = ""
            vFiltroDestino = ""
            vFiltroOrigen = ""
        Else
            vFiltroAlmacen = " and Almacen='" & Almacen & "'"
            vFiltroOrigen = " and Origen='" & Almacen & "'"
            vFiltroDestino = " and Destino='" & Almacen & "'"
        End If
        '=====================================================================================================================



        '=====================================================================================================================
        'COMPONER SENTENCIA SQL
        '=====================================================================================================================
        '----------------------------------------------------------------------- #borrar# - 10/01/2020
        ''Stock Inicial        
        'Dim vSQLStockInicial As String = fnSQLStockInicial(vFiltroAlmacen)
        ''Total Ventas = Ventas - Abonos        
        'Dim vSQLVentas As String = fnSQLStockVentas(vFiltroAlmacen)
        ''Total Escandallo        
        'Dim vSQLEscandallo As String = fnSQLStockEscandallo(vFiltroAlmacen)
        ''Total Compras = Entradas - Salidas        
        'Dim vSQLCompras As String = fnSQLStockCompras(vFiltroAlmacen)
        ''---- Filtro para SQL de Traspasos entre almacenes ----------        
        'Dim vSQLTraspasos As String = fnSQLStockTraspasos(vFiltroOrigen, vFiltroDestino)
        ''------------------------------------------------------------
        '----------------------------------------------------------------------- #borrar# - 10/01/2020

        Dim vSQLStockActual As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, False, "")
        Dim vSQLNombreProveedor As String = "(SELECT NombreComercial FROM " & lsTablas(iPro).Tabla_Parseada & " WHERE Codigo=a.Proveedor) as NombreProveedor"
        Dim vSQL = "SELECT DISTINCT A.Proveedor, " & vSQLNombreProveedor & " FROM " & lsTablas(iArt).Tabla_Parseada & " A WHERE A.Obsoleto<>'S' GROUP BY A.Proveedor,a.referencia,a.minimo,a.actualizaalmacen HAVING " & vSQLStockActual & "-A.MINIMO<0 ORDER BY NombreProveedor"

        '=====================================================================================================================

        fnAbreTablaAux(iAux1, iPro, Me.Name)
        Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)        

        CGridPro.Borra_Grid()
        GridPro.ScrollBars = ScrollBars.None
        GridPro.EndUpdate()
        GridPro.Rows = 100000
        GridPro.BeginUpdate()

        Try
            If IsNothing(vReaderSQL) = False Then
                Do Until vReaderSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridPro(vLineaGrid, vCCodP) = vReaderSQL("Proveedor")
                    If IsDBNull(vReaderSQL("NombreProveedor")) Then
                        GridPro(vLineaGrid, vCNomP) = "(Sin Proveedor asignado)"
                    Else
                        GridPro(vLineaGrid, vCNomP) = vReaderSQL("NombreProveedor")
                    End If
                Loop

                GridPro.EndUpdate()

                If CGridPro.NumLineas > vLineaGrid + 1 Then
                    GridPro.Rows = CGridPro.NumLineas
                Else
                    GridPro.Rows = vLineaGrid + 1
                End If

                '---- scroll -------------------------
                If GridPro.Rows > CGridPro.NumLineas Then
                    GridPro.ScrollBars = ScrollBars.Vertical
                End If
                '------------------------------------

                GridPro.Row = 2
                GridPro.Row = 1 'se cambia de fila 2 a fila 1 para que salte "AfterRowColChange"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vReaderSQL) = False Then
            If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
        End If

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
            CGridArt.Titulos = "Referencia|Descripción|Actual|Mínimo|Máximo|Bajo Mínimo|Recibir|A Pedir"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5  6  7
            CGridArt.NumCar = "020040010010010010010010"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1                          2                                              3                                            4                                               5                                            6                                                     7                  
            CGridArt.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345678
            CGridArt.Alinear = "00111111"
            CGridArt.AlinearCab = "22222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345678
            CGridArt.TipoCampo = "AANNNNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridArt.NumCol = 8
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
            GridArt.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridProveedores()

        Try
            CGridPro.Tabla = GridPro
            CGridPro.Forma = Me
            CGridPro.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridPro.MostrarCeroEnColumnas = ""
            CGridPro.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridPro)

            CGridPro.NumLineas = 5

            ' Titulos: Cabeceras de la Grid            
            '                     0           1      
            CGridPro.Titulos = "Código|Nombre Proveedor"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1
            CGridPro.NumCar = "010060"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1
            CGridPro.Decimales = "000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01
            CGridPro.Alinear = "20"
            CGridPro.AlinearCab = "20"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01
            CGridPro.TipoCampo = "AA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPro.NumCol = 2
            CGridPro.ColInvisible = 0

            CGridPro.Config_Grid()

            '---- Ancho Grid --------------------------------------------            
            GridPro.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GridPro.Cols - (CGridPro.ColInvisible + 1)
                vAncho = vAncho + GridPro.ColumnCollection(i).Width
            Next
            GridPro.Width = vAncho + 18 '+18 = Ancho scroll)
            '------------------------------------------------------------

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera(True)
            If (vSQLLectura("StockMinimo") - vStock) > vSQLLectura("PendienteRecibir") Then
                If L1 = "" Then
                    L1 = vSQLLectura("proveedor") : L2 = vSQLLectura("NombrePro") & ""
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, L1 & "-" & L2, "300000000C1", "", "10SNN", 0, False)
                ElseIf L1 <> vSQLLectura("proveedor") Then
                    L1 = vSQLLectura("proveedor") : L2 = vSQLLectura("NombrePro") & ""
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, L1 & "-" & L2, "300000000C1", "", "10SNN", 0, False)
                End If
                LP.Col(vCRefA, 0).Detalle = vSQLLectura("referencia")
                LP.Col(vCDesA, 0).Detalle = vSQLLectura("descripcion")

                vStock = vSQLLectura("StockActual")

                LP.Col(vCActA, 0).Detalle = 0
                If vStock <> 0 Then
                    LP.Col(vCActA, 0).Detalle = vStock
                End If

                LP.Col(vCMinA, 0).Detalle = 0
                If IsDBNull(vSQLLectura("stockMinimo")) = False Then
                    LP.Col(vCMinA, 0).Detalle = vSQLLectura("stockMinimo")
                End If

                LP.Col(vCMaxA, 0).Detalle = 0
                If IsDBNull(vSQLLectura("stockMaximo")) = False Then
                    LP.Col(vCMaxA, 0).Detalle = vSQLLectura("stockMaximo")
                End If

                If vSQLLectura("StockMinimo") - -vStock <> 0 Then
                    LP.Col(vCBajA, 0).Detalle = vSQLLectura("tockMinimo") - vStock
                End If

                LP.Col(vCRecA, 0).Detalle = 0
                If IsDBNull(vSQLLectura("PendienteRecibir")) = False Then
                    LP.Col(vCRecA, 0).Detalle = vSQLLectura("PendienteRecibir")
                End If

                '---- Calcular stock A Pedir ---------------                        
                LP.Col(vCPedA, 0).Detalle = 0
                If LP.Col(vCRecA, 0).Value - LP.Col(vCBajA, 0).Value < 0 Then
                    LP.Col(vCPedA, 0).Detalle = (LP.Col(vCRecA, 0).Value - LP.Col(vCBajA, 0).Value) * -1
                End If
                '-------------------------------------------

                LP.ImprimeDetalle(0)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Pantalla = False

            '================================================================================
            ' Valores para que grabe el fichero log
            '================================================================================
            'Dim vEvento As New System.Diagnostics.StackTrace()
            'LP.GrabarLog = True
            'LP.ModuloLog = Name
            'LP.ProcedimientoLog = vEvento.GetFrame(1).GetMethod.Name '"sbLectura"
            'LP.AccionLog = "Consulta recepciones"
            'LP.UsuarioLog = vCodOper
            'LP.PathLog = vDirectorio & "\log"

            sbIniciarValoresLogLOPD(LP, Name, "Necesidades de compra", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If
            L1 = "" : L1 = ""
            '=====================================================================================================
            'Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            Dim vFiltroAlmacen As String = ""
            Dim vFiltroOrigen As String = ""
            Dim vFiltroDestino As String = ""
            Dim vFiltroAlmacenTotal As String = ""

            '---- FILTRAR ALMACEN -------------------------------------
            If vValorAlmacen.Items(aCbo(0).SelectedIndex) = "*" Then
                vFiltroAlmacen = " and almacen=al.almacen"
                vFiltroOrigen = ""
                vFiltroDestino = ""
                vFiltroAlmacenTotal = ""
            Else
                vFiltroAlmacen = " AND al.Almacen='" & vValorAlmacen.Items(aCbo(0).SelectedIndex) & "' "
                vFiltroAlmacen = " AND Almacen='" & vValorAlmacen.Items(aCbo(0).SelectedIndex) & "' "
                vFiltroDestino = " and Destino='" & vValorAlmacen.Items(aCbo(0).SelectedIndex) & "'"
                vFiltroOrigen = " and Origen='" & vValorAlmacen.Items(aCbo(0).SelectedIndex) & "'"
                vFiltroAlmacenTotal = vFiltroAlmacen
            End If

            '----------------------------------------------------------------------- #borrar# - 10/01/2020
            ''---- Subconsultas necesarias para obtener el Stock actual -----------------
            ''Stock Inicial        
            'Dim vSQLStockInicial As String = fnSQLStockInicial(vFiltroAlmacen)
            ''Total Ventas = Ventas - Abonos        
            'Dim vSQLVentas As String = fnSQLStockVentas(vFiltroAlmacen)
            ''Total Escandallo        
            'Dim vSQLEscandallo As String = fnSQLStockEscandallo(vFiltroAlmacen)
            ''Total Compras = Entradas - Salidas        
            'Dim vSQLCompras As String = fnSQLStockCompras(vFiltroAlmacen)
            ''---- Filtro para SQL de Traspasos entre almacenes ----------        
            'Dim vSQLTraspasos As String = fnSQLStockTraspasos(vFiltroOrigen, vFiltroDestino)
            ''------------------------------------------------------------                        
            '----------------------------------------------------------------------- #borrar# - 10/01/2020

            Dim vSQLStockActualTotal As String = fnSQLStockActual(vFiltroAlmacenTotal, vFiltroOrigen, vFiltroDestino, False, "") 'todos los almacenes
            Dim vSQLStockActual As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, False, "") 'almacen seleccionado
            '-----------------------------------------------------------------------------

            '---- Subconsultas -----------------
            Dim vSQLPendRecibir As String = "isnull((select sum(Unidades-UniRecep)"
            vSQLPendRecibir = vSQLPendRecibir & " FROM " & lsTablas(iDPPro).Tabla_Parseada & " d WHERE Situacion='0' and d.Referencia=a.Referencia group by Referencia),0) as PendienteRecibir"
            Dim vSQLNombreProveedor As String = "(select nombreComercial from " & lsTablas(iPro).Tabla_Parseada & " where Codigo=a.Proveedor) as NombrePro"
            Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, False, "")
            Dim vSQLTotalBajoMinimo As String = "(" & vSQLStockActualTotal & "-a.Minimo)"
            '-----------------------------------            

            vSQL = "SELECT a.proveedor as Proveedor, " & vSQLNombreProveedor & ", a.Referencia, a.Descripcion, " & vSQLStock & ", a.Minimo as StockMinimo, a.Maximo as StockMaximo, " & vSQLStockActual & "-a.Minimo as BajoMinimo, " & vSQLPendRecibir & ", " & vSQLStockActualTotal & " as StockActualTotal," & vSQLTotalBajoMinimo & " as TotalBajoMinimo FROM " & lsTablas(iArt).Tabla_Parseada & " a, " & lsTablas(IArAl).Tabla_Parseada & " al WHERE a.Obsoleto<>'S' AND a.Referencia=al.Referencia AND " & vSQLStockActualTotal & "<a.Minimo and a.referencia<>'NR'" & vFiltroAlmacen & " ORDER BY a.proveedor,a.Referencia,al.Almacen"
            Dim vCodPro As String = ""

            '---- Leer referencias del proveedor ----------------                
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            Try
                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        sbDetalle()
                        If vCancela_Impresion = True Then Exit Do
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            If IsNothing(vSQLLectura) = False Then
                If vSQLLectura.IsClosed = False Then vSQLLectura.Close()
            End If
            '----------------------------------------------------

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaSeleccionado()
        Dim vNegrita As Boolean = False
        Dim VimprimeDatos As Boolean = False
        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Pantalla = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '=====================================================================================================
            'Leer Grid Articulos
            '=====================================================================================================
            For r As Integer = 1 To GridArt.Rows - 1

                If LP.HojasTotales = 0 Then sbCabecera(False)

                VimprimeDatos = False
                For c As Integer = 0 To GridArt.Cols - 1
                    If GridArt.get_TextMatrix(r, 0) <> "" Then
                        LP.Col(c, 0).Detalle = GridArt.get_TextMatrix(r, c)
                        If VimprimeDatos = False Then VimprimeDatos = True
                    End If
                Next

                If VimprimeDatos = True Then LP.ImprimeDetalle(0)

                If vCancela_Impresion = True Then Exit For

            Next
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGridPro.Borra_Grid()
            CGridArt.Borra_Grid()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As EventArgs) Handles FocoG.Enter
        sbCargarProveedores(vValorAlmacen.Items(aCbo(0).SelectedIndex))
    End Sub


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 21, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 4)

    End Sub

#End Region

End Class
