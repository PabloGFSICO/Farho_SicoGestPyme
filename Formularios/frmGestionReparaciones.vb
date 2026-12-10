Imports C1.Win.C1FlexGrid

Public Class frmGestionReparaciones

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 8
    Dim vAMenu As Short = 1
    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    '-------------------------------

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    Dim vIVA(9) As Double '(codigo IVA) = %IVA
    Dim vREC(9) As Double '(codigo IVA) = %Rec
    Dim vIVAAnt(9) As Double 'IVA anteriores
    Dim vRECAnt(9) As Double 'REC anteriores
    Dim vFecAnt(9) As Integer 'Fecha Fin IVA anterior

    Dim vPIVA(9) As Double '%IVAS ordenados descendente 
    Dim vPREC(9) As Double '%REC 
    Dim vPIVAAnt(9) As Double 'IVA anteriores ordenados descendente  
    Dim vPRECAnt(9) As Double 'IVA anteriores ordenados descendente  

    Dim vRegCli As DataRow
    Dim vTipoNSerie As String = ""
    Dim vFPagoCli As String = "FC" 'Forma de Pago
    Dim vRecEq As String = "N" 'RecEq cliente
    Dim vTIVA As Short = 1 'tipo IVA

    Dim vCargandoGrid As Boolean = False

    '================================================
    'Declaraciones para Grid ORDENES
    '================================================    
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCOculta As Short = 0
    Dim vCSel As Short = 1 'seleccionado
    Dim vCEst As Short = 2 'estado
    Dim vCDocAbono As Short = 3 'Col. dOC.aBONO
    Dim vCFec As Short = 4 'Fecha recepcion
    Dim vCTrans As Short = 5 'Transporte recepcion
    Dim vCNExp As Short = 6 'Nº expedicion
    Dim vCNAlb As Short = 7 'Nº albaran
    Dim vCNSerie As Short = 8 'Nº serie RFID
    Dim vCCli As Short = 9 'Nombre cliente    
    Dim vCDes As Short = 10 'Descripcion
    Dim vCNRep As Short = 11 'Col. Numero_Reparacion        

    '================================================
    'Declaraciones para Grid Referencias utilizadas
    '================================================    
    Dim CGridUtil As New SicoClasesNET2013.clsGrid()
    '---- Controles de la Grid ------------------------------------
    Dim aAlfGUtil As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumGUtil As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnGUtil As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aFecGUtil As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)
    '--------------------------------------------------------------

    '---- indices controles -------------
    Dim idxFecU As Short = 0
    Dim idxRefU As Short = 0
    Dim idxDesU As Short = 1
    Dim idxCanU As Short = 0
    '------------------------------------

    '---- Indices columnas --------------
    Dim vCFecU As Short = 0 'col. fecha
    Dim vCRefU As Short = 1 'col. referencia utilizada
    Dim vCDesRU As Short = 2 'col. descripcion referencia
    Dim vCCanU As Short = 3 'col. cantidad utilizada
    Dim vCIdU As Short = 4 'col. Id
    Dim vCNSerU As Short = 5 'col. nserie
    '-------------------------------------
    '================================================    



    '================================================
    'Declaraciones para Grid Trabajos realizados
    '================================================    
    Dim CGridTra As New SicoClasesNET2013.clsGrid()
    '---- Controles de la Grid ------------------------------------
    Dim aAlfGTra As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumGTra As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnGTra As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aFecGTra As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)
    Dim aHorGTra As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoHora)
    '------------------------------------------------------------------

    '---- indices controles -------------
    Dim idxFecT As Short = 0
    Dim idxHorIT As Short = 0
    Dim idxHorFT As Short = 1
    Dim idxOpeT As Short = 0
    Dim idxTraT As Short = 1
    '------------------------------------

    '---- Indices columnas --------------
    Dim vCFecT As Short = 0 'Col. Fecha
    Dim vCHorIT As Short = 1 'Col. hora inicio
    Dim vCHorFT As Short = 2 'Col. Hora fin
    Dim vCOpeT As Short = 3 'col. operario
    Dim vCReaT As Short = 4 'col. trabajo realizado    
    Dim vCIdT As Short = 5 'col. Id
    Dim vCDesOpeT As Short = 6 'col. Descripcion operario
    '-------------------------------------

    '================================================  
    'Declaraciones para Grid de contactos
    '================================================    
    Dim CGridCon As New SicoClasesNET2013.clsGrid()
    '---- Controles de la Grid ------------------------------------
    Dim aAlfGCon As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aBtnGCon As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aFecGCon As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)
    Dim aHorGCon As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoHora)
    '------------------------------------------------------------------

    '---- indices controles -------------
    Dim idxFecC As Short = 0
    Dim idxHorC As Short = 0
    Dim idxOpeC As Short = 0
    Dim idxNotC As Short = 1
    '------------------------------------

    '---- Indices columnas --------------
    Dim vCFecC As Short = 0 'Col. Fecha
    Dim vCHorC As Short = 1 'Col. hora     
    Dim vCOpeC As Short = 2 'col. operario
    Dim vCNotC As Short = 3 'col. Notas
    Dim vCIdC As Short = 4 'col. Id
    Dim vCDesOpeC As Short = 5 'col. Descripcion operario



    Private Structure strCamposDetalle
        Dim NSerie As String
        Dim FechaFab As String
        Dim HoraFab As String
    End Structure
    Dim vCamposDetalle As strCamposDetalle
    '================================================

    Dim vNSerieMatUtilizado As String = ""
    Dim vSeleccionados As Short = 0

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        Try
            '---- GRID TRABAJOS REALIZADOS -------------------------------------------------
            aAlfGTra = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGTra", Me)
            For Each AlfGTra As SicontrolesWindowsNET.Texto.SicoText In aAlfGTra
                AddHandler AlfGTra.SicoText_OnLostFocus, AddressOf Me.aAlfGTra_SicoText_OnLostFocus
                AddHandler AlfGTra.Boton_OnClick, AddressOf Me.aAlfGTra_Boton_OnClick
            Next

            aBtnGTra = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGTra", Me)
            For Each BtnGTra As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGTra
                AddHandler BtnGTra.SICOBoton_OnClick, AddressOf Me.BtnGTra_Click
            Next

            aFecGTra = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)("FecGTra", Me)
            For Each FecGTra As SicontrolesWindowsNET.Texto.SicoFecha In aFecGTra
                AddHandler FecGTra.SicoText_KeyDown, AddressOf Me.aFecGTra_KeyDown
            Next

            aHorGTra = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoHora)("HorGTra", Me)
            For Each HorGTra As SicontrolesWindowsNET.Texto.SicoHora In aHorGTra
                AddHandler HorGTra.SicoText_KeyDown, AddressOf Me.aHorGTra_KeyDown
            Next
            '------------------------------------------------------------------------------------

            '---- GRID TRABAJOS REALIZADOS -------------------------------------------------
            aAlfGUtil = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGUtil", Me)
            For Each AlfGUtil As SicontrolesWindowsNET.Texto.SicoText In aAlfGUtil
                AddHandler AlfGUtil.SicoText_OnLostFocus, AddressOf Me.aAlfGUtil_SicoText_OnLostFocus
                AddHandler AlfGUtil.Boton_OnClick, AddressOf Me.aAlfGUtil_Boton_OnClick
            Next

            aNumGUtil = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGUtil", Me)
            For Each NumGUtil As SicontrolesWindowsNET.Texto.SicoNum In aNumGUtil
                AddHandler NumGUtil.SicoText_OnLostFocus, AddressOf Me.aNumGUtil_SicoText_OnLostFocus
            Next

            aBtnGUtil = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGUtil", Me)
            For Each BtnGUtil As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGUtil
                AddHandler BtnGUtil.SICOBoton_OnClick, AddressOf Me.BtnGUtil_Click
            Next

            aFecGUtil = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)("FecGUtil", Me)
            For Each FecGUtil As SicontrolesWindowsNET.Texto.SicoFecha In aFecGUtil
                AddHandler FecGUtil.SicoText_KeyDown, AddressOf Me.aFecGUtil_KeyDown
            Next
            '------------------------------------------------------------------------------------

            '---- GRID CONTACTOS -----------------------------------------------------------------
            aAlfGCon = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGCon", Me)
            For Each AlfGCon As SicontrolesWindowsNET.Texto.SicoText In aAlfGCon
                AddHandler AlfGCon.SicoText_OnLostFocus, AddressOf Me.aAlfGCon_SicoText_OnLostFocus
                AddHandler AlfGCon.Boton_OnClick, AddressOf Me.aAlfGCon_Boton_OnClick
            Next

            aBtnGCon = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGCon", Me)
            For Each BtnGCon As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGCon
                AddHandler BtnGCon.SICOBoton_OnClick, AddressOf Me.BtnGCon_Click
            Next

            aFecGCon = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)("FecGCon", Me)
            For Each FecGCon As SicontrolesWindowsNET.Texto.SicoFecha In aFecGCon
                AddHandler FecGCon.SicoText_KeyDown, AddressOf Me.aFecGCon_KeyDown
            Next

            aHorGCon = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoHora)("HorGCon", Me)
            For Each HorGCon As SicontrolesWindowsNET.Texto.SicoHora In aHorGCon
                AddHandler HorGCon.SicoText_KeyDown, AddressOf Me.aHorGCon_KeyDown
            Next
            '---------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        '---- grid trabajos realizados -------------------------
        For Each AlfGTra As SicontrolesWindowsNET.Texto.SicoText In aAlfGTra
            RemoveHandler AlfGTra.SicoText_OnLostFocus, AddressOf Me.aAlfGTra_SicoText_OnLostFocus
            RemoveHandler AlfGTra.Boton_OnClick, AddressOf Me.aAlfGTra_Boton_OnClick
        Next

        For Each BtnGTra As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGTra
            RemoveHandler BtnGTra.SICOBoton_OnClick, AddressOf Me.BtnGTra_Click
        Next

        For Each FecGTra As SicontrolesWindowsNET.Texto.SicoFecha In aFecGTra
            RemoveHandler FecGTra.SicoText_KeyDown, AddressOf Me.aFecGTra_KeyDown
        Next

        For Each HorGTra As SicontrolesWindowsNET.Texto.SicoHora In aHorGTra
            RemoveHandler HorGTra.SicoText_KeyDown, AddressOf Me.aHorGTra_KeyDown
        Next
        '------------------------------------------------------------

        '---- Grid referencias utilizadas ----------------------------------------
        For Each AlfGUtil As SicontrolesWindowsNET.Texto.SicoText In aAlfGUtil
            RemoveHandler AlfGUtil.SicoText_OnLostFocus, AddressOf Me.aAlfGUtil_SicoText_OnLostFocus
            RemoveHandler AlfGUtil.Boton_OnClick, AddressOf Me.aAlfGUtil_Boton_OnClick
        Next

        For Each NumGUtil As SicontrolesWindowsNET.Texto.SicoNum In aNumGUtil
            RemoveHandler NumGUtil.SicoText_OnLostFocus, AddressOf Me.aNumGUtil_SicoText_OnLostFocus
        Next

        For Each BtnGUtil As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGUtil
            RemoveHandler BtnGUtil.SICOBoton_OnClick, AddressOf Me.BtnGUtil_Click
        Next

        For Each FecGUtil As SicontrolesWindowsNET.Texto.SicoFecha In aFecGUtil
            RemoveHandler FecGUtil.SicoText_KeyDown, AddressOf Me.aFecGUtil_KeyDown
        Next
        '------------------------------------------------------------

        '---- Grid contactos ----------------------------------------
        For Each AlfGCon As SicontrolesWindowsNET.Texto.SicoText In aAlfGCon
            RemoveHandler AlfGCon.SicoText_OnLostFocus, AddressOf Me.aAlfGCon_SicoText_OnLostFocus
            RemoveHandler AlfGCon.Boton_OnClick, AddressOf Me.aAlfGCon_Boton_OnClick
        Next

        For Each BtnGCon As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGCon
            RemoveHandler BtnGCon.SICOBoton_OnClick, AddressOf Me.BtnGCon_Click
        Next

        For Each FecGCon As SicontrolesWindowsNET.Texto.SicoFecha In aFecGCon
            RemoveHandler FecGCon.SicoText_KeyDown, AddressOf Me.aFecGCon_KeyDown
        Next

        For Each HorGCon As SicontrolesWindowsNET.Texto.SicoHora In aHorGCon
            RemoveHandler HorGCon.SicoText_KeyDown, AddressOf Me.aHorGCon_KeyDown
        Next
        '------------------------------------------------------------
    End Sub

#End Region



#Region "Alf"

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'operario recepcion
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



                Case 1 'transporte recepcion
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

                            chkIvaPais.Checked = False
                            aCbo(2).SelectedValue = "ES"

                            vTraspasa = ""
                            aAlf(vIndice + 1).Focus()
                        Else
                            aAlf(vIndice).Focus()
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 14 'generar Nº serie RFID
                    Dim vTipoRFID As String = ""

                    '=============================================================================
                    'COMPROBAR REFERENCIA
                    '=============================================================================
                    If aAlf(4).Text = "" Then
                        MsgBox("Falta 'Referencia'.", MsgBoxStyle.Exclamation)
                        aAlf(4).Focus()
                        Exit Sub
                    End If

                    If aAlf(14).Text = "" Or fnComprobarNSerie() <> "" Then 'Generar Nserie en los siguientes casos: (Nserie vacio / Nserie incorrecto)
                        Select Case aAlf(4).Tag
                            Case strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros 'EMISOR
                                aAlf(vIndice).Text = fnCrearNSerieEmisor()
                                vTipoRFID = strTipoTag.Emisor

                            Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado 'CARENADO
                                aAlf(vIndice).Text = fnCrearNSerieCarenado()
                                vTipoRFID = strTipoTag.Carenado

                            Case strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros 'PRODUCTO COMERCIAL
                                aAlf(vIndice).Text = fnCrearNSerieProductoComercial()
                                vTipoRFID = strTipoTag.PComercial

                            Case Else
                                MsgBox("La referencia '" & aAlf(4).Text & "' no esta configurada para utilizar con Nº de serie." & vbCrLf & vbCrLf & "Tipos de productos con Nº de serie:" & vbCrLf & "    - " & strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros & vbCrLf & "    - " & strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado & vbCrLf & "    - " & strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros, MsgBoxStyle.Exclamation)
                                aAlf(vIndice).Focus()
                                Exit Sub
                        End Select
                    Else
                        vTipoRFID = vTipoNSerie
                    End If
                    '=============================================================================                    

                    If MsgBox("¿Imprimir etiqueta RFID?" & vbCrLf & vbCrLf & "'" & pnDesReferencia.Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Exit Sub
                    End If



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
                    Select Case vTipoRFID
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



                Case 15 'conceptos recepciones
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



                Case 16, 22 'conceptos reparaciones
                    vIdxTablaBusca = iCRep
                    vFiltroBusca = "Reparacion='true'"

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



                Case 17, 23 'transporte envio
                    vIdxTablaBusca = iATr

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 18, 24 'operario cierre
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(vIndice - 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 19 'referencia filtro
                    vIdxTablaBusca = iArt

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



                Case 21 'nº serie carenado (material utilizado)
                    '=============================================================================
                    'COMPROBAR Nº SERIE INTRODUCIDO
                    '=============================================================================
                    If aAlf(vIndice).Text <> "" Then
                        MsgBox("Vaciar el Nº de serie introducido.", MsgBoxStyle.Exclamation)
                        aAlf(vIndice).Focus()
                        Exit Sub
                    Else
                        aAlf(vIndice).Text = fnCrearNSerieCarenado() 'Generar Nserie en los siguientes casos: (Nserie vacio)
                    End If
                    '=============================================================================                    



                    If MsgBox("¿Imprimir etiqueta RFID?" & vbCrLf & vbCrLf & "'" & aAlfGUtil(idxDesU).Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        Exit Sub
                    End If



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
                    Try

                        If fnCrearCarenadoZPL(aAlfGUtil(idxRefU).Text, aAlfGUtil(idxDesU).Text, aAlf(vIndice).Text, vTipoImpresora, False) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                            Exit Sub
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                    End Try
                    '=====================================================================

                    sbImprimirEtiquetaRFID(vTipoImpresora)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)


        'If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub
        Try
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



                Case 1 'transporte recepcion111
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
                        sbLeerCliente()
                        If IsNothing(vRegCli) = True Then
                            MsgBox("El cliente '" & aAlf(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                            aAlf(3).Text = ""
                            aAlf(3).Focus()
                            Exit Sub
                        End If

                        sbRecargarIvaPais()

                        '---- Pedir datos -------------------------
                        If vRegCli("PedirDatosAlb") = "S" Or vRegCli("Plataforma") = True Then
                            sbActivarCamposCliente(True)
                            aAlf(5).Focus()
                        End If
                        '------------------------------------------
                    Else 'cliente="99999" 
                        vFPagoCli = "FC"
                        vRecEq = "N"
                        sbActivarCamposCliente(True)
                        aAlf(5).Focus()
                    End If



                Case 4 'referencia                
                    '---- NO PERMITIR MODIFICAR LA REFERENCIA SI YA HAY MATERIALES UTILIZADOS -----
                    If aAlf(4).Text <> pnDesReferencia.Tag Then
                        Dim vTieneMateriales As Boolean = False
                        Dim vDataRow As DataRow
                        Dim vSQL As String = "select count(id) as Cuenta from " & lsTablas(iMRep).Tabla_Parseada & " where numero_reparacion='" & GPed(GPed.Row, vCNRep) & "' GROUP BY Numero_reparacion"

                        vDataRow = lsTablas(iMRep).LeerRegistro_GetRow(vSQL)
                        If IsNothing(vDataRow) = False Then
                            If vDataRow("cuenta") > 0 Then
                                aAlf(4).Text = pnDesReferencia.Tag
                                MsgBox("No es posible cambiar la referencia cuando hay materiales utilizados.", MsgBoxStyle.Exclamation)
                                'aAlf(4).Focus()
                                Exit Sub
                            End If
                        End If

                        If vTieneMateriales = False Then
                            sbLeerReferencia()
                        End If
                    End If
                    '------------------------------------------------------------------------------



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



                Case 14 'nº serie RFID (Referencia recepcionada)
                    '=================================================================================
                    'VERIFICAR Nº SERIE
                    '=================================================================================
                    'If aAlf(vIndice).FocoSiguiente <> aAlf(13).hWnd Then Exit Sub 'D1-197

                    If aAlf(14).Text <> "" Then 'D1-202
                        vTraspasa = fnComprobarNSerie()
                        If vTraspasa <> "" Then
                            MsgBox(vTraspasa, MsgBoxStyle.Exclamation)
                            vTraspasa = ""
                            aAlf(14).Text = ""
                            aAlf(14).Focus()
                            Exit Sub
                        End If
                    End If
                    '=================================================================================



                Case 15 'motivo recepcion
                    If aAlf(vIndice).Text.Trim <> "" Then
                        sbLeerMotivoRecepcion(aAlf(vIndice).Text.Trim, True, aAlf(vIndice))
                    End If



                Case 16, 22 'motivo reparación
                    If aAlf(vIndice).Text.Trim <> "" Then
                        sbLeerMotivoRecepcion(aAlf(vIndice).Text.Trim, False, aAlf(vIndice))
                    End If



                Case 17, 23 'transporte envio
                    If aAlf(vIndice).Text <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                        Dim vDes As String = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")

                        If lsTablas(iATr).Status = 4 Then
                            'registro no existe
                            aAlf(vIndice).Text = ""

                            If vIndice = 17 Then
                                'cierre de una reparacion
                                pnDesTransEnvio.Text = ""
                            Else
                                'cierre de varias seleccionadas
                                pnDesTransEnvioVarias.Text = ""
                            End If
                        Else
                            'registro encontrado
                            If vIndice = 17 Then
                                'cierre de una reparacion
                                pnDesTransEnvio.Text = vDes
                            Else
                                'cierre de varias seleccionadas
                                pnDesTransEnvioVarias.Text = vDes
                            End If
                        End If
                    Else
                        pnDesTransEnvio.Text = ""
                        pnDesTransEnvioVarias.Text = ""
                    End If



                Case 18, 24 'operario cierre
                    If aAlf(vIndice).Text <> "" Then
                        aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                        Dim vDes As String = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")

                        If lsTablas(iVen).Status = 4 Then
                            'registro no existe
                            aAlf(vIndice).Text = ""

                            If vIndice = 18 Then
                                'cierre de una reparacion
                                pnDesOpeCierre.Text = ""
                            Else
                                'cierre de varias seleccionadas
                                pnDesOpeCierreVarias.Text = ""
                            End If
                        Else
                            'registro encontrado
                            If vIndice = 18 Then
                                'cierre de una reparacion
                                pnDesOpeCierre.Text = vDes
                            Else
                                'cierre de varias seleccionadas
                                pnDesOpeCierreVarias.Text = vDes
                            End If
                        End If
                    Else
                        pnDesOpeCierre.Text = ""
                        pnDesOpeCierreVarias.Text = ""
                    End If



                Case 19 'referencia filtro
                    If aAlf(vIndice).Text = "" Then
                        aAlf(vIndice).Text = "*"
                        pnDesRefFiltro.Text = "Todas las referencias"
                        Exit Sub
                    End If

                    pnDesRefFiltro.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "referencia='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iArt).Status = 4 Then
                        aAlf(vIndice).Text = "*"
                        pnDesRefFiltro.Text = "Todas las referencias"
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'grabar
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If



                    '================================================================================
                    'COMPROBAR DATOS OBLIGATORIOS
                    '================================================================================                    
                    If fnDatosObligatorios(False) = False Then Exit Sub
                    '================================================================================



                    '================================================================================
                    'NO SE MUESTRA MENSAJE DE CONFIRMACION CUANDO ES ENVIO A EXPEDICION
                    '(SE MUESTRA EN SUB sbEnvioExpedicion)
                    '================================================================================
                    If CGridPed.Text(GPed.Row, vCEst) <> eEstadoReparaciones.EnviadoExpedicion Then 'COMPROBAR SI LA REPARACION ESTA EN EXPEDICION
                        If MsgBox("¿Grabar datos de la reparación?" & vbCrLf & vbCrLf & aAlf(4).Text & vbCrLf & pnDesReferencia.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            aAlf(4).Focus()
                            Exit Sub
                        End If
                    End If
                    '================================================================================



                    If CGridPed.Text(GPed.Row, vCEst) = eEstadoReparaciones.EnviadoExpedicion Then 'COMPROBAR SI LA REPARACION ESTA EN EXPEDICION
                        '===================================================================================
                        'ELIMNINAR REGISTROS DE LA REPARACION DEL PEDIDO Y VOLVER A GENERAR LA EXPEDICION
                        '===================================================================================
                        Try
                            Dim vSQL As String = ""
                            Dim vNPedido As String = "" 'pedido de la reparacion

                            '---- Obtener el Nº pedido (para eliminar cabecera si no tiene más reparaciones) -------------
                            '(El pedido puede tener varias reparaciones)
                            Dim vRegPed As DataRow
                            vSQL = "select top 1 serie,numero,año from " & lsTablas(iDPCli).Tabla_Parseada & " where nreparacion='" & GPed(GPed.Row, vCNRep) & "'"
                            vRegPed = lsTablas(iDPCli).LeerRegistro_GetRow(vSQL)
                            If IsNothing(vRegPed) = True Then
                                vNPedido = ""
                            Else
                                vNPedido = vRegPed("año") & "-" & vRegPed("Serie") & "-" & vRegPed("Numero")
                            End If
                            vRegPed = Nothing
                            '---------------------------------------------------------------------------------------------

                            '---- Eliminar del pedido los registros de la reparación -------------
                            vSQL = "delete from " & lsTablas(iDPCli).Tabla_Parseada & " where NReparacion='" & GPed(GPed.Row, vCNRep) & "'"
                            If lsTablas(iDPCli).Ejecuta_SQL_Conexion(vSQL) = False Then
                                sbERRORES(lsTablas(iDPCli), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iDPCli).ErrorDesc)
                            End If
                            '---------------------------------------------------------------------

                            If fnEnviarExpedicion(vNPedido) = False Then Exit Sub 'Enviar reparacion a expedición

                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Actualizando expedicion] - " & ex.ToString)
                        End Try
                        '===================================================================================
                    Else 'Solo se graba la reparación
                        sbGrabarReparacion(CGridPed.Text(GPed.Row, vCEst), aAlf(1).Text, aAlf(2).Text, aAlf(20).Text, aAlf(4).Text, aAlf(13).Text, aAlf(14).Text, aAlf(3).Text, aAlf(5).Text,
                                           aAlf(6).Text, aAlf(7).Text, aAlf(8).Text, aAlf(9).Text, aAlf(10).Text, aAlf(11).Text, aAlf(12).Text, aAlf(15).Text, aAlf(16).Text, aAlf(17).Text, aAlf(18).Text,
                                           aMul(0).Text, GPed(GPed.Row, vCNRep))
                    End If

                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 1, 8 '1=nueva reparacion / 8=Recepciones varias
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    vTraspasa = ""
                    If vIndice = 8 Then vTraspasa = "S"

                    AbreForm(frmNuevaReparacion, True)
                    frmNuevaReparacion.Dispose()

                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 2 'salir
                    Close()
                    Exit Select



                Case 3 'DESECHAR
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If



                    '================================================================================
                    'COMPROBAR DATOS OBLIGATORIOS
                    '================================================================================                    
                    If fnDatosObligatorios(True) = False Then Exit Sub
                    '================================================================================



                    '================================================================================
                    'COMPROBAR SI TIENE ESCANDALLO
                    '(Si tiene escandallo se pasa a Gestión de desguaze)
                    '================================================================================
                    If cmbModelos.Items.Count > 0 Then
                        '=================================================================
                        'Si tiene más de un modelo de escandallo, se muestra seleccion del modelo
                        '(para gestionar el desecho de los componentes del escandallo)
                        '=================================================================
                        If cmbModelos.Items.Count > 1 Then
                            '---- seleccion de escandallo ----------
                            pnModeloEsc.Left = pnModeloEsc.Tag.ToString.Split(";")(0)
                            pnModeloEsc.Top = pnModeloEsc.Tag.ToString.Split(";")(1)
                            cmbModelos.Focus()
                            Exit Sub
                            '---------------------------------------
                        Else 'solo hay un modelo
                            sbGestionarDesecho()
                        End If
                        '=================================================================
                    Else
                        If MsgBox("¿Desechar?" & vbCrLf & vbCrLf & aAlf(4).Text & vbCrLf & pnDesReferencia.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                            aAlf(16).Focus()
                            Exit Sub
                        Else
                            '---- QUITAR DATOS DE EXPEDICION -----------------------    'D1-233
                            sbQuitarDatosExpedicionNSerie(vTipoNSerie, aAlf(14).Text)
                            '-----------------------------------------------------------------

                            '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                            With vRegMovimientosNSerie
                                .TipoMov = eTiposMovimientosNSerie.SalidaReparacion_Desecho
                                .Fecha = Now.ToString("dd/MM/yyyy")
                                .Hora = Now.ToString("HH:mm:ss")
                                .NumeroDoc = GPed(GPed.Row, vCNRep) 'Nº reparacion
                                .NSerie = aAlf(14).Text
                            End With
                            fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                            '----------------------------------------------------------

                            'actualizar registro de reparación
                            sbGrabarReparacion(eEstadoReparaciones.Desechado, aAlf(1).Text, aAlf(2).Text, aAlf(20).Text, aAlf(4).Text, aAlf(13).Text, aAlf(14).Text, aAlf(3).Text, aAlf(5).Text,
                                           aAlf(6).Text, aAlf(7).Text, aAlf(8).Text, aAlf(9).Text, aAlf(10).Text, aAlf(11).Text, aAlf(12).Text, aAlf(15).Text, aAlf(16).Text, aAlf(17).Text, aAlf(18).Text,
                                           aMul(0).Text, GPed(GPed.Row, vCNRep))

                            sbLeerOrdenes()

                            Tab.SelectTab(0)
                            GPed.Focus()
                        End If
                    End If
                    '================================================================================



                Case 4 'enviar a expedición
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    If fnEnviarExpedicion("") = False Then Exit Sub

                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 5 'dejar en stock
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If



                    'COMPROBAR DATOS OBLIGATORIOS
                    If fnDatosObligatorios(True) = False Then Exit Sub



                    If MsgBox("¿Enviar a stock?" & vbCrLf & vbCrLf & aAlf(4).Text & vbCrLf & pnDesReferencia.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlf(16).Focus()
                        Exit Sub
                    End If


                    '==================================================================================================='---- D5-206 -------
                    'IMPRIMIR ETIQUETA EMBALAJE
                    '===================================================================================================
                    If aAlf(14).Text.Length > 4 Then
                        If aAlf(14).Text.Substring(0, 4) = strTipoTag.Emisor Then
                            Dim vRespuesta As MsgBoxResult = MsgBox("¿Imprimir etiqueta de embalaje?", MsgBoxStyle.Question + MsgBoxStyle.YesNoCancel)

                            If vRespuesta = MsgBoxResult.Cancel Then
                                aAlf(16).Focus()
                                Exit Sub
                            ElseIf vRespuesta = MsgBoxResult.Yes Then
                                '*************** ETIQUETA VIEJA ****************************************************************************************
                                ''===================================================================================================
                                ''INICIALIZAR IMPRESION DE ETIQUETAS
                                ''===================================================================================================
                                'sbCargaClavesEtiquetas()
                                'ImpresionEtiquetas.Etiquetas.Inicializar_Imprime_Etiquetas_Barras(vConfig.CadenaConexion, "", vCodEmpre & "CabeceraEtiquetas", vCodEmpre & "DetalleEtiquetas")
                                'ImpresionEtiquetas.Etiquetas.sbCargaClaves(tbClaveEtiquetas)
                                ''ImpresionEtiquetas.Etiquetas.Tablas_Disenador.Add(New SicoClases.General.ValorPar(vCodEmpre & vAnoCurso & "Articulos", "Articulos"))
                                'ImpresionEtiquetas.Etiquetas.vModoBusqueda = vModoBusqueda
                                ''ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.vDirectorio = vDirectorio
                                ''ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Iart = iArt
                                ''ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Asignar_lsTablas(lsTablas)
                                ''ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Show()
                                ''===================================================================================================

                                ''imprimir
                                'sbImprimirEtiquetaEmbalaje(aAlf(14).Text, aAlf(4).Text, 2)
                                '*************** ETIQUETA VIEJA ****************************************************************************************



                                '===================================================================================================
                                'SELECCIONAR IMPRESORA RFID
                                '===================================================================================================
                                Dim vTipoImpresora As String = ""
                                vTipoImpresora = fnSeleccionarImpresoraRFID()
                                If vTipoImpresora = "" Then Exit Sub
                                '===================================================================================================



                                '=========================================================================================
                                'IMPRIMIR ETIQUETA RFID EMISOR
                                '=========================================================================================
                                '---- leer datos de la referencia ----
                                '(para imprimir etiqueta emisor)
                                Dim vRegArt As DataRow
                                Dim vSQL As String = "select descripcion,vatios,voltaje,CodBarras FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia='" & aAlf(4).Text & "'"
                                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
                                If IsNothing(vRegArt) = True Then
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "No se ha encontrado la referencia del emisor '" & aAlf(4).Text & "'.", True, Color.Red)
                                    MsgBox("No se ha encontrado la referencia del emisor '" & aAlf(4).Text & "'.", MsgBoxStyle.Exclamation)
                                    Exit Sub
                                End If
                                '-------------------------------------



                                '================================================================================
                                'LOGO OPCIONALES/ADICIONALES
                                '(Circulo: Indica que tiene Opcionales)
                                '(Triangulo: Indica que tiene Adicionales)
                                '================================================================================
                                '---- OBTENER SI EL ESCANDALLO DE LA ORDEN TIENE ADICIONALES Y OPCIONALES --------------
                                Dim vValorOA As String = ""
                                Dim vTablaEscandalloOF As String = ""
                                Dim vReg As DataRow
                                Dim vSQL_Adicionales As String = ""
                                Dim vSQL_Opcionales As String = ""

                                For a As Short = vAnoCurso - 1 To vAnoCurso
                                    vTablaEscandalloOF = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
                                    vSQL_Adicionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof) as Adicionales"
                                    vSQL_Opcionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof) as Opcionales"

                                    If fnExisteTabla(vTablaEscandalloOF) = True Then
                                        vSQL = "SELECT " & vSQL_Adicionales & "," & vSQL_Opcionales & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & aAlf(14).Text & "'"
                                        vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                                        If IsNothing(vReg) = False Then
                                            If vReg("Adicionales") > 0 Then vValorOA = vValorOA & "[A]" 'triangulo
                                            If vReg("Opcionales") > 0 Then vValorOA = vValorOA & "[O]" 'circulo
                                            If vReg("Adicionales") > 0 Or vReg("opcionales") > 0 Then Exit For
                                        End If
                                    End If
                                Next

                                vReg = Nothing
                                '----------------------------------------------------------------------------------------
                                '================================================================================



                                '=====================================================================
                                'CREAR FICHERO "EMBALAJE.ZPL"
                                '=====================================================================
                                Try

                                    If fnCrearEmisorZPL(aAlf(4).Text, vRegArt("descripcion"), aAlf(14).Text, vRegArt("vatios"), vRegArt("voltaje"), vRegArt("CodBarras"), vTipoImpresora, False, True, vValorOA) = False Then
                                        MsgBox("Error al imprimir etiqueta.", MsgBoxStyle.Exclamation)
                                    Else
                                        sbImprimirEtiquetaRFID(vTipoImpresora)
                                    End If

                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Creando fichero '" & strTipoTag.Emisor & "E.zpl" & "'] - " & ex.ToString)
                                End Try
                                '=====================================================================

                                vRegArt = Nothing
                            End If
                        End If
                    End If
                    '===================================================================================================



                    '---- QUITAR DATOS DE EXPEDICION -----------------------    'D1-233
                    sbQuitarDatosExpedicionNSerie(vTipoNSerie, aAlf(14).Text)
                    '-----------------------------------------------------------------

                    '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                    With vRegMovimientosNSerie
                        .TipoMov = eTiposMovimientosNSerie.SalidaReparacion_Stock
                        .Fecha = Now.ToString("dd/MM/yyyy")
                        .Hora = Now.ToString("HH:mm:ss")
                        .NumeroDoc = GPed(GPed.Row, vCNRep) 'Nº reparacion
                        .NSerie = aAlf(14).Text
                    End With
                    fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                    '----------------------------------------------------------



                    'actualizar registro de reparacion
                    sbGrabarReparacion(eEstadoReparaciones.EnviadoAlmacen, aAlf(1).Text, aAlf(2).Text, aAlf(20).Text, aAlf(4).Text, aAlf(13).Text, aAlf(14).Text, aAlf(3).Text, aAlf(5).Text,
                                           aAlf(6).Text, aAlf(7).Text, aAlf(8).Text, aAlf(9).Text, aAlf(10).Text, aAlf(11).Text, aAlf(12).Text, aAlf(15).Text, aAlf(16).Text, aAlf(17).Text, aAlf(18).Text,
                                           aMul(0).Text, GPed(GPed.Row, vCNRep))



                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 6 'aplicar filtro
                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 7 'eliminar
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        GPed.Focus()
                        Exit Sub
                    End If

                    If GPed.Rows < 1 Then Exit Sub
                    If GPed(GPed.Row, vCNRep) = "" Then Exit Sub

                    If vSeleccionados = 0 Then
                        MsgBox("No hay reparación seleccionada.", MsgBoxStyle.Exclamation)
                        GPed.Focus()
                        Exit Sub
                    End If

                    'If GPed(GPed.Row, vCNRep) = "" Then
                    '    MsgBox("No hay reparación seleccionada.", MsgBoxStyle.Exclamation)
                    '    GPed.Focus()
                    '    Exit Sub
                    'End If

                    If MsgBox("¿Eliminar reparaciones seleccionadas?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        GPed.Focus()
                        Exit Sub
                    End If

                    '========================================================================
                    'ELIMINAR
                    '========================================================================
                    Try
                        'Dim vNumReparacion As String = GPed(GPed.Row, vCNRep)
                        For r As Short = 1 To GPed.Rows - 1
                            If CGridPed.Text(r, vCSel) = "1" Then
                                vSQL = "DELETE FROM " & lsTablas(iRep).Tabla_Parseada & " WHERE Numero_Reparacion='" & GPed(r, vCNRep) & "'"
                                If lsTablas(iRep).Ejecuta_SQL_Conexion(vSQL) = True Then
                                    sbGrabarAccionUsuario(Name, "Reparacion eliminada.", vCodOper, "[Numero_Reparacion=" & GPed(r, vCNRep) & "]")

                                    '---- eliminar trabajos realizados ----
                                    vSQL = "DELETE FROM " & lsTablas(iTRep).Tabla_Parseada & " WHERE Numero_Reparacion='" & GPed(r, vCNRep) & "'"
                                    If lsTablas(iTRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                                        sbERRORES(lsTablas(iTRep), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iTRep).ErrorDesc)
                                    End If
                                    '--------------------------------------

                                    '---- eliminar contactos realizados ----
                                    vSQL = "DELETE FROM " & lsTablas(iConRep).Tabla_Parseada & " WHERE Numero_Reparacion='" & GPed(r, vCNRep) & "'"
                                    If lsTablas(iConRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                                        sbERRORES(lsTablas(iConRep), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iConRep).ErrorDesc)
                                    End If
                                    '--------------------------------------
                                Else
                                    sbERRORES(lsTablas(iRep), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iRep).ErrorDesc)
                                End If
                            End If
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                    End Try
                    '========================================================================

                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 9 'Gestionar desecho
                    sbGestionarDesecho()



                Case 10 'atras gestion desecho
                    pnModeloEsc.Left = pnModeloEsc.Width * (-1)



                Case 11 'generar abono                   
                    If GPed.Rows < 1 Then Exit Sub
                    If GPed(GPed.Row, vCNRep) = "" Then Exit Sub

                    If vSeleccionados = 0 Then
                        MsgBox("No hay registro seleccionado.", MsgBoxStyle.Information)
                        Exit Sub
                    End If



                    '==========================================================================================================================
                    'Comprobar las reparaciones seleccionadas sean del mismo cliente y no estén ya abonadas o despachadas 
                    '==========================================================================================================================
                    Dim vCliente As String = ""

                    vTraspasa = ""

                    For r As Short = 1 To GPed.Rows - 1
                        If CGridPed.Text(r, vCSel) = "1" Then
                            If vCliente = "" Then vCliente = CGridPed.Text(r, vCCli).ToString.Trim

                            '---- Comprobar que las seleccionados son todas del mismo cliente ------
                            If vCliente <> CGridPed.Text(r, vCCli).ToString.Trim Then
                                MsgBox("Detectados diferentes clientes en los registros seleccionados.", MsgBoxStyle.Information)
                                Exit Sub
                            End If
                            '-----------------------------------------------------------------------

                            '---- no permitir generar abono en los siguientes casos: ------------------------------------------------------------- 'D6-209
                            ' - Si ya esta abonada
                            ' - Con estado "Despachada".
                            If CGridPed.Text(r, vCDocAbono) <> "" Then
                                MsgBox("La reparación '" & CGridPed.Text(r, vCNRep) & "' ya está abonada.", MsgBoxStyle.Information)
                                Exit Sub
                            End If

                            If CGridPed.Text(r, vCEst) = eEstadoReparaciones.Despachada Then 'COMPROBAR SI LA REPARACION ESTA EN EXPEDICION
                                MsgBox("No se permite abonar una reparación con estado 'DESPACHADA'.", MsgBoxStyle.Information)
                                Exit Sub
                            End If
                            '------------------------------------------------------------------------------------------------------------------------

                            If vTraspasa <> "" Then vTraspasa = vTraspasa & "|"
                            vTraspasa = vTraspasa & GPed(r, vCNRep) 'nº reparacion
                        End If
                    Next

                    vTraspasa1 = GPed(GPed.Row, vCCli) 'nombre cliente
                    '==========================================================================================================================



                    AbreForm(frmAbonoReparacion, True)
                    frmAbonoReparacion.Dispose()

                    Cursor = Cursors.WaitCursor

                    sbLeerOrdenes()

                    If vTraspasa <> "" Then 'ABRIR DOCUMENTO
                        AbreForm(frmGrabacionAlbaranes, False, frmMenu)
                    End If

                    Cursor = Cursors.Default



                Case 12 'cancelar (Nserie carenado material utilizado)
                    pnNSerieCarenado.Left = pnNSerieCarenado.Width * -1
                    aAlfGUtil(idxRefU).Focus()
                    Exit Sub



                Case 13 'aceptar (nserie carenado material utilizado)
                    '=================================================================================
                    'VERIFICAR Nº SERIE
                    '=================================================================================
                    If aAlf(21).Text = "" Then 'NSERIE
                        MsgBox("Falta Nº Serie.", MsgBoxStyle.Exclamation)
                        aAlf(21).Focus()
                        Exit Sub
                    End If

                    If aAlf(21).Text.Length < strTipoTag.Carenado.Length Then
                        MsgBox("Nº de Serie no valido. (Demasiado corto).", MsgBoxStyle.Exclamation)
                        aAlf(21).Focus()
                        Exit Sub
                    End If

                    If aAlf(21).Text.Substring(0, strTipoTag.Carenado.Length) <> strTipoTag.Carenado Then
                        MsgBox("Nº de Serie no valido. (Debe ser tipo 'FRHC').", MsgBoxStyle.Exclamation)
                        aAlf(21).Focus()
                        Exit Sub
                    End If
                    '=================================================================================



                    '=================================================================================
                    '---- comnprobar si existe el Nserie ----------
                    '=================================================================================                    
                    Dim vReg As DataRow

                    vSQL = "select (select nserie from " & lsTablas(iEmi).Tabla_Parseada & " where nserie_carenado=c.nserie) AS NSerie_Emisor, referencia FROM " & lsTablas(iCar).Tabla_Parseada & " c where NSerie='" & aAlf(21).Text & "'"
                    vReg = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = True Then
                        'CREAR REGISTRO DE NSERIE
                        fnGrabarCarenado(vCodOper, aAlfGUtil(idxRefU).Text, "ALTA DESDE REPARACIONES", aAlf(21).Text)
                    End If

                    '---- ASIGNAR CARENADO A EMISOR -----------------
                    If aAlf(4).Tag = strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros Then
                        fnActualizarEmisor(aAlf(14).Text, "NSerie_Carenado='" & aAlf(21).Text & "'")
                    End If
                    '------------------------------------------------
                    '=================================================================================

                    vNSerieMatUtilizado = aAlf(21).Text

                    pnNSerieCarenado.Left = pnNSerieCarenado.Width * -1

                    sbGrabarLineaMaterialUtilizado()



                Case 14 'recepcionar con RFID
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    'MsgBox("Opción no disponible momentaneamente." & vbCrLf & "(En desarrollo).", MsgBoxStyle.Information)
                    'Exit Sub

                    AbreForm(frmRecepcionReparacionesRFID, True)
                    frmRecepcionReparacionesRFID.Dispose()

                    sbLeerOrdenes()

                    Tab.SelectTab(0)
                    GPed.Focus()



                Case 15 'historico
                    If aAlf(14).Text = "" Then Exit Sub
                    vTraspasa = aAlf(14).Text
                    AbreForm(frmHistoricoReparacionNSerie, True)
                    frmHistoricoReparacionNSerie.Dispose()



                Case 16 'Dejar en stock (los registros seleccionados)
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    If vSeleccionados = 0 Then
                        MsgBox("No hay reparaciones seleccionadas.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    'MOSTRAR PANEL DE CONFIRMACION DE DATOS
                    MostrarPanelDatosCierreSeleccion(True)



                Case 17 'boton "cancelar" (datos de cierre de varias reparaciones seleccionadas)
                    MostrarPanelDatosCierreSeleccion(False)



                Case 18 'dejar en Stock (reparaciones seleccionadas)
#Region "COMPROBAR DATOS OBLIGATORIOS"
                    If aAlf(22).Text = "" Then 'motivo reparacion
                        MsgBox("Introducir 'Motivo reparación'.", MsgBoxStyle.Exclamation)
                        aAlf(22).Focus()
                        Exit Sub
                    End If

                    If aAlf(23).Text = "" Then 'transporte envio
                        MsgBox("Seleccionar 'Transporte envío'.", MsgBoxStyle.Exclamation)
                        aAlf(23).Focus()
                        Exit Sub
                    End If

                    If aAlf(24).Text = "" Then 'operario cierre
                        MsgBox("Introducir 'Operario cierre'.", MsgBoxStyle.Exclamation)
                        aAlf(24).Focus()
                        Exit Sub
                    End If
#End Region

                    If MsgBox($"¿Enviar a stock?{Environment.NewLine}{Environment.NewLine}{vSeleccionados} reparaciones seleccionadas.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlf(22).Focus()
                        Exit Sub
                    End If

                    'objeto para obtener los datos de cada reparacion
                    Dim vRegRep As DataRow

                    'recorrer las filas para cerrar las reparaciones seleccionadas
                    For r = 1 To GPed.Rows - 1
                        'comprobar si la fila esta seleccionada
                        If CGridPed.Text(r, vCSel) = "1" Then
                            Dim nReparacion = CGridPed.Text(r, vCNRep)

                            '¿IMPRIMIR ETIQUETA EMBALAJE?
                            '...

                            '===================================================================================
                            'LEER REGISTRO DE REPARACION
                            '===================================================================================
                            vSQL = "select * from " & lsTablas(iRep).Tabla_Parseada & " where Numero_reparacion='" & CGridPed.Text(r, vCNRep) & "'"
                            vRegRep = lsTablas(iRep).LeerRegistro_GetRow(vSQL)
                            If IsNothing(vRegRep) = False Then
                                '---- QUITAR DATOS DE EXPEDICION ----------------------- 
                                sbQuitarDatosExpedicionNSerie("", vRegRep("nSerie"))
                                '-----------------------------------------------------------------


#Region "GRABAR MOVIMIENTO REGISTRO NSERIE"
                                '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 
                                With vRegMovimientosNSerie
                                    .TipoMov = eTiposMovimientosNSerie.SalidaReparacion_Stock
                                    .Fecha = Now.ToString("dd/MM/yyyy")
                                    .Hora = Now.ToString("HH:mm:ss")
                                    .NumeroDoc = CGridPed.Text(r, vCNRep) 'Nº reparacion
                                    .NSerie = vRegRep("nSerie") 'Nº SERIE
                                End With

                                fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                                '----------------------------------------------------------
#End Region

                                'actualizar registro de reparacion
                                sbGrabarReparacion(eEstadoReparaciones.EnviadoAlmacen, vRegRep("transporteRecepcion"), vRegRep("NExpedicion"), vRegRep("nAlbaran"), vRegRep("referencia"), vRegRep("nSerie_anterior"),
                                                   vRegRep("nSerie"), vRegRep("cliente"), vRegRep("nombreCli"), vRegRep("razonCli"), vRegRep("direccionCli"), vRegRep("cpCli"), vRegRep("poblacionCli"),
                                                   vRegRep("provinciaCli"), vRegRep("nifCli"), vRegRep("telefonoCli"), vRegRep("motivoRecepcion"), aAlf(22).Text, aAlf(23).Text,
                                                   aAlf(24).Text, vRegRep("observaciones"), CGridPed.Text(r, vCNRep), False)
                            End If
                            '===================================================================================
                        End If
                    Next

                    'refrescar la lista de ordenes
                    sbLeerOrdenes()

                    MostrarPanelDatosCierreSeleccion(False)
                    GPed.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Combos"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)

    End Sub

    Private Sub me_aCbo_SelectedValueChanged(sender As Object, e As EventArgs) Handles Me.aCbo_SelectedValueChanged

        vIndice = aCbo.Index(sender)

        If vIndice = 2 Then
            '    If Not bLoad Then Exit Sub
            '    If bLeyendo Then Exit Sub

            sbRecargarIvaPais()

        End If

    End Sub

#End Region

    Private Sub chkIvaPais_SicoCheck_ValueChanged(sender As Object, e As EventArgs) Handles chkIvaPais.SicoCheck_ValueChanged

        'If Not bLoad Then Exit Sub
        'If bLeyendo Then Exit Sub

        sbRecargarIvaPais()


    End Sub



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGridPed = Nothing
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

            sbMirarPermisosEspeciales() 'LOPD

            'ocultar panel de confirmacion de datos de cierre de reparaciones seleccionadas
            MostrarPanelDatosCierreSeleccion(False)



            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            FocoFiltro.Left = FocoFiltro.Width * -1
            FocoCierre.Left = FocoCierre.Width * -1

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



        '---- CARGAR IVAS ACTUALES ------------------------
        ''Try
        ''    Dim i As Short = 1

        ''    fnAbreTablaAux(iAux1, iIVA, Me.Name)

        ''    Try
        ''        'lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "", "IVA DESC")
        ''        lsTablas(iAux1).Lector_Cargar("*", lsTablas(iIVA).Tabla, "Pais='ES'", "IVA DESC")
        ''        Do Until lsTablas(iAux1).Lector.Read = False
        ''            vIVA(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("iva")
        ''            vREC(lsTablas(iAux1).Lector("codigo")) = lsTablas(iAux1).Lector("rec")

        ''            vPIVA(i) = lsTablas(iAux1).Lector("iva")
        ''            vPREC(i) = lsTablas(iAux1).Lector("rec")

        ''            i = i + 1
        ''        Loop

        ''    Catch ex As Exception
        ''        sbOnERROR(Name, ex.Message, "[Cargando IVAS] - " & ex.ToString)
        ''    End Try

        ''    lsTablas(iAux1).Lector_Cerrar()

        ''Catch ex As Exception
        ''    sbOnERROR(Name, ex.Message, "[Cargando IVAS] - " & ex.ToString)
        ''End Try
        '--------------------------------------------------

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

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Try

            sbConfiguraTitulosGridOrdenes()
            sbConfiguraTitulosGridTrabajos()
            sbConfiguraTitulosGridUtilizado()
            sbConfiguraTitulosGridContactos()

            sbLeerOrdenes()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "Grid Pedidos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GPedd_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GPed.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GPed.get_TextMatrix(e.NewRange.r1, vCFec) <> "" Then
                tpDetalle.Parent = Tab
                Tab.TabPages(1).Text = "Detalle de la reparación"
            Else
                tpDetalle.Parent = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GPed_DoubleClick(sender As Object, e As EventArgs) Handles GPed.DoubleClick

        If GPed(GPed.Row, vCNRep).ToString = "" Then Exit Sub

        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando reparación...")

        Try
            sbLeerReparacion(GPed(GPed.Row, vCNRep))
            Tab.SelectTab(1)
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        sbMostrarMensaje(eTipoMensaje.Info, False)

        aAlf(1).Focus()

    End Sub

    Private Sub GPed_Click(sender As Object, e As EventArgs) Handles GPed.Click

        Try

            If GPed.Rows = 1 Then Exit Sub

            If GPed.Col = vCSel Then
                sbClickSeleccionar(GPed.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



#Region "Grid Trabajos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GTra_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GTra.AfterRowColChange

        Try

            CGridTra.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GTra_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GTra.Click
        aFecGTra(idxFecT).Focus()
    End Sub

    Private Sub svTra_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svTra.Scroll
        svTra_ValueChanged(sender, e)
    End Sub

    Private Sub svTra_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svTra.ValueChanged

        Try

            CGridTra.MueveScroll()
            If vCargandoGrid = True Then Exit Sub

            pnDesOpeTrabajos.Text = CGridTra.Text(svTra.Value, vCDesOpeT)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aFecGTra_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aFecGTra.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridTra.PrimerFecha Then CGridTra.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridTra.PrimerFecha Then CGridTra.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridTra.PrimerFecha Then svTra.Value = svTra.Maximum

                Case 36 'Inicio
                    If vIndice = CGridTra.PrimerFecha Then svTra.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aHorGTra_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aHorGTra.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    CGridTra.LineaAtras()

                Case 34 'AvPág
                    CGridTra.LineaAlante()

                Case 35 'Fin
                    svTra.Value = svTra.Maximum

                Case 36 'Inicio
                    svTra.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGTra_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGTra.Index(sender)

        Try
            Select Case vIndice
                Case idxOpeT  'Código trabajador
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGTra(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfGTra(1).Focus()
                    Else
                        aAlfGTra(vIndice).Focus()
                    End If



                Case idxTraT  'trabajo realizado
                    vIdxTablaBusca = iCRep
                    vFiltroBusca = "Reparacion='true'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGTra(vIndice).Text = lsTablas(iCRep).Leer_Registro_Libre(lsTablas(iCRep).Tabla, "Descripcion", "codigo='" & vTraspasa & "'")
                        vTraspasa = ""
                        aAlfGTra(vIndice).Focus()
                    Else
                        aAlfGTra(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGTra_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGTra.Index(sender)

            Select Case vIndice
                Case idxOpeT  'operario
                    If aAlfGTra(vIndice).Text = "" Then
                        pnDesOpeTrabajos.Text = ""
                        Exit Sub
                    End If

                    aAlfGTra(vIndice).Text = aAlfGTra(vIndice).Text.PadLeft(aAlfGTra(vIndice).MaxLength, "0")

                    pnDesOpeTrabajos.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlfGTra(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlfGTra(vIndice).Text = ""
                        pnDesOpeTrabajos.Text = ""
                        Exit Sub
                    End If

                Case idxTraT 'trabajo realizado
                    If aAlfGTra(vIndice).Text.Trim <> "" Then
                        sbLeerMotivoRecepcion(aAlfGTra(vIndice).Text.Trim, False, aAlfGTra(vIndice))
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGTra_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGTra.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svTra.Value = 1

                Case 1 'fin
                    svTra.Value = svTra.Maximum

                Case 2 'RePag                
                    CGridTra.LineaAtras()

                Case 3 'AvPag
                    CGridTra.LineaAlante()

                Case 4 'Insert
                    CGridTra.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aFecGTra(0).Focus()
                        Exit Sub
                    End If

                    If SDbl(CGridTra.Text(GTra.Row, vCIdT)) = 0 Then
                        aAlfGTra(idxFecT).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Eliminar registro seleccionado de 'Trabajos realizados'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aFecGTra(idxFecT).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iTRep).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iTRep).Tabla_Parseada & " WHERE Id=" & SDbl(CGridTra.Text(GTra.Row, vCIdT))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iTRep).Tabla & " eliminado.", vCodOper, "[Fecha=" & aFecGTra(idxFecT).Text & "]")
                        CGridTra.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGTra_Enter(sender, e)
            End Select

            aFecGTra(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGTra_Enter(sender As Object, e As System.EventArgs) Handles FocoGTra.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aFecGTra(0).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'HORA INICIO
        If aHorGTra(idxHorIT).Text.Replace(":", "") = "" Then
            MsgBox("Introducir 'Hora inicio'.", MsgBoxStyle.Exclamation)
            aHorGTra(idxHorIT).Focus()
            Exit Sub
        End If

        'HORA final
        If aHorGTra(idxHorFT).Text.Replace(":", "") = "" Then
            MsgBox("Introducir 'Hora final'.", MsgBoxStyle.Exclamation)
            aHorGTra(idxHorFT).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'Operario'
        If aAlfGTra(idxOpeT).Text = "" Then
            MsgBox("Seleccionar 'Operario'.", MsgBoxStyle.Exclamation)
            aAlfGTra(idxOpeT).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'Trabajo realizado'
        If aAlfGTra(idxTraT).Text = "" Then
            MsgBox("Introducir 'Trabajo realizado'.", MsgBoxStyle.Exclamation)
            aAlfGTra(idxTraT).Focus()
            Exit Sub
        End If
        '=========================================================================================

        Try
            CGridTra.BotonGrabarLinea()

            If SDbl(GTra(svTra.Value - 1, vCIdT)) <> 0 Then 'actualizar linea
                Dim vSET As String = "Fecha=" & fnValidaFecha(GTra(svTra.Value - 1, vCFecT), SentidoFecha.F_Grabar) & ","
                vSET = vSET & "HoraInicio='" & GTra(svTra.Value - 1, vCHorIT) & "',"
                vSET = vSET & "HoraFin='" & GTra(svTra.Value - 1, vCHorFT) & "',"
                vSET = vSET & "Operario='" & GTra(svTra.Value - 1, vCOpeT) & "',"
                vSET = vSET & "TrabajoRealizado='" & GTra(svTra.Value - 1, vCReaT) & "'"
                vSET = vSET & " WHERE id=" & GTra(svTra.Value - 1, vCIdT)
                fnUPDATE_Registro(iTRep, vSET)
            Else 'nueva linea
                fnINSERT_Trabajos()

                '---- cargar ID en la grid -----
                Dim vReg As DataRow
                Dim vSQL As String = "select max(id) as ID from " & lsTablas(iTRep).Tabla_Parseada & " where numero_reparacion='" & GPed(GPed.Row, vCNRep) & "'"
                vReg = lsTablas(iTRep).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    GTra(svTra.Value - 1, vCIdT) = vReg("id")
                End If
                '-------------------------------------------------
            End If

            '---- cargar los valores de columnas ocultas -----            
            GTra(svTra.Value - 1, vCDesOpeT) = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "nombre", "codigo='" & GTra(svTra.Value - 1, vCOpeT) & "'")
            '-------------------------------------------------

            aFecGTra(idxFecT).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Grid Referencias utilizadas (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aFecGUtil_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aFecGUtil.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridUtil.PrimerFecha Then CGridUtil.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridUtil.PrimerFecha Then CGridUtil.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridUtil.PrimerFecha Then svUtil.Value = svUtil.Maximum

                Case 36 'Inicio
                    If vIndice = CGridUtil.PrimerFecha Then svUtil.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GUtil_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GUtil.AfterRowColChange

        Try

            CGridUtil.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GUtil_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GUtil.Click
        aFecGUtil(idxFecU).Focus()
    End Sub

    Private Sub svUtil_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svUtil.Scroll
        svUtil_ValueChanged(sender, e)
    End Sub

    Private Sub svUtil_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svUtil.ValueChanged

        Try

            CGridUtil.MueveScroll()
            If vCargandoGrid = True Then Exit Sub

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGUtil_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGUtil.Index(sender)

        Try
            Select Case vIndice
                Case idxRefU  'referencia
                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGUtil(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        sbLeerReferenciaUtilizada()
                        aNumGUtil(idxCanU).Focus()
                    Else
                        aAlfGUtil(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGUtil_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGUtil.Index(sender)

            Select Case vIndice
                Case idxRefU  'Referencia
                    sbLeerReferenciaUtilizada()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGUtil_SicoText_OnLostFocus(sender As Object, e As EventArgs)
        vIndice = aNumGUtil.Index(sender)
    End Sub

    Private Sub BtnGUtil_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGUtil.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svUtil.Value = 1

                Case 1 'fin
                    svUtil.Value = svUtil.Maximum

                Case 2 'RePag                
                    CGridUtil.LineaAtras()

                Case 3 'AvPag
                    CGridUtil.LineaAlante()

                Case 4 'Insert
                    CGridUtil.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGUtil(idxRefU).Focus()
                        Exit Sub
                    End If

                    If SDbl(CGridUtil.Text(GUtil.Row, vCIdU)) = 0 Then
                        aAlfGUtil(idxRefU).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Eliminar registro seleccionado de 'Materiales utilizados'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aAlfGUtil(idxRefU).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iMRep).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iMRep).Tabla_Parseada & " WHERE Id=" & SDbl(CGridUtil.Text(GUtil.Row, vCIdU))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iMRep).Tabla & " eliminado.", vCodOper, "[Referencia=" & aAlfGUtil(idxRefU).Text & "]")
                        CGridUtil.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGUtil_Enter(sender, e)
            End Select

            aFecGUtil(idxFecU).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGUtil_Enter(sender As Object, e As System.EventArgs) Handles FocoGUtil.Enter
        Dim vSQL As String = ""

        vNSerieMatUtilizado = ""

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGUtil(idxRefU).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(4).Text = "" Then
            MsgBox("Falta 'Referencia recepcionada'.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        'Comprobar si se introdujo 'Referencia'
        If aAlfGUtil(idxRefU).Text = "" Then
            MsgBox("Introducir 'Referencia'.", MsgBoxStyle.Exclamation)
            aAlfGUtil(idxRefU).Focus()
            Exit Sub
        Else
            '----COMPROBAR QUE LA REFERENCIA NO SEA LA MISMA QUE LA REFERENCIA RECEPCIONADA -----
            If aAlfGUtil(idxRefU).Text = aAlf(4).Text Then
                MsgBox("La referencia utilizada no puede ser la misma que la referencia recepcionada para la reparación.", MsgBoxStyle.Exclamation)
                aAlfGUtil(idxRefU).Focus()
                Exit Sub
            End If
            '------------------------------------------------------------------------------------
        End If

        'Comprobar si se introdujo 'cantidad'
        If aNumGUtil(idxCanU).Value = 0 Then
            MsgBox("Introducir 'Cantidad'.", MsgBoxStyle.Exclamation)
            aNumGUtil(idxCanU).Focus()
            Exit Sub
        End If

        '---- Comprobar si ya esta grabada la referencia en esta reparación -------
        Dim vDataRow As DataRow
        vSQL = "select * FROM " & lsTablas(iMRep).Tabla_Parseada & " m where numero_reparacion='" & GPed(GPed.Row, vCNRep) & "' AND Referencia='" & aAlfGUtil(idxRefU).Text & "'"
        vDataRow = lsTablas(iMRep).LeerRegistro_GetRow(vSQL)
        If IsNothing(vDataRow) = False Then
            MsgBox("La referencia '" & aAlfGUtil(idxRefU).Text & "' ya esta grabada.", MsgBoxStyle.Exclamation)
            aAlfGUtil(idxRefU).Focus()
            Exit Sub
        End If
        '--------------------------------------------------------------------------
        '=========================================================================================



        '=========================================================================================
        'COMPROBAR SI ES CARENADO 
        '=========================================================================================
        'No permitir cantidad >1
        vSQL = "select " & fnSQLTipoSubTipoArticulo("'" & aAlfGUtil(idxRefU).Text & "'") & " as TipoSubTipo FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & aAlfGUtil(idxRefU).Text & "' and (Tipo+'-'+SubTipo)='" & strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado & "'"
        vDataRow = lsTablas(iArt).LeerRegistro_GetRow(vSQL)
        If IsNothing(vDataRow) = False Then
            If aNumGUtil(0).Value > 1 Then
                MsgBox("El carenado no puede tener cantidad mayor de 1.", MsgBoxStyle.Exclamation)
                aNumGUtil(0).Focus()
                Exit Sub
            End If

            '---- comprobar si tenemos el NSerie del emisor (Referencia recepcionada para reparar) --------
            If aAlf(4).Tag <> strTiposProductosConstantes.cProductoTerminado & "-" & strSubTiposProductosConstantes.cOtros Then 'EMISOR
                MsgBox("La referencia recepcionada debe ser de tipo 'FRHE'.", MsgBoxStyle.Exclamation)
                aAlfGUtil(idxRefU).Focus()
                Exit Sub
            End If

            If aAlf(14).Text = "" Then
                MsgBox("Falta NSerie del emisor.", MsgBoxStyle.Exclamation)
                aAlfGUtil(idxRefU).Focus()
                Exit Sub
            Else
                '---- COMPROBAR SI ES CORRECTO EL NSERIE DEL EMISOR -----------
                Dim vNSerie_Emisor_OK As String = fnComprobarNSerie()
                If vNSerie_Emisor_OK <> "" Then
                    MsgBox(vNSerie_Emisor_OK, MsgBoxStyle.Exclamation)
                    aAlfGUtil(idxRefU).Focus()
                    Exit Sub
                End If
                '---------------------------------------------------------------
            End If
            '----------------------------------------------------------------------------------------------

            aAlf(21).Text = GUtil(svUtil.Value, vCNSerU) 'nserie
            pnNSerieCarenado.Left = 0
            pnNSerieCarenado.Top = 0
            pnNSerieCarenado.BringToFront()
            aAlf(21).Focus()
            Exit Sub
        End If
        '=========================================================================================



        sbGrabarLineaMaterialUtilizado()



        ''''Try
        ''''    CGridUtil.BotonGrabarLinea()

        ''''    If SDbl(GUtil(svUtil.Value - 1, vCIdU)) <> 0 Then 'actualizar linea
        ''''        Dim vSET As String = "Fecha='" & fnValidaFecha(GUtil(svUtil.Value - 1, vCFecU), SentidoFecha.F_Grabar) & "',"
        ''''        vSET = vSET & "Referencia='" & GUtil(svUtil.Value - 1, vCRefU) & "',"
        ''''        vSET = vSET & "Cantidad='" & Replace(GUtil(svUtil.Value - 1, vCCanU), ",", ".") & "',"
        ''''        vSET = vSET & "Almacen='" & vConfig.AlmacenDef & "'"
        ''''        vSET = vSET & " WHERE id=" & GUtil(svUtil.Value - 1, vCIdU)
        ''''        fnUPDATE_Registro(iMRep, vSET)
        ''''    Else 'nueva linea
        ''''        fnINSERT_Materiales()

        ''''        '---- cargar ID en la grid -----
        ''''        Dim vReg As DataRow
        ''''        vSQL = "select max(id) as ID from " & lsTablas(iMRep).Tabla_Parseada & " where numero_reparacion='" & GPed(GPed.Row, vCNRep) & "'"
        ''''        vReg = lsTablas(iMRep).LeerRegistro_GetRow(vSQL)
        ''''        If IsNothing(vReg) = False Then
        ''''            GUtil(svUtil.Value - 1, vCIdU) = vReg("id")
        ''''        End If
        ''''        vReg = Nothing
        ''''        '-------------------------------------------------
        ''''    End If

        ''''    aFecGUtil(idxFecU).Focus()

        ''''Catch ex As Exception
        ''''    sbOnERROR(Name, ex.Message, ex.ToString)
        ''''End Try

    End Sub

#End Region



#Region "Grid Contactos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GCon_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GCon.AfterRowColChange

        Try

            CGridCon.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GCon_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GCon.Click
        aFecGCon(idxFecC).Focus()
    End Sub

    Private Sub svCon_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svCon.Scroll
        svCon_ValueChanged(sender, e)
    End Sub

    Private Sub svCon_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svCon.ValueChanged

        Try

            CGridCon.MueveScroll()
            If vCargandoGrid = True Then Exit Sub

            pnDesOpeContactos.Text = CGridCon.Text(svCon.Value, vCDesOpeC)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aFecGCon_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aFecGCon.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridCon.PrimerFecha Then CGridCon.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridCon.PrimerFecha Then CGridCon.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridCon.PrimerFecha Then svCon.Value = svCon.Maximum

                Case 36 'Inicio
                    If vIndice = CGridCon.PrimerFecha Then svCon.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aHorGCon_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aHorGCon.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    CGridCon.LineaAtras()

                Case 34 'AvPág
                    CGridCon.LineaAlante()

                Case 35 'Fin
                    svCon.Value = svCon.Maximum

                Case 36 'Inicio
                    svCon.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGCon_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGCon.Index(sender)

        Try
            Select Case vIndice
                Case idxOpeC  'Código trabajador
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGCon(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfGCon(1).Focus()
                    Else
                        aAlfGCon(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGCon_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGCon.Index(sender)

            Select Case vIndice
                Case idxOpeC  'operario
                    If aAlfGCon(vIndice).Text = "" Then
                        pnDesOpeContactos.Text = ""
                        Exit Sub
                    End If

                    aAlfGCon(vIndice).Text = aAlfGCon(vIndice).Text.PadLeft(aAlfGCon(vIndice).MaxLength, "0")

                    pnDesOpeContactos.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlfGCon(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlfGCon(vIndice).Text = ""
                        pnDesOpeContactos.Text = ""
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGCon_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGCon.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svCon.Value = 1

                Case 1 'fin
                    svCon.Value = svCon.Maximum

                Case 2 'RePag                
                    CGridCon.LineaAtras()

                Case 3 'AvPag
                    CGridCon.LineaAlante()

                Case 4 'Insert
                    CGridCon.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aFecGCon(0).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Eliminar registro seleccionado de 'Contactos realizados'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aFecGCon(idxFecC).Focus()
                        Exit Sub
                    End If

                    If SDbl(CGridCon.Text(GCon.Row, vCIdC)) = 0 Then
                        aAlfGCon(idxFecC).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iConRep).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iConRep).Tabla_Parseada & " WHERE Id=" & SDbl(CGridCon.Text(GCon.Row, vCIdC))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iConRep).Tabla & " eliminado.", vCodOper, "[Fecha=" & aFecGCon(0).Text & "][Hora=" & aHorGCon(0).Text & "]")
                        CGridCon.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    FocoGCon_Enter(sender, e)
            End Select

            aFecGCon(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGCon_Enter(sender As Object, e As System.EventArgs) Handles FocoGCon.Enter

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aFecGCon(0).Focus()
            Exit Sub
        End If



        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'HORA
        If aHorGCon(idxHorC).Text.Replace(":", "") = "" Then
            MsgBox("Introducir 'Hora'.", MsgBoxStyle.Exclamation)
            aHorGCon(idxHorC).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'Operario'
        If aAlfGCon(idxOpeC).Text = "" Then
            MsgBox("Seleccionar 'Operario'.", MsgBoxStyle.Exclamation)
            aAlfGCon(idxOpeC).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'Nota'
        If aAlfGCon(idxNotC).Text = "" Then
            MsgBox("Introducir 'Nota'.", MsgBoxStyle.Exclamation)
            aAlfGCon(idxNotC).Focus()
            Exit Sub
        End If
        '=========================================================================================

        Try
            CGridCon.BotonGrabarLinea()

            If SDbl(GCon(svCon.Value - 1, vCIdC)) <> 0 Then 'actualizar linea
                Dim vSET As String = "Fecha=" & fnValidaFecha(GCon(svCon.Value - 1, vCFecC), SentidoFecha.F_Grabar) & ","
                vSET = vSET & "Hora='" & GCon(svCon.Value - 1, vCHorC) & "',"
                vSET = vSET & "Operario='" & GCon(svCon.Value - 1, vCOpeC) & "',"
                vSET = vSET & "Notas='" & GCon(svCon.Value - 1, vCNotC) & "'"
                vSET = vSET & " WHERE id=" & GCon(svCon.Value - 1, vCIdC)
                fnUPDATE_Registro(iConRep, vSET)
            Else 'nueva linea
                fnINSERT_Contacto()

                '---- cargar ID en la grid -----
                Dim vReg As DataRow
                Dim vSQL As String = "select max(id) as ID from " & lsTablas(iConRep).Tabla_Parseada & " where numero_reparacion='" & GPed(GPed.Row, vCNRep) & "'"
                vReg = lsTablas(iConRep).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    GCon(svCon.Value - 1, vCIdC) = vReg("id")
                End If
                '-------------------------------------------------
            End If

            '---- cargar los valores de columnas ocultas -----            
            GCon(svCon.Value - 1, vCDesOpeC) = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "nombre", "codigo='" & GCon(svCon.Value - 1, vCOpeC) & "'")
            '-------------------------------------------------

            aFecGCon(idxFecC).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Opt"

    Private Sub Me_aOpt_SicoOption_Click(sender As Object, e As EventArgs) Handles Me.aOpt_SicoOption_Click

        If aOpt(0).Checked = True Then
            pnFiltro.Visible = False
            sbLeerOrdenes()
        Else
            pnFiltro.Visible = True
            aAlf(19).Text = "*"
            pnDesRefFiltro.Text = "(* - Todas las referencias)"
            aFec(1).Text = DateAdd(DateInterval.Year, -1, Now.Date)
            aFec(2).Text = Now.Date

            sbLeerOrdenes()
        End If

        GPed.Focus()

    End Sub

#End Region



#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Try

            Select Case Tab.SelectedIndex
                Case 0 'pedidos
                    GPed.Focus()

                Case 1 'detalle                    
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando reparación...")
                    sbLeerReparacion(GPed(GPed.Row, vCNRep))
                    sbMostrarMensaje(eTipoMensaje.Info, False)
                    aAlf(1).Focus()
                    'GDet.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Tab Detalle Reparacion"

    Private Sub TabDetalleReparacion_Click(sender As Object, e As EventArgs) Handles TabDetalleReparacion.Click

        Select Case TabDetalleReparacion.SelectedIndex
            Case 0 'Datos recepcion
                'aAlfGE(0).Focus()
                aAlf(1).Focus()

            Case 1 'datos reparacion
                aFecGTra(0).Focus()
        End Select

    End Sub

#End Region



    '=======================================================================================================



#Region "Funciones"

    Private Function fnDatosObligatorios(pCierre As Boolean) As Boolean

        fnDatosObligatorios = False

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
                Exit Function
            End If

            If aAlf(1).Text = "" Then 'transporte recepcion
                MsgBox("Introducir 'Transporte'.", MsgBoxStyle.Exclamation)
                aAlf(1).Focus()
                Exit Function
            End If

            If aAlf(3).Text = "" Then 'cliente
                MsgBox("Introducir 'Cliente'.", MsgBoxStyle.Exclamation)
                aAlf(3).Focus()
                Exit Function
            End If

            If aAlf(4).Text = "" Then
                MsgBox("Introducir 'Referencia'.", MsgBoxStyle.Exclamation)
                aAlf(4).Focus()
                Exit Function
            End If

            If aAlf(15).Text = "" Then
                MsgBox("Introducir 'Motivo recepción'.", MsgBoxStyle.Exclamation)
                aAlf(15).Focus()
                Exit Function
            End If

            '---- COMPROBAR NSERIE --------                    
            vTraspasa = fnComprobarNSerie()
            If vTraspasa <> "" Then
                MsgBox(vTraspasa, MsgBoxStyle.Exclamation)
                vTraspasa = ""
                aAlf(14).Focus()
                Exit Function
            End If
            '------------------------------

            '---- COMPROBAR DATOS OBLIGATORIOS PARA CIERRE DE LA REPARACION -----------------
            If pCierre = True Then
                If aAlf(16).Text = "" Then 'motivo reparacion
                    MsgBox("Introducir 'Motivo reparación'.", MsgBoxStyle.Exclamation)
                    aAlf(16).Focus()
                    Exit Function
                End If

                If aAlf(17).Text = "" Then 'transporte envio
                    MsgBox("Seleccionar 'Transporte envío'.", MsgBoxStyle.Exclamation)
                    aAlf(17).Focus()
                    Exit Function
                End If

                If aAlf(18).Text = "" Then 'operario cierre
                    MsgBox("Introducir 'Operario cierre'.", MsgBoxStyle.Exclamation)
                    aAlf(18).Focus()
                    Exit Function
                End If
            End If
            '-------------------------------------------------------------------------------
            '================================================================================

            fnDatosObligatorios = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Function

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    ''' <summary>
    ''' Guarda en variable global el tipoNserie. Y establece en la variable 'vTabla' el nombre de la tabla necesaria.
    ''' </summary>
    ''' <param name="tabla"></param>
    ''' <param name="nSerie"></param>
    ''' <returns></returns>
    Private Function fnObtenerTipoNserie(ByRef tabla As String, nSerie As String) As String
        '=================================================================================
        'OBTENER EL TIPO DE Nº DE SERIE INTRODUCIDO
        '=================================================================================
        Try

            If nSerie <> "" Then 'NSERIE
                If nSerie.Length < strTipoTag.Emisor.Length Then
                    fnObtenerTipoNserie = "Nº de Serie RFID no valido. (Demasiado corto)."
                    Exit Function
                End If

                If nSerie.Substring(0, strTipoTag.Emisor.Length) = strTipoTag.Emisor Then
                    vTipoNSerie = strTipoTag.Emisor
                    tabla = lsTablas(iEmi).Tabla_Parseada

                    If nSerie.Length < 15 Then
                        fnObtenerTipoNserie = "Nº de Serie RFID no valido. (Demasiado corto)."
                        Exit Function
                    End If
                Else
                    If nSerie.Substring(0, strTipoTag.Carenado.Length) = strTipoTag.Carenado Then
                        vTipoNSerie = strTipoTag.Carenado
                        tabla = lsTablas(iCar).Tabla_Parseada

                        If nSerie.Length < 15 Then
                            fnObtenerTipoNserie = "Nº de Serie RFID no valido. (Demasiado corto)."
                            Exit Function
                        End If
                    Else
                        If nSerie.Substring(0, strTipoTag.PComercial.Length) = strTipoTag.PComercial Then
                            vTipoNSerie = strTipoTag.PComercial
                            tabla = lsTablas(iPCo).Tabla_Parseada

                            If nSerie.Length < 13 Then
                                fnObtenerTipoNserie = "Nº de Serie RFID no valido. (Demasiado corto)."
                                Exit Function
                            End If

                        Else 'nº de serie no valido
                            fnObtenerTipoNserie = "Nº de Serie RFID no valido."
                            Exit Function
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Obteniendo tipo nSerie] - " & ex.ToString)
        End Try
        '=================================================================================

    End Function

    Private Function fnComprobarNSerie() As String
        Dim vTabla As String = ""
        Dim vReg As DataRow

        fnComprobarNSerie = ""
        vTipoNSerie = ""



        '=================================================================================
        'OBTENER EL TIPO DE Nº DE SERIE INTRODUCIDO
        '=================================================================================
        Try

            fnComprobarNSerie = fnObtenerTipoNserie(vTabla, aAlf(14).Text)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Verificando NSerie] - " & ex.ToString)
        End Try
        '=================================================================================



        '=================================================================================
        'Buscar la referencia 
        '(Comprobar si el Nserie se corresponde con la referencia)
        '=================================================================================
        Try

            If aAlf(4).Text = "" Then 'no hay referencia seleccionada
                If aAlf(14).Text <> "" Then 'NSERIE
                    Dim vSQLDescripcion As String = "isnull((select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=a.referencia),a.referencia + ' - <<REFERENCIA NO EXISTE>>') AS Descripcion"
                    Dim vSQLTipo As String = fnSQLTipoSubTipoArticulo("a.referencia") & " AS TipoSubTipo"
                    vSQL = "select referencia, " & vSQLDescripcion & "," & vSQLTipo & " FROM " & vTabla & " a where NSerie='" & aAlf(14).Text & "'"
                    vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = False Then
                        aAlf(4).Text = vReg("referencia")
                        pnDesReferencia.Text = vReg("descripcion")
                        aAlf(4).Tag = vReg("TipoSubTipo")
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Buscando referencia][vSQL=" & vSQL & "] - " & ex.ToString)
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

            Case strTiposProductosConstantes.cProductoComercial & "-" & strSubTiposProductosConstantes.cOtros 'PRODUCTO COMERCIAL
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

    Private Function fnINSERT_Trabajos() As Boolean
        Dim vSQL As String = ""

        fnINSERT_Trabajos = False

        vSQL = "INSERT INTO " & lsTablas(iTRep).Tabla_Parseada & " (Numero_Reparacion,
                                                                    Fecha,
                                                                    HoraInicio,
                                                                    HoraFin,
                                                                    Operario,
                                                                    TrabajoRealizado)                                                                                                                                                                                                   
                                                             VALUES('" & GPed(GPed.Row, vCNRep) & "'," & 'Numero_Reparacion                                                                   
                                                                   "'" & fnValidaFecha(GTra(svTra.Value - 1, vCFecT), SentidoFecha.F_Grabar) & "'," & 'Fecha
                                                                   "'" & GTra(svTra.Value - 1, vCHorIT) & "'," & 'Hora inicio
                                                                   "'" & GTra(svTra.Value - 1, vCHorFT) & "'," & 'Hora fin
                                                                   "'" & GTra(svTra.Value - 1, vCOpeT) & "'," & 'Operario                                                                                                                                     
                                                                   "'" & GTra(svTra.Value - 1, vCReaT) & "')"  'Trabajo realizado                                                                                                                                                                                                                                                                           

        Try

            If lsTablas(iTRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iTRep), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iTRep).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Trabajos = True
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iTRep).Tabla & " grabado.", vCodOper, "[Numero_Reparacion=" & GPed(GPed.Row, vCNRep) & "][Operario=" & GTra(svTra.Value - 1, vCOpeT) & "][TrabajoRealizado=" & GTra(svTra.Value - 1, vCReaT) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Private Function fnINSERT_Materiales() As Boolean
        Dim vSQL As String = ""

        fnINSERT_Materiales = False

        vSQL = "INSERT INTO " & lsTablas(iMRep).Tabla_Parseada & " (Numero_Reparacion,
                                                                    Fecha,
                                                                    Referencia,
                                                                    Cantidad,
                                                                    Almacen,
                                                                    Nserie) 
                                                             VALUES('" & GPed(GPed.Row, vCNRep) & "'," & 'Numero_Reparacion                                                                                                                                                                                                                                                                           
                                                                   "'" & fnValidaFecha(GUtil(svUtil.Value - 1, vCFecU), SentidoFecha.F_Grabar) & "'," & 'fecha
                                                                   "'" & GUtil(svUtil.Value - 1, vCRefU) & "'," & 'referencia
                                                                   "'" & Replace(GUtil(svUtil.Value - 1, vCCanU), ",", ".") & "'," &  'cantidad
                                                                   "'" & vConfig.AlmacenDef & "'," &  'almacen
                                                                   "'" & vNSerieMatUtilizado & "')"  'nserie

        Try

            If lsTablas(iMRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iMRep), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iMRep).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Materiales = True
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iMRep).Tabla & " grabado.", vCodOper, "[Numero_Reparacion=" & GPed(GPed.Row, vCNRep) & "][Referencia=" & GUtil(svUtil.Value - 1, vCRefU) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Private Function fnINSERT_Contacto() As Boolean
        Dim vSQL As String = ""

        fnINSERT_Contacto = False

        vSQL = "INSERT INTO " & lsTablas(iConRep).Tabla_Parseada & " (Numero_Reparacion,
                                                                    Fecha,
                                                                    Hora,
                                                                    Operario,
                                                                    Notas)                                                                    
                                                             VALUES('" & GPed(GPed.Row, vCNRep) & "'," & 'Numero_Reparacion                                                                   
                                                                   "'" & fnValidaFecha(GCon(svCon.Value - 1, vCFecC), SentidoFecha.F_Grabar) & "'," & 'Fecha
                                                                   "'" & GCon(svCon.Value - 1, vCHorC) & "'," & 'Hora                                                                   
                                                                   "'" & GCon(svCon.Value - 1, vCOpeC) & "'," & 'Operario                                                                                                                                                                                                        
                                                                   "'" & GCon(svCon.Value - 1, vCNotC) & "')"  'Nota

        Try

            If lsTablas(iConRep).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iConRep), Name, "[vSQL=" & vSQL & "] - " & lsTablas(iConRep).ErrorSQL)
                Exit Function
            Else
                fnINSERT_Contacto = True
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iConRep).Tabla & " grabado.", vCodOper, "[Numero_Reparacion=" & GPed(GPed.Row, vCNRep) & "][Operario=" & GCon(svCon.Value - 1, vCOpeC) & "][Notas=" & GCon(svCon.Value - 1, vCNotC) & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

    Private Function fnActualizarNumeradorPed() As String
        Dim vNumerador As String = ""

        fnActualizarNumeradorPed = ""

        Try

            If lsTablas(iNDocE).GetEqual("Serie='" & vConfig.SerieReparaciones & "'") = True Then
                '---- ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO ---------------
                Do Until fnControlBloqueos(iNDocE, "") = False
                    'bloqueo
                Loop

                vNumerador = (lsTablas(iNDocE).Fila("UltNumPCli") + 1).ToString.PadLeft(6, "0")

                '---- Comprobar si existe documento con el nuevo numerador --------------------
                Do Until IsNothing(lsTablas(iCPCli).LeerRegistro_GetRow(lsTablas(iCPCli).Tabla_Parseada, "Serie='" & vConfig.SerieReparaciones & "' AND Numero='" & vNumerador & "' AND Año='" & vAnoCurso & "'"))
                    vNumerador = vNumerador + 1
                Loop
                '------------------------------------------------------------------------------

                lsTablas(iNDocE).Fila("UltNumPCli") = vNumerador
                lsTablas(iNDocE).Update()
                If lsTablas(iNDocE).Status <> 0 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & vConfig.SerieReparaciones & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Else
                    fnActualizarNumeradorPed = vNumerador
                End If
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & vConfig.SerieReparaciones & "]")
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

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

    Private Sub sbConfiguraTitulosGridTrabajos()

        Try
            CGridTra.Tabla = GTra
            CGridTra.Flechas = svTra
            CGridTra.Boton = FocoGTra
            CGridTra.Forma = Me
            CGridTra.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridTra.AnchoColumnaFija = 0
            CGridTra.LabelCont = BotoneraGTra
            CGridTra.MostrarCeroEnColumnas = ""
            CGridTra.AparienciaCajasAutomatica = False
            CGridTra.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos

            If CfgGriD.CapturaEnGrid = True Then
                CGridTra.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridTra.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridTra)

            CGridTra.CtrlTexto = aAlfGTra
            CGridTra.CtrlNumero = aNumGTra
            CGridTra.CtrlFecha = aFecGTra
            CGridTra.CtrlHora = aHorGTra

            CGridTra.PrimerText = 0
            CGridTra.PrimerFecha = 0
            CGridTra.PrimerHora = 0

            'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            Dim vAlto As Integer = pnTrabajos.Height - pnTrabajos.FormAnchoBarra - BotoneraGTra.Height - aFecGTra(0).Height
            Dim vNLineas As Integer = Int((vAlto - GTra.get_RowHeight(0)) / GTra.get_RowHeight(1))
            CGridTra.NumLineas = vNLineas - 1



            ' Titulos: Cabeceras de la Grid            
            '                     0     1    2     3          4          5     6      
            CGridTra.Titulos = "Fecha|H.Ini|H.Fin|Ope|Trabajo realizado|Id|DesOperario"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4
            CGridTra.NumCar = "1005050240"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1 2 3 4 
            CGridTra.Decimales = "0000000060"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01234
            CGridTra.Alinear = "22220"
            CGridTra.AlinearCab = "22220"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01234
            CGridTra.TipoCampo = "FHHAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridTra.NumCol = 7
            CGridTra.ColInvisible = 2

            CGridTra.Config_Grid()

            GTra.ExtendLastCol = True
            aAlfGUtil(idxDesU).ReadOnly = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridUtilizado()

        Try
            CGridUtil.Tabla = GUtil
            CGridUtil.Flechas = svUtil
            CGridUtil.Boton = FocoGUtil
            CGridUtil.Forma = Me
            CGridUtil.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridUtil.AnchoColumnaFija = 0
            CGridUtil.LabelCont = BotoneraGUtil
            CGridUtil.MostrarCeroEnColumnas = ""
            CGridUtil.AparienciaCajasAutomatica = False
            CGridUtil.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos

            If CfgGriD.CapturaEnGrid = True Then
                CGridUtil.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridUtil.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridUtil)

            CGridUtil.CtrlTexto = aAlfGUtil
            CGridUtil.CtrlNumero = aNumGUtil
            CGridUtil.CtrlFecha = aFecGUtil
            'CGridUtil.CtrlHora = aHorGTra

            CGridUtil.PrimerText = 0
            CGridUtil.PrimerNum = 0
            CGridUtil.PrimerFecha = 0
            'CGridUtil.PrimerHora = 0

            'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            Dim vAlto As Integer = pnReferenciasUtilizadas.Height - pnReferenciasUtilizadas.FormAnchoBarra - BotoneraGUtil.Height - aAlfGUtil(idxRefU).Height
            Dim vNLineas As Integer = Int((vAlto - GUtil.get_RowHeight(0)) / GUtil.get_RowHeight(1))
            CGridUtil.NumLineas = vNLineas - 1



            ' Titulos: Cabeceras de la Grid            
            '                      0        1          2         3      4   5
            CGridUtil.Titulos = "Fecha|Referencia|Descripción|Cantidad|Id|NSerie"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3
            CGridUtil.NumCar = "10153508"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                       0 1 2                 3 
            CGridUtil.Decimales = "000015" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                    0123
            CGridUtil.Alinear = "2001"
            CGridUtil.AlinearCab = "2001"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                      0123
            CGridUtil.TipoCampo = "FAAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridUtil.NumCol = 6
            CGridUtil.ColInvisible = 2

            CGridUtil.Config_Grid()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbConfiguraTitulosGridContactos()

        Try
            CGridCon.Tabla = GCon
            CGridCon.Flechas = svCon
            CGridCon.Boton = FocoGCon
            CGridCon.Forma = Me
            CGridCon.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridCon.AnchoColumnaFija = 0
            CGridCon.LabelCont = BotoneraGCon
            CGridCon.MostrarCeroEnColumnas = ""
            CGridCon.AparienciaCajasAutomatica = False
            CGridCon.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos

            If CfgGriD.CapturaEnGrid = True Then
                CGridCon.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridCon.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridCon)

            CGridCon.CtrlTexto = aAlfGCon
            CGridCon.CtrlFecha = aFecGCon
            CGridCon.CtrlHora = aHorGCon

            CGridCon.PrimerText = 0
            CGridCon.PrimerFecha = 0
            CGridCon.PrimerHora = 0

            'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            Dim vAlto As Integer = pnContactos.Height - pnContactos.FormAnchoBarra - BotoneraGCon.Height - aFecGCon(0).Height
            Dim vNLineas As Integer = Int((vAlto - GCon.get_RowHeight(0)) / GCon.get_RowHeight(1))
            CGridCon.NumLineas = vNLineas - 1



            ' Titulos: Cabeceras de la Grid            
            '                     0    1    2   3    4      5
            CGridCon.Titulos = "Fecha|Hora|Ope|Nota|Id|DesOperario"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGridCon.NumCar = "10050290"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1 2 3
            CGridCon.Decimales = "00000010"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   0123
            CGridCon.Alinear = "2220"
            CGridCon.AlinearCab = "2220"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     0123
            CGridCon.TipoCampo = "FHAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridCon.NumCol = 6
            CGridCon.ColInvisible = 2

            CGridCon.Config_Grid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridOrdenes()

        Try
            CGridPed.Tabla = GPed
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGridPed.Forma = Me
            CGridPed.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGridPed.LabelCont = BotoneraG
            CGridPed.MostrarCeroEnColumnas = ""
            CGridPed.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridPed)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            CGridPed.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                     0     1      2       3         4          5         6      7       8
            'CGridPed.Titulos = "Estado|Fecha|Hora|Nº Orden|Cliente|Referencia|Descripción|Cantidad|Id|TipoProducto"
            '                  0  1     2       3       4              5              6           7           8           9               10                 11
            CGridPed.Titulos = "|Sel|Estado|Doc.Abono|Fecha|Transporte Recepción|Nº Expedición|Nº Albarán|Nº Serie|Nombre Cliente|Descripción Artículo|Nº Reparación"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5  6  7  8  9  0  1
            CGridPed.NumCar = "000001001012010025020020015040030020"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2 3 4 5 6 7 8 9 0 1
            CGridPed.Decimales = "000000000000000000000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345678901
            CGridPed.Alinear = "022220000000"
            CGridPed.AlinearCab = "022220000000"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345678901
            CGridPed.TipoCampo = "ACCAFAAAAAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 12
            CGridPed.ColInvisible = 0

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGridPed.ColorLineaPar = Color.White
            CGridPed.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------          

            CGridPed.Config_Grid()

            CGridPed.ListaDeImagenes(vCSel, ImageListSelec)
            CGridPed.ListaDeImagenes(vCEst, ImageListEstado)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            'ocultar primera columna (para que al hacer click sobre la cabecera para ordenar no marque el check, ya que el .col=0)
            GPed.set_ColHidden(vCOculta, True)

            '---- Ancho Grid --------------------------------------------
            GPed.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GPed.Cols - (CGridPed.ColInvisible + 1)
                vAncho = vAncho + GPed.ColumnCollection(i).Width
            Next
            GPed.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

            'GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCEst, GPed.Rows - 1, vCEst) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            GPed.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerReparacion(pNReparacion As String)
        'Dim vLineaGrid As Integer = 0
        'Dim vSQL As String = ""
        Dim vRegRep As DataRow
        Dim vSQL As String = ""
        Dim vRegCli As DataRow
        Dim vRegPed As DataRow

        pnModeloEsc.Left = pnModeloEsc.Width * (-1)
        pnNSerieCarenado.Height = pnReferenciasUtilizadas.Height
        pnNSerieCarenado.Width = pnReferenciasUtilizadas.Width
        pnNSerieCarenado.Left = pnNSerieCarenado.Width * (-1)

        '===================================================================================
        'LEER REGISTRO DE REPARACION
        '===================================================================================
        vSQL = "select * from " & lsTablas(iRep).Tabla_Parseada & " where Numero_reparacion='" & pNReparacion & "'"
        vRegRep = lsTablas(iRep).LeerRegistro_GetRow(vSQL)
        If IsNothing(vRegRep) Then
            sbGrabarSicoLog(Name, "Error al leer reparacion.", "[vsQL=" & vSQL & "]")
            MsgBox("Error al leer registro de reparación número '" & pNReparacion & "'.", MsgBoxStyle.Critical)
            Exit Sub
        End If
        '===================================================================================



        '===================================================================================
        'DATOS RECEPCION
        '===================================================================================
        aFec(0).Text = fnValidaFecha(vRegRep("fechaRecepcion"), SentidoFecha.F_Leer)
        aHor(0).Text = vRegRep("HoraRecepcion")
        aAlf(0).Text = vRegRep("Operario")
        pnDesRecepcionadoPor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "codigo='" & aAlf(0).Text & "'")
        aAlf(1).Text = vRegRep("TransporteRecepcion")
        pnDesTransporte.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "codigo='" & aAlf(1).Text & "'")
        aAlf(2).Text = vRegRep("NExpedicion")
        aAlf(20).Text = vRegRep("NAlbaran")
        pnNreparacion.Text = vRegRep("Numero_Reparacion")
        '===================================================================================



        '===================================================================================
        'DATOS CLIENTE
        '===================================================================================
        aAlf(3).Text = vRegRep("cliente")
        aAlf(3).Tag = vRegRep("cliente") 'para comprobar si se cambia el cliente
        aAlf(5).Text = vRegRep("nombreCli")
        aAlf(6).Text = vRegRep("razonCli")
        aAlf(7).Text = vRegRep("DireccionCli")
        aAlf(8).Text = vRegRep("CPCli")
        aAlf(9).Text = vRegRep("poblacionCli")
        aAlf(10).Text = vRegRep("provinciaCli")
        aAlf(11).Text = vRegRep("NIFCli")
        aAlf(12).Text = vRegRep("TelefonoCli")

        ' Eduardo Para Iva del Pais
        aCbo(0).SelectedValue = "ES"
        chkIvaPais.Checked = False

        ' Se lee datos del cliente
        vSQL = "select * from " & lsTablas(iCli).Tabla_Parseada & " where Codigo='" & aAlf(3).Text & "'"
        vRegCli = lsTablas(iCli).LeerRegistro_GetRow(vSQL)
        If Not IsNothing(vRegCli) Then
            aCbo(0).SelectedValue = vRegCli("Pais")
            chkIvaPais.Checked = vRegCli("FraIvaPais")
        End If

        ' Se len datos de pedido. Si tuviese para cogesr el Iva
        vSQL = "select * from " & lsTablas(iCPCli).Tabla_Parseada & " where NReparacion='" & pNReparacion & "'"
        vRegPed = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)
        If Not IsNothing(vRegPed) Then
            aCbo(0).SelectedValue = vRegPed("Pais")
            chkIvaPais.Checked = vRegPed("UsarIvaPais")
        End If
        '+++

        sbRecargarIvaPais() ' Se recarga el iva del pais.
        '===================================================================================



        '===================================================================================
        'DATOS PARA REPARACION
        '===================================================================================
        aAlf(4).Text = vRegRep("referencia")
        sbLeerReferencia()
        aAlf(14).Text = vRegRep("NSerie")
        aAlf(13).Text = vRegRep("NSerie_anterior")
        aAlf(15).Text = vRegRep("MotivoRecepcion")
        aMul(0).Text = vRegRep("Observaciones")
        '===================================================================================



        '===================================================================================
        'DATOS REPARACION
        '===================================================================================
        aAlf(16).Text = vRegRep("MotivoReparacion")
        aAlf(17).Text = vRegRep("TransporteEnvio")
        pnDesTransEnvio.Text = lsTablas(iATr).Leer_Registro_Libre(lsTablas(iATr).Tabla, "Nombre", "codigo='" & aAlf(17).Text & "'")
        aAlf(18).Text = vRegRep("OperarioCierre")
        pnDesOpeCierre.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "codigo='" & aAlf(18).Text & "'")
        aFec(3).Text = fnValidaFecha(vRegRep("FechaFin"), SentidoFecha.F_Leer)
        aHor(1).Text = vRegRep("HoraFin")
        '===================================================================================



        sbLeerTrabajos(pNReparacion) 'LEER TRABAJOS REALIZADOS
        sbLeerMaterialesUtilizados(pNReparacion) 'mkateriales utilizados
        sbLeerContactos(pNReparacion) 'LEER CONTACTOS REALIZADOS



        '===================================================================================
        'COMPROBAR SI ESTA FINALIZADA
        '(Finalizada=Solo consulta)
        '(Se permite modificar si esta "En curso" o "En expedicion").
        '===================================================================================
        If aOpt(0).Checked = True Or vRegRep("estado") = eEstadoReparaciones.EnviadoExpedicion Then
            pnDatosREcepcion.Enabled = True
            pnDatosCliente.Enabled = True
            pnDatosReparacion.Enabled = True
            pnObservaciones.Enabled = True

            pnTrabajos.Enabled = True
            pnReferenciasUtilizadas.Enabled = True
            pnContactos.Enabled = True
            pnCierre.Enabled = True

            aBtn(0).Visible = True 'grabar

            If vRegRep("estado") = eEstadoReparaciones.EnviadoExpedicion Then
                'NO MOSTRAR OPCIONES CUANDO (ESTADO = EN EXPEDICION) 
                '(Solo grabar)
                aBtn(3).Visible = False  'desechar
                aBtn(4).Visible = False 'expedicion
                aBtn(5).Visible = False  'almacen
            Else
                aBtn(3).Visible = True  'desechar
                aBtn(4).Visible = True 'expedicion
                aBtn(5).Visible = True  'almacen
            End If
        Else
            pnDatosREcepcion.Enabled = False
            pnDatosCliente.Enabled = False
            pnDatosReparacion.Enabled = False
            pnObservaciones.Enabled = False

            pnTrabajos.Enabled = False
            pnReferenciasUtilizadas.Enabled = False
            pnContactos.Enabled = False
            pnCierre.Enabled = False

            aBtn(0).Visible = False 'grabar
            aBtn(3).Visible = False 'desechar
            aBtn(4).Visible = False 'expedicion
            aBtn(5).Visible = False 'almacen
        End If
        '===================================================================================

        TabDetalleReparacion.SelectTab(0)

    End Sub

    Private Sub sbLeerTrabajos(pNReparacion As String)

        Try

            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================                        
            vCargandoGrid = True
            Dim vLineaGrid As Integer = 0
            Dim vSQLNombreOpe As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=r.operario),'<NO EXISTE>') as NombreOpe"
            Dim vSQL As String = "select *," & vSQLNombreOpe & " FROM " & lsTablas(iTRep).Tabla_Parseada & " r where numero_reparacion='" & pNReparacion & "' order by Fecha,HoraInicio"

            ReDim Gridarray(0 To GTra.Cols - 1)
            CGridTra.RefrescarScroll = False
            svTra.Maximum = 1
            CGridTra.Borra_Grid()

            Try
                lsTablas(iTRep).Lector_Cargar(vSQL)

                Do Until lsTablas(iTRep).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Gridarray(vCFecT) = fnValidaFecha(lsTablas(iTRep).Lector("fecha"), SentidoFecha.F_Leer)
                    Gridarray(vCHorIT) = lsTablas(iTRep).Lector("HoraInicio")
                    Gridarray(vCHorFT) = lsTablas(iTRep).Lector("HoraFin")
                    Gridarray(vCOpeT) = lsTablas(iTRep).Lector("Operario")
                    Gridarray(vCReaT) = lsTablas(iTRep).Lector("TrabajoRealizado")
                    Gridarray(vCDesOpeT) = lsTablas(iTRep).Lector("NombreOpe")
                    Gridarray(vCIdT) = lsTablas(iTRep).Lector("id")

                    CGridTra.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGridTra.FinCargaLineas(vLineaGrid + 1)
                CGridTra.RefrescarScroll = True
                svTra.Value = vLineaGrid + 1

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iTRep).Lector_Cerrar()
            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vCargandoGrid = False

    End Sub

    Private Sub sbLeerMaterialesUtilizados(pNReparacion As String)

        Try

            vNSerieMatUtilizado = ""

            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================                        
            vCargandoGrid = True

            Dim vLineaGrid As Integer = 0
            Dim vSQLDesRef As String = "isnull((select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=r.referencia),'') as DesRef"
            Dim vSQL As String = "select *," & vSQLDesRef & " FROM " & lsTablas(iMRep).Tabla_Parseada & " r where numero_reparacion='" & pNReparacion & "' order by id"

            ReDim Gridarray(0 To GUtil.Cols - 1)
            CGridUtil.RefrescarScroll = False
            svUtil.Maximum = 1
            CGridUtil.Borra_Grid()

            Try
                lsTablas(iMRep).Lector_Cargar(vSQL)

                Do Until lsTablas(iMRep).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Gridarray(vCFecU) = fnValidaFecha(lsTablas(iMRep).Lector("fecha"), SentidoFecha.F_Leer)
                    Gridarray(vCRefU) = lsTablas(iMRep).Lector("referencia")
                    Gridarray(vCCanU) = lsTablas(iMRep).Lector("cantidad")
                    Gridarray(vCDesRU) = lsTablas(iMRep).Lector("DesRef")
                    Gridarray(vCIdU) = lsTablas(iMRep).Lector("id")
                    Gridarray(vCNSerU) = lsTablas(iMRep).Lector("Nserie")

                    CGridUtil.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGridUtil.FinCargaLineas(vLineaGrid + 1)
                CGridUtil.RefrescarScroll = True
                svUtil.Value = vLineaGrid + 1

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iMRep).Lector_Cerrar()
            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vCargandoGrid = False

    End Sub

    Private Sub sbLeerContactos(pNReparacion As String)

        Try

            '============================================================================================================
            'LEER LINEAS
            '============================================================================================================                        
            vCargandoGrid = True
            Dim vLineaGrid As Integer = 0
            Dim vSQLNombreOpe As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=c.operario),'<NO EXISTE>') as NombreOpe"
            Dim vSQL As String = "select *," & vSQLNombreOpe & " FROM " & lsTablas(iConRep).Tabla_Parseada & " c where numero_reparacion='" & pNReparacion & "' order by Fecha,Hora"

            ReDim Gridarray(0 To GCon.Cols - 1)
            CGridCon.RefrescarScroll = False
            svCon.Maximum = 1
            CGridCon.Borra_Grid()

            Try
                lsTablas(iConRep).Lector_Cargar(vSQL)

                Do Until lsTablas(iConRep).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Gridarray(vCFecC) = fnValidaFecha(lsTablas(iConRep).Lector("fecha"), SentidoFecha.F_Leer)
                    Gridarray(vCHorC) = lsTablas(iConRep).Lector("Hora")
                    Gridarray(vCOpeC) = lsTablas(iConRep).Lector("Operario")
                    Gridarray(vCNotC) = lsTablas(iConRep).Lector("Notas")
                    Gridarray(vCDesOpeC) = lsTablas(iConRep).Lector("NombreOpe")
                    Gridarray(vCIdC) = lsTablas(iConRep).Lector("id")

                    CGridCon.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGridCon.FinCargaLineas(vLineaGrid + 1)
                CGridCon.RefrescarScroll = True
                svCon.Value = vLineaGrid + 1

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iConRep).Lector_Cerrar()
            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vCargandoGrid = False

    End Sub

    Private Sub sbLeerOrdenes()
        Dim vLineaGrid As Short = 0
        Dim vSQLDesArticulo As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=r.referencia),r.referencia + '') AS DesArticulo"
        Dim vSQLDesTransporte As String = "isnull((select Nombre from " & lsTablas(iATr).Tabla_Parseada & " where codigo=r.TransporteRecepcion),r.TransporteRecepcion + '') AS DesTransporte"
        Dim vSQL As String = ""
        Dim vFiltro As String = ""

        '===========================================================================================
        'COMPONER EL FILTRO
        '===========================================================================================
        If aOpt(0).Checked = True Then 'en curso
            vFiltro = "Estado='" & eEstadoReparaciones.EnCurso & "' OR Estado='" & eEstadoReparaciones.Abonada & "'"
        Else
            vFiltro = "Estado<>'" & eEstadoReparaciones.EnCurso & "' AND Estado<>'" & eEstadoReparaciones.Abonada & "' AND FechaRecepcion>=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " AND FechaRecepcion<=" & fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar)
            If aAlf(19).Text <> "*" Then
                vFiltro = vFiltro & " AND Referencia='" & aAlf(19).Text & "'"
            End If
        End If
        '===========================================================================================

        vSQL = "SELECT *," & vSQLDesArticulo & "," & vSQLDesTransporte & " FROM " & lsTablas(iRep).Tabla_Parseada & " r WHERE " & vFiltro & " ORDER BY FechaRecepcion DESC,HoraRecepcion DESC"

        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando...", False)

        vSeleccionados = 0

        CGridPed.Borra_Grid()
        GPed.ScrollBars = ScrollBars.None
        GPed.Rows = 100000
        GPed.BeginUpdate()

        fnAbreTablaAux(iAux1, iRep, Name)

        Try
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GPed(vLineaGrid, vCSel) = ""
                    GPed(vLineaGrid, vCEst) = ""
                    GPed(vLineaGrid, vCDocAbono) = lsTablas(iAux1).Lector("DocAbono")
                    GPed(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iAux1).Lector("fechaRecepcion"), SentidoFecha.F_Leer)
                    GPed(vLineaGrid, vCTrans) = lsTablas(iAux1).Lector("DesTransporte")
                    GPed(vLineaGrid, vCNExp) = lsTablas(iAux1).Lector("NExpedicion")
                    GPed(vLineaGrid, vCNAlb) = lsTablas(iAux1).Lector("NAlbaran")
                    GPed(vLineaGrid, vCNSerie) = lsTablas(iAux1).Lector("NSerie")
                    GPed(vLineaGrid, vCCli) = lsTablas(iAux1).Lector("NombreCli")
                    GPed(vLineaGrid, vCDes) = lsTablas(iAux1).Lector("DesArticulo")
                    GPed(vLineaGrid, vCNRep) = lsTablas(iAux1).Lector("Numero_reparacion")

                    '---- Col. seleccion -----------------------
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSel) = ImageListSelec.Images(0)
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    '-------------------------------------------

                    '---- Col. Estado ---------------------------
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCEst) = ImageListEstado.Images(CInt(lsTablas(iAux1).Lector("estado")))
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCEst) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
                    '--------------------------------------------
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        GPed.EndUpdate()
        GPed.Rows = vLineaGrid + 1

        lsTablas(iAux1).Lector_Cerrar()

        If GPed.Rows = 1 Then GPed.Rows = 2

        GPed.ScrollBars = ScrollBars.Both

        GPed.Row = 1

        If IsNothing(GPed(GPed.Row, vCFec)) Then
            tpDetalle.Parent = Nothing
        Else
            tpDetalle.Parent = Tab
            Tab.TabPages(1).Text = "Detalle de la reparación"
        End If

        sbMostrarMensaje(eTipoMensaje.Info, False)

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGridPed.Borra_Grid()
            tpDetalle.Parent = Nothing

            CGridTra.Borra_Grid()
            CGridUtil.Borra_Grid()
            pnDesOpeTrabajos.Text = ""

            aCbo(0).SelectedValue = "ES"
            chkIvaPais.Checked = False

            'CGridRec.Borra_Grid()

            Tab.SelectTab(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbLeerReferenciaUtilizada()

        If aAlfGUtil(idxRefU).Text = "" Then aAlfGUtil(idxDesU).Text = "" : Exit Sub
        'pnDesRefU.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "referencia='" & aAlfGUtil(idxRefU).Text & "'")
        aAlfGUtil(idxDesU).Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "referencia='" & aAlfGUtil(idxRefU).Text & "'")
        If lsTablas(iArt).Status = 4 Then
            aAlfGUtil(idxRefU).Text = ""
            aAlfGUtil(idxDesU).Text = ""
            'pnDesRefU.Text = ""
            Exit Sub
        End If

    End Sub

    Private Sub sbLeerCliente()
        Dim vSQL As String = ""

        Try
            sbActivarCamposCliente(False)

            '---- Si el codigo de cliente no se modifica --------------
            ' No se vuelven a leer los datos para no perder los que ya están grabados anteriormente en la reparación.
            'If aAlf(3).Text <> aAlf(3).Tag Then
            '    vSQL = "select * from " & lsTablas(iCli).Tabla_Parseada & " where codigo='" & aAlf(3).Text & "'"
            '    vRegCli = lsTablas(iCli).LeerRegistro_GetRow(vSQL)

            '    If IsNothing(vRegCli) = False Then
            '        If vRegCli("PedirDatosAlb") <> "S" Then
            '            '---- No se vuelven a leer los datos para no perder los que ya están grabados anteriormente en la reparación. ----
            '            aAlf(5).Text = vRegCli("NombreComercial")
            '            aAlf(6).Text = vRegCli("RazonSocial")
            '            aAlf(7).Text = vRegCli("Direccion")
            '            aAlf(8).Text = vRegCli("CP")
            '            aAlf(9).Text = vRegCli("Poblacion")
            '            aAlf(10).Text = vRegCli("Provincia")
            '            aAlf(11).Text = vRegCli("NIF")
            '            aAlf(12).Text = vRegCli("telefono")
            '            '-----------------------------------------------------------------------------------------------------------------
            '        Else
            '            aAlf(5).Text = vRegCli("NombreComercial")
            '        End If
            '        vFPagoCli = vRegCli("FormaPago")
            '    Else 'no encontrado
            '        For i As Short = 5 To 12 : aAlf(i).Text = "" : Next i
            '    End If
            'End If



            vSQL = "select * from " & lsTablas(iCli).Tabla_Parseada & " where codigo='" & aAlf(3).Text & "'"
            vRegCli = lsTablas(iCli).LeerRegistro_GetRow(vSQL)

            If IsNothing(vRegCli) = False Then
                '---- Si el codigo de cliente no se modifica --------------
                ' No se vuelven a leer los datos para no perder los que ya están grabados anteriormente en la reparación.
                If aAlf(3).Text <> aAlf(3).Tag Then
                    If vRegCli("PedirDatosAlb") <> "S" Then
                        '---- No se vuelven a leer los datos para no perder los que ya están grabados anteriormente en la reparación. ----
                        aAlf(5).Text = vRegCli("NombreComercial")
                        aAlf(6).Text = vRegCli("RazonSocial")
                        aAlf(7).Text = vRegCli("Direccion")
                        aAlf(8).Text = vRegCli("CP")
                        aAlf(9).Text = vRegCli("Poblacion")
                        aAlf(10).Text = vRegCli("Provincia")
                        aAlf(11).Text = vRegCli("NIF")
                        aAlf(12).Text = vRegCli("telefono")
                        '-----------------------------------------------------------------------------------------------------------------
                    Else
                        aAlf(5).Text = vRegCli("NombreComercial")
                    End If
                    vFPagoCli = vRegCli("FormaPago")
                    vRecEq = vRegCli("RecEq")

                    chkIvaPais.Checked = vRegCli("FraIvaPais")
                    aCbo(0).SelectedValue = IIf(vRegCli("Pais").ToString.Trim = "", "ES", vRegCli("Pais").ToString)

                End If
            Else 'no encontrado
                For i As Short = 5 To 12 : aAlf(i).Text = "" : Next i
                chkIvaPais.Checked = False
                aCbo(2).SelectedValue = "ES"

                vRecEq = "N"
                vFPagoCli = "FC"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerReferencia()

        Dim vReg As DataRow

        Try

            vReg = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlf(4).Text & "'")
            If IsNothing(vReg) = False Then
                pnDesReferencia.Text = vReg("descripcion")
                pnDesReferencia.Tag = vReg("REFERENCIA") 'para no permitir cambiar la referencia si ya tiene materiales grabados.
                aAlf(4).Tag = vReg("Tipo") & "-" & vReg("SubTipo")
                vTIVA = vReg("iva")
                sbLeerEscandalloModelos()
            Else
                aAlf(4).Text = ""
                aAlf(4).Tag = ""
                pnDesReferencia.Text = ""
                pnDesReferencia.Tag = "" 'para no permitir cambiar la referencia si ya tiene materiales grabados.
                vTIVA = 1
                cmbModelos.Items.Clear()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Referencia=" & aAlf(4).Text & "] - " & ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerEscandalloModelos()
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LOS DIFERENTES MODELOS DE ESCANDALLOS
        '========================================================================
        cmbModelos.Items.Clear()

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = fnSQLModelosEscandallo(aAlf(4).Text)
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    cmbModelos.Items.Add(lsTablas(iAux1).Lector("modelo"))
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
        If cmbModelos.Items.Count > 0 Then
            cmbModelos.SelectedIndex = 0
        End If
        '========================================================================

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

    ''' <summary>
    ''' Actualiza el registro de una reparación
    ''' </summary>
    ''' <param name="pEstado"></param>
    ''' <param name="transporteRecepcion"></param>
    ''' <param name="nExpedicion"></param>
    ''' <param name="nAlbaran"></param>
    ''' <param name="referencia"></param>
    ''' <param name="nSerie_Anterior"></param>
    ''' <param name="nSerie"></param>
    ''' <param name="cliente"></param>
    ''' <param name="nombreCli"></param>
    ''' <param name="razonCli"></param>
    ''' <param name="direccionCli"></param>
    ''' <param name="cpCli"></param>
    ''' <param name="poblacionCli"></param>
    ''' <param name="provinciaCli"></param>
    ''' <param name="nifCli"></param>
    ''' <param name="telefonoCli"></param>
    ''' <param name="motivoRecepcion"></param>
    ''' <param name="motivoReparacion"></param>
    ''' <param name="transporteEnvio"></param>
    ''' <param name="operarioCierre"></param>
    ''' <param name="observaciones"></param>
    ''' <param name="numReparacion"></param>
    ''' <param name="mensajeFinal">Indica si se muestra el mensaje de 'Registro grabado.'</param>
    Private Sub sbGrabarReparacion(pEstado As String, transporteRecepcion As String, nExpedicion As String, nAlbaran As String, referencia As String, nSerie_Anterior As String, nSerie As String,
                                   cliente As String, nombreCli As String, razonCli As String, direccionCli As String, cpCli As String, poblacionCli As String, provinciaCli As String, nifCli As String,
                                   telefonoCli As String, motivoRecepcion As String, motivoReparacion As String, transporteEnvio As String, operarioCierre As String, observaciones As String, numReparacion As String, Optional mensajeFinal As Boolean = True)

        '=========================================================================================
        'GRABAR NSERIE EMISOR / CARENADO / P.COMERCIAL EN MAESTROS
        '=========================================================================================                    
        Try
            sbGrabarNSerie("", referencia, nSerie)
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando NSerie] - " & ex.ToString, False)
        End Try
        '=========================================================================================



        '================================================================================
        'ACTUALIZAR REGISTRO DE REPARACION
        '================================================================================            
        Try

            Dim vSET As String = "Estado='" & pEstado & "',"

            vSET = vSET & "TransporteRecepcion='" & transporteRecepcion & "',"
            vSET = vSET & "NExpedicion='" & nExpedicion & "',"
            vSET = vSET & "NAlbaran='" & nAlbaran & "',"
            vSET = vSET & "Referencia='" & referencia & "',"
            vSET = vSET & "NSerie_anterior='" & nSerie_Anterior & "',"
            vSET = vSET & "Nserie='" & nSerie & "',"
            vSET = vSET & "cliente='" & aAlf(3).Text & "',"
            vSET = vSET & "NombreCli='" & nombreCli.Replace("'", "") & "',"
            vSET = vSET & "RazonCli='" & razonCli.Replace("'", "") & "',"
            vSET = vSET & "DireccionCli='" & direccionCli.Replace("'", "") & "',"
            vSET = vSET & "CPCli='" & cpCli & "',"
            vSET = vSET & "PoblacionCli='" & poblacionCli.Replace("'", "") & "',"
            vSET = vSET & "ProvinciaCli='" & provinciaCli.Replace("'", "") & "',"
            vSET = vSET & "NIFCli='" & nifCli & "',"
            vSET = vSET & "telefonoCli='" & telefonoCli & "',"
            vSET = vSET & "MotivoRecepcion='" & motivoRecepcion.Replace("'", "") & "',"
            vSET = vSET & "MotivoReparacion='" & motivoReparacion.Replace("'", "") & "',"
            vSET = vSET & "TransporteEnvio='" & transporteEnvio & "',"
            vSET = vSET & "OperarioCierre='" & operarioCierre & "',"

            If pEstado <> eEstadoReparaciones.EnCurso Then
                vSET = vSET & "FechaFin='" & Now.ToString("yyyyMMdd") & "',"
                vSET = vSET & "HoraFin='" & Now.ToString("HH:mm") & "',"
            End If

            vSET = vSET & "Observaciones='" & observaciones & "'"
            vSET = vSET & " WHERE Numero_reparacion='" & numReparacion & "'"

            If fnUPDATE_Registro(iRep, vSET) = True Then
                '---- LIBERAR NSERIE (SEGUN TIPO PRODUCTO) ------------------------------------- D1-173
                If pEstado = eEstadoReparaciones.Desechado Or pEstado = eEstadoReparaciones.EnviadoAlmacen Or pEstado = eEstadoReparaciones.EnviadoExpedicion Then
                    If aAlf(14).Text <> "" Then
                        If fnActualizarAsignacionNSerie("NPedido='',LPedido='0',NDocumento='',LDocumento='0'", "NSerie='" & nSerie & "'") = True Then
                            sbGrabarAccionUsuario(Name, "NSerie liberado desde reparaciones.", vCodOper, "[Numero_Reparacion=" & numReparacion & "][NSerie=" & nSerie & "]")
                        End If
                    End If
                End If
                '---------------------------------------------------------

                If mensajeFinal Then
                    MsgBox("Registro grabado.", MsgBoxStyle.Information)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Actualizando reparacion] - " & ex.ToString)
        End Try
        '================================================================================            

    End Sub

    Private Sub FocoFiltro_Enter(sender As Object, e As EventArgs) Handles FocoFiltro.Enter

        sbLeerOrdenes()
        Tab.SelectTab(0)
        GPed.Focus()

    End Sub

    Private Sub FocoCierre_Enter(sender As Object, e As EventArgs) Handles FocoCierre.Enter

        aBtn(0).Focus()

    End Sub

    Private Sub sbGestionarDesecho()

        Try

            '---- GESTIONAR EL DESECHO ---------
            vTraspasa = cmbModelos.Text
            vTraspasa1 = aAlf(4).Text
            vTraspasa2 = GPed(GPed.Row, vCNRep)

            AbreForm(frmGestionDesechos, True)
            frmGestionDesechos.Dispose()

            If vTraspasaMsgBox = MsgBoxResult.Ok Then
                '---- QUITAR DATOS DE EXPEDICION -----------------------    'D1-233
                sbQuitarDatosExpedicionNSerie(vTipoNSerie, aAlf(14).Text)
                '-----------------------------------------------------------------

                '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                With vRegMovimientosNSerie
                    .TipoMov = eTiposMovimientosNSerie.SalidaReparacion_Desecho
                    .Fecha = Now.ToString("dd/MM/yyyy")
                    .Hora = Now.ToString("HH:mm:ss")
                    .NumeroDoc = GPed(GPed.Row, vCNRep) 'Nº reparacion
                    .NSerie = aAlf(14).Text
                End With
                fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                '----------------------------------------------------------

                'actualizar registro de reparacion
                sbGrabarReparacion(eEstadoReparaciones.Desechado, aAlf(1).Text, aAlf(2).Text, aAlf(20).Text, aAlf(4).Text, aAlf(13).Text, aAlf(14).Text, aAlf(3).Text, aAlf(5).Text,
                                           aAlf(6).Text, aAlf(7).Text, aAlf(8).Text, aAlf(9).Text, aAlf(10).Text, aAlf(11).Text, aAlf(12).Text, aAlf(15).Text, aAlf(16).Text, aAlf(17).Text, aAlf(18).Text,
                                           aMul(0).Text, GPed(GPed.Row, vCNRep))

                sbLeerOrdenes()
                Tab.SelectTab(0)
                GPed.Focus()
            End If
            '-----------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerMotivoRecepcion(pCodigo As String, pRecepcion As Boolean, pAlf As SicontrolesWindowsNET.Texto.SicoText)
        Dim vReg As DataRow
        Dim vFiltro As String = ""

        If pRecepcion = True Then
            vFiltro = "Recepcion='true'"
        Else
            vFiltro = "Reparacion='true'"
        End If

        Try
            '=================================================================================                
            'BUSCAR CONCEPTO
            '=================================================================================                
            '---- BUSCAR POR CODIGO --------------
            vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "Codigo='" & pCodigo & "' and " & vFiltro)
            If IsNothing(vReg) = False Then
                pAlf.Text = vReg("descripcion")
                pAlf.Focus()
            Else
                '---- BUSCAR CONCEPTO POR COD.BARRAS ------------
                vReg = lsTablas(iCRep).LeerRegistro_GetRow(lsTablas(iCRep).Tabla, "CBarras='" & pCodigo & "' and " & vFiltro)
                If IsNothing(vReg) = False Then
                    pAlf.Text = vReg("descripcion")
                    pAlf.Focus()
                End If
                '------------------------------------------------
            End If
            '=================================================================================                

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        vReg = Nothing

    End Sub

    Private Sub sbGrabarLineaMaterialUtilizado()

        Try
            CGridUtil.BotonGrabarLinea()

            If SDbl(GUtil(svUtil.Value - 1, vCIdU)) <> 0 Then 'actualizar linea
                Dim vSET As String = "Fecha='" & fnValidaFecha(GUtil(svUtil.Value - 1, vCFecU), SentidoFecha.F_Grabar) & "',"
                vSET = vSET & "Referencia='" & GUtil(svUtil.Value - 1, vCRefU) & "',"
                vSET = vSET & "Cantidad='" & Replace(GUtil(svUtil.Value - 1, vCCanU), ",", ".") & "',"
                vSET = vSET & "Almacen='" & vConfig.AlmacenDef & "',"
                vSET = vSET & "Nserie='" & vNSerieMatUtilizado & "'"
                vSET = vSET & " WHERE id=" & GUtil(svUtil.Value - 1, vCIdU)
                fnUPDATE_Registro(iMRep, vSET)
            Else 'nueva linea
                fnINSERT_Materiales()

                '---- cargar ID en la grid -----
                Dim vReg As DataRow
                vSQL = "select max(id) as ID from " & lsTablas(iMRep).Tabla_Parseada & " where numero_reparacion='" & GPed(GPed.Row, vCNRep) & "'"
                vReg = lsTablas(iMRep).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    GUtil(svUtil.Value - 1, vCIdU) = vReg("id")
                End If
                vReg = Nothing
                '-------------------------------------------------
            End If

            GUtil.set_TextMatrix(svUtil.Value, vCNSerU, vNSerieMatUtilizado)
            vNSerieMatUtilizado = ""

            aFecGUtil(idxFecU).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Function fnEnviarExpedicion(pNPedido As String) As Boolean
        'DENVIAR REPARACION A EXPEDICION

        fnEnviarExpedicion = False

        '================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '================================================================================                    
        If fnDatosObligatorios(True) = False Then Exit Function
        '================================================================================



        '================================================================================
        'COMPONER MENSAJE DE CONFIRMACION
        '(Si ya tiene Estado=En Expedicion, se informa que se puede dejar En Curso).
        '================================================================================
        Dim vMensaje As String = "¿Enviar a Expedición?" & vbCrLf & vbCrLf & aAlf(4).Text & vbCrLf & pnDesReferencia.Text

        If CGridPed.Text(GPed.Row, vCEst) = eEstadoReparaciones.EnviadoExpedicion Then
            vMensaje = vMensaje & vbCrLf & vbCrLf & "(Si no se envía a Expedición, la reparación quedará en curso)."
        End If
        '================================================================================



        If MsgBox(vMensaje, MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.No Then
            If CGridPed.Text(GPed.Row, vCEst) = eEstadoReparaciones.EnviadoExpedicion Then
                '---- Comprobar si hay que eliminar la cabecera del pedido ---- 'D1-209
                '(Si no tiene mas lineas que la reparacion actual, se elimina la cabecera)
                If pNPedido.Split("-").Length = 3 Then '0=año / 1=serie / 2=numero
                    Dim vRegDetPed As DataRow
                    Dim vSQL_Ped As String = "select top 1 id from " & lsTablas(iDPCli).Tabla_Parseada & " where año='" & pNPedido.Split("-")(0) & "' and serie='" & pNPedido.Split("-")(1) & "' and numero='" & pNPedido.Split("-")(2) & "'"

                    vRegDetPed = lsTablas(iDPCli).LeerRegistro_GetRow(vSQL_Ped)
                    If IsNothing(vRegDetPed) = True Then
                        'Eliminar la cabecera del pedido (no tiene mas reparaciones)
                        vSQL_Ped = "delete from " & lsTablas(iCPCli).Tabla_Parseada & " where año='" & pNPedido.Split("-")(0) & "' and serie='" & pNPedido.Split("-")(1) & "' and numero='" & pNPedido.Split("-")(2) & "'"
                        If lsTablas(iCPCli).Ejecuta_SQL_Conexion(vSQL_Ped) = False Then
                            sbGrabarSQLlog(lsTablas(iCPCli), Name, "[Error al eliminar Cabecera_Ped_Clientes][vSQL_Ped=" & vSQL_Ped & "]")
                        End If
                    End If
                    vRegDetPed = Nothing
                End If
                '--------------------------------------------------------------



                'actualizar registro de reparación
                'Si ya tiene el Estado "En expedicion", se cambia a "En Curso".
                sbGrabarReparacion(eEstadoReparaciones.EnCurso, aAlf(1).Text, aAlf(2).Text, aAlf(20).Text, aAlf(4).Text, aAlf(13).Text, aAlf(14).Text, aAlf(3).Text, aAlf(5).Text,
                                           aAlf(6).Text, aAlf(7).Text, aAlf(8).Text, aAlf(9).Text, aAlf(10).Text, aAlf(11).Text, aAlf(12).Text, aAlf(15).Text, aAlf(16).Text, aAlf(17).Text, aAlf(18).Text,
                                           aMul(0).Text, GPed(GPed.Row, vCNRep))
            End If

            aAlf(16).Focus()
            Exit Function
        End If



        '================================================================================
        'COMPROBAR SI EXISTE PEDIDO DE REPARACION (COMPARANDO EL NOMBRE)
        '(PARA AGRUPAR REPARACIONES POR NOMBRE)
        '================================================================================
        Dim vNPed As String = ""
        Dim vRegPed As DataRow
        Dim vNLinea As Integer = 100
        Dim vSQLNLinea As String = "isnull((select max(linea) from " & lsTablas(iDPCli).Tabla_Parseada & " where numero=c.numero and serie=c.serie and año=c.año),'0') as NLinea"
        Dim vSQL As String = "select numero, " & vSQLNLinea & " FROM " & lsTablas(iCPCli).Tabla_Parseada & " c where nombreCli='" & aAlf(5).Text & "' and NReparacion<>'' and Situacion='" & eEstadoPedidosClientes.Expedicion & "'"

        Try

            vRegPed = lsTablas(iCPCli).LeerRegistro_GetRow(vSQL)

            If IsNothing(vRegPed) = False Then
                vNPed = vRegPed("numero")
                vNLinea = vRegPed("NLinea") + 100
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Buscando pedido para agrupar] - " & ex.ToString)
        End Try

        vRegPed = Nothing
        '================================================================================



        '================================================================================
        'GRABAR CABECERA PEDIDO (PARA EXPEDICION)
        '================================================================================
        Dim vGrabarDetalle As Boolean = False

        Try
            If vNPed = "" Then
                vNPed = fnActualizarNumeradorPed()
                If vNPed = "" Then
                    MsgBox("Error al crear el pedido de cliente.", MsgBoxStyle.Critical)
                    Exit Function
                End If

                With vRegCabPedClientes
                    .Serie = vConfig.SerieReparaciones
                    .Numero = vNPed
                    .Año = vAnoCurso
                    .Fecha = Now.ToString("dd/MM/yyyy")
                    .Hora = Now.ToString("HH:mm")
                    .Situacion = eEstadoPedidosClientes.Expedicion
                    .Cliente = aAlf(3).Text
                    .TramitadoPor = aAlf(18).Text
                    .MedioEnvio = "P" 'En persona
                    .FormaPago = vFPagoCli
                    .AgenciaTransporte = aAlf(17).Text
                    .FechaEntrega = DateAdd(DateInterval.Day, 1, Now.Date)
                    .LugarEntrega = aAlf(5).Text
                    .DirEntrega = aAlf(7).Text
                    .PobEntrega = aAlf(9).Text
                    .CPEntrega = aAlf(8).Text
                    .ProvEntrega = aAlf(10).Text
                    .TipoPortes = "P" 'pagados
                    .Persona_Contacto = ""
                    .Su_Pedido = ""
                    .Observaciones = ""
                    .Centro = ""
                    .Fecha1Entrega = ""
                    .FechaUltEntrega = ""
                    .NombreCli = aAlf(5).Text
                    .RazonCli = aAlf(6).Text
                    .DireccionCli = aAlf(7).Text
                    .CPCli = aAlf(8).Text
                    .PoblacionCli = aAlf(9).Text
                    .ProvinciaCli = aAlf(10).Text
                    .NIFCli = aAlf(11).Text
                    .TelefonoCli = aAlf(12).Text
                    .Expidiendo = ""
                    .NReparacion = GPed(GPed.Row, vCNRep)
                    .Pais = aCbo(0).SelectedValue
                    .UsarIvaPais = chkIvaPais.Checked
                End With

                vGrabarDetalle = fnINSERT_Cab_Ped_Clientes(vRegCabPedClientes) 'grabar CABECERA
            Else
                vGrabarDetalle = True
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando Cabecera Pedido] - " & ex.ToString)
        End Try
        '================================================================================ FIN GRABA CABECERA



        '================================================================================
        'GRABAR DETALLE PEDIDO
        '================================================================================                    
        Try
            If vGrabarDetalle = True Then
                '---- QUITAR DATOS DE EXPEDICION -----------------------    'D1-233
                sbQuitarDatosExpedicionNSerie(vTipoNSerie, aAlf(14).Text)
                '-----------------------------------------------------------------

                '---- GRABAR MOVIMIENTO NSERIE ---------------------------- 'D1-233
                With vRegMovimientosNSerie
                    .TipoMov = eTiposMovimientosNSerie.SalidaReparacion_Expedicion
                    .Fecha = Now.ToString("dd/MM/yyyy")
                    .Hora = Now.ToString("HH:mm:ss")
                    .NumeroDoc = GPed(GPed.Row, vCNRep) 'Nº reparacion
                    .NSerie = aAlf(14).Text
                End With
                fnINSERT_MovimientoNSerie(vRegMovimientosNSerie)
                '----------------------------------------------------------

                '---- Grabar refencia en Detalle_Pedido -----------------
                With vRegDetPedClientes
                    .Serie = vConfig.SerieReparaciones
                    .Numero = vNPed
                    .Año = vAnoCurso
                    .Linea = vNLinea
                    .Situacion = eEstadoPedidosClientes.Expedicion
                    .Referencia = aAlf(4).Text
                    .Descripcion = pnDesReferencia.Text
                    .Unidades = 1
                    .Precio = 0
                    .Dto = 0
                    .Dto2 = 0
                    .Dto3 = 0
                    .TotalLinea = 0
                    .UniEntre = 0
                    .Fecha1Entre = ""
                    .FechaUltEntre = ""
                    .CantPrep = 0
                    .Cliente = aAlf(3).Text
                    .NReparacion = GPed(GPed.Row, vCNRep)

                    '---- IVA -------------------------
                    If vRecEq = "0" Then
                        .PIVA = 0 '%IVA
                        .PRec = 0 '%Rec
                    Else
                        If vRecEq = "S" Then
                            .PIVA = vIVA(vTIVA) '%IVA
                            .PRec = vREC(vTIVA) '%Rec
                        Else
                            .PIVA = vIVA(vTIVA) '%IVA
                            .PRec = 0 '%Rec
                        End If
                    End If
                    '-------------------------------------
                End With

                If fnINSERT_Det_Ped_Clientes(vRegDetPedClientes) = True Then
                    'actualizar registro de reparación                    
                    sbGrabarReparacion(eEstadoReparaciones.EnviadoExpedicion, aAlf(1).Text, aAlf(2).Text, aAlf(20).Text, aAlf(4).Text, aAlf(13).Text, aAlf(14).Text, aAlf(3).Text, aAlf(5).Text,
                                           aAlf(6).Text, aAlf(7).Text, aAlf(8).Text, aAlf(9).Text, aAlf(10).Text, aAlf(11).Text, aAlf(12).Text, aAlf(15).Text, aAlf(16).Text, aAlf(17).Text, aAlf(18).Text,
                                           aMul(0).Text, GPed(GPed.Row, vCNRep))
                End If
                '-----------------------------------------------------------

                '---- Grabar motivo reparacion en Detalle_Pedido -----------------
                Dim vMotivo2 As String = "" 'segunda linea de motivo (cuando es más de 50 caracteres).
                With vRegDetPedClientes
                    .Serie = vConfig.SerieReparaciones
                    .Numero = vNPed
                    .Año = vAnoCurso
                    vNLinea = vNLinea + 100
                    .Linea = vNLinea
                    .Situacion = eEstadoPedidosClientes.Expedicion
                    .Referencia = "."
                    .Descripcion = aAlf(16).Text
                    If .Descripcion.Length > 50 Then
                        .Descripcion = .Descripcion.Substring(0, 50)
                        vMotivo2 = .Descripcion.Substring(51)
                    End If
                    .Unidades = 0
                    .Precio = 0
                    .Dto = 0
                    .Dto2 = 0
                    .Dto3 = 0
                    .TotalLinea = 0
                    .UniEntre = 0
                    .Fecha1Entre = ""
                    .FechaUltEntre = ""
                    .CantPrep = 0
                    .Cliente = aAlf(3).Text
                    .NReparacion = GPed(GPed.Row, vCNRep)
                    .PIVA = 0
                    .PRec = 0
                End With

                fnINSERT_Det_Ped_Clientes(vRegDetPedClientes)

                'Si el motivo tiene más de 50 caracteres hay que grabar una segunda línea
                If vMotivo2 <> "" Then
                    With vRegDetPedClientes
                        .Serie = vConfig.SerieReparaciones
                        .Numero = vNPed
                        .Año = vAnoCurso
                        vNLinea = vNLinea + 100
                        .Linea = vNLinea
                        .Situacion = eEstadoPedidosClientes.Expedicion
                        .Referencia = "."
                        .Descripcion = vMotivo2
                        .Unidades = 0
                        .Precio = 0
                        .Dto = 0
                        .Dto2 = 0
                        .Dto3 = 0
                        .TotalLinea = 0
                        .UniEntre = 0
                        .Fecha1Entre = ""
                        .FechaUltEntre = ""
                        .CantPrep = 0
                        .Cliente = aAlf(3).Text
                        .NReparacion = GPed(GPed.Row, vCNRep)
                        .PIVA = 0
                        .PRec = 0
                    End With

                    fnINSERT_Det_Ped_Clientes(vRegDetPedClientes)
                End If
                '-----------------------------------------------------------
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando detalle pedido] - " & ex.ToString)
        End Try
        '================================================================================ FIN GRABA DETALLE        

        fnEnviarExpedicion = True

    End Function

    Private Sub sbGrabarNSerie(tipoNserie As String, referencia As String, nSerie As String)

        Select Case vTipoNSerie
            Case strTipoTag.Emisor
                '---- [EMISOR] ---------------------
                Try

                    If fnExisteNSerie(lsTablas(iEmi).Tabla_Parseada, nSerie) = False Then
                        Dim vNSerieEmisor As String = fnGrabarEmisor(referencia, "ALTA DESDE REPARACIONES", "", "", "", "", "", nSerie)
                        If vNSerieEmisor = "" Then
                            MsgBox("Error al grabar Emisor.", MsgBoxStyle.Exclamation)
                            Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                        End If
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando Emisor][NSerie=" & nSerie & "] - " & ex.ToString)
                End Try
                '------------------------------------                            

            Case strTipoTag.Carenado
                '---- [CARENADO] ----
                Try

                    If fnExisteNSerie(lsTablas(iCar).Tabla_Parseada, nSerie) = False Then
                        Dim vNSerie As String = ""
                        vNSerie = fnGrabarCarenado(vCodOper, referencia, "ALTA DESDE REPARACIONES", nSerie)
                        If vNSerie = "" Then
                            MsgBox("Error al grabar Carenado.", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando Carenado][NSerie=" & nSerie & "] - " & ex.ToString)
                End Try
                '-----------------------

            Case strTipoTag.PComercial
                '---- [P.COMERCIAL] ----
                Try
                    If fnExisteNSerie(lsTablas(iPCo).Tabla_Parseada, nSerie) = False Then
                        If fnGrabar_PComercial(referencia, nSerie, "REPARACIONES", "00001", 0) = False Then
                            MsgBox("Error al grabar P.Comercial.", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Grabando P.Comercial][NSerie=" & nSerie & "] - " & ex.ToString)
                End Try
                '-----------------------
        End Select

    End Sub

    Private Sub sbClickSeleccionar(pFila As Short, Optional pPonerValor As String = "")

        Try

            If CGridPed.Text(pFila, vCSel) = "1" Then
                If pPonerValor = "" Or pPonerValor = "0" Then
                    CGridPed.Text(pFila, vCSel) = "0"
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = ImageListSelec.Images(0)
                    vSeleccionados = vSeleccionados - 1
                End If
            Else
                If pPonerValor = "" Or pPonerValor = "1" Then
                    CGridPed.Text(pFila, vCSel) = "1"
                    GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSel) = ImageListSelec.Images(1)
                    vSeleccionados = vSeleccionados + 1
                End If
            End If

            GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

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


            '' Una vez cambiado el Iva. Ahora hay que mirar si hay lineas cargadas
            '' Si las hay, hay que modificar el Iva. Tanto en la Grid como en el fichero.
            'If sv.Maximum > 1 And bLoad Then
            '    For i = 1 To sv.Maximum - 1

            '        IdxIva = 1 ' Indice del Iva por defecnto

            '        If CGrid.Text(i, vCRef).ToString.ToUpper <> "NR" And CGrid.Text(i, vCRef) <> "NRSC" And CGrid.Text(i, vCRef) <> "." Then
            '            ' SI es refefrecnia y tiene iva que coja ese indice
            '            vRegArt = lsTablas(iArt).LeerRegistro_GetRow("Select Iva From " & lsTablas(iArt).Tabla_Parseada & " Where Referencia='" & CGrid.Text(i, vCRef) & "'")
            '            If Not IsNothing(vRegArt) Then
            '                IdxIva = vRegArt("IVA")
            '            End If
            '        End If


            '        If CGrid.Text(i, vCRef) <> "." Then
            '            ' SI no es . Actualizo el iva de la grid y del fichero
            '            CGrid.Text(i, vCIVA) = vPIVA(IdxIva)

            '            ' Actualizo el fichero
            '            If lsTablas(iDPCli).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDPCli).Tabla_Parseada & " SET [PIVA]=" & vPIVA(IdxIva) & " WHERE Id=" & CGrid.Text(i, vCId)) = False Then
            '                sbERRORES(lsTablas(iDPCli), Name, "[Id=" & CGrid.Text(i, vCId) & "]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            '            End If
            '        End If

            '    Next
            'End If



        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Regargar Iva Pais] - " & ex.ToString)
        End Try

    End Sub

    ''' <summary>
    ''' Muestra u oculta el panel de confirmacion de datos de cierre de reparaciones seleccionadas cuando se envian a Stock.
    ''' </summary>
    Private Sub MostrarPanelDatosCierreSeleccion(mostrar As Boolean)

        If mostrar Then
            pnCierreReparacionesSeleccionadas.BringToFront()
            pnCierreReparacionesSeleccionadas.Dock = DockStyle.Fill
            aAlf(22).Focus()
        Else
            pnCierreReparacionesSeleccionadas.Dock = DockStyle.None
            pnCierreReparacionesSeleccionadas.Left = pnCierreReparacionesSeleccionadas.Width * -1
        End If

    End Sub


#End Region

End Class
