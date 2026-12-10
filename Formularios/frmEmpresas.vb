Public Class frmEmpresas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    Private vIndice As Short
    ' Esto tambien va fuera al utilizar el formSico

    ' ************************************************ 
    ' * Declaracion de los arrays para los controles *
    ' ************************************************
    'Dim abtnConsulta As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    ' ************************************************

    Dim vValorAlmDef As New ComboBox

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        'abtnConsulta = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnConsulta", Me)

        ''Botones Consulta
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    AddHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        'Botones Consulta
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    RemoveHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub

#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        If vClavePasa <> "" And vIndice <> 0 And vIndice <> 6 Then Exit Sub

        Select Case vIndice
            Case 0 ' Grabar
                sbGrabar()
                If TabControl1.SelectedIndex = 1 Then TabControl1.SelectedIndex = 0
                TabControl1.SelectTab(0)
                aAlf(0).Focus()

            Case 1 ' Borrar
                sbBorrar()

            Case 2 ' Primero
                sbPrimero()

            Case 3 ' Anterior
                sbAnterior()

            Case 4 ' Siguiente
                sbSiguiente()

            Case 5 ' Ultimo
                sbUltimo()

            Case 6 ' Fin
                sbCierra()
        End Select

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_Click(sender As System.Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick
        Dim vNombreArchivo As String = ""

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'seleccionar logo Menu                    
                    frmMenu.AbrirDialogo.Title = "Seleccionar imagen"
                    frmMenu.AbrirDialogo.FileName = ""
                    frmMenu.AbrirDialogo.Filter = "Imágenes (*.bmp;*.jpg;*.gif)|*.bmp;*.jpg;*.gif"
                    frmMenu.AbrirDialogo.InitialDirectory = vDirectorio & "\imagenes"
                    frmMenu.AbrirDialogo.ShowDialog()
                    If frmMenu.AbrirDialogo.FileName.Trim <> "" Then
                        '---- liberar los recursos de la imagen anterior (sino queda bloqueada y no se puede eliminar) ----
                        If FileIO.FileSystem.FileExists(picLogoMenu.Tag) Then
                            picLogoMenu.Image.Dispose()
                        End If
                        '-----------------------------------------------------------------------------------------

                        vNombreArchivo = frmMenu.AbrirDialogo.FileName.Substring(InStrRev(frmMenu.AbrirDialogo.FileName, "\"))
                        picLogoMenu.Tag = vNombreArchivo

                        '---- Copiar el archivo del logo a la carpeta Imagenes ---------------------------------------
                        If frmMenu.AbrirDialogo.FileName.ToUpper <> (vDirectorio & "\imagenes\" & vNombreArchivo).ToUpper Then
                            IO.File.Copy(frmMenu.AbrirDialogo.FileName, vDirectorio & "\imagenes\" & vNombreArchivo, True)
                        End If
                        '---------------------------------------------------------------------------------------------

                        picLogoMenu.Image = Image.FromFile(vDirectorio & "\imagenes\" & vNombreArchivo)
                    End If



                Case 1 'quitar logo Menu
                    If picLogoMenu.Tag = "" Then Exit Sub
                    picLogoMenu.Image.Dispose() 'liberar los recursos de la imagen (sino queda bloqueada y no se puede eliminar)                    
                    picLogoMenu.Image = Nothing
                    picLogoMenu.Tag = ""



                Case 2 'seleccionar logo Informes
                    frmMenu.AbrirDialogo.Title = "Seleccionar imagen"
                    frmMenu.AbrirDialogo.FileName = ""
                    frmMenu.AbrirDialogo.Filter = "Imágenes (*.bmp;*.jpg;*.gif)|*.bmp;*.jpg;*.gif"
                    frmMenu.AbrirDialogo.InitialDirectory = vDirectorio & "\imagenes"
                    frmMenu.AbrirDialogo.ShowDialog()
                    If frmMenu.AbrirDialogo.FileName.Trim <> "" Then
                        vNombreArchivo = frmMenu.AbrirDialogo.FileName.Substring(InStrRev(frmMenu.AbrirDialogo.FileName, "\"))
                        picLogoInformes.Tag = vNombreArchivo

                        '---- Copiar el archivo del logo a la carpeta Imagenes ---------------------------------------
                        If frmMenu.AbrirDialogo.FileName.ToUpper <> (vDirectorio & "\imagenes\" & vNombreArchivo).ToUpper Then
                            IO.File.Copy(frmMenu.AbrirDialogo.FileName, vDirectorio & "\imagenes\" & vNombreArchivo, True)
                        End If
                        '---------------------------------------------------------------------------------------------

                        picLogoInformes.Image = Image.FromFile(vDirectorio & "\imagenes\" & vNombreArchivo)
                    End If



                Case 3 'quitar logo Informes
                    If picLogoInformes.Tag = "" Then Exit Sub
                    picLogoInformes.Image.Dispose() 'liberar los recursos de la imagen (sino queda bloqueada y no se puede eliminar)                    
                    picLogoInformes.Image = Nothing
                    picLogoInformes.Tag = ""



                Case 4 'config correo
                    If aAlf(24).Text.Trim = "" Then
                        MsgBox("Introducir 'E-mail'.", MsgBoxStyle.Exclamation)
                        aAlf(24).Focus()
                        Exit Sub
                    End If

                    If aAlf(24).ForeColorTexto = Color.Red Then
                        MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                        aAlf(24).Focus()
                        Exit Sub
                    End If

                    sbGrabar()

                    vTraspasa = aAlf(0).Tag
                    vTraspasa1 = aAlf(24).Text.Trim
                    vTraspasa2 = "EMPRESAS"

                    AbreForm(frmConfigEmail, True)
                    frmConfigEmail.Dispose()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Chk"

    Private Sub frmOrganism_aChk_SicoCheck_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        vIndice = aChk.Index(sender)

        If fnCamposObligatoriosOK(Me, aChk(vIndice).hWnd, aChk(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Try

            If vIndice = 24 Then 'email
                sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter
        vIndice = aAlf.Index(sender)
        Try
            If vIndice <> 0 Then
                If aAlf(0).Text = "" Then
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If

            Select Case vIndice
                Case 0
                    If Me.Tag = "CERRAR" Then
                        Exit Sub
                    End If

                    aAlf(vIndice).Tag = ""
                    If vClavePasa <> "" Then aAlf(0).Text = vClavePasa : aAlf(1).Focus() : Exit Sub

                    sbPoneBlancos(True)



                Case 2
                    aAlf(2).SelectionStart_Texto = 0
                    aAlf(2).SelectionLenght_Texto = Len(aAlf(2).Text)
            End Select


        Catch ex As Exception

            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub Me_aAlf_SicoText_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()



                Case Keys.PageDown
                    sbSiguiente()

                Case Keys.Enter
                    If vIndice = 21 Then
                        If aAlf(vIndice).Text.Trim <> "" Then
                            aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                        End If
                    End If

            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Try
            Select Case vIndice
                Case 0 'codigo
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    If lsTablas(iOrg).GetEqual("Codigo='" & aAlf(vIndice).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iOrg).Status <> 0 And lsTablas(iOrg).Status <> 4 Then
                            sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If

                        aAlf(0).Tag = "NO"
                    End If



                Case 5 'cp
                    aAlf(vIndice + 1).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))



                Case 7 'nif
                    If aAlf(vIndice).FocoSiguiente <> aAlf(9).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        If fnVerificaNif(aAlf(vIndice).Text) = False Then
                            MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                            aAlf(vIndice - 1).Focus()
                            Exit Sub
                        End If
                    End If

                Case 21 ' Codigo Siconta
                    If aAlf(vIndice).Text.Trim <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    End If
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 20 'Ruta archivo documental
                    FolderDialog.RootFolder = Environment.SpecialFolder.MyComputer
                    FolderDialog.ShowDialog()
                    aAlf(20).Text = FolderDialog.SelectedPath
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            sbEliminar_Manejadores_Eventos()
            lsTablas(iOrg).DesBloquearRegistro()
            sbLeer_Datos_Empresa()

            sbCerrarTablas(Me)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------

            Fab_00.Items.Clear()
            Fab_00.Items.Add("13")
            Fab_00.Items.Add("14")
            Fab_00.Items.Add("15")
            Fab_00.Items.Add("16")
            Fab_00.Items.Add("17")
            Fab_00.Items.Add("18")
            Fab_00.Items.Add("19")
            Fab_00.Items.Add("20")
            Fab_00.SelectedIndex = 0

            For i = 0 To 6
                aCbo(0).Items.Add(i) 'costo

                If i < 6 Then
                    aCbo(1).Items.Add(i) 'venta
                    aCbo(2).Items.Add(i) 'unidades
                    aCbo(3).Items.Add(i) 'total linea venta
                End If
            Next i

            aCbo(0).SelectedIndex = 0
            aCbo(1).SelectedIndex = 0
            aCbo(2).SelectedIndex = 0
            aCbo(3).SelectedIndex = 0

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        '---- cargar series (para reparaciones) --------
        Dim vSQL As String = "select Serie FROM " & lsTablas(iNDocE).Tabla_Parseada & " order by serie"
        Try
            lsTablas(iNDocE).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iNDocE).Lector) = False Then
                Do Until lsTablas(iNDocE).Lector.Read = False
                    aCbo(4).Items.Add(lsTablas(iNDocE).Lector("serie"))
                Loop
                If aCbo(4).Items.Count > 0 Then aCbo(4).SelectedIndex = 0
            End If
        Catch ex As Exception
            sbOnERROR(Name, "Cargando series para reparaciones", ex.ToString)
        End Try

        If IsNothing(lsTablas(iNDocE).Lector) = False Then lsTablas(iNDocE).Lector_Cerrar()
        '-----------------------------------------------

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "Num"

    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnClick


    End Sub

    Private Sub Me_aNum_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnLostFocus


    End Sub

#End Region



#Region "Opt"

    Private Sub frmOrganism_aOpt_SicoOption_Click(sender As Object, e As System.EventArgs) Handles Me.aOpt_SicoOption_Click

        vIndice = aOpt.Index(sender)

        If fnCamposObligatoriosOK(Me, aOpt(vIndice).hWnd, aOpt(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



#Region "Tabs"

    Private Sub TabConfigCorreo_Click(sender As Object, e As System.EventArgs) Handles TabConfigCorreo.Click

        Select Case TabConfigCorreo.SelectedIndex
            Case 0 'Ofertas
                aChk(3).Focus()

            Case 1 'Pedidos proveedores
                aChk(4).Focus()

            Case 2 'Albaranes
                aChk(5).Focus()

            Case 3 'Facturas
                aChk(6).Focus()
        End Select

    End Sub

    Private Sub TabControl1_Click(sender As Object, e As System.EventArgs) Handles TabControl1.Click

        Select Case TabControl1.SelectedIndex
            Case 0 'datos empresa
                aAlf(1).Focus()

            Case 1 'config correo                
                TabConfigCorreo.SelectTab(0)
                aAlf(16).Focus()
        End Select

    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TabControl1.SelectedIndexChanged

        vIndice = TabControl1.SelectedIndex
        RecargarObligatorios(TabControl1.TabPages(vIndice).Controls)

        Select Case vIndice
            Case 0 'datos de la empresa
                aAlf(1).Focus()

            Case 1 'configuraciones
                aNum(0).Focus()

            Case 2 'configuraciones para envio de correos
                aAlf(16).Focus()
        End Select

    End Sub

#End Region



    '=========================================================================================================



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

    Private Sub sbAnterior()

        Try
            If lsTablas(iOrg).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iOrg).MoveLast()
            Else
                lsTablas(iOrg).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iOrg).MovePrevious()
            End If

            If lsTablas(iOrg).Status <> 0 And lsTablas(iOrg).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, 0, 3) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iOrg).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iOrg).Delete()

            If lsTablas(iOrg).Status <> 0 Then
                sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iOrg).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCierra()
        Me.Close()
    End Sub

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 1) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            RecargarObligatorios()
            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            If SDbl(aAlf(0).Text) = 0 Then
                aAlf(0).Focus()
                Exit Sub
            End If

            '---- verificar NIF ---------------------------------------
            If aAlf(7).Text <> "" Then
                If FnVerificaNif(aAlf(7).Text) = False Then
                    MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                    aAlf(7).Focus()
                    Exit Sub
                End If
            End If
            '----------------------------------------------------------

            '---- verificar email -------------
            If aAlf(24).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(24).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iOrg).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                    aAlf(0).Tag = lsTablas(iOrg).Fila("Id").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iOrg).AddNew()
            Else
                lsTablas(iOrg).GetDirect(SDbl(aAlf(0).Tag))
            End If



            '==================================================================================================
            'Datos de la empresa
            '==================================================================================================
            lsTablas(iOrg).Fila("Codigo") = aAlf(0).Text
            lsTablas(iOrg).Fila("NombreComercial") = aAlf(1).Text
            lsTablas(iOrg).Fila("RazonSocial") = aAlf(2).Text
            lsTablas(iOrg).Fila("Direccion") = aAlf(3).Text
            lsTablas(iOrg).Fila("Poblacion") = aAlf(4).Text
            lsTablas(iOrg).Fila("CP") = aAlf(5).Text
            lsTablas(iOrg).Fila("Provincia") = aAlf(6).Text
            lsTablas(iOrg).Fila("NIF") = aAlf(7).Text
            lsTablas(iOrg).Fila("Telefono") = aAlf(9).Text
            lsTablas(iOrg).Fila("Fax") = aAlf(10).Text
            lsTablas(iOrg).Fila("ClaveAcceso") = fnEncriptar(aAlf(8).Text)
            lsTablas(iOrg).Fila("EjercicioActual") = aAlf(11).Text
            lsTablas(iOrg).Fila("Codigo_Siconta") = aAlf(21).Text
            '==================================================================================================



            '==================================================================================================
            'Configuraciones
            '==================================================================================================
            '---- Configuración decimales -------------------------------
            lsTablas(iOrg).Fila("DecCosto") = aCbo(0).Text.Trim
            lsTablas(iOrg).Fila("DecVenta") = aCbo(1).Text.Trim
            lsTablas(iOrg).Fila("DecUnidades") = aCbo(2).Text.Trim
            lsTablas(iOrg).Fila("DecTotLinVenta") = aCbo(3).Text.Trim
            '------------------------------------------------------------
            lsTablas(iOrg).Fila("Digitos_Referencia") = Fab_00.Text.Trim      'Numero Digitos
            If aOpt(0).Checked = True Then
                lsTablas(iOrg).Fila("Vencimientos") = "D" 'dias naturales
            Else
                lsTablas(iOrg).Fila("Vencimientos") = "M" 'meses
            End If

            '---- Configuraciones para ofertas -----------------------------            
            lsTablas(iOrg).Fila("PlazoEntrega") = aAlf(18).Text
            lsTablas(iOrg).Fila("PlazoValidez") = aAlf(19).Text
            '---------------------------------------------------------------

            '---- Otras configuraciones ------------------------------------
            lsTablas(iOrg).Fila("Tickets") = fnGrabarCheck(aChk(0).Checked)
            lsTablas(iOrg).Fila("AlbaranA5") = fnGrabarCheck(aChk(1).Checked)
            lsTablas(iOrg).Fila("FacturaA5") = fnGrabarCheck(aChk(2).Checked)
            lsTablas(iOrg).Fila("Impr_Ftra_Email") = aChk(10).Checked
            lsTablas(iOrg).Fila("CargosLineasCompra") = fnGrabarCheck(aChk(8).Checked)
            lsTablas(iOrg).Fila("Minimo_Facturar") = aNum(0).Value
            lsTablas(iOrg).Fila("UltimosPrecios") = aNum(1).Value
            lsTablas(iOrg).Fila("RutaArchivoDoc") = aAlf(20).Text
            lsTablas(iOrg).Fila("PdfPedProveedores") = aChk(11).Checked 'generar archivo documental de Ped.Proveedores
            lsTablas(iOrg).Fila("PdfPedClientes") = aChk(12).Checked 'generar archivo documental de Ped.Clientes
            lsTablas(iOrg).Fila("PdfFacturas") = aChk(13).Checked 'Generar archivo documental de albaranes
            lsTablas(iOrg).Fila("Cobrar_Remesas") = aChk(14).Checked 'grabar cobro al remesar
            lsTablas(iOrg).Fila("SerieReparaciones") = aCbo(4).Text
            lsTablas(iOrg).Fila("SistemaFiscalInternacional") = aChk(15).Checked 'sistema fiscal internacional
            '--------------------------------------------------------------

            '---- claves para equipos de fabricación ----------------------
            lsTablas(iOrg).Fila("claveConfig") = aAlf(22).Text
            lsTablas(iOrg).Fila("ClaveApagado") = aAlf(23).Text
            '--------------------------------------------------------------
            '==================================================================================================



            '==================================================================================================
            'Configuraciones para envios de correos
            '==================================================================================================
            lsTablas(iOrg).Fila("ServidorSMTP") = aAlf(16).Text
            lsTablas(iOrg).Fila("ConexionSSL") = fnGrabarCheck(aChk(7).Checked)
            lsTablas(iOrg).Fila("PuertoSMTP") = aAlf(17).Text
            lsTablas(iOrg).Fila("Acuse_Recibo") = aChk(9).Checked
            lsTablas(iOrg).Fila("EmailGeneral") = aAlf(24).Text

            vCorreo.ServidorSMTP = aAlf(16).Text
            vCorreo.ConexionSSL = aChk(7).Checked
            vCorreo.PuertoSMTP = aAlf(17).Text
            vCorreo.Acuserecibo = aChk(9).Checked
            vCorreo.EmailGeneral = aAlf(24).Text

            '(Ofertas a Clientes)
            lsTablas(iOrg).Fila("OferNAsunto") = fnGrabarCheck(aChk(3).Checked)
            lsTablas(iOrg).Fila("OferAsunto") = aAlf(12).Text
            lsTablas(iOrg).Fila("OferMensaje") = txtMenOfer.Text

            '(Pedidos a Proveedores)
            lsTablas(iOrg).Fila("PProNAsunto") = fnGrabarCheck(aChk(4).Checked)
            lsTablas(iOrg).Fila("PProAsunto") = aAlf(13).Text
            lsTablas(iOrg).Fila("PProMensaje") = txtMenPPro.Text

            '(Albaranes)
            lsTablas(iOrg).Fila("AlbNAsunto") = fnGrabarCheck(aChk(5).Checked)
            lsTablas(iOrg).Fila("AlbAsunto") = aAlf(14).Text
            lsTablas(iOrg).Fila("AlbMensaje") = txtMenAlb.Text

            '(Facturas)
            lsTablas(iOrg).Fila("FacNAsunto") = fnGrabarCheck(aChk(6).Checked)
            lsTablas(iOrg).Fila("FacAsunto") = aAlf(15).Text
            lsTablas(iOrg).Fila("FacMensaje") = txtMenFac.Text
            '==================================================================================================

            lsTablas(iOrg).Fila("LogoMenu") = picLogoMenu.Tag
            lsTablas(iOrg).Fila("LogoInformes") = picLogoInformes.Tag

            If aAlf(0).Tag = "NO" Then
                lsTablas(iOrg).Insert()
            Else
                lsTablas(iOrg).Update()
            End If

            If lsTablas(iOrg).Status <> 0 Then
                sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iOrg).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try

            If fnControlBloqueos(iOrg, aAlf(0).Tag) = True Then Exit Sub

            '==================================================================================================
            'Datos de la empresa 
            '==================================================================================================
            aAlf(0).Tag = lsTablas(iOrg).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iOrg).Fila("Codigo").ToString
            aAlf(1).Text = lsTablas(iOrg).Fila("NombreComercial").ToString
            aAlf(2).Text = lsTablas(iOrg).Fila("RazonSocial").ToString
            aAlf(3).Text = lsTablas(iOrg).Fila("Direccion").ToString
            aAlf(4).Text = lsTablas(iOrg).Fila("Poblacion").ToString
            aAlf(5).Text = lsTablas(iOrg).Fila("CP").ToString
            aAlf(6).Text = lsTablas(iOrg).Fila("Provincia").ToString
            aAlf(7).Text = lsTablas(iOrg).Fila("NIF").ToString
            aAlf(9).Text = lsTablas(iOrg).Fila("Telefono").ToString
            aAlf(10).Text = lsTablas(iOrg).Fila("Fax").ToString
            aAlf(8).Text = fnDesEncriptar(lsTablas(iOrg).Fila("ClaveAcceso").ToString)
            aAlf(11).Text = lsTablas(iOrg).Fila("EjercicioActual")
            aAlf(21).Text = lsTablas(iOrg).Fila("Codigo_Siconta")
            '==================================================================================================



            '==================================================================================================
            'Configuraciones
            '==================================================================================================
            '---- Configuracion decimales -------------------------------
            aCbo(0).SelectedIndex = lsTablas(iOrg).Fila("DecCosto")
            aCbo(1).SelectedIndex = lsTablas(iOrg).Fila("DecVenta")
            aCbo(2).SelectedIndex = lsTablas(iOrg).Fila("DecUnidades")
            aCbo(3).SelectedIndex = lsTablas(iOrg).Fila("DecTotLinVenta")
            '------------------------------------------------------------
            Fab_00.SelectedItem = lsTablas(iOrg).Fila("Digitos_Referencia")
            If lsTablas(iOrg).Fila("Vencimientos") = "D" Then 'dias naturales
                aOpt(0).Checked = True
            Else
                aOpt(1).Checked = True
            End If


            '---- Configuraciones para ofertas ----------------------------
            aAlf(18).Text = lsTablas(iOrg).Fila("PlazoEntrega")
            aAlf(19).Text = lsTablas(iOrg).Fila("PlazoValidez")
            '--------------------------------------------------------------

            '---- Otras configuraciones -----------------------------------
            aChk(0).Checked = fnLeerCheck(lsTablas(iOrg).Fila("Tickets").ToString)
            aChk(1).Checked = fnLeerCheck(lsTablas(iOrg).Fila("AlbaranA5").ToString)
            aChk(2).Checked = fnLeerCheck(lsTablas(iOrg).Fila("FacturaA5").ToString)
            aChk(8).Checked = fnLeerCheck(lsTablas(iOrg).Fila("CargosLineasCompra").ToString)
            aNum(0).Value = lsTablas(iOrg).Fila("Minimo_Facturar")
            aNum(1).Value = lsTablas(iOrg).Fila("UltimosPrecios")
            aAlf(20).Text = lsTablas(iOrg).Fila("RutaArchivoDoc").ToString
            aChk(11).Checked = lsTablas(iOrg).Fila("PdfPedProveedores") 'generar archivo documental de Ped.Proveedores
            aChk(12).Checked = lsTablas(iOrg).Fila("PdfPedClientes") 'generar archivo documental de Ped.Clientes
            aChk(13).Checked = lsTablas(iOrg).Fila("PdfFacturas") 'Generar archivo documental de facturas
            aChk(14).Checked = lsTablas(iOrg).Fila("Cobrar_Remesas")

            Dim vIdx As Short = aCbo(4).FindStringExact(lsTablas(iOrg).Fila("serieReparaciones"))
            If vIdx >= 0 Then
                aCbo(4).SelectedIndex = vIdx
            End If

            aChk(15).Checked = lsTablas(iOrg).Fila("SistemaFiscalInternacional")
            '--------------------------------------------------------------

            '---- claves para equipos de fabricación ----------------------
            aAlf(22).Text = lsTablas(iOrg).Fila("claveConfig")
            aAlf(23).Text = lsTablas(iOrg).Fila("ClaveApagado")
            '--------------------------------------------------------------
            '==================================================================================================



            '==================================================================================================
            'Configuraciones para envios de correos
            '==================================================================================================
            aAlf(16).Text = lsTablas(iOrg).Fila("ServidorSMTP")
            aChk(7).Checked = fnLeerCheck(lsTablas(iOrg).Fila("ConexionSSL"))
            aAlf(17).Text = lsTablas(iOrg).Fila("PuertoSMTP")
            aChk(9).Checked = lsTablas(iOrg).Fila("Acuse_Recibo")
            aChk(10).Checked = lsTablas(iOrg).Fila("Impr_Ftra_Email")
            aAlf(24).Text = lsTablas(iOrg).Fila("EmailGeneral")

            '(Ofertas a Clientes)
            aChk(3).Checked = fnLeerCheck(lsTablas(iOrg).Fila("OferNAsunto"))
            aAlf(12).Text = lsTablas(iOrg).Fila("OferAsunto")
            txtMenOfer.Text = lsTablas(iOrg).Fila("OferMensaje")

            '(Pedidos a Proveedores)
            aChk(4).Checked = fnLeerCheck(lsTablas(iOrg).Fila("PProNAsunto"))
            aAlf(13).Text = lsTablas(iOrg).Fila("PProAsunto")
            txtMenPPro.Text = lsTablas(iOrg).Fila("PProMensaje")

            '(Albaranes)
            aChk(5).Checked = fnLeerCheck(lsTablas(iOrg).Fila("AlbNAsunto"))
            aAlf(14).Text = lsTablas(iOrg).Fila("AlbAsunto")
            txtMenAlb.Text = lsTablas(iOrg).Fila("AlbMensaje")

            '(Facturas)
            aChk(6).Checked = fnLeerCheck(lsTablas(iOrg).Fila("FacNAsunto"))
            aAlf(15).Text = lsTablas(iOrg).Fila("FacAsunto")
            txtMenFac.Text = lsTablas(iOrg).Fila("FacMensaje")
            '==================================================================================================



            '=====================================================================================
            'Leer Logo Menu
            '=====================================================================================
            If FileIO.FileSystem.FileExists(vDirectorio & "\Imagenes\" & picLogoMenu.Tag) Then
                picLogoMenu.Image.Dispose() 'liberar los recursos de la imagen (sino queda bloqueada y no se puede eliminar)
            End If

            picLogoMenu.Image = Nothing
            'picLogoMenu.Tag = vDirectorio & "\Imagenes\" & lsTablas(iOrg).Fila("LogoMenu")
            picLogoMenu.Tag = lsTablas(iOrg).Fila("LogoMenu")

            If IO.File.Exists(vDirectorio & "\Imagenes\" & picLogoMenu.Tag) = True Then
                picLogoMenu.Image = Image.FromFile(vDirectorio & "\Imagenes\" & picLogoMenu.Tag)
            Else
                picLogoMenu.Tag = ""
            End If
            '=====================================================================================

            '=====================================================================================
            'Leer Logo Informes 
            '=====================================================================================
            If FileIO.FileSystem.FileExists(vDirectorio & "\Imagenes\" & picLogoInformes.Tag) Then
                picLogoInformes.Image.Dispose() 'liberar los recursos de la imagen (sino queda bloqueada y no se puede eliminar)
            End If

            picLogoInformes.Image = Nothing
            picLogoInformes.Tag = lsTablas(iOrg).Fila("LogoInformes")

            If IO.File.Exists(vDirectorio & "\Imagenes\" & picLogoInformes.Tag) = True Then
                picLogoInformes.Image = Image.FromFile(vDirectorio & "\Imagenes\" & picLogoInformes.Tag)
            Else
                picLogoInformes.Tag = ""
            End If
            '=====================================================================================
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iOrg).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            'For i As Integer = 0 To aAlf.Count - 1 : aAlf(i).Text = "" : Next i
            'For i As Integer = 0 To aNum.Count - 1 : aNum(i).Text = "" : Next i
            'For i As Integer = 0 To aChk.Count - 1 : aChk(i).Checked = False : Next i

            txtMenOfer.Text = ""
            txtMenPPro.Text = ""
            txtMenAlb.Text = ""
            txtMenFac.Text = ""
            Fab_00.SelectedIndex = 0
            aOpt(0).Checked = True


            '---- Quitar imagen del logo Menu -------------------------------------------
            If FileIO.FileSystem.FileExists(picLogoMenu.Tag) Then
                picLogoMenu.Image.Dispose() 'liberar los recursos de la imagen (sino queda bloqueada y no se puede eliminar)
            End If
            picLogoMenu.Image = Nothing
            picLogoMenu.Tag = ""
            '--------------------------------------------------------------------------------

            '---- Quitar imagen del logo Informes -------------------------------------------
            If FileIO.FileSystem.FileExists(picLogoInformes.Tag) Then
                picLogoInformes.Image.Dispose() 'liberar los recursos de la imagen (sino queda bloqueada y no se puede eliminar)
            End If
            picLogoInformes.Image = Nothing
            picLogoInformes.Tag = ""
            '--------------------------------------------------------------------------------
            aCbo(0).SelectedIndex = 0
            aCbo(1).SelectedIndex = 0
            aCbo(2).SelectedIndex = 0
            aCbo(3).SelectedIndex = 0


            RecargarObligatorios(TabControl1.TabPages(0).Controls)

            ' aAlf(0).Text = fnProximoCodigo(lsTablas(iOrg), "Codigo").ToString.PadLeft(aAlf(0).MaxLength, "0")

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPrimero()

        Try

            If lsTablas(iOrg).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iOrg).MoveFrist()

            If lsTablas(iOrg).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(iOrg).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iOrg).MoveFrist()
            Else
                lsTablas(iOrg).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iOrg).MoveNext()
            End If

            If lsTablas(iOrg).Status <> 0 And lsTablas(iOrg).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iOrg), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        If lsTablas(iOrg).TotalRecords = 0 Then
            MsgBox("No hay registros.", MsgBoxStyle.Information)
            aAlf(0).Focus()
            Exit Sub
        End If

        lsTablas(iOrg).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
        lsTablas(iOrg).MoveLast()

        If lsTablas(iOrg).Status <> 0 And lsTablas(iOrg).Status <> 9 Then
            aAlf(0).Tag = "NO"
            sbERRORES(lsTablas(iOrg), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            aAlf(0).Focus()
            Exit Sub
        Else
            sbLeer()
        End If

        aAlf(1).Focus()

    End Sub

#End Region



End Class