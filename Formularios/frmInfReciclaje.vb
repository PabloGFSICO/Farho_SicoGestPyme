Public Class frmInfReciclaje

#Region "Declaraciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim peImpr As ePermisosEspeciales
    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vCFam As Short = 0 'familia
    Dim vCUni As Short = 1 'Unidades
    Dim vCKgArt As Short = 2 'kg venta articulo
    Dim vCKgEm As Short = 3 'kg venta embalajes
    Dim vCImp As Short = 4 'total importe
    '=====================================================

    Private Structure strTotal
        Dim TotalUnidades As Double 'total unidades
        Dim TotalArticulo As Double 'total peso articulo
        Dim TotalEmbalaje As Double 'total peso embalaje
        Dim TotalImporte As Double
    End Structure
    Dim vTotalFamilia As strTotal
    Dim vTotalGeneral As strTotal

    Dim vCodFamilia As String = ""
    Dim vRef As String = "" 'referencia para leer los pesos
    Dim vUnidades As Double 'unidades articulo
    Dim vPesoArticulo As Double 'peso del articulo
    Dim vPesoEmbalaje As Double 'peso embalaje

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

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Familia
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"

                If aAlf(vIndice).Text = "*" Then
                    pnDesFamilia.Text = "Todas las familias"
                Else
                    pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesFamilia.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Familia
                vIdxTablaBusca = iFam

                Application.DoEvents()

                Cursor = Cursors.WaitCursor
                AbreForm(frmBusquedaSQL, True)
                frmBusquedaSQL.Dispose()
                Cursor = Cursors.Default

                If vTraspasa <> "" Then
                    aAlf(vIndice).Text = vTraspasa
                    vTraspasa = ""
                    FocoG.Focus()
                Else
                    aAlf(vIndice).Focus()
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

            CentraForm()

            vSalir = False

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

            cargarPaises()

            FocoG.Left = -1000000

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
                If fnDialogoSeleccionaImpresora(7, 2) = True Then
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
            LP.Col(vCFam, 0).Cabecera = "Familia"
            LP.Col(vCFam, 0).Caracteres = 40
            'LP.Col(vCFam, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFam, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(vCUni, 0).Cabecera = "Unidades"
            LP.Col(vCUni, 0).Caracteres = 10
            LP.Col(vCUni, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUni, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUni, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCKgArt, 0).Cabecera = "Articulo"
            LP.Col(vCKgArt, 0).Caracteres = 12
            LP.Col(vCKgArt, 0).Decimales = 3
            LP.Col(vCKgArt, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCKgArt, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCKgEm, 0).Cabecera = "Embalaje"
            LP.Col(vCKgEm, 0).Caracteres = 12
            LP.Col(vCKgEm, 0).Decimales = 3
            LP.Col(vCKgEm, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCKgEm, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCImp, 0).Cabecera = "Importe"
            LP.Col(vCImp, 0).Caracteres = 10
            LP.Col(vCImp, 0).Decimales = vDecimales.TotLineaVenta
            LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCImp, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            '---- Establecer tipo de letra a cada columna de Detalle ----
            Dim vEstilo As New FontStyle

            For c As Integer = 0 To LP.Columnas(0) - 1
                LP.Col(c, 0).FuenteCabecera = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita

                vEstilo = FontStyle.Regular

                If LP.FuentePantalla.Bold Then vEstilo = vEstilo + FontStyle.Bold
                If LP.FuentePantalla.Italic Then vEstilo = vEstilo + FontStyle.Italic

                LP.Col(c, 0).Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, vEstilo)
            Next c
            '------------------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Peso (Kg.)", vCKgArt.ToString.PadLeft(2, "0") & vCKgEm.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia....: " & pnDesFamilia.Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE RECICLAJE"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFam, 0).Detalle = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "nombre", "codigo='" & vCodFamilia & "'")

            If lsTablas(iFam).Status = 4 Then
                LP.Col(vCFam, 0).Detalle = "<SIN FAMILIA>"
            End If

            LP.Col(vCUni, 0).Detalle = vTotalFamilia.TotalUnidades
            LP.Col(vCKgArt, 0).Detalle = vTotalFamilia.TotalArticulo
            LP.Col(vCKgEm, 0).Detalle = vTotalFamilia.TotalEmbalaje
            LP.Col(vCImp, 0).Detalle = vTotalFamilia.TotalImporte

            vTotalGeneral.TotalUnidades = vTotalGeneral.TotalUnidades + vTotalFamilia.TotalUnidades
            vTotalGeneral.TotalArticulo = vTotalGeneral.TotalArticulo + vTotalFamilia.TotalArticulo
            vTotalGeneral.TotalEmbalaje = vTotalGeneral.TotalEmbalaje + vTotalFamilia.TotalEmbalaje
            vTotalGeneral.TotalImporte = vTotalGeneral.TotalImporte + vTotalFamilia.TotalImporte

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroFecha As String = ""
        Dim vFiltroFamilia As String = ""
        Dim filtroPais As String = ""
        Dim vRegArt As DataRow

        '================================
        'SQL PARA LECTURA        
        'select isnull((select nombre from [0002familias] where codigo=a.familia),'<SIN FAMILIA>') as fam, a.familia, sum(a.PesoArticulo*d.unidades) as PesoArticulo, sum(a.PesoEmbalaje*d.unidades) as PesoEmbalaje from [00022019detalle_albaranes] d, [00022019articulos] a where a.referencia=d.referencia group by a.familia HAVING A.FAMILIA='03'
        '================================


        Try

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de reciclaje", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '---- comprobar DATOS --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If

            If aAlf(0).Text = "" Then
                aAlf(0).Text = "*"
                pnDesFamilia.Text = "Todas las familias"
            End If
            '------------------------------------------------

            If aAlf(0).Text <> "*" Then
                vFiltroFamilia = "HAVING a.familia='" & aAlf(0).Text & "'"
            End If



            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroFecha = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            '--------------------------------------------------------------------------------------



            vTotalFamilia.TotalArticulo = 0
            vTotalFamilia.TotalEmbalaje = 0
            vTotalFamilia.TotalUnidades = 0
            vTotalFamilia.TotalImporte = 0
            vTotalGeneral.TotalArticulo = 0
            vTotalGeneral.TotalEmbalaje = 0
            vTotalGeneral.TotalUnidades = 0
            vTotalGeneral.TotalImporte = 0

            vCodFamilia = ""
            vRef = ""



            '=====================================================================================================
            'Crear SQL para la lectura            
            '=====================================================================================================
            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), Idet)

            'select d.REFERENCIA,a.familia, sum(unidades) as unidades from [00012019DETALLE_ALBARANES] d, [00012019articulos] a where a.referencia=d.referencia and  Fecha>=20190101 And Fecha<=20190612 GROUP BY a.familia, d.referencia order by a.familia,d.referencia
            'Dim vSQL_FiltroClientes As String = "d.cliente IN (select codigo from " & lsTablas(iCli).Tabla_Parseada & " where PAIS='ES' and ExentoReciclaje='false')"
            'vSQL_FiltroClientes = $"d.cliente IN (select codigo from {lsTablas(iCli).Tabla_Parseada} WHERE ExentoReciclaje='false')"
            'Dim vFiltroAbonos As String = "(d.TipoDoc<>'A' and d.TipoDoc<>'D' and d.TipoDoc<>'R')"

            filtroPais = $"(d.TipoDoc+d.Serie+d.Numero) IN (select (TipoDoc+Serie+Numero) from {lsTablas(Icab).Tabla_Parseada} WHERE pais='{aCbo(0).SelectedValue.ToString}')"

            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaDet As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla) & "]"
                Dim vTablaArt As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla) & "]"

                If fnExisteTabla(vTablaDet) = True Then 'Comprobar si existe la tabla

                    vSQL = "Select  d.referencia,a.familia, d.TipoDoc, sum(unidades) As Unidades, sum(TotalLinea) as TotalImporte FROM " & vTablaDet & " d, " & vTablaArt & " a where a.referencia=d.referencia AND " & vFiltroFecha & " AND " & filtroPais & " group by a.familia,d.referencia,d.TipoDoc " & vFiltroFamilia & " ORDER BY a.familia,d.referencia"

                    Try
                        lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                        If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                            Do Until lsTablasLocal(iAux1).Lector.Read = False
                                If vRef = "" And vCodFamilia = "" Then
                                    vRef = lsTablasLocal(iAux1).Lector("referencia")
                                    vCodFamilia = lsTablasLocal(iAux1).Lector("familia")
                                End If

                                If vRef <> lsTablasLocal(iAux1).Lector("referencia") Then 'comprobar si cambia la referencia (para leer los pesos)
                                    If vCodFamilia <> lsTablasLocal(iAux1).Lector("familia") Then 'comprobar si cambia la familia (para imprimir)
                                        sbDetalle()
                                        vCodFamilia = lsTablasLocal(iAux1).Lector("familia")
                                        vTotalFamilia.TotalArticulo = 0
                                        vTotalFamilia.TotalEmbalaje = 0
                                        vTotalFamilia.TotalUnidades = 0
                                        vTotalFamilia.TotalImporte = 0
                                    End If

                                    vRef = lsTablasLocal(iAux1).Lector("referencia")
                                    vPesoArticulo = 0
                                    vPesoEmbalaje = 0
                                    vUnidades = 0
                                    If vRef <> "" And vRef <> "." Then
                                        vSQL = "Select PesoArticulo,PesoEmbalaje FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia='" & vRef & "'"
                                        vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                                        If IsNothing(vRegArt) = False Then
                                            vPesoArticulo = vRegArt("PesoArticulo")
                                            vPesoEmbalaje = vRegArt("PesoEmbalaje")
                                            vUnidades = lsTablasLocal(iAux1).Lector("unidades")
                                        End If
                                    End If
                                End If

                                '---- comprobar Abonos ------------                    
                                If lsTablasLocal(iAux1).Lector("TipoDoc") = "A" Or lsTablasLocal(iAux1).Lector("TipoDoc") = "D" Or lsTablasLocal(iAux1).Lector("TipoDoc") = "R" Then
                                    vTotalFamilia.TotalArticulo = vTotalFamilia.TotalArticulo - (vPesoArticulo * lsTablasLocal(iAux1).Lector("unidades"))
                                    vTotalFamilia.TotalEmbalaje = vTotalFamilia.TotalEmbalaje - (vPesoEmbalaje * lsTablasLocal(iAux1).Lector("unidades"))
                                    vTotalFamilia.TotalUnidades = vTotalFamilia.TotalUnidades - lsTablasLocal(iAux1).Lector("unidades")
                                    vTotalFamilia.TotalImporte = vTotalFamilia.TotalImporte - lsTablasLocal(iAux1).Lector("totalImporte")
                                Else
                                    vTotalFamilia.TotalArticulo = vTotalFamilia.TotalArticulo + (vPesoArticulo * lsTablasLocal(iAux1).Lector("unidades"))
                                    vTotalFamilia.TotalEmbalaje = vTotalFamilia.TotalEmbalaje + (vPesoEmbalaje * lsTablasLocal(iAux1).Lector("unidades"))
                                    vTotalFamilia.TotalUnidades = vTotalFamilia.TotalUnidades + lsTablasLocal(iAux1).Lector("unidades")
                                    vTotalFamilia.TotalImporte = vTotalFamilia.TotalImporte + lsTablasLocal(iAux1).Lector("totalImporte")
                                End If
                                '-----------------------------------

                                If vCancela_Impresion = True Then Exit Do
                            Loop
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try
                End If
            Next

            sbDetalle() 'imprimir ultima familia acumulada
            '=====================================================================================================



            If LP.HojasTotales > 0 Then
                '---- Total ----
                LP.Totales.ColumnasTotal = vCUni & "|" & vCKgArt & "|" & vCKgEm & "|" & vCImp
                LP.Totales.Detalle = Format(vTotalGeneral.TotalUnidades) & "|" & Format(vTotalGeneral.TotalArticulo) & "|" & Format(vTotalGeneral.TotalEmbalaje) & "|" & Format(vTotalGeneral.TotalImporte)
                LP.Totales.TotTexto = "Total: "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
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

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))

    End Sub

    Private Sub FocoG_GotFocus(sender As Object, e As EventArgs) Handles FocoG.GotFocus
        oBotonera.Botones(0).Focus()
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 17, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 23)

    End Sub

    Private Sub cargarPaises()

        '==========================================================================================
        'CARGAR COMBO 'PAISES'
        '==========================================================================================
        aCbo(0).Items.Clear()
        aCbo(0).Items.Add("(Seleccionar Pais)")
        Dim vDSet As New DataSet
        vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
        aCbo(0).DataSource = vDSet.Tables(0)
        aCbo(0).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
        aCbo(0).ValueMember = "Codigo" 'Campo del valor a guardar                        
        vDSet.Dispose()
        '==========================================================================================

    End Sub

#End Region

End Class