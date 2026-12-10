Public Class frmPasacobros


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    
    Dim tOrgSiconta As SicoBBDD.BBDD.SQLServerBloqueos


    Dim vRegCab As DataRow
    Dim vFiltroPasadas As String = ""
    Dim vNombreCliente As String = ""
    Dim vNifCliente As String = ""
    Dim vConcepto As String = ""
    Dim vBaseCalculo1, vBaseCalculo2, vBaseCalculo3 As Double
    Dim vBase1, vBase2, vBase3 As Double
    Dim vIva1, vIva2, vIva3 As Double
    Dim vReca, vReca1, vReca2, vReca3 As Double
    Dim VBasePverde As Double
    Dim vIvaPVerde As Double
    Dim vRecPVerde As Double
    Dim vBasePortes As Double
    Dim vIvaPortes As Double
    Dim vRecPortes As Double
    Dim vBaseDtos As Double
    Dim vIvaDtos As Double
    Dim vRecDtos As Double
    Dim vPorceDto As Double

    '---- Pasado a "modConexionSiconta" ---------- (21/12/2020)
    'Dim vNumeroAsiento As String
    'Dim vNumeroEntrada As String
    '---------------------------------------------

    Dim vBaseDto1, vBaseDto2, vBaseDto3 As Double
    Dim vIvaDto1, vIvaDto2, vIvaDto3 As Double
    Dim vRecaDto1, vRecaDto2, vRecaDto3 As Double
    Dim vNumdigitosConta As String

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGIna = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGIna", Me)
        'For Each AlfGIna As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    AddHandler AlfGIna.Enter, AddressOf Me.AlfGIna_Enter
        '    AddHandler AlfGIna.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGina As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    RemoveHandler AlfGina.Enter, AddressOf Me.AlfGIna_Enter
        '    RemoveHandler AlfGina.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region

#Region "Fec"

    Private Sub me_afec_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_Enter

        Try

            vIndice = aFec.Index(sender)

            Select Case vIndice
                Case 0 'serie                
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aNum(0).Text = ""


            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_afec_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnLostFocus


        Try

            vIndice = aFec.Index(sender)


            Select Case vIndice
                Case 1
                    If aFec(0).FocoSiguiente <> aChk(0).hWnd Then Exit Sub

                    sbCalcula_Pase()

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        Try



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'calcular
                    If aAlf(0).Text = "" Then
                        MsgBox("No tiene Concepto Cobros.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    Else
                        sBleer()
                    End If

                    Cursor = Cursors.Default
                    Application.DoEvents()

                    aFec(0).Focus()

                Case 1 'SALIR                                                
                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            FocoG.Left = -100000

            If fnAbrirTablas() = False Then vSalir = True

            Canal.Items.Add("0")
            Canal.Items.Add("1")
            Canal.Items.Add("2")
            Canal.Items.Add("3")
            Canal.Items.Add("4")
            Canal.Items.Add("5")
            Canal.Items.Add("6")
            Canal.Items.Add("7")
            Canal.Items.Add("8")
            Canal.Items.Add("8")
            Canal.SelectedIndex = 0

            aNum(0).Text = ""


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_Shown(sender As Object, e As EventArgs) Handles Me.Shown


        If vExisteSiconta = False Then
            MsgBox("No tiene SicontaPYME Instalado.", MsgBoxStyle.Exclamation)
            Me.Close()
            Exit Sub
        End If


        If lsTablas(iConfigSiconta).GetEqual("Codigo='1'") = False Then
            MsgBox("No hay Configuración para el Pase SicontaPYME.", MsgBoxStyle.Exclamation)

        End If

        sBcargaEmpresas()

        Canal.Focus()


    End Sub


#End Region

    '==================================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function


    'Private Function fnGrabarRecibo(pNumeroRecibo As String, pFecha As String, pTotalImporte As Double, pCliente As String, pFormaPago As String, pDia1 As Short, pDia2 As Short, pDia3 As Short) As Boolean
    '    Dim vTipoGiro As String = "C" 'C=Contado / R=Recibo / G=Giro        
    '    Dim vVencimientos As New SicoClasesNET2013.clsVencimientos
    '    Dim vTipoFac As String = pNumeroRecibo.Substring(0, 1) 'A=Abono / F=Factura
    '    Dim vNum_Giro As String = pNumeroRecibo.Substring(1, 9) 'Serie+NumeroFactura
    '    Dim vSQLGiro As String = ""

    '    fnGrabarRecibo = False

    '    Try

    '        If pFormaPago <> "FC" Then
    '            sbCalculoVencimientos(pFecha, pTotalImporte, pDia1, pDia2, pDia3, pFormaPago, vVencimientos)
    '            vTipoGiro = vVencimientos.TipoVto
    '        End If

    '        '---- eliminar los recibos existentes del numero a guardar --------------------------
    '        If lsTablas(iGiros).Ejecuta_SQL_Conexion("delete FROM " & lsTablas(iGiros).Tabla_Parseada & " where documento='" & vTipoFac & "' and año='" & vAnoCurso & "' and numero_Giro>='" & vNum_Giro & "/01' and numero_Giro<='" & vNum_Giro & "/12'") = False Then
    '            sbERRORES(lsTablas(iGiros), Name, "[pNumeroRecibo=" & pNumeroRecibo.Substring(0, 10) & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '            MsgBox("No se ha podido grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & "Se produjo un error al eliminar recibos existentes." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
    '            Exit Function
    '        End If
    '        '------------------------------------------------------------------------------------

    '        If vVencimientos.NumVtos = 0 Then
    '            vSQLGiro = "INSERT INTO " & lsTablas(iGiros).Tabla_Parseada & " (Documento," &
    '                                                                            "Numero_Giro," &
    '                                                                            "LetraSerie," &
    '                                                                            "Cliente," &
    '                                                                            "TipoDoc," &
    '                                                                            "Fecha_Expedi," &
    '                                                                            "Fecha_Vto," &
    '                                                                            "Importe," &
    '                                                                            "Codigo_Banco," &
    '                                                                            "Fecha_Remesa," &
    '                                                                            "Forma_Pago," &
    '                                                                            "Num_Remesa," &
    '                                                                            "PasadoConta," &
    '                                                                            "Año," &
    '                                                                            "Pagare_Recibido)" &
    '                                                                    " VALUES('" & pNumeroRecibo.Substring(0, 1) & "'," & 'tipo documento
    '                                                                            "'" & pNumeroRecibo.Substring(1, 9) & "/01'," & 'numero giro
    '                                                                            "'" & pNumeroRecibo.Substring(10, 1) & "'," & 'letra serie
    '                                                                            "'" & pCliente & "'," &
    '                                                                            "'" & vTipoGiro & "'," &
    '                                                                            "'" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & "'," &
    '                                                                            "'0'," & 'fecha vto
    '                                                                            "'" & Replace(pTotalImporte, ",", ".") & "'," &
    '                                                                            "''," & 'codigo_banco
    '                                                                            "'0'," & 'fecha_remesa
    '                                                                            "'" & pFormaPago & "'," &
    '                                                                            "''," &'num remesa
    '                                                                            "'0'," & 'pasado conta
    '                                                                            "'" & vAnoCurso & "'," &
    '                                                                            "'false')"
    '            If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQLGiro) = False Then
    '                sbERRORES(lsTablas(Iresu), Me.Name, "[pNumeroRecibo=" & pNumeroRecibo & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '                MsgBox("Error al grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
    '                fnGrabarRecibo = False
    '            Else
    '                fnGrabarRecibo = True
    '            End If
    '        Else
    '            For v As Short = 1 To vVencimientos.NumVtos
    '                vSQLGiro = "INSERT INTO " & lsTablas(iGiros).Tabla_Parseada & " (Documento," &
    '                                                                            "Numero_Giro," &
    '                                                                            "LetraSerie," &
    '                                                                            "Cliente," &
    '                                                                            "TipoDoc," &
    '                                                                            "Fecha_Expedi," &
    '                                                                            "Fecha_Vto," &
    '                                                                            "Importe," &
    '                                                                            "Codigo_Banco," &
    '                                                                            "Fecha_Remesa," &
    '                                                                            "Forma_Pago," &
    '                                                                            "Num_Remesa," &
    '                                                                            "PasadoConta," &
    '                                                                            "Año," &
    '                                                                            "Pagare_Recibido)" &
    '                                                                    " VALUES('" & pNumeroRecibo.Substring(0, 1) & "'," & 'tipo documento
    '                                                                            "'" & pNumeroRecibo.Substring(1, 9) & "/" & v.ToString.PadLeft(2, "0") & "'," & 'numero giro
    '                                                                            "'" & pNumeroRecibo.Substring(10, 1) & "'," & 'letra serie
    '                                                                            "'" & pCliente & "'," &
    '                                                                            "'" & vTipoGiro & "'," &
    '                                                                            "'" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & "'," &
    '                                                                            "'" & fnValidaFecha(vVencimientos.FechaVto(v), SentidoFecha.F_Grabar) & "'," & 'fecha vto
    '                                                                            "'" & Replace(vVencimientos.ImpoVto(v), ",", ".") & "'," &
    '                                                                            "''," & 'codigo_banco
    '                                                                            "'0'," & 'fecha_remesa
    '                                                                            "'" & pFormaPago & "'," &
    '                                                                            "''," &'num remesa
    '                                                                            "'0'," & 'pasado conta
    '                                                                            "'" & vAnoCurso & "'," &
    '                                                                            "'false')"
    '                If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQLGiro) = False Then
    '                    sbERRORES(lsTablas(iGiros), Me.Name, "[pNumeroRecibo=" & pNumeroRecibo & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '                    MsgBox("Error al grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
    '                    fnGrabarRecibo = False
    '                Else
    '                    fnGrabarRecibo = True
    '                End If
    '            Next
    '        End If

    '    Catch ex As Exception
    '        sbOnERROR(Name, ex.ToString)
    '        fnGrabarRecibo = False
    '    End Try

    'End Function

#End Region

#Region "Procedimientos"

    Private Sub Btn_00_Click(sender As Object, e As EventArgs) Handles Btn_00.Click
        Cursor = Cursors.WaitCursor
        AbreForm(frmConfigPaseconta, True)
        frmConfigPaseconta.Dispose()
        Cursor = Cursors.Default

        lsTablas(iConfigSiconta).GetEqual("Codigo='1'")

        CboEmpresa.Focus()

    End Sub

    Private Sub CboEmpresa_SelectedValueChanged(sender As Object, e As EventArgs) Handles CboEmpresa.SelectedValueChanged
        If CboEmpresa.Text = "" Then Exit Sub

        sbPoneLocationTablasSiconta(CboEmpresa.Text.Substring(0, 4))


    End Sub

    Private Sub sBcargaEmpresas()
        Try

            tOrgSiconta = New SicoBBDD.BBDD.SQLServerBloqueos
            tOrgSiconta.Set_SQLConexion(sqlConexionSiconta)
            sbConfigurarTabla(tOrgSiconta, "EMPRESAS",,,,,, True)

            tOrgSiconta.AbreTabla()

            If tOrgSiconta.Status <> 0 And tOrgSiconta.Status <> 9 Then
                sbGrabarSQLlog(tOrgSiconta, Name, "[Tabla=" & tOrgSiconta.Tabla & "]")
                MsgBox("Error al abrir la tabla '" & tOrgSiconta.Tabla & "'." & vbCrLf & vbCrLf & tOrgSiconta.Status & " - " & tOrgSiconta.ErrorMsg, MsgBoxStyle.Critical)
                Exit Sub
            End If

            If tOrgSiconta.TotalRecords > 0 Then
                tOrgSiconta.MoveFrist()
                Do Until tOrgSiconta.Status = 9
                    If tOrgSiconta.Status <> 0 Then
                        sbERRORES(tOrgSiconta, Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Do
                    End If

                    CboEmpresa.Items.Add(tOrgSiconta.Fila("Codigo").ToString & " - " & tOrgSiconta.Fila("Nombre_Comercial").ToString)

                    tOrgSiconta.MoveNext()
                Loop
            End If
            '==================================================================================================

            tOrgSiconta = Nothing

            If CboEmpresa.Items.Count > 0 Then

                CboEmpresa.SelectedIndex = 0

                For I As Integer = 0 To CboEmpresa.Items.Count - 1
                    If vCodEmpre = fnLeft(CboEmpresa.Items(I).ToString, 4) Then
                        CboEmpresa.SelectedIndex = I
                        Exit For
                    End If
                Next

            End If


            Canal.Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sBleer()

        Try

            ' Leo la Empresa para saber si lleva el numero de entrada
            lsTablasSiconta(iEmpreSiconta).GetEqual("Codigo='" & CboEmpresa.Text.Substring(0, 4) & "'")
            If lsTablasSiconta(iEmpreSiconta).Status = 0 Then
                vNumdigitosConta = lsTablasSiconta(iEmpreSiconta).Fila("Numerodigitos")
            End If

            sBleer_Cobros()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sBleer_Cobros()


        Dim vHayPase As Boolean = False
        Dim vFiltroPasadas As String = ""
        Dim vLeerNumerador As Boolean = False
        Dim vNumeroCuenta As String = ""
        Dim vCtaSiconta As String = ""
        Dim vNumdigitos As Integer = 0
        Dim vNapunte As Integer = 0
        Dim vNumApunteIva As Integer = 0
        Dim vSumaCobros As Double = 0
        Dim vDocumento As String = ""
        Dim VfecAsiento As String = aFec(0).Text

        'Dim vFiltro As String = "(Fecha_Cobro>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Cobro<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "' and Cobro_Remesa='False')"
        Dim vFiltro As String = "(Fecha_Cobro>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Cobro<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "')"

        If aChk(0).Checked = True Then
            vFiltroPasadas = " and Contabilizado='False'"
        End If

        Dim vSQL As String = "SELECT * FROM " & lsTablas(Icobros).Tabla_Parseada & "  WHERE " & vFiltro & vFiltroPasadas & " ORDER BY Fecha_Cobro,Tipo_Ftra DESC,Serie,Numero_Factura"

        Try

            fnAbreTablaAux(iAux1, Icobros, Me.Name)

            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False

                pnInfo.Text = "Pasando el Documento...: " & lsTablas(iAux1).Lector("Tipo_Ftra") & "-" & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("Letra_Serie") & "/" & lsTablas(iAux1).Lector("Numero_Factura")

                Application.DoEvents()

                '---- Leo el Nuerador ------------------------
                If vLeerNumerador = False Then
                    vLeerNumerador = True
                    sbLeer_Numerador_Siconta(False)
                    If vNumeroAsiento = "" Then
                        lsTablas(iAux1).Lector_Cerrar()
                        Exit Sub
                    End If
                End If
                '---------------------------------------------

                If lsTablas(iAux1).Lector("cliente") = "99999" Then vNumeroCuenta = "09999" Else vNumeroCuenta = lsTablas(iAux1).Lector("cliente")

                vNumdigitos = vNumdigitosConta - 7
                vCtaSiconta = "43" + StrDup(vNumdigitos, "0") & vNumeroCuenta

                vNapunte = vNapunte + 100
                If vNumApunteIva = 0 Then vNumApunteIva = vNapunte

                vDocumento = lsTablas(iAux1).Lector("Tipo_Ftra") & "-" & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("Letra_serie") & "/" & lsTablas(iAux1).Lector("Numero_Factura")

                If lsTablas(iAux1).Lector("Tipo_Ftra") <> "A" Then
                    Graba_Asiento(vNumeroAsiento, vNapunte, fnValidaFecha(VfecAsiento, SentidoFecha.F_Grabar), "GE", Canal.Text, "", vCtaSiconta, "", vDocumento, "0", lsTablas(iConfigSiconta).Fila("Concepto_Caja"), lsTablas(iAux1).Lector("Importe_Cobro"), "H", "", "", lsTablas(iAux1).Lector("Tipo_Cobro"), vNumApunteIva)
                Else
                    Graba_Asiento(vNumeroAsiento, vNapunte, fnValidaFecha(VfecAsiento, SentidoFecha.F_Grabar), "GE", Canal.Text, "", vCtaSiconta, "", vDocumento, "0", lsTablas(iConfigSiconta).Fila("Concepto_Caja"), lsTablas(iAux1).Lector("Importe_Cobro"), "D", "", "", lsTablas(iAux1).Lector("Tipo_Cobro"), vNumApunteIva)
                End If

                If lsTablas(iAux1).Lector("Tipo_Ftra") <> "A" Then
                    vSumaCobros = vSumaCobros + lsTablas(iAux1).Lector("Importe_Cobro")
                Else
                    vSumaCobros = vSumaCobros - lsTablas(iAux1).Lector("Importe_Cobro")
                End If
            Loop

            lsTablas(iAux1).Lector_Cerrar()

            If vSumaCobros <> 0 Then
                vNumdigitos = vNumdigitosConta - 8
                vCtaSiconta = fnLeft(lsTablas(iConfigSiconta).Fila("Cta_Caja"), 3) + StrDup(vNumdigitos, "0") & fnRight(lsTablas(iConfigSiconta).Fila("Cta_Caja"), 5)

                vNapunte = vNapunte + 100

                Graba_Asiento(vNumeroAsiento, vNapunte, fnValidaFecha(VfecAsiento, SentidoFecha.F_Grabar), "GE", Canal.Text, "", vCtaSiconta, "", "", "0", aAlf(0).Text, vSumaCobros, "D", "", "", "", vNumApunteIva)

                '---- Marco las Facturas como pasadas a Siconta ----------------------------------------------------------
                Try
                    vSQL = "UPDATE " & lsTablas(Icobros).Tabla_Parseada & " SET Contabilizado='True' WHERE " & vFiltro
                    If lsTablas(Icobros).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(Icobros), Name, "[Tabla=" & lsTablas(Iresu).Tabla_Parseada & "][Tipo Doc=" & vTipo & "][Desde Fecha=" & aFec(0).Text & "][Hasta Fecha=" & aFec(1).Text & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Sub
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try
                '---------------------------------------------------------------------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Sub Graba_Asiento(ByVal N_Asiento As String, ByVal vLineaAsiento As Integer, ByVal Fecha_Asiento As String, ByVal Tipo_Asiento As String, ByVal Canal As String,
                          ByVal Fab As String, ByVal Sub_Cta As String, ByVal Nif As String, ByVal Documento As String, ByVal Fecha_Factura As String,
                          ByVal Concepto As String, ByVal Importe As Double, ByVal Debe_Haber As String, ByVal Tipo_Iva As String, ByVal Numero_Entrada As String, ByVal vContado As String, ByVal vNumeroapunte As Integer)

        Try
            'Tipo_Asiento = "CI" 
            'Tipo_Asiento = "DI"
            'Tipo_Asiento = "GE"

            lsTablasSiconta(iMoviSiconta).AddNew()


            lsTablasSiconta(iMoviSiconta).Fila("N_Asiento") = N_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Apunte") = vLineaAsiento
            lsTablasSiconta(iMoviSiconta).Fila("Fecha_Asiento") = Fecha_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Tipo_Asiento") = Tipo_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Canal") = Canal
            lsTablasSiconta(iMoviSiconta).Fila("Fab") = Fab
            lsTablasSiconta(iMoviSiconta).Fila("Sub_Cta") = Sub_Cta
            lsTablasSiconta(iMoviSiconta).Fila("Nif") = Nif
            lsTablasSiconta(iMoviSiconta).Fila("Documento") = Documento
            lsTablasSiconta(iMoviSiconta).Fila("Fecha_Factura") = Fecha_Factura
            lsTablasSiconta(iMoviSiconta).Fila("Clave_Operacion") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Serie") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Desde") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Hasta") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Concepto") = Concepto
            lsTablasSiconta(iMoviSiconta).Fila("Importe") = Importe
            lsTablasSiconta(iMoviSiconta).Fila("Debe_Haber") = Debe_Haber
            lsTablasSiconta(iMoviSiconta).Fila("Tipo_Iva") = Tipo_Iva
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Entrada") = Numero_Entrada
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Apunte_Iva") = vNumeroapunte
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Efecto_cartera") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Amortizacion") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Asiento_Cierre_Apertura") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Pasado_Gestion") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Punteado") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Declarar_6000") = ""
            If vContado = "C" Then lsTablasSiconta(iMoviSiconta).Fila("Declarar_6000") = "S"
            lsTablasSiconta(iMoviSiconta).Fila("Criterio_Caja") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Asiento_Original") = N_Asiento
            lsTablasSiconta(iMoviSiconta).Insert()

            If lsTablasSiconta(iMoviSiconta).Status = 0 Then
                sbGrabarAccionUsuario(Name, "Asiento grabado en Siconta.", vCodOper, "[Asiento=" & N_Asiento & "][Tipo Asiento=" & Tipo_Asiento & "][Subcuenta=" & Sub_Cta & "][Importe=" & Importe & "]")
            Else
                sbERRORES(lsTablasSiconta(iMoviSiconta), "Graba Asiento", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR("Graba Asiento", ex.ToString)
        End Try

    End Sub

    'Private Sub sBleer_Numerador() 'Pasado a "modConexionSiconta" (21/12/2020)

    '    vNumeroAsiento = ""

    '    Try

    '        lsTablasSiconta(iNumSiconta).GetEqual("Codigo='1'")
    '        If lsTablasSiconta(iNumSiconta).Status = 0 Then
    '            vNumeroAsiento = Format(lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento").ToString.Trim + 1, "000000") : lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento") = vNumeroAsiento

    '            lsTablasSiconta(iNumSiconta).Update()

    '            If lsTablasSiconta(iNumSiconta).Status <> 0 Then
    '                sbERRORES(lsTablasSiconta(iNumSiconta), "Actualiza Numerador", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '                Exit Sub
    '            End If
    '        Else
    '            MsgBox("No existe Numerador de Asientos en SicontaPYME.", MsgBoxStyle.Exclamation)
    '            Me.Close()
    '        End If

    '    Catch ex As Exception
    '        sbOnERROR(Name, ex.ToString)
    '    End Try
    'End Sub

    Private Sub sbCalcula_Pase()
        Dim vSQL As String
        Dim vSqlFacturas As String = ""
        Dim vSqlAbonos As String = ""

        aNum(0).Text = ""

        Try

            fnAbreTablaAux(iAux1, Icobros, Me.Name)
            'vSqlFacturas = "(select isnull(SUM(Importe_Cobro),0)  FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha_Cobro>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Cobro <='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "' and (Tipo_Ftra='F' OR Tipo_Ftra='T' or Tipo_Ftra='E') and Cobro_Remesa='False') as TotaFactura"
            'vSqlAbonos = "(select isnull(SUM(Importe_Cobro),0)  FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha_Cobro>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Cobro <='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "' and (Tipo_Ftra='A' OR Tipo_Ftra='K') and Cobro_Remesa='False') as TotaAbonos"
            vSqlFacturas = "(select isnull(SUM(Importe_Cobro),0)  FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha_Cobro>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Cobro <='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "' and (Tipo_Ftra='F' OR Tipo_Ftra='T' or Tipo_Ftra='E')) as TotaFactura"
            vSqlAbonos = "(select isnull(SUM(Importe_Cobro),0)  FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha_Cobro>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Cobro <='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "' and (Tipo_Ftra='A' OR Tipo_Ftra='K')) as TotaAbonos"

            vSQL = "SELECT " & vSqlFacturas & "," & vSqlAbonos

            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False
                aNum(0).Value = lsTablas(iAux1).Lector("TotaFactura") - lsTablas(iAux1).Lector("TotaAbonos")
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
    End Sub

#End Region

End Class
