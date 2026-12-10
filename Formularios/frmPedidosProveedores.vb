Public Class frmPedidosProveedores

#Region "Definiciones"
    Dim peF2Art As ePermisosEspeciales
    Dim peF2Pro As ePermisosEspeciales

    Dim vRegPro As Data.DataRow
    Dim vRegArt As Data.DataRow
    Dim vReg As Data.DataRow
    Dim vValorEnvio As New ComboBox
    Dim vValorPortes As New ComboBox
    Dim vLineaInsertada As Boolean = False
    Dim vNLinea As Integer = 0
    Dim vNumerador As String
    Dim vNumInterno As String = ""
    Dim vRefProveedor As String
    Dim vDatosEntrega(4) As String
    Dim vPosi As Integer = 0
    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aFecG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)
    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================        
    Dim vCargandoGrid As Boolean = False
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim StyloGris As C1.Win.C1FlexGrid.CellStyle
    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    '---- Indices de columnas -----------------------
    Dim vCRef As Integer = 1 'Referencia
    Dim vCDes As Integer = 2 'Descripción    
    Dim vCCan As Integer = 3 'Cantidad
    Dim vCPre As Integer = 4 'Precio
    Dim vCDt1 As Integer = 5 '%dto
    Dim vCDt2 As Integer = 6 '%dto
    Dim vCDt3 As Integer = 7 '%dto
    Dim vCDt4 As Integer = 8 '%dto
    Dim vCNetU As Integer = 9 'Neto Unitario
    Dim vCTLin As Integer = 10 'Total línea
    Dim vCFEnt As Integer = 11 'Fecha Entrega
    Dim vCVen As Integer = 12 'Vendedor
    Dim vCOfe As Integer = 13 'Vendedor
    Dim vCSit As Integer = 14 'Situacion de línea
    Dim vCURec As Integer = 15 'Unidades Recibidas
    Dim vCF1Rec As Integer = 16 'Fecha 1ª Recepcion
    Dim vCFURec As Integer = 17 'Fecha Ultima Recepcion    
    Dim vCRPro As Integer = 18 'Ref.Proveedor
    Dim vCNLin As Integer = 19 'Nº linea
    Dim vCId As Integer = 20 'Id
    Dim vCMDes As Integer = 21 'Modificar Descripción
    Dim vCNven As Integer = 22 'Nombre Vendedor
    '------------------------------------------------

    '---- Indices de los controles ------------------
    Dim vIdxRef As Integer = 0  'Referencia
    Dim vIdxDes As Integer = 1  'Descripción    
    Dim vIdxCan As Integer = 0  'Cantidad
    Dim vIdxPre As Integer = 1  'Precio
    Dim vIdxDt1 As Integer = 2  '%Dto
    Dim vIdxDt2 As Integer = 3  '%Dto
    Dim vIdxDt3 As Integer = 4  '%Dto
    Dim vIdxDt4 As Integer = 5  '%Dto
    Dim vIdxNetU As Integer = 6 'Neto Unitario
    Dim vIdxTLin As Integer = 7 'Total Linea
    Dim vIdxFEnt As Integer = 0 'Fecha entrega
    Dim vIdxVen As Integer = 2  'Código Vendedor
    Dim vIdxOfe As Integer = 3  'Oferta

    '------------------------------------------------
    '================================================
    Dim vNombreDoc As String
    Dim vGrabar As Boolean
#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            AddHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
            AddHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.KeyDown, AddressOf Me.aNumG_KeyDown
            AddHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            AddHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        aFecG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)("FecG", Me)
        For Each FecG As SicontrolesWindowsNET.Texto.SicoFecha In aFecG
            AddHandler FecG.SicoText_OnClick, AddressOf Me.aFecG_SicoText_OnClick
            AddHandler FecG.SicoText_OnGotFocus, AddressOf Me.aFecG_SicoText_OnGotFocus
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
            RemoveHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
            RemoveHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            RemoveHandler NumG.KeyDown, AddressOf Me.aNumG_KeyDown
            RemoveHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            RemoveHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        For Each FecG As SicontrolesWindowsNET.Texto.SicoFecha In aFecG
            RemoveHandler FecG.SicoText_OnClick, AddressOf Me.aFecG_SicoText_OnClick
            RemoveHandler FecG.SicoText_OnGotFocus, AddressOf Me.aFecG_SicoText_OnGotFocus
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
                Case 0 'serie
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)



                Case 1 'nº pedido                    
                    If aAlf(vIndice).FocoAnterior <> aAlf(0).hWnd Then aAlf(0).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        Try
            Select Case e.KeyCode
                Case Keys.Enter
                    If vIndice = 8 Then
                        If aAlf(8).Text = "" Then aAlf(8).Text = vAnoCurso
                        aAlf(0).Focus() : Exit Sub
                    End If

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

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'serie
                    vIdxTablaBusca = iCPPro

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        '============================================================================================================
                        'LEER PEDIDO
                        '============================================================================================================                        
                        If lsTablas(iCPPro).GetEqual("Id='" & vTraspasa & "'") = False Then
                            vTraspasa = ""
                            aAlf(0).Focus()
                            Exit Sub
                        End If

                        vTraspasa = ""
                        sbLeer()
                        aFec(0).Focus()
                        '============================================================================================================
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 2 'Forma de Pago
                    vIdxTablaBusca = iFPa

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aCbo(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 3 'Proveedor
                    If Not peF2Pro.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Pro.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iPro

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



                Case 4 'Tramitado por
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        Centro.Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 5 'Agencia transporte
                    vIdxTablaBusca = iATr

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

                Case 6 'Lugar de Entrega
                    vTraspasa = aAlf(3).Text & "|" & aAlf(3).Text & "|" & vDatosEntrega(0) & "|" & vDatosEntrega(1) & "|" & vDatosEntrega(2) & "|" & vDatosEntrega(3) & "|" & vDatosEntrega(4)
                    AbreForm(frmLugarEntrega, True)
                    frmLugarEntrega.Dispose()
                    If vTraspasa <> "" Then
                        vDatosEntrega = vTraspasa.Split("|")
                        aAlf(vIndice).Text = vDatosEntrega(0)
                    End If

                Case 7 'A la atención de
                    vIdxTablaBusca = iCPro
                    vFiltroBusca = "Proveedor='" & aAlf(3).Text & "'"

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

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Try

            '---- poner Serie por defecto ------------------
            If vIndice = 0 And IsNumeric(aAlf(0).Tag) = False Then
                If aAlf(vIndice).FocoSiguiente = aAlf(vIndice + 1).hWnd Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    sbLeerNumerador()
                End If
            End If
            '-----------------------------------------------

            If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0 'serie                                                


                Case 1 'Numero
                    If aAlf(0).Text = "" Or aAlf(vIndice).Text = "" Then
                        aAlf(vIndice).Text = ""
                        Exit Sub
                    End If

                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    '============================================================================================================
                    'LEER PEDIDO
                    '============================================================================================================
                    If lsTablas(iCPPro).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "'") = False Then
                        aAlf(0).Tag = "NO"
                        Exit Sub
                    End If

                    If aAlf(vIndice).FocoSiguiente = aAlf(0).hWnd Then Exit Sub

                    sbLeer()

                    If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() 'esto es para cuando introduce el nº de un Pedido que esta bloqueado
                    '============================================================================================================

                Case 2 'Forma de Pago
                    If aAlf(vIndice).FocoSiguiente <> aCbo(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                        pnDesFormaPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iFPa).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            pnDesFormaPago.Text = ""
                            aAlf(vIndice).Focus() : Exit Sub
                        End If
                    Else
                        pnDesFormaPago.Text = ""
                    End If



                Case 3 'Proveedor
                    If aAlf(vIndice).FocoSiguiente <> aAlf(2).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    vRegPro = lsTablas(iPro).LeerRegistro_GetRow(lsTablas(iPro).Tabla, "codigo='" & aAlf(vIndice).Text & "'")
                    If IsNothing(vRegPro) = False Then
                        pnDesProveedor.Text = vRegPro("NombreComercial")
                        VCodigoEmail = aAlf(vIndice).Text
                        vEmailProveedor = vRegPro("Email")
                        aNum(9).Value = vRegPro("PedidoMinimo")
                        If aAlf(0).Tag = "NO" Then
                            aAlf(2).Text = vRegPro("FormaPago")
                            pnDesFormaPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & vRegPro("FormaPago") & "'")
                        End If

                        Leer_Notas_Avisos()
                    Else
                        aAlf(vIndice).Text = ""
                        pnDesProveedor.Text = ""
                        VCodigoEmail = ""
                        vEmailProveedor = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 4 'Tramitado por
                    If aAlf(vIndice).FocoSiguiente <> Centro.hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesTramitado.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTramitado.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If

                Case 5 'Agencia Transporte
                    If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                        pnDesAgencia.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iATr).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            pnDesAgencia.Text = ""
                            If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub
                        End If
                    Else
                        pnDesAgencia.Text = ""
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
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
                        MsgBox("No Hay Proveedor.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(3).Text : vNombrePasa = pnDesProveedor.Text

                    vTraspasa = btnOpciones_09.Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> btnOpciones_09.Tag Then
                        btnOpciones_09.Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iPro).GetDirect(SDbl(aAlf(3).Tag))
                        lsTablas(iPro).Fila("Notas") = btnOpciones_09.Tag
                        lsTablas(iPro).Update()

                        If lsTablas(iPro).Status <> 0 Then
                            sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iPro).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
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
                        MsgBox("No Hay Proveedor.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(3).Text : vNombrePasa = pnDesProveedor.Text

                    vTraspasa = btnOpciones_10.Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> btnOpciones_10.Tag Then
                        btnOpciones_10.Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iPro).GetDirect(SDbl(aAlf(3).Tag))
                        lsTablas(iPro).Fila("Avisos") = btnOpciones_10.Tag
                        lsTablas(iPro).Update()

                        If lsTablas(iPro).Status <> 0 Then
                            sbERRORES(lsTablas(iPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iPro).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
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

                Case 2
                    vIdxTablaBusca = iPro

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLNotas, True)
                    frmBusquedaSQLNotas.Dispose()
                    Cursor = Cursors.Default

                Case 3 'archivo documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor

                    '---- #viejo# ------------------------------------------
                    'If IsNumeric(aAlf(0).Tag) = True Then vTraspasaEscaner = "PR" & aAlf(3).Text Else vTraspasaEscaner = "PR|"
                    'vBuscarGDocumental = "PP"
                    'AbreForm(New frmGedocumental, True)

                    'frmGedocumental.Dispose()
                    'vTraspasaEscaner = ""
                    'vBuscarGDocumental = ""
                    '---- #viejo# ------------------------------------------

                    Cursor = Cursors.Default
                    aAlf(0).Focus()

                Case 4 'GUARDAR                                                           
                    If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                    sbGrabar()
                    Exit Select

                Case 5 'BORRAR                
                    sbBorrar()
                    Exit Select

                Case 6 'PRIMERO                
                    sbPrimero()
                    Exit Select

                Case 7 'ANTERIOR                
                    sbAnterior()
                    Exit Select

                Case 8 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select

                Case 9 'ULTIMO                
                    sbUltimo()
                    Exit Select

                Case 10 'SALIR                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Check"

    Private Sub Me_aChk_SicoCheck_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        vIndice = aChk.Index(sender)
        If fnCamposObligatoriosOK(Me, aChk(vIndice).hWnd, aChk(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Combos"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)
        If fnCamposObligatoriosOK(Me, aCbo(vIndice).hWnd, aCbo(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Fec"

    Private Sub me_aFec_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnGotFocus
        vIndice = aFec.Index(sender)
        aFec(vIndice).SelectionLenght_Texto = 0

    End Sub

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)

        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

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


            lsTablas(iCPPro).DesBloquearRegistro()
            lsTablas(iNDocE).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
            vValorEnvio.Dispose()
            vValorPortes.Dispose()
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
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario
            '-----------------------------------------------------------

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            '---- Cargar combo "Medio Envio" --------------------------------------            
            aCbo(0).Items.Add("Email") : vValorEnvio.Items.Add("E")
            aCbo(0).Items.Add("Teléfono") : vValorEnvio.Items.Add("T")
            aCbo(0).Items.Add("Fax") : vValorEnvio.Items.Add("F")
            aCbo(0).Items.Add("Correo") : vValorEnvio.Items.Add("C")
            aCbo(0).Items.Add("En Persona") : vValorEnvio.Items.Add("P")
            '--------------------------------------------------------------------

            '---- Cargar combo "Portes" --------------------------------------            
            aCbo(1).Items.Add("Debidos") : vValorPortes.Items.Add("D")
            aCbo(1).Items.Add("Pagados") : vValorPortes.Items.Add("P")
            aCbo(1).Items.Add("Cargo Factura") : vValorPortes.Items.Add("C")
            '--------------------------------------------------------------------

            aAlf(8).Text = vAnoCurso

            sbPoneBlancos(True) 'se pone aquí (aparte del GotFocus del Alf(0)) para que no se vea como se borran los 0 de los Num. Porque la función "Limpia_Campos_Arrays(bPrimero)" inicializa los Num=0            

            If fnAbrirTablas() = False Then vSalir = True

            sbCarga_Centros_Reparaciones(Centro)
            If Centro.Items.Count > 0 Then Centro.SelectedIndex = 0


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Try
            sbConfiguraTitulosGrid()

            aNum(1).NumDecimales = vDecimales.Unidades 'stock actual
            aNum(2).NumDecimales = vDecimales.Unidades 'pendiente recibir
            aNum(4).NumDecimales = vDecimales.Unidades 'stock virtual
            aNum(7).NumDecimales = vDecimales.Unidades 'punto pedido
            aNum(10).NumDecimales = vDecimales.Unidades 'unidades recibidas

            aNum(3).NumDecimales = vDecimales.Costo  'Costo Volumen
            aNum(5).NumDecimales = vDecimales.Costo  'p.m.costo
            aNum(6).NumDecimales = vDecimales.Costo  'ultimo costo

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False
        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)
        aAlfG(vIndice).SelectionLenght_Texto = 0
        Select Case vIndice
            Case 0
                aAlfG(vIdxDes).Texto_Enabled = True
                If sv.Maximum = sv.Value Then
                    sbLimpiarArticulo(True)
                End If
        End Select

    End Sub


    Private Sub aAlfG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        Try

            vIndice = aAlfG.Index(sender)

            If fnComprobarDatosAlf(Me, aAlfG(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case vIdxRef  'referencia      
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(vIdxDes).hWnd Then Exit Sub
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Focus() : Exit Sub

                    If aAlfG(vIndice).Text.ToUpper = "NR" Or aAlfG(vIndice).Text.ToUpper = "NRSC" Or aAlfG(vIndice).Text = "." Then
                        aAlfG(vIdxDes).Texto_Enabled = True
                        aAlfG(vIdxDes).Focus()
                        Exit Sub
                        '--------------------------------------------------------------------------------------------------
                    Else 'LEER ARTICULO
                        sbLeerArticulo()
                        If IsNothing(vRegArt) = False Then
                            If vRegArt("ModDescripcion") = "S" Then
                                aAlfG(vIdxDes).Texto_Enabled = True
                                aAlfG(vIdxDes).Focus()
                            Else
                                aAlfG(vIdxDes).Texto_Enabled = False
                                aNumG(vIdxCan).Focus()
                            End If
                        Else
                            aAlfG(vIndice).Focus() : Exit Sub
                        End If
                    End If
                Case 1
                    If aAlfG(vIndice).FocoSiguiente = aNumG(vIdxCan).hWnd Then
                        If aAlfG(vIdxRef).Text = "." Then
                            FocoG_Enter(sender, e)
                            Exit Sub
                        End If
                    End If

                Case 2
                    '========================================================================================
                    ' Leo el Vendedor
                    '========================================================================================
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(vIndice + 1).hWnd Then Exit Sub
                        If aAlfG(2).Text = "" Then aAlfG(2).Focus() : Exit Sub
                        aAlfG(2).Text = aAlfG(2).Text.PadLeft(2, "0")
                        Desven.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlfG(2).Text & "'")
                        If lsTablas(iVen).Status = 4 Then
                            Desven.Text = ""
                            aAlfG(2).Focus() : Exit Sub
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
            If vIndice = vIdxRef Then
                Select Case e.KeyCode

                    Case Keys.Up
                        If vIndice = 0 Then
                            If sv.Value = 1 Then aCbo(1).Focus()
                            Exit Sub
                        End If


                    Case 33 'RePag
                        CGrid.LineaAtras()

                    Case 34 'AvPág
                        CGrid.LineaAlante()

                    Case 35 'Fin
                        sv.Value = sv.Maximum

                    Case 36 'Inicio
                        sv.Value = 1

                    Case 45 'Insert
                        If vIndice = CGrid.PrimerText Then CGrid.BotonInsertarLinea(0) : vLineaInsertada = True

                    Case 123
                        e.Handled = True
                        If vIndice = 0 Then aAlf(7).Focus() : Exit Sub

                End Select
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

                Case 4 ' Busca pedido minimo
                    If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
                    If aAlf(1).Text = "" Then aAlf(1).Focus() : Exit Sub
                    If aAlf(3).Text = "" Then aAlf(3).Focus() : Exit Sub
                    If sv.Value = 1 Then
                        If pnSituacion.Tag = "" Or pnSituacion.Tag = "0" Then
                            If vNumInterno = "" Then vNumInterno = "_" & Strings.Right(Now.ToString("HHmmssf"), 5)
                            vClavePasa = aAlf(3).Text & "-" & pnDesProveedor.Text & "|" & aAlf(8).Text & "|" & aAlf(0).Text & "|" & vNumInterno & "|" & aAlf(3).Text & "|" & aAlf(4).Text & "|"
                            AbreForm(New frmMinimopedidos, True)
                            frmMinimopedidos.Dispose()
                            vClavePasa = ""
                            sbLeer_Lineas_Pedido_Minimo()
                        End If
                    End If
                    aAlfG(0).Focus() : Exit Sub


                Case 5 'Sup
                    '===========================================================================================================
                    'COMPROBAR SITUACION
                    '===========================================================================================================
                    Select Case pnSituacion.Tag
                        Case "1" 'RECIBIDO
                            MsgBox("No se puede modificar un pedido 'RECIBIDO'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub

                        Case "2" 'ANULADO
                            MsgBox("No se puede modificar un pedido 'ANULADO'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                    End Select
                    '===========================================================================================================

                    '===========================================================================================================
                    'COMPROBAR SITUACION DE LA LINEA
                    '===========================================================================================================
                    Select Case CGrid.Text(sv.Value, vCSit).ToString
                        Case "1" 'RECIBIDA
                            MsgBox("No se puede anular una línea 'RECIBIDA'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub

                        Case "2" 'ANULADO
                            MsgBox("La línea ya está 'ANULADA'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                    End Select
                    '===========================================================================================================

                    If fnMira_Acceso(eTipoAcceso.Borrado, 3, 1) = False Then
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    If CGrid.Value(sv.Value, vCURec) > 0 Then 'comprobar si tiene cantidad recibida
                        If MsgBox("La línea seleccionada tiene cantidad recibida." & vbCrLf & "¿Desea anular la línea?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                            If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET Situacion='2' WHERE Id=" & SDbl(CGrid.Text(sv.Value, vCId))) = True Then
                                sbGrabarAccionUsuario(Name, "Línea de " & lsTablas(iDPPro).Tabla & " anulada.", vCodOper, "[NumPedido=" & aAlf(0).Text & "/" & aAlf(1).Text & "][Ref=" & CGrid.Text(sv.Value, vCRef) & "]")
                                CGrid.Text(sv.Value, vCSit) = "2"
                                Rango = Grid.GetCellRange(sv.Value, 0)
                                Rango.Style = StyloRojo

                                '---- actualizar ls situación de Cabecera -----------------
                                pnSituacion.Tag = fnSituacionPedido()
                                If pnSituacion.Tag = "0" Then pnSituacion.Text = "EN PREPARACION" : pnFechaSit.Text = ""
                                If pnSituacion.Tag = "1" Then pnSituacion.Text = "RECIBIDO" : pnFechaSit.Text = pnFecUltRec.Text
                                If pnSituacion.Tag = "2" Then pnSituacion.Text = "ANULADO" : pnFechaSit.Text = Now.Date.ToString
                                If pnSituacion.Tag = "3" Then pnSituacion.Text = "EN CURSO" : pnFechaSit.Text = Now.Date.ToString

                                If lsTablas(iCPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Situacion='" & pnSituacion.Tag & "',FechaSituacion=" & fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                                    MsgBox("Error al actualizar la Situación en cabecera del Pedido." & vbCrLf & lsTablas(iCPPro).ErrorDesc, MsgBoxStyle.Critical)
                                    sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                End If
                                '----------------------------------------------------------
                            Else
                                MsgBox("Error al actualizar la Situación de la línea del pedido." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
                                sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][id=" & CGrid.Text(sv.Value, vCId) & "]", False)
                            End If
                        End If
                    Else 'eliminar línea
                        If lsTablas(iDPPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPPro).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(sv.Value, vCId))) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDPPro).Tabla & " eliminado.", vCodOper, "[NumPedido=" & aAlf(0).Text & "/" & aAlf(1).Text & "][Ref=" & aAlfG(vIdxRef).Text & "]")
                            CGrid.BotonSuprimirLinea()
                            sbCalcularTotalDocumento()
                            fnGrabarCabecera(False)
                            '---- actualizar ls situación de Cabecera -----------------
                            pnSituacion.Tag = fnSituacionPedido()
                            If pnSituacion.Tag = "0" Then pnSituacion.Text = "EN PREPARACION" : pnFechaSit.Text = ""
                            If pnSituacion.Tag = "1" Then pnSituacion.Text = "RECIBIDO" : pnFechaSit.Text = pnFecUltRec.Text
                            If pnSituacion.Tag = "2" Then pnSituacion.Text = "ANULADO" : pnFechaSit.Text = Now.Date.ToString
                            If pnSituacion.Tag = "3" Then pnSituacion.Text = "EN CURSO" : pnFechaSit.Text = Now.Date.ToString

                            If lsTablas(iCPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Situacion='" & pnSituacion.Tag & "',FechaSituacion=" & fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                                MsgBox("Error al actualizar la Situación en cabecera del Pedido." & vbCrLf & lsTablas(iCPPro).ErrorDesc, MsgBoxStyle.Critical)
                                sbERRORES(lsTablas(iCPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            End If
                            '----------------------------------------------------------
                        Else
                            MsgBox("Error al eliminar la línea." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
                            sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][id=" & CGrid.Text(sv.Value, vCId) & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        End If
                        ' Miro si tiene asignadas lineas de destino pedidos
                        If lsTablas(iDestinoPedidos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDestinoPedidos).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and Año='" & aAlf(8).Text & "' and Linea_pedido='" & sv.Value & "'") = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDestinoPedidos).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "]")
                        End If

                    End If

                    sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))

                Case 6 'Totalizar
                    aAlf(7).Focus()
                    Exit Sub
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aFecG_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        vIndice = aFecG.Index(sender)

        If IsDate(aFecG(0).Text) = False And IsDate(aFec(1).Text) = True Then aFecG(0).Text = aFec(1).Text
        aFecG(vIndice).SelectionLenght_Texto = 0
        sbCalcularTotalLinea()

    End Sub

    Private Sub aFecG_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aFecG.Index(sender)
        If fnCamposObligatoriosOK(Me, aFecG(vIndice).hWnd, aFecG(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub aNumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumG.Index(sender)

        Select Case e.KeyCode
            Case Keys.Up
                If vIndice = vIdxCan Then
                    If aAlfG(vIdxDes).Texto_Enabled = True Then 'Descripción modificable
                        aAlfG(vIdxDes).Focus()
                    Else
                        aAlfG(vIdxRef).Focus()
                    End If
                End If
        End Select

    End Sub

    Private Sub aNumG_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)
        aNumG(vIndice).SelectionLenght_Texto = 0

        Select Case vIndice
            Case vIdxCan
                '---- Comprobar si es comentario ------------------------------------------------------------
                If aNumG(vIndice).FocoAnterior = aAlfG(vIdxDes).hWnd And aAlfG(vIdxRef).Text = "." Then
                    FocoG_Enter(sender, e)
                    Exit Sub
                End If
                '--------------------------------------------------------------------------------------------

            Case vIdxDt2, vIdxDt3, vIdxDt4
                If aNumG(vIndice - 1).Value = 0 And aNumG(vIndice).FocoAnterior = aNumG(vIndice - 1).hWnd Then
                    aFecG(vIdxFEnt).Focus()
                    Exit Sub
                End If
        End Select

    End Sub

    Private Sub aNumG_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)


    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter


        If fnMira_Acceso(eTipoAcceso.Modificacion, 3, 1) = False Then
            aAlfG(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR SITUACION DEL PEDIDO
        '=========================================================================================
        If IsNumeric(aAlf(0).Tag) = True Then 'comprobar si esta grabado
            Select Case pnSituacion.Tag
                Case "1" 'RECIBIDO
                    MsgBox("No se puede modificar un pedido 'RECIBIDO'.", MsgBoxStyle.Information)
                    aAlfG(0).Focus()
                    Exit Sub

                Case "2" 'ANULADO
                    MsgBox("No se puede modificar un pedido 'ANULADO'.", MsgBoxStyle.Information)
                    aAlfG(0).Focus()
                    Exit Sub

                    '---- D2-152 ------------------------
                    'Case "3" 'En Curos
                    '    MsgBox("No se puede modificar un pedido 'EN CURSO'.", MsgBoxStyle.Information)
                    '    aAlfG(0).Focus()
                    '    Exit Sub
                    '------------------------------------
            End Select
        End If
        '=========================================================================================

        '=========================================================================================
        'COMPROBAR SITUACION DE LA LINEA
        '=========================================================================================
        If CGrid.Text(sv.Value, vCSit) = "1" Then 'RECIBIDA
            MsgBox("No se puede modificar una línea 'RECIBIDA'.", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If

        If CGrid.Text(sv.Value, vCSit) = "2" Then 'ANULADA
            MsgBox("No se puede modificar una línea 'ANULADA'.", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If

        If CGrid.Value(sv.Value, vCURec) > 0 Then 'Cantidad recibida
            MsgBox("No se puede modificar una línea con Cantidad Recibida.", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If
        '=========================================================================================


        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If fnCamposObligatoriosOK(Me) = False Then Exit Sub

        '---- Datos obligatorios de la Grid -----------------------------
        If aAlfG(vIdxRef).Text = "" Then 'referencia
            MsgBox("Introducir artículo.", MsgBoxStyle.Exclamation)
            aAlfG(vIdxRef).Focus()
            Exit Sub
        End If
        '----------------------------------------------------------------
        '=========================================================================================

        Try

            CGrid.Text(sv.Value, vCSit) = "0" 'PENDIENTE DE RECIBIR            
            CGrid.Text(sv.Value, vCMDes) = fnGrabarCheck(aAlfG(vIdxDes).Texto_Enabled)
            CGrid.Text(sv.Value, vCRPro) = DesrefPro.Text
            CGrid.Text(sv.Value, vCNven) = Desven.Text

            CGrid.BotonGrabarLinea()
            fnGrabarLinea()
            sbCalcularTotalDocumento()
            fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera

            DesrefPro.Text = "" : Desven.Text = ""

            ' Compruebo si tiene que saltar la pantalla de destini pedidos
            If CGrid.Text(sv.Value - 1, vCOfe) = "S" Then
                vNumeroPedido = aAlf(8).Text & "|" & aAlf(0).Text & "|" & aAlf(1).Text & "|" & sv.Value - 1 & "|" & CGrid.Value(sv.Value - 1, vCCan) & "|" & CGrid.Text(sv.Value - 1, vCRef)
                AbreForm(New frmDestinoPedidos, True)
                frmDestinoPedidos.Dispose()
            End If

            aAlfG(vIdxRef).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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

    Private Sub Grid_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Grid.MouseMove

        If Grid.MouseCol = 0 Then
            Select Case Grid.get_TextMatrix(Grid.MouseRow, vCSit).ToString
                Case "1" 'Línea recibida                    
                    ToolTip1.Show("  Línea Recibida ", Grid)

                Case "2" 'Línea anulada                    
                    ToolTip1.Show("  Línea Anulada ", Grid)
            End Select
        Else
            ToolTip1.Hide(Grid)
        End If

    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged

        Try

            CGrid.MueveScroll()
            If vCargandoGrid = True Then Exit Sub
            sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Multilinea"

    Private Sub Me_aMul_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aMul_SicoText_OnClick

        vIndice = aMul.Index(sender)
        If fnCamposObligatoriosOK(Me, aMul(vIndice).hWnd, aMul(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Num"

    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnClick

        vIndice = aNum.Index(sender)
        If fnCamposObligatoriosOK(Me, aNum(vIndice).hWnd, aNum(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "pnSituacion"

    Private Sub pnSituacion_TextChanged(sender As Object, e As System.EventArgs) Handles pnSituacion.TextChanged

        Select Case pnSituacion.Tag
            Case "", "0"
                pnSituacion.ForeColor = Color.Black
                pnFechaSit.Visible = False

            Case "1"
                pnSituacion.ForeColor = Color.Green
                pnFechaSit.Visible = True


            Case "2"
                pnSituacion.ForeColor = Color.FromArgb(192, 0, 0)
                pnFechaSit.Visible = True
            Case "3"
                pnFechaSit.Visible = True
        End Select

    End Sub

#End Region

    '=======================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStkPR, iDPPro, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxPedDet, iDPPro, Me.Name) = False Then Exit Function

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'DEVUELVE 'False' si dió algún error al grabar la Cabecera
    Private Function fnGrabarCabecera(pActualizarNumerador) As Boolean
        Dim vActualizarProveedor As Boolean = False

        fnGrabarCabecera = False

        Try

            '==============================================================================================================
            'GRABAR CABECERA
            '==============================================================================================================
            If pActualizarNumerador = True Then 'indica que se graba el documento '#paco#
                If IsNumeric(vNumInterno) = False Then sbActualizarNumerador() 'si el Interno es numerico ya tiene el numerador definitivo                
            Else
                If vNumInterno = "" Then vNumInterno = "_" & Strings.Right(Now.ToString("HHmmssf"), 5)
            End If

            If SDbl(aAlf(0).Tag) = 0 Then
                If lsTablas(iCPPro).GetEqual("Numero='" & vNumInterno & "'") = True Then
                    aAlf(0).Tag = lsTablas(iCPPro).Fila("Id").ToString
                    lsTablas(iCPPro).GetDirect(SDbl(aAlf(0).Tag))
                    If lsTablas(iCPPro).Fila("Proveedor") <> aAlf(3).Text Then vActualizarProveedor = True
                Else
                    pnSituacion.Tag = "0"
                    lsTablas(iCPPro).AddNew()
                End If
            Else
                lsTablas(iCPPro).GetDirect(SDbl(aAlf(0).Tag))
                If lsTablas(iCPPro).Fila("Proveedor") <> aAlf(3).Text Then vActualizarProveedor = True
            End If



            lsTablas(iCPPro).Fila("Serie") = aAlf(0).Text
            lsTablas(iCPPro).Fila("Numero") = vNumInterno
            lsTablas(iCPPro).Fila("Año") = aAlf(8).Text
            lsTablas(iCPPro).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iCPPro).Fila("Situacion") = pnSituacion.Tag '0=En Preparación / 1=Recibido / 2=Anulado / 3-En Curso
            lsTablas(iCPPro).Fila("FechaSituacion") = fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar)
            lsTablas(iCPPro).Fila("Proveedor") = aAlf(3).Text
            lsTablas(iCPPro).Fila("TramitadoPor") = aAlf(4).Text
            lsTablas(iCPPro).Fila("MedioEnvio") = vValorEnvio.Items(aCbo(0).SelectedIndex)
            lsTablas(iCPPro).Fila("FormaPago") = aAlf(2).Text
            lsTablas(iCPPro).Fila("AgenciaTransporte") = aAlf(5).Text
            lsTablas(iCPPro).Fila("Urgente") = fnGrabarCheck(aChk(0).Checked)
            lsTablas(iCPPro).Fila("FechaEntrega") = fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            lsTablas(iCPPro).Fila("LugarEntrega") = aAlf(6).Text
            lsTablas(iCPPro).Fila("DirEntrega") = fnLeft(vDatosEntrega(1), 50)
            lsTablas(iCPPro).Fila("CPEntrega") = fnLeft(vDatosEntrega(2), 7)
            lsTablas(iCPPro).Fila("PobEntrega") = fnLeft(vDatosEntrega(3), 50)
            lsTablas(iCPPro).Fila("ProvEntrega") = fnLeft(vDatosEntrega(4), 40)
            lsTablas(iCPPro).Fila("TipoPortes") = vValorPortes.Items(aCbo(1).SelectedIndex)
            lsTablas(iCPPro).Fila("AtencionDe") = aAlf(7).Text
            lsTablas(iCPPro).Fila("Observaciones") = aMul(0).Text
            lsTablas(iCPPro).Fila("Centro") = Centro.Text
            lsTablas(iCPPro).Fila("Total") = aNum(8).Value
            If SDbl(aAlf(0).Tag) = 0 Then
                lsTablas(iCPPro).Fila("Fecha1Recep") = 0
                lsTablas(iCPPro).Fila("FechaUltRecep") = 0
                lsTablas(iCPPro).Fila("ObservaSituacion") = ""
                aAlf(0).Tag = lsTablas(iCPPro).Insert(True)
            Else
                lsTablas(iCPPro).Update()
            End If

            If lsTablas(iCPPro).Status <> 0 Then
                sbERRORES(lsTablas(iCPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Function
            Else

                fnGrabarCabecera = True
                If pActualizarNumerador = False Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPPro).Tabla & " grabado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "][Alf(0).tag=" & aAlf(0).Tag & "][Prove.=" & aAlf(3).Text & "]")
                Else
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPPro).Tabla & " grabado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Año=" & aAlf(8).Text & "][Alf(0).tag=" & aAlf(0).Tag & "][Prove.=" & aAlf(3).Text & "]")
                End If

                fnGrabarCabecera = True

                '---- Comprobar si se modifico el proveedor de cabecera, para actualizar las lineas -------------
                If vActualizarProveedor = True Then
                    sbActualizarRefProveedor()
                    sbActualizarProveedorDetalle()
                End If
                '------------------------------------------------------------------------------------------------

            End If

            If pActualizarNumerador = True And IsNumeric(vNumInterno) = False Then sbActualizarNumeradorInterno()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'Grabar línea
    Sub fnGrabarLinea()
        Dim vReordena As Boolean = False
        Dim vExisteLinea As Boolean = False
        Dim vFinReordena As Integer

        Try

            '---------------------------------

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

            If vNumInterno = "" Then vNumInterno = "_" & Strings.Right(Now.ToString("HHmmssf"), 5)

            vExisteLinea = lsTablas(iDPPro).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' And año='" & aAlf(8).Text & "' AND Linea=" & vNLinea)

            If vExisteLinea And vReordena Then 'REORDENAR LINEAS
                vFinReordena = Int(vNLinea / 100 + 1) * 100
                If lsTablas(iAuxPedDet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iAuxPedDet).Tabla_Parseada & " SET Linea=Linea+1 WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' And Año='" & aAlf(8).Text & "' AND Linea>=" & vNLinea & " AND Linea<" & vFinReordena) = False Then
                    MsgBox("Error al insertar línea: " & lsTablas(iAuxPedDet).ErrorMsg, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(iAuxPedDet), Name, "[Tabla=" & lsTablas(iAuxPedDet).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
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
                lsTablas(iDPPro).AddNew()
            Else
                lsTablas(iDPPro).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "' AND Linea=" & vNLinea)
            End If
            lsTablas(iDPPro).Fila("Serie") = aAlf(0).Text
            lsTablas(iDPPro).Fila("Numero") = vNumInterno
            lsTablas(iDPPro).Fila("Año") = aAlf(8).Text
            lsTablas(iDPPro).Fila("Linea") = vNLinea
            lsTablas(iDPPro).Fila("Referencia") = CGrid.Text(sv.Value - 1, vCRef)
            lsTablas(iDPPro).Fila("Descripcion") = CGrid.Text(sv.Value - 1, vCDes)
            lsTablas(iDPPro).Fila("Unidades") = CGrid.Value(sv.Value - 1, vCCan)
            lsTablas(iDPPro).Fila("Precio") = CGrid.Value(sv.Value - 1, vCPre)
            lsTablas(iDPPro).Fila("Dto1") = CGrid.Value(sv.Value - 1, vCDt1)
            lsTablas(iDPPro).Fila("Dto2") = CGrid.Value(sv.Value - 1, vCDt2)
            lsTablas(iDPPro).Fila("Dto3") = CGrid.Value(sv.Value - 1, vCDt3)
            lsTablas(iDPPro).Fila("Dto4") = CGrid.Value(sv.Value - 1, vCDt4)
            lsTablas(iDPPro).Fila("NetoUnitario") = CGrid.Value(sv.Value - 1, vCNetU)
            lsTablas(iDPPro).Fila("TotalLinea") = CGrid.Value(sv.Value - 1, vCTLin)
            lsTablas(iDPPro).Fila("FechaEntrega") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCFEnt), SentidoFecha.F_Grabar)
            lsTablas(iDPPro).Fila("UniRecep") = CGrid.Value(sv.Value - 1, vCURec)
            lsTablas(iDPPro).Fila("Fecha1Recep") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCF1Rec), SentidoFecha.F_Grabar)
            lsTablas(iDPPro).Fila("FechaUltRecep") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCFURec), SentidoFecha.F_Grabar)
            lsTablas(iDPPro).Fila("Proveedor") = aAlf(3).Text
            lsTablas(iDPPro).Fila("RefProveedor") = CGrid.Text(sv.Value - 1, vCRPro)
            lsTablas(iDPPro).Fila("Vendedor") = CGrid.Text(sv.Value - 1, vCVen)
            lsTablas(iDPPro).Fila("Oferta") = CGrid.Text(sv.Value - 1, vCOfe)

            If vExisteLinea = False Then
                lsTablas(iDPPro).Fila("Situacion") = "0" 'PENDIENTE DE RECIBIR     'D2-242        
                vPosition = lsTablas(iDPPro).Insert(True)
                Grid.set_TextMatrix(sv.Value - 1, vCId, vPosition)
            Else
                lsTablas(iDPPro).Update()
            End If

            If lsTablas(iDPPro).Status <> 0 Then
                vNLinea = 0
                sbERRORES(lsTablas(iDPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

            Grid.set_TextMatrix(sv.Value - 1, vCNLin, vNLinea) 'Nº orden linea

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'DEVUELVE LA REFERENCIA DEL PROVEEDOR
    '(Si comprueba si el proveedor de la ficha del articulo coincide con el proveedor introducido y si tiene Referencia, sino se busca en la Plantilla de Compras)
    Private Function fnRefProveedor(pReferencia As String) As String

        fnRefProveedor = ""

        Try
            '========================================================================================================
            'Buscar en ficha del articulo
            '========================================================================================================
            vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & pReferencia & "' AND Proveedor='" & aAlf(3).Text & "'")
            If IsNothing(vRegArt) = False Then
                If vRegArt("RefProveedor") <> "" Then
                    fnRefProveedor = vRegArt("RefProveedor")
                    Exit Function
                End If
            End If
            '========================================================================================================

            '========================================================================================================
            'Buscar en Plantilla de Compras
            '========================================================================================================
            vReg = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "referencia='" & pReferencia & "' AND Proveedor='" & aAlf(3).Text & "'")
            If IsNothing(vReg) = False Then
                If vReg("RefProveedor") <> "" Then
                    fnRefProveedor = vReg("RefProveedor")
                    Exit Function
                End If
            End If
            '========================================================================================================
        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Function


    'COMPRUEBA LA SITUACION DE LAS LINEAS DEL PEDIDO Y DEVUELVE LA SITUACION PARA ACTUALIZAR EN CABECERA
    '(0=PENDIENTE / 1=RECIBIDO / 2=ANULADO)
    Private Function fnSituacionPedido() As String

        fnSituacionPedido = 0
        If pnSituacion.Tag = "3" Then
            fnSituacionPedido = 3
        End If

        If sv.Maximum = 1 Then Exit Function

        Try

            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA PENDIENTE
            '=================================================================================
            If lsTablas(iDPPro).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "' and (situacion='0' or situacion='3')") = True Then 'D1-248
                Exit Function
            End If
            '=================================================================================

            '=================================================================================
            'COMPROBAR SI HAY ALGUNA LINEA RECIBIDA
            '=================================================================================
            If lsTablas(iDPPro).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "' and situacion='1'") = True Then
                fnSituacionPedido = 1
                Exit Function
            End If
            '=================================================================================

            fnSituacionPedido = 2 'ANULADO

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbActualizarNumerador()

        Try
            If vNumerador = aAlf(1).Text Then 'si el usuario pone un numerador inferior al propuesto, no se actualiza el numerador

                '---- ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO ---------------
                Do Until fnControlBloqueos(iNDocE, pnSerie.Tag) = False
                    'bloqueo
                Loop

                If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                    vNumerador = (lsTablas(iNDocE).Fila("UltNumPPro") + 1).ToString.PadLeft(6, "0")
                    If aAlf(1).Text >= vNumerador Then 'si el numerador introducido por el usuario es mayor que el que toca, se pone actualiza el numerador con el introducido por el usuario
                        vNumerador = aAlf(1).Text
                    End If

                    '---- Comprobar si existe documento con el nuevo numerador --------------------
                    Do Until IsNothing(lsTablas(iCPPro).LeerRegistro_GetRow(lsTablas(iCPPro).Tabla_Parseada, "Serie='" & aAlf(0).Text & "' AND Numero='" & vNumerador & "' AND Año='" & aAlf(8).Text & "'"))
                        vNumerador = vNumerador + 1
                    Loop
                    '------------------------------------------------------------------------------

                    lsTablas(iNDocE).Fila("UltNumPPro") = vNumerador
                    lsTablas(iNDocE).Update()
                    If lsTablas(iNDocE).Status <> 0 Then
                        sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Else
                        aAlf(1).Text = vNumerador
                    End If
                Else
                    If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                        sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    'ACTUALIZAR EL PROVEEDOR EN LAS LINEAS DEL DETALLE
    Private Sub sbActualizarProveedorDetalle()

        Try
            If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET Proveedor='" & aAlf(3).Text & "' WHERE serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "'") = False Then
                MsgBox("Error al actualizar el Proveedor en detalle del pedido." & vbCrLf & lsTablas(iDPPro).ErrorMsg, MsgBoxStyle.Critical)
                sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'ACTUALIZAR LAS REFERENCIAS DEL PROVEEDOR DE LAS LINEAS DEL PEDIDO
    Private Sub sbActualizarRefProveedor()
        Dim vRef As String
        Dim vNuevaRefPro As String

        Try

            For i As Integer = 1 To sv.Maximum - 1
                vRef = Grid.get_TextMatrix(i, vCRef).ToUpper
                If vRef <> "NR" And vRef <> "." Then
                    vNuevaRefPro = fnRefProveedor(vRef)
                    If Grid.get_TextMatrix(i, vCRPro).ToUpper <> vNuevaRefPro.ToUpper Then
                        If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET RefProveedor='" & vNuevaRefPro & "' WHERE Id=" & Grid.get_TextMatrix(i, vCId)) = False Then
                            MsgBox("Error al actualizar la línea nº" & i & " del pedido." & vbCrLf & lsTablas(iDPPro).ErrorMsg, MsgBoxStyle.Critical)
                            sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][id=" & Grid.get_TextMatrix(i, vCId) & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        End If
                    End If
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbAnterior()

        Try
            If lsTablas(iCPPro).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then
                MsgBox("El documento no esta grabado.", MsgBoxStyle.Exclamation)
                aFec(0).Focus()
                Exit Sub
            End If


            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iCPPro).MoveLast()
            Else
                lsTablas(iCPPro).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCPPro).MovePrevious()
            End If

            If lsTablas(iCPPro).Status <> 0 And lsTablas(iCPPro).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar()

        Try

            If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() : Exit Sub

            '=========================================================================================
            'COMPROBAR SITUACION DEL PEDIDO
            '=========================================================================================
            Select Case pnSituacion.Tag
                Case "1" 'RECIBIDO
                    MsgBox("No se puede eliminar un pedido 'RECIBIDO'.", MsgBoxStyle.Information)
                    aAlf(3).Focus()
                    Exit Sub

                Case "2" 'ANULADO
                    MsgBox("No se puede eliminar un pedido 'ANULADO'.", MsgBoxStyle.Information)
                    aAlf(3).Focus()
                    Exit Sub
            End Select
            '=========================================================================================

            If fnMira_Acceso(eTipoAcceso.Borrado, 3, 1) = False Then
                aAlf(3).Focus()
                Exit Sub
            End If

            '=========================================================================================
            'COMPROBAR SI HAY CANTIDAD RECIBIDA
            '(Si hay cantidad recibida: ANULAR pedido)
            '(Si no hay cantidad recibida: ELIMINAR pedido)
            '=========================================================================================
            Dim vCampo As String = "UniRecep"
            fnAbreTablaAux(iAux1, iDPPro, Me.Name) 'Auxiliar para leer lineas
            Dim vSQLReader As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT sum(" & vCampo & ") FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "'")

            Try
                If IsNothing(vSQLReader) = False Then
                    If vSQLReader.Read = True Then
                        If IsDBNull(vSQLReader(0)) = False Then
                            If vSQLReader(0) > 0 Then 'tiene cantidad recibida                                
                                If MsgBox("El Pedido tiene cantidad recibida." & vbCrLf & "¿Anular el Pedido?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                                    If IsNothing(vSQLReader) = False Then
                                        If vSQLReader.IsClosed = False Then vSQLReader.Close()
                                        vSQLReader = Nothing
                                    End If

                                    aAlf(3).Focus()
                                    Exit Sub
                                End If

                                '---- Anular las líneas de pedido pendientes y poner situación del pedido = ANULADO -----------
                                If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET Situacion='2' WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "' AND Situacion='0'") = True Then
                                    '---- actualizar ls situación de Cabecera -----------------
                                    pnSituacion.Tag = "2" 'ANULADO
                                    pnSituacion.Text = "ANULADO"
                                    pnFechaSit.Text = Now.Date
                                    If lsTablas(iCPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Situacion='" & pnSituacion.Tag & "',FechaSituacion=" & fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = True Then
                                        '---- Marcar de Rojo las líneas pendientes ---------
                                        For i As Integer = 1 To sv.Maximum - 1
                                            If Grid.get_TextMatrix(i, vCSit) = "0" Then
                                                Grid.set_TextMatrix(i, vCSit, "2")
                                                Rango = Grid.GetCellRange(i, 0)
                                                Rango.Style = StyloRojo
                                            End If
                                        Next
                                        '---------------------------------------------------
                                        sbGrabarAccionUsuario(Name, "Pedido anulado.", vCodOper, "[NumPedido=" & aAlf(0).Text & "/" & aAlf(1).Text & "]")
                                    Else
                                        pnSituacion.Tag = "2" 'ANULADO
                                        pnSituacion.Text = "EN CURSO"
                                        pnFechaSit.Text = ""
                                        MsgBox("Error al actualizar la Situación en cabecera del Pedido." & vbCrLf & lsTablas(iCPPro).ErrorDesc, MsgBoxStyle.Critical)
                                        sbERRORES(lsTablas(iCPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                    End If
                                    '----------------------------------------------------------                                    
                                Else
                                    MsgBox("Error al anular las líneas del Pedido." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
                                    sbERRORES(lsTablas(iDPPro), Name, "[NumPedido=" & aAlf(0).Text & "/" & aAlf(1).Text & "]", False)
                                End If
                                '----------------------------------------------------------------------------------------------
                                Exit Sub
                            End If
                        End If
                    End If
                End If

                If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                    If IsNothing(vSQLReader) = False Then
                        If vSQLReader.IsClosed = False Then vSQLReader.Close()
                        vSQLReader = Nothing
                    End If

                    aAlf(3).Focus()
                    Exit Sub
                End If

                '---- ELIMINAR Pedido ----------------------------------
                lsTablas(iCPPro).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCPPro).Delete()

                If lsTablas(iCPPro).Status <> 0 Then
                    sbERRORES(lsTablas(iCPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Else
                    'Eliminar líneas
                    If lsTablas(iDPPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPPro).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "'") = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPPro).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "]")
                    Else
                        MsgBox("Error al eliminar las líneas del pedido." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
                        sbERRORES(lsTablas(iDPPro), Name, "[Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "]", False)
                    End If
                End If

                ' Borro si tiene Asignacion para las ofertas
                If lsTablas(iDestinoPedidos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDestinoPedidos).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and Año='" & aAlf(8).Text & "'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDestinoPedidos).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "]")
                End If


                '-------------------------------------------------------

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            If IsNothing(vSQLReader) = False Then
                If vSQLReader.IsClosed = False Then vSQLReader.Close()
                vSQLReader = Nothing
            End If
            '=========================================================================================

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCalcularTotalLinea()
        Dim vImpDto As Double = 0
        Dim vImpNetoUni As Double = aNumG(vIdxPre).Value  'Importe Neto Unitario

        Try

            '---- APLICAR DESCUENTOS ------------------------------------------------------------------
            'Aplicar %Dto1
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(vIdxDt1).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto

            'Aplicar %Dto2
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(vIdxDt2).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto

            'Aplicar %Dto3
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(vIdxDt3).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto

            'Aplicar %Dto4
            vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(vIdxDt4).Value) / 100, vDecimales.Costo)
            vImpNetoUni = vImpNetoUni - vImpDto
            '-------------------------------------------------------------------------------------------

            aNumG(vIdxNetU).Value = vImpNetoUni

            aNumG(vIdxTLin).Value = fnCalculoDecimales(aNumG(vIdxCan).Value * aNumG(vIdxNetU).Value, vDecimales.TotLineaVenta)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCalcularTotalDocumento()
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iDPPro).SeleccionarSQLaDataReader("select SUM(TotalLinea) as Total FROM " & lsTablas(iDPPro).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "'")

        Try

            aNum(8).Value = 0

            If IsNothing(vSQL) = False Then
                If vSQL.Read = True Then
                    If IsDBNull(vSQL("Total")) = False Then
                        aNum(8).Value = vSQL("Total")
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(vSQL) = False Then
            If vSQL.IsClosed = False Then vSQL.Close()
            vSQL = Nothing
        End If

    End Sub

    Private Sub sbCargaDatosArticulo(pReferencia As String)

        Try

            If pReferencia.ToUpper = "NR" Or pReferencia = "." Or pReferencia = "" Then
                sbLimpiarArticulo(False)
            Else
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & pReferencia & "'")
                If IsNothing(vRegArt) = False Then
                    '---- Información del articulo --------------------------------                    
                    aNum(1).Value = fnDameStock(pReferencia) 'stock actual de todos los almacenes
                    aNum(2).Value = fnPendienteRecibir(pReferencia) 'Stock pendiente de recibir
                    aNum(3).Value = vRegArt("Costo_Volumen")  'Costo Volumen
                    aNum(4).Value = aNum(1).Value + aNum(2).Value   'stock virtual
                    aNum(5).Value = vRegArt("PMCosto")
                    aNum(6).Value = vRegArt("UltimoCosto")
                    aNum(7).Value = fnPuntoPedido(pReferencia) 'Punto Pedido                
                    '--------------------------------------------------------------
                Else
                    sbLimpiarArticulo(False)
                End If

                '---- Información de la línea -------------------------------------------------
                aNum(10).Value = CGrid.Value(sv.Value, vCURec)
                pnFec1RecLin.Text = CGrid.Text(sv.Value, vCF1Rec)
                pnFecUltRecLin.Text = CGrid.Text(sv.Value, vCFURec)
                Desven.Text = CGrid.Text(sv.Value, vCNven)
                If CGrid.Value(Grid.Row, vCId) <> 0 Then DesrefPro.Text = CGrid.Text(sv.Value, vCRPro)
                '------------------------------------------------------------------------------
            End If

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
            CGrid.CtrlFecha = aFecG

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0
            CGrid.PrimerFecha = 0

            Dim vNLineas As Integer = Int((pnMedio.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                     1          2         3       4       5       6       7      8         9      10     11     12   13   14         15          16           17            18         19     20     21           22 
            CGrid.Titulos = "Referencia|Descripción|Cantidad|Precio| %Dto. | %Dto. | %Dto. | %Dto. |Neto Uni.|Total|Entrega|Ven.|Ofe.|Situacion|Uni.Recibida|Fecha1Recep|FechaUltRecep|Ref.Proveedor|NLinea|Id|ModDescripcion|Vendedor"


            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                1 2 3 4 5 6 7 8 9 0 1
            CGrid.NumCar = vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "400912050505051212120201"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2                         3                                         4                             5 6 7 8                      9                                         10
            CGrid.Decimales = "0010" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & "02020202" & vDecimales.Costo.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0") & "000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                12345678901
            CGrid.Alinear = "0011111111222"
            CGrid.AlinearCab = "2222222222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789012
            CGrid.TipoCampo = "AANNNNNNNNFAA"


            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 22
            CGrid.ColInvisible = 9

            CGrid.Config_Grid()

            aNumG(vIdxNetU).Texto_Enabled = False
            aNumG(vIdxTLin).Texto_Enabled = False

            StyloGris = Grid.Styles.Add("Gris")
            StyloRojo = Grid.Styles.Add("Rojo")

            Desven.Left = BotoneraG.Left + BotoneraG.Width - Desven.Width - 40
            Pdesven.Left = Desven.Left - Pdesven.Width
            DesrefPro.Left = Pdesven.Left - DesrefPro.Width
            PDesrefPro.Left = DesrefPro.Left - PDesrefPro.Width

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbEnviarEmail(pValorado As Boolean)

        Try

            sbImprimirPedido(pValorado, True)

            With vRegInternet
                .Para = vRegPro("Email")
                .CC = vCorreo.DatosEnvioPedProveedores.CC
                .CCO = vCorreo.DatosEnvioPedProveedores.CCO
                .Asunto = vCorreo.DatosEnvioPedProveedores.Asunto

                If vCorreo.DatosEnvioPedProveedores.NumeroEnAsunto = True Then
                    .Asunto = .Asunto & aAlf(0).Text & "/" & aAlf(1).Text
                End If

                .Mensaje = vCorreo.DatosEnvioPedProveedores.Mensaje
                .Adjuntar = vNombreDoc & ".pdf"
            End With

            vIdxTablaBusca = iPro  'indice de tabla para la busqueda de destinatarios
            vEnvioEmail = "P"
            AbreForm(frmEnvioEmail, True, Me)
            frmEnvioEmail.Dispose()

            If vTraspasa = "OK" Then 'enviado correctamente
                vTraspasa = ""
                sbGrabarEnvioEmail("PP", aAlf(0).Text & "/" & aAlf(1).Text, aAlf(3).Text, vRegInternet.Para, vRegInternet.CC, vRegInternet.CCO)
            End If
            vEnvioEmail = ""


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()
        Dim vValorado As Boolean = False

        vGrabar = True

        Try

            '=========================================================================================
            'COMPROBAR SITUACION DEL PEDIDO
            '=========================================================================================
            If IsNumeric(aAlf(0).Tag) = True Then
                Select Case pnSituacion.Tag
                    Case "1" 'RECIBIDO
                        MsgBox("No se puede modificar un pedido 'RECIBIDO'.", MsgBoxStyle.Information)
                        vGrabar = False

                    Case "2" 'ANULADO
                        MsgBox("No se puede modificar un pedido 'ANULADO'.", MsgBoxStyle.Information)
                        vGrabar = False
                End Select
            End If
            '=========================================================================================

            If vGrabar = True Then
                If fnMira_Acceso(eTipoAcceso.Modificacion, 3, 1) = False Then
                    aAlf(3).Focus()
                    Exit Sub
                End If

                '=========================================================================================
                'COMPROBAR DEMO 
                '=========================================================================================
                If vNumeroLicencia = "DEMO" Then
                    If lsTablas(iCOfe).TotalRecords >= vRegistrosDEMO Then
                        MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                End If
                '=========================================================================================

                If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                '===========================================================================================================
                'COMPROBAR IMPORTE PEDIDO MINIMO
                '===========================================================================================================
                If aNum(9).Value > aNum(8).Value Then
                    If MsgBox("El Pedido no llega al importe mínimo." & vbCrLf & "¿Desea continuar?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlfG(0).Focus()
                        Exit Sub
                    End If
                End If
                '===========================================================================================================



                '===========================================================================================================
                'GRABAR CABECERA
                '===========================================================================================================
                fnGrabarCabecera(True)
                '===========================================================================================================



                '===========================================================================================================
                'GRABAR ARCHIVO DOCUMENTAL
                '===========================================================================================================
                '# viejo #####################################################################
                'If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                '    Dim vTiempoDoc As Single = 0

                '    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL, aNum(0).Value) = True Then

                '        'sbMostrarMensaje("Archivo Documental", "Generando Archivo Documental")'#borrar# - 22/08/2019
                '        sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo documental...", False, Color.Green)

                '        sbImprimirPedido(True, True)

                '        '---- Comprobar si ya esta generado el archivo -------------------------
                '        Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                '            Threading.Thread.Sleep(1000)
                '            vTiempoDoc = vTiempoDoc + 1
                '        Loop
                '        '-----------------------------------------------------------------------

                '        Try
                '            IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.PedidosProveedor & "\" & vNombreDoc & ".pdf", True)
                '        Catch ex As Exception
                '            sbOnERROR(Name, ex.ToString)
                '        End Try

                '        IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

                '        sbGraba_Gestion_Documental(aAlf(3).Text, pnDesProveedor.Text, "PP", fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), vNombreDoc, "Pedido")

                '        'sbOcultarMensaje(Me) '#borrar# - 22/08/2019
                '        sbMostrarMensaje(eTipoMensaje.Info, False)
                '    End If
                'End If
                '# viejo #####################################################################




                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" And vRutaArchivoDocumental.PdfPedProveedores = True Then
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo documental...", False)

                        sbImprimirPedido(True, True)

                        '---- Comprobar si ya esta generado el archivo -------------------------
                        Dim vTiempoDoc As Short = 0
                        Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                            Threading.Thread.Sleep(1000)
                            vTiempoDoc = vTiempoDoc + 1
                        Loop
                        '-----------------------------------------------------------------------

                        Try
                            vArchDocu.GrabarArchivoDocumental(vArchDocu.NombreArchivoPedidosClientes(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", aFec(0).Text, aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, aAlf(3).Text), vArchDocu.eTipoCarpeta.PedidosProveedores)
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Grabar archivo documental] - " & ex.ToString)
                        End Try

                        sbMostrarMensaje(eTipoMensaje.Info, False)
                    End If
                End If
                '===========================================================================================================
            Else ' Vuelvo a Leer la Cabecera para poner los datos originales
                lsTablas(iCPPro).GetDirect(SDbl(aAlf(0).Tag))

                SbLeercabecera()
            End If
            '===========================================================================================================



            '===========================================================================================================
            'IMPRIMIR DOCUMENTO
            '===========================================================================================================
            If MsgBox("¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If MsgBox("¿Valorar Pedido?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    vValorado = True
                Else
                    vValorado = False
                End If

                If fnDialogoSeleccionaImpresora(3, 1, , aNum(0).Value) = True Then
                    sbImprimirPedido(vValorado)
                End If
            End If
            '===========================================================================================================



            '===========================================================================================================
            'ENVIAR POR E-MAIL
            '===========================================================================================================
            If vValorEnvio.Items(aCbo(0).SelectedIndex) = "E" Then
                If MsgBox("¿Enviar documento por E-mail?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    If MsgBox("¿Valorar Pedido?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        vValorado = True
                    Else
                        vValorado = False
                    End If

                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                        sbEnviarEmail(vValorado)
                    End If
                End If
            End If
            '===========================================================================================================

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirPedido(pValorado As Boolean, Optional vEmail As Boolean = False)

        Try

            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()
            Dim print As New Informes.Impresos.clsImprimir()
            print.Inicializar() '-INICIALIZAR EL OBJETO
            If vEmail = False Then
                print.CargaImpreso(strDocumentos.DOC_PEDIDO_PROVEEDOR, False)
            Else
                print.CargaImpreso(strDocumentos.DOC_PEDIDO_EMAIL, False)
            End If
            print.Impresora = vIMPRESORA_Seleccionada



            For c As Integer = 1 To vIMPRESORA_NumCopias

                '=========================================================================================
                'DATOS EMPRESA            
                '=========================================================================================
                'Nombre Empresa|Razon Social|Direccion|C.Postal|Población|Provincia|NIF|Teléfono|Fax
                vVariableImpresion = fnDatosEmpresaImprimibles()
                print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
                '=========================================================================================

                '=========================================================================================
                'DATOS CENTRO
                '=========================================================================================
                'Nombre Empresa|Direccion|Población|Provincia|Teléfono|Fax
                If lsTablas(iDirEmpre).GetEqual("Nombre='" & Centro.Text & "'") = True Then
                    vVariableImpresion = lsTablas(iDirEmpre).Fila("Nombre_Empresa") & "|" & lsTablas(iDirEmpre).Fila("Direccion") & "|" & lsTablas(iDirEmpre).Fila("C_Postal") & "-" & lsTablas(iDirEmpre).Fila("Poblacion") & "|" & lsTablas(iDirEmpre).Fila("Provincia") & "|" & lsTablas(iDirEmpre).Fila("Telefono") & "|" & lsTablas(iDirEmpre).Fila("Fax")
                    print.ImprimeGrupo("Datos Centro", vVariableImpresion)

                    ' Compruebo que no haya metido datos de entrega para poner los del Centro
                    vDatosEntrega(0) = "Centro..: " & Centro.Text
                    vDatosEntrega(1) = lsTablas(iDirEmpre).Fila("Direccion")
                    vDatosEntrega(2) = lsTablas(iDirEmpre).Fila("C_Postal")
                    vDatosEntrega(3) = lsTablas(iDirEmpre).Fila("Poblacion")
                    vDatosEntrega(4) = lsTablas(iDirEmpre).Fila("Provincia")
                End If


                '=========================================================================================
                'DATOS PROVEEDOR
                '=========================================================================================
                'Cod.Proveedor|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono|Cod.Cliente Proveedor
                vVariableImpresion = aAlf(3).Text & "|" & vRegPro("NombreComercial") & "|" & vRegPro("RazonSocial") & "|" & vRegPro("Direccion") & "|" & vRegPro("CP") & "|" & vRegPro("Poblacion") & "|" & vRegPro("Provincia") & "|" & vRegPro("NIF") & "|" & vRegPro("Telefono") & "|" & vRegPro("CodigoCliente")
                print.ImprimeGrupo("Datos Proveedor", vVariableImpresion)
                '=========================================================================================

                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                'Documento|Fecha|Nº Pedido|Forma de Pago|Tramitado por|Agencia Transporte|Urgente|Fecha Prev Entrega|Lugar Entrega|Direccion Entrega|CP Entrega|Poblacion Entrega|Provincia Entrega|A la atención de|Observaciones
                vVariableImpresion = "Pedido a Proveedor|" & aFec(0).Text & "|" & aAlf(0).Text & "/" & aAlf(1).Text

                If aAlf(2).Text = "" Then 'Forma de Pago
                    vVariableImpresion = vVariableImpresion & "|"
                Else
                    vVariableImpresion = vVariableImpresion & "|" & aAlf(2).Text & "-" & pnDesFormaPago.Text
                End If

                If aAlf(4).Text = "" Then 'Tramitado por
                    vVariableImpresion = vVariableImpresion & "|"
                Else
                    vVariableImpresion = vVariableImpresion & "|" & aAlf(4).Text & "-" & pnDesTramitado.Text
                End If

                If aAlf(5).Text = "" Then 'Agencia transporte
                    vVariableImpresion = vVariableImpresion & "|"
                Else
                    vVariableImpresion = vVariableImpresion & "|" & aAlf(5).Text & "-" & pnDesAgencia.Text
                End If


                vVariableImpresion = vVariableImpresion & "|" & IIf(aChk(0).Checked = True, "Si", "") 'Urgente
                vVariableImpresion = vVariableImpresion & "|" & IIf(aFec(1).EsValido, aFec(1).Text, "") & "|" & vDatosEntrega(0) & "|" & vDatosEntrega(1) & "|" & vDatosEntrega(2) & "|" & vDatosEntrega(3) & "|" & vDatosEntrega(4) & "|" & aAlf(7).Text & "|" & aMul(0).Text   'Fecha Prevista Entrega|Lugar Entrega|Direccion Entrega|CP Entrega|Poblacion Entrega|Provincia Entrega|A la atención de|Observaciones

                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                '=========================================================================================

                '=========================================================================================
                'DETALLE
                '=========================================================================================
                'Pos|Referencia|Ref.Proveedor|Descripcion|Unidades|Precio|%Dto1|%Dto2|%Dto3|%Dto4|Neto Uni.|Importe línea|Fecha Entrega

                vPosi = 0

                For i As Integer = 1 To sv.Maximum - 1
                    If CGrid.Text(i, vCRef) <> "." Then
                        vPosi = vPosi + 1
                        vVariableImpresion = vPosi.ToString.PadLeft(3, "0")
                    End If

                    If CGrid.Text(i, vCRef) = "." Then
                        vVariableImpresion = "|||" & CGrid.Text(i, vCDes) & "|||||||||"
                    ElseIf CGrid.Text(i, vCRef).ToString.ToUpper = "NR" Or CGrid.Text(i, vCRef).ToString.ToUpper = "NRSC" Then
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "||" & CGrid.Text(i, vCDes)
                    Else
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCRPro) & "|" & CGrid.Text(i, vCDes)
                    End If

                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCCan) ' Cantidad

                    If pValorado = True Then
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPre) & "|" & CGrid.Text(i, vCDt1) & "|" & CGrid.Text(i, vCDt2) & "|" & CGrid.Text(i, vCDt3) & "|" & CGrid.Text(i, vCDt4) & "|" & CGrid.Text(i, vCNetU) & "|" & CGrid.Text(i, vCTLin)
                    Else
                        vVariableImpresion = vVariableImpresion & "|||||||"
                    End If

                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCFEnt) 'Fecha Entrega

                    print.ImprimeGrupo("Detalle", vVariableImpresion)
                Next
                '=========================================================================================

                '=========================================================================================
                'IMPORTES
                '=========================================================================================
                'Total Pedido
                vVariableImpresion = "0"

                If pValorado = True Then
                    If aNum(8).Value <> 0 Then vVariableImpresion = aNum(8).Text
                End If


                print.ImprimeGrupo("Importes", vVariableImpresion & "|")
                '=========================================================================================

                If c > 1 Then
                    print.EsCopia = True
                Else
                    print.EsCopia = False
                End If

                '--- estas dos lineas antes de imprimir el documento ---------------
                print.DocumentName = "P-" & aAlf(8).Text & "-" & aAlf(0).Text & "-" & aAlf(1).Text
                vNombreDoc = print.DocumentName
                '-------------------------------------------------------------------

                print.Imprimiendo()
                print.m_PrintDocument.Print()
                print.NuevoDocumento()
            Next


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub SbLeercabecera()
        Try

            PenlCurso.Visible = False
            MarcaPedido.Visible = True
            CerrarPedido.Visible = False
            Pedcurso.Texto_Enabled = True
            '============================================================================================================
            'LEER CABECERA
            '============================================================================================================
            aAlf(0).Tag = lsTablas(iCPPro).Fila("id").ToString
            aAlf(0).Text = lsTablas(iCPPro).Fila("Serie").ToString
            If lsTablas(iNDoc).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                pnSerie.Text = lsTablas(iNDoc).Fila("Letra")
            End If
            aAlf(1).Text = lsTablas(iCPPro).Fila("Numero").ToString
            vNumInterno = aAlf(1).Text
            aAlf(8).Text = lsTablas(iCPPro).Fila("año").ToString
            aFec(0).Text = fnValidaFecha(lsTablas(iCPPro).Fila("Fecha"), SentidoFecha.F_Leer)
            pnSituacion.Tag = lsTablas(iCPPro).Fila("situacion").ToString
            If pnSituacion.Tag = "0" Then
                pnSituacion.Text = "EN PREPARACION"
                PenlCurso.Visible = True
            End If
            If pnSituacion.Tag = "3" Then
                PenlCurso.Visible = True
                MarcaPedido.Visible = False
                Pedcurso.Texto_Enabled = False
                CerrarPedido.Visible = True
            End If

            If pnSituacion.Tag = "1" Then pnSituacion.Text = "RECIBIDO"
            If pnSituacion.Tag = "2" Then pnSituacion.Text = "ANULADO"
            If pnSituacion.Tag = "3" Then pnSituacion.Text = "EN CURSO"


            pnFechaSit.Text = fnValidaFecha(lsTablas(iCPPro).Fila("FechaSituacion"), SentidoFecha.F_Leer).ToString

            aAlf(3).Text = lsTablas(iCPPro).Fila("Proveedor").ToString
            aNum(9).Text = "" : aAlf(3).Tag = ""
            vRegPro = lsTablas(iPro).LeerRegistro_GetRow(lsTablas(iPro).Tabla, "Codigo='" & aAlf(3).Text & "'")
            If IsNothing(vRegPro) = False Then
                VCodigoEmail = aAlf(3).Text
                vEmailProveedor = vRegPro("Email")
                pnDesProveedor.Text = vRegPro("NombreComercial")
                aNum(9).Value = vRegPro("PedidoMinimo")
                aAlf(3).Tag = vRegPro("Id")
            Else
                pnDesProveedor.Text = "*** PROVEEDOR NO EXISTE ***"
            End If
            aAlf(4).Text = lsTablas(iCPPro).Fila("TramitadoPor").ToString
            pnDesTramitado.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(4).Text & "'")
            aCbo(0).SelectedIndex = vValorEnvio.FindStringExact(lsTablas(iCPPro).Fila("MedioEnvio").ToString)
            aAlf(2).Text = lsTablas(iCPPro).Fila("FormaPago").ToString
            pnDesFormaPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(2).Text & "'")
            aAlf(5).Text = lsTablas(iCPPro).Fila("AgenciaTransporte").ToString
            pnDesAgencia.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & aAlf(5).Text & "'")
            aChk(0).Checked = fnLeerCheck(lsTablas(iCPPro).Fila("Urgente").ToString)
            aFec(1).Text = fnValidaFecha(lsTablas(iCPPro).Fila("FechaEntrega"), SentidoFecha.F_Leer)
            aAlf(6).Text = lsTablas(iCPPro).Fila("LugarEntrega").ToString
            vDatosEntrega(0) = lsTablas(iCPPro).Fila("LugarEntrega").ToString
            vDatosEntrega(1) = lsTablas(iCPPro).Fila("DirEntrega").ToString
            vDatosEntrega(2) = lsTablas(iCPPro).Fila("CPEntrega").ToString
            vDatosEntrega(3) = lsTablas(iCPPro).Fila("PobEntrega").ToString
            vDatosEntrega(4) = lsTablas(iCPPro).Fila("ProvEntrega").ToString
            aCbo(1).SelectedIndex = vValorPortes.FindStringExact(lsTablas(iCPPro).Fila("TipoPortes").ToString)
            pnFec1Rec.Text = fnValidaFecha(lsTablas(iCPPro).Fila("Fecha1Recep"), SentidoFecha.F_Leer)
            pnFecUltRec.Text = fnValidaFecha(lsTablas(iCPPro).Fila("FechaUltRecep"), SentidoFecha.F_Leer)
            aAlf(7).Text = lsTablas(iCPPro).Fila("AtencionDe").ToString
            aMul(0).Text = lsTablas(iCPPro).Fila("Observaciones").ToString
            aNum(8).Value = lsTablas(iCPPro).Fila("Total")
            Pedcurso.Text = lsTablas(iCPPro).Fila("ObservaSituacion")
            If lsTablas(iCPPro).Fila("Centro").ToString.Trim <> "" Then Centro.Text = lsTablas(iCPPro).Fila("Centro")
            '============================================================================================================

            btnOpciones_09.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_10.Tag = ""
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            If IsNothing(vRegPro) = False Then Leer_Notas_Avisos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()


        '---- Para cambiar apariencia de filas y columnas -----------------------
        StyloGris.BackColor = Color.Gray
        StyloGris.ForeColor = Color.White
        StyloRojo.BackColor = Color.Red
        StyloRojo.ForeColor = Color.White
        '------------------------------------------------------------------------

        Try

            If fnControlBloqueos(iCPPro, aAlf(0).Tag) = True Then Exit Sub

            SbLeercabecera()

            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================            
            vCargandoGrid = True
            Dim vLineaGrid As Integer = 1

            fnAbreTablaAux(iAux1, iDPPro, Me.Name) 'Auxiliar para leer lineas
            lsTablas(iAux1).Lector_Cargar("SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "' ORDER BY Linea")

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            sv.Maximum = 1
            CGrid.Borra_Grid()

            Try
                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        Gridarray(vCRef) = lsTablas(iAux1).Lector("Referencia")
                        Gridarray(vCDes) = lsTablas(iAux1).Lector("Descripcion")
                        Gridarray(vCCan) = lsTablas(iAux1).Lector("Unidades")
                        Gridarray(vCPre) = lsTablas(iAux1).Lector("Precio")
                        Gridarray(vCDt1) = lsTablas(iAux1).Lector("Dto1")
                        Gridarray(vCDt2) = lsTablas(iAux1).Lector("Dto2")
                        Gridarray(vCDt3) = lsTablas(iAux1).Lector("Dto3")
                        Gridarray(vCDt4) = lsTablas(iAux1).Lector("Dto4")
                        Gridarray(vCNetU) = lsTablas(iAux1).Lector("NetoUnitario")
                        Gridarray(vCTLin) = lsTablas(iAux1).Lector("TotalLinea")
                        Gridarray(vCFEnt) = fnValidaFecha(lsTablas(iAux1).Lector("FechaEntrega"), SentidoFecha.F_Leer)
                        Gridarray(vCSit) = lsTablas(iAux1).Lector("Situacion")
                        Gridarray(vCURec) = lsTablas(iAux1).Lector("UniRecep")
                        Gridarray(vCF1Rec) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha1Recep"), SentidoFecha.F_Leer)
                        Gridarray(vCFURec) = fnValidaFecha(lsTablas(iAux1).Lector("FechaUltRecep"), SentidoFecha.F_Leer)
                        Gridarray(vCNLin) = lsTablas(iAux1).Lector("Linea")
                        Gridarray(vCId) = lsTablas(iAux1).Lector("Id")
                        Gridarray(vCRPro) = lsTablas(iAux1).Lector("RefProveedor")
                        Gridarray(vCVen) = lsTablas(iAux1).Lector("Vendedor")
                        Gridarray(vCOfe) = lsTablas(iAux1).Lector("Oferta")

                        If lsTablas(iAux1).Lector("Vendedor").ToString.Trim <> "" Then
                            vReg = lsTablas(iVen).LeerRegistro_GetRow(lsTablas(iVen).Tabla, "Codigo='" & lsTablas(iAux1).Lector("Vendedor").ToString.Trim & "'")
                            If IsNothing(vReg) = False Then
                                Gridarray(vCNven) = vReg("Nombre")
                            Else
                                Gridarray(vCNven) = ""
                            End If
                        End If

                        Select Case lsTablas(iAux1).Lector("situacion")
                            Case "1" 'RECIBIDA
                                Rango = Grid.GetCellRange(vLineaGrid, 0)
                                Rango.Style = StyloGris

                            Case "2" 'ANULADA
                                Rango = Grid.GetCellRange(vLineaGrid, 0)
                                Rango.Style = StyloRojo
                        End Select

                        CGrid.CargaLineas(Gridarray, vLineaGrid)
                        vLineaGrid = vLineaGrid + 1
                    Loop

                    CGrid.FinCargaLineas(vLineaGrid)
                    CGrid.RefrescarScroll = True
                    sv.Value = sv.Maximum
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()

            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False

        grpInfoPedido.Visible = True


    End Sub

    Private Sub sbLeer_Lineas_Pedido_Minimo()
        Dim HayLineas As Boolean = False
        '---- Para cambiar apariencia de filas y columnas -----------------------
        StyloGris.BackColor = Color.Gray
        StyloGris.ForeColor = Color.White
        StyloRojo.BackColor = Color.Red
        StyloRojo.ForeColor = Color.White
        '------------------------------------------------------------------------

        Try


            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================            
            vCargandoGrid = True
            Dim vLineaGrid As Integer = 1

            fnAbreTablaAux(iAux1, iDPPro, Me.Name) 'Auxiliar para leer lineas
            Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' And Año='" & aAlf(8).Text & "' ORDER BY Linea")

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            sv.Maximum = 1
            CGrid.Borra_Grid()

            Try
                If IsNothing(vSQL) = False Then
                    Do Until vSQL.Read = False
                        If HayLineas = False Then HayLineas = True
                        Gridarray(vCRef) = vSQL("Referencia")
                        Gridarray(vCDes) = vSQL("Descripcion")
                        Gridarray(vCCan) = vSQL("Unidades")
                        Gridarray(vCPre) = vSQL("Precio")
                        Gridarray(vCDt1) = vSQL("Dto1")
                        Gridarray(vCDt2) = vSQL("Dto2")
                        Gridarray(vCDt3) = vSQL("Dto3")
                        Gridarray(vCDt4) = vSQL("Dto4")
                        Gridarray(vCNetU) = vSQL("NetoUnitario")
                        Gridarray(vCTLin) = vSQL("TotalLinea")
                        Gridarray(vCFEnt) = fnValidaFecha(vSQL("FechaEntrega"), SentidoFecha.F_Leer)
                        Gridarray(vCSit) = vSQL("Situacion")
                        Gridarray(vCURec) = vSQL("UniRecep")
                        Gridarray(vCF1Rec) = fnValidaFecha(vSQL("Fecha1Recep"), SentidoFecha.F_Leer)
                        Gridarray(vCFURec) = fnValidaFecha(vSQL("FechaUltRecep"), SentidoFecha.F_Leer)
                        Gridarray(vCNLin) = vSQL("Linea")
                        Gridarray(vCId) = vSQL("Id")
                        Gridarray(vCRPro) = vSQL("RefProveedor")
                        Gridarray(vCVen) = vSQL("Vendedor")
                        Gridarray(vCOfe) = vSQL("Oferta")

                        If vSQL("Vendedor").ToString.Trim <> "" Then
                            vReg = lsTablas(iVen).LeerRegistro_GetRow(lsTablas(iVen).Tabla, "Codigo='" & vSQL("Vendedor").ToString.Trim & "'")
                            If IsNothing(vReg) = False Then
                                Gridarray(vCNven) = vReg("Nombre")
                            Else
                                Gridarray(vCNven) = ""
                            End If
                        End If

                        Select Case vSQL("situacion")
                            Case "1" 'RECIBIDA
                                Rango = Grid.GetCellRange(vLineaGrid, 0)
                                Rango.Style = StyloGris

                            Case "2" 'ANULADA
                                Rango = Grid.GetCellRange(vLineaGrid, 0)
                                Rango.Style = StyloRojo
                        End Select

                        CGrid.CargaLineas(Gridarray, vLineaGrid)
                        vLineaGrid = vLineaGrid + 1
                    Loop

                    CGrid.FinCargaLineas(vLineaGrid)
                    CGrid.RefrescarScroll = True
                    sv.Value = sv.Maximum
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            vSQL.Close()
            vSQL = Nothing
            '============================================================================================================
            If HayLineas = True Then
                sbCalcularTotalDocumento()
                fnGrabarCabecera(False)
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False

        grpInfoPedido.Visible = True


    End Sub

    Private Sub sbLeerArticulo()
        '==============================================================================================
        'Orden de la busqueda:
        '  1.- Busca Referencia
        '  2.- Busca Ref.Proveedor del articulo
        '  3.- Busca Cod.Barras del articulo
        '  4.- Busca Ref.Proveedor en Plantilla de Compras
        '  5.- Busca Cod.Barras en Plantilla de Compras        
        '==============================================================================================

        Try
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
                aAlfG(vIdxDes).Text = vRegArt("Descripcion")
                DesrefPro.Text = vRegArt("RefProveedor")

                sbCargaDatosArticulo(aAlfG(vIdxRef).Text)

                If CGrid.GridATexto(Grid.Row, 1) <> aAlfG(vIdxRef).Text Then

                    aNumG(vIdxPre).Value = vRegArt("UltimoCosto")
                    '---- Leer Precio ---------------------------------------------------------------
                    '1.- Leer Precio y %dto de Plantilla de Compra
                    '2.- Leer Ultimo Costo del articulo
                    vReg = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "Proveedor='" & aAlf(3).Text & "' AND Referencia='" & aAlfG(vIdxRef).Text & "'")
                    If IsNothing(vReg) = False Then
                        aNumG(vIdxPre).Value = vReg("Neto")
                        aNumG(vIdxDt1).Value = vReg("Dto1")
                        aNumG(vIdxDt2).Value = vReg("Dto2")
                        aNumG(vIdxDt3).Value = vReg("Dto3")
                        aNumG(vIdxDt4).Value = vReg("Dto4")
                    End If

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

    Private Sub sbLeerNumerador()

        vNumerador = ""
        If aAlf(0).Text = "" Then Exit Sub
        aAlf(0).Text = aAlf(0).Text.PadLeft(aAlf(0).MaxLength, "0")

        Try
            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
                pnSerie.Tag = lsTablas(iNDocE).Fila("id")
                aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumPPro") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                vNumerador = aAlf(1).Text
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    aAlf(0).Text = ""
                    pnSerie.Text = ""
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbLimpiarArticulo(pLimpiarCargaGrid As Boolean)

        Try

            If pLimpiarCargaGrid = True Then
                CGrid.Carga_Box()
                aAlfG(vIdxDes).Texto_Enabled = True
            End If

            For i As Integer = 1 To 7
                aNum(i).Text = ""
            Next
            Desven.Text = "" : DesrefPro.Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then sbEliminarDocumentoSinGrabar()

            lsTablas(iCPPro).DesBloquearRegistro()

            For i As Integer = 0 To 7
                aAlf(i).Text = ""
            Next


            For i As Integer = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            grpInfoPedido.Visible = False
            pnFechaSit.Visible = False
            aAlfG(vIdxDes).Texto_Enabled = False
            aAlf(0).Tag = ""

            CGrid.Borra_Grid()

            pnFechaSit.Text = ""
            pnSerie.Text = ""
            pnSerie.Tag = ""
            pnDesProveedor.Text = ""
            pnDesTramitado.Text = ""
            pnDesFormaPago.Text = ""
            pnDesAgencia.Text = ""
            pnFec1Rec.Text = ""
            pnFecUltRec.Text = ""
            vNumerador = ""
            vNumInterno = ""
            Mul_00.Text = ""
            aAlf(3).Tag = ""

            PenlCurso.Visible = False
            MarcaPedido.Visible = True
            CerrarPedido.Visible = False
            Pedcurso.Texto_Enabled = True

            If vConfig.Centro <> "" Then
                Centro.SelectedIndex = Centro.FindString(vConfig.Centro)
            Else
                If Centro.Items.Count > 0 Then Centro.SelectedIndex = 0
            End If


            btnOpciones_09.Tag = "" : btnOpciones_10.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_09.Refresh()
            btnOpciones_10.Refresh()

            '---- Valores por defecto ----------------------------
            pnSituacion.Tag = ""
            pnSituacion.Text = ""
            pnSituacion.ForeColor = Color.Black
            aCbo(0).SelectedIndex = 0 'envio
            aCbo(1).SelectedIndex = 0 'PORTES
            aFec(0).Text = Now.Date
            aNum(0).Value = 1 'nº copias            
            'aAlf(6).Text = vNomEmpre
            vDatosEntrega(0) = ""
            vDatosEntrega(1) = ""
            vDatosEntrega(2) = ""
            vDatosEntrega(3) = ""
            vDatosEntrega(4) = ""
            If vConfig.SerieDef <> "" Then aAlf(0).Text = vConfig.SerieDef Else aAlf(0).Text = "001" 'serie
            aAlf(0).SelectionStart_Texto = 0
            aAlf(0).SelectionLenght_Texto = aAlf(0).MaxLength
            '-----------------------------------------------------
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iCPPro).TotalRecords = 0 Then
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

            lsTablas(iCPPro).MoveFrist()

            If lsTablas(iCPPro).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(iCPPro).TotalRecords = 0 Then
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
                lsTablas(iCPPro).MoveFrist()
            Else
                lsTablas(iCPPro).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCPPro).MoveNext()
            End If

            If lsTablas(iCPPro).Status <> 0 And lsTablas(iCPPro).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPPro), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(iCPPro).TotalRecords = 0 Then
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


            lsTablas(iCPPro).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iCPPro).MoveLast()

            If lsTablas(iCPPro).Status <> 0 And lsTablas(iCPPro).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPPro), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Leer_Notas_Avisos()

        Try
            btnOpciones_09.Tag = vRegPro("Notas")
            btnOpciones_10.Tag = vRegPro("Avisos")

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

    Private Sub sbEliminarDocumentoSinGrabar()

        Try

            '==============================================================================================================
            'ELIMINAR REGISTROS DEL DOCUMENTO SIN GRABAR
            '==============================================================================================================
            '---- CABECERA -------------
            If lsTablas(iCPPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCPPro).Tabla_Parseada & " WHERE  Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND año='" & aAlf(8).Text & "'") = False Then
                sbERRORES(lsTablas(iCPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][año=" & aAlf(8).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            If lsTablas(iDPPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPPro).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and año='" & aAlf(8).Text & "'") = False Then
                sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarNumeradorInterno()

        Try

            '==============================================================================================================
            'ACTUALIZAR EL NUMERADOR INTERNO AL DOCUMENTO GRABADO
            '==============================================================================================================
            '---- CABECERA -------------

            vSQL = "UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and año='" & aAlf(8).Text & "'"
            If lsTablas(iCPPro).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Año=" & aAlf(8).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            vSQL = "UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' where Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND año='" & aAlf(8).Text & "'"
            If lsTablas(iDPPro).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][año=" & aAlf(8).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vNumInterno = aAlf(1).Text

    End Sub


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 1)

    End Sub

#End Region

    Private Sub MarcaPedido_Click(sender As Object, e As EventArgs) Handles MarcaPedido.Click
        If Pedcurso.Text = "" Then Pedcurso.Focus() : Exit Sub

        If MsgBox("¿Esta seguro de cambiar la situación del Pedido En Curso?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
            aAlf(3).Focus()
            Exit Sub
        End If
        pnFechaSit.Text = Now.Date.ToString

        If lsTablas(iCPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Situacion='3' , ObservaSituacion='" & Pedcurso.Text & "',FechaSituacion=" & fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
            MsgBox("Error al actualizar la Situación en Cabecera del Pedido." & vbCrLf & lsTablas(iCPPro).ErrorDesc, MsgBoxStyle.Critical)
            sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
        Else
            '************** NO ES NECESARIO (AL IMPORTAR PEDIDO SE COMPRUEBA 'SITUACION=0' DE LAS LINEAS *****************************
            '(Si se ponen estas lineas, hay que controlar situacion de las lineas al importar el pedido y en informes)
            'If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET Situacion='3' WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "'") = False Then
            '    MsgBox("Error al cambiar la situación del Pedido." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
            '    sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][Año=" & aAlf(8).Text & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            'End If
            '**************************************************************************************************************************
        End If


        aAlf(0).Focus()

    End Sub

    Private Sub CerrarPedido_Click(sender As Object, e As EventArgs) Handles CerrarPedido.Click
        If MsgBox("Esta Seguro de Cerrar el Pedido En Curso.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
            aAlf(3).Focus()
            Exit Sub
        End If


        If lsTablas(iCPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Situacion='1'  WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
            MsgBox("Error al Cerrar el Pedido." & vbCrLf & lsTablas(iCPPro).ErrorDesc, MsgBoxStyle.Critical)
            sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iCPPro).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
        End If

        If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET Situacion='1'  WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "'") = False Then
            MsgBox("Error al Cerrar el Pedido." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
            sbERRORES(lsTablas(iDPPro), Name, "[Tabla=" & lsTablas(iDPPro).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
        End If

        aAlf(0).Focus()

    End Sub
End Class
