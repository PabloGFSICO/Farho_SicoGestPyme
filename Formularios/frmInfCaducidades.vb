Public Class frmInfCaducidades
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vCompara As String = "" 'para controlar el cambio        

    '=====================================================
    'columnas del informe
    '=====================================================
    Dim vCArt As Integer = 0 'Articulo
    Dim vCLot As Integer = 1 'Lote
    Dim vCFCad As Integer = 2 'Fecha caducidad
    Dim vCDi As Integer = 3 'Dias    
    '=====================================================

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

        Select Case vIndice
            Case 0 'Referencia
                If Not peF2Art.Acceso Then
                    MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                    Exit Sub
                End If

                If peF2Art.Email Then
                    sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                End If

                vIdxTablaBusca = iArt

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

    Private Sub Me_aAlf_SicoText_Leave(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Leave

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'referencia
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    pnDesArticulo.Text = "Todos los Artículos"
                    Exit Sub
                End If

                pnDesArticulo.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesArticulo.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If
        End Select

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

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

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
                If fnDialogoSeleccionaImpresora(1, 13) = True Then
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

            If fnAbreTablaAux(iAuxStkLot, iStLot, Me.Name) = False Then Exit Function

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

            LP.MaximoNumeroColumnas = 4
            LP.Columnas(0) = 4



            '---- Cargo los textos ----------------------------
            If aAlf(0).Text = "*" Then
                LP.Col(vCArt, 0).Cabecera = "Articulo"
                LP.Col(vCArt, 0).Caracteres = 40
            Else
                LP.MaximoNumeroColumnas = 3
                LP.Columnas(0) = 3

                vCLot = vCLot - 1
                vCFCad = vCFCad - 1
                vCDi = vCDi - 1
            End If

            LP.Col(vCLot, 0).Cabecera = "Lote"
            LP.Col(vCFCad, 0).Cabecera = "F.Caducidad"
            LP.Col(vCDi, 0).Cabecera = "Días"
            '--------------------------------------------------



            '---- cargo los datos a imprimir -------------------
            LP.Col(vCLot, 0).Caracteres = 20
            LP.Col(vCFCad, 0).Caracteres = 8 : LP.Col(vCFCad, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFCad, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCDi, 0).Caracteres = 8 : LP.Col(vCDi, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha : LP.Col(vCDi, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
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

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Articulo: " & aAlf(0).Text & " - " & pnDesArticulo.Text, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Límite Caducidad: " & aNum(0).Value & " días.", "0000000000", "", "10SNN")

            LP.Titulo = "INFORME DE CADUCIDADES PRÓXIMAS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()        

        Application.DoEvents()

        Try
            If LP.HojasTotales = 0 Then sbCabecera()

            If aAlf(0).Text <> "*" Or vSQLLectura("referencia") = vCompara Then
                LP.Col(vCArt, 0).Detalle = ""
            Else
                vCompara = vSQLLectura("referencia")
                LP.Col(vCArt, 0).Detalle = vSQLLectura("referencia") & " - " & lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & vSQLLectura("referencia") & "'")
            End If
            'If vSQLLectura("referencia") <> vCompara Then
            '    vCompara = vSQLLectura("referencia")
            '    LP.Col(vCArt, 0).Detalle = vSQLLectura("referencia") & " - " & lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & vSQLLectura("referencia") & "'")
            'Else
            '    LP.Col(vCArt, 0).Detalle = ""
            'End If

            LP.Col(vCLot, 0).Detalle = vSQLLectura("Lote")
            LP.Col(vCFCad, 0).Detalle = fnValidaFecha(vSQLLectura("FechaCad"), SentidoFecha.F_Leer)

            '---- Comprobar caducidad ----------------------
            Dim vDias As Integer = DateDiff("d", Now.Date, fnValidaFecha(vSQLLectura("FechaCad"), SentidoFecha.F_Leer))
            If vDias < 0 Then
                LP.Col(vCDi, 0).Detalle = "CADUCADO"
            Else
                LP.Col(vCDi, 0).Detalle = vDias
            End If
            '-----------------------------------------------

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

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            If aAlf(0).Text.Substring(0, 1) <> "*" Then
                vFiltroSQL = " WHERE referencia='" & aAlf(0).Text & "'"
            End If

            vFiltroSQL = vFiltroSQL & " ORDER BY Referencia,FechaCad"
            '===================================================================================



            '=====================================================================================================
            ' LEER DATOS
            '=====================================================================================================
            vCompara = "-"
            fnAbreTablaAux(iAux1, iLot, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT * FROM " & lsTablas(iLot).Tabla_Parseada & vFiltroSQL

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                Do Until vSQLLectura.Read = False
                    'Comprobar si la Fecha de Caducidad es mayor de los días indicados
                    If vSQLLectura("FechaCad") > 0 Then
                        If fnValidaFecha(vSQLLectura("FechaCad"), SentidoFecha.F_Leer) <= DateAdd("d", aNum(0).Value, Now.Date) Then
                            If fnDameStock(vSQLLectura("Referencia")) > 0 Then
                                sbDetalle()
                            End If
                        End If                        
                        If vCancela_Impresion = True Then Exit Do
                    End If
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

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 13)

    End Sub

#End Region



End Class