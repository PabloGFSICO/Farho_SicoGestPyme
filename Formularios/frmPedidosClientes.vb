Public Class frmPedidosClientes

#Region "Definiciones"
    Dim vLoad As Boolean = True

    '---- control accesos ---------
    Dim vNMenu As Short = 15
    Dim vAMenu As Short = 1
    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Dim vIVA(9) As Double '(codigo IVA) = %IVA
    Dim vREC(9) As Double '(codigo IVA) = %Rec
    Dim vIVAAnt(9) As Double 'IVA anteriores
    Dim vRECAnt(9) As Double 'REC anteriores
    Dim vFecAnt(9) As Integer 'Fecha Fin IVA anterior

    Dim vPIVA(9) As Double '%IVAS ordenados descendente 
    Dim vPREC(9) As Double '%REC 
    Dim vPIVAAnt(9) As Double 'IVA anteriores ordenados descendente  
    Dim vPRECAnt(9) As Double 'IVA anteriores ordenados descendente  

    '================================================
    'Declaraciones para Grid Ultimos Precios
    '================================================    
    Dim CGridUP As New SicoClasesNET2013.clsGrid()
    Dim vCAlbar As Short = 0 'Columna Albaran
    Dim vCFecUP As Short = 1 'Columna Fecha
    Dim vCDtoUP As Short = 2 'Columna %Dto
    Dim vCPreUP As Short = 3 'Columna Precio
    '================================================

    '================================================
    'Declaraciones para Grid Docs Facturacion
    '================================================    
    Dim CGridDocFac As New SicoClasesNET2013.clsGrid()
    Dim vCAlbDF As Short = 0 'Columna albaran
    Dim vCFacDF As Short = 1 'Columna factura
    '================================================

    Dim vRegCli As Data.DataRow
    Dim vRegArt As Data.DataRow
    Dim vRegAux As Data.DataRow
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
    Dim vCodCliDtoRef As String
    Dim vClieRec As String = "N" 'RecEq del cliente

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aChkG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.CheckBox.SicoCheck)
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================        
    Dim vCargandoGrid As Boolean = False
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim StyloGris As C1.Win.C1FlexGrid.CellStyle
    Dim StyloLight As C1.Win.C1FlexGrid.CellStyle
    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloVerde As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAmarillo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAzul As C1.Win.C1FlexGrid.CellStyle
    Dim StyloNaranja As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAzulClaro As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    '---- Indices de columnas -----------------------
    Dim vCRef As Short = 1 'Referencia        
    Dim vCDes As Short = 2 'descripcion
    Dim vCUni As Short = 3 'Unidades    
    Dim vCPre As Short = 4 'Precio
    Dim vCDt As Short = 5 '%Dto.
    Dim vCDt2 As Short = 6 '%Dto.
    Dim vCDt3 As Short = 7 '%Dto.
    Dim vCTot As Short = 8 'Total
    Dim vCX As Short = 9 'Check
    Dim vCStk As Short = 10 'imagen stock
    Dim vCSit As Short = 11 'Situacion de línea (0=PENDIENTE / 1=SERVIDO / 2=ANULADO / 3=EN CURSO / 4=PREPARADO)
    Dim vCUEnt As Short = 12 'unidades entregadas    
    Dim vCF1Ent As Short = 13 'Fecha 1ª entrega
    Dim vCFUEnt As Short = 14 'Fecha Ultima entrega
    Dim vCNLin As Short = 15 'Nº linea
    Dim vCId As Short = 16 'Id
    Dim vCMod As Short = 17 'modifica descripcion
    Dim vCUPrep As Short = 18 'cantidad preparada    
    Dim vCIVA As Short = 19 '%IVA
    Dim vCRec As Short = 20 '%Rec.Eq.
    '------------------------------------------------

    '---- Indices de los controles ------------------
    Dim vIdxRef As Short = 0  'Referencia
    Dim vIdxDes As Short = 1  'Descripción                    
    Dim vIdxUni As Short = 0  'Unidades    
    Dim vIdxPre As Short = 1  'precio
    Dim vIdxDt As Short = 2  '%Dto
    Dim vIdxDt2 As Short = 3  '%Dto
    Dim vIdxDt3 As Short = 4  '%Dto
    Dim vIdxTotal As Short = 5  'Total
    Dim IdxX As Short = 0  'Check
    Dim IdxStk As Short = 1 'color stock
    '------------------------------------------------
    '================================================

    Dim vNombreDoc As String
    Dim vGrabar As Boolean
    Dim vHayStock As Boolean = False 'indica si hay stock de todas las líneas   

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
            AddHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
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

        aChkG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.CheckBox.SicoCheck)("ChkG", Me)
        For Each ChkG As SicontrolesWindowsNET.CheckBox.SicoCheck In aChkG
            AddHandler ChkG.SicoCheck_GotFocus, AddressOf Me.aChkG_SicoCheck_GotFocus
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
            RemoveHandler NumG.Leave, AddressOf Me.aNumG_SicoText_Leave
            RemoveHandler NumG.Enter, AddressOf Me.aNumG_Enter
            RemoveHandler NumG.SicoText_OnLostFocus, AddressOf Me.aNumG_SicoText_OnLostFocus
        Next

        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            RemoveHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

        For Each ChkG As SicontrolesWindowsNET.CheckBox.SicoCheck In aChkG
            RemoveHandler ChkG.SicoCheck_GotFocus, AddressOf Me.aChkG_SicoCheck_GotFocus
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
                    vIdxTablaBusca = iCPCli

                    If vIdxTablaBusca = 0 Then Exit Sub

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        '============================================================================================================
                        'LEER PEDIDO
                        '============================================================================================================                        
                        If lsTablas(iCPCli).GetEqual("Id='" & vTraspasa & "'") = False Then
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
                        aAlf(5).Focus()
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
                        aFec(1).Focus()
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
                    vIdxTablaBusca = iCCli
                    vFiltroBusca = "Cliente='" & aAlf(3).Text & "'"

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



                Case 12 'cliente de plataforma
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
                            aAlf(12).Text = vDataRow("Nombre").ToString.Trim
                            aAlf(13).Text = vDataRow("RazonSocial").ToString.Trim
                            aAlf(14).Text = vDataRow("Direccion").ToString.Trim
                            aAlf(15).Text = vDataRow("CP").ToString.Trim
                            aAlf(16).Text = vDataRow("Poblacion").ToString.Trim
                            aAlf(10).Text = vDataRow("Provincia").ToString.Trim
                            aAlf(11).Text = vDataRow("NIF").ToString.Trim
                            aAlf(17).Text = vDataRow("telefono").ToString.Trim

                            ' Eduardo. Mod 18/11/2021. Para lientes 99999 el pais es siempre españa y el fraivapais es false
                            'chkIvaPais.Checked = vDataRow("FraIvaPais")
                            'aCbo(2).SelectedValue = IIf(vDataRow("Pais").ToString.Trim = "", "ES", vDataRow("Pais").ToString)
                            chkIvaPais.Checked = False
                            aCbo(2).SelectedValue = "ES"
                            vTraspasa = ""
                        End If
                        aAlf(12).Focus()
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

            'If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0 'serie                                                


                Case 1 'Numero
                    If aAlf(0).Text = "" Or aAlf(vIndice).Text = "" Then
                        aAlf(vIndice).Text = ""
                        Exit Sub
                    End If

                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    '---- tramitado por ------------------
                    aAlf(4).Text = vCodOper
                    pnDesTramitado.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(4).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(4).Text = ""
                        pnDesTramitado.Text = ""
                    End If
                    '---------------------------------------

                    '============================================================================================================
                    'LEER PEDIDO
                    '============================================================================================================
                    If lsTablas(iCPCli).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "'") = False Then
                        aAlf(0).Tag = "NO"
                        Exit Sub
                    End If

                    If aAlf(vIndice).FocoSiguiente = aAlf(0).hWnd Then Exit Sub

                    sbLeer()

                    If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() 'esto es para cuando introduce el nº de un Pedido que esta bloqueado
                    '============================================================================================================



                Case 2 'Forma de Pago                    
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



                Case 3 'Cliente
                    'If aAlf(vIndice).FocoSiguiente <> aAlf(2).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "Codigo='" & aAlf(vIndice).Text & "'")
                    If IsNothing(vRegCli) = False Then
                        pnDesProveedor.Text = vRegCli("NombreComercial")
                        vClieRec = vRegCli("RecEq")

                        '---- Leer datos del cliente solo si cambia -----------------
                        If aAlf(vIndice).Text <> pnDesProveedor.Tag Then 'D1-240
                            pnDesProveedor.Tag = aAlf(vIndice).Text
                            '---- datos de cliente --------------------------
                            aAlf(12).Text = vRegCli("NombreComercial")
                            aAlf(13).Text = vRegCli("RazonSocial")
                            aAlf(14).Text = vRegCli("Direccion")
                            aAlf(15).Text = vRegCli("CP")
                            aAlf(16).Text = vRegCli("Poblacion")
                            aAlf(10).Text = vRegCli("Provincia")
                            aAlf(11).Text = vRegCli("Nif")

                            chkIvaPais.Checked = vRegCli("FraIvaPais")
                            aCbo(2).SelectedValue = IIf(vRegCli("Pais").ToString.Trim = "", "ES", vRegCli("Pais").ToString)
                            '---------------------------------------------------
                        End If
                        '---------------------------------------------------------------------------------------------------

                        sbRecargarIvaPais()


                        If vRegCli("Plataforma") = True Then
                            aBtn(0).Visible = True

                            '---- Se muestran automaticamente solo si el pedido no esta grabado --------
                            '(Cuando el pedido ya esta grabado, por comodidad, no se muestra y se puede ver pulsando el boton)
                            If IsNumeric(aAlf(0).Tag) = False Then
                                pnDatosCliente.Left = Label2.Left
                                aAlf(12).Focus()
                            End If
                            '----------------------------------------------------------------------------
                        Else
                            aBtn(0).Visible = False
                            pnDatosCliente.Left = pnDatosCliente.Width * -1

                            '---- DIRECCION ENTREGA ------------------------
                            '                     Razon Social                     Direccion                  C.P.                 Poblacion                  Provincia
                            vDatosEntrega = (vRegCli("NombreComercial") & "|" & vRegCli("Direccion") & "|" & vRegCli("CP") & "|" & vRegCli("Poblacion") & "|" & vRegCli("Provincia")).ToString.Split("|")
                            aAlf(6).Text = vDatosEntrega(0)
                            '-----------------------------------------------
                        End If

                        If IsNumeric(aAlf(0).Tag) = False Then
                            aAlf(2).Text = vRegCli("FormaPago")
                            pnDesFormaPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & vRegCli("FormaPago") & "'")
                            If vRegCli("ClientePrecios").ToString.Trim <> "" Then
                                vCodCliDtoRef = vRegCli("ClientePrecios")
                            Else
                                'vCodCliDtoRef = aAlf(vIndice).Text
                                vCodCliDtoRef = aAlf(3).Text
                            End If
                        End If

                        Leer_Notas_Avisos()
                    Else
                        vCodCliDtoRef = ""
                        vClieRec = "N"
                        aAlf(vIndice).Text = ""
                        pnDesProveedor.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                    '------------------------------------------------------------



                Case 4 'Tramitado por
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesTramitado.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTramitado.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 5 'Agencia Transporte                    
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



                Case 11 'nif
                    If IsNothing(vRegCli) = False Then
                        If aAlf(vIndice).Text <> "" And vRegCli("pais") = "ES" Then
                            If fnVerificaNif(aAlf(vIndice).Text) = False Then
                                MsgBox("CIf/NIF incorrecto.", MsgBoxStyle.Exclamation)
                                aAlf(vIndice - 1).Focus()
                                Exit Sub
                            End If
                        End If
                    End If



                Case 15 'cp
                    If vRegCli("Plataforma") = False Then
                        aAlf(10).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        'If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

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



                Case 2
                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLNotas, True)
                    frmBusquedaSQLNotas.Dispose()
                    Cursor = Cursors.Default



                Case 3 'GUARDAR                                                           
                    If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                    sbGrabar()
                    Exit Select



                Case 4 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 5 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 6 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 7 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 8 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 9 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Opcion=" & oBar.SelectedIndex & "] - " & ex.ToString)
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'datos del cliente
                    pnDatosCliente.Left = Label2.Left
                    aAlf(12).Focus()



                Case 1 'enviar pedido a Fabricación
                    If Not IsNumeric(aAlf(0).Tag) Then
                        MsgBox("No hay pedido seleccionado.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    '---- COMPROBAR ESTADO DEL PEDIDO -------------------
                    If SDbl(pnSituacion.Tag) = eEstadoPedidosClientes.Servido Then
                        MsgBox("No se puede enviar a Fabricación un pedido '" & strDescripcionesEstadosPedidosClientes.Servido & "'.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If SDbl(pnSituacion.Tag) = eEstadoPedidosClientes.Anulado Then
                        MsgBox("No se puede enviar a Fabricación un pedido '" & strDescripcionesEstadosPedidosClientes.Anulado & "'.", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    '----------------------------------------------------

                    If MsgBox("¿Enviar pedido a Fabricación?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    '===================================================================================================================================
                    'GRABAR EL PEDIDO EN FABRICACION
                    '===================================================================================================================================
                    Dim vEnviado As Boolean = False
                    Dim vEstadoCabecera As String = "-1"

                    '---- Leer lineas ---------------
                    fnAbreTablaAux(iAux1, iDPCli, Me.Name) 'Auxiliar para leer lineas
                    vSQL = "Select situacion,Referencia,unidades,Linea From " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "' and situacion='" & eEstadoPedidosClientes.Pendiente & "' ORDER BY Linea"
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    Try
                        If IsNothing(lsTablas(iAux1).Lector) = False Then
                            Do Until lsTablas(iAux1).Lector.Read = False
                                If lsTablas(iAux1).Lector("situacion") = eEstadoPedidosClientes.Pendiente Then 'comprobar estado de la linea
                                    '---- leer el tipo de producto --------------------------------------------------------------------------------------------------------------------------
                                    If lsTablas(iAux1).Lector("referencia") <> "." And lsTablas(iAux1).Lector("referencia") <> "NR" Then
                                        Dim vRegTipo As DataRow
                                        vSQL = "select Tipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & lsTablas(iAux1).Lector("referencia") & "'"
                                        vRegTipo = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                                        If IsNothing(vRegTipo) = False Then
                                            If vRegTipo("Tipo") = strTiposProductosConstantes.cProductoTerminado Then
                                                vEnviado = True
                                                'El pedido puede tener productos comerciales, NR, (.) comentarios, y otros tipos de productos, ademas de productos terminados.
                                                'A fabricación solo se pasan los 'PRODUCTOS TERMINADOS'
                                                '=====================================================================================
                                                'ACTUALIZAR ESTADO DE LA LINEA DEL PEDIDO DE CLIENTE
                                                '=====================================================================================
                                                Try
                                                    vEstadoCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, lsTablas(iAux1).Lector("Linea"), eEstadoPedidosClientes.Fabricacion)
                                                Catch ex As Exception
                                                    sbOnERROR(Name, ex.Message, "[Actualizando linea pedido cliente] - [Año=" & aAlf(8).Text & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Linea=" & lsTablas(iAux1).Lector("linea") & "]")
                                                End Try
                                                '=====================================================================================
                                            End If
                                        End If
                                        vRegTipo = Nothing
                                    End If
                                    '-----------------------------------------------------------------------------------------------------------------------------
                                End If
                            Loop
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try

                    lsTablas(iAux1).Lector_Cerrar()
                    '--------------------------------

                    If vEnviado Then
                        '=====================================================================================
                        'MOSTRAR EL NUEVO ESTADO DE LA CABECERA
                        '=====================================================================================
                        If vEstadoCabecera <> "-1" Then
                            If vEstadoCabecera <> pnSituacion.Tag Then
                                pnSituacion.Tag = vEstadoCabecera
                                sbTextoEstado()
                            End If
                        End If
                        '=====================================================================================

                        sbLeerLineas()
                        MsgBox("Pedido enviado a Fabricación.", MsgBoxStyle.Information)
                    Else
                        MsgBox("No hay registros para enviar a Fabricación.", MsgBoxStyle.Information)
                    End If
                    '===================================================================================================================================



                Case 2 'enviar pedido a expedición
                    If Not IsNumeric(aAlf(0).Tag) Then
                        MsgBox("No hay pedido seleccionado.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    If vHayStock = False Then
                        MsgBox("Stock insuficiente.", MsgBoxStyle.Exclamation)
                        aAlfG(vIdxRef).Focus()
                        Exit Sub
                    End If



                    If MsgBox("¿Enviar pedido a Expedición?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Exit Sub
                    End If



                    '===================================================================================================================================
                    'GRABAR EL PEDIDO EN EXPEDICION
                    '===================================================================================================================================
                    Dim vEnviado As Boolean = False
                    Dim vEstadoCabecera As String = "-1"
                    Dim vSQL_ExentoExpedicion As String = fnSQL_ExentoExpedicion("d.referencia") & " as ExentoExpedicion"

                    '---- Leer lineas ---------------
                    fnAbreTablaAux(iAux1, iDPCli, Me.Name) 'Auxiliar para leer lineas
                    vSQL = "Select situacion,Referencia,unidades,Linea," & vSQL_ExentoExpedicion & " FROM " & lsTablas(iAux1).Tabla_Parseada & " d WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "' and situacion='" & eEstadoPedidosClientes.Pendiente & "' ORDER BY Linea"
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    Try
                        If IsNothing(lsTablas(iAux1).Lector) = False Then
                            Do Until lsTablas(iAux1).Lector.Read = False
                                If lsTablas(iAux1).Lector("situacion") = eEstadoPedidosClientes.Pendiente Then 'comprobar estado de la linea
                                    '---- leer el tipo de producto --------------------------------------------------------------------------------------------------------------------------
                                    If lsTablas(iAux1).Lector("referencia") <> "." And lsTablas(iAux1).Lector("referencia") <> "NR" Then
                                        vEnviado = True
                                        'El pedido puede tener productos comerciales, NR, (.) comentarios, y otros tipos de productos, ademas de productos terminados.                                        
                                        '=====================================================================================
                                        'ACTUALIZAR ESTADO DE LA LINEA DEL PEDIDO DE CLIENTE
                                        '=====================================================================================
                                        Dim vCantPrep As Double = 0

                                        Try
                                            '---- D1-199 ---------------------
                                            '(Si la referencia esta exenta de expedicion: se pone las unidades como preparadas)
                                            If lsTablas(iAux1).Lector("ExentoExpedicion") = True Then
                                                vCantPrep = lsTablas(iAux1).Lector("unidades")
                                            End If
                                            '---------------------------------
                                            vEstadoCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, lsTablas(iAux1).Lector("Linea"), eEstadoPedidosClientes.Expedicion, vCantPrep)
                                        Catch ex As Exception
                                            sbOnERROR(Name, ex.Message, "[Actualizando linea pedido cliente] - [Año=" & aAlf(8).Text & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Linea=" & lsTablas(iAux1).Lector("linea") & "]")
                                        End Try
                                        '=====================================================================================
                                    End If
                                    '-----------------------------------------------------------------------------------------------------------------------------
                                End If
                            Loop
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try

                    lsTablas(iAux1).Lector_Cerrar()
                    '--------------------------------

                    If vEnviado Then
                        '=====================================================================================
                        'MOSTRAR EL NUEVO ESTADO DE LA CABECERA
                        '=====================================================================================
                        If vEstadoCabecera <> "-1" Then
                            If vEstadoCabecera <> pnSituacion.Tag Then
                                pnSituacion.Tag = vEstadoCabecera
                                sbTextoEstado()
                            End If
                        End If
                        '=====================================================================================

                        sbLeerLineas()

                        MsgBox("Pedido enviado a Expedición.", MsgBoxStyle.Information)
                    Else
                        MsgBox("No hay registros para enviar a Expedición.", MsgBoxStyle.Information)
                    End If
                    '===================================================================================================================================



                Case 3 'informacion facturacion                    
                    Cursor = Cursors.WaitCursor
                    sbCargarDocumentosFacturacion()
                    aBtn(3).Visible = False
                    pnInfoFac.Visible = True
                    Cursor = Cursors.Default



                Case 4 'ver stocks y ultimos precios
                    If CGrid.Text(sv.Value, vCRef) <> "." And CGrid.Text(sv.Value, vCRef) <> "NR" Then
                        sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))
                    End If



                Case 5 'importar oferta
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    '===========================================================
                    'COMPROBAR DATOS
                    '===========================================================
                    If aAlf(0).Text = "" Then 'serie
                        aAlf(0).Focus()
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

                    '---- comprobar Situacion -------------
                    '(Solo se permite importar oferta si el pedido esta 'PENDIENTE')
                    If SDbl(pnSituacion.Tag) <> eEstadoPedidosClientes.Pendiente Then
                        MsgBox("Solo es posible importar ofertas cuando el pedido esta '" & strDescripcionesEstadosPedidosClientes.Pendiente & "'.", MsgBoxStyle.Information)
                        aAlfG(vIdxRef).Focus()
                        Exit Sub
                    End If
                    '--------------------------------------

                    If aAlf(3).Text = "" Then 'cliente
                        MsgBox("No hay cliente seleccionado.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If
                    '===========================================================

                    Cursor = Cursors.WaitCursor

                    Try

                        vTraspasa = aAlf(3).Text
                        vTraspasa1 = pnDesProveedor.Text
                        AbreForm(frmImpoortaOfertas, True)
                        frmImpoortaOfertas.Dispose()

                        If vNumeroOferta.Trim <> "" Then
                            sbImporta_Oferta()
                            sbGrabarAccionUsuario(Name, "Importacion de oferta", vCodOper, "[vNumero=" & vNumeroOferta & "]")
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Importar oferta][Cliente=" & aAlf(3).Text & "] - " & ex.ToString)
                    End Try

                    Cursor = Cursors.Default
                    aAlfG(vIdxRef).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Combos"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)
        'If fnCamposObligatoriosOK(Me, aCbo(vIndice).hWnd, aCbo(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub me_aCbo_SelectedValueChanged(sender As Object, e As EventArgs) Handles Me.aCbo_SelectedValueChanged

        vIndice = aCbo.Index(sender)

        If vIndice = 2 Then
            If Not bLoad Then Exit Sub
            If bLeyendo Then Exit Sub

            sbRecargarIvaPais()
            sbCalculaTotalPedido() ' Se recalcula el documento
            If IsNumeric(vNumInterno) Then fnGrabarCabecera(False)

        End If

    End Sub

#End Region

    Private Sub chkIvaPais_SicoCheck_ValueChanged(sender As Object, e As EventArgs) Handles chkIvaPais.SicoCheck_ValueChanged

        If Not bLoad Then Exit Sub
        If bLeyendo Then Exit Sub

        sbRecargarIvaPais()

        sbCalculaTotalPedido() ' Se recalcula el documento
        If IsNumeric(vNumInterno) Then fnGrabarCabecera(False)

    End Sub

#Region "Fec"

    Private Sub me_aFec_SicoText_OnTextChanged(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_Leave

        vIndice = aFec.Index(sender)

        Select Case vIndice
            Case 1 'fecha entrega
                If IsDate(aFec(vIndice).Text) = True Then
                    'lbDesDia.Text = fnNombreDia(aFec(vIndice).Text)
                    lbDesDia.Text = fnTextoFechaEntrega(aFec(vIndice).Text)
                Else
                    lbDesDia.Text = ""
                End If
        End Select

    End Sub

    Private Sub me_aFec_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnGotFocus
        vIndice = aFec.Index(sender)
        aFec(vIndice).SelectionLenght_Texto = 0
    End Sub

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)

        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aFec_LostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        Try

            Select Case vIndice
                Case 0 'fecha
                    'sbCargarIVAS(aFec(vIndice).Text)
                    If aFec(vIndice).FocoSiguiente <> aAlf(3).hWnd Then Exit Sub

                    If vConfig.SistemaFiscalInternacional = True Then
                        If fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) < vConfig.FechaIniEjercicio Or fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) > vConfig.FechaFinEjercicio Then
                            aAlf(0).Focus()
                            MsgBox("La fecha del documento no corresponde con el ejercicio en curso.", MsgBoxStyle.Information)
                            'aAlf(0).Focus()
                            Exit Sub
                        End If
                    Else
                        If Year(aFec(0).Text) <> vAnoCurso Then
                            aAlf(0).Focus()
                            MsgBox("La fecha del documento no corresponde con el ejercicio en curso.", MsgBoxStyle.Information)
                            'aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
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

            lsTablas(iCPCli).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
            CGridUP = Nothing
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

            vLoad = True

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            'Me.Height = Me.Parent.ClientSize.Height
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario

            If vTraspasa.Trim <> "" Then
                Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
                Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
                Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
                Me.Left = frmMenu.PanelIzquierdo_Ancho + 5
                FocoInicial = 2
            Else
                Me.Width = Me.Parent.ClientSize.Width
                Me.Height = Me.Parent.ClientSize.Height
            End If
            '-----------------------------------------------------------

            bLoad = False
            bLeyendo = False

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------            

            sbInicializarColoresEstado()

            sbConfiguraTitulosGrid_UltimosPrecios()
            sbConfiguraTitulosGrid_DocFac()

            sbMirarPermisosEspeciales() 'LOPD

            '---- Cargar combo "Medio Envio" --------------------------------------            
            aCbo(0).Items.Add("Teléfono") : vValorEnvio.Items.Add("T")
            aCbo(0).Items.Add("Email") : vValorEnvio.Items.Add("E")
            aCbo(0).Items.Add("Fax") : vValorEnvio.Items.Add("F")
            aCbo(0).Items.Add("Correo") : vValorEnvio.Items.Add("C")
            aCbo(0).Items.Add("En Persona") : vValorEnvio.Items.Add("P")
            aCbo(0).Items.Add("Web") : vValorEnvio.Items.Add("W")
            '--------------------------------------------------------------------

            '---- Cargar combo "Portes" --------------------------------------            
            aCbo(1).Items.Add("Debidos") : vValorPortes.Items.Add("D")
            aCbo(1).Items.Add("Pagados") : vValorPortes.Items.Add("P")
            aCbo(1).Items.Add("Cargo Factura") : vValorPortes.Items.Add("C")
            '--------------------------------------------------------------------

            '==========================================================================================
            'CARGAR COMBO 'PAISES'
            '==========================================================================================
            aCbo(2).Items.Clear()
            aCbo(2).Items.Add("(Seleccionar Pais)")
            Dim vDSet As New DataSet
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(2).DataSource = vDSet.Tables(0)
            aCbo(2).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(2).ValueMember = "Codigo" 'Campo del valor a guardar                        
            vDSet.Dispose()
            '==========================================================================================

            aAlf(8).Text = vAnoCurso

            sbPoneBlancos(True) 'se pone aquí (aparte del GotFocus del Alf(0)) para que no se vea como se borran los 0 de los Num. Porque la función "Limpia_Campos_Arrays(bPrimero)" inicializa los Num=0            

            If fnAbrirTablas() = False Then vSalir = True

            'sbCargarIVAS_Anteriores()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vLoad = False

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Try
            sbConfiguraTitulosGrid()

            aNum(1).NumDecimales = vDecimales.Unidades 'unidades Entregadas            
            aNum(2).NumDecimales = vDecimales.Unidades 'stock actual
            aNum(3).NumDecimales = vDecimales.Unidades 'pendiente recibir
            aNum(4).NumDecimales = vDecimales.Unidades 'pendiente Servir
            aNum(5).NumDecimales = vDecimales.Unidades 'stock virtual
            aNum(6).NumDecimales = vDecimales.Unidades 'punto pedido            
            aNum(7).NumDecimales = vDecimales.Unidades 'Cantidad preparada

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False
        Cursor = Cursors.Default



        '---- Mostrar documento --------------------------
        Try

            If vTraspasa.Trim <> "" Then
                aAlf(8).Text = vTraspasa.Split("-")(0) 'año
                aAlf(0).Text = vTraspasa.Split("-")(1) 'serie
                aAlf(1).Text = vTraspasa.Split("-")(2) 'numero 
                If lsTablas(iCPCli).GetEqual("Año='" & aAlf(8).Text & "' and Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "'") = True Then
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

    Private Sub aAlfG_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)
        aAlfG(vIndice).SelectionLenght_Texto = 0

        Try

            Select Case vIndice
                Case vIdxRef
                    'Limpia_Datos_Almacen()
                    aAlfG(vIdxDes).Texto_Enabled = True

                    If sv.Maximum = sv.Value Then
                        sbLimpiarArticulo(True)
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

                    If aAlfG(vIndice).Text.ToUpper = "NR" Or aAlfG(vIndice).Text = "." Then
                        aAlfG(vIdxDes).Texto_Enabled = True

                        If aAlfG(vIndice).Text = "." Then
                            For i As Short = 0 To aNumG.Count - 1
                                aNumG(i).Value = 0
                            Next
                            aAlfG(vIdxRef).Tag = "0" '%IVA
                        Else
                            aAlfG(vIdxRef).Tag = vIVA(1).ToString  'poner por defecto el IVA1
                            aAlfG(vIdxRef).Tag1 = vREC(1).ToString  'poner por defecto el rec1
                        End If

                        aAlfG(vIdxDes).Focus()

                    Else 'LEER ARTICULO
                        sbLeerArticulo()
                        If IsNothing(vRegArt) = False Then
                            If vRegArt("ModDescripcion") = "S" Then
                                aAlfG(vIdxDes).Texto_Enabled = True
                                aAlfG(vIdxDes).Focus()
                            Else
                                aAlfG(vIdxDes).Texto_Enabled = False
                                aNumG(vIdxUni).Focus()
                            End If
                        Else
                            aAlfG(vIndice).Focus() : Exit Sub
                        End If
                    End If



                Case vIdxDes  'Descripción
                    '---- Comprobar si es comentario ------------------------------------------------------------
                    If aAlfG(vIndice).FocoSiguiente <> aNumG(vIdxUni).hWnd Then Exit Sub
                    If aAlfG(vIdxRef).Text = "." Then
                        FocoG.Focus()
                        Exit Sub
                    End If
                    '--------------------------------------------------------------------------------------------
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
                    vFiltroBusca = "obsoleto<>'S'"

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

                    Case 123 'f12
                        e.Handled = True
                        If vIndice = 0 Then aAlf(7).Focus() : Exit Sub

                    Case 114 'f3
                        If vIndice = 0 Then
                            sBuscaReferencias()
                            Exit Sub
                        End If
                End Select
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnG_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim vSitCabecera As String = ""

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

                Case 5 'Sup
                    '===========================================================================================================
                    'COMPROBAR SITUACION
                    '===========================================================================================================
                    Select Case SDbl(pnSituacion.Tag)
                        Case eEstadoPedidosClientes.Servido  'SERVIDA
                            MsgBox("No se puede modificar un pedido '" & strDescripcionesEstadosPedidosClientes.Servido & "'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub

                        Case eEstadoPedidosClientes.Anulado  'ANULADO
                            MsgBox("No se puede modificar un pedido '" & strDescripcionesEstadosPedidosClientes.Anulado & "'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                    End Select
                    '===========================================================================================================

                    '===========================================================================================================
                    'COMPROBAR SITUACION DE LA LINEA
                    '===========================================================================================================
                    '---- D1-149 --------------
                    'If SDbl(CGrid.Text(sv.Value, vCSit)) <> eEstadoPedidosClientes.Pendiente Then
                    '    MsgBox("No se puede anular un registro '" & fnTextoEstadoPedidoCliente(CGrid.Value(sv.Value, vCSit)) & "'.", MsgBoxStyle.Information)
                    '    aAlfG(0).Focus()
                    '    Exit Sub
                    'End If

                    If CGrid.Value(sv.Value, vCSit) = eEstadoPedidosClientes.Servido Then
                        MsgBox("No se puede eliminar una línea con situación '" & strDescripcionesEstadosPedidosClientes.Servido & "'.", MsgBoxStyle.Information)
                        aAlfG(0).Focus()
                        Exit Sub
                    End If

                    If CGrid.Value(sv.Value, vCSit) = eEstadoPedidosClientes.Anulado Then
                        MsgBox("No se puede eliminar una línea con situación '" & strDescripcionesEstadosPedidosClientes.Anulado & "'.", MsgBoxStyle.Information)
                        aAlfG(0).Focus()
                        Exit Sub
                    End If
                    '------------------------------------
                    '===========================================================================================================



                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlf(3).Focus()
                        Exit Sub
                    End If



                    If CGrid.Value(sv.Value, vCUEnt) > 0 Or CGrid.Value(sv.Value, vCUPrep) > 0 Then 'comprobar si tiene cantidad ENTREGADA o cantidad PREPARADA
                        '---- D1-149 -----------
                        'If MsgBox("La línea seleccionada tiene cantidad entregada." & vbCrLf & "¿Desea anular la línea?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Ok Then
                        '    vSitCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, CGrid.Text(sv.Value, vCNLin), eEstadoPedidosClientes.Anulado)
                        '    If vSitCabecera <> "-1" Then
                        '        sbGrabarAccionUsuario(Name, "Línea de " & lsTablas(iDPCli).Tabla & " anulada.", vCodOper, "[NumPedido=" & aAlf(0).Text & "/" & aAlf(1).Text & "][Ref=" & CGrid.Text(sv.Value, vCRef) & "]")
                        '        CGrid.Text(sv.Value, vCSit) = eEstadoPedidosClientes.Anulado
                        '        Rango = Grid.GetCellRange(sv.Value, 0)
                        '        Rango.Style = StyloRojo

                        '        '---- actualizar ls situación de Cabecera -----------------
                        '        Try
                        '            pnSituacion.Tag = vSitCabecera
                        '            sbTextoEstado()
                        '        Catch ex As Exception
                        '            sbOnERROR(Name, ex.Message, "[Actualizar situacion Cabecera] - " & ex.ToString)
                        '        End Try
                        '        '----------------------------------------------------------

                        '        '---- Desvincular NSeries ---------------------------------
                        '        Try
                        '            If fnActualizarAsignacionNSerie("NPedido='', LPedido='0'", "NPedido='" & aAlf(8).Text & aAlf(0).Text & vNumInterno & "' and LPedido=" & vNLinea) = False Then
                        '                sbGrabarSicoLog(Name, "Error al desvincular Nº serie.")
                        '            End If
                        '        Catch ex As Exception
                        '            sbOnERROR(Name, ex.Message, "[Desvincular NSeries] - " & ex.ToString)
                        '        End Try
                        '        '----------------------------------------------------------
                        '    Else
                        '        MsgBox("Error al actualizar la situación de la línea del pedido." & vbCrLf & lsTablas(iDPCli).ErrorDesc, MsgBoxStyle.Critical)
                        '        sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][id=" & CGrid.Text(sv.Value, vCId) & "]", False)
                        '    End If
                        'End If

                        If CGrid.Value(sv.Value, vCUEnt) > 0 Then 'Cantidad ENTREGADA
                            MsgBox("No se puede modificar un registro con cantidad entregada.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                        End If

                        If CGrid.Value(sv.Value, vCUPrep) > 0 Then 'Cantidad preparada
                            MsgBox("No se puede modificar un registro con cantidad preparada.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                        End If
                    Else 'eliminar línea
                        '=====================================================================================================
                        'ELIMINAR LINEA
                        '=====================================================================================================
                        If lsTablas(iDPCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(sv.Value, vCId))) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDPCli).Tabla & " eliminado.", vCodOper, "[NumPedido=" & aAlf(0).Text & "/" & aAlf(1).Text & "][Ref=" & aAlfG(vIdxRef).Text & "]")
                            CGrid.BotonSuprimirLinea()

                            sbCalculaTotalPedido()

                            fnGrabarCabecera(False)

                            '=====================================================================================================
                            'Actualizar las situación de Cabecera
                            '=====================================================================================================
                            Try
                                If sv.Maximum = 1 Then
                                    pnSituacion.Tag = SDbl(eEstadoPedidosClientes.Pendiente).ToString
                                Else
                                    pnSituacion.Tag = fnSituacionPedidoCliente(aAlf(0).Text, vNumInterno, aAlf(8).Text)
                                End If

                                sbTextoEstado()

                                fnActualizarCabeceraPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, pnSituacion.Tag)
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Actualizar situacion Cabecera] - " & ex.ToString)
                            End Try
                            '=====================================================================================================

                            '---- Desvincular NSeries ---------------------------------
                            Try
                                If fnActualizarAsignacionNSerie("NPedido='', LPedido='0'", "NPedido='" & aAlf(8).Text & aAlf(0).Text & vNumInterno & "' and LPedido=" & vNLinea) = False Then
                                    sbGrabarSicoLog(Name, "Error al desvincular Nº serie.")
                                End If
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Desvincular NSeries] - " & ex.ToString)
                            End Try
                            '----------------------------------------------------------
                        Else
                            MsgBox("Error al eliminar la línea." & vbCrLf & lsTablas(iDPCli).ErrorDesc, MsgBoxStyle.Critical)
                            sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][id=" & CGrid.Text(sv.Value, vCId) & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        End If
                        '=====================================================================================================
                    End If

                    sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))



                Case 6 'Totalizar
                    aAlf(7).Focus()
                    Exit Sub



                Case 7
                    sBuscaReferencias()
                    If aAlfG(vIdxRef).Text <> "" Then
                        sbLeerArticulo()
                        If IsNothing(vRegArt) = False Then
                            If vRegArt("ModDescripcion") = "S" Then
                                aAlfG(vIdxDes).Texto_Enabled = True
                                aAlfG(vIdxDes).Focus()
                            Else
                                aAlfG(vIdxDes).Texto_Enabled = False
                                aNumG(vIdxUni).Focus()
                            End If
                        Else
                            aAlfG(vIdxRef).Focus() : Exit Sub
                        End If
                    Else
                        aAlfG(vIdxRef).Focus() : Exit Sub
                    End If
                    Exit Sub
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumG_SicoText_Leave(sender As Object, e As System.EventArgs)
        Dim vIndiceCantidad As Short = vIdxUni
        Dim ValorBusca As String

        vIndice = aNumG.Index(sender)

        Try

            Select Case vIndice
                Case vIdxUni
                    '--- poner por defecto unidad=1 ---------------------------------------------
                    If aAlfG(vIdxRef).Text.ToUpper <> "NR" And aAlfG(vIdxRef).Text <> "." Then
                        If aNumG(vIdxUni).Value = 0 Then aNumG(vIdxUni).Value = 1
                    End If
                    '----------------------------------------------------------------------------                    

                    '=====================================================================================
                    'LEER DESCUENTO SEGÚN CANTIDAD
                    '=====================================================================================            
                    Try
                        ValorBusca = Replace("hastacantidad<=" & aNumG(vIndiceCantidad).Value, ",", ".")
                        lsTablas(iDtCan).Lector_Cargar("Precio,Dto", lsTablas(iDtCan).Tabla, "Referencia='" & aAlfG(vIdxRef).Text & "' AND " & ValorBusca, "HastaCantidad DESC")

                        If lsTablas(iDtCan).Lector.Read = True Then
                            If lsTablas(iDtCan).Lector("Precio") <> 0 Then aNumG(vIdxPre).Value = lsTablas(iDtCan).Lector("Precio")

                            If lsTablas(iDtCan).Lector("Dto") <> 0 Then
                                For d As Short = vIdxDt To vIdxDt3
                                    If aNumG(d).Value = 0 Then
                                        aNumG(vIdxDt).Value = lsTablas(iDtCan).Lector("Dto")
                                        Exit For
                                    End If
                                Next
                            End If
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.ToString)
                    End Try

                    lsTablas(iDtCan).Lector_Cerrar()
                    '=====================================================================================
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumG.Index(sender)

    End Sub

    Private Sub aNumG_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)
        'aNumG(vIndice).SelectionLenght_Texto = 0

        Select Case vIndice
            Case vIdxUni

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
            Case vIdxPre, vIdxDt, vIdxDt2, vIdxDt3
                aNumG(vIdxTotal).Value = fnCalcularTotalLinea(aNumG(vIdxUni).Value, aNumG(vIdxPre).Value, aNumG(vIdxDt).Value, aNumG(vIdxDt2).Value, aNumG(vIdxDt3).Value)
        End Select

    End Sub

    Private Sub aChkG_SicoCheck_GotFocus(sender As Object, e As System.EventArgs)

        vIndice = aChkG.Index(sender)

        'vContL = vContL + 1

        'If vContL > 1 Then Exit Sub

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfG(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR SITUACION DEL PEDIDO
        '(solo se permite modificar si la situación es "PENDIENTE")
        '=========================================================================================
        If IsNumeric(aAlf(0).Tag) = True Then 'comprobar si esta grabado
            'If SDbl(pnSituacion.Tag) <> eEstadoPedidosClientes.Pendiente Then
            If SDbl(pnSituacion.Tag) = eEstadoPedidosClientes.Servido Then
                'MsgBox("No se puede modificar el pedido." & vbCrLf & "Solo es posible modificar los pedidos con situación '" & strDescripcionesEstadosPedidosClientes.Pendiente & "'.", MsgBoxStyle.Information)
                MsgBox("No se puede modificar un pedido '" & strDescripcionesEstadosPedidosClientes.Servido & "'.", MsgBoxStyle.Information)
                aAlfG(0).Focus()
                Exit Sub
            End If
        End If
        '=========================================================================================



        '=========================================================================================
        'COMPROBAR SITUACION DE LA LINEA
        '=========================================================================================
        'If CGrid.Value(sv.Value, vCSit) <> eEstadoPedidosClientes.Pendiente Then
        If CGrid.Value(sv.Value, vCSit) = eEstadoPedidosClientes.Servido Then
            'MsgBox("No se puede modificar la línea." & vbCrLf & "Solo es posible modificar líneas con situación '" & strDescripcionesEstadosPedidosClientes.Pendiente & "'.", MsgBoxStyle.Information)
            MsgBox("No se puede modificar una línea con situación '" & strDescripcionesEstadosPedidosClientes.Servido & "'.", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If

        If CGrid.Value(sv.Value, vCSit) = eEstadoPedidosClientes.Anulado Then
            'MsgBox("No se puede modificar la línea." & vbCrLf & "Solo es posible modificar líneas con situación '" & strDescripcionesEstadosPedidosClientes.Pendiente & "'.", MsgBoxStyle.Information)
            MsgBox("No se puede modificar una línea con situación '" & strDescripcionesEstadosPedidosClientes.Anulado & "'.", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If

        'If CGrid.Value(sv.Value, vCUEnt) > 0 Then 'Cantidad SERVIDA
        If CGrid.Value(sv.Value, vCUPrep) > 0 Then 'Cantidad preparada
            MsgBox("No se puede modificar un registro con cantidad preparada.", MsgBoxStyle.Information)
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

            '..CGrid.Text(sv.Value, vCSit) = "0" 'PENDIENTE DE RECIBIR            

            '---- stock ----------------------
            If aNum(2).Value >= aNumG(vIdxUni).Value Then
                aChkG(IdxStk).Checked = False
            Else
                aChkG(IdxStk).Checked = True
            End If
            '---------------------------------

            CGrid.BotonGrabarLinea()
            fnGrabarLinea()
            fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera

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
        Dim vSitCabecera As String = ""

        If Grid.Col = vCX Then
            If SDbl(vNumInterno) = 0 Then 'D1-117
                MsgBox("No se puede marcar 'Línea Servida'." & vbCrLf & "El documento no esta grabado.", MsgBoxStyle.Information)
                Exit Sub
            End If

            If CGrid.Value(sv.Value, vCX) = 0 Then
                vSitCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, CGrid.Text(sv.Value, vCNLin), eEstadoPedidosClientes.Servido)
                If vSitCabecera <> "-1" Then '-1 error al actualizar situacion
                    pnSituacion.Tag = vSitCabecera
                    'CGrid.Text(sv.Value, vCSit) = "1" 'SERVIDA
                    CGrid.Text(sv.Value, vCSit) = eEstadoPedidosClientes.Servido  'SERVIDA
                    CGrid.Text(sv.Value, vCX) = "1"
                    Rango = Grid.GetCellRange(sv.Value, 0)
                    Rango.Style = StyloVerde
                    sbGrabarAccionUsuario(Name, "Línea marcada como servida.", vCodOper, "[Ref=" & CGrid.Text(sv.Value, vCRef) & "][Id=" & CGrid.Text(sv.Value, vCId) & "]")
                End If
            Else
                '### (NO SE CONTROLA EL ESTADO PREPARADO) ################################################### (25/11/2019)
                'If CGrid.Value(sv.Value, vCUPrep) >= CGrid.Value(sv.Value, vCUni) Then
                '    vSitCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, CGrid.Text(sv.Value, vCNLin), eEstadoPedidosClientes.Preparado)
                '    If vSitCabecera <> "-1" Then '-1 error al actualizar situacion
                '        pnSituacion.Tag = vSitCabecera
                '        'CGrid.Text(sv.Value, vCSit) = "4" 'PREPARADA
                '        CGrid.Text(sv.Value, vCSit) = eEstadoPedidosClientes.Preparado  'PREPARADA
                '        CGrid.Text(sv.Value, vCX) = "0"
                '        Rango = Grid.GetCellRange(sv.Value, 0)
                '        Rango.Style = StyloAzul
                '        sbGrabarAccionUsuario(Name, "Línea servida desmarcada.", vCodOper, "[Ref=" & CGrid.Text(sv.Value, vCRef) & "][Id=" & CGrid.Text(sv.Value, vCId) & "]")
                '    End If
                'Else
                '    vSitCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, CGrid.Text(sv.Value, vCNLin), eEstadoPedidosClientes.Expedicion)
                '    If vSitCabecera <> "-1" Then '-1 error al actualizar situacion
                '        pnSituacion.Tag = vSitCabecera
                '        'CGrid.Text(sv.Value, vCSit) = "5" 'EN EXPEDICION
                '        CGrid.Text(sv.Value, vCSit) = eEstadoPedidosClientes.Expedicion  'EN EXPEDICION
                '        CGrid.Text(sv.Value, vCX) = "0"
                '        Rango = Grid.GetCellRange(sv.Value, 0)
                '        Rango.Style = StyloNaranja
                '        sbGrabarAccionUsuario(Name, "Línea servida desmarcada.", vCodOper, "[Ref=" & CGrid.Text(sv.Value, vCRef) & "][Id=" & CGrid.Text(sv.Value, vCId) & "]")
                '    End If
                'End If
                '#############################################################################################

                If CGrid.Text(sv.Value, vCStk) = "0" Then 'HAY STOCK: Se pone la línea en 'EXPEDICION'
                    vSitCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, CGrid.Text(sv.Value, vCNLin), eEstadoPedidosClientes.Expedicion)
                    If vSitCabecera <> "-1" Then '-1 error al actualizar situacion
                        pnSituacion.Tag = vSitCabecera
                        CGrid.Text(sv.Value, vCSit) = eEstadoPedidosClientes.Expedicion  'EN EXPEDICION
                        CGrid.Text(sv.Value, vCX) = "0"
                        Rango = Grid.GetCellRange(sv.Value, 0)
                        Rango.Style = StyloAzulClaro
                        sbGrabarAccionUsuario(Name, "Línea servida desmarcada.", vCodOper, "[Ref=" & CGrid.Text(sv.Value, vCRef) & "][Id=" & CGrid.Text(sv.Value, vCId) & "]")
                    End If
                Else 'NO HAY STOCK: Se pone la línea 'PENDIENTE'
                    vSitCabecera = fnActualizarLineaPedidoCliente(aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, CGrid.Text(sv.Value, vCNLin), eEstadoPedidosClientes.Pendiente)
                    If vSitCabecera <> "-1" Then '-1 error al actualizar situacion
                        pnSituacion.Tag = vSitCabecera
                        CGrid.Text(sv.Value, vCSit) = eEstadoPedidosClientes.Pendiente  'PENDIENTE
                        CGrid.Text(sv.Value, vCX) = "0"
                        Rango = Grid.GetCellRange(sv.Value, 0)
                        Rango.Style = StyloGris
                        sbGrabarAccionUsuario(Name, "Línea servida desmarcada.", vCodOper, "[Ref=" & CGrid.Text(sv.Value, vCRef) & "][Id=" & CGrid.Text(sv.Value, vCId) & "]")
                    End If
                End If
            End If

            sbTextoEstado()
        End If

        aAlfG(vIdxRef).Focus()

    End Sub

    Private Sub Grid_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Grid.MouseMove

        Select Case Grid.MouseCol
            Case 0
                Select Case Grid.get_TextMatrix(Grid.MouseRow, vCSit).ToString
                    Case eEstadoPedidosClientes.Pendiente  'Línea PENDIENTE
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Pendiente, Grid)

                    Case eEstadoPedidosClientes.Servido  'Línea SERVIDA
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Servido, Grid)

                    Case eEstadoPedidosClientes.Anulado  'Línea ANULADA
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Anulado, Grid)

                    Case eEstadoPedidosClientes.Fabricacion   'Línea EN FABRICACION
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Fabricacion, Grid)

                    Case eEstadoPedidosClientes.Preparado    'Línea PREPARADA
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Preparado, Grid)

                    Case eEstadoPedidosClientes.Expedicion 'EN EXPEDICION
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Expedicion, Grid)

                    Case eEstadoPedidosClientes.Fabricando  'FABRICANDO
                        ToolTip1.Show(strDescripcionesEstadosPedidosClientes.Fabricando, Grid)
                End Select



            Case vCX
                If Grid.MouseRow = 0 Then
                    ToolTip1.Show(" Marcar línea como << SERVIDA >>", Grid)
                End If



            Case Else
                ToolTip1.Hide(Grid)
        End Select

    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged

        Try

            CGrid.MueveScroll()
            If vCargandoGrid = True Then Exit Sub

            '---- (se quita de aquí porque relentiza mucho la lectura. Se pone botón para consultar.) ---- 'D1-162
            'sbCargaDatosArticulo(CGrid.Text(sv.Value, vCRef))
            sbLimpiarArticulo(False)

            sbInfoLinea()   'D2-240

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
        ' If fnCamposObligatoriosOK(Me, aNum(vIndice).hWnd, aNum(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "pnSituacion"

    Private Sub pnSituacion_TextChanged(sender As Object, e As System.EventArgs) Handles pnSituacion.TextChanged

        If IsNothing(pnSituacion.Tag) = True Then pnSituacion.Tag = ""

        sbColorEstado()

    End Sub

#End Region

#Region "pnDatosCliente"
    Private Sub pnDatosCliente_Boton_OnClick(sender As Object, e As EventArgs) Handles pnDatosCliente.Boton_OnClick

        pnDatosCliente.Left = pnDatosCliente.Width * -1

        '---- DIRECCION ENTREGA --------------------------
        '   Razon Social           Direccion               C.P.                 Poblacion           Provincia
        vDatosEntrega = (aAlf(12).Text & "|" & aAlf(14).Text & "|" & aAlf(15).Text & "|" & aAlf(16).Text & "|" & aAlf(10).Text).ToString.Split("|")
        aAlf(6).Text = vDatosEntrega(0)
        '-------------------------------------------------

        aAlf(2).Focus()

    End Sub

#End Region

#Region "Info Facturación"

    Private Sub pnInfoFac_Boton_OnClick(sender As Object, e As EventArgs) Handles pnInfoFac.Boton_OnClick

        'pnInfoFac.Left = pnDatosCliente.Width * -1
        pnInfoFac.Visible = False
        aBtn(3).Visible = True

    End Sub


#End Region

    '=======================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStkPR, iDPPro, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStkPS, iDPCli, Me.Name) = False Then Exit Function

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
                If lsTablas(iCPCli).GetEqual("Numero='" & vNumInterno & "'") = True Then
                    aAlf(0).Tag = lsTablas(iCPCli).Fila("Id").ToString
                    lsTablas(iCPCli).GetDirect(SDbl(aAlf(0).Tag))
                    If lsTablas(iCPCli).Fila("Cliente") <> aAlf(3).Text Then vActualizarProveedor = True
                Else
                    pnSituacion.Tag = SDbl(eEstadoPedidosClientes.Pendiente).ToString
                    lsTablas(iCPCli).AddNew()
                End If
            Else
                lsTablas(iCPCli).GetDirect(SDbl(aAlf(0).Tag))
                If lsTablas(iCPCli).Fila("Cliente") <> aAlf(3).Text Then vActualizarProveedor = True
            End If

            lsTablas(iCPCli).Fila("Serie") = aAlf(0).Text
            lsTablas(iCPCli).Fila("Numero") = vNumInterno
            lsTablas(iCPCli).Fila("Año") = aAlf(8).Text
            lsTablas(iCPCli).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iCPCli).Fila("Situacion") = pnSituacion.Tag '0=PENDIENTE / 1=SERVIDO / 2=ANULADO / 3=EN FABRICACION / 4=PREPARADO / 5=EN EXPEDICION
            lsTablas(iCPCli).Fila("Cliente") = aAlf(3).Text

            '---- datos de cliente de plataforma --------------------------
            lsTablas(iCPCli).Fila("NombreCli") = aAlf(12).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("RazonCli") = aAlf(13).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("DireccionCli") = aAlf(14).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("CPCli") = aAlf(15).Text
            lsTablas(iCPCli).Fila("PoblacionCli") = aAlf(16).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("ProvinciaCli") = aAlf(10).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("NIFCli") = aAlf(11).Text
            lsTablas(iCPCli).Fila("TelefonoCli") = aAlf(17).Text
            lsTablas(iCPCli).Fila("Pais") = aCbo(2).SelectedValue
            lsTablas(iCPCli).Fila("UsarIvaPais") = chkIvaPais.Checked
            '--------------------------------------------------------------

            lsTablas(iCPCli).Fila("TramitadoPor") = aAlf(4).Text
            lsTablas(iCPCli).Fila("MedioEnvio") = vValorEnvio.Items(aCbo(0).SelectedIndex)
            lsTablas(iCPCli).Fila("FormaPago") = aAlf(2).Text
            lsTablas(iCPCli).Fila("AgenciaTransporte") = aAlf(5).Text
            lsTablas(iCPCli).Fila("FechaEntrega") = IIf(fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) = 0, fnValidaFecha(DateAdd("d", 1, Now.Date), SentidoFecha.F_Grabar), fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar))
            lsTablas(iCPCli).Fila("LugarEntrega") = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("DirEntrega") = fnLeft(vDatosEntrega(1), 50).Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("CPEntrega") = fnLeft(vDatosEntrega(2), 7)
            lsTablas(iCPCli).Fila("PobEntrega") = fnLeft(vDatosEntrega(3), 50).Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("ProvEntrega") = fnLeft(vDatosEntrega(4), 40).Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("TipoPortes") = vValorPortes.Items(aCbo(1).SelectedIndex)
            lsTablas(iCPCli).Fila("Persona_Contacto") = aAlf(7).Text.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCPCli).Fila("Su_Pedido") = aAlf(9).Text
            lsTablas(iCPCli).Fila("Observaciones") = aMul(0).Text
            If SDbl(aAlf(0).Tag) = 0 Then
                lsTablas(iCPCli).Fila("Hora") = Now.ToString("HH:mm")
                lsTablas(iCPCli).Fila("Fecha1Entrega") = 0
                lsTablas(iCPCli).Fila("FechaUltEntrega") = 0
                lsTablas(iCPCli).Fila("Expidiendo") = ""
                lsTablas(iCPCli).Fila("NReparacion") = ""
                aAlf(0).Tag = lsTablas(iCPCli).Insert(True)
            Else
                lsTablas(iCPCli).Update()
            End If

            If lsTablas(iCPCli).Status <> 0 Then
                sbERRORES(lsTablas(iCPCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Function
            Else
                fnGrabarCabecera = True

                If pActualizarNumerador = False Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPCli).Tabla & " grabado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                Else
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPCli).Tabla & " grabado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Año=" & aAlf(8).Text & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
                End If



                '---- Comprobar si se modifico el Cliente de cabecera, para actualizar las lineas -------------
                If vActualizarProveedor = True Then
                    sbActualizarClienteDetalle()
                End If
                '------------------------------------------------------------------------------------------------



                '==============================================================================================================
                'GRABAR SI EL CLIENTE ES DE PLATAFORMA
                '==============================================================================================================
                Try
                    If aBtn(0).Visible = True Then 'cliente plataforma
                        Dim vRegCli99999 As DataRow
                        Dim vFiltro As String = ""

                        If aAlf(11).Text.Trim <> "" Then
                            vFiltro = "nif='" & aAlf(11).Text.Trim & "'"
                        Else
                            vFiltro = "Nombre='" & aAlf(12).Text.Trim & "'"
                        End If

                        Dim vSQL As String = "select id from " & lsTablas(iClie99999).Tabla_Parseada & " where " & vFiltro
                        vRegCli99999 = lsTablas(iClie99999).LeerRegistro_GetRow(vSQL)

                        If IsNothing(vRegCli99999) = True Then
                            With vRegistroCliente99999
                                .NIF = aAlf(11).Text.Trim
                                .Nombre = aAlf(12).Text.Trim.Replace("'", "").Replace(Chr(34), "")
                                .RazonSocial = aAlf(13).Text.Replace("'", "").Replace(Chr(34), "")
                                .Direccion = aAlf(14).Text.Replace("'", "").Replace(Chr(34), "")
                                .CP = aAlf(15).Text
                                .Poblacion = aAlf(16).Text.Replace("'", "").Replace(Chr(34), "")
                                .Provincia = aAlf(10).Text.Replace("'", "").Replace(Chr(34), "")
                                .Telefono = aAlf(17).Text
                            End With

                            fnINSERT_Cliente99999(vRegistroCliente99999)
                        Else
                            Dim vSET As String = "Nif='" & aAlf(11).Text.Trim & "'," &
                                             "Nombre='" & aAlf(12).Text.Trim.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "RazonSocial='" & aAlf(13).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "Direccion='" & aAlf(14).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "CP='" & aAlf(15).Text & "'," &
                                             "Poblacion='" & aAlf(16).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "Provincia='" & aAlf(10).Text.Replace("'", "").Replace(Chr(34), "") & "'," &
                                             "Telefono='" & aAlf(17).Text & "'" &
                                     " WHERE " & vFiltro

                            fnUPDATE_Registro(iClie99999, vSET)
                        End If

                        vRegCli99999 = Nothing
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando cliente Plataforma][Codigo=" & aAlf(3).Text & "] - " & ex.ToString)
                End Try
                '==============================================================================================================
            End If

            If pActualizarNumerador = True And IsNumeric(vNumInterno) = False Then sbActualizarNumeradorInterno()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'Grabar línea
    Private Sub fnGrabarLinea()
        Dim vReordena As Boolean = False
        Dim vExisteLinea As Boolean = False
        Dim vFinReordena As Integer
        Dim vIVA As Double = 0
        Dim vREC As Double = 0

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

            If vNumInterno = "" Then vNumInterno = "_" & Strings.Right(Now.ToString("HHmmssf"), 5)

            vExisteLinea = lsTablas(iDPCli).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' And año='" & aAlf(8).Text & "' AND Linea=" & vNLinea)

            If vExisteLinea And vReordena Then 'REORDENAR LINEAS
                vFinReordena = Int(vNLinea / 100 + 1) * 100
                If lsTablas(0).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET Linea=Linea+1 WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' And Año='" & aAlf(8).Text & "' AND Linea>=" & vNLinea & " AND Linea<" & vFinReordena) = False Then
                    MsgBox("Error al insertar línea: " & lsTablas(0).ErrorMsg, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(0), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    vExisteLinea = False

                    ' *************************************************************************************** 'D1-232
                    ' Mod 16/01/2019. Se añade esto porque al reordenar si se inserto en la primera linea
                    ' Reordenaba pero no actualizaba la grid con el nuevo numero de linea.
                    ' Si se pasaba con intro la siguiente linea. Como tenia en la grid el numero anterior.
                    ' Grabab los mismos datos en la linea insertada.
                    ' ***************************************************************************************
                    For i As Short = sv.Value To Grid.Rows - 1
                        If CGrid.Value(i, vCNLin) = 0 Then Exit For
                        If CGrid.Value(i, vCNLin) >= vFinReordena Then Exit For
                        CGrid.Text(i, vCNLin) = CGrid.Value(i, vCNLin) + 1
                    Next
                    ' ***************************************************************************************
                End If
            End If
            '==========================================================================



            '==========================================================================
            'GRABAR LA LINEA
            '==========================================================================
            If vExisteLinea = False Then
                lsTablas(iDPCli).AddNew()
            Else
                lsTablas(iDPCli).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "' AND Linea=" & vNLinea)
            End If

            lsTablas(iDPCli).Fila("Serie") = aAlf(0).Text
            lsTablas(iDPCli).Fila("Numero") = vNumInterno
            lsTablas(iDPCli).Fila("Año") = aAlf(8).Text
            lsTablas(iDPCli).Fila("Linea") = vNLinea
            lsTablas(iDPCli).Fila("Referencia") = CGrid.Text(sv.Value - 1, vCRef)
            lsTablas(iDPCli).Fila("Descripcion") = CGrid.Text(sv.Value - 1, vCDes)
            lsTablas(iDPCli).Fila("unidades") = CGrid.Value(sv.Value - 1, vCUni)
            lsTablas(iDPCli).Fila("Precio") = CGrid.Value(sv.Value - 1, vCPre)
            lsTablas(iDPCli).Fila("Dto") = CGrid.Value(sv.Value - 1, vCDt)
            lsTablas(iDPCli).Fila("Dto2") = CGrid.Value(sv.Value - 1, vCDt2)
            lsTablas(iDPCli).Fila("Dto3") = CGrid.Value(sv.Value - 1, vCDt3)
            lsTablas(iDPCli).Fila("TotalLinea") = CGrid.Value(sv.Value - 1, vCTot)
            lsTablas(iDPCli).Fila("UniEntre") = CGrid.Value(sv.Value - 1, vCUEnt)
            lsTablas(iDPCli).Fila("Fecha1Entre") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCF1Ent), SentidoFecha.F_Grabar)
            lsTablas(iDPCli).Fila("FechaUltEntre") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCFUEnt), SentidoFecha.F_Grabar)
            lsTablas(iDPCli).Fila("CantPrep") = CGrid.Value(sv.Value - 1, vCUPrep)
            lsTablas(iDPCli).Fila("Cliente") = aAlf(3).Text
            lsTablas(iDPCli).Fila("NReparacion") = aAlf(1).Tag

            If vClieRec = "0" Then
                lsTablas(iDPCli).Fila("PIVA") = 0 '%IVA
                lsTablas(iDPCli).Fila("PREC") = 0 '%REC
            Else
                If vClieRec = "S" Then
                    vIVA = SDbl(aAlfG(vIdxRef).Tag)
                    vREC = SDbl(aAlfG(vIdxRef).Tag1)
                    lsTablas(iDPCli).Fila("PIVA") = vIVA '%IVA
                    lsTablas(iDPCli).Fila("PREC") = vREC  '%REC
                Else
                    vIVA = SDbl(aAlfG(vIdxRef).Tag)
                    lsTablas(iDPCli).Fila("PIVA") = vIVA '%IVA
                    lsTablas(iDPCli).Fila("PREC") = 0 '%REC
                End If
            End If

            If vExisteLinea = False Then
                lsTablas(iDPCli).Fila("Situacion") = "0" '0=PENDIENTE / 1=SERVIDO / 2=ANULADO / 3=EN CURSO / 4=PREPARADO
                vPosition = lsTablas(iDPCli).Insert(True)
                Grid.set_TextMatrix(sv.Value - 1, vCId, vPosition)
            Else
                lsTablas(iDPCli).Update()
            End If

            If lsTablas(iDPCli).Status <> 0 Then
                vNLinea = 0
                sbERRORES(lsTablas(iDPCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

            Grid.set_TextMatrix(sv.Value - 1, vCNLin, vNLinea) 'Nº orden linea
            Grid.set_TextMatrix(sv.Value - 1, vCIVA, vIVA) '%IVA
            Grid.set_TextMatrix(sv.Value - 1, vCRec, vREC) '%REC

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        sbCalculaTotalPedido()

    End Sub

    Public Function fnTextoFechaEntrega(pFecha As String) As String
        'DEVUELVE TEXTO 'HOY', 'MAÑANA', 'LUNES', ETC... 

        fnTextoFechaEntrega = ""

        If IsDate(pFecha) = False Then Exit Function

        Dim vDias As Short = DateDiff("d", Now.Date, pFecha)

        Select Case vDias
            Case 0 'hoy
                fnTextoFechaEntrega = "Hoy"

            Case 1 'ayer
                fnTextoFechaEntrega = "Mañana"

            Case Else 'nombre día
                fnTextoFechaEntrega = fnNombreDia(pFecha, "dddd")
        End Select
        '---------------------------------------------------------------------------------                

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
                    vNumerador = (lsTablas(iNDocE).Fila("UltNumPCli") + 1).ToString.PadLeft(6, "0")
                    If aAlf(1).Text >= vNumerador Then 'si el numerador introducido por el usuario es mayor que el que toca, se pone actualiza el numerador con el introducido por el usuario
                        vNumerador = aAlf(1).Text
                    End If

                    '---- Comprobar si existe documento con el nuevo numerador --------------------
                    Do Until IsNothing(lsTablas(iCPCli).LeerRegistro_GetRow(lsTablas(iCPCli).Tabla_Parseada, "Serie='" & aAlf(0).Text & "' AND Numero='" & vNumerador & "' AND Año='" & aAlf(8).Text & "'"))
                        vNumerador = vNumerador + 1
                    Loop
                    '------------------------------------------------------------------------------

                    lsTablas(iNDocE).Fila("UltNumPCli") = vNumerador
                    lsTablas(iNDocE).Update()
                    If lsTablas(iNDocE).Status <> 0 Then
                        sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Else
                        aAlf(1).Text = vNumerador
                    End If
                Else
                    If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                        sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & aAlf(0).Text & "]")
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'ACTUALIZAR EL CLIENTE EN LAS LINEAS DEL DETALLE
    Private Sub sbActualizarClienteDetalle()

        Try
            If lsTablas(iDPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET Cliente='" & aAlf(3).Text & "' WHERE serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "'") = False Then
                MsgBox("Error al actualizar el Cliente en detalle del pedido." & vbCrLf & lsTablas(iDPCli).ErrorMsg, MsgBoxStyle.Critical)
                sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbAnterior()

        Try
            If lsTablas(iCPCli).TotalRecords = 0 Then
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
                lsTablas(iCPCli).MoveLast()
            Else
                lsTablas(iCPCli).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCPCli).MovePrevious()
            End If

            If lsTablas(iCPCli).Status <> 0 And lsTablas(iCPCli).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            Select Case SDbl(pnSituacion.Tag)
                Case eEstadoPedidosClientes.Servido  'SERVIDO
                    MsgBox("No se puede eliminar un pedido '" & strDescripcionesEstadosPedidosClientes.Servido & "'.", MsgBoxStyle.Information)
                    aAlf(3).Focus()
                    Exit Sub

                Case eEstadoPedidosClientes.Anulado  'ANULADO
                    MsgBox("No se puede eliminar un pedido '" & strDescripcionesEstadosPedidosClientes.Anulado & "'.", MsgBoxStyle.Information)
                    aAlf(3).Focus()
                    Exit Sub
            End Select
            '=========================================================================================

            If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                aAlf(3).Focus()
                Exit Sub
            End If

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(3).Focus()
                Exit Sub
            End If



            '---- ELIMINAR Pedido ----------------------------------            
            'lsTablas(iCPCli).GetDirect(SDbl(aAlf(0).Tag))
            'lsTablas(iCPCli).Delete()
            Try
                If lsTablas(iCPCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCPCli).Tabla_Parseada & " WHERE ID=" & SDbl(aAlf(0).Tag)) = False Then
                    sbERRORES(lsTablas(iCPCli), Name, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Else
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCPCli).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]")
                    'Eliminar líneas
                    If lsTablas(iDPCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Año='" & aAlf(8).Text & "'") = True Then
                        sbGrabarAccionUsuario(Name, "Detalle de pedido de cliente eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]")
                    Else
                        MsgBox("Error al eliminar las líneas del pedido." & vbCrLf & lsTablas(iDPCli).ErrorDesc, MsgBoxStyle.Critical)
                        sbERRORES(lsTablas(iDPCli), Name, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Eliminar pedido] - " & ex.ToString)
            End Try
            '-------------------------------------------------------

            '---- Desvincular NSeries ---------------------------------
            Try
                If fnActualizarAsignacionNSerie("NPedido='', LPedido='0'", "NPedido='" & aAlf(8).Text & aAlf(0).Text & vNumInterno & "'") = False Then
                    sbGrabarSicoLog(Name, "Error al desvincular Nº serie.")
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Desvincular NSeries] - " & ex.ToString)
            End Try
            '----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aAlf(0).Focus()

    End Sub

    Private Sub sbCargaDatosArticulo(pReferencia As String)

        Try

            If pReferencia.ToUpper = "NR" Or pReferencia = "." Or pReferencia = "" Then
                sbLimpiarArticulo(False)
            Else
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & pReferencia & "'")
                If IsNothing(vRegArt) = False Then
                    '---- Información del articulo --------------------------------                    
                    sbLeerUltimosPrecios(pReferencia) 'leer ultimos precios

                    'aNum(2).Value = fnDameStock(pReferencia) 'stock actual de todos los almacenes
                    aNum(2).Value = fnDameStock(pReferencia, vConfig.AlmacenDef, True) 'stock actual (solo almacen por defecto)
                    aNum(3).Value = fnPendienteRecibir(pReferencia) 'Stock pendiente de recibir
                    aNum(4).Value = fnPendienteServir(pReferencia) 'Stock pendiente de Servir
                    aNum(8).Value = fnPendienteFabricar(pReferencia) 'stock pendinte de fabricar
                    aNum(9).Value = fnReservadoFabricacion(pReferencia) 'stock reservado para fabricacion
                    aNum(5).Value = aNum(2).Value + aNum(3).Value - aNum(4).Value + aNum(8).Value - aNum(9).Value   'stock virtual = Actual + Pen.Recibir - Pen.Servir + Pen.Fabricar - Reservado.Fabricacion
                    aNum(6).Value = fnPuntoPedido(pReferencia) 'Punto Pedido            
                    '--------------------------------------------------------------
                Else
                    sbLimpiarArticulo(False)
                End If

                sbInfoLinea() 'D2-240
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbInfoLinea()

        Try

            '---- Información de la línea -------------------------------------------------
            aNum(7).Value = CGrid.Value(sv.Value, vCUPrep) 'cantidad preparada (la cantidad preparada de productos con Nserie debería de leerse de la tabla maestro, pero relentizaría demasiado)
            aNum(1).Value = CGrid.Value(sv.Value, vCUEnt) 'unidades entregadas                
            pnFec1RecLin.Text = CGrid.Text(sv.Value, vCF1Ent) 'fecha 1ª entrega
            pnFecUltRecLin.Text = CGrid.Text(sv.Value, vCFUEnt) 'fecha ultima entrega
            '------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub


    Private Sub sbColorEstado()

        If vLoad = True Then Exit Sub

        Try

            Select Case SDbl(pnSituacion.Tag)
                Case eEstadoPedidosClientes.Pendiente  'PENDIENTE 
                    pnSituacion.ForeColor = StyloLight.ForeColor ' Color.Black

                Case eEstadoPedidosClientes.Servido  'SERVIDO 
                    pnSituacion.ForeColor = StyloVerde.BackColor  ' Color.Green

                Case eEstadoPedidosClientes.Anulado  'ANULADO
                    pnSituacion.ForeColor = StyloRojo.BackColor  ' Color.FromArgb(192, 0, 0)

                Case eEstadoPedidosClientes.Fabricacion   'EN FABRICACION
                    pnSituacion.ForeColor = StyloNaranja.BackColor  '  Color.FromArgb(255, 128, 0) '(Naranja)                    

                Case eEstadoPedidosClientes.Preparado  'PREPARADO 
                    pnSituacion.ForeColor = StyloAzul.BackColor  ' Color.Blue

                Case eEstadoPedidosClientes.Expedicion 'EN EXPEDICION
                    pnSituacion.ForeColor = StyloAzulClaro.BackColor '  Color.FromArgb(0, 192, 192) '(Azul claro)

                Case eEstadoPedidosClientes.Fabricando 'FABRICANDO
                    pnSituacion.ForeColor = StyloAmarillo.BackColor   '  Color.FromArgb(192, 192, 0)'(Amarillo)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()
        Dim vDigitosRef As String = vConfig.vDisgitosReferencia.ToString + 2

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
            CGrid.CtrlCheck = aChkG

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0
            CGrid.PrimerCheck = 0

            Dim vNLineas As Integer = Int((pnMedio.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                     1          2         3       4       5       6       7     8     9    10     11         12             13          14          15   16      17            18         19    20
            CGrid.Titulos = "Referencia|Descripción|Unidades|Precio| %Dt.1 | %Dt.2 | %Dt.3 |Total| X |Stock|Situacion|Uni.Entregadas|Fecha1Entre|FechaUltEntre|NLinea|Id|ModDescripcion|Can.Preparadas|IVA%|%Rec.Eq"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                                       1               2 3 4 5 6 7 8 9 0
            CGrid.NumCar = vDigitosRef.ToString.PadLeft(2, "0") & "500810050505100101"
            'CGrid.NumCar = "205020022512121201"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2                         3                                             4                         5 6 7                     8                            9 0                        
            CGrid.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0") & "020202" & vDecimales.Venta.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                1234567890
            CGrid.Alinear = "0011111122"
            CGrid.AlinearCab = "2222222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  1234567890
            CGrid.TipoCampo = "AANNNNNNCC"


            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 21
            CGrid.ColInvisible = 11

            CGrid.Config_Grid()

            aChkG(IdxStk).Visible = False

            CGrid.ListaDeImagenes(vCX, imageList1)
            CGrid.ListaDeImagenes(vCStk, imgStock)

            'StyloLight = Grid.Styles.Add("White")
            'StyloGris = Grid.Styles.Add("Gris")
            'StyloVerde = Grid.Styles.Add("Verde")
            'StyloRojo = Grid.Styles.Add("Rojo")
            'StyloAmarillo = Grid.Styles.Add("Amarillo")
            'StyloAzul = Grid.Styles.Add("Azul")
            'StyloNaranja = Grid.Styles.Add("Naranja")

            'sbInicializarColoresEstado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        '---- colocar panel de ultimos precios -----------------------
        GroupUltPrecios.Top = (Grid.Top + Grid.Height) - GroupUltPrecios.Height
        GroupUltPrecios.Left = Grid.Left + Grid.Width + sv.Width + 5
        '-------------------------------------------------------------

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

            If vConfig.UltimosPrecios > CGridUP.NumLineas - 1 Then 'Controlar scroll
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

    Private Sub sbConfiguraTitulosGrid_DocFac()

        Try

            sbInicializacionGrid(CGridDocFac)

            CGridDocFac.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridDocFac.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridDocFac.Tabla = GDocFac
            CGridDocFac.Forma = Me
            CGridDocFac.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                         0      1    
            CGridDocFac.Titulos = "Albarán|Factura"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                       0  1
            CGridDocFac.NumCar = "015015"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                         0 1
            CGridDocFac.Decimales = "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01
            CGridDocFac.Alinear = "22"
            CGridDocFac.AlinearCab = "22"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01
            CGridDocFac.TipoCampo = "AA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDocFac.NumCol = 2
            CGridDocFac.ColInvisible = 0

            CGridDocFac.Config_Grid()

            GDocFac.ExtendLastCol = True
            GDocFac.ScrollBars = ScrollBars.Vertical

            'CGrid.ListaDeImagenes(vCSel, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.ScrollBars = ScrollBars.Vertical

            'Grid.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()
        Dim vValorado As Boolean = False

        vGrabar = True

        Try

            '=========================================================================================
            'COMPROBAR SITUACION DEL PEDIDO
            '(solo se permite modificar si la situación es "PENDIENTE")
            '=========================================================================================
            If IsNumeric(aAlf(0).Tag) = True Then 'comprobar si esta grabado
                If SDbl(pnSituacion.Tag) <> eEstadoPedidosClientes.Pendiente And SDbl(pnSituacion.Tag) <> eEstadoPedidosClientes.Expedicion Then
                    If MsgBox("No se puede modificar un pedido con situación '" & pnSituacion.Text & "'." & vbCrLf & vbCrLf & "¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        If fnDialogoSeleccionaImpresora(vNMenu, vAMenu, , aNum(0).Value) = True Then
                            sbImprimirPedido()
                        End If
                    End If

                    aAlfG(0).Focus()
                    Exit Sub
                End If
            End If
            '=========================================================================================



            If vGrabar = True Then
                If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                    aAlf(3).Focus()
                    Exit Sub
                End If

                '=========================================================================================
                'COMPROBAR DEMO 
                '=========================================================================================
                If vNumeroLicencia = "DEMO" Then
                    If lsTablas(iCPCli).TotalRecords >= vRegistrosDEMO Then
                        MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                End If
                '=========================================================================================

                If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                '===========================================================================================================
                'GRABAR CABECERA
                '===========================================================================================================
                fnGrabarCabecera(True)
                '===========================================================================================================

            Else ' Vuelvo a Leer la Cabecera para poner los datos originales
                lsTablas(iCPCli).GetDirect(SDbl(aAlf(0).Tag))
                SbLeercabecera()
            End If
            '===========================================================================================================



            '===========================================================================================================
            'GRABAR ARCHIVO DOCUMENTAL
            '===========================================================================================================
            '#viejo#######################################################
            'If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" And vConfig.vPdfPedCli = True Then
            '    Dim vTiempoDoc As Single = 0

            '    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL, aNum(0).Value) = True Then

            '        sbMostrarMensaje("Archivo Documental", "Generando Archivo Documental")

            '        sbImprimirPedido(True)

            '        '---- Comprobar si ya esta generado el archivo -------------------------
            '        Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
            '            Threading.Thread.Sleep(1000)
            '            vTiempoDoc = vTiempoDoc + 1
            '        Loop
            '        '-----------------------------------------------------------------------

            '        Try
            '            IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.PedidosClientes & "\" & vNombreDoc & ".pdf", True)
            '        Catch ex As Exception
            '            sbOnERROR(Name, ex.ToString)
            '        End Try

            '        IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

            '        sbGraba_Gestion_Documental(aAlf(3).Text, pnDesProveedor.Text, "PC", fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), vNombreDoc, "Pedido")

            '        sbOcultarMensaje(Me)
            '    End If
            'End If
            '#viejo#######################################################



            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" And vRutaArchivoDocumental.PdfPedClientes = True Then
                If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo documental...", False)

                    sbImprimirPedido(True)

                    '---- Comprobar si ya esta generado el archivo -------------------------
                    Dim vTiempoDoc As Short = 0
                    Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                        Threading.Thread.Sleep(1000)
                        vTiempoDoc = vTiempoDoc + 1
                    Loop
                    '-----------------------------------------------------------------------

                    Try
                        vArchDocu.GrabarArchivoDocumental(vArchDocu.NombreArchivoPedidosClientes(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", aFec(0).Text, aAlf(8).Text, aAlf(0).Text, aAlf(1).Text, aAlf(3).Text), vArchDocu.eTipoCarpeta.PedidosClientes)
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando archivo documental] - " & ex.ToString)
                    End Try

                    sbMostrarMensaje(eTipoMensaje.Info, False)
                End If
            End If
            '===========================================================================================================



            '===========================================================================================================
            'IMPRIMIR DOCUMENTO
            '===========================================================================================================
            If MsgBox("¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If fnDialogoSeleccionaImpresora(vNMenu, vAMenu, , aNum(0).Value) = True Then
                    sbImprimirPedido()
                End If
            End If
            '===========================================================================================================

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirPedido(Optional vEmail As Boolean = False)
        Dim vTotalPedido As Double = 0

        Try

            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            Dim print As New Informes.Impresos.clsImprimir()
            print.Inicializar() '-INICIALIZAR EL OBJETO
            print.CargaImpreso(strDocumentos.DOC_PEDIDO_CLIENTES, False)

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
                'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono
                If vRegCli("plataforma") = False Then
                    vVariableImpresion = aAlf(3).Text & "|" & vRegCli("NombreComercial") & "|" & vRegCli("RazonSocial") & "|" & vRegCli("Direccion") & "|" & vRegCli("CP") & "|" & vRegCli("Poblacion") & "|" & vRegCli("Provincia") & "|" & vRegCli("NIF") & "|" & vRegCli("Telefono")
                Else
                    vVariableImpresion = aAlf(3).Text & "|" & aAlf(12).Text & "|" & aAlf(13).Text & "|" & aAlf(14).Text & "|" & aAlf(15).Text & "|" & aAlf(16).Text & "|" & aAlf(10).Text & "|" & aAlf(11).Text & "|" & aAlf(17).Text
                End If

                print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DETALLE
                '=========================================================================================
                'Pos|Referencia|Descripcion|Unidades|Precio|%Dto.1|%Dto.2|%Dto.3|Total linea

                vPosi = 0
                vTotalPedido = 0

                For i As Short = 1 To sv.Maximum - 1
                    If CGrid.Text(i, vCRef) = "." Then
                        vVariableImpresion = "||" & CGrid.Text(i, vCDes) & "||||||"
                    Else
                        vPosi = vPosi + 1
                        vVariableImpresion = vPosi.ToString.PadLeft(3, "0")

                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCDes) 'referencia | descripcion

                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCUni) 'unidades                        

                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPre) 'precio

                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt) '%dto.
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt2) '%dto.
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt3) '%dto.

                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCTot) 'total linea

                        vTotalPedido = vTotalPedido + CGrid.Value(i, vCTot)
                    End If

                    print.ImprimeGrupo("Detalle", vVariableImpresion)
                Next
                '=========================================================================================



                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                'Hoja|Fecha|Nº Pedido|Forma de Pago|Tramitado por|Agencia Transporte|Fecha Prev Entrega|Lugar Entrega|Direccion Entrega|CP Entrega|Poblacion Entrega|Provincia Entrega|Persona contacto|Su pedido|Observaciones|Sub Total|Total IVA|Total Pedido

                vVariableImpresion = "0" & "|" & aFec(0).Text & "|" & aAlf(0).Text & "-" & pnSerie.Text & "/" & aAlf(1).Text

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

                'Fecha entrega
                If fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) = 0 Then
                    vVariableImpresion = vVariableImpresion & "|"
                Else
                    vVariableImpresion = vVariableImpresion & "|" & aFec(1).Text & " (" & fnNombreDia(aFec(1).Text, "dddd") & ")"
                End If

                'Datos entrega
                vVariableImpresion = vVariableImpresion & "|" & vDatosEntrega(0) & "|" & vDatosEntrega(1) & "|" & vDatosEntrega(2) & "|" & vDatosEntrega(3) & "|" & vDatosEntrega(4) & "|" & aAlf(7).Text & "|" & aAlf(9).Text

                'observaciones|Sub Total|Total IVA|Total Pedido
                'vVariableImpresion = vVariableImpresion & "|" & aMul(0).Text & "|" & Format(vTotalPedido, "#,##0.00")
                vVariableImpresion = vVariableImpresion & "|" & aMul(0).Text & "|" & aNum(10).Text & "|" & aNum(11).Text & "|" & aNum(12).Text

                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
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
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerCabecera()

        Try
            bLeyendo = True

            '---- INFO FACTURACION -----------
            CGridDocFac.Borra_Grid()
            pnInfoFac.Visible = False
            aBtn(3).Visible = True
            '---------------------------------

            PnOpciones.Visible = True
            MarcaPedido.Visible = True
            CerrarPedido.Visible = True

            '============================================================================================================
            'LEER CABECERA
            '============================================================================================================
            aAlf(0).Tag = lsTablas(iCPCli).Fila("id").ToString
            aAlf(0).Text = lsTablas(iCPCli).Fila("Serie").ToString
            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
            End If
            aAlf(1).Text = lsTablas(iCPCli).Fila("Numero").ToString
            vNumInterno = aAlf(1).Text
            aAlf(1).Tag = lsTablas(iCPCli).Fila("NReparacion").ToString 'nº reparacion
            aAlf(8).Text = lsTablas(iCPCli).Fila("año").ToString
            aFec(0).Text = fnValidaFecha(lsTablas(iCPCli).Fila("Fecha"), SentidoFecha.F_Leer)
            pnSituacion.Tag = lsTablas(iCPCli).Fila("situacion").ToString


            'sbCargarIVAS(aFec(0).Text)



            sbTextoEstado()

            aAlf(3).Text = lsTablas(iCPCli).Fila("Cliente").ToString
            pnDesProveedor.Tag = aAlf(3).Text 'para no volver a leer los datos de cliente si no se modifica el codigo
            aNum(7).Text = "" : aNum(1).Text = "" : aAlf(3).Tag = ""
            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "Codigo='" & aAlf(3).Text & "'")
            If IsNothing(vRegCli) = False Then
                pnDesProveedor.Text = vRegCli("NombreComercial")

                vClieRec = vRegCli("RecEq") ' Eduardo pq al ller el pedido calcalcular el total, si no tenia iva el cliente lo ponia igual
                aAlf(3).Tag = vRegCli("Id")
                If vRegCli("ClientePrecios").ToString.Trim <> "" Then
                    vCodCliDtoRef = vRegCli("ClientePrecios")
                Else
                    vCodCliDtoRef = aAlf(3).Text
                End If

                If vRegCli("Plataforma") = True Then
                    aBtn(0).Visible = True
                    '---- D1-138 -----
                    'aAlf(10).Text = lsTablas(iCPCli).Fila("ProvinciaCli")
                    'aAlf(11).Text = lsTablas(iCPCli).Fila("NIFCli")
                    'aAlf(12).Text = lsTablas(iCPCli).Fila("NombreCli")
                    'aAlf(13).Text = lsTablas(iCPCli).Fila("RazonCli")
                    'aAlf(14).Text = lsTablas(iCPCli).Fila("DireccionCli")
                    'aAlf(15).Text = lsTablas(iCPCli).Fila("CPCli")
                    'aAlf(16).Text = lsTablas(iCPCli).Fila("PoblacionCli")
                    '-------------------
                Else
                    aBtn(0).Visible = False
                    '---- D1-138 -----
                    'aAlf(10).Text = ""
                    'aAlf(11).Text = ""
                    'aAlf(12).Text = ""
                    'aAlf(13).Text = ""
                    'aAlf(14).Text = ""
                    'aAlf(15).Text = ""
                    'aAlf(16).Text = ""
                    '-------------------
                End If

                aAlf(10).Text = lsTablas(iCPCli).Fila("ProvinciaCli")
                aAlf(11).Text = lsTablas(iCPCli).Fila("NIFCli")
                aAlf(12).Text = lsTablas(iCPCli).Fila("NombreCli")
                aAlf(13).Text = lsTablas(iCPCli).Fila("RazonCli")
                aAlf(14).Text = lsTablas(iCPCli).Fila("DireccionCli")
                aAlf(15).Text = lsTablas(iCPCli).Fila("CPCli")
                aAlf(16).Text = lsTablas(iCPCli).Fila("PoblacionCli")
                aAlf(17).Text = lsTablas(iCPCli).Fila("TelefonoCli")

                chkIvaPais.Checked = lsTablas(iCPCli).Fila("UsarIvaPais")
                aCbo(2).SelectedValue = IIf(lsTablas(iCPCli).Fila("Pais").ToString.Trim = "", "ES", lsTablas(iCPCli).Fila("Pais").ToString)
            Else
                pnDesProveedor.Text = "*** CLIENTE NO EXISTE ***"
            End If

            sbRecargarIvaPais()


            aAlf(4).Text = lsTablas(iCPCli).Fila("TramitadoPor").ToString
            pnDesTramitado.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(4).Text & "'")
            aCbo(0).SelectedIndex = vValorEnvio.FindStringExact(lsTablas(iCPCli).Fila("MedioEnvio").ToString)
            aAlf(2).Text = lsTablas(iCPCli).Fila("FormaPago").ToString
            pnDesFormaPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(2).Text & "'")
            aAlf(5).Text = lsTablas(iCPCli).Fila("AgenciaTransporte").ToString
            pnDesAgencia.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & aAlf(5).Text & "'")
            aFec(1).Text = fnValidaFecha(lsTablas(iCPCli).Fila("FechaEntrega"), SentidoFecha.F_Leer)
            If IsDate(aFec(1).Text) = True Then
                lbDesDia.Text = fnNombreDia(aFec(1).Text, "dddd")
            Else
                lbDesDia.Text = ""
            End If
            aAlf(6).Text = lsTablas(iCPCli).Fila("LugarEntrega").ToString
            vDatosEntrega(0) = lsTablas(iCPCli).Fila("LugarEntrega").ToString
            vDatosEntrega(1) = lsTablas(iCPCli).Fila("DirEntrega").ToString
            vDatosEntrega(2) = lsTablas(iCPCli).Fila("CPEntrega").ToString
            vDatosEntrega(3) = lsTablas(iCPCli).Fila("PobEntrega").ToString
            vDatosEntrega(4) = lsTablas(iCPCli).Fila("ProvEntrega").ToString
            aCbo(1).SelectedIndex = vValorPortes.FindStringExact(lsTablas(iCPCli).Fila("TipoPortes").ToString)

            '---- (Se muestran los documentos de facturación) ------------
            'pnFec1Rec.Text = fnValidaFecha(lsTablas(iCPCli).Fila("Fecha1Entrega"), SentidoFecha.F_Leer)
            'pnFecUltRec.Text = fnValidaFecha(lsTablas(iCPCli).Fila("FechaUltEntrega"), SentidoFecha.F_Leer)
            '-------------------------------------------------------------

            aAlf(7).Text = lsTablas(iCPCli).Fila("Persona_Contacto")
            aAlf(9).Text = lsTablas(iCPCli).Fila("Su_Pedido")
            aMul(0).Text = lsTablas(iCPCli).Fila("Observaciones").ToString
            '============================================================================================================

            btnOpciones_09.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_10.Tag = ""
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            If IsNothing(vRegCli) = False Then Leer_Notas_Avisos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        bLeyendo = False

    End Sub

    Private Sub sbLeer()

        Try

            If fnControlBloqueos(iCPCli, aAlf(0).Tag) = True Then Exit Sub

            sbLeerCabecera()

            sbLeerLineas()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

        If aAlfG(vIdxRef).Text = "" Then Exit Sub

        Try

            '---- buscar por Referencia del Cliente ---------------------------------------------------------------------------------
            vRegAux = lsTablas(iRefCli).LeerRegistro_GetRow(lsTablas(iRefCli).Tabla, "cliente='" & vCodCliDtoRef & "' AND RefCliente='" & aAlfG(vIdxRef).Text & "'")
            If IsNothing(vRegAux) = False Then
                aAlfG(vIdxRef).Text = vRegAux("Referencia")
            End If
            '------------------------------------------------------------------------------------------------------------------------            

            '---- buscar referencia del articulo ----------------------------------------------
            vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(vIdxRef).Text & "'")
            If IsNothing(vRegArt) = True Then
                '---- buscar por Código de Barras del articulo -------------------------------------------------------------------------
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "CodBarras='" & aAlfG(vIdxRef).Text & "'")
                '------------------------------------------------------------------------------------------------------------------------                
            End If
            '----------------------------------------------------------------------------------

            If IsNothing(vRegArt) = False Then
                aAlfG(vIdxRef).Text = vRegArt("Referencia")
                aAlfG(vIdxDes).Text = vRegArt("Descripcion")
                sbCargaDatosArticulo(aAlfG(vIdxRef).Text)
                If CGrid.GridATexto(Grid.Row, vCRef) <> aAlfG(vIdxRef).Text Then
                    aAlfG(vIdxDes).Text = vRegArt("Descripcion")
                    aNumG(vIdxPre).Value = vRegArt("PrecioVenta")
                    ' Quitado de aqui pq si se cambia el iva y se pasa por la linea no lo carga y va a 0
                    'aAlfG(vIdxRef).Tag = vIVA(vRegArt("iva")).ToString
                    'aAlfG(vIdxRef).Tag1 = vREC(vRegArt("iva")).ToString

                    '===========================================================================
                    'PONER POR DEFECTO LOS DATOS DE LA ULTIMA VENTA
                    '(Solo para clientes PLATAFORMA)
                    '===========================================================================
                    If IsNothing(vRegCli) = False Then
                        If vRegCli("Plataforma") = True Then
                            If GridUP.Rows > 1 Then
                                If GridUP.get_ValueMatrix(1, vCPreUP) <> 0 Then 'ULTIMO PRECIO
                                    aNumG(vIdxPre).Value = GridUP.get_ValueMatrix(GridUP.Row, vCPreUP)
                                End If
                            End If
                        End If
                    End If
                    '===========================================================================

                    sbLeerPreciosCliente() 'leer descuentos de cliente
                End If
                ' Lo pongo aqui para que lo coja siempre
                aAlfG(vIdxRef).Tag = vIVA(vRegArt("iva")).ToString
                aAlfG(vIdxRef).Tag1 = vREC(vRegArt("iva")).ToString
            Else
                MsgBox("El articulo introducido no existe.", MsgBoxStyle.Exclamation)
                sbLimpiarArticulo(True)
                aAlfG(vIdxRef).Focus()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerLineas()

        Cursor = Cursors.WaitCursor

        '============================================================================================================
        'LEER LINEAS
        '============================================================================================================            
        vCargandoGrid = True

        Dim vLineaGrid As Integer = 1
        Dim vSQLActualizaStock As String = "isnull((select ActualizaAlmacen FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),'') AS ActualizaStock"
        Dim vAliasTabla As String = "d"
        Dim vSQLCantPreparada As String = fnSQLCantidadPreparada(aAlf(8).Text & aAlf(0).Text & aAlf(1).Text, vAliasTabla) & " as NSeriesPrep"
        Dim vSQLTipoProducto As String = fnSQLTipoSubTipoArticulo(vAliasTabla & ".referencia")
        'Dim vSQLTipoIVA As String = "isnull((select iva FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=d.referencia),0) AS TIVA"
        Dim vSubTotal As Double = 0
        Dim vTotalIVA As Double = 0

        fnAbreTablaAux(iAux1, iDPCli, Me.Name) 'Auxiliar para leer lineas

        'vSQL = "Select *," & vSQLActualizaStock & ", " & vSQLCantPreparada & ", " & vSQLTipoProducto & " as TipoProducto, " & vSQLTipoIVA & " FROM " & lsTablas(iAux1).Tabla_Parseada & " " & vAliasTabla & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "' ORDER BY Linea"
        vSQL = "Select *," & vSQLActualizaStock & ", " & vSQLCantPreparada & ", " & vSQLTipoProducto & " as TipoProducto FROM " & lsTablas(iAux1).Tabla_Parseada & " " & vAliasTabla & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' And Año='" & aAlf(8).Text & "' ORDER BY Linea"

        lsTablas(iAux1).Lector_Cargar(vSQL)

        ReDim Gridarray(0 To Grid.Cols - 1)
        CGrid.RefrescarScroll = False
        sv.Maximum = 1
        CGrid.Borra_Grid()

        vHayStock = True

        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    Gridarray(vCRef) = lsTablas(iAux1).Lector("Referencia")
                    Gridarray(vCDes) = lsTablas(iAux1).Lector("Descripcion")
                    Gridarray(vCUni) = lsTablas(iAux1).Lector("Unidades")
                    Gridarray(vCPre) = lsTablas(iAux1).Lector("Precio")
                    Gridarray(vCDt) = lsTablas(iAux1).Lector("Dto")
                    Gridarray(vCDt2) = lsTablas(iAux1).Lector("Dto2")
                    Gridarray(vCDt3) = lsTablas(iAux1).Lector("Dto3")
                    Gridarray(vCTot) = lsTablas(iAux1).Lector("TotalLinea")
                    Gridarray(vCSit) = lsTablas(iAux1).Lector("Situacion")
                    If lsTablas(iAux1).Lector("Situacion") = eEstadoPedidosClientes.Servido Then 'servida
                        Gridarray(vCX) = "1"
                    Else
                        Gridarray(vCX) = "0"
                    End If

                    If lsTablas(iAux1).Lector("tipoProducto") = strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros Or
                        lsTablas(iAux1).Lector("tipoProducto") = strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros Or
                        lsTablas(iAux1).Lector("tipoProducto") = strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado Then

                        Gridarray(vCUPrep) = lsTablas(iAux1).Lector("NSeriesPrep")
                    Else
                        Gridarray(vCUPrep) = lsTablas(iAux1).Lector("CantPrep")
                    End If

                    Gridarray(vCUEnt) = lsTablas(iAux1).Lector("UniEntre")
                    Gridarray(vCF1Ent) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha1Entre"), SentidoFecha.F_Leer)
                    Gridarray(vCFUEnt) = fnValidaFecha(lsTablas(iAux1).Lector("FechaUltEntre"), SentidoFecha.F_Leer)
                    Gridarray(vCNLin) = lsTablas(iAux1).Lector("Linea")
                    Gridarray(vCId) = lsTablas(iAux1).Lector("Id")
                    'Gridarray(vCIVA) = vIVA(lsTablas(iAux1).Lector("TIVA"))
                    'Gridarray(vCRec) = vREC(lsTablas(iAux1).Lector("TIVA"))
                    Gridarray(vCIVA) = lsTablas(iAux1).Lector("PIVA")
                    Gridarray(vCRec) = lsTablas(iAux1).Lector("PREC")

                    Select Case SDbl(lsTablas(iAux1).Lector("situacion"))
                        Case eEstadoPedidosClientes.Pendiente   'PENDIENTE
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloLight

                        Case eEstadoPedidosClientes.Fabricacion 'EN FABRICACION
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloNaranja

                        Case eEstadoPedidosClientes.Fabricando  'FABRICANDO
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloAmarillo

                        Case eEstadoPedidosClientes.Expedicion 'EN EXPEDICION
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloAzulClaro

                        Case eEstadoPedidosClientes.Preparado  'PREPARADA
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloAzul

                        Case eEstadoPedidosClientes.Servido  'SERVIDA
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloVerde

                        Case eEstadoPedidosClientes.Anulado  'ANULADA
                            Rango = Grid.GetCellRange(vLineaGrid, 0)
                            Rango.Style = StyloRojo
                    End Select

                    '---- stock --------------------------                    
                    Gridarray(vCStk) = ""
                    If lsTablas(iAux1).Lector("ActualizaStock") = "S" Then
                        Dim vStock As Double = fnDameStock(lsTablas(iAux1).Lector("Referencia"), vConfig.AlmacenDef, True)
                        If vStock >= lsTablas(iAux1).Lector("Unidades") Then
                            Gridarray(vCStk) = "0"
                        Else
                            Gridarray(vCStk) = "1"
                            '---- (comprobar stock solo líneas pendientes) ------ 'D1-139
                            'Por si hay lineas servidas (sin stock)
                            If lsTablas(iAux1).Lector("Situacion") = eEstadoPedidosClientes.Pendiente Then
                                vHayStock = False
                            End If
                            '----------------------------------------------------
                        End If
                    End If
                    '-------------------------------------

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

        Cursor = Cursors.Default

        sbCalculaTotalPedido()

        vCargandoGrid = False

        grpInfoPedido.Visible = True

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
                    If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                End If
            End If
            '===========================================================================================



            '===========================================================================================
            'APLICAR DESCUENTO POR CLIENTE Y ARTICULO
            '===========================================================================================
            vRegAux = lsTablas(iDtCliArt).LeerRegistro_GetRow(lsTablas(iDtCliArt).Tabla, "cliente='" & vCodCliDtoRef & "' AND Referencia='" & aAlfG(vIdxRef).Text & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un CLIENTE, un PROVEEDOR, una FAMILA
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "' AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'Todos los clientes, un proveedor, una familia
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****' AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'todos los clientes, todos los proveedores, una familia
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****'  AND Proveedor='*****' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'Todos los clientes, un proveedor, todas las familias
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****'  AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - un Proveedor - todas Familas
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "'  AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - todos Proveedores - una Famila
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "'  AND Proveedor='*****' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - todos Proveedores - todas Familas
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "' And Proveedor='*****' And Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'todos Clientes - Todos Proveedores - todas Familas
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****' And Proveedor='*****' And Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxPre).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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
                aAlf(1).Text = (lsTablas(iNDocE).Fila("UltNumPCli") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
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

    End Sub

    Private Sub sbLimpiarArticulo(pLimpiarCargaGrid As Boolean)

        Try
            '---- Informacion de linea y articulo ---------
            If pLimpiarCargaGrid = True Then
                CGrid.Carga_Box()
                aAlfG(vIdxDes).Texto_Enabled = True
                aAlfG(vIdxRef).Tag = ""
                aAlfG(vIdxRef).Tag1 = ""
            End If

            For i As Integer = 1 To 9
                aNum(i).Text = ""
            Next

            pnFec1RecLin.Text = ""
            pnFecUltRecLin.Text = ""
            '----------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        CGridUP.Borra_Grid() 'limpiar Grid ultimos precios

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then sbEliminarDocumentoSinGrabar()

            lsTablas(iCPCli).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            For i As Integer = 0 To 7
                aAlf(i).Text = ""
            Next

            aAlf(9).Text = ""
            aAlf(8).Text = vAnoCurso

            For i As Integer = 1 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            aBtn(0).Visible = False
            grpInfoPedido.Visible = False
            aAlfG(vIdxDes).Texto_Enabled = False
            aAlf(0).Tag = "" 'nº interno
            aAlf(1).Tag = "" 'nº reparacion
            pnDatosCliente.Left = pnDatosCliente.Width * -1

            CGrid.Borra_Grid()
            CGridUP.Borra_Grid() 'limpiar Grid ultimos precios

            aAlfG(vIdxRef).Tag = "" '%IVA
            aAlfG(vIdxRef).Tag1 = "" '%REC

            lbDesDia.Text = ""
            pnSerie.Text = ""
            pnSerie.Tag = ""
            pnDesProveedor.Text = ""
            pnDesProveedor.Tag = ""
            pnDesTramitado.Text = ""
            pnDesFormaPago.Text = ""
            pnDesAgencia.Text = ""
            'pnFec1Rec.Text = ""
            'pnFecUltRec.Text = ""
            vNumerador = ""
            vNumInterno = ""
            Mul_00.Text = ""
            aAlf(3).Tag = ""

            '----- Info Facturación --------------
            pnInfoFac.Visible = False
            aBtn(3).Visible = True
            '-------------------------------------

            PnOpciones.Visible = False
            MarcaPedido.Visible = True
            CerrarPedido.Visible = True
            vHayStock = False

            btnOpciones_09.Tag = "" : btnOpciones_10.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_09.Refresh()
            btnOpciones_10.Refresh()

            '==============================================================================
            'Valores por defecto 
            '==============================================================================
            pnSituacion.Tag = ""
            pnSituacion.Text = ""
            sbControlOpciones()
            pnSituacion.ForeColor = Color.Black
            aCbo(0).SelectedIndex = 0 'envio
            aCbo(1).SelectedIndex = 0 'PORTES
            aFec(0).Text = Now.Date
            aNum(0).Value = 1 'nº copias            
            vDatosEntrega(0) = ""
            vDatosEntrega(1) = ""
            vDatosEntrega(2) = ""
            vDatosEntrega(3) = ""
            vDatosEntrega(4) = ""
            If vConfig.SerieDef <> "" Then aAlf(0).Text = vConfig.SerieDef Else aAlf(0).Text = "001" 'serie
            aAlf(0).SelectionStart_Texto = 0
            aAlf(0).SelectionLenght_Texto = aAlf(0).MaxLength

            aCbo(2).SelectedValue = "ES"
            chkIvaPais.Checked = False
            '==============================================================================

            Limpia_Datos_Almacen()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iCPCli).TotalRecords = 0 Then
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

            lsTablas(iCPCli).MoveFrist()

            If lsTablas(iCPCli).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iCPCli).TotalRecords = 0 Then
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
                lsTablas(iCPCli).MoveFrist()
            Else
                lsTablas(iCPCli).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCPCli).MoveNext()
            End If

            If lsTablas(iCPCli).Status <> 0 And lsTablas(iCPCli).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(iCPCli).TotalRecords = 0 Then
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


            lsTablas(iCPCli).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iCPCli).MoveLast()

            If lsTablas(iCPCli).Status <> 0 And lsTablas(iCPCli).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCPCli), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbEliminarDocumentoSinGrabar()

        Try

            '==============================================================================================================
            'ELIMINAR REGISTROS DEL DOCUMENTO SIN GRABAR
            '==============================================================================================================
            '---- CABECERA -------------
            If lsTablas(iCPCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCPCli).Tabla_Parseada & " WHERE  Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND año='" & aAlf(8).Text & "'") = False Then
                sbERRORES(lsTablas(iCPCli), Name, "[Tabla=" & lsTablas(iCPCli).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][año=" & aAlf(8).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            If lsTablas(iDPCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPCli).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and año='" & aAlf(8).Text & "'") = False Then
                sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            vSQL = "UPDATE " & lsTablas(iCPCli).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and año='" & aAlf(8).Text & "'"
            If lsTablas(iCPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCPCli), Name, "[Tabla=" & lsTablas(iCPCli).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Año=" & aAlf(8).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            vSQL = "UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' where Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND año='" & aAlf(8).Text & "'"
            If lsTablas(iDPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][año=" & aAlf(8).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vNumInterno = aAlf(1).Text

    End Sub

    Private Sub sbTextoEstado()

        Try

            pnSituacion.Text = fnTextoEstadoPedidoCliente(SDbl(pnSituacion.Tag))
            sbColorEstado()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Cambiar texto Estado] - [pnSituacion.tag=" & pnSituacion.Tag & "] - " & ex.ToString)
        End Try



        Try
            sbControlOpciones()
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Control opciones] - [pnSituacion.tag=" & pnSituacion.Tag & "] - " & ex.ToString)
        End Try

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

    Private Sub sbCargarDocumentosFacturacion()
        Dim vSQL As String = ""
        Dim vTablaCab As String = ""
        Dim vTablaDet As String = ""
        Dim vLineaGrid As Integer = 0

        CGridDocFac.Borra_Grid()
        GDocFac.Rows = 1000000
        GDocFac.BeginUpdate()

        '================================================================================================================
        'DOCUMENTOS EN AÑO EN CURSO
        '================================================================================================================
        Try
            vTablaCab = lsTablas(Icab).Tabla_Parseada
            vTablaDet = lsTablas(Idet).Tabla_Parseada
            'vSQL = "SELECT (tipodoc+'-'+serie+'-'+Numero) as NDoc,fecha FROM " & vTabla & " where numpedido='" & aAlf(0).Text & "-" & aAlf(1).Text & "' AND AnoPedido='" & aAlf(8).Text & "' group by tipodoc,serie,numero,fecha order by fecha,NDoc"
            vSQL = "SELECT isnull((select (factura+'-'+seriefac+'-'+cast(nfactura as nvarchar(8))) from " & vTablaCab & " where tipodoc=d.tipodoc and serie=d.serie and numero=d.numero and NFactura>0),'') as Factura, isnull((tipodoc+'-'+serie+'-'+Numero),'') as Albaran FROM " & vTablaDet & " d where numpedido='" & aAlf(0).Text & "-" & aAlf(1).Text & "' and anopedido='" & aAlf(8).Text & "' group by tipodoc,serie,numero order by Albaran"

            lsTablas(Idet).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(Idet).Lector) = False Then
                Do Until lsTablas(Idet).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GDocFac(vLineaGrid, vCAlbDF) = lsTablas(Idet).Lector("Albaran")
                    GDocFac(vLineaGrid, vCFacDF) = lsTablas(Idet).Lector("Factura")
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Documentos año curso] - " & ex.ToString)
        End Try

        lsTablas(Idet).Lector_Cerrar()
        '================================================================================================================



        '================================================================================================================
        'DOCUMENTOS EN AÑO SIGUIENTE
        '================================================================================================================

        Try

            Dim vAño As String = (SDbl(vAnoCurso) + 1).ToString
            vTablaCab = "[" & vCodEmpre & vAño & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"
            vTablaDet = "[" & vCodEmpre & vAño & fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla) & "]"

            If fnExisteTabla(vTablaDet) = True Then
                vSQL = "SELECT isnull((select (factura+'-'+seriefac+'-'+cast(nfactura as nvarchar(8))) from " & vTablaCab & " where tipodoc=d.tipodoc and serie=d.serie and numero=d.numero and Factura>0),'') as Factura, isnull((tipodoc+'-'+serie+'-'+Numero),'') as Albaran FROM " & vTablaDet & " d where numpedido='" & aAlf(0).Text & "-" & aAlf(1).Text & "' and anopedido='" & aAlf(8).Text & "' group by tipodoc,serie,numero order by Albaran"
                lsTablas(Idet).Lector_Cargar(vSQL)
                If IsNothing(lsTablas(Idet).Lector) = False Then
                    Do Until lsTablas(Idet).Lector.Read = False
                        vLineaGrid = vLineaGrid + 1
                        GDocFac(vLineaGrid, vCAlbDF) = lsTablas(Idet).Lector("Albaran")
                        GDocFac(vLineaGrid, vCFacDF) = lsTablas(Idet).Lector("Factura")
                    Loop
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Documentos año siguiente] - " & ex.ToString)
        End Try
        '================================================================================================================

        GDocFac.EndUpdate()
        GDocFac.Rows = vLineaGrid + 1

        GDocFac.ScrollBars = ScrollBars.Vertical

    End Sub

#End Region

    Private Sub MarcaPedido_Click(sender As Object, e As EventArgs) Handles MarcaPedido.Click

        Try
            If MsgBox("Está seguro de marcar el pedido como << ANULADO >>.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(3).Focus()
                Exit Sub
            End If

            '---- Actualizar estado cabecera ---------------
            Try
                If lsTablas(iCPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPCli).Tabla_Parseada & " SET Situacion='" & eEstadoPedidosClientes.Anulado & "' WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                    MsgBox("Error al marcar el pedido como << ANULADO >>." & vbCrLf & lsTablas(iCPCli).ErrorDesc, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(iCPCli), Name, "[Tabla=" & lsTablas(iCPCli).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Actualizar estado cabecera] - " & ex.ToString)
                Exit Sub
            End Try
            '----------------------------------------------

            '---- Actualizar Estado detalle ---------------
            Try
                If lsTablas(iDPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET Situacion='" & eEstadoPedidosClientes.Anulado & "' WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and año='" & aAlf(8).Text & "'") = False Then
                    MsgBox("Error al marcar el pedido como << ANULADO >>." & vbCrLf & lsTablas(iDPCli).ErrorDesc, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Actualizar estado detalle] - " & ex.ToString)
            End Try
            '-----------------------------------------------

            '---- Desvincular NSeries ---------------------------------
            Try
                If fnActualizarAsignacionNSerie("NPedido='', LPedido='0'", "NPedido='" & aAlf(8).Text & aAlf(0).Text & vNumInterno & "'") = False Then
                    sbGrabarSicoLog(Name, "Error al desvincular Nº serie.")
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Desvincular NSeries] - " & ex.ToString)
            End Try
            '----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aAlf(0).Focus()

    End Sub

    Private Sub CerrarPedido_Click(sender As Object, e As EventArgs) Handles CerrarPedido.Click

        Try
            If MsgBox("Está seguro de marcar el pedido como 'SERVIDO'.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(3).Focus()
                Exit Sub
            End If

            '0 = PENDIENTE --> Todavia no se ha pasado a FABRICACION y no tiene cantidad servida
            '1 = SERVIDO ----> Todo servido
            '2 = ANULADO ----> 
            '3 = EN CURSO ---> Enviado a 
            '4 = PREPARADO --> Listo para servir
            '5 = EN EXPEDICION --> Listo para preparar

            fnActualizarCabeceraPedidoCliente(aAlf(8).Text, aAlf(0).Text, vNumInterno, "3")

            If lsTablas(iCPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPCli).Tabla_Parseada & " SET Situacion='1'  WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                MsgBox("Error Marcar el Pedido Como << SERVIDO >>." & vbCrLf & lsTablas(iCPCli).ErrorDesc, MsgBoxStyle.Critical)
                sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iCPCli).Tabla_Parseada & "][id=" & aAlf(0).Tag & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

            If lsTablas(iDPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET Situacion='1'  WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and año='" & aAlf(8).Text & "'") = False Then
                MsgBox("Error Marcar el Pedido Como << SERVIDO >>." & vbCrLf & lsTablas(iDPCli).ErrorDesc, MsgBoxStyle.Critical)
                sbERRORES(lsTablas(iDPCli), Name, "[Tabla=" & lsTablas(iDPCli).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Año=" & aAlf(8).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aAlf(0).Focus()

    End Sub

    Sub Limpia_Datos_Almacen()

        Try

            For i As Integer = 1 To 7 : aNum(i).Text = "" : Next i

            pnFec1RecLin.Text = ""
            pnFecUltRecLin.Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sBuscaReferencias()

        Try
            vIdxTablaBusca = iRefCli
            vFiltroBusca = "Cliente='" & aAlf(3).Text & "'"
            Application.DoEvents()

            Cursor = Cursors.WaitCursor
            AbreForm(frmBusquedaSQL, True)
            frmBusquedaSQL.Dispose()
            Cursor = Cursors.Default
            vFiltroBusca = ""
            If vTraspasa <> "" Then
                aAlfG(vIdxRef).Text = vTraspasa
                vTraspasa = ""
                aNumG(vIdxUni).Focus()
            Else
                aAlfG(vIdxRef).Focus()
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

    Private Sub sbInicializarColoresEstado()

        StyloLight = Grid.Styles.Add("White")
        StyloGris = Grid.Styles.Add("Gris")
        StyloVerde = Grid.Styles.Add("Verde")
        StyloRojo = Grid.Styles.Add("Rojo")
        StyloAmarillo = Grid.Styles.Add("Amarillo")
        StyloAzul = Grid.Styles.Add("Azul")
        StyloNaranja = Grid.Styles.Add("Naranja")
        StyloAzulClaro = Grid.Styles.Add("AzulClaro")

        '---- Para cambiar apariencia de filas, columnas y texto estado cabecera -----------------------
        StyloLight.ForeColor = Color.Black
        StyloGris.BackColor = Color.Gray
        StyloGris.ForeColor = Color.White
        StyloVerde.BackColor = Color.DarkGreen
        StyloVerde.ForeColor = Color.White
        StyloRojo.BackColor = Color.Red
        StyloRojo.ForeColor = Color.White
        StyloAmarillo.BackColor = Color.FromArgb(192, 192, 0)
        StyloAmarillo.ForeColor = Color.White
        StyloAzul.BackColor = Color.Blue
        StyloAzul.ForeColor = Color.White
        StyloNaranja.BackColor = Color.FromArgb(255, 128, 0)
        StyloNaranja.ForeColor = Color.White
        StyloAzulClaro.BackColor = Color.FromArgb(0, 192, 192)
        StyloAzulClaro.ForeColor = Color.White
        '-----------------------------------------------------------------------------------------------

    End Sub

    Private Sub sbControlOpciones()

        Try

            If pnSituacion.Tag = "" Then
                PnOpciones.Visible = False
                Exit Sub
            End If

            Select Case pnSituacion.Tag
                Case eEstadoPedidosClientes.Pendiente
                    PnOpciones.Visible = True
                    aBtn(1).Visible = True
                    aBtn(2).Visible = True
                    CerrarPedido.Visible = True
                    MarcaPedido.Visible = True

                Case eEstadoPedidosClientes.Expedicion, eEstadoPedidosClientes.Preparado
                    PnOpciones.Visible = True
                    aBtn(1).Visible = False
                    aBtn(2).Visible = False
                    CerrarPedido.Visible = True
                    MarcaPedido.Visible = True

                Case eEstadoPedidosClientes.Servido, eEstadoPedidosClientes.Anulado, eEstadoPedidosClientes.Fabricacion, ""
                    PnOpciones.Visible = False
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbImporta_Oferta()
        Dim vSerie, vOferta, vSufijo As String
        Dim vExisteOferta As Boolean = False
        Dim TestArray() As String

        TestArray = Split(vNumeroOferta.Trim, "|")
        vSerie = TestArray(0)
        vOferta = TestArray(1)
        vSufijo = TestArray(2)

        fnAbreTablaAux(iAux3, iDOfe, Me.Name) 'Auxiliar para leer lineas

        Dim vSQL As String = "SELECT * FROM " & lsTablas(iAux3).Tabla_Parseada & " WHERE Serie='" & vSerie & "' AND Numero='" & vOferta & "' AND Sufijo='" & vSufijo & "' AND aceptado='true' ORDER BY Linea"

        lsTablas(iAux3).Lector_Cargar(vSQL)

        Try
            Do Until lsTablas(iAux3).Lector.Read = False
                aAlfG(vIdxRef).Text = lsTablas(iAux3).Lector("Referencia")
                aAlfG(vIdxDes).Text = lsTablas(iAux3).Lector("Descripcion")
                aNumG(vIdxUni).Value = lsTablas(iAux3).Lector("Unidades")
                aNumG(vIdxPre).Value = lsTablas(iAux3).Lector("Precio")
                aNumG(vIdxDt).Value = lsTablas(iAux3).Lector("Dto")
                aNumG(vIdxDt2).Value = lsTablas(iAux3).Lector("Dto2")
                aNumG(vIdxDt3).Value = lsTablas(iAux3).Lector("Dto3")
                aNumG(vIdxTotal).Value = lsTablas(iAux3).Lector("ImpoLinea")

                If aAlfG(vIdxRef).Text.ToUpper = "NR" Or aAlfG(vIdxRef).Text = "NRSC" Or aAlfG(vIdxRef).Text = "." Then
                    If aAlfG(vIdxRef).Text = "." Then
                        For i As Short = 0 To aNumG.Count - 1
                            aNumG(i).Value = 0
                        Next
                    End If
                Else
                    vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(vIdxRef).Text & "'")
                    If IsNothing(vRegArt) = False Then
                        CGrid.Text(sv.Value, vCMod) = vRegArt("ModDescripcion")
                        CGrid.Text(sv.Value, vCIVA) = vIVA(vRegArt("iva"))
                        CGrid.Text(sv.Value, vCRec) = vREC(vRegArt("iva"))
                    End If
                End If

                '---- stock ----------------------
                aNum(2).Value = fnDameStock(aAlfG(vIdxRef).Text) 'stock actual de todos los almacenes
                If aNum(2).Value >= aNumG(vIdxUni).Value Then
                    aChkG(IdxStk).Checked = False
                Else
                    aChkG(IdxStk).Checked = True
                End If
                '---------------------------------

                CGrid.BotonGrabarLinea()

                fnGrabarLinea()

                If vExisteOferta = False Then vExisteOferta = True
            Loop

            If vExisteOferta = True Then
                fnGrabarCabecera(False) 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera
            Else
                MsgBox("No hay líneas para importar.", MsgBoxStyle.Information)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iAux3).Lector_Cerrar()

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

                        vPIVA(i) = lsTablas(iAux1).Lector("iva") '#paco#
                        vPREC(i) = lsTablas(iAux1).Lector("rec") '#paco#

                        i = i + 1
                    Loop
                Else
                    MsgBox("No hay Iva definido para " & aCbo(2).Text & ControlChars.CrLf & "Debe crearlo", MsgBoxStyle.Information)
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
            'lsTablas(iIVAa).Lector_Cargar("*", lsTablas(iIVAa).Tabla, "", "IVA DESC")
            lsTablas(iIVAa).Lector_Cargar("*", lsTablas(iIVAa).Tabla, "Pais='" & pPais & "'", "IVA DESC")
            Do Until lsTablas(iIVAa).Lector.Read = False
                vIVAAnt(lsTablas(iIVAa).Lector("codigo")) = lsTablas(iIVAa).Lector("iva")
                vRECAnt(lsTablas(iIVAa).Lector("codigo")) = lsTablas(iIVAa).Lector("rec")
                vFecAnt(lsTablas(iIVAa).Lector("codigo")) = lsTablas(iIVAa).Lector("FechaFin")

                vPIVAAnt(i) = lsTablas(iIVAa).Lector("iva")
                vPRECAnt(i) = lsTablas(iIVAa).Lector("rec")

                i = i + 1
            Loop
            lsTablas(iIVAa).Lector_Cerrar()
            '---------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCalculaTotalPedido()
        Dim vSubTotal As Double = 0
        Dim vTotalIVA As Double = 0
        Dim vImpIVA As Double = 0

        Try

            For f As Short = 1 To sv.Maximum - 1
                vSubTotal = vSubTotal + CGrid.Value(f, vCTot)
                vImpIVA = 0

                If IsNothing(vRegCli) = True Then
                    vImpIVA = fnCalculoDecimales((CGrid.Value(f, vCTot) * CGrid.Value(f, vCIVA)) / 100, vDecimales.TotLineaVenta)
                Else
                    Select Case vClieRec
                        Case "S" 'Con Rec.Eq
                            vImpIVA = fnCalculoDecimales((CGrid.Value(f, vCTot) * CGrid.Value(f, vCIVA)) / 100, vDecimales.TotLineaVenta)
                            vImpIVA = vImpIVA + fnCalculoDecimales((CGrid.Value(f, vCTot) * CGrid.Value(f, vCRec)) / 100, vDecimales.TotLineaVenta)

                        Case "N" 'Sin Rec.
                            vImpIVA = fnCalculoDecimales((CGrid.Value(f, vCTot) * CGrid.Value(f, vCIVA)) / 100, vDecimales.TotLineaVenta)
                    End Select
                End If

                vTotalIVA = vTotalIVA + vImpIVA
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        aNum(10).Value = vSubTotal
        aNum(11).Value = vTotalIVA
        aNum(12).Value = vSubTotal + vTotalIVA

    End Sub


    Private Sub sbRecargarIvaPais()

        Dim vRegArt As DataRow
        Dim IdxIva As Integer
        Try
            ' Aquí se miraa si tiene que cargar el iva del pais de destino o España.


            If chkIvaPais.Checked Then
                sbCargarIVAS_Anteriores(aCbo(2).SelectedValue)
                sbCargarIVAS(aFec(0).Text, aCbo(2).SelectedValue)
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

                        ' Actualizo el fichero
                        If lsTablas(iDPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET [PIVA]=" & vPIVA(IdxIva) & " WHERE Id=" & CGrid.Text(i, vCId)) = False Then
                            sbERRORES(lsTablas(iDPCli), Name, "[Id=" & CGrid.Text(i, vCId) & "]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        End If
                    End If

                Next
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Regargar Iva Pais] - " & ex.ToString)
        End Try

    End Sub

End Class
