Public Class frmInfABC
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales
    Dim peF2 As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL As String = ""
    Dim vTotEnt, vTotsal As Double
    Dim vCantiStock As Double
    Dim vPrimerStock As Double
    Dim vTituloAlmacen As String
    Dim vStockInicial As Boolean

    Private Structure strMovimientosABC
        Const StockInicial As String = "0"
        Const EntradaCompra As String = "1"
        Const EntradaAjuste As String = "2"
        Const RecepcionPedido As String = "3"
        Const SalidaAjuste As String = "4"
        Const SalidaDevProveedor As String = "5"
        Const EntradaTrasAlmacen As String = "6"
        Const SalidaTrasAlmacen As String = "7"
        Const SalidaVenta As String = "8"
        Const AbonoVenta As String = "9"
        Const EntradaFabricacion As String = "10"
        Const SalidaFabricacion As String = "11"
        Const SalidaRechazoFabricacion As String = "12"
        Const EntradaRechazoFabricacion As String = "13"
        Const SalidaTransformacion As String = "14"
        Const EntradaTransformacion As String = "15"
        Const SalidaReparacion As String = "16" 'piezas utilizadas en reparaciones
        Const EntradaReparacion As String = "17" 'Referencia recepcionada para almacén
        Const EntradaDesecho As String = "18" 'Referencia de escandallo desechado en reparacion
        Const SalidaDeposito As String = "19" 'Salida de mercancia en deposito
        Const EntradaDeposito As String = "20" 'Entrada de mercancia en deposito
    End Structure

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()
        'abtnConsulta = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnConsulta", Me)

        ''Botones Consulta
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    AddHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        'Botones Consulta
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    RemoveHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub

#End Region

#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                aAlf(0).Text = "" : pnDesFamilia.Text = ""
        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'referencia
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                pnDesFamilia.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Focus() : Exit Sub
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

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

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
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

            sbMirarPermisosEspeciales() 'LOPD

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            '---- Cargar almacenes ---------------------------------------------
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        lstAlmacenes.Items.Add(lsTablas(iAlm).Fila("codigo") & " - " & lsTablas(iAlm).Fila("Nombre"), True)
                    End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            '-------------------------------------------------------------------

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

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

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
        aAlf(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 17) = True Then
                    LP.Impresora = vIMPRESORA_Seleccionada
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
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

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
            LP.MaximoNumeroColumnas = 6
            LP.Columnas(0) = 6

            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Fecha"
            LP.Col(0, 0).Caracteres = 10
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(1, 0).Cabecera = "Movimiento"
            LP.Col(1, 0).Caracteres = 35
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(2, 0).Cabecera = "Documento"
            LP.Col(2, 0).Caracteres = 15
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(3, 0).Cabecera = "Entradas"
            LP.Col(3, 0).Caracteres = 10
            LP.Col(3, 0).Decimales = vDecimales.Unidades
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(4, 0).Cabecera = "Salidas"
            LP.Col(4, 0).Caracteres = 10
            LP.Col(4, 0).Decimales = vDecimales.Unidades
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(5, 0).Cabecera = "Stock"
            LP.Col(5, 0).Caracteres = 10
            LP.Col(5, 0).Decimales = vDecimales.Unidades
            LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(5, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Referencia.: " & IIf(aAlf(0).Text.Substring(0, 1) = "*", pnDesFamilia.Text, aAlf(0).Text & " - " & pnDesFamilia.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde......: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta......: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén....: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "HISTORICO DE ARTICULOS (A - B - C)"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            If vStockInicial = True Then
                vStockInicial = False
                LP.Col(0, 0).Detalle = ""
                LP.Col(1, 0).Detalle = "Stock Inicial"
                LP.Col(2, 0).Detalle = ""
                LP.Col(3, 0).Detalle = ""
                LP.Col(4, 0).Detalle = ""
                LP.Col(5, 0).Detalle = vPrimerStock
            Else

                LP.Col(0, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)

                Select Case SDbl(vSQLLectura("Movimiento"))
                    Case SDbl(strMovimientosABC.EntradaCompra) : LP.Col(1, 0).Detalle = "Entrada por Compras"
                    Case SDbl(strMovimientosABC.EntradaAjuste) : LP.Col(1, 0).Detalle = "Entrada por Ajuste"
                    Case SDbl(strMovimientosABC.RecepcionPedido) : LP.Col(1, 0).Detalle = "Recepción de Pedido"
                    Case SDbl(strMovimientosABC.SalidaAjuste) : LP.Col(1, 0).Detalle = "Salida por Ajuste"
                    Case SDbl(strMovimientosABC.SalidaDevProveedor) : LP.Col(1, 0).Detalle = "Salida por Devolución a Proveedor"
                    Case SDbl(strMovimientosABC.EntradaTrasAlmacen) : LP.Col(1, 0).Detalle = "Entrada por Traspaso entre Almacenes"
                    Case SDbl(strMovimientosABC.SalidaTrasAlmacen) : LP.Col(1, 0).Detalle = "Salida por Traspaso entre Almacenes"
                    Case SDbl(strMovimientosABC.SalidaVenta) : LP.Col(1, 0).Detalle = "Salida por Ventas"
                    Case SDbl(strMovimientosABC.AbonoVenta) : LP.Col(1, 0).Detalle = "Abono de Ventas"
                    Case SDbl(strMovimientosABC.EntradaFabricacion) : LP.Col(1, 0).Detalle = "Entrada por Fabricación"
                    Case SDbl(strMovimientosABC.SalidaFabricacion) : LP.Col(1, 0).Detalle = "Salida por Fabricación"
                    Case SDbl(strMovimientosABC.SalidaRechazoFabricacion) : LP.Col(1, 0).Detalle = "Salida por Rechazo en Fabricación"
                    Case SDbl(strMovimientosABC.EntradaRechazoFabricacion) : LP.Col(1, 0).Detalle = "Entrada por Rechazo en Fabricación"
                    Case SDbl(strMovimientosABC.SalidaTransformacion) : LP.Col(1, 0).Detalle = "Salida por Transformación"
                    Case SDbl(strMovimientosABC.EntradaTransformacion) : LP.Col(1, 0).Detalle = "Entrada por Transformación"
                    Case SDbl(strMovimientosABC.SalidaReparacion) : LP.Col(1, 0).Detalle = "Salida por Reparación"
                    Case SDbl(strMovimientosABC.EntradaReparacion) : LP.Col(1, 0).Detalle = "Entrada por Reparación"
                    Case SDbl(strMovimientosABC.EntradaDesecho) : LP.Col(1, 0).Detalle = "Entrada por Desecho en Reparación"
                    Case SDbl(strMovimientosABC.EntradaDeposito) : LP.Col(1, 0).Detalle = "Entrada por Deposito"
                    Case SDbl(strMovimientosABC.SalidaDeposito) : LP.Col(1, 0).Detalle = "Salida por Deposito"
                End Select

                LP.Col(2, 0).Detalle = vSQLLectura("Documento")

                Select Case SDbl(vSQLLectura("Movimiento"))
                    'Case 1, 2, 3, 6, 9, 10, 13,17,18,20
                    Case SDbl(strMovimientosABC.EntradaCompra), SDbl(strMovimientosABC.EntradaAjuste), SDbl(strMovimientosABC.RecepcionPedido), SDbl(strMovimientosABC.EntradaTrasAlmacen), SDbl(strMovimientosABC.AbonoVenta), SDbl(strMovimientosABC.EntradaFabricacion), SDbl(strMovimientosABC.EntradaRechazoFabricacion), SDbl(strMovimientosABC.EntradaTransformacion), SDbl(strMovimientosABC.EntradaReparacion), SDbl(strMovimientosABC.EntradaDesecho), SDbl(strMovimientosABC.EntradaDeposito)
                        LP.Col(3, 0).Detalle = vSQLLectura("Unidades")
                        LP.Col(4, 0).Detalle = ""
                        vTotEnt = vTotEnt + vSQLLectura("Unidades")

                    'Case 4, 5, 7, 8, 11, 12, 16,19
                    Case SDbl(strMovimientosABC.SalidaAjuste), SDbl(strMovimientosABC.SalidaDevProveedor), SDbl(strMovimientosABC.SalidaTrasAlmacen), SDbl(strMovimientosABC.SalidaVenta), SDbl(strMovimientosABC.SalidaFabricacion), SDbl(strMovimientosABC.SalidaRechazoFabricacion), SDbl(strMovimientosABC.SalidaTransformacion), SDbl(strMovimientosABC.SalidaReparacion), SDbl(strMovimientosABC.SalidaDeposito)
                        LP.Col(3, 0).Detalle = ""
                        LP.Col(4, 0).Detalle = vSQLLectura("Unidades")
                        vTotsal = vTotsal + vSQLLectura("Unidades")
                End Select

                LP.Col(5, 0).Detalle = vCantiStock
            End If

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()

        If aAlf(0).Text = "" Then
            aAlf(0).Focus()
            Exit Sub
        End If

        Crea_Intermedio()

        PanelPantalla.Visible = False

        Application.DoEvents()


        Try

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de seguimiento de artículos.", peImpr.Email)
            '=====================================================================================================

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            vTotEnt = 0 : vTotsal = 0 : vCantiStock = 0 : vPrimerStock = 0 : vStockInicial = False

            '=====================================================================================================
            'LEER DATOS
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iABC, Me.Name)

            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " ORDER BY Fecha"

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False

                    Select Case SDbl(vSQLLectura("Movimiento"))
                        'Case 0
                        Case SDbl(strMovimientosABC.StockInicial)
                            vCantiStock = vSQLLectura("Unidades")
                            vPrimerStock = vCantiStock
                            vStockInicial = True

                        'Case 1, 2, 3, 6, 9, 10, 13,17,18,20 'entradas                        
                        Case SDbl(strMovimientosABC.EntradaCompra), SDbl(strMovimientosABC.EntradaAjuste), SDbl(strMovimientosABC.RecepcionPedido), SDbl(strMovimientosABC.EntradaTrasAlmacen), SDbl(strMovimientosABC.AbonoVenta), SDbl(strMovimientosABC.EntradaFabricacion), SDbl(strMovimientosABC.EntradaRechazoFabricacion), SDbl(strMovimientosABC.EntradaTransformacion), SDbl(strMovimientosABC.EntradaReparacion), SDbl(strMovimientosABC.EntradaDesecho), SDbl(strMovimientosABC.EntradaDeposito)
                            vPrimerStock = vCantiStock
                            vCantiStock = vCantiStock + vSQLLectura("Unidades")

                        'Case 4, 5, 7, 8, 11, 12,16,19 'salidas
                        Case SDbl(strMovimientosABC.SalidaAjuste), SDbl(strMovimientosABC.SalidaDevProveedor), SDbl(strMovimientosABC.SalidaTrasAlmacen), SDbl(strMovimientosABC.SalidaVenta), SDbl(strMovimientosABC.SalidaFabricacion), SDbl(strMovimientosABC.SalidaRechazoFabricacion), SDbl(strMovimientosABC.SalidaTransformacion), SDbl(strMovimientosABC.SalidaReparacion), SDbl(strMovimientosABC.SalidaDeposito)
                            vPrimerStock = vCantiStock
                            vCantiStock = vCantiStock - vSQLLectura("Unidades")
                    End Select

                    If vStockInicial = True Or vSQLLectura("Fecha") >= fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) Then
                        sbDetalle()
                    End If

                    If vCancela_Impresion = True Then Exit Do
                Loop

                vSQLLectura.Close()
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
            '=====================================================================================================

            If LP.HojasTotales > 0 Then
                LP.Totales.ColumnasTotal = "03|04"
                LP.Totales.Detalle = Format(vTotEnt) + "|" + Format(vTotsal)
                LP.Totales.ColumnaTexto = 2
                LP.Totales.TotTexto = "Total Periodo..:"
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Crea_Intermedio()

        PanelPantalla.Visible = True
        PanelPantalla.BringToFront()
        PanelPantalla.AutoCentrado = True
        Application.DoEvents()

        Dim vFiltroSQL As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroFecha As String = ""
        Dim vFiltroReferencia As String = ""
        Dim vDesdeAño As Integer
        Dim vHastaAño As Integer
        Dim vTabla As String = ""
        Dim vFiltroAlmacenDeposito As String = ""
        Dim vAlmacenesSelec As New Collection 'almacenes seleccionados



        Try
            fnCrearTablaIntermedia(strIntermedias.tABC)

            ' Leo las Compras
            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------

            'referencia
            vFiltroReferencia = " Referencia='" & aAlf(0).Text & "'"


            '==============================================================================
            'CREAR FILTRO ALMACENES
            '==============================================================================
            vTituloAlmacen = ""
            For i As Short = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    vAlmacenesSelec.Add(lstAlmacenes.Items(i).ToString.Substring(0, 2), lstAlmacenes.Items(i).ToString.Substring(0, 2))

                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = "(almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroAlmacenDeposito = "(AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroAlmacenDeposito = vFiltroAlmacenDeposito & " OR AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If

                    If vTituloAlmacen = "" Then
                        vTituloAlmacen = lstAlmacenes.Items(i).ToString.Substring(5)
                    Else
                        vTituloAlmacen = vTituloAlmacen & ", " & lstAlmacenes.Items(i).ToString.Substring(5)
                    End If
                End If

                '---- cerrar parentensis------------------
                If i = lstAlmacenes.Items.Count - 1 Then
                    vFiltroAlmacen = vFiltroAlmacen & ")"
                    vFiltroAlmacenDeposito = vFiltroAlmacenDeposito & ")"
                End If
                '-----------------------------------------
            Next
            '==============================================================================



            vDesdeAño = fnRight(aFec(0).Text, 4)
            vHastaAño = fnRight(aFec(1).Text, 4)



            '=====================================================================================================
            ' Leo datos 
            ' Leo los articulos para sacar el stock Inicial
            '=====================================================================================================
            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(IArAl).Tabla)


            'Crear SQL para la lectura
            vFiltroSQL = vFiltroReferencia & " AND " & vFiltroAlmacen
            vSQL = "Select isnull(sum(stockinicial),0) as unidades FROM [" & fnComponerNombreTabla(vTabla, vDesdeAño) & "] where " & vFiltroSQL

            fnAbreTablaAux(iAux1, IArAl, Me.Name)
            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = 0
                        'lsTablas(iABC).Fila("Movimiento") = "0"
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.StockInicial
                        lsTablas(iABC).Fila("Documento") = ""
                        lsTablas(iABC).Fila("Unidades") = vSQLLectura("Unidades")
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop

                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Stock inicial] - " & ex.ToString)
            End Try
            '=====================================================================================================



            '=====================================================================================================
            ' Leo las Recepciones de Compras
            '=====================================================================================================
            'referencia
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'"
            vFiltroFecha = "FechaRecep>=" & vDesdeAño & "0101 and FechaRecep<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen

            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(iDRec).Tabla)

            fnAbreTablaAux(iAux1, iDRec, Me.Name)

            For i As Integer = vDesdeAño To vHastaAño  'recorrer los años
                vSQL = "SELECT * FROM  [" & fnComponerNombreTabla(vTabla, i.ToString) & "]  WHERE " & vFiltroSQL & " ORDER BY FechaRecep"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            If vCancela_Impresion = True Then Exit Do
                            ' Grabo los datos
                            lsTablas(iABC).AddNew()
                            lsTablas(iABC).Fila("Fecha") = vSQLLectura("FechaRecep")
                            If vSQLLectura("Tipodocu") = "C" Then
                                Select Case vSQLLectura("Anopedido")
                                    'Case "10" : lsTablas(iABC).Fila("Movimiento") = "1" '   Compra
                                    'Case "20" : lsTablas(iABC).Fila("Movimiento") = "5" '   Devolucion
                                    'Case "30" : lsTablas(iABC).Fila("Movimiento") = "2" '   Entrada Ajuste
                                    'Case "40" : lsTablas(iABC).Fila("Movimiento") = "4" '   Salida Ajuste

                                    Case "10" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaCompra  '   Compra
                                    Case "20" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaDevProveedor  '   Devolucion
                                    Case "30" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaAjuste  '   Entrada Ajuste
                                    Case "40" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaAjuste  '   Salida Ajuste
                                End Select
                            Else
                                'lsTablas(iABC).Fila("Movimiento") = "3"  '   Recepción de Pedido
                                lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.RecepcionPedido  '   Recepción de Pedido
                            End If

                            lsTablas(iABC).Fila("Documento") = vSQLLectura("Numero")
                            lsTablas(iABC).Fila("Unidades") = vSQLLectura("Unidades")
                            lsTablas(iABC).Fila("Almacen") = ""

                            lsTablas(iABC).Insert()

                            If lsTablas(iABC).Status <> 0 Then
                                sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                Exit Sub
                            End If
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Recepciones de compras] - " & ex.ToString)
                End Try
            Next i
            '=====================================================================================================



            '=====================================================================================================
            ' Leo el Detalle de Ventas
            '=====================================================================================================
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "' AND NReparacion=''"
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND (" & vFiltroAlmacen & " or " & vFiltroAlmacenDeposito & ")"

            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla)

            fnAbreTablaAux(iAux1, Idet, Me.Name)

            For i As Integer = vDesdeAño To vHastaAño
                'vSQL = "SELECT * FROM  [" & fnComponerNombreTabla(vTabla, i.ToString) & "]  WHERE Escandallo='false' and " & vFiltroSQL & " ORDER BY Fecha"
                vSQL = "SELECT * FROM  [" & fnComponerNombreTabla(vTabla, i.ToString) & "]  WHERE " & vFiltroSQL & " ORDER BY Fecha"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            If vCancela_Impresion = True Then Exit Do

                            '---- Grabo las SALIDAS por ventas ----------------------
                            Try
                                If vAlmacenesSelec.Contains(vSQLLectura("almacen").ToString) = True Then 'comprobar si el almacen de salida esta en los seleccionados
                                    lsTablas(iABC).AddNew()
                                    lsTablas(iABC).Fila("Fecha") = vSQLLectura("Fecha")

                                    Select Case vSQLLectura("TipoDoc")
                                        Case "B", "C", "F", "E", "T" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaVenta  '   Venta

                                        Case "A", "D", "R" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.AbonoVenta            '   Abono

                                        Case "S" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaDeposito  'Deposito
                                    End Select

                                    lsTablas(iABC).Fila("Documento") = vSQLLectura("Tipodoc") & "-" & vSQLLectura("Serie") & "/" & vSQLLectura("Numero")
                                    lsTablas(iABC).Fila("Unidades") = vSQLLectura("Unidades")
                                    lsTablas(iABC).Fila("Almacen") = ""
                                    lsTablas(iABC).Insert()

                                    If lsTablas(iABC).Status <> 0 Then
                                        sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                        Exit Sub
                                    End If
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Salidas por ventas] - " & ex.ToString)
                            End Try
                            '---------------------------------------------------------

                            '---- Grabo las ENTRADAS a almacen Deposito ----------------------
                            Try
                                If vSQLLectura("AlmacenDeposito").ToString.Length > 0 Then 'D1-210
                                    If vSQLLectura("TipoDoc") = "S" And vAlmacenesSelec.Contains(vSQLLectura("AlmacenDeposito")) = True Then 'comprobar si el almacen de deposito esta en los seleccionados
                                        lsTablas(iABC).AddNew()
                                        lsTablas(iABC).Fila("Fecha") = vSQLLectura("Fecha")
                                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaDeposito   'Deposito
                                        lsTablas(iABC).Fila("Documento") = vSQLLectura("Tipodoc") & "-" & vSQLLectura("Serie") & "/" & vSQLLectura("Numero")
                                        lsTablas(iABC).Fila("Unidades") = vSQLLectura("Unidades")
                                        lsTablas(iABC).Fila("Almacen") = ""
                                        lsTablas(iABC).Insert()

                                        If lsTablas(iABC).Status <> 0 Then
                                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                            Exit Sub
                                        End If
                                    End If
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Entradas por deposito] - " & ex.ToString)
                            End Try
                            '--------------------------------------------------------
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Detalle ventas] - " & ex.ToString)
                End Try
            Next i
            '=====================================================================================================



            '=====================================================================================================
            ' Leo la venta del Escandallo
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iEVta, Me.Name)

            vFiltroReferencia = "RefEscandallo='" & aAlf(0).Text & "'"
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            vFiltroSQL = vFiltroFecha & " and " & vFiltroReferencia & " and " & vFiltroAlmacen

            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(iEVta).Tabla)

            For i As Integer = vDesdeAño To vHastaAño

                vSQL = "SELECT * FROM  [" & fnComponerNombreTabla(vTabla, i.ToString) & "]  WHERE " & vFiltroSQL & " ORDER BY Fecha"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            If vCancela_Impresion = True Then Exit Do
                            ' Grabo los datos
                            lsTablas(iABC).AddNew()
                            lsTablas(iABC).Fila("Fecha") = vSQLLectura("Fecha")

                            Select Case vSQLLectura("TipoDoc")
                                'Case "B", "C", "F", "E", "T" : lsTablas(iABC).Fila("Movimiento") = "8" '   Venta
                                Case "B", "C", "F", "E", "T" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaVenta '   Venta
                                'Case "A", "D", "R" : lsTablas(iABC).Fila("Movimiento") = "9"           '   Abono
                                Case "A", "D", "R" : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.AbonoVenta            '   Abono
                            End Select

                            lsTablas(iABC).Fila("Documento") = vSQLLectura("Tipodoc") & "-" & vSQLLectura("Serie") & "/" & vSQLLectura("Numero")
                            lsTablas(iABC).Fila("Unidades") = vSQLLectura("UnidadesDesc")
                            lsTablas(iABC).Fila("Almacen") = ""

                            lsTablas(iABC).Insert()

                            If lsTablas(iABC).Status <> 0 Then
                                sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                Exit Sub
                            End If
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Venta escandallo] - " & ex.ToString)
                End Try
            Next i
            '=====================================================================================================



            '=====================================================================================================
            ' Leo Traspasos entre almacenes
            '(salidas)
            '=====================================================================================================
            Dim vFiltroOrigen As String = vFiltroAlmacen.Replace("almacen=", "origen=")

            fnAbreTablaAux(iAux1, iTAl, Me.Name)

            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'"
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroOrigen

            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(iAux1).Tabla)

            For i As Integer = vDesdeAño To vHastaAño

                vSQL = "SELECT * FROM  [" & fnComponerNombreTabla(vTabla, i.ToString) & "]  WHERE " & vFiltroSQL & " ORDER BY Fecha"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            If vCancela_Impresion = True Then Exit Do

                            lsTablas(iABC).AddNew()
                            lsTablas(iABC).Fila("Fecha") = vSQLLectura("Fecha")
                            lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaTrasAlmacen  'salida traspaso almacen
                            lsTablas(iABC).Fila("Documento") = vSQLLectura("Numero")
                            lsTablas(iABC).Fila("Unidades") = vSQLLectura("Unidades")
                            lsTablas(iABC).Fila("Almacen") = ""
                            lsTablas(iABC).Insert()

                            If lsTablas(iABC).Status <> 0 Then
                                sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                Exit Sub
                            End If
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Traspaso entre almacenes (salidas)] - " & ex.ToString)
                End Try
            Next i
            '=====================================================================================================



            '=====================================================================================================
            ' Leo Traspasos entre almacenes
            '(entradas)
            '=====================================================================================================
            Dim vFiltroDestino As String = vFiltroAlmacen.Replace("almacen=", "destino=")

            fnAbreTablaAux(iAux1, iTAl, Me.Name)

            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'"
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroDestino

            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(iAux1).Tabla)

            For i As Integer = vDesdeAño To vHastaAño

                vSQL = "SELECT * FROM  [" & fnComponerNombreTabla(vTabla, i.ToString) & "]  WHERE " & vFiltroSQL & " ORDER BY Fecha"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            If vCancela_Impresion = True Then Exit Do

                            '---- Grabo ENTRADA del traspaso ------------------------------
                            lsTablas(iABC).AddNew()
                            lsTablas(iABC).Fila("Fecha") = vSQLLectura("Fecha")
                            'lsTablas(iABC).Fila("Movimiento") = "6" 'entrada traspaso almacen
                            lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaTrasAlmacen  'entrada traspaso almacen
                            lsTablas(iABC).Fila("Documento") = vSQLLectura("Numero")
                            lsTablas(iABC).Fila("Unidades") = vSQLLectura("Unidades")
                            lsTablas(iABC).Fila("Almacen") = ""
                            lsTablas(iABC).Insert()

                            If lsTablas(iABC).Status <> 0 Then
                                sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                Exit Sub
                            End If
                            '---------------------------------------------------------------
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Traspaso entre almacenes (Entradas)] - " & ex.ToString)
                End Try
            Next i
            '=====================================================================================================



            '=====================================================================================================
            'LEER MOVIMIENTOS DE FABRICACION
            '(ENTRADAS / SALIDAS)
            '=====================================================================================================            
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'" 'referencia            
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen

            vTabla = fnQuitarEmpresaAñoTabla(lsTablas(iMFab).Tabla)

            fnAbreTablaAux(iAux1, iMFab, Me.Name)

            For i As Short = vDesdeAño To vHastaAño  'recorrer los años
                vSQL = "SELECT * FROM [" & fnComponerNombreTabla(vTabla, i.ToString) & "] WHERE " & vFiltroSQL & " ORDER BY Fecha"

                Try
                    lsTablas(iAux1).Lector_Cargar(vSQL)

                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            If vCancela_Impresion = True Then Exit Do

                            ' Grabo los datos
                            lsTablas(iABC).AddNew()
                            lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("Fecha")
                            Select Case SDbl(lsTablas(iAux1).Lector("TipoMov"))
                                Case eTiposMoviminetosFabricacion.Entrada : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaFabricacion  'Entrada por fabricación
                                Case eTiposMoviminetosFabricacion.Salida : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaFabricacion  'Salida por fabricación
                                Case eTiposMoviminetosFabricacion.Salida_Rechazo : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaRechazoFabricacion  'Salida por rechazo en fabricación
                                Case eTiposMoviminetosFabricacion.Entrada_Rechazo : lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaRechazoFabricacion  'Entrada por rechazo en fabricación
                            End Select

                            lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("NumeroOF")
                            lsTablas(iABC).Fila("Unidades") = lsTablas(iAux1).Lector("Cantidad")
                            lsTablas(iABC).Fila("Almacen") = ""

                            lsTablas(iABC).Insert()

                            If lsTablas(iABC).Status <> 0 Then
                                sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                Exit Sub
                            End If
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Movimientos fabricacion] - " & ex.ToString)
                End Try

                lsTablas(iAux1).Lector_Cerrar()
            Next i
            '=====================================================================================================



            '=====================================================================================================
            'LEER MOVIMIENTOS DE TRANSFORMACION
            '(SALIDAS)
            '=====================================================================================================            
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'" 'referencia            
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen

            fnAbreTablaAux(iAux1, iCabTrans, Me.Name)

            vSQL = "SELECT * FROM " & lsTablas(iCabTrans).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha,hORA"

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("Fecha")
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaTransformacion  'Salida por transformacion
                        lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("NumeroTrans")
                        lsTablas(iABC).Fila("Unidades") = lsTablas(iAux1).Lector("Cantidad")
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Movimientos salida transformacion] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================



            '=====================================================================================================
            'LEER MOVIMIENTOS DE TRANSFORMACION
            '(ENTRADAS)
            '=====================================================================================================                        
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "RefNueva='" & aAlf(0).Text & "'" 'referencia            
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen

            fnAbreTablaAux(iAux1, IDetTrans, Me.Name)

            vSQL = "SELECT * FROM " & lsTablas(IDetTrans).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha,Hora"

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("Fecha")
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaTransformacion   'entrada por transformacion
                        lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("NumeroTrans")
                        lsTablas(iABC).Fila("Unidades") = lsTablas(iAux1).Lector("CantNueva")
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Movimientos entradas transformacion] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================



            '=====================================================================================================
            'DEVOLUCIONES A PROVEEDOR            
            '=====================================================================================================                        
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'" 'referencia            

            '---- Filtrar solo las ordenes de fabricacion ----------
            '(Se ignorar las reparaciones, porque en reparaciones no hay entrada de stock)
            Dim vIgnorar_Reparaciones As String = " AND (SUBSTRING([NumeroOF],1,1)='" & strTiposOF.Cliente & "' or SUBSTRING([NumeroOF],1,1)='" & strTiposOF.Stock & "' OR NumeroOF='MANUAL' OR CHARINDEX('-',NumeroOF)=0)"
            '-------------------------------------------------------

            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & vIgnorar_Reparaciones & " AND " & vFiltroAlmacen

            fnAbreTablaAux(iAux1, iDevPro, Me.Name)

            vSQL = "SELECT * FROM " & lsTablas(iDevPro).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha,Hora"

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("Fecha")
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaDevProveedor    'SALIDA POR DEVOLUCION A PROVEEDOR
                        lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("NumeroDev")
                        lsTablas(iABC).Fila("Unidades") = lsTablas(iAux1).Lector("Cantidad")
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Movimientos salida devolucion a proveedor] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================



            '=====================================================================================================
            'SALIDAS POR REPARACION
            '=====================================================================================================                        
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'" 'referencia            
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen

            fnAbreTablaAux(iAux1, iMRep, Me.Name)

            vSQL = "SELECT Fecha,Numero_Reparacion,Cantidad FROM " & lsTablas(iMRep).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha"

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("Fecha")
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.SalidaReparacion     'SALIDA POR REPARACION (Piezas utilizadas)
                        lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("Numero_Reparacion")
                        lsTablas(iABC).Fila("Unidades") = lsTablas(iAux1).Lector("cantidad")
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Movimientos salida por reparacion] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================



            '=====================================================================================================
            'ENTRADAS POR REPARACION
            '(Referencias recepcionadas con reparacion Estado=eEstadoReparaciones.EnviadoAlmacen)
            '=====================================================================================================                        
            vFiltroFecha = "FechaFin>=" & vDesdeAño & "0101 and FechaFin<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'" 'referencia            
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen & " AND Estado='" & eEstadoReparaciones.EnviadoAlmacen & "'"

            fnAbreTablaAux(iAux1, iRep, Me.Name)

            vSQL = "SELECT FechaFin,Numero_Reparacion FROM " & lsTablas(iRep).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY FechaFin,HoraFin"

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("FechaFin")
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaReparacion      'ENTRADA POR REPARACION (Referencia recepcionada)
                        lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("Numero_Reparacion")
                        lsTablas(iABC).Fila("Unidades") = "1"
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Movimientos entrada por reparacion] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================



            '=====================================================================================================
            'ENTRADAS POR DESECHOS DE REPARACION
            '(Componentes de escandallos desechados en reparaciones)
            '=====================================================================================================                        
            vFiltroFecha = "Fecha>=" & vDesdeAño & "0101 and Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) 'FECHAS
            vFiltroReferencia = "Referencia='" & aAlf(0).Text & "'" 'referencia            
            vFiltroSQL = vFiltroFecha & " AND " & vFiltroReferencia & " AND " & vFiltroAlmacen & " AND TipoMov='" & eEstadoReparaciones.EnviadoAlmacen & "'"

            fnAbreTablaAux(iAux1, iMDes, Me.Name)

            vSQL = "SELECT Fecha,Numero_Reparacion,cantidad FROM " & lsTablas(iMDes).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha,id"

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vCancela_Impresion = True Then Exit Do

                        ' Grabo los datos
                        lsTablas(iABC).AddNew()
                        lsTablas(iABC).Fila("Fecha") = lsTablas(iAux1).Lector("Fecha")
                        lsTablas(iABC).Fila("Movimiento") = strMovimientosABC.EntradaDesecho       'ENTRADA POR DESECHO DE UN ESCANDALLO DESDE REPARACIONES
                        lsTablas(iABC).Fila("Documento") = lsTablas(iAux1).Lector("Numero_Reparacion")
                        lsTablas(iABC).Fila("Unidades") = lsTablas(iAux1).Lector("cantidad")
                        lsTablas(iABC).Fila("Almacen") = ""
                        lsTablas(iABC).Insert()

                        If lsTablas(iABC).Status <> 0 Then
                            sbERRORES(lsTablas(iABC), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Movimientos entrada por desecho en reparacion] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub PanelPantalla_Boton_OnClick(sender As Object, e As System.EventArgs)
        vCancela_Impresion = True
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 18, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 17)

    End Sub

#End Region

End Class