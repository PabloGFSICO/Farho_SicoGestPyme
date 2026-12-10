Public Class frmReimpresionFacturas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim TotalFac As Double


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

#Region "Alf"

    Private Sub me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Select Case vIndice
            Case 0
                Application.DoEvents()
                sbPoneBlancos()
        End Select

    End Sub

    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0, 3 'Tipo
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "F"

            Case 1, 4 'serie                                                
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "001"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(3, "0")
                If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(vIndice).Text & "'") = True Then
                    If vIndice = 1 Then
                        pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
                    Else
                        pnSerie2.Text = lsTablas(iNDocE).Fila("Letra")
                    End If
                Else
                    If vIndice = 1 Then
                        pnSerie.Text = ""
                    Else
                        pnSerie2.Text = ""
                    End If
                    aAlf(vIndice).Focus() : Exit Sub
                End If

            Case 2
                If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                '============================================================================================================
                'LEEO EL RECAPITULATIVO
                '============================================================================================================
                If lsTablas(Iresu).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'") = False Then
                    MsgBox("Factura/Abono no Existe.", MsgBoxStyle.Exclamation)
                    aAlf(2).Focus() : Exit Sub
                Else
                    aAlf(0).Tag = lsTablas(Iresu).Fila("Id")
                    VCodigoEmail = lsTablas(Iresu).Fila("Cliente").ToString
                    If lsTablas(Iresu).Fila("Cliente").ToString <> "99999" Then
                        If lsTablas(iCli).GetEqual("Codigo='" & lsTablas(Iresu).Fila("Cliente").ToString & "'") = True Then
                            Desde_00.Text = lsTablas(iCli).Fila("NombreComercial").ToString
                            Desde_01.Text = lsTablas(iCli).Fila("RazonSocial").ToString
                            Desde_02.Text = lsTablas(iCli).Fila("Direccion").ToString
                            Desde_03.Text = lsTablas(iCli).Fila("CP").ToString
                            Desde_04.Text = lsTablas(iCli).Fila("Poblacion").ToString
                            Desde_05.Text = lsTablas(iCli).Fila("Provincia").ToString
                            vEmailCliente = lsTablas(iCli).Fila("Email").ToString
                        Else
                            Desde_00.Text = ""
                            Desde_01.Text = ""
                            Desde_02.Text = ""
                            Desde_03.Text = ""
                            Desde_04.Text = ""
                            Desde_05.Text = ""
                        End If
                    Else
                        If lsTablas(Icab).GetEqual("Factura='" & aAlf(0).Text & "' AND SerieFac='" & aAlf(1).Text & "' AND NFactura='" & aAlf(2).Text & "'") = True Then
                            Desde_00.Text = lsTablas(Icab).Fila("Nombre").ToString
                            Desde_01.Text = lsTablas(Icab).Fila("RazonSocial").ToString
                            Desde_02.Text = lsTablas(Icab).Fila("Direccion").ToString
                            Desde_03.Text = lsTablas(Icab).Fila("CP").ToString
                            Desde_04.Text = lsTablas(Icab).Fila("Poblacion").ToString
                            Desde_05.Text = lsTablas(Icab).Fila("Provincia").ToString
                        Else
                            Desde_00.Text = ""
                            Desde_01.Text = ""
                            Desde_02.Text = ""
                            Desde_03.Text = ""
                            Desde_04.Text = ""
                            Desde_05.Text = ""
                        End If
                    End If


                    If lsTablas(Iresu).Fila("Base1") + lsTablas(Iresu).Fila("Base2") + lsTablas(Iresu).Fila("Base3") <> 0 Then
                        GridIVA.set_TextMatrix(1, 0, IIf(lsTablas(Iresu).Fila("Base1") = 0, "", Format(lsTablas(Iresu).Fila("Base1"), "#,##0.00"))) 'base
                        GridIVA.set_TextMatrix(1, 1, IIf(lsTablas(Iresu).Fila("IVA1") = 0, "", Format(lsTablas(Iresu).Fila("IVA1"), "0.00"))) '%IVA
                        GridIVA.set_TextMatrix(1, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA1") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA1"), "#,##0.00"))) 'Cuota IVA
                        GridIVA.set_TextMatrix(1, 3, IIf(lsTablas(IResu).Fila("ImporteRec1") = 0, "", Format(lsTablas(IResu).Fila("Rec1"), "0.00"))) '%Rec
                        GridIVA.set_TextMatrix(1, 4, IIf(lsTablas(Iresu).Fila("ImporteRec1") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec1"), "#,##0.00"))) 'Cuota REC

                        GridIVA.set_TextMatrix(2, 0, IIf(lsTablas(Iresu).Fila("Base2") = 0, "", Format(lsTablas(Iresu).Fila("Base2"), "#,##0.00"))) 'base
                        GridIVA.set_TextMatrix(2, 1, IIf(lsTablas(Iresu).Fila("IVA2") = 0, "", Format(lsTablas(Iresu).Fila("IVA2"), "0.00"))) '%IVA
                        GridIVA.set_TextMatrix(2, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA2") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA2"), "#,##0.00"))) 'Cuota IVA
                        GridIVA.set_TextMatrix(2, 3, IIf(lsTablas(IResu).Fila("ImporteRec2") = 0, "", Format(lsTablas(IResu).Fila("Rec2"), "0.00"))) '%Rec
                        GridIVA.set_TextMatrix(2, 4, IIf(lsTablas(Iresu).Fila("ImporteRec2") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec2"), "#,##0.00"))) 'Cuota REC

                        GridIVA.set_TextMatrix(3, 0, IIf(lsTablas(Iresu).Fila("Base3") = 0, "", Format(lsTablas(Iresu).Fila("Base3"), "#,##0.00"))) 'base
                        GridIVA.set_TextMatrix(3, 1, IIf(lsTablas(Iresu).Fila("IVA3") = 0, "", Format(lsTablas(Iresu).Fila("IVA3"), "0.00"))) '%IVA
                        GridIVA.set_TextMatrix(3, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA3") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA3"), "#,##0.00"))) 'Cuota IVA
                        GridIVA.set_TextMatrix(3, 3, IIf(lsTablas(IResu).Fila("ImporteRec3") = 0, "", Format(lsTablas(IResu).Fila("Rec3"), "0.00"))) '%Rec
                        GridIVA.set_TextMatrix(3, 4, IIf(lsTablas(Iresu).Fila("ImporteRec3") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec3"), "#,##0.00"))) 'Cuota REC

                        TotalFac = lsTablas(Iresu).Fila("ImporteNeto") + lsTablas(Iresu).Fila("ImportePortes") - lsTablas(Iresu).Fila("ImporteDto") + lsTablas(Iresu).Fila("ImporteIVA1") + lsTablas(Iresu).Fila("ImporteRec1") + lsTablas(Iresu).Fila("ImporteIVA2") + lsTablas(Iresu).Fila("ImporteRec2") + lsTablas(Iresu).Fila("ImporteIVA3") + lsTablas(Iresu).Fila("ImporteRec3") + lsTablas(Iresu).Fila("Impo_Recicla") + lsTablas(Iresu).Fila("Impo_Acumula") - lsTablas(Iresu).Fila("ImporteRet")
                    Else
                        TotalFac = lsTablas(Iresu).Fila("ImporteNeto") + lsTablas(Iresu).Fila("ImportePortes") - lsTablas(Iresu).Fila("ImporteDto")
                    End If

                    aNum(0).Text = TotalFac
                    '============================================================================================================
                End If

            Case 5, 6 'Numero
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                If vIndice = 2 Then 'una factura
                    '============================================================================================================
                    'LEEO EL RECAPITULATIVO
                    '============================================================================================================
                    If lsTablas(Iresu).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'") = False Then
                        MsgBox("Factura/Abono no Existe.", MsgBoxStyle.Exclamation)
                        aAlf(2).Focus() : Exit Sub
                    Else
                        aAlf(0).Tag = lsTablas(Iresu).Fila("Id")
                        VCodigoEmail = lsTablas(Iresu).Fila("Cliente").ToString
                        If lsTablas(Iresu).Fila("Cliente").ToString <> "99999" Then
                            If lsTablas(iCli).GetEqual("Codigo='" & lsTablas(Iresu).Fila("Cliente").ToString & "'") = True Then
                                Desde_00.Text = lsTablas(iCli).Fila("NombreComercial").ToString
                                Desde_01.Text = lsTablas(iCli).Fila("RazonSocial").ToString
                                Desde_02.Text = lsTablas(iCli).Fila("Direccion").ToString
                                Desde_03.Text = lsTablas(iCli).Fila("CP").ToString
                                Desde_04.Text = lsTablas(iCli).Fila("Poblacion").ToString
                                Desde_05.Text = lsTablas(iCli).Fila("Provincia").ToString
                                vEmailCliente = lsTablas(iCli).Fila("Email").ToString
                            Else
                                Desde_00.Text = ""
                                Desde_01.Text = ""
                                Desde_02.Text = ""
                                Desde_03.Text = ""
                                Desde_04.Text = ""
                                Desde_05.Text = ""
                            End If
                        Else
                            If lsTablas(Icab).GetEqual("Factura='" & aAlf(0).Text & "' AND SerieFac='" & aAlf(1).Text & "' AND NFactura='" & aAlf(2).Text & "'") = True Then
                                Desde_00.Text = lsTablas(Icab).Fila("Nombre").ToString
                                Desde_01.Text = lsTablas(Icab).Fila("RazonSocial").ToString
                                Desde_02.Text = lsTablas(Icab).Fila("Direccion").ToString
                                Desde_03.Text = lsTablas(Icab).Fila("CP").ToString
                                Desde_04.Text = lsTablas(Icab).Fila("Poblacion").ToString
                                Desde_05.Text = lsTablas(Icab).Fila("Provincia").ToString
                            Else
                                Desde_00.Text = ""
                                Desde_01.Text = ""
                                Desde_02.Text = ""
                                Desde_03.Text = ""
                                Desde_04.Text = ""
                                Desde_05.Text = ""
                            End If
                        End If

                        If lsTablas(Iresu).Fila("Base1") + lsTablas(Iresu).Fila("Base2") + lsTablas(Iresu).Fila("Base3") <> 0 Then
                            GridIVA.set_TextMatrix(1, 0, IIf(lsTablas(Iresu).Fila("Base1") = 0, "", Format(lsTablas(Iresu).Fila("Base1"), "#,##0.00"))) 'base
                            GridIVA.set_TextMatrix(1, 1, IIf(lsTablas(Iresu).Fila("IVA1") = 0, "", Format(lsTablas(Iresu).Fila("IVA1"), "0.00"))) '%IVA
                            GridIVA.set_TextMatrix(1, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA1") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA1"), "#,##0.00"))) 'Cuota IVA
                            GridIVA.set_TextMatrix(1, 3, IIf(lsTablas(IResu).Fila("ImporteRec1") = 0, "", Format(lsTablas(IResu).Fila("Rec1"), "0.00"))) '%Rec
                            GridIVA.set_TextMatrix(1, 4, IIf(lsTablas(Iresu).Fila("ImporteRec1") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec1"), "#,##0.00"))) 'Cuota REC

                            GridIVA.set_TextMatrix(2, 0, IIf(lsTablas(Iresu).Fila("Base2") = 0, "", Format(lsTablas(Iresu).Fila("Base2"), "#,##0.00"))) 'base
                            GridIVA.set_TextMatrix(2, 1, IIf(lsTablas(Iresu).Fila("IVA2") = 0, "", Format(lsTablas(Iresu).Fila("IVA2"), "0.00"))) '%IVA
                            GridIVA.set_TextMatrix(2, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA2") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA2"), "#,##0.00"))) 'Cuota IVA
                            GridIVA.set_TextMatrix(2, 3, IIf(lsTablas(IResu).Fila("ImporteRec2") = 0, "", Format(lsTablas(IResu).Fila("Rec2"), "0.00"))) '%Rec
                            GridIVA.set_TextMatrix(2, 4, IIf(lsTablas(Iresu).Fila("ImporteRec2") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec2"), "#,##0.00"))) 'Cuota REC

                            GridIVA.set_TextMatrix(3, 0, IIf(lsTablas(Iresu).Fila("Base3") = 0, "", Format(lsTablas(Iresu).Fila("Base3"), "#,##0.00"))) 'base
                            GridIVA.set_TextMatrix(3, 1, IIf(lsTablas(Iresu).Fila("IVA3") = 0, "", Format(lsTablas(Iresu).Fila("IVA3"), "0.00"))) '%IVA
                            GridIVA.set_TextMatrix(3, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA3") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA3"), "#,##0.00"))) 'Cuota IVA
                            GridIVA.set_TextMatrix(3, 3, IIf(lsTablas(IResu).Fila("ImporteRec3") = 0, "", Format(lsTablas(IResu).Fila("Rec3"), "0.00"))) '%Rec
                            GridIVA.set_TextMatrix(3, 4, IIf(lsTablas(Iresu).Fila("ImporteRec3") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec3"), "#,##0.00"))) 'Cuota REC

                            TotalFac = lsTablas(Iresu).Fila("ImporteNeto") + lsTablas(Iresu).Fila("ImportePortes") - lsTablas(Iresu).Fila("ImporteDto") + lsTablas(Iresu).Fila("ImporteIVA1") + lsTablas(Iresu).Fila("ImporteRec1") + lsTablas(Iresu).Fila("ImporteIVA2") + lsTablas(Iresu).Fila("ImporteRec2") + lsTablas(Iresu).Fila("ImporteIVA3") + lsTablas(Iresu).Fila("ImporteRec3") + lsTablas(Iresu).Fila("Impo_Recicla") + lsTablas(Iresu).Fila("Impo_Acumula") - lsTablas(Iresu).Fila("ImporteRet")

                        Else
                            TotalFac = lsTablas(Iresu).Fila("ImporteNeto") + lsTablas(Iresu).Fila("ImportePortes") - lsTablas(Iresu).Fila("ImporteDto")
                        End If

                        aNum(0).Text = TotalFac
                        End If
                        '============================================================================================================
                    End If
        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'impresora
                    '---- comprobar si se ha seleccionado factura ------
                    If TabControl1.SelectedIndex = 0 Then 'una factura
                        If IsNumeric(aAlf(0).Tag) = False Then
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
                    '---------------------------------------------------

                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_FACTURA) = False Then Exit Sub

                    sbImprimir(vIndice)

                    aAlf(0).Focus()
                    Exit Sub



                Case 1 'pantalla
                    '---- comprobar si se ha seleccionado factura ------
                    If TabControl1.SelectedIndex = 0 Then 'una factura
                        If IsNumeric(aAlf(0).Tag) = False Then
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
                    '---------------------------------------------------

                    sbImprimir(vIndice)



                Case 2 'Fin
                    Me.Close()
                    Exit Sub



                Case 3 'enviar e-mail
                    '---- comprobar si se ha seleccionado factura ------
                    If TabControl1.SelectedIndex = 0 Then 'una factura
                        If IsNumeric(aAlf(0).Tag) = False Then
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
                    '---------------------------------------------------

                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                        sbEnviarEmail()
                    End If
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

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------


            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Tab"

    Private Sub TabControl_Click(sender As Object, e As System.EventArgs) Handles TabControl1.Click

        Select Case TabControl1.SelectedIndex
            Case 0 'Una Factura
                btnOpciones_03.Enabled = True
                aAlf(0).Focus()


            Case 1 'Desde Factura Hasta Factura
                btnOpciones_03.Enabled = False
                aAlf(3).Focus()
        End Select

    End Sub

#End Region

#Region "Procedimientos"

    Private Sub sbEnviarEmail()

        Try

            sbImprimir(3)

            With vRegInternet
                .Para = lsTablas(iCli).Fila("Email")
                .Asunto = vCorreo.DatosEnvioFacturas.Asunto

                If vCorreo.DatosEnvioFacturas.NumeroEnAsunto = True Then
                    .Asunto = .Asunto & aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text
                End If

                .CC = ""
                .CCO = ""
                .Mensaje = vCorreo.DatosEnvioFacturas.Mensaje
                .Adjuntar = vNombreDoc & ".pdf"
            End With

            vIdxTablaBusca = iCli 'indice de tabla para la busqueda de destinatarios
            vEnvioEmail = "C"
            AbreForm(frmEnvioEmail, True, Me)
            frmEnvioEmail.Dispose()

            If vTraspasa = "OK" Then 'enviado correctamente
                vTraspasa = ""
                sbGrabarEnvioEmail(aAlf(0).Text, aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text, lsTablas(IResu).Fila("Cliente"), vRegInternet.Para, vRegInternet.CC, vRegInternet.CCO)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimir(pIndice As Short)
        Dim vPantalla As Boolean = False
        Dim vEmail As Boolean = False

        If pIndice = 1 Then vPantalla = True
        If pIndice = 3 Then vEmail = True

        Try

            '---- inicializar impreso -------------------
            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            Dim print As New Informes.Impresos.clsImprimir()
            print.Inicializar() '-INICIALIZAR EL OBJETO
            print.Impresora = vIMPRESORA_Seleccionada

            If vConfig.ImprimirAlbaranA5 = True Then
                If vEmail = True Then '#aki#

                Else

                End If
            Else
                If vEmail = True Then
                    print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, vPantalla)
                Else
                    print.CargaImpreso(strDocumentos.DOC_FACTURA, vPantalla)
                End If
            End If
            '---------------------------------------------

            If TabControl1.SelectedIndex = 0 Then 'una factura
                sbImprimirFactura(print, aAlf(0).Text, aAlf(1).Text, aAlf(2).Text, vPantalla, aChk(0).Checked, 1, False, fnNombrePuntoVenta(aAlf(0).Text, aAlf(1).Text, aAlf(2).Text))
            Else 'Desde Factura Hasta Factura                        
                For f As Integer = SDbl(aAlf(5).Text) To SDbl(aAlf(6).Text)
                    sbImprimirFactura(print, aAlf(3).Text, aAlf(4).Text, f.ToString.PadLeft(6, "0"), vPantalla, aChk(1).Checked, 1, False, fnNombrePuntoVenta(aAlf(3).Text, aAlf(4).Text, f.ToString.PadLeft(6, "0")))
                    print.NuevoDocumento()
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Function fnNombrePuntoVenta(pTipoFac As String, pSerieFac As String, pNumFac As String) As String
        'DEVUELVE EL NOMBRE DEL CLIENTE DE VENTA DE LA FACTURA
        Dim vSQL As String = ""

        fnNombrePuntoVenta = ""

        Try
            Dim vReg As DataRow
            vSQL = "select top 1 Nombre from " & lsTablas(Icab).Tabla_Parseada & " where Factura='" & pTipoFac & "' and SerieFac='" & pSerieFac & "' and NFactura='" & pNumFac & "'"
            vReg = lsTablas(Icab).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnNombrePuntoVenta = vReg("Nombre")
            End If
            vReg = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Private Sub sbPoneBlancos()

        Try

            For i As Short = 0 To aAlf.Count - 1
                aAlf(i).Text = ""
            Next

            For i As Short = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            aAlf(0).Tag = ""


            Desde_00.Text = ""
            Desde_01.Text = ""
            Desde_02.Text = ""
            Desde_03.Text = ""
            Desde_04.Text = ""
            Desde_05.Text = ""


            '---- Limpiar Grid IVAS ----
            If IsNothing(GridIVA.Rows) = True Or IsNothing(GridIVA.Cols) = True Then Exit Sub

            Dim f As Short = 0
            Dim c As Short = 0

            Try

                For f = 1 To 3
                    For c = 0 To 4
                        GridIVA.set_TextMatrix(f, c, "")
                    Next
                Next

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[f=" & f & "][c=" & c & "][Rows=" & GridIVA.Rows & "][Cols=" & GridIVA.Cols & "] - " & ex.ToString)
            End Try
            '---------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

End Class