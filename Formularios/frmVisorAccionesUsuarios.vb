Public Class frmVisorAccionesUsuarios

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCFec As Short = 0 'Fecha
    Dim vCHor As Short = 1 'Nº Pedido
    Dim vCUsu As Short = 2 'Forma de Pago
    Dim vCAcc As Short = 3 'Importe
    '================================================    

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region

#Region "Alf"

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try

            If vIndice = 2 Then
                Select Case e.KeyCode
                    Case Keys.Enter
                        sbBuscar()
                End Select
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmVisorAccionesUsuarios_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'codigo usuario
                If aAlf(vIndice).Text <> "" Then aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'seleccionar otro cliente
                    Close()


                Case 1 'cerrar
                    sbBuscar()
                    'sbBuscar_PRESENCIA()
                    Grid.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Fecha"

    Private Sub Me_aFec_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnGotFocus

        vIndice = aFec.Index(sender)

    End Sub

    Private Sub Me_aFec_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

    End Sub

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)
        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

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

            sbQuitarInfo()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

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

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid"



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

            sbInicializacionGrid(CGrid)

            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                  0    1      2      3
            CGrid.Titulos = "Fecha|Hora|Usuario|Acción"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3
            CGrid.NumCar = "010008002050"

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
            CGrid.Alinear = "2220"
            CGrid.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "FAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 4
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
            Grid.ScrollBars = ScrollBars.Both


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionFree 'Bookmar por Linea
            'Grid.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Light 'No Muestra el foco en la celda

            Grid.Sort = C1.Win.C1FlexGrid.Classic.SortSettings.flexSortGenericAscending

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    '    Private Sub sbBuscar_PRESENCIA()

    '        Dim vLineaGrid As Integer = 0
    '        Dim vCadena As String = ""
    '        Dim vEstado As String = "0"
    '        Dim vOperario As String = ""
    '        Dim vFecha_Inicio As String = ""
    '        Dim vHoraIni As String = ""
    '        Dim vFecha_Fin As String = ""
    '        Dim vHoraFin As String = ""
    '        Dim vAutoCierre As String = "0"
    '        Dim vFecha_CierreAuto As String = ""
    '        Dim vHoraCierreAuto As String = ""
    '        Dim vTiempoTotalFichaje As Long = 0
    '        Dim vTiempoFueraHorario As Long = 0
    '        Dim vSQL As String = ""

    '        Dim vHora As String = ""
    '        Dim vUsuario As String = ""
    '        Dim vAccion As String = ""


    '        sbPonerInfo()

    '        CGrid.Borra_Grid()
    '        Grid.EndUpdate()
    '        Grid.Rows = 10000000
    '        Grid.BeginUpdate()


    '        For vDiaControl As Short = 1 To 9 'dia
    '            pnProgreso.Text = "Buscando... " & vDiaControl  '& vFecha
    '            Application.DoEvents()

    '            For vOperarioControl As Short = 1 To 33 'operario
    '                Dim vSR As New System.IO.StreamReader(vDirectorio & "\log\usuario.log")

    '                Try

    '                    Do Until vSR.EndOfStream

    '                        vCadena = vSR.ReadLine

    '                        If IsNothing(vCadena) = True Then GoTo gtSiguiente
    '                        If vCadena.Length < 113 Then GoTo gtSiguiente

    '                        '---- COMPROBAR ENTRADA -------------
    '                        If vFecha_Inicio = "" Then
    '                            If vDiaControl = SDbl(vCadena.Substring(0, 2)) Then
    '                                If vCadena.Contains("Entrada a trabajo grabada.  /  Valores: [Trabajador=") = True Then
    '                                    'comprobar operario
    '                                    If vCadena.Length > 188 Then
    '                                        If vOperarioControl = SDbl(vCadena.Substring(185, 3)) Then
    '                                            vEstado = "1"
    '                                            vFecha_Inicio = vCadena.Substring(0, 10) 'fecha
    '                                            vHoraIni = vCadena.Substring(12, 8) 'hor
    '                                            vOperario = vCadena.Substring(185, 3)
    '                                        End If
    '                                    End If
    '                                End If
    '                            End If
    '                        Else
    '                            '---- COMPROBAR SALIDA -------------
    '                            If vDiaControl = SDbl(vCadena.Substring(0, 2)) Then
    '                                If vCadena.Contains("Salida de trabajo grabada.  /  Valores: [Trabajador=") = True Then
    '                                    'comprobar operario
    '                                    If vCadena.Length > 188 Then
    '                                        If vOperarioControl = SDbl(vCadena.Substring(185, 3)) Then
    '                                            vEstado = "0"
    '                                            vFecha_Fin = vCadena.Substring(0, 10) 'fecha
    '                                            vHoraFin = vCadena.Substring(12, 8) 'hor
    '                                            vOperario = vCadena.Substring(185, 3)

    '                                            vTiempoFichaje = fnCalcularTiempoFichaje("01", fnValidaFecha(vFecha_Inicio, SentidoFecha.F_Grabar), fnValidaFecha(vFecha_Fin, SentidoFecha.F_Grabar), vHoraIni, vHoraFin)
    '                                            vTiempoTotalFichaje = vTiempoFichaje.TiempoNormal + vTiempoFichaje.TiempoFueraHorario
    '                                            vTiempoFueraHorario = vTiempoFichaje.TiempoFueraHorario

    '                                            vSQL = "INSERT INTO " & lsTablas(iPre).Tabla_Parseada & " (Estado,
    '                                                                                    Operario,
    '                                                                                    Fecha_Inicio,
    '                                                                                    HoraIni,
    '                                                                                    InicioRojo,
    '                                                                                    Fecha_Fin,
    '                                                                                    HoraFin,
    '                                                                                    FinRojo,
    '                                                                                    AutoCierre,
    '                                                                                    Fecha_CierreAuto,
    '                                                                                    HoraCierreAuto,
    '                                                                                    TiempoTotalFichaje,
    '                                                                                    TiempoFueraHorario)
    '                                                                              VALUES('" & vEstado & "'," & 'Estado
    '                                                                                    "'" & vOperario & "'," & 'Operario
    '                                                                                    "'" & fnValidaFecha(vFecha_Inicio, SentidoFecha.F_Grabar) & "'," & 'Fecha_Inicio
    '                                                                                    "'" & vHoraIni & "'," & 'HoraIni
    '                                                                                    "'N'," & 'InicioRojo
    '                                                                                    "'" & fnValidaFecha(vFecha_Fin, SentidoFecha.F_Grabar) & "'," & 'Fecha_Fin
    '                                                                                    "'" & vHoraFin & "'," & 'HoraFin
    '                                                                                    "'N'," & 'FinRojo
    '                                                                                    "'0'," & 'AutoCierre
    '                                                                                    "'0'," & 'Fecha_CierreAuto
    '                                                                                    "'0'," & 'HoraCierreAuto
    '                                                                                    "'" & Replace(vTiempoTotalFichaje, ",", ".") & "'," & 'TiempoTotalFichaje
    '                                                                                    "'" & Replace(vTiempoFueraHorario, ",", ".") & "')" 'TiempoFueraHorario"
    '                                            If lsTablas(0).Ejecuta_SQL_Conexion(vSQL) = False Then
    '                                                MsgBox(lsTablas(0).ErrorDesc)
    '                                            End If

    '                                            vFecha_Inicio = ""
    '                                            vFecha_Fin = ""
    '                                            vHoraIni = ""
    '                                            vHoraFin = ""
    '                                            vOperario = ""
    '                                        End If
    '                                    End If
    '                                End If
    '                            End If
    '                            '----------------------------------
    '                        End If
    '                        '----------------------------------


    '                        vLineaGrid = vLineaGrid + 1
    'gtSiguiente:
    '                    Loop


    '                Catch ex As Exception
    '                    MsgBox(ex.ToString)
    '                End Try



    '                vSR.Close()
    '                vSR.Dispose()
    '            Next
    '        Next

    '        sbQuitarInfo()

    '        MsgBox("Proceso finalizado.")

    '    End Sub


    Private Sub sbBuscar()

        Dim vLineaGrid As Integer = 0
        Dim vCadena As String = ""
        Dim vFecha As String = ""
        Dim vHora As String = ""
        Dim vUsuario As String = ""
        Dim vAccion As String = ""
        Dim vMesINI As Short = Now.Month
        Dim vMesFIN As Short = Now.Month
        Dim vRutaLog As String = vDirectorio & "\log\" & vAnoCurso
        Dim vNombreLog As String = ""

        sbPonerInfo()

        CGrid.Borra_Grid()
        Grid.EndUpdate()
        Grid.Rows = 10000000
        Grid.BeginUpdate()

        '========================================================================================
        'OBTENER MESES DE BUSQUEDA
        '(Para abrir los archivos .log)
        '========================================================================================
        If aOpt(1).Checked = True Then 'LOPD no esta separado por meses
            vMesINI = 0
            vMesFIN = 0
        Else 'archivo dividido por meses
            If IsDate(aFec(0).Text) = True Then
                vMesINI = Month(aFec(0).Text)
                If vAnoCurso = "" Then vAnoCurso = fnAñoInicialConsulta(aFec(0).Text)
            End If

            If IsDate(aFec(1).Text) = True Then
                vMesFIN = Month(aFec(1).Text)
            End If
        End If

        If vAnoCurso = "" Then vAnoCurso = fnAñoInicialConsulta(Now.Date.ToString("dd/MM/yyyy"))
        '========================================================================================



        '========================================================================================
        'RECORRER LOS ARCHIVOS .LOG DE LOS MESES FILTRADOS
        '========================================================================================
        Try

            For m As Short = vMesINI To vMesFIN
                '---- Comprobar si existe el archivo.log -----------------------
                If aOpt(0).Checked = True Then
                    vNombreLog = vRutaLog & "\" & vAnoCurso & "-" & m.ToString.PadLeft(2, "0") & "-usuario.log"
                Else
                    vNombreLog = vRutaLog & "\" & vAnoCurso & "LOPD.log"
                End If


                If IO.File.Exists(vNombreLog) = True Then
                    Dim vSR As New System.IO.StreamReader(vNombreLog)

                    Do Until vSR.EndOfStream

                        vCadena = vSR.ReadLine

                        If IsNothing(vCadena) = True Then GoTo gtSiguiente
                        If vCadena.Length < 113 Then GoTo gtSiguiente

                        vCadena = vCadena & Space(500)

                        vFecha = vCadena.Substring(0, 10) 'fecha
                        vHora = vCadena.Substring(12, 8) 'hora
                        vUsuario = vCadena.Substring(22, 2) 'usuario

                        If aOpt(0).Checked = True Then 'usuario
                            vAccion = vCadena.Substring(133) 'accion
                        Else 'lopd
                            vAccion = vCadena.Substring(113) 'accion
                        End If

                        pnProgreso.Text = "Buscando... " & vFecha

                        Application.DoEvents()

                        '---- comprobar fecha -------------
                        If IsDate(vFecha) = False Then GoTo gtSiguiente

                        'fecha inicial
                        If fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) > 0 Then
                            If fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) > fnValidaFecha(vFecha, SentidoFecha.F_Grabar) Then GoTo gtSiguiente
                        End If

                        'fecha final
                        If fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) > 0 Then
                            If fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) < fnValidaFecha(vFecha, SentidoFecha.F_Grabar) Then Exit Do
                        End If
                        '----------------------------------

                        '---- comprobar usuario -----------
                        If aAlf(0).Text <> "" And aAlf(0).Text <> vUsuario Then GoTo gtSiguiente
                        '----------------------------------

                        '---- IGNORAR frmMenu y frmEmpresaActiva -------------------
                        '(quitado para Sicolares)
                        'If vCadena.ToUpper.Contains(" FRMMENU ") = True Or vCadena.ToUpper.Contains(" FRMEMPRESAACTIVA ") = True Then GoTo gtSiguiente
                        '-----------------------------------------------------------

                        '---- comprobar texto a filtrar ------
                        If aAlf(1).Text <> "" Then
                            If vCadena.ToUpper.Contains(aAlf(1).Text.ToUpper) = False Then GoTo gtSiguiente
                        End If

                        If aAlf(2).Text <> "" Then
                            If vCadena.ToUpper.Contains(aAlf(2).Text.ToUpper) = False Then GoTo gtSiguiente
                        End If
                        '-------------------------------------

                        vLineaGrid = vLineaGrid + 1

                        Grid(vLineaGrid, vCFec) = vFecha
                        Grid(vLineaGrid, vCHor) = vHora
                        Grid(vLineaGrid, vCUsu) = vUsuario
                        Grid(vLineaGrid, vCAcc) = vAccion
gtSiguiente:
                    Loop

                    vSR.Close()
                    vSR.Dispose()
                End If
                '---------------------------------------------------------------
            Next
            '========================================================================================

            Grid.EndUpdate()
            Grid.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        sbQuitarInfo()

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            CGrid.Borra_Grid()

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPonerInfo()

        oBar.Visible = False
        pnInfo.Dock = DockStyle.Fill
        pnInfo.BringToFront()

        Application.DoEvents()

    End Sub

    Private Sub sbQuitarInfo()

        pnInfo.Dock = DockStyle.None
        pnInfo.Left = pnInfo.Width * -1
        oBar.Visible = True

        Application.DoEvents()

    End Sub


#End Region

End Class
