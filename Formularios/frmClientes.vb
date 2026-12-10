Public Class frmClientes



#Region "Definiciones"

    '---- control accesos ---------
    Dim vNMenu As Short = 0
    Dim vAMenu As Short = 2
    Dim peF2 As ePermisosEspeciales
    Dim peF3 As ePermisosEspeciales
    Dim peF5 As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Dim vValorTR As New ComboBox
    Dim PrimeraVez As Boolean

    '================================================
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfGBP As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Baremos Pago
    Dim aAlfGRC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Referencias Clientes
    Dim aAlfCont As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Referencias Clientes
    Dim aAlfDire As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText) 'Alf Grid Referencias Clientes
    Dim aBtnGDir As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Otras Direcciones
    Dim aBtnGridC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Contactos    
    Dim aBtnGBP As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Baremos Pago
    Dim aBtnGRC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton) 'Botonera Grid Baremos Pago
    Dim aNumGBP As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum) 'Num Grid Baremos Pago
    '================================================            

    '================================================
    'Declaraciones para Grid de 'Baremos Pago'
    '================================================    
    Dim CGridBP As New SicoClasesNET2013.clsGrid()
    Dim vCIm As Short = 0 'Columna Hasta Importe
    Dim vCFP As Short = 1 'Columna Forma Pago
    Dim vCIdBP As Short = 2 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Contactos'
    '================================================    
    Dim CGridC As New SicoClasesNET2013.clsGrid()
    Dim vCNom As Short = 0 'Columna Nombre    
    Dim vCCar As Short = 1 'Columna Cargo
    Dim vCTel As Short = 2 'Columna telefono
    Dim vCEma As Short = 3 'Columna Email
    Dim vCObs As Short = 4 'Columna Observaciones
    Dim vCEnv As Short = 5 'Columna Envia Email
    Dim vCIdC As Short = 6 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Otras Direcciones'
    '================================================    
    Dim CGridDir As New SicoClasesNET2013.clsGrid()
    Dim vCDes As Short = 0 'Columna Descripcion
    Dim vCDir As Short = 1 'Columna Direccion
    Dim vCTelD As Short = 2 'Columna Telefono
    Dim vCPob As Short = 3 'Columna Poblacion
    Dim vCCP As Short = 4 'Columna CP
    Dim vCPro As Short = 5 'Columna Provincia
    Dim vCPais As Short = 6 'Columna Pais
    Dim vCFax As Short = 7 'Columna Fax
    Dim vCEmaD As Short = 8 'Columna Email
    Dim vCIdD As Short = 9 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Referencias Cliente'
    '================================================    
    Dim CGridRC As New SicoClasesNET2013.clsGrid()
    Dim vCRef As Short = 0 'Columna Referencia
    Dim vCDesRef As Short = 1 'Columna Descripción
    Dim vCRefCli As Short = 2 'Columna Referencia del Cliente
    Dim vCDesCli As Short = 3 'Columna Descripción del Cliente
    Dim vCIdRC As Short = 4 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Ofertas Cliente'
    '================================================    
    Dim CGridOf As New SicoClasesNET2013.clsGrid()
    Dim vCFecOf As Short = 0 'Columna fecha oferta
    Dim vCNumOf As Short = 1 'Columna nº oferta
    Dim vCImpOf As Short = 2 'Columna Importe oferta
    Dim vCSitOf As Short = 3 'Columna Situacion
    Dim vCObsOf As Short = 4 'Columna Observaciones
    Dim vCIdOf As Short = 5 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Facturas'
    '================================================    
    Dim CGridFA As New SicoClasesNET2013.clsGrid()
    Dim vCFecFA As Short = 0 'Columna fecha factura
    Dim vCNumFA As Short = 1 'Columna nº factura
    Dim vCImpFA As Short = 2 'Columna Importe factura
    Dim vCNFacFA As Short = 3 'Columna Nº factura (para mostrar el nº de factura de los albaranes)
    Dim vCAnoTabFA As Short = 4 'año tabla (para abrir la factura)
    Dim vCSerieFA As Short = 5 'serie documento
    Dim vCTipoFA As Short = 6 'tipo documento
    Dim vCIdFA As Short = 7 'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Pedidos'
    '================================================    
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    'Dim vCEstPed As Short = 0 'columna estado (columna fija)
    Dim vCFecPed As Short = 1 'Columna fecha
    Dim vCNumPed As Short = 2 'Columna nº (año-serie-numero)
    Dim vCRefPed As Short = 3 'col referencia
    Dim vCDesPed As Short = 4 'col descripcion
    Dim vCCanPed As Short = 5 'col cantidad
    Dim vCAñoPed As Short = 6 'col año
    Dim vCSeriePed As Short = 7 'col serie
    Dim vCNPed As Short = 8 'col numero
    Dim vCLinPed As Short = 9 'col linea
    Dim vCAñoTabPed As Short = 10 'col año tabla
    Dim vCIdPed As Short = 11 'Columna Id
    '================================================

    'Dim vSQL1 As SqlClient.SqlDataReader
    'Dim vSQL As SqlClient.SqlDataReader

    Dim StyloGris As C1.Win.C1FlexGrid.CellStyle
    Dim StyloLight As C1.Win.C1FlexGrid.CellStyle
    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloVerde As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAmarillo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAzul As C1.Win.C1FlexGrid.CellStyle
    Dim StyloNaranja As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAzulClaro As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    Dim bload As Boolean = False

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfGBP = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGBP", Me)
        For Each AlfGBP As SicontrolesWindowsNET.Texto.SicoText In aAlfGBP
            AddHandler AlfGBP.SicoText_OnLostFocus, AddressOf Me.aAlfGBP_SicoText_OnLostFocus
            AddHandler AlfGBP.Boton_OnClick, AddressOf Me.aAlfGBP_Boton_OnClick
        Next

        aAlfGRC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGRC", Me)
        For Each AlfGRC As SicontrolesWindowsNET.Texto.SicoText In aAlfGRC            
            AddHandler AlfGRC.SicoText_OnGotFocus, AddressOf Me.aAlfGRC_SicoText_OnGotFocus
            AddHandler AlfGRC.SicoText_OnLostFocus, AddressOf Me.aAlfGRC_SicoText_OnLostFocus
            AddHandler AlfGRC.KeyDown, AddressOf Me.aAlfGRC_KeyDown
            AddHandler AlfGRC.Boton_OnClick, AddressOf Me.aAlfGRC_Boton_OnClick
            AddHandler AlfGRC.SicoText_OnClick, AddressOf Me.aAlfGRC_SicoText_OnClick
        Next

        aAlfCont = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("Alfconta", Me)
        For Each Alfconta As SicontrolesWindowsNET.Texto.SicoText In aAlfCont
            AddHandler Alfconta.SicoText_OnGotFocus, AddressOf Me.aAlfCont_SicoText_OnGotFocus
            AddHandler Alfconta.SicoText_OnLostFocus, AddressOf Me.aAlfCont_SicoText_OnLostFocus
            AddHandler Alfconta.SicoText_OnTextChanged, AddressOf Me.aAlfCont_SicoText_OnTextChanged
            AddHandler Alfconta.KeyDown, AddressOf Me.aAlfCont_KeyDown
        Next

        aAlfDire = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfDire", Me)
        For Each AlfDire As SicontrolesWindowsNET.Texto.SicoText In aAlfDire
            AddHandler AlfDire.SicoText_OnGotFocus, AddressOf Me.aAlfDire_SicoText_OnGotFocus
            AddHandler AlfDire.SicoText_OnLostFocus, AddressOf Me.aAlfdire_SicoText_OnLostFocus
            AddHandler AlfDire.SicoText_OnTextChanged, AddressOf Me.aAlfdire_SicoText_OnTextChanged
            AddHandler AlfDire.KeyDown, AddressOf Me.aAlfdire_KeyDown
        Next

        aNumGBP = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGBP", Me)
        For Each NumGBP As SicontrolesWindowsNET.Texto.SicoNum In aNumGBP            
            AddHandler NumGBP.KeyDown, AddressOf Me.NumGBP_KeyDown
        Next

        aBtnGBP = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGBP", Me)
        For Each BtnGBP As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGBP
            AddHandler BtnGBP.SICOBoton_OnClick, AddressOf Me.BtnGBP_Click
        Next

        aBtnGRC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGRC", Me)
        For Each BtnGRC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGRC
            AddHandler BtnGRC.SICOBoton_OnClick, AddressOf Me.BtnGRC_Click
        Next

        aBtnGridC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGridC", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGridC
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGridC_Click
        Next

        aBtnGDir = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGDir", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGDir
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGDir_Click
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfGBP As SicontrolesWindowsNET.Texto.SicoText In aAlfGBP
            RemoveHandler AlfGBP.SicoText_OnLostFocus, AddressOf Me.aAlfGBP_SicoText_OnLostFocus
            RemoveHandler AlfGBP.Boton_OnClick, AddressOf Me.aAlfGBP_Boton_OnClick
        Next

        For Each AlfGRC As SicontrolesWindowsNET.Texto.SicoText In aAlfGRC
            RemoveHandler AlfGRC.SicoText_OnGotFocus, AddressOf Me.aAlfGRC_SicoText_OnGotFocus
            RemoveHandler AlfGRC.SicoText_OnLostFocus, AddressOf Me.aAlfGRC_SicoText_OnLostFocus
            RemoveHandler AlfGRC.KeyDown, AddressOf Me.aAlfGRC_KeyDown
            RemoveHandler AlfGRC.Boton_OnClick, AddressOf Me.aAlfGRC_Boton_OnClick
            RemoveHandler AlfGRC.SicoText_OnClick, AddressOf Me.aAlfGRC_SicoText_OnClick
        Next

        For Each Alfconta As SicontrolesWindowsNET.Texto.SicoText In aAlfCont
            RemoveHandler Alfconta.SicoText_OnGotFocus, AddressOf Me.aAlfCont_SicoText_OnGotFocus
            RemoveHandler Alfconta.SicoText_OnLostFocus, AddressOf Me.aAlfCont_SicoText_OnLostFocus
            RemoveHandler Alfconta.KeyDown, AddressOf Me.aAlfCont_KeyDown
            RemoveHandler Alfconta.SicoText_OnTextChanged, AddressOf Me.aAlfCont_SicoText_OnTextChanged
        Next

        For Each AlfDire As SicontrolesWindowsNET.Texto.SicoText In aAlfDire
            RemoveHandler AlfDire.SicoText_OnTextChanged, AddressOf Me.aAlfDire_SicoText_OnTextChanged
            RemoveHandler AlfDire.SicoText_OnGotFocus, AddressOf Me.aAlfdire_SicoText_OnGotFocus
            RemoveHandler AlfDire.SicoText_OnLostFocus, AddressOf Me.aAlfDire_SicoText_OnLostFocus
            RemoveHandler AlfDire.KeyDown, AddressOf Me.aAlfDire_KeyDown
        Next


        For Each NumGBP As SicontrolesWindowsNET.Texto.SicoNum In aNumGBP            
            RemoveHandler NumGBP.KeyDown, AddressOf Me.NumGBP_KeyDown
        Next

        For Each BtnGBP As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGBP
            RemoveHandler BtnGBP.SICOBoton_OnClick, AddressOf Me.BtnGBP_Click
        Next

        For Each BtnGRC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGRC
            RemoveHandler BtnGRC.SICOBoton_OnClick, AddressOf Me.BtnGRC_Click
        Next

        For Each BtnGridC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGridC
            RemoveHandler BtnGridC.SICOBoton_OnClick, AddressOf Me.BtnGridC_Click
        Next

        For Each BtnGOD As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGDir
            RemoveHandler BtnGOD.SICOBoton_OnClick, AddressOf Me.BtnGDir_Click
        Next

    End Sub

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Try

            Select Case vIndice
                Case 0 'codigo                                        
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)



                Case 34 'forma de pago                    
                    tbOtrosDatos.SelectTab(tpDatosPago.Name)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try
            '---- Observaciones (Grabar contacto) --------------------
            If vIndice = 57 And e.KeyCode = Keys.Enter Then
                If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                    aAlf(vIndice).Focus()
                    Exit Sub
                End If

                If aAlf(0).Tag = "NO" Then
                    MsgBox("El cliente no esta grabado.", MsgBoxStyle.Exclamation)
                    aAlf(vIndice).Focus()
                    Exit Sub
                End If

                sbGrabarContacto()
                aAlf(53).Focus()
                Exit Sub
            End If
            '---------------------------------------------------------



            '---- Email (Otras direcciones) --------------------------
            If vIndice = 52 And e.KeyCode = Keys.Enter Then
                If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                    aAlf(45).Focus()
                    Exit Sub
                End If

                If aAlf(0).Tag = "NO" Then
                    MsgBox("El cliente no esta grabado.", MsgBoxStyle.Exclamation)
                    aAlf(vIndice).Focus()
                    Exit Sub
                End If

                sbGrabarDirecciones()
                aAlf(45).Focus()
                Exit Sub
            End If
            '---------------------------------------------------------



            '---- Buscar (Referencias Cliente) --------------------
            If vIndice = 58 And e.KeyCode = Keys.Enter Then
                sbBuscarReferenciaCliente()
                Exit Sub
            End If
            '---------------------------------------------------------

            If vIndice = 11 Or vIndice = 16 Or vIndice = 21 Or vIndice = 51 And e.KeyCode = Keys.Enter Then
                aChk(0).Focus()
                Exit Sub
            End If
            '---------------------------------------------------------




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
                        sbEnvioAlarmaEmail(vCodOper, "Listador Configurable [F3] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iCli, "Clientes")
                    Cursor = Cursors.Default



                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        If Me.Tag = "CERRAR" Then Exit Sub 'Porque si se cierra el formulario en la X vuelve a pasar por aquí

        Try
            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'CODIGO
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    If lsTablas(iCli).GetEqual("Codigo='" & aAlf(vIndice).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iCli).Status <> 0 And lsTablas(iCli).Status <> 4 Then
                            sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If

                        aAlf(0).Tag = "NO"
                    End If



                Case 5, 10, 15, 20, 50 'cp
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub

                    If IsNothing(aCbo(1).SelectedValue) = False Then
                        If aCbo(1).SelectedValue.ToString = "ES" Then
                            aAlf(vIndice + 1).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))
                        End If
                    End If



                Case 22 'nif                                        
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" And aCbo(1).Text = "ESPAÑA" Then
                        If FnVerificaNif(aAlf(vIndice).Text) = False Then
                            MsgBox("CIf/NIF incorrecto.", MsgBoxStyle.Exclamation)
                            aAlf(vIndice - 1).Focus()
                            Exit Sub
                        End If
                    End If



                Case 28 'Zona
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then pnDesZona.Text = "" : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesZona.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesZona.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 29 'Sector
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then pnDesSector.Text = "" : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesSector.Text = lsTablas(iSec).Leer_Registro_Libre(lsTablas(iSec).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iSec).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesSector.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If

                Case 30 'Cliente precios
                    If aAlf(vIndice).FocoSiguiente <> aChk(10).hWnd Then Exit Sub
                    If aAlf(30).Text = "" Then PnDesprecios.Text = "" : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(5, "0")
                    PnDesprecios.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        PnDesprecios.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If


                Case 31 'Vendedor
                    If aAlf(vIndice).FocoSiguiente <> aAlf(32).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then pnDesVendedor.Text = "" : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesVendedor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesVendedor.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 32 'Facturar a
                    If aAlf(vIndice).FocoSiguiente <> aAlf(33).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then
                        aAlf(vIndice).Text = aAlf(0).Text : Exit Sub
                    End If
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesFacturarA.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesFacturarA.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 33 'Tarifas
                    If aAlf(vIndice).FocoSiguiente <> aCbo(3).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then pnDesTarifa.Text = "" : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesTarifa.Text = lsTablas(iTar).Leer_Registro_Libre(lsTablas(iTar).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iTar).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesTarifa.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 34 'Forma de Pago
                    If aAlf(vIndice).FocoSiguiente <> aNum(4).hWnd Then Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFPa).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesFPago.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 42 'Compañia Riesgo
                    If aAlf(vIndice).FocoSiguiente <> aAlf(43).hWnd Then Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesCompañia.Text = lsTablas(iCRi).Leer_Registro_Libre(lsTablas(iCRi).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCRi).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesCompañia.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If



                Case 44 'Compañia Riesgo adicional
                    If aAlf(vIndice).FocoSiguiente <> aFec(2).hWnd Then Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesCompañiaAd.Text = lsTablas(iCRi).Leer_Registro_Libre(lsTablas(iCRi).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCRi).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        pnDesCompañiaAd.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
            End Select

            If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 28 'Zona
                    vIdxTablaBusca = iZon

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(29).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 29 'Sector
                    vIdxTablaBusca = iSec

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



                Case 30 ' Precios cliente articulos
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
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
                        aChk(10).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If


                Case 31 'Vendedor
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(32).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 32 'Facturar a
                    If Not peF2.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2.Email Then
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
                        aAlf(33).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 33 'Tarifa
                    vIdxTablaBusca = iTar

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aCbo(3).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 34 'Forma de Pago
                    vIdxTablaBusca = iFPa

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



                Case 42, 44 'Compañia de Riesgo
                    vIdxTablaBusca = iCRi

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""

                        If vIndice = 42 Then
                            aAlf(43).Focus()
                        Else
                            aFec(2).Focus()
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 7
                    sbBorrar_Direciones("A")
                    For i As Integer = 7 To 11 : aAlf(i).Text = "" : Next i
                    aAlf(vIndice).Focus()



                Case 12
                    sbBorrar_Direciones("F")
                    For i As Integer = 12 To 16 : aAlf(i).Text = "" : Next i
                    aAlf(vIndice).Focus()



                Case 17
                    sbBorrar_Direciones("R")
                    For i As Integer = 17 To 21 : aAlf(i).Text = "" : Next i
                    aAlf(vIndice).Focus()



                Case 47
                    sbBorrar_Direciones("D")
                    For i As Integer = 47 To 51 : aAlf(i).Text = "" : Next i
                    aAlf(vIndice).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 37, 38, 39, 40
                    If fnVerificarDC(aAlf(37), aAlf(38), aAlf(39), aAlf(40), Color.Red, Color.Black) = True Then
                        pnIBAN.Text = fnCalculaIBAN(aAlf(37).Text & aAlf(38).Text & aAlf(39).Text & aAlf(40).Text, aCbo(1).SelectedValue.ToString).Substring(0, 4)
                    Else
                        pnIBAN.Text = ""
                    End If



                Case 25 'e-mail
                    sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)



                Case 45 'Busqueda de Referencias Cliente
                    aBtn(2).Tag = ""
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
                Case 0 'Listador
                    If Not peF3.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF3.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Listador Configurable [F3] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iCli, "Clientes")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()



                Case 1 'Busqueda selectiva
                    sbBusquedaSelectiva()



                Case 2 'gestión Documental
                    If fnMira_Acceso(eTipoAcceso.Acceso, 10, 1) = False Then Exit Sub

                    Cursor = Cursors.WaitCursor

                    '---- viejo ------------
                    'If IsNumeric(aAlf(0).Tag) = True Then vTraspasaEscaner = "CL|" & aAlf(0).Text Else vTraspasaEscaner = "CL|"
                    'AbreForm(New frmGedocumental, True)

                    'frmGedocumental.Dispose()
                    'vTraspasaEscaner = ""
                    'Cursor = Cursors.Default
                    '---------------------------

                    Try
                        If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                            If IsNumeric(aAlf(0).Tag) And aAlf(0).Text <> "" Then
                                sbAbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Clientes, aAlf(0).Text)
                            End If
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Archivo documental] - " & ex.ToString)
                    End Try

                    Cursor = Cursors.Default

                    aAlf(0).Focus()



                Case 3 'Grabar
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
            sbOnERROR(Name, ex.ToString, "[Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0, 1 'Notas, Avisos                                  
                    '==============================================================================
                    'COMPROBAR SI ESTA EL REGISTRO GRABADO
                    '==============================================================================
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("El registro no esta creado." & vbCrLf & "Grabar primero el registro.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '==============================================================================

                    vClavePasa = aAlf(0).Text : vNombrePasa = aAlf(1).Text

                    vTraspasa = aBtn(vIndice).Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> aBtn(vIndice).Tag Then
                        aBtn(vIndice).Tag = vTraspasa
                        vTraspasa = ""
                        lsTablas(iCli).GetDirect(SDbl(aAlf(0).Tag))
                        lsTablas(iCli).Fila("Notas") = aBtn(0).Tag
                        lsTablas(iCli).Fila("Avisos") = aBtn(1).Tag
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

                    If aBtn(vIndice).Tag <> "" Then
                        aBtn(vIndice).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                    Else
                        aBtn(vIndice).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                    End If

                    aAlf(1).Focus()



                Case 2 'Buscar Referencia Cliente
                    sbBuscarReferenciaCliente()



                Case 3 'Buscar Notas
                    vIdxTablaBusca = iCli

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




                Case 4 'Ver Oferta
                    If GridOf.get_TextMatrix(GridOf.Row, vCNumOf) <> "" Then
                        vNumeroOferta = GridOf.get_TextMatrix(GridOf.Row, vCNumOf)
                        AbreForm(frmOfertas, False)
                    End If



                Case 5 'Busqueda selectiva referencias Clientes
                    sbAbrirBusquedaSelectiva(iRefCli, "Referencias de Clientes")
                    AlfGRC_00.Focus()



                Case 6 'aplicar filtro (facturas)
                    sbLeerFacturas()



                Case 7 'ver documento (Facturas)
                    If GridFA(GridFA.Row, vCAnoTabFA) <> vAnoCurso Then
                        MsgBox("No se pueden consultar documentos de año distinto al año en curso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If GridFA.get_TextMatrix(GridFA.Row, vCNumFA) <> "" Then
                        vTraspasa = GridFA.get_TextMatrix(GridFA.Row, vCNumFA)
                        AbreForm(frmGrabacionAlbaranes, False)
                    End If



                Case 8 'aplicar filtro (pedidos)
                    sbLeerPedidos()



                Case 9 'verdocumento (Pedidos)
                    If GridPed.get_TextMatrix(GridPed.Row, vCNumPed) <> "" Then
                        vTraspasa = GridPed.get_TextMatrix(GridPed.Row, vCNumPed)
                        AbreForm(frmPedidosClientes, False)
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Checks"

    Private Sub Me_aChk_SicoCheck_ValueChanged(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_ValueChanged

        vIndice = aChk.Index(sender)

        Try
            If vIndice = 5 Then 'Cliente clasificado
                '---- Desactivar/Activar controles ----------------------
                aAlf(42).Enabled = aChk(vIndice).Checked
                aAlf(43).Enabled = aChk(vIndice).Checked
                aFec(0).Enabled = aChk(vIndice).Checked
                aFec(1).Enabled = aChk(vIndice).Checked
                aNum(7).Enabled = aChk(vIndice).Checked
                aNum(8).Enabled = aChk(vIndice).Checked
                '--------------------------------------------------------
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aChk_SicoCheck_GotFocus(sender As Object, e As System.EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        vIndice = aChk.Index(sender)
        If fnCamposObligatoriosOK(Me, aChk(vIndice).hWnd, aChk(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Cbo"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)
        If fnCamposObligatoriosOK(Me, aCbo(vIndice).hWnd, aCbo(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub Me_aChk_SicoCheck_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Me.aChk_SicoCheck_KeyPress
    End Sub

    Private Sub Me_aCbo_SelectedValueChanged(sender As Object, e As System.EventArgs) Handles Me.aCbo_SelectedValueChanged


        vIndice = aCbo.Index(sender)
        If PrimeraVez = True Then PrimeraVez = False : Exit Sub

        Select Case vIndice
            Case 1 'pais
                If fnVerificarDC(aAlf(37), aAlf(38), aAlf(39), aAlf(40), Color.Red, Color.Black) = True Then
                    pnIBAN.Text = fnCalculaIBAN(aAlf(37).Text & aAlf(38).Text & aAlf(39).Text & aAlf(40).Text, aCbo(vIndice).SelectedValue.ToString).Substring(0, 4)
                Else
                    pnIBAN.Text = ""
                End If

                ' Si es españa se desactiva lo del Facturar Iva del Pais
                If bload Then
                    If aCbo(vIndice).SelectedValue = "ES" Then
                        aChk(15).Checked = False
                        aChk(15).Enabled = False
                    Else
                        aChk(15).Enabled = True
                    End If
                End If

            Case 4 'buscar en (referencias cliente)
                aAlf(45).Focus()
        End Select


    End Sub

#End Region

#Region "Fec"

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)
        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            lsTablas(iCli).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

            CGridBP = Nothing
            CGridC = Nothing
            CGridDir = Nothing
            CGridRC = Nothing

            sbCerrarTablas(Me)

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

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            
            bload = False

            sbMirarPermisosEspeciales() 'LOPD

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            'sbPoneLocationTablasSiconta(vCodEmpreSiconta)

            sbInicializarColoresEstado()

            sbConfiguraTitulosGrid_BaremosPago()

            sbCargaComboTipoResidencia() 'CARGAR COMBO 'TIPO RESIDENCIA'

            '==========================================================================================
            'CARGAR COMBO 'PAISES'
            '==========================================================================================
            aCbo(1).Items.Clear()
            aCbo(1).Items.Add("(Seleccionar Pais)")
            aCbo(2).Items.Clear()
            aCbo(2).Items.Add("(Seleccionar Pais)")
            Dim vDSet As New DataSet
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(1).DataSource = vDSet.Tables(0)
            aCbo(1).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(1).ValueMember = "Codigo" 'Campo del valor a guardar                        
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(2).DataSource = vDSet.Tables(0)
            aCbo(2).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(2).ValueMember = "Codigo" 'Campo del valor a guardar            
            vDSet.Dispose()
            '==========================================================================================



            '==========================================================================================
            'CARGAR COMBO TIPO CUENTA
            '==========================================================================================
            aCbo(5).Items.Clear()
            aCbo(5).Items.Add("")
            aCbo(5).Items.Add("Intracomunitaria")
            aCbo(5).Items.Add("Extracomunitaria")
            '==========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        aAlf(52).MaxLength = vConfig.DigitosCtaContable

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
            Exit Sub
        End If

        sbConfiguraTitulosGrid_ReferenciasCliente()
        sbConfiguraTitulosGrid_Direcciones()
        sbConfiguraTitulosGrid_Contactos()
        sbConfiguraTitulosGrid_Ofertas()
        sbConfiguraTitulosGrid_Facturas()
        sbConfiguraTitulosGrid_Pedidos()

        If Not bload Then bload = True

    End Sub

#End Region

#Region "Grid Baremos Pago (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGBP_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGBP.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Forma de Pago
                    vIdxTablaBusca = iFPa

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGBP(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        FocoGBP.Focus()
                    Else
                        aAlfGBP(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGBP_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)


        vIndice = aAlfGBP.Index(sender)
        Try

            Select Case vIndice
                Case 0 'Forma Pago
                    If aAlfGBP(vIndice).Text = "" Then aAlfGBP(vIndice).Focus() : Exit Sub
                    aAlfGBP(vIndice).Text = aAlfGBP(vIndice).Text.PadLeft(aAlfGBP(vIndice).MaxLength, "0")
                    pnDesBP.Texto = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlfGBP(vIndice).Text & "'")
                    If lsTablas(iFPa).Status = 4 Then
                        aAlfGBP(vIndice).Text = ""
                        pnDesBP.Texto = ""
                        aAlfGBP(vIndice).Focus() : Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGBP_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGBP.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svBP.Value = 1

                Case 1 'fin
                    svBP.Value = svBP.Maximum

                Case 2 'RePag                
                    CGridBP.LineaAtras()

                Case 3 'AvPag
                    CGridBP.LineaAlante()

                Case 4 'Insert
                    CGridBP.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aNumGBP(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(IBPa).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(IBPa).Tabla_Parseada & " WHERE Id=" & SDbl(CGridBP.Text(GridBP.Row, vCIdBP))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(IBPa).Tabla & " eliminado.", vCodOper, "[Hasta Importe=" & aNumGBP(0).Text & "]")
                        CGridBP.BotonSuprimirLinea()
                        pnDesBP.Texto = ""
                    End If

                Case 6 'Grabar línea                    
                    FocoGBP_Enter(sender, e)
            End Select

            aNumGBP(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGBP_Enter(sender As Object, e As System.EventArgs) Handles FocoGBP.Enter
        Dim vId As Integer

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aNumGBP(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If IsNumeric(aAlf(0).Tag) = False Then
            MsgBox("El cliente no está grabado.", MsgBoxStyle.Exclamation)
            aAlfGBP(0).Focus()
            Exit Sub
        End If

        'comprobar Importe
        If aNumGBP(0).Value <= 0 Then aNumGBP(0).Focus() : Exit Sub

        'Comprobar si se introdujo Forma de Pago
        If aAlfGBP(CGridBP.PrimerText).Text = "" Then aAlfGBP(CGridBP.PrimerText).Focus() : Exit Sub
        '=========================================================================================

        Try
            vId = fnGrabarLineaBP()
            If vId > 0 Then
                CGridBP.BotonGrabarLinea()
                CGridBP.Text(GridBP.Row - 1, vCFP) = CGridBP.Text(GridBP.Row - 1, vCFP) & "-" & lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & CGridBP.Text(GridBP.Row - 1, vCFP) & "'")
                CGridBP.Text(GridBP.Row - 1, vCIdBP) = vId
                pnDesBP.Texto = ""
            End If
            aNumGBP(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridBaremosPago_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridBP.AfterRowColChange

        Try

            CGridBP.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

            '---- Separar código y Nombre ----------------------------------------------
            If GridBP.get_TextMatrix(e.NewRange.r1, vCFP).ToString.Length < 2 Then
                pnDesBP.Texto = ""
                Exit Sub
            End If

            aAlfGBP(0).Text = GridBP.get_TextMatrix(e.NewRange.r1, vCFP).ToString.Substring(0, 2)
            If GridBP.get_TextMatrix(e.NewRange.r1, vCFP).ToString.Length > 4 Then
                pnDesBP.Texto = GridBP.get_TextMatrix(e.NewRange.r1, vCFP).ToString.Substring(3)
            End If
            '--------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridBaremosPago_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridBP.Click
        aNumGBP(0).Focus()
    End Sub

    Private Sub NumGBP_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumGBP.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridBP.PrimerNum Then CGridBP.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridBP.PrimerNum Then CGridBP.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridBP.PrimerNum Then svBP.Value = svBP.Maximum

                Case 36 'Inicio
                    If vIndice = CGridBP.PrimerNum Then svBP.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub SVBP_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svBP.Scroll
        SVBP_ValueChanged(sender, e)
    End Sub

    Private Sub SVBP_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svBP.ValueChanged
        CGridBP.MueveScroll()
    End Sub

#End Region

#Region "Grid Contactos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfCont_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfCont.Index(sender)
        aAlfCont(vIndice).SelectionStart_Texto = 0

    End Sub

    Private Sub aAlfCont_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfCont.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridC.PrimerText + 5 Then CGridC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridC.PrimerText + 5 Then CGridC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridC.PrimerText + 5 Then ScrollVerticalContactos.Value = ScrollVerticalContactos.Maximum

                Case 36 'Inicio
                    If vIndice = CGridC.PrimerText + 5 Then ScrollVerticalContactos.Value = 1
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfCont_SicoText_OnClick(sender As Object, e As System.EventArgs)


    End Sub

    Private Sub aAlfCont_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aAlfCont.Index(sender)

        Try

            Select Case vIndice
                Case 8 'e-mail
                    sbVerificaEmail(aAlfCont(vIndice), Color.Red, Color.Black)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfCont_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoContactos_Enter(sender As Object, e As EventArgs) Handles FocoContactos.Enter

        If aAlfCont(5).Text.Trim = "" Then
            MsgBox("Introducir 'Nombre'.", MsgBoxStyle.Exclamation)
            aAlfCont(5).Focus()
            Exit Sub
        End If

        '---- verificar email -------------
        If aAlfCont(6).ForeColorTexto = Color.Red Then
            MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
            aAlfCont(6).Focus()
            Exit Sub
        End If
        '----------------------------------

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlf(0).Focus() : Exit Sub
        End If

        aAlfCont(CGridC.PrimerText).Text = aAlfCont(5).Text
        aAlfCont(CGridC.PrimerText + 1).Text = aAlfCont(6).Text
        aAlfCont(CGridC.PrimerText + 2).Text = aAlfCont(7).Text
        aAlfCont(CGridC.PrimerText + 3).Text = aAlfCont(8).Text
        aAlfCont(CGridC.PrimerText + 4).Text = aAlfCont(9).Text
        aChk(CGridC.PrimerCheck).Checked = aChk(9).Checked



        CGridC.BotonGrabarLinea()

        sbGrabarContacto()

    End Sub

    Private Sub sbGrabarContacto()

        Try

            If CGridC.Text(ScrollVerticalContactos.Value - 1, vCIdC).ToString = "" Then
                lsTablas(iCCli).AddNew()
            Else
                lsTablas(iCCli).GetDirect(CGridC.Text(ScrollVerticalContactos.Value - 1, vCIdC))
            End If

            lsTablas(iCCli).Fila("Cliente") = aAlf(0).Text 'codigo proveedor
            lsTablas(iCCli).Fila("Nombre") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCNom).ToString 'Nombre
            lsTablas(iCCli).Fila("Cargo") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCCar).ToString 'Cargo
            lsTablas(iCCli).Fila("Telefono") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCTel).ToString 'Teléfono
            lsTablas(iCCli).Fila("Email") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCEma).ToString 'E-mail
            lsTablas(iCCli).Fila("Observaciones") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCObs).ToString 'Observaciones
            lsTablas(iCCli).Fila("Ftra_Email") = CGridC.Text(ScrollVerticalContactos.Value - 1, vCEnv) 'Facturas Email

            If CGridC.Text(ScrollVerticalContactos.Value - 1, vCIdC).ToString = "" Then
                vPosition = lsTablas(iCCli).Insert(True)
                GridC.set_TextMatrix(ScrollVerticalContactos.Value - 1, vCIdC, vPosition)

            Else
                lsTablas(iCCli).Update()
            End If

            If lsTablas(iCCli).Status <> 0 Then
                sbERRORES(lsTablas(iCCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlfCont(CGridC.PrimerText + 5).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCCli).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlfCont(CGridC.PrimerText + 5).Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerContactos()
        Dim vLineaGrid As Integer = 0

        CGridC.Borra_Grid()
        ReDim Gridarray(0 To GridC.Cols - 1)
        GridC.Row = 1
        ScrollVerticalContactos.Maximum = 1
        CGridC.RefrescarScroll = False


        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iCCli).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iCCli).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "' ORDER BY Nombre")


        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCNom) = vSQL("Nombre")
                    Gridarray(vCCar) = vSQL("Cargo")
                    Gridarray(vCTel) = vSQL("Telefono")
                    Gridarray(vCEma) = vSQL("Email")
                    Gridarray(vCObs) = vSQL("Observaciones")
                    If vSQL("Ftra_Email") = False Then
                        Gridarray(vCEnv) = "0"
                    Else
                        Gridarray(vCEnv) = "1"
                    End If
                    Gridarray(vCIdC) = vSQL("Id")

                    CGridC.CargaLineas(Gridarray, vLineaGrid)
                Loop
                vSQL.Close()
                vSQL = Nothing


            End If

            CGridC.RefrescarScroll = True
            ScrollVerticalContactos.Value = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Carga_Contactos()
        Try
            ' Asignamos los campos

            aAlfCont(5).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCNom)   ' Nombre
            aAlfCont(6).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCCar)   ' Cargo
            aAlfCont(7).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCTel)   ' Telefono
            aAlfCont(8).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCEma)    ' Email
            aAlfCont(9).Text = GridC.get_TextMatrix(ScrollVerticalContactos.Value, vCObs)   ' Observaciones
            If CGridC.Text(ScrollVerticalContactos.Value, vCEnv) = "1" Then
                aChk(9).Checked = True
            Else
                aChk(9).Checked = False
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGridC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGridC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    ScrollVerticalContactos.Value = 1

                Case 1 'fin                    
                    ScrollVerticalContactos.Value = ScrollVerticalContactos.Maximum

                Case 2 'RePag                             
                    CGridC.LineaAtras()

                Case 3 'AvPag
                    CGridC.LineaAlante()

                Case 4 'Insert
                    CGridC.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfCont(CGridC.PrimerText + 5).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iCCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCCli).Tabla_Parseada & " WHERE Id=" & CGridC.Text(ScrollVerticalContactos.Value, vCIdC)) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCCli).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                    End If
                    CGridC.BotonSuprimirLinea()
                    For i As Integer = 5 To 9 : aAlfCont(i).Text = "" : Next i
                Case 6 'Grabar
                    If IsNumeric(aAlf(0).Tag) = False Then
                        MsgBox("El cliente no está grabado.", MsgBoxStyle.Exclamation)
                    Else
                        FocoContactos.Focus()
                    End If

                    aAlfCont(CGridC.PrimerText + 5).Focus()
                    Exit Sub
            End Select

            aAlfCont(CGridC.PrimerText + 5).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#Region "Eventos Grid"
    Private Sub GridC_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridC.AfterRowColChange

        Try
            CGridC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridC_Click(sender As Object, e As System.EventArgs) Handles GridC.Click
        aAlfCont(CGridC.PrimerText + 5).Focus()
    End Sub

    Private Sub ScrollVerticalContactos_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles ScrollVerticalContactos.KeyDown
        Try
            If e.KeyCode < 32 And e.KeyCode > 40 Then aAlfCont(CGridC.PrimerText + 5).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub ScrollVerticalContactos_Scroll(sender As Object, e As System.Windows.Forms.ScrollEventArgs) Handles ScrollVerticalContactos.Scroll
        Try
            ScrollVerticalContactos_ValueChanged(sender, e)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub ScrollVerticalContactos_ValueChanged(sender As Object, e As System.EventArgs) Handles ScrollVerticalContactos.ValueChanged
        Try
            CGridC.MueveScroll()
            Carga_Contactos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

#End Region

#Region "Grid Otras Direcciones (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfdire_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfDire.Index(sender)
        aAlfDire(vIndice).SelectionStart_Texto = 0

    End Sub

    Private Sub aAlfdire_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfDire.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridDir.PrimerText + 3 Then CGridDir.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridDir.PrimerText + 3 Then CGridDir.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridDir.PrimerText + 3 Then ScrollVerticalDireciones.Value = ScrollVerticalDireciones.Maximum

                Case 36 'Inicio
                    If vIndice = CGridDir.PrimerText + 3 Then ScrollVerticalDireciones.Value = 1
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfdire_SicoText_OnClick(sender As Object, e As System.EventArgs)


    End Sub

    Private Sub aAlfdire_SicoText_OnTextChanged(sender As Object, e As System.EventArgs)

        vIndice = aAlfDire.Index(sender)

        Try

            Select Case vIndice
                Case 10 'e-mail
                    sbVerificaEmail(aAlfDire(vIndice), Color.Red, Color.Black)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfdire_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        vIndice = aAlfDire.Index(sender)
        Try
            Select Case vIndice
                Case 6
                    If aAlfDire(vIndice).FocoSiguiente <> aAlfDire(vIndice + 1).hWnd Then Exit Sub
                    aAlfDire(vIndice + 1).Text = FnProvincia(fnLeft(aAlfDire(vIndice).Text, 2))
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Focodireciones_Enter(sender As Object, e As EventArgs) Handles FocoDireciones.Enter

        If IsNumeric(aAlf(0).Tag) = False Then
            MsgBox("El cliente no está grabado.", MsgBoxStyle.Exclamation)
            aAlfDire(3).Focus()
            Exit Sub
        End If

        '---- Comprobar datos obligatorios -----------------------------------------
        If aAlfDire(3).Text.Trim = "" Then
            MsgBox("Introducir 'Descripción'.", MsgBoxStyle.Exclamation)
            aAlfDire(3).Focus()
            Exit Sub
        End If

        '---- verificar email -------------
        If aAlfDire(10).ForeColorTexto = Color.Red Then
            MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
            aAlfDire(10).Focus()
            Exit Sub
        End If
        '----------------------------------

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlf(0).Focus() : Exit Sub
        End If

        aAlfDire(CGridDir.PrimerText).Text = aAlfDire(3).Text        ' Decripción
        aAlfDire(CGridDir.PrimerText + 1).Text = aAlfDire(4).Text   ' Dirección
        aAlfDire(CGridDir.PrimerText + 2).Text = aAlfDire(8).Text   ' Telefono
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCPob, aAlfDire(5).Text) ' Población
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCCP, aAlfDire(6).Text) ' C.Postal
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCPro, aAlfDire(7).Text) ' Provincia
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCPais, aCbo(2).SelectedValue.ToString) ' Pais
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCFax, aAlfDire(9).Text) ' Fax
        GridDir.set_TextMatrix(ScrollVerticalDireciones.Value, vCEmaD, aAlfDire(10).Text) ' Email


        CGridDir.BotonGrabarLinea()

        sbGrabarOtrasDirecciones()

        aAlfDire(3).Text = ""
        aAlfDire(4).Text = ""
        aAlfDire(5).Text = ""
        aAlfDire(6).Text = ""
        aAlfDire(7).Text = ""
        aAlfDire(8).Text = ""
        aAlfDire(9).Text = ""
        aAlfDire(10).Text = ""

        aAlfDire(3).Focus()

    End Sub

    Sub sbGrabarOtrasDirecciones()
        Try


            If CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCIdD).ToString = "" Then
                lsTablas(iDir).AddNew()
            Else
                lsTablas(iDir).GetDirect(CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCIdD))
            End If


            lsTablas(iDir).Fila("Codigo") = aAlf(0).Text 'codigo cliente
            lsTablas(iDir).Fila("Tipo") = "C"  'C=Clientes
            lsTablas(iDir).Fila("RazonSocial") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCDes).ToString
            lsTablas(iDir).Fila("Direccion") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCDir).ToString
            lsTablas(iDir).Fila("Poblacion") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCPob).ToString
            lsTablas(iDir).Fila("CP") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCCP).ToString
            lsTablas(iDir).Fila("Provincia") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCPro).ToString
            lsTablas(iDir).Fila("Pais") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCPais).ToString
            lsTablas(iDir).Fila("Telefono") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCTelD).ToString
            lsTablas(iDir).Fila("Fax") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCFax).ToString
            lsTablas(iDir).Fila("Email") = CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCEmaD).ToString

            If CGridDir.Text(ScrollVerticalDireciones.Value - 1, vCIdD).ToString = "" Then
                vPosition = lsTablas(iDir).Insert(True)
                GridDir.set_TextMatrix(ScrollVerticalDireciones.Value - 1, vCIdD, vPosition)
            Else
                lsTablas(iDir).Update()
            End If

            If lsTablas(iDir).Status <> 0 Then
                sbERRORES(lsTablas(iDir), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlfDire(3).Focus()
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Sub SbLeerOtrasDirecciones()
        Dim vLineaGrid As Integer = 0
        CGridDir.Borra_Grid()
        ReDim Gridarray(0 To GridDir.Cols - 1)
        GridDir.Row = 1
        ScrollVerticalDireciones.Maximum = 1
        CGridDir.RefrescarScroll = False


        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iDir).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and Tipo='C' ORDER BY Tipo")

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCDes) = vSQL("RazonSocial")
                    Gridarray(vCDir) = vSQL("Direccion")
                    Gridarray(vCTelD) = vSQL("Telefono")
                    Gridarray(vCPob) = vSQL("Poblacion")
                    Gridarray(vCCP) = vSQL("CP")
                    Gridarray(vCPro) = vSQL("Provincia")
                    Gridarray(vCPais) = vSQL("Pais")
                    Gridarray(vCFax) = vSQL("Fax")
                    Gridarray(vCEmaD) = vSQL("Email")
                    Gridarray(vCIdD) = vSQL("Id")

                    CGridDir.CargaLineas(Gridarray, vLineaGrid)

                Loop
                vSQL.Close()
                vSQL = Nothing
            
            End If

            CGridDir.RefrescarScroll = True
            ScrollVerticalDireciones.Value = vLineaGrid + 1



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Carga_Direciones()
        Try
            ' Asignamos los campos

            aAlfDire(3).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCDes)   ' Descripción
            aAlfDire(4).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCDir)   ' Dirección
            aAlfDire(5).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPob)   ' Población
            aAlfDire(6).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCCP)    ' C.Postañ
            aAlfDire(7).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPro)   ' Provincia
            aAlfDire(8).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCTelD)       ' Telefono
            aAlfDire(9).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCFax)   ' FAx
            aAlfDire(10).Text = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCEmaD) ' Email
            If GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPais) <> "" Then
                aCbo(2).SelectedValue = GridDir.get_TextMatrix(ScrollVerticalDireciones.Value, vCPais)
            Else
                aCbo(2).SelectedValue = "ES"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGDir_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGDir.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    ScrollVerticalDireciones.Value = 1

                Case 1 'fin                    
                    ScrollVerticalDireciones.Value = ScrollVerticalDireciones.Maximum

                Case 2 'RePag                             
                    CGridDir.LineaAtras()

                Case 3 'AvPag
                    CGridDir.LineaAlante()


                Case 4 'Insert
                    CGridDir.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfDire(CGridDir.PrimerText + 3).Focus()
                        Exit Sub
                    End If


                    If lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Id=" & CGridDir.Text(ScrollVerticalDireciones.Value, vCIdD)) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
                    End If
                    CGridDir.BotonSuprimirLinea()
                    For i As Integer = 3 To 10 : aAlfDire(i).Text = "" : Next i
                Case 6 'Grabar
                    FocoDireciones.Focus()
                    aAlfDire(CGridDir.PrimerText + 3).Focus()
                    Exit Sub
            End Select

            aAlfDire(CGridDir.PrimerText + 3).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#Region "Eventos Grid"
    Private Sub GridDir_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDir.AfterRowColChange

        Try
            CGridDir.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDir_Click(sender As Object, e As System.EventArgs) Handles GridDir.Click
        aAlfDire(CGridDir.PrimerText + 3).Focus()
    End Sub

    Private Sub ScrollVerticaldireciones_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles ScrollVerticalDireciones.KeyDown
        Try
            If e.KeyCode < 32 And e.KeyCode > 40 Then aAlfDire(CGridDir.PrimerText + 3).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub ScrollVerticaldireciones_Scroll(sender As Object, e As System.Windows.Forms.ScrollEventArgs) Handles ScrollVerticalDireciones.Scroll
        Try
            ScrollVerticaldireciones_ValueChanged(sender, e)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub ScrollVerticaldireciones_ValueChanged(sender As Object, e As System.EventArgs) Handles ScrollVerticalDireciones.ValueChanged
        Try
            CGridDir.MueveScroll()
            Carga_Direciones()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

#End Region

#Region "Grid Referencias Cliente (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGRC_SicoText_OnGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        vIndice = aAlfGRC.Index(sender)
        aAlfGRC(vIndice).SelectionStart_Texto = 0
    End Sub

    Private Sub aAlfGRC_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)


        vIndice = aAlfGRC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Referencia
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
                        aAlfGRC(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfGRC(2).Focus()
                    Else
                        aAlfGRC(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGRC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGRC.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridRC.PrimerText Then CGridRC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridRC.PrimerText Then CGridRC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridRC.PrimerText Then svRC.Value = svRC.Maximum

                Case 36 'Inicio
                    If vIndice = CGridRC.PrimerText Then svRC.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGRC_SicoText_OnClick(sender As Object, e As System.EventArgs)

        vIndice = aAlfGRC.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlfGRC(vIndice).hWnd, aAlfGRC(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub aAlfGRC_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGRC.Index(sender)

            Select Case vIndice
                Case 0 'Referencia
                    ' Compruebo si ya existe en la grid
                    If aAlfGRC(vIndice).FocoSiguiente <> aAlfGRC(vIndice + 2).hWnd Then Exit Sub
                    If aAlfGRC(vIndice).Text = "" Then aAlfGRC(vIndice).Focus() : Exit Sub

                    If GridRC.get_TextMatrix(GridRC.Row, 0) <> aAlfGRC(vIndice).Text Then
                        For i As Integer = 1 To svRC.Maximum - 1
                            If aAlfGRC(vIndice).Text = GridRC.get_TextMatrix(i, 0) Then
                                MsgBox("Esta Rereferencia ya Existe")
                                svRC.Value = i
                                aAlfGRC(0).Focus() : Exit Sub
                            End If
                        Next i
                    End If


                    aAlfGRC(1).Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlfGRC(vIndice).Text & "'")
                    If lsTablas(iArt).Status = 4 Then
                        aAlfGRC(vIndice).Focus()
                        Exit Sub
                    End If

                Case 2
                    ' Compruebo si ya existe en la grid
                    If aAlfGRC(vIndice).FocoSiguiente <> aAlfGRC(vIndice + 1).hWnd Then Exit Sub
                    If aAlfGRC(vIndice).Text = "" Then aAlfGRC(vIndice).Focus() : Exit Sub

                    If GridRC.get_TextMatrix(GridRC.Row, 2) <> aAlfGRC(vIndice).Text Then
                        For i As Integer = 1 To svRC.Maximum - 1
                            If aAlfGRC(vIndice).Text = GridRC.get_TextMatrix(i, 2) Then
                                MsgBox("Esta Rereferencia ya Existe")
                                svRC.Value = i
                                aAlfGRC(2).Focus() : Exit Sub
                            End If
                        Next i
                    End If


            End Select

            If fnComprobarDatosAlf(Me, aAlfGRC(vIndice)) = False Then Exit Sub

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGRC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGRC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svRC.Value = 1

                Case 1 'fin
                    svRC.Value = svRC.Maximum

                Case 2 'RePag                
                    CGridRC.LineaAtras()

                Case 3 'AvPag
                    CGridRC.LineaAlante()

                Case 4 'Insert
                    CGridRC.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGRC(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iRefCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iRefCli).Tabla_Parseada & " WHERE Id=" & SDbl(CGridRC.Text(svRC.Value, vCIdRC))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iRefCli).Tabla & " eliminado.", vCodOper, "[Ref=" & aAlfGRC(0).Text & "][RefCli=" & aAlfGRC(2).Text & "]")
                        CGridRC.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                    
                    FocoGRC_Enter(sender, e)
            End Select

            aAlfGRC(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGRC_Enter(sender As Object, e As System.EventArgs) Handles FocoGRC.Enter

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        If aAlf(0).Tag = "NO" Then
            MsgBox("El cliente no esta grabado.", MsgBoxStyle.Exclamation)
            aAlfGRC(0).Focus()
            Exit Sub
        End If

        'Comprobar si se introdujo 'Referencia'
        If aAlfGRC(CGridRC.PrimerText).Text = "" Then aAlfGRC(CGridRC.PrimerText).Focus() : Exit Sub

        'Comprobar si se introdujo 'Referencia Cliente'
        If aAlfGRC(2).Text = "" Then aAlfGRC(2).Focus() : Exit Sub
        '=========================================================================================



        '=========================================================================================
        'COMPROBAR SI YA ESTA CARGADA
        '=========================================================================================
        For i As Integer = 1 To svRC.Maximum
            If CGridRC.Text(i, vCRef).ToString.ToUpper = aAlfGRC(0).Text.ToUpper Then
                If i <> svRC.Value Then
                    svRC.Value = i
                    MsgBox("La Referencia introducida ya está grabada.", MsgBoxStyle.Exclamation)
                    aAlfGRC(0).Focus()
                    Exit Sub
                End If
            End If
        Next
        '=========================================================================================



        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGRC(0).Focus()
            Exit Sub
        End If



        Try
            CGridRC.BotonGrabarLinea()

            fnGrabarLineaRC()

            aBtn(2).Tag = ""
            aAlfGRC(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridReferenciasCliente_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridRC.AfterRowColChange

        Try
            CGridRC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridReferenciasCliente_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridRC.Click
        aAlfGRC(0).Focus()
    End Sub

    Private Sub SVRC_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svRC.Scroll
        SVRC_ValueChanged(sender, e)
    End Sub

    Private Sub SVRC_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svRC.ValueChanged
        CGridRC.MueveScroll()
    End Sub

#End Region

#Region "Num"

    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnClick

        vIndice = aNum.Index(sender)
        If fnCamposObligatoriosOK(Me, aNum(vIndice).hWnd, aNum(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Opt"

    Private Sub Me_aOpt_SicoOption_Click(sender As Object, e As System.EventArgs) Handles Me.aOpt_SicoOption_Click

        vIndice = aOpt.Index(sender)
        If fnCamposObligatoriosOK(Me, aOpt(vIndice).hWnd, aOpt(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Tabs"

    Private Sub tbDirecciones_Click(sender As Object, e As System.EventArgs) Handles tbDirecciones.Click

        Select Case tbDirecciones.SelectedIndex
            Case 0 'Direccion principal                
                aAlf(2).Focus()

            Case 1 'Direccion albaranes
                aAlf(7).Focus()

            Case 2 'Direccion Facturas
                aAlf(12).Focus()

            Case 3 'Direccion recibos
                aAlf(17).Focus()

            Case 4 'Direccion dEPARTAMENTOS
                aAlf(47).Focus()

        End Select

    End Sub

    Private Sub tbOtrosDatos_Click(sender As Object, e As System.EventArgs) Handles tbOtrosDatos.Click

        Select Case tbOtrosDatos.SelectedIndex
            Case 0 'Datos del cliente
                aAlf(22).Focus()

            Case 1 'Datos de facturación
                aAlf(31).Focus()

            Case 2 'Datos de pago
                aAlf(34).Focus()

            Case 3 'Baremos de pago
                aNumGBP(0).Focus()

            Case 4 'Riesgo del cliente
                aChk(5).Focus()

                'Case 4 'Ofertas

            Case 5 'Referencias Cliente
                aAlfGRC(0).Focus()

            Case 9 'Otras Direcciones                
                For i As Integer = 3 To 10 : aAlfDire(i).Text = "" : Next i
                aAlfDire(3).Focus()

            Case 10 'Contactos
                For i As Integer = 5 To 9 : aAlfCont(i).Text = "" : Next i
                aAlfCont(5).Focus()

        End Select

    End Sub

#End Region

    '======================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try


            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'Grabar línea de Baremos de Pago
    '(Devuelve el ID de la línea)
    Private Function fnGrabarLineaBP() As Integer
        Dim vExiste As Boolean = False

        fnGrabarLineaBP = 0

        Try

            If lsTablas(IBPa).GetEqual("Id='" & CGridBP.Text(GridBP.Row, vCIdBP) & "'") = False Then
                lsTablas(IBPa).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(IBPa).Fila("Cliente") = aAlf(0).Text
            lsTablas(IBPa).Fila("HastaImporte") = aNumGBP(0).Value
            lsTablas(IBPa).Fila("FormaPago") = aAlfGBP(0).Text

            If vExiste = False Then
                fnGrabarLineaBP = lsTablas(IBPa).Insert(True)
            Else
                fnGrabarLineaBP = lsTablas(IBPa).Fila("Id")
                lsTablas(IBPa).Update()
            End If

            If lsTablas(IBPa).Status <> 0 Then
                fnGrabarLineaBP = 0
                sbERRORES(lsTablas(IBPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'Grabar línea de Referencias Cliente
    '(Devuelve el ID de la línea)

    Sub fnGrabarLineaRC()
        Dim vExiste As Boolean = False


        Try

            If lsTablas(iRefCli).GetEqual("Id='" & CGridRC.Text(svRC.Value - 1, vCIdRC) & "'") = False Then
                lsTablas(iRefCli).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iRefCli).Fila("Cliente") = aAlf(0).Text
            lsTablas(iRefCli).Fila("Referencia") = CGridRC.Text(svRC.Value - 1, 0).ToString
            lsTablas(iRefCli).Fila("RefCliente") = CGridRC.Text(svRC.Value - 1, 2).ToString
            lsTablas(iRefCli).Fila("DesCli") = CGridRC.Text(svRC.Value - 1, 3).ToString

            If vExiste = False Then
                vPosition = lsTablas(iRefCli).Insert(True)
                GridRC.set_TextMatrix(svRC.Value - 1, vCIdRC, vPosition)
            Else
                lsTablas(iRefCli).Update()
            End If

            If lsTablas(iRefCli).Status <> 0 Then
                sbERRORES(lsTablas(iRefCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Procedimientos"

    Private Sub sbAnterior()

        Try
            If lsTablas(iCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iCli).MoveLast()
            Else
                lsTablas(iCli).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCli).MovePrevious()
            End If

            If lsTablas(iCli).Status <> 0 And lsTablas(iCli).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iCli).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iCli).Delete()

            If lsTablas(iCli).Status <> 0 Then
                sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                'Eliminar direcciones
                lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and Tipo <> 'P'")

                'Eliminar Baremos de Pago
                lsTablas(IBPa).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(IBPa).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "'")

                'Eliminar Referencias de Cliente
                lsTablas(iRefCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iRefCli).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "'")

                'Eliminar Contactos
                lsTablas(iCCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCCli).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "'")

                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCli).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar_Direciones(ByVal Tipo As String)
        Try
            'Eliminar direcciones
            lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and Tipo='" & Tipo & "'")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBuscarReferenciaCliente()
        Dim vInicioBusqueda As Integer = 1 'Línea de inicio de la búsqueda (se permite seguir buscando después de la primera aparición)

        If aAlf(45).Text = "" Then aAlf(45).Focus() : Exit Sub

        If SDbl(aBtn(2).Tag) <> 0 Then vInicioBusqueda = SDbl(aBtn(2).Tag) + 1

        For i As Integer = vInicioBusqueda To svRC.Maximum - 1
            If aCbo(4).SelectedIndex = 0 Then 'Buscar en todas las columnas
                If InStr(CGridRC.Text(i, vCRef).ToString.ToUpper, aAlf(45).Text.ToUpper) > 0 Or InStr(CGridRC.Text(i, vCDesRef).ToString.ToUpper, aAlf(45).Text.ToUpper) > 0 Or InStr(CGridRC.Text(i, vCRefCli).ToString.ToUpper, aAlf(45).Text.ToUpper) > 0 Or InStr(CGridRC.Text(i, vCDesCli).ToString.ToUpper, aAlf(45).Text.ToUpper) > 0 Then
                    aBtn(2).Tag = i
                    svRC.Value = i
                    Exit For
                End If
            Else 'buscar por campo seleccionado
                If InStr(CGridRC.Text(i, aCbo(4).SelectedIndex - 1).ToString.ToUpper, aAlf(45).Text.ToUpper) > 0 Then
                    aBtn(2).Tag = i
                    svRC.Value = i
                    Exit For
                End If
            End If
        Next

    End Sub

    Private Sub sbBusquedaSelectiva()

        If Not peF5.Acceso Then
            MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If peF5.Email Then
            sbEnvioAlarmaEmail(vCodOper, "Busqueda Selectiva [F5] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
        End If

        Try
            sbAbrirBusquedaSelectiva(iCli, "Clientes")

            If vTraspasa <> "" Then
                lsTablas(iCli).GetDirect(SDbl(vTraspasa))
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

    Private Sub sbCargaComboTipoResidencia()

        Try
            vValorTR.Items.Clear()
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("(Seleccionar)") : vValorTR.Items.Add("")
            aCbo(0).Items.Add("Residente") : vValorTR.Items.Add("R")
            aCbo(0).Items.Add("Extranjero") : vValorTR.Items.Add("E")
            aCbo(0).Items.Add("Residente U.E.") : vValorTR.Items.Add("U")
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_BaremosPago()

        Try
            CGridBP.Tabla = GridBP
            CGridBP.Flechas = svBP
            CGridBP.Boton = FocoGBP
            CGridBP.Forma = Me
            CGridBP.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridBP.LabelCont = BotoneraGBP
            CGridBP.MostrarCeroEnColumnas = ""
            CGridBP.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGridBP.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridBP.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridBP)

            CGridBP.CtrlTexto = aAlfGBP
            CGridBP.CtrlNumero = aNumGBP

            CGridBP.PrimerText = 0
            CGridBP.PrimerNum = 0

            CGridBP.NumLineas = 5



            ' Titulos: Cabeceras de la Grid            
            '                       0                          1                  2
            CGridBP.Titulos = "Hasta Importe|            Forma de Pago            |Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1
            CGridBP.NumCar = "0802"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1
            CGridBP.Decimales = "0000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  01
            CGridBP.Alinear = "10"
            CGridBP.AlinearCab = "22"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    01
            CGridBP.TipoCampo = "NA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridBP.NumCol = 3
            CGridBP.ColInvisible = 1

            CGridBP.Config_Grid()

            BotoneraGBP.Left = GridBP.Left
            BotoneraGBP.Top = aNumGBP(0).Top + aNumGBP(0).Height

            aAlfGBP(0).Width = 49
            pnDesBP.Top = aAlfGBP(0).Top
            pnDesBP.Left = aAlfGBP(0).Left + aAlfGBP(0).Width
            pnDesBP.Width = GridBP.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpWidth, 0, vCFP) - aAlfGBP(0).Width

            'CGrid.CentrarGrid(SicoGroupGrid)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Contactos()

        Try

            CGridC.Tabla = GridC
            CGridC.Forma = Me
            CGridC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridC.Flechas = ScrollVerticalContactos
            CGridC.LabelCont = BotoneraGC
            CGridC.Boton = FocoContactos
            CGridC.MostrarCeroEnColumnas = ""
            CGridC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            CGridC.AparienciaCajasAutomatica = False
            sbInicializacionGrid(CGridC)

            CGridC.CtrlTexto = aAlfCont
            CGridC.PrimerText = 0
            CGridC.CtrlCheck = aChk
            CGridC.PrimerCheck = 8

            Dim vAlto As Integer = tbOtrosDatos.Height - pnInferiorContactos.Height - tbOtrosDatos.ItemSize.Height - aAlfCont(0).Height
            Dim vNLineas As Integer = Int((vAlto - (BotoneraGC.Height + GridC.get_RowHeight(0))) / GridC.get_RowHeight(1))
            CGridC.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                  1       2       3        4         5       6     6       
            CGridC.Titulos = "Nombre|Cargo|Teléfono|E-mail|Observaciones|E-Em.|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 1 2 3 4 5 6
            CGridC.NumCar = "252520353001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    1 2 3 4 5 6
            CGridC.Decimales = "151500150000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 123456
            CGridC.Alinear = "000002"
            CGridC.AlinearCab = "222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123456
            CGridC.TipoCampo = "AAAAAC"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridC.NumCol = 7
            CGridC.ColInvisible = 1
            CGridC.Config_Grid()
            GridC.ScrollBars = ScrollBars.None
            BotoneraGC.Left = GridC.Left
            BotoneraGC.Top = GridC.Top + GridC.Height
            CGridC.ListaDeImagenes(5, imageListCon)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Direcciones()

        Try
            CGridDir.Tabla = GridDir
            CGridDir.Forma = Me
            CGridDir.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridDir.Flechas = ScrollVerticalDireciones
            CGridDir.LabelCont = BotoneraGOtrasDir
            CGridDir.Boton = FocoDireciones
            CGridDir.MostrarCeroEnColumnas = ""
            CGridDir.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            CGridDir.AparienciaCajasAutomatica = False
            sbInicializacionGrid(CGridDir)

            CGridDir.CtrlTexto = aAlfDire
            CGridDir.PrimerText = 0


            Dim vAlto As Integer = tbOtrosDatos.Height - pnInferiorDirecciones.Height - tbOtrosDatos.ItemSize.Height - aAlfDire(0).Height
            Dim vNLineas As Integer = Int((vAlto - (BotoneraGOtrasDir.Height + GridDir.get_RowHeight(0))) / GridDir.get_RowHeight(1))
            CGridDir.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid
            ' Cuando es Cliente y una Referencias
            '                       0           1         2     3      4      5      6      7    8    9
            CGridDir.Titulos = "Descripción|Dirección|Teléfono|CP|Provincia|Pais|Población|Fax|E-mail|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5 6 7 8 9
            CGridDir.NumCar = "505025"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1
            CGridDir.Decimales = "000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   00
            CGridDir.Alinear = "000000"
            CGridDir.AlinearCab = "2222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01
            CGridDir.TipoCampo = "AAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDir.NumCol = 10
            CGridDir.ColInvisible = 7

            CGridDir.Config_Grid()
            GridDir.ScrollBars = ScrollBars.None
            BotoneraGOtrasDir.Left = GridDir.Left
            BotoneraGOtrasDir.Top = GridDir.Top + GridDir.Height

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Ofertas()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridOf)
            CGridOf.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridOf.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridOf.Tabla = GridOf
            CGridOf.Forma = Me

            Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridOf.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0      1           2            3           4     
            CGridOf.Titulos = "Fecha|Nº Oferta|Importe Oferta|Situación|Observaciones|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2  3  4
            CGridOf.NumCar = "010012010002050"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4                         
            CGridOf.Decimales = "0000020000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  01234
            CGridOf.Alinear = "22120"
            CGridOf.AlinearCab = "22222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    01234
            CGridOf.TipoCampo = "FANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridOf.NumCol = 6
            CGridOf.ColInvisible = 1

            CGridOf.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridOf.ExtendLastCol = True
            GridOf.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Pedidos()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridPed)
            CGridPed.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridPed.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaVacia
            CGridPed.AnchoColumnaFija = 30
            CGridPed.Tabla = GridPed
            CGridPed.Forma = Me

            Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridPed.Top - GridPed.get_RowHeight(0)) / GridPed.get_RowHeight(1))
            CGridPed.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      1       2        3         4           5      6    7    8     9      10     11
            CGridPed.Titulos = "Fecha|Nº Pedido|Referencia|Descripción|Cantidad|Año|Serie|NPed|LinPed|AñoTabla|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    1  2  3  4  5
            CGridPed.NumCar = "010015015040008"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      1 2 3 4                          5
            CGridPed.Decimales = "00000000" & vDecimales.Unidades.ToString.PadLeft(2)

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   12345
            CGridPed.Alinear = "22001"
            CGridPed.AlinearCab = "22222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     12345
            CGridPed.TipoCampo = "FAAAN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 11
            CGridPed.ColInvisible = 6

            CGridPed.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridPed.ExtendLastCol = True
            GridPed.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Facturas()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridFA)
            CGridFA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridFA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridFA.Tabla = GridFA
            CGridFA.Forma = Me

            Dim vNLineas As Short = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridFA.Top - GridFA.get_RowHeight(0)) / GridFA.get_RowHeight(1))
            CGridFA.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                    0        1              2          3         4            5            6         7
            CGridFA.Titulos = "Fecha| Nº Documento | Importe |Nº Factura|Año tabla|Serie documento|Tipo documento|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                   0  1  2  3
            CGridFA.NumCar = "010012014012"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3
            CGridFA.Decimales = "00000200"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridFA.Alinear = "2212"
            CGridFA.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridFA.TipoCampo = "FANA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridFA.NumCol = 8
            CGridFA.ColInvisible = 4

            CGridFA.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridFA.ExtendLastCol = False
            GridFA.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_ReferenciasCliente()

        Try
            CGridRC.Tabla = GridRC
            CGridRC.Flechas = svRC
            CGridRC.Boton = FocoGRC
            CGridRC.Forma = Me
            CGridRC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridRC.AparienciaCajasAutomatica = False
            CGridRC.LabelCont = BotoneraGRC
            CGridRC.MostrarCeroEnColumnas = ""

            If CfgGriD.CapturaEnGrid = True Then
                CGridRC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridRC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridRC)

            CGridRC.CtrlTexto = aAlfGRC

            CGridRC.PrimerText = 0

            Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - (BotoneraGRC.Height + aAlfGRC(CGridRC.PrimerText).Height + GridRC.get_RowHeight(0))) / GridRC.get_RowHeight(1))
            CGridRC.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                       0          1               2                  3
            CGridRC.Titulos = "Referencia|Descripción|Ref.Cliente|Descripción Cliente|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3
            CGridRC.NumCar = vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "401565"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3
            CGridRC.Decimales = "00000005"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridRC.Alinear = "0000"
            CGridRC.AlinearCab = "2222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridRC.TipoCampo = "AAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridRC.NumCol = 5
            CGridRC.ColInvisible = 1

            CGridRC.Config_Grid()

            'CGrid.CentrarGrid(SicoGroupGrid)

            '========================================================================
            'CARGAR COMBO DE BUSQUEDA
            '========================================================================
            PrimeraVez = True

            aCbo(4).Items.Add("Todos los campos")

            For c As Integer = 0 To CGridRC.NumCol - CGridRC.ColInvisible - 1
                aCbo(4).Items.Add(GridRC(0, c))
            Next

            aCbo(4).SelectedIndex = 0
            '========================================================================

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

            '==================================================================================================
            'COMPROBAR DEMO
            '==================================================================================================
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iCli).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '==================================================================================================

            '==================================================================================================
            'COMPROBAR DATOS OBLIGATORIOS
            '==================================================================================================
            '---- NOMBRE COMERCIAL -------------
            If aAlf(1).Text = "" Then
                MsgBox("Introducir 'Nombre Comercial'.", MsgBoxStyle.Exclamation)
                aAlf(1).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- verificar NIF ------------------
            If aAlf(22).Text <> "" And aCbo(1).Text = "ESPAÑA" Then
                If fnVerificaNif(aAlf(22).Text) = False Then
                    MsgBox("CIF/NIF incorrecto.", MsgBoxStyle.Exclamation)
                    aAlf(22).Focus()
                    Exit Sub
                End If
            End If
            '-------------------------------------

            '---- vendedor ------------------
            If aAlf(31).Text = "" Then
                MsgBox("Asignar 'Vendedor'.", MsgBoxStyle.Exclamation)
                aAlf(31).Focus()
                Exit Sub
            End If
            '-------------------------------------

            '---- verificar email -------------
            If aAlf(25).ForeColorTexto = Color.Red Then
                MsgBox("Formato de E-mail no valido.", MsgBoxStyle.Exclamation)
                aAlf(25).Focus()
                Exit Sub
            End If
            '----------------------------------

            '---- Cliente clasificado -------------------
            If aChk(5).Checked = True Then
                'Comprobar Compañia
                If aAlf(42).Text = "" Then
                    MsgBox("Introducir Compañia de Riesgo.", MsgBoxStyle.Exclamation)
                    aAlf(42).Focus()
                    Exit Sub
                End If

                'Fecha inicio
                If IsDate(aFec(0).Text) = False Then
                    MsgBox("Introducir 'Fecha Inicio'.", MsgBoxStyle.Exclamation)
                    aFec(0).Focus()
                    Exit Sub
                End If

                'Importe Riesgo y documentos riesgo
                If aNum(7).Value + aNum(8).Value = 0 Then
                    MsgBox("Introducir 'Importe Riesgo' o 'Documentos Riesgo'.", MsgBoxStyle.Exclamation)
                    aNum(7).Focus()
                    Exit Sub
                End If
            End If
            '--------------------------------------------

            '---- Compañia Adicional -------------------------
            If aAlf(44).Text <> "" Then
                'Fecha inicio
                If IsDate(aFec(2).Text) = False Then
                    MsgBox("Introducir 'Fecha Inicio'.", MsgBoxStyle.Exclamation)
                    aFec(2).Focus()
                    Exit Sub
                End If

                'Importe Riesgo y documentos riesgo
                If aNum(9).Value + aNum(10).Value = 0 Then
                    MsgBox("Introducir 'Importe Riesgo' o 'Documentos Riesgo'.", MsgBoxStyle.Exclamation)
                    aNum(9).Focus()
                    Exit Sub
                End If
            End If
            '-------------------------------------------------

            '---- Cta.Contable ----------------------------------------
            If aAlf(52).Text = "" Then
                aAlf(52).Text = "430" & aAlf(0).Text.PadLeft(vConfig.DigitosCtaContable - 3, "0")
            End If

            If aAlf(52).Text.Length < vConfig.DigitosCtaContable Then
                MsgBox("Longitud de 'Cta.Contable' incorrecta.", MsgBoxStyle.Exclamation)
                aAlf(52).Focus()
                Exit Sub
            End If
            '----------------------------------------------------------

            If aNum(2).Value = 0 Then aNum(2).Value = 1 'Copias Albaran
            If aNum(3).Value = 0 Then aNum(3).Value = 1 'Copias Factura
            If aAlf(32).Text = "" Then aAlf(32).Text = aAlf(0).Text 'Facturar a            
            ' Fin: Comprobar datos obligatorios
            '==================================================================================================

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iCli).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                    'aAlf(0).Tag = lsTablas(iCli).Fila("Id").ToString
                    aAlf(0).Text = fnProximoCodigo(lsTablas(iCli), "Codigo").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iCli).AddNew()
            Else
                lsTablas(iCli).GetDirect(SDbl(aAlf(0).Tag))
            End If

            lsTablas(iCli).Fila("Codigo") = aAlf(0).Text
            lsTablas(iCli).Fila("NombreComercial") = aAlf(1).Texto.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCli).Fila("RazonSocial") = aAlf(2).Texto.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCli).Fila("Direccion") = aAlf(3).Texto.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCli).Fila("Poblacion") = aAlf(4).Texto.Replace("'", "").Replace(Chr(34), "")
            lsTablas(iCli).Fila("CP") = aAlf(5).Text
            lsTablas(iCli).Fila("Provincia") = aAlf(6).Text.Replace("'", "").Replace(Chr(34), "")
            If IsNothing(aCbo(1).SelectedValue) = True Then
                lsTablas(iCli).Fila("Pais") = ""
            Else
                lsTablas(iCli).Fila("Pais") = aCbo(1).SelectedValue.ToString
            End If
            lsTablas(iCli).Fila("NIF") = aAlf(22).Text
            lsTablas(iCli).Fila("Telefono") = aAlf(23).Text
            lsTablas(iCli).Fila("Fax") = aAlf(24).Text
            lsTablas(iCli).Fila("Email") = aAlf(25).Texto
            lsTablas(iCli).Fila("Web") = aAlf(26).Texto
            lsTablas(iCli).Fila("CodProveedor") = aAlf(27).Text
            lsTablas(iCli).Fila("Zona") = aAlf(28).Text
            lsTablas(iCli).Fila("Sector") = aAlf(29).Text

            '---- Datos de facturación------------------------------------------------------------------
            lsTablas(iCli).Fila("ClientePrecios") = aAlf(30).Text
            lsTablas(iCli).Fila("Vendedor") = aAlf(31).Text
            lsTablas(iCli).Fila("FacturarA") = aAlf(32).Text
            lsTablas(iCli).Fila("Tarifa") = aAlf(33).Text

            Select Case aCbo(3).Text.ToUpper 'RECARGO EQUIVALENCIA
                Case "NO"
                    lsTablas(iCli).Fila("RecEq") = "N"

                Case "SI"
                    lsTablas(iCli).Fila("RecEq") = "S"

                Case Else
                    lsTablas(iCli).Fila("RecEq") = "0"
            End Select

            lsTablas(iCli).Fila("Dto") = aNum(0).Value
            lsTablas(iCli).Fila("Portes") = aNum(1).Value
            lsTablas(iCli).Fila("CopiasAlb") = aNum(2).Value
            lsTablas(iCli).Fila("CopiasFac") = aNum(3).Value
            lsTablas(iCli).Fila("AgruparRecibos") = fnGrabarCheck(aChk(2).Checked)
            lsTablas(iCli).Fila("FacturaAlb") = fnGrabarCheck(aChk(3).Checked)
            lsTablas(iCli).Fila("PedirDatosAlb") = fnGrabarCheck(aChk(4).Checked)

            If aOpt(2).Checked = True Then 'Facturacion Mensual
                lsTablas(iCli).Fila("TipoFacturacion") = "M"
            End If
            If aOpt(3).Checked = True Then 'Facturacion Quincenal
                lsTablas(iCli).Fila("TipoFacturacion") = "Q"
            End If
            If aOpt(4).Checked = True Then 'Facturacion Semanal
                lsTablas(iCli).Fila("TipoFacturacion") = "S"
            End If
            If aOpt(5).Checked = True Then 'Facturacion Diaria
                lsTablas(iCli).Fila("TipoFacturacion") = "D"
            End If

            lsTablas(iCli).Fila("TextoMoneda") = aAlf(46).Text
            lsTablas(iCli).Fila("CtaContable") = aAlf(52).Text

            If aCbo(5).Text = "" Then
                lsTablas(iCli).Fila("TipoCuenta") = ""
            Else
                lsTablas(iCli).Fila("TipoCuenta") = aCbo(5).Text.Substring(0, 1)
            End If

            lsTablas(iCli).Fila("FraIvaPais") = aChk(15).Checked
            '------------------------------------------------------------------------------------------

            '---- Datos de Pago --------------------------------------------------------------------
            lsTablas(iCli).Fila("FormaPago") = aAlf(34).Text
            lsTablas(iCli).Fila("Dia1Pago") = aNum(4).Value
            lsTablas(iCli).Fila("Dia2Pago") = aNum(5).Value
            lsTablas(iCli).Fila("Dia3Pago") = aNum(6).Value
            lsTablas(iCli).Fila("Banco") = aAlf(35).Text
            lsTablas(iCli).Fila("Agencia") = aAlf(36).Text
            lsTablas(iCli).Fila("IBAN") = pnIBAN.Text
            lsTablas(iCli).Fila("Entidad") = aAlf(37).Text
            lsTablas(iCli).Fila("Oficina") = aAlf(38).Text
            lsTablas(iCli).Fila("DC") = aAlf(39).Text
            lsTablas(iCli).Fila("NCuenta") = aAlf(40).Text
            lsTablas(iCli).Fila("BIC") = aAlf(41).Text
            '---------------------------------------------------------------------------------------

            '---- Riesgo ---------------------------------------------------------------------------
            lsTablas(iCli).Fila("ClienteClasificado") = fnGrabarCheck(aChk(5).Checked)
            lsTablas(iCli).Fila("Compañia") = aAlf(42).Text
            lsTablas(iCli).Fila("NumCESCE") = aAlf(43).Text
            lsTablas(iCli).Fila("FechaIniRiesgo") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iCli).Fila("FechaFinRiesgo") = fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
            lsTablas(iCli).Fila("ImporteRiesgo") = aNum(7).Value
            lsTablas(iCli).Fila("DocRiesgo") = aNum(8).Value
            lsTablas(iCli).Fila("CompañiaAd") = aAlf(44).Text
            lsTablas(iCli).Fila("FechaIniRiesgoAd") = fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar)
            lsTablas(iCli).Fila("FechaFinRiesgoAd") = fnValidaFecha(aFec(3).Text, SentidoFecha.F_Grabar)
            lsTablas(iCli).Fila("ImporteRiesgoAd") = aNum(9).Value
            lsTablas(iCli).Fila("DocRiesgoAd") = aNum(10).Value
            '---------------------------------------------------------------------------------------

            '---- Factura electronica -----------------------------------
            If aOpt(0).Checked = True Then 'Persona Juridica
                lsTablas(iCli).Fila("Persona") = "J"
            End If
            If aOpt(1).Checked = True Then 'Persona Fisica
                lsTablas(iCli).Fila("Persona") = "F"
            End If
            lsTablas(iCli).Fila("TipoResidencia") = vValorTR.Items(aCbo(0).SelectedIndex)
            '------------------------------------------------------------

            lsTablas(iCli).Fila("NoVender") = fnGrabarCheck(aChk(0).Checked)
            lsTablas(iCli).Fila("ConsultarVender") = fnGrabarCheck(aChk(1).Checked)
            lsTablas(iCli).Fila("Facturas_Email") = aChk(6).Checked
            lsTablas(iCli).Fila("Impr_Escan") = aChk(7).Checked
            lsTablas(iCli).Fila("Ref_Propia") = aChk(10).Checked
            lsTablas(iCli).Fila("Plataforma") = aChk(13).Checked
            lsTablas(iCli).Fila("ExentoReciclaje") = aChk(14).Checked
            lsTablas(iCli).Fila("Notas") = aBtn(0).Tag
            lsTablas(iCli).Fila("Avisos") = aBtn(1).Tag

            If aAlf(0).Tag = "NO" Then
                lsTablas(iCli).Insert()
            Else
                lsTablas(iCli).Update()
            End If

            If lsTablas(iCli).Status <> 0 Then
                sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarDirecciones() 'Grabar direcciones de Albaranes/Facturas/Recibos                
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iCli).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            If vClavePasa <> "" Then
                Me.Close()
                Exit Sub
            End If
            ' -------------------------------------------



            ' -- Archivo Documental. ------------------------
            ' Se genera Pdf de la Ficha y se graba en el archivo documental
            If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                vArchDocu.CrearPDF(aAlf(0).Text, vArchDocu.eTipoCarpeta.Clientes)
                vArchDocu.GrabarArchivoDocumental(aAlf(0).Text & ".pdf", vArchDocu.eTipoCarpeta.Clientes)
            End If
            ' -------------------------------------------


            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabarDirecciones()
        Dim vNueva As Boolean

        Try
            '============================================================================================
            'GRABAR DIRECCION DE ALBARANES
            '============================================================================================
            If (aAlf(7).Text & aAlf(8).Text & aAlf(9).Text & aAlf(10).Text & aAlf(11).Text).Trim = "" Then
                'Eliminar dirección de la tabla
                If lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo'" & aAlf(0).Text & "' AND Tipo='A'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "][Tipo=A]")
                End If
            Else
                vNueva = False
                If lsTablas(iDir).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='A'") = False Then
                    lsTablas(iDir).AddNew()
                    vNueva = True
                End If

                lsTablas(iDir).Fila("Codigo") = aAlf(0).Text 'codigo cliente
                lsTablas(iDir).Fila("Tipo") = "A"  'A=Albaranes / F=Facturas / R=Recibos / O=Otras
                lsTablas(iDir).Fila("RazonSocial") = aAlf(7).Text
                lsTablas(iDir).Fila("Direccion") = aAlf(8).Text
                lsTablas(iDir).Fila("Poblacion") = aAlf(9).Text
                lsTablas(iDir).Fila("CP") = aAlf(10).Text
                lsTablas(iDir).Fila("Provincia") = aAlf(11).Text
                lsTablas(iDir).Fila("Pais") = ""
                lsTablas(iDir).Fila("Telefono") = ""
                lsTablas(iDir).Fila("Fax") = ""
                lsTablas(iDir).Fila("Email") = ""

                If vNueva = True Then
                    lsTablas(iDir).Insert()
                Else
                    lsTablas(iDir).Update()
                End If

                If lsTablas(iDir).Status <> 0 Then
                    sbERRORES(lsTablas(iDir), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If
            '============================================================================================



            '============================================================================================
            'GRABAR DIRECCION DE FACTURAS
            '============================================================================================
            If (aAlf(12).Text & aAlf(13).Text & aAlf(14).Text & aAlf(15).Text & aAlf(16).Text).Trim = "" Then
                'Eliminar dirección de la tabla
                If lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' AND Tipo='F'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "][Tipo=F]")
                End If
            Else
                vNueva = False
                If lsTablas(iDir).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='F'") = False Then
                    lsTablas(iDir).AddNew()
                    vNueva = True
                End If

                lsTablas(iDir).Fila("Codigo") = aAlf(0).Text 'codigo cliente
                lsTablas(iDir).Fila("Tipo") = "F"  'A=Albaranes / F=Facturas / R=Recibos / O=Otras
                lsTablas(iDir).Fila("RazonSocial") = aAlf(12).Text
                lsTablas(iDir).Fila("Direccion") = aAlf(13).Text
                lsTablas(iDir).Fila("Poblacion") = aAlf(14).Text
                lsTablas(iDir).Fila("CP") = aAlf(15).Text
                lsTablas(iDir).Fila("Provincia") = aAlf(16).Text
                lsTablas(iDir).Fila("Pais") = ""
                lsTablas(iDir).Fila("Telefono") = ""
                lsTablas(iDir).Fila("Fax") = ""
                lsTablas(iDir).Fila("Email") = ""

                If vNueva = True Then
                    lsTablas(iDir).Insert()
                Else
                    lsTablas(iDir).Update()
                End If

                If lsTablas(iDir).Status <> 0 Then
                    sbERRORES(lsTablas(iDir), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If
            '============================================================================================



            '============================================================================================
            'GRABAR DIRECCION DE RECIBOS
            '============================================================================================
            If (aAlf(17).Text & aAlf(18).Text & aAlf(19).Text & aAlf(20).Text & aAlf(21).Text).Trim = "" Then
                'Eliminar dirección de la tabla
                If lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' AND Tipo='R'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "][Tipo=R]")
                End If
            Else
                vNueva = False
                If lsTablas(iDir).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='R'") = False Then
                    lsTablas(iDir).AddNew()
                    vNueva = True
                End If

                lsTablas(iDir).Fila("Codigo") = aAlf(0).Text 'codigo cliente
                lsTablas(iDir).Fila("Tipo") = "R"  'A=Albaranes / F=Facturas / R=Recibos / O=Otras
                lsTablas(iDir).Fila("RazonSocial") = aAlf(17).Text
                lsTablas(iDir).Fila("Direccion") = aAlf(18).Text
                lsTablas(iDir).Fila("Poblacion") = aAlf(19).Text
                lsTablas(iDir).Fila("CP") = aAlf(20).Text
                lsTablas(iDir).Fila("Provincia") = aAlf(21).Text
                lsTablas(iDir).Fila("Pais") = ""
                lsTablas(iDir).Fila("Telefono") = ""
                lsTablas(iDir).Fila("Fax") = ""
                lsTablas(iDir).Fila("Email") = ""

                If vNueva = True Then
                    lsTablas(iDir).Insert()
                Else
                    lsTablas(iDir).Update()
                End If

                If lsTablas(iDir).Status <> 0 Then
                    sbERRORES(lsTablas(iDir), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If

            '============================================================================================
            'GRABAR DIRECCION DE DEPARTAMENTOS
            '============================================================================================
            If (aAlf(47).Text & aAlf(48).Text & aAlf(49).Text & aAlf(50).Text & aAlf(51).Text).Trim = "" Then
                'Eliminar dirección de la tabla
                If lsTablas(iDir).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' AND Tipo='D'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDir).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "][Tipo=D]")
                End If
            Else
                vNueva = False
                If lsTablas(iDir).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='D'") = False Then
                    lsTablas(iDir).AddNew()
                    vNueva = True
                End If

                lsTablas(iDir).Fila("Codigo") = aAlf(0).Text 'codigo cliente
                lsTablas(iDir).Fila("Tipo") = "D"  'A=Albaranes / F=Facturas / R=Recibos / O=Otras
                lsTablas(iDir).Fila("RazonSocial") = aAlf(47).Text
                lsTablas(iDir).Fila("Direccion") = aAlf(48).Text
                lsTablas(iDir).Fila("Poblacion") = aAlf(49).Text
                lsTablas(iDir).Fila("CP") = aAlf(50).Text
                lsTablas(iDir).Fila("Provincia") = aAlf(51).Text
                lsTablas(iDir).Fila("Pais") = ""
                lsTablas(iDir).Fila("Telefono") = ""
                lsTablas(iDir).Fila("Fax") = ""
                lsTablas(iDir).Fila("Email") = ""

                If vNueva = True Then
                    lsTablas(iDir).Insert()
                Else
                    lsTablas(iDir).Update()
                End If

                If lsTablas(iDir).Status <> 0 Then
                    sbERRORES(lsTablas(iDir), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try
            If fnControlBloqueos(iCli, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iCli).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iCli).Fila("Codigo").ToString
            aAlf(1).Text = lsTablas(iCli).Fila("NombreComercial").ToString
            aAlf(2).Text = lsTablas(iCli).Fila("RazonSocial").ToString
            aAlf(3).Text = lsTablas(iCli).Fila("Direccion").ToString
            aAlf(4).Text = lsTablas(iCli).Fila("Poblacion").ToString
            aAlf(5).Text = lsTablas(iCli).Fila("CP").ToString
            aAlf(6).Text = lsTablas(iCli).Fila("Provincia").ToString
            aCbo(1).SelectedValue = IIf(lsTablas(iCli).Fila("Pais").ToString.Trim = "", "ES", lsTablas(iCli).Fila("Pais").ToString)
            aAlf(22).Text = lsTablas(iCli).Fila("NIF").ToString
            aAlf(23).Text = lsTablas(iCli).Fila("Telefono").ToString
            aAlf(24).Text = lsTablas(iCli).Fila("Fax").ToString
            aAlf(25).Text = lsTablas(iCli).Fila("Email").ToString
            aAlf(26).Text = lsTablas(iCli).Fila("Web").ToString
            aAlf(27).Text = lsTablas(iCli).Fila("CodProveedor").ToString
            aAlf(28).Text = lsTablas(iCli).Fila("Zona").ToString
            pnDesZona.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(28).Text & "'")
            aAlf(29).Text = lsTablas(iCli).Fila("Sector").ToString
            pnDesSector.Text = lsTablas(iSec).Leer_Registro_Libre(lsTablas(iSec).Tabla, "Nombre", "Codigo='" & aAlf(29).Text & "'")

            '---- Datos de Facturación ---------------------------------------------------------------------
            aAlf(30).Text = lsTablas(iCli).Fila("ClientePrecios").ToString
            PnDesprecios.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(30).Text & "'")
            aAlf(31).Text = lsTablas(iCli).Fila("Vendedor").ToString
            pnDesVendedor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(31).Text & "'")
            aAlf(32).Text = lsTablas(iCli).Fila("FacturarA").ToString
            pnDesFacturarA.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(32).Text & "'")
            aAlf(33).Text = lsTablas(iCli).Fila("Tarifa").ToString
            pnDesTarifa.Text = lsTablas(iTar).Leer_Registro_Libre(lsTablas(iTar).Tabla, "Nombre", "Codigo='" & aAlf(33).Text & "'")

            Select Case lsTablas(iCli).Fila("RecEq").ToString
                Case "N"
                    aCbo(3).SelectedIndex = aCbo(3).FindString("N")

                Case "S"
                    aCbo(3).SelectedIndex = aCbo(3).FindString("S")

                Case Else
                    aCbo(3).SelectedIndex = aCbo(3).FindString("E")
            End Select

            aNum(0).Value = lsTablas(iCli).Fila("Dto")
            aNum(1).Value = lsTablas(iCli).Fila("Portes")
            aNum(2).Value = lsTablas(iCli).Fila("CopiasAlb")
            aNum(3).Value = lsTablas(iCli).Fila("CopiasFac")
            aChk(2).Checked = fnLeerCheck(lsTablas(iCli).Fila("AgruparRecibos").ToString)
            aChk(3).Checked = fnLeerCheck(lsTablas(iCli).Fila("FacturaAlb").ToString)
            aChk(4).Checked = fnLeerCheck(lsTablas(iCli).Fila("PedirDatosAlb").ToString)
            aChk(6).Checked = lsTablas(iCli).Fila("Facturas_Email")
            aChk(7).Checked = lsTablas(iCli).Fila("Impr_Escan")
            aChk(10).Checked = lsTablas(iCli).Fila("Ref_Propia")
            aChk(13).Checked = lsTablas(iCli).Fila("Plataforma")
            aChk(14).Checked = lsTablas(iCli).Fila("ExentoReciclaje")

            Select Case lsTablas(iCli).Fila("TipoFacturacion").ToString
                Case "M" 'Mensual
                    aOpt(2).Checked = True

                Case "Q" 'Quincenal
                    aOpt(3).Checked = True

                Case "S" 'Semanal
                    aOpt(4).Checked = True

                Case "D" 'Diaria
                    aOpt(5).Checked = True
            End Select

            aAlf(46).Text = lsTablas(iCli).Fila("TextoMoneda").ToString
            aAlf(52).Text = lsTablas(iCli).Fila("CtaContable").ToString

            Select Case lsTablas(iCli).Fila("TipoCuenta").ToString
                Case "I" 'intracomunitaria
                    aCbo(5).SelectedIndex = aCbo(5).FindString("Intra")

                Case "E"
                    aCbo(5).SelectedIndex = aCbo(5).FindString("Extra")

                Case Else
                    aCbo(5).SelectedIndex = 0
            End Select

            aChk(15).Checked = lsTablas(iCli).Fila("FraIvaPais")
            ' Si es españa se desactiva lo del Facturar Iva del Pais
            If aCbo(1).SelectedValue = "ES" Then
                aChk(15).Checked = False
                aChk(15).Enabled = False
            Else
                aChk(15).Enabled = True
            End If


            '------------------------------------------------------------------------------------------------

            '---- Datos de Pago -----------------------------------------------------------------------------
            aAlf(34).Text = lsTablas(iCli).Fila("FormaPago").ToString
            pnDesFPago.Text = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & aAlf(34).Text & "'")
            aNum(4).Value = lsTablas(iCli).Fila("Dia1Pago")
            aNum(5).Value = lsTablas(iCli).Fila("Dia2Pago")
            aNum(6).Value = lsTablas(iCli).Fila("Dia3Pago")
            aAlf(35).Text = lsTablas(iCli).Fila("Banco").ToString
            aAlf(36).Text = lsTablas(iCli).Fila("Agencia").ToString
            pnIBAN.Text = lsTablas(iCli).Fila("IBAN").ToString
            aAlf(37).Text = lsTablas(iCli).Fila("Entidad").ToString
            aAlf(38).Text = lsTablas(iCli).Fila("Oficina").ToString
            aAlf(39).Text = lsTablas(iCli).Fila("DC").ToString
            aAlf(40).Text = lsTablas(iCli).Fila("NCuenta").ToString
            aAlf(41).Text = lsTablas(iCli).Fila("BIC").ToString

            fnVerificarDC(aAlf(37), aAlf(38), aAlf(39), aAlf(40), Color.Red, Color.Black)
            '------------------------------------------------------------------------------------------------

            '---- Riesgo ------------------------------------------------------------------------------------
            aChk(5).Checked = fnLeerCheck(lsTablas(iCli).Fila("ClienteClasificado").ToString)
            aAlf(42).Text = lsTablas(iCli).Fila("Compañia").ToString
            pnDesCompañia.Text = lsTablas(iCRi).Leer_Registro_Libre(lsTablas(iCRi).Tabla, "Nombre", "Codigo='" & aAlf(42).Text & "'")
            aAlf(43).Text = lsTablas(iCli).Fila("NumCESCE").ToString
            aFec(0).Text = fnValidaFecha(lsTablas(iCli).Fila("FechaIniRiesgo").ToString, SentidoFecha.F_Leer)
            aFec(1).Text = fnValidaFecha(lsTablas(iCli).Fila("FechaFinRiesgo").ToString, SentidoFecha.F_Leer)
            aNum(7).Value = lsTablas(iCli).Fila("ImporteRiesgo")
            aNum(8).Value = lsTablas(iCli).Fila("DocRiesgo")
            aAlf(44).Text = lsTablas(iCli).Fila("CompañiaAd").ToString
            pnDesCompañiaAd.Text = lsTablas(iCRi).Leer_Registro_Libre(lsTablas(iCRi).Tabla, "Nombre", "Codigo='" & aAlf(44).Text & "'")
            aFec(2).Text = fnValidaFecha(lsTablas(iCli).Fila("FechaIniRiesgoAd").ToString, SentidoFecha.F_Leer)
            aFec(3).Text = fnValidaFecha(lsTablas(iCli).Fila("FechaFinRiesgoAd").ToString, SentidoFecha.F_Leer)
            aNum(9).Value = lsTablas(iCli).Fila("ImporteRiesgoAd")
            aNum(10).Value = lsTablas(iCli).Fila("DocRiesgoAd")
            '------------------------------------------------------------------------------------------------

            '---- Factura electronica -----------------------------------------------------------------------
            Select Case lsTablas(iCli).Fila("Persona").ToString
                Case "J" 'Persona Juridica
                    aOpt(0).Checked = True

                Case "F" 'Persona Fisica
                    aOpt(1).Checked = True
            End Select
            aCbo(0).SelectedIndex = vValorTR.FindStringExact(lsTablas(iCli).Fila("TipoResidencia").ToString.Trim)
            '-----------------------------------------------------------------------------------------------

            aChk(0).Checked = fnLeerCheck(lsTablas(iCli).Fila("NoVender").ToString)
            aChk(1).Checked = fnLeerCheck(lsTablas(iCli).Fila("ConsultarVender").ToString)
            aBtn(0).Tag = lsTablas(iCli).Fila("Notas").ToString.Trim
            aBtn(1).Tag = lsTablas(iCli).Fila("Avisos").ToString.Trim

            '---- Notas ---------------------------------------------------
            aBtn(0).Enabled = True
            If aBtn(0).Tag <> "" Then
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            aBtn(0).Refresh()
            '--------------------------------------------------------------

            '---- Avisos --------------------------------------------------
            aBtn(1).Enabled = True
            If aBtn(1).Tag <> "" Then
                aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
            Else
                aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            End If
            aBtn(1).Refresh()
            '--------------------------------------------------------------

            sbLeerBaremosPago() 'Baremos de Pago
            sbLeerDirecciones() 'Direcciones
            SbLeerOtrasDirecciones() ' Otras Direcciones
            If aChk(10).Checked = True Then sbLeerReferenciasCliente() 'Referencias Cliente
            sbLeerContactos() 'Contactos
            sbLeerOfertas() 'ofertas cliente

            '---- leer facturas/albaranes ------
            aOpt(6).Checked = True 'año en curso
            sbLeerFacturas()
            '-----------------------------------

            '---- leer pedidos ------
            aOpt(8).Checked = True 'año en curso
            sbLeerPedidos()
            '-----------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerBaremosPago()
        Dim vLineaGrid As Integer = 0
        fnAbreTablaAux(iAux1, IBPa, Me.Name) 'Auxiliar para leer el Nombre de Forma de Pago (porque ya hay un DataReader abierto: vSQL)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "' ORDER BY HastaImporte")

        ReDim Gridarray(0 To GridBP.Cols - 1)
        CGridBP.RefrescarScroll = False
        CGridBP.Borra_Grid()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCIm) = vSQL("HastaImporte")
                    Gridarray(vCFP) = vSQL("FormaPago") & "-" & lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "Codigo='" & vSQL("FormaPago") & "'")
                    Gridarray(vCIdBP) = vSQL("Id")

                    CGridBP.CargaLineas(Gridarray, vLineaGrid)
                Loop

                vSQL.Close()
                vSQL = Nothing

            End If

            CGridBP.RefrescarScroll = True

            GridBP.Row = CGridBP.NumLineasCargadas + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbLeerDirecciones()
        Dim vLineaGrid As Integer = 0
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iDir).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iDir).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and (Tipo='F' or Tipo='R' or tipo='A' or tipo='D') ORDER BY Tipo")


        For I As Integer = 7 To 11 : aAlf(I).Text = "" : Next I
        For I As Integer = 12 To 16 : aAlf(I).Text = "" : Next I
        For I As Integer = 17 To 21 : aAlf(I).Text = "" : Next I
        For I As Integer = 47 To 51 : aAlf(I).Text = "" : Next I


        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    Select Case vSQL("Tipo")
                        Case "A" 'Albaranes
                            aAlf(7).Text = vSQL("RazonSocial")
                            aAlf(8).Text = vSQL("Direccion")
                            aAlf(9).Text = vSQL("Poblacion")
                            aAlf(10).Text = vSQL("CP")
                            aAlf(11).Text = vSQL("Provincia")

                        Case "F" 'Facturas
                            aAlf(12).Text = vSQL("RazonSocial")
                            aAlf(13).Text = vSQL("Direccion")
                            aAlf(14).Text = vSQL("Poblacion")
                            aAlf(15).Text = vSQL("CP")
                            aAlf(16).Text = vSQL("Provincia")

                        Case "R" 'Recibos
                            aAlf(17).Text = vSQL("RazonSocial")
                            aAlf(18).Text = vSQL("Direccion")
                            aAlf(19).Text = vSQL("Poblacion")
                            aAlf(20).Text = vSQL("CP")
                            aAlf(21).Text = vSQL("Provincia")

                        Case "D" 'Departamentos
                            aAlf(47).Text = vSQL("RazonSocial")
                            aAlf(48).Text = vSQL("Direccion")
                            aAlf(49).Text = vSQL("Poblacion")
                            aAlf(50).Text = vSQL("CP")
                            aAlf(51).Text = vSQL("Provincia")

                    End Select
                Loop

                vSQL.Close()
                vSQL = Nothing

            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbLeerOfertas()
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, iCOfe, Me.Name) 'Auxiliar para leer el Nombre de Forma de Pago (porque ya hay un DataReader abierto: vSQL)        

        Dim vCadenaSQLParciales As String = "isnull((select count(id) from " & lsTablas(iDOfe).Tabla_Parseada & " where aceptado<>1 and referencia<>'.' and serie=cb.serie and numero=cb.numero and sufijo=cb.sufijo group by serie,numero,sufijo),0) as Parciales"
        Dim vCadenaSQLAceptadas As String = "isnull((select count(id) from " & lsTablas(iDOfe).Tabla_Parseada & " where aceptado=1 and referencia<>'.' and serie=cb.serie and numero=cb.numero and sufijo=cb.sufijo group by serie,numero,sufijo),0) as Aceptadas"
        Dim vCadenaSQL As String = "select id,fecha,serie,numero,sufijo,(Serie + '/' + numero + '-' + sufijo) as NOferta, TotalNeto,Portes,Imp_Dto, Situacion, Observaciones," & vCadenaSQLParciales & "," & vCadenaSQLAceptadas & ", situacion FROM " & lsTablas(iCOfe).Tabla_Parseada & " Cb WHERE Cliente='" & aAlf(0).Text & "' AND Fecha>=" & vConfig.FechaIniEjercicio - 20000 & " AND Fecha<=" & vConfig.FechaFinEjercicio & " ORDER BY Fecha DESC"

        CGridOf.Borra_Grid()
        GridOf.EndUpdate()
        GridOf.Rows = 100000
        GridOf.BeginUpdate()

        Try

            lsTablas(iAux1).Lector_Cargar(vCadenaSQL)

            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridOf(vLineaGrid, vCFecOf) = IIf(lsTablas(iAux1).Lector("fecha") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer))
                    GridOf(vLineaGrid, vCNumOf) = lsTablas(iAux1).Lector("NOferta")
                    GridOf(vLineaGrid, vCImpOf) = lsTablas(iAux1).Lector("TotalNeto") + lsTablas(iAux1).Lector("Portes") - lsTablas(iAux1).Lector("Imp_Dto")

                    Select Case lsTablas(iAux1).Lector("Situacion")
                        Case "A" 'ACEPTADA      
                            If lsTablas(iAux1).Lector("Parciales") <> 0 Then
                                GridOf.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSitOf) = ImageListOf.Images(3)
                            Else
                                GridOf.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSitOf) = ImageListOf.Images(0)
                            End If

                        Case "P" 'PENDIENTE                                                        
                            GridOf.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSitOf) = ImageListOf.Images(1)

                        Case "R" 'RECHAZADA                            
                            GridOf.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCSitOf) = ImageListOf.Images(2)
                    End Select

                    GridOf.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCSitOf) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

                    GridOf(vLineaGrid, vCObsOf) = lsTablas(iAux1).Lector("Observaciones")
                    GridOf(vLineaGrid, vCIdOf) = lsTablas(iAux1).Lector("Id")
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vCadenaSQL=" & vCadenaSQL & "]")
        End Try

        GridOf.EndUpdate()
        GridOf.Rows = vLineaGrid + 1

        lsTablas(iAux1).Lector_Cerrar()

        fnCierraTablaAux(lsTablas(iAux1))

    End Sub

    Private Sub sbLeerFacturas()

        Dim vLineaGrid As Integer = 0
        Dim vCadenaSQL As String = ""
        Dim vAño As String = vAnoCurso
        Dim vTablaVentas As String = lsTablas(Icab).Tabla
        Dim vFiltroCli As String = "Cliente='" & aAlf(0).Text & "'"
        Dim vFiltroTipoDoc As String = ""

        '---- componer filtro tipo documento ------
        If aChk(11).Checked = True Then 'albaranes
            vFiltroTipoDoc = "TipoDoc='A' or TipoDoc='B' or TipoDoc='C'"
        End If

        If aChk(12).Checked = True Then 'facturas
            If vFiltroTipoDoc <> "" Then vFiltroTipoDoc = vFiltroTipoDoc & " or "
            vFiltroTipoDoc = vFiltroTipoDoc & "TipoDoc='D' or TipoDoc='E' or TipoDoc='F' or Factura='F' or Factura='A'"
            vFiltroCli = vFiltroCli & " OR (select facturarA from " & lsTablas(iCli).Tabla_Parseada & " where codigo=c.cliente)='" & aAlf(0).Text & "'"
        End If

        vFiltroCli = "(" & vFiltroCli & ")"

        If vFiltroTipoDoc <> "" Then vFiltroCli = vFiltroCli & " And (" & vFiltroTipoDoc & ")"
        '------------------------------------------

        CGridFA.Borra_Grid()
        GridFA.EndUpdate()
        GridFA.Rows = 100000
        GridFA.BeginUpdate()

        Try
            fnAbreTablaAux(iAux1, Icab, Me.Name) 'Auxiliar para leer el Nombre de Forma de Pago (porque ya hay un DataReader abierto: vSQL)

            Do Until fnExisteTabla(vTablaVentas) = False

                Try
                    vCadenaSQL = "Select id,fecha,tipoDoc,serie,numero,liquido,Factura,SerieFac,NFactura FROM [" & vTablaVentas & "] c WHERE " & vFiltroCli & " ORDER BY Fecha DESC,tipodoc,serie,numero desc"
                    lsTablas(iAux1).Lector_Cargar(vCadenaSQL)

                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            vLineaGrid = vLineaGrid + 1
                            GridFA(vLineaGrid, vCFecFA) = IIf(lsTablas(iAux1).Lector("fecha") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer))
                            GridFA(vLineaGrid, vCNumFA) = lsTablas(iAux1).Lector("TipoDoc") & "-" & lsTablas(iAux1).Lector("serie") & "/" & lsTablas(iAux1).Lector("numero")
                            GridFA(vLineaGrid, vCImpFA) = lsTablas(iAux1).Lector("liquido")

                            If lsTablas(iAux1).Lector("NFactura") = 0 Then
                                GridFA(vLineaGrid, vCNFacFA) = ""
                            Else
                                GridFA(vLineaGrid, vCNFacFA) = lsTablas(iAux1).Lector("Factura") & "-" & lsTablas(iAux1).Lector("serieFac") & "/" & lsTablas(iAux1).Lector("NFactura").ToString.PadLeft(6, "0")
                            End If

                            GridFA(vLineaGrid, vCAnoTabFA) = vAño
                            GridFA(vLineaGrid, vCSerieFA) = lsTablas(iAux1).Lector("serie")
                            GridFA(vLineaGrid, vCTipoFA) = lsTablas(iAux1).Lector("tipodoc")
                            GridFA(vLineaGrid, vCIdFA) = lsTablas(iAux1).Lector("id")
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString, "[vCadenaSQL=" & vCadenaSQL & "]")
                End Try

                lsTablas(iAux1).Lector_Cerrar()

                If aOpt(6).Checked = True Then Exit Do 'solo año en curso

                '---- leer años anteriores -------------------
                vAño = vAño - 1
                vTablaVentas = fnQuitarEmpresaAñoTabla(vTablaVentas)
                vTablaVentas = fnComponerNombreTabla(vTablaVentas, vAño)
                '-------------------------------------------
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridFA.EndUpdate()
        GridFA.Rows = vLineaGrid + 1

        fnCierraTablaAux(lsTablas(iAux1))

    End Sub

    Private Sub sbLeerPedidos()

        Dim vLineaGrid As Integer = 0
        Dim vCadenaSQL As String = ""
        Dim vSQLFechaPed As String = ""
        Dim vAño As String = vAnoCurso
        Dim vTablaDetalle As String = lsTablas(iDPCli).Tabla
        Dim vTablaCabecera As String = lsTablas(iCPCli).Tabla 'para leer la fecha del pedido
        Dim vFiltro As String = "Cliente='" & aAlf(0).Text & "' and referencia<>'.' and referencia<>'NR'"

        CGridPed.Borra_Grid()
        GridPed.EndUpdate()
        GridPed.Rows = 100000
        GridPed.BeginUpdate()

        Try
            fnAbreTablaAux(iAux1, iDPCli, Me.Name)

            Do Until fnExisteTabla(vTablaDetalle) = False

                Try
                    vSQLFechaPed = "isnull((select Fecha from [" & vTablaCabecera & "] where serie=d.serie and numero=d.numero and año=d.año),0) as FechaPedido"
                    vCadenaSQL = "select id,año,serie,numero,linea,situacion,referencia,descripcion,unidades," & vSQLFechaPed & "  FROM [" & vTablaDetalle & "] d WHERE " & vFiltro & " ORDER BY FechaPedido DESC,año,serie,numero desc"
                    lsTablas(iAux1).Lector_Cargar(vCadenaSQL)

                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            vLineaGrid = vLineaGrid + 1
                            GridPed(vLineaGrid, vCFecPed) = IIf(lsTablas(iAux1).Lector("fechaPedido") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fechaPedido"), SentidoFecha.F_Leer))
                            GridPed(vLineaGrid, vCNumPed) = lsTablas(iAux1).Lector("año") & "-" & lsTablas(iAux1).Lector("serie") & "-" & lsTablas(iAux1).Lector("numero")
                            GridPed(vLineaGrid, vCRefPed) = lsTablas(iAux1).Lector("referencia")
                            GridPed(vLineaGrid, vCDesPed) = lsTablas(iAux1).Lector("descripcion")
                            GridPed(vLineaGrid, vCCanPed) = lsTablas(iAux1).Lector("unidades")
                            GridPed(vLineaGrid, vCAñoPed) = lsTablas(iAux1).Lector("año")
                            GridPed(vLineaGrid, vCSeriePed) = lsTablas(iAux1).Lector("serie")
                            GridPed(vLineaGrid, vCNPed) = lsTablas(iAux1).Lector("numero")
                            GridPed(vLineaGrid, vCLinPed) = lsTablas(iAux1).Lector("linea")
                            GridPed(vLineaGrid, vCAñoTabPed) = vAño
                            GridPed(vLineaGrid, vCIdPed) = lsTablas(iAux1).Lector("id")

                            '---- color estado ---------------------------
                            Select Case lsTablas(iAux1).Lector("situacion")
                                Case eEstadoPedidosClientes.Pendiente   'PENDIENTE
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloLight

                                Case eEstadoPedidosClientes.Fabricacion 'EN FABRICACION
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloNaranja

                                Case eEstadoPedidosClientes.Fabricando  'FABRICANDO
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloAmarillo

                                Case eEstadoPedidosClientes.Expedicion 'EN EXPEDICION
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloAzulClaro

                                Case eEstadoPedidosClientes.Preparado  'PREPARADA
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloAzul

                                Case eEstadoPedidosClientes.Servido  'SERVIDA
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloVerde

                                Case eEstadoPedidosClientes.Anulado  'ANULADA
                                    Rango = GridPed.GetCellRange(vLineaGrid, 0)
                                    Rango.Style = StyloRojo
                            End Select
                            '---------------------------------------------
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString, "[vCadenaSQL=" & vCadenaSQL & "]")
                End Try

                lsTablas(iAux1).Lector_Cerrar()

                If aOpt(8).Checked = True Then Exit Do 'solo año en curso

                '---- leer siguiente año -------------------
                vAño = vAño - 1

                vTablaDetalle = fnQuitarEmpresaAñoTabla(vTablaDetalle)
                vTablaDetalle = fnComponerNombreTabla(vTablaDetalle, vAño)
                vTablaCabecera = fnQuitarEmpresaAñoTabla(vTablaCabecera)
                vTablaCabecera = fnComponerNombreTabla(vTablaCabecera, vAño)
                '-------------------------------------------
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridPed.EndUpdate()
        GridPed.Rows = vLineaGrid + 1

        fnCierraTablaAux(lsTablas(iAux1))

    End Sub

    Private Sub sbLeerReferenciasCliente()
        Dim vLineaGrid As Integer = 0
        fnAbreTablaAux(iAux1, iRefCli, Me.Name) 'Auxiliar para leer la descripción de articulos (porque ya hay un DataReader abierto: vSQL)
        Dim vSQL As String = ("SELECT *, (select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=rfcli.Referencia) as Descri FROM " & lsTablas(iAux1).Tabla_Parseada & " Rfcli WHERE Cliente='" & aAlf(0).Text & "' ORDER BY Referencia")


        lsTablas(iAux1).Lector_Cargar(vSQL)


        ReDim Gridarray(0 To GridRC.Cols - 1)
        CGridRC.RefrescarScroll = False
        CGridRC.Borra_Grid()


        Try
            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Gridarray(vCRef) = lsTablas(iAux1).Lector("Referencia")
                Gridarray(vCDesRef) = lsTablas(iAux1).Lector("Descri") & ""
                Gridarray(vCRefCli) = lsTablas(iAux1).Lector("RefCliente")
                Gridarray(vCDesCli) = lsTablas(iAux1).Lector("DesCli")
                Gridarray(vCIdRC) = lsTablas(iAux1).Lector("Id")

                CGridRC.CargaLineas(Gridarray, vLineaGrid)
            Loop


            CGridRC.RefrescarScroll = True

            GridRC.Row = vLineaGrid + 1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iCli).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            For i As Integer = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            aChk(11).Checked = True 'filtro albaranes
            aChk(12).Checked = True 'filtro facturas

            ' Si es españa se desactiva lo del Facturar Iva del Pais
            aChk(15).Checked = False
            aChk(15).Enabled = False


            CGridBP.Borra_Grid()
            CGridDir.Borra_Grid()
            CGridRC.Borra_Grid()
            CGridC.Borra_Grid()
            CGridOf.Borra_Grid()

            aCbo(0).SelectedIndex = 0
            aCbo(1).SelectedValue = "ES"
            aCbo(2).SelectedValue = "ES"
            aCbo(3).SelectedIndex = 0
            aCbo(5).SelectedIndex = 0

            pnDesZona.Text = ""
            pnDesSector.Text = ""
            pnDesVendedor.Text = ""
            pnDesFacturarA.Text = ""
            pnDesTarifa.Text = ""
            pnDesFPago.Text = ""
            pnIBAN.Text = ""
            pnDesCompañia.Text = ""
            pnDesCompañiaAd.Text = ""
            pnDesBP.Texto = ""
            PnDesprecios.Text = ""
            aAlf(46).Text = "€" 'Texto moneda

            aOpt(0).Checked = True 'Persona Juridica (Factura electronica)
            aOpt(2).Checked = True 'Facturacion mensual

            aBtn(0).Enabled = False 'Notas
            aBtn(0).Tag = "" 'Notas            
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aBtn(1).Enabled = False 'Avisos
            aBtn(1).Tag = "" 'Avisos
            aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            vControlObligatorios = False 'se pone esto porque al hacer .SelectTab pierde el foco del control y sale mensaje de 'Obligatorio'
            tbDirecciones.SelectTab(0)
            tbOtrosDatos.SelectTab(0)
            vControlObligatorios = True  'se pone esto porque al hacer .SelectTab pierde el foco del control y sale mensaje de 'Obligatorio'

            aAlf(0).Text = fnProximoCodigo(lsTablas(iCli), "Codigo").ToString
            aAlf(0).SelectionStart_Texto = 0
            If aAlf(0).Text <> "99999" Then aAlf(0).SelectionLenght_Texto = aAlf(0).MaxLength

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iCli).MoveFrist()

            If lsTablas(iCli).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iCli).MoveFrist()
            Else
                lsTablas(iCli).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iCli).MoveNext()
            End If

            If lsTablas(iCli).Status <> 0 And lsTablas(iCli).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCli), , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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
            If lsTablas(iCli).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iCli).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iCli).MoveLast()

            If lsTablas(iCli).Status <> 0 And lsTablas(iCli).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iCli), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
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

    Private Sub sbInicializarColoresEstado()

        StyloLight = GridPed.Styles.Add("White")
        StyloGris = GridPed.Styles.Add("Gris")
        StyloVerde = GridPed.Styles.Add("Verde")
        StyloRojo = GridPed.Styles.Add("Rojo")
        StyloAmarillo = GridPed.Styles.Add("Amarillo")
        StyloAzul = GridPed.Styles.Add("Azul")
        StyloNaranja = GridPed.Styles.Add("Naranja")
        StyloAzulClaro = GridPed.Styles.Add("AzulClaro")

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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peF3.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Cli_LisConfigF3, False)
        peF3.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 2, False)
        peF5.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vMenusAccesosLOPD.Cli_BusquedaSelecF5, False)
        peF5.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 3, False)
        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

    Private Sub sbCrearPDFs()
        Dim vSQL As String = "select codigo from " & lsTablas(iCli).Tabla_Parseada & " order by codigo"
        Dim vCod As Integer = 0

        fnAbreTablaAux(iAux3, iCli, Name)

        Try
            lsTablas(iAux3).Lector_Cargar(vSQL)
            Do Until lsTablas(iAux3).Lector.Read = False
                sbMostrarMensaje(eTipoMensaje.Info, True, "Procesando clientes..." & lsTablas(iAux3).Lector("codigo"))

                ' -- Archivo Documental. ------------------------
                ' Se genera Pdf de la Ficha y se graba en el archivo documental
                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then
                    vArchDocu.CrearPDF(lsTablas(iAux3).Lector("codigo"), vArchDocu.eTipoCarpeta.Clientes)
                    vArchDocu.GrabarArchivoDocumental(lsTablas(iAux3).Lector("codigo") & ".pdf", vArchDocu.eTipoCarpeta.Clientes)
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
