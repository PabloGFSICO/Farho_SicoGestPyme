Public Class frmConsultaPedidosPro

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos
    Dim peF2Pro As ePermisosEspeciales

    Dim vValorSit As New ComboBox

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short    
    '================================================

    '================================================
    'Declaraciones para Grid Pedidos
    '================================================    
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCCPro As Short = 0 'Col. Codigo Proveedor
    Dim vCPro As Short = 1 'Col. Proveedor
    Dim vCNPed As Short = 2 'Col. Nº Pedido
    Dim vCFec As Short = 3 'Col. Fecha Pedido
    Dim vCFecE As Short = 4 'Col. Fecha Entrega
    Dim vCSit As Short = 5 'Col. Situación
    Dim vCId As Short = 6 'Col. Id
    Dim vCAñoT As Short = 7 'col. Año Tabla
    '================================================

    '================================================
    'Declaraciones para Grid Detalle
    '================================================    
    Dim CGridDet As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Short = 0 'Col. Referencia
    Dim vCDesD As Short = 1 'Col. Descripción
    Dim vCCPedD As Short = 2 'Col. cantidad Pedida
    Dim vCCRecD As Short = 3 'Col. cantidad recibida
    Dim vCSitD As Short = 4 'Col. situación linea    
    Dim vCLinD As Short = 5 'col. nº línea de pedido
    '================================================

    '================================================
    'Declaraciones para Grid Recepciones
    '================================================    
    Dim CGridRec As New SicoClasesNET2013.clsGrid()
    Dim vCDocR As Short = 0 'Col. Documento
    Dim vCRefR As Short = 1 'Col. Referencia
    Dim vCDesR As Short = 2 'Col. Descripcion
    Dim vCRecR As Short = 3 'Col. Cantidad Recibida
    Dim vCFecR As Short = 4 'Col. Fecha recepción
    '================================================

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'proveedor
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
                Case 0 'proveedor
                    If Not peF2Pro.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Pro.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iPro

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
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'proveedor
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iPro).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesProveedor.Text = ""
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
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Ejecutar consulta
                    sbLeerPedidos()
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
            CGridPed = Nothing
            CGridDet = Nothing
            CGridRec = Nothing
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            FocoG.Left = FocoG.Width * -1

            '---- Cargar combo situaciones ---------------------------------------
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("Todas las situaciones") : vValorSit.Items.Add("*")
            aCbo(0).Items.Add("En Preparación") : vValorSit.Items.Add("0")
            aCbo(0).Items.Add("En Curso") : vValorSit.Items.Add("3")
            aCbo(0).Items.Add("Recibido") : vValorSit.Items.Add("1")
            aCbo(0).Items.Add("Anulado") : vValorSit.Items.Add("2")
            '---------------------------------------------------------------------

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGridPedidos()
        sbConfiguraTitulosGridDetalle()
        sbConfiguraTitulosGridRecepciones()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid Detalle (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GridDetalle_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GDet.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GDet.get_TextMatrix(e.NewRange.r1, vCRefD) <> "" Then
                sbLeerRecepciones()
            Else
                CGridRec.Borra_Grid()
            End If

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDetalle_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles GDet.MouseMove

        If GDet.MouseCol = vCSit Then
            Select Case CGridDet.Text(GDet.MouseRow, vCSitD).ToString
                Case "0" 'En curso
                    ToolTip1.Show("   En Curso  ", GDet)

                Case "1" 'recibido
                    ToolTip1.Show("   Recibida  ", GDet)

                Case "2" 'anulado
                    ToolTip1.Show("   Anulada  ", GDet)
            End Select
        Else
            ToolTip1.Hide(GDet)
        End If

    End Sub

#End Region

#Region "Grid Pedidos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        sbLeerPedidos()

    End Sub

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GPed.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GPed.get_TextMatrix(e.NewRange.r1, vCNPed) <> "" Then
                tpDetalle.Parent = Tab
                Tab.TabPages(1).Text = "Detalle (" & GPed.get_TextMatrix(GPed.Row, vCNPed) & ")"
            Else
                tpDetalle.Parent = Nothing
            End If

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPedidos_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles GPed.MouseMove

        If GPed.MouseCol = vCSit Then
            Select Case CGridPed.Text(GPed.MouseRow, vCSit).ToString
                Case "0" 'En curso
                    ToolTip1.Show("   En Preparación  ", GPed)

                Case "1" 'recibido
                    ToolTip1.Show("   Recibido  ", GPed)

                Case "2" 'anulado
                    ToolTip1.Show("   Anulado  ", GPed)

                Case "3" 'En curso
                    ToolTip1.Show("   En Curso  ", GPed)

            End Select
        Else
            ToolTip1.Hide(GPed)
        End If

    End Sub

#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click
        Dim vSplit() As String '0=Serie / 1=Numero pedido
        Dim vAñoPedido() As String '0=año / 1=Numero

        Try

            Select Case Tab.SelectedIndex
                Case 0 'pedidos
                    GPed.Focus()

                Case 1 'detalle
                    vAñoPedido = GPed.get_TextMatrix(GPed.Row, vCNPed).Split("/")
                    vSplit = vAñoPedido(1).Split("-")

                    sbLeerDetalle(vAñoPedido(0), vSplit(0), vSplit(1), GPed.get_TextMatrix(GPed.Row, vCAñoT))
                    GDet.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

    '=======================================================================================================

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

    Private Sub sbConfiguraTitulosGridDetalle()

        Try
            CGridDet.Tabla = GDet
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGridDet.Forma = Me
            CGridDet.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGridPed.LabelCont = BotoneraG
            CGridDet.MostrarCeroEnColumnas = ""
            CGridDet.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridDet)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            Dim vAlto As Integer = Tab.Height - (Tab.ItemSize.Height * 2) - lbRec.Height - GRec.Height
            Dim vNLineas As Integer = Int((vAlto - GDet.get_RowHeight(0)) / GDet.get_RowHeight(1))
            CGridDet.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                        0          1           2            3           4          5     
            CGridDet.Titulos = "Referencia|Descripción|Cant.Pedidas|Cant.Recibida|Situación|LineaPedido"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4
            CGridDet.NumCar = "020050008008001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1                          2                                           3                             4
            CGridDet.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"
            


            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01234
            CGridDet.Alinear = "00112"
            CGridDet.AlinearCab = "22222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01234
            CGridDet.TipoCampo = "AANNA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDet.NumCol = 6
            CGridDet.ColInvisible = 1

            CGridDet.Config_Grid()

            CGridDet.ListaDeImagenes(vCSitD, imageList1)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            GPed.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GDet.Cols - (CGridDet.ColInvisible + 1)
                vAncho = vAncho + GDet.ColumnCollection(i).Width
            Next
            GDet.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridPedidos()

        Try
            CGridPed.Tabla = GPed
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGridPed.Forma = Me
            CGridPed.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGridPed.LabelCont = BotoneraG
            CGridPed.MostrarCeroEnColumnas = ""
            CGridPed.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridPed)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            CGridPed.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0       1        2        3         4          5       6    7
            CGridPed.Titulos = "C.Prov|Proveedor|Nº Pedido|Fecha|Fecha Entrega|Situación|Id|AñoTabla"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5
            CGridPed.NumCar = "008050015012012001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGridPed.Decimales = "000000000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGridPed.Alinear = "202222"
            CGridPed.AlinearCab = "222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGridPed.TipoCampo = "AAAFFA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 8
            CGridPed.ColInvisible = 2

            CGridPed.Config_Grid()

            CGridPed.ListaDeImagenes(vCSit, imageList1)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            GPed.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GPed.Cols - (CGridPed.ColInvisible + 1)
                vAncho = vAncho + GPed.ColumnCollection(i).Width
            Next
            GPed.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

            GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCSit, GPed.Rows - 1, vCSit) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridRecepciones()

        Try
            CGridRec.Tabla = GRec
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGridRec.Forma = Me
            CGridRec.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGridPed.LabelCont = BotoneraG
            CGridRec.MostrarCeroEnColumnas = ""
            CGridRec.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridRec)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            CGridRec.NumLineas = 3



            ' Titulos: Cabeceras de la Grid            
            '                       0          1          2          3           4  
            CGridRec.Titulos = "Documento|Referencia|Descripción|Recibido|Fecha Recepción"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4
            CGridRec.NumCar = "015020050008008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4
            CGridRec.Decimales = "000000000"
            


            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01234
            CGridRec.Alinear = "00012"
            CGridRec.AlinearCab = "22222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01234
            CGridRec.TipoCampo = "AAANF"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridRec.NumCol = 5
            CGridRec.ColInvisible = 0

            CGridRec.Config_Grid()


            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            GRec.ExtendLastCol = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalle(pAñoPedido As String, pSerie As String, pNumero As String, pAñoTabla As String)
        Dim vLineaGrid As Integer = 0
        Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iDPPro).SeleccionarSQLaDataReader("SELECT * FROM [" & vCodEmpre & pAñoTabla & fnQuitarEmpresaAñoTabla(lsTablas(iDPPro).Tabla) & "] WHERE año='" & pAñoPedido & "' AND serie='" & pSerie & "' AND Numero='" & pNumero & "'")

        CGridDet.Borra_Grid()
        GDet.ScrollBars = ScrollBars.None
        GDet.EndUpdate()
        GDet.Rows = 100000
        GDet.BeginUpdate()

        Try
            If IsNothing(vReaderSQL) = False Then
                Do Until vReaderSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GDet(vLineaGrid, vCRefD) = vReaderSQL("referencia")
                    GDet(vLineaGrid, vCDesD) = vReaderSQL("descripcion")

                    GDet(vLineaGrid, vCCPedD) = IIf(vReaderSQL("unidades") = 0, "", vReaderSQL("unidades"))
                    GDet(vLineaGrid, vCCRecD) = IIf(vReaderSQL("uniRecep") = 0, "", vReaderSQL("uniRecep"))

                    ' GDet(vLineaGrid, vCSitD) = IIf(vReaderSQL("situacion") = 0, "", vReaderSQL("situacion"))

                    GDet(vLineaGrid, vCLinD) = vReaderSQL("linea")
                    GDet.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSitD) = imageList1.Images(CInt(vReaderSQL("situacion")))
                    GDet.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSitD) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop

                vReaderSQL.Close()
                GDet.EndUpdate()

                If CGridDet.NumLineas > vLineaGrid + 1 Then
                    GDet.Rows = CGridDet.NumLineas
                Else
                    GDet.Rows = vLineaGrid + 1
                End If

                '---- scroll -------------------------
                If GDet.Rows > CGridDet.NumLineas Then
                    GDet.ScrollBars = ScrollBars.Vertical
                End If
                '------------------------------------

                GDet.Row = 2
                GDet.Row = 1 'se cambia de fila 2 a fila 1 para que salte "AfterRowColChange"
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vReaderSQL) = False Then
            If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
        End If

    End Sub

    Private Sub sbLeerPedidos()
        Dim vLineaGrid As Integer = 0
        Dim vSQLNombrePro As String = "select NombreComercial from " & lsTablas(iPro).Tabla_Parseada & " where codigo=c.Proveedor"
        Dim vSQL As String = ""
        Dim vFiltroSituacion As String = ""
        Dim vFiltroProveedor As String = ""


        Try
            '===================================================================
            'FILTRO SITUACION
            '===================================================================
            If vValorSit.Items(aCbo(0).SelectedIndex).ToString() <> "*" Then
                vFiltroSituacion = " AND Situacion='" & vValorSit.Items(aCbo(0).SelectedIndex).ToString() & "'"
            End If
            '===================================================================



            '===================================================================
            'FILTRO PROVEEDOR
            '===================================================================
            If aAlf(0).Text = "" Then aAlf(0).Text = StrDup(aAlf(0).MaxLength, "*")
            If aAlf(0).Text.Substring(0, 1) = "*" Then 'TODOS LOS PROVEEDORES
                vFiltroProveedor = " ORDER BY Proveedor,Fecha,Serie,Numero"
            Else
                vFiltroProveedor = " AND Proveedor='" & aAlf(0).Text & "' ORDER BY Fecha,Serie,Numero"
            End If
            '===================================================================



            CGridPed.Borra_Grid()
            GPed.ScrollBars = ScrollBars.None
            GPed.EndUpdate()
            GPed.Rows = 100000
            GPed.BeginUpdate()



            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaCPPro As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iCPPro).Tabla) & "]"

                If fnExisteTabla(vTablaCPPro) = True Then
                    vSQL = "SELECT *, (" & vSQLNombrePro & ") as NombreProveedor FROM " & vTablaCPPro & " c WHERE Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " " & vFiltroSituacion & " " & vFiltroProveedor

                    Dim vReaderSQL As SqlClient.SqlDataReader


                    fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iCPPro)

                    Try
                        vReaderSQL = lsTablasLocal(iAux1).SeleccionarSQLaDataReader(vSQL)
                        If IsNothing(vReaderSQL) = False Then
                            Do Until vReaderSQL.Read = False
                                vLineaGrid = vLineaGrid + 1
                                GPed(vLineaGrid, vCCPro) = vReaderSQL("Proveedor")
                                GPed(vLineaGrid, vCPro) = vReaderSQL("NombreProveedor")
                                GPed(vLineaGrid, vCFec) = fnValidaFecha(vReaderSQL("fecha"), SentidoFecha.F_Leer)
                                GPed(vLineaGrid, vCNPed) = vReaderSQL("Año") & "/" & vReaderSQL("Serie") & "-" & vReaderSQL("Numero")
                                GPed(vLineaGrid, vCFecE) = IIf(vReaderSQL("FechaEntrega") = 0, Nothing, fnValidaFecha(vReaderSQL("FechaEntrega"), SentidoFecha.F_Leer))
                                GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSit) = imageList1.Images(CInt(vReaderSQL("situacion")))
                                GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSit) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                                GPed(vLineaGrid, vCId) = vReaderSQL("Id")
                                GPed(vLineaGrid, vCAñoT) = a 'año tabla
                            Loop
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leyendo] [vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try

                    If IsNothing(vReaderSQL) = False Then
                        If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
                        vReaderSQL = Nothing
                    End If
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GPed.EndUpdate()

        If CGridPed.NumLineas > vLineaGrid + 1 Then
            GPed.Rows = CGridPed.NumLineas
        Else
            GPed.Rows = vLineaGrid + 1
        End If

        '---- scroll -------------------------
        If GPed.Rows > CGridPed.NumLineas Then
            GPed.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        GPed.Row = 2
        GPed.Row = 1 'se cambia de fila 2 a fila 1 para que salte "AfterRowColChange" y se cargue el detalle del pedido


        fnCierraTablaAux(lsTablasLocal(iCPPro))

    End Sub

    Private Sub sbLeerRecepciones()
        Dim vLineaGrid As Integer = 0
        Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iDRec).SeleccionarSQLaDataReader("SELECT Numero,Unidades,FechaRecep FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE AnoPedido='" & GPed(GPed.Row, vCNPed).ToString.Split("/")(0) & "' AND NumPedido='" & GPed(GPed.Row, vCNPed).ToString.Split("/")(1) & "' AND LineaPedido=" & CInt(GDet(GDet.Row, vCLinD)) & " order by numero")

        CGridRec.Borra_Grid()
        GRec.ScrollBars = ScrollBars.None
        GRec.EndUpdate()
        GRec.Rows = 100000
        GRec.BeginUpdate()

        Try
            If IsNothing(vReaderSQL) = False Then
                Do Until vReaderSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GRec(vLineaGrid, vCDocR) = vReaderSQL("numero")
                    GRec(vLineaGrid, vCRefR) = GDet(GDet.Row, vCRefD)
                    GRec(vLineaGrid, vCDesR) = GDet(GDet.Row, vCDesD)
                    GRec(vLineaGrid, vCRecR) = IIf(vReaderSQL("unidades") = 0, "", vReaderSQL("unidades"))
                    GRec(vLineaGrid, vCFecR) = IIf(vReaderSQL("FechaRecep") = 0, Nothing, fnValidaFecha(vReaderSQL("FechaRecep"), SentidoFecha.F_Leer))
                Loop

                vReaderSQL.Close()
                GRec.EndUpdate()

                If CGridRec.NumLineas > vLineaGrid + 1 Then
                    GRec.Rows = CGridRec.NumLineas
                Else
                    GRec.Rows = vLineaGrid + 1
                End If

                '---- scroll -------------------------
                If GRec.Rows > CGridRec.NumLineas Then
                    GRec.ScrollBars = ScrollBars.Vertical
                End If
                '------------------------------------

                GRec.Row = 1
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vReaderSQL) = False Then
            If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
        End If

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGridPed.Borra_Grid()
            tpDetalle.Parent = Nothing

            'CGridDet.Borra_Grid()
            'CGridRec.Borra_Grid()
            pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
            aCbo(0).SelectedIndex = 0
            Tab.SelectTab(0)

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 2)

    End Sub

#End Region

End Class
