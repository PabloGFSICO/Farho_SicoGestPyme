Imports C1.Win.C1FlexGrid
Public Class frmModificarecibos

#Region "Definiciones"
    Dim peF2Cli As ePermisosEspeciales

    Dim vCancela_Impresion As Boolean

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '===========================================================
    'Indices de columnas para Grid de recepciones por Documento
    '===========================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim Vdoc As Integer = 0
    Dim Vserie As Integer = 1
    Dim Vletra As Integer = 2
    Dim Vefecto As Integer = 3
    Dim Vtipo As Integer = 4
    Dim Vfecexp As Integer = 5
    Dim Vdfecvto As Integer = 6
    Dim Vimpo As Integer = 7
    Dim VBan As Integer = 8
    Dim VFRe As Integer = 9
    Dim VNRe As Integer = 10
    Dim Vtag As Integer = 11
    Dim Vaño As Integer = 12
    Dim Vfpago As Integer = 13






#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()


    End Sub

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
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
                Case 0 'Cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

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

                Case 5 'Forma de Pago
                    vIdxTablaBusca = iFPa

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aFec(2).Focus()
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
            Case 0 'Cliente
                'If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDescli.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    aAlf(vIndice).Focus()
                    Exit Sub
                End If

            Case 1 'Año
                'If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = vAnoCurso : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 2 'Serie
                'If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "001"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 3 'Nº Fatura
                'If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 4 'Extension
                'If aAlf(vIndice).FocoSiguiente <> aOpt(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "01"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 5 'Fpago
                'If aAlf(vIndice).FocoSiguiente <> aFec(2).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                sbLeer_Formas_Pago()
                If lsTablas(iFPa).Status = 4 Then aAlf(vIndice).Focus()

        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex

                Case 0 'Seleccionar otro Cliente
                    aAlf(0).Focus()
                    Exit Sub

                Case 1 'Suprime recibo
                    If Not IsNumeric(Grid.get_TextMatrix(Grid.Row, Vtag)) Then Grid.Focus() : Exit Sub

                    If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                        Grid.Focus()
                        Exit Sub
                    End If

                    If lsTablas(iGiros).Ejecuta_SQL_Conexion("delete from " & lsTablas(iGiros).Tabla_Parseada & " where id=" & SDbl(Grid.get_TextMatrix(Grid.Row, Vtag))) = False Then
                        sbERRORES(lsTablas(iGiros), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Else
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iGiros).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                    End If

                    sbLecturaSQL()
                    sbPon_Blancos_Datos_Recibos()

                Case 2 'SALIR                                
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
                Case 0 'Ejecutar consulta lectura por documento
                    sbLecturaSQL()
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
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            FocoR.Left = FocoR.Width * -1
            Focog.Left = Focog.Width * -1
            Docu.Items.Add("F - Factura")
            Docu.Items.Add("A - Abono")
            Docu.SelectedIndex = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraGrid()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Foco"


    Private Sub FocoR_Enter(sender As Object, e As System.EventArgs) Handles FocoR.Enter

        Try
            sbLecturaSQL()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles Focog.Enter

        Bt_01.Focus()

    End Sub


#End Region

#Region "Grid"

    Private Sub Grid_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs)

    End Sub


    Private Sub Grid_AfterResizeColumn(sender As Object, e As RowColEventArgs)

    End Sub


#End Region



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"



    Private Sub sbConfiguraGrid()

        CGrid.Tabla = Grid
        CGrid.Forma = Me
        CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
        CGrid.MostrarCeroEnColumnas = ""
        CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

        sbInicializacionGrid(CGrid)

        Dim vAlto As Integer = pnInferior.Height - Grid.Top
        Dim vNLineas As Integer = Int((vAlto - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
        CGrid.NumLineas = vNLineas

        '---- Para tapar el repintado al configurar la grid ---------
        Panel1.Size = Me.Size
        Panel1.Top = 0
        Panel1.Left = 0
        Panel1.Visible = True
        Panel1.BringToFront()
        '-------------------------------------------------------------
        ' Titulos: Cabeceras de la Grid            
        '                  0    1     2        3      4           5             6              7     
        CGrid.Titulos = "Doc.|Serie|Letra|Nº Efecto|Tipo|Fecha Expedición|Fecha Vencimiento|Importe Giro|Banco| FechaRem |NumRem|Tag|Año|Fpago"

        ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
        ' Decimales. Si el Número de Caracteres es menor que la cabecera,
        ' se ajusta a la cabecera
        ' Cuando es Cliente y una las Referencias
        '                 0  1  2  3  4  5  6  7 
        CGrid.NumCar = "001003001006008008008008008008001"


        ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
        ' en dos y en el tipo Alfanumérico se suman los decimales al número de
        ' caracteres para dar el MaxCharacters de la TexBox
        ' Cuando es Cliente y una las Referencias
        '                   0 1 2 3 4 5 6 7        
        CGrid.Decimales = "0000000000000002000000"



        ' Alinear y AlinearCab son para justificar las columnas y cabeceras
        ' Alinear justifica también los TextBox
        ' 0 Izquierda
        ' 1 Derecha
        ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
        ' Cuando es Cliente y una las Referencias
        '                01234567890
        CGrid.Alinear = "22220221222"
        CGrid.AlinearCab = "22222222222"



        ' Tipo de Campo
        '   -A: Alfanumérico
        '   -T: Texto Numérico
        '   -L: Texto Alfabético
        '   -N: Numérico
        '   -F: Fecha
        '   -S: S/N
        '                  01234567
        CGrid.TipoCampo = "AAAAAAANAAA"



        '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
        CGrid.NumCol = 14 '11
        CGrid.ColInvisible = 3

        CGrid.Config_Grid()

        Grid.ScrollBars = ScrollBars.Vertical


        Panel1.Visible = False


    End Sub


    Private Sub sbLecturaSQL()
        Dim vFiltroFecha As String = ""
        Dim vSQL As String = ""
        Dim vLineaGrid As Integer = 0
        ''------------------------------------------------
        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()


        fnAbreTablaAux(iAux1, iGiros, Me.Name)

        vFiltroFecha = "Fecha_Expedi>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha_Expedi<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

        vSQL = "Select * FROM " & lsTablas(iAux1).Tabla_Parseada & "  where " & vFiltroFecha & " And Cliente='" & aAlf(0).Text & "' order by fecha_expedi "
        Cursor = Cursors.WaitCursor

        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try

            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, Vdoc) = lsTablas(iAux1).Lector("Documento")
                Grid(vLineaGrid, Vserie) = lsTablas(iAux1).Lector("Numero_Giro").ToString.Substring(0, 3)
                Grid(vLineaGrid, Vletra) = lsTablas(iAux1).Lector("LetraSerie")
                Grid(vLineaGrid, Vefecto) = lsTablas(iAux1).Lector("Numero_Giro").ToString.Substring(3, 9)
                If lsTablas(iAux1).Lector("TipoDoc") = "R" Then Grid(vLineaGrid, Vtipo) = "RECIBO"
                If lsTablas(iAux1).Lector("TipoDoc") = "G" Then Grid(vLineaGrid, Vtipo) = "GIRO"
                If lsTablas(iAux1).Lector("TipoDoc") = "C" Then Grid(vLineaGrid, Vtipo) = "CONTADO"
                Grid(vLineaGrid, Vfecexp) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha_Expedi"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, Vdfecvto) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha_Vto"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, Vimpo) = lsTablas(iAux1).Lector("Importe")
                Grid(vLineaGrid, VBan) = lsTablas(iAux1).Lector("Codigo_Banco")
                Grid(vLineaGrid, VFRe) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha_Remesa"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, VNRe) = lsTablas(iAux1).Lector("Num_Remesa")
                Grid(vLineaGrid, Vtag) = lsTablas(iAux1).Lector("Id")
                Grid(vLineaGrid, Vaño) = lsTablas(iAux1).Lector("Año")
                Grid(vLineaGrid, Vfpago) = lsTablas(iAux1).Lector("Forma_Pago")
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        Grid.EndUpdate()

        If vLineaGrid > 0 Then
            Grid.Rows = vLineaGrid + 1

            '---- scroll -------------------------
            If Grid.Rows > CGrid.NumLineas Then Grid.ScrollBars = ScrollBars.Vertical
            '------------------------------------
            Grid.Row = 1
        End If


        Cursor = Cursors.Default

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            CGrid.Borra_Grid()
            pnDescli.Text = ""
            Despago.Text = ""
            For i As Integer = 0 To aAlf.Count - 1 : aAlf(i).Text = "" : Next i
            For i As Integer = 0 To aFec.Count - 1 : aFec(i).Text = "" : Next i
            aNum(0).Text = ""
            aOpt(0).Checked = True
            Docu.SelectedIndex = 0



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click
        sbPon_Datos_Recibos()

    End Sub


    Sub sbPon_Datos_Recibos()
        Try
            If Grid.get_TextMatrix(Grid.Row, Vdoc) = "F" Then Docu.SelectedIndex = 0 Else Docu.SelectedIndex = 1
            Nid.Text = Grid.get_TextMatrix(Grid.Row, Vtag)
            aAlf(1).Text = Grid.get_TextMatrix(Grid.Row, Vaño)   ' Año
            aAlf(2).Text = Grid.get_TextMatrix(Grid.Row, Vserie) ' Serie
            aAlf(3).Text = Grid.get_TextMatrix(Grid.Row, Vefecto).Substring(0, 6) ' Efecto
            aAlf(4).Text = Grid.get_TextMatrix(Grid.Row, Vefecto).Substring(7, 2) ' Extensión
            aAlf(5).Text = Grid.get_TextMatrix(Grid.Row, Vfpago)  ' Forma ^Pago

            If Grid.get_TextMatrix(Grid.Row, Vtipo) = "GIRO" Then aOpt(0).Checked = True
            If Grid.get_TextMatrix(Grid.Row, Vtipo) = "RECIBO" Then aOpt(1).Checked = True
            If Grid.get_TextMatrix(Grid.Row, Vtipo) = "CONTEDO" Then aOpt(2).Checked = True

            aFec(2).Text = Grid.get_TextMatrix(Grid.Row, Vfecexp)  ' Fecha Expedición
            aFec(3).Text = Grid.get_TextMatrix(Grid.Row, Vdfecvto)  ' Fecha Vencimiento
            aNum(0).Value = Grid.get_TextMatrix(Grid.Row, Vimpo)   ' Importe

            sbLeer_Formas_Pago()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sbLeer_Formas_Pago()
        Try
            Despago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(5).Text & "'")
            If lsTablas(iFPa).Status = 4 Then
                Despago.Text = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub Bt_01_Click(sender As Object, e As EventArgs) Handles Bt_01.Click

        If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
        If aAlf(1).Text = "" Then aAlf(1).Focus() : Exit Sub
        If aAlf(2).Text = "" Then aAlf(2).Focus() : Exit Sub
        If aAlf(3).Text = "" Then aAlf(3).Focus() : Exit Sub
        If aAlf(4).Text = "" Then aAlf(4).Focus() : Exit Sub
        If aAlf(5).Text = "" Then aAlf(5).Focus() : Exit Sub
        If aNum(0).Text = "" Then aNum(0).Focus() : Exit Sub

        sbGraba_recibo()

        sbLecturaSQL()

        sbPon_Blancos_Datos_Recibos()

        Grid.Focus()

    End Sub

    Sub sbGraba_recibo()
        Try
            If IsNumeric(Nid.Text) Then
                lsTablas(iGiros).GetDirect(SDbl(Nid.Text))
            Else
                lsTablas(iGiros).AddNew()
            End If

            If Docu.SelectedIndex = 0 Then
                lsTablas(iGiros).Fila("Documento") = "F"
            Else
                lsTablas(iGiros).Fila("Documento") = "A"
            End If
            lsTablas(iGiros).Fila("Numero_Giro") = aAlf(2).Text & aAlf(3).Text & "/" & aAlf(4).Text
            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(2).Text & "'") = True Then
                lsTablas(iGiros).Fila("LetraSerie") = lsTablas(iNDocE).Fila("Letra")
            End If
            lsTablas(iGiros).Fila("Cliente") = aAlf(0).Text
            If aOpt(0).Checked = True Then lsTablas(iGiros).Fila("TipoDoc") = "G"
            If aOpt(1).Checked = True Then lsTablas(iGiros).Fila("TipoDoc") = "R"
            If aOpt(2).Checked = True Then lsTablas(iGiros).Fila("TipoDoc") = "C"
            lsTablas(iGiros).Fila("Fecha_Expedi") = fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar)
            lsTablas(iGiros).Fila("Fecha_Vto") = fnValidaFecha(aFec(3).Text, SentidoFecha.F_Grabar)
            lsTablas(iGiros).Fila("Importe") = aNum(0).Value
            lsTablas(iGiros).Fila("Forma_Pago") = aAlf(5).Text
            lsTablas(iGiros).Fila("Año") = IIf(SDbl(aAlf(1).Text) < 2016, vAnoCurso, aAlf(1).Text)

            If IsNumeric(Nid.Text) Then
                lsTablas(iGiros).Update()
            Else
                lsTablas(iGiros).Fila("Codigo_Banco") = ""
                lsTablas(iGiros).Fila("Fecha_Remesa") = 0
                lsTablas(iGiros).Fila("Num_Remesa") = ""
                lsTablas(iGiros).Fila("PasadoConta") = False

                lsTablas(iGiros).Insert()
            End If

            If lsTablas(iGiros).Status <> 0 Then
                sbERRORES(lsTablas(iGiros), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbPon_Blancos_Datos_Recibos()
        Try
            For i As Integer = 2 To aAlf.Count - 1 : aAlf(i).Text = "" : Next i
            For i As Integer = 2 To aFec.Count - 1 : aFec(i).Text = "" : Next i
            Despago.Text = ""
            aOpt(0).Checked = True
            aNum(0).Text = ""
            Docu.SelectedIndex = 0
            Nid.Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub SicoBoton1_Click(sender As Object, e As EventArgs) Handles SicoBoton1.Click
        sbPon_Blancos_Datos_Recibos()
        aAlf(1).Focus()
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 6, 3)

    End Sub

#End Region

End Class
