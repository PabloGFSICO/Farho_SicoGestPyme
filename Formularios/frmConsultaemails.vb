Imports C1.Win.C1FlexGrid
Public Class frmConsultaemails

#Region "Definiciones"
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

    Dim vCdes As Integer = 0 'Col. documento
    Dim vCFec As Integer = 1 'col. Fecha
    Dim vCHora As Integer = 2 'col. Cliente
    Dim vCDocu As Integer = 3 'col. Nombre Cliente
    Dim vCPara As Integer = 4 'Col. referencia
    Dim vCCC As Integer = 5 'Col. Descripción
    '===========================================================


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


    Private Sub Usuario_SICOCombo_OnGotFocus(sender As Object, e As EventArgs) Handles Usuario.SICOCombo_OnGotFocus
        sbPoneBlancos(True)
    End Sub


#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex

                Case 0 'Seleccionar otro Cliente
                    Usuario.Focus()
                    Exit Sub


                Case 1 'SALIR                                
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
            VienedeAlbaranes = False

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

            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            FocoR.Left = FocoR.Width * -1

            '===================================================================================
            'Cargar loa usuarios
            '===================================================================================
            If lsTablas(iAcc).TotalRecords > 0 Then
                lsTablas(iAcc).MoveFrist()
                Do Until lsTablas(iAcc).Status = 9
                    Usuario.Items.Add(lsTablas(iAcc).Fila("CodUsuario") & "-" & lsTablas(iAcc).Fila("NomUsuario"))
                    lsTablas(iAcc).MoveNext()
                Loop
            End If
            '===================================================================================
            If Usuario.Items.Count > 0 Then Usuario.SelectedIndex = 0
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

#End Region

#Region "Grid"

    Private Sub Grid_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Grid.MouseMove

        Try


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub Grid_AfterResizeColumn(sender As Object, e As RowColEventArgs) Handles Grid.AfterResizeColumn
        Grid.ScrollBars = ScrollBars.Both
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
        '                    0        1     2          3     4   5
        CGrid.Titulos = "Destino|F.Envio|H.Envio|Documento|Para|C.C."

        ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
        ' Decimales. Si el Número de Caracteres es menor que la cabecera,
        ' se ajusta a la cabecera
        ' Cuando es Cliente y una las Referencias
        '                 0  1  2  3  4  5
        CGrid.NumCar = "050010010015050050"



        ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
        ' en dos y en el tipo Alfanumérico se suman los decimales al número de
        ' caracteres para dar el MaxCharacters de la TexBox
        ' Cuando es Cliente y una las Referencias
        '                   0 1 2 3 4 5 6 7                     8                                           9                             10                  11                                                  12                                  9 0 1 2                         3
        CGrid.Decimales = "000000000000"



        ' Alinear y AlinearCab son para justificar las columnas y cabeceras
        ' Alinear justifica también los TextBox
        ' 0 Izquierda
        ' 1 Derecha
        ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
        ' Cuando es Cliente y una las Referencias
        '                012345
        CGrid.Alinear = "022000"
        CGrid.AlinearCab = "222222"



        ' Tipo de Campo
        '   -A: Alfanumérico
        '   -T: Texto Numérico
        '   -L: Texto Alfabético
        '   -N: Numérico
        '   -F: Fecha
        '   -S: S/N
        '                  012345
        CGrid.TipoCampo = "AFAAAA"



        '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
        CGrid.NumCol = 6
        CGrid.ColInvisible = 0

        CGrid.Config_Grid()

        Grid.AllowResizing = C1.Win.C1FlexGrid.AllowResizingEnum.Columns
        Grid.ExtendLastCol = True
        Grid.ScrollBars = ScrollBars.Both
        Grid.ExplorerBar = Classic.ExplorerBarSettings.flexExMoveRows Or Classic.ExplorerBarSettings.flexExSortAndMove


        Dim vAncho As Integer = 0
        For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
            vAncho = vAncho + Grid.ColumnCollection(i).Width
        Next
        Grid.Width = vAncho + 18 '+18 = ancho scroll
        '------------------------------------------------------------
        '------------------------------------------------------------
        Panel1.Visible = False


    End Sub



    Private Sub sbLecturaSQL()
        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = ""
        Dim vFiltro As String = ""
        Dim vSQL As String = ""
        'Dim vSQLNombreCli As String = "(select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=dr.destino) AS NombreCliente"
        '------------------------------------------------

        '---- comprobar fechas --------------------------
        If IsDate(aFec(0).Text) = False Then aFec(0).Text = Now.ToString("dd/MM/yyyy")
        If IsDate(aFec(1).Text) = False Then aFec(1).Text = Now.ToString("dd/MM/yyyy")
        '------------------------------------------------

        vFiltro = "Usuario='" & Usuario.Text.ToString.Substring(0, 2) & "'"
        vFiltroFecha = "Fechaenvio>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fechaenvio<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

        '----------------------------------------
        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        vSQL = "SELECT * FROM " & lsTablas(iEEnv).Tabla_Parseada & " dr WHERE " & vFiltro & " and " & vFiltroFecha & " order by Fechaenvio"

        Cursor = Cursors.WaitCursor

        fnAbreTablaAux(iAuxCli, iEEnv, Name)

        Try
            lsTablas(iAuxCli).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iAuxCli).Lector) = False Then
                Do Until lsTablas(iAuxCli).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    If lsTablas(iAuxCli).Lector("destino") = "" Then
                        Grid(vLineaGrid, vCdes) = ""
                    Else
                        'O=Oferta / PP=Pedido Proveedor / A=Albaran / F=Factura
                        Select Case lsTablas(iAuxCli).Lector("tipo")
                            Case "O", "A", "F" 'leer nombre decliente
                                Grid(vLineaGrid, vCdes) = lsTablas(iAuxCli).Lector("destino") & " - " & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & lsTablas(iAuxCli).Lector("destino") & "'")

                            Case "PP" 'leer nombre proveedor
                                Grid(vLineaGrid, vCdes) = lsTablas(iAuxCli).Lector("destino") & " - " & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "codigo='" & lsTablas(iAuxCli).Lector("destino") & "'")

                            Case Else 'Tipo destino desconocido
                                Grid(vLineaGrid, vCdes) = "<<Tipo de destino desconocido>> (" & lsTablas(iAuxCli).Lector("Tipo") & ")"
                        End Select
                    End If

                    Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iAuxCli).Lector("Fechaenvio"), SentidoFecha.F_Leer)
                    Grid(vLineaGrid, vCHora) = lsTablas(iAuxCli).Lector("Horaenvio")
                    Grid(vLineaGrid, vCDocu) = lsTablas(iAuxCli).Lector("Numerodocumento")
                    Grid(vLineaGrid, vCPara) = lsTablas(iAuxCli).Lector("para")
                    Grid(vLineaGrid, vCCC) = lsTablas(iAuxCli).Lector("cc")
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        If IsNothing(lsTablas(iAuxCli).Lector) = False Then lsTablas(iAuxCli).Lector_Cerrar()

        fnCierraTablaAux(lsTablas(iAuxCli))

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

        Cursor = Cursors.Default

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGrid.Borra_Grid()
            If Usuario.Items.Count > 0 Then Usuario.SelectedIndex = 0

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub




#End Region

End Class
