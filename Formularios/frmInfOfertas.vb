Public Class frmInfOfertas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Cli As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQLLectura1 As SqlClient.SqlDataReader

    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vCFec As Integer = 0 'fecha
    Dim vCNum As Integer = 1 'numero oferta
    Dim vCCli As Integer = 2 'cliente
    Dim vCSit As Integer = 3 'situacion
    Dim vCImp As Integer = 4 'importe    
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



#Region "Alf"

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aCbo(0).Focus()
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
            Case 0 'cliente
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text = "*****" Then
                    pnDesCliente.Text = "( ***** = Todos los Clientes )"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    aAlf(vIndice).Text = "*****"
                    pnDesCliente.Text = "( ***** = Todos los Clientes )"
                    aAlf(vIndice).Focus() : Exit Sub
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'cliente
                If aAlf(vIndice).Text = "" Then pnDesCliente.Text = "( ***** = Todos los Clientes )"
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

            aCbo(0).SelectedIndex = 0
            pnDesCliente.Text = "( ***** = Todos los Clientes )"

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

    Private Sub LP_FinalListado()
        aFec(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado()
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String)

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(2, 2) = True Then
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
            LP.Col(vCFec, 0).Cabecera = "Fecha"
            LP.Col(vCFec, 0).Caracteres = 8
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCNum, 0).Cabecera = "Nº Oferta"
            LP.Col(vCNum, 0).Caracteres = 13
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            If aAlf(0).Text = "*****" Then
                LP.Col(vCCli, 0).Cabecera = "Cliente"
                LP.Col(vCCli, 0).Caracteres = 40
            Else
                LP.Col(vCCli, 0).Cabecera = ""
                LP.Col(vCCli, 0).Caracteres = 0
            End If

            If aCbo(0).SelectedIndex = 0 Then
                LP.Col(vCSit, 0).Cabecera = "Situación"
                LP.Col(vCSit, 0).Caracteres = 10
            Else
                LP.Col(vCSit, 0).Cabecera = ""
                LP.Col(vCSit, 0).Caracteres = 0
            End If

            LP.Col(vCImp, 0).Cabecera = "Importe Oferta"
            LP.Col(vCImp, 0).Caracteres = 12
            LP.Col(vCImp, 0).Decimales = vDecimales.Venta
            LP.Col(vCImp, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            If aAlf(0).Text = "*****" Then
                LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente....: " & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")
            Else
                LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente....: " & aAlf(0).Text & " - " & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")
            End If
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Situación..: " & aCbo(0).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE OFERTAS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFec, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)
            LP.Col(vCNum, 0).Detalle = vSQLLectura("Serie") & "/" & vSQLLectura("Numero") & "-" & vSQLLectura("Sufijo")

            If aAlf(0).Text = "*****" Then
                If vSQLLectura("cliente") <> "99999" Then
                    LP.Col(vCCli, 0).Detalle = vSQLLectura("CLIENTE") & " - " & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & vSQLLectura("cliente") & "'")
                Else
                    LP.Col(vCCli, 0).Detalle = vSQLLectura("CLIENTE") & " - " & lsTablas(iOfe99999).Leer_Registro_Libre(lsTablas(iOfe99999).Tabla, "Nombre", "idoferta='" & vSQLLectura("id") & "'")
                End If
            Else
                LP.Col(vCCli, 0).Detalle = ""
            End If


            If aCbo(0).SelectedIndex = 0 Then
                Select Case vSQLLectura("Situacion")
                    Case "A" 'aceptada
                        LP.Col(vCSit, 0).Detalle = "Aceptada"

                    Case "P" 'pendiente
                        LP.Col(vCSit, 0).Detalle = "Pendiente"

                    Case "R" 'rechazada
                        LP.Col(vCSit, 0).Detalle = "Rechazada"
                End Select
            Else
                LP.Col(vCSit, 0).Detalle = ""
            End If

            If aCbo(0).SelectedIndex <> 2 Then
                LP.Col(vCImp, 0).Detalle = vSQLLectura("TotalNeto") + vSQLLectura("Portes") - vSQLLectura("Imp_Dto")
            Else  ' Leo las que estan aceptadas pero no todas las lineas
                Dim vSQLReader As SqlClient.SqlDataReader = lsTablas(iAux2).SeleccionarSQLaDataReader("SELECT sum(ImpoLinea) as SumaImpo FROM " & lsTablas(iAux2).Tabla_Parseada & " WHERE Serie='" & vSQLLectura("Serie") & "' AND Numero='" & vSQLLectura("Numero") & "' AND Sufijo='" & vSQLLectura("Sufijo") & "' and Aceptado='1' GROUP BY Serie,Numero,Sufijo")
                Try
                    If IsNothing(vSQLReader) = False Then
                        If vSQLReader.Read = True Then
                            LP.Col(vCImp, 0).Detalle = vSQLReader("SumaImpo")
                        End If
                        vSQLReader.Close()
                        vSQLReader = Nothing
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try


            End If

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de ofertas", peImpr.Email)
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
            vFiltroSQL = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

            'Cliente
            If aAlf(0).Text <> "*****" Then
                vFiltroSQL = vFiltroSQL & " AND Cliente='" & aAlf(0).Text & "'"
            End If

            'Situacion
            If aCbo(0).SelectedIndex > 0 Then
                vFiltroSQL = vFiltroSQL & " AND Situacion='" & aCbo(0).Text.Substring(0, 1) & "'"
            End If
            '--------------------------------------------------------------------------------------



            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iCOfe, Me.Name)
            fnAbreTablaAux(iAux2, iDOfe, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha,Serie,Numero,Sufijo"
            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        sbDetalle()
                        If vCancela_Impresion = True Then Exit Do
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            '=====================================================================================================


            If LP.HojasTotales > 0 Then
                '---- Total ----
                LP.Totales.ColumnasTotal = vCImp
                LP.Totales.Detalle = Format(Tot1)
                LP.Totales.TotTexto = "Total Ofertas.:"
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

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5
        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 25, False)

        ' Pongo el Acceso del Cliente
        fnMira_Acceso(eTipoAcceso.Acceso, 2, 2)

    End Sub

#End Region



End Class