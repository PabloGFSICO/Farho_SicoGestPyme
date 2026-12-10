Public Class frmPreFacturarExpediciones

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCSel As Short = 0 'Columna check
    Dim vCNPed As Short = 1 'nº pedido.
    Dim vCNDoc As Short = 2 'nº documento (Tipo-Serie-Numero)
    Dim vCFec As Short = 3 'fecha documento
    Dim vCCli As Short = 4 'cliente (Nombre)
    Dim vCTran As Short = 5 'transporte
    Dim vCCodCli As Short = 6 'codigo cliente
    Dim vCId As Short = 7 'id documento    
    '================================================    

    Dim vSeleccionados As Short = 0

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'marcar todos
                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "1")
                    Next f

                    Grid.Focus()



                Case 1 'desmarcar todos                    
                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "0")
                    Next f

                    Grid.Focus()



                Case 2 'Pre-Facturar seleccionados
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Pre-Facturar documentos seleccionados?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Grid.Focus()
                        Exit Sub
                    End If

                    sbPreFacturarSeleccionados()

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)

                    sbLeerAlbaranes()



                Case 3 'salir
                    Close()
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
            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            '            Me.Height = Me.Parent.ClientSize.Height
            '           Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2

            Me.Top = 0
            Me.Left = 0
            Me.Height = Me.Parent.ClientSize.Height
            Me.Width = Me.Parent.ClientSize.Width
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
                Exit Sub
            End If

            sbLeerAlbaranes()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Try

            If Grid.Rows = 1 Then Exit Sub

            If Grid.Col = vCSel Then
                sbClickSeleccionar(Grid.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Grid_KeyDown(sender As Object, e As KeyEventArgs) Handles Grid.KeyDown

        If Grid.Row <= 0 Then Exit Sub

        If Grid(Grid.Row, vCSel) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickSeleccionar(Grid.Row)
        End If

    End Sub

#End Region

    '==================================================================================================================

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

    'DEVUELVE 'TRUE' SI FINALIZO EL PROCESO
    Private Sub sbPreFacturarSeleccionados()
        Dim vFiltroSeleccionados As String = ""
        Dim vSQL As String = ""

        For f As Short = 1 To Grid.Rows - 1
            If CGrid.Text(f, vCSel) = "1" Then 'TAG SELECCIONADO
                If vFiltroSeleccionados <> "" Then vFiltroSeleccionados = vFiltroSeleccionados & " or "
                vFiltroSeleccionados = vFiltroSeleccionados & "id=" & CGrid.Text(f, vCId)
            End If
        Next f

        If vFiltroSeleccionados = "" Then Exit Sub

        '==========================================================================================
        'ACTUALIZAR REGISTROS SELECCIONADOS
        '==========================================================================================            
        vSQL = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET PreFacturado='True' WHERE " & vFiltroSeleccionados

        Try
            If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Icab), Name, "[vSQL=" & vSQL & "]")
            Else
                sbGrabarAccionUsuario(Name, "Documentos Pre-Facturados.", vCodOper, "[Seleccionados=" & vFiltroSeleccionados & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, "[Actualizar registros Pre-Facturados]", "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '==========================================================================================            



        '==========================================================================================
        'ACTUALIZAR ESTADO DE LA REPARACION
        '==========================================================================================            
        Dim vSQL_NReparaciones As String = "(select NReparacion FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE (TipoDoc+Serie+Numero) IN (select (TipoDoc+Serie+Numero) FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE " & vFiltroSeleccionados & "))"
        vSQL = "UPDATE " & lsTablas(iRep).Tabla_Parseada & " SET Estado='" & eEstadoReparaciones.Despachada & "' WHERE Numero_Reparacion IN " & vSQL_NReparaciones

        Try
            If lsTablas(iRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iRep), Name, "[vSQL=" & vSQL & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, "[Actualizar registros reparaciones 'DESPACHADAS']", "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '==========================================================================================            



        '==========================================================================================
        'CREAR MOVIMIENTOS NSERIE DE VENTA
        '==========================================================================================            
        Dim vSQL_FiltroNDoc As String = "select '" & vAnoCurso & "'+Tipodoc+serie+numero FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE " & vFiltroSeleccionados
        Dim vSQL_Carenados As String = "select Nserie,NDocumento AS NDocumento from " & lsTablas(iCar).Tabla_Parseada & " where NDocumento IN (" & vSQL_FiltroNDoc & ")"
        Dim vSQL_Emisores As String = "select Nserie,NDocumento as NDocumento from " & lsTablas(iEmi).Tabla_Parseada & " where NDocumento IN (" & vSQL_FiltroNDoc & ")"
        Dim vSQL_PComerciales As String = "select Nserie,NDocumento as NDocumento from " & lsTablas(iPCo).Tabla_Parseada & " where NDocumento IN (" & vSQL_FiltroNDoc & ")"

        vSQL = "select NSerie,NDocumento FROM (" & vSQL_Carenados & " UNION ALL " & vSQL_Emisores & " UNION ALL " & vSQL_PComerciales & ") as NSeries"

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iMNSerie)

        Try
            lsTablasLocal(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                Do Until lsTablasLocal(iAux1).Lector.Read = False
                    With vRegMovimientosNSerie
                        .TipoMov = eTiposMovimientosNSerie.SalidaVenta
                        If lsTablasLocal(iAux1).Lector("NDocumento").ToString.Substring(4, 1) = "A" Or lsTablasLocal(iAux1).Lector("NDocumento").ToString.Substring(4, 1) = "D" Or lsTablasLocal(iAux1).Lector("NDocumento").ToString.Substring(4, 1) = "R" Then
                            .TipoMov = eTiposMovimientosNSerie.AbonoVenta
                        End If
                        .Fecha = Now.ToString("dd/MM/yyyy")
                        .Hora = Now.ToString("HH:mm:ss")
                        .NumeroDoc = lsTablasLocal(iAux1).Lector("NDocumento")
                        .NSerie = lsTablasLocal(iAux1).Lector("NSerie")
                    End With
                    fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabar movimientos Nseries] [vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))
        '==========================================================================================            

    End Sub

    Private Sub sbClickSeleccionar(pFila As Short, Optional pPonerValor As String = "")

        Try

            If CGrid.Text(pFila, vCSel) = "1" Then
                If pPonerValor = "" Or pPonerValor = "0" Then
                    CGrid.Text(pFila, vCSel) = "0"
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = imageList1.Images(0)
                    vSeleccionados = vSeleccionados - 1
                End If
            Else
                If pPonerValor = "" Or pPonerValor = "1" Then
                    CGrid.Text(pFila, vCSel) = "1"
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = imageList1.Images(1)
                    vSeleccionados = vSeleccionados + 1
                End If
            End If

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try

            sbInicializacionGrid(CGrid)

            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                  0        1      2      3      4        5          6      7
            CGrid.Titulos = "Pre-Fac|Pedido|Nº Doc.|Fecha|Cliente|Transporte|CodCliente|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5
            CGrid.NumCar = "001020014012040020"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                012345
            CGrid.Alinear = "202200"
            CGrid.AlinearCab = "202200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  012345
            CGrid.TipoCampo = "CAAFAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 8
            CGrid.ColInvisible = 2

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
            'Grid.ScrollBars = ScrollBars.Vertical
            Grid.ScrollBars = ScrollBars.Both

            CGrid.ListaDeImagenes(vCSel, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.ScrollBars = ScrollBars.Vertical

            Grid.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeerAlbaranes()
        Dim vLineaGrid As Integer = 0
        Dim vSQL As String = "select id,Fecha, (TipoDoc+'-'+Serie+'-'+Numero) as NDocumento,Cliente,Nombre,Pedido,EnviadoPor FROM " & lsTablas(Icab).Tabla_Parseada & " where TipoDoc='B' and Facturado<>'S' and PreFacturado='False' ORDER BY Fecha,NDocumento"

        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try

            lsTablas(Icab).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(Icab).Lector) = False Then
                Do Until lsTablas(Icab).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Grid(vLineaGrid, vCSel) = ""
                    Grid(vLineaGrid, vCNPed) = lsTablas(Icab).Lector("Pedido")
                    Grid(vLineaGrid, vCNDoc) = lsTablas(Icab).Lector("NDocumento")
                    Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(Icab).Lector("Fecha"), SentidoFecha.F_Leer)
                    Grid(vLineaGrid, vCCli) = lsTablas(Icab).Lector("Nombre")
                    Grid(vLineaGrid, vCTran) = lsTablas(Icab).Lector("EnviadoPor")
                    Grid(vLineaGrid, vCCodCli) = lsTablas(Icab).Lector("Cliente")
                    Grid(vLineaGrid, vCId) = lsTablas(Icab).Lector("id")

                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSel) = imageList1.Images(0)
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Grid.EndUpdate()
        Grid.Rows = vLineaGrid + 1
        Grid.ScrollBars = ScrollBars.Both

        lsTablas(Icab).Lector_Cerrar()

    End Sub

#End Region

End Class
