Public Class frmVariacionPrecios
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Pro As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

    '---- Indices de las columnas -------------
    Dim vCRef As Integer = 0 'Referencia    
    Dim vCDes As Integer = 1 'Descripción
    Dim vCPreA As Integer = 2 'Precio Anterior
    Dim vCPreN As Integer = 3 'Precio Nuevo
    '------------------------------------------

    Dim vPrecioAnterior As Double
    Dim vPrecioNuevo As Double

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
    Private Sub frmVariacionPrecios_aBtn_SICOBoton_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
    End Sub


    Private Sub frmVariacionPrecios_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Familia
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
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
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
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
                    aAlf(1).Focus()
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
            Case 0 'actualizar precios
                LP.Pantalla = False
                If vTraspasa2 = "Dtos" Then
                    sbLectura_Dtos()
                Else
                    sbLectura()
                End If

            Case 1 ' Fin                
                Me.Close()
                Exit Sub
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

            pnInfo.Left = pnInfo.Width * -1

            sbMirarPermisosEspeciales() 'lopd

            aOpt(0).Visible = False : aOpt(1).Visible = False
            'aOpt(0).TabStop = False : aOpt(1).TabStop = False
            If vTraspasa2 = "Dtos" Then
                aOpt(0).Visible = True : aOpt(1).Visible = True
                aOpt(0).Checked = True
            End If

            pnDesFamilia.Text = "( ********** = Todas las Familias )"
            pnDesProveedor.Text = "( ***** = Todos los Proveedores )"

            sbInicializacionListado(LP)

            Digi.Items.Clear()
            For i = 2 To 5
                Digi.Items.Add(i)
            Next
            If Digi.Items.Count > 0 Then Digi.SelectedIndex = 0

            If fnAbrirTablas() = False Then vSalir = True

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
        If IsNothing(vSQLLectura) = False Then
            If vSQLLectura.IsClosed = False Then vSQLLectura.Close()
        End If
        pnInfo.Dock = DockStyle.None
        aAlf(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 18) = True Then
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



    '=========================================================================================================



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
        Dim vCol As Integer = 4 'nº de columnas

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
            LP.Col(vCRef, 0).Caracteres = 20
            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 35
            LP.Col(vCPreA, 0).Cabecera = "Anterior"
            LP.Col(vCPreA, 0).Caracteres = 12 : LP.Col(vCPreA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCPreA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCPreA, 0).Decimales = vDecimales.Venta
            LP.Col(vCPreN, 0).Cabecera = "Nuevo"
            LP.Col(vCPreN, 0).Caracteres = 12 : LP.Col(vCPreN, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCPreN, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCPreN, 0).Decimales = vDecimales.Venta
            '--------------------------------------------------



            'Segunda cabecera
            LP.SegundaCabecera(0, "Precio Venta", "0203")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Familia.............: " & If(aAlf(0).Text.Substring(0, 1) = "*", pnDesFamilia.Text, aAlf(0).Text & " - " & pnDesFamilia.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Proveedor...........: " & If(aAlf(1).Text.Substring(0, 1) = "*", pnDesProveedor.Text, aAlf(1).Text & " - " & pnDesProveedor.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Factor Variación....: " & aAlf(2).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " % Variación.........: " & aNum(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Redondeo a partir de: " & aNum(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "LISTADO DE ARTICULOS VARIADOS DE PRECIO"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Application.DoEvents()

        Try
            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCRef, 0).Detalle = vSQLLectura("Referencia")
            LP.Col(vCDes, 0).Detalle = vSQLLectura("Descripcion")
            LP.Col(vCPreA, 0).Detalle = vSQLLectura("PrecioVenta")
            LP.Col(vCPreN, 0).Detalle = vPrecioNuevo

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCabecera_Dto()
        Dim vCol As Integer = 4 'nº de columnas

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
            LP.Col(vCRef, 0).Cabecera = "Familia"
            LP.Col(vCRef, 0).Caracteres = 60
            LP.Col(vCDes, 0).Cabecera = "Proveedor"
            LP.Col(vCDes, 0).Caracteres = 60
            LP.Col(vCPreA, 0).Cabecera = "Anterior"
            LP.Col(vCPreA, 0).Caracteres = 12 : LP.Col(vCPreA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCPreA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCPreA, 0).Decimales = vDecimales.Venta
            LP.Col(vCPreN, 0).Cabecera = "Nuevo"
            LP.Col(vCPreN, 0).Caracteres = 12 : LP.Col(vCPreN, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCPreN, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCPreN, 0).Decimales = vDecimales.Venta
            '--------------------------------------------------




            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Familia.............: " & If(aAlf(0).Text.Substring(0, 1) = "*", pnDesFamilia.Text, aAlf(0).Text & " - " & pnDesFamilia.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Proveedor...........: " & If(aAlf(1).Text.Substring(0, 1) = "*", pnDesProveedor.Text, aAlf(1).Text & " - " & pnDesProveedor.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Factor Variación....: " & aAlf(2).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " % Variación.........: " & aNum(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Redondeo a partir de: " & aNum(1).Text, "0000000000", "Consolas", "08SNN")

            'Segunda cabecera
            If aOpt(0).Checked = True Then
                LP.SegundaCabecera(0, "Precio", "0203")
                LP.Titulo = "LISTADO DE DESCUENTOS VARIADOS DE PRECIO"
            Else
                LP.SegundaCabecera(0, "Dto", "0203")
                LP.Titulo = "LISTADO DE DESCUENTOS VARIADOS DE DTO"
            End If

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle_Dto()

        Application.DoEvents()

        Try
            If LP.HojasTotales = 0 Then sbCabecera_Dto()

            LP.Col(vCRef, 0).Detalle = vSQLLectura("Familia") & "-" & lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & vSQLLectura("Familia") & "'")
            LP.Col(vCDes, 0).Detalle = vSQLLectura("Proveedor") & "-" & lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & vSQLLectura("Proveedor") & "'")
            If aOpt(0).Checked = True Then
                LP.Col(vCPreA, 0).Detalle = vSQLLectura("Precio")
            Else
                LP.Col(vCPreA, 0).Detalle = vSQLLectura("Dto")
            End If
            LP.Col(vCPreN, 0).Detalle = vPrecioNuevo

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = "SELECT referencia,descripcion,precioventa from " & lsTablas(iArt).Tabla_Parseada
        Dim vFiltro As String = ""

        Try
            '============================================================================
            'COMPROBAR PARAMETROS OBLIGATORIOS
            '============================================================================
            If aAlf(0).Text = "" Then
                aAlf(0).Text = "**********"
                pnDesFamilia.Text = "( ********** = Todas las Familias)"
            End If

            If aAlf(1).Text = "" Then
                aAlf(1).Text = "*****"
                pnDesProveedor.Text = "( ***** = Todos los Proveedores)"
            End If

            If aAlf(2).Text = "" Then
                MsgBox("Seleccionar 'Factor Variación'.", MsgBoxStyle.Exclamation)
                aAlf(2).Focus()
                Exit Sub
            End If

            If aNum(0).Value = 0 Then
                MsgBox("Seleccionar '% Variación'.", MsgBoxStyle.Exclamation)
                aNum(0).Focus()
                Exit Sub
            End If
            '============================================================================



            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            If aAlf(0).Text.Substring(0, 1) <> "*" Then
                vFiltro = " WHERE Familia='" & aAlf(0).Text & "'"
            End If

            If aAlf(1).Text.Substring(0, 1) <> "*" Then
                If vFiltro = "" Then
                    vFiltro = " WHERE"
                Else
                    vFiltro = vFiltro & " AND"
                End If
                vFiltro = vFiltro & " Proveedor='" & aAlf(1).Text & "'"
            End If

            vSQL = vSQL & vFiltro & " ORDER BY Descripcion, referencia"
            '===================================================================================

            pnInfo.Dock = DockStyle.Fill

            If aChk(0).Checked = True Then
                LP.CancelaListado = False
                LP.Apaisado = False

                LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

                If LP.CancelaListado = True Then
                    LP.FinListado()
                    Exit Sub
                End If

                vCancela_Impresion = False
            End If


            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False
                    vPrecioNuevo = (vSQLLectura("PrecioVenta") * aNum(0).Value) / 100
                    If vPrecioNuevo <> 0 Then
                        If aAlf(2).Text = "+" Then vPrecioNuevo = vSQLLectura("PrecioVenta") + vPrecioNuevo
                        If aAlf(2).Text = "-" Then vPrecioNuevo = vSQLLectura("PrecioVenta") - vPrecioNuevo

                        If vPrecioNuevo > aNum(1).Value Then
                            vPrecioNuevo = fnCalculoDecimales(vPrecioNuevo, Digi.Text)
                        End If

                        '---- Actualizar -----------------------------                                                
                        If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET PrecioVenta=" & Replace(vPrecioNuevo, ",", ".") & " WHERE referencia='" & vSQLLectura("referencia") & "'") = True Then
                            If aChk(0).Checked = True Then sbDetalle()
                        End If
                        '---------------------------------------------
                    End If

                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================

            fnCierraTablaAux(lsTablas(iAux1))

            If aChk(0).Checked = True Then LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        pnInfo.Dock = DockStyle.None

    End Sub

    Private Sub sbLectura_Dtos()
        Dim vSQL As String = "SELECT Proveedor,Familia,Dto,Precio from " & lsTablas(iDtFaCli).Tabla_Parseada
        Dim vFiltro As String = ""

        Try
            '============================================================================
            'COMPROBAR PARAMETROS OBLIGATORIOS
            '============================================================================
            If aAlf(0).Text = "" Then
                aAlf(0).Text = "**********"
                pnDesFamilia.Text = "( ********** = Todas las Familias)"
            End If

            If aAlf(1).Text = "" Then
                aAlf(1).Text = "*****"
                pnDesProveedor.Text = "( ***** = Todos los Proveedores)"
            End If

            If aAlf(2).Text = "" Then
                MsgBox("Seleccionar 'Factor Variación'.", MsgBoxStyle.Exclamation)
                aAlf(2).Focus()
                Exit Sub
            End If

            If aNum(0).Value = 0 Then
                MsgBox("Seleccionar '% Variación'.", MsgBoxStyle.Exclamation)
                aNum(0).Focus()
                Exit Sub
            End If
            '============================================================================



            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            If aAlf(0).Text.Substring(0, 1) <> "*" Then
                vFiltro = " WHERE Familia='" & aAlf(0).Text & "'"
            End If

            If aAlf(1).Text.Substring(0, 1) <> "*" Then
                If vFiltro = "" Then
                    vFiltro = " WHERE"
                Else
                    vFiltro = vFiltro & " AND"
                End If
                vFiltro = vFiltro & " Proveedor='" & aAlf(1).Text & "'"
            End If

            vSQL = vSQL & vFiltro & " ORDER BY Familia, Proveedor"
            '===================================================================================

            pnInfo.Dock = DockStyle.Fill

            If aChk(0).Checked = True Then
                LP.CancelaListado = False
                LP.Apaisado = False

                LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

                If LP.CancelaListado = True Then
                    LP.FinListado()
                    Exit Sub
                End If

                vCancela_Impresion = False
            End If


            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iDtFaCli, Me.Name)

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False
                    If aOpt(0).Checked = True Then
                        If vSQLLectura("Precio") <> 0 Then
                            vPrecioNuevo = (vSQLLectura("Precio") * aNum(0).Value) / 100
                            If vPrecioNuevo <> 0 Then
                                If aAlf(2).Text = "+" Then vPrecioNuevo = vSQLLectura("Precio") + vPrecioNuevo
                                If aAlf(2).Text = "-" Then vPrecioNuevo = vSQLLectura("Precio") - vPrecioNuevo

                                If vPrecioNuevo > aNum(1).Value Then
                                    vPrecioNuevo = fnCalculoDecimales(vPrecioNuevo, vDecimales.Venta)
                                End If
                                '---- Actualizar -----------------------------                                                
                                If lsTablas(iDtFaCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDtFaCli).Tabla_Parseada & " SET Precio=" & Replace(vPrecioNuevo, ",", ".") & " WHERE Familia='" & vSQLLectura("Familia") & "' and Proveedor='" & vSQLLectura("Proveedor") & "'") = True Then
                                    If aChk(0).Checked = True Then sbDetalle_Dto()
                                End If
                                '---------------------------------------------
                            End If
                        End If
                    Else
                        If vSQLLectura("Dto") <> 0 Then
                            If aAlf(2).Text = "+" Then vPrecioNuevo = vSQLLectura("Dto") + aNum(0).Value
                            If aAlf(2).Text = "-" Then vPrecioNuevo = vSQLLectura("Dto") - aNum(0).Value
                            '---- Actualizar -----------------------------                                                
                            If lsTablas(iDtFaCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDtFaCli).Tabla_Parseada & " SET Dto=" & Replace(vPrecioNuevo, ",", ".") & " WHERE Familia='" & vSQLLectura("Familia") & "' and Proveedor='" & vSQLLectura("Proveedor") & "'") = True Then
                                If aChk(0).Checked = True Then sbDetalle_Dto()
                            End If
                            '---------------------------------------------
                        End If
                    End If

                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================

            fnCierraTablaAux(lsTablas(iAux1))
            If aChk(0).Checked = True Then LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        pnInfo.Dock = DockStyle.None

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 18)

    End Sub

#End Region



End Class