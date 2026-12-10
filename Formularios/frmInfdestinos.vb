Public Class frmInfdestinos
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQLLectura1 As SqlClient.SqlDataReader
    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vCFec As Integer = 0 'fecha
    Dim vCNum As Integer = 1 'numero oferta
    Dim vCCli As Integer = 2 'cliente
    Dim vCSit As Integer = 3 'situacion
    Dim vCImp As Integer = 4 'importe    
    '=====================================================
    Dim Tot1 As Double
    Dim LineaGrid As Integer
    '---- Columnas Grid Iva ------
    Dim CGrid As New SicoClasesNET2013.clsGrid() 'Grid



#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()
        'abtnConsulta = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnConsulta", Me)

        ''Botones Consulta
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    AddHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        'Botones Consulta
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    RemoveHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub

#End Region






#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Impresora
                    LP.Pantalla = False

                Case 1 'Pantalla                
                    LP.Pantalla = True

                Case 2 'Fin
                    Me.Close()
                    Exit Sub
            End Select

            sbLectura()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Fecha"

    Private Sub Me_aFec_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        If vIndice = 0 Then
            If IsDate(aFec(vIndice).Text) = False Then
                aFec(vIndice).Text = "01/" & Now.Month.ToString.PadLeft(2, "0") & "/" & Now.Year
            End If
        End If

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            sbEliminar_Manejadores_Eventos()
            vSQLLectura = Nothing
            sbCerrarTablas(Me)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------
            Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
            Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
            Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
            Me.Left = frmMenu.PanelIzquierdo_Ancho + 5

            vSalir = False

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid()

        Carga_Recepciones()

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado

    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(2, 2) = True Then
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



    '========================================================================================================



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

    Private Sub sbConfiguraTitulosGrid()
        Try
            CGrid.Tabla = Grid
            CGrid.AnchoColumnaFija = 30
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.MostrarCeroEnColumnas = ""

            sbInicializacionGrid(CGrid)
            'CGrid.ColorLineaImpar = Color.White
            'CGrid.ColorLineaPar = Color.White


            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                 1            2        3           4              5           6       7 
            CGrid.Titulos = "Nº Pedido|Referencia|Descripción|Cliente|Nombre Comercial|Nº Oferta|Pedido Cliente|Cantidad"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                1 2 3 4 5 6 7 8 9

            CGrid.NumCar = "015" & vConfig.vDisgitosReferencia.ToString.PadLeft(3, "0") & "045005400012015010"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789
            CGrid.Alinear = "20000001"
            CGrid.AlinearCab = "22222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  1234567
            CGrid.TipoCampo = "AAAAAAAN"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2 3 4 5 6 7 8 9
            CGrid.Decimales = "00000000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0")

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            Dim vNLineas As Integer = Int(Pnmedio.Height / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas

            CGrid.NumCol = 9
            CGrid.ColInvisible = 1


            CGrid.Config_Grid()
            CGrid.CentrarGrid(Pnmedio)
            Grid.ScrollBars = ScrollBars.Vertical

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbCabecera()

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



            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Nº Pedido"
            LP.Col(0, 0).Caracteres = 15

            LP.Col(1, 0).Cabecera = "Referencia"
            LP.Col(1, 0).Caracteres = vConfig.vDisgitosReferencia.ToString

            LP.Col(2, 0).Cabecera = "Descripción"
            LP.Col(2, 0).Caracteres = 40

            LP.Col(3, 0).Cabecera = "Cliente"
            LP.Col(3, 0).Caracteres = 5

            LP.Col(4, 0).Cabecera = "Nombre Comercial"
            LP.Col(4, 0).Caracteres = 40

            LP.Col(5, 0).Cabecera = "Nº Oferta"
            LP.Col(5, 0).Caracteres = 12

            LP.Col(6, 0).Cabecera = "Pedido Cliente"
            LP.Col(6, 0).Caracteres = 15

            LP.Col(7, 0).Cabecera = "Cantidad"
            LP.Col(7, 0).Caracteres = 10
            LP.Col(7, 0).Decimales = vDecimales.Unidades.ToString
            LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero

            LP.Titulo = "INFORME DESTINO PEDIDOS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()


            For i = 1 To Grid.Rows - 1
                LP.Col(0, 0).Detalle = Grid(i, 0).ToString
                LP.Col(1, 0).Detalle = Grid(i, 1).ToString
                LP.Col(2, 0).Detalle = Grid(i, 2).ToString
                LP.Col(3, 0).Detalle = Grid(i, 3).ToString
                LP.Col(4, 0).Detalle = Grid(i, 4).ToString
                LP.Col(5, 0).Detalle = Grid(i, 5).ToString
                LP.Col(6, 0).Detalle = Grid(i, 6).ToString
                LP.Col(7, 0).Detalle = Grid(i, 7).ToString
                LP.ImprimeDetalle(0)
            Next i


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            sbDetalle()

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Sub Carga_Recepciones()
        Dim vSQL As String
        Dim L1 As String = ""
        Dim L2 As String = ""
        Dim vLineaPedido As Integer = 1

        CGrid.Borra_Grid()

        For I As Integer = 0 To Grid.Rows - 1
            Grid.set_IsSubtotal(I, False)
        Next

        Cursor = Cursors.WaitCursor

        Grid.EndUpdate()

        Grid.Rows = 200000

        Grid.BeginUpdate()

        Dim vSQLCliente As String = "(select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=dp.cliente) as NCliente"

        Try
            For i = 0 To UBound(TraspasaDestionos)

                vSQL = "SELECT dp.cliente, " & vSQLCliente & ",dp.cantidad,dp.numero_oferta,dp.serie_oferta,dp.sufijo_oferta, * FROM " & lsTablas(iDRec).Tabla_Parseada & " d, " & lsTablas(iDestinoPedidos).Tabla_Parseada & " DP WHERE d.anopedido='" & fnLeft(TraspasaDestionos(i), 4) & "' and d.numpedido='" & Mid(TraspasaDestionos(i), 6) & "' and d.AnoPedido=dp.año and d.NumPedido=dp.serie + '-' + dp.numero and d.lineaPedido/100=dp.linea_pedido ORDER BY Lineapedido"

                vSQLLectura = lsTablas(iDRec).SeleccionarSQLaDataReader(vSQL)

                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        ' Compruebo que tenfa destino 
                        If L1 = "" Then
                            LineaGrid = LineaGrid + 1
                            L1 = TraspasaDestionos(i)
                            Grid.Item(LineaGrid, 0) = TraspasaDestionos(i)
                            Grid.Item(LineaGrid, 1) = ""
                            Grid.Item(LineaGrid, 2) = ""
                            Grid.Item(LineaGrid, 3) = ""
                            Grid.Item(LineaGrid, 4) = ""
                            Grid.Item(LineaGrid, 5) = ""
                            Grid.Item(LineaGrid, 6) = "Cant.Recibida"
                            Grid.Item(LineaGrid, 7) = vSQLLectura.Item("Unidades")

                            Grid.set_IsSubtotal(LineaGrid, True)
                            Grid.set_RowOutlineLevel(LineaGrid, 0)
                            Grid.set_IsCollapsed(LineaGrid, False)

                        ElseIf L1 <> TraspasaDestionos(i) Then
                            LineaGrid = LineaGrid + 1
                            L1 = TraspasaDestionos(i)
                            Grid.Item(LineaGrid, 0) = TraspasaDestionos(i)
                            Grid.Item(LineaGrid, 1) = ""
                            Grid.Item(LineaGrid, 2) = ""
                            Grid.Item(LineaGrid, 3) = ""
                            Grid.Item(LineaGrid, 4) = ""
                            Grid.Item(LineaGrid, 5) = ""
                            Grid.Item(LineaGrid, 6) = "Cant.Recibida"
                            Grid.Item(LineaGrid, 7) = vSQLLectura.Item("Unidades")

                            Grid.set_IsSubtotal(LineaGrid, True)
                            Grid.set_RowOutlineLevel(LineaGrid, 0)
                            Grid.set_IsCollapsed(LineaGrid, False)

                            ' Compruebo que cambie el pedido de linea
                        ElseIf L1 = TraspasaDestionos(i) And L2 <> vSQLLectura.Item("Lineapedido").ToString.Trim Then
                            LineaGrid = LineaGrid + 1
                            Grid.Item(LineaGrid, 0) = ""
                            Grid.Item(LineaGrid, 1) = ""
                            Grid.Item(LineaGrid, 2) = ""
                            Grid.Item(LineaGrid, 3) = ""
                            Grid.Item(LineaGrid, 4) = ""
                            Grid.Item(LineaGrid, 5) = ""
                            Grid.Item(LineaGrid, 6) = "Cant.Recibida"
                            Grid.Item(LineaGrid, 7) = vSQLLectura.Item("Unidades")
                        End If

                        LineaGrid = LineaGrid + 1
                        Grid.Item(LineaGrid, 0) = ""
                        Grid.Item(LineaGrid, 1) = vSQLLectura.Item("Referencia").ToString.Trim
                        Grid.Item(LineaGrid, 2) = vSQLLectura.Item("Descripcion").ToString.Trim
                        Grid.Item(LineaGrid, 3) = vSQLLectura.Item("cliente").ToString.Trim
                        Grid.Item(LineaGrid, 4) = vSQLLectura.Item("NCliente").ToString.Trim
                        If vSQLLectura.Item("serie_oferta").ToString.Trim() <> "" And vSQLLectura.Item("numero_oferta").ToString.Trim() <> "" And vSQLLectura.Item("sufijo_oferta").ToString.Trim() <> "" Then
                            Grid.Item(LineaGrid, 5) = vSQLLectura.Item("serie_oferta").ToString.Trim() & "/" & vSQLLectura.Item("numero_oferta").ToString.Trim() & "-" & vSQLLectura.Item("sufijo_oferta").ToString.Trim()
                        Else
                            Grid.Item(LineaGrid, 5) = ""
                        End If
                        Grid.Item(LineaGrid, 6) = vSQLLectura.Item("Pedido_Cliente")
                        Grid.Item(LineaGrid, 7) = vSQLLectura.Item("cantidad")
                        L2 = vSQLLectura.Item("Lineapedido").ToString.Trim

                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

                '----------------------------------------------------
            Next i

            Grid.EndUpdate()
            Grid.Tree.Column = 0
            Grid.Rows = LineaGrid + 1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



End Class