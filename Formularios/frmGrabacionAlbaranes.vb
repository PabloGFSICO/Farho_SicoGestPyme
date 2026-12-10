
Public Class frmGrabacionAlbaranes

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 4
    Dim vAMenu As Short = 1
    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL1 As String
    Dim vReg As DataRow
    Dim vGrabar As Boolean = True
    Dim vValorado As Boolean = True 'albaran valorado
    Dim PuntoVerde(0) As TipoVerde
    Dim vIVA(9) As Double '(codigo IVA) = %IVA
    Dim vREC(9) As Double '(codigo IVA) = %Rec
    Dim vIVAAnt(9) As Double 'IVA anteriores
    Dim vRECAnt(9) As Double 'REC anteriores
    Dim vFecAnt(9) As Integer 'Fecha Fin IVA anterior

    Dim vRegAux As Data.DataRow
    Dim vRegCli As Data.DataRow
    Dim vRegArt As Data.DataRow
    Dim vLineaInsertada As Boolean = False
    Dim vNLinea As Integer = 0
    Dim vNumerador As String
    Dim vAlmacenDeposito As String = ""

    'Dim vNombreDoc As String = "" 'Nombre del archivo PDF para guardar en archivo documental o enviar por e-mail
    Dim vCodCliDtoRef As String
    Dim vCliePlataforma As Boolean = False
    Dim vFacturarA As String = ""
    Dim vFacturarA_Nombre As String = ""
    Dim ImprimirReferenciaCliente As Boolean
    Dim vTextoMoneda As String = "€"
    Dim vCadenaAlmacenes As String
    Dim vNumInterno As String = ""
    Dim vNumInternoLeido As String = ""
    Dim TestArray() As String
    Dim vNumeroProveedor As String = ""
    Dim vExcandalloCliente As Boolean = False
    Dim vCantiEscanda As Double = 0
    Dim vTexto As String
    Dim Cargatotales As Boolean = False
    Dim vDocudocumental As String = ""
    Dim vTitudocumental As String = ""
    Dim vReferenciaCliente, vDescriRefCliente As String
    Dim VcantidadEscandallo As Integer
    Dim vDocDebitos As String
    Dim vTipoDocu As String
    Dim vTiempoDoc As Single = 0
    Dim vExisteFactura As Boolean
    Dim vActualizaDocuModificado As Boolean
    '=======================================================================================
    'Declaracion de los arrays para los controles 
    '=======================================================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '=======================================================================================

    '=======================================================================================
    'Declaraciones para Grid
    '=======================================================================================
    Dim vCargandoGrid As Boolean = False
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    '---- Indices de columnas -----------------------
    Dim vCRef As Short = 1 'Columna Referencia
    Dim vCDes As Short = 2 'Columna Descripción
    Dim vCAl As Short = 3 'Columna Almacen
    Dim vCCan As Short = 4 'Columna Cantidad
    Dim vCPre As Short = 5 'Columna Precio Venta
    Dim vCDto As Short = 6 'Columna %dto
    Dim vCDto2 As Short = 7 'Columna %dto
    Dim vCDto3 As Short = 8 'Columna %dto
    Dim vCNet As Short = 9 'Columna Neto
    Dim vCImp As Short = 10 'Columna Importe
    Dim vCEti As Short = 11 'Columna Etiqueta
    Dim vCIVA As Short = 12 'Columna %IVA
    Dim vCNLin As Short = 13 'Columna Nº linea
    Dim vCId As Short = 14 'Columna Id
    Dim vCMDes As Short = 15 'Columna Modificar Descripcion    
    Dim vCEsc As Short = 16 'Columna Escandallo
    Dim vCTra As Short = 17 'Columna Trazabilidad    
    Dim vCLot As Short = 18 'Columna Lote
    Dim vCFCad As Short = 19 'Columna F.Caducidad
    Dim vCRes As Short = 20  'Colunna residuos
    Dim vCResAcu As Short = 21 'Colunna Acumulados
    Dim vCAPed As Short = 22 'Columna año pedido
    Dim vCNPed As Short = 23 'Columna nº pedido (Serie-Numero)
    Dim vCLPed As Short = 24 'columna línea pedido
    Dim vCNRep As Short = 25 'columna Nº reparacion
    '------------------------------------------------

    '---- Indices de los controles ------------------
    'Alf
    Dim vIdxRef As Short = 0 'Referencia
    Dim vIdxDes As Short = 1 'Descripción
    Dim vIdxAl As Short = 2 'Almacen

    'Numericos
    Dim vIdxCan As Short = 0 'Cantidad
    Dim vIdxPre As Short = 1 'Precio Venta
    Dim vIdxDto As Short = 2 '%Dto
    Dim vIdxDto2 As Short = 3 '%Dto
    Dim vIdxDto3 As Short = 4 '%Dto
    Dim vIdxNet As Short = 5 'Importe Neto
    Dim vIdxImp As Short = 6 'Total Linea
    Dim vIdxEti As Short = 7 '
    Dim vIdxIVA As Short = 8 '%IVA
    '-------------------------------------------------------    
    '=======================================================================================

    '================================================
    'Declaraciones para Grid Ultimos Precios
    '================================================    
    Dim CGridUP As New SicoClasesNET2013.clsGrid()
    Dim vCAlbar As Integer = 0 'Columna Albaran
    Dim vCFecUP As Integer = 1 'Columna Fecha
    Dim vCDtoUP As Integer = 2 'Columna %Dto
    Dim vCPreUP As Integer = 3 'Columna Precio
    '================================================

    '================================================
    'Declaraciones para Grid de 'Stock'
    '================================================    
    Dim vCCodAl As Integer = 0 'Columna Código Almacén
    Dim vCAlSt As Integer = 1 'Columna Almacén
    Dim vCAU As Integer = 2 'Columna Stock actual (Unidades)
    '================================================

    Dim vPIVA(9) As Double '%IVAS ordenados descendente 
    Dim vPREC(9) As Double '%REC 
    Dim vPIVAAnt(9) As Double 'IVA anteriores ordenados descendente  
    Dim vPRECAnt(9) As Double 'IVA anteriores ordenados descendente  

    Dim vDatosEntrega(4) As String

    Dim vReparacion As Boolean = False 'indica si el albaran es de reparación (para imprimir "Reparación").

    Dim bLoad As Boolean = False
    Dim bLeyendo As Boolean = False

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            'AddHandler AlfG.Enter, AddressOf Me.aAlfG_SicoText_Enter
            AddHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_GotFocus
            AddHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.KeyDown, AddressOf Me.aNumG_KeyDown
            AddHandler NumG.Leave, AddressOf Me.aNumG_SicoText_Leave
            AddHandler NumG.SicoText_OnLostFocus, AddressOf Me.aNumG_SicoText_OnLostFocus
            AddHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        aBtnG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnG", Me)
        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            AddHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            RemoveHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            RemoveHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            'RemoveHandler AlfG.Enter, AddressOf Me.aAlfG_SicoText_Enter
            RemoveHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_GotFocus
            RemoveHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            RemoveHandler NumG.KeyDown, AddressOf Me.aNumG_KeyDown
            RemoveHandler NumG.Leave, AddressOf Me.aNumG_SicoText_Leave
            RemoveHandler NumG.SicoText_OnLostFocus, AddressOf Me.aNumG_SicoText_OnLostFocus
            RemoveHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            RemoveHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

    End Sub

#End Region

#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Tipo documento
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)

                Case 13
                    If aAlf(14).Text = "FC" Then aAlf(14).TabStop = False

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try
            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()



                Case Keys.PageDown
                    sbSiguiente()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.aAlf_SicoText_KeyPress

        vIndice = aAlf.Index(sender)
        Select Case vIndice
            Case 0
                'If e.KeyChar = ChrW(25) Then
                'AbreForm(frmCompruebareferencias, True)
                'frmCompruebareferencias.Dispose()
                'aAlf(0).Focus()
                'Exit Sub
                'end If
                If e.KeyChar = ChrW(25) Then
                    AbreForm(frmsegualba, True)
                    frmsegualba.Dispose()
                    aAlf(0).Focus()
                    Exit Sub
                End If


        End Select

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'BUSCA DOCUMENTO POR CLIENTE
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBuscaAlbaran, True)
                    frmBuscaAlbaran.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa & vTraspasa1 & vTraspasa2 <> "" Then
                        aAlf(0).Text = vTraspasa 'tipo documento
                        aAlf(2).Text = vTraspasa1 'serie
                        aAlf(1).Text = vTraspasa2 'numero

                        vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""
                        '============================================================================================================
                        'LEER DOCUMENTO
                        '============================================================================================================
                        If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = False Then
                            aAlf(0).Tag = "NO"
                            vExisteFactura = False
                            Exit Sub
                        Else
                            sbLeer()
                            aFec(0).Focus()
                        End If
                        '============================================================================================================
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
                            'sbControlAlfCliente(True)
                            sbActivarCamposCliente(True)
                            aAlf(5).Focus()
                        Else
                            'sbControlAlfCliente(False)
                            sbActivarCamposCliente(False)
                            aAlf(4).Focus() 'VENDEDOR
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 4 'Gestor
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfG(vIdxRef).Focus()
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
                            aAlf(16).Text = vDataRow("telefono").ToString.Trim
                            vTraspasa = ""
                            aAlf(vIndice + 1).Focus()
                        Else
                            aAlf(vIndice).Focus()
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 13 'ENVIADO POR
                    vIdxTablaBusca = iATr

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "nombre", "codigo='" & vTraspasa & "'")
                        vTraspasa = ""
                        aAlf(14).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 14 'FORMA DE PAGO
                    vIdxTablaBusca = iFPa

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aChk(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)


        'If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub
        Try
            Select Case vIndice
                Case 0 'TIPO DOCUMENTO                                
                    If pnTipoDoc.Visible = True Then pnTipoDoc.Visible = False
                    If aAlf(vIndice).FocoSiguiente <> aAlf(2).hWnd Then Exit Sub
                    If Trim(aAlf(vIndice).Text) = "" Then aAlf(vIndice).Text = "B"

                    ' Compruebo que pueda usar el Documento
                    If InStr(vAccesoDocumentos, "|" & aAlf(0).Text & "|") > 0 Then
                        MsgBox("Este Usuario no está Autorizado a usar este < DOCUMENTO > ", MsgBoxStyle.Information)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    pnDesDoc.Text = fnLeerTipoDoc(aAlf(vIndice).Text)

                    '---- poner Serie por defecto ------------------
                    'If aAlf(0).Text = "F" Then
                    '    aAlf(2).Text = "002"
                    'Else
                    '    aAlf(2).Text = "001"
                    'End If
                    aAlf(2).Text = "001"
                    sbLeerNumerador(aAlf(0).Text, aAlf(2).Text)
                    '-----------------------------------------------



                Case 1 'Numero
                    If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub
                    If aAlf(0).Text = "" Or aAlf(vIndice).Text = "" Then
                        aAlf(vIndice).Text = ""
                        Exit Sub
                    End If

                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    '============================================================================================================
                    'LEER DOCUMENTO
                    '============================================================================================================
                    If aAlf(0).Text <> "E" And aAlf(0).Text <> "F" Then
                        If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = False Then
                            aAlf(0).Tag = "NO"
                            Exit Sub
                        End If
                    Else
                        vExisteFactura = False
                        If aAlf(0).Text = "E" Then
                            If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = False Then
                                If lsTablas(Icab).GetEqual("TipoDoc='F' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = False Then
                                    aAlf(0).Tag = "NO"
                                Else
                                    vExisteFactura = True
                                End If
                            Else
                                vExisteFactura = True
                            End If
                        Else
                            If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = False Then
                                If lsTablas(Icab).GetEqual("TipoDoc='E' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = False Then
                                    aAlf(0).Tag = "NO"
                                Else
                                    vExisteFactura = True
                                End If
                            Else
                                vExisteFactura = True
                            End If
                        End If

                        '---- comprobar si existe en Resumen Facturacion --------------
                        If vExisteFactura = False Then
                            Dim vTDoc As String = aAlf(0).Text
                            If vTDoc = "E" Then vTDoc = "F"
                            If vTDoc = "D" Then vTDoc = "A"

                            If lsTablas(IResu).GetEqual("TipoDoc='" & vTDoc & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = True Then
                                MsgBox("La factura '" & vTDoc & "-" & aAlf(2).Text & "-" & pnSerie.Text & "/" & aAlf(1).Text & "' no es una factura directa." & vbCrLf & "Consultar esta factura desde la opción 'Reimpresión de facturas' del menú de facturación.", MsgBoxStyle.Information)
                                aAlf(0).Focus()
                                Exit Sub
                            Else 'FACTURA NUEVA
                                Exit Sub
                            End If
                        End If
                        '--------------------------------------------------------------
                    End If

                    If aAlf(vIndice).FocoSiguiente = aAlf(0).hWnd Then Exit Sub

                    sbLeer()

                    aFec(0).Focus()

                    If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() 'esto es para cuando introduce el nº de un documento que esta bloqueado
                '============================================================================================================



                Case 2 'serie
                    If aAlf(vIndice).FocoSiguiente <> aAlf(1).hWnd Then Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    sbLeerNumerador(aAlf(0).Text, aAlf(vIndice).Text)
                    If aAlf(0).Text = "S" And vAlmacenDeposito = "" Then
                        MsgBox("No hay configurado 'Almacén deposito' para la serie '" & aAlf(vIndice).Text & "'.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If



                Case 3 'Cliente
                    If aAlf(vIndice).FocoSiguiente <> aAlf(4).hWnd And aAlf(vIndice).FocoSiguiente <> aAlf(5).hWnd Then Exit Sub

                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    ' End If



                    '==================================================================================
                    'Controlar si el documento esta grabado y no se ha cambiado el cliente
                    '(Para no cambiar los datos del cliente)
                    '==================================================================================
                    If IsNumeric(aAlf(0).Tag) = True Then
                        If IsNothing(vRegCli) = False Then
                            If aAlf(vIndice).Text = vRegCli("codigo") Then
                                Exit Sub 'no leer los datos del cliente (para no cambiar los datos del cliente grabado en documento).
                            End If
                        End If
                    End If
                    '==================================================================================



                    If aAlf(vIndice).Text <> StrDup(aAlf(vIndice).MaxLength, "9") Then
                        'sbActivarCamposCliente(False)
                        sbLeerCliente()
                        If IsNothing(vRegCli) = True Then
                            aAlf(3).Text = ""
                            aAlf(3).Tag = ""
                            MsgBox("El cliente no existe.", MsgBoxStyle.Exclamation)
                            aAlf(3).Focus()
                            Exit Sub
                        End If

                        aAlf(3).Tag = vRegCli("Id")
                        sBLeer_Notas_Avisos()

                        If IsNumeric(aAlf(0).Tag) = False Then 'documento todavia no grabado
                            '---- NO VENDER ----------------------------
                            If vRegCli("NoVender") = "S" Then
                                MsgBox("No se puede vender a este cliente.", MsgBoxStyle.Information)
                                aAlf(3).Focus()
                                Exit Sub
                            End If
                            '-------------------------------------------

                            '---- CONSULTAR VENTA ----------------------
                            If vRegCli("ConsultarVender") = "S" Then
                                MsgBox("Consultar posibilidad de venta para este cliente.", MsgBoxStyle.Information)
                                aAlf(3).Focus()
                                Exit Sub
                            End If
                            '-------------------------------------------
                        End If

                        '---- Pedir datos -------------------------
                        If vRegCli("PedirDatosAlb") = "S" Or vCliePlataforma = True Then
                            sbActivarCamposCliente(True)
                            aAlf(5).Focus()
                        End If
                        '------------------------------------------
                    Else 'cliente="99999" '#plataforma#
                        vCliePlataforma = False
                        vNumeroProveedor = ""
                        vExcandalloCliente = False
                        vCodCliDtoRef = aAlf(3).Text
                        vTextoMoneda = "€"
                        aNum(1).Value = 0 '%dto
                        aNum(9).Value = 1 'copias
                        sbActivarCamposCliente(True)
                        aAlf(15).Text = "N"
                        aAlf(14).TabStop = False
                        aAlf(14).Text = "FC"
                        pnDesFPago.Text = "CONTADO"
                        aAlf(5).Focus()
                    End If



                Case 4 'Gestor                                    
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesGestor.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 8 ' Poblacción
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub

                    If vCliePlataforma = False Then
                        aAlf(vIndice + 2).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))
                    End If



                Case 11 ' Nif del Cliente 99999
                    If aAlf(vIndice).Text <> "" Then
                        fnVerificaNif(aAlf(vIndice).Text)
                    End If



                Case 14 'Forma de Pago
                    If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFPa).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesFPago.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 15 'Recargo
                    If aAlf(vIndice).FocoSiguiente <> aNum(6).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "N"
                    sbCalcularTotalDocumento()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'Notas
                    '==============================================================================
                    'COMPROBAR SI ESTA EL REGISTRO GRABADO
                    '==============================================================================
                    If aAlf(3).Text = "" Then
                        MsgBox("No Hay Cliente.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(3).Text : vNombrePasa = aAlf(5).Text

                    vTraspasa = btnOpciones_09.Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> btnOpciones_09.Tag Then
                        btnOpciones_09.Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iCli).GetDirect(SDbl(aAlf(3).Tag))
                        lsTablas(iCli).Fila("Notas") = btnOpciones_09.Tag
                        lsTablas(iCli).Update()

                        If lsTablas(iCli).Status <> 0 Then
                            sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iCli).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                        End If
                    End If
                    '==============================================================================

                    vTraspasa = ""
                    vClavePasa = ""
                    vNombrePasa = ""

                    If btnOpciones_09.Tag <> "" Then
                        btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If
                    btnOpciones_09.Refresh()



                Case 1 ' Avisos                                  
                    '==============================================================================
                    'COMPROBAR SI ESTA EL REGISTRO GRABADO
                    '==============================================================================
                    If aAlf(3).Text = "" Then
                        MsgBox("No Hay Cliente.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(3).Text : vNombrePasa = aAlf(5).Text

                    vTraspasa = btnOpciones_10.Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> btnOpciones_10.Tag Then
                        btnOpciones_10.Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iCli).GetDirect(SDbl(aAlf(3).Tag))
                        lsTablas(iCli).Fila("Avisos") = btnOpciones_10.Tag
                        lsTablas(iCli).Update()

                        If lsTablas(iCli).Status <> 0 Then
                            sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iCli).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                        End If
                    End If
                    '==============================================================================

                    vTraspasa = ""
                    vClavePasa = ""
                    vNombrePasa = ""

                    If btnOpciones_10.Tag <> "" Then
                        btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If
                    btnOpciones_10.Refresh()



                Case 2 'notas
                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLNotas, True)
                    frmBusquedaSQLNotas.Dispose()
                    Cursor = Cursors.Default
                    If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub



                Case 3 ' Cabecera albaranes
                    sbAbrirBusquedaSelectiva(Icab, "Cabecera Albaranes")

                    If vTraspasa <> "" Then
                        If CGrid.Text(1, 1) <> "" Then
                            MsgBox("No se Puede importar un Albarán << Teniendo uno en Pantalla >>", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                        Else
                            lsTablas(Icab).GetDirect(SDbl(vTraspasa))
                            aAlf(0).Text = lsTablas(Icab).Fila("TipoDoc").ToString
                            aAlf(2).Text = lsTablas(Icab).Fila("Serie").ToString
                            aAlf(1).Text = lsTablas(Icab).Fila("Numero").ToString
                            If sBLeer_Seleccionado() = True Then
                                aFec(0).Focus()
                            Else
                                aAlf(0).Focus()
                            End If
                        End If
                    Else
                        aAlf(0).Focus()
                    End If



                Case 4 ' Detalle albaranes
                    sbAbrirBusquedaSelectiva(Idet, "Detalle Albaranes")

                    If vTraspasa <> "" Then
                        If CGrid.Text(1, 1) <> "" Then
                            MsgBox("No se Puede importar un Albarán << Teniendo uno en Pantalla >>", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                        Else

                            lsTablas(Idet).GetDirect(SDbl(vTraspasa))
                            aAlf(0).Text = lsTablas(Idet).Fila("TipoDoc").ToString
                            aAlf(2).Text = lsTablas(Idet).Fila("Serie").ToString
                            aAlf(1).Text = lsTablas(Idet).Fila("Numero").ToString
                            If sBLeer_Seleccionado() = True Then
                                aFec(0).Focus()
                            Else
                                aAlf(0).Focus()
                            End If
                        End If
                    Else
                        aAlf(0).Focus()
                    End If



                Case 5 ' Ventas de Clientes
                    If fnMira_Acceso(eTipoAcceso.Acceso, 9, 8) = False Then Exit Sub

                    VienedeAlbaranes = True
                    AbreForm(frmConsultaventas, True, Me)
                    frmConsultaventas.Dispose()
                    If vTraspasa <> "" Then
                        If CGrid.Text(1, 1) <> "" Then
                            MsgBox("No se Puede importar un Albarán << Teniendo uno en Pantalla >>", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                        Else
                            aAlf(0).Text = vTraspasa 'tipo documento
                            aAlf(2).Text = vTraspasa1 'serie
                            aAlf(1).Text = vTraspasa2 'numero
                            vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""
                            If sBLeer_Seleccionado() = True Then
                                aFec(0).Focus()
                            Else
                                aAlf(0).Focus()
                            End If
                        End If
                    Else
                        If sv.Value > 1 Then
                            aAlfG(0).Focus() : Exit Sub
                        Else
                            aAlf(0).Focus()
                        End If
                    End If



                Case 6 ' Documentos sin numero
                    AbreForm(frmBuscaSinNumero, True, Me)
                    frmBuscaSinNumero.Dispose()
                    aAlf(0).Focus()



                Case 7 'archivo documental
                    'If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor

                    '---- #viejo# ------------------
                    'If IsNumeric(aAlf(0).Tag) = True Then vTraspasaEscaner = "CL|" & aAlf(3).Text Else vTraspasaEscaner = "CL|"
                    'vBuscarGDocumental = "AB"
                    'AbreForm(New frmGedocumental, True)

                    'frmGedocumental.Dispose()
                    'vTraspasaEscaner = ""
                    'vBuscarGDocumental = ""
                    '---- #viejo# ------------------

                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 8 'GUARDAR                                                           
                    If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                    sbGrabar()
                    Exit Select



                Case 9 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 10 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 11 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 12 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 13 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 14 'SALIR                                                    
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'dirección de envio
                    vTraspasa = aAlf(3).Text & "|" & vFacturarA & "|" & vDatosEntrega(0) & "|" & vDatosEntrega(1) & "|" & vDatosEntrega(2) & "|" & vDatosEntrega(3) & "|" & vDatosEntrega(4)
                    AbreForm(frmLugarEntrega, True)
                    frmLugarEntrega.Dispose()
                    If vTraspasa <> "" Then
                        vDatosEntrega = vTraspasa.Split("|")
                        DesDirEnvio.Text = vDatosEntrega(1)
                    End If

                Case 1 'convertir en fact.simplificada
                    If MsgBox("¿Convertir albarán en Factura Simplificada?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = vbCancel Then Exit Sub
                    sbConvertirFacturaSimplificada()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Check"

    Private Sub Me_aChk_SicoCheck_ValueChanged(sender As Object, e As EventArgs) Handles Me.aChk_SicoCheck_ValueChanged

        vIndice = aChk.Index(sender)

        Try

            Select Case vIndice
                Case 1
                    aNumG(vIdxEti).TabStop = aChk(vIndice).Checked
            End Select



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region


#Region "Fec"

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)

        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aFec_LostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        Try

            Select Case vIndice
                Case 0 'fecha
                    If aFec(vIndice).FocoSiguiente <> aAlf(3).hWnd Then Exit Sub

                    If vConfig.SistemaFiscalInternacional = True Then
                        If fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) < vConfig.FechaIniEjercicio Or fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) > vConfig.FechaFinEjercicio Then
                            MsgBox("La fecha del documento no corresponde con el ejercicio en curso.", MsgBoxStyle.Information)
                        End If
                    Else
                        If Year(aFec(0).Text) <> vAnoCurso Then
                            MsgBox("La fecha del documento no corresponde con el ejercicio en curso.", MsgBoxStyle.Information)
                        End If
                    End If

                    'sbCargarIVAS(aFec(0).Text) ' Se quita de aqui y se pasa a el lostfocus del cliente
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then
                If MsgBox("El documento no esta grabado." & vbCrLf & "¿Salir sin grabar?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbNo Then
                    e.Cancel = True
                    aFec(0).Focus()
                    Exit Sub
                End If
                sbEliminarDocumentoSinGrabar()
            End If


            lsTablas(Icab).DesBloquearRegistro()
            lsTablas(iNDocE).DesBloquearRegistro()

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
            CGridUP = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub me_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress

        If e.KeyChar = Chr(19) Then
            If UCase(Me.ActiveControl.Name) = "ALFG_00" Then
                BtnG_Click(BtnG_05, e)
            End If
            e.Handled = True
        End If
    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            'Me.Height = Me.Parent.ClientSize.Height
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario    

            bLoad = False
            bLeyendo = False

            If vTraspasa.Trim <> "" Then
                Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
                Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
                Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
                Me.Left = frmMenu.PanelIzquierdo_Ancho + 5
                FocoInicial = 3
            Else
                Me.Width = Me.Parent.ClientSize.Width
                Me.Height = Me.Parent.ClientSize.Height
            End If
            '-----------------------------------------------------------            

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            If vConfig.VerRiesgo = False Then Tab2.Parent = Nothing

            sbConfiguraTitulosGrid_UltimosPrecios()
            sbConfiguracionGrid_Stock()

            sbPoneBlancos(True) 'se pone aquí (aparte del GotFocus del Alf(0)) para que no se vea como se borran los 0 de los Num. Porque la función "Limpia_Campos_Arrays(bPrimero)" inicializa los Num=0

            If fnAbrirTablas() = False Then vSalir = True

            aNum(10).NumDecimales = vDecimales.Unidades 'pendiente recibir
            '*sbCargarIVAS_Anteriores()
            sbCarga_Residuos(PuntoVerde)

            '==========================================================================================
            'CARGAR COMBO 'PAISES'
            '==========================================================================================
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("(Seleccionar Pais)")
            Dim vDSet As New DataSet
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(0).DataSource = vDSet.Tables(0)
            aCbo(0).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(0).ValueMember = "Codigo" 'Campo del valor a guardar                        
            vDSet.Dispose()
            '==========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        '---- configura grid -------------------
        Try
            sbConfiguraTitulosGrid()
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[ConfiguraTitulosGrid] - " & ex.ToString)
        End Try
        '----------------------------------------

        Panel1.Visible = False
        Cursor = Cursors.Default

        '---- Mostrar documento --------------------------
        Try

            If vTraspasa.Trim <> "" Then
                aAlf(0).Text = vTraspasa.Substring(0, 1) 'tipo documento
                aAlf(2).Text = vTraspasa.Substring(2, 3) 'serie
                aAlf(1).Text = vTraspasa.Substring(6) 'numero '#aki#                
                If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' and Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = True Then
                    pnTipoDoc.Visible = False
                    sbLeer()
                End If
                vTraspasa = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Cargar documento] - " & ex.ToString)
        End Try
        '-------------------------------------------------

        If Not bLoad Then bLoad = True

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_GotFocus(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case vIndice
                Case vIdxRef
                    If aAlf(3).Text = "" Then
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    aAlfG(vIdxDes).Texto_Enabled = True
                    If sv.Maximum = sv.Value Then
                        sbLimpiarArticulo(True)
                        aAlfG(vIdxAl).Text = vConfig.AlmacenDef 'almacen por defecto
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub aAlfG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        Try

            vIndice = aAlfG.Index(sender)

            If fnComprobarDatosAlf(Me, aAlfG(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case vIdxRef  'referencia                                        
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(vIdxDes).hWnd Then Exit Sub
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Focus() : Exit Sub
                    If aAlfG(vIndice).Text.ToUpper = "NR" Or aAlfG(vIndice).Text = "NRSC" Or aAlfG(vIndice).Text = "." Then
                        aAlfG(vIdxDes).Texto_Enabled = True
                        If aAlfG(vIndice).Text = "." Then
                            aAlfG(vIdxAl).Text = ""
                            For i As Short = 0 To aNumG.Count - 1
                                aNumG(i).Value = 0
                            Next
                        Else
                            If CGrid.Text(sv.Value, vCIVA) = "" Then aNumG(vIdxIVA).Value = vIVA(1) 'poner por defecto el IVA1
                        End If
                        aAlfG(vIdxDes).Focus()
                        '--------------------------------------------------------------------------------------------------
                    Else 'LEER ARTICULO
                        sbLeerArticulo()
                        If IsNothing(vRegArt) = False Then
                            If vRegArt("ModDescripcion") = "S" Then
                                aAlfG(vIdxDes).Texto_Enabled = True
                                aAlfG(vIdxDes).Focus()
                            Else
                                aAlfG(vIdxDes).Texto_Enabled = False
                                aAlfG(vIdxAl).Focus()
                            End If
                        Else
                            aAlfG(vIndice).Focus() : Exit Sub
                        End If
                    End If

                Case vIdxDes
                    '---- Comprobar si es comentario ------------------------------------------------------------
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(vIdxAl).hWnd Then Exit Sub
                    If aAlfG(vIdxRef).Text = "." Then
                        FocoG.Focus()
                        Exit Sub
                    End If
                    '--------------------------------------------------------------------------------------------



                Case vIdxAl 'almacen
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Text = vConfig.AlmacenDef
                    aAlfG(vIdxAl).Text = aAlfG(vIdxAl).Text.PadLeft(aAlfG(vIdxAl).MaxLength, "0")
                    If InStr(vCadenaAlmacenes, "|" & aAlfG(vIndice).Text & "|") = 0 Then
                        MsgBox("Almacén no existe.", MsgBoxStyle.Exclamation)
                        aAlfG(vIdxAl).Focus()
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        If fnCamposObligatoriosOK(Me, aAlfG(vIndice).hWnd, aAlfG(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub aAlfG_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case vIndice
                Case vIdxRef  'referencia
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfG(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfG(vIdxDes).Focus()
                    Else
                        aAlfG(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case e.KeyCode
                Case Keys.Up
                    If vIndice = 0 Then
                        If sv.Value = 1 Then aAlf(4).Focus()  'aChk(1).Focus()
                        Exit Sub
                    End If

                    If vIndice = 2 Then
                        If aAlfG(vIdxDes).Texto_Enabled = True Then
                            aAlfG(vIdxDes).Focus()
                        Else
                            aAlfG(vIdxRef).Focus()
                        End If
                        Exit Sub
                    End If

                    If vIndice = vIdxAl Then
                        If aAlfG(vIdxDes).Texto_Enabled = True Then 'Descripción modificable
                            aAlfG(vIdxDes).Focus()
                        Else
                            aAlfG(vIdxRef).Focus()
                        End If
                    End If

                Case 33 'RePag
                    If vIndice = vIdxRef Then CGrid.LineaAtras()

                Case 34 'AvPág
                    If vIndice = vIdxRef Then CGrid.LineaAlante()

                Case 35 'Fin
                    If vIndice = vIdxRef Then sv.Value = sv.Maximum

                Case 36 'Inicio
                    If vIndice = vIdxRef Then sv.Value = 1

                Case 45 'Insert
                    If vIndice = CGrid.PrimerText Then CGrid.BotonInsertarLinea(0) : vLineaInsertada = True
                Case 123
                    e.Handled = True
                    If vIndice = 0 Then aNum(1).Focus() : Exit Sub

                    If vIndice = 1 Then
                        aAlfG(1).Text = "PARTIDA "
                        aAlfG(1).SelectionStart_Texto = 8
                        Exit Sub
                    End If


            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumG.Index(sender)

    End Sub

    Private Sub aNumG_SicoText_Leave(sender As Object, e As System.EventArgs)
        Dim vIndiceCantidad As Integer = vIdxCan
        Dim ValorBusca As String

        vIndice = aNumG.Index(sender)

        Try

            Select Case vIndice
                Case vIndiceCantidad
                    '=====================================================================================
                    'LEER DESCUENTO SEGÚN CANTIDAD
                    '=====================================================================================            
                    ValorBusca = Replace("HastaCantidad>=" & aNumG(vIndice).Value, ",", ".")

                    Dim vSQL As String = "select top 1 Precio,Dto from " & lsTablas(iDtCan).Tabla_Parseada & " where referencia='" & aAlfG(vIdxRef).Text & "' AND " & ValorBusca & " order by HastaCantidad"

                    Try
                        lsTablas(iDtCan).Lector_Cargar(vSQL)

                        If lsTablas(iDtCan).Lector.Read = True Then
                            If lsTablas(iDtCan).Lector("Precio") <> 0 Then aNumG(vIdxPre).Value = lsTablas(iDtCan).Lector("Precio")
                            If lsTablas(iDtCan).Lector("Dto") <> 0 Then
                                For d As Short = vIdxDto To vIdxDto3
                                    If aNumG(d).Value = 0 Then
                                        aNumG(d).Value = lsTablas(iDtCan).Lector("Dto")
                                        Exit For
                                    End If
                                Next
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try

                    lsTablas(iDtCan).Lector_Cerrar()
                    '=====================================================================================
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumG_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            Case vIdxAl
                '---- Comprobar si es comentario ------------------------------------------------------------
                If aNumG(vIndice).FocoAnterior = aAlfG(vIdxDes).hWnd And aAlfG(vIdxRef).Text = "." Then
                    FocoG_Enter(sender, e)
                    Exit Sub
                End If
                '--------------------------------------------------------------------------------------------
        End Select

    End Sub

    Private Sub aNumG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            Case vIdxCan, vIdxPre, vIdxDto, vIdxDto2, vIdxDto3
                aNumG(vIdxNet).Value = fnCalcularNetoUnitario(aNumG(vIdxPre).Value, aNumG(vIdxDto).Value, aNumG(vIdxDto2).Value, aNumG(vIdxDto3).Value)
                aNumG(vIdxImp).Value = fnCalcularTotalLinea(aNumG(vIdxCan).Value, aNumG(vIdxPre).Value, aNumG(vIdxDto).Value, aNumG(vIdxDto2).Value, aNumG(vIdxDto3).Value)
        End Select

    End Sub

    Private Sub BtnG_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnG.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    sv.Value = 1

                Case 1 'fin
                    sv.Value = sv.Maximum

                Case 2 'RePag                
                    CGrid.LineaAtras()

                Case 3 'AvPag
                    CGrid.LineaAlante()

                Case 4 'Insert
                    vLineaInsertada = True
                    CGrid.BotonInsertarLinea(vCRef)
                    aAlfG(CGrid.PrimerText).Focus()



                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    '---- COMPROBAR SI YA ESTA FACTURADO ------
                    If (aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C") And pnFacturado.Text <> "" Then
                        MsgBox("Este albarán ya está facturado." & vbCrLf & "No se puede borrar ni modificar.", MsgBoxStyle.Information)
                        aAlfG(0).Focus()
                        Exit Sub
                    End If
                    '------------------------------------------



                    '==================================================================================================================
                    'COMPROBAR SI LA LINEA TIENE REFERENCIA PARA ACTUALIZAR STOCK Y DETALLE PEDIDO
                    '   - Actualizar Stock
                    '   - Actualizar detalle del pedido
                    '==================================================================================================================
                    If CGrid.Value(sv.Value, vCId) > 0 Then 'comprobar si la línea esta grabada
                        If lsTablas(Idet).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                            If CGrid.Text(sv.Value, vCRef) <> "." And CGrid.Text(sv.Value, vCRef).ToString.ToUpper <> "NR" And CGrid.Text(sv.Value, vCRef).ToString.ToUpper <> "NRSC" Then
                                '---- ACTUALIZAR STOCK ----
                                If CGrid.Text(sv.Value, vCEsc) = "S" Then
                                    sbEliminarEscandallo(CGrid.Value(sv.Value, vCNLin))
                                End If
                                '---------------------------
                            End If

                            '=============================================================================================
                            'COMPROBAR SI LA LINEA ES DE UN PEDIDO
                            '(Para desactualizar la línea del pedido)
                            '=============================================================================================                
                            If CGrid.Text(sv.Value, vCNPed) <> "" Then
                                'Restar unidades y kg entregados
                                fnActualizarLineaPedidoCliente(CGrid.Text(sv.Value, vCAPed), CGrid.Text(sv.Value, vCNPed).ToString.Substring(0, 3), CGrid.Text(sv.Value, vCNPed).ToString.Substring(4), CGrid.Value(sv.Value, vCLPed), "", 0, CGrid.Value(sv.Value, vCCan) * (-1))
                            End If
                            '=============================================================================================

                            '=================================================================================================
                            'ELIMINAR LOS Nº DE SERIE DEL DOCUMENTO
                            '=================================================================================================                            
                            fnActualizarAsignacionNSerie("NDocumento='',LDocumento='0'", "NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumInterno & "'")
                            '=================================================================================================

                            '=================================================================================================
                            'ACTUALIZAR 'DocAbono' en [REPARACIONES]
                            '=================================================================================================                    
                            If CGrid.Text(sv.Value, vCNRep) <> "" Then
                                fnUPDATE_Registro(iRep, "DocAbono='' WHERE Numero_Reparacion='" & CGrid.Text(sv.Value, vCNRep) & "'")
                            End If
                            '=================================================================================================                    

                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idet).Tabla & " eliminado.", vCodOper, "[NumeroDocumento=" & aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text & "][Ref=" & aAlfG(vIdxRef).Text & "]")
                        End If
                    End If

                    CGrid.BotonSuprimirLinea()
                    sbLimpiarArticulo(False)
                    sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))
                    sbCalcularTotalDocumento()
                    fnGrabarCabecera(False)
                    '==================================================================================================================



                Case 6 'Totalizar
                    aNum(1).Focus()
                    Exit Sub



                Case 7 ' Importa la oferta
                    '===========================================================
                    'COMPROBAR DATOS
                    '===========================================================
                    If aAlf(0).Text = "" Then 'tipo documento
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(2).Text = "" Then 'serie
                        aAlf(2).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).Text = "" Then 'numero
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aFec(0).Text = "" Then 'fecha
                        aFec(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(3).Text = "" Then 'cliente
                        MsgBox("No hay cliente seleccionado.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If
                    '===========================================================

                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        aAlf(vIndice).Focus()
                        Exit Sub
                    End If

                    Cursor = Cursors.WaitCursor
                    vTraspasa = aAlf(3).Text
                    vTraspasa1 = aAlf(5).Text
                    AbreForm(frmImpoortaOfertas, True)
                    frmImpoortaOfertas.Dispose()
                    Cursor = Cursors.Default
                    If vNumeroOferta.Trim <> "" Then
                        sbImporta_Oferta()
                        sbGrabarAccionUsuario(Name, "Importacion de oferta", vCodOper, "[vNumero=" & vNumeroOferta & "]")
                    End If



                Case 8 ' Importa el Albaran
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        aAlf(vIndice).Focus()
                        Exit Sub
                    End If


                    '===========================================================
                    'COMPROBAR DATOS
                    '===========================================================
                    If aAlf(0).Text = "" Then 'tipo documento
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(2).Text = "" Then 'serie
                        aAlf(2).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).Text = "" Then 'numero
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aFec(0).Text = "" Then 'fecha
                        aFec(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(3).Text = "" Then 'cliente
                        MsgBox("No hay cliente seleccionado.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If
                    '===========================================================


                    Cursor = Cursors.WaitCursor
                    AbreForm(frmImportaalbaranes, True)
                    frmImportaalbaranes.Dispose()
                    Cursor = Cursors.Default
                    If vNumeroOferta.Trim <> "" Then
                        sbImporta_Albaranes()
                        sbGrabarAccionUsuario(Name, "Importacion de albaran", vCodOper, "[vNumero=" & vNumeroOferta & "]")
                    End If



                Case 9 ' Borra Etiquetas
                    For i = 0 To 4
                        If aAlf(i).Text = "" Then aAlf(i).Focus() : Exit Sub
                    Next i
                    If aFec(0).Text = "" Then aFec(0).Focus() : Exit Sub

                    Cursor = Cursors.WaitCursor
                    For r As Short = 1 To sv.Maximum - 1
                        CGrid.TextoAGrid(r, vCEti, "")
                    Next
                    Cursor = Cursors.Default



                Case 10 'importar pedido
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        aAlf(vIndice).Focus()
                        Exit Sub
                    End If


                    '===========================================================
                    'COMPROBAR DATOS
                    '===========================================================
                    If aAlf(0).Text = "" Then 'tipo documento
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(2).Text = "" Then 'serie
                        aAlf(2).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).Text = "" Then 'numero
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aFec(0).Text = "" Then 'fecha
                        aFec(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(3).Text = "" Then 'cliente
                        MsgBox("No hay cliente seleccionado.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If
                    '===========================================================


                    Cursor = Cursors.WaitCursor
                    vTraspasaGrid.Rows = 0
                    vTraspasa = aAlf(3).Text & " - " & aAlf(5).Text

                    Try
                        AbreForm(frmSelecPedidoCliente, True)
                        frmSelecPedidoCliente.Dispose()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.ToString)
                    End Try

                    '---- Grabar lineas importadas -------------------
                    If vTraspasaGrid.Rows > 0 Then
                        sbGrabarLineasImportadas()
                    End If
                    '-------------------------------------------------

                    Cursor = Cursors.Default
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfG(0).Focus()
            Exit Sub
        End If

        '---- COMPROBAR SI YA ESTA FACTURADO ------
        If (aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C") And pnFacturado.Text <> "" Then
            MsgBox("Este albarán ya está facturado." & vbCrLf & "No se puede borrar ni modificar.", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If
        '------------------------------------------


        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(3).Text = "" Then
            MsgBox("Introducir cliente.", MsgBoxStyle.Exclamation)
            aAlf(3).Focus()
            Exit Sub
        End If

        '---- Datos obligatorios de la Grid -----------------------------
        If aAlfG(vIdxRef).Text = "" Then 'referencia
            MsgBox("Introducir artículo.", MsgBoxStyle.Exclamation)
            aAlfG(vIdxRef).Focus()
            Exit Sub
        End If



        If aAlfG(vIdxRef).Text <> "." Then
            If aAlfG(vIdxAl).Text = "" Then 'almacén
                MsgBox("Introducir almacén.", MsgBoxStyle.Exclamation)
                aAlfG(vIdxAl).Focus()
                Exit Sub
            End If

            '---- comprobar si existe IVA ---------------------------------
            Dim i As Short
            For i = 0 To vIVA.Length - 1
                If vIVA(i) = aNumG(vIdxIVA).Value Then Exit For
            Next
            If i > vIVA.Length - 1 Then
                MsgBox("El %IVA introducido no existe.", MsgBoxStyle.Exclamation)
                aNumG(vIdxIVA).Focus()
                Exit Sub
            End If
            '--------------------------------------------------------------

            If aAlfG(vIdxRef).Text.ToUpper <> "NR" Then
                If IsNothing(vRegArt) Then
                    MsgBox("Articulo no existe.", MsgBoxStyle.Exclamation)
                    aAlfG(vIdxRef).Focus()
                    Exit Sub
                End If
            End If
        End If
        '----------------------------------------------------------------
        '=========================================================================================



        '----------comprobar que no tenga negativo un abono ------------------------
        If aAlf(0).Text = "D" Or aAlf(0).Text = "A" Or aAlf(0).Text = "R" Then
            If SDbl(aNumG(vIdxCan).Text) < 0 Then
                MsgBox("Un documento de abono no puede tener cantidad negativa.", MsgBoxStyle.Exclamation)
                aAlfG(vIdxRef).Focus()
                Exit Sub
            End If
        End If
        '---------------------------------------------------------------------------



        '=========================================================================================
        'COMPROBAR SI TIENE TRAZABILIDAD
        '=========================================================================================
        If aAlfG(vIdxRef).Tag = "S" Then
            frmSelecLote.pnReferencia.Text = aAlfG(vIdxRef).Text
            frmSelecLote.pnDescripcion.Text = aAlfG(vIdxDes).Text
            vLote.Lote = pnLote.Text
            vLote.FechaCad = pnFCaducidad.Text
            vLote.BienedeCompras = False

            AbreForm(frmSelecLote, True)
            frmSelecLote.Dispose()
            If vLote.Lote.Trim <> "" Then
                pnLote.Text = vLote.Lote
                pnFCaducidad.Text = vLote.FechaCad
            End If
        End If
        '=========================================================================================

        Try

            CGrid.Text(sv.Value, vCMDes) = fnGrabarCheck(aAlfG(vIdxDes).Texto_Enabled)
            CGrid.Text(sv.Value, vCTra) = aAlfG(vIdxRef).Tag    'trazabilidad
            CGrid.Text(sv.Value, vCLot) = pnLote.Text           'lote
            CGrid.Text(sv.Value, vCFCad) = pnFCaducidad.Text    'fecha caducidad

            If aAlfG(vIdxRef).Text = "." Or aAlfG(vIdxRef).Text.ToUpper = "NR" Or aAlfG(vIdxRef).Text.ToUpper = "NRSC" Then
                CGrid.TextoAGrid(sv.Value, vCRes, "")    'residuos
                CGrid.TextoAGrid(sv.Value, vCResAcu, "") 'residuos Acumulados
                CGrid.Text(sv.Value, vCEsc) = ""
            Else
                CGrid.Text(sv.Value, vCEsc) = fnGrabarCheck(vRegArt("Escandallo"))
                '====================================================================================
                'CALCULAR RESIDUO
                '====================================================================================
                If CGrid.Text(sv.Value, vCRef) <> aAlfG(vIdxRef).Text Then
                    CGrid.TextoAGrid(sv.Value, vCRes, "") 'residuos
                    CGrid.TextoAGrid(sv.Value, vCResAcu, "") 'residuos Acumulados
                    If vRegArt("Reciclaje") <> "" Then 'Miro si tiene residuo                        
                        vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vRegArt("Reciclaje") & "'")
                        If IsNothing(vRegResiduos) = False Then
                            CGrid.TextoAGrid(sv.Value, vCRes, vRegResiduos("importe"))
                        End If
                    End If

                    If vRegArt("Acumula") <> "" Then 'Miro si tiene residuo Acumulado
                        vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vRegArt("Acumula") & "'")
                        If IsNothing(vRegResiduos) = False Then
                            CGrid.TextoAGrid(sv.Value, vCResAcu, vRegResiduos("importe"))
                        End If
                    End If
                End If
                '====================================================================================
            End If

            CGrid.BotonGrabarLinea()

            fnGrabarLinea()

            '=========================================================================================
            'COMPROBAR SI LLEVA NSERIE 
            '=========================================================================================
            If IsNothing(vRegArt) = False Then
                If vRegArt("Tipo") = strTiposProductosConstantes.cProductoTerminado Or vRegArt("Tipo") = strTiposProductosConstantes.cProductoComercial Or (vRegArt("Tipo") = strTiposProductosConstantes.cProductoIntermedio And vRegArt("SubTipo") = strSubTiposProductosConstantes.cCarenado) Then
                    vTraspasa = CGrid.Text(sv.Value - 1, vCRef) & "|" & CGrid.Text(sv.Value - 1, vCDes)  'referencia | descripcion 
                    vTraspasa1 = Year(aFec(0).Text) & "-" & aAlf(0).Text & "-" & aAlf(2).Text & "-" & vNumInterno  'año-tipo-serie-numero
                    vTraspasa2 = CGrid.Text(sv.Value - 1, vCNLin) & "|" & CGrid.Text(sv.Value - 1, vCCan) 'linea documento | cantidad                

                    '---- TIPO PRODUCTO -------------------------------------------------------
                    If vRegArt("SubTipo") = strSubTiposProductosConstantes.cCarenado Then
                        vTraspasa3 = vRegArt("SubTipo") 'carenado
                    Else
                        vTraspasa3 = vRegArt("tipo") 'Emisor / Producto comercial
                    End If
                    '---------------------------------------------------------------------------

                    vTraspasa4 = aAlf(3).Text & "-" & aAlf(5).Text
                    vTraspasa5 = ""
                    If CGrid.Text(sv.Value - 1, vCNPed) <> "" Then
                        vTraspasa5 = CGrid.Text(sv.Value - 1, vCAPed) & "-" & CGrid.Text(sv.Value - 1, vCNPed) & "-" & CGrid.Text(sv.Value - 1, vCLPed)
                    End If

                    AbreForm(frmNSeries, True)
                    frmNSeries.Dispose()
                End If
            End If
            '=========================================================================================

            sbCalcularTotalDocumento()

            fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera

            aNum(10).Text = ""
            aAlfG(vIdxRef).Tag = ""
            aAlfG(vIdxRef).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[sv.value=" & sv.Value & "][Vregart=" & IsNothing(vRegArt) & "]")
        End Try

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        Try

            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click
        aAlfG(vIdxRef).Focus()
    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged

        Try

            CGrid.MueveScroll()
            If vCargandoGrid = True Then Exit Sub
            sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))

            If sv.Maximum = sv.Value Then
                aAlfG(vIdxAl).Text = vConfig.AlmacenDef 'almacen por defecto
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Num"

    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnClick

        vIndice = aNum.Index(sender)

        If fnCamposObligatoriosOK(Me, aNum(vIndice).hWnd, aNum(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aNum_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnLostFocus

        vIndice = aNum.Index(sender)

        Try
            Select Case vIndice
                Case 1, 3, 6 '%Dto / Portes / %Retención
                    sbCalcularTotalDocumento()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

    '=======================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxLot, iLot, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStkPR, iDPPro, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxEsc, iEArt, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxDet, Idet, Me.Name) = False Then Exit Function

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnComprobarFaltaNSeries() As Boolean
        Dim vReg As DataRow
        Dim vSQLEmisores As String = "(select COUNT(NSerie) from " & lsTablas(iEmi).Tabla_Parseada & " WHERE NDocumento=(SUBSTRING(str(d.fecha),3,4) + d.TipoDoc + d.Serie + d.Numero) and LDocumento=d.Linea) as NumEmisores"
        Dim vSQLPComerciales As String = "(select COUNT(NSerie) from " & lsTablas(iPCo).Tabla_Parseada & " WHERE NDocumento=(SUBSTRING(str(d.fecha),3,4) + d.TipoDoc + d.Serie + d.Numero) and LDocumento=d.Linea) as NumPComerciales"
        Dim vSQLTipo As String = "isnull((select tipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),'') as Tipo"
        Dim vSQL As String = ""

        fnComprobarFaltaNSeries = False

        Try

            For r As Short = 1 To sv.Maximum - 1
                vSQL = "SELECT " & vSQLTipo & ", " & vSQLEmisores & ", " & vSQLPComerciales & " FROM " & lsTablas(Idet).Tabla_Parseada & " d WHERE ID='" & CGrid.Text(r, vCId) & "'"
                vReg = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    If vReg("tipo") = strTiposProductosConstantes.cProductoComercial Or vReg("tipo") = strTiposProductosConstantes.cProductoTerminado Then 'comprobar Tipo (Solo 'CO' y 'TR')
                        '---- comprobar Cantidad con Nº de serie asignados --------
                        If vReg("NumEmisores") < CGrid.Value(r, vCCan) And vReg("NumPComerciales") < CGrid.Value(r, vCCan) Then
                            fnComprobarFaltaNSeries = True
                            MsgBox("Falta nº de serie en línea " & r, MsgBoxStyle.Exclamation)
                            Exit For
                        End If
                        '----------------------------------------------------------
                    End If
                    '--------------------------------------
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'GRABAR CABECERA Y RESUMEN FAC
    'DEVUELVE 'False' si dió algún error al grabar la Cabecera
    Private Function fnGrabarCabecera(ByVal pActualizarNumerador As Boolean) As Boolean

        fnGrabarCabecera = False

        Dim vTdo As String = "F"
        Dim vExiste As Boolean = True

        Try

            '==============================================================================================================
            'GRABAR CABECERA
            '==============================================================================================================
            If pActualizarNumerador = True Then 'indica que se graba el documento '#paco#
                If IsNumeric(vNumInterno) = False Then sbActualizarNumerador(aAlf(0).Text) 'si el Interno es numerico ya tiene el numerador definitivo                
            Else
                If vNumInterno = "" Then vNumInterno = "_" & Strings.Right(Now.ToString("HHmmssf"), 5) : vNumInternoLeido = vNumInterno
            End If

            If SDbl(aAlf(0).Tag) = 0 Then
                If lsTablas(Icab).GetEqual("Numero='" & vNumInterno & "'") = True Then
                    aAlf(0).Tag = lsTablas(Icab).Fila("Id").ToString
                    sbGrabarLogGrabacionAlbaranes(Name, "Registro de " & lsTablas(Icab).Tabla & " Leer Cabecera Linea.1707", "[Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][Numero Interno=" & aAlf(0).Text & "-" & vNumInterno & "][Alf(0).tag Leido=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                    lsTablas(Icab).GetDirect(SDbl(aAlf(0).Tag))
                Else
                    lsTablas(Icab).AddNew()
                End If
            Else
                lsTablas(Icab).GetDirect(SDbl(aAlf(0).Tag))
            End If

            If aAlf(0).Text = "E" Then
                vTdo = "F"
            ElseIf aAlf(0).Text = "D" Then
                vTdo = "A"
            Else
                vTdo = aAlf(0).Text
            End If

            If aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C" Or aAlf(0).Text = "S" Then
                lsTablas(Icab).Fila("Facturado") = "N"
                lsTablas(Icab).Fila("Factura") = ""
                lsTablas(Icab).Fila("SerieFac") = ""
                lsTablas(Icab).Fila("Letra_SerieFac") = ""
                lsTablas(Icab).Fila("NFactura") = 0
                lsTablas(Icab).Fila("FechaFactura") = 0
            Else
                lsTablas(Icab).Fila("Facturado") = "S"
                lsTablas(Icab).Fila("Factura") = vTdo
                lsTablas(Icab).Fila("SerieFac") = aAlf(2).Text
                lsTablas(Icab).Fila("Letra_SerieFac") = pnSerie.Text
                If pActualizarNumerador = True Then
                    lsTablas(Icab).Fila("NFactura") = SDbl(aAlf(1).Text)
                Else
                    lsTablas(Icab).Fila("NFactura") = 0
                End If
                lsTablas(Icab).Fila("FechaFactura") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            End If

            lsTablas(Icab).Fila("TipoDoc") = aAlf(0).Text
            lsTablas(Icab).Fila("Serie") = aAlf(2).Text
            lsTablas(Icab).Fila("LetraSerie") = pnSerie.Text
            lsTablas(Icab).Fila("Numero") = vNumInterno
            lsTablas(Icab).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(Icab).Fila("Cliente") = aAlf(3).Text
            lsTablas(Icab).Fila("Vendedor") = aAlf(4).Text
            lsTablas(Icab).Fila("TotalNeto") = aNum(0).Value
            lsTablas(Icab).Fila("Portes") = aNum(3).Value
            lsTablas(Icab).Fila("Dto") = aNum(1).Value
            lsTablas(Icab).Fila("ImporteDto") = aNum(2).Value
            lsTablas(Icab).Fila("Ret") = aNum(6).Value
            lsTablas(Icab).Fila("ImporteRet") = aNum(7).Value
            lsTablas(Icab).Fila("Base1") = GridIVA.get_ValueMatrix(1, 0)
            lsTablas(Icab).Fila("IVA1") = GridIVA.get_ValueMatrix(1, 1)
            lsTablas(Icab).Fila("ImporteIVA1") = GridIVA.get_ValueMatrix(1, 2)
            lsTablas(Icab).Fila("Rec1") = GridIVA.get_ValueMatrix(1, 3)
            lsTablas(Icab).Fila("ImporteRec1") = GridIVA.get_ValueMatrix(1, 4)
            lsTablas(Icab).Fila("Base2") = GridIVA.get_ValueMatrix(2, 0)
            lsTablas(Icab).Fila("IVA2") = GridIVA.get_ValueMatrix(2, 1)
            lsTablas(Icab).Fila("ImporteIVA2") = GridIVA.get_ValueMatrix(2, 2)
            lsTablas(Icab).Fila("Rec2") = GridIVA.get_ValueMatrix(2, 3)
            lsTablas(Icab).Fila("ImporteRec2") = GridIVA.get_ValueMatrix(2, 4)
            lsTablas(Icab).Fila("Base3") = GridIVA.get_ValueMatrix(3, 0)
            lsTablas(Icab).Fila("IVA3") = GridIVA.get_ValueMatrix(3, 1)
            lsTablas(Icab).Fila("ImporteIVA3") = GridIVA.get_ValueMatrix(3, 2)
            lsTablas(Icab).Fila("Rec3") = GridIVA.get_ValueMatrix(3, 3)
            lsTablas(Icab).Fila("ImporteRec3") = GridIVA.get_ValueMatrix(3, 4)
            lsTablas(Icab).Fila("Liquido") = aNum(5).Value
            lsTablas(Icab).Fila("Nombre") = aAlf(5).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("RazonSocial") = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("Direccion") = aAlf(7).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("CP") = aAlf(8).Text
            lsTablas(Icab).Fila("Poblacion") = aAlf(9).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("Provincia") = aAlf(10).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("NIF") = aAlf(11).Text
            lsTablas(Icab).Fila("Telefono") = aAlf(16).Text
            lsTablas(Icab).Fila("Pais") = aCbo(0).SelectedValue
            lsTablas(Icab).Fila("UsarIvaPais") = chkIvaPais.Checked

            aAlf(14).TabStop = True
            If aAlf(0).Text = "F" Or aAlf(0).Text = "D" Or aAlf(0).Text = "T" Or aAlf(0).Text = "R" Then
                aAlf(14).Text = "FC"
                pnDesFPago.Text = "CONTADO"
                aAlf(14).TabStop = False
            End If
            lsTablas(Icab).Fila("FPago") = aAlf(14).Text

            'If aAlf(3).Text <> "99999" Then '#plataforma#
            If aAlf(3).Text <> "99999" And vCliePlataforma = False Then '#plataforma#
                lsTablas(Icab).Fila("Dia1") = vRegCli("Dia1Pago")
                lsTablas(Icab).Fila("Dia2") = vRegCli("Dia2Pago")
                lsTablas(Icab).Fila("Dia3") = vRegCli("Dia3Pago")
            Else 'cliente varios o cliente de plataforma
                lsTablas(Icab).Fila("Dia1") = ""
                lsTablas(Icab).Fila("Dia2") = ""
                lsTablas(Icab).Fila("Dia3") = ""
            End If

            lsTablas(Icab).Fila("EnviadoPor") = aAlf(13).Text
            lsTablas(Icab).Fila("LugarEntrega") = fnLeft(vDatosEntrega(0), 50).Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("DirEntrega") = fnLeft(vDatosEntrega(1), 50).Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("CPEntrega") = fnLeft(vDatosEntrega(2), 7)
            lsTablas(Icab).Fila("PobEntrega") = fnLeft(vDatosEntrega(3), 50).Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("ProvEntrega") = fnLeft(vDatosEntrega(4), 40).Replace("'", "").Replace(Chr(34), "")
            lsTablas(Icab).Fila("Pedido") = aAlf(12).Text
            lsTablas(Icab).Fila("Rec") = aAlf(15).Text
            lsTablas(Icab).Fila("Impo_Reclica") = aNum(4).Value
            lsTablas(Icab).Fila("Impo_Acumula") = aNum(8).Value
            lsTablas(Icab).Fila("FechaMod") = 0
            lsTablas(Icab).Fila("HoraMod") = ""

            If SDbl(aAlf(0).Tag) = 0 Then
                lsTablas(Icab).Fila("Numero_Interno") = vNumInternoLeido
                lsTablas(Icab).Fila("PreFacturado") = False
                lsTablas(Icab).Fila("VendedorCli") = vRegCli("vendedor")
                aAlf(0).Tag = lsTablas(Icab).Insert(True)
            Else
                If vActualizaDocuModificado = True Then
                    lsTablas(Icab).Fila("FechaMod") = fnValidaFecha(Now.Date, SentidoFecha.F_Grabar)
                    lsTablas(Icab).Fila("HoraMod") = Format(TimeOfDay, "HH:mm")
                End If

                lsTablas(Icab).Update()
            End If

            If lsTablas(Icab).Status <> 0 Then
                sbERRORES(lsTablas(Icab), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Function
            Else
                If pActualizarNumerador = False Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icab).Tabla & " grabado.", vCodOper, "[Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & vNumInterno & "][Numero Interno=" & aAlf(0).Text & "-" & vNumInternoLeido & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                    sbGrabarLogGrabacionAlbaranes(Name, "Registro de " & lsTablas(Icab).Tabla & " grabado.", "[Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & vNumInterno & "][Numero Interno=" & aAlf(0).Text & "-" & vNumInternoLeido & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                Else
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icab).Tabla & " grabado.", vCodOper, "[Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][Numero Interno=" & aAlf(0).Text & "-" & vNumInternoLeido & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                    sbGrabarLogGrabacionAlbaranes(Name, "Registro de " & lsTablas(Icab).Tabla & " grabado.", "[Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][Numero Interno=" & aAlf(0).Text & "-" & vNumInternoLeido & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                End If
            End If
            '==============================================================================================================

            '---- actualizar los datos de las lineas del documento --------------
            '(por si se cambian en cabecera una vez que ya esta grabado)
            If lsTablas(Idet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Idet).Tabla_Parseada & " SET [Fecha]=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & ",[Cliente]='" & aAlf(3).Text & "' WHERE TipoDoc='" & aAlf(0).Text & "' and serie='" & aAlf(2).Text & "' and numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(Idet), Name, "[TipoDoc=" & aAlf(0).Text & "][serie=" & aAlf(2).Text & "][numero=" & vNumInterno & "]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If
            '--------------------------------------------------------------------



            '==============================================================================================================
            'GRABAR SI EL CLIENTE ES 99999 o DE PLATAFORMA
            '==============================================================================================================
            Try
                If aAlf(3).Text = "99999" Or vCliePlataforma = True Then '#plataforma#
                    '--------------------------------------------------------------------------------- 26/06/2019
                    'If lsTablas(iClie99999).GetEqual("Nif='" & aAlf(11).Text & "'") = False Then
                    '    lsTablas(iClie99999).AddNew()
                    '    vExiste = False
                    'End If
                    'lsTablas(iClie99999).Fila("Nombre") = aAlf(5).Text
                    'lsTablas(iClie99999).Fila("RazonSocial") = aAlf(6).Text
                    'lsTablas(iClie99999).Fila("Direccion") = aAlf(7).Text
                    'lsTablas(iClie99999).Fila("CP") = aAlf(8).Text
                    'lsTablas(iClie99999).Fila("Poblacion") = aAlf(9).Text
                    'lsTablas(iClie99999).Fila("Provincia") = aAlf(10).Text
                    'lsTablas(iClie99999).Fila("NIF") = aAlf(11).Text

                    'If vExiste = False Then
                    '    lsTablas(iClie99999).Insert()
                    'Else
                    '    lsTablas(iClie99999).Update()
                    'End If
                    '--------------------------------------------------------------------------------- 26/06/2019

                    Dim vRegCli99999 As DataRow
                    Dim vFiltro As String = ""

                    If aAlf(11).Text.Trim <> "" Then
                        vFiltro = "nif='" & aAlf(11).Text.Trim & "'"
                    Else
                        vFiltro = "Nombre='" & aAlf(5).Text.Trim & "'"
                    End If

                    Dim vSQL As String = "select id from " & lsTablas(iClie99999).Tabla_Parseada & " where " & vFiltro
                    vRegCli99999 = lsTablas(iClie99999).LeerRegistro_GetRow(vSQL)

                    If IsNothing(vRegCli99999) = True Then
                        With vRegistroCliente99999
                            .NIF = aAlf(11).Text.Trim
                            .Nombre = aAlf(5).Text.Trim.Replace("'", "").Replace(Chr(34), "")
                            .RazonSocial = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
                            .Direccion = aAlf(7).Text.Replace("'", "").Replace(Chr(34), "")
                            .CP = aAlf(8).Text
                            .Poblacion = aAlf(9).Text.Replace("'", "").Replace(Chr(34), "")
                            .Provincia = aAlf(10).Text.Replace("'", "").Replace(Chr(34), "")
                            .Telefono = aAlf(16).Text
                        End With

                        fnINSERT_Cliente99999(vRegistroCliente99999)
                    Else
                        Dim vSET As String = "Nif='" & aAlf(11).Text.Trim & "'," &
                                             "Nombre='" & aAlf(5).Text.Trim.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "RazonSocial='" & aAlf(6).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "Direccion='" & aAlf(7).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "CP='" & aAlf(8).Text & "'," &
                                             "Poblacion='" & aAlf(9).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "Provincia='" & aAlf(10).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "Telefono='" & aAlf(16).Text & "'" &
                                     " WHERE " & vFiltro

                        fnUPDATE_Registro(iClie99999, vSET)
                    End If

                    vRegCli99999 = Nothing
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Grabando cliente 99999 o Plataforma][Codigo=" & aAlf(3).Text & "] - " & ex.ToString)
            End Try
            '==============================================================================================================



            '==============================================================================================================
            'GRABAR RESUMEN FACTURACION
            '==============================================================================================================
            vExiste = True

            If aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D" Or aAlf(0).Text = "R" Or aAlf(0).Text = "T" Then
                If lsTablas(IResu).GetEqual("TipoDoc='" & vTdo & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "'") = False Then
                    lsTablas(IResu).AddNew()
                    vExiste = False
                End If

                lsTablas(IResu).Fila("TipoDoc") = vTdo
                lsTablas(IResu).Fila("Serie") = aAlf(2).Text
                lsTablas(IResu).Fila("LetraSerie") = pnSerie.Text
                lsTablas(IResu).Fila("Numero") = vNumInterno
                lsTablas(IResu).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
                'lsTablas(IResu).Fila("Cliente") = aAlf(3).Text
                lsTablas(IResu).Fila("Cliente") = vFacturarA
                lsTablas(IResu).Fila("ImporteNeto") = aNum(0).Value
                lsTablas(IResu).Fila("ImportePortes") = aNum(3).Value
                lsTablas(IResu).Fila("ImporteDto") = aNum(2).Value
                If GridIVA.get_ValueMatrix(1, 0) = 0 And GridIVA.get_ValueMatrix(2, 0) = 0 And GridIVA.get_ValueMatrix(3, 0) = 0 Then
                    lsTablas(IResu).Fila("Base1") = aNum(0).Value + aNum(3).Value - aNum(2).Value
                Else
                    lsTablas(IResu).Fila("Base1") = GridIVA.get_ValueMatrix(1, 0)
                End If
                lsTablas(IResu).Fila("IVA1") = GridIVA.get_ValueMatrix(1, 1)
                lsTablas(IResu).Fila("ImporteIVA1") = GridIVA.get_ValueMatrix(1, 2)
                lsTablas(IResu).Fila("Rec1") = GridIVA.get_ValueMatrix(1, 3)
                lsTablas(IResu).Fila("ImporteRec1") = GridIVA.get_ValueMatrix(1, 4)
                lsTablas(IResu).Fila("Base2") = GridIVA.get_ValueMatrix(2, 0)
                lsTablas(IResu).Fila("IVA2") = GridIVA.get_ValueMatrix(2, 1)
                lsTablas(IResu).Fila("ImporteIVA2") = GridIVA.get_ValueMatrix(2, 2)
                lsTablas(IResu).Fila("Rec2") = GridIVA.get_ValueMatrix(2, 3)
                lsTablas(IResu).Fila("ImporteRec2") = GridIVA.get_ValueMatrix(2, 4)
                lsTablas(IResu).Fila("Base3") = GridIVA.get_ValueMatrix(3, 0)
                lsTablas(IResu).Fila("IVA3") = GridIVA.get_ValueMatrix(3, 1)
                lsTablas(IResu).Fila("ImporteIVA3") = GridIVA.get_ValueMatrix(3, 2)
                lsTablas(IResu).Fila("Rec3") = GridIVA.get_ValueMatrix(3, 3)
                lsTablas(IResu).Fila("ImporteRec3") = GridIVA.get_ValueMatrix(3, 4)
                lsTablas(IResu).Fila("FPago") = aAlf(14).Text
                lsTablas(IResu).Fila("ImporteRet") = aNum(7).Value
                lsTablas(IResu).Fila("Impo_Recicla") = aNum(4).Value
                lsTablas(IResu).Fila("Impo_Acumula") = aNum(8).Value

                lsTablas(IResu).Fila("Pais") = aCbo(0).SelectedValue
                lsTablas(IResu).Fila("UsarIvaPais") = chkIvaPais.Checked

                If vExiste = False Then
                    lsTablas(IResu).Fila("PasadoConta") = False
                    lsTablas(IResu).Fila("NRecibo") = ""
                    lsTablas(IResu).Fila("Firmada") = False
                    lsTablas(IResu).Fila("SujetoPasivo") = False
                    lsTablas(IResu).Insert()
                Else
                    lsTablas(IResu).Update()
                End If

                If lsTablas(IResu).Status <> 0 Then
                    sbERRORES(lsTablas(IResu), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    aAlf(0).Focus()
                    Exit Function
                Else
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(IResu).Tabla & " grabado.", vCodOper, "[Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "]")
                End If

                '==============================================================================================================
                ' Grabo los Debitos
                '==============================================================================================================
                If (aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D" Or aAlf(0).Text = "T" Or aAlf(0).Text = "R") And aAlf(3).Text <> "99999" And vCliePlataforma = False Then '#plataforma#
                    If aAlf(0).Text = "D" Then vDocDebitos = "A" Else vDocDebitos = aAlf(0).Text
                    If aAlf(0).Text = "F" Or aAlf(0).Text = "T" Or aAlf(0).Text = "R" Then
                        sbGraba_Debitos(vDocDebitos, aFec(0).Text.Substring(6, 4), aAlf(2).Text, pnSerie.Text, vNumInterno, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), aAlf(3).Text, aNum(5).Value, True)
                        fnGraba_Cobros("T", vDocDebitos, aFec(0).Text.Substring(6, 4), aAlf(2).Text, pnSerie.Text, vNumInterno, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), aAlf(3).Text, aNum(5).Value, True, "C", "", "#")
                    Else
                        sbGraba_Debitos(vDocDebitos, aFec(0).Text.Substring(6, 4), aAlf(2).Text, pnSerie.Text, vNumInterno, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), aAlf(3).Text, aNum(5).Value, False)
                    End If
                End If
                '==============================================================================================================
            End If

            'ACTUALIZAR NUMERADOR INTERNO DEL DOCUMENTO GRABADO
            fnGrabarCabecera = True

            If pActualizarNumerador = True And IsNumeric(vNumInterno) = False Then sbActualizarNumeradorInterno()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

    'Grabar línea
    '(Devuelve el ID de la línea)
    Private Function fnGrabarLinea() As Integer
        Dim vReordena As Boolean = False
        Dim vExisteLinea As Boolean = False
        Dim vFinReordena As Integer
        Dim vGrabarEscandallo As Boolean = False  'si se modifica la referencia de una línea existente, hay que eliminar el escandallo de venta de esa línea y grabar el escandallo de l anueva referencia

        fnGrabarLinea = 0

        Try

            '==========================================================================
            'COMPROBAR SI ES LINEA INSERTADA Y HAY QUE REORDENAR
            '==========================================================================
            If vLineaInsertada Then
                vLineaInsertada = False
                vReordena = True
                If sv.Value - 1 = 1 Then 'Linea insertada en primera línea
                    vNLinea = 100
                Else
                    vNLinea = CGrid.Value(sv.Value - 2, vCNLin) + 1 'Linea insertada por el medio                
                End If
            Else
                If CGrid.Value(sv.Value - 1, vCNLin) = 0 Then 'Linea nueva
                    vNLinea = CGrid.Value(sv.Value - 2, vCNLin) + 100
                Else 'Linea modificada
                    vNLinea = CGrid.Value(sv.Value - 1, vCNLin)
                End If
            End If

            If vNumInterno = "" Then vNumInterno = "_" & Strings.Right(Now.ToString("HHmmssf"), 5) : vNumInternoLeido = vNumInterno

            vExisteLinea = lsTablas(Idet).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "' AND Linea=" & vNLinea)

            If vExisteLinea And vReordena Then 'REORDENAR LINEAS
                vFinReordena = Int(vNLinea / 100 + 1) * 100
                If lsTablas(iAuxDet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iAuxDet).Tabla_Parseada & " SET Linea=Linea+1 WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "' AND Linea>=" & vNLinea & " AND Linea<" & vFinReordena) = False Then
                    MsgBox("Error al insertar línea: " & lsTablas(iAuxDet).ErrorMsg, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(Idet), Name, "[Tabla=" & lsTablas(iAuxDet).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Function
                Else
                    'REORDENAR LINEAS DEL ESCANDALLO
                    If lsTablas(iEVta).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iEVta).Tabla_Parseada & " SET LineaDoc=LineaDoc+1 WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "' AND LineaDoc>=" & vNLinea & " AND LineaDoc<" & vFinReordena) = False Then
                        MsgBox("Error al insertar línea: " & lsTablas(Idet).ErrorMsg, MsgBoxStyle.Critical)
                        sbERRORES(lsTablas(iEVta), Name, "[Tabla=" & lsTablas(iEVta).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Function
                    End If
                    vExisteLinea = False
                    For i = sv.Value To Grid.Rows - 1
                        If CGrid.Value(i, vCNLin) = 0 Then Exit For
                        If CGrid.Value(i, vCNLin) >= vFinReordena Then Exit For
                        CGrid.Text(i, vCNLin) = CGrid.Value(i, vCNLin) + 1
                    Next
                End If
            End If
            '==========================================================================



            '==========================================================================
            'GRABAR LA LINEA
            '==========================================================================
            If vExisteLinea = False Then
                lsTablas(Idet).AddNew()
            Else
                lsTablas(Idet).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "' AND Linea=" & vNLinea)

                '---- Desactualizar el stock de la línea modificada --------
                If lsTablas(Idet).Fila("Escandallo") = True Then
                    If lsTablas(Idet).Fila("referencia") <> CGrid.Text(sv.Value - 1, vCRef) Then
                        sbEliminarEscandallo(vNLinea) 'eliminar escandallo grabado
                        If CGrid.Text(sv.Value - 1, vCEsc) = "S" Then vGrabarEscandallo = True 'grabar nuevo escandallo
                    End If
                Else
                    'comprobar si la referencia nueva tiene escandallo
                    If CGrid.Text(sv.Value - 1, vCEsc) = "S" Then vGrabarEscandallo = True 'grabar nuevo escandallo
                End If
                '-----------------------------------------------------------

                '=============================================================================================
                'COMPROBAR SI LA LINEA ES DE UN PEDIDO
                '(Para desactualizar la línea del pedido)
                '=============================================================================================                
                If lsTablas(Idet).Fila("NumPedido") <> "" Then
                    'Restar unidades 
                    fnActualizarLineaPedidoCliente(lsTablas(Idet).Fila("AnoPedido"), lsTablas(Idet).Fila("NumPedido").ToString.Substring(0, 3), lsTablas(Idet).Fila("NumPedido").ToString.Substring(4), lsTablas(Idet).Fila("LineaPedido"), "", 0, lsTablas(Idet).Fila("Unidades") * (-1))
                End If
                '=============================================================================================
            End If

            lsTablas(Idet).Fila("TipoDoc") = aAlf(0).Text
            lsTablas(Idet).Fila("Serie") = aAlf(2).Text
            lsTablas(Idet).Fila("LetraSerie") = pnSerie.Text
            lsTablas(Idet).Fila("Numero") = vNumInterno
            lsTablas(Idet).Fila("Linea") = vNLinea

            If vNLinea = 1 Then
                sbGrabarLogGrabacionAlbaranes(Name, "DETECTADA LINEA 1", "[vReordena=" & vReordena & "][vFinReordena=" & vFinReordena & "][CGrid.Value(sv.Value - 2, vCNLin)=" & CGrid.Value(sv.Value - 2, vCNLin) & "]")
            End If

            lsTablas(Idet).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(Idet).Fila("Cliente") = aAlf(3).Text
            lsTablas(Idet).Fila("Referencia") = CGrid.Text(sv.Value - 1, vCRef)
            lsTablas(Idet).Fila("Descripcion") = CGrid.Text(sv.Value - 1, vCDes)
            lsTablas(Idet).Fila("Almacen") = CGrid.Text(sv.Value - 1, vCAl)
            lsTablas(Idet).Fila("Unidades") = CGrid.Value(sv.Value - 1, vCCan)
            lsTablas(Idet).Fila("Precio") = CGrid.Value(sv.Value - 1, vCPre)
            lsTablas(Idet).Fila("Dto") = CGrid.Value(sv.Value - 1, vCDto)
            lsTablas(Idet).Fila("Dto2") = CGrid.Value(sv.Value - 1, vCDto2)
            lsTablas(Idet).Fila("Dto3") = CGrid.Value(sv.Value - 1, vCDto3)
            lsTablas(Idet).Fila("NetoUnitario") = CGrid.Value(sv.Value - 1, vCNet)
            lsTablas(Idet).Fila("TotalLinea") = CGrid.Value(sv.Value - 1, vCImp)
            lsTablas(Idet).Fila("IVA") = CGrid.Value(sv.Value - 1, vCIVA)
            lsTablas(Idet).Fila("Almacen") = CGrid.Text(sv.Value - 1, vCAl)
            lsTablas(Idet).Fila("AlmacenDeposito") = vAlmacenDeposito
            lsTablas(Idet).Fila("Etiqueta") = CGrid.Value(sv.Value - 1, vCEti)
            lsTablas(Idet).Fila("Impo_Recicla") = CGrid.Value(sv.Value - 1, vCRes)
            lsTablas(Idet).Fila("Impo_Acumula") = CGrid.Value(sv.Value - 1, vCResAcu)
            lsTablas(Idet).Fila("Escandallo") = fnLeerCheck(CGrid.Text(sv.Value - 1, vCEsc))
            lsTablas(Idet).Fila("trazabilidad") = fnLeerCheck(CGrid.Text(sv.Value - 1, vCTra))
            lsTablas(Idet).Fila("Lote") = CGrid.Text(sv.Value - 1, vCLot)
            lsTablas(Idet).Fila("FechaCaducidad") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCFCad), SentidoFecha.F_Grabar)
            lsTablas(Idet).Fila("AnoPedido") = CGrid.Text(sv.Value - 1, vCAPed)
            lsTablas(Idet).Fila("NumPedido") = CGrid.Text(sv.Value - 1, vCNPed)
            lsTablas(Idet).Fila("LineaPedido") = CGrid.Value(sv.Value - 1, vCLPed)

            If vExisteLinea = False Then
                lsTablas(Idet).Fila("Numero_Interno") = vNumInternoLeido
                Grid.set_TextMatrix(sv.Value - 1, vCId, lsTablas(Idet).Insert(True))
                fnGrabarLinea = CGrid.Value(sv.Value - 1, vCId)
            Else
                fnGrabarLinea = lsTablas(Idet).Fila("Id")
                lsTablas(Idet).Update()
            End If

            If lsTablas(Idet).Status = 0 Then
                '=============================================================================================
                'COMPROBAR SI LA LINEA ES DE UN PEDIDO
                '(Para actualizar el estado del pedido)
                '=============================================================================================                
                If CGrid.Text(sv.Value - 1, vCNPed) <> "" Then
                    'Sumar Unidades, actualizar 1ª fecha entrega y ultima fecha entrega
                    fnActualizarLineaPedidoCliente(CGrid.Text(sv.Value - 1, vCAPed), CGrid.Text(sv.Value - 1, vCNPed).ToString.Substring(0, 3), CGrid.Text(sv.Value - 1, vCNPed).ToString.Substring(4), CGrid.Text(sv.Value - 1, vCLPed), "", 0, CGrid.Value(sv.Value - 1, vCCan), aFec(0).Text)
                End If
                '=============================================================================================



                '---- ACTUALIZAR DATOS ARTICULO ---------------------
                '# NO SE CONTROLA ESCANDALLO DE VENTA # 05-02-2020
                'If CGrid.Text(sv.Value - 1, vCEsc) = "S" Then 
                '    If vExisteLinea = False Or vGrabarEscandallo = True Then 'GRABAR NUEVO ESCANDALLO (si la linea es nueva o si se cambió la referencia de linea existente)
                '        sbGrabarEscandalloVenta(vNLinea, CGrid.Text(sv.Value - 1, vCRef), CGrid.Value(sv.Value - 1, vCCan), vExisteLinea, CGrid.Text(sv.Value - 1, vCAl))
                '    Else 'ACTUALIZAR ESCANDALLO EXISTENTE                        
                '        sbActualizarEscandalloVenta(vNLinea, CGrid.Text(sv.Value - 1, vCRef), CGrid.Value(sv.Value - 1, vCCan))
                '    End If
                'Else
                '    If vExisteLinea = False Then
                '        sbActualizaDatosArticulo(CGrid.Text(sv.Value - 1, vCRef), fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar))
                '    End If
                'End If

                If vExisteLinea = False Then
                    sbActualizaDatosArticulo(CGrid.Text(sv.Value - 1, vCRef), fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar))
                End If
                '-------------------------------------------                

                'CREAR LOTE NUEVO 
                If CGrid.Text(sv.Value - 1, vCTra) = "S" And CGrid.Text(sv.Value - 1, vCLot) <> "" Then
                    sbCrearLote(CGrid.Text(sv.Value - 1, vCRef), CGrid.Text(sv.Value - 1, vCLot), CGrid.Text(sv.Value - 1, vCFCad), aFec(0).Text)
                End If
            Else
                vNLinea = 0
                fnGrabarLinea = 0
                sbERRORES(lsTablas(Idet), Name, "[vExisteLinea=" & vExisteLinea & "][vNumInterno=" & vNumInternoLeido & "][vNLinea=" & vNLinea & "][Fecha=" & aFec(0).Text & "][Unidades=" & CGrid.Value(sv.Value - 1, vCCan) & "][Precio=" & CGrid.Value(sv.Value - 1, vCPre) & "][Dto=" & CGrid.Value(sv.Value - 1, vCDto) & "][NetoUnitario=" & CGrid.Value(sv.Value - 1, vCNet) & "][TotalLinea=" & CGrid.Value(sv.Value - 1, vCImp) & "][IVA=" & CGrid.Value(sv.Value - 1, vCIVA) & "][Etiqueta=" & CGrid.Value(sv.Value - 1, vCEti) & "][ImpoRecicla=" & CGrid.Value(sv.Value - 1, vCRes) & "][Impo_Acumula=" & CGrid.Value(sv.Value - 1, vCResAcu) & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

            Grid.set_TextMatrix(sv.Value - 1, vCNLin, vNLinea) 'Nº orden linea

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbActivarCamposCliente(pActivar As Boolean)

        Try
            For i As Short = 5 To 11
                aAlf(i).Texto_Enabled = pActivar
            Next
            aAlf(16).Texto_Enabled = pActivar

            aCbo(0).Enabled = pActivar
            chkIvaPais.Enabled = pActivar
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarEscandalloVenta(pLineaDocumento As Short, pReferencia As String, pUnidades As Double)

        Try

            '====================================================================================================
            'ACTUALIZAR EL ESCANDALLO DE VENTA
            '====================================================================================================
            Dim vSQLCommand As New SqlClient.SqlCommand("UPDATE " & lsTablas(iEVta).Tabla_Parseada &
                                                        " SET [UnidadesDesc]=[Unidades]*" & Replace(pUnidades, ",", ".") &
                                                        " WHERE TipoDoc='" & aAlf(0).Text & "' and serie='" & aAlf(2).Text & "' and numero='" & vNumInterno & "' and Referencia='" & pReferencia & "' AND LineaDoc=" & pLineaDocumento, sqlConexion)

            If vSQLCommand.ExecuteNonQuery() = 0 Then 'ERROR AL ACTUALIZAR
                sbGrabarSicoLog(Name, "Error al actualizar escandallo venta", "[TipoDoc='" & aAlf(0).Text & "' and serie='" & aAlf(2).Text & "' and numero='" & vNumInterno & "' and Referencia='" & pReferencia & "' AND LineaDoc=" & pLineaDocumento & "]")
            End If

            vSQLCommand.Dispose()
            '====================================================================================================

        Catch ex As Exception
            sbOnERROR("modSicoGest", ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarNumerador(pTipoDoc As String)

        Try
            If vNumerador = aAlf(1).Text Then 'si el usuario pone un numerador inferior al propuesto, no se actualiza el numerador
                '---- ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO ---------------
                Do Until fnControlBloqueos(iNDocE, pnTipoDoc.Tag) = False
                    'bloqueo
                Loop
                '-----------------------------------------------------------------

                If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(2).Text & "'") = True Then
                    Select Case pTipoDoc 'aAlf(0).text
                        Case "A" : vNumerador = (lsTablas(iNDocE).Fila("UltNumA") + 1).ToString.PadLeft(6, "0")
                        Case "B" : vNumerador = (lsTablas(iNDocE).Fila("UltNumB") + 1).ToString.PadLeft(6, "0")
                        Case "C" : vNumerador = (lsTablas(iNDocE).Fila("UltNumC") + 1).ToString.PadLeft(6, "0")
                        Case "S" : vNumerador = (lsTablas(iNDocE).Fila("UltNumS") + 1).ToString.PadLeft(6, "0")
                        Case "D" : vNumerador = (lsTablas(iNDocE).Fila("UltNumD") + 1).ToString.PadLeft(6, "0")
                        Case "E", "F" : vNumerador = (lsTablas(iNDocE).Fila("UltNumF") + 1).ToString.PadLeft(6, "0")
                        Case "T" : vNumerador = (lsTablas(iNDocE).Fila("UltNumT") + 1).ToString.PadLeft(6, "0")
                        Case "R" : vNumerador = (lsTablas(iNDocE).Fila("UltNumR") + 1).ToString.PadLeft(6, "0")
                    End Select

                    '=============================================================================================
                    'Comprobar si existe documento con el nuevo numerador 
                    '=============================================================================================
                    'Dim vTDoc As String = IIf(aAlf(0).Text = "E" Or aAlf(0).Text = "F", "F", aAlf(0).Text)
                    Dim vTDoc As String = IIf(pTipoDoc = "E" Or pTipoDoc = "F", "F", pTipoDoc)

                    If vTDoc = "F" Then
                        Do Until IsNothing(lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "Factura='F' AND SerieFac='" & aAlf(2).Text & "' AND NFactura=" & vNumerador))
                            vNumerador = (vNumerador + 1).ToString.PadLeft(6, "0")
                        Loop
                    Else
                        Do Until IsNothing(lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "TipoDoc='" & vTDoc & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumerador & "'"))
                            vNumerador = (vNumerador + 1).ToString.PadLeft(6, "0")
                        Loop
                    End If
                    '=============================================================================================

                    Select Case pTipoDoc ' aAlf(0).Text
                        Case "A" : lsTablas(iNDocE).Fila("UltNumA") = vNumerador
                        Case "B" : lsTablas(iNDocE).Fila("UltNumB") = vNumerador
                        Case "C" : lsTablas(iNDocE).Fila("UltNumC") = vNumerador
                        Case "S" : lsTablas(iNDocE).Fila("UltNumS") = vNumerador
                        Case "D" : lsTablas(iNDocE).Fila("UltNumD") = vNumerador
                        Case "E", "F" : lsTablas(iNDocE).Fila("UltNumF") = vNumerador
                        Case "T" : lsTablas(iNDocE).Fila("UltNumT") = vNumerador
                        Case "R" : lsTablas(iNDocE).Fila("UltNumR") = vNumerador
                    End Select

                    lsTablas(iNDocE).Update()
                    If lsTablas(iNDocE).Status <> 0 Then
                        sbERRORES(lsTablas(iNDocE), Name, "[TipoDoc=" & pTipoDoc & "][Serie=" & aAlf(2).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Else
                        aAlf(1).Text = vNumerador
                    End If
                Else
                    If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                        sbERRORES(lsTablas(iNDocE), Name, "[TipoDoc=" & pTipoDoc & "][Serie=" & aAlf(2).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbAnterior()

        Try
            If lsTablas(Icab).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            '---- COMPROBAR SI EL DOCUMENTO ESTA GRABADO -----
            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then
                MsgBox("El documento no esta grabado.", MsgBoxStyle.Exclamation)
                aFec(0).Focus()
                Exit Sub
            End If
            '--------------------------------------------------

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(Icab).MoveLast()
            Else
                lsTablas(Icab).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(Icab).MovePrevious()
            End If

            If lsTablas(Icab).Status <> 0 And lsTablas(Icab).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(Icab), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aFec(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar()

        Try

            If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() : Exit Sub

            If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                aAlf(3).Focus()
                Exit Sub
            End If

            '---- COMPROBAR SI YA ESTA FACTURADO ------
            If IsNumeric(aAlf(0).Tag) = True Then
                If (aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C") And pnFacturado.Text <> "" Then
                    MsgBox("Este albarán ya está facturado." & vbCrLf & "No se puede borrar ni modificar.", MsgBoxStyle.Information)
                    aFec(0).Focus()
                    Exit Sub
                End If
            End If
            '------------------------------------------

            '---- Comprobar si el albaran tiene pedido asignado -------- D1-203
            '(Para mostrar el Nº de pedido antes de eliminar)
            Dim vMensaje As String = "Confirme la eliminación del registro."
            For r As Short = 1 To sv.Maximum - 1
                If CGrid.Text(r, vCNPed) <> "" Then
                    vMensaje = "El albaran contiene pedido Nº " & CGrid.Text(r, vCNPed) & "." & vbCrLf & vbCrLf & vMensaje
                    Exit For
                End If
            Next
            '-----------------------------------------------------------

            If MsgBox(vMensaje, MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(3).Focus()
                Exit Sub
            End If

            lsTablas(Icab).MoveFrist()
            lsTablas(Icab).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(Icab).Delete()

            If lsTablas(Icab).Status <> 0 Then
                sbERRORES(lsTablas(Icab), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                'Eliminar líneas

                'If lsTablas(Idet).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = True Then
                ' sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idet).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "]")

                If lsTablas(Idet).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idet).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]")
                End If

                For vLinea = 1 To sv.Maximum - 1
                    '---- ACTUALIZAR STOCK ------------------------------------------------------------------------------
                    If CGrid.Text(vLinea, vCRef) <> "." And CGrid.Text(vLinea, vCRef).ToString.ToUpper <> "NR" Then
                        If CGrid.Text(vLinea, vCEsc) = "S" Then
                            sbEliminarEscandallo()
                        End If
                    End If
                    '----------------------------------------------------------------------------------------------------

                    '=============================================================================================
                    'COMPROBAR SI LA LINEA ES DE UN PEDIDO
                    '(Para desactualizar la línea del pedido)
                    '=============================================================================================                
                    If CGrid.Text(vLinea, vCNPed) <> "" Then
                        'Restar unidades y kg entregados
                        fnActualizarLineaPedidoCliente(CGrid.Text(vLinea, vCAPed), CGrid.Text(vLinea, vCNPed).ToString.Substring(0, 3), CGrid.Text(vLinea, vCNPed).ToString.Substring(4), CGrid.Value(vLinea, vCLPed), "", 0, CGrid.Value(vLinea, vCCan) * (-1))
                    End If
                    '=============================================================================================
                Next

                If aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D" Or aAlf(0).Text = "R" Or aAlf(0).Text = "T" Then
                    '=================================================================================================
                    'ELIMINAR RESUMEN DE FACTURACION
                    '=================================================================================================
                    Dim vTD As String = aAlf(0).Text

                    If aAlf(0).Text = "F" Or aAlf(0).Text = "E" Then
                        vTD = "F"
                    Else
                        If aAlf(0).Text = "D" Then
                            vTD = "A"
                        End If
                    End If

                    If lsTablas(IResu).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(IResu).Tabla_Parseada & " WHERE TipoDoc='" & vTD & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "'") = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(IResu).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & vTD & "][Serie=" & aAlf(2).Text & "][Numero=" & vNumInterno & "]")
                    End If
                    '=================================================================================================



                    '=================================================================================================
                    'Borro los debitos 
                    '=================================================================================================
                    If (aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D") And aAlf(3).Text <> "99999" And vCliePlataforma = False Then '#plataforma#
                        If aAlf(0).Text = "D" Then vDocDebitos = "A" Else vDocDebitos = aAlf(0).Text
                        If lsTablas(Idebitos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE Tipo_Doc='" & vDocDebitos & "' and Año='" & aFec(0).Text.Substring(6, 4) & "' and Serie='" & aAlf(2).Text & "' and Numero_Ftra='" & aAlf(1).Text & "'") = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idebitos).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "]")
                        End If

                        If aAlf(0).Text = "F" Then
                            If lsTablas(Icobros).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE Tipo_Ftra='" & vDocDebitos & "' and Año='" & aFec(0).Text.Substring(6, 4) & "' and Serie='" & aAlf(2).Text & "' and Numero_Factura='" & aAlf(1).Text & "'") = True Then
                                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "]")
                            End If
                        End If
                    End If
                    '=================================================================================================                    
                End If



                '=================================================================================================
                'ELIMINAR LOS Nº DE SERIE DEL DOCUMENTO
                '=================================================================================================                    
                fnActualizarAsignacionNSerie("NDocumento='',LDocumento='0'", "NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumInterno & "'")
                '=================================================================================================



                '=================================================================================================
                'ACTUALIZAR 'DocAbono' en [REPARACIONES]
                '=================================================================================================                    
                fnUPDATE_Registro(iRep, "DocAbono='' WHERE DocAbono='" & aAlf(0).Text & "-" & aAlf(2).Text & "-" & aAlf(1).Text & "'")
                '=================================================================================================                    

                vNumInterno = "" 'D1-242
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub


    Private Sub sbCalcularTotalDocumento()
        'Dim vSQL As SqlClient.SqlDataReader
        Dim vSQL As String = ""
        Dim vTotalRes As Double = 0
        Dim vTotalAcumula As Double = 0
        Dim vTotalNeto As Double = 0
        Dim vImpDto As Double = 0
        Dim vImpRet As Double = 0
        Dim vTotalDocumento As Double = 0
        Dim vBase(3) As Double
        Dim vImpIVA As Double = 0 'auxiliar para calcular importe IVA
        Dim vImpREC As Double = 0 'auxiliar para calcular importe REC
        Dim vImpDtoIVA1 As Double = 0
        Dim vImpDtoIVA2 As Double = 0
        Dim vImpDtoIVA3 As Double = 0
        Dim vSelecCodIVA As String = "isnull((select codigo FROM " & lsTablas(iIVA).Tabla_Parseada & " where IVA=d.IVA),0) as CodIVA"


        '---- Calcular total residuos --------
        SumaReciclaje = 0
        SumaAcumulado = 0
        vVaciaReciclaje = True

        If IsNothing(vRegCli) = False Then
            If vRegCli("ExentoReciclaje") = False Then
                For r As Short = 1 To sv.Maximum - 1
                    If CGrid.Text(r, vCRef) <> "." And CGrid.Text(r, vCRef) <> "NR" And CGrid.Text(r, vCRef) <> "NRSC" Then
                        vRegResiduos = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & CGrid.Text(r, vCRef) & "'")
                        If IsNothing(vRegResiduos) = False Then
                            If vRegResiduos("Reciclaje").ToString.Trim <> "" Then
                                SbCalcula_Residuos(CGrid.Value(r, vCCan), PuntoVerde, vRegResiduos("Reciclaje"), "", CGrid.Value(r, vCRes), True, False, vVaciaReciclaje)
                                vTotalRes = SumaReciclaje
                                vVaciaReciclaje = False
                            End If

                            If vRegResiduos("Acumula").ToString.Trim <> "" Then
                                SbCalcula_Residuos(CGrid.Value(r, vCCan), PuntoVerde, "", vRegResiduos("Acumula"), CGrid.Value(r, vCResAcu), False, True, vVaciaReciclaje)
                                vTotalAcumula = SumaAcumulado
                                vVaciaReciclaje = False
                            End If
                        End If
                    End If
                Next
            End If
        End If
        '------------------------------------



        '---- Limpiar Grid IVAS ----
        For f As Short = 1 To 3
            For c As Short = 0 To 4
                GridIVA.set_TextMatrix(f, c, "")
            Next
        Next
        '---------------------------                        



        'vSQL = lsTablas(Idet).SeleccionarSQLaDataReader("select SUM(TotalLinea) as TotalLin, IVA, " & vSelecCodIVA & " FROM " & lsTablas(Idet).Tabla_Parseada & " d WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "' and referencia<>'.' GROUP BY IVA ORDER BY IVA DESC")
        'vSQL = "select SUM(TotalLinea) as TotalLin, IVA, " & vSelecCodIVA & " FROM " & lsTablas(Idet).Tabla_Parseada & " d WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "' and referencia<>'.' GROUP BY IVA ORDER BY IVA DESC"
        vSQL = "select SUM(TotalLinea) as TotalLin, IVA FROM " & lsTablas(Idet).Tabla_Parseada & " d WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumInterno & "' and referencia<>'.' GROUP BY IVA ORDER BY IVA DESC"

        fnAbreTablaAux(iAux2, Idet, Me.Name)
        lsTablas(iAux2).Lector_Cargar(vSQL)

        Try

            If IsNothing(lsTablas(iAux2).Lector) = False Then
                Do Until lsTablas(iAux2).Lector.Read = False
                    If IsDBNull(lsTablas(iAux2).Lector("TotalLin")) = False Then
                        vTotalNeto = vTotalNeto + lsTablas(iAux2).Lector("TotalLin")

                        If aAlf(15).Text = "0" Then 'exento IVA
                            vTotalDocumento = vTotalNeto + aNum(3).Value + vTotalRes + vTotalAcumula
                        Else
                            For i As Short = 1 To 3
                                '---- sumar portes y residuos a la base más alta -----
                                If i = 1 Then
                                    If aNum(3).Value + vTotalRes + vTotalAcumula <> 0 Then 'portes + total residuos
                                        vBase(i) = aNum(3).Value + vTotalRes + vTotalAcumula
                                    End If
                                End If
                                '-----------------------------------------------------

                                If vPIVA(i) = lsTablas(iAux2).Lector("IVA") Then '%iva
                                    vBase(i) = vBase(i) + lsTablas(iAux2).Lector("TotalLin")
                                End If
                            Next
                        End If
                    End If
                Loop
            End If

            '============================================================================================
            'Calcular importe Descuento 
            '============================================================================================
            If aNum(1).Value <> 0 Then
                vImpDto = fnCalculoDecimales(vTotalNeto * (aNum(1).Value / 100), 2)

                If aAlf(15).Text = "0" Then 'exento IVA
                    vTotalDocumento = vTotalDocumento - vImpDto
                Else
                    '---- Aplicar el %dto proporcionalmente según la base ------------
                    vImpDtoIVA2 = (vBase(2) * vImpDto) / vTotalNeto  '(Base * ImpDto) / TotalNeto
                    vImpDtoIVA3 = (vBase(3) * vImpDto) / vTotalNeto  '(Base * ImpDto) / TotalNeto
                    vImpDtoIVA1 = vImpDto - vImpDtoIVA2 - vImpDtoIVA3
                    vBase(1) = fnCalculoDecimales(vBase(1) - vImpDtoIVA1, 2) : vImpDtoIVA1 = 0
                    vBase(2) = fnCalculoDecimales(vBase(2) - vImpDtoIVA2, 2) : vImpDtoIVA2 = 0
                    vBase(3) = fnCalculoDecimales(vBase(3) - vImpDtoIVA3, 2) : vImpDtoIVA3 = 0
                    '-----------------------------------------------------------------
                End If
            End If
            '============================================================================================            

            '============================================================================================
            'Cargar bases en la Grid
            '============================================================================================
            If aAlf(15).Text <> "0" Then '0=exento IVA
                For i As Short = 1 To 3
                    vImpIVA = 0 : vImpREC = 0
                    If vBase(i) <> 0 Then
                        GridIVA.set_TextMatrix(i, 0, Format(vBase(i), "#,##0.00")) 'base
                        GridIVA.set_TextMatrix(i, 1, Format(vPIVA(i), "0.00")) '%IVA
                        vImpIVA = fnCalculoDecimales((vBase(i) * vPIVA(i)) / 100, 2)
                        GridIVA.set_TextMatrix(i, 2, Format(vImpIVA, "#,##0.00")) 'Cuota IVA

                        If aAlf(15).Text = "S" Then 'Recargo
                            GridIVA.set_TextMatrix(i, 3, Format(vPREC(i), "0.00")) '%Rec
                            vImpREC = fnCalculoDecimales((vBase(i) * vPREC(i)) / 100, 2)
                            GridIVA.set_TextMatrix(i, 4, Format(vImpREC, "#,##0.00")) 'Cuota Rec
                        Else
                            GridIVA.set_TextMatrix(i, 3, "") '%Rec
                            vImpREC = 0
                            GridIVA.set_TextMatrix(i, 4, "") 'Cuota Rec
                        End If
                    End If

                    vTotalDocumento = vTotalDocumento + vBase(i) + vImpIVA + vImpREC
                Next

            End If
            '============================================================================================

            '============================================================================================
            'Calcular importe retención
            '============================================================================================
            aNum(7).Value = 0
            If aNum(6).Value <> 0 Then
                aNum(7).Value = fnCalculoDecimales(vTotalNeto * aNum(6).Value / 100, vDecimales.Venta)
            End If
            '============================================================================================

            aNum(0).Value = vTotalNeto      'Total Neto
            aNum(2).Value = vImpDto         'importe dto 
            aNum(4).Value = vTotalRes       'importe residuos
            aNum(8).Value = vTotalAcumula   'Importe Acumulado
            aNum(5).Value = vTotalDocumento - aNum(7).Value  'total documento - importe retención

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(lsTablas(iAux2).Lector) = False Then
            lsTablas(iAux2).Lector_Cerrar()
        End If

        fnCierraTablaAux(lsTablas(iAux2))

    End Sub

    'pLeerArticulo=Indica si hay que leer los datos de la ficha del articulo
    Private Sub sbCargaDatosArticulo(ByVal vReferencia As String, Optional pLeerArticulo As Boolean = False)

        Try

            If vReferencia.ToUpper = "NR" Or vReferencia.ToUpper = "NRSC" Or vReferencia = "." Or vReferencia = "" Then
                sbLimpiarArticulo(False)
            Else 'buscar articulo
                '---- Lote de la línea -------------------------------------------------
                aAlfG(vIdxRef).Tag = CGrid.Text(sv.Value, vCTra) 'trazabilidad
                pnLote.Text = CGrid.Text(sv.Value, vCLot)
                pnFCaducidad.Text = CGrid.Text(sv.Value, vCFCad)
                ' pnTrazabilidad.Visible = fnLeerCheck(aAlfG(vIdxRef).Tag) 'mostrar información del lote
                '-----------------------------------------------------------------------

                '---- Información del articulo --------------------------------                    
                sbLeerUltimosPrecios(vReferencia) 'leer ultimos precios
                '--------------------------------------------------------------

                ' Pongo lo Pendiente de Recibir
                aNum(10).Value = fnPendienteRecibir(vReferencia) 'Stock pendiente de recibir

                '---- leer stock almacenes ------------------------------------
                sbLimpiarGridStock()

                Dim vArr() As Double = fnDameStockArray(vReferencia)
                If vArr.Count = 1 Then Exit Sub

                For i As Short = 1 To GridA.Rows - 1
                    If GridA.get_TextMatrix(i, vCCodAl) = "" Then Exit For
                    If vArr.Length > 1 Then
                        GridA.set_TextMatrix(i, vCAU, vArr(GridA.get_TextMatrix(i, vCCodAl)))
                    End If
                    If GridA.get_ValueMatrix(i, vCAU) = 0 Then GridA.set_TextMatrix(i, vCAU, "")
                Next
                '--------------------------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCargarIVAS(pFecha As String, ByVal pPais As String)
        Dim i As Short = 1

        Try

            If vFecAnt(1) < fnValidaFecha(pFecha, SentidoFecha.F_Grabar) Then 'IVAS actuales                
                '---- CARGAR IVAS ACTUALES ------------------------
                fnAbreTablaAux(iAux1, iIVA, Me.Name)
                'lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "", "IVA DESC")
                lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "Pais='" & pPais & "'", "IVA DESC")
                If lsTablas(iAux1).Lector.HasRows Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        vIVA(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("iva")
                        vREC(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("rec")

                        vPIVA(i) = lsTablas(iAux1).Lector("iva")
                        vPREC(i) = lsTablas(iAux1).Lector("rec")

                        i = i + 1
                    Loop

                Else
                    MsgBox("No hay Iva definido para " & aCbo(0).Text & ControlChars.CrLf & "Debe crearlo", MsgBoxStyle.Information)
                    sbCargarIVAS(pFecha, "ES") ' Se recargan los ivas de España
                End If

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

    Private Sub sbCargarIVAS_Anteriores(ByVal pPais As String)
        Dim i As Short = 1
        Try

            '---- cargar IVAS anteriores -----
            lsTablas(iIVAa).Lector_Cargar("*", lsTablas(iIVAa).Tabla, "Pais='" & pPais & "'", "IVA DESC")
            If lsTablas(iIVAa).Lector.HasRows Then
                Do Until lsTablas(iIVAa).Lector.Read = False
                    vIVAAnt(lsTablas(iIVAa).Lector("codigo")) = lsTablas(iIVAa).Lector("iva")
                    vRECAnt(lsTablas(iIVAa).Lector("codigo")) = lsTablas(iIVAa).Lector("rec")
                    vFecAnt(lsTablas(iIVAa).Lector("codigo")) = lsTablas(iIVAa).Lector("FechaFin")

                    vPIVAAnt(i) = lsTablas(iIVAa).Lector("iva")
                    vPRECAnt(i) = lsTablas(iIVAa).Lector("rec")

                    i = i + 1
                Loop
            End If
            lsTablas(iIVAa).Lector_Cerrar()
            '---------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguracionGrid_Stock()

        Try
            '======================================================================================================================
            'CONFIGURAR GRID
            '======================================================================================================================            
            GridA.Rows = 1
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpFontBold, 0, 0, 0, GridA.Cols - 1) = True 'Poner Negrita a cabeceras
            GridA.set_ColHidden(vCCodAl, True) 'Ocultar columna 'Código Alamcén'

            '---- Tipo datos de columna ---------------------------------------------
            GridA.set_ColDataType(vCAU, GetType(Double)) 'Stock actual unidades
            '------------------------------------------------------------------------

            If vDecimales.Unidades > 0 Then
                GridA.set_ColFormat(vCAU, "#,##0." & StrDup(vDecimales.Unidades, "0"))
            Else
                GridA.set_ColFormat(vCAU, "#,##0")
            End If

            GridA.set_TextMatrix(0, vCAlSt, "Almacén")
            GridA.set_ColWidth(vCAlSt, 200)
            GridA.set_TextMatrix(0, vCAU, "Stock Actual") 'Actual                
            GridA.set_ColWidth(vCAU, 90)

            'Ancho Grid
            GridA.Width = GridA.get_ColWidth(vCAlSt) + GridA.get_ColWidth(vCAU)

            '---- Alineación de columnas -----------------------------------------------            
            GridA.set_FixedAlignment(vCAU, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignRightCenter)
            GridA.set_ColAlignment(vCAlSt, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignLeftCenter)
            '---------------------------------------------------------------------------
            '======================================================================================================================

            vCadenaAlmacenes = "|"

            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================            

            lsTablas(iAlm).Lector_Cargar("codigo,nombre,Actualiza", lsTablas(iAlm).Tabla, "actualiza='true'", "codigo")
            Do Until lsTablas(iAlm).Lector.Read = False
                'If lsTablas(iAlm).Lector("Actualiza") = True Then
                GridA.AddItem(lsTablas(iAlm).Lector("Codigo") & vbTab & lsTablas(iAlm).Lector("Codigo") & "-" & lsTablas(iAlm).Lector("Nombre"))
                'End If
                vCadenaAlmacenes = vCadenaAlmacenes + lsTablas(iAlm).Lector("Codigo") + "|"
            Loop
            lsTablas(iAlm).Lector_Cerrar()
            GridA.Tag = GridA.Rows - 1  'guardar el nº de almacenes cargados (para limpiar las celdas)
            If GridA.Rows < 5 Then GridA.Rows = 5
            '======================================================================================================================



            '======================================================================================================================
            'CONFIGURAR PROPIEDADES SEGUN LINEAS CARGADAS
            '======================================================================================================================
            'Color columnas stock actual
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpForeColor, 1, vCAU, GridA.Rows - 1, vCAU) = Color.Blue

            'Ajustar ancho de la grid según barra scroll
            If GridA.ScrollBarsVisible = ScrollBars.Both Or GridA.ScrollBarsVisible = ScrollBars.Vertical Then
                GridA.Width = GridA.Width + 17
            End If
            '======================================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Flechas = sv
            CGrid.Boton = FocoG
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaConNumero
            CGrid.AnchoColumnaFija = 30
            CGrid.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGrid)

            CGrid.CtrlTexto = aAlfG
            CGrid.CtrlNumero = aNumG

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0

            Dim vNLineas As Integer = Int((pnMedio.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid


            ' Titulos: Cabeceras de la Grid            
            '                     1          2       3      4        5      6       7      8       9   10     11   12      13   14       15          16          17       18    19      20         21            22        23      24           25
            CGrid.Titulos = "Referencia|Descripción| Al |Cantidad|Precio| %Dt.1 | %Dt.2 | %Dt.3 |Neto|Importe|Eti.|%IVA |NLinea|Id|ModDescripcion|Escandallo|Trazabilidad|Lote|F.Cad|PrecioRes|PrecioAcumulado|AñoPedido|NPedido|LineaPedido|NReparacion"
            '                     1          2       3      4       5      6      7     8       9    10     11   12      13           14          15          16     17   18      19          20            21       22       23
            'CGrid.Titulos = "Referencia|Descripción| Al |Cantidad|Precio| %Dto. |Neto|Importe|    |%IVA |NLinea|Id|ModDescripcion|Escandallo|Trazabilidad|Lote|F.Cad|PrecioRes|PrecioAcumulado|AñoPedido|NPedido|LineaPedido"


            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                                1                                      2 3 4 5 6 7 8 9 0 1 2
            CGrid.NumCar = vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "4002101005050510100205"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2 3                             4                                           5                       6 7 8                     9                                         10                                     1 2
            CGrid.Decimales = "001000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0") & "020202" & vDecimales.Venta.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0") & "0002"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789012
            CGrid.Alinear = "002111111111"
            CGrid.AlinearCab = "222222222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789012
            CGrid.TipoCampo = "AAANNNNNNNNN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 25
            CGrid.ColInvisible = 13

            CGrid.Config_Grid()

            aNumG(vIdxNet).Texto_Enabled = False
            aNumG(vIdxIVA).TabStop = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_UltimosPrecios()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridUP)
            CGridUP.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridUP.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridUP.MostrarCeroEnColumnas = ""
            CGridUP.Tabla = GridUP
            CGridUP.Forma = Me
            CGridUP.NumLineas = 4

            ' Titulos: Cabeceras de la Grid            
            '                     0    1    2  
            CGridUP.Titulos = "Nº Doc.|Fecha|%Dto.|Precio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2
            CGridUP.NumCar = "012010006015"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1                      2      
            CGridUP.Decimales = "000002" & vDecimales.Venta.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012
            CGridUP.Alinear = "2211"
            CGridUP.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012
            CGridUP.TipoCampo = "AANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridUP.NumCol = 4
            CGridUP.ColInvisible = 0

            CGridUP.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            For i As Integer = 0 To GridUP.Cols - 1
                vAncho = vAncho + GridUP.get_ColWidth(i)
            Next

            If vConfig.UltimosPrecios > CGridUP.NumLineas Then 'Controlar scroll
                vAncho = vAncho + 18
            End If
            'GridUP.Width = vAncho + 2
            GridUP.ExtendLastCol = True
            '-----------------------------------------------------------

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'ACTIVA/DESACTIVA LOS ALF DE LOS DATOS DE CLIENTE
    Private Sub sbControlAlfCliente(pActivar As Boolean)

        Try

            For i As Short = 5 To 11
                aAlf(i).Texto_Enabled = pActivar
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[pActivar=" & pActivar & "]")
        End Try

    End Sub

    'pLineaDocumento=0 --> Elimina todas las líneas de escandallo del documento
    Private Sub sbEliminarEscandallo(Optional pLineaDocumento As Short = 0)
        Dim vFiltro As String = "TipoDoc='" & aAlf(0).Text & "' and serie='" & aAlf(2).Text & "' and numero='" & vNumInterno & "'"
        Dim vSQL As String = "DELETE FROM " & lsTablas(iEVta).Tabla_Parseada & " WHERE " & vFiltro

        If pLineaDocumento <> 0 Then 'eliminar el escandallo de la linea indicada
            vSQL = vSQL & " AND LineaDoc=" & pLineaDocumento
            vFiltro = vFiltro & " AND LineaDoc=" & pLineaDocumento
        End If

        Dim vSQLCommand As New SqlClient.SqlCommand(vSQL, sqlConexion)

        Try

            vSQLCommand.ExecuteNonQuery()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vSQLCommand) = False Then vSQLCommand.Dispose()

    End Sub

    Private Sub sbEnviarEmail()

        vValorado = True

        Try

            If aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C" Then '¿ALBARAN VALORADO?
                If MsgBox("¿Enviar albarán valorado?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbNo Then vValorado = False
            End If

            sbImprimir(aAlf(0).Text, True)

            With vRegInternet
                If aAlf(3).Text <> "99999" And vCliePlataforma = False Then '#plataforma#
                    .Para = vRegCli("Email")
                Else
                    .Para = ""
                End If

                Select Case aAlf(0).Text
                    Case "A", "B", "C"
                        .Asunto = vCorreo.DatosEnvioAlbaranes.Asunto

                        If vCorreo.DatosEnvioAlbaranes.NumeroEnAsunto = True Then
                            .Asunto = .Asunto & aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text
                        End If

                        .CC = ""
                        .CCO = ""
                        .Mensaje = vCorreo.DatosEnvioAlbaranes.Mensaje

                    Case Else
                        .Asunto = vCorreo.DatosEnvioFacturas.Asunto

                        If vCorreo.DatosEnvioFacturas.NumeroEnAsunto = True Then
                            .Asunto = .Asunto & aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text
                        End If

                        .CC = ""
                        .CCO = ""
                        .Mensaje = vCorreo.DatosEnvioFacturas.Mensaje
                End Select

                .Adjuntar = vNombreDoc & ".pdf"
            End With

            vIdxTablaBusca = iCli 'indice de tabla para la busqueda de destinatarios
            vEnvioEmail = "C"
            AbreForm(frmEnvioEmail, True, Me)
            frmEnvioEmail.Dispose()

            If vTraspasa = "OK" Then 'enviado correctamente
                vTraspasa = ""
                sbGrabarEnvioEmail(aAlf(0).Text, aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text, aAlf(3).Text, vRegInternet.Para, vRegInternet.CC, vRegInternet.CCO)
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        vGrabar = True
        vValorado = True

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                aAlf(0).Focus()
                Exit Sub
            End If



            '---- COMPROBAR DEMO ---------------------------------------
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iCOfe).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '-----------------------------------------------------------


            If aAlf(1).Text.Trim = "" Then
                aAlf(1).Focus()
                Exit Sub
            End If



            '---- COMPROBAR SI HAY CLIENTE Y LINEAS ------------
            If aAlf(3).Text.Trim = "" Then
                MsgBox("Introducir cliente.", MsgBoxStyle.Exclamation)
                aAlf(3).Focus()
                Exit Sub
            End If

            If aAlf(4).Text.Trim = "" Then
                MsgBox("Introducir 'Tramitado Por'.", MsgBoxStyle.Exclamation)
                aAlf(4).Focus()
                Exit Sub
            End If

            If sv.Maximum = 1 Then
                MsgBox("El documento no tiene líneas.", MsgBoxStyle.Exclamation)
                aAlfG(CGrid.PrimerText).Focus()
                Exit Sub
            End If
            '---------------------------------------------------



            '---- COMPROBAR SI YA ESTA FACTURADO ------
            If (aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C") And pnFacturado.Text <> "" Then
                vGrabar = False
                MsgBox("Este albarán ya está facturado." & vbCrLf & "No se puede borrar ni modificar.", MsgBoxStyle.Information)
            Else
                '---- comprobar si faltan nº de serie ----
                '(Se avisa si faltan nº de serie, pero se deja continuar)
                fnComprobarFaltaNSeries()
                '-----------------------------------------
            End If
            '------------------------------------------



            '===========================================================================================================            
            'GRABAR CABECERA
            '===========================================================================================================
            If vGrabar = True Then
                'If fnCamposObligatoriosOK(Me) = False Then Exit Sub
                fnGrabarCabecera(True)
            End If
            '===========================================================================================================



            '=========================================================================================
            'GRABAR ARCHIVO DOCUMENTAL
            '=========================================================================================
            '# VIEJO ####################################################################
            '    If aAlf(0).Text <> "T" And aAlf(0).Text <> "R" Then
            '        If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then

            '            If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
            '                vTiempoDoc = 0
            '                sbMostrarMensaje("Archivo Documental", "Generando Archivo Documental")

            '                sbImprimir(True)

            '                '---- Comprobar si ya esta generado el archivo -------------------------
            '                Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
            '                    Threading.Thread.Sleep(1000)
            '                    vTiempoDoc = vTiempoDoc + 1
            '                Loop
            '                '-----------------------------------------------------------------------

            '                Try

            '                    If aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C" Then
            '                        IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.Albaranes & "\" & vNombreDoc & ".pdf", True)
            '                    End If

            '                    If aAlf(0).Text = "D" Or aAlf(0).Text = "E" Or aAlf(0).Text = "F" Then
            '                        IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.Facturas & "\" & vNombreDoc & ".pdf", True)
            '                    End If

            '                Catch ex As Exception
            '                    sbOnERROR(Name, ex.ToString)
            '                End Try

            '                IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

            '                If aAlf(0).Text = "A" Then vDocudocumental = "AA" : vTitudocumental = "Albarán Abono"
            '                If aAlf(0).Text = "B" Then vDocudocumental = "AB" : vTitudocumental = "Albarán Crédito"
            '                If aAlf(0).Text = "C" Then vDocudocumental = "AC" : vTitudocumental = "Albarán Contado"
            '                If aAlf(0).Text = "D" Then vDocudocumental = "FD" : vTitudocumental = "Factura Rectificativa"
            '                If aAlf(0).Text = "E" Then vDocudocumental = "FE" : vTitudocumental = "Factura Crédito"
            '                If aAlf(0).Text = "F" Then vDocudocumental = "FC" : vTitudocumental = "Factura Contado"

            '                sbGraba_Gestion_Documental(aAlf(3).Text, aAlf(5).Text, vDocudocumental, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), vNombreDoc, vTitudocumental)
            '                sbOcultarMensaje(Me)

            '            End If
            '        End If
            '    End If
            'End If
            '# VIEJO ####################################################################

            Try

                If aAlf(0).Text <> "T" And aAlf(0).Text <> "R" Then
                    If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" And vRutaArchivoDocumental.PdfFacturas = True Then
                        If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo documental...", False)

                            vTiempoDoc = 0

                            sbImprimir(aAlf(0).Text, True)

                            '---- Comprobar si ya esta generado el archivo -------------------------
                            Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                                Threading.Thread.Sleep(1000)
                                vTiempoDoc = vTiempoDoc + 1
                            Loop
                            '-----------------------------------------------------------------------

                            Try
                                If aAlf(0).Text = "D" Or aAlf(0).Text = "E" Or aAlf(0).Text = "F" Then vArchDocu.GrabarArchivoDocumental(vArchDocu.NombreArchivoVentas(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", aFec(0).Text, aAlf(0).Text, aAlf(2).Text, aAlf(1).Text, aAlf(3).Text), vArchDocu.eTipoCarpeta.Ventas)
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Grabar Archivo documental] - " & ex.ToString)
                            End Try
                        End If
                    End If
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Crear Archivo documental] - " & ex.ToString)
            End Try

            sbMostrarMensaje(eTipoMensaje.Info, False)
            '=========================================================================================



            '===========================================================================================================
            'IMPRIMIR DOCUMENTO
            '===========================================================================================================
            If MsgBox("¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C" Then '¿ALBARAN VALORADO?
                    If MsgBox("¿Imprimir albarán valorado?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbNo Then vValorado = False
                End If

                If aAlf(0).Text = "R" Or aAlf(0).Text = "T" Then 'IMPRIMIR TICKET                
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_TICKET) = True Then
                        sbImprimir(aAlf(0).Text)
                    End If
                Else
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_ALBARAN, aNum(9).Value) = True Then
                        sbImprimir(aAlf(0).Text)
                    End If
                End If
            End If
            '===========================================================================================================



            '===========================================================================================================
            'ENVIAR POR E-MAIL
            '===========================================================================================================
            If aChk(0).Checked = True Then
                If MsgBox("¿Enviar documento por E-mail?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                        sbEnviarEmail()
                    End If
                End If
            End If
            '===========================================================================================================



            '===========================================================================================================
            'Imprime Etiquetas
            '===========================================================================================================
            If aChk(1).Checked = True Then
                If MsgBox("Imprimir Etiquetas", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_ETIQUETAS, 1) = True Then
                        sbImprime_Etiquetas()
                    End If
                End If
            End If
            '===========================================================================================================

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbGrabarEscandalloVenta(pLineaDocumento As Short, pReferencia As String, pUnidades As Double, pExisteLinea As Boolean, pAlmacen As String)

        'Dim vSQLCommand As New SqlClient.SqlCommand("", sqlConexion)
        'Dim vSQL As String = ""

        'Try

        '    'lsTablas(iAuxEsc).Lector_Cargar("*", lsTablas(iAuxEsc).Tabla, "referencia='" & pReferencia & "'", "")
        '    vSQL = fnSQLEscandalloReferencia(pReferencia)
        '    lsTablas(iAuxEsc).Lector_Cargar(vSQL)

        '    Do Until lsTablas(iAuxEsc).Lector.Read = False
        '        vSQLCommand.CommandText = "INSERT INTO " & lsTablas(iEVta).Tabla_Parseada & " (TipoDoc," &
        '                                                                                          "Serie," &
        '                                                                                          "Numero," &
        '                                                                                          "LineaDoc," &
        '                                                                                          "Fecha," &
        '                                                                                          "Cliente," &
        '                                                                                          "Referencia," &
        '                                                                                          "RefEscandallo," &
        '                                                                                          "Almacen," &
        '                                                                                          "Unidades," &
        '                                                                                          "UnidadesDesc)" &
        '                                                                                " VALUES('" & aAlf(0).Text & "'," &'tipoDoc
        '                                                                                        "'" & aAlf(2).Text & "'," &'serie
        '                                                                                        "'" & vNumInterno & "'," &'numero
        '                                                                                        "'" & pLineaDocumento & "'," &
        '                                                                                        "'" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "'," &
        '                                                                                        "'" & aAlf(3).Text & "'," &'cliente
        '                                                                                        "'" & pReferencia & "'," &'referencia
        '                                                                                        "'" & lsTablas(iAuxEsc).Lector("RefEscandallo") & "'," &'RefEscandallo
        '                                                                                        "'" & pAlmacen & "'," &'almacen
        '                                                                                        "'" & Replace(lsTablas(iAuxEsc).Lector("cantidad"), ",", ".") & "'," &'unidades                                                                                                
        '                                                                                        "'" & Replace(lsTablas(iAuxEsc).Lector("cantidad") * pUnidades, ",", ".") & "')" 'unidades a descontar
        '        If vSQLCommand.ExecuteNonQuery = 0 Then
        '            sbGrabarSicoLog("modSicoGest", "Error al grabar escandallo", "[Documento=" & aAlf(0).Text & "-" & aAlf(2).Text & "/" & vNumInterno & "][LineaDoc=" & pLineaDocumento & "][referencia=" & pReferencia & "]")
        '        Else
        '            If pExisteLinea = False Then
        '                sbActualizaDatosArticulo(lsTablas(iAuxEsc).Lector("RefEscandallo"), fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar))
        '            End If

        '        End If
        '    Loop

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try

        'lsTablas(iAuxEsc).Lector_Cerrar()        
        'vSQLCommand.Dispose()

    End Sub

    Private Sub sbImprimir(pTipoDoc As String, Optional vEmail As Boolean = False)

        Try

            'If aAlf(0).Text = "R" Or aAlf(0).Text = "T" Then 'IMPRIMIR TICKET                
            If (pTipoDoc = "R" Or pTipoDoc = "T") And vConfig.ImprimirTickets Then 'IMPRIMIR TICKET                
                sbImprimirTicket()
            Else
                Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
                sbCargaTablaImpresos()

                If vConfig.ImprimirAlbaranA5 = True Then
                    'sbImprimirA5(strDocumentos.DOC_ALBARAN_A5,vEmail)
                Else
                    If (pTipoDoc = "A" Or pTipoDoc = "B" Or pTipoDoc = "C" Or pTipoDoc = "S") Then 'IMPRIMIR albaran
                        sbImprimirA4(strDocumentos.DOC_ALBARAN, vEmail)
                    Else 'FACTURA
                        'sbImprimirA4(strDocumentos.DOC_FACTURA, vEmail) #BORRAR#

                        Dim print As New Informes.Impresos.clsImprimir()
                        print.Inicializar() '-INICIALIZAR EL OBJETO
                        print.Impresora = vIMPRESORA_Seleccionada

                        If vEmail = True Then
                            print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
                        Else
                            print.CargaImpreso(strDocumentos.DOC_FACTURA, False)
                        End If

                        Dim pTipoFac As String = pTipoDoc
                        If pTipoFac = "D" Then
                            pTipoFac = "A"
                        Else
                            If pTipoFac = "E" Then
                                pTipoFac = "F"
                            End If
                        End If

                        sbImprimirFactura(print, pTipoFac, aAlf(2).Text, aAlf(1).Text, False, False, vIMPRESORA_NumCopias, True, aAlf(5).Text, aAlf(12).Text)
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirA4(pImpreso As Short, Optional vEmail As Boolean = False)
        Dim vFiltroSQL As String = ""

        Try

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            'If vEmail = True Then
            '    print.CargaImpreso(strDocumentos.DOC_ALBARAN_EMAIL, False)
            'Else
            '    print.CargaImpreso(pImpreso, False)
            'End If

            If vEmail = True Then
                If pImpreso = strDocumentos.DOC_ALBARAN Then
                    print.CargaImpreso(strDocumentos.DOC_ALBARAN_EMAIL, False)
                Else
                    If pImpreso = strDocumentos.DOC_FACTURA Then
                        print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
                    End If
                End If
            Else
                print.CargaImpreso(pImpreso, False)
            End If

            print.Impresora = vIMPRESORA_Seleccionada

            For c As Short = 1 To vIMPRESORA_NumCopias
                '=========================================================================================
                'DATOS EMPRESA            
                '=========================================================================================
                'Nombre Empresa|Razon Social|Direccion|C.Postal|Población|Provincia|NIF|Teléfono|Fax
                vVariableImpresion = fnDatosEmpresaImprimibles()
                print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS CLIENTE
                '=========================================================================================
                'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|FacturarA_Nombre|Telefono
                vVariableImpresion = aAlf(3).Text & "|" & aAlf(5).Text & "|" & aAlf(6).Text & "|" & aAlf(7).Text & "|" & aAlf(8).Text & "|" & aAlf(9).Text & "|" & aAlf(10).Text & "|" & aAlf(11).Text
                If vFacturarA <> aAlf(3).Text Then
                    vVariableImpresion = vVariableImpresion & "|" & vFacturarA_Nombre
                Else
                    vVariableImpresion = vVariableImpresion & "|"
                End If
                vVariableImpresion = vVariableImpresion & "|" & aAlf(16).Text

                print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                '#Hoja|Documento|Fecha|Nº Documento|Gestor|Enviado por|Nº Pedido|Nº Proveedor|Lugar entrega|Direccion entrega|CP entrega|Poblacion entrega|Provincia entrega|Palets|Bultos|Reparacion

                'If aAlf(0).Text = "A" Then vTipoDocu = "ALB.ABONO"
                'If aAlf(0).Text = "D" Then vTipoDocu = "FRA. RECTIFICATIVA"
                'If aAlf(0).Text = "B" Then vTipoDocu = "ALBARAN"
                'If aAlf(0).Text = "C" Then vTipoDocu = "CONTADO"
                'If aAlf(0).Text = "S" Then vTipoDocu = "ALBARAN DEPOSITO"
                'If InStr("EFG", aAlf(0).Text) <> 0 Then vTipoDocu = "FACTURA"

                vTipoDocu = fnLeerTipoDoc(aAlf(0).Text, True)

                vVariableImpresion = "0" & "|" & vTipoDocu & "|" & aFec(0).Text & "|" & aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text & "|" & aAlf(4).Text & "-" & pnDesGestor.Text & "|" & aAlf(13).Text & "|" & aAlf(12).Text & "|" & vNumeroProveedor & "|" & vDatosEntrega(0) & "|" & vDatosEntrega(1) & "|" & vDatosEntrega(2) & "|" & vDatosEntrega(3) & "|" & vDatosEntrega(4) & "|||"

                If vReparacion = True Then vVariableImpresion = vVariableImpresion & "REPARACIÓN" 'D1-188

                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DETALLE
                '=========================================================================================
                '    1       2           3          4        5     6      7          8     9
                'Nº Linea|Referencia|Descripcion|Unidades|Precio|%Dto|Importe línea|%IVA|NSerie

                For i As Integer = 1 To sv.Maximum - 1

                    ReDim TablaDividir(0 To 0)

                    If CGrid.Text(i, vCRef) <> "." Then
                        vVariableImpresion = i.ToString.PadLeft(3, "0")
                    End If
                    If CGrid.Text(i, vCRef) = "." Then
                        vVariableImpresion = "||" & CGrid.Text(i, vCDes) & "|||||"
                    ElseIf CGrid.Text(i, vCRef).ToString.ToUpper = "NR" Or CGrid.Text(i, vCRef).ToString.ToUpper = "NRSC" Then
                        vVariableImpresion = vVariableImpresion & "||" & CGrid.Text(i, vCDes)
                    Else
                        '---- buscar por Referencia del Cliente ---------------------------------------------------------------------------------
                        If ImprimirReferenciaCliente = True Then
                            vReg = lsTablas(iRefCli).LeerRegistro_GetRow(lsTablas(iRefCli).Tabla, "Cliente='" & aAlf(3).Text & "' AND Referencia='" & CGrid.Text(i, vCRef) & "'")
                            If IsNothing(vReg) = False Then
                                If vReg("DesCli").ToString.Length <= 50 Then
                                    vVariableImpresion = vVariableImpresion & "|" & vReg("RefCliente") & "|" & vReg("DesCli").ToString
                                Else
                                    DescriLarga = vReg("DesCli")
                                    sbDividir_Texto(DescriLarga, 50)
                                    vVariableImpresion = vVariableImpresion & "|" & vReg("RefCliente") & "|" & TablaDividir(0)
                                End If
                            Else
                                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCDes)
                            End If
                        Else
                            ' Compruebo qte tenga la descripción Larga
                            vReg = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & CGrid.Text(i, vCRef) & "'")
                            If IsNothing(vReg) = False Then
                                If vReg("Descri_Larga").ToString.Trim <> "" Then
                                    DescriLarga = vReg("Descri_Larga").ToString.Trim()
                                    sbDividir_Texto(DescriLarga, 50)
                                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "|" & TablaDividir(0)
                                Else
                                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCDes)
                                End If
                            Else
                                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCDes)
                            End If
                        End If
                    End If

                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCCan) 'Cantidad

                    If vValorado = True Then
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPre) & "|" & CGrid.Text(i, vCDto) & "|" & CGrid.Text(i, vCDto2) & "|" & CGrid.Text(i, vCDto3) & "|" & CGrid.Text(i, vCImp) & "|" & CGrid.Text(i, vCIVA)  'Precio|%Dto|%Dto2|%Dto3|Importe|%IVA
                    Else
                        vVariableImpresion = vVariableImpresion & "||||||"  'Precio|%Dto|%Dto2|%Dto3|Importe|%IVA|Nserie
                    End If

                    print.ImprimeGrupo("Detalle", vVariableImpresion)

                    For J = 1 To UBound(TablaDividir)
                        vVariableImpresion = "||" & TablaDividir(J) & "|||||||"
                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                    Next J

                    ' Imprimir si tiene Lote
                    'Nº Linea|Referencia|Descripcion|Unidades|Precio|%Dto|%Dto2|%Dto3|Importe línea|%IVA|Nserie
                    If CGrid.Text(i, vCLot).ToString.Trim <> "" Then
                        vVariableImpresion = "||" & "Lote..: " & CGrid.Text(i, vCLot) & "||||||||"
                        print.ImprimeGrupo("Detalle", vVariableImpresion)

                    End If

                    ' Miro si tiene escandallo y lo tiene que imprimir
                    If CGrid.Text(i, vCRef).ToString.ToUpper <> "." And CGrid.Text(i, vCRef).ToString.ToUpper <> "NR" And CGrid.Text(i, vCRef).ToString.ToUpper <> "NRSC" Then
                        If vExcandalloCliente = True And CGrid.Text(i, vCEsc) = "S" Then

                            Dim vSQLDesrec As String = "(select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=dr.Refescandallo) AS vDscriRef "
                            vSQL1 = "Select *," & vSQLDesrec & " FROM " & lsTablas(iAuxEsc).Tabla_Parseada & " dr WHERE Referencia='" & CGrid.Text(i, vCRef) & "' order by Orden"

                            vSQLLectura = lsTablas(iAuxEsc).SeleccionarSQLaDataReader(vSQL1)

                            Try
                                If IsNothing(vSQLLectura) = False Then
                                    Do Until vSQLLectura.Read = False

                                        vVariableImpresion = "|" & vSQLLectura("RefEscandallo") & "|" & vSQLLectura("vDscriRef") & "|"
                                        vCantiEscanda = vSQLLectura("Unidades") * CGrid.Text(i, vCCan)
                                        If vCantiEscanda <> 0 Then vTexto = Format(vCantiEscanda, "#,##0." & StrDup(vDecimales.Unidades, "0")) Else vTexto = ""
                                        vVariableImpresion = vVariableImpresion & vTexto & "|||||||"
                                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                                    Loop
                                    vSQLLectura.Close()
                                    vSQLLectura = Nothing
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.ToString)
                            End Try
                        End If
                    End If
                Next
                '=========================================================================================

                ' Miro  si tiene punto Verde
                'Nº Linea|Referencia|Descripcion|Unidades|Precio|%Dto|%Dto2|%Dto3|Importe línea|%IVA|Nserie
                Dim vSalto As Boolean = True
                For j = 0 To UBound(PuntoVerde)
                    If PuntoVerde(j).Unidades <> 0 Then
                        If vSalto = True Then
                            vVariableImpresion = "||||||||||"
                            print.ImprimeGrupo("Detalle", vVariableImpresion)
                            vSalto = False
                        End If
                        vVariableImpresion = "||"
                        vVariableImpresion = vVariableImpresion + PuntoVerde(j).Descripcion + "|" 'descripcion
                        If PuntoVerde(j).Unidades <> 0 Then vTexto = Format(PuntoVerde(j).Unidades, "#,##0." & StrDup(vDecimales.Unidades, "0")) Else vTexto = ""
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
                'IMPORTES
                '=========================================================================================
                '     1          2            3         4      5       6      7       8        9      10    11     12    13        14 
                'Total Neto|Imp.Residuos|Imp.Res.Acum|Portes|%Dto.|Imp.Dto.|%Ret.|Imp.Ret.|Base.Impo|%Iva|Imp.Iva|%Rec|Impo-Rec|Total Documento

                Cargatotales = True
                If vValorado = True Then
                    vVariableImpresion = aNum(0).Text & "|" & aNum(4).Text & "|" & aNum(8).Text & "|" & aNum(3).Text & "|" & aNum(1).Text & "|" & aNum(2).Text & "|" & aNum(6).Text & "|" & aNum(7).Text & "|"

                    If aAlf(15).Text = "0" Then
                        vVariableImpresion = vVariableImpresion + "|||||"
                        ' Totales
                        sbCarga_Totales()
                        print.ImprimeGrupo("Importes", vVariableImpresion)

                    Else
                        ' 1ª Base

                        If GridIVA.get_ValueMatrix(1, 0) <> 0 Then
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(1, 0), "#,##0.00") + "|"
                            ' % Iva
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(1, 1), "##0.00") + "|"
                            ' Importe Iva
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(1, 2), "#,##0.00") + "|"
                            ' % Recargo
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(1, 3), "##0.00") + "|"
                            ' Importe Recargo
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(1, 4), "#,##0.00") + "|"
                            ' Totales
                            sbCarga_Totales()
                            print.ImprimeGrupo("Importes", vVariableImpresion)
                        End If
                        ' Compruebo que se puso el total
                        If Cargatotales = False Then vVariableImpresion = "||||||||"

                        ' 2ª Base
                        If GridIVA.get_ValueMatrix(2, 0) <> 0 Then
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(2, 0), "#,##0.00") + "|"
                            ' % Iva
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(2, 1), "##0.00") + "|"
                            ' Importe Iva
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(2, 2), "#,##0.00") + "|"
                            ' % Recargo
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(2, 3), "##0.00") + "|"
                            ' Importe Recargo
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(2, 4), "#,##0.00") + "|"
                            ' Totales
                            sbCarga_Totales()
                            print.ImprimeGrupo("Importes", vVariableImpresion)
                        End If
                        ' Compruebo que se puso el total
                        If Cargatotales = False Then vVariableImpresion = "||||||||"

                        ' 3ª Base
                        If GridIVA.get_ValueMatrix(3, 0) <> 0 Then
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(3, 0), "#,##0.00") + "|"
                            ' % Iva
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(3, 1), "##0.00") + "|"
                            ' Importe Iva
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(3, 2), "#,##0.00") + "|"
                            ' % Recargo
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(3, 3), "##0.00") + "|"
                            ' Importe Recargo
                            vVariableImpresion = vVariableImpresion + fnCBlancos(GridIVA.get_ValueMatrix(3, 4), "#,##0.00") + "|"
                            ' Totales
                            sbCarga_Totales()
                            print.ImprimeGrupo("Importes", vVariableImpresion)
                        End If

                        ' Imprimo cuando no tiene Ivas
                        If GridIVA.get_ValueMatrix(1, 0) + GridIVA.get_ValueMatrix(2, 0) + GridIVA.get_ValueMatrix(3, 0) = 0 Then
                            vVariableImpresion = vVariableImpresion + "|||||||||||||"
                            ' Totales
                            sbCarga_Totales()
                            print.ImprimeGrupo("Importes", vVariableImpresion)
                        End If
                    End If
                End If
                '=========================================================================================

                If c > 1 Then
                    print.EsCopia = True
                Else
                    print.EsCopia = False
                End If

                print.DocumentName = aAlf(0).Text & "-" & aAlf(2).Text & "-" & pnSerie.Text & "-" & aAlf(1).Text
                vNombreDoc = print.DocumentName

                print.Imprimiendo()
                print.m_PrintDocument.Print()
                print.NuevoDocumento()
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'Private Sub sbImprimirA5(pImpreso As Short)
    '    Dim vEsPar As Boolean = False
    '    Dim vLinea As Short = 0
    '    Dim vLineaIniHoja As Short = 1
    '    Dim vLineaFinHoja As Short = 1

    '    Try

    '        For c As Integer = 1 To vIMPRESORA_NumCopias
    '            Dim print As New Informes.Impresos.clsImprimir()

    '            print.Inicializar() '-INICIALIZAR EL OBJETO
    '            print.CargaImpreso(pImpreso, False)
    '            print.Impresora = vIMPRESORA_Seleccionada

    '            '=========================================================================================
    '            'DATOS EMPRESA            
    '            '=========================================================================================
    '            'Nombre Empresa|Razon Social|Direccion|C.Postal|Población|Provincia|NIF|Teléfono|Fax
    '            vVariableImpresion = fnDatosEmpresaImprimibles()
    '            print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
    '            '=========================================================================================



    '            '=========================================================================================
    '            'DATOS CLIENTE
    '            '=========================================================================================
    '            'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono
    '            vVariableImpresion = aAlf(3).Text & "|" & vRegCli("NombreComercial") & "|" & vRegCli("RazonSocial") & "|" & vRegCli("Direccion") & "|" & vRegCli("CP") & "|" & vRegCli("Poblacion") & "|" & vRegCli("Provincia") & "|" & vRegCli("NIF") & "|" & vRegCli("Telefono")
    '            print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
    '            '=========================================================================================



    '            '=========================================================================================
    '            'DATOS DOCUMENTO
    '            '=========================================================================================
    '            'Documento|Fecha|Nº Documento|Gestor|Enviado por|Nº Pedido
    '            vVariableImpresion = pnDesDoc.Text & "|" & aFec(0).Text & "|" & aAlf(0).Text & "-" & aAlf(2).Text & "/" & aAlf(1).Text & "|" & aAlf(4).Text & "-" & pnDesGestor.Text & "|" & aAlf(13).Text & "|" & aAlf(12).Text
    '            print.ImprimeGrupo("Datos Documento", vVariableImpresion)
    '            '=========================================================================================



    '            '=========================================================================================
    '            'DETALLE
    '            '=========================================================================================
    '            'Nº Linea|Referencia|Descripcion|Unidades|Kg|Precio|%Dto|Importe línea|%IVA
    '            For i As Integer = 1 To sv.Maximum - 1
    '                '---- Nº Línea -------------------------
    '                If CGrid.Text(i, vCRef) = "." Then
    '                    vVariableImpresion = ""
    '                Else
    '                    vVariableImpresion = i.ToString.PadLeft(3, "0")
    '                End If
    '                '---------------------------------------

    '                If CGrid.Text(i, vCRef) = "." Or CGrid.Text(i, vCRef).ToString.ToUpper = "NR" Then 'referencia
    '                    vVariableImpresion = vVariableImpresion & "|"
    '                Else
    '                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) 'referencia
    '                End If

    '                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDes) & "|" & CGrid.Text(i, vCCan) 'Descripcion|Cantidad


    '                If vValorado = True Then
    '                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPre) & "|" & CGrid.Text(i, vCDto) & "|" & CGrid.Text(i, vCImp) & "|" & CGrid.Text(i, vCIVA)  'Precio|%Dto|Importe|%IVA
    '                Else
    '                    vVariableImpresion = vVariableImpresion & "||||"  'Precio|%Dto|Importe|%IVA
    '                End If

    '                print.ImprimeGrupo("Detalle", vVariableImpresion)
    '            Next
    '            '=========================================================================================



    '            '=========================================================================================
    '            'IMPORTES
    '            '=========================================================================================
    '            'Total Neto|Imp.Residuos|Portes|%Dto.|Imp.Dto.|%Ret.|Imp.Ret.|Total Documento
    '            If vValorado = True Then
    '                vVariableImpresion = aNum(0).Text & "|" & aNum(4).Text & "|" & aNum(3).Text & "|" & aNum(1).Text & "|" & aNum(2).Text & "|" & aNum(6).Text & "|" & aNum(7).Text & "|" & aNum(5).Text
    '            Else
    '                vVariableImpresion = "|||||||"
    '            End If

    '            print.ImprimeGrupo("Importes", vVariableImpresion)
    '            '=========================================================================================



    '            If c > 1 Then
    '                print.EsCopia = True
    '            Else
    '                print.EsCopia = False
    '            End If

    '            print.DocumentName = aAlf(0).Text & "-" & aAlf(2).Text & "-" & aAlf(1).Text
    '            vNombreDoc = print.DocumentName

    '            print.Imprimiendo()
    '            print.m_PrintDocument.Print()
    '        Next

    '    Catch ex As Exception
    '        sbOnERROR(Name, ex.ToString)
    '    End Try

    'End Sub

    Private Sub sbImprimirTicket()

        Try

            CargaTablaTickets()
            ImpresionTickets.ImpresionTickets.NombreTablasCabecera = vCodEmpre & ImpresionTickets.ImpresionTickets.TablaCabecera_NombreDefecto
            ImpresionTickets.ImpresionTickets.NombreTablasDetalles = vCodEmpre & ImpresionTickets.ImpresionTickets.TablaDetalle_NombreDefecto
            ImpresionTickets.ImpresionTickets.NombreTablasTextos = vCodEmpre & ImpresionTickets.ImpresionTickets.TablaTextos_NombreDefecto

            ImpresionTickets.ImpresionTickets.Inicializar_Configura_Documentos(vConfig.CadenaConexion, "", True)

            Dim print As New ImpresionTickets.ImpresionTickets.clsImprimirTickets()
            print.Inicializar()

            print.CargaImpreso("01", fnNombreImpresora(vIMPRESORA_Seleccionada))

            print.Impresora = vIMPRESORA_Seleccionada
            Dim variableimpresion As String = ""

            ' Leo el centro para imprimir el membrete
            If lsTablas(iDirEmpre).GetEqual("Nombre='" & vConfig.Centro & "'") = True Then
                print.ImprimeMembrete(lsTablas(iDirEmpre).Fila("Nombre_Empresa"), vCIFEmpre, lsTablas(iDirEmpre).Fila("Direccion"), lsTablas(iDirEmpre).Fila("C_Postal") & "-" & lsTablas(iDirEmpre).Fila("Poblacion"), lsTablas(iDirEmpre).Fila("Provincia"), lsTablas(iDirEmpre).Fila("Telefono"))
            End If

            vVariableImpresion = aAlf(0).Text & "-" & aAlf(2).Text & "-" & pnSerie.Text & "/" & aAlf(1).Text
            vVariableImpresion = vVariableImpresion & "|" & aFec(0).Text
            vVariableImpresion = vVariableImpresion & "|" & aAlf(4).Text & "-" & pnDesGestor.Text
            print.ImprimeGrupo("Cabecera", vVariableImpresion, "|")

            For i As Integer = 1 To sv.Maximum - 1
                vVariableImpresion = CGrid.Text(i, vCDes)
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCCan)  'Cantidad
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPre)  ' Precio
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCImp) ' Importe
                print.ImprimeGrupo("Detalles", vVariableImpresion, "|")

            Next

            vVariableImpresion = fNcBlancos(GridIVA.get_ValueMatrix(1, 0), "#,##0.00") + "|"
            ' % Iva
            vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 1), "##0.00") + "|"
            ' Importe Iva
            vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 2), "#,##0.00") + "|"
            ' % Recargo
            vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 3), "##0.00") + "|"
            ' Importe Recargo
            vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 4), "#,##0.00") + "|"
            ' Total
            vVariableImpresion = vVariableImpresion + fNcBlancos(aNum(5).Value, "#,##0.00")

            print.ImprimeGrupo("Totales", vVariableImpresion, "|")


            Try
                print.EsCopia = False
                print.DocumentName = "Ticket"
                print.Imprimiendo() '-GENERA EL DOCUMENTO

                print.Imprimir()

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sbImprime_Etiquetas()
        Dim vPartida As Boolean = False
        Dim vTextoPartida As String = ""
        Dim vCantieti As Integer = 0
        Dim vNumImprieti As Integer = 0

        Try

            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)

            sbCargaTablaImpresos()

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            print.CargaImpreso(strDocumentos.DOC_ETIQUETAS, False)

            print.Impresora = vIMPRESORA_Seleccionada

            For i = 1 To sv.Maximum - 1
                'Referencia|Ref.Propia|Descripción|Cantidad|Pedido|Fecha|Partida
                If CGrid.Text(i, 1).ToString.Trim <> "." Then
                    vTextoPartida = ""

                    If CGrid.Text(i, vCEsc) = "S" Then
                        vCantieti = CGrid.Value(i, vCCan)
                    Else
                        If CGrid.Value(i, vCEti) <> 0 Then vCantieti = CGrid.Value(i, vCEti) Else vCantieti = 1
                    End If

                    If CGrid.Text(i, vCEsc) = "S" Then
                        Dim vSQLDesrec As String = "(select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=dr.Refescandallo) AS vDscriRef "
                        vSQL1 = "Select *," & vSQLDesrec & " FROM " & lsTablas(iAuxEsc).Tabla_Parseada & " dr WHERE Referencia='" & CGrid.Text(i, vCRef) & "' order by orden"
                        vSQLLectura = lsTablas(iAuxEsc).SeleccionarSQLaDataReader(vSQL1)
                        Try
                            If IsNothing(vSQLLectura) = False Then
                                Do Until vSQLLectura.Read = False

                                    For T = 1 To vCantieti
                                        sbDame_Referencia_Cliente(aAlf(3).Text, vSQLLectura("RefEscandallo"))
                                        If vReferenciaCliente.Trim <> "" Then
                                            vVariableImpresion = vReferenciaCliente.Trim & "|" & vSQLLectura("RefEscandallo") & "|" & vDescriRefCliente & "|" & fNcBlancos(vSQLLectura("Unidades"), "#,##0.00") & "|" & aAlf(12).Text & "|" & aFec(0).Text & "|" & vTextoPartida
                                        Else
                                            vVariableImpresion = vSQLLectura("RefEscandallo") & "||" & vSQLLectura("vDscriRef") & "|" & fNcBlancos(vSQLLectura("Unidades"), "#,##0.00") & "|" & aAlf(12).Text & "|" & aFec(0).Text & "|" & vTextoPartida
                                        End If
                                        print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                                        print.NuevaPagina()
                                    Next T
                                Loop
                                vSQLLectura.Close()
                                vSQLLectura = Nothing
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.ToString)
                        End Try
                    Else
                        For T = 1 To vCantieti
                            'If CGrid.Text(i - 1, 1).ToString.Trim = "." Then vTextoPartida = fnLeft(CGrid.Text(i - 1, 2), 11) Else vTextoPartida = ""
                            If CGrid.Text(i - 1, 1).ToString.Trim = "." Then vTextoPartida = CGrid.Text(i - 1, 2) Else vTextoPartida = ""
                            vNumImprieti = CGrid.Value(i, vCCan) / vCantieti
                            If CGrid.Text(i, 1).ToString.Trim = "NR" Or CGrid.Text(i, 1).ToString.Trim = "NRSC" Then
                                vVariableImpresion = "||" & CGrid.Text(i, 2) & "|" & vNumImprieti & "|" & aAlf(12).Text & "|" & aFec(0).Text & "|" & vTextoPartida
                            Else
                                '---- buscar por Referencia del Cliente -------------------------------------------------------------------------------------------------------

                                sbDame_Referencia_Cliente(aAlf(3).Text, CGrid.Text(i, vCRef))
                                If vReferenciaCliente.Trim <> "" Then
                                    vVariableImpresion = vReferenciaCliente.Trim & "|" & CGrid.Text(i, 1) & "|" & vDescriRefCliente & "|" & vNumImprieti & "|" & aAlf(12).Text & "|" & aFec(0).Text & "|" & vTextoPartida
                                Else
                                    vVariableImpresion = CGrid.Text(i, 1) & "||" & CGrid.Text(i, 2) & "|" & vNumImprieti & "|" & aAlf(12).Text & "|" & aFec(0).Text & "|" & vTextoPartida
                                End If
                            End If
                            print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                            print.NuevaPagina()

                        Next T
                    End If
                End If
            Next i

            print.Imprimiendo() '-GENERA EL DOCUMENTO
            print.m_PrintDocument.Print()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try

            If fnControlBloqueos(Icab, aAlf(0).Tag) = True Then Exit Sub

            sbLimpiarArticulo(False)

            sbLimpiarPuntoVerde()

            CGrid.Borra_Grid() ' Mod 19/04/2022. Porque al ir anterior, siguiente etc. Dentro de leer cabecera se recarga los ivas y cambiaba los ivas de las lineas de la grid anterior con los de la cabecera actual.

            sbLeerCabecera()

            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================                        
            vCargandoGrid = True
            Dim vLineaGrid As Integer = 0

            lsTablas(Idet).Lector_Cargar("*", lsTablas(Idet).Tabla, "TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'", "Linea")

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            sv.Maximum = 1
            CGrid.Borra_Grid()

            vReparacion = False 'D1-188

            Try
                Do Until lsTablas(Idet).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Gridarray(vCRef) = lsTablas(Idet).Lector("Referencia")
                    Gridarray(vCDes) = lsTablas(Idet).Lector("Descripcion")
                    Gridarray(vCAl) = lsTablas(Idet).Lector("almacen")
                    Gridarray(vCCan) = lsTablas(Idet).Lector("Unidades")
                    Gridarray(vCPre) = lsTablas(Idet).Lector("precio")
                    Gridarray(vCDto) = lsTablas(Idet).Lector("dto")
                    Gridarray(vCDto2) = lsTablas(Idet).Lector("dto2")
                    Gridarray(vCDto3) = lsTablas(Idet).Lector("dto3")
                    Gridarray(vCNet) = lsTablas(Idet).Lector("NetoUnitario")
                    Gridarray(vCImp) = lsTablas(Idet).Lector("TotalLinea")
                    Gridarray(vCIVA) = lsTablas(Idet).Lector("IVA")
                    Gridarray(vCEti) = lsTablas(Idet).Lector("Etiqueta")
                    Gridarray(vCNLin) = lsTablas(Idet).Lector("Linea")
                    Gridarray(vCId) = lsTablas(Idet).Lector("id")
                    Gridarray(vCMDes) = "S"
                    Gridarray(vCEsc) = fnGrabarCheck(lsTablas(Idet).Lector("Escandallo"))
                    Gridarray(vCTra) = fnGrabarCheck(lsTablas(Idet).Lector("Trazabilidad"))
                    Gridarray(vCLot) = lsTablas(Idet).Lector("Lote")
                    Gridarray(vCFCad) = fnValidaFecha(lsTablas(Idet).Lector("FechaCaducidad"), SentidoFecha.F_Leer)
                    Gridarray(vCRes) = lsTablas(Idet).Lector("Impo_Recicla")
                    Gridarray(vCResAcu) = lsTablas(Idet).Lector("Impo_Acumula")
                    Gridarray(vCAPed) = lsTablas(Idet).Lector("AnoPedido")
                    Gridarray(vCNPed) = lsTablas(Idet).Lector("NumPedido")
                    Gridarray(vCLPed) = lsTablas(Idet).Lector("LineaPedido")
                    Gridarray(vCNRep) = lsTablas(Idet).Lector("NReparacion")

                    If lsTablas(Idet).Lector("NReparacion") <> "" Then vReparacion = True 'D1-188

                    CGrid.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGrid.FinCargaLineas(vLineaGrid + 1)
                CGrid.RefrescarScroll = True
                sv.Value = vLineaGrid + 1

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(Idet).Lector_Cerrar()
            '============================================================================================================

            sbRecargarIvaPais() ' Mod 19/04/2022. Se puso aqui la recarga de ivas para que actualice los detalles con el iva correcto una vez esten cargadas las lineas.

            sbCalcularTotalDocumento()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False        

    End Sub

    Private Sub sbLeerArticulo()

        '==============================================================================================
        'Orden de la busqueda:
        '  1.- Busca si tiene referencia propia
        '  2.- Busca Referencia
        '  3.- Busca Ref.Proveedor del articulo
        '  4.- Busca Cod.Barras del articulo
        '  5.- Busca Ref.Proveedor en Plantilla de Compras
        '  6.- Busca Cod.Barras en Plantilla de Compras        
        '==============================================================================================

        Try

            If CGrid.GridATexto(Grid.Row, vCRef) <> aAlfG(vIdxRef).Text Then
                '---- buscar por Referencia del Cliente ---------------------------------------------------------------------------------
                vRegAux = lsTablas(iRefCli).LeerRegistro_GetRow(lsTablas(iRefCli).Tabla, "cliente='" & vCodCliDtoRef & "' AND RefCliente='" & aAlfG(vIdxRef).Text & "'")
                If IsNothing(vRegAux) = False Then
                    aAlfG(vIdxRef).Text = vRegAux("Referencia")
                End If
                '------------------------------------------------------------------------------------------------------------------------            
            End If

            '---- buscar referencia del articulo ----------------------------------------------
            vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(vIdxRef).Text & "'")
            If IsNothing(vRegArt) = True Then
                '---- buscar por Referencia del Proveedor ---------------------------------------------------------------------------------
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "RefProveedor='" & aAlfG(vIdxRef).Text & "'")
                If IsNothing(vRegArt) = True Then
                    '---- buscar por Código de Barras del articulo -------------------------------------------------------------------------
                    vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "CodBarras='" & aAlfG(vIdxRef).Text & "'")
                    If IsNothing(vRegArt) = True Then
                        '---- buscar por Ref.Proveedor en Plantilla de Compras -------------------------------------------------------------------------
                        vRegArt = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "RefProveedor='" & aAlfG(vIdxRef).Text & "'")
                        If IsNothing(vRegArt) = True Then
                            '---- buscar por Cod.Barras en Plantilla de Compras -------------------------------------------------------------------------
                            vRegArt = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "CodBarras='" & aAlfG(vIdxRef).Text & "'")
                            If IsNothing(vRegArt) = False Then 'encontrado
                                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & vRegArt("referencia") & "'")
                            End If
                            '------------------------------------------------------------------------------------------------------------------------
                        Else 'encontrada Ref.Proveedor en Plantilla de Compras
                            vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & vRegArt("referencia") & "'")
                        End If
                        '------------------------------------------------------------------------------------------------------------------------
                    End If
                    '------------------------------------------------------------------------------------------------------------------------
                End If
                '------------------------------------------------------------------------------------------------------------------------
            End If
            '----------------------------------------------------------------------------------

            If IsNothing(vRegArt) = False Then
                aAlfG(vIdxRef).Text = vRegArt("Referencia")
                sbCargaDatosArticulo(aAlfG(vIdxRef).Text)
                If CGrid.GridATexto(Grid.Row, vCRef) <> aAlfG(vIdxRef).Text Then
                    ' pnTrazabilidad.Visible = fnLeerCheck(aAlfG(vIdxRef).Tag)
                    aAlfG(vIdxDes).Text = vRegArt("Descripcion")
                    aAlfG(vIdxRef).Tag = vRegArt("Trazabilidad")
                    aNumG(vIdxPre).Value = vRegArt("PrecioVenta")
                    aNumG(vIdxIVA).Value = vIVA(vRegArt("iva"))
                    sbLeerPreciosCliente() 'leer descuentos de cliente      
                End If
            Else
                MsgBox("El articulo introducido no existe.", MsgBoxStyle.Exclamation)
                sbLimpiarArticulo(True)
                aAlfG(vIdxRef).Focus()
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerCabecera()


        Try
            bLeyendo = True

            vActualizaDocuModificado = True
            aAlf(0).Tag = lsTablas(Icab).Fila("ID").ToString
            aAlf(0).Text = lsTablas(Icab).Fila("TipoDoc").ToString
            aAlf(2).Text = lsTablas(Icab).Fila("Serie").ToString
            pnSerie.Text = lsTablas(Icab).Fila("LetraSerie").ToString
            aAlf(1).Text = lsTablas(Icab).Fila("Numero").ToString
            vNumInterno = aAlf(1).Text
            vNumInternoLeido = lsTablas(Icab).Fila("Numero_Interno").ToString
            aFec(0).Text = fnValidaFecha(lsTablas(Icab).Fila("Fecha"), SentidoFecha.F_Leer).ToString
            aAlf(4).Text = lsTablas(Icab).Fila("Vendedor").ToString
            pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(4).Text & "'")
            pnDesDoc.Text = fnLeerTipoDoc(aAlf(0).Text)

            '---- mostrar botón para convertir en fact.simplificada ---------------
            If aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C" Then
                aBtn(1).Visible = True
            End If
            '----------------------------------------------------------------------

            ' Pasado mas abajo
            ''sbCargarIVAS(aFec(0).Text, lsTablas(Icab).Fila("Pais"))

            '=============================================================================================
            'LEER CLIENTE
            '=============================================================================================
            vCliePlataforma = False
            btnOpciones_09.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_10.Tag = ""
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            aAlf(3).Text = lsTablas(Icab).Fila("Cliente").ToString

            If aAlf(3).Text <> "99999" Then
                sbLeerCliente()
                If IsNothing(vRegCli) = False Then
                    If vRegCli("PedirDatosAlb") = "S" Or vCliePlataforma = True Then '#plataforma#
                        sbActivarCamposCliente(True)
                    End If
                    aAlf(3).Tag = vRegCli("Id")
                    sBLeer_Notas_Avisos()
                End If
            Else
                sbActivarCamposCliente(True)
            End If

            '---- D1-129 -----------------------------------------------
            'If aAlf(5).Texto_Enabled = True Then
            '    aAlf(5).Text = lsTablas(Icab).Fila("Nombre")
            '    aAlf(6).Text = lsTablas(Icab).Fila("RazonSocial")
            '    aAlf(7).Text = lsTablas(Icab).Fila("Direccion")
            '    aAlf(8).Text = lsTablas(Icab).Fila("CP")
            '    aAlf(9).Text = lsTablas(Icab).Fila("Poblacion")
            '    aAlf(10).Text = lsTablas(Icab).Fila("Provincia")
            '    aAlf(11).Text = lsTablas(Icab).Fila("NIF")
            'End If

            aAlf(5).Text = lsTablas(Icab).Fila("Nombre")
            aAlf(6).Text = lsTablas(Icab).Fila("RazonSocial")
            aAlf(7).Text = lsTablas(Icab).Fila("Direccion")
            aAlf(8).Text = lsTablas(Icab).Fila("CP")
            aAlf(9).Text = lsTablas(Icab).Fila("Poblacion")
            aAlf(10).Text = lsTablas(Icab).Fila("Provincia")
            aAlf(11).Text = lsTablas(Icab).Fila("NIF")
            aAlf(16).Text = lsTablas(Icab).Fila("Telefono")

            aCbo(0).SelectedValue = lsTablas(Icab).Fila("Pais")
            chkIvaPais.Checked = lsTablas(Icab).Fila("UsarIvaPais")


            sbRecargarIvaPais()


            '---------------------------------------------------------
            '=============================================================================================

            If aAlf(14).TabStop = False Then aAlf(14).TabStop = True
            aAlf(14).Text = lsTablas(Icab).Fila("FPago").ToString
            If aAlf(14).Text = "FC" Then
                pnDesFPago.Text = "CONTADO"
                aAlf(14).TabStop = False
            Else
                pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(14).Text & "'")
            End If

            aAlf(13).Text = lsTablas(Icab).Fila("EnviadoPor").ToString
            vDatosEntrega(0) = lsTablas(Icab).Fila("LugarEntrega").ToString
            vDatosEntrega(1) = lsTablas(Icab).Fila("DirEntrega").ToString
            vDatosEntrega(2) = lsTablas(Icab).Fila("CPEntrega").ToString
            vDatosEntrega(3) = lsTablas(Icab).Fila("PobEntrega").ToString
            vDatosEntrega(4) = lsTablas(Icab).Fila("ProvEntrega").ToString
            DesDirEnvio.Text = vDatosEntrega(1)
            aAlf(12).Text = lsTablas(Icab).Fila("Pedido").ToString
            aAlf(15).Text = lsTablas(Icab).Fila("rec")
            aNum(1).Value = lsTablas(Icab).Fila("Dto")
            aNum(3).Value = lsTablas(Icab).Fila("Portes")
            aNum(6).Value = lsTablas(Icab).Fila("Ret")
            aNum(7).Value = lsTablas(Icab).Fila("ImporteRet")
            aNum(4).Value = lsTablas(Icab).Fila("Impo_Reclica")
            aNum(8).Value = lsTablas(Icab).Fila("Impo_Acumula")


            '=============================================================================================
            'MOSTRAR INFORMACION DE FACTURA DEL ALBARAN 
            '=============================================================================================
            pnFacturado.Text = ""
            pnNumFacturado.Text = ""
            pnFecFacturado.Text = ""

            If (aAlf(0).Text = "A" Or aAlf(0).Text = "B" Or aAlf(0).Text = "C") And lsTablas(Icab).Fila("Facturado") = "S" Then
                pnFacturado.Text = "Documento Facturado"
                pnNumFacturado.Text = lsTablas(Icab).Fila("Factura") & "-" & lsTablas(Icab).Fila("SerieFac") & "/" & lsTablas(Icab).Fila("NFactura").ToString.PadLeft(6, "0")
                pnFecFacturado.Text = fnValidaFecha(lsTablas(Icab).Fila("FechaFactura"), SentidoFecha.F_Leer)
            End If
            '=============================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        bLeyendo = False
    End Sub

    Private Sub sbLeerCliente()
        Dim vSQL As String = ""
        Dim vSQLFacturarA As String = "(select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=c.FacturarA) as FacturarA_Nombre"

        If aAlf(14).TabStop = False Then aAlf(14).TabStop = True

        Try
            sbActivarCamposCliente(False)
            vCliePlataforma = False
            vCodCliDtoRef = aAlf(3).Text : vTextoMoneda = "€" : ImprimirReferenciaCliente = False
            vEmailCliente = "" : VCodigoEmail = aAlf(3).Text
            vFacturarA = "" : vFacturarA_Nombre = ""

            vSQL = "select " & vSQLFacturarA & ", * from " & lsTablas(iCli).Tabla_Parseada & " c where codigo='" & aAlf(3).Text & "'"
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
                    aAlf(16).Text = vRegCli("telefono")
                    vEmailCliente = vRegCli("Email")
                    chkIvaPais.Checked = vRegCli("FraIvaPais")
                    aCbo(0).SelectedValue = IIf(vRegCli("Pais").ToString.Trim = "", "ES", vRegCli("Pais").ToString)


                Else
                    aAlf(5).Text = vRegCli("NombreComercial")
                End If



                If vRegCli("ClientePrecios").ToString.Trim <> "" Then vCodCliDtoRef = vRegCli("ClientePrecios")

                vFacturarA = vRegCli("FacturarA")
                vFacturarA_Nombre = vRegCli("FacturarA_Nombre")
                vNumeroProveedor = vRegCli("CodProveedor")
                vExcandalloCliente = vRegCli("Impr_Escan")
                vTextoMoneda = vRegCli("TextoMoneda").ToString.Trim
                ImprimirReferenciaCliente = vRegCli("Ref_Propia")
                vCliePlataforma = vRegCli("Plataforma")

                If vRegCli("Id") <> SDbl(aAlf(3).Tag) Then
                    aAlf(15).Text = vRegCli("RecEq")
                    aAlf(14).Text = vRegCli("FormaPago")

                    If aAlf(14).Text = "" Then
                        pnDesFPago.Text = ""
                    Else
                        pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & aAlf(14).Text & "'")
                    End If

                    If vRegCli("Dto") <> 0 Then aNum(1).Value = vRegCli("Dto")
                End If

                '---- copias -----------------------
                Select Case aAlf(0).Text
                    Case "A", "B", "C" 'albaranes
                        sbLeerDireccion("A")
                        aNum(9).Value = vRegCli("CopiasAlb")

                    Case "D", "E", "F" 'facturas
                        sbLeerDireccion("F")
                        aNum(9).Value = vRegCli("CopiasAlb")

                    Case Else
                        aNum(9).Value = 1
                End Select
                '-----------------------------------                

                '---- leer riesto del cliente ----
                If vConfig.VerRiesgo = True Then sbLeerRiesgoCliente(vFacturarA)
                '---------------------------------

            Else 'no encontrado
                For i As Short = 5 To 11 : aAlf(i).Text = "" : Next i

                aNum(1).Value = 0 '%dto
                aAlf(14).Text = "" : pnDesFPago.Text = "" 'forma de pago
                aAlf(15).Text = "N"
                '---- vaciar campos de riesgo del cliente ----
                aNum(11).Text = "" : aNum(12).Text = "" : aNum(13).Text = "" : aNum(14).Text = "" : aNum(15).Text = ""
                '---------------------------------------------

                chkIvaPais.Checked = False
                aCbo(0).SelectedValue = "ES"

            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        sbRecargarIvaPais()

    End Sub

    Private Sub sbLeerDireccion(pTipo As String)
        Dim vRegDir As DataRow

        Try

            vRegDir = lsTablas(iDir).LeerRegistro_GetRow(lsTablas(iDir).Tabla, "Tipo='" & pTipo & "' and codigo='" & aAlf(3).Text & "'")
            If IsNothing(vRegDir) = False Then
                aAlf(6).Text = vRegDir("RazonSocial")
                aAlf(7).Text = vRegDir("Direccion")
                aAlf(8).Text = vRegDir("CP")
                aAlf(9).Text = vRegDir("Poblacion")
                aAlf(10).Text = vRegDir("Provincia")
            Else 'direccion principal                
                aAlf(7).Text = vRegCli("Direccion")
                aAlf(8).Text = vRegCli("CP")
                aAlf(9).Text = vRegCli("Poblacion")
                aAlf(10).Text = vRegCli("Provincia")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerNumerador(pTipoDoc As String, pSerie As String)

        vNumerador = ""
        vAlmacenDeposito = ""

        If pSerie = "" Then Exit Sub
        pSerie = pSerie.PadLeft(aAlf(2).MaxLength, "0")
        aAlf(2).Text = pSerie

        Try
            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(2).Text & "'") = True Then
                vAlmacenDeposito = lsTablas(iNDocE).Fila("AlmacenDeposito")
                pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
                pnTipoDoc.Tag = lsTablas(iNDocE).Fila("id")

                Select Case pTipoDoc   'aAlf(0).Text
                    Case "A" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumA") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                    Case "B" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumB") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                    Case "C" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumC") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")

                    Case "S"
                        aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumS") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                        vAlmacenDeposito = lsTablas(iNDocE).Fila("AlmacenDeposito")

                    Case "D" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumD") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                    Case "E", "F" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumF") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                    Case "T" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumT") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                    Case "R" : aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumR") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                End Select
                vNumerador = aAlf(1).Text
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    MsgBox("No hay Numeradores para esta << SERIE >>.", MsgBoxStyle.Information)
                    aAlf(1).Text = ""
                    aAlf(2).Focus()
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbLeerPreciosCliente()

        '==================================================================================
        'ORDEN DE PRIORIDAD DE APLICACIÓN DE LOS DESCUENTOS DE CLIENTES
        '==================================================================================
        '1.- CLIENTE Y ARTICULO (Cliente='00001' y Referencia='ABC')
        '2.- UN CLIENTE, UN PROVEEDOR, UNA FAMILIA (Cliente='00001' y Proveedor='00001' y Familia='8')
        '3.- TODOS LOS CLIENTES, UN PROVEEDOR, UNA FAMILIA (Proveedor='00001' y Familia='8')
        '4.- TODOS LOS CLIENTES, TODOS LOS PROVEEDORES, UNA FAMILIA (Familia='8')
        '5.- TODOS LOS CLIENTES, UN PROVEEDOR, TODAS LAS FAMILIAS (Proveedor='00001')
        '6.- UN CLIENTE, UN PROVEEDOR, TODAS LAS FAMILIAS (Cliente='00001' y Proveedor='00001')
        '7.- UN CLIENTE, TODOS LOS PROVEEDORES, UNA FAMILIA (Cliente='00001' y Familia='8')
        '8.- UN CLIENTE, TODOS LOS PROVEEDORES, TODAS LAS FAMILIAS (Cliente='00001')
        '==================================================================================

        If aAlf(3).Text = "99999" Then Exit Sub

        Try
            '===========================================================================================
            'APLICAR TARIFA ASIGNADA AL CLIENTE
            '===========================================================================================
            If vRegCli("Tarifa") <> "" Then
                vRegAux = lsTablas(iPre).LeerRegistro_GetRow(lsTablas(iPre).Tabla, "Tarifa='" & vRegCli("Tarifa") & "' AND Referencia='" & aAlfG(vIdxRef).Text & "'")
                If IsNothing(vRegAux) = False Then
                    If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                    If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                End If
            End If
            '===========================================================================================



            '===========================================================================================
            'APLICAR DESCUENTO POR CLIENTE Y ARTICULO
            '===========================================================================================
            vRegAux = lsTablas(iDtCliArt).LeerRegistro_GetRow(lsTablas(iDtCliArt).Tabla, "cliente='" & vCodCliDtoRef & "' AND Referencia='" & aAlfG(vIdxRef).Text & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'APLICAR DESCUENTO CLIENTE, PROVEEDOR, FAMILA
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "' AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'Todos clientes, un Proveedor, una familia
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****' AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'Todos clientes, Todos proveedores, una familia
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****'  AND Proveedor='*****' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'Todos clientes, un proveedor, todas familias
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****'  AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - un Proveedor - todas Familas
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "'  AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - todos Proveedores - una Famila
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "'  AND Proveedor='*****' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - Todos Proveedores - todas Familas
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "' And Proveedor='*****' And Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'Todos clientes, todos proveedores, todas familias
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****' And Proveedor='*****' And Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDto).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDto2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDto3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.Message)
        End Try

    End Sub

    Private Sub sbLeerRiesgoCliente(pCodigoFacturarA As String)
        Dim vImporteRiesgo As Double = 0
        Dim vImporteReisgoAd As Double = 0
        Dim vFechaIniRiesgo As Long = 0
        Dim vFechaFinRiesgo As Long = 0

        Tab1.BackColor = Color.Transparent

        If aAlf(3).Text = "99999" Then Exit Sub
        If pCodigoFacturarA = "" Then pCodigoFacturarA = aAlf(3).Text



        '---- leer el riesgo del cliente FacturarA -----------------
        If pCodigoFacturarA = vRegCli("codigo") Then
            If vRegCli("ClienteClasificado") <> "S" Then Exit Sub

            vImporteRiesgo = vRegCli("ImporteRiesgo") 'Riesgo asignado
            vImporteReisgoAd = vRegCli("ImporteRiesgoAd") 'Riesgo asignado adicional
            vFechaIniRiesgo = vRegCli("FechaIniRiesgo")
            vFechaFinRiesgo = IIf(vRegCli("FechaFinRiesgoAd") > 0, vRegCli("FechaFinRiesgoAd"), vRegCli("FechaFinRiesgo"))

        Else
            Dim vRegCliRiesgo As DataRow

            Try
                Dim vSQL As String = ""

                fnAbreTablaAux(iAuxCli, iCli, Me.Name)

                vSQL = "select ClienteClasificado,importeRiesgo,ImporteRiesgoAd,FechaIniRiesgo,FechaFinRiesgo,FechaFinRiesgoAd from " & lsTablas(iAuxCli).Tabla_Parseada & " where codigo='" & pCodigoFacturarA & "'"

                vRegCliRiesgo = lsTablas(iAuxCli).LeerRegistro_GetRow(vSQL)
                If IsNothing(vRegCliRiesgo) = True Then
                    Exit Sub
                Else
                    If vRegCliRiesgo("ClienteClasificado") <> "S" Then Exit Sub
                End If

                vImporteRiesgo = vRegCliRiesgo("ImporteRiesgo") 'Riesgo asignado
                vImporteReisgoAd = vRegCliRiesgo("ImporteRiesgoAd") 'Riesgo asignado adicional
                vFechaIniRiesgo = vRegCliRiesgo("FechaIniRiesgo")
                vFechaFinRiesgo = IIf(vRegCliRiesgo("FechaFinRiesgoAd") > 0, vRegCliRiesgo("FechaFinRiesgoAd"), vRegCliRiesgo("FechaFinRiesgo"))

            Catch ex As Exception
                sbOnERROR(Name, "Error al leer Riesgo del cliente.", "[vSQL=" & vSQL & "] - " & ex.ToString)
                fnCierraTablaAux(lsTablas(iAuxCli))
                Exit Sub
            End Try

            fnCierraTablaAux(lsTablas(iAuxCli))
        End If
        '-----------------------------------------------------------



        Try

            aNum(11).Value = vImporteRiesgo
            aNum(13).Value = vImporteReisgoAd

            Dim vRiesgo As eRiesgoCliente = fnLeerRiesgoCliente(pCodigoFacturarA, vFechaIniRiesgo, vFechaFinRiesgo)

            aNum(14).Value = vRiesgo.ImporteAlbaranes
            aNum(15).Value = vRiesgo.ImporteFacturas
            aNum(12).Value = vRiesgo.ImporteAcumulado

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Cliente=" & aAlf(3).Text & "][pCodigoFacturarA=" & pCodigoFacturarA & "]")
        End Try

        If aNum(11).Value + aNum(13).Value < aNum(12).Value Then
            Tab1.BackColor = Color.Red
        End If

    End Sub

    Private Sub sbLeerUltimosPrecios(pReferencia As String)

        Try

            CGridUP.Borra_Grid()

            sbLeerUltimosPreciosVenta(pReferencia, aAlf(3).Text, GridUP, vCAlbar, vCFecUP, vCDtoUP, vCPreUP)

            If GridUP.Rows > CGridUP.NumLineas Then GridUP.ScrollBars = ScrollBars.Vertical

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarArticulo(pLimpiarCargaGrid As Boolean)

        Try

            If pLimpiarCargaGrid = True Then
                CGrid.Carga_Box()
                pnLote.Text = ""
                pnFCaducidad.Text = ""
                aAlfG(vIdxDes).Texto_Enabled = True
            End If

            CGridUP.Borra_Grid() 'limpiar Grid ultimos precios
            sbLimpiarGridStock()
            aNum(10).Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarGridStock()

        Try

            'Limpiar Grid de Stock
            GridA.set_ColDataType(vCAU, GetType(String)) 'Stock actual unidades
            GridA.set_Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpText, 1, vCAU, GridA.Rows - 1, vCAU, "")
            GridA.set_ColDataType(vCAU, GetType(Double)) 'Stock actual unidades
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)



        Try

            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then sbEliminarDocumentoSinGrabar()

            lsTablas(Icab).DesBloquearRegistro()
            lsTablas(iNDocE).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            aBtn(1).Visible = False

            For i As Short = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            For i As Short = 0 To aChk.Count - 1
                aChk(i).Checked = False
            Next

            '---- Limpiar residuos -------------------
            sbLimpiarPuntoVerde()
            '-----------------------------------------


            ' Si la forma de pago es FC se pone el tabstop a false
            If aAlf(14).TabStop = False Then aAlf(14).TabStop = True

            aAlfG(vIdxDes).Texto_Enabled = False
            aAlf(0).Tag = ""
            pnTipoDoc.Tag = ""
            vNumInterno = ""
            vNumInternoLeido = ""
            Tab.SelectTab(0)
            CGrid.Borra_Grid()
            CGridUP.Borra_Grid() 'limpiar Grid ultimos precios
            sbLimpiarGridStock()

            '---- Limpiar Grid IVAS ----
            For f As Short = 1 To 3
                For c As Short = 0 To 4
                    GridIVA.set_TextMatrix(f, c, "")
                Next
            Next
            '---------------------------                        

            vActualizaDocuModificado = False
            pnDesDoc.Text = ""
            pnSerie.Text = ""
            pnDesGestor.Text = ""
            vNumerador = ""
            pnLote.Text = ""
            pnFCaducidad.Text = ""
            pnDesFPago.Text = ""
            pnFacturado.Text = ""
            pnNumFacturado.Text = ""
            pnFecFacturado.Text = ""
            vCodCliDtoRef = ""
            DesDirEnvio.Text = ""
            vCliePlataforma = False
            Tab1.BackColor = Color.Transparent

            btnOpciones_09.Tag = "" : btnOpciones_10.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_09.Refresh()
            btnOpciones_10.Refresh()


            '---- Valores por defecto ----------------------------
            vDatosEntrega(0) = ""
            vDatosEntrega(1) = ""
            vDatosEntrega(2) = ""
            vDatosEntrega(3) = ""
            vDatosEntrega(4) = ""

            aFec(0).Text = Now.Date
            aNum(9).Value = 1 'nº copias
            If vConfig.SerieDef <> "" Then aAlf(2).Text = vConfig.SerieDef Else aAlf(2).Text = "001" 'serie
            pnTipoDoc.Left = pnDocumento.Left
            pnTipoDoc.Top = pnMedio.Top - 25
            pnTipoDoc.Visible = True
            aNumG(vIdxEti).TabStop = False
            '-----------------------------------------------------

            aCbo(0).SelectedValue = "ES"
            chkIvaPais.Checked = False
            sbActivarCamposCliente(False)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(ICab).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            '---- COMPROBAR SI EL DOCUMENTO ESTA GRABADO -----
            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then
                MsgBox("El documento no esta grabado.", MsgBoxStyle.Exclamation)
                aFec(0).Focus()
                Exit Sub
            End If
            '--------------------------------------------------


            lsTablas(ICab).MoveFrist()

            If lsTablas(ICab).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(Icab), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aFec(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(ICab).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            '---- COMPROBAR SI EL DOCUMENTO ESTA GRABADO -----
            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then
                MsgBox("El documento no esta grabado.", MsgBoxStyle.Exclamation)
                aFec(0).Focus()
                Exit Sub
            End If
            '--------------------------------------------------


            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(ICab).MoveFrist()
            Else
                lsTablas(ICab).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(ICab).MoveNext()
            End If

            If lsTablas(Icab).Status <> 0 And lsTablas(Icab).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(Icab), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aFec(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(ICab).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            '---- COMPROBAR SI EL DOCUMENTO ESTA GRABADO -----
            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then
                MsgBox("El documento no esta grabado.", MsgBoxStyle.Exclamation)
                aFec(0).Focus()
                Exit Sub
            End If
            '--------------------------------------------------


            lsTablas(ICab).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(ICab).MoveLast()

            If lsTablas(ICab).Status <> 0 And lsTablas(ICab).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(Icab), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aFec(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabarLineasImportadas()
        Dim vAñoPedido As String = ""
        Dim vSerie As String = ""
        Dim vNumero As String = ""
        Dim vExistePedido As Boolean = False

        Try

            '========================================================================================
            'GRABAR LINEAS IMPORTADAS
            '========================================================================================
            '---- Indices de columnas de importacion -----------------------
            Dim vCoRef As Short = 1 'Columna Referencia
            Dim vCoUniP As Short = 2 'Columna unidades pedidas
            Dim vCoUniR As Short = 3 'Columna unidades servidas
            Dim vCoNula As Short = 4 'Columna Nula (utilizada para el espaciado)
            Dim vCoAl As Short = 5 'Columna almacen
            Dim vCoUni As Short = 6 'Columna unidades 
            Dim vCoPre As Short = 7 'Columna Precio
            Dim vCoDt1 As Short = 8 'Columna %Dt1
            Dim vCoDt2 As Short = 9 'Columna %Dt1
            Dim vCoDt3 As Short = 10 'Columna %Dt1
            Dim vCoNetU As Short = 11 'Columna Neto unitario
            Dim vCoTot As Short = 12 'Columna Total
            Dim vCoX As Short = 13 'Columna cerrar linea    
            Dim vCoId As Short = 14 'Columna Id
            Dim vCoDes As Short = 15 'Columna Descripción
            Dim vCoLPed As Short = 16 'línea del pedido
            Dim vCoTra As Short = 17 'Trazabilidad
            Dim vCoLot As Short = 18 'Lote
            Dim vCoFCad As Short = 19 'Fecha Cad    
            Dim vCoIva As Short = 20 'Iva    
            Dim vCoTar As Short = 21 'tarifa
            Dim vCoPro As Short = 22 'proveedor
            Dim vCoFam As Short = 23 'familia
            Dim vCoAPed As Short = 24 'Año Pedido
            Dim vCoNPed As Short = 25 'Pedido
            '------------------------------------------------------------

            vCargandoGrid = True

            For vLinea As Short = 0 To vTraspasaGrid.Rows - 1
                aAlfG(vIdxRef).Text = vTraspasaGrid(vLinea, vCoRef)                  'Referencia
                aAlfG(vIdxDes).Text = vTraspasaGrid(vLinea, vCoDes)                   'Descirpción                                           
                aAlfG(vIdxAl).Text = vTraspasaGrid(vLinea, vCoAl)                     'Almacen
                aNumG(vIdxCan).Value = SDbl(vTraspasaGrid(vLinea, vCoUni))            'Unidades                
                aNumG(vIdxPre).Value = SDbl(vTraspasaGrid(vLinea, vCoPre))            'Precio
                aNumG(vIdxDto).Value = SDbl(vTraspasaGrid(vLinea, vCoDt1))            'Dto
                aNumG(vIdxDto2).Value = SDbl(vTraspasaGrid(vLinea, vCoDt2))            'Dto
                aNumG(vIdxDto3).Value = SDbl(vTraspasaGrid(vLinea, vCoDt3))            'Dto
                aNumG(vIdxNet).Value = SDbl(vTraspasaGrid(vLinea, vCoNetU))           'Neto
                aNumG(vIdxImp).Value = SDbl(vTraspasaGrid(vLinea, vCoTot))            'Total Linea
                aNumG(vIdxIVA).Value = SDbl(vTraspasaGrid(vLinea, vCoIva))            'Iva

                CGrid.BotonGrabarLinea()

                '---- Mirar si tiene Residuos ----------------------------------------------
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & vTraspasaGrid(vLinea, vCoRef) & "'")
                If IsNothing(vRegArt) = False Then
                    CGrid.Text(sv.Value - 1, vCEsc) = fnGrabarCheck(vRegArt("Escandallo"))                                    'Escandallo 

                    If vRegArt("Reciclaje") <> "" Then 'Miro si tiene residuo
                        vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vRegArt("Reciclaje") & "'")
                        If IsNothing(vRegResiduos) = False Then
                            CGrid.TextoAGrid(sv.Value - 1, vCRes, vRegResiduos("importe"))
                        Else
                            CGrid.TextoAGrid(sv.Value - 1, vCRes, 0)
                        End If
                    End If

                    If vRegArt("Acumula") <> "" Then 'Miro si tiene residuo Acumulado
                        vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vRegArt("Acumula") & "'")
                        If IsNothing(vRegResiduos) = False Then
                            CGrid.TextoAGrid(sv.Value - 1, vCResAcu, vRegResiduos("importe"))
                        Else
                            CGrid.TextoAGrid(sv.Value - 1, vCResAcu, 0)
                        End If
                    End If
                Else
                    CGrid.Text(sv.Value - 1, vCEsc) = ""      'Escandallo 
                    CGrid.TextoAGrid(sv.Value - 1, vCRes, 0)
                    CGrid.TextoAGrid(sv.Value - 1, vCResAcu, 0)
                End If
                '----------------------------------------------------------------------------

                CGrid.Text(sv.Value - 1, vCLot) = vTraspasaGrid(vLinea, vCoLot)         'lote
                CGrid.Text(sv.Value - 1, vCFCad) = vTraspasaGrid(vLinea, vCoFCad)       'fecha caducidad
                CGrid.Text(sv.Value - 1, vCTra) = vTraspasaGrid(vLinea, vCoTra)         'Trazabilidda                
                CGrid.Text(sv.Value - 1, vCAPed) = vTraspasaGrid(vLinea, vCoAPed)       'Año Pedido
                CGrid.Text(sv.Value - 1, vCNPed) = vTraspasaGrid(vLinea, vCoNPed)       'Numero Pedido
                CGrid.Text(sv.Value - 1, vCLPed) = vTraspasaGrid(vLinea, vCoLPed)         'Linea Pedido                                

                vAñoPedido = vTraspasaGrid(vLinea, vCoAPed)      'Año Pedido
                vNumero = vTraspasaGrid(vLinea, vCoNPed)       'Numero Pedido
                aAlf(12).Text = vAñoPedido & "-" & vNumero 'nº pedido

                '--------------------------------------------------------------------------------- D2-138
                ' Se lee la cabecera del pedido para poner el campo su pedido 
                Dim vRegCPed As DataRow
                vRegCPed = lsTablas(iCPCli).LeerRegistro_GetRow(lsTablas(iCPCli).Tabla_Parseada, "Año='" & vAñoPedido & "' and Serie='" & vNumero.Substring(0, 3) & "' AND Numero='" & vNumero.Substring(4) & "'")
                If IsNothing(vRegCPed) = False Then
                    If vRegCPed("Su_Pedido") <> "" Then aAlf(12).Text = vRegCPed("Su_Pedido")
                End If
                '---------------------------------------------------------------------------------

                fnGrabarLinea()

                If vExistePedido = False Then vExistePedido = True
            Next

            vTraspasaGrid.Rows = 0
            '========================================================================================

            If vExistePedido = True Then
                sbCalcularTotalDocumento()
                fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False

    End Sub

#End Region

    Sub sBLeer_Notas_Avisos()

        Try
            btnOpciones_09.Tag = vRegCli("Notas").ToString.Trim
            btnOpciones_10.Tag = vRegCli("Avisos").ToString.Trim

            '---- Notas ---------------------------------------------------
            If btnOpciones_09.Tag <> "" Then
                btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            btnOpciones_09.Refresh()
            '--------------------------------------------------------------

            '---- Avisos --------------------------------------------------
            If btnOpciones_10.Tag <> "" Then
                btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            btnOpciones_10.Refresh()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Function sBLeer_Seleccionado() As Boolean
        sBLeer_Seleccionado = False
        Try
            pnDesDoc.Text = fnLeerTipoDoc(aAlf(0).Text)
            If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & aAlf(1).Text & "'") = True Then
                sBLeer_Seleccionado = True
                sbLeer()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Sub sbActualizarNumeradorInterno()

        Try

            '==============================================================================================================
            'ACTUALIZAR EL NUMERADOR INTERNO AL DOCUMENTO GRABADO
            '==============================================================================================================
            '---- CABECERA -------------
            vSQL = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'"
            If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Icab), Name, "[Tabla=" & lsTablas(Icab).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            sbGrabarLogGrabacionAlbaranes(Name, "Actualiza Numerador Interno en Cabecera", vSQL)
            '---------------------------

            '---- DETALLE --------------
            vSQL = "UPDATE " & lsTablas(Idet).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'"
            If lsTablas(Idet).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Idet), Name, "[Tabla=" & lsTablas(Idet).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            sbGrabarLogGrabacionAlbaranes(Name, "Actualiza Numerador Interno en Detalle", vSQL)
            '---------------------------


            If aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D" Or aAlf(0).Text = "R" Or aAlf(0).Text = "T" Then
                Dim vTDoc As String = aAlf(0).Text
                '---- RESUMEN FACTURACION -------------
                If vTDoc = "E" Then
                    vTDoc = "F"
                ElseIf vTDoc = "D" Then
                    vTDoc = "A"
                End If


                If lsTablas(Iresu).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Iresu).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE TipoDoc='" & vTDoc & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'") = False Then
                    sbERRORES(lsTablas(Iresu), Name, "[Tabla=" & lsTablas(Iresu).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
                '--------------------------------------

                '---- Debitos -------------
                If (aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D") And aAlf(3).Text <> "99999" And vCliePlataforma = False Then '#plataforma#
                    If aAlf(0).Text = "D" Then vDocDebitos = "A" Else vDocDebitos = aAlf(0).Text
                    If lsTablas(Idebitos).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Idebitos).Tabla_Parseada & " SET Numero_Ftra='" & aAlf(1).Text & "' WHERE Tipo_Doc='" & vDocDebitos & "' and Año='" & aFec(0).Text.Substring(6, 4) & "' and Serie='" & aAlf(2).Text & "' and Numero_Ftra='" & vNumInterno & "'") = False Then
                        sbERRORES(lsTablas(Idebitos), Name, "[Tabla=" & lsTablas(Idebitos).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Sub
                    End If
                    '--------------------------------------

                    If aAlf(0).Text = "F" Then
                        If lsTablas(Icobros).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Icobros).Tabla_Parseada & " SET Numero_Factura='" & aAlf(1).Text & "' WHERE Tipo_Ftra='" & vDocDebitos & "' and Año='" & aFec(0).Text.Substring(6, 4) & "' and Serie='" & aAlf(2).Text & "' and Numero_Factura='" & vNumInterno & "'") = False Then
                            sbERRORES(lsTablas(Icobros), Name, "[Tabla=" & lsTablas(Icobros).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                        '--------------------------------------
                    End If
                End If
            End If

            '---- ESCANDALLO VENTA -------------
            If lsTablas(iEVta).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iEVta).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(iEVta), Name, "[Tabla=" & lsTablas(iEVta).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '--------------------------------------

            '---- ACTUALIZAR NDOCUMENTO EN Nº DE SERIES --------------------------
            If fnActualizarAsignacionNSerie("NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & aAlf(1).Text & "'", "NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumInterno & "'") = False Then
                Exit Sub
            End If
            '---------------------------------------------------------------------            
            '==============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vNumInterno = aAlf(1).Text

    End Sub

    Private Sub sbEliminarDocumentoSinGrabar()

        Try

            '==============================================================================================================
            'ELIMINAR REGISTROS DEL DOCUMENTO SIN GRABAR
            '==============================================================================================================
            '---- CABECERA -------------
            If lsTablas(Icab).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(Icab), Name, "[Tabla=" & lsTablas(Icab).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            If lsTablas(Idet).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(Idet), Name, "[Tabla=" & lsTablas(Idet).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            Else
                For vLinea = 1 To sv.Maximum - 1
                    '---- ACTUALIZAR STOCK ------------------------------------------------------------------------------
                    If CGrid.Text(vLinea, vCRef) <> "." And CGrid.Text(vLinea, vCRef).ToString.ToUpper <> "NR" And CGrid.Text(vLinea, vCRef).ToString.ToUpper <> "NRSC" Then
                        If CGrid.Text(vLinea, vCEsc) = "S" Then
                            sbEliminarEscandallo()
                        End If
                    End If
                    '----------------------------------------------------------------------------------------------------

                    '=============================================================================================
                    'COMPROBAR SI LA LINEA ES DE UN PEDIDO
                    '(Para desactualizar la línea del pedido)
                    '=============================================================================================                
                    If CGrid.Text(vLinea, vCNPed) <> "" Then
                        'Restar unidades
                        fnActualizarLineaPedidoCliente(CGrid.Text(vLinea, vCAPed), CGrid.Text(vLinea, vCNPed).ToString.Substring(0, 3), CGrid.Text(vLinea, vCNPed).ToString.Substring(4), CGrid.Value(vLinea, vCLPed), "", 0, CGrid.Value(vLinea, vCCan) * (-1))
                    End If
                    '=============================================================================================
                Next

                '=================================================================================================
                'ELIMINAR LOS Nº DE SERIE DEL DOCUMENTO
                '=================================================================================================                
                fnActualizarAsignacionNSerie("NDocumento='',LDocumento='0'", "NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumInterno & "'")
                '=================================================================================================
            End If
            '---------------------------


            '---- RESUMEN FACTURACION -------------
            If aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D" Or aAlf(0).Text = "R" Or aAlf(0).Text = "T" Then
                If aAlf(0).Text = "D" Then vDocDebitos = "A" Else vDocDebitos = aAlf(0).Text

                If lsTablas(IResu).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(IResu).Tabla_Parseada & " WHERE TipoDoc='" & IIf(vDocDebitos = "F" Or vDocDebitos = "E", "F", vDocDebitos) & "' AND Serie='" & aAlf(2).Text & "' and Numero='" & vNumInterno & "'") = False Then
                    sbERRORES(lsTablas(IResu), Name, "[Tabla=" & lsTablas(IResu).Tabla_Parseada & "][Tipo Doc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
                '--------------------------------------

                '---- Borro los debitos ---------------------
                If (aAlf(0).Text = "F" Or aAlf(0).Text = "E" Or aAlf(0).Text = "D") And aAlf(3).Text <> "99999" And vCliePlataforma = False Then '#plataforma#                    
                    If lsTablas(Idebitos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE Tipo_Doc='" & vDocDebitos & "' and Año='" & aFec(0).Text.Substring(6, 4) & "' and Serie='" & aAlf(2).Text & "' and Numero_Ftra='" & vNumInterno & "'") = False Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idebitos).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "]")
                    End If

                    If aAlf(0).Text = "F" Then
                        If lsTablas(Icobros).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE Tipo_Ftra='" & vDocDebitos & "' and Año='" & aFec(0).Text.Substring(6, 4) & "' and Serie='" & aAlf(2).Text & "' and Numero_Factura='" & vNumInterno & "'") = False Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & aAlf(0).Text & "][Serie=" & aAlf(2).Text & "][Numero=" & aAlf(1).Text & "]")
                        End If
                    End If
                End If
                '--------------------------------------------
            End If
            '==============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbImporta_Oferta()
        Dim vSerie, vOferta, vSufijo As String, vAlmacen As String
        Dim vExisteOferta As Boolean = False

        TestArray = Split(vNumeroOferta.Trim, "|")
        vSerie = TestArray(0)
        vOferta = TestArray(1)
        vSufijo = TestArray(2)
        vAlmacen = TestArray(3)
        fnAbreTablaAux(iAux3, iDOfe, Me.Name) 'Auxiliar para leer lineas

        Dim vSQL As String = "SELECT * FROM " & lsTablas(iAux3).Tabla_Parseada & " WHERE Serie='" & vSerie & "' AND Numero='" & vOferta & "' AND Sufijo='" & vSufijo & "' and Aceptado='true' ORDER BY Linea"

        lsTablas(iAux3).Lector_Cargar(vSQL)

        Try
            Do Until lsTablas(iAux3).Lector.Read = False
                aAlfG(vIdxRef).Text = lsTablas(iAux3).Lector("Referencia")
                aAlfG(vIdxDes).Text = lsTablas(iAux3).Lector("Descripcion")
                aAlfG(vIdxAl).Text = vAlmacen
                aNumG(vIdxCan).Value = lsTablas(iAux3).Lector("Unidades")
                aNumG(vIdxPre).Value = lsTablas(iAux3).Lector("Precio")
                aNumG(vIdxDto).Value = lsTablas(iAux3).Lector("Dto")
                aNumG(vIdxDto2).Value = lsTablas(iAux3).Lector("Dto2")
                aNumG(vIdxDto3).Value = lsTablas(iAux3).Lector("Dto3")
                aNumG(vIdxNet).Value = lsTablas(iAux3).Lector("Importe")
                aNumG(vIdxImp).Value = lsTablas(iAux3).Lector("ImpoLinea")
                aNumG(vIdxEti).Value = 0
                aAlfG(vIdxRef).Tag = ""
                aNumG(vIdxIVA).Value = 0
                CGrid.Text(sv.Value, vCLot) = ""           'lote
                CGrid.Text(sv.Value, vCFCad) = ""          'fecha caducidad
                CGrid.Text(sv.Value, vCTra) = ""           'Trazabilidda
                CGrid.Text(sv.Value, vCEsc) = ""           'Escandallo 
                CGrid.TextoAGrid(sv.Value, vCRes, 0)       'residuos
                CGrid.TextoAGrid(sv.Value, vCResAcu, 0)    'residuos Acumulados

                If aAlfG(vIdxRef).Text.ToUpper = "NR" Or aAlfG(vIdxRef).Text = "NRSC" Or aAlfG(vIdxRef).Text = "." Then
                    If aAlfG(vIdxRef).Text = "." Then
                        aAlfG(vIdxAl).Text = ""
                        For i As Short = 0 To aNumG.Count - 1
                            aNumG(i).Value = 0
                        Next
                    Else
                        aNumG(vIdxIVA).Value = vIVA(1) 'poner por defecto el IVA1
                    End If
                Else
                    vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(vIdxRef).Text & "'")
                    If IsNothing(vRegArt) = False Then
                        CGrid.Text(sv.Value, vCEsc) = fnGrabarCheck(vRegArt("Escandallo"))
                        aNumG(vIdxIVA).Value = vIVA(vRegArt("iva"))
                        CGrid.Text(sv.Value, vCTra) = vRegArt("Trazabilidad")    'trazabilidad
                        CGrid.Text(sv.Value, vCMDes) = vRegArt("ModDescripcion")
                        If vRegArt("Reciclaje") <> "" Then 'Miro si tiene residuo
                            vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vRegArt("Reciclaje") & "'")
                            If IsNothing(vRegResiduos) = False Then
                                CGrid.TextoAGrid(sv.Value, vCRes, vRegResiduos("importe"))
                            End If
                        End If
                        If vRegArt("Acumula") <> "" Then 'Miro si tiene residuo Acumulado
                            vRegResiduos = lsTablas(iRes).LeerRegistro_GetRow(lsTablas(iRes).Tabla, "codigo='" & vRegArt("Acumula") & "'")
                            If IsNothing(vRegResiduos) = False Then
                                CGrid.TextoAGrid(sv.Value, vCResAcu, vRegResiduos("importe"))
                            End If
                        End If
                    End If

                End If

                CGrid.BotonGrabarLinea()

                fnGrabarLinea()

                If vExisteOferta = False Then vExisteOferta = True
            Loop

            If vExisteOferta = True Then
                sbCalcularTotalDocumento()
                fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux3).Lector_Cerrar()

    End Sub

    Sub sbImporta_Albaranes()
        Dim vTipoDoc, vSerie, vNumeroAlb As String, vAlmacen As String
        Dim vExisteOferta As Boolean = False
        TestArray = Split(vNumeroOferta.Trim, "|")
        vTipoDoc = TestArray(0)
        vSerie = TestArray(1)
        vNumeroAlb = TestArray(2)
        vAlmacen = TestArray(3)
        fnAbreTablaAux(iAux1, Idet, Me.Name) 'Auxiliar para leer lineas

        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE TipoDoc='" & vTipoDoc & "' AND Serie='" & vSerie & "' AND Numero='" & vNumeroAlb & "' ORDER BY Linea")

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    aAlfG(vIdxRef).Text = vSQL("Referencia")
                    aAlfG(vIdxDes).Text = vSQL("Descripcion")
                    aAlfG(vIdxAl).Text = vAlmacen
                    aNumG(vIdxCan).Value = vSQL("Unidades")
                    aNumG(vIdxPre).Value = vSQL("Precio")
                    aNumG(vIdxDto).Value = vSQL("Dto")
                    aNumG(vIdxDto2).Value = vSQL("Dto2")
                    aNumG(vIdxDto3).Value = vSQL("Dto3")
                    aNumG(vIdxNet).Value = vSQL("NetoUnitario")
                    aNumG(vIdxImp).Value = vSQL("TotalLinea")
                    aNumG(vIdxEti).Value = 0
                    aNumG(vIdxIVA).Value = vSQL("IVA")
                    CGrid.Text(sv.Value, vCLot) = ""                              'lote
                    CGrid.Text(sv.Value, vCFCad) = ""                             'fecha caducidad
                    CGrid.Text(sv.Value, vCTra) = ""                              'Trazabilidda
                    CGrid.TextoAGrid(sv.Value, vCRes, vSQL("Impo_Recicla"))       'residuos
                    CGrid.TextoAGrid(sv.Value, vCResAcu, vSQL("Impo_Acumula"))    'residuos Acumulados
                    CGrid.Text(sv.Value, vCEsc) = vSQL("Escandallo")              'Escandallo

                    vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(vIdxRef).Text & "'")
                    If IsNothing(vRegArt) = False Then
                        CGrid.Text(sv.Value, vCTra) = vRegArt("Trazabilidad")    'trazabilidad
                        CGrid.Text(sv.Value, vCMDes) = vRegArt("ModDescripcion")
                    End If

                    CGrid.BotonGrabarLinea()

                    fnGrabarLinea()
                    If vExisteOferta = False Then vExisteOferta = True
                Loop

                If vExisteOferta = True Then
                    sbCalcularTotalDocumento()
                    fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera
                End If

                vSQL.Close()
                vSQL = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbCarga_Totales()
        Try

            If vTextoMoneda = "" Then vTextoMoneda = "€"
            If Cargatotales Then
                If aAlf(0).Text = "A" Or aAlf(0).Text = "D" Or aAlf(0).Text = "R" Then
                    If aNum(5).Value <> 0 Then vTexto = vTextoMoneda + " -" + fNcBlancos(aNum(5).Value, "#,##0.00") Else vTexto = ""
                Else
                    If aNum(5).Value <> 0 Then vTexto = vTextoMoneda + " " + fNcBlancos(aNum(5).Value, "#,##0.00") Else vTexto = ""
                End If
                vVariableImpresion = vVariableImpresion + vTexto + "|"
                Cargatotales = False
            Else
                vTexto = "" : vVariableImpresion = vVariableImpresion + vTexto + "|"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub sbDame_Referencia_Cliente(ByVal vCliente As String, ByVal vReferencia As String)
        vReferenciaCliente = "" : vDescriRefCliente = ""
        Try
            vReg = lsTablas(iRefCli).LeerRegistro_GetRow(lsTablas(iRefCli).Tabla, "Cliente='" & vCliente & "' AND Referencia='" & vReferencia & "'")
            If IsNothing(vReg) = False Then
                vReferenciaCliente = vReg("RefCliente")
                vDescriRefCliente = vReg("DesCli")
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

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

    Private Sub sbConvertirFacturaSimplificada()
        Dim vNumeroAlbaran As String =aAlf(1).Text 
        Dim vNumeroFactura As String = ""
        Dim vTipoSimplificada As String = IIf(aAlf(0).Text = "A", "R", "T")
        Dim vSQL As String = ""
        Dim vFiltroDoc As String = "TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumeroAlbaran  & "'"

        '================================================================
        'ACTUALIZAR NUMERADOR
        '================================================================
        Try
            sbLeerNumerador(vTipoSimplificada, aAlf(2).Text)
            vNumeroFactura = aAlf(1).Text
            If vNumeroFactura = "" Then Exit Sub
            sbActualizarNumerador(vTipoSimplificada)
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar numerador] - " & ex.ToString)
        End Try
        '================================================================



        '================================================================
        'ACTUALIZAR CABECERA
        '================================================================
        Try
            vSQL = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET [Facturado]='S',[TipoDoc]='" & vTipoSimplificada & "',[Numero]='" & vNumeroFactura & "',[Fecha]='" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & "',[Factura]='" & vTipoSimplificada & "',[SerieFac]='" & aAlf(2).Text & "',[Letra_SerieFac]=[LetraSerie],[NFactura]='" & vNumeroFactura & "',[FechaFactura]='" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & "' WHERE " & vFiltroDoc
            If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Icab), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar CABECERA]-[vSQL=" & vSQL & "] - " & ex.ToString)
            Exit Sub
        End Try
        '================================================================



        '================================================================
        'ACTUALIZAR DETALLE
        '================================================================
        Try
            vSQL = "UPDATE " & lsTablas(Idet).Tabla_Parseada & " SET [TipoDoc]='" & vTipoSimplificada & "',[Numero]='" & vNumeroFactura & "',[Fecha]='" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & "' WHERE " & vFiltroDoc
            If lsTablas(Idet).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Idet), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar DETALLE] - " & ex.ToString)
        End Try
        '================================================================



        '================================================================
        'GRABAR RESUMEN_FACTURACION
        '================================================================
        Try
            vSQL = "INSERT INTO " & lsTablas(IResu).Tabla_Parseada & " (TipoDoc,
                                                                       Serie,
                                                                       LetraSerie,
                                                                       Numero,
                                                                       Fecha,
                                                                       Cliente,
                                                                       ImporteNeto,
                                                                       ImporteDto,
                                                                       ImportePortes,
                                                                       Base1,
                                                                       IVA1,
                                                                       ImporteIVA1,
                                                                       Rec1,
                                                                       ImporteRec1,
                                                                       Base2,
                                                                       IVA2,
                                                                       ImporteIVA2,
                                                                       Rec2,
                                                                       ImporteRec2,
                                                                       Base3,
                                                                       IVA3,
                                                                       ImporteIVA3,
                                                                       Rec3,
                                                                       ImporteRec3,
                                                                       FPago,
                                                                       PorceRet,
                                                                       ImporteRet,
                                                                       Impo_Recicla,
                                                                       Impo_Acumula,
                                                                       PasadoConta,
                                                                       NRecibo,
                                                                       Firmada,
                                                                       SujetoPasivo,
                                                                       Pais,
                                                                       UsarIvaPais)
                                                               (SELECT TipoDoc," &
                                                                       "Serie," &
                                                                       "LetraSerie," &
                                                                       "Numero," &
                                                                       "Fecha," &
                                                                       "Cliente," &
                                                                       "TotalNeto," &
                                                                       "ImporteDto," &
                                                                       "Portes," &
                                                                       "Base1," &
                                                                       "IVA1," &
                                                                       "ImporteIVA1," &
                                                                       "Rec1," &
                                                                       "ImporteRec1," &
                                                                       "Base2," &
                                                                       "IVA2," &
                                                                       "ImporteIVA2," &
                                                                       "Rec2," &
                                                                       "ImporteRec2," &
                                                                       "Base3," &
                                                                       "IVA3," &
                                                                       "ImporteIVA3," &
                                                                       "Rec3," &
                                                                       "ImporteRec3," &
                                                                       "FPago," &
                                                                       "Ret," &
                                                                       "ImporteRet," &
                                                                       "Impo_Reclica," &
                                                                       "Impo_Acumula," &
                                                                       "'False'," & 'Pasado Conta
                                                                       "''," & 'NREcibo
                                                                       "'False'," & 'Firmada
                                                                       "'False'," & 'Sujeto Pasivo
                                                                       "Pais," & 'Pais
                                                                       "UsarIvaPais" & 'UsarIvaPais
                                                                 " FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE TipoDoc='" & vTipoSimplificada & "' AND Serie='" & aAlf(2).Text & "' AND Numero='" & vNumeroFactura & "')"
            If lsTablas(IResu).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(IResu), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabar Resumen_Facturacion] - " & ex.ToString)
        End Try
        '================================================================



        '================================================================
        'ACTUALIZAR DOCUMENTO EN Nº SERIES
        '(CARENADOS/EMISORES/P.COMERCIALES)
        '================================================================
        '--- CARENADOS ------------
        Try
            vSQL = "UPDATE " & lsTablas(iCar).Tabla_Parseada & " SET NDocumento='" & Year(Now.Date) & vTipoSimplificada & aAlf(2).Text & vNumeroFactura & "' WHERE NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumeroAlbaran & "'"
            If lsTablas(iCar).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCar), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar NDocumento en CARENADOS] - " & ex.ToString)
        End Try
        '--------------------------

        '--- EMISORES ------------
        Try
            vSQL = "UPDATE " & lsTablas(iEmi).Tabla_Parseada & " SET NDocumento='" & Year(Now.Date) & vTipoSimplificada & aAlf(2).Text & vNumeroFactura & "' WHERE NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumeroAlbaran & "'"
            If lsTablas(iEmi).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEmi), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar NDocumento en EMISORES] - " & ex.ToString)
        End Try
        '--------------------------

        '--- P.COMERCIALES ------------
        Try
            vSQL = "UPDATE " & lsTablas(iPCo).Tabla_Parseada & " SET NDocumento='" & Year(Now.Date) & vTipoSimplificada & aAlf(2).Text & vNumeroFactura & "' WHERE NDocumento='" & Year(aFec(0).Text) & aAlf(0).Text & aAlf(2).Text & vNumeroAlbaran & "'"
            If lsTablas(iPCo).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPCo), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizar NDocumento en P.COMERCIALES] - " & ex.ToString)
        End Try
        '--------------------------
        '================================================================



        '===========================================================================================================
        'IMPRIMIR DOCUMENTO
        '===========================================================================================================
        If MsgBox("¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_TICKET) = True Then
                sbImprimir(vTipoSimplificada)
            End If
        End If
        '===========================================================================================================

        aAlf(0).Focus()

    End Sub


    Private Sub sbLimpiarPuntoVerde()

        For i As Short = 0 To UBound(PuntoVerde)
            PuntoVerde(i).Unidades = 0
            PuntoVerde(i).ImporteTipo = 0
        Next i

    End Sub

    Private Sub frmGrabacionAlbaranes_aCbo_SelectedValueChanged(sender As Object, e As EventArgs) Handles Me.aCbo_SelectedValueChanged

        If Not bLoad Then Exit Sub
        If bLeyendo Then Exit Sub

        sbRecargarIvaPais()

        sbCalcularTotalDocumento() ' Se recalcula el documento
        If IsNumeric(vNumInterno) Then fnGrabarCabecera(False)
    End Sub

    Private Sub chkIvaPais_MouseClick(sender As Object, e As MouseEventArgs) Handles chkIvaPais.MouseClick

    End Sub

    Private Sub chkIvaPais_SicoCheck_ValueChanged(sender As Object, e As EventArgs) Handles chkIvaPais.SicoCheck_ValueChanged

        If Not bLoad Then Exit Sub
        If bLeyendo Then Exit Sub

        sbRecargarIvaPais()

        sbCalcularTotalDocumento() ' Se recalcula el documento
        If IsNumeric(vNumInterno) Then fnGrabarCabecera(False)
    End Sub


    Private Sub sbRecargarIvaPais()

        Dim vRegArt As DataRow
        Dim IdxIva As Integer
        Try
            ' Aquí se miraa si tiene que cargar el iva del pais de destino o España.


            If chkIvaPais.Checked Then
                sbCargarIVAS_Anteriores(aCbo(0).SelectedValue)
                sbCargarIVAS(aFec(0).Text, aCbo(0).SelectedValue)
            Else
                sbCargarIVAS_Anteriores("ES")
                sbCargarIVAS(aFec(0).Text, "ES")
            End If


            ' Una vez cambiado el Iva. Ahora hay que mirar si hay lineas cargadas
            ' Si las hay, hay que modificar el Iva. Tanto en la Grid como en el fichero.
            If sv.Maximum > 1 And bLoad Then
                For i = 1 To sv.Maximum - 1

                    IdxIva = 1 ' Indice del Iva por defecnto

                    If CGrid.Text(i, vCRef).ToString.ToUpper <> "NR" And CGrid.Text(i, vCRef) <> "NRSC" And CGrid.Text(i, vCRef) <> "." Then
                        ' SI es refefrecnia y tiene iva que coja ese indice
                        vRegArt = lsTablas(iArt).LeerRegistro_GetRow("Select Iva From " & lsTablas(iArt).Tabla_Parseada & " Where Referencia='" & CGrid.Text(i, vCRef) & "'")
                        If Not IsNothing(vRegArt) Then
                            IdxIva = vRegArt("IVA")
                        End If
                    End If


                    If CGrid.Text(i, vCRef) <> "." Then
                        ' SI no es . Actualizo el iva de la grid y del fichero
                        CGrid.Text(i, vCIVA) = vPIVA(IdxIva)

                        ' Actualizo el fichero. sin iva en la linea
                        If lsTablas(Idet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Idet).Tabla_Parseada & " SET [IVA]=" & vPIVA(IdxIva) & " WHERE Id=" & CGrid.Text(i, vCId)) = False Then
                            sbERRORES(lsTablas(Idet), Name, "[Id=" & CGrid.Text(i, vCId) & "]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        End If

                    Else
                        CGrid.Text(i, vCIVA) = ""
                        ' Actualizo el fichero
                        If lsTablas(Idet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Idet).Tabla_Parseada & " SET [IVA]=" & 0 & " WHERE Id=" & CGrid.Text(i, vCId)) = False Then
                            sbERRORES(lsTablas(Idet), Name, "[Id=" & CGrid.Text(i, vCId) & "]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        End If
                    End If

                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Regargar Iva Pais] - " & ex.ToString)
        End Try

    End Sub
End Class
