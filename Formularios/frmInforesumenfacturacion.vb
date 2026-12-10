Imports Microsoft.Office.Interop
Public Class frmInforesumenfacturacion
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

    Dim Tot1 As Double
    Dim ImpoAlba As Double
    Dim ImpoCliente As Double
    Dim IPlba As Double
    Dim IPabo As Double
    Dim L1 As String
    Dim L2 As String
    Dim vSQL As String = ""
    Dim vSQL1 As String = ""
    Dim vFiltroSQL As String = ""
    Dim vFiltroFecha As String = ""
    Dim vFiltroFecha1 As String = ""
    Dim vFiltroZona As String = ""
    Dim vFiltroSerie As String = ""
    Dim vSQLZona As String = ""
    Dim vFiltroCliente As String = ""
    Dim vSQLNombre99999 As String = ""
    Dim vSQLRazonSocial99999 As String = ""
    Dim vSQLNIF99999 As String = ""
    Dim vSQLNOmbreCli As String = ""
    Dim vSQLNOmbreRazCli As String = ""
    Dim vSQLNifcli As String = ""
    Dim vSQLDocumentos As String = ""
    Dim fBruto, fDtos, fPortes, fBaseImpo, fImpIva, fImpRec, fReten, fRecicl, fTotal As Double
    Dim aBruto, aDtos, aPortes, aBaseImpo, aImpIva, aImpRec, aReten, aRecicl, aTotal As Double
    Dim Liquido As Double
    Dim Pontotal As Boolean
    Dim vTotalizaFacturas As Boolean
    Dim vTotalizaAbonos As Boolean

    Dim col As Integer = 13 ' empezaremos en el libro de excel a partir de la celda 12

    Dim a As String = "A" + col.ToString + ""
    Dim b As String = "B" + col.ToString + ""
    Dim c As String = "C" + col.ToString + ""
    Dim d As String = "D" + col.ToString + ""
    Dim e As String = "E" + col.ToString + ""
    Dim f As String = "F" + col.ToString + ""
    Dim g As String = "G" + col.ToString + ""
    Dim h As String = "H" + col.ToString + ""
    Dim i As String = "I" + col.ToString + ""
    Dim j As String = "J" + col.ToString + ""
    Dim k As String = "K" + col.ToString + ""
    Dim l As String = "L" + col.ToString + ""
    Dim m As String = "M" + col.ToString + ""
    Dim n As String = "N" + col.ToString + ""
    Dim o As String = "O" + col.ToString + ""
    Dim p As String = "P" + col.ToString + ""

    Dim vNomFichero As String
    Dim oExcel As Object
    Dim oBook As Object
    Dim oSheet As Object
    Dim vColorFondo As Color = Color.Gray
    Dim vColorTexto As Color = Color.White
    Dim IndiMayo As Integer
    Dim IndiTitulos As Integer
    Dim IndiCuentas As Integer
    Dim vCabeceraExcel As Boolean
    Dim vNregistros As Integer
    Dim vCeldaInicio As Integer

    Dim Vexcel As Boolean = False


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
    Private Sub me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Try

            Select Case vIndice
                Case 1
                    pnDesCliente.Text = "( *** = Todas las Zonas )"
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'serie                
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "***" : Exit Sub
                If aAlf(vIndice).Text <> "***" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                End If

            Case 1 'Zona                
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "***" : pnDesCliente.Text = "( *** = Todas las Zonas )" : Exit Sub
                If aAlf(vIndice).Text <> "***" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesCliente.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
                        aAlf(vIndice).Text = "***"
                        pnDesCliente.Text = "( *** = Todas las Zonas )"
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 1 'vendedor
                    vIdxTablaBusca = iZon

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aOpt(0).Focus()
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
                    Vexcel = True
                Case 1 'Impresora
                    LP.Pantalla = False
                    Vexcel = False

                Case 2 'Pantalla                
                    LP.Pantalla = True
                    Vexcel = False

                Case 3 'Fin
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
            pnDesCliente.Text = "( *** = Todas las Zonas )"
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

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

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
                If fnDialogoSeleccionaImpresora(5, 6) = True Then
                    LP.Impresora = vIMPRESORA_Seleccionada
                    LP.Apaisado = True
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
            LP.MaximoNumeroColumnas = 16
            LP.Columnas(0) = 16

            LP.Col(0, 0).Cabecera = "D"
            LP.Col(1, 0).Cabecera = "Numero"
            LP.Col(2, 0).Cabecera = "Fecha"
            LP.Col(3, 0).Cabecera = "N.I.F."
            LP.Col(4, 0).Cabecera = "Cliente"
            LP.Col(5, 0).Cabecera = "Bruto"
            LP.Col(6, 0).Cabecera = "Dtos"
            LP.Col(7, 0).Cabecera = "Portes"
            LP.Col(8, 0).Cabecera = "Reten."
            LP.Col(9, 0).Cabecera = "Recicl."
            LP.Col(10, 0).Cabecera = "Base Impo."
            LP.Col(11, 0).Cabecera = "% Iva"
            LP.Col(12, 0).Cabecera = "Imp.Iva"
            LP.Col(13, 0).Cabecera = "% Rec"
            LP.Col(14, 0).Cabecera = "Imp.Rec"
            LP.Col(15, 0).Cabecera = "Total"

            LP.Col(0, 0).Caracteres = 1
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(0, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(1, 0).Caracteres = 12
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(2, 0).Caracteres = 12
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(3, 0).Caracteres = 14
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(4, 0).Caracteres = 45
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(5, 0).Caracteres = 8
            LP.Col(5, 0).Decimales = vDecimales.Venta
            LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(5, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(6, 0).Caracteres = 8
            LP.Col(6, 0).Decimales = 2
            LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(6, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(7, 0).Caracteres = 9
            LP.Col(7, 0).Decimales = 2
            LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(7, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(7, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(8, 0).Caracteres = 7
            LP.Col(8, 0).Decimales = 2
            LP.Col(8, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(8, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(8, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(9, 0).Caracteres = 7
            LP.Col(9, 0).Decimales = 2
            LP.Col(9, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(9, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(9, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(10, 0).Caracteres = 14
            LP.Col(10, 0).Decimales = vDecimales.Venta
            LP.Col(10, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(10, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(10, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(11, 0).Caracteres = 5
            LP.Col(11, 0).Decimales = 2
            LP.Col(11, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(11, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(11, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(12, 0).Caracteres = 12
            LP.Col(12, 0).Decimales = vDecimales.Venta
            LP.Col(12, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(12, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(12, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(13, 0).Caracteres = 5
            LP.Col(13, 0).Decimales = 2
            LP.Col(13, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(13, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(13, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(14, 0).Caracteres = 12
            LP.Col(14, 0).Decimales = vDecimales.Venta
            LP.Col(14, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(14, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(14, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(15, 0).Caracteres = 14
            LP.Col(15, 0).Decimales = vDecimales.Venta
            LP.Col(15, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(15, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(15, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Serie......: " & IIf(aAlf(0).Text.Contains("*") = True, "Todas", aAlf(0).Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Zona.......: " & IIf(aAlf(1).Text.Contains("*") = True, "Todas", aAlf(1).Text), "0000000000", "Consolas", "08SNN")

            If aChk(0).Checked = True Then
                LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "(Solo clientes con riesgo)", "0000000000", "Consolas", "08SNN")
            End If

            LP.Titulo = "RESUMEN DE FACTURACION"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            '---- FILTRO ZONA -----------------------------
            If aAlf(1).Text.Contains("*") = False Then
                If aAlf(1).Text <> vSQLLectura("ZonaCli") Then Exit Sub
            End If
            '-----------------------------------------------

            If LP.HojasTotales = 0 Then sbCabecera()

            If aOpt(2).Checked = False Then
                If vSQLLectura("TipoDoc") = "A" And vTotalizaFacturas = True Then sbTotaliza_Facturas()
            End If

            LP.Col(0, 0).Detalle = vSQLLectura("TipoDoc")
            LP.Col(1, 0).Detalle = vSQLLectura("Serie") & "-" & vSQLLectura("LetraSerie") & "/" & vSQLLectura("Numero")
            LP.Col(2, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)

            If vSQLLectura("Cliente") = "99999" Or vSQLLectura("CliPlataforma") = True Then
                LP.Col(3, 0).Detalle = vSQLLectura("NIF99999")
                If vSQLLectura("RazonSocial99999") <> "" Then
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("RazonSocial99999")
                Else
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("NombreCli99999")
                End If
            Else
                LP.Col(3, 0).Detalle = vSQLLectura("NIFcli")
                If vSQLLectura("RazonSocialcli") & "" <> "" Then
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("RazonSocialcli")
                Else
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("NomComercialcli")
                End If
            End If

            Pontotal = True

            LP.Col(5, 0).Detalle = vSQLLectura("ImporteNeto")
            LP.Col(6, 0).Detalle = vSQLLectura("ImporteDto")
            LP.Col(7, 0).Detalle = vSQLLectura("ImportePortes")
            LP.Col(8, 0).Detalle = vSQLLectura("ImporteRet")
            LP.Col(9, 0).Detalle = vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")

            If vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3") <> 0 Then
                Liquido = vSQLLectura("ImporteNeto") + vSQLLectura("ImportePortes") - vSQLLectura("ImporteDto") - vSQLLectura("ImporteRet") + vSQLLectura("ImporteIVA1") + vSQLLectura("ImporteRec1") + vSQLLectura("ImporteIVA2") + vSQLLectura("ImporteRec2") + vSQLLectura("ImporteIVA3") + vSQLLectura("ImporteRec3") + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            Else
                Liquido = vSQLLectura("ImporteNeto") + vSQLLectura("ImportePortes") - vSQLLectura("ImporteDto") - vSQLLectura("ImporteRet") + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            End If

            If vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3") <> 0 Then
                If vSQLLectura("Base1") <> 0 Then
                    LP.Col(10, 0).Detalle = vSQLLectura("Base1")
                    LP.Col(11, 0).Detalle = vSQLLectura("IVA1")
                    LP.Col(12, 0).Detalle = vSQLLectura("ImporteIVA1")
                    If vSQLLectura("ImporteRec1") <> 0 Then
                        LP.Col(13, 0).Detalle = vSQLLectura("Rec1")
                        LP.Col(14, 0).Detalle = vSQLLectura("ImporteRec1")
                    Else
                        LP.Col(13, 0).Detalle = ""
                        LP.Col(14, 0).Detalle = ""
                    End If

                    If Pontotal = True Then
                        Pontotal = False
                        If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                        LP.Col(15, 0).Detalle = Liquido
                    End If

                    LP.ImprimeDetalle(0)
                End If


                If vSQLLectura("Base2") <> 0 Then
                    If Pontotal = False Then
                        For j As Integer = 0 To 15 '9
                            LP.Col(j, 0).Detalle = ""
                        Next j
                    End If
                    LP.Col(10, 0).Detalle = vSQLLectura("Base2")
                    LP.Col(11, 0).Detalle = vSQLLectura("IVA2")
                    LP.Col(12, 0).Detalle = vSQLLectura("ImporteIVA2")

                    If vSQLLectura("ImporteRec2") <> 0 Then
                        LP.Col(13, 0).Detalle = vSQLLectura("Rec2")
                        LP.Col(14, 0).Detalle = vSQLLectura("ImporteRec2")
                    Else
                        LP.Col(13, 0).Detalle = ""
                        LP.Col(14, 0).Detalle = ""
                    End If

                    If Pontotal = True Then
                        Pontotal = False
                        If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                        LP.Col(15, 0).Detalle = Liquido
                    End If

                    LP.ImprimeDetalle(0)
                End If

                If vSQLLectura("Base3") <> 0 Then
                    If Pontotal = False Then
                        For j As Integer = 0 To 15 '9
                            LP.Col(j, 0).Detalle = ""
                        Next
                    End If
                    LP.Col(10, 0).Detalle = vSQLLectura("Base3")
                    LP.Col(11, 0).Detalle = vSQLLectura("IVA3")
                    LP.Col(12, 0).Detalle = vSQLLectura("ImporteIVA3")

                    If vSQLLectura("ImporteRec3") <> 0 Then
                        LP.Col(13, 0).Detalle = vSQLLectura("Rec3")
                        LP.Col(14, 0).Detalle = vSQLLectura("ImporteRec3")
                    Else
                        LP.Col(13, 0).Detalle = ""
                        LP.Col(14, 0).Detalle = ""
                    End If

                    If Pontotal = True Then
                        Pontotal = False
                        If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                        LP.Col(15, 0).Detalle = Liquido
                    End If

                    LP.ImprimeDetalle(0)

                End If
            Else
                ' Mod 11/05/2017. Si no tiene iva imprime aqui
                For j As Integer = 10 To 14
                    LP.Col(j, 0).Detalle = ""
                Next j
                LP.Col(15, 0).Detalle = Liquido
                LP.ImprimeDetalle(0)
            End If

            If vSQLLectura("TipoDoc") = "F" Or vSQLLectura("TipoDoc") = "T" Then
                fBruto = fBruto + vSQLLectura("ImporteNeto")
                fDtos = fDtos + vSQLLectura("ImporteDto")
                fPortes = fPortes + vSQLLectura("ImportePortes")
                fBaseImpo = fBaseImpo + vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3")
                fImpIva = fImpIva + vSQLLectura("ImporteIVA1") + vSQLLectura("ImporteIVA2") + vSQLLectura("ImporteIVA3")
                fImpRec = fImpRec + vSQLLectura("ImporteRec1") + vSQLLectura("ImporteRec2") + vSQLLectura("ImporteRec3")
                fReten = fReten + vSQLLectura("ImporteRet")
                fRecicl = fRecicl + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
                fTotal = fTotal + Liquido
            Else
                aBruto = aBruto + vSQLLectura("ImporteNeto")
                aDtos = aDtos + vSQLLectura("ImporteDto")
                aPortes = aPortes + vSQLLectura("ImportePortes")
                aBaseImpo = aBaseImpo + vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3")
                aImpIva = aImpIva + vSQLLectura("ImporteIVA1") + vSQLLectura("ImporteIVA2") + vSQLLectura("ImporteIVA3")
                aImpRec = aImpRec + vSQLLectura("ImporteRec1") + vSQLLectura("ImporteRec2") + vSQLLectura("ImporteRec3")
                aReten = aReten + vSQLLectura("ImporteRet")
                aRecicl = aRecicl + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
                aTotal = aTotal + Liquido * -1
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False

            Tot1 = 0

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe mensual de facturación", peImpr.Email)
            '================================================================================

            If Vexcel = False Then
                LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

                If LP.CancelaListado = True Then
                    LP.FinListado()
                    Exit Sub
                End If

                LP.Apaisado = True

            Else
                oExcel = CreateObject("Excel.Application")
                oBook = oExcel.Workbooks.Add
                vCabeceraExcel = False
            End If

            vNregistros = 0

            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------

            If aAlf(0).Text = "" Then aAlf(0).Text = "***"
            If aAlf(1).Text = "" Then aAlf(1).Text = "***"

            fBruto = 0 : fDtos = 0 : fPortes = 0 : fBaseImpo = 0 : fImpIva = 0 : fImpRec = 0 : fReten = 0 : fRecicl = 0 : fTotal = 0
            aBruto = 0 : aDtos = 0 : aPortes = 0 : aBaseImpo = 0 : aImpIva = 0 : aImpRec = 0 : aReten = 0 : aRecicl = 0 : aTotal = 0
            vTotalizaFacturas = True
            vTotalizaAbonos = True


            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), IResu)
            fnAbreTablaAuxLocal(lsTablasLocal(iAux2), IResu)


            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaResu As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(IResu).Tabla) & "]"
                Dim vTablaCab As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"

                If fnExisteTabla(vTablaResu) = True Then 'Comprobar si existe la tabla
                    'r.Fecha>=20170101 And r.Fecha<=20170131 And (r.tipodoc='F' or r.tipodoc='A')
                    '---- Crear el filtro ----------------------------------------------------------------
                    'Fecha
                    vFiltroFecha = "r.Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And r.Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
                    vFiltroFecha1 = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

                    'Serie
                    vFiltroSerie = ""
                    If aAlf(0).Text.Contains("*") = False Then
                        vFiltroSerie = " And r.Serie='" & aAlf(0).Text & "'"
                    End If

                    vSQLNombre99999 = "isnull((select top 1 nombre from " & vTablaCab & " where factura=r.tipodoc and serieFac=r.serie and nFactura=r.numero),'') as NombreCli99999”
                    vSQLRazonSocial99999 = “isnull((select top 1 RazonSocial from " & vTablaCab & " where factura=r.tipodoc and serieFac=r.serie and nFactura=r.numero),'') as RazonSocial99999”
                    vSQLNIF99999 = "isnull((select top 1 NIF from " & vTablaCab & " where factura=r.tipodoc and serieFac=r.serie and nFactura=r.numero),'') as NIF99999”
                    vSQLZona = "isnull((select ZONA from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As Zonacli”
                    vSQLNOmbreCli = "isnull((Select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As NomComercialcli”
                    vSQLNOmbreRazCli = "isnull((Select RazonSocial from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As RazonSocialcli”
                    vSQLNifcli = "isnull((Select NIF from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As NIFcli”

                    Dim vSQLPlatafaorma As String = "isnull((select Plataforma from " & lsTablas(iCli).Tabla_Parseada & " where codigo=r.cliente),'False') as CliPlataforma"

                    '---- Solo clientes con riesgo -------
                    Dim vSQLCliRiesgo As String = ""
                    If aChk(0).Checked = True Then vSQLCliRiesgo = " AND isnull((select ClienteClasificado from " & lsTablas(iCli).Tabla_Parseada & " where codigo=r.cliente),'N')='S'"
                    '-------------------------------------

                    If aOpt(2).Checked = False Then
                        ' Documentos
                        If aOpt(0).Checked = True Then
                            vSQLDocumentos = "And (r.tipodoc='F' or r.tipodoc='A')"
                        End If

                        If aOpt(1).Checked = True Then
                            vSQLDocumentos = "And (r.tipodoc='T' or r.tipodoc='R')"
                        End If

                        If aOpt(2).Checked = True Then
                            vSQLDocumentos = "And (r.tipodoc='F' or r.tipodoc='A' or r.tipodoc='T' or r.tipodoc='R')"
                        End If

                        vSQL = "Select " & vSQLPlatafaorma & "," & vSQLZona & "," & vSQLNombre99999 & "," & vSQLRazonSocial99999 & "," & vSQLNIF99999 & "," & vSQLNOmbreCli & "," & vSQLNOmbreRazCli & "," & vSQLNifcli & ", * FROM " & vTablaResu & " R where " & vFiltroFecha & vSQLDocumentos & vFiltroSerie & vSQLCliRiesgo & " ORDER BY r.tipodoc desc,r.fecha,r.numero"

                        sBLeer_Datos()

                        If aOpt(2).Checked = False Then
                            If fBruto <> 0 And vTotalizaFacturas = True Then sbTotaliza_Facturas()
                            If aBruto <> 0 And vTotalizaAbonos = True Then sbTotaliza_Abonos()
                        End If

                    Else
                        ' Leo las Facturas
                        vSQLDocumentos = "And (r.tipodoc='F')"
                        vSQL = "Select " & vSQLPlatafaorma & ", " & vSQLZona & "," & vSQLNombre99999 & "," & vSQLRazonSocial99999 & "," & vSQLNIF99999 & "," & vSQLNOmbreCli & "," & vSQLNOmbreRazCli & "," & vSQLNifcli & ", * FROM " & vTablaResu & " R where " & vFiltroFecha & vSQLDocumentos & vFiltroSerie & vSQLCliRiesgo & " order by r.fecha"
                        sBLeer_Datos()

                        ' Leo los Tickets
                        vSQLDocumentos = "And (r.tipodoc='T')"
                        vSQL = "Select " & vSQLPlatafaorma & ", " & vSQLZona & "," & vSQLNombre99999 & "," & vSQLRazonSocial99999 & "," & vSQLNIF99999 & "," & vSQLNOmbreCli & "," & vSQLNOmbreRazCli & "," & vSQLNifcli & ", * FROM " & vTablaResu & " R where " & vFiltroFecha & vSQLDocumentos & vFiltroSerie & vSQLCliRiesgo & " order by r.fecha"
                        sBLeer_Datos()

                        If fBruto <> 0 Then sbTotaliza_Facturas()

                        ' Leo los Abonos
                        vSQLDocumentos = "And (r.tipodoc='A')"
                        vSQL = "Select " & vSQLPlatafaorma & ", " & vSQLZona & "," & vSQLNombre99999 & "," & vSQLRazonSocial99999 & "," & vSQLNIF99999 & "," & vSQLNOmbreCli & "," & vSQLNOmbreRazCli & "," & vSQLNifcli & ", * FROM " & vTablaResu & " R where " & vFiltroFecha & vSQLDocumentos & vFiltroSerie & vSQLCliRiesgo & " order by r.fecha"
                        sBLeer_Datos()

                        ' Leo los abonos de tickets
                        vSQLDocumentos = "And (r.tipodoc='R')"
                        vSQL = "Select " & vSQLPlatafaorma & ", " & vSQLZona & "," & vSQLNombre99999 & "," & vSQLRazonSocial99999 & "," & vSQLNIF99999 & "," & vSQLNOmbreCli & "," & vSQLNOmbreRazCli & "," & vSQLNifcli & ", * FROM " & vTablaResu & " R where " & vFiltroFecha & vSQLDocumentos & vFiltroSerie & vSQLCliRiesgo & " order by r.fecha"
                        sBLeer_Datos()

                        If aBruto <> 0 Then sbTotaliza_Abonos()
                    End If
                End If
            Next
            '=====================================================================================================



            If Vexcel = False Then
                If LP.HojasTotales > 0 Then
                    '    '---- Total ----
                    LP.Totales.ColumnasTotal = "05|06|07|08|09|10|12|14|15"
                    LP.Totales.Detalle = Format(fBruto - aBruto) + "|" + Format(fDtos - aDtos) + "|" + Format(fPortes - aPortes) + "|" + Format(fReten - aReten) + "|" + Format(fRecicl - aRecicl) + "|" + Format(fBaseImpo - aBaseImpo) + "|" + Format(fImpIva - aImpIva) + "|" + Format(fImpRec - aImpRec) + "|" + Format(fTotal - aTotal)
                    LP.Totales.ColumnaTexto = 4
                    LP.Totales.TotTexto = "Total Facturas - Abonos.:"
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                    '---------------
                End If

                LP.FinListado()
            Else
                PanelPantalla.Visible = False

                If vCabeceraExcel = True Then

                    col = col + 1

                    a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString : i = "I" + col.ToString : j = "J" + col.ToString : k = "K" + col.ToString : l = "L" + col.ToString : m = "M" + col.ToString : n = "N" + col.ToString : o = "O" + col.ToString : p = "P" + col.ToString
                    oSheet.Range(a).Value = ""
                    oSheet.Range(b).Value = ""
                    oSheet.Range(c).Value = ""
                    oSheet.Range(d).Value = ""
                    oSheet.Range(e).Value = "Total Facturas - Abonos..:"
                    oSheet.Range(f).Value = fBruto - aBruto
                    oSheet.Range(g).Value = fDtos - aDtos
                    oSheet.Range(h).Value = fPortes - aPortes
                    oSheet.Range(i).Value = fReten - aReten
                    oSheet.Range(j).Value = fRecicl - aRecicl
                    oSheet.Range(k).Value = fBaseImpo - aBaseImpo
                    oSheet.Range(l).Value = ""
                    oSheet.Range(m).Value = fImpIva - aImpIva
                    oSheet.Range(n).Value = ""
                    oSheet.Range(o).Value = fImpRec - aImpRec
                    oSheet.Range(p).Value = fTotal - aTotal

                    With oSheet.Range("A" & vCeldaInicio & ":P" & col)
                        .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter 'Alineación

                        .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea superior del rango
                        .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea inferior del rango
                        .Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea izquierda del rango
                        .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea derecha del rango
                        .Borders(Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Excel.XlLineStyle.xlContinuous 'Lineas horizontales del interior del rango
                        .Borders(Excel.XlBordersIndex.xlInsideVertical).LineStyle = Excel.XlLineStyle.xlContinuous 'Lineas verticales del interior del rango

                    End With

                    With oSheet.Range("A" & vCeldaInicio & ":E" & col)
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                    End With

                    With oSheet.Range("F" & vCeldaInicio & ":P" & col)
                        .numberformat = "#,##0.00"
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                    End With

                    fnDialogoGuardarArchivo("Guardar Como", "Libro de Excel|")

                    vNomFichero = frmMenu.FDSave.FileName

                    If vNomFichero.Trim <> "" Then oBook.SaveAs(vNomFichero)

                    oBook.Close(False)
                    oBook = Nothing
                    oExcel.Quit()
                    oExcel = Nothing
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))
        fnCierraTablaAux(lsTablasLocal(iAux2))

    End Sub


    Sub sBLeer_Datos()
        '=====================================================================================================
        ' Leer datos 
        '=====================================================================================================


        If Vexcel = True Then
            Registroactual.Text = ""
            Totalregistros.Text = lsTablas(iAux2).SeleccionarSQLaDataSet(vSQL).Tables(0).Rows.Count
            vNregistros = 0
        End If


        Try
            vSQLLectura = lsTablasLocal(iAux1).SeleccionarSQLaDataReader(vSQL)
            If IsNothing(vSQLLectura) = False Then
                Do Until vSQLLectura.Read = False
                    If Vexcel = False Then
                        sbDetalle()
                    Else
                        sbDetalle_Excel()
                    End If
                    If vCancela_Impresion = True Then Exit Do
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vSQLLectura) = False Then
            If vSQLLectura.IsClosed = False Then vSQLLectura.Close()
            vSQLLectura = Nothing
        End If

    End Sub

    Sub sbTotaliza_Facturas()
        Try

            If LP.HojasTotales > 0 Then
                '    '---- Total ----
                LP.Totales.ColumnasTotal = "05|06|07|08|09|10|12|14|15"
                LP.Totales.Detalle = Format(fBruto) + "|" + Format(fDtos) + "|" + Format(fPortes) + "|" + Format(fReten) + "|" + Format(fRecicl) + "|" + Format(fBaseImpo) + "|" + Format(fImpIva) + "|" + Format(fImpRec) + "|" + Format(fTotal)
                LP.Totales.ColumnaTexto = 4
                LP.Totales.TotTexto = "Total Facturas.:"
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                '---------------
                LP.NuevaPagina()
            End If
            vTotalizaFacturas = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbTotaliza_Abonos()
        Try
            If LP.HojasTotales > 0 Then
                '    '---- Total ----
                LP.Totales.ColumnasTotal = "05|06|07|08|09|10|12|14|15"
                LP.Totales.Detalle = Format(aBruto) + "|" + Format(aDtos) + "|" + Format(aPortes) + "|" + Format(aReten) + "|" + Format(aRecicl) + "|" + Format(aBaseImpo) + "|" + Format(aImpIva) + "|" + Format(aImpRec) + "|" + Format(aTotal * -1)
                LP.Totales.ColumnaTexto = 4
                LP.Totales.TotTexto = "Total Abonos...:"
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 33, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 5, 6)

    End Sub

#End Region

#Region "Exporta Excel"

    Private Sub PanelPantalla_Boton_OnClick(sender As Object, e As System.EventArgs) Handles PanelPantalla.Boton_OnClick
        vCancela_Impresion = True
    End Sub

    Sub SbCabecera_Excel()


        PanelPantalla.Visible = True

        PanelPantalla.BringToFront()

        PanelPantalla.AutoCentrado = True
        Application.DoEvents()

        Try

            'Agregar datos a las celdas de la primera hoja en el libro nuevo

            oSheet = oBook.Worksheets(1)


            oSheet.Range("A2").Value = vNomEmpre
            oSheet.Range("A2").ColumnWidth = 12
            oSheet.Range("A2:E2").MergeCells = True

            oSheet.Range("O2").Value = "Hoja..:"
            oSheet.Range("O2").ColumnWidth = 12


            oSheet.Range("P2").Value = "1"
            oSheet.Range("P2").ColumnWidth = 12
            oSheet.Range("P2").HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

            oSheet.Range("A3").Value = vRazEmpre
            oSheet.Range("A3").ColumnWidth = 12
            oSheet.Range("A3:E3").MergeCells = True

            oSheet.Range("O3").Value = "Fecha.:"
            oSheet.Range("O3").ColumnWidth = 12

            oSheet.Range("P3").Value = DateTime.Now.ToString("yyyy/MM/dd")
            oSheet.Range("P3").ColumnWidth = 12
            oSheet.Range("P3").HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

            If vPostEmpre.Trim <> "" Then
                oSheet.Range("A4").Value = vPostEmpre & "-" & vPobEmpre
                oSheet.Range("A4").ColumnWidth = 12
                oSheet.Range("A4:E4").MergeCells = True
            Else
                oSheet.Range("A4").Value = vPobEmpre
                oSheet.Range("A4").ColumnWidth = 12
                oSheet.Range("A4:E4").MergeCells = True
            End If

            oSheet.Range("A5").Value = vProvEmpre
            oSheet.Range("A5").ColumnWidth = 12
            oSheet.Range("A5:E5").MergeCells = True

            oSheet.Range("A6").Value = vCIFEmpre
            oSheet.Range("A6").ColumnWidth = 12
            oSheet.Range("A6:E6").MergeCells = True


            oSheet.Range("A8").Value = "RESUMEN DE FACTURACION"
            oSheet.Range("A8").ColumnWidth = 12
            oSheet.Range("A8:P8").MergeCells = True
            oSheet.Range("A8:P8").Font.Bold = True
            oSheet.Range("A8:P8").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("A8:P8").Font.Bold = True
            oSheet.Range("A8:P8").Borders.Color = Color.Black
            oSheet.Range("A8:P8").Interior.Color = vColorFondo
            oSheet.Range("A8:P8").Font.Color = vColorTexto
            oSheet.Range("A8:P8").Font.Size = 18


            oSheet.Range("A10").Value = "Desde Fecha...: " & aFec(0).Text & "  Hasta Fecha...: " & aFec(1).Text
            oSheet.Range("A10").ColumnWidth = 12
            oSheet.Range("A10:E10").MergeCells = True

            col = 12

            oSheet.Range("A" & col).Value = "D"
            oSheet.Range("A" & col).ColumnWidth = 2

            oSheet.Range("B" & col).Value = "Numero"
            oSheet.Range("B" & col).ColumnWidth = 15

            oSheet.Range("C" & col).Value = "Fecha"
            oSheet.Range("C" & col).ColumnWidth = 12

            oSheet.Range("D" & col).Value = "N.I.F."
            oSheet.Range("D" & col).ColumnWidth = 11

            oSheet.Range("E" & col).Value = "Cliente"
            oSheet.Range("E" & col).ColumnWidth = 60

            oSheet.Range("F" & col).Value = "Bruto"
            oSheet.Range("F" & col).ColumnWidth = 15

            oSheet.Range("G" & col).Value = "Dtos"
            oSheet.Range("G" & col).ColumnWidth = 10

            oSheet.Range("H" & col).Value = "Portes"
            oSheet.Range("H" & col).ColumnWidth = 10

            oSheet.Range("I" & col).Value = "Reten."
            oSheet.Range("I" & col).ColumnWidth = 10

            oSheet.Range("J" & col).Value = "Recicl."
            oSheet.Range("J" & col).ColumnWidth = 10

            oSheet.Range("K" & col).Value = "Base. Impo."
            oSheet.Range("K" & col).ColumnWidth = 15

            oSheet.Range("L" & col).Value = "% I.V.A."
            oSheet.Range("L" & col).ColumnWidth = 10

            oSheet.Range("M" & col).Value = "Imp. IVA"
            oSheet.Range("M" & col).ColumnWidth = 10

            oSheet.Range("N" & col).Value = "% Rec."
            oSheet.Range("N" & col).ColumnWidth = 10

            oSheet.Range("O" & col).Value = "Imp. Rec."
            oSheet.Range("O" & col).ColumnWidth = 10

            oSheet.Range("P" & col).Value = "Total"
            oSheet.Range("P" & col).ColumnWidth = 15


            oSheet.Range("A" & col).Font.Bold = True
            oSheet.Range("A" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("A" & col).WrapText = True
            oSheet.Range("A" & col).Interior.Color = vColorFondo
            oSheet.Range("A" & col).Borders.Color = Color.Black
            oSheet.Range("A" & col).Font.Color = vColorTexto
            oSheet.Range("A" & col).Font.Size = 12

            oSheet.Range("B" & col).Font.Bold = True
            oSheet.Range("B" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("B" & col).WrapText = True
            oSheet.Range("B" & col).Interior.Color = vColorFondo
            oSheet.Range("B" & col).Borders.Color = Color.Black
            oSheet.Range("B" & col).Font.Color = vColorTexto
            oSheet.Range("B" & col).Font.Size = 12

            oSheet.Range("C" & col).Font.Bold = True
            oSheet.Range("C" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("C" & col).WrapText = True
            oSheet.Range("C" & col).Interior.Color = vColorFondo
            oSheet.Range("C" & col).Borders.Color = Color.Black
            oSheet.Range("C" & col).Font.Color = vColorTexto
            oSheet.Range("C" & col).Font.Size = 12

            oSheet.Range("D" & col).Font.Bold = True
            oSheet.Range("D" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("D" & col).WrapText = True
            oSheet.Range("D" & col).Interior.Color = vColorFondo
            oSheet.Range("D" & col).Borders.Color = Color.Black
            oSheet.Range("D" & col).Font.Color = vColorTexto
            oSheet.Range("D" & col).Font.Size = 12

            oSheet.Range("E" & col).Font.Bold = True
            oSheet.Range("E" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("E" & col).WrapText = True
            oSheet.Range("E" & col).Interior.Color = vColorFondo
            oSheet.Range("E" & col).Borders.Color = Color.Black
            oSheet.Range("E" & col).Font.Color = vColorTexto
            oSheet.Range("E" & col).Font.Size = 12

            oSheet.Range("F" & col).Font.Bold = True
            oSheet.Range("F" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("F" & col).WrapText = True
            oSheet.Range("F" & col).Interior.Color = vColorFondo
            oSheet.Range("F" & col).Borders.Color = Color.Black
            oSheet.Range("F" & col).Font.Color = vColorTexto
            oSheet.Range("F" & col).Font.Size = 12

            oSheet.Range("G" & col).Font.Bold = True
            oSheet.Range("G" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("G" & col).WrapText = True
            oSheet.Range("G" & col).Interior.Color = Color.Gray
            oSheet.Range("G" & col).Borders.Color = Color.Black
            oSheet.Range("G" & col).Font.Color = vColorTexto
            oSheet.Range("G" & col).Font.Size = 12

            oSheet.Range("H" & col).Font.Bold = True
            oSheet.Range("H" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("H" & col).WrapText = True
            oSheet.Range("H" & col).Interior.Color = Color.Gray
            oSheet.Range("H" & col).Borders.Color = Color.Black
            oSheet.Range("H" & col).Font.Color = vColorTexto
            oSheet.Range("H" & col).Font.Size = 12

            oSheet.Range("I" & col).Font.Bold = True
            oSheet.Range("I" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("I" & col).WrapText = True
            oSheet.Range("I" & col).Interior.Color = Color.Gray
            oSheet.Range("I" & col).Borders.Color = Color.Black
            oSheet.Range("I" & col).Font.Color = vColorTexto
            oSheet.Range("I" & col).Font.Size = 12

            oSheet.Range("J" & col).Font.Bold = True
            oSheet.Range("J" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("J" & col).WrapText = True
            oSheet.Range("J" & col).Interior.Color = Color.Gray
            oSheet.Range("J" & col).Borders.Color = Color.Black
            oSheet.Range("J" & col).Font.Color = vColorTexto
            oSheet.Range("J" & col).Font.Size = 12

            oSheet.Range("K" & col).Font.Bold = True
            oSheet.Range("K" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("K" & col).WrapText = True
            oSheet.Range("K" & col).Interior.Color = Color.Gray
            oSheet.Range("K" & col).Borders.Color = Color.Black
            oSheet.Range("K" & col).Font.Color = vColorTexto
            oSheet.Range("K" & col).Font.Size = 12

            oSheet.Range("L" & col).Font.Bold = True
            oSheet.Range("L" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("L" & col).WrapText = True
            oSheet.Range("L" & col).Interior.Color = Color.Gray
            oSheet.Range("L" & col).Borders.Color = Color.Black
            oSheet.Range("L" & col).Font.Color = vColorTexto
            oSheet.Range("L" & col).Font.Size = 12

            oSheet.Range("M" & col).Font.Bold = True
            oSheet.Range("M" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("M" & col).WrapText = True
            oSheet.Range("M" & col).Interior.Color = Color.Gray
            oSheet.Range("M" & col).Borders.Color = Color.Black
            oSheet.Range("M" & col).Font.Color = vColorTexto
            oSheet.Range("M" & col).Font.Size = 12

            oSheet.Range("N" & col).Font.Bold = True
            oSheet.Range("N" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("N" & col).WrapText = True
            oSheet.Range("N" & col).Interior.Color = Color.Gray
            oSheet.Range("N" & col).Borders.Color = Color.Black
            oSheet.Range("N" & col).Font.Color = vColorTexto
            oSheet.Range("N" & col).Font.Size = 12

            oSheet.Range("O" & col).Font.Bold = True
            oSheet.Range("O" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("O" & col).WrapText = True
            oSheet.Range("O" & col).Interior.Color = Color.Gray
            oSheet.Range("O" & col).Borders.Color = Color.Black
            oSheet.Range("O" & col).Font.Color = vColorTexto
            oSheet.Range("O" & col).Font.Size = 12

            oSheet.Range("P" & col).Font.Bold = True
            oSheet.Range("P" & col).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("P" & col).WrapText = True
            oSheet.Range("P" & col).Interior.Color = Color.Gray
            oSheet.Range("P" & col).Borders.Color = Color.Black
            oSheet.Range("P" & col).Font.Color = vColorTexto
            oSheet.Range("P" & col).Font.Size = 12

            vCabeceraExcel = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbDetalle_Excel()

        Try

            '---- FILTRO ZONA -----------------------------
            If aAlf(1).Text.Contains("*") = False Then
                If aAlf(1).Text <> vSQLLectura("ZonaCli") Then Exit Sub
            End If
            '-----------------------------------------------

            If vCabeceraExcel = False Then SbCabecera_Excel()

            vNregistros = vNregistros + 1
            Application.DoEvents()
            Registroactual.Text = vNregistros

            col = col + 1
            If vCeldaInicio = 0 Then vCeldaInicio = col
            a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString : i = "I" + col.ToString : j = "J" + col.ToString : k = "K" + col.ToString : l = "L" + col.ToString : m = "M" + col.ToString : n = "N" + col.ToString : o = "O" + col.ToString : p = "P" + col.ToString


            oSheet.Range(a).Value = vSQLLectura("TipoDoc")
            oSheet.Range(b).Value = vSQLLectura("Serie") & "-" & vSQLLectura("LetraSerie") & "/" & vSQLLectura("Numero")
            oSheet.Range(c).Value = Format(CDate(fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)), "yyyy/MM/dd")
            If vSQLLectura("Cliente") = "99999" Or vSQLLectura("CliPlataforma") = True Then
                oSheet.Range(d).Value = vSQLLectura("NIF99999")
                If vSQLLectura("RazonSocial99999") <> "" Then
                    oSheet.Range(e).Value = vSQLLectura("Cliente") & "-" & vSQLLectura("RazonSocial99999")
                Else
                    oSheet.Range(e).Value = vSQLLectura("Cliente") & "-" & vSQLLectura("NombreCli99999")
                End If
            Else
                oSheet.Range(d).Value = vSQLLectura("NIFcli")
                If vSQLLectura("RazonSocialcli") <> "" Then
                    oSheet.Range(e).Value = vSQLLectura("Cliente") & "-" & vSQLLectura("RazonSocialcli")
                Else
                    oSheet.Range(e).Value = vSQLLectura("Cliente") & "-" & vSQLLectura("NomComercialcli")
                End If
            End If

            Pontotal = True

            If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then
                oSheet.Range(f).Value = vSQLLectura("ImporteNeto") * -1
                oSheet.Range(g).Value = vSQLLectura("ImporteDto") * -1
                oSheet.Range(h).Value = vSQLLectura("ImportePortes") * -1
                oSheet.Range(i).Value = vSQLLectura("ImporteRet") * -1
                oSheet.Range(j).Value = (vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")) * -1
            Else
                oSheet.Range(f).Value = vSQLLectura("ImporteNeto")
                oSheet.Range(g).Value = vSQLLectura("ImporteDto")
                oSheet.Range(h).Value = vSQLLectura("ImportePortes")
                oSheet.Range(i).Value = vSQLLectura("ImporteRet")
                oSheet.Range(j).Value = vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            End If

            If vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3") <> 0 Then
                Liquido = vSQLLectura("ImporteNeto") + vSQLLectura("ImportePortes") - vSQLLectura("ImporteDto") - vSQLLectura("ImporteRet") + vSQLLectura("ImporteIVA1") + vSQLLectura("ImporteRec1") + vSQLLectura("ImporteIVA2") + vSQLLectura("ImporteRec2") + vSQLLectura("ImporteIVA3") + vSQLLectura("ImporteRec3") + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            Else
                Liquido = vSQLLectura("ImporteNeto") + vSQLLectura("ImportePortes") - vSQLLectura("ImporteDto") - vSQLLectura("ImporteRet") + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            End If


            If vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3") <> 0 Then
                If vSQLLectura("Base1") <> 0 Then
                    oSheet.Range(l).Value = vSQLLectura("IVA1")
                    oSheet.Range(n).Value = vSQLLectura("Rec1")

                    If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then
                        oSheet.Range(k).Value = vSQLLectura("Base1") * -1
                        oSheet.Range(m).Value = vSQLLectura("ImporteIVA1") * -1
                        oSheet.Range(o).Value = vSQLLectura("ImporteRec1") * -1
                    Else
                        oSheet.Range(k).Value = vSQLLectura("Base1")
                        oSheet.Range(m).Value = vSQLLectura("ImporteIVA1")
                        oSheet.Range(o).Value = vSQLLectura("ImporteRec1")
                    End If

                    If Pontotal = True Then
                        Pontotal = False
                        If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                        oSheet.Range(p).Value = Liquido
                    End If
                End If

                If vSQLLectura("Base2") <> 0 Then
                    If Pontotal = False Then
                        col = col + 1
                        If vCeldaInicio = 0 Then vCeldaInicio = col
                        a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString : i = "I" + col.ToString : j = "J" + col.ToString : k = "K" + col.ToString : l = "L" + col.ToString : m = "M" + col.ToString : n = "N" + col.ToString : o = "O" + col.ToString : p = "P" + col.ToString

                        oSheet.Range(a).Value = ""
                        oSheet.Range(b).Value = ""
                        oSheet.Range(c).Value = ""
                        oSheet.Range(d).Value = ""
                        oSheet.Range(e).Value = ""
                        oSheet.Range(f).Value = ""
                        oSheet.Range(g).Value = ""
                        oSheet.Range(h).Value = ""
                        oSheet.Range(i).Value = ""
                        oSheet.Range(j).Value = ""
                        oSheet.Range(k).Value = ""
                        oSheet.Range(l).Value = ""
                        oSheet.Range(m).Value = ""
                        oSheet.Range(n).Value = ""
                        oSheet.Range(o).Value = ""
                        oSheet.Range(p).Value = ""
                    End If

                    oSheet.Range(l).Value = vSQLLectura("IVA2")
                    oSheet.Range(n).Value = vSQLLectura("Rec2")

                    If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then
                        oSheet.Range(k).Value = vSQLLectura("Base2") * -1
                        oSheet.Range(m).Value = vSQLLectura("ImporteIVA2") * -1
                        oSheet.Range(o).Value = vSQLLectura("ImporteRec2") * -1
                    Else
                        oSheet.Range(k).Value = vSQLLectura("Base2")
                        oSheet.Range(m).Value = vSQLLectura("ImporteIVA2")
                        oSheet.Range(o).Value = vSQLLectura("ImporteRec2")
                    End If

                    If Pontotal = True Then
                        Pontotal = False
                        If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                        oSheet.Range(p).Value = Liquido
                    End If
                End If

                If vSQLLectura("Base3") <> 0 Then
                    If Pontotal = False Then
                        col = col + 1
                        If vCeldaInicio = 0 Then vCeldaInicio = col
                        a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString : i = "I" + col.ToString : j = "J" + col.ToString : k = "K" + col.ToString : l = "L" + col.ToString : m = "M" + col.ToString : n = "N" + col.ToString : o = "O" + col.ToString : p = "P" + col.ToString

                        oSheet.Range(a).Value = ""
                        oSheet.Range(b).Value = ""
                        oSheet.Range(c).Value = ""
                        oSheet.Range(d).Value = ""
                        oSheet.Range(e).Value = ""
                        oSheet.Range(f).Value = ""
                        oSheet.Range(g).Value = ""
                        oSheet.Range(h).Value = ""
                        oSheet.Range(i).Value = ""
                        oSheet.Range(j).Value = ""
                        oSheet.Range(k).Value = ""
                        oSheet.Range(l).Value = ""
                        oSheet.Range(m).Value = ""
                        oSheet.Range(n).Value = ""
                        oSheet.Range(o).Value = ""
                        oSheet.Range(p).Value = ""
                    End If

                    oSheet.Range(l).Value = vSQLLectura("IVA3")
                    oSheet.Range(n).Value = vSQLLectura("Rec3")

                    If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then
                        oSheet.Range(k).Value = vSQLLectura("Base3") * -1
                        oSheet.Range(m).Value = vSQLLectura("ImporteIVA3") * -1
                        oSheet.Range(o).Value = vSQLLectura("ImporteRec3") * -1
                    Else
                        oSheet.Range(k).Value = vSQLLectura("Base3")
                        oSheet.Range(m).Value = vSQLLectura("ImporteIVA3")
                        oSheet.Range(o).Value = vSQLLectura("ImporteRec3")
                    End If

                    If Pontotal = True Then
                        Pontotal = False
                        If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                        oSheet.Range(p).Value = Liquido
                    End If
                End If
            Else
                oSheet.Range(k).Value = ""
                oSheet.Range(l).Value = ""
                oSheet.Range(m).Value = ""
                oSheet.Range(n).Value = ""
                oSheet.Range(o).Value = ""
                If vSQLLectura("TipoDoc") <> "F" And vSQLLectura("TipoDoc") <> "T" Then Liquido = Liquido * -1
                oSheet.Range(p).Value = Liquido
            End If

            If vSQLLectura("TipoDoc") = "F" Or vSQLLectura("TipoDoc") = "T" Then
                fBruto = fBruto + vSQLLectura("ImporteNeto")
                fDtos = fDtos + vSQLLectura("ImporteDto")
                fPortes = fPortes + vSQLLectura("ImportePortes")
                fBaseImpo = fBaseImpo + vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3")
                fImpIva = fImpIva + vSQLLectura("ImporteIVA1") + vSQLLectura("ImporteIVA2") + vSQLLectura("ImporteIVA3")
                fImpRec = fImpRec + vSQLLectura("ImporteRec1") + vSQLLectura("ImporteRec2") + vSQLLectura("ImporteRec3")
                fReten = fReten + vSQLLectura("ImporteRet")
                fRecicl = fRecicl + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
                fTotal = fTotal + Liquido
            Else
                aBruto = aBruto + vSQLLectura("ImporteNeto")
                aDtos = aDtos + vSQLLectura("ImporteDto")
                aPortes = aPortes + vSQLLectura("ImportePortes")
                aBaseImpo = aBaseImpo + vSQLLectura("Base1") + vSQLLectura("Base2") + vSQLLectura("Base3")
                aImpIva = aImpIva + vSQLLectura("ImporteIVA1") + vSQLLectura("ImporteIVA2") + vSQLLectura("ImporteIVA3")
                aImpRec = aImpRec + vSQLLectura("ImporteRec1") + vSQLLectura("ImporteRec2") + vSQLLectura("ImporteRec3")
                aReten = aReten + vSQLLectura("ImporteRet")
                aRecicl = aRecicl + vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
                aTotal = aTotal + Liquido * -1
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region

End Class