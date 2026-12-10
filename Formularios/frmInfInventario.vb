Public Class frmInfInventario
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Pro As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vCompara As String = "" 'para controlar el cambio            
    Dim vCompara2 As String = ""
    Dim vStock As Double = 0

    '=====================================================
    'Indices de las columnas
    '=====================================================
    Dim vCRef As Short = 0 'Referencia
    Dim vCRefPro As Short = 1 'Referencia Proveedor
    Dim vCDes As Short = 2 'Descripción
    Dim vCUni As Short = 3 'Unidades
    Dim vCStV As Short = 4 'stock virtual
    Dim vCStFab As Short = 5 'stock fabricado en otras referencias
    Dim vCCto As Short = 6 'Precio Costo
    Dim vCImp As Short = 7 'Importe valorado Costo
    Dim vCPVP As Short = 8 'Precio venta
    Dim vCImpPVP As Short = 9 'valor precio venta
    Dim vCSit As Short = 10 'Situación (V=Vivo / D=Descanso / M=Muerto / O=Obsoleto)
    '=====================================================

    Dim vTituloAlmacen As String
    Dim CambiaTexto As Boolean
    Dim SumaAnterior As Boolean
    Dim CompruebaCampo As String
    Dim L1 As String
    Dim PrecioMedio As Double, PrecioVenta As Double
    Dim Tot1 As Double 'Total general (Precio Medio)
    Dim Tot2 As Double 'Total general (Precio venta)

    Dim CantidadAlmacen As Double
    Dim Situacion As String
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



    Private Sub frmModificaPrecios_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                pnDesFamilia.Text = "( ********** = Todas las Familias )"
            Case 1
                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
                pnDesFamiliaPro.Text = "( ********** = Todas las Familias )"
            Case 2
                pnDesFamiliaPro.Text = "( ********** = Todas las Familias )"
        End Select
    End Sub


    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Familia
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "**********"

                If aAlf(vIndice).Text <> "**********" Then
                    pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesFamilia.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If


            Case 1 'Proveedor                
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text <> "*****" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesProveedor.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If


            Case 2 'Familia por Proveedor
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "**********"
                If aAlf(vIndice).Text <> "**********" Then
                    pnDesFamiliaPro.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesFamiliaPro.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If
        End Select

    End Sub


    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        If vIndice = 2 Then 'Familia por Proveedor
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = False
                aChk(0).Focus()
            End If
        End If

    End Sub


    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0, 2 'Familia
                vIdxTablaBusca = iFam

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



            Case 1 'Proveedor
                If Not peF2Pro.Acceso Then
                    MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                    Exit Sub
                End If

                If peF2Pro.Email Then
                    sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                End If

                vIdxTablaBusca = iPro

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
        End Select

    End Sub


#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Select Case vIndice
            Case 0 'impresora
                LP.Pantalla = False

            Case 1 'pantalla
                LP.Pantalla = True

            Case 2 ' Fin                
                Me.Close()
                Exit Sub
        End Select



        Select Case Tab.SelectedIndex
            Case 0 'Familia
                sbLecturaFamilia(True)

            Case 1 'Proveedor
                sbLecturaProveedor()

            Case 2 'por articulo
                sbLecturaFamilia(False)
        End Select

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
            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------

            sbMirarPermisosEspeciales() 'lopd

            sbInicializacionListado(LP)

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

            pnDesFamilia.Text = "( ********** = Todas las Familias )"
            pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
            pnDesFamiliaPro.Text = "( ********** = Todas las Familias )"
            pnDesFamiliaPro.Text = "( ********** = Todas las Familias )"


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



#Region "List Check Box"

    Private Sub lstAlmacenes_LostFocus(sender As Object, e As System.EventArgs) Handles lstAlmacenes.LostFocus
        lstAlmacenes.ClearSelected()
    End Sub

#End Region



#Region "LP"

    Private Sub LP_AntesSaltoPagina() Handles LP.AntesSaltoPagina

        sbImprimirSubTotal()

        LineasInformacion()

    End Sub

    Private Sub LP_DespuesSaltoPagina() Handles LP.DespuesSaltoPagina
        'If Not SumaAnterior Then SumaAnterior = True : Exit Sub

        If SumaAnterior = False Then SumaAnterior = True : Exit Sub

        If aOpt(2).Checked = False Then
            LP.Totales.Linea = False
            LP.Totales.TotTexto = "Suma Anterior..."
            LP.ImprimeTotal(0)
        End If

    End Sub

    Private Sub LP_FinalListado() Handles LP.FinalListado
        aChk(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 14) = True Then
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



#Region "Opt"

    Private Sub Opt_Click(sender As Object, e As System.EventArgs) Handles Me.aOpt_SicoOption_Click

        aChk(3).Enabled = aOpt(2).Checked
        aChk(4).Enabled = aOpt(2).Checked

        If aOpt(2).Checked = False Then
            aChk(3).Checked = False
            aChk(4).Checked = False
        End If

    End Sub

#End Region



#Region "Tabs"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Select Case Tab.SelectedIndex
            Case 0 'Por Familia
                aAlf(0).Focus()

            Case 1 'Por Proveedor                
                aAlf(1).Focus()
        End Select

    End Sub

#End Region



    '=========================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnSituacion(pFechaCompra As Integer, pFechaVenta As Integer) As String
        '(DIAS DESDE LA ULTIMA COMPRA O VENTA)
        'V =Vivo (<30 dias)
        'D = Descanso (>=30 y <60)
        'M = Muerto (>=60 y <365)
        'O = Obsoleto (>=365)

        Dim vDiasCompra As Integer = 365 'dias desde la ultima compra
        Dim vDiasVenta As Integer = 365 'dias desde la ultima venta

        fnSituacion = "O"



        If pFechaCompra = 0 Then pFechaCompra = 20000101
        If pFechaVenta = 0 Then pFechaVenta = 20000101



        If IsDate(fnValidaFecha(pFechaCompra, SentidoFecha.F_Leer)) = False Then Exit Function
        If IsDate(fnValidaFecha(pFechaVenta, SentidoFecha.F_Leer)) = False Then Exit Function



        Try
            'If pFechaCompra = 0 And pFechaVenta = 0 Then Exit Function

            '====================================================================
            'CALCULAR DIAS DESDE LA ULTIMA COMPRA
            '====================================================================
            If pFechaCompra > 0 Then
                vDiasCompra = DateDiff("d", fnValidaFecha(pFechaCompra, SentidoFecha.F_Leer), Now.Date)
            End If
            '====================================================================



            '====================================================================
            'CALCULAR DIAS DESDE LA ULTIMA VENTA
            '====================================================================
            If pFechaVenta > 0 Then
                vDiasVenta = DateDiff("d", fnValidaFecha(pFechaVenta, SentidoFecha.F_Leer), Now.Date)
            End If
            '====================================================================



            '====================================================================
            'COMPROBAR SITUACION
            '====================================================================
            If vDiasCompra < 30 Or vDiasVenta < 30 Then
                fnSituacion = "V" 'VIVO
                Exit Function
            End If

            If (vDiasCompra >= 30 And vDiasCompra < 60) Or (vDiasVenta >= 30 And vDiasVenta < 60) Then
                fnSituacion = "D" 'DESCANSO
                Exit Function
            End If

            If (vDiasCompra >= 60 And vDiasCompra < 365) Or (vDiasVenta >= 60 And vDiasVenta < 365) Then
                fnSituacion = "M" 'MUERTO
                Exit Function
            End If

            If vDiasCompra >= 365 Or vDiasVenta >= 365 Then
                fnSituacion = "O" 'OBSOLETO
                Exit Function
            End If
            '====================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnStockVirtual(pReferencia As String, pStockActual As Double) As Double
        Dim vRecibir As Double = 0 'stock pendiente de recibir
        Dim vServir As Double = 0 'stock pendiente de servir
        Dim vFabricar As Double = 0 'stock pendiente de fabricar
        Dim vReservado As Double = 0 'stock reservado para fabricación
        Dim vVirtual As Double = 0

        fnStockVirtual = 0

        Try

            vRecibir = fnPendienteRecibir(pReferencia) 'stock pendiente de recibir
            vServir = fnPendienteServir(pReferencia) 'stock pendiente de servir
            vFabricar = fnPendienteFabricar(pReferencia) 'stock pendiente de fabricar (Pedidos enviados a fabricacion sin orden generada 'Estado=3' + Ordenes fabricacion pendientes estados: P, L, E)
            vReservado = fnReservadoFabricacion(pReferencia) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E)
            vVirtual = pStockActual + vRecibir - vServir + vFabricar - vReservado

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        fnStockVirtual = vVirtual

    End Function

    Private Function fnStockFabricado(pReferencia As String) As Double
        Dim vTotalStock As Double = 0 'stock de los almacenes seleccionados
        Dim vStockAlmacen As Double = 0 'stock de almacen

        fnStockFabricado = 0

        Try

            '=====================================================================================================
            'LEER STOCK EN PRODUCTOS FABRICADOS
            '=====================================================================================================            
            fnAbreTablaAux(iAux1, iEArt, Me.Name)

            '---- Almacenes -------------------            
            For i As Short = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    Dim vSQLActual As String = fnSQLStockActual(" AND Almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'", " AND Origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'", " AND Destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'", False, "")
                    vSQL = "SELECT a.actualizaalmacen, e.referencia, e.cantidad," & vSQLActual & " as Actual FROM " & lsTablas(iAux1).Tabla_Parseada & " e, " & lsTablas(iArt).Tabla_Parseada & " a where e.referencia=a.referencia and e.refEscandallo='" & pReferencia & "' ORDER BY referencia"

                    lsTablas(iAux1).Lector_Cargar(vSQL)

                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            vStockAlmacen = lsTablas(iAux1).Lector("actual")
                            If vStockAlmacen <> 0 Then
                                vTotalStock = vTotalStock + (vStockAlmacen * lsTablas(iAux1).Lector("cantidad")) 'stock actual * cantidad de escandallo
                            End If
                        Loop
                    End If
                End If
            Next
            '-------------------------------------------
            '=====================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        fnStockFabricado = vTotalStock

    End Function

#End Region



#Region "Procedimientos"

    Sub LineasInformacion()
        Dim vIdx As Integer = 0 'Indice texto parametros
        Dim vOrden As String = ""
        Dim vSituacion As String = ""
        Dim DesFami As String = ""
        Dim Desprove As String = ""

        Select Case Tab.SelectedIndex
            Case 0 'Por Familia
                If aOpt(0).Checked = True Then
                    vOrden = "Familia, Referencia"
                Else
                    vOrden = "Familia, Descripción"
                End If
                '  If vSQLLectura("Familia").ToString.Trim <> "" Then Stop
                lsTablas(iFam).GetEqual("Codigo='" & vSQLLectura("Familia") & "'")
                If lsTablas(iFam).Status = 0 Then
                    DesFami = vSQLLectura("Familia") & " - " & lsTablas(iFam).Fila("Nombre")
                Else
                    DesFami = vSQLLectura("Familia") & " - Familia no Existe"
                End If

                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Familia...: " & DesFami, "0000000000", "Consolas", "08SNN")
                vIdx = vIdx + 1

            Case 1 'Por Proveedor
                If aOpt(0).Checked = True Then
                    vOrden = "Proveedor, Familia, Referencia"
                Else
                    vOrden = "Proveedor, Familia, Descripción"
                End If

                lsTablas(iPro).GetEqual("Codigo='" & vSQLLectura("Proveedor") & "'")
                If lsTablas(iPro).Status = 0 Then
                    Desprove = vSQLLectura("Proveedor") & " - " & lsTablas(iPro).Fila("NombreComercial")
                Else
                    Desprove = vSQLLectura("Proveedor") & " - Proveedor no Existe"
                End If

                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Proveedor.: " & Desprove, "0000000000", "Consolas", "08SNN")
                vIdx = vIdx + 1
                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Familia...: " & IIf(aAlf(2).Text.Substring(0, 1) = "*", pnDesFamiliaPro.Text, aAlf(2).Text & " - " & pnDesFamiliaPro.Text), "0000000000", "Consolas", "08SNN")
                vIdx = vIdx + 1

            Case 2 'POR ARTICULO
                If aOpt(0).Checked = True Then
                    vOrden = "Referencia"
                Else
                    vOrden = "Descripción"
                End If

        End Select

        LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Orden.....: " & vOrden, "0000000000", "Consolas", "08SNN")
        vIdx = vIdx + 1
        LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Almacén...: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")
        vIdx = vIdx + 1

        If aOpt(7).Checked = True Then 'Solo artículos con existencias
            LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Mostrados.: Solo artículos con existencias", "0000000000", "Consolas", "08SNN")
            vIdx = vIdx + 1
        End If

        If aOpt(8).Checked = True Then 'Solo artículos sin existencias
            LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Mostrados.: Solo artículos sin existencias", "0000000000", "Consolas", "08SNN")
            vIdx = vIdx + 1
        End If

        '---- Situación -----------------------------
        If aOpt(10).Checked = True Then
            vSituacion = "Todos"
        End If


        If aOpt(11).Checked = True Then
            vSituacion = "Vivo"
        End If

        If aOpt(12).Checked = True Then
            If vSituacion <> "" Then vSituacion = vSituacion & ", "
            vSituacion = vSituacion & "Durmiente"
        End If

        If aOpt(13).Checked = True Then
            If vSituacion <> "" Then vSituacion = vSituacion & ", "
            vSituacion = vSituacion & "Muerto"
        End If

        If aOpt(14).Checked = True Then
            If vSituacion <> "" Then vSituacion = vSituacion & ", "
            vSituacion = vSituacion & "Obsoleto"
        End If
        '--------------------------------------------

        If aOpt(9).Checked = True Then 'Todos
            LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Mostrados.: Con existencias y sin existencias", "0000000000", "Consolas", "08SNN")
            vIdx = vIdx + 1
        End If

        If aOpt(2).Checked = True Then
            LP.Titulo = "INVENTARIO RECUENTO"
        Else 'valorado
            If aOpt(4).Checked = True Then 'valorado a P.M.Costo (inicial año)
                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Valoración: P.M.Costo (Inicial año)", "0000000000", "Consolas", "08SNN")
                vIdx = vIdx + 1
            End If

            If aOpt(5).Checked = True Then 'valorado a P.M.Costo
                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Valoración: P.M.Costo", "0000000000", "Consolas", "08SNN")
                vIdx = vIdx + 1
            End If

            If aOpt(6).Checked = True Then 'valorado a Último Precio Costo
                LP.PropiedadesTxtLibre(vIdx, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Valoración: Último Precio Costo", "0000000000", "Consolas", "08SNN")
                vIdx = vIdx + 1
            End If
            LP.Titulo = "INVENTARIO VALORADO"
        End If

        If aChk(0).Checked = True Then LP.Titulo = LP.Titulo & "  (Stock inicial)"




    End Sub

    Private Sub sbCabecera()
        Dim vCol As Integer = 11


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

            LP.MaximoNumeroColumnas = vCol
            LP.Columnas(0) = vCol



            '---- Cargo los textos ----------------------------
            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = vConfig.vDisgitosReferencia

            If aChk(1).Checked = True Then
                LP.Col(vCRefPro, 0).Cabecera = "Ref.Proveedor"
                LP.Col(vCRefPro, 0).Caracteres = 20
            Else
                LP.Col(vCRefPro, 0).Cabecera = ""
                LP.Col(vCRefPro, 0).Caracteres = 0
            End If

            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 50

            LP.Col(vCUni, 0).Cabecera = "Cantidad"
            LP.Col(vCUni, 0).Caracteres = 10 : LP.Col(vCUni, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCUni, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCUni, 0).Decimales = vDecimales.Unidades

            '---- ver stock virtual ---------------------------
            If aChk(3).Checked = True Then
                LP.Col(vCStV, 0).Cabecera = "Stk.Virtual"
                LP.Col(vCStV, 0).Caracteres = 10 : LP.Col(vCStV, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCStV, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCStV, 0).Decimales = vDecimales.Unidades
            Else
                LP.Col(vCStV, 0).Cabecera = ""
                LP.Col(vCStV, 0).Caracteres = 0
            End If
            '--------------------------------------------------

            '---- ver stock fabricado ---------------------------
            If aChk(4).Checked = True Then
                LP.Col(vCStFab, 0).Cabecera = "Fabricado"
                LP.Col(vCStFab, 0).Caracteres = 10 : LP.Col(vCStFab, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCStFab, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCStFab, 0).Decimales = vDecimales.Unidades
            Else
                LP.Col(vCStFab, 0).Cabecera = ""
                LP.Col(vCStFab, 0).Caracteres = 0
            End If
            '--------------------------------------------------

            If aOpt(3).Checked = True Then 'VALORADO
                LP.Col(vCCto, 0).Cabecera = "P.Costo"
                LP.Col(vCCto, 0).Caracteres = 12 : LP.Col(vCCto, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCCto, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCCto, 0).Decimales = vDecimales.Costo
                LP.Col(vCImp, 0).Cabecera = "Imp.Costo"
                LP.Col(vCImp, 0).Caracteres = 14 : LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCImp, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCImp, 0).Decimales = vDecimales.Costo

                If aChk(2).Checked = True Then 'mostrar valoración PVP
                    LP.Col(vCPVP, 0).Cabecera = "P.V.P."
                    LP.Col(vCPVP, 0).Caracteres = 10 : LP.Col(vCPVP, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCPVP, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCPVP, 0).Decimales = vDecimales.Venta
                    LP.Col(vCImpPVP, 0).Cabecera = "Imp.P.V.P."
                    LP.Col(vCImpPVP, 0).Caracteres = 12 : LP.Col(vCImpPVP, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCImpPVP, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCImpPVP, 0).Decimales = 2
                Else
                    LP.Col(vCPVP, 0).Cabecera = ""
                    LP.Col(vCPVP, 0).Caracteres = 0
                    LP.Col(vCImpPVP, 0).Cabecera = ""
                    LP.Col(vCImpPVP, 0).Caracteres = 0
                End If
            End If

            LP.Col(vCSit, 0).Cabecera = "Sit"
            LP.Col(vCSit, 0).Caracteres = 1 : LP.Col(vCSit, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCSit, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            '--------------------------------------------------

            LineasInformacion()

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()
        Dim vPrecioMedioAux As Double = 0
        Dim vPrecioVentaAux As Double = 0

        Application.DoEvents()

        Situacion = fnSituacion(vSQLLectura("FechaUltCompra"), vSQLLectura("FechaUltVenta"))

        If aOpt(10).Checked = False Then
            If aOpt(11).Checked = True And Situacion <> "V" Then Exit Sub
            If aOpt(12).Checked = True And Situacion <> "D" Then Exit Sub
            If aOpt(13).Checked = True And Situacion <> "M" Then Exit Sub
            If aOpt(14).Checked = True And Situacion <> "O" Then Exit Sub
        End If

        Try
            If LP.HojasTotales = 0 Then sbCabecera()

            '==========================================================================
            'CONTROLAR CAMBIO DE FAMILIA/PROVEEDOR
            '==========================================================================
            If Tab.SelectedIndex = 0 Or Tab.SelectedIndex = 1 Then
                If Tab.SelectedIndex = 0 Then
                    CompruebaCampo = vSQLLectura("Familia")
                Else
                    CompruebaCampo = vSQLLectura("Proveedor")
                End If

                If L1 = "" Then
                    If CompruebaCampo = "" Then L1 = "|" Else L1 = CompruebaCampo
                End If

                If L1 <> CompruebaCampo And CompruebaCampo <> "" Then
                    CambiaTexto = True : SumaAnterior = False
                    LP.NuevaPagina(0)
                    PrecioMedio = 0 : PrecioVenta = 0
                    L1 = CompruebaCampo
                End If
            End If
            '==========================================================================



            LP.Col(vCRef, 0).Detalle = vSQLLectura("Referencia")

            If LP.Col(vCRefPro, 0).Caracteres = 0 Then
                LP.Col(vCRefPro, 0).Detalle = ""
            Else
                LP.Col(vCRefPro, 0).Detalle = vSQLLectura("RefProveedor")
            End If

            LP.Col(vCDes, 0).Detalle = vSQLLectura("Descripcion")
            LP.Col(vCUni, 0).Detalle = vStock

            '---- stock virtual ---------------------------
            If aChk(3).Checked = True Then
                LP.Col(vCStV, 0).Detalle = fnStockVirtual(vSQLLectura("referencia"), vStock)
            Else
                LP.Col(vCStV, 0).Detalle = ""
            End If
            '----------------------------------------------

            '---- stock fabricado ---------------------------
            If aChk(4).Checked = True Then
                LP.Col(vCStFab, 0).Detalle = fnStockFabricado(vSQLLectura("referencia"))
            Else
                LP.Col(vCStFab, 0).Detalle = ""
            End If
            '----------------------------------------------

            LP.Col(vCSit, 0).Detalle = Situacion

            '==========================================================================
            'VALORACION
            '==========================================================================
            If aOpt(3).Checked = True Then
                If aOpt(4).Checked = True Then
                    LP.Col(vCCto, 0).Detalle = vSQLLectura("PMCostoIni")
                End If

                If aOpt(5).Checked = True Then
                    LP.Col(vCCto, 0).Detalle = vSQLLectura("PMCosto")
                End If

                If aOpt(6).Checked = True Then
                    LP.Col(vCCto, 0).Detalle = vSQLLectura("UltimoCosto")
                End If

                LP.Col(vCImp, 0).Detalle = SDbl(LP.Col(vCCto, 0).Detalle) * SDbl(LP.Col(vCUni, 0).Detalle) ' Valoracio Costo

                vPrecioMedioAux = SDbl(LP.Col(vCImp, 0).Detalle)

                '---- mostrar valoración PVP ---------------------------------
                If aChk(2).Checked = True Then
                    LP.Col(vCPVP, 0).Detalle = vSQLLectura("PrecioVenta")
                    LP.Col(vCImpPVP, 0).Detalle = SDbl(LP.Col(vCPVP, 0).Detalle) * SDbl(LP.Col(vCUni, 0).Detalle)
                    vPrecioVentaAux = SDbl(LP.Col(vCImpPVP, 0).Detalle)
                End If
                '-------------------------------------------------------------
            End If
            '==========================================================================

            LP.ImprimeDetalle(0)

            '---- Subtotales --------------------------
            PrecioMedio = PrecioMedio + vPrecioMedioAux
            PrecioVenta = PrecioVenta + vPrecioVentaAux
            '-------------------------------------------

            '---- Totales generales --------------------
            Tot1 = Tot1 + vPrecioMedioAux
            Tot2 = Tot2 + vPrecioVentaAux
            '-------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLecturaFamilia(pFiltroFamilia As Boolean)
        'pFiltroFamilia = TRUE: Indica qie se saca agrupado opr Familia (Tab=0)
        'pFiltroFamilia = FALSE: Indica qie se saca sin agrupar, se saca "Por Articulo" (Tab=2)

        CambiaTexto = False : SumaAnterior = False : CompruebaCampo = "" : L1 = ""
        PrecioMedio = 0 : PrecioVenta = 0 : CantidadAlmacen = 0
        Tot1 = 0 : Tot2 = 0

        Dim vFiltroAlmacen As String = ""
        Dim vFiltroDestino As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroOrigen As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroDeposito As String = "" 'filtro para almacen deposito
        Dim vFiltroFamilia As String = ""
        Dim vOrden As String = ""
        Dim vCampoFamilia As String = IIf(pFiltroFamilia = True, "a.Familia,", "")
        Dim vImprimeLinea As Boolean = False

        Try

            '============================================================================
            'COMPROBAR PARAMETROS OBLIGATORIOS
            '============================================================================
            '---- comprobar si hay almacén seleccionado ------------------------
            If lstAlmacenes.CheckedIndices.Count = 0 Then
                MsgBox("Seleccionar almacén.", MsgBoxStyle.Exclamation)
                lstAlmacenes.Focus()
                Exit Sub
            End If
            '-------------------------------------------------------------------
            '============================================================================



            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            If aAlf(0).Text.Substring(0, 1) <> "*" Then
                vFiltroFamilia = " HAVING a.familia='" & aAlf(0).Text & "'"
            End If

            '---- Almacenes -------------------            
            vTituloAlmacen = ""
            For i As Short = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = " AND (almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDestino = " AND (Destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroOrigen = " AND (Origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDeposito = " AND (AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDestino = vFiltroDestino & " OR destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroOrigen = vFiltroOrigen & " OR origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDeposito = vFiltroDeposito & " OR AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If

                    If vTituloAlmacen = "" Then
                        vTituloAlmacen = lstAlmacenes.Items(i).ToString.Substring(5)
                    Else
                        vTituloAlmacen = vTituloAlmacen & ", " & lstAlmacenes.Items(i).ToString.Substring(5)
                    End If
                End If
            Next
            vFiltroAlmacen = vFiltroAlmacen & ")"
            vFiltroDestino = vFiltroDestino & ")"
            vFiltroOrigen = vFiltroOrigen & ")"
            vFiltroDeposito = vFiltroDeposito & ")"
            '----------------------------------
            '===================================================================================



            '===================================================================================
            'ORDEN
            '===================================================================================
            vOrden = "ORDER BY " & vCampoFamilia

            If aOpt(0).Checked Then 'POR REFERENCIA
                vOrden = vOrden & " a.Referencia"
            Else 'POR DESCRIPCION
                vOrden = vOrden & " a.Descripcion"
            End If
            '===================================================================================



            '===================================================================================
            'CONSTRUIR SQL
            '===================================================================================
            Dim vSQLStockInicial As String = fnSQLStockInicial(vFiltroAlmacen) & " as StockInicial"
            Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, True, vFiltroDeposito) & " as StockActual"
            Dim vSQL As String = "SELECT " & vCampoFamilia & " a.referencia, a.refproveedor, a.descripcion, a.ActualizaAlmacen, a.FechaUltCompra, a.FechaUltVenta, a.pmcostoini, a.pmcosto, a.ultimocosto, a.precioventa, a.Obsoleto, " & vSQLStockInicial & ", " & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " A WHERE a.ActualizaAlmacen='S' and a.Obsoleto<>'S'"

            vSQL = vSQL & " GROUP BY " & vCampoFamilia & " a.referencia,a.refproveedor,a.descripcion,a.ActualizaAlmacen,a.FechaUltCompra,a.FechaUltVenta,a.pmcostoini,a.pmcosto,a.ultimocosto,a.precioventa,a.Obsoleto "

            If pFiltroFamilia Then
                vSQL = vSQL & vFiltroFamilia
            End If

            vSQL = vSQL & vOrden
            '================================================================================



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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de inventario", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            vCancela_Impresion = False



            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            vCompara = "-"
            vCompara2 = "-"
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            Try
                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        If aChk(0).Checked = True Then 'STOCK INICIAL
                            vStock = fnCalculoDecimales(vSQLLectura("StockInicial"), vDecimales.Unidades)
                        Else 'STOCK ACTUAL
                            vStock = fnCalculoDecimales(vSQLLectura("StockActual"), vDecimales.Unidades)
                        End If

                        vImprimeLinea = True
                        If aOpt(7).Checked = True And vStock <= 0 Then vImprimeLinea = False   'solo articulos con existencia
                        If aOpt(8).Checked = True And vStock > 0 Then vImprimeLinea = False   'solo articulos sin existencia

                        If vImprimeLinea = True Then sbDetalle()

                        If vCancela_Impresion = True Then Exit Do
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            If IsNothing(vSQLLectura) = False Then vSQLLectura.Close()
            vSQLLectura = Nothing
            '=====================================================================================================

            sbImprimirTotalGeneral() 'total general

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaProveedor()

        CambiaTexto = False : SumaAnterior = False : CompruebaCampo = "" : L1 = ""
        PrecioMedio = 0 : PrecioVenta = 0 : CantidadAlmacen = 0
        Tot1 = 0 : Tot2 = 0

        Dim vFiltroAlmacen As String = ""
        Dim vFiltroDestino As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroOrigen As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroDeposito As String = "" 'filtro para almacen deposito
        Dim vFiltroProveedor As String = ""
        Dim vOrden As String = IIf(aOpt(0).Checked, " ORDER BY a.proveedor, a.familia, a.Referencia", " ORDER BY a.proveedor, a.familia, a.Descripcion")
        Dim vImprimeLinea As Boolean = False

        Try

            '============================================================================
            'COMPROBAR PARAMETROS OBLIGATORIOS
            '============================================================================
            '---- comprobar si hay almacén seleccionado ------------------------
            If lstAlmacenes.CheckedIndices.Count = 0 Then
                MsgBox("Seleccionar almacén.", MsgBoxStyle.Exclamation)
                lstAlmacenes.Focus()
                Exit Sub
            End If
            '-------------------------------------------------------------------
            '============================================================================



            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            '---- proveedor y familia ----------------------------------------
            If aAlf(1).Text.Substring(0, 1) <> "*" Then
                vFiltroProveedor = " HAVING a.proveedor='" & aAlf(1).Text & "'"
            End If

            If aAlf(2).Text = "" Then aAlf(2).Text = "*" : pnDesFamiliaPro.Text = "Todas las Familias"
            If aAlf(2).Text.Substring(0, 1) <> "*" Then
                If vFiltroProveedor <> "" Then
                    vFiltroProveedor = vFiltroProveedor & " AND "
                Else
                    vFiltroProveedor = vFiltroProveedor & " HAVING "
                End If
                vFiltroProveedor = vFiltroProveedor & "a.familia='" & aAlf(2).Text & "'"
            End If
            '-----------------------------------------------------------------

            '---- Almacenes -------------------            
            vTituloAlmacen = ""
            For i As Short = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = " AND (almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDestino = " AND (Destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroOrigen = " AND (Origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDeposito = " AND (AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDestino = vFiltroDestino & " OR destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroOrigen = vFiltroOrigen & " OR origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDeposito = vFiltroDeposito & " OR AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If

                    If vTituloAlmacen = "" Then
                        vTituloAlmacen = lstAlmacenes.Items(i).ToString.Substring(5)
                    Else
                        vTituloAlmacen = vTituloAlmacen & ", " & lstAlmacenes.Items(i).ToString.Substring(5)
                    End If
                End If
            Next
            vFiltroAlmacen = vFiltroAlmacen & ")"
            vFiltroDestino = vFiltroDestino & ")"
            vFiltroOrigen = vFiltroOrigen & ")"
            vFiltroDeposito = vFiltroDeposito & ")"
            '----------------------------------
            '===================================================================================



            Dim vSQLStockInicial As String = fnSQLStockInicial(vFiltroAlmacen) & " as StockInicial"
            Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, True, vFiltroDeposito) & " as StockActual"
            Dim vSQL As String = "SELECT a.referencia, a.refproveedor, a.descripcion, a.familia, a.proveedor, a.ActualizaAlmacen, a.FechaUltCompra, a.FechaUltVenta, a.pmcostoini, a.pmcosto, a.ultimocosto, a.precioventa, a.Obsoleto, " & vSQLStockInicial & ", " & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " A WHERE a.ActualizaAlmacen='S' and a.Obsoleto<>'S'"

            vSQL = vSQL & " GROUP BY a.referencia,a.refproveedor,a.descripcion,a.familia,a.proveedor,a.ActualizaAlmacen,a.FechaUltCompra,a.FechaUltVenta,a.pmcostoini,a.pmcosto,a.ultimocosto,a.precioventa,a.Obsoleto "
            vSQL = vSQL & vFiltroProveedor
            vSQL = vSQL & vOrden
            '===================================================================================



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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de inventario", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            vCancela_Impresion = False



            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            vCompara = "-"
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            Try
                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        If aChk(0).Checked = True Then 'STOCK INICIAL
                            vStock = fnCalculoDecimales(vSQLLectura("StockInicial"), vDecimales.Unidades)
                        Else 'STOCK ACTUAL
                            vStock = fnCalculoDecimales(vSQLLectura("StockActual"), vDecimales.Unidades)
                        End If

                        vImprimeLinea = True

                        If aOpt(7).Checked = True And vStock <= 0 Then vImprimeLinea = False   'solo articulos con existencia
                        If aOpt(8).Checked = True And vStock > 0 Then vImprimeLinea = False   'solo articulos sin existencia

                        If vImprimeLinea = True Then sbDetalle()

                        If vCancela_Impresion = True Then Exit Do
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            If IsNothing(vSQLLectura) = False Then vSQLLectura.Close()
            vSQLLectura = Nothing
            '=====================================================================================================

            sbImprimirTotalGeneral() 'total general

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 14, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 14)

    End Sub

    Private Sub sbImprimirTotalGeneral()

        Try

            If LP.HojasTotales > 0 Then
                CambiaTexto = True

                If Tab.SelectedIndex = 0 Or Tab.SelectedIndex = 1 Then
                    sbImprimirSubTotal() 'TOTAL ULTIMA FAMILIA/PROVEEDOR (SIN CAMBIO DE PAGINA)
                End If

                If aOpt(2).Checked = False Then
                    If aChk(2).Checked = True Then
                        LP.Totales.ColumnasTotal = vCImp.ToString.PadLeft(2, "0") & "|" & vCImpPVP.ToString.PadLeft(2, "0")  '"05|07"
                        LP.Totales.Detalle = Format(Tot1) & "|" & Format(Tot2)
                    Else
                        LP.Totales.ColumnasTotal = vCImp.ToString.PadLeft(2, "0")   '"05"
                        LP.Totales.Detalle = Format(Tot1)
                    End If

                    LP.Totales.ColumnaTexto = vCUni
                    LP.Totales.TotTexto = "Total general:"
                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbImprimirSubTotal()
        Dim Texto As String = ""

        Try

            If aOpt(2).Checked = False Then
                If aChk(2).Checked = True Then
                    If Not CambiaTexto Then
                        Texto = "Suma y sigue..."
                    Else
                        If Tab.SelectedIndex = 0 Then Texto = "Total Familia:" Else Texto = "Total Proveedor:"
                    End If

                    LP.Totales.ColumnasTotal = vCImp.ToString.PadLeft(2, "0") & "|" & vCImpPVP.ToString.PadLeft(2, "0")  '"05|07"
                    LP.Totales.Detalle = Format(PrecioMedio) & "|" & Format(PrecioVenta)
                Else
                    If Not CambiaTexto Then
                        Texto = "Suma y Sigue..."
                    Else
                        If Tab.SelectedIndex = 0 Then Texto = "Total Familia:" Else Texto = "Total Proveedor:"
                    End If

                    LP.Totales.ColumnasTotal = vCImp.ToString.PadLeft(2, "0")   '"05"                
                    LP.Totales.Detalle = Format(PrecioMedio)
                End If

                LP.Totales.ColumnaTexto = vCUni
                LP.Totales.TotTexto = Texto
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
            End If

            CambiaTexto = False

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



End Class