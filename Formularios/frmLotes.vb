Public Class frmLotes



#Region "Definiciones"
    Dim peF2Art As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aBtnGrid As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '================================================

    '================================================
    'Declaraciones para Grid 
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCLot As Integer = 0 'Columna Lote
    Dim vCFCad As Integer = 1 'Columna Fecha caducidad
    Dim vCId As Integer = 2 'Columna Id
    '================================================

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnG", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

#End Region



#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    'sbPoneBlancos(True)
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try
            Select Case e.KeyCode
                Case Keys.PageUp  'RePag
                    CGrid.LineaAtras()

                Case Keys.PageDown  'AvPág
                    CGrid.LineaAlante()

                Case Keys.End  'Fin                    
                    Grid.Row = CGrid.NumLineasCargadas

                Case 36 'Inicio                    
                    Grid.Row = 1

                Case Keys.F3 'Listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iLot, "Lotes")
                    Cursor = Cursors.Default
            End Select
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'referencia
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt
                    vFiltroBusca = "Trazabilidad='S'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""                        
                        Foco.Focus()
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
                Case 0 'listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iLot, "Lotes")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()


                Case 1 'borrar
                    sbBorrar()
                    Exit Select



                Case 2 'salir
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub BtnGrid_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGrid.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    Grid.Row = 1

                Case 1 'fin                    
                    Grid.Row = Grid.Rows - 1

                Case 2 'RePag                              
                    If Grid.Row > 1 Then
                        Grid.Row = Grid.Row - 1
                    End If

                Case 3 'AvPag
                    If Grid.Rows - 1 > Grid.Row Then
                        Grid.Row = Grid.Row + 1
                    End If

                Case 4 'Insert
                    CGrid.BotonInsertarLinea(1)

                Case 5 'Sup
                    If aAlf(0).Text <> "" And Grid.get_TextMatrix(Grid.Row, vCId) <> "" Then
                        If fnMira_Acceso(eTipoAcceso.Borrado, 1, 10) = False Then
                            Grid.Focus()
                            Exit Sub
                        End If

                        If MsgBox("¿Eliminar el Lote seleccionado?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            Grid.Focus()
                            Exit Sub
                        End If

                        If lsTablas(iLot).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iLot).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iLot).Tabla & " eliminado.", vCodOper, "[Referencia=" & aAlf(0).Text & "]")
                            sbLeer()
                        End If
                    End If
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Foco"

    Private Sub Foco_Enter(sender As Object, e As System.EventArgs) Handles Foco.Enter

        If aAlf(0).Text = "" Then
            aAlf(0).Focus()
            Exit Sub
        End If

        If lsTablas(iArt).GetEqual("referencia='" & aAlf(0).Text & "'") = True Then
            sbLeer()
        Else
            If lsTablas(iArt).Status <> 0 And lsTablas(iArt).Status <> 4 Then
                sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
        End If

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iLot).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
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
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'lopd

            sbConfiguraTitulosGrid()
            Foco.Left = Foco.Width * -1

            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True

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

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, 1, 10) = False Then
                aAlf(0).Focus()
                Exit Sub
            End If

            If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub


            If MsgBox("¿Eliminar el Lote Seleccionado?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(0).Focus()
                Exit Sub
            End If

            If lsTablas(iLot).Ejecuta_SQL_Conexion("delete from " & lsTablas(iLot).Tabla_Parseada & " where referencia='" & aAlf(0).Text & "' And Lote='" & CGrid.Text(Grid.Row, vCLot) & "'") = True Then
                sbLeer()
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iLot).Tabla & " eliminado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][Lote=" & CGrid.Text(Grid.Row, vCLot) & "]")
            End If




            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla



            sbInicializacionGrid(CGrid)



            CGrid.NumLineas = 22



            ' Titulos: Cabeceras de la Grid            
            '                  0         1         2
            CGrid.Titulos = "Lote|Fecha Caducidad|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1
            CGrid.NumCar = "020010"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1
            CGrid.Decimales = "0000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01
            CGrid.Alinear = "02"
            CGrid.AlinearCab = "22"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01
            CGrid.TipoCampo = "AA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 3
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()

            BotoneraG.Left = Grid.Left
            BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try

            aAlf(0).Text = lsTablas(iArt).Fila("referencia")
            pnDesArticulo.Text = lsTablas(iArt).Fila("descripcion")

            '=========================================================================
            'Leer Lotes 
            '=========================================================================
            Dim vLineaGrid As Integer = 0
            Dim vSQL As SqlClient.SqlDataReader = lsTablas(iLot).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iLot).Tabla_Parseada & " WHERE referencia='" & aAlf(0).Text & "' ORDER BY Lote,FechaCad")

            CGrid.Borra_Grid()
            Grid.ScrollBars = ScrollBars.None
            Grid.EndUpdate()
            Grid.Rows = 1000000
            Grid.BeginUpdate()

            Try
                If IsNothing(vSQL) = False Then
                    Do Until vSQL.Read = False
                        vLineaGrid = vLineaGrid + 1
                        Grid.Item(vLineaGrid, vCLot) = vSQL("Lote").ToString
                        If vSQL("FechaCad") = 0 Then
                            Grid.Item(vLineaGrid, vCFCad) = Nothing
                        Else
                            Grid.Item(vLineaGrid, vCFCad) = fnValidaFecha(vSQL("FechaCad").ToString, SentidoFecha.F_Leer)
                        End If
                        Grid.Item(vLineaGrid, vCId) = vSQL("id").ToString
                    Loop

                    Grid.EndUpdate()
                    Grid.Rows = vLineaGrid + 1

                    If Grid.Rows > CGrid.NumLineas Then Grid.ScrollBars = ScrollBars.Vertical
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            vSQL.Close()
            vSQL = Nothing
            '=========================================================================            

            Grid.Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iVen).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            aBtn(0).Enabled = False 'Notas
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aAlf(0).Text = fnProximoCodigo(lsTablas(iVen), "Codigo").ToString
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 10)

    End Sub


#End Region




End Class
