Public Class frmInfMinimoMaximo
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

    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vCRef As Integer = 0 'referencia    
    Dim vCDes As Integer = 1 'Descripción
    Dim vCAlm As Integer = 2 'Almacén
    Dim vCMM As Integer = 3 'Mínima/Máxima
    Dim vCAct As Integer = 4 'Actual
    Dim vCDif As Integer = 5 'Diferencia
    '=====================================================

    Dim vTituloAlmacen As String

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
                aAlf(0).Text = "" : aAlf(1).Text = "" : aAlf(2).Text = ""
                pnDesFamilia.Text = "( ********** = Todas las Familias )"
            Case 1

                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'familia
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "**********"

                If aAlf(vIndice).Text <> "**********" Then
                    pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If


            Case 1 'proveedor
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"

                If aAlf(vIndice).Text <> "*****" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

            Case 2 'articulo monimo clientes
                If aAlf(vIndice).FocoSiguiente <> aOpt(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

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
                        aAlf(vIndice + 1).Focus()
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
                        aAlf(vIndice + 1).Focus()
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

#Region "Check"

    Private Sub Me_aChk_SicoCheck_ValueChanged(sender As Object, e As EventArgs) Handles Me.aChk_SicoCheck_ValueChanged

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'todos los almacenes
                    For i As Short = 0 To lstAlmacenes.Items.Count - 1
                        lstAlmacenes.SetItemChecked(i, False)
                    Next
            End Select

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString)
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

            sbInicializacionListado(LP)
            LP.MuestraCero = True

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

            pnDesFamilia.Text = "(*) - Todas las Familias"
            pnDesProveedor.Text = "(*) - Todos los Proveedores"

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
                If fnDialogoSeleccionaImpresora(1, 16) = True Then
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
            LP.MaximoNumeroColumnas = 6
            LP.Columnas(0) = 6

            '---- Cargo los textos ----------------------------
            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = vConfig.vDisgitosReferencia

            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 50

            If aChk(0).Checked = True Then
                LP.Col(vCAlm, 0).Cabecera = ""
                LP.Col(vCAlm, 0).Caracteres = 0
            Else
                LP.Col(vCAlm, 0).Cabecera = "Almacén"
                LP.Col(vCAlm, 0).Caracteres = 20
            End If

            If aOpt(0).Checked = True Then
                LP.Col(vCMM, 0).Cabecera = "Mínimo"
            Else
                LP.Col(vCMM, 0).Cabecera = "Máximo"
            End If

            LP.Col(vCMM, 0).Caracteres = 10
            LP.Col(vCMM, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCMM, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCAct, 0).Cabecera = "Actual"
            LP.Col(vCAct, 0).Caracteres = 10
            LP.Col(vCAct, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCAct, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCDif, 0).Cabecera = "Diferencia"
            LP.Col(vCDif, 0).Caracteres = 10
            LP.Col(vCDif, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCDif, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCMM, 0).Decimales = vDecimales.Unidades
            LP.Col(vCAct, 0).Decimales = vDecimales.Unidades
            LP.Col(vCDif, 0).Decimales = vDecimales.Unidades
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Stock", "0304")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia..: " & IIf(aAlf(0).Text.Substring(0, 1) = "*", pnDesFamilia.Text, aAlf(0).Text & " - " & pnDesFamilia.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor: " & IIf(aAlf(1).Text.Substring(0, 1) = "*", pnDesProveedor.Text, aAlf(1).Text & " - " & pnDesProveedor.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Orden....: " & IIf(aOpt(2).Checked = True, "Familia, Proveedor, Referencia", "Familia, Proveedor, Descripción"), "0000000000", "Consolas", "08SNN")

            If aOpt(0).Checked = True Then
                LP.Titulo = "ARTICULOS CON STOCK BAJO MÍNIMO"
            Else
                LP.Titulo = "ARTICULOS CON STOCK SOBRE MÁXIMO"
            End If

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            '---- Mínimo/Máximo ---------------------------------------
            If aOpt(0).Checked = True Then 'stock mínimo
                If vSQLLectura("StockActual") >= vSQLLectura("Minimo") Then Exit Sub
            Else 'stock máximo
                If vSQLLectura("StockActual") <= vSQLLectura("maximo") Then Exit Sub
            End If
            '-----------------------------------------------------------

            If LP.HojasTotales = 0 Then sbCabecera()

            '====================================================================================================
            'MOSTRAR FAMILIA Y PROVEEDOR
            '====================================================================================================
            If aAlf(0).Text.Substring(0, 1) = "*" Then
                If vCompara <> vSQLLectura("FAMILIA") Then
                    vCompara = vSQLLectura("FAMILIA")
                    vCompara2 = vSQLLectura("PROVEEDOR")
                    If vCompara = "" Then 'IMPRIMIR FAMILIA
                        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "(SIN FAMILIA)", "0000000000", "", "10SNN", , False)
                    Else
                        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, vCompara & " - " & lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "codigo='" & vCompara & "'"), "0000000000", "", "10SNN", , True)
                    End If

                    If vCompara2 = "" Then 'IMPRIMIR PROVEEDOR
                        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "(SIN PROVEEDOR)", "0000000000", "", "10SNN", , False)
                    Else
                        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, vCompara2 & " - " & lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "codigo='" & vCompara2 & "'"), "0000000000", "", "10SNN", , False)
                    End If
                Else
                    If vCompara2 <> vSQLLectura("proveedor") Then
                        vCompara2 = vSQLLectura("proveedor")
                        If vCompara2 = "" Then 'IMPRIMIR PROVEEDOR  
                            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "(SIN PROVEEDOR)", "0000000000", "", "10SNN", , False)
                        Else
                            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, vCompara2 & " - " & lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "nombreComercial", "codigo='" & vCompara2 & "'"), "0000000000", "", "10SNN", , False)
                        End If
                    End If
                End If
            End If
            '====================================================================================================

            LP.Col(vCRef, 0).Detalle = vSQLLectura("referencia")
            LP.Col(vCDes, 0).Detalle = vSQLLectura("descripcion")

            If aChk(0).Checked = True Then 'todos los almacenes
                LP.Col(vCAlm, 0).Detalle = ""
            Else
                LP.Col(vCAlm, 0).Detalle = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "nombre", "codigo='" & vSQLLectura("almacen") & "'") 'almacén
            End If


            LP.Col(vCAct, 0).Detalle = vSQLLectura("StockActual")

            If aOpt(0).Checked = True Then
                LP.Col(vCMM, 0).Detalle = vSQLLectura("Minimo")
                LP.Col(vCDif, 0).Detalle = SDbl(LP.Col(vCMM, 0).Detalle) - SDbl(LP.Col(vCAct, 0).Detalle)
            Else
                LP.Col(vCMM, 0).Detalle = vSQLLectura("Maximo")
                LP.Col(vCDif, 0).Detalle = SDbl(LP.Col(vCAct, 0).Detalle) - SDbl(LP.Col(vCMM, 0).Detalle)
            End If

            LP.ImprimeDetalle(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroDestino As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroOrigen As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroDeposito As String = "" 'filtro para almacen deposito
        Dim vFiltro As String = ""
        Dim vOrden As String = IIf(aOpt(2).Checked, " ORDER BY a.Familia, a.Proveedor, a.Referencia", " ORDER BY a.Familia, a.Proveedor, a.Descripcion")

        '============================================================================
        'COMPROBAR PARAMETROS OBLIGATORIOS
        '============================================================================
        If aChk(0).Checked = False Then 'almacenes seleccionados
            '---- comprobar si hay almacén seleccionado ------------------------
            If lstAlmacenes.CheckedIndices.Count = 0 Then
                MsgBox("Seleccionar almacén.", MsgBoxStyle.Exclamation)
                lstAlmacenes.Focus()
                Exit Sub
            End If
            '-------------------------------------------------------------------            
        End If
        '============================================================================



        Try

            '=====================================================================================
            'CREAR EL FILTRO
            '=====================================================================================
            If aAlf(2).Text = "" Then aAlf(2).Text = "*" : Label4.Text = "( * = Todos los Articulos )"
            If aAlf(2).Text.Substring(0, 1) <> "*" Then 'articulo minimo clientes                
                vFiltro = " and a.Arti_Mini_Clientes='" & aAlf(2).Text & "'"
            End If

            If aAlf(0).Text = "" Then aAlf(0).Text = "*" : pnDesFamilia.Text = "Todas las Familias"
            If aAlf(0).Text.Substring(0, 1) <> "*" Then 'familia                
                vFiltro = vFiltro & " and a.Familia='" & aAlf(0).Text & "'"
            End If

            If aAlf(1).Text = "" Then aAlf(1).Text = "*" : pnDesProveedor.Text = "Todos los Proveedores"
            If aAlf(1).Text.Substring(0, 1) <> "*" Then
                vFiltro = vFiltro & " and a.proveedor='" & aAlf(1).Text & "'"
            End If

            '---- Almacenes -------------------            
            If aChk(0).Checked = False Then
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
            Else 'suma de todos los almacenes
                vTituloAlmacen = aChk(0).Text
                vFiltroAlmacen = ""
                vFiltroDestino = ""
                vFiltroOrigen = ""
                vFiltroDeposito = ""
            End If
            '----------------------------------
            '=====================================================================================

            Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, True, vFiltroDeposito) & " as StockActual"

            vSQL = "SELECT a.referencia, a.descripcion, a.familia, a.proveedor, a.Minimo, a.Maximo, " & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " a WHERE a.obsoleto<>'S' and a.ActualizaAlmacen='S' " & vFiltro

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de artículos en situación mínima o máxima", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If



            '=====================================================================================================
            'LEER DATOS
            '=====================================================================================================
            vCompara = "-"
            vCompara2 = "-"
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            Try
                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

                Do Until vSQLLectura.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[LeerDatos] - " & ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 16, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 16)

    End Sub

#End Region


End Class