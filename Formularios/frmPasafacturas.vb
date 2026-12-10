Public Class frmPasafacturas

#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    
    Dim tOrgSiconta As SicoBBDD.BBDD.SQLServerBloqueos

    Dim vRegCab As DataRow
    Dim vLLevaNumeroentrada As Boolean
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

    '---- Pasados a "modConexionSiconta ------ '21/12/2020
    'Dim vNumeroAsiento As String
    'Dim vNumeroEntrada As String
    '-----------------------------------------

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

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        Try

            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'serie                
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aNum(0).Text = ""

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

                    If lsTablas(iNDocE).GetEqual("serie='" & aAlf(vIndice).Text & "'") = True Then
                        pnSerie.Text = lsTablas(iNDocE).Fila("Letra").ToString
                    Else
                        If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                            sbERRORES(lsTablas(iNDocE), Name, "[serie=" & aAlf(vIndice).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Else
                            MsgBox("La serie '" & aAlf(vIndice).Text & "' no existe.", MsgBoxStyle.Exclamation)
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
                    '============================================================================================

                Case 8
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub

                    sbCalcula_Pase

                Case Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")



            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick


    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'calcular
                    sBleer()

                    pnInfo.Visible = False
                    Cursor = Cursors.Default
                    Application.DoEvents()

                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)

                    Canal.Focus()



                Case 1 'SALIR                                                
                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub Btn_00_Click(sender As Object, e As EventArgs) Handles Btn_00.Click
        Cursor = Cursors.WaitCursor
        AbreForm(frmConfigPaseconta, True)
        frmConfigPaseconta.Dispose()
        Cursor = Cursors.Default

        lsTablas(iConfigSiconta).GetEqual("Codigo='1'")

        CboEmpresa.Focus()

    End Sub

    Private Sub Btn_01_Click(sender As Object, e As EventArgs) Handles Btn_01.Click

        Cursor = Cursors.WaitCursor

        '---- Tamaño Formulario ------------------------------------
        '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
        'Me.Width = Me.Parent.ClientSize.Width
        vTraspasa = Me.Parent.ClientSize.Height
        vTraspasa1 = (Me.Parent.ClientSize.Width - Me.Width) / 2
        '-----------------------------------------------------------            

        AbreForm(frmCompruebaFtras, True)
        frmCompruebaFtras.Dispose()
        Cursor = Cursors.Default
        Canal.Focus()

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

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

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



#Region "Procedimientos"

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

    Sub sBleer()

        Try

            ' Leo la Empresa para saber si lleva el numero de entrada
            vLLevaNumeroentrada = False

            lsTablasSiconta(iEmpreSiconta).GetEqual("Codigo='" & CboEmpresa.Text.Substring(0, 4) & "'")
            If lsTablasSiconta(iEmpreSiconta).Status = 0 Then
                If lsTablasSiconta(iEmpreSiconta).Fila("Numeroentrada") = "S" Then vLLevaNumeroentrada = True
                vNumdigitosConta = lsTablasSiconta(iEmpreSiconta).Fila("Numerodigitos")
            End If

            If SDbl(aAlf(1).Text) + SDbl(aAlf(2).Text) <> 0 Then
                If SDbl(aAlf(2).Text) >= SDbl(aAlf(1).Text) Then sBleer_Facturas("F", aAlf(1).Text, aAlf(2).Text, "FV", "D", "H", lsTablas(iConfigSiconta).Fila("Concepto_Facturas"), lsTablas(iConfigSiconta).Fila("Cta_Ventas"), lsTablas(iConfigSiconta).Fila("Cta_Iva_Repercutido"), lsTablas(iConfigSiconta).Fila("Cta_Rec_Equivalencia"))
            End If

            If SDbl(aAlf(3).Text) + SDbl(aAlf(4).Text) <> 0 Then
                If SDbl(aAlf(4).Text) >= SDbl(aAlf(3).Text) Then sBleer_Facturas("A", aAlf(3).Text, aAlf(4).Text, "AV", "H", "D", lsTablas(iConfigSiconta).Fila("Concepto_Abonos"), lsTablas(iConfigSiconta).Fila("Cta_Ventas"), lsTablas(iConfigSiconta).Fila("Cta_Iva_Repercutido"), lsTablas(iConfigSiconta).Fila("Cta_Rec_Equivalencia"))
            End If

            If SDbl(aAlf(5).Text) + SDbl(aAlf(6).Text) Then
                If SDbl(aAlf(6).Text) >= SDbl(aAlf(5).Text) Then sBleer_Facturas("T", aAlf(5).Text, aAlf(6).Text, "FV", "D", "H", lsTablas(iConfigSiconta).Fila("Concepto_Tickets"), lsTablas(iConfigSiconta).Fila("Cta_Ventas"), lsTablas(iConfigSiconta).Fila("Cta_Iva_Repercutido"), lsTablas(iConfigSiconta).Fila("Cta_Rec_Equivalencia"))
            End If

            If SDbl(aAlf(7).Text) + SDbl(aAlf(8).Text) <> 0 Then
                If SDbl(aAlf(8).Text) >= SDbl(aAlf(7).Text) Then sBleer_Facturas("R", aAlf(7).Text, aAlf(8).Text, "AV", "H", "D", lsTablas(iConfigSiconta).Fila("Concepto_Tickets_Abono"), lsTablas(iConfigSiconta).Fila("Cta_Ventas"), lsTablas(iConfigSiconta).Fila("Cta_Iva_Repercutido"), lsTablas(iConfigSiconta).Fila("Cta_Rec_Equivalencia"))
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sBleer_Facturas(ByVal vTipo As String, ByVal vDesde As String, ByVal vHasta As String, ByVal vFab As String, ByVal vDebe As String, vHaber As String, ByVal vConceptoConta As String, ByVal vCuenta As String, ByVal vCuentaIva As String, ByVal vCuentaRepe As String)

        vFiltroPasadas = ""
        vNombreCliente = ""
        vNifCliente = ""

        Dim vHayPase As Boolean = False
        Dim vSQLCtaCliente As String = "isnull((select CtaContable from " & lsTablas(iCli).Tabla_Parseada & " where codigo=r.cliente),'') as CtaConta"
        Dim vFiltroPedirdatos = "isnull((Select PedirDatosAlb from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As PedirDatos”
        Dim vFiltroPlataforma = "isnull((Select Plataforma from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As Plataforma”
        Dim vFiltroNif = "isnull((Select NIF from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=R.Cliente),'') As vNif”
        Dim vFiltro As String = "(TIPODOC='" & vTipo & "' and serie='" & aAlf(0).Text & "' and numero>='" & vDesde & "' and numero<='" & vHasta & "')"

        If aChk(0).Checked = True Then
            vFiltroPasadas = " and PasadoConta='False'"
        End If

        Dim vSQL As String = "SELECT " & vSQLCtaCliente & "," & vFiltroPedirdatos & "," & vFiltroNif & "," & vFiltroPlataforma & ", * FROM " & lsTablas(IResu).Tabla_Parseada & " R  WHERE " & vFiltro & vFiltroPasadas & " order by numero"

        Application.DoEvents()
        Cursor = Cursors.WaitCursor
        pnInfo.Visible = True
        Application.DoEvents()

        Try

            fnAbreTablaAux(iAux1, Iresu, Me.Name)
            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False
                pnInfo.Text = "Pasando el Documento...: " & lsTablas(iAux1).Lector("TipoDoc") & "-" & lsTablas(iAux1).Lector("Serie") & "/" & lsTablas(iAux1).Lector("LetraSerie") & "-" & lsTablas(iAux1).Lector("Numero")
                Application.DoEvents()

                vNifCliente = lsTablas(iAux1).Lector("vNif")

                '========================================================================
                'LEER DATOS DEL CLIENTE DE LA CABeCERA
                '========================================================================                
                If lsTablas(iAux1).Lector("cliente") = "99999" Or lsTablas(iAux1).Lector("PedirDatos") = "S" Or lsTablas(iAux1).Lector("Plataforma") = True Then
                    vRegCab = lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla, "Factura='" & lsTablas(iAux1).Lector("TipoDoc") & "' and seriefac='" & lsTablas(iAux1).Lector("Serie") & "' and Nfactura='" & lsTablas(iAux1).Lector("Numero") & "'")
                    If IsNothing(vRegCab) = False Then
                        vNombreCliente = vRegCab("Nombre")
                        vNifCliente = vRegCab("NIF")
                    End If
                End If
                '========================================================================

                If vHayPase = False Then vHayPase = True

                sBgraba_Factruras(vTipo, vDesde, vHasta, vFab, vDebe, vHaber, vConceptoConta, vCuenta, vCuentaIva, vCuentaRepe)

            Loop

            lsTablas(iAux1).Lector_Cerrar()

            ' Marco las Facturas como pasadas a Siconta
            Try
                If vHayPase = True Then
                    vSQL = "UPDATE " & lsTablas(Iresu).Tabla_Parseada & " SET PasadoConta='True' WHERE " & vFiltro
                    If lsTablas(Iresu).Ejecuta_SQL_Conexion(vSQL) = False Then
                        sbERRORES(lsTablas(Iresu), Name, "[Tabla=" & lsTablas(Iresu).Tabla_Parseada & "][Tipo Doc=" & vTipo & "][Desde=" & vDesde & "][Hasta=" & vHasta & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Sub
                    End If
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Sub sBgraba_Factruras(ByVal vTipo As String, ByVal vDesde As String, ByVal vHasta As String, ByVal vFab As String, ByVal vDebe As String, vHaber As String, ByVal vConceptoConta As String, ByVal vCuenta As String, ByVal vCuentaIva As String, ByVal vCuentaRepe As String)

        Dim vNumeroCuenta As String = ""
        Dim vLiquido As Double = 0
        Dim vTotal As Double = 0
        Dim vTotal1 As Double = 0
        Dim vDife As Double = 0
        Dim vNapunte As Integer = 0
        Dim vNumApunteIva As Integer = 0
        Dim vCodIva As String = ""
        Dim vCtaSiconta As String = ""
        Dim vNumdigitos As Integer = 0

        Try

            ' Leo el Numerador de asientos
            sbLeer_Numerador_Siconta(vLLevaNumeroentrada)



            vCtaSiconta = lsTablas(iAux1).Lector("CtaConta")



            '---- Portes ----------------------------------------------
            vBasePortes = 0 : vIvaPortes = 0 : vRecPVerde = 0
            If lsTablas(iConfigSiconta).Fila("Cta_Portes") <> "" Then
                vBasePortes = lsTablas(iAux1).Lector("ImportePortes")
                If vBasePortes <> 0 Then
                    vIvaPortes = fnCalculoDecimales((vBasePortes * lsTablas(iAux1).Lector("IVA1") / 100), 2)
                    If lsTablas(iAux1).Lector("Rec1") <> 0 Then
                        vRecPortes = fnCalculoDecimales((vBasePortes * lsTablas(iAux1).Lector("Rec1") / 100), 2)
                    End If
                End If
            End If
            '-----------------------------------------------------------

            '---- Reciclajes -------------------------------------------
            VBasePverde = 0 : vIvaPVerde = 0 : vRecPVerde = 0
            If lsTablas(iConfigSiconta).Fila("Cta_Residuos") <> "" Then
                VBasePverde = lsTablas(iAux1).Lector("Impo_Recicla") + lsTablas(iAux1).Lector("Impo_Acumula")
                If VBasePverde <> 0 Then
                    vIvaPVerde = fnCalculoDecimales((VBasePverde * lsTablas(iAux1).Lector("IVA1") / 100), 2)
                    If lsTablas(iAux1).Lector("Rec1") <> 0 Then
                        vRecPVerde = fnCalculoDecimales((VBasePverde * lsTablas(iAux1).Lector("Rec1") / 100), 2)
                    End If
                End If
            End If
            '------------------------------------------------------------

            '---- Descuentos --------------------------------------
            vBaseDto1 = 0 : vBaseDto2 = 0 : vBaseDto3 = 0
            vIvaDto1 = 0 : vIvaDto2 = 0 : vIvaDto3 = 0
            vRecaDto1 = 0 : vRecaDto2 = 0 : vRecaDto3 = 0

            If lsTablas(iAux1).Lector("ImporteDto") <> 0 Then
                vPorceDto = fnCalculoDecimales((lsTablas(iAux1).Lector("ImporteDto") / lsTablas(iAux1).Lector("ImporteNeto")) * 100, 2)
            Else
                vPorceDto = 0
            End If
            '-------------------------------------------------------

            '---- Base 1 -----------------------------------------------
            vBase1 = lsTablas(iAux1).Lector("Base1")

            If lsTablas(iConfigSiconta).Fila("Cta_Portes") <> "" Then
                vBase1 = vBase1 - vBasePortes
            End If

            If lsTablas(iConfigSiconta).Fila("Cta_Residuos") <> "" Then
                vBase1 = vBase1 - VBasePverde
            End If

            vIva1 = 0
            vReca1 = 0

            If vBase1 <> 0 Then
                vIva1 = lsTablas(iAux1).Lector("ImporteIVA1")
                vReca1 = lsTablas(iAux1).Lector("ImporteRec1")
                If lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas") <> "" Then
                    vBase1 = fnCalculoDecimales(vBase1 / ((100 - vPorceDto) / 100), 2)
                    vIva1 = fnCalculoDecimales((vBase1 * lsTablas(iAux1).Lector("IVA1") / 100), 2)
                    'If lsTablas(iAux1).Lector("Rec1") <> 0 Then
                    If lsTablas(iAux1).Lector("ImporteRec1") <> 0 Then
                        If lsTablas(iAux1).Lector("Rec1") <> 0 Then vReca1 = fnCalculoDecimales((vBase1 * lsTablas(iAux1).Lector("Rec1") / 100), 2)
                    End If
                    vBaseDto1 = vBase1 - lsTablas(iAux1).Lector("Base1")
                    vIvaDto1 = vIva1 - lsTablas(iAux1).Lector("ImporteIVA1")
                    vRecaDto1 = vReca1 - lsTablas(iAux1).Lector("ImporteRec1")
                End If
            End If
            '-------------------------------------------------------

            '---- Base 2 -----------------------------------------------
            vBase2 = lsTablas(iAux1).Lector("Base2")
            vIva2 = lsTablas(iAux1).Lector("ImporteIVA2")
            vReca2 = lsTablas(iAux1).Lector("ImporteRec2")

            If vBase2 <> 0 Then
                If lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas") <> "" Then
                    vBase2 = fnCalculoDecimales(vBase2 / ((100 - vPorceDto) / 100), 2)
                    vIva2 = fnCalculoDecimales((vBase2 * lsTablas(iAux1).Lector("IVA2") / 100), 2)
                    'If lsTablas(iAux1).Lector("Rec2") <> 0 Then
                    If lsTablas(iAux1).Lector("ImporteRec2") <> 0 Then
                        If lsTablas(iAux1).Lector("Rec2") <> 0 Then vReca2 = fnCalculoDecimales((vBase2 * lsTablas(iAux1).Lector("Rec2") / 100), 2)
                    End If
                    vBaseDto2 = vBase2 - lsTablas(iAux1).Lector("Base2")
                    vIvaDto2 = vIva2 - lsTablas(iAux1).Lector("ImporteIVA2")
                    vRecaDto2 = vReca2 - lsTablas(iAux1).Lector("ImporteRec2")
                End If
            End If
            '------------------------------------------------------------

            '---- Base 3 -----------------------------------------------
            vBase3 = lsTablas(iAux1).Lector("Base3")
            vIva3 = lsTablas(iAux1).Lector("ImporteIVA3")
            vReca3 = lsTablas(iAux1).Lector("ImporteRec3")

            If vBase3 <> 0 Then
                If lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas") <> "" Then
                    vBase3 = fnCalculoDecimales(vBase3 / ((100 - vPorceDto) / 100), 2)
                    vIva3 = fnCalculoDecimales((vBase3 * lsTablas(iAux1).Lector("IVA3") / 100), 2)
                    'If lsTablas(iAux1).Lector("Rec3") <> 0 Then
                    If lsTablas(iAux1).Lector("ImporteRec3") <> 0 Then
                        If lsTablas(iAux1).Lector("Rec3") <> 0 Then vReca3 = fnCalculoDecimales((vBase3 * lsTablas(iAux1).Lector("Rec3") / 100), 2)
                    End If
                    vBaseDto3 = vBase3 - lsTablas(iAux1).Lector("Base3")
                    vIvaDto3 = vIva3 - lsTablas(iAux1).Lector("ImporteIVA3")
                    vRecaDto3 = vReca3 - lsTablas(iAux1).Lector("ImporteRec3")
                End If
            End If
            '------------------------------------------------------------

            If lsTablas(iAux1).Lector("Base1") + lsTablas(iAux1).Lector("Base2") + lsTablas(iAux1).Lector("Base3") <> 0 Then
                vLiquido = lsTablas(iAux1).Lector("ImporteNeto") + lsTablas(iAux1).Lector("ImportePortes") - lsTablas(iAux1).Lector("ImporteDto") + lsTablas(iAux1).Lector("ImporteIVA1") + lsTablas(iAux1).Lector("ImporteRec1") + lsTablas(iAux1).Lector("ImporteIVA2") + lsTablas(iAux1).Lector("ImporteRec2") + lsTablas(iAux1).Lector("ImporteIVA3") + lsTablas(iAux1).Lector("ImporteRec3") + lsTablas(iAux1).Lector("Impo_Recicla") + lsTablas(iAux1).Lector("Impo_Acumula")
            Else
                vLiquido = lsTablas(iAux1).Lector("ImporteNeto") + lsTablas(iAux1).Lector("ImportePortes") - lsTablas(iAux1).Lector("ImporteDto")
            End If

            vTotal = lsTablas(iAux1).Lector("Base1") + lsTablas(iAux1).Lector("ImporteIVA1") + lsTablas(iAux1).Lector("ImporteRec1") + lsTablas(iAux1).Lector("Base2") + lsTablas(iAux1).Lector("ImporteIVA2") + lsTablas(iAux1).Lector("ImporteRec2") + lsTablas(iAux1).Lector("Base3") + lsTablas(iAux1).Lector("ImporteIVA3") + lsTablas(iAux1).Lector("ImporteRec3")

            vTotal1 = vBase1 + vIva1 + vReca1 + vBase2 + vIva2 + vReca2 + vBase3 + vIva3 + vReca3 + vBasePortes + vIvaPortes + vRecPortes + VBasePverde + vIvaPVerde + vRecPVerde
            vTotal1 = vTotal1 - (vBaseDto1 + vIvaDto1 + vRecaDto1 + vBaseDto2 + vIvaDto2 + vRecaDto2 + vBaseDto3 + vIvaDto3 + vRecaDto3)

            vTotal1 = fnCalculoDecimales(vTotal1, 2)

            ' Miro si hay diferencia para sumarlo al primero
            vDife = 0
            If vTotal <> vTotal1 Then
                vDife = vTotal - vTotal1
                If vIva1 <> 0 Then
                    vIva1 = vIva1 + vDife
                ElseIf vIva2 <> 0 Then
                    vIva2 = vIva2 + vDife
                ElseIf vIva3 <> 0 Then
                    vIva3 = vIva3 + vDife
                End If
            End If



            ''concepto
            If lsTablas(iAux1).Lector("PedirDatos") = "S" Or lsTablas(iAux1).Lector("Plataforma") = True Then vConcepto = fnLeft(vNombreCliente, 25) Else vConcepto = vConceptoConta



#Region "Facturas-Abonos-Tickets_Abonos Tickets"
            '---- D1-168 -------
            'Graba_Asiento(vNumeroAsiento, 1, lsTablas(iAux1).Lector("Fecha"), "CI", Canal.Text, vFab, vCtaSiconta, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vLiquido, vDebe, "", vNumeroEntrada, 1)
            Graba_Asiento(vNumeroAsiento, 1, lsTablas(iAux1).Lector("Fecha"), "CI", Canal.Text, vFab, vCtaSiconta, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vLiquido, vDebe, "", vNumeroEntrada, 1, "")
            '-------------------



            '============================================================================================================
            ' Base 1
            '============================================================================================================
            If vBase1 <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec1") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1") + lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais")) '
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBase1, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBase1, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIva1 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIva1, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIva1, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If

                ' Recargo
                If vReca1 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vReca1, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vReca1, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '--------------------
                End If
            End If
            '============================================================================================================



            '============================================================================================================
            ' Base 2
            '============================================================================================================
            If vBase2 <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec2") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2") + lsTablas(iAux1).Lector("Rec2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2"), lsTablas(iAux1).Lector("Rec2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2"), lsTablas(iAux1).Lector("Rec2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBase2, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBase2, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIva2 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIva2, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIva2, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If

                ' Recargo
                If vReca2 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vReca2, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vReca2, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If
            End If
            '============================================================================================================



            '============================================================================================================
            ' Base 3
            '============================================================================================================
            If vBase3 <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec3") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3") + lsTablas(iAux1).Lector("Rec3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3"), lsTablas(iAux1).Lector("Rec3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3"), lsTablas(iAux1).Lector("Rec3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBase3, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBase3, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIva3 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIva3, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIva3, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If

                ' Recargo
                If vReca3 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vReca3, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vReca3, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If
            End If
            '============================================================================================================



            '============================================================================================================
            ' No Lleva Iva
            '============================================================================================================
            If vBase1 + vBase2 + vBase3 = 0 Then
                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                'vCodIva = fNCodigoIva("0", lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                vCodIva = fNCodigoIva("0", "0", lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vLiquido, vHaber, "99", vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuenta, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vLiquido, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------
            End If
            '============================================================================================================

#End Region

#Region "Descuentos"
            '============================================================================================================
            ' BASE DTO 1
            '============================================================================================================
            If vBaseDto1 <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec1") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1") + lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas"), vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBaseDto1, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas"), vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBaseDto1, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIvaDto1 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaDto1, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaDto1, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If

                ' Recargo
                If vRecaDto1 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecaDto1, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecaDto1, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If
            End If
            '============================================================================================================



            '============================================================================================================
            'BASE DTO 2
            '============================================================================================================
            If vBaseDto2 <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec2") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2") + lsTablas(iAux1).Lector("Rec2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2"), lsTablas(iAux1).Lector("Rec2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA2"), lsTablas(iAux1).Lector("Rec2"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas"), vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBaseDto2, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas"), vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBaseDto2, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIvaDto2 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaDto2, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaDto2, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If

                ' Recargo
                If vRecaDto2 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecaDto2, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecaDto2, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '--------------------
                End If
            End If
            '============================================================================================================



            '============================================================================================================
            'BASE DTO 3
            '============================================================================================================
            If vBaseDto3 <> 0 Then

                If lsTablas(iAux1).Lector("ImporteRec3") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3") + lsTablas(iAux1).Lector("Re31"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3"), lsTablas(iAux1).Lector("Rec3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA3"), lsTablas(iAux1).Lector("Rec3"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas"), vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBaseDto3, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Dtos_Ventas"), vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBaseDto3, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIvaDto3 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaDto3, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaDto3, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If


                ' Recargo
                If vRecaDto3 <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecaDto3, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecaDto3, vDebe, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If
            End If
            '============================================================================================================
#End Region

#Region "Portes"
            '============================================================================================================
            ' Portes
            '============================================================================================================
            If lsTablas(iConfigSiconta).Fila("Cta_Portes") <> "" And vBasePortes <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec1") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1") + lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Portes"), vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBasePortes, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Portes"), vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vBasePortes, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIvaPortes <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaPortes, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaPortes, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '--------------------
                End If

                ' Recargo
                If vRecPortes <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecPortes, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecPortes, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If
            End If
            '============================================================================================================
#End Region

#Region "Punto Verde"
            '============================================================================================================
            ' Punto Verde
            '============================================================================================================
            If lsTablas(iConfigSiconta).Fila("Cta_Residuos") <> "" And VBasePverde <> 0 Then
                If lsTablas(iAux1).Lector("ImporteRec1") <> 0 Then
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1") + lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"), True)
                Else
                    'vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                    vCodIva = fNCodigoIva(lsTablas(iAux1).Lector("IVA1"), lsTablas(iAux1).Lector("Rec1"), lsTablas(iAux1).Lector("Pais"), lsTablas(iAux1).Lector("UsarIvaPais"))
                End If

                vNapunte = vNapunte + 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Residuos"), vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, VBasePverde, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, lsTablas(iConfigSiconta).Fila("Cta_Residuos"), vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, VBasePverde, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                '-------------------

                ' Iva
                If vIvaPVerde <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaPVerde, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaIva, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vIvaPVerde, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '--------------------
                End If

                ' Recargo
                If vRecPVerde <> 0 Then
                    vNapunte = vNapunte + 100

                    '---- D1-168 -------
                    'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecPVerde, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva)
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "DI", Canal.Text, vFab, vCuentaRepe, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, vRecPVerde, vHaber, vCodIva, vNumeroEntrada, vNumApunteIva, "")
                    '-------------------
                End If
            End If
            '============================================================================================================
#End Region

#Region "Retenciones"
            '============================================================================================================
            ' Retenciones
            '============================================================================================================
            If lsTablas(iAux1).Lector("ImporteRet") <> 0 Then
                sbLeer_Numerador_Siconta(vLLevaNumeroentrada)

                vNapunte = 100
                vNumApunteIva = vNapunte

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "GE", Canal.Text, "", vCtaSiconta, vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, lsTablas(iAux1).Lector("ImporteRet"), vHaber, "", "", vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "GE", Canal.Text, "", vCtaSiconta, vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, lsTablas(iAux1).Lector("ImporteRet"), vHaber, "", "", vNumApunteIva, "")
                '-------------------

                vNapunte = vNapunte + 100

                '---- D1-168 -------
                'Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "GE", Canal.Text, "", lsTablas(iConfigSiconta).Fila("Cta_Retenciones"), vNifCliente, lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, lsTablas(iAux1).Lector("ImporteRet"), vDebe, "", "", vNumApunteIva)
                Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha"), "GE", Canal.Text, "", lsTablas(iConfigSiconta).Fila("Cta_Retenciones"), vNifCliente, vTipo & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("Numero"), lsTablas(iAux1).Lector("Fecha"), vConcepto, lsTablas(iAux1).Lector("ImporteRet"), vDebe, "", "", vNumApunteIva, "")
                '-------------------
            End If
            '============================================================================================================
#End Region

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    'Sub sBleer_Numerador() 'QUITAR (PASADO A "modConexionSiconta") - (21/12/2020)

    '    vNumeroAsiento = ""
    '    vNumeroEntrada = ""

    '    Try
    '        lsTablasSiconta(iNumSiconta).GetEqual("Codigo='1'")

    '        If lsTablasSiconta(iNumSiconta).Status = 0 Then
    '            '========================================================== 'D1-213
    '            'BLOQUEAR NUMERADOR DE SICONTA
    '            '==========================================================
    '            Do Until fnControlBloqueosSiconta(iNumSiconta, lsTablasSiconta(iNumSiconta).Fila("Id")) = False
    '                'bloqueo
    '            Loop
    '            '==========================================================

    '            vNumeroAsiento = Format(lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento").ToString.Trim + 1, "000000") : lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento") = vNumeroAsiento
    '            If vLLevaNumeroentrada = True Then
    '                vNumeroEntrada = Format(lsTablasSiconta(iNumSiconta).Fila("Numero_Repercutido").ToString.Trim + 1, "000000")
    '                lsTablasSiconta(iNumSiconta).Fila("Numero_Repercutido") = vNumeroEntrada
    '            End If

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

    '    lsTablasSiconta(iNumSiconta).DesBloquearRegistro()

    'End Sub

    Function fNCodigoIva_old(ByVal Tipoiva As String) As String

        'fNCodigoIva = ""

        'Try

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_1") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva1") + lsTablas(iConfigSiconta).Fila("Reca_Iva1") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_1") : Exit Function
        '    End If

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_2") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva2") + lsTablas(iConfigSiconta).Fila("Reca_Iva2") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_2") : Exit Function
        '    End If

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_3") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva3") + lsTablas(iConfigSiconta).Fila("Reca_Iva3") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_3") : Exit Function
        '    End If

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_4") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva4") + lsTablas(iConfigSiconta).Fila("Reca_Iva4") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_4") : Exit Function
        '    End If

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_5") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva5") + lsTablas(iConfigSiconta).Fila("Reca_Iva5") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_5") : Exit Function
        '    End If

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_6") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva6") + lsTablas(iConfigSiconta).Fila("Reca_Iva6") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_6") : Exit Function
        '    End If

        '    If lsTablas(iConfigSiconta).Fila("Tipo_Iva_7") <> "" Then
        '        If lsTablas(iConfigSiconta).Fila("Porce_Iva7") + lsTablas(iConfigSiconta).Fila("Reca_Iva7") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_7") : Exit Function
        '    End If


        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try



    End Function

    Function fNCodigoIva(ByVal Tipoiva As String, ByVal TipoRec As String, ByVal pPais As String, ByVal pUsarIvaPais As Boolean, ByVal Optional pTieneRecaargo As Boolean = False) As String

        Dim vPais As String = pPais ' Se guarda el pais
        Dim vRegIva As DataRow
        Dim vSQL As String = ""

        fNCodigoIva = ""

        Try

            If SDbl(Tipoiva) = 0 Then
                If lsTablas(iConfigSiconta).Fila("Tipo_Iva_1") <> "" Then
                    If lsTablas(iConfigSiconta).Fila("Porce_Iva1") + lsTablas(iConfigSiconta).Fila("Reca_Iva1") = Tipoiva Then fNCodigoIva = lsTablas(iConfigSiconta).Fila("Tipo_Iva_1") : Exit Function
                End If
            End If

            ' Se lee el Iva del pais que sea si se pone usar pais y sino se usa el de españa.
            If pPais <> "ES" And Not (pUsarIvaPais) Then vPais = "ES"


            'vSQL = "Select * From " & lsTablas(iIVA).Tabla_Parseada & " Where Pais='" & vPais & "' And Iva+Rec=" & Replace(Tipoiva, ",", ".")
            'vSQL = "Select * From " & lsTablas(iIVA).Tabla_Parseada & " Where Pais='" & vPais & "' And Iva=" & Replace(Tipoiva, ",", ".") & " And Rec = " & Replace(TipoRec, ",", ".")
            If Not pTieneRecaargo Then
                vSQL = "Select * From " & lsTablas(iIVA).Tabla_Parseada & " Where Pais='" & vPais & "' And Iva=" & Replace(Tipoiva, ",", ".")
            Else
                vSQL = "Select * From " & lsTablas(iIVA).Tabla_Parseada & " Where Pais='" & vPais & "' And Iva=" & Replace(Tipoiva, ",", ".") & " And Rec = " & Replace(TipoRec, ",", ".")
            End If

            vRegIva = lsTablas(iIVA).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegIva) Then
                If Not pTieneRecaargo Then
                    fNCodigoIva = vRegIva("Codigo_Contabilidad")
                Else
                    fNCodigoIva = vRegIva("Codigo_ContabilidadRec")
                End If
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Function

    Sub sbCalcula_Pase()
        Dim vSQL As String
        Dim vSqlFacturas As String = ""
        Dim vSqlAbonos As String = ""
        Dim vSqlTickets As String = ""
        Dim vSqlAtickets As String = ""

        aNum(0).Text = ""
        Try

            fnAbreTablaAux(iAux1, Iresu, Me.Name)

            vSqlFacturas = "(Select isnull(SUM(Base1),0) + isnull(SUM(ImporteIVA1),0) + isnull(SUM(ImporteRec1),0)+isnull(SUM(Base2),0) + isnull(SUM(ImporteIVA2),0) + isnull(SUM(ImporteRec2),0)+isnull(SUM(Base3),0) + isnull(SUM(ImporteIVA3),0) +isnull(SUM(ImporteRec3),0) + isnull(SUM(Impo_Recicla),0) +isnull(SUM(Impo_Acumula),0) - isnull(SUM(Impo_Recicla),0) - isnull(SUM( ImporteRet),0) FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE TipoDoc='F' AND Serie='" & aAlf(0).Text & "' and numero >='" & aAlf(1).Text & "' and numero <='" & aAlf(2).Text & "') as TotaFactura"
            vSqlAbonos = "(select isnull(SUM(Base1),0) + isnull(SUM(ImporteIVA1),0) + isnull(SUM(ImporteRec1),0)+isnull(SUM(Base2),0) + isnull(SUM(ImporteIVA2),0) + isnull(SUM(ImporteRec2),0)+isnull(SUM(Base3),0) + isnull(SUM(ImporteIVA3),0) +isnull(SUM(ImporteRec3),0) + isnull(SUM(Impo_Recicla),0) +isnull(SUM(Impo_Acumula),0) - isnull(SUM(Impo_Recicla),0) - isnull(SUM( ImporteRet),0) FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE TipoDoc='A' AND Serie='" & aAlf(0).Text & "' and numero >='" & aAlf(3).Text & "' and numero <='" & aAlf(4).Text & "') as TotAbonos"
            vSqlTickets = "(select isnull(SUM(Base1),0) + isnull(SUM(ImporteIVA1),0) + isnull(SUM(ImporteRec1),0)+isnull(SUM(Base2),0) + isnull(SUM(ImporteIVA2),0) + isnull(SUM(ImporteRec2),0)+isnull(SUM(Base3),0) + isnull(SUM(ImporteIVA3),0) +isnull(SUM(ImporteRec3),0) + isnull(SUM(Impo_Recicla),0) +isnull(SUM(Impo_Acumula),0) - isnull(SUM(Impo_Recicla),0) - isnull(SUM( ImporteRet),0) FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE TipoDoc='T' AND Serie='" & aAlf(0).Text & "' and numero >='" & aAlf(5).Text & "' and numero <='" & aAlf(6).Text & "') as ToTtickets"
            vSqlAtickets = "(select isnull(SUM(Base1),0) + isnull(SUM(ImporteIVA1),0) + isnull(SUM(ImporteRec1),0)+isnull(SUM(Base2),0) + isnull(SUM(ImporteIVA2),0) + isnull(SUM(ImporteRec2),0)+isnull(SUM(Base3),0) + isnull(SUM(ImporteIVA3),0) +isnull(SUM(ImporteRec3),0) + isnull(SUM(Impo_Recicla),0) +isnull(SUM(Impo_Acumula),0) - isnull(SUM(Impo_Recicla),0) - isnull(SUM( ImporteRet),0) FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE TipoDoc='K' AND Serie='" & aAlf(0).Text & "' and numero >='" & aAlf(7).Text & "' and numero <='" & aAlf(8).Text & "') as ToTAtickets"


            vSQL = "SELECT " & vSqlFacturas & "," & vSqlAbonos & "," & vSqlTickets & "," & vSqlAtickets


            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False

                aNum(0).Value = lsTablas(iAux1).Lector("TotaFactura") + lsTablas(iAux1).Lector("ToTtickets") - lsTablas(iAux1).Lector("TotAbonos") - lsTablas(iAux1).Lector("ToTAtickets")


            Loop



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()


    End Sub



#End Region

End Class
