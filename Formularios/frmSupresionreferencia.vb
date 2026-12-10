Public Class frmSupresionreferencia
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Pro As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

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

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                aAlf(0).Text = "" : aAlf(1).Text = "" : pnDesFamilia.Text = ""
                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
            Case 1
                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"
        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'familia
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iFam).Status = 4 Then
                    aAlf(vIndice).Focus() : Exit Sub
                End If


            Case 1 'proveedor
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text <> "*****" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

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
                        aAlf(vIndice + 1).Focus()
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
                        btnOpciones_00.Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Impresora
                    sbLectura()
                    aAlf(0).Focus()
                Case 1 'Fin
                    Me.Close()
                    Exit Sub
            End Select



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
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

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            pnDesProveedor.Text = "( ***** ) - Todos los Proveedores"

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

    Private Sub sbLectura()
        Dim Vsentencia1 As String = ""
        Dim Vsentencia2 As String = ""
        Dim Vsentencia3 As String = ""
        Dim Vsentencia4 As String = ""
        Dim Vsentencia5 As String = ""
        Dim Vsentencia7 As String = ""
        Dim Vsentencia8 As String = ""
        Dim Vsentencia9 As String = ""


        If MsgBox("Confirme la Supresión de las Referencias.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
            aAlf(0).Focus()
            Exit Sub
        End If

        Try

            'Eliminar Stock almacenes
            If aAlf(1).Text = "*****" Then
                Vsentencia1 = "Delete FROM " & lsTablas(IArAl).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia2 = "Delete FROM " & lsTablas(iPre).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia3 = "Delete FROM " & lsTablas(iEArt).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia4 = "Delete FROM " & lsTablas(iPCom).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia5 = "Delete FROM " & lsTablas(iDtCan).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia7 = "Delete FROM " & lsTablas(iStLot).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia8 = "Delete FROM " & lsTablas(iLot).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "')"

                Vsentencia9 = "Delete FROM " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "'"

            Else

                Vsentencia1 = "Delete FROM " & lsTablas(IArAl).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia2 = "Delete FROM " & lsTablas(iPre).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia3 = "Delete FROM " & lsTablas(iEArt).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia4 = "Delete FROM " & lsTablas(iPCom).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia5 = "Delete FROM " & lsTablas(iDtCan).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia7 = "Delete FROM " & lsTablas(iStLot).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia8 = "Delete FROM " & lsTablas(iLot).Tabla_Parseada & " where referencia in (select referencia from " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "')"

                Vsentencia9 = "Delete FROM " & lsTablas(iArt).Tabla_Parseada & " where familia='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "'"

            End If

            Dim vComandSQL As New SqlClient.SqlCommand(Vsentencia1 & ";" & Vsentencia2 & ";" & Vsentencia3 & ";" & Vsentencia4 & ";" & Vsentencia5 & ";" & Vsentencia7 & ";" & Vsentencia8 & ";" & Vsentencia9, sqlConexion)

            MsgBox(vComandSQL.ExecuteNonQuery() & " registros eliminados.", MsgBoxStyle.Information)

            vComandSQL.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 22)

    End Sub

#End Region


End Class