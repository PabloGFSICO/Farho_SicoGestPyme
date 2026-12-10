Public Class frmLibroMovimientosClientes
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
    Dim vCFec As Short = 0
    Dim vCCli As Short = 1
    Dim vCLot As Short = 2
    Dim vCFCad As Short = 3
    Dim vCDoc As Short = 4
    Dim vCUniE As Short = 5
    Dim vCUniR As Short = 6
    '------------------

    Dim vTotalEntregas As Double = 0
    Dim vTotalRecogidas As Double = 0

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
                aAlf(0).Text = "" : pnDesReferencia.Text = ""
                aAlf(1).Text = "" : pnDesLote.Text = "( * ) = Todos los Lotes"
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'referencia
                If aAlf(vIndice).FocoSiguiente <> aAlf(1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                pnDesReferencia.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Focus() : Exit Sub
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
                    vFiltroBusca = "Referencia='" & aAlf(0).Text & "'"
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
            LP.MaximoNumeroColumnas = 7
            LP.Columnas(0) = 7

            '---- Cargo los textos ----------------------------
            LP.Col(vCFec, 0).Cabecera = "Fecha"
            LP.Col(vCFec, 0).Caracteres = 10
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCCli, 0).Cabecera = "Cliente"
            LP.Col(vCCli, 0).Caracteres = 40
            LP.Col(vCCli, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(vCCli, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            If aAlf(1).Text.Substring(0, 1) = "*" Then
                LP.Col(vCLot, 0).Cabecera = "Lote"
                LP.Col(vCLot, 0).Caracteres = 15
                LP.Col(vCLot, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
                LP.Col(vCLot, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

                LP.Col(vCFCad, 0).Cabecera = "F.Caducidad"
                LP.Col(vCFCad, 0).Caracteres = 10
                LP.Col(vCFCad, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
                LP.Col(vCFCad, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            Else
                LP.Col(vCLot, 0).Cabecera = ""
                LP.Col(vCLot, 0).Caracteres = 0
                LP.Col(vCFCad, 0).Cabecera = ""
                LP.Col(vCFCad, 0).Caracteres = 0
            End If

            LP.Col(vCDoc, 0).Cabecera = "Documento"
            LP.Col(vCDoc, 0).Caracteres = 15
            LP.Col(vCDoc, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(vCDoc, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(vCUniE, 0).Cabecera = "Ventas"
            LP.Col(vCUniE, 0).Caracteres = 10
            LP.Col(vCUniE, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUniE, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUniE, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCUniR, 0).Cabecera = "Abonos"
            LP.Col(vCUniR, 0).Caracteres = 10
            LP.Col(vCUniR, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUniR, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUniR, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            'Segunda cabecera
            LP.SegundaCabecera(0, "Cantidad", vCUniE.ToString.PadLeft(2, "0") & vCUniR.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Referencia.: " & aAlf(0).Text & " - " & pnDesReferencia.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Lote.......: " & IIf(aAlf(1).Text.Substring(0, 1) = "*", pnDesLote.Text, aAlf(1).Text & "  " & pnDesLote.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE MOVIMIENTOS" & "|" & "DE LOTES CON CLIENTES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFec, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer)
            LP.Col(vCCli, 0).Detalle = lsTablas(iAux1).Lector("cliente") & "-" & lsTablas(iAux1).Lector("NombreCli")

            If aAlf(1).Text.Substring(0, 1) = "*" Then
                LP.Col(vCLot, 0).Detalle = lsTablas(iAux1).Lector("lote")
                LP.Col(vCFCad, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("fechaCaducidad"), SentidoFecha.F_Leer)
            Else
                LP.Col(vCLot, 0).Detalle = ""
                LP.Col(vCFCad, 0).Detalle = ""
            End If

            LP.Col(vCDoc, 0).Detalle = lsTablas(iAux1).Lector("NDocumento")
            LP.Col(vCUniE, 0).Detalle = lsTablas(iAux1).Lector("Entregas")
            LP.Col(vCUniR, 0).Detalle = lsTablas(iAux1).Lector("Recogidas")

            vTotalEntregas = vTotalEntregas + lsTablas(iAux1).Lector("Entregas")
            vTotalRecogidas = vTotalRecogidas + lsTablas(iAux1).Lector("Recogidas")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQLNombreCliente As String = "isnull((select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=d.cliente),'') as NombreCli"
        Dim vFiltroLote As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vDesdeFecha As String = ""
        Dim vHastaFecha As String = ""
        Dim vTablaVentas As String = fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla)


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

            vTotalEntregas = 0 : vTotalRecogidas = 0
            If aAlf(1).Text = "" Then aAlf(1).Text = "*" : pnDesLote.Text = "( * ) = Todos los Lotes"

            If aAlf(1).Text.Substring(0, 1) = "*" Then
                vFiltroLote = "Trazabilidad='true' and Lote<>''"
            Else
                vFiltroLote = "Trazabilidad='true' and Lote='" & aAlf(1).Text & "'"
            End If

            vFiltroLote = vFiltroLote & " and Referencia='" & aAlf(0).Text & "'"


            '=====================================================================================================
            'LEER DATOS
            '=====================================================================================================

            vDesdeFecha = fnRight(aFec(0).Text, 4)
            vHastaFecha = fnRight(aFec(1).Text, 4)
            fnAbreTablaAux(iAux2, iEVta, Me.Name)


            For i As Integer = vDesdeFecha To vHastaFecha

                If fnExisteTabla(fnComponerNombreTabla(vTablaVentas, i.ToString)) = True Then 'Comprobar si existe la tabla

                    vSQL = "SELECT Escandallo,Referencia,FECHA,CLIENTE," & vSQLNombreCliente & ",LOTE,FECHACADUCIDAD,(TIPODOC+'-'+SERIE+'-'+LETRASERIE+'/'+NUMERO) AS NDocumento,isnull((select sum(unidades) FROM [" & fnComponerNombreTabla(vTablaVentas, i.ToString) & "] where tipodoc=d.tipodoc and serie=d.serie and numero=d.numero and lote=d.lote and escandallo=d.escandallo and (tipodoc='B' or tipodoc='C' or tipodoc='E' or tipodoc='F' or tipodoc='T')),0) as Entregas, isnull((select sum(unidades) FROM [" & fnComponerNombreTabla(vTablaVentas, i.ToString) & "] where tipodoc=d.tipodoc and serie=d.serie and numero=d.numero and lote=d.lote and escandallo=d.escandallo and  (tipodoc='A' or tipodoc='D' or tipodoc='R')),0) as Recogidas from [" & fnComponerNombreTabla(vTablaVentas, i.ToString) & "] d where fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " and fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " and " & vFiltroLote & " group by Escandallo,Referencia,FECHA,CLIENTE,LOTE,FECHACADUCIDAD,TIPODOC,SERIE,LETRASERIE,NUMERO order by Fecha"

                    fnAbreTablaAux(iAux1, Idet, Me.Name)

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

                    lsTablas(iAux1).Lector_Cerrar()
                End If
            Next i

            '=====================================================================================================

            If LP.HojasTotales > 0 Then
                LP.Totales.ColumnasTotal = vCUniE.ToString.PadLeft(2, "0") & "|" & vCUniR.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = vTotalEntregas & "|" & vTotalRecogidas
                LP.Totales.ColumnaTexto = vCDoc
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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 12)

    End Sub

#End Region

End Class