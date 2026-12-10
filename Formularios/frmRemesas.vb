Imports System.IO
Imports System.Xml
Public Class frmRemesas

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim vRazonEmpre As String = vRazEmpre

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim sMsg As String
    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNum As Short = 0 'Col. Numero Recibo
    Dim vCCli As Short = 1 'Col. Cliente
    Dim vCFPa As Short = 2 'Col. Forma pago
    Dim vCImp As Short = 3 'Col. Importe
    Dim vCFVto As Short = 4 'Col. Fecha Vencimiento
    Dim vCBan As Short = 5 'Col. Banco
    Dim vCFRem As Short = 6 'Col. Fecha Remesa
    Dim vCReme As Short = 7 'Col. Remesar
    Dim vCAnio As Short = 8 'Col. Año Recibo
    Dim vCLetraSerire As Short = 9 'Col Letra Serie
    Dim vCId As Short = 10 'Col Id
    '================================================

    Private Enum eOperacion
        Grabar = 0
        Borrar = 1
    End Enum

    Dim iLineaGrid As Integer
    Dim dTotalRemesa As Double

    Dim dImporteRemesado As Double
    Dim dImporteARemesar As Double

    ' Variable para la grabacion y lectura de fichero XML
    Dim vFicheroXML As FileStream
    Dim XMLWriter As XmlTextWriter

    Dim TotalRemesa As Double
    Dim ImporteRemesa As String

    Dim vTotRec As Integer 'nº total de recibos
    Dim vTotImporte As Double   'importe remesado
    Dim vImporteTXT As String 'Importe en formato texto (para cambiar , por .

    Dim vErroresFichero As New Collection

    Dim sFechaVen As String

    Dim sTotalRecibosPorVto As String, sImporteRecibosPorVto As String
    ' --------------------------

    Structure eBanco
        Dim Cuenta As String
        Dim Poblacion As String
        Dim Entidad As String
        Dim Oficina As String
        Dim DC As String
        Dim Sufijo As String
        Dim Iban As String
        Dim Bic As String
    End Structure
    Dim vBanco As eBanco

    Structure eCliente
        Dim Codigo As String
        Dim RazonSocial As String
        Dim Direccion As String
        Dim Poblacion As String
        Dim Postal As String
        Dim Pais As String
        Dim Cuenta As String
        Dim Entidad As String
        Dim Oficina As String
        Dim Dc As String
        Dim Iban As String
        Dim Bic As String
    End Structure
    Dim vCliente As eCliente

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Banco
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)

                Case 1 'nº remesa
                    Dim vFRe As String = aFec(2).Text
                    sbPoneBlancos(False)
                    aFec(2).Text = vFRe
                    aAlf(vIndice).Text = fnProximoNRemesa()

                Case 2 ' Banco. Busqueda Remesas
                    aAlf(vIndice).Text = ""
                    lstRemesas.Items.Clear()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub frmRemesas_aAlf_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown


        vIndice = aAlf.Index(sender)

        If vIndice <> 2 Then Exit Sub

        Try

            Select Case e.KeyCode
                Case 13
                    sbLeer_Remesas()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Banco
                    vIdxTablaBusca = IBan

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aFec(2).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 2 'desde banco
                    vIdxTablaBusca = IBan

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = Trim(vTraspasa)
                        vTraspasa = ""
                        sbLeer_Remesas()
                        lstRemesas.Focus()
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

        Select Case vIndice
            Case 0 'Banco
                'If aAlf(vIndice).FocoSiguiente <> afec(0).hWnd Then Exit Sub

                If fnLeer_Banco() = False Then
                    aAlf(vIndice).Text = ""
                    pnDesBanco.Text = ""
                    aAlf(vIndice).Focus()
                    Exit Sub
                End If

            Case 1 'Remesa
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub

                If aAlf(vIndice).Text.Trim = "" Then aAlf(vIndice).Text = "0"

        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'SALIR                                
                    Close()
                    Exit Select



                Case 1 ' Remesa Nueva
                    aAlf(0).Focus()



                Case 2 ' Buscar Remesa
                    If aAlf(0).Text.Trim <> "" Then Exit Sub
                    pnBuscaRemesa.Left = oBar.Left + oBar.Botones(2).Left : pnBuscaRemesa.Top = oBar.Top + oBar.Height
                    aAlf(2).Focus() : Exit Sub



                Case 3 ' Marcar todos
                    dImporteRemesado = 0

                    For i = 1 To Grid.Rows - 1
                        If CGrid.Text(i, vCNum).ToString.Trim = "" Then Exit For
                        CGrid.Text(i, vCReme) = "1"

                        If fnLeft(CGrid.Text(Grid.Row, vCNum), 1) = "F" Then
                            dImporteRemesado = dImporteRemesado + CGrid.Value(i, vCImp)
                        Else 'abonos
                            dImporteRemesado = dImporteRemesado - CGrid.Value(i, vCImp)
                        End If

                        CGrid.Text(i, vCBan) = aAlf(0).Text
                        CGrid.Text(i, vCFRem) = aFec(3).Text

                        sbActualizar_Recibo(CGrid.Text(i, vCBan), CGrid.Text(i, vCFRem), aAlf(1).Text, CGrid.Text(i, vCId))

                        If vConfig.GrabarCobros_Remesas = True Then
                            Try
                                sbActualizar_CobrosDebitos(eOperacion.Grabar, i)
                            Catch ex As Exception
                                sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
                            End Try
                        End If
                    Next i

                    pnImpRemesado.Text = Format(dImporteRemesado, "#.##0,00")



                Case 4 ' Desmarcar Todos
                    For i = 1 To Grid.Rows - 1
                        If CGrid.Text(i, vCNum).ToString.Trim = "" Then Exit For
                        CGrid.Text(i, vCReme) = "0"

                        CGrid.Text(i, vCBan) = ""
                        CGrid.Text(i, vCFRem) = ""

                        sbActualizar_Recibo("", "", "", CGrid.Text(i, vCId))

                        If vConfig.GrabarCobros_Remesas = True Then
                            Try
                                sbActualizar_CobrosDebitos(eOperacion.Borrar, i)
                            Catch ex As Exception
                                sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
                            End Try
                        End If

                        sbGrabarAccionUsuario(Name, "Recibo quitado de remesa.", vCodOper, "[Banco=" & aAlf(0).Text & "][NRemesa=" & aAlf(1).Text & "][Fecha Remesa=" & aFec(2).Text & "][Fecha Cargo=" & aFec(3).Text & "][NumRecibo=" & CGrid.Text(i, vCNum) & "][Cliente=" & CGrid.Text(i, vCCli) & "]")
                    Next i

                    pnImpRemesado.Text = ""



                Case 5 ' Imprimir Remesa
                    If aAlf(0).Text.Trim = "" Then Application.DoEvents() : aAlf(0).Focus() : Exit Sub
                    If Not fnHayRecibos() Then Grid.Focus() : Exit Sub

                    sbImprimir_Remesa()



                Case 6 ' Grabar en Disco
                    If aAlf(0).Text.Trim = "" Then Application.DoEvents() : aAlf(0).Focus() : Exit Sub
                    If Not fnHayRecibos() Then Grid.Focus() : Exit Sub

                    AbreForm(frmModelosRemesa, True)
                    frmModelosRemesa = Nothing

                    sbGraba_RemesaDisco()

                    Grid.Focus() : Exit Sub

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones Btn"
    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Select Case vIndice
            Case 0 'Seleccionar
                sbSeleccionar_Remesa


            Case 1 'Salir
                lstRemesas.Items.Clear()
                pnBuscaRemesa.Left = -1000000
                aAlf(0).Focus()

        End Select
    End Sub

#End Region

#Region "Foco"
    Private Sub FocoG_GotFocus(sender As Object, e As EventArgs) Handles FocoG.GotFocus

        '========================================================
        'DATOS OBLIGATORIOS
        '========================================================
        If aAlf(0).Text.Trim = "" Then
            aAlf(0).Focus()
            MsgBox("Seleccionar 'Banco'.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If aAlf(1).Text.Trim = "" Then
            aAlf(1).Focus()
            MsgBox("Introducir 'Nº Remesa'.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar) = 0 Then
            aFec(2).Focus()
            MsgBox("Introducir 'Fecha Remesa'.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        '========================================================

        sbLeer_Recibos()

        If iLineaGrid = 1 Then
            sMsg = "¡¡ ATENCION !!" & Chr(10) & "No hay Giros entre las fechas seleccionadas."
            MsgBox(sMsg, MsgBoxStyle.Information, "Control Remesas")
            iLineaGrid = 0
            Application.DoEvents()

            aAlf(0).Focus() : Exit Sub
        End If


    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            Me.Tag = "CERRAR"

            sbCerrarTablas(Me)
            CGrid = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            '-----------------------------------------------------------            

            sbInicializacionListado(LP)

            If fnAbrirTablas() = False Then vSalir = True

            FocoG.Left = FocoG.Width * -1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid()

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Dim sNumRemesa As String = ""
        If Grid.Rows <= 1 Then Exit Sub
        If CGrid.Text(Grid.Row, vCNum).ToString = "" Then Exit Sub

        Select Case Grid.Col
            Case vCReme
                If CGrid.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "1"

                    CGrid.Text(Grid.Row, vCBan) = aAlf(0).Text
                    CGrid.Text(Grid.Row, vCFRem) = aFec(3).Text
                    sNumRemesa = aAlf(1).Text

                    dImporteRemesado = SDbl(pnImpRemesado.Text)

                    '---- D2-219 ------------------
                    'If fnLeft(CGrid.Text(Grid.Row, vCNum), 1) = "F" Then
                    '    dImporteRemesado = dImporteRemesado + CGrid.Value(Grid.Row, vCImp)
                    'Else
                    '    dImporteRemesado = dImporteRemesado - CGrid.Value(Grid.Row, vCImp)
                    'End If

                    dImporteRemesado = dImporteRemesado + CGrid.Value(Grid.Row, vCImp)
                    '-------------------------------

                    If vConfig.GrabarCobros_Remesas = True Then
                        Try
                            sbActualizar_CobrosDebitos(eOperacion.Grabar, Grid.Row)
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, ex.ToString)
                        End Try
                    End If
                Else
                    CGrid.Text(Grid.Row, Grid.Col) = "0"

                    CGrid.Text(Grid.Row, vCBan) = ""
                    CGrid.Text(Grid.Row, vCFRem) = ""
                    sNumRemesa = ""

                    dImporteRemesado = SDbl(pnImpRemesado.Text)

                    '---- D2-219 --------------
                    'If fnLeft(CGrid.Text(Grid.Row, vCNum), 1) = "F" Then
                    '    dImporteRemesado = dImporteRemesado - CGrid.Value(Grid.Row, vCImp)
                    'Else
                    '    dImporteRemesado = dImporteRemesado + CGrid.Value(Grid.Row, vCImp)
                    'End If

                    dImporteRemesado = dImporteRemesado - CGrid.Value(Grid.Row, vCImp)
                    '---------------------------

                    If vConfig.GrabarCobros_Remesas = True Then
                        Try
                            sbActualizar_CobrosDebitos(eOperacion.Borrar, Grid.Row)
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, ex.ToString)
                        End Try
                    End If
                End If
        End Select

        If dImporteRemesado <> 0 Then
            pnImpRemesado.Text = Format(dImporteRemesado, "#,##0.00")
        Else
            pnImpRemesado.Text = ""
        End If

        sbActualizar_Recibo(CGrid.Text(Grid.Row, vCBan), CGrid.Text(Grid.Row, vCFRem), sNumRemesa, CGrid.Text(Grid.Row, vCId))

    End Sub

#End Region

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado

        Grid.Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(6, 5) = True Then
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



#Region "lstRemesas"
    Private Sub lstRemesas_DoubleClick(sender As Object, e As EventArgs) Handles lstRemesas.DoubleClick
        sbSeleccionar_Remesa
    End Sub

    Private Sub lstRemesas_KeyDown(sender As Object, e As KeyEventArgs) Handles lstRemesas.KeyDown
        If e.KeyCode = 13 Then sbSeleccionar_Remesa
    End Sub
#End Region



#Region "pnErrores"
    Private Sub pnErrores_Boton_OnClick(sender As Object, e As EventArgs) Handles pnErrores.Boton_OnClick
        lstErrores.Items.Clear()
        pnErrores.Left = -1000000
    End Sub
#End Region



#Region "Funciones"
    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnHayRecibos() As Boolean
        Dim bHayRecibosSel As Boolean

        bHayRecibosSel = False
        fnHayRecibos = False

        If iLineaGrid = 1 Then Exit Function

        For i = 1 To Grid.Rows - 1
            If CGrid.Text(i, vCNum).ToString.Trim = "" Then Exit For

            If CGrid.Text(i, vCReme) = "1" Then
                bHayRecibosSel = True
                Exit For
            End If
        Next

        If bHayRecibosSel Then fnHayRecibos = True


    End Function

    Private Function fnLeer_Banco() As Boolean

        Dim vSQL As String

        fnLeer_Banco = False

        Try
            vSQL = "SELECT * FROM " & lsTablas(IBan).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "'"

            lsTablas(IBan).Lector_Cargar(vSQL)

            pnDesBanco.Text = "Banco no Existe"

            With vBanco
                .Cuenta = "" : .Poblacion = ""
                .Entidad = "" : .Oficina = "" : .DC = "" : .Sufijo = ""
                .Iban = ""
                .Bic = ""
            End With

            Do Until lsTablas(IBan).Lector.Read = False
                pnDesBanco.Text = lsTablas(IBan).Lector("Nombre")


                With vBanco
                    .Cuenta = lsTablas(IBan).Lector("NCuenta")
                    .Poblacion = lsTablas(IBan).Lector("Poblacion")
                    .Entidad = lsTablas(IBan).Lector("Entidad")
                    .Oficina = lsTablas(IBan).Lector("Oficina")
                    .DC = lsTablas(IBan).Lector("DC")
                    .Sufijo = lsTablas(IBan).Lector("Sufijo")
                    .Iban = lsTablas(IBan).Lector("Iban") & .Entidad & .Oficina & .DC & .Cuenta
                    .Bic = lsTablas(IBan).Lector("Bic")
                End With

                fnLeer_Banco = True
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(IBan).Lector.Close()

    End Function

    Private Function fnVerificaDC_Remesa(Entidad As String, Oficina As String, Dc As String, NCuenta As String, Optional Pais As String = "ES") As Boolean
        Dim vAux As String
        Dim vSuma As Long
        Dim vResto, vDC1, vDC2 As Integer
        Dim vNCuenta As String

        fnVerificaDC_Remesa = False

        If Pais = "ES" Then
            '---- COMPROBAR SI HAY DATOS EN TODOS LOS PARAMETROS PARA VERIFICAR ----
            If Len(Entidad) = 0 Or Len(Oficina) = 0 Or Len(Dc) = 0 Or Len(NCuenta) = 0 Then
                Exit Function
            End If
            '-----------------------------------------------------------------------

            '---- COMPROBAR QUE LOS DATOS SON NUMERICOS ----
            If IsNumeric(Entidad) = False Or IsNumeric(Oficina) = False Or IsNumeric(Dc) = False Or IsNumeric(NCuenta) = False Then
                Exit Function
            End If
            '-----------------------------------------------

            '---PRIMER DIGITO DE CONTROL
            vAux = fnRight("0000" & Entidad, 4) & fnRight("0000" & Oficina, 4)

            vSuma = 0
            vSuma = (Mid(vAux, 8, 1) * 6) + vSuma
            vSuma = (Mid(vAux, 7, 1) * 3) + vSuma
            vSuma = (Mid(vAux, 6, 1) * 7) + vSuma
            vSuma = (Mid(vAux, 5, 1) * 9) + vSuma
            vSuma = (Mid(vAux, 4, 1) * 10) + vSuma
            vSuma = (Mid(vAux, 3, 1) * 5) + vSuma
            vSuma = (Mid(vAux, 2, 1) * 8) + vSuma
            vSuma = (Mid(vAux, 1, 1) * 4) + vSuma

            vResto = vSuma Mod 11

            vDC1 = 11 - vResto

            '--- Controlar las excepciones ---
            If vDC1 = 10 Then
                vDC1 = 1
            End If

            If vDC1 = 11 Then
                vDC1 = 0
            End If
            '---
            '---

            '---SEGUNDO DIGITO DE CONTROL
            vNCuenta = fnRight("0000000000" & NCuenta, 10)

            vSuma = 0
            vSuma = (Mid(vNCuenta, 10, 1) * 6) + vSuma
            vSuma = (Mid(vNCuenta, 9, 1) * 3) + vSuma
            vSuma = (Mid(vNCuenta, 8, 1) * 7) + vSuma
            vSuma = (Mid(vNCuenta, 7, 1) * 9) + vSuma
            vSuma = (Mid(vNCuenta, 6, 1) * 10) + vSuma
            vSuma = (Mid(vNCuenta, 5, 1) * 5) + vSuma
            vSuma = (Mid(vNCuenta, 4, 1) * 8) + vSuma
            vSuma = (Mid(vNCuenta, 3, 1) * 4) + vSuma
            vSuma = (Mid(vNCuenta, 2, 1) * 2) + vSuma
            vSuma = (Mid(vNCuenta, 1, 1) * 1) + vSuma

            vResto = vSuma Mod 11

            vDC2 = 11 - vResto

            '--- Controlar las excepciones ---
            If vDC2 = 10 Then
                vDC2 = 1
            End If

            If vDC2 = 11 Then
                vDC2 = 0
            End If
            '---
            '---

            If Dc <> vDC1 & vDC2 Then
                Exit Function
            End If
        End If



        fnVerificaDC_Remesa = True

        Exit Function
    End Function

    Private Function fnProximoNRemesa() As Short

        fnProximoNRemesa = 1

        Dim vReg As DataRow
        Dim vSQL As String = "select isnull(max(num_remesa),0) as NRemesa from " & lsTablas(iGiros).Tabla_Parseada & " group by codigo_banco,fecha_remesa HAVING Codigo_banco='" & aAlf(0).Text & "' and Fecha_remesa='" & fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar) & "'"

        Try
            vReg = lsTablas(iGiros).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                fnProximoNRemesa = vReg("NRemesa") + 1
            Else
                '                sbERRORES(lsTablas(iGiros), Name, "[vSQL=" & vSQL & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbActualizar_CobrosDebitos(ByVal vOperacion As eOperacion, pLinea As Short)

        ' vOperacion=0 Grabar
        ' vOperacion=1 Borrar        
        Dim sTipoDoc As String = fnLeft(CGrid.Text(pLinea, vCNum), 1)
        Dim sSerie As String = Mid(CGrid.Text(pLinea, vCNum), 3, 3)
        Dim sLetraSerie As String = CGrid.Text(pLinea, vCLetraSerire)
        Dim sNFra As String = Mid(CGrid.Text(pLinea, vCNum), 6, 6)
        Dim vExtensionGiro As String = fnRight(CGrid.Text(pLinea, vCNum), 2)
        Dim sAnio As String = CGrid.Text(pLinea, vCAnio)
        Dim sCliente As String = fnLeft(CGrid.Text(pLinea, vCCli), 5)
        Dim vImpoF As Double = CGrid.Value(pLinea, vCImp)
        Dim iFechaCob As Integer = fnValidaFecha(aFec(3).Text, SentidoFecha.F_Grabar)
        Dim vImporteDebitos As Double = 0
        Dim vImporteCobrado As Double = 0
        Dim vImpoDife As Double = 0
        Dim vIdDebitos As Integer = 0
        Dim iFechaFra As Integer = 0
        Dim vTipo As String = "T" 'P=Parcial / T=Total
        Dim vLiquidar As Boolean = False
        Dim vRegDebitos As DataRow

        Try

            '---- D2-219 -----------
            '(los abonos se cargan en negativo en la grid. Se quita el negativo para grabar)
            If fnLeft(CGrid.Text(pLinea, vCNum) & " ", 1) = "A" Then
                vImpoF = CGrid.Value(pLinea, vCImp) * -1
            End If
            '-----------------------

            ' leo los debitos para saber el Importe
            vRegDebitos = lsTablas(Idebitos).LeerRegistro_GetRow(lsTablas(Idebitos).Tabla, "tipo_doc='" & sTipoDoc & "' and año='" & sAnio & "' and Serie='" & sSerie & "' and Numero_ftra='" & sNFra & "'")
            If IsNothing(vRegDebitos) = True Then Exit Sub
            vImporteDebitos = vRegDebitos("Importe_ftra")
            vImporteCobrado = vRegDebitos("Importe_Cobrado")
            vImpoDife = vRegDebitos("Importe_ftra") - vRegDebitos("Importe_Cobrado")
            vIdDebitos = vRegDebitos("Id")
            iFechaFra = vRegDebitos("Fecha_Ftra")

            Select Case vOperacion
                Case eOperacion.Grabar ' Grabar                    
                    '---- Grabar cobro ------------------------
                    If vImpoF < vImpoDife Then 'PARCIAL
                        vTipo = "P"
                        vLiquidar = False
                    Else 'TOTAL                        
                        vTipo = "T"
                        vLiquidar = True
                    End If

                    fnGraba_Cobros(vTipo, sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaCob, sCliente, vImpoF, vLiquidar, "T", "", "", vExtensionGiro, True)
                    '------------------------------------------

                    'Actualizo el Debito
                    sbGraba_Debitos(sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaFra, sCliente, vImporteDebitos, True, True, vImporteCobrado + vImpoF)

                Case eOperacion.Borrar
                    '---- Borro los Cobros ------------------------------------------------------
                    vSQL = "DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE Tipo_Ftra='" & sTipoDoc & "' and Serie='" & sSerie & "' and Numero_Factura='" & sNFra & "' and año='" & sAnio & "' And Extension_Giro='" & vExtensionGiro & "'"
                    If lsTablas(Icobros).Ejecuta_SQL_Conexion(vSQL) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & sTipoDoc & "][Serie=" & sSerie & "][Numero=" & sNFra & "][Año=" & sAnio & "]")
                    Else
                        sbERRORES(lsTablas(Icobros), Name, "[vSQL=" & vSQL & "]")
                    End If
                    '-----------------------------------------------------------------------------                    

                    '---- Comprubo si hay mas para ponerlos como cobro Parcial --------------------
                    vSQL = "UPDATE " & lsTablas(Icobros).Tabla_Parseada & " SET Tipo='P', Liquidar_Ftra='False' WHERE Año='" & sAnio & "' and Tipo_Ftra='" & sTipoDoc & "' and Serie='" & sSerie & "' and Numero_Factura='" & sNFra & "'"
                    If lsTablas(Icobros).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(Icobros), Name, "[Tabla=" & lsTablas(Icobros).Tabla_Parseada & "][Tipo Doc=" & sTipoDoc & "][Serie=" & sSerie & "][Numero=" & sNFra & "][Año=" & sAnio & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Sub
                    Else
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " actualizado.", vCodOper, "[Tabla=" & lsTablas(Icobros).Tabla_Parseada & "][Tipo Doc=" & sTipoDoc & "][Serie=" & sSerie & "][Numero=" & sNFra & "][Año=" & sAnio & "]")
                    End If
                    '--------------------------------------------------------------------------------

                    'Actualizo el Debito
                    sbGraba_Debitos(sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaFra, sCliente, vImporteDebitos, False, True, vImporteCobrado - vImpoF)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizar_Recibo(ByVal sBanco As String, ByVal sFechaReme As String, ByVal sNumReme As String, ByVal sId As String)

        Dim vCposActualizar As String = ""

        Try

            vCposActualizar = "Codigo_Banco='" & sBanco & "'"
            vCposActualizar = vCposActualizar & ",Fecha_Remesa=" & fnValidaFecha(sFechaReme, SentidoFecha.F_Grabar)
            vCposActualizar = vCposActualizar & ",Num_Remesa='" & sNumReme & "'"

            If lsTablas(iGiros).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iGiros).Tabla_Parseada & " SET " & vCposActualizar & " WHERE Id=" & sId) = False Then
                sbERRORES(lsTablas(iGiros), Name, "[CodigoBanco=" & sBanco & "][FechaRemesa=" & sFechaReme & "][NumeroRemesa=" & sNumReme & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                MsgBox("Error al actualizar Remesa." & vbCrLf & lsTablas(iGiros).ErrorDesc, MsgBoxStyle.Critical)
            Else
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iGiros).Tabla & " actualizado.", vCodOper, "[CodigoBanco=" & sBanco & "][FechaRemesa=" & sFechaReme & "][NumeroRemesa=" & sNumReme & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[CodigoBanco=" & sBanco & "][FechaRemesa=" & sFechaReme & "][NumeroRemesa=" & sNumReme & "]")
        End Try

    End Sub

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

            LP.MaximoNumeroColumnas = 6
            LP.Columnas(0) = 6


            LP.Col(0, 0).Cabecera = "Nº Efecto"
            LP.Col(1, 0).Cabecera = "Cliente"
            LP.Col(2, 0).Cabecera = "Poblacion"
            LP.Col(3, 0).Cabecera = "Iban"
            LP.Col(4, 0).Cabecera = "F.Vencimiento"
            LP.Col(5, 0).Cabecera = "Importe"
            '--------------------------------------------------



            '---- cargo los datos a imprimir -------------------
            LP.Col(0, 0).Caracteres = 9
            LP.Col(1, 0).Caracteres = 40
            LP.Col(2, 0).Caracteres = 20
            LP.Col(3, 0).Caracteres = 28
            LP.Col(4, 0).Caracteres = 8 : LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(5, 0).Caracteres = 8 : LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).Decimales = vDecimales.Venta
            '--------------------------------------------------



            '---- Establecer tipo de letra a cada columna de Detalle ----
            Dim vEstilo As New FontStyle

            For c As Integer = 0 To LP.Columnas(0) - 1
                LP.Col(c, 0).FuenteCabecera = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita

                vEstilo = FontStyle.Regular

                If LP.FuentePantalla.Bold Then vEstilo = vEstilo + FontStyle.Bold
                If LP.FuentePantalla.Italic Then vEstilo = vEstilo + FontStyle.Italic

                LP.Col(c, 0).Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, vEstilo)
            Next c
            '------------------------------------------------------------

            LP.Titulo = "RELACION DE EFECTOS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbCabeceraPresentador_SEPA()
        Try

            '---- Obtener el nº de recibos e importe total a remesar ----
            vTotRec = 0
            vTotImporte = 0

            For F = 1 To Grid.Rows - 1
                If CGrid.GridATexto(F, vCReme) = "1" Then
                    vTotRec = vTotRec + 1
                    vTotImporte = vTotImporte + CGrid.Value(F, vCImp)
                End If
            Next F
            vImporteTXT = Format(vTotImporte, "0.00")


            '------------------------------------------------------------


            XMLWriter.WriteStartElement("CstmrDrctDbtInitn") ' Abro <CstmrDrctDbtInitn> 'etiqueta fija de iniciación
            XMLWriter.WriteStartElement("GrpHdr") ' Abro <GrpHdr> 'Encabezado de grupo. Etiqueta fija.

            'XMLWriter.WriteElementString("MsgId", sAdeudoFinanciado & vCIFEmpre & "-" & Format(aFec(2).Text, "dd/mm/yy") & "-" & TimeOfDay.ToString("HH:mm"))     'Identificación de mensaje. Identificación interna
            'XMLWriter.WriteElementString("CreDtTm", Format(aFec(2).Text, "yyyy-mm-dd") & "T" & TimeOfDay.ToString("HH:mm: ss"))    'Fecha y hora de creación. Indicador de fecha y hora de generación del fichero
            XMLWriter.WriteElementString("MsgId", sAdeudoFinanciado & vCIFEmpre & "-" & Format(Convert.ToDateTime(aFec(2).Text), "dd/MM/yy") & "-" & TimeOfDay.ToString("HH:mm"))     'Identificación de mensaje. Identificación interna
            XMLWriter.WriteElementString("CreDtTm", Format(Convert.ToDateTime(aFec(2).Text), "yyyy-MM-dd") & "T" & TimeOfDay.ToString("HH:mm:ss"))    'Fecha y hora de creación. Indicador de fecha y hora de generación del fichero
            XMLWriter.WriteElementString("NbOfTxs", vTotRec)   'Nº total de transaciones (una por pago)
            XMLWriter.WriteElementString("CtrlSum", Replace(vImporteTXT, ",", "."))  'Suma de control. Importe total de todos los cobros

            XMLWriter.WriteStartElement("InitgPty") ' Abro <CstmrDrctDbtInitn> 'Parte generadora. Etiqueta fija.
            XMLWriter.WriteElementString("Nm", fnReemplazaCaracteres(vRazonEmpre))  'Nombre empresa que inicia el cobro
            XMLWriter.WriteStartElement("Id") ' Abro <Id> 'identificación fija
            XMLWriter.WriteStartElement("PrvtId") ' Abro <PrvtId> 'Persona fisica. Identificación fija.
            XMLWriter.WriteStartElement("Othr") ' Abro <Othr> '. Identificación fija.
            XMLWriter.WriteElementString("Id", fnCalculaIBAN(vCIFEmpre, "ES") & vBanco.Sufijo & vCIFEmpre) 'Identificacion Fiscal de la compañia según la tabla Addres Book Master.
            XMLWriter.WriteEndElement() 'Cierro <Othr>  ' Identificación fija.
            XMLWriter.WriteEndElement() 'Cierro <PrvtId>  'Persona fisica. Identificación fija.
            XMLWriter.WriteEndElement() 'Cierro <Id>   'identificación fija
            XMLWriter.WriteEndElement() 'Cierro <InitgPty>  'Parte generadora. Etiqueta fija.
            XMLWriter.WriteEndElement() 'Cierro <GrpHdr> 'Encabezado de grupo. Etiqueta fija.


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbCabeceraRegistros_SEPA()


        Dim vEsquema As String = ""

        Try


            If sCsb = "19-14" Then vEsquema = "CORE"
            If sCsb = "19-15" Then vEsquema = "COR1"
            If sCsb = "19-44" Then vEsquema = "B2B"


            sbTotalRecibosPorVto(sFechaVen)

            XMLWriter.WriteStartElement("PmtInf") ' Abro <PmtInf> Información de pago. Identificación fij

            If sFechaVen.Trim = "" Then
                XMLWriter.WriteElementString("PmtInfId", vCIFEmpre & "-" & Format(Convert.ToDateTime(aFec(3).Text), "dd/MM/yy") & "-" & TimeOfDay.ToString("HH:mm") & "-" & vBanco.Sufijo) 'Identificación de información de pago. Código interno generado por el sistema.
            Else
                XMLWriter.WriteElementString("PmtInfId", vCIFEmpre & "-" & Format(Convert.ToDateTime(sFechaVen), "dd/MM/yy") & "-" & TimeOfDay.ToString("HH:mm") & "-" & vBanco.Sufijo) 'Identificación de información de pago. Código interno generado por el sistema.
            End If


            XMLWriter.WriteElementString("PmtMtd", "DD") 'Metodo de pago. Codificación fija (DD).
            XMLWriter.WriteElementString("NbOfTxs", sTotalRecibosPorVto) 'Nº total de transaciones (una por pago)
            XMLWriter.WriteElementString("CtrlSum", Replace(sImporteRecibosPorVto, ",", ".")) 'Suma de control. Importe total de todos los cobros

            XMLWriter.WriteStartElement("PmtTpInf") ' Abro <PmtTpInf> 'Información de tipo de pago. Identificación fija.

            XMLWriter.WriteStartElement("SvcLvl") ' Abro <SvcLvl>  Nivel de servicio. Identificación fija.
            XMLWriter.WriteElementString("Cd", "SEPA") 'codificación fija (SEPA)
            XMLWriter.WriteEndElement() 'Cierro <SvcLvl> 

            XMLWriter.WriteStartElement("LclInstrm") ' Abro <LclInstrm> 'Instrumento local. Identificación fija.
            XMLWriter.WriteElementString("Cd", vEsquema)  'codificación fija (CORE)
            XMLWriter.WriteEndElement() 'Cierro <LclInstrm> 

            XMLWriter.WriteElementString("SeqTp", "RCUR")  'Tipo de secuencia. Valores válidos: FNAL, FRST, OOFF, RCUR.
            XMLWriter.WriteEndElement() 'Cierro <PmtTpInf> 

            If Trim(sFechaVen) = "" Then
                XMLWriter.WriteElementString("ReqdColltnDt", Format(Convert.ToDateTime(aFec(3).Text), "yyyy-MM-dd"))   'Fecha de cobro solicitada. Fecha de vencimiento del cobro.
            Else
                XMLWriter.WriteElementString("ReqdColltnDt", Format(Convert.ToDateTime(sFechaVen), "yyyy-MM-dd"))   'Fecha de cobro solicitada. Fecha de vencimiento del cobro.
            End If

            XMLWriter.WriteStartElement("Cdtr") 'Acreedor. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("Nm", fnReemplazaCaracteres(vRazonEmpre)) 'Nombre acreedor. El sistema adopta el destinatario de la compañia que cobra la factura.
            XMLWriter.WriteEndElement() 'Cierro <Cdtr> 

            XMLWriter.WriteStartElement("CdtrAcct")  'Abro <CdtrAcct> Cuenta del acreedor. Codificación fija.
            XMLWriter.WriteStartElement("Id")  'Abro <Id> 
            XMLWriter.WriteElementString("IBAN", vBanco.Iban) 'IBAN
            XMLWriter.WriteEndElement() 'Cierro <Id> 
            XMLWriter.WriteEndElement() 'Cierro <CdtrAcct> 

            XMLWriter.WriteStartElement("CdtrAgt")  'Abro <CdtrAgt> Agente de acreedor. Etiqueta de codificación fija.

            ' Nuevo si es 19.15 el bic del Presentador es obligatorio, asi que para todos.
            XMLWriter.WriteStartElement("FinInstnId")  'Abro <FinInstnId> Identificación de institución financiera. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("BIC", vBanco.Bic) 'IBAN
            XMLWriter.WriteEndElement() 'Cierro <FinInstnId>  'Identificación de institución financiera. Etiqueta de codificación fija.
            '******
            XMLWriter.WriteEndElement() 'Cierro <CdtrAgt> 

            XMLWriter.WriteStartElement("CdtrSchmeId") ' Abro <CdtrSchmeId> Identificación del esquema del acreedor. Etiqueta de codificación fija.
            XMLWriter.WriteStartElement("Id") 'Abro <Id> Identificación. Etiqueta de codificación fija.
            XMLWriter.WriteStartElement("PrvtId") ' Abro <PrvtId> Identificación. Etiqueta de codificación fija.
            XMLWriter.WriteStartElement("Othr") ' Abro <Othr> Otra Identificación. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("Id", fnCalculaIBAN(vCIFEmpre, "ES") & vBanco.Sufijo & vCIFEmpre)  'Identificar. Identificador del acreedor.
            XMLWriter.WriteStartElement("SchmeNm") ' Abro <SchmeNm> Nombre del esquema. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("Prtry", "SEPA")  'Identificar. Identificador del acreedor.
            XMLWriter.WriteEndElement() 'Cierro <SchmeNm> 
            XMLWriter.WriteEndElement() 'Cierro <Othr> 
            XMLWriter.WriteEndElement() 'Cierro <PrvtId> 
            XMLWriter.WriteEndElement() 'Cierro <Id> 
            XMLWriter.WriteEndElement() 'Cierro <CdtrSchmeId> 


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ForeColorColFija = Color.White
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaImpar = Color.White
            'sbInicializacionGrid(CGrid)


            Grid.Top = 0

            Dim vAltoRow As Double = 19
            'If Grid.Rows > 0 Then vAltoRow = Grid.get_RowHeight(0)

            Dim vEspacioGrid As Double = Me.Height - (oBar.Height + pnSuperior.Height + pnInferior.Height + Me.BorderFormSize.Height)

            Dim vNLineas As Integer = Int(vEspacioGrid / vAltoRow) - 1
            CGrid.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0       1        2          3         4       5       6       7
            CGrid.Titulos = "Nº Efecto|Cliente|Forma de Pago|Importe|Fecha Vto.|Banco|F.Remesa|Remesar|Año Recibo|Letra Serie"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7
            CGrid.NumCar = "014040020010010008010001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5 6 7
            CGrid.Decimales = "0000000200000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234567
            CGrid.Alinear = "20012022"
            CGrid.AlinearCab = "20022222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234567
            CGrid.TipoCampo = "AAANFAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 11
            CGrid.ColInvisible = 3

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCReme, ImageList1)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18

            If Grid.Rows > 1 Then
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCReme, Grid.Rows - 1, vCReme) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            End If

            pnTotales.Left = Grid.Left + Grid.Width - pnTotales.Width

            pnTexto.Width = Grid.Width
            pnTexto.Left = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(iLinea As Integer)

        Application.DoEvents()

        Try
            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(0, 0).Detalle = CGrid.Text(iLinea, vCNum)
            LP.Col(1, 0).Detalle = CGrid.Text(iLinea, vCCli)

            If lsTablas(iCli).GetEqual("Codigo='" & CGrid.Text(iLinea, vCCli).ToString.Substring(0, 5) & "'") = True Then
                LP.Col(2, 0).Detalle = lsTablas(iCli).Fila("Poblacion")
                LP.Col(3, 0).Detalle = lsTablas(iCli).Fila("IBAN") & lsTablas(iCli).Fila("Entidad") & lsTablas(iCli).Fila("Oficina") & lsTablas(iCli).Fila("DC") & lsTablas(iCli).Fila("NCuenta")
            Else
                LP.Col(2, 0).Detalle = ""
                LP.Col(3, 0).Detalle = ""
            End If

            LP.Col(4, 0).Detalle = CGrid.Text(iLinea, vCFVto)
            LP.Col(5, 0).Detalle = CGrid.Text(iLinea, vCImp)

            dTotalRemesa = dTotalRemesa + CGrid.Value(iLinea, vCImp)

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGraba_RemesaDisco()
        Dim vResultado As System.Windows.Forms.DialogResult
        Dim sNombreFichero As String = ""

        Try
            TotalRemesa = 0
            sFechaVen = "*"


            frmMenu.FDSave.InitialDirectory = vDirectorio

            frmMenu.FDSave.Title = "Fichero de Remesa"
            frmMenu.FDSave.Filter = "Archivos XML|*.xml"
            frmMenu.FDSave.FileName = "Modelo" & sCsb & ".xml"
            vResultado = frmMenu.FDSave.ShowDialog()

            Select Case vResultado
                Case DialogResult.Abort, DialogResult.Cancel
                    Exit Sub

            End Select

            sNombreFichero = frmMenu.FDSave.FileName

            If sNombreFichero.Trim = "" Then Exit Sub



            '---- Formato XML ----
            ' Se crea el fichero y el objeto para escribir el XML
            vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
            XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
            XMLWriter.Formatting = Formatting.Indented


            XMLWriter.WriteProcessingInstruction("xml", "version=" & Chr(34) & "1.0" & Chr(34) & " encoding=” & Chr(34) & "UTF-8" & Chr(34))
            XMLWriter.WriteStartElement("Document") ' Abro <Document>
            XMLWriter.WriteAttributeString("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance")
            XMLWriter.WriteAttributeString("xmlns:xsd", "http://www.w3.org/2001/XMLSchema")
            XMLWriter.WriteAttributeString("xmlns", "urn:iso:std:iso:20022:tech:xsd:pain.008.001.02")

            ' Grabo la cabecera del presentador

            vRazonEmpre = fnLeft(vRazonEmpre + Space(35), 35)
            If vBanco.Sufijo.Trim = "" Then vBanco.Sufijo = "001"

            sbCabeceraPresentador_SEPA()
            sbVerificarDatosObligatoriosPresentador()


            ' Leo las lineas a remesar
            For F = 1 To Grid.Rows - 1
                If CGrid.Text(F, vCReme) = "1" Then

                    If lsTablas(iCli).GetEqual("Codigo='" & fnLeft(CGrid.Text(F, vCCli), 5) & "'") = True Then
                        With vCliente
                            .Codigo = CGrid.Text(F, vCCli)
                            .RazonSocial = lsTablas(iCli).Fila("RazonSocial")
                            .Direccion = lsTablas(iCli).Fila("Direccion")
                            .Poblacion = lsTablas(iCli).Fila("Poblacion")
                            .Postal = lsTablas(iCli).Fila("Cp")
                            .Pais = lsTablas(iCli).Fila("Pais")
                            .Entidad = lsTablas(iCli).Fila("Entidad")
                            .Oficina = lsTablas(iCli).Fila("Oficina")
                            .Dc = lsTablas(iCli).Fila("Dc")
                            .Cuenta = fnLeft(lsTablas(iCli).Fila("NCuenta"), 10) : .Cuenta = fnRight("0000000000" + .Cuenta, 10)
                            .Iban = lsTablas(iCli).Fila("Iban") & .Entidad & .Oficina & .Dc & .Cuenta
                            .Bic = lsTablas(iCli).Fila("Bic")
                        End With

                        sbVerificarDatosCliente

                    Else
                        With vCliente
                            .Codigo = CGrid.Text(F, vCCli)
                            .RazonSocial = Space(35)
                            .Direccion = Space(35)
                            .Poblacion = Space(25)
                            .Postal = Space$(5)
                            .Pais = Space(2)
                            .Cuenta = Space(20)
                            .Entidad = Space(4)
                            .Oficina = Space(4)
                            .Dc = Space(2)
                            .Iban = ""
                            .Bic = ""
                        End With
                    End If

                    TotalRemesa = TotalRemesa + CGrid.Text(F, vCImp)


                    ' Si hay que grabar en disco la remesa
                    ImporteRemesa = Format$(CGrid.Value(F, vCImp), "00.00")
                    ImporteRemesa = Format$(ImporteRemesa, "00000000.00") : ImporteRemesa = fnLeft(ImporteRemesa, 8) & fnRight(ImporteRemesa, 2)

                    vCliente.RazonSocial = fnLeft(vCliente.RazonSocial.Trim + Space(35), 35)
                    vCliente.Direccion = fnLeft(vCliente.Direccion.Trim + Space(35), 35)
                    vCliente.Poblacion = fnLeft(vCliente.Poblacion.Trim + Space(25), 25)
                    vCliente.Postal = fnLeft(vCliente.Postal.Trim + Space(5), 5)
                    vCliente.Cuenta = fnLeft(vCliente.Cuenta.Trim + Space(20), 20)

                    vCliente.Entidad = fnLeft(vCliente.Entidad.Trim + Space(4), 4)
                    vCliente.Oficina = fnLeft(vCliente.Oficina.Trim + Space(4), 4)
                    vCliente.Dc = fnLeft(vCliente.Dc + Space(2), 2)

                    vImporteTXT = Format$(CGrid.Value(F, vCImp), "0.00")

                    If sFechaVen <> CGrid.Text(F, vCFVto) Then
                        If Trim(sFechaVen) <> "*" Then
                            XMLWriter.WriteEndElement() 'Cierro <PmtInf>  Etiqueta fija.
                        End If

                        sFechaVen = CGrid.Text(F, vCFVto)
                        sbCabeceraRegistros_SEPA()
                    End If


                    sbRegistroIndividual_SEPA(F)


                End If
            Next F

            ImporteRemesa = Format(TotalRemesa, "00.00")
            ImporteRemesa = Format(ImporteRemesa, "00000000.00") : ImporteRemesa = fnLeft(ImporteRemesa, 8) & fnRight(ImporteRemesa, 2)


            XMLWriter.WriteEndElement() ' Cierro <PmtInf>
            XMLWriter.WriteEndElement() ' Cierro <CstmrDrctDbtInitn>
            XMLWriter.WriteEndElement() ' Cierro <Document>
            XMLWriter.Flush()
            vFicheroXML.Close()


            If lstErrores.Items.Count > 0 Then
                pnErrores.Left = 0
                pnErrores.Top = 0
                pnErrores.Width = Me.ClientSize.Width
                pnErrores.Height = Me.ClientSize.Height

                lstErrores.Height = pnErrores.Height - lstErrores.Top * 2
                lstErrores.Width = pnErrores.Width - -lstErrores.Left * 2
                pnErrores.BringToFront()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimir_Remesa()


        Try
            vCancela_Impresion = False
            LP.CancelaListado = False

            LP.Pantalla = False
            LP.Apaisado = True

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If


            dTotalRemesa = 0


            Try

                'Comprobar si la Fecha de Caducidad es mayor de los días indicados
                For i = 1 To Grid.Rows - 1
                    If CGrid.Text(i, vCNum).ToString.Trim = "" Then Exit For
                    If CGrid.Text(i, vCReme) = "1" Then
                        sbDetalle(i)
                    End If
                    If vCancela_Impresion = True Then Exit For
                Next



                ' Totalizo
                If LP.HojasTotales > 0 Then
                    LP.Totales.ColumnasTotal = "05"
                    LP.Totales.Detalle = Format(dTotalRemesa)

                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                End If

                Dim iMes As Integer = aFec(2).Value.Month
                Dim sDesMes As String = ""

                If iMes = 1 Then sDesMes = "Enero"
                If iMes = 2 Then sDesMes = "Febrero"
                If iMes = 3 Then sDesMes = "Marzo"
                If iMes = 4 Then sDesMes = "Abril"
                If iMes = 5 Then sDesMes = "Mayo"
                If iMes = 6 Then sDesMes = "Junio"
                If iMes = 7 Then sDesMes = "Julio"
                If iMes = 8 Then sDesMes = "Agosto"
                If iMes = 9 Then sDesMes = "Septiembre"
                If iMes = 10 Then sDesMes = "Octubre"
                If iMes = 11 Then sDesMes = "Noviembre"
                If iMes = 12 Then sDesMes = "Diciembre"

                Dim sTitulo As String = vBanco.Poblacion.Trim & " a " & fnLeft(aFec(2).Text, 2) & " de " & sDesMes & " de " & fnRight(aFec(2).Text, 4)
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, sTitulo, "1000000000", "Consolas", "12SNN")

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLeer_Recibos()

        Dim vFiltroFecha As String = "Fecha_Vto>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Vto<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"
        Dim vFiltroBanco As String = "(Codigo_Banco='' OR Codigo_Banco='" & aAlf(0).Text.Trim & "')"
        Dim vFiltroNumRemesa As String = "(Num_Remesa='' OR Num_Remesa='" & aAlf(1).Text.Trim & "')"
        Dim vFiltroFechaRemesa As String = "(Fecha_Remesa='0' OR Fecha_Remesa='" & fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar) & "')"
        Dim vFiltroFpago As String
        Dim vCposCliente As String
        Dim vDesFPago As String = "isnull((select Nombre from " & lsTablas(iFPa).Tabla_Parseada & " where codigo=g.Forma_pago),'<< NO EXISTE >>') as DesFPago"

        vCposCliente = "(Select RazonSocial FROM " & lsTablas(iCli).Tabla_Parseada & " Where Codigo=g.Cliente) as RazonCliente"
        vFiltroFpago = "(Select Remesable from " & lsTablas(iFPa).Tabla_Parseada & " Where Codigo=g.Forma_Pago)"

        CGrid.Borra_Grid()

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        iLineaGrid = 1

        dImporteARemesar = 0 : dImporteRemesado = 0
        pnImpRemesar.Text = "" : pnImpRemesado.Text = ""

        Dim vSQL As String = "Select *, " & vDesFPago & "," & vCposCliente & " FROM " & lsTablas(iGiros).Tabla_Parseada & " g WHERE " & vFiltroFpago & "='S' AND " & vFiltroFecha & " And " & vFiltroBanco & " And " & vFiltroNumRemesa & " And " & vFiltroFechaRemesa & "  ORDER BY Fecha_Vto,Documento Desc,Numero_Giro"

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iGiros)

        Try
            lsTablasLocal(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                ' ---- Lectura de Recibos ----
                Do Until lsTablasLocal(iAux1).Lector.Read = False
                    Grid(iLineaGrid, vCNum) = lsTablasLocal(iAux1).Lector("Documento").ToString & "-" & lsTablasLocal(iAux1).Lector("Numero_Giro").ToString
                    Grid(iLineaGrid, vCCli) = lsTablasLocal(iAux1).Lector("Cliente").ToString & "-" & lsTablasLocal(iAux1).Lector("RazonCliente").ToString
                    Grid(iLineaGrid, vCFPa) = lsTablasLocal(iAux1).Lector("DesFPago").ToString
                    Grid(iLineaGrid, vCImp) = lsTablasLocal(iAux1).Lector("Importe").ToString

                    If lsTablasLocal(iAux1).Lector("Documento").ToString = "A" Then 'D2-219
                        Grid(iLineaGrid, vCImp) = lsTablasLocal(iAux1).Lector("Importe").ToString * -1
                    End If

                    Grid(iLineaGrid, vCFVto) = fnValidaFecha(lsTablasLocal(iAux1).Lector("Fecha_Vto").ToString, SentidoFecha.F_Leer)
                    Grid(iLineaGrid, vCBan) = lsTablasLocal(iAux1).Lector("Codigo_Banco").ToString
                    If lsTablasLocal(iAux1).Lector("Fecha_Remesa").ToString = "0" Then
                        Grid(iLineaGrid, vCFRem) = ""
                    Else
                        Grid(iLineaGrid, vCFRem) = fnValidaFecha(lsTablasLocal(iAux1).Lector("Fecha_Remesa").ToString, SentidoFecha.F_Leer)
                    End If

                    Grid(iLineaGrid, vCAnio) = lsTablasLocal(iAux1).Lector("Año").ToString
                    Grid(iLineaGrid, vCLetraSerire) = lsTablasLocal(iAux1).Lector("LetraSerie").ToString
                    Grid(iLineaGrid, vCId) = lsTablasLocal(iAux1).Lector("Id").ToString

                    If Grid(iLineaGrid, vCBan).ToString.Trim = "" Then
                        CGrid.Text(iLineaGrid, vCReme) = "0"
                    Else
                        CGrid.Text(iLineaGrid, vCReme) = "1"
                        dImporteRemesado = dImporteRemesado + SDbl(Grid(iLineaGrid, vCImp))
                    End If
                    dImporteARemesar = dImporteARemesar + SDbl(Grid(iLineaGrid, vCImp))

                    iLineaGrid = iLineaGrid + 1
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablasLocal(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablasLocal(iAux1))

        Grid.EndUpdate()

        Grid.Rows = iLineaGrid '+ 1

        '---- scroll -------------------------
        If Grid.Rows > CGrid.NumLineas Then
            Grid.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        ' ----------------------------
        If dImporteARemesar <> 0 Then pnImpRemesar.Text = Format(dImporteARemesar, "#,##0.00")
        If dImporteRemesado <> 0 Then pnImpRemesado.Text = Format(dImporteRemesado, "#,##0.00")

        Grid.Focus()

    End Sub

    Private Sub sbLeer_Remesas()
        Dim vSQL As String
        Dim sRemesaAnterior As String = ""
        Dim sRemesaAdd As String = ""

        Try

            lstRemesas.Items.Clear() : sRemesaAnterior = ""
            If aAlf(2).Text.Trim = "" Then aAlf(2).Text = "1"

            vSQL = "SELECT * FROM " & lsTablas(iGiros).Tabla_Parseada & " WHERE Codigo_Banco>='" & aAlf(2).Text & "' ORDER BY Codigo_Banco,Fecha_Remesa,Num_Remesa"

            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iGiros)

            Try
                lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                If IsNothing(lsTablasLocal(iAux1)) = False Then
                    Do Until lsTablasLocal(iAux1).Lector.Read = False
                        If sRemesaAnterior <> lsTablasLocal(iAux1).Lector("Codigo_Banco") & lsTablasLocal(iAux1).Lector("Fecha_Remesa") & lsTablasLocal(iAux1).Lector("Num_Remesa") Then
                            sRemesaAdd = " " & fnLeft(lsTablasLocal(iAux1).Lector("Codigo_Banco") & Space(8), 8) & "    "
                            sRemesaAdd = sRemesaAdd & fnValidaFecha(lsTablasLocal(iAux1).Lector("Fecha_Remesa"), SentidoFecha.F_Leer) & "     "
                            sRemesaAdd = sRemesaAdd & lsTablasLocal(iAux1).Lector("Num_Remesa") & "     "

                            If lsTablasLocal(iAux1).Lector("PasadoConta") = True Then
                                sRemesaAdd = sRemesaAdd & "Contabilizado"
                            End If
                            lstRemesas.Items.Add(sRemesaAdd)
                            sRemesaAnterior = lsTablasLocal(iAux1).Lector("Codigo_Banco") & lsTablasLocal(iAux1).Lector("Fecha_Remesa") & lsTablasLocal(iAux1).Lector("Num_Remesa")
                        End If
                    Loop
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablasLocal(iAux1).Lector_Cerrar()

            If lstRemesas.Items.Count <> 0 Then lstRemesas.SelectedIndex = 0 : lstRemesas.Focus() : Exit Sub

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablasLocal(iAux1))

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            'sbConfiguraTitulosGrid()
            CGrid.Borra_Grid()

            pnDesBanco.Text = ""
            pnImpRemesado.Text = ""
            pnImpRemesar.Text = ""

            dImporteARemesar = 0 : dImporteRemesado = 0

            pnErrores.Left = -1000000
            pnBuscaRemesa.Left = -1000000

            aFec(0).Text = Now.Date
            aFec(1).Text = DateAdd(DateInterval.Month, 1, Now.Date)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbRegistroIndividual_SEPA(LINEA As Integer)
        Try

            XMLWriter.WriteStartElement("DrctDbtTxInf") ' Abro <DrctDbtTxInf> Información de transación. Etiqueta de codificación fija.

            XMLWriter.WriteStartElement("PmtId") ' Abro <PmtId> Información de pago. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("EndToEndId", CGrid.Text(LINEA, vCCli).ToString.Substring(0, 5) & "-" & CGrid.Text(LINEA, vCNum))  'Identificación completa. Clave única que genera el sistema para cada pago.
            XMLWriter.WriteEndElement() 'Cierro <PmtId>

            ' Esto es como lo de abajo
            '*XMLWriter.WriteElementString("InstdAmt", "Ccy", "EUR", Replace(vImporteTXT, ",", "."))   'Importe ordenado. Importe del cobro del deudor.

            XMLWriter.WriteStartElement("InstdAmt") 'Abro <InstdAmt>
            XMLWriter.WriteAttributeString("Ccy", "EUR")
            XMLWriter.WriteValue(Replace(vImporteTXT, ",", "."))
            XMLWriter.WriteEndElement() ' Cierro <InstdAmt>
            ' *********

            XMLWriter.WriteStartElement("DrctDbtTx") ' Abro <DrctDbtTx>Transacción de debito directo. Etiqueta de codificación fija.
            XMLWriter.WriteStartElement("MndtRltdInf") ' Abro <MndtRltdInf> Información relacionada con el mandato. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("MndtId", CGrid.Text(LINEA, vCCli).ToString.Substring(0, 5) & "-" & CGrid.Text(LINEA, vCNum))  'Identificación del mandato. Código de referencia exclusiva del mandato.
            XMLWriter.WriteElementString("DtOfSgntr", "2009-10-31") '31/10/2009 (Fecha de firma)
            XMLWriter.WriteEndElement() 'Cierro <MndtRltdInf>
            XMLWriter.WriteStartElement("CdtrSchmeId") ' Abro <CdtrSchmeId> 
            XMLWriter.WriteStartElement("Id") ' Abro <Id> 
            XMLWriter.WriteStartElement("PrvtId") ' Abro <IdPrvtId >
            XMLWriter.WriteStartElement("Othr") ' Abro <Othr> 
            XMLWriter.WriteElementString("Id", fnCalculaIBAN(vCIFEmpre, "ES") & vBanco.Sufijo & vCIFEmpre)  'Identificar. Identificador.
            XMLWriter.WriteStartElement("SchmeNm") ' Abro <SchmeNm> 
            XMLWriter.WriteElementString("Prtry", "SEPA")
            XMLWriter.WriteEndElement() 'Cierro <SchmeNm>
            XMLWriter.WriteEndElement() 'Cierro <Othr>
            XMLWriter.WriteEndElement() 'Cierro <PrvtId>
            XMLWriter.WriteEndElement() 'Cierro <Id>
            XMLWriter.WriteEndElement() 'Cierro <CdtrSchmeId>

            XMLWriter.WriteEndElement() 'Cierro <DrctDbtTx>

            XMLWriter.WriteStartElement("DbtrAgt") ' Abro <DbtrAgt> Agente del deudor. Etiqueta de codificación fija.
            '*XMLWriter.WriteElementString("FinInstnId", "/") 'Identificación de institución financiera. Etiqueta de codificación fija.
            XMLWriter.WriteStartElement("FinInstnId") ' Abro <FinInstnId> 'Identificación de institución financiera. Etiqueta de codificación fija.
            XMLWriter.WriteEndElement() 'Cierro <FinInstnId>

            XMLWriter.WriteEndElement() 'Cierro <DbtrAgt>

            XMLWriter.WriteStartElement("Dbtr") ' Abro <Dbtr> Deudor. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("Nm", fnReemplazaCaracteres(vCliente.RazonSocial))  'Nombre destinatario.
            XMLWriter.WriteStartElement("PstlAdr") ' Abro <PstlAdr> Deudor. Etiqueta de codificación fija.
            XMLWriter.WriteElementString("Ctry", vCliente.Pais)  'Pais
            XMLWriter.WriteElementString("AdrLine", fnReemplazaCaracteres(vCliente.Direccion))  'Direccion            

            XMLWriter.WriteEndElement() 'Cierro <PstlAdr>
            XMLWriter.WriteEndElement() 'Cierro <Dbtr>

            XMLWriter.WriteStartElement("DbtrAcct") ' Abro <DbtrAcct> Cuenta del deudor. Etiqueta de codificación fija.
            XMLWriter.WriteStartElement("Id") ' Abro <Id> 
            XMLWriter.WriteElementString("IBAN", vCliente.Iban)  'Iban cuenta deudor
            XMLWriter.WriteEndElement() 'Cierro <Id>
            XMLWriter.WriteEndElement() 'Cierro <DbtrAcct>

            XMLWriter.WriteStartElement("RmtInf") ' Abro <RmtInf> Información de remesa. Etiqueta de codificación fija.

            'If MostrarSerie = True Then
            ' TextoXml.WriteLine "            <Ustrd>Rec." & CGrid.Text(LINEA, 10) & CGrid.GridATexto(LINEA, 0) & "</Ustrd>" 'Sin estructurar. Etiqueta de codificación fija.
            ' Else
            ' TextoXml.WriteLine "            <Ustrd>Rec." & CGrid.GridATexto(LINEA, 0) & "</Ustrd>" 'Sin estructurar. Etiqueta de codificación fija.
            ' End If
            XMLWriter.WriteElementString("Ustrd", CGrid.GridATexto(LINEA, vCNum))  'Sin estructurar. Etiqueta de codificación fija.

            XMLWriter.WriteEndElement() 'Cierro <RmtInf>

            XMLWriter.WriteEndElement() 'Cierro <DrctDbtTxInf>


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbSeleccionar_Remesa()
        Try
            aAlf(0).Text = Trim(Mid(lstRemesas.SelectedItem, 2, 8))
            aAlf(1).Text = Mid(lstRemesas.SelectedItem, 29, 1)
            aFec(2).Text = Mid(lstRemesas.SelectedItem, 14, 2) & "/" & Mid(lstRemesas.SelectedItem, 17, 2) & "/" & Mid(lstRemesas.SelectedItem, 20, 4)
            lstRemesas.Items.Clear()
            pnBuscaRemesa.Left = -1000000

            If fnLeer_Banco() = False Then
                aAlf(vIndice).Text = ""
                pnDesBanco.Text = ""
                aAlf(vIndice).Focus()
                Exit Sub
            End If
            aFec(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbTotalRecibosPorVto(FechaVto As String)
        Dim iTotalRecibos As Integer, dImporteRecibos As Double

        Try

            dImporteRecibos = 0
            iTotalRecibos = 0

            For F = 1 To Grid.Rows - 1
                If CGrid.Text(F, vCNum).ToString.Trim = "" Then Exit For

                If CGrid.Text(F, vCReme) = "1" Then
                    If fnValidaFecha(FechaVto, SentidoFecha.F_Grabar) = fnValidaFecha(CGrid.Text(F, vCFVto), SentidoFecha.F_Grabar) Then
                        iTotalRecibos = iTotalRecibos + 1
                        dImporteRecibos = dImporteRecibos + SDbl(CGrid.Text(F, vCImp))
                    End If
                End If
            Next F

            sTotalRecibosPorVto = Format(iTotalRecibos)
            sImporteRecibosPorVto = Format$(dImporteRecibos, "0.00")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbVerificarDatosCliente()

        If fnVerificaDC_Remesa(vCliente.Entidad, vCliente.Oficina, vCliente.Dc, vCliente.Cuenta) = False Then
            lstErrores.Items.Add("- Error nº de cuenta bancaria de cliente: " & vCliente.Codigo & "-" & vCliente.RazonSocial.Trim)

        End If

        'Verificar IBAN de cliente
        If vCliente.Iban.Trim = "" Then
            lstErrores.Items.Add("- Falta el IBAN en cliente..............: " & vCliente.Codigo & "-" & vCliente.RazonSocial.Trim)

        End If

        'verificar la dirección
        If vCliente.Direccion.Trim = "" Then
            lstErrores.Items.Add("- Falta la Dirección del cliente........: " & vCliente.Codigo & "-" & vCliente.RazonSocial.Trim)
        End If


    End Sub

    Private Sub sbVerificarDatosObligatoriosPresentador()

        '---- verificar datos obligatorios del presentador ----
        If vCIFEmpre.Trim = "" Then
            vErroresFichero.Add("- Falta C.I.F. del presentador: " & vRazonEmpre.Trim)
        End If

        If Trim(vBanco.Entidad) = "" Then
            vErroresFichero.Add("- Falta código de entidad bancaria del presentador: " & vRazonEmpre.Trim)
        End If

        If Trim(vBanco.Oficina) = "" Then
            vErroresFichero.Add("- Falta código de oficina bancaria del presentador: " & vRazonEmpre.Trim)
        End If

        If Trim(vBanco.Iban) = "" Then
            vErroresFichero.Add("- Falta IBAN del presentador: " & vRazonEmpre.Trim)
        End If

        If Trim(vBanco.Bic) = "" Then
            vErroresFichero.Add("- Falta BIC del presentador: " & vRazonEmpre.Trim)
        End If
        '------------------------------------------------------

    End Sub


#End Region

End Class