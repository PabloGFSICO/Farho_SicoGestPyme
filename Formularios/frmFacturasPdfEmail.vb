Public Class frmFacturasPdfEmail

#Region "Definiciones"

    Dim vIndice As Short
    Dim vParar As Boolean = False 'Proceso cancelado por el usuario

    '================================================
    'Declaraciones para Grid de 'Facturas Email'
    '================================================    
    Dim CGridFE As New SicoClasesNET2013.clsGrid()
    Dim vCFENFac As Short = 0 'Columna Nº factura (F-001-000001)
    Dim vCFECli As Short = 1 'Columna cliente
    Dim vCFEEma As Short = 2 'Columna Email
    Dim vCFEPDF As Short = 3 'Columna PDF    
    Dim vCFEOK As Short = 4 'Columna envio OK
    Dim vCFECodCli As Short = 5 'columna código cliente
    Dim vCFEFec As Short = 6 'columna fecha factura
    '================================================

    '================================================
    'Declaraciones para Grid de 'Facturas Impresas'
    '================================================    
    Dim CGridFI As New SicoClasesNET2013.clsGrid()
    Dim vCFINFac As Short = 0 'Columna Nº Factura
    Dim vCFICli As Short = 1 'Columna cliente
    Dim vCFIPDF As Short = 2 'Columna PDF
    Dim vCFICodCli As Short = 3 'columna código cliente
    Dim vCFIFec As Short = 4 'columna fecha factura
    '================================================

    Dim WithEvents vSicoEMail As New SicoRed.Inet.SicoEmail
    Dim vLineaActual As Short = 0
    Dim vEnviosCorrectos As Short = 0 'nº de emails enviados correctamente
    Dim vEnviosErroneos As Short = 0 'nº de emails no enviados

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

#Region "Envio Email"

    Private Sub vSicoEMail_SendFail(Mensaje As String) Handles vSicoEMail.SendFail

        sbErrorEnvio(Mensaje)

    End Sub

    Private Sub vSicoEMail_SendSuccesfull(Mensaje As String) Handles vSicoEMail.SendSuccesfull

        vEnviosCorrectos = vEnviosCorrectos + 1
        GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaActual, vCFEOK) = imageList1.Images(1)
        GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaActual, vCFEOK) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        sbGrabarEnvioEmail(GridEmail(vLineaActual, vCFENFac).ToString.Substring(0, 1), GridEmail(vLineaActual, vCFENFac).ToString, GridEmail(vLineaActual, vCFECodCli), vSicoEMail.Para, vSicoEMail.CC, vSicoEMail.CCO)

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'Generar PDF de facturas     
                    '=========================================================================================
                    'GRABAR ARCHIVO DOCUMENTAL
                    '=========================================================================================
                    If vRutaArchivoDocumental.ArchivoDocumental.Trim = "" Then
                        MsgBox("No hay ruta configurada para el archivo documental.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then

                        sbPonerInfo()

                        '---- inicializar impreso -------------------
                        Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
                        sbCargaTablaImpresos()

                        Dim print As New Informes.Impresos.clsImprimir()
                        print.Inicializar() '-INICIALIZAR EL OBJETO
                        print.Impresora = vIMPRESORA_Seleccionada

                        If vConfig.ImprimirAlbaranA5 = True Then
                            '#aki#
                        Else
                            print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
                        End If
                        '---------------------------------------------

                        '---- Grid E-mails -----------------------------
                        For r As Short = 1 To GridEmail.Rows - 1
                            pnProgreso.Text = "Creando archivo documental...: " & GridEmail.get_TextMatrix(r, vCFECodCli) & vbCrLf & vbCrLf & GridEmail.get_TextMatrix(r, vCFECli)

                            Application.DoEvents()

                            vLineaActual = r
                            sbCrearArchivoDocumental(print, GridEmail.get_TextMatrix(vLineaActual, vCFENFac).Substring(0, 1), GridEmail.get_TextMatrix(vLineaActual, vCFENFac).Substring(2, 3), GridEmail.get_TextMatrix(vLineaActual, vCFENFac).Substring(8, 6), GridEmail.get_TextMatrix(vLineaActual, vCFEFec), GridEmail.get_TextMatrix(vLineaActual, vCFECodCli), GridEmail.get_TextMatrix(vLineaActual, vCFECli), "E")

                            If vParar = True Then
                                If MsgBox("¿Detener creación de archivo documental?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbYes Then
                                    GoTo Fin
                                Else
                                    vParar = False
                                End If
                            End If
                        Next
                        '-----------------------------------------------

                        '---- Grid impresas ----------------------------
                        For r As Short = 1 To GridImpresas.Rows - 1
                            pnProgreso.Text = "Creando archivo documental...: " & GridImpresas.get_TextMatrix(r, vCFICodCli) & vbCrLf & vbCrLf & GridImpresas.get_TextMatrix(r, vCFICli)

                            Application.DoEvents()

                            vLineaActual = r
                            sbCrearArchivoDocumental(print, GridImpresas.get_TextMatrix(vLineaActual, vCFINFac).Substring(0, 1), GridImpresas.get_TextMatrix(vLineaActual, vCFINFac).Substring(2, 3), GridImpresas.get_TextMatrix(vLineaActual, vCFINFac).Substring(8, 6), GridImpresas.get_TextMatrix(vLineaActual, vCFIFec), GridImpresas.get_TextMatrix(vLineaActual, vCFICodCli), GridImpresas.get_TextMatrix(vLineaActual, vCFICli), "I")

                            If vParar = True Then
                                If MsgBox("¿Detener creación de archivo documental?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbYes Then
                                    GoTo Fin
                                Else
                                    vParar = False
                                End If
                            End If
                        Next
                        '-----------------------------------------------

Fin:
                        sbQuitarInfo()

                        If vParar = True Then
                            MsgBox("Creación de archivo documental cancelado por el usuario.", MsgBoxStyle.Exclamation)
                        Else
                            MsgBox("Creación de archivo documental finalizado.", MsgBoxStyle.Information)
                        End If
                    End If
                    '=========================================================================================



                Case 1 'cerrar
                    Close()



                Case 2 'enviar e-mails
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                        vEnviosCorrectos = 0
                        vEnviosErroneos = 0

                        sbPonerInfo()

                        '---- inicializar impreso -------------------
                        Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
                        sbCargaTablaImpresos()

                        Dim print As New Informes.Impresos.clsImprimir()
                        print.Inicializar() '-INICIALIZAR EL OBJETO
                        print.Impresora = vIMPRESORA_Seleccionada

                        If vConfig.ImprimirAlbaranA5 = True Then
                            '#aki#
                        Else
                            print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
                        End If
                        '---------------------------------------------

                        For r As Short = 1 To GridEmail.Rows - 1
                            pnProgreso.Text = "Enviando E-mails...: " & GridEmail.get_TextMatrix(r, vCFECodCli) & vbCrLf & vbCrLf & GridEmail.get_TextMatrix(r, vCFECli)

                            Application.DoEvents()

                            vLineaActual = r
                            sbEnviarEmail(print, GridEmail.get_TextMatrix(r, vCFEEma))

                            If vParar = True Then
                                If MsgBox("¿Detener el envío de e-mails?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbYes Then
                                    Exit For
                                Else
                                    vParar = False
                                End If
                            End If
                        Next

                        sbQuitarInfo()

                        If vParar = True Then
                            MsgBox("Envío de e-mails cancelado por el usuario.", MsgBoxStyle.Exclamation)
                        End If

                        MsgBox("E-mails enviados:" & vbCrLf & "    - Correctos = " & Format(vEnviosCorrectos, "#,##0") & vbCrLf & "    - Fallidos = " & Format(vEnviosErroneos, "#,##0"), MsgBoxStyle.Information)
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click

        vParar = True

    End Sub

#End Region

#Region "Grid"

    Private Sub GridEmail_Click(sender As Object, e As EventArgs) Handles GridEmail.Click

        Try

            If GridEmail.Col = vCFEPDF Then
                Cursor = Cursors.WaitCursor 'reloj
                System.Diagnostics.Process.Start(vRutaArchivoDocumental.Facturas & "\" & GridEmail.get_TextMatrix(GridEmail.Row, vCFENFac) & ".pdf")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Cursor = Cursors.Default 'predeterminado 

    End Sub

    Private Sub GridImpresas_Click(sender As Object, e As EventArgs) Handles GridImpresas.Click

        Try

            If GridImpresas.Col = vCFIPDF Then
                Cursor = Cursors.WaitCursor 'reloj
                System.Diagnostics.Process.Start(vRutaArchivoDocumental.Facturas & "\" & GridImpresas.get_TextMatrix(GridImpresas.Row, vCFINFac) & ".pdf")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Cursor = Cursors.Default 'predeterminado 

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

            sbQuitarInfo()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid_Email()
            sbConfiguraTitulosGrid_Impresas()

            sbCargarGridEmails()
            sbCargarGridImpresas()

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

    Private Sub sbCargarGridEmails()
        Dim vLineaGrid As Integer = 0
        Dim vDatos() As String '(TipoDocumento|Serie|Letra|Numero|NombreCliente|Emails|CodCliente|FechaFactura)

        Try

            CGridFE.Borra_Grid()
            GridEmail.ScrollBars = ScrollBars.None
            GridEmail.EndUpdate()
            GridEmail.Rows = 100000
            GridEmail.BeginUpdate()

            For e As Short = 0 To vFacturas_Email.Count - 1
                vDatos = vFacturas_Email(e).Split("|")
                vLineaGrid = vLineaGrid + 1
                GridEmail(vLineaGrid, vCFENFac) = vDatos(0) & "-" & vDatos(1) & "-" & vDatos(2) & "-" & vDatos(3) 'TipoDoc-Serie-Letra-Numero
                GridEmail(vLineaGrid, vCFECli) = vDatos(4) 'nombre cliente
                GridEmail(vLineaGrid, vCFEEma) = vDatos(5) 'e-mail
                GridEmail(vLineaGrid, vCFEPDF) = ""
                GridEmail(vLineaGrid, vCFEOK) = ""
                GridEmail(vLineaGrid, vCFECodCli) = vDatos(6) 'cod.cliente
                GridEmail(vLineaGrid, vCFEFec) = vDatos(7) 'fecha factura
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        GridEmail.EndUpdate()
        GridEmail.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbCargarGridImpresas()
        Dim vLineaGrid As Integer = 0
        Dim vDatos() As String '(TipoDocumento|Serie|Letra|Numero|Copias|NombreCliente|CodCliente|Fecha Factura)

        Try

            CGridFI.Borra_Grid()
            GridImpresas.ScrollBars = ScrollBars.None
            GridImpresas.EndUpdate()
            GridImpresas.Rows = 100000
            GridImpresas.BeginUpdate()

            For e As Short = 0 To vFacturas_Imprimir.Count - 1
                vDatos = vFacturas_Imprimir(e).Split("|")
                vLineaGrid = vLineaGrid + 1
                GridImpresas(vLineaGrid, vCFINFac) = vDatos(0) & "-" & vDatos(1) & "-" & vDatos(2) & "-" & vDatos(3) '(TipoDocumento|Serie|Letra|Numero|Copias|NombreCliente|CodCliente|Fecha Factura)
                GridImpresas(vLineaGrid, vCFICli) = vDatos(5) 'nombre cliente                
                GridImpresas(vLineaGrid, vCFIPDF) = ""
                GridImpresas(vLineaGrid, vCFICodCli) = vDatos(6)
                GridImpresas(vLineaGrid, vCFIFec) = vDatos(7)
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        GridImpresas.EndUpdate()
        GridImpresas.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbConfiguraTitulosGrid_Email()

        Try

            sbInicializacionGrid(CGridFE)

            CGridFE.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridFE.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridFE.Tabla = GridEmail
            CGridFE.Forma = Me
            CGridFE.NumLineas = 1

            ' Titulos: Cabeceras de la Grid            
            '                      0         1      2      3    4       5           6
            CGridFE.Titulos = "Nº Factura|Cliente|E-mail| PDF | OK |codCliente|FechaFactura"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2  3  4
            CGridFE.NumCar = "014042040003003"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4
            CGridFE.Decimales = "0000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  01234
            CGridFE.Alinear = "20022"
            CGridFE.AlinearCab = "22222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    01234
            CGridFE.TipoCampo = "AAACC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridFE.NumCol = 7
            CGridFE.ColInvisible = 2

            CGridFE.Config_Grid()

            GridEmail.ExtendLastCol = False
            GridEmail.ScrollBars = ScrollBars.Vertical

            CGridFE.ListaDeImagenes(vCFEPDF, imageList1)
            CGridFE.ListaDeImagenes(vCFEOK, imageList1)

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

    Private Sub sbConfiguraTitulosGrid_Impresas()

        Try

            sbInicializacionGrid(CGridFI)

            CGridFI.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridFI.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridFI.Tabla = GridImpresas
            CGridFI.Forma = Me
            CGridFI.NumLineas = 25

            ' Titulos: Cabeceras de la Grid            
            '                      0         1      2       3            4
            CGridFI.Titulos = "Nº Factura|Cliente| PDF |cod.cliente|fecha factura"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2
            CGridFI.NumCar = "014082003"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 
            CGridFI.Decimales = "000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012
            CGridFI.Alinear = "202"
            CGridFI.AlinearCab = "222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    012
            CGridFI.TipoCampo = "AAC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridFI.NumCol = 5
            CGridFI.ColInvisible = 2

            CGridFI.Config_Grid()

            GridImpresas.ExtendLastCol = False
            GridImpresas.ScrollBars = ScrollBars.Vertical

            CGridFI.ListaDeImagenes(vCFIPDF, imageList1)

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

    Private Sub sbCrearArchivoDocumental(print As Informes.Impresos.clsImprimir, pTipo As String, pSerie As String, pNumero As String, pFechaFactura As String, pCodigoCliente As String, pNombreCliente As String, pTipoGrid As String)
        Dim vDocudocumental As String = ""
        Dim vTitudocumental As String = ""

        Try

            sbImprimirFactura(print, pTipo, pSerie, pNumero, False, False, 1)

            '---- Comprobar si ya esta generado el archivo -------------------------
            Dim vTiempoDoc As Short = 0
            Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                Threading.Thread.Sleep(1000)
                vTiempoDoc = vTiempoDoc + 1
            Loop

            If IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = False Then
                If pTipoGrid = "E" Then
                    GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaActual, vCFEPDF) = imageList1.Images(2)
                    GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaActual, vCFEPDF) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Else
                    GridImpresas.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaActual, vCFIPDF) = imageList1.Images(2)
                    GridImpresas.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaActual, vCFIPDF) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                End If
                sbGrabarSicoLog(Name, "Error al generar archivo PDF de factura '" & pTipo & "-" & pSerie & "-" & pNumero & "'")
                MsgBox("Error al generar archivo PDF de factura '" & pTipo & "-" & pSerie & "-" & pNumero & "'", MsgBoxStyle.Critical)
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

            If pTipoGrid = "E" Then 'emails
                GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaActual, vCFEPDF) = imageList1.Images(0)
                GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaActual, vCFEPDF) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Else 'impresas
                GridImpresas.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaActual, vCFIPDF) = imageList1.Images(0)
                GridImpresas.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaActual, vCFIPDF) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbEnviarEmail(print As Informes.Impresos.clsImprimir, pEmailDestino As String)

        If pEmailDestino.Trim = "" Then
            sbErrorEnvio("Destinatario sin E-mail")
            Exit Sub
        End If

        Try
            '---- verificar email destino -----------------------------------
            Dim vEmailDestino As New SicontrolesWindowsNET.Texto.SicoText
            vEmailDestino.MaxLength = 300
            vEmailDestino.Text = pEmailDestino
            sbVerificaEmail(vEmailDestino, Color.Red, Color.Black)
            If vEmailDestino.ForeColorTexto = Color.Red Then
                sbErrorEnvio("Email de destino no valido: " & pEmailDestino)
                vEmailDestino.Dispose()
                Exit Sub
            End If
            vEmailDestino.Dispose()
            '----------------------------------------------------------------

            sbImprimirFactura(print, GridEmail.get_TextMatrix(vLineaActual, vCFENFac).Substring(0, 1), GridEmail.get_TextMatrix(vLineaActual, vCFENFac).Substring(2, 3), GridEmail.get_TextMatrix(vLineaActual, vCFENFac).Substring(8, 6), False, False, 1)

            '---- Comprobar si ya esta generado el archivo -------------------------
            Dim vTiempoDoc As Short = 0
            Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                Threading.Thread.Sleep(1000)
                vTiempoDoc = vTiempoDoc + 1
            Loop

            If IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = False Then
                sbErrorEnvio("Archivo adjunto no encontrado")
            End If
            '-----------------------------------------------------------------------

            With vSicoEMail
                .ServidorSMTP = vCorreo.ServidorSMTP
                .SSL = vCorreo.ConexionSSL
                .PuertoSMTP = SDbl(vCorreo.PuertoSMTP)
                .Usuario = vCorreo.UsuarioCorreo
                .Codigo = vCorreo.ClaveCorreo
                .De = vCorreo.Email

                If pEmailDestino.Split(";").Length > 1 Then
                    .Para = pEmailDestino.Split(";")(0)
                    .CC = pEmailDestino.ToString.Substring(pEmailDestino.ToString.IndexOf(";") + 1)
                Else
                    .Para = pEmailDestino
                    .CC = ""
                End If

                .CCO = ""
                .TituloCorreo = vCorreo.DatosEnvioFacturas.Asunto

                If vCorreo.DatosEnvioFacturas.NumeroEnAsunto = True Then
                    .TituloCorreo = .TituloCorreo & GridEmail.get_TextMatrix(vLineaActual, vCFENFac)
                End If

                .CuerpoCorreo = vCorreo.DatosEnvioFacturas.Mensaje
                .CuerpoCorreoHTML = vCorreo.DatosEnvioFacturas.Mensaje.Replace(ControlChars.CrLf, "<BR>")
                .Adjuntos = vArchivosTenmporales & "\" & vNombreDoc & ".pdf"
                .ContentType = ""
                .ConfirmacionLectura = vCorreo.Acuserecibo
                .EnviarCorreo()
            End With

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbErrorEnvio(pMensaje As String)

        vEnviosErroneos = vEnviosErroneos + 1
        GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaActual, vCFEOK) = imageList1.Images(2)
        GridEmail.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaActual, vCFEOK) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
        sbGrabarSicoLog(Name, pMensaje)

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

        pnProgreso.Text = ""

        Application.DoEvents()

    End Sub

    Private Sub vSicoEMail_FinalizadaConexionSeridor(Mensaje As String) Handles vSicoEMail.FinalizadaConexionSeridor

    End Sub

#End Region

End Class
