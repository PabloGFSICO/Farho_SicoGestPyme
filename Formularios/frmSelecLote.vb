Public Class frmSelecLote



#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim CGridD As New SicoClasesNET2013.clsGrid()

    '************************************************    


#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGIna = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGIna", Me)
        'For Each AlfGIna As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    AddHandler AlfGIna.Enter, AddressOf Me.AlfGIna_Enter
        '    AddHandler AlfGIna.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGina As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    RemoveHandler AlfGina.Enter, AddressOf Me.AlfGIna_Enter
        '    RemoveHandler AlfGina.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        Try

            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'lote                    
                    If aAlf(0).Text.Trim = "" Then
                        pnInfo.Visible = False
                        aFec(0).Text = ""

                        If aAlf(vIndice).FocoSiguiente = aFec(0).hWnd Then
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If

                    If lsTablas(iLot).GetEqual("Referencia='" & pnReferencia.Text & "' AND Lote='" & aAlf(vIndice).Text & "'") = False Then
                        pnInfo.Visible = True
                    Else
                        aFec(0).Text = fnValidaFecha(lsTablas(iLot).Fila("FechaCad"), SentidoFecha.F_Leer)
                        pnInfo.Visible = False
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'lote
                    vIdxTablaBusca = iLot
                    vFiltroBusca = "Referencia='" & pnReferencia.Text & "'"
                    vRefeLote = pnReferencia.Text
                    vVerLotecero = False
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
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'seleccionar     
                    If aAlf(0).Text.Trim = "" Then
                        MsgBox("Introducir Lote", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    ' Compruebo que si ha cambiado de lote si lo tengo que borrar
                    If vLote.BienedeCompras = True Then
                        If aAlf(0).Text <> LbLote.Text Then

                            Dim vComandSQL As New SqlClient.SqlCommand("DELETE FROM " & lsTablas(iLot).Tabla_Parseada & " WHERE Referencia='" & pnReferencia.Text & "' and Lote='" & LbLote.Text & "' and FechaLote='" & fnValidaFecha(LbFechacreacion.Text, SentidoFecha.F_Grabar) & "'", sqlConexion)

                            Try

                                If vComandSQL.ExecuteNonQuery() > 0 Then
                                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iLot).Tabla & " eliminado.", vCodOper, "[Referencia=" & pnReferencia.Text & "][Lote=" & LbLote.Text & "][Fecha Lote=" & LbFechacreacion.Text & "]")
                                End If
                            Catch ex As Exception
                                MsgBox("Error al eliminar la línea." & vbCrLf & lsTablas(iLot).ErrorDesc, MsgBoxStyle.Critical)
                            End Try

                            vComandSQL.Dispose()

                        End If
                    End If

                    vLote.Lote = aAlf(0).Text
                    vLote.FechaCad = aFec(0).Text

                    vLote.Lote = aAlf(0).Text
                    vLote.FechaCad = aFec(0).Text

                Case 2 'SALIR                                                
                    vLote.Lote = ""
                    vLote.FechaCad = ""
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

        Close()

    End Sub

#End Region



#Region "Fecha"

    Private Sub aFec_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnGotFocus

        'If aAlf(0).Text.Trim = "" Then
        '    pnInfo.Visible = False
        '    aAlf(0).Focus()
        'End If

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iLot).DesBloquearRegistro()            
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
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

            sbConfiguraTitulosGrid()


            If fnAbrirTablas() = False Then vSalir = True

            aAlf(0).Text = vLote.Lote
            aFec(0).Text = vLote.FechaCad
            LbFechacreacion.Text = vLote.FechaLote
            LbLote.Text = vLote.Lote

            If vLote.BienedeCompras = False Then
                aFec(0).Texto_Enabled = False
                aAlf(0).Texto_Enabled = False
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmSelecLote_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        sbLeer_Lotes()
        aAlf(0).Focus()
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
    Private Sub sbConfiguraTitulosGrid()

        Try
            sbInicializacionGrid(CGridD)

            CGridD.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridD.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridD.Tabla = GridD
            CGridD.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridD.NumLineas = 1



            ' Titulos: Cabeceras de la Grid            
            '                     0           1        2        3       4   
            CGridD.Titulos = "Lote|F.Lotes|F.Caducidad|Stock"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            CGridD.NumCar = "020015015015"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4
            CGridD.Decimales = "00000002"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridD.Alinear = "0221"
            CGridD.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridD.TipoCampo = "AFFN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 4
            CGridD.ColInvisible = 0

            CGridD.Config_Grid()

            GridD.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeer_Lotes()
        Dim vLineaGrid As Integer = 0
        Dim vCantidadLote As Double = 0
        Dim vSQL As String = ""

        fnAbreTablaAux(iAux1, iLot, Me.Name)

        CGridD.Borra_Grid()
        GridD.ScrollBars = ScrollBars.None
        GridD.EndUpdate()
        GridD.Rows = 100000
        GridD.BeginUpdate()

        Dim vSQLStockActualLote As String = fnBuscaStockLotes("a.referencia", "a.lote")

        vSQL = "select " & vSQLStockActualLote & " as StockActual, * FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE Referencia='" & pnReferencia.Text & "' and " & vSQLStockActualLote & "<>0 ORDER BY Lote,FechaLote"


        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try

            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vCantidadLote = lsTablas(iAux1).Lector("StockActual")
                    vLineaGrid = vLineaGrid + 1
                    GridD(vLineaGrid, 0) = lsTablas(iAux1).Lector("Lote")
                    GridD(vLineaGrid, 1) = IIf(lsTablas(iAux1).Lector("FechaLote") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("FechaLote"), SentidoFecha.F_Leer))
                    GridD(vLineaGrid, 2) = IIf(lsTablas(iAux1).Lector("FechaCad") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("FechaCad"), SentidoFecha.F_Leer))
                    GridD(vLineaGrid, 3) = vCantidadLote
                Loop

                lsTablas(iAux1).Lector_Cerrar()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridD.EndUpdate()
        GridD.Rows = vLineaGrid + 1

        fnCierraTablaAux(lsTablas(iAux1))
    End Sub

    Private Sub GridD_Click(sender As Object, e As EventArgs) Handles GridD.Click
        aAlf(0).Text = GridD.get_TextMatrix(GridD.Row, 0)
        aFec(0).Text = GridD.get_TextMatrix(GridD.Row, 2)
        aAlf(0).Focus()
    End Sub


#End Region



End Class
