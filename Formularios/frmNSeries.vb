Public Class frmNSeries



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

    Dim vNDocumento() As String '0=Año / 1=Tipo / 2=Serie / 3=Numero 
    Dim vLDocumento() As String   '0=linea documento / 1=Cantidad
    Dim vNPedido() As String '0=año / 1=serie / 2=numero / 3=Linea pedido    
    Dim vTipoProducto As String = ""

#End Region



    'Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.KeyDown, AddressOf Me.AlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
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
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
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
                Case 0 'SALIR                                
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
            vTraspasa = ""

            '---- Nº DOCUMENTO -------------------------------------------------
            vNDocumento = vTraspasa1.Split("-") 'año-tipo-serie-numero            
            pnNDocumento.Text = vNDocumento(1) & "-" & vNDocumento(2) & "-" & vNDocumento(3)
            vTraspasa1 = ""
            '-------------------------------------------------------------------

            '---- LINEA DOCUMENTO y CANTIDAD ----------------------------------------------
            vLDocumento = vTraspasa2.Split("|") '0=nº linea documento / 1=CANTIDAD
            vTraspasa2 = ""
            '-------------------------------------------------------------------

            '---- TIPO PRODUCTO ------------------------------------------------
            vTipoProducto = vTraspasa3
            vTraspasa3 = ""
            '-------------------------------------------------------------------

            '---- CLIENTE ------------------------------------------------------
            pnCliente.Tag = vTraspasa4.Split("-")(0) 'codigo
            pnCliente.Text = vTraspasa4.Split("-")(0) & " - " & vTraspasa4.Split("-")(1) 'codigo - nombre
            vTraspasa4 = ""
            '-------------------------------------------------------------------

            '---- Nº PEDIDO ----------------------------------------------------
            vNPedido = vTraspasa5.Split("-")
            vTraspasa5 = ""
            '-------------------------------------------------------------------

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

        sbLeer(vTipoProducto)

        '=========================================================================================================================================
        'comprobar si es pedido para mostrar los numeros de serie asignados al pedido con la pistola RFID
        '=========================================================================================================================================
        'si ya están completos los numeros de serie, no se muestra la pantalla de seleccion
        If pnFaltan.BackColor <> Color.Green Then
            If IsNothing(vNPedido) = False Then
                If vNPedido(0) <> "" Then
                    If fnNSeriePedidoPendiente() = True Then
                        vTraspasa = vNPedido(0) & "-" & vNPedido(1) & "-" & vNPedido(2) & "-" & vNPedido(3)
                        vTraspasa1 = pnCliente.Text
                        vTraspasa2 = vNDocumento(0) & "-" & vNDocumento(1) & "-" & vNDocumento(2) & "-" & vNDocumento(3) & "-" & vLDocumento(0) 'año-tipo-serie-numero-linea

                        AbreForm(frmSelecNSerie, True)
                        frmSelecNSerie.Dispose()

                        sbLeer(vTipoProducto)
                    End If
                End If
            End If
        End If
        '=========================================================================================================================================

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

    Private Sub aAlfG_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case vIndice
                Case idxNSer   'nserie
                    If vTipoProducto = strTiposProductosConstantes.cProductoComercial Then 'CO=Productos comerciales
                        vIdxTablaBusca = iPCo
                    ElseIf vTipoProducto = strTiposProductosConstantes.cProductoTerminado Then  'TR=Producto terminado
                        vIdxTablaBusca = iEmi
                    Else
                        vIdxTablaBusca = iCar 'C=Carenado (SubTipo)
                    End If

                    vFiltroBusca = "NDocumento='' and referencia='" & pnDescripcion.Tag & "'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfG(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfG(idxNSer).Focus()
                    Else
                        aAlfG(idxNSer).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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
                    If fnActualizarAsignacionNSerie("NDocumento='',LDocumento='0'", "NSerie='" & aAlfG(idxNSer).Text & "'") = True Then
                        sbGrabarAccionUsuario(Name, "NSerie desvinculado de documento de venta.", vCodOper, "[NSerie=" & CGrid.Text(SV.Value, vCNSer) & "]")
                        CGrid.BotonSuprimirLinea()
                        sbMostrarFaltan()
                    End If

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
            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click
        aAlfG(CGrid.PrimerText).Focus()
    End Sub

    Private Sub FocoGrid_Enter(sender As Object, e As System.EventArgs) Handles FocoGrid.Enter

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'Comprobar si se introdujo Código
        If aAlfG(CGrid.PrimerText).Text = "" Then aAlfG(CGrid.PrimerText).Focus() : Exit Sub

        If pnFaltan.BackColor = Color.Green Then
            MsgBox("Ya están completados los Nº de serie de la línea.", vbInformation)
            Exit Sub
        End If
        '=========================================================================================

        Try

            If fnAsignarNSerie(aAlfG(idxNSer).Text) = True Then
                CGrid.BotonGrabarLinea()
                sbMostrarFaltan()
                MsgBox("Nº de serie asignado.", vbInformation)
            End If

            aAlfG(idxNSer).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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
        Dim vSQL As String = "select NSerie,Referencia,NDocumento,LDocumento FROM "
        Dim vReg As DataRow

        fnAsignarNSerie = False

        '===================================================================================================
        'COMPROBAR SI EXISTE EL Nº DE SERIE
        '===================================================================================================
        Try

            Select Case vTipoProducto
                Case strSubTiposProductosConstantes.cCarenado  'carenado
                    vSQL = vSQL & lsTablas(iCar).Tabla_Parseada

                Case strTiposProductosConstantes.cProductoTerminado 'emisor
                    vSQL = vSQL & lsTablas(iEmi).Tabla_Parseada

                Case strTiposProductosConstantes.cProductoComercial
                    vSQL = vSQL & lsTablas(iPCo).Tabla_Parseada
            End Select

            vSQL = vSQL & " WHERE NSerie='" & pNSerie & "'"

            vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then
                MsgBox("No existe el Nº de serie '" & pNSerie & "'", MsgBoxStyle.Exclamation)
                Exit Function
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Exit Function
        End Try
        '===================================================================================================



        '===================================================================================================
        'COMPROBAR SI LA REFERENCIA SE CORRESPONDE CON LA LINEA DEL DOCUMENTO
        '===================================================================================================
        Try
            If vReg("Referencia") <> pnDescripcion.Tag Then
                MsgBox("La referencia '" & vReg("referencia") & "' del Nº de serie seleccionado no coincide con la referencia '" & pnDescripcion.Tag & "' del documento.", MsgBoxStyle.Exclamation)
                Exit Function
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Exit Function
        End Try
        '===================================================================================================



        '===================================================================================================
        'COMPROBAR SI YA ESTA ASIGNADO A UN DOCUMENTO
        '===================================================================================================
        Try

            If vReg("NDocumento") <> "" Then
                If (vReg("NDocumento") <> vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3)) Then
                    MsgBox("El Nº de serie '" & pNSerie & "' ya está asignado a un documento:" & vbCrLf & vbCrLf & "    - Nº Documento: " & vReg("NDocumento") & vbCrLf & "    - Nº Línea: " & vReg("LDocumento"), MsgBoxStyle.Exclamation)
                    Exit Function
                Else
                    If (vReg("NDocumento") = vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3)) And vReg("LDocumento") <> SDbl(vLDocumento(0)) Then
                        MsgBox("El Nº de serie '" & pNSerie & "' ya está asignado a un documento:" & vbCrLf & vbCrLf & "    - Nº Documento: " & vReg("NDocumento") & vbCrLf & "    - Nº Línea: " & vReg("LDocumento"), MsgBoxStyle.Exclamation)
                        Exit Function
                    Else
                        Grid.Row = Grid.FindRow(aAlfG(idxNSer).Text)
                        Exit Function
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Exit Function
        End Try
        '===================================================================================================



        '===================================================================================================
        'GRABAR N.DOCUMENTO
        '===================================================================================================
        Try

            If fnActualizarAsignacionNSerie("NDocumento='" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "',LDocumento='" & SDbl(vLDocumento(0)) & "'", "NSerie='" & pNSerie & "'") = True Then
                fnAsignarNSerie = True
                sbGrabarAccionUsuario(Name, "Nº de serie asignado a documento.", vCodOper, "[NSerie=" & pNSerie & "][NDocumento=" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "][LDocumento=" & SDbl(vLDocumento(0)) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[NSerie=" & pNSerie & "][NDocumento=" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "][LDocumento=" & SDbl(vLDocumento(0)) & "]")
        End Try
        '===================================================================================================

    End Function

    Private Function fnNSeriePedidoPendiente() As Boolean
        'INDICA SI HAY NUMEROS DE SERIE EN PEDIDO PENDIENTES DE ASIGNAR
        Dim vReg As DataRow
        Dim vSQLEmisores As String = "(select COUNT(NSerie) from " & lsTablas(iEmi).Tabla_Parseada & " WHERE NPedido='" & vNPedido(0) & vNPedido(1) & vNPedido(2) & "' And LPedido='" & vNPedido(3) & "' and NDocumento='') As NumEmisores"
        Dim vSQLPComerciales As String = "(Select COUNT(NSerie) from " & lsTablas(iPCo).Tabla_Parseada & " WHERE NPedido='" & vNPedido(0) & vNPedido(1) & vNPedido(2) & "' And LPedido='" & vNPedido(3) & "' and NDocumento='') As NumPComerciales"

        fnNSeriePedidoPendiente = False

        Try
            vSQL = "select " & vSQLEmisores & ", " & vSQLPComerciales
            vReg = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                If vReg("NumEmisores") > 0 Or vReg("NumPComerciales") > 0 Then
                    fnNSeriePedidoPendiente = True
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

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

    Private Sub sbLeer(pTipoProducto As String)
        Dim vLineaGrid As Short = 1
        Dim vSQL As String = "Select NSerie FROM "
        Dim vFiltro As String = "NDocumento='" & vNDocumento(0) & vNDocumento(1) & vNDocumento(2) & vNDocumento(3) & "' and LDocumento='" & SDbl(vLDocumento(0)) & "'"



        Try

            If pTipoProducto = strTiposProductosConstantes.cProductoComercial Then
                vSQL = vSQL & " " & lsTablas(iPCo).Tabla_Parseada
            Else 'TR=Producto terminado                
                vSQL = vSQL & " " & lsTablas(iEmi).Tabla_Parseada
            End If

            vSQL = vSQL & " WHERE " & vFiltro

            ReDim Gridarray(Grid.Cols - 1)


            lsTablas(iEmi).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iEmi).Lector) = False Then
                Do Until lsTablas(iEmi).Lector.Read = False
                    Gridarray(vCNSer) = lsTablas(iEmi).Lector("NSerie")
                    CGrid.CargaLineas(Gridarray, vLineaGrid)
                    vLineaGrid = vLineaGrid + 1
                Loop
            End If

            SV.Value = SV.Maximum

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iEmi).Lector_Cerrar()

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
