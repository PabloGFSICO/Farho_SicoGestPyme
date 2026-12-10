Public Class frmGestionDevProveedor

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 16
    Dim vAMenu As Short = 10
    '------------------------------

    Dim peF2Pro As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================



    '================================================
    'GRID PENDIENTE DEVOLUCION
    '================================================
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCFecCab As Short = 0 'Col. Fecha 
    Dim vCHorCab As Short = 1 'Col. Hora    
    Dim vCRefCab As Short = 2 'Col. Referencia
    Dim vCDesCab As Short = 3 'Col. Descripcion
    Dim vCCanCab As Short = 4 'col. cantidad
    Dim vCxCab As Short = 5 'col. seleccion
    Dim vCNCab As Short = 6 'col. Nº transformado   
    '================================================

    Dim vSeleccionados As Short = 0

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

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'proveedor
                    If Not peF2Pro.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Pro.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iPro

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sbLeerProveedor()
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

        Try

            If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0 'proveedor
                    If aAlf(0).Text = "" Then
                        pnDesProveedor.Text = ""
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    sbLeerProveedor()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region


#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            Select Case oBotonera.SelectedIndex
                Case 0 'nuevo
                    AbreSicoForm(frmDevProveedorManual, True)
                    frmDevProveedorManual.Dispose()

                    sbLeerPendienteDevolucion()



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
                Case 0 'confirmar devolucion
                    If GPed.Rows = 1 Then
                        MsgBox("No hay registros pendientes de devolución.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If vSeleccionados = 0 Then
                        MsgBox("No hay registros seleccionados.", MsgBoxStyle.Information)
                        Exit Sub 'No hay registros seleccionados
                    End If

                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir 'Proveedor'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    If MsgBox("¿Confirmar devolución a proveedor?" & vbCrLf & vbCrLf & pnDesProveedor.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If



                    '===================================================================================================
                    'ACTUALIZAR REGISTRO [DEVOLUCIONES_PROVEEDOR]
                    '===================================================================================================
                    Dim vFiltroSeleccionados As String = ""

                    For f As Short = 1 To GPed.Rows - 1
                        If CGridPed.Text(f, vCxCab) = "1" Then 'SELECCIONADO
                            If vFiltroSeleccionados <> "" Then vFiltroSeleccionados = vFiltroSeleccionados & " or "
                            vFiltroSeleccionados = vFiltroSeleccionados & "NumeroDev='" & CGridPed.Text(f, vCNCab) & "'"
                        End If
                    Next f

                    vSQL = "UPDATE " & lsTablas(iDevPro).Tabla_Parseada & " SET FechaDev='" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & "', HoraDev='" & Now.ToString("HH:mm:ss") & "', OperarioDev='" & vCodOper & "', Proveedor='" & aAlf(0).Text & "' WHERE " & vFiltroSeleccionados

                    Try
                        If lsTablas(iDevPro).Ejecuta_SQL_Conexion(vSQL) = False Then
                            sbERRORES(lsTablas(iDevPro), Name, "[Actualizar devolucion a proveedor][vSQL=" & vSQL & "] - " & lsTablas(iDevPro).ErrorSQL)
                        Else
                            sbGrabarAccionUsuario(Name, "Devolucion a proveedor tramitada.", vCodOper, "[Proveedor=" & aAlf(0).Text & "][Seleccionados=" & vFiltroSeleccionados & "]")
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizar devolucion a proveedor][vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try
                    '===================================================================================================



                    sbLeerPendienteDevolucion()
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

        sbLeerPendienteDevolucion()

        Cursor = Cursors.Default

    End Sub

#End Region


#Region "Grid"

    Private Sub Gped_Click(sender As Object, e As EventArgs) Handles GPed.Click

        Try

            If GPed.Rows = 1 Then Exit Sub

            If GPed.Col = vCxCab Then
                sbClickSeleccionar(GPed.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Gped_KeyDown(sender As Object, e As KeyEventArgs) Handles GPed.KeyDown

        If GPed.Row <= 0 Then Exit Sub

        If GPed(GPed.Row, vCxCab) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickSeleccionar(GPed.Row)
        End If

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
            '                     0     1       2        3          4       5       6
            CGridPed.Titulos = "Fecha|Hora|Referencia|Descripción|Cantidad|Dev|NumeroDev"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5
            CGridPed.NumCar = "010008015040008001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2 3                  4                                  5
            CGridPed.Decimales = "00000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGridPed.Alinear = "220012"
            CGridPed.AlinearCab = "220012"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGridPed.TipoCampo = "FAAANC"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 7
            CGridPed.ColInvisible = 1

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGridPed.ColorLineaPar = Color.White
            CGridPed.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------          

            CGridPed.Config_Grid()

            CGridPed.ListaDeImagenes(vCxCab, imageList1)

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


    Private Sub sbLeerPendienteDevolucion()
        Dim vLineaGrid As Short = 0
        Dim vSQLDesArticulo As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=r.referencia),'<<REFERENCIA NO ENCONTRADA>>') AS DesArticulo"
        Dim vSQL As String = "SELECT Fecha,Hora,Referencia," & vSQLDesArticulo & ",Cantidad,NumeroDev FROM " & lsTablas(iDevPro).Tabla_Parseada & " r WHERE FechaDev=0 ORDER BY Fecha,Hora"

        CGridPed.Borra_Grid()
        GPed.ScrollBars = ScrollBars.None
        GPed.EndUpdate()
        GPed.Rows = 100000
        GPed.BeginUpdate()



        Try
            lsTablas(iDevPro).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iDevPro).Lector) = False Then
                Do Until lsTablas(iDevPro).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GPed(vLineaGrid, vCFecCab) = fnValidaFecha(lsTablas(iDevPro).Lector("fecha"), SentidoFecha.F_Leer)
                    GPed(vLineaGrid, vCHorCab) = lsTablas(iDevPro).Lector("Hora")
                    GPed(vLineaGrid, vCRefCab) = lsTablas(iDevPro).Lector("Referencia")
                    GPed(vLineaGrid, vCDesCab) = lsTablas(iDevPro).Lector("DesArticulo")
                    GPed(vLineaGrid, vCCanCab) = lsTablas(iDevPro).Lector("cantidad")
                    GPed(vLineaGrid, vCxCab) = ""
                    GPed(vLineaGrid, vCNCab) = lsTablas(iDevPro).Lector("NumeroDev")

                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCxCab) = imageList1.Images(0)
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCxCab) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        If IsNothing(lsTablas(iDevPro).Lector) = False Then
            lsTablas(iDevPro).Lector_Cerrar()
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

    End Sub

    Private Sub sbClickSeleccionar(pFila As Short, Optional pPonerValor As String = "")

        Try

            If CGridPed.Text(pFila, vCxCab) = "1" Then
                If pPonerValor = "" Or pPonerValor = "0" Then
                    CGridPed.Text(pFila, vCxCab) = "0"
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCxCab) = imageList1.Images(0)
                    vSeleccionados = vSeleccionados - 1
                End If
            Else
                If pPonerValor = "" Or pPonerValor = "1" Then
                    CGridPed.Text(pFila, vCxCab) = "1"
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCxCab) = imageList1.Images(1)
                    vSeleccionados = vSeleccionados + 1
                End If
            End If

            GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCxCab) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

    Private Sub sbLeerProveedor()

        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

        If lsTablas(iPro).GetEqual("Codigo='" & aAlf(vIndice).Text & "'") = False Then
            aAlf(vIndice).Text = ""
            pnDesProveedor.Text = ""
            aAlf(vIndice).Focus()
            Exit Sub
        Else
            pnDesProveedor.Text = lsTablas(iPro).Fila("NombreComercial")
        End If

    End Sub

#End Region

End Class
