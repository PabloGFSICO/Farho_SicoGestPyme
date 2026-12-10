Public Class frmFacturasPDF

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNum As Short = 0 'Columna Nº albaran (B-001-A-000001)
    Dim vCFec As Short = 1 'Fecha
    Dim vCCli As Short = 2 'Cliente
    Dim vCGen As Short = 3 'Generar
    Dim vCOK As Short = 4  'OK
    Dim vCGen1 As Short = 5 'Generar (1/2)
    Dim vCCodCli As Short = 6 'codigo cliente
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

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'Marcar todos                    
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To Grid.Rows - 1
                        CGrid.Text(f, vCGen) = "1"
                        CGrid.Text(f, vCGen1) = "1"
                        Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCGen) = imageList1.Images(1)
                    Next

                    Cursor = Cursors.Default
                    Grid.Focus()



                Case 1 'Desmarcar todos
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To Grid.Rows - 1
                        CGrid.Text(f, vCGen) = "0"
                        CGrid.Text(f, vCGen1) = "0"
                        Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCGen) = imageList1.Images(0)
                    Next

                    Cursor = Cursors.Default
                    Grid.Focus()



                Case 2 'cerrar
                    Close()



                Case 3 'Generar PDF
                    sbPonerInfo()

                    pnProgreso.Text = "Generando PDF Factura...: "
                    Application.DoEvents()

                    For f As Short = 1 To Grid.Rows - 1
                        If CGrid.Text(f, vCGen) = "1" Then
                            pnProgreso.Text = "Generando PDF Factura...: " & CGrid.Text(f, vCNum)
                            Application.DoEvents()

                            sbCrearArchivoDocumental(CGrid.Text(f, vCNum).ToString.Substring(0, 1), CGrid.Text(f, vCNum).ToString.Substring(2, 3), CGrid.Text(f, vCNum).ToString.Substring(6, 1), CGrid.Text(f, vCNum).ToString.Substring(8, 6), CGrid.Text(f, vCFec), CGrid.Text(f, vCCodCli), CGrid.Text(f, vCCli))

                            If IO.File.Exists(vRutaArchivoDocumental.Facturas & "\" & vNombreDoc & ".pdf") = True Then
                                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, f, vCOK) = imageList1.Images(2)
                                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, f, vCOK) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                            End If
                        End If
                    Next

                    sbQuitarInfo()

                    Grid.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Combo"

    Private Sub Me_aCbo_SelectedValueChanged(sender As Object, e As System.EventArgs) Handles Me.aCbo_SelectedValueChanged

        vIndice = aCbo.Index(sender)

        Select Case vIndice
            Case 0 'mes
                If aCbo(vIndice).SelectedIndex = 0 Then
                    sbPoneBlancos(True)
                Else
                    sbLeerFacturas()
                End If
        End Select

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
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            sbQuitarInfo()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

            aCbo(0).SelectedIndex = 0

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

            Select Case Grid.Col
                Case vCGen 'generar
                    sbClickFacturar(Grid.Row)

                Case vCOK 'generada
                    If IO.File.Exists(vRutaArchivoDocumental.Facturas & "\" & Grid.get_TextMatrix(Grid.Row, vCNum) & ".pdf") = True Then
                        Cursor = Cursors.WaitCursor 'reloj
                        System.Diagnostics.Process.Start(vRutaArchivoDocumental.Facturas & "\" & Grid.get_TextMatrix(Grid.Row, vCNum) & ".pdf")
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Cursor = Cursors.Default 'predeterminado 

    End Sub

    Private Sub Grid_KeyDown(sender As Object, e As KeyEventArgs) Handles Grid.KeyDown

        If e.KeyCode = 32 Then
            sbClickFacturar(Grid.Row)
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

    Private Sub sbClickFacturar(pFila As Short)

        Try

            If CGrid.Text(pFila, vCGen) = "1" Then
                CGrid.Text(pFila, vCGen) = "0"
                CGrid.Text(pFila, vCGen1) = "0"
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCGen) = imageList1.Images(0)
            Else
                CGrid.Text(pFila, vCGen) = "1"
                CGrid.Text(pFila, vCGen1) = "1"
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCGen) = imageList1.Images(1)
            End If

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCGen) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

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
            '                     0       1      2       3      4      5          6
            CGrid.Titulos = "Nº Factura|Fecha|Cliente|Generar| PDF |Generar1|Codigo cliente"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  
            CGrid.NumCar = "014010060001001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4
            CGrid.Decimales = "0000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234
            CGrid.Alinear = "22022"
            CGrid.AlinearCab = "22222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234
            CGrid.TipoCampo = "AAACC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 7
            CGrid.ColInvisible = 2

            CGrid.Config_Grid()

            Grid.ExtendLastCol = False
            Grid.ScrollBars = ScrollBars.Vertical

            CGrid.ListaDeImagenes(vCGen, imageList1)
            CGrid.ListaDeImagenes(vCOK, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCrearArchivoDocumental(pTipo As String, pSerie As String, pLetraSerie As String, pNumero As String, pFechaFactura As String, pCodigoCliente As String, pNombreCliente As String)
        Dim vDocudocumental As String = ""
        Dim vTitudocumental As String = ""
        Dim print As New Informes.Impresos.clsImprimir()

        Try

            If vRutaArchivoDocumental.ArchivoDocumental.Trim = "" Then
                MsgBox("No hay ruta configurada para el archivo documental.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                '---- inicializar impreso -------------------
                Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
                sbCargaTablaImpresos()

                print.Inicializar() '-INICIALIZAR EL OBJETO
                print.Impresora = vIMPRESORA_Seleccionada

                If vConfig.ImprimirAlbaranA5 = True Then
                    '#aki#
                Else
                    print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
                End If
                '---------------------------------------------
            End If

            sbImprimirFactura(print, pTipo, pSerie, pNumero, False, False, 1)

            '---- Comprobar si ya esta generado el archivo -------------------------
            Dim vTiempoDoc As Short = 0
            Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                Threading.Thread.Sleep(1000)
                vTiempoDoc = vTiempoDoc + 1
            Loop

            If IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = False Then
                sbGrabarSicoLog(Name, "Error al generar el archivo documental de la factura '" & pTipo & "-" & pSerie & "-" & pLetraSerie & "/" & pNumero & "'")
                MsgBox("Error al generar el archivo documental de la factura '" & pTipo & "-" & pSerie & "-" & pLetraSerie & "/" & pNumero & "'", MsgBoxStyle.Critical)
                Exit Sub
            End If
            '-----------------------------------------------------------------------

            Try
                IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.Facturas & "\" & vNombreDoc & ".pdf", True)
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            Threading.Thread.Sleep(500)

            IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

            If pTipo = "A" Then
                vDocudocumental = "FD"
                vTitudocumental = "Factura Rectificativa"
            Else
                vDocudocumental = "FE"
                vTitudocumental = "Factura Crédito"
            End If

            sbGraba_Gestion_Documental(pCodigoCliente, pNombreCliente, vDocudocumental, fnValidaFecha(pFechaFactura, SentidoFecha.F_Grabar), vNombreDoc, vTitudocumental)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        print = Nothing

    End Sub

    Private Sub sbLeerFacturas()
        Dim vLineaGrid As Integer = 0
        Dim vSQLCliente As String = "(select top 1 Nombre from " & lsTablas(Icab).Tabla_Parseada & " where factura=r.Tipodoc and SerieFac=r.serie and NFactura=r.numero) as NombreCliente"
        Dim vSQL As String = "select TipoDoc,Serie,LetraSerie,Numero,Fecha,cliente," & vSQLCliente & " FROM " & lsTablas(Iresu).Tabla_Parseada & " r WHERE (tipodoc='A' or tipodoc='F') and numero>'0' and fecha>=" & vAnoCurso & aCbo(0).SelectedIndex.ToString.PadLeft(2, "0") & "01 and Fecha<=" & vAnoCurso & aCbo(0).SelectedIndex.ToString.PadLeft(2, "0") & "31 ORDER BY Fecha,TipoDoc,Serie,Numero"

        CGrid.Borra_Grid()
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try

            lsTablas(Iresu).Lector_Cargar(vSQL)

            Do Until lsTablas(Iresu).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vCNum) = lsTablas(Iresu).Lector("TipoDoc") & "-" & lsTablas(Iresu).Lector("Serie") & "-" & lsTablas(Iresu).Lector("LetraSerie") & "-" & lsTablas(Iresu).Lector("Numero")
                Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(Iresu).Lector("fecha"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, vCCli) = lsTablas(Iresu).Lector("NombreCliente")
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCGen) = imageList1.Images(1)
                CGrid.Text(vLineaGrid, vCGen1) = "1"
                Grid(vLineaGrid, vCCodCli) = lsTablas(Iresu).Lector("cliente")
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCGen) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Loop

            lsTablas(Iresu).Lector_Cerrar()

            Grid.EndUpdate()
            Grid.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            CGrid.Borra_Grid()
            aCbo(0).SelectedIndex = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPonerInfo()

        oBar.Visible = False
        pnInfo.Dock = DockStyle.Fill
        pnInfo.BringToFront()

        Application.DoEvents()

    End Sub

    Private Sub sbQuitarInfo()

        pnInfo.Dock = DockStyle.None
        pnInfo.Left = pnInfo.Width * -1
        oBar.Visible = True

        Application.DoEvents()

    End Sub

#End Region

End Class
