Public Class frmNuevaReparacion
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
    Dim vVarias As Boolean = False  'grabación de varias recepciones simultaneas (con pistola codigo de barras)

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



            Case 4 'referencia                
                sbLeerReferencia(aAlf(vIndice).Text)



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



            Case 14 'nº serie RFID
                If aAlf(vIndice).Text = "" Then Exit Sub

                If aAlf(4).Text = "" Then
                    '=================================================================================
                    'BUSCAR DATOS POR EL Nº SERIE INTRODUCIDO
                    '=================================================================================
                    Dim vRegNSerie As DataRow
                    Dim vTabla As String = ""
                    Dim vSQL As String = ""

                    If aAlf(vIndice).Text <> "" Then
                        Select Case (aAlf(vIndice).Text & "   ").Substring(0, 4)
                            Case strTipoTag.Emisor
                                vTabla = lsTablas(iEmi).Tabla_Parseada

                            Case strTipoTag.Carenado
                                vTabla = lsTablas(iCar).Tabla_Parseada

                            Case strTipoTag.PComercial
                                vTabla = lsTablas(iPCo).Tabla_Parseada
                        End Select

                        vSQL = "select referencia from " & vTabla & " where nserie='" & aAlf(vIndice).Text & "'"
                        vRegNSerie = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegNSerie) = True Then
                            MsgBox("El Nº de serie '" & aAlf(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                            aAlf(vIndice).Text = ""
                        Else
                            aAlf(4).Text = vRegNSerie("Referencia")
                            sbLeerReferencia(aAlf(4).Text)
                        End If

                        vRegNSerie = Nothing
                    End If
                    '=================================================================================
                Else
                    '=================================================================================
                    'VERIFICAR Nº SERIE CON LA REFERENCIA
                    '=================================================================================
                    'If aAlf(vIndice).FocoSiguiente <> aAlf(13).hWnd Then Exit Sub  'D1-197

                    vTraspasa = fnComprobarNSerie()
                    If vTraspasa <> "" Then
                        MsgBox(vTraspasa, MsgBoxStyle.Exclamation)
                        aAlf(vIndice).Text = ""
                        vTraspasa = ""
                        aAlf(vIndice ).Focus()
                        Exit Sub
                    End If
                    '=================================================================================
                End If



            Case 15 'MOTIVO RECEPCION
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
                            aAlf(4).Focus() 'referencia
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 4 'referencia
                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(14).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 5 'NOMBRE COMERCIAL (BUSCAR CLIENTES VARIOS)
                    vIdxTablaBusca = iClie99999

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        Dim vDataRow As DataRow
                        vDataRow = lsTablas(iClie99999).LeerRegistro_GetRow(lsTablas(iClie99999).Tabla, "Id='" & vTraspasa & "'")
                        If IsNothing(vDataRow) = False Then
                            aAlf(5).Text = vDataRow("Nombre").ToString.Trim
                            aAlf(6).Text = vDataRow("RazonSocial").ToString.Trim
                            aAlf(7).Text = vDataRow("Direccion").ToString.Trim
                            aAlf(8).Text = vDataRow("CP").ToString.Trim
                            aAlf(9).Text = vDataRow("Poblacion").ToString.Trim
                            aAlf(10).Text = vDataRow("Provincia").ToString.Trim
                            aAlf(11).Text = vDataRow("NIF").ToString.Trim
                            aAlf(12).Text = vDataRow("telefono").ToString.Trim
                            vTraspasa = ""
                            aAlf(vIndice + 1).Focus()
                        Else
                            aAlf(vIndice).Focus()
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 14 'generar Nº serie RFID
                    '=============================================================================
                    'COMPROBAR REFERENCIA
                    '=============================================================================
                    If aAlf(4).Text = "" Then
                        MsgBox("Falta 'Referencia'.", MsgBoxStyle.Exclamation)
                        aAlf(4).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Generar nuevo Nº de serie?" & vbCrLf & vbCrLf & "'" & pnDesReferencia.Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Exit Sub
                    End If

                    Select Case aAlf(4).Tag
                        Case strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros 'EMISOR
                            aAlf(vIndice).Text = fnCrearNSerieEmisor()

                        Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado 'CARENADO
                            aAlf(vIndice).Text = fnCrearNSerieCarenado()

                        Case strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros, strTiposProductosConstantes.cProductoIntermedioComer & "-" & strSubTiposProductosConstantes.cOtros 'PRODUCTO COMERCIAL
                            aAlf(vIndice).Text = fnCrearNSerieProductoComercial()
                    End Select
                    '=============================================================================



                Case 15 'conceptos reparaciones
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

        If vIndice = 15 Then 'motivo recepcion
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

            If vTraspasa = "S" Then
                aAlf(14).TabStop = False
                aAlf(13).TabStop = False
                vVarias = True 'recepcion de varias reparaciones simultaneas (con pistola lector de codigo de barras)
            End If
            vTraspasa = ""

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


#Region "Num"

    Private Sub Me_aNum_SicoText_OnLostFocusd(sender As Object, e As EventArgs) Handles Me.aNum_SicoText_OnLostFocus

        vIndice = aNum.Index(sender)

        Select Case vIndice
            Case 0 'cantidad
                If aNum(vIndice).Value > 1 Then
                    aAlf(14).Texto_Enabled = False
                Else
                    aAlf(14).Texto_Enabled = True
                End If
        End Select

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

    Private Function fnComprobarNSerie() As String
        Dim vTabla As String = ""
        'Dim vReg As DataRow

        fnComprobarNSerie = ""
        vTipoNSerie = ""



        ''=================================================================================
        ''Buscar la referencia 
        ''(Comprobar si el Nserie se corresponde con la referencia)
        ''=================================================================================
        'Try

        '    If aAlf(4).Text = "" Then 'no hay referencia seleccionada
        '        If aAlf(14).Text <> "" Then 'NSERIE
        '            Dim vSQLDescripcion As String = "isnull((select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=a.referencia),a.referencia + ' - <<REFERENCIA NO EXISTE>>') AS Descripcion"
        '            Dim vSQLTipo As String = fnSQLTipoSubTipoArticulo("a.referencia") & " AS TipoSubTipo"
        '            vSQL = "select referencia, " & vSQLDescripcion & "," & vSQLTipo & " FROM " & vTabla & " a where NSerie='" & aAlf(14).Text & "'"
        '            vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
        '            If IsNothing(vReg) = False Then
        '                aAlf(4).Text = vReg("referencia")
        '                pnDesReferencia.Text = vReg("descripcion")
        '                aAlf(4).Tag = vReg("TipoSubTipo")
        '            End If
        '        End If
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, "[Buscando referencia][vSQL=" & vSQL & "] - " & ex.ToString)
        'End Try
        ''=================================================================================



        '=================================================================================
        'OBTENER EL TIPO DE Nº DE SERIE INTRODUCIDO
        '=================================================================================
        Try

            If aAlf(14).Text <> "" Then 'NSERIE
                If aAlf(14).Text.Length < strTipoTag.Emisor.Length Then
                    fnComprobarNSerie = "Nº de Serie RFID no valido. (Demasiado corto)."
                    Exit Function
                End If

                If aAlf(14).Text.Substring(0, strTipoTag.Emisor.Length) = strTipoTag.Emisor Then
                    vTipoNSerie = strTipoTag.Emisor
                    vTabla = lsTablas(iEmi).Tabla_Parseada

                    If aAlf(14).Text.Length < 15 Then
                        fnComprobarNSerie = "Nº de Serie RFID no valido. (Demasiado corto)."
                        Exit Function
                    End If
                Else
                    If aAlf(14).Text.Substring(0, strTipoTag.Carenado.Length) = strTipoTag.Carenado Then
                        vTipoNSerie = strTipoTag.Carenado
                        vTabla = lsTablas(iCar).Tabla_Parseada

                        If aAlf(14).Text.Length < 15 Then
                            fnComprobarNSerie = "Nº de Serie RFID no valido. (Demasiado corto)."
                            Exit Function
                        End If
                    Else
                        If aAlf(14).Text.Substring(0, strTipoTag.PComercial.Length) = strTipoTag.PComercial Then
                            vTipoNSerie = strTipoTag.PComercial
                            vTabla = lsTablas(iPCo).Tabla_Parseada

                            If aAlf(14).Text.Length < 13 Then
                                fnComprobarNSerie = "Nº de Serie RFID no valido. (Demasiado corto)."
                                Exit Function
                            End If

                        Else 'nº de serie no valido
                            fnComprobarNSerie = "Nº de Serie RFID no valido."
                            Exit Function
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Verificando NSerie] - " & ex.ToString)
        End Try
        '=================================================================================



        '=================================================================================
        '---- comnprobar el Nserie con la referencia ----------
        '=================================================================================
        Dim vNSerieCorrecto As Boolean = False

        Select Case aAlf(4).Tag
            Case strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros 'EMISOR
                If vTipoNSerie = strTipoTag.Emisor Then vNSerieCorrecto = True

            Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado 'CARENADO
                If vTipoNSerie = strTipoTag.Carenado Then vNSerieCorrecto = True

            Case strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros, strTiposProductosConstantes.cProductoIntermedioComer & "-" & strSubTiposProductosConstantes.cOtros 'PRODUCTO COMERCIAL
                If vTipoNSerie = strTipoTag.PComercial Then vNSerieCorrecto = True

            Case Else
                If vTipoNSerie = "" Then vNSerieCorrecto = True
        End Select

        If vNSerieCorrecto = False Then
            If vTipoNSerie = "" Then
                fnComprobarNSerie = "Falta 'Nº serie RFID'."
            Else
                fnComprobarNSerie = "El Nº de serie RFID no se corresponde con el tipo de referencia introducida."
            End If

            Exit Function
        End If
        '=================================================================================

        fnComprobarNSerie = ""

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

            If aAlf(4).Text = "" Then
                MsgBox("Introducir 'Referencia'.", MsgBoxStyle.Exclamation)
                aAlf(4).Focus()
                Exit Sub
            End If


            If aAlf(15).Text = "" Then
                MsgBox("Introducir 'Motivo recepción'.", MsgBoxStyle.Exclamation)
                aAlf(15).Focus()
                Exit Sub
            End If

            If vVarias = False And aAlf(14).Texto_Enabled = True Then
                '---- COMPROBAR NSERIE --------                    
                vTraspasa = fnComprobarNSerie()
                If vTraspasa <> "" Then
                    MsgBox(vTraspasa, MsgBoxStyle.Exclamation)
                    vTraspasa = ""
                    aAlf(14).Focus()
                    Exit Sub
                End If
                '------------------------------
            End If
            '================================================================================



            If vVarias = False Then
                If MsgBox("¿Grabar recepción para reparación?" & vbCrLf & vbCrLf & aAlf(4).Text & vbCrLf & pnDesReferencia.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                    aAlf(4).Focus()
                    Exit Sub
                End If
            End If




            For n As Short = 1 To aNum(0).Value 'cantidad
                sbGrabarReparacion()
            Next



            If vVarias = False Then
                If aAlf(14).Text <> "" Then sbImprimirRFID()
                Me.Close()
            Else
                aAlf(4).Text = ""
                aAlf(4).Tag = ""
                pnDesReferencia.Text = ""
                aAlf(14).Text = ""
                aAlf(15).Text = ""
                aAlf(4).Focus()
            End If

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
                aAlf(15).Text = vReg("descripcion")
                aAlf(15).Focus()
            Else
                '---- BUSCAR CONCEPTO POR COD.BARRAS ------------
                vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "CBarras='" & pCodigo & "' and Recepcion='true'")
                If IsNothing(vReg) = False Then
                    aAlf(15).Text = vReg("descripcion")
                    aAlf(15).Focus()
                End If
                '------------------------------------------------
            End If
            '=================================================================================                

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Sub

    Private Sub sbImprimirRFID()

        If MsgBox("¿Imprimir etiqueta RFID?" & vbCrLf & vbCrLf & "'" & pnDesReferencia.Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
            Exit Sub
        End If


        Try

            '===================================================================================================
            'SELECCIONAR IMPRESORA RFID
            '===================================================================================================
            Dim vTipoImpresora As String = ""
            vTipoImpresora = fnSeleccionarImpresoraRFID()
            If vTipoImpresora = "" Then Exit Sub
            '===================================================================================================



            '=====================================================================
            'CREAR FICHERO ".ZPL"
            '=====================================================================
            Select Case vTipoNSerie
                Case strTipoTag.Emisor 'FRHE.ZPL
                    Try
                        '---- Leer datos de la referencia -----------------
                        Dim vRegArt As DataRow
                        vSQL = "select vatios,voltaje,codBarras from " & lsTablas(iArt).Tabla_Parseada & " Where referencia='" & aAlf(4).Text & "'"
                        vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegArt) = True Then
                            MsgBox("Referencia '" & aAlf(4).Text & "' no existe.", MsgBoxStyle.Exclamation)
                            aAlf(4).Focus()
                            Exit Sub
                        End If
                        '--------------------------------------------------

                        If fnCrearEmisorZPL(aAlf(4).Text, pnDesReferencia.Text, aAlf(14).Text, vRegArt("vatios"), vRegArt("voltaje"), vRegArt("CodBarras"), vTipoImpresora, False) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                            Exit Sub
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                    End Try



                Case strTipoTag.Carenado
                    Try

                        If fnCrearCarenadoZPL(aAlf(4).Text, pnDesReferencia.Text, aAlf(14).Text, vTipoImpresora, False) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                            Exit Sub
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                    End Try



                Case strTipoTag.PComercial
                    Try

                        If fnCrearPComercialZPL(False, aAlf(4).Text, pnDesReferencia.Text, aAlf(14).Text, vTipoImpresora) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                            Exit Sub
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                    End Try
            End Select
            '=====================================================================

            sbImprimirEtiquetaRFID(vTipoImpresora)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try


    End Sub


    Private Sub sbLeerReferencia(pReferencia As String)

        Dim vReg As DataRow

        Try

            vReg = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & pReferencia & "'")
            If IsNothing(vReg) = False Then
                pnDesReferencia.Text = vReg("descripcion")
                aAlf(4).Tag = vReg("Tipo") & "-" & vReg("SubTipo")
            Else
                '---- Buscar por Cod.BArras ------------------
                If pReferencia <> "" Then
                    vReg = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "CodBarras='" & pReferencia & "'")
                    If IsNothing(vReg) = False Then
                        aAlf(4).Text = vReg("referencia")
                        pnDesReferencia.Text = vReg("descripcion")
                        aAlf(4).Tag = vReg("Tipo") & "-" & vReg("SubTipo")
                        aAlf(15).Focus()
                    Else
                        aAlf(4).Text = ""
                        pnDesReferencia.Text = ""
                        aAlf(4).Tag = ""
                    End If
                End If
                '---------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[pReferencia=" & pReferencia & "] - " & ex.ToString)
        End Try

        vReg = Nothing

    End Sub


    Private Sub sbGrabarReparacion()

        '================================================================================
        'GRABAR REGISTRO DE REPARACION
        '================================================================================
        Try

            With vRegReparacion
                Threading.Thread.Sleep(100) 'para no grabar reparaciones con el mismo numero
                .Numero_Reparacion = Now.ToString("yyMMdd") & "-" & Now.ToString("HHmmssfff")
                .Estado = eEstadoReparaciones.EnCurso
                .FechaRecepcion = aFec(0).Text
                .HoraRecepcion = aHor(0).Text
                .Operario = aAlf(0).Text
                .FechaFin = 0
                .HoraFin = ""
                .TransporteRecepcion = aAlf(1).Text
                .TransporteEnvio = aAlf(1).Text
                .NExpedicion = aAlf(2).Text
                .NAlbaran = aAlf(16).Text
                .Referencia = aAlf(4).Text
                .NSerie_anterior = aAlf(13).Text
                .NSerie = aAlf(14).Text
                .Cliente = aAlf(3).Text
                .NombreCli = aAlf(5).Text.Replace("'", "")
                .RazonCli = aAlf(6).Text.Replace("'", "")
                .DireccionCli = aAlf(7).Text.Replace("'", "")
                .CPCli = aAlf(8).Text
                .PoblacionCli = aAlf(9).Text.Replace("'", "")
                .ProvinciaCli = aAlf(10).Text.Replace("'", "")
                .NIFCli = aAlf(11).Text
                .TelefonoCli = aAlf(12).Text
                .MotivoRecepcion = aAlf(15).Text.Replace("'", "")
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



        '=========================================================================================
        'GRABAR NSERIE EMISOR / CARENADO / P.COMERCIAL EN MAESTROS
        '=========================================================================================                    
        Select Case vTipoNSerie
            Case strTipoTag.Emisor
                '---- [EMISOR] ---------------------
                Try

                    If fnExisteNSerie(lsTablas(iEmi).Tabla_Parseada, aAlf(14).Text) = False Then
                        Dim vNSerieEmisor As String = fnGrabarEmisor(aAlf(4).Text, "ALTA DESDE REPARACIONES", "", "", "", "", "", aAlf(14).Text)
                        If vNSerieEmisor = "" Then
                            MsgBox("Error al grabar Emisor.", MsgBoxStyle.Exclamation)
                            Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                        End If
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando Emisor][NSerie=" & aAlf(14).Text & " - " & ex.ToString)
                End Try
                            '------------------------------------                            

            Case strTipoTag.Carenado
                '---- [CARENADO] ----
                Try

                    If fnExisteNSerie(lsTablas(iCar).Tabla_Parseada, aAlf(14).Text) = False Then
                        Dim vNSerie As String = ""
                        vNSerie = fnGrabarCarenado(vCodOper, aAlf(4).Text, "ALTA DESDE REPARACIONES", aAlf(14).Text)
                        If vNSerie = "" Then
                            sbGrabarSicoLog(Name, "Error al grabar carenado.", "[Referencia=" & aAlf(4).Text & "][NSerie=" & aAlf(14).Text & "]")
                            MsgBox("Error al grabar Carenado.", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando Carenado][NSerie=" & aAlf(14).Text & " - " & ex.ToString)
                End Try
                           '-----------------------

            Case strTipoTag.PComercial
                '---- [P.COMERCIAL] ----
                Try
                    If fnExisteNSerie(lsTablas(iPCo).Tabla, aAlf(14).Text) = False Then
                        If fnGrabar_PComercial(aAlf(4).Text, aAlf(14).Text, "REPARACIONES", "00001", 0) = False Then
                            MsgBox("Error al grabar P.Comercial.", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando P.Comercial][NSerie=" & aAlf(14).Text & " - " & ex.ToString)
                End Try
                '-----------------------
        End Select
        '=========================================================================================


    End Sub

#End Region


End Class