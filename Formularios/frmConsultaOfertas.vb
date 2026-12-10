Imports C1.Win.C1FlexGrid
Public Class frmConsultaOfertas

#Region "Definiciones"
    Dim peF2Cli As ePermisosEspeciales
    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid de 'Documentos'
    '================================================    
    Dim CGridP As New SicoClasesNET2013.clsGrid()
    Dim vCNumP As Integer = 0 'Columna Numero documento
    Dim vCFecP As Integer = 1 'Columna fecha 
    Dim vCImpP As Integer = 2 'Columna importe    
    Dim vCSitu As Integer = 3 'Columna nº pedido

    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridD As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Integer = 0 'Columna Referencia Detalle
    Dim vCDesD As Integer = 1 'Columna Descripción Detalle
    Dim vCc_v As Integer = 2  'Columna Costo/venta
    Dim vCUniD As Integer = 3 'Columna Unidades Detalle
    Dim vCPreD As Integer = 4 'Columna Precio Detalle
    Dim vCDto As Integer = 5 'Columna Precio Detalle
    Dim vCImpo As Integer = 6 'Columna Precio Detalle
    Dim vcTotak As Integer = 7 'Columna Precio Detalle


    '================================================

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

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cliente
                    If e.KeyCode = Keys.Enter Then
                        If aAlf(0).Text = "" Then
                            sbPoneBlancos()
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            aAlf(0).Text = aAlf(0).Text.PadLeft(aAlf(0).MaxLength, "0")
                            pnCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & aAlf(0).Text & "'")
                            If lsTablas(iCli).Status = 4 Then
                                sbPoneBlancos()
                                aAlf(0).Focus()
                                Exit Sub
                            End If
                        End If
                        sbLeerDocumentos()
                    End If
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
                        pnCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iCli).Status = 4 Then
                            sbPoneBlancos()
                            aAlf(vIndice).Focus()
                            Exit Sub
                        End If
                        sbLeerDocumentos()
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
                    If GridDocumentos.Rows = 1 Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If


                    vTraspasa = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 3) 'serie
                    vTraspasa1 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(4, 6) 'Numero
                    vTraspasa2 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(11, 2) 'Sufijo

                    Close()
                    Me.Dispose()

                Case 1 'cerrar
                    vTraspasa = ""
                    vTraspasa1 = ""
                    vTraspasa2 = ""
                    Close()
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

            sbMirarPermisosEspeciales() 'LOPD

            Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
            Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
            Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
            Me.Left = frmMenu.PanelIzquierdo_Ancho + 5


            If fnAbrirTablas() = False Then vSalir = True

            vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""

            sbConfiguraTitulosGrid_Documentos()

            sbConfiguraTitulosGrid_Detalle()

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

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDocumentos.AfterRowColChange

        Try
            If e.NewRange.r1 < 0 Then Exit Sub
            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GridDocumentos(e.NewRange.r1, vCNumP) = "" Then
                sbBorrarDetalle()
                Exit Sub
            End If

            sbLeerDetalle(GridDocumentos(e.NewRange.r1, vCNumP).ToString.Substring(0, 3), GridDocumentos(e.NewRange.r1, vCNumP).ToString.Substring(4, 6), GridDocumentos(e.NewRange.r1, vCNumP).ToString.Substring(11, 2))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDocumentos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridDocumentos.KeyDown

        Try

            If e.KeyCode = Keys.Enter Then
                If GridDocumentos.Rows = 1 Then
                    aAlf(0).Focus()
                    Exit Sub
                End If

                If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then
                    aAlf(0).Focus()
                    Exit Sub
                End If

                vTraspasa = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 1) 'tipo documento
                vTraspasa1 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(2, 3) 'serie
                vTraspasa2 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(6) 'numero

                Close()
                Me.Dispose()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

    '==================================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbBorrarDetalle()

        CGridD.Borra_Grid()
        GridDetalle.Rows = 1

    End Sub

    Private Sub sbConfiguraTitulosGrid_Detalle()

        Try
            sbInicializacionGrid(CGridD)

            CGridD.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridD.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridD.Tabla = GridDetalle
            CGridD.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridD.NumLineas = 1



            ' Titulos: Cabeceras de la Grid            
            '                     1          2      3      4      5       6       7      8  
            CGridD.Titulos = "Referencia|Descripción|P.|Cantidad|Precio| %Dto. |Importe|    Total    "


            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridD.NumCar = "020050001015015006015"


            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                                          3
            CGridD.Decimales = "000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & "02" & vDecimales.Costo.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridD.Alinear = "00211111"
            CGridD.AlinearCab = "22222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridD.TipoCampo = "AAANNNNN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 8
            CGridD.ColInvisible = 0

            CGridD.Config_Grid()

            GridDetalle.ExtendLastCol = False
            GridDetalle.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------

            GridDetalle.Rows = 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Documentos()

        Try
            sbInicializacionGrid(CGridP)

            CGridP.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridP.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridP.Tabla = GridDocumentos
            CGridP.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridP.NumLineas = 10



            ' Titulos: Cabeceras de la Grid            
            '                     0        1      2        3   
            CGridP.Titulos = "Nº Oferta|Fecha|Importe|Situación"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridP.NumCar = "015010015015"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4
            CGridP.Decimales = "00000200"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridP.Alinear = "2210"
            CGridP.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridP.TipoCampo = "AFNA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridP.NumCol = 4
            CGridP.ColInvisible = 0

            CGridP.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridDocumentos.ExplorerBar = Classic.ExplorerBarSettings.flexExMoveRows Or Classic.ExplorerBarSettings.flexExSortAndMove
            GridDocumentos.ExtendLastCol = True
            GridDocumentos.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalle(pSerie As String, pNumero As String, pSufijo As String)
        Dim vLineaGrid As Integer = 0


        fnAbreTablaAux(iAux1, iDOfe, Me.Name)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("Select referencia,descripcion,C_V,unidades,precio,Dto,Importe,ImpoLinea FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and sufijo='" & pSufijo & "' ORDER BY Linea")

        CGridD.Borra_Grid()
        GridDetalle.ScrollBars = ScrollBars.None
        GridDetalle.EndUpdate()
        GridDetalle.Rows = 100000
        GridDetalle.BeginUpdate()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1

                    GridDetalle(vLineaGrid, vCRefD) = vSQL("referencia")
                    GridDetalle(vLineaGrid, vCDesD) = vSQL("descripcion")
                    GridDetalle(vLineaGrid, vCc_v) = vSQL("C_V")
                    GridDetalle(vLineaGrid, vCUniD) = vSQL("unidades")
                    GridDetalle(vLineaGrid, vCPreD) = vSQL("precio")
                    GridDetalle(vLineaGrid, vCDto) = vSQL("Dto")
                    GridDetalle(vLineaGrid, vCImpo) = vSQL("Importe")
                    GridDetalle(vLineaGrid, vcTotak) = vSQL("ImpoLinea")
                Loop

                vSQL.Close()
                vSQL = Nothing
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridDetalle.EndUpdate()
        GridDetalle.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbLeerDocumentos()
        Dim vLineaGrid As Integer = 0


        fnAbreTablaAux(iAux1, iCOfe, Me.Name)
        lsTablas(iAux1).Lector_Cargar("select (serie + '-' + numero + '/' + Sufijo) as NDocumento, Fecha, Situacion, TotalNeto, Imp_Dto, Portes From " & lsTablas(iAux1).Tabla_Parseada & " where cliente='" & aAlf(0).Text & "' order by Fecha desc")

        CGridP.Borra_Grid()
        GridDocumentos.ScrollBars = ScrollBars.None
        GridDocumentos.EndUpdate()
        GridDocumentos.Rows = 100000
        GridDocumentos.BeginUpdate()

        Try

            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                GridDocumentos(vLineaGrid, vCNumP) = lsTablas(iAux1).Lector("NDocumento")
                GridDocumentos(vLineaGrid, vCFecP) = IIf(lsTablas(iAux1).Lector("fecha") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer))
                GridDocumentos(vLineaGrid, vCImpP) = lsTablas(iAux1).Lector("TotalNeto") + lsTablas(iAux1).Lector("Portes") + lsTablas(iAux1).Lector("Imp_Dto")
                If lsTablas(iAux1).Lector("Situacion") = "A" Then GridDocumentos(vLineaGrid, vCSitu) = "Aceptada"
                If lsTablas(iAux1).Lector("Situacion") = "P" Then GridDocumentos(vLineaGrid, vCSitu) = "Pendiente"
                If lsTablas(iAux1).Lector("Situacion") = "R" Then GridDocumentos(vLineaGrid, vCSitu) = "Rechazada"
            Loop


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridDocumentos.EndUpdate()
        GridDocumentos.Rows = vLineaGrid + 1
        GridDocumentos.ScrollBars = ScrollBars.Vertical

        If GridDocumentos.Rows > 1 Then
            sbLeerDetalle(GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 3), GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(4, 6), GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(11, 2))
        Else
            sbBorrarDetalle()
        End If

        GridDocumentos.Focus()

    End Sub

    Private Sub sbPoneBlancos()

        Try

            aAlf(0).Text = ""
            pnCliente.Text = ""
            CGridP.Borra_Grid()
            GridDocumentos.Rows = 1
            sbBorrarDetalle()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 2, 2)

    End Sub

#End Region

End Class
