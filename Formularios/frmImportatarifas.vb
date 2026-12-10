Imports Microsoft.Office.Interop

Public Class frmImportatarifas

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
    '************************************************   
    Dim Vsql As SqlClient.SqlDataReader
    Dim vCadenaSQL As String

    '---- Columnas Grid Iva ------
    Dim CGrid As New SicoClasesNET2013.clsGrid() 'Grid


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
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            vSalir = False
            Lbpro.Texto = "El  Fichero a Importar tiene que tener la siguiente configuración:" & Chr(13) + Chr(10) & "El Fichero tiene que ser Formato Excel" & Chr(13) + Chr(10) & "La Primera Linea tiene que ser la Cabecera" & Chr(13) + Chr(10) & "Celda A = Referencia" & Chr(13) + Chr(10) & "Celda B = Descripción" & Chr(13) + Chr(10) & "Celda C = Precio Venta" & Chr(13) + Chr(10) & "Celda D = % Dto"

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

            Carga_Tarifas()

            PonMensaje = True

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

    Private Sub sbConfiguraTitulosGrid()
        Try
            CGrid.Tabla = Grid
            CGrid.AnchoColumnaFija = 30
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaConNumero
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaPar = Color.White



            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                     1           2          3         4        
            CGrid.Titulos = "Referencia|Descripción|Precio Venta|% Dto."




            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                1 2 3 4 5 6 7 8 9
            '                 1  2  3  4  5  6  7  8  9 10 
            CGrid.NumCar = "025095012008"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789

            CGrid.Alinear = "0011"
            CGrid.AlinearCab = "2222"


            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789
            CGrid.TipoCampo = "AANN"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2 3 4 5 6 7 8 9
            CGrid.Decimales = "0000" & vDecimales.Venta.ToString.PadLeft(2, "0") & "02"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            Dim vNLineas As Integer = Pnmedio.Height / Grid.get_RowHeight(0)
            CGrid.NumLineas = vNLineas - 1
            CGrid.NumCol = 15

            CGrid.Config_Grid()
            Grid.ScrollBars = ScrollBars.Both
            Grid.ExtendLastCol = True


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region




    Sub Carga_Grid()

        Dim vExcel As Excel.Application = CreateObject("Excel.Application")
        Dim vLibro As Excel.Workbook = vExcel.Workbooks.Open(vNomFichero.Trim)
        Dim vHoja As Excel.Worksheet = vLibro.Sheets.Item(1) 'PRIMERA HOJA POR DEFECTO        
        Dim vNombreHoja As String = vHoja.Name
        vHoja = Nothing
        vLibro.Close()
        vLibro = Nothing
        vExcel.Quit()
        vExcel = Nothing


        Dim vConexion As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & vNomFichero & ";Extended Properties='Excel 8.0;HDR=YES';")
        Dim vComando As New OleDb.OleDbDataAdapter("SELECT * FROM [" & vNombreHoja & "$]", vConexion)

        Dim vDS As New DataSet
        Dim vFila As Integer
        LineaGrid = 0
        CGrid.Borra_Grid()
        ReDim Gridarray(0 To Grid.Cols - 1)
        Grid.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDDirect

        Cursor = Cursors.WaitCursor

        Try
            FicheroPasar.Texto = vNomFichero


            Application.DoEvents()
            vComando.Fill(vDS)

            For vFila = 0 To vDS.Tables(0).Rows.Count - 1
                If vDS.Tables(0).Rows(vFila)(0).ToString.Trim = "" Then Exit For

                LineaGrid = LineaGrid + 1
                Gridarray(1) = vDS.Tables(0).Rows(vFila)(0).ToString.Trim
                Gridarray(2) = vDS.Tables(0).Rows(vFila)(1).ToString.Trim
                Gridarray(3) = vDS.Tables(0).Rows(vFila)(2).ToString.Trim
                Gridarray(4) = vDS.Tables(0).Rows(vFila)(3).ToString.Trim
                If LineaGrid > 18 Then Grid.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDNone

                CGrid.CargaLineas(Gridarray, LineaGrid)

            Next

            Grid.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDDirect
            Cursor = Cursors.Default

            vConexion.Close()
            vConexion = Nothing
            vComando = Nothing
            vDS = Nothing

            Totalregistros.Text = LineaGrid

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub Graba_Tarifa()

        Dim vSQLCommand As New SqlClient.SqlCommand("", sqlConexion)

        Cursor = Cursors.WaitCursor

        Try

            For I = 1 To LineaGrid
                Registroactual.Text = I

                If CGrid.Value(I, 3) <> 0 Or CGrid.Value(I, 4) <> 0 Then

                    vSQLCommand.CommandText = "UPDATE " & lsTablas(iPre).Tabla_Parseada & _
                        " SET Precio=" & Replace(CGrid.Value(I, 3), ",", ".") & ", Dto=" & Replace(CGrid.Value(I, 4), ",", ".") & _
                        " WHERE Referencia='" & CGrid.Text(I, 1) & "' AND Tarifa='" & fnLeft(Tarifa_00.Text, 2) & "'"

                    If vSQLCommand.ExecuteNonQuery = 0 Then 'Si no existe el registro se crea
                        vSQLCommand.CommandText = "INSERT INTO " & lsTablas(iPre).Tabla_Parseada & " (Tarifa," & _
                                                                                                    " Referencia," & _
                                                                                                    " Precio," & _
                                                                                                    " Dto) " & _
                                                    "VALUES('" & fnLeft(Tarifa_00.Text, 2) & "'," & _
                                                            "'" & CGrid.Text(I, 1) & "'," & _
                                                            "'" & Replace(CGrid.Value(I, 3), ",", ".") & "'," & _
                                                            "'" & Replace(CGrid.Value(I, 4), ",", ".") & "')"
                        If vSQLCommand.ExecuteNonQuery() = 0 Then
                            MsgBox("Error al grabar tarifa '" & fnLeft(Tarifa_00.Text, 2) & "'", MsgBoxStyle.Critical)
                        End If
                    End If
                End If

            Next I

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

            If Tarifa_00.Items.Count = 0 Then
                MsgBox("No Hay Tarifa Seleccionada.", MsgBoxStyle.Information)
                Exit Sub
            End If

            Graba_Tarifa()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub Bt_02_Click(sender As System.Object, e As System.EventArgs) Handles Bt_02.Click
        Me.Close()
    End Sub

    Sub Carga_Tarifas()
        Tarifa_00.Items.Clear()
        vCadenaSQL = "Select * from [" & lsTablas(iTar).Tabla & "] order by Codigo"

        Vsql = lsTablas(iTar).SeleccionarSQLaDataReader(vCadenaSQL)

        Try
            If IsNothing(Vsql) = False Then
                Do Until Vsql.Read = False
                    Tarifa_00.Items.Add(Vsql.Item("Codigo").ToString & "-" & Vsql.Item("Nombre").ToString)
                Loop
                Vsql.Close()
                Vsql = Nothing
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If Tarifa_00.Items.Count > 0 Then Tarifa_00.SelectedIndex = 0

    End Sub
End Class
