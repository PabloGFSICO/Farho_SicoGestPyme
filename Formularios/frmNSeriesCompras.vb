Public Class frmNSeriesCompras



#Region "Definiciones"

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aBtnGrid As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNSer As Short = 0 'Columna NSerie

    'INDICES DE CONTROLES
    Dim idxNSer As Short = 0
    '================================================

    'Dim vNDocumento() As String '0=Año / 1=Tipo / 2=Serie / 3=Numero 
    Dim vLDocumento() As String   '0=linea documento / 1=Cantidad
    'Dim vNPedido() As String '0=año / 1=serie / 2=numero / 3=Linea pedido    
    'Dim vTipoProducto As String = ""

    Dim vTipoImpresora As String = ""

#End Region



    'Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.KeyDown, AddressOf Me.AlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.AlfG_Boton_OnClick 
        Next

        aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            RemoveHandler AlfG.KeyDown, AddressOf Me.AlfG_KeyDown
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.AlfG_Boton_OnClick
        Next

        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

#End Region



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'imprimir etiquetas RFID
                    '=======================================================
                    'SELECCIONAR IMPRESORA RFID
                    '=======================================================                                
                    vTipoImpresora = fnSeleccionarImpresoraRFID()
                    If vTipoImpresora = "" Then Exit Sub
                    '=======================================================                                



                    '=======================================================
                    'IMPRIMIR
                    '=======================================================                                
                    Select Case pnFaltan.Tag
                        Case strTipoTag.Carenado
                            Dim vAñadir As Boolean = False

                            '=====================================================================
                            'CREAR FICHERO "FRHC.ZPL"
                            '=====================================================================
                            For i As Short = 1 To CGrid.NumLineasCargadas
                                If i > 1 Then vAñadir = True
                                Try
                                    If fnCrearCarenadoZPL(pnDescripcion.Tag, pnDescripcion.Text, Grid.get_TextMatrix(i, vCNSer), vTipoImpresora, vAñadir) = False Then
                                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                        Exit Sub
                                    End If
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                                End Try
                            Next
                            '=====================================================================



                        Case strTipoTag.Emisor
                            '=====================================================================
                            'CREAR FICHERO "FRHE.ZPL"
                            '=====================================================================
                            Try
                                '---- Leer datos de la ficha de articulo --------------
                                '(Vatios, voltaje, Cod.Barras)
                                Dim vVatios As String = ""
                                Dim vVoltaje As String = ""
                                Dim vCodBarras As String = ""
                                Dim vReg As DataRow
                                Dim vSQL As String = "select vatios,voltaje,CodBarras from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & pnDescripcion.Tag & "'"

                                vReg = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                                If IsNothing(vReg) = False Then
                                    vVatios = vReg("vatios")
                                    vVoltaje = vReg("voltaje")
                                    vCodBarras = vReg("CodBarras")
                                End If
                                vReg = Nothing
                                '-------------------------------------------------------


                                Dim vAñadir As Boolean = False

                                For i As Short = 1 To CGrid.NumLineasCargadas
                                    If i > 1 Then vAñadir = True
                                    If fnCrearEmisorZPL(pnDescripcion.Tag, pnDescripcion.Text, Grid.get_TextMatrix(i, vCNSer), vVatios, vVoltaje, vCodBarras, vTipoImpresora, vAñadir) = False Then
                                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                        Exit Sub
                                    End If
                                Next

                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                            End Try
                            '=====================================================================



                        Case strTipoTag.PComercial
                            '---- CREAR ARCHIVO .ZPL ---------------------------------                                
                            Dim vAñadir As Boolean = False

                            Try
                                For i As Short = 1 To CGrid.NumLineasCargadas
                                    If i > 1 Then vAñadir = True
                                    If fnCrearPComercialZPL(vAñadir, pnDescripcion.Tag, pnDescripcion.Text, Grid.get_TextMatrix(i, vCNSer), vTipoImpresora) = False Then
                                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                    End If
                                Next
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                            End Try
                            '---------------------------------------------------------
                    End Select

                    sbImprimirEtiquetaRFID(vTipoImpresora) 'IMPRIMIR                                
                    '=======================================================

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)



                Case 1 'SALIR                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Formulario"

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

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------


            'CentraForm()

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Screen.PrimaryScreen.WorkingArea.Height ' Me.Parent.ClientSize.Height
            Me.Left = (Screen.PrimaryScreen.WorkingArea.Width - Me.Width) / 2
            'Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            



            If fnAbrirTablas() = False Then vSalir = True : Exit Sub



            pnDescripcion.Tag = vTraspasa.Split("|")(0) 'referencia
            pnDescripcion.Text = vTraspasa.Split("|")(1) 'descripcion
            pnFaltan.Tag = vTraspasa4 'tipo tag (FRHE / FRHC / FRHO)
            aAlfG(idxNSer).Text = pnFaltan.Tag
            vTraspasa = ""
            vTraspasa4 = ""

            '---- Nº DOCUMENTO -------------------------------------------------
            pnNDocumento.Text = vTraspasa1
            vTraspasa1 = ""
            '-------------------------------------------------------------------

            '---- LINEA DOCUMENTO y CANTIDAD ----------------------------------------------
            vLDocumento = vTraspasa2.Split("|") '0=nº linea documento / 1=CANTIDAD
            vTraspasa2 = ""
            '-------------------------------------------------------------------

            '---- PROVEEDOR ------------------------------------------------------
            pnProveedor.Tag = vTraspasa3.Split("|")(0) 'codigo
            pnProveedor.Text = vTraspasa3.Split("|")(0) & " - " & vTraspasa3.Split("|")(1) 'codigo - nombre
            vTraspasa3 = ""
            '---------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid()

        sbLeer()

        Cursor = Cursors.Default

        aAlfG(idxNSer).Focus()

    End Sub

#End Region



#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub AlfG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGrid.PrimerText Then CGrid.LineaAtras()

                Case 34 'AvPag
                    If vIndice = CGrid.PrimerText Then CGrid.LineaAlante()

                Case 35  'Fin
                    If vIndice = CGrid.PrimerText Then SV.Value = SV.Maximum

                Case 36  'Inicio
                    If vIndice = CGrid.PrimerText Then SV.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub AlfG_Boton_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case vIndice
                Case 0 'nº de serie
                    Dim vFaltanNSeries As Short = SDbl(vLDocumento(1)) - (SV.Maximum - 1)

                    If vFaltanNSeries = 0 Then
                        MsgBox("Ya están generados todos los Nº de serie.", MsgBoxStyle.Information)
                        aAlfG(idxNSer).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Generar todos los números de serie?" & vbCrLf & vbCrLf & "(" & vFaltanNSeries & " números de serie).", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        vFaltanNSeries = 1
                    End If

                    For n As Short = 1 To vFaltanNSeries
                        Select Case pnFaltan.Tag
                            Case strTipoTag.Carenado
                                aAlfG(vIndice).Text = fnCrearNSerieCarenado()

                            Case strTipoTag.Emisor
                                aAlfG(vIndice).Text = fnCrearNSerieEmisor()

                            Case strTipoTag.PComercial
                                aAlfG(vIndice).Text = fnCrearNSerieProductoComercial()
                        End Select

                        sbGrabarNSerie(vFaltanNSeries) 'Cargar Nserie en Grid
                    Next
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGrid_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGrid.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    SV.Value = 1

                Case 1 'fin
                    SV.Value = SV.Maximum

                Case 2 'RePag                
                    CGrid.LineaAtras()

                Case 3 'AvPag
                    CGrid.LineaAlante()

                Case 4 'Insert                    
                    CGrid.BotonInsertarLinea(1)

                Case 5 'Sup
                    If CGrid.Text(SV.Value, vCNSer) = "" Then Exit Sub

                    If MsgBox("¿Eliminar Nº de serie?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    Dim vIdTabla As Short = 0
                    Select Case pnFaltan.Tag
                        Case strTipoTag.Carenado
                            vIdTabla = iCar

                        Case strTipoTag.Emisor
                            vIdTabla = iEmi

                        Case strTipoTag.PComercial
                            vIdTabla = iPCo
                    End Select

                    Dim vSQL As String = "DELETE FROM " & lsTablas(vIdTabla).Tabla_Parseada & " WHERE NSerie='" & CGrid.Text(SV.Value, vCNSer) & "'"
                    If lsTablas(vIdTabla).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(vIdTabla), Name, "[vSQL=" & vSQL & "] - " & lsTablas(vIdTabla).ErrorDesc)
                        Exit Sub
                    End If

                    sbGrabarAccionUsuario(Name, "NSerie de compra eliminado.", vCodOper, "[NSerie=" & CGrid.Text(SV.Value, vCNSer) & "]")

                    CGrid.BotonSuprimirLinea()
                    sbMostrarFaltan()

                Case 6 'Grabar línea                    
                    FocoGrid_Enter(sender, e)
            End Select

            aAlfG(idxNSer).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        Try
            If e.NewRange.r1 < 0 Or e.NewRange.c1 < 0 Then Exit Sub
            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If aAlfG(idxNSer).Text = "" Then
            aAlfG(idxNSer).Text = pnFaltan.Tag
        End If

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click
        aAlfG(CGrid.PrimerText).Focus()
    End Sub

    Private Sub FocoGrid_Enter(sender As Object, e As System.EventArgs) Handles FocoGrid.Enter

        sbGrabarNSerie(1)

    End Sub

    Private Sub ScrollVertical_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles SV.Scroll
        ScrollVertical_ValueChanged(sender, e)
    End Sub

    Private Sub ScrollVertical_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SV.ValueChanged
        CGrid.MueveScroll()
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

    'Devuelve el ID de la línea
    Private Function fnAsignarNSerie(pNSerie As String) As Boolean
        Dim vReg As DataRow
        Dim vSQL As String = ""

        fnAsignarNSerie = False

        Select Case pnFaltan.Tag
            Case strTipoTag.Carenado
                '---- comprobar si existe NSerie ----
                vSQL = "select Nserie from " & lsTablas(iCar).Tabla_Parseada & " where nserie='" & pNSerie & "'"
                vReg = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    MsgBox("El Nº de serie ya existe.", MsgBoxStyle.Exclamation)
                    Exit Function
                Else
                    If fnGrabarCarenado(vCodOper, pnDescripcion.Tag, "P" & pnProveedor.Tag & pnNDocumento.Text & vLDocumento(0).ToString.PadLeft(8, "0"), pNSerie) <> "" Then
                        '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                        With vRegMovimientosNSerie
                            .TipoMov = eTiposMovimientosNSerie.EntradaCompra
                            .Fecha = Now.ToString("dd/MM/yyyy")
                            .Hora = Now.ToString("HH:mm:ss")
                            .NumeroDoc = pnNDocumento.Text & "|" & pnProveedor.Tag
                            .NSerie = pNSerie
                        End With
                        fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                        '----------------------------------------------------------

                        fnAsignarNSerie = True
                    End If
                End If
                '------------------------------------



            Case strTipoTag.Emisor
                '---- comprobar si existe NSerie ----
                vSQL = "select Nserie from " & lsTablas(iEmi).Tabla_Parseada & " where nserie='" & pNSerie & "'"
                vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    MsgBox("El Nº de serie ya existe.", MsgBoxStyle.Exclamation)
                    Exit Function
                Else
                    If fnGrabarEmisor(pnDescripcion.Tag, "P" & pnProveedor.Tag & pnNDocumento.Text & vLDocumento(0).ToString.PadLeft(8, "0"), "", vCodOper, "", "", "", pNSerie) <> "" Then
                        '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                        With vRegMovimientosNSerie
                            .TipoMov = eTiposMovimientosNSerie.EntradaCompra
                            .Fecha = Now.ToString("dd/MM/yyyy")
                            .Hora = Now.ToString("HH:mm:ss")
                            .NumeroDoc = pnNDocumento.Text & "|" & pnProveedor.Tag
                            .NSerie = pNSerie
                        End With
                        fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                        '----------------------------------------------------------

                        fnAsignarNSerie = True
                    End If
                End If
                '------------------------------------



            Case strTipoTag.PComercial
                sbAsignarPComercial(pNSerie)
                fnAsignarNSerie = True
        End Select

    End Function

#End Region



#Region "Procedimientos"
    Private Sub sbGrabarNSerie(pFaltan As Short)

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'Comprobar si se introdujo Código
        If aAlfG(CGrid.PrimerText).Text = "" Then aAlfG(CGrid.PrimerText).Focus() : Exit Sub

        If pnFaltan.BackColor = Color.Green Then
            MsgBox("Ya están completados los Nº de serie de la línea.", vbInformation)
            Exit Sub
        End If

        If aAlfG(idxNSer).Text.Substring(0, Len(pnFaltan.Tag)) <> pnFaltan.Tag Then
            MsgBox("Nº de serie incorrecto." & vbCrLf & vbCrLf & "Introducir un Nº de serie de tipo '" & pnFaltan.Tag & "'.", vbExclamation)
            aAlfG(idxNSer).Text = pnFaltan.Tag
            aAlfG(idxNSer).Focus()
            Exit Sub
        End If

        '---- comprobar longitud de Nº serie ------------
        Dim vLon As Short = 0

        Select Case pnFaltan.Tag
            Case strTipoTag.Carenado, strTipoTag.Emisor
                vLon = 15

            Case strTipoTag.PComercial
                vLon = 13
        End Select

        If aAlfG(idxNSer).Text.Length < vLon Or vLon = 0 Then
            MsgBox("Nº de serie incompleto." & vbCrLf & vbCrLf & "Los Nº de serie de tipo '" & pnFaltan.Tag & "' deben tener " & vLon & " caracteres.", vbExclamation)
            aAlfG(idxNSer).Focus()
            Exit Sub
        End If
        '-------------------------------------------------
        '=========================================================================================

        Try

            If fnAsignarNSerie(aAlfG(idxNSer).Text) = True Then
                CGrid.BotonGrabarLinea()
                sbMostrarFaltan()

                '---- IGNORAR MENSAJE CUANDO SE GRABAN VARIOS NSERIES SIMULTANEOS -----------
                If pFaltan = 1 Then
                    MsgBox("Nº de serie asignado.", vbInformation)
                End If
                '----------------------------------------------------------------------------
            End If

            aAlfG(idxNSer).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbAsignarPComercial(pNSerie As String)
        Dim vReg As DataRow

        vSQL = "select NSerie,Referencia,NDocCompra,Proveedor,LDocCompra FROM " & lsTablas(iPCo).Tabla_Parseada & " WHERE NSerie='" & pNSerie & "'"

        Try

            vReg = lsTablas(iPCo).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                '===================================================================================================
                'COMPROBAR SI YA ESTA ASIGNADO A UN DOCUMENTO
                '===================================================================================================
                Try

                    If vReg("NDocCompra") <> "" Then
                        If vReg("NDocCompra") <> pnNDocumento.Text Then
                            MsgBox("El Nº de serie '" & pNSerie & "' ya está asignado a un documento:" & vbCrLf & vbCrLf & "    - Nº Documento: " & vReg("NDocCompra") & vbCrLf & "    - Proveedor: " & vReg("Proveedor") & vbCrLf & "    - Nº Línea: " & vReg("LDocCompra"), MsgBoxStyle.Exclamation)
                            Exit Sub
                        Else
                            If (vReg("NDocCompra") = pnNDocumento.Text And vReg("Proveedor") = pnProveedor.Tag) And vReg("LDocCompra") <> SDbl(vLDocumento(0)) Then
                                MsgBox("El Nº de serie '" & pNSerie & "' ya está asignado a un documento:" & vbCrLf & vbCrLf & "    - Nº Documento: " & vReg("NDocCompra") & vbCrLf & "    - Proveedor: " & vReg("Proveedor") & vbCrLf & "    - Nº Línea: " & vReg("LDocCompra"), MsgBoxStyle.Exclamation)
                                Exit Sub
                            Else
                                Grid.Row = Grid.FindRow(aAlfG(idxNSer).Text)
                                Exit Sub
                            End If
                        End If
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                    Exit Sub
                End Try
                '===================================================================================================

                MsgBox("El Nº de serie '" & pNSerie & "' ya existe.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Exit Sub
        End Try

        vReg = Nothing
        '===================================================================================================



        '===================================================================================================
        'GRABAR N.DOCUMENTO
        '===================================================================================================
        Try

            If fnGrabar_PComercial(pnDescripcion.Tag, pNSerie, pnNDocumento.Text, pnProveedor.Tag, SDbl(vLDocumento(0))) = True Then
                '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                With vRegMovimientosNSerie
                    .TipoMov = eTiposMovimientosNSerie.EntradaCompra
                    .Fecha = Now.ToString("dd/MM/yyyy")
                    .Hora = Now.ToString("HH:mm:ss")
                    .NumeroDoc = pnNDocumento.Text & "|" & pnProveedor.Tag
                    .NSerie = pNSerie
                End With
                fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                '----------------------------------------------------------

                sbGrabarAccionUsuario(Name, "Nº de serie asignado a documento.", vCodOper, "[NSerie=" & pNSerie & "][NDocumento=" & pnNDocumento.Text & "][Proveedor=" & pnProveedor.Tag & "][LDocumento=" & SDbl(vLDocumento(0)) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[NSerie=" & pNSerie & "][NDocumento=" & pnNDocumento.Text & "][Proveedor=" & pnProveedor.Tag & "][LDocumento=" & SDbl(vLDocumento(0)) & "]")
        End Try
        '===================================================================================================

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Flechas = SV
            CGrid.Boton = FocoGrid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.AparienciaCajasAutomatica = False
            CGrid.LabelCont = BotoneraG
            'CGrid.MostrarCeroEnColumnas = "|1|2|"

            If CfgGriD.CapturaEnGrid = True Then
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGrid)

            CGrid.CtrlTexto = aAlfG

            CGrid.PrimerText = 0

            CGrid.NumLineas = 20



            Dim vAlto As Integer = Me.Height - Me.BorderFormSize.Height - oBar.Height - grpDatosDocumento.Height - BotoneraG.Height - aAlfG(idxNSer).Height
            Dim vNLineas As Integer = Int((vAlto - (BotoneraG.Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(1))
            CGrid.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                   0     
            CGrid.Titulos = "Nº Serie                "



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                0
            CGrid.NumCar = "15"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0
            CGrid.Decimales = "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0
            CGrid.Alinear = "0"
            CGrid.AlinearCab = "0"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0
            CGrid.TipoCampo = "A"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 1
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()
        Dim vLineaGrid As Short = 1
        Dim vTabla As String = ""
        Dim vSQL As String = ""
        Dim vFiltro As String = ""



        Try

            Select Case pnFaltan.Tag
                Case strTipoTag.Carenado
                    vTabla = lsTablas(iCar).Tabla_Parseada
                    vFiltro = "NumeroOF='P" & pnProveedor.Tag & pnNDocumento.Text & vLDocumento(0).ToString.PadLeft(8, "0") & "'"

                Case strTipoTag.Emisor
                    vTabla = lsTablas(iEmi).Tabla_Parseada
                    vFiltro = "NumeroOF='P" & pnProveedor.Tag & pnNDocumento.Text & vLDocumento(0).ToString.PadLeft(8, "0") & "'"

                Case strTipoTag.PComercial
                    vTabla = lsTablas(iPCo).Tabla_Parseada
                    vFiltro = "NDocCompra='" & pnNDocumento.Text & "' and Proveedor='" & pnProveedor.Tag & "' AND LDocCompra='" & SDbl(vLDocumento(0)) & "'"
            End Select

            vSQL = "select NSerie from " & vTabla & " WHERE " & vFiltro

            ReDim Gridarray(Grid.Cols - 1)

            lsTablas(iPCo).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iPCo).Lector) = False Then
                Do Until lsTablas(iPCo).Lector.Read = False
                    Gridarray(vCNSer) = lsTablas(iPCo).Lector("NSerie")
                    CGrid.CargaLineas(Gridarray, vLineaGrid)
                    vLineaGrid = vLineaGrid + 1
                Loop
            End If

            SV.Value = SV.Maximum

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iPCo).Lector_Cerrar()

        sbMostrarFaltan()

    End Sub

    Private Sub sbMostrarFaltan()
        Dim vFaltan As Short = SDbl(vLDocumento(1)) - (SV.Maximum - 1)

        Try
            If vFaltan = 0 Then
                pnFaltan.BackColor = Color.Green
                pnFaltan.Text = "NUMEROS DE SERIE COMPLETADOS"
            Else
                pnFaltan.BackColor = Color.Red
                pnFaltan.Text = "FALTAN " & vFaltan & " NUMEROS DE SERIE"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



End Class
