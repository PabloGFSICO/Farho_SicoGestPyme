Public Class FrmInfVtasClientes

#Region "Declaraciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos
    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================


    '---- Controles para Grid Cliente Articulo ----------------------------------
    Dim aAlfGC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aBtnGC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '----------------------------------------------------------------------------

    '---- Controles para Grid Cliente Proveedor ----------------------------------
    '----------------------------------------------------------------------------
    '================================================

    '================================================
    'Declaraciones para Grid de 'Cliente Articulo'
    '================================================    
    Dim CGridC As New SicoClasesNET2013.clsGrid()
    Dim vCRefC As Integer = 0 'Columna Referencia
    Dim vCDesfC As Integer = 1 'Columna Descripcion
    '================================================

    '==========================================================
    'Indices para las columnas del informe 
    '==========================================================
    Dim vCCli As Integer = 0  'Cliente
    Dim vCImp As Integer = 1  'Importe
    '==========================================================

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL As String = ""

    Dim peImpr As ePermisosEspeciales
    Dim vTotal As Double

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()
        aAlfGC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGC", Me)
        For Each AlfGC As SicontrolesWindowsNET.Texto.SicoText In aAlfGC
            AddHandler AlfGC.SicoText_OnLostFocus, AddressOf Me.aAlfGC_OnLostFocus
            AddHandler AlfGC.Boton_OnClick, AddressOf Me.aAlfGC_Boton_OnClick
            AddHandler AlfGC.SicoText_OnGotFocus, AddressOf Me.aAlfGC_GotFocus
            AddHandler AlfGC.SicoText_KeyDown, AddressOf Me.aAlfGC_KeyDown
        Next


        aBtnGC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGC", Me)
        For Each BtnGC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGC
            AddHandler BtnGC.SICOBoton_OnClick, AddressOf Me.BtnGC_Click
        Next

    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        For Each AlfGC As SicontrolesWindowsNET.Texto.SicoText In aAlfGC
            RemoveHandler AlfGC.SicoText_OnLostFocus, AddressOf Me.aAlfGC_OnLostFocus
            RemoveHandler AlfGC.KeyDown, AddressOf Me.aAlfGC_KeyDown
            RemoveHandler AlfGC.Boton_OnClick, AddressOf Me.aAlfGC_Boton_OnClick
            RemoveHandler AlfGC.SicoText_OnGotFocus, AddressOf Me.aAlfGC_GotFocus
            RemoveHandler AlfGC.SicoText_KeyDown, AddressOf Me.aAlfGC_KeyDown
        Next

        For Each BtnGC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGC
            RemoveHandler BtnGC.SICOBoton_OnClick, AddressOf Me.BtnGC_Click
        Next
    End Sub

#End Region


#Region "Alf"

    Private Sub me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
                sbPone_Blancos()
        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice


                Case 0 'Zona

                    vIdxTablaBusca = iZon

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

                Case 1 'Familia

                    vIdxTablaBusca = iFam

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



            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice


            Case 0 'Zona
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text <> "*" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnZona.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnZona.Text = "(* = Todas las Zonas)"
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                Else
                    pnZona.Text = "(* = Todas las Zonas)"
                End If

            Case 1 'Familia
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text <> "*" Then
                    'aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    PnFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        PnFamilia.Text = "(* = Todas las Familias)"
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                Else
                    PnFamilia.Text = "(* = Todas las Familias)"
                End If




        End Select

    End Sub


#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Impresora
                    LP.Pantalla = False

                Case 1 'Pantalla                
                    LP.Pantalla = True

                Case 2 'Fin
                    Me.Close()
                    Exit Sub
            End Select

            sbLectura()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Fecha"

    Private Sub Me_aFec_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        If vIndice = 0 Then
            If IsDate(aFec(vIndice).Text) = False Then
                aFec(vIndice).Text = "01/" & Now.Month.ToString.PadLeft(2, "0") & "/" & Now.Year
            End If
        End If

    End Sub

#End Region


#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            e.Cancel = LP.EstadoCancelarListado
            If e.Cancel Then Exit Sub
            sbEliminar_Manejadores_Eventos()
            vSQLLectura = Nothing
            sbCerrarTablas(Me)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------

            sbConfiguraTitulosGrid()

            sbInicializacionListado(LP)
            LP.MuestraCero = False


            If fnAbrirTablas() = False Then vSalir = True : Exit Sub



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


#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"


    Private Sub aAlfGC_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGC.Index(sender)
        aAlfGC(vIndice).SelectionStart_Texto = 0

        Try
            Select Case vIndice
                Case 0

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGC_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            vIndice = aAlfGC.Index(sender)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGC.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridC.PrimerText Then CGridC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridC.PrimerText Then CGridC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridC.PrimerText Then svC.Value = svC.Maximum

                Case 36 'Inicio
                    If vIndice = CGridC.PrimerText Then svC.Value = 1

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGC_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Referencia
                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGC(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        FocoGC.Focus()
                    Else
                        aAlfGC(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svC.Value = 1

                Case 1 'fin
                    svC.Value = svC.Maximum

                Case 2 'RePag                
                    CGridC.LineaAtras()

                Case 3 'AvPag
                    CGridC.LineaAlante()

                Case 4 'Insert
                    CGridC.BotonInsertarLinea(1)

                Case 5 'Sup
                    CGridC.BotonSuprimirLinea()

                Case 6 'Borrar todas las lineas                                        
                    CGridC.Borra_Grid()
            End Select

            aAlfGC(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGC_Enter(sender As Object, e As System.EventArgs) Handles FocoGC.Enter

        If aAlfGC(0).Text = "" Then aAlfGC(0).Focus() : Exit Sub

        If aAlfGC(0).Text.Trim = "*" Then
            aAlfGC(1).Text = "Todos los Articulos"
        Else


            '=========================================================================================
            'COMPROBAR SI YA ESTA CARGADA LA REFERENCIA
            '=========================================================================================
            For i As Integer = 1 To svC.Maximum
                If CGridC.Text(i, vCRefC).ToString.ToUpper = aAlfGC(0).Text.ToUpper Then
                    If i <> svC.Value Then
                        svC.Value = i
                        MsgBox("La Referencia ya Existe.", MsgBoxStyle.Exclamation)
                        aAlfGC(0).Focus()
                        Exit Sub
                    End If
                End If
            Next
            '=========================================================================================

            aAlfGC(1).Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlfGC(0).Text & "'")
            If lsTablas(iArt).Status = 4 Then
                aAlfGC(0).Text = ""
                aAlfGC(1).Text = ""
                aAlfGC(0).Focus() : Exit Sub
            End If
        End If

        Try
            CGridC.BotonGrabarLinea()


            aAlfGC(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridClienteArticulo_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridC.AfterRowColChange

        Try
            CGridC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridClienteArticulo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridC.Click
        aAlfGC(0).Focus()
    End Sub

    Private Sub SVC_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svC.Scroll
        SVC_ValueChanged(sender, e)
    End Sub

    Private Sub SVC_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svC.ValueChanged
        CGridC.MueveScroll()
    End Sub

#End Region



#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
        aAlf(0).Focus()
        Application.DoEvents()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora
        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(9, 20) = True Then
                    LP.Impresora = vIMPRESORA_Seleccionada
                    LP.Copias = vIMPRESORA_NumCopias
                Else
                    LP.CancelaListado = True
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region



    '========================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Function

#End Region


#Region "Procedimientos"

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGridC.Tabla = GridC
            CGridC.Flechas = svC
            CGridC.Boton = FocoGC
            CGridC.Forma = Me
            CGridC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridC.LabelCont = BotoneraGCA
            CGridC.AparienciaCajasAutomatica = False
            If CfgGriD.CapturaEnGrid = True Then
                CGridC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridC)

            CGridC.CtrlTexto = aAlfGC
            CGridC.PrimerText = 0
            CGridC.NumLineas = 10



            ' Titulos: Cabeceras de la Grid            
            '                      0          1        2      3    4
            CGridC.Titulos = "Referencia|Descripción"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3
            CGridC.NumCar = "1550"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2                     3
            CGridC.Decimales = "0000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridC.Alinear = "00"
            CGridC.AlinearCab = "22"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridC.TipoCampo = "AA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridC.NumCol = 2

            CGridC.Config_Grid()


            lblMsg.Top = BotoneraGCA.Top + BotoneraGCA.Height
            lblMsg.Left = BotoneraGCA.Left


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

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


            LP.MaximoNumeroColumnas = 2
            LP.Columnas(0) = 2



            '---- Cargo los textos ----------------------------

            LP.Col(vCCli, 0).Cabecera = "Cliente"
            LP.Col(vCCli, 0).Caracteres = 70


            LP.Col(vCImp, 0).Cabecera = "Total Venta"
            LP.Col(vCImp, 0).Caracteres = 12
            LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCImp, 0).Decimales = vDecimales.Venta : LP.Col(vCImp, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCImp, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha




            'Segunda cabecera
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Zona....: " & IIf(aAlf(0).Text = "*", pnZona.Text, aAlf(0).Text & " - " & pnZona.Text), "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia....: " & IIf(aAlf(1).Text = "*", PnFamilia.Text, aAlf(1).Text & " - " & PnFamilia.Text), "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "", "08SNN")


            LP.Titulo = " INFORME VENTAS CLIENTES"




            LP.ImprimeCabecera(0)


        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Cursor = Cursors.Default

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vSQLImporteNeto As String = "" ' "ISNULL((Select TotalNeto FROM " & lsTablas(Icab).Tabla_Parseada & " c WHERE c.TipoDoc=d.TipoDoc AND c.Serie=d.Serie AND c.Numero=d.Numero),0)"
        Dim vSQLImporteDto As String = "" ' "ISNULL((Select ImporteDto FROM " & lsTablas(Icab).Tabla_Parseada & " c WHERE c.TipoDoc=d.TipoDoc AND c.Serie=d.Serie AND c.Numero=d.Numero),0)"
        Dim vSqlCliente As String = "(SELECT NombreComercial FROM " & lsTablas(iCli).Tabla_Parseada & " WHERE Codigo=d.Cliente) as Cliente"

        Dim vFiltroFecha As String = ""
        Dim vFiltroZona As String = ""
        Dim vFiltroFamilia As String = ""
        Dim vFiltroArticulos As String = ""

        Dim vOrden As String = ""
        Dim vSQLZona As String = ""

        Try
            Cursor = Cursors.WaitCursor

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            vTotal = 0

            '================================================================================
            ' Valores para que grabe el fichero log
            '================================================================================
            'Dim vEvento As New System.Diagnostics.StackTrace()
            'LP.GrabarLog = True
            'LP.ModuloLog = Name
            'LP.ProcedimientoLog = vEvento.GetFrame(1).GetMethod.Name '"sbLectura"
            'LP.AccionLog = "Consulta recepciones"
            'LP.UsuarioLog = vCodOper
            'LP.PathLog = vDirectorio & "\log"

            sbIniciarValoresLogLOPD(LP, Name, "Informe de facturas por cliente", peImpr.Email)
            '================================================================================



            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = "01/" & Now.Month.ToString.PadLeft(2, "0") & "/" & Now.Year
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------



            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroFecha = "d.Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND d.Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)



            ' Zona
            If aAlf(0).Text <> "*" Then

                vFiltroZona = vFiltroZona & " AND (SELECT Zona FROM " & lsTablas(iCli).Tabla_Parseada & " WHERE Codigo=d.Cliente)='" & aAlf(0).Text & "'"
            End If

            ' Articulos
            vFiltroArticulos = ""

            For i = 1 To GridC.Rows - 1
                If CGridC.Text(i, vCRefC).ToString.Trim = "" Then Exit For
                If CGridC.Text(i, vCRefC).ToString.Trim = "*" Then
                    vFiltroArticulos = ""
                    Exit For
                End If

                If vFiltroArticulos = "" Then
                    vFiltroArticulos = " AND Referencia In ('" & CGridC.Text(i, vCRefC).ToString.Trim & "'"
                Else
                    vFiltroArticulos = vFiltroArticulos & " ,'" & CGridC.Text(i, vCRefC).ToString.Trim & "'"
                End If
            Next

            If vFiltroArticulos.Trim <> "" Then vFiltroArticulos = vFiltroArticulos & ")"


            ' Familia
            If aAlf(1).Text <> "*" And vFiltroArticulos.Trim = "" Then ' Si son todos los articulos tenemos en cuenta la familia

                vFiltroFamilia = vFiltroFamilia & " AND (SELECT Familia FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE Referencia=d.Referencia)='" & aAlf(1).Text & "'"
            End If



            '--------------------------------------------------------------------------------------


            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), Idet)


            '---- Crear SQL para la lectura ---------------------

            vSQL = "SELECT L.Cliente,SUM(L.ImporteA+L.ImporteF) as ImpTot FROM("
            vSQL = vSQL & "SELECT K.Cliente,K.TipoV,iif(K.TipoV='A',sum(k.Importe),0) as ImporteA,iif(K.TipoV='F',sum(k.Importe),0) as ImporteF FROM ("


            ' Todo esto tengo que repetirlo por cada año que se tenga que mirar Metiendolo con UNIONS

            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaDet As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla) & "]"
                Dim vTablaCab As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"

                If fnExisteTabla(vTablaDet) = True Then 'Comprobar si existe la tabla

                    ' Esto lo tengo que definir aqui por culpa de los años
                    vSQLImporteNeto = "ISNULL((Select TotalNeto FROM " & vTablaCab & " c WHERE c.TipoDoc=d.TipoDoc AND c.Serie=d.Serie AND c.Numero=d.Numero),0)"
                    vSQLImporteDto = "ISNULL((Select ImporteDto FROM " & vTablaCab & " c WHERE c.TipoDoc=d.TipoDoc AND c.Serie=d.Serie AND c.Numero=d.Numero),0)"
                    ' *****

                    vSQL = vSQL & "SELECT " & vSqlCliente & ",iif((d.tipodoc='A' OR d.TipoDoc='D' OR d.TipoDoc='R'),'A','F') as TipoV, "

                    vSQL = vSQL & "CASE WHEN d.TipoDoc='A' OR d.TipoDoc='D' OR d.TipoDoc='R' THEN "
                    vSQL = vSQL & "CASE WHEN " & vSQLImporteNeto & "<>0 THEN "
                    vSQL = vSQL & "CASE WHEN " & vSQLImporteDto & "<>0 THEN "
                    vSQL = vSQL & "(TotalLinea- (TotalLinea * " & vSQLImporteDto & ") / " & vSQLImporteNeto & ")*-1 "
                    vSQL = vSQL & "ELSE TotalLinea*-1 END "
                    vSQL = vSQL & "ELSE TotalLinea*-1 END "
                    vSQL = vSQL & "ELSE CASE WHEN " & vSQLImporteNeto & "<>0 THEN "
                    vSQL = vSQL & "CASE WHEN " & vSQLImporteDto & "<>0 THEN "
                    vSQL = vSQL & "(TotalLinea- ((TotalLinea * " & vSQLImporteDto & ") / " & vSQLImporteNeto & ")) "
                    vSQL = vSQL & "ELSE TotalLinea END "
                    vSQL = vSQL & "ELSE TotalLinea END END as Importe"
                    vSQL = vSQL & " FROM " & vTablaDet & " d WHERE d.TipoDoc<>'S' AND " & vFiltroFecha & vFiltroZona & vFiltroFamilia & vFiltroArticulos
                    ' ***********************************

                    If a < Year(aFec(1).Text) Then
                        '---- 'D1-255 -------
                        'vSQL = vSQL & " UNION ALL "
                        vTablaDet = "[" & vCodEmpre & a + 1 & fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla) & "]"
                        If fnExisteTabla(vTablaDet) Then
                            vSQL = vSQL & " UNION ALL "
                        End If
                        '---------------------
                    End If
                End If
            Next

            vSQL = vSQL & ") as K "
            vSQL = vSQL & "GROUP BY K.Cliente,K.TipoV ) as L "
            vSQL = vSQL & "GROUP BY L.Cliente HAVING SUM(L.ImporteA+L.ImporteF)<>0 "
            vSQL = vSQL & "ORDER BY SUM(L.ImporteA)+SUM(L.ImporteF) DESC,L.Cliente"
            '-------------------------------------------------------------------



            Try
                vSQLLectura = lsTablasLocal(iAux1).SeleccionarSQLaDataReader(vSQL)
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        sbDetalle()
                        If vCancela_Impresion = True Then Exit Do
                    Loop

                    If vSQLLectura.HasRows = True And LP.HojasTotales > 0 Then

                        ' Imprimo Total General
                        'sbImprimirTotal(vTotales, "")

                        If LP.HojasTotales > 0 Then
                            '    '---- Total ----
                            LP.Totales.ColumnasTotal = "01"
                            LP.Totales.Detalle = Format(vTotal)
                            LP.Totales.TotTexto = "Total Ventas.:"
                            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                            LP.Totales.Linea = True
                            LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                            LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                            LP.ImprimeTotal(0)
                            '---------------
                        End If

                    End If
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message)
            End Try

            If IsNothing(vSQLLectura) = False Then
                If vSQLLectura.IsClosed = False Then vSQLLectura.Close()
                vSQLLectura = Nothing
            End If
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))

        Cursor = Cursors.Default

    End Sub

    Private Sub sbDetalle()



        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()


            LP.Col(vCCli, 0).Detalle = vSQLLectura("Cliente")
            LP.Col(vCImp, 0).Detalle = vSQLLectura("ImpTot")


            LP.ImprimeDetalle(0)

            vTotal = vTotal + vSQLLectura("ImpTot")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub




    Private Sub sbPone_Blancos()

        For i = 0 To aAlf.Count - 1
            aAlf(i).Text = ""
        Next i

        pnZona.Text = "(* = Todas las Zonas)"
        PnFamilia.Text = "(* = Todas las Familias)"



        For i = 0 To aFec.Count - 1
            aFec(i).Text = ""
        Next


        CGridC.Borra_Grid()

    End Sub





#End Region


End Class