Public Class frmInfArtinovalorados
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQLLectura1 As SqlClient.SqlDataReader

    Dim Tot1 As Double
    Dim ImpoAlba As Double
    Dim ImpoCliente As Double
    Dim IPlba As Double
    Dim IPabo As Double
    Dim L1 As String
    Dim L2 As String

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
                If fnDialogoSeleccionaImpresora(4, 4) = True Then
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

            LP.Col(0, 0).Cabecera = "Cliente"
            LP.Col(1, 0).Cabecera = "Albarán"
            LP.Col(2, 0).Cabecera = "Referencia"
            LP.Col(3, 0).Cabecera = "Descripción"
            LP.Col(4, 0).Cabecera = "Unidades"


            LP.Col(0, 0).Caracteres = 50
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(0, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(1, 0).Caracteres = 14
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(2, 0).Caracteres = vConfig.vDisgitosReferencia
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(3, 0).Caracteres = 50
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto : LP.Col(3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda : LP.Col(3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(4, 0).Caracteres = 10
            LP.Col(4, 0).Decimales = vDecimales.Unidades
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha...: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha...: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME ARTICULOS NO VALORADOS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            If vSQLLectura("Cliente") = "99999" Then
                LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-Cliente de Contado"
            Else
                LP.Col(0, 0).Detalle = vSQLLectura("Cliente") & "-" & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "codigo='" & vSQLLectura("Cliente") & "'")
            End If
            LP.Col(1, 0).Detalle = vSQLLectura("TipoDoc") & "-" & vSQLLectura("Serie") & "-" & vSQLLectura("LetraSerie") & "/" & vSQLLectura("Numero")
            LP.Col(2, 0).Detalle = vSQLLectura("Referencia")
            LP.Col(3, 0).Detalle = vSQLLectura("Descripcion")
            LP.Col(4, 0).Detalle = vSQLLectura("Unidades")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""
        Dim vFiltroFecha As String = ""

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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de artículos no valorados", peImpr.Email)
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

            ' Unidades
            vFiltroSQL = vFiltroSQL & " and TotalLinea='0'"

            ' Referencia
            vFiltroSQL = vFiltroSQL & " and Referencia <> '.' and Referencia <> 'NRSC'"


            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, Idet, Me.Name)

            'Crear SQL para la lectura

            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltroSQL & " ORDER BY Fecha"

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


            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 30, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 4, 4)

    End Sub

#End Region



End Class