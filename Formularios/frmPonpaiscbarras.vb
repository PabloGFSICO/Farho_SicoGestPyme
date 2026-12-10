
Public Class frmPonpaiscbarras


#Region "Definiciones"
    Dim peF2Pro As ePermisosEspeciales
    Dim vIndice As Short


#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()

    End Sub

#End Region

#Region "Eventos del Formulario"

    Private Sub frmCambiancriador_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub frmCambiancriador_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            sbMirarPermisosEspeciales() 'lopd

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub frmCambiancriador_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
    End Sub


#End Region



    Private Sub frmCambiancriador_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter
        vIndice = aAlf.Index(sender)


        Try

            Select Case vIndice
                Case 0 'codigo
                    aAlf(0).Text = "" : aAlf(1).Text = "" : Pndesde.Text = ""
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub frmCambiancriador_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        Try
            vIndice = aAlf.Index(sender)
            Select Case vIndice
                Case 0
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(5, "0")
                    Pndesde.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        Pndesde.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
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
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Bt_00_Click(sender As System.Object, e As System.EventArgs)
        Try
            If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
            If aAlf(1).Text = "" Then aAlf(1).Focus() : Exit Sub


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Bt_01_Click(sender As System.Object, e As System.EventArgs) Handles Bt_01.Click
        Cambia_Cbarras()
        Cursor = Cursors.Default
        aAlf(0).Focus()

    End Sub


    Private Sub Bt_02_Click(sender As System.Object, e As System.EventArgs) Handles Bt_02.Click
        Me.Close()
    End Sub


    Sub Cambia_Cbarras()
        Cursor = Cursors.WaitCursor
        Try
            lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET CodBarras ='" & aAlf(1).Text & "' + Codbarras where Proveedor='" & aAlf(0).Text & "' and len(codbarras) > 1 and len(codbarras) < 13 ")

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
        'fnMira_Acceso(eTipoAcceso.Acceso, 1, 15)

    End Sub

End Class

