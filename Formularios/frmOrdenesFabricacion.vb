Public Class frmOrdenesFabricacion

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 16
    Dim vAMenu As Short = 1
    'Dim peF2Cli As ePermisosEspeciales
    'Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Dim vIndice As Short
    Dim vSQL As String = ""
    Dim vReg As DataRow

    '===================================================
    'Declaraciones para GridOF (Ordenes de Fabricacion)
    '=================================================== 
    Dim CGridOF As New SicoClasesNET2013.clsGrid()
    Dim vCFec As Short = 0 'Fecha
    Dim vCHor As Short = 1 'hora    
    Dim vCCli As Short = 2 'nombre del cliente
    Dim vCRef As Short = 3 'Referencia
    Dim vCDes As Short = 4 'descripcion
    Dim vCCan As Short = 5 'Cantidad
    Dim vCEs As Short = 6 'Estado    
    Dim vCId As Short = 7 'ID
    Dim vCTOF As Short = 8 'Columna Tipo OF (Cliente / STOCK)
    Dim vCNPed As Short = 9 'Nº Pedido
    Dim vCAñoTablaOF As Short = 10 'año de la tabla
    Dim vCNumeroOF As Short = 11 'NumeroOF
    '================================================    

    '======================================================
    'Declaraciones para GridPed (Pedidos para Fabricacion)
    '====================================================== 
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCFecPedFab As Short = 0 'Fecha pedido
    Dim vCNPedFab As Short = 1 'Nº Pedido (Año-Serie-Numero)    
    Dim vCCliFab As Short = 2
    Dim vCRefFab As Short = 3 'Referencia
    Dim vCDesFab As Short = 4 'descripcion
    Dim vCCanFab As Short = 5 'Cantidad    
    Dim vCLinPFab As Short = 6 'linea pedido
    Dim vCAñoTablaFab As Short = 7 'año de la tabla
    Dim vCIdFab As Short = 8 'ID
    '================================================    

    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloVerde As C1.Win.C1FlexGrid.CellStyle
    Dim StyloNaranja As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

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
                Case 0 'salir
                    Close()



                Case 1 'nueva orden para stock                    
                    If fnMira_Acceso(eTipoAcceso.Acceso, 16, 4) = False Then
                        Exit Sub
                    End If

                    vTraspasa = ""
                    AbreForm(frmCreacionOrdenStock, True)
                    frmCreacionOrdenStock.Dispose()

                    sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando...", False, Color.Green)
                    sbLeerOrdenes()
                    sbMostrarMensaje(eTipoMensaje.Info, False)



                Case 2 'CONSULTAR ORDEN
                    If GridOF.Rows <= 1 Then Exit Sub
                    If CGridOF.Text(GridOF.Row, vCRef).ToString.Trim = "" Then Exit Sub

                    vTraspasa = GridOF.get_TextMatrix(GridOF.Row, vCAñoTablaOF) & "|" & GridOF.get_TextMatrix(GridOF.Row, vCId)

                    AbreForm(frmOrdenFabricacion, True)
                    frmOrdenFabricacion.Dispose()

                    sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando...", False, Color.Green)
                    sbLeerOrdenes()
                    sbMostrarMensaje(eTipoMensaje.Info, False)



                Case 3 'gestionar pedido a fabricar
                    If GridPed.Rows <= 1 Then Exit Sub
                    If CGridPed.Text(GridPed.Row, vCRefFab).ToString.Trim = "" Then Exit Sub

                    vTraspasa = GridPed.get_TextMatrix(GridPed.Row, vCAñoTablaFab) & "|" & GridPed.get_TextMatrix(GridPed.Row, vCIdFab)
                    vTraspasa1 = GridPed.get_TextMatrix(GridPed.Row, vCCliFab)  'nombre cliente
                    AbreForm(frmPedidoFabricacion, True, Me)
                    frmPedidoFabricacion.Dispose()

                    If vTraspasa <> "" Then
                        vTraspasa = ""

                        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando...", False, Color.Green)
                        sbLeerPedidos()
                        sbLeerOrdenes()
                        sbMostrarMensaje(eTipoMensaje.Info, False)
                    End If



                Case 4 'ANULAR ORDEN
                    If GridOF.Rows <= 1 Then Exit Sub
                    If CGridOF.Text(GridOF.Row, vCFec).ToString.Trim = "" Then Exit Sub

                    Dim vEliminarEscandallo As Boolean = False
                    Dim vNLPedido As Long = 0

                    '---- COMPROBAR EL ESTADO DE LA OF -------------------------------------
                    '(No se permite eliminar OF. Se debe gestionar los rechazos)                    
                    vSQL = "select Estado,numeroOF,NPedido,LPedido from " & lsTablas(iCOF).Tabla_Parseada & " where NumeroOF='" & GridOF(GridOF.Row, vCNumeroOF) & "'"
                    vReg = lsTablas(iCOF).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = True Then Exit Sub

                    If vReg("Estado") <> strEstadosFabricacion_Codigos.Preparacion And vReg("Estado") <> strEstadosFabricacion_Codigos.Linea Then
                        MsgBox("No se puede anular una orden de fabricación iniciada." & vbCrLf & "Debe de gestionar el rechazo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    vEliminarEscandallo = True
                    vNLPedido = vReg("LPedido")
                    '-----------------------------------------------------------------------------------------------






                    '---- comprobar Si tiene asignado aluminio ----                    
                    vSQL = "select NumeroOF from " & lsTablas(iIDAlu).Tabla_Parseada & " where NumeroOF='" & CGridOF.Text(GridOF.Row, vCNumeroOF).ToString.Trim & "'"
                    vReg = lsTablas(iIDAlu).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = False Then
                        MsgBox("La orden de fabricación tiene aluminio asignado." & vbCrLf & vbCrLf & "Para eliminar la orden de fabricación hay que rechazar el aluminio desde cualquiera de las fases de fabricación.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '----------------------------------------------



                    If MsgBox("¿Eliminar la orden de fabricación?" & vbCrLf & vbCrLf & CGridOF.Text(GridOF.Row, vCDes).ToString, MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub



                    '---- ELIMINAR CABECERA_OF --------------------------
                    Try
                        vSQL = "delete from " & lsTablas(iCOF).Tabla_Parseada & " where NumeroOF='" & CGridOF.Text(GridOF.Row, vCNumeroOF).ToString.Trim & "'"
                        If lsTablas(iCOF).Ejecuta_SQL_Conexion(vSQL) = False Then
                            sbERRORES(lsTablas(iCOF), Name, "[Eliminando Cabecera_OF][vSQL=" & vSQL & "]")
                            Exit Sub
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Eliminando Cabecera_OF][vSQL=" & vSQL & "]")
                        Exit Sub
                    End Try

                    sbGrabarAccionUsuario(Name, "Orden de fabricacion eliminada.", vCodOper, "[NumeroOF=" & CGridOF.Text(GridOF.Row, vCNumeroOF).ToString.Trim & "]")
                    '----------------------------------------------------

                    '---- ELIMINAR ESCANDALLO_OF ------------------------
                    If vEliminarEscandallo = True Then
                        Try
                            vSQL = "delete from " & lsTablas(iEOF).Tabla_Parseada & " where NumeroOF='" & GridOF(GridOF.Row, vCNumeroOF) & "'"
                            If lsTablas(iEOF).Ejecuta_SQL_Conexion(vSQL) = False Then
                                sbERRORES(lsTablas(iEOF), Name, "[Eliminando Escandallo_OF][vSQL=" & vSQL & "]")
                                Exit Sub
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Eliminando Escandallo_OF][vSQL=" & vSQL & "]")
                        End Try
                    End If
                    '----------------------------------------------------

                    '---- Actualizar Estado linea pedido ----------------
                    If CGridOF.Text(GridOF.Row, vCNPed) <> "" Then
                        Try
                            fnActualizarLineaPedidoCliente(CGridOF.Text(GridOF.Row, vCNPed).ToString.Split("-")(0), CGridOF.Text(GridOF.Row, vCNPed).ToString.Split("-")(1), CGridOF.Text(GridOF.Row, vCNPed).ToString.Split("-")(2), vNLPedido, eEstadoPedidosClientes.Fabricacion)
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Actualizar estado linea pedido] - " & ex.ToString)
                            Exit Sub
                        End Try
                    End If
                    '----------------------------------------------------

                    '---- Leer ordenes de fabricacion ---------------------------
                    Try
                        sbLeerOrdenes()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer Ordenes] - " & ex.ToString)
                    End Try
                    '-----------------------------------------------------------

                    '---- Leer pedidos para fabricacion ---------------------------
                    Try
                        sbLeerPedidos()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer pedidos] - " & ex.ToString)
                    End Try
                    '-----------------------------------------------------------



                Case 5 ' Enviar a Expedicion
                    If GridPed.Rows <= 1 Then Exit Sub
                    If CGridPed.Text(GridPed.Row, vCRefFab).ToString.Trim = "" Then Exit Sub

                    '---- COMPROBAR DISPONIBILIDAD DE STOCK ---------------------------------------
                    Dim vSQL As String = "select ActualizaAlmacen, " & fnSQLStockActual("", "", "", False, "") & " as StockActual FROM " & lsTablas(iArt).Tabla_Parseada & " a WHERE referencia='" & CGridPed.Text(GridPed.Row, vCRefFab) & "'"
                    Dim vReg As DataRow

                    vReg = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = False Then
                        If vReg("actualizaAlmacen") = "S" Then
                            If CGridPed.Value(GridPed.Row, vCCanFab) > vReg("StockActual") Then
                                MsgBox("Stock insuficiente.", MsgBoxStyle.Exclamation)
                                Exit Sub
                            End If
                        End If
                    End If
                    vReg = Nothing
                    '------------------------------------------------------------------------------

                    If MsgBox("¿Desea enviar a 'Expedición' " & CGridPed.Text(GridPed.Row, vCDesFab).ToString & " del Pedido " & CGridPed.Text(GridPed.Row, vCNPedFab).ToString & "?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub

                    '---- Actualizar Estado linea pedido ----------------
                    Try
                        fnActualizarLineaPedidoCliente(CGridPed.Text(GridPed.Row, vCNPedFab).ToString.Substring(0, 4), CGridPed.Text(GridPed.Row, vCNPedFab).ToString.Substring(5, 3), CGridPed.Text(GridPed.Row, vCNPedFab).ToString.Substring(9), CGridPed.Text(GridPed.Row, vCLinPFab), eEstadoPedidosClientes.Expedicion)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizar estado linea pedido] - " & ex.ToString)
                        Exit Sub
                    End Try
                    '----------------------------------------------------

                    '---- Leer pedidos a fabricar ---------------------------
                    Try
                        sbLeerPedidos()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer pedidos] - " & ex.ToString)
                    End Try
                    '--------------------------------------------------------



                Case 6 'quitar linea de fabricación
                    If GridPed.Rows <= 1 Then Exit Sub
                    If CGridPed.Text(GridPed.Row, vCRefFab).ToString.Trim = "" Then Exit Sub

                    If MsgBox("¿Desea quitar de 'Fabricación' " & CGridPed.Text(GridPed.Row, vCDesFab).ToString & " del Pedido " & CGridPed.Text(GridPed.Row, vCNPedFab).ToString & "?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub

                    '---- Actualizar estado linea pedido ------------
                    Try
                        fnActualizarLineaPedidoCliente(CGridPed.Text(GridPed.Row, vCNPedFab).ToString.Substring(0, 4), CGridPed.Text(GridPed.Row, vCNPedFab).ToString.Substring(5, 3), CGridPed.Text(GridPed.Row, vCNPedFab).ToString.Substring(9), CGridPed.Text(GridPed.Row, vCLinPFab), eEstadoPedidosClientes.Pendiente)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizar linea pedido] - " & ex.ToString)
                        Exit Sub
                    End Try
                    '------------------------------------------------

                    '---- Leer pedidos a fabricar ---------------------------
                    Try
                        sbLeerPedidos()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer pedidos] - " & ex.ToString)
                    End Try
                    '--------------------------------------------------------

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
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------

            sbInicializarColoresEstado()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid_Ped()
            sbConfiguraTitulosGrid_OF()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try



        '=======================================================================================
        'LEER PEDIDOS A FABRICAR Y ORDENES DE FABRICACION CREADAS
        '=======================================================================================        
        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando...", False, Color.Green)

        '---- Leer pedidos a fabricar ---------------------------
        Try
            sbLeerPedidos()
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leer pedidos]")
        End Try
        '--------------------------------------------------------



        '---- Leer ordenes de fabricacion ---------------------------
        Try
            sbLeerOrdenes()
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leer ordenes]")
        End Try
        '-----------------------------------------------------------
        '=======================================================================================

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        'sbQuitarInfo()
        sbMostrarMensaje(eTipoMensaje.Info, False)

    End Sub

#End Region



#Region "Grid"

    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles GridOF.DoubleClick

        If GridOF.Row <= 0 Then Exit Sub

        If GridOF(GridOF.Row, vCId) = "" Then Exit Sub

        '#aki#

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

    Private Sub sbConfiguraTitulosGrid_OF()

        Try

            sbInicializacionGrid(CGridOF)

            CGridOF.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridOF.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridOF.Tabla = GridOF
            CGridOF.Forma = Me
            CGridOF.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                    0    1      2         3         4         5         6    7     8         9       10     11
            CGridOF.Titulos = "Fecha|Hora|Cliente|Referencia|Descripción|Cantidad|Estado|Id|TipoOrden|Nº Pedido|AñoOF|NumeroOF"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2  3  4  5  6  
            CGridOF.NumCar = "010005035018035010020"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4 5 6 
            CGridOF.Decimales = "00000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123456
            CGridOF.Alinear = "2200012"
            CGridOF.AlinearCab = "2222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123456
            CGridOF.TipoCampo = "FAAAANA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridOF.NumCol = 12
            CGridOF.ColInvisible = 5

            CGridOF.Config_Grid()

            GridOF.ExtendLastCol = True
            GridOF.ScrollBars = ScrollBars.Vertical

            'CGrid.ListaDeImagenes(vCFac, imageList1)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            GridOF.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Ped()

        Try

            sbInicializacionGrid(CGridPed)

            CGridPed.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridPed.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridPed.Tabla = GridPed
            CGridPed.Forma = Me
            CGridPed.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                      0        1      2         3          4          5         6         7      8
            CGridPed.Titulos = "Fecha|Nº Pedido|Cliente|Referencia|Descripción|Cantidad|LineaPedido|AñoTabla|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5
            CGridPed.NumCar = "012015040018040010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2 3 4                 5
            CGridPed.Decimales = "0000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGridPed.Alinear = "220001"
            CGridPed.AlinearCab = "222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGridPed.TipoCampo = "FAAAAN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 9
            CGridPed.ColInvisible = 3

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGridPed.ColorLineaPar = Color.White
            CGridPed.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------

            CGridPed.Config_Grid()

            GridPed.ExtendLastCol = True
            GridPed.ScrollBars = ScrollBars.Vertical

            'CGrid.ListaDeImagenes(vCFac, imageList1)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            GridPed.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLeerPedidos()
        Dim vLineaGrid As Short = 0
        Dim vSQLFechaPed As String = ""
        Dim vSQLClientePed As String = ""
        Dim vSQLCliente As String = ""
        Dim vNombreTablaCab As String = fnQuitarEmpresaAñoTabla(lsTablas(iCPCli).Tabla)
        Dim vNombreTablaDet As String = fnQuitarEmpresaAñoTabla(lsTablas(iDPCli).Tabla)
        Dim vTablaLecturaCab As String = ""
        Dim vTablaLecturaDet As String = ""
        Dim vSQL As String = ""

        CGridPed.Borra_Grid()
        'Grid.EndUpdate()
        GridPed.Rows = 1000000
        GridPed.BeginUpdate()

        For a As Short = Now.Year - 1 To Now.Year
            Try
                vTablaLecturaCab = "[" & vCodEmpre & a & vNombreTablaCab & "]"
                vTablaLecturaDet = "[" & vCodEmpre & a & vNombreTablaDet & "]"

                If fnExisteTabla(vTablaLecturaDet) = True Then
                    vSQLFechaPed = "isnull((select Fecha FROM " & vTablaLecturaCab & " WHERE año=d.año and serie=d.serie and numero=d.numero),'0') as FechaPedido"
                    vSQLClientePed = "isnull((select NombreCli FROM " & vTablaLecturaCab & " WHERE año=d.año and serie=d.serie and numero=d.numero),'') as NombreClientePed"
                    vSQLCliente = "isnull((select NombreComercial FROM " & lsTablas(iCli).Tabla_Parseada & " WHERE codigo=d.cliente),'') as NombreCliente"
                    vSQL = "select año,serie,numero,linea,situacion,referencia,descripcion,unidades,id," & vSQLFechaPed & "," & vSQLCliente & "," & vSQLClientePed & " FROM " & vTablaLecturaDet & " d WHERE Situacion='" & eEstadoPedidosClientes.Fabricacion & "' ORDER BY año,serie,numero"

                    lsTablas(iCOF).Lector_Cargar(vSQL)

                    If IsNothing(lsTablas(iCOF).Lector) = False Then
                        Do Until lsTablas(iCOF).Lector.Read = False
                            vLineaGrid = vLineaGrid + 1
                            GridPed(vLineaGrid, vCFecPedFab) = fnValidaFecha(lsTablas(iCOF).Lector("FechaPedido"), SentidoFecha.F_Leer)
                            GridPed(vLineaGrid, vCNPedFab) = lsTablas(iCOF).Lector("año") & "-" & lsTablas(iCOF).Lector("serie") & "-" & lsTablas(iCOF).Lector("numero")
                            GridPed(vLineaGrid, vCCliFab) = IIf(lsTablas(iCOF).Lector("NombreClientePed") <> "", lsTablas(iCOF).Lector("NombreClientePed"), lsTablas(iCOF).Lector("NombreCliente"))
                            GridPed(vLineaGrid, vCRefFab) = lsTablas(iCOF).Lector("referencia")
                            GridPed(vLineaGrid, vCDesFab) = lsTablas(iCOF).Lector("descripcion")
                            GridPed(vLineaGrid, vCCanFab) = lsTablas(iCOF).Lector("unidades")
                            GridPed(vLineaGrid, vCLinPFab) = lsTablas(iCOF).Lector("linea")
                            GridPed(vLineaGrid, vCAñoTablaFab) = a
                            GridPed(vLineaGrid, vCIdFab) = lsTablas(iCOF).Lector("id")
                        Loop
                    End If
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablas(iCOF).Lector_Cerrar()

        Next a

        GridPed.EndUpdate()
        GridPed.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbLeerOrdenes()
        Dim vLineaGrid As Short = 0
        Dim vTablaCOF As String = fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla)
        Dim vTablaArt As String = fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla)
        Dim vTablaLectura As String = ""
        Dim vSQLDes As String = ""
        Dim vSQL As String = ""

        CGridOF.Borra_Grid()
        'Grid.EndUpdate()
        GridOF.Rows = 1000000
        GridOF.BeginUpdate()

        Try

            For a As Short = Now.Year - 1 To Now.Year 'LEER ORDENES PENDIENTES AÑO ANTERIOR                
                vTablaLectura = "[" & vCodEmpre & a & vTablaCOF & "]"
                If fnExisteTabla(vTablaLectura) = True Then
                    vSQLDes = "isnull((select Descripcion FROM [" & vCodEmpre & a & vTablaArt & "] where referencia=o.referencia),'<< NO EXISTE >>') as Descripcion"
                    vSQL = "select NumeroOF, Estado,TipoOF,FechaOF,HoraOF,NPedido,NombreCliente,Referencia," & vSQLDes & ",Cantidad,id FROM " & vTablaLectura & " o WHERE Estado<>'" & strEstadosFabricacion_Codigos.Terminado & "' ORDER BY FechaOF,HoraOF,id"

                    lsTablas(iCOF).Lector_Cargar(vSQL)

                    If IsNothing(lsTablas(iCOF).Lector) = False Then
                        Do Until lsTablas(iCOF).Lector.Read = False
                            vLineaGrid = vLineaGrid + 1
                            GridOF(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iCOF).Lector("fechaOF"), SentidoFecha.F_Leer)
                            GridOF(vLineaGrid, vCHor) = lsTablas(iCOF).Lector("HoraOF")
                            GridOF(vLineaGrid, vCCli) = lsTablas(iCOF).Lector("NombreCliente")
                            GridOF(vLineaGrid, vCRef) = lsTablas(iCOF).Lector("Referencia")
                            GridOF(vLineaGrid, vCDes) = lsTablas(iCOF).Lector("Descripcion")
                            GridOF(vLineaGrid, vCCan) = lsTablas(iCOF).Lector("CANTIDAD")

                            Select Case lsTablas(iCOF).Lector("Estado")
                                Case strEstadosFabricacion_Codigos.Preparacion
                                    GridOF(vLineaGrid, vCEs) = strEstadosFabricacion_Textos.Preparacion
                                    Rango = GridOF.GetCellRange(vLineaGrid, vCEs)
                                    Rango.Style = StyloRojo

                                Case strEstadosFabricacion_Codigos.Linea
                                    GridOF(vLineaGrid, vCEs) = strEstadosFabricacion_Textos.Linea
                                    Rango = GridOF.GetCellRange(vLineaGrid, vCEs)
                                    Rango.Style = StyloNaranja

                                Case strEstadosFabricacion_Codigos.EnCurso
                                    GridOF(vLineaGrid, vCEs) = strEstadosFabricacion_Textos.EnCurso
                                    Rango = GridOF.GetCellRange(vLineaGrid, vCEs)
                                    Rango.Style = StyloVerde

                                Case strEstadosFabricacion_Codigos.Terminado
                                    GridOF(vLineaGrid, vCEs) = strEstadosFabricacion_Textos.Terminado
                            End Select

                            GridOF(vLineaGrid, vCId) = lsTablas(iCOF).Lector("id")
                            GridOF(vLineaGrid, vCTOF) = IIf(lsTablas(iCOF).Lector("TipoOF") = "C", "CLIENTE", "STOCK")
                            GridOF(vLineaGrid, vCNPed) = lsTablas(iCOF).Lector("NPedido")
                            GridOF(vLineaGrid, vCAñoTablaOF) = a.ToString  'año tabla
                            GridOF(vLineaGrid, vCNumeroOF) = lsTablas(iCOF).Lector("NumeroOF") 'NumeroOF
                        Loop
                    End If

                    lsTablas(iCOF).Lector_Cerrar()
                End If
            Next a

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridOF.EndUpdate()
        GridOF.Rows = vLineaGrid + 1

        If IsNothing(lsTablas(iCOF).Lector) = False Then
            lsTablas(iCOF).Lector_Cerrar()
        End If

    End Sub


    Private Sub sbInicializarColoresEstado()

        StyloVerde = GridOF.Styles.Add("Verde")
        StyloRojo = GridOF.Styles.Add("Rojo")
        StyloNaranja = GridOF.Styles.Add("Naranja")

        '---- Para cambiar apariencia de filas, columnas y texto estado cabecera -----------------------
        StyloVerde.BackColor = Color.DarkGreen
        StyloVerde.ForeColor = Color.White
        StyloRojo.BackColor = Color.Red
        StyloRojo.ForeColor = Color.White
        StyloNaranja.BackColor = Color.FromArgb(255, 128, 0)
        StyloNaranja.ForeColor = Color.White
        '-----------------------------------------------------------------------------------------------

    End Sub


#End Region

End Class
