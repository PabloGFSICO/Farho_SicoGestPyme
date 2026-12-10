Public Class frmInfPedidosProCartera
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

    '---- Indices para las columnas del informe -------------
    Dim vCNum As Integer = 0 'numero pedido
    Dim vCFec As Integer = 1 'fecha pedido
    Dim vCFPrev As Integer = 2 'Fecha Prevista entrega
    Dim vCFUlt As Integer = 3 'Fecha Última entrega
    Dim vCRef As Integer = 4 'referencia
    Dim vCDes As Integer = 5 'descripción
    Dim vCPed As Integer = 6 'Cantidad pedida (Unidades/Kg según configuración)
    Dim vCRec As Integer = 7 'Cantidad Recibida (Unidades/Kg según configuración)
    Dim vCPen As Integer = 8 'Cantidad pendiente (Pedida-Recibida)
    Dim vCCto As Integer = 9 'Precio costo
    Dim vCDto1 As Integer = 10 '%Dto1
    Dim vCDto2 As Integer = 11 '%Dto2
    Dim vCDto3 As Integer = 12 '%Dto3
    Dim vCDto4 As Integer = 13 '%Dto4
    Dim vCImp As Integer = 14 'Importe 
    '--------------------------------------------------------

    Dim vProveedor As String = ""
    Dim vTotalPro As Double = 0 'Total importe proveedor
    Dim vTotalGeneral As Double 'total importe general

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
                If fnDialogoSeleccionaImpresora(3, 6) = True Then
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

            If aChk(0).Checked = True Then
                LP.MaximoNumeroColumnas = 15
                LP.Columnas(0) = 15
            Else
                LP.MaximoNumeroColumnas = 9
                LP.Columnas(0) = 9
            End If

            '---- Cargo los textos ----------------------------
            LP.Col(vCNum, 0).Cabecera = "Nº Pedido"
            LP.Col(vCNum, 0).Caracteres = 10
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFec, 0).Cabecera = "Fecha"
            LP.Col(vCFec, 0).Caracteres = 8
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFPrev, 0).Cabecera = "Prevista"
            LP.Col(vCFPrev, 0).Caracteres = 8
            LP.Col(vCFPrev, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFPrev, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFPrev, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFUlt, 0).Cabecera = "Última"
            LP.Col(vCFUlt, 0).Caracteres = 8
            LP.Col(vCFUlt, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFUlt, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFUlt, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = 20

            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 50

            LP.Col(vCPed, 0).Cabecera = "Pedidas"
            LP.Col(vCPed, 0).Caracteres = 10
            LP.Col(vCPed, 0).Decimales = vDecimales.Unidades
            LP.Col(vCPed, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCPed, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCRec, 0).Cabecera = "Recibidas"
            LP.Col(vCRec, 0).Caracteres = 10
            LP.Col(vCRec, 0).Decimales = vDecimales.Unidades
            LP.Col(vCRec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCRec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCPen, 0).Cabecera = "Pendientes"
            LP.Col(vCPen, 0).Caracteres = 10
            LP.Col(vCPen, 0).Decimales = vDecimales.Unidades
            LP.Col(vCPen, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCPen, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            If aChk(0).Checked = True Then
                LP.Col(vCCto, 0).Cabecera = "P.Costo"
                LP.Col(vCCto, 0).Caracteres = 12
                LP.Col(vCCto, 0).Decimales = vDecimales.Costo
                LP.Col(vCCto, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCCto, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(vCDto1, 0).Cabecera = "%Dto"
                LP.Col(vCDto1, 0).Caracteres = 5
                LP.Col(vCDto1, 0).Decimales = 2
                LP.Col(vCDto1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCDto1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(vCDto2, 0).Cabecera = "%Dto"
                LP.Col(vCDto2, 0).Caracteres = 5
                LP.Col(vCDto2, 0).Decimales = 2
                LP.Col(vCDto2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCDto2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(vCDto3, 0).Cabecera = "%Dto"
                LP.Col(vCDto3, 0).Caracteres = 5
                LP.Col(vCDto3, 0).Decimales = 2
                LP.Col(vCDto3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCDto3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(vCDto4, 0).Cabecera = "%Dto"
                LP.Col(vCDto4, 0).Caracteres = 5
                LP.Col(vCDto4, 0).Decimales = 2
                LP.Col(vCDto4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCDto4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

                LP.Col(vCImp, 0).Cabecera = "Importe"
                LP.Col(vCImp, 0).Caracteres = 12
                LP.Col(vCImp, 0).Decimales = 2
                LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCImp, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            End If
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Fechas Entrega|Cantidades", vCFPrev.ToString.PadLeft(2, "0") & vCFUlt.ToString.PadLeft(2, "0") & "|" & vCPed.ToString.PadLeft(2, "0") & vCPen.ToString.PadLeft(2, "0"))

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE PEDIDOS A PROVEEDORES EN CARTERA"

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
            If vProveedor <> vSQLLectura("proveedor") Then
                If vProveedor <> "" Then sbImprimirTotalProveedor() 'Total Proveedor
                vProveedor = vSQLLectura("proveedor")
                If vProveedor.Trim = "" Then
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "(Sin Proveedor asignado)", "0000000000", "Consolas", "08SNN")
                Else
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, vSQLLectura("proveedor") & " - " & lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "codigo='" & vSQLLectura("proveedor") & "'"), "0000000000", "Consolas", "08SNN")
                End If
            End If
            '------------------------------------------------------------------------

            LP.Col(vCNum, 0).Detalle = vSQLLectura("Serie") & "/" & vSQLLectura("Numero")
            LP.Col(vCFec, 0).Detalle = fnValidaFecha(vSQLLectura("FechaPedido"), SentidoFecha.F_Leer)
            LP.Col(vCFPrev, 0).Detalle = fnValidaFecha(vSQLLectura("FechaEntrega"), SentidoFecha.F_Leer)
            LP.Col(vCFUlt, 0).Detalle = fnValidaFecha(vSQLLectura("FechaUltRecep"), SentidoFecha.F_Leer)
            LP.Col(vCRef, 0).Detalle = vSQLLectura("referencia")
            LP.Col(vCDes, 0).Detalle = vSQLLectura("descripcion")
            LP.Col(vCPed, 0).Detalle = vSQLLectura("unidades")
            LP.Col(vCRec, 0).Detalle = vSQLLectura("UniRecep")
            LP.Col(vCPen, 0).Detalle = vSQLLectura("unidades") - vSQLLectura("uniRecep")

            If aChk(0).Checked = True Then
                LP.Col(vCCto, 0).Detalle = vSQLLectura("precio")
                LP.Col(vCDto1, 0).Detalle = vSQLLectura("Dto1")
                LP.Col(vCDto2, 0).Detalle = vSQLLectura("Dto2")
                LP.Col(vCDto3, 0).Detalle = vSQLLectura("Dto3")
                LP.Col(vCDto4, 0).Detalle = vSQLLectura("Dto4")
                LP.Col(vCImp, 0).Detalle = vSQLLectura("TotalLinea")

                vTotalPro = vTotalPro + vSQLLectura("TotalLinea")
                vTotalGeneral = vTotalGeneral + vSQLLectura("TotalLinea")
            End If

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

            If aChk(0).Checked = True Then
                LP.Apaisado = True
            Else
                LP.Apaisado = False
            End If

            vProveedor = ""
            vTotalPro = 0
            vTotalGeneral = 0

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de Pedidos a Proveedores en Cartera", peImpr.Email)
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
            fnAbreTablaAux(iAux1, iDPPro, Me.Name)

            '---- Crear SQL para la lectura ---------------------
            Dim vSQLFechaPedido As String = "(select Fecha from " & lsTablas(iCPPro).Tabla_Parseada & " where Numero=d.numero and serie=d.serie)"
            Dim vFiltroFecha As String = vSQLFechaPedido & ">=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND " & vSQLFechaPedido & "<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            vSQL = "SELECT *, " & vSQLFechaPedido & " as FechaPedido FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE " & vFiltroFecha & " ORDER BY Proveedor,Serie,Numero,Linea"
            '----------------------------------------------------

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try

                Do Until vSQLLectura.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop

                If vSQLLectura.HasRows = True Then sbImprimirTotalProveedor()

            Catch ex As Exception
                sbOnERROR(Name, ex.Message)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbImprimirTotalProveedor()

        Try

            If aChk(0).Checked = True Then
                LP.Totales.ColumnasTotal = vCImp.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = vTotalPro
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.TotTexto = "Total Proveedor: "
                LP.Totales.Linea = False
                LP.ImprimeLineaEnBlanco()
                LP.ImprimeTotal(0)
            End If

            LP.ImprimeLinea()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        vTotalPro = 0

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 23, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 6)

    End Sub

#End Region



End Class