
Public Class frmOfertas



#Region "Definiciones"
    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales

    Dim vTextoMoneda As String = "€"
    Dim Cargatotales As Boolean = False
    Dim vIVA(9) As Double '(codigo IVA) = %IVA
    Dim vREC(9) As Double '(codigo IVA) = %Rec
    Dim vIVAAnt(9) As Double 'IVA anteriores
    Dim vRECAnt(9) As Double 'REC anteriores
    Dim vFecAnt(9) As Integer 'Fecha Fin IVA anterior
    Dim vReg As DataRow
    Dim vRegArt As DataRow
    Dim vNombreDoc As String = "" 'Nombre del archivo PDF para guardar en archivo documental o enviar por e-mail
    Dim vRegCli As Data.DataRow
    Dim vValorEnvio As New ComboBox
    Dim vLineaInsertada As Boolean = False
    Dim vNLinea As Integer = 0
    Dim vNumerador As String
    Dim vNumInterno As String = ""
    Dim Posi As Integer
    Dim vTexto As String
    Dim vPosi As Integer = 0
    Dim vCargandoGrid As Boolean = False
    Dim PuntoVerde(0) As TipoVerde
    Dim ImprimirReferenciaCliente As Boolean
    Dim vReferenciaCliente, vDescriRefCliente As String
    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aAlf9 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================        
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    '---- Indices de columnas -----------------------
    Dim vCRef As Short = 1  'Columna Referencia
    Dim vCDes As Short = 2  'Columna Descripción
    'Dim vCV As Short = 3    'Columna Calculo sobre el precio vta/costo
    Dim vCCan As Short = 3  'Columna Cantidad
    Dim vCPreV As Short = 4 'Columna Precio
    Dim vCDt1 As Short = 5  'Columna %dto
    Dim vCDt2 As Short = 6  'Columna %dto
    Dim vCDt3 As Short = 7  'Columna %dto
    Dim vCNet As Short = 8  'Columna Neto
    Dim vCImpl As Short = 9 'Importe Linea
    Dim vCheck As Short = 10 'Aceptado
    Dim vCEti As Short = 11   '%IVA  
    Dim vCIVA As Short = 12   '%IVA  
    Dim vCNLin As Short = 13 'Columna Linea
    Dim vCId As Short = 14  'Columna Id
    '------------------------------------------------

    '---- Indices de los controles ------------------
    Dim vIdxRef As Short = 0 'Referencia
    Dim vIdxDes As Short = 1 'Descripción
    'Dim vIdxVC As Short = 2  'Calculo sobre el precio vta/costo    
    Dim vIdxCan As Short = 0 'Cantidad
    Dim vIdxVen As Short = 1 'Precio 
    Dim vIdxDt1 As Short = 2 '%Dto1
    Dim vIdxDt2 As Short = 3 '%Dto2
    Dim vIdxDt3 As Short = 4 '%Dto3
    Dim vIdxNet As Short = 5 'Importe 
    Dim vIdxTot As Short = 6 'Importe  Linea
    Dim vIdxEti As Short = 7 'Etuqueta
    Dim vIdxIVA As Short = 8 '%IVA
    '------------------------------------------------
    '================================================

    '================================================
    'Declaraciones para Grid Ultimos Precios Ofertas
    '================================================    
    Dim CGridUP As New SicoClasesNET2013.clsGrid()
    Dim vCNOfe As Short = 0 'nº oferta
    Dim vCFecUP As Short = 1 'Columna Fecha
    'Dim vCVC As Short = 2
    Dim vCDtoUP As Short = 2 'Columna %Dto
    Dim vCPreUP As Short = 3 'Columna Precio
    '================================================

    '================================================
    'Declaraciones para Grid Ultimos Precios Venta
    '================================================    
    Dim CGridUPV As New SicoClasesNET2013.clsGrid()
    Dim vCNDocV As Short = 0 'nº documento
    Dim vCFecUPV As Short = 1 'Columna Fecha
    Dim vCDtoUPV As Short = 2 'Columna %Dto
    Dim vCPreUPV As Short = 3 'Columna Precio
    '================================================

    Dim DtoLinea As Double
    Dim PrecioLinea As Double
    Dim Auxi As Double
    Dim TotalAbaran As Double
    Dim ImpoResiduos As Double

    Dim vPIVA(3) As Double '%IVAS ordenados descendente 
    Dim vPREC(3) As Double '%REC 
    Dim vPIVAAnt(3) As Double 'IVA anteriores ordenados descendente  
    Dim vPRECAnt(3) As Double 'IVA anteriores ordenados descendente  

    Dim vCodCliDtoRef As String = ""
    Dim vExentoReciclaje As Boolean = False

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
            AddHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            AddHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        aBtnG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnG", Me)
        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            AddHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

        aAlf9 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("Alf9", Me)
        For Each Alf9 As SicontrolesWindowsNET.Texto.SicoText In aAlf9
            AddHandler Alf9.SicoText_OnLostFocus, AddressOf Me.aAlf9_SicoText_OnLostFocus
            AddHandler Alf9.SicoText_OnGotFocus, AddressOf Me.aAlf9_SicoText_OnGotFocus
            AddHandler Alf9.KeyDown, AddressOf Me.aAlf9_KeyDown
            AddHandler Alf9.Boton_OnClick, AddressOf Me.aAlf9_Boton_OnClick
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
            RemoveHandler NumG.SicoText_OnTextChanged, AddressOf Me.aNumG_SicoText_OnTextChanged
            RemoveHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            RemoveHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

        For Each Alf9 As SicontrolesWindowsNET.Texto.SicoText In aAlf9
            RemoveHandler Alf9.SicoText_OnLostFocus, AddressOf Me.aAlf9_SicoText_OnLostFocus
            RemoveHandler Alf9.SicoText_OnGotFocus, AddressOf Me.aAlf9_SicoText_OnGotFocus
            RemoveHandler Alf9.KeyDown, AddressOf Me.aAlf9_KeyDown
            RemoveHandler Alf9.Boton_OnClick, AddressOf Me.aAlf9_Boton_OnClick
        Next

    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Try

            Select Case vIndice
                Case 0 'serie
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)
                    'TabDatos.SelectTab(0)


                Case 1 'nº oferta                    
                    If aAlf(vIndice).FocoAnterior <> aAlf(0).hWnd Then aAlf(0).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        '---- poner Serie por defecto ------------------
        If vIndice = 0 And IsNumeric(aAlf(0).Tag) = False Then
            If aAlf(vIndice).FocoSiguiente = aAlf(vIndice + 1).hWnd Then
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                sbLeerNumerador()
                sbProximoSufijo()
            End If
        End If
        '-----------------------------------------------

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Select Case vIndice
            Case 0 'serie                                                

            Case 1 'Numero
                If aAlf(0).Text = "" Or aAlf(vIndice).Text = "" Then
                    aAlf(vIndice).Text = ""
                    aAlf(2).Text = ""
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    If IsNumeric(aAlf(0).Tag) = False Then sbProximoSufijo()
                End If



            Case 2 'Sufijo
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                If aAlf(0).Text = "" Or aAlf(1).Text = "" Then
                    aAlf(vIndice).Text = ""
                    Exit Sub
                End If

                If aAlf(vIndice).FocoSiguiente = aAlf(0).hWnd Or aAlf(vIndice).FocoSiguiente = aAlf(1).hWnd Then Exit Sub

                '============================================================================================================
                'LEER OFERTA
                '============================================================================================================
                If lsTablas(iCOfe).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo='" & aAlf(2).Text & "'") = False Then
                    aAlf(0).Tag = "NO"
                    If SDbl(aAlf(0).Tag) = 0 Then
                        aAlf(0).Tag = "NO"

                        '---- COMPROBAR SI EXISTE UN SUFIJO ANTERIOR DE LA OFERTA PARA COPIAR ----------------------------------------------                        
                        Dim vSufijoCopia As String = ""

                        fnAbreTablaAux(iAux1, iCOfe, Me.Name)
                        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT Sufijo FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo<'" & aAlf(2).Text & "' ORDER BY Sufijo DESC")

                        Try
                            If IsNothing(vSQL) = False Then
                                Do Until vSQL.Read = False
                                    vSufijoCopia = vSQL("sufijo")
                                    Exit Do
                                Loop
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.ToString)
                        End Try

                        If IsNothing(vSQL) = False Then
                            If vSQL.IsClosed = False Then vSQL.Close()
                            vSQL = Nothing
                        End If
                        '-------------------------------------------------------------------------------------------------------------------

                        If vSufijoCopia <> "" Then
                            If MsgBox("¿Desea copiar los datos de la oferta Nº" & aAlf(0).Texto & "/" & aAlf(1).Texto & "-" & vSufijoCopia & " a un nuevo Sufijo?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                                Exit Sub
                            End If

                            sbCopiarOferta(vSufijoCopia) 'Copiar oferta a nuevo Sufijo 

                            aAlf(2).Text = (vSufijoCopia + 1).ToString.PadLeft(2, "0")
                            lsTablas(iCOfe).GetEqual("serie='" & aAlf(0).Text & "' and numero='" & aAlf(1).Text & "' and sufijo='" & aAlf(2).Text & "'")
                        Else 'nueva oferta
                            Exit Sub
                        End If
                    End If
                End If

                sbLeer()

                If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() 'esto es para cuando introduce el nº de una Oferta que esta bloqueada
                '============================================================================================================



            Case 3 'Cliente                
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & aAlf(vIndice).Text & "'")

                If IsNothing(vRegCli) = False Then
                    pnDesCliente.Text = vRegCli("NombreComercial")
                    VCodigoEmail = aAlf(3).Text
                    vEmailCliente = vRegCli("Email")
                    ImprimirReferenciaCliente = vRegCli("Ref_Propia")
                    vExentoReciclaje = vRegCli("ExentoReciclaje")

                    If vRegCli("Id") <> SDbl(aAlf(vIndice).Tag) Then
                        aAlf(11).Text = vRegCli("RecEq")
                    End If

                    If vRegCli("ClientePrecios").ToString.Trim <> "" Then
                        vCodCliDtoRef = vRegCli("ClientePrecios")
                    Else
                        vCodCliDtoRef = aAlf(vIndice).Text
                    End If

                    aAlf(3).Tag = vRegCli("Id")

                    Leer_Notas_Avisos()

                    aMul(0).Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & vRegCli("FormaPago") & "'") 'Forma de Pago
                    If IsNumeric(aAlf(0).Tag) = False Then aNum(1).Value = vRegCli("Dto")

                    '==========================================================================================
                    'Leer direccion de Factura 
                    '==========================================================================================
                    If lsTablas(iDir).GetEqual("Cliente='" & aAlf(3).Text & "' AND Tipo='F'") = True Then
                        pnDirFactura.Text = lsTablas(iDir).Fila("Direccion").ToString.Trim

                        If pnDirFactura.Text <> "" Then
                            If lsTablas(iDir).Fila("Poblacion").ToString.Trim <> "" Then
                                pnDirFactura.Text = pnDirFactura.Text & " - " & lsTablas(iDir).Fila("Poblacion").ToString.Trim
                            End If
                        Else
                            pnDirFactura.Text = lsTablas(iDir).Fila("Poblacion").ToString.Trim
                        End If
                    Else 'direccion principal
                        pnDirFactura.Text = vRegCli("Direccion").ToString.Trim
                        If pnDirFactura.Text <> "" Then
                            If vRegCli("Poblacion").ToString.Trim <> "" Then
                                pnDirFactura.Text = pnDirFactura.Text & " - " & vRegCli("Poblacion").ToString.Trim
                            End If
                        Else
                            pnDirFactura.Text = vRegCli("Poblacion").ToString.Trim
                        End If
                    End If
                    '==========================================================================================

                    '==========================================================================================
                    'Limpiar dirección de envio
                    '==========================================================================================
                    If aBtn(0).Tag <> aAlf(3).Text Then 'comprobar si se cambio el cliente de direccion de envio
                        pnDirEnvio.Tag = ""
                        pnDirEnvio.Text = ""
                    End If
                    '==========================================================================================

                    'LEER RIESGO DEL CLIENTE
                    If vConfig.VerRiesgo = True Then sbLeerRiesgoCliente(vRegCli("FacturarA"))

                Else
                    vExentoReciclaje = False
                    aAlf(11).Text = "N"
                    aAlf(vIndice).Text = ""
                    pnDesCliente.Text = ""
                    pnDirFactura.Text = ""
                    aAlf(3).Tag = ""
                    aNum(7).Text = ""
                    aNum(8).Text = ""
                    aNum(9).Text = ""
                    aNum(10).Text = ""
                    aNum(12).Text = ""
                    vEmailCliente = ""
                    VCodigoEmail = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If



            Case 4 'Gestor                
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iVen).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesGestor.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If



            Case 11
                sbCalcula_Total_Oferta()

        End Select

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
                Case 0 'serie
                    vIdxTablaBusca = iCOfe

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        '============================================================================================================
                        'LEER OFERTA
                        '============================================================================================================
                        If lsTablas(iCOfe).GetEqual("Id='" & vTraspasa & "'") = False Then
                            vTraspasa = ""
                            aAlf(0).Focus()
                            Exit Sub
                        End If

                        aAlf(0).Text = lsTablas(iCOfe).Fila("Serie")
                        aAlf(1).Text = lsTablas(iCOfe).Fila("Numero")
                        aAlf(2).Text = lsTablas(iCOfe).Fila("Sufijo")

                        vTraspasa = ""
                        aAlf(2).Focus() 'lee la oferta en LostFocus
                        aFec(0).Focus()
                        '============================================================================================================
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
                        Centro.Focus()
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
                        aAlf(5).Focus()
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

                    vClavePasa = aAlf(3).Text : vNombrePasa = pnDesCliente.Text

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

                    vClavePasa = aAlf(3).Text : vNombrePasa = pnDesCliente.Text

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



                Case 3
                    AbreForm(New frmConsultaOfertas, True)
                    frmConsultaOfertas.Dispose()
                    If vTraspasa <> "" Then
                        aAlf(0).Text = vTraspasa 'Serie
                        aAlf(1).Text = vTraspasa1 'numero
                        aAlf(2).Text = vTraspasa2 'sufijo
                        vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""
                        If lsTablas(iCOfe).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo='" & aAlf(2).Text & "'") = True Then
                            sbLeer()
                        End If
                        aFec(0).Focus()
                        Else
                            If sv.Value > 1 Then
                            aAlfG(0).Focus() : Exit Sub
                        Else
                            aAlf(0).Focus()
                        End If
                    End If



                Case 4 'archivo documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub
                    Cursor = Cursors.WaitCursor

                    '---- #viejo# ------------------------------------------
                    'If IsNumeric(aAlf(0).Tag) = True Then vTraspasaEscaner = "CL|" & aAlf(3).Text Else vTraspasaEscaner = "CL|"
                    'vBuscarGDocumental = "O"
                    'AbreForm(New frmGedocumental, True)

                    'frmGedocumental.Dispose()
                    'vTraspasaEscaner = ""
                    'vBuscarGDocumental = ""
                    '---- #viejo# ------------------------------------------

                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 5 'GUARDAR                                                           
                    If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                    sbGrabar()
                    Exit Select



                Case 6 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 7 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 8 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 9 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 10 'ULTIMO                
                    sbUltimo()
                    Exit Select



                Case 11 'SALIR                                                    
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
                Case 0 'Dirección envio
                    vIdxTablaBusca = iDir
                    vFiltroBusca = "Codigo='" & aAlf(3).Text & "' and (Tipo='A' or Tipo='F' or Tipo='R' or Tipo='C' )"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        pnDirEnvio.Tag = vTraspasa
                        If lsTablas(iDir).GetEqual("Id=" & pnDirEnvio.Tag) = True Then
                            pnDirEnvio.Text = lsTablas(iDir).Fila("Direccion")
                            If pnDirEnvio.Text.Trim <> "" Then
                                If lsTablas(iDir).Fila("POBLACION").ToString.Trim <> "" Then
                                    pnDirEnvio.Text = pnDirEnvio.Text & " - " & lsTablas(iDir).Fila("POBLACION")
                                End If
                            Else
                                pnDirEnvio.Text = lsTablas(iDir).Fila("POBLACION")
                            End If
                            aBtn(0).Tag = aAlf(3).Text 'cliente
                        End If
                        vTraspasa = ""
                        aAlf(4).Focus()
                    End If



                Case 1 'Aceptar
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("La oferta no está grabada.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    '---- Comprobar si hay alguna linea aceptada ----                    
                    Dim vHayLineasAceptadas As Boolean = False

                    For i As Short = 1 To sv.Maximum - 1
                        If CGrid.Text(i, vCheck) = "1" Then
                            vHayLineasAceptadas = True
                            Exit For
                        End If
                    Next i

                    If vHayLineasAceptadas = False Then
                        MsgBox("No hay ninguna línea aceptada.", MsgBoxStyle.Information)
                        aAlfG(vIdxRef).Focus()
                        Exit Sub
                    End If
                    '--------------------------------------------------------------

                    If MsgBox("¿Marcar la oferta como 'ACEPTADA'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    aBtn(1).Visible = False
                    aBtn(2).Visible = False
                    pnSituacion.Texto = "ACEPTADA"
                    pnSituacion.Tag = "A"
                    pnSituacion.ForeColor = Color.Green
                    pnFechaSit.Text = Now.Date
                    pnFechaSit.Visible = True

                    ' Actualizo la cabecera
                    If lsTablas(iCOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Situacion='" & pnSituacion.Texto.Substring(0, 1) & "',FechaSituacion=" & fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                        MsgBox("Error al actualizar la Situación en la cabecera de la Oferta." & vbCrLf & lsTablas(iCOfe).ErrorDesc, MsgBoxStyle.Critical)
                    End If

                    If MsgBox("¿Marcar las Lineas de la oferta como 'ACEPTADAS'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    ' Actualizo el Detalle
                    If lsTablas(iDOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDOfe).Tabla_Parseada & " SET Aceptado='1' WHERE Numero='" & vNumInterno & "' and Serie='" & aAlf(0).Text & "' and sufijo='" & aAlf(2).Text & "'") = False Then
                        MsgBox("Error al actualizar la Situación en el detalle de la Oferta." & vbCrLf & lsTablas(iDOfe).ErrorDesc, MsgBoxStyle.Critical)
                    End If



                Case 2 'Rechazar
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("La oferta no está grabada.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    If MsgBox("¿Marcar la oferta como 'RECHAZADA'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    aBtn(1).Visible = False
                    aBtn(2).Visible = False
                    pnSituacion.Texto = "RECHAZADA"
                    pnSituacion.Tag = "R"
                    pnSituacion.ForeColor = Color.FromArgb(192, 0, 0)
                    pnFechaSit.Text = Now.Date
                    pnFechaSit.Visible = True

                    ' Actualizo la cabecera
                    If lsTablas(iCOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Situacion='" & pnSituacion.Texto.Substring(0, 1) & "',FechaSituacion=" & fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                        MsgBox("Error al actualizar la Situación en la cabecera de la Oferta." & vbCrLf & lsTablas(iCOfe).ErrorDesc, MsgBoxStyle.Critical)
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Combos"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)

        If fnCamposObligatoriosOK(Me, aCbo(vIndice).hWnd, aCbo(vIndice).TabIndex) = False Then Exit Sub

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
                    sbCargarIVAS(aFec(vIndice).Text)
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


            lsTablas(iCOfe).DesBloquearRegistro()
            lsTablas(iNDocE).DesBloquearRegistro()

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
            vNumeroOferta = ""
            vValorEnvio.Dispose()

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



            If vNumeroOferta.Trim <> "" Then
                Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
                Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
                Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
                Me.Left = frmMenu.PanelIzquierdo_Ancho + 5
                FocoInicial = 3
            Else
                Me.Width = Me.Parent.ClientSize.Width
                Me.Height = Me.Parent.ClientSize.Height
            End If


            'Panel1.Size = Me.Size
            'Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'lopd

            sbConfiguraTitulosGrid_UltimosPrecios()
            sbConfiguraTitulosGrid_UltimosPreciosVenta()

            frmRiesgo.Visible = vConfig.VerRiesgo

            '---- Cargar combo "Medio Envio" --------------------------------------            
            aCbo(0).Items.Add("Email") : vValorEnvio.Items.Add("E")
            aCbo(0).Items.Add("Teléfono") : vValorEnvio.Items.Add("T")
            aCbo(0).Items.Add("Fax") : vValorEnvio.Items.Add("F")
            aCbo(0).Items.Add("Correo") : vValorEnvio.Items.Add("C")
            aCbo(0).Items.Add("En Persona") : vValorEnvio.Items.Add("P")
            '--------------------------------------------------------------------

            If vNumeroOferta.Trim = "" Then sbPoneBlancos(True) 'se pone aquí (aparte del GotFocus del Alf(0)) para que no se vea como se borran los 0 de los Num. Porque la función "Limpia_Campos_Arrays(bPrimero)" inicializa los Num=0

            If fnAbrirTablas() = False Then vSalir = True

            sbCargarIVAS_Anteriores()
            sbCarga_Residuos(PuntoVerde)
            sbCarga_Centros_Reparaciones(Centro)
            If Centro.Items.Count > 0 Then Centro.SelectedIndex = 0
            Foco9999.Width = -1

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
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        ' Panel1.Visible = False
        Cursor = Cursors.Default

        If vNumeroOferta.Trim <> "" Then
            aAlf(0).Text = fnLeft(vNumeroOferta, 3)
            aAlf(1).Text = Mid(vNumeroOferta, 5, 6)
            aAlf(2).Text = fnRight(vNumeroOferta, 2)
            If lsTablas(iCOfe).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo='" & aAlf(2).Text & "'") = True Then
                sbLeer()
                vNumeroOferta = ""
            End If
        End If

    End Sub

#End Region



#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)
        aAlfG(vIndice).SelectionLenght_Texto = 0

        Select Case vIndice
            Case vIdxRef  'referencia      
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
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(vIdxDes).hWnd Then Exit Sub 'd1-159
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Focus() : Exit Sub
                    aNumG(vIdxIVA).TabStop = False
                    If aAlfG(vIndice).Text.ToUpper = "NR" Or aAlfG(vIndice).Text.ToUpper = "NRSC" Or aAlfG(vIndice).Text = "." Then
                        aAlfG(vIdxDes).Texto_Enabled = True

                        If aAlfG(vIndice).Text.ToUpper = "NR" Or aAlfG(vIndice).Text.ToUpper = "NRSC" Then
                            aNumG(vIdxIVA).TabStop = True
                            If CGrid.Text(sv.Value, vCIVA) = "" Then aNumG(vIdxIVA).Value = vIVA(1) 'poner por defecto el IVA1
                        End If

                        aAlfG(vIdxDes).Focus()
                        Exit Sub
                    Else 'LEER ARTICULO
                        sbLeerArticulo()
                        If IsNothing(vRegArt) = False Then
                            If vRegArt("ModDescripcion") = "S" Then
                                aAlfG(vIdxDes).Texto_Enabled = True
                                aAlfG(vIdxDes).Focus()
                            Else
                                aAlfG(vIdxDes).Texto_Enabled = False
                                'aAlfG(vIdxVC).Focus()
                                aNumG(vIdxCan).Focus()
                            End If
                        Else
                            aAlfG(vIndice).Focus() : Exit Sub
                        End If
                    End If

                Case 1
                    'If aAlfG(vIndice).FocoSiguiente = aAlfG(vIndice + 1).hWnd Then
                    '    If aAlfG(vIdxRef).Text = "." Then
                    '        FocoG_Enter(sender, e)
                    '        Exit Sub
                    '    End If
                    'End If

                    If aAlfG(vIndice).FocoSiguiente = aNumG(vIdxCan).hWnd Then
                        If aAlfG(vIdxRef).Text = "." Then
                            FocoG_Enter(sender, e)
                            Exit Sub
                        End If
                    End If

                Case 2 'C/V
                    If aAlfG(vIndice).FocoSiguiente <> aNumG(0).hWnd Then Exit Sub
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Focus() : Exit Sub
                    If CGrid.GridATexto(Grid.Row, 1) = aAlfG(vIdxRef).Text Then Exit Sub
                    If aAlfG(vIndice).Text = "C" Then
                        aNumG(1).Value = aNum(16).Value
                    Else
                        If aNum(20).Value <> 0 Then aNumG(1).Value = aNum(20).Value Else aNumG(1).Value = aNum(17).Value
                        aNumG(1).Value = aNum(17).Value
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
                        If sv.Value = 1 Then aAlf(10).Focus()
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

                Case Keys.Up
                    If vIndice = 2 Then
                        If aAlfG(vIdxDes).Texto_Enabled = True Then 'Descripción modificable
                            aAlfG(vIdxDes).Focus()
                        Else
                            aAlfG(vIdxRef).Focus()
                        End If
                    End If


                Case 123
                    e.Handled = True
                    If vIndice = 0 Then aCbo(0).Focus() : Exit Sub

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

    Private Sub aNumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)


    End Sub

    Private Sub aNumG_SicoText_Leave(sender As Object, e As System.EventArgs)

        Dim vIndiceCantidad As Short = vIdxCan
        Dim ValorBusca As String

        vIndice = aNumG.Index(sender)

        Try

            Select Case vIndice
                Case vIdxCan
                    '--- poner por defecto unidad=1 ---------------------------------------------
                    If aAlfG(vIdxRef).Text.ToUpper <> "NR" And aAlfG(vIdxRef).Text <> "." Then
                        If aNumG(vIdxCan).Value = 0 Then aNumG(vIdxCan).Value = 1
                    End If
                    '----------------------------------------------------------------------------                    

                    '=====================================================================================
                    'LEER DESCUENTO SEGÚN CANTIDAD
                    '=====================================================================================            
                    Try
                        ValorBusca = Replace("hastacantidad<=" & aNumG(vIndiceCantidad).Value, ",", ".")
                        lsTablas(iDtCan).Lector_Cargar("Precio,Dto", lsTablas(iDtCan).Tabla, "Referencia='" & aAlfG(vIdxRef).Text & "' AND " & ValorBusca, "HastaCantidad DESC")

                        If lsTablas(iDtCan).Lector.Read = True Then
                            If lsTablas(iDtCan).Lector("Precio") <> 0 Then aNumG(vIdxVen).Value = lsTablas(iDtCan).Lector("Precio")

                            If lsTablas(iDtCan).Lector("Dto") <> 0 Then
                                For d As Short = vIdxDt1 To vIdxDt3
                                    If aNumG(d).Value = 0 Then
                                        aNumG(d).Value = lsTablas(iDtCan).Lector("Dto")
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

    Private Sub aNumG_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)
        aNumG(vIndice).SelectionStart_Texto = 0


    End Sub

    Private Sub aNumG_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)


    End Sub

    Private Sub me_aChk_SicoCheck_GotFocus(sender As Object, e As EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        '... Calculo el Costo ......................
        'DtoLinea = 0 : PrecioLinea = 0 : Auxi = 0

        'If aNumG(vIdxDt1).Value <> 0 Then
        '    DtoLinea = (aNumG(1).Value * aNumG(vIdxDt1).Value) / 100

        '    'If aAlfG(2).Text = "V" Then
        '    '    PrecioLinea = aNumG(1).Value - DtoLinea
        '    'Else
        '    '    PrecioLinea = aNumG(1).Value + DtoLinea
        '    'End If
        '    PrecioLinea = aNumG(1).Value - DtoLinea

        '    If aNumG(vIdxDt2).Value <> 0 Then
        '        DtoLinea = (PrecioLinea * aNumG(vIdxDt2).Value) / 100

        '        'If aAlfG(2).Text = "V" Then
        '        '    PrecioLinea = PrecioLinea - DtoLinea
        '        'Else
        '        '    PrecioLinea = PrecioLinea + DtoLinea
        '        'End If
        '        PrecioLinea = PrecioLinea - DtoLinea

        '        If aNumG(vIdxDt3).Value <> 0 Then
        '            DtoLinea = (PrecioLinea * aNumG(vIdxDt3).Value) / 100

        '            'If aAlfG(2).Text = "V" Then
        '            '    PrecioLinea = PrecioLinea - DtoLinea
        '            'Else
        '            '    PrecioLinea = PrecioLinea + DtoLinea
        '            'End If
        '            PrecioLinea = PrecioLinea - DtoLinea
        '        End If
        '    End If
        'Else
        '    PrecioLinea = aNumG(1).Value
        'End If

        '' Importe
        'Auxi = fnCalculoDecimales(PrecioLinea, aNumG(vIdxNet).NumDecimales)
        'aNumG(vIdxNet).Value = Auxi

        '' Total
        'Auxi = PrecioLinea * aNumG(0).Value
        'Auxi = fnCalculoDecimales(Auxi, aNumG(vIdxTot).NumDecimales)
        'aNumG(vIdxTot).Value = Auxi

        aNumG(vIdxNet).Value = fnCalcularNetoUnitario(aNumG(vIdxVen).Value, aNumG(vIdxDt1).Value, aNumG(vIdxDt2).Value, aNumG(vIdxDt3).Value)
        aNumG(vIdxTot).Value = fnCalcularTotalLinea(aNumG(vIdxCan).Value, aNumG(vIdxVen).Value, aNumG(vIdxDt1).Value, aNumG(vIdxDt2).Value, aNumG(vIdxDt3).Value)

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
                    '===========================================================================================================
                    'COMPROBAR SITUACION
                    '===========================================================================================================
                    Select Case pnSituacion.Tag
                        Case "A" 'ACEPTADA
                            MsgBox("No se puede modificar una oferta 'ACEPTADA'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub

                        Case "R" 'RECHAZADA
                            MsgBox("No se puede modificar una oferta 'RECHAZADA'.", MsgBoxStyle.Information)
                            aAlfG(0).Focus()
                            Exit Sub
                    End Select
                    '===========================================================================================================

                    If fnMira_Acceso(eTipoAcceso.Borrado, 2, 1) = False Then
                        aAlf(3).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iDOfe).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDOfe).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDOfe).Tabla & " Eeliminado.", vCodOper, "[Oferta=" & aAlf(0).Text & "/" & aAlf(1).Text & "-" & aAlf(2).Text & "]")
                    End If
                    CGrid.BotonSuprimirLinea()
                    sbLimpiarArticulo(False)
                    CargadatosArticulos(CGrid.Text(sv.Value, vCRef))
                    sbCalcula_Total_Oferta()
                    fnGrabarCabecera(False)



                Case 6 'Totalizar
                    aCbo(0).Focus()
                    Exit Sub
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, 2, 1) = False Then
            aAlfG(0).Focus()
            Exit Sub
        End If

        '===========================================================================================================
        'COMPROBAR SITUACION
        '===========================================================================================================
        If IsNumeric(aAlf(0).Tag) = True Then
            Select Case pnSituacion.Tag
                Case "A" 'ACEPTADA                
                    MsgBox("No se puede modificar una oferta 'ACEPTADA'.", MsgBoxStyle.Information)
                    aAlfG(vIdxRef).Focus()
                    Exit Sub

                Case "R" 'RECHAZADA
                    MsgBox("No se puede modificar una oferta 'RECHAZADA'.", MsgBoxStyle.Information)
                    aAlfG(vIdxRef).Focus()
                    Exit Sub
            End Select
        End If
        '===========================================================================================================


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

        'If aAlfG(vIdxVC).Text = "" Then 'V_C
        '    MsgBox("Indicar el calculo sobre el precio.", MsgBoxStyle.Exclamation)
        '    aAlfG(vIdxVC).Focus()
        '    Exit Sub
        'End If
        '----------------------------------------------------------------

        '---- comprobar si existe IVA ------------------
        Dim i As Short
        For i = 0 To vIVA.Length - 1
            If vIVA(i) = aNumG(vIdxIVA).Value Then Exit For
        Next
        If i > vIVA.Length - 1 Then
            MsgBox("El %IVA introducido no existe.", MsgBoxStyle.Exclamation)
            aNumG(vIdxIVA).Focus()
            Exit Sub
        End If
        '-----------------------------------------------

        '---- comprobar si el IVA es correcto -------------- 'D1-159
        If aAlfG(vIdxRef).Text.ToUpper <> "." And aAlfG(vIdxRef).Text.ToUpper <> "NR" And aAlfG(vIdxRef).Text.ToUpper <> "NRSC" Then
            If IsNothing(vRegArt) = False Then
                If vIVA(vRegArt("iva")) <> aNumG(vIdxIVA).Value Then
                    MsgBox("IVA incorrecto.", MsgBoxStyle.Exclamation)
                    aAlfG(vIdxRef).Focus()
                    Exit Sub
                End If
            End If
        End If
        '---------------------------------------------
        '=========================================================================================

        Try

            CGrid.BotonGrabarLinea()

            fnGrabarLinea()

            sbCalcula_Total_Oferta()

            fnGrabarCabecera(False) 'se vuelve a grabar la cabecera, porque si después de grabar una línea se sale sin grabar queda mal el importe total en cabecera                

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

        Try

            If Grid.Rows = 1 Then Exit Sub

            If Grid.Col = vCheck Then
                If pnSituacion.Tag = "P" Or pnSituacion.Tag = "" Then
                    Dim vNuevoValor As Boolean = False

                    If CGrid.Text(Grid.Row, vCheck) = "1" Then
                        vNuevoValor = False
                    Else
                        vNuevoValor = True
                    End If

                    If fnUPDATE_Registro(iDOfe, "Aceptado='" & vNuevoValor & "' where id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                        If vNuevoValor = True Then
                            CGrid.TextoAGrid(Grid.Row, vCheck, "1")
                        Else
                            CGrid.TextoAGrid(Grid.Row, vCheck, "0")
                        End If
                    End If
                Else
                    MsgBox("La oferta ya está Aceptada/Rechazada." & vbCrLf & "No se puede modificar.", MsgBoxStyle.Information)
                    aAlfG(vIdxRef).Focus()
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        aAlfG(vIdxRef).Focus()

    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged
        Try

            CGrid.MueveScroll()

            If vCargandoGrid = True Then Exit Sub


            CargadatosArticulos(CGrid.Text(sv.Value, vCRef))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

#End Region



#Region "Alf_Cli99999"

    Private Sub aAlf9_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlf9.Index(sender)
        aAlf9(vIndice).SelectionLenght_Texto = 0

    End Sub

    Private Sub aAlf9_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        Try

            vIndice = aAlf9.Index(sender)

            Select Case vIndice
                Case 6 'cif
                    If aAlf9(vIndice).Text <> "" Then
                        fnVerificaNif(aAlf9(vIndice).Text)
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlf9_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlf9.Index(sender)

        Try

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlf9_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlf9.Index(sender)

        Try
            Select Case vIndice
                Case 0 'NOMBRE COMERCIAL (BUSCAR CLIENTES VARIOS)
                    'vIdxTablaBusca = iOfe99999

                    'Application.DoEvents()

                    'Cursor = Cursors.WaitCursor
                    'AbreForm(frmBusquedaSQL, True)
                    'frmBusquedaSQL.Dispose()
                    'Cursor = Cursors.Default

                    'If vTraspasa <> "" Then
                    '    If lsTablas(iOfe99999).GetEqual("Id='" & vTraspasa & "'") = True Then
                    '        aAlf9(0).Text = lsTablas(iOfe99999).Fila("Nombre").ToString.Trim
                    '        aAlf9(1).Text = lsTablas(iOfe99999).Fila("RazonSocial").ToString.Trim
                    '        aAlf9(2).Text = lsTablas(iOfe99999).Fila("Direccion").ToString.Trim
                    '        aAlf9(3).Text = lsTablas(iOfe99999).Fila("CP").ToString.Trim
                    '        aAlf9(4).Text = lsTablas(iOfe99999).Fila("Poblacion").ToString.Trim
                    '        aAlf9(5).Text = lsTablas(iOfe99999).Fila("Provincia").ToString.Trim
                    '        aAlf9(6).Text = lsTablas(iOfe99999).Fila("NIF").ToString.Trim
                    '        vTraspasa = ""
                    '        aAlf9(vIndice + 1).Focus()
                    '    Else
                    '        aAlf9(vIndice).Focus()
                    '    End If
                    'Else
                    '    aAlf9(vIndice).Focus()
                    'End If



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
                            aAlf9(0).Text = vDataRow("Nombre").ToString.Trim
                            aAlf9(1).Text = vDataRow("RazonSocial").ToString.Trim
                            aAlf9(2).Text = vDataRow("Direccion").ToString.Trim
                            aAlf9(3).Text = vDataRow("CP").ToString.Trim
                            aAlf9(4).Text = vDataRow("Poblacion").ToString.Trim
                            aAlf9(5).Text = vDataRow("Provincia").ToString.Trim
                            aAlf9(6).Text = vDataRow("NIF").ToString.Trim
                            aAlf9(7).Text = vDataRow("telefono").ToString.Trim
                            vTraspasa = ""
                            aAlf9(1).Focus()
                        Else
                            aAlf9(vIndice).Focus()
                        End If
                    Else
                        aAlf9(vIndice).Focus()
                    End If

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Foco9999_Enter(sender As Object, e As System.EventArgs) Handles Foco9999.Enter
        aAlfG(vIdxRef).Focus()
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

    Private Sub Me_aNum_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnLostFocus

        vIndice = aNum.Index(sender)

        Try

            Select Case vIndice
                Case 1, 2 '%Dto / Portes
                    sbCalcula_Total_Oferta()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Opt"

    Private Sub frmOfertas_aOpt_SicoOption_Click(sender As Object, e As System.EventArgs) Handles Me.aOpt_SicoOption_Click

        vIndice = aOpt.Index(sender)

        If fnCamposObligatoriosOK(Me, aOpt(vIndice).hWnd, aOpt(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region



    '=======================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxStkPR, iDPPro, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxOfeDet, iDOfe, Me.Name) = False Then Exit Function



            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'DEVUELVE 'False' si dió algún error al grabar la Cabecera
    Private Function fnGrabarCabecera(pActualizarNumerador) As Boolean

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
                If lsTablas(iCOfe).GetEqual("Numero='" & vNumInterno & "'") = True Then
                    aAlf(0).Tag = lsTablas(iCOfe).Fila("Id").ToString
                    lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))
                Else
                    lsTablas(iCOfe).AddNew()
                End If
            Else
                lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))
            End If


            lsTablas(iCOfe).Fila("Serie") = aAlf(0).Text
            lsTablas(iCOfe).Fila("Numero") = vNumInterno
            lsTablas(iCOfe).Fila("Sufijo") = aAlf(2).Text
            lsTablas(iCOfe).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iCOfe).Fila("Situacion") = pnSituacion.Texto.Substring(0, 1)
            lsTablas(iCOfe).Fila("FechaSituacion") = fnValidaFecha(pnFechaSit.Text, SentidoFecha.F_Grabar)
            lsTablas(iCOfe).Fila("Cliente") = aAlf(3).Text
            lsTablas(iCOfe).Fila("IdDirEnvio") = SDbl(pnDirEnvio.Tag)
            lsTablas(iCOfe).Fila("Tramitado_Por") = aAlf(4).Text
            lsTablas(iCOfe).Fila("Referencia") = aAlf(5).Text
            lsTablas(iCOfe).Fila("Departamento") = aAlf(6).Text
            lsTablas(iCOfe).Fila("Atencion") = aAlf(7).Text
            lsTablas(iCOfe).Fila("PlazoValidez") = aAlf(8).Text
            lsTablas(iCOfe).Fila("PlazoEntrega") = aAlf(9).Text
            lsTablas(iCOfe).Fila("Lugar_destino") = aAlf(10).Text
            lsTablas(iCOfe).Fila("Centro") = Centro.Text

            lsTablas(iCOfe).Fila("MedioEnvio") = vValorEnvio.Items(aCbo(0).SelectedIndex)

            If aOpt(0).Checked = True Then
                lsTablas(iCOfe).Fila("TipoPortes") = "P"
            Else
                lsTablas(iCOfe).Fila("TipoPortes") = "D"
            End If

            lsTablas(iCOfe).Fila("FormaPago") = aMul(0).Text
            lsTablas(iCOfe).Fila("Observaciones") = aMul(1).Text
            lsTablas(iCOfe).Fila("Reciclaje") = aNum(3).Value
            lsTablas(iCOfe).Fila("Acumulado") = aNum(4).Value
            lsTablas(iCOfe).Fila("TotalNeto") = aNum(5).Value
            lsTablas(iCOfe).Fila("Dto") = aNum(1).Value
            lsTablas(iCOfe).Fila("Imp_Dto") = aNum(18).Value
            lsTablas(iCOfe).Fila("Portes") = aNum(2).Value
            lsTablas(iCOfe).Fila("Total") = aNum(6).Value
            lsTablas(iCOfe).Fila("Rec") = aAlf(11).Text
            lsTablas(iCOfe).Fila("NombreCli") = aAlf9(0).Text
            lsTablas(iCOfe).Fila("RazonCli") = aAlf9(1).Text
            lsTablas(iCOfe).Fila("DireccionCli") = aAlf9(2).Text
            lsTablas(iCOfe).Fila("CPCli") = aAlf9(3).Text
            lsTablas(iCOfe).Fila("PoblacionCli") = aAlf9(4).Text
            lsTablas(iCOfe).Fila("ProvinciaCli") = aAlf9(5).Text
            lsTablas(iCOfe).Fila("NIFCli") = aAlf9(6).Text
            lsTablas(iCOfe).Fila("TelefonoCli") = aAlf9(7).Text
            lsTablas(iCOfe).Fila("Notas") = Notas.Tag

            If SDbl(aAlf(0).Tag) = 0 Then
                aAlf(0).Tag = lsTablas(iCOfe).Insert(True)
            Else
                lsTablas(iCOfe).Update()
            End If

            If lsTablas(iCOfe).Status <> 0 Then
                sbERRORES(lsTablas(iCOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Function
            Else
                fnGrabarCabecera = True
            End If

            If pActualizarNumerador = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCOfe).Tabla & " grabado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][Sufijo=" & aAlf(2).Text & "][Numero Interno=" & vNumInterno & "][Alf(0).tag=" & aAlf(0).Tag & "][Cliente=" & aAlf(3).Text & "]")
            End If

            If pActualizarNumerador = True And IsNumeric(vNumInterno) = False Then sbActualizarNumeradorInterno()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        '==============================================================================================================
        'GRABAR SI EL CLIENTE ES 99999 o DE PLATAFORMA
        '==============================================================================================================
        Try

            If aAlf(3).Text = "99999" Or vRegCli("Plataforma") = True Then
                Dim vRegCli99999 As DataRow
                Dim vFiltro As String = ""

                If aAlf9(6).Text.Trim <> "" Then
                    vFiltro = "nif='" & aAlf9(6).Text.Trim & "'"
                Else
                    vFiltro = "Nombre='" & aAlf9(0).Text.Trim & "'"
                End If

                Dim vSQL As String = "select id from " & lsTablas(iClie99999).Tabla_Parseada & " where " & vFiltro
                vRegCli99999 = lsTablas(iClie99999).LeerRegistro_GetRow(vSQL)

                If IsNothing(vRegCli99999) = True Then
                    With vRegistroCliente99999
                        .NIF = aAlf9(6).Text.Trim
                        .Nombre = aAlf9(0).Text.Trim
                        .RazonSocial = aAlf9(1).Text
                        .Direccion = aAlf9(2).Text
                        .CP = aAlf9(3).Text
                        .Poblacion = aAlf9(4).Text
                        .Provincia = aAlf9(5).Text
                        .Telefono = aAlf9(7).Text
                    End With

                    fnINSERT_Cliente99999(vRegistroCliente99999)
                Else
                    Dim vSET As String = "Nif='" & aAlf9(6).Text.Trim & "'," &
                                             "Nombre='" & aAlf9(0).Text.Trim & "'," &
                                             "RazonSocial='" & aAlf9(1).Text & "'," &
                                             "Direccion='" & aAlf9(2).Text & "'," &
                                             "CP='" & aAlf9(3).Text & "'," &
                                             "Poblacion='" & aAlf9(4).Text & "'," &
                                             "Provincia='" & aAlf9(5).Text & "'," &
                                             "Telefono='" & aAlf9(7).Text & "'" &
                                     " WHERE " & vFiltro

                    fnUPDATE_Registro(iClie99999, vSET)
                End If

                vRegCli99999 = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando cliente 99999 o Plataforma][Codigo=" & aAlf(3).Text & "] - " & ex.ToString)
        End Try
        '==============================================================================================================

    End Function

    'Grabar línea
    '(Devuelve el ID de la línea)
    Sub fnGrabarLinea()
        Dim vReordena As Boolean = False
        Dim vExisteLinea As Boolean = False
        Dim vFinReordena As Integer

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

            vExisteLinea = lsTablas(iDOfe).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Sufijo='" & aAlf(2).Text & "' AND Linea=" & vNLinea)

            If vExisteLinea And vReordena Then 'REORDENAR LINEAS
                vFinReordena = Int(vNLinea / 100 + 1) * 100
                If lsTablas(iAuxOfeDet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iAuxOfeDet).Tabla_Parseada & " SET Linea=Linea+1 WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND Sufijo='" & aAlf(2).Text & "' AND Linea>=" & vNLinea & " AND Linea<" & vFinReordena) = False Then
                    MsgBox("Error al insertar línea: " & lsTablas(iAuxOfeDet).ErrorMsg, MsgBoxStyle.Critical)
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
                lsTablas(iDOfe).AddNew()
            Else
                lsTablas(iDOfe).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Sufijo='" & aAlf(2).Text & "' AND Linea=" & vNLinea)
            End If

            lsTablas(iDOfe).Fila("Serie") = aAlf(0).Text
            lsTablas(iDOfe).Fila("Numero") = vNumInterno
            lsTablas(iDOfe).Fila("Sufijo") = aAlf(2).Text
            lsTablas(iDOfe).Fila("Linea") = vNLinea
            lsTablas(iDOfe).Fila("Referencia") = CGrid.Text(sv.Value - 1, vCRef).ToString
            lsTablas(iDOfe).Fila("Descripcion") = CGrid.Text(sv.Value - 1, vCDes).ToString
            'lsTablas(iDOfe).Fila("C_V") = CGrid.Text(sv.Value - 1, vCV).ToString
            lsTablas(iDOfe).Fila("Unidades") = CGrid.Value(sv.Value - 1, vCCan).ToString
            lsTablas(iDOfe).Fila("Precio") = CGrid.Value(sv.Value - 1, vCPreV).ToString
            lsTablas(iDOfe).Fila("Dto") = CGrid.Value(sv.Value - 1, vCDt1).ToString
            lsTablas(iDOfe).Fila("Dto2") = CGrid.Value(sv.Value - 1, vCDt2).ToString
            lsTablas(iDOfe).Fila("Dto3") = CGrid.Value(sv.Value - 1, vCDt3).ToString
            lsTablas(iDOfe).Fila("Importe") = CGrid.Value(sv.Value - 1, vCNet).ToString
            lsTablas(iDOfe).Fila("ImpoLinea") = CGrid.Value(sv.Value - 1, vCImpl).ToString
            lsTablas(iDOfe).Fila("Aceptado") = fnLeerCheck(CGrid.Value(sv.Value - 1, vCheck).ToString)
            lsTablas(iDOfe).Fila("IVA") = CGrid.Value(sv.Value - 1, vCIVA)
            lsTablas(iDOfe).Fila("Etiqueta") = CGrid.Value(sv.Value - 1, vCEti)
            Grid.set_TextMatrix(sv.Value - 1, vCNLin, vNLinea)

            If vExisteLinea = False Then
                vPosition = lsTablas(iDOfe).Insert(True)
                Grid.set_TextMatrix(sv.Value - 1, vCId, vPosition)
            Else
                lsTablas(iDOfe).Update()
            End If

            If lsTablas(iDOfe).Status <> 0 Then
                vNLinea = 0
                sbERRORES(lsTablas(iDOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDOfe).Tabla & " grabado.", vCodOper, "[Oferta=" & aAlf(0).Text & "-" & aAlf(1).Text & "/" & aAlf(2).Text & "][Numero Interno=" & vNumInterno & "][vNLinea=" & vNLinea & "][Fecha=" & aFec(0).Text & "][Referemcia=" & CGrid.Text(sv.Value - 1, vCRef) & "][Descripción=" & CGrid.Text(sv.Value - 1, vCDes) & "][Unidades=" & CGrid.Value(sv.Value - 1, vCCan) & "][Precio=" & CGrid.Value(sv.Value - 1, vCPreV) & "][Dto=" & CGrid.Value(sv.Value - 1, vCDt1) & "][TotalLinea=" & CGrid.Value(sv.Value - 1, vCImpl) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Procedimientos"

    Private Sub sbActualizarNumerador()

        Try
            If vNumerador = aAlf(1).Text Then 'si el usuario pone un numerador inferior al propuesto, no se actualiza el numerador
                '---- ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO ---------------
                Do Until fnControlBloqueos(iNDoc, pnSerie.Tag) = False
                    'bloqueo
                Loop


                If lsTablas(iNDoc).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                vNumerador = (lsTablas(iNDoc).Fila("UltNumOferta") + 1).ToString.PadLeft(6, "0")
                    If aAlf(1).Text >= vNumerador Then 'si el numerador introducido por el usuario es mayor que el que toca, se pone actualiza el numerador con el introducido por el usuario
                        vNumerador = aAlf(1).Text
                    End If

                    '---- Comprobar si existe documento con el nuevo numerador --------------------
                    Do Until IsNothing(lsTablas(iCOfe).LeerRegistro_GetRow(lsTablas(iCOfe).Tabla_Parseada, "Serie='" & aAlf(0).Text & "' AND Numero='" & vNumerador & "'"))
                        vNumerador = vNumerador + 1
                    Loop
                    '------------------------------------------------------------------------------

                    lsTablas(iNDoc).Fila("UltNumOferta") = vNumerador
                    lsTablas(iNDoc).Update()
                    If lsTablas(iNDoc).Status <> 0 Then
                        sbERRORES(lsTablas(iNDoc), Name, "[Serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Else
                        aAlf(1).Text = vNumerador
                    End If
                Else
                    If lsTablas(iNDoc).Status <> 0 And lsTablas(iNDoc).Status <> 4 Then
                        sbERRORES(lsTablas(iNDoc), Name, "[Serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iCOfe).TotalRecords = 0 Then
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
                lsTablas(iCOfe).MoveLast()
            Else
                lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCOfe).MovePrevious()
            End If

            If lsTablas(iCOfe).Status <> 0 And lsTablas(iCOfe).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            '===========================================================================================================
            'COMPROBAR SITUACION
            '===========================================================================================================
            Select Case pnSituacion.Tag
                Case "A" 'ACEPTADA
                    MsgBox("No se puede borrar una oferta 'ACEPTADA'.", MsgBoxStyle.Information)
                    aAlf(3).Focus()
                    Exit Sub

                Case "R" 'RECHAZADA
                    MsgBox("No se puede borrar una oferta 'RECHAZADA'.", MsgBoxStyle.Information)
                    aAlf(3).Focus()
                    Exit Sub
            End Select
            '===========================================================================================================

            If fnMira_Acceso(eTipoAcceso.Borrado, 2, 1) = False Then
                aAlf(3).Focus()
                Exit Sub
            End If

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(3).Focus()
                Exit Sub
            End If

            lsTablas(iCOfe).MoveFrist()
            lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iCOfe).Delete()

            If lsTablas(iCOfe).Status <> 0 Then
                sbERRORES(lsTablas(iCOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCOfe).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Sufijo=" & aAlf(2).Text & "]")
                'Eliminar líneas
                If lsTablas(iDOfe).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDOfe).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' AND Sufijo='" & aAlf(2).Text & "'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDOfe).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Sufijo=" & aAlf(2).Text & "]")
                End If
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Sub sbCalcula_Total_Oferta()
        Dim vSelecCodIVA As String = "isnull((select codigo FROM " & lsTablas(iIVA).Tabla_Parseada & " where IVA=d.IVA),0) as CodIVA"
        Dim vSQL As String = ""
        Dim vTotalNeto As Double = 0
        Dim vImpDto As Double = 0
        Dim vTotalRes As Double = 0
        Dim vTotalAcumula As Double = 0
        Dim vBase(3) As Double
        Dim vImpIVA As Double = 0 'auxiliar para calcular importe IVA
        Dim vImpREC As Double = 0 'auxiliar para calcular importe REC
        Dim vImpDtoIVA1 As Double = 0
        Dim vImpDtoIVA2 As Double = 0
        Dim vImpDtoIVA3 As Double = 0
        Dim vTotalDocumento As Double = 0

        '---- Calcular total residuos --------------------------
        Try

            SumaReciclaje = 0
            SumaAcumulado = 0
            vVaciaReciclaje = True

            If vExentoReciclaje = False Then
                For i = 1 To sv.Maximum - 1
                    If fnLeft(CGrid.GridATexto(i, vCRef), 1) <> "." Then
                        '  Busco el reciclaje
                        If fnLeft(CGrid.GridATexto(i, vCRef).ToUpper, 1) <> "." And fnLeft(CGrid.GridATexto(i, vCRef).ToUpper, 2) <> "NR" And fnLeft(CGrid.GridATexto(i, vCRef).ToUpper, 4) <> "NRSC" Then
                            If Idx <> 0 Then
                                vRegResiduos = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & CGrid.Text(i, vCRef) & "'")
                                If IsNothing(vRegResiduos) = False Then
                                    If vRegResiduos("Reciclaje").ToString.Trim <> "" Or vRegResiduos("Acumula").ToString.Trim <> "" Then
                                        SbCalcula_Residuos(CGrid.Value(i, vCCan), PuntoVerde, vRegResiduos("Reciclaje"), vRegResiduos("Acumula"), 0, True, True, vVaciaReciclaje)
                                        vVaciaReciclaje = False
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next i
            End If

            vTotalRes = SumaReciclaje
            vTotalAcumula = SumaAcumulado

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        '-------------------------------------------------------



        '---- Limpiar Grid IVAS ----
        For f As Short = 1 To 3
            For c As Short = 0 To 4
                GridIVA.set_TextMatrix(f, c, "")
            Next
        Next
        '---------------------------                        


        'vSQL = "select isnull(SUM(ImpoLinea),0) as TotalLin, IVA, " & vSelecCodIVA & " FROM " & lsTablas(iDOfe).Tabla_Parseada & " d WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' and sufijo='" & aAlf(2).Text & "' and referencia<>'.' GROUP BY IVA ORDER BY IVA DESC"
        vSQL = "select isnull(SUM(ImpoLinea),0) as TotalLin, IVA FROM " & lsTablas(iDOfe).Tabla_Parseada & " d WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & vNumInterno & "' and sufijo='" & aAlf(2).Text & "' and referencia<>'.' GROUP BY IVA ORDER BY IVA DESC"
        lsTablas(iDOfe).Lector_Cargar(vSQL)

        Try

            Do Until lsTablas(iDOfe).Lector.Read = False
                vTotalNeto = vTotalNeto + lsTablas(iDOfe).Lector("TotalLin")


                If aAlf(11).Text = "0" Then 'exento IVA
                    '*vTotalDocumento = vTotalNeto + aNum(3).Value + aNum(2).Value + vTotalRes + vTotalAcumula
                    vTotalDocumento = vTotalNeto + aNum(2).Value + vTotalRes + vTotalAcumula
                Else
                    For i As Short = 1 To 3
                        '---- sumar portes y residuos a la base más alta -----
                        If i = 1 Then
                            If aNum(2).Value + vTotalRes + vTotalAcumula <> 0 Then 'portes + total residuos
                                vBase(i) = aNum(2).Value + vTotalRes + vTotalAcumula
                            End If
                        End If
                        '-----------------------------------------------------

                        If vPIVA(i) = lsTablas(iDOfe).Lector("IVA") Then '%iva
                            vBase(i) = vBase(i) + lsTablas(iDOfe).Lector("TotalLin")
                        End If
                    Next
                End If
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iDOfe).Lector_Cerrar()



        Try
            '============================================================================================
            'Calcular importe Descuento 
            '============================================================================================
            If aNum(1).Value <> 0 Then
                vImpDto = fnCalculoDecimales(vTotalNeto * (aNum(1).Value / 100), 2)

                If aAlf(11).Text = "0" Then 'exento IVA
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
            If aAlf(11).Text <> "0" Then 'exento IVA
                For i As Short = 1 To 3
                    vImpIVA = 0 : vImpREC = 0
                    If vBase(i) <> 0 Then
                        GridIVA.set_TextMatrix(i, 0, Format(vBase(i), "#,##0.00")) 'base
                        GridIVA.set_TextMatrix(i, 1, Format(vPIVA(i), "0.00")) '%IVA
                        vImpIVA = (vBase(i) * vPIVA(i)) / 100
                        GridIVA.set_TextMatrix(i, 2, Format(vImpIVA, "#,##0.00")) 'Cuota IVA

                        If aAlf(11).Text = "S" Then 'Recargo
                            GridIVA.set_TextMatrix(i, 3, Format(vPREC(i), "0.00")) '%Rec
                            vImpREC = (vBase(i) * vPREC(i)) / 100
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

            aNum(5).Value = vTotalNeto
            aNum(18).Value = vImpDto
            aNum(3).Value = vTotalRes
            aNum(4).Value = vTotalAcumula
            aNum(6).Value = vTotalDocumento

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCargarIVAS(pFecha As String)
        Dim i As Short = 1

        Try

            If vFecAnt(1) < fnValidaFecha(pFecha, SentidoFecha.F_Grabar) Then 'IVAS actuales                
                '---- CARGAR IVAS ACTUALES ------------------------
                fnAbreTablaAux(iAux1, iIVA, Me.Name)
                'lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "", "IVA DESC") 
                lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "Pais='ES'", "IVA DESC") ' Eduardo. Por defecto las ofertas van todas con pais España
                Do Until lsTablas(iAux1).Lector.Read = False
                    vIVA(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("iva")
                    vREC(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("rec")

                    vPIVA(i) = lsTablas(iAux1).Lector("iva") '#paco#
                    vPREC(i) = lsTablas(iAux1).Lector("rec") '#paco#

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

    Private Sub sbCargarIVAS_Anteriores()
        Dim i As Short = 1
        Try

            '---- cargar IVAS anteriores -----
            '*lsTablas(iIVAa).Lector_Cargar("*", lsTablas(iIVAa).Tabla, "", "IVA DESC")
            lsTablas(iIVAa).Lector_Cargar("*", lsTablas(iIVAa).Tabla, "Pais='ES'", "IVA DESC") ' Eduardo. Por defecto la Ofertas van todas con Pais España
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

    Sub sbCarga_Totales()

        Try

            If vTextoMoneda = "" Then vTextoMoneda = "€"

            If Cargatotales Then
                If aNum(6).Value <> 0 Then vTexto = vTextoMoneda + " " + fNcBlancos(aNum(6).Value, "#,##0.00") Else vTexto = ""
                vVariableImpresion = vVariableImpresion + vTexto + "|"
                Cargatotales = False
            Else
                vTexto = "" : vVariableImpresion = vVariableImpresion + vTexto + "|"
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
            CGrid.CtrlCheck = aChk
            'CGrid.CtrlFecha = aFecG

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0
            CGrid.PrimerCheck = 0
            'CGrid.PrimerFecha = 0

            Dim vNLineas As Integer = Int((pnMedio.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                     1          2      3      4      5       6       7       8       9      10   11  12   
            'CGrid.Titulos = "Referencia|Descripción|P.|Cantidad|Precio| %Dt.1 | %Dt.2 | %Dt.3 |Importe|Total| A |Eti.|%IVA |NLinea|Id"
            CGrid.Titulos = "Referencia|Descripción|Cantidad|Precio| %Dt.1 | %Dt.2 | %Dt.3 |Importe|Total| A |Eti.|%IVA |NLinea|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                                              1                        2 3 4 5 6 7 8 9 0 1 2 
            CGrid.NumCar = vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "3509090505050909010205"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2                        3                                 4                                       5 6 7                     8                                                  9                             0 1 2
            CGrid.Decimales = "0015" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0") & "020202" & vDecimales.Venta.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0") & "000002"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789012
            CGrid.Alinear = "001111111212"
            CGrid.AlinearCab = "222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789012
            CGrid.TipoCampo = "AANNNNNNNCNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 14
            CGrid.ColInvisible = 2

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCheck, ImageList1)

            aNum(16).NumDecimales = vDecimales.Costo.ToString
            aNum(17).NumDecimales = vDecimales.Venta.ToString
            aNum(18).NumDecimales = vDecimales.Unidades.ToString
            aNum(20).NumDecimales = vDecimales.Costo.ToString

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
            CGridUP.Tabla = GridUP
            CGridUP.Forma = Me
            CGridUP.NumLineas = 3

            ' Titulos: Cabeceras de la Grid            
            '                      0       1     2    3     
            'CGridUP.Titulos = "Nº Oferta|Fecha|P.|%Dto.|Precio"
            CGridUP.Titulos = "Nº Oferta|Fecha|%Dto.|Precio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2  3  
            CGridUP.NumCar = "013010006010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2                       3
            CGridUP.Decimales = "000002" & vDecimales.Venta.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridUP.Alinear = "0211"
            CGridUP.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridUP.TipoCampo = "AANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridUP.NumCol = 4
            CGridUP.ColInvisible = 0

            CGridUP.Config_Grid()

            GridUP.ExtendLastCol = False
            GridUP.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_UltimosPreciosVenta()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridUPV)
            CGridUPV.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridUPV.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridUPV.MostrarCeroEnColumnas = ""
            CGridUPV.Tabla = GridUPV
            CGridUPV.Forma = Me
            CGridUPV.NumLineas = 3

            ' Titulos: Cabeceras de la Grid            
            '                     0      1     2     3
            CGridUPV.Titulos = "Nº Doc|Fecha|%Dto.|Precio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3
            CGridUPV.NumCar = "012010006013"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2                     3
            CGridUPV.Decimales = "000002" & vDecimales.Venta.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   0123
            CGridUPV.Alinear = "0211"
            CGridUPV.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     0123
            CGridUPV.TipoCampo = "AANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridUPV.NumCol = 4
            CGridUPV.ColInvisible = 0

            CGridUPV.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            For i As Integer = 0 To GridUPV.Cols - 1
                vAncho = vAncho + GridUPV.get_ColWidth(i)
            Next

            If vConfig.UltimosPrecios > CGridUPV.NumLineas Then 'Controlar scroll
                vAncho = vAncho + 18
            End If
            'GridUP.Width = vAncho + 2
            GridUPV.ExtendLastCol = False
            '-----------------------------------------------------------

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'Copiar oferta a nuevo Sufijo 
    Private Sub sbCopiarOferta(pSufijo As String)
        Dim vSQLInsert As String = ""

        Try

            '============================================================================================
            'COPIAR CABECERA
            '============================================================================================

            vSQLInsert = "insert into " & lsTablas(iCOfe).Tabla_Parseada & " (serie," &
                                                                             "numero," &
                                                                             "sufijo," &
                                                                             "fecha," &
                                                                             "situacion," &
                                                                             "FechaSituacion," &
                                                                             "cliente," &
                                                                             "IdDirEnvio," &
                                                                             "Tramitado_Por," &
                                                                             "Referencia," &
                                                                             "Departamento," &
                                                                             "Atencion," &
                                                                             "plazoEntrega," &
                                                                             "plazoValidez," &
                                                                             "Lugar_destino," &
                                                                             "MedioEnvio," &
                                                                             "Centro," &
                                                                             "TipoPortes," &
                                                                             "FormaPago," &
                                                                             "Observaciones," &
                                                                             "Reciclaje," &
                                                                             "Acumulado," &
                                                                             "TotalNeto," &
                                                                             "Dto," &
                                                                             "Imp_Dto," &
                                                                             "Portes," &
                                                                            "Total, " &
                                                                            "Rec, " &
                                                                            "NombreCli, " &
                                                                            "RazonCli, " &
                                                                            "DireccionCli, " &
                                                                            "CPCli, " &
                                                                            "PoblacionCli, " &
                                                                            "ProvinciaCli, " &
                                                                            "NIFCli, " &
                                                                            "Notas) " &
                                                                    "(SELECT serie," &
                                                                             "numero," &
                                                                             "right('00' + ltrim(sufijo+1),2)," &
                                                                             "fecha," &
                                                                             "'P' as situacion ," &
                                                                             "'0' as FechaSituacion," &
                                                                             "cliente," &
                                                                             "IdDirEnvio," &
                                                                             "Tramitado_Por," &
                                                                             "Referencia," &
                                                                             "Departamento," &
                                                                             "Atencion," &
                                                                             "plazoEntrega," &
                                                                             "plazoValidez," &
                                                                             "Lugar_destino," &
                                                                             "MedioEnvio," &
                                                                             "Centro," &
                                                                             "TipoPortes," &
                                                                             "FormaPago," &
                                                                             "Observaciones," &
                                                                             "Reciclaje," &
                                                                             "Acumulado," &
                                                                             "TotalNeto," &
                                                                             "Dto," &
                                                                             "Imp_Dto," &
                                                                             "Portes," &
                                                                             "Total, " &
                                                                             "Rec, " &
                                                                            "NombreCli, " &
                                                                            "RazonCli, " &
                                                                            "DireccionCli, " &
                                                                            "CPCli, " &
                                                                            "PoblacionCli, " &
                                                                            "ProvinciaCli, " &
                                                                            "NIFCli, " &
                                                                             "Notas " &
                                                                     "FROM " & lsTablas(iCOfe).Tabla_Parseada & " where Serie='" & aAlf(0).Text & "' and numero='" & aAlf(1).Text & "' and sufijo='" & pSufijo & "')"
            If lsTablas(iCOfe).Ejecuta_SQL_Conexion(vSQLInsert) = False Then
                sbERRORES(lsTablas(iCOfe), Name, "[Serie=" & aAlf(0).Text & "][numero=" & aAlf(1).Text & "][sufijo=" & pSufijo & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '============================================================================================

            '============================================================================================
            'COPIAR DETALLE
            '============================================================================================
            vSQLInsert = "insert into " & lsTablas(iDOfe).Tabla_Parseada & " (serie," &
                                                                             "numero," &
                                                                             "sufijo," &
                                                                             "linea," &
                                                                             "referencia," &
                                                                             "descripcion," &
                                                                             "C_V," &
                                                                             "Unidades," &
                                                                             "Precio," &
                                                                             "Dto," &
                                                                             "Dto2," &
                                                                             "Dto3," &
                                                                             "Importe," &
                                                                             "ImpoLinea," &
                                                                             "Aceptado," &
                                                                             "Iva," &
                                                                             "Etiqueta) " &
                                                                     "(SELECT serie," &
                                                                             "numero," &
                                                                             "right('00' + ltrim(sufijo+1),2)," &
                                                                             "linea," &
                                                                             "referencia," &
                                                                             "descripcion," &
                                                                             "C_V," &
                                                                             "Unidades," &
                                                                             "Precio," &
                                                                             "Dto," &
                                                                             "Dto2," &
                                                                             "Dto3," &
                                                                             "Importe," &
                                                                             "ImpoLinea," &
                                                                             "'0' as Aceptado," &
                                                                             "Iva," &
                                                                             "Etiqueta " &
                                                         "FROM " & lsTablas(iDOfe).Tabla_Parseada & " where Serie='" & aAlf(0).Text & "' and numero='" & aAlf(1).Text & "' and sufijo='" & pSufijo & "')"
            If lsTablas(iDOfe).Ejecuta_SQL_Conexion(vSQLInsert) = False Then
                sbERRORES(lsTablas(iDOfe), Name, "[Serie=" & aAlf(0).Text & "][numero=" & aAlf(1).Text & "][sufijo=" & pSufijo & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '============================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Serie=" & aAlf(0).Text & "][numero=" & aAlf(1).Text & "][sufijo=" & pSufijo & "]")
        End Try

    End Sub

    Private Sub sbEnviarEmail()

        Try

            sbImprimirOferta(True)

            With vRegInternet
                .Para = ""
                .CC = ""
                .CCO = ""
                .Asunto = vCorreo.DatosEnvioOfertas.Asunto

                If vCorreo.DatosEnvioOfertas.NumeroEnAsunto = True Then
                    .Asunto = .Asunto & aAlf(0).Text & "/" & aAlf(1).Text & "-" & aAlf(2).Text
                End If

                .Mensaje = vCorreo.DatosEnvioOfertas.Mensaje
                .Adjuntar = vNombreDoc & ".pdf"
            End With

            vIdxTablaBusca = iCli 'indice de tabla para la busqueda de destinatarios
            vEnvioEmail = "C"
            AbreForm(frmEnvioEmail, True, Me)
            frmEnvioEmail.Dispose()

            If vTraspasa = "OK" Then 'enviado correctamente
                vTraspasa = ""
                sbGrabarEnvioEmail("O", aAlf(0).Text & "/" & aAlf(1).Text & "-" & aAlf(2).Text, aAlf(3).Text, vRegInternet.Para, vRegInternet.CC, vRegInternet.CCO)
            End If
            vEnvioEmail = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        Try

            If aAlf(0).Tag.ToString = "" Then aAlf(0).Focus() : Exit Sub

            If TabDatos.SelectedIndex = 1 Then TabDatos.SelectTab(0)



            If fnMira_Acceso(eTipoAcceso.Modificacion, 2, 1) = False Then
                aAlf(3).Focus()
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

            sbCalcula_Total_Oferta()

            '===========================================================================================================
            'COMPROBAR SITUACION
            '===========================================================================================================
            If pnSituacion.Tag = "P" Or pnSituacion.Tag = "" Then

                fnGrabarCabecera(True)

                '===========================================================================================================
                'GRABAR ARCHIVO DOCUMENTAL
                '===========================================================================================================
                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                    Dim vTiempoDoc As Single = 0

                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL, aNum(0).Value) = True Then

                        'sbMostrarMensaje("Archivo Documental", "Generando Archivo Documental") '#borrar# - 22/08/2019
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Generando archivo documental...")

                        sbImprimirOferta(True)

                        '---- Comprobar si ya esta generado el archivo -------------------------
                        Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                            Threading.Thread.Sleep(1000)
                            vTiempoDoc = vTiempoDoc + 1
                        Loop
                        '-----------------------------------------------------------------------

                        Try
                            IO.File.Copy(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", vRutaArchivoDocumental.Ofertas & "\" & vNombreDoc & ".pdf", True)
                        Catch ex As Exception
                            sbOnERROR(Name, ex.ToString)
                        End Try

                        IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

                        sbGraba_Gestion_Documental(aAlf(3).Text, pnDesCliente.Text, "OF", fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), vNombreDoc, "Oferta")

                        'sbOcultarMensaje(Me) '#borrar# - 22/08/2019
                        sbMostrarMensaje(eTipoMensaje.Info, False)
                    End If
                End If
            Else
                MsgBox("La oferta ya está Aceptada/Rechazada." & vbCrLf & "No se puede modificar.", MsgBoxStyle.Information)

                lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))

                sbLeerCabecera()
            End If
            '===========================================================================================================



            '===========================================================================================================
            'IMPRIMIR DOCUMENTO
            '===========================================================================================================
            If MsgBox("¿Imprimir documento?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If fnDialogoSeleccionaImpresora(2, 1, , aNum(0).Value) = True Then
                    sbImprimirOferta()
                End If
            End If
            '===========================================================================================================

            '===========================================================================================================
            'ENVIAR POR E-MAIL
            '===========================================================================================================
            If vValorEnvio.Items(aCbo(0).SelectedIndex) = "E" Then
                If MsgBox("¿Enviar documento por E-mail?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                        sbEnviarEmail()
                    End If
                End If
            End If
            '===========================================================================================================

            '===========================================================================================================
            'Imprime Etiiquetas
            '===========================================================================================================
            If Etiquetas.Checked = True Then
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

    Private Sub sbImprimirOferta(Optional vEmail As Boolean = False)

        Try
            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            Dim print As New Informes.Impresos.clsImprimir()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            If vEmail = False Then
                print.CargaImpreso(strDocumentos.DOC_OFERTA, False)
            Else
                print.CargaImpreso(strDocumentos.DOC_OFERTA_EMAIL, False)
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
                End If
                '=========================================================================================



                '=========================================================================================
                'DATOS CLIENTE
                '=========================================================================================
                'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono|Persona Contacto|Nº Oferta Cliente
                'If aAlf(3).Text <> "99999" Then
                '    vVariableImpresion = aAlf(3).Text & "|" & vRegCli("NombreComercial") & "|" & vRegCli("RazonSocial") & "|" & vRegCli("Direccion") & "|" & vRegCli("CP") & "|" & vRegCli("Poblacion") & "|" & vRegCli("Provincia") & "|" & vRegCli("NIF") & "|" & vRegCli("Telefono") & "|" & aAlf(5).Text & "|" & aAlf(6).Text
                '    print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                'Else
                '    vVariableImpresion = aAlf(3).Text & "|" & aAlf9(0).Text & "|" & aAlf9(1).Text & "|" & aAlf9(2).Text & "|" & aAlf9(3).Text & "|" & aAlf9(4).Text & "|" & aAlf9(5).Text & "|" & aAlf9(6).Text & "||" & aAlf(5).Text & "|" & aAlf(6).Text
                '    print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                'End If

                If vRegCli("Plataforma") = False Then
                    vVariableImpresion = aAlf(3).Text & "|" & vRegCli("NombreComercial") & "|" & vRegCli("RazonSocial") & "|" & vRegCli("Direccion") & "|" & vRegCli("CP") & "|" & vRegCli("Poblacion") & "|" & vRegCli("Provincia") & "|" & vRegCli("NIF") & "|" & vRegCli("Telefono") & "|" & vRegCli("Telefono") & "|" & aAlf(5).Text & "|" & aAlf(6).Text
                    print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                Else
                    vVariableImpresion = aAlf(3).Text & "|" & aAlf9(0).Text & "|" & aAlf9(1).Text & "|" & aAlf9(2).Text & "|" & aAlf9(3).Text & "|" & aAlf9(4).Text & "|" & aAlf9(5).Text & "|" & aAlf9(6).Text & "|" & aAlf9(7).Text & "|" & aAlf(5).Text & "|" & aAlf(6).Text
                    print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                End If
                '=========================================================================================



                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                'Documento|Fecha|Nº Oferta|Gestor|Referencia|Departamento|A la Atencion|Plazo Entrega|Plazo Validez|Lugar Destino|Forma de Pago|Observaciones
                vVariableImpresion = "OFERTA|" & aFec(0).Text & "|" & aAlf(0).Text & "/" & aAlf(1).Text & "-" & aAlf(2).Text

                If aAlf(4).Text = "" Then 'Gestor
                    vVariableImpresion = vVariableImpresion & "|"
                Else
                    vVariableImpresion = vVariableImpresion & "|" & aAlf(4).Text & "-" & pnDesGestor.Text
                End If

                vVariableImpresion = vVariableImpresion & "|" & aAlf(5).Text & "|" & aAlf(6).Text & "|" & aAlf(7).Text & "|" & aAlf(9).Text & "|" & aAlf(8).Text & "|" & aAlf(10).Text & "|" & aMul(0).Text & "|" & aMul(1).Text

                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DETALLE
                '=========================================================================================
                'Posi|Referencia|Descripcion|Unidades|Kg|Precio|%Dto|Importe línea|iva 

                vPosi = 0

                For i As Integer = 1 To sv.Maximum - 1

                    ReDim TablaDividir(0 To 0)

                    If CGrid.Text(i, vCRef) <> "." Then
                        vPosi = vPosi + 1
                        vVariableImpresion = vPosi.ToString.PadLeft(3, "0")
                    End If

                    If CGrid.Text(i, vCRef) = "." Then
                        vVariableImpresion = "||" & CGrid.Text(i, vCDes) & "||||||"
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
                            End If
                        End If
                    End If


                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCCan) 'Cantidad

                    If Preciounitario.Checked = True Then
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPreV) & "|||||"  'Precio|%Dto|Importe|TotalLinea
                    Else
                        'If CGrid.Text(i, vCV) = "V" Then
                        '    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPreV) & "|" & CGrid.Text(i, vCDt1) & "|" & CGrid.Text(i, vCDt2) & "|" & CGrid.Text(i, vCDt3) & "|" & CGrid.Text(i, vCNet) & "|" & CGrid.Text(i, vCImpl)  'Precio|%Dto|Importe|TotalLinea
                        'Else
                        '    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPreV) & "||||" & CGrid.Text(i, vCNet) & "|" & CGrid.Text(i, vCImpl)  'Precio|%Dto1|%Dto2|%Dto3|Importe|TotalLinea
                        'End If
                        vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCPreV) & "|" & CGrid.Text(i, vCDt1) & "|" & CGrid.Text(i, vCDt2) & "|" & CGrid.Text(i, vCDt3) & "|" & CGrid.Text(i, vCNet) & "|" & CGrid.Text(i, vCImpl)  'Precio|%Dto|Importe|TotalLinea
                    End If

                    vVariableImpresion = vVariableImpresion & "|" & CGrid.Text(i, vCIVA) '%IVA

                    print.ImprimeGrupo("Detalle", vVariableImpresion)

                    For J = 1 To UBound(TablaDividir)
                        vVariableImpresion = "||" & TablaDividir(J) & "||||||"
                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                    Next J
                Next

                '=========================================================================================
                ' Miro  si tiene punto Verde
                Dim vSalto As Boolean = True
                For j = 0 To UBound(PuntoVerde)
                    If PuntoVerde(j).Unidades <> 0 Then
                        If vSalto = True Then
                            vVariableImpresion = "|||||||"
                            print.ImprimeGrupo("Detalle", vVariableImpresion)
                            vSalto = False
                        End If
                        vVariableImpresion = "||"
                        vVariableImpresion = vVariableImpresion + PuntoVerde(j).Descripcion + "|"
                        If PuntoVerde(j).Unidades <> 0 Then vTexto = Format(PuntoVerde(j).Unidades, "#,##0." & StrDup(vDecimales.Unidades, "0")) Else vTexto = ""
                        vVariableImpresion = vVariableImpresion + vTexto + "|"
                        If PuntoVerde(j).Precio <> 0 Then vTexto = Format(PuntoVerde(j).Precio, "#,##0." & StrDup(vDecimales.Venta, "0")) Else vTexto = ""
                        vVariableImpresion = vVariableImpresion + vTexto + "|"
                        vVariableImpresion = vVariableImpresion + "||||" '%Dt1|%Dt2|%Dt3|Importe
                        If PuntoVerde(j).ImporteTipo <> 0 Then vTexto = Format(PuntoVerde(j).ImporteTipo, "#,##0." & StrDup(vDecimales.TotLineaVenta, "0")) Else vTexto = ""
                        vVariableImpresion = vVariableImpresion + vTexto 'Total linea
                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                    End If
                Next j


                '=========================================================================================
                'IMPORTES
                '=========================================================================================
                'Total Neto|Reciclajes|%Dto|Importe Dto|Portes|Base Imp|IVA|ImpIVA|%Rec|Imp.Rec|Total Oferta
                Cargatotales = True
                ImpoResiduos = aNum(3).Value + aNum(4).Value
                If ImpoResiduos <> 0 Then vTexto = Format(ImpoResiduos, "#,##0." & StrDup(aNum(3).NumDecimales, "0")) Else vTexto = ""

                vVariableImpresion = aNum(5).Text & "|" & vTexto & "|" & aNum(1).Text & "|" & aNum(18).Text & "|" & aNum(2).Text & "|"

                If aAlf(11).Text = "0" Then 'exento iva
                    vVariableImpresion = vVariableImpresion + "|||||"
                    ' Totales
                    sbCarga_Totales()
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                Else
                    '---- 1ª Base ---------------
                    If GridIVA.get_ValueMatrix(1, 0) <> 0 Then
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 0), "#,##0.00") + "|"
                        ' % Iva
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 1), "##0.00") + "|"
                        ' Importe Iva
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 2), "#,##0.00") + "|"
                        ' % Recargo
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 3), "##0.00") + "|"
                        ' Importe Recargo
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(1, 4), "#,##0.00") + "|"
                        ' Totales
                        sbCarga_Totales()
                        print.ImprimeGrupo("Importes", vVariableImpresion)
                    End If
                    ' Compruebo que se puso el total
                    If Cargatotales = False Then vVariableImpresion = "||||||||"
                    '----------------------------------

                    '---- 2ª Base ------------------------
                    If GridIVA.get_ValueMatrix(2, 0) <> 0 Then
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(2, 0), "#,##0.00") + "|"
                        ' % Iva
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(2, 1), "##0.00") + "|"
                        ' Importe Iva
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(2, 2), "#,##0.00") + "|"
                        ' % Recargo
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(2, 3), "##0.00") + "|"
                        ' Importe Recargo
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(2, 4), "#,##0.00") + "|"
                        ' Totales
                        sbCarga_Totales()
                        print.ImprimeGrupo("Importes", vVariableImpresion)
                    End If
                    ' Compruebo que se puso el total
                    If Cargatotales = False Then vVariableImpresion = "||||||||"
                    '----------------------------------------

                    '---- 3ª Base ----------------------------
                    If GridIVA.get_ValueMatrix(3, 0) <> 0 Then
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(3, 0), "#,##0.00") + "|"
                        ' % Iva
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(3, 1), "##0.00") + "|"
                        ' Importe Iva
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(3, 2), "#,##0.00") + "|"
                        ' % Recargo
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(3, 3), "##0.00") + "|"
                        ' Importe Recargo
                        vVariableImpresion = vVariableImpresion + fNcBlancos(GridIVA.get_ValueMatrix(3, 4), "#,##0.00") + "|"
                        ' Totales
                        sbCarga_Totales()
                        print.ImprimeGrupo("Importes", vVariableImpresion)
                    End If
                    '------------------------------------------

                    '---- Imprimo cuando no tiene Ivas --------------------
                    If GridIVA.get_ValueMatrix(1, 0) + GridIVA.get_ValueMatrix(2, 0) + GridIVA.get_ValueMatrix(3, 0) = 0 Then
                        vVariableImpresion = vVariableImpresion + "|||||||||||||"
                        ' Totales
                        sbCarga_Totales()
                        print.ImprimeGrupo("Importes", vVariableImpresion)
                    End If
                    '------------------------------------------------------
                End If

                'print.ImprimeGrupo("Importes", vVariableImpresion)
                '=========================================================================================

                If c > 1 Then
                    print.EsCopia = True
                Else
                    print.EsCopia = False
                End If

                '--- estas dos lineas antes de imprimir el documento ---------------
                print.DocumentName = "O-" & aAlf(0).Text & "-" & aAlf(1).Text & "-" & aAlf(2).Text
                vNombreDoc = print.DocumentName
                '-------------------------------------------------------------------

                print.Imprimiendo()
                print.m_PrintDocument.Print()
                print.NuevoDocumento()

            Next c

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLeerCabecera()

        Try
            aAlf(0).Tag = lsTablas(iCOfe).Fila("ID").ToString
            aAlf(0).Text = lsTablas(iCOfe).Fila("Serie").ToString
            aAlf(1).Text = lsTablas(iCOfe).Fila("Numero").ToString
            vNumInterno = aAlf(1).Text
            aAlf(2).Text = lsTablas(iCOfe).Fila("Sufijo").ToString
            Centro.Text = lsTablas(iCOfe).Fila("Centro")
            aFec(0).Text = fnValidaFecha(lsTablas(iCOfe).Fila("Fecha"), SentidoFecha.F_Leer).ToString
            If lsTablas(iNDoc).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                pnSerie.Text = lsTablas(iNDoc).Fila("Letra")
            End If
            aAlf(11).Text = lsTablas(iCOfe).Fila("rec")

            sbCargarIVAS(aFec(0).Text)

            Select Case lsTablas(iCOfe).Fila("Situacion").ToString
                Case "P" 'PENDIENTE
                    pnFechaSit.Visible = False
                    pnFechaSit.Text = ""
                    pnSituacion.ForeColor = Color.Black
                    pnSituacion.Texto = "PENDIENTE"
                    pnSituacion.Tag = "P"
                    aBtn(1).Visible = True
                    aBtn(2).Visible = True

                Case "A" 'ACEPTADA
                    pnFechaSit.Visible = True
                    pnFechaSit.Text = fnValidaFecha(lsTablas(iCOfe).Fila("FechaSituacion"), SentidoFecha.F_Leer).ToString
                    pnSituacion.ForeColor = Color.Green
                    pnSituacion.Texto = "ACEPTADA"
                    pnSituacion.Tag = "A"
                    aBtn(1).Visible = False
                    aBtn(2).Visible = False

                Case "R" 'RECHAZADA
                    pnFechaSit.Visible = True
                    pnFechaSit.Text = fnValidaFecha(lsTablas(iCOfe).Fila("FechaSituacion"), SentidoFecha.F_Leer).ToString
                    pnSituacion.ForeColor = Color.FromArgb(192, 0, 0)
                    pnSituacion.Texto = "RECHAZADA"
                    pnSituacion.Tag = "R"
                    aBtn(1).Visible = False
                    aBtn(2).Visible = False
            End Select


            btnOpciones_09.Tag = ""
            If btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            btnOpciones_10.Tag = ""
            If btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red Then btnOpciones_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            Notas.Tag = lsTablas(iCOfe).Fila("Notas").ToString.Trim
            If Notas.Tag <> "" Then
                Notas.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                Notas.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            Notas.Refresh()


            aAlf(3).Text = lsTablas(iCOfe).Fila("Cliente").ToString
            ImprimirReferenciaCliente = False
            vExentoReciclaje = False

            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & aAlf(3).Text & "'")
            If IsNothing(vRegCli) = False Then
                VCodigoEmail = aAlf(3).Text
                vEmailCliente = vRegCli("Email")
                pnDesCliente.Text = vRegCli("NombreComercial")
                ImprimirReferenciaCliente = vRegCli("Ref_Propia")
                aAlf(3).Tag = vRegCli("Id")
                vExentoReciclaje = vRegCli("ExentoReciclaje")

                Leer_Notas_Avisos()


                '==========================================================================================
                'Leer direccion de Factura 
                '==========================================================================================
                If lsTablas(iDir).GetEqual("Cliente='" & aAlf(3).Text & "' AND Tipo='F'") = True Then
                    pnDirFactura.Text = lsTablas(iDir).Fila("Direccion").ToString.Trim
                    If pnDirFactura.Text <> "" Then
                        If lsTablas(iDir).Fila("Poblacion").ToString.Trim <> "" Then
                            pnDirFactura.Text = pnDirFactura.Text & " - " & lsTablas(iDir).Fila("Poblacion").ToString.Trim
                        End If
                    Else
                        pnDirFactura.Text = lsTablas(iDir).Fila("Poblacion").ToString.Trim
                    End If
                Else 'direccion principal
                    pnDirFactura.Text = vRegCli("Direccion").ToString.Trim
                    If pnDirFactura.Text <> "" Then
                        If vRegCli("Poblacion").ToString.Trim <> "" Then
                            pnDirFactura.Text = pnDirFactura.Text & " - " & vRegCli("Poblacion").ToString.Trim
                        End If
                    Else
                        pnDirFactura.Text = vRegCli("Poblacion").ToString.Trim
                    End If
                End If
                '==========================================================================================
            Else
                pnDesCliente.Text = "*** CLIENTE NO EXISTE ***"
            End If

            'If aAlf(3).Text = "99999" Then
            '    For i As Integer = 0 To aAlf9.Count - 1
            '        aAlf9(i).Text = ""
            '    Next
            '    If lsTablas(iOfe99999).GetEqual("IdOferta='" & aAlf(0).Tag & "'") = True Then
            '        aAlf9(0).Text = lsTablas(iOfe99999).Fila("Nombre")
            '        aAlf9(1).Text = lsTablas(iOfe99999).Fila("RazonSocial")
            '        aAlf9(2).Text = lsTablas(iOfe99999).Fila("Direccion")
            '        aAlf9(3).Text = lsTablas(iOfe99999).Fila("CP")
            '        aAlf9(4).Text = lsTablas(iOfe99999).Fila("Poblacion")
            '        aAlf9(5).Text = lsTablas(iOfe99999).Fila("Provincia")
            '        aAlf9(6).Text = lsTablas(iOfe99999).Fila("NIF")
            '    End If
            'End If

            aAlf9(0).Text = lsTablas(iCOfe).Fila("NombreCli")
            aAlf9(1).Text = lsTablas(iCOfe).Fila("RazonCli")
            aAlf9(2).Text = lsTablas(iCOfe).Fila("DireccionCli")
            aAlf9(3).Text = lsTablas(iCOfe).Fila("CPCli")
            aAlf9(4).Text = lsTablas(iCOfe).Fila("PoblacionCli")
            aAlf9(5).Text = lsTablas(iCOfe).Fila("ProvinciaCli")
            aAlf9(6).Text = lsTablas(iCOfe).Fila("NIFCli")
            aAlf9(7).Text = lsTablas(iCOfe).Fila("TelefonoCli") & ""



            '==========================================================================================
            'Leer dirección de envio
            '==========================================================================================
            pnDirEnvio.Tag = lsTablas(iCOfe).Fila("IdDirEnvio").ToString
            If lsTablas(iDir).GetEqual("Id=" & pnDirEnvio.Tag) = True Then
                pnDirEnvio.Text = lsTablas(iDir).Fila("Direccion")
                If pnDirEnvio.Text.Trim <> "" Then
                    If lsTablas(iDir).Fila("POBLACION").ToString.Trim <> "" Then
                        pnDirEnvio.Text = pnDirEnvio.Text & " - " & lsTablas(iDir).Fila("POBLACION")
                    End If
                Else
                    pnDirEnvio.Text = lsTablas(iDir).Fila("POBLACION")
                End If
                aBtn(0).Tag = aAlf(3).Text
            End If
            '==========================================================================================

            aAlf(4).Text = lsTablas(iCOfe).Fila("Tramitado_Por").ToString
            pnDesGestor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(4).Text & "'")
            aAlf(5).Text = lsTablas(iCOfe).Fila("Referencia").ToString
            aAlf(6).Text = lsTablas(iCOfe).Fila("Departamento").ToString
            aAlf(7).Text = lsTablas(iCOfe).Fila("Atencion").ToString
            aAlf(8).Text = lsTablas(iCOfe).Fila("PlazoValidez").ToString
            aAlf(9).Text = lsTablas(iCOfe).Fila("PlazoEntrega").ToString
            aAlf(10).Text = lsTablas(iCOfe).Fila("Lugar_destino").ToString

            aCbo(0).SelectedIndex = vValorEnvio.FindStringExact(lsTablas(iCOfe).Fila("MedioEnvio").ToString)


            Select Case lsTablas(iCOfe).Fila("TipoPortes").ToString
                Case "P" 'pagados
                    aOpt(0).Checked = True

                Case "D" 'debitos
                    aOpt(1).Checked = True
            End Select

            aMul(0).Text = lsTablas(iCOfe).Fila("FormaPago").ToString
            aMul(1).Text = lsTablas(iCOfe).Fila("Observaciones").ToString
            aNum(3).Value = lsTablas(iCOfe).Fila("Reciclaje")
            aNum(4).Value = lsTablas(iCOfe).Fila("Acumulado")
            aNum(5).Value = lsTablas(iCOfe).Fila("TotalNeto")
            aNum(1).Value = lsTablas(iCOfe).Fila("Dto")
            aNum(18).Value = lsTablas(iCOfe).Fila("Imp_Dto")
            aNum(2).Value = lsTablas(iCOfe).Fila("Portes")
            aNum(6).Value = lsTablas(iCOfe).Fila("Total")

            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
    End Sub

    Private Sub sbLeer()

        Try

            If fnControlBloqueos(iCOfe, aAlf(0).Tag) = True Then Exit Sub

            sbLeerCabecera()

            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================            
            vCargandoGrid = True
            Dim vLineaGrid As Integer = 0

            fnAbreTablaAux(iAux1, iDOfe, Me.Name) 'Auxiliar para leer lineas
            Dim vSQL As String = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo='" & aAlf(2).Text & "' ORDER BY Linea"

            lsTablas(iAux1).Lector_Cargar(vSQL)

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            sv.Maximum = 1
            CGrid.Borra_Grid()
            sbLimpiarArticulo(False)

            Try

                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCRef) = lsTablas(iAux1).Lector("Referencia")
                    Gridarray(vCDes) = lsTablas(iAux1).Lector("Descripcion")
                    'Gridarray(vCV) = lsTablas(iAux1).Lector("C_V")
                    Gridarray(vCCan) = lsTablas(iAux1).Lector("Unidades")
                    Gridarray(vCPreV) = lsTablas(iAux1).Lector("Precio")
                    Gridarray(vCDt1) = lsTablas(iAux1).Lector("Dto")
                    Gridarray(vCDt2) = lsTablas(iAux1).Lector("Dto2")
                    Gridarray(vCDt3) = lsTablas(iAux1).Lector("Dto3")
                    Gridarray(vCNet) = lsTablas(iAux1).Lector("Importe")
                    Gridarray(vCImpl) = lsTablas(iAux1).Lector("ImpoLinea")
                    If lsTablas(iAux1).Lector("Aceptado") = False Then
                        Gridarray(vCheck) = "0"
                    Else
                        Gridarray(vCheck) = "1"
                    End If
                    Gridarray(vCIVA) = lsTablas(iAux1).Lector("IVA")
                    Gridarray(vCEti) = lsTablas(iAux1).Lector("Etiqueta")
                    Gridarray(vCNLin) = lsTablas(iAux1).Lector("Linea")
                    Gridarray(vCId) = lsTablas(iAux1).Lector("Id")

                    CGrid.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGrid.FinCargaLineas(vLineaGrid + 1)
                CGrid.RefrescarScroll = True
                sv.Value = vLineaGrid + 1

                sbCalcula_Total_Oferta()

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCargandoGrid = False

    End Sub

    Private Sub sbLeerArticulo()

        '==============================================================================================
        'Orden de la busqueda:
        '  1.- Busca Referencia
        '  2.- Busca Ref.Proveedor
        '  3.- Busca Cod.Barras 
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
                End If
            End If
            '----------------------------------------------------------------------------------

            If IsNothing(vRegArt) = False Then
                aAlfG(vIdxRef).Text = vRegArt("Referencia")
                aAlfG(vIdxDes).Text = vRegArt("Descripcion")
                aNumG(vIdxVen).Text = vRegArt("PrecioVenta")
                aNumG(vIdxIVA).Value = vIVA(vRegArt("iva"))

                '---- Información del articulo --------------------------------
                CargadatosArticulos(aAlfG(vIdxRef).Text)
                '--------------------------------------------------------------

                sbLeerPreciosCliente()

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
            If lsTablas(iNDoc).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                pnSerie.Text = lsTablas(iNDoc).Fila("Letra")
                pnSerie.Tag = lsTablas(iNDoc).Fila("id")
                aAlf(1).Text = (lsTablas(iNDoc).Fila("UltNumOferta") + 1).ToString.PadLeft(aAlf(1).MaxLength, "0")
                vNumerador = aAlf(1).Text
            Else
                If lsTablas(iNDoc).Status <> 0 And lsTablas(iNDoc).Status <> 4 Then
                    sbERRORES(lsTablas(iNDoc), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbLeerRiesgoCliente(pCodigoFacturarA As String)
        Dim vImporteRiesgo As Double = 0
        Dim vImporteReisgoAd As Double = 0
        Dim vFechaIniRiesgo As Long = 0
        Dim vFechaFinRiesgo As Long = 0

        Try

            If aAlf(3).Text = "99999" Then Exit Sub
            If pCodigoFacturarA = "" Then pCodigoFacturarA = aAlf(3).Text


            '---- leer el riesgo del cliente de Facturación -----------------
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

                aNum(7).Value = vImporteRiesgo  'Riesgo asignado
                aNum(8).Value = vImporteReisgoAd  'Riesgo asignado adicional

                Dim vRiesgo As eRiesgoCliente = fnLeerRiesgoCliente(pCodigoFacturarA, vFechaIniRiesgo, vFechaFinRiesgo)

                aNum(9).Value = vRiesgo.ImporteAlbaranes
                aNum(10).Value = vRiesgo.ImporteFacturas
                aNum(12).Value = vRiesgo.ImporteAcumulado

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString, "[Cliente=" & aAlf(3).Text & "][pCodigoFacturarA=" & pCodigoFacturarA & "]")
            End Try

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarArticulo(pLimpiarCargaGrid As Boolean)

        Try

            If pLimpiarCargaGrid = True Then
                CGrid.Carga_Box()
                aAlfG(vIdxDes).Texto_Enabled = True
            End If

            aNum(13).Text = ""
            aNum(14).Text = ""
            aNum(15).Text = ""
            aNum(16).Text = ""
            aNum(17).Text = ""
            aNum(19).Text = ""
            aNum(20).Text = ""

            CGridUP.Borra_Grid()
            CGridUPV.Borra_Grid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            If vNumInterno <> "" And IsNumeric(vNumInterno) = False Then sbEliminarDocumentoSinGrabar()

            lsTablas(iCOfe).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            sbLimpiarArticulo(False)

            For i As Integer = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            For i As Integer = 0 To aAlf9.Count - 1
                aAlf9(i).Text = ""
            Next

            '---- Limpiar residuos -------------------
            For i As Short = 0 To UBound(PuntoVerde)
                PuntoVerde(i).Unidades = 0
                PuntoVerde(i).ImporteTipo = 0
            Next i
            '-----------------------------------------

            aBtn(1).Visible = True 'Aceptar
            aBtn(2).Visible = True 'Rechazar
            pnFechaSit.Visible = False
            aAlfG(vIdxDes).Texto_Enabled = False
            aAlf(0).Tag = ""
            pnSerie.Tag = ""
            vNumInterno = ""
            Etiquetas.Checked = False
            Notas.Tag = "" 'Notas            
            ImprimirReferenciaCliente = False
            Notas.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver



            CGrid.Borra_Grid()
            CGridUP.Borra_Grid()
            CGridUPV.Borra_Grid()

            '---- Limpiar Grid IVAS ----
            For f As Short = 1 To 3
                For c As Short = 0 To 4
                    GridIVA.set_TextMatrix(f, c, "")
                Next
            Next
            '---------------------------
            aAlf(11).Text = "N"

            pnFechaSit.Text = ""
            pnSerie.Text = ""
            pnDesCliente.Text = ""
            aAlf(3).Tag = ""
            pnDirFactura.Text = ""
            pnDirEnvio.Text = ""
            pnDesGestor.Text = ""
            vNumerador = ""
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
            pnSituacion.Texto = "PENDIENTE"
            pnSituacion.ForeColor = Color.Black
            aAlf(8).Text = vConfig.PlazoValidezOfer
            aAlf(9).Text = vConfig.PlazoEntregaOfer
            aOpt(0).Checked = True 'portes
            aCbo(0).SelectedIndex = 0 'envio
            aFec(0).Text = Now.Date
            aNum(0).Value = 1 'nº copias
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
            If lsTablas(iCOfe).TotalRecords = 0 Then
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


            lsTablas(iCOfe).MoveFrist()

            If lsTablas(iCOfe).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbProximoSufijo()
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iCOfe).SeleccionarSQLaDataReader("SELECT Max(Sufijo) FROM " & lsTablas(iCOfe).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "'")

        Try
            If vSQL.Read = True Then
                aAlf(2).Text = (SDbl(vSQL(0).ToString) + 1).ToString.PadLeft(aAlf(2).MaxLength, "0")
            Else
                aAlf(2).Text = "01"
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vSQL.Close()
        vSQL = Nothing

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(iCOfe).TotalRecords = 0 Then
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
                lsTablas(iCOfe).MoveFrist()
            Else
                lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCOfe).MoveNext()
            End If

            If lsTablas(iCOfe).Status <> 0 And lsTablas(iCOfe).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iCOfe).TotalRecords = 0 Then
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


            lsTablas(iCOfe).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iCOfe).MoveLast()

            If lsTablas(iCOfe).Status <> 0 And lsTablas(iCOfe).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCOfe), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbLeerUltimosPrecios(pReferencia As String)
        Try

            CGridUP.Borra_Grid()

            sbLeerUltimosPreciosOferta(pReferencia, aAlf(3).Text, GridUP, vCNOfe, vCFecUP, vCDtoUP, vCPreUP)

            If GridUP.Rows > CGridUP.NumLineas Then GridUP.ScrollBars = ScrollBars.Vertical

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbLeerUltimosPreciosVta(pReferencia As String)
        Try

            CGridUPV.Borra_Grid()

            sbLeerUltimosPreciosVenta(pReferencia, aAlf(3).Text, GridUPV, vCNDocV, vCFecUPV, vCDtoUPV, vCPreUPV)

            If GridUPV.Rows > CGridUPV.NumLineas Then GridUPV.ScrollBars = ScrollBars.Vertical

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub CargadatosArticulos(ByVal vReferencia As String)

        Try
            If vReferencia.ToString.ToUpper = "NR" Or vReferencia.ToString.ToUpper = "NRSC" Or vReferencia.ToString.ToUpper = "." Or vReferencia = "" Then
                sbLimpiarArticulo(False)
            Else
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & vReferencia & "'")
                If IsNothing(vRegArt) = False Then
                    '---- Información del articulo --------------------------------                    
                    aNum(13).Value = fnDameStock(vReferencia) 'stock actual de todos los almacenes
                    aNum(14).Value = fnPendienteRecibir(vReferencia) 'stock pendiente de recibir
                    aNum(16).Value = vRegArt("UltimoCosto")
                    aNum(17).Value = vRegArt("PrecioVenta")

                    Dim vReservadoFab As Double = fnReservadoFabricacion(vReferencia) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E)
                    Dim vPendienteFab As Double = fnPendienteFabricar(vReferencia) 'stock pendiente de fabricar (Pedidos enviados a fabricacion sin orden generada 'Estado=3' + Ordenes fabricacion pendientes estados: P, L, E)
                    aNum(15).Value = aNum(13).Value + aNum(14).Value + vPendienteFab - vReservadoFab   'stock virtual
                    aNum(19).Value = fnPuntoPedido(vReferencia) 'punto pedido
                    sbLeerUltimosPrecios(vReferencia) 'leer ultimos precios oferta
                    sbLeerUltimosPreciosVta(vReferencia) 'leer ultimos precios venta
                    '--------------------------------------------------------------

                    aNum(20).Value = 0

                    '' Miro si tiene dtos por cliente
                    'vReg = lsTablas(iDtCliArt).LeerRegistro_GetRow(lsTablas(iDtCliArt).Tabla, "referencia='" & vReferencia & "' and Cliente='" & aAlf(3).Text & "'")
                    'If IsNothing(vReg) = False Then
                    '    aNum(20).Value = vReg("Precio")
                    'End If
                Else
                    sbLimpiarArticulo(False)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Leer_Notas_Avisos()
        Try

            btnOpciones_09.Tag = vRegCli("notas")
            btnOpciones_10.Tag = vRegCli("avisos")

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

    Sub Marca_Aceptadas()
        Dim Vsql As String = "update " & lsTablas(iCOfe).Tabla_Parseada & " SET SITUACION='A' FROM " & lsTablas(iCOfe).Tabla_Parseada & " C, (select serie,numero,sufijo from " & lsTablas(iDOfe).Tabla_Parseada & " d where 0=(select count(id) from " & lsTablas(iDOfe).Tabla_Parseada & " where aceptado=0 and serie=d.serie and numero=d.numero and sufijo=d.sufijo) group by serie,numero,sufijo) T2 WHERE c.serie=t2.serie and C.NUMERO=T2.NUMERO and c.sufijo=t2.sufijo and c.situacion <> 'A'"
        Try
            If MsgBox("Confirme la actualización de Ofertas Aceptadas.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(0).Focus()
                Exit Sub
            End If

            Dim vComandSQL As New SqlClient.SqlCommand(Vsql, sqlConexion)

            MsgBox(vComandSQL.ExecuteNonQuery() & " registros actualizados.", MsgBoxStyle.Information)

            vComandSQL.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 2, 1)

    End Sub

#End Region

    Private Sub SicoBoton1_Click(sender As Object, e As EventArgs) Handles SicoBoton1.Click
        Marca_Aceptadas()
    End Sub

#Region "Tabs"

    Private Sub TabDatos_Click(sender As Object, e As System.EventArgs) Handles TabDatos.Click

        Select Case TabDatos.SelectedIndex
            Case 0
                Centro.Focus()
            Case 1
                aAlf9(0).Focus()
        End Select

    End Sub

    Private Sub Notas_Click(sender As Object, e As EventArgs) Handles Notas.Click

        Try
            '==============================================================================
            'COMPROBAR SI ESTA EL REGISTRO GRABADO
            '==============================================================================
            If IsNumeric(aAlf(0).Tag) = False Then
                MsgBox("El registro no esta creado." & vbCrLf & "Grabar primero el registro.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If
            '==============================================================================

            vClavePasa = aAlf(3).Text : vNombrePasa = pnDesCliente.Text

            vTraspasa = Notas.Tag

            AbreForm(frmNotas, True, Me)
            frmNotas.Dispose()

            '==============================================================================
            'Comprobar si hay que actualizar Notas o Avisos
            '==============================================================================
            If vTraspasa <> Notas.Tag Then
                Notas.Tag = vTraspasa
                vTraspasa = ""
                lsTablas(iCOfe).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCOfe).Fila("Notas") = Notas.Tag
                lsTablas(iCOfe).Update()

                If lsTablas(iCOfe).Status <> 0 Then
                    sbERRORES(lsTablas(iCOfe), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    aAlf(0).Focus()
                    Exit Sub
                Else
                    sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iCOfe).Tabla & ".", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                End If
            End If
            '==============================================================================

            vTraspasa = ""
            vClavePasa = ""
            vNombrePasa = ""

            If Notas.Tag <> "" Then
                Notas.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                Notas.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If

            aAlf(3).Focus()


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
            If lsTablas(iCOfe).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCOfe).Tabla_Parseada & " WHERE  Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND Sufijo='" & aAlf(2).Text & "'") = False Then
                sbERRORES(lsTablas(iCOfe), Name, "[Tabla=" & lsTablas(iCOfe).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][Sufijo=" & aAlf(2).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            If lsTablas(iDOfe).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDOfe).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and sufijo='" & aAlf(2).Text & "'") = False Then
                sbERRORES(lsTablas(iDOfe), Name, "[Tabla=" & lsTablas(iDOfe).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & aAlf(1).Text & "][vNumInterno=" & vNumInterno & "][Sufijo=" & aAlf(2).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            vSQL = "UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' WHERE Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' and sufijo='" & aAlf(2).Text & "'"
            If lsTablas(iCOfe).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iCOfe), Name, "[Tabla=" & lsTablas(iCOfe).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][Sugijo=" & aAlf(2).Text & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            vSQL = "UPDATE " & lsTablas(iDOfe).Tabla_Parseada & " SET Numero='" & aAlf(1).Text & "' where Serie='" & aAlf(0).Text & "' and Numero='" & vNumInterno & "' AND SUFIJO='" & aAlf(2).Text & "'"
            If lsTablas(iDOfe).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iDOfe), Name, "[Tabla=" & lsTablas(iDOfe).Tabla_Parseada & "][Serie=" & aAlf(0).Text & "][Numero=" & vNumInterno & "][vNumInterno=" & vNumInterno & "][Sufijo=" & aAlf(2).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vNumInterno = aAlf(1).Text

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
            'Referencia|Ref.Propia|Descripción|Cantidad|Pedido|Fecha|Partida

            For i = 1 To sv.Maximum - 1
                If CGrid.Text(i, 1).ToString.Trim <> "." Then
                    vTextoPartida = ""

                    If CGrid.Value(i, vCEti) <> 0 Then vCantieti = CGrid.Value(i, vCEti) Else vCantieti = 1

                    For T = 1 To vCantieti
                        If CGrid.Text(i - 1, 1).ToString.Trim = "." Then vTextoPartida = CGrid.Text(i - 1, 2) Else vTextoPartida = ""
                        vNumImprieti = CGrid.Value(i, vCCan) / vCantieti
                        If CGrid.Text(i, 1).ToString.Trim = "NR" Or CGrid.Text(i, 1).ToString.Trim = "NRSC" Then
                            vVariableImpresion = "||" & CGrid.Text(i, 2) & "|" & vNumImprieti & "|" & aAlf(12).Text & "|" & aFec(0).Text & "|" & vTextoPartida
                        Else
                            '---- buscar por Referencia del Cliente -------------------------------------------------------------------------------------------------------

                            sbDame_Referencia_Cliente(aAlf(3).Text, CGrid.Text(i, vCRef))
                            If vReferenciaCliente.Trim <> "" Then
                                vVariableImpresion = vReferenciaCliente.Trim & "|" & CGrid.Text(i, 1) & "|" & vDescriRefCliente & "|" & vNumImprieti & "||" & aFec(0).Text & "|" & vTextoPartida
                            Else
                                vVariableImpresion = CGrid.Text(i, 1) & "||" & CGrid.Text(i, 2) & "|" & vNumImprieti & "||" & aFec(0).Text & "|" & vTextoPartida
                            End If
                        End If
                        print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                        print.NuevaPagina()

                    Next T
                End If
            Next i

            print.Imprimiendo() '-GENERA EL DOCUMENTO
            print.m_PrintDocument.Print()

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

    Private Sub sbLeerPreciosCliente()
        Dim vRegAux As DataRow

        '==================================================================================
        'ORDEN DE PRIORIDAD DE APLICACIÓN DE LOS DESCUENTOS DE CLIENTES
        '==================================================================================
        '1.- TARIFA ASIGNADA AL CLIENTE
        '2.- CLIENTE Y ARTICULO (Cliente='00001' y Referencia='ABC')
        '3.- UN CLIENTE, UN PROVEEDOR, UNA FAMILIA (Cliente='00001' y Proveedor='00001' y Familia='8')
        '4.- TODOS LOS CLIENTES, UN PROVEEDOR, UNA FAMILIA (Proveedor='00001' y Familia='8')
        '5.- TODOS LOS CLIENTES, TODOS LOS PROVEEDORES, UNA FAMILIA (Familia='8')
        '6.- TODOS LOS CLIENTES, UN PROVEEDOR, TODAS LAS FAMILIAS (Proveedor='00001')
        '7.- UN CLIENTE, UN PROVEEDOR, TODAS LAS FAMILIAS (Cliente='00001' y Proveedor='00001')
        '8.- UN CLIENTE, TODOS LOS PROVEEDORES, UNA FAMILIA (Cliente='00001' y Familia='8')
        '9.- UN CLIENTE, TODOS LOS PROVEEDORES, TODAS LAS FAMILIAS (Cliente='00001')
        '==================================================================================

        If aAlf(3).Text = "99999" Then Exit Sub

        Try
            '===========================================================================================
            'APLICAR TARIFA ASIGNADA AL CLIENTE
            '===========================================================================================
            If vRegCli("Tarifa") <> "" Then
                vRegAux = lsTablas(iPre).LeerRegistro_GetRow(lsTablas(iPre).Tabla, "Tarifa='" & vRegCli("Tarifa") & "' AND Referencia='" & aAlfG(vIdxRef).Text & "'")
                If IsNothing(vRegAux) = False Then
                    If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                    If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                End If
            End If
            '===========================================================================================



            '===========================================================================================
            'APLICAR DESCUENTO POR CLIENTE Y ARTICULO
            '===========================================================================================
            vRegAux = lsTablas(iDtCliArt).LeerRegistro_GetRow(lsTablas(iDtCliArt).Tabla, "cliente='" & vCodCliDtoRef & "' AND Referencia='" & aAlfG(vIdxRef).Text & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'APLICAR DESCUENTO CLIENTE, PROVEEDOR, FAMILA
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "' AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'todos clientes, un proveedor, una familia
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****' AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'todos Cliente - todos Proveedores - una Famila
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****'  AND Proveedor='*****' AND Familia='" & vRegArt("familia") & "'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'todos clientes, un proveedor, todas familias
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='*****'  AND Proveedor='" & vRegArt("Proveedor") & "' AND Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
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
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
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
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================



            '===========================================================================================
            'un Cliente - Todos Proveedores - todas Familas
            '===========================================================================================
            vRegAux = lsTablas(iDtFaCli).LeerRegistro_GetRow(lsTablas(iDtFaCli).Tabla, "cliente='" & vCodCliDtoRef & "' And Proveedor='*****' And Familia='**********'")
            If IsNothing(vRegAux) = False Then
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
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
                If vRegAux("precio") <> 0 Then aNumG(vIdxVen).Value = vRegAux("Precio")
                If vRegAux("Dto") <> 0 Then aNumG(vIdxDt1).Value = vRegAux("Dto")
                If vRegAux("Dto2") <> 0 Then aNumG(vIdxDt2).Value = vRegAux("Dto2")
                If vRegAux("Dto3") <> 0 Then aNumG(vIdxDt3).Value = vRegAux("Dto3")
                Exit Sub
            End If
            '===========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

End Class
