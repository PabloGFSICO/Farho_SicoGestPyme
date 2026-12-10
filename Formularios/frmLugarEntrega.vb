Public Class frmLugarEntrega
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    Dim peF2Cli As ePermisosEspeciales

    Private vIndice As Short
    Dim vFacturarA_Filtro As String = ""
    Dim vCodigo_Filtro As String = ""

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
            Case 0 'Buscar cliente
                If Not peF2Cli.Acceso Then
                    MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                    Exit Sub
                End If

                If peF2Cli.Email Then
                    sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                End If

                vIdxTablaBusca = iCli
                vFiltroBusca = "Codigo='" & vCodigo_Filtro & "' or FacturarA='" & vCodigo_Filtro & "' or Codigo='" & vFacturarA_Filtro & "'" 'seleccionar los distintos puntos de venta del cliente

                Application.DoEvents()

                Cursor = Cursors.WaitCursor
                AbreForm(frmBusquedaSQL, True)
                frmBusquedaSQL.Dispose()
                Cursor = Cursors.Default

                If vTraspasa <> "" Then
                    aAlf(vIndice).Tag = vTraspasa
                    vTraspasa = ""
                    If lsTablas(iCli).GetEqual("Codigo='" & aAlf(vIndice).Tag & "'") = True Then
                        aAlf(0).Text = lsTablas(iCli).Fila("NombreComercial")
                        aAlf(1).Text = lsTablas(iCli).Fila("Direccion")
                        aAlf(2).Text = lsTablas(iCli).Fila("CP")
                        aAlf(3).Text = lsTablas(iCli).Fila("Poblacion")
                        aAlf(4).Text = lsTablas(iCli).Fila("Provincia")
                    Else
                        aAlf(0).Tag = ""
                        aAlf(0).Text = ""
                        aAlf(1).Text = ""
                        aAlf(2).Text = ""
                        aAlf(3).Text = ""
                        aAlf(4).Text = ""
                    End If

                    aAlf(1).Focus()
                Else
                    aAlf(vIndice).Focus()
                End If



            Case 1 'buscar direccion del cliente
                vIdxTablaBusca = iDir
                vFiltroBusca = "Codigo='" & aAlf(0).Tag & "'"

                Application.DoEvents()

                Cursor = Cursors.WaitCursor
                AbreForm(frmBusquedaSQL, True)
                frmBusquedaSQL.Dispose()
                Cursor = Cursors.Default

                If vTraspasa <> "" Then
                    aAlf(vIndice).Tag = vTraspasa
                    vTraspasa = ""
                    If lsTablas(iDir).GetEqual("id='" & aAlf(vIndice).Tag & "'") = True Then
                        aAlf(1).Text = lsTablas(iDir).Fila("Direccion")
                        aAlf(2).Text = lsTablas(iDir).Fila("CP")
                        aAlf(3).Text = lsTablas(iDir).Fila("Poblacion")
                        aAlf(4).Text = lsTablas(iDir).Fila("Provincia")
                    Else
                        aAlf(0).Tag = ""
                        aAlf(0).Text = ""
                        aAlf(1).Text = ""
                        aAlf(2).Text = ""
                        aAlf(3).Text = ""
                        aAlf(4).Text = ""
                    End If

                    aAlf(2).Focus()
                Else
                    aAlf(vIndice).Focus()
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 2 'cp
                'If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice + 2).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))
        End Select

    End Sub

#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Select Case vIndice
            Case 0 'Aceptar
                '           Razon Social           Direccion              C.P.              Poblacion            Provincia
                vTraspasa = aAlf(0).Text & "|" & aAlf(1).Text & "|" & aAlf(2).Text & "|" & aAlf(3).Text & "|" & aAlf(4).Text

            Case 1 ' Fin                
                vTraspasa = ""
        End Select

        Me.Close()

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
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

            If fnAbrirTablas() = False Then vSalir = True

            '---- Leer datos ---------------------------------------------------
            Dim vDatosEntrega() As String = vTraspasa.Split("|")
            vTraspasa = ""
            vCodigo_Filtro = vDatosEntrega(0) 'codigo cliente
            vFacturarA_Filtro = vDatosEntrega(1) 'facturarA
            aAlf(0).Text = vDatosEntrega(2) 'nombre
            aAlf(1).Text = vDatosEntrega(3) 'direccion
            aAlf(2).Text = vDatosEntrega(4) 'cp
            aAlf(3).Text = vDatosEntrega(5) 'poblacion
            aAlf(4).Text = vDatosEntrega(6) 'provincia
            '-------------------------------------------------------------------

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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        'fnMira_Acceso(eTipoAcceso.Acceso, 7, 1)

    End Sub

#End Region



End Class