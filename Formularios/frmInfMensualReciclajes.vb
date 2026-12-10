Imports Microsoft.Office.Interop
Public Class frmInfMensualReciclajes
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
    Dim vSQLLectura1 As SqlClient.SqlDataReader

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
    Dim vFiltroRetencion As String
    Dim fRecicl, fReciclo, fTotal As Double
    Dim aRecicl, aReciclo, aTotal As Double
    Dim vPorderete As Double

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

            sbMirarPermisosEspeciales()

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
                If fnDialogoSeleccionaImpresora(5, 8) = True Then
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
            LP.MaximoNumeroColumnas = 8
            LP.Columnas(0) = 8

            LP.Col(0, 0).Cabecera = "D"
            LP.Col(1, 0).Cabecera = "Numero"
            LP.Col(2, 0).Cabecera = "Fecha"
            LP.Col(3, 0).Cabecera = "N.I.F."
            LP.Col(4, 0).Cabecera = "Cliente"
            LP.Col(5, 0).Cabecera = "Imp.Reciclajes"
            LP.Col(6, 0).Cabecera = "Imp.Acumulados"
            LP.Col(7, 0).Cabecera = "Total Reciclajes"


            LP.Col(0, 0).Caracteres = 1
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(0, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(1, 0).Caracteres = 12
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(2, 0).Caracteres = 12
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(3, 0).Caracteres = 11
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(4, 0).Caracteres = 50
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(5, 0).Caracteres = 14
            LP.Col(5, 0).Decimales = vDecimales.Venta
            LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(5, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(6, 0).Caracteres = 14
            LP.Col(6, 0).Decimales = vDecimales.Venta
            LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(6, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(7, 0).Caracteres = 14
            LP.Col(7, 0).Decimales = vDecimales.Venta
            LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(7, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(7, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha...: " & aFec(0).Text & "  Hasta Fecha...: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE RECICLAJES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()


            LP.Col(0, 0).Detalle = vSQLLectura("TipoDoc")
            LP.Col(1, 0).Detalle = vSQLLectura("Serie") & "-" & vSQLLectura("LetraSerie") & "/" & vSQLLectura("Numero")
            LP.Col(2, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)
            If vSQLLectura("Cliente") = "99999" Then
                LP.Col(3, 0).Detalle = vSQLLectura("NIF99999")
                If vSQLLectura("RazonSocial99999") <> "" Then
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("RazonSocial99999")
                Else
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("NombreCli99999")
                End If
            Else
                LP.Col(3, 0).Detalle = vSQLLectura("NIFcli")
                If vSQLLectura("RazonSocialcli") <> "" Then
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("RazonSocialcli")
                Else
                    LP.Col(4, 0).Detalle = vSQLLectura("Cliente") & "-" & vSQLLectura("NomComercialcli")
                End If
            End If

            LP.Col(5, 0).Detalle = vSQLLectura("Impo_Recicla")
            LP.Col(6, 0).Detalle = vSQLLectura("Impo_Acumula")

            vPorderete = vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            LP.Col(7, 0).Detalle = vPorderete

            LP.ImprimeDetalle(0)

            If vSQLLectura("TipoDoc") = "F" Or vSQLLectura("TipoDoc") = "T" Then
                fRecicl = fRecicl + vSQLLectura("Impo_Recicla")
                fReciclo = fReciclo + vSQLLectura("Impo_Acumula")
                fTotal = fTotal + vPorderete
            Else
                aRecicl = aRecicl + vSQLLectura("Impo_Recicla")
                aReciclo = aReciclo + vSQLLectura("Impo_Acumula")
                aTotal = aTotal + vPorderete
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

            sbIniciarValoresLogLOPD(LP, Name, "Informe Mensual de reciclaje", peImpr.Email)
            '================================================================================


            If Vexcel = False Then
                LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

                If LP.CancelaListado = True Then
                    LP.FinListado()
                    Exit Sub
                End If

                LP.Apaisado = False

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

            fRecicl = 0 : fReciclo = 0 : fTotal = 0
            aRecicl = 0 : aReciclo = 0 : aTotal = 0

            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), IResu)
            fnAbreTablaAuxLocal(lsTablasLocal(iAux2), IResu)

            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroFecha = "r.Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And r.Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            vFiltroFecha1 = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)


            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaResu As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(IResu).Tabla) & "]"

                If fnExisteTabla(vTablaResu) = True Then 'Comprobar si existe la tabla
                    vSQLNombre99999 = "isnull((select top 1 nombre from [" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "] where factura=r.tipodoc and serieFac=r.serie and nFactura=r.numero),'') as NombreCli99999”
                    vSQLRazonSocial99999 = “isnull((select top 1 RazonSocial from [" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "] where factura=r.tipodoc and serieFac=r.serie and nFactura=r.numero),'') as RazonSocial99999”
                    vSQLNIF99999 = "isnull((select top 1 NIF from [" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "] where factura=r.tipodoc and serieFac=r.serie and nFactura=r.numero),'') as NIF99999”
                    vSQLNOmbreCli = "isnull((Select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As NomComercialcli”
                    vSQLNOmbreRazCli = "isnull((Select RazonSocial from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As RazonSocialcli”
                    vSQLNifcli = "isnull((Select NIF from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As NIFcli”
                    vFiltroRetencion = " and Impo_Recicla > '0' or Impo_Acumula > '0' "
                    vSQL = "Select " & vSQLNombre99999 & "," & vSQLRazonSocial99999 & "," & vSQLNIF99999 & "," & vSQLNOmbreCli & "," & vSQLNOmbreRazCli & "," & vSQLNifcli & ", * FROM " & vTablaResu & " R where " & vFiltroFecha & vFiltroRetencion & " order by r.tipodoc desc,r.fecha,r.numero"

                    sBLeer_Datos()
                End If
            Next


            '=====================================================================================================

            If Vexcel = False Then
                If LP.HojasTotales > 0 Then
                    '---- Total ----
                    LP.Totales.ColumnasTotal = "05|06|07"
                    LP.Totales.Detalle = Format(fRecicl - aRecicl) + "|" + Format(fReciclo - aReciclo) + "|" + Format(fTotal - aTotal)
                    LP.Totales.ColumnaTexto = 4
                    LP.Totales.TotTexto = "Total Reciclajes..:"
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
                    oSheet.Range(e).Value = "Total Reciclajes..:"
                    oSheet.Range(f).Value = fRecicl - aRecicl
                    oSheet.Range(g).Value = fReciclo - aReciclo
                    oSheet.Range(h).Value = fTotal - aTotal

                    With oSheet.Range("A" & vCeldaInicio & ":H" & col)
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

                    With oSheet.Range("F" & vCeldaInicio & ":H" & col)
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

    End Sub

    Sub sBLeer_Datos()
        '=====================================================================================================
        ' Leer datos 
        '=====================================================================================================


        If Vexcel = True Then
            Registroactual.Text = ""
            Totalregistros.Text = lsTablasLocal(iAux2).SeleccionarSQLaDataSet(vSQL).Tables(0).Rows.Count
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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 35, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 5, 8)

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


            oSheet.Range("A8").Value = "INFORME DE RECICLAJES"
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

            oSheet.Range("B" & col).Value = "Numero"
            oSheet.Range("B" & col).ColumnWidth = 15

            oSheet.Range("C" & col).Value = "Fecha"
            oSheet.Range("C" & col).ColumnWidth = 12

            oSheet.Range("D" & col).Value = "N.I.F."
            oSheet.Range("D" & col).ColumnWidth = 11

            oSheet.Range("E" & col).Value = "Cliente"
            oSheet.Range("E" & col).ColumnWidth = 60

            oSheet.Range("F" & col).Value = "Imp.Reciclajes"
            oSheet.Range("F" & col).ColumnWidth = 17

            oSheet.Range("G" & col).Value = "Imp.Acumulados"
            oSheet.Range("G" & col).ColumnWidth = 17

            oSheet.Range("H" & col).Value = "Total Reciclajes"
            oSheet.Range("H" & col).ColumnWidth = 20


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

            col = col + 1

            If vCeldaInicio = 0 Then vCeldaInicio = col

            a = "A" + col.ToString + "" : b = "B" + col.ToString + "" : c = "C" + col.ToString + "" : d = "D" + col.ToString + "" : e = "E" + col.ToString + "" : f = "F" + col.ToString + "" : g = "G" + col.ToString : h = "H" + col.ToString

            oSheet.Range(a).Value = vSQLLectura("TipoDoc")
            oSheet.Range(b).Value = vSQLLectura("Serie") & "-" & vSQLLectura("LetraSerie") & "/" & vSQLLectura("Numero")
            oSheet.Range(c).Value = Format(CDate(fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)), "yyyy/MM/dd")
            If vSQLLectura("Cliente") = "99999" Then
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


            oSheet.Range(f).Value = vSQLLectura("Impo_Recicla")
            oSheet.Range(g).Value = vSQLLectura("Impo_Acumula")
            vPorderete = vSQLLectura("Impo_Recicla") + vSQLLectura("Impo_Acumula")
            oSheet.Range(h).Value = vPorderete

            If vSQLLectura("TipoDoc") = "F" Or vSQLLectura("TipoDoc") = "T" Then
                fRecicl = fRecicl + vSQLLectura("Impo_Recicla")
                fReciclo = fReciclo + vSQLLectura("Impo_Acumula")
                fTotal = fTotal + vPorderete
            Else
                aRecicl = aRecicl + vSQLLectura("Impo_Recicla")
                aReciclo = aReciclo + vSQLLectura("Impo_Acumula")
                aTotal = aTotal + vPorderete
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region

End Class