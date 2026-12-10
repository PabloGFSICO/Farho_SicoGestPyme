
Public Class frmImportarPedidoCli

#Region "Definiciones"
    Dim StyloGris As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange
    Dim vIVA(9) As Double '(codigo IVA) = %IVA
    Dim vNLinea As Integer = 0
    Dim vRegAux As DataRow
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
    Dim vCRef As Short = 1 'Columna Referencia
    Dim vCUniP As Short = 2 'Columna unidades pedidas    
    Dim vCUniR As Short = 3 'Columna unidades servidas    
    Dim vCNula As Short = 4 'Columna Nula (utilizada para el espaciado)
    Dim vCAl As Short = 5 'Columna almacen
    Dim vCUni As Short = 6 'Columna unidades     
    Dim vCPre As Short = 7 'Columna Precio
    Dim vCDt1 As Short = 8 'Columna %Dt1
    Dim vCDt2 As Short = 9 'Columna %Dt1
    Dim vCDt3 As Short = 10 'Columna %Dt1
    Dim vCNetU As Short = 11 'Columna Neto unitario
    Dim vCTot As Short = 12 'Columna Total
    Dim vCX As Short = 13 'Columna cerrar linea    
    Dim vCId As Short = 14 'Columna Id
    Dim vCDes As Short = 15 'Columna Descripción
    Dim vCLPed As Short = 16 'línea del pedido
    Dim vCTra As Short = 17 'Trazabilidad
    Dim vCLot As Short = 18 'Lote
    Dim vCFCad As Short = 19 'Fecha Cad    
    Dim vCIva As Short = 20 'Iva    
    Dim vCTar As Short = 21 'tarifa
    Dim vCPro As Short = 22 'proveedor
    Dim vCFam As Short = 23 'familia
    '------------------------------------------------

    '---- Indices de los controles ------------------
    Dim IdxRef As Short = 0 'Referencia
    Dim IdxUniP As Short = 0 'unidades pedidas    
    Dim IdxUniR As Short = 1 'unidades recibidas    
    Dim IdxNula As Short = 1 'nula
    Dim IdxAl As Short = 2 'Almacén
    Dim IdxUni As Short = 2 'unidades     
    Dim IdxPre As Short = 3 'precio    
    Dim IdxDt1 As Short = 4 '%Dto 1
    Dim IdxDt2 As Short = 5 '%Dto 2
    Dim IdxDt3 As Short = 6 '%Dto 3
    Dim IdxNetU As Short = 7 'Neto Unitario
    Dim IdxTot As Short = 8 'total
    Dim IdxX As Short = 0 'cerrar linea    
    '------------------------------------------------

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            AddHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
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
            RemoveHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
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

        Cursor = Cursors.Default

        Try

            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                                                                               
                    For vLinea As Short = 1 To sv.Maximum
                        If CGrid.Value(vLinea, vCUni) <> 0 Then 'comprobar si tiene cantidad recepcionada para importar la línea
                            vDatosFila = vbTab 'columna fija de la grid
                            For vCol As Short = 1 To CGrid.NumCol - 1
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
            Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
            Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
            Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
            Me.Left = frmMenu.PanelIzquierdo_Ancho + 5
            '----------------------------------------

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            sbCargarIVAS()

            pnNPedido.Text = vTraspasa
            pnañoPedido.Text = vTraspasa1 'año pedido
            pnNPedido.Tag = vTraspasa1 'año pedido
            vTraspasa = "" : vTraspasa1 = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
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

    Private Sub aAlfG_SicoText_OnGotFocus(sender As Object, e As EventArgs)

        vIndice = aAlfG.Index(sender)

        Select Case vIndice

            Case IdxAl

        End Select

    End Sub

    Private Sub aAlfG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case vIndice
                Case IdxAl 'almacen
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
            Case IdxDt1
                If aNumG(vIndice - 1).Value = 0 And aNumG(vIndice).FocoAnterior = aNumG(vIndice - 1).hWnd Then
                    aChkG(IdxX).Focus()
                    Exit Sub
                End If
        End Select

    End Sub

    Private Sub aNumG_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            Case IdxUni, IdxPre, IdxDt1, IdxDt2, IdxDt3
                aNumG(IdxNetU).Value = fnCalcularNetoUnitario(aNumG(IdxPre).Value, aNumG(IdxDt1).Value, aNumG(IdxDt2).Value, aNumG(IdxDt3).Value)

                'Total linea
                aNumG(IdxTot).Value = fnCalcularTotalLinea(aNumG(IdxUni).Value, aNumG(IdxPre).Value, aNumG(IdxDt1).Value, aNumG(IdxDt2).Value, aNumG(IdxDt3).Value)


        End Select

    End Sub

    Private Sub aNumG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Try

            '---- Comprobar si la linea esta completa ----------
            Select Case vIndice
                Case IdxUni
                    If aNumG(IdxUni).FocoSiguiente <> aNumG(IdxPre).hWnd Then Exit Sub
                    If aNumG(vIndice).Value >= CGrid.Value(sv.Value, vCUniP) - CGrid.Value(sv.Value, vCUniR) Then 'Uni Recepcion >= Uni Pedidas - Uni Recibidas
                        aChkG(IdxX).Checked = True
                    Else
                        aChkG(IdxX).Checked = False
                    End If
            End Select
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
                    CGrid.BotonSuprimirLinea()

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
        'COMPROBAR SI TIENE TRAZABILIDAD
        '=========================================================================================
        If Grid(sv.Value, vCTra) = "S" And aNumG(IdxUni).Value <> 0 Then
            frmSelecLote.pnReferencia.Text = aAlfG(IdxRef).Text
            frmSelecLote.pnDescripcion.Text = pnDesArticulo.Text
            vLote.Lote = CGrid.Text(sv.Value, vCLot)
            vLote.FechaCad = CGrid.Text(sv.Value, vCFCad)
            vLote.BienedeCompras = False

            AbreForm(frmSelecLote, True)
            frmSelecLote.Dispose()

            If vLote.Lote.Trim <> "" Then
                CGrid.Text(sv.Value, vCLot) = vLote.Lote
                CGrid.Text(sv.Value, vCFCad) = vLote.FechaCad
            Else
                aAlfG(0).Focus()
                Exit Sub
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
            If fnAbreTablaAux(iAuxStkLot, iStLot, Me.Name) = False Then Exit Function

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnCalcularNetoUnitario___PASADO_A_modSicoGest(pPrecio As Double, pDto1 As Double, pDto2 As Double, pDto3 As Double) As Double '#borrar#
        'Dim vImpDto As Double = 0
        'Dim vImpNeto As Double = pPrecio   'Importe Neto Unitario

        'fnCalcularNetoUnitario = vImpNeto

        'Try

        '    '---- Dto.1 -------------------------------------
        '    vImpDto = (vImpNeto * pDto1) / 100
        '    vImpNeto = vImpNeto - vImpDto 'importe Neto
        '    '--------------------------------------------------

        '    '---- Dto.2 -------------------------------------
        '    vImpDto = (vImpNeto * pDto2) / 100
        '    vImpNeto = vImpNeto - vImpDto 'importe Neto
        '    '--------------------------------------------------

        '    '---- Dto.3 -------------------------------------
        '    vImpDto = (vImpNeto * pDto3) / 100
        '    vImpNeto = vImpNeto - vImpDto 'importe Neto
        '    '--------------------------------------------------

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try

        'fnCalcularNetoUnitario = vImpNeto

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCalcularTotalRecepcion()
        Dim vTotalRecepcion As Double = 0

        Try

            For vFila As Short = 1 To sv.Maximum
                vTotalRecepcion = vTotalRecepcion + SDbl(Grid(vFila, vCTot))
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aNum(0).Value=vTotalRecepcion

    End Sub

    Private Sub sbConfiguraTitulosGrid()
        Dim vDigitosRef As String = vConfig.vDisgitosReferencia.ToString + 2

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

            Dim vNLineas As Integer = Int((pnMedio.Height - Label11.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                     1          2            3      4  5      6       7      8        9      10     11    12    13    14      15        16         17       18      19     20
            CGrid.Titulos = "Referencia|Uni.Pedidas|Uni.Recibidas|| Al |Unidades|Precio| %Dt.1 | %Dt.2 | %Dt.3 |Neto|Importe|X    |Id|Descripcion|LinPedido|Trazabilidad|Lote|Fecha Cad|Iva"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                1 2 3 4 5 6 7 8 9 0 1 2 3
            CGrid.NumCar = "20101001021010050505101001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias    
            '                   1                         2                                          3                               4 5                               6                                7                                8 9 0               11                                            12                                       3     
            CGrid.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0") & "020202" & vDecimales.Venta.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                1234567890123
            CGrid.Alinear = "0110011111112"
            CGrid.AlinearCab = "2222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  1234567890123
            CGrid.TipoCampo = "ANNAANNNNNNNC"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 23
            CGrid.ColInvisible = 10

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCX, imageList1)

            pnDesArticulo.Left = Grid.Left + Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpLeft, 0, vCAl) - BotoneraG.Left

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerPedido(pSerie As String, pNumero As String, Vaño As String)
        Dim vLineaGrid As Integer = 0
        Dim vSQLPorceIva As String = "isnull((select IVA from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),'') as PorceIva"
        Dim vSQLTrazabilidad As String = "isnull((select Trazabilidad from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),0) as Trazabilidad"
        Dim vDesCliente As String = "isnull((select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=c.cliente),'') as DesCli"
        Dim vDesTramitado As String = "isnull((select Nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=c.TramitadoPor),'') as DesTramitado"
        Dim vSQLTarifaCliente As String = "isnull((select Tarifa from " & lsTablas(iCli).Tabla_Parseada & " where codigo=c.cliente),'') as Tarifa"
        Dim vSQLProArticulo As String = "isnull((select Proveedor from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),'') as Proveedor"
        Dim vSQLFamArticulo As String = "isnull((select Familia from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),'') as Familia"
        Dim vDesFormaPago As String = "isnull((select Nombre from " & lsTablas(iFPa).Tabla_Parseada & " where codigo=c.FormaPago),'') as DesFormaPago"
        Dim vSQLUltimoPrecio As DataRow
        Dim vTotalPedido As Double = 0
        Dim vTablaCab As String = Replace(lsTablas(iCPCli).Tabla, vAnoCurso, Vaño)
        Dim vTablaDet As String = Replace(lsTablas(iDPCli).Tabla, vAnoCurso, Vaño)
        Dim vSelect As String = "select c.fecha, c.Cliente, " & vDesCliente & ", c.TramitadoPor, " & vDesTramitado & ", c.Su_Pedido, c.FormaPago, " & vDesFormaPago & ", c.FechaEntrega as FechaPrevEntrega, c.TipoPortes, c.Observaciones, " & vSQLPorceIva & "," & vSQLFamArticulo & ", " & vSQLProArticulo & ", " & vSQLTarifaCliente & ", " & vSQLTrazabilidad & ", d.* FROM [" & vTablaCab & "] c, [" & vTablaDet & "] d WHERE c.serie='" & pSerie & "' AND c.numero='" & pNumero & "' and c.año='" & Vaño & "' AND c.serie=d.serie AND c.numero=d.numero and c.año=d.año ORDER BY d.linea"

        Try

            fnAbreTablaAux(iAux1, iCPCli, Me.Name)

            lsTablas(iAux1).Lector_Cargar(vSelect)

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            sv.Maximum = 1
            CGrid.Borra_Grid()

            Try
                Do Until lsTablas(iAux1).Lector.Read = False
                    '==================================================================================================
                    'MOSTRAR LOS DATOS DE CABECERA
                    '==================================================================================================
                    If vLineaGrid = 0 Then
                        pnFecha.Text = fnValidaFecha(lsTablas(iAux1).Lector("Fecha"), SentidoFecha.F_Leer)
                        pnProveedor.Text = lsTablas(iAux1).Lector("Cliente") & " - " & lsTablas(iAux1).Lector("DesCli")
                        pnTramitado.Text = lsTablas(iAux1).Lector("TramitadoPor") & " - " & lsTablas(iAux1).Lector("DesTramitado")
                        pnAAtencion.Text = lsTablas(iAux1).Lector("Su_Pedido")
                        pnFormaPago.Text = lsTablas(iAux1).Lector("FormaPago") & " - " & lsTablas(iAux1).Lector("DesFormaPago")
                        pnFechaPrev.Text = fnValidaFecha(lsTablas(iAux1).Lector("FechaPrevEntrega"), SentidoFecha.F_Leer)

                        Select Case lsTablas(iAux1).Lector("TipoPortes")
                            Case "D"
                                pnPortes.Text = "Debidos"

                            Case "P"
                                pnPortes.Text = "Pagados"

                            Case "C"
                                pnPortes.Text = "Cargo Factura"
                        End Select

                        aMul(0).Text = lsTablas(iAux1).Lector("Observaciones")
                    End If
                    '==================================================================================================

                    If lsTablas(iAux1).Lector("Referencia") <> "." Then
                        If lsTablas(iAux1).Lector("situacion") = eEstadoPedidosClientes.Preparado Or lsTablas(iAux1).Lector("situacion") = eEstadoPedidosClientes.Expedicion Then 'PREPARADAS / EN EXPEDICION
                            vLineaGrid = vLineaGrid + 1

                            Gridarray(vCRef) = lsTablas(iAux1).Lector("Referencia")
                            Gridarray(vCUniP) = lsTablas(iAux1).Lector("unidades")
                            Gridarray(vCUniR) = lsTablas(iAux1).Lector("uniEntre")
                            Gridarray(vCAl) = vConfig.AlmacenDef
                            Gridarray(vCUni) = lsTablas(iAux1).Lector("unidades") - lsTablas(iAux1).Lector("uniEntre") 'unidades a servir                            
                            Gridarray(vCPre) = lsTablas(iAux1).Lector("Precio")

                            '---- leer ultimo precio ----------
                            Dim vAñoBusca As Short = SDbl(vAnoCurso)

                            Do
                                If fnExisteTabla(vCodEmpre & vAñoBusca & lsTablas(Idet).Tabla.Substring(8)) = False Then Exit Do 'comprobar si existe la tabla
                                vSQLUltimoPrecio = lsTablas(0).LeerRegistro_GetRow("Select TOP 1 Precio FROM [" & vCodEmpre & vAñoBusca.ToString & lsTablas(Idet).Tabla.Substring(8) & "] where referencia='" & lsTablas(iAux1).Lector("Referencia") & "' and cliente='" & pnProveedor.Text.Substring(5) & "' order by Fecha DESC")
                                If IsNothing(vSQLUltimoPrecio) = False Then
                                    Gridarray(vCPre) = vSQLUltimoPrecio("precio")
                                    Exit Do
                                End If
                                vAñoBusca = vAñoBusca - 1
                            Loop
                            '-----------------------------

                            Gridarray(vCDt1) = lsTablas(iAux1).Lector("dto")
                            Gridarray(vCDt2) = lsTablas(iAux1).Lector("dto2")
                            Gridarray(vCDt3) = lsTablas(iAux1).Lector("dto3")
                            Gridarray(vCNetU) = lsTablas(iAux1).Lector("TotalLinea") / lsTablas(iAux1).Lector("unidades")
                            Gridarray(vCTot) = lsTablas(iAux1).Lector("TotalLinea")
                            Gridarray(vCX) = "0" ' "1"
                            Gridarray(vCId) = lsTablas(iAux1).Lector("Id")
                            Gridarray(vCDes) = lsTablas(iAux1).Lector("Descripcion")
                            Gridarray(vCLPed) = lsTablas(iAux1).Lector("Linea")
                            Gridarray(vCTra) = lsTablas(iAux1).Lector("trazabilidad")
                            Gridarray(vCLot) = ""
                            Gridarray(vCFCad) = ""
                            Gridarray(vCIva) = vIVA(lsTablas(iAux1).Lector("PorceIva"))
                            Gridarray(vCTar) = lsTablas(iAux1).Lector("Tarifa")
                            Gridarray(vCPro) = lsTablas(iAux1).Lector("Proveedor")
                            Gridarray(vCFam) = lsTablas(iAux1).Lector("Familia")

                            CGrid.CargaLineas(Gridarray, vLineaGrid)
                        End If
                    End If
                Loop

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            CGrid.FinCargaLineas(vLineaGrid)
            CGrid.RefrescarScroll = True
            CGrid.MaxLineasCaptura = vLineaGrid
            sv.Value = 1
            sv.Maximum = vLineaGrid

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        ' Recorro la Gris para meter precios de clientes
        'Carga_Precios_Clientes() '(aqui no se tiene que leer, ys están leidos al hacer el pedido) 'D1-250

        CGrid.Carga_Box()
        pnDesArticulo.Text = CGrid.Text(sv.Value, vCDes)

        If CGrid.NumLineas > sv.Maximum + 1 Then
            Grid(sv.Maximum + 1, 0) = "" 'quitar el nº de columna fija de la última fila (vacia)
        End If

        '---- color gris a la columna de separacion -----------------------------
        StyloGris = Grid.Styles.Add("Gris")
        StyloGris.BackColor = Color.Gray
        Rango = Grid.GetCellRange(0, vCNula, Grid.Rows - 1, vCNula)
        Rango.Style = StyloGris
        '------------------------------------------------------------------------

        sbCalcularTotalRecepcion()

    End Sub

    Private Sub Carga_Precios_Clientes()
        Dim vLeer As Boolean = False
        Dim vNetoUni As Double = 0
        Dim vTotLinea As Double = 0

        Try

            For vLinea As Short = 1 To sv.Maximum
                If CGrid.Value(vLinea, vCPre) = 0 Then
                    vLeer = True

                    '===========================================================================================
                    'APLICAR TARIFA ASIGNADA AL CLIENTE
                    '===========================================================================================
                    If CGrid.Value(vLinea, vCTar).ToString.Trim <> "" Then
                        vRegAux = lsTablas(iPre).LeerRegistro_GetRow(lsTablas(iPre).Tabla, "Tarifa='" & CGrid.Value(vLinea, vCTar) & "' AND Referencia='" & CGrid.Text(vLinea, vCRef) & "'")
                        If IsNothing(vRegAux) = False Then
                            If vRegAux("precio") <> 0 Then CGrid.TextoAGrid(vLinea, vCPre, vRegAux("Precio"))
                            If vRegAux("dto") <> 0 Then CGrid.TextoAGrid(vLinea, vCDt1, vRegAux("dto"))
                        End If
                    End If
                    '===========================================================================================



                    '===========================================================================================
                    'APLICAR DESCUENTO POR CLIENTE Y ARTICULO
                    '===========================================================================================
                    vRegAux = lsTablas(iDtCliArt).LeerRegistro_GetRow(lsTablas(iDtCliArt).Tabla, "cliente='" & fnLeft(pnProveedor.Text, 5) & "' AND Referencia='" & CGrid.Text(vLinea, vCRef) & "'")
                    If IsNothing(vRegAux) = False Then
                        If vRegAux("precio") <> 0 Then CGrid.TextoAGrid(vLinea, vCPre, vRegAux("Precio"))
                        If vRegAux("Dto") <> 0 Then CGrid.TextoAGrid(vLinea, vCDt1, vRegAux("Dto"))
                        vLeer = False
                    End If
                    '===========================================================================================



                    '===========================================================================================
                    'APLICAR DESCUENTO CLIENTE, PROVEEDOR, FAMILA
                    '===========================================================================================
                    If vLeer = True Then
                        vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & fnLeft(pnProveedor.Text, 5) & "' AND Proveedor='" & CGrid.Text(vLinea, vCPro) & "' AND Familia='" & CGrid.Text(vLinea, vCFam) & "'")
                        If IsNothing(vRegAux) = False Then
                            If vRegAux("precio") <> 0 Then CGrid.TextoAGrid(vLinea, vCPre, vRegAux("Precio"))
                            If vRegAux("Dto") <> 0 Then CGrid.TextoAGrid(vLinea, vCDt1, vRegAux("Dto"))
                            vLeer = False
                        End If
                    End If
                    '===========================================================================================



                    '===========================================================================================
                    'comprobar  Cliente - Proveedor - todas Famila
                    '===========================================================================================
                    If vLeer = True Then
                        vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & fnLeft(pnProveedor.Text, 5) & "'  AND Proveedor='" & CGrid.Text(vLinea, vCPro) & "' AND Familia='**********'")
                        If IsNothing(vRegAux) = False Then
                            If vRegAux("precio") <> 0 Then CGrid.TextoAGrid(vLinea, vCPre, vRegAux("Precio"))
                            If vRegAux("Dto") <> 0 Then CGrid.TextoAGrid(vLinea, vCDt1, vRegAux("Dto"))
                            vLeer = False
                        End If
                    End If
                    '===========================================================================================



                    '===========================================================================================
                    'comprobar Cliente - todos Proveedores - una Famila
                    '===========================================================================================
                    If vLeer = True Then
                        vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & fnLeft(pnProveedor.Text, 5) & "'  AND Proveedor='*****' AND Familia='" & CGrid.Text(vLinea, vCFam) & "'")
                        If IsNothing(vRegAux) = False Then
                            If vRegAux("precio") <> 0 Then CGrid.TextoAGrid(vLinea, vCPre, vRegAux("Precio"))
                            If vRegAux("Dto") <> 0 Then CGrid.TextoAGrid(vLinea, vCDt1, vRegAux("Dto"))
                            vLeer = False
                        End If
                    End If
                    '===========================================================================================



                    '===========================================================================================
                    'comprobar Cliente - Todos Proveedores - todas Familas
                    '===========================================================================================
                    If vLeer = True Then
                        vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & fnLeft(pnProveedor.Text, 5) & "' And Proveedor='*****' And Familia='**********'")
                        If IsNothing(vRegAux) = False Then
                            If vRegAux("precio") <> 0 Then CGrid.TextoAGrid(vLinea, vCPre, vRegAux("Precio"))
                            If vRegAux("Dto") <> 0 Then CGrid.TextoAGrid(vLinea, vCDt1, vRegAux("Dto"))
                            vLeer = False
                        End If
                    End If
                    '===========================================================================================
                End If

                '---- CALCULAR IMPORTE LINEA ---------------------
                vNetoUni = fnCalcularNetoUnitario(CGrid.Value(vLinea, vCPre), CGrid.Value(vLinea, vCDt1), CGrid.Value(vLinea, vCDt2), CGrid.Value(vLinea, vCDt3))
                vTotLinea = fnCalcularTotalLinea(CGrid.Value(vLinea, vCUni), CGrid.Value(vLinea, vCPre), CGrid.Value(vLinea, vCDt1), CGrid.Value(vLinea, vCDt2), CGrid.Value(vLinea, vCDt3))
                CGrid.TextoAGrid(vLinea, vCNetU, vNetoUni)
                CGrid.TextoAGrid(vLinea, vCTot, vTotLinea)
                '-------------------------------------------------
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbCargarIVAS()
        Dim i As Short = 1

        Try

            '---- CARGAR IVAS ACTUALES ------------------------
            fnAbreTablaAux(iAux1, iIVA, Me.Name)
            lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "", "IVA DESC")
            Do Until lsTablas(iAux1).Lector.Read = False
                vIVA(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("iva")
                i = i + 1
            Loop
            '--------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

#End Region



End Class
