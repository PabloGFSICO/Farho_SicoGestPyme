Public Class frmEntregaExpedicion
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    Dim peF2Cli As ePermisosEspeciales

    Dim vImpIVA As Double = 0 'auxiliar para calcular importe IVA
    Dim vImpREC As Double = 0 'auxiliar para calcular importe REC
    Dim vIVA(9) As Double '(codigo IVA) = %IVA
    Dim vREC(9) As Double '(codigo IVA) = %Rec
    Dim vIVAAnt(9) As Double 'IVA anteriores
    Dim vRECAnt(9) As Double 'REC anteriores
    Dim vFecAnt(9) As Integer 'Fecha Fin IVA anterior

    Dim vPIVA(9) As Double '%IVAS ordenados descendente 
    Dim vPREC(9) As Double '%REC 
    Dim vPIVAAnt(9) As Double 'IVA anteriores ordenados descendente  
    Dim vPRECAnt(9) As Double 'IVA anteriores ordenados descendente  

    Dim vValorPortes As New ComboBox

    Private vIndice As Short
    Dim vFacturarA_Filtro As String = ""
    Dim vCodigo_Filtro As String = "" 'codigo cliente
    Dim vPlataforma As Boolean = False  'para no leer Provincia
    Dim vNPedido As String = ""
    Dim vNDocumento As String = ""
    Dim vLetraSerie As String = ""
    Dim vAñoTabla As String = vAnoCurso
    Dim vAñoDoc As String = ""
    Dim PuntoVerde(0) As TipoVerde

    Private Structure strDetallePalet
        Dim NPalet As String
        Dim Descripcion As String
        Dim NSerie As String
        Dim Cantidad As Double
        Dim LineaCompleta As Boolean 'FALSE = Línea solo con Nº Serie .
        Dim ImprimeCantidad As Boolean
    End Structure
    Dim vLineaPalet As strDetallePalet
    Dim arrPalet() As List(Of strDetallePalet)
    Dim arrBultosPalet() As Short 'bultos de cada palet

    Private Structure strCabeceraAlbaran
        Dim TipoDoc As String  'B=Albaran / S=Deposito 'D1-208
        Dim Serie As String
        Dim AlmacenDeposito As String 'Almacen deposito
        Dim CodCli As String
        Dim TotalNeto As Double
        Dim Dto As Double
        Dim RecEq As String 'S/N/0 (0=Exento IVA)
        Dim ImporteDto As Double
        Dim Base() As Double
        Dim ImporteIVA() As Double
        Dim ImporteRec() As Double
        Dim Liquido As Double
        Dim Nombre As String
        Dim RazonSocial As String
        Dim Direccion As String
        Dim CP As String
        Dim Poblacion As String
        Dim Provincia As String
        Dim NIF As String
        Dim Telefono As String
        Dim FPago As String
        Dim Plataforma As Boolean
        Dim Su_Pedido As String
        Dim TotalResiduos As Double
        Dim TotalAcumula As Double
        Dim VendedorCli As String
        Dim Pais As String
        Dim UsarIvaPais As Boolean
    End Structure
    Dim vDatosCabeceraDOC As strCabeceraAlbaran
    Dim vGrabarCabecera As Boolean = False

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

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Agencia transporte
                vIdxTablaBusca = iATr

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



            Case 2 'Buscar cliente
                If Not peF2Cli.Acceso Then
                    MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                    Exit Sub
                End If

                If peF2Cli.Email Then
                    sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                End If

                vIdxTablaBusca = iCli
                vFiltroBusca = "Codigo='" & vCodigo_Filtro & "' or FacturarA='" & vCodigo_Filtro & "' or Codigo='" & vFacturarA_Filtro & "'" 'seleccionar los distintos puntos de venta del cliente

                Application.DoEvents()

                Cursor = Cursors.WaitCursor
                AbreForm(frmBusquedaSQL, True)
                frmBusquedaSQL.Dispose()
                Cursor = Cursors.Default

                If vTraspasa <> "" Then
                    aAlf(vIndice).Tag = vTraspasa
                    vTraspasa = ""
                    If lsTablas(iCli).GetEqual("Codigo='" & aAlf(vIndice).Tag & "'") = True Then
                        aAlf(2).Text = lsTablas(iCli).Fila("NombreComercial")
                        aAlf(3).Text = lsTablas(iCli).Fila("Direccion")
                        aAlf(4).Text = lsTablas(iCli).Fila("CP")
                        aAlf(5).Text = lsTablas(iCli).Fila("Poblacion")
                        aAlf(6).Text = lsTablas(iCli).Fila("Provincia")
                    Else
                        aAlf(2).Tag = ""
                        aAlf(3).Text = ""
                        aAlf(4).Text = ""
                        aAlf(5).Text = ""
                        aAlf(6).Text = ""
                    End If

                    aAlf(3).Focus()
                Else
                    aAlf(vIndice).Focus()
                End If



            Case 3 'buscar direccion del cliente
                vIdxTablaBusca = iDir
                vFiltroBusca = "Codigo='" & aAlf(2).Tag & "'"

                Application.DoEvents()

                Cursor = Cursors.WaitCursor
                AbreForm(frmBusquedaSQL, True)
                frmBusquedaSQL.Dispose()
                Cursor = Cursors.Default

                If vTraspasa <> "" Then
                    aAlf(vIndice).Tag = vTraspasa
                    vTraspasa = ""
                    If lsTablas(iDir).GetEqual("id='" & aAlf(vIndice).Tag & "'") = True Then
                        aAlf(3).Text = lsTablas(iDir).Fila("Direccion")
                        aAlf(4).Text = lsTablas(iDir).Fila("CP")
                        aAlf(5).Text = lsTablas(iDir).Fila("Poblacion")
                        aAlf(6).Text = lsTablas(iDir).Fila("Provincia")
                    Else
                        aAlf(3).Tag = ""
                        aAlf(4).Text = ""
                        aAlf(5).Text = ""
                        aAlf(6).Text = ""
                    End If

                    aAlf(4).Focus()
                Else
                    aAlf(vIndice).Focus()
                End If



            Case 7 'Tramitado por
                vIdxTablaBusca = iVen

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

        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Agencia Transporte                
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesTransporte.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iATr).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTransporte.Text = ""
                    End If
                Else
                    'pnDesTransporte.Text = ""
                End If



            Case 4 'cp                                
                'If vPlataforma = False Then 'D2-159
                '    aAlf(6).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))
                'End If



            Case 7 'tramitado por
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTransporte.Text = ""
                    End If
                Else
                    pnDesGestor.Text = ""
                End If
        End Select

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'atras
                    Close()



                Case 1 'IMPRIMIR DOCUMENTACION
                    '===================================
                    'COMPROBAR DATOS 
                    '===================================
                    If vNDocumento = "" Then 'expedicion nueva (viene NDocumento cuando es consulta de Historico)
                        If aAlf(7).Text = "" Then 'Se comprueba el codigo de tramitado si es expedicion nueva
                            MsgBox("Introducir 'Tramitado por'.", MsgBoxStyle.Exclamation)
                            aAlf(7).Focus()
                            Exit Sub
                        End If
                    End If

                    If vNDocumento = "" And aChk(1).Checked = False Then
                        MsgBox("No hay albarán generado." & vbCrLf & "Tiene que imprimir el albarán.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '===================================

                    Dim vMensaje As String = ""

                    For i As Short = 0 To 2
                        If aChk(i).Checked = True Then
                            vMensaje = vMensaje & vbCrLf & "    - " & aChk(i).Text.Replace(".", "")
                        End If
                    Next

                    If MsgBox("Se va a imprimir la siguiente documentación:" & vbCrLf & vMensaje & vbCrLf & vbCrLf & "¿Continuar?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        If fnDialogoSeleccionaImpresora(17, 1) = True Then
                            If vIMPRESORA_Seleccionada.Trim = "" Then
                                MsgBox("No se ha seleccionado impresora.", vbExclamation)
                                Exit Sub
                            End If

                            sbMostrarMensaje(eTipoMensaje.Info, True, "Generando documentación...")
                            sbImprimir()
                            sbMostrarMensaje(eTipoMensaje.Info, False)
                        End If
                    End If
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

            sbMirarPermisosEspeciales() 'lopd

            If fnAbrirTablas() = False Then vSalir = True

            '---- Cargar combo "Portes" --------------------------------------            
            aCbo(0).Items.Add("Debidos") : vValorPortes.Items.Add("D")
            aCbo(0).Items.Add("Pagados") : vValorPortes.Items.Add("P")
            aCbo(0).Items.Add("Cargo Factura") : vValorPortes.Items.Add("C")
            aCbo(0).SelectedIndex = 0
            '--------------------------------------------------------------------

            '---- Leer datos del cliente ---------------------------------------------------            
            Dim vReg As DataRow

            vCodigo_Filtro = vTraspasa.Split("|")(0) 'cod.cliente
            vNPedido = vTraspasa.Split("|")(1) 'nº pedido
            vNDocumento = ""

            '---- comprobar si se accede desde "Historico de expediciones" ----
            If vTraspasa.Split("|").Length > 2 Then
                vNDocumento = vTraspasa.Split("|")(2)
                vAñoTabla = vTraspasa1
                vAñoDoc = vAñoTabla
            End If
            '------------------------------------------------------------------

            vTraspasa = ""
            vTraspasa1 = ""


            vReg = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "Codigo='" & vCodigo_Filtro & "'")
            If IsNothing(vReg) = False Then
                vFacturarA_Filtro = vReg("FacturarA")
                aAlf(2).Tag = vCodigo_Filtro
                vPlataforma = vReg("Plataforma")

                If vNDocumento = "" Then
                    '=========================================================================================================
                    'Leer datos de la Cabecera del PEdido
                    '=========================================================================================================
                    Dim vRegCabPed As DataRow
                    Dim vSQLTransporte As String = "isnull((select nombre from " & lsTablas(iATr).Tabla_Parseada & " where codigo=c.AgenciaTransporte),'') as DesTransporte"
                    Dim vSQL As String = "select " & vSQLTransporte & ", * from [" & vCodEmpre & vNPedido.Split("-")(0) & "CABECERA_PED_CLIENTES] c where AÑO='" & vNPedido.Split("-")(0) & "' AND SERIE='" & vNPedido.Split("-")(1) & "' AND NUMERO='" & vNPedido.Split("-")(2) & "'"

                    vRegCabPed = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)

                    If IsNothing(vRegCabPed) = False Then
                        vDatosCabeceraDOC.Serie = vRegCabPed("Serie")

                        '---- Agencia Transporte ----------------------
                        aAlf(0).Text = vRegCabPed("AgenciaTransporte")
                        pnDesTransporte.Text = vRegCabPed("DesTransporte")
                        '----------------------------------------------

                        '---- Portes -----------------------------------
                        Dim vIdxPortes As Short = vValorPortes.FindStringExact(vRegCabPed("TipoPortes"))
                        aCbo(0).SelectedIndex = IIf(vIdxPortes >= 0, vIdxPortes, 0)
                        '-----------------------------------------------

                        '--- Pais e usar iva pais-----------------------------
                        vDatosCabeceraDOC.Pais = vRegCabPed("Pais")
                        vDatosCabeceraDOC.UsarIvaPais = vRegCabPed("UsarIvaPais")
                        '------------------------------------

                        aAlf(2).Text = vRegCabPed("LugarEntrega")
                        aAlf(3).Text = vRegCabPed("DirEntrega")
                        aAlf(4).Text = vRegCabPed("CPEntrega")
                        aAlf(5).Text = vRegCabPed("PobEntrega")
                        aAlf(6).Text = vRegCabPed("ProvEntrega")
                        aAlf(8).Text = vRegCabPed("TelefonoCli")
                    Else
                        vDatosCabeceraDOC.Serie = vConfig.SerieDef
                    End If
                    '=========================================================================================================

                    aFec(0).Text = Now.Date
                Else
                    '=========================================================================================================
                    'Leer datos de la Cabecera del albaran
                    '=========================================================================================================
                    Dim vRegCabAlb As DataRow
                    Dim vSQL As String = ""

                    '---- leer Tipo Portes ---------------------
                    Dim vTPortes As String = "C" 'cargo factura

                    '---- Comprobar si tiene pedido ------------
                    '(si no tiene pedido no se lee)                    
                    If vNPedido.Split("-").Length > 2 Then
                        vSQL = "select TipoPortes from [" & vCodEmpre & vNPedido.Split("-")(0) & "CABECERA_PED_CLIENTES] where AÑO='" & vNPedido.Split("-")(0) & "' AND SERIE='" & vNPedido.Split("-")(1) & "' AND NUMERO='" & vNPedido.Split("-")(2) & "'"

                        vRegCabAlb = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegCabAlb) = False Then
                            vTPortes = vRegCabAlb("TipoPortes")
                        End If
                    End If
                    '---------------------------------
                    Dim vIdxPortes As Short = vValorPortes.FindStringExact(vTPortes)
                    aCbo(0).SelectedIndex = IIf(vIdxPortes >= 0, vIdxPortes, 0)
                    '-------------------------------------------

                    'leer cabecera albaran
                    vSQL = "select * from [" & vCodEmpre & vAñoTabla & "CABECERA_ALBARANES] c where TipoDoc='" & vNDocumento.Split("-")(0) & "' and SERIE='" & vNDocumento.Split("-")(1) & "' AND NUMERO='" & vNDocumento.Split("-")(2) & "'"
                    vRegCabAlb = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vRegCabAlb) = False Then
                        aFec(0).Text = fnValidaFecha(vRegCabAlb("fecha"), SentidoFecha.F_Leer)

                        '---- Agencia Transporte ----------------------                        
                        pnDesTransporte.Text = vRegCabAlb("EnviadoPor")
                        '----------------------------------------------

                        '---- tramitado por ---------------------------
                        pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "codigo='" & vRegCabAlb("vendedor") & "'")
                        '----------------------------------------------

                        aAlf(2).Text = vRegCabAlb("LugarEntrega")
                        aAlf(3).Text = vRegCabAlb("DirEntrega")
                        aAlf(4).Text = vRegCabAlb("CPEntrega")
                        aAlf(5).Text = vRegCabAlb("PobEntrega")
                        aAlf(6).Text = vRegCabAlb("ProvEntrega")
                        aAlf(8).Text = vRegCabAlb("Telefono")
                    End If
                    '=========================================================================================================
                End If
            End If
            '-------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        '===========================================================================================================
        'COMPONER DETALLE PARA CONSIGNACION
        '===========================================================================================================
        Try
            sbLeerConsignacion()
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '===========================================================================================================

        sbCarga_Residuos(PuntoVerde)

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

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

    Private Function fnCrearAlbaran() As Boolean
        Dim vNumero As String = ""

        fnCrearAlbaran = False


        Dim vPais As String = "ES"
        If vDatosCabeceraDOC.UsarIvaPais Then vPais = vDatosCabeceraDOC.Pais
        sbCargarIVAS(Now.Date, vPais)



        '==================================================================
        'LEER NUMERADOR
        '==================================================================
        Try
            Do
                vNumero = fnActualizarNumerador()
                If lsTablas(Icab).GetEqual("TipoDoc='" & vDatosCabeceraDOC.TipoDoc & "' and serie='" & vDatosCabeceraDOC.Serie & "' and Numero='" & vNumero & "'") = False Then Exit Do 'repetir si existe el numero
            Loop
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leyendo numerador][TipoDoc=" & vDatosCabeceraDOC.TipoDoc & "][Serie=" & vDatosCabeceraDOC.Serie & "][vNumero=" & vNumero & "] - " & ex.ToString)
        End Try

        If vNumero = "" Then
            MsgBox("Error al leer numero de documento." & vbCrLf & vbCrLf & "No se pudo generar el albarán.", MsgBoxStyle.Critical)
            Exit Function
        End If
        '==================================================================



        '==================================================================
        'GRABAR DETALLE
        '==================================================================
        vGrabarCabecera = False
        Try
            vGrabarCabecera = fnGrabarDetalleAlbaran(vNumero)
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando detalle albaran] - " & ex.ToString)
        End Try
        '==================================================================



        '==================================================================
        'GRABAR CABECERA
        '==================================================================
        Try
            If vGrabarCabecera = True Then
                If fnGrabarCabecera(vNumero) = True Then
                    vNDocumento = vDatosCabeceraDOC.TipoDoc & "-" & vDatosCabeceraDOC.Serie & "-" & vNumero '(TipoDoc-Serie-Numero) se guarda el numero de albaran, para poder volver a imprimirlo
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando cabecera albaran] - " & ex.ToString)
        End Try
        '==================================================================

    End Function

    'GRABAR CABECERA Y RESUMEN FAC
    'DEVUELVE 'False' si dió algún error al grabar la Cabecera
    Private Function fnGrabarCabecera(pNumero As String) As Boolean

        fnGrabarCabecera = False

        '==============================================================================================================
        'SUMAR IMPORTE RESIDUOS
        '==============================================================================================================
        If vDatosCabeceraDOC.RecEq <> "0" Then '0=exento IVA
            '---- sumar portes y residuos a la base más alta -----
            vDatosCabeceraDOC.Base(1) = vDatosCabeceraDOC.Base(1) + vDatosCabeceraDOC.TotalResiduos + vDatosCabeceraDOC.TotalAcumula
            '-----------------------------------------------------
        End If
        '==============================================================================================================



        '==============================================================================================================
        'calcular importes TOTAL DOCUMENTO
        '==============================================================================================================        
        Dim vImpDtoIVA1 As Double = 0
        Dim vImpDtoIVA2 As Double = 0
        Dim vImpDtoIVA3 As Double = 0

        Try
            '---- CALCULAR IMPORTE DTO -----------------
            If vDatosCabeceraDOC.Dto <> 0 And vDatosCabeceraDOC.TotalNeto <> 0 Then
                vDatosCabeceraDOC.ImporteDto = fnCalculoDecimales(vDatosCabeceraDOC.TotalNeto * (vDatosCabeceraDOC.Dto / 100), 2)

                If vDatosCabeceraDOC.RecEq <> "0" Then '0=Exento IVA
                    '---- aplicar el %dto proporcionalmente según la base ------
                    vImpDtoIVA2 = (vDatosCabeceraDOC.Base(2) * vDatosCabeceraDOC.ImporteDto) / vDatosCabeceraDOC.TotalNeto
                    vImpDtoIVA3 = (vDatosCabeceraDOC.Base(3) * vDatosCabeceraDOC.ImporteDto) / vDatosCabeceraDOC.TotalNeto
                    vImpDtoIVA1 = vDatosCabeceraDOC.ImporteDto - vImpDtoIVA2 - vImpDtoIVA3
                    vDatosCabeceraDOC.Base(1) = fnCalculoDecimales(vDatosCabeceraDOC.Base(1) - vImpDtoIVA1, 2) : vImpDtoIVA1 = 0
                    vDatosCabeceraDOC.Base(2) = fnCalculoDecimales(vDatosCabeceraDOC.Base(2) - vImpDtoIVA2, 2) : vImpDtoIVA2 = 0
                    vDatosCabeceraDOC.Base(3) = fnCalculoDecimales(vDatosCabeceraDOC.Base(3) - vImpDtoIVA3, 2) : vImpDtoIVA3 = 0
                    '-----------------------------------------------------------
                End If
            End If
            '-------------------------------------------

            '---- CALCULAR LAS CUOTAS IVAS -----------------
            If vDatosCabeceraDOC.RecEq = "0" Then '0=Exento IVA
                vDatosCabeceraDOC.Liquido = vDatosCabeceraDOC.TotalNeto - vDatosCabeceraDOC.ImporteDto + vDatosCabeceraDOC.TotalResiduos + vDatosCabeceraDOC.TotalAcumula
            Else
                For i As Short = 1 To 3
                    vImpIVA = 0 : vImpREC = 0
                    If vDatosCabeceraDOC.Base(i) <> 0 Then
                        vDatosCabeceraDOC.ImporteIVA(i) = fnCalculoDecimales((vDatosCabeceraDOC.Base(i) * vPIVA(i)) / 100, 2)

                        If vDatosCabeceraDOC.RecEq = "S" Then
                            vDatosCabeceraDOC.ImporteRec(i) = fnCalculoDecimales((vDatosCabeceraDOC.Base(i) * vPREC(i)) / 100, 2)
                        Else
                            vDatosCabeceraDOC.ImporteRec(i) = 0
                        End If
                    End If
                    vDatosCabeceraDOC.Liquido = vDatosCabeceraDOC.Liquido + vDatosCabeceraDOC.Base(i) + vDatosCabeceraDOC.ImporteIVA(i) + vDatosCabeceraDOC.ImporteRec(i)
                Next
            End If
            '-----------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Calcular importes] - " & ex.ToString)
        End Try
        '==============================================================================================================



        '==============================================================================================================
        'GRABAR CABECERA
        '==============================================================================================================
        Try
            lsTablas(Icab).AddNew()
            lsTablas(Icab).Fila("Facturado") = "N"
            lsTablas(Icab).Fila("TipoDoc") = vDatosCabeceraDOC.TipoDoc
            lsTablas(Icab).Fila("Serie") = vDatosCabeceraDOC.Serie
            lsTablas(Icab).Fila("LetraSerie") = vLetraSerie
            lsTablas(Icab).Fila("Numero") = pNumero
            lsTablas(Icab).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(Icab).Fila("Cliente") = vDatosCabeceraDOC.CodCli
            lsTablas(Icab).Fila("Vendedor") = aAlf(7).Text
            lsTablas(Icab).Fila("TotalNeto") = vDatosCabeceraDOC.TotalNeto
            lsTablas(Icab).Fila("Dto") = vDatosCabeceraDOC.Dto
            lsTablas(Icab).Fila("ImporteDto") = vDatosCabeceraDOC.ImporteDto
            lsTablas(Icab).Fila("Portes") = "0"
            lsTablas(Icab).Fila("Ret") = "0"
            lsTablas(Icab).Fila("ImporteRet") = "0"
            lsTablas(Icab).Fila("Base1") = SDbl(vDatosCabeceraDOC.Base(1))
            lsTablas(Icab).Fila("IVA1") = vPIVA(1)
            lsTablas(Icab).Fila("ImporteIVA1") = vDatosCabeceraDOC.ImporteIVA(1)
            lsTablas(Icab).Fila("Rec1") = vPREC(1)
            lsTablas(Icab).Fila("ImporteRec1") = vDatosCabeceraDOC.ImporteRec(1)
            lsTablas(Icab).Fila("Base2") = vDatosCabeceraDOC.Base(2)
            lsTablas(Icab).Fila("IVA2") = vPIVA(2)
            lsTablas(Icab).Fila("ImporteIVA2") = vDatosCabeceraDOC.ImporteIVA(2)
            lsTablas(Icab).Fila("Rec2") = vPREC(2)
            lsTablas(Icab).Fila("ImporteRec2") = vDatosCabeceraDOC.ImporteRec(2)
            lsTablas(Icab).Fila("Base3") = vDatosCabeceraDOC.Base(3)
            lsTablas(Icab).Fila("IVA3") = vPIVA(3)
            lsTablas(Icab).Fila("ImporteIVA3") = vDatosCabeceraDOC.ImporteIVA(3)
            lsTablas(Icab).Fila("Rec3") = vPREC(3)
            lsTablas(Icab).Fila("ImporteRec3") = vDatosCabeceraDOC.ImporteRec(3)
            lsTablas(Icab).Fila("Liquido") = vDatosCabeceraDOC.Liquido
            lsTablas(Icab).Fila("Factura") = ""
            lsTablas(Icab).Fila("SerieFac") = ""
            lsTablas(Icab).Fila("Letra_SerieFac") = ""
            lsTablas(Icab).Fila("NFactura") = "0"
            lsTablas(Icab).Fila("FechaFactura") = "0"
            lsTablas(Icab).Fila("Nombre") = vDatosCabeceraDOC.Nombre
            lsTablas(Icab).Fila("RazonSocial") = vDatosCabeceraDOC.RazonSocial
            lsTablas(Icab).Fila("Direccion") = vDatosCabeceraDOC.Direccion
            lsTablas(Icab).Fila("CP") = vDatosCabeceraDOC.CP
            lsTablas(Icab).Fila("Poblacion") = vDatosCabeceraDOC.Poblacion
            lsTablas(Icab).Fila("Provincia") = vDatosCabeceraDOC.Provincia
            lsTablas(Icab).Fila("NIF") = vDatosCabeceraDOC.NIF
            lsTablas(Icab).Fila("telefono") = vDatosCabeceraDOC.Telefono
            lsTablas(Icab).Fila("Pais") = vDatosCabeceraDOC.Pais
            lsTablas(Icab).Fila("UsarIvaPais") = vDatosCabeceraDOC.UsarIvaPais
            lsTablas(Icab).Fila("FPago") = vDatosCabeceraDOC.FPago
            lsTablas(Icab).Fila("Dia1") = ""
            lsTablas(Icab).Fila("Dia2") = ""
            lsTablas(Icab).Fila("Dia3") = ""
            lsTablas(Icab).Fila("EnviadoPor") = pnDesTransporte.Text 'descripcion agencia transporte
            lsTablas(Icab).Fila("LugarEntrega") = aAlf(2).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("DirEntrega") = aAlf(3).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("PobEntrega") = aAlf(5).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("CPEntrega") = aAlf(4).Text
            lsTablas(Icab).Fila("ProvEntrega") = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
            '---- D2-138 ---------------------------------------------
            If vDatosCabeceraDOC.Su_Pedido <> "" Then
                lsTablas(Icab).Fila("Pedido") = vDatosCabeceraDOC.Su_Pedido
            Else
                lsTablas(Icab).Fila("Pedido") = vNPedido
            End If
            '---------------------------------------------------------
            lsTablas(Icab).Fila("Rec") = vDatosCabeceraDOC.RecEq
            lsTablas(Icab).Fila("Impo_Reclica") = vDatosCabeceraDOC.TotalResiduos
            lsTablas(Icab).Fila("Impo_Acumula") = vDatosCabeceraDOC.TotalAcumula
            lsTablas(Icab).Fila("FechaMod") = fnValidaFecha(Now.Date, SentidoFecha.F_Grabar)
            lsTablas(Icab).Fila("HoraMod") = Now.ToString("HH:mm")
            lsTablas(Icab).Fila("Numero_Interno") = ""
            lsTablas(Icab).Fila("PreFacturado") = False
            lsTablas(Icab).Fila("VendedorCli") = vDatosCabeceraDOC.VendedorCli

            lsTablas(Icab).Insert()

            If lsTablas(Icab).Status <> 0 Then
                sbERRORES(lsTablas(Icab), Name,  , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Function
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando cabecera] - " & ex.ToString)
        End Try
        '==============================================================================================================



        '==============================================================================================================
        'GRABAR SI EL CLIENTE ES 99999 o DE PLATAFORMA
        '==============================================================================================================
        Dim vExiste As Boolean = True

        Try
            If vDatosCabeceraDOC.CodCli = "99999" Or vDatosCabeceraDOC.Plataforma = True Then '#plataforma#
                Dim vRegCli99999 As DataRow
                Dim vFiltro As String = ""

                If vDatosCabeceraDOC.NIF.Trim <> "" Then
                    vFiltro = "nif='" & vDatosCabeceraDOC.NIF.Trim & "'"
                Else
                    vFiltro = "nombre='" & vDatosCabeceraDOC.Nombre.Trim & "'"
                End If

                Dim vSQL As String = "select id from " & lsTablas(iClie99999).Tabla_Parseada & " where " & vFiltro
                vRegCli99999 = lsTablas(iClie99999).LeerRegistro_GetRow(vSQL)

                If IsNothing(vRegCli99999) = True Then
                    With vRegistroCliente99999
                        .NIF = vDatosCabeceraDOC.NIF.Trim
                        .Nombre = vDatosCabeceraDOC.Nombre.Trim
                        .RazonSocial = vDatosCabeceraDOC.RazonSocial
                        .Direccion = vDatosCabeceraDOC.Direccion
                        .CP = vDatosCabeceraDOC.CP
                        .Poblacion = vDatosCabeceraDOC.Poblacion
                        .Provincia = vDatosCabeceraDOC.Provincia
                        .Telefono = vDatosCabeceraDOC.Telefono
                    End With

                    fnINSERT_Cliente99999(vRegistroCliente99999)
                Else
                    Dim vSET As String = "Nif='" & vDatosCabeceraDOC.NIF.Trim & "'," &
                                         "Nombre='" & vDatosCabeceraDOC.Nombre.Trim & "'," &
                                         "RazonSocial='" & vDatosCabeceraDOC.RazonSocial & "'," &
                                         "Direccion='" & vDatosCabeceraDOC.Direccion & "'," &
                                         "CP='" & vDatosCabeceraDOC.CP & "'," &
                                         "Poblacion='" & vDatosCabeceraDOC.Poblacion & "'," &
                                         "Provincia='" & vDatosCabeceraDOC.Provincia & "'," &
                                         "Telefono='" & vDatosCabeceraDOC.Telefono & "'" &
                                 " WHERE " & vFiltro

                    fnUPDATE_Registro(iClie99999, vSET)
                End If

                vRegCli99999 = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabar cliente 99999 o Plataforma] - " & ex.ToString)
        End Try
        '==============================================================================================================

        fnGrabarCabecera = True

    End Function

    Private Function fnActualizarNumerador() As String
        'DEVUELVE EL NUMERADOR
        Dim vNumero As String = ""

        fnActualizarNumerador = ""

        Try
            '=============================================================================================
            'LEER EL REGISTRO DEL NUMERADOR PARA OBTENER EL ID Y BLOQUEARLO
            '=============================================================================================
            'Dim vReg As DataRow
            Dim vId As String = ""

            'vReg = lsTablas(iNDocE).LeerRegistro_GetRow(lsTablas(iNDocE).Tabla, "Serie='" & vConfig.SerieDef & "'")
            If lsTablas(iNDocE).GetEqual("Serie='" & vDatosCabeceraDOC.Serie & "'") = False Then
                MsgBox("La serie '" & vDatosCabeceraDOC.Serie & "' no existe.", MsgBoxStyle.Exclamation)
                Exit Function
            End If

            Do Until fnControlBloqueos(iNDocE, lsTablas(iNDocE).Fila("id")) = False '(ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO)
                'bloqueo
            Loop
            '=============================================================================================



            '=============================================================================================
            'Comprobar si existe documento con el nuevo numerador 
            '=============================================================================================
            Dim vCampoNumerador As String = ""

            vLetraSerie = lsTablas(iNDocE).Fila("letra")

            '---- Comprobar si la serie tiene configurado AlmacenDeposito --------------
            '(para generar documento de Deposito)
            If lsTablas(iNDocE).Fila("AlmacenDeposito") <> "" Then
                vDatosCabeceraDOC.TipoDoc = "S"
                vDatosCabeceraDOC.AlmacenDeposito = lsTablas(iNDocE).Fila("AlmacenDeposito")
                vNumero = (lsTablas(iNDocE).Fila("UltNumS") + 1).ToString.PadLeft(6, "0")
                vCampoNumerador = "[UltNumS]"
            Else
                vDatosCabeceraDOC.TipoDoc = "B"
                vDatosCabeceraDOC.AlmacenDeposito = ""
                vNumero = (lsTablas(iNDocE).Fila("UltNumB") + 1).ToString.PadLeft(6, "0")
                vCampoNumerador = "[UltNumB]"
            End If
            '----------------------------------------------------------------------------

            Do Until IsNothing(lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "TipoDoc='" & vDatosCabeceraDOC.TipoDoc & "' AND Serie='" & vDatosCabeceraDOC.Serie & "' AND Numero='" & vNumero & "'"))
                vNumero = (vNumero + 1).ToString.PadLeft(6, "0")
            Loop
            '=============================================================================================



            '=============================================================================================
            'ACTUALIZAR NUMERADOR
            '=============================================================================================
            vSQL = "UPDATE " & lsTablas(iNDocE).Tabla_Parseada & " SET " & vCampoNumerador & "='" & vNumero & "' WHERE Serie='" & vDatosCabeceraDOC.Serie & "'"
            If lsTablas(iNDocE).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iNDocE), Name, "[Error al actualizar el numerador][vSQL=" & vSQL & "] - " & lsTablas(iNDocE).ErrorDesc, False)
                MsgBox("Error al actualizar el numerador." & vbCrLf & vbCrLf & lsTablas(iNDocE).ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            End If
            '=============================================================================================

            fnActualizarNumerador = vNumero

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Function

    Private Function fnGrabarDetalleAlbaran(pNumero As String) As Boolean
        Dim vReg As DataRow
        Dim vRegCli As DataRow
        Dim vSQL As String = ""
        Dim vFiltro_NReparacion As String = "" 'para actualizar el estado de las reparaciones expedidas

        fnGrabarDetalleAlbaran = False



        '===================================================================
        'LEER CABECERA PEDIDO
        '===================================================================
        Try

            vSQL = "select * FROM [" & vCodEmpre & vNPedido.Split("-")(0) & "CABECERA_PED_CLIENTES] WHERE Año='" & vNPedido.Split("-")(0) & "' and serie='" & vNPedido.Split("-")(1) & "' and numero='" & vNPedido.Split("-")(2) & "'"
            vReg = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then
                MsgBox("Error al leer pedido del cliente.", MsgBoxStyle.Critical)
                Exit Function
            End If

            '---- Guardamos datos para grabar en cabecera del albaran -----------
            SumaReciclaje = 0
            SumaAcumulado = 0
            vVaciaReciclaje = True

            With vDatosCabeceraDOC
                .CodCli = vReg("cliente")
                .Nombre = vReg("NombreCli")
                .RazonSocial = vReg("RazonCli")
                .Direccion = vReg("DireccionCli")
                .CP = vReg("CPCli")
                .Poblacion = vReg("PoblacionCli")
                .Provincia = vReg("ProvinciaCli")
                .NIF = vReg("NIFCli")
                .Telefono = vReg("TelefonoCli")
                .FPago = vReg("FormaPago")
                .Su_Pedido = vReg("Su_Pedido")
                .RecEq = "N"
                .Dto = 0
                .ImporteDto = 0
                ReDim .Base(3)
                ReDim .ImporteIVA(3)
                ReDim .ImporteRec(3)
                .Liquido = 0
                .TotalResiduos = 0
                .TotalAcumula = 0
            End With
            '--------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leer cabecera pedido][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '===================================================================



        '===================================================================
        'LEER REGISTRO DEL CLIENTE
        '(para sacar Dto, Rec.Eq, direccion de albaranes)
        '===================================================================
        Dim vExentoReciclaje As Boolean = True
        vSQL = "select codigo,dto,RecEq,Plataforma,ExentoReciclaje,Vendedor from " & lsTablas(iCli).Tabla_Parseada & " where codigo='" & vReg("cliente") & "'"
        vRegCli = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)
        If IsNothing(vRegCli) = True Then
            MsgBox("Error al leer datos del cliente.", MsgBoxStyle.Critical)
            Exit Function
        End If

        vExentoReciclaje = vRegCli("ExentoReciclaje")
        vDatosCabeceraDOC.Plataforma = vRegCli("plataforma")
        vDatosCabeceraDOC.Dto = vRegCli("dto")
        vDatosCabeceraDOC.RecEq = vRegCli("RecEq")
        vDatosCabeceraDOC.VendedorCli = vRegCli("Vendedor")

        '---- comprobar si tiene direccion de albaranes ------------
        vSQL = "SELECT * FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & vRegCli("codigo") & "' and Tipo='A'"
        vRegCli = lsTablas(iDir).LeerRegistro_GetRow(vSQL)
        If IsNothing(vRegCli) = False Then
            vDatosCabeceraDOC.RazonSocial = vRegCli("RazonSocial")
            vDatosCabeceraDOC.Direccion = vRegCli("Direccion")
            vDatosCabeceraDOC.CP = vRegCli("CP")
            vDatosCabeceraDOC.Poblacion = vRegCli("Poblacion")
            vDatosCabeceraDOC.Provincia = vRegCli("Provincia")
        End If
        '-----------------------------------------------------------
        '===================================================================



        '===================================================================
        'LEER DETALLE DEL PEDIDO
        '===================================================================
        Dim vLinea As Integer = 100
        Dim vTablaDetPed As String = "[" & vCodEmpre & vNPedido.Split("-")(0) & "DETALLE_PED_CLIENTES]"

        Try
            fnAbreTablaAux(iAux1, iDPCli, Name)

            vSQL = "select * from " & vTablaDetPed & " WHERE Año='" & vNPedido.Split("-")(0) & "' and serie='" & vNPedido.Split("-")(1) & "' and numero='" & vNPedido.Split("-")(2) & "' and situacion='" & eEstadoPedidosClientes.Expedicion & "' ORDER BY Linea"
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    '============================================================================================
                    'LEER DATOS DEL ARTICULO
                    '============================================================================================
                    Dim vCodIVA As Short = 1
                    Dim vEscandallo As Boolean = False
                    Dim vTipoProducto As String = ""
                    Dim vSubTipoProducto As String = ""
                    Dim vCodReciclaje As String = ""
                    Dim vCodAcumula As String = ""
                    Dim vImpResi As Double = 0
                    Dim vImpAcu As Double = 0
                    Dim vRegArt As DataRow
                    Dim vCantidadPreparada As Double = 0

                    Try

                        vSQL = "select Tipo,SubTipo,iva,escandallo,Reciclaje,Acumula from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & lsTablas(iAux1).Lector("referencia") & "'"
                        vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegArt) = False Then
                            vCodIVA = vRegArt("iva")
                            vEscandallo = vRegArt("escandallo")
                            vTipoProducto = vRegArt("Tipo")
                            vSubTipoProducto = vRegArt("SubTipo")
                            vCodReciclaje = vRegArt("Reciclaje")
                            vCodAcumula = vRegArt("Acumula")
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Leer datos del articulo][vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try


                    '---- Mirar si tiene Residuos --------------------------------------------------------------------
                    Try
                        If vExentoReciclaje = False Then
                            If vCodReciclaje <> "" Then
                                vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vCodReciclaje & "'")
                                If IsNothing(vRegResiduos) = False Then
                                    vImpResi = vRegResiduos("importe")
                                End If
                            End If

                            If vCodAcumula <> "" Then
                                vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vCodAcumula & "'")
                                If IsNothing(vRegResiduos) = False Then
                                    vImpAcu = vRegResiduos("importe")
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Mirar si tiene residuos] - " & ex.ToString)
                    End Try
                    '------------------------------------------------------------------------------------------------                    
                    '============================================================================================



                    '============================================================================================
                    'Comprobar si es un producto con Nº serie para obtener la cantidad prepararda
                    '============================================================================================
                    Dim vActualizarTablaNSerie As Boolean = False

                    If vTipoProducto & "-" & vSubTipoProducto = strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros Or
                            vTipoProducto & "-" & vSubTipoProducto = strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros Or
                            vTipoProducto & "-" & vSubTipoProducto = strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado Then

                        vActualizarTablaNSerie = True

                        Dim vRegCantPrep As DataRow
                        Dim vAliasTabla As String = "d"
                        Dim vSQLCantidadPreparada As String = fnSQLCantidadPreparada(vNPedido.Replace("-", ""), vAliasTabla) & " as NSeriesPrep"
                        vSQL = "select " & vSQLCantidadPreparada & " FROM " & vTablaDetPed & " " & vAliasTabla & " where serie='" & lsTablas(iAux1).Lector("serie") & "' and Numero='" & lsTablas(iAux1).Lector("numero") & "' and Año='" & lsTablas(iAux1).Lector("año") & "' and linea='" & lsTablas(iAux1).Lector("linea") & "'"
                        vRegCantPrep = lsTablas(iDPCli).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vRegCantPrep) = False Then
                            vCantidadPreparada = vRegCantPrep("NSeriesPrep")
                        End If
                    Else
                        vCantidadPreparada = lsTablas(iAux1).Lector("CantPrep")
                    End If
                    '============================================================================================



                    If vCantidadPreparada > 0 Then 'D1-141
                        If fnGrabarLineaAlbaran(pNumero, vLinea, lsTablas(iAux1).Lector, vCodIVA, vEscandallo, vCantidadPreparada, vImpResi, vImpAcu) = True Then 'GRABAR DETALLE ALBARAN          

                            fnGrabarDetalleAlbaran = True

                            vDatosCabeceraDOC.TotalNeto = vDatosCabeceraDOC.TotalNeto + lsTablas(iAux1).Lector("TotalLinea")

                            '==============================================================================================
                            'ACUMULAR TOTAL LINEA EN BASE IMPONIBLE
                            '==============================================================================================
                            If vDatosCabeceraDOC.RecEq <> "0" Then '0=exento IVA
                                For i As Short = 1 To 3
                                    If vPIVA(i) = vIVA(vCodIVA) Then '%iva                        
                                        vDatosCabeceraDOC.Base(i) = vDatosCabeceraDOC.Base(i) + lsTablas(iAux1).Lector("TotalLinea")
                                    End If
                                Next
                            End If
                            '==============================================================================================



                            '==============================================================================================
                            'ACUMULAR RECICLAJE
                            '==============================================================================================
                            If vExentoReciclaje = False Then
                                Try
                                    If vCodReciclaje <> "" Then
                                        SbCalcula_Residuos(lsTablas(iAux1).Lector("unidades"), PuntoVerde, vCodReciclaje, "", vImpResi, True, False, vVaciaReciclaje)
                                        vVaciaReciclaje = False
                                        vDatosCabeceraDOC.TotalResiduos = SumaReciclaje
                                    End If

                                    If vCodAcumula <> "" Then
                                        SbCalcula_Residuos(lsTablas(iAux1).Lector("unidades"), PuntoVerde, "", vCodAcumula, vImpAcu, False, True, vVaciaReciclaje)
                                        vVaciaReciclaje = False
                                        vDatosCabeceraDOC.TotalAcumula = SumaReciclaje
                                    End If
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Acumular reciclaje] - " & ex.ToString)
                                End Try
                            End If
                            '==============================================================================================



                            '==============================================================================================
                            'ASIGNAR NDOCUMENTO A NSERIE DE PRODUCTO
                            '==============================================================================================
                            Try
                                If vActualizarTablaNSerie = True Then
                                    If fnActualizarAsignacionNSerie("NDocumento='" & vAnoCurso & vDatosCabeceraDOC.TipoDoc & vDatosCabeceraDOC.Serie & pNumero & "',LDocumento=" & vLinea, "NPedido='" & lsTablas(iAux1).Lector("año") & lsTablas(iAux1).Lector("serie") & lsTablas(iAux1).Lector("numero") & "' and LPedido=" & lsTablas(iAux1).Lector("linea") & " And NDocumento=''") = False Then
                                        sbGrabarSicoLog(Name, "Error al grabar Asignacion documento venta en NSerie.", "[NDocumento=" & vAnoCurso & vDatosCabeceraDOC.TipoDoc & vDatosCabeceraDOC.Serie & pNumero & "][LDocumento=" & vLinea & "]")
                                    End If
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Asignar NDocumento a NSerie de producto][vSQL=" & vSQL & "] - " & ex.ToString)
                            End Try
                            '==============================================================================================



                            '==============================================================================================
                            'ACTUALIZAR ESTADO LINEA PEDIDO CLIENTE
                            '(se pasa la cantidad preparada también como entregada)
                            '==============================================================================================
                            Try
                                If lsTablas(iAux1).Lector("referencia") = "." Then 'si es comentario, cambiar el estado a servido
                                    fnActualizarLineaPedidoCliente(vNPedido.Split("-")(0), vNPedido.Split("-")(1), vNPedido.Split("-")(2), lsTablas(iAux1).Lector("linea"), eEstadoPedidosClientes.Servido)
                                Else
                                    fnActualizarLineaPedidoCliente(vNPedido.Split("-")(0), vNPedido.Split("-")(1), vNPedido.Split("-")(2), lsTablas(iAux1).Lector("linea"), "", vCantidadPreparada, vCantidadPreparada, aFec(0).Text)
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Actualizar estado linea pedido cliente][vNPedido=" & vNPedido & "][Linea=" & lsTablas(iAux1).Lector("linea") & "] - " & ex.ToString)
                            End Try
                            '==============================================================================================



                            '==============================================================================================
                            'ACTUALIZAR DATOS DEL ARTICULO
                            '==============================================================================================                        
                            sbActualizaDatosArticulo(lsTablas(iAux1).Lector("referencia"), fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar))
                            '==============================================================================================

                            vLinea = vLinea + 100
                        End If
                    Else
                        If lsTablas(iAux1).Lector("referencia") = "." Then 'COMENTARIO
                            If fnGrabarLineaAlbaran(pNumero, vLinea, lsTablas(iAux1).Lector, vCodIVA, vEscandallo, vCantidadPreparada, vImpResi, vImpAcu) = True Then 'GRABAR DETALLE ALBARAN          
                                fnActualizarLineaPedidoCliente(vNPedido.Split("-")(0), vNPedido.Split("-")(1), vNPedido.Split("-")(2), lsTablas(iAux1).Lector("linea"), eEstadoPedidosClientes.Servido)
                                vLinea = vLinea + 100
                            End If
                        End If
                    End If

                    If lsTablas(iAux1).Lector("NReparacion") <> "" Then
                        If vFiltro_NReparacion <> "" Then vFiltro_NReparacion = vFiltro_NReparacion & " OR "
                        vFiltro_NReparacion = vFiltro_NReparacion & "Numero_Reparacion='" & lsTablas(iAux1).Lector("NReparacion") & "'"
                    End If
                Loop

                '==============================================================================================
                'ACTUALIZAR ESTADO REPARACION                    
                '==============================================================================================
                If vFiltro_NReparacion <> "" Then
                    vFiltro_NReparacion = "(" & vFiltro_NReparacion & ")"
                    fnUPDATE_Registro(iRep, "Estado='" & eEstadoReparaciones.Expedida & "' WHERE " & vFiltro_NReparacion)
                End If
                '==============================================================================================
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leer detalle pedido][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        fnCierraTablaAux(lsTablas(iAux1))
        '===================================================================

    End Function

    Private Function fnGrabarLineaAlbaran(pNumero As String, pLinea As Long, pDatosPedido As SqlClient.SqlDataReader, pCodIVA As Short, pEscandallo As Boolean, pCantidadPreparada As Double, pImpResiduo As Double, pImpAcumula As Double) As Boolean
        Dim vVSQL As String = ""

        fnGrabarLineaAlbaran = False



        '=================================================================================================
        'CALCULAR EL NETO UNITARIO DE LA LINEA 
        '=================================================================================================
        Dim vImpNetoUni As Double = 0

        Try

            vImpNetoUni = fnCalcularNetoUnitario(pDatosPedido("precio"), pDatosPedido("dto"), pDatosPedido("dto2"), pDatosPedido("dto3"))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        '=================================================================================================



        Try
            vSQL = "INSERT INTO " & lsTablas(Idet).Tabla_Parseada & " (TipoDoc,
                                                                     Serie,
                                                                     LetraSerie,
                                                                     Numero,
                                                                     Linea,
                                                                     Fecha,
                                                                     Cliente,
                                                                     Referencia,
                                                                     Descripcion,
                                                                     Unidades,
                                                                     Precio,
                                                                     Dto,
                                                                     Dto2,
                                                                     Dto3,
                                                                     NetoUnitario,
                                                                     TotalLinea,
                                                                     IVA,
                                                                     Almacen,
                                                                     Etiqueta,
                                                                     Impo_Recicla,
                                                                     Impo_Acumula,
                                                                     Escandallo,
                                                                     Trazabilidad,
                                                                     Lote,
                                                                     FechaCaducidad,
                                                                     AnoPedido,
                                                                     NumPedido,
                                                                     LineaPedido,
                                                                     NReparacion,
                                                                     Numero_Interno,
                                                                     AlmacenDeposito)
                                                          VALUES('" & vDatosCabeceraDOC.TipoDoc & "'," & 'TipoDoc
                                                                "'" & vDatosCabeceraDOC.Serie & "'," & 'Serie
                                                                "'" & vLetraSerie & "'," & 'LetraSerie
                                                                "'" & pNumero & "'," & 'Numero
                                                                "'" & pLinea & "'," & 'Linea
                                                                "'" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "'," & 'Fecha
                                                                "'" & vDatosCabeceraDOC.CodCli & "'," & 'Cliente
                                                                "'" & pDatosPedido("referencia") & "'," & 'Referencia
                                                                "'" & pDatosPedido("descripcion") & "'," & 'Descripcion
                                                                "'" & Replace(pCantidadPreparada, ",", ".") & "'," & 'Unidades
                                                                "'" & Replace(pDatosPedido("precio"), ",", ".") & "'," & 'Precio
                                                                "'" & Replace(pDatosPedido("dto"), ",", ".") & "'," & 'Dto
                                                                "'" & Replace(pDatosPedido("dto2"), ",", ".") & "'," & 'Dto2
                                                                "'" & Replace(pDatosPedido("dto3"), ",", ".") & "'," & 'Dto3
                                                                "'" & Replace(vImpNetoUni, ",", ".") & "'," & 'NetoUnitario
                                                                "'" & Replace(pDatosPedido("TotalLinea"), ",", ".") & "'," & 'TotalLinea
                                                                "'" & vIVA(pCodIVA) & "'," & 'IVA
                                                                "'" & vConfig.AlmacenDef & "'," & 'Almacen
                                                                "'0'," & 'Etiqueta
                                                                "'" & Replace(pImpResiduo, ",", ".") & "'," & 'Impo_Recicla
                                                                "'" & Replace(pImpAcumula, ",", ".") & "'," & 'Impo_Acumula
                                                                "'" & pEscandallo & "'," & 'Escandallo
                                                                "'False'," & 'Trazabilidad
                                                                "''," & 'Lote
                                                                "'0'," & 'FechaCaducidad
                                                                "'" & pDatosPedido("año") & "'," & 'AnoPedido
                                                                "'" & pDatosPedido("serie") & "-" & pDatosPedido("numero") & "'," & 'serie-NumPedido
                                                                "'" & pDatosPedido("linea") & "'," & 'LineaPedido
                                                                "'" & pDatosPedido("NReparacion") & "'," & 'NReparacion
                                                                "''," & 'Numero_Interno
                                                                "'" & vDatosCabeceraDOC.AlmacenDeposito & "')" 'Almacen deposito
            If lsTablas(Idet).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Idet), Name, "[vSQL=" & vSQL & "] - " & lsTablas(Idet).ErrorDesc, False)
                MsgBox("Error al grabar línea de albaran.", MsgBoxStyle.Critical)
            Else
                fnGrabarLineaAlbaran = True
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabar linea albaran][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        'fnMira_Acceso(eTipoAcceso.Acceso, 7, 1)

    End Sub

    Private Sub sbImprimir(Optional vEmail As Boolean = False)

        Try

            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Inicializando impresos] - " & ex.ToString)
        End Try



        '===============================================================================
        'ALBARAN DE ENTREGA
        '===============================================================================
        Try

            If aChk(1).Checked = True Then
                Dim vActualizarDatosCabecera As Boolean = True 'si ya existe (se vuelve a imprimir o se accede desde historico) se actualizan los datos de cabecera por si se cambian

                If vNDocumento = "" Then
                    vActualizarDatosCabecera = False
                    fnCrearAlbaran()
                End If

                If vNDocumento <> "" Then 'al crear el albaran, se guarda el numero del albaran
                    '---- Actualizar datos de cabecera -----------------------------------------
                    Dim vSQL As String = "SET EnviadoPor='" & pnDesTransporte.Text & "'"
                    If aAlf(7).Text <> "" Then vSQL = vSQL & ", Vendedor='" & aAlf(7).Text & "'"
                    vSQL = vSQL & ", LugarEntrega='" & aAlf(2).Text.Replace("'", "") & "', DirEntrega='" & aAlf(3).Text.Replace("'", "") & "', CPEntrega='" & aAlf(4).Text & "', PobEntrega='" & aAlf(5).Text.Replace("'", "") & "', ProvEntrega='" & aAlf(6).Text.Replace("'", "") & "'"

                    vSQL = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " " & vSQL & " WHERE TipoDoc='" & vNDocumento.Split("-")(0) & "' and serie='" & vNDocumento.Split("-")(1) & "' and numero='" & vNDocumento.Split("-")(2) & "'"
                    If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(Icab), Name, "[Error al actualizar cabecera albaran][vSQL=" & vSQL & "] - " & lsTablas(Icab).ErrorDesc, False)
                        MsgBox("Error al actualizar cabecera albaran." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                    End If
                    '----------------------------------------------------------------------------

                    sbImprimirAlbaran(strDocumentos.DOC_ALBARAN, vEmail)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Albaran de entrega] - " & ex.ToString)
        End Try
        '===============================================================================



        '===============================================================================
        'HOJA DE TRANSPORTE
        '===============================================================================
        Try

            If aChk(0).Checked = True Then
                sbImprimirHojaTransporte(strDocumentos.DOC_HOJA_TRANSPORTE, vEmail)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Hoja de transporte] - " & ex.ToString)
        End Try
        '===============================================================================



        '===============================================================================
        'HOJA DE CONSIGNACION
        '===============================================================================
        Try

            If aChk(2).Checked = True Then
                sbImprimirConsignacion(strDocumentos.DOC_CONSIGNACION, vEmail)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Hoja de consignacion] - " & ex.ToString)
        End Try
        '===============================================================================

    End Sub

    Private Sub sbImprimirHojaTransporte(pImpreso As Short, Optional vEmail As Boolean = False)
        Dim vFiltroSQL As String = ""

        Try

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            print.CargaImpreso(pImpreso, False)

            print.Impresora = vIMPRESORA_Seleccionada

            For c As Short = 1 To aNum(3).Value
                '=========================================================================================
                'DATOS EMPRESA            
                '=========================================================================================
                'Nombre Empresa|RazonSocial|Direccion|C.Postal|Población|Provincia|NIF|Telefono|Fax|E-mail
                vVariableImpresion = fnDatosEmpresaImprimibles()
                print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                'Transporte|Lugar recogida|Fecha|Destinatario|Direccion Destino|CP destino|Poblacion destino|Provincia destino|Palets|Bultos|Kg|Portes|Telefono
                vVariableImpresion = pnDesTransporte.Text & "|" & aAlf(1).Text & "|" & aFec(0).Text & "|" & aAlf(2).Text & "|" & aAlf(3).Text & "|" & aAlf(4).Text & "|" & aAlf(5).Text & "|" & aAlf(6).Text & "|" & aNum(0).Text & "|" & aNum(1).Text & "|" & aNum(2).Text & "|" & aCbo(0).Text & "|" & aAlf(8).Text
                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                '=========================================================================================



                If c > 1 Then
                    print.EsCopia = True
                Else
                    print.EsCopia = False
                End If

                'print.DocumentName = aAlf(0).Text & "-" & aAlf(2).Text & "-" & pnSerie.Text & "-" & aAlf(1).Text
                print.DocumentName = "HojaTransporte"
                vNombreDoc = print.DocumentName

                print.Imprimiendo()
                print.m_PrintDocument.Print()
                print.NuevoDocumento()
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirConsignacion(pImpreso As Short, Optional vEmail As Boolean = False)
        Dim vFiltroSQL As String = ""

        Try

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            print.CargaImpreso(pImpreso, False)

            print.Impresora = vIMPRESORA_Seleccionada


            Dim vPosi As Short = 0

            For p As Short = 0 To arrPalet.Count - 1 'HOJA PALET
                For c As Short = 1 To vIMPRESORA_NumCopias
                    vPosi = 0

                    '=========================================================================================
                    'DATOS EMPRESA            
                    '=========================================================================================
                    'Nombre Empresa|RazonSocial|Direccion|C.Postal|Población|Provincia|NIF|Telefono|Fax|E-mail
                    vVariableImpresion = fnDatosEmpresaImprimibles()
                    print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
                    '=========================================================================================





                    '=========================================================================================
                    'DATOS DOCUMENTO
                    '=========================================================================================
                    'Palet|Bultos|TotalBultos|TotalKg|Transporte|Fecha|Nº Peldido|Nº Albaran|Destinatario|Direccion destino|Poblacion destino|Observaciones
                    vVariableImpresion = arrPalet(p).Item(0).NPalet & "|" & arrBultosPalet(p) & "|" & aNum(1).Text & "|" & aNum(2).Text & "|" & pnDesTransporte.Text & "|" & aFec(0).Text & "|" & vNPedido & "|" & vNDocumento & "|" & aAlf(2).Text & "|" & aAlf(3).Text & "|" & Trim(aAlf(4).Text & " " & aAlf(5).Text) & "|Observaciones del pedido..."
                    print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                    '=========================================================================================



                    '=========================================================================================
                    'DETALLE
                    '=========================================================================================
                    Dim vContadorLineas As Short = 0 'para imprimir linea completa (con descripcion) al inicio de cada página

                    'Item|Descripcion|Nº Serie|Cantidad                    
                    For i As Short = 0 To arrPalet(p).Count - 1
                        vPosi = vPosi + 1
                        vContadorLineas = vContadorLineas + 1

                        If arrPalet(p).Item(i).LineaCompleta = True Or vContadorLineas = vConfig.LineasHojaConsignacion + 1 Then
                            If arrPalet(p).Item(i).LineaCompleta = True Then
                                vVariableImpresion = vPosi.ToString.PadLeft(3, "0") & "|" & arrPalet(p).Item(i).Descripcion & "|" & arrPalet(p).Item(i).NSerie & "|"

                                '---- D1-199 -------------
                                If arrPalet(p).Item(i).ImprimeCantidad = True Then
                                    vVariableImpresion = vVariableImpresion & arrPalet(p).Item(i).Cantidad
                                End If
                                '-------------------------
                            Else
                                vVariableImpresion = vPosi.ToString.PadLeft(3, "0") & "|" & arrPalet(p).Item(i).Descripcion & "|" & arrPalet(p).Item(i).NSerie & "|"
                            End If
                        Else
                            vVariableImpresion = vPosi.ToString.PadLeft(3, "0") & "||" & arrPalet(p).Item(i).NSerie & "|"
                        End If

                        If vContadorLineas = vConfig.LineasHojaConsignacion + 1 Then vContadorLineas = 0

                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                    Next
                    '=========================================================================================



                    If c > 1 Then
                        print.EsCopia = True
                    Else
                        print.EsCopia = False
                    End If

                    'print.DocumentName = aAlf(0).Text & "-" & aAlf(2).Text & "-" & pnSerie.Text & "-" & aAlf(1).Text
                    print.DocumentName = "HojaConsignacion"
                    vNombreDoc = print.DocumentName

                    print.Imprimiendo()
                    print.m_PrintDocument.Print()
                    print.NuevoDocumento()
                Next c 'COPIAS
            Next p 'PALETS            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirAlbaran(pImpreso As Short, Optional vEmail As Boolean = False)
        Dim vRegCab As DataRow
        Dim vSQL As String = ""

        Try

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            print.CargaImpreso(pImpreso, False)

            print.Impresora = vIMPRESORA_Seleccionada


            '=========================================================================================
            'LEER CABECERA            
            '=========================================================================================
            vSQL = "select * from [" & vCodEmpre & vAñoTabla & "CABECERA_ALBARANES] where TipoDoc='" & vNDocumento.Split("-")(0) & "' and serie='" & vNDocumento.Split("-")(1) & "' and numero='" & vNDocumento.Split("-")(2) & "'"
            vRegCab = lsTablas(Icab).LeerRegistro_GetRow(vSQL)
            If IsNothing(vRegCab) = True Then
                sbERRORES(lsTablas(Icab), Name, "[vSQL=" & vSQL & "] - " & lsTablas(Icab).ErrorDesc, False)
                MsgBox("No se ha encontrado el documento Nº '" & vNDocumento & "'.", MsgBoxStyle.Critical)
                Exit Sub
            End If
            '=========================================================================================



            For c As Short = 1 To aNum(4).Value
                '=========================================================================================
                'DATOS EMPRESA            
                '=========================================================================================
                'Nombre Empresa|Direccion|C.Postal|Población|Provincia|Telefono|Fax|E-mail|CIF
                vVariableImpresion = fnDatosEmpresaImprimibles()
                print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS CLIENTE
                '=========================================================================================
                'Codigo|Nombre|Razon social|Direccion|C.Postal|Poblacion|Provincia|NIF|FacturarA_Nombre|Telefono
                vVariableImpresion = vRegCab("cliente") & "|" & vRegCab("Nombre") & "|" & vRegCab("RazonSocial") & "|" & vRegCab("direccion") & "|" & vRegCab("cp") & "|" & vRegCab("poblacion") & "|" & vRegCab("provincia") & "|" & vRegCab("nif") & "|" & lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & vFacturarA_Filtro & "'") & "|" & vRegCab("Telefono")
                print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                'Hoja|Documento|Fecha|Nº documento|Gestor|Enviado por|Nº Pedido|Nº Proveedor|Lugar de entrega|Direccion de entrega|CP entrega|Poblacion entrega|Provincia entrega|Palets|Bultos|Reparacion
                Dim vDesDocu As String = fnLeerTipoDoc(vRegCab("TipoDoc"), True)
                vVariableImpresion = "0|" & vDesDocu & "|" & fnValidaFecha(vRegCab("fecha"), SentidoFecha.F_Leer) & "|" & vRegCab("TipoDoc") & "-" & vRegCab("serie") & "-" & vRegCab("numero") & "|" & pnDesGestor.Text & "|" & vRegCab("EnviadoPor") & "|" & vRegCab("pedido") & "||" & vRegCab("LugarEntrega") & "|" & vRegCab("DirEntrega") & "|" & vRegCab("CPEntrega") & "|" & vRegCab("PobEntrega") & "|" & vRegCab("ProvEntrega") & "|" & aNum(0).Text & "|" & aNum(1).Text & "|"

                If vConfig.SerieReparaciones = vRegCab("serie") Then vVariableImpresion = vVariableImpresion & "REPARACIÓN" 'D1-188

                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DETALLE
                '=========================================================================================
                'item|Referencia|Descripcion|Unidades|Precio|Dto|Dto2|Dto3|Importe linea|%IVA|NSerie

                Dim vItem As Short = 1
                Dim vSQL_ExentoExpedicion As String = fnSQL_ExentoExpedicion("d.referencia") & " as ExentoExpedicion"

                fnAbreTablaAux(iAux1, Idet, Name)
                vSQL = "select " & vSQL_ExentoExpedicion & ", * from [" & vCodEmpre & vAñoTabla & "DETALLE_ALBARANES] d where TipoDoc='" & vRegCab("TipoDoc") & "' and serie='" & vRegCab("serie") & "' and numero='" & vRegCab("numero") & "' order by linea"
                lsTablas(iAux1).Lector_Cargar(vSQL)
                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        vVariableImpresion = vItem.ToString.PadLeft(3, "0") & "|" & lsTablas(iAux1).Lector("referencia") & "|" & lsTablas(iAux1).Lector("descripcion")

                        '---- D1-199 ------------------
                        If lsTablas(iAux1).Lector("ExentoExpedicion") = True Then 'no imprimir cantidad
                            vVariableImpresion = vVariableImpresion & "|"
                        Else
                            vVariableImpresion = vVariableImpresion & "|" & Replace(lsTablas(iAux1).Lector("unidades"), ".", ",").ToString
                        End If
                        '------------------------------

                        vVariableImpresion = vVariableImpresion & "|||||||"

                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                        vItem = vItem + 1
                    Loop
                End If

                ' Miro  si tiene punto Verde
                'Nº Linea|Referencia|Descripcion|Unidades|Precio|%Dto|%Dto2|%Dto3|Importe línea|%IVA|Nserie
                Dim vTexto As String = ""
                Dim vSalto As Boolean = True
                For j As Short = 0 To UBound(PuntoVerde)
                    If PuntoVerde(j).Unidades <> 0 Then
                        If vSalto = True Then
                            vVariableImpresion = "||||||||||"
                            print.ImprimeGrupo("Detalle", vVariableImpresion)
                            vSalto = False
                        End If
                        vVariableImpresion = "||"
                        vVariableImpresion = vVariableImpresion + PuntoVerde(j).Descripcion + "|" 'descripcion
                        If PuntoVerde(j).Unidades <> 0 Then vTexto = Format(PuntoVerde(j).Unidades, "#,##0." & StrDup(vDecimales.Unidades, "0")) Else vTexto = ""
                        vTexto = "" '(se quita la cantidad de punto verde) 'D1-199

                        vVariableImpresion = vVariableImpresion + vTexto + "|" 'unidades

                        If PuntoVerde(j).Precio <> 0 Then vTexto = Format(PuntoVerde(j).Precio, "#,##0." & StrDup(vDecimales.Venta, "0")) Else vTexto = ""
                        vVariableImpresion = vVariableImpresion + vTexto + "|" 'precio
                        vVariableImpresion = vVariableImpresion + "||||"
                        If PuntoVerde(j).ImporteTipo <> 0 Then vTexto = Format(PuntoVerde(j).ImporteTipo, "#,##0." & StrDup(vDecimales.TotLineaVenta, "0")) Else vTexto = ""
                        vVariableImpresion = vVariableImpresion + vTexto
                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                    End If
                Next j
                '=========================================================================================

                If c > 1 Then
                    print.EsCopia = True
                Else
                    print.EsCopia = False
                End If

                print.DocumentName = vRegCab("TipoDoc") & "-" & vRegCab("serie") & "-" & vRegCab("numero")
                vNombreDoc = print.DocumentName

                print.Imprimiendo()
                print.m_PrintDocument.Print()
                print.NuevoDocumento()
            Next c 'COPIAS

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerConsignacion()
        Dim vTabla(2) As String 'LAS TRES TABLAS EN LA QUE HAY QUE BUSCAR LOS PALETS
        Dim vListaPalets As New List(Of String)
        Dim vSQL As String = ""
        Dim vTotalBultos As Short = 0 'total bultos de la expedición
        Dim vTablaDetPedido As String = "[" & vCodEmpre & vNPedido.Split("-")(0) & "DETALLE_PED_CLIENTES]"
        Dim vKg As Double = 0
        Dim vRegPeso As DataRow
        Dim vSQLKg As String = ""

        vTabla(0) = lsTablas(iEmi).Tabla_Parseada
        vTabla(1) = lsTablas(iPCo).Tabla_Parseada
        vTabla(2) = lsTablas(iCar).Tabla_Parseada ' "Select distinc palet from " & lsTablas(iCar).Tabla_Parseada & " where NPedido='" & vNPedido.Replace("-", "") & "' and NDocumento=''"

        '======================================================================
        'CARGAR LISTA CON LOS DISTINTOS PALETS
        '(LEER PALETS EN [EMISORES], [PRODUCTOS_COMERCIALES] Y [CARENADOS])
        '======================================================================
        For i As Short = 0 To vTabla.Length - 1
            Try
                fnAbreTablaAux(iAux1, iEmi, Name)

                vSQL = "select distinct palet from " & vTabla(i) & " where NPedido='" & vNPedido.Replace("-", "") & "' and NDocumento='" & vAñoDoc & vNDocumento.Replace("-", "") & "'"
                lsTablas(iAux1).Lector_Cargar(vSQL)
                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        If vListaPalets.Contains(lsTablas(iAux1).Lector("palet").ToString.PadLeft(2, "0")) = False Then 'se comprueba si el palet esta cargado en la lista 
                            vListaPalets.Add(lsTablas(iAux1).Lector("palet").ToString.PadLeft(2, "0")) 'se carga el palet en la lista
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Lectura de palets en Emisores][vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
        Next

        fnCierraTablaAux(lsTablas(iAux1))

        If vListaPalets.Count = 0 Then vListaPalets.Add("01") 'se carga el palet en la lista

        vListaPalets.Sort()

        aNum(0).Value = vListaPalets.Count
        '======================================================================



        '======================================================================
        'OBTENER LA MERCANCIA DE CADA PALET
        '(LEER REGISTROS DE CADA PALET EN [EMISORES], [PRODUCTOS_COMERCIALES] Y [CARENADOS])
        '======================================================================        
        Dim vControlLinea As String = ""

        vTotalBultos = 0

        For p As Short = 0 To vListaPalets.Count - 1 'PALET
            ReDim Preserve arrPalet(p)
            ReDim Preserve arrBultosPalet(p)

            arrPalet(p) = New List(Of strDetallePalet)

            For t As Short = 0 To vTabla.Length - 1
                Try
                    fnAbreTablaAux(iAux1, iEmi, Name)

                    vSQL = "select LPedido, NSerie, Referencia, (select count(nserie) from " & vTabla(t) & " where NPedido=e.NPedido and LPedido=e.LPedido and NDocumento=e.NDocumento and Palet=e.Palet) as cantidad, (select Descripcion from " & vTablaDetPedido & " where año=SUBSTRING(e.NPedido,1,4) and Numero=SUBSTRING(e.NPedido,8,6) and Serie=SUBSTRING(e.NPedido,5,3) and Linea=e.LPedido) as descripcion, palet from " & vTabla(t) & " e where NPedido='" & vNPedido.Replace("-", "") & "' and NDocumento='" & vAñoDoc & vNDocumento.Replace("-", "") & "' and Palet='" & SDbl(vListaPalets(p)) & "' ORDER BY LPedido"
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            vTotalBultos = vTotalBultos + 1
                            arrBultosPalet(p) = arrBultosPalet(p) + 1 'bultos del palet

                            With vLineaPalet
                                .NPalet = p + 1 & "  de  " & vListaPalets.Count
                                .Descripcion = lsTablas(iAux1).Lector("Descripcion")
                                .NSerie = lsTablas(iAux1).Lector("NSerie")
                                .Cantidad = SDbl(lsTablas(iAux1).Lector("cantidad"))
                                .ImprimeCantidad = True

                                .LineaCompleta = False
                                If lsTablas(iAux1).Lector("LPedido").ToString & "_" & p + 1 <> vControlLinea Then
                                    .LineaCompleta = True
                                    vControlLinea = lsTablas(iAux1).Lector("LPedido").ToString & "_" & p + 1
                                End If
                            End With

                            arrPalet(p).Add(vLineaPalet)

                            '---- Buscar peso de la referencia -------------------------
                            '(para acumular los kg)
                            Try
                                vSQLKg = "select PesoArticulo, PesoEmbalaje from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & lsTablas(iAux1).Lector("referencia") & "'"
                                vRegPeso = lsTablas(iArt).LeerRegistro_GetRow(vSQLKg)
                                If IsNothing(vRegPeso) = False Then
                                    vKg = vKg + vRegPeso("PesoArticulo") + vRegPeso("PesoEmbalaje")
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[vSQLKg=" & vSQLKg & "] - " & ex.ToString, False)
                            End Try

                            vRegPeso = Nothing
                            '-----------------------------------------------------------
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Lectura de palets en Emisores][vSQL=" & vSQL & "] - " & ex.ToString)
                End Try

                lsTablas(iAux1).Lector_Cerrar()
            Next t 'TABLA            

            fnCierraTablaAux(lsTablas(iAux1))
        Next 'PALET
        '======================================================================



        '======================================================================
        'Añadir al último palet las referencias que no llevan RFID
        '======================================================================
        Try
            '---- controlar si hay palet -----------
            '(no haria falta. Siempre viene el indice 0 aunque sea sin lineas)
            If IsNothing(arrPalet) = True Then
                ReDim Preserve arrPalet(0)
                ReDim Preserve arrBultosPalet(0)

                arrPalet(0) = New List(Of strDetallePalet)
            End If
            '----------------------------------------

            Dim vIndexPalet As Short = arrPalet.Count - 1
            Dim vAliasDet As String = "d"
            Dim vSQLTipoProducto As String = fnSQLTipoSubTipoArticulo(vAliasDet & ".referencia")
            Dim vFiltroTipoProducto As String = "(" & vSQLTipoProducto & "<>'" & strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros & "' AND " & vSQLTipoProducto & "<>'" & strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros & "' AND " & vSQLTipoProducto & "<>'" & strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado & "')"
            Dim vSQLCantidadPreparada As String = fnSQLCantidadPreparada(vNPedido.Split("-")(0) & vNPedido.Split("-")(1) & vNPedido.Split("-")(2), vAliasDet)
            '---- D1-199 ---------
            Dim vSQL_ExentoExpedicion As String = fnSQL_ExentoExpedicion(vAliasDet & ".referencia") & " as ExentoExpedicion"
            '---------------------

            fnAbreTablaAux(iAux1, iDPCli, Name)

            vSQL = "select referencia, descripcion, unidades, CantPrep, " & vSQLCantidadPreparada & " as NSeriesPrep, " & vSQL_ExentoExpedicion & " FROM " & vTablaDetPedido & " " & vAliasDet & " where AÑO='" & vNPedido.Split("-")(0) & "' AND SERIE='" & vNPedido.Split("-")(1) & "' AND NUMERO='" & vNPedido.Split("-")(2) & "' AND " & vFiltroTipoProducto & " AND (" & vSQLCantidadPreparada & ">0 OR CantPrep>0) ORDER BY Linea"
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    '---- D1-199 ---------
                    'vTotalBultos = vTotalBultos + 1
                    'arrBultosPalet(vIndexPalet) = arrBultosPalet(vIndexPalet) + 1 'bultos del palet

                    If lsTablas(iAux1).Lector("ExentoExpedicion") = True Then
                        vLineaPalet.ImprimeCantidad = False
                    Else
                        vLineaPalet.ImprimeCantidad = True
                        vTotalBultos = vTotalBultos + 1
                        arrBultosPalet(vIndexPalet) = arrBultosPalet(vIndexPalet) + 1 'bultos del palet
                    End If
                    '--------------------

                    With vLineaPalet
                        .NPalet = vIndexPalet + 1 & "  de  " & vListaPalets.Count
                        .Descripcion = lsTablas(iAux1).Lector("Descripcion")
                        .NSerie = ""
                        .Cantidad = SDbl(lsTablas(iAux1).Lector("unidades"))
                        .LineaCompleta = True
                    End With

                    arrPalet(vIndexPalet).Add(vLineaPalet)

                    '---- Buscar peso de la referencia -------------------------
                    '(para acumular los kg)
                    Try
                        vSQLKg = "Select PesoArticulo, PesoEmbalaje from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & lsTablas(iAux1).Lector("referencia") & "'"
                        vRegPeso = lsTablas(iArt).LeerRegistro_GetRow(vSQLKg)
                        If IsNothing(vRegPeso) = False Then
                            vKg = vKg + vRegPeso("PesoArticulo") + vRegPeso("PesoEmbalaje")
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQLKg=" & vSQLKg & "] - " & ex.ToString, False)
                    End Try

                    vRegPeso = Nothing
                    '-----------------------------------------------------------
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Lectura de referencias sin RFID][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '======================================================================



        aNum(1).Value = vTotalBultos
        aNum(2).Value = vKg

    End Sub

    Private Sub sbCargarIVAS(pFecha As String, ByVal pPais As String)
        Dim i As Short = 1

        Try

            If vFecAnt(1) < fnValidaFecha(pFecha, SentidoFecha.F_Grabar) Then 'IVAS actuales                
                '---- CARGAR IVAS ACTUALES ------------------------
                fnAbreTablaAux(iAux1, iIVA, Me.Name)
                '*lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "", "IVA DESC")
                lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "Pais='" & pPais & "'", "IVA DESC")
                Do Until lsTablas(iAux1).Lector.Read = False
                    vIVA(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("iva")
                    vREC(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("rec")

                    vPIVA(i) = lsTablas(iAux1).Lector("iva")
                    vPREC(i) = lsTablas(iAux1).Lector("rec")

                    i = i + 1
                Loop
                lsTablas(iAux1).Lector_Cerrar()
                '--------------------------------------------------
            Else 'CARGAR IVAS ANTERIORES
                For i = 1 To vIVA.Length - 1
                    vIVA(i) = vIVAAnt(i)
                    vREC(i) = vRECAnt(i)

                    vPIVA(i) = vPIVAAnt(i)
                    vPREC(i) = vPRECAnt(i)
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



End Class