Module modEmail

    Public WithEvents vSicoEMail As New SicoRed.Inet.SicoEmail

    '=================================================================================================================================
    'Datos predefinidos para el envio de documentos por email
    '=================================================================================================================================
    Structure strDatosPredefinidosDocEmail
        Public NumeroEnAsunto As Boolean
        Public CC As String
        Public CCO As String
        Public Asunto As String
        Public Mensaje As String
    End Structure
    '=================================================================================================================================

    '=================================================================================================================================
    'Configuracion del correo del usuario
    '=================================================================================================================================
    Structure strConfigEmail
        Public Email As String
        Public ServidorSMTP As String
        Public ConexionSSL As Boolean
        Public PuertoSMTP As String
        Public Acuserecibo As Boolean
        Public UsuarioCorreo As String
        Public ClaveCorreo As String
        Public DatosEnvioPedidosCliente As strDatosPredefinidosDocEmail
        Public DatosEnvioOfertas As strDatosPredefinidosDocEmail
        Public DatosEnvioPedProveedores As strDatosPredefinidosDocEmail
        Public DatosEnvioAlbaranes As strDatosPredefinidosDocEmail
        Public DatosEnvioFacturas As strDatosPredefinidosDocEmail
        Public EmailGeneral As String 'email utilizado para enviar avisos LOPD
        Public UsuarioGeneral As String 'usuario del email de avisos LOPD
        Public PassGeneral As String 'clave del email de avisos LOPD
    End Structure
    Public vCorreo As strConfigEmail
    '=================================================================================================================================



    Private Sub vSicoEMail_SendFail(Mensaje As String) Handles vSicoEMail.SendFail
        sbGrabarAccionUsuario("modEmail", "Envio Alarma Email", "AA", "Error Envio: " & Mensaje)
    End Sub

    Private Sub vSicoEMail_SendSuccesfull(Mensaje As String) Handles vSicoEMail.SendSuccesfull
        sbGrabarAccionUsuario("modEmail", "Envio Alarma Email", "AA", "Envio Realizado Correctamente")
    End Sub




    Public Sub sbEnvioAlarmaEmail(ByVal sCodOper As String, ByVal sProcedimiento As String)

        ' Esta sub se encarga de hacer el envio Automático de Email del Sistema a los Supervisores
        Dim vSQL As String
        Dim sListaEmails As String = ""
        Dim sMensaje As String = ""
        Dim vRegUsu As DataRow

        Try

            '---- Obtengo la Lista de Emails de Supervisores --------------------------------------------------------------
            vSQL = "SELECT Email FROM " & lsTablas(iAcc).Tabla_Parseada & " WHERE Supervisor='S' ORDER BY CodUsuario"

            lsTablas(iAcc).Lector_Cargar(vSQL)

            Try
                Do Until lsTablas(iAcc).Lector.Read = False
                    If lsTablas(iAcc).Lector("Email").ToString.Trim <> "" Then
                        If sListaEmails.Trim <> "" Then sListaEmails = sListaEmails & ";"
                        sListaEmails = sListaEmails & lsTablas(iAcc).Lector("Email").ToString.Trim
                    End If
                Loop

                lsTablas(iAcc).Lector.Close()

            Catch ex As Exception
                sbOnERROR("modEmail", ex.ToString)
            End Try
            '--------------------------------------------------------------------------------------------------------------

            '---- Ahora Hago el Envio de Email ----------------------------------------------------------------------------
            If sListaEmails.Trim = "" Then
                sbGrabarAccionUsuario("modEmail", "Envio Alarma Email", "AA", "No se envio e-mail porque no hay destinatarios configurados")
                Exit Sub
            End If

            sMensaje = "El Usuario " & sCodOper & " - "

            vRegUsu = lsTablas(iAcc).LeerRegistro_GetRow(lsTablas(iAcc).Tabla, "CodUsuario='" & sCodOper & "'")
            If IsNothing(vRegUsu) = False Then
                sMensaje &= vRegUsu("NomUsuario")
            End If

            sMensaje = sMensaje & vbCrLf
            sMensaje = sMensaje & "Ha realizado " & sProcedimiento
            '---------------------------------------------------------------------------------------------------------------

            '---- Ahora Prepara los Datos de Envio -------------------------------------------------------------------------
            With vSicoEMail
                .ServidorSMTP = vCorreo.ServidorSMTP
                .SSL = vCorreo.ConexionSSL
                .PuertoSMTP = SDbl(vCorreo.PuertoSMTP)
                .Usuario = vCorreo.UsuarioGeneral
                .Codigo = vCorreo.PassGeneral
                .De = vCorreo.EmailGeneral
                .Para = sListaEmails
                .CC = ""
                .CCO = ""
                .TituloCorreo = "Aviso automático de SicoGestPyme el " & DateTime.Now.ToString("dd/MM/yyyy") & " a las " & DateTime.Now.ToString("HH:mm:ss")
                .CuerpoCorreo = sMensaje
                .CuerpoCorreoHTML = .CuerpoCorreo.Replace(ControlChars.CrLf, "<BR>")
                .Adjuntos = ""
                .ContentType = ""
                .ConfirmacionLectura = False
                .EnviarCorreo()
            End With
            '----------------------------------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR("modEmail", ex.ToString)
        End Try

        lsTablas(iAcc).Lector_Cerrar()

    End Sub


    'VERIFICA QUE EL E-MAIL PASADO POR PARAMETRO ES CORRECTO
    Public Sub sbVerificaEmail(Alf_Email As SicontrolesWindowsNET.Texto.SicoText)
        sbVerificaEmail(Alf_Email, Color.Red, Color.Black)
    End Sub

    Public Sub sbVerificaEmail(Alf_Email As SicontrolesWindowsNET.Texto.SicoText, ColorError As Color)
        sbVerificaEmail(Alf_Email, ColorError, Color.Black)
    End Sub

    Public Sub sbVerificaEmail(Alf_Email As SicontrolesWindowsNET.Texto.SicoText, ColorError As Color, ColorCorrecto As Color)

        If Trim(Alf_Email.Text) = "" Then GoTo Correcto

        Dim vEmails() As String = Alf_Email.Text.Split(";")
        Dim Pos As Short

        For i As Short = 0 To vEmails.Length - 1
            If Trim(vEmails(i)) <> "" Then
                Pos = InStr(vEmails(i), "@")

                '---- Controlar que hay algún caracter por delante de la arroba ----------------------
                If Pos <= 1 Then
                    Alf_Email.ForeColorTexto = ColorError
                    Exit Sub
                End If
                '-------------------------------------------------------------------------------------

                '---- Controlar que no hay más de una @ -----------------------
                If InStr(Pos + 1, vEmails(i), "@") <> 0 Then
                    Alf_Email.ForeColorTexto = ColorError
                    Exit Sub
                End If
                '--------------------------------------------------------------

                '---- Controlar si hay 2 puntos seguidos .. -------------------
                If InStr(vEmails(i), "..") <> 0 Then
                    Alf_Email.ForeColorTexto = ColorError
                    Exit Sub
                End If
                '--------------------------------------------------------------

                '---- Controlar si el punto esta justo después de la arroba o si no hay punto después de la arroba ----
                If InStr(Pos, vEmails(i), ".") = Pos + 1 Or InStr(Pos, vEmails(i), ".") = 0 Then
                    Alf_Email.ForeColorTexto = ColorError
                    Exit Sub
                End If
                '------------------------------------------------------------------------------------------------------

                '---- Controlar que después del punto hay algun caracter pero no más de 4 caracteres ------------------
                If Len(vEmails(i)) - InStrRev(vEmails(i), ".") = 0 Or Len(vEmails(i)) - InStrRev(vEmails(i), ".") > 4 Then
                    Alf_Email.ForeColorTexto = ColorError
                    Exit Sub
                End If
                '------------------------------------------------------------------------------------------------------
            End If
        Next

Correcto:
        Alf_Email.ForeColorTexto = ColorCorrecto
    End Sub

End Module
