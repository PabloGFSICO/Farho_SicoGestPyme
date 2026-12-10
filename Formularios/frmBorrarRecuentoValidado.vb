Imports C1.Win.C1FlexGrid

Public Class frmBorrarRecuentoValidado

#Region "Definiciones"
    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim vCancela_Impresion As Boolean

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGridC As New SicoClasesNET2013.clsGrid()
    Dim CGridD As New SicoClasesNET2013.clsGrid()

    Dim vCFecC As Integer = 0 'Col. Fecha
    Dim vCAlmC As Integer = 1 'Col. Almacen
    Dim vCUniC As Integer = 2 'Col.Unidades
    'Dim vCKilC As Integer = 3 'Col.Kilos
    Dim vCValC As Integer = 3 'Col.Validar
    Dim vCCodAlmC As Integer = 4 'Col.CodAlmacen

    Dim vCArtD As Integer = 0 'Articulo
    Dim vCUniD As Integer = 1 'Unidades
    'Dim vCKilD As Integer = 2 'Kilos
    'Dim vCLotD As Integer = 3 'Lote
    '================================================

    Dim iLineaGrid As Integer
    Dim iLineaGridD As Integer
    Dim vAlmacenAnterior As String = ""
    Dim vNumLinea As Long
    Dim formCargada As Boolean = False

#End Region


#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'Borrar Recuento
                    If MsgBox("VA A BORRAR LOS RECUENTOS VALIDADOS SELECIONADOS." & Chr(10) + Chr(13) & "¿Desea Contiunar?", MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub

                    SbBorrar_Recuentos()

                Case 1 ' Anular Recuento
                    If MsgBox("VA A DEJAR LOS RECUENTOS VALIDADOS SELECIONADOS COMO PENDIENTES DE VALIDAR." & Chr(10) + Chr(13) & "¿Desea Contiunar?", MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo) = MsgBoxResult.No Then Exit Sub
                    SbBorrar_Recuentos(True)

                Case 2 ' Salir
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

            sbCerrarTablas(Me)
            CGridC = Nothing
            CGridD = Nothing


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            ''(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            'Me.Height = Me.Parent.ClientSize.Height
            'Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            
            FocoG.Left = -1000000

            If fnAbrirTablas() = False Then vSalir = True

            formCargada = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGridCabecera()
        sbConfiguraTitulosGridDetalle()
        aFec(0).Focus()

        formCargada = True
        Cursor = Cursors.Default

    End Sub

#End Region


#Region "Fecha"

    Private Sub frmValidacionRecuentos_aFec_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus
        vIndice = aFec.IndexOf(sender)

        Select Case vIndice
            Case 1
                If aFec(vIndice).FocoSiguiente <> FocoG.Handle Then Exit Sub
                sbLeer_Recuentos()
        End Select
    End Sub

#End Region


#Region "Grid"
    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick


        Select Case Grid.Col
            Case vCValC
                If CGridC.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGridC.Text(Grid.Row, Grid.Col) = "1"

                Else
                    CGridC.Text(Grid.Row, Grid.Col) = "0"

                End If
        End Select


    End Sub

    Private Sub Grid_AfterRowColChange(sender As Object, e As RangeEventArgs) Handles Grid.AfterRowColChange

        If formCargada Then
            sbLeer_Detalle()
        End If

    End Sub

#End Region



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

    Private Sub sbConfiguraTitulosGridCabecera()

        Try
            CGridC.Tabla = Grid
            CGridC.Forma = Me
            CGridC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridC.MostrarCeroEnColumnas = ""
            CGridC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridC.ForeColorColFija = Color.White
            CGridC.ColorLineaImpar = Color.White
            CGridC.ColorLineaImpar = Color.White


            CGridC.NumLineas = 20



            ' Titulos: Cabeceras de la Grid            
            '                   0       1      2       3
            CGridC.Titulos = "Fecha|Almacen|Cantidad| Val "



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3 
            CGridC.NumCar = "010020006001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                    2                                3
            CGridC.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridC.Alinear = "2012"
            CGridC.AlinearCab = "2222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridC.TipoCampo = "FANA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridC.NumCol = 5
            CGridC.ColInvisible = 1

            CGridC.Config_Grid()

            CGridC.ListaDeImagenes(vCValC, ImageList1)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGridC.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next

            Grid.Width = vAncho + 18

            CGridC.CentrarGrid(TabPage1)

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCValC, Grid.Rows - 1, vCValC) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridDetalle()

        Try
            CGridD.Tabla = GridDet
            CGridD.Forma = Me
            CGridD.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridD.MostrarCeroEnColumnas = ""
            CGridD.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridD.ForeColorColFija = Color.White
            CGridD.ColorLineaImpar = Color.White
            CGridD.ColorLineaImpar = Color.White

            CGridD.NumLineas = 20



            ' Titulos: Cabeceras de la Grid            
            '                      0       1   
            CGridD.Titulos = "Articulo|Cantidad"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1
            CGridD.NumCar = "080006"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0                    1 
            CGridD.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01
            CGridD.Alinear = "01"
            CGridD.AlinearCab = "22"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01
            CGridD.TipoCampo = "AN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 2
            CGridD.ColInvisible = 0

            CGridD.Config_Grid()



            '---- Ancho Grid --------------------------------------------
            GridDet.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GridDet.Cols - (CGridD.ColInvisible + 1)
                vAncho = vAncho + GridDet.ColumnCollection(i).Width
            Next
            GridDet.Width = vAncho + 18

            CGridD.CentrarGrid(TabPage2)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeer_Recuentos()

        Dim vSQL As String

        vSQL = "SELECT distinct Fecha,Almacen,(SELECT sum(unidades) FROM " & lsTablas(iRecu).Tabla_Parseada & " WHERE Fecha=a.fecha AND Almacen=a.almacen) as unidades FROM " & lsTablas(iRecu).Tabla_Parseada & " a WHERE a.Fecha>= " & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND a.Fecha<= " & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "  ORDER BY Almacen,Fecha"

        lsTablas(iRecu).Lector_Cargar(vSQL)

        CGridC.Borra_Grid()
        CGridD.Borra_Grid()

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 100000
        Grid.BeginUpdate()

        iLineaGrid = 1

        fnAbreTablaAux(iAux3, iAlm, Me.Name)

        Try
            If IsNothing(lsTablas(iRecu).Lector) = False Then
                ' ---- Lectura de Recuentos ----
                Do Until lsTablas(iRecu).Lector.Read = False
                    Grid(iLineaGrid, vCFecC) = fnValidaFecha(lsTablas(iRecu).Lector("Fecha").ToString, SentidoFecha.F_Leer)
                    Grid(iLineaGrid, vCAlmC) = lsTablas(iAux3).Leer_Registro_Libre(lsTablas(iAux3).Tabla, "Nombre", "Codigo='" & lsTablas(iRecu).Lector("Almacen") & "'")
                    Grid(iLineaGrid, vCUniC) = lsTablas(iRecu).Lector("Unidades").ToString
                    CGridC.Text(iLineaGrid, vCValC) = "0"
                    Grid(iLineaGrid, vCCodAlmC) = lsTablas(iRecu).Lector("Almacen").ToString

                    iLineaGrid = iLineaGrid + 1
                Loop
            End If

            Grid.EndUpdate()

            Grid.Rows = iLineaGrid '+ 1

            '---- scroll -------------------------
            If Grid.Rows > CGridC.NumLineas Then
                Grid.ScrollBars = ScrollBars.Vertical
            Else
                Grid.Rows = CGridC.NumLineas
            End If
            '------------------------------------

            sbLeer_Detalle()

            Grid.Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If Not IsNothing(lsTablas(iRecu).Lector) Then lsTablas(iRecu).Lector.Close()
        fnCierraTablaAux(lsTablas(iAux3))
    End Sub

    Private Sub sbLeer_Detalle()

        Dim vSQL As String = ""
        Dim vSQLDescripcion As String = ""
        Dim vSQLColor As String = ""

        If CGridC.Text(Grid.Row, vCFecC) = "" Then Exit Sub

        fnAbreTablaAux(iAux1, iRecu, Me.Name)


        vSQLDescripcion = "(SELECT Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE Referencia=r.Referencia) as Descripcion "

        vSQL = "SELECT *," & vSQLDescripcion & " FROM" & lsTablas(iAux1).Tabla_Parseada & " r WHERE Fecha=" & fnValidaFecha(CGridC.Text(Grid.Row, vCFecC), SentidoFecha.F_Grabar) & " AND Almacen='" & CGridC.Text(Grid.Row, vCCodAlmC) & "' ORDER BY Almacen,Fecha,Linea"




        lsTablas(iAux1).Lector_Cargar(vSQL)

        CGridD.Borra_Grid()

        GridDet.ScrollBars = ScrollBars.None
        GridDet.EndUpdate()
        GridDet.Rows = 100000
        GridDet.BeginUpdate()

        iLineaGridD = 1



        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                ' ---- Lectura de Recuentos ----
                Do Until lsTablas(iAux1).Lector.Read = False
                    GridDet(iLineaGridD, vCArtD) = "[" & lsTablas(iAux1).Lector("Referencia") & "] " & lsTablas(iAux1).Lector("Descripcion")
                    GridDet(iLineaGridD, vCUniD) = lsTablas(iAux1).Lector("Unidades").ToString
                    iLineaGridD = iLineaGridD + 1
                Loop
                '-------------------------------
            End If

            GridDet.EndUpdate()

            GridDet.Rows = iLineaGridD '+ 1

            '---- scroll -------------------------
            If GridDet.Rows > CGridD.NumLineas Then
                GridDet.ScrollBars = ScrollBars.Vertical
            Else
                GridDet.Rows = CGridD.NumLineas
            End If
            '------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector.Close()
        fnCierraTablaAux(lsTablas(iAux1))

    End Sub


    Private Sub sbPoneBlancos()

        Try
            sbConfiguraTitulosGridCabecera()
            sbConfiguraTitulosGridDetalle()
            CGridC.Borra_Grid()
            CGridD.Borra_Grid()

            sbLeer_Recuentos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbGrabar_Recuento(ByVal pnLinea As Integer)

        ' Aquí me leo el recuento marcado y lo grabo en el de recuentos sin Validar
        ' Ya que tengo la linea original y Fecha Original.

        ' Me Falta hacer esto

        Dim vSQL As String = ""
        Dim vLineaInter As Integer = 0
        Dim bHayError As Boolean = False
        Dim vRegRecu As DataRow
        Try

            ' Antes de grabar al fichero de recuentos, temgo que leer si ya ay un recuento con esa fecha y almacen.
            ' Si es así acumulo el recuento.
            'vSQL = "SELECT isnull(MAX(Linea),0) as Linea FROM " & lsTablas(iRecu).Tabla_Parseada & " WHERE Fecha=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND Almacen='" & vAlmacenAnterior & "' AND Codigo=''"

            'vRegRecu = lsTablas(iRecu).LeerRegistro_GetRow(vSQL)

            'If Not IsNothing(vRegRecu) Then
            '    vNumLinea = vRegRecu("Linea")
            'End If
            ' ----------------------------------------------------


            vSQL = "SELECT * FROM " & lsTablas(iRecu).Tabla_Parseada & " WHERE Fecha=" & fnValidaFecha(CGridC.Text(pnLinea, vCFecC), SentidoFecha.F_Grabar) & " AND Almacen='" & CGridC.Text(pnLinea, vCCodAlmC) & "' ORDER BY Almacen,Fecha,Linea"

            lsTablas(iRecu).Lector_Cargar(vSQL)

            fnAbreTablaAux(iAux3, iRecTmp, Me.Name)

            If IsNothing(lsTablas(iRecu).Lector) = False Then
                Do Until lsTablas(iRecu).Lector.Read = False

                    lsTablas(iAux3).AddNew()
                    lsTablas(iAux3).Fila("Fecha") = lsTablas(iRecu).Lector("FechaRecuentoOriginal")
                    lsTablas(iAux3).Fila("Linea") = lsTablas(iRecu).Lector("LineaOriginal")
                    lsTablas(iAux3).Fila("Almacen") = lsTablas(iRecu).Lector("Almacen")
                    lsTablas(iAux3).Fila("Operario") = lsTablas(iRecu).Lector("Operario")
                    lsTablas(iAux3).Fila("Referencia") = lsTablas(iRecu).Lector("Referencia")
                    lsTablas(iAux3).Fila("Unidades") = lsTablas(iRecu).Lector("Unidades")
                    lsTablas(iAux3).Insert()

                    If lsTablas(iAux3).Status <> 0 Then
                        sbERRORES(lsTablas(iAux3), Name)
                    Else
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iAux3).Tabla & " Recuperado de Recuento Validado.", vCodOper, "[Fecha=" & lsTablas(iRecu).Lector("FechaRecuentoOriginal") & "][Almacen=" & lsTablas(iRecu).Lector("Almacen") & "][Referencia=" & lsTablas(iRecu).Lector("Referencia") & "]")
                    End If
                Loop
            End If

        Catch ex As Exception
            bHayError = True
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iRecu).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux3))

    End Sub


    Private Sub SbBorrar_Recuentos(Optional ByVal pGrabar_RecuentoSinValidar As Boolean = False)

        vAlmacenAnterior = ""
        vNumLinea = 0

        Try
            For i = 1 To Grid.Rows
                If CGridC.Text(i, 0) = "" Then Exit For

                If CGridC.Text(i, vCValC) = "1" Then

                    Try

                        If pGrabar_RecuentoSinValidar Then
                            sbGrabar_Recuento(i)
                        End If

                        vSQL = "DELETE FROM " & lsTablas(iRecu).Tabla_Parseada & " WHERE Fecha=" & fnValidaFecha(CGridC.Text(i, vCFecC), SentidoFecha.F_Grabar) & " AND Almacen='" & CGridC.Text(i, vCCodAlmC) & "'"

                        If lsTablas(iRecu).Ejecuta_SQL_Conexion(vSQL) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iRecTmp).Tabla & " eliminado.", vCodOper, vSQL)
                        End If

                    Catch ex As Exception

                        sbOnERROR(Name, ex.ToString)
                    End Try

                End If
            Next

            sbPoneBlancos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub


#End Region

End Class