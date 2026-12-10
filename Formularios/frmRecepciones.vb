Public Class frmRecepciones



#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 3
    Dim vAMenu As Short = 7
    Dim peF2Art As ePermisosEspeciales
    Dim peF2Pro As ePermisosEspeciales

    Dim vRegArt As Data.DataRow
    Dim vReg As Data.DataRow
    Dim vRegDestino As Data.DataRow
    Dim vLineaInsertada As Boolean = False
    Dim vNLinea As Integer = 0
    Dim vRefProveedor As String
    Dim vLoad As Boolean = True
    Dim vRegPro As Data.DataRow
    Dim vSQL1 As SqlClient.SqlDataReader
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

    '---- Indices de columnas -----------------------
    Dim vCTMov As Short = 1   'Tipo movimiento/Nº Pedido
    Dim vCRef As Short = 2    'Referencia
    Dim vCAl As Short = 3     'Almacen
    Dim vCUPed As Short = 4   'Unidades Pedidas
    Dim vCUPen As Short = 5   'Unidades Pendientes
    Dim vCURec As Short = 6   'Unidades Recibidas
    Dim vCPre As Short = 7   'Precio
    Dim vCDt1 As Short = 8   '%dto
    Dim vCDt2 As Short = 9   '%dto
    Dim vCDt3 As Short = 10  '%dto
    Dim vCDt4 As Short = 11   '%dto
    Dim vCNetU As Short = 12  'Neto Unitario
    Dim vCImpLin As Short = 13    'Importe línea
    Dim vCAp As Short = 14    '% aplicado
    Dim vCPVP As Short = 15   'PVP
    Dim vCX As Short = 16     'Completado    
    Dim vCDes As Short = 17   'Descripcion
    Dim vCTra As Short = 18   'Trazabilidad
    Dim vCLot As Short = 19   'Lote
    Dim vCFCad As Short = 20  'Fecha caducidad
    Dim vCNLin As Short = 21  'Nº linea
    Dim vCId As Short = 22    'Id
    Dim vCLPe As Short = 23   'Nº linea pedido
    Dim vCrefpro As Short = 24   'referencia Proveedor
    Dim vCTArt As Short = 25
    '------------------------------------------------

    '---- Indices de los controles ------------------
    Dim IdxTMov As Short = 0  'Tipo movimiento/Nº pedido
    Dim IdxRef As Short = 1   'Referencia
    Dim IdxAl As Short = 2    'Almacen
    Dim IdxUPed As Short = 0   'Unidades Pedidas
    Dim IdxUPen As Short = 1   'Unidades Pendientes
    Dim IdxURec As Short = 2   'Unidades Recibidas
    Dim IdxPre As Short = 3    'Precio
    Dim IdxDt1 As Short = 4   '%dto
    Dim IdxDt2 As Short = 5   '%dto
    Dim IdxDt3 As Short = 6   '%dto
    Dim IdxDt4 As Short = 7   '%dto
    Dim IdxNetU As Short = 8  'Neto Unitario
    Dim IdxImpLin As Short = 9 'Importe línea
    Dim IdxAp As Short = 10    '% aplicado
    Dim IdxPVP As Short = 11   'PVP
    Dim IdxX As Short = 0    'Completado    
    '------------------------------------------------
    '================================================

    '================================================
    'Declaraciones para Grid de 'Stock'
    '================================================    
    Dim vCCodAl As Short = 0 'Columna Código Almacén
    Dim vCAlSt As Short = 1 'Columna Almacén
    Dim vCAU As Short = 2 'Columna Stock actual (Unidades)
    '================================================
    Dim TestArray() As String
    Dim L1 As String = ""
    Dim CargaTablas As Boolean
    Dim vCont As Integer
    Dim vNombreDoc As String
    Dim vCadenaAlmacenes As String
    Dim vContL As Integer = 0
    Dim vNuevoRegistro As Boolean = False

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnClick, AddressOf Me.aAlfG_SicoText_OnClick
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            AddHandler AlfG.SicoText_KeyDown, AddressOf Me.aAlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
            'AddHandler AlfG.Enter, AddressOf Me.aAlfG_Enter
            AddHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_GotFocus
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            AddHandler NumG.SicoText_OnGotFocus, AddressOf Me.aNumG_GotFocus
            AddHandler NumG.SicoText_OnLostFocus, AddressOf Me.NumG_SicoText_OnLostFocus
            AddHandler NumG.SicoText_KeyDown, AddressOf Me.aNumG_KeyDown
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
            RemoveHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
            'RemoveHandler AlfG.Enter, AddressOf Me.aAlfG_Enter
            RemoveHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_GotFocus
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            RemoveHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            RemoveHandler NumG.SicoText_OnGotFocus, AddressOf Me.aNumG_GotFocus
            RemoveHandler NumG.SicoText_OnLostFocus, AddressOf Me.NumG_SicoText_OnLostFocus
            RemoveHandler NumG.KeyDown, AddressOf Me.aNumG_KeyDown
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
                Case 0 'nº documento
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)


                Case 1 'proveedor
                    If aAlf(vIndice).FocoAnterior <> aAlf(0).hWnd Then
                        sbPoneBlancos(False)
                    End If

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

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'nº documento
                    vIdxTablaBusca = iCRec

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        '============================================================================================================
                        'LEER DOCUMENTO
                        '============================================================================================================                        
                        If lsTablas(iCRec).GetEqual("Id='" & vTraspasa & "'") = False Then
                            vTraspasa = ""
                            aAlf(0).Focus()
                            Exit Sub
                        End If

                        vTraspasa = ""
                        sbLeer()
                        aAlf(2).Focus()
                        '============================================================================================================
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'proveedor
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
                        aFec(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 2 'Recepcionado por
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfG(CGrid.PrimerText).Focus()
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

            If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 1 'proveedor
                    If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                    If aAlf(0).Text = "" Then
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    If lsTablas(iPro).GetEqual("Codigo='" & aAlf(vIndice).Text & "'") = False Then
                        aAlf(vIndice).Text = ""
                        pnDesProveedor.Text = ""
                        aAlf(vIndice).Focus()
                        Exit Sub
                    Else
                        pnDesProveedor.Text = lsTablas(iPro).Fila("NombreComercial")
                        vRegPro = lsTablas(iPro).Fila
                    End If



                    '============================================================================================================
                    'LEER DOCUMNENTO
                    '============================================================================================================
                    If lsTablas(iCRec).GetEqual("Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(vIndice).Text & "'") = False Then
                        'pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                        aAlf(0).Tag = "NO"
                        Exit Sub
                    End If

                    sbLeer()
                    '============================================================================================================



                Case 2 'Tramitado por                    
                    If aAlf(vIndice).FocoSiguiente <> aAlfG(CGrid.PrimerText).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesRecepcionadoPor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesRecepcionadoPor.Text = ""
                        aAlf(vIndice).Focus()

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
                Case 0
                    If IsNumeric(aAlf(0).Tag) = True Then
                        L1 = "" : vCont = 0
                        Erase TraspasaDestionos
                        For i = 1 To sv.Maximum - 1
                            CargaTablas = False
                            If Len(CGrid.GridATexto(i, vCTMov)) > 2 Then
                                If L1 = "" Then L1 = CGrid.GridATexto(i, vCTMov) : CargaTablas = True
                                If L1 <> CGrid.GridATexto(i, vCTMov) Then L1 = CGrid.GridATexto(i, vCTMov) : CargaTablas = True
                                If CargaTablas = True Then
                                    ReDim Preserve TraspasaDestionos(vCont)
                                    TraspasaDestionos(vCont) = CGrid.GridATexto(i, vCTMov)
                                    vCont = vCont + 1
                                End If
                            End If
                        Next i

                        If vCont >= 0 Then
                            If TraspasaDestionos(0).Trim = "" Then
                                MsgBox("En Esta Recepción no hay Pedidos.", MsgBoxStyle.Information)
                                aAlf(2).Focus() : Exit Sub
                            Else
                                AbreForm(New frmInfdestinos, True)
                            End If
                        End If

                        frmInfdestinos.Dispose()
                        aAlf(2).Focus()
                    End If



                Case 1
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor

                    '---- #viejo# ------------------------------------------
                    'If IsNumeric(aAlf(0).Tag) = True Then vTraspasaEscaner = "PR" & aAlf(1).Text Else vTraspasaEscaner = "PR|"
                    'vBuscarGDocumental = "RE"
                    'AbreForm(New frmGedocumental, True)

                    'frmGedocumental.Dispose()
                    'vTraspasaEscaner = ""
                    'vBuscarGDocumental = ""
                    '---- #viejo# ------------------------------------------

                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 2 'GUARDAR                                                           
                    If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                    sbGrabar()
                    Exit Select



                Case 3 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 4 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 5 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 6 'ULTIMO                
                    sbUltimo()
                    Exit Select


                Case 8 'BORRAR                
                    sbBorrar()
                    Exit Select


                Case 7 'SALIR                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Fec"

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)
        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Formulario"

    Private Sub me_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress

        If e.KeyChar = Chr(19) Then
            If UCase(Me.ActiveControl.Name) = "ALFG_00" Then
                BtnG_Click(BtnG_05, e)
            End If
            e.Handled = True
        End If
    End Sub


    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iCRec).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

            sbPoneBlancos(True) 'se pone aquí (aparte del GotFocus del Alf(0)) para que no se vea como se borran los 0 de los Num. Porque la función "Limpia_Campos_Arrays(bPrimero)" inicializa los Num=0            

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguracionGrid_Stock()

            'Mostrar info
            Label12.Visible = vConfig.CargosLineasCompras

            vLoad = False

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

            aNum(2).NumDecimales = vDecimales.Unidades 'pendiente recibir
            aNum(3).NumDecimales = vDecimales.Unidades 'stock actual
            aNum(9).NumDecimales = vDecimales.Unidades 'stock virtual

            aNum(5).NumDecimales = vDecimales.Costo  'ultimo costo
            aNum(6).NumDecimales = vDecimales.Costo  'p.m.costo
            aNum(10).NumDecimales = vDecimales.Costo  'Costo Volumen

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False
        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        Try

            vIndice = aAlfG.Index(sender)

            Select Case vIndice
                Case IdxTMov 'Tipo movimiento
                    If Grid(sv.Value, vCTMov) = "" Then 'linea nueva
                        If aAlfG(vIndice).FocoSiguiente = aAlfG(IdxRef).hWnd Then
                            If fnComprobarTipoMovimiento() = False Then
                                aAlfG(IdxTMov).Text = ""
                                aAlfG(IdxTMov).Focus()
                                Exit Sub
                            End If
                        End If
                    End If

                    pnTipoMov.Left = pnTipoMov.Width * -1



                Case IdxRef  'referencia                                        
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(IdxAl).hWnd Then Exit Sub

                    If aAlfG(vIndice).Text = "" Then
                        sbLimpiarArticulo(False)
                        aAlfG(vIndice).Focus()
                        Exit Sub
                    End If

                    If aAlfG(vIndice).Text.ToUpper <> "NR" And aAlfG(vIndice).Text <> "." Then
                        sbLeerArticulo()
                        If IsNothing(vRegArt) = False Then
                            If vRegArt("Obsoleto") = "S" Then
                                MsgBox("Articulo Obsoleto.", MsgBoxStyle.Information)
                                aAlfG(IdxRef).Focus()
                                Exit Sub
                            End If
                        End If
                    End If



                Case IdxAl 'almacén
                    If aAlfG(vIndice).FocoSiguiente <> aNumG(IdxURec).hWnd Then Exit Sub
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Text = vConfig.AlmacenDef
                    aAlfG(vIndice).Text = aAlfG(vIndice).Text.PadLeft(2, "0")
                    If InStr(vCadenaAlmacenes, "|" & aAlfG(vIndice).Text & "|") = 0 Then
                        MsgBox("Almacén '" & aAlfG(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                        aAlfG(IdxAl).Focus()
                        Exit Sub
                    End If
            End Select

            If fnComprobarDatosAlf(Me, aAlfG(vIndice)) = False Then Exit Sub

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_GotFocus(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        vContL = 0

        '---- Comprobar Tipo Movimiento ----------------------------------
        If vIndice <> IdxTMov Then
            If aAlfG(IdxTMov).Text = "" Then aAlfG(IdxTMov).Focus() : Exit Sub
            If Grid(sv.Value, vCTMov) = "" Then 'linea nueva
                If fnComprobarTipoMovimiento() = False Then
                    aAlfG(IdxTMov).Text = ""
                    aAlfG(IdxTMov).Focus()
                    Exit Sub
                End If
            End If
        End If
        '-----------------------------------------------------------------

        Try

            Select Case vIndice
                Case IdxTMov 'Tipo movimiento/nº pedido
                    If sv.Maximum = sv.Value Then
                        sbLimpiarArticulo(True)
                    End If

                    sbMostrarTiposMovimientos()
                    aAlfG(IdxAl).Text = vConfig.AlmacenDef 'almacen por defecto



                Case IdxRef 'referencia



                Case IdxAl 'almacen
                    '---- Comprobar si es comentario  ------------------------------------------------------------
                    Dim vDes As String = ""

                    If aAlfG(vIndice).FocoAnterior = aAlfG(IdxRef).hWnd And aAlfG(IdxRef).Text = "." Then
                        vDes = InputBox("Introducir comentario:", "Documento Nº" & aAlf(0).Text, pnDesArticulo.Text)
                        If vDes <> "" Then
                            pnDesArticulo.Text = vDes
                        End If
                        FocoG.Focus()
                        Exit Sub
                    End If
                    '--------------------------------------------------------------------------------------------

                    '---- Comprobar si es NR -------------------------------------------------------------------
                    If aAlfG(vIndice).FocoAnterior = aAlfG(IdxRef).hWnd And aAlfG(IdxRef).Text.ToUpper = "NR" Then
                        vDes = InputBox("Introducir descripción:", "Articulo No Referenciado", pnDesArticulo.Text)
                        If vDes <> "" Then
                            pnDesArticulo.Text = vDes
                        End If
                        aNumG(IdxURec).Focus()
                        Exit Sub
                    End If
                    '--------------------------------------------------------------------------------------------
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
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
                Case IdxRef  'referencia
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
                        aAlfG(IdxAl).Focus()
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

            If vIndice = IdxTMov Then
                Select Case e.KeyCode
                    Case 33 'RePag
                        CGrid.LineaAtras()

                    Case 34 'AvPág
                        CGrid.LineaAlante()

                    Case 35 'Fin
                        sv.Value = sv.Maximum

                    Case 36 'Inicio
                        sv.Value = 1

                    Case 45 'Insert
                        'If vIndice = CGrid.PrimerText Then CGrid.BotonInsertarLinea(0) : vLineaInsertada = True

                    Case Keys.F2
                        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                            aAlf(vIndice).Focus()
                            Exit Sub
                        End If

                        Cursor = Cursors.WaitCursor

                        vTraspasaGrid.Rows = 0
                        vTraspasa = aAlf(1).Text & " - " & pnDesProveedor.Text
                        Try
                            AbreForm(frmSelecPedidoProveedor, True)
                            frmSelecPedidoProveedor.Dispose()
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Seleccionar pedido proveedor] - " & ex.ToString)
                        End Try

                        '---- Grabar lineas importadas -------------------
                        Try
                            If vTraspasaGrid.Rows > 0 Then
                                sbGrabarLineasImportadas()
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Grabar lineas importadas] - " & ex.ToString)
                        End Try
                        '-------------------------------------------------

                        Cursor = Cursors.Default

                        sbMostrarTiposMovimientos()



                    Case Keys.F12
                        aNum(7).Focus()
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

                Case 4 'Insert
                    vLineaInsertada = True
                    CGrid.BotonInsertarLinea(vCRef)
                    aAlfG(CGrid.PrimerText).Focus()

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfG(IdxTMov).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Eliminar la línea seleccionada?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlfG(IdxTMov).Focus()
                        Exit Sub
                    End If



                    '==================================================================================================================
                    'COMPROBAR SI LA LINEA TIENE REFERENCIA PARA ACTUALIZAR STOCK Y DETALLE PEDIDO
                    '   - Actualizar Stock
                    '   - Actualizar detalle del pedido
                    '==================================================================================================================
                    If CGrid.Value(sv.Value, vCId) > 0 Then 'comprobar si la línea esta grabada
                        If lsTablas(iDRec).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE Id=" & CGrid.Value(sv.Value, vCId)) = True Then
                            '---- ACTUALIZAR PEDIDO ---------------
                            If Len(CGrid.Text(sv.Value, vCTMov)) > 2 And CGrid.Text(sv.Value, vCRef) <> "." Then
                                'ACTUALIZAR ESTADO LINEA PEDIDO
                                '                                                                                                                                                                                                                                                     [       (Unidades pedidas - Unidades pendientes) = Unidades recibidas      ]                                          
                                sbActualizarLineaPedido(CGrid.Text(sv.Value, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value, vCTMov).ToString.Substring(9), CGrid.Value(sv.Value, vCLPe), CGrid.Value(sv.Value, vCUPed), CGrid.Value(sv.Value, vCUPed) - CGrid.Value(sv.Value, vCUPen), CGrid.Value(sv.Value, vCURec) * -1)

                                'ACTUALIZAR CABECERA PEDIDO
                                sbActualizarSituacionCabeceraPedido(CGrid.Text(sv.Value, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value, vCTMov).ToString.Substring(9))
                            End If
                            '--------------------------------------

                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDRec).Tabla & " eliminado.", vCodOper, "[TipoMov=" & CGrid.Text(sv.Value, vCTMov) & "][NumDocumento=" & aAlf(0).Text & "][Proveedor=" & aAlf(1).Text & "][NumLinea=" & CGrid.Value(sv.Value, vCNLin) & "]")

                        Else
                            MsgBox("Error al eliminar la línea." & vbCrLf & lsTablas(iDRec).ErrorDesc, MsgBoxStyle.Critical)
                        End If


                        '---- 16/07/2020 (Quitado para no eliminar el lote del maestro)
                        '' Compruebo que si el lote es creado en esta linea
                        'If CGrid.Text(sv.Value, vCLot).ToString.Trim <> "" Then
                        '    Dim vComandSQL As New SqlClient.SqlCommand("DELETE FROM " & lsTablas(iLot).Tabla_Parseada & " WHERE Referencia='" & CGrid.Text(sv.Value, vCRef).ToString.Trim & "' and Lote='" & CGrid.Text(sv.Value, vCLot).ToString.Trim & "' and FechaLote='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "'", sqlConexion)

                        '    Try

                        '        If vComandSQL.ExecuteNonQuery() > 0 Then
                        '            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iLot).Tabla & " eliminado.", vCodOper, "[Referencia=" & CGrid.Text(sv.Value, vCRef).ToString.Trim & "][Lote=" & CGrid.Text(sv.Value, vCLot).ToString.Trim & "][Fecha Lote=" & aFec(0).Text & "]")
                        '        End If
                        '    Catch ex As Exception
                        '        MsgBox("Error al eliminar la línea." & vbCrLf & lsTablas(iLot).ErrorDesc, MsgBoxStyle.Critical)
                        '    End Try

                        '    vComandSQL.Dispose()
                        'End If
                    End If
                    '==================================================================================================================



                    CGrid.BotonSuprimirLinea()
                    sbCalcularTotalDocumento()

                    fnComprobarTipoMovimiento()



                Case 6 'Totalizar
                    aNum(7).Focus()
                    Exit Sub


            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumG_GotFocus(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        vContL = 0


        Select Case vIndice
            Case 3
                If aNumG(IdxURec).Value = 0 Then
                    aNumG(IdxURec).Focus()
                    Exit Sub
                End If

        End Select

        '---- Comprobar Tipo Movimiento ----------------------------------
        If fnComprobarTipoMovimiento() = False Then
            aAlfG(IdxTMov).Focus()
            Exit Sub
        End If
        '-----------------------------------------------------------------

    End Sub

    Private Sub NumG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        Try

            vIndice = aNumG.Index(sender)

            Select Case vIndice
                Case IdxPre, IdxNetU, IdxDt1, IdxDt2, IdxDt3, IdxDt4
                    'Neto unitario
                    aNumG(IdxNetU).Value = fnCalcularNetoUnitario(aNumG(IdxPre).Value, aNumG(IdxDt1).Value, aNumG(IdxDt2).Value, aNumG(IdxDt3).Value, aNumG(IdxDt4).Value)

                    'Total linea
                    aNumG(IdxImpLin).Value = fnCalcularTotalLinea(aNumG(IdxURec).Value, aNumG(IdxPre).Value, aNumG(IdxDt1).Value, aNumG(IdxDt2).Value, aNumG(IdxDt3).Value, aNumG(IdxDt4).Value)



                Case IdxAp
                    If aNumG(IdxAp).Value <> 0 Then
                        sbCalcularApPVP(False)
                        FocoG.Focus()
                        Exit Sub
                    End If



                Case IdxURec
                    If aNumG(IdxURec).FocoSiguiente <> aNumG(IdxPre).hWnd Then
                        If aAlfG(IdxTMov).Texto = "30" Or aAlfG(IdxTMov).Texto = "40" Then
                            FocoG.Focus()
                            Exit Sub
                        End If
                    End If

                Case IdxPVP
                    If aNumG(IdxPVP).Value <> 0 Then sbCalcularApPVP(True)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub aNumG_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Try

            Select Case vIndice
                Case IdxURec, IdxPre, IdxDt1, IdxDt2, IdxDt3, IdxDt4
                    'Neto unitario
                    aNumG(IdxNetU).Value = fnCalcularNetoUnitario(aNumG(IdxPre).Value, aNumG(IdxDt1).Value, aNumG(IdxDt2).Value, aNumG(IdxDt3).Value, aNumG(IdxDt4).Value)

                    'Total linea
                    aNumG(IdxImpLin).Value = fnCalcularTotalLinea(aNumG(IdxURec).Value, aNumG(IdxPre).Value, aNumG(IdxDt1).Value, aNumG(IdxDt2).Value, aNumG(IdxDt3).Value, aNumG(IdxDt4).Value)

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub aNumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            ' Case IdxDt1, IdxDt2, IdxDt3

            'If e.KeyCode = Keys.Enter Then
            '    If aNumG(vIndice).Value = 0 Then
            '        If aNumG(IdxAp).Texto_Enabled = True Then 'Comprobar si se modifica PVP
            '            aNumG(IdxAp).Focus()
            '        Else
            '            sbFocoGrid()
            '        End If
            '    End If
            'End If

            'Case IdxURec
            '    If e.KeyCode = Keys.Enter Then
            '        If aAlfG(IdxTMov).Texto = "30" Or aAlfG(IdxTMov).Texto = "40" Then
            '            sbFocoGrid()
            '        End If
            '    End If
        End Select

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        Try

            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click

        If Grid.Col = vCX Then
            If Len(CGrid.Value(sv.Value, vCTMov)) > 2 Then 'linea importada de pedido
                If CGrid.Value(sv.Value, vCX) = 0 Then
                    CGrid.Text(sv.Value, vCX) = "1"
                    aChkG(IdxX).Checked = True
                Else
                    CGrid.Text(sv.Value, vCX) = "0"
                    aChkG(IdxX).Checked = False
                End If

                '---- Actualizar situación del Pedido ------------------
                sbActualizarLineaPedido(CGrid.Text(sv.Value, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value, vCTMov).ToString.Substring(9), CGrid.Value(sv.Value, vCLPe), CGrid.Value(sv.Value, vCUPed), CGrid.Value(sv.Value, vCUPed) - CGrid.Value(sv.Value, vCUPen), 0, fnLeerCheck(CGrid.Text(sv.Value, vCX)))

                sbActualizarSituacionCabeceraPedido(CGrid.Text(sv.Value, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value, vCTMov).ToString.Substring(9))
                '-------------------------------------------------------                
            End If
        End If

        aAlfG(IdxTMov).Focus()

    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged

        CGrid.MueveScroll()

        If CGrid.Text(sv.Value, vCRef) = "NR" Or CGrid.Text(sv.Value, vCRef) = "." Or CGrid.Text(sv.Value, vCRef) = "" Then
            sbLimpiarArticulo(True)

            aAlfG(IdxTMov).Tag = CGrid.Text(sv.Value, vCLPe) 'nº linea pedido
            pnDesArticulo.Text = CGrid.Text(sv.Value, vCDes)
            pnDesArticulo.Tag = CGrid.Text(sv.Value, vCTArt) 'tipo articulo
            Pndesrefpro.Text = CGrid.Text(sv.Value, vCrefpro)
        Else
            fnAbreTablaAux(iAux2, iArt, Me.Name)

            Try

                lsTablas(iAux2).Lector_Cargar("PMCosto,UltimoCosto,Costo_Volumen,FechaUltCompra", lsTablas(iAux2).Tabla, "referencia='" & CGrid.Text(sv.Value, vCRef) & "'", "")
                If lsTablas(iAux2).Lector.Read = True Then
                    vRegArt = lsTablas(iAux2).Fila
                    ' ---- Información del articulo -------------------------------------------                
                    aNum(3).Value = fnDameStock(CGrid.Text(sv.Value, vCRef)) 'stock actual de todos los almacenes
                    aNum(2).Value = fnPendienteRecibir(CGrid.Text(sv.Value, vCRef)) 'Leer Stock Pendiente de Recibir
                    aNum(11).Value = fnPendienteServir(CGrid.Text(sv.Value, vCRef)) 'Leer Stock Pendiente de servir
                    aNum(12).Value = fnPendienteFabricar(CGrid.Text(sv.Value, vCRef)) 'Leer Stock Pendiente de fabricar
                    aNum(13).Value = fnReservadoFabricacion(CGrid.Text(sv.Value, vCRef)) 'Leer Stock reservado fabricacion
                    aNum(9).Value = aNum(3).Value + aNum(2).Value - aNum(11).Value + aNum(12).Value - aNum(13).Value     'stock virtual + pendiente recibir - pendiente servir + pendiente fabricar - reservado fabricacion

                    aNum(5).Value = lsTablas(iAux2).Lector("PMCosto")
                    aNum(6).Value = lsTablas(iAux2).Lector("UltimoCosto")
                    aNum(10).Value = lsTablas(iAux2).Lector("Costo_Volumen")
                    pnUltCompra.Text = fnValidaFecha(lsTablas(iAux2).Lector("FechaUltCompra"), SentidoFecha.F_Leer)

                    sbLeerStockAlmacenes(CGrid.Text(sv.Value, vCRef))
                    '---------------------------------------------------------------------------
                Else
                    sbLimpiarArticulo(False)
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, ex.ToString)
            End Try

            lsTablas(iAux2).Lector_Cerrar()

            '---- Lote de la línea -------------------------------------------------
            aAlfG(IdxRef).Tag = CGrid.Text(sv.Value, vCTra) 'trazabilidad
            pnLote.Text = CGrid.Text(sv.Value, vCLot)
            pnFCaducidad.Text = CGrid.Text(sv.Value, vCFCad)
            frmLote.Visible = fnLeerCheck(aAlfG(IdxRef).Tag) 'mostrar información del lote
            '-----------------------------------------------------------------------

            aAlfG(IdxTMov).Tag = CGrid.Text(sv.Value, vCLPe) 'nº linea pedido
            pnDesArticulo.Text = CGrid.Text(sv.Value, vCDes)
            pnDesArticulo.Tag = CGrid.Text(sv.Value, vCTArt) 'tipo articulo
            Pndesrefpro.Text = CGrid.Text(sv.Value, vCrefpro)
        End If

        fnComprobarTipoMovimiento()

    End Sub

    Private Sub aChkG_SicoCheck_GotFocus(sender As Object, e As System.EventArgs)
        vIndice = aChkG.Index(sender)

        vContL = vContL + 1

        If vContL > 1 Then Exit Sub


    End Sub

#End Region

#Region "Num"

    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnClick

        vIndice = aNum.Index(sender)
        If fnCamposObligatoriosOK(Me, aNum(vIndice).hWnd, aNum(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aNum_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnTextChanged

        vIndice = aNum.Index(sender)

        Try

            Select Case vIndice
                Case 1, 4, 7, 8 'Imp.Dto.P.P., %Dto.P.P, Portes, Otros cargos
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

            If fnAbreTablaAux(iAux2, iArt, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStkPR, iDPPro, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxPmc, iArt, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxLot, iLot, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxRecDet, iDRec, Me.Name) = False Then Exit Function



            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'pCalcularPVP = True ---> Calcula el PVP aplicando % al Neto Unitario
    'pCalcularPVP = False --> Calcula el % aplicado sobre PVP
    Private Function fnAplicarPorcentajePVP(Optional pCalcularPVP As Boolean = True) As Double

        fnAplicarPorcentajePVP = 0

        If aNumG(IdxNetU).Value = 0 Then Exit Function

        Try

            If pCalcularPVP = True Then 'Aplicar % sobre el Neto Unitario para obtener el PVP
                If vRegArt("BenefSobreVenta") = "S" Then 'Aplicar % sobre venta 
                    fnAplicarPorcentajePVP = fnCalculoDecimales(aNumG(IdxNetU).Value / ((100 - aNumG(IdxAp).Value) / 100), vDecimales.Venta)
                Else 'Aplicar % sobre costo
                    If aNumG(IdxAp).Value = 0 Then
                        fnAplicarPorcentajePVP = aNumG(IdxNetU).Value
                        Exit Function
                    End If
                    fnAplicarPorcentajePVP = fnCalculoDecimales((aNumG(IdxAp).Value * aNumG(IdxNetU).Value) / 100 + aNumG(IdxNetU).Value, vDecimales.Venta)
                End If
            Else 'Obtener el % aplicado en el PVP
                If aNumG(IdxPVP).Value = 0 Then Exit Function
                If vRegArt("BenefSobreVenta") = "S" Then 'Aplicar % sobre venta 
                    fnAplicarPorcentajePVP = fnCalculoDecimales(100 - ((aNumG(IdxNetU).Value / aNumG(IdxPVP).Value) * 100), 2)
                Else
                    fnAplicarPorcentajePVP = fnCalculoDecimales(((aNumG(IdxPVP).Value - aNumG(IdxNetU).Value) * 100) / aNumG(IdxNetU).Value, 2)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnComprobarTipoMovimiento() As Boolean

        fnComprobarTipoMovimiento = False

        If CGrid.Text(sv.Value, vCTMov) = "" Then 'LINEA NUEVA
            If aAlfG(IdxTMov).Text = "" Then
                '---- Activar controles -----------------
                'aAlfG(IdxTMov).ReadOnly = False
                aAlfG(IdxRef).Texto_Enabled = True
                '----------------------------------------
                Exit Function
            End If
        End If

        Try
            '---- Comprobar Tipo Movimiento -----------
            If aAlfG(IdxTMov).Text.Length <> 2 Then 'PEDIDO IMPORTADO
                If CGrid.Text(sv.Value, vCTMov) = "" Then 'LINEA NUEVA
                    'aAlfG(IdxTMov).ReadOnly = False
                    aAlfG(IdxRef).Texto_Enabled = True
                Else 'PEDIDO IMPORTADO
                    'aAlfG(IdxTMov).ReadOnly = True
                    aAlfG(IdxRef).Texto_Enabled = False
                    fnComprobarTipoMovimiento = True
                End If

                '---- Activar/Desactivar controles numericos ---------------------
                aNumG(IdxPre).Texto_Enabled = True
                aNumG(IdxDt1).Texto_Enabled = True
                aNumG(IdxDt2).Texto_Enabled = True
                aNumG(IdxDt3).Texto_Enabled = True
                aNumG(IdxDt4).Texto_Enabled = True
                'aNumG(IdxAp).Texto_Enabled = True
                'aNumG(IdxPVP).Texto_Enabled = True
                aChkG(IdxX).Enabled = True
                '-----------------------------------------------------------------                    

                '---- Activar/Desactivar %Ap y PVP ---------------------------------------------
                If aAlfG(IdxRef).Text.ToUpper = "NR" Or aAlfG(IdxRef).Text = "." Then
                    'aNumG(IdxAp).Texto_Enabled = False
                    'aNumG(IdxPVP).Texto_Enabled = False
                Else
                    If aAlfG(IdxRef).Text <> "" Then
                        'aNumG(IdxAp).Texto_Enabled = fnLeerCheck(vRegArt("ModPVPCompras"))
                        'aNumG(IdxPVP).Texto_Enabled = aNumG(IdxAp).Texto_Enabled
                    End If
                End If
                '-------------------------------------------------------------------------------
            Else

                '---- Activar controles -----------------
                'aAlfG(IdxTMov).ReadOnly = False
                aAlfG(IdxRef).Texto_Enabled = True
                '----------------------------------------

                '---- Activar / desactivar controles numericos ---------------------
                If aAlfG(IdxTMov).Text = "30" Or aAlfG(IdxTMov).Text = "40" Then
                    'aNumG(IdxURec).HabilitaEnter = False
                    aNumG(IdxPre).Texto_Enabled = False
                    aNumG(IdxDt1).Texto_Enabled = False
                    aNumG(IdxDt2).Texto_Enabled = False
                    aNumG(IdxDt3).Texto_Enabled = False
                    aNumG(IdxDt4).Texto_Enabled = False
                    'aNumG(IdxAp).Texto_Enabled = False
                    'aNumG(IdxPVP).Texto_Enabled = False
                    aChkG(IdxX).Enabled = False
                Else
                    'aNumG(IdxURec).HabilitaEnter = True
                    aNumG(IdxPre).Texto_Enabled = True
                    aNumG(IdxDt1).Texto_Enabled = True
                    aNumG(IdxDt2).Texto_Enabled = True
                    aNumG(IdxDt3).Texto_Enabled = True
                    aNumG(IdxDt4).Texto_Enabled = True
                    'aNumG(IdxAp).Texto_Enabled = True
                    'aNumG(IdxPVP).Texto_Enabled = True
                    aChkG(IdxX).Enabled = True

                    '---- Activar/Desactivar %Ap y PVP ---------------------------------------------
                    If aAlfG(IdxRef).Text.ToUpper = "NR" Or aAlfG(IdxRef).Text = "." Then
                        'aNumG(IdxAp).Texto_Enabled = False
                        'aNumG(IdxPVP).Texto_Enabled = False
                    Else
                        If aAlfG(IdxRef).Text <> "" Then
                            'aNumG(IdxAp).Texto_Enabled = fnLeerCheck(vRegArt("ModPVPCompras"))
                            'aNumG(IdxPVP).Texto_Enabled = aNumG(IdxAp).Texto_Enabled
                        End If
                    End If
                    '-------------------------------------------------------------------------------
                End If
                '-------------------------------------------------------------------

                fnComprobarTipoMovimiento = True
            End If
            '------------------------------------------
        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Function

    'DEVUELVE 'False' si dió algún error al grabar la Cabecera
    Private Function fnGrabarCabecera() As Boolean

        fnGrabarCabecera = False
        vNuevoRegistro = False

        Try
            If SDbl(aAlf(0).Tag) = 0 Then
                lsTablas(iCRec).AddNew()
            Else
                lsTablas(iCRec).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iCRec).Fila("Numero") = aAlf(0).Text
            lsTablas(iCRec).Fila("Proveedor") = aAlf(1).Text
            lsTablas(iCRec).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iCRec).Fila("RecepcionadoPor") = aAlf(2).Text
            lsTablas(iCRec).Fila("Portes") = aNum(7).Value
            lsTablas(iCRec).Fila("DesOtrosCargos") = aAlf(3).Text
            lsTablas(iCRec).Fila("ImpOtrosCargos") = aNum(8).Value
            lsTablas(iCRec).Fila("DtoPPago") = aNum(4).Value
            lsTablas(iCRec).Fila("TotalDocumento") = aNum(0).Value

            If SDbl(aAlf(0).Tag) = 0 Then
                aAlf(0).Tag = lsTablas(iCRec).Insert(True)
                vNuevoRegistro = True
            Else
                lsTablas(iCRec).Update()
            End If

            If lsTablas(iCRec).Status <> 0 Then
                sbERRORES(lsTablas(iCRec), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Function
            Else
                '---- actualizar los datos de las lineas del documento --------------
                '(por si se cambian en cabecera una vez que ya esta grabado)
                If lsTablas(iDRec).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDRec).Tabla_Parseada & " SET [FechaRecep]=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " WHERE numero='" & aAlf(0).Text & "' and Proveedor='" & aAlf(1).Text & "'") = False Then
                    sbERRORES(lsTablas(iDRec), Name, "[Numero=" & aAlf(0).Text & "][Proveedor=" & aAlf(1).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
                '--------------------------------------------------------------------
                fnGrabarCabecera = True
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCRec).Tabla & " grabado.", vCodOper, "[N.Documento=" & aAlf(0).Text & "][Proveedor=" & aAlf(1).Text & "]")

                ' Leo para Bloquear el registro
                If vNuevoRegistro = True Then
                    lsTablas(iCRec).GetEqual("Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "'")
                    lsTablas(iCRec).BloqueaRegistro()
                End If

            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'Grabar línea
    '(Devuelve el ID de la línea)
    Private Function fnGrabarLinea() As Integer
        Dim vReordena As Boolean = False
        Dim vExisteLinea As Boolean = False
        Dim vFinReordena As Integer
        Dim vUnidRecibidas As Double = 0
        Dim vErr As Integer = 0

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

            vExisteLinea = lsTablas(iDRec).GetEqual("Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' AND Linea=" & vNLinea)
            vErr = vErr + 1

            If vExisteLinea And vReordena Then 'REORDENAR LINEAS
                vFinReordena = Int(vNLinea / 100 + 1) * 100
                vErr = vErr + 1
                If lsTablas(iAuxRecDet).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Abierta Then
                    sbGrabarSQLlog(lsTablas(iAuxRecDet), Name, "[Estado Conexión=" & lsTablas(iAuxRecDet).EstadoConexion & "][Linea=" & vErr & "]")
                End If
                vErr = vErr + 1
                If lsTablas(iAuxRecDet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iAuxRecDet).Tabla_Parseada & " SET Linea=Linea+1 WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' AND Linea>=" & vNLinea & " AND Linea<" & vFinReordena) = False Then
                    sbGrabarSQLlog(lsTablas(iAuxRecDet), Name, "Linea=" & vErr & "]")
                    MsgBox("Error al insertar línea: " & lsTablas(iAuxRecDet).ErrorMsg, MsgBoxStyle.Critical)
                    Exit Function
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

            If vExisteLinea = False Then
                lsTablas(iDRec).AddNew()
            Else
                lsTablas(iDRec).GetEqual("Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' AND Linea=" & vNLinea)

                '---- DESACTUALIZAR PEDIDO --------------------------------------
                vErr = vErr + 1

                If Len(CGrid.Text(sv.Value - 1, vCTMov)) > 2 And CGrid.Text(sv.Value - 1, vCRef) <> "." Then
                    Try
                        sbActualizarLineaPedido(lsTablas(iDRec).Fila("AnoPedido"), lsTablas(iDRec).Fila("NumPedido").ToString.Substring(0, 3), lsTablas(iDRec).Fila("NumPedido").ToString.Substring(4), lsTablas(iDRec).Fila("LineaPedido"), CGrid.Value(sv.Value - 1, vCUPed), CGrid.Value(sv.Value - 1, vCUPed) - CGrid.Value(sv.Value - 1, vCUPen), lsTablas(iDRec).Fila("Unidades") * -1)
                    Catch ex As Exception
                        sbOnERROR(Me.Name, ex.ToString, "[Año pedido = " & lsTablas(iDRec).Fila("AnoPedido") & "] [ Serie = " & lsTablas(iDRec).Fila("NumPedido").ToString.Substring(0, 3) & "][ Numero = " & lsTablas(iDRec).Fila("NumPedido").ToString.Substring(4) & "][Linea=" & vErr & "]")
                    End Try
                    vUnidRecibidas = (CGrid.Value(sv.Value - 1, vCUPed) - CGrid.Value(sv.Value - 1, vCUPen)) - lsTablas(iDRec).Fila("Unidades") 'desactualizar unidades recibidas

                    'ACTUALIZAR CABECERA PEDIDO
                    vErr = vErr + 1
                    Try
                        sbActualizarSituacionCabeceraPedido(CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(9))
                    Catch ex As Exception
                        sbOnERROR(Me.Name, ex.ToString, "[Año pedido = " & CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(0, 4) & "] [ Serie = " & CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(5, 3) & "][ Numero = " & CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(9) & "][Linea=" & vErr & "]")
                    End Try
                End If
                '----------------------------------------------------------------
            End If

            lsTablas(iDRec).Fila("Numero") = aAlf(0).Text
            lsTablas(iDRec).Fila("Proveedor") = aAlf(1).Text
            lsTablas(iDRec).Fila("Linea") = vNLinea

            If Len(CGrid.Text(sv.Value - 1, vCTMov)) > 2 Then
                lsTablas(iDRec).Fila("TipoDocu") = "R" 'C=Compra / R=Recepción Pedido                
                lsTablas(iDRec).Fila("AnoPedido") = Grid(Grid.Row - 1, vCTMov).ToString.Substring(0, 4)  'Año Pedido del fichero del pedido / Tipo Movimiento (10/20/30/40)
                lsTablas(iDRec).Fila("NumPedido") = Grid(Grid.Row - 1, vCTMov).ToString.Substring(5) 'Nº PEDIDO
            Else
                lsTablas(iDRec).Fila("TipoDocu") = "C" 'C=Compra / R=Recepción Pedido
                lsTablas(iDRec).Fila("AnoPedido") = Grid(Grid.Row - 1, vCTMov) 'Año del fichero del Pedido / Tipo Movimiento (10/20/30/40)
                lsTablas(iDRec).Fila("NumPedido") = "" 'Nº PEDIDO
            End If

            lsTablas(iDRec).Fila("LineaPedido") = CGrid.Value(sv.Value - 1, vCLPe)
            lsTablas(iDRec).Fila("Referencia") = CGrid.Text(sv.Value - 1, vCRef)
            lsTablas(iDRec).Fila("Descripcion") = CGrid.Text(sv.Value - 1, vCDes)
            lsTablas(iDRec).Fila("Unidades") = CGrid.Value(sv.Value - 1, vCURec)
            If Grid(Grid.Row - 1, vCTMov) = "30" Or Grid(Grid.Row - 1, vCTMov) = "40" Then
                lsTablas(iDRec).Fila("Precio") = 0
                lsTablas(iDRec).Fila("Dto1") = 0
                lsTablas(iDRec).Fila("Dto2") = 0
                lsTablas(iDRec).Fila("Dto3") = 0
                lsTablas(iDRec).Fila("Dto4") = 0
                lsTablas(iDRec).Fila("NetoUnitario") = 0
                lsTablas(iDRec).Fila("ImporteLinea") = 0
                lsTablas(iDRec).Fila("Trazabilidad") = 0
                lsTablas(iDRec).Fila("PorcenAplicado") = 0
                lsTablas(iDRec).Fila("PVP") = 0
            Else
                lsTablas(iDRec).Fila("Precio") = CGrid.Value(sv.Value - 1, vCPre)
                lsTablas(iDRec).Fila("Dto1") = CGrid.Value(sv.Value - 1, vCDt1)
                lsTablas(iDRec).Fila("Dto2") = CGrid.Value(sv.Value - 1, vCDt2)
                lsTablas(iDRec).Fila("Dto3") = CGrid.Value(sv.Value - 1, vCDt3)
                lsTablas(iDRec).Fila("Dto4") = CGrid.Value(sv.Value - 1, vCDt4)
                lsTablas(iDRec).Fila("NetoUnitario") = CGrid.Value(sv.Value - 1, vCNetU)
                lsTablas(iDRec).Fila("ImporteLinea") = CGrid.Value(sv.Value - 1, vCImpLin)
                lsTablas(iDRec).Fila("PorcenAplicado") = CGrid.Value(sv.Value - 1, vCAp)
                lsTablas(iDRec).Fila("PVP") = CGrid.Value(sv.Value - 1, vCPVP)
            End If
            lsTablas(iDRec).Fila("Trazabilidad") = CGrid.Text(sv.Value - 1, vCTra)
            lsTablas(iDRec).Fila("Lote") = CGrid.Text(sv.Value - 1, vCLot)
            lsTablas(iDRec).Fila("FechaCad") = fnValidaFecha(CGrid.Text(sv.Value - 1, vCFCad), SentidoFecha.F_Grabar)
            lsTablas(iDRec).Fila("Almacen") = CGrid.Text(sv.Value - 1, vCAl)
            lsTablas(iDRec).Fila("PrecioActualizado") = ""
            lsTablas(iDRec).Fila("FechaRecep") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)

            If vExisteLinea = False Then
                Grid.set_TextMatrix(sv.Value - 1, vCId, lsTablas(iDRec).Insert(True))
                fnGrabarLinea = CGrid.Value(sv.Value - 1, vCId)
            Else
                fnGrabarLinea = lsTablas(iDRec).Fila("Id")
                lsTablas(iDRec).Update()
            End If

            vErr = vErr + 1

            If lsTablas(iDRec).Status = 0 Then
                '---- ACTUALIZAR DATOS ARTICULO ---------------------
                If Grid(Grid.Row - 1, vCTMov) = "10" Or Grid(Grid.Row - 1, vCTMov) = "30" Or Len(CGrid.Text(sv.Value - 1, vCTMov)) > 2 Then 'entradas
                    If Grid(Grid.Row - 1, vCTMov) <> "30" Then
                        sbActualizarCostosEscandallo(CGrid.Text(sv.Value - 1, vCRef), CGrid.Value(sv.Value - 1, vCNetU), CGrid.Value(sv.Value - 1, vCPVP))

                        If vExisteLinea = False Then
                            sbActualizaDatosArticulo(CGrid.Text(sv.Value - 1, vCRef), 0, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), CGrid.Value(sv.Value - 1, vCNetU))
                        Else
                            sbActualizaDatosArticulo(CGrid.Text(sv.Value - 1, vCRef), 0, 0, CGrid.Value(sv.Value - 1, vCNetU))
                        End If
                    End If
                End If
                '--------------------------------------------------------

                'CREAR LOTE NUEVO 
                If CGrid.Text(sv.Value - 1, vCTra) = "S" And CGrid.Text(sv.Value - 1, vCLot) <> "" Then
                    sbCrearLote(CGrid.Text(sv.Value - 1, vCRef), CGrid.Text(sv.Value - 1, vCLot), CGrid.Text(sv.Value - 1, vCFCad), aFec(0).Text)
                End If

                '---- ACTUALIZAR PEDIDO -------------------------------
                If Len(CGrid.Text(sv.Value - 1, vCTMov)) > 2 And CGrid.Text(sv.Value - 1, vCRef) <> "." Then
                    'ACTUALIZAR ESTADO LINEA PEDIDO
                    sbActualizarLineaPedido(CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(9), CGrid.Value(sv.Value - 1, vCLPe), CGrid.Value(sv.Value - 1, vCUPed), vUnidRecibidas, CGrid.Value(sv.Value - 1, vCURec))
                    CGrid.Text(sv.Value - 1, vCUPen) = CGrid.Text(sv.Value - 1, vCUPed) - CGrid.Text(sv.Value - 1, vCURec)

                    'ACTUALIZAR CABECERA PEDIDO
                    sbActualizarSituacionCabeceraPedido(CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(0, 4), CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(5, 3), CGrid.Text(sv.Value - 1, vCTMov).ToString.Substring(9))
                End If
                '-------------------------------------------------------
            Else
                vNLinea = 0
                fnGrabarLinea = 0
                sbERRORES(lsTablas(iDRec), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

            Grid.set_TextMatrix(sv.Value - 1, vCNLin, vNLinea) 'Nº orden linea
            '==========================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    'COMPRUEBA LA SITUACION DE LAS LINEAS DEL PEDIDO Y  ACTUALIZA LA CABECERA DEL PEDIDO
    '(0=PENDIENTE / 1=RECIBIDO / 2=ANULADO)
    Private Sub sbActualizarSituacionCabeceraPedido(pAñoPedido As String, pSerie As String, pNumero As String)
        Dim vSelectLineasPendientes As String = "(Select count(id) FROM " & lsTablas(iDPPro).Tabla_Parseada & " where serie='" & pSerie & "' AND numero='" & pNumero & "' and año='" & pAñoPedido & "' AND situacion='0' and referencia <> '.') as LineasPendientes"
        Dim vSelectFecha1Recep As String = "(select min(fecha1recep) from " & lsTablas(iDPPro).Tabla_Parseada & " where serie='" & pSerie & "' AND numero='" & pNumero & "' and año='" & pAñoPedido & "'  and fecha1recep>0  and referencia <> '.') as Recep1"
        Dim vSit As String = "3" 'En Curso
        Dim vFecha1Recep As Integer = 0
        Dim vFechaUltRecep As Integer = 0
        Dim vFechaSit As Integer = 0
        Dim vErr1 As Integer = 0
        '==================================================================================================
        'CONSULTAR EL DETALLE DEL PEDIDO PARA ACTUALIZAR LA CABECERA
        '  - Nº Lineas Pendientes
        '  - Fecha 1ª Recepción
        '  - Fecha última recepción
        '==================================================================================================
        vErr1 = vErr1 + 1
        fnAbreTablaAux(iAux1, iDPPro, Me.Name)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("select " & vSelectLineasPendientes & ", " & vSelectFecha1Recep & ", max(FechaUltRecep) as UltimaRecep FROM " & lsTablas(iDPPro).Tabla_Parseada & " where serie='" & pSerie & "' AND numero='" & pNumero & "' and año='" & pAñoPedido & "'")

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vFecha1Recep = SDbl(vSQL("Recep1") & "")
                    vFechaUltRecep = vSQL("UltimaRecep")
                    If vSQL("LineasPendientes") = 0 Then
                        vSit = "1" 'completo
                        vFechaSit = vFechaUltRecep
                    End If
                    Exit Do
                Loop
            End If

            '==================================================================================================
            'ACTUALIZAR LA SITUACION DE CABECERA DEL PEDIDO
            '==================================================================================================
            vErr1 = vErr1 + 1
            If lsTablas(iCPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCPPro).Tabla_Parseada & " SET Situacion='" & vSit & "',FechaSituacion=" & vFechaSit & ",Fecha1Recep=" & vFecha1Recep & ",FechaUltRecep=" & vFechaUltRecep & " WHERE SERIE='" & pSerie & "' AND numero='" & pNumero & "' and año='" & pAñoPedido & "'") = False Then
                sbERRORES(lsTablas(iCPPro), Name, "[AñoPedido=" & pAñoPedido & "][Serie=" & pSerie & "][Numero=" & pNumero & "][Linea=" & vErr1 & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If
            '==================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vSQL.Close()
        vSQL = Nothing
        '==================================================================================================

    End Sub

    Private Sub sbActualizarLineaPedido(pAñoPedido As String, pSerie As String, pNumero As String, pNLineaPedido As Integer, pUnidadesPedidas As Double, pUnidadesRecibidas As Double, pUnidadesRecepcion As Double, Optional pCerrarLinea As Boolean = False)
        Dim vSitLinea As String = "0"
        Dim vActualizarFecha1Recep As String = ""  'cadena para actualizar el campo Fecha1Recep
        Dim vActualizarFechaUltRecep As String = "" 'cadena para actualizar el campo FechaUltRecep                

        Try
            '---- Actualizar Fecha 1ª Recepcion -------------------------------------
            '(solo en grabación de linea, no en desactualización ni eliminación)
            If pUnidadesRecepcion > 0 And pUnidadesRecibidas = 0 Then 'primera recepción de la línea
                vActualizarFecha1Recep = ",Fecha1Recep=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) 'cadena para actualizar el campo Fecha1Recep
            End If
            '-------------------------------------------------------------------------

            '---- Actualizar Fecha ultima Recepcion -------------------------------------
            If pUnidadesRecepcion > 0 Then 'linea recepcionada
                vActualizarFechaUltRecep = ",FechaUltRecep=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            End If
            '-------------------------------------------------------------------------

            If pCerrarLinea = True Then
                vSitLinea = "1"
            Else
                vSitLinea = IIf(pUnidadesPedidas <= pUnidadesRecibidas + pUnidadesRecepcion, "1", "0")
            End If


            If lsTablas(iDPPro).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPPro).Tabla_Parseada & " SET UniRecep=UniRecep+" & Replace(pUnidadesRecepcion, ",", ".") & ", Situacion='" & vSitLinea & "'" & vActualizarFecha1Recep & vActualizarFechaUltRecep & " WHERE Serie='" & pSerie & "' and numero='" & pNumero & "' and año='" & pAñoPedido & "' and Linea=" & pNLineaPedido) = False Then
                sbERRORES(lsTablas(iDPPro), Name, "[AñoPedido=" & pAñoPedido & "][Serie=" & pSerie & "][Numero=" & pNumero & "][NLineaPedido=" & pNLineaPedido & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarPrecios()
        Dim vCosto As Double = 0

        'ACTUALIZAR P.M.COSTO DEL ARTICULO
        Try

            fnAbreTablaAux(iAux1, iDRec, Me.Name) 'Auxiliar para leer lineas

            Dim vSQL As String = "SELECT TipoDocu, AnoPedido, referencia, unidades, NetoUnitario, PorcenAplicado, PVP FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' ORDER BY Linea"

            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False
                If lsTablas(iAux1).Lector("AnoPedido") = "10" Or lsTablas(iAux1).Lector("TipoDocu") = "R" Then
                    sbActualiza_Precio_Medio_Costo(lsTablas(iAux1).Lector("referencia"), lsTablas(iAux1).Lector("unidades"), lsTablas(iAux1).Lector("NetoUnitario"), aNum(1).Value, aNum(7).Value + aNum(8).Value, aNum(0).Value, lsTablas(iAux1).Lector("PorcenAplicado"), lsTablas(iAux1).Lector("PVP"))
                End If
            Loop

            lsTablas(iAux1).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbAnterior()

        Try
            If lsTablas(iCRec).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iCRec).MoveLast()
            Else
                lsTablas(iCRec).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCRec).MovePrevious()
            End If

            If lsTablas(iCRec).Status <> 0 And lsTablas(iCRec).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCRec), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(2).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar()

        Try

            If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() : Exit Sub

            If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                aAlf(2).Focus()
                Exit Sub
            End If

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(2).Focus()
                Exit Sub
            End If


            '---- ELIMINAR RECEPCION ----------------------------------
            lsTablas(iCRec).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iCRec).Delete()

            If lsTablas(iCRec).Status <> 0 Then
                sbERRORES(lsTablas(iCRec), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else

                'Eliminar líneas
                If lsTablas(iDRec).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "'") = True Then
                    '=========================================================================================
                    'COMPROBAR SI HAY LINEAS IMPORTADAS DE PEDIDOS
                    '(Si tiene pedido actualizar estado del pedido)
                    '=========================================================================================
                    For vLinea = 1 To sv.Maximum - 1
                        If CGrid.Text(vLinea, vCRef) <> "." And CGrid.Text(vLinea, vCRef).ToString.ToUpper <> "NR" Then
                            If Len(Grid(vLinea, vCTMov)) > 2 Then
                                '                                                                                                                                                                                                                                                     [       (Unidades pedidas - Unidades pendientes) = Unidades recibidas      ]                                          
                                sbActualizarLineaPedido(CGrid.Text(vLinea, vCTMov).ToString.Substring(0, 4), CGrid.Text(vLinea, vCTMov).ToString.Substring(5, 3), CGrid.Text(vLinea, vCTMov).ToString.Substring(9), CGrid.Value(vLinea, vCLPe), CGrid.Value(vLinea, vCUPed), CGrid.Value(vLinea, vCUPed) - CGrid.Value(vLinea, vCUPen), CGrid.Value(vLinea, vCURec) * -1)

                                'ACTUALIZAR CABECERA PEDIDO
                                sbActualizarSituacionCabeceraPedido(CGrid.Text(vLinea, vCTMov).ToString.Substring(0, 4), CGrid.Text(vLinea, vCTMov).ToString.Substring(5, 3), CGrid.Text(vLinea, vCTMov).ToString.Substring(9))
                            End If
                        End If

                        '---- 16/07/2020 (Quitado para no eliminar el lote del maestro de lotes)
                        '' Compruebo que si el lote es creado en esta linea
                        'If CGrid.Text(vLinea, vCLot).ToString.Trim <> "" Then
                        '    Dim vComandSQL As New SqlClient.SqlCommand("DELETE FROM " & lsTablas(iLot).Tabla_Parseada & " WHERE Referencia='" & CGrid.Text(vLinea, vCRef).ToString.Trim & "' and Lote='" & CGrid.Text(vLinea, vCLot).ToString.Trim & "' and FechaLote='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "'", sqlConexion)

                        '    Try

                        '        If vComandSQL.ExecuteNonQuery() > 0 Then
                        '            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iLot).Tabla & " eliminado.", vCodOper, "[Referencia=" & CGrid.Text(vLinea, vCRef).ToString.Trim & "][Lote=" & CGrid.Text(vLinea, vCLot).ToString.Trim & "][Fecha Lote=" & aFec(0).Text & "]")
                        '        End If
                        '    Catch ex As Exception
                        '        MsgBox("Error al eliminar la línea." & vbCrLf & lsTablas(iLot).ErrorDesc, MsgBoxStyle.Critical)
                        '    End Try

                        '    vComandSQL.Dispose()
                        'End If
                        '------------------------------------------------------------------------
                    Next
                    '=========================================================================================


                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCRec).Tabla & " eliminado.", vCodOper, "[Numero=" & aAlf(0).Text & "][Proveedor=" & aAlf(1).Text & "]")
                Else
                    MsgBox("Error al eliminar las líneas del documento." & vbCrLf & lsTablas(iDRec).ErrorDesc, MsgBoxStyle.Critical)
                End If
            End If
            '-------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        '=========================================================================================

        aAlf(0).Focus()

    End Sub

    Private Sub sbCalcularApPVP(Optional pCalcularPorcentaje As Boolean = False)

        If pCalcularPorcentaje = False Then 'CALCULAR PVP
            aNumG(IdxPVP).Value = fnAplicarPorcentajePVP()
        Else 'Obtener %aplicado
            aNumG(IdxAp).Value = fnAplicarPorcentajePVP(False)
            If aNumG(IdxAp).Value > 999.99 Then aNumG(IdxAp).Value = 0
        End If

    End Sub

    Private Sub sbCalcularTotalLinea__()
        Dim vImpDto As Double = 0
        Dim vImpNetoUni As Double = aNumG(IdxPre).Value  'Importe Neto Unitario

        Try

            '---- APLICAR DESCUENTOS ------------------------------------------------------------------
            'Aplicar %Dto1
            If aNumG(IdxDt1).Value <> 0 Then
                vImpDto = fnCalculoDecimales((aNumG(IdxPre).Value * aNumG(IdxDt1).Value) / 100, vDecimales.Costo)
                vImpNetoUni = aNumG(IdxPre).Value - vImpDto
            End If
            'Aplicar %Dto2
            If aNumG(IdxDt2).Value <> 0 Then
                vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt2).Value) / 100, vDecimales.Costo)
                vImpNetoUni = vImpNetoUni - vImpDto
            End If
            'Aplicar %Dto3
            If aNumG(IdxDt3).Value <> 0 Then
                vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt3).Value) / 100, vDecimales.Costo)
                vImpNetoUni = vImpNetoUni - vImpDto
            End If
            'Aplicar %Dto4
            If aNumG(IdxDt4).Value <> 0 Then
                vImpDto = fnCalculoDecimales((vImpNetoUni * aNumG(IdxDt4).Value) / 100, vDecimales.Costo)
                vImpNetoUni = vImpNetoUni - vImpDto
            End If
            '-------------------------------------------------------------------------------------------

            aNumG(IdxNetU).Value = vImpNetoUni

            '---- IMPORTE TOTAL LINEA ------------------------------------------------------------------
            aNumG(IdxImpLin).Value = fnCalculoDecimales(aNumG(IdxURec).Value * aNumG(IdxNetU).Value, vDecimales.TotLineaVenta)
            '-------------------------------------------------------------------------------------------

            '---- CALCULAR %AP Y PVP ------------------------------------------------------------------
            'If aNumG(IdxAp).Texto_Enabled = True Then
            'sbCalcularApPVP()
            'End If
            '-------------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCalcularTotalDocumento()
        Dim vSQLSuma As String = "(select isnull(SUM(ImporteLinea),0) FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' and (TipoDocu ='R' or AnoPedido ='10'))"
        Dim vSQLResta As String = "(select isnull(SUM(ImporteLinea),0) FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' and (AnoPedido ='20'))"
        vSQL = "select numero,proveedor,(" & vSQLSuma & "-" & vSQLResta & ") as Total FROM " & lsTablas(iDRec).Tabla_Parseada & " WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "'"
        Dim vTotalLineas As Double = 0

        Try

            lsTablas(iDRec).Lector_Cargar(vSQL)

            Do Until lsTablas(iDRec).Lector.Read = False
                vTotalLineas = lsTablas(iDRec).Lector("Total")
            Loop


            '==================================================================================
            'Importe Dto.P.P.
            '==================================================================================
            If aNum(4).Value = 0 Then
                aNum(1).Value = 0
            Else
                aNum(1).Value = fnCalculoDecimales((vTotalLineas + aNum(7).Value + aNum(8).Value) * (aNum(4).Value / 100), 2)
            End If
            '==================================================================================

            'Total Documento
            aNum(0).Value = vTotalLineas + aNum(7).Value + aNum(8).Value - aNum(1).Value

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iDRec).Lector_Cerrar()

    End Sub

    Private Sub sbConfiguracionGrid_Stock()

        Try
            '======================================================================================================================
            'CONFIGURAR GRID
            '======================================================================================================================            
            GridA.Rows = 1
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpFontBold, 0, 0, 0, GridA.Cols - 1) = True 'Poner Negrita a cabeceras
            GridA.set_ColHidden(vCCodAl, True) 'Ocultar columna 'Código Almacén'

            '---- Tipo datos de columna ---------------------------------------------
            GridA.set_ColDataType(vCAU, GetType(Double)) 'Stock actual unidades
            '------------------------------------------------------------------------

            If vDecimales.Unidades > 0 Then
                GridA.set_ColFormat(vCAU, "#,##0." & StrDup(vDecimales.Unidades, "0"))
            Else
                GridA.set_ColFormat(vCAU, "#,##0")
            End If
            GridA.set_TextMatrix(0, vCAlSt, "Almacén")
            GridA.set_ColWidth(vCAlSt, 160)
            GridA.set_TextMatrix(0, vCAU, "Stock Actual") 'Actual                
            GridA.set_ColWidth(vCAU, 85)

            'Ancho Grid
            GridA.Width = GridA.get_ColWidth(vCAlSt) + GridA.get_ColWidth(vCAU)

            '---- Alineación de columnas -----------------------------------------------            
            GridA.set_FixedAlignment(vCAU, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignRightCenter)
            GridA.set_ColAlignment(vCAlSt, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignLeftCenter)
            '---------------------------------------------------------------------------



            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================
            vCadenaAlmacenes = "|"
            lsTablas(iAlm).Lector_Cargar("codigo,nombre,Actualiza", lsTablas(iAlm).Tabla, "", "codigo")
            Do Until lsTablas(iAlm).Lector.Read = False
                'GridA.AddItem(lsTablas(iAlm).Lector("Codigo") & vbTab & lsTablas(iAlm).Lector("Codigo") & "-" & lsTablas(iAlm).Lector("Nombre"))
                GridA.AddItem(lsTablas(iAlm).Lector("Codigo") & IIf(lsTablas(iAlm).Lector("Actualiza") = True, "S", "N") & vbTab & lsTablas(iAlm).Lector("Codigo") & "-" & lsTablas(iAlm).Lector("Nombre"))
                vCadenaAlmacenes = vCadenaAlmacenes + lsTablas(iAlm).Lector("Codigo") + "|"
            Loop
            lsTablas(iAlm).Lector_Cerrar()
            If GridA.Rows < 5 Then GridA.Rows = 5
            GridA.Tag = lsTablas(iAlm).TotalRecords 'guardar el nº de almacenes cargados (para limpiar las celdas)
            '======================================================================================================================



            '======================================================================================================================
            'CONFIGURAR PROPIEDADES SEGUN LINEAS CARGADAS
            '======================================================================================================================
            'Color columnas stock actual
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpForeColor, 1, vCAU) = Color.Blue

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

        vCargandoGrid = True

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
            '                     0              1        2    3      4       5        6         7      8       9      10         11          12       13         14       15       16           17      18       19       20   21    22           23               24
            CGrid.Titulos = "T.Mov/Nº Pedido|Referencia| Al |U.Ped |U.Pend |U.Rec | Precio  | %Dto. | %Dto. | %Dto. | %Dto. | Neto Uni.  |  Total   | %Ap   |   P.V.P.   |X   |Descripcion|Trazabilidad|Lote|F.Caducidad|NLinea|Id|NLinPedido|Referencia Provedor|TipoArt"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5
            CGrid.NumCar = "15150209091012050505051212051201"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2                      3                                              4                                              5                                                  6                       7 8 9 0                    1                                                   2                             3                      4                           5
            CGrid.Decimales = "000500" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & "02020202" & vDecimales.Costo.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0") & "02" & vDecimales.Venta.ToString.PadLeft(2, "0") & "00"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123456789012345
            CGrid.Alinear = "0021111111111112"
            CGrid.AlinearCab = "2222222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123456789012345
            CGrid.TipoCampo = "AAANNNNNNNNNNNNC"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 25
            CGrid.ColInvisible = 9

            CGrid.Config_Grid()

            pnDesArticulo.Left = BtnG_07.Left + BtnG_07.Width + 1
            Pndesrefpro.Left = pnDesArticulo.Left + pnDesArticulo.Width + 1

            CGrid.ListaDeImagenes(vCX, imageList1)

            aNumG(IdxUPed).Texto_Enabled = False
            aNumG(IdxUPen).Texto_Enabled = False
            ' aNumG(IdxNetU).Texto_Enabled = False
            aNumG(IdxImpLin).Texto_Enabled = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfG(IdxTMov).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If fnCamposObligatoriosOK(Me) = False Then Exit Sub

        '---- Datos obligatorios de la Grid -----------------------------
        If aAlfG(IdxRef).Text = "" Then 'referencia
            MsgBox("Introducir Referencia.", MsgBoxStyle.Exclamation)
            aAlfG(IdxRef).Focus()
            Exit Sub
        End If

        '---- comprobar almacen ----------------
        If aAlfG(IdxRef).Text <> "." And aAlfG(IdxRef).Text.ToUpper <> "NR" Then
            If aAlfG(IdxAl).Text = "" Then 'almacén
                MsgBox("Introducir Almacén.", MsgBoxStyle.Exclamation)
                aAlfG(IdxAl).Focus()
                Exit Sub
            Else 'comprobar si existe el almacén
                If InStr(vCadenaAlmacenes, "|" & aAlfG(IdxAl).Text & "|") = 0 Then
                    MsgBox("Almacén '" & aAlfG(IdxAl).Text & "' no existe.", MsgBoxStyle.Exclamation)
                    aAlfG(IdxAl).Focus()
                    Exit Sub
                End If
            End If
        End If
        '----------------------------------------



        ' Compruebo que no Exista otro grabando
        If SDbl(aAlf(0).Tag) = 0 Then
            If lsTablas(iCRec).GetEqual("Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "'") = True Then
                MsgBox("Esta Compra se esta Grabando en otro << TERMINAL >>", MsgBoxStyle.Exclamation)
                aAlf(0).Focus()
                Exit Sub
            End If
        End If


        sbCalcularApPVP(True)




        '=========================================================================================
        'COMPROBAR SI TIENE TRAZABILIDAD
        '=========================================================================================
        If aAlfG(IdxRef).Tag = "S" Then
            frmSelecLote.pnReferencia.Text = aAlfG(IdxRef).Text
            frmSelecLote.pnDescripcion.Text = pnDesArticulo.Text
            vLote.Lote = pnLote.Text
            vLote.FechaCad = pnFCaducidad.Text
            vLote.FechaLote = aFec(0).Text
            vLote.BienedeCompras = True

            AbreForm(frmSelecLote, True)
            frmSelecLote.Dispose()
            If vLote.Lote.Trim <> "" Then
                pnLote.Text = vLote.Lote
                pnFCaducidad.Text = vLote.FechaCad
            End If
        End If
        '=========================================================================================



        '=========================================================================================
        'GRABAR LINEA
        '   - Si no tiene Trazabilidad
        '   - Si tiene Trazabilidad y Lote seleccionado
        '=========================================================================================
        If aAlfG(IdxRef).Tag <> "S" Or (aAlfG(IdxRef).Tag = "S" And pnLote.Text <> "") Then
            Try

                CGrid.Text(sv.Value, vCDes) = pnDesArticulo.Text    'descripcion
                CGrid.Text(sv.Value, vCTArt) = pnDesArticulo.Tag    'tipo articulo
                CGrid.Text(sv.Value, vCTra) = aAlfG(IdxRef).Tag     'trazabilidad
                CGrid.Text(sv.Value, vCLot) = pnLote.Text           'Lote
                CGrid.Text(sv.Value, vCFCad) = pnFCaducidad.Text    'Fecha caducidad
                CGrid.Text(sv.Value, vCLPe) = aAlfG(IdxTMov).Tag    'nº linea pedido
                CGrid.Text(sv.Value, vCrefpro) = Pndesrefpro.Text   'Referencia Proveedor

                CGrid.BotonGrabarLinea()
                fnGrabarLinea()

                '=========================================================================================
                'COMPROBAR SI LLEVA NSERIE 
                '=========================================================================================
                If CGrid.Value(sv.Value - 1, vCURec) > 0 Then 'D2-215
                    '(Se permite la asignación de Nseries a 'Productos Terminados' y 'Intermedios' para poder indtroducir movimientos de ajuste de carenados y emisores)
                    If CGrid.Text(sv.Value - 1, vCTArt) = strTiposProductosConstantes.cProductoTerminado Or CGrid.Text(sv.Value - 1, vCTArt) = strTiposProductosConstantes.cProductoIntermedio Or CGrid.Text(sv.Value - 1, vCTArt) = strTiposProductosConstantes.cProductoComercial Or CGrid.Text(sv.Value - 1, vCTArt) = strTiposProductosConstantes.cProductoIntermedioComer Then
                        vTraspasa = CGrid.Text(sv.Value - 1, vCRef) & "|" & CGrid.Text(sv.Value - 1, vCDes)  'referencia | descripcion 
                        vTraspasa1 = aAlf(0).Text 'ndocumento
                        vTraspasa2 = CGrid.Text(sv.Value - 1, vCNLin) & "|" & CGrid.Text(sv.Value - 1, vCURec) 'linea documento | cantidad                                                        
                        vTraspasa3 = aAlf(1).Text & "|" & pnDesProveedor.Text  'cod.proveedor | nombre proveedor                    

                        '---- tipo tag para el Nº serie ------
                        Select Case CGrid.Text(sv.Value - 1, vCTArt)
                            Case strTiposProductosConstantes.cProductoTerminado
                                vTraspasa4 = strTipoTag.Emisor

                            Case strTiposProductosConstantes.cProductoIntermedio
                                vTraspasa4 = strTipoTag.Carenado

                            Case strTiposProductosConstantes.cProductoComercial
                                vTraspasa4 = strTipoTag.PComercial
                        End Select
                        '-------------------------------------

                        AbreForm(frmNSeriesCompras, True)
                        frmNSeriesCompras.Dispose()
                    End If
                End If

                'vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(IdxRef).Text & "'")
                'If IsNothing(vRegArt) = False Then
                'End If
                '=========================================================================================

                sbCalcularTotalDocumento()
                fnGrabarCabecera() 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
        End If
        '=========================================================================================

        pnLote.Text = ""
        pnFCaducidad.Text = ""

        aAlfG(IdxTMov).Focus()

    End Sub

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                aAlf(2).Focus()
                Exit Sub
            End If



            '=========================================================================================
            'COMPROBAR DEMO 
            '=========================================================================================
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iCRec).TotalRecords >= vRegistrosDEMO Then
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
            fnGrabarCabecera()
            sbActualizarPrecios() 'actualizar los P.M.Costo de los articulos
            '===========================================================================================================


            '===========================================================================================================
            'GRABAR ARCHIVO DOCUMENTAL
            '===========================================================================================================
            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                Dim vTiempoDoc As Single = 0

                If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then

                    'sbMostrarMensaje("Archivo Documental", "Generando Archivo Documental")'#borrar# - 22/08/2019
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo documental...", False)

                    sbImprimirRecepcion()

                    ''---- Comprobar si ya esta generado el archivo -------------------------
                    'Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                    '    Threading.Thread.Sleep(1000)
                    '    vTiempoDoc = vTiempoDoc + 1
                    'Loop
                    ''-----------------------------------------------------------------------

                    'Try
                    '    vArchDocu.GrabarArchivoDocumental(vRutaArchivoDocumental.Compras, vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vArchDocu.eTipoCarpeta.Compras, True)
                    'Catch ex As Exception
                    '    sbOnERROR(Name, ex.Message, "[Grabando archivo documental] - " & ex.ToString)
                    'End Try

                    sbMostrarMensaje(eTipoMensaje.Info, False)
                End If
            End If
            '===========================================================================================================



            '===========================================================================================================
            'IMPRIMIR DOCUMENTO
            '===========================================================================================================
            If MsgBox("¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If fnDialogoSeleccionaImpresora(2, 1, , aNum(0).Value) = True Then
                    sbImprimirRecepcion()
                End If
            End If
            '===========================================================================================================


            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabarLineasImportadas()
        Dim vAñoPedido As String = ""
        Dim vSerie As String = ""
        Dim vNumero As String = ""
        Dim vIDRecep As Integer = 0

        Try

            '========================================================================================
            'GRABAR LINEAS IMPORTADAS
            '========================================================================================
            '---- Indices de columnas de importacion -----------------------
            Dim vCRef As Integer = 1 'Columna Referencia
            Dim vCUPed As Integer = 2 'Columna unidades pedidas
            Dim vCURec As Integer = 3 'Columna unidades recibidas
            Dim vCNula As Integer = 4 'Columna Nula (utilizada para el espaciado)
            Dim vCAl As Integer = 5 'Columna almacen
            Dim vCURecep As Integer = 6 'Columna unidades recepcionadas
            Dim vCPre As Integer = 7 'Columna Precio
            Dim vCDt1 As Integer = 8 'Columna %Dt1
            Dim vCDt2 As Integer = 9 'Columna %Dt2
            Dim vCDt3 As Integer = 10 'Columna %Dt3
            Dim vCDt4 As Integer = 11 'Columna %Dt4
            Dim vCNetU As Integer = 12 'Columna Neto unitario
            Dim vCTot As Integer = 13 'Columna Total
            Dim vCX As Integer = 14 'Columna cerrar linea    
            Dim vCId As Integer = 15 'Columna Id
            Dim vCDes As Integer = 16 'Columna Descripción
            Dim vCLPed As Integer = 17 'línea del pedido
            Dim vCTra As Integer = 18 'Trazabilidad
            Dim vCLot As Integer = 19 'Lote
            Dim vCFCad As Integer = 20 'Fecha caducidad
            Dim vCRefpro As Integer = 21 'nº de pedido (serie-numero)
            Dim vCAPed As Integer = 22 'año del fichero del pedido
            Dim vCNPed As Integer = 23 'nº de pedido (serie-numero)


            '---- descontar indice de columnas cuando es sin kg ----            
            '--------------------------------------------------------

            vNLinea = CGrid.Value(sv.Maximum - 1, vCNLin)

            For vLinea As Short = 0 To vTraspasaGrid.Rows - 1
                vNLinea = vNLinea + 100
                lsTablas(iDRec).AddNew()
                lsTablas(iDRec).Fila("Numero") = aAlf(0).Text
                lsTablas(iDRec).Fila("Proveedor") = aAlf(1).Text
                lsTablas(iDRec).Fila("Linea") = vNLinea
                lsTablas(iDRec).Fila("TipoDocu") = "R" 'C=Compra / R=Recepción Pedido                
                lsTablas(iDRec).Fila("AnoPedido") = vTraspasaGrid(vLinea, vCAPed)   'Año del fichero del pedido 
                vAñoPedido = vTraspasaGrid(vLinea, vCAPed)
                lsTablas(iDRec).Fila("NumPedido") = vTraspasaGrid(vLinea, vCNPed)   'Nº PEDIDO (serie-numero)
                vSerie = vTraspasaGrid(vLinea, vCNPed).ToString.Substring(0, 3)   'serie
                vNumero = vTraspasaGrid(vLinea, vCNPed).ToString.Substring(4)   'numero
                lsTablas(iDRec).Fila("LineaPedido") = vTraspasaGrid(vLinea, vCLPed) 'linea de pedido
                lsTablas(iDRec).Fila("Referencia") = vTraspasaGrid(vLinea, vCRef) 'referencia
                lsTablas(iDRec).Fila("Descripcion") = vTraspasaGrid(vLinea, vCDes)
                lsTablas(iDRec).Fila("Unidades") = SDbl(vTraspasaGrid(vLinea, vCURecep))
                lsTablas(iDRec).Fila("Precio") = SDbl(vTraspasaGrid(vLinea, vCPre))
                lsTablas(iDRec).Fila("Dto1") = SDbl(vTraspasaGrid(vLinea, vCDt1))
                lsTablas(iDRec).Fila("Dto2") = SDbl(vTraspasaGrid(vLinea, vCDt2))
                lsTablas(iDRec).Fila("Dto3") = SDbl(vTraspasaGrid(vLinea, vCDt3))
                lsTablas(iDRec).Fila("Dto4") = SDbl(vTraspasaGrid(vLinea, vCDt4))
                lsTablas(iDRec).Fila("NetoUnitario") = SDbl(vTraspasaGrid(vLinea, vCNetU))
                lsTablas(iDRec).Fila("ImporteLinea") = SDbl(vTraspasaGrid(vLinea, vCTot))
                lsTablas(iDRec).Fila("Trazabilidad") = vTraspasaGrid(vLinea, vCTra)
                lsTablas(iDRec).Fila("Lote") = vTraspasaGrid(vLinea, vCLot)
                lsTablas(iDRec).Fila("FechaCad") = fnValidaFecha(vTraspasaGrid(vLinea, vCFCad), SentidoFecha.F_Grabar)
                lsTablas(iDRec).Fila("Almacen") = vTraspasaGrid(vLinea, vCAl)
                lsTablas(iDRec).Fila("PrecioActualizado") = ""
                lsTablas(iDRec).Fila("FechaRecep") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
                lsTablas(iDRec).Fila("PorcenAplicado") = 0
                lsTablas(iDRec).Fila("PVP") = 0
                vIDRecep = lsTablas(iDRec).Insert(True)

                If lsTablas(iDRec).Status = 0 Then
                    sbActualizarCostosEscandallo(vTraspasaGrid(vLinea, vCRef), SDbl(vTraspasaGrid(vLinea, vCNetU)), 0)

                    sbActualizaDatosArticulo(vTraspasaGrid(vLinea, vCRef),, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), SDbl(vTraspasaGrid(vLinea, vCNetU)))

                    'CREAR LOTE NUEVO 
                    If vTraspasaGrid(vLinea, vCTra) = "S" And vTraspasaGrid(vLinea, vCLot) <> "" Then
                        sbCrearLote(vTraspasaGrid(vLinea, vCRef), vTraspasaGrid(vLinea, vCLot), vTraspasaGrid(vLinea, vCFCad), aFec(0).Text)
                    End If

                    '---- ACTUALIZAR ESTADO LINEA PEDIDO -------------------------------                    
                    sbActualizarLineaPedido(vTraspasaGrid(vLinea, vCAPed), vSerie, vNumero, CInt(vTraspasaGrid(vLinea, vCLPed)), SDbl(vTraspasaGrid(vLinea, vCUPed)), SDbl(vTraspasaGrid(vLinea, vCURec)), SDbl(vTraspasaGrid(vLinea, vCURecep)), fnLeerCheck(vTraspasaGrid(vLinea, vCX)))
                    '-------------------------------------------------------------------
                Else
                    sbERRORES(lsTablas(iDRec), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            Next

            vTraspasaGrid.Rows = 0

            sbActualizarSituacionCabeceraPedido(vAñoPedido, vSerie, vNumero)
            '========================================================================================

            sbLeerLineas()

            sbCalcularTotalDocumento()
            fnGrabarCabecera() 'se graba la cabecera después de grabar la línea, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try


            If fnControlBloqueos(iCRec, aAlf(0).Tag) = True Then
                aAlf(0).Focus()
                Exit Sub
            End If

            '============================================================================================================
            'LEER CABECERA
            '============================================================================================================
            aAlf(0).Tag = lsTablas(iCRec).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iCRec).Fila("Numero").ToString
            aAlf(1).Text = lsTablas(iCRec).Fila("Proveedor").ToString
            pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(1).Text & "'")
            vRegPro = lsTablas(iPro).Fila
            aFec(0).Text = fnValidaFecha(lsTablas(iCRec).Fila("Fecha"), SentidoFecha.F_Leer)
            aAlf(2).Text = lsTablas(iCRec).Fila("RecepcionadoPor").ToString
            pnDesRecepcionadoPor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(2).Text & "'")
            aNum(7).Value = lsTablas(iCRec).Fila("Portes")
            aAlf(3).Text = lsTablas(iCRec).Fila("DesOtrosCargos").ToString
            aNum(8).Value = lsTablas(iCRec).Fila("ImpOtrosCargos")
            aNum(4).Value = lsTablas(iCRec).Fila("DtoPPago")
            aNum(0).Value = lsTablas(iCRec).Fila("TotalDocumento")
            '============================================================================================================

            sbLeerLineas()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False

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
            vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(IdxRef).Text & "'")
            If IsNothing(vRegArt) = True Then
                '---- buscar por Referencia del Proveedor ---------------------------------------------------------------------------------
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "RefProveedor='" & aAlfG(IdxRef).Text & "'")
                If IsNothing(vRegArt) = True Then
                    '---- buscar por Código de Barras del articulo -------------------------------------------------------------------------
                    vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "CodBarras='" & aAlfG(IdxRef).Text & "'")
                    If IsNothing(vRegArt) = True Then
                        '---- buscar por Ref.Proveedor en Plantilla de Compras -------------------------------------------------------------------------
                        vRegArt = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "RefProveedor='" & aAlfG(IdxRef).Text & "'")
                        If IsNothing(vRegArt) = True Then
                            '---- buscar por Cod.Barras en Plantilla de Compras -------------------------------------------------------------------------
                            vRegArt = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "CodBarras='" & aAlfG(IdxRef).Text & "'")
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
                aAlfG(IdxRef).Text = vRegArt("referencia")
                aAlfG(IdxRef).Tag = vRegArt("Trazabilidad")
                pnDesArticulo.Text = vRegArt("Descripcion")
                pnDesArticulo.Tag = vRegArt("Tipo")
                Pndesrefpro.Text = vRegArt("RefProveedor")

                If CGrid.GridATexto(Grid.Row, 2) <> aAlfG(IdxRef).Text Then

                    'aNumG(IdxPre).Value = vRegArt("PrecioVenta")
                    aNumG(IdxPre).Value = vRegArt("UltimoCosto")
                    aNumG(IdxNetU).Value = vRegArt("UltimoCosto")
                    '---- Leer Precio ---------------------------------------------------------------
                    '1.- Leer Precio y %dto de Plantilla de Compra
                    '2.- Leer Ultimo Costo del articulo
                    vReg = lsTablas(iPCom).LeerRegistro_GetRow(lsTablas(iPCom).Tabla, "Proveedor='" & aAlf(1).Text & "' AND Referencia='" & aAlfG(IdxRef).Text & "'")
                    If IsNothing(vReg) = False Then
                        aNumG(IdxDt1).Value = vReg("Dto1")
                        aNumG(IdxDt2).Value = vReg("Dto2")
                        aNumG(IdxDt3).Value = vReg("Dto3")
                        aNumG(IdxDt4).Value = vReg("Dto4")
                        aNumG(IdxNetU).Value = vReg("Neto")
                    End If
                    '--------------------------------------------------------------------------------

                    '---- Leer %Ap y PVP ------------------------------------------------------------
                    ' aNumG(IdxAp).Value = vRegArt("PorcenAplicado")
                    aNumG(IdxPVP).Value = vRegArt("PrecioVenta")
                    'aNumG(IdxAp).Texto_Enabled = fnLeerCheck(vRegArt("ModPVPCompras"))
                    'aNumG(IdxPVP).Texto_Enabled = aNumG(IdxAp).Texto_Enabled

                    '--------------------------------------------------------------------------------
                    'End If

                End If

                '---- Información del articulo ---------------------------------------------------------
                aNum(3).Value = fnDameStock(aAlfG(IdxRef).Text) 'stock actual de todos los almacenes
                aNum(2).Value = fnPendienteRecibir(aAlfG(IdxRef).Text) 'Leer Stock Pendiente de Recibir
                aNum(11).Value = fnPendienteServir(aAlfG(IdxRef).Text) 'Leer Stock Pendiente de servir
                aNum(12).Value = fnPendienteFabricar(aAlfG(IdxRef).Text) 'Leer Stock Pendiente de fabricar
                aNum(13).Value = fnReservadoFabricacion(aAlfG(IdxRef).Text) 'Leer Stock reservado fabricacion                
                aNum(9).Value = aNum(3).Value + aNum(2).Value - aNum(11).Value + aNum(12).Value - aNum(13).Value     'stock virtual = actual + pendiente recibir - pendiente servir + pendiente fabricar - reservado fabricacion

                aNum(5).Value = vRegArt("UltimoCosto")
                aNum(6).Value = vRegArt("PMCosto")
                aNum(10).Value = vRegArt("Costo_Volumen")
                pnUltCompra.Text = fnValidaFecha(vRegArt("FechaUltCompra"), SentidoFecha.F_Leer)
                '----------------------------------------------------------------------------------------

                ' sbCalcularTotalLinea()

                sbLeerStockAlmacenes(aAlfG(IdxRef).Text)
            Else
                sbLimpiarArticulo(False)
                MsgBox("El articulo introducido no existe.", MsgBoxStyle.Exclamation)
                aAlfG(IdxRef).Focus()
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerLineas()

        '============================================================================================================
        'LEER LINEAS
        '============================================================================================================            
        vCargandoGrid = True
        Dim vLineaGrid As Integer = 1
        Dim vMirarDestino As Boolean = True

        If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver


        fnAbreTablaAux(iAux1, iDRec, Me.Name) 'Auxiliar para leer lineas

        Dim DesRefpro As String = "isnull((Select RefProveedor from " & lsTablas(iArt).Tabla_Parseada & " where referencia=Derfe.referencia),'') as ReferenciaPro"
        Dim vSQLTipoArt As String = "isnull((Select Tipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia=Derfe.referencia),'') as TipoArt"
        Dim vCadenaSQL As String = "SELECT " & vSQLTipoArt & "," & DesRefpro & ", * FROM " & lsTablas(iAux1).Tabla_Parseada & " Derfe WHERE Numero='" & aAlf(0).Text & "' AND Proveedor='" & aAlf(1).Text & "' ORDER BY Linea"

        vSQL1 = lsTablas(iAux1).SeleccionarSQLaDataReader(vCadenaSQL)

        ReDim Gridarray(0 To Grid.Cols - 1)
        CGrid.RefrescarScroll = False
        sv.Maximum = 1
        CGrid.Borra_Grid()

        Try
            If IsNothing(vSQL1) = False Then
                Do Until vSQL1.Read = False
                    Gridarray(vCUPed) = ""
                    Gridarray(vCUPen) = ""
                    Gridarray(vCURec) = ""
                    Gridarray(vCX) = "1"

                    If vSQL1("TipoDocu") = "R" Then
                        Gridarray(vCTMov) = vSQL1("AnoPedido") & "-" & vSQL1("NumPedido")

                        '---- Leer la línea del pedido -----------------------------
                        vReg = lsTablas(iDPPro).LeerRegistro_GetRow(lsTablas(iDPPro).Tabla, "Serie='" & vSQL1("NumPedido").ToString.Substring(0, 3) & "' AND Numero='" & vSQL1("NumPedido").ToString.Substring(4) & "' and año='" & vSQL1("AnoPedido") & "' AND Linea=" & vSQL1("LineaPedido"))
                        If IsNothing(vReg) = False Then
                            Gridarray(vCUPed) = vReg("Unidades")
                            If vReg("Situacion") = "1" Then
                                Gridarray(vCUPen) = 0
                            Else
                                Gridarray(vCUPen) = vReg("Unidades") - vReg("UniRecep")
                            End If
                            Gridarray(vCX) = IIf(Gridarray(vCUPen) <= 0, "1", "0")
                        End If
                        '-----------------------------------------------------------

                        '  Compruebo si tiene destino para los pedidos
                        If vMirarDestino = True Then
                            vMirarDestino = False
                            vRegDestino = lsTablas(iDestinoPedidos).LeerRegistro_GetRow(lsTablas(iDestinoPedidos).Tabla, "Serie='" & vSQL1("NumPedido").ToString.Substring(0, 3) & "' AND Numero='" & vSQL1("NumPedido").ToString.Substring(4) & "' and año='" & vSQL1("AnoPedido") & "'")
                            If IsNothing(vRegDestino) = False Then
                                btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                            End If
                        End If
                    Else
                        Gridarray(vCTMov) = vSQL1("AnoPedido")
                    End If

                    Gridarray(vCRef) = vSQL1("Referencia")
                    Gridarray(vCAl) = vSQL1("Almacen")
                    Gridarray(vCURec) = vSQL1("Unidades")
                    Gridarray(vCPre) = vSQL1("Precio")
                    Gridarray(vCDt1) = vSQL1("Dto1")
                    Gridarray(vCDt2) = vSQL1("Dto2")
                    Gridarray(vCDt3) = vSQL1("Dto3")
                    Gridarray(vCDt4) = vSQL1("Dto4")
                    Gridarray(vCNetU) = vSQL1("NetoUnitario")
                    Gridarray(vCImpLin) = vSQL1("ImporteLinea")
                    Gridarray(vCAp) = vSQL1("PorcenAplicado")
                    Gridarray(vCPVP) = vSQL1("PVP")
                    Gridarray(vCDes) = vSQL1("Descripcion")
                    Gridarray(vCTra) = vSQL1("Trazabilidad")
                    Gridarray(vCLot) = vSQL1("Lote")
                    Gridarray(vCFCad) = fnValidaFecha(vSQL1("FechaCad"), SentidoFecha.F_Leer)
                    Gridarray(vCNLin) = vSQL1("Linea")
                    Gridarray(vCId) = vSQL1("Id")
                    Gridarray(vCLPe) = vSQL1("LineaPedido")
                    Gridarray(vCrefpro) = vSQL1("ReferenciaPro") & ""
                    Gridarray(vCTArt) = vSQL1("TipoArt") & ""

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

        vSQL1.Close()
        vSQL1 = Nothing

        '============================================================================================================

    End Sub

    Private Sub sbLeerStockAlmacenes(pReferencia As String)

        Try

            sbLimpiarGridStock()

            Dim vArr() As Double = fnDameStockArray(pReferencia)
            If vArr.Count = 1 Then Exit Sub
            For i As Short = 1 To GridA.Rows - 1
                If GridA.get_TextMatrix(i, vCCodAl) = "" Then Exit For
                If GridA.get_TextMatrix(i, vCCodAl).Substring(2) = "S" Then
                    GridA.set_TextMatrix(i, vCAU, Format(vArr(GridA.get_TextMatrix(i, vCCodAl).Substring(0, 2)), vDecimales.MascaraUnidades))
                    If GridA.get_ValueMatrix(i, vCAU) = 0 Then GridA.set_TextMatrix(i, vCAU, "")
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarArticulo(pLimpiarCargaGrid As Boolean)

        Try

            aNum(2).Text = "" : aNum(3).Text = "" : aNum(5).Text = "" : aNum(6).Text = "" : aNum(9).Text = "" : aNum(10).Text = "" : aNum(11).Text = "" : aNum(12).Text = "" : aNum(13).Text = ""

            aAlfG(IdxRef).Text = ""
            pnDesArticulo.Text = ""
            pnDesArticulo.Tag = ""
            Pndesrefpro.Text = ""
            pnUltCompra.Text = ""
            pnLote.Text = ""
            pnFCaducidad.Text = ""

            frmLote.Visible = False

            sbLimpiarGridStock()

            If pLimpiarCargaGrid = True Then
                CGrid.Carga_Box()
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarGridStock()

        'Limpiar Grid de Stock
        GridA.set_ColDataType(vCAU, GetType(String)) 'Stock actual unidades
        GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpText, 1, vCAU, SDbl(GridA.Tag), GridA.Cols - 1) = ""
        GridA.set_ColDataType(vCAU, GetType(Double)) 'Stock actual unidades
    End Sub

    Private Sub sbMostrarTiposMovimientos()

        Try

            If CfgGriD.CapturaEnGrid = False Then
                pnTipoMov.Left = aAlfG(IdxTMov).Left
                pnTipoMov.Top = aAlfG(IdxTMov).Top - pnTipoMov.Height
            Else
                pnTipoMov.Left = aAlfG(IdxTMov).Left
                pnTipoMov.Top = aAlfG(IdxTMov).Top + aAlfG(IdxTMov).Height
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            lsTablas(iCRec).DesBloquearRegistro()


            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            For i As Integer = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            pnTipoMov.Left = pnTipoMov.Width * -1
            pnDesArticulo.Text = ""
            pnDesArticulo.Tag = "" 'tipo articulo
            Pndesrefpro.Text = ""
            aAlf(0).Tag = ""
            aNum(0).Tag = "" 'total documento
            aAlfG(IdxTMov).Tag = "" 'nº linea pedido
            aAlfG(IdxRef).Tag = "" 'indica si lleva trazabilidad
            frmLote.Visible = False

            CGrid.Borra_Grid()
            sbLimpiarGridStock()

            vLote.Lote = pnLote.Text
            vLote.FechaCad = pnFCaducidad.Text

            pnDesProveedor.Text = ""
            pnDesRecepcionadoPor.Text = ""
            aFec(0).Text = Now.Date
            pnLote.Text = ""
            pnFCaducidad.Text = ""


            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            If vLoad = False Then fnComprobarTipoMovimiento()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iCRec).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iCRec).MoveFrist()

            If lsTablas(iCRec).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCRec), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(2).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(iCRec).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iCRec).MoveFrist()
            Else
                lsTablas(iCRec).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCRec).MoveNext()
            End If

            If lsTablas(iCRec).Status <> 0 And lsTablas(iCRec).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCRec), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(2).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(iCRec).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iCRec).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iCRec).MoveLast()

            If lsTablas(iCRec).Status <> 0 And lsTablas(iCRec).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCRec), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(2).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

#End Region


    Private Sub sbImprimirRecepcion()

        Try
            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO
            print.CargaImpreso(strDocumentos.DOC_RECEPCION, False)
            print.Impresora = vIMPRESORA_Seleccionada

            '=========================================================================================
            'DATOS EMPRESA            
            '=========================================================================================
            'Nombre Empresa|Razon Social|Direccion|C.Postal|Población|Provincia|NIF|Teléfono|Fax
            vVariableImpresion = fnDatosEmpresaImprimibles()
            print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
            '=========================================================================================


            '=========================================================================================
            'DATOS PROVEEDOR
            '=========================================================================================
            'Cod.Proveedor|Nombre|Razón Social|Dirección|C.Postal|Población|Provincia|NIF|Teléfono

            vVariableImpresion = aAlf(3).Text & "|" & vRegPro("NombreComercial") & "|" & vRegPro("RazonSocial") & "|" & vRegPro("Direccion") & "|" & vRegPro("CP") & "|" & vRegPro("Poblacion") & "|" & vRegPro("Provincia") & "|" & vRegPro("NIF") & "|" & vRegPro("Telefono")
            print.ImprimeGrupo("Datos Proveedor", vVariableImpresion)
            '=========================================================================================

            '=========================================================================================
            'DATOS DOCUMENTO
            '=========================================================================================
            'Documento|Nº Documento|Fecha|Recepcionista


            vVariableImpresion = "RECEPCION PEDIDOS|" & aAlf(0).Text & "|" & aFec(0).Text & "|" & aAlf(2).Text & "-" & pnDesRecepcionadoPor.Text


            print.ImprimeGrupo("Datos Documento", vVariableImpresion)

            '=========================================================================================
            'DETALLE
            '=========================================================================================
            'Pedido|Referencia|Descripción|Unidades|Precio|%Dto1|%Dto2|%Dto3|%Dto4|Neto Uni

            For i As Integer = 1 To sv.Maximum - 1

                If Len(CGrid.GridATexto(i, vCTMov)) > 2 Then
                    vVariableImpresion = CGrid.Text(i, vCTMov) & "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCDes)
                Else
                    vVariableImpresion = "|" & CGrid.Text(i, vCRef) & "|" & CGrid.Text(i, vCDes)
                End If
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCURec) 'Cantidad
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPre) 'Precio
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt1) 'Dto1
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt2) 'Dto2
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt3) 'Dto3
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCDt4) 'Dto4
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCNetU) 'Neto
                vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCImpLin) 'Total

                print.ImprimeGrupo("Detalle", vVariableImpresion)
            Next

            '=========================================================================================
            'IMPORTES
            '=========================================================================================
            'Portes|Dto.P.P.|O.Cargos|Total Pedido
            vVariableImpresion = aNum(7).Text & "|" & aNum(8).Text & "|" & aNum(1).Text & "|" & aNum(0).Text

            print.ImprimeGrupo("Importes", vVariableImpresion)
            ''=========================================================================================

            print.EsCopia = False

            '--- estas dos lineas antes de imprimir el documento ---------------
            print.DocumentName = "R-" & fnReemplazaCaracteres(aAlf(0).Text) & "-" & aAlf(1).Text
            vNombreDoc = print.DocumentName
            '-------------------------------------------------------------------

            print.Imprimiendo()
            print.m_PrintDocument.Print()
            print.NuevoDocumento()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

End Class
