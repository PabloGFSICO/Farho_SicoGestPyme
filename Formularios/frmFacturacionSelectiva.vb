Public Class frmFacturacionSelectiva

#Region "Definiciones"
    Dim peF2Cli As ePermisosEspeciales

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNum As Short = 0 'Columna Nº albaran (B-001-A-000001)
    Dim vCFec As Short = 1 'Fecha
    Dim vCNPed As Short = 2 'Nº Pedido
    Dim vCFPa As Short = 3 'Forma de Pago
    Dim vCImp As Short = 4 'Importe
    Dim vCFac As Short = 5 'Facturar
    Dim vCFac1 As Short = 6
    '================================================    

    Dim vNumeradorF As String = "" 'Numerador facturas
    Dim vNumeradorD As String = "" 'Numerador abonos
    Dim vFPago As String = "" 'Forma de Pago seleccionada
    Dim vTDoc As String = "" 'Tipo documento seleccionado    
    Dim vRegCli As DataRow
    Dim vRegNum As DataRow
    Dim vNumFModificado As Boolean = False 'numerador facturas modificado
    Dim vNumAModificado As Boolean = False 'numerador abonos modificado
    Dim vDestinoEmail As String = ""

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region

#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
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
                        aChk(0).Focus()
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

            Select Case vIndice
                Case 0 'serie                  
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    If aAlf(vIndice).Text = "000" Then aAlf(vIndice).Text = "001"

                    sbLeerNumerador()



                Case 1, 2 'ultima factura emitida, ultimo abono emitido
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")



                Case 3 'Cliente
                    If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    vFPago = ""
                    '---- LEER CLIENTE -----------------------------------------------
                    vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & aAlf(vIndice).Text & "'")
                    If IsNothing(vRegCli) = True Then
                        CGrid.Borra_Grid()
                        aAlf(vIndice).Text = ""
                        pnDesCliente.Text = ""
                        aChk(0).Checked = False
                        aBtn(0).Tag = ""
                        aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                        aBtn(1).Tag = ""
                        aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                        aAlf(3).Focus()
                        Exit Sub
                    Else
                        pnDesCliente.Text = vRegCli("NombreComercial")
                        aChk(0).Checked = vRegCli("Facturas_Email")
                        aBtn(0).Tag = vRegCli("Notas")
                        If aBtn(0).Tag <> "" Then
                            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                        Else
                            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                        End If

                        aBtn(1).Tag = vRegCli("Avisos")
                        If aBtn(1).Tag <> "" Then
                            aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Red
                        Else
                            aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
                        End If
                        vEmailCliente = vRegCli("Email").ToString
                        sbLeerAlbaranes()

                        Grid.Focus()
                        Grid.Col = vCFac
                    End If
                    '-----------------------------------------------------------------
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'seleccionar otro cliente
                    aFec(0).Focus()
                    Exit Sub



                Case 1 'cerrar
                    Close()



                Case 2 'facturar
                    If vTDoc = "" Then
                        MsgBox("Seleccionar los albaranes a facturar.", MsgBoxStyle.Exclamation)
                        Grid.Focus()
                        Exit Sub
                    End If

                    If IsDate(aFec(0).Text) = False Then
                        MsgBox("Introducir la Fecha.", MsgBoxStyle.Exclamation)
                        aFec(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir la Serie.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).Text = "" Then
                        MsgBox("Introducir Ult.Número Factura.", MsgBoxStyle.Exclamation)
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aAlf(2).Text = "" Then
                        MsgBox("Introducir Ult.Número Abono.", MsgBoxStyle.Exclamation)
                        aAlf(2).Focus()
                        Exit Sub
                    End If

                    'If fnCamposObligatoriosOK(Me) = False Then Exit Sub

                    '======================================================================================================
                    'CONTROLAR SI SE MODIFICO EL NUMERADOR
                    '(Si se modifica el numerador solo se permite facturar un cliente y que no sea con 'Factura por Albaran')
                    '======================================================================================================
                    If vNumeradorF <> aAlf(1).Text Then vNumFModificado = True Else vNumFModificado = False
                    If vNumeradorD <> aAlf(2).Text Then vNumAModificado = True Else vNumAModificado = False
                    '======================================================================================================



                    If MsgBox("¿Facturar albaranes seleccionados?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                        aFec(0).Focus()
                        Exit Sub
                    End If



                    '======================================================================================================
                    'COMPROBAR FECHA FACTURACION Y AÑO EN CURSO                    
                    '======================================================================================================
                    If vConfig.SistemaFiscalInternacional = True Then
                        If fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) < vConfig.FechaIniEjercicio Or fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) > vConfig.FechaFinEjercicio Then
                            If MsgBox("La fecha de facturación no corresponde con el ejercicio en curso." & vbCrLf & "¿Es Correcto?", vbYesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then
                                aFec(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Else
                        If Year(aFec(0).Text) <> vAnoCurso Then
                            If MsgBox("La fecha de facturación no corresponde con el ejercicio en curso." & vbCrLf & "¿Es Correcto?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.No Then
                                aFec(0).Focus()
                                Exit Sub
                            End If
                        End If
                    End If
                    '======================================================================================================



                    '=======================================================================================================
                    'INICIAR FACTURACION
                    '=======================================================================================================                    
                    If aChk(0).Checked = False Then 'e-mail
                        If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_FACTURA) = False Then aFec(0).Focus() : Exit Sub
                    End If

                    If fnFacturar() = True Then
                        MsgBox("Facturación finalizada correctamente.", MsgBoxStyle.Information)
                    Else
                        MsgBox("La Facturación no finalizo correctamente.", MsgBoxStyle.Critical)
                    End If
                    '=======================================================================================================



                    '=======================================================================================================
                    'ENVIAR POR EMAIL
                    '=======================================================================================================                    
                    If vFacturas_Email.Count > 0 Then
                        If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                            If vDestinoEmail = "" Then vDestinoEmail = vRegCli("Email")
                            sbEnviarEmail()
                        End If
                    End If
                    '=======================================================================================================

                    vTDoc = ""
                    vFPago = ""
                    aNum(0).Value = 0
                    sbLeerAlbaranes()
                    sbLeerNumerador()
                    Grid.Focus()
                    Grid.Col = vCFac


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
                Case 0, 1 'Notas, Avisos                                  
                    vClavePasa = aAlf(3).Text : vNombrePasa = pnDesCliente.Text
                    vTraspasa = aBtn(vIndice).Tag

                    AbreForm(frmNotas, True, Me)
                    frmNotas.Dispose()

                    '==============================================================================
                    'Comprobar si hay que actualizar Notas o Avisos
                    '==============================================================================
                    If vTraspasa <> aBtn(vIndice).Tag Then
                        aBtn(vIndice).Tag = vTraspasa
                        vTraspasa = ""
                        If lsTablas(iCli).GetEqual("codigo='" & aAlf(3).Text & "'") = True Then
                            lsTablas(iCli).Fila("Notas") = aBtn(0).Tag
                            lsTablas(iCli).Fila("Avisos") = aBtn(1).Tag
                            lsTablas(iCli).Update()

                            If lsTablas(iCli).Status <> 0 Then
                                sbERRORES(lsTablas(iCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                aAlf(3).Focus()
                                Exit Sub
                            Else
                                sbGrabarAccionUsuario(Name, "Notas/Avisos actualizados en registro de " & lsTablas(iCli).Tabla & ".", vCodOper, "[Codigo=" & aAlf(3).Text & "]")
                            End If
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

                    aAlf(3).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Fecha"

    Private Sub Me_aFec_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnGotFocus

        vIndice = aFec.Index(sender)

        Select Case vIndice
            Case 0 'fecha
                sbPoneBlancos(True)
        End Select

    End Sub

    Private Sub Me_aFec_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        Try

            Select Case vIndice
                Case 0 'fecha
                    '---- comprobar año en curso -------
                    If aFec(vIndice).FocoSiguiente <> aAlf(0).hWnd Then Exit Sub
                    If vConfig.SistemaFiscalInternacional = True Then
                        If fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) < vConfig.FechaIniEjercicio Or fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) > vConfig.FechaFinEjercicio Then
                            MsgBox("La fecha del documento no corresponde con el ejercicio en curso.", MsgBoxStyle.Information)
                            aFec(0).Focus()
                            Exit Sub
                        End If
                    Else
                        If Year(aFec(0).Text) <> vAnoCurso Then
                            MsgBox("La fecha del documento no corresponde con el ejercicio en curso.", MsgBoxStyle.Information)
                            aFec(0).Focus()
                            Exit Sub
                        End If
                    End If

                    '-----------------------------------
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)
        If fnCamposObligatoriosOK(Me, aFec(vIndice).hWnd, aFec(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            Me.Tag = "CERRAR"
            lsTablas(iNDocE).DesBloquearRegistro()
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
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

            sbMirarPermisosEspeciales() 'lopd

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            sbQuitarInfo()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        If Grid.Row <= 0 Then Exit Sub

        Try
            If Grid(Grid.Row, vCNum) = "" Then Exit Sub

            If Grid.Col = vCFac Then
                sbClickFacturar(Grid.Row)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grid.Row=" & Grid.Row & "] - " & ex.ToString)
        End Try

    End Sub

    Private Sub Grid_KeyDown(sender As Object, e As KeyEventArgs) Handles Grid.KeyDown

        If Grid.Row <= 0 Then Exit Sub

        If Grid(Grid.Row, vCNum) = "" Then Exit Sub

        If e.KeyCode = 32 Then
            sbClickFacturar(Grid.Row)
        End If

    End Sub

    Private Sub Grid_CellButtonClick(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RowColEventArgs) Handles Grid.CellButtonClick

        Try
            If Grid(Grid.Row, vCNum) = "" Then Exit Sub

            vIdxTablaBusca = iFPa

            Application.DoEvents()

            Cursor = Cursors.WaitCursor
            AbreForm(frmBusquedaSQL, True)
            frmBusquedaSQL.Dispose()
            Cursor = Cursors.Default

            If vTraspasa <> "" Then
                CGrid.Text(Grid.Row, vCFPa) = vTraspasa & "-" & lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla_Parseada, "Nombre", "codigo='" & vTraspasa & "'")

                If lsTablas(Icab).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET [FPago]='" & vTraspasa & "' WHERE TipoDoc='" & CGrid.Text(Grid.Row, vCNum).ToString.Substring(0, 1) & "' and serie='" & CGrid.Text(Grid.Row, vCNum).ToString.Substring(2, 3) & "' and numero='" & CGrid.Text(Grid.Row, vCNum).ToString.Substring(8, 6) & "'") = False Then
                    MsgBox("Error al actualizar la Forma de Pago del albarán '" & CGrid.Text(Grid.Row, vCNum) & "'." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                End If

                vTraspasa = ""
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Grid.Focus()

    End Sub

    Private Sub Grid_BeforeEdit(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RowColEventArgs) Handles Grid.BeforeEdit

        If e.Col <> 3 Then
            e.Cancel = True
        End If

        If e.Col = 3 Then
            Grid.EditSelLength = 2
        End If

    End Sub

#End Region

    '==================================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'DEVUELVE 'TRUE' SI FINALIZO EL PROCESO
    Private Function fnFacturar() As Boolean
        Dim vRegCli As DataRow
        Dim vFacturarA As String = ""
        Dim vNomCliente As String = ""
        Dim vFiltro As String = ""

        sbGrabarAccionUsuario(Me.Name, "Inicio de Facturación Selectiva", vCodOper, "[FechaFac=" & aFec(0).Text & "][Serie=" & aAlf(0).Text & "][UltimaEmitida=" & aAlf(1).Text & "][UltimoAbono=" & aAlf(2).Text & "][Cliente=" & aAlf(3).Text & "]")

        fnFacturar = False

        Try

            '==========================================================================================
            'CREAR FILTRO
            '==========================================================================================            
            vFiltro = "facturado<>'S' and TipoDoc='" & vTDoc & "' and numero>'0' and cliente='" & aAlf(3).Text & "'" 'numero>'0' --> Para ignorar los documentos en curso (_000001)

            '---- Filtro de albaranes seleccionados ------------
            Dim vFiltroAlbaranes As String = ""

            For f As Short = 1 To Grid.Rows - 1
                If CGrid.Text(f, vCFac1) = "1" Then 'albaran seleccionado
                    If vFiltroAlbaranes <> "" Then vFiltroAlbaranes = vFiltroAlbaranes & " or "
                    vFiltroAlbaranes = vFiltroAlbaranes & "(serie='" & CGrid.Text(f, vCNum).ToString.Substring(2, 3) & "' and numero='" & CGrid.Text(f, vCNum).ToString.Substring(8, 6) & "')"
                End If
            Next
            '---------------------------------------------------

            vFiltro = vFiltro & " and (" & vFiltroAlbaranes & ")"
            '==========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



        '==========================================================================================
        'CREAR SUB CONSULTAS
        '==========================================================================================
        Dim vFiltroSub As String = vFiltro.Replace("c.", "")
        '---- VENTAS ---------------------------------
        'Importe Neto (Ventas)
        Dim vSQLImpNetoVen As String = "isnull((select sum(TotalNeto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpNetoVen"
        'Importe Dto (Ventas)
        Dim vSQLImpDtoVen As String = "isnull((select sum(ImporteDto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpDtoVen"
        'Importe Portes (Ventas)
        Dim vSQLImpPortesVen As String = "isnull((select sum(Portes) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpPortesVen"
        'Importe de Base1 (Ventas)
        Dim vSQLBase1Ven As String = "isnull((select sum(Base1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as Base1Ven"
        'Importe de IVA1 (Ventas)
        Dim vSQLImpIVA1Ven As String = "isnull((select sum(ImporteIVA1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpIVA1Ven"
        'Importe de REC1 (Ventas)
        Dim vSQLImpRec1Ven As String = "isnull((select sum(ImporteRec1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpRec1Ven"
        'Importe de Base2 (Ventas)
        Dim vSQLBase2Ven As String = "isnull((select sum(Base2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as Base2Ven"
        'Importe de IVA2 (Ventas)
        Dim vSQLImpIVA2Ven As String = "isnull((select sum(ImporteIVA2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpIVA2Ven"
        'Importe de REC2 (Ventas)
        Dim vSQLImpRec2Ven As String = "isnull((select sum(ImporteRec2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpRec2Ven"
        'Importe de Base3 (Ventas)
        Dim vSQLBase3Ven As String = "isnull((select sum(Base3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as Base3Ven"
        'Importe de IVA3 (Ventas)
        Dim vSQLImpIVA3Ven As String = "isnull((select sum(ImporteIVA3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpIVA3Ven"
        'Importe de REC3 (Ventas)
        Dim vSQLImpRec3Ven As String = "isnull((select sum(ImporteRec3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpRec3Ven"
        'Importe de Retención (Ventas)
        Dim vSQLImpRetVen As String = "isnull((select sum(ImporteRet) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpRetVen"
        'Importe de Reciclado (Ventas)
        Dim vSQLImpReciVen As String = "isnull((select sum(Impo_Reclica) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpReciVen"
        'Importe de Acumulados (Ventas)
        Dim vSQLImpAcuVen As String = "isnull((select sum(Impo_Acumula) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & "),0) as ImpAcuVen"
        '---------------------------------------------

        '%IVA1
        Dim vSQLIVA1 As String = "isnull((select distinct top 1 iva1 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & " and Base1<>0),0) as '%IVA1'"
        '%REC1
        Dim vSQLRec1 As String = "isnull((select distinct top 1 Rec1 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & " and Base1<>0),0) as '%Rec1'"
        '%IVA2
        Dim vSQLIVA2 As String = "isnull((select distinct top 1 iva2 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & " and Base2<>0),0) as '%IVA2'"
        '%REC2
        Dim vSQLRec2 As String = "isnull((select distinct top 1 Rec2 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & " and Base2<>0),0) as '%Rec2'"
        '%IVA3
        Dim vSQLIVA3 As String = "isnull((select distinct top 1 iva3 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & " and Base3<>0),0) as '%IVA3'"
        '%REC3
        Dim vSQLRec3 As String = "isnull((select distinct top 1 Rec3 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & " and Base3<>0),0) as '%Rec3'"

        '==========================================================================================

        'Dim vSQL As String = "SELECT cliente," & vSQLImpNetoVen & "," & vSQLImpDtoVen & "," & vSQLImpPortesVen & "," & vSQLBase1Ven & "," & vSQLImpIVA1Ven & "," & vSQLImpRec1Ven & "," & vSQLBase2Ven & "," & vSQLImpIVA2Ven & "," & vSQLImpRec2Ven & "," & vSQLBase3Ven & "," & vSQLImpIVA3Ven & "," & vSQLImpRec3Ven & "," & vSQLImpRetVen & "," & vSQLImpReciVen & "," & vSQLImpAcuVen & "," & vSQLIVA1 & ", " & vSQLRec1 & ", " & vSQLIVA2 & ", " & vSQLRec2 & ", " & vSQLIVA3 & ", " & vSQLRec3 & " FROM " & lsTablas(Icab).Tabla_Parseada & " where "
        Dim vSQL As String = "SELECT cliente,Pais,UsarIvaPais," & vSQLImpNetoVen & "," & vSQLImpDtoVen & "," & vSQLImpPortesVen & "," & vSQLBase1Ven & "," & vSQLImpIVA1Ven & "," & vSQLImpRec1Ven & "," & vSQLBase2Ven & "," & vSQLImpIVA2Ven & "," & vSQLImpRec2Ven & "," & vSQLBase3Ven & "," & vSQLImpIVA3Ven & "," & vSQLImpRec3Ven & "," & vSQLImpRetVen & "," & vSQLImpReciVen & "," & vSQLImpAcuVen & "," & vSQLIVA1 & ", " & vSQLRec1 & ", " & vSQLIVA2 & ", " & vSQLRec2 & ", " & vSQLIVA3 & ", " & vSQLRec3 & " FROM " & lsTablas(Icab).Tabla_Parseada & " where "
        vSQL = vSQL & vFiltro & " GROUP BY cliente,Pais,UsarIvaPais"

        Try

            sbPonerInfo()

            '---- Vaciar la lista de facturas a imprimir -----
            'Do Until vFacturas_Imprimir.Count = 0
            '    vFacturas_Imprimir.Remove(0)
            'Loop

            If vFacturas_Imprimir.Count > 0 Then
                vFacturas_Imprimir.RemoveRange(0, vFacturas_Imprimir.Count)
            End If
            '-------------------------------------------------

            '---- Vaciar la lista de facturas a envivar por email -----
            'Do Until vFacturas_Imprimir.Count
            '    vFacturas_Email.Remove(0)
            'Loop

            If vFacturas_Email.Count > 0 Then
                vFacturas_Email.RemoveRange(0, vFacturas_Email.Count)
            End If
            '----------------------------------------------------------

            '================================================================================== 'd2-232
            'COPROBAR SI HAY QUE ACTUALIZAR NUMERADOR 
            '==================================================================================
            If vTDoc = "A" Then 'abonos
                If vNumAModificado = True Then
                    vNumeradorD = (aAlf(2).Text + 1).ToString.PadLeft(6, "0")  'numerador de abonos
                Else
                    sbActualizarNumerador() 'actualizar numerador
                End If
            Else 'B 
                If vNumFModificado = True Then
                    vNumeradorF = (aAlf(1).Text + 1).ToString.PadLeft(6, "0")  'numerador de facturas
                Else
                    sbActualizarNumerador() 'actualizar numerador
                End If
            End If
            '==================================================================================

            fnAbreTablaAux(iAux1, Icab, Me.Name)
            lsTablas(iAux1).Lector_Cargar(vSQL) 'clientes que cumplen todos los filtros para facturar

            Do Until lsTablas(iAux1).Lector.Read = False
                pnProgreso.Text = "Facturando Cliente..." & vbCrLf & vbCrLf & lsTablas(iAux1).Lector("cliente")

                Application.DoEvents()

                vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & lsTablas(iAux1).Lector("Cliente") & "'")

                If IsNothing(vRegCli) = True Then
                    vFacturarA = aAlf(3).Text
                    vNomCliente = pnDesCliente.Text
                    vDestinoEmail = ""
                Else
                    vFacturarA = IIf(vRegCli("FacturarA") = "", vRegCli("codigo"), vRegCli("FacturarA"))
                    vNomCliente = vRegCli("NombreComercial")
                    vDestinoEmail = vRegCli("Email")
                End If

                '==================================================================================
                'FACTURAR
                '==================================================================================
                '---- comprobar si ya existe factura con ese número -----------------------
                vRegNum = lsTablas(IResu).LeerRegistro_GetRow(lsTablas(IResu).Tabla, "TipoDoc='" & IIf(vTDoc = "A", "A", "F") & "' AND serie='" & aAlf(0).Text & "' AND Numero='" & IIf(vTDoc = "A", vNumeradorD, vNumeradorF) & "'")
                If IsNothing(vRegNum) = False Then
                    MsgBox("No se puede continuar con la facturación." & vbCrLf & "Ya existe una factura con el número '" & IIf(vTDoc = "A", "A", "F") & "-" & aAlf(0).Text & "-" & pnSerie.Text & "/" & IIf(vTDoc = "A", vNumeradorD, vNumeradorF) & "'.", MsgBoxStyle.Exclamation)
                    Exit Do
                End If
                '---------------------------------------------------------------------------

                '---- Actualizar cabecera de albaranes del cliente -------------------------
                Dim vSQLAlbaranes As String = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Facturado='S',Factura='" & IIf(vTDoc = "A", "A", "F") & "',SerieFac='" & aAlf(0).Text & "',Letra_SerieFac='" & pnSerie.Text & "',NFactura='" & IIf(vTDoc = "A", vNumeradorD, vNumeradorF) & "',FechaFactura='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' WHERE " & vFiltro

                Try
                    If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQLAlbaranes) = False Then
                        sbERRORES(lsTablas(Icab), Me.Name, "[Cliente=" & lsTablas(iAux1).Lector("cliente") & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        MsgBox("Error al facturar albaranes del cliente '" & lsTablas(iAux1).Lector("cliente") & "'." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                    Else
                        sbGrabarResumenFacturacion(vRegCli, IIf(vTDoc = "A", "A", "F"), IIf(vTDoc = "A", vNumeradorD, vNumeradorF), lsTablas(iAux1).Lector("ImpNetoVen"), lsTablas(iAux1).Lector("ImpDtoVen"), lsTablas(iAux1).Lector("ImpPortesVen"), lsTablas(iAux1).Lector("Base1Ven"), lsTablas(iAux1).Lector("ImpIVA1Ven"), lsTablas(iAux1).Lector("ImpRec1Ven"), lsTablas(iAux1).Lector("Base2Ven"), lsTablas(iAux1).Lector("ImpIVA2Ven"), lsTablas(iAux1).Lector("ImpRec2Ven"), lsTablas(iAux1).Lector("Base3Ven"), lsTablas(iAux1).Lector("ImpIVA3Ven"), lsTablas(iAux1).Lector("ImpRec3Ven"), lsTablas(iAux1).Lector("ImpRetVen"), lsTablas(iAux1).Lector("ImpReciVen"), lsTablas(iAux1).Lector("ImpAcuVen")) 'Grabar Resumen Facturacion                            
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Actualizando cabecera albaranes][vSQLAlbaranes=" & vSQLAlbaranes & "] - " & ex.ToString)
                End Try
                '---------------------------------------------------------------------------
                '==================================================================================
            Loop

            fnFacturar = True

            sbImprimirFacturas()

            sbCrearArchivoDocumental(IIf(vTDoc = "A", "A", "F"), aAlf(0).Text, IIf(vTDoc = "A", vNumeradorD, vNumeradorF), aFec(0).Text, vFacturarA, vNomCliente)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

Fin:
        sbQuitarInfo()
        lsTablas(Icab).Lector_Cerrar()

        sbGrabarAccionUsuario(Name, "Fin de Facturación Selectiva", vCodOper, "[FechaFac=" & aFec(0).Text & "][Serie=" & aAlf(0).Text & "][UltimaEmitida=" & aAlf(1).Text & "][UltimoAbono=" & aAlf(2).Text & "][Cliente=" & aAlf(3).Text & "]")

    End Function

#End Region

#Region "Procedimientos"
    Private Sub sbActualizarNumerador()

        Try

            '---- SI SE MODIFICO EL NUMERADOR NO ACTUALIZAR ------------------            
            If vTDoc = "A" Then
                If vNumAModificado = True Then Exit Sub
            Else 'F
                If vNumFModificado = True Then Exit Sub
            End If
            '-----------------------------------------------------------------


            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                '---- ESPERAR MIENTRAS ESTE EL NUMERADOR BLOQUEADO ---------------
                Do Until fnControlBloqueos(iNDocE, lsTablas(iNDocE).Fila("Id")) = False
                    'bloqueo
                Loop

                Select Case vTDoc
                    Case "A"
                        vNumeradorD = (lsTablas(iNDocE).Fila("UltNumD") + 1).ToString.PadLeft(6, "0")

                        '=============================================================================================
                        'Comprobar si existe documento con el nuevo numerador 
                        '=============================================================================================
                        Do Until lsTablas(Icab).GetEqual("Factura='" & vTDoc & "' AND SerieFac='" & aAlf(0).Text & "' AND NFactura=" & vNumeradorD) = False
                            vNumeradorD = (vNumeradorD + 1).ToString.PadLeft(6, "0")
                        Loop
                        '=============================================================================================

                        lsTablas(iNDocE).Fila("UltNumD") = vNumeradorD



                    Case Else 'F
                        vNumeradorF = (lsTablas(iNDocE).Fila("UltNumF") + 1).ToString.PadLeft(6, "0")

                        '=============================================================================================
                        'Comprobar si existe documento con el nuevo numerador 
                        '=============================================================================================
                        Do Until lsTablas(Icab).GetEqual("Factura='" & IIf(vTDoc = "A", "A", "F") & "' AND SerieFac='" & aAlf(0).Text & "' AND NFactura=" & vNumeradorF) = False
                            vNumeradorF = (vNumeradorF + 1).ToString.PadLeft(6, "0")
                        Loop
                        '=============================================================================================

                        lsTablas(iNDocE).Fila("UltNumF") = vNumeradorF
                End Select
                '--------------------------------------------------

                lsTablas(iNDocE).Update()
                If lsTablas(iNDocE).Status <> 0 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[vTDoc=" & vTDoc & "][Serie=" & aAlf(0).Text & "][vNumeradorF=" & vNumeradorF & "][vNumeradorD=" & vNumeradorD & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[vTDoc=" & vTDoc & "][Serie=" & aAlf(0).Text & "][vNumeradorF=" & vNumeradorF & "][vNumeradorD=" & vNumeradorD & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub


    Private Sub sbClickFacturar(pFila As Short)

        Try

            If CGrid.Text(pFila, vCFac) = "1" Then
                CGrid.Text(pFila, vCFac) = "0"
                CGrid.Text(pFila, vCFac1) = "0"
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCFac) = imageList1.Images(0)
                aNum(0).Value = aNum(0).Value - CGrid.Value(pFila, vCImp)
                If Grid.FindRow("1", 1, vCFac1, False) < 0 Then
                    vFPago = ""
                    vTDoc = ""
                    aNum(0).Value = 0
                End If
            Else
                '---- comprobar la Forma de Pago y Tipo Documento seleccionados --------
                If vFPago <> "" And vFPago <> CGrid.Text(pFila, vCFPa).ToString.Substring(0, 2) Then
                    MsgBox("No se pueden seleccionar Albaranes con diferente Forma de Pago.", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If

                If vTDoc <> "" And vTDoc <> CGrid.Text(pFila, vCNum).ToString.Substring(0, 1) Then
                    MsgBox("No se pueden seleccionar Albaranes de diferente Tipo.", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If
                '------------------------------------------------------------------------
                CGrid.Text(pFila, vCFac) = "1"
                CGrid.Text(pFila, vCFac1) = "1"
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCFac) = imageList1.Images(1)
                aNum(0).Value = aNum(0).Value + CGrid.Value(pFila, vCImp)
                If vFPago = "" Then
                    vFPago = CGrid.Text(pFila, vCFPa).ToString.Substring(0, 2)
                    vTDoc = CGrid.Text(pFila, vCNum).ToString.Substring(0, 1)
                End If
            End If

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try

            sbInicializacionGrid(CGrid)

            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                     0       1       2           3          4        5    
            CGrid.Titulos = "Nº Albaran|Fecha|Nº Pedido|Forma de Pago|Importe|Facturar"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5
            CGrid.NumCar = "014010030049010001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "000000000200"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                012345
            CGrid.Alinear = "220012"
            CGrid.AlinearCab = "222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  012345
            CGrid.TipoCampo = "AAAANC"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 7
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()

            Grid.ExtendLastCol = False
            Grid.ScrollBars = ScrollBars.Vertical

            CGrid.ListaDeImagenes(vCFac, imageList1)

            aNum(0).Value = 0
            aNum(0).Left = Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpLeft, 0, vCFac) - aNum(0).Width
            Label70.Left = aNum(0).Left - Label70.Width


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionFree 'Bookmar por Linea
            Grid.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Light 'No Muestra el foco en la celda
            Grid.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
            'Grid.ScrollBars = ScrollBars.Vertical
            Grid.set_ColComboList(vCFPa, "...")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCrearArchivoDocumental(pTipo As String, pSerie As String, pNumero As String, pFechaFactura As String, pCodigoCliente As String, pNombreCliente As String)
        Dim vDocudocumental As String = ""
        Dim vTitudocumental As String = ""
        Dim print As New Informes.Impresos.clsImprimir()

        Try

            If vRutaArchivoDocumental.ArchivoDocumental.Trim = "" Then
                MsgBox("No hay ruta configurada para el archivo documental.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_EMAIL) = True Then
                '---- inicializar impreso -------------------
                Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
                sbCargaTablaImpresos()

                print.Inicializar() '-INICIALIZAR EL OBJETO
                print.Impresora = vIMPRESORA_Seleccionada

                If vConfig.ImprimirAlbaranA5 = True Then
                    '#aki#
                Else
                    print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
                End If
                '---------------------------------------------
            End If

            sbImprimirFactura(print, pTipo, pSerie, pNumero, False, False, 1)

            '---- Comprobar si ya esta generado el archivo -------------------------
            Dim vTiempoDoc As Short = 0
            Do Until IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = True Or vTiempoDoc = 20
                Threading.Thread.Sleep(1000)
                vTiempoDoc = vTiempoDoc + 1
            Loop

            If IO.File.Exists(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") = False Then
                sbGrabarSicoLog(Name, "Error al generar el archivo documental de la factura '" & pTipo & "-" & pSerie & "-" & pnSerie.Text & "/" & pNumero & "'")
                MsgBox("Error al generar el archivo documental de la factura '" & pTipo & "-" & pSerie & "-" & pnSerie.Text & "/" & pNumero & "'", MsgBoxStyle.Critical)
                Exit Sub
            End If
            '-----------------------------------------------------------------------

            Try
                vArchDocu.GrabarArchivoDocumental(vArchDocu.NombreArchivoVentas(vArchivosTenmporales & "\" & vNombreDoc & ".pdf", pFechaFactura, pTipo, pSerie, pNumero, pCodigoCliente), vArchDocu.eTipoCarpeta.Ventas)
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Grabar Archivo documental] - " & ex.ToString)
            End Try

            Threading.Thread.Sleep(500)

            IO.File.Delete(vArchivosTenmporales & "\" & vNombreDoc & ".pdf") 'eliminar archivo temporal

            If pTipo = "A" Then
                vDocudocumental = "FD"
                vTitudocumental = "Factura Rectificativa"
            Else
                vDocudocumental = "FE"
                vTitudocumental = "Factura Crédito"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        print = Nothing

    End Sub

    Private Sub sbEnviarEmail()
        Dim vFactura() As String
        Dim print As New Informes.Impresos.clsImprimir()

        Try

            '---- inicializar impreso -------------------
            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            print.Inicializar() '-INICIALIZAR EL OBJETO
            print.Impresora = vIMPRESORA_Seleccionada

            If vConfig.ImprimirAlbaranA5 = True Then
                '#aki#
            Else
                print.CargaImpreso(strDocumentos.DOC_FACTURA_EMAIL, False)
            End If
            '---------------------------------------------            

            vFactura = vFacturas_Email(0).Split("|") '(TipoDocumento|Serie|Letra|Numero|NombreCliente|Emails|CodCliente|Fecha Factura)
            sbImprimirFactura(print, vFactura(0), vFactura(1), vFactura(3), False, False, 1)

            print = Nothing

            With vRegInternet
                .Para = vDestinoEmail
                .Asunto = vCorreo.DatosEnvioFacturas.Asunto

                If vCorreo.DatosEnvioFacturas.NumeroEnAsunto = True Then
                    .Asunto = .Asunto & vFactura(0) & "-" & vFactura(1) & "-" & vFactura(2) & "/" & vFactura(3)
                End If
                .CC = ""
                .CCO = ""
                .Mensaje = vCorreo.DatosEnvioFacturas.Mensaje
                .Adjuntar = vNombreDoc & ".pdf"
            End With

            vIdxTablaBusca = iCli 'indice de tabla para la busqueda de destinatarios
            vEnvioEmail = "C"

            AbreForm(frmEnvioEmail, True, Me)
            frmEnvioEmail.Dispose()

            If vTraspasa = "OK" Then 'enviado correctamente
                vTraspasa = ""
                sbGrabarEnvioEmail("F", vFactura(0) & "-" & vFactura(1) & "-" & vFactura(2) & "/" & vFactura(3), vFactura(6), vRegInternet.Para, vRegInternet.CC, vRegInternet.CCO)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        print = Nothing

    End Sub

    Private Sub sbGrabarResumenFacturacion(pRegCli As DataRow, pTipoDoc As String, pNumero As String, pImpNeto As Double, pImpDto As Double, pImpPortes As Double, pBase1 As Double, pImpIVA1 As Double, pImpRec1 As Double, pBase2 As Double, pImpIVA2 As Double, pImpRec2 As Double, pBase3 As Double, pImpIVA3 As Double, pImpRec3 As Double, pImpRet As Double, pImpReciclaje As Double, pImpAcumulado As Double)

        Dim vImpoiva1 As Double = 0
        Dim vImpoiva2 As Double = 0
        Dim vImpoiva3 As Double = 0

        Dim vImpoRec1 As Double = 0
        Dim vImpoRec2 As Double = 0
        Dim vImpoRec3 As Double = 0

        If pBase1 <> 0 Then
            vImpoiva1 = (pBase1 * lsTablas(iAux1).Lector("%IVA1")) / 100
            pImpIVA1 = fnCalculoDecimales(vImpoiva1, 2)
            If pImpRec1 <> 0 Then
                vImpoRec1 = (pBase1 * lsTablas(iAux1).Lector("%Rec1")) / 100
                pImpRec1 = fnCalculoDecimales(vImpoRec1, 2)
            End If
        End If

        If pBase2 <> 0 Then
            vImpoiva2 = (pBase2 * lsTablas(iAux1).Lector("%IVA2")) / 100
            pImpIVA2 = fnCalculoDecimales(vImpoiva2, 2)
            If pImpRec2 <> 0 Then
                vImpoRec2 = (pBase2 * lsTablas(iAux1).Lector("%Rec2")) / 100
                pImpRec2 = fnCalculoDecimales(vImpoRec2, 2)
            End If
        End If

        If pBase3 <> 0 Then
            vImpoiva3 = (pBase3 * lsTablas(iAux1).Lector("%IVA3")) / 100
            pImpIVA3 = fnCalculoDecimales(vImpoiva3, 2)
            If pImpRec3 <> 0 Then
                vImpoRec3 = (pBase3 * lsTablas(iAux1).Lector("%Rec3")) / 100
                pImpRec3 = fnCalculoDecimales(vImpoRec3, 2)
            End If
        End If



        ' **********************************
        ' Mod 26/02/2020. Esto es porque si no tenia Iva, Los debitos los graba com importe 0
        'Dim vTotalFac As Double = fnCalculoDecimales(pBase1 + pImpIVA1 + pImpRec1 + pBase2 + pImpIVA2 + pImpRec2 + pBase3 + pImpIVA3 + pImpRec3 - pImpRet, 2)
        Dim vTotalFac As Double = 0

        If pBase1 + pBase2 + pBase3 <> 0 Then
            vTotalFac = fnCalculoDecimales(pBase1 + pImpIVA1 + pImpRec1 + pBase2 + pImpIVA2 + pImpRec2 + pBase3 + pImpIVA3 + pImpRec3 - pImpRet, 2)
        Else
            vTotalFac = fnCalculoDecimales(pImpNeto + pImpPortes + pImpReciclaje + pImpAcumulado - pImpDto - pImpRet, 2)
        End If
        ' **********************************



        '======================================================================================================================
        'OBTENER CODIGO DE CLIENTE A FACTURAR
        '======================================================================================================================
        Dim vFacturarA As String = IIf(pRegCli("FacturarA") = "", pRegCli("codigo"), pRegCli("FacturarA")) 'código de cliente a facturar
        Dim vNombreCli As String = pRegCli("NombreComercial")
        Dim vNombrePuntoVenta As String = pRegCli("NombreComercial")

        Try

            Dim vRegA As DataRow
            If vFacturarA <> "" And vFacturarA <> pRegCli("codigo") Then 'si se factura a otro código de cliente, obtener el nombre
                vRegA = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & vFacturarA & "'")
                If IsNothing(vRegA) = False Then
                    vNombreCli = vRegA("NombreComercial")
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        '======================================================================================================================

        Try

            '======================================================================================================================
            'OBTENER FORMA DE PAGO DEL CLIENTE
            '======================================================================================================================
            Dim vCodFPago As String = pRegCli("FormaPago")

            If vFPago = vCodFPago Then 'Comprobar baremos de pago solo si la forma de pago es la misma que la configurada del cliente
                If pTipoDoc <> "A" Then
                    If vFacturarA <> "99999" Then vCodFPago = fnMirar_FormaPago_Cliente(vFacturarA, vTotalFac)
                    If vCodFPago = "" Then vCodFPago = vFPago
                End If
            Else 'forma de pago de los albaranes
                vCodFPago = vFPago
            End If
            '======================================================================================================================
            ' Compruebo ni no tiene iva
            ' Mirar si no tiene iva
            If pBase1 = 0 And pBase2 = 0 And pBase3 = 0 Then
                pBase1 = pImpNeto + pImpPortes - pImpDto
            End If


            Dim vSQLRecFac As String = "INSERT INTO " & lsTablas(IResu).Tabla_Parseada & " (TipoDoc," &
                                                                                           "Serie," &
                                                                                           "LetraSerie," &
                                                                                           "Numero," &
                                                                                           "Fecha," &
                                                                                           "Cliente," &
                                                                                           "ImporteNeto," &
                                                                                           "ImporteDto," &
                                                                                           "ImportePortes," &
                                                                                           "Base1," &
                                                                                           "IVA1," &
                                                                                           "ImporteIVA1," &
                                                                                           "Rec1," &
                                                                                           "ImporteRec1," &
                                                                                           "Base2," &
                                                                                           "IVA2," &
                                                                                           "ImporteIVA2," &
                                                                                           "Rec2," &
                                                                                           "ImporteRec2," &
                                                                                           "Base3," &
                                                                                           "IVA3," &
                                                                                           "ImporteIVA3," &
                                                                                           "Rec3," &
                                                                                           "ImporteRec3," &
                                                                                           "FPago," &
                                                                                           "PorceRet," &
                                                                                           "ImporteRet," &
                                                                                           "Impo_Recicla," &
                                                                                           "Impo_Acumula," &
                                                                                           "PasadoConta," &
                                                                                           "NRecibo," &
                                                                                           "Firmada," &
                                                                                           "SujetoPasivo," &
                                                                                           "Pais," &
                                                                                           "UsarIvaPais)" &
                                                                                 " VALUES('" & pTipoDoc & "'," &
                                                                                         "'" & aAlf(0).Text & "'," &
                                                                                         "'" & pnSerie.Text & "'," &
                                                                                         "'" & pNumero & "'," &
                                                                                         "'" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "'," &
                                                                                         "'" & vFacturarA & "'," &
                                                                                         "'" & Replace(pImpNeto, ",", ".") & "'," &
                                                                                         "'" & Replace(pImpDto, ",", ".") & "'," &
                                                                                         "'" & Replace(pImpPortes, ",", ".") & "'," &
                                                                                         "'" & Replace(pBase1, ",", ".") & "'," &
                                                                                         "'" & Replace(lsTablas(iAux1).Lector("%IVA1"), ",", ".") & "'," &
                                                                                         "'" & Replace(pImpIVA1, ",", ".") & "'," &
                                                                                         "'" & Replace(lsTablas(iAux1).Lector("%Rec1"), ",", ".") & "'," &
                                                                                         "'" & Replace(pImpRec1, ",", ".") & "'," &
                                                                                         "'" & Replace(pBase2, ",", ".") & "'," &
                                                                                         "'" & Replace(lsTablas(iAux1).Lector("%IVA2"), ",", ".") & "'," &
                                                                                         "'" & Replace(pImpIVA2, ",", ".") & "'," &
                                                                                         "'" & Replace(lsTablas(iAux1).Lector("%Rec2"), ",", ".") & "'," &
                                                                                         "'" & Replace(pImpRec2, ",", ".") & "'," &
                                                                                         "'" & Replace(pBase3, ",", ".") & "'," &
                                                                                         "'" & Replace(lsTablas(iAux1).Lector("%IVA3"), ",", ".") & "'," &
                                                                                         "'" & Replace(pImpIVA3, ",", ".") & "'," &
                                                                                         "'" & Replace(lsTablas(iAux1).Lector("%Rec3"), ",", ".") & "'," &
                                                                                         "'" & Replace(pImpRec3, ",", ".") & "'," &
                                                                                         "'" & vCodFPago & "'," &
                                                                                         "'0'," & 'PorceRet
                                                                                         "'" & Replace(pImpRet, ",", ".") & "'," &
                                                                                         "'" & Replace(pImpReciclaje, ",", ".") & "'," &
                                                                                         "'" & Replace(pImpAcumulado, ",", ".") & "'," &
                                                                                         "'0'," & 'Pasado conta
                                                                                         "''," &
                                                                                         "'0'," &
                                                                                         "'0'," &
                                                                                         "'" & lsTablas(iAux1).Lector("Pais") & "'," &
                                                                                         "'" & lsTablas(iAux1).Lector("UsarIvaPais") & "')"

            If lsTablas(IResu).Ejecuta_SQL_Conexion(vSQLRecFac) = False Then
                sbERRORES(lsTablas(IResu), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGraba_Debitos(pTipoDoc, vAnoCurso, aAlf(0).Text, pnSerie.Text, pNumero, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), vFacturarA, vTotalFac, False) 'GRABAR REGISTRO EN DEBITOS                

                '---- Guardar factura para imprimir -----
                If aChk(0).Checked = True Then
                    vFacturas_Email.Add(pTipoDoc & "|" & aAlf(0).Text & "|" & pnSerie.Text & "|" & pNumero & "|" & vNombreCli & "|E-mail|" & vFacturarA & "|" & aFec(0).Text & "|" & vNombrePuntoVenta) 'TipoDocumento|serie|LetraSerie|Numero|cliente|Email|CodCliente|Fecha Factura|NombrePuntoVenta 
                    If vImprimirFtraEmail = True Then
                        vFacturas_Imprimir.Add(pTipoDoc & "|" & aAlf(0).Text & "|" & pnSerie.Text & "|" & pNumero & "|" & pRegCli("CopiasFac") & "|" & vNombreCli & "|" & vFacturarA & "|" & aFec(0).Text & "|" & vNombrePuntoVenta) 'TipoDocumento|serie|LetraSerie|Numero|Copias|cliente|CodCliente|FechaFactura|NombrePuntoVenta
                    End If
                Else
                    vFacturas_Imprimir.Add(pTipoDoc & "|" & aAlf(0).Text & "|" & pnSerie.Text & "|" & pNumero & "|" & pRegCli("CopiasFac") & "|" & vNombreCli & "|" & vFacturarA & "|" & aFec(0).Text & "|" & vNombrePuntoVenta) 'TipoDocumento|serie|LetraSerie|Numero|Copias|cliente|CodCliente|FechaFactura|NombrePuntoVenta
                End If
                '----------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirFacturas()
        Dim vFactura() As String
        Dim print As New Informes.Impresos.clsImprimir()

        Try

            If vIMPRESORA_Seleccionada = "" Then
                If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_FACTURA) = False Then Exit Sub
            End If

            '---- inicializar impreso -------------------
            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            print.Inicializar() '-INICIALIZAR EL OBJETO

            print.Impresora = vIMPRESORA_Seleccionada

            If vConfig.ImprimirAlbaranA5 = True Then
                '...
            Else
                print.CargaImpreso(strDocumentos.DOC_FACTURA, False)
            End If
            '---------------------------------------------

            For i As Short = 0 To vFacturas_Imprimir.Count - 1
                vFactura = vFacturas_Imprimir(i).Split("|") '(TipoDocumento|Serie|Letra|Numero|Copias|NombreCliente|CodCliente|Fecha Factura|NombrePuntoVenta)

                pnProgreso.Text = "Imprimiendo Factura...: " & vFactura(0) & "-" & vFactura(1) & "-" & vFactura(2) & "/" & vFactura(3) & vbCrLf & vbCrLf & vFactura(5)
                Application.DoEvents()

                sbImprimirFactura(print, vFactura(0), vFactura(1), vFactura(3), False, False, vFactura(4), False, vFactura(8))
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        print = Nothing

    End Sub

    Private Sub sbLeerNumerador()

        Try

            vRegNum = lsTablas(iNDocE).LeerRegistro_GetRow(lsTablas(iNDocE).Tabla, "serie='" & aAlf(0).Text & "'")
            If IsNothing(vRegNum) = True Then
                MsgBox("No hay Numeradores para esta << SERIE >>.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            Else
                pnSerie.Text = vRegNum("Letra")
                pnSerie.Tag = vRegNum("id")
                aAlf(1).Text = vRegNum("UltNumF").ToString.PadLeft(aAlf(1).MaxLength, "0")
                vNumeradorF = aAlf(1).Text
                aAlf(2).Text = vRegNum("UltNumD").ToString.PadLeft(aAlf(2).MaxLength, "0")
                vNumeradorD = aAlf(2).Text
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbLeerAlbaranes()
        Dim vLineaGrid As Integer = 0
        Dim vSQLFPago As String = "(select nombre from " & lsTablas(iFPa).Tabla_Parseada & " where codigo=a.FPago) as DesFPago"
        Dim vSQLSeriesFacturables As String = "(select serie from " & lsTablas(iNDocE).Tabla_Parseada & " where NOFacturarAlbaranes='false')"
        Dim vSQL As String = "select TipoDoc, Serie, LetraSerie, Numero, Fecha, Pedido, FPago," & vSQLFPago & ", Liquido FROM " & lsTablas(Icab).Tabla_Parseada & " a WHERE Facturado<>'S' and PreFacturado='True' and cliente='" & aAlf(3).Text & "' and Numero>'0' and Serie IN " & vSQLSeriesFacturables & " ORDER BY Fecha,TipoDoc,Serie,Numero"

        CGrid.Borra_Grid()
        'Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        Try

            lsTablas(Icab).Lector_Cargar(vSQL)

            Do Until lsTablas(Icab).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vCNum) = lsTablas(Icab).Lector("TipoDoc") & "-" & lsTablas(Icab).Lector("Serie") & "-" & lsTablas(Icab).Lector("LetraSerie") & "-" & lsTablas(Icab).Lector("Numero")
                Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(Icab).Lector("fecha"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, vCNPed) = lsTablas(Icab).Lector("Pedido")
                Grid(vLineaGrid, vCFPa) = lsTablas(Icab).Lector("FPago") & "-" & lsTablas(Icab).Lector("DesFPago")
                Grid(vLineaGrid, vCImp) = lsTablas(Icab).Lector("Liquido")
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, vLineaGrid, vCFac) = imageList1.Images(0)
                Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, vLineaGrid, vCFac) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Loop

            Grid.EndUpdate()
            Grid.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(Icab).Lector_Cerrar()

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            lsTablas(iNDocE).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            CGrid.Borra_Grid()
            pnSerie.Tag = ""
            vTDoc = ""
            vFPago = ""
            vDestinoEmail = ""
            vNumeradorF = ""
            vNumeradorD = ""
            pnSerie.Text = ""
            pnDesCliente.Text = ""
            aBtn(0).Tag = ""
            aBtn(0).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
            aBtn(1).Tag = ""
            aBtn(1).botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver

            aFec(0).Text = Now.Date

            vFPago = ""
            vTDoc = ""


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPonerInfo()

        oBar.Visible = False
        pnInfo.Dock = DockStyle.Fill
        pnInfo.BringToFront()

        Application.DoEvents()

    End Sub

    Private Sub sbQuitarInfo()

        pnInfo.Dock = DockStyle.None
        pnInfo.Left = pnInfo.Width * -1
        oBar.Visible = True

        Application.DoEvents()

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 5, 2)

    End Sub

#End Region

End Class
