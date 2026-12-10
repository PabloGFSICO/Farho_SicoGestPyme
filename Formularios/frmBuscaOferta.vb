Public Class frmBuscaOferta

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid de 'Cabecera'
    '================================================    
    Dim CGridP As New SicoClasesNET2013.clsGrid()
    Dim vCNumP As Integer = 0 'Columna Numero documento
    Dim vCFecP As Integer = 1 'Columna fecha 
    Dim vCImpP As Integer = 2 'Columna importe    
    Dim vCRefP As Integer = 3 'Columna Referencia
    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridD As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Integer = 0 'Columna Referencia Detalle
    Dim vCDesD As Integer = 1 'Columna Descripción Detalle
    Dim vCUniD As Integer = 2 'Columna Unidades Detalle
    Dim vCPreD As Integer = 3 'Columna Precio Detalle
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

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'seleccionar     
                    If GridDocumentos.Rows = 1 Then
                        aCbo(0).Focus()
                        Exit Sub
                    End If
                    If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then
                        aCbo(0).Focus()
                        Exit Sub
                    End If

                    vTraspasa = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 3) 'serie
                    vTraspasa1 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(4, 6) 'numero
                    vTraspasa2 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(11, 2) 'sufijo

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

#Region "Combo"

    Private Sub Me_aCbo_SelectedValueChanged(sender As Object, e As EventArgs) Handles Me.aCbo_SelectedValueChanged

        Try

            sbLeerDocumentos()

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

            If fnAbrirTablas() = False Then vSalir = True

            pnCliente.Text = vTraspasa & "-" & vTraspasa1
            vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""

            sbConfiguraTitulosGrid_Documentos()
            sbConfiguraTitulosGrid_Detalle()

            aCbo(0).SelectedIndex = 0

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
                    aCbo(0).Focus()
                    Exit Sub
                End If

                If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then
                    aCbo(0).Focus()
                    Exit Sub
                End If

                vTraspasa = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 3) 'serie
                vTraspasa1 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(4, 6) 'numero
                vTraspasa2 = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(11, 2) 'sufijo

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
            '                      0          1         2        3
            CGridD.Titulos = "Referencia|Descripción|Unidades|Precio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridD.NumCar = "020055012009"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                                          3
            CGridD.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridD.Alinear = "0011"
            CGridD.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridD.TipoCampo = "AANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 4
            CGridD.ColInvisible = 0

            CGridD.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridDetalle.ExtendLastCol = True
            GridDetalle.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------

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
            CGridP.NumLineas = 14



            ' Titulos: Cabeceras de la Grid            
            '                     0       1       2        3        
            CGridP.Titulos = "Nº Oferta|Fecha|Importe|Referencia"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  
            CGridP.NumCar = "012010010020"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 
            CGridP.Decimales = "00000200"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridP.Alinear = "2210"
            CGridP.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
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
        Dim vSQL As String = "select referencia,descripcion,unidades,precio FROM " & lsTablas(iDOfe).Tabla_Parseada & " WHERE serie='" & pSerie & "' and Numero='" & pNumero & "' and Sufijo='" & pSufijo & "' ORDER BY Linea"

        fnAbreTablaAux(iAux1, iDOfe, Me.Name)

        lsTablas(iAux1).Lector_Cargar(vSQL)

        CGridD.Borra_Grid()
        GridDetalle.ScrollBars = ScrollBars.None
        GridDetalle.EndUpdate()
        GridDetalle.Rows = 100000
        GridDetalle.BeginUpdate()

        Try

            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1

                GridDetalle(vLineaGrid, vCRefD) = lsTablas(iAux1).Lector("referencia")
                GridDetalle(vLineaGrid, vCDesD) = lsTablas(iAux1).Lector("descripcion")
                GridDetalle(vLineaGrid, vCUniD) = lsTablas(iAux1).Lector("unidades")
                GridDetalle(vLineaGrid, vCPreD) = lsTablas(iAux1).Lector("precio")
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridDetalle.EndUpdate()
        GridDetalle.Rows = vLineaGrid + 1

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

    Private Sub sbLeerDocumentos()
        Dim vLineaGrid As Integer = 0
        Dim vSQL As String = "select (serie + '/' + numero + '-' + sufijo) as NDocumento, Fecha, referencia, TotalNeto, Portes, Imp_Dto From " & lsTablas(iCOfe).Tabla_Parseada & " where cliente='" & pnCliente.Text.Substring(0, 5) & "' and situacion='" & aCbo(0).Text.Substring(1, 1) & "' order by Fecha DESC,Serie,Numero DESC,sufijo DESC"

        fnAbreTablaAux(iAux1, iCOfe, Me.Name)

        lsTablas(iAux1).Lector_Cargar(vSQL)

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
                GridDocumentos(vLineaGrid, vCImpP) = lsTablas(iAux1).Lector("TotalNeto") + lsTablas(iAux1).Lector("Portes") - lsTablas(iAux1).Lector("Imp_Dto")
                GridDocumentos(vLineaGrid, vCRefP) = lsTablas(iAux1).Lector("referencia")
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

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

#End Region

End Class
