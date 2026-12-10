Public Class frmFrasPdteCobro

#Region "Declaraciones"
    Dim peF2Cli As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim vCancela_Impresion As Boolean

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNum As Integer = 0 'Col. Numero Factura
    Dim vCFecha As Integer = 1 'Col. Fecha Fra
    Dim vCCli As Integer = 2 'Col. Cliente
    Dim vCImp As Integer = 3 'Col. Importe
    Dim vCPdte As Integer = 4 'Col. Pendiente
    Dim vCCob As Integer = 5 'Col. Cobrado
    Dim vCC As Integer = 6 'Col. C
    Dim vCP As Integer = 7 'Col. Pago
    Dim vCId As Integer = 8 'Col Id
    Dim vCCobAnt As Integer = 9 'Col Cobro Anterior
    Dim vCAnioFra As Integer = 10 'Col Año Fra
    Dim vCLetraSerie As Integer = 11 'Col Letra Serie
    '================================================

    Dim iLineaGrid As Integer
    Dim dTotal As Double


#End Region

#Region "Alf"

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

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
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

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

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Banco
                If aAlf(vIndice).FocoSiguiente <> aAlf(1).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text = "*****" Then
                    pnDesCliente.Text = "( ***** = Todos los Clientes )"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    aAlf(vIndice).Text = "*****"
                    pnDesCliente.Text = "( ***** = Todos los Clientes )"
                    aAlf(vIndice).Focus() : Exit Sub
                End If

            Case 1 'Serie
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "***"
                If aAlf(vIndice).Text = "***" Then
                    pnDesSerie.Text = "( *** = Todas las Serires )"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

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

                Case 1 ' Consulta Nueva
                    aAlf(0).Focus()

                Case 2 ' Imprimir
                    If aAlf(0).Text.Trim = "" Then Application.DoEvents() : aAlf(0).Focus() : Exit Sub
                    sbImprimir()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub
#End Region

#Region "Botones Btn"
    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Select Case vIndice

            Case 0 'Seleccionar
                sbLeer_Debitos
                sbCalculaTotales
        End Select
    End Sub

#End Region

#Region "FocoG"
    Private Sub FocoG_GotFocus(sender As Object, e As EventArgs) Handles FocoG.GotFocus
        sbLeer_Debitos()
        sbCalculaTotales()
    End Sub
#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = Lp.EstadoCancelarListado
            sbCerrarTablas(Me)
            CGrid = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            '-----------------------------------------------------------            

            sbMirarPermisosEspeciales() 'lopd

            sbInicializacionListado(Lp)

            If fnAbrirTablas() = False Then vSalir = True

            FocoG.Left = FocoG.Width * -1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        'sbConfiguraTitulosGrid()

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Dim dImpFra As Double = 0
        Dim dImpCobrado As Double = 0
        Dim dPendiente As Double = 0

        If CGrid.Text(Grid.Row, vCNum).trim = "" Then Exit Sub

        Try
            Select Case Grid.Col
                Case vCP ' Cobro Parcial
                    'If CGrid.Text(Grid.Row, vCC) = "1" Then Exit Sub 'liquidada

                    Application.DoEvents()

                    With vDtosDebito
                        .Factura = CGrid.Text(Grid.Row, vCNum)
                        .Fecha = CGrid.Text(Grid.Row, vCFecha)
                        .Cliente = CGrid.Text(Grid.Row, vCCli)
                        .Importe = CGrid.Value(Grid.Row, vCImp)
                        .IdDebito = CGrid.Text(Grid.Row, vCId)
                        .Anio = CGrid.Text(Grid.Row, vCAnioFra)
                        .LetraSerie = CGrid.Text(Grid.Row, vCLetraSerie)
                    End With

                    If fnPermitirCobrosManualmente() = False Then Exit Sub

                    AbreForm(frmCobrosAPlazos, True)
                    frmCobrosAPlazos = Nothing

                    If lsTablas(Idebitos).GetEqual("Id='" & CGrid.Text(Grid.Row, vCId) & "'") = True Then
                        If lsTablas(Idebitos).Fila("Cobrado") = "1" Then CGrid.Text(Grid.Row, vCC) = "1" Else CGrid.Text(Grid.Row, vCC) = "0"

                        ' Se calcula lo pendiente.
                        dImpFra = lsTablas(Idebitos).Fila("Importe_Ftra")
                        dImpCobrado = lsTablas(Idebitos).Fila("Importe_Cobrado")
                        dPendiente = dImpFra - dImpCobrado

                        CGrid.Text(Grid.Row, vCCob) = dImpCobrado.ToString '   Cobrado
                        CGrid.Text(Grid.Row, vCPdte) = dPendiente.ToString '   Pendiente
                        If CGrid.Value(Grid.Row, vCPdte) < 0 Then CGrid.Text(Grid.Row, vCPdte) = "0,00"
                    End If

                    sbCalculaTotales()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick

        If CGrid.Text(Grid.Row, vCNum).trim = "" Or CGrid.Text(Grid.Row, vCNum).ToString.Length < 12 Then Exit Sub

        Try

            Select Case Grid.Col
                Case vCC ' Liquidar
                    If CGrid.Text(Grid.Row, vCC) = "1" Then Exit Sub 'liquidada

                    If CGrid.Text(Grid.Row, vCC) = "0" Then
                        With vDtosDebito
                            .Factura = CGrid.Text(Grid.Row, vCNum)
                            .Fecha = CGrid.Text(Grid.Row, vCFecha)
                            .Cliente = CGrid.Text(Grid.Row, vCCli)
                            .Importe = CGrid.Value(Grid.Row, vCImp)
                            .IdDebito = CGrid.Text(Grid.Row, vCId)
                            .Anio = CGrid.Text(Grid.Row, vCAnioFra)
                            .LetraSerie = CGrid.Text(Grid.Row, vCLetraSerie)
                        End With

                        If fnPermitirCobrosManualmente() = False Then Exit Sub

                        If Not aFec(2).EsValido And Not aFec(2).EsVacio Then
                            MsgBox("La Fecha de Cobro no es Correcta", MsgBoxStyle.Information, "Control de Cobros")
                            Exit Sub
                        End If

                        CGrid.Text(Grid.Row, vCC) = "1"
                        sbGrabarRegistroCobro(Grid.Row)
                    End If

                    sbCalculaTotales()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

#Region "LP"

    Private Sub LP_FinalListado() Handles Lp.FinalListado

        Grid.Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles Lp.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles Lp.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 13) = True Then
                    Lp.Impresora = vIMPRESORA_Seleccionada
                Else
                    Lp.CancelaListado = True
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnPermitirCobrosManualmente() As Boolean

        fnPermitirCobrosManualmente = False

        Try

            '=====================================================================================================================================
            'COMPROBAR SI LA FORMA DE PAGO ES REMESABLE PARA CONTROLAR SI SE PUEDE GRABAR COBRO
            '(si esta configurado 'Grabar cobros al remesar' no se permite grabar cobros manualmente de documentos con Formas de Pago remesables)
            '=====================================================================================================================================
            Dim vSQLFPago As String = "isnull((select fpago from [" & vCodEmpre & vDtosDebito.Anio & "Resumen_facturacion] where tipodoc='" & vDtosDebito.Factura.Substring(0, 1) & "' and serie='" & vDtosDebito.Factura.Substring(2, 3) & "' And numero='" & vDtosDebito.Factura.Substring(6, 6) & "'),'')"
            If lsTablas(iFPa).GetEqual("codigo=" & vSQLFPago) = True Then
                If vConfig.GrabarCobros_Remesas = True Then
                    MsgBox("El documento seleccionado tiene Forma de Pago remesable '" & lsTablas(iFPa).Fila("nombre") & "' y no se permite registrar pagos manualmente porque tiene configurada la opción 'Grabar cobros al remesar'.", MsgBoxStyle.Information)
                    Exit Function
                End If
            End If
            '=====================================================================================================================================

            fnPermitirCobrosManualmente = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCabecera()
        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    Lp.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    Lp.BmpMembrete = Nothing
                End If
            End If

            Lp.MargenIzdo = vMargenIzquierdo
            Lp.NumeroCabeceras = 1

            Lp.MaximoNumeroColumnas = 4
            Lp.Columnas(0) = 4


            Lp.Col(0, 0).Cabecera = "Documento"
            Lp.Col(1, 0).Cabecera = "Fecha"
            Lp.Col(2, 0).Cabecera = "Cliente"
            Lp.Col(3, 0).Cabecera = "Pendiente Cobro"
            '--------------------------------------------------

            '---- cargo los datos a imprimir -------------------
            Lp.Col(0, 0).Caracteres = 12
            Lp.Col(1, 0).Caracteres = 8 : Lp.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            Lp.Col(2, 0).Caracteres = 40
            Lp.Col(3, 0).Caracteres = 8 : Lp.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : Lp.Col(3, 0).Decimales = vDecimales.Venta
            '--------------------------------------------------


            '---- Establecer tipo de letra a cada columna de Detalle ----
            Dim vEstilo As New FontStyle

            For c As Integer = 0 To Lp.Columnas(0) - 1
                Lp.Col(c, 0).FuenteCabecera = New Font(Lp.FuentePantalla.Name, Lp.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita

                vEstilo = FontStyle.Regular

                If Lp.FuentePantalla.Bold Then vEstilo = vEstilo + FontStyle.Bold
                If Lp.FuentePantalla.Italic Then vEstilo = vEstilo + FontStyle.Italic

                Lp.Col(c, 0).Fuente = New Font(Lp.FuentePantalla.Name, Lp.FuentePantalla.Size, vEstilo)
            Next c
            '------------------------------------------------------------

            Lp.Titulo = "INFORME FACTURAS PENDIENTES DE COBRO"

            Lp.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbCalculaTotales()
        Dim dImpTotal As Double = 0
        Dim dImpPdte As Double = 0
        Dim dImpCob As Double = 0

        Try

            For I = 1 To Grid.Rows - 1
                If CGrid.Text(I, vCNum).ToString.Trim = "" Then Exit For

                If fnLeft(CGrid.Text(I, vCNum), 1) = "D" Or fnLeft(CGrid.Text(I, vCNum), 1) = "A" Then 'D1-9.34
                    dImpTotal = dImpTotal - CGrid.Value(I, vCImp) '   Total Facturado
                    dImpPdte = dImpPdte - CGrid.Value(I, vCPdte) '   Total Pendiente
                    dImpCob = dImpCob - CGrid.Value(I, vCCob)   '   Total Cobrado
                Else
                    dImpTotal = dImpTotal + CGrid.Value(I, vCImp) '   Total Facturado
                    dImpPdte = dImpPdte + CGrid.Value(I, vCPdte) '   Total Pendiente
                    dImpCob = dImpCob + CGrid.Value(I, vCCob)   '   Total Cobrado
                End If
            Next I

            pnTotImporte.Text = Format(dImpTotal, "#,##0.00")
            pnTotCobrado.Text = Format(dImpCob, "#,##0.00")
            pnTotPendiente.Text = Format(dImpPdte, "#,##0.00")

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

            sbInicializacionGrid(CGrid)

            Grid.Top = 0

            'Dim vNLineas As Integer = Int(pnGrid.Height / Grid.get_RowHeight(0)) - 2 '1
            Dim vEspacioGrid As Double = Me.Height - (oBar.Height + pnSuperior.Height + pnInferior.Height + Me.BorderFormSize.Height)
            Dim vNLineas As Integer = Int(vEspacioGrid / 19) - 1
            CGrid.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                  0       1      2        3       4       5      6    7    8       9           10       11
            CGrid.Titulos = "Factura|Fecha|Cliente|Importe|Pendiente|Cobrado| C | P " '|Id|Cobro Anterior|Año Fra|Letra Serie"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5
            CGrid.NumCar = "014010056012012012001001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "0000000202020000"


            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGrid.Alinear = "22011122"
            CGrid.AlinearCab = "22222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGrid.TipoCampo = "AFANNNAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 12
            CGrid.ColInvisible = 4

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCC, ImageList1)
            CGrid.ListaDeImagenes(vCP, ImageList1)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCC, Grid.Rows - 1, vCC) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCP, Grid.Rows - 1, vCP) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

            ' COnfiguro la posicion de los totales
            pnTotales.Left = Grid.Left
            pnTotales.Width = Grid.Width

            pnTotImporte.Width = Grid.get_ColWidth(vCImp)
            pnTotPendiente.Width = Grid.get_ColWidth(vCPdte)
            pnTotCobrado.Width = Grid.get_ColWidth(vCCob)

            pnTotImporte.Left = Grid.get_ColPos(vCImp)
            pnTotPendiente.Left = Grid.get_ColPos(vCPdte)
            pnTotCobrado.Left = Grid.get_ColPos(vCCob)

            lblTotales_00.Left = pnTotImporte.Left - lblTotales_00.Width - 3

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(iLinea As Integer)

        Application.DoEvents()

        Try
            If Lp.HojasTotales = 0 Then sbCabecera()


            Lp.Col(0, 0).Detalle = CGrid.Text(iLinea, vCNum)
            Lp.Col(1, 0).Detalle = CGrid.Text(iLinea, vCFecha)
            Lp.Col(2, 0).Detalle = CGrid.Text(iLinea, vCCli)
            Lp.Col(3, 0).Detalle = CGrid.Text(iLinea, vCPdte)

            If fnLeft(CGrid.Text(iLinea, vCNum), 1) = "D" Or fnLeft(CGrid.Text(iLinea, vCNum), 1) = "A" Then 'D1-9.34
                dTotal = dTotal - CGrid.Value(iLinea, vCPdte)
            Else
                dTotal = dTotal + CGrid.Value(iLinea, vCPdte)
            End If


            Lp.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabarRegistroCobro(ByVal iLinea As Integer)
        Try
            Dim sTipo As String, sTipoDoc As String, sAnio As String
            Dim sSerie As String, sLetraSerie As String, sNFra As String
            Dim iFecha As Integer, sCliente As String
            Dim dImporteFra As Double, dImporteCobrado As Double, dImportePdte As Double
            Dim bLiquidar As Boolean, sTipoCobro As String, sObservaciones As String
            Dim iFechaCobro As Integer

            ' En estas variables guardamos lo que hay que pasarle a la sub para grabar el cobro
            sTipoDoc = fnLeft(CGrid.Text(iLinea, vCNum).ToString, 1)
            sSerie = CGrid.Text(iLinea, vCNum).ToString.Substring(2, 3)
            sNFra = CGrid.Text(iLinea, vCNum).ToString.Substring(6, 6)
            sLetraSerie = CGrid.Text(iLinea, vCLetraSerie)
            sAnio = CGrid.Text(iLinea, vCAnioFra)
            sCliente = fnLeft(CGrid.Text(iLinea, vCCli), 5)
            iFecha = fnValidaFecha(CGrid.Text(iLinea, vCFecha), SentidoFecha.F_Grabar)
            bLiquidar = True
            sTipoCobro = "C"
            sObservaciones = ""
            dImporteFra = CGrid.Value(iLinea, vCImp)       'Importe Factura
            dImportePdte = CGrid.Value(iLinea, vCPdte)     'Importe pendiente
            dImporteCobrado = CGrid.Value(iLinea, vCCob)   'Importe Cobrado

            'If CGrid.Value(iLinea, vCCob) <> 0 Then 'Importe cobrado
            ' sTipo = "P" 'Tipo (T=Total / P=Parcial)
            ' Else
            sTipo = "T" 'Tipo (T=Total / P=Parcial)
            ' End If

            iFechaCobro = fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar)

            ' Grabamos el Cobro
            fnGraba_Cobros(sTipo, sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaCobro, sCliente, dImportePdte, bLiquidar, sTipoCobro, sObservaciones, "")

            ' Actualizamos el Debito
            sbGraba_Debitos(sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFecha, sCliente, dImporteFra, True, True, dImporteCobrado + dImportePdte)

            ' Actualiza la Grid
            CGrid.Text(iLinea, vCPdte) = "0"
            CGrid.Text(iLinea, vCCob) = CGrid.Text(iLinea, vCImp)
            CGrid.Text(iLinea, vCC) = "1"

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimir()


        Try
            vCancela_Impresion = False
            Lp.CancelaListado = False

            Lp.Pantalla = False
            Lp.Apaisado = False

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

            sbIniciarValoresLogLOPD(Lp, Name, "Informe Gestión de Cobros", peImpr.Email)
            '================================================================================

            Lp.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If Lp.CancelaListado = True Then
                Lp.FinListado()
                Exit Sub
            End If


            Try

                'Comprobar si la Fecha de Caducidad es mayor de los días indicados
                For i = 1 To Grid.Rows - 1
                    If CGrid.Text(i, vCNum).ToString.Trim = "" Then Exit For
                    sbDetalle(i)
                    If vCancela_Impresion = True Then Exit For
                Next


                ' Totalizo
                If Lp.HojasTotales > 0 Then
                    Lp.Totales.ColumnasTotal = "03"
                    Lp.Totales.Detalle = Format(dTotal)
                    Lp.Totales.TotTexto = "Total Pendiente....   "
                    Lp.Totales.Linea = True
                    Lp.Totales.Fuente = New Font(Lp.FuentePantalla.Name, Lp.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    Lp.ImprimeTotal(0)
                End If



            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try





            Lp.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Lp.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLeer_Debitos()


        Dim dImpFra As Double = 0
        Dim dImpCobrado As Double = 0
        Dim dPendiente As Double = 0


        Dim vFiltroFecha As String = "Fecha_Ftra>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Ftra<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"
        Dim vFiltroCliente As String = ""
        Dim vFiltroSerie As String = ""
        Dim vFiltroCobrado As String = ""
        Dim vCposCliente As String = "isnull((Select NombreComercial FROM " & lsTablas(iCli).Tabla_Parseada & " Where Codigo=g.Cliente),'<<NO EXISTE>>') as NombreCliente"

        If aAlf(0).Text.Trim <> "*****" Then
            vFiltroCliente = "Cliente='" & aAlf(0).Text.Trim & "'"
        End If

        If aAlf(1).Text.Trim <> "***" Then
            vFiltroSerie = "Serie='" & aAlf(1).Text.Trim & "'"
        End If

        If aOpt(0).Checked = True Then
            vFiltroCobrado = "Cobrado='0'"
        End If

        Dim vSQL As String


        vSQL = "Select *, " & vCposCliente & " FROM " & lsTablas(Idebitos).Tabla_Parseada & "g WHERE " & vFiltroFecha

        If vFiltroCliente.Trim <> "" Then vSQL = vSQL & " And " & vFiltroCliente
        If vFiltroSerie.Trim <> "" Then vSQL = vSQL & " And " & vFiltroSerie
        If vFiltroCobrado.Trim <> "" Then vSQL = vSQL & " And " & vFiltroCobrado

        vSQL = vSQL & " ORDER BY Cliente,Fecha_Ftra,Tipo_Doc Desc,Numero_Ftra"

        lsTablas(Idebitos).Lector_Cargar(vSQL)

        CGrid.Borra_Grid()

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        iLineaGrid = 1

        Try

            ' ---- Lectura de Recibos ----
            Do Until lsTablas(Idebitos).Lector.Read = False

                ' Se calcula lo pendiente.
                dImpFra = lsTablas(Idebitos).Lector("Importe_Ftra")
                dImpCobrado = lsTablas(Idebitos).Lector("Importe_Cobrado")
                dPendiente = dImpFra - dImpCobrado

                ' Si lo pendiente es mayor que el importe de factura 0 Siendo menor se piden todas las facturas, se muestra.
                ' Si en el calculo lo pendiente fuese menor o igual a 0 y estuviese marcado solo Fras pendientes, no lo muestra.
                If dPendiente > 0 Or (dPendiente <= 0 And aOpt(0).Checked) = False Then

                    Grid(iLineaGrid, vCNum) = lsTablas(Idebitos).Lector("Tipo_Doc").ToString & "-" & lsTablas(Idebitos).Lector("Serie").ToString & "/" & lsTablas(Idebitos).Lector("Numero_Ftra").ToString
                    Grid(iLineaGrid, vCFecha) = fnValidaFecha(lsTablas(Idebitos).Lector("Fecha_Ftra").ToString, SentidoFecha.F_Leer)
                    Grid(iLineaGrid, vCCli) = lsTablas(Idebitos).Lector("Cliente").ToString & "-" & lsTablas(Idebitos).Lector("NombreCliente").ToString

                    Grid(iLineaGrid, vCImp) = dImpFra.ToString
                    Grid(iLineaGrid, vCPdte) = dPendiente.ToString
                    Grid(iLineaGrid, vCCob) = dImpCobrado.ToString

                    If lsTablas(Idebitos).Lector("Cobrado") = True Or dPendiente <= 0 Then
                        CGrid.Text(iLineaGrid, vCC) = "1"
                    Else
                        CGrid.Text(iLineaGrid, vCC) = "0"
                    End If
                    CGrid.Text(iLineaGrid, vCP) = "2"

                    Grid(iLineaGrid, vCId) = lsTablas(Idebitos).Lector("Id").ToString
                    Grid(iLineaGrid, vCCobAnt) = dImpCobrado.ToString
                    Grid(iLineaGrid, vCAnioFra) = lsTablas(Idebitos).Lector("Año").ToString
                    Grid(iLineaGrid, vCLetraSerie) = lsTablas(Idebitos).Lector("Letra_Serie").ToString

                    iLineaGrid = iLineaGrid + 1

                End If
            Loop

            lsTablas(Idebitos).Lector.Close()
            Grid.EndUpdate()

            If iLineaGrid < CGrid.NumLineas Then
                Grid.Rows = CGrid.NumLineas
            Else
                Grid.Rows = iLineaGrid '+ 1
            End If

            '---- scroll -------------------------
            If Grid.Rows > CGrid.NumLineas Then
                Grid.ScrollBars = ScrollBars.Vertical
            End If
            '------------------------------------



            Grid.Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            sbConfiguraTitulosGrid()
            CGrid.Borra_Grid()

            pnDesCliente.Text = "( ***** = Todos los Clientes )"
            pnDesSerie.Text = "( *** = Todas las Serires )"

            aOpt(0).Checked = True

            pnTotImporte.Text = ""
            pnTotPendiente.Text = ""
            pnTotCobrado.Text = ""

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 39, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 7, 1)

    End Sub


#End Region

End Class