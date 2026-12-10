Public Class frmConfigLectorRFID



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



#Region "Potencia"

    Private Sub barPotencia_Scroll(sender As Object, e As EventArgs) Handles barPotencia.Scroll

        'pnPotencia.Text = (barPotencia.Value + 1) * 10 & "%"

        sbMostrarPotencia(barPotencia.Value)

    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)
        Teclado.CajaTextoAsociada = aAlf(vIndice)

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'grabar
                    sbGrabar()
                    Close()



                Case 1 'cancelar
                    vTraspasa = ""
                    Close()



                Case 2 'menos (potencia)
                    If barPotencia.Value <= 5 Then
                        sbMostrarPotencia(0)
                    Else
                        sbMostrarPotencia(barPotencia.Value - 5)
                    End If



                Case 3 'más (potencia)
                    If barPotencia.Value >= 95 Then
                        sbMostrarPotencia(100)
                    Else
                        sbMostrarPotencia(barPotencia.Value + 5)
                    End If



                Case 4 'prueba de lectura
                    sbGrabar()

                    AbreForm(frmPruebasRFID, True)
                    frmPruebasRFID.Dispose()



                Case 5 'configurar etiqueta
                    '---- tipo impresion -------------------------
                    fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.ImpresionRFID, IIf(aChk(1).Checked = True, "S", "N"))
                    vConfig.ImpresionRFID = fnLeerCheck(fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.ImpresionRFID))
                    '---------------------------------------------

                    AbreForm(frmConfigEtiquetaEmisores, True)
                    frmConfigEtiquetaEmisores.Dispose()



                Case 6 'seleccionar impresora embalaje

                    Try

                        If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_ETIQUETAS) = False Then
                            Exit Sub
                        End If

                        pnDesImpresoraEmbalaje.Text = vIMPRESORA_Seleccionada
                        fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Impresora, vIMPRESORA_Seleccionada)
                        vIMPRESORA_Seleccionada = ""

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, ex.ToString)
                    End Try



                Case 7 'configurar EndPoint OPC_Server                    
                    AbreForm(frmConfigEndPointOPC, True)
                    frmConfigEndPointOPC.Dispose()

                    pnNombreEndPoint.Text = fnConfigEndPointOPCServer(False, eConfigEndPointOPCServer.EndPoint)



                Case 8 'Quitar EndPoint
                    pnNombreEndPoint.Text = ""
                    fnConfigEndPointOPCServer(True, eConfigEndPointOPCServer.EndPoint, "")
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vIndice=" & vIndice & "] - " & ex.ToString)
        End Try

    End Sub

#End Region



#Region "Check"

    Private Sub Me_aChk_SicoCheck_Click(sender As Object, e As EventArgs) Handles Me.aChk_SicoCheck_Click

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 1 'check impresión RFID
                sbTipoImpresion(aChk(1).Checked)
        End Select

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



        '====================================================================================================
        'CONTROLAR LOS ACCESOS DESDE DIFERENTES PUESTOS
        '====================================================================================================
        If vParametro = strParametrosInicio.Tester Then aBtn(5).Visible = True 'ACCESO DESDE TESTER

        If vParametro = strParametrosInicio.Embalaje Then 'ACCESO DESDE EMBALAJE
            pnImpresoraEmbalaje.Visible = True
            sbTipoImpresion(aChk(1).Checked)
        End If

        If vParametro = strParametrosInicio.Llenado Then 'ACceso desde LLENADO
            pnOPCServer.Visible = True
            '---- Cargar ENdPoints -----------

            '--------------------------------
        End If
        '====================================================================================================


        Teclado.CajaTextoAsociada = aAlf(0)
        Teclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico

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



            '===========================================================================
            'LECTOR RFID
            '===========================================================================
            Try

                'tipo impresion
                fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.ImpresionRFID, IIf(aChk(1).Checked = True, "S", "N"))

                'IP 
                fnConfigRFID(True, eConfigRFID.IP, aAlf(0).Text & "." & aAlf(1).Text & "." & aAlf(2).Text & "." & aAlf(3).Text)

                'POTENCIA
                fnConfigRFID(True, eConfigRFID.Potencia, barPotencia.Value)

                'modelo
                fnConfigRFID(True, eConfigRFID.Modelo, cmbModelo.Text)

                'LECTURA UNICA
                fnConfigRFID(True, eConfigRFID.LecturaUnica, fnGrabarCheck(aChk(0).Checked))

                'Valor RSSID maximo
                'If aAlf(4).Text = "" Or aChk(0).Checked = False Then aAlf(4).Text = "0"
                If aAlf(4).Text = "" Then aAlf(4).Text = "0"

                fnConfigRFID(True, eConfigRFID.RSSID_Maximo, aAlf(4).Text * (-1))

                If aChk(0).Checked = False And SDbl(aAlf(4).Text) <> 0 Then
                    MsgBox("El valor 'RSSID máximo' solo es necesario con 'Lectura única'.", MsgBoxStyle.Information)
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Lector RFID] - " & ex.Message)
            End Try
            '===========================================================================

            sbLeerConfigLocales()

            vConfig.ImpresionRFID = fnLeerCheck(fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.ImpresionRFID))

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        '===========================================================================
        'LECTOR RFID
        '===========================================================================
        '---- IP ------------------------------------
        Try

            Dim vIP() As String = vConfigRFID.IP.Split(".") '  fnConfigRFID(False, eConfigRFID.IP, "0.0.0.0").Split(".")
            Dim i As Short = 0
            Do Until i = vIP.Length
                aAlf(i).Text = vIP(i)
                i = i + 1
            Loop

            '---- POTENCIA ---------------------------------
            sbMostrarPotencia(vConfigRFID.Potencia)
            '-----------------------------------------------

            '---- MODELO -----------------------------------
            Dim vIndex As Short = cmbModelo.FindStringExact(vConfigRFID.Modelo.ToString)
            If vIndex < 0 Then vIndex = 0
            cmbModelo.SelectedIndex = vIndex
            '-----------------------------------------------

            aChk(0).Checked = vConfigRFID.LecturaUnica
            aAlf(4).Text = vConfigRFID.RSSID_Maximo * -1

            aChk(1).Checked = fnLeerCheck(fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.ImpresionRFID))

            '---- EndPoint OPC_Server ---------------------------------
            pnNombreEndPoint.Text = fnConfigEndPointOPCServer(False, eConfigEndPointOPCServer.EndPoint)
            '----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Lector RFID] - " & ex.Message)
        End Try
        '===========================================================================

    End Sub

    Private Sub sbMostrarPotencia(pValor As Short)

        'MUESTRA LA POTENCIA EN %
        barPotencia.Value = pValor
        pnPotencia.Text = pValor & "%"

    End Sub


    Private Sub sbTipoImpresion(pRFID As Boolean)

        If pRFID = True Then
            aBtn(5).Visible = True
            aBtn(6).Visible = False
            pnDesImpresoraEmbalaje.Visible = False
        Else
            aBtn(6).Visible = True
            pnDesImpresoraEmbalaje.Visible = True
            pnDesImpresoraEmbalaje.Text = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Impresora)
        End If

    End Sub

    Private Sub sbCargarEndPoints()
        Dim vDiscoveryURL As String = ""

        Try

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



End Class
