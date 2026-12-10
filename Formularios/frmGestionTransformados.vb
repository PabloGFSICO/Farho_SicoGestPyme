Public Class frmGestionTransformados

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 16
    Dim vAMenu As Short = 9
    '------------------------------

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================
    'Declaraciones para Grid ORDENES
    '================================================    

    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid nueva
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid nueva
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid nueva


    '================================================
    'GRID PENDIENTE TRANSFORMACION
    '================================================
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCFecCab As Short = 0 'Col. Fecha 
    Dim vCHorCab As Short = 1 'Col. Hora    
    Dim vCRefCab As Short = 2 'Col. Referencia
    Dim vCDesCab As Short = 3 'Col. Descripcion
    Dim vCCanCab As Short = 4 'col. cantidad
    Dim vCNCab As Short = 5 'col. Nº transformado   
    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridDet As New SicoClasesNET2013.clsGrid()
    Dim vCRefDet As Short = 1 'Columna Referencia nueva
    Dim vCDesDet As Short = 2 'Columna Descripcion nueva
    Dim vCCanDet As Short = 3 'Columna cantidad nueva

    'Indices de controles Grid
    Dim idxRef As Short = 0 'referencia nueva
    Dim idxDes As Short = 1 'descripcion
    Dim idxCan As Short = 0 'cantidad nueva
    '================================================

    Dim StyloColFija As C1.Win.C1FlexGrid.CellStyle
    Dim StyloNaranja As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.KeyDown, AddressOf Me.NumG_KeyDown
        Next

        aBtnG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnG", Me)
        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            AddHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            RemoveHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            RemoveHandler NumG.KeyDown, AddressOf Me.NumG_KeyDown
        Next

        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            RemoveHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

    End Sub

#End Region


#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            Select Case oBotonera.SelectedIndex
                Case 0 'nuevo registro
                    AbreSicoForm(frmTransformacionManual, True)
                    frmTransformacionManual.Dispose()

                    sbLeerPendienteTransformacion()



                Case 1 'fin
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBotonera.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'confirmar transformación
                    If GPed.Rows = 1 Then
                        MsgBox("No hay registros pendientes de transformación.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If CGridDet.NumLineasCargadas = 0 Then Exit Sub 'No hay referencias introducidas

                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    If MsgBox("¿Confirmar transformación?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlfG(0).Focus()
                        Exit Sub
                    End If



                    '===================================================================================================
                    'ACTUALIZAR CABECERA_TRANSFORMACION
                    '===================================================================================================
                    Dim vFechaTrans As String = Now.Date
                    Dim vHoraTrans As String = Now.ToString("HH:mm:ss")

                    vSQL = "UPDATE " & lsTablas(iCabTrans).Tabla_Parseada & " SET FechaTrans='" & fnValidaFecha(vFechaTrans, SentidoFecha.F_Grabar) & "', HoraTrans='" & vHoraTrans & "', OperarioTrans='" & vCodOper & "' WHERE NumeroTrans='" & GPed(GPed.Row, vCNCab) & "'"

                    Try
                        If lsTablas(iCabTrans).Ejecuta_SQL_Conexion(vSQL) = False Then
                            sbERRORES(lsTablas(iCabTrans), Name, "[Actualizar cabecera transformacion][vSQL=" & vSQL & "] - " & lsTablas(iCabTrans).ErrorSQL)
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizar Cabecera Transformado][vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try
                    '===================================================================================================



                    '===================================================================================================
                    'GRABAR ENTRADAS_TRANSFORMACION
                    '===================================================================================================
                    Try
                        For vFila As Short = 1 To GDet.Rows - 1
                            If CGridDet.Text(vFila, vCRefDet) = "" Then Exit For

                            With vRegistroDetTransformados
                                .NumeroTrans = GPed(GPed.Row, vCNCab)
                                .Fecha = vFechaTrans
                                .Hora = vHoraTrans
                                .RefNueva = GDet(vFila, vCRefDet).ToString
                                .CantNueva = SDbl(GDet(vFila, vCCanDet).ToString)
                                .Almacen = vConfig.AlmacenDef
                            End With

                            If fnINSERT_DetTransformacion(vRegistroDetTransformados) = True Then
                                sbGrabarAccionUsuario(Name, "Transformacion realizada.", vCodOper, "[NumeroTrans=" & GPed(GPed.Row, vCNCab).ToString & "][Ref.Rechazada=" & GPed(GPed.Row, vCRefCab).ToString & "][RefNueva=" & GDet(vFila, vCRefDet).ToString & "]")
                            End If

                            '---- COMPROBAR SI ES DEVOLUCION A PROVEEDOR -------------
                            Rango = GDet.GetCellRange(vFila, 0)

                            If Rango.Style.Name = StyloNaranja.Name Then
                                With vRegistroDevProveedor
                                    .NumeroDev = Now.ToString("yyyyMMdd") & Now.ToString("HHmmss") & vFila.ToString.PadLeft(2, "0")
                                    .Fecha = Now.ToString("dd/MM/yyyy")
                                    .Hora = Now.ToString("HH:mm:ss")
                                    .Operario = vCodOper  'Operario
                                    .Referencia = GDet(vFila, vCRefDet).ToString 'referencia nueva
                                    .Cantidad = GDet(vFila, vCCanDet).ToString 'cantidad nueva
                                    .NumeroOF = GPed(GPed.Row, vCNCab).ToString 'Nº transformación
                                    .NSerie = "0000"
                                    .FechaDev = ""
                                    .HoraDev = ""
                                    .OperarioDev = ""
                                    .Almacen = vConfig.AlmacenDef
                                End With

                                If fnINSERT_DevProveedor(vRegistroDevProveedor) = True Then
                                    sbGrabarAccionUsuario(Name, "Transformacion --> Devolucion proveedor", vCodOper, "[NumeroTrans=" & GPed(GPed.Row, vCNCab).ToString & "][Ref.Rechazada=" & GPed(GPed.Row, vCRefCab).ToString & "][RefNueva=" & GDet(vFila, vCRefDet).ToString & "]")
                                End If
                            End If
                            '----------------------------------------------------------
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando detalle transformacion][NumeroTrans=" & GPed(GPed.Row, vCNCab).ToString & "][Ref.Rechazada=" & GPed(GPed.Row, vCRefCab).ToString & "] - " & ex.ToString)
                    End Try
                    '===================================================================================================

                    sbLeerPendienteTransformacion()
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
            CGridPed = Nothing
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

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------                        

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

        sbConfiguraTitulosGridPendientes()
        sbConfiguraTitulosGrid_Detalle()

        sbInicializarColoresEstado()

        sbLeerPendienteTransformacion()

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid Detalle (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case vIndice
                Case 0 'referencia
                    vIdxTablaBusca = iArt
                    vFiltroBusca = "Tipo='" & strTiposProductosConstantes.cMateriaPrima & "'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfG(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNumG(idxCan).Focus()
                    Else
                        aAlfG(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)


        vIndice = aAlfG.Index(sender)

        Try

            Select Case vIndice
                Case 0 'referencia
                    If aAlfG(vIndice).Text <> "" Then
                        Dim vReg As DataRow
                        vReg = lsTablas(iArt).LeerRegistro_GetRow("select Descripcion, tipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & aAlfG(vIndice).Text & "'")
                        If IsNothing(vReg) = True Then
                            aAlfG(vIndice).Text = ""
                            aAlfG(idxDes).Text = ""
                            aAlfG(vIndice).Focus() : Exit Sub
                        End If

                        If vReg("tipo") <> strTiposProductosConstantes.cMateriaPrima Then
                            MsgBox("Tipo de referencia no valida." & vbCrLf & vbCrLf & "La referencia para transformación debe ser de tipo:" & vbCrLf & vbCrLf & "'Materia Prima'.", MsgBoxStyle.Exclamation)
                            aAlfG(vIndice).Text = ""
                            aAlfG(idxDes).Text = ""
                            aAlfG(vIndice).Focus() : Exit Sub
                        End If

                        aAlfG(idxDes).Text = vReg("descripcion")
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub NumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumG.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridDet.PrimerNum Then CGridDet.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridDet.PrimerNum Then CGridDet.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridDet.PrimerNum Then sv.Value = sv.Maximum

                Case 36 'Inicio
                    If vIndice = CGridDet.PrimerNum Then sv.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlfG(idxRef).Text = "" Then
            MsgBox("Introducir 'Referencia'.", MsgBoxStyle.Exclamation)
            aAlfG(idxRef).Focus()
            Exit Sub
        End If

        If aNumG(idxCan).Value = 0 Then
            MsgBox("Introducir 'Cantidad'.", MsgBoxStyle.Exclamation)
            aNumG(idxCan).Focus()
            Exit Sub
        End If
        '=========================================================================================

        Try
            CGridDet.BotonGrabarLinea()
            aAlfG(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub GDet_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GDet.AfterRowColChange

        Try

            CGridDet.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged
        CGridDet.MueveScroll()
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
                    CGridDet.LineaAtras()

                Case 3 'AvPag
                    CGridDet.LineaAlante()

                Case 4 'Insert
                    CGridDet.BotonInsertarLinea(1)

                Case 5 'Sup
                    CGridDet.BotonSuprimirLinea()

                Case 6 'Grabar línea                    
                    FocoG_Enter(sender, e)

                Case 7 'devolucion a proveedor                    
                    Rango = GDet.GetCellRange(GDet.Row, 0)

                    If Rango.Style.Name = StyloNaranja.Name Then
                        Rango.Style = StyloColFija
                    Else
                        Rango.Style = StyloNaranja
                    End If
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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

    Private Sub sbConfiguraTitulosGridPendientes()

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

            Dim vNLineas As Integer = Int((Me.Height - oBotonera.Height) / GPed.get_RowHeight(1))
            CGridPed.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                     0     1       2        3          4          5          
            CGridPed.Titulos = "Fecha|Hora|Referencia|Descripción|Cantidad|NumeroTrans"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  
            CGridPed.NumCar = "010008015040008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2 3                  4
            CGridPed.Decimales = "00000000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGridPed.Alinear = "22001"
            CGridPed.AlinearCab = "22001"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGridPed.TipoCampo = "FAAAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 6
            CGridPed.ColInvisible = 1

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

            'Dim vAncho As Integer = 0
            'For i As Integer = 0 To GPed.Cols - (CGridPed.ColInvisible + 1)
            '    vAncho = vAncho + GPed.ColumnCollection(i).Width
            'Next
            'GPed.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

            'GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCSit, GPed.Rows - 1, vCSit) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            GPed.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            GPed.ScrollBars = ScrollBars.Both
            'GPed.FrozenCols = 4

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbConfiguraTitulosGrid_Detalle()

        Try
            CGridDet.Tabla = GDet
            CGridDet.Flechas = sv
            CGridDet.Boton = FocoG
            CGridDet.Forma = Me
            CGridDet.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaVacia
            CGridDet.AnchoColumnaFija = 30
            CGridDet.LabelCont = BotoneraG
            CGridDet.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridDet.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridDet.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridDet)

            CGridDet.CtrlTexto = aAlfG
            CGridDet.CtrlNumero = aNumG
            CGridDet.PrimerText = 0
            CGridDet.PrimerNum = 0

            'Dim vNLineas As Short = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - (BotoneraGE.Height + aAlfGE(CGridE.PrimerText).Height + GridE.get_RowHeight(0))) / GridE.get_RowHeight(1))

            CGridDet.NumLineas = 5



            ' Titulos: Cabeceras de la Grid            
            '                      0           1          2
            CGridDet.Titulos = "Referencia|Descripción|Cantidad"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2
            CGridDet.NumCar = "154006"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1                         2                       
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
            '                   012
            CGridDet.TipoCampo = "AAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDet.NumCol = 3
            CGridDet.ColInvisible = 0

            CGridDet.Config_Grid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeerPendienteTransformacion()
        Dim vLineaGrid As Short = 0
        Dim vSQLDesArticulo As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=r.referencia),'<<REFERENCIA NO ENCONTRADA>>') AS DesArticulo"
        Dim vSQL As String = "SELECT Fecha,Hora,Referencia," & vSQLDesArticulo & ",Cantidad,NumeroTrans FROM " & lsTablas(iCabTrans).Tabla_Parseada & " r WHERE FechaTrans=0 ORDER BY Fecha,Hora"

        CGridPed.Borra_Grid()

        GPed.ScrollBars = ScrollBars.None
        GPed.EndUpdate()
        GPed.Rows = 100000
        GPed.BeginUpdate()

        lsTablas(iCabTrans).Lector_Cargar(vSQL)

        Try
            If IsNothing(lsTablas(iCabTrans).Lector) = False Then
                Do Until lsTablas(iCabTrans).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GPed(vLineaGrid, vCFecCab) = fnValidaFecha(lsTablas(iCabTrans).Lector("fecha"), SentidoFecha.F_Leer)
                    GPed(vLineaGrid, vCHorCab) = lsTablas(iCabTrans).Lector("Hora")
                    GPed(vLineaGrid, vCRefCab) = lsTablas(iCabTrans).Lector("Referencia")
                    GPed(vLineaGrid, vCDesCab) = lsTablas(iCabTrans).Lector("DesArticulo")
                    GPed(vLineaGrid, vCCanCab) = lsTablas(iCabTrans).Lector("cantidad")
                    GPed(vLineaGrid, vCNCab) = lsTablas(iCabTrans).Lector("NumeroTrans")
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(lsTablas(iCabTrans).Lector) = False Then
            lsTablas(iCabTrans).Lector_Cerrar()
        End If

        GPed.EndUpdate()

        GPed.Rows = vLineaGrid + 1

        ''---- scroll -------------------------
        'If GPed.Rows > CGridPed.NumLineas Then
        '    GPed.ScrollBars = ScrollBars.Vertical
        'End If
        ''------------------------------------

        'GPed.Row = 2
        If GPed.Rows > 1 Then
            GPed.Row = 1 'se cambia de fila 2 a fila 1 para que salte "AfterRowColChange" y se cargue el detalle del pedido
        End If

        GPed.ScrollBars = ScrollBars.Both

        CGridDet.Borra_Grid()

    End Sub

    Private Sub sbInicializarColoresEstado()

        StyloColFija = GDet.Styles.Add("EstiloFija")
        StyloNaranja = GDet.Styles.Add("Naranja")

        '---- Para cambiar apariencia de filas, columnas y texto estado cabecera -----------------------
        StyloColFija.BackColor = CGridDet.BackColorColFija
        StyloColFija.ForeColor = CGridDet.ForeColorColFija
        StyloNaranja.BackColor = Color.FromArgb(255, 128, 0)
        StyloNaranja.ForeColor = Color.White
        '-----------------------------------------------------------------------------------------------

    End Sub

#End Region

End Class
