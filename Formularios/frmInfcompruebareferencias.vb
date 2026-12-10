Public Class frmInfcompruebareferencias
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Pro As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim ExistRegistro As Integer = 0
    '=====================================================
    'Indices de las columnas
    '=====================================================

    Dim vCRef As Integer = 0 'Referencia
    Dim vCRefPro As Integer = 1 'Referencia Proveedor
    Dim vCDes As Integer = 2 'Descripción
    Dim vCFam As Integer = 3 'Familia
    Dim vCPVP As Integer = 4 'Precio venta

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
                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
            Case 1
                pnDesFamiliaPro.Text = "( ********** = Todas las Familias )"
        End Select
    End Sub


    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Proveedor                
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


    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

    End Sub


    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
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



            Case 1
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

    Private Sub FocoG_GotFocus(sender As Object, e As EventArgs) Handles FocoG.GotFocus
        If aAlf(1).Text = "" Then aAlf(1).Text = "**********"
        If aAlf(1).Text <> "**********" Then
            pnDesFamiliaPro.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(1).Text & "'")
            If lsTablas(iFam).Status = 4 Then
                aAlf(1).Text = ""
                pnDesFamiliaPro.Text = ""
                aAlf(1).Focus() : Exit Sub
            End If
        End If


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

        sbLectura()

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
        Dim vDiasCompra As Integer = 365 'dias desde la ultima compra
        Dim vDiasVenta As Integer = 365 'dias desde la ultima venta

        fnSituacion = ""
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

#End Region



#Region "Procedimientos"


    Private Sub sbCabecera()
        Dim vCol As Integer = 10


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
            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = vConfig.vDisgitosReferencia
            LP.Col(vCRefPro, 0).Cabecera = "Ref.Proveedor"
            LP.Col(vCRefPro, 0).Caracteres = 20
            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 50
            LP.Col(vCFam, 0).Cabecera = "Familia"
            LP.Col(vCFam, 0).Caracteres = 10
            LP.Col(vCPVP, 0).Cabecera = "Pre.Venta"
            LP.Col(vCPVP, 0).Caracteres = 15 : LP.Col(vCPVP, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(vCPVP, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCPVP, 0).Decimales = vDecimales.Venta

            LP.Titulo = "COMPROBACION REFERENCIAS NO ACTUALIZADAS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Application.DoEvents()

        ExistRegistro = listaPreciosActualizados.FindIndex(Function(CodBarras)
                                                               Return (CodBarras = lsTablas(iAux1).Lector("CodBarras"))
                                                           End Function)


        If ExistRegistro <> -1 Then Exit Sub


        If LP.HojasTotales = 0 Then sbCabecera()

        Try
            LP.Col(vCRef, 0).Detalle = lsTablas(iAux1).Lector("Referencia")
            LP.Col(vCRefPro, 0).Detalle = lsTablas(iAux1).Lector("RefProveedor")
            LP.Col(vCDes, 0).Detalle = lsTablas(iAux1).Lector("Descripcion")
            LP.Col(vCFam, 0).Detalle = lsTablas(iAux1).Lector("Familia")
            LP.Col(vCPVP, 0).Detalle = lsTablas(iAux1).Lector("PrecioVenta")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLectura()
        Dim vFiltroLectura As String = ""

        Try

            If aAlf(1).Text = "**********" Then
                vFiltroLectura = "Proveedor='" & aAlf(0).Text & "'"
            Else
                vFiltroLectura = "Proveedor='" & aAlf(0).Text & "' and famili='" & aAlf(1).Text & "'"
            End If




            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            vCancela_Impresion = False


            fnAbreTablaAux(iAux1, iArt, Me.Name) 'Auxiliar para leer lineas

            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            Dim vSQL As String = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltroLectura & " Order by Proveedor,referencia"

            lsTablas(iAux1).Lector_Cargar(vSQL)

            Try
                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                       sbDetalle 
                    Loop
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()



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

        ' Pongo el Acceso del Articulo
        'fnMira_Acceso(eTipoAcceso.Acceso, 1, 2)

    End Sub

#End Region



End Class