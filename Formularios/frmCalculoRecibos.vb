Public Class frmCalculoRecibos

#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    

    Dim vNumeradorF As String = "" 'ultima girada
    Dim vNumeradorA As String = "" 'ultimo abono girado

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

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        Try

            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'serie                
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        Try

            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'serie
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    If aAlf(vIndice).Text = "000" Then aAlf(vIndice).Text = "001"

                    If aAlf(vIndice).FocoSiguiente = btnOpciones_01.hWnd Then Exit Sub

                    sbLeerNumerador()

                Case Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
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
                Case 0 'calcular
                    sbCalcularRecibos()

                    pnInfo.Visible = False
                    Cursor = Cursors.Default
                    Application.DoEvents()

                    sbGrabarAccionUsuario(Name, "Calculo de Giros y Recibos finalizado.", vCodOper, "[Serie=" & aAlf(0).Text & "][UltFacEmitida=" & aAlf(1).Text & "][UltFacGirada=" & aAlf(2).Text & "][UltAbonoEmitido=" & aAlf(3).Text & "][UltAbonoGirado=" & aAlf(4).Text & "]")

                    MsgBox("Calculo de Giros y Recibos finalizado.", MsgBoxStyle.Information)

                    pnInfo.Text = ""

                    aAlf(0).Focus()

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
            lsTablas(iNDocE).DesBloquearRegistro()
            sbEliminar_Manejadores_Eventos()
            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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


    Private Function fnGrabarRecibo(pNumeroRecibo As String, pFecha As String, pTotalImporte As Double, pCliente As String, pFormaPago As String, pDia1 As Short, pDia2 As Short, pDia3 As Short) As Boolean
        Dim vTipoGiro As String = "C" 'C=Contado / R=Recibo / G=Giro        
        Dim vVencimientos As New SicoClasesNET2013.clsVencimientos
        Dim vTipoFac As String = pNumeroRecibo.Substring(0, 1) 'A=Abono / F=Factura
        Dim vNum_Giro As String = pNumeroRecibo.Substring(1, 9) 'Serie+NumeroFactura
        Dim vSQLGiro As String = ""

        fnGrabarRecibo = False

        Try

            If pFormaPago <> "FC" Then
                sbCalculoVencimientos(pFecha, pTotalImporte, pDia1, pDia2, pDia3, pFormaPago, vVencimientos)
                vTipoGiro = vVencimientos.TipoVto
            End If

            '---- eliminar los recibos existentes del numero a guardar --------------------------
            If lsTablas(iGiros).Ejecuta_SQL_Conexion("delete FROM " & lsTablas(iGiros).Tabla_Parseada & " where documento='" & vTipoFac & "' and año='" & vAnoCurso & "' and numero_Giro>='" & vNum_Giro & "/01' and numero_Giro<='" & vNum_Giro & "/12'") = False Then
                sbERRORES(lsTablas(iGiros), Name, "[pNumeroRecibo=" & pNumeroRecibo.Substring(0, 10) & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                MsgBox("No se ha podido grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & "Se produjo un error al eliminar recibos existentes." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            End If
            '------------------------------------------------------------------------------------

            If vVencimientos.NumVtos = 0 Then
                vSQLGiro = "INSERT INTO " & lsTablas(iGiros).Tabla_Parseada & " (Documento," &
                                                                                "Numero_Giro," &
                                                                                "LetraSerie," &
                                                                                "Cliente," &
                                                                                "TipoDoc," &
                                                                                "Fecha_Expedi," &
                                                                                "Fecha_Vto," &
                                                                                "Importe," &
                                                                                "Codigo_Banco," &
                                                                                "Fecha_Remesa," &
                                                                                "Forma_Pago," &
                                                                                "Num_Remesa," &
                                                                                "PasadoConta," &
                                                                                "Año)" &
                                                                        " VALUES('" & pNumeroRecibo.Substring(0, 1) & "'," & 'tipo documento
                                                                                "'" & pNumeroRecibo.Substring(1, 9) & "/01'," & 'numero giro
                                                                                "'" & pNumeroRecibo.Substring(10, 1) & "'," & 'letra serie
                                                                                "'" & pCliente & "'," &
                                                                                "'" & vTipoGiro & "'," &
                                                                                "'" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & "'," &
                                                                                "'0'," & 'fecha vto
                                                                                "'" & Replace(pTotalImporte, ",", ".") & "'," &
                                                                                "''," & 'codigo_banco
                                                                                "'0'," & 'fecha_remesa
                                                                                "'" & pFormaPago & "'," &
                                                                                "''," &'num remesa
                                                                                "'0'," & 'pasado conta
                                                                                "'" & vAnoCurso & "')"
                If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQLGiro) = False Then
                    sbERRORES(lsTablas(Iresu), Me.Name, "[pNumeroRecibo=" & pNumeroRecibo & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
                    fnGrabarRecibo = False
                Else
                    fnGrabarRecibo = True
                End If
            Else
                For v As Short = 1 To vVencimientos.NumVtos
                    vSQLGiro = "INSERT INTO " & lsTablas(iGiros).Tabla_Parseada & " (Documento," &
                                                                                "Numero_Giro," &
                                                                                "LetraSerie," &
                                                                                "Cliente," &
                                                                                "TipoDoc," &
                                                                                "Fecha_Expedi," &
                                                                                "Fecha_Vto," &
                                                                                "Importe," &
                                                                                "Codigo_Banco," &
                                                                                "Fecha_Remesa," &
                                                                                "Forma_Pago," &
                                                                                "Num_Remesa," &
                                                                                "PasadoConta," &
                                                                                "Año)" &
                                                                        " VALUES('" & pNumeroRecibo.Substring(0, 1) & "'," & 'tipo documento
                                                                                "'" & pNumeroRecibo.Substring(1, 9) & "/" & v.ToString.PadLeft(2, "0") & "'," & 'numero giro
                                                                                "'" & pNumeroRecibo.Substring(10, 1) & "'," & 'letra serie
                                                                                "'" & pCliente & "'," &
                                                                                "'" & vTipoGiro & "'," &
                                                                                "'" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & "'," &
                                                                                "'" & fnValidaFecha(vVencimientos.FechaVto(v), SentidoFecha.F_Grabar) & "'," & 'fecha vto
                                                                                "'" & Replace(vVencimientos.ImpoVto(v), ",", ".") & "'," &
                                                                                "''," & 'codigo_banco
                                                                                "'0'," & 'fecha_remesa
                                                                                "'" & pFormaPago & "'," &
                                                                                "''," &'num remesa
                                                                                "'0'," & 'pasado conta
                                                                                "'" & vAnoCurso & "')"
                    If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQLGiro) = False Then
                        sbERRORES(lsTablas(iGiros), Me.Name, "[pNumeroRecibo=" & pNumeroRecibo & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        MsgBox("Error al grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
                        fnGrabarRecibo = False
                    Else
                        fnGrabarRecibo = True
                    End If
                Next
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            fnGrabarRecibo = False
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbActualizarNumerador()

        Try

            If vNumeradorF = aAlf(2).Text Then vNumeradorF = aAlf(1).Text
            If vNumeradorA = aAlf(4).Text Then vNumeradorA = aAlf(3).Text

            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                lsTablas(iNDocE).Fila("UltNumFGir") = vNumeradorF
                lsTablas(iNDocE).Fila("UltNumDGir") = vNumeradorA
                lsTablas(iNDocE).Update()
                If lsTablas(iNDocE).Status <> 0 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & aAlf(0).Text & "][UltNumFGir=" & vNumeradorF & "][UltNumDGir=" & vNumeradorA & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Serie=" & aAlf(0).Text & "][UltNumFGir=" & vNumeradorF & "][UltNumDGir=" & vNumeradorA & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbActualizarResumenFacturacion(pCliente As String, pFecha As Integer, pFPago As String, pNRecibo As String, pFiltroVenta As String, pFiltroAbono As String, Optional pAgrupados As Boolean = False)
        Dim vFiltro As String = ""
        Dim vSQL As String = ""
        pFiltroVenta = "(" & pFiltroVenta & ")"
        pFiltroAbono = "(" & pFiltroAbono & ")"

        If pAgrupados = False Then 'filtro para actualizar cuando no se agrupan los recibos
            vFiltro = "TipoDoc='" & pNRecibo.Substring(0, 1) & "' and Serie='" & pNRecibo.Substring(1, 3) & "' and Numero='" & pNRecibo.Substring(4, 6) & "'"
        Else 'actualizar recibos agrupados
            vFiltro = "cliente='" & pCliente & "' and fecha=" & pFecha & " and fPago='" & pFPago & "' and (" & pFiltroVenta & " or " & pFiltroAbono & ")"
        End If
        '------------------------------------------------------------------------

        Try

            '========================================================================
            'ACTUALIZAR RESUMEN FACTURACION
            'Grabar el Nº Recibo
            '========================================================================                                
            vSQL = "UPDATE " & lsTablas(Iresu).Tabla_Parseada & " SET [Nrecibo]='" & pNRecibo & "' where " & vFiltro
            If lsTablas(Iresu).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(Iresu), Me.Name, "[pCliente=" & pCliente & "][pFecha=" & pFecha & "][pNRecibo=" & pNRecibo & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                MsgBox("Error al actualizar 'NRecibo' en [ResumenFacturación]." & vbCrLf & vbCrLf & lsTablas(Iresu).ErrorMsg, MsgBoxStyle.Critical)
            End If
            '========================================================================                                

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerNumerador()

        Try

            '============================================================================================
            'LEER NUMERADORES CON AÑO
            '============================================================================================
            If lsTablas(iNDocE).GetEqual("serie='" & aAlf(vIndice).Text & "'") = True Then
                If fnControlBloqueos(iNDocE, "") = True Then Exit Sub
                aAlf(0).Tag = lsTablas(iNDocE).Fila("id").ToString
                aAlf(0).Text = lsTablas(iNDocE).Fila("Serie").ToString
                pnSerie.Text = lsTablas(iNDocE).Fila("Letra").ToString
                aAlf(1).Text = lsTablas(iNDocE).Fila("UltNumF").ToString
                aAlf(2).Text = lsTablas(iNDocE).Fila("UltNumFGir").ToString
                aAlf(3).Text = lsTablas(iNDocE).Fila("UltNumD").ToString
                aAlf(4).Text = lsTablas(iNDocE).Fila("UltNumDGir").ToString
                vNumeradorF = lsTablas(iNDocE).Fila("UltNumFGir").ToString
                vNumeradorA = lsTablas(iNDocE).Fila("UltNumDGir").ToString
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[serie=" & aAlf(vIndice).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Else
                    MsgBox("La serie '" & aAlf(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                    sbPoneBlancos(True)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '============================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Public Sub sbCalcularRecibos()
        Dim vRegCli As DataRow
        Dim vFiltroVenta As String = "TIPODOC='F' and serie='" & aAlf(0).Text & "' and numero>'" & aAlf(2).Text & "' and numero<='" & aAlf(1).Text & "'"
        Dim vFiltroAbono As String = "TIPODOC='A' and serie='" & aAlf(0).Text & "' and numero>'" & aAlf(4).Text & "' and numero<='" & aAlf(3).Text & "'"
        Dim vSQLTotalVentas As String = "isnull((select sum(base1+base2+base3+importeiva1+importeiva2+importeiva3+importerec1+importerec2+importerec3-importeret) FROM " & lsTablas(Iresu).Tabla_Parseada & " WHERE (" & vFiltroVenta & ") AND Cliente=R.Cliente and Fecha=r.Fecha and FPago=r.FPago),0) AS TotalVentas"
        Dim vSQLTotalAbonos As String = "isnull((select sum(base1+base2+base3+importeiva1+importeiva2+importeiva3+importerec1+importerec2+importerec3-importeret) FROM " & lsTablas(Iresu).Tabla_Parseada & " WHERE (" & vFiltroAbono & ") AND Cliente=R.Cliente and Fecha=r.Fecha and FPago=r.FPago),0) AS TotalAbonos"
        Dim vSQL As String = "SELECT COUNT(ID) AS NDocs, cliente, fecha, fpago, " & vSQLTotalVentas & "," & vSQLTotalAbonos & " FROM " & lsTablas(Iresu).Tabla_Parseada & " r WHERE (" & vFiltroVenta & ") or (" & vFiltroAbono & ") group by cliente,fecha,fpago order by cliente,fecha"
        Dim vTipoDoc As String = "" 'F=Factura / A=Abono
        Dim vTotalRecibo As Double = 0
        Dim vAgruparRecibos As Boolean = False
        Dim vDia1 As Short = 0, vDia2 As Short = 0, vDia3 As Short = 0

        Application.DoEvents()
        Cursor = Cursors.WaitCursor
        pnInfo.Visible = True
        Application.DoEvents()

        Try

            fnAbreTablaAux(iAux1, Iresu, Me.Name)
            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False
                pnInfo.Text = "Calculando Giros y Recibos...: " & lsTablas(iAux1).Lector("cliente")
                vAgruparRecibos = False
                vDia1 = 0
                vDia2 = 0
                vDia3 = 0

                '========================================================================
                'LEER DATOS DEL CLIENTE
                '========================================================================                
                If lsTablas(iAux1).Lector("cliente") <> "99999" And lsTablas(iAux1).Lector("FPago") <> "FC" Then
                    vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "CODIGO='" & lsTablas(iAux1).Lector("cliente") & "'")
                    If IsNothing(vRegCli) = False Then
                        vAgruparRecibos = fnLeerCheck(vRegCli("AgruparRecibos"))
                        vDia1 = vRegCli("Dia1Pago")
                        vDia2 = vRegCli("Dia2Pago")
                        vDia3 = vRegCli("Dia3Pago")
                    End If
                End If
                '========================================================================

                If vAgruparRecibos = True Then


                    If lsTablas(iAux1).Lector("TotalVentas") <> 0 Then
                        vTotalRecibo = lsTablas(iAux1).Lector("TotalVentas") - lsTablas(iAux1).Lector("TotalAbonos")
                    Else
                        vTotalRecibo = lsTablas(iAux1).Lector("TotalAbonos")
                    End If

                    Dim vSQLNRecibo As String = "select top 1 tipodoc+Serie+numero+LetraSerie FROM " & lsTablas(Iresu).Tabla_Parseada & " WHERE ((" & vFiltroVenta & ") or (" & vFiltroAbono & ")) and Cliente='" & lsTablas(iAux1).Lector("cliente") & "' and Fecha=" & lsTablas(iAux1).Lector("fecha") & " and FPago='" & lsTablas(iAux1).Lector("fpago") & "'"
                    If vTotalRecibo < 0 Then
                        vSQLNRecibo = vSQLNRecibo & " order by Tipodoc,serie,numero"
                    Else
                        vSQLNRecibo = vSQLNRecibo & " order by Tipodoc DESC,serie,numero"
                    End If

                    Dim vNRecibo As String = ""

                    Try
                        fnAbreTablaAux(iAux3, Iresu, Me.Name)
                        lsTablas(iAux3).Lector_Cargar(vSQLNRecibo)
                        Do Until lsTablas(iAux3).Lector.Read = False
                            vNRecibo = lsTablas(iAux3).Lector(0)
                            Exit Do
                        Loop
                        lsTablas(iAux3).Lector_Cerrar()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.ToString, "[iAux3][vSQLNRecibo=" & vSQLNRecibo & "]")
                    End Try

                    If fnGrabarRecibo(vNRecibo, fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer), vTotalRecibo, lsTablas(iAux1).Lector("cliente"), lsTablas(iAux1).Lector("FPago"), vDia1, vDia2, vDia3) = True Then
                        sbActualizarResumenFacturacion(lsTablas(iAux1).Lector("cliente"), lsTablas(iAux1).Lector("fecha"), lsTablas(iAux1).Lector("FPago"), vNRecibo.Substring(0, 10), vFiltroVenta, vFiltroAbono, True)
                    End If
                Else 'sin agrupar
                    Dim vSQLRecibos As String = "select * from " & lsTablas(Iresu).Tabla_Parseada & " WHERE cliente='" & lsTablas(iAux1).Lector("cliente") & "' and ((" & vFiltroVenta & " and Fecha='" & lsTablas(iAux1).Lector("Fecha") & "') or (" & vFiltroAbono & " and Fecha='" & lsTablas(iAux1).Lector("Fecha") & "'))  order by cliente,fecha"

                    Try
                        fnAbreTablaAux(iAux2, Iresu, Me.Name)
                        lsTablas(iAux2).Lector_Cargar(vSQLRecibos)

                        Do Until lsTablas(iAux2).Lector.Read = False

                            'pnInfo.Text = "Calculando Giros y Recibos...: " & lsTablas(iAux2).Lector("TipoDoc") & "-" & lsTablas(iAux2).Lector("serie") & "/" & lsTablas(iAux2).Lector("numero")
                            'Application.DoEvents()


                            vTotalRecibo = lsTablas(iAux2).Lector("Base1") + lsTablas(iAux2).Lector("Base2") + lsTablas(iAux2).Lector("Base3") + lsTablas(iAux2).Lector("ImporteIVA1") + lsTablas(iAux2).Lector("ImporteIVA2") + lsTablas(iAux2).Lector("ImporteIVA3") + lsTablas(iAux2).Lector("ImporteREC1") + lsTablas(iAux2).Lector("ImporteREC2") + lsTablas(iAux2).Lector("ImporteREC3") - lsTablas(iAux2).Lector("ImporteRet")
                            If fnGrabarRecibo(lsTablas(iAux2).Lector("TipoDoc") & lsTablas(iAux2).Lector("serie") & lsTablas(iAux2).Lector("numero") & lsTablas(iAux2).Lector("LetraSerie"), fnValidaFecha(lsTablas(iAux2).Lector("fecha"), SentidoFecha.F_Leer), vTotalRecibo, lsTablas(iAux2).Lector("cliente"), lsTablas(iAux2).Lector("FPago"), vDia1, vDia2, vDia3) = True Then
                                sbActualizarResumenFacturacion(lsTablas(iAux2).Lector("cliente"), lsTablas(iAux2).Lector("fecha"), lsTablas(iAux2).Lector("FPago"), lsTablas(iAux2).Lector("TipoDoc") & lsTablas(iAux2).Lector("serie") & lsTablas(iAux2).Lector("numero"), vFiltroVenta, vFiltroAbono, False)
                            End If
                        Loop
                        lsTablas(iAux2).Lector_Cerrar()
                    Catch ex As Exception
                        sbOnERROR(Name, ex.ToString, "[iAux2][vSQLRecibos=" & vSQLRecibos & "]")
                    End Try
                End If
            Loop

            lsTablas(iAux1).Lector_Cerrar()

            sbActualizarNumerador() 'actualizar nuemradores de Girados

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
        End Try

    End Sub


    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iNDocE).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            aAlf(0).Tag = ""
            pnSerie.Text = ""
            vNumeradorA = ""
            vNumeradorF = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

#End Region

End Class
