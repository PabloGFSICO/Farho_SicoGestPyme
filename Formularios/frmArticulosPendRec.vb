Public Class frmArticulosPendRec

#Region "Definiciones"
    Dim peF2Art As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================
    'Declaraciones para Grid Pedidos
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCFec As Short = 0 'Col. Fecha
    Dim vCNPed As Short = 1 'Col. Nº pedido
    Dim vCPro As Short = 2 'Col. Proveedor
    Dim vCRef As Short = 3 'Col. Referencia
    Dim vCCPed As Short = 4 'Col. cantidad pedida
    Dim vCCRec As Short = 5 'Col. cantidad recibida
    Dim vCCPen As Short = 6 'Col. cantidad pendiente recibir
    Dim vCPrev As Short = 7 'Col. previsto recepcion    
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
                Case 0 'articulo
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
                Case 0 'articulo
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
            Case 0 'articulo
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*"
                    pnDesArticulo.Text = "( * = Todos los Artículos )"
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

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Ejecutar consulta
                    sbLeerArticulosPendientes()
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
            CGrid = Nothing
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.BringToFront()
            '-----------------------------------------------------------            

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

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

        sbConfiguraTitulosGrid()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        sbLeerarticulospendientes()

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

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGrid.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGrid)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            'Dim vNLineas As Integer = Int((pnMedio.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            Dim vNLineas As Integer = Int(pnMedio.Height / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                  0       1         2         3             4           5             6           7
            CGrid.Titulos = "Fecha|Nº Pedido|Proveedor|Referencia|Cant.Pedida|Cant.Recibida|Cant.Pendiente|Prev.Entrega"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7
            CGrid.NumCar = "010010040020008008008010"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias            
            '                   0 1 2 3                   4                                              5                                            6                                   7
            CGrid.Decimales = "00000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234567
            CGrid.Alinear = "22001112"
            CGrid.AlinearCab = "22002222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234567
            CGrid.TipoCampo = "FAAANNNF"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 8
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Configurar controles de Totales ------------------------------
            aNum(0).NumDecimales = vDecimales.Unidades
            aNum(1).NumDecimales = vDecimales.Unidades
            aNum(2).NumDecimales = vDecimales.Unidades

            aNum(0).Width = Grid.ColumnCollection(vCCPed).Width + 1
            aNum(0).Left = Grid.ColumnCollection(vCCPed).Left
            aNum(1).Width = Grid.ColumnCollection(vCCRec).Width + 1
            aNum(1).Left = Grid.ColumnCollection(vCCRec).Left
            aNum(2).Width = Grid.ColumnCollection(vCCPen).Width + 1
            aNum(2).Left = Grid.ColumnCollection(vCCPen).Left
            pnTotal.Left = aNum(0).Left - pnTotal.Width
            '-------------------------------------------------------------------

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = False

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18 '+18 = ancho scroll            
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerArticulosPendientes()
        Dim vTotalPed As Double = 0
        Dim vTotalRec As Double = 0
        Dim vTotalPen As Double = 0
        Dim vLineaGrid As Integer = 0
        Dim vSQLNombrePro As String = "(select NombreComercial from " & lsTablas(iPro).Tabla_Parseada & " where codigo=d.Proveedor) AS NombreProveedor"
        Dim vSQLFiltroCabecera As String = "(select año,Serie,Numero,fecha  from " & lsTablas(iCPPro).Tabla_Parseada & " where Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & ") c"
        Dim vSQL As String = "SELECT *," & vSQLNombrePro & " FROM " & lsTablas(iDPPro).Tabla_Parseada & " d, " & vSQLFiltroCabecera & " WHERE d.situacion='0' AND d.Serie=c.Serie and d.Numero=c.Numero and d.año=c.año"

        '===================================================================
        'FILTRO REFERENCIA
        '===================================================================
        If aAlf(0).Texto = "" Then aAlf(0).Text = "*"
        If aAlf(0).Text.Substring(0, 1) = "*" Then 'TODOS LOS ARTICULOS
            vSQL = vSQL & " ORDER BY c.fecha desc,d.proveedor,d.serie,d.numero"
        Else
            vSQL = vSQL & " AND d.referencia='" & aAlf(0).Text & "' ORDER BY c.fecha desc,d.proveedor,d.serie,d.numero desc"
        End If
        '===================================================================

        Cursor = Cursors.WaitCursor

        Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iDPPro).SeleccionarSQLaDataReader(vSQL)

        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try
            If IsNothing(vReaderSQL) = False Then
                Do Until vReaderSQL.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Grid(vLineaGrid, vCFec) = fnValidaFecha(vReaderSQL("fecha"), SentidoFecha.F_Leer)
                    Grid(vLineaGrid, vCNPed) = vReaderSQL("Serie") & "-" & vReaderSQL("Numero")
                    Grid(vLineaGrid, vCPro) = vReaderSQL("proveedor") & "-" & vReaderSQL("nombreproveedor") & ""
                    Grid(vLineaGrid, vCRef) = vReaderSQL("referencia")
                    Grid(vLineaGrid, vCCPed) = IIf(vReaderSQL("unidades") = 0, "", vReaderSQL("unidades"))
                    Grid(vLineaGrid, vCCRec) = IIf(vReaderSQL("UniRecep") = 0, "", vReaderSQL("UniRecep"))
                    Grid(vLineaGrid, vCCPen) = vReaderSQL("unidades") - vReaderSQL("UniRecep")
                    If Grid(vLineaGrid, vCCPen) = 0 Then Grid(vLineaGrid, vCCPen) = ""

                    Grid(vLineaGrid, vCPrev) = IIf(vReaderSQL("fechaEntrega") = 0, Nothing, fnValidaFecha(vReaderSQL("fechaEntrega"), SentidoFecha.F_Leer))

                    vTotalPed = vTotalPed + SDbl(Grid(vLineaGrid, vCCPed))
                    vTotalRec = vTotalRec + SDbl(Grid(vLineaGrid, vCCRec))
                    vTotalPen = vTotalPen + SDbl(Grid(vLineaGrid, vCCPen))
                Loop

                aNum(0).Text = vTotalPed
                aNum(1).Text = vTotalRec
                aNum(2).Text = vTotalPen

                Grid.EndUpdate()

                If CGrid.NumLineas > vLineaGrid + 1 Then
                    Grid.Rows = CGrid.NumLineas
                Else
                    Grid.Rows = vLineaGrid + 1
                End If

                '---- scroll -------------------------
                If Grid.Rows > CGrid.NumLineas Then
                    Grid.ScrollBars = ScrollBars.Vertical
                End If
                '------------------------------------

                Grid.Row = 1
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vReaderSQL) = False Then
            If vReaderSQL.IsClosed = False Then vReaderSQL.Close()
            vReaderSQL = Nothing
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            For i As Integer = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            CGrid.Borra_Grid()
            pnDesArticulo.Text = "(* = Todos los Artículos )"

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

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 3)

    End Sub

#End Region

End Class
