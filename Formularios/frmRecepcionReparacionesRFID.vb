Public Class frmRecepcionReparacionesRFID

#Region "Definiciones"
    '---- control accesos ---------
    Dim peF2Cli As ePermisosEspeciales
    '------------------------------

    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCSel As Short = 0 'Columna check
    Dim vCTipo As Short = 1 'Tipo producto (FRHE / FRHC / FRHO)
    Dim vCNSerie As Short = 2 'nº serie
    Dim vCRef As Short = 3 'referencia
    Dim vCNomCli As Short = 4 'Nombre cliente
    Dim vCMot As Short = 5 'Motivo
    Dim vCTra As Short = 6 'Transporte
    Dim vCExp As Short = 7 'Nº expedicion    
    Dim vCCodCli As Short = 8 'Cod. Cliente (Oculta)
    Dim vCRazonCli As Short = 9 'Razon Cliente (Oculta)
    Dim vCDirCli As Short = 10 'Direccion Cliente (Oculta)
    Dim vCCPCli As Short = 11 'CP Cliente (Oculta)
    Dim vCPobCli As Short = 12 'Poblacion Cliente (Oculta)
    Dim vCProCli As Short = 13 'Provincia Cliente (Oculta)
    Dim vCNIFCli As Short = 14 'NIF Cliente (Oculta)
    Dim vCTelCli As Short = 15 'Telefono Cliente (Oculta)    
    Dim vCCodTra As Short = 16 'Cod.Transporte
    '================================================    

    Dim vSeleccionados As Short = 0
    Dim vLineaGrid As Short = 0

    Private Structure strDatosCliente
        Dim Codigo As String
        Dim Nombre As String
        Dim Razon As String
        Dim Direccion As String
        Dim CP As String
        Dim Poblacion As String
        Dim Provincia As String
        Dim NIF As String
        Dim Telefono As String
    End Structure

    Private Structure strDocumento
        Dim Año As String
        Dim Tipo As String
        Dim Serie As String
        Dim Numero As String
    End Structure

    Dim vRegCli As DataRow

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'agencia transporte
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



            Case 1 'MOTIVO RECEPCION
                'If aAlf(vIndice).Text.Trim <> "" Then
                '    sbLeerMotivoRecepcion(aAlf(vIndice).Text.Trim)
                'End If



            Case 2 'cliente
                'If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                'aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                'If aAlf(vIndice).Text <> StrDup(aAlf(vIndice).MaxLength, "9") Then
                '    'sbActivarCamposCliente(False)
                '    sbLeerCliente()
                '    If IsNothing(vRegCli) = True Then
                '        MsgBox("El cliente '" & aAlf(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                '        aAlf(2).Text = ""
                '        aAlf(2).Focus()
                '        Exit Sub
                '    End If


                '    '---- Pedir datos -------------------------
                '    If vRegCli("PedirDatosAlb") = "S" Or vRegCli("Plataforma") = True Then
                '        sbActivarCamposCliente(True)
                '        aAlf(3).Focus()
                '    End If
                '    '------------------------------------------
                'Else 'cliente="99999" 
                '    sbActivarCamposCliente(True)
                '    aAlf(3).Focus()
                'End If



            Case 6 'cp                    
                aAlf(8).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))



            Case 9 'nif
                If IsNothing(vRegCli) = False Then
                    If aAlf(vIndice).Text <> "" And vRegCli("pais") = "ES" Then
                        If fnVerificaNif(aAlf(vIndice).Text) = False Then
                            MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                            aAlf(11).Focus()
                            Exit Sub
                        End If
                    End If
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'transporte
                    vIdxTablaBusca = iATr

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        pnDesTransporte.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & vTraspasa & "'")
                        vTraspasa = ""
                        aAlf(vIndice).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'motivo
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



                Case 2 'Cliente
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



                Case 3 'NOMBRE COMERCIAL (BUSCAR CLIENTES VARIOS)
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
                            aAlf(3).Text = vDataRow("Nombre").ToString.Trim
                            aAlf(4).Text = vDataRow("RazonSocial").ToString.Trim
                            aAlf(5).Text = vDataRow("Direccion").ToString.Trim
                            aAlf(6).Text = vDataRow("CP").ToString.Trim
                            aAlf(7).Text = vDataRow("Poblacion").ToString.Trim
                            aAlf(8).Text = vDataRow("Provincia").ToString.Trim
                            aAlf(9).Text = vDataRow("NIF").ToString.Trim
                            aAlf(10).Text = vDataRow("telefono").ToString.Trim
                            vTraspasa = ""
                            aAlf(vIndice + 1).Focus()
                        Else
                            aAlf(vIndice).Focus()
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'marcar todos
                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "1")
                    Next f

                    Grid.Focus()



                Case 1 'desmarcar todos                    
                    For f As Short = 1 To Grid.Rows - 1
                        sbClickSeleccionar(f, "0")
                    Next f

                    Grid.Focus()



                Case 2 'grabar seleccionados
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Grabar reparaciones seleccionadas?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Grid.Focus()
                        Exit Sub
                    End If

                    sbGrabarSeleccionados()

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)

                    sbLeerNSeries()



                Case 3 'salir
                    Close()



                Case 4 'modificar CLIENTE
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    aAlf(2).Text = ""
                    aAlf(3).Text = ""
                    aAlf(4).Text = ""
                    aAlf(5).Text = ""
                    aAlf(6).Text = ""
                    aAlf(7).Text = ""
                    aAlf(8).Text = ""
                    aAlf(9).Text = ""
                    aAlf(10).Text = ""

                    TabDatosCliente.Visible = True
                    TabDatosTransporte.Visible = False
                    TabMotivo.Visible = False
                    pnModificarDatos.Top = (Me.Height / 2) - (pnModificarDatos.Height / 2)
                    pnModificarDatos.Left = (Me.Width / 2) - (pnModificarDatos.Width / 2)

                    aAlf(2).Focus()



                Case 5 'modificar datos Transporte
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    aAlf(0).Text = ""
                    pnDesTransporte.Text = ""

                    TabDatosCliente.Visible = False
                    TabDatosTransporte.Visible = True
                    TabMotivo.Visible = False
                    pnModificarDatos.Top = (Me.Height / 2) - (pnModificarDatos.Height / 2)
                    pnModificarDatos.Left = (Me.Width / 2) - (pnModificarDatos.Width / 2)

                    aAlf(0).Focus()



                Case 6 'modificar motivo
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    aAlf(1).Text = ""

                    TabDatosCliente.Visible = False
                    TabDatosTransporte.Visible = False
                    TabMotivo.Visible = True
                    pnModificarDatos.Top = (Me.Height / 2) - (pnModificarDatos.Height / 2)
                    pnModificarDatos.Left = (Me.Width / 2) - (pnModificarDatos.Width / 2)

                    aAlf(1).Focus()



                Case 7 'eliminar seleccionados
                    If vSeleccionados = 0 Then
                        MsgBox("No hay ningun registro seleccionado.", MsgBoxStyle.Information)
                        Grid.Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Eliminar registros seleccionados?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Grid.Focus()
                        Exit Sub
                    End If

                    '==========================================================================================
                    'ELIMINAR REGISTROS SELECCIONADOS
                    '==========================================================================================            
                    Dim vFiltroSeleccionados As String = fnFiltroSeleccion()
                    Dim vSQL As String = ""

                    If vFiltroSeleccionados = "" Then Exit Sub

                    vSQL = "DELETE FROM " & lsTablas(iNSerRep).Tabla_Parseada & " WHERE " & vFiltroSeleccionados

                    Try
                        If lsTablas(iNSerRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                            sbERRORES(lsTablas(iNSerRep), Name, "[vSQL=" & vSQL & "]")
                        Else
                            sbGrabarAccionUsuario(Name, "Registros eliminados en " & lsTablas(iNSerRep).Tabla_Parseada, vCodOper, "[Seleccionados=" & vFiltroSeleccionados & "]")
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, "[Eliminar NSeries para recepcionar Reparaciones.]", "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try
                    '==========================================================================================            

                    sbLeerNSeries()

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)



                Case 8 'GRabar (Modificar datos)
                    Dim vMensaje As String = vSeleccionados & " registros seleccionados." & vbCrLf & vbCrLf

                    '=================================================================================
                    'ACTUALIZAR DATOS CLIENTE
                    '=================================================================================
                    If TabDatosCliente.Visible = True Then
                        If aAlf(2).Text = "" Then
                            MsgBox("Seleccionar 'Cliente'.", MsgBoxStyle.Exclamation)
                            aAlf(2).Focus()
                            Exit Sub
                        End If

                        vMensaje = vMensaje & "¿Modificar datos de cliente?"
                        If MsgBox(vMensaje, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            aAlf(2).Focus()
                            Exit Sub
                        End If

                        For f As Short = 1 To Grid.Rows - 1
                            If CGrid.Text(f, vCSel) = "1" Then 'SELECCIONADO
                                Grid(f, vCNomCli) = aAlf(3).Text
                                Grid(f, vCCodCli) = aAlf(2).Text
                                Grid(f, vCRazonCli) = aAlf(4).Text
                                Grid(f, vCDirCli) = aAlf(5).Text
                                Grid(f, vCCPCli) = aAlf(6).Text
                                Grid(f, vCPobCli) = aAlf(7).Text
                                Grid(f, vCProCli) = aAlf(8).Text
                                Grid(f, vCNIFCli) = aAlf(9).Text
                                Grid(f, vCTelCli) = aAlf(10).Text
                            End If
                        Next f

                        pnModificarDatos.Left = pnModificarDatos.Width * -1
                        Grid.Focus()

                        Exit Sub
                    End If
                    '=================================================================================



                    '=================================================================================
                    'ACTUALIZAR DATOS TRANSPORTE
                    '=================================================================================
                    If TabDatosTransporte.Visible = True Then
                        If aAlf(0).Text = "" Then
                            MsgBox("Seleccionar 'Transporte'.", MsgBoxStyle.Exclamation)
                            aAlf(0).Focus()
                            Exit Sub
                        End If

                        vMensaje = vMensaje & "¿Modificar datos de transporte?"
                        If MsgBox(vMensaje, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            aAlf(0).Focus()
                            Exit Sub
                        End If

                        For f As Short = 1 To Grid.Rows - 1
                            If CGrid.Text(f, vCSel) = "1" Then 'SELECCIONADO
                                Grid(f, vCTra) = pnDesTransporte.Text
                                Grid(f, vCCodTra) = aAlf(0).Text
                                Grid(f, vCExp) = aAlf(11).Text
                            End If
                        Next f

                        pnModificarDatos.Left = pnModificarDatos.Width * -1
                        Grid.Focus()

                        Exit Sub
                    End If
                    '=================================================================================



                    '=================================================================================
                    'ACTUALIZAR MOTIVO
                    '=================================================================================
                    If TabMotivo.Visible = True Then
                        If aAlf(1).Text.Trim = "" Then
                            MsgBox("Seleccionar 'Motivo'.", MsgBoxStyle.Exclamation)
                            aAlf(1).Focus()
                            Exit Sub
                        End If

                        vMensaje = vMensaje & "¿Modificar motivo?"
                        If MsgBox(vMensaje, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            aAlf(1).Focus()
                            Exit Sub
                        End If

                        For f As Short = 1 To Grid.Rows - 1
                            If CGrid.Text(f, vCSel) = "1" Then 'SELECCIONADO
                                Grid(f, vCMot) = aAlf(1).Text
                            End If
                        Next f

                        pnModificarDatos.Left = pnModificarDatos.Width * -1
                        Grid.Focus()

                        Exit Sub
                    End If
                    '=================================================================================



                Case 9 'Cancelar (Modificar datos)
                    pnModificarDatos.Left = pnModificarDatos.Width * -1
                    Grid.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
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

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            '            Me.Height = Me.Parent.ClientSize.Height
            '           Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2

            Me.Top = 0
            Me.Left = 0
            'Me.Height = Me.Parent.ClientSize.Height
            'Me.Width = Me.Parent.ClientSize.Width

            'con esto obtendrias la resolucion
            Dim s As Screen
            s = Screen.PrimaryScreen
            Me.Height = s.Bounds.Height
            Me.Width = s.Bounds.Width
            '-----------------------------------------------------------            

            '---- Panel modificar datos -------------------------
            FocoCli.Left = FocoCli.Width * -1
            FocoMot.Left = FocoMot.Width * -1

            pnModificarDatos.Height = 250
            pnModificarDatos.Left = pnModificarDatos.Width * -1
            '----------------------------------------------------

            sbMirarPermisosEspeciales() 'lopd            

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
                Exit Sub
            End If

            sbLeerNSeries()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Try

            If Grid.Rows = 1 Then Exit Sub

            If Grid.Col = vCSel Then
                sbClickSeleccionar(Grid.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Grid_KeyDown(sender As Object, e As KeyEventArgs) Handles Grid.KeyDown

        If Grid.Row <= 0 Then Exit Sub

        If Grid(Grid.Row, vCSel) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickSeleccionar(Grid.Row)
        End If

    End Sub

#End Region



    '==================================================================================================================



#Region "Funciones"

    Private Function fnBuscaCliente(pNSerie As String) As strDatosCliente
        'BUSCAR EL NSERIE PARA OBTENER LOS DATOS DEL CLIENTE
        '   1.- Buscar en REPARACIONES
        '   2.- Buscar en maestro (EMISORES/CARENADOS/P.COMERCIALES) ---> se obtienen los datos del cliente del documento de venta

        Dim vReg As DataRow
        Dim vSQL As String = ""
        Dim tAuxLocal As New SicoBBDD.BBDD.SQLServerBloqueos

        With fnBuscaCliente
            .Codigo = ""
            .Nombre = ""
            .Razon = ""
            .Direccion = ""
            .CP = ""
            .Poblacion = ""
            .Provincia = ""
            .NIF = ""
            .Telefono = ""
        End With



        '========================================================================================
        'BUSCAR EL DOCUMENTO DE VENTA 
        '========================================================================================        
        Dim vTabla As String = lsTablas(iEmi).Tabla_Parseada
        Dim vNDocumento As String = ""

        Try

            Select Case (pNSerie & "0000").Substring(0, 4)
                Case strTipoTag.Carenado
                    vTabla = lsTablas(iCar).Tabla_Parseada

                Case strTipoTag.Emisor
                    vTabla = lsTablas(iEmi).Tabla_Parseada

                Case strTipoTag.PComercial
                    vTabla = lsTablas(iPCo).Tabla_Parseada
            End Select

            vSQL = "select NDocumento from " & vTabla & " where nserie='" & pNSerie & "'"
            vReg = tAuxLocal.LeerRegistro_GetRow(vSQL)

            If IsNothing(vReg) = True Then
                fnCierraTablaAux(tAuxLocal)
                vReg = Nothing
                'Exit Function
                vNDocumento = ""
            Else
                vNDocumento = vReg("NDocumento")
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Buscando NDocumento][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnCierraTablaAux(tAuxLocal)
        '========================================================================================



        '========================================================================================
        'BUSCAR CABECERA DEL DOCUMENTO
        '========================================================================================
        Try

            If vNDocumento <> "" Then

                Dim vDocumento As strDocumento
                Dim vFiltro As String = ""

                '---- Descomposicion del NDocumento -----------
                With vDocumento
                    .Año = vNDocumento.Substring(0, 4)
                    .Tipo = vNDocumento.Substring(4, 1)
                    .Serie = vNDocumento.Substring(5, 3)
                    .Numero = vNDocumento.Substring(8)
                End With
                '----------------------------------------------

                '---- Diferenciar la busqueda según albaran/factura -------------------------------------------------------------------
                '(las facturas se buscan por campos de facturacion)
                If vDocumento.Tipo = "A" Or vDocumento.Tipo = "B" Or vDocumento.Tipo = "C" Or vDocumento.Tipo = "S" Then 'albaranes
                    vFiltro = "TipoDoc='" & vDocumento.Tipo & "' and serie='" & vDocumento.Serie & "' and numero='" & vDocumento.Numero & "'"
                Else 'facturas
                    If vDocumento.Tipo = "D" Then
                        vFiltro = "TipoDoc='A'"
                    Else
                        If vDocumento.Tipo = "F" Or vDocumento.Tipo = "E" Then
                            vFiltro = "Factura='F'"
                        Else
                            vFiltro = "Factura='" & vDocumento.Tipo & "'"
                        End If
                    End If

                    vFiltro = vFiltro & " and serieFac='" & vDocumento.Serie & "' and NFactura='" & SDbl(vDocumento.Numero) & "'"
                End If
                '-----------------------------------------------------------------------------------------------------------------------

                For a As Short = Now.Year To vDocumento.Año - 1 Step -1
                    Dim vTablaBusca As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"
                    If fnExisteTabla(vTablaBusca) = True Then
                        fnAbreTablaAuxLocal(tAuxLocal, Icab, a)
                        vSQL = "SELECT top 1 cliente,Nombre,razonSocial,direccion,cp,poblacion,provincia,nif,telefono FROM " & vTablaBusca & " WHERE " & vFiltro

                        '---- SI NO SE ENCUENTRA SE BUSCA HASTA QUE UN AÑO ANTERIOR (HASTA  LLEGAR A AÑO DOCUMENTO -1) --------------------------
                        '(Puede ser que se pasara el albaran sin facturar al año siguiente)
                        vReg = tAuxLocal.LeerRegistro_GetRow(vSQL)
                        If IsNothing(vReg) = False Then
                            With fnBuscaCliente
                                .Codigo = vReg("cliente")
                                .Nombre = vReg("Nombre")
                                .Razon = vReg("RazonSocial")
                                .Direccion = vReg("Direccion")
                                .CP = vReg("CP")
                                .Poblacion = vReg("Poblacion")
                                .Provincia = vReg("Provincia")
                                .NIF = vReg("NIF")
                                .Telefono = vReg("Telefono")
                            End With

                            Exit For '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                        End If
                        '---------------------------------------------------------------------------------------------------------
                    End If
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Buscando Cabecera Documento][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        If fnBuscaCliente.Codigo <> "" Then
            fnCierraTablaAux(tAuxLocal)
            vReg = Nothing
            Exit Function
        End If


        '========================================================================================
        'BUSCAR EN REPARACIONES
        '========================================================================================
        fnAbreTablaAuxLocal(tAuxLocal, iRep)

        Try
            vSQL = "select top 1 Cliente,NombreCli,RazonCli,DireccionCli,CPCli,PoblacionCli,ProvinciaCli,NIFCli,TelefonoCli from " & lsTablas(iRep).Tabla_Parseada & " where nserie='" & pNSerie & "' order by FechaFin desc"
            vReg = tAuxLocal.LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                With fnBuscaCliente
                    .Codigo = vReg("cliente")
                    .Nombre = vReg("NombreCli")
                    .Razon = vReg("RazonCli")
                    .Direccion = vReg("DireccionCli")
                    .CP = vReg("CPCli")
                    .Poblacion = vReg("PoblacionCli")
                    .Provincia = vReg("ProvinciaCli")
                    .NIF = vReg("NIFCli")
                    .Telefono = vReg("TelefonoCli")
                End With
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Buscando cliente en reparaciones][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try


        fnCierraTablaAux(tAuxLocal)

        tAuxLocal = Nothing
        vReg = Nothing
        '========================================================================================

    End Function

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnFiltroSeleccion() As String
        Dim vFiltroSeleccionados As String = ""

        fnFiltroSeleccion = ""

        Try

            For f As Short = 1 To Grid.Rows - 1
                If CGrid.Text(f, vCSel) = "1" Then 'TAG SELECCIONADO
                    If vFiltroSeleccionados <> "" Then vFiltroSeleccionados = vFiltroSeleccionados & " or "
                    vFiltroSeleccionados = vFiltroSeleccionados & "NSerie='" & CGrid.Text(f, vCNSerie) & "'"
                End If
            Next f

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        fnFiltroSeleccion = vFiltroSeleccionados

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbActivarCamposCliente(pActivar As Boolean)

        Try
            For i As Short = 3 To 10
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

            vSQL = "select * from " & lsTablas(iCli).Tabla_Parseada & " where codigo='" & aAlf(2).Text & "'"
            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(vSQL)

            If IsNothing(vRegCli) = False Then
                If vRegCli("PedirDatosAlb") <> "S" Then
                    aAlf(3).Text = vRegCli("NombreComercial")
                    aAlf(4).Text = vRegCli("RazonSocial")
                    aAlf(5).Text = vRegCli("Direccion")
                    aAlf(6).Text = vRegCli("CP")
                    aAlf(7).Text = vRegCli("Poblacion")
                    aAlf(8).Text = vRegCli("Provincia")
                    aAlf(9).Text = vRegCli("NIF")
                    aAlf(10).Text = vRegCli("telefono")
                    vEmailCliente = vRegCli("Email")
                Else
                    aAlf(3).Text = vRegCli("NombreComercial")
                End If
            Else 'no encontrado
                For i As Short = 3 To 10 : aAlf(i).Text = "" : Next i
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    'DEVUELVE 'TRUE' SI FINALIZO EL PROCESO
    Private Sub sbGrabarSeleccionados()
        'Dim vFiltroSeleccionados As String = ""
        'Dim vSQL As String = ""

        sbMostrarMensaje(eTipoMensaje.Info, True, "Grabando recepciones...")

        Try

            For f As Short = 1 To Grid.Rows - 1
                If CGrid.Text(f, vCSel) = "1" Then 'TAG SELECCIONADO

                    With vRegReparacion
                        Threading.Thread.Sleep(100) 'para no grabar reparaciones con el mismo numero
                        .Numero_Reparacion = Now.ToString("yyMMdd") & "-" & Now.ToString("HHmmssfff")
                        .Estado = eEstadoReparaciones.EnCurso
                        .FechaRecepcion = Now.ToString("dd/MM/yyyy")
                        .HoraRecepcion = Now.ToString("HH:mm")
                        .Operario = vCodOper
                        .FechaFin = 0
                        .HoraFin = ""
                        .TransporteRecepcion = CGrid.Text(f, vCCodTra)
                        .TransporteEnvio = CGrid.Text(f, vCCodTra)
                        .NExpedicion = CGrid.Text(f, vCExp)
                        .NAlbaran = ""
                        .Referencia = CGrid.Text(f, vCRef)
                        .NSerie_anterior = ""
                        .NSerie = CGrid.Text(f, vCNSerie)
                        .Cliente = CGrid.Text(f, vCCodCli)
                        .NombreCli = CGrid.Text(f, vCNomCli)
                        .RazonCli = CGrid.Text(f, vCRazonCli)
                        .DireccionCli = CGrid.Text(f, vCDirCli)
                        .CPCli = CGrid.Text(f, vCCPCli)
                        .PoblacionCli = CGrid.Text(f, vCPobCli)
                        .ProvinciaCli = CGrid.Text(f, vCProCli)
                        .NIFCli = CGrid.Text(f, vCNIFCli)
                        .TelefonoCli = CGrid.Text(f, vCTelCli)
                        .MotivoRecepcion = CGrid.Text(f, vCMot)
                        .MotivoReparacion = ""
                        .OperarioCierre = ""
                        .Almacen = vConfig.AlmacenDef
                        .DocAbono = ""
                        .Observaciones = ""
                    End With

                    If fnINSERT_Reparacion(vRegReparacion) = True Then
                        'eliminar registro
                        vSQL = "DELETE FROM " & lsTablas(iNSerRep).Tabla_Parseada & " where nserie='" & CGrid.Text(f, vCNSerie) & "'"
                        If lsTablas(0).Ejecuta_SQL_Conexion(vSQL) = False Then
                            sbERRORES(lsTablas(0), Name, "[vSQL=" & vSQL & "]")
                        End If
                    End If
                End If
            Next f

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)

    End Sub

    Private Sub sbClickSeleccionar(pFila As Short, Optional pPonerValor As String = "")

        Try

            If CGrid.Text(pFila, vCSel) = "1" Then
                If pPonerValor = "" Or pPonerValor = "0" Then
                    CGrid.Text(pFila, vCSel) = "0"
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = imageList1.Images(0)
                    vSeleccionados = vSeleccionados - 1
                End If
            Else
                If pPonerValor = "" Or pPonerValor = "1" Then
                    CGrid.Text(pFila, vCSel) = "1"
                    Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = imageList1.Images(1)
                    vSeleccionados = vSeleccionados + 1
                End If
            End If

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try

            sbInicializacionGrid(CGrid)

            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                 0    1     2          3              4                 5                  6               7            8*            9*             10*           11*             12*               13*            14*           15*            16*            
            CGrid.Titulos = "Sel|Tipo|Nº Serie|Referencia|Nombre Cliente|Motivo de Recepción|Transporte Recepción|Nº Expedición|Cod.Cliente|Razon Cliente|Direccion cliente|CP Cliente|Poblacion cliente|Provincia cliente|NIF cliente|Telefono cliente|Cod.Transporte"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7
            CGrid.NumCar = "001012015020040030025020"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5 6 7
            CGrid.Decimales = "0000000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234567
            CGrid.Alinear = "22000000"
            CGrid.AlinearCab = "22000000"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234567
            CGrid.TipoCampo = "CAAAAAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 17
            CGrid.ColInvisible = 9

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
            'Grid.ScrollBars = ScrollBars.Vertical
            Grid.ScrollBars = ScrollBars.Both

            CGrid.ListaDeImagenes(vCSel, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.ScrollBars = ScrollBars.Vertical

            Grid.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerNSeries()

        Dim vCargar As Boolean = False 'indica si se carga el registro (los carenados asociados a emisores no se cargan)
        Dim vDesTipo As String = ""
        Dim vRef As String = "" 'referencia
        Dim arrCarenados As New List(Of String)
        Dim arrEmisores As New List(Of String)
        Dim vSQL As String = ""



        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando números de serie...")



        '=====================================================================================================
        'GUARDAR CARENADOS EN ARRAY
        '(Para no cargarlo si hay leido emisor de ese carenado)
        '=====================================================================================================
        Dim vSQLCarenados As String = "select * from " & lsTablas(iNSerRep).Tabla_Parseada & " where nserie like '" & strTipoTag.Carenado & "%' ORDER BY nserie"

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iNSerRep)

        Try

            lsTablasLocal(iAux1).Lector_Cargar(vSQLCarenados)
            If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                Do Until lsTablasLocal(iAux1).Lector.Read = False
                    arrCarenados.Add(lsTablasLocal(iAux1).Lector("Nserie"))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leyendo carenados][vSQLCarenados=" & vSQLCarenados & "] - " & ex.ToString)
        End Try

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))
        '=====================================================================================================



        '=====================================================================================================
        'GUARDAR LOS EMISORES EN ARRAY
        '(Para eliminar los Carenados que pertenecen a emisores leidos)
        '=====================================================================================================
        Dim vSQLEmisores As String = "select * from " & lsTablas(iNSerRep).Tabla_Parseada & " where nserie like '" & strTipoTag.Emisor & "%' ORDER BY nserie"

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iNSerRep)

        Try

            lsTablasLocal(iAux1).Lector_Cargar(vSQLEmisores)
            If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                Do Until lsTablasLocal(iAux1).Lector.Read = False
                    arrEmisores.Add(lsTablasLocal(iAux1).Lector("Nserie"))

                    '---- Comprobar el carenado del emisor para eliminarlo del array de carenados leidos -----------------
                    Dim vReg As DataRow
                    Dim vSQL_Emi As String = "Select top 1 nserie_carenado from " & lsTablas(iEmi).Tabla_Parseada & " where nserie='" & lsTablasLocal(iAux1).Lector("nserie") & "' and rechazado='false'"

                    vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL_Emi)
                    If IsNothing(vReg) = False Then
                        '---- Eliminar el carenado ------
                        If vReg("NSerie_carenado") <> "" Then
                            arrCarenados.Remove(vReg("nserie_carenado"))
                            sbEliminarNSerieLeido(vReg("nserie_carenado"))
                        End If
                        '-------------------------------
                    End If
                    vReg = Nothing
                    '-------------------------------------------------------------------------
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leyendo Emisores][vSQLEmisores=" & vSQLEmisores & "] - " & ex.ToString)
        End Try

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))
        '=====================================================================================================



        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        vLineaGrid = 0



        '=====================================================================================================
        'CARGAR LOS CARENADOS
        '=====================================================================================================
        For c As Short = 0 To arrCarenados.Count - 1
            vCargar = fnComprobarEstado(arrCarenados(c)) 'Comprobar si se carga el Nserie
            If vCargar = True Then
                vRef = fnBuscaReferencia(strTipoTag.Carenado, arrCarenados(c))
                sbCargarLinea("CARENADO", arrCarenados(c), vRef)
            Else
                sbEliminarNSerieLeido(arrCarenados(c))
            End If
        Next
        '=====================================================================================================



        '=====================================================================================================
        'CARGAR LOS EMISORES
        '=====================================================================================================
        For e As Short = 0 To arrEmisores.Count - 1
            vCargar = fnComprobarEstado(arrEmisores(e)) 'Comprobar si se carga el Nserie
            If vCargar = True Then
                vRef = fnBuscaReferencia(strTipoTag.Emisor, arrEmisores(e))
                sbCargarLinea("EMISOR", arrEmisores(e), vRef)
            Else
                sbEliminarNSerieLeido(arrEmisores(e))
            End If
        Next
        '=====================================================================================================



        '=====================================================================================================
        'CARGAR LOS PRODUCTOS COMERCIALES
        '=====================================================================================================
        vSQL = "select nserie from " & lsTablas(iNSerRep).Tabla_Parseada & " WHERE Nserie like '" & strTipoTag.PComercial & "%' ORDER BY nserie"

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iNSerRep)

        Try

            lsTablasLocal(iAux1).Lector_Cargar(vSQL)

            If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                Do Until lsTablasLocal(iAux1).Lector.Read = False
                    vCargar = fnComprobarEstado(lsTablasLocal(iAux1).Lector("NSerie")) 'Comprobar si se carga el Nserie

                    If vCargar = True Then
                        vRef = fnBuscaReferencia(strTipoTag.PComercial, lsTablasLocal(iAux1).Lector("NSERIE"))
                        sbCargarLinea("P.COMERCIAL", lsTablasLocal(iAux1).Lector("NSERIE"), vRef)
                    Else
                        sbEliminarNSerieLeido(lsTablasLocal(iAux1).Lector("Nserie"))
                    End If
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        Grid.EndUpdate()
        Grid.Rows = vLineaGrid + 1
        Grid.ScrollBars = ScrollBars.Both

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))
        '=====================================================================================================



        vSeleccionados = 0

        sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)

    End Sub

    Private Function fnComprobarEstado(pNSerie As String) As Boolean
        Dim vReg As DataRow

        fnComprobarEstado = True

        Try

            vSQL = "select Estado, FechaFin FROM " & lsTablas(iRep).Tabla_Parseada & " where NSerie='" & pNSerie & "'"
            vReg = lsTablas(iRep).LeerRegistro_GetRow(vSQL)

            If IsNothing(vReg) = False Then
                'no se carga si esta en curso (FechaFin=0) o si la FechaFin es <=2 dias (por si esta finalizada pero sigue en zona de lectura
                If vReg("FechaFin") = 0 Then
                    fnComprobarEstado = False
                Else
                    If DateDiff(DateInterval.Day, CDate(fnValidaFecha(vReg("fechaFin"), SentidoFecha.F_Leer)), CDate(Now.ToString("dd/MM/yyyy"))) <= 2 Then
                        fnComprobarEstado = False
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Function

    Private Function fnBuscaReferencia(pTipo As String, pNSerie As String) As String
        Dim vAuxLocal As New SicoBBDD.BBDD.SQLServerBloqueos
        Dim vReg As DataRow
        Dim vSQL As String = ""
        Dim idxTabla As Short = iEmi

        fnBuscaReferencia = ""

        If pTipo <> strTipoTag.Emisor And pTipo <> strTipoTag.Carenado And pTipo <> strTipoTag.PComercial Then Exit Function

        If pTipo = strTipoTag.Emisor Then idxTabla = iEmi
        If pTipo = strTipoTag.Carenado Then idxTabla = iCar
        If pTipo = strTipoTag.PComercial Then idxTabla = iPCo

        fnAbreTablaAuxLocal(vAuxLocal, idxTabla)

        Try
            vSQL = "select referencia from " & vAuxLocal.Tabla_Parseada & " where NSerie='" & pNSerie & "'"
            vReg = vAuxLocal.LeerRegistro_GetRow(vSQL)

            If IsNothing(vReg) = False Then
                fnBuscaReferencia = vReg("Referencia")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        fnCierraTablaAux(vAuxLocal)
        vReg = Nothing

    End Function

    Private Sub sbLeerMotivoRecepcion(pCodigo As String)
        Dim vReg As DataRow

        Try
            '=================================================================================                
            'BUSCAR CONCEPTO
            '=================================================================================                
            '---- BUSCAR POR CODIGO --------------
            vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "Codigo='" & pCodigo & "' and Recepcion='true'")
            If IsNothing(vReg) = False Then
                aAlf(1).Text = vReg("descripcion")
                aAlf(1).Focus()
            Else
                '---- BUSCAR CONCEPTO POR COD.BARRAS ------------
                vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "CBarras='" & pCodigo & "' and Recepcion='true'")
                If IsNothing(vReg) = False Then
                    aAlf(1).Text = vReg("descripcion")
                    aAlf(1).Focus()
                End If
                '------------------------------------------------
            End If
            '=================================================================================                

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

    End Sub

    Private Sub FocoCli_Enter(sender As Object, e As EventArgs) Handles FocoCli.Enter

        If aAlf(2).Text = "" Then aAlf(2).Focus() : Exit Sub

        aAlf(2).Text = aAlf(2).Text.PadLeft(aAlf(2).MaxLength, "0")

        If aAlf(2).Text <> StrDup(aAlf(2).MaxLength, "9") Then
            'sbActivarCamposCliente(False)
            sbLeerCliente()
            If IsNothing(vRegCli) = True Then
                MsgBox("El cliente '" & aAlf(2).Text & "' no existe.", MsgBoxStyle.Exclamation)
                aAlf(2).Text = ""
                aAlf(2).Focus()
                Exit Sub
            End If


            '---- Pedir datos -------------------------
            If vRegCli("PedirDatosAlb") = "S" Or vRegCli("Plataforma") = True Then
                sbActivarCamposCliente(True)
                aAlf(3).Focus()
            End If
            '------------------------------------------
        Else 'cliente="99999" 
            sbActivarCamposCliente(True)
            aAlf(3).Focus()
        End If

    End Sub

    Private Sub FocoMot_Enter(sender As Object, e As EventArgs) Handles FocoMot.Enter

        If aAlf(1).Text.Trim <> "" Then
            sbLeerMotivoRecepcion(aAlf(1).Text)
        End If

    End Sub

    Private Sub sbCargarLinea(pDesTipo As String, pNSerie As String, pReferencia As String)

        Try

            vLineaGrid = vLineaGrid + 1
            Grid(vLineaGrid, vCSel) = ""
            Grid(vLineaGrid, vCTipo) = pDesTipo
            Grid(vLineaGrid, vCNSerie) = pNSerie
            Grid(vLineaGrid, vCMot) = ""
            Grid(vLineaGrid, vCTra) = ""
            Grid(vLineaGrid, vCExp) = ""
            Grid(vLineaGrid, vCRef) = pReferencia

            Dim vDatosCliente As strDatosCliente = fnBuscaCliente(pNSerie)
            Grid(vLineaGrid, vCNomCli) = vDatosCliente.Nombre
            Grid(vLineaGrid, vCCodCli) = vDatosCliente.Codigo
            Grid(vLineaGrid, vCRazonCli) = vDatosCliente.Razon
            Grid(vLineaGrid, vCDirCli) = vDatosCliente.Direccion
            Grid(vLineaGrid, vCCPCli) = vDatosCliente.CP
            Grid(vLineaGrid, vCPobCli) = vDatosCliente.Poblacion
            Grid(vLineaGrid, vCProCli) = vDatosCliente.Provincia
            Grid(vLineaGrid, vCNIFCli) = vDatosCliente.NIF
            Grid(vLineaGrid, vCTelCli) = vDatosCliente.Telefono

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSel) = imageList1.Images(0)
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[pDesTipo=" & pDesTipo & "][pNSerie=" & pNSerie & "][pReferencia=" & pReferencia & "] - " & ex.ToString)
        End Try

    End Sub

    Private Sub sbEliminarNSerieLeido(pNSerie As String)
        Dim vSQL As String = "delete from " & lsTablas(iNSerRep).Tabla_Parseada & " where nserie='" & pNSerie & "'"

        Try

            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), Name, "[vSQL=" & vSQL & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Sub

#End Region

End Class
