Public Class frmAlbaranesPDF

#Region "Definiciones"
    Dim vIndice As Short
    Dim PuntoVerde(0) As TipoVerde
    Dim vTexto As String = ""
    Dim Cargatotales As Boolean = False
    Dim vTextoMoneda As String = "€"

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

                    pnProgreso.Text = "Generando PDF Albarán...: "
                    Application.DoEvents()

                    For f As Short = 1 To Grid.Rows - 1
                        If CGrid.Text(f, vCGen) = "1" Then
                            pnProgreso.Text = "Generando PDF Albarán...: " & CGrid.Text(f, vCNum)
                            Application.DoEvents()

                            sbCrearArchivoDocumental(CGrid.Text(f, vCNum).ToString.Substring(0, 1), CGrid.Text(f, vCNum).ToString.Substring(2, 3), CGrid.Text(f, vCNum).ToString.Substring(6, 1), CGrid.Text(f, vCNum).ToString.Substring(8, 6), CGrid.Text(f, vCFec), CGrid.Text(f, vCCodCli), CGrid.Text(f, vCCli))

                            If IO.File.Exists(vRutaArchivoDocumental.Albaranes & "\" & vNombreDoc & ".pdf") = True Then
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
                    aFec(0).Text = ""
                    sbLeerAlbaranes()
                End If
        End Select

    End Sub

#End Region

#Region "Fecha"

    Private Sub Me_aFec_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnGotFocus

        vIndice = aFec.Index(sender)
        sbPoneBlancos(True)

    End Sub

    Private Sub Me_aFec_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        Try

            If IsDate(aFec(vIndice).Text) = True Then
                sbLeerAlbaranes()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Fecha=" & aFec(vIndice).Text & "]")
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
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            sbQuitarInfo()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()
            sbCarga_Residuos(PuntoVerde)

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
                    If IO.File.Exists(vRutaArchivoDocumental.Albaranes & "\" & Grid.get_TextMatrix(Grid.Row, vCNum) & ".pdf") = True Then
                        Cursor = Cursors.WaitCursor 'reloj
                        System.Diagnostics.Process.Start(vRutaArchivoDocumental.Albaranes & "\" & Grid.get_TextMatrix(Grid.Row, vCNum) & ".pdf")
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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

    Sub sbCarga_Totales(pTipo As String, pTotalDocumento As Double)

        Try

            If vTextoMoneda = "" Then vTextoMoneda = "€"
            If Cargatotales Then
                If pTipo = "A" Then
                    If pTotalDocumento <> 0 Then vTexto = vTextoMoneda + " -" + fnCBlancos(pTotalDocumento, "#,##0.00") Else vTexto = ""
                Else
                    If pTotalDocumento <> 0 Then vTexto = vTextoMoneda + " " + fnCBlancos(pTotalDocumento, "#,##0.00") Else vTexto = ""
                End If
                vVariableImpresion = vVariableImpresion + vTexto + "|"
                Cargatotales = False
            Else
                vTexto = "" : vVariableImpresion = vVariableImpresion + vTexto + "|"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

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
            CGrid.Titulos = "Nº Albarán|Fecha|Cliente|Generar| PDF |Generar1|Codigo cliente"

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

    Private Sub sbCrearArchivoDocumental(pTipo As String, pSerie As String, pLetraSerie As String, pNumero As String, pFecha As String, pCodigoCliente As String, pNombreCliente As String)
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
                '---------------------------------------------
            End If

            sbImprimirAlbaran(print, pTipo, pSerie, pLetraSerie, pNumero)

            '---- Comprobar si ya esta generado el archivo -------------------------
            Dim vTiempoDoc As Short = 0
            Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                Threading.Thread.Sleep(1000)
                vTiempoDoc = vTiempoDoc + 1
            Loop

            If IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = False Then
                sbGrabarSicoLog(Name, "Error al generar el archivo documental del albarán '" & pTipo & "-" & pSerie & "-" & pLetraSerie & "/" & pNumero & "'")
                MsgBox("Error al generar el archivo documental del albarán '" & pTipo & "-" & pSerie & "-" & pLetraSerie & "/" & pNumero & "'", MsgBoxStyle.Critical)
                Exit Sub
            End If
            '-----------------------------------------------------------------------

            Try
                IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.Albaranes & "\" & vNombreDoc & ".pdf", True)
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            Threading.Thread.Sleep(500)

            IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

            If pTipo = "A" Then vDocudocumental = "AA" : vTitudocumental = "Albarán Abono"
            If pTipo = "B" Then vDocudocumental = "AB" : vTitudocumental = "Albarán Crédito"
            If pTipo = "C" Then vDocudocumental = "AC" : vTitudocumental = "Albarán Contado"

            sbGraba_Gestion_Documental(pCodigoCliente, pNombreCliente, vDocudocumental, fnValidaFecha(pFecha, SentidoFecha.F_Grabar), vNombreDoc, vTitudocumental)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        print = Nothing

    End Sub

    Private Sub sbImprimirAlbaran(print As Informes.Impresos.clsImprimir, pTipo As String, pSerie As String, pLetraSerie As String, pNumero As String)
        Dim vFiltroSQL As String = ""
        Dim vTipoDocu As String = ""
        Dim vRegCab As DataRow
        Dim vRegCli As DataRow
        Dim vRegRefCli As DataRow
        Dim vSQLDetalle As String = ""
        Dim vImprimirRefPropia As Boolean = False
        Dim vEscandalloCliente As Boolean = False
        Dim vCantiEscanda As Double = 0
        Dim vTotalRes As Double = 0
        Dim vTotalAcumula As Double = 0
        Dim vExentoReciclaje As Boolean = False

        Try

            print.Inicializar() '-INICIALIZAR EL OBJETO
            print.CargaImpreso(strDocumentos.DOC_ALBARAN_EMAIL, False)

            print.Impresora = vIMPRESORA_Seleccionada

            '=========================================================================================
            'DATOS EMPRESA            
            '=========================================================================================
            'Nombre Empresa|Razon Social|Direccion|C.Postal|Población|Provincia|NIF|Teléfono|Fax
            vVariableImpresion = fnDatosEmpresaImprimibles()
            print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
            '=========================================================================================

            vRegCab = lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla, "TipoDoc='" & pTipo & "' and serie='" & pSerie & "' and numero='" & pNumero & "'")
            If IsNothing(vRegCab) = True Then
                MsgBox("No se ha encontrado el albarán '" & pTipo & "-" & pSerie & "-" & pLetraSerie & "/" & pNumero & "'", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & vRegCab("cliente") & "'")
            If IsNothing(vRegCli) = False Then
                vImprimirRefPropia = vRegCli("Ref_Propia")
                vEscandalloCliente = vRegCli("Impr_Escan")
                vExentoReciclaje = vRegCli("ExentoReciclaje")
            End If

            '=========================================================================================
            'DATOS CLIENTE
            '=========================================================================================
            'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono
            vVariableImpresion = vRegCab("cliente") & "|" & vRegCab("nombre") & "|" & vRegCab("RazonSocial") & "|" & vRegCab("direccion") & "|" & vRegCab("cp") & "|" & vRegCab("poblacion") & "|" & vRegCab("provincia") & "|" & vRegCab("nif")
            print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
            '=========================================================================================

            '=========================================================================================
            'DATOS DOCUMENTO
            '=========================================================================================
            '#Hoja|Documento|Fecha|Nº Documento|Gestor|Enviado por|Nº Pedido|Nº Proveedor
            If pTipo = "A" Then vTipoDocu = "ALB.ABONO"
            If pTipo = "B" Then vTipoDocu = "ALBARAN"
            If pTipo = "C" Then vTipoDocu = "CONTADO"

            vVariableImpresion = "0" & "|" & vTipoDocu & "|" & fnValidaFecha(vRegCab("fecha"), SentidoFecha.F_Leer) & "|" & pTipo & "-" & pSerie & "-" & pLetraSerie & "/" & pNumero & "|" & vRegCab("vendedor") & "-" & lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "nombre", "codigo='" & vRegCab("vendedor") & "'") & "|" & vRegCab("EnviadoPor") & "|" & vRegCab("Pedido") & "|" & IIf(IsNothing(vRegCli) = True, "", vRegCli("CodProveedor"))
            print.ImprimeGrupo("Datos Documento", vVariableImpresion)
            '=========================================================================================

            '=========================================================================================
            'DETALLE
            '=========================================================================================
            '    1       2           3          4        5     6      7          8
            'Nº Linea|Referencia|Descripcion|Unidades|Precio|%Dto|Importe línea|%IVA            
            Dim vNLin As Short = 0

            SumaReciclaje = 0
            SumaAcumulado = 0
            vVaciaReciclaje = True

            fnAbreTablaAux(iAux1, Idet, Name)
            vSQLDetalle = "select * from " & lsTablas(Idet).Tabla_Parseada & " where TipoDoc='" & pTipo & "' and serie='" & pSerie & "' and numero='" & pNumero & "' order by linea"
            lsTablas(iAux1).Lector_Cargar(vSQLDetalle)

            Do Until lsTablas(iAux1).Lector.Read = False
                vNLin = vNLin + 1
                ReDim TablaDividir(0 To 0)

                If lsTablas(iAux1).Lector("referencia") <> "." Then
                    vVariableImpresion = vNLin.ToString.PadLeft(3, "0")
                End If
                If lsTablas(iAux1).Lector("referencia") = "." Then
                    vVariableImpresion = "||" & lsTablas(iAux1).Lector("descripcion") & "|||||"
                ElseIf lsTablas(iAux1).Lector("referencia").ToString.ToUpper = "NR" Or lsTablas(iAux1).Lector("referencia").ToString.ToUpper = "NRSC" Then
                    vVariableImpresion = vVariableImpresion & "||" & lsTablas(iAux1).Lector("descripcion")
                Else
                    '---- buscar por Referencia del Cliente ---------------------------------------------------------------------------------
                    If vImprimirRefPropia = True Then
                        vRegRefCli = lsTablas(iRefCli).LeerRegistro_GetRow(lsTablas(iRefCli).Tabla, "Cliente='" & vRegCab("cliente") & "' AND Referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                        If IsNothing(vRegRefCli) = False Then
                            If vRegRefCli("DesCli").ToString.Length <= 50 Then
                                vVariableImpresion = vVariableImpresion & "|" & vRegRefCli("RefCliente") & "|" & vRegRefCli("DesCli").ToString
                            Else
                                DescriLarga = vRegRefCli("DesCli")
                                sbDividir_Texto(DescriLarga, 50)
                                vVariableImpresion = vVariableImpresion & "|" & vRegRefCli("RefCliente") & "|" & TablaDividir(0)
                            End If
                        Else
                            vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux1).Lector("referencia") & "|" & lsTablas(iAux1).Lector("descripcion")
                        End If
                    Else
                        ' Compruebo qte tenga la descripción Larga
                        vRegRefCli = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                        If IsNothing(vRegRefCli) = False Then
                            If vRegRefCli("Descri_Larga").ToString.Trim <> "" Then
                                DescriLarga = vRegRefCli("Descri_Larga").ToString.Trim()
                                sbDividir_Texto(DescriLarga, 50)
                                vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux1).Lector("referencia") & "|" & TablaDividir(0)
                            Else
                                vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux1).Lector("referencia") & "|" & lsTablas(iAux1).Lector("descripcion")
                            End If
                        Else
                            vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux1).Lector("referencia") & "|" & lsTablas(iAux1).Lector("descripcion")
                        End If
                    End If
                End If

                vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux1).Lector("unidades") & "|" & lsTablas(iAux1).Lector("precio") & "|" & lsTablas(iAux1).Lector("dto") & "|" & lsTablas(iAux1).Lector("TotalLinea") & "|" & lsTablas(iAux1).Lector("iva")  'cantidad|Precio|%Dto|Importe|%IVA

                print.ImprimeGrupo("Detalle", vVariableImpresion)

                For J = 1 To UBound(TablaDividir)
                    vVariableImpresion = "||" & TablaDividir(J) & "||||||"
                    print.ImprimeGrupo("Detalle", vVariableImpresion)
                Next J


                ' Miro si tiene escandallo y lo tiene que imprimir
                If lsTablas(iAux1).Lector("referencia").ToString.ToUpper <> "." And lsTablas(iAux1).Lector("referencia").ToString.ToUpper <> "NR" And lsTablas(iAux1).Lector("referencia").ToString.ToUpper <> "NRSC" Then
                    If vEscandalloCliente = True And lsTablas(iAux1).Lector("Escandallo") = True Then
                        Dim vSQLDesrec As String = "(select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=dr.Refescandallo) AS vDscriRef "
                        vSQL1 = "Select *," & vSQLDesrec & " FROM " & lsTablas(iAuxEsc).Tabla_Parseada & " dr WHERE Referencia='" & lsTablas(iAux1).Lector("referencia") & "' order by orden"

                        vSQLLectura = lsTablas(iAuxEsc).SeleccionarSQLaDataReader(vSQL1)

                        Try
                            If IsNothing(vSQLLectura) = False Then
                                Do Until vSQLLectura.Read = False
                                    vVariableImpresion = "|" & vSQLLectura("RefEscandallo") & "|" & vSQLLectura("vDscriRef") & "|"
                                    vCantiEscanda = vSQLLectura("Unidades") * lsTablas(iAux1).Lector("unidades")
                                    If vCantiEscanda <> 0 Then vTexto = Format(vCantiEscanda, "#,##0." & StrDup(vDecimales.Unidades, "0")) Else vTexto = ""
                                    vVariableImpresion = vVariableImpresion & vTexto & "||||"
                                    print.ImprimeGrupo("Detalle", vVariableImpresion)
                                Loop
                                vSQLLectura.Close()
                                vSQLLectura = Nothing
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.ToString)
                        End Try
                    End If
                End If

                '---- calcular total residuos --------------------------------------------------------------------------------
                Try
                    If vExentoReciclaje = False Then
                        If lsTablas(iAux1).Lector("referencia") <> "." And lsTablas(iAux1).Lector("referencia") <> "NR" And lsTablas(iAux1).Lector("referencia") <> "NRSC" Then
                            vRegResiduos = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                            If IsNothing(vRegResiduos) = False Then
                                If vRegResiduos("Reciclaje").ToString.Trim <> "" Then
                                    SbCalcula_Residuos(lsTablas(iAux1).Lector("unidades"), PuntoVerde, vRegResiduos("Reciclaje"), "", lsTablas(iAux1).Lector("impo_recicla"), True, False, vVaciaReciclaje)
                                    vTotalRes = SumaReciclaje
                                    vVaciaReciclaje = False
                                End If

                                If vRegResiduos("Acumula").ToString.Trim <> "" Then
                                    SbCalcula_Residuos(lsTablas(iAux1).Lector("unidades"), PuntoVerde, "", vRegResiduos("Acumula"), lsTablas(iAux1).Lector("impo_acumula"), False, True, vVaciaReciclaje)
                                    vTotalAcumula = SumaAcumulado
                                    vVaciaReciclaje = False
                                End If
                            End If
                        End If
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Calcular total residuos] - " & ex.ToString)
                End Try
                '--------------------------------------------------------------------------------------------------------------
            Loop



            '=========================================================================================
            ' Miro  si tiene punto Verde
            '=========================================================================================
            Dim vSalto As Boolean = True
            For j = 0 To UBound(PuntoVerde)
                If PuntoVerde(j).Unidades <> 0 Then
                    If vSalto = True Then
                        vVariableImpresion = "||||||||"
                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                        vSalto = False
                    End If
                    vVariableImpresion = "||"
                    vVariableImpresion = vVariableImpresion + PuntoVerde(j).Descripcion + "|"
                    If PuntoVerde(j).Unidades <> 0 Then vTexto = Format(PuntoVerde(j).Unidades, "#,##0." & StrDup(vDecimales.Unidades, "0")) Else vTexto = ""
                    vVariableImpresion = vVariableImpresion + vTexto + "|"
                    If PuntoVerde(j).Precio <> 0 Then vTexto = Format(PuntoVerde(j).Precio, "#,##0." & StrDup(vDecimales.Venta, "0")) Else vTexto = ""
                    vVariableImpresion = vVariableImpresion + vTexto + "|"
                    vVariableImpresion = vVariableImpresion + "||"
                    If PuntoVerde(j).ImporteTipo <> 0 Then vTexto = Format(PuntoVerde(j).ImporteTipo, "#,##0." & StrDup(vDecimales.TotLineaVenta, "0")) Else vTexto = ""
                    vVariableImpresion = vVariableImpresion + vTexto
                    print.ImprimeGrupo("Detalle", vVariableImpresion)
                End If
            Next j
            '=========================================================================================



            '=========================================================================================
            'IMPORTES
            '=========================================================================================
            '     1          2            3         4      5       6      7       8        9      10    11     12    13        14 
            'Total Neto|Imp.Residuos|Imp.Res.Acum|Portes|%Dto.|Imp.Dto.|%Ret.|Imp.Ret.|Base.Impo|%Iva|Imp.Iva|%Rec|Impo-Rec|Total Documento
            Cargatotales = True
            vVariableImpresion = vRegCab("TotalNeto") & "|" & vRegCab("impo_reclica") & "|" & vRegCab("impo_acumula") & "|" & vRegCab("portes") & "|" & vRegCab("dto") & "|" & vRegCab("importeDto") & "|" & vRegCab("ret") & "|" & vRegCab("importeRet") & "|"

            If vRegCab("rec") = "0" Then 'sin iva
                vVariableImpresion = vVariableImpresion + "|||||"
                ' Totales
                sbCarga_Totales(vRegCab("TipoDoc"), vRegCab("Liquido"))
                print.ImprimeGrupo("Importes", vVariableImpresion)
            Else
                '---- 1ª Base -------------------------------------------------------------------------------
                If vRegCab("Base1") <> 0 Then
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("Base1"), "#,##0.00") + "|"
                    ' % Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("iva1"), "##0.00") + "|"
                    ' Importe Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("ImporteIVA1"), "#,##0.00") + "|"
                    ' % Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("rec1"), "##0.00") + "|"
                    ' Importe Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("ImporteRec1"), "#,##0.00") + "|"
                    ' Totales                    
                    sbCarga_Totales(vRegCab("TipoDoc"), vRegCab("Liquido"))
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If
                ' Compruebo que se puso el total
                If Cargatotales = False Then vVariableImpresion = "||||||||"
                '--------------------------------------------------------------------------------------------

                '---- 2ª Base -------------------------------------------------------------------------------
                If vRegCab("Base2") <> 0 Then
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("base2"), "#,##0.00") + "|"
                    ' % Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("iva2"), "##0.00") + "|"
                    ' Importe Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("importeIva2"), "#,##0.00") + "|"
                    ' % Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("rec2"), "##0.00") + "|"
                    ' Importe Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("importeRec2"), "#,##0.00") + "|"
                    ' Totales
                    sbCarga_Totales(vRegCab("TipoDoc"), vRegCab("Liquido"))
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If
                ' Compruebo que se puso el total
                If Cargatotales = False Then vVariableImpresion = "||||||||"
                '----------------------------------------------------------------------------------------------

                '---- 3ª Base ---------------------------------------------------------------------------------
                If vRegCab("Base3") <> 0 Then
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("Base3"), "#,##0.00") + "|"
                    ' % Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("iva3"), "##0.00") + "|"
                    ' Importe Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("importeIVA3"), "#,##0.00") + "|"
                    ' % Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("rec3"), "##0.00") + "|"
                    ' Importe Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegCab("importeRec3"), "#,##0.00") + "|"
                    ' Totales
                    sbCarga_Totales(vRegCab("TipoDoc"), vRegCab("Liquido"))
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If
                '----------------------------------------------------------------------------------------------

                '---- Imprimo cuando no tiene Ivas ------------------------------------------------------------
                If vRegCab("base1") + vRegCab("base2") + vRegCab("base3") = 0 Then
                    vVariableImpresion = vVariableImpresion + "|||||||||||||"
                    ' Totales
                    sbCarga_Totales(vRegCab("TipoDoc"), vRegCab("Liquido"))
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If
                '----------------------------------------------------------------------------------------------
            End If
            '=========================================================================================

            print.EsCopia = False

            print.DocumentName = pTipo & "-" & pSerie & "-" & pLetraSerie & "-" & pNumero
            vNombreDoc = print.DocumentName

            print.Imprimiendo()
            print.m_PrintDocument.Print()
            print.NuevoDocumento()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerAlbaranes()
        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = IIf(IsDate(aFec(0).Text) = True, "Fecha=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), "Fecha>=" & vAnoCurso & aCbo(0).SelectedIndex.ToString.PadLeft(2, "0") & "01 and Fecha<=" & vAnoCurso & aCbo(0).SelectedIndex.ToString.PadLeft(2, "0") & "31")
        Dim vSQL As String = "select TipoDoc,Serie,LetraSerie,Numero,Fecha,cliente,Nombre,RazonSocial FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE (tipodoc='A' or tipodoc='B' or TipoDoc='C') and numero>'0' and " & vFiltroFecha & " ORDER BY Fecha,TipoDoc,Serie,Numero"

        CGrid.Borra_Grid()
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try

            lsTablas(Icab).Lector_Cargar(vSQL)

            Do Until lsTablas(Icab).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vCNum) = lsTablas(Icab).Lector("TipoDoc") & "-" & lsTablas(Icab).Lector("Serie") & "-" & lsTablas(Icab).Lector("LetraSerie") & "-" & lsTablas(Icab).Lector("Numero")
                Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(Icab).Lector("fecha"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, vCCli) = IIf(lsTablas(Icab).Lector("Nombre").ToString.Trim = "", lsTablas(Icab).Lector("RazonSocial"), lsTablas(Icab).Lector("Nombre"))
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCGen) = imageList1.Images(1)
                CGrid.Text(vLineaGrid, vCGen1) = "1"
                Grid(vLineaGrid, vCCodCli) = lsTablas(Icab).Lector("cliente")
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCGen) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Loop

            lsTablas(Icab).Lector_Cerrar()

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
        pnSuperior.Visible = False
        pnInfo.Dock = DockStyle.Fill
        pnInfo.BringToFront()

        Application.DoEvents()

    End Sub

    Private Sub sbQuitarInfo()

        pnSuperior.Visible = True
        pnInfo.Dock = DockStyle.None
        pnInfo.Left = pnInfo.Width * -1
        oBar.Visible = True

        Application.DoEvents()

    End Sub


#End Region

End Class
