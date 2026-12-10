Imports Microsoft.Office.Interop

Public Class frmImportaarti

#Region "Definiciones"
    Dim vCancela_Impresion As Boolean
    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim ColAsoci As Integer
    Dim IndiLinea As Long
    Dim PosiLinea As Double
    Dim LineaGrid As Integer
    Dim PonMensaje As Boolean
    Dim vNomFichero As String
    Dim VclaveBusca As String
    Dim VregArticulo As DataRow
    '************************************************   

    '---- Columnas Grid Iva ------
    Dim CGrid As New SicoClasesNET2013.clsGrid() 'Grid
    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange
    Dim vRrefe As Integer = 1
    Dim vDescri As Integer = 2
    Dim vPvpIni As Integer = 3
    Dim vMedida As Integer = 4
    Dim vUni As Integer = 5
    Dim vPvp As Integer = 6
    Dim vPorce As Integer = 7

    Dim vActualizados As Integer = 0
    Dim vProcesados As Integer = 0

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()

    End Sub

#End Region

#Region "Eventos del Formulario"

    Private Sub frmFederaciones_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            vSalir = False

            Lbpro.Texto = "El  Fichero a Importar tiene que tener la siguiente configuración:" & Chr(13) + Chr(10) & "-El Fichero tiene que ser Formato Excel." & Chr(13) + Chr(10) & "-La primera línea tiene que ser la cabecera." & Chr(13) + Chr(10) & "-Celda A = Referencia / Código Barras (Formato de celda 'Texto')." & Chr(13) + Chr(10) & "-Celda B = Descripción." & Chr(13) + Chr(10) & "-Celda C = Precio Venta."

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------
            Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
            Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
            Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
            Me.Left = frmMenu.PanelIzquierdo_Ancho + 5

            Lbpro.Width = Pnsuperior.Width
            Lb_02.Width = Pnsuperior.Width

            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("Referencia Propia")
            aCbo(0).Items.Add("Código Barras")
            aCbo(0).Items.Add("Referencia Proveedor")
            aCbo(0).SelectedIndex = 0

            PonMensaje = True

            sbInicializacionListado(LP)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        sbConfiguraTitulosGrid()


        If PonMensaje = True Then
            PonMensaje = False
            If MsgBox("Atención antes de hacer este proceso debe hacer una copia de SEGURIDAD.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                vSalir = True
            End If
        End If

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If
    End Sub

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
        Grid.Focus()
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

    Private Sub sbConfiguraTitulosGrid()
        Try
            CGrid.Tabla = Grid
            CGrid.AnchoColumnaFija = 30
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaPar = Color.White


            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                    0            1          2            3         4         5           6          7
            CGrid.Titulos = "Nueva Ref.|Referencia|Descripción|Precio Venta|U.Medida|Can. x Caja|Precio Final|PorceFam"




            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7
            CGrid.NumCar = "001025100012010003012010"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias

            '                01234567
            CGrid.Alinear = "2001011"
            CGrid.AlinearCab = "2222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234567
            CGrid.TipoCampo = "AAANANNN"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2                3                                 4 5                      6 
            CGrid.Decimales = "000000" & vDecimales.Venta.ToString.PadLeft(2, "0") & "0000" & vDecimales.Venta.ToString.PadLeft(2, "0")

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            Dim vNLineas As Integer = Pnmedio.Height / Grid.get_RowHeight(0)
            CGrid.NumLineas = vNLineas - 1
            CGrid.NumCol = 8
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()
            CGrid.ListaDeImagenes(0, imageList1)
            Grid.ScrollBars = ScrollBars.Both
            Grid.ExtendLastCol = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region




    Sub Carga_Grid()

        Dim vPvpFinal As Double = 0
        Dim vExcel As Excel.Application = CreateObject("Excel.Application")
        Dim vLibro As Excel.Workbook = vExcel.Workbooks.Open(vNomFichero.Trim)
        Dim vHoja As Excel.Worksheet = vLibro.Sheets.Item(1) 'PRIMERA HOJA POR DEFECTO        
        Dim vNombreHoja As String = vHoja.Name
        listaPreciosActualizados = New List(Of String)

        vHoja = Nothing
        vLibro.Close()
        vLibro = Nothing
        vExcel.Quit()
        vExcel = Nothing

        If aCbo(0).SelectedIndex = 0 Then VclaveBusca = "CodBarras"
        If aCbo(0).SelectedIndex = 1 Then VclaveBusca = "RefProveedor"
        If aCbo(0).SelectedIndex = 2 Then VclaveBusca = "Referencia"

        Cursor = Cursors.WaitCursor

        Dim vConexion As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & vNomFichero & ";Extended Properties='Excel 8.0;HDR=YES';")
        Dim vComando As New OleDb.OleDbDataAdapter("SELECT * FROM [" & vNombreHoja & "$]", vConexion)

        Dim vDS As New DataSet
        Dim vFila As Integer
        LineaGrid = 0

        CGrid.Borra_Grid()
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()



        Try
            FicheroPasar.Texto = vNomFichero

            Application.DoEvents()
            vComando.Fill(vDS)

            Totalregistros.Text = vDS.Tables(0).Rows.Count - 1

            For vFila = 0 To vDS.Tables(0).Rows.Count - 1
                LineaGrid = LineaGrid + 1
                Registroactual.Text = LineaGrid
                Application.DoEvents()



                Grid(LineaGrid, vRrefe) = vDS.Tables(0).Rows(vFila)(0).ToString.Trim
                Grid(LineaGrid, vDescri) = vDS.Tables(0).Rows(vFila)(1).ToString.Trim
                Grid(LineaGrid, vPvpIni) = vDS.Tables(0).Rows(vFila)(2).ToString.Trim
                ' Leo para saber si existe el articulo

                Dim vSQL As String = "SELECT isnull((select porce from " & lsTablas(iFam).Tabla_Parseada & " where a.familia=codigo and a.proveedor=Proveedor),0) PorceFam, * FROM " & lsTablas(iArt).Tabla_Parseada & " a where " & VclaveBusca & "='" & vDS.Tables(0).Rows(vFila)(0).ToString.Trim & "' and " & VclaveBusca & "<>''"

                VregArticulo = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                If IsNothing(VregArticulo) = True Then
                    CGrid.Text(LineaGrid, 0) = "0"
                    CGrid.Text(LineaGrid, vMedida) = ""
                    CGrid.Text(LineaGrid, vUni) = ""
                    CGrid.Text(LineaGrid, vPvp) = vDS.Tables(0).Rows(vFila)(2).ToString.Trim
                    CGrid.Text(LineaGrid, vPorce) = 0
                Else
                    CGrid.Text(LineaGrid, 0) = "1"
                    CGrid.Text(LineaGrid, vMedida) = VregArticulo("Unidad_Medida")
                    If VregArticulo("Unidad_Medida") = "Unidades" Then
                        CGrid.Text(LineaGrid, vUni) = ""
                        CGrid.Text(LineaGrid, vPvp) = vDS.Tables(0).Rows(vFila)(2).ToString.Trim
                    Else
                        CGrid.Text(LineaGrid, vUni) = VregArticulo("Unidades_Caja")
                        If VregArticulo("Unidades_Caja") <> 0 Then
                            vPvpFinal = vDS.Tables(0).Rows(vFila)(2).ToString.Trim / VregArticulo("Unidades_Caja")
                            CGrid.Text(LineaGrid, vPvp) = fnCalculoDecimales(vPvpFinal, vDecimales.Venta)
                        Else
                            CGrid.Text(LineaGrid, vPvp) = vDS.Tables(0).Rows(vFila)(2).ToString.Trim
                        End If
                    End If
                    CGrid.Text(LineaGrid, vPorce) = VregArticulo("PorceFam")
                    listaPreciosActualizados.Add(vDS.Tables(0).Rows(vFila)(0).ToString.Trim)
                End If
            Next


            Cursor = Cursors.Default

            vConexion.Close()
            vConexion = Nothing
            vComando = Nothing
            vDS = Nothing

            Grid.EndUpdate()
            Grid.Rows = LineaGrid + 1

            Totalregistros.Text = LineaGrid
            Registroactual.Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub Actualiza_Articulos()
        Dim vPreVta As Double = 0
        Dim DtoLinea As Double = 0
        Dim PrecioLinea As Double = 0

        vActualizados = 0
        vProcesados = 0

        Cursor = Cursors.WaitCursor

        Try

            For I = 1 To LineaGrid
                Registroactual.Text = I
                Application.DoEvents()

                If CGrid.Text(I, 0) = "1" And CGrid.Text(I, 1).ToString.Trim <> "" Then
                    PrecioLinea = 0 : DtoLinea = 0
                    If CGrid.Value(I, vPorce) <> 0 Then
                        DtoLinea = fnCalculoDecimales((CGrid.Value(I, vPvp) * CGrid.Value(I, vPorce)) / 100, 2)
                        PrecioLinea = CGrid.Value(I, 3) + DtoLinea
                        vPreVta = fnCalculoDecimales(PrecioLinea, vDecimales.Venta)
                    Else
                        vPreVta = CGrid.Value(I, vPvp)
                    End If

                    If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET PrecioVenta=" & Replace(vPreVta, ",", ".") & " WHERE " & VclaveBusca & "='" & CGrid.Text(I, 1) & "'") = True Then
                        vActualizados = vActualizados + 1
                    Else
                        sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If
                End If

            Next I

            vProcesados = SDbl(Registroactual.Text)

            CGrid.Borra_Grid()
            LineaGrid = 0
            ReDim Gridarray(0 To Grid.Cols - 1)
            FicheroPasar.Texto = ""
            Registroactual.Text = ""
            Totalregistros.Text = ""
            Cursor = Cursors.Default

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Bt_00_Click(sender As System.Object, e As System.EventArgs) Handles Bt_00.Click
        Try
            sbDialogoSeleccionaAbrir("Seleccione Archivo a Importar", "Libro de Excel|*.xls;*.xlsx", "", vDirectorio)
            If vCancela_Impresion = True Then
                vCancela_Impresion = False
                Exit Sub
            End If

            vNomFichero = frmMenu.AbrirDialogo.FileName
            If vNomFichero <> "" Then Carga_Grid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Bt_01_Click(sender As System.Object, e As System.EventArgs) Handles Bt_01.Click
        Try
            Actualiza_Articulos()

            MsgBox("La actualización ha finalizado." & vbCrLf & vbCrLf & "    - Registros procesados: " & vProcesados & vbCrLf & "    - Registros actualizados: " & vActualizados, MsgBoxStyle.Information)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub Bt_02_Click(sender As System.Object, e As System.EventArgs) Handles Bt_02.Click
        Me.Close()
    End Sub

    Private Sub Bt_03_Click(sender As System.Object, e As System.EventArgs) Handles Bt_03.Click
        Try
            sbLectura()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub Bt_04_Click(sender As System.Object, e As System.EventArgs) Handles Bt_04.Click
        Try

            Cursor = Cursors.WaitCursor
            AbreForm(frmInfcompruebareferencias, True)
            frmInfcompruebareferencias.Dispose()
            Cursor = Cursors.Default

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
            LP.MaximoNumeroColumnas = 3
            LP.Columnas(0) = 3
            LP.MuestraCero = False

            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Referencia"
            LP.Col(0, 0).Caracteres = 20

            LP.Col(1, 0).Cabecera = "Descripción"
            LP.Col(1, 0).Caracteres = 50

            LP.Col(2, 0).Cabecera = "P.V.P."
            LP.Col(2, 0).Caracteres = 8
            LP.Col(2, 0).Decimales = vDecimales.Venta
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Titulo = "INFORME ARTICULOS QUE NO EXISTEN"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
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
        
            For r As Integer = 1 To Grid.Rows - 1
                If LP.HojasTotales = 0 Then sbCabecera()
                If CGrid.Text(r, 0) = "0" Then
                    LP.Col(0, 0).Detalle = Grid.get_TextMatrix(r, 1)
                    LP.Col(1, 0).Detalle = Grid.get_TextMatrix(r, 2)
                    LP.Col(2, 0).Detalle = Grid.get_TextMatrix(r, 3)
                    LP.ImprimeDetalle(0)
                End If
                If vCancela_Impresion = True Then Exit For
            Next


            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub
End Class
