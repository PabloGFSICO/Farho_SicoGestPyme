Public Class frmcambiafamilia


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim vIndiceLostfocus As Short
    '************************************************   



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

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub frmCambiancriador_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
    End Sub


#End Region



    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter
        vIndice = aAlf.Index(sender)


        Try

            Select Case vIndice
                Case 0 'codigo
                    aAlf(0).Text = "" : aAlf(1).Text = "" : Pndesde.Text = "" : Pnhasta.Text = ""
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        Try
            vIndiceLostfocus = aAlf.Index(sender)
            Select Case vIndiceLostfocus
                Case 0
                    If aAlf(vIndiceLostfocus).FocoSiguiente <> aAlf(vIndiceLostfocus + 1).hWnd Then Exit Sub
                    If aAlf(vIndiceLostfocus).Text = "" Then aAlf(vIndiceLostfocus).Focus() : Exit Sub
                    Pndesde.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        Pndesde.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If

                Case 1
                    If aAlf(vIndiceLostfocus).FocoSiguiente <> Bt_01.hWnd Then Exit Sub
                    If aAlf(vIndiceLostfocus).Text = "" Then aAlf(vIndiceLostfocus).Focus() : Exit Sub
                    Pnhasta.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        Pnhasta.Text = ""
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
                    vIdxTablaBusca = iFam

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



                Case 1 'Familia
                    vIdxTablaBusca = iFam

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        Bt_01.Focus()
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
        Cambia_Familia()
        Cursor = Cursors.Default
        aAlf(0).Focus()

    End Sub


    Private Sub Bt_02_Click(sender As System.Object, e As System.EventArgs) Handles Bt_02.Click
        Me.Close()
    End Sub


    Sub Cambia_Familia()
        Cursor = Cursors.WaitCursor
        Try
            lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada & " SET Familia  ='" & aAlf(1).Text & "' where Familia='" & aAlf(0).Text & "'")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub
End Class

