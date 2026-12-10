Public Class frmConfigEmail



#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    

    Dim WithEvents vSicoEMail As New SicoRed.Inet.SicoEmail

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGIna = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGIna", Me)
        'For Each AlfGIna As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    AddHandler AlfGIna.Enter, AddressOf Me.AlfGIna_Enter
        '    AddHandler AlfGIna.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGina As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    RemoveHandler AlfGina.Enter, AddressOf Me.AlfGIna_Enter
        '    RemoveHandler AlfGina.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick        

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                   
                    sbGrabar()
                    Close()
                    Exit Select

                Case 1 'SALIR                                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Probar envio
                    '==================================================================================
                    'COMPROBAR DATOS 
                    '==================================================================================
                    If aAlf(0).Text.Trim = "" Then 'Usuario
                        MsgBox("Introducir 'Usuario'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).Text.Trim = "" Then 'Contraseña
                        MsgBox("Introducir 'Contraseña'.", MsgBoxStyle.Exclamation)
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If vCorreo.ServidorSMTP.Trim = "" Then 'servidor
                        MsgBox("Servidor SMTP no configurado.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If vCorreo.PuertoSMTP.Trim = "" Then 'Puerto SMTP
                        MsgBox("Puerto SMTP no configurado.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '==================================================================================

                    With vSicoEMail
                        .ServidorSMTP = vCorreo.ServidorSMTP
                        .SSL = vCorreo.ConexionSSL
                        .PuertoSMTP = vCorreo.PuertoSMTP
                        .Usuario = aAlf(0).Text
                        .Codigo = aAlf(1).Text
                        .De = pnCorreo.Text
                        .Para = pnCorreo.Text
                        .TituloCorreo = "Correo de prueba"
                        .CuerpoCorreo = "Correo de prueba enviado desde SicoGestPyme por " & frmMenu.Barra.Panels(1).Text & "."
                        .CuerpoCorreo = .CuerpoCorreo & vbCrLf & "- Servidor SMTP: " & .ServidorSMTP & vbCrLf & " - SSL: " & .SSL & vbCrLf & " - Puerto SMTP: " & .PuertoSMTP & vbCrLf & " - E-mail: " & pnCorreo.Text & vbCrLf & " - Usuario: " & .Usuario & vbCrLf & " - Contraseña: " & .Codigo & vbCrLf
                        .CuerpoCorreoHTML = .CuerpoCorreo
                        .CuerpoCorreoHTML = .CuerpoCorreo.Replace(ControlChars.CrLf, "<BR>")
                        .ContentType = ""
                        .EnviarCorreo()
                    End With
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Check"

    Private Sub frmConfigEmail_aChk_SicoCheck_ValueChanged(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_ValueChanged

        vIndice = aChk.Index(sender)

        Try
            If vIndice = 0 Then 'mostrar caracteres
                If aChk(vIndice).Checked = True Then
                    aAlf(1).PasswordChar = ""
                Else
                    aAlf(1).PasswordChar = "@"
                End If
                aAlf(1).Focus()
            End If
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSicoEMail = Nothing
            vSalir = False
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            Me.Tag = vTraspasa 'Id del registro
            Me.Tag2 = vTraspasa2

            pnCorreo.Text = vTraspasa1

            If vTraspasa2 = "EMPRESAS" Then
                aAlf(0).Text = vCorreo.UsuarioGeneral
                aAlf(1).Text = vCorreo.PassGeneral
            Else
                aAlf(0).Text = vCorreo.UsuarioCorreo
                aAlf(1).Text = vCorreo.ClaveCorreo
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vTraspasa = ""
        vTraspasa1 = ""
        vTraspasa2 = ""

    End Sub

#End Region



#Region "SicoMail"

    Private Sub vSicoEMail_SendFail(Mensaje As String) Handles vSicoEMail.SendFail
        MsgBox(Mensaje, MsgBoxStyle.Critical)
    End Sub

    Private Sub vSicoEMail_SendSuccesfull(Mensaje As String) Handles vSicoEMail.SendSuccesfull
        MsgBox("Envío realizado correctamente a:" & vbCrLf & pnCorreo.Text, MsgBoxStyle.Information)
    End Sub

#End Region



    '==================================================================================================================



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

    Private Sub sbGrabar()

        Try

            If Me.Tag2 = "EMPRESAS" Then
                lsTablas(iOrg).GetDirect(SDbl(Me.Tag))
                lsTablas(iOrg).Fila("UsuarioEmailGeneral") = aAlf(0).Text
                lsTablas(iOrg).Fila("PassEmailGeneral") = fnEncriptar(aAlf(1).Text)
                lsTablas(iOrg).Update()

                If lsTablas(iOrg).Status <> 0 Then
                    sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    vCorreo.UsuarioGeneral = aAlf(0).Text
                    vCorreo.PassGeneral = aAlf(1).Text
                    sbGrabarAccionUsuario(Name, "Grabación de configuración de correo: " & pnCorreo.Text, vCodOper)
                End If
            Else
                lsTablas(iAcc).GetDirect(SDbl(Me.Tag))
                lsTablas(iAcc).Fila("UsuarioCorreo") = aAlf(0).Text
                lsTablas(iAcc).Fila("ClaveCorreo") = fnEncriptar(aAlf(1).Text)
                lsTablas(iAcc).Update()

                If lsTablas(iAcc).Status <> 0 Then
                    sbERRORES(lsTablas(iAcc), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    vCorreo.UsuarioCorreo = aAlf(0).Text
                    vCorreo.ClaveCorreo = aAlf(1).Text
                    sbGrabarAccionUsuario(Name, "Grabación de configuración de correo: " & pnCorreo.Text, vCodOper)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



End Class
