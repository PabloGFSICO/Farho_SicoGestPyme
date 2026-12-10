Public Class frmFtraReciticativas



#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    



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

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub
    Private Sub frmFtraReciticativas_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
                    If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus()
                    Exit Sub
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                   
                    sbGrabar()
                    vClavePasa = aAlf(0).Text
                    Close()
                    Exit Select
                Case 1
                    sBborrar()
                    vClavePasa = ""
                    Close()

                Case 2 'SALIR                                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region











#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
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
            FocoG.Left = -100000


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmConfigIss_Shown(sender As Object, e As EventArgs) Handles Me.Shown


        vDoc_00.Text = vFacturasReciticativas.Tipo_Ftra
        vDoc_01.Text = vFacturasReciticativas.Num_Ftra
        vDoc_02.Text = vFacturasReciticativas.Cliente_Ftra

        sBleer()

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

    Private Sub sBborrar()
        Try

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aFec(0).Focus()
                Exit Sub
            End If


            If lsTablas(iFacAeat).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iFacAeat).Tabla_Parseada & " WHERE Id=" & aAlf(0).Tag) = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iFacAeat).Tabla & " eliminado.", vCodOper, "[Numero Ftra.Rectificativa=" & aAlf(0).Text & "]")
            Else

            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sBleer()

        Try

            lsTablas(iFacAeat).GetEqual("Tipo_Ftra='" & vDoc_00.Text & "' and Numero_ftra='" & vDoc_01.Text & "' and Cliente='" & vDoc_02.Text & "'")
            If lsTablas(iFacAeat).Status = 0 Then
                aAlf(0).Tag = lsTablas(iFacAeat).Fila("Id").ToString
                aAlf(0).Text = lsTablas(iFacAeat).Fila("Documento_Rectificativa")
                aFec(0).Text = fnValidaFecha(lsTablas(iFacAeat).Fila("Fecha_Rectificativa"), SentidoFecha.F_Leer)
                aNum(0).Text = lsTablas(iFacAeat).Fila("Base_Rectificativa")
                aNum(1).Text = lsTablas(iFacAeat).Fila("Cuota_Rectificativa")
                aNum(2).Text = lsTablas(iFacAeat).Fila("Recargo_Rectificativa")
            Else
                If lsTablas(iFacAeat).Status <> 0 And lsTablas(iFacAeat).Status <> 4 Then
                    sbERRORES(lsTablas(iFacAeat), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
                aAlf(0).Tag = "NO"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        Try

            If aAlf(0).Tag = "NO" Then
                lsTablas(iFacAeat).AddNew()
            Else
                lsTablas(iFacAeat).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iFacAeat).Fila("Tipo_Ftra") = vDoc_00.Text
            lsTablas(iFacAeat).Fila("Numero_ftra") = vDoc_01.Text
            lsTablas(iFacAeat).Fila("Fecha_Ftra") = fnValidaFecha(vFacturasReciticativas.Fecha_Ftra, SentidoFecha.F_Grabar)
            lsTablas(iFacAeat).Fila("Cliente") = vDoc_02.Text
            lsTablas(iFacAeat).Fila("Nombre") = vFacturasReciticativas.Nombre_Cliente
            lsTablas(iFacAeat).Fila("Fecha_Rectificativa") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iFacAeat).Fila("Documento_Rectificativa") = aAlf(0).Text
            lsTablas(iFacAeat).Fila("Base_Rectificativa") = aNum(0).Value
            lsTablas(iFacAeat).Fila("Cuota_Rectificativa") = aNum(1).Value
            lsTablas(iFacAeat).Fila("Recargo_Rectificativa") = aNum(2).Value


            If aAlf(0).Tag = "NO" Then
                lsTablas(iFacAeat).Fila("Enviada") = False
                lsTablas(iFacAeat).Fila("Fecha_Envio") = 0
                lsTablas(iFacAeat).Fila("Hora_Envio") = ""
                lsTablas(iFacAeat).Fila("Aceptada") = False
                lsTablas(iFacAeat).Fila("Fecha_Aceptada") = 0
                lsTablas(iFacAeat).Fila("Hora_Aceptada") = ""
                lsTablas(iFacAeat).Fila("Extension_Fichero") = ""
                lsTablas(iFacAeat).Insert()
            Else
                lsTablas(iFacAeat).Update()
            End If

            If lsTablas(iFacAeat).Status <> 0 Then
                sbERRORES(lsTablas(iFacAeat), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCertiII).Tabla & " grabado.", vCodOper, "[Factura=]")
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region



End Class
