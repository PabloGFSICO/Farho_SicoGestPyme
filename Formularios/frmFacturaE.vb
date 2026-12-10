Imports System.IO
Imports System.Xml
Imports System.Drawing.Printing

Public Class frmFacturaE

#Region "Definiciones"
    Dim peF2Cli As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================
    'Declaraciones para Grid 
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNFactura As Integer = 0 'Col. Numero Factura
    Dim vCFecha As Integer = 1 'Col. Fecha
    Dim vCAlbaran As Integer = 2 'Col. Albaran
    Dim vCNeto As Integer = 3 'Col. Importe NEto
    Dim vCDto As Integer = 4 'Col. Descuento
    Dim vCPorte As Integer = 5 'Col. Portes
    Dim vcRaee As Integer = 6 ' Col. Raees
    Dim vCBase1 As Integer = 7 'Col. Importe Base 1
    Dim vCBase2 As Integer = 8 'Col. Importe Base 2
    Dim vCBase3 As Integer = 9 'Col. Importe Base 3
    Dim vCTotal As Integer = 10 'Col. Importe Total
    Dim vCXML As Integer = 11 'Col. Se hizo XML
    Dim vCFirmada As Integer = 12 'Col. Se Firmo
    Dim vCGenerada As Integer = 13 'Col. Generar Fra
    Dim vCTipo As Integer = 14 'Col. Tipo Factura
    Dim vCNFactu As Integer = 15 'Col. Numero Factura
    Dim vCLetraSerie As Integer = 16 'Col. Letra Serie
    Dim vCSerie As Integer = 17 'Col. Serie
    Dim vCImpIva1 As Integer = 18 'Col. Importe Iva1
    Dim vCImpIva2 As Integer = 19 'Col. Importe Iva2
    Dim vCImpIva3 As Integer = 20 'Col. Importe Iva3
    Dim vCImpRec1 As Integer = 21 'Col. Importe Rec1
    Dim vCImpRec2 As Integer = 22 'Col. Importe Rec2
    Dim vCImpRec3 As Integer = 23 'Col. Importe Rec3
    Dim vCImpReten As Integer = 24 'Col. Importe Retencion
    Dim vCIva1 As Integer = 25 'Col. Iva1
    Dim vCIva2 As Integer = 26 'Col. Iva2
    Dim vCIva3 As Integer = 27 'Col. Iva3
    Dim vCRec1 As Integer = 28 'Col.  Rec1
    Dim vCRec2 As Integer = 29 'Col.  Rec2
    Dim vCRec3 As Integer = 30 'Col.  Rec3
    Dim vCReten As Integer = 31 'Col.  Retencion
    Dim vCFPago As Integer = 32 'Col. Forma de Pago
    '================================================

    Dim sNombreDirectorio As String, sCadenaFacturas As String
    Dim bCabeceraGenerada As Boolean, bHayXml As Boolean
    Dim sDirecionInternet As String, sDirecionVerInternet As String

    ' Variable para la grabacion y lectura de fichero XML
    Dim vFicheroXML As FileStream
    Dim XMLWriter As XmlTextWriter


    ' Variables para estilos de la grid
    Dim StyloLineaVerde_ As C1.Win.C1FlexGrid.CellStyle
    Dim StyloLineaBlanca_ As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    Dim vVencimientos As New SicoClasesNET2013.clsVencimientos
    Dim bHayVencimientos As Boolean
    Dim sFormaPago As String
    Dim sDesPago As String, sTipoPago As String
    Dim dImporteFacturaCalculo As Double
    Dim sFechaFactura As String
    Dim bGenerarBancoEmisor As Boolean
    Dim bGenerarBancoReceptor As Boolean

    ' Para Imprimir ListBox
    Private WithEvents docToPrint As New PrintDocument


    ' Tipo Para datos de Cliente
    Private Structure tCliente
        Dim NombreComercial As String
        Dim RazonSocial As String
        Dim Direccion As String
        Dim Poblacion As String
        Dim CodPostal As String
        Dim Provincia As String
        Dim Dni As String
        Dim Banco As String
        Dim Agencia As String
        Dim Ccc1 As String
        Dim Ccc2 As String
        Dim Dc As String
        Dim NCta As String
        Dim Dia1 As String
        Dim Dia2 As String
        Dim Dia3 As String
        Dim PaisCliente As String
        Dim Persona As String
        Dim Residencia As String
        Dim Iban As String
        Dim Swift As String
        Dim DirPago As String
        Dim CPosPago As String
        Dim PoblaPago As String
        Dim ProvPago As String
    End Structure

    Dim vCliente As tCliente

    Private Structure tDireccionesFace
        Dim Direccion As String
        Dim Cpostal As String
        Dim Poblacion As String
        Dim Provincia As String
        Dim Pais As String
        Dim NomRepre As String
        Dim Ape1Repre As String
        Dim Ape2Repre As String
        Dim TelfonoCon As String
        Dim FaxCon As String
        Dim WebCon As String
        Dim EmailCon As String
        Dim PersonaCon As String
        Dim CnaeCon As String
        Dim INECon As String
        Dim OtroCon As String
        Dim GLN As String
        Dim PtoLog As String
    End Structure

    Dim TablaDirecciones() As tDireccionesFace



#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Cliente
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aFec(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'Unidad Tramitacion
                    vIdxTablaBusca = iFace

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        FocoOG.Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        Dim sTexto As String

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Cliente
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                If fnLeer_Cliente = False Then
                    aAlf(vIndice).Text = ""
                    pnDesOrganos.Text = ""
                    aAlf(vIndice).Focus()
                    Exit Sub
                                    End If

                sbBusca_Facturas_Generadas()

            Case 1 'Unidad Tramitacion
                If aAlf(vIndice).FocoSiguiente <> FocoOG.hWnd Then Exit Sub

                If lsTablas(iFace).GetEqual("Unidad_Tramitacion='" & aAlf(vIndice).Text & "'") = True Then
                    sTexto = "Oficina Contable: " & lsTablas(iFace).Fila("Oficina_Contable").ToString.Trim & " - " & lsTablas(iFace).Fila("Descripcion_Oficina").ToString.Trim & vbCrLf
                    sTexto = sTexto & "Organo Gestor: " & lsTablas(iFace).Fila("Organo_Gestor").ToString.Trim & " - " & lsTablas(iFace).Fila("Descripcion_Organo").ToString.Trim & vbCrLf
                    sTexto = sTexto & "Unidad Tramitacion: " & lsTablas(iFace).Fila("Unidad_Tramitacion").ToString.Trim & " - " & lsTablas(iFace).Fila("Descripcion_Unidad").ToString.Trim
                    pnDesOrganos.Text = sTexto
                Else
                    aAlf(vIndice).Text = ""
                    pnDesCliente.Text = ""
                    aAlf(vIndice).Focus()
                    Exit Sub
                End If
        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'SALIR                                
                    Close()
                    Exit Select

                Case 1 ' Certificados
                    AbreForm(frmCertificados, True)
                    frmCertificados = Nothing

                    sbLeer_DireccionesInternet()

                    aAlf(0).Focus()

                Case 2 ' Unidades Tramitacion
                    AbreForm(frmFACE, True)
                    frmFACE = Nothing
                    aAlf(0).Focus()


            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones Btn"
    Private Sub frmFacturaE_aBtn_SICOBoton_OnClick(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        Dim Proceso As New System.Diagnostics.Process

        vIndice = aBtn.Index(sender)

        Select Case vIndice
            Case 0 'Ejecutar
                'sbMostrarMensaje("Facturacion Electronica", "Leyendo Facturas") '#borrar# - 22/08/2019
                sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo Facturas...", False, Color.Green)

                Application.DoEvents()

                sbLeer_Facturas()

                'sbOcultarMensaje(Me)'#borrar# - 22/08/2019
                sbMostrarMensaje(eTipoMensaje.Info, False)



            Case 1 'Generar Factura Electronica
                If aAlf(1).Text.Trim = "" Then
                    MsgBox("La Unidad de Tramitación no puede estar vacia", MsgBoxStyle.Information, "Facturación Electrónica")
                    aAlf(1).Focus()
                    Exit Sub
                End If

                'sbMostrarMensaje("Facturacion Electronica", "Generando Archivo XML") '#borrar# 22/08/2019
                sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo XML...", False, Color.Green)

                Application.DoEvents()

                sbGenera_Factura()

                sbBusca_Facturas_Generadas()
                sbMira_Xml_Generados()

                'Desmarca_Validados
                For i = 1 To Grid.Rows - 1
                    If CGrid.Text(i, Grid.Col) = "1" Then
                        CGrid.Text(i, Grid.Col) = "0"
                    End If
                Next i

                'sbOcultarMensaje(Me) '#borrar# - 22/08/2019
                sbMostrarMensaje(eTipoMensaje.Info, False)

                Grid.Focus()



            Case 2 'Ver XML
                Proceso.StartInfo.FileName = sNombreDirectorio & "\" & cboFac.Text
                Proceso.Start()

                Grid.Focus()



            Case 3 'Imprimir Errores XML
                If fnDialogoSeleccionaImpresora(2, 1) = True Then
                    docToPrint.PrinterSettings.PrinterName = vIMPRESORA_Seleccionada
                    docToPrint.Print()
                End If



            Case 4 'Visualizar Factura Electronica
                If sDirecionVerInternet.Trim <> "" Then
                    Proceso.StartInfo.FileName = sDirecionVerInternet.Trim
                    Proceso.Start()
                    Grid.Focus()
                End If



            Case 5 ' Firmar Factura Electronica
                If cboFac.Text = "" Then aAlf(0).Focus() : Exit Sub

                AbreForm(frmSaca_Certi, True)
                frmSaca_Certi = Nothing
                sbMira_Esta_Firmada()
                Grid.Focus()



            Case 6 ' Validar Factura Electronica
                If sDirecionInternet.Trim <> "" Then
                    Proceso.StartInfo.FileName = sDirecionInternet.Trim
                    Proceso.Start()
                    Grid.Focus()
                End If
                Grid.Focus()
        End Select

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            'sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            'CGrid = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            'sbConfigurar_ArraysCtrl()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Me.Top = (Me.Parent.ClientSize.Height - Me.Height) / 2
            'Panel1.Size = Me.Size
            'Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            sbMirarPermisosEspeciales() 'lopd

            If fnAbrirTablas() = False Then vSalir = True

            FocoG.Left = FocoG.Width * -1
            FocoOG.Left = FocoOG.Width * -1


            sbCarga_Monedas()
            sbCarga_Bancos()
            sbLeer_DireccionesInternet()

            sNombreDirectorio = vDirectorio & "\FACTURASELECTRONICAS" & vAnoCurso

            ' Miro si existe el Directorio
            If Dir(sNombreDirectorio, vbDirectory) = "" Then
                MkDir(sNombreDirectorio)
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid()


        'Panel1.Visible = False

        Cursor = Cursors.Default

        aAlf(0).Focus()

    End Sub

#End Region

#Region "Grid"
    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick
        Select Case Grid.Col
            Case vCGenerada
                If CGrid.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "1"
                Else
                    CGrid.Text(Grid.Row, Grid.Col) = "0"
                End If
        End Select
    End Sub

#End Region


#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            If fnAbreTablaAux(iAux1, iDirFace, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAux2, IBPa, Me.Name) = False Then Exit Function

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnLeer_Cliente() As Boolean

        Dim vCposPais As String
        Dim vSQL As String

        fnLeer_Cliente = False

        Try
            vCposPais = "(Select IsoAlfa FROM " & lsTablas(iPais).Tabla_Parseada & " Where Codigo=c.Pais) as CodPais"
            vSQL = "SELECT *," & vCposPais & " FROM " & lsTablas(iCli).Tabla_Parseada & " c WHERE c.Codigo='" & aAlf(0).Text & "'"

            lsTablas(iCli).Lector_Cargar(vSQL)

            Do Until lsTablas(iCli).Lector.Read = False
                pnDesCliente.Text = lsTablas(iCli).Lector("NombreComercial")
                sbLeer_Datos_Cliente()
                fnLeer_Cliente = True
            Loop

            lsTablas(iCli).Lector.Close()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Function

    Private Function fnReemplazar(Texto) As String
        Dim Tabla(0 To 1, 0 To 14)
        Tabla(0, 0) = "á" : Tabla(1, 0) = "a"
        Tabla(0, 1) = "Á" : Tabla(1, 1) = "A"
        Tabla(0, 2) = "é" : Tabla(1, 2) = "e"
        Tabla(0, 3) = "É" : Tabla(1, 3) = "E"
        Tabla(0, 4) = "í" : Tabla(1, 4) = "i"
        Tabla(0, 5) = "Í" : Tabla(1, 5) = "I"
        Tabla(0, 6) = "ó" : Tabla(1, 6) = "o"
        Tabla(0, 7) = "Ó" : Tabla(1, 7) = "O"
        Tabla(0, 8) = "ú" : Tabla(1, 8) = "u"
        Tabla(0, 9) = "Ú" : Tabla(1, 9) = "U"
        Tabla(0, 10) = "ñ" : Tabla(1, 10) = "ñ"
        Tabla(0, 11) = "Ñ" : Tabla(1, 11) = "Ñ"
        Tabla(0, 12) = "º" : Tabla(1, 12) = ""
        Tabla(0, 13) = "ª" : Tabla(1, 13) = ""
        For i = 0 To 14
            Texto = Replace(Texto, Tabla(0, i), Tabla(1, i))
        Next i
        Return UCase(Texto)
    End Function



#End Region

#Region "Procedimientos"

    Private Sub sbBusca_Facturas_Generadas()

        Dim vArchivo As String
        Dim sNombreFichero As String

        cboFac.Items.Clear()

        sCadenaFacturas = "|"
        For Each vArchivo In Directory.GetFiles(sNombreDirectorio)

            If InStr(vArchivo, aAlf(0).Text) <> 0 Then
                sNombreFichero = Mid(vArchivo, sNombreDirectorio.Length + 2)
                cboFac.Items.Add(sNombreFichero)
                sCadenaFacturas = sCadenaFacturas & Mid(sNombreFichero, 7, 1) & Mid(sNombreFichero, 8, 3) & Mid(sNombreFichero, 11, 6) & "|"
                '         SortLstCboBoxItem Fac(0), vArchivo.name, , False
            End If
        Next
        If cboFac.Items.Count > 0 Then cboFac.SelectedIndex = 0

    End Sub

    Sub sbCalculo_Vencimientos()


        If Val(sFormaPago) = 0 Then Exit Sub



        Try
            If lsTablas(iFPa).GetEqual("Codigo='" & sFormaPago & "'") = False Then Exit Sub

            sDesPago = lsTablas(iFPa).Fila("Nombre")
            sTipoPago = lsTablas(iFPa).Fila("TipoPago")

            ' Cargo los Vencimientos


            ' Antes que nada miro a ver si hay algun vencimiento en la forma de pago
            bHayVencimientos = False

            For i = 3 To 14
                If lsTablas(iFPa).Fila(i) <> 0 Then
                    bHayVencimientos = True
                    Exit For
                End If
            Next i

            'Si hay vencimientos hago el calculo con estos
            If bHayVencimientos Then
                For i = 3 To 14
                    vVencimientos.Vencimiento = lsTablas(iFPa).Fila(i)
                Next i
            Else
                ' Si no hay vencimientos, pongo como unico vencimiento 1 dia.
                ' Esto es porque sino no genera bien la factura
                For i = 1 To 12
                    If i = 1 Then
                        vVencimientos.Vencimiento = 1
                    Else
                        vVencimientos.Vencimiento = 0
                    End If
                Next i
            End If

            ' Fecha Emisión
            vVencimientos.FechaFra = sFechaFactura
            ' Dias Fijos de Pago
            vVencimientos.DiaFijo = vCliente.Dia1
            vVencimientos.DiaFijo = vCliente.Dia2
            vVencimientos.DiaFijo = vCliente.Dia3

            ' Importe Factura
            vVencimientos.ImporteFactura = dImporteFacturaCalculo

            ' Calcula los Vencimientos
            vVencimientos.DecimalesRedondeo = vDecimales.Venta
            vVencimientos.CalculaVencimiento()


            bGenerarBancoEmisor = False
            bGenerarBancoReceptor = False

            If lsTablas(iTPag).GetEqual("Codigo='" & sTipoPago & "'") = True Then
                If lsTablas(iTPag).Fila("Banco") = "P" Then bGenerarBancoEmisor = True
                If lsTablas(iTPag).Fila("Banco") = "C" Then bGenerarBancoReceptor = True
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbCarga_Bancos()

        Try
            aCbo(1).Items.Clear()


            Dim vDSet As New DataSet
            vDSet = lsTablas(IBan).SeleccionarSQLaDataSet("Select Codigo, CONCAT(codigo,'-',Nombre) as sBanco FROM [" & vCodEmpre & "Bancos] ORDER BY Codigo")
            aCbo(1).DataSource = vDSet.Tables(0)
            aCbo(1).DisplayMember = "sBanco" 'Campo que se muestra en el combo            
            aCbo(1).ValueMember = "Codigo" 'Campo del valor a guardar            

            vDSet.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCarga_Errores(ByVal sMensaje As String)
        lstErrores.Items.Add(sMensaje)
    End Sub

    Private Sub sbCarga_Monedas()
        Try
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("Euro")
            aCbo(0).Items.Add("Libra")
            aCbo(0).SelectedIndex = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ForeColorColFija = Color.White
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaImpar = Color.White
            'sbInicializacionGrid(CGrid)


            Grid.Top = 0

            Dim vNLineas As Integer = Int(pnGrid.Height / Grid.get_RowHeight(0)) - 1
            CGrid.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0       1        2        3         4          5       6
            CGrid.Titulos = "Nº Factura|Fecha|Albarán|Imp. Neto|Dto|Portes|Raees|Base1|Base2|Base3|Total Fra| XML |Firmada|Generar|Tipo|NFactura|LetraSerie|Serie|ImporteIva1|ImporteIva2|ImporteIva3|ImporteRec1|ImporteRec2|ImporteRec3|ImporteReten|Iva1|Iva2|Iva3|Rec1|Rec2|Rec3|Rten|Forma Pago"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5
            CGrid.NumCar = "012008010010009008008010010010010001001001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "0000000202020202020202000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGrid.Alinear = "22211111111222"
            CGrid.AlinearCab = "22222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGrid.TipoCampo = "AAANNNNNNNNAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 33 '32
            CGrid.ColInvisible = 19

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCXML, ImageList1)
            CGrid.ListaDeImagenes(vCFirmada, ImageList1)
            CGrid.ListaDeImagenes(vCGenerada, ImageList1)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18 '+18 = ancho scroll

            '------------------------------------------------------------

            StyloLineaVerde_ = Grid.Styles.Add("LineaVerde")
            StyloLineaBlanca_ = Grid.Styles.Add("LineaBlanca")

            StyloLineaVerde_.BackColor = fnPonColor(eColor.VerdeClaro)
            StyloLineaBlanca_.BackColor = Color.White

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCXML, Grid.Rows - 1, vCXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCFirmada, Grid.Rows - 1, vCFirmada) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCGenerada, Grid.Rows - 1, vCGenerada) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGenera_Cabecera(ByVal iLinea As Integer)

        Dim sNombreFichero As String
        Dim sPersonaJuridicaEmisor As String

        Try

            sPersonaJuridicaEmisor = "J"
            lstErrores.Items.Clear()


            ' La extension la tomo del fichero de FACE. Si no se puso unidad Tramitacion la extension es xml
            If aAlf(1).Text.Trim = "" Then
                sNombreFichero = sNombreDirectorio & "\" & aAlf(0).Text.Trim & "-" & CGrid.Text(iLinea, vCTipo) & CGrid.Text(iLinea, vCSerie) & CGrid.Text(iLinea, vCNFactu) & ".XML"
            Else
                sNombreFichero = sNombreDirectorio & "\" & aAlf(0).Text.Trim & "-" & CGrid.Text(iLinea, vCTipo) & CGrid.Text(iLinea, vCSerie) & CGrid.Text(iLinea, vCNFactu) & "." & lsTablas(iFace).Fila("Extension_Fichero")
            End If

            ' Se crea el fichero y el objeto para escribir el XML
            vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
            XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
            XMLWriter.Formatting = Formatting.Indented

            ' Lineas de Encabezado del Documento
            XMLWriter.WriteProcessingInstruction("xml", "version=" & Chr(34) & "1.0" & Chr(34) & " encoding=” & Chr(34) & "ISO-8859-1" & Chr(34))

            XMLWriter.WriteStartElement("fe:Facturae")

            XMLWriter.WriteAttributeString("xmlns:ds", "http://www.w3.org/2000/09/xmldsig#")
            XMLWriter.WriteAttributeString("xmlns:fe", "http://www.facturae.es/Facturae/2009/v3.2/Facturae")


            ' <FileHeader>
            XMLWriter.WriteStartElement("FileHeader") ' Abro <FileHeader>
            XMLWriter.WriteElementString("SchemaVersion", "3.2") ' Los que se abren y cierran
            XMLWriter.WriteElementString("Modality", "I") ' Los que se abren y cierran
            XMLWriter.WriteElementString("InvoiceIssuerType", "EM") ' Los que se abren y cierran

            XMLWriter.WriteStartElement("Batch") ' Abro <Batch>
            XMLWriter.WriteElementString("BatchIdentifier", CGrid.Text(iLinea, vCTipo) & "-" & CGrid.Text(iLinea, vCSerie) & "/" & CGrid.Text(iLinea, vCNFactu)) ' Los que se abren y cierran
            XMLWriter.WriteElementString("InvoicesCount", "1") ' Los que se abren y cierran

            XMLWriter.WriteStartElement("TotalInvoicesAmount") ' Abro <TotalInvoicesAmount>
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(CGrid.Value(iLinea, vCTotal), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TotalInvoicesAmount>

            XMLWriter.WriteStartElement("TotalOutstandingAmount") ' Abro <TotalOutstandingAmount>
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(CGrid.Value(iLinea, vCTotal), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TotalOutstandingAmount>

            XMLWriter.WriteStartElement("TotalExecutableAmount") ' Abro <TotalExecutableAmount>
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(CGrid.Value(iLinea, vCTotal), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TotalExecutableAmount>

            XMLWriter.WriteElementString("InvoiceCurrencyCode", UCase(fnLeft(aCbo(0).Text, 3))) ' Los que se abren y cierran

            XMLWriter.WriteEndElement()               ' Cierro <Batch>
            XMLWriter.WriteEndElement()               ' Cierro <FileHeader>


            ' Datos del Emisor
            XMLWriter.WriteStartElement("Parties") ' Abro <Parties>

            XMLWriter.WriteStartElement("SellerParty") ' Abro <SellerParty>

            XMLWriter.WriteStartElement("TaxIdentification") ' Abro <TaxIdentification>
            XMLWriter.WriteElementString("PersonTypeCode", sPersonaJuridicaEmisor) ' Los que se abren y cierran
            XMLWriter.WriteElementString("ResidenceTypeCode", "R") ' Los que se abren y cierran
            If vCIFEmpre.Trim = "" Then sbCarga_Errores("Falta CIF Emisor")
            XMLWriter.WriteElementString("TaxIdentificationNumber", vCIFEmpre) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TaxIdentification>

            XMLWriter.WriteStartElement("LegalEntity") ' Abro <LegalEntity>
            XMLWriter.WriteElementString("CorporateName", fnReemplazar(vRazEmpre)) ' Los que se abren y cierran

            XMLWriter.WriteStartElement("AddressInSpain") ' Abro <AddressInSpain>
            XMLWriter.WriteElementString("Address", fnReemplazar(vDirEmpre)) ' Los que se abren y cierran
            If vPostEmpre.Trim = "" Then sbCarga_Errores("Falta C.Postal Emisor")
            XMLWriter.WriteElementString("PostCode", fnReemplazar(vPostEmpre)) ' Los que se abren y cierran
            If vPobEmpre.Trim = "" Then sbCarga_Errores("Falta Población Emisor")
            XMLWriter.WriteElementString("Town", fnReemplazar(vPobEmpre)) ' Los que se abren y cierran
            If vProvEmpre.Trim = "" Then sbCarga_Errores("Falta Provincia Emisor")
            XMLWriter.WriteElementString("Province", fnReemplazar(vProvEmpre)) ' Los que se abren y cierran
            XMLWriter.WriteElementString("CountryCode", "ESP") ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <AddressInSpain>

            XMLWriter.WriteEndElement()               ' Cierro <LegalEntity>
            XMLWriter.WriteEndElement()               ' Cierro <SellerParty>

            XMLWriter.WriteStartElement("BuyerParty") ' Abro <BuyerParty>

            XMLWriter.WriteStartElement("TaxIdentification") ' Abro <TaxIdentification>
            If vCliente.Persona.Trim = "" Then sbCarga_Errores("Falta Tipo Persona Cliente")
            XMLWriter.WriteElementString("PersonTypeCode", vCliente.Persona) ' Los que se abren y cierran
            If vCliente.Residencia.Trim = "" Then sbCarga_Errores("Falta Tipo Residencia Cliente")
            XMLWriter.WriteElementString("ResidenceTypeCode", vCliente.Residencia) ' Los que se abren y cierran
            If vCliente.Dni.Trim = "" Then sbCarga_Errores("Falta CIF Cliente")
            XMLWriter.WriteElementString("TaxIdentificationNumber", vCliente.Dni) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TaxIdentification>

            ' Oficina Contable, Organo Gestor, Unidad Tramitacion
            If aAlf(1).Text.Trim <> "" Then
                sbLeer_DireccionesFace() ' Aqui leo las direcciones de cada organo

                XMLWriter.WriteStartElement("AdministrativeCentres") ' Abro <AdministrativeCentres>

                For i = 0 To 2
                    sbGrabar_XML_AdministrativeCentre(i)
                Next

                XMLWriter.WriteEndElement()               ' Cierro <AdministrativeCentres>
            End If
            ' ***

            XMLWriter.WriteStartElement("LegalEntity") ' Abro <LegalEntity>

            If vCliente.RazonSocial.Trim = "" Then sbCarga_Errores("Falta Razón Social Cliente")
            XMLWriter.WriteElementString("CorporateName", vCliente.RazonSocial) ' Los que se abren y cierran

            XMLWriter.WriteStartElement("AddressInSpain") ' Abro <AddressInSpain>
            If vCliente.Direccion.Trim = "" Then sbCarga_Errores("Falta Dirección Cliente")
            XMLWriter.WriteElementString("Address", fnReemplazar(vCliente.Direccion)) ' Los que se abren y cierran
            If vCliente.CodPostal.Trim = "" Then sbCarga_Errores("Falta C.Postal Cliente")
            XMLWriter.WriteElementString("PostCode", vCliente.CodPostal) ' Los que se abren y cierran
            If vCliente.Poblacion.Trim = "" Then sbCarga_Errores("Falta Poblacion Cliente")
            XMLWriter.WriteElementString("Town", fnReemplazar(vCliente.Poblacion)) ' Los que se abren y cierran
            If vCliente.Provincia.Trim = "" Then sbCarga_Errores("Falta Provincia Cliente")
            XMLWriter.WriteElementString("Province", fnReemplazar(vCliente.Provincia)) ' Los que se abren y cierran
            If vCliente.PaisCliente = "" Then
                XMLWriter.WriteElementString("CountryCode", "ESP") ' Los que se abren y cierran
            Else
                XMLWriter.WriteElementString("CountryCode", vCliente.PaisCliente) ' Los que se abren y cierran
            End If
            XMLWriter.WriteEndElement()               ' Cierro <AddressInSpain>

            XMLWriter.WriteEndElement()               ' Cierro <LegalEntity>

            XMLWriter.WriteEndElement()               ' Cierro <BuyerParty>

            XMLWriter.WriteEndElement()               ' Cierro <Parties>


            ' Datos Factura
            XMLWriter.WriteStartElement("Invoices") ' Abro <Invoices>

            XMLWriter.WriteStartElement("Invoice") ' Abro <Invoice>

            XMLWriter.WriteStartElement("InvoiceHeader") ' Abro <InvoiceHeader>
            XMLWriter.WriteElementString("InvoiceNumber", CGrid.Text(iLinea, vCTipo) & CGrid.Text(iLinea, vCSerie) & CGrid.Text(iLinea, vCNFactu)) ' Los que se abren y cierran
            XMLWriter.WriteElementString("InvoiceDocumentType", "FC") ' Los que se abren y cierran
            XMLWriter.WriteElementString("InvoiceClass", "OO") ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <InvoiceHeader>

            XMLWriter.WriteStartElement("InvoiceIssueData") ' Abro <InvoiceIssueData>
            XMLWriter.WriteElementString("IssueDate", Convert.ToDateTime(CGrid.Text(iLinea, vCFecha)).ToString("yyyy-MM-dd")) ' Los que se abren y cierran
            XMLWriter.WriteElementString("InvoiceCurrencyCode", UCase(fnLeft(aCbo(0).Text, 3))) ' Los que se abren y cierran
            XMLWriter.WriteElementString("TaxCurrencyCode", UCase(fnLeft(aCbo(0).Text, 3))) ' Los que se abren y cierran
            XMLWriter.WriteElementString("LanguageName", "es") ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <InvoiceIssueData>

            XMLWriter.WriteStartElement("TaxesOutputs") ' Abro <TaxesOutputs>

            ' Grabo las Bases
            If SDbl(CGrid.Text(iLinea, vCBase1)) <> 0 Then sbGrabar_XML_Tax(iLinea, 1)
            If SDbl(CGrid.Text(iLinea, vCBase2)) <> 0 Then sbGrabar_XML_Tax(iLinea, 2)
            If SDbl(CGrid.Text(iLinea, vCBase3)) <> 0 Then sbGrabar_XML_Tax(iLinea, 3)

            XMLWriter.WriteEndElement()               ' Cierro <TaxesOutputs>

            ' Retencion
            If SDbl(CGrid.Text(iLinea, vCImpReten)) <> 0 Then
                XMLWriter.WriteStartElement("TaxesWithheld") ' Abro <TaxesWithheld>

                sbGrabar_XML_Tax(iLinea, 4)

                XMLWriter.WriteEndElement()               ' Cierro <TaxesWithheld>
            End If

            XMLWriter.WriteStartElement("InvoiceTotals") ' Abro <InvoiceTotals>
            ' Eduardo. Aquí va el improte neto
            '*XMLWriter.WriteElementString("TotalGrossAmount", Replace(Format(CGrid.Value(iLinea, vCBase1) + CGrid.Value(iLinea, vCBase2) + CGrid.Value(iLinea, vCBase3), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteElementString("TotalGrossAmount", Replace(Format(CGrid.Value(iLinea, vCNeto), "#0.00"), ",", ".")) ' Los que se abren y cierran

            ' Descuentos
            If SDbl(CGrid.Text(iLinea, vCDto)) <> 0 Then
                XMLWriter.WriteStartElement("GeneralDiscounts") ' Abro <GeneralDiscounts>
                XMLWriter.WriteStartElement("Discount") ' Abro <Discount>
                XMLWriter.WriteElementString("DiscountReason", "Descuento Pronto Pago") ' Los que se abren y cierran
                XMLWriter.WriteElementString("DiscountRate", "0") ' Los que se abren y cierran
                XMLWriter.WriteElementString("DiscountAmount", Replace(Format(CGrid.Value(iLinea, vCDto), "#0.00"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteEndElement()               ' Cierro <Discount>
                XMLWriter.WriteEndElement()               ' Cierro <GeneralDiscounts>
            End If

            ' Portes
            If SDbl(CGrid.Text(iLinea, vCPorte)) <> 0 Then
                XMLWriter.WriteStartElement("GeneralSurcharges") ' Abro <GeneralSurcharges>

                XMLWriter.WriteStartElement("Charge") ' Abro <Charge> 
                XMLWriter.WriteElementString("ChargeReason", "Portes") ' Los que se abren y cierran
                'XMLWriter.WriteElementString("ChargeRate", "0") ' Los que se abren y cierran 'Eduardo. No lleva esto
                XMLWriter.WriteElementString("ChargeAmount", Replace(Format(CGrid.Value(iLinea, vCPorte), "#0.000000"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteEndElement()               ' Cierro <Charge>

                XMLWriter.WriteEndElement()               ' Cierro <GeneralSurcharges>
            End If

            ' Raees
            If SDbl(CGrid.Text(iLinea, vcRaee)) <> 0 Then
                XMLWriter.WriteStartElement("GeneralSurcharges") ' Abro <GeneralSurcharges>

                XMLWriter.WriteStartElement("Charge") ' Abro <Charge> 
                XMLWriter.WriteElementString("ChargeReason", "Raees") ' Los que se abren y cierran
                XMLWriter.WriteElementString("ChargeAmount", Replace(Format(CGrid.Value(iLinea, vcRaee), "#0.000000"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteEndElement()               ' Cierro <Charge>

                XMLWriter.WriteEndElement()               ' Cierro <GeneralSurcharges>
            End If

            If SDbl(CGrid.Text(iLinea, vCDto)) <> 0 Then
                XMLWriter.WriteElementString("TotalGeneralDiscounts", Replace(Format(CGrid.Value(iLinea, vCDto), "#0.00"), ",", ".")) ' Los que se abren y cierran
            End If


            If SDbl(CGrid.Text(iLinea, vCPorte)) + SDbl(CGrid.Text(iLinea, vcRaee)) <> 0 Then
                XMLWriter.WriteElementString("TotalGeneralSurcharges", Replace(Format(CGrid.Value(iLinea, vCPorte) + CGrid.Value(iLinea, vcRaee), "#0.00"), ",", ".")) ' Los que se abren y cierran
            End If

            XMLWriter.WriteElementString("TotalGrossAmountBeforeTaxes", Replace(Format(CGrid.Value(iLinea, vCBase1) + CGrid.Value(iLinea, vCBase2) + CGrid.Value(iLinea, vCBase3), "#0.00"), ",", ".")) ' Los que se abren y cierran

            Dim dTotalImpuestos As Double
            dTotalImpuestos = CGrid.Value(iLinea, vCImpIva1) + CGrid.Value(iLinea, vCImpIva2) + CGrid.Value(iLinea, vCImpIva3)
            dTotalImpuestos = dTotalImpuestos + CGrid.Value(iLinea, vCImpRec1) + CGrid.Value(iLinea, vCImpRec2) + CGrid.Value(iLinea, vCImpRec3)

            XMLWriter.WriteElementString("TotalTaxOutputs", Replace(Format(dTotalImpuestos, "#0.00"), ",", ".")) ' Los que se abren y cierran

            If SDbl(CGrid.Text(iLinea, vCImpReten)) = 0 Then
                XMLWriter.WriteElementString("TotalTaxesWithheld", "0.00") ' Los que se abren y cierran
            Else
                XMLWriter.WriteElementString("TotalTaxesWithheld", Replace(Format(CGrid.Value(iLinea, vCImpReten), "#0.00"), ",", ".")) ' Los que se abren y cierran
            End If

            XMLWriter.WriteElementString("InvoiceTotal", Replace(Format(CGrid.Value(iLinea, vCTotal), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteElementString("TotalOutstandingAmount", Replace(Format(CGrid.Value(iLinea, vCTotal) + CGrid.Value(iLinea, vCImpReten), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteElementString("TotalExecutableAmount", Replace(Format(CGrid.Value(iLinea, vCTotal) + CGrid.Value(iLinea, vCImpReten), "#0.00"), ",", ".")) ' Los que se abren y cierran

            XMLWriter.WriteEndElement()               ' Cierro <InvoiceTotals>

            bCabeceraGenerada = True
            XMLWriter.WriteStartElement("Items") ' Abro <Items>

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGenera_Detalle(ByVal iLinea As Integer)
        Dim dTotalLinea As Double, dImporteDto As Double, dIvaLinea As Double
        Dim dRetenLinea As double
        Try


            ' Detalle

            XMLWriter.WriteStartElement("InvoiceLine") ' Abro <InvoiceLine>


            XMLWriter.WriteStartElement("DeliveryNotesReferences") ' Abro <DeliveryNotesReferences>
            XMLWriter.WriteStartElement("DeliveryNote") ' Abro <DeliveryNote>
            XMLWriter.WriteElementString("DeliveryNoteNumber", lsTablas(Icab).Lector("SerieAlb") & "/" & lsTablas(Icab).Lector("NumeroAlb")) ' Los que se abren y cierran
            XMLWriter.WriteElementString("DeliveryNoteDate", Convert.ToDateTime(fnValidaFecha(lsTablas(Icab).Lector("FechaAlb"), SentidoFecha.F_Leer)).ToString("yyyy-MM-dd")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <DeliveryNote>
            XMLWriter.WriteEndElement()               ' Cierro <DeliveryNotesReferences>

            ' Descripción articulo

            XMLWriter.WriteElementString("ItemDescription", fnReemplazar(lsTablas(Icab).Lector("DescripcionDet"))) ' Los que se abren y cierran
            XMLWriter.WriteElementString("Quantity", Replace(Format(lsTablas(Icab).Lector("UnidadesDet"), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteElementString("UnitOfMeasure", "01") ' Los que se abren y cierran
            XMLWriter.WriteElementString("UnitPriceWithoutTax", Replace(Format(lsTablas(Icab).Lector("PrecioDet"), "#0.000000"), ",", ".")) ' Los que se abren y cierran

            dTotalLinea = lsTablas(Icab).Lector("PrecioDet") * lsTablas(Icab).Lector("UnidadesDet")
            XMLWriter.WriteElementString("TotalCost", Replace(Format(SDbl(dTotalLinea), "#0.000000"), ",", ".")) ' Los que se abren y cierran


            If lsTablas(Icab).Lector("DtoDet") <> 0 Then

                XMLWriter.WriteStartElement("DiscountsAndRebates") ' Abro <DeliveryNotesReferences>
                XMLWriter.WriteStartElement("Discount") ' Abro <DeliveryNotesReferences>
                XMLWriter.WriteElementString("DiscountReason", "%Dto") ' Los que se abren y cierran
                XMLWriter.WriteElementString("DiscountRate", Replace(Format(lsTablas(Icab).Lector("DtoDet"), "#0.0000"), ",", ".")) ' Los que se abren y cierran
                dImporteDto = dTotalLinea * lsTablas(Icab).Lector("DtoDet") / 100
                dImporteDto = fnCalculoDecimales(dImporteDto, 2)
                XMLWriter.WriteElementString("DiscountAmount", Replace(Format(SDbl(dImporteDto), "#0.000000"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteEndElement()               ' Cierro <Discount>
                XMLWriter.WriteEndElement()               ' Cierro <DiscountsAndRebates>

            End If


            XMLWriter.WriteElementString("GrossAmount", Replace(Format(lsTablas(Icab).Lector("TotalDet"), "#0.000000"), ",", ".")) ' Los que se abren y cierran

            ' Si se puso retencion se mete por linea
            If SDbl(CGrid.Text(iLinea, vCImpReten)) <> 0 Then

                XMLWriter.WriteStartElement("TaxesWithheld") ' Abro <TaxesWithheld>

                XMLWriter.WriteStartElement("Tax") ' Abro <Tax>
                XMLWriter.WriteElementString("TaxTypeCode", "05") ' Los que se abren y cierran
                XMLWriter.WriteElementString("TaxRate", Replace(Format(CGrid.Value(iLinea, vCReten), "#0.00"), ",", ".")) ' Los que se abren y cierran

                XMLWriter.WriteStartElement("TaxableBase") ' Abro <TaxableBase>
                XMLWriter.WriteElementString("TotalAmount", Replace(Format(lsTablas(Icab).Lector("TotalDet"), "#0.00"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteEndElement() ' Abro <TaxableBase>

                XMLWriter.WriteStartElement("TaxAmount") ' Abro <TaxAmount>

                ' Calculo de la Retencion
                dRetenLinea = SDbl(lsTablas(Icab).Lector("TotalDet")) * CGrid.Value(iLinea, vCReten) / 100
                dRetenLinea = fnCalculoDecimales(dRetenLinea, 2)
                XMLWriter.WriteElementString("TotalAmount", Replace(Format(dRetenLinea, "#0.00"), ",", ".")) ' Los que se abren y cierran

                XMLWriter.WriteEndElement() ' Abro <TaxAmount>
                XMLWriter.WriteEndElement() ' Abro <Tax>

                XMLWriter.WriteEndElement() ' Abro <TaxesWithheld>
            End If


            XMLWriter.WriteStartElement("TaxesOutputs") ' Abro <TaxAmount>

            XMLWriter.WriteStartElement("Tax") ' Abro <Tax>

            XMLWriter.WriteElementString("TaxTypeCode", "01") ' Los que se abren y cierran
            XMLWriter.WriteElementString("TaxRate", Replace(Format(lsTablas(Icab).Lector("IvaDet"), "#0.00"), ",", ".")) ' Los que se abren y cierran

            XMLWriter.WriteStartElement("TaxableBase") ' Abro <TaxableBase>
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(lsTablas(Icab).Lector("TotalDet"), "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement() ' Cierro <TaxableBase>

            XMLWriter.WriteStartElement("TaxAmount") ' Abro <TaxAmount>
            ' Calculo el iva
            dIvaLinea = SDbl(lsTablas(Icab).Lector("TotalDet")) * SDbl(lsTablas(Icab).Lector("IvaDet")) / 100
            dIvaLinea = fnCalculoDecimales(dIvaLinea, 2)
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(dIvaLinea, "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement() ' Cierro <TaxAmount>


            XMLWriter.WriteEndElement() ' Cierro <Tax>

            XMLWriter.WriteEndElement() ' Cierro <TaxesOutputs>

            XMLWriter.WriteElementString("ArticleCode", fnReemplazar(lsTablas(Icab).Lector("ReferenciaDet"))) ' Los que se abren y cierran

            XMLWriter.WriteEndElement()               ' Cierro <InvoiceLine>

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGenera_Factura()
        Dim vFiltroCab As String
        Dim vFiltroDet As String
        Dim vCposDet As String
        Dim vSQL As String
        Dim vFacturaComprobar As String = ""

        bCabeceraGenerada = False
        bHayXml = False

        lstErrores.Items.Clear()

        Try
            For i = 1 To Grid.Rows - 1
                If CGrid.Text(i, vCGenerada) = "1" Then

                    vFacturaComprobar = aAlf(0).Text & "-" & CGrid.Text(i, vCTipo) & CGrid.Text(i, vCSerie) & CGrid.Text(i, vCNFactu) & "." & lsTablas(iFace).Fila("Extension_Fichero")
                    ' Compruebo que si ya esta generada la Borro
                    If IO.File.Exists(vDirectorio & "\FACTURASELECTRONICAS" & vAnoCurso & "\" & vFacturaComprobar) = True Then
                        IO.File.Delete(vDirectorio & "\FACTURASELECTRONICAS" & vAnoCurso & "\" & vFacturaComprobar)
                    End If

                    vFiltroCab = "c.factura='" & CGrid.Text(i, vCTipo) & "' AND c.seriefac='" & CGrid.Text(i, vCSerie) & "'  AND c.nfactura='" & CGrid.Text(i, vCNFactu) & "'"
                    vFiltroDet = "d.TipoDoc=c.TipoDoc AND d.Serie=c.Serie AND d.Numero=c.Numero"

                    vCposDet = "d.TipoDoc as TipoAlb,d.Serie as SerieAlb, d.Numero as NumeroAlb,d.Fecha as FechaAlb,"
                    vCposDet = vCposDet & "d.Referencia as ReferenciaDet,d.Descripcion as DescripcionDet, d.Unidades as UnidadesDet,"
                    vCposDet = vCposDet & "d.Precio As PrecioDet,d.Dto as DtoDet, d.TotalLinea as TotalDet,"
                    vCposDet = vCposDet & "d.IVA as IvaDet"


                    vSQL = "SELECT " & vCposDet & " FROM " & lsTablas(Icab).Tabla_Parseada & " c, " & lsTablas(Idet).Tabla_Parseada & " d WHERE " & vFiltroCab & " AND  " & vFiltroDet & " ORDER BY c.tipodoc,c.serie,c.numero"

                    lsTablas(Icab).Lector_Cargar(vSQL)

                    bHayXml = True

                    sFormaPago = CGrid.Text(i, vCFPago)
                    sFechaFactura = CGrid.Text(i, vCFecha)
                    dImporteFacturaCalculo = CGrid.Value(i, vCTotal)

                    If Not bCabeceraGenerada Then
                        sbGenera_Cabecera(i)
                    End If

                    Do Until lsTablas(Icab).Lector.Read = False
                        sbGenera_Detalle(i)
                    Loop

                    lsTablas(Icab).Lector.Close()

                    If bHayXml Then

                        XMLWriter.WriteEndElement()               ' Cierro <Items>
                        sbGenera_Forma_Pago(i)
                        XMLWriter.WriteEndElement()               ' Cierro <Invoice>
                        XMLWriter.WriteEndElement()               ' Cierro <Invoices>
                        XMLWriter.WriteEndElement()               ' Cierro <fe:Facturae>

                        XMLWriter.Flush()
                        vFicheroXML.Close()
                    End If
                End If
            Next i



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGenera_Forma_Pago(ByVal iLinea As Integer)

        Try

            If lsTablas(IBan).GetEqual("Codigo ='" & fnLeft(aCbo(1).Text, InStr(aCbo(1).Text, "-") - 1) & "'") = False Then Exit Sub


            XMLWriter.WriteStartElement("PaymentDetails") ' Abro <PaymentDetails>

            ' Miro si tiene formas de Pago
            sbMira_Formas_Pago(CGrid.Value(iLinea, vCTotal))
            bHayVencimientos = False : sbcalculo_vencimientos



            ' Cargo las fechas
            For i = 1 To 12
                If vVencimientos.FechaVto(i) <> "" Then

                    XMLWriter.WriteStartElement("Installment") ' Abro <Installment>

                    XMLWriter.WriteElementString("InstallmentDueDate", Convert.ToDateTime(vVencimientos.FechaVto(i)).ToString("yyyy-MM-dd")) ' Los que se abren y cierran
                    XMLWriter.WriteElementString("InstallmentAmount", Replace(Format(vVencimientos.ImpoVto(i), "#0.00"), ",", ".")) ' Los que se abren y cierran

                    If sTipoPago.Trim = "" Then sbCarga_Errores("Falta Tipo Pago-Formas de Pago")
                    XMLWriter.WriteElementString("PaymentMeans", sTipoPago.Trim) ' Los que se abren y cierran

                    If bGenerarBancoEmisor = True Then
                        ' Nuestro Banco

                        XMLWriter.WriteStartElement("AccountToBeCredited") ' Abro <AccountToBeCredited>

                        If lsTablas(IBan).Fila("IBAN").ToString.Trim = "" Then sbCarga_Errores("Falta Iban en el Banco")
                        Dim sIbanBco As String
                        sIbanBco = lsTablas(IBan).Fila("IBAN").ToString.Trim
                        sIbanBco = sIbanBco & lsTablas(IBan).Fila("Entidad").ToString.Trim
                        sIbanBco = sIbanBco & lsTablas(IBan).Fila("Oficina").ToString.Trim
                        sIbanBco = sIbanBco & lsTablas(IBan).Fila("DC").ToString.Trim
                        sIbanBco = sIbanBco & lsTablas(IBan).Fila("NCuenta").ToString.Trim

                        XMLWriter.WriteElementString("IBAN", sIbanBco) ' Los que se abren y cierran

                        XMLWriter.WriteStartElement("BranchInSpainAddress") ' Abro <BranchInSpainAddress>
                        If lsTablas(IBan).Fila("Direccion").ToString.Trim = "" Then sbCarga_Errores("Falta Dirección en el Banco")
                        XMLWriter.WriteElementString("Address", lsTablas(IBan).Fila("Direccion").ToString.Trim) ' Los que se abren y cierran
                        If lsTablas(IBan).Fila("CP").ToString.Trim = "" Then sbCarga_Errores("Falta C.Postal en el Banco")
                        XMLWriter.WriteElementString("PostCode", lsTablas(IBan).Fila("CP").ToString.Trim) ' Los que se abren y cierran
                        If lsTablas(IBan).Fila("Poblacion").ToString.Trim = "" Then sbCarga_Errores("Falta Población en el Banco")
                        XMLWriter.WriteElementString("Town", lsTablas(IBan).Fila("Poblacion").ToString.Trim) ' Los que se abren y cierran
                        If lsTablas(IBan).Fila("Provincia").ToString.Trim = "" Then sbCarga_Errores("Falta Provincia en el Banco")
                        XMLWriter.WriteElementString("Province", lsTablas(IBan).Fila("Provincia").ToString.Trim) ' Los que se abren y cierran
                        XMLWriter.WriteElementString("CountryCode", "ESP") ' Los que se abren y cierran
                        XMLWriter.WriteEndElement() ' Cierro <BranchInSpainAddress>

                        If lsTablas(IBan).Fila("BIC").ToString.Trim = "" Then sbCarga_Errores("Falta BIC/SWIFT en el Banco")
                        XMLWriter.WriteElementString("BIC", lsTablas(IBan).Fila("BIC").ToString.Trim) ' Los que se abren y cierran

                        XMLWriter.WriteEndElement() ' Cierro <AccountToBeCredited>
                    End If

                    If bGenerarBancoReceptor = True Then
                        ' Banco del Cliente
                        XMLWriter.WriteStartElement("AccountToBeDebited") ' Abro <AccountToBeDebited>


                        If vCliente.Iban.Trim = "" Then sbCarga_Errores("Falta IBAN en el Cliente")
                        XMLWriter.WriteElementString("IBAN", vCliente.Iban) ' Los que se abren y cierran

                        If Trim(vCliente.DirPago) = "" Then sbCarga_Errores("Falta Dirección Pago en el Cliente")
                        If Trim(vCliente.PoblaPago) = "" Then sbCarga_Errores("Falta Población Pago en el Cliente")
                        If Trim(vCliente.CPosPago) = "" Then sbCarga_Errores("Falta C.POstal Pago en el Cliente")
                        If Trim(vCliente.ProvPago) = "" Then sbCarga_Errores("Falta Provincia Pago en el Cliente")
                        If Trim(vCliente.Swift) = "" Then sbCarga_Errores("Falta BIC/SWIFT Pago en el Cliente")


                        If vCliente.PaisCliente = "ESP" Then

                            XMLWriter.WriteStartElement("BranchInSpainAddress") ' Abro <BranchInSpainAddress>
                            XMLWriter.WriteElementString("Address", vCliente.DirPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("PostCode", vCliente.CPosPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("Town", vCliente.PoblaPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("Province", vCliente.ProvPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("CountryCode", "ESP") ' Los que se abren y cierran
                            XMLWriter.WriteEndElement() ' Cierro <BranchInSpainAddress>
                        Else

                            XMLWriter.WriteStartElement("OverseasBranchAddress") ' Abro <OverseasBranchAddress>
                            XMLWriter.WriteElementString("Address", vCliente.DirPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("PostCodeAndTow", vCliente.PoblaPago & " " & vCliente.CPosPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("Province", vCliente.ProvPago) ' Los que se abren y cierran
                            XMLWriter.WriteElementString("CountryCode", vCliente.PaisCliente) ' Los que se abren y cierran
                            XMLWriter.WriteEndElement() ' Cierro <OverseasBranchAddress>
                        End If

                        XMLWriter.WriteElementString("BIC", vCliente.Swift) ' Los que se abren y cierran

                        XMLWriter.WriteEndElement() ' Cierro <AccountToBeDebited>
                    End If

                    XMLWriter.WriteEndElement() ' Cierro <Installment>
                End If
            Next i

            XMLWriter.WriteEndElement() ' Cierro <PaymentDetails>

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub

    Private Sub sbGrabar_XML_AdministrativeCentre(ByVal iIdx As Integer)
        Try
            XMLWriter.WriteStartElement("AdministrativeCentre") ' Abro <AdministrativeCentre>

            Select Case iIdx
                Case 0 ' Unidad Tramitacion
                    If lsTablas(iFace).Fila("Unidad_Tramitacion").ToString.Trim = "" Then sbCarga_Errores(" Falta el Código de la Unidad Tramitacion")
                    XMLWriter.WriteElementString("CentreCode", lsTablas(iFace).Fila("Unidad_Tramitacion").ToString.Trim) ' Los que se abren y cierran
                    XMLWriter.WriteElementString("RoleTypeCode", "03") ' Los que se abren y cierran


                Case 1 ' Organo Gestor
                    If lsTablas(iFace).Fila("Organo_Gestor").ToString.Trim = "" Then sbCarga_Errores(" Falta el Código de la Organo Gestor")
                    XMLWriter.WriteElementString("CentreCode", lsTablas(iFace).Fila("Organo_Gestor").ToString.Trim) ' Los que se abren y cierran
                    XMLWriter.WriteElementString("RoleTypeCode", "02") ' Los que se abren y cierran

                Case 2 ' Oficina Contable
                    If lsTablas(iFace).Fila("Oficina_Contable").ToString.Trim = "" Then sbCarga_Errores(" Falta el Código de la Oficina Contable")
                    XMLWriter.WriteElementString("CentreCode", lsTablas(iFace).Fila("Oficina_Contable").ToString.Trim) ' Los que se abren y cierran
                    XMLWriter.WriteElementString("RoleTypeCode", "01") ' Los que se abren y cierran
            End Select

            ' Datos del Representante. No son Obligatorios
            If Trim(TablaDirecciones(iIdx).NomRepre) <> "" Then
                XMLWriter.WriteElementString("Name", TablaDirecciones(iIdx).NomRepre.ToString.Trim) ' Los que se abren y cierran
            End If

            If Trim(TablaDirecciones(iIdx).Ape1Repre) <> "" Then
                XMLWriter.WriteElementString("FirstSurname", TablaDirecciones(iIdx).Ape1Repre.ToString.Trim) ' Los que se abren y cierran
            End If

            If Trim(TablaDirecciones(iIdx).Ape2Repre) <> "" Then
                XMLWriter.WriteElementString("SecondSurname", TablaDirecciones(iIdx).Ape2Repre.ToString.Trim) ' Los que se abren y cierran
            End If

            XMLWriter.WriteStartElement("AddressInSpain") ' Abro <AddressInSpain>
            XMLWriter.WriteElementString("Address", TablaDirecciones(iIdx).Direccion.ToString.Trim) ' Los que se abren y cierran
            XMLWriter.WriteElementString("PostCode", TablaDirecciones(iIdx).Cpostal.ToString.Trim) ' Los que se abren y cierran
            XMLWriter.WriteElementString("Town", TablaDirecciones(iIdx).Poblacion.ToString.Trim) ' Los que se abren y cierran
            XMLWriter.WriteElementString("Province", TablaDirecciones(iIdx).Provincia.ToString.Trim) ' Los que se abren y cierran
            XMLWriter.WriteElementString("CountryCode", TablaDirecciones(iIdx).Pais.ToString.Trim) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <AddressInSpain>

            ' Datos Contacto. No son Obligatorios
            XMLWriter.WriteStartElement("ContactDetails") ' Abro <ContactDetails>
            If Trim(TablaDirecciones(2).TelfonoCon) <> "" Then XMLWriter.WriteElementString("Telephone", TablaDirecciones(iIdx).TelfonoCon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).FaxCon) <> "" Then XMLWriter.WriteElementString("TeleFax", TablaDirecciones(iIdx).FaxCon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).WebCon) <> "" Then XMLWriter.WriteElementString("WebAddress", TablaDirecciones(iIdx).WebCon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).EmailCon) <> "" Then XMLWriter.WriteElementString("ElectronicMail", TablaDirecciones(iIdx).EmailCon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).PersonaCon) <> "" Then XMLWriter.WriteElementString("ContactPersons", TablaDirecciones(iIdx).PersonaCon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).CnaeCon) <> "" Then XMLWriter.WriteElementString("CnoCnae", TablaDirecciones(iIdx).CnaeCon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).INECon) <> "" Then XMLWriter.WriteElementString("INETownCode", TablaDirecciones(iIdx).INECon.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).OtroCon) <> "" Then XMLWriter.WriteElementString("AdditionalContactDetails", TablaDirecciones(iIdx).OtroCon.ToString.Trim) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <ContactDetails>

            If Trim(TablaDirecciones(2).GLN) <> "" Then XMLWriter.WriteElementString("PhysicalGLN", TablaDirecciones(iIdx).GLN.ToString.Trim) ' Los que se abren y cierran
            If Trim(TablaDirecciones(2).PtoLog) <> "" Then XMLWriter.WriteElementString("LogicalOperationalPoint", TablaDirecciones(iIdx).PtoLog.ToString.Trim) ' Los que se abren y cierran
            ' *****

            Select Case iIdx
                Case 0 : XMLWriter.WriteElementString("CentreDescription", lsTablas(iFace).Fila("Descripcion_Unidad").ToString.Trim) ' Los que se abren y cierran
                Case 1 : XMLWriter.WriteElementString("CentreDescription", lsTablas(iFace).Fila("Descripcion_Organo").ToString.Trim) ' Los que se abren y cierran
                Case 2 : XMLWriter.WriteElementString("CentreDescription", lsTablas(iFace).Fila("Descripcion_Oficina").ToString.Trim) ' Los que se abren y cierran
            End Select

            XMLWriter.WriteEndElement()               ' Cierro <AdministrativeCentre>

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbGrabar_XML_Tax(ByVal iLinea As Integer, ByVal iIdx As Integer)
        Dim dBase As Double, dPorcen As Double, dImporteTax As Double
        Dim dPorcenRec As Double, dImporteRec As Double
        Dim sTaxTypeCode As String
        Try
            XMLWriter.WriteStartElement("Tax") ' Abro <Tax>

            sTaxTypeCode = "01"

            Select Case iIdx
                Case 1 ' Base1
                    dBase = SDbl(CGrid.Text(iLinea, vCBase1))
                    dPorcen = SDbl(CGrid.Text(iLinea, vCIva1))
                    dImporteTax = SDbl(CGrid.Text(iLinea, vCImpIva1))
                    dPorcenRec = SDbl(CGrid.Text(iLinea, vCRec1))
                    dImporteRec = SDbl(CGrid.Text(iLinea, vCImpRec1))

                Case 2 ' Base 2
                    dBase = SDbl(CGrid.Text(iLinea, vCBase2))
                    dPorcen = SDbl(CGrid.Text(iLinea, vCIva2))
                    dImporteTax = SDbl(CGrid.Text(iLinea, vCImpIva2))
                    dPorcenRec = SDbl(CGrid.Text(iLinea, vCRec2))
                    dImporteRec = SDbl(CGrid.Text(iLinea, vCImpRec2))

                Case 3 'Base 3
                    dBase = SDbl(CGrid.Text(iLinea, vCBase3))
                    dPorcen = SDbl(CGrid.Text(iLinea, vCIva3))
                    dImporteTax = SDbl(CGrid.Text(iLinea, vCImpIva3))
                    dPorcenRec = SDbl(CGrid.Text(iLinea, vCRec2))
                    dImporteRec = SDbl(CGrid.Text(iLinea, vCImpRec2))

                Case 4 ' Retencion 
                    dBase = ((SDbl(CGrid.Text(iLinea, vCBase1)) + SDbl(CGrid.Text(iLinea, vCBase2)) + SDbl(CGrid.Text(iLinea, vCBase3))) / SDbl(CGrid.Text(iLinea, vCImpReten))) * 100
                    dPorcen = SDbl(CGrid.Text(iLinea, vCBase1)) + SDbl(CGrid.Text(iLinea, vCBase2)) + SDbl(CGrid.Text(iLinea, vCBase3))
                    dImporteTax = SDbl(CGrid.Text(iLinea, vCImpReten))
                    sTaxTypeCode = "05"
            End Select

            XMLWriter.WriteElementString("TaxTypeCode", sTaxTypeCode) ' Los que se abren y cierran
            XMLWriter.WriteElementString("TaxRate", Replace(Format(dPorcen, "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteStartElement("TaxableBase") ' Abro <TaxableBase>
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(dBase, "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TaxableBase>

            XMLWriter.WriteStartElement("TaxAmount") ' Abro <TaxAmount>
            XMLWriter.WriteElementString("TotalAmount", Replace(Format(dImporteTax, "#0.00"), ",", ".")) ' Los que se abren y cierran
            XMLWriter.WriteEndElement()               ' Cierro <TaxAmount>

            ' Recargo de Equivalencia
            If dImporteRec <> 0 Then
                XMLWriter.WriteElementString("EquivalenceSurcharge", Replace(Format(dPorcenRec, "#0.00"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteStartElement("EquivalenceSurchargeAmount") ' Abro <EquivalenceSurchargeAmount>
                XMLWriter.WriteElementString("TotalAmount", Replace(Format(dImporteRec, "#0.00"), ",", ".")) ' Los que se abren y cierran
                XMLWriter.WriteEndElement()               ' Cierro <EquivalenceSurchargeAmount>
            End If

            XMLWriter.WriteEndElement()               ' Cierro <Tax>

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbLeer_Datos_Cliente()
        Try
            With vCliente
                .NombreComercial = lsTablas(iCli).Lector("NombreComercial").ToString.Trim
                .RazonSocial = lsTablas(iCli).Lector("RazonSocial").ToString.Trim
                .Direccion = lsTablas(iCli).Lector("Direccion").ToString.Trim
                .Poblacion = lsTablas(iCli).Lector("Poblacion").ToString.Trim
                .CodPostal = lsTablas(iCli).Lector("CP").ToString.Trim
                .Provincia = lsTablas(iCli).Lector("Provincia").ToString.Trim
                .Dni = lsTablas(iCli).Lector("NIF").ToString.Trim
                .Banco = lsTablas(iCli).Lector("Banco").ToString.Trim
                .Agencia = lsTablas(iCli).Lector("Agencia").ToString.Trim
                .Ccc1 = lsTablas(iCli).Lector("Entidad").ToString.Trim
                .Ccc2 = lsTablas(iCli).Lector("Oficina").ToString.Trim
                .Dc = lsTablas(iCli).Lector("DC").ToString.Trim
                .NCta = lsTablas(iCli).Lector("NCuenta").ToString.Trim
                .Dia1 = SDbl(lsTablas(iCli).Lector("Dia1Pago"))
                .Dia2 = SDbl(lsTablas(iCli).Lector("Dia2Pago"))
                .Dia3 = SDbl(lsTablas(iCli).Lector("Dia3Pago"))

                If lsTablas(iCli).Lector("Pais").ToString.Trim <> "" Then
                    .PaisCliente = lsTablas(iCli).Lector("CodPais").ToString.Trim
                Else
                    .PaisCliente = ""
                End If
                .Persona = lsTablas(iCli).Lector("Persona").ToString.Trim
                .Residencia = lsTablas(iCli).Lector("TipoResidencia").ToString.Trim
                .Iban = lsTablas(iCli).Lector("IBAN").ToString.Trim & Trim(.Ccc1) & Trim(.Ccc2) & Trim(.Dc) & Trim(.NCta)
                .Swift = lsTablas(iCli).Lector("BIC").ToString.Trim

                .DirPago = lsTablas(iCli).Lector("Direccion").ToString.Trim
                .CPosPago = lsTablas(iCli).Lector("CP").ToString.Trim
                .PoblaPago = lsTablas(iCli).Lector("Poblacion").ToString.Trim
                .ProvPago = lsTablas(iCli).Lector("Provincia").ToString.Trim


                'Dim vSQL As String
                'vSQL = "SELECT * FORM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & lsTablas(iCli).Lector("Codigo") & "' AND Tipo='F'"

                'If lsTablas(iDir).GetEqual(vSQL) = True Then
                If lsTablas(iDir).GetEqual("Codigo='" & lsTablas(iCli).Lector("Codigo") & "' AND Tipo='F'") = True Then
                    .DirPago = lsTablas(iDir).Fila("Direccion").ToString.Trim
                    .CPosPago = lsTablas(iDir).Fila("CP").ToString.Trim
                    .PoblaPago = lsTablas(iDir).Fila("Poblacion").ToString.Trim
                    .ProvPago = lsTablas(iDir).Fila("Provincia").ToString.Trim
                End If

            End With

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbLeer_DireccionesFace()
        Erase TablaDirecciones
        ReDim TablaDirecciones(0 To 3)

        Dim vSQL As String
        Dim vCposPais As String

        vCposPais = "(Select IsoAlfa FROM " & lsTablas(iPais).Tabla_Parseada & " Where Codigo=f.Pais) as CodPais"
        vSQL = "SELECT *," & vCposPais & " FROM " & lsTablas(iAux1).Tabla_Parseada & "f WHERE Codigo='" & aAlf(1).Text.Trim & "' ORDER BY Tipo"

        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try

            Do Until lsTablas(iAux1).Lector.Read = False
                ' En tabla direcciones meto las direcciones de los organismos.
                ' Por defecto la unica direccion es la de unidad de tramitacion, así que cargo las 3 tablas con
                ' esta direccion

                ' Tabladirecciones(0) es Unidades Tramitacion
                If lsTablas(iAux1).Lector("Tipo") = "A" Then

                    For Idx = 0 To 2
                        TablaDirecciones(Idx).Direccion = lsTablas(iAux1).Lector("Direccion")
                        TablaDirecciones(Idx).Cpostal = lsTablas(iAux1).Lector("C_Postal")
                        TablaDirecciones(Idx).Poblacion = lsTablas(iAux1).Lector("Poblacion")
                        TablaDirecciones(Idx).Provincia = lsTablas(iAux1).Lector("Provincia")
                        TablaDirecciones(Idx).Pais = lsTablas(iAux1).Lector("CodPais")
                    Next Idx
                Else
                    If lsTablas(iAux1).Lector("Tipo") = "B" Then Idx = 1 Else Idx = 2
                    TablaDirecciones(Idx).Direccion = lsTablas(iAux1).Lector("Direccion")
                    TablaDirecciones(Idx).Cpostal = lsTablas(iAux1).Lector("C_Postal")
                    TablaDirecciones(Idx).Poblacion = lsTablas(iAux1).Lector("Poblacion")
                    TablaDirecciones(Idx).Provincia = lsTablas(iAux1).Lector("Provincia")
                    TablaDirecciones(Idx).Pais = lsTablas(iAux1).Lector("CodPais")
                End If

                ' Depende el tipo es un indice de la tabla de TablaDirecciones
                Select Case lsTablas(iAux1).Lector("Tipo")
                    Case "A" : Idx = 0
                    Case "B" : Idx = 1
                    Case "C" : Idx = 2
                End Select


                ' Aquí cargo los datos adicionales de representante y contacto.
                TablaDirecciones(Idx).NomRepre = lsTablas(iAux1).Lector("Nombre_Responsable")
                TablaDirecciones(Idx).Ape1Repre = lsTablas(iAux1).Lector("Apellido1_Responsable")
                TablaDirecciones(Idx).Ape2Repre = lsTablas(iAux1).Lector("Apellido2_Responsable")
                TablaDirecciones(Idx).TelfonoCon = lsTablas(iAux1).Lector("Telefono_Contacto")
                TablaDirecciones(Idx).FaxCon = lsTablas(iAux1).Lector("Fax_Contacto")
                TablaDirecciones(Idx).WebCon = lsTablas(iAux1).Lector("Web_Contacto")
                TablaDirecciones(Idx).EmailCon = lsTablas(iAux1).Lector("Email_Contacto")
                TablaDirecciones(Idx).PersonaCon = lsTablas(iAux1).Lector("Persona_Contacto")
                TablaDirecciones(Idx).CnaeCon = lsTablas(iAux1).Lector("Cno_Cne_Contacto")
                TablaDirecciones(Idx).INECon = lsTablas(iAux1).Lector("Poblacion_Ine")
                TablaDirecciones(Idx).OtroCon = lsTablas(iAux1).Lector("Otros_Datos")
                TablaDirecciones(Idx).GLN = lsTablas(iAux1).Lector("Gnl_Fisico")
                TablaDirecciones(Idx).PtoLog = lsTablas(iAux1).Lector("Punto_Log_Oper")
            Loop

            lsTablas(iAux1).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbLeer_DireccionesInternet()
        Try
            sDirecionInternet = "" : sDirecionVerInternet = ""

            lsTablas(iCert).MoveFrist()
            If lsTablas(iCert).Status = 0 Then
                sDirecionInternet = lsTablas(iCert).Fila("Validacion")
                sDirecionVerInternet = lsTablas(iCert).Fila("Visualizacion")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbLeer_Facturas()

        Dim vLineaGrid As Integer = 0
        Dim vFraAnterior As String = ""
        Dim dTotalFra As Double
        Dim vFiltroFecha As String = "f.fecha>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and f.fecha<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"
        Dim vFiltroCab As String = "f.tipodoc=a.factura and f.serie=a.seriefac and f.numero=a.nfactura and a.tipodoc<>'T' and a.tipodoc<>'R'"
        Dim vCposCab As String
        Dim vSQL As String

        vCposCab = "a.TipoDoc as TipoCab,a.Serie as SerieCab, a.Numero as NumeroCab, a.Fecha as FechaCab,"
        vCposCab = vCposCab & "a.TotalNeto As NetoCab,a.ImporteDto As DtoCab,a.Portes As PorteCab,a.Impo_Reclica as ReciclaCab,"
        vCposCab = vCposCab & "a.Base1 As Base1Cab,a.Base2 As Base2Cab, a.Base3 As Base3Cab,"
        vCposCab = vCposCab & "a.Base1 As Base1Cab,a.Base2 As Base2Cab, a.Base3 As Base3Cab,"
        vCposCab = vCposCab & "a.Liquido As TotalCab"

        vSQL = "SELECT *," & vCposCab & " FROM " & lsTablas(IResu).Tabla_Parseada & " f, " & lsTablas(Icab).Tabla_Parseada & " a WHERE " & vFiltroCab & " AND f.cliente='" & aAlf(0).Text & "' AND " & vFiltroFecha & " ORDER BY f.fecha,f.tipodoc,f.serie,f.numero"

        lsTablas(IResu).Lector_Cargar(vSQL)

        CGrid.Borra_Grid()

        For I As Integer = 1 To Grid.Rows - 1
            Grid.set_IsSubtotal(I, False)
        Next

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try

            Do Until lsTablas(IResu).Lector.Read = False

                If vFraAnterior <> lsTablas(IResu).Lector("TipoDoc") & lsTablas(IResu).Lector("Serie") & lsTablas(IResu).Lector("Numero") Then
                    vLineaGrid = vLineaGrid + 1

                    Grid(vLineaGrid, vCNFactura) = lsTablas(IResu).Lector("TipoDoc") & "-" & lsTablas(IResu).Lector("Serie") & "/" & lsTablas(IResu).Lector("Numero")
                    Grid(vLineaGrid, vCFecha) = fnValidaFecha(lsTablas(IResu).Lector("Fecha").ToString, SentidoFecha.F_Leer)
                    Grid(vLineaGrid, vCAlbaran) = ""
                    Grid(vLineaGrid, vCNeto) = lsTablas(IResu).Lector("ImporteNeto")
                    Grid(vLineaGrid, vCDto) = lsTablas(IResu).Lector("ImporteDto")
                    Grid(vLineaGrid, vCPorte) = lsTablas(IResu).Lector("ImportePortes")
                    Grid(vLineaGrid, vcRaee) = lsTablas(IResu).Lector("Impo_Recicla")
                    Grid(vLineaGrid, vCBase1) = lsTablas(IResu).Lector("Base1")
                    Grid(vLineaGrid, vCBase2) = lsTablas(IResu).Lector("Base2")
                    Grid(vLineaGrid, vCBase3) = lsTablas(IResu).Lector("Base3")

                    dTotalFra = lsTablas(IResu).Lector("Base1") + lsTablas(IResu).Lector("Base2") + lsTablas(IResu).Lector("Base3")
                    dTotalFra = dTotalFra + lsTablas(IResu).Lector("ImporteIVA1") + lsTablas(IResu).Lector("ImporteIVA2") + lsTablas(IResu).Lector("ImporteIVA3")
                    dTotalFra = dTotalFra + lsTablas(IResu).Lector("ImporteRec1") + lsTablas(IResu).Lector("ImporteRec2") + lsTablas(IResu).Lector("ImporteRec3")
                    dTotalFra = dTotalFra - lsTablas(IResu).Lector("ImporteRet")
                    Grid(vLineaGrid, vCTotal) = dTotalFra.ToString

                    CGrid.Text(vLineaGrid, vCXML) = "0"
                    CGrid.Text(vLineaGrid, vCFirmada) = "0"
                    CGrid.Text(vLineaGrid, vCGenerada) = "0"

                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCXML) = ImageList1.Images(0)
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCFirmada) = ImageList1.Images(0)
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCFirmada) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCGenerada) = ImageList1.Images(0)
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCGenerada) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

                    Grid(vLineaGrid, vCTipo) = lsTablas(IResu).Lector("TipoDoc")
                    Grid(vLineaGrid, vCNFactu) = lsTablas(IResu).Lector("Numero")
                    Grid(vLineaGrid, vCLetraSerie) = lsTablas(IResu).Lector("LetraSerie")
                    Grid(vLineaGrid, vCSerie) = lsTablas(IResu).Lector("Serie")
                    Grid(vLineaGrid, vCImpIva1) = lsTablas(IResu).Lector("ImporteIVA1")
                    Grid(vLineaGrid, vCImpIva2) = lsTablas(IResu).Lector("ImporteIVA2")
                    Grid(vLineaGrid, vCImpIva3) = lsTablas(IResu).Lector("ImporteIVA3")
                    Grid(vLineaGrid, vCImpRec1) = lsTablas(IResu).Lector("ImporteRec1")
                    Grid(vLineaGrid, vCImpRec2) = lsTablas(IResu).Lector("ImporteRec2")
                    Grid(vLineaGrid, vCImpRec3) = lsTablas(IResu).Lector("ImporteRec3")
                    Grid(vLineaGrid, vCImpReten) = lsTablas(IResu).Lector("ImporteRet")
                    Grid(vLineaGrid, vCIva1) = lsTablas(IResu).Lector("IVA1")
                    Grid(vLineaGrid, vCIva2) = lsTablas(IResu).Lector("IVA2")
                    Grid(vLineaGrid, vCIva3) = lsTablas(IResu).Lector("IVA3")
                    Grid(vLineaGrid, vCRec1) = lsTablas(IResu).Lector("Rec1")
                    Grid(vLineaGrid, vCRec2) = lsTablas(IResu).Lector("Rec2")
                    Grid(vLineaGrid, vCRec3) = lsTablas(IResu).Lector("Rec3")
                    Grid(vLineaGrid, vCReten) = lsTablas(IResu).Lector("Rec3")
                    Grid(vLineaGrid, vCFPago) = lsTablas(IResu).Lector("FPago")

                    Grid.set_IsSubtotal(vLineaGrid, True)
                    Grid.set_RowOutlineLevel(vLineaGrid, 0)
                    Grid.set_IsCollapsed(vLineaGrid, False)

                    Rango = Grid.GetCellRange(vLineaGrid, 0, vLineaGrid, Grid.Cols - 1)
                    Rango.Style = StyloLineaVerde_
                    Grid.GetCellRange(vLineaGrid, vCXML, vLineaGrid, vCGenerada).StyleNew.ImageAlign = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter




                    vFraAnterior = lsTablas(IResu).Lector("TipoDoc") & lsTablas(IResu).Lector("Serie") & lsTablas(IResu).Lector("Numero")
                End If

                ' -----------------------------------------------
                ' Cargo los Albaranes
                ' -----------------------------------------------
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vCNFactura) = ""
                Grid(vLineaGrid, vCFecha) = lsTablas(IResu).Lector("FechaCab")
                Grid(vLineaGrid, vCAlbaran) = lsTablas(IResu).Lector("TipoCab") & "-" & lsTablas(IResu).Lector("SerieCab") & "/" & lsTablas(IResu).Lector("NumeroCab")
                Grid(vLineaGrid, vCNeto) = lsTablas(IResu).Lector("NetoCab")
                Grid(vLineaGrid, vCDto) = lsTablas(IResu).Lector("DtoCab")
                Grid(vLineaGrid, vCPorte) = lsTablas(IResu).Lector("PorteCab")
                Grid(vLineaGrid, vcRaee) = lsTablas(IResu).Lector("reciclaCab")
                Grid(vLineaGrid, vCBase1) = lsTablas(IResu).Lector("Base1Cab")
                Grid(vLineaGrid, vCBase2) = lsTablas(IResu).Lector("Base2Cab")
                Grid(vLineaGrid, vCBase3) = lsTablas(IResu).Lector("Base3Cab")
                Grid(vLineaGrid, vCTotal) = lsTablas(IResu).Lector("TotalCab")

                Grid(vLineaGrid, vCXML) = ""
                Grid(vLineaGrid, vCFirmada) = ""
                Grid(vLineaGrid, vCGenerada) = ""
                Grid(vLineaGrid, vCTipo) = ""
                Grid(vLineaGrid, vCNFactu) = ""
                Grid(vLineaGrid, vCLetraSerie) = ""
                Grid(vLineaGrid, vCSerie) = ""
                Grid(vLineaGrid, vCImpIva1) = ""
                Grid(vLineaGrid, vCImpIva2) = ""
                Grid(vLineaGrid, vCImpIva3) = ""
                Grid(vLineaGrid, vCImpRec1) = ""
                Grid(vLineaGrid, vCImpRec2) = ""
                Grid(vLineaGrid, vCImpRec3) = ""
                Grid(vLineaGrid, vCImpReten) = ""
                Grid(vLineaGrid, vCFPago) = ""

                Rango = Grid.GetCellRange(vLineaGrid, 0, vLineaGrid, Grid.Cols - 1)
                Rango.Style = StyloLineaBlanca_
            Loop

            lsTablas(IResu).Lector.Close()
            Grid.EndUpdate()

            Grid.Tree.Column = 0

            Grid.Rows = vLineaGrid + 1

            '---- scroll -------------------------
            If Grid.Rows > CGrid.NumLineas Then
                Grid.ScrollBars = ScrollBars.Vertical
            End If
            '------------------------------------

            Application.DoEvents()

            If vLineaGrid > 1 Then
                For i = 1 To vLineaGrid
                    If Grid.get_IsSubtotal(i) = False Then
                        Grid.set_IsCollapsed(i, True) ' = flexOutlineCollapsed
                    End If
                Next i
            End If

            ' Recoro la grid para marcar los que ya se ha generado la factura electronica
            sbMira_Xml_Generados()
            sbMira_Esta_Firmada()

            Grid.Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbMira_Formas_Pago(ByVal dLiquido As Double)
        Dim vSql As String

        vSql = "SELECT * FROM " & lsTablas(iAux2).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "'"



        lsTablas(iAux2).Lector_Cargar(vSql)

        Try

            Do Until lsTablas(iAux2).Lector.Read = False
                If dLiquido <= lsTablas(iAux2).Lector("HastaImporte") Then
                    sFormaPago = lsTablas(iAux2).Lector("FormaPago")
                    Exit Do
                End If
            Loop

            lsTablas(iAux2).Lector.Close()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbMira_Esta_Firmada()

        For i = 1 To Grid.Rows - 1
            If lsTablas(IResu).GetEqual("TipoDoc='" & CGrid.Text(i, vCTipo) & "' And Serie='" & CGrid.Text(i, vCSerie) & "' And Numero='" & CGrid.Text(i, vCNFactu) & "'") = True Then

                If lsTablas(IResu).Fila("Firmada") = True Then
                    CGrid.Text(i, vCFirmada) = "1"
                End If
            End If
        Next i

    End Sub

    Private Sub sbMira_Xml_Generados()
        Dim sFacturaComparar As String
        For i = 1 To Grid.Rows - 1
            sFacturaComparar = "|" & CGrid.Text(i, vCTipo) & CGrid.Text(i, vCSerie) & CGrid.Text(i, vCNFactu) & "|"
            If InStr(sCadenaFacturas, sFacturaComparar) > 0 Then
                CGrid.Text(i, vCXML) = "1"
            End If
        Next i
    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            sbConfiguraTitulosGrid()
            CGrid.Borra_Grid()

            pnDesCliente.Text = ""
            pnDesOrganos.Text = ""

            If aCbo(0).Items.Count > 0 Then aCbo(0).SelectedIndex = 0
            If aCbo(1).Items.Count > 0 Then aCbo(1).SelectedIndex = 0
            cboFac.Items.Clear()
            lstErrores.Items.Clear()

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub


    Private Sub document_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles docToPrint.PrintPage
        Dim printFont As New Font("Arial", 10, System.Drawing.FontStyle.Regular)
        Dim YPosition As Integer = 20

        For Each Linea As String In lstErrores.Items
            e.Graphics.DrawString(Linea, printFont, System.Drawing.Brushes.Black, 25, YPosition)
            YPosition += 20
        Next
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 5, 11)

    End Sub

#End Region

End Class