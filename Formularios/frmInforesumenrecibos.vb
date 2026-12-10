Imports Microsoft.Office.Interop
Public Class frmInforesumenrecibos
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

    Public VregCli As DataRow
    Public VregCab As DataRow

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
    Dim vSQLNOmbreCli As String = ""
    Dim vSQLNOmbreRazCli As String = ""
    Dim vSQLBanco As String = ""
    Dim vSQLDocumentos As String = ""
    Dim vSQLRemesados As String = ""
    Dim vSQLOrdenado As String = ""
    Dim fTotal As Double
    Dim Desnombre, Desbanco As String

    Dim col As Integer = 13 ' empezaremos en el libro de excel a partir de la celda 12

    Dim a As String = "A" + col.ToString + ""
    Dim b As String = "B" + col.ToString + ""
    Dim c As String = "C" + col.ToString + ""
    Dim d As String = "D" + col.ToString + ""
    Dim e As String = "E" + col.ToString + ""
    Dim f As String = "F" + col.ToString + ""
    Dim g As String = "G" + col.ToString + ""
    Dim h As String = "H" + col.ToString + ""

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
            Case 0
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "***" : Exit Sub
                If aAlf(vIndice).Text <> "***" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                End If

            Case 1 'Zona
                If aAlf(vIndice).FocoSiguiente <> aOpt(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "***" : pnDesCliente.Text = "( *** = Todas las Zonas )" : Exit Sub
                If aAlf(vIndice).Text <> "***" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesCliente.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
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
                If fnDialogoSeleccionaImpresora(6, 4) = True Then
                    LP.Impresora = vIMPRESORA_Seleccionada
                    LP.Apaisado = False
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
            LP.MaximoNumeroColumnas = 8
            LP.Columnas(0) = 8

            LP.Col(0, 0).Cabecera = "Nº EFECTO"
            LP.Col(1, 0).Cabecera = "TIPO"
            LP.Col(2, 0).Cabecera = "CLIENTE"
            LP.Col(3, 0).Cabecera = "BANCO"
            LP.Col(4, 0).Cabecera = "EXPEDICION"
            LP.Col(5, 0).Cabecera = "VTO."
            LP.Col(6, 0).Cabecera = "IMPORTE"
            LP.Col(7, 0).Cabecera = "Forma de Pago"

            LP.Col(0, 0).Caracteres = 16
            LP.Col(1, 0).Caracteres = 8 : LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda
            LP.Col(2, 0).Caracteres = 40
            LP.Col(3, 0).Caracteres = 20
            LP.Col(4, 0).Caracteres = 10
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(5, 0).Caracteres = 10
            LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(5, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(5, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(6, 0).Caracteres = 12
            LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(6, 0).Decimales = vDecimales.Venta
            LP.Col(7, 0).Caracteres = 35

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha...: " & aFec(0).Text & "  Hasta Fecha...: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cod. Zona.....: " & aAlf(0).Text & "-" & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Serie.........: " & aAlf(0).Text, "000000000", "Consolas", "08SNN")
            If aOpt(0).Checked = True Then LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " RECIBOS ", "000000000", "", "10SNN")
            If aOpt(1).Checked = True Then LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " GIROS ", "000000000", "", "10SNN")
            If aOpt(2).Checked = True Then LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " CONTADOS ", "000000000", "", "10SNN")
            If aOpt(3).Checked = True Then LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " TODOS LOS RECIBOS, CONTADOS Y GIROS ", "000000000", "", "10SNN")


            LP.Titulo = "RELACION DE GIROS Y RECIBOS"

            LP.SegundaCabecera(0, "F E C H A S ", "0405")

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            Desnombre = "" : Desbanco = ""

            ' Compruebo la Serie
            If aAlf(0).Text <> "***" Then
                If vSQLLectura("Numero_Giro").ToString.Substring(0, 3) <> aAlf(0).Text Then Exit Sub
            End If

            ' Compruebo la Zona
            VregCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla_Parseada, "Codigo='" & vSQLLectura("Cliente") & "'")
            If IsNothing(VregCli) = False Then
                If VregCli("RazonSocial").ToString.Trim <> "" Then
                    Desnombre = VregCli("RazonSocial").ToString.Trim
                Else
                    Desnombre = VregCli("NombreComercial").ToString.Trim
                End If
                Desbanco = VregCli("Banco").ToString.Trim
            End If

            If aAlf(1).Text <> "***" Then
                If VregCli("Zona").ToString.Trim <> aAlf(1).Text Then Exit Sub
            End If

            If LP.HojasTotales = 0 Then sbCabecera()


            LP.Col(0, 0).Detalle = vSQLLectura("Documento") & "-" & vSQLLectura("NUmero_Giro").ToString.Substring(0, 3) & "-" & vSQLLectura("NUmero_Giro").ToString.Substring(3, 6) & vSQLLectura("NUmero_Giro").ToString.Substring(9, 3)

            If vSQLLectura("TipoDoc") = "R" Then LP.Col(1, 0).Detalle = "RECIBO"
            If vSQLLectura("TipoDoc") = "G" Then LP.Col(1, 0).Detalle = "GIRO  "
            If vSQLLectura("TipoDoc") = "C" Then LP.Col(1, 0).Detalle = "CONTA."


            If vSQLLectura("Cliente") = "99999" Then
                VregCab = lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "Factura='" & vSQLLectura("Documento") & "' and  Seriefac='" & vSQLLectura("NUmero_Giro").ToString.Substring(0, 3) & "' and Letra_seriefac='" & vSQLLectura("letraserie") & "' and nfactura='" & vSQLLectura("NUmero_Giro").ToString.Substring(3, 6) & "'")
                If IsNothing(VregCab) = False Then
                    If VregCab("RazonSocial").ToString.Trim <> "" Then
                        Desnombre = VregCab("RazonSocial")
                    Else
                        Desnombre = VregCab("Nombre")
                    End If
                End If
            End If

            LP.Col(2, 0).Detalle = vSQLLectura("Cliente") & "-" & Desnombre
            LP.Col(3, 0).Detalle = Desbanco

            LP.Col(4, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha_Expedi"), SentidoFecha.F_Leer)
            LP.Col(5, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha_Vto"), SentidoFecha.F_Leer)
            LP.Col(6, 0).Detalle = vSQLLectura("Importe")
            LP.Col(7, 0).Detalle = " " & vSQLLectura("FPago")

            fTotal = fTotal + vSQLLectura("Importe")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False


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

            sbIniciarValoresLogLOPD(LP, Name, "Relación de giros y recibos", peImpr.Email)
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

            fTotal = 0


            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iGiros)
            fnAbreTablaAuxLocal(lsTablasLocal(iAux2), iGiros)

            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroFecha = "Fecha_Expedi>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha_Expedi<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            ' Documentos
            vSQLDocumentos = ""

            If aOpt(0).Checked = True Then
                vSQLDocumentos = " And (tipodoc='R')"
            End If

            If aOpt(1).Checked = True Then
                vSQLDocumentos = " And (tipodoc='G')"
            End If

            If aOpt(2).Checked = True Then
                vSQLDocumentos = " And (tipodoc='C')"
            End If

            vSQLOrdenado = ""
            ' Ordenado
            If aChk(0).Checked = True Then
                vSQLOrdenado = " Order by Fecha_Vto,Documento desc,Numero_Giro"
            Else
                vSQLOrdenado = " Order by Fecha_Expedi,Documento desc,Numero_Giro"
            End If

            vSQLRemesados = ""

            ' Remesado
            If aChk(1).Checked = True Then
                vSQLRemesados = "And (num_remesa>'0')"
            End If

            Dim vSQL_FPago As String = "isnull((select nombre from " & lsTablas(iFPa).Tabla_Parseada & " where codigo=r.forma_pago),'') as FPago"

            vSQL = "Select " & vSQL_FPago & ", * FROM " & lsTablas(iGiros).Tabla_Parseada & " r where " & vFiltroFecha & vSQLDocumentos & vSQLRemesados & vSQLOrdenado

            If Vexcel = True Then
                Registroactual.Text = ""
                Totalregistros.Text = lsTablasLocal(iAux2).SeleccionarSQLaDataSet(vSQL).Tables(0).Rows.Count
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

            '=====================================================================================================

            If Vexcel = False Then
                If LP.HojasTotales > 0 Then
                    '    '---- Total ----
                    LP.Totales.ColumnasTotal = "06"
                    LP.Totales.Detalle = Format(fTotal) + "|"
                    LP.Totales.ColumnaTexto = 4
                    LP.Totales.TotTexto = "Total Importe:"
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

                    a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString
                    oSheet.Range(a).Value = ""
                    oSheet.Range(b).Value = ""
                    oSheet.Range(c).Value = ""
                    oSheet.Range(d).Value = ""
                    oSheet.Range(e).Value = ""
                    oSheet.Range(f).Value = ""
                    oSheet.Range(g).Value = "Total Importe..:"
                    oSheet.Range(h).Value = fTotal

                    With oSheet.Range("A" & vCeldaInicio & ":h" & col)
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

                    With oSheet.Range("F" & vCeldaInicio & ":G" & col)
                        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    End With

                    With oSheet.Range("H" & vCeldaInicio & ":H" & col)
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
            LP.ListadoEnCurso = 1
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))
        fnCierraTablaAux(lsTablasLocal(iAux2))

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 38, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 6, 4)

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

            oSheet.Range("G2").Value = "Hoja..:"
            oSheet.Range("G2").ColumnWidth = 12


            oSheet.Range("H2").Value = "1"
            oSheet.Range("H2").ColumnWidth = 12
            oSheet.Range("H2").HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

            oSheet.Range("A3").Value = vRazEmpre
            oSheet.Range("A3").ColumnWidth = 12
            oSheet.Range("A3:E3").MergeCells = True

            oSheet.Range("G3").Value = "Fecha.:"
            oSheet.Range("G3").ColumnWidth = 12

            oSheet.Range("H3").Value = DateTime.Now.ToString("yyyy/MM/dd")
            oSheet.Range("H3").ColumnWidth = 12
            oSheet.Range("H3").HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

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


            oSheet.Range("A8").Value = "RELACIÓN GIROS Y RECIBOS"
            oSheet.Range("A8").ColumnWidth = 12
            oSheet.Range("A8:H8").MergeCells = True
            oSheet.Range("A8:H8").Font.Bold = True
            oSheet.Range("A8:H8").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            oSheet.Range("A8:H8").Font.Bold = True
            oSheet.Range("A8:H8").Borders.Color = Color.Black
            oSheet.Range("A8:H8").Interior.Color = vColorFondo
            oSheet.Range("A8:H8").Font.Color = vColorTexto
            oSheet.Range("A8:H8").Font.Size = 18


            oSheet.Range("A10").Value = "Desde Fecha...: " & aFec(0).Text & "  Hasta Fecha...: " & aFec(1).Text
            oSheet.Range("A10").ColumnWidth = 12
            oSheet.Range("A10:E10").MergeCells = True

            col = 12


            oSheet.Range("A" & col).Value = "D"
            oSheet.Range("A" & col).ColumnWidth = 2

            oSheet.Range("B" & col).Value = "Numero Efecto"
            oSheet.Range("B" & col).ColumnWidth = 15

            oSheet.Range("C" & col).Value = "Tipo"
            oSheet.Range("C" & col).ColumnWidth = 10

            oSheet.Range("D" & col).Value = "Cliente"
            oSheet.Range("D" & col).ColumnWidth = 60

            oSheet.Range("E" & col).Value = "Banco"
            oSheet.Range("E" & col).ColumnWidth = 40

            oSheet.Range("F" & col).Value = "F.Expedición"
            oSheet.Range("F" & col).ColumnWidth = 15

            oSheet.Range("G" & col).Value = "F.Vencimiento"
            oSheet.Range("G" & col).ColumnWidth = 15

            oSheet.Range("H" & col).Value = "Importe"
            oSheet.Range("H" & col).ColumnWidth = 12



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

            vCabeceraExcel = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbDetalle_Excel()

        Try

            If vCabeceraExcel = False Then SbCabecera_Excel()

            vNregistros = vNregistros + 1
            Application.DoEvents()
            Registroactual.Text = vNregistros

            ' Compruebo la Serie
            If aAlf(0).Text <> "***" Then
                If vSQLLectura("NUmero_Giro").ToString.Substring(1, 3) <> aAlf(0).Text Then Exit Sub
            End If


            ' Compruebo la Zona
            VregCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla_Parseada, "Codigo='" & vSQLLectura("Cliente") & "'")
            If IsNothing(VregCli) = False Then
                If VregCli("RazonSocial").ToString.Trim <> "" Then
                    Desnombre = VregCli("RazonSocial").ToString.Trim
                Else
                    Desnombre = VregCli("NombreComercial").ToString.Trim
                End If
                Desbanco = VregCli("Banco").ToString.Trim
            End If

            If aAlf(1).Text <> "***" Then
                If VregCli("Zona").ToString.Trim <> aAlf(1).Text Then Exit Sub

            End If

            col = col + 1

            If vCeldaInicio = 0 Then vCeldaInicio = col

            a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString

            oSheet.Range(a).Value = vSQLLectura("Documento")
            oSheet.Range(b).Value = vSQLLectura("NUmero_Giro").ToString.Substring(0, 3) & "-" & vSQLLectura("letraserie") & "-" & vSQLLectura("NUmero_Giro").ToString.Substring(3, 6) & vSQLLectura("NUmero_Giro").ToString.Substring(9, 3)

            If vSQLLectura("TipoDoc") = "R" Then oSheet.Range(c).Value = "RECIBO"
            If vSQLLectura("TipoDoc") = "G" Then oSheet.Range(c).Value = "GIRO  "
            If vSQLLectura("TipoDoc") = "C" Then oSheet.Range(c).Value = "CONTA."


            If vSQLLectura("Cliente") = "99999" Then
                VregCab = lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "Factura='" & vSQLLectura("Documento") & "' and  Seriefac='" & vSQLLectura("NUmero_Giro").ToString.Substring(0, 3) & "' and Letra_seriefac='" & vSQLLectura("letraserie") & "' and nfactura='" & vSQLLectura("NUmero_Giro").ToString.Substring(3, 6) & "'")
                If IsNothing(VregCab) = False Then
                    If VregCab("RazonSocial").ToString.Trim <> "" Then
                        Desnombre = VregCab("RazonSocial")
                    Else
                        Desnombre = VregCab("Nombre")
                    End If
                End If
            End If

            oSheet.Range(d).Value = vSQLLectura("Cliente") & "-" & Desnombre
            oSheet.Range(e).Value = Desbanco

            oSheet.Range(f).Value = Format(CDate(fnValidaFecha(vSQLLectura("Fecha_Expedi"), SentidoFecha.F_Leer)), "yyyy/MM/dd")
            oSheet.Range(g).Value = Format(CDate(fnValidaFecha(vSQLLectura("Fecha_Vto"), SentidoFecha.F_Leer)), "yyyy/MM/dd")
            oSheet.Range(h).Value = vSQLLectura("Importe")

            fTotal = fTotal + vSQLLectura("Importe")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region

End Class