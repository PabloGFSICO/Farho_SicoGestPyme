Public Class frmConsultaHistoricoOF

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim peF2Art As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================
    'Declaraciones para Grid ORDENES
    '================================================    
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCFec As Short = 0 'Col. Fecha OF
    Dim vCHor As Short = 1 'Col. HoraOF
    Dim vCNOrd As Short = 2 'Col. Nº orden
    Dim vCCli As Short = 3 'Col. cliente - Nombre
    Dim vCRef As Short = 4 'Col. Referencia
    Dim vCDesArt As Short = 5 'Col. Descripcion
    Dim vCCan As Short = 6 'Col. Cantidad
    Dim vCId As Short = 7 'Col. Id
    Dim vCTP As Short = 8 'Col. TipoProducto    
    '================================================

    '================================================
    'Declaraciones para Grid Detalle
    '================================================    
    Dim CGridDet As New SicoClasesNET2013.clsGrid()
    Dim vCNSerieD As Short = 0 'Col. NSerie
    Dim vCFFabD As Short = 1 'Col. Fecha fabricacion
    Dim vCHoraFabD As Short = 2 'Col. Hora Fabricacion
    Dim vCIdD As Short = 3 'col. Id

    Private Structure strCamposDetalle
        Dim NSerie As String
        Dim FechaFab As String
        Dim HoraFab As String
    End Structure
    Dim vCamposDetalle As strCamposDetalle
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
                Case 0 'referencia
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
                Case 0 'referencia
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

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
            Case 0 'referencia
                'If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*"
                    pnDesArticulo.Text = "( * = Todas las referencias )"
                    Exit Sub
                End If

                pnDesArticulo.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesArticulo.Text = ""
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

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Ejecutar consulta
                    If IsDate(aFec(0).Text) = False Then aFec(0).Text = Now.Date
                    If IsDate(aFec(1).Text) = False Then aFec(1).Text = Now.Date

                    sbLeerOrdenes()



                Case 1 'consultar fabricación nº serie
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 6) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor
                    vTraspasa = GDet.get_TextMatrix(GDet.Row, vCNSerieD)
                    AbreForm(frmInfConsultaFabricacion, False, Me)
                    Cursor = Cursors.Default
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

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGridOrdenes()
        sbConfiguraTitulosGridDetalle()
        sbConfiguraTitulosGridRecepciones()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid Detalle (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GridDetalle_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GDet.AfterRowColChange

        'Try

        '    If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

        '    If GDet.get_TextMatrix(e.NewRange.r1, vCRefD) <> "" Then
        '        sbLeerRecepciones()
        '    Else
        '        CGridRec.Borra_Grid()
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try

    End Sub

    Private Sub GridDetalle_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles GDet.MouseMove

        'If GDet.MouseCol = vCSit Then
        '    Select Case CGridDet.Text(GDet.MouseRow, vCSitD).ToString
        '        Case "0" 'En curso
        '            ToolTip1.Show("   En Curso  ", GDet)

        '        Case "1" 'recibido
        '            ToolTip1.Show("   Recibida  ", GDet)

        '        Case "2" 'anulado
        '            ToolTip1.Show("   Anulada  ", GDet)
        '    End Select
        'Else
        '    ToolTip1.Hide(GDet)
        'End If

    End Sub

#End Region

#Region "Grid Pedidos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        sbLeerOrdenes()

    End Sub

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GPed.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GPed.get_TextMatrix(e.NewRange.r1, vCNOrd) <> "" And (GPed.get_TextMatrix(e.NewRange.r1, vCTP) = strTiposProductosConstantes.cProductoTerminado Or GPed.get_TextMatrix(e.NewRange.r1, vCTP) = strSubTiposProductosConstantes.cCarenado) Then
                tpDetalle.Parent = Tab
                Tab.TabPages(1).Text = "Detalle (" & GPed.get_TextMatrix(GPed.Row, vCNOrd) & ")"
            Else
                tpDetalle.Parent = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPedidos_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles GPed.MouseMove

        'If GPed.MouseCol = vCSit Then
        '    Select Case CGridPed.Text(GPed.MouseRow, vCSit).ToString
        '        Case "0" 'En curso
        '            ToolTip1.Show("   En Preparación  ", GPed)

        '        Case "1" 'recibido
        '            ToolTip1.Show("   Recibido  ", GPed)

        '        Case "2" 'anulado
        '            ToolTip1.Show("   Anulado  ", GPed)

        '        Case "3" 'En curso
        '            ToolTip1.Show("   En Curso  ", GPed)

        '    End Select
        'Else
        '    ToolTip1.Hide(GPed)
        'End If

    End Sub

#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Try

            Select Case Tab.SelectedIndex
                Case 0 'pedidos
                    GPed.Focus()

                Case 1 'detalle                    
                    sbLeerDetalle(GPed.get_TextMatrix(GPed.Row, vCNOrd), GPed.get_TextMatrix(GPed.Row, vCTP))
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
            '                      0        1           2      3
            CGridDet.Titulos = "Nº Serie|Fecha Fab.|Hora Fab.|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2
            CGridDet.NumCar = "015010005"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1 2
            CGridDet.Decimales = "000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012
            CGridDet.Alinear = "022"
            CGridDet.AlinearCab = "022"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012
            CGridDet.TipoCampo = "AAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDet.NumCol = 4
            CGridDet.ColInvisible = 1

            CGridDet.Config_Grid()

            'CGridDet.ListaDeImagenes(vCSitD, imageList1)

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

    Private Sub sbConfiguraTitulosGridOrdenes()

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
            '                     0     1      2       3         4          5         6     7*       8*    
            CGridPed.Titulos = "Fecha|Hora|Nº Orden|Cliente|Referencia|Descripción|Cantidad|Id|TipoProducto"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5  6
            CGridPed.NumCar = "012007016040020040008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2 3 4 5                   6
            CGridPed.Decimales = "000000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   0123456
            CGridPed.Alinear = "2200001"
            CGridPed.AlinearCab = "2200001"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     0123456
            CGridPed.TipoCampo = "FAAAAAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 9
            CGridPed.ColInvisible = 2

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGridPed.ColorLineaPar = Color.White
            CGridPed.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------          

            CGridPed.Config_Grid()

            'CGridPed.ListaDeImagenes(vCSit, imageList1)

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

            'GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCSit, GPed.Rows - 1, vCSit) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            GPed.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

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

    Private Sub sbLeerDetalle(pNumeroOF As String, pTipoArt As String)
        Dim vLineaGrid As Integer = 0
        Dim vSQL As String = ""

        Select Case pTipoArt
            Case strTiposProductosConstantes.cProductoTerminado 'emisor
                vSQL = "select * from " & lsTablas(iEmi).Tabla_Parseada & " where numeroOF='" & pNumeroOF & "' order by Fecha_Fab,Hora_Fab,id"

                With vCamposDetalle
                    .NSerie = "NSerie"
                    .FechaFab = "Fecha_Fab"
                    .HoraFab = "Hora_Fab"
                End With

            Case strSubTiposProductosConstantes.cCarenado 'carenado
                vSQL = "select * from " & lsTablas(iCar).Tabla_Parseada & " where numeroOF='" & pNumeroOF & "' order by FechaFabricacion,HoraFabricacion,id"

                With vCamposDetalle
                    .NSerie = "NSerie"
                    .FechaFab = "FechaFabricacion"
                    .HoraFab = "HoraFabricacion"
                End With

        End Select

        CGridDet.Borra_Grid()
        GDet.ScrollBars = ScrollBars.None
        GDet.EndUpdate()
        GDet.Rows = 100000
        GDet.BeginUpdate()

        fnAbreTablaAuxLocal(lsTablasLocal(iAux2), iEmi)

        Try

            lsTablasLocal(iAux2).Lector_Cargar(vSQL)
            If IsNothing(lsTablasLocal(iAux2).Lector) = False Then
                Do Until lsTablasLocal(iAux2).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    GDet(vLineaGrid, vCNSerieD) = lsTablasLocal(iAux2).Lector(vCamposDetalle.NSerie)
                    GDet(vLineaGrid, vCFFabD) = lsTablasLocal(iAux2).Lector(vCamposDetalle.FechaFab)
                    GDet(vLineaGrid, vCHoraFabD) = lsTablasLocal(iAux2).Lector(vCamposDetalle.HoraFab)
                    GDet(vLineaGrid, vCIdD) = lsTablasLocal(iAux2).Lector("id")

                    ' GDet(vLineaGrid, vCSitD) = IIf(vReaderSQL("situacion") = 0, "", vReaderSQL("situacion"))

                    'GDet.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSitD) = imageList1.Images(CInt(vReaderSQL("situacion")))
                    'GDet.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSitD) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablasLocal(iAux2).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux2))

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

    End Sub

    Private Sub sbLeerOrdenes()
        Dim vLineaGrid As Short = 0
        Dim vSQLDesArticulo As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=c.referencia),'<<REFERENCIA NO ENCONTRADA>>') AS DesArticulo"
        Dim vSQL As String = ""
        Dim vFiltroReferencia As String = ""
        Dim vOrder As String = " ORDER BY FechaOF,HoraOF"

        '===================================================================
        'FILTRO referencia
        '===================================================================
        If aAlf(0).Text.Substring(0, 1) <> "*" Then 'una referencia        
            vFiltroReferencia = " AND Referencia='" & aAlf(0).Text & "'"
        End If
        '===================================================================

        Dim vReaderSQL As SqlClient.SqlDataReader

        CGridPed.Borra_Grid()
        GPed.ScrollBars = ScrollBars.None
        GPed.EndUpdate()
        GPed.Rows = 100000
        GPed.BeginUpdate()

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iCOF)

        For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
            Dim vTablaCOF As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"

            If fnExisteTabla(vTablaCOF) = True Then 'Comprobar si existe la tabla
                vSQL = "SELECT *," & vSQLDesArticulo & " FROM " & vTablaCOF & " c WHERE FechaOF>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND FechaOF<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & vFiltroReferencia & vOrder

                Try
                    vReaderSQL = lsTablasLocal(iAux1).SeleccionarSQLaDataReader(vSQL)
                    If IsNothing(vReaderSQL) = False Then
                        Do Until vReaderSQL.Read = False
                            vLineaGrid = vLineaGrid + 1
                            GPed(vLineaGrid, vCFec) = fnValidaFecha(vReaderSQL("fechaOF"), SentidoFecha.F_Leer)
                            GPed(vLineaGrid, vCHor) = vReaderSQL("HoraOF")
                            GPed(vLineaGrid, vCNOrd) = vReaderSQL("NumeroOF")
                            GPed(vLineaGrid, vCCli) = vReaderSQL("NombreCliente")
                            GPed(vLineaGrid, vCDesArt) = vReaderSQL("DesArticulo")
                            GPed(vLineaGrid, vCCan) = vReaderSQL("Cantidad")
                            GPed(vLineaGrid, vCId) = vReaderSQL("Id")
                            GPed(vLineaGrid, vCTP) = vReaderSQL("TipoProducto")
                            GPed(vLineaGrid, vCRef) = vReaderSQL("referencia")
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

                If IsNothing(vReaderSQL) = False Then
                    If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
                End If
            End If
        Next

        fnCierraTablaAux(lsTablasLocal(iAux1))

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

    End Sub

    Private Sub sbLeerRecepciones()
        'Dim vLineaGrid As Integer = 0
        'Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iDRec).SeleccionarSQLaDataReader("SELECT Numero,Unidades,FechaRecep FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE NumPedido='" & GPed(GPed.Row, vCNPed) & "' AND LineaPedido=" & CInt(GDet(GDet.Row, vCLinD)) & " order by numero")

        'CGridRec.Borra_Grid()
        'GRec.ScrollBars = ScrollBars.None
        'GRec.EndUpdate()
        'GRec.Rows = 100000
        'GRec.BeginUpdate()

        'Try
        '    If IsNothing(vReaderSQL) = False Then
        '        Do Until vReaderSQL.Read = False
        '            vLineaGrid = vLineaGrid + 1
        '            GRec(vLineaGrid, vCDocR) = vReaderSQL("numero")
        '            GRec(vLineaGrid, vCRefR) = GDet(GDet.Row, vCRefD)
        '            GRec(vLineaGrid, vCDesR) = GDet(GDet.Row, vCDesD)
        '            GRec(vLineaGrid, vCRecR) = IIf(vReaderSQL("unidades") = 0, "", vReaderSQL("unidades"))
        '            GRec(vLineaGrid, vCFecR) = IIf(vReaderSQL("FechaRecep") = 0, Nothing, fnValidaFecha(vReaderSQL("FechaRecep"), SentidoFecha.F_Leer))
        '        Loop

        '        vReaderSQL.Close()
        '        GRec.EndUpdate()

        '        If CGridRec.NumLineas > vLineaGrid + 1 Then
        '            GRec.Rows = CGridRec.NumLineas
        '        Else
        '            GRec.Rows = vLineaGrid + 1
        '        End If

        '        '---- scroll -------------------------
        '        If GRec.Rows > CGridRec.NumLineas Then
        '            GRec.ScrollBars = ScrollBars.Vertical
        '        End If
        '        '------------------------------------

        '        GRec.Row = 1
        '    End If
        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try

        'If IsNothing(vReaderSQL) = False Then
        '    If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
        'End If

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGridPed.Borra_Grid()
            tpDetalle.Parent = Nothing

            'CGridDet.Borra_Grid()
            'CGridRec.Borra_Grid()
            pnDesArticulo.Text = "( * = Todas las referencias )"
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

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso a este form
        fnMira_Acceso(eTipoAcceso.Acceso, 16, 7)

    End Sub

#End Region

End Class
