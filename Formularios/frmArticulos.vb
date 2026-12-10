Public Class frmArticulos



#Region "Definiciones"
    Dim vCancela_Impresion As Boolean

    '---- control accesos ---------
    Dim vNMenu As Short = 1
    Dim vAMenu As Short = 1
    Dim peF2 As ePermisosEspeciales
    Dim peF3 As ePermisosEspeciales
    Dim peF5 As ePermisosEspeciales
    Dim peF2Pro As ePermisosEspeciales
    '------------------------------

    Dim vFormLoad As Boolean = True
    Dim vReg As DataRow
    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfGE As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Escandallo
    Dim aAlfGPC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Plantilla Compras
    Dim aAlfGPA As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Productos adicionales
    Dim aAlfGPO As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Productos opcionales
    Dim aNumGE As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid Escandallo
    Dim aNumGPC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid Plantilla Compras
    Dim aNumGDt As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid Descuentos
    Dim aNumGAd As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid Productos adicionales
    Dim aNumGOp As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid Productos opcionales
    Dim aBtnGE As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Escandallo
    Dim aBtnGPC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Plantilla Compras
    Dim aBtnGPA As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Productos adicionales
    Dim aBtnGPO As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Productos opcionales
    Dim aBtnGDt As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Descuentos
    '================================================

    '================================================
    'Declaraciones para Grid de 'Almacenes'
    '================================================    
    Dim NavSt As New SicoClasesNET2013.clsNavegaGrid()
    Dim NavTa As New SicoClasesNET2013.clsNavegaGrid()
    Dim vCCodAl As Short = 0 'Columna Código Almacén
    Dim vCAl As Short = 1 'Columna Almacén
    Dim vCIU As Short = 2 'Columna Stock Inicial año (Unidades)
    Dim vCAU As Short = 3 'Columna Stock actual (Unidades)
    '================================================

    '================================================
    'Declaraciones para Grid de 'Descuentos'
    '================================================    
    Dim CGridDt As New SicoClasesNET2013.clsGrid()
    Dim vCHCanDt As Short = 0 'Columna Hasta Cantidad
    Dim vCDt As Short = 1 'Columna %Dto
    Dim vCPreDt As Short = 2 'Columna Precio
    Dim vCIdDt As Short = 3 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Escandallo'
    '================================================    
    Dim CGridE As New SicoClasesNET2013.clsGrid()
    Dim vCRefE As Short = 0 'Columna Referencia
    Dim vCDesE As Short = 1 'Columna Descripción    
    Dim vCUniE As Short = 2 'Columna Unidades
    Dim vCCosE As Short = 3 'Columna Costo
    Dim vCVenE As Short = 4 'Columna Venta
    Dim vCIdE As Short = 5 'Columna Id
    Dim vOrdE As Short = 6 'Columna Orden
    Dim vCSubT As Short = 7 'subTipo
    '================================================

    '================================================
    'Indices para controles de NumGE (Grid Escandallo)
    '================================================    
    Dim vIUniE As Short = 0 'Unidades
    Dim vICtoE As Short = 1 'Costo
    Dim vIVenE As Short = 2 'Venta
    '================================================    

    '================================================
    'Declaraciones para Grid de 'Plantilla Compras'
    '================================================    
    Dim CGridPC As New SicoClasesNET2013.clsGrid()
    Dim vCCodPC As Short = 0 'Columna Código Proveedor
    Dim vCNomPC As Short = 1 'Columna Nombre Proveedor
    Dim vCRefProPC As Short = 2 'Columna Ref. Proveedor
    Dim vCEANPC As Short = 3 'Columna Cod.Barras Proveedor
    Dim vCDto1PC As Short = 4 'Columna %Dto1
    Dim vCDto2PC As Short = 5 'Columna %Dto2
    Dim vCDto3PC As Short = 6 'Columna %Dto3
    Dim vCDto4PC As Short = 7 'Columna %Dto4
    Dim vCNetoPC As Short = 8 'Columna Neto
    Dim vCIdPC As Short = 9 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Productos Adicionales'
    '================================================    
    Dim CGridPA As New SicoClasesNET2013.clsGrid()
    Dim vCRefAd As Short = 0 'Columna referencia adicional
    Dim vCDesAD As Short = 1 'Columna Descripcion
    Dim vCCanAD As Short = 2 'columna cantidad
    Dim vCCtoAD As Short = 3 'columna costo
    '================================================    

    '================================================
    'Declaraciones para Grid de 'Productos Opcionales'
    '================================================    
    Dim CGridPO As New SicoClasesNET2013.clsGrid()
    Dim vCRefOp As Short = 0 'Columna referencia opcional
    Dim vCDesOp As Short = 1 'Columna Descripcion producto opcional
    Dim vCCanOp As Short = 2 'columna cantidad
    '================================================    

    '================================================
    'Declaraciones para Grid de 'Stock Lotes'
    '================================================    
    Dim CGridTra As New SicoClasesNET2013.clsGrid()
    Dim vCLotTr As Short = 0 'Columna Lote
    Dim vCCreTr As Short = 1 'Columna Fecha Creación Lote
    Dim vCCadTr As Short = 2 'Columna Fecha Caducidad
    Dim vCSITr As Short = 3 'Columna Stock Inicial
    Dim vCSATr As Short = 4 'Columna Stock Actual
    Dim vCIdTr As Short = 5 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Tarifas'
    '================================================    
    Dim vCCodT As Short = 0 'Columna Código Tarifa
    Dim vCDesT As Short = 1 'Columna Nombre Tarifa
    Dim vCPreT As Short = 2 'Columna Precio
    Dim vCDtoT As Short = 3 'Columna %Dto
    '================================================

    '================================================
    'Declaraciones para Grid de 'Documentos Asociados'
    '================================================    
    Dim CGridDoc As New SicoClasesNET2013.clsGrid()
    Dim vCNomDoc As Short = 0 'Nombre Documento
    Dim vCIdDoc As Short = 1 'Columna Id
    '================================================

    Dim vLineaInsertada As Boolean = False

    Dim vRegEscandallo As DataRow 'referencia escandallo

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfGE = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGE", Me)
        For Each AlfGE As SicontrolesWindowsNET.Texto.SicoText In aAlfGE            
            AddHandler AlfGE.SicoText_OnLostFocus, AddressOf Me.aAlfGE_SicoText_OnLostFocus
            AddHandler AlfGE.KeyDown, AddressOf Me.aAlfGE_KeyDown
            AddHandler AlfGE.Boton_OnClick, AddressOf Me.aAlfGE_Boton_OnClick
            AddHandler AlfGE.SicoText_OnClick, AddressOf Me.aAlfGE_SicoText_OnClick
        Next

        aAlfGPC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGPC", Me)
        For Each AlfGPC As SicontrolesWindowsNET.Texto.SicoText In aAlfGPC            
            AddHandler AlfGPC.SicoText_OnLostFocus, AddressOf Me.aAlfGPC_SicoText_OnLostFocus
            AddHandler AlfGPC.Enter, AddressOf Me.aAlfGPC_Enter
            AddHandler AlfGPC.KeyDown, AddressOf Me.aAlfGPC_KeyDown
            AddHandler AlfGPC.Boton_OnClick, AddressOf Me.aAlfGPC_Boton_OnClick
            AddHandler AlfGPC.SicoText_OnClick, AddressOf Me.aAlfGPC_SicoText_OnClick
        Next

        aAlfGPA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGPA", Me)
        For Each AlfGPA As SicontrolesWindowsNET.Texto.SicoText In aAlfGPA
            AddHandler AlfGPA.SicoText_OnLostFocus, AddressOf Me.aAlfGPA_SicoText_OnLostFocus
            AddHandler AlfGPA.Enter, AddressOf Me.aAlfGPA_Enter
            AddHandler AlfGPA.KeyDown, AddressOf Me.aAlfGPA_KeyDown
            AddHandler AlfGPA.Boton_OnClick, AddressOf Me.aAlfGPA_Boton_OnClick
        Next

        aAlfGPO = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGPO", Me)
        For Each AlfGPO As SicontrolesWindowsNET.Texto.SicoText In aAlfGPO
            AddHandler AlfGPO.SicoText_OnLostFocus, AddressOf Me.aAlfGPo_SicoText_OnLostFocus
            AddHandler AlfGPO.Enter, AddressOf Me.aAlfGPo_Enter
            AddHandler AlfGPO.KeyDown, AddressOf Me.aAlfGPo_KeyDown
            AddHandler AlfGPO.Boton_OnClick, AddressOf Me.aAlfGPo_Boton_OnClick
        Next

        aNumGE = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGE", Me)
        For Each NumGE As SicontrolesWindowsNET.Texto.SicoNum In aNumGE
            AddHandler NumGE.KeyDown, AddressOf Me.aNumGE_KeyDown
            AddHandler NumGE.SicoText_OnClick, AddressOf Me.aNumGE_SicoText_OnClick
            AddHandler NumGE.SicoText_OnTextChanged, AddressOf Me.aNumGE_SicoText_OnTextChanged
        Next

        aNumGPC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGPC", Me)
        For Each NumGPC As SicontrolesWindowsNET.Texto.SicoNum In aNumGPC
            AddHandler NumGPC.KeyDown, AddressOf Me.aNumGPC_KeyDown
            AddHandler NumGPC.Enter, AddressOf Me.aNumGPC_Enter
            AddHandler NumGPC.SicoText_OnClick, AddressOf Me.aNumGPC_SicoText_OnClick            
        Next

        aNumGDt = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGDt", Me)
        For Each NumGDt As SicontrolesWindowsNET.Texto.SicoNum In aNumGDt
            AddHandler NumGDt.KeyDown, AddressOf Me.aNumGDt_KeyDown
            AddHandler NumGDt.SicoText_OnClick, AddressOf Me.aNumGDt_SicoText_OnClick
        Next

        aNumGAd = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGPA", Me)
        For Each NumGPA As SicontrolesWindowsNET.Texto.SicoNum In aNumGAd
            AddHandler NumGPA.KeyDown, AddressOf Me.aNumGAd_KeyDown
            AddHandler NumGPA.SicoText_OnTextChanged, AddressOf Me.aNumGAd_SicoText_OnTextChanged
        Next

        aNumGOp = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGPO", Me)
        For Each NumGPO As SicontrolesWindowsNET.Texto.SicoNum In aNumGOp
            AddHandler NumGPO.KeyDown, AddressOf Me.aNumGOp_KeyDown
        Next

        aBtnGE = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGE", Me)
        For Each BtnGE As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGE
            AddHandler BtnGE.SICOBoton_OnClick, AddressOf Me.BtnGE_Click
        Next

        aBtnGPC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGPC", Me)
        For Each BtnGPC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGPC
            AddHandler BtnGPC.SICOBoton_OnClick, AddressOf Me.BtnGPC_Click
        Next

        aBtnGPA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGPA", Me)
        For Each BtnGPA As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGPA
            AddHandler BtnGPA.SICOBoton_OnClick, AddressOf Me.BtnGPA_Click
        Next

        aBtnGPO = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGPO", Me)
        For Each BtnGPO As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGPO
            AddHandler BtnGPO.SICOBoton_OnClick, AddressOf Me.BtnGPO_Click
        Next

        aBtnGDt = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGDt", Me)
        For Each BtnGDt As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGDt
            AddHandler BtnGDt.SICOBoton_OnClick, AddressOf Me.BtnGDt_Click
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfGE As SicontrolesWindowsNET.Texto.SicoText In aAlfGE
            RemoveHandler AlfGE.SicoText_OnLostFocus, AddressOf Me.aAlfGE_SicoText_OnLostFocus
            RemoveHandler AlfGE.KeyDown, AddressOf Me.aAlfGE_KeyDown
            RemoveHandler AlfGE.Boton_OnClick, AddressOf Me.aAlfGE_Boton_OnClick
            RemoveHandler AlfGE.SicoText_OnClick, AddressOf Me.aAlfGE_SicoText_OnClick
        Next

        For Each AlfGPC As SicontrolesWindowsNET.Texto.SicoText In aAlfGPC
            RemoveHandler AlfGPC.SicoText_OnLostFocus, AddressOf Me.aAlfGPC_SicoText_OnLostFocus
            RemoveHandler AlfGPC.Enter, AddressOf Me.aAlfGPC_Enter
            RemoveHandler AlfGPC.KeyDown, AddressOf Me.aAlfGPC_KeyDown
            RemoveHandler AlfGPC.Boton_OnClick, AddressOf Me.aAlfGPC_Boton_OnClick
            RemoveHandler AlfGPC.SicoText_OnClick, AddressOf Me.aAlfGPC_SicoText_OnClick
        Next

        For Each AlfGPA As SicontrolesWindowsNET.Texto.SicoText In aAlfGPA
            RemoveHandler AlfGPA.SicoText_OnLostFocus, AddressOf Me.aAlfGPA_SicoText_OnLostFocus
            RemoveHandler AlfGPA.Enter, AddressOf Me.aAlfGPA_Enter
            RemoveHandler AlfGPA.KeyDown, AddressOf Me.aAlfGPA_KeyDown
            RemoveHandler AlfGPA.Boton_OnClick, AddressOf Me.aAlfGPA_Boton_OnClick
        Next

        For Each AlfGPO As SicontrolesWindowsNET.Texto.SicoText In aAlfGPO
            RemoveHandler AlfGPO.SicoText_OnLostFocus, AddressOf Me.aAlfGPo_SicoText_OnLostFocus
            RemoveHandler AlfGPO.Enter, AddressOf Me.aAlfGPo_Enter
            RemoveHandler AlfGPO.KeyDown, AddressOf Me.aAlfGPo_KeyDown
            RemoveHandler AlfGPO.Boton_OnClick, AddressOf Me.aAlfGPo_Boton_OnClick
        Next

        For Each NumGE As SicontrolesWindowsNET.Texto.SicoNum In aNumGE
            RemoveHandler NumGE.KeyDown, AddressOf Me.aNumGE_KeyDown
            RemoveHandler NumGE.SicoText_OnClick, AddressOf Me.aNumGE_SicoText_OnClick
            RemoveHandler NumGE.SicoText_OnTextChanged, AddressOf Me.aNumGE_SicoText_OnTextChanged
        Next

        For Each NumGPC As SicontrolesWindowsNET.Texto.SicoNum In aNumGPC
            RemoveHandler NumGPC.KeyDown, AddressOf Me.aNumGPC_KeyDown
            RemoveHandler NumGPC.Enter, AddressOf Me.aNumGPC_Enter
            RemoveHandler NumGPC.SicoText_OnClick, AddressOf Me.aNumGPC_SicoText_OnClick
        Next

        For Each NumGDt As SicontrolesWindowsNET.Texto.SicoNum In aNumGDt
            RemoveHandler NumGDt.KeyDown, AddressOf Me.aNumGDt_KeyDown
            RemoveHandler NumGDt.SicoText_OnClick, AddressOf Me.aNumGDt_SicoText_OnClick
        Next

        For Each NumGPA As SicontrolesWindowsNET.Texto.SicoNum In aNumGAd
            RemoveHandler NumGPA.KeyDown, AddressOf Me.aNumGAd_KeyDown
            RemoveHandler NumGPA.SicoText_OnTextChanged, AddressOf Me.aNumGAd_SicoText_OnTextChanged
        Next

        For Each NumGPO As SicontrolesWindowsNET.Texto.SicoNum In aNumGOp
            RemoveHandler NumGPO.KeyDown, AddressOf Me.aNumGOp_KeyDown
        Next

        For Each BtnGE As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGE
            RemoveHandler BtnGE.SICOBoton_OnClick, AddressOf Me.BtnGE_Click
        Next

        For Each BtnGPC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGPC
            RemoveHandler BtnGPC.SICOBoton_OnClick, AddressOf Me.BtnGPC_Click
        Next

        For Each BtnGPA As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGPA
            RemoveHandler BtnGPA.SICOBoton_OnClick, AddressOf Me.BtnGPA_Click
        Next

        For Each BtnGPO As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGPO
            RemoveHandler BtnGPO.SICOBoton_OnClick, AddressOf Me.BtnGPO_Click
        Next

        For Each BtnGDt As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGDt
            RemoveHandler BtnGDt.SICOBoton_OnClick, AddressOf Me.BtnGDt_Click
        Next

    End Sub

#End Region



#Region "pnDescripcion larga"

    Private Sub pnDesLarga_Boton_OnClick(sender As Object, e As EventArgs) Handles pnDesLarga.Boton_OnClick

        pnDesLarga.Left = pnDesLarga.Width * -1
        aAlf(2).Focus()

    End Sub

#End Region



#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'referencia
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(0).Tag = ""
                    sbPoneBlancos(True)



                Case 1 'Descripcion
                    If aAlf(0).Tag <> "" Then Exit Sub
                    If aAlf(0).Text = "" Then Exit Sub

                    If lsTablas(iArt).GetEqual("Referencia='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iArt).Status <> 0 And lsTablas(iArt).Status <> 4 Then
                            sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If
                        aAlf(0).Tag = "NO"
                        If Not IsNumeric(aAlf(0).Tag) Then aChk(4).Checked = True

                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()

                Case Keys.PageDown
                    sbSiguiente()

                Case Keys.F3 'Listador
                    If Not peF3.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF3.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Listador Configurable [F3] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iArt, "Artículos")
                    Cursor = Cursors.Default

                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        Dim bHayCaracterNovalido As Boolean = False

        If Me.Tag = "CERRAR" Then Exit Sub 'Porque si se cierra el formulario en la X vuelve a pasar por aquí

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 ' Referencia
                    ' Comprobar que no esten sibolos no permitidos

                    If aAlf(vIndice).Text.Contains("\") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains("/") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains(":") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains("*") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains("?") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains(Chr(34)) Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains("<") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains(">") Then
                        bHayCaracterNovalido = True
                    ElseIf aAlf(vIndice).Text.Contains("|") Then
                        bHayCaracterNovalido = True
                    End If

                    If bHayCaracterNovalido Then
                        MsgBox("La referecia no puede contener los caracteres \ / : * ? < > | no se puede utilizar como caracter para la Referencia", MsgBoxStyle.Information)
                        aAlf(0).Focus()
                    End If

                Case 2 'Familia                    
                    'If aAlf(vIndice).FocoSiguiente <> aAlf(3).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iFam).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            pnDesFamilia.Text = ""
                            aAlf(vIndice).Focus() : Exit Sub
                        End If
                    Else
                        pnDesFamilia.Text = ""
                    End If


                Case 3 'Proveedor
                    'If aAlf(vIndice).FocoSiguiente <> aAlf(4).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                        pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iPro).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            pnDesProveedor.Text = ""
                            aAlf(vIndice).Focus() : Exit Sub
                        End If
                    Else
                        pnDesProveedor.Text = ""
                    End If



                Case 7 'IVA                    
                    Dim vReg As DataRow
                    vReg = lsTablas(iIVA).LeerRegistro_GetRow(lsTablas(iIVA).Tabla, "codigo='" & aAlf(vIndice).Text & "'")
                    If IsNothing(vReg) Then
                        aAlf(vIndice).Text = ""
                        pnDesIVA.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    Else
                        pnDesIVA.Text = vReg("iva") & " + " & vReg("Rec")
                    End If
                    vReg = Nothing



                Case 8 'Reciclaje
                    'If aAlf(vIndice).FocoSiguiente <> aAlf(10).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        pnDesResiduos.Text = lsTablas(iRes).Leer_Registro_Libre(lsTablas(iRes).Tabla, "Descripcion", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iRes).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            pnDesResiduos.Text = ""
                            aAlf(vIndice).Focus() : Exit Sub
                        End If
                    Else
                        pnDesResiduos.Text = ""
                    End If



                Case 10 'Acumula
                    'If aAlf(vIndice).FocoSiguiente <> aChk(3).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        PndesAcumula.Text = lsTablas(iRes).Leer_Registro_Libre(lsTablas(iRes).Tabla, "Descripcion", "Codigo='" & aAlf(vIndice).Text & "'")
                        If lsTablas(iRes).Status = 4 Then
                            aAlf(vIndice).Text = ""
                            PndesAcumula.Text = ""
                            aAlf(vIndice).Focus() : Exit Sub
                        End If
                    Else
                        PndesAcumula.Text = ""
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

    End Sub

    Private Sub me_aAlf_SicoText_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.aAlf_SicoText_KeyPress
        If e.KeyChar = ChrW(25) Then
            'AbreForm(frmStock, True)
            'frmStock.Dispose()
            aAlf(0).Focus()
            Exit Sub
        End If

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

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



                Case 1 'DESCRIPCIÓN
                    pnDesLarga.Left = Label2.Left
                    pnDesLarga.Top = Label2.Top
                    pnDesLarga.BringToFront()
                    aAlf(vIndice).Focus()



                Case 2 'Familia
                    vIdxTablaBusca = iFam

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(3).Focus()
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
                        aAlf(4).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 7 'IVA
                    vIdxTablaBusca = iIVA

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNum(4).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 8 'Reciclaje
                    vIdxTablaBusca = iRes

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(10).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 10 'Acumula
                    vIdxTablaBusca = iRes

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aChk(3).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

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
                Case 0 'listador
                    If Not peF3.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF3.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Listador Configurable [F3] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iArt, "Artículos")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 1 'Busqueda selectiva
                    sbBusquedaSelectiva()



                Case 2
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmCambiafamilia, True)
                    frmCambiafamilia.Dispose()
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 3 'archivo documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub

                    Cursor = Cursors.WaitCursor

                    Try
                        If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                            If IsNumeric(aAlf(0).Tag) And aAlf(0).Text <> "" Then
                                sbAbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Articulos, aAlf(0).Text)
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Archivo documental] - " & ex.ToString)
                    End Try

                    Cursor = Cursors.Default

                    aAlf(0).Focus()



                Case 4
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmExportaArticulosExcel, True)
                    frmExportaArticulosExcel.Dispose()
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 5
                    Cursor = Cursors.WaitCursor
                    AbreForm(frmImportaarti, True)
                    frmImportaarti.Dispose()
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 6 'GUARDAR                   
                    sbGrabar()
                    Exit Select



                Case 7 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 8 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 9 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 10 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 11 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 12 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Notas                                   
                    '==============================================================================
                    'COMPROBAR SI ESTA EL REGISTRO GRABADO
                    '==============================================================================
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("El registro no esta creado." & vbCrLf & "Grabar primero el registro.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(0).Text : vNombrePasa = aAlf(1).Text

                    vTraspasa = aBtn(0).Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> aBtn(vIndice).Tag Then
                        aBtn(vIndice).Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iArt).GetDirect(SDbl(aAlf(0).Tag))
                        lsTablas(iArt).Fila("Notas") = aBtn(0).Tag
                        lsTablas(iArt).Update()

                        If lsTablas(iArt).Status <> 0 Then
                            sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            aAlf(0).Focus()
                            Exit Sub
                        Else
                            sbGrabarAccionUsuario(Name, "Notas actualizadas en registro de " & lsTablas(iArt).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                        End If
                    End If
                    '==============================================================================

                    vTraspasa = ""
                    vClavePasa = ""
                    vNombrePasa = ""

                    If aBtn(0).Tag <> "" Then
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If

                    aAlf(1).Focus()



                Case 1 'BUSCAR NOTAS
                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLNotas, True)
                    frmBusquedaSQLNotas.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(0).Focus()
                        aAlf(0).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(0).Focus()
                    End If



                Case 2 'LEER STOCKS
                    sbLeerStockAlmacenes() 'se carga con boton (para no relentizar la visualización de los datos)



                Case 3 'total compras y ventas año
                    sbLeerTotalComprasVentas() 'se carga con boton (para no relentizar la visualización de los datos)



                Case 4 'Nuevo escandallo
                    '---- comprobar si hay modelo creado -----------------------
                    If lstModelos.Items.Count = 0 Then
                        MsgBox("No existe modelo de escandallo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '-----------------------------------------------------------

                    '---- comprobar fecha -----------------------
                    If IsDate(aFec(0).Text) = False Then
                        MsgBox("Introducir 'Fecha' del escandallo.", MsgBoxStyle.Exclamation)
                        aFec(0).Focus()
                        Exit Sub
                    End If
                    '--------------------------------------------

                    '---- comprobar si ya existe escandallo con ese modelo -----
                    If lstEscandallo.Items.Contains(aFec(0).Text) = True Then
                        MsgBox("Ya existe un escandallo con la fecha '" & aFec(0).Text & "'", MsgBoxStyle.Information)
                        aFec(0).Focus()
                        Exit Sub
                    End If
                    '----------------------------------------------------------

                    lstEscandallo.Items.Insert(0, aFec(0).Text)
                    lstEscandallo.SelectedIndex = 0

                    If MsgBox("¿Copiar último escandallo de modelo '" & lstModelos.Items(lstModelos.SelectedIndex).ToString & "'?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        'Modelo origen y nuevo el mismo (se crea una nueva fecha de escandallo).
                        sbCopiarUltimoEscandallo(lstModelos.Items(lstModelos.SelectedIndex).ToString, lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString)
                        sbLeerEscandallo(lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString)
                        sbGrabarAccionUsuario(Name, "Escandallo copiado.", vCodOper, "[Modelo=" & lstModelos.Items(lstModelos.SelectedIndex).ToString & "][Fecha nueva=" & lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString & "]")
                    End If



                    ''=========================================================================== '#BORRAR#
                    ''GUARDAR LOS COSTOS ACTUALES EN EL ESCANDALLO QUE VA A QUEDAR COMO ANTERIOR
                    ''===========================================================================
                    'Try
                    '    If lstEscandallo.Items.Count > 1 Then 'ya había un escandallo
                    '        Dim vSQL_Costo As String = "isnull((select UltimoCosto from " & lsTablas(iArt).Tabla_Parseada & " where referencia=" & lsTablas(iEArt).Tabla_Parseada & ".refEscandallo),0)"
                    '        Dim vSQL As String = ""
                    '        Dim vFiltro As String = ""

                    '        vFiltro = "modelo='" & lstModelos.Items(lstModelos.SelectedIndex).ToString & "' and Fecha=" & fnValidaFecha(lstEscandallo.Items(lstEscandallo.SelectedIndex + 1).ToString, SentidoFecha.F_Grabar) & " and Referencia='" & aAlf(0).Text & "'"

                    '        vSQL = "update " & lsTablas(iEArt).Tabla_Parseada & " SET Costo=(" & vSQL_Costo & ")*cantidad where " & vFiltro

                    '        If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = False Then
                    '            sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL & "]")
                    '        End If
                    '    End If

                    'Catch ex As Exception
                    '    sbOnERROR(Name, ex.Message, "[Guardando costos de escandallo anterior] - " & ex.ToString)
                    'End Try
                    ''===========================================================================

                    aAlfGE(0).Focus()



                Case 5 'eliminar escandallo
                    If lstEscandallo.SelectedIndex >= 0 Then
                        '---- comprobar si hay cantidad fabricada de ese escandallo ------------
                        If fnHayEscandalloFabricado(aAlf(0).Text, lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString) = True Then
                            MsgBox("No se permite eliminar escandallo si ya tiene cantidad fabricada.", MsgBoxStyle.Information)
                            aAlfGE(0).Focus()
                            Exit Sub
                        End If
                        '-----------------------------------------------------------------------

                        If MsgBox("¿Eliminar escandallo de fecha '" & lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            aAlfGE(0).Focus()
                            Exit Sub
                        End If

                        '---- eliminar --------------------------------
                        Dim vSQL As String = "delete from " & lsTablas(iEArt).Tabla_Parseada & " where referencia='" & aAlf(0).Text & "' and Modelo='" & lstModelos.Items(lstModelos.SelectedIndex).ToString & "' and Fecha=" & fnValidaFecha(lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString, SentidoFecha.F_Grabar)
                        If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iEArt).Tabla_Parseada & " eliminado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][Modelo=" & lstModelos.Items(lstModelos.SelectedIndex).ToString & "][Fecha=" & lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString & "]")
                            lstEscandallo.Items.RemoveAt(lstEscandallo.SelectedIndex)
                            CGridE.Borra_Grid()
                            If lstEscandallo.Items.Count > 0 Then
                                sbLeerEscandallo(lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(0).ToString)
                            End If
                        Else
                            sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL & "]")
                        End If
                        '----------------------------------------------
                    End If



                Case 6 'nuevo modelo
                    Dim vNombre As String = InputBox("Introducir nombre para el nuevo modelo:", "Nuevo modelo de escandallo").ToString.ToUpper
                    If vNombre = "" Then
                        Exit Sub
                    Else
                        If vNombre.Length > 10 Then
                            MsgBox("Nombre demasiado largo (Máximo 10 caracteres).", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                    End If

                    ''---- comprobar fecha -----------------------
                    'If aAlf(14).Text = "" Then
                    '    MsgBox("Introducir 'Modelo' del escandallo.", MsgBoxStyle.Exclamation)
                    '    aAlf(14).Focus()
                    '    Exit Sub
                    'End If
                    ''--------------------------------------------

                    '---- comprobar si ya existe escandallo con ese modelo -----
                    If lstModelos.Items.Contains(vNombre) = True Then
                        MsgBox("Ya existe el modelo '" & vNombre & "'.", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    '----------------------------------------------------------



                    lstModelos.Items.Insert(0, vNombre)
                    lstModelos.SelectedIndex = 0



                    '---- si ya existia otro modelo, se propone copiar el último escandallo ----------

                    Try
                        If lstModelos.Items.Count > 1 Then
                            If MsgBox("¿Desea copiar el último escandallo?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                'Se copia el escandallo más reciente del modelo (1) al modelo nuevo (0)
                                sbCopiarUltimoEscandallo(lstModelos.Items(1).ToString, lstModelos.Items(0).ToString, Now.Date)
                                sbLeerEscandalloFechas(lstModelos.Items(0).ToString)
                                sbLeerEscandallo(lstModelos.Items(0).ToString, lstEscandallo.Items(0).ToString)
                                sbGrabarAccionUsuario(Name, "Escandallo copiado.", vCodOper, "[Modelo origen=" & lstModelos.Items(1).ToString & "][Modelo nuevo=" & lstModelos.Items(0).ToString & "][Fecha nueva=" & lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString & "]")
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[lstModelos.items.count=" & lstModelos.Items.Count & "][lstEscandallo.items.count=" & lstEscandallo.Items.Count & "] - " & ex.ToString)
                    End Try
                    '---------------------------------------------------------------------------------

                    aAlfGE(0).Focus()



                Case 7 'stock fabricado
                    sbLectura()

                Case 8 'duplicar articulo
                    Dim vRefCreada As String = fnDuplicarArticulo()
                    If vRefCreada <> "" Then
                        MsgBox($"Articulo nuevo creado con referencia '{vRefCreada}'", MsgBoxStyle.Information)
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Bttarifa_00_Click(sender As Object, e As EventArgs) Handles Bttarifa_00.Click
        Try
            Cursor = Cursors.WaitCursor
            AbreForm(frmImportatarifas, True)
            frmImportatarifas.Dispose()
            Cursor = Cursors.Default
            aAlf(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub Bttarifa_01_Click(sender As Object, e As EventArgs) Handles Bttarifa_01.Click

        Try
            Cursor = Cursors.WaitCursor
            AbreForm(frmBorrapreciotarifa, True)
            frmBorrapreciotarifa.Dispose()
            Cursor = Cursors.Default
            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region



#Region "Checks"

    Private Sub Me_aChk_SicoCheck_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        vIndice = aChk.Index(sender)
        Select Case vIndice
            Case 4
                If aAlf(0).Text = "" Then Application.DoEvents() : aAlf(0).Focus() : Exit Sub
        End Select

    End Sub

    Private Sub Me_aChk_SicoCheck_ValueChanged(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_ValueChanged

        vIndice = aChk.Index(sender)

        Try

            '--- si se desmarca la casilla de "No borrar datos" se envia al Alf(0) para vaciar pantalla ----
            If vIndice = 0 And aChk(vIndice).Checked = False Then
                aAlf(0).Focus()
                Exit Sub
            End If
            '------------------------------------------------------------------------------------------------

            If vIndice = 3 Then 'Trazabilidad
                If aChk(vIndice).Checked = True Then
                    tbTrazabilidad.Parent = TabAlmacen
                Else
                    tbTrazabilidad.Parent = Nothing
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Combo Tipo"

    Private Sub cmbTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipo.SelectedIndexChanged
        'SEGUN EL TIPO SELECCIONADO PERMITIR SELECCIONAR SUBTIPO
        Dim idx As Short = 0

        If vFormLoad = True Then Exit Sub 'para ignorar cuando se carga el combo en el FormLoad

        '===============================================================================================
        'CONTROLAR SUB-TIPO (SEGUN EL TIPO DE PRODUCTO)
        '===============================================================================================
        Try

            If cmbTipo.SelectedIndex < 0 Then
                cmbSubTipo.SelectedIndex = fnIndexSubTipoArticulo(strSubTiposProductosConstantes.cOtros) 'otros
                cmbSubTipo.Enabled = False
            Else
                Select Case arrTiposArticulos(cmbTipo.SelectedIndex).Codigo
                    Case strTiposProductosConstantes.cProductoIntermedio, strTiposProductosConstantes.cProductoIntermedioComer, strTiposProductosConstantes.cMateriaPrima
                        cmbSubTipo.Enabled = True

                    Case Else
                        cmbSubTipo.SelectedIndex = fnIndexSubTipoArticulo(strSubTiposProductosConstantes.cOtros) 'otros
                        cmbSubTipo.Enabled = False
                End Select
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Control Sub-Tipo] - " & ex.ToString)
        End Try
        '===============================================================================================



        '===============================================================================================
        'CONTROLAR PRODUCTOS ADICIONALES Y OPCIONALES (SEGUN EL TIPO DE PRODUCTO)
        '===============================================================================================
        Try

            If arrTiposArticulos(cmbTipo.SelectedIndex).Codigo = strTiposProductosConstantes.cProductoTerminado Then
                tbAdicionales.Parent = TabAlmacen
                tbOpcionales.Parent = TabAlmacen
            Else
                tbAdicionales.Parent = Nothing
                tbOpcionales.Parent = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Control P.Adicionales y P.Opcionales] - " & ex.ToString)
        End Try
        '===============================================================================================



        '===============================================================================================
        'CONTROLAR PRODUCTOS ADICIONALES Y OPCIONALES (SEGUN EL TIPO DE PRODUCTO)
        '===============================================================================================
        Try

            If arrTiposArticulos(cmbTipo.SelectedIndex).Codigo <> strTiposProductosConstantes.cMateriaPrima Then
                tbEscandallo.Parent = TabAlmacen
            Else
                tbEscandallo.Parent = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Control Escandallo] - " & ex.ToString)
        End Try
        '===============================================================================================

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            lsTablas(iArt).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)

            CGridDt = Nothing
            CGridE = Nothing
            CGridPC = Nothing
            CGridTra = Nothing

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbInicializacionListado(LP)

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            

            sbMirarPermisosEspeciales() 'LOPD

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            sbConfiguracionGrid_Tarifas()

            aNum(0).NumDecimales = vDecimales.Costo 'ultimo costo
            aNum(3).NumDecimales = vDecimales.Costo 'medio Medio costo
            aNum(1).NumDecimales = vDecimales.Costo 'medio costo
            aNum(2).NumDecimales = vDecimales.Venta 'precio venta
            aNum(7).NumDecimales = vDecimales.Costo 'Costo Volumen
            aNum(8).NumDecimales = vDecimales.Costo 'Costo Escandallos
            aNum(9).NumDecimales = vDecimales.Venta 'Venta Escandallos
            aNum(15).NumDecimales = vDecimales.Costo 'Costo (escandallo+adicionales)

            aNum(5).NumDecimales = vDecimales.Unidades
            aNum(6).NumDecimales = vDecimales.Unidades

            Alf_00.MaxLength = vConfig.vDisgitosReferencia
            Alf_00.SetMaxLength_EnEjecucion()

            '---- cargar combo unidad de medida --------
            Umedida.Items.Add("Unidades")
            Umedida.Items.Add("Cajas")
            Umedida.SelectedIndex = 0
            '-------------------------------------------

            '---- cargar tipos de articulos ----------------
            For x As Short = 0 To arrTiposArticulos.Length - 1
                cmbTipo.Items.Add(arrTiposArticulos(x).Descripcion)
            Next
            cmbTipo.SelectedIndex = 0
            '-----------------------------------------------

            '---- cargar sub tipos de articulos ----------------
            For x As Short = 0 To arrSubTipoArticulos.Length - 1
                cmbSubTipo.Items.Add(arrSubTipoArticulos(x).Descripcion)
            Next
            cmbSubTipo.SelectedIndex = fnIndexSubTipoArticulo(strSubTiposProductosConstantes.cOtros)
            '-----------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
            Exit Sub
        End If

        sbConfiguracionGrid_Almacenes_NavGrid()
        sbConfiguraTitulosGrid_Escandallo()

        sbConfiguraTitulosGrid_StockLotes()
        sbConfiguraTitulosGrid_PlantillaCompras()
        sbConfiguraTitulosGrid_ProductosAdicionales()
        sbConfiguraTitulosGrid_ProductosOpcionales()
        sbConfiguraTitulosGrid_Descuentos()

        vFormLoad = False

        Panel1.Visible = False

    End Sub

#End Region



#Region "Grid Almacen"

    Private Sub GridA_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridA.AfterRowColChange

        If vFormLoad = True Then Exit Sub

        Try

            If GridA.get_TextMatrix(e.NewRange.r1, vCCodAl) = "" Then
                GridA.Row = e.OldRange.r1
                GridA.Col = e.OldRange.c1
            End If

        Catch ex As Exception

        End Try

    End Sub

#End Region



#Region "Grid Descuentos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aNumGDt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        vIndice = aNumGDt.Index(sender)
    End Sub

    Private Sub aNumGDt_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aNumGDt.Index(sender)
        If fnCamposObligatoriosOK(Me, aNumGDt(vIndice).hWnd, aNumGDt(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub BtnGDt_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGDt.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svDt.Value = 1

                Case 1 'fin
                    svDt.Value = svDt.Maximum

                Case 2 'RePag                
                    CGridDt.LineaAtras()

                Case 3 'AvPag
                    CGridDt.LineaAlante()

                Case 4 'Insert
                    CGridDt.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aNumGDt(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iDtCan).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDtCan).Tabla_Parseada & " WHERE Id= " & SDbl(CGridDt.Text(GridDt.Row, vCIdDt))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDtCan).Tabla & " eliminado.", vCodOper, "[Ref=" & aAlf(0).Text & "][HastaImporte=" & aNumGDt(0).Text & "]")
                        CGridDt.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGDt_Enter(sender, e)
            End Select

            aNumGDt(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGDt_Enter(sender As Object, e As System.EventArgs) Handles FocoGDt.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aNumGDt(0).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El articulo no esta grabado.", MsgBoxStyle.Exclamation)
            aNumGDt(0).Focus()
            Exit Sub
        End If
        '=========================================================================================



        '=========================================================================================
        'COMPROBAR SI YA ESTA CARGADO EL IMPORTE
        '=========================================================================================
        For i As Integer = 1 To svDt.Maximum
            If CGridDt.Text(i, vCHCanDt).ToString.ToUpper = aNumGDt(0).Text.ToUpper Then
                If i <> svDt.Value Then
                    svDt.Value = i
                    MsgBox("La cantidad introducida ya está grabada.", MsgBoxStyle.Exclamation)
                    aNumGDt(0).Focus()
                    Exit Sub
                End If
            End If
        Next
        '=========================================================================================



        Try
            CGridDt.BotonGrabarLinea()

            fnGrabarLineaDt()

            aNumGDt(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDescuentos_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDt.AfterRowColChange

        Try
            CGridDt.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDescuentos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridDt.Click
        aNumGDt(0).Focus()
    End Sub

    Private Sub SVDt_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svDt.Scroll
        SVDt_ValueChanged(sender, e)
    End Sub

    Private Sub SVDt_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svDt.ValueChanged
        CGridDt.MueveScroll()
    End Sub

#End Region



#Region "Grid Escandallo (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGE_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGE.Index(sender)

            Select Case vIndice
                Case 0 'Referencia
                    If aAlfGE(vIndice).FocoSiguiente <> aNumGE(vIUniE).hWnd Then Exit Sub
                    If aAlfGE(vIndice).Text = "" Then aAlfGE(0).Focus() : Exit Sub
                    '---- COMPROBAR SI YA ESTA CARGADA -----------------------------------------
                    For i As Integer = 1 To svE.Maximum
                        If CGridE.Text(i, vCRefE).ToString.ToUpper = aAlfGE(0).Text.ToUpper Then
                            If i <> svE.Value Then
                                svE.Value = i
                                MsgBox("La Referencia introducida ya está grabada.", MsgBoxStyle.Exclamation)
                                aAlfGE(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next


                    vRegEscandallo = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "Referencia='" & aAlfGE(vIndice).Text & "'")

                    If IsNothing(vRegEscandallo) = True Then
                        aAlfGE(vIndice).Text = ""
                        aAlfGE(vIndice + 1).Text = ""
                        aAlfGE(vIndice).Focus()
                    Else
                        aAlfGE(vIndice + 1).Text = vRegEscandallo("Descripcion")
                        If CGridE.Text(GridE.Row, vCRefE).ToString <> aAlfGE(vIndice).Text Then
                            aNumGE(vIUniE).Value = 1
                            aNumGE(vICtoE).Tag = vRegEscandallo("UltimoCosto")
                            aNumGE(vICtoE).Value = vRegEscandallo("UltimoCosto")
                            aNumGE(vIVenE).Value = vRegEscandallo("PrecioVenta")
                        End If
                    End If
            End Select

            If fnComprobarDatosAlf(Me, aAlfGE(vIndice)) = False Then Exit Sub

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGE_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfGE.Index(sender)

    End Sub

    Private Sub aAlfGE_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGE.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Referencia
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt
                    vFiltroBusca = "Tipo<>'" & strTiposProductosConstantes.cProductoTerminado & "' AND Tipo<>'" & strTiposProductosConstantes.cProductoComercial & "'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGE(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNumGE(vIUniE).Focus()
                    Else
                        aAlfGE(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGE_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGE.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridE.PrimerNum Then CGridE.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridE.PrimerNum Then CGridE.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridE.PrimerNum Then svE.Value = svE.Maximum

                Case 36 'Inicio
                    If vIndice = CGridE.PrimerNum Then svE.Value = 1
            End Select
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGE_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        vIndice = aNumGE.Index(sender)
    End Sub

    Private Sub aNumGE_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aNumGE.Index(sender)
        If fnCamposObligatoriosOK(Me, aNumGE(vIndice).hWnd, aNumGE(vIndice).TabIndex) = False Then Exit Sub        

    End Sub

    Private Sub aNumGE_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aNumGE.Index(sender)

        If vIndice = 0 Then
            aNumGE(1).Value = fnCalculoDecimales(SDbl(aNumGE(0).Value) * SDbl(aNumGE(1).Tag), vDecimales.Costo)
        End If

    End Sub

    Private Sub BtnGE_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGE.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svE.Value = 1

                Case 1 'fin
                    svE.Value = svE.Maximum

                Case 2 'RePag                
                    CGridE.LineaAtras()

                Case 3 'AvPag
                    CGridE.LineaAlante()

                Case 4 'Insert
                    vLineaInsertada = True
                    CGridE.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGE(0).Focus()
                        Exit Sub
                    End If

                    '---- comprobar si hay cantidad fabricada de ese escandallo ------------
                    If lstModelos.SelectedIndex < 0 Then Exit Sub

                    If fnHayEscandalloFabricado(aAlf(0).Text, lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString) = True Then
                        MsgBox("No se permite modificar escandallo si ya tiene cantidad fabricada.", MsgBoxStyle.Information)
                        aAlfGE(0).Focus()
                        Exit Sub
                    End If
                    '-----------------------------------------------------------------------

                    If lsTablas(iEArt).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iEArt).Tabla_Parseada & " WHERE Id=" & SDbl(CGridE.Text(GridE.Row, vCIdE))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iEArt).Tabla & " eliminado.", vCodOper, "[Ref=" & aAlf(0).Text & "][RefEscandallo=" & aAlfGE(0).Text & "]")
                        CGridE.BotonSuprimirLinea()
                        Suma_Excandallo()
                    End If

                Case 6 'Grabar línea                    
                    FocoGE_Enter(sender, e)
            End Select

            aAlfGE(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGE_Enter(sender As Object, e As System.EventArgs) Handles FocoGE.Enter


        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGE(0).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '======================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El articulo no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfGE(0).Focus()
            Exit Sub
        End If

        '---- comprobar modelo escandallo ------------------------------------------------
        If lstModelos.SelectedIndex < 0 Then
            MsgBox("No hay 'Modelo de Escandallo' seleccionado.", MsgBoxStyle.Exclamation)
            aAlfGE(0).Focus()
            Exit Sub
        End If
        '---------------------------------------------------------------------

        '---- comprobar fecha escandallo ------------------------------------------------
        If lstEscandallo.SelectedIndex < 0 Then
            MsgBox("No hay 'Fecha de Escandallo' seleccionada.", MsgBoxStyle.Exclamation)
            aAlfGE(0).Focus()
            Exit Sub
        End If
        '---------------------------------------------------------------------

        '---- Comprobar si se introdujo 'Referencia' -------------------------
        'If aAlfGE(CGridE.PrimerText).Text = "" Then
        '    MsgBox("La referencia de escandallo introducida no existe.", MsgBoxStyle.Exclamation)
        '    aAlfGE(CGridE.PrimerText).Focus()
        '    Exit Sub
        'End If

        If IsNothing(vRegEscandallo) = True Then
            MsgBox("La referencia de escandallo introducida no existe.", MsgBoxStyle.Exclamation)
            aAlfGE(CGridE.PrimerText).Focus()
            Exit Sub
        End If

        If aAlfGE(CGridE.PrimerText).Text = aAlf(0).Text Then
            MsgBox("La referencia de escandallo no puede ser la misma que la referencia del articulo.", MsgBoxStyle.Exclamation)
            aAlfGE(0).Focus()
            Exit Sub
        End If
        '---------------------------------------------------------------------

        '---- comprobar si hay cantidad fabricada de ese escandallo ------------
        If fnHayEscandalloFabricado(aAlf(0).Text, lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString) = True Then
            MsgBox("No se permite modificar escandallo si ya tiene cantidad fabricada.", MsgBoxStyle.Exclamation)
            aAlfGE(0).Focus()
            Exit Sub
        End If
        '-----------------------------------------------------------------------


        '---- comprobar el tipo de producto -----------------------------------
        '******* SE QUITA PORQUE HAY PRODUCTOS INTERMEDIOS QUE LLEVAN A SU VEZ EN EL ESCANDALLO OTRO PRODUCTO INTERMEDIO ***********
        ''(no permitir incluir en escandallo el mismo Tipo de producto que el producto padre
        'If vRegEscandallo("tipo") = arrTiposArticulos(cmbTipo.SelectedIndex).Codigo Then
        '    MsgBox("No se puede incluir en un escandallo un producto del mismo tipo que el producto padre.", MsgBoxStyle.Information)
        '    aAlfGE(CGridE.PrimerText).Focus()
        '    Exit Sub
        'End If
        '***************************************************************************************************************************

        '(no permitir incluir en escandallo los tipos "TR", "CO"
        If vRegEscandallo("tipo") = strTiposProductosConstantes.cProductoTerminado Or vRegEscandallo("tipo") = strTiposProductosConstantes.cProductoComercial Then
            MsgBox("No se puede incluir en un escandallo un tipo " & vbCrLf & "'" & arrTiposArticulos(fnIndexTipoArticulo(vRegEscandallo("tipo"))).Descripcion & "'.", MsgBoxStyle.Exclamation)
            aAlfGE(CGridE.PrimerText).Focus()
            Exit Sub
        End If
        '----------------------------------------------------------------------

        '---- Controlar orden de grabación ------------------------------------
        If cmbOrdenEscandallo.SelectedIndex <> 0 Then
            MsgBox("Para grabar escandallo seleccionar 'Orden de grabación'.", MsgBoxStyle.Exclamation)
            cmbOrdenEscandallo.Focus()
            Exit Sub
        End If
        '----------------------------------------------------------------------

        '---- Comprobar el SubTipo ----------------------------------------------------
        '(Solo permitir
        '(Si es Conjunto de Aluminio, solo permitir Cantidad=1)
        If vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cConjuntoAluminio Or vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cAceite Or vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cCarenado Then
            For i As Short = 1 To svE.Maximum
                If i <> svE.Value Then 'comprobar si no es la linea que se esta modificando
                    If (vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cConjuntoAluminio And CGridE.Text(i, vCSubT) = strSubTiposProductosConstantes.cConjuntoAluminio) Or
                        (vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cCarenado And CGridE.Text(i, vCSubT) = strSubTiposProductosConstantes.cCarenado) Or
                        (vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cAceite And CGridE.Text(i, vCSubT) = strSubTiposProductosConstantes.cAceite) Then
                        MsgBox("'" & arrSubTipoArticulos(fnIndexSubTipoArticulo(vRegEscandallo("SubTipo"))).Descripcion & "' ya existe en el escandallo.", MsgBoxStyle.Information)
                        aAlfGE(CGridE.PrimerText).Focus()
                        Exit Sub
                    End If
                End If
            Next

            If vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cConjuntoAluminio Or vRegEscandallo("SubTipo") = strSubTiposProductosConstantes.cCarenado Then
                If aNumGE(vIUniE).Value <> 1 Then
                    aNumGE(vIUniE).Value = 1
                End If
            End If
        End If
        '=========================================================================================



        Try

            CGridE.BotonGrabarLinea()

            fnGrabarLineaE()

            aAlfGE(0).Focus()

            Suma_excandallo()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarCostosEscandallo___BORRAR() '#BORRAR# - 29/12/2020 (Pasada a "modSicoGest")
        ''ACTUALIZA EL COSTO DE LOS COMPONENTES DEL ESCANDALLO
        'Dim vFechaEscandallo As String = fnFechaActualEscandallo("e.modelo", "e.referencia")
        'Dim vSQL_Registros_UPDATE As String = ""
        'Dim vSQL As String = ""

        ''================================================================================================
        ''ACTUALIZAR LA REFERENCIA ACTUAL EN ESCANDALLO
        ''================================================================================================
        'vSQL_Registros_UPDATE = "(select id from " & lsTablas(iEArt).Tabla_Parseada & " e where refEscandallo='" & aAlf(0).Text & "' and Fecha=" & vFechaEscandallo & ")"
        ''vSQL = "UPDATE " & lsTablas(iEArt).Tabla_Parseada & " SET Costo=Cantidad*" & Replace(aNum(0).Value, ",", ".") & ",Venta='" & Replace(aNum(2).Value, ",", ".") & "'" & " WHERE id IN " & vSQL_Registros_UPDATE
        'vSQL = "Costo=Cantidad*" & Replace(aNum(0).Value, ",", ".") & ",Venta='" & Replace(aNum(2).Value, ",", ".") & "'" & " WHERE id IN " & vSQL_Registros_UPDATE

        'Try

        '    '---- #borrar# - 28/12/2020 (unificado en fnUpdate_Registro) ---------------
        '    'If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = False Then
        '    '    sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iEArt).ErrorDesc)
        '    'End If
        '    '---------------------------------------------------------------------------

        '    If fnUPDATE_Registro(iEArt, vSQL) = True Then
        '        sbGrabarAccionUsuario(Name, "Costo Escandallo actualizado.", vCodOper, "[vSQL=" & vSQL & "]")
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        'End Try
        ''================================================================================================



        ''================================================================================================
        ''ACTUALIZAR REFERENCIAS QUE TENGAN LA REFERENCIA ACTUAL COMO COMPONENTE DE ESCANDALLO (intermedios)
        ''(Ejecutar dos veces, para actualizar intermedios que a su vez esten incluidos en escandallo de otros intermedios)
        ''================================================================================================
        ''Costo del ultimo escandallo (fecha más reciente) de productos intermedios 
        'Dim vSQL_Costo_Intermedio As String = "(select isnull((select top 1 sum(costo) from " & lsTablas(iEArt).Tabla_Parseada & " group by Modelo,Fecha,Referencia having Referencia=a.Referencia order by Fecha desc),0) from " & lsTablas(iArt).Tabla_Parseada & " a where a.Referencia=" & lsTablas(iEArt).Tabla_Parseada & ".RefEscandallo)"
        ''Dim vSQL_Intermedios_UPDATE As String = "UPDATE " & lsTablas(iEArt).Tabla_Parseada & " SET Costo=cantidad*" & vSQL_Costo_Intermedio & " where Refescandallo IN (select Referencia from " & lsTablas(iArt).Tabla_Parseada & " where Tipo ='IN')"
        'Dim vSQL_Intermedios_UPDATE As String = "Costo=cantidad*" & vSQL_Costo_Intermedio & " where Refescandallo IN (select Referencia from " & lsTablas(iArt).Tabla_Parseada & " where Tipo ='IN')"

        'Try

        '    '---- (Ejecutar dos veces, para actualizar intermedios que a su vez esten incluidos en escandallo de otros intermedios) -------
        '    '########borrar# - 28/12/2020  (Se unifica en fnUpdate_Registro) #############################
        '    'If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL_Intermedios_UPDATE) = False Then
        '    '    sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL_Intermedios_UPDATE & "] - " & lsTablas(iEArt).ErrorDesc)
        '    'End If

        '    'If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL_Intermedios_UPDATE) = False Then
        '    '    sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL_Intermedios_UPDATE & "] - " & lsTablas(iEArt).ErrorDesc)
        '    'End If
        '    '########borrar# - 28/12/2020  (Se unifica en fnUpdate_Registro) #############################

        '    '---- (Ejecutar dos veces, para actualizar intermedios que a su vez esten incluidos en escandallo de otros intermedios) -------
        '    fnUPDATE_Registro(iEArt, vSQL_Intermedios_UPDATE)

        '    fnUPDATE_Registro(iEArt, vSQL_Intermedios_UPDATE)
        '    '------------------------------------------------------------------------------------------------------------------------------

        '    sbGrabarAccionUsuario(Name, "Costo Escandallo intermedios actualizado.", vCodOper, "[vSQL=" & vSQL_Intermedios_UPDATE & "]")

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL_Intermedios_UPDATE & "] - " & ex.ToString)
        'End Try
        ''================================================================================================

    End Sub

    Private Sub Suma_Excandallo()
        Dim ImpoExcanda As Double = 0

        aNum(8).Text = "" : aNum(9).Text = ""

        Try
            For i As Short = 1 To svE.Maximum
                If CGridE.Value(i, vCUniE) <> 0 Then
                    aNum(8).Value = aNum(8).Value + CGridE.Value(i, vCCosE)
                    aNum(9).Value = aNum(9).Value + CGridE.Value(i, vCVenE)
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aNum(15).Value = aNum(8).Value + aNum(16).Value 'escandallo+adicionales

    End Sub

    Private Sub Suma_CostoAdicionales()

        aNum(16).Text = ""

        Try
            For i As Short = 1 To svPA.Maximum
                If CGridPA.Value(i, vCCanAD) <> 0 Then
                    aNum(16).Value = aNum(16).Value + CGridPA.Value(i, vCCtoAD)
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aNum(15).Value = aNum(8).Value + aNum(16).Value 'escandallo+adicionales

    End Sub

    Private Sub GridEscandallo_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridE.AfterRowColChange

        Try
            CGridE.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridEscandallo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridE.Click
        aAlfGE(0).Focus()
    End Sub

    Private Sub SVE_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svE.Scroll
        SVE_ValueChanged(sender, e)
    End Sub

    Private Sub SVE_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svE.ValueChanged
        CGridE.MueveScroll()
    End Sub

#Region "Combo Orden Escandallo"

    Private Sub cmbOrdenEscandallo_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbOrdenEscandallo.SelectedValueChanged

        If vFormLoad = True Then Exit Sub

        Try

            If lstEscandallo.SelectedIndex < 0 Then lstEscandallo.SelectedIndex = 0

            sbLeerEscandallo(lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

#End Region



#Region "Grid Plantilla Compras (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGPC_Enter(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGPC.Index(sender)

        Try

            If aAlfGPC(CGridPC.PrimerText).Text = "" Then
                aAlfGPC(CGridPC.PrimerText).Focus()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPC_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGPC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Código Proveedor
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
                        aAlfGPC(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfGPC(2).Focus()
                    Else
                        aAlfGPC(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGPC.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridPC.PrimerText Then CGridPC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridPC.PrimerText Then CGridPC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridPC.PrimerText Then svPC.Value = svPC.Maximum

                Case 36 'Inicio
                    If vIndice = CGridPC.PrimerText Then svPC.Value = 1
            End Select
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPC_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGPC.Index(sender)

            If fnComprobarDatosAlf(Me, aAlfGPC(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0 'Código Proveedor
                    If aAlfGPC(vIndice).FocoSiguiente <> aAlfGPC(2).hWnd Then Exit Sub
                    If aAlfGPC(vIndice).Text = "" Then aAlfGPC(0).Focus() : Exit Sub
                    aAlfGPC(vIndice).Text = aAlfGPC(vIndice).Text.PadLeft(aAlfGPC(vIndice).MaxLength, "0")

                    '=========================================================================================
                    'COMPROBAR SI YA ESTA CARGADO EL PROVEEDOR
                    '=========================================================================================
                    For i As Integer = 1 To svPC.Maximum
                        If CGridPC.Text(i, vCCodPC).ToString = aAlfGPC(0).Text Then
                            If i <> svPC.Value Then
                                svPC.Value = i
                                MsgBox("El Proveedor introducido ya está grabado.", MsgBoxStyle.Exclamation)
                                aAlfGPC(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next
                    '=========================================================================================

                    aAlfGPC(1).Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlfGPC(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlfGPC(vIndice).Text = ""
                        aAlfGPC(vIndice + 1).Text = ""
                        aAlfGPC(vIndice).Focus()
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPC_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfGPC.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlfGPC(vIndice).hWnd, aAlfGPC(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub aNumGPC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumGPC.Index(sender)

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = False
            e.Handled = True
            If vIndice >= 0 And vIndice <= 3 Then
                If aNumGPC(vIndice).Value = 0 Then aNumGPC(4).Focus()
            End If
        End If

    End Sub

    Private Sub aNumGPC_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumGPC.Index(sender)

        Try

            If aAlfGPC(CGridPC.PrimerText).Text = "" Then
                aAlfGPC(CGridPC.PrimerText).Focus()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGPC_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aNumGPC.Index(sender)
        If fnCamposObligatoriosOK(Me, aNumGPC(vIndice).hWnd, aNumGPC(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub BtnGPC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGPC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svPC.Value = 1

                Case 1 'fin
                    svPC.Value = svPC.Maximum

                Case 2 'RePag                
                    CGridPC.LineaAtras()

                Case 3 'AvPag
                    CGridPC.LineaAlante()

                Case 4 'Insert
                    CGridPC.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGPC(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iPCom).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPCom).Tabla_Parseada & " WHERE Id=" & SDbl(CGridPC.Text(GridPC.Row, vCIdPC))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPCom).Tabla & " eliminado.", vCodOper, "[Ref=" & aAlf(0).Text & "][CodProveedor=" & aAlfGPC(0).Text & "]")
                        CGridPC.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGPC_Enter(sender, e)
            End Select

            aAlfGPC(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGPC_Enter(sender As Object, e As System.EventArgs) Handles FocoGPC.Enter



        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGPC(0).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El articulo no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfGPC(0).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'Proveedor'
        If aAlfGPC(CGridPC.PrimerText).Text = "" Then aAlfGPC(CGridPC.PrimerText).Focus() : Exit Sub
        '=========================================================================================



        Try
            CGridPC.BotonGrabarLinea()

            fnGrabarLineaPC()

            aAlfGPC(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPlantillaCompras_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridPC.AfterRowColChange

        Try
            CGridPC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPlantillaCompra_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridPC.Click
        aAlfGPC(0).Focus()
    End Sub

    Private Sub SVPC_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svPC.Scroll
        SVPC_ValueChanged(sender, e)
    End Sub

    Private Sub SVPC_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svPC.ValueChanged
        CGridPC.MueveScroll()
    End Sub

#End Region



#Region "Grid Productos Adicionales (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGPA_Enter(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGPA.Index(sender)

        Try

            If aAlfGPA(CGridPA.PrimerText).Text = "" Then
                aAlfGPA(CGridPA.PrimerText).Focus()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPA_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGPA.Index(sender)

        Try
            Select Case vIndice
                Case 0 'referencia
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGPA(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfGPA(1).Focus()
                    Else
                        aAlfGPA(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPA_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGPA.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridPA.PrimerNum Then CGridPA.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridPA.PrimerNum Then CGridPA.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridPA.PrimerNum Then svPA.Value = svPA.Maximum

                Case 36 'Inicio
                    If vIndice = CGridPA.PrimerNum Then svPA.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPA_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGPA.Index(sender)

            If fnComprobarDatosAlf(Me, aAlfGPA(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0 'referencia                    
                    If aAlfGPA(vIndice).FocoSiguiente <> aAlfGPA(1).hWnd Then Exit Sub
                    If aAlfGPA(vIndice).Text = "" Then aAlfGPA(0).Focus() : Exit Sub

                    '=========================================================================================
                    'COMPROBAR QUE NO SEA LA MISMA REFERENCIA QUE LA PRINCIPAL
                    '=========================================================================================
                    If aAlf(0).Text = aAlfGPA(0).Text Then
                        MsgBox("La referencia principal no se puede incluir como 'Producto Adicional'.", MsgBoxStyle.Exclamation)
                        aAlfGPA(0).Focus()
                    End If
                    '=========================================================================================

                    '=========================================================================================
                    'COMPROBAR SI YA ESTA CARGADA LA REFERENCIA
                    '=========================================================================================
                    For i As Short = 1 To svPA.Maximum
                        If CGridPA.Text(i, vCRefAd).ToString = aAlfGPA(0).Text Then
                            If i <> svPA.Value Then
                                svPA.Value = i
                                MsgBox("La referencia adicional introducida ya está grabada.", MsgBoxStyle.Exclamation)
                                aAlfGPA(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next
                    '=========================================================================================

                    Dim vRegPA As DataRow
                    vRegPA = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfGPA(vIndice).Text & "'")
                    If IsNothing(vRegPA) = True Then
                        aAlfGPA(vIndice).Text = ""
                        aAlfGPA(vIndice + 1).Text = ""
                        aAlfGPA(vIndice).Focus()
                    Else
                        aAlfGPA(1).Text = vRegPA("descripcion")
                        aNumGAd(0).Value = 1
                        aNumGAd(1).Tag = vRegPA("UltimoCosto")
                        aNumGAd(1).Value = vRegPA("UltimoCosto")
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGAd_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumGAd.Index(sender)

    End Sub

    Private Sub aNumGAd_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aNumGAd.Index(sender)

        If vIndice = 0 Then
            aNumGAd(1).Value = fnCalculoDecimales(SDbl(aNumGAd(0).Value) * SDbl(aNumGAd(1).Tag), vDecimales.Costo)
        End If

    End Sub


    Private Sub BtnGPA_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGPA.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svPA.Value = 1

                Case 1 'fin
                    svPA.Value = svPA.Maximum

                Case 2 'RePag                
                    CGridPA.LineaAtras()

                Case 3 'AvPag
                    CGridPA.LineaAlante()

                Case 4 'Insert
                    CGridPA.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGPA(0).Focus()
                        Exit Sub
                    End If

                    If fnEliminarLineaPA(CGridPA.Text(GridPA.Row, vCRefAd)) = True Then
                        CGridPA.BotonSuprimirLinea()
                        Suma_CostoAdicionales()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGPA_Enter(sender, e)
            End Select

            aAlfGPA(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGPA_Enter(sender As Object, e As System.EventArgs) Handles FocoGPA.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGPA(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El articulo no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfGPA(0).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'referencia adicional'
        If aAlfGPA(CGridPA.PrimerText).Text = "" Then aAlfGPA(CGridPA.PrimerText).Focus() : Exit Sub
        '=========================================================================================



        '=========================================================================================
        'COMPROBAR SI SE ESTA MODIFICANDO UNA LINEA
        '=========================================================================================
        If svPA.Value < svPA.Maximum Then
            If MsgBox("¿Modificar el producto de la línea seleccionada?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                aAlfGPA(0).Focus()
                Exit Sub
            End If

            fnEliminarLineaPA(CGridPA.Text(GridPA.Row, vCRefAd)) 'eliminar línea
        End If
        '=========================================================================================



        Try
            CGridPA.BotonGrabarLinea()

            fnGrabarLineaPa()

            aAlfGPA(0).Focus()

            Suma_CostoAdicionales()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPA_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridPA.AfterRowColChange

        Try
            CGridPA.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPA_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridPA.Click
        aAlfGPA(0).Focus()
    End Sub

    Private Sub SVPA_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svPA.Scroll
        SVPA_ValueChanged(sender, e)
    End Sub

    Private Sub SVPA_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svPA.ValueChanged
        CGridPA.MueveScroll()
    End Sub

#End Region



#Region "Grid Productos Opcionales (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGPO_Enter(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGPO.Index(sender)

        Try

            If aAlfGPO(CGridPO.PrimerText).Text = "" Then
                aAlfGPO(CGridPO.PrimerText).Focus()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPO_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGPO.Index(sender)

        Try
            Select Case vIndice
                Case 0 'referencia
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGPO(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfGPO(1).Focus()
                    Else
                        aAlfGPO(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPO_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGPO.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridPO.PrimerNum Then CGridPO.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridPO.PrimerNum Then CGridPO.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridPO.PrimerNum Then svPO.Value = svPO.Maximum

                Case 36 'Inicio
                    If vIndice = CGridPO.PrimerNum Then svPO.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGPO_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGPO.Index(sender)

            If fnComprobarDatosAlf(Me, aAlfGPO(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0 'referencia                    
                    If aAlfGPO(vIndice).FocoSiguiente <> aAlfGPO(1).hWnd Then Exit Sub
                    If aAlfGPO(vIndice).Text = "" Then aAlfGPO(0).Focus() : Exit Sub

                    '=========================================================================================
                    'COMPROBAR QUE NO SEA LA MISMA REFERENCIA QUE LA PRINCIPAL
                    '=========================================================================================
                    If aAlf(0).Text = aAlfGPO(0).Text Then
                        MsgBox("La referencia principal no se puede incluir como 'Producto Opcional'.", MsgBoxStyle.Exclamation)
                        aAlfGPO(0).Focus()
                    End If
                    '=========================================================================================

                    '=========================================================================================
                    'COMPROBAR SI YA ESTA CARGADA LA REFERENCIA
                    '=========================================================================================
                    For i As Short = 1 To svPO.Maximum
                        If CGridPO.Text(i, vCRefOp).ToString = aAlfGPO(0).Text Then
                            If i <> svPO.Value Then
                                svPO.Value = i
                                MsgBox("La referencia opcional introducida ya está grabada.", MsgBoxStyle.Exclamation)
                                aAlfGPO(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next
                    '=========================================================================================

                    aAlfGPO(1).Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & aAlfGPO(vIndice).Text & "'")
                    If lsTablas(iArt).Status = 4 Then
                        aAlfGPO(vIndice).Text = ""
                        aAlfGPO(vIndice + 1).Text = ""
                        aAlfGPO(vIndice).Focus()
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGOp_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumGOp.Index(sender)

    End Sub

    Private Sub BtnGPO_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGPO.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svPO.Value = 1

                Case 1 'fin
                    svPO.Value = svPO.Maximum

                Case 2 'RePag                
                    CGridPO.LineaAtras()

                Case 3 'AvPag
                    CGridPO.LineaAlante()

                Case 4 'Insert
                    CGridPO.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGPO(0).Focus()
                        Exit Sub
                    End If

                    If fnEliminarLineaPO(CGridPO.Text(GridPO.Row, vCRefOp)) = True Then
                        CGridPO.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGPO_Enter(sender, e)
            End Select

            aAlfGPA(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGPO_Enter(sender As Object, e As System.EventArgs) Handles FocoGPO.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGPO(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El articulo no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfGPO(0).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'referencia adicional'
        If aAlfGPO(CGridPO.PrimerText).Text = "" Then aAlfGPO(CGridPO.PrimerText).Focus() : Exit Sub
        '=========================================================================================



        '=========================================================================================
        'COMPROBAR SI SE ESTA MODIFICANDO UNA LINEA
        '=========================================================================================
        If svPO.Value < svPO.Maximum Then
            If MsgBox("¿Modificar el producto de la línea seleccionada?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                aAlfGPO(0).Focus()
                Exit Sub
            End If

            fnEliminarLineaPO(CGridPO.Text(GridPO.Row, vCRefOp)) 'eliminar línea
        End If
        '=========================================================================================



        Try
            CGridPO.BotonGrabarLinea()

            fnGrabarLineaPO()

            aAlfGPO(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPO_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridPO.AfterRowColChange

        Try
            CGridPO.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridPO_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridPO.Click
        aAlfGPO(0).Focus()
    End Sub

    Private Sub SVPo_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svPO.Scroll
        SVPO_ValueChanged(sender, e)
    End Sub

    Private Sub SVPO_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svPO.ValueChanged
        CGridPO.MueveScroll()
    End Sub

#End Region



#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado


    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 17) = True Then
                    LP.Impresora = vIMPRESORA_Seleccionada
                Else
                    LP.CancelaListado = True
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region


#Region "lstEscandallo"

    Private Sub lstEscandallo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstEscandallo.SelectedIndexChanged
        Dim vIdx As Short = lstEscandallo.SelectedIndex

        'If vIdx < 0 Then vIdx = 0
        If vIdx < 0 Then Exit Sub

        If lstEscandallo.SelectedIndex < 0 Then lstEscandallo.SelectedIndex = 0

        Try

            aFec(0).Text = ""
            sbLeerEscandallo(lstModelos.Items(lstModelos.SelectedIndex).ToString, lstEscandallo.Items(vIdx).ToString)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        aAlfGE(0).Focus()

    End Sub

#End Region



#Region "lstModelos Escandallo"

    Private Sub lstModelos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstModelos.SelectedIndexChanged
        Dim vIdx As Short = lstModelos.SelectedIndex

        CGridE.Borra_Grid()

        If vIdx < 0 Then vIdx = 0

        If lstModelos.SelectedIndex < 0 Then lstModelos.SelectedIndex = 0

        Try

            sbLeerEscandalloFechas(lstModelos.Items(vIdx).ToString)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        aAlfGE(0).Focus()

    End Sub

#End Region



#Region "Num"

    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnClick

        vIndice = aNum.Index(sender)
        If fnCamposObligatoriosOK(Me, aNum(vIndice).hWnd, aNum(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



#Region "Tabs"

    Private Sub TabAlmacen_Click(sender As Object, e As System.EventArgs) Handles TabAlmacen.Click


        If fnCamposObligatoriosOK(Me) = False Then Exit Sub

        Select Case TabAlmacen.SelectedIndex
            Case 1 'Escandallo
                aAlfGE(0).Focus()

            Case 2 'Plantilla de Compras
                aAlfGPC(0).Focus()

            Case 3 'Descuentos
                aNumGDt(0).Focus()

            Case 4 'productos adicionales
                aAlfGPA(0).Focus()

            Case 5 'productos opcionales
                aAlfGPO(0).Focus()

            Case 6 'datos tecnicos
                aAlf(12).Focus()
        End Select

    End Sub

    Private Sub TabPrecios_Click(sender As Object, e As System.EventArgs) Handles TabPrecios.Click

        If fnCamposObligatoriosOK(Me) = False Then Exit Sub

        Select Case TabPrecios.SelectedIndex
            Case 0 'Precios
                aNum(0).Focus()

            Case 1 'Tarifas
                If GridT.Rows > 1 Then
                    GridT.Focus()
                End If
        End Select

    End Sub

#End Region



    '=======================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            'If fnAbreTablaAux(iAuxStkPR, iDPPro, Me.Name) = False Then Exit Function
            'If fnAbreTablaAux(iAuxStkPS, iDPCli, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxLot, iLot, Me.Name) = False Then Exit Function

            fnAbrirTablas = True

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Sub fnGrabarLineaE()
        'Grabar línea de Escandallo
        '(Devuelve el ID de la línea)

        Dim vExiste As Boolean = False
        Dim vLinOrden As Integer = 0

        Try

            If lsTablas(iEArt).GetEqual("Id='" & CGridE.Text(GridE.Row - 1, vCIdE) & "'") = False Then
                lsTablas(iEArt).AddNew()
                If svE.Value = 1 Then
                    vLinOrden = 100
                Else
                    If vLineaInsertada = True Then
                        vLineaInsertada = False
                        vLinOrden = CGridE.Value(svE.Value - 2, vOrdE) + 1 'Linea insertada por el medio                
                    Else
                        vLinOrden = CGridE.Value(svE.Value - 2, vOrdE) + 100
                    End If
                    lsTablas(iEArt).Fila("Orden") = vLinOrden
                End If
            Else
                vExiste = True
                If lsTablas(iEArt).Fila("Orden") = 0 Then
                    lsTablas(iEArt).Fila("Orden") = (svE.Value - 1) * 100
                End If
            End If

            lsTablas(iEArt).Fila("Modelo") = lstModelos.Items(lstModelos.SelectedIndex).ToString
            lsTablas(iEArt).Fila("fecha") = fnValidaFecha(lstEscandallo.Items(lstEscandallo.SelectedIndex).ToString, SentidoFecha.F_Grabar)
            lsTablas(iEArt).Fila("Referencia") = aAlf(0).Text
            lsTablas(iEArt).Fila("RefEscandallo") = CGridE.Text(svE.Value - 1, vCRefE)
            lsTablas(iEArt).Fila("Cantidad") = CGridE.Value(svE.Value - 1, vCUniE)
            lsTablas(iEArt).Fila("Costo") = CGridE.Value(svE.Value - 1, vCCosE)
            lsTablas(iEArt).Fila("Venta") = CGridE.Value(svE.Value - 1, vCVenE)

            If vExiste = False Then
                vPosition = lsTablas(iEArt).Insert(True)
                GridE.set_TextMatrix(GridE.Row - 1, vCIdE, vPosition)
                GridE.set_TextMatrix(GridE.Row - 1, vOrdE, vLinOrden)
                GridE.set_TextMatrix(GridE.Row - 1, vCSubT, vRegEscandallo("SubTipo"))
            Else
                lsTablas(iEArt).Update()
            End If

            If lsTablas(iEArt).Status <> 0 Then
                sbERRORES(lsTablas(iEArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Fecha=" & aFec(0).Text & "][Referencia=" & aAlf(0).Text & "][ref.Escandallo=" & CGridE.Text(svE.Value - 1, 0) & "][Unidades=" & CGridE.Value(svE.Value - 1, 3) & "][Costo=" & CGridE.Value(svE.Value - 1, 4) & "][Linea=" & svE.Value - 1 & "]")
        End Try

    End Sub

    'Grabar línea de Plantilla Compras
    '(Devuelve el ID de la línea)

    Private Sub fnGrabarLineaPC()
        Dim vExiste As Boolean = False

        Try

            If lsTablas(iPCom).GetEqual("Id='" & CGridPC.Text(GridPC.Row - 1, vCIdPC) & "'") = False Then
                lsTablas(iPCom).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iPCom).Fila("Referencia") = aAlf(0).Text
            lsTablas(iPCom).Fila("Proveedor") = CGridPC.Text(GridPC.Row - 1, vCCodPC)
            lsTablas(iPCom).Fila("RefProveedor") = CGridPC.Text(GridPC.Row - 1, vCRefProPC)
            lsTablas(iPCom).Fila("CodBarras") = CGridPC.Text(GridPC.Row - 1, vCEANPC)
            lsTablas(iPCom).Fila("Dto1") = CGridPC.Value(GridPC.Row - 1, vCDto1PC)
            lsTablas(iPCom).Fila("Dto2") = CGridPC.Value(GridPC.Row - 1, vCDto2PC)
            lsTablas(iPCom).Fila("Dto3") = CGridPC.Value(GridPC.Row - 1, vCDto3PC)
            lsTablas(iPCom).Fila("Dto4") = CGridPC.Value(GridPC.Row - 1, vCDto4PC)
            lsTablas(iPCom).Fila("Neto") = CGridPC.Value(GridPC.Row - 1, vCNetoPC)

            If vExiste = False Then
                vPosition = lsTablas(iPCom).Insert(True)
                GridPC.set_TextMatrix(GridPC.Row - 1, vCIdPC, vPosition)
            Else
                lsTablas(iPCom).Update()
            End If

            If lsTablas(iPCom).Status <> 0 Then
                sbERRORES(lsTablas(iPCom), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPCom).Tabla_Parseada & " grabado.", vCodOper, IIf(vExiste, "[ACTUALIZADO]", "[NUEVO]") & " - [Referencia=" & aAlf(0).Text & "][Proveedor=" & CGridPC.Text(GridPC.Row - 1, vCCodPC) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub fnGrabarLineaPA()
        Dim vSQL As String = ""

        Try

            vSQL = "INSERT INTO " & lsTablas(iPAd).Tabla_Parseada & " (Referencia," &
                                                                           "RefAdicional, " &
                                                                           "Cantidad, " &
                                                                           "Costo) " &
                                                                  "VALUES('" & aAlf(0).Text & "'," &
                                                                         "'" & CGridPA.Text(GridPA.Row - 1, vCRefAd) & "'," &
                                                                         "'" & Replace(CGridPA.Value(GridPA.Row - 1, vCCanAD), ",", ".") & "'," &
                                                                         "'" & Replace(CGridPA.Value(GridPA.Row - 1, vCCtoAD), ",", ".") & "')"

            If lsTablas(iPAd).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPAd), Name, "[vSQL=" & vSQL & "]")
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPAd).Tabla_Parseada & " grabado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefAdicional=" & CGridPA.Text(GridPA.Row - 1, vCRefAd) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub fnGrabarLineaPO()
        Dim vSQL As String = ""

        Try

            vSQL = "INSERT INTO " & lsTablas(iPOp).Tabla_Parseada & " (Referencia," &
                                                                           "RefOpcional, " &
                                                                           "Cantidad) " &
                                                                  "VALUES('" & aAlf(0).Text & "'," &
                                                                         "'" & CGridPO.Text(GridPO.Row - 1, vCRefOp) & "'," &
                                                                         "'" & Replace(CGridPO.Value(GridPO.Row - 1, vCCanOp), ",", ".") & "')"

            If lsTablas(iPOp).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPOp), Name, "[vSQL=" & vSQL & "]")
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPOp).Tabla_Parseada & " grabado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefAdicional=" & CGridPO.Text(GridPO.Row - 1, vCRefOp) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Function fnEliminarLineaPA(pReferencia As String) As Boolean

        fnEliminarLineaPA = False

        Try

            If lsTablas(iPAd).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPAd).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' and RefAdicional='" & pReferencia & "'") = True Then
                fnEliminarLineaPA = True
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPAd).Tabla & " eliminado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefAdicional=" & pReferencia & "]")
            Else
                sbGrabarSQLlog(lsTablas(iPAd), Name, "[pReferencia=" & pReferencia & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[pReferencia=" & pReferencia & "] - " & ex.ToString)
        End Try

    End Function

    Private Function fnEliminarLineaPO(pReferencia As String) As Boolean

        fnEliminarLineaPO = False

        Try

            If lsTablas(iPOp).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPOp).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' and RefOpcional='" & pReferencia & "'") = True Then
                fnEliminarLineaPO = True
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPOp).Tabla & " eliminado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefOpcional=" & pReferencia & "]")
            Else
                sbGrabarSQLlog(lsTablas(iPOp), Name, "[pReferencia=" & pReferencia & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[pReferencia=" & pReferencia & "] - " & ex.ToString)
        End Try

    End Function

    'Grabar línea de Descuentos
    '(Devuelve el ID de la línea)

    Sub fnGrabarLineaDt()
        Dim vExiste As Boolean = False


        Try

            If lsTablas(iDtCan).GetEqual("Id='" & CGridDt.Text(GridDt.Row - 1, vCIdDt) & "'") = False Then
                lsTablas(iDtCan).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iDtCan).Fila("Referencia") = aAlf(0).Text
            lsTablas(iDtCan).Fila("HastaCantidad") = CGridDt.Value(GridDt.Row - 1, vCHCanDt)
            lsTablas(iDtCan).Fila("Dto") = CGridDt.Value(GridDt.Row - 1, vCDt)
            lsTablas(iDtCan).Fila("Precio") = CGridDt.Value(GridDt.Row - 1, vCPreDt)



            If vExiste = False Then
                vPosition = lsTablas(iDtCan).Insert(True)
                GridDt.set_TextMatrix(GridDt.Row - 1, vCIdDt, vPosition)
            Else
                lsTablas(iDtCan).Update()
            End If

            If lsTablas(iDtCan).Status <> 0 Then
                sbERRORES(lsTablas(iDtCan), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'DEVUELVE LA REFERENCIA NUEVA CREADA
    Private Function fnDuplicarArticulo() As String
        Dim vSQL As String = ""
        Dim vCadenaCampos As String = ""
        Dim vCadenaCamposSET As String = ""
        Dim vCampos() As String

        fnDuplicarArticulo = ""

        '=================================================
        'COMPROBAR SI EXISTE EL ARTICULO QUE SE DESEA DUPLICAR
        '=================================================
        If Not IsNumeric(aAlf(0).Tag) Then
            MsgBox($"El articulo que desea duplicar no existe.", MsgBoxStyle.Exclamation)
            Exit Function
        End If
        '=================================================



        '=================================================
        'PEDIR LA NUEVA REFERENCIA
        '=================================================
        Dim vRefNueva As String = InputBox("Introducir la nueva referencia", "Duplicar articulo").ToUpper()

        If vRefNueva.Trim = "" Then Exit Function

        '---- COMPROBAR SI YA EXISTE LA REFERENCIA A CREAR -------------
        Dim vReg As DataRow
        vReg = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "Referencia='" & vRefNueva & "'")
        If IsNothing(vReg) = False Then
            MsgBox($"La referencia '{vRefNueva}' ya existe.", MsgBoxStyle.Exclamation)
            Exit Function
        End If
        '---------------------------------------------------------------
        '=================================================



        '=================================================
        'DUPLICAR FICHA ARTICULO
        '=================================================
        Try

            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iArt).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iArt).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iArt).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iArt), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iArt).ErrorSQL)
            Else
                fnDuplicarArticulo = vRefNueva
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iArt).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando articulo][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '=================================================



        If fnDuplicarArticulo = "" Then Exit Function



        '=================================================
        'DUPLICAR PLANTILLA DE COMPRAS
        '=================================================
        Try
            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iPCom).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iPCom).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iPCom).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iPCom).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPCom), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iPCom).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPCom).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando Plantilla compra][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '=================================================



        '=================================================
        'DUPLICAR DESCUENTOS CANTIDAD
        '=================================================
        Try
            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iDtCan).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iDtCan).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iDtCan).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iDtCan).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iDtCan), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iDtCan).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDtCan).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando Dto cantidad][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '=================================================



        '=================================================
        'DUPLICAR ESCANDALLO ARTICULO
        '=================================================
        Try
            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iEArt).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iEArt).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iEArt).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iEArt).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iEArt).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando Escandallo articulo][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try



        '---- ACTUALIZAR ESCANDALLO DUPLICADO --------- D2-245
        '(Fabricado = False)
        Try

            vSQL = $"UPDATE {lsTablas(iEArt).Tabla_Parseada} SET Fabricado='false' where Referencia='{vRefNueva}'"
            If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iEArt), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iEArt).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iEArt).Tabla & " duplicado actualizado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizando Escandallo Duplicado][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '------------------------------------------------
        '=================================================



        '=================================================
        'DUPLICAR PRODUCTOS ADICIONALES
        '=================================================
        Try
            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iPAd).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iPAd).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iPAd).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iPAd).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPAd), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iPAd).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPAd).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando productos adicionales][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '=================================================



        '=================================================
        'DUPLICAR PRODUCTOS OPCIONALES
        '=================================================
        Try
            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iPOp).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iPOp).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iPOp).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iPOp).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPOp), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iPOp).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPOp).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando productos opcionales][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '=================================================



        '=================================================
        'DUPLICAR TARIFAS PRECIOS
        '=================================================
        Try
            '---- OBTENER LOS CAMPOS DE LA TABLA ---------------------            
            vCadenaCampos = ""
            vCadenaCamposSET = ""
            vSQL = ""
            vCampos = fnLeerCamposTabla(lsTablas(iPre).Tabla_Parseada)

            For i As Short = 0 To vCampos.Count - 1
                If vCampos(i).ToUpper <> "ID" Then
                    If vCadenaCampos <> "" Then
                        vCadenaCampos = vCadenaCampos & ","
                        vCadenaCamposSET = vCadenaCamposSET & ","
                    End If

                    vCadenaCampos = vCadenaCampos & vCampos(i)

                    If vCampos(i).ToUpper = "REFERENCIA" Then
                        vCadenaCamposSET = vCadenaCamposSET & "'" & vRefNueva & "'"
                    Else
                        vCadenaCamposSET = vCadenaCamposSET & vCampos(i)
                    End If
                End If
            Next
            '--------------------------------------------------------

            vSQL = "INSERT INTO " & lsTablas(iPre).Tabla_Parseada & " (" & vCadenaCampos & ") (SELECT " & vCadenaCamposSET & " FROM " & lsTablas(iPre).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "')"

            If lsTablas(iPre).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iPre), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iPre).ErrorSQL)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iPre).Tabla & " duplicado.", vCodOper, "[Referencia=" & aAlf(0).Text & "][RefNueva=" & vRefNueva & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Duplicando tarifas precios][vSQL=" & vSQL & "] - " & ex.ToString)
        End Try
        '=================================================

    End Function


#End Region



#Region "Procedimientos"

    Private Sub sbAnterior()

        Try
            If lsTablas(iArt).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iArt).MoveLast()
            Else
                lsTablas(iArt).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iArt).MovePrevious()
            End If

            If lsTablas(iArt).Status <> 0 And lsTablas(iArt).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            '---- COMPROBAR SI TIENE ESCANDALLO FABRICADO --------------- D1-225
            Dim vReg As DataRow
            Dim vSQL As String = "select count(*) as Cuenta from " & lsTablas(iEArt).Tabla_Parseada & " where referencia='" & aAlf(0).Text & "' and Fabricado='true'"
            vReg = lsTablas(0).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                If vReg("cuenta") > 0 Then
                    MsgBox("No se puede eliminar el registro." & vbCrLf & "La referencia '" & aAlf(0).Text & "' ya tiene fabricación.", MsgBoxStyle.Exclamation)
                    aAlf(1).Focus()
                    Exit Sub
                End If
            End If
            vReg = Nothing
            '-------------------------------------------------------------

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iArt).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iArt).Delete()

            If lsTablas(iArt).Status <> 0 Then
                sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                'Eliminar Stock almacenes
                If lsTablas(IArAl).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(IArAl).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(IArAl), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar Tarifas
                If lsTablas(iPre).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPre).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iPre), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar Escandallo
                If lsTablas(iEArt).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iEArt).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iEArt), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar Plantilla de Compras
                If lsTablas(iPCom).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPCom).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iEArt), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar Descuentos
                If lsTablas(iDtCan).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDtCan).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iDtCan), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar Stock Lotes
                If lsTablas(iStLot).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iStLot).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iStLot), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar Lotes
                If lsTablas(iLot).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iLot).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iLot), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar opcionales
                If lsTablas(iPOp).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPOp).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iPOp), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                'Eliminar adicionales
                If lsTablas(iPAd).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPAd).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "'") = False Then
                    sbERRORES(lsTablas(iPAd), Name, "[Referencia=" & aAlf(0).Text & "]")
                End If

                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iArt).Tabla & " eliminado.", vCodOper, "[Referencia=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        If Not peF5.Acceso Then
            MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If peF5.Email Then
            sbEnvioAlarmaEmail(vCodOper, "Busqueda Selectiva [F5] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
        End If

        Try            

            sbAbrirBusquedaSelectiva(iArt, "Artículos")

            If vTraspasa <> "" Then
                lsTablas(iArt).GetDirect(SDbl(vTraspasa))
                vTraspasa = ""
                sbLeer()
                aAlf(1).Focus()
            Else
                aAlf(0).Focus()
            End If
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCargarAlmacenes()

        Try

            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================
            lsTablas(iAlm).Lector_Cargar("codigo,nombre,Actualiza", lsTablas(iAlm).Tabla, "", "codigo")
            Do Until lsTablas(iAlm).Lector.Read = False
                'If lsTablas(iAlm).Lector("actualiza") = True Then
                GridA.AddItem(lsTablas(iAlm).Lector("Codigo") & IIf(lsTablas(iAlm).Lector("Actualiza") = True, "S", "N") & vbTab & lsTablas(iAlm).Lector("Codigo") & "-" & lsTablas(iAlm).Lector("Nombre"))
                'End If
            Loop
            lsTablas(iAlm).Lector_Cerrar()

            If GridA.Rows < 5 Then
                GridA.Rows = 5
            Else
                'comprobar la líneas que entran
                Dim vAlto As Integer = TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - GridA.Top - (pnTotalAlmacen.Height * 4)
                Dim vNLineas As Integer = Int(vAlto / GridA.get_RowHeight(1)) - 1 'se resta la línea de cabecera

                If vNLineas >= lsTablas(iAlm).TotalRecords Then                    
                    GridA.Height = GridA.get_RowHeight(1) * GridA.Rows
                End If
            End If

            GridA.Tag = lsTablas(iAlm).TotalRecords 'guardar el nº de almacenes cargados (para limpiar las celdas)
            '======================================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguracionGrid_Almacenes_NavGrid()

        Try

            '======================================================================================================================
            'CONFIGURAR GRID CON CLASE NAVGRID
            '======================================================================================================================

            GridA.Rows = 1
            GridA.Cols = vCAU + 1

            GridA.set_ColHidden(vCCodAl, True) 'Ocultar columna 'Código Almacén'

            GridA.set_MergeRow(0, True)

            '---- Formato para columnas numericas ------------------------------------------
            GridA.set_ColFormat(vCAU, vDecimales.MascaraUnidades)
            '-------------------------------------------------------------------------------

            '---- Textos de cabecera -------------------------------------------------------
            GridA.set_TextMatrix(0, vCAl, "Almacén")
            GridA.set_ColWidth(vCAl, 170)
            GridA.set_TextMatrix(0, vCIU, "Inicial año") 'Inicial año Und.
            GridA.set_ColWidth(vCIU, 100)
            GridA.set_TextMatrix(0, vCAU, "Actual") 'Actual                
            GridA.set_ColWidth(vCAU, 100)
            'Ancho Grid
            GridA.Width = GridA.get_ColWidth(vCAl) + GridA.get_ColWidth(vCIU) + GridA.get_ColWidth(vCAU)
            '-------------------------------------------------------------------------------

            '---- Alineación de columnas -----------------------------------------------            
            GridA.set_FixedAlignment(vCIU, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            GridA.set_FixedAlignment(vCAU, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            '---------------------------------------------------------------------------

            sbCargarAlmacenes()

            '---- Aplicar configuración -------------------------------------------------
            With Navst
                .Grid = GridA                
                .ColumnasNoTocar = "|00|01|02|03"
                '               012345
                .TipoColumna = "AANN"
                .Longitud = "00250808"
                .Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0")
                .FocoAnterior = aNum(11)
                .FocoSiguiente = aNum(10)
                ' .FocoSiguiente = aNum(2)
                .BackColorCabecera = Color.FromArgb(255, 255, 192)
                .BackColorNoTocar = Color.FromArgb(255, 255, 192)
                .ForeColorNoTocar = Color.Blue
            End With
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpFontBold, 0, 0, 0, GridA.Cols - 1) = True 'Poner Negrita a cabeceras
            '-----------------------------------------------------------------------------

            '---- Colocar paneles ------------------------------                                
            pnStock.Visible = False
            pnInicial.Text = "Stock"
            pnInicial.Left = GridA.LeftCol + GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpLeft, 0, vCIU) + 7
            pnInicial.Width = GridA.get_ColWidth(vCIU) + GridA.get_ColWidth(vCAU) + 1

            pnTotalAlmacen.Left = GridA.LeftCol + GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpLeft, 0, vCAU) + 7
            pnTotalAlmacen.Width = GridA.get_ColWidth(vCAU) + 1
            '---------------------------------------------------
            '======================================================================================================================



            '======================================================================================================================
            'CONFIGURAR PROPIEDADES SEGUN LINEAS CARGADAS
            '======================================================================================================================
            '---- Colocar paneles -----------------------------------            
            pnRecibir.Left = pnTotalAlmacen.Left
            pnServir.Left = pnTotalAlmacen.Left
            pnPendFabricar.Left = pnTotalAlmacen.Left
            pnReservadoFab.Left = pnTotalAlmacen.Left
            pnVirtual.Left = pnTotalAlmacen.Left

            pnRecibir.Width = pnTotalAlmacen.Width
            pnServir.Width = pnTotalAlmacen.Width
            pnPendFabricar.Width = pnTotalAlmacen.Width
            pnReservadoFab.Width = pnTotalAlmacen.Width
            pnVirtual.Width = pnTotalAlmacen.Width

            pnTotalAlmacen.Top = GridA.Top + GridA.Height - 1
            pnRecibir.Top = pnTotalAlmacen.Top + pnTotalAlmacen.Height - 1
            pnServir.Top = pnRecibir.Top + pnRecibir.Height - 1
            pnPendFabricar.Top = pnServir.Top + pnServir.Height - 1
            pnReservadoFab.Top = pnPendFabricar.Top + pnPendFabricar.Height - 1
            pnVirtual.Top = pnReservadoFab.Top + pnReservadoFab.Height - 1

            pnInfoAlmacen.Top = pnTotalAlmacen.Top + 1
            pnInfoRecibir.Top = pnRecibir.Top + 1
            pnInfoServir.Top = pnServir.Top + 1
            pnInfoPenFabricar.Top = pnPendFabricar.Top + 1
            pnInfoReservadoFab.Top = pnReservadoFab.Top + 1
            pnInfoVirtual.Top = pnVirtual.Top + 1

            pnInfoAlmacen.Left = pnTotalAlmacen.Left - pnInfoAlmacen.Width - 4
            pnInfoRecibir.Left = pnRecibir.Left - pnInfoRecibir.Width - 4
            pnInfoServir.Left = pnServir.Left - pnInfoServir.Width - 4
            pnInfoPenFabricar.Left = pnPendFabricar.Left - pnInfoPenFabricar.Width - 4
            pnInfoReservadoFab.Left = pnReservadoFab.Left - pnInfoReservadoFab.Width - 4
            pnInfoVirtual.Left = pnVirtual.Left - pnInfoVirtual.Width - 4
            '---------------------------------------------------------

            'Ajustar ancho de la grid según barra scroll
            If GridA.ScrollBarsVisible = ScrollBars.Both Or GridA.ScrollBarsVisible = ScrollBars.Vertical Then
                GridA.Width = GridA.Width + 19
            End If
            '======================================================================================================================
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Descuentos()

        Try
            CGridDt.Tabla = GridDt
            CGridDt.Flechas = svDt
            CGridDt.Boton = FocoGDt
            CGridDt.Forma = Me
            CGridDt.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridDt.LabelCont = BotoneraGDt
            CGridDt.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridDt.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridDt.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridDt)

            CGridDt.CtrlNumero = aNumGDt
            CGridDt.PrimerNum = 0

            Dim vNLineas As Integer = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - (BotoneraGDt.Height + aNumGDt(CGridDt.PrimerText).Height + GridDt.get_RowHeight(0))) / GridDt.get_RowHeight(1))
            CGridDt.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                        0           1      2    3
            CGridDt.Titulos = "Hasta Cantidad| %Dto. |Precio|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2
            CGridDt.NumCar = "080508"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0                                              1                  2
            CGridDt.Decimales = vDecimales.Unidades.ToString.PadLeft(2, "0") & "02" & vDecimales.Venta.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012
            CGridDt.Alinear = "111"
            CGridDt.AlinearCab = "222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    012
            CGridDt.TipoCampo = "NNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDt.NumCol = 4
            CGridDt.ColInvisible = 1

            CGridDt.Config_Grid()

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Escandallo()

        Try
            CGridE.Tabla = GridE
            CGridE.Flechas = svE
            CGridE.Boton = FocoGE
            CGridE.Forma = Me
            CGridE.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridE.LabelCont = BotoneraGE
            CGridE.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridE.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridE.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridE)

            CGridE.CtrlTexto = aAlfGE
            CGridE.CtrlNumero = aNumGE
            CGridE.PrimerText = 0
            CGridE.PrimerNum = 0

            'Dim vNLineas As Short = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - (BotoneraGE.Height + aAlfGE(CGridE.PrimerText).Height + GridE.get_RowHeight(0))) / GridE.get_RowHeight(1))
            Dim vNLineas As Short = Int((TabAlmacen.Height - TabAlmacen.ItemSize.Height - GridE.Top -SicoPanel1.Height  - (BotoneraGE.Height + aAlfGE(CGridE.PrimerText).Height + GridE.get_RowHeight(0))) / GridE.get_RowHeight(1))
            CGridE.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                      0          1         2       3     4    5    6    7
            CGridE.Titulos = "Referencia|Descripción|Cantidad|Costo|Venta|Id|Orden|SubTipo"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                                               0                        1 2 3 4
            CGridE.NumCar = vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "40101212"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                                             3                                             4                                       
            CGridE.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridE.Alinear = "00111"
            CGridE.AlinearCab = "22222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridE.TipoCampo = "AANNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridE.NumCol = 8
            CGridE.ColInvisible = 3

            CGridE.Config_Grid()

            aNum(8).Top = GridE.Top + GridE.Height + aNumGE(1).Height
            aNum(8).Width = aNumGE(1).Width : aNum(8).Left = aNumGE(1).Left
            aNum(9).Top = GridE.Top + GridE.Height + aNumGE(1).Height
            aNum(9).Width = aNumGE(2).Width : aNum(9).Left = aNumGE(2).Left
            aNum(15).Width = aNum(8).Width 'costo (Escandallo+adicionales)

            cmbOrdenEscandallo.SelectedIndex = 0

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_PlantillaCompras()

        Try
            CGridPC.Tabla = GridPC
            CGridPC.Flechas = svPC
            CGridPC.Boton = FocoGPC
            CGridPC.Forma = Me
            CGridPC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridPC.LabelCont = BotoneraGPC
            CGridPC.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridPC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridPC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridPC)

            CGridPC.CtrlTexto = aAlfGPC
            CGridPC.CtrlNumero = aNumGPC
            CGridPC.PrimerText = 0
            CGridPC.PrimerNum = 0

            Dim vNLineas As Integer = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - (BotoneraGPC.Height + aAlfGPC(CGridPC.PrimerText).Height + GridPC.get_RowHeight(0))) / GridPC.get_RowHeight(1))
            CGridPC.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                      0       1           2           3        4      5      6      7     8   9
            CGridPC.Titulos = "Proveedor|Nombre|Ref.Proveedor|Cód.Barras| %Dt1 | %Dt2 | %Dt3 | %Dt4 |Neto|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3 4 5 6 7 8
            CGridPC.NumCar = "0540" & vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "130505050512"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4 5 6 7                      8  
            CGridPC.Decimales = "0010000002020202" & vDecimales.Costo.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012345678
            CGridPC.Alinear = "200011111"
            CGridPC.AlinearCab = "222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    012345678
            CGridPC.TipoCampo = "AAAANNNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPC.NumCol = 10
            CGridPC.ColInvisible = 1

            CGridPC.Config_Grid()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_ProductosAdicionales()

        Try
            CGridPA.Tabla = GridPA
            CGridPA.Flechas = svPA
            CGridPA.Boton = FocoGPA
            CGridPA.Forma = Me
            CGridPA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridPA.LabelCont = BotoneraGPA
            CGridPA.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridPA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridPA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridPA)

            CGridPA.CtrlTexto = aAlfGPA
            CGridPA.CtrlNumero = aNumGAd
            CGridPA.PrimerText = 0
            CGridPA.PrimerNum = 0

            Dim vNLineas As Integer = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - (BotoneraGPA.Height + aAlfGPA(CGridPA.PrimerText).Height + GridPA.get_RowHeight(0))) / GridPA.get_RowHeight(1))
            CGridPA.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                      0          1           2      3
            CGridPA.Titulos = "Referencia|Descripcion|Cantidad|Costo"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3
            CGridPA.NumCar = "20500812"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1                        2                                      3
            CGridPA.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridPA.Alinear = "0011"
            CGridPA.AlinearCab = "0011"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridPA.TipoCampo = "AANN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPA.NumCol = 4
            CGridPA.ColInvisible = 0

            CGridPA.Config_Grid()

            aNum(16).Top = aNumGAd(1).Top + aNumGAd(1).Height
            aNum(16).Width = aNumGAd(1).Width : aNum(16).Left = aNumGAd(1).Left



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_ProductosOpcionales()

        Try
            CGridPO.Tabla = GridPO
            CGridPO.Flechas = svPO
            CGridPO.Boton = FocoGPO
            CGridPO.Forma = Me
            CGridPO.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridPO.LabelCont = BotoneraGPO
            CGridPO.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridPO.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridPO.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridPO)

            CGridPO.CtrlTexto = aAlfGPO
            CGridPO.CtrlNumero = aNumGOp
            CGridPO.PrimerText = 0
            CGridPO.PrimerNum = 0

            Dim vNLineas As Integer = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - (BotoneraGPO.Height + aAlfGPO(CGridPO.PrimerText).Height + GridPO.get_RowHeight(0))) / GridPO.get_RowHeight(1))
            CGridPO.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                      0          1          2
            CGridPO.Titulos = "Referencia|Descripcion|Cantidad"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2
            CGridPO.NumCar = "205008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1                   2
            CGridPO.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012
            CGridPO.Alinear = "001"
            CGridPO.AlinearCab = "222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    012
            CGridPO.TipoCampo = "AAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPO.NumCol = 3
            CGridPO.ColInvisible = 0

            CGridPO.Config_Grid()



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_StockLotes()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridTra)
            CGridTra.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridTra.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridTra.Tabla = GridTra
            CGridTra.Forma = Me

            Dim vNLineas As Integer = Int((TabAlmacen.Height - (TabAlmacen.ItemSize.Height * 2) - GridTra.Top - GridTra.get_RowHeight(0)) / GridTra.get_RowHeight(1))
            CGridTra.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            CGridTra.Titulos = "Lote|Fecha Lote|Caducidad|Stock Inicial|Stock Actual|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2 
            CGridTra.NumCar = "020010010010010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2                  3                                                 4                         
            CGridTra.Decimales = "000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01234
            CGridTra.Alinear = "00011"
            CGridTra.AlinearCab = "22222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01234
            CGridTra.TipoCampo = "AAANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridTra.NumCol = 6


            CGridTra.ColInvisible = 1

            CGridTra.Config_Grid()



            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            'GridTra.ExtendLastCol = False
            '-----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguracionGrid_Tarifas()

        Try


            '======================================================================================================================
            'CONFIGURAR GRID
            '======================================================================================================================
            GridT.KeyActionEnter = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcrossOut 'al pulsar 'Enter' en una celda pasa a la siguiente columna
            GridT.Rows = 1
            GridT.set_ColHidden(vCCodT, True) 'Ocultar columna 'Código Tarifa'

            '---- Tipo datos de columna ---------------------------------------------
            'GridT.set_ColDataType(vCPreT, GetType(Double)) 'Precio
            'GridT.set_ColDataType(vCDtoT, GetType(Double)) '%Dto
            '------------------------------------------------------------------------

            If vDecimales.Venta > 0 Then
                GridT.set_ColFormat(vCPreT, "#,##0." & StrDup(vDecimales.Venta, "0"))
            Else
                GridT.set_ColFormat(vCPreT, "#,##0")
            End If
            GridT.set_ColFormat(vCDtoT, "0.00")

            GridT.set_TextMatrix(0, vCCodT, "Codigo")
            GridT.set_ColHidden(vCCodT, True)
            GridT.set_TextMatrix(0, vCDesT, "Tarifa")
            Gridt.set_ColWidth(vCDesT, 200)
            GridT.set_TextMatrix(0, vCPreT, "Precio")
            Gridt.set_ColWidth(vCPreT, 150)
            GridT.set_TextMatrix(0, vCDtoT, "%Dto.")
            Gridt.set_ColWidth(vCDtoT, 80)

            'Ancho Grid
            GridT.Width = GridT.get_ColWidth(vCDesT) + GridT.get_ColWidth(vCPreT) + GridT.get_ColWidth(vCDtoT)

            '---- Alineación de columnas -----------------------------------------------            
            GridT.set_FixedAlignment(vCDesT, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignLeftCenter)
            GridT.set_FixedAlignment(vCPreT, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            GridT.set_FixedAlignment(vCDtoT, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            '---------------------------------------------------------------------------
            '======================================================================================================================

            '======================================================================================================================
            'CARGAR TARIFAS
            '======================================================================================================================
            If lsTablas(iTar).TotalRecords > 0 Then
                lsTablas(iTar).MoveFrist()
                Do Until lsTablas(iTar).Status = 9
                    GridT.AddItem(lsTablas(iTar).Fila("Codigo") & vbTab & lsTablas(iTar).Fila("Nombre"))
                    lsTablas(iTar).MoveNext()
                Loop
            End If
            '======================================================================================================================


            If GridT.Rows < 2 Then GridT.Rows = 2

            With NavTa
                .Grid = GridT
                .ColumnasNoTocar = "|01|"
                '               0124
                .TipoColumna = "AANN"
                .Longitud = "02351205"
                .Decimales = "0000" & vDecimales.Venta.ToString.PadLeft(2, "0") & "02"
                '.FocoAnterior = aNum(11)
                '.FocoSiguiente = aChk(3)
                .BackColorCabecera = Color.FromArgb(255, 255, 192)
                .BackColorNoTocar = Color.FromArgb(255, 255, 192)
                .ForeColorNoTocar = Color.Blue
            End With



            '======================================================================================================================
            'CONFIGURAR PROPIEDADES SEGUN LINEAS CARGADAS
            '======================================================================================================================
            GridT.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpForeColor, 1, vCDesT, GridT.Rows - 1, vCDesT) = Color.Blue 'Color columnas stock actual
            GridT.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpFontBold, 0, 0, 0, GridT.Cols - 1) = True 'Poner Negrita a cabeceras

            'Ajustar ancho de la grid según barra scroll
            If GridT.ScrollBarsVisible = ScrollBars.Both Or GridT.ScrollBarsVisible = ScrollBars.Vertical Then
                GridT.Width = GridT.Width + 17
            End If
            '======================================================================================================================

            If lsTablas(iTar).TotalRecords = 0 Then GridT.Visible = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If fnCamposObligatoriosOK(Me) = False Then Exit Sub

            '==================================================================================
            'COMPROBAR DEMO
            '==================================================================================
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iArt).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '==================================================================================



            Try

                '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
                If IsNumeric(aAlf(0).Tag) Then
                    If lsTablas(iArt).GetEqual("Referencia='" & aAlf(0).Text & "'") = True Then
                        aAlf(0).Tag = lsTablas(iArt).Fila("Id").ToString
                    End If
                End If
                '-------------------------------------------------------------------------------------------------

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString, "[Referencia=" & aAlf(0).Text & "][Tag=" & aAlf(0).Tag & "][Linea=2727]")
            End Try



            Try

                If IsNumeric(aAlf(0).Tag) = False Then
                    If aChk(0).Checked = True Then
                        If lsTablas(iArt).GetEqual("referencia='" & aAlf(0).Text & "'") = True Then
                            MsgBox("Esta referencia ya existe.", vbExclamation)
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
                    lsTablas(iArt).AddNew()
                Else
                    lsTablas(iArt).GetDirect(SDbl(aAlf(0).Tag))
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString, "[Referencia=" & aAlf(0).Text & "][Tag=" & aAlf(0).Tag & "][Linea=2741]")
            End Try

            lsTablas(iArt).Fila("Referencia") = aAlf(0).Text.Trim
            lsTablas(iArt).Fila("Descripcion") = aAlf(1).Texto.Replace("'", Chr(34))
            lsTablas(iArt).Fila("Tipo") = arrTiposArticulos(cmbTipo.SelectedIndex).Codigo
            lsTablas(iArt).Fila("SubTipo") = arrSubTipoArticulos(cmbSubTipo.SelectedIndex).Codigo
            lsTablas(iArt).Fila("Familia") = aAlf(2).Text
            lsTablas(iArt).Fila("Proveedor") = aAlf(3).Text
            lsTablas(iArt).Fila("RefProveedor") = aAlf(4).Text
            lsTablas(iArt).Fila("CodBarras") = aAlf(5).Text
            lsTablas(iArt).Fila("Embalaje") = aAlf(9).Text
            lsTablas(iArt).Fila("Ubicacion") = aAlf(6).Text
            lsTablas(iArt).Fila("IVA") = IIf(aAlf(7).Text = "", "1", aAlf(7).Text)
            lsTablas(iArt).Fila("Reciclaje") = aAlf(8).Text
            lsTablas(iArt).Fila("Acumula") = aAlf(10).Text
            lsTablas(iArt).Fila("Arti_Mini_Clientes") = aAlf(11).Text
            lsTablas(iArt).Fila("Descri_Larga") = Textolargo.Text
            lsTablas(iArt).Fila("Obsoleto") = fnGrabarCheck(aChk(1).Checked)
            lsTablas(iArt).Fila("ModDescripcion") = fnGrabarCheck(aChk(2).Checked)
            lsTablas(iArt).Fila("FechaModificado") = fnValidaFecha(Now.Date, SentidoFecha.F_Grabar)
            lsTablas(iArt).Fila("TotalCompras") = aNum(5).Value
            lsTablas(iArt).Fila("TotalVentas") = aNum(6).Value
            lsTablas(iArt).Fila("Trazabilidad") = fnGrabarCheck(aChk(3).Checked)
            lsTablas(iArt).Fila("UltimoCosto") = aNum(0).Value
            lsTablas(iArt).Fila("PMCostoIni") = aNum(3).Value
            lsTablas(iArt).Fila("PMCosto") = aNum(1).Value
            lsTablas(iArt).Fila("PrecioVenta") = aNum(2).Value
            lsTablas(iArt).Fila("PorcenAplicado") = aNum(4).Value
            lsTablas(iArt).Fila("Costo_Volumen") = aNum(7).Value
            lsTablas(iArt).Fila("Minimo") = aNum(10).Value
            lsTablas(iArt).Fila("Maximo") = aNum(11).Value
            lsTablas(iArt).Fila("ModPVPCompras") = fnGrabarCheck(aChk(5).Checked)
            lsTablas(iArt).Fila("BenefSobreVenta") = fnGrabarCheck(aChk(6).Checked)
            lsTablas(iArt).Fila("ActualizaAlmacen") = fnGrabarCheck(aChk(4).Checked)
            lsTablas(iArt).Fila("Escandallo") = IIf(svE.Maximum > 1, True, False)
            lsTablas(iArt).Fila("Unidad_Medida") = Umedida.Text
            lsTablas(iArt).Fila("Unidades_Caja") = aNum(12).Value
            lsTablas(iArt).Fila("PesoArticulo") = aNum(13).Value
            lsTablas(iArt).Fila("PesoEmbalaje") = aNum(14).Value
            lsTablas(iArt).Fila("Vatios") = aAlf(12).Text
            lsTablas(iArt).Fila("Voltaje") = aAlf(13).Text
            lsTablas(iArt).Fila("SaltarLlenado") = aChk(7).Checked
            lsTablas(iArt).Fila("ExentoExpedicion") = aChk(8).Checked
            lsTablas(iArt).Fila("TextoEti_Adicionales") = AlfPA.Text
            lsTablas(iArt).Fila("TextoEti_Opcionales") = AlfPO.Text

            If IsNumeric(aAlf(0).Tag) = False Then
                lsTablas(iArt).Fila("FechaUltCompra") = 0
                lsTablas(iArt).Fila("FechaUltVenta") = 0
                vPosition = lsTablas(iArt).Insert(True)
            Else
                lsTablas(iArt).Update()
            End If

            If lsTablas(iArt).Status <> 0 Then
                sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else

                ' Meto el iD para el codigo de Barras
                'If aAlf(0).Tag = "NO" Then
                'lsTablas(iArt).GetEqual("Id='" & vPosition & "'")
                'If lsTablas(iArt).Status = 0 Then
                '    lsTablas(iArt).Fila("Cbarras_Etiquetas") = CBarras(vPosition)
                '    lsTablas(iArt).Update()
                '    If lsTablas(iArt).Status <> 0 Then
                '        sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                '        aAlf(0).Focus()
                '    End If
                'End If
                'End If

                sbGrabarTarifas()

                sbActualizarCostosEscandallo(aAlf(0).Text, aNum(0).Value, aNum(2).Value) 'D2-164

                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iArt).Tabla & " grabado.", vCodOper, "[Referencia=" & aAlf(0).Text & "]")
            End If

            If vClavePasa <> "" Then
                Me.Close()
                Exit Sub
            End If

            ' -- Archivo Documental. ------------------------
            '(Se genera Pdf de la Ficha y se graba en el archivo documental)
            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                vArchDocu.CrearPDF(aAlf(0).Text, vArchDocu.eTipoCarpeta.Articulos)
                vArchDocu.GrabarArchivoDocumental(aAlf(0).Text & ".pdf", vArchDocu.eTipoCarpeta.Articulos)
            End If
            ' -----------------------------------------------

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Referencia=" & aAlf(0).Text & "][Tag=" & aAlf(0).Tag & "]")
        End Try

    End Sub

    Private Sub sbGrabarTarifas()
        Dim vSQLCommand As New SqlClient.SqlCommand("", sqlConexion)

        Try
            For i As Integer = 1 To GridT.Rows - 1
                If GridT.get_TextMatrix(i, vCCodT).ToString = "" Then Exit For

                vSQLCommand.CommandText = "UPDATE " & lsTablas(iPre).Tabla_Parseada & _
                          " SET Precio=" & Replace(SDbl(GridT.get_TextMatrix(i, vCPreT)), ",", ".") & ", Dto=" & Replace(SDbl(GridT.get_TextMatrix(i, vCDtoT)), ",", ".") & _
                          " WHERE Referencia='" & aAlf(0).Text & "' AND Tarifa='" & GridT.get_TextMatrix(i, vCCodT) & "'"

                If vSQLCommand.ExecuteNonQuery = 0 Then 'Si no existe el registro se crea
                    vSQLCommand.CommandText = "INSERT INTO " & lsTablas(iPre).Tabla_Parseada & " (Tarifa," & _
                                                                                                " Referencia," & _
                                                                                                " Precio," & _
                                                                                                " Dto) " & _
                                               "VALUES('" & GridT.get_TextMatrix(i, vCCodT) & "'," & _
                                                        "'" & aAlf(0).Text & "'," & _
                                                        "'" & Replace(SDbl(GridT.get_TextMatrix(i, vCPreT)), ",", ".") & "'," & _
                                                        "'" & Replace(SDbl(GridT.get_TextMatrix(i, vCDtoT)), ",", ".") & "')"
                    If vSQLCommand.ExecuteNonQuery() = 0 Then
                        MsgBox("Error al grabar tarifa '" & GridT.get_TextMatrix(i, vCDesT) & "'", MsgBoxStyle.Critical)
                    End If
                End If
            Next
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vSQLCommand.Dispose()

    End Sub

    Private Sub sbLeer()

        Try
            If fnControlBloqueos(iArt, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iArt).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iArt).Fila("Referencia").ToString
            aAlf(1).Text = lsTablas(iArt).Fila("Descripcion").ToString
            cmbTipo.SelectedIndex = fnIndexTipoArticulo(lsTablas(iArt).Fila("Tipo"))
            cmbSubTipo.SelectedIndex = fnIndexSubTipoArticulo(lsTablas(iArt).Fila("SubTipo"))
            aAlf(2).Text = lsTablas(iArt).Fila("Familia").ToString
            pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(2).Text & "'")
            aAlf(3).Text = lsTablas(iArt).Fila("Proveedor").ToString
            pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(3).Text & "'")
            aAlf(4).Text = lsTablas(iArt).Fila("RefProveedor").ToString
            aAlf(5).Text = lsTablas(iArt).Fila("CodBarras").ToString
            aAlf(9).Text = lsTablas(iArt).Fila("Embalaje").ToString
            aAlf(6).Text = lsTablas(iArt).Fila("Ubicacion").ToString
            aAlf(7).Text = lsTablas(iArt).Fila("IVA").ToString
            pnDesIVA.Text = lsTablas(iIVA).Leer_Registro_Libre(lsTablas(iIVA).Tabla, "IVA", "Codigo='" & aAlf(7).Text & "'")
            If lsTablas(iIVA).Status = 0 Then
                pnDesIVA.Text = pnDesIVA.Text & " + " & lsTablas(iIVA).Fila("Rec")
            End If
            aAlf(8).Text = lsTablas(iArt).Fila("Reciclaje").ToString
            pnDesResiduos.Text = lsTablas(iRes).Leer_Registro_Libre(lsTablas(iRes).Tabla, "Descripcion", "Codigo='" & aAlf(8).Text & "'")
            aAlf(10).Text = lsTablas(iArt).Fila("Acumula").ToString
            PndesAcumula.Text = lsTablas(iRes).Leer_Registro_Libre(lsTablas(iRes).Tabla, "Descripcion", "Codigo='" & aAlf(10).Text & "'")
            aAlf(11).Text = lsTablas(iArt).Fila("Arti_Mini_Clientes").ToString
            Textolargo.Text = lsTablas(iArt).Fila("Descri_Larga").ToString
            aChk(1).Checked = fnLeerCheck(lsTablas(iArt).Fila("Obsoleto").ToString)
            aChk(2).Checked = fnLeerCheck(lsTablas(iArt).Fila("ModDescripcion").ToString)
            pnFechaCompra.Text = fnValidaFecha(lsTablas(iArt).Fila("FechaUltCompra"), SentidoFecha.F_Leer).ToString
            pnFechaVenta.Text = fnValidaFecha(lsTablas(iArt).Fila("FechaUltVenta"), SentidoFecha.F_Leer).ToString
            pnFechaMod.Text = fnValidaFecha(lsTablas(iArt).Fila("FechaModificado"), SentidoFecha.F_Leer).ToString
            aNum(5).Value = lsTablas(iArt).Fila("TotalCompras")
            aNum(6).Value = lsTablas(iArt).Fila("TotalVentas")
            aChk(3).Checked = fnLeerCheck(lsTablas(iArt).Fila("Trazabilidad").ToString)
            aNum(0).Value = lsTablas(iArt).Fila("UltimoCosto")
            aNum(3).Value = lsTablas(iArt).Fila("PMCostoIni")
            aNum(1).Value = lsTablas(iArt).Fila("PMCosto")
            aNum(2).Value = lsTablas(iArt).Fila("PrecioVenta")
            aNum(4).Value = lsTablas(iArt).Fila("PorcenAplicado")
            aNum(7).Value = lsTablas(iArt).Fila("Costo_Volumen")
            aNum(10).Value = lsTablas(iArt).Fila("Minimo")
            aNum(11).Value = lsTablas(iArt).Fila("Maximo")
            aChk(5).Checked = fnLeerCheck(lsTablas(iArt).Fila("ModPVPCompras").ToString)
            aChk(6).Checked = fnLeerCheck(lsTablas(iArt).Fila("BenefSobreVenta").ToString)
            aChk(4).Checked = fnLeerCheck(lsTablas(iArt).Fila("ActualizaAlmacen").ToString)
            Umedida.Text = lsTablas(iArt).Fila("Unidad_Medida")
            aNum(12).Value = lsTablas(iArt).Fila("Unidades_Caja")
            aNum(13).Value = lsTablas(iArt).Fila("PesoArticulo")
            aNum(14).Value = lsTablas(iArt).Fila("PesoEmbalaje")
            aAlf(12).Text = lsTablas(iArt).Fila("Vatios")
            aAlf(13).Text = lsTablas(iArt).Fila("Voltaje")
            aChk(7).Checked = lsTablas(iArt).Fila("SaltarLlenado")
            aChk(8).Checked = lsTablas(iArt).Fila("ExentoExpedicion")
            AlfPA.Text = lsTablas(iArt).Fila("TextoEti_Adicionales")
            AlfPO.Text = lsTablas(iArt).Fila("TextoEti_Opcionales")

            '---- Notas ---------------------------------------------------
            aBtn(0).Tag = lsTablas(iArt).Fila("Notas").ToString.Trim
            aBtn(0).Enabled = True
            If aBtn(0).Tag <> "" Then
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            aBtn(0).Refresh()
            '--------------------------------------------------------------

            'sbLeerStockAlmacenes() 'se carga con boton (para no relentizar la visualización de los datos)            
            'sbLeerTotalComprasVentas()'se carga con boton (para no relentizar la visualización de los datos)            

            sbLimpiarStock() 'limpiar datos de stock
            sbLeerTarifas()
            sbLeerPlantillaCompras()
            sbLeerDescuentos()

            '---- controlar los tipos de productos SIN ESCANDALLO -------------------
            If lsTablas(iArt).Fila("tipo") = strTiposProductosConstantes.cProductoComercial Or lsTablas(iArt).Fila("tipo") = strTiposProductosConstantes.cMateriaPrima Then
                tbEscandallo.Parent = Nothing
            Else
                tbEscandallo.Parent = TabAlmacen

                sbLeerEscandalloModelos() 'leer los modelos de escandallos

                '---- Leer las fechas de modelo de escandallo ------
                Dim vMod As String = ""
                If lstModelos.Items.Count > 0 Then
                    vMod = lstModelos.Items(0).ToString
                End If
                sbLeerEscandalloFechas(vMod)
                '----------------------------------------------------
            End If
            '-----------------------------------------------------------------------

            '---- controlar los tipos de productos con PRODUCTOS ADICIONALES y PRODUCTOS OPCIONALES -------------------
            If lsTablas(iArt).Fila("tipo") = strTiposProductosConstantes.cProductoTerminado Then
                sbLeerProductosAdicionales()
                sbLeerProductosOpcionales()
                tbAdicionales.Parent = TabAlmacen
                tbOpcionales.Parent = TabAlmacen
            Else
                tbAdicionales.Parent = Nothing
                tbOpcionales.Parent = Nothing
            End If
            '--------------------------------------------------------------------

            '---- Trazabilidad -------------------------------------------------
            'If aChk(3).Checked = True Then sbLeerStockLotes()
            If aChk(3).Checked = True Then
                sbLeerStockLotes()
                tbTrazabilidad.Parent = TabAlmacen
            Else
                tbTrazabilidad.Parent = Nothing
            End If
            '--------------------------------------------------------------------

            '---- si tiene escandallo se oculta el ultimo costo, porque puede tener varios modelos de escandallo, por lo tanto diferentes costos -----
            If IsNothing(tbEscandallo.Parent) = False Then
                Label11.Visible = False
                aNum(0).Visible = False
            Else
                Label11.Visible = True
                aNum(0).Visible = True
            End If
            '----------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDescuentos()
        Dim vLineaGrid As Short = 0
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iDtCan).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iDtCan).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' ORDER BY HastaCantidad")

        ReDim Gridarray(0 To GridDt.Cols - 1)
        CGridDt.Borra_Grid()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCHCanDt) = vSQL("HastaCantidad")
                    Gridarray(vCDt) = vSQL("Dto")
                    Gridarray(vCPreDt) = vSQL("Precio")
                    Gridarray(vCIdDt) = vSQL("Id")

                    CGridDt.CargaLineas(Gridarray, vLineaGrid)
                Loop
                vSQL.Close()
            End If

            GridDt.Row = CGridDt.NumLineasCargadas + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbLeerEscandalloFechas(pModelo As String)
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LAS DIFERENTES FECHAS DE ESCANDALLOS
        '========================================================================
        lstEscandallo.Items.Clear()

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = "SELECT fecha FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Modelo='" & pModelo & "' and Referencia='" & aAlf(0).Text & "' group by fecha order by fecha desc"
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    lstEscandallo.Items.Add(fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))
        '========================================================================



        '========================================================================
        'LEER EL ESCANDALLO DE FECHA MAS RECIENTE
        '========================================================================
        If lstEscandallo.Items.Count > 0 Then
            lstEscandallo.SelectedIndex = 0
            'Try
            '    sbLeerEscandallo(lstEscandallo.Items(0))
            'Catch ex As Exception
            '    sbOnERROR(Name, ex.Message, ex.ToString)
            'End Try
        End If
        '========================================================================

    End Sub

    Private Sub sbLeerEscandalloModelos()
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LOS DIFERENTES MODELOS DE ESCANDALLOS
        '========================================================================
        lstModelos.Items.Clear()

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = fnSQLModelosEscandallo(aAlf(0).Text)
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    lstModelos.Items.Add(lsTablas(iAux1).Lector("modelo"))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))
        '========================================================================



        '========================================================================
        'LEER EL ESCANDALLO DE FECHA MAS RECIENTE
        '========================================================================
        If lstModelos.Items.Count > 0 Then
            lstModelos.SelectedIndex = 0
        End If
        '========================================================================

    End Sub

    Private Sub sbLeerEscandallo(pModelo As String, pFecha As String)
        Dim vRow As Data.DataRow
        Dim vLineaGrid As Short = 0
        Dim vOrden As String = ""

        ReDim Gridarray(0 To GridE.Cols - 1)
        CGridE.RefrescarScroll = False
        CGridE.Borra_Grid()

        Select Case cmbOrdenEscandallo.SelectedIndex
            Case 0 'orden de grabación
                vOrden = "Orden"

            Case 1 'Referencia
                vOrden = "RefEscandallo"

            Case 2 'Descripción
                vOrden = "Descripcion"

            Case 3 'costo
                vOrden = "Costo"
        End Select

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        'Dim vSQL As String = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' AND FECHA=" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & " ORDER BY Orden" '#borrar# - 05-02-2020
        Dim vSQL As String = fnSQLEscandalloReferencia(pModelo, aAlf(0).Text, pFecha, vOrden)

        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCRefE) = lsTablas(iAux1).Lector("RefEscandallo")
                    vRow = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "Referencia='" & lsTablas(iAux1).Lector("RefEscandallo") & "'")
                    If IsNothing(vRow) = False Then
                        Gridarray(vCDesE) = lsTablas(iAux1).Lector("Descripcion")
                        Gridarray(vCSubT) = vRow("SubTipo")

                        'If lstEscandallo.SelectedIndex = 0 Then
                        '    '---- Leer el costo de la ficha del articulo ----------------------- 'D1-160
                        '    Gridarray(vCCosE) = fnCalculoDecimales(vRow("UltimoCosto") * lsTablas(iAux1).Lector("cantidad"), vDecimales.Costo)
                        '    Gridarray(vCVenE) = vRow("PrecioVenta")
                        '    '-------------------------------------------------------------------
                        'Else
                        '    Gridarray(vCCosE) = lsTablas(iAux1).Lector("Costo")
                        '    Gridarray(vCVenE) = lsTablas(iAux1).Lector("Venta")
                        'End If
                    End If

                    Gridarray(vCUniE) = lsTablas(iAux1).Lector("cantidad")
                    Gridarray(vCCosE) = lsTablas(iAux1).Lector("Costo")
                    Gridarray(vCVenE) = lsTablas(iAux1).Lector("Venta")
                    Gridarray(vCIdE) = lsTablas(iAux1).Lector("Id")
                    Gridarray(vOrdE) = lsTablas(iAux1).Lector("Orden")

                    CGridE.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGridE.RefrescarScroll = True

                GridE.Row = CGridE.NumLineasCargadas + 1
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vRow = Nothing
        lsTablas(iAux1).Lector_Cerrar()

        Suma_Excandallo()

        fnCierraTablaAux(lsTablas(iAux1))

    End Sub

    Private Sub sbLeerPlantillaCompras()
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, iPCom, Me.Name)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' ORDER BY Id")

        ReDim Gridarray(0 To GridPC.Cols - 1)
        CGridPC.RefrescarScroll = False
        CGridPC.Borra_Grid()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCCodPC) = vSQL("Proveedor")
                    Gridarray(vCNomPC) = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & vSQL("Proveedor") & "'")
                    Gridarray(vCRefProPC) = vSQL("RefProveedor")
                    Gridarray(vCEANPC) = vSQL("CodBarras")
                    Gridarray(vCDto1PC) = vSQL("Dto1")
                    Gridarray(vCDto2PC) = vSQL("Dto2")
                    Gridarray(vCDto3PC) = vSQL("Dto3")
                    Gridarray(vCDto4PC) = vSQL("Dto4")
                    Gridarray(vCNetoPC) = vSQL("Neto")
                    Gridarray(vCIdPC) = vSQL("Id")
                    CGridPC.CargaLineas(Gridarray, vLineaGrid)

                Loop

                vSQL.Close()
                vSQL = Nothing

                CGridPC.RefrescarScroll = True

                GridPC.Row = vLineaGrid + 1

            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerProductosAdicionales()
        Dim vLineaGrid As Short = 0
        'Dim vSQL As String = "SELECT * FROM " & lsTablas(iPAd).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' ORDER BY Id" '#borrar# - 05-02-2020
        Dim vSQL As String = fnSQLAdicionalesReferencia(aAlf(0).Text)

        fnAbreTablaAux(iAux1, iPAd, Me.Name)

        ReDim Gridarray(0 To GridPA.Cols - 1)
        CGridPA.RefrescarScroll = False
        CGridPA.Borra_Grid()

        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCRefAd) = lsTablas(iAux1).Lector("RefAdicional")
                    Gridarray(vCDesAD) = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & lsTablas(iAux1).Lector("RefAdicional") & "'")
                    Gridarray(vCCanAD) = lsTablas(iAux1).Lector("cantidad")
                    Gridarray(vCCtoAD) = lsTablas(iAux1).Lector("costo")
                    CGridPA.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGridPA.RefrescarScroll = True
                GridPA.Row = vLineaGrid + 1
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        Suma_CostoAdicionales()

    End Sub

    Private Sub sbLeerProductosOpcionales()
        Dim vLineaGrid As Short = 0
        'Dim vSQL As String = "SELECT * FROM " & lsTablas(iPOp).Tabla_Parseada & " WHERE Referencia='" & aAlf(0).Text & "' ORDER BY Id" '#borrar# - 05-02-2020
        Dim vSQL As String = fnSQLOpcionalesReferencia(aAlf(0).Text)

        fnAbreTablaAux(iAux1, iPOp, Me.Name)

        ReDim Gridarray(0 To GridPO.Cols - 1)
        CGridPO.RefrescarScroll = False
        CGridPO.Borra_Grid()

        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCRefOp) = lsTablas(iAux1).Lector("RefOpcional")
                    Gridarray(vCDesOp) = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & lsTablas(iAux1).Lector("RefOpcional") & "'")
                    Gridarray(vCCanOp) = lsTablas(iAux1).Lector("cantidad")
                    CGridPO.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGridPO.RefrescarScroll = True
                GridPO.Row = vLineaGrid + 1
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

    Private Sub sbLeerStockAlmacenes()

        Try
            sbLimpiarStock()

            Dim vArr() As Double = fnDameStockArray(aAlf(0).Text)
            If vArr.Count = 1 Then Exit Sub

            For i = 1 To GridA.Rows - 1
                If GridA.get_TextMatrix(i, vCCodAl) = "" Then Exit For
                If GridA.get_TextMatrix(i, vCCodAl).Substring(2) = "S" Then
                    GridA.set_TextMatrix(i, vCIU, Format(fnDameStockInicial(aAlf(0).Text, GridA.get_TextMatrix(i, vCCodAl).Substring(0, 2)), vDecimales.MascaraUnidades))
                    GridA.set_TextMatrix(i, vCAU, Format(vArr(GridA.get_TextMatrix(i, vCCodAl).Substring(0, 2)), vDecimales.MascaraUnidades))
                    pnTotalAlmacen.Text = SDbl(pnTotalAlmacen.Text) + GridA.get_ValueMatrix(i, vCAU)
                    If GridA.get_ValueMatrix(i, vCIU) = 0 Then GridA.set_TextMatrix(i, vCIU, "")
                    If GridA.get_ValueMatrix(i, vCAU) = 0 Then GridA.set_TextMatrix(i, vCAU, "")
                End If
            Next

            pnTotalAlmacen.Text = IIf(SDbl(pnTotalAlmacen.Text) = 0, "", Format(SDbl(pnTotalAlmacen.Text), vDecimales.MascaraUnidades))
            pnRecibir.Text = Format(fnPendienteRecibir(aAlf(0).Text), vDecimales.MascaraUnidades) 'stock pendiente de recibir
            pnRecibir.Text = IIf(SDbl(pnRecibir.Text) = 0, "", pnRecibir.Text)
            pnServir.Text = Format(fnPendienteServir(aAlf(0).Text), vDecimales.MascaraUnidades) 'stock pendiente de servir
            pnServir.Text = IIf(SDbl(pnServir.Text) = 0, "", pnServir.Text)
            pnPendFabricar.Text = Format(fnPendienteFabricar(aAlf(0).Text), vDecimales.MascaraUnidades) 'stock pendiente de fabricar (Pedidos enviados a fabricacion sin orden generada 'Estado=3' + Ordenes fabricacion pendientes estados: P, L, E)
            pnPendFabricar.Text = IIf(SDbl(pnPendFabricar.Text) = 0, "", pnPendFabricar.Text)
            pnReservadoFab.Text = Format(fnReservadoFabricacion(aAlf(0).Text), vDecimales.MascaraUnidades) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E)
            pnReservadoFab.Text = IIf(SDbl(pnReservadoFab.Text) = 0, "", pnReservadoFab.Text)
            pnVirtual.Text = Format(SDbl(pnTotalAlmacen.Text) + SDbl(pnRecibir.Text) - SDbl(pnServir.Text) + SDbl(pnPendFabricar.Text) - SDbl(pnReservadoFab.Text), vDecimales.MascaraUnidades)
            pnVirtual.Text = IIf(SDbl(pnVirtual.Text) = 0, "", pnVirtual.Text)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerStockLotes()
        Dim vLineaGrid As Integer = 0
        Dim vCantidadLote As Double = 0
        Dim vSQLStockActualLote As String = fnBuscaStockLotes("a.referencia", "a.lote")

        fnAbreTablaAux(iAux1, iLot, Me.Name) 'Auxiliar para leer Stock Lotes

        vSQL1 = "select " & vSQLStockActualLote & " as StockActual, * FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE Referencia='" & aAlf(0).Text & "' and " & vSQLStockActualLote & "<>0 ORDER BY Lote"

        CGridTra.Borra_Grid()
        GridTra.ScrollBars = ScrollBars.None
        GridTra.EndUpdate()
        GridTra.Rows = 100000
        GridTra.BeginUpdate()

        lsTablas(iAux1).Lector_Cargar(vSQL1)

        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vCantidadLote = lsTablas(iAux1).Lector("StockActual")
                    vLineaGrid = vLineaGrid + 1
                    GridTra(vLineaGrid, vCLotTr) = lsTablas(iAux1).Lector("Lote")
                    GridTra(vLineaGrid, vCCreTr) = IIf(lsTablas(iAux1).Lector("FechaLote") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("FechaLote"), SentidoFecha.F_Leer))
                    GridTra(vLineaGrid, vCCadTr) = IIf(lsTablas(iAux1).Lector("FechaCad") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("FechaCad"), SentidoFecha.F_Leer))

                    Dim vStockinicial As Double = SDbl(lsTablas(iStLot).Leer_Registro_Libre(lsTablas(iStLot).Tabla, "StockInicial", "Referencia='" & lsTablas(iAux1).Lector("Referencia") & "' AND Lote='" & lsTablas(iAux1).Lector("Lote") & "'"))

                    GridTra(vLineaGrid, vCSITr) = IIf(vStockinicial = 0, "", Format(vStockinicial, vDecimales.MascaraUnidades))
                    GridTra(vLineaGrid, vCSATr) = vCantidadLote
                    GridTra(vLineaGrid, vCIdTr) = lsTablas(iAux1).Lector("Id")

                Loop

                lsTablas(iAux1).Lector_Cerrar()

                GridTra.EndUpdate()

                GridTra.Rows = vLineaGrid + 1

                If GridTra.Rows > CGridTra.NumLineas Then GridTra.ScrollBars = ScrollBars.Vertical
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerTarifas()

        Try
            'Limpiar Grid de Tarifas
            GridT.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpText, 1, vCPreT, GridT.Rows - 1, GridT.Cols - 1) = ""

            For i = 1 To GridT.Rows - 1
                If GridT.get_TextMatrix(i, vCCodT) = "" Then Exit For
                vReg = lsTablas(iPre).LeerRegistro_GetRow(lsTablas(iPre).Tabla, "Referencia='" & aAlf(0).Text & "' AND Tarifa='" & GridT.get_TextMatrix(i, vCCodT) & "'")
                If IsNothing(vReg) = False Then
                    GridT.set_TextMatrix(i, vCPreT, IIf(vReg("Precio") = 0, "", vReg("Precio")))
                    GridT.set_TextMatrix(i, vCDtoT, IIf(vReg("Dto") = 0, "", vReg("Dto")))
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarStock()

        '---- Limpiar Grid de Stock --------------------
        GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpText, 1, vCIU, SDbl(GridA.Tag), GridA.Cols - 1) = ""
        pnTotalAlmacen.Text = ""
        pnRecibir.Text = ""
        pnServir.Text = ""
        pnPendFabricar.Text = ""

        pnReservadoFab.Text = ""
        pnVirtual.Text = ""
        '-----------------------------------------------

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iArt).DesBloquearRegistro()

            vControlObligatorios = False

            TabPrecios.SelectTab(0)
            TabAlmacen.SelectTab(0)

            vControlObligatorios = True

            If aChk(0).Checked = False Then
                Limpia_Campos_Arrays(bPrimero) 'sicoform        
                Textolargo.Text = ""
            End If

            For i As Integer = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            For i As Integer = 0 To aNumGE.Count - 1
                aNumGE(i).Text = ""
            Next

            For i As Integer = 0 To aNumGPC.Count - 1
                aNumGPC(i).Text = ""
            Next

            For i As Integer = 0 To aNumGDt.Count - 1
                aNumGDt(i).Text = ""
            Next

            ' Eduardo 23/09/2021
            AlfPA.Text = ""
            AlfPO.Text = ""
            '*****

            pnDesFamilia.Text = ""
            pnDesProveedor.Text = ""
            pnDesResiduos.Text = ""
            pnFechaCompra.Text = ""
            pnFechaVenta.Text = ""
            pnFechaMod.Text = ""
            pnDesIVA.Text = ""
            PndesAcumula.Text = ""
            Umedida.SelectedIndex = 0
            pnDesLarga.Left = pnDesLarga.Width * -1
            cmbTipo.SelectedIndex = 0
            cmbSubTipo.SelectedIndex = fnIndexSubTipoArticulo(strSubTiposProductosConstantes.cOtros)

            '---- Limpiar Grids --------------------------
            sbLimpiarStock()
            GridT.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpText, 1, vCPreT, GridT.Rows - 1, GridT.Cols - 1) = ""
            CGridE.Borra_Grid()
            CGridPC.Borra_Grid()
            CGridDt.Borra_Grid()
            CGridDoc.Borra_Grid()
            CGridTra.Borra_Grid()
            CGridPA.Borra_Grid()
            CGridPO.Borra_Grid()
            '---------------------------------------------

            lstEscandallo.Items.Clear()
            lstModelos.Items.Clear()

            aBtn(0).Enabled = False 'Notas
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aBtn(0).Tag = ""

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iArt).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iArt).MoveFrist()

            If lsTablas(iArt).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(iArt).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iArt).MoveFrist()
            Else
                lsTablas(iArt).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iArt).MoveNext()
            End If

            If lsTablas(iArt).Status <> 0 And lsTablas(iArt).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iArt), Name,, , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(iArt).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iArt).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iArt).MoveLast()

            If lsTablas(iArt).Status <> 0 And lsTablas(iArt).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iArt), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF3.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Art_LisConfigF3, False)
        peF3.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 11, False)
        peF5.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Art_BusquedaSelecF5, False)
        peF5.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 12, False)
        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

#Region "Calculo Codigo de Barras"

    Function CBarras(ByVal Codigo As String) As String
        Dim Numero As Integer

        Dim CodigoInicial As String = Codigo

        Codigo = fnLeft(Codigo & "000000000000", 12)

        'Variable para la segunda directiva, la suma de los valores
        'de los productos obtenidos

        Dim Suma As Integer

        'Variable para el bucle

        Dim i As Integer
        Suma = 0

        'Iniciamos en el final del número por ello
        'len que nos indica el largo del texto
        'y con val convertimos al tipo integer, también
        'podriamos utilizar CInt

        For i = 1 To Val(Len(Codigo))
            'Uno a uno vamos extrayendo y convirtiendo cada número
            'Mid extrae y CInt convierte
            Numero = CInt(Mid(Codigo, i, 1))
            'Si no finaliza en cero el resto es impar
            If i Mod 2 = 0 Then
                'Se van sumando, en este caso muliplicando el número por tres
                Suma = Suma + Numero * 3
                'Si es par
            Else
                'Se suma directamente el número, pues es obvio el resultado
                'de multiplicar por uno
                Suma = Suma + Numero
            End If
        Next i

        'Variable para contener el código de control.

        Dim CodigoControl As Integer

        'Se aplica aquí la tercer directiva.
        'Como lo hacemos reduciendo...
        'Ejemplo si dividimos el total obtenido por 10 y nos quedamos con el resto
        ' y a 10 le restamos ese resto, obtendriamos el número del
        'código de control

        Dim resto_de_la_suma_dividido_10 As Integer

        resto_de_la_suma_dividido_10 = Suma Mod 10

        'Obtenemos el código de control restando a 10 el resto anterior
        CodigoControl = 10 - resto_de_la_suma_dividido_10

        'Informamos el resultado al operador
        CBarras = fnLeft(CodigoControl, 1) & fnRight("000000000000" & CodigoInicial, 12)

    End Function


    Private Sub sbLeerTotalComprasVentas()
        Dim vSQLTotalCompras As String = fnSQLStockCompras("") & " as TotalCompras"
        Dim vSQLTotalVentas As String = fnSQLStockVentas("") & " as TotalVenta"
        Dim vSQLTotalEscandallo As String = fnSQLStockEscandallo("") & " as TotalEscandallo"
        Dim vSQL As String = "SELECT " & vSQLTotalCompras & ", " & vSQLTotalVentas & ", " & vSQLTotalEscandallo & " FROM " & lsTablas(iArt).Tabla_Parseada & " a where referencia='" & aAlf(0).Text & "'"

        Try

            If IsNothing(lsTablas(iAuxStk)) = True Then
                fnAbreTablaAux(iAuxStk, IArAl, Name)
            End If

            If lsTablas(iAuxStk).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Abierta Then
                fnAbreTablaAux(iAuxStk, IArAl, "modStock")
            End If

            lsTablas(iAuxStk).Lector_Cargar(vSQL)

            Do Until lsTablas(iAuxStk).Lector.Read = False
                aNum(5).Value = lsTablas(iAuxStk).Lector("TotalCompras")
                aNum(6).Value = lsTablas(iAuxStk).Lector("TotalVenta") + lsTablas(iAuxStk).Lector("TotalEscandallo")
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAuxStk).Lector_Cerrar()

    End Sub


    Private Sub sbCopiarUltimoEscandallo(pModeloOrigen As String, pModeloNuevo As String, pFechaNueva As String)
        Dim vSQL As String = ""
        Dim vSQL_INSERT As String = ""

        Try

            fnAbreTablaAux(iAux1, iEArt, Name)
            vSQL = fnSQLEscandalloReferencia(pModeloOrigen, aAlf(0).Text)

            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vSQL = "INSERT INTO " & lsTablas(iEArt).Tabla_Parseada & "(Modelo," &
                                                                             "Fecha," &
                                                                             "Referencia," &
                                                                             "RefEscandallo," &
                                                                             "cantidad," &
                                                                             "Costo," &
                                                                             "Venta," &
                                                                             "Orden," &
                                                                             "Fabricado) " &
                                                                    "VALUES ('" & pModeloNuevo & "'," &
                                                                           "'" & fnValidaFecha(pFechaNueva, SentidoFecha.F_Grabar) & "'," &
                                                                           "'" & aAlf(0).Text & "'," &
                                                                           "'" & lsTablas(iAux1).Lector("RefEscandallo") & "'," &
                                                                           "'" & Replace(lsTablas(iAux1).Lector("Cantidad"), ",", ".") & "'," &
                                                                           "'" & Replace(lsTablas(iAux1).Lector("Costo"), ",", ".") & "'," &
                                                                           "'" & Replace(lsTablas(iAux1).Lector("Venta"), ",", ".") & "'," &
                                                                           "'" & lsTablas(iAux1).Lector("Orden") & "'," &
                                                                           "'False')"
                    If lsTablas(iEArt).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(iEArt), Name, "[Copiando linea de escandallo][vSQL=" & vSQL & "] - " & lsTablas(iEArt).ErrorDesc)
                    End If
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))

    End Sub

#End Region


    Private Sub sbCabecera()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 2
            LP.Columnas(0) = 2

            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Descripción"
            LP.Col(0, 0).Caracteres = 50
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(1, 0).Cabecera = "Cantidad"
            LP.Col(1, 0).Caracteres = 12
            LP.Col(1, 0).Decimales = vDecimales.Unidades
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Referencia.: " & IIf(aAlf(0).Text.Substring(0, 1) = "*", pnDesFamilia.Text, aAlf(0).Text & " - " & pnDesFamilia.Text), "0000000000", "Consolas", "08SNN")

            LP.Titulo = "Consulta de stock actual + stock fabricado"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(pAlmacen As String, pDescripcion As String, pCantidad As Double)

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            If pAlmacen <> "" Then
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, pAlmacen, "0000000000", "Consolas", "10SNN")
            End If

            LP.Col(0, 0).Detalle = pDescripcion
            LP.Col(1, 0).Detalle = pCantidad

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()

        Application.DoEvents()

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If



            '=====================================================================================================
            'RECORRER TODOS LOS ALMACENES
            '=====================================================================================================            
            Dim vStock As Double = 0
            Dim vStockTotal As Double = 0 'actual + fabricado como escandallo
            Dim vArr() As Double = fnDameStockArray(aAlf(0).Text)
            If vArr.Count = 1 Then Exit Sub

            fnAbreTablaAux(iAux1, iEArt, Me.Name)

            For i As Short = 1 To GridA.Rows - 1
                If GridA.get_TextMatrix(i, vCCodAl) = "" Then Exit For
                If GridA.get_TextMatrix(i, vCCodAl).Substring(2) = "S" Then

                    If i > 1 Then LP.ImprimeLineaEnBlanco()

                    '=====================================================================================================
                    'STOCK ACTUAL 
                    '=====================================================================================================
                    vStock = fnDameStock(aAlf(0).Text, GridA.get_TextMatrix(i, vCCodAl).Substring(0, 2))
                    sbDetalle(GridA.get_TextMatrix(i, vCAl), "Stock actual", vStock)
                    vStockTotal = vStockTotal + vStock
                    '=====================================================================================================



                    '=====================================================================================================
                    'LEER STOCK EN PRODUCTOS FABRICADOS
                    '=====================================================================================================
                    Dim vSQLDes As String = "isnull((select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.referencia),'') as Descripcion"
                    vSQL = "SELECT referencia, " & vSQLDes & ", cantidad FROM " & lsTablas(iAux1).Tabla_Parseada & " e where refEscandallo='" & aAlf(0).Text & "' ORDER BY referencia"

                    Try
                        lsTablas(iAux1).Lector_Cargar(vSQL)

                        If IsNothing(lsTablas(iAux1).Lector) = False Then
                            Do Until lsTablas(iAux1).Lector.Read = False
                                vStock = fnDameStock(lsTablas(iAux1).Lector("referencia"), GridA.get_TextMatrix(i, vCCodAl).Substring(0, 2))
                                If vStock <> 0 Then
                                    sbDetalle("", lsTablas(iAux1).Lector("Descripcion"), vStock * lsTablas(iAux1).Lector("cantidad"))
                                    'vStockTotal = vStockTotal + vStock 'D1-176
                                    vStockTotal = vStockTotal + (vStock * lsTablas(iAux1).Lector("cantidad")) 'd1-176
                                End If

                                If vCancela_Impresion = True Then Exit Do
                            Loop
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try

                    lsTablas(iAux1).Lector_Cerrar()
                    '=====================================================================================================
                End If
            Next
            '=====================================================================================================



            If LP.HojasTotales > 0 Then
                LP.Totales.ColumnasTotal = "01"
                LP.Totales.Detalle = Format(vStockTotal)
                LP.Totales.ColumnaTexto = 0
                LP.Totales.TotTexto = "Total Stock: "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCrearPDFs()
        Dim vSQL As String = "select referencia from " & lsTablas(iArt).Tabla_Parseada & " order by referencia"
        Dim vCod As Integer = 0

        fnAbreTablaAux(iAux3, iArt, Name)

        Try
            lsTablas(iAux3).Lector_Cargar(vSQL)
            Do Until lsTablas(iAux3).Lector.Read = False
                sbMostrarMensaje(eTipoMensaje.Info, True, "Procesando articulos..." & lsTablas(iAux3).Lector("referencia"))

                ' -- Archivo Documental. ------------------------
                ' Se genera Pdf de la Ficha y se graba en el archivo documental
                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                    vArchDocu.CrearPDF(lsTablas(iAux3).Lector("referencia"), vArchDocu.eTipoCarpeta.Articulos)
                    vArchDocu.GrabarArchivoDocumental(lsTablas(iAux3).Lector("referencia") & ".pdf", vArchDocu.eTipoCarpeta.Articulos)
                End If
                ' -------------------------------------------
            Loop
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iAux3).Lector_Cerrar()

        fnCierraTablaAux(lsTablas(iAux3))

        sbMostrarMensaje(eTipoMensaje.Info, True, "Proceso finalizado.", True)

    End Sub

#End Region



End Class
