Public Class FrmPasaDatosConta


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    
    Dim tOrgSiconta As SicoBBDD.BBDD.SQLServerBloqueos
    Dim vNumdigitos As Integer = 0
    Dim vNumdigitosConta As String

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCBanco As Integer = 0 'Col. Banco
    Dim vCdBanco As Integer = 1 'Col. nombre Banco
    Dim vCFecha As Integer = 2 'Col. Fecha
    Dim vCnRemesa As Integer = 3 'Col. Remesa
    Dim vCConta As Integer = 4 'Col. Contabilizado
    Dim vCOk As Integer = 5 'Col. Contabiliza
    '================================================

    Dim iLineaGrid As Integer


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
    Dim vNumeroAsiento As String
    Dim vNumeroEntrada As String
    Dim vBaseDto1, vBaseDto2, vBaseDto3 As Double
    Dim vIvaDto1, vIvaDto2, vIvaDto3 As Double
    Dim vRecaDto1, vRecaDto2, vRecaDto3 As Double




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

    Private Sub me_aAlf_SicoText_Boton_OnClick(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try



            Select Case vIndice
                Case 0, 1, 2, 3, 4
                    vIdxTablaBusca = iSubCuenta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 5

                    vIdxTablaBusca = iSubCuenta

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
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
            sbOnERROR(Name, ex.Message)
        End Try


    End Sub

    Private Sub me_aAlf_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        Try
            vIndice = aAlf.Index(sender)
            Select Case vIndice
                Case 0, 1, 2, 3, 4
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        If Len(aAlf(vIndice).Text) < vNumdigitosConta Then aAlf(vIndice).Text = RellenaCta(aAlf(vIndice).Text)
                    End If

                Case 5

                    If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                    If aAlf(vIndice).Text <> "" Then
                        If Len(aAlf(vIndice).Text) < vNumdigitosConta Then aAlf(vIndice).Text = RellenaCta(aAlf(vIndice).Text)
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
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
                    sBleer()

                    Application.DoEvents()
                    Cursor = Cursors.Default
                    pnInfo.Text = ""
                    Application.DoEvents()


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

            FocoG.Left = -100000

            If fnAbrirTablas() = False Then vSalir = True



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

        MsgBox("¡¡ATENCION!!" & vbCrLf & "Debe hacer una Copia de Seguridad de << SicontaPYME >> antes de ejecutar este proceso.", MsgBoxStyle.Information)



        sBcargaEmpresas()

        Alf_00.MaxLength = vNumdigitosConta
        Alf_00.SetMaxLength_EnEjecucion()
        Alf_01.MaxLength = vNumdigitosConta
        Alf_01.SetMaxLength_EnEjecucion()
        Alf_02.MaxLength = vNumdigitosConta
        Alf_02.SetMaxLength_EnEjecucion()
        Alf_03.MaxLength = vNumdigitosConta
        Alf_03.SetMaxLength_EnEjecucion()
        Alf_04.MaxLength = vNumdigitosConta
        Alf_04.SetMaxLength_EnEjecucion()
        Alf_05.MaxLength = vNumdigitosConta
        Alf_05.SetMaxLength_EnEjecucion()

        vNumdigitos = vNumdigitosConta

        aAlf(0).Text = "700" + StrDup(vNumdigitos - 3, "0")
        aAlf(1).Text = "708" + StrDup(vNumdigitos - 3, "0")
        aAlf(2).Text = "600" + StrDup(vNumdigitos - 3, "0")
        aAlf(3).Text = "608" + StrDup(vNumdigitos - 3, "0")


        aAlf(0).Focus()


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
                If lsTablasSiconta(iEmpreSiconta).Status = 0 Then
                    vNumdigitosConta = lsTablasSiconta(iEmpreSiconta).Fila("Numerodigitos")
                End If
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sBleer()
        Try

            ' Leo la Empresa para saber si lleva el numero de entrada


            lsTablasSiconta(iEmpreSiconta).GetEqual("Codigo='" & CboEmpresa.Text.Substring(0, 4) & "'")
            If lsTablasSiconta(iEmpreSiconta).Status = 0 Then
                vNumdigitosConta = lsTablasSiconta(iEmpreSiconta).Fila("Numerodigitos")
            End If

            sBleer_Cuentas()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Sub sBleer_Cuentas()

        Dim vSQL As String = ""
        Dim vCtaSiconta As String = ""
        Dim vCadenaAuxiliar As String = vConfig.CadenaConexion
        Dim vCon As New SqlClient.SqlConnection(vCadenaAuxiliar.Replace(";DATABASE=" & sqlConexion.Database & ";", ";DATABASE=MASTER;"))
        vCon.Open()
        Dim vSQLCommand As New SqlClient.SqlCommand("", vCon)

        Dim vNumdigitos As Integer = 0


        Application.DoEvents()

        Cursor = Cursors.WaitCursor

        pnInfo.Text = "Pasando Datos a Contabilidad..."

        Application.DoEvents()

        Try

            vNumdigitos = vNumdigitosConta - 7

            '=====================================================================================================
            ' Clientes
            '=====================================================================================================
            Try
                vSQL = "insert into sicontapyme.dbo." & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " (Cta,
                              Nombre_Comercial,
                              Cta_Ventas_Compras,
                              Cta_Abonos,
                              Razon_Social,
                              Direccion,
                              Poblacion,
                              C_Postal,
                              Provincia,
                              Nif,
                              SG,
                              Declarado_Menor,
                              Cta_Seguros,
                              Cta_Arrendamiento,
                              Actualiza_Nif,
                              Bloquear_Cta,
                              Pais,
                              CIdenti,
                              CtaInversion,
                              Fecha_InicioInver,
                              Criteriocaja,
                              CtaIntraExtra,
                              Prorrata_Anual)
                       select  CtaContable, NombreComercial, '" & aAlf(0).Text & "','" & aAlf(1).Text & "',iif(RazonSocial='',NombreComercial,RazonSocial),Direccion,Poblacion,CP,Provincia,NIF,'','','','','N','',IIF(pais='','ES',SUBSTRING(pais,1,2)),'','',0,'',TipoCuenta,0 FROM " & sqlConexion.Database & ".dbo." & lsTablas(iCli).Tabla_Parseada & " where Codigo=FacturarA and CtaContable<>'' and CtaContable NOT IN (select cta from Sicontapyme.dbo." & lsTablasSiconta(iSubCuenta).Tabla_Parseada & ")"

                vSQLCommand.CommandText = vSQL

                If vSQLCommand.ExecuteNonQuery() <> 0 Then
                    sbGrabarAccionUsuario(Name, "Pasando Clientes a Contabilidad.", vCodOper, "")
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Pasando nuevos clientes] [vSQL=" & vSQL & "] - " & ex.ToString)
            End Try
            '=====================================================================================================



            '=====================================================================================================
            ' Proveedores
            '=====================================================================================================
            Try
                vSQL = "insert into sicontapyme.dbo." & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " (Cta,
                              Nombre_Comercial,
                              Cta_Ventas_Compras,
                              Cta_Abonos,
                              Razon_Social,
                              Direccion,
                              Poblacion,
                              C_Postal,
                              Provincia,
                              Nif,
                              SG,
                              Declarado_Menor,
                              Cta_Seguros,
                              Cta_Arrendamiento,
                              Actualiza_Nif,
                              Bloquear_Cta,
                              Pais,
                              CIdenti,
                              CtaInversion,
                              Fecha_InicioInver,
                              Criteriocaja,
                              CtaIntraExtra,
                              Prorrata_Anual)
                       select  CtaContable, NombreComercial, '" & aAlf(2).Text & "','" & aAlf(3).Text & "',IIF(RazonSocial='',NombreComercial,RazonSocial),Direccion,Poblacion,CP,Provincia,NIF,'','','','','N','',IIF(pais='','ES',SUBSTRING(pais,1,2)),'','',0,'','',0 FROM " & sqlConexion.Database & ".dbo." & lsTablas(iPro).Tabla_Parseada & " where CtaContable<>'' and CtaContable NOT IN (select cta from Sicontapyme.dbo." & lsTablasSiconta(iSubCuenta).Tabla_Parseada & ")"

                vSQLCommand.CommandText = vSQL

                If vSQLCommand.ExecuteNonQuery() <> 0 Then
                    sbGrabarAccionUsuario(Name, "Pasando Proveedores a Contabilidad.", vCodOper, "")
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Pasando nuevos proveedores] [vSQL=" & vSQL & "] - " & ex.ToString)
            End Try
            '=====================================================================================================



            '=====================================================================================================
            ' Acreedores
            '=====================================================================================================
            Try
                vSQL = "insert into sicontapyme.dbo." & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " (Cta,
                              Nombre_Comercial,
                              Cta_Ventas_Compras,
                              Cta_Abonos,
                              Razon_Social,
                              Direccion,
                              Poblacion,
                              C_Postal,
                              Provincia,
                              Nif,
                              SG,
                              Declarado_Menor,
                              Cta_Seguros,
                              Cta_Arrendamiento,
                              Actualiza_Nif,
                              Bloquear_Cta,
                              Pais,
                              CIdenti,
                              CtaInversion,
                              Fecha_InicioInver,
                              Criteriocaja,
                              CtaIntraExtra,
                              Prorrata_Anual)
                       select  CtaContable, NombreComercial, '" & aAlf(4).Text & "','" & aAlf(5).Text & "',iif(RazonSocial='',NombreComercial,RazonSocial),Direccion,Poblacion,CP,Provincia,NIF,'','','','','N','','','','',0,'','',0 FROM " & sqlConexion.Database & ".dbo." & lsTablas(iAcr).Tabla_Parseada & " where CtaContable<>'' and CtaContable NOT IN (select cta from Sicontapyme.dbo." & lsTablasSiconta(iSubCuenta).Tabla_Parseada & ")"

                vSQLCommand.CommandText = vSQL

                If vSQLCommand.ExecuteNonQuery <> 0 Then
                    sbGrabarAccionUsuario(Name, "Pasando Acreedores a Contabilidad.", vCodOper, "")
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Pasando nuevos Acreedores] [vSQL=" & vSQL & "] - " & ex.ToString)
            End Try
            '=====================================================================================================



            '=====================================================================================================
            ' Miro si los tiene que volver a pasar
            '=====================================================================================================
            If aChk(0).Checked = True Then

                Application.DoEvents()

                '---- Clientes --------------------------------------------------------------------
                pnInfo.Text = "Pasando Datos Clientes..."

                Application.DoEvents()

                vSQL = "Select * FROM " & lsTablas(iCli).Tabla_Parseada & " Order by Codigo "

                lsTablas(iCli).Lector_Cargar(vSQL)

                Try
                    Do Until lsTablas(iCli).Lector.Read = False

                        'vCtaSiconta = "43" + StrDup(vNumdigitos, "0") & lsTablas(iCli).Lector("Codigo")

                        If lsTablasSiconta(iSubCuenta).Ejecuta_SQL_Conexion("Update " & lsTablasSiconta(iSubCuenta).Tabla_Parseada &
                                                                                                     "Set Nombre_Comercial = '" & Replace(lsTablas(iCli).Lector("NombreComercial"), "'", "''") & "'," &
                                                                                                     "Cta_Ventas_Compras = '" & aAlf(0).Text & "'" & "," &
                                                                                                     "Cta_Abonos = '" & aAlf(1).Text & "'" & "," &
                                                                                                     "Razon_Social = '" & IIf(lsTablas(iCli).Lector("RazonSocial") = "", Replace(lsTablas(iCli).Lector("NombreComercial"), "'", "''"), Replace(lsTablas(iCli).Lector("RazonSocial"), "'", "''")) & "'," &
                                                                                                     "Direccion = '" & Replace(lsTablas(iCli).Lector("Direccion"), "'", "''") & "'," &
                                                                                                     "Poblacion = '" & Replace(lsTablas(iCli).Lector("Poblacion"), "'", "''") & "'," &
                                                                                                     "C_Postal = '" & lsTablas(iCli).Lector("CP") & "'," &
                                                                                                     "Provincia = '" & Replace(lsTablas(iCli).Lector("Provincia"), "'", "''") & "'," &
                                                                                                     "Nif = '" & lsTablas(iCli).Lector("NIF") & "'," &
                                                                                                     "Pais = '" & IIf(lsTablas(iCli).Lector("Pais").ToString.Trim = "", "ES", fnLeft(lsTablas(iCli).Lector("Pais"), 2)) & "'" &
                                                                                              " WHERE Cta='" & lsTablas(iCli).Lector("CtaContable") & "'") = False Then
                            sbERRORES(lsTablasSiconta(iSubCuenta), Name, "[Error al actualizar clientes] - " & lsTablasSiconta(iSubCuenta).ErrorDesc, False)
                            MsgBox("Error al actualizar las Ctas. de Cliente." & vbCrLf & lsTablasSiconta(iSubCuenta).ErrorDesc, MsgBoxStyle.Critical)
                        Else
                            sbGrabarAccionUsuario("Actualiza Ctas. Cliente", "Registro de " & lsTablasSiconta(iSubCuenta).Tabla & " Actualizando Subcuentas.", vCodOper, "[Subcuenta=" & lsTablas(iCli).Lector("CtaContable") & "]")
                        End If
                    Loop

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

                lsTablas(iCli).Lector.Close()
                '--------------------------------------------------------------------------------------

                Application.DoEvents()

                '---- Proveedores ---------------------------------------------------------------------
                pnInfo.Text = "Pasando Datos Proveedores..."

                Application.DoEvents()

                vSQL = "Select * FROM " & lsTablas(iPro).Tabla_Parseada & " Order by Codigo "

                lsTablas(iPro).Lector_Cargar(vSQL)

                Try
                    Do Until lsTablas(iPro).Lector.Read = False

                        'vCtaSiconta = "40" + StrDup(vNumdigitos, "0") & lsTablas(iPro).Lector("Codigo")

                        If lsTablasSiconta(iSubCuenta).Ejecuta_SQL_Conexion("Update " & lsTablasSiconta(iSubCuenta).Tabla_Parseada &
                                                                                                     "Set Nombre_Comercial = '" & Replace(lsTablas(iPro).Lector("NombreComercial"), "'", "''") & "'," &
                                                                                                     "Cta_Ventas_Compras = '" & aAlf(2).Text & "'," &
                                                                                                     "Cta_Abonos = '" & aAlf(3).Text & "'," &
                                                                                                     "Razon_Social = '" & Replace(lsTablas(iPro).Lector("RazonSocial"), "'", "''") & "'," &
                                                                                                     "Direccion = '" & Replace(lsTablas(iPro).Lector("Direccion"), "'", "''") & "'," &
                                                                                                     "Poblacion = '" & Replace(lsTablas(iPro).Lector("Poblacion"), "'", "''") & "'," &
                                                                                                     "C_Postal = '" & lsTablas(iPro).Lector("CP") & "'," &
                                                                                                     "Provincia = '" & Replace(lsTablas(iPro).Lector("Provincia"), "'", "''") & "'," &
                                                                                                     "Nif = '" & lsTablas(iPro).Lector("NIF") & "'," &
                                                                                                     "Pais = '" & IIf(lsTablas(iPro).Lector("Pais").ToString.Trim = "", "ES", fnLeft(lsTablas(iPro).Lector("Pais"), 2)) & "'" &
                                                                                             " WHERE Cta='" & lsTablas(iPro).Lector("CtaContable") & "'") = False Then
                            sbERRORES(lsTablasSiconta(iSubCuenta), Name, "[Error al actualizar proveedores] - " & lsTablasSiconta(iSubCuenta).ErrorDesc, False)
                            MsgBox("Error al actualizar las Ctas. de Proveedores." & vbCrLf & lsTablasSiconta(iSubCuenta).ErrorDesc, MsgBoxStyle.Critical)
                        Else
                            sbGrabarAccionUsuario("Actualiza Ctas. Proveedores", "Registro de " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " Actualizando Subcuentas.", vCodOper, "[Subcuenta=" & lsTablas(iPro).Lector("CtaContable") & "]")
                        End If
                    Loop

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Actualizando Proveedores][vSQL=" & vSQL & "] - " & ex.ToString)
                End Try

                lsTablas(iPro).Lector.Close()
                '---------------------------------------------------------------------------------------------------

                Application.DoEvents()


                '---- Acreedores ------------------------------------------------------------------------------------
                pnInfo.Text = "Pasando datos Acreedores..."

                Application.DoEvents()

                vSQL = "Select * FROM " & lsTablas(iAcr).Tabla_Parseada & " Order by Codigo "

                lsTablas(iAcr).Lector_Cargar(vSQL)

                Try
                    Do Until lsTablas(iAcr).Lector.Read = False

                        'vCtaSiconta = "41" + StrDup(vNumdigitos, "0") & lsTablas(iAcr).Lector("Codigo")

                        If lsTablasSiconta(iSubCuenta).Ejecuta_SQL_Conexion("Update " & lsTablasSiconta(iSubCuenta).Tabla_Parseada &
                                                                                                     "Set Nombre_Comercial = '" & Replace(lsTablas(iAcr).Lector("NombreComercial"), "'", "''") & "'," &
                                                                                                     "Cta_Ventas_Compras = '" & aAlf(4).Text & "'," &
                                                                                                     "Cta_Abonos = '" & aAlf(5).Text & "'," &
                                                                                                     "Razon_Social = '" & Replace(lsTablas(iAcr).Lector("RazonSocial"), "'", "''") & "'," &
                                                                                                     "Direccion = '" & Replace(lsTablas(iAcr).Lector("Direccion"), "'", "''") & "'," &
                                                                                                     "Poblacion = '" & Replace(lsTablas(iAcr).Lector("Poblacion"), "'", "''") & "'," &
                                                                                                     "C_Postal = '" & lsTablas(iAcr).Lector("CP") & "'," &
                                                                                                     "Provincia = '" & Replace(lsTablas(iAcr).Lector("Provincia"), "'", "''") & "'," &
                                                                                                     "Nif = '" & lsTablas(iAcr).Lector("NIF") & "'" &
                                                                                              " WHERE Cta='" & lsTablas(iAcr).Lector("CtaContable") & "'") = False Then
                            sbERRORES(lsTablasSiconta(iSubCuenta), Name, lsTablasSiconta(iSubCuenta).ErrorDesc, False)
                            MsgBox("Error al actualizar las Ctas. de Acreedores." & vbCrLf & lsTablasSiconta(iSubCuenta).ErrorDesc, MsgBoxStyle.Critical)
                        Else
                            sbGrabarAccionUsuario("Actualiza Ctas. Acreedores", "Registro de " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " Actualizando Subcuentas.", vCodOper, "[Subcuenta=" & lsTablas(iAcr).Lector("CtaContable") & "]")
                        End If
                    Loop

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Actualizando datos Acreedores][vSQL=" & vSQL & "] - " & ex.ToString)
                End Try

                lsTablas(iAcr).Lector.Close()
                '------------------------------------------------------------------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        vCon.Close()
        vSQLCommand.Dispose()

    End Sub

    Function RellenaCta(ByVal Cuenta As String) As String
        Dim NumeroCta As String = ""
        Dim Posi As Integer = 0
        RellenaCta = ""
        NumeroCta = Mid$(Cuenta, 4, 5) : Posi = InStr(NumeroCta, "?")
        If Posi <> 0 Then NumeroCta = fnLeft(NumeroCta, Posi - 1)
        NumeroCta = NumeroCta.PadLeft(vNumdigitos - 3, "0")
        RellenaCta = fnLeft(Cuenta, 3) + NumeroCta
    End Function


#End Region

End Class
