Public Class frmListadoPVP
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
    Dim vDto(5) As Double '%Dto.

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

    Private Sub frmListadoPVP_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
                aAlf(0).Text = ""
                pnDesFamilia.Text = "( ********** = Todas las Familias )"

            Case 1
                aAlf(1).Text = ""
                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
        End Select

    End Sub


    Private Sub frmListadoPVP_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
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
        End Select

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown
        vIndice = aAlf.Index(sender)

        Try
            Select Case e.KeyCode
                Case 13 'Enter
                    aNum(0).Focus()
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmListadoTarifas_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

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
                    aNum(0).Focus()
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
                    aNum(0).Focus()
                Else
                    aAlf(vIndice).Focus()
                End If

        End Select

    End Sub

    'Private Sub me_aNum_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aNum_SicoText_KeyDown
    Private Sub Num_00_KeyDown(sender As Object, e As KeyEventArgs) Handles Num_00.KeyDown

        Try
            Select Case e.KeyCode
                Case 38
                    If Tab.SelectedIndex = 0 Then aAlf(0).Focus() : Exit Sub
                    If Tab.SelectedIndex = 1 Then aAlf(1).Focus() : Exit Sub

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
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
                sbLecturaFamilia()

            Case 1 'Proveedor
                sbLecturaProveedor()

            Case 2 'Descripcion
                sbLecturaDescripcion()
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
        aNum(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado        
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 6) = True Then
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



#Region "Tabs"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Select Case Tab.SelectedIndex
            Case 0 'Por Familia
                aAlf(0).Focus()

            Case 1 'Por Proveedor                
                aAlf(1).Focus()

            Case 2 'Descripción
                aNum(0).Focus()
        End Select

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
        Dim vOrden As String = ""
        Dim vFiltro As String = "(Sin filtro)"
        Dim vCol As Integer = 3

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

            For i As Integer = 1 To aNum.Count - 1
                If aNum(i).Value <> 0 Then
                    vDto(i) = aNum(i).Value
                    vCol = vCol + 1
                End If
            Next

            LP.MaximoNumeroColumnas = vCol
            LP.Columnas(0) = vCol


            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Referencia"
            LP.Col(1, 0).Cabecera = "Descripción"
            LP.Col(2, 0).Cabecera = "P.V.P."

            vCol = 1
            For i As Integer = 1 To vDto.Length - 1
                If vDto(i) <> 0 Then
                    LP.Col(vCol + 2, 0).Cabecera = "-" & vDto(i) & "%"
                    LP.Col(vCol + 2, 0).Caracteres = 8 : LP.Col(vCol + 2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCol + 2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCol + 2, 0).Decimales = vDecimales.Venta
                    vCol = vCol + 1
                End If
            Next
            '--------------------------------------------------


            '---- cargo los datos a imprimir -------------------
            LP.Col(0, 0).Caracteres = vConfig.vDisgitosReferencia
            LP.Col(1, 0).Caracteres = 50
            LP.Col(2, 0).Caracteres = 12 : LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(2, 0).Decimales = vDecimales.Venta
            '--------------------------------------------------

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
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            Select Case Tab.SelectedIndex
                Case 0
                    vOrden = "Familia - Referencia"
                    If aAlf(0).Text.Substring(0, 1) <> "*" Then vFiltro = aAlf(0).Text & " - " & pnDesFamilia.Text

                Case 1
                    vOrden = "Proveedor - Referencia"
                    If aAlf(1).Text.Substring(0, 1) <> "*" Then vFiltro = aAlf(1).Text & " - " & pnDesProveedor.Text

                Case 2
                    vOrden = "Descripción"
            End Select

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Orden.: " & vOrden, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Filtro: " & vFiltro, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " I.V.A.: " & aNum(0).Value & "% incluido", "0000000000", "", "10SNN")

            LP.Titulo = "Tarifa de Precios"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()
        Dim vCol As Integer = 2
        Dim vPrecioDto As Double 'PrecioVenta - %dto (sin IVA)

        Application.DoEvents()

        Try
            If LP.HojasTotales = 0 Then sbCabecera()

            'LP.Col(0, 0).Detalle = "0"
            'LP.Col(1, 0).Detalle = "1"
            'LP.Col(2, 0).Detalle = "2"


            Select Case Tab.SelectedIndex
                Case 0 'Familia
                    If vCompara <> vSQLLectura("Familia") Then
                        vCompara = vSQLLectura("Familia")
                        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " Familia: " & vCompara, "0000000000", "", "10SNN", , True)
                    End If

                Case 1 'Proveedor
                    If vCompara <> vSQLLectura("Proveedor") Then
                        vCompara = vSQLLectura("Proveedor")
                        LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " Proveedor: " & vCompara, "0000000000", "", "10SNN", , True)
                    End If
            End Select



            LP.Col(0, 0).Detalle = vSQLLectura("Referencia")
            LP.Col(1, 0).Detalle = vSQLLectura("Descripcion")

            '---- PrecioVenta + IVA --------------------------------------------------
            If aNum(0).Value <> 0 Then
                LP.Col(2, 0).Detalle = fnCalculoDecimales(vSQLLectura("PrecioVenta") * (1 + (aNum(0).Value / 100)), vDecimales.Venta)
            Else
                LP.Col(2, 0).Detalle = vSQLLectura("PrecioVenta")
            End If
            '-------------------------------------------------------------------------



            '---- Aplicar %Dtos -------------------------------------------------------
            vCol = 3
            For i As Integer = 1 To vDto.Length - 1
                If vDto(i) = 0 Then Exit For

                vPrecioDto = fnCalculoDecimales(vSQLLectura("PrecioVenta") * (1 - (vDto(i) / 100)), vDecimales.Venta)

                '---- Aplicar IVA ----------------------
                If aNum(0).Value <> 0 Then
                    LP.Col(vCol, 0).Detalle = fnCalculoDecimales(vPrecioDto * (1 + (aNum(0).Value / 100)), vDecimales.Venta)
                Else
                    LP.Col(vCol, 0).Detalle = vPrecioDto
                End If
                '---------------------------------------

                vCol = vCol + 1
            Next
            '--------------------------------------------------------------------------


            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLecturaDescripcion()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try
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

            sbIniciarValoresLogLOPD(LP, Name, "Listado de P.V.P.", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            vFiltroSQL = vFiltroSQL & " ORDER BY Descripcion"
            '===================================================================================



            vCancela_Impresion = False



            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================            
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT Referencia, Descripcion, PrecioVenta FROM " & lsTablas(iArt).Tabla_Parseada & vFiltroSQL

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False
                    sbDetalle()                    
                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
               sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================



            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaFamilia()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try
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

            sbIniciarValoresLogLOPD(LP, Name, "Listado de P.V.P.", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            If aAlf(0).Text.Substring(0, 1) <> "*" Then
                vFiltroSQL = " WHERE Familia='" & aAlf(0).Text & "'"
            End If

            vFiltroSQL = vFiltroSQL & " ORDER BY Familia, Referencia"
            '===================================================================================



            vCancela_Impresion = False



            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            vCompara = "-"
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT Referencia, Descripcion, Familia, PrecioVenta FROM " & lsTablas(iArt).Tabla_Parseada & vFiltroSQL

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
               sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================



            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaProveedor()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try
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

            sbIniciarValoresLogLOPD(LP, Name, "Listado de P.V.P.", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            If aAlf(1).Text.Substring(0, 1) <> "*" Then
                vFiltroSQL = " WHERE Proveedor='" & aAlf(1).Text & "'"
            End If

            vFiltroSQL = vFiltroSQL & " ORDER BY Proveedor, Referencia"
            '===================================================================================



            vCancela_Impresion = False



            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            vCompara = "-"
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT Referencia, Descripcion, Proveedor, PrecioVenta FROM " & lsTablas(iArt).Tabla_Parseada & vFiltroSQL

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
               sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================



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
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 13, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 6)

    End Sub

#End Region



End Class