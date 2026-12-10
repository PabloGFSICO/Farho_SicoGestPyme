Imports C1.Win.C1FlexGrid
Public Class frmCompruebaFtras


#Region "Definiciones"
    Dim peF3 As ePermisosEspeciales

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim Mete As Boolean
    Dim Contador As Double, NumeroRegistros As Double
    Dim Posi As Integer

    Dim vRegSiconta As DataRow
    '************************************************   
    Dim vCancela_Impresion As Boolean
    Dim vSQLCadena As String
    Dim vCadenaSQL As String
    Dim Vsql As String

    Dim CGrid As New SicoClasesNET2013.clsGrid()

    Dim vCAsiento As Integer = 0   'Col. Nº Asiento
    Dim vCNFactura As Integer = 1  'col. Nº Factura
    Dim vCImporteAsiento As Integer = 2   'col. Importe Asiento
    Dim vCImporte As Integer = 3   'col. Importe Facturas
    Dim vCdiferencia As Integer = 4   'col. Diferencia

    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vIAsiento As Integer = 0 'Asiento
    Dim vIFactura As Integer = 1 'Numero Factura
    Dim vImpoAsiento As Integer = 2 'Importe Asiento
    Dim vImporte As Integer = 3 'Importe Factura
    Dim vIDife As Integer = 4 'Diferencia

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()


    End Sub

#End Region




#Region "Eventos Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0
                    Lectura()
                    Exit Select

                Case 3 'GUARDAR                                       
                    Busca_Facturas()
                    aFec(0).Focus()
                    Exit Select

                Case 2 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Eventos del Formulario"


    Private Sub me_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated

    End Sub

    Private Sub me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

            '---- CERRAR TABLAS ----------------------
            sbCerrarTablas(Me)
            '-----------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
    End Sub

    Private Sub me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            vSalir = False

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)            
            'Me.Height = Me.Parent.ClientSize.Height
            'Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2

            Me.Height = SDbl(vTraspasa)
            Me.Left = SDbl(vTraspasa1)
            Me.Top = 95
            '-----------------------------------------------------------            

            Total.Text = ""
            If fnAbrirTablas() = False Then vSalir = True

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraGrid()

    End Sub

#End Region


    Public Sub New()

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Sub Busca_Facturas()
        Application.DoEvents()
        Dim vFiltroFecha As String = ""
        Dim vFiltrofecha1 As String = ""
        Dim vImpoFac As Double = 0
        Dim vFab As String = ""
        Dim vLineaGrid As Integer = 0
        Dim vDife As Double = 0

        Contador = 0

        Cursor = Cursors.WaitCursor

        oBar.Enabled = False

        fnAbreTablaAux(iAux1, Iresu, Me.Name)
        fnAbreTablaAux(iAux2, Iresu, Me.Name)

        vFiltrofecha = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
        vFiltrofecha1 = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 100000
        Grid.BeginUpdate()

        Vsql = "Select * FROM " & lsTablas(iAux1).Tabla_Parseada & " where " & vFiltrofecha & " order by tipodoc desc,fecha,numero"

        Total.Text = lsTablas(iAux2).SeleccionarSQLaDataSet(Vsql).Tables(0).Rows.Count

        PGB.Minimum = 0 : PGB.Maximum = 100 : Contador = 0
        NumeroRegistros = SDbl(Total.Text)

        lsTablas(iAux1).Lector_Cargar(Vsql)

        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    Contador = Contador + 1
                    If Contador <= NumeroRegistros Then PGB.Value = Int(Contador * 100 / NumeroRegistros)
                    Application.DoEvents()
                    vImpoFac = lsTablas(iAux1).Lector("ImporteNeto") + lsTablas(iAux1).Lector("ImportePortes") - lsTablas(iAux1).Lector("ImporteDto") + lsTablas(iAux1).Lector("ImporteIVA1") + lsTablas(iAux1).Lector("ImporteRec1") + lsTablas(iAux1).Lector("Impo_Recicla") + lsTablas(iAux1).Lector("Impo_Acumula")
                    ' Compruebo el Asiento

                    If lsTablas(iAux1).Lector("numero") = "200309" Then Stop

                    '---- D1-168 -------
                    'If lsTablas(iAux1).Lector("tipodoc") = "F" Then vFab = "FV" Else vFab = "AV"
                    'vRegSiconta = lsTablasSiconta(iMoviSiconta).LeerRegistro_GetRow(lsTablasSiconta(iMoviSiconta).Tabla, "Tipo_Asiento='CI' and Fab='" & vFab & "' and Documento='" & lsTablas(iAux1).Lector("TipoDoc") & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("Letraserie") & "/" & lsTablas(iAux1).Lector("Numero") & "'")
                    If lsTablas(iAux1).Lector("tipodoc") = "F" Or lsTablas(iAux1).Lector("tipodoc") = "T" Then vFab = "FV" Else vFab = "AV"
                    vRegSiconta = lsTablasSiconta(iMoviSiconta).LeerRegistro_GetRow(lsTablasSiconta(iMoviSiconta).Tabla, "Tipo_Asiento='CI' and Fab='" & vFab & "' and Documento='" & lsTablas(iAux1).Lector("TipoDoc") & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("Letraserie") & "/" & lsTablas(iAux1).Lector("Numero") & "'")
                    '-------------------

                    If IsNothing(vRegSiconta) = False Then
                        If vRegSiconta("Importe") <> vImpoFac Then
                            vLineaGrid = vLineaGrid + 1
                            Grid(vLineaGrid, vCAsiento) = vRegSiconta("N_Asiento")
                            Grid(vLineaGrid, vCNFactura) = vRegSiconta("Documento")
                            Grid(vLineaGrid, vCImporteAsiento) = vRegSiconta("Importe")
                            Grid(vLineaGrid, vCImporte) = vImpoFac
                            vDife = vRegSiconta("Importe") - vImpoFac
                            Grid(vLineaGrid, vCdiferencia) = vDife
                        End If
                    End If
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        lsTablas(iAux2).Lector_Cerrar()

        Grid.EndUpdate()

        If CGrid.NumLineas > vLineaGrid + 1 Then
            Grid.Rows = CGrid.NumLineas
        Else
            Grid.Rows = vLineaGrid + 1
        End If

        Grid.ScrollBars = ScrollBars.Vertical

        Grid.Row = 1

        Total.Text = ""
        PGB.Value = 0
        Application.DoEvents()
        Cursor = Cursors.Default
        oBar.Enabled = True

    End Sub

    Private Sub sbConfiguraGrid()

        CGrid.Tabla = Grid
        CGrid.Forma = Me
        CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
        CGrid.MostrarCeroEnColumnas = ""
        CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

        sbInicializacionGrid(CGrid)
        '-------------------------------------------------------------
        ' Titulos: Cabeceras de la Grid            
        '                  0              1         2           3         4   
        CGrid.Titulos = "Nº Asiento|Nº Factura|Imp.Asiento|Imp.Factu.|Diferencia"

        ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
        ' Decimales. Si el Número de Caracteres es menor que la cabecera,
        ' se ajusta a la cabecera
        ' Cuando es Cliente y una las Referencias
        '                 0  1  2  3  4
        CGrid.NumCar = "006015012012010"



        ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
        ' en dos y en el tipo Alfanumérico se suman los decimales al número de
        ' caracteres para dar el MaxCharacters de la TexBox
        ' Cuando es Cliente y una las Referencias
        '                   0 1 2 3 4
        CGrid.Decimales = "0000020202"



        ' Alinear y AlinearCab son para justificar las columnas y cabeceras
        ' Alinear justifica también los TextBox
        ' 0 Izquierda
        ' 1 Derecha
        ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
        ' Cuando es Cliente y una las Referencias
        '                01234
        CGrid.Alinear = "20111"
        CGrid.AlinearCab = "22222"



        ' Tipo de Campo
        '   -A: Alfanumérico
        '   -T: Texto Numérico
        '   -L: Texto Alfabético
        '   -N: Numérico
        '   -F: Fecha
        '   -S: S/N
        '                  01234
        CGrid.TipoCampo = "AANNN"



        '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
        CGrid.NumLineas = 1
        CGrid.NumCol = 5
        CGrid.ColInvisible = 0

        CGrid.Config_Grid()

        Grid.AllowResizing = C1.Win.C1FlexGrid.AllowResizingEnum.Columns
        Grid.ExtendLastCol = True
        Grid.ScrollBars = ScrollBars.Both
        Grid.ExplorerBar = Classic.ExplorerBarSettings.flexExMoveRows Or Classic.ExplorerBarSettings.flexExSortAndMove


        Dim vAncho As Integer = 0
        For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
            vAncho = vAncho + Grid.ColumnCollection(i).Width
        Next
        Grid.Width = vAncho + 18 '+18 = ancho scroll
        '------------------------------------------------------------
        '------------------------------------------------------------

    End Sub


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

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
        'Fab_00.Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub
    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        If String.IsNullOrEmpty(DestinoListado) Then
            If fnDialogoSeleccionaImpresora(10, 13) = True Then
                LP.Impresora = vIMPRESORA_Seleccionada
            End If
        Else
            vCancela_Impresion = True
        End If

    End Sub



#End Region

#Region "Impresión"

    Private Sub sbCabecera()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 5
            LP.Columnas(0) = 5


            '---- Cargo los textos ----------------------------
            LP.Col(vIAsiento, 0).Cabecera = "Nº Asiento"
            LP.Col(vIAsiento, 0).Caracteres = 6

            LP.Col(vIFactura, 0).Cabecera = "Numero Factura"
            LP.Col(vIFactura, 0).Caracteres = 15

            LP.Col(vImpoAsiento, 0).Cabecera = "Imp.Asiento"
            LP.Col(vImpoAsiento, 0).Caracteres = 8
            LP.Col(vImpoAsiento, 0).Decimales = 2
            LP.Col(vImpoAsiento, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vImpoAsiento, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vImpoAsiento, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vImporte, 0).Cabecera = "Imp.Factu."
            LP.Col(vImporte, 0).Caracteres = 8
            LP.Col(vImporte, 0).Decimales = 2
            LP.Col(vImporte, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vImporte, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vImporte, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vIDife, 0).Cabecera = "Diferencia"
            LP.Col(vIDife, 0).Caracteres = 8
            LP.Col(vIDife, 0).Decimales = 2
            LP.Col(vIDife, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vIDife, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vIDife, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            '---- Establecer tipo de letra a cada columna de Detalle ----
            'For i As Integer = 0 To LP.Columnas(0) - 1
            '    LP.Col(i, 0).FuenteCabecera = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold)
            'Next i
            '------------------------------------------------------------

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha.: " & aFec(0).Text & " Hasta " & aFec(1).Text, "000000000", "", "10SNN")


            LP.Titulo = "Informe Facturas Pasadas a SicontaPYME"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(iLinea As Integer)

        Try
            Application.DoEvents()


            If LP.HojasTotales = 0 Then sbCabecera()


            LP.Col(vIAsiento, 0).Detalle = CGrid.Text(iLinea, vCAsiento)
            LP.Col(vIFactura, 0).Detalle = CGrid.Text(iLinea, vCNFactura)
            LP.Col(vImpoAsiento, 0).Detalle = CGrid.Text(iLinea, vCImporteAsiento)
            LP.Col(vImporte, 0).Detalle = CGrid.Text(iLinea, vCImporte)
            LP.Col(vIDife, 0).Detalle = CGrid.Text(iLinea, vCdiferencia)

            LP.ImprimeDetalle(0)



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub

    Private Sub Lectura()
        Dim L1 As String = ""

        vCancela_Impresion = False
        LP.CancelaListado = False

        LP.Pantalla = False
        LP.Apaisado = False

        '=====================================================================================================
        ' Valores para que grabe el fichero log 
        '=====================================================================================================
        'Dim vEvento As New System.Diagnostics.StackTrace()
        'LP.GrabarLog = True
        'LP.ModuloLog = Name
        'LP.ProcedimientoLog = vEvento.GetFrame(1).GetMethod.Name
        'LP.AccionLog = "Conprobación Facturas Pasadas a SicontaPYME"
        'LP.UsuarioLog = vCodOper
        'LP.PathLog = vDirectorio & "\log"
        'LP.PermitirExportar = peF3.Acceso

        sbIniciarValoresLogLOPD(LP, Name, "Comprobación Facturas Pasadas a SicontaPYME", False)
        '=====================================================================================================

        LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

        If LP.CancelaListado = True Then
            LP.FinListado()
            Exit Sub
        End If


        Try

            For i = 1 To Grid.Rows - 1
                If CGrid.Text(i, vCAsiento).ToString.Trim = "" Then Exit For
                sbDetalle(i)
                If vCancela_Impresion = True Then Exit For
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        LP.FinListado()

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5
        peF3.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, 18, False) 'acceso a impresion de clientes
    End Sub

#End Region



End Class
