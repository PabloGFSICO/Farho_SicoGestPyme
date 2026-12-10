Public Class frmEliminarAluminiosAsignados

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCSel As Short = 0 'Columna check
    Dim vCTag As Short = 1 'Col. Nº tag
    Dim vCEst As Short = 2 'Estado (E=Enviado/F=Fabricado)
    Dim vCRef As Short = 3 'Col. ref. aluminio
    Dim vCDes As Short = 4 'col. descripcion aluminio
    Dim vCNOF As Short = 5 'nº of
    Dim vCEmi As Short = 6 'ref.emisor
    Dim vCCar As Short = 7 'ref.carenado
    Dim vCFAl As Short = 8 'operario fabricacion del aluminio
    Dim vCAli As Short = 9 'operario alimentacion
    Dim vCLle As Short = 10 ' operario llenado
    Dim vCTes As Short = 11 'operario tester
    Dim vCNOF_Al As Short = 12 'numeroOF_Aluminio
    Dim vCAñoOF_Al As Short = 13 'AñoOF aluminio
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
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "1")
                    Next f

                    Cursor = Cursors.Default

                    Grid.Focus()



                Case 1 'desmarcar todos                    
                    Cursor = Cursors.WaitCursor

                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "0")
                    Next f

                    Cursor = Cursors.Default

                    Grid.Focus()



                Case 2 'eliminar
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    '---- pedir contraseña de usuario -----------
                    vTraspasa = InputBox("Introducir clave:", "Eliminar aluminio fabricado")
                    If vClaveOpe = "" Then 'solo permitido a usuario con contraseña
                        MsgBox("Clave incorrecta.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    If vTraspasa <> vClaveOpe Then
                        MsgBox("Clave incorrecta.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '----------------------------------------------

                    If MsgBox("¿Eliminar los aluminios seleccionados?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Grid.Focus()
                        Exit Sub
                    End If

                    Cursor = Cursors.WaitCursor

                    sbEliminarAluminios()

                    Cursor = Cursors.Default

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)

                    sbLeerAluminios()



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

            sbLeerAluminios()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Try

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

    'DEVUELVE 'TRUE' SI FINALIZO EL PROCESO
    Private Sub sbEliminarAluminios()
        Dim vSQL As String = ""
        Dim vTabla As String = ""

        'D1-257
        'MsgBox("OPCION NO DISPONIBLE.", MsgBoxStyle.Information) '10/12/2020 - PENDIENTE DE HABLAR CON PABLO
        'Exit Sub



        For f As Short = 1 To Grid.Rows - 1
            If CGrid.Text(f, vCSel) = "1" Then 'TAG SELECCIONADO
                '==========================================================================================
                'ACTUALIZAR UNIDADES ALIMIENTADAS EN [CABECERA_OF] (Restar)
                '==========================================================================================
                vTabla = "[" & vCodEmpre & CGrid.Text(f, vCAñoOF_Al) & "CABECERA_OF]"
                vSQL = "UPDATE " & vTabla & " SET Alimentadas=Alimentadas-1, Fabricadas=Fabricadas-1, Estado='" & strEstadosFabricacion_Codigos.EnCurso & "' WHERE NumeroOF='" & CGrid.Text(f, vCNOF_Al) & "'"

                Try
                    If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(iIDAlu), Name, "[NTag=" & CGrid.Text(f, vCTag) & "][NumeroOF_aluminio=" & CGrid.Text(f, vCNOF_Al) & "]")
                    Else
                        sbGrabarAccionUsuario(Name, "[CABECERA_OF] actualizada. Unidades fabricadas desactualizadas.", vCodOper, "[NTag=" & CGrid.Text(f, vCTag) & "][NumeroOF_aluminio=" & CGrid.Text(f, vCNOF_Al) & "]")
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, "[Eliminar identificacion de Tag (Actualizando Cabecera_OF)] - " & ex.Message)
                End Try
                '==========================================================================================


                '10/12/2020 - PENDIENTE DE HABLAR CON PABLO
                ''==========================================================================================
                ''ELIMINAR LOS MOVIMIENTOS DE FABRICACION
                ''(Entrada del aluminio) y (Salidas de elementos escandallo)
                ''==========================================================================================
                'vTabla = "[" & vCodEmpre & CGrid.Text(f, vCAñoOF_Al) & "MOVIMIENTOS_FABRICACION]"
                'vSQL = "DELETE from " & vTabla & " WHERE NumeroOF='" & CGrid.Text(f, vCNOF_Al) & "'"

                'Try
                '    If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                '        sbERRORES(lsTablas(iIDAlu), Name, "[NTag=" & CGrid.Text(f, vCTag) & "][NumeroOF_aluminio=" & CGrid.Text(f, vCNOF_Al) & "]")
                '    Else
                '        sbGrabarAccionUsuario(Name, vTabla & " eliminados.", vCodOper, "[NTag=" & CGrid.Text(f, vCTag) & "][NumeroOF_aluminio=" & CGrid.Text(f, vCNOF_Al) & "]")
                '    End If
                'Catch ex As Exception
                '    sbOnERROR(Name, "[Eliminar identificacion de Tag (Eliminando Movimientos_Fabricacion)] - " & ex.Message)
                'End Try
                ''==========================================================================================



                '==========================================================================================
                'ELIMINAR IDENTIFICACION DEL TAG
                '==========================================================================================            
                vSQL = "DELETE from " & lsTablas(iIDAlu).Tabla_Parseada & " where ntag='" & CGrid.Text(f, vCTag) & "'"

                Try
                    If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(iIDAlu), Name, "[NTag=" & CGrid.Text(f, vCTag) & "]")
                    Else
                        sbGrabarAccionUsuario(Name, "Tag eliminado de [IDENTIFICACION_ALUMINIOS]", vCodOper, "[NTag=" & CGrid.Text(f, vCTag) & "]")
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, "[Eliminar Identificacion de Tag] - " & ex.Message)
                End Try
                '==========================================================================================            



                '==============================================================================
                'Actualizar Estado en [CABECERA_OF] de las ordenes fabricadas  
                '==============================================================================
                Try
                    vTabla = "[" & vCodEmpre & CGrid.Text(f, vCAñoOF_Al) & "CABECERA_OF]"
                    vSQL = "UPDATE " & vTabla & " SET ESTADO='" & strEstadosFabricacion_Codigos.EnCurso & "' WHERE NumeroOF='" & CGrid.Text(f, vCNOF_Al) & "'"
                    If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(iIDAlu), Name, "[NTag=" & CGrid.Text(f, vCTag) & "][NumeroOF_Aluminio=" & CGrid.Text(f, vCNOF_Al) & "]")
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, "[Actualizar estado CABECERA_OF] - " & ex.Message)
                End Try
                '==============================================================================                            
            End If
        Next f

    End Sub

#End Region

#Region "Procedimientos"

    Private Sub sbClickSeleccionar(pFila As Short, Optional pPonerValor As String = "")

        Try

            'If CGrid.Text(pFila, vCEst) <> "E" Then Exit Sub 'solo permitir seleccionar estado "Enviado"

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

    Private Sub sbConfiguraTitulosGrid_ANTES() '#BORRAR#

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
            '                 0     1        2              3
            CGrid.Titulos = "Sel.|Nº Tag|Ref.Aluminio|Descripción Aluminio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3
            CGrid.NumCar = "003004020050"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 
            CGrid.Decimales = "00000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGrid.Alinear = "2200"
            CGrid.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "CAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 4
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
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
            '                 0     1      2          3            4                  5         6       7           8              9               10         11           12                13
            CGrid.Titulos = "Sel.|Nº Tag|Estado|Ref.Aluminio|Descripción Aluminio|Nº de Orden|Emisor|Carenado|Ope. Aluminio|Ope. Alimentacion|Ope. Llenado|Ope. Tester|NumeroOF_Aluminio|AñoOF_Aluminio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7  8  9  0  1
            CGrid.NumCar = "003004001020050016020020010010010010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5 6 7 8 9 0 1
            CGrid.Decimales = "000000000000000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                012345678901
            CGrid.Alinear = "222002000000"
            CGrid.AlinearCab = "222002000000"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  012345678901
            CGrid.TipoCampo = "CAAAAAAAAAAA"

            'Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 14
            CGrid.ColInvisible = 2

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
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


    Private Sub sbLeerAluminios()
        Dim vLineaGrid As Integer = 0
        Dim vSQLDes As String = "isnull((select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=a.refAluminio),'') as DesAluminio"
        Dim vSQLOpeAluminio As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where a.operario<>'' and codigo=a.operario),'') as OpeAluminio"
        Dim vSQLOpeAlimentacion As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where a.operarioAli<>'' and codigo=a.operarioali),'') as OpeAlimentacion"
        Dim vSQLOpeLlenado As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where a.operarioLle<>'' and codigo=a.operarioLle),'') as OpeLlenado"
        Dim vSQLOpeTester As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where a.operarioTes<>'' and codigo=a.operarioTes),'') as Opetester"
        Dim vSQL As String = "select *, " & vSQLDes & "," & vSQLOpeAluminio & "," & vSQLOpeAlimentacion & "," & vSQLOpeLlenado & "," & vSQLOpeTester & " FROM " & lsTablas(iIDAlu).Tabla_Parseada & " a ORDER BY NTag"

        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando datos...")

        Application.DoEvents()

        CGrid.Borra_Grid()
        'Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try

            lsTablas(iIDAlu).Lector_Cargar(vSQL)

            Do Until lsTablas(iIDAlu).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vCTag) = lsTablas(iIDAlu).Lector("nTag")
                Grid(vLineaGrid, vCEst) = lsTablas(iIDAlu).Lector("Estado")
                Grid(vLineaGrid, vCRef) = lsTablas(iIDAlu).Lector("RefAluminio")
                Grid(vLineaGrid, vCDes) = lsTablas(iIDAlu).Lector("DesAluminio")
                Grid(vLineaGrid, vCNOF) = lsTablas(iIDAlu).Lector("NumeroOF")
                Grid(vLineaGrid, vCEmi) = lsTablas(iIDAlu).Lector("RefEmisor")
                Grid(vLineaGrid, vCCar) = lsTablas(iIDAlu).Lector("RefCarenado")
                Grid(vLineaGrid, vCNOF_Al) = lsTablas(iIDAlu).Lector("NumeroOF_Aluminio")
                Grid(vLineaGrid, vCAñoOF_Al) = lsTablas(iIDAlu).Lector("AñoOF_Aluminio")

                Grid(vLineaGrid, vCFAl) = ""
                If lsTablas(iIDAlu).Lector("Operario") <> "" Then
                    Grid(vLineaGrid, vCFAl) = lsTablas(iIDAlu).Lector("OpeAluminio")
                    If lsTablas(iIDAlu).Lector("OpeAluminio") = "" Then Grid(vLineaGrid, vCFAl) = lsTablas(iIDAlu).Lector("Operario")
                End If

                Grid(vLineaGrid, vCAli) = ""
                If lsTablas(iIDAlu).Lector("OperarioAli") <> "" Then
                    Grid(vLineaGrid, vCAli) = lsTablas(iIDAlu).Lector("OpeAlimentacion")
                    If lsTablas(iIDAlu).Lector("OpeAlimentacion") = "" Then Grid(vLineaGrid, vCAli) = lsTablas(iIDAlu).Lector("OperarioAli")
                End If

                Grid(vLineaGrid, vCLle) = ""
                If lsTablas(iIDAlu).Lector("OperarioLle") <> "" Then
                    Grid(vLineaGrid, vCLle) = lsTablas(iIDAlu).Lector("OpeLlenado")
                    If lsTablas(iIDAlu).Lector("OpeLlenado") = "" Then Grid(vLineaGrid, vCLle) = lsTablas(iIDAlu).Lector("OperarioLle")
                End If

                Grid(vLineaGrid, vCTes) = ""
                If lsTablas(iIDAlu).Lector("OperarioTes") <> "" Then
                    Grid(vLineaGrid, vCTes) = lsTablas(iIDAlu).Lector("OpeTester")
                    If lsTablas(iIDAlu).Lector("OpeTester") = "" Then Grid(vLineaGrid, vCTes) = lsTablas(iIDAlu).Lector("OperarioTes")
                End If

                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSel) = imageList1.Images(0)
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Loop

            Grid.EndUpdate()
            Grid.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iIDAlu).Lector_Cerrar()

        sbMostrarMensaje(eTipoMensaje.Info, False)

    End Sub

#End Region

End Class
