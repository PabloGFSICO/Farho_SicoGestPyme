Public Class frmModelosRemesa
#Region "Declaraciones"
    Dim tTablaCsb() As String
    Dim iIdx As Integer
#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            CentraForm()

            sbCargar_Combo

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Procedimientos"
    Sub sbCargar_Combo()

        CboModelo.Items.Clear()

        Erase tTablaCsb
        iIdx = 0

        ReDim tTablaCsb(0 To Idx)

        ReDim Preserve tTablaCsb(0 To iIdx)
        CboModelo.Items.Add("Modelo SEPA 19.14 (CORE)") : tTablaCsb(iIdx) = "19-14"
        iIdx = iIdx + 1

        ReDim Preserve tTablaCsb(0 To iIdx)
        CboModelo.Items.Add("Modelo SEPA 19.15 (COR1)") : tTablaCsb(iIdx) = "19-15"
        iIdx = iIdx + 1

        ReDim Preserve tTablaCsb(0 To iIdx)
        CboModelo.Items.Add("Modelo SEPA 19.44 (B2B)") : tTablaCsb(iIdx) = "19-44"

        CboModelo.SelectedIndex = 0

    End Sub

    Private Sub Btn_00_Click(sender As Object, e As EventArgs) Handles Btn_00.Click
        sCsb = tTablaCsb(CboModelo.SelectedIndex)

        sAdeudoFinanciado = ""
        If chkAdeudo.Value = 1 Then sAdeudoFinanciado = "FSDD"

        Close()
    End Sub
#End Region
End Class