Public Class frmGestionDesechos

#Region "Definiciones"
    '------------------------------

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================



    '================================================
    'Declaraciones para Grid Detalle
    '================================================    
    Dim CGridDet As New SicoClasesNET2013.clsGrid()
    Dim vCAccionDet As Short = 0 'col. accion detalle
    Dim vCRefDet As Short = 1 'Col. Referencia detalle
    Dim vCDesDet As Short = 2 'Col. descripcion detalle
    Dim vCCantDet As Short = 3 'Col. cantidad detalle    
    Dim vCSubTipo As Short = 4 'Col. subTipo producto
    Dim vCMot As Short = 5 'col. motivo (para rechazo de intermedio).
    Dim vCMEsc As Short = 6 'col. modelo escandallo
    '================================================

    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloVerde As C1.Win.C1FlexGrid.CellStyle
    Dim StyloNaranja As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAzul As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    Private Structure strAccionComponente
        Public Const Almacen = "ALMACÉN"
        Public Const Desechar = "DESECHAR"
        Public Const DevolucionProveedor = "DEVOLUCIÓN"
        Public Const GenerarRechazo = "NUEVO RECHAZO"
    End Structure

    Dim vNumero_Reparacion As String = ""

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



#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        If vIndice <> 3 Then 'cancelar
            If GDet.Rows = 1 Then Exit Sub
        End If



        Try

            Select Case vIndice
                Case 0 'almacen                    
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.Almacen
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloVerde



                Case 1 'devolución a proveedor
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.DevolucionProveedor
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloNaranja



                Case 2 'Desechar
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.Desechar
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloRojo



                Case 3 'cancelar
                    vTraspasaMsgBox = MsgBoxResult.Cancel
                    Close()
                    Exit Select



                Case 4 'grabar movimientos
                    If MsgBox("¿Grabar movimientos seleccionados?.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub



                    '===================================================================================================================
                    'RECORRER EL ESCANDALLO PARA GESTIONAR LOS MOVIMIENTOS
                    '=================================================================================================================== 
                    For vFila As Short = 1 To GDet.Rows - 1
                        Select Case GDet(vFila, vCAccionDet).ToString
                            Case strAccionComponente.Almacen
                                'Grabar movimiento de entrada por desecho
                                If fnGrabarMovimientosDesechos(eEstadoReparaciones.EnviadoAlmacen, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), vNumero_Reparacion) = True Then
                                    sbGrabarAccionUsuario(Name, "Gestion desecho --> Almacen", vCodOper, "[Numero_Reparacion=" & vNumero_Reparacion & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "][Cantidad=" & GDet(vFila, vCCantDet) & "]")
                                End If



                            Case strAccionComponente.DevolucionProveedor
                                With vRegistroDevProveedor
                                    .NumeroDev = Now.ToString("yyyyMMdd") & Now.ToString("HHmmss") & vFila.ToString.PadLeft(2, "0")
                                    .Fecha = Now.ToString("dd/MM/yyyy")
                                    .Hora = Now.ToString("HH:mm:ss")
                                    .Operario = vCodOper  'Operario
                                    .Referencia = GDet(vFila, vCRefDet).ToString 'producto desechado
                                    .Cantidad = GDet(vFila, vCCantDet).ToString 'cantidad desechada
                                    .NumeroOF = vNumero_Reparacion   'Nº de orden de fabricación/reparacion del elemento rechazado/desechado.
                                    .NSerie = ""
                                    .FechaDev = ""
                                    .HoraDev = ""
                                    .OperarioDev = ""
                                    .Almacen = vConfig.AlmacenDef
                                End With

                                If fnINSERT_DevProveedor(vRegistroDevProveedor) = True Then 'grabar pendiente de devolucion a proveedor (no resta de stock porque en reparaciones no hay entrada)
                                    sbGrabarAccionUsuario(Name, "Gestion desecho --> Devolucion proveedor", vCodOper, "[Numero_Reparacion=" & vNumero_Reparacion & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "][Cantidad=" & GDet(vFila, vCCantDet) & "]")
                                End If



                            Case strAccionComponente.Desechar
                                'Grabar movimiento de desecho (no se tiene en cuenta para el stock, ya que en reparaciones no hay movimiento de entrada)
                                If fnGrabarMovimientosDesechos(eEstadoReparaciones.Desechado, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), vNumero_Reparacion) = True Then
                                    sbGrabarAccionUsuario(Name, "Gestion desecho --> Desechado", vCodOper, "[Numero_Reparacion=" & vNumero_Reparacion & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "][Cantidad=" & GDet(vFila, vCCantDet) & "]")
                                End If



                            Case strAccionComponente.GenerarRechazo
                                sbCrearRechazo(GDet(vFila, vCMEsc).ToString, GDet(vFila, vCRefDet).ToString, GDet(vFila, vCMot).ToString)
                        End Select
                    Next
                    '===================================================================================================================                     

                    vTraspasaMsgBox = MsgBoxResult.Ok

                    Close()



                Case 5 'Crea RECHAZO de intermedio
                    '---- comprobar motivo ---------
                    If aAlf(0).Text.Trim = "" Then
                        MsgBox("Introducir 'Motivo del nuevo rechazo'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '-------------------------------

                    '---- Comprobar escandallo -----------
                    If cmbModelos.SelectedIndex <= 0 Then
                        MsgBox("Seleccionar 'Modelo escandallo'.", MsgBoxStyle.Exclamation)
                        cmbModelos.Focus()
                        Exit Sub
                    End If
                    '-------------------------------------

                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.GenerarRechazo
                    GDet(GDet.Row, vCMot) = aAlf(0).Text
                    GDet(GDet.Row, vCMEsc) = cmbModelos.Text
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloRojo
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
            CGridDet = Nothing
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

            sbInicializarColoresEstado()

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGridDetalle()

        sbLeerDetalle(vTraspasa, vTraspasa1)

        vNumero_Reparacion = vTraspasa2

        vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "Grid Detalle (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GridDetalle_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GDet.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            Select Case GDet.get_TextMatrix(e.NewRange.r1, vCSubTipo)
                Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado 'IN-C (Carenado)
                    sbLeerEscandalloModelos(GDet.get_TextMatrix(e.NewRange.r1, vCRefDet))
                    Dim idx As Short = cmbModelos.FindStringExact(GDet.get_TextMatrix(e.NewRange.r1, vCMEsc))
                    cmbModelos.SelectedIndex = IIf(idx < 0, 0, idx)
                    aAlf(0).Text = GDet.get_TextMatrix(e.NewRange.r1, vCMot)
                    aBtn(5).Text = "Generar Rechazo (Carenado)"
                    pnRechazoIntermedio.Visible = True
                    aBtn(1).Visible = False 'Dev.Proveedor (un intermedio no se devuelve a proveedor, es fabricación propia)                    

                Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cConjuntoAluminio  'IN-CA (Conjunto Aluminio)
                    sbLeerEscandalloModelos(GDet.get_TextMatrix(e.NewRange.r1, vCRefDet))
                    Dim idx As Short = cmbModelos.FindStringExact(GDet.get_TextMatrix(e.NewRange.r1, vCMEsc))
                    cmbModelos.SelectedIndex = IIf(idx < 0, 0, idx)                    
                    aAlf(0).Text = GDet.get_TextMatrix(e.NewRange.r1, vCMot)
                    aBtn(5).Text = "Generar Rechazo (Aluminio)"
                    pnRechazoIntermedio.Visible = True
                    aBtn(1).Visible = False 'Dev.Proveedor (un intermedio no se devuelve a proveedor, es fabricación propia)

                Case Else
                    pnRechazoIntermedio.Visible = False
                    aBtn(1).Visible = True
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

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
            CGridDet.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaVacia
            CGridDet.AnchoColumnaFija = 125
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
            Dim vAlto As Integer = Me.Height - Me.BorderFormSize.Height - pnDescripcion.Height - GDet.Top
            Dim vNLineas As Integer = Int((vAlto - GDet.get_RowHeight(0)) / GDet.get_RowHeight(1))
            CGridDet.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0            1         2       3       4        5
            CGridDet.Titulos = "Referencia|Descripción|Cantidad|SubTipo|Motivo|Mod.Escandallo"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2 
            CGridDet.NumCar = "020050008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1                  2                                 
            CGridDet.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012
            CGridDet.Alinear = "001"
            CGridDet.AlinearCab = "001"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012
            CGridDet.TipoCampo = "AAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDet.NumCol = 6
            CGridDet.ColInvisible = 3

            CGridDet.Config_Grid()

            'CGridDet.ListaDeImagenes(vCSitD, imageList1)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            Dim vAncho As Integer = 0
            For i As Integer = 0 To GDet.Cols - (CGridDet.ColInvisible + 1)
                vAncho = vAncho + GDet.ColumnCollection(i).Width
            Next
            GDet.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeerDetalle(pModeloEsc As String, pReferencia As String)
        Dim vLineaGrid As Integer = 0
        Dim vSQL As String = fnSQLEscandalloReferencia(pModeloEsc, pReferencia)
        Dim vRegSubTipo As DataRow

        pnDescripcion.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & pReferencia & "'")

        CGridDet.Borra_Grid()
        GDet.ScrollBars = ScrollBars.None
        GDet.EndUpdate()
        GDet.Rows = 100000
        GDet.BeginUpdate()

        fnAbreTablaAux(iAux1, iArt, Me.Name)

        Try

            lsTablas(iEArt).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iEArt).Lector) = True Then Exit Sub

            Do Until lsTablas(iEArt).Lector.Read = False
                vLineaGrid = vLineaGrid + 1

                GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Desechar
                Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
                Rango.Style = StyloRojo

                GDet(vLineaGrid, vCRefDet) = lsTablas(iEArt).Lector("RefEscandallo")
                GDet(vLineaGrid, vCDesDet) = lsTablas(iEArt).Lector("Descripcion")
                GDet(vLineaGrid, vCCantDet) = lsTablas(iEArt).Lector("Cantidad")
                GDet(vLineaGrid, vCMot) = ""
                GDet(vLineaGrid, vCMEsc) = ""
                GDet(vLineaGrid, vCSubTipo) = ""
                Dim vSQL_SubTipo As String = "select " & fnSQLTipoSubTipoArticulo("'" & lsTablas(iEArt).Lector("RefEscandallo") & "'") & " as TipoSubTipo"
                vRegSubTipo = lsTablas(iAux1).LeerRegistro_GetRow(vSQL_SubTipo)
                If IsNothing(vRegSubTipo) = False Then
                    GDet(vLineaGrid, vCSubTipo) = vRegSubTipo("TipoSubTipo")
                End If
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnCierraTablaAux(lsTablas(iAux1))

        lsTablas(iEArt).Lector_Cerrar()

        GDet.EndUpdate()

        GDet.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If GDet.Rows > CGridDet.NumLineas Then
            GDet.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        If GDet.Rows > 1 Then GDet.Row = 1

    End Sub

    Private Sub sbInicializarColoresEstado()

        StyloVerde = GDet.Styles.Add("Verde")
        StyloRojo = GDet.Styles.Add("Rojo")
        StyloNaranja = GDet.Styles.Add("Naranja")
        StyloAzul = GDet.Styles.Add("Azul")

        '---- Para cambiar apariencia de filas, columnas y texto estado cabecera -----------------------
        StyloVerde.BackColor = Color.DarkGreen
        StyloVerde.ForeColor = Color.White
        StyloRojo.BackColor = Color.Red
        StyloRojo.ForeColor = Color.White
        StyloNaranja.BackColor = Color.FromArgb(255, 128, 0)
        StyloNaranja.ForeColor = Color.White
        StyloAzul.BackColor = Color.FromArgb(0, 0, 192)
        StyloAzul.ForeColor = Color.White
        '-----------------------------------------------------------------------------------------------

    End Sub



    Private Sub sbCrearRechazo(pModelo As String, pReferencia As String, pMotivo As String)
        'NO SE GRABA MOVIMIENTO DE ENTRADA POR RECHAZO, PORQUE ES UN RECHAZO DESDE REPARACIONES (REPARACIONES NO SE CONTABILIZAN COMO STOCK)

        '=============================================================================
        'GRABAR REGISTRO DE RECHAZO
        '=============================================================================
        Dim vHora As String = Now.ToString("HH:mm:ss")
        Dim vHoraNumeroOF As String = Now.ToString("HHmmssfff")

        vSQL = fnSQLEscandalloReferencia(pModelo, pReferencia)

        Try
            lsTablas(iEArt).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iEArt).Lector) = False Then
                Do Until lsTablas(iEArt).Lector.Read = False
                    With vRegistroRechazo
                        .Fecha = Now.ToString("dd/MM/yyyy")
                        .Hora = vHora
                        .Referencia = pReferencia
                        .Operario = vCodOper
                        .FaseRechazo = strFasesRechazo.Reparacion
                        .NumeroOF = "R" & Now.ToString("yyMMdd") & vHoraNumeroOF
                        .NSerie = "0000"
                        .RefEscandallo = lsTablas(iEArt).Lector("RefEscandallo")
                        .Cantidad = lsTablas(iEArt).Lector("Cantidad")
                        .MotivoRechazo = pMotivo
                    End With

                    If fnINSERT_Rechazo(vRegistroRechazo) = True Then
                        sbGrabarAccionUsuario(Name, "Registro " & lsTablas(iRechazo).Tabla_Parseada & " grabado.", vCodOper, "[Referencia rechazada=" & pReferencia & "][Modelo escandallo=" & pModelo & "]")
                    End If
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabar registro de rechazo][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iEArt).Lector_Cerrar()
        '=============================================================================

        Threading.Thread.Sleep(100) 'se hace esta pausa para cuando se graban dos rechazos seguidos (bucle) no se graben con el mismo NumeroOF.

    End Sub



    Private Sub sbLeerEscandalloModelos(pReferencia As String)
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LOS DIFERENTES MODELOS DE ESCANDALLOS
        '========================================================================
        cmbModelos.Items.Clear()
        cmbModelos.Items.Add("(Seleccionar escandallo)")

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = fnSQLModelosEscandallo(pReferencia)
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

        cmbModelos.SelectedIndex = 0

    End Sub

#End Region

End Class
