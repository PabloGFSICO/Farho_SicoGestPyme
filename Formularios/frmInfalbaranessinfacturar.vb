Public Class frmInfalbaranessinfacturar
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Cli As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQLLectura1 As SqlClient.SqlDataReader

    Dim Tot1 As Double
    Dim ImpoAlba As Double
    Dim ImpoCliente As Double
    Dim IPlba As Double
    Dim IPabo As Double
    Dim L1 As String
    Dim L2 As String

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
                Case 0 'cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli
                    vFiltroBusca = "obsoleto='false'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aChk(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 1 'vendedor
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(0).Focus()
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
            Case 0 'cliente
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text = "*****" Then
                    pnDesCliente.Text = "( ***** = Todos los Clientes )"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    aAlf(vIndice).Text = "*****"
                    pnDesCliente.Text = "( ***** = Todos los Clientes )"
                    aAlf(vIndice).Focus() : Exit Sub
                End If

            Case 1 'Vendedor
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "**"
                If aAlf(vIndice).Text = "**" Then
                    Desvende.Text = "( ** = Todos los Vendedores )"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                Desvende.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iVen).Status = 4 Then
                    aAlf(vIndice).Text = "**"
                    Desvende.Text = "( ** = Todos los Vendedores )"
                    aAlf(vIndice).Focus() : Exit Sub
                End If


        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'cliente
                If aAlf(vIndice).Text = "" Then pnDesCliente.Text = "( ***** = Todos los Clientes )"
            Case 1 'Vendedores
                If aAlf(vIndice).Text = "" Then Desvende.Text = "( ** = Todos los Vendedores )"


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

            vSalir = False

            sbMirarPermisosEspeciales() 'lopd

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

            pnDesCliente.Text = "( ***** = Todos los Clientes )"
            Desvende.Text = "( ** = Todos los Vendedores )"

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
        aFec(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(4, 2) = True Then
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
            LP.MaximoNumeroColumnas = 5
            LP.Columnas(0) = 5

            If aChk(0).Checked = False Then
                LP.Col(0, 0).Cabecera = "Cliente"
                LP.Col(1, 0).Cabecera = "Forma de Pago"
                LP.Col(2, 0).Cabecera = "Imp.Ventas"
                LP.Col(3, 0).Cabecera = "Imp.Abonos"
                LP.Col(4, 0).Cabecera = "Importe+Iva"

                LP.Col(0, 0).Caracteres = 50
                LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(0, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(1, 0).Caracteres = 25
                LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(2, 0).Caracteres = 12
                LP.Col(2, 0).Decimales = 2
                LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(3, 0).Caracteres = 12
                LP.Col(3, 0).Decimales = 2
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(4, 0).Caracteres = 12
                LP.Col(4, 0).Decimales = 2
                LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            Else
                LP.Col(0, 0).Cabecera = "Cliente"
                LP.Col(1, 0).Cabecera = "Documento"
                LP.Col(2, 0).Cabecera = "Fecha"
                LP.Col(3, 0).Cabecera = "Forma de Pago"
                LP.Col(4, 0).Cabecera = "Importe+Iva"

                LP.Col(0, 0).Caracteres = 40
                LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(0, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(1, 0).Caracteres = 12
                LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(2, 0).Caracteres = 10
                LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

                LP.Col(3, 0).Caracteres = 20
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(4, 0).Caracteres = 10
                LP.Col(4, 0).Decimales = 2
                LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            End If


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            If aAlf(1).Text = "**" Then
                LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Vendedor...: " & Desvende.Text, "0000000000", "Consolas", "08SNN")
            Else
                LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Vendedor...: " & aAlf(1).Text & " - " & Desvende.Text, "0000000000", "Consolas", "08SNN")
            End If
            If aAlf(0).Text = "*****" Then
                LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente....: " & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")
            Else
                LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente....: " & aAlf(0).Text & " - " & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")
            End If

            LP.Titulo = "INFORME ALBARANES SIN FACTURAR"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            If aChk(0).Checked = True Then
                If L1 = "" Then L1 = vSQLLectura("Cliente")
                If L1 <> vSQLLectura("Cliente") Then
                    L1 = vSQLLectura("Cliente")
                    LP.Totales.ColumnasTotal = "04"
                    LP.Totales.Detalle = Format(ImpoCliente)
                    LP.Totales.TotTexto = "Total Cliente..:"
                    LP.Totales.ColumnaTexto = 3
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                    'LP.Totales.Linea = True
                    LP.Totales.Linea = False
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                    LP.ImprimeLinea()
                    ImpoCliente = 0
                End If
            End If


            If aChk(0).Checked = False Then
                If vSQLLectura("Cliente") = "99999" Then
                    LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-Clientes Varios"
                Else
                    If vSQLLectura("Nombre").ToString.Trim <> "" Then
                        LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("Nombre")
                    Else
                        LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & vSQLLectura("Cliente") & "'")
                    End If
                End If
                'LP.Col(1, 0).Detalle = vSQLLectura("FPago") & " - " & fnLeft(lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vSQLLectura("Fpago") & "'"), 25)
                LP.Col(1, 0).Detalle = fnLeft(lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vSQLLectura("Fpago") & "'"), 25)
                LP.Col(2, 0).Detalle = vSQLLectura("Ventas")
                LP.Col(3, 0).Detalle = vSQLLectura("Abonos")
                LP.Col(4, 0).Detalle = vSQLLectura("Ventas") - vSQLLectura("Abonos")
                ImpoAlba = vSQLLectura("Ventas") - vSQLLectura("Abonos")
            Else
                If L2 = "" Then
                    L2 = vSQLLectura("Cliente") & "-" & vSQLLectura("Nombre")
                    If vSQLLectura("Cliente") = "99999" Then
                        LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-Clientes Varios"
                    Else
                        If vSQLLectura("Nombre").ToString.Trim <> "" Then
                            LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("Nombre")
                        Else
                            LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & vSQLLectura("Cliente") & "'")
                        End If
                    End If

                    'LP.Col(3, 0).Detalle = vSQLLectura("FPago") & " - " & fnLeft(lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vSQLLectura("Fpago") & "'"), 20)
                    LP.Col(3, 0).Detalle = fnLeft(lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vSQLLectura("Fpago") & "'"), 20)
                ElseIf L2 <> vSQLLectura("Cliente") & "-" & vSQLLectura("Nombre") Then
                    L2 = vSQLLectura("Cliente")
                    If vSQLLectura("Nombre").ToString.Trim <> "" Then
                        LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("Nombre")
                    Else
                        LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & vSQLLectura("Cliente") & "'")
                    End If
                    'LP.Col(3, 0).Detalle = vSQLLectura("FPago") & " - " & fnLeft(lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vSQLLectura("Fpago") & "'"), 20)
                    LP.Col(3, 0).Detalle = fnLeft(lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vSQLLectura("Fpago") & "'"), 20)
                Else
                    LP.Col(0, 0).Detalle = ""
                    LP.Col(3, 0).Detalle = ""
                End If
                LP.Col(1, 0).Detalle = vSQLLectura("TipoDoc") & "-" & vSQLLectura("Serie") & "/" & vSQLLectura("Numero")
                LP.Col(2, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)
                ImpoAlba = vSQLLectura("Liquido")
                If vSQLLectura("TipoDoc") = "A" Then ImpoAlba = ImpoAlba * -1
                LP.Col(4, 0).Detalle = ImpoAlba
                ImpoCliente = ImpoCliente + ImpoAlba
            End If

            Tot1 = Tot1 + ImpoAlba

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""
        Dim vFiltroVentas As String = ""
        Dim vFiltroAbonos As String = ""
        Dim vFiltroFecha As String = ""
        Dim vFiltroCliente As String = ""
        Dim vSQLSeriesFacturables As String = "(select serie from " & lsTablas(iNDocE).Tabla_Parseada & " where NOFacturarAlbaranes='false')"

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de albaranes sin facturar", peImpr.Email)
            '=====================================================================================================



            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            Tot1 = 0
            ImpoCliente = 0
            L1 = "" : L2 = ""

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------



            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroSQL = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " AND serie IN " & vSQLSeriesFacturables

            'Cliente
            If aAlf(0).Text <> "*****" Then
                vFiltroSQL = vFiltroSQL & " AND Cliente='" & aAlf(0).Text & "'"
            End If

            If aAlf(1).Text <> "**" Then
                vFiltroSQL = vFiltroSQL & " AND Vendedor='" & aAlf(1).Text & "'"
            End If

            vFiltroSQL = vFiltroSQL & " AND Facturado<>'S' and PreFacturado='true'"

            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, Icab, Me.Name)

            'Crear SQL para la lectura

            If aChk(0).Checked = True Then
                vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Cliente,Fecha,Nombre"
            Else
                vFiltroFecha = "Fecha>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "' and serie IN " & vSQLSeriesFacturables

                If aAlf(0).Text <> "*****" Then
                    vFiltroCliente = " AND Cliente='" & aAlf(0).Text & "'"
                End If

                If aAlf(1).Text <> "**" Then
                    vFiltroVentas = "isnull((Select sum(liquido) FROM " & lsTablas(iAux1).Tabla_Parseada & " where facturado<>'S' and PreFacturado='true' and tipodoc<>'a' and cliente=c.cliente and Vendedor=c.Vendedor and fpago=c.Fpago and " & vFiltroFecha & "),0) as Ventas"
                    vFiltroAbonos = "isnull((SELECT sum(liquido) FROM " & lsTablas(iAux1).Tabla_Parseada & " where facturado<>'S' and PreFacturado='true' and tipodoc='a' and cliente=c.cliente  and Vendedor=c.Vendedor and fpago=c.fpago and " & vFiltroFecha & "),0) as Abonos"

                    vFiltroCliente = " AND Vendedor='" & aAlf(1).Text & "'"
                    vFiltroSQL = "SELECT cliente,nombre,fpago,Vendedor, " & vFiltroVentas & "," & vFiltroAbonos & " FROM " & lsTablas(iAux1).Tabla_Parseada & " c where facturado<>'S' and PreFacturado='true' and " & vFiltroFecha & vFiltroCliente & " group by cliente,Nombre,fpago,Vendedor order BY CLIENTE,nombre "
                Else
                    vFiltroVentas = "isnull((Select sum(liquido) FROM " & lsTablas(iAux1).Tabla_Parseada & " where facturado<>'S' and PreFacturado='true' and tipodoc<>'a' and cliente=c.cliente and fpago=c.Fpago and " & vFiltroFecha & "),0) as Ventas"
                    vFiltroAbonos = "isnull((SELECT sum(liquido) FROM " & lsTablas(iAux1).Tabla_Parseada & " where facturado<>'S' and PreFacturado='true' and tipodoc='a' and cliente=c.cliente  and fpago=c.fpago and " & vFiltroFecha & "),0) as Abonos"

                    vFiltroSQL = "SELECT cliente,nombre,fpago, " & vFiltroVentas & "," & vFiltroAbonos & " FROM " & lsTablas(iAux1).Tabla_Parseada & " c where facturado<>'S' and PreFacturado='true' and " & vFiltroFecha & vFiltroCliente & " group by cliente,nombre,fpago order BY CLIENTE,nombre "
                End If

                vSQL = vFiltroSQL
            End If

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        sbDetalle()
                        If vCancela_Impresion = True Then Exit Do
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
                LP.ListadoEnCurso = 1
            End Try

            '=====================================================================================================


            If LP.HojasTotales > 0 Then
                '    '---- Total ----
                If aChk(0).Checked = True Then
                    LP.Totales.ColumnasTotal = "04"
                    LP.Totales.Detalle = Format(ImpoCliente)
                    LP.Totales.TotTexto = "Total Cliente..:"
                    LP.Totales.ColumnaTexto = 3
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                    'LP.Totales.Linea = True
                    LP.Totales.Linea = False
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                    LP.ImprimeLinea()
                    ImpoCliente = 0
                End If

                LP.Totales.ColumnasTotal = "04"
                LP.Totales.Detalle = Format(Tot1)
                LP.Totales.ColumnaTexto = 3
                LP.Totales.TotTexto = "Total Albaranes..:"
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                'LP.Totales.Linea = True
                LP.Totales.Linea = False
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                '---------------
            End If


            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5
        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 28, False)

        ' Pongo el Acceso del Cliente
        fnMira_Acceso(eTipoAcceso.Acceso, 4, 2)
    End Sub

#End Region



End Class