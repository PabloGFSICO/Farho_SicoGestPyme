Public Class frmImpresionEtiquetasRFID



#Region "Definiciones"
    Dim peF2Art As ePermisosEspeciales

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************        

    Dim vTipoImpresora As String = ""

    Dim vRegArt As DataRow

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

    Private Sub Me_aAlf_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        vIndice = aAlf.Index(sender)

        If vIndice = 1 Then
            If e.KeyCode = Keys.Enter Then
                If MsgBox("¿Imprimir " & aAlf(1).Text & " etiqueta nuevas de Aluminio?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub
                sbImprimirNuevasAluminio()
            End If
        End If

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'reimprimir
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                End If



            Case 1 'cantidad a imprimir
                If SDbl(aAlf(vIndice).Text) = 0 Then aAlf(vIndice).Text = "1"



            Case 3 'referencia carenado                
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "Referencia='" & aAlf(vIndice).Text & "'")
                If IsNothing(vRegArt) = True Then
                    aAlf(vIndice).Text = ""
                    pnDesCarenado.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                Else
                    pnDesCarenado.Text = vRegArt("descripcion")
                End If



            Case 5 'referencia emisor
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "Referencia='" & aAlf(vIndice).Text & "'")
                If IsNothing(vRegArt) = True Then
                    aAlf(vIndice).Text = ""
                    pnDesEmisor.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                Else
                    pnDesEmisor.Text = vRegArt("descripcion")
                End If



            Case 6 'nº serie P.Comercial
                '---- Buscar la descripción del P.Comercial ------
                Dim vReg As DataRow
                Dim vSQLDescripcion As String = "(select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=p.referencia) as Descripcion"
                Dim vSQL As String = "select NSErie,Referencia," & vSQLDescripcion & " from " & lsTablas(iPCo).Tabla_Parseada & " p where nserie='" & strTipoTag.PComercial & aAlf(6).Text & "'"

                Try

                    vReg = lsTablas(iPCo).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = True Then
                        pnDesPComercial.Text = "<< NUEVO >>"
                    Else
                        pnDesPComercial.Tag = vReg("referencia")
                        pnDesPComercial.Text = vReg("DESCRIPCION")
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                End Try

                vReg = Nothing
                '-------------------------------------------------
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 3 'referencia carenado
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt
                    vFiltroBusca = "SubTipo='C'"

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



                Case 5 'referencia emisor
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt
                    vFiltroBusca = "Tipo='TR'"

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(4).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick
        Dim vNSerie As String = ""

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'imprimir
                    '*************************************************************************************************************************************************
                    'prueba de impresion
                    '*************************************************************************************************************************************************
                    ''=====================================================================
                    ''IMPRIMIR ETIQUETA EMBALAJE
                    ''=====================================================================
                    'Try
                    '    sbImprimirEtiquetaEmbalaje("FRHE19422910001", "001")
                    'Catch ex As Exception
                    '    sbOnERROR("modFabricacion", ex.Message, "[Imprimiendo etiqueta] - [NTag=" & "]")
                    'End Try
                    ''=====================================================================

                    'Exit Sub
                    '*****************************************************************************************************************


                    Select Case tb.SelectedIndex
                        Case 0 'etiqueta aluminios
                            If OptReimprimir.Checked = True Then
                                '=======================================================
                                'REIMPRESION
                                '=======================================================
                                If aAlf(0).Text = "" Then
                                    MsgBox("Introducir código a reimprimir.", MsgBoxStyle.Exclamation)
                                    aAlf(0).Focus()
                                    Exit Sub
                                End If
                                '=======================================================

                                If MsgBox("¿Reimprimir etiqueta de Aluminio?" & vbCrLf & vbCrLf & "'" & aAlf(0).Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                                '=======================================================
                                'SELECCIONAR IMPRESORA RFID
                                '=======================================================
                                vTipoImpresora = fnSeleccionarImpresoraRFID()
                                If vTipoImpresora = "" Then Exit Sub 'nombre del archivo .BAT que ejecuta la impresión en la impresora indicada
                                '=======================================================

                                'vNSerie = fnCrearNSerieAluminio(aAlf(0).Text) '#borrar# (15/03/2020)
                                vNSerie = strTipoTag.Aluminio & aAlf(0).Text.PadLeft(4, "0")

                                '---- CREAR ARCHIVO .ZPL ---------------------------------                                
                                If fnCrearAluminioZPL(False, vNSerie, vTipoImpresora) = False Then
                                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                End If
                                '---------------------------------------------------------

                                sbImprimirEtiquetaRFID(vTipoImpresora) 'IMPRIMIR                                
                            Else
                                '=======================================================
                                'IMPRESION ETIQUETAS NUEVAS
                                '=======================================================                                
                                If MsgBox("¿Imprimir " & aAlf(1).Text & " etiqueta nuevas de Aluminio?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                                sbImprimirNuevasAluminio()
                            End If

                            MsgBox("Proceso finalizado.", MsgBoxStyle.Information)

                            If OptReimprimir.Checked = True Then aAlf(0).Focus()
                            If OptImprimir.Checked = True Then aAlf(1).Focus()



                        Case 1 'etiqueta carenados
                            '=======================================================
                            'COMPROBAR DATOS
                            '=======================================================                                
                            If aAlf(3).Text = "" Then
                                MsgBox("Introducir 'Referencia' de carenado.", MsgBoxStyle.Exclamation)
                                aAlf(3).Focus()
                                Exit Sub
                            End If

                            If aAlf(2).Text = "" Then
                                MsgBox("Introducir código a imprimir.", MsgBoxStyle.Exclamation)
                                aAlf(2).Focus()
                                Exit Sub
                            End If

                            If aAlf(2).Text.Length < 11 Then
                                MsgBox("Código no valido." & vbCrLf & "Introducir los últimos 11 dígitos del código que desea reimprimir.", MsgBoxStyle.Exclamation)
                                aAlf(2).Focus()
                                Exit Sub
                            End If
                            '=======================================================                                



                            vNSerie = strTipoTag.Carenado & aAlf(2).Text
                            If MsgBox("¿Reimprimir etiqueta de Carenado?" & vbCrLf & vbCrLf & "'" & vNSerie & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub



                            '=======================================================
                            'SELECCIONAR IMPRESORA RFID
                            '=======================================================                                
                            vTipoImpresora = fnSeleccionarImpresoraRFID()
                            If vTipoImpresora = "" Then Exit Sub
                            '=======================================================                                



                            '=====================================================================
                            'CREAR FICHERO "FRHC.ZPL"
                            '=====================================================================
                            Try

                                If fnCrearCarenadoZPL(aAlf(3).Text, pnDesCarenado.Text, vNSerie, vTipoImpresora,) = False Then
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                    Exit Sub
                                End If

                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                            End Try
                            '=====================================================================

                            sbImprimirEtiquetaRFID(vTipoImpresora)

                            MsgBox("Proceso finalizado.", MsgBoxStyle.Information)



                        Case 2 'etiqueta emisor/embalaje
                            '=======================================================
                            'COMPROBAR DATOS
                            '=======================================================                                
                            If aAlf(5).Text = "" Then
                                MsgBox("Introducir 'Referencia' de emisor.", MsgBoxStyle.Exclamation)
                                aAlf(5).Focus()
                                Exit Sub
                            End If

                            If aAlf(4).Text = "" Then
                                MsgBox("Introducir código a imprimir.", MsgBoxStyle.Exclamation)
                                aAlf(4).Focus()
                                Exit Sub
                            End If

                            If aAlf(4).Text.Length < 11 Then
                                MsgBox("Código no valido." & vbCrLf & "Introducir los últimos 11 dígitos del código que desea reimprimir.", MsgBoxStyle.Exclamation)
                                aAlf(4).Focus()
                                Exit Sub
                            End If
                            '=======================================================                                



                            '---- comprobar tipo etiqueta seleccionada ---------------------
                            vNSerie = strTipoTag.Emisor & aAlf(4).Text
                            If aOpt(0).Checked = True Then 'RFID
                                If MsgBox("¿Reimprimir etiqueta RFID de Emisor?" & vbCrLf & vbCrLf & "'" & vNSerie & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                                '===================================================================================================
                                'SELECCIONAR IMPRESORA RFID
                                '===================================================================================================
                                vTipoImpresora = fnSeleccionarImpresoraRFID()
                                If vTipoImpresora = "" Then Exit Sub
                                '===================================================================================================



                                '=====================================================================
                                'CREAR FICHERO "FRHE.ZPL"
                                '=====================================================================
                                Try

                                    If fnCrearEmisorZPL(aAlf(5).Text, pnDesEmisor.Text, vNSerie, vRegArt("vatios"), vRegArt("voltaje"), vRegArt("CodBarras"), vTipoImpresora, False) = False Then
                                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                        Exit Sub
                                    End If

                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                                End Try
                                '=====================================================================

                                sbImprimirEtiquetaRFID(vTipoImpresora)



                            Else 'EMBALAJE
                                If MsgBox("¿Reimprimir etiqueta de Embalaje?" & vbCrLf & vbCrLf & "'" & vNSerie & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                                If vConfig.ImpresionRFID Then 'ETIQUETA RFID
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

                                    ' Eduardo 23/09/2021
                                    ' Para sacar Letras que van cuando sean adicionales u opcionales en vez de la A y la O
                                    Dim vSQL_TxtEtiAdicionales As String = ""
                                    Dim vSQL_TxtEtiOpcionales As String = ""
                                    ' ********************

                                    For a As Short = vAnoCurso - 1 To vAnoCurso
                                        vTablaEscandalloOF = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
                                        vSQL_Adicionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof) as Adicionales"
                                        vSQL_Opcionales = "(select count(id) from " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof) as Opcionales"

                                        ' Eduardo 23/09/2021
                                        ' Saco solo el primero
                                        vSQL_TxtEtiAdicionales = "isnull((select TextoEti_Adicionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=(Select Top 1 Referencia FROM " & vTablaEscandalloOF & " where tipo='A' and numeroof=e.numeroof)),'') As TxtAdicionales"
                                        vSQL_TxtEtiOpcionales = "isnull((Select TextoEti_Opcionales from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=(Select Top 1 Referencia FROM " & vTablaEscandalloOF & " where tipo='O' and numeroof=e.numeroof)),'') As TxtOpcionales"
                                        '*****

                                        If fnExisteTabla(vTablaEscandalloOF) = True Then
                                            'vSQL = "SELECT " & vSQL_Adicionales & "," & vSQL_Opcionales & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & vNSerie & "'"
                                            vSQL = "Select " & vSQL_Adicionales & "," & vSQL_Opcionales & "," & vSQL_TxtEtiAdicionales & "," & vSQL_TxtEtiOpcionales & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where nserie='" & vNSerie & "'"

                                            vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                                            If IsNothing(vReg) = False Then

                                                If vReg("Adicionales") > 0 Then
                                                    If vReg("TxtAdicionales").ToString.Trim <> "" Then vValorOA = vValorOA & "[" & vReg("TxtAdicionales") & "]" Else vValorOA = vValorOA & "[A]" 'triangulo
                                                End If
                                                If vReg("Opcionales") > 0 Then
                                                    If vReg("TxtOpcionales").ToString.Trim <> "" Then vValorOA = vValorOA & "[" & vReg("TxtOpcionales") & "]" Else vValorOA = vValorOA & "[O]" 'circulo                        
                                                End If

                                                If vReg("Adicionales") > 0 Or vReg("opcionales") > 0 Then Exit For
                                            End If
                                        End If
                                    Next

                                    vReg = Nothing
                                    '----------------------------------------------------------------------------------------
                                    '================================================================================



                                    '===================================================================================================
                                    'SELECCIONAR IMPRESORA RFID
                                    '===================================================================================================
                                    vTipoImpresora = fnSeleccionarImpresoraRFID()
                                    If vTipoImpresora = "" Then Exit Sub
                                    '===================================================================================================



                                    '=====================================================================
                                    'CREAR FICHERO ".ZPL"
                                    '=====================================================================
                                    Try

                                        If fnCrearEmisorZPL(aAlf(5).Text, pnDesEmisor.Text, vNSerie, vRegArt("vatios"), vRegArt("voltaje"), vRegArt("CodBarras"), vTipoImpresora, False, True, vValorOA) = False Then
                                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                            Exit Sub
                                        End If

                                    Catch ex As Exception
                                        sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                                    End Try
                                    '=====================================================================

                                    sbImprimirEtiquetaRFID(vTipoImpresora)
                                Else 'ETIQUETA NORMAL
                                    '===================================================================================================
                                    'INICIALIZAR IMPRESION DE ETIQUETAS
                                    '===================================================================================================
                                    sbCargaClavesEtiquetas()
                                    ImpresionEtiquetas.Etiquetas.Inicializar_Imprime_Etiquetas_Barras(vConfig.CadenaConexion, "", vCodEmpre & "CabeceraEtiquetas", vCodEmpre & "DetalleEtiquetas")
                                    ImpresionEtiquetas.Etiquetas.sbCargaClaves(tbClaveEtiquetas)
                                    'ImpresionEtiquetas.Etiquetas.Tablas_Disenador.Add(New SicoClases.General.ValorPar(vCodEmpre & vAnoCurso & "Articulos", "Articulos"))
                                    ImpresionEtiquetas.Etiquetas.vModoBusqueda = vModoBusqueda
                                    'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.vDirectorio = vDirectorio
                                    'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Iart = iArt
                                    'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Asignar_lsTablas(lsTablas)
                                    'ImpresionEtiquetas.Etiquetas.Impresion_Etiquetas_Barras.Show()
                                    '===================================================================================================

                                    'imprimir
                                    sbImprimirEtiquetaEmbalaje(vNSerie, aAlf(5).Text, 2)
                                End If
                            End If

                            MsgBox("Proceso finalizado.", MsgBoxStyle.Information)



                        Case 3 'P.COMERCIALES
                            If optReimprimirPC.Checked = True Then
                                '=======================================================
                                'REIMPRESION
                                '=======================================================
                                If aAlf(6).Text = "" Then
                                    MsgBox("Introducir código a reimprimir.", MsgBoxStyle.Exclamation)
                                    aAlf(6).Focus()
                                    Exit Sub
                                End If
                                '=======================================================

                                If MsgBox("¿Reimprimir etiqueta de P.Comercial?" & vbCrLf & vbCrLf & "'" & aAlf(6).Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                                '=======================================================
                                'SELECCIONAR IMPRESORA RFID
                                '=======================================================
                                vTipoImpresora = fnSeleccionarImpresoraRFID()
                                If vTipoImpresora = "" Then Exit Sub 'nombre del archivo .BAT que ejecuta la impresión en la impresora indicada
                                '=======================================================

                                vNSerie = strTipoTag.PComercial & aAlf(6).Text.PadLeft(4, "0")

                                '---- CREAR ARCHIVO .ZPL ---------------------------------                                
                                If fnCrearPComercialZPL(False, pnDesPComercial.Tag, pnDesPComercial.Text, vNSerie, vTipoImpresora) = False Then
                                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                                End If
                                '---------------------------------------------------------

                                sbImprimirEtiquetaRFID(vTipoImpresora) 'IMPRIMIR                                
                            Else
                                '=======================================================
                                'IMPRESION ETIQUETAS NUEVAS
                                '=======================================================                                
                                If MsgBox("¿Imprimir " & aAlf(7).Text & " etiqueta nuevas de P.Comerciales?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                                sbImprimirNuevasPComerciales()
                            End If

                            MsgBox("Proceso finalizado.", MsgBoxStyle.Information)

                            If optReimprimirPC.Checked = True Then aAlf(6).Focus()
                            If OptImprimirPC.Checked = True Then aAlf(7).Focus()

                    End Select



                Case 1 'cancelar
                    vTraspasa = ""
                    Close()



                Case 2 'configuración etiqueta ALUMINIO
                    AbreForm(frmConfigEtiquetaAluminios, True)
                    frmConfigEtiquetaAluminios.Dispose()



                Case 3 'configuración etiqueta CARENADO
                    AbreForm(frmConfigEtiquetaCarenados, True)
                    frmConfigEtiquetaCarenados.Dispose()



                Case 4 'configuración etiqueta EMISOR
                    AbreForm(frmConfigEtiquetaEmisores, True)
                    frmConfigEtiquetaEmisores.Dispose()



                Case 5 'seleccionar etiqueta de embalaje

                    Try

                        vIdxTablaBusca = iCEti

                        Application.DoEvents()

                        Cursor = Cursors.WaitCursor
                        AbreForm(frmBusquedaSQL, True)
                        frmBusquedaSQL.Dispose()
                        Cursor = Cursors.Default

                        If vTraspasa <> "" Then
                            aBtn(vIndice).Text = vTraspasa
                            fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Etiqueta, vTraspasa)
                            vTraspasa = ""
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Seleccion de etiqueta] - " & ex.ToString)
                    End Try



                Case 6 'seleccionar impresora de embalaje

                    Try

                        If fnDialogoSeleccionaImpresora(0, 1, ID_DOC_IMPRESORA.ID_IMPRESORA_ETIQUETAS) = False Then
                            Exit Sub
                        End If

                        aBtn(vIndice).Text = vIMPRESORA_Seleccionada
                        fnConfigImpresionEmbalaje(True, eConfigImpresionEmbalaje.Impresora, vIMPRESORA_Seleccionada)
                        vIMPRESORA_Seleccionada = ""

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Seleccion de impresora] - " & ex.ToString)
                    End Try



                Case 7 'configuración etiqueta P.COMERCILAES
                    AbreForm(frmConfigEtiquetaPComercial, True)
                    frmConfigEtiquetaPComercial.Dispose()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vIndice=" & vIndice & "] - " & ex.ToString)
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

            sbMirarPermisosEspeciales() 'LOPD

            If fnAbrirTablas() = False Then vSalir = True

            lbTipoAluminio.Text = strTipoTag.Aluminio
            lbTipoCarenado.Text = strTipoTag.Carenado
            lbTipoEmisor.Text = strTipoTag.Emisor
            lbTipoPComercial.Text = strTipoTag.PComercial

            aAlf(0).Text = ""
            aAlf(1).Text = "1"
            aAlf(2).Text = ""
            aAlf(3).Text = ""
            aAlf(4).Text = ""
            aAlf(6).Text = ""
            aAlf(7).Text = "1"

            pnDesCarenado.Text = ""
            pnDesEmisor.Text = ""

            vConfig.ImpresionRFID = fnLeerCheck(fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.ImpresionRFID, ""))

            If vConfig.ImpresionRFID Then 'EMBALAJE CON RFID
                aBtn(5).Visible = False
                aBtn(6).Visible = False
            Else 'EMBALAJE SIN RFID
                '---- etiqueta embalaje configurada -----------------------
                aBtn(5).Text = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Etiqueta, "")
                If aBtn(5).Text.Trim = "" Then
                    aBtn(5).Text = "(Seleccionar etiqueta)"
                End If
                '-----------------------------------------------------------

                '---- impresora embalaje configurada -----------------------
                aBtn(6).Text = fnConfigImpresionEmbalaje(False, eConfigImpresionEmbalaje.Impresora, "")
                If aBtn(6).Text.Trim = "" Then
                    aBtn(6).Text = "(Seleccionar impresora)"
                End If
                '-----------------------------------------------------------            
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Option Button"

    Private Sub OptReimprimir_Click(sender As Object, e As EventArgs) Handles OptReimprimir.Click

        pnImprimir.Visible = False
        pnReimprimir.Visible = True
        aAlf(0).Focus()

    End Sub

    Private Sub OptReimprimirPC_Click(sender As Object, e As EventArgs) Handles optReimprimirPC.Click

        pnImprimirPC.Visible = False
        pnReimprimirPC.Visible = True
        aAlf(6).Focus()

    End Sub

    Private Sub OptImprimir_Click(sender As Object, e As EventArgs) Handles OptImprimir.Click

        pnReimprimir.Visible = False
        pnImprimir.Visible = True
        aAlf(1).Focus()

    End Sub

    Private Sub OptImprimirpc_Click(sender As Object, e As EventArgs) Handles OptImprimirPC.Click

        pnReimprimirPC.Visible = False
        pnImprimirPC.Visible = True
        aAlf(7).Focus()

    End Sub

#End Region



#Region "Tab"

    Private Sub tb_Click(sender As Object, e As EventArgs) Handles tb.Click

        Select Case tb.SelectedIndex
            Case 0 'aluminios
                If OptReimprimir.Checked = True Then
                    aAlf(0).Focus()
                Else
                    aAlf(1).Focus()
                End If



            Case 1 'carenados
                aAlf(3).Focus()



            Case 2 'emisores

        End Select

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

#End Region



#Region "Procedimientos"

    Private Sub sbImprimirNuevasAluminio()
        Dim vNSerie As String = ""
        Dim vAñadir As Boolean = False

        Try

            '=======================================================
            'SELECCIONAR IMPRESORA RFID
            '=======================================================
            vTipoImpresora = fnSeleccionarImpresoraRFID()
            If vTipoImpresora = "" Then Exit Sub 'nombre del archivo .BAT que ejecuta la impresión en la impresora indicada
            '=======================================================

            For n As Short = 1 To SDbl(aAlf(1).Text)
                vNSerie = fnCrearNSerieAluminio() 'Generar Nº de serie 
                If n > 1 Then vAñadir = True
                '---- CREAR ARCHIVO .ZPL -------------------------------
                If fnCrearAluminioZPL(vAñadir, vNSerie, vTipoImpresora) = False Then
                    Exit Sub
                End If
                '-------------------------------------------------------
            Next
            '=======================================================

            sbImprimirEtiquetaRFID(vTipoImpresora) 'IMPRIMIR

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbImprimirNuevasPComerciales()
        Dim vNSerie As String = ""
        Dim vAñadir As Boolean = False

        Try

            '=======================================================
            'SELECCIONAR IMPRESORA RFID
            '=======================================================
            vTipoImpresora = fnSeleccionarImpresoraRFID()
            If vTipoImpresora = "" Then Exit Sub 'nombre del archivo .BAT que ejecuta la impresión en la impresora indicada
            '=======================================================



            For n As Short = 1 To SDbl(aAlf(7).Text)
                vNSerie = fnCrearNSerieProductoComercial() 'Generar Nº de serie 



                '===================================================================================================
                'CREAR EL PRODUCTO COMERCIAL
                '===================================================================================================
                Try

                    If fnGrabar_PComercial("", vNSerie, "", "", 0) = True Then
                        sbGrabarAccionUsuario(Name, "Nuevo Producto Comercial creado desde Impresión de etiquetas.", vCodOper, "[NSerie=" & vNSerie & "]")
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[NSerie=" & vNSerie & "] - " & ex.ToString)
                End Try
                '===================================================================================================



                '---- CREAR ARCHIVO .ZPL -------------------------------
                If n > 1 Then vAñadir = True
                If fnCrearPComercialZPL(vAñadir, "", "", vNSerie, vTipoImpresora) = False Then
                    Exit Sub
                End If
                '-------------------------------------------------------
            Next
            '=======================================================



            sbImprimirEtiquetaRFID(vTipoImpresora) 'IMPRIMIR



        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 16, 2)

    End Sub


#End Region



End Class
