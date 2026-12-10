Public Class frmInfVentas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    '---- COLUMNAS INFORMES ------------------    
    Dim vCCli As Short = 0 'cliente
    Dim vCNFac As Short = 1 'nº factura
    Dim vCRef As Short = 2 'referencia
    Dim vCDes As Short = 3 'Descripcion
    Dim vCUni As Short = 4 'unidades
    Dim vCTArt As Short = 5 'total articulo
    Dim vCRAE As Short = 6 'total reciclaje
    '-----------------------------------------

    Dim vCodVendedor As String = ""
    Dim vNomVendedor As String = ""
    Dim vCodCliente As String = ""
    Dim vNomCliente As String = ""

    Structure strTotalVendedor
        Dim Unidades As Double
        Dim Articulo As Double
        Dim Reciclaje As Double
        Dim Portes As Double
    End Structure
    Dim vTotalVendedor As strTotalVendedor

    Structure strTotalCliente
        Dim Unidades As Double
        Dim Articulo As Double
        Dim Reciclaje As Double
        Dim Portes As Double
    End Structure
    Dim vTotalCliente As strTotalCliente

    Structure strTotalGeneral
        Dim Articulo As Double
        Dim Reciclaje As Double
        Dim Portes As Double
    End Structure
    Dim vTotalGeneral As strTotalGeneral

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
                Case 0 'vendedor
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 1 'zona
                    vIdxTablaBusca = iZon

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(2).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 2 'zona
                    vIdxTablaBusca = iZon

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(3).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 3 'cliente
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
                        aAlf(4).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 4 'referencia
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
                        sbLeerArticulo()
                        aAlf(vIndice).Focus()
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
            Case 0 'vendedor
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text.Contains("*") = True Then
                    pnDesVendedor.Text = "(* - Todos)"
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesVendedor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

            Case 1 'zona 1
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text.Contains("*") = True Then
                    pnDesZona1.Text = "(* - Todas)"
                    aAlf(2).Text = ""
                    aAlf(2).Visible = False
                    pnDesZona2.Text = ""
                    pnDesZona2.Visible = False
                    Label6.Visible = False
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesZona1.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If

                    aAlf(2).Visible = True
                    pnDesZona2.Visible = True
                    Label6.Visible = True
                End If

            Case 2 'zona 2
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text.Contains("*") = True Then
                    pnDesZona2.Text = "(* - Todas)"
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesZona2.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

            Case 3 'cliente
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text.Contains("*") = True Then
                    pnDesCliente.Text = "(* - Todos)"
                    aChk(0).Visible = True
                Else
                    aChk(0).Visible = False
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

            Case 4 'referencia
                sbLeerArticulo()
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

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date
            aAlf(0).Text = "*"
            pnDesVendedor.Text = "(* - Todos)"
            aAlf(1).Text = "*"
            pnDesZona1.Text = "(* - Todas)"
            aAlf(2).Text = ""
            pnDesZona2.Text = ""
            aAlf(3).Text = "*"
            pnDesCliente.Text = "(* - Todos)"
            aAlf(4).Text = "*"
            pnDesReferencia.Text = "(* - Todas)"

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
                If fnDialogoSeleccionaImpresora(4, 3) = True Then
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
            LP.MaximoNumeroColumnas = 7
            LP.Columnas(0) = 7

            If aChk(0).Checked = True Then 'cliente
                LP.Col(vCCli, 0).Cabecera = "Cliente"
                LP.Col(vCCli, 0).Caracteres = 40
                LP.Col(vCCli, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(vCCli, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(vCCli, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda
            Else
                LP.Col(vCCli, 0).Cabecera = ""
                LP.Col(vCCli, 0).Caracteres = 0
            End If

            If aChk(1).Checked = True Then 'nº factura
                LP.Col(vCNFac, 0).Cabecera = "Nº Factura"
                LP.Col(vCNFac, 0).Caracteres = 12
                LP.Col(vCNFac, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(vCNFac, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(vCNFac, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda
            Else
                LP.Col(vCNFac, 0).Cabecera = ""
                LP.Col(vCNFac, 0).Caracteres = 0
            End If

            If aAlf(4).Text.Contains("*") = True Then
                LP.Col(vCRef, 0).Cabecera = "Referencia"
                LP.Col(vCRef, 0).Caracteres = 15
                LP.Col(vCRef, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(vCRef, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(vCRef, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(vCDes, 0).Cabecera = "Descripción"
                LP.Col(vCDes, 0).Caracteres = 45
                LP.Col(vCDes, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(vCDes, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(vCDes, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda
            Else
                LP.Col(vCRef, 0).Cabecera = ""
                LP.Col(vCRef, 0).Caracteres = 0

                LP.Col(vCDes, 0).Cabecera = ""
                LP.Col(vCDes, 0).Caracteres = 0
            End If

            LP.Col(vCUni, 0).Cabecera = "Cantidad"
            LP.Col(vCUni, 0).Caracteres = 8
            LP.Col(vCUni, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUni, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCUni, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCUni, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCTArt, 0).Cabecera = "T.Articulo"
            LP.Col(vCTArt, 0).Caracteres = 8
            LP.Col(vCTArt, 0).Decimales = vDecimales.Venta
            LP.Col(vCTArt, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCTArt, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCTArt, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCRAE, 0).Cabecera = "RAE"
            LP.Col(vCRAE, 0).Caracteres = 6
            LP.Col(vCRAE, 0).Decimales = vDecimales.Venta
            LP.Col(vCRAE, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCRAE, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCRAE, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Vendedor...: " & pnDesVendedor.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Zona.......: " & pnDesZona1.Text, "0000000000", "Consolas", "08SNN")

            Dim vIdx As Short = 4
            If aAlf(2).Text <> "" Then
                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Zona.......: " & pnDesZona2.Text, "0000000000", "Consolas", "08SNN")
                Idx = Idx + 1
            End If

            LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente....: " & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Referencia.: " & pnDesReferencia.Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME FACTURACION POR VENDEDOR"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(pLector As SqlClient.SqlDataReader)
        Dim vInicio As Boolean = False

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then
                vInicio = True
                sbCabecera()
            End If

            '---- CLIENTE ----------------------------------------
            LP.Col(vCCli, 0).Detalle = ""

            If aChk(0).Checked = True Then
                If vCodCliente <> pLector("cliente") Then
                    If vInicio = False Then
                        sbTotalCliente() 'TOTAL cliente
                    End If

                    vTotalCliente.Unidades = 0
                    vTotalCliente.Articulo = 0
                    vTotalCliente.Reciclaje = 0
                    vTotalCliente.Portes = 0

                    vCodCliente = pLector("cliente")
                    vNomCliente = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & vCodCliente & "'")

                    LP.Col(vCCli, 0).Detalle = vCodCliente & " - " & vNomCliente
                Else
                    LP.Col(vCCli, 0).Detalle = ""
                End If
            End If
            '------------------------------------------------------

            '---- Nº FACTURA ----------------------------------------
            LP.Col(vCNFac, 0).Detalle = ""

            If aChk(1).Checked = True Then
                LP.Col(vCNFac, 0).Detalle = pLector("Factura") & "-" & pLector("serieFac") & "/" & pLector("NFactura").ToString.PadLeft(6, "0")
            End If
            '------------------------------------------------------

            '---- vendedor ----------------------------------------
            If aAlf(0).Text.Contains("*") = True Then
                If vCodVendedor <> pLector("VendedorCli") Then
                    If vInicio = False Then
                        sbTotalVendedor() 'TOTAL VENDEDOR 
                    End If

                    vTotalVendedor.Unidades = 0
                    vTotalVendedor.Articulo = 0
                    vTotalVendedor.Reciclaje = 0
                    vTotalVendedor.Portes = 0

                    vCodVendedor = pLector("VendedorCli")
                    vNomVendedor = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "codigo='" & vCodVendedor & "'")

                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, vCodVendedor & " - " & vNomVendedor, "0000000000", "", "12SNN", 0, True)
                End If
            End If
            '------------------------------------------------------



            '---- referencia --------------------------------------
            LP.Col(vCRef, 0).Detalle = ""
            LP.Col(vCDes, 0).Detalle = ""

            If aAlf(4).Text.Contains("*") = True Then
                LP.Col(vCRef, 0).Detalle = pLector("Referencia")
                LP.Col(vCDes, 0).Detalle = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & pLector("Referencia") & "'")
            End If
            '-----------------------------------------------------

            LP.Col(vCUni, 0).Detalle = pLector("SumaUnidades")
            LP.Col(vCTArt, 0).Detalle = pLector("SumaArticulo")
            LP.Col(vCRAE, 0).Detalle = pLector("SumaReciclaje")

            If pLector("referencia").ToString.ToUpper <> "PORTES" Then
                '----TOTAL VENDEDOR ------------------------------------------------------------
                With vTotalVendedor
                    If pLector("factura") = "A" Then
                        .Unidades = .Unidades - pLector("SumaUnidades")
                        .Articulo = .Articulo - pLector("SumaArticulo")
                        .Reciclaje = .Reciclaje - pLector("SumaReciclaje")
                    Else
                        .Unidades = .Unidades + pLector("SumaUnidades")
                        .Articulo = .Articulo + pLector("SumaArticulo")
                        .Reciclaje = .Reciclaje + pLector("SumaReciclaje")
                    End If
                End With
                '-------------------------------------------------------------------------------

                '---- TOTAL CLIENTE ------------------------------------------------------------
                With vTotalCliente
                    If pLector("factura") = "A" Then
                        .Unidades = .Unidades - pLector("SumaUnidades")
                        .Articulo = .Articulo - pLector("SumaArticulo")
                        .Reciclaje = .Reciclaje - pLector("SumaReciclaje")
                    Else
                        .Unidades = .Unidades + pLector("SumaUnidades")
                        .Articulo = .Articulo + pLector("SumaArticulo")
                        .Reciclaje = .Reciclaje + pLector("SumaReciclaje")
                    End If
                End With
                '-------------------------------------------------------------------------------

                If pLector("factura") = "A" Then
                    vTotalGeneral.Articulo = vTotalGeneral.Articulo - pLector("SumaArticulo")
                    vTotalGeneral.Reciclaje = vTotalGeneral.Reciclaje - pLector("SumaReciclaje")
                Else
                    vTotalGeneral.Articulo = vTotalGeneral.Articulo + pLector("SumaArticulo")
                    vTotalGeneral.Reciclaje = vTotalGeneral.Reciclaje + pLector("SumaReciclaje")
                End If
            Else
                If pLector("factura") = "A" Then
                    vTotalVendedor.Portes = vTotalVendedor.Portes - pLector("SumaArticulo")
                    vTotalCliente.Portes = vTotalCliente.Portes - pLector("SumaArticulo")
                    vTotalGeneral.Portes = vTotalGeneral.Portes - pLector("SumaArticulo")
                Else
                    vTotalVendedor.Portes = vTotalVendedor.Portes + pLector("SumaArticulo")
                    vTotalCliente.Portes = vTotalCliente.Portes + pLector("SumaArticulo")
                    vTotalGeneral.Portes = vTotalGeneral.Portes + pLector("SumaArticulo")
                End If
            End If

            'LP.Col(vCDes, 0).ForeColorDetalle = Color.Black.ToArgb

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        'Dim vFiltro As String = "c.tipodoc=d.tipodoc and c.serie=d.serie and c.numero=d.numero and c.Facturado='S' and d.NReparacion=''" 'D2-248
        Dim vFiltro As String = "c.tipodoc=d.tipodoc and c.serie=d.serie and c.numero=d.numero and c.Facturado='S'" 'D2-248
        Dim vFiltroZona As String = ""
        Dim vSQLZonaCliente As String = "isnull((select zona from " & lsTablas(iCli).Tabla_Parseada & " where codigo=d.cliente),'')"

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = True

            vCodVendedor = ""
            vNomVendedor = ""
            vTotalVendedor.Unidades = 0
            vTotalVendedor.Articulo = 0
            vTotalVendedor.Reciclaje = 0
            vTotalVendedor.Portes = 0

            vCodCliente = ""
            vNomCliente = ""
            vTotalCliente.Unidades = 0
            vTotalCliente.Articulo = 0
            vTotalCliente.Reciclaje = 0
            vTotalCliente.Portes = 0

            vTotalGeneral.Articulo = 0
            vTotalGeneral.Reciclaje = 0
            vTotalGeneral.Portes = 0

            'Tot1 = 0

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe facturación por vendedor", peImpr.Email)
            '================================================================================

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



            '=====================================================================================================
            'Crear el filtro 
            '=====================================================================================================
            'Fecha
            vFiltro = vFiltro & " AND c.FechaFactura>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And c.FechaFactura<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            '---- Vendedor --------------
            If aAlf(0).Text = "" Then
                aAlf(0).Text = "*"
                pnDesVendedor.Text = "(* - Todos)"
            End If

            If aAlf(0).Text.Contains("*") = False Then
                vFiltro = vFiltro & " AND c.VendedorCli='" & aAlf(0).Text & "'"
            End If
            '------------------------------

            '---- zona --------------------
            If aAlf(1).Text = "" Then
                aAlf(1).Text = "*"
                pnDesZona1.Text = "(* - Todas)"
            End If

            vFiltroZona = ""
            If aAlf(1).Text.Contains("*") = False Then
                vFiltroZona = " AND (" & vSQLZonaCliente & "='" & aAlf(1).Text & "'"
                If aAlf(2).Text <> "" Then
                    vFiltroZona = vFiltroZona & " OR " & vSQLZonaCliente & "='" & aAlf(2).Text & "'"
                End If
                vFiltroZona = vFiltroZona & ")"
            End If
            vFiltro = vFiltro & vFiltroZona
            '------------------------------

            '---- cliente -----------------------------
            If aAlf(3).Text = "" Then
                aAlf(3).Text = "*"
                pnDesCliente.Text = "(* - Todos)"
            End If

            If aAlf(3).Text.Contains("*") = False Then
                vFiltro = vFiltro & " AND d.cliente='" & aAlf(3).Text & "'"
            End If
            '-------------------------------------------

            '---- referencia ---------------------------
            If aAlf(4).Text = "" Then
                aAlf(4).Text = "*"
                pnDesReferencia.Text = "(* - Todas)"
            End If

            If aAlf(4).Text.Contains("*") = False Then
                vFiltro = vFiltro & " AND d.referencia='" & aAlf(4).Text & "'"
            End If
            '-------------------------------------------
            '=====================================================================================================



            '=====================================================================================================
            ' Leer datos 
            'Crear SQL para la lectura
            '=====================================================================================================
            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), Idet)

            '---- Campos opcionales ----------------
            Dim vCamposOpc As String = ""

            '---- D1-218 --------------------------------
            'If aChk(0).Checked = True Then 'cliente
            '    vCamposOpc = vCamposOpc & ",c.cliente"
            'End If

            'If aChk(1).Checked = True Then 'Nº factura
            '    vCamposOpc = vCamposOpc & ",c.Factura,c.serieFac,c.NFactura"
            'End If

            vCamposOpc = ",c.cliente,c.Factura,c.serieFac,c.NFactura"
            '--------------------------------------- 'D1-218

            'If aChk(0).Checked = True Then
            '    vSQL = "SELECT c.VendedorCli, c.cliente, d.referencia, Sum(d.Unidades) as SumaUnidades, Sum(d.TotalLinea) as SumaArticulo, Sum(d.Impo_Recicla) as SumaReciclaje FROM " & lsTablas(Idet).Tabla_Parseada & " d, " & lsTablas(Icab).Tabla_Parseada & " c WHERE " & vFiltro & " GROUP BY c.VendedorCli,c.cliente,d.Referencia ORDER BY c.VendedorCli, c.Cliente"
            'Else
            '    vSQL = "SELECT c.VendedorCli,d.referencia, Sum(d.Unidades) as SumaUnidades, Sum(TotalLinea) as SumaArticulo, Sum(Impo_Recicla) as SumaReciclaje FROM " & lsTablas(Idet).Tabla_Parseada & " d, " & lsTablas(Icab).Tabla_Parseada & " c WHERE " & vFiltro & " GROUP BY c.VendedorCli,d.Referencia ORDER BY c.VendedorCli"
            'End If

            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaCab As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"
                Dim vTablaDet As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla) & "]"

                If fnExisteTabla(vTablaDet) = True Then 'Comprobar si existe la tabla
                    vSQL = "SELECT c.VendedorCli, d.referencia, Sum(d.Unidades) as SumaUnidades, Sum(TotalLinea) as SumaArticulo, Sum(Impo_Recicla) as SumaReciclaje" & vCamposOpc & " FROM " & vTablaDet & " d, " & vTablaCab & " c WHERE " & vFiltro & " GROUP BY c.VendedorCli" & vCamposOpc & ", d.Referencia ORDER BY c.VendedorCli" & vCamposOpc

                    Try
                        lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                        If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                            Do Until lsTablasLocal(iAux1).Lector.Read = False
                                sbDetalle(lsTablasLocal(iAux1).Lector)
                                If vCancela_Impresion = True Then Exit Do
                            Loop

                            If LP.HojasTotales > 0 Then sbTotalVendedor() 'TOTAL VENDEDOR 
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, ex.ToString)
                    End Try

                    lsTablasLocal(iAux1).Lector_Cerrar()
                End If
            Next
            '=====================================================================================================



            If LP.HojasTotales > 0 Then
                '---- Total (Articulo, reciclaje ----
                LP.Totales.ColumnasTotal = vCTArt.ToString.PadLeft(2, "0") & "|" & vCRAE.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = Format(vTotalGeneral.Articulo, "#,##0.00") & "|" & Format(vTotalGeneral.Reciclaje, "#,##0.00")
                LP.Totales.ColumnaTexto = vCDes
                LP.Totales.TotTexto = "Total Articulos = "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                '------------------------------------

                '---- Total portes ----
                LP.Totales.ColumnasTotal = vCTArt.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = Format(vTotalGeneral.Portes, "#,##0.00")
                LP.Totales.ColumnaTexto = vCDes
                LP.Totales.TotTexto = "Total Portes = "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                '-----------------------------------
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))

    End Sub

    Private Sub sbLeerArticulo()

        Try

            If aAlf(4).Text = "" Then aAlf(4).Text = "*"

            If aAlf(4).Text.Contains("*") = True Then
                pnDesReferencia.Text = "(* - Todas)"
            Else
                pnDesReferencia.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(4).Text & "'")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbTotalVendedor()

        Try

            If aChk(0).Checked = True Then
                If vTotalCliente.Articulo + vTotalCliente.Reciclaje + vTotalCliente.Portes <> 0 Then
                    sbTotalCliente() 'tocal cliente
                End If
            End If

            If aAlf(0).Text.Contains("*") = True Then
                '---- Total (articulo, reciclaje) ----
                LP.Totales.ColumnasTotal = vCTArt.ToString.PadLeft(2, "0") & "|" & vCRAE.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = Format(vTotalVendedor.Articulo, "#,##0.00") & "|" & Format(vTotalVendedor.Reciclaje, "#,##0.00")
                LP.Totales.ColumnaTexto = vCDes
                LP.Totales.TotTexto = "Total Articulo (" & vCodVendedor & " - " & vNomVendedor & ") = "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                'LP.ImprimeLineaEnBlanco()
                '-----------------------------------

                '---- Total portes ----
                LP.Totales.ColumnasTotal = vCTArt.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = Format(vTotalVendedor.Portes, "#,##0.00")
                LP.Totales.ColumnaTexto = vCDes
                LP.Totales.TotTexto = "Total Portes (" & vCodVendedor & " - " & vNomVendedor & ") = "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                LP.ImprimeLineaEnBlanco()
                '-----------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbTotalCliente()

        Try

            '---- Total (articulo, reciclaje) ----
            LP.Totales.ColumnasTotal = vCTArt.ToString.PadLeft(2, "0") & "|" & vCRAE.ToString.PadLeft(2, "0")
            LP.Totales.Detalle = Format(vTotalCliente.Articulo, "#,##0.00") & "|" & Format(vTotalCliente.Reciclaje, "#,##0.00")
            LP.Totales.ColumnaTexto = vCDes
            LP.Totales.TotTexto = "Total Articulo (" & vCodCliente & " - " & vNomCliente & ") = "
            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
            LP.Totales.Linea = False
            LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
            LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
            LP.ImprimeTotal(0)
            'LP.ImprimeLineaEnBlanco()
            '--------------------------------------

            '---- Total portes ----
            LP.Totales.ColumnasTotal = vCTArt.ToString.PadLeft(2, "0")
            LP.Totales.Detalle = Format(vTotalCliente.Portes, "#,##0.00")
            LP.Totales.ColumnaTexto = vCDes
            LP.Totales.TotTexto = "Total Portes (" & vCodCliente & " - " & vNomCliente & ") = "
            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
            LP.Totales.Linea = False
            LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
            LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
            LP.ImprimeTotal(0)
            LP.ImprimeLineaEnBlanco()
            '-----------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 29, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 5, 14)

    End Sub


#End Region



End Class