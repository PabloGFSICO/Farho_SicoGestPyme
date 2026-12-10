Public Class frmInfPedidosCli
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 15
    Dim vAMenu As Short = 2
    Dim peF2Cli As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales
    '-------------------------------

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim vValorSit As New ComboBox

    '---- Indices para las columnas del informe -------------
    Dim vCFec As Short = 0 'fecha pedido
    Dim vCNum As Short = 1 'numero pedido
    Dim vCFPrev As Short = 2 'Fecha Prevista entrega
    Dim vCFUlt As Short = 3 'Fecha Última entrega
    Dim vCCli As Short = 4 'Cliente
    Dim vCSit As Short = 5 'situacion
    Dim vCTot As Short = 6 'Total pedido
    '--------------------------------------------------------

    Dim vProveedor As String = ""
    Dim vPedidosPro As Short = 0 'Total pedidos proveedor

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

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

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
                        aFec(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Leave(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Leave

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Cliente
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedor.Text = "( ***** = Todos los Clientes )"
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesProveedor.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Text = "*****"
                        pnDesProveedor.Text = "( ***** = Todos los Clientes )"
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aOpt(1).Enabled = True
                Else
                    aOpt(0).Checked = True
                    aOpt(1).Enabled = False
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

            sbMirarPermisosEspeciales() 'lopd

            vSalir = False

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

            pnDesProveedor.Text = "( ***** = Todos los Clientes )"

            '---- CARGAR SITUACIONES -------------------------------------------
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("Todas las situaciones") : vValorSit.Items.Add("*")
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Pendiente)) : vValorSit.Items.Add(eEstadoPedidosClientes.Pendiente)
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Servido)) : vValorSit.Items.Add(eEstadoPedidosClientes.Servido)
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Anulado)) : vValorSit.Items.Add(eEstadoPedidosClientes.Anulado)
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Fabricacion)) : vValorSit.Items.Add(eEstadoPedidosClientes.Fabricacion)
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Preparado)) : vValorSit.Items.Add(eEstadoPedidosClientes.Preparado)
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Expedicion)) : vValorSit.Items.Add(eEstadoPedidosClientes.Expedicion)
            aCbo(0).Items.Add(fnTextoEstadoPedidoCliente(eEstadoPedidosClientes.Fabricando)) : vValorSit.Items.Add(eEstadoPedidosClientes.Fabricando)
            aCbo(0).SelectedIndex = 0
            '------------------------------------------------------------------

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
                If fnDialogoSeleccionaImpresora(vNMenu, vAMenu) = True Then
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
            sbOnERROR(Name, ex.Message)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCabecera()

        If aOpt(0).Checked = True Then
            vCFec = 0 'fecha pedido
            vCNum = 1 'numero pedido
            vCFPrev = 2 'Fecha Prevista entrega
            vCFUlt = 3 'Fecha Última entrega
            vCCli = 4 'Cliente
            vCSit = 5 'situacion
            vCTot = 6 'total pedido
        Else
            vCCli = 0 'Cliente
            vCFec = 1 'fecha pedido
            vCNum = 2 'numero pedido
            vCFPrev = 3 'Fecha Prevista entrega
            vCFUlt = 4 'Fecha Última entrega
            vCSit = 5 'situacion
            vCTot = 6 'total pedido
        End If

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
            LP.MaximoNumeroColumnas = 7
            LP.Columnas(0) = 7

            '---- Cargo los textos ----------------------------
            LP.Col(vCFec, 0).Cabecera = "Fecha"
            LP.Col(vCFec, 0).Caracteres = 10
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCNum, 0).Cabecera = "Nº Pedido"
            LP.Col(vCNum, 0).Caracteres = 16
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFPrev, 0).Cabecera = "Prevista"
            LP.Col(vCFPrev, 0).Caracteres = 10
            LP.Col(vCFPrev, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFPrev, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFPrev, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFUlt, 0).Cabecera = "Última"
            LP.Col(vCFUlt, 0).Caracteres = 10
            LP.Col(vCFUlt, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFUlt, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFUlt, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            If aAlf(0).Text.Substring(0, 1) = "*" Then
                LP.Col(vCCli, 0).Cabecera = "Cliente"
                LP.Col(vCCli, 0).Caracteres = 45
            Else
                LP.Col(vCCli, 0).Cabecera = ""
                LP.Col(vCCli, 0).Caracteres = 0
            End If

            If vValorSit.Items(aCbo(0).SelectedIndex).ToString = "*" Then
                LP.Col(vCSit, 0).Cabecera = "Situación"
                LP.Col(vCSit, 0).Caracteres = 15
            Else
                LP.Col(vCSit, 0).Cabecera = ""
                LP.Col(vCSit, 0).Caracteres = 0
            End If

            If aChk(0).Checked = True Then
                LP.Col(vCTot, 0).Cabecera = "Total Pedido"
                LP.Col(vCTot, 0).Caracteres = 12
                LP.Col(vCTot, 0).Decimales = 2
                LP.Col(vCTot, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCTot, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCTot, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            Else
                LP.Col(vCTot, 0).Cabecera = ""
                LP.Col(vCTot, 0).Caracteres = 0
            End If
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Fechas Entrega", vCFPrev.ToString.PadLeft(2, "0") & vCFUlt.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente....: " & IIf(aAlf(0).Text.Contains("*") = True, pnDesProveedor.Text, aAlf(0).Text & " - " & pnDesProveedor.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Situación..: " & aCbo(0).Text, "0000000000", "Consolas", "08SNN")

            If aOpt(1).Checked = True Then
                LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Orden......: Cliente, Fecha, Nº Pedido", "0000000000", "Consolas", "08SNN")
            Else
                LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Orden......: Fecha, Nº Pedido", "0000000000", "Consolas", "08SNN")
            End If

            LP.Titulo = "INFORME DE PEDIDOS DE CLIENTES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFec, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("Fecha"), SentidoFecha.F_Leer)
            LP.Col(vCNum, 0).Detalle = lsTablas(iAux1).Lector("año") & "-" & lsTablas(iAux1).Lector("Serie") & "/" & lsTablas(iAux1).Lector("Numero")
            LP.Col(vCFPrev, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("FechaEntrega"), SentidoFecha.F_Leer)
            LP.Col(vCFUlt, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("FechaUltEntrega"), SentidoFecha.F_Leer)

            If aAlf(0).Text.Substring(0, 1) = "*" Then
                If aOpt(1).Checked = True Then 'ordenado por Cliente
                    LP.Col(vCCli, 0).Detalle = ""
                    '---- Controlar cambio de Cliente -------------------------------------
                    If vProveedor <> lsTablas(iAux1).Lector("Cliente") Then
                        If vProveedor <> "" Then sbImprimirTotalProveedor() 'Total cliente
                        vProveedor = lsTablas(iAux1).Lector("Cliente")
                        LP.Col(vCCli, 0).Detalle = lsTablas(iAux1).Lector("Cliente") & " - " & lsTablas(iAux1).Lector("NombreCli")
                    End If
                    '------------------------------------------------------------------------
                Else
                    LP.Col(vCCli, 0).Detalle = lsTablas(iAux1).Lector("Cliente") & " - " & lsTablas(iAux1).Lector("NombreCli")
                End If
            Else
                LP.Col(vCCli, 0).Detalle = ""
            End If

            '---- SITUACION --------------------------------------------------------------------------------
            If vValorSit.Items(aCbo(0).SelectedIndex).ToString = "*" Then
                LP.Col(vCSit, 0).Detalle = fnTextoEstadoPedidoCliente(lsTablas(iAux1).Lector("Situacion"))

                Select Case lsTablas(iAux1).Lector("Situacion")
                    Case eEstadoPedidosClientes.Pendiente
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.Black.ToArgb

                    Case eEstadoPedidosClientes.Servido
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.Green.ToArgb

                    Case eEstadoPedidosClientes.Anulado
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.Red.ToArgb

                    Case eEstadoPedidosClientes.Fabricacion
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.FromArgb(255, 128, 0).ToArgb   'naranja

                    Case eEstadoPedidosClientes.Preparado
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.Blue.ToArgb

                    Case eEstadoPedidosClientes.Expedicion
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.FromArgb(0, 192, 192).ToArgb'AZUL CLARO

                    Case eEstadoPedidosClientes.Fabricando
                        LP.Col(vCSit, 0).ForeColorDetalle = Color.FromArgb(192, 192, 0).ToArgb 'AMARILLO
                End Select
            Else
                LP.Col(vCSit, 0).Detalle = ""
            End If
            '-------------------------------------------------------------------------------------------------

            LP.Col(vCTot, 0).Detalle = ""
            If aChk(0).Checked = True Then
                LP.Col(vCTot, 0).Detalle = lsTablas(iAux1).Lector("TotalPedido")
            End If

            vPedidosPro = vPedidosPro + 1

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""
        Dim vOrden As String = ""
        'Dim vSQLNombreCliente As String = "isnull((select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=c.cliente),'') as NombreCliente"

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False

            If aAlf(0).Text.Contains("*") = False Or vValorSit.Items(aCbo(0).SelectedIndex).ToString <> "*" Then
                LP.Apaisado = False
            Else
                LP.Apaisado = True
            End If

            vProveedor = ""
            vPedidosPro = 0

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de Pedidos de Clientes", peImpr.Email)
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
            vFiltroSQL = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            'Cliente
            If aAlf(0).Text <> "*****" Then
                vFiltroSQL = vFiltroSQL & " AND Cliente='" & aAlf(0).Text & "'"
            End If

            'Situación
            If vValorSit.Items(aCbo(0).SelectedIndex).ToString <> "*" Then
                vFiltroSQL = vFiltroSQL & " and Situacion='" & vValorSit.Items(aCbo(0).SelectedIndex) & "'"
            End If
            '--------------------------------------------------------------------------------------



            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iCPCli, Me.Name)

            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaCab As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iCPCli).Tabla) & "]"
                Dim vTablaDet As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iDPCli).Tabla) & "]"
                Dim vSQLTotalPedido As String = "(select sum(totallinea + ((TotalLinea*piva)/100) + ((TotalLinea*prec)/100))  from " & vTablaDet & " where numero=c.numero And serie=c.serie And año=c.año) as TotalPedido"

                If fnExisteTabla(vTablaCab) = True Then
                    '---- Crear SQL para la lectura ---------------------
                    vSQL = "SELECT *," & vSQLTotalPedido & " FROM " & vTablaCab & " c WHERE " & vFiltroSQL

                    If aOpt(0).Checked = True Then
                        vSQL = vSQL & " ORDER BY Fecha,Serie,Numero"
                    Else
                        vSQL = vSQL & " ORDER BY Cliente,Fecha,Serie,Numero"
                    End If
                    '----------------------------------------------------            

                    Try

                        lsTablas(iAux1).Lector_Cargar(vSQL)

                        If IsNothing(lsTablas(iAux1).Lector) = False Then
                            Do Until lsTablas(iAux1).Lector.Read = False
                                sbDetalle()
                                If vCancela_Impresion = True Then Exit Do
                            Loop

                            If LP.HojasTotales > 0 Then
                                sbImprimirTotalProveedor()
                            End If
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message)
                    End Try
                End If
            Next
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

    Private Sub sbImprimirTotalProveedor()

        Try

            LP.Totales.ColumnasTotal = vCFPrev.ToString.PadLeft(2, "0")

            LP.Totales.Detalle = vPedidosPro

            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha

            If aOpt(1).Checked = True Then
                LP.Totales.TotTexto = "Total Pedidos Cliente: "
                LP.Totales.Linea = False
                LP.ImprimeLineaEnBlanco()
                LP.ImprimeTotal(0)
                LP.ImprimeLinea()
            Else
                LP.Totales.TotTexto = "Total Pedidos: "
                LP.Totales.Linea = True
                LP.ImprimeTotal(0)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        vPedidosPro = 0

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5
        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 26, False)

        ' Pongo el Acceso del Cliente
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

#End Region



End Class