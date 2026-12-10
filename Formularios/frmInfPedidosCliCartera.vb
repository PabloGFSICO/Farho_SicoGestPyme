Public Class frmInfPedidosCliCartera
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 15
    Dim vAMenu As Short = 5
    Dim peImpr As ePermisosEspeciales
    '-------------------------------

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    '---- Indices para las columnas del informe -------------
    Dim vCNum As Short = 0 'numero pedido
    Dim vCFec As Short = 1 'fecha pedido
    Dim vCFPrev As Short = 2 'Fecha Prevista entrega
    Dim vCFUlt As Short = 3 'Fecha Última entrega
    Dim vCRef As Short = 4 'referencia
    Dim vCDes As Short = 5 'descripción        
    Dim vCPed As Short = 6 'unidades pedidas
    '  Dim vCKgPed As Short = 7 'kg pedidos
    Dim vCRec As Short = 7 'unidades servidas
    '   Dim vCKgSer As Short = 9 'kg servidos
    Dim vCPen As Short = 8 'unidades pendientes
    '    Dim vCKgPen As Short = 11 'kg pendientes
    '--------------------------------------------------------

    Dim vProveedor As String = ""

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

            'sbMirarPermisosEspeciales() 'lopd

            vSalir = False

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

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
                If fnDialogoSeleccionaImpresora(vNMenu, vAMenu) = True Then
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

            LP.MaximoNumeroColumnas = 12
            LP.Columnas(0) = 12


            '---- Cargo los textos ----------------------------
            LP.Col(vCNum, 0).Cabecera = "Nº Pedido"
            LP.Col(vCNum, 0).Caracteres = 15
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFec, 0).Cabecera = "Fecha"
            LP.Col(vCFec, 0).Caracteres = 12
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFPrev, 0).Cabecera = "Prevista"
            LP.Col(vCFPrev, 0).Caracteres = 12
            LP.Col(vCFPrev, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFPrev, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFPrev, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFUlt, 0).Cabecera = "Última"
            LP.Col(vCFUlt, 0).Caracteres = 12
            LP.Col(vCFUlt, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFUlt, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFUlt, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = 15

            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 40

            LP.Col(vCPed, 0).Cabecera = "Pedido"
            LP.Col(vCPed, 0).Caracteres = 8
            LP.Col(vCPed, 0).Decimales = vDecimales.Unidades
            LP.Col(vCPed, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCPed, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCRec, 0).Cabecera = "Servido"
            LP.Col(vCRec, 0).Caracteres = 8
            LP.Col(vCRec, 0).Decimales = vDecimales.Unidades
            LP.Col(vCRec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCRec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCPen, 0).Cabecera = "Pendiente"
            LP.Col(vCPen, 0).Caracteres = 8
            LP.Col(vCPen, 0).Decimales = vDecimales.Unidades
            LP.Col(vCPen, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCPen, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Fechas Entrega|Cantidades", vCFPrev.ToString.PadLeft(2, "0") & vCFUlt.ToString.PadLeft(2, "0") & "|" & vCPed.ToString.PadLeft(2, "0") & vCPen.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE PEDIDOS DE CLIENTES EN CARTERA"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            '---- Controlar cambio de Proveedor -------------------------------------
            If vProveedor <> lsTablas(iAux1).Lector("Cliente") Then
                If vProveedor <> "" Then LP.ImprimeLinea()
                vProveedor = lsTablas(iAux1).Lector("Cliente")

                If vProveedor.Trim = "" Then
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "(Sin cliente asignado)", "0000000000", "Consolas", "10SNN")
                Else
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, lsTablas(iAux1).Lector("Cliente") & " - " & lsTablas(iAux1).Lector("NombreCliente"), "0000000000", "Consolas", "10SNN")
                End If
            End If
            '------------------------------------------------------------------------
            LP.Col(vCNum, 0).Detalle = lsTablas(iAux1).Lector("año") & "-" & lsTablas(iAux1).Lector("Serie") & "/" & lsTablas(iAux1).Lector("Numero")
            LP.Col(vCFec, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("FechaPedido"), SentidoFecha.F_Leer)
            LP.Col(vCFPrev, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("FechaEntrega"), SentidoFecha.F_Leer)
            LP.Col(vCFUlt, 0).Detalle = fnValidaFecha(lsTablas(iAux1).Lector("FechaUltEntre"), SentidoFecha.F_Leer)
            LP.Col(vCRef, 0).Detalle = lsTablas(iAux1).Lector("referencia")
            LP.Col(vCDes, 0).Detalle = lsTablas(iAux1).Lector("descripcion")
            LP.Col(vCPed, 0).Detalle = lsTablas(iAux1).Lector("unidades")
            LP.Col(vCRec, 0).Detalle = lsTablas(iAux1).Lector("UniEntre")
            LP.Col(vCPen, 0).Detalle = lsTablas(iAux1).Lector("unidades") - lsTablas(iAux1).Lector("uniEntre")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False

            LP.Apaisado = True

            vProveedor = ""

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de Pedidos de clientes en cartera", peImpr.Email)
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



            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iDPCli, Me.Name)

            '---- Crear SQL para la lectura ---------------------            
            Dim vSQLFechaEntrega As String = "isnull((select FechaEntrega from " & lsTablas(iCPCli).Tabla_Parseada & " Where año=d.año and Numero=d.numero and serie=d.serie),0) AS FechaEntrega"
            Dim vSQLFechaPedido As String = "isnull((select Fecha from " & lsTablas(iCPCli).Tabla_Parseada & " where año=d.año and Numero=d.numero and serie=d.serie),0)"
            Dim vFiltroFecha As String = vSQLFechaPedido & ">=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND " & vSQLFechaPedido & "<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            Dim vSQLNombreCliente As String = "isnull((select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=d.cliente),'') as NombreCliente"
            vSQL = "SELECT *, " & vSQLFechaEntrega & "," & vSQLFechaPedido & " as FechaPedido, " & vSQLNombreCliente & " FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE " & vFiltroFecha & " ORDER BY Cliente,Serie,Numero,Linea"
            '----------------------------------------------------            



            Try

                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        sbDetalle()
                        If vCancela_Impresion = True Then Exit Do
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message)
            End Try
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 27, False)

        ' Pongo el Acceso del Cliente
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

#End Region



End Class