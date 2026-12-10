
Public Class frmImportarPedidoPro

#Region "Definiciones"
    Dim StyloGris As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    Dim vNLinea As Integer = 0

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aChkG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.CheckBox.SicoCheck)    
    '================================================

    '================================================
    ''Declaraciones para Grid
    '================================================        
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    '---- Indices de columnas -----------------------
    Dim vCRef As Integer = 1 'Columna Referencia
    Dim vCUniP As Integer = 2 'Columna unidades pedidas
    Dim vCUniR As Integer = 3 'Columna unidades recibidas
    Dim vCNula As Integer = 4 'Columna Nula (utilizada para el espaciado)
    Dim vCAl As Integer = 5 'Columna almacen
    Dim vCUniRe As Integer = 6 'Columna unidades recepcionadas
    Dim vCPre As Integer = 7  'Columna Precio
    Dim vCDt1 As Integer = 8  'Columna %Dt1
    Dim vCDt2 As Integer = 9  'Columna %Dt2
    Dim vCDt3 As Integer = 10 'Columna %Dt3
    Dim vCDt4 As Integer = 11 'Columna %Dt4
    Dim vCNetU As Integer = 12 'Columna Neto unitario
    Dim vCTot As Integer = 13 'Columna Total
    Dim vCX As Integer = 14 'Columna cerrar linea    
    Dim vCId As Integer = 15 'Columna Id
    Dim vCDes As Integer = 16 'Columna Descripción
    Dim vCLPed As Integer = 17 'línea del pedido
    Dim vCTra As Integer = 18 'Trazabilidad
    Dim vCLot As Integer = 19 'Lote
    Dim vCFCad As Integer = 20 'Fecha Cad
    Dim vCRefpro As Integer = 21 ' Referencia Proveedor
    '------------------------------------------------

    '---- Indices de los controles ------------------
    Dim IdxRef As Integer = 0 'Referencia
    Dim IdxUniP As Integer = 0 'unidades pedidas
    Dim IdxUniR As Integer = 1 'unidades recibidas
    Dim IdxNula As Integer = 1 'nula
    Dim IdxAl As Integer = 2 'Almacén
    Dim IdxUniRe As Integer = 2 'unidades recepcionadas
    Dim IdxPre As Integer = 3 'precio    
    Dim IdxDt1 As Integer = 4 '%Dto 1
    Dim IdxDt2 As Integer = 5 '%Dto 2
    Dim IdxDt3 As Integer = 6 '%Dto 3
    Dim IdxDt4 As Integer = 7 '%Dto 4
    Dim IdxNetU As Integer = 8 'Neto Unitario
    Dim IdxTot As Integer = 9 'total
    Dim IdxX As Integer = 0 'cerrar linea    
    '------------------------------------------------


#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            AddHandler AlfG.Enter, AddressOf Me.aAlfG_SicoText_Enter
            AddHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown            
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            AddHandler NumG.Enter, AddressOf Me.aNumG_Enter
            AddHandler NumG.SicoText_OnLostFocus, AddressOf Me.aNumG_SicoText_OnLostFocus
        Next

        aBtnG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnG", Me)
        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            AddHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

        aChkG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.CheckBox.SicoCheck)("ChkG", Me)
        For Each ChkG As SicontrolesWindowsNET.CheckBox.SicoCheck In aChkG
            AddHandler ChkG.SicoCheck_GotFocus, AddressOf Me.aChkG_SicoCheck_GotFocus            
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            RemoveHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            RemoveHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            RemoveHandler AlfG.Enter, AddressOf Me.aAlfG_SicoText_Enter
            RemoveHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown            
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG                        
            RemoveHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            RemoveHandler NumG.Enter, AddressOf Me.aNumG_Enter
            RemoveHandler NumG.LostFocus, AddressOf Me.aNumG_SicoText_OnLostFocus
        Next

        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            RemoveHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

        For Each ChkG As SicontrolesWindowsNET.CheckBox.SicoCheck In aChkG
            RemoveHandler ChkG.SicoCheck_GotFocus, AddressOf Me.aChkG_SicoCheck_GotFocus
        Next

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick
        Dim vDatosFila As String = ""

        Try

            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                                                                               
                    For vLinea As Short = 1 To sv.Maximum
                        If CGrid.Value(vLinea, vCUniRe) <> 0 Then 'comprobar si tiene cantidad recepcionada para importar la línea
                            vDatosFila = vbTab 'columna fija de la grid
                            For vCol As Short = 1 To CGrid.NumCol - 1
                                'vDatosFila = vDatosFila & Grid(vLinea, vCol)
                                vDatosFila = vDatosFila & CGrid.Text(vLinea, vCol)
                                If vCol < CGrid.NumCol - 1 Then vDatosFila = vDatosFila & vbTab
                            Next
                            vDatosFila = vDatosFila & vbTab & pnañoPedido.Text & vbTab & pnNPedido.Text  'poner año del pedido y nº pedido (serie-numero) en las ultimas columnas
                            vTraspasaGrid.AddItem(vDatosFila)
                        End If
                    Next

                    Close()

                Case 1 'SALIR                                                    
                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            

            '---- tamaño Form -----------------------
            If My.Computer.Screen.WorkingArea.Height > 800 Then 'no poner más alto de 800 (queda demasiado alta)
                Me.Height = 800
            Else
                Me.Height = My.Computer.Screen.WorkingArea.Height
            End If            
            '----------------------------------------

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            pnNPedido.Text = vTraspasa
            pnañoPedido.Text = vTraspasa1 'año pedido
            pnNPedido.Tag = vTraspasa1 'año pedido
            vTraspasa = "" : vTraspasa1 = ""
            vDestinoOfertas = ""
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Try

            sbConfiguraTitulosGrid()

            vTraspasaGrid.Rows = 0
            vTraspasaGrid.Cols = Grid.Cols + 2 '(+2 = año pedido y nº pedido)

            CentraForm()

            sbLeerPedido(pnNPedido.Text.Substring(0, 3), pnNPedido.Text.Substring(4), pnañoPedido.Text)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False
        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case vIndice
                Case IdxAl 'almacen
                    If aAlfG(vIndice).FocoSiguiente <> aNumG(IdxUniRe).hWnd Then Exit Sub
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Text = vConfig.AlmacenDef
                    aAlfG(vIndice).Text = aAlfG(vIndice).Text.PadLeft(2, "0")

                    If lsTablas(iAlm).GetEqual("Codigo='" & aAlfG(vIndice).Text & "'") = False Then
                        aAlfG(vIndice).Text = ""
                        aAlfG(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        If fnCamposObligatoriosOK(Me, aAlfG(vIndice).hWnd, aAlfG(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub aAlfG_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

    End Sub

    Private Sub aAlfG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case e.KeyCode
                Case 33 'RePag
                    CGrid.LineaAtras()

                Case 34 'AvPág
                    CGrid.LineaAlante()

                Case 35 'Fin
                    sv.Value = sv.Maximum

                Case 36 'Inicio
                    sv.Value = 1

                Case 45 'Insert

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aChkG_SicoCheck_GotFocus(sender As Object, e As System.EventArgs)

        vIndice = aChkG.Index(sender)

    End Sub

    Private Sub aNumG_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            Case IdxDt2, IdxDt3, IdxDt4
                If aNumG(vIndice - 1).Value = 0 And aNumG(vIndice).FocoAnterior = aNumG(vIndice - 1).hWnd Then
                    aChkG(IdxX).Focus()
                    Exit Sub
                End If
        End Select

    End Sub

    Private Sub aNumG_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            Case IdxUniRe, IdxPre, IdxDt1, IdxDt2, IdxDt3, IdxDt4
                sbCalcularTotalLinea()
        End Select

    End Sub

    Private Sub aNumG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Try

            '---- Comprobar si la linea esta completa ----------
            If vIndice = IdxUniRe Then
                If aNumG(vIndice).Value >= CGrid.Value(sv.Value, vCUniP) - CGrid.Value(sv.Value, vCUniR) Then 'Unidades Recepcion >= Unidades Pedidas - Unidades Recibidas
                    aChkG(IdxX).Checked = True
                Else
                    aChkG(IdxX).Checked = False
                End If
            End If
            '----------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnG_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnG.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    sv.Value = 1

                Case 1 'fin
                    sv.Value = sv.Maximum

                Case 2 'RePag                
                    CGrid.LineaAtras()

                Case 3 'AvPag
                    CGrid.LineaAlante()

                Case 4 'Insert

                Case 5 'Sup

                Case 6 'Totalizar
                    FocoG.Focus()
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        '---- Almacén ---------------------------------------------------
        If aAlfG(IdxAl).Text = "" Then aAlfG(IdxAl).Text = vConfig.AlmacenDef
        '----------------------------------------------------------------
        '=========================================================================================

        '=========================================================================================
        'COMPROBAR SI TIENE TRAZABILIDAD
        '=========================================================================================
        If Grid(sv.Value, vCTra) = "S" Then
            frmSelecLote.pnReferencia.Text = aAlfG(IdxRef).Text
            frmSelecLote.pnDescripcion.Text = pnDesArticulo.Text

            vLote.Lote = CGrid.Text(sv.Value, vCLot)
            vLote.FechaCad = CGrid.Text(sv.Value, vCFCad)
            AbreForm(frmSelecLote, True)
            frmSelecLote.Dispose()
            If vLote.Lote.Trim <> "" Then
                CGrid.Text(sv.Value, vCLot) = vLote.Lote
                CGrid.Text(sv.Value, vCFCad) = vLote.FechaCad
            End If
        End If
        '=========================================================================================

        Try

            CGrid.BotonGrabarLinea()
            sbCalcularTotalRecepcion()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aAlfG(IdxAl).Focus()

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        Try
            'If vCargandoGrid = True Then Exit Sub

            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click
        aAlfG(IdxAl).Focus()
    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged

        Try
            CGrid.MueveScroll()
            pnDesArticulo.Text = CGrid.Text(sv.Value, vCDes)

            Pndesrefpro.Text = "Ref.Pro: " & " " & CGrid.Text(sv.Value, vCRefpro)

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

            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxLot, iLot, Me.Name) = False Then Exit Function

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCalcularTotalLinea()
        Dim vImpDto As Double = 0
        Dim vImpNetoUni As Double = aNumG(IdxPre).Value  'Importe Neto Unitario

        Try

            '---- APLICAR DESCUENTOS ------------------------------------------------------------------
            'Aplicar %Dto1
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt1).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto

            'Aplicar %Dto2
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt2).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto

            'Aplicar %Dto3
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt3).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto

            'Aplicar %Dto4
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt4).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto
            '-------------------------------------------------------------------------------------------

            aNumG(IdxNetU).Value = vImpNetoUni

            '---- IMPORTE TOTAL LINEA ------------------------------------------------------------------
            aNumG(IdxTot).Value = fnCalculoDecimales(aNumG(IdxUniRe).Value * aNumG(IdxNetU).Value, vDecimales.TotLineaVenta)
            '-------------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCalcularTotalRecepcion()
        Dim vTotalRecepcion As Double = 0

        Try

            For vFila As Integer = 1 To sv.Maximum
                vTotalRecepcion = vTotalRecepcion + SDbl(Grid(vFila, vCTot))
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aNum(1).Value = vTotalRecepcion  'Total Recibido

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Flechas = sv
            CGrid.Boton = FocoG
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaConNumero
            CGrid.AnchoColumnaFija = 30
            CGrid.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGrid)

            CGrid.CtrlTexto = aAlfG
            CGrid.CtrlNumero = aNumG
            CGrid.CtrlCheck = aChkG            

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0
            CGrid.PrimerCheck = 0            

            Dim vNLineas As Integer = Int((pnMedio.Height - Label61.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                     1          2           3       4   5     6       7       8       9      10      11       12      13    14   15    16          17          18       19    20        21
            CGrid.Titulos = "Referencia|Cant.Pedida|Cant.Recibida|| Al |Cantidad|Precio| %Dto. | %Dto. | %Dto. | %Dto. |Neto Uni.|Total|X    |Id|Descripcion|LinPedido|Trazabilidad|Lote|Fecha Cad|Ref.Pro"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                1 2 3 4 5 6 7 8 9 0 1 2 3 4
            CGrid.NumCar = "1510100102101005050505101001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1                      2                                            3                                4 5                          6                                        7                             8 9 0 1                    2                                               3                                 4
            CGrid.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & "02020202" & vDecimales.Costo.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                12345678901234
            CGrid.Alinear = "01102111111112"
            CGrid.AlinearCab = "22222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  12345678901234
            CGrid.TipoCampo = "ANNAANNNNNNNNC"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 21
            CGrid.ColInvisible = 7

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCX, imageList1)

            '---- paneles de cantidades que se utilizan cuando se configuran kg ---------------
            pnPedida.Visible = False
            pnRecibida.Visible = False
            pnRecepcionar.Visible = False
            '----------------------------------------------------------------------------------

            pnDesArticulo.Left = Grid.Left + Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpLeft, 0, 4) - BotoneraG.Left
            Pndesrefpro.Left = pnDesArticulo.Left + pnDesArticulo.Width + 1
            Pndesrefpro.Text = "Ref.Pro:"
            'pnDesArticulo.Width = BotoneraG.Width - pnDesArticulo.Left

            '---- Totales ---------------------------------------
            aNum(0).Left = Grid.Left + Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpLeft, 0, vCTot)
            aNum(0).Width = Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpWidth, 0, vCTot) + 1
            Label61.Left = aNum(0).Left - Label61.Width - 3
            aNum(1).Left = aNum(0).Left
            aNum(1).Width = aNum(0).Width
            Label64.Left = Label61.Left
            '----------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerPedido(pSerie As String, pNumero As String, Vaño As String)
        Dim vLineaGrid As Integer = 0
        Dim vSelectArticulo As String = "(select Trazabilidad from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia) as Trazabilidad"
        Dim vSelectArticulo1 As String = "(select RefProveedor from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia) as RefProveedor"
        Dim vSelectProveedor As String = "(select NombreComercial from " & lsTablas(iPro).Tabla_Parseada & " where codigo=c.proveedor) as DesProveedor"
        Dim vSelectTramitado As String = "(select Nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=c.TramitadoPor) as DesTramitado"
        Dim vSelectFormaPago As String = "(select Nombre from " & lsTablas(iFPa).Tabla_Parseada & " where codigo=c.FormaPago) as DesFormaPago"
        Dim vSelect As String = "select c.fecha, c.proveedor, " & vSelectProveedor & ", c.TramitadoPor, " & vSelectTramitado & ", c.AtencionDe, c.FormaPago, " & vSelectFormaPago & ", c.FechaEntrega as FechaPrevEntrega, c.TipoPortes, c.Observaciones, c.Total, " & vSelectArticulo & "," & vSelectArticulo1 & ", d.* FROM " & lsTablas(iCPPro).Tabla_Parseada & " c, " & lsTablas(iDPPro).Tabla_Parseada & " d WHERE c.serie='" & pSerie & "' AND c.numero='" & pNumero & "' and c.año='" & Vaño & "' AND c.serie=d.serie AND c.numero=d.numero and c.año=d.año ORDER BY d.linea"
        Dim vTotalPedido As Double = 0

        Try

            fnAbreTablaAux(iAux1, iCPPro, Me.Name)

            Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader(vSelect)

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            sv.Maximum = 1
            CGrid.Borra_Grid()

            Try
                If IsNothing(vSQL) = False Then
                    Do Until vSQL.Read = False
                        '==================================================================================================
                        'MOSTRAR LOS DATOS DE CABECERA
                        '==================================================================================================
                        If vLineaGrid = 0 Then
                            pnFecha.Text = fnValidaFecha(vSQL("Fecha"), SentidoFecha.F_Leer)
                            pnProveedor.Text = vSQL("proveedor") & " - " & vSQL("DesProveedor")
                            pnTramitado.Text = vSQL("TramitadoPor") & " - " & vSQL("DesTramitado")
                            pnAAtencion.Text = vSQL("AtencionDe")
                            pnFormaPago.Text = vSQL("FormaPago") & " - " & vSQL("DesFormaPago")
                            pnFechaPrev.Text = fnValidaFecha(vSQL("FechaPrevEntrega"), SentidoFecha.F_Leer)

                            Select Case vSQL("TipoPortes")
                                Case "D"
                                    pnPortes.Text = "Debidos"

                                Case "P"
                                    pnPortes.Text = "Pagados"

                                Case "C"
                                    pnPortes.Text = "Cargo Factura"
                            End Select

                            aMul(0).Text = vSQL("Observaciones")
                            aNum(0).Value = vSQL("Total")
                        End If
                        '==================================================================================================

                        If vSQL("situacion") = "0" Then 'cargar solo líneas pendientes
                            vLineaGrid = vLineaGrid + 1

                            Gridarray(vCRef) = vSQL("Referencia")
                            Gridarray(vCUniP) = vSQL("unidades")
                            Gridarray(vCUniR) = vSQL("uniRecep")
                            Gridarray(vCUniRe) = vSQL("unidades") - vSQL("uniRecep") 'unidades a recepcionar
                            Gridarray(vCAl) = vConfig.AlmacenDef
                            Gridarray(vCPre) = vSQL("precio")
                            Gridarray(vCDt1) = vSQL("dto1")
                            Gridarray(vCDt2) = vSQL("dto2")
                            Gridarray(vCDt3) = vSQL("dto3")
                            Gridarray(vCDt4) = vSQL("dto4")
                            Gridarray(vCNetU) = vSQL("NetoUnitario")
                            Gridarray(vCTot) = vSQL("TotalLinea")
                            Gridarray(vCX) = "1"
                            Gridarray(vCId) = vSQL("Id")
                            Gridarray(vCDes) = vSQL("Descripcion")
                            Gridarray(vCLPed) = vSQL("Linea")
                            Gridarray(vCTra) = vSQL("trazabilidad") & ""
                            Gridarray(vCLot) = ""
                            Gridarray(vCFCad) = ""
                            Gridarray(vCRefpro) = vSQL("RefProveedor") & ""

                            vTotalPedido = vTotalPedido + vSQL("TotalLinea")

                            CGrid.CargaLineas(Gridarray, vLineaGrid)
                        End If
                    Loop

                    vSQL.Close()
                    vSQL = Nothing

                    CGrid.FinCargaLineas(vLineaGrid)
                    CGrid.RefrescarScroll = True
                    CGrid.MaxLineasCaptura = vLineaGrid
                    sv.Value = 1
                    sv.Maximum = vLineaGrid
                Else
                    sbERRORES(lsTablas(iAux1), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        CGrid.Carga_Box()
        pnDesArticulo.Text = CGrid.Text(sv.Value, vCDes)
        Pndesrefpro.Text = "Ref.Pro: " & " " & CGrid.Text(sv.Value, vCRefpro)

        If CGrid.NumLineas > sv.Maximum + 1 Then
            Grid(sv.Maximum + 1, 0) = "" 'quitar el nº de columna fija de la última fila (vacia)
        End If

        aNum(0).Value = vTotalPedido 'total pedido
        aNum(1).Value = vTotalPedido 'total recepcion

        '---- color gris a la columna de separacion -----------------------------
        StyloGris = Grid.Styles.Add("Gris")
        StyloGris.BackColor = Color.Gray
        Rango = Grid.GetCellRange(0, vCNula, Grid.Rows - 1, vCNula)
        Rango.Style = StyloGris
        '------------------------------------------------------------------------

    End Sub

#End Region



End Class
