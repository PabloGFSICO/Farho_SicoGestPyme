Public Class frmInfMoviLotes
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQL As String = ""
    Dim vTituloAlmacen As String

    '---- Columnas ----
    Dim vCref As Short = 0
    Dim vCdes As Short = 1
    Dim vCLot As Short = 2
    Dim vCIni As Short = 3
    Dim vCuCoE As Short = 4
    Dim vCUCoS As Short = 5
    Dim vCUniE As Short = 6
    Dim vCUniS As Short = 7
    Dim vCUdif As Short = 8
    '------------------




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
                aAlf(0).Text = "" : pnDesReferencia.Text = "( * ) = Todas las Referencia"
                aAlf(1).Text = "" : pnDesLote.Text = "( * ) = Todos los Lotes"
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'referencia
                If aAlf(vIndice).FocoSiguiente <> aAlf(1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then
                    aAlf(vIndice).Text = "*"
                    pnDesReferencia.Text = "( * ) = Todas las Referencias"
                End If

                If aAlf(vIndice).Text.Substring(0, 1) <> "*" Then
                    pnDesReferencia.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iArt).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

            Case 1 'lote
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then
                    aAlf(vIndice).Text = "*"
                    pnDesLote.Text = "( * ) = Todos los Lotes"
                End If

                If aAlf(vIndice).Text.Substring(0, 1) <> "*" Then
                    pnDesLote.Text = fnValidaFecha(lsTablas(iLot).Leer_Registro_Libre(lsTablas(iLot).Tabla, "FechaCad", "Referencia='" & aAlf(0).Text & "' and Lote='" & aAlf(vIndice).Text & "'"), SentidoFecha.F_Leer)
                    If lsTablas(iLot).Status = 4 Then
                        pnDesLote.Text = "( * ) = Todos los Lotes"
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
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
                    vFiltroBusca = "Trazabilidad='S'"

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



                Case 1 'lote
                    vIdxTablaBusca = iLot
                    vFiltroBusca = "a.Referencia='" & aAlf(0).Text & "'"
                    vRefeLote = aAlf(0).Text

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
            LP.MaximoNumeroColumnas = 9
            LP.Columnas(0) = 9

            '---- Cargo los textos ----------------------------

            LP.Col(vCref, 0).Cabecera = "Referencia"
            LP.Col(vCref, 0).Caracteres = 20
            LP.Col(vCref, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(vCref, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCdes, 0).Cabecera = "Descripción"
            LP.Col(vCdes, 0).Caracteres = 50
            LP.Col(vCdes, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(vCdes, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(vCLot, 0).Cabecera = "Lote"
            LP.Col(vCLot, 0).Caracteres = 15
            LP.Col(vCLot, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(vCLot, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(vCIni, 0).Cabecera = "Stock.Ini."
            LP.Col(vCIni, 0).Caracteres = 10
            LP.Col(vCIni, 0).Decimales = vDecimales.Unidades
            LP.Col(vCIni, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIni, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            LP.Col(vCuCoE, 0).Cabecera = "Entradas"
            LP.Col(vCuCoE, 0).Caracteres = 10
            LP.Col(vCuCoE, 0).Decimales = vDecimales.Unidades
            LP.Col(vCuCoE, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCuCoE, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCUCoS, 0).Cabecera = "Salidas"
            LP.Col(vCUCoS, 0).Caracteres = 10
            LP.Col(vCUCoS, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUCoS, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUCoS, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            LP.Col(vCUniE, 0).Cabecera = "Ventas"
            LP.Col(vCUniE, 0).Caracteres = 10
            LP.Col(vCUniE, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUniE, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUniE, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCUniS, 0).Cabecera = "Abonos"
            LP.Col(vCUniS, 0).Caracteres = 10
            LP.Col(vCUniS, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUniS, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUniS, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCUdif, 0).Cabecera = "Diferencia"
            LP.Col(vCUdif, 0).Caracteres = 10
            LP.Col(vCUdif, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUdif, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUdif, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha


            'Segunda cabecera
            LP.SegundaCabecera(0, "COMPRAS|VENTAS", vCuCoE.ToString.PadLeft(2, "0") & vCUCoS.ToString.PadLeft(2, "0") & "|" & vCUniE.ToString.PadLeft(2, "0") & vCUniS.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Referencia.: " & IIf(aAlf(0).Text.Substring(0, 1) = "*", pnDesReferencia.Text, aAlf(0).Text & "  " & pnDesReferencia.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Lote.......: " & IIf(aAlf(1).Text.Substring(0, 1) = "*", pnDesLote.Text, aAlf(1).Text & "  " & pnDesLote.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE LOTES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()
        Dim vSumaCompras As Double = 0
        Dim vSumaVentas As Double = 0
        Dim vDife As Double = 0

        Try
            Application.DoEvents()

            vSumaCompras = lsTablas(iAux1).Lector("SumaEntradas") - lsTablas(iAux1).Lector("SumaSalidas")
            vSumaVentas = lsTablas(iAux1).Lector("SumaVentas") - lsTablas(iAux1).Lector("SumaAbonos")

            If vSumaCompras = vSumaVentas Then Exit Sub

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCref, 0).Detalle = lsTablas(iAux1).Lector("Referencia")
            LP.Col(vCdes, 0).Detalle = lsTablas(iAux1).Lector("Descripcion")
            LP.Col(vCLot, 0).Detalle = lsTablas(iAux1).Lector("Lote")
            LP.Col(vCIni, 0).Detalle = lsTablas(iAux1).Lector("Stockinicial")
            LP.Col(vCuCoE, 0).Detalle = lsTablas(iAux1).Lector("Sumaentradas")
            LP.Col(vCUCoS, 0).Detalle = lsTablas(iAux1).Lector("Sumasalidas")
            LP.Col(vCUniE, 0).Detalle = lsTablas(iAux1).Lector("Sumaventas")
            LP.Col(vCUniS, 0).Detalle = lsTablas(iAux1).Lector("Sumaabonos")

            vDife = lsTablas(iAux1).Lector("Stockinicial") + vSumaCompras - vSumaVentas

            LP.Col(vCUdif, 0).Detalle = vDife

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQLDescripcion As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),'') as Descripcion"

        Dim vFiltroLote As String = ""
        Dim vFiltroLoteVta As String = ""
        Dim vFiltroLoteCompra As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vDesdeFecha As String = ""
        Dim vHastaFecha As String = ""
        Dim vTablaVentas As String = fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla)
        Dim vTablaCompras As String = fnQuitarEmpresaAñoTabla(lsTablas(iDRec).Tabla)


        Application.DoEvents()

        Try
            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            fnCrearTablaIntermedia(strIntermedias.tABlOTES)


            If aAlf(0).Text.Substring(0, 1) = "*" Then aAlf(1).Text = ""
            If aAlf(1).Text = "" Then aAlf(1).Text = "*" : pnDesLote.Text = "( * ) = Todos los Lotes"

            If aAlf(1).Text.Substring(0, 1) = "*" Then
                vFiltroLote = " Where Lote<>''"
            Else
                vFiltroLote = " Where Lote='" & aAlf(1).Text & "'"
            End If

            If aAlf(0).Text.Substring(0, 1) = "*" Then
                vFiltroLote = ""
            Else
                vFiltroLote = vFiltroLote & " and Referencia='" & aAlf(0).Text & "'"
            End If


            '=====================================================================================================
            'LEER DATOS
            '=====================================================================================================

            vDesdeFecha = fnRight(aFec(0).Text, 4)
            vHastaFecha = fnRight(aFec(1).Text, 4)

            fnAbreTablaAux(iAux1, iABCLOTES, Me.Name)

            Dim Inicial As Boolean = True

            For i As Integer = vDesdeFecha To vHastaFecha

                If fnExisteTabla(fnComponerNombreTabla(vTablaCompras, i.ToString)) = True Then 'Comprobar si existe la tabla
                    Dim vSQLEntradas As String = "(Select isnull(SUM(UNidades),0) FROM [" & fnComponerNombreTabla(vTablaCompras, i.ToString) & "]  where Referencia=l.Referencia And lote=l.Lote And FechaRecep>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And FechaRecep<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " And (TipoDocu='R' or AnoPedido='10' or AnoPedido='30'))"
                    Dim vSQLSalidas As String = "(SELECT isnull(SUM(UNidades),0) FROM [" & fnComponerNombreTabla(vTablaCompras, i.ToString) & "]  where Referencia=l.Referencia and lote=l.Lote and FechaRecep>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and FechaRecep<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " and (AnoPedido='20' or AnoPedido='40'))"
                    Dim vSQLVentas As String = "(SELECT isnull(SUM(UNidades),0) FROM [" & fnComponerNombreTabla(vTablaVentas, i.ToString) & "]  where Referencia=l.Referencia and lote=l.Lote and fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " and (TipoDoc='B' or TipoDoc='C' or TipoDoc='E' or TipoDoc='F' or TipoDoc='T'))"
                    Dim vSQLAbonos As String = "(SELECT isnull(SUM(UNidades),0) FROM [" & fnComponerNombreTabla(vTablaVentas, i.ToString) & "] where Referencia=l.Referencia and lote=l.Lote and fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " and (TipoDoc='A' or TipoDoc='D' or TipoDoc='R'))"
                    Dim vSQLStockInicial As String = fnSQLStockInicialLotes("referencia=l.referencia and lote=l.lote")
                    Dim vSQL1 As String = "Select Referencia,(Select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=l.Referencia) As Descripcion, Lote, " & vSQLEntradas & " as Entradas , " & vSQLSalidas & " as Salidas, " & vSQLVentas & " as Ventas, " & vSQLAbonos & " as Abonos "

                    If i = vDesdeFecha Then
                        vSQL1 = vSQL1 & ", " & vSQLStockInicial & " AS StockInicial"
                    Else
                        vSQL1 = vSQL1 & ",'0'"
                    End If

                    vSQL1 = vSQL1 & " FROM " & lsTablas(iLot).Tabla_Parseada & " L " & vFiltroLote & "  order by  Referencia,Lote"

                    vSQL = "INSERT INTO " & lsTablas(iAux1).Tabla_Parseada & " (referencia, Descripcion, Lote, Entradas, Salidas, Ventas, Abonos, Stock_Inicial) " & vSQL1
                    If lsTablas(iAux1).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbGrabarSQLlog(lsTablas(iAux1), Name, "[vSQL=" & vSQL & "]")
                        MsgBox("Error al Grabar Seguimiento de Lotes" & vbCrLf & lsTablas(iAux1).ErrorMsg, MsgBoxStyle.Critical)
                    End If

                End If
            Next i


            '=====================================================================================================


            ' Leo el fichero intermedio
            vSQL = "select referencia,lote,Descripcion,isnull(sum(entradas),0) as sumaEntradas,isnull(sum(salidas),0) as sumaSalidas,isnull(sum(ventas),0) as sumaVentas,isnull(sum(abonos),0) as SumaAbonos,isnull(sum(Stock_Inicial ),0) as StockInicial from " & lsTablas(iAux1).Tabla_Parseada & "group by Referencia,Lote,Descripcion order by  Referencia,Lote"



            lsTablas(iAux1).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Try
                    Do Until lsTablas(iAux1).Lector.Read = False
                        sbDetalle()
                        If vCancela_Impresion = True Then Exit Do
                    Loop
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try
            End If



            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablas(iAux1))

    End Sub


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 21)

    End Sub

#End Region

End Class