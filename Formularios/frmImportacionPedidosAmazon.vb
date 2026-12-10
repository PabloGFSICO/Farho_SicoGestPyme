Public Class frmImportacionPedidosAmazon

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCSel As Short = 0 'Columna check
    Dim vCNPed As Short = 1 'nº pedido.
    Dim vCFec As Short = 2 'fecha documento
    Dim vCHora As Short = 3 'hora
    Dim vCNom As Short = 4 'nombre
    Dim vCPro As Short = 5 'provincia
    Dim vCRef As Short = 6 'referencia    
    Dim vCDes As Short = 7 'descripcion
    Dim vCCan As Short = 8 'cantidad
    Dim vCPre As Short = 9 'precio
    Dim vCTel As Short = 10 'telefono
    Dim vCDir As Short = 11 'direccion
    Dim vCPob As Short = 12 'poblacion
    Dim vCCP As Short = 13 'Cp
    Dim vCErr As Short = 14 'descripcion de error
    '================================================    

    Dim vCadenaImpresion As String = ""

    Dim vSeleccionados As Short = 0

    Structure strResumenRecepcion
        Dim TotalPedidos As Short
        Dim TotalLineas As Short
        Dim Errores As List(Of String)
    End Structure
    Dim vResumenRecepcion As strResumenRecepcion

    Dim vSerie As String = "" 'serie para los pedidos
    Dim vCliente As String = "" 'codigo cliente
    Dim vCabeceraGrabada As Boolean = False

    'Structure strDatos
    '    Dim OrderID As String
    '    Dim Fecha As String
    '    Dim Hora As String
    '    Dim Nombre As String
    '    Dim Poblacion As String
    '    Dim Referencia As String
    '    Dim Descripcion As String
    '    Dim Cantidad As Double
    '    Dim Telefono As String
    'End Structure
    'Dim vCamposImportacion As strDatos
#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Alf"

    Private Sub frmImportarDatos_aAlf_SicoText_Boton_OnClick(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick
        Dim vArchivo As String = ""

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'archivo de origen
                vArchivo = sbDialogoSeleccionaAbrir("Seleccionar archivo a importar", "")
                If vArchivo.Trim = "" Then Exit Sub
                aAlf(0).Text = vArchivo
                Grid.Focus()
                Exit Sub
        End Select

    End Sub

    Private Sub frmImportarDatos_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'archivo origen
                    '---- LEER ARCHIVO DE ORIGEN ------------
                    If IO.File.Exists(aAlf(0).Text) Then
                        sbLeerArchivoTexto()
                    End If
                    '-----------------------------------------
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'marcar todos
                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "1")
                    Next f

                    Grid.Focus()



                Case 1 'desmarcar todos                    
                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "0")
                    Next f

                    Grid.Focus()



                Case 2 'importar seleccionados
                    '=====================================================================================
                    'COMPROBAR CONFIGURACION DE IMPORTACION 
                    '=====================================================================================
                    vSerie = fnConfigImportacionAmazon(False, eConfigImportacionAmazon.Serie).Trim
                    If vSerie = "" Then
                        MsgBox("Configurar 'Serie' para la importación de los pedidos.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    vCliente = fnConfigImportacionAmazon(False, eConfigImportacionAmazon.Cliente)
                    If vCliente = "" Then
                        MsgBox("Configurar 'Cliente' para la importación de los pedidos.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '=====================================================================================



                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Importar pedidos seleccionados?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Grid.Focus()
                        Exit Sub
                    End If

                    sbImportarSeleccionados()

                    '================================================================
                    'MOSTRAR RESUMEN
                    '================================================================
                    If fnGrabarResumenImportacion(lstResumen) = True Then
                        pnResumen.Top = 0
                        pnResumen.Left = 0
                        pnResumen.Size = Me.Size
                    End If
                    '================================================================

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)



                Case 3 'salir
                    Close()



                Case 4 'imprimir resumen
                    sBImprimir_Resumen()



                Case 5 'configuracion
                    AbreForm(frmConfigImportacionAmazon, True)
                    frmConfigImportacionAmazon.Dispose()



                Case 6 'cerrar resumen
                    pnResumen.Top = 0
                    pnResumen.Left = pnResumen.Width * (-1)
            End Select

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

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            '            Me.Height = Me.Parent.ClientSize.Height
            '           Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2

            Me.Top = 0
            Me.Left = 0
            Me.Height = Me.Parent.ClientSize.Height
            Me.Width = Me.Parent.ClientSize.Width
            '-----------------------------------------------------------            

            pnResumen.Top = -0
            pnResumen.Left = -100000

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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

            If Grid.Rows = 1 Then Exit Sub

            If Grid.Col = vCSel Then
                sbClickSeleccionar(Grid.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Grid_KeyDown(sender As Object, e As KeyEventArgs) Handles Grid.KeyDown

        If Grid.Row <= 0 Then Exit Sub

        If Grid(Grid.Row, vCSel) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickSeleccionar(Grid.Row)
        End If

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        Try
            If Grid.Cols < vCErr Then Exit Sub

            pnDesError.Text = Grid.get_TextMatrix(e.NewRange.r1, vCErr)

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

    Private Function fnGrabarPedido(pLineaGrid As Short) As Boolean
        Dim vNumero As String = ""

        fnGrabarPedido = False

        Try
            '---- COMPROBAR SI EL NUMERO DE PEDIDO ES EL MISMO QUE EL ANTERIOR Y YA ESTA CABECERA GRABADA ----
            '(para guardar nueva linea)
            If Grid(pLineaGrid, vCNPed) <> vRegCabPedClientes.Su_Pedido Then
                vCabeceraGrabada = False
            End If
            '----------------------------------------------------------------------

            If vCabeceraGrabada = False Then
                With vRegCabPedClientes
                    .Serie = vSerie
                    .Numero = fnActualizarNumeradorPed(vSerie)
                    .Año = vAnoCurso
                    .Fecha = Grid(pLineaGrid, vCFec)
                    .Hora = Grid(pLineaGrid, vCHora)
                    .Situacion = eEstadoPedidosClientes.Pendiente
                    .Cliente = vCliente
                    .TramitadoPor = vCodOper
                    .MedioEnvio = "W" 'web
                    .FormaPago = "01"
                    .AgenciaTransporte = ""
                    .FechaEntrega = ""
                    .LugarEntrega = ""
                    .DirEntrega = ""
                    .PobEntrega = ""
                    .CPEntrega = ""
                    .ProvEntrega = ""
                    .TipoPortes = "P"
                    .Persona_Contacto = Grid(pLineaGrid, vCNom)
                    .Su_Pedido = Grid(pLineaGrid, vCNPed)
                    .Observaciones = ""
                    .Centro = ""
                    .Fecha1Entrega = ""
                    .FechaUltEntrega = ""
                    .NombreCli = Grid(pLineaGrid, vCNom)
                    .RazonCli = ""
                    .DireccionCli = Grid(pLineaGrid, vCDir)
                    .CPCli = Grid(pLineaGrid, vCCP)
                    .PoblacionCli = Grid(pLineaGrid, vCPob)
                    .ProvinciaCli = Grid(pLineaGrid, vCPro)
                    .NIFCli = ""
                    .TelefonoCli = Grid(pLineaGrid, vCTel)
                    .Expidiendo = ""
                    .NReparacion = ""
                End With

                If fnINSERT_Cab_Ped_Clientes(vRegCabPedClientes) = False Then
                    vResumenRecepcion.Errores.Add("Error al grabar el registro. (Order ID: " & Grid(pLineaGrid, vCNPed) & " / Ref.: " & Grid(pLineaGrid, vCRef) & ")")
                Else
                    vResumenRecepcion.TotalPedidos = vResumenRecepcion.TotalPedidos + 1
                    vCabeceraGrabada = True
                End If
            End If



            If vCabeceraGrabada = True Then
                '=============================================================
                'GRABAR DETALLE 
                '=============================================================
                With vRegDetPedClientes
                    .Serie = vSerie
                    .Numero = vRegCabPedClientes.Numero
                    .Año = vAnoCurso
                    .Linea = 100
                    .Situacion = eEstadoPedidosClientes.Pendiente
                    .Referencia = Grid(pLineaGrid, vCRef)
                    .Descripcion = Grid(pLineaGrid, vCDes)
                    .Unidades = Grid(pLineaGrid, vCCan)
                    .Precio = Grid(pLineaGrid, vCPre)
                    .Dto = 0
                    .Dto2 = 0
                    .Dto3 = 0
                    .TotalLinea = fnCalculoDecimales(Grid(pLineaGrid, vCCan) * Grid(pLineaGrid, vCPre), vDecimales.TotLineaVenta)
                    .UniEntre = 0
                    .Fecha1Entre = ""
                    .FechaUltEntre = ""
                    .CantPrep = 0
                    .Cliente = vCliente
                    .NReparacion = ""
                End With

                If fnINSERT_Det_Ped_Clientes(vRegDetPedClientes) = True Then
                    vResumenRecepcion.TotalLineas = vResumenRecepcion.TotalLineas + 1
                Else
                    vResumenRecepcion.Errores.Add("Error al grabar el registro. (Order ID: " & Grid(pLineaGrid, vCNPed) & " / Ref.: " & Grid(pLineaGrid, vCRef) & ")")
                End If
                '=============================================================
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

    Private Function fnActualizarNumeradorPed(pSerie As String) As String
        Dim vNumerador As String = ""

        fnActualizarNumeradorPed = ""

        Try

            If lsTablas(iNDocE).GetEqual("Serie='" & pSerie & "'") = True Then
                '---- ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO ---------------
                Do Until fnControlBloqueos(iNDocE, "") = False
                    'bloqueo
                Loop

                vNumerador = (lsTablas(iNDocE).Fila("UltNumPCli") + 1).ToString.PadLeft(6, "0")

                '---- Comprobar si existe documento con el nuevo numerador --------------------
                Do Until IsNothing(lsTablas(iCPCli).LeerRegistro_GetRow(lsTablas(iCPCli).Tabla_Parseada, "Serie='" & pSerie & "' AND Numero='" & vNumerador & "' AND Año='" & vAnoCurso & "'"))
                    vNumerador = vNumerador + 1
                Loop
                '------------------------------------------------------------------------------

                lsTablas(iNDocE).Fila("UltNumPCli") = vNumerador
                lsTablas(iNDocE).Update()
                If lsTablas(iNDocE).Status <> 0 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & pSerie & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Else
                    fnActualizarNumeradorPed = vNumerador
                End If
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & pSerie & "]")
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnGrabarResumenImportacion(ByRef lstResumen As ListBox) As Boolean
        'DEVUELVE SI SE MUESTRA EL RESUMEN

        fnGrabarResumenImportacion = False

        lstResumen.Items.Clear()

        '================================================================
        'MOSTRAR RESUMEN
        '================================================================
        Try
            If vResumenRecepcion.TotalPedidos > 0 Or vResumenRecepcion.Errores.Count > 0 Then
                lstResumen.Items.Add("==========================================")
                lstResumen.Items.Add(" PEDIDOS RECEPCIONADOS")
                lstResumen.Items.Add("==========================================")
                lstResumen.Items.Add("- Pedidos nuevos.....: " & vResumenRecepcion.TotalPedidos)
                lstResumen.Items.Add("- Lineas importadas..: " & vResumenRecepcion.TotalLineas)

                If vResumenRecepcion.Errores.Count > 0 Then
                    lstResumen.Items.Add("==========================================")
                    lstResumen.Items.Add(" ERRORES")
                    lstResumen.Items.Add("==========================================")

                    For i As Short = 0 To vResumenRecepcion.Errores.Count - 1
                        lstResumen.Items.Add(vResumenRecepcion.Errores(i))
                    Next
                End If


                '=======================================================================================
                'GRABAR EN TXT EL RESUMEN
                '=======================================================================================
                Dim vFile As New SicoClases.Ficheros.clsArchivos
                Dim vNombreArchivo As String = Now.ToString("HHmmss") & "_Resumen.txt"
                Dim vDirectorioCopia As String = vDirectorio & "\PedidosAmazonImportados\" & vCodEmpre & "\" & Now.ToString("yyyyMMdd")

                If IO.Directory.Exists(vDirectorioCopia) = False Then IO.Directory.CreateDirectory(vDirectorioCopia)

                For i As Short = 0 To lstResumen.Items.Count - 1
                    If vFile.EscribirTexto(lstResumen.Items(i), vDirectorioCopia & "\" & vNombreArchivo, False) = False Then
                        sbGrabarSicoLog(Name, vFile.ErrDesc, "[vNombreArchivo=" & vNombreArchivo & "]")
                        MsgBox(vFile.ErrDesc, vbCritical)
                    End If
                Next
                vFile.Dispose()
                '=======================================================================================


                fnGrabarResumenImportacion = True 'MOSTRAR RESUMEN AL USUARIO                 
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[MostrarResumen] - " & ex.ToString)
        End Try
        '================================================================

    End Function

#End Region

#Region "Procedimientos"

    'DEVUELVE 'TRUE' SI FINALIZO EL PROCESO
    Private Sub sbImportarSeleccionados()
        'Dim vFiltroSeleccionados As String = ""

        For f As Short = 1 To Grid.Rows - 1
            If CGrid.Text(f, vCSel) = "1" Then 'registro SELECCIONADO
                fnGrabarPedido(f)
            End If
        Next f

    End Sub

    Private Sub sbClickSeleccionar(pFila As Short, Optional pPonerValor As String = "")

        Try

            If CGrid.Text(pFila, vCSel) = "1" Then
                If pPonerValor = "" Or pPonerValor = "0" Then
                    CGrid.Text(pFila, vCSel) = "0"
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = imageList1.Images(0)
                    vSeleccionados = vSeleccionados - 1
                End If
            Else
                If pPonerValor = "" Or pPonerValor = "1" Then
                    If CGrid.Text(pFila, vCNPed) = "" Or CGrid.Text(pFila, vCErr) <> "" Then Exit Sub
                    CGrid.Text(pFila, vCSel) = "1"
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = imageList1.Images(1)
                    vSeleccionados = vSeleccionados + 1
                End If
            End If

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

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
            '                   0        1       2     3        4            5          6         7          8       9
            CGrid.Titulos = "Importar|Order ID|Fecha|Hora|Nombre cliente|Provincia|Referencia|Descripción|Cantidad|Precio|Telefono|Direccion|Poblacion|CP|DesError"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7  8  9
            CGrid.NumCar = "001020010005025020020045010010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5 6 7                  8                                             9
            CGrid.Decimales = "0000000000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123456789
            CGrid.Alinear = "2022000011"
            CGrid.AlinearCab = "2022000011"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123456789
            CGrid.TipoCampo = "CAAAAAAANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 15
            CGrid.ColInvisible = 5

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
            'Grid.ScrollBars = ScrollBars.Vertical
            Grid.ScrollBars = ScrollBars.Both

            CGrid.ListaDeImagenes(vCSel, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.ScrollBars = ScrollBars.Vertical

            'Grid.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn


        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeerArchivoTexto()
        Dim vCadena As String = ""
        Dim vDelimitador As String = vbTab
        Dim vLineaGrid As Integer = 0
        Dim vDatos() As String

        If aAlf(0).Text = "" Then
            Grid.Clear()
            Grid.Rows = 1
            Exit Sub
        End If

        sbIniciarVariablesResumen()

        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Dim vSR As New System.IO.StreamReader(aAlf(0).Text, System.Text.Encoding.Default)

        Try

            Do Until vSR.EndOfStream
                vCadena = vSR.ReadLine
                vDatos = vCadena.Split(vDelimitador)

                '=========================================================
                'COMPROBAR FORMATO DE DATOS
                '=========================================================
                If vDatos.Length < 23 Then
                    vResumenRecepcion.Errores.Add("Formato de archivo incorrecto (Faltan campos).")
                    Exit Do
                End If

                'With vCamposImportacion
                'End With

                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vCSel) = ""

                Grid(vLineaGrid, vCNPed) = vDatos(0) 'nº orden

                '---- FECHA -----------------------------------------
                If vDatos(2).Split("T").Length < 2 Then
                    Grid(vLineaGrid, vCFec) = vDatos(2)
                    Grid(vLineaGrid, vCHora) = ""
                    Grid(vLineaGrid, vCErr) = "Campo 'Fecha/Hora' no valido."
                Else
                    Grid(vLineaGrid, vCFec) = vDatos(2).Split("T")(0).Replace("-", "")
                    If Grid(vLineaGrid, vCFec) < 8 Then
                        Grid(vLineaGrid, vCErr) = Grid(vLineaGrid, vCErr) & "Formato 'Fecha' no valido. "
                    Else
                        Grid(vLineaGrid, vCFec) = fnValidaFecha(Grid(vLineaGrid, vCFec), SentidoFecha.F_Leer)
                    End If

                    '---- Hora --------------------------
                    Grid(vLineaGrid, vCHora) = vDatos(2).Split("T")(1)
                    If Grid(vLineaGrid, vCHora).Length < 5 Then
                        Grid(vLineaGrid, vCErr) = Grid(vLineaGrid, vCErr) & "Formato 'Hora' no valido. "
                    Else
                        Grid(vLineaGrid, vCHora) = Grid(vLineaGrid, vCHora).ToString.Substring(0, 5)
                    End If
                    '-------------------------------------
                End If
                '------------------------------------------------------------

                '---- Nombre -------------------------
                Grid(vLineaGrid, vCNom) = vDatos(5).Trim
                If Grid(vLineaGrid, vCNom).Length > 50 Then
                    Grid(vLineaGrid, vCNom) = Grid(vLineaGrid, vCNom).ToString.Substring(0, 50)
                End If
                '-------------------------------------

                '---- Telefono -----------------------
                Grid(vLineaGrid, vCTel) = vDatos(6).Trim
                If Grid(vLineaGrid, vCTel).Length > 40 Then
                    Grid(vLineaGrid, vCTel) = Grid(vLineaGrid, vCNom).ToString.Substring(0, 40)
                End If
                '-------------------------------------

                '---- Referencia ---------------------
                Grid(vLineaGrid, vCRef) = vDatos(7).Trim
                Grid(vLineaGrid, vCDes) = ""
                If Grid(vLineaGrid, vCRef).Length > 20 Then
                    Grid(vLineaGrid, vCErr) = Grid(vLineaGrid, vCErr) & "Campo 'Referencia' demasiado largo. "
                Else
                    'Leer descripcion                    
                    If Grid(vLineaGrid, vCRef) <> "" Then
                        Grid(vLineaGrid, vCDes) = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & Grid(vLineaGrid, vCRef) & "'")
                    End If
                End If
                '-------------------------------------

                '---- cantidad -----------------------
                Grid(vLineaGrid, vCCan) = SDbl(vDatos(9))
                '-------------------------------------

                '---- precio -------
                Grid(vLineaGrid, vCPre) = SDbl(vDatos(11).Replace(".", ","))                
                '-------------------

                '---- Direccion --------
                Grid(vLineaGrid, vCDir) = vDatos(17)
                If Grid(vLineaGrid, vCDir).Length > 50 Then
                    Grid(vLineaGrid, vCDir) = Grid(vLineaGrid, vCDir).ToString.Substring(0, 50)
                End If
                '---------------------------

                '---- poblacion --------
                Grid(vLineaGrid, vCPob) = vDatos(20)
                If Grid(vLineaGrid, vCPob).Length > 50 Then
                    Grid(vLineaGrid, vCPob) = Grid(vLineaGrid, vCPob).ToString.Substring(0, 50)
                End If
                '---------------------------

                '---- provincia --------
                Grid(vLineaGrid, vCPro) = vDatos(21)
                If Grid(vLineaGrid, vCPro).Length > 40 Then
                    Grid(vLineaGrid, vCPro) = Grid(vLineaGrid, vCPro).ToString.Substring(0, 40)
                End If
                '---------------------------

                '---- cp --------
                Grid(vLineaGrid, vCCP) = vDatos(22)
                If Grid(vLineaGrid, vCCP).Length > 15 Then
                    Grid(vLineaGrid, vCCP) = Grid(vLineaGrid, vCCP).ToString.Substring(0, 15)
                End If
                '---------------------------
                '=========================================================

                If Grid(vLineaGrid, vCErr) <> "" Then
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSel) = imageList1.Images(2)
                Else
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSel) = imageList1.Images(0)
                End If

                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        Grid.EndUpdate()
        Grid.Rows = vLineaGrid + 1
        Grid.ScrollBars = ScrollBars.Both

        vSR.Close()
        vSR.Dispose()

        If Grid.Rows > 1 Then pnDesError.Text = Grid.get_TextMatrix(Grid.Row, vCErr)        

    End Sub

    Private Sub sbIniciarVariablesResumen()

        With vResumenRecepcion
            .TotalPedidos = 0
            .TotalLineas = 0
            .Errores = New List(Of String)
            .Errores.Clear()
        End With

    End Sub



    Private Sub sBImprimir_Resumen()

        Try

            Dim frm As New SicoLstNet2013.frmDialogoImpresion()
            Dim vImp As String

            frm.SeleccionarImpresoraPredefinida = False

            If frm.ShowDialog() = Windows.Forms.DialogResult.Yes Then
                vImp = frm.ImpresoraSeleccionada

                If vImp.Trim = "" Then
                    vImp = vImpresoraPorDefecto
                End If

                vCadenaImpresion = ""

                For i As Short = 0 To lstResumen.Items.Count - 1
                    vCadenaImpresion = vCadenaImpresion & lstResumen.Items(i) & vbCrLf
                Next


                PrintDoc.PrinterSettings.PrinterName = vImp
                PrintDoc.Print()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Printer"

    Private Sub PrintDoc_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDoc.PrintPage
        e.Graphics.DrawString(vCadenaImpresion, lstResumen.Font, Brushes.Black, 150, 150)
    End Sub

#End Region

End Class
