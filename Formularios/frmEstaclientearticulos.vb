Public Class frmEstaclientearticulos



#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim peF2Art As ePermisosEspeciales
    Dim peF2Cli As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================
    Dim CGrid As New SicoClasesNET2013.clsGrid() 'Grid
    Dim StyloGris As C1.Win.C1FlexGrid.CellStyle
    Dim StyloGrisOscuro As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange
    Dim vFiltroSQL As String
    Dim vFiltroSuma As String
    Dim vVenta(12, 5)

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos()
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0

                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                lsTablas(iCli).GetEqual("Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    Desvendedor.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                Else
                    Desvendedor.Text = lsTablas(iCli).Fila("NombreComercial")
                End If

            Case 1

                If aAlf(vIndice).FocoSiguiente <> Alma.hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                lsTablas(iArt).GetEqual("referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    Desarticulos.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                Else
                    Desarticulos.Text = lsTablas(iArt).Fila("Descripcion")
                End If


        End Select

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()

                Case Keys.PageDown
                    sbSiguiente()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'articulo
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
                        Alma.Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region

    Private Sub FocoR_Enter(sender As Object, e As System.EventArgs) Handles FocoR.Enter

        Try
            sbLeer(aAlf(0).Text, aAlf(1).Text, Alma.Text.Substring(0, 2))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Btn_00_Click(sender As Object, e As EventArgs) Handles Btn_00.Click
        sbLeer(aAlf(0).Text, aAlf(1).Text, Alma.Text.Substring(0, 2))

    End Sub

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'listador
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmInfventascliaticulos, True)
                    Cursor = Cursors.Default
                    aAlf(0).Focus()


                Case 1 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 2 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 3 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 4 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 5 'SALIR                                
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
            lsTablas(iSec).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)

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

            FocoR.Left = FocoR.Width * -1

            sbConfiguratitulosGrid()

            CentraForm()


            If fnAbrirTablas() = False Then vSalir = True


            lsTablas(iAlm).Lector_Cargar("codigo,nombre", lsTablas(iAlm).Tabla, "", "codigo")
            Do Until lsTablas(iAlm).Lector.Read = False
                Alma.Items.Add(lsTablas(iAlm).Lector("Codigo") & "-" & lsTablas(iAlm).Lector("Nombre"))
            Loop
            lsTablas(iAlm).Lector_Cerrar()
            If Alma.Items.Count > 0 Then Alma.SelectedIndex = 0

            For i = 1 To 12
                vVenta(i, 1) = UCase(fnLeft(MonthName(i), 1)) & Mid(MonthName(i), 2, 2) & "."
            Next i


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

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

    Sub sbConfiguratitulosGrid()
        Try

            CGrid.Tabla = Grid
            CGrid.AnchoColumnaFija = 30
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.MostrarCeroEnColumnas = ""

            sbInicializacionGrid(CGrid)


            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                     0     1    2     3         4        4       6         7     8    9    10   11
            CGrid.Titulos = "Mes|Unidades|Uni.S/C|Costo|Venta|%Ben."

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 1  2  3  4  5  6  7  8 9
            CGrid.NumCar = "012010010014014006"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789
            CGrid.Alinear = "011111"
            CGrid.AlinearCab = "222222"


            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789
            CGrid.TipoCampo = "ANNNNN"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2 3 4 5 6 7 8
            CGrid.Decimales = "000202020202"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumLineas = 13
            CGrid.NumCol = 6
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()
            Grid.ScrollBars = ScrollBars.None


            StyloGris = Grid.Styles.Add("Gris")
            StyloGrisOscuro = Grid.Styles.Add("GrisOscuro")

            StyloGris.BackColor = Color.LightGray
            StyloGris.Font = New Font("Verdana", 8, FontStyle.Bold)

            Rango = Grid.GetCellRange(1, 0, 13, 0)
            Rango.Style = StyloGris

            StyloGrisOscuro.BackColor = Color.Gray
            StyloGrisOscuro.Font = New Font("Verdana", 8, FontStyle.Bold)
            StyloGrisOscuro.ForeColor = Color.White

            Rango = Grid.GetCellRange(13, 0, 13, 5)
            Rango.Style = StyloGrisOscuro


            If vConfig.SistemaFiscalInternacional = True Then
                CGrid.TextoAGrid(1, 0, "Abril")
                CGrid.TextoAGrid(2, 0, "Mayo")
                CGrid.TextoAGrid(3, 0, "Junio")
                CGrid.TextoAGrid(4, 0, "Julio")
                CGrid.TextoAGrid(5, 0, "Agosto")
                CGrid.TextoAGrid(6, 0, "Septiembre")
                CGrid.TextoAGrid(7, 0, "Octubre")
                CGrid.TextoAGrid(8, 0, "Noviembre")
                CGrid.TextoAGrid(9, 0, "Diciembre")
                CGrid.TextoAGrid(10, 0, "Enero")
                CGrid.TextoAGrid(11, 0, "Febrero")
                CGrid.TextoAGrid(12, 0, "Marzo")
            Else
                CGrid.TextoAGrid(1, 0, "Enero")
                CGrid.TextoAGrid(2, 0, "Febrero")
                CGrid.TextoAGrid(3, 0, "Marzo")
                CGrid.TextoAGrid(4, 0, "Abril")
                CGrid.TextoAGrid(5, 0, "Mayo")
                CGrid.TextoAGrid(6, 0, "Junio")
                CGrid.TextoAGrid(7, 0, "Julio")
                CGrid.TextoAGrid(8, 0, "Agosto")
                CGrid.TextoAGrid(9, 0, "Septiembre")
                CGrid.TextoAGrid(10, 0, "Octubre")
                CGrid.TextoAGrid(11, 0, "Noviembre")
                CGrid.TextoAGrid(12, 0, "Diciembre")
            End If

            CGrid.TextoAGrid(13, 0, "Total")

            Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never

            Grid.Enabled = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeer(ByVal vCodigoVen As String, ByVal vCodigoArt As String, vAlmacen As String)

        Try

            lsTablas(IvtaArtiCli).GetEqual("Codigo='" & vCodigoVen & "' and Referencia='" & vCodigoArt & "'" & "' and Almacen='" & vAlmacen & "'")

            sbLectura(vCodigoVen, vCodigoArt, vAlmacen)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos()

        Try

            For I As Integer = 0 To aAlf.Count - 1 : aAlf(I).Text = "" : Next I
            Desvendedor.Text = "" : Desarticulos.Text = ""
            Grafico.Series(0).Points.Clear()
            Grafico.Series(1).Points.Clear()
            Grafico.Series(2).Points.Clear()
            Grafico.Series(3).Points.Clear()

            sbBorragrid()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sbBorragrid()
        Try
            For i As Integer = 1 To 13
                CGrid.Text(i, 1) = ""
                CGrid.Text(i, 2) = ""
                CGrid.Text(i, 3) = ""
                CGrid.Text(i, 4) = ""
                CGrid.Text(i, 5) = ""
            Next
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub sbPrimero()

        Try
            If lsTablas(IvtaArtiCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(IvtaArtiCli).MoveFrist()


            If lsTablas(IvtaArtiCli).Status <> 0 Then
                sbERRORES(lsTablas(IvtaArtiCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IvtaArtiCli).Fila("Codigo"), lsTablas(IvtaArtiCli).Fila("referencia"), lsTablas(IvtaArtiCli).Fila("almacen"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(IvtaArtiCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(IvtaArtiCli).GetEqual("id=" & fnPosicionaId(True))
            If lsTablas(IvtaArtiCli).Status <> 0 And lsTablas(IvtaArtiCli).Status <> 9 And lsTablas(IvtaArtiCli).Status <> 4 Then
                sbERRORES(lsTablas(IvtaArtiCli), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IvtaArtiCli).Fila("Codigo"), lsTablas(IvtaArtiCli).Fila("referencia"), lsTablas(IvtaArtiCli).Fila("almacen"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub sbAnterior()
        Try
            If lsTablas(IvtaArtiCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(IvtaArtiCli).GetEqual("id=" & fnPosicionaId(False))
            If lsTablas(IvtaArtiCli).Status <> 0 And lsTablas(IvtaArtiCli).Status <> 4 Then
                sbERRORES(lsTablas(IvtaArtiCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else

                sbLeer(lsTablas(IvtaArtiCli).Fila("Codigo"), lsTablas(IvtaArtiCli).Fila("referencia"), lsTablas(IvtaArtiCli).Fila("almacen"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(IvtaArtiCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(IvtaArtiCli).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(IvtaArtiCli).MoveLast()

            If lsTablas(IvtaArtiCli).Status <> 0 And lsTablas(IvtaArtiCli).Status <> 9 And lsTablas(IvtaArtiCli).Status <> 4 Then
                sbERRORES(lsTablas(IvtaArtiCli), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IvtaArtiCli).Fila("Codigo"), lsTablas(IvtaArtiCli).Fila("referencia"), lsTablas(IvtaArtiCli).Fila("almacen"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLectura(ByVal vCodigoVen As String, ByVal vCodigoArt As String, vAlmacen As String)
        sbBorragrid()
        Grafico.Series(0).Points.Clear()
        Grafico.Series(1).Points.Clear()
        Grafico.Series(2).Points.Clear()
        Grafico.Series(3).Points.Clear()
        Dim vLineaGrid As Integer = 0
        Dim vSumaUni As Double = 0
        Dim vSumaReg As Double = 0
        Dim vSumaCosto As Double = 0
        Dim vSumaVentas As Double = 0
        Dim vBene As Double = 0
        Try

            ' Pongo el Vendedor
            aAlf(0).Text = vCodigoVen
            lsTablas(iCli).GetEqual("Codigo='" & vCodigoVen & "'")
            If lsTablas(iCli).Status = 4 Then
                Desvendedor.Text = ""
            Else
                Desvendedor.Text = lsTablas(iCli).Fila("NombreComercial")
            End If

            ' Pongo el articulos
            aAlf(1).Text = vCodigoArt
            lsTablas(iArt).GetEqual("Referencia='" & vCodigoArt & "'")
            If lsTablas(iArt).Status = 4 Then
                Desarticulos.Text = ""
            Else
                Desarticulos.Text = lsTablas(iArt).Fila("Descripcion")
            End If


            Alma.SelectedIndex = Alma.FindString(vAlmacen)
            For i = 1 To 12 : vVenta(i, 2) = 0 : vVenta(i, 3) = 0 : vVenta(i, 4) = 0 : vVenta(i, 5) = 0 : Next i


            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), IvtaArtiCli)

            vFiltroSuma = "Codigo,Referencia,almacen,mes,isnull(sum(Unidades_Vta),0) as TotUni, isnull(sum(Unidades_Reg),0) as Totreg,isnull(sum(costo),0) as TotCosto, isnull(sum(venta),0) as TotVenta"

            vFiltroSQL = "Codigo='" & vCodigoVen & "' and referencia='" & vCodigoArt & "' and Almacen='" & vAlmacen & "'"

            vSQL = "SELECT " & vFiltroSuma & " FROM " & lsTablas(IvtaArtiCli).Tabla_Parseada & " WHERE " & vFiltroSQL & " Group by Codigo,Referencia,almacen,mes ORDER BY Mes"

            Try
                lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                    Do Until lsTablasLocal(iAux1).Lector.Read = False
                        If vConfig.SistemaFiscalInternacional = True Then
                            Select Case SDbl(lsTablasLocal(iAux1).Lector("mes"))
                                Case 1, 2, 3
                                    vLineaGrid = SDbl(lsTablasLocal(iAux1).Lector("mes")) + 9

                                Case Else
                                    vLineaGrid = SDbl(lsTablasLocal(iAux1).Lector("mes")) - 3
                            End Select
                        Else
                            vLineaGrid = lsTablasLocal(iAux1).Lector("mes")
                        End If

                        Grid(vLineaGrid, 1) = lsTablasLocal(iAux1).Lector("TotUni")
                        Grid(vLineaGrid, 2) = lsTablasLocal(iAux1).Lector("Totreg")
                        Grid(vLineaGrid, 3) = lsTablasLocal(iAux1).Lector("TotCosto")
                        Grid(vLineaGrid, 4) = lsTablasLocal(iAux1).Lector("TotVenta")
                        If lsTablasLocal(iAux1).Lector("TotVenta") = 0 Then vBene = 0 Else vBene = ((lsTablasLocal(iAux1).Lector("TotVenta") * 100) - (lsTablasLocal(iAux1).Lector("TotCosto") * 100)) / lsTablasLocal(iAux1).Lector("TotVenta")
                        Grid(vLineaGrid, 5) = vBene

                        vVenta(SDbl(lsTablasLocal(iAux1).Lector("mes")), 2) = lsTablasLocal(iAux1).Lector("TotUni")
                        vVenta(SDbl(lsTablasLocal(iAux1).Lector("mes")), 3) = lsTablasLocal(iAux1).Lector("TotReg")
                        vVenta(SDbl(lsTablasLocal(iAux1).Lector("mes")), 4) = lsTablasLocal(iAux1).Lector("TotCosto")
                        vVenta(SDbl(lsTablasLocal(iAux1).Lector("mes")), 5) = lsTablasLocal(iAux1).Lector("TotVenta")

                        vSumaUni = vSumaUni + lsTablasLocal(iAux1).Lector("TotUni")
                        vSumaReg = vSumaReg + lsTablasLocal(iAux1).Lector("TotReg")
                        vSumaCosto = vSumaCosto + lsTablasLocal(iAux1).Lector("TotCosto")
                        vSumaVentas = vSumaVentas + lsTablasLocal(iAux1).Lector("TotVenta")

                        Grid(13, 1) = vSumaUni
                        Grid(13, 2) = vSumaReg
                        Grid(13, 3) = vSumaCosto
                        Grid(13, 4) = vSumaVentas

                        If vSumaVentas = 0 Then vBene = 0 Else vBene = ((vSumaVentas * 100) - (vSumaCosto * 100)) / vSumaVentas
                        Grid(13, 5) = vBene
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Lectura] [vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablasLocal(iAux1).Lector_Cerrar()

            If vConfig.SistemaFiscalInternacional = True Then
                For i As Integer = 4 To 12
                    Grafico.Series(0).Points.AddXY(vVenta(i, 1), vVenta(i, 2))
                    Grafico.Series(1).Points.AddXY(vVenta(i, 1), vVenta(i, 3))
                    Grafico.Series(2).Points.AddXY(vVenta(i, 1), vVenta(i, 4))
                    Grafico.Series(3).Points.AddXY(vVenta(i, 1), vVenta(i, 5))
                Next

                For i As Integer = 1 To 3
                    Grafico.Series(0).Points.AddXY(vVenta(i, 1), vVenta(i, 2))
                    Grafico.Series(1).Points.AddXY(vVenta(i, 1), vVenta(i, 3))
                    Grafico.Series(2).Points.AddXY(vVenta(i, 1), vVenta(i, 4))
                    Grafico.Series(3).Points.AddXY(vVenta(i, 1), vVenta(i, 5))
                Next
            Else
                For i As Integer = 1 To 12
                    Grafico.Series(0).Points.AddXY(vVenta(i, 1), vVenta(i, 2))
                    Grafico.Series(1).Points.AddXY(vVenta(i, 1), vVenta(i, 3))
                    Grafico.Series(2).Points.AddXY(vVenta(i, 1), vVenta(i, 4))
                    Grafico.Series(3).Points.AddXY(vVenta(i, 1), vVenta(i, 5))
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))

    End Sub

    Function fnPosicionaId(pSiguiente As Boolean) As Long
        Dim vReg As DataRow

        fnPosicionaId = 0

        If pSiguiente = True Then
            vReg = lsTablas(IvtaArtiCli).LeerRegistro_GetRow("SELECT id FROM " & lsTablas(IvtaArtiCli).Tabla_Parseada & " where (codigo='" & aAlf(0).Text & "' and  Referencia='" & aAlf(1).Text & "' and almacen>'" & Alma.Text.Substring(0, 2) & "') or (codigo='" & aAlf(0).Text & "' and Referencia>'" & aAlf(1).Text & "') or (codigo>'" & aAlf(0).Text & "')  order by Codigo,Referencia,almacen")
            If IsNothing(vReg) = False Then
                fnPosicionaId = vReg("id")
            End If
        Else
            vReg = lsTablas(IvtaArtiCli).LeerRegistro_GetRow("Select id FROM " & lsTablas(IvtaArtiCli).Tabla_Parseada & " where (codigo='" & aAlf(0).Text & "' and Referencia='" & aAlf(0).Text & "' and almacen<'" & Alma.Text.Substring(0, 2) & "') or (codigo='" & aAlf(0).Text & "' and Referencia<'" & aAlf(1).Text & "' and almacen<'99')  or (codigo<'" & aAlf(0).Text & "') order by Codigo desc,Referencia desc,almacen desc")
            If IsNothing(vReg) = False Then
                fnPosicionaId = vReg("id")
            End If
        End If

    End Function


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 9, 6)

    End Sub

#End Region



End Class
