Public Class frmEstaProveedor



#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos
    Dim peF2Pro As ePermisosEspeciales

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
    Dim vVenta(12, 3)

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
                Case 0 'Vendedor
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
                        FocoR.Focus()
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

            If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
            aAlf(0).Text = aAlf(0).Text.PadLeft(aAlf(0).MaxLength, "0")
            lsTablas(iPro).GetEqual("Codigo='" & aAlf(0).Text & "'")
            If lsTablas(iPro).Status = 4 Then
                Desvendedor.Text = ""
                aAlf(0).Focus() : Exit Sub
            Else
                Desvendedor.Text = lsTablas(iPro).Fila("NombreComercial")
            End If


            sbLeer(aAlf(0).Text)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'listador
                    Cursor = Cursors.WaitCursor
                    AbreForm(New frmInfcomprasproveedor, True)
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
            CGrid.Titulos = "Mes|Costo"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 1  2  3  4  5  6  7  8 9
            CGrid.NumCar = "012014"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789
            CGrid.Alinear = "01"
            CGrid.AlinearCab = "22"


            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789
            CGrid.TipoCampo = "AN"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2 3 4 5 6 7 8
            CGrid.Decimales = "0002"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumLineas = 13
            CGrid.NumCol = 2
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

            Rango = Grid.GetCellRange(13, 0, 13, 1)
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


    Private Sub sbLeer(ByVal vCodigo As String)

        Try

            If lsTablas(IcomprasProv).GetEqual("Codigo='" & vCodigo & "'") = False Then Exit Sub

            aAlf(0).Tag = lsTablas(IcomprasProv).Fila("Id").ToString

            sbLectura(vCodigo)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos()

        Try

            For I As Integer = 0 To aAlf.Count - 1 : aAlf(I).Text = "" : Next I
            Desvendedor.Text = ""
            Grafico.Series(0).Points.Clear()

            sbBorragrid()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sbBorragrid()
        Try
            For i As Integer = 1 To 13
                CGrid.Text(i, 1) = ""
            Next
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub sbPrimero()

        Try
            If lsTablas(IcomprasProv).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(IcomprasProv).MoveFrist()


            If lsTablas(IcomprasProv).Status <> 0 Then
                sbERRORES(lsTablas(IcomprasProv), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IcomprasProv).Fila("Codigo"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(IcomprasProv).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If


            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(IcomprasProv).MoveLast()
            Else
                lsTablas(IcomprasProv).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(IcomprasProv).MoveNext()
            End If

            If lsTablas(IcomprasProv).Status <> 0 And lsTablas(IcomprasProv).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(IcomprasProv), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IcomprasProv).Fila("Codigo"))
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub sbAnterior()
        Try
            If lsTablas(IcomprasProv).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(IcomprasProv).MoveLast()
            Else
                lsTablas(IcomprasProv).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(IcomprasProv).MovePrevious()
            End If

            If lsTablas(IcomprasProv).Status <> 0 And lsTablas(IcomprasProv).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(IcomprasProv), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IcomprasProv).Fila("Codigo"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(IcomprasProv).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(IcomprasProv).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(IcomprasProv).MoveLast()

            If lsTablas(IcomprasProv).Status <> 0 And lsTablas(IcomprasProv).Status <> 9 And lsTablas(IcomprasProv).Status <> 4 Then
                sbERRORES(lsTablas(IcomprasProv), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer(lsTablas(IcomprasProv).Fila("Codigo"))
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLectura(ByVal vCodigo As String)

        sbBorragrid()

        Grafico.Series(0).Points.Clear()
        Dim vLineaGrid As Integer = 0
        Dim vSumaCosto As Double = 0

        Try

            ' Pongo el Vendedor
            aAlf(0).Text = vCodigo
            lsTablas(iPro).GetEqual("Codigo='" & vCodigo & "'")
            If lsTablas(iVen).Status = 4 Then
                Desvendedor.Text = ""
            Else
                Desvendedor.Text = lsTablas(iPro).Fila("NombreComercial")
            End If

            For i = 1 To 12 : vVenta(i, 2) = 0 : Next i

            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), IcomprasProv)

            vFiltroSuma = "codigo,mes, isnull(sum(costo),0) as TotCosto"

            vFiltroSQL = "Codigo='" & vCodigo & "'"

            vSQL = "SELECT " & vFiltroSuma & " FROM " & lsTablasLocal(iAux1).Tabla_Parseada & " WHERE " & vFiltroSQL & " Group by codigo,mes ORDER BY Mes"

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

                        Grid(vLineaGrid, 1) = lsTablasLocal(iAux1).Lector("TotCosto")
                        vSumaCosto = vSumaCosto + lsTablasLocal(iAux1).Lector("TotCosto")
                        vVenta(SDbl(lsTablasLocal(iAux1).Lector("mes")), 2) = lsTablasLocal(iAux1).Lector("TotCosto")
                        Grid(13, 1) = vSumaCosto
                    Loop
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablasLocal(iAux1).Lector_Cerrar()


            If vConfig.SistemaFiscalInternacional = True Then
                For i As Integer = 4 To 12
                    Grafico.Series(0).Points.AddXY(vVenta(i, 1), vVenta(i, 2))
                Next

                For i As Integer = 1 To 3
                    Grafico.Series(0).Points.AddXY(vVenta(i, 1), vVenta(i, 2))
                Next
            Else
                For i As Integer = 1 To 12
                    Grafico.Series(0).Points.AddXY(vVenta(i, 1), vVenta(i, 2))
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 9, 11)

    End Sub

#End Region



End Class
