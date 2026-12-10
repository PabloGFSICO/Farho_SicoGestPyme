Public Class frmFacturacionAlbaranes

#Region "Definiciones"

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    Dim vNumeradorF As String = "" 'Numerador facturas
    Dim vNumeradorD As String = "" 'Numerador abonos
    Dim vNumFModificado As Boolean = False 'numerador facturas modificado
    Dim vNumAModificado As Boolean = False 'numerador abonos modificado
    Dim vParar As Boolean = False 'Proceso cancelado por el usuario
    Dim vRegNum As DataRow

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

                    sbLeerNumerador()



                Case 1, 2 'ultima factura emitida, ultimo abono emitido
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")



                Case 3 'desde cliente
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    If aAlf(vIndice).Text = "00000" Then aAlf(vIndice).Text = "00001"
                    If aAlf(4).Text = "" Then aAlf(4).Text = aAlf(vIndice).Text 'poner por defecto el mismo cliente                    

                    '---- poner por defecto el mismo cliente cuando se modifica el numerador ---------------------------
                    If vNumeradorF <> aAlf(1).Text Or vNumeradorD <> aAlf(2).Text Then 'desde cliente
                        aAlf(4).Text = aAlf(3).Text
                    End If
                    '---------------------------------------------------------------------------------------------------



                Case 4 'hasta cliente
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    If aAlf(vIndice).Text = "00000" Or aAlf(vIndice).Text < aAlf(3).Text Then aAlf(vIndice).Text = aAlf(3).Text

                    '======================================================================================================
                    'CONTROLAR SI SE MODIFICO EL NUMERADOR
                    '(Para solo dejar facturar a un cliente)
                    '======================================================================================================
                    If (vNumeradorF <> aAlf(1).Text Or vNumeradorD <> aAlf(2).Text) And (aAlf(3).Text <> aAlf(4).Text) Then
                        MsgBox("No se permite facturar varios clientes si se modifica el numerador de facturas.", MsgBoxStyle.Exclamation)
                        aAlf(3).Focus()
                        Exit Sub
                    End If
                    '======================================================================================================
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'facturar

                    If fnCamposObligatoriosOK(Me) = False Then Exit Sub



                    '======================================================================================================
                    'CONTROLAR SI SE MODIFICO EL NUMERADOR
                    '(Si se modifica el numerador solo se permite facturar un cliente y que no sea con 'Factura por Albaran')
                    '======================================================================================================
                    If vNumeradorF <> aAlf(1).Text Then vNumFModificado = True Else vNumFModificado = False
                    If vNumeradorD <> aAlf(2).Text Then vNumAModificado = True Else vNumAModificado = False

                    If (vNumFModificado = True Or vNumAModificado = True) Then 'numerador modificado
                        If aAlf(3).Text <> aAlf(4).Text Then 'varios clientes
                            MsgBox("No se permite facturar varios clientes si se modifica el Numerador de facturación.", MsgBoxStyle.Exclamation)
                            aAlf(3).Focus()
                            Exit Sub
                        Else 'Comprobar si el cliente seleccionado tiene 'Factura por Albaran'
                            If lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "FacturaAlb", "codigo='" & aAlf(3).Text & "'") = "S" Then
                                MsgBox("No se permite facturar un cliente con 'Factura por Albarán' si se modifica el Numerador de facturación.", MsgBoxStyle.Exclamation)
                                aAlf(3).Focus()
                                Exit Sub
                            End If
                        End If
                    End If
                    '======================================================================================================



                    If MsgBox("¿Iniciar facturación?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Cancel Then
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
                            If MsgBox("La fecha de facturación no corresponde con el ejercicio en curso." & vbCrLf & "¿Es Correcto?", vbYesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then
                                aFec(0).Focus()
                                Exit Sub
                            End If
                        End If
                    End If
                    '======================================================================================================



                    If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_FACTURA) = False Then aFec(0).Focus() : Exit Sub



                    '=======================================================================================================
                    'INICIAR FACTURACION
                    '=======================================================================================================                    
                    If fnFacturar() = True Then
                        MsgBox("Facturación finalizada correctamente.", MsgBoxStyle.Information)
                    Else
                        If vParar = True Then
                            MsgBox("Facturación cancelada por el usuario.", MsgBoxStyle.Exclamation)
                        Else
                            MsgBox("La Facturación no finalizo correctamente.", MsgBoxStyle.Critical)
                        End If
                    End If

                    AbreForm(frmFacturasPdfEmail, True, Me)
                    frmFacturasPdfEmail.Dispose()

                    Close()
                    '=======================================================================================================



                Case 1 'salir                    
                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click

        vParar = True

    End Sub

#End Region

#Region "Check"
    Private Sub Me_aChk_SicoCheck_GotFocus(sender As Object, e As EventArgs) Handles Me.aChk_SicoCheck_GotFocus

        vIndice = aChk.Index(sender)

    End Sub

#End Region

#Region "Fecha"

    Private Sub Me_aFec_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnLostFocus

        vIndice = aFec.Index(sender)

        Try

            Select Case vIndice
                Case 0
                    If aFec(vIndice).FocoSiguiente <> aAlf(1).hWnd Then Exit Sub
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

                Case 2 'hasta fecha
                    If aFec(vIndice).Value < aFec(1).Value Then aFec(vIndice).Text = aFec(1).Text
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aFec_SicoText_OnClick(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnClick

        vIndice = aFec.Index(sender)

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If pnInfo.Left >= 0 Then
                vParar = True
                e.Cancel = True
                Exit Sub
            End If

            lsTablas(iNDocE).DesBloquearRegistro()
            Me.Tag = "CERRAR"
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

            pnInfo.Left = pnInfo.Width * -1

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Num"
    Private Sub Me_aNum_SicoText_OnClick(sender As Object, e As EventArgs) Handles Me.aNum_SicoText_OnClick

        vIndice = aNum.Index(sender)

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
            If fnAbreTablaAux(iAuxEsc, iEArt, Me.Name) = False Then Exit Function
            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'DEVUELVE 'TRUE' SI FINALIZO EL PROCESO
    Private Function fnFacturar() As Boolean
        Dim vRegCli As DataRow

        sbGrabarAccionUsuario(Me.Name, "Inicio de Facturación de Albaranes", vCodOper, "[Serie=" & aAlf(0).Text & "][Fecha=" & aFec(0).Text & "][UltimaEmitida=" & aAlf(1).Text & "][UltimoAbono=" & aAlf(2).Text & "][TodasSeries=" & aChk(0).Value & "][DesdeCliente=" & aAlf(3).Text & "][HastaCliente=" & aAlf(4).Text & "][DesdeFecha=" & aFec(1).Text & "][HastaFecha=" & aFec(2).Text & "][ImporteMinimo=" & aNum(0).Value & "]")

        fnFacturar = False
        vParar = False

        '==========================================================================================
        'CREAR FILTRO
        '==========================================================================================
        'Dim vFiltro As String = "c.facturado<>'S' and numero>'0'" 'numero>'0' --> Para ignorar los documentos en curso (_000001)
        Dim vFiltro As String = "c.facturado<>'S' and c.PreFacturado='true' and numero>'0'" 'numero>'0' --> Para ignorar los documentos en curso (_000001)

        If aChk(0).Checked = False Then 'TODAS LAS SERIES            
            vFiltro = vFiltro & " and c.Serie='" & aAlf(0).Text & "'"
        End If

        'Desde Cliente --> Hasta Cliente        
        vFiltro = vFiltro & " and c.cliente>='" & aAlf(3).Text & "' and c.cliente<='" & aAlf(4).Text & "'"

        'Desde Fecha --> Hasta Fecha
        Dim vFiltroFecha As String = "c.Fecha>=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " and c.Fecha<=" & fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar)
        vFiltro = vFiltro & " and " & vFiltroFecha
        '==========================================================================================



        '==========================================================================================
        'FILTRO TIPO FACTURACION
        '(para TipoFacturación Mensual, Quincenal, Semanal, Diaria)
        '==========================================================================================
        Dim vFiltroTipoFac As String = ""

        If aChk(1).Checked = True Then vFiltroTipoFac = vFiltroTipoFac & " cl.tipofacturacion='M'" 'mensual

        If aChk(2).Checked = True Then 'quincenal
            If vFiltroTipoFac <> "" Then vFiltroTipoFac = vFiltroTipoFac & " or "
            vFiltroTipoFac = vFiltroTipoFac & " cl.tipofacturacion='Q'"
        End If

        If aChk(3).Checked = True Then 'semanal
            If vFiltroTipoFac <> "" Then vFiltroTipoFac = vFiltroTipoFac & " or "
            vFiltroTipoFac = vFiltroTipoFac & " cl.tipofacturacion='S'"
        End If

        If aChk(4).Checked = True Then 'diaria
            If vFiltroTipoFac <> "" Then vFiltroTipoFac = vFiltroTipoFac & " or "
            vFiltroTipoFac = vFiltroTipoFac & " cl.tipofacturacion='D'"
        End If

        If vFiltroTipoFac <> "" Then vFiltroTipoFac = " and (" & vFiltroTipoFac & ")"
        '==========================================================================================



        '==========================================================================================
        'CREAR SUB CONSULTAS
        '==========================================================================================
        Dim vSQLSeriesFacturables As String = "(select serie from " & lsTablas(iNDocE).Tabla_Parseada & " where NOFacturarAlbaranes='false')"
        Dim vFiltroSub As String = vFiltro.Replace("c.", "")

        '---- ALBARANES DE CREDITO (Albaranes tipo 'B') ---------------------------------
        'Nº de ventas (para comprobar si tiene documentos a facturar, ya que puede tener documentos con importe=0)
        Dim vSQLnVentas As String = "isnull((select count(id) FROM " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and serie IN " & vSQLSeriesFacturables & " and cliente=c.cliente),0) as nVentas"
        'Importe Neto (Ventas)
        Dim vSQLImpNetoVen As String = "isnull((select sum(TotalNeto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpNetoVen"
        'Importe Dto (Ventas)
        Dim vSQLImpDtoVen As String = "isnull((select sum(ImporteDto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpDtoVen"
        'Importe Portes (Ventas)
        Dim vSQLImpPortesVen As String = "isnull((select sum(Portes) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpPortesVen"
        'Importe de Base1 (Ventas)
        Dim vSQLBase1Ven As String = "isnull((select sum(Base1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as Base1Ven"
        'Importe de IVA1 (Ventas)
        Dim vSQLImpIVA1Ven As String = "isnull((select sum(ImporteIVA1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpIVA1Ven"
        'Importe de REC1 (Ventas)
        Dim vSQLImpRec1Ven As String = "isnull((select sum(ImporteRec1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpRec1Ven"
        'Importe de Base2 (Ventas)
        Dim vSQLBase2Ven As String = "isnull((select sum(Base2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as Base2Ven"
        'Importe de IVA2 (Ventas)
        Dim vSQLImpIVA2Ven As String = "isnull((select sum(ImporteIVA2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpIVA2Ven"
        'Importe de REC2 (Ventas)
        Dim vSQLImpRec2Ven As String = "isnull((select sum(ImporteRec2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpRec2Ven"
        'Importe de Base3 (Ventas)
        Dim vSQLBase3Ven As String = "isnull((select sum(Base3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as Base3Ven"
        'Importe de IVA3 (Ventas)
        Dim vSQLImpIVA3Ven As String = "isnull((select sum(ImporteIVA3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpIVA3Ven"
        'Importe de REC3 (Ventas)
        Dim vSQLImpRec3Ven As String = "isnull((select sum(ImporteRec3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpRec3Ven"
        'Importe de Retención (Ventas)
        Dim vSQLImpRetVen As String = "isnull((select sum(ImporteRet) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpRetVen"
        'Importe de Reciclado (Ventas)
        Dim vSQLImpReciVen As String = "isnull((select sum(Impo_Reclica) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpReciVen"
        'Importe de Acumulados (Ventas)
        Dim vSQLImpAcuVen As String = "isnull((select sum(Impo_Acumula) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0) as ImpAcuVen"
        'TOTAL de Ventas (necesaria para calcular el importe mínimo a facturar)
        Dim vSQLImpVentas As String = "isnull((select sum(liquido) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='B' and cliente=c.cliente),0)"
        '------------------------------------------------------------------

        '---- ALBARANES DE CONTADO (Albaranes tipo 'B') ---------------------------------
        'Nº de documentos (para comprobar si tiene documentos a facturar, ya que puede tener documentos con importe=0)
        Dim vSQLnContados As String = "isnull((select count(id) FROM " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and serie IN " & vSQLSeriesFacturables & " and cliente=c.cliente),0) as nContados"
        'Importe Neto (Contados)
        Dim vSQLImpNetoCon As String = "isnull((select sum(TotalNeto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpNetoCon"
        'Importe Dto (Contados)
        Dim vSQLImpDtoCon As String = "isnull((select sum(ImporteDto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpDtoCon"
        'Importe Portes (Contados)
        Dim vSQLImpPortesCon As String = "isnull((select sum(Portes) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpPortesCon"
        'Importe de Base1 (Contados)
        Dim vSQLBase1Con As String = "isnull((select sum(Base1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as Base1Con"
        'Importe de IVA1 (Contados)
        Dim vSQLImpIVA1Con As String = "isnull((select sum(ImporteIVA1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpIVA1Con"
        'Importe de REC1 (Contados)
        Dim vSQLImpRec1Con As String = "isnull((select sum(ImporteRec1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpRec1Con"
        'Importe de Base2 (Contados)
        Dim vSQLBase2Con As String = "isnull((select sum(Base2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as Base2Con"
        'Importe de IVA2 (Contados)
        Dim vSQLImpIVA2Con As String = "isnull((select sum(ImporteIVA2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpIVA2Con"
        'Importe de REC2 (Contados)
        Dim vSQLImpRec2Con As String = "isnull((select sum(ImporteRec2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpRec2Con"
        'Importe de Base3 (Contados)
        Dim vSQLBase3Con As String = "isnull((select sum(Base3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as Base3Con"
        'Importe de IVA3 (Contados)
        Dim vSQLImpIVA3Con As String = "isnull((select sum(ImporteIVA3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpIVA3Con"
        'Importe de REC3 (Contados)
        Dim vSQLImpRec3Con As String = "isnull((select sum(ImporteRec3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpRec3Con"
        'Importe de Retención (Contados)
        Dim vSQLImpRetCon As String = "isnull((select sum(ImporteRet) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpRetCon"
        'Importe de Reciclado (Contados)
        Dim vSQLImpReciCon As String = "isnull((select sum(Impo_Reclica) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpReciCon"
        'Importe de Acumulados (Contados)
        Dim vSQLImpAcuCon As String = "isnull((select sum(Impo_Acumula) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0) as ImpAcuCon"
        'TOTAL de Contados (necesaria para calcular importe mínimo a facturar)
        Dim vSQLImpContados As String = "isnull((select sum(liquido) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='C' and cliente=c.cliente),0)"
        '------------------------------------------------------------------------------

        '---- ALBARANES DE ABONO (Albaranes tipo 'A') ---------------------------------        
        'Nº de Abonos (para comprobar si tiene abonos a facturar, ya que puede tener documentos con importe=0)
        Dim vSQLnAbonos As String = "isnull((select count(id) FROM " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and serie IN " & vSQLSeriesFacturables & " and cliente=c.cliente),0) as nAbonos"
        'Importe Neto (Abonos)
        Dim vSQLImpNetoAbo As String = "isnull((select sum(TotalNeto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpNetoAbo"
        'Importe Dto (Abonos)
        Dim vSQLImpDtoAbo As String = "isnull((select sum(ImporteDto) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpDtoAbo"
        'Importe Portes (Abonos)
        Dim vSQLImpPortesAbo As String = "isnull((select sum(Portes) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpPortesAbo"
        'Importe de Base1 (Abonos)
        Dim vSQLBase1Abo As String = "isnull((select sum(Base1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as Base1Abo"
        'Importe de IVA1 (Abonos)
        Dim vSQLImpIVA1Abo As String = "isnull((select sum(ImporteIVA1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpIVA1Abo"
        'Importe de REC1 (Abonos)
        Dim vSQLImpRec1Abo As String = "isnull((select sum(ImporteRec1) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpRec1Abo"
        'Importe de Base2 (Abonos)
        Dim vSQLBase2Abo As String = "isnull((select sum(Base2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as Base2Abo"
        'Importe de IVA2 (Abonos)
        Dim vSQLImpIVA2Abo As String = "isnull((select sum(ImporteIVA2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpIVA2Abo"
        'Importe de REC2 (Abonos)
        Dim vSQLImpRec2Abo As String = "isnull((select sum(ImporteRec2) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpRec2Abo"
        'Importe de Base3 (Abonos)
        Dim vSQLBase3Abo As String = "isnull((select sum(Base3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as Base3Abo"
        'Importe de IVA3 (Abonos)
        Dim vSQLImpIVA3Abo As String = "isnull((select sum(ImporteIVA3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpIVA3Abo"
        'Importe de REC3 (Abonos)
        Dim vSQLImpRec3Abo As String = "isnull((select sum(ImporteRec3) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpRec3Abo"
        'Importe de Retención (Abonos)
        Dim vSQLImpRetAbo As String = "isnull((select sum(ImporteRet) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpRetAbo"
        'Importe de Reciclado (Abonos)
        Dim vSQLImpReciAbo As String = "isnull((select sum(Impo_Reclica) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpReciAbo"
        'Importe de Acumulados (Abonos)
        Dim vSQLImpAcuAbo As String = "isnull((select sum(Impo_Acumula) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0) as ImpAcuAbo"
        'TOTAL de Abonos (necesaria para restar a las ventas y poder filtrar el importe mínimo a facturar)
        Dim vSQLImpAbonos As String = "isnull((select sum(liquido) from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and TipoDoc='A' and cliente=c.cliente),0)"
        '---------------------------------------------
        '%IVA1
        Dim vSQLIVA1 As String = "isnull((select distinct top 1 iva1 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and cliente=c.cliente and Base1<>0),0) as '%IVA1'"

        '%REC1
        Dim vSQLRec1 As String = "isnull((select distinct top 1 Rec1 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and cliente=c.cliente and Base1<>0),0) as '%Rec1'"
        '%IVA2
        Dim vSQLIVA2 As String = "isnull((select distinct top 1 iva2 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and cliente=c.cliente and Base2<>0),0) as '%IVA2'"
        '%REC2
        Dim vSQLRec2 As String = "isnull((select distinct top 1 Rec2 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and cliente=c.cliente and Base2<>0),0) as '%Rec2'"
        '%IVA3
        Dim vSQLIVA3 As String = "isnull((select distinct top 1 iva3 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and cliente=c.cliente and Base3<>0),0) as '%IVA3'"
        '%REC3
        Dim vSQLRec3 As String = "isnull((select distinct top 1 Rec3 from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroSub & vFiltroTipoFac & " and cliente=c.cliente and Base3<>0),0) as '%Rec3'"
        '==========================================================================================

        'Dim vSQL As String = "SELECT c.cliente, cl.tipofacturacion, " & vSQLnVentas & "," & vSQLImpNetoVen & "," & vSQLImpDtoVen & "," & vSQLImpPortesVen & "," & vSQLBase1Ven & "," & vSQLImpIVA1Ven & "," & vSQLImpRec1Ven & "," & vSQLBase2Ven & "," & vSQLImpIVA2Ven & "," & vSQLImpRec2Ven & "," & vSQLBase3Ven & "," & vSQLImpIVA3Ven & "," & vSQLImpRec3Ven & "," & vSQLImpRetVen & "," & vSQLImpReciVen & "," & vSQLImpAcuVen & "," & vSQLImpVentas & " as ImpVentas," & vSQLnContados & "," & vSQLImpNetoCon & "," & vSQLImpDtoCon & "," & vSQLImpPortesCon & "," & vSQLBase1Con & "," & vSQLImpIVA1Con & "," & vSQLImpRec1Con & "," & vSQLBase2Con & "," & vSQLImpIVA2Con & "," & vSQLImpRec2Con & "," & vSQLBase3Con & "," & vSQLImpIVA3Con & "," & vSQLImpRec3Con & "," & vSQLImpRetCon & "," & vSQLImpReciCon & "," & vSQLImpAcuCon & "," & vSQLImpContados & " as ImpContados," & vSQLnAbonos & "," & vSQLImpNetoAbo & "," & vSQLImpDtoAbo & "," & vSQLImpPortesAbo & "," & vSQLBase1Abo & "," & vSQLImpIVA1Abo & "," & vSQLImpRec1Abo & "," & vSQLBase2Abo & "," & vSQLImpIVA2Abo & "," & vSQLImpRec2Abo & "," & vSQLBase3Abo & "," & vSQLImpIVA3Abo & "," & vSQLImpRec3Abo & "," & vSQLImpRetAbo & "," & vSQLImpReciAbo & "," & vSQLImpAcuAbo & "," & vSQLImpAbonos & " as ImpAbonos," & vSQLIVA1 & "," & vSQLRec1 & "," & vSQLIVA2 & "," & vSQLRec2 & "," & vSQLIVA3 & "," & vSQLRec3 & " FROM " & lsTablas(Icab).Tabla_Parseada & " c, " & lsTablas(iCli).Tabla_Parseada & " cl where c.cliente=cl.codigo and "
        'vSQL = vSQL & vFiltro & " GROUP BY c.cliente, cl.tipofacturacion HAVING " & vSQLImpVentas & "+" & vSQLImpContados & "+" & vSQLImpAbonos & ">=" & aNum(0).Value & vFiltroTipoFac & " ORDER BY c.Cliente"
        Dim vSQL As String = "SELECT c.cliente, cl.tipofacturacion, c.Pais,c.UsarIvaPais, " & vSQLnVentas & "," & vSQLImpNetoVen & "," & vSQLImpDtoVen & "," & vSQLImpPortesVen & "," & vSQLBase1Ven & "," & vSQLImpIVA1Ven & "," & vSQLImpRec1Ven & "," & vSQLBase2Ven & "," & vSQLImpIVA2Ven & "," & vSQLImpRec2Ven & "," & vSQLBase3Ven & "," & vSQLImpIVA3Ven & "," & vSQLImpRec3Ven & "," & vSQLImpRetVen & "," & vSQLImpReciVen & "," & vSQLImpAcuVen & "," & vSQLImpVentas & " as ImpVentas," & vSQLnContados & "," & vSQLImpNetoCon & "," & vSQLImpDtoCon & "," & vSQLImpPortesCon & "," & vSQLBase1Con & "," & vSQLImpIVA1Con & "," & vSQLImpRec1Con & "," & vSQLBase2Con & "," & vSQLImpIVA2Con & "," & vSQLImpRec2Con & "," & vSQLBase3Con & "," & vSQLImpIVA3Con & "," & vSQLImpRec3Con & "," & vSQLImpRetCon & "," & vSQLImpReciCon & "," & vSQLImpAcuCon & "," & vSQLImpContados & " as ImpContados," & vSQLnAbonos & "," & vSQLImpNetoAbo & "," & vSQLImpDtoAbo & "," & vSQLImpPortesAbo & "," & vSQLBase1Abo & "," & vSQLImpIVA1Abo & "," & vSQLImpRec1Abo & "," & vSQLBase2Abo & "," & vSQLImpIVA2Abo & "," & vSQLImpRec2Abo & "," & vSQLBase3Abo & "," & vSQLImpIVA3Abo & "," & vSQLImpRec3Abo & "," & vSQLImpRetAbo & "," & vSQLImpReciAbo & "," & vSQLImpAcuAbo & "," & vSQLImpAbonos & " as ImpAbonos," & vSQLIVA1 & "," & vSQLRec1 & "," & vSQLIVA2 & "," & vSQLRec2 & "," & vSQLIVA3 & "," & vSQLRec3 & " FROM " & lsTablas(Icab).Tabla_Parseada & " c, " & lsTablas(iCli).Tabla_Parseada & " cl where c.cliente=cl.codigo and "
        vSQL = vSQL & vFiltro & " GROUP BY c.cliente, cl.tipofacturacion,c.Pais,c.UsarIvaPais HAVING " & vSQLImpVentas & "+" & vSQLImpContados & "+" & vSQLImpAbonos & ">=" & aNum(0).Value & vFiltroTipoFac & " ORDER BY c.Cliente"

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

            vNumeradorF = (aAlf(1).Text + 1).ToString.PadLeft(6, "0")  'numerador de facturas
            vNumeradorD = (aAlf(2).Text + 1).ToString.PadLeft(6, "0")  'numerador de abonos



            fnAbreTablaAux(iAux1, Icab, Me.Name)
            lsTablas(iAux1).Lector_Cargar(vSQL) 'clientes que cumplen todos los filtros para facturar

            Do Until lsTablas(iAux1).Lector.Read = False
                pnProgreso.Text = "Facturando Cliente..." & vbCrLf & vbCrLf & lsTablas(iAux1).Lector("cliente")

                Application.DoEvents()

                vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & lsTablas(iAux1).Lector("Cliente") & "'")

                '==================================================================================
                'FACTURAR ALBARANES DE CREDITO
                '==================================================================================
                If lsTablas(iAux1).Lector("nVentas") > 0 Then
                    If vRegCli("FacturaAlb") = "S" Then 'factura por albaran
                        If fnFacturaPorAlbaran("F", vRegCli, vFiltroFecha) = True Then Exit Do
                    Else
                        '---- comprobar si ya existe factura con ese número -----------------------
                        vRegNum = lsTablas(Iresu).LeerRegistro_GetRow(lsTablas(Iresu).Tabla, "TipoDoc='F' AND serie='" & aAlf(0).Text & "' AND Numero='" & vNumeradorF & "'")
                        If IsNothing(vRegNum) = False Then
                            MsgBox("No se puede continuar con la facturación." & vbCrLf & "Ya existe una factura con el número 'F-" & aAlf(0).Text & "-" & pnSerie.Text & "/" & vNumeradorF & "'.", MsgBoxStyle.Exclamation)
                            vParar = True
                            Exit Do
                        End If
                        '---------------------------------------------------------------------------

                        '---- Actualizar cabecera de albaranes del cliente -------------------------
                        Dim vSQLAlbaranes As String = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Facturado='S',Factura='F',SerieFac='" & aAlf(0).Text & "',Letra_SerieFac='" & pnSerie.Text & "',NFactura='" & vNumeradorF & "',FechaFactura='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' WHERE " & lsTablas(Icab).Tabla_Parseada & ".id IN "

                        vSQLAlbaranes = vSQLAlbaranes & "(SELECT c.id FROM " & lsTablas(Icab).Tabla_Parseada & " c where "

                        If aChk(0).Checked = False Then 'True = TODAS LAS SERIES            
                            vSQLAlbaranes = vSQLAlbaranes & " c.Serie='" & aAlf(0).Text & "' and "
                        End If

                        vSQLAlbaranes = vSQLAlbaranes & " c.numero>'0' and c.TipoDoc='B' and c.facturado<>'S' and cliente='" & lsTablas(iAux1).Lector("cliente") & "' and " & vFiltroFecha
                        vSQLAlbaranes = vSQLAlbaranes & " GROUP BY c.id,c.cliente ) "

                        If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQLAlbaranes) = False Then
                            sbERRORES(lsTablas(Icab), Me.Name, "[Cliente=" & lsTablas(iAux1).Lector("cliente") & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            MsgBox("Error al facturar albaranes del cliente '" & lsTablas(iAux1).Lector("cliente") & "'." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                        Else
                            sbGrabarResumenFacturacion(vRegCli, "F", vNumeradorF, lsTablas(iAux1).Lector("ImpNetoVen"), lsTablas(iAux1).Lector("ImpDtoVen"), lsTablas(iAux1).Lector("ImpPortesVen"), lsTablas(iAux1).Lector("Base1Ven"), lsTablas(iAux1).Lector("ImpIVA1Ven"), lsTablas(iAux1).Lector("ImpRec1Ven"), lsTablas(iAux1).Lector("Base2Ven"), lsTablas(iAux1).Lector("ImpIVA2Ven"), lsTablas(iAux1).Lector("ImpRec2Ven"), lsTablas(iAux1).Lector("Base3Ven"), lsTablas(iAux1).Lector("ImpIVA3Ven"), lsTablas(iAux1).Lector("ImpRec3Ven"), lsTablas(iAux1).Lector("ImpRetVen"), lsTablas(iAux1).Lector("ImpReciVen"), lsTablas(iAux1).Lector("ImpAcuVen")) 'Grabar Resumen Facturacion                            
                            sbActualizarNumerador("F", vNumeradorF) 'Actualizar numerador                            
                        End If
                        '---------------------------------------------------------------------------
                    End If
                End If
                '==================================================================================



                '==================================================================================
                'FACTURAR ALBARANES DE CONTADO
                '==================================================================================
                If lsTablas(iAux1).Lector("nContados") > 0 Then
                    If vRegCli("FacturaAlb") = "S" Then 'factura por albaran
                        If fnFacturaPorAlbaran("F", vRegCli, vFiltroFecha) = True Then Exit Do
                    Else
                        '---- comprobar si ya existe factura con ese número -----------------------
                        vRegNum = lsTablas(Iresu).LeerRegistro_GetRow(lsTablas(Iresu).Tabla, "TipoDoc='F' AND serie='" & aAlf(0).Text & "' AND Numero='" & vNumeradorF & "'")
                        If IsNothing(vRegNum) = False Then
                            MsgBox("No se puede continuar con la facturación." & vbCrLf & "Ya existe una factura con el número 'F-" & aAlf(0).Text & "-" & pnSerie.Text & "/" & vNumeradorF & "'.", MsgBoxStyle.Exclamation)
                            vParar = True
                            Exit Do
                        End If
                        '---------------------------------------------------------------------------

                        '---- Actualizar cabecera de albaranes del cliente -------------------------
                        Dim vSQLAlbaranes As String = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Facturado='S',Factura='F',SerieFac='" & aAlf(0).Text & "',Letra_SerieFac='" & pnSerie.Text & "',NFactura='" & vNumeradorF & "',FechaFactura='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' WHERE " & lsTablas(Icab).Tabla_Parseada & ".id IN "

                        vSQLAlbaranes = vSQLAlbaranes & "(SELECT c.id FROM " & lsTablas(Icab).Tabla_Parseada & " c where "

                        If aChk(0).Checked = False Then 'True = TODAS LAS SERIES            
                            vSQLAlbaranes = vSQLAlbaranes & " c.Serie='" & aAlf(0).Text & "' and "
                        End If

                        vSQLAlbaranes = vSQLAlbaranes & " c.numero>'0' and c.TipoDoc='C' and c.facturado<>'S' and cliente='" & lsTablas(iAux1).Lector("cliente") & "' and " & vFiltroFecha
                        vSQLAlbaranes = vSQLAlbaranes & " GROUP BY c.id,c.cliente ) "

                        If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQLAlbaranes) = False Then
                            sbERRORES(lsTablas(Icab), Me.Name, "[Cliente=" & lsTablas(iAux1).Lector("cliente") & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            MsgBox("Error al facturar albaranes del cliente '" & lsTablas(iAux1).Lector("cliente") & "'." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                        Else
                            sbGrabarResumenFacturacion(vRegCli, "F", vNumeradorF, lsTablas(iAux1).Lector("ImpNetoCon"), lsTablas(iAux1).Lector("ImpDtoCon"), lsTablas(iAux1).Lector("ImpPortesCon"), lsTablas(iAux1).Lector("Base1Con"), lsTablas(iAux1).Lector("ImpIVA1Con"), lsTablas(iAux1).Lector("ImpRec1Con"), lsTablas(iAux1).Lector("Base2Con"), lsTablas(iAux1).Lector("ImpIVA2Con"), lsTablas(iAux1).Lector("ImpRec2Con"), lsTablas(iAux1).Lector("Base3Con"), lsTablas(iAux1).Lector("ImpIVA3Con"), lsTablas(iAux1).Lector("ImpRec3Con"), lsTablas(iAux1).Lector("ImpRetCon"), lsTablas(iAux1).Lector("ImpReciCon"), lsTablas(iAux1).Lector("ImpAcuCon")) 'Grabar Resumen Facturacion                            
                            sbActualizarNumerador("F", vNumeradorF) 'Actualizar numerador                            
                        End If
                        '---------------------------------------------------------------------------
                    End If
                End If
                '==================================================================================



                '==================================================================================
                'FACTURAR ABONOS DEL CLIENTE
                '==================================================================================
                If lsTablas(iAux1).Lector("nAbonos") > 0 Then
                    If vRegCli("FacturaAlb") = "S" Then 'factura por albaran
                        If fnFacturaPorAlbaran("A", vRegCli, vFiltroFecha) = True Then Exit Do
                    Else
                        '---- comprobar si ya existe factura con ese número -----------------------
                        vRegNum = lsTablas(Iresu).LeerRegistro_GetRow(lsTablas(Iresu).Tabla, "TipoDoc='A' AND serie='" & aAlf(0).Text & "' AND Numero='" & vNumeradorD & "'")
                        If IsNothing(vRegNum) = False Then
                            MsgBox("No se puede continuar con la facturación." & vbCrLf & "Ya existe una factura con el número 'A-" & aAlf(0).Text & "-" & pnSerie.Text & "/" & vNumeradorD & "'.", MsgBoxStyle.Exclamation)
                            vParar = True
                            Exit Do
                        End If
                        '---------------------------------------------------------------------------

                        '---- Actualizar cabecera de albaranes del cliente -------------------------
                        Dim vSQLAlbaranes As String = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Facturado='S',Factura='A',SerieFac='" & aAlf(0).Text & "',Letra_SerieFac='" & pnSerie.Text & "',NFactura='" & vNumeradorD & "',FechaFactura='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' WHERE " & lsTablas(Icab).Tabla_Parseada & ".id IN "

                        vSQLAlbaranes = vSQLAlbaranes & "(SELECT c.id FROM " & lsTablas(Icab).Tabla_Parseada & " c where "

                        If aChk(0).Checked = False Then 'True = TODAS LAS SERIES            
                            vSQLAlbaranes = vSQLAlbaranes & " c.Serie='" & aAlf(0).Text & "' and "
                        End If

                        vSQLAlbaranes = vSQLAlbaranes & " c.numero>'0' and c.TipoDoc='A' and c.facturado<>'S' and cliente='" & lsTablas(iAux1).Lector("cliente") & "' and " & vFiltroFecha
                        vSQLAlbaranes = vSQLAlbaranes & " GROUP BY c.id,c.cliente )"

                        If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQLAlbaranes) = False Then
                            sbERRORES(lsTablas(Icab), Me.Name, "[Cliente=" & lsTablas(iAux1).Lector("cliente") & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            MsgBox("Error al facturar albaranes (de abono) del cliente '" & lsTablas(iAux1).Lector("cliente") & "'." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                        Else
                            sbGrabarResumenFacturacion(vRegCli, "A", vNumeradorD, lsTablas(iAux1).Lector("ImpNetoAbo"), lsTablas(iAux1).Lector("ImpDtoAbo"), lsTablas(iAux1).Lector("ImpPortesAbo"), lsTablas(iAux1).Lector("Base1Abo"), lsTablas(iAux1).Lector("ImpIVA1Abo"), lsTablas(iAux1).Lector("ImpRec1Abo"), lsTablas(iAux1).Lector("Base2Abo"), lsTablas(iAux1).Lector("ImpIVA2Abo"), lsTablas(iAux1).Lector("ImpRec2Abo"), lsTablas(iAux1).Lector("Base3Abo"), lsTablas(iAux1).Lector("ImpIVA3Abo"), lsTablas(iAux1).Lector("ImpRec3Abo"), lsTablas(iAux1).Lector("ImpRetAbo"), lsTablas(iAux1).Lector("ImpReciAbo"), lsTablas(iAux1).Lector("ImpAcuAbo")) 'Grabar Resumen Facturacion                            
                            sbActualizarNumerador("A", vNumeradorD) 'Actualizar numerador                            
                        End If
                        '---------------------------------------------------------------------------
                    End If
                End If
                '==================================================================================                

                'Threading.Thread.Sleep(100)

                If vParar = True Then
                    If MsgBox("¿Detener la facturación?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbYes Then
                        Exit Do
                    Else
                        vParar = False
                    End If
                End If
            Loop

            If vParar = False Then fnFacturar = True

            sbImprimirFacturas()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        sbQuitarInfo()
        lsTablas(Icab).Lector_Cerrar()

        sbGrabarAccionUsuario(Me.Name, "Fin de Facturación de Albaranes", vCodOper, "[Serie=" & aAlf(0).Text & "][Fecha=" & aFec(0).Text & "][UltimaEmitida=" & aAlf(1).Text & "][UltimoAbono=" & aAlf(2).Text & "][TodasSeries=" & aChk(0).Value & "][DesdeCliente=" & aAlf(3).Text & "][HastaCliente=" & aAlf(4).Text & "][DesdeFecha=" & aFec(1).Text & "][HastaFecha=" & aFec(2).Text & "][ImporteMinimo=" & aNum(0).Value & "]")

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbActualizarNumerador(pTipoDoc As String, pNumero As String)

        Try

            If pTipoDoc = "F" Then If vNumFModificado = True Then Exit Sub
            If pTipoDoc = "A" Then If vNumAModificado = True Then Exit Sub

            If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                Do Until fnControlBloqueos(iNDocE, lsTablas(iNDocE).Fila("Id")) = False
                    'bloqueo
                Loop

                Select Case pTipoDoc
                    Case "A"
                        lsTablas(iNDocE).Fila("UltNumD") = pNumero
                        vNumeradorD = (vNumeradorD + 1).ToString.PadLeft(6, "0")

                    Case "F"
                        lsTablas(iNDocE).Fila("UltNumF") = pNumero
                        vNumeradorF = (vNumeradorF + 1).ToString.PadLeft(6, "0")
                End Select

                lsTablas(iNDocE).Update()
                If lsTablas(iNDocE).Status <> 0 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[pTipoDoc=" & pTipoDoc & "][Serie=" & aAlf(0).Text & "][pNumero=" & pNumero & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[pTipoDoc=" & pTipoDoc & "][Serie=" & aAlf(0).Text & "][pNumero=" & pNumero & "]")
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()

    End Sub

    Private Sub sbImprimirFacturas()
        Dim vFactura() As String

        Try

            '---- inicializar impreso -------------------
            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()

            Dim print As New Informes.Impresos.clsImprimir()
            print.Inicializar() '-INICIALIZAR EL OBJETO
            print.Impresora = vIMPRESORA_Seleccionada

            print.CargaImpreso(strDocumentos.DOC_FACTURA, False)
            '---------------------------------------------

            For i As Short = 0 To vFacturas_Imprimir.Count - 1
                '                                                   0         1     2     3      4         5            6          7                 8
                vFactura = vFacturas_Imprimir(i).Split("|") '(TipoDocumento|Serie|Letra|Numero|Copias|NombreCliente|CodCliente|Fecha Factura|Nombre punto venta)

                pnProgreso.Text = "Imprimiendo Facturas...: " & vFactura(0) & "-" & vFactura(1) & "-" & vFactura(2) & "/" & vFactura(3) & vbCrLf & vbCrLf & vFactura(5)
                Application.DoEvents()

                sbImprimirFactura(print, vFactura(0), vFactura(1), vFactura(3), False, False, vFactura(4), False, vFactura(8))

                If vParar = True Then
                    If MsgBox("¿Cancelar la impresión?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = vbYes Then
                        Exit Sub
                    Else
                        vParar = False
                    End If
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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



        '**********************************
        ' Mod 26/02/2020. Esto es porque si no tenia Iva, Los debitos los graba com importe 0
        'Dim vTotalFac As Double = fnCalculoDecimales(pBase1 + pImpIVA1 + pImpRec1 + pBase2 + pImpIVA2 + pImpRec2 + pBase3 + pImpIVA3 + pImpRec3 - pImpRet, 2)
        Dim vTotalFac As Double

        If pBase1 + pBase2 + pBase3 <> 0 Then
            vTotalFac = fnCalculoDecimales(pBase1 + pImpIVA1 + pImpRec1 + pBase2 + pImpIVA2 + pImpRec2 + pBase3 + pImpIVA3 + pImpRec3 - pImpRet, 2)
        Else
            vTotalFac = fnCalculoDecimales(pImpNeto + pImpPortes + pImpReciclaje + pImpAcumulado - pImpDto - pImpRet, 2)
        End If
        '**********************************



        '======================================================================================================================
        'OBTENER CODIGO DE CLIENTE A FACTURAR
        '======================================================================================================================
        Dim vFacturarA As String = IIf(pRegCli("FacturarA") = "", pRegCli("codigo"), pRegCli("FacturarA")) 'código de cliente a facturar
        Dim vNombreCli As String = pRegCli("NombreComercial")
        Dim vNombrePuntoVenta As String = pRegCli("NombreComercial") 'nombre del punto de venta (cliente de venta)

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
            If pTipoDoc <> "A" Then
                If vFacturarA <> "99999" Then vCodFPago = fnMirar_FormaPago_Cliente(vFacturarA, vTotalFac)
                If vCodFPago = "" Then vCodFPago = pRegCli("FormaPago")
            End If
            '======================================================================================================================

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
                                                                                         "'" & Replace(pImpRet, ",", ".") & "'," &
                                                                                         "'" & Replace(pImpReciclaje, ",", ".") & "'," &
                                                                                         "'" & Replace(pImpAcumulado, ",", ".") & "'," &
                                                                                         "'0'," & 'Pasado conta
                                                                                         "''," &
                                                                                         "'0'," &
                                                                                         "'0'," &
                                                                                         "'" & lsTablas(iAux1).Lector("Pais") & "'," &
                                                                                         "'" & lsTablas(iAux1).Lector("UsarIvaPais") & "')"

            If lsTablas(Iresu).Ejecuta_SQL_Conexion(vSQLRecFac) = False Then
                sbERRORES(lsTablas(Iresu), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                sbGraba_Debitos(pTipoDoc, vAnoCurso, aAlf(0).Text, pnSerie.Text, pNumero, fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar), vFacturarA, vTotalFac, False) 'GRABAR REGISTRO EN DEBITOS                

                '---- Guardar factura para imprimir -----
                If pRegCli("Facturas_Email") = True Then
                    Dim vEmails As String = fnEmailsCliente(vFacturarA)

                    If pRegCli("Email").ToString.Trim <> "" Then
                        If vEmails <> "" Then
                            vEmails = pRegCli("Email") & ";" & vEmails
                        Else
                            vEmails = pRegCli("Email")
                        End If
                    End If

                    vFacturas_Email.Add(pTipoDoc & "|" & aAlf(0).Text & "|" & pnSerie.Text & "|" & pNumero & "|" & vNombreCli & "|" & vEmails & "|" & vFacturarA & "|" & aFec(0).Text & "|" & vNombrePuntoVenta) 'TipoDocumento|serie|Numero|cliente|Email|CodCliente|Fecha Factura|NombrePuntoVenta
                    If vImprimirFtraEmail = True Then
                        vFacturas_Imprimir.Add(pTipoDoc & "|" & aAlf(0).Text & "|" & pnSerie.Text & "|" & pNumero & "|" & pRegCli("CopiasFac") & "|" & vNombreCli & "|" & vFacturarA & "|" & aFec(0).Text & "|" & vNombrePuntoVenta) 'TipoDocumento|serie|Numero|Copias|cliente|CodCliente|FechaFactura|NombrePuntoVenta
                    End If
                Else
                    vFacturas_Imprimir.Add(pTipoDoc & "|" & aAlf(0).Text & "|" & pnSerie.Text & "|" & pNumero & "|" & pRegCli("CopiasFac") & "|" & vNombreCli & "|" & vFacturarA & "|" & aFec(0).Text & "|" & vNombrePuntoVenta) 'TipoDocumento|serie|Numero|Copias|cliente|CodCliente|FechaFactura|NombrePuntoVenta
                End If
                '----------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString)
        End Try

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

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            lsTablas(iNDocE).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            vNumeradorF = ""
            vNumeradorD = ""
            pnSerie.Text = ""
            aAlf(0).Tag = ""
            aFec(0).Text = Now.Date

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

    Private Function fnFacturaPorAlbaran(pTipoFac As String, pRegCli As DataRow, pFiltroFecha As String) As Boolean
        Dim vSQL As String = ""

        fnFacturaPorAlbaran = False

        Try

            '---- RECORRER LOS ALBARANES A FACTURAR DEL CLIENTE -----------------                        
            vSQL = "SELECT * FROM " & lsTablas(Icab).Tabla_Parseada & " c where "

            If aChk(0).Checked = False Then 'True = TODAS LAS SERIES            
                vSQL = vSQL & " c.Serie='" & aAlf(0).Text & "' and "
            End If

            If pTipoFac = "A" Then
                vSQL = vSQL & " c.TipoDoc='A' and "
            Else
                vSQL = vSQL & " c.TipoDoc<>'A' and "
            End If

            vSQL = vSQL & " c.numero>'0' and c.facturado<>'S' and cliente='" & pRegCli("codigo") & "' and " & pFiltroFecha

            fnAbreTablaAux(iAux2, Icab, Me.Name)
            lsTablas(iAux2).Lector_Cargar(vSQL) 'Albaranes a facturar del cliente

            Do Until lsTablas(iAux2).Lector.Read = False
                '---- comprobar si ya existe factura con ese número -----------------------
                vRegNum = lsTablas(Iresu).LeerRegistro_GetRow(lsTablas(Iresu).Tabla, "TipoDoc='" & pTipoFac & "' AND serie='" & aAlf(0).Text & "' AND Numero='" & IIf(pTipoFac = "F", vNumeradorF, vNumeradorD) & "'")
                If IsNothing(vRegNum) = False Then
                    MsgBox("No se puede continuar con la facturación." & vbCrLf & "Ya existe una factura con el número '" & pTipoFac & "-" & aAlf(0).Text & "/" & IIf(pTipoFac = "F", vNumeradorF, vNumeradorD) & "'.", MsgBoxStyle.Exclamation)
                    vParar = True
                    Exit Do
                End If
                '---------------------------------------------------------------------------

                '---- ACTUALIZAR CABECERA ALBARAN -----------------------------------------
                vSQL = "UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Facturado='S',Factura='" & pTipoFac & "',SerieFac='" & aAlf(0).Text & "',Letra_SerieFac='" & pnSerie.Text & "',NFactura='" & IIf(pTipoFac = "F", vNumeradorF, vNumeradorD) & "',FechaFactura='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' WHERE id=" & lsTablas(iAux2).Lector("id")
                If lsTablas(Icab).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(Icab), Me.Name, "[Cliente=" & pRegCli("codigo") & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al facturar albaranes del cliente '" & pRegCli("codigo") & "'." & vbCrLf & vbCrLf & lsTablas(Icab).ErrorMsg, MsgBoxStyle.Critical)
                Else
                    sbGrabarResumenFacturacion(pRegCli, pTipoFac, IIf(pTipoFac = "F", vNumeradorF, vNumeradorD), lsTablas(iAux2).Lector("TotalNeto"), lsTablas(iAux2).Lector("ImporteDto"), lsTablas(iAux2).Lector("Portes"), lsTablas(iAux2).Lector("Base1"), lsTablas(iAux2).Lector("ImporteIVA1"), lsTablas(iAux2).Lector("ImporteRec1"), lsTablas(iAux2).Lector("Base2"), lsTablas(iAux2).Lector("ImporteIVA2"), lsTablas(iAux2).Lector("ImporteRec2"), lsTablas(iAux2).Lector("Base3"), lsTablas(iAux2).Lector("ImporteIVA3"), lsTablas(iAux2).Lector("ImporteRec3"), lsTablas(iAux2).Lector("ImporteRet"), lsTablas(iAux2).Lector("Impo_Reclica"), lsTablas(iAux2).Lector("Impo_Acumula")) 'Grabar Resumen Facturacion                            
                    sbActualizarNumerador(pTipoFac, IIf(pTipoFac = "F", vNumeradorF, vNumeradorD)) 'Actualizar numerador                            
                End If
                '--------------------------------------------------------------------------
            Loop

            lsTablas(iAux2).Lector_Cerrar()
            '--------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString)
        End Try

        fnFacturaPorAlbaran = vParar

    End Function

#End Region

End Class
