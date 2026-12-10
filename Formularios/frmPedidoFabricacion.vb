Public Class frmPedidoFabricacion

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 16
    Dim vAMenu As Short = 1
    'Dim peF2Cli As ePermisosEspeciales
    'Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Dim vIndice As Short
    Dim vLoad As Boolean = False

    Dim vFechaEsc As Long = 0 'fecha del escandallo para actualizar 'Fabricado'
    Dim vModeloEsc As String = "" 'modelo del escandallo para actualizar 'Fabricado'
    Dim vNombreCliente As String = "" 'nombre del cliente del pedido (puede ser codificado o varios)

    '================================================
    'Declaraciones para Grid 'ESCANDALLO'
    '================================================    
    Dim CGridE As New SicoClasesNET2013.clsGrid()
    Dim vCStockE As Short = 0 'Stock        
    Dim vCCanE As Short = 1 'Cantidad escandallo
    Dim vCRefE As Short = 2 'Referencia escandallo
    Dim vCDesE As Short = 3 'Descripcion escandallo
    Dim vCStockActualE As Short = 4 'Stock actual       
    Dim vCCtoE As Short = 5 'costo
    '================================================    

    '================================================
    'Declaraciones para Grid 'OPCIONALES'
    '================================================    
    Dim CGridO As New SicoClasesNET2013.clsGrid()
    Dim vCSelO As Short = 0 'icono check
    Dim vCStockO As Short = 1 'Stock        
    Dim vCCanO As Short = 2 'Cantidad opcionales    
    Dim vCRefO As Short = 3 'Referencia opcionales
    Dim vCDesO As Short = 4 'Descripcion opcionales
    Dim vCSelValorO As Short = 5 'valor seleccionado
    Dim vCStockActualO As Short = 6 'stock actual
    '================================================    

    '================================================
    'Declaraciones para Grid 'ADICIONALES'
    '================================================    
    Dim CGridA As New SicoClasesNET2013.clsGrid()
    Dim vCSelA As Short = 0 'icono check
    Dim vCStockA As Short = 1 'Stock estado
    Dim vCCanA As Short = 2 'Cantidad adicionales
    Dim vCRefA As Short = 3 'Referencia escandallo
    Dim vCDesA As Short = 4 'Descripcion 
    Dim vCSelValorA As Short = 5 'valor seleccionado
    Dim vCStockActualA As Short = 6 'stock actual
    Dim vCCtoA As Short = 7 'costo
    '================================================        

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'CANCELAR
                    Close()



                Case 1 'Crear O.F.
                    '===================================================================================================
                    'comprobar stock de escandallo
                    '===================================================================================================
                    If cmbModelos.Items.Count = 0 Then
                        MsgBox("No hay Escandallo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    Dim vHayStock As Boolean = True
                    For f As Short = 1 To GridEsc.Rows - 1
                        If CGridE.Text(f, vCStockE) = "1" Then
                            vHayStock = False
                            Exit For
                        End If
                    Next

                    If vHayStock = False Then
                        MsgBox("No se puede crear la orden de fabricación." & vbCrLf & "Falta stock en alguno de los componentes del escandallo.", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    '===================================================================================================



                    '===================================================================================================
                    'COMPROBAR SI HAY SELECCIONADO OPCIONAL
                    '===================================================================================================
                    If cmbModelos.Items.Count = 0 Then
                        MsgBox("No hay Escandallo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    Dim vHayOpcional As Boolean = False

                    If GridO.Rows - 1 = 0 Then
                        vHayOpcional = True
                    Else
                        For f As Short = 1 To GridO.Rows - 1
                            If CGridO.Text(f, vCSelO) = "1" Then
                                vHayOpcional = True
                                Exit For
                            End If
                        Next
                    End If

                    If vHayStock = False Then
                        MsgBox("Seleccionar un 'Opcional'.", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    '===================================================================================================



                    If MsgBox("¿Crear Orden de Fabricación?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub



                    '===================================================================================================
                    'GRABAR CABECERA O.F.
                    '===================================================================================================
                    Dim vNumeroOF As String = ""

                    Try
                        '---- obtener el Tipo de Producto ----------------
                        Dim vRegTipo As DataRow
                        Dim vTipo As String = ""
                        vSQL = "select Tipo,SubTipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & pnReferencia.Tag & "'"
                        vRegTipo = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegTipo) = True Then
                            MsgBox("Error al obtener el Tipo de Producto." & vbCrLf & vbCrLf & lsTablas(iArt).ErrorMsg, MsgBoxStyle.Critical)
                            Exit Sub
                        End If

                        If vRegTipo("Tipo") = strTiposProductosConstantes.cProductoTerminado Then
                            vTipo = strTiposProductosConstantes.cProductoTerminado
                        Else
                            If vRegTipo("Tipo") = strTiposProductosConstantes.cProductoIntermedio And (vRegTipo("SubTipo") <> strSubTiposProductosConstantes.cConjuntoAluminio And vRegTipo("SubTipo") <> strSubTiposProductosConstantes.cCarenado) Then
                                vTipo = strTiposProductosConstantes.cProductoIntermedio
                            End If
                        End If

                        If vTipo = "" Then
                            MsgBox("Tipo de Producto no valido para fabricación." & vbCrLf & "(Solo se admiten 'Productos Terminados' o 'Productos Intermedios' que no sean 'Conjuntos de Aluminio' ni 'Carenados').", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                        '--------------------------------------------------

                        vNumeroOF = fnGrabarOF(strEstadosFabricacion_Codigos.Preparacion, SDbl(Now.ToString("yyyyMMdd")), Now.ToString("HH:mm"), vTipo, strTiposOF.Cliente, pnPedido.Text, SDbl(pnPedido.Tag), pnReferencia.Tag, SDbl(pnCantidad.Text), vNombreCliente)

                        If vNumeroOF = "" Then Exit Sub

                        sbGrabarAccionUsuario(Name, "Cabecera O.F. grabada.", vCodOper, "[NumeroOF=" & vNumeroOF & "][vTipoProducto=" & vTipo & "][NPedido=" & pnPedido.Text & "][NLinea=" & pnPedido.Tag & "]")

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando CabeceraOF] - [NPedido=" & pnPedido.Text & "][NLinea=" & pnPedido.Tag & "] - " & ex.ToString)
                        Exit Sub
                    End Try
                    '===================================================================================================



                    '=====================================================================================
                    'ACTUALIZAR ESTADO DE LA LINEA DEL PEDIDO DE CLIENTE
                    '=====================================================================================
                    Try
                        fnActualizarLineaPedidoCliente(pnPedido.Text.Split("-")(0), pnPedido.Text.Split("-")(1), pnPedido.Text.Split("-")(2), SDbl(pnPedido.Tag), eEstadoPedidosClientes.Fabricando)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizando linea pedido cliente] - [NPedido=" & pnPedido.Text & "][Linea=" & pnPedido.Tag & "]")
                    End Try
                    '=====================================================================================



                    '===================================================================================================
                    'GRABAR ESCANDALLO O.F.
                    '(Escandallo de la referencia + Adicionales + opcionales)
                    '===================================================================================================
                    Try
                        For f As Short = 1 To GridEsc.Rows - 1
                            fnGrabarEscandalloOF(vNumeroOF, CGridE.Text(f, vCRefE), SDbl(GridEsc(f, vCCanE)), SDbl(GridEsc(f, vCCanE)) / SDbl(pnCantidad.Text), "", vModeloEsc, SDbl(GridEsc(f, vCCtoE)))
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando EscandalloOF] - [NPedido=" & pnPedido.Text & "][NLinea=" & pnPedido.Tag & "] - " & ex.ToString)
                    End Try

                    '---- actualizar escandallo como 'Fabricado' para no permitir modificarlo ------------------
                    Try
                        If GridEsc.Rows > 1 Then
                            'sbEscandalloFabricado(vModeloEsc, vFechaEsc, pnReferencia.Text) '#borrar# - 28/12/2020 (unificado en fnUpdate_Registro)
                            fnUPDATE_Registro(iEArt, "Fabricado='True' WHERE Modelo='" & vModeloEsc & "' and Fecha=" & vFechaEsc & " and referencia='" & pnReferencia.Text & "'")
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizar Escandallo] - [vFechaEsc=" & vFechaEsc & "][referencia=" & pnReferencia.Text & " ] - " & ex.ToString)
                    End Try
                    '--------------------------------------------------------------------------------------
                    '===================================================================================================



                    '===================================================================================================
                    'GRABAR OPCIONALES                    
                    '===================================================================================================
                    Try
                        For f As Short = 1 To GridO.Rows - 1
                            If CGridO.Text(f, vCSelO) = "1" Then
                                fnGrabarEscandalloOF(vNumeroOF, CGridO.Text(f, vCRefO), SDbl(GridO(f, vCCanO)), SDbl(GridO(f, vCCanO)) / SDbl(pnCantidad.Text), "O", vModeloEsc, 0)
                            End If
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando Opcionales en EscandalloOF] - [NPedido=" & pnPedido.Text & "][NLinea=" & pnPedido.Tag & "] - " & ex.ToString)
                    End Try
                    '===================================================================================================



                    '===================================================================================================
                    'GRABAR ADICIONALES
                    '===================================================================================================
                    Try
                        For f As Short = 1 To GridA.Rows - 1
                            If CGridA.Text(f, vCSelA) = "1" Then
                                fnGrabarEscandalloOF(vNumeroOF, CGridA.Text(f, vCRefA), SDbl(GridA(f, vCCanA)), SDbl(GridA(f, vCCanA)) / SDbl(pnCantidad.Text), "A", vModeloEsc, SDbl(GridA(f, vCCtoA)))
                            End If
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando Adicionales en EscandalloOF] - [NPedido=" & pnPedido.Text & "][NLinea=" & pnPedido.Tag & "] - " & ex.ToString)
                    End Try
                    '===================================================================================================

                    vTraspasa = "S" 'para recargar la grid de ordenes

                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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

            vLoad = True

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            ''---- Tamaño Formulario ------------------------------------
            ''(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            ''Me.Width = Me.Parent.ClientSize.Width
            'Me.Height = Me.Parent.ClientSize.Height
            'Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            ''-----------------------------------------------------------            

            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            Application.DoEvents()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid_Escandallo()
            sbConfiguraTitulosGrid_Opcionales()
            sbConfiguraTitulosGrid_Adicionales()

            pnPedido.Tag = vTraspasa 'año tabla | id linea pedido
            vNombreCliente = vTraspasa1

            vTraspasa = ""
            vTraspasa1 = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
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



        Try
            sbLeerPedido(pnPedido.Tag.ToString.Split("|")(0), pnPedido.Tag.ToString.Split("|")(1))
        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Panel1.Visible = False
        vLoad = False

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "Grid ESCANDALLO"

    Private Sub GridEsc_Click(sender As Object, e As EventArgs) Handles GridEsc.Click

        Try
            If GridEsc.Rows <= 1 Then Exit Sub
            If IsNothing(GridEsc.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, GridEsc.Row, vCStockE)) Then Exit Sub

            '---- Mostrar stock actual ------------------
            If GridEsc.Col = vCStockE Then
                MsgBox(GridEsc(GridEsc.Row, vCDesE) & vbCrLf & vbCrLf & "Stock actual: " & Format(SDbl(GridEsc(GridEsc.Row, vCStockActualE)), vDecimales.MascaraUnidades), MsgBoxStyle.Information)
            End If
            '--------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



#Region "Grid OPCIONALES"

    Private Sub GridO_Click(sender As Object, e As EventArgs) Handles GridO.Click

        Try
            If GridO.Rows <= 1 Then Exit Sub
            If IsNothing(GridO.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, GridO.Row, vCSelO)) Then Exit Sub

            If GridO.Col = vCSelO Then
                sbClickSeleccionar(GridO, GridO.Row)
            End If

            '---- Mostrar stock actual ------------------
            If GridO.Col = vCStockO Then
                MsgBox(GridO(GridO.Row, vCDesO) & vbCrLf & vbCrLf & "Stock actual: " & Format(SDbl(GridO(GridO.Row, vCStockActualO)), vDecimales.MascaraUnidades), MsgBoxStyle.Information)
            End If
            '--------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



#Region "Grid ADICIONALES"

    Private Sub GridA_Click(sender As Object, e As EventArgs) Handles GridA.Click

        Try

            If GridA.Rows <= 1 Then Exit Sub
            If IsNothing(GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, GridA.Row, vCSelA)) Then Exit Sub

            If GridA.Col = vCSelA Then
                sbClickSeleccionar(GridA, GridA.Row)
            End If

            '---- Mostrar stock actual ------------------
            If GridA.Col = vCStockA Then
                MsgBox(GridA(GridA.Row, vCDesA) & vbCrLf & vbCrLf & "Stock actual: " & Format(SDbl(GridA(GridA.Row, vCStockActualA)), vDecimales.MascaraUnidades), MsgBoxStyle.Information)
            End If
            '--------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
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

    Private Function fnNombreClientePedido(pNPedido As String) As String
        Dim vAño As String = ""
        Dim vSerie As String = ""
        Dim vNumero As String = ""
        Dim vTabla As String = fnQuitarEmpresaAñoTabla(lsTablas(iCPCli).Tabla)

        fnNombreClientePedido = ""

        Try

            If pNPedido.Split("-").Length < 3 Then
                MsgBox("Error en el formato de 'Nº Pedido'.", MsgBoxStyle.Exclamation)
                Exit Function
            End If

            vAño = pNPedido.Split("-")(0)
            vSerie = pNPedido.Split("-")(1)
            vNumero = pNPedido.Split("-")(2)

            vTabla = "[" & vCodEmpre & vAño & vTabla & "]"

            fnNombreClientePedido = lsTablas(iCPCli).Leer_Registro_Libre(vTabla, "NombreCli", "Año='" & vAño & "' and serie='" & vSerie & "' and numero='" & vNumero & "'")

            If lsTablas(iCPCli).Status <> 0 And lsTablas(iCPCli).Status <> 4 Then
                sbERRORES(lsTablas(iCPCli), Name, "[Año=" & vAño & "][serie=" & vSerie & "][numero=" & vNumero & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[NPedido=" & pNPedido & "] - " & ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbClickSeleccionar(pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, pFila As Short)

        Try

            Select Case pGrid.Name
                Case GridO.Name
                    '---- NO PERMITIR SELECCIONAR SI NO TIENE STOCK ---------
                    If CGridO.Text(pFila, vCStockO) = "1" Then Exit Sub
                    '--------------------------------------------------------

                    If CGridO.Text(pFila, vCSelValorO) = "1" Then
                        CGridO.Text(pFila, vCSelValorO) = "0"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelO) = imageList1.Images(0)
                    Else
                        CGridO.Text(pFila, vCSelValorO) = "1"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelO) = imageList1.Images(1)
                    End If

                    pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSelO) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter



                Case GridA.Name
                    '---- NO PERMITIR SELECCIONAR SI NO TIENE STOCK ---------
                    If CGridA.Text(pFila, vCStockA) = "1" Then Exit Sub
                    '--------------------------------------------------------

                    If CGridA.Text(pFila, vCSelValorA) = "1" Then
                        CGridA.Text(pFila, vCSelValorA) = "0"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelA) = imageList1.Images(0)
                    Else
                        CGridA.Text(pFila, vCSelValorA) = "1"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelA) = imageList1.Images(1)
                    End If

                    pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSelA) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Escandallo()

        Try

            sbInicializacionGrid(CGridE)

            CGridE.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridE.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridE.Tabla = GridEsc
            CGridE.Forma = Me
            CGridE.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                   0       1        2          3          4          5
            'CGridE.Titulos = "Referencia|Descripción|Cantidad|Stock|StockActual"
            CGridE.Titulos = "Stock|Cantidad|Referencia|Descripción|StockActual|Costo"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3            
            CGridE.NumCar = "003008015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0                    1                                2 3            
            CGridE.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridE.Alinear = "2100"
            CGridE.AlinearCab = "2200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridE.TipoCampo = "ANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridE.NumCol = 6
            CGridE.ColInvisible = 2

            CGridE.Config_Grid()

            GridEsc.ExtendLastCol = True
            GridEsc.ScrollBars = ScrollBars.Vertical

            CGridE.ListaDeImagenes(vCStockE, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Opcionales()

        Try

            sbInicializacionGrid(CGridO)

            CGridO.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridO.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridO.Tabla = GridO
            CGridO.Forma = Me
            CGridO.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                 0   1       2        3           4          5          6
            CGridO.Titulos = " |Stock|Cantidad|Referencia|Descripción|SelecValor|StockActual"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            'CGridO.NumCar = "020040006001001"
            CGridO.NumCar = "003001006015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                    2                                3 4
            CGridO.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridO.Alinear = "22100"
            CGridO.AlinearCab = "22200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridO.TipoCampo = "AANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridO.NumCol = 7
            CGridO.ColInvisible = 2

            CGridO.Config_Grid()

            GridO.ExtendLastCol = True
            GridO.ScrollBars = ScrollBars.Vertical

            CGridO.ListaDeImagenes(vCSelO, imageList1)
            CGridO.ListaDeImagenes(vCStockO, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Adicionales()

        Try

            sbInicializacionGrid(CGridA)

            CGridA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridA.Tabla = GridA
            CGridA.Forma = Me
            CGridA.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                 0   1       2         3          4         5          6           7 
            CGridA.Titulos = " |Stock|Cantidad|Referencia|Descripción|SelecValor|StockActual|Costo"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4
            'CGridA.NumCar = "020040006001001"
            CGridA.NumCar = "003001006015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias            
            '                    0 1                    2                                3 4            
            CGridA.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridA.Alinear = "22100"
            CGridA.AlinearCab = "22200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridA.TipoCampo = "AANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridA.NumCol = 8
            CGridA.ColInvisible = 3

            CGridA.Config_Grid()

            GridA.ExtendLastCol = True
            GridA.ScrollBars = ScrollBars.Vertical

            CGridA.ListaDeImagenes(vCSelA, imageList1)
            CGridA.ListaDeImagenes(vCStockA, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLeerPedido(pAñoTabla As Short, pId As Integer)

        Dim vSQLDes As String = ""
        Dim vSQLFechaEsc As String = "" 'fecha del escandallo
        Dim vSQLFechaPed As String = "" 'fecha del pedido
        Dim vSQL As String = ""
        Dim vReg As DataRow

        '======================================================================================================================
        'LEER LINEA PEDIDO
        '======================================================================================================================
        Dim vNombreTablaCab As String = "[" & vCodEmpre & pAñoTabla & fnQuitarEmpresaAñoTabla(lsTablas(iCPCli).Tabla) & "]"
        Dim vNombreTablaDet As String = "[" & vCodEmpre & pAñoTabla & fnQuitarEmpresaAñoTabla(lsTablas(iDPCli).Tabla) & "]"

        Try
            vSQLFechaPed = "isnull((select Fecha FROM " & vNombreTablaCab & " WHERE año=d.año and serie=d.serie and numero=d.numero),'0') as FechaPedido"
            vSQL = "SELECT año, serie, numero,linea,referencia,descripcion, " & vSQLFechaPed & ",unidades from " & vNombreTablaDet & " d where id=" & pId

            vReg = lsTablas(iCOF).LeerRegistro_GetRow(vSQL)

            If IsNothing(vReg) = True Then
                sbERRORES(lsTablas(iCOF), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If

            pnPedido.Text = vReg("año") & "-" & vReg("serie") & "-" & vReg("numero")
            pnPedido.Tag = vReg("linea")
            pnFechaHora.Text = fnValidaFecha(vReg("FechaPedido"), SentidoFecha.F_Leer)
            pnReferencia.Text = vReg("referencia")
            pnReferencia.Tag = vReg("referencia")
            pnDescripcion.Text = vReg("Descripcion")
            pnCantidad.Text = SDbl(vReg("unidades"))
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '======================================================================================================================



        sbLeerOpcionalesAdicionales(SDbl(pnCantidad.Text))

        sbLeerEscandalloModelos()


    End Sub

    Private Sub sbLeerEscandalloModelos()
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LOS DIFERENTES MODELOS DE ESCANDALLOS
        '========================================================================
        cmbModelos.Items.Clear()

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = fnSQLModelosEscandallo(pnReferencia.Text)
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    cmbModelos.Items.Add(lsTablas(iAux1).Lector("modelo"))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))
        '========================================================================



        '========================================================================
        'LEER EL ESCANDALLO DE FECHA MAS RECIENTE
        '========================================================================
        If cmbModelos.Items.Count > 0 Then
            cmbModelos.SelectedIndex = 0
            sbLeerEscandallo(SDbl(pnCantidad.Text))
        End If
        '========================================================================

    End Sub


    Private Sub sbLeerEscandallo(pUnidades As Double)
        Dim vLineaGrid As Short = 0

        '======================================================================================================================
        'LEER ESCANDALLO
        '======================================================================================================================
        CGridE.Borra_Grid()
        GridEsc.Rows = 1000000
        GridEsc.BeginUpdate()

        vFechaEsc = 0
        vLineaGrid = 0

        Try

            vSQL = fnSQLEscandalloReferencia(cmbModelos.Text, pnReferencia.Tag)

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridEsc(vLineaGrid, vCRefE) = lsTablas(iCOF).Lector("RefEscandallo")
                    GridEsc(vLineaGrid, vCDesE) = lsTablas(iCOF).Lector("Descripcion")
                    GridEsc(vLineaGrid, vCCanE) = lsTablas(iCOF).Lector("Cantidad") * pUnidades
                    GridEsc(vLineaGrid, vCStockActualE) = "0" 'stock actual
                    GridEsc(vLineaGrid, vCCtoE) = lsTablas(iCOF).Lector("costo") 'costo
                    CGridE.Text(vLineaGrid, vCStockE) = "0" 'icono stock

                    '---- comprobar si el articulo tiene control de stock ---------------------------------------
                    If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                        Dim vStockReservadoFab As Double = fnReservadoFabricacion(lsTablas(iCOF).Lector("RefEscandallo")) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E) 'D3-154
                        GridEsc(vLineaGrid, vCStockActualE) = fnDameStock(lsTablas(iCOF).Lector("RefEscandallo"))
                        If SDbl(GridEsc(vLineaGrid, vCStockActualE)) - SDbl(GridEsc(vLineaGrid, vCCanE)) - vStockReservadoFab < 0 Then
                            CGridE.Text(vLineaGrid, vCStockE) = "1"
                        Else
                            CGridE.Text(vLineaGrid, vCStockE) = "0"
                        End If
                    End If
                    '--------------------------------------------------------------------------------------------

                    vFechaEsc = lsTablas(iCOF).Lector("fecha")
                    vModeloEsc = lsTablas(iCOF).Lector("Modelo")
                Loop
            End If

            GridEsc.EndUpdate()
            GridEsc.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iCOF).Lector_Cerrar()
        '======================================================================================================================

    End Sub

    Private Sub sbLeerOpcionalesAdicionales(pUnidades As Double)
        Dim vLineaGrid As Short = 0

        '======================================================================================================================
        'LEER OPCIONALES
        '======================================================================================================================
        CGridO.Borra_Grid()
        GridO.Rows = 1000000
        GridO.BeginUpdate()

        vLineaGrid = 0

        Try

            vSQL = fnSQLOpcionalesReferencia(pnReferencia.Tag)

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridO(vLineaGrid, vCRefO) = lsTablas(iCOF).Lector("RefOpcional")
                    GridO(vLineaGrid, vCDesO) = lsTablas(iCOF).Lector("Descripcion")
                    GridO(vLineaGrid, vCCanO) = lsTablas(iCOF).Lector("Cantidad") * pUnidades
                    GridO(vLineaGrid, vCStockActualO) = "0" 'stock actual
                    CGridO.Text(vLineaGrid, vCStockO) = "0" 'icono stock
                    GridO(vLineaGrid, vCSelValorO) = "0" 'valor check
                    CGridO.Text(vLineaGrid, vCSelO) = "0" 'icono check

                    '---- comprobar si el articulo tiene control de stock --------------------------------------------
                    If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                        Dim vStockReservadoFab As Double = fnReservadoFabricacion(lsTablas(iCOF).Lector("RefOpcional")) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E) 'D3-154
                        GridO(vLineaGrid, vCStockActualO) = fnDameStock(lsTablas(iCOF).Lector("RefOpcional"))
                        If SDbl(GridO(vLineaGrid, vCStockActualO)) - SDbl(GridO(vLineaGrid, vCCanO)) - vStockReservadoFab < 0 Then
                            CGridO.Text(vLineaGrid, vCStockO) = "1"
                        Else
                            CGridO.Text(vLineaGrid, vCStockO) = "0"
                        End If
                    End If
                    '-------------------------------------------------------------------------------------------------
                Loop
            End If

            GridO.EndUpdate()
            GridO.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iCOF).Lector_Cerrar()
        '======================================================================================================================



        '======================================================================================================================
        'LEER ADICIONALES
        '======================================================================================================================
        CGridA.Borra_Grid()
        GridA.Rows = 1000000
        GridA.BeginUpdate()

        vLineaGrid = 0

        Try

            vSQL = fnSQLAdicionalesReferencia(pnReferencia.Tag)

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridA(vLineaGrid, vCRefA) = lsTablas(iCOF).Lector("RefAdicional")
                    GridA(vLineaGrid, vCDesA) = lsTablas(iCOF).Lector("Descripcion")
                    GridA(vLineaGrid, vCCanA) = lsTablas(iCOF).Lector("Cantidad") * pUnidades
                    GridA(vLineaGrid, vCCtoA) = lsTablas(iCOF).Lector("Costo")
                    GridA(vLineaGrid, vCStockActualA) = "0" 'stock actual
                    CGridA.Text(vLineaGrid, vCStockA) = "0" 'icono stock
                    GridA(vLineaGrid, vCSelValorA) = "0" 'valor check
                    CGridA.Text(vLineaGrid, vCSelA) = "0" 'icono check

                    '---- comprobar si el articulo tiene control de stock --------------------------------------------
                    If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                        GridA(vLineaGrid, vCStockActualA) = fnDameStock(lsTablas(iCOF).Lector("RefAdicional"))
                        If SDbl(GridA(vLineaGrid, vCStockActualA)) - SDbl(GridA(vLineaGrid, vCCanA)) < 0 Then
                            CGridA.Text(vLineaGrid, vCStockA) = "1"
                        Else
                            CGridA.Text(vLineaGrid, vCStockA) = "0"
                        End If
                    End If
                    '-------------------------------------------------------------------------------------------------
                Loop
            End If

            GridA.EndUpdate()
            GridA.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iCOF).Lector_Cerrar()
        '======================================================================================================================

    End Sub

    Private Sub cmbModelos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbModelos.SelectedIndexChanged

        If vLoad = True Then Exit Sub

        Try

            sbLeerEscandallo(SDbl(pnCantidad.Text))

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

End Class
