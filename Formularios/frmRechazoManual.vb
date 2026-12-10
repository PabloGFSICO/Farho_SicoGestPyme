Public Class frmRechazoManual
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short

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

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'referencia                
                pnDesArticulo.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Focus() : Exit Sub
                End If

                sbLeerEscandalloModelos()
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'referencia
                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNum(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'concepto motivo rechazo
                    vIdxTablaBusca = iCRech

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = lsTablas(iCRech).Leer_Registro_Libre(lsTablas(iCRech).Tabla, "descripcion", "codigo='" & vTraspasa & "'")
                        vTraspasa = ""
                        aNum(0).Focus()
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

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'GRabar
                    '================================================================================

                    '================================================================================
                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir 'Referencia'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    'comprobar modelo escandallo
                    If cmbModelos.Items.Count > 0 Then
                        If cmbModelos.SelectedIndex = 0 Then
                            MsgBox("Seleccionar 'Modelo escandallo'.", MsgBoxStyle.Exclamation)
                            cmbModelos.Focus()
                            Exit Sub
                        End If
                    End If

                    If aAlf(1).Text = "" Then
                        MsgBox("Introducir 'Motivo'.", MsgBoxStyle.Exclamation)
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aNum(0).Value = 0 Then
                        MsgBox("Introducir 'Cantidad'.", MsgBoxStyle.Exclamation)
                        aNum(0).Focus()
                        Exit Sub
                    End If
                    '================================================================================



                    If MsgBox("¿Grabar rechazo?" & vbCrLf & vbCrLf & pnDesArticulo.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If



                    '=============================================================================================
                    'GRABAR SALIDA POR RECHAZO DE LA REFERENCIA RECHAZADA
                    '=============================================================================================
                    Dim vNOF As String = "M" & Now.ToString("yyMMdd") & Now.ToString("HHmmssfff")

                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida_Rechazo, aAlf(0).Text, aNum(0).Value, vNOF) = True Then 'D1-175
                        If cmbModelos.Items.Count > 0 Then 'TIENE ESCANDALLO                                                
                            '---- GRABAR EL ESCANDALLO DEL PRODUCTO RECHAZADO -------------------------------------------
                            Dim vSQL As String = fnSQLEscandalloReferencia(cmbModelos.Text, aAlf(0).Text)

                            Try
                                lsTablas(iEArt).Lector_Cargar(vSQL)
                                Do Until lsTablas(iEArt).Lector.Read = False
                                    With vRegistroRechazo
                                        .Fecha = Now.ToString("dd/MM/yyyy")
                                        .Hora = Now.ToString("HH:mm:ss")
                                        .Referencia = aAlf(0).Text
                                        .Operario = vCodOper
                                        .FaseRechazo = strFasesRechazo.Manual  '"MA" 'MANUAL
                                        .MotivoRechazo = aAlf(1).Text
                                        .NumeroOF = vNOF
                                        .NSerie = "0000"
                                        .RefEscandallo = lsTablas(iEArt).Lector("RefEscandallo")
                                        .Cantidad = aNum(0).Value * lsTablas(iEArt).Lector("cantidad")
                                    End With

                                    If fnINSERT_Rechazo(vRegistroRechazo) = False Then
                                        sbGrabarAccionUsuario(Name, "Rechazo manual grabado.", vCodOper, "[Ref=" & aAlf(0).Text & "][Cantidad=" & aNum(0).Text & "]")
                                    End If
                                Loop
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                            End Try

                            lsTablas(iEArt).Lector_Cerrar()
                            '---------------------------------------------------------------------------------------------                        
                        Else 'SIN ESCANDALLO
                            With vRegistroRechazo
                                .Fecha = Now.ToString("dd/MM/yyyy")
                                .Hora = Now.ToString("HH:mm:ss")
                                .Referencia = aAlf(0).Text
                                .Operario = vCodOper
                                .FaseRechazo = strFasesRechazo.Manual ' "MA" 'MANUAL
                                .MotivoRechazo = aAlf(1).Text
                                .NumeroOF = vNOF
                                .NSerie = "0000"
                                .RefEscandallo = aAlf(0).Text
                                .Cantidad = aNum(0).Value
                            End With

                            If fnINSERT_Rechazo(vRegistroRechazo) = False Then
                                sbGrabarAccionUsuario(Name, "Rechazo manual grabado.", vCodOper, "[Ref=" & aAlf(0).Text & "][Cantidad=" & aNum(0).Text & "]")
                            End If
                        End If
                    End If
                    '=============================================================================================

                    Me.Close()



                Case 1 'Fin
                    Me.Close()
                    Exit Sub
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
            sbCerrarTablas(Me)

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

            sbMirarPermisosEspeciales() 'lopd

            aNum(0).NumDecimales = vDecimales.Unidades

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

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



    '========================================================================================================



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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

    End Sub

    Private Sub sbLeerEscandalloModelos()
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LOS DIFERENTES MODELOS DE ESCANDALLOS
        '========================================================================
        cmbModelos.Items.Clear()

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = fnSQLModelosEscandallo(aAlf(0).Text)
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    If cmbModelos.Items.Count = 0 Then cmbModelos.Items.Add("(Seleccionar)")
                    cmbModelos.Items.Add(lsTablas(iAux1).Lector("modelo"))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))
        '========================================================================



        '========================================================================
        'LEER EL ESCANDALLO DE FECHA MAS RECIENTE
        '========================================================================
        If cmbModelos.Items.Count > 0 Then
            cmbModelos.SelectedIndex = 0
        End If
        '========================================================================

    End Sub

#End Region


End Class