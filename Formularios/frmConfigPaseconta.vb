Public Class frmConfigPaseconta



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


    Private Sub mE_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 13
                If aAlf(vIndice).Text = "" Then aNum(0).Text = "" : aNum(1).Text = ""
            Case 14
                If aAlf(vIndice).Text = "" Then aNum(2).Text = "" : aNum(3).Text = ""
            Case 15
                If aAlf(vIndice).Text = "" Then aNum(4).Text = "" : aNum(5).Text = ""
            Case 16
                If aAlf(vIndice).Text = "" Then aNum(6).Text = "" : aNum(7).Text = ""
            Case 17
                If aAlf(vIndice).Text = "" Then aNum(8).Text = "" : aNum(9).Text = ""
            Case 18
                If aAlf(vIndice).Text = "" Then aNum(10).Text = "" : aNum(11).Text = ""
            Case 23
                If aAlf(vIndice).Text = "" Then aNum(12).Text = "" : aNum(13).Text = ""

        End Select

    End Sub


    Private Sub me_aAlf_SicoText_Boton_OnClick(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try



            Select Case vIndice
                Case 5, 6, 7, 8, 9, 10, 11
                    vIdxTablaBusca = iSubCuenta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 12

                    vIdxTablaBusca = iSubCuenta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(22).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 13, 14, 15, 16, 17
                    vIdxTablaBusca = iIVASiconta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sBleer_Iva(aAlf(vIndice).Text, vIndice)
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 22
                    vIdxTablaBusca = iSubCuenta

                    Application.DoEvents()
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(13).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 18
                    vIdxTablaBusca = iIVASiconta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sBleer_Iva(aAlf(vIndice).Text, vIndice)
                        aAlf(23).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 23
                    vIdxTablaBusca = iIVASiconta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sBleer_Iva(aAlf(vIndice).Text, vIndice)
                        FocoR.Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try


    End Sub



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                   
                    sbGrabar()
                    aAlf(0).Focus()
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
            FocoR.Left = -100000

            Sbleer()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

    Sub Sbleer()
        Try
            If lsTablas(iConfigSiconta).GetEqual("Codigo='1'") = True Then

                aAlf(0).Tag = lsTablas(iConfigSiconta).Fila("Id").ToString
                aAlf(0).Text = lsTablas(iConfigSiconta).Fila("Concepto_Facturas")
                aAlf(1).Text = lsTablas(iConfigSiconta).Fila("Concepto_Abonos")
                aAlf(20).Text = lsTablas(iConfigSiconta).Fila("Concepto_Tickets")
                aAlf(21).Text = lsTablas(iConfigSiconta).Fila("Concepto_Tickets_Abono")
                aAlf(2).Text = lsTablas(iConfigSiconta).Fila("Concepto_Caja")
                aAlf(3).Text = lsTablas(iConfigSiconta).Fila("Concepto_Remesas")
                aAlf(4).Text = lsTablas(iConfigSiconta).Fila("Concepto_Retenciones")
                aAlf(19).Text = lsTablas(iConfigSiconta).Fila("Concepto_Pagares")
                aAlf(5).Text = lsTablas(iConfigSiconta).Fila("Cta_Ventas")
                aAlf(6).Text = lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas")
                aAlf(7).Text = lsTablas(iConfigSiconta).Fila("Cta_Abonos")
                aAlf(8).Text = lsTablas(iConfigSiconta).Fila("Cta_Iva_Repercutido")
                aAlf(9).Text = lsTablas(iConfigSiconta).Fila("Cta_Portes")
                aAlf(10).Text = lsTablas(iConfigSiconta).Fila("Cta_Rec_Equivalencia")
                aAlf(11).Text = lsTablas(iConfigSiconta).Fila("Cta_Retenciones")
                aAlf(12).Text = lsTablas(iConfigSiconta).Fila("Cta_Residuos")
                aAlf(22).Text = lsTablas(iConfigSiconta).Fila("Cta_Caja")
                aAlf(13).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_1")
                aNum(0).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva1")
                aNum(1).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva1")
                aAlf(14).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_2")
                aNum(2).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva2")
                aNum(3).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva2")
                aAlf(15).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_3")
                aNum(4).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva3")
                aNum(5).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva3")
                aAlf(16).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_4")
                aNum(6).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva4")
                aNum(7).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva4")
                aAlf(17).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_5")
                aNum(8).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva5")
                aNum(9).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva5")
                aAlf(18).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_6")
                aNum(10).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva6")
                aNum(11).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva6")
                aAlf(23).Text = lsTablas(iConfigSiconta).Fila("Tipo_Iva_7")
                aNum(12).Value = lsTablas(iConfigSiconta).Fila("Porce_Iva7")
                aNum(13).Value = lsTablas(iConfigSiconta).Fila("Reca_Iva7")
            Else
                aAlf(0).Tag = "NO"
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub sbGrabar()

        Try





            If Not IsNumeric(aAlf(0).Tag) = True Then
                lsTablas(iConfigSiconta).AddNew()
            Else
                lsTablas(iConfigSiconta).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iConfigSiconta).Fila("Codigo") = "1"
            lsTablas(iConfigSiconta).Fila("Concepto_Facturas") = aAlf(0).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Abonos") = aAlf(1).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Tickets") = aAlf(20).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Tickets_Abono") = aAlf(21).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Caja") = aAlf(2).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Remesas") = aAlf(3).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Retenciones") = aAlf(4).Text
            lsTablas(iConfigSiconta).Fila("Concepto_Pagares") = aAlf(19).Text
            lsTablas(iConfigSiconta).Fila("Cta_Ventas") = aAlf(5).Text
            lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas") = aAlf(6).Text
            lsTablas(iConfigSiconta).Fila("Cta_Abonos") = aAlf(7).Text
            lsTablas(iConfigSiconta).Fila("Cta_Iva_Repercutido") = aAlf(8).Text
            lsTablas(iConfigSiconta).Fila("Cta_Portes") = aAlf(9).Text
            lsTablas(iConfigSiconta).Fila("Cta_Rec_Equivalencia") = aAlf(10).Text
            lsTablas(iConfigSiconta).Fila("Cta_Retenciones") = aAlf(11).Text
            lsTablas(iConfigSiconta).Fila("Cta_Residuos") = aAlf(12).Text
            lsTablas(iConfigSiconta).Fila("Cta_Caja") = aAlf(22).Text
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_1") = aAlf(13).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva1") = aNum(0).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva1") = aNum(1).Value
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_2") = aAlf(14).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva2") = aNum(2).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva2") = aNum(3).Value
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_3") = aAlf(15).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva3") = aNum(4).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva3") = aNum(5).Value
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_4") = aAlf(16).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva4") = aNum(6).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva4") = aNum(7).Value
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_5") = aAlf(17).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva5") = aNum(8).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva5") = aNum(9).Value
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_6") = aAlf(18).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva6") = aNum(10).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva6") = aNum(11).Value
            lsTablas(iConfigSiconta).Fila("Tipo_Iva_7") = aAlf(23).Text
            lsTablas(iConfigSiconta).Fila("Porce_Iva7") = aNum(12).Value
            lsTablas(iConfigSiconta).Fila("Reca_Iva7") = aNum(13).Value



            If Not IsNumeric(aAlf(0).Tag) = True Then
                aAlf(0).Tag = lsTablas(iConfigSiconta).Insert(True)
            Else
                lsTablas(iConfigSiconta).Update()
            End If

            If lsTablas(iConfigSiconta).Status <> 0 Then
                sbERRORES(lsTablas(iConfigSiconta), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iConfigSiconta).Tabla & " grabado.", vCodOper, "[Codigo=" & vTraspasa & "]")
            End If




        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sBleer_Iva(ByVal vCodigo As String, ByVal vIndi As Short)
        Dim vNum As Integer = 0
        Try
            If vIndi = 13 Then vNum = 0
            If vIndi = 14 Then vNum = 2
            If vIndi = 15 Then vNum = 4
            If vIndi = 16 Then vNum = 6
            If vIndi = 17 Then vNum = 8
            If vIndi = 18 Then vNum = 10
            If vIndi = 23 Then vNum = 12

            lsTablasSiconta(iIVASiconta).GetEqual("Codigo='" & vCodigo & "'")
            If lsTablasSiconta(iIVASiconta).Status = 0 Then
                aNum(vNum).Value = lsTablasSiconta(iIVASiconta).Fila("Por_Iva")
                aNum(vNum + 1).Value = lsTablasSiconta(iIVASiconta).Fila("Por_Recargo")
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub


#End Region



End Class
