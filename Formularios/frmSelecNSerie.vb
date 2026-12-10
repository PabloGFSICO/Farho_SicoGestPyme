Public Class frmSelecNSerie

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNSer As Short = 0 'Columna Nº serie
    Dim vCRef As Short = 1 'referencia
    Dim vCDes As Short = 2 'descripcion
    Dim vCFac As Short = 3 'Facturar
    'Dim vCFac1 As Short = 4
    '================================================        

    Dim vNDocumento() As String '0=Año / 1=Tipo / 2=Serie / 3=Numero / 4=linea documento    
    Dim vNPedido() As String '0=año / 1=serie / 2=numero / 3=Linea pedido    

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'marcar todos
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To Grid.Rows - 1
                        CGrid.Text(f, vCFac) = "1"
                        Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCFac) = imageList1.Images(1)
                        Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, f, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    Next

                    Cursor = Cursors.Default
                    Grid.Focus()



                Case 1 'Desmarcar todos
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To Grid.Rows - 1
                        CGrid.Text(f, vCFac) = "0"
                        Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCFac) = imageList1.Images(0)
                        Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, f, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    Next

                    Cursor = Cursors.Default
                    Grid.Focus()



                Case 2 'cerrar
                    Close()



                Case 3 'aceptar
                    For f As Short = 1 To Grid.Rows - 1
                        If CGrid.Text(f, vCFac) = "1" Then
                            '===================================================================================================
                            'GRABAR N.DOCUMENTO
                            '===================================================================================================
                            Try

                                If fnActualizarAsignacionNSerie("NDocumento='" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "',LDocumento='" & vNDocumento(4) & "'", "NSerie='" & CGrid.Text(f, vCNSer) & "'") = True Then
                                    sbGrabarAccionUsuario(Name, "Nº de serie asignado a documento.", vCodOper, "[NSerie=" & CGrid.Text(f, vCNSer) & "][NDocumento=" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "][LDocumento=" & vNDocumento(4) & "]")
                                End If

                            Catch ex As Exception
                                sbOnERROR(Name, ex.ToString, "[NSerie=" & CGrid.Text(f, vCNSer) & "][NDocumento=" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "][LDocumento=" & vNDocumento(0) & "]")
                            End Try
                            '===================================================================================================
                        End If
                    Next

                    Close()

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


            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Height = Screen.PrimaryScreen.WorkingArea.Height ' Me.Parent.ClientSize.Height
            Me.Left = (Screen.PrimaryScreen.WorkingArea.Width - Me.Width) / 2
            '-----------------------------------------------------------            


            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

            '---- nº pedido ----------------------------------
            vNPedido = vTraspasa.Split("-")
            pnNPedido.Text = vNPedido(1) & "-" & vNPedido(2) & " (Línea: " & vNPedido(3) & ") - (Año: " & vNPedido(0) & ")"
            vTraspasa = ""
            '------------------------------------------------

            '---- cliente -----------------------------------
            pnCliente.Text = vTraspasa1
            vTraspasa1 = ""
            '------------------------------------------------

            '---- nº documento ------------------------------
            vNDocumento = vTraspasa2.Split("-")
            vTraspasa2 = ""
            '------------------------------------------------

            sbLeerNSeries()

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

#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Try
            If Grid(Grid.Row, vCNSer) = "" Then Exit Sub

            If Grid.Col = vCFac Then
                sbClickSeleccionar(Grid.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Grid_KeyDown(sender As Object, e As KeyEventArgs) Handles Grid.KeyDown

        If Grid.Row <= 0 Then Exit Sub

        If Grid(Grid.Row, vCNSer) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickSeleccionar(Grid.Row)
        End If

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

    Private Sub sbClickSeleccionar(pFila As Short)

        Try

            If CGrid.Text(pFila, vCFac) = "1" Then
                CGrid.Text(pFila, vCFac) = "0"
                'CGrid.Text(pFila, vCFac1) = "0"
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCFac) = imageList1.Images(0)
            Else
                CGrid.Text(pFila, vCFac) = "1"
                'CGrid.Text(pFila, vCFac1) = "1"
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCFac) = imageList1.Images(1)
            End If

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try

            sbInicializacionGrid(CGrid)

            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                     0           1         2          3
            CGrid.Titulos = "Nº de Serie|Referencia|Descripción|Facturar"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  
            CGrid.NumCar = "015020050001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGrid.Decimales = "00000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGrid.Alinear = "0000"
            CGrid.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "AAAC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 5
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()

            Grid.ExtendLastCol = False
            Grid.ScrollBars = ScrollBars.Vertical

            CGrid.ListaDeImagenes(vCFac, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerNSeries()
        Dim vSQL As String = ""
        Dim vSQLDes As String = ""
        Dim vLineaGrid As Integer = 0

        CGrid.Borra_Grid()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        '================================================================================
        'LEER NUMEROS DE SERIE DE [EMISORES]
        '================================================================================
        Try

            vSQLDes = "(select isnull((Descripcion),'') from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.Referencia) as Descripcion"
            vSQL = "select NSerie, Referencia, " & vSQLDes & " from " & lsTablas(iEmi).Tabla_Parseada & " e where NPedido='" & vNPedido(0) & vNPedido(1) & vNPedido(2) & "' and LPedido='" & vNPedido(3) & "' and NDocumento=''"
            lsTablas(iEmi).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iEmi).Lector) = False Then
                Do Until lsTablas(iEmi).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Grid(vLineaGrid, vCNSer) = lsTablas(iEmi).Lector("NSerie")
                    Grid(vLineaGrid, vCRef) = lsTablas(iEmi).Lector("Referencia")
                    Grid(vLineaGrid, vCDes) = lsTablas(iEmi).Lector("Descripcion")
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCFac) = imageList1.Images(0)
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iEmi).Lector_Cerrar()
        '================================================================================



        '================================================================================
        'LEER NUMEROS DE SERIE DE [PRODUCTOS_COMERCIALES]
        '================================================================================
        Try

            vSQLDes = "(select isnull((Descripcion),'') from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.Referencia) as Descripcion"
            vSQL = "select NSerie, Referencia, " & vSQLDes & " from " & lsTablas(iPCo).Tabla_Parseada & " e where NPedido='" & vNPedido(0) & vNPedido(1) & vNPedido(2) & "' and LPedido='" & vNPedido(3) & "' and NDocumento=''"
            lsTablas(iEmi).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iEmi).Lector) = False Then
                Do Until lsTablas(iEmi).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Grid(vLineaGrid, vCNSer) = lsTablas(iEmi).Lector("NSerie")
                    Grid(vLineaGrid, vCRef) = lsTablas(iEmi).Lector("Referencia")
                    Grid(vLineaGrid, vCDes) = lsTablas(iEmi).Lector("Descripcion")
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCFac) = imageList1.Images(0)
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iEmi).Lector_Cerrar()
        '================================================================================

        Grid.EndUpdate()
        Grid.Rows = vLineaGrid + 1

    End Sub

#End Region

End Class
