Public Class frmTransformacionManual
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

        Try

            Select Case vIndice
                Case 0 'referencia                
                    Dim vReg As DataRow
                    Dim vSQL As String = "select Descripcion, Tipo FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia='" & aAlf(vIndice).Text & "'"

                    vReg = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = True Then
                        aAlf(vIndice).Text = ""
                        pnDesArticulo.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If

                    '---- comprobar que la referencia sea MP (Materia prima) ---------------
                    If vReg("TIPO") <> strTiposProductosConstantes.cMateriaPrima Then
                        MsgBox("Tipo de referencia no valida." & vbCrLf & vbCrLf & "La referencia para transformación debe ser de tipo:" & vbCrLf & vbCrLf & "'Materia Prima'.", MsgBoxStyle.Exclamation)
                        aAlf(vIndice).Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                    '-----------------------------------------------------------------------

                    pnDesArticulo.Text = vReg("descripcion")
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'referencia
                    vIdxTablaBusca = iArt
                    vFiltroBusca = "Tipo='" & strTiposProductosConstantes.cMateriaPrima & "'"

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
                    'DATOS OBLIGATORIOS
                    '================================================================================
                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir 'Referencia'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aNum(0).Value = 0 Then
                        MsgBox("Introducir 'Cantidad'.", MsgBoxStyle.Exclamation)
                        aNum(0).Focus()
                        Exit Sub
                    End If
                    '================================================================================



                    If MsgBox("¿Grabar registro para transformación?" & vbCrLf & vbCrLf & pnDesArticulo.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If



                    '=============================================================================================
                    'GRABAR REGISTRO PARA TRANSFORMACION
                    '=============================================================================================
                    Dim vNOF As String = "M" & Now.ToString("yyMMdd") & Now.ToString("HHmmss")

                    With vRegistroCabTransformados
                        .NumeroTrans = Now.ToString("yyyyMMdd") & Now.ToString("HHmmss") & vCodOper
                        .Fecha = Now.ToString("dd/MM/yyyy")
                        .Hora = Now.ToString("HH:mm:ss")
                        .Operario = vCodOper  'Operario
                        .Referencia = aAlf(0).Text
                        .Cantidad = aNum(0).Value
                        .NumeroOF = vNOF
                        .NSerie = "0000"
                        .FechaTransformacion = 0
                        .HoraTransformacion = ""
                        .OperarioTransformacion = ""
                        .Almacen = vConfig.AlmacenDef
                    End With

                    If fnINSERT_CabTransformacion(vRegistroCabTransformados) = True Then 'grabar pendiente de transformacion (este movimiento resta de stock como "Salida transformacion")
                        sbGrabarAccionUsuario(Name, "Registro para transformacion grabado manualmente", vCodOper, "[Referencia=" & aAlf(0).Text & "][Cantidad=" & aNum(0).Text & "]")
                    End If
                    '=============================================================================================

                    Me.Close()



                Case 1 'Fin
                    Me.Close()
                    Exit Sub
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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

#End Region


End Class