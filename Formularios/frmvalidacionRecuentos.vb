Public Class frmValidacionRecuentos

#Region "Definiciones"
    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim vCancela_Impresion As Boolean

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCFec As Integer = 0 'Col. Fecha
    Dim vCAlm As Integer = 1 'Col. Almacen
    Dim vCUni As Integer = 2 'Col.Unidades    
    Dim vCVal As Integer = 3 'Col.Validar
    Dim vCCodAlm As Integer = 4 'Col.CodAlmacen
    '================================================

    Dim iLineaGrid As Integer
    Dim vAlmacenAnterior As String = ""
    Dim vNumLinea As Long

#End Region


#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'Validar

                    SbValidar_Recuento()



                Case 1 ' Salir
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
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            ''(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            'Me.Height = Me.Parent.ClientSize.Height
            'Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            
            FocoG.Left = -1000000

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

        sbConfiguraTitulosGrid()
        aFec(0).Focus()

        Cursor = Cursors.Default

    End Sub

#End Region


#Region "Fecha"

    Private Sub frmValidacionRecuentos_aFec_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus
        vIndice = aFec.IndexOf(sender)

        Select Case vIndice
            Case 0
                If aFec(0).FocoSiguiente <> FocoG.Handle Then Exit Sub
                sbLeer_Recuentos()
        End Select
    End Sub

#End Region


#Region "Grid"
    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick


        Select Case Grid.Col
            Case vCVal
                If CGrid.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "1"

                Else
                    CGrid.Text(Grid.Row, Grid.Col) = "0"

                End If
        End Select


    End Sub

#End Region

#Region "Funciones"
    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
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
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ForeColorColFija = Color.White
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaImpar = Color.White


            CGrid.NumLineas = 6


            ' Titulos: Cabeceras de la Grid            
            '                  0       1      2      3  
            CGrid.Titulos = "Fecha|Almacen|Cantidad| Val "



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  
            CGrid.NumCar = "010020006001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1                  2                                  3
            CGrid.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGrid.Alinear = "2012"
            CGrid.AlinearCab = "2222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "FANA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 5
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCVal, ImageList1)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next

            Grid.Width = vAncho + 18

            CGrid.CentrarGrid(Me)

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCVal, Grid.Rows - 1, vCVal) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeer_Recuentos()

        Dim vSQL As String

        vSQL = "SELECT distinct Fecha,Almacen,(SELECT sum(unidades) FROM " & lsTablas(iRecTmp).Tabla_Parseada & " WHERE Fecha=a.fecha AND Almacen=a.almacen) as unidades FROM " & lsTablas(iRecTmp).Tabla_Parseada & " a WHERE a.Fecha<=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " ORDER BY Almacen,Fecha"

        lsTablas(iRecTmp).Lector_Cargar(vSQL)

        CGrid.Borra_Grid()

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 100000
        Grid.BeginUpdate()

        iLineaGrid = 1

        fnAbreTablaAux(iAux3, iAlm, Me.Name)

        Try
            If IsNothing(lsTablas(iRecTmp).Lector) = False Then
                ' ---- Lectura de Recuentos ----
                Do Until lsTablas(iRecTmp).Lector.Read = False
                    Grid(iLineaGrid, vCFec) = fnValidaFecha(lsTablas(iRecTmp).Lector("Fecha").ToString, SentidoFecha.F_Leer)
                    Grid(iLineaGrid, vCAlm) = lsTablas(iAux3).Leer_Registro_Libre(lsTablas(iAux3).Tabla, "Nombre", "Codigo='" & lsTablas(iRecTmp).Lector("Almacen") & "'")
                    Grid(iLineaGrid, vCUni) = lsTablas(iRecTmp).Lector("Unidades").ToString
                    CGrid.Text(iLineaGrid, vCVal) = "0"
                    Grid(iLineaGrid, vCCodAlm) = lsTablas(iRecTmp).Lector("Almacen").ToString

                    iLineaGrid = iLineaGrid + 1
                Loop
            End If

            Grid.EndUpdate()

            Grid.Rows = iLineaGrid '+ 1

            '---- scroll -------------------------
            If Grid.Rows > CGrid.NumLineas Then
                Grid.ScrollBars = ScrollBars.Vertical
            Else
                Grid.Rows = CGrid.NumLineas
            End If
            '------------------------------------

            Grid.Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If Not IsNothing(lsTablas(iRecTmp).Lector) Then lsTablas(iRecTmp).Lector.Close()
        fnCierraTablaAux(lsTablas(iAux3))

    End Sub


    Private Sub sbPoneBlancos()

        Try

            sbConfiguraTitulosGrid()
            CGrid.Borra_Grid()
            sbLeer_Recuentos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sdGrabar_Validacion(ByVal pnLinea As Integer)

        Dim vSQL As String = ""
        Dim vLineaInter As Integer = 0
        Dim bHayError As Boolean = False
        Dim vRegRecu As DataRow
        Dim dCantidadActual As Double = 0

        Try
            If vAlmacenAnterior <> CGrid.Text(pnLinea, vCCodAlm) Then
                vAlmacenAnterior = CGrid.Text(pnLinea, vCCodAlm)
                vNumLinea = 0
            End If

            ' Antes de grabar al fichero de recuentos, temgo que leer si ya ay un recuento con esa fecha y almacen.
            ' Si es así acumulo el recuento.
            vSQL = "SELECT isnull(MAX(Linea),0) as Linea FROM " & lsTablas(iRecu).Tabla_Parseada & " WHERE Fecha=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND Almacen='" & vAlmacenAnterior & "'"

            vRegRecu = lsTablas(iRecu).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegRecu) Then
                vNumLinea = vRegRecu("Linea")
            End If
            ' ----------------------------------------------------

            fnAbreTablaAux(iAux1, iRecTmp, Me.Name)
            fnAbreTablaAux(iAux3, iRecu, Me.Name)

            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha=" & fnValidaFecha(CGrid.Text(pnLinea, vCFec), SentidoFecha.F_Grabar) & " AND Almacen='" & CGrid.Text(pnLinea, vCCodAlm) & "' ORDER BY Almacen,Fecha,Linea"

            lsTablas(iAux1).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False

                    vLineaInter = vLineaInter + 100

                    lsTablas(iAux3).AddNew()
                    lsTablas(iAux3).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
                    lsTablas(iAux3).Fila("Linea") = vNumLinea + vLineaInter
                    lsTablas(iAux3).Fila("Almacen") = lsTablas(iAux1).Lector("Almacen")
                    lsTablas(iAux3).Fila("Operario") = lsTablas(iAux1).Lector("Operario")
                    lsTablas(iAux3).Fila("Referencia") = lsTablas(iAux1).Lector("Referencia")
                    lsTablas(iAux3).Fila("Unidades") = lsTablas(iAux1).Lector("Unidades")
                    lsTablas(iAux3).Fila("FechaRecuentoOriginal") = lsTablas(iAux1).Lector("Fecha")
                    lsTablas(iAux3).Fila("LineaOriginal") = lsTablas(iAux1).Lector("Linea")

                    dCantidadActual = fnDameStock(lsTablas(iAux1).Lector("Referencia"), lsTablas(iAux1).Lector("Almacen"))

                    If dCantidadActual - lsTablas(iAux1).Lector("Unidades") <= 0 Then
                        lsTablas(iAux3).Fila("Movimiento") = "10"
                        lsTablas(iAux3).Fila("UnidadesAjuste") = (dCantidadActual - lsTablas(iAux1).Lector("Unidades")) * -1
                    Else
                        lsTablas(iAux3).Fila("Movimiento") = "20"
                        lsTablas(iAux3).Fila("UnidadesAjuste") = dCantidadActual - lsTablas(iAux1).Lector("Unidades")
                    End If

                    lsTablas(iAux3).Insert()

                    If lsTablas(iAux3).Status <> 0 Then
                        sbERRORES(lsTablas(iAux3), Name)
                    Else
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iAux3).Tabla & " grabado.", vCodOper, "[Fecha=" & aFec(0).Text & "][Almacen=" & lsTablas(iAux1).Lector("Almacen") & "][Referencia=" & lsTablas(iAux1).Lector("Referencia") & "]")
                    End If
                Loop
            End If

        Catch ex As Exception
            bHayError = True
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))
        fnCierraTablaAux(lsTablas(iAux3))

        If Not bHayError Then
            ' Si no hybo error borro del fichero temporal de recuentos el recuento

            Try

                vSQL = "DELETE  FROM " & lsTablas(iRecTmp).Tabla_Parseada & " WHERE Fecha=" & fnValidaFecha(CGrid.Text(pnLinea, vCFec), SentidoFecha.F_Grabar) & " AND Almacen='" & CGrid.Text(pnLinea, vCCodAlm) & "'"

                If lsTablas(iRecTmp).Ejecuta_SQL_Conexion(vSQL) = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iRecTmp).Tabla & " eliminado.", vCodOper, vSQL)
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
        End If

    End Sub


    Private Sub SbValidar_Recuento()

        vAlmacenAnterior = ""
        vNumLinea = 0

        Try
            For i = 1 To Grid.Rows
                If CGrid.Text(i, 0) = "" Then Exit For

                If CGrid.Text(i, vCVal) = "1" Then
                    sdGrabar_Validacion(i)
                End If
            Next

            sbPoneBlancos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

End Class