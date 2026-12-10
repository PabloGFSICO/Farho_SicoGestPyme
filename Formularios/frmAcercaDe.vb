Public Class frmAcercaDe



#Region "Botones"

    Private Sub btnCerrar_Click(sender As Object, e As System.EventArgs) Handles btnCerrar.Click

        'Dim vSQL As String = ""

        'For i As Long = 1 To 1000000
        '    Application.DoEvents()

        '    vSQL = "INSERT INTO [0001NSERIES] (NSerie,
        '                    Referencia,
        '                    NSerie_Carenado,
        '                    NumeroOF,
        '                    Fecha_Fab,
        '                    Hora_Fab,
        '                    OperarioAlu,
        '                    OperarioAli,
        '                    OperarioLle,
        '                    OperarioTes,
        '                    NPedido,
        '                    LPedido,
        '                    NDocumento,
        '                    LDocumento)
        '             VALUES('" & i & "'," & 'NSerie_Emisor
        '                   "'" & i.ToString.PadLeft(3, "0") & "'," & 'RefEmisor
        '                   "'" & i.ToString & "-C'," & 'NSerie_Carenado
        '                   "'OF-" & i.ToString & "'," & 'NumeroOF
        '                   "'" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & "'," & 'Fecha_Fab
        '                   "'" & Now.ToString("HH:mm") & "'," & 'Hora_Fab
        '                   "'01'," & 'OperarioAlu
        '                   "'02'," & 'OperarioAli
        '                   "'03'," & 'OperarioLle
        '                   "'04'," & 'OperarioTes
        '                   "'2019001" & fnRight("0000" & i.ToString, 4) & "'," & 'NPedido
        '                   "'100'," & 'LPedido
        '                   "'F2019001" & i.ToString.PadLeft(4, "0") & "'," & 'NDocumento
        '                   "'100')" 'LDocumento

        '    If lsTablas(0).Ejecuta_SQL_Conexion(vSQL) = False Then
        '        sbGrabarSQLlog(lsTablas(0), "PRUEBA 1000000 registros", "[i=" & i & "]")
        '    End If

        '    Application.DoEvents()

        '    Me.Text = i
        'Next



        Me.Close()

    End Sub

    Private Sub btnLicencia_Click(sender As System.Object, e As System.EventArgs) Handles btnLicencia.Click

        frmLicenciaLicx.ShowDialog()
        frmLicenciaLicx = Nothing

    End Sub

#End Region



#Region "Formulario"

    Private Sub frmAcercaDe_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated

        Try

            sbLeerLicencia()

            If vNombreLicencia = "DEMO" Then
                lbNombreLicencia.Texto = "VERSION DEMOSTRACION"
                btnLicencia.Visible = True
            Else
                lbNombreLicencia.Texto = vNombreLicencia
                btnLicencia.Visible = False
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmAcercaDe_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        'lbVersion.Text = "Versión: " & My.Application.Info.Version.ToString

        Try

            Me.Text = "Acerca de " & My.Application.Info.AssemblyName
            lbVersion.Text = "Versión " & My.Application.Info.AssemblyName & ": " & vVersion
            lbServidor.Text = "Servidor: " & sqlConexion.DataSource
            lbBBDD.Text = sqlConexion.Database
            lbSQL.Text = "Versión SQL: " & sqlConexion.ServerVersion

            Dim Obj As New Management.ManagementObjectSearcher("select * from Win32_OperatingSystem")
            For Each mo As Management.ManagementObject In Obj.Get()
                lbSO.Text = "Sistema operativo: " & mo.Properties("caption").Value.ToString & " (" & mo.Properties("version").Value.ToString & ")"
            Next
            Obj.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



End Class
