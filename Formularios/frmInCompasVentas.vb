Public Class frmInCompasVentas

    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL As String = ""
    Dim vTotEnt, vTotsal As Double
    Dim vTotEntKgr, vTotsalKgr As Double
    Dim vCantiStock As Double
    Dim vPrimerStock As Double
    Dim vKilosStock As Double
    Dim vKilosPrimerStock As Double
    Dim vTituloAlmacen As String
    Dim vStockInicial As Double
    Dim vStockInicialKilos As Double
    Dim vCantidadCompras As Double
    Dim vCantidadVenta As Double
    Dim vKilosCompras As Double
    Dim vKilosVenta As Double
    Dim vDifeCanti As Double
    Dim vDifeKilos As Double
    Dim vInicalCanti As Double
    Dim vInicialKilos As Double
    Dim vFiltroSQL As String = ""
    Dim vFiltroAlmacen As String = ""
    Dim vFiltroFecha As String = ""
    Dim vDesdeAño As Integer
    Dim vHastaAño As Integer
    Dim vTotCompras As Double
    Dim vTotVentas As Double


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

                Case 1 'Pantalla                
                    LP.Pantalla = True

                Case 2 'Fin
                    Me.Close()
                    Exit Sub
            End Select

            sbLectura_Articulo()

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
        aFec(0).Focus()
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
            LP.MaximoNumeroColumnas = 5
            LP.Columnas(0) = 5

            '---- Cargo los textos ----------------------------

            LP.Col(0, 0).Cabecera = "Referencia"
            LP.Col(0, 0).Caracteres = 10
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda


            LP.Col(1, 0).Cabecera = "Descripción"
            LP.Col(1, 0).Caracteres = 30
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(2, 0).Cabecera = "Compras"
            LP.Col(2, 0).Caracteres = 10
            LP.Col(2, 0).Decimales = vDecimales.Unidades
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(3, 0).Cabecera = "Ventas"
            LP.Col(3, 0).Caracteres = 10
            LP.Col(3, 0).Decimales = vDecimales.Unidades
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(4, 0).Cabecera = "Diferencia."
            LP.Col(4, 0).Caracteres = 10
            LP.Col(4, 0).Decimales = vDecimales.Unidades
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde el..: " & aFec(0).Text & " Hasta el..: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME COMPRAS - VENTAS ARTICULOS"


            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            vDifeCanti = lsTablas(iAux1).Lector("TotCompras") - lsTablas(iAux1).Lector("ToVta") - lsTablas(iAux1).Lector("TotExca")


            If aChk(0).Checked = False Then
                If lsTablas(iAux1).Lector("TotCompras") = 0 Then Exit Sub
            Else
                If lsTablas(iAux1).Lector("TotCompras") + lsTablas(iAux1).Lector("ToVta") + lsTablas(iAux1).Lector("TotExca") = 0 Then Exit Sub
            End If


            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Referencia")
            LP.Col(1, 0).Detalle = lsTablas(iAux1).Lector("Descripcion")
            LP.Col(2, 0).Detalle = lsTablas(iAux1).Lector("TotCompras")
            LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("ToVta") + lsTablas(iAux1).Lector("TotExca")
            LP.Col(4, 0).Detalle = vDifeCanti

            vTotCompras = vTotCompras + lsTablas(iAux1).Lector("TotCompras")
            vTotVentas = vTotVentas + lsTablas(iAux1).Lector("ToVta") + lsTablas(iAux1).Lector("TotExca")


            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCabecera_Totales()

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
            LP.MaximoNumeroColumnas = 4
            LP.Columnas(0) = 4

            '---- Cargo los textos ----------------------------

            LP.Col(0, 0).Cabecera = ""
            LP.Col(0, 0).Caracteres = 30
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda


            LP.Col(1, 0).Cabecera = "Compras"
            LP.Col(1, 0).Caracteres = 12
            LP.Col(1, 0).Decimales = vDecimales.Unidades
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(2, 0).Cabecera = "Ventas"
            LP.Col(2, 0).Caracteres = 12
            LP.Col(2, 0).Decimales = vDecimales.Unidades
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(3, 0).Cabecera = "Diferencia."
            LP.Col(3, 0).Caracteres = 10
            LP.Col(3, 0).Decimales = vDecimales.Unidades
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde el..: " & aFec(0).Text & " Hasta el..: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME COMPRAS - VENTAS ARTICULOS"


            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle_Totales()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera_Totales()

            vDifeCanti = vTotCompras - vTotVentas

            LP.Col(0, 0).Detalle = "Total Compras - Ventas"
            LP.Col(1, 0).Detalle = vTotCompras
            LP.Col(2, 0).Detalle = vTotVentas
            LP.Col(3, 0).Detalle = vDifeCanti

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub LP_Load(sender As Object, e As EventArgs) Handles LP.Load

    End Sub

    Sub sbLectura_Articulo()


        Dim vTablaCompras As String = "", vFicCompras As String = ""
        Dim vTablaVentas As String = "", vFicVentas As String = ""
        Dim vTablaEscandallo As String = "", vFicEscandallo As String = ""
        Dim vSQL As String = ""

        vCancela_Impresion = False
        LP.CancelaListado = False
        LP.Apaisado = False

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

        sbIniciarValoresLogLOPD(LP, Name, "Informe de Compra-Venta de artículos", peImpr.Email)
        '================================================================================

        LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

        If LP.CancelaListado = True Then
            LP.FinListado()
            Exit Sub
        End If

        vTotCompras = 0
        vTotVentas = 0


        Try

            Application.DoEvents()
            Cursor = Cursors.WaitCursor
            Application.DoEvents()

            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------

            '---- Almacenes -------------------            
            vTituloAlmacen = "" : vFiltroAlmacen = ""
            For i As Integer = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = " AND (almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If

                    If vTituloAlmacen = "" Then
                        vTituloAlmacen = lstAlmacenes.Items(i).ToString.Substring(5)
                    Else
                        vTituloAlmacen = vTituloAlmacen & ", " & lstAlmacenes.Items(i).ToString.Substring(5)
                    End If
                End If
            Next

            vFiltroAlmacen = vFiltroAlmacen & ")"
            '---------------------------------------

            vDesdeAño = fnRight(aFec(0).Text, 4)
            vHastaAño = fnRight(aFec(1).Text, 4)

            vFiltroFecha = "FechaRecep>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and FechaRecep<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            vTablaCompras = fnQuitarEmpresaAñoTabla(lsTablas(iDRec).Tabla)
            vTablaVentas = fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla)
            vTablaEscandallo = fnQuitarEmpresaAñoTabla(lsTablas(iEVta).Tabla)


            fnAbreTablaAux(iAux1, iDRec, Me.Name)

            Dim vSQLVentas As String = ""
            Dim vSQLEscandallo As String = ""
            Dim vSQLCompras As String = ""


            For i As Short = vDesdeAño To vHastaAño  'recorrer los años

                vFicCompras = fnComponerNombreTabla(vTablaCompras, i.ToString)
                vFicVentas = fnComponerNombreTabla(vTablaVentas, i.ToString)
                vFicEscandallo = fnComponerNombreTabla(vTablaEscandallo, i.ToString)

                fnAbreTablaAux(iAux1, Idet, Me.Name)

                '=====================================================================================================================
                'COMPONER SENTENCIA SQL
                '=====================================================================================================================                
                vSQLVentas = vSQLVentas & "+" & fnSQLStockVentas(vFicVentas, vFiltroAlmacen, i.ToString)
                vSQLCompras = vSQLCompras & "+" & fnSQLStockCompras(vFicCompras, vFiltroAlmacen, i.ToString)
                vSQLEscandallo = vSQLEscandallo & "+" & fnSQLStockEscandallo(vFicEscandallo, vFiltroAlmacen, i.ToString)

            Next i
            '=====================================================================================================

            vSQL = "Select referencia,Descripcion,actualizaalmacen,obsoleto," & vSQLVentas & "  as ToVta," & vSQLCompras & " as TotCompras," & vSQLEscandallo & " as TotExca from " & lsTablas(iArt).Tabla_Parseada & " a where obsoleto <> 'S' group by Referencia,Descripcion,actualizaalmacen,obsoleto order by Referencia"

            lsTablas(iAux1).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Try
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If aOpt(0).Checked = True Then
                            sbDetalle()
                        Else
                            If aChk(0).Checked = False Then
                                If lsTablas(iAux1).Lector("TotCompras") <> 0 Then
                                    vTotCompras = vTotCompras + lsTablas(iAux1).Lector("TotCompras")
                                    vTotVentas = vTotVentas + lsTablas(iAux1).Lector("ToVta") + lsTablas(iAux1).Lector("TotExca")
                                End If
                            Else
                                If lsTablas(iAux1).Lector("TotCompras") + lsTablas(iAux1).Lector("ToVta") + lsTablas(iAux1).Lector("TotExca") <> 0 Then
                                    vTotCompras = vTotCompras + lsTablas(iAux1).Lector("TotCompras")
                                    vTotVentas = vTotVentas + lsTablas(iAux1).Lector("ToVta") + lsTablas(iAux1).Lector("TotExca")
                                End If
                            End If
                        End If
                        If vCancela_Impresion = True Then Exit Do
                    Loop
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try
            End If

            lsTablas(iAux1).Lector_Cerrar()

            If aOpt(1).Checked = False Then
                If LP.HojasTotales > 0 Then
                    LP.Totales.ColumnasTotal = "02|03|04"
                    vDifeCanti = vTotCompras - vTotVentas
                    LP.Totales.Detalle = vTotCompras & "|" & vTotVentas & "|" & vDifeCanti
                    LP.Totales.ColumnaTexto = "01"
                    LP.Totales.TotTexto = "Total Compras-Ventas.:"
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                End If
            Else

                sbDetalle_Totales()
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        LP.FinListado()

        Cursor = Cursors.Default

    End Sub

    Private Function fnSQLStockVentas(ByVal vTabla As String, pFiltroAlmacen As String, ByVal vAño As String) As String
        Dim vFiltroFechaINI As String = ""
        Dim vFiltroFechaFIN As String = ""

        fnSQLStockVentas = ""

        If vConfig.SistemaFiscalInternacional = True Then
            vFiltroFechaINI = vAño & "0401"
            vFiltroFechaFIN = vAño + 1 & "0331"
        Else
            vFiltroFechaINI = vAño & "0101"
            vFiltroFechaFIN = vAño & "1231"
        End If

        Try
            fnSQLStockVentas = "(Select ISNULL(sum(unidades),0) FROM [" & vTabla & "] d2," & lsTablas(iAlm).Tabla_Parseada & " al2 WHERE referencia=a.referencia and al2.actualiza='true' and d2.almacen=al2.codigo and fecha>=" & SDbl(vFiltroFechaINI) & " And fecha<=" & SDbl(vFiltroFechaFIN) & " And (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and Escandallo='FALSE' and a.ActualizaAlmacen='S'  and a.Obsoleto <> 'S' and a.referencia <> '.' and a.referencia <> 'NR' and a.referencia <> 'NRSC' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) FROM [" & vTabla & "] d3," & lsTablas(iAlm).Tabla_Parseada & " al3 WHERE referencia=a.referencia and al3.actualiza='true' and d3.almacen=al3.codigo and fecha>=" & SDbl(vFiltroFechaINI) & " and fecha<=" & SDbl(vFiltroFechaFIN) & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and ESCANDALLO='FALSE' AND a.ACTUALIZAALMACEN='S' and a.Obsoleto <> 'S'  and a.referencia <> '.' and a.referencia <> 'NR' and a.referencia <> 'NRSC' " & pFiltroAlmacen & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Private Function fnSQLStockCompras(ByVal vTabla As String, pFiltroAlmacen As String, ByVal vAño As String) As String
        Dim vFiltroFechaINI As String = ""
        Dim vFiltroFechaFIN As String = ""

        fnSQLStockCompras = ""

        If vConfig.SistemaFiscalInternacional = True Then
            vFiltroFechaINI = vAño & "0401"
            vFiltroFechaFIN = vAño + 1 & "0331"
        Else
            vFiltroFechaINI = vAño & "0101"
            vFiltroFechaFIN = vAño & "1231"
        End If

        Try

            fnSQLStockCompras = "(select ISNULL(sum(unidades),0) from [" & vTabla & "] dr1," & lsTablas(iAlm).Tabla_Parseada & " al6 WHERE al6.actualiza='true' and dr1.almacen=al6.codigo and FechaRecep>=" & SDbl(vFiltroFechaINI) & " and FechaRecep<=" & SDbl(vFiltroFechaFIN) & " and (AnoPedido ='10' or AnoPedido ='30' or TipoDocu ='R') and referencia=a.referencia and a.actualizaAlmacen='S' and a.obsoleto <> 'S' and a.referencia <> '.' and a.referencia <> 'NR' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidades),0) from [" & vTabla & "] dr2," & lsTablas(iAlm).Tabla_Parseada & " al7 WHERE al7.actualiza='true' and dr2.almacen=al7.codigo and FechaRecep>=" & SDbl(vFiltroFechaINI) & " and FechaRecep<=" & SDbl(vFiltroFechaFIN) & " and (AnoPedido ='20' or AnoPedido ='40') and referencia=a.referencia and a.actualizaAlmacen='S' and a.obsoleto <> 'S' and a.referencia <> '.' and a.referencia <> 'NR' " & pFiltroAlmacen & ")"

        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function

    Private Function fnSQLStockEscandallo(ByVal vTabla As String, pFiltroAlmacen As String, ByVal vAño As String) As String
        Dim vFiltroFechaINI As String = ""
        Dim vFiltroFechaFIN As String = ""

        fnSQLStockEscandallo = ""

        If vConfig.SistemaFiscalInternacional = True Then
            vFiltroFechaINI = vAño & "0401"
            vFiltroFechaFIN = vAño + 1 & "0331"
        Else
            vFiltroFechaINI = vAño & "0101"
            vFiltroFechaFIN = vAño & "1231"
        End If

        Try
            fnSQLStockEscandallo = "(select ISNULL(sum(unidadesDesc),0) FROM [" & vTabla & "] ev1," & lsTablas(iAlm).Tabla_Parseada & " al4 WHERE al4.actualiza='true' and ev1.almacen=al4.codigo and fecha>=" & SDbl(vFiltroFechaINI) & " and fecha<=" & SDbl(vFiltroFechaFIN) & " and (TipoDoc='B' or TipoDoc='C' or TipoDoc='F' or TipoDoc='E' or TipoDoc='T') and RefEscandallo=a.referencia and a.actualizaAlmacen='S'  and a.Obsoleto <> 'S' and a.referencia <> '.' and a.referencia <> 'NR' and a.referencia <> 'NRSC' " & pFiltroAlmacen & ")-(select ISNULL(sum(unidadesDesc),0) FROM [" & vTabla & "] ev2," & lsTablas(iAlm).Tabla_Parseada & " al5 WHERE al5.actualiza='true' and ev2.almacen=al5.codigo and fecha>=" & SDbl(vFiltroFechaINI) & " and fecha<=" & SDbl(vFiltroFechaFIN) & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R') and RefEscandallo=a.referencia and a.actualizaAlmacen='S'  and a.Obsoleto <> 'S' and a.referencia <> '.' and a.referencia <> 'NR' and a.referencia <> 'NRSC' " & pFiltroAlmacen & ")"
        Catch ex As Exception
            sbOnERROR("modStock", ex.ToString)
        End Try

    End Function


    Private Sub PanelPantalla_Boton_OnClick(sender As Object, e As System.EventArgs)
        vCancela_Impresion = True
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 46, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 9, 13)

    End Sub

#End Region

End Class