Public Class frmInfCobros

#Region "Declaraciones"
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vCFec As Integer = 0 'fecha Cobro
    Dim vCNum As Integer = 1 'numero Factura
    Dim vCCli As Integer = 2 'cliente
    Dim vCImp As Integer = 3 'Importe Cobro
    Dim vCTipo As Integer = 4 'Tipo    
    '=====================================================
    Dim Tot1 As Double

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
            CentraForm()

            vSalir = False

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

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
            LP.Col(vCFec, 0).Cabecera = "Fecha Cobro"
            LP.Col(vCFec, 0).Caracteres = 8
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCNum, 0).Cabecera = "Nº Factura"
            LP.Col(vCNum, 0).Caracteres = 13
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCCli, 0).Cabecera = "Cliente"
            LP.Col(vCCli, 0).Caracteres = 40

            LP.Col(vCImp, 0).Cabecera = "Importe"
            LP.Col(vCImp, 0).Caracteres = 12
            LP.Col(vCImp, 0).Decimales = vDecimales.Venta
            LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero

            LP.Col(vCTipo, 0).Cabecera = "Tipo Cobro"
            LP.Col(vCTipo, 0).Caracteres = 1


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


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE COBROS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFec, 0).Detalle = fnValidaFecha(lsTablas(Icobros).Lector("Fecha_Cobro"), SentidoFecha.F_Leer)
            LP.Col(vCNum, 0).Detalle = lsTablas(Icobros).Lector("Tipo_Ftra") & "-" & lsTablas(Icobros).Lector("Serie") & "/" & lsTablas(Icobros).Lector("Numero_Factura")
            LP.Col(vCCli, 0).Detalle = lsTablas(Icobros).Lector("Cliente") & "-" & lsTablas(Icobros).Lector("NombreCliente")
            LP.Col(vCImp, 0).Detalle = lsTablas(Icobros).Lector("Importe_Cobro")
            LP.Col(vCTipo, 0).Detalle = lsTablas(Icobros).Lector("Tipo")

            Tot1 = Tot1 + SDbl(LP.Col(vCImp, 0).Detalle)

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            Tot1 = 0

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de cobros", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------



            '---- Crear el filtro ----------------------------------------------------------------
            'Fecha
            vFiltroSQL = "Fecha_Cobro>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha_Cobro<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            Dim vCposCliente As String = "ISNULL((Select NombreComercial FROM " & lsTablas(iCli).Tabla_Parseada & " Where Codigo=g.Cliente),'<<NO EXISTE>>') as NombreCliente"
            '--------------------------------------------------------------------------------------



            'Crear SQL para la lectura
            vSQL = "SELECT *," & vCposCliente & " FROM " & lsTablas(Icobros).Tabla_Parseada & "g WHERE " & vFiltroSQL & " ORDER BY Fecha_Cobro,Tipo_Ftra,Serie,Numero_Factura"

            lsTablas(Icobros).Lector_Cargar(vSQL)

            Try
                Do Until lsTablas(Icobros).Lector.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            '=====================================================================================================


            If LP.HojasTotales > 0 Then
                '---- Total ----
                LP.Totales.ColumnasTotal = vCImp
                LP.Totales.Detalle = Format(Tot1)
                LP.Totales.TotTexto = "Total Cobros.:"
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

        lsTablas(Icobros).Lector_Cerrar()

    End Sub

    Private Sub FocoG_GotFocus(sender As Object, e As EventArgs) Handles FocoG.GotFocus
        oBotonera.Botones(0).Focus()
    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 39, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 7, 2)

    End Sub

#End Region

End Class