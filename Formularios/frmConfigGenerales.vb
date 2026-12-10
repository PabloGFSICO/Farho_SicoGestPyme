Public Class frmConfigGenerales



#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 10
    Dim vAMenu As Short = 17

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

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



#Region "Check"

    Private Sub Me_aChk_SicoCheck_ValueChanged(sender As Object, e As EventArgs) Handles Me.aChk_SicoCheck_ValueChanged

        vIndice = aChk.Index(sender)

        If vIndice = 5 Then 'imprimir etiqueta carenado
            aChk(3).Enabled = aChk(5).Checked
            If aChk(5).Checked = False Then
                aChk(3).Checked = False 'etiqueta RFID carenado
                aChk(6).Checked = False 'lectura de etiqueta carenado requerida
            End If
        End If

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                                       
                    If aHor(0).Text.Replace(":", "") = "" And aHor(1).Text.Replace(":", "") <> "" Then
                        MsgBox("Falta 'Hora Inicial'.", MsgBoxStyle.Exclamation)
                        aHor(0).Focus()
                        Exit Sub
                    End If

                    If aHor(0).Text.Replace(":", "") <> "" And aHor(1).Text.Replace(":", "") = "" Then
                        MsgBox("Falta 'Hora Final'.", MsgBoxStyle.Exclamation)
                        aHor(1).Focus()
                        Exit Sub
                    End If

                    If aNum(0).Value = 0 Then aNum(0).Value = 28

                    sbGrabar()

                Case 1 'SALIR                                                
                    Close()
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

            If fnAbrirTablas() = False Then vSalir = True

            sbLeer()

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

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            'Hora cierre automático de SicoGest
            fnConfigGenerales(True, eConfigGenerales.HoraCierreSicoGest, IIf(aHor(0).Text.Replace(":", "") = "", "", aHor(0).Text) & "|" & IIf(aHor(1).Text.Replace(":", "") = "", "", aHor(1).Text))

            'Lineas Hoja Consignacion
            fnConfigGenerales(True, eConfigGenerales.LineasHojaConsignacion, aNum(0).Text)

            'Control de orden de cola en embalaje
            fnConfigGenerales(True, eConfigGenerales.ControlColaEmbalaje, fnGrabarCheck(aChk(0).Checked))

            'grabar RFID en etiqueta embalaje
            fnConfigGenerales(True, eConfigGenerales.GrabarRFID_EtiquetaEmbalaje, fnGrabarCheck(aChk(1).Checked))

            'grabar RFID en etiqueta Emisor
            fnConfigGenerales(True, eConfigGenerales.GrabarRFID_EtiquetaEmisor, fnGrabarCheck(aChk(2).Checked))

            'Imprimir etiqueta Carenado
            fnConfigGenerales(True, eConfigGenerales.Imprimir_Etiqueta_Carenado, fnGrabarCheck(aChk(5).Checked))

            'grabar RFID en etiqueta Carenado
            fnConfigGenerales(True, eConfigGenerales.GrabarRFID_EtiquetaCarenado, fnGrabarCheck(aChk(3).Checked))

            'grabar RFID en etiqueta Carenado
            fnConfigGenerales(True, eConfigGenerales.Lectura_Carenado_Requerida, fnGrabarCheck(aChk(6).Checked))

            'grabar RFID en etiqueta P.Comercial
            fnConfigGenerales(True, eConfigGenerales.GrabarRFID_EtiquetaPComercial, fnGrabarCheck(aChk(4).Checked))

            sbLeerConfigGenerales()

            Close()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try

            sbLeerConfigGenerales()

            aHor(0).Text = vConfig.HoraCierreSicoGest.Split("|")(0)
            aHor(1).Text = vConfig.HoraCierreSicoGest.Split("|")(1)
            aNum(0).Value = vConfig.LineasHojaConsignacion
            aChk(0).Checked = vConfig.ControlColaEmbalaje
            aChk(1).Checked = vConfig.GrabarRFID_EtiquetaEmbalaje
            aChk(2).Checked = vConfig.GrabarRFID_EtiquetaEmisor
            aChk(3).Checked = vConfig.GrabarRFID_EtiquetaCarenado
            aChk(4).Checked = vConfig.GrabarRFID_EtiquetaPcomercial
            aChk(5).Checked = vConfig.Imprimir_Etiqueta_Carenado
            aChk(6).Checked = vConfig.Lectura_Carenado_Requerida

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



End Class
