Public Class frmRechazoTest

#Region "Definiciones"
    Private vIndice As Short

#End Region

#Region "Configuracion de controles"
    ''' <summary>
    ''' Configura los eventos y los controles
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        'abtnOpciones = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnOpciones", Me)


        '' Botones
        'For Each btn As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
        '    AddHandler btn.SICOBoton_OnClick, AddressOf Me.btnOpciones_Click
        'Next
    End Sub


    ''' <summary>
    ''' Elimina los manejadores de eventos
    ''' </summary>
    ''' <remarks></remarks>
    ''' 
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler
        'Cajas de texto
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()

        '' Botones
        'For Each btn As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
        '    RemoveHandler btn.SICOBoton_OnClick, AddressOf Me.btnOpciones_Click
        'Next
    End Sub

#End Region

#Region "Botones"

    Private Sub me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Select Case vIndice
            Case 0  'cancelar
                vTraspasa = ""
                vTraspasa1 = ""
                Me.Close()



            Case 1 'grabar
                Dim vTierra As Boolean = IIf(lbTierra.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.
                Dim vFuga As Boolean = IIf(lbFuga.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.
                Dim vAislamiento As Boolean = IIf(lbAislamiento.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.
                Dim vRigidez As Boolean = IIf(lbRigidez.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.
                Dim vPotencia As Boolean = IIf(lbPotencia.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.
                Dim vPerdidaAceite As Boolean = IIf(lbPerdidaAceite.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.
                Dim vAluminioMal As Boolean = IIf(lbAluminioMal.Tag = "0", True, False) 'se graba 'TRUE' si el resultado es correcto.

                If vTierra = True And vFuga = True And vAislamiento = True And vRigidez = True And vPotencia = True And vPerdidaAceite = True And vAluminioMal = True And cmbConceptosRechazo.SelectedIndex = 0 Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Seleccionar motivo del rechazo.", True, Color.Red)
                    Exit Sub
                End If

                If fnGrabarTest(Me.Tag, vTierra, lbTierraMotivo.Text, vFuga, lbFugaMotivo.Text, vAislamiento, lbAislamientoMotivo.Text, vRigidez, lbRigidezMotivo.Text, vPotencia, lbPotenciaMotivo.Text, vPerdidaAceite, lbPerdidaMotivo.Text, vAluminioMal, lbAluminioMotivo.Text, IIf(cmbConceptosRechazo.SelectedIndex = 0, "", cmbConceptosRechazo.Text)) = False Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar test.", True, Color.Red)
                    vTraspasa = ""
                    Exit Sub
                End If

                vRegistroRechazo.MotivoRechazo = ""

                If vTierra = False Then
                    vRegistroRechazo.MotivoRechazo = "Tierra"
                    If lbTierraMotivo.Text <> "" Then
                        vRegistroRechazo.MotivoRechazo = lbTierraMotivo.Text
                    End If
                Else
                    If vFuga = False Then
                        vRegistroRechazo.MotivoRechazo = "Fuga"
                        If lbFugaMotivo.Text <> "" Then
                            vRegistroRechazo.MotivoRechazo = lbFugaMotivo.Text
                        End If
                    Else
                        If vAislamiento = False Then
                            vRegistroRechazo.MotivoRechazo = "Aislamiento"
                            If lbAislamientoMotivo.Text <> "" Then
                                vRegistroRechazo.MotivoRechazo = lbAislamientoMotivo.Text
                            End If
                        Else
                            If vRigidez = False Then
                                vRegistroRechazo.MotivoRechazo = "Rigidez"
                                If lbRigidezMotivo.Text <> "" Then
                                    vRegistroRechazo.MotivoRechazo = lbRigidezMotivo.Text
                                End If
                            Else
                                If vPotencia = False Then
                                    vRegistroRechazo.MotivoRechazo = "Potencia"
                                    If lbPotenciaMotivo.Text <> "" Then
                                        vRegistroRechazo.MotivoRechazo = lbPotenciaMotivo.Text
                                    End If
                                Else
                                    If vPerdidaAceite = False Then
                                        vRegistroRechazo.MotivoRechazo = "Perdida aceite"
                                        If lbPerdidaAceite.Text <> "" Then
                                            vRegistroRechazo.MotivoRechazo = lbPerdidaAceite.Text
                                        End If
                                    Else
                                        If vAluminioMal = False Then
                                            vRegistroRechazo.MotivoRechazo = "Aluminio mal"
                                            If lbAluminioMal.Text <> "" Then
                                                vRegistroRechazo.MotivoRechazo = lbAluminioMal.Text
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If

                '---- TIPO RECHAZO (A=Aluminio / C=Carenado) -------------
                If TLMotivosAluminio.Left >= 0 Then
                    vTraspasa1 = "A" 'aluminio
                Else
                    vTraspasa1 = "C" 'carenado
                End If
                '----------------------------------------------------------

                vTraspasa = "OK"

                Me.Close()
        End Select

    End Sub

#End Region

#Region "Eventos del Formulario"

    Private Sub me_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        Me.Tag = vTraspasa 'Nº DE SERIE CARENADO
        Me.Tag1 = vTraspasa1 'nº tag de aluminio 'D2-165
        vTraspasa = ""
        vTraspasa1 = ""

        lbTierra.Tag = "0"
        lbTierraMotivo.Text = ""
        lbFuga.Tag = "0"
        lbFugaMotivo.Text = ""
        lbAislamiento.Tag = "0"
        lbAislamientoMotivo.Text = ""
        lbRigidez.Tag = "0"
        lbRigidezMotivo.Text = ""
        lbPotencia.Tag = "0"
        lbPotenciaMotivo.Text = ""
        lbPerdidaAceite.Tag = "0"
        lbPerdidaMotivo.Text = ""
        lbAluminioMal.Tag = "0"
        lbAluminioMotivo.Text = ""

        '---- colocar Layauts ------------------------------------
        TLMotivosCarenado.Dock = DockStyle.None
        TLMotivosCarenado.Left = TLMotivosCarenado.Width * -1
        TLMotivosAluminio.Dock = DockStyle.None
        TLMotivosAluminio.Left = TLMotivosAluminio.Width * -1
        TLBotones.Dock = DockStyle.None
        TLBotones.Left = TLBotones.Width * -1
        TLTipoRechazo.Dock = DockStyle.Fill
        '----------------------------------------------------------

        '=============================================================================
        'LEER CONCEPTOS RECHAZOS
        '=============================================================================
        cmbConceptosRechazo.Items.Add("(Seleccionar concepto)")

        Try
            Dim vSQL As String = "select descripcion from " & lsTablas(iCRech).Tabla_Parseada & " order by descripcion"

            fnAbreTablaAux(iAux1, iCRech, Name)

            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    cmbConceptosRechazo.Items.Add(lsTablas(iAux1).Lector("descripcion"))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        cmbConceptosRechazo.SelectedIndex = 0
        '=============================================================================

    End Sub

#End Region

#Region "Label Check"

    Private Sub lbTierra_Click(sender As Object, e As EventArgs) Handles lbTierra.Click

        Try

            sbImagenCheck(lbTierra)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbFuga_Click(sender As Object, e As EventArgs) Handles lbFuga.Click

        Try

            sbImagenCheck(lbFuga)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbAislamiento_Click(sender As Object, e As EventArgs) Handles lbAislamiento.Click

        Try

            sbImagenCheck(lbAislamiento)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbRigidez_Click(sender As Object, e As EventArgs) Handles lbRigidez.Click

        Try

            sbImagenCheck(lbRigidez)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbPotencia_Click(sender As Object, e As EventArgs) Handles lbPotencia.Click

        Try

            sbImagenCheck(lbPotencia)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbPerdidaAceite_Click(sender As Object, e As EventArgs) Handles lbPerdidaAceite.Click

        Try

            sbImagenCheck(lbPerdidaAceite)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbAluminioMal_Click(sender As Object, e As EventArgs) Handles lbAluminioMal.Click

        Try

            sbImagenCheck(lbAluminioMal)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Label Motivo"

    Private Sub lbTierraMotivo_Click(sender As Object, e As EventArgs) Handles lbTierraMotivo.Click

        Try

            If lbTierra.Tag = "1" Then
                sbMostrarTeclado("Motivo de Tierra", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbTierraMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbTierraMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbFugaMotivo_Click(sender As Object, e As EventArgs) Handles lbFugaMotivo.Click

        Try

            If lbFuga.Tag = "1" Then
                sbMostrarTeclado("Motivo de Fuga", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbFugaMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbFugaMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbAislamientoMotivo_Click(sender As Object, e As EventArgs) Handles lbAislamientoMotivo.Click

        Try

            If lbAislamiento.Tag = "1" Then
                sbMostrarTeclado("Motivo de Aislamiento", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbAislamientoMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbAislamientoMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbRigidezMotivo_Click(sender As Object, e As EventArgs) Handles lbRigidezMotivo.Click

        Try

            If lbRigidez.Tag = "1" Then
                sbMostrarTeclado("Motivo de Rigidez", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbRigidezMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbRigidezMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbPotenciaMotivo_Click(sender As Object, e As EventArgs) Handles lbPotenciaMotivo.Click

        Try

            If lbPotencia.Tag = "1" Then
                sbMostrarTeclado("Motivo de Potencia", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbPotenciaMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbPotenciaMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbPerdidaMotivo_Click(sender As Object, e As EventArgs) Handles lbPerdidaMotivo.Click

        Try

            If lbPerdidaAceite.Tag = "1" Then
                sbMostrarTeclado("Motivo de Perdida aceite", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbPerdidaMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbPerdidaMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub lbAluminioMotivo_Click(sender As Object, e As EventArgs) Handles lbAluminioMotivo.Click

        Try

            If lbAluminioMal.Tag = "1" Then
                sbMostrarTeclado("Motivo de Aluminio mal estado", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Texto)
                lbAluminioMotivo.Texto = vTeclado.CadenaTecleo
            Else
                lbAluminioMotivo.Texto = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Label Tipo Rechazo"

    Private Sub lbTipoAluminio_Click(sender As Object, e As EventArgs) Handles lbTipoAluminio.Click

        If Me.Tag1 = "" Then 'D2-165
            sbMostrarMensaje(eTipoMensaje.Info, True, "Falta el aluminio.", True, Color.Red)
            Exit Sub
        End If

        TLTipoRechazo.Dock = DockStyle.None
        TLTipoRechazo.Left = TLTipoRechazo.Width * -1
        TLBotones.Dock = DockStyle.Bottom
        TLMotivosAluminio.Dock = DockStyle.Fill

    End Sub

    Private Sub lbTipoCarenado_Click(sender As Object, e As EventArgs) Handles lbTipoCarenado.Click

        If Me.Tag = "" Then
            sbMostrarMensaje(eTipoMensaje.Info, True, "Falta el carenado.", True, Color.Red)
            Exit Sub
        End If

        TLTipoRechazo.Dock = DockStyle.None
        TLTipoRechazo.Left = TLTipoRechazo.Width * -1
        TLMotivosCarenado.Dock = DockStyle.Top
        TLBotones.Dock = DockStyle.Bottom

    End Sub

    Private Sub lbAtrasTipoRechazo_Click(sender As Object, e As EventArgs) Handles lbAtrasTipoRechazo.Click

        '---- D1-205 -------------------------------------
        'TLTipoRechazo.Dock = DockStyle.None
        'TLTipoRechazo.Left = TLTipoRechazo.Width * -1
        vTraspasa = ""
        vTraspasa1 = ""
        Me.Close()
        '---------------------------------------------------

    End Sub

#End Region



#Region "Procedimientos"

    Private Sub sbImagenCheck(pLabel As SicontrolesWindowsNET.Etiqueta.SicoLabel)

        Try

            If SDbl(pLabel.Tag) = 0 Then
                pLabel.Tag = "1"
                pLabel.Image = imageList48x48.Images(1)
            Else
                pLabel.Tag = "0"
                pLabel.Image = imageList48x48.Images(0)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbMostrarTeclado(pTitulo As String, pCadenaTecleo As String, pTipoTeclado As SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado)

        Try

            frmTecladoNumerico.Text = pTitulo
            vTeclado.CadenaTecleo = pCadenaTecleo
            vTeclado.TipoTeclado = pTipoTeclado
            vTeclado.TeclaLibre = "CANCELAR"

            AbreForm(frmTecladoNumerico, True)
            frmTecladoNumerico.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        '---- SI EL TECLADO SE ABRIO COMO NUMERICO, COMPROBAR SI LA CADENA TECLEADA ES NUMERICA -------------
        If pTipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico Then
            If vTeclado.CadenaTecleo <> "<CANCELAR>" And IsNumeric(vTeclado.CadenaTecleo) = False Then vTeclado.CadenaTecleo = ""
        End If
        '----------------------------------------------------------------------------------------------------

    End Sub








#End Region


End Class