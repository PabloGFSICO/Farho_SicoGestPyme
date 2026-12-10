Public Class frmSelecPedidoProveedor

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid de 'Pedidos'
    '================================================    
    Dim CGridP As New SicoClasesNET2013.clsGrid()
    Dim vCAnoP As Integer = 0 'Columna Numero Pedido
    Dim vCNumP As Integer = 1 'Columna Numero Pedido
    Dim vCFecP As Integer = 2 'Columna fecha pedido
    Dim vCFEnP As Integer = 3 'Columna fecha entrega
    Dim vCImpP As Integer = 4 'Columna importe
    Dim vCObsP As Integer = 5 'Columna observaciones
    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridD As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Integer = 0 'Columna Referencia Detalle
    Dim vCDesD As Integer = 1 'Columna Descripción Detalle
    Dim vCUniD As Integer = 2 'Columna Unidades Detalle
    Dim vCPreD As Integer = 3 'Columna Precio Detalle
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

#Region "Alf"

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'año
                    If e.KeyCode = Keys.Enter Then sbLeerPedidos()                    
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'seleccionar     
                    If GridPedidos.Rows = 1 Then Exit Sub
                    If GridPedidos(GridPedidos.Row, vCNumP) = "" Then Exit Sub

                    Cursor = Cursors.WaitCursor
                    vTraspasa = GridPedidos(GridPedidos.Row, vCNumP) 'serie-nºpedido
                    vTraspasa1 = GridPedidos(GridPedidos.Row, vCAnoP) 'año
                    Close()
                    Me.Dispose()

                    AbreForm(frmImportarPedidoPro, True)
                    frmImportarPedidoPro.Dispose()

                Case 1 'cerrar
                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Grid"

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridPedidos.AfterRowColChange

        Try
            If e.NewRange.r1 < 0 Then Exit Sub
            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GridPedidos(e.NewRange.r1, vCNumP) = "" Then
                sbBorrarDetalle()
                Exit Sub
            End If

            sbLeerDetalle(GridPedidos(e.NewRange.r1, vCAnoP).ToString, GridPedidos(e.NewRange.r1, vCNumP).ToString.Substring(0, 3), GridPedidos(e.NewRange.r1, vCNumP).ToString.Substring(4))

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

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            pnProveedor.Text = vTraspasa
            vTraspasa = ""

            sbConfiguraTitulosGrid_Pedidos()

            sbConfiguraTitulosGrid_Detalle()

            sbLeerPedidos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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
            '                      0          1         2        3
            CGridD.Titulos = "Referencia|Descripción|Unidades|Precio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridD.NumCar = "020055012010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                                          3
            CGridD.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridD.Alinear = "0011"
            CGridD.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridD.TipoCampo = "AANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 4
            CGridD.ColInvisible = 0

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
            '                      0      1       2        3         4
            CGridP.Titulos = "Año|Nº Pedido|Fecha|F.Entrega|Importe|Observaciones"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            CGridP.NumCar = "004010010010012050"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4
            CGridP.Decimales = "000000000200"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridP.Alinear = "222210"
            CGridP.AlinearCab = "222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridP.TipoCampo = "AAFFNA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridP.NumCol = 6
            CGridP.ColInvisible = 0

            CGridP.Config_Grid()

            GridPedidos.ExtendLastCol = True
            GridPedidos.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalle(ByVal pAnoped As String, ByVal pSerie As String, ByVal pNumero As String)
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, iDPPro, Me.Name)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("select referencia,descripcion,unidades,precio FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and Año='" & pAnoped & "' ORDER BY Linea")

        CGridD.Borra_Grid()
        GridDetalle.ScrollBars = ScrollBars.None
        GridDetalle.EndUpdate()
        GridDetalle.Rows = 100000
        GridDetalle.BeginUpdate()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridDetalle(vLineaGrid, vCRefD) = vSQL("referencia")
                    GridDetalle(vLineaGrid, vCDesD) = vSQL("descripcion")
                    GridDetalle(vLineaGrid, vCUniD) = vSQL("unidades")
                    GridDetalle(vLineaGrid, vCPreD) = vSQL("precio")
                Loop

                vSQL.Close()
                vSQL = Nothing
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridDetalle.EndUpdate()
        GridDetalle.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbLeerPedidos()
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, iCPPro, Me.Name)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("select Año as NAño, (serie + '-' + numero) as NPedido, Fecha, FechaEntrega, Total, Observaciones FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Proveedor='" & pnProveedor.Text.Substring(0, 5) & "' AND Situacion='3' ORDER BY Fecha DESC,Año,Serie,Numero DESC")

        CGridP.Borra_Grid()
        GridPedidos.ScrollBars = ScrollBars.None
        GridPedidos.EndUpdate()
        GridPedidos.Rows = 100000
        GridPedidos.BeginUpdate()

        Try

            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridPedidos(vLineaGrid, vCAnoP) = vSQL("NAño")
                    GridPedidos(vLineaGrid, vCNumP) = vSQL("NPedido")
                    GridPedidos(vLineaGrid, vCFecP) = IIf(vSQL("fecha") = 0, Nothing, fnValidaFecha(vSQL("fecha"), SentidoFecha.F_Leer))
                    GridPedidos(vLineaGrid, vCFEnP) = IIf(vSQL("fechaEntrega") = 0, Nothing, fnValidaFecha(vSQL("fechaEntrega"), SentidoFecha.F_Leer))
                    GridPedidos(vLineaGrid, vCImpP) = vSQL("total")
                    GridPedidos(vLineaGrid, vCObsP) = vSQL("observaciones")
                Loop

                vSQL.Close()
                vSQL = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridPedidos.EndUpdate()
        GridPedidos.Rows = vLineaGrid + 1
        GridPedidos.ScrollBars = ScrollBars.Vertical

        If GridPedidos.Rows > 1 Then
            sbLeerDetalle(GridPedidos(GridPedidos.Row, vCAnoP).ToString, GridPedidos(GridPedidos.Row, vCNumP).ToString.Substring(0, 3), GridPedidos(GridPedidos.Row, vCNumP).ToString.Substring(4))
        Else
            sbBorrarDetalle()
        End If

        GridPedidos.Focus()

    End Sub

#End Region

End Class
