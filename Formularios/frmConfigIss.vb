Public Class frmConfigIss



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

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 4 'codigo

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBuscaCertificados, True)
                    frmBuscaCertificados.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                    Else
                        aAlf(vIndice).Focus()
                    End If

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
                    If cmbAlmacen.SelectedIndex = 0 Then
                        MsgBox("Seleccionar 'Almacén' del certificado.", MsgBoxStyle.Exclamation)
                        cmbAlmacen.Focus()
                        Exit Sub
                    End If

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


            '============================================================================
            'CARGAR ALMACENES DE CERTIFICADOS
            '============================================================================
            cmbAlmacen.Items.Add("(Seleccionar almacén del certificado)")
            cmbAlmacen.Items.Add("Otras personas") 'System.Security.Cryptography.X509Certificates.StoreName.AddressBook 
            cmbAlmacen.Items.Add("Entidades de certificación de terceros") 'System.Security.Cryptography.X509Certificates.StoreName.AuthRoot 
            cmbAlmacen.Items.Add("Entidades de certificación intermedias") 'System.Security.Cryptography.X509Certificates.StoreName.CertificateAuthority 
            cmbAlmacen.Items.Add("Revocados") 'System.Security.Cryptography.X509Certificates.StoreName.Disallowed 
            cmbAlmacen.Items.Add("Personal") 'System.Security.Cryptography.X509Certificates.StoreName.My 
            cmbAlmacen.Items.Add("Entidades de certificación de confianza") 'System.Security.Cryptography.X509Certificates.StoreName.Root
            cmbAlmacen.Items.Add("Personas de confianza directa y recursos") 'System.Security.Cryptography.X509Certificates.StoreName.TrustedPeople 
            cmbAlmacen.Items.Add("Publicadores de confianza directa") 'System.Security.Cryptography.X509Certificates.StoreName.TrustedPublisher
            cmbAlmacen.SelectedIndex = 0
            '============================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmConfigIss_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        sbleer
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

    Private Sub sBleer()
        Try

            If lsTablas(iCertiII).GetEqual("Codigo='1'") = True Then
                aAlf(0).Tag = lsTablas(iCertiII).Fila("Id").ToString
                aAlf(0).Text = lsTablas(iCertiII).Fila("Version")
                aAlf(1).Text = lsTablas(iCertiII).Fila("Wsdl_Emitidas")
                aAlf(2).Text = lsTablas(iCertiII).Fila("Wsdl_Recibidas")
                aAlf(5).Text = lsTablas(iCertiII).Fila("Wsdl_Rec_Intracomunitarias")
                aAlf(3).Text = lsTablas(iCertiII).Fila("Wsdl_Inversión")
                aAlf(4).Text = lsTablas(iCertiII).Fila("Certificado")
                cmbAlmacen.SelectedIndex = SDbl(lsTablas(iCertiII).Fila("Almacen"))
            Else
                If lsTablas(iCertiII).Status <> 0 And lsTablas(iCertiII).Status <> 4 Then
                    sbERRORES(lsTablas(iCertiII), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
                lsTablas(iCertiII).AddNew()
            Else
                lsTablas(iCertiII).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iCertiII).Fila("Codigo") = "1"
            lsTablas(iCertiII).Fila("Version") = aAlf(0).Text
            lsTablas(iCertiII).Fila("Wsdl_Emitidas") = aAlf(1).Text
            lsTablas(iCertiII).Fila("Wsdl_Recibidas") = aAlf(2).Text
            lsTablas(iCertiII).Fila("Wsdl_Rec_Intracomunitarias") = aAlf(5).Text
            lsTablas(iCertiII).Fila("Wsdl_Inversión") = aAlf(3).Text
            lsTablas(iCertiII).Fila("Certificado") = aAlf(4).Text
            lsTablas(iCertiII).Fila("almacen") = cmbAlmacen.SelectedIndex.ToString

            If aAlf(0).Tag = "NO" Then
                lsTablas(iCertiII).Insert()
            Else
                lsTablas(iCertiII).Update()
            End If

            If lsTablas(iCertiII).Status <> 0 Then
                sbERRORES(lsTablas(iCertiII), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCertiII).Tabla & " grabado.", vCodOper, "[Codigo=1]")
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region



End Class
