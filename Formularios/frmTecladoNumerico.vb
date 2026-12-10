Public Class frmTecladoNumerico
    Dim bTeclaTactil As Boolean = False

#Region "Formulario"

    Private Sub frmTeclado_Load(sender As Object, e As EventArgs) Handles Me.Load

        Try

            If vTraspasa = "@" Then 'contraseña
                txtTecleo.PasswordChar = vTraspasa
                vTraspasa = ""
            End If

            'txtTecleo.Text = vTeclado.CadenaTecleo
            vTeclado.CadenaTecleo = ""
            Teclado.CajaTextoAsociada = txtTecleo

            Select Case vTeclado.TipoTeclado
                Case SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto
                    Teclado.Ver_TextoLibre = False

                Case SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico
                    Teclado.Boton_TextoLibre = vTeclado.TeclaLibre
                    Teclado.Ver_TextoLibre = True
            End Select

            Teclado.TipoTeclado = vTeclado.TipoTeclado

            txtTecleo.Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmTecladoNumerico_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        timerReloj.Interval = 10000
        timerReloj.Enabled = True

    End Sub

#End Region

#Region "Teclado"
    Private Sub Teclado_Teclado_PulsacionTeclado(sender As Object, e As KeyEventArgs) Handles Teclado.Teclado_PulsacionTeclado

        '---- REINICIAR TIMER -------
        timerReloj.Enabled = False
        timerReloj.Enabled = True
        '----------------------------

    End Sub

    Private Sub Teclado_Teclado_Enter(sender As Object, e As EventArgs) Handles Teclado.Teclado_Enter

        txtTecleo_KeyDown(Teclado.CajaTextoAsociada, New KeyEventArgs(Keys.Enter))

    End Sub

    Private Sub Teclado_Teclado_TextoLibre(sender As Object, e As EventArgs) Handles Teclado.Teclado_TextoLibre

        Try

            bTeclaTactil = True
            If vTeclado.TeclaLibre = "/" Then
                txtTecleo_KeyDown(Teclado.CajaTextoAsociada, New KeyEventArgs(Keys.OemBackslash))
            ElseIf vTeclado.TeclaLibre = "." Then
                txtTecleo_KeyDown(Teclado.CajaTextoAsociada, New KeyEventArgs(Keys.Decimal))
            ElseIf vTeclado.TeclaLibre.ToUpper = "CANCELAR" Then
                vTeclado.CadenaTecleo = "<CANCELAR>"
                Close()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "txtTecleo"

    Private Sub txtTecleo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTecleo.KeyDown

        Try

            Select Case e.KeyCode
                Case 13 ' Enter                    
                    vTeclado.CadenaTecleo = txtTecleo.Texto
                    'vTeclado.PulsacionTeclado = True
                    Close()

                Case 27 ' Esc
                    Close()

                Case Keys.OemBackslash
                    If bTeclaTactil Then
                        txtTecleo.Text = txtTecleo.Texto & "/"
                        bTeclaTactil = False
                    End If
                    txtTecleo.Focus()

                Case Keys.Decimal
                    If bTeclaTactil Then
                        If Teclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico Then 'SI EL TECLADO ES NUMERICO, PERMITIR SOLO UN "."
                            If txtTecleo.Text.Contains(".") = False Then
                                txtTecleo.Text = txtTecleo.Texto & "."
                            End If
                        Else
                            txtTecleo.Text = txtTecleo.Texto & "."
                        End If

                        bTeclaTactil = False
                    End If
                    txtTecleo.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Timer"

    Private Sub timerReloj_Tick(sender As Object, e As EventArgs) Handles timerReloj.Tick

        timerReloj.Enabled = False
        vTraspasa = "<CANCELAR>"
        Me.Close()

    End Sub

#End Region

End Class