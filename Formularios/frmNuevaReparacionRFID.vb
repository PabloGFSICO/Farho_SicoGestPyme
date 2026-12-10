Public Class frmNuevaReparacionRFID
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    '---- control accesos ---------
    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Private vIndice As Short
    Dim vRegCli As DataRow
    Dim vTipoNSerie As String = ""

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
            Case 0 'recepcionado por
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesRecepcionadoPor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesRecepcionadoPor.Text = ""
                    End If
                Else
                    pnDesRecepcionadoPor.Text = ""
                End If



            Case 1 'transporte recepcion
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesTransporte.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iATr).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTransporte.Text = ""
                    End If
                Else
                    pnDesTransporte.Text = ""
                End If



            Case 3 'cliente
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                If aAlf(vIndice).Text <> StrDup(aAlf(vIndice).MaxLength, "9") Then
                    'sbActivarCamposCliente(False)
                    sbLeerCliente()
                    If IsNothing(vRegCli) = True Then
                        MsgBox("El cliente '" & aAlf(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                        aAlf(3).Text = ""
                        aAlf(3).Focus()
                        Exit Sub
                    End If


                    '---- Pedir datos -------------------------
                    If vRegCli("PedirDatosAlb") = "S" Or vRegCli("Plataforma") = True Then
                        sbActivarCamposCliente(True)
                        aAlf(5).Focus()
                    End If
                    '------------------------------------------
                Else 'cliente="99999" 
                    sbActivarCamposCliente(True)
                    aAlf(5).Focus()
                End If



            Case 8 'cp                    
                aAlf(10).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))



            Case 11 'nif
                If IsNothing(vRegCli) = False Then
                    If aAlf(vIndice).Text <> "" And vRegCli("pais") = "ES" Then
                        If fnVerificaNif(aAlf(vIndice).Text) = False Then
                            MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                            aAlf(11).Focus()
                            Exit Sub
                        End If
                    End If
                End If



            Case 13 'MOTIVO RECEPCION
                If aAlf(vIndice).Text.Trim <> "" Then
                    sbLeerMotivoRecepcion(aAlf(vIndice).Text.Trim)
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'recepcionado por
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'transporte
                    vIdxTablaBusca = iATr

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(2).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 3 'Cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        If aAlf(vIndice).Text = StrDup(aAlf(vIndice).MaxLength, "9") Then 'PASAR A NOMBRE COMERCIAL                            
                            sbActivarCamposCliente(True)
                            aAlf(5).Focus()
                        Else
                            sbActivarCamposCliente(False)
                            aAlf(13).Focus() 'referencia
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 13 'conceptos reparaciones
                    vIdxTablaBusca = iCRep
                    vFiltroBusca = "Recepcion='true'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = lsTablas(iCRep).Leer_Registro_Libre(lsTablas(iCRep).Tabla, "descripcion", "codigo='" & vTraspasa & "'")
                        vTraspasa = ""
                        aAlf(vIndice).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        If vIndice = 13 Then 'motivo recepcion
            If e.KeyCode = 13 Then 'grabar
                If aAlf(vIndice).Text.Trim <> "" Then
                    sbLeerMotivoRecepcion(aAlf(vIndice).Text.Trim)
                End If

                sbGrabar()
            End If
        End If

    End Sub

#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'GRabar
                    sbGrabar()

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

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            aFec(0).Text = Now.Date
            aHor(0).Text = Now.ToString("HH:mm")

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

    Private Sub sbActivarCamposCliente(pActivar As Boolean)

        Try
            For i As Short = 5 To 12
                aAlf(i).Texto_Enabled = pActivar
            Next
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerCliente()
        Dim vSQL As String = ""

        Try
            sbActivarCamposCliente(False)

            vSQL = "select * from " & lsTablas(iCli).Tabla_Parseada & " where codigo='" & aAlf(3).Text & "'"
            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(vSQL)

            If IsNothing(vRegCli) = False Then
                If vRegCli("PedirDatosAlb") <> "S" Then
                    aAlf(5).Text = vRegCli("NombreComercial")
                    aAlf(6).Text = vRegCli("RazonSocial")
                    aAlf(7).Text = vRegCli("Direccion")
                    aAlf(8).Text = vRegCli("CP")
                    aAlf(9).Text = vRegCli("Poblacion")
                    aAlf(10).Text = vRegCli("Provincia")
                    aAlf(11).Text = vRegCli("NIF")
                    aAlf(12).Text = vRegCli("telefono")
                    vEmailCliente = vRegCli("Email")
                Else
                    aAlf(5).Text = vRegCli("NombreComercial")
                End If
            Else 'no encontrado
                For i As Short = 5 To 12 : aAlf(i).Text = "" : Next i
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

    End Sub

    Private Sub sbGrabar()

        Try

            '================================================================================
            'COMPROBAR DATOS OBLIGATORIOS
            '================================================================================                    
            '---- FECHA --
            If IsDate(aFec(0).Text) = False Then aFec(0).Text = Now.Date
            '-------------

            If aAlf(0).Text = "" Then 'OPERARIO RECEPCION
                MsgBox("Introducir 'Recepcionado por'.", MsgBoxStyle.Exclamation)
                aAlf(0).Focus()
                Exit Sub
            End If

            If aAlf(1).Text = "" Then 'transporte recepcion
                MsgBox("Introducir 'Transporte'.", MsgBoxStyle.Exclamation)
                aAlf(1).Focus()
                Exit Sub
            End If

            If aAlf(3).Text = "" Then 'cliente
                MsgBox("Introducir 'Cliente'.", MsgBoxStyle.Exclamation)
                aAlf(3).Focus()
                Exit Sub
            End If

            If aAlf(13).Text = "" Then
                MsgBox("Introducir 'Motivo recepción'.", MsgBoxStyle.Exclamation)
                aAlf(13).Focus()
                Exit Sub
            End If
            '================================================================================



            If MsgBox("¿Grabar recepción pendiente para RFID?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                aAlf(13).Focus()
                Exit Sub
            End If



            sbGrabarReparacion()



        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerMotivoRecepcion(pCodigo As String)
        Dim vReg As DataRow

        Try
            '=================================================================================                
            'BUSCAR CONCEPTO
            '=================================================================================                
            '---- BUSCAR POR CODIGO --------------
            vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "Codigo='" & pCodigo & "' and Recepcion='true'")
            If IsNothing(vReg) = False Then
                aAlf(13).Text = vReg("descripcion")
                aAlf(13).Focus()
            Else
                '---- BUSCAR CONCEPTO POR COD.BARRAS ------------
                vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "CBarras='" & pCodigo & "' and Recepcion='true'")
                If IsNothing(vReg) = False Then
                    aAlf(13).Text = vReg("descripcion")
                    aAlf(13).Focus()
                End If
                '------------------------------------------------
            End If
            '=================================================================================                

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Sub



    Private Sub sbGrabarReparacion()

        '================================================================================
        'GRABAR REGISTRO DE REPARACION
        '================================================================================
        Try

            With vRegReparacion
                .Numero_Reparacion = Now.ToString("yyMMdd") & "-" & Now.ToString("HHmmssfff")
                .Estado = eEstadoReparaciones.PendienteRecepcion
                .FechaRecepcion = aFec(0).Text
                .HoraRecepcion = aHor(0).Text
                .Operario = aAlf(0).Text
                .FechaFin = 0
                .HoraFin = ""
                .TransporteRecepcion = aAlf(1).Text
                .TransporteEnvio = aAlf(1).Text
                .NExpedicion = aAlf(2).Text
                .NAlbaran = aAlf(4).Text
                .Referencia = ""
                .NSerie_anterior = ""
                .NSerie = ""
                .Cliente = aAlf(3).Text
                .NombreCli = aAlf(5).Text.Replace("'", "")
                .RazonCli = aAlf(6).Text.Replace("'", "")
                .DireccionCli = aAlf(7).Text.Replace("'", "")
                .CPCli = aAlf(8).Text
                .PoblacionCli = aAlf(9).Text.Replace("'", "")
                .ProvinciaCli = aAlf(10).Text.Replace("'", "")
                .NIFCli = aAlf(11).Text
                .TelefonoCli = aAlf(12).Text
                .MotivoRecepcion = aAlf(13).Text.Replace("'", "")
                .MotivoReparacion = ""
                .OperarioCierre = ""
                .Almacen = vConfig.AlmacenDef
                .DocAbono = ""
                .Observaciones = aMul(0).Text
            End With

            fnINSERT_Reparacion(vRegReparacion)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando registro reparacion] - " & ex.ToString)
        End Try
        '================================================================================

    End Sub

#End Region


End Class