Public Class frmInfPedidosPro
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos
    Dim peF2Pro As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

    '---- Indices para las columnas del informe -------------
    Dim vCFec As Integer = 0 'fecha pedido
    Dim vCNum As Integer = 1 'numero pedido
    Dim vCFPrev As Integer = 2 'Fecha Prevista entrega
    Dim vCFUlt As Integer = 3 'Fecha Última entrega
    Dim vCPro As Integer = 4 'proveedor
    Dim vCSit As Integer = 5 'situacion
    Dim vCImp As Integer = 6 'Importe Pedido
    '--------------------------------------------------------

    Dim vProveedor As String = ""
    Dim vPedidosPro As Integer = 0 'Total pedidos proveedor
    Dim vTotalPro As Double = 0 'Total importe proveedor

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

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Proveedor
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
                        aFec(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Leave(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Leave

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'proveedor
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlf(vIndice).Text = "*****"
                        pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aOpt(1).Enabled = True
                Else                    
                    aOpt(0).Checked = True
                    aOpt(1).Enabled = False
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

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

            sbMirarPermisosEspeciales() 'lopd

            vSalir = False

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

            pnDesProveedor.Text = "( ***** = Todos los Proveedores )"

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
                If fnDialogoSeleccionaImpresora(3, 5) = True Then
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
            sbOnERROR(Name, ex.Message)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbCabecera()

        If aOpt(0).Checked = True Then
            vCFec = 0 'fecha pedido
            vCNum = 1 'numero pedido
            vCFPrev = 2 'Fecha Prevista entrega
            vCFUlt = 3 'Fecha Última entrega
            vCPro = 4 'proveedor
            vCSit = 5 'situacion
            vCImp = 6 'Importe Pedido
        Else
            vCPro = 0 'proveedor
            vCFec = 1 'fecha pedido
            vCNum = 2 'numero pedido
            vCFPrev = 3 'Fecha Prevista entrega
            vCFUlt = 4 'Fecha Última entrega
            vCSit = 5 'situacion
            vCImp = 6 'Importe Pedido
        End If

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
            LP.Col(vCFec, 0).Caracteres = 8
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCNum, 0).Cabecera = "Nº Pedido"
            LP.Col(vCNum, 0).Caracteres = 13
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFPrev, 0).Cabecera = "Prevista"
            LP.Col(vCFPrev, 0).Caracteres = 8
            LP.Col(vCFPrev, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFPrev, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFPrev, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFUlt, 0).Cabecera = "Última"
            LP.Col(vCFUlt, 0).Caracteres = 8
            LP.Col(vCFUlt, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFUlt, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFUlt, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            If aAlf(0).Text = "*" Then
                LP.Col(vCPro, 0).Cabecera = "Proveedor"
                LP.Col(vCPro, 0).Caracteres = 50
            Else
                LP.Col(vCPro, 0).Cabecera = ""
                LP.Col(vCPro, 0).Caracteres = 0
            End If

            LP.Col(vCSit, 0).Cabecera = "Situación"
            LP.Col(vCSit, 0).Caracteres = 10

            If aChk(0).Checked = True Then
                LP.Col(vCImp, 0).Cabecera = "Importe"
                LP.Col(vCImp, 0).Caracteres = 10
                LP.Col(vCImp, 0).Decimales = 2
                LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCImp, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            Else
                LP.Col(vCImp, 0).Cabecera = ""
                LP.Col(vCImp, 0).Caracteres = 0
            End If
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Fechas Entrega", vCFPrev.ToString.PadLeft(2, "0") & vCFUlt.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor..: " & IIf(aAlf(0).Text = "*", pnDesProveedor.Text, aAlf(0).Text & " - " & pnDesProveedor.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            If aOpt(1).Checked = True Then
                LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Orden......: Proveedor, Fecha, Nº Pedido", "0000000000", "Consolas", "08SNN")
            Else
                LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Orden......: Fecha, Nº Pedido", "0000000000", "Consolas", "08SNN")
            End If

            LP.Titulo = "INFORME DE PEDIDOS A PROVEEDORES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFec, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)
            LP.Col(vCNum, 0).Detalle = vSQLLectura("Serie") & "/" & vSQLLectura("Numero")
            LP.Col(vCFPrev, 0).Detalle = fnValidaFecha(vSQLLectura("FechaEntrega"), SentidoFecha.F_Leer)
            LP.Col(vCFUlt, 0).Detalle = fnValidaFecha(vSQLLectura("FechaUltRecep"), SentidoFecha.F_Leer)

            If aAlf(0).Text = "*" Then
                If aOpt(1).Checked = True Then 'ordenado por Proveedor
                    LP.Col(vCPro, 0).Detalle = ""
                    '---- Controlar cambio de Proveedor -------------------------------------
                    If vProveedor <> vSQLLectura("proveedor") Then
                        If vProveedor <> "" Then sbImprimirTotalProveedor() 'Total Proveedor
                        vProveedor = vSQLLectura("proveedor")
                        LP.Col(vCPro, 0).Detalle = vSQLLectura("proveedor") & " - " & lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "codigo='" & vSQLLectura("proveedor") & "'")
                    End If
                    '------------------------------------------------------------------------
                Else
                    LP.Col(vCPro, 0).Detalle = vSQLLectura("proveedor") & " - " & lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "codigo='" & vSQLLectura("proveedor") & "'")
                End If
            Else
                LP.Col(vCPro, 0).Detalle = ""
            End If

            Select Case vSQLLectura("Situacion") '0=Pendiente de Recibir / 1=Recibido / 2=Anulado
                Case "0"
                    LP.Col(vCSit, 0).Detalle = "En Preparación"
                    LP.Col(vCSit, 0).ForeColorDetalle = Color.Black.ToArgb

                Case "1"
                    LP.Col(vCSit, 0).Detalle = "Recibido"
                    LP.Col(vCSit, 0).ForeColorDetalle = Color.Green.ToArgb

                Case "2"
                    LP.Col(vCSit, 0).Detalle = "Anulado"
                    LP.Col(vCSit, 0).ForeColorDetalle = Color.Red.ToArgb

                Case "3"
                    LP.Col(vCSit, 0).Detalle = "En Curso"
                    LP.Col(vCSit, 0).ForeColorDetalle = Color.Red.ToArgb

            End Select

            If aChk(0).Checked = True Then
                LP.Col(vCImp, 0).Detalle = vSQLLectura("Total")
            Else
                LP.Col(vCImp, 0).Detalle = ""
            End If

            vPedidosPro = vPedidosPro + 1
            vTotalPro = vTotalPro + vSQLLectura("total")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""
        Dim vOrden As String = ""

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            vProveedor = ""
            vPedidosPro = 0
            vTotalPro = 0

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de Pedidos a Proveedores", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If



            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then                
                aFec(0).Text = "01/" & Now.Month.ToString.PadLeft(2, "0") & "/" & Now.Year
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------



            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroSQL = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            'PROVEEDOR
            If aAlf(0).Text <> "*****" Then
                vFiltroSQL = vFiltroSQL & " AND Proveedor='" & aAlf(0).Text & "'"
            End If

            If aOpt(0).Checked = True Then
                vOrden = " ORDER BY Fecha,Serie,Numero"
            Else
                vOrden = " ORDER BY Proveedor,Fecha,Serie,Numero"
            End If
            '--------------------------------------------------------------------------------------



            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iCPPro)

            For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
                Dim vTablaCPPro As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iCPPro).Tabla) & "]"

                If fnExisteTabla(vTablaCPPro) = True Then 'Comprobar si existe la tabla
                    vSQL = "SELECT * FROM " & vTablaCPPro & " WHERE " & vFiltroSQL & " " & vOrden

                    Try
                        vSQLLectura = lsTablasLocal(iAux1).SeleccionarSQLaDataReader(vSQL)
                        If IsNothing(vSQLLectura) = False Then
                            Do Until vSQLLectura.Read = False
                                sbDetalle()
                                If vCancela_Impresion = True Then Exit Do
                            Loop
                            If vSQLLectura.HasRows = True Then sbImprimirTotalProveedor()
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Lectura] [vSQL=" & vSQL & "] - " & ex.Message)
                    End Try
                End If
            Next
            '=====================================================================================================

            If IsNothing(vSQLLectura) = False Then
                If vSQLLectura.IsClosed = False Then vSQLLectura.Close()
                vSQLLectura = Nothing
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))

    End Sub

    Private Sub sbImprimirTotalProveedor()

        Try

            LP.Totales.ColumnasTotal = vCSit.ToString.PadLeft(2, "0")
            LP.Totales.Detalle = vPedidosPro

            If aChk(0).Checked = True Then
                LP.Totales.ColumnasTotal = LP.Totales.ColumnasTotal & "|" & vCImp.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = "     [" & LP.Totales.Detalle & "]|" & vTotalPro
            End If

            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha

            If aOpt(1).Checked = True Then
                LP.Totales.TotTexto = "Total Pedidos Proveedor: "
                LP.Totales.Linea = False
                LP.ImprimeLineaEnBlanco()
                LP.ImprimeTotal(0)
                LP.ImprimeLinea()
            Else
                LP.Totales.TotTexto = "Total Pedidos: "
                LP.Totales.Linea = True
                LP.ImprimeTotal(0)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        vPedidosPro = 0
        vTotalPro = 0

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 22, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 5)

    End Sub

#End Region



End Class