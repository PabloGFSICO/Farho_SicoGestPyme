Public Class frmAbonoReparacion
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vNumerador As String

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

    Dim PuntoVerde(0) As TipoVerde
    Dim vLetraSerie As String = ""
    Dim vNDocumento As String = ""

    Private Structure strCabeceraAlbaran
        Dim Serie As String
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

    Private Sub frmImportaalbaranes_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)

        aAlf(vIndice).SelectionStart_Texto = 0

        Select Case vIndice
            Case 0 'tipo documento
                Application.DoEvents()
                pnTipoDoc.Left = 19
        End Select

    End Sub


    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 3 'tramitado por
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sbLeerOperario()
                        aAlf(vIndice).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Tipo
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "D"

                pnDesDoc.Text = fnLeerTipoDoc(aAlf(vIndice).Text)

                '---- poner Serie por defecto ------------------
                aAlf(1).Text = "001"
                sbLeerNumerador(aAlf(0).Text, aAlf(1).Text)
                '-----------------------------------------------

                pnTipoDoc.Left = pnTipoDoc.Width * -1



            Case 1 'serie                                                
                If aAlf(vIndice).FocoSiguiente <> aAlf(2).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "001"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                sbLeerNumerador(aAlf(0).Text, aAlf(vIndice).Text)



            Case 2 'Numero
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")



            Case 3 'tramitado por
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                sbLeerOperario()
        End Select

    End Sub
#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Impresora


                Case 2 'Fin                    
                    Me.Close()
                    Exit Sub
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'grabar
                    '=========================================================================
                    'COMPROBAR DATOS OBLIGATORIOS
                    '=========================================================================
                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir 'Tipo Documento'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).Text = "" Then
                        MsgBox("Introducir 'Serie'.", MsgBoxStyle.Exclamation)
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aAlf(2).Text = "" Then
                        MsgBox("Falta 'Nº documento'.", MsgBoxStyle.Exclamation)
                        aAlf(2).Focus()
                        Exit Sub
                    End If

                    If aAlf(3).Text = "" Then
                        MsgBox("Falta 'Tramitado por'.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If
                    '=========================================================================

                    If MsgBox("¿Crear abono de las reparaciones seleccionadas?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando...", False)

                    Try

                        fnCrearAlbaran()

                        If vNDocumento <> "" Then
                            '====================================================================================================
                            'ACTUALIZAR ESTADO DE LA REPARACIÓN
                            '====================================================================================================
                            Dim vNReparaciones() As String = pnNReparacion.Tag.ToString.Split("|")
                            Dim vFiltroWHERE As String = ""

                            '---- crear el filtro ----------------
                            For r As Short = 0 To vNReparaciones.Length - 1
                                If vFiltroWHERE <> "" Then vFiltroWHERE = vFiltroWHERE & " OR "
                                vFiltroWHERE = vFiltroWHERE & "Numero_Reparacion='" & vNReparaciones(r) & "'"
                            Next
                            '-------------------------------------

                            fnUPDATE_Registro(iRep, "DocAbono='" & vNDocumento & "' WHERE " & vFiltroWHERE)
                            '====================================================================================================

                            vTraspasa = vNDocumento

                            Me.Close()
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando albaran] - " & ex.ToString)
                    End Try

                    sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)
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

            pnTipoDoc.Left = pnTipoDoc.Width * -1

            If vTraspasa.Split("|").Length > 1 Then
                pnNReparacion.Text = "(Varias)"
                pnNReparacion.Tag = vTraspasa
            Else
                pnNReparacion.Text = vTraspasa
                pnNReparacion.Tag = vTraspasa
            End If

            pnCliente.Text = vTraspasa1
            vTraspasa = ""
            vTraspasa1 = ""

            aFec(0).Text = Now.ToString("dd/MM/yyyy")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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



#Region "FUNCIONES"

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

            vDatosCabeceraDOC.Serie = aAlf(1).Text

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
            Dim vCampoTipo As String = ""
            vLetraSerie = lsTablas(iNDocE).Fila("letra")

            Select Case aAlf(0).Text
                Case "A"
                    vNumero = (lsTablas(iNDocE).Fila("UltNumA") + 1).ToString.PadLeft(6, "0")
                    vCampoTipo = "[UltNumA]"

                Case "D"
                    vNumero = (lsTablas(iNDocE).Fila("UltNumD") + 1).ToString.PadLeft(6, "0")
                    vCampoTipo = "[UltNumD]"

                Case "R"
                    vNumero = (lsTablas(iNDocE).Fila("UltNumR") + 1).ToString.PadLeft(6, "0")
                    vCampoTipo = "[UltNumR]"
            End Select

            Do Until IsNothing(lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "TipoDoc='" & aAlf(0).Text & "' AND Serie='" & vDatosCabeceraDOC.Serie & "' AND Numero='" & vNumero & "'"))
                vNumero = (vNumero + 1).ToString.PadLeft(6, "0")
            Loop
            '=============================================================================================



            '=============================================================================================
            'ACTUALIZAR NUMERADOR
            '=============================================================================================
            vSQL = "UPDATE " & lsTablas(iNDocE).Tabla_Parseada & " SET " & vCampoTipo & "='" & vNumero & "' WHERE Serie='" & vDatosCabeceraDOC.Serie & "'"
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

    Private Function fnCrearAlbaran() As Boolean
        Dim vNumero As String = ""

        fnCrearAlbaran = False



        sbCargarIVAS(Now.Date)



        '==================================================================
        'LEER NUMERADOR
        '==================================================================
        Try
            Do
                vNumero = fnActualizarNumerador()
                If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' and serie='" & vDatosCabeceraDOC.Serie & "' and Numero='" & vNumero & "'") = False Then Exit Do 'repetir si existe el numero
            Loop
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Leyendo numerador] - " & ex.ToString)
        End Try

        If vNumero = "" Then
            MsgBox("Error al leer numero de documento." & vbCrLf & vbCrLf & "No se pudo generar el abono.", MsgBoxStyle.Critical)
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
        vNDocumento = ""
        Try
            If vGrabarCabecera = True Then
                If fnGrabarCabecera(vNumero) = True Then
                    vNDocumento = aAlf(0).Text & "-" & vDatosCabeceraDOC.Serie & "-" & vNumero '(TipoDoc-Serie-Numero) se guarda el numero de albaran, para abrirlo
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
        Dim vFacturado As String = "S"
        Try
            If aAlf(0).Text = "A" Then vFacturado = "N"

            lsTablas(Icab).AddNew()
            lsTablas(Icab).Fila("Facturado") = vFacturado
            lsTablas(Icab).Fila("TipoDoc") = aAlf(0).Text
            lsTablas(Icab).Fila("Serie") = vDatosCabeceraDOC.Serie
            lsTablas(Icab).Fila("LetraSerie") = vLetraSerie
            lsTablas(Icab).Fila("Numero") = pNumero
            lsTablas(Icab).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(Icab).Fila("Cliente") = vDatosCabeceraDOC.CodCli
            lsTablas(Icab).Fila("Vendedor") = aAlf(3).Text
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

            If vFacturado = "S" Then
                lsTablas(Icab).Fila("Factura") = IIf(aAlf(0).Text = "D", "A", "R")
                lsTablas(Icab).Fila("SerieFac") = vDatosCabeceraDOC.Serie
                lsTablas(Icab).Fila("Letra_SerieFac") = vLetraSerie
                lsTablas(Icab).Fila("NFactura") = pNumero
                lsTablas(Icab).Fila("FechaFactura") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            End If

            lsTablas(Icab).Fila("Nombre") = vDatosCabeceraDOC.Nombre
            lsTablas(Icab).Fila("RazonSocial") = vDatosCabeceraDOC.RazonSocial
            lsTablas(Icab).Fila("Direccion") = vDatosCabeceraDOC.Direccion
            lsTablas(Icab).Fila("CP") = vDatosCabeceraDOC.CP
            lsTablas(Icab).Fila("Poblacion") = vDatosCabeceraDOC.Poblacion
            lsTablas(Icab).Fila("Provincia") = vDatosCabeceraDOC.Provincia
            lsTablas(Icab).Fila("NIF") = vDatosCabeceraDOC.NIF
            lsTablas(Icab).Fila("telefono") = vDatosCabeceraDOC.Telefono
            lsTablas(Icab).Fila("FPago") = vDatosCabeceraDOC.FPago
            lsTablas(Icab).Fila("Dia1") = ""
            lsTablas(Icab).Fila("Dia2") = ""
            lsTablas(Icab).Fila("Dia3") = ""
            lsTablas(Icab).Fila("EnviadoPor") = "" 'descripcion agencia transporte
            lsTablas(Icab).Fila("LugarEntrega") = ""
            lsTablas(Icab).Fila("DirEntrega") = ""
            lsTablas(Icab).Fila("PobEntrega") = ""
            lsTablas(Icab).Fila("CPEntrega") = ""
            lsTablas(Icab).Fila("ProvEntrega") = ""
            lsTablas(Icab).Fila("Pedido") = ""
            lsTablas(Icab).Fila("Rec") = vDatosCabeceraDOC.RecEq
            lsTablas(Icab).Fila("Impo_Reclica") = vDatosCabeceraDOC.TotalResiduos
            lsTablas(Icab).Fila("Impo_Acumula") = vDatosCabeceraDOC.TotalAcumula
            lsTablas(Icab).Fila("FechaMod") = fnValidaFecha(Now.Date, SentidoFecha.F_Grabar)
            lsTablas(Icab).Fila("HoraMod") = Now.ToString("HH:mm")
            lsTablas(Icab).Fila("Numero_Interno") = ""
            lsTablas(Icab).Fila("PreFacturado") = False
            lsTablas(Icab).Fila("VendedorCli") = vDatosCabeceraDOC.VendedorCli
            lsTablas(Icab).Fila("Pais") = "ES" ' Pongo por defecto españa
            lsTablas(Icab).Fila("UsarIvaPais") = False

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

    Private Function fnGrabarDetalleAlbaran(pNumero As String) As Boolean
        Dim vReg As DataRow
        Dim vRegCli As DataRow
        Dim vSQL As String = ""
        Dim vReferencia As String = ""
        Dim vLinea As Integer = 100



        fnGrabarDetalleAlbaran = False



        '===================================================================
        'LEER REPARACION
        '===================================================================
        Dim vNReparaciones() As String = pnNReparacion.Tag.ToString.Split("|")

        For r As Short = 0 To vNReparaciones.Length - 1
            Try

                vSQL = "select * FROM " & lsTablas(iRep).Tabla_Parseada & " WHERE Numero_Reparacion='" & vNReparaciones(r) & "'"
                vReg = lsTablas(iRep).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = True Then
                    MsgBox("No se ha encontrado la reparación Nº: '" & vNReparaciones(r) & "'.", MsgBoxStyle.Critical)
                    Exit Function
                End If

                vReferencia = vReg("referencia")

                '---- Guardamos datos para grabar en cabecera del albaran -----------
                If r = 0 Then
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
                        .FPago = "FC"
                        .Su_Pedido = ""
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
                End If
                '--------------------------------------------------------------------

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Leer reparacion][vSQL=" & vSQL & "] - " & ex.ToString)
            End Try
            '===================================================================



            '===================================================================
            'LEER REGISTRO DEL CLIENTE
            '(para sacar Dto, Rec.Eq, direccion de albaranes)
            '===================================================================
            Dim vExentoReciclaje As Boolean = True
            vSQL = "select codigo,dto,RecEq,Plataforma,ExentoReciclaje,Vendedor from " & lsTablas(iCli).Tabla_Parseada & " where codigo='" & vDatosCabeceraDOC.CodCli & "'"
            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(vSQL)
            If IsNothing(vRegCli) = True Then
                MsgBox("Error al leer datos del cliente.", MsgBoxStyle.Critical)
                Exit Function
            End If

            If r = 0 Then
                vExentoReciclaje = vRegCli("ExentoReciclaje")
                vDatosCabeceraDOC.Plataforma = vRegCli("plataforma")
                vDatosCabeceraDOC.Dto = vRegCli("dto")
                vDatosCabeceraDOC.RecEq = vRegCli("RecEq")
                vDatosCabeceraDOC.VendedorCli = vRegCli("Vendedor")

                '---- comprobar si tiene direccion de albaranes ------------
                Dim vTipo As String = "F" 'facturas
                If aAlf(0).Text = "A" Then vTipo = "A" 'albaranes

                vSQL = "SELECT * FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & vRegCli("codigo") & "' and Tipo='" & vTipo & "'"
                vRegCli = lsTablas(iDir).LeerRegistro_GetRow(vSQL)
                If IsNothing(vRegCli) = False Then
                    vDatosCabeceraDOC.RazonSocial = vRegCli("RazonSocial")
                    vDatosCabeceraDOC.Direccion = vRegCli("Direccion")
                    vDatosCabeceraDOC.CP = vRegCli("CP")
                    vDatosCabeceraDOC.Poblacion = vRegCli("Poblacion")
                    vDatosCabeceraDOC.Provincia = vRegCli("Provincia")
                End If
                '-----------------------------------------------------------
            End If
            '===================================================================



            '===================================================================
            'LEER referencia de la reparacion (para grabar DETALLE)
            '===================================================================        
            'Dim vTablaDet As String = "[" & vCodEmpre & vNPedido.Split("-")(0) & "DETALLE_PED_CLIENTES]"

            Try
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

                    vSQL = "select Tipo,SubTipo,iva,escandallo,Reciclaje,Acumula from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & vReferencia & "'"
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
                'GRABAR DETALLE
                '============================================================================================
                If fnGrabarLineaAlbaran(pNumero, vLinea, vReferencia, vCodIVA, vEscandallo, vCantidadPreparada, vImpResi, vImpAcu, vNReparaciones(r)) = True Then 'GRABAR DETALLE ALBARAN          

                    fnGrabarDetalleAlbaran = True

                    'vDatosCabeceraDOC.TotalNeto = vDatosCabeceraDOC.TotalNeto + lsTablas(iAux1).Lector("TotalLinea")

                    '==============================================================================================
                    'ACUMULAR TOTAL LINEA EN BASE IMPONIBLE
                    '==============================================================================================
                    'If vDatosCabeceraDOC.RecEq <> "0" Then '0=exento IVA
                    '    For i As Short = 1 To 3
                    '        If vPIVA(i) = vIVA(vCodIVA) Then '%iva                        
                    '            vDatosCabeceraDOC.Base(i) = vDatosCabeceraDOC.Base(i) + lsTablas(iAux1).Lector("TotalLinea")
                    '        End If
                    '    Next
                    'End If
                    '==============================================================================================



                    '==============================================================================================
                    'ACUMULAR RECICLAJE
                    '==============================================================================================
                    If vExentoReciclaje = False Then
                        Try
                            If vCodReciclaje <> "" Then
                                SbCalcula_Residuos(1, PuntoVerde, vCodReciclaje, "", vImpResi, True, False, vVaciaReciclaje)
                                vVaciaReciclaje = False
                                vDatosCabeceraDOC.TotalResiduos = SumaReciclaje
                            End If

                            If vCodAcumula <> "" Then
                                SbCalcula_Residuos(1, PuntoVerde, "", vCodAcumula, vImpAcu, False, True, vVaciaReciclaje)
                                vVaciaReciclaje = False
                                vDatosCabeceraDOC.TotalAcumula = SumaReciclaje
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Acumular reciclaje] - " & ex.ToString)
                        End Try
                    End If
                    '==============================================================================================



                    ''==============================================================================================
                    ''ASIGNAR NDOCUMENTO A NSERIE DE PRODUCTO
                    ''==============================================================================================
                    'Try
                    '    If vActualizarTablaNSerie = True Then
                    '        If fnActualizarAsignacionNSerie("NDocumento='" & Year(Now.Date) & "B" & vDatosCabeceraDOC.Serie & pNumero & "',LDocumento=" & vLinea, "NPedido='" & lsTablas(iAux1).Lector("año") & lsTablas(iAux1).Lector("serie") & lsTablas(iAux1).Lector("numero") & "' and LPedido=" & lsTablas(iAux1).Lector("linea")) = False Then
                    '            sbGrabarSicoLog(Name, "Error al grabar Asignacion documento venta en NSerie.", "[NDocumento=" & Year(Now.Date) & "B" & vDatosCabeceraDOC.Serie & pNumero & "][LDocumento=" & vLinea & "]")
                    '        End If
                    '    End If
                    'Catch ex As Exception
                    '    sbOnERROR(Name, ex.Message, "[Asignar NDocumento a NSerie de producto][vSQL=" & vSQL & "] - " & ex.ToString)
                    'End Try
                    ''==============================================================================================

                    vLinea = vLinea + 100
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Leer detalle pedido][vSQL=" & vSQL & "] - " & ex.ToString)
            End Try
            '(Fin GRABAR DETALLE)
            '============================================================================================
        Next

    End Function

    Private Function fnGrabarLineaAlbaran(pNumero As String, pLinea As Long, pReferencia As String, pCodIVA As Short, pEscandallo As Boolean, pCantidadPreparada As Double, pImpResiduo As Double, pImpAcumula As Double, pNReparacion As String) As Boolean
        Dim vVSQL As String = ""

        fnGrabarLineaAlbaran = False



        '=================================================================================================
        'CALCULAR EL NETO UNITARIO DE LA LINEA 
        '=================================================================================================
        Dim vImpNetoUni As Double = 0

        'Try

        '    vImpNetoUni = fnCalcularNetoUnitario(pDatosPedido("precio"), pDatosPedido("dto"), pDatosPedido("dto2"), pDatosPedido("dto3"))

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try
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
                                                          VALUES('" & aAlf(0).Text & "'," & 'TipoDoc
                                                                "'" & vDatosCabeceraDOC.Serie & "'," & 'Serie
                                                                "'" & vLetraSerie & "'," & 'LetraSerie
                                                                "'" & pNumero & "'," & 'Numero
                                                                "'" & pLinea & "'," & 'Linea
                                                                "'" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "'," & 'Fecha
                                                                "'" & vDatosCabeceraDOC.CodCli & "'," & 'Cliente
                                                                "'" & pReferencia & "'," & 'Referencia
                                                                "'" & lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "referencia='" & pReferencia & "'") & "'," & 'Descripcion
                                                                "'1'," & 'Unidades
                                                                "'0'," & 'Precio
                                                                "'0'," & 'Dto
                                                                "'0'," & 'Dto2
                                                                "'0'," & 'Dto3
                                                                "'" & Replace(vImpNetoUni, ",", ".") & "'," & 'NetoUnitario
                                                                "'0'," & 'TotalLinea
                                                                "'" & vIVA(pCodIVA) & "'," & 'IVA
                                                                "'" & vConfig.AlmacenDef & "'," & 'Almacen
                                                                "'0'," & 'Etiqueta
                                                                "'" & Replace(pImpResiduo, ",", ".") & "'," & 'Impo_Recicla
                                                                "'" & Replace(pImpAcumula, ",", ".") & "'," & 'Impo_Acumula
                                                                "'" & pEscandallo & "'," & 'Escandallo
                                                                "'False'," & 'Trazabilidad
                                                                "''," & 'Lote
                                                                "'0'," & 'FechaCaducidad
                                                                "''," & 'AnoPedido
                                                                "''," & 'serie-NumPedido
                                                                "'0'," & 'LineaPedido
                                                                "'" & pNReparacion & "'," & 'NReparacion
                                                                "''," & 'Numero_Interno
                                                                "'')" 'Almacen deposito
            If lsTablas(Idet).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Idet), Name, "[vSQL=" & vSQL & "] - " & lsTablas(Idet).ErrorDesc, False)
                MsgBox("Error al grabar línea del abono.", MsgBoxStyle.Critical)
            Else
                fnGrabarLineaAlbaran = True
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabar linea abono][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

#End Region



#Region "PROCEDIMIENTOS"

    Private Sub sbCargarIVAS(pFecha As String)
        Dim i As Short = 1

        Try

            If vFecAnt(1) < fnValidaFecha(pFecha, SentidoFecha.F_Grabar) Then 'IVAS actuales                
                '---- CARGAR IVAS ACTUALES ------------------------
                fnAbreTablaAux(iAux1, iIVA, Me.Name)
                'lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "", "IVA DESC")
                lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "Pais='ES'", "IVA DESC")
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
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerNumerador(pTipoDoc As String, pSerie As String)

        vNumerador = ""
        If pSerie = "" Then Exit Sub
        pSerie = pSerie.PadLeft(aAlf(1).MaxLength, "0")
        aAlf(2).Text = pSerie

        Try
            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(2).Text & "'") = True Then
                pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
                pnTipoDoc.Tag = lsTablas(iNDocE).Fila("id")

                Select Case pTipoDoc   'aAlf(0).Text
                    Case "A" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumA") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                    Case "B" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumB") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                    Case "C" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumC") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                    Case "D" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumD") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                    Case "E", "F" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumF") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                    Case "T" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumT") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                    Case "R" : aAlf(2).Text = (lsTablas(iNDocE).Fila("UltNumR") + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
                End Select
                vNumerador = aAlf(2).Text
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    MsgBox("No hay numeradores para esta << SERIE >>.", MsgBoxStyle.Information)
                    aAlf(1).Text = ""
                    aAlf(2).Text = ""
                    aAlf(1).Focus()
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbLeerOperario()

        Try

            aAlf(3).Text = aAlf(3).Text.PadLeft(aAlf(3).MaxLength, "0")
            pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(3).Text & "'")
            If lsTablas(iVen).Status = 4 Then
                aAlf(3).Text = ""
                pnDesGestor.Text = ""
                aAlf(3).Focus() : Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region


End Class