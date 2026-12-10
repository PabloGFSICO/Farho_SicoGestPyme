Public Class FrmBorrarFrasCobradas

#Region "Declaraciones"

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short

#End Region

#Region "Botones"
    Private Sub FrmBorrarFrasCobradas_aBtn_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick
        Dim sMsg As String = ""

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Ejecuar
                    sMsg = "Se va a proceder a eliminar Las facturas cobradas y cobros del " & CboAnios.Text & vbCrLf
                    sMsg = sMsg & "¿Desea Continuar?"

                    If MsgBox(sMsg, vbYesNo + vbInformation, "Borrar Facturas Cobradas") = vbNo Then Exit Sub

                    sbEliminar_Datos()

                    sbCargar_CboAnios()

                Case 1 'Salir
                    Close()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"

            sbCerrarTablas(Me)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            '------------------------------------


            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True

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

        sbCargar_CboAnios()

        lblMsg.Texto = ""

    End Sub

#End Region

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            If fnAbreTablaAux(iAux1, Idebitos, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAux2, Icobros, Me.Name) = False Then Exit Function
            fnAbrirTablas = True


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region


#Region "Procedimientos"

    Private Sub sbCargar_CboAnios()
        Dim vSQL As String = ""



        CboAnios.Items.Clear()
        vSQL = "Select  DISTINCT Año FROM " & lsTablas(Idebitos).Tabla_Parseada & " ORDER BY Año"

        lsTablas(Idebitos).Lector_Cargar(vSQL)


        Try

            ' ---- Lectura de Años Debitos ----
            Do Until lsTablas(Idebitos).Lector.Read = False
                CboAnios.Items.Add(lsTablas(Idebitos).Lector("Año"))
            Loop


            lsTablas(Idebitos).Lector.Close()

            CboAnios.SelectedIndex = 0
            CboAnios.Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbEliminar_Datos_Old()
        Dim vSQL As String = ""
        Dim vTablas As String = ""
        Dim vFiltroDebito As String = ""
        Dim vFiltroCobro As String = ""
        Try

            lblMsg.Texto = "Elimiando Facturas y Cobros"
            Application.DoEvents()

            ' Primero Borro los debitos que tengan cobros.

            vTablas = lsTablas(Idebitos).Tabla_Parseada & " d , " & lsTablas(Icobros).Tabla_Parseada & " c"
            vFiltroDebito = "d.Año='" & CboAnios.Text & "' AND d.Cobrado='1' "
            vFiltroCobro = "c.Año=d.Año AND c.Tipo_Ftra=d.Tipo_Doc AND c.Serie=d.Serie AND c.Numero_Factura=d.Numero_Ftra"

            vSQL = "DELETE FROM " & vTablas & " WHERE " & vFiltroDebito & " AND " & vFiltroCobro

            Dim vSQLCommand As New SqlClient.SqlCommand(vSQL, sqlConexion)

            If vSQLCommand.ExecuteNonQuery() = 0 Then 'ERROR AL ELIMINAR
                sbGrabarSicoLog(Name, "Error al Borrar Fras Cobradas", "[ Año=" & CboAnios.Text & "]")
            End If


            ' Si hubiese algun debito sin cobro pero con la marca de cobrado, lo elimino.
            vTablas = lsTablas(Idebitos).Tabla_Parseada
            vFiltroDebito = "Año='" & CboAnios.Text & "' AND Cobrado='1' "


            vSQL = "DELETE FROM " & vTablas & " WHERE " & vFiltroDebito

            If vSQLCommand.ExecuteNonQuery() = 0 Then 'ERROR AL ELIMINAR
                sbGrabarSicoLog(Name, "Error al Borrar Fras Cobradas", "[ Año=" & CboAnios.Text & "]")
            End If

            vSQLCommand.Dispose()


            MsgBox("Se han eliminado las Facturas Cobradas de " & CboAnios.Texto, vbInformation, "Borrar Facturas Cobradas")

            lblMsg.Texto = ""
            Application.DoEvents()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbEliminar_Datos()
        Dim vSQL As String = ""
        Dim vSQL1 As String = ""
        Dim vFiltroDebito As String = ""
        Dim vFiltroCobro As String = ""

        Try

            lblMsg.Texto = "Elimiando Facturas y Cobros"
            Application.DoEvents()

            ' Primero Borro los debitos que tengan cobros.

            ' Si hubiese algun debito sin cobro pero con la marca de cobrado, lo elimino.
            vFiltroDebito = "Año='" & CboAnios.Text & "' AND Cobrado='1' "

            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltroDebito


            lsTablas(iAux1).Lector_Cargar(vSQL)


            ' ---- Lectura de Debitos ----
            Do Until lsTablas(iAux1).Lector.Read = False

                ' Borror los Cobros Asociados a el debito

                vFiltroCobro = "Año='" & lsTablas(iAux1).Lector("Año") & "'"
                vFiltroCobro = vFiltroCobro & " AND Tipo_Ftra='" & lsTablas(iAux1).Lector("Tipo_Doc") & "'"
                vFiltroCobro = vFiltroCobro & " AND Serie='" & lsTablas(iAux1).Lector("Serie") & "'"
                vFiltroCobro = vFiltroCobro & " AND Numero_Factura='" & lsTablas(iAux1).Lector("Numero_Ftra") & "'"

                vSQL1 = "DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE " & vFiltroCobro

                If lsTablas(Icobros).Ejecuta_SQL_Conexion(vSQL1) = False Then
                    sbGrabarSicoLog(Name, "Error al Borrar Cobros Cobradas", "[ Año=" & CboAnios.Text & "]")
                End If

            Loop

            lsTablas(iAux1).Lector.Close()

            vSQL = "DELETE FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE " & vFiltroDebito

            If lsTablas(Idebitos).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbGrabarSicoLog(Name, "Error al Borrar Factura Cobradas", "[ Año=" & CboAnios.Text & "]")
            End If



            MsgBox("Se han eliminado las Facturas Cobradas de " & CboAnios.Texto, vbInformation, "Borrar Facturas Cobradas")

            lblMsg.Texto = ""
            Application.DoEvents()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region

End Class