Public Class frmIVAS



#Region "Definiciones"
    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================

    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnGrid As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCPais As Integer 'Columna Pais
    Dim vCDes As Integer 'Columna Nombre Pais
    Dim vCIVA As Integer 'Columna %IVA
    Dim vCREC As Integer 'Columna %REC
    Dim vCConta As Integer 'Columna Codigo Conta
    Dim vCContaR As Integer 'Columna Codigo Conta Recargo
    Dim vCId As Integer  'index Columna Id
    '================================================

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.KeyDown, AddressOf Me.AlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.KeyDown, AddressOf Me.NumG_KeyDown
        Next


        aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            RemoveHandler AlfG.KeyDown, AddressOf Me.AlfG_KeyDown
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
            RemoveHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            RemoveHandler NumG.KeyDown, AddressOf Me.NumG_KeyDown
        Next


        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

#End Region



#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub



    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try

            Select Case e.KeyCode


                Case Keys.F3 'Listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iIVA, "IVAS")
                    Cursor = Cursors.Default

                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    vIdxTablaBusca = iIVA

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNum(0).Focus()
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
                Case 0  ' Pais
                    If aAlf(0).Text = "" Then Exit Sub

                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(0).hWnd Then Exit Sub

                    sbLeer()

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
                Case 0 'listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iIVA, "IVAS")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()


                Case 1 'Busqueda selectiva

                    Exit Sub
                    sbBusquedaSelectiva()


                Case 2 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 3 'SALIR                                
                    Close()
                    Exit Select
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        Try
            Select Case aBtn.Index(sender)
                Case 0 'IVAS anteriores                              
                    If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
                    If aAlfG(0).Text = "" Then aAlfG(0).Focus() : Exit Sub

                    With vTrasIva
                        .Codigo = aAlf(0).Text
                        .Pais = aAlfG(0).Text
                        .DescripcionPais = aAlfG(1).Text
                    End With

                    AbreForm(frmIVAS_anteriores, True, Me)
                    frmIVAS_anteriores.Dispose()
                    aAlfG(0).Focus()
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            lsTablas(iIVA).DesBloquearRegistro()
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            aAlf(0).Text = fnProximoCodigo(lsTablas(iIVA), "Codigo").ToString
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

            CentraForm()
            sbPoneLocationTablasSiconta(vCodEmpre)

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid()

        Cursor = Cursors.Default

    End Sub

#End Region


#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case vIndice
                Case 0

                    vIdxTablaBusca = iPais

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfG(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNumG(0).Focus()
                    Else
                        aAlfG(vIndice).Focus()
                    End If

                Case 2, 3

                    vIdxTablaBusca = iIVASiconta
                    vFiltroBusca = "Tipo<>'S'"
                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQLSiconta, True)
                    frmBusquedaSQLSiconta.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfG(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        'sBleer_Iva(aAlf(vIndice).Text, vIndice)
                        If vIndice = 2 Then
                            aAlfG(vIndice + 1).Focus()
                        Else
                            FocoGrid.Focus()
                        End If
                    Else
                        aAlfG(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_SicoText_OnLostFocus(sender As Object, e As System.EventArgs)

        Try

            vIndice = aAlfG.Index(sender)

            If fnComprobarDatosAlf(Me, aAlfG(vIndice)) = False Then Exit Sub

            Select Case vIndice
                Case 0  'referencia                                        
                    If aAlfG(vIndice).FocoSiguiente <> aNumG(0).hWnd Then Exit Sub
                    If aAlfG(vIndice).Text = "" Then aAlfG(vIndice).Focus() : Exit Sub

                    aAlfG(vIndice).Text = aAlfG(vIndice).Text.ToUpper

                    aAlfG(vIndice + 1).Text = lsTablas(iPais).Leer_Registro_Libre(lsTablas(iPais).Tabla, "Descripcion", "Codigo='" & aAlfG(vIndice).Text & "'")
                    If lsTablas(iPais).Status = 4 Then
                        aAlfG(vIndice).Text = ""
                        aAlfG(vIndice + 1).Text = ""
                        aAlfG(vIndice).Focus() : Exit Sub
                    End If



            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub AlfG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGrid.PrimerText Then CGrid.LineaAtras()

                Case 34 'AvPag
                    If vIndice = CGrid.PrimerText Then CGrid.LineaAlante()

                Case 35  'Fin
                    If vIndice = CGrid.PrimerText Then SV.Value = SV.Maximum

                Case 36  'Inicio
                    If vIndice = CGrid.PrimerText Then SV.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub BtnGrid_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGrid.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    SV.Value = 1

                Case 1 'fin
                    SV.Value = SV.Maximum

                Case 2 'RePag                
                    CGrid.LineaAtras()

                Case 3 'AvPag
                    CGrid.LineaAlante()

                Case 4 'Insert                    
                    CGrid.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, 0, 12) = False Then
                        aAlfG(0).Focus()
                        Exit Sub
                    End If

                    If MsgBox("Confirme la eliminación del Iva de " & CGrid.Text(Grid.Row, vCDes), MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then

                        If lsTablas(iIVA).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iIVA).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iIVAa).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlfG(0).Text & "]")
                            CGrid.BotonSuprimirLinea()
                        End If

                    End If

                Case 6 'Grabar línea                    
                    FocoGrid_Enter(sender, e)
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        Try
            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click
        aAlfG(CGrid.PrimerText).Focus()
    End Sub

    Private Sub FocoGrid_Enter(sender As Object, e As System.EventArgs) Handles FocoGrid.Enter
        Dim vID As Integer

        If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 12) = False Then
            aAlfG(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'Comprobar si se introdujo Código
        If aAlfG(CGrid.PrimerText).Text = "" Then aAlfG(CGrid.PrimerText).Focus() : Exit Sub

        ' Compruebo que se haya metido un iva
        If aAlfG(2).Text.Trim = "" Then
            MsgBox("Debe introducir un Codigo de Iva de Contabilidad", MsgBoxStyle.Information)
            aAlfG(2).Focus()
            Exit Sub
        End If

        ' Miro a ver si exites el Iva
        Try

            lsTablasSiconta(iIVASiconta).GetEqual("Codigo='" & aAlfG(2).Text.Trim & "'")
            If lsTablasSiconta(iIVASiconta).Status = 4 Then
                MsgBox("Debe introducir un Codigo de Iva de Contabilidad Valido", MsgBoxStyle.Information)
                aAlfG(2).Focus()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        ' Miro a ver si exites el Iva de Recargo
        If aAlfG(3).Text.Trim <> "" Then
            Try

                lsTablasSiconta(iIVASiconta).GetEqual("Codigo='" & aAlfG(3).Text.Trim & "'")
                If lsTablasSiconta(iIVASiconta).Status = 4 Then
                    MsgBox("Debe introducir un Codigo de Iva de Contabilidad Valido", MsgBoxStyle.Information)
                    aAlfG(3).Focus()
                    Exit Sub
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
        End If

        Try
            vID = fnGrabarLinea()
            If vID > 0 Then
                CGrid.BotonGrabarLinea()
                CGrid.Text(Grid.Row - 1, vCId) = vID
            End If

            aAlfG(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub NumG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aNumG.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGrid.PrimerNum Then CGrid.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGrid.PrimerNum Then CGrid.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGrid.PrimerNum Then SV.Value = SV.Maximum

                Case 36 'Inicio
                    If vIndice = CGrid.PrimerNum Then SV.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub ScrollVertical_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles SV.Scroll
        ScrollVertical_ValueChanged(sender, e)
    End Sub

    Private Sub ScrollVertical_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SV.ValueChanged
        CGrid.MueveScroll()
    End Sub

#End Region



#Region "Num"

    Private Sub frmIVAS_aNum_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aNum_SicoText_OnGotFocus

        vIndice = aNum.Index(sender)

        Try

            Select Case vIndice
                Case 0 '%IVA
                    If aAlf(0).Tag <> "" Then Exit Sub
                    If aAlf(0).Text = "" Then Exit Sub

                    If lsTablas(iIVA).GetEqual("Codigo='" & aAlf(0).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iIVA).Status <> 0 And lsTablas(iIVA).Status <> 4 Then
                            sbERRORES(lsTablas(iIVA), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If

                        aAlf(0).Tag = "NO"
                    End If
            End Select

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



    '=======================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnGrabarLinea() As Integer
        Dim vExiste As Boolean = False

        fnGrabarLinea = 0

        Try

            ' Primero compruebo que no existe el iva apra ese pais
            For i = 1 To Grid.Rows - 1
                If CGrid.Text(i, vCPais).ToString.Trim = "" Then Exit For
                If CGrid.Text(i, vCPais).ToString.Trim = aAlfG(0).Text And Grid.Row <> i Then
                    MsgBox("Ya hay un Iva definido para el Pais " & CGrid.Text(i, vCDes).ToString, MsgBoxStyle.Information)
                    Grid.Row = i
                    Exit Function
                End If
            Next

            If lsTablas(iIVA).GetEqual("Id='" & CGrid.Text(Grid.Row, vCId) & "'") = False Then
                lsTablas(iIVA).AddNew()
            Else
                vExiste = True
            End If


            lsTablas(iIVA).Fila("Codigo") = aAlf(0).Text
            lsTablas(iIVA).Fila("Pais") = aAlfG(0).Text
            lsTablas(iIVA).Fila("IVA") = aNumG(0).Value
            lsTablas(iIVA).Fila("REC") = aNumG(1).Value
            lsTablas(iIVA).Fila("Codigo_Contabilidad") = aAlfG(2).Text
            lsTablas(iIVA).Fila("Codigo_ContabilidadRec") = aAlfG(3).Text

            If vExiste = False Then
                fnGrabarLinea = lsTablas(iIVA).Insert(True)
            Else
                fnGrabarLinea = lsTablas(iIVA).Fila("Id")
                lsTablas(iIVA).Update()
            End If

            If lsTablas(iIVA).Status <> 0 Then
                fnGrabarLinea = 0
                sbERRORES(lsTablas(iIVA), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, 0, 12) = False Then
                aNum(0).Focus()
                Exit Sub
            End If

            'If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlfG(0).Focus()
                Exit Sub
            End If

            If lsTablas(iIVA).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iIVA).Tabla_Parseada & " WHERE Codigo=" & aAlf(0).Text) = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iIVAa).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            Else
                sbERRORES(lsTablas(iIVA), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

            aAlf(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        Try
            sbAbrirBusquedaSelectiva(iIVA, "IVAS")

            If vTraspasa <> "" Then
                lsTablas(iIVA).GetDirect(SDbl(vTraspasa))
                vTraspasa = ""
                sbLeer()
                aNum(0).Focus()
            Else
                aAlf(0).Focus()
            End If
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeer()

        Dim vLineaGrid As Integer = 0
        Dim vRegPais As DataRow

        Try
            If fnControlBloqueos(iIVA, aAlf(0).Tag) = True Then Exit Sub


            fnAbreTablaAux(iAux1, iIVA, Me.Name)

            lsTablas(iAux1).Lector_Cargar("Select * From " & lsTablas(iIVA).Tabla_Parseada & " Where Codigo='" & aAlf(0).Text & "' order by Pais")

            ReDim Gridarray(0 To Grid.Cols - 1)
            CGrid.RefrescarScroll = False
            SV.Maximum = 1
            CGrid.Borra_Grid()


            Try
                Do Until lsTablas(iAux1).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1

                    Gridarray(vCPais) = lsTablas(iAux1).Lector("Pais")
                    vRegPais = lsTablas(iPais).LeerRegistro_GetRow("Select * From " & lsTablas(iPais).Tabla_Parseada & " Where Codigo='" & lsTablas(iAux1).Lector("Pais") & "'")
                    If Not IsNothing(vRegPais) Then
                        Gridarray(vCDes) = vRegPais("Descripcion")
                    Else
                        Gridarray(vCDes) = ""
                    End If

                    Gridarray(vCIVA) = lsTablas(iAux1).Lector("IVA")
                    Gridarray(vCREC) = lsTablas(iAux1).Lector("REC")
                    Gridarray(vCConta) = lsTablas(iAux1).Lector("Codigo_Contabilidad")
                    Gridarray(vCContaR) = lsTablas(iAux1).Lector("Codigo_ContabilidadRec")
                    Gridarray(vCId) = lsTablas(iAux1).Lector("id")

                    CGrid.CargaLineas(Gridarray, vLineaGrid)
                Loop

                CGrid.FinCargaLineas(vLineaGrid + 1)
                CGrid.RefrescarScroll = True
                SV.Value = vLineaGrid + 1

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '============================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablas(iAux1))

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iIVA).DesBloquearRegistro()

            CGrid.Borra_Grid()

            Limpia_Campos_Arrays(bPrimero) 'sicoform                    
            'aAlf(0).Text = fnProximoCodigo(lsTablas(iIVA), "Codigo").ToString
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub


    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Flechas = SV
            CGrid.Boton = FocoGrid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.AparienciaCajasAutomatica = False
            CGrid.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = "|1|2|"

            If CfgGriD.CapturaEnGrid = True Then
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGrid)

            CGrid.CtrlTexto = aAlfG
            CGrid.CtrlNumero = aNumG


            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0


            CGrid.NumLineas = 20



            ' Titulos: Cabeceras de la Grid            
            '                  0       1       2       3      4
            CGrid.Titulos = "Pais|Decripcion| % IVA | % REC |Sin Rec.|Con Rec.|Id"
            vCPais = 0 'Columna Pais
            vCDes = 1 'Columna Descripcions Pais
            vCIVA = 2 'Columna %IVA
            vCREC = 3 'Columna %REC
            vCConta = 4 'Columna Codigo Contabilidad
            vCContaR = 5 'Columna Codigo Contabilidad Recargo
            vCId = 6  'Columna Id



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                0 1 2 3
            CGrid.NumCar = "025004040202"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGrid.Decimales = "000002020000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGrid.Alinear = "202222"
            CGrid.AlinearCab = "222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "AANNAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 7
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()
            'CGrid.CentrarGrid(SicoGroupGrid)

            lblCabecera.Top = Grid.Top - lblCabecera.Height
            lblCabecera.Width = Grid.Width - Grid.get_ColPos(vCConta)
            lblCabecera.Left = Grid.Left + Grid.get_ColPos(vCConta)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region



End Class
