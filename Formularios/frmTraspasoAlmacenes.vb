Public Class frmTraspasoAlmacenes
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Dim vRegArt As DataRow
    Dim vFormLoad As Boolean = True
    Dim vLineaInsertada As Boolean = False
    Dim vCancela_Impresion As Boolean

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Private vIndice As Short

    '---- Controles para Grid ----------------------------------
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '-----------------------------------------------------------
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCRef As Integer = 0 'Columna Referencia
    Dim vCDes As Integer = 1 'Columna Descripcion
    Dim vCLot As Integer = 2 'Columna Lote
    Dim vCUni As Integer = 3 'Columna Unidades
    Dim vCNLin As Integer = 4 'Columna Num Linea
    Dim vCId As Integer = 5  'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Stock'
    '================================================    
    Dim vCCodAl As Integer = 0 'Columna Código Almacén
    Dim vCAl As Integer = 1 'Columna Almacén
    Dim vCAU As Integer = 2 'Columna Stock actual (Unidades)
    '================================================

    Dim vTotalUni As Double

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
            AddHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            AddHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        aBtnG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnG", Me)
        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            AddHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

    End Sub

    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            RemoveHandler AlfG.SicoText_OnGotFocus, AddressOf Me.aAlfG_SicoText_OnGotFocus
            RemoveHandler AlfG.SicoText_OnLostFocus, AddressOf Me.aAlfG_SicoText_OnLostFocus
            RemoveHandler AlfG.KeyDown, AddressOf Me.aAlfG_KeyDown
            RemoveHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick
        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG            
            RemoveHandler NumG.Enter, AddressOf Me.aNumG_Enter
        Next

        For Each BtnG As SicontrolesWindowsNET.Boton.SicoBoton In aBtnG
            RemoveHandler BtnG.SICOBoton_OnClick, AddressOf Me.BtnG_Click
        Next

    End Sub

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Try
            Select Case vIndice
                Case 0 'Numero

                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'numero
                If aAlf(vIndice).FocoSiguiente <> aFec(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                If lsTablas(iTAl).GetEqual("Numero='" & aAlf(vIndice).Text & "'") = True Then
                    sbLeer()
                Else
                    If lsTablas(iTAl).Status <> 0 And lsTablas(iTAl).Status <> 4 Then
                        sbERRORES(lsTablas(iTAl), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Sub
                    End If

                    aAlf(0).Tag = "NO"
                End If



            Case 1 'Almacen origen
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesOrigen.Text = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iAlm).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesOrigen.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If



            Case 2 'almacen destino
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesDestino.Text = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iAlm).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesDestino.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If



            Case 3 'operario
                If aAlf(vIndice).FocoSiguiente <> aAlfG(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesOperario.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iVen).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesOperario.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If
        End Select


    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 1, 2 'almacen origen / almacen destino
                    vIdxTablaBusca = iAlm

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



                Case 3 'operario
                    vIdxTablaBusca = iVen

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlfG(CGrid.PrimerText).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Botonera"

    Private Sub oBar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        vIndice = oBar.SelectedIndex

        Select Case vIndice
            Case 0 'Imprimir
                sbLectura()



            Case 1 'Informe
                frmInfTraspasosAlmacen.ShowDialog()
                frmInfTraspasosAlmacen.Dispose()

                aAlf(0).Focus()



            Case 2 'grabar
                sbGrabar()
                Exit Sub



            Case 3 'Borrar
                sbBorrar()
                Exit Sub


            Case 4 ' Fin                
                Me.Close()
                Exit Sub
        End Select

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguracionGrid_Stock()

            sbInicializacionListado(LP)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
            End If

            sbConfiguraTitulosGrid()
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2

            vFormLoad = False

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Panel1.Visible = False
        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_SicoText_OnGotFocus(sender As Object, e As System.EventArgs)

        vIndice = aAlfG.Index(sender)
        aAlfG(vIndice).SelectionStart_Texto = 0

        Try

            Select Case vIndice
                Case 0
                    aAlfG(2).Texto_Enabled = False 'activar el text de Lote
                    If sv.Value = sv.Maximum Then
                        sbLimpiarGridStock()
                    End If

                Case 2 'Lote                    
                    If vRegArt("trazabilidad") <> "S" Then
                        aNumG(CGrid.PrimerNum).Focus()
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_SicoText_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try

            Select Case vIndice
                Case 0 'referencia                    
                    If aAlfG(vIndice).FocoSiguiente <> aAlfG(2).hWnd And aAlfG(vIndice).FocoSiguiente <> aNumG(0).hWnd Then Exit Sub

                    '=========================================================================================
                    'COMPROBAR SI YA ESTA CARGADA LA REFERENCIA
                    '=========================================================================================
                    For i As Integer = 1 To sv.Maximum
                        If CGrid.Text(i, vCRef).ToString.ToUpper = aAlfG(0).Text.ToUpper Then
                            If i <> sv.Value Then
                                sv.Value = i
                                MsgBox("La referencia ya Existe.", MsgBoxStyle.Exclamation)
                                aAlfG(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next
                    '=========================================================================================

                    vRegArt = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & aAlfG(vIndice).Text & "'")
                    If IsNothing(vRegArt) = False Then
                        aAlfG(1).Text = vRegArt("descripcion")
                        If vRegArt("trazabilidad") = "S" Then
                            aAlfG(2).Texto_Enabled = True 'activar el text de Lote
                        Else
                            aAlfG(2).Texto_Enabled = False 'activar el text de Lote
                            aAlfG(2).Text = ""
                        End If
                        sbLeerStockAlmacenes(aAlfG(vIndice).Text)
                    Else
                        sbLimpiarGridStock()
                        aAlfG(vIndice).Text = ""
                        aAlfG(vIndice + 1).Text = "" 'descripcion
                        aAlfG(2).Text = "" 'lote   
                        aAlfG(2).Texto_Enabled = False 'activar el text de Lote
                        aAlfG(vIndice).Focus() : Exit Sub
                    End If



                Case 2 'LOTE
                    '---- comprobar si existe el Lote -------------------------------
                    If lsTablas(iLot).GetEqual("referencia='" & aAlfG(0).Text & "' and lote='" & aAlfG(vIndice).Text & "'") = False Then
                        aAlfG(vIndice).Text = ""
                        aAlfG(vIndice).Focus() : Exit Sub
                    End If
                    '-----------------------------------------------------------------
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGrid.PrimerText Then CGrid.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGrid.PrimerText Then CGrid.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGrid.PrimerText Then sv.Value = sv.Maximum

                Case 36 'Inicio
                    If vIndice = CGrid.PrimerText Then sv.Value = 1

                Case 45 'insert                
                    If vIndice = CGrid.PrimerText Then CGrid.BotonInsertarLinea(0) : vLineaInsertada = True
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfG_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Referencia
                    If Not peF2art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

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



                Case 2 'Lote
                    vIdxTablaBusca = iLot
                    vFiltroBusca = "Referencia='" & aAlfG(0).Text & "'"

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
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumG_Enter(sender As Object, e As System.EventArgs)

        vIndice = aNumG.Index(sender)

        Select Case vIndice
            Case 0 'cantidad
                If IsNothing(vRegArt) = True Then Exit Sub
                If vRegArt("trazabilidad") <> "S" Then
                    aAlfG(2).Texto_Enabled = False 'desactivar el Alf de 'Lote' (para cuando se pulse el cursor UP, no entre en Lote)
                Else
                    If aNumG(vIndice).FocoAnterior = aAlfG(0).hWnd Then 'controlar si viene del Alf 'Referencia' para llevar el foco al 'Lote' (porque si 'Lote' esta Enabled=False pasa al siguiente control)
                        aAlfG(2).Texto_Enabled = True 'activar Alf 'Lote'
                        aAlfG(2).Focus()
                        Exit Sub
                    End If
                End If
        End Select

    End Sub

    Private Sub BtnG_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnG.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    sv.Value = 1

                Case 1 'fin
                    sv.Value = sv.Maximum

                Case 2 'RePag                
                    CGrid.LineaAtras()

                Case 3 'AvPag
                    CGrid.LineaAlante()

                Case 4 'Insert
                    vLineaInsertada = True
                    CGrid.BotonInsertarLinea(1)

                Case 5 'Sup
                    If MsgBox("¿Eliminar la línea seleccionada?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        If lsTablas(iTAl).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iTAl).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iTAl).Tabla & " eliminado.", vCodOper, "[Numero=" & aAlf(0).Text & "][Referencia=" & aAlfG(0).Text & "][Lote=" & aAlfG(2).Text & "]")

                            'actualizar stock de almacén origen
                            'sbActualizaStock(aAlf(1).Text, CGrid.Text(Grid.Row, vCRef), CGrid.Value(Grid.Row, vCUni), CGrid.Text(Grid.Row, vCLot), False)

                            'actualizar stock de almacén destino
                            'sbActualizaStock(aAlf(2).Text, CGrid.Text(Grid.Row, vCRef), CGrid.Value(Grid.Row, vCUni), CGrid.Text(Grid.Row, vCLot))

                            CGrid.BotonSuprimirLinea()

                            sbLeerStockAlmacenes(aAlfG(0).Text)

                            If sv.Maximum = 1 Then
                                aAlf(1).Texto_Enabled = False
                                aAlf(2).Texto_Enabled = False
                            End If
                        End If
                    End If

                Case 6 'Grabar línea                                        
                    FocoG_Enter(sender, e)
            End Select

            aAlfG(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'Comprobar Numero
        If aAlf(0).Text = "" Then
            aAlf(0).Text = fnProximoCodigo(lsTablas(iTAl), "NUMERO").ToString
        End If

        'Comprobar si se introdujo 'Referencia'
        If aAlfG(CGrid.PrimerText).Text = "" Then aAlfG(CGrid.PrimerText).Focus() : Exit Sub

        'Comprobar Fecha
        If IsDate(aFec(0).Text) = False Then
            MsgBox("Introducir 'Fecha'.", MsgBoxStyle.Exclamation)
            aFec(0).Focus()
            Exit Sub
        End If

        'Comprobar Almacén Origen
        If aAlf(1).Text = "" Then
            MsgBox("Introducir 'Almacén Origen'.", MsgBoxStyle.Exclamation)
            aAlf(1).Focus()
            Exit Sub
        End If

        'Comprobar Almacén Destino
        If aAlf(2).Text = "" Then
            MsgBox("Introducir 'Almacén Destino'.", MsgBoxStyle.Exclamation)
            aAlf(2).Focus()
            Exit Sub
        End If

        If aAlf(1).Text = aAlf(2).Text Then
            MsgBox("'Almacén Origen' y 'Almacén Destino' no pueden ser el mismo.", MsgBoxStyle.Exclamation)
            aAlf(1).Focus()
            Exit Sub
        End If

        'Comprobar Operario
        If aAlf(3).Text = "" Then
            MsgBox("Introducir 'Operario'.", MsgBoxStyle.Exclamation)
            aAlf(3).Focus()
            Exit Sub
        End If


        'Comprobar 'Lote'
        If vRegArt("Trazabilidad") = "S" Then
            If aAlfG(2).Text = "" Then
                MsgBox("Introducir 'Lote'.", MsgBoxStyle.Exclamation)
                aAlfG(2).Focus()
                Exit Sub
            End If
        End If

        'Comprobar si se introdujo 'Cantidad'
        If aNumG(CGrid.PrimerNum).Value = 0 Then aNumG(CGrid.PrimerNum).Focus() : Exit Sub

        '=========================================================================================


        Try

            CGrid.BotonGrabarLinea()

            fnGrabarLinea()

            '---- No se permite modificar los almacenes -------------------------
            '(Por que si graban una linea se actualiza el stock del almacen y si luego se modifica el almacen queda alterado el stock)
            aAlf(1).Texto_Enabled = False
            aAlf(2).Texto_Enabled = False
            '--------------------------------------------------------------------
            
            aAlfG(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        If vFormLoad = True Then Exit Sub

        Try
            CGrid.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
            sbLeerStockAlmacenes(CGrid.Text(Grid.Row, vCRef))
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Grid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grid.Click
        aAlfG(0).Focus()
    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged
        CGrid.MueveScroll()
    End Sub

#End Region

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
        aAlfG(CGrid.PrimerText).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado        
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 8) = True Then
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

    '=========================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function

            fnAbrirTablas = True

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    'Grabar línea de Cliente Articulo
    '(Devuelve el ID de la línea)

    Private Function fnGrabarLinea() As Integer
        Dim vReordena As Boolean = False
        Dim vNLinea As Integer = 0
        Dim vExisteLinea As Boolean = False
        Dim vFinReordena As Integer

        fnGrabarLinea = 0

        Try
            '==========================================================================
            'COMPROBAR SI ES LINEA INSERTADA Y HAY QUE REORDENAR
            '==========================================================================
            If vLineaInsertada Then
                vLineaInsertada = False
                vReordena = True
                If sv.Value = 1 Then 'Linea insertada en primera línea
                    vNLinea = 100
                Else
                    vNLinea = CGrid.Value(sv.Value - 2, vCNLin) + 1 'Linea insertada por el medio                
                End If
            Else
                If CGrid.Value(sv.Value - 1, vCNLin) = 0 Then 'Linea nueva
                    vNLinea = CGrid.Value(sv.Value - 2, vCNLin) + 100
                Else 'Linea modificada
                    vNLinea = CGrid.Value(sv.Value - 1, vCNLin)
                End If
            End If

            vExisteLinea = lsTablas(iTAl).GetEqual("numero='" & aAlf(0).Text & "' AND Linea=" & vNLinea)

            If vExisteLinea And vReordena Then 'REORDENAR LINEAS
                vFinReordena = Int(vNLinea / 100 + 1) * 100
                If lsTablas(iTAl).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iTAl).Tabla_Parseada & " SET Linea=Linea+1 WHERE numero='" & aAlf(0).Text & "' AND Linea>=" & vNLinea & " AND Linea<" & vFinReordena) = False Then
                    MsgBox("Error al insertar línea.", MsgBoxStyle.Critical)
                    Exit Function
                Else
                    vExisteLinea = False
                End If
            End If
            '==========================================================================



            '==========================================================================
            'GRABAR LA LINEA
            '==========================================================================
            If vExisteLinea = False Then
                lsTablas(iTAl).AddNew()
            Else
                lsTablas(iTAl).GetEqual("numero='" & aAlf(0).Text & "' AND Linea=" & vNLinea)
            End If

            lsTablas(iTAl).Fila("Numero") = aAlf(0).Text
            lsTablas(iTAl).Fila("linea") = vNLinea
            lsTablas(iTAl).Fila("Fecha") = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iTAl).Fila("Origen") = aAlf(1).Text
            lsTablas(iTAl).Fila("Destino") = aAlf(2).Text
            lsTablas(iTAl).Fila("Operario") = aAlf(3).Text
            lsTablas(iTAl).Fila("Referencia") = CGrid.Text(sv.Value - 1, vCRef).ToString
            lsTablas(iTAl).Fila("lote") = CGrid.Text(sv.Value - 1, vCLot).ToString
            lsTablas(iTAl).Fila("unidades") = CGrid.Value(sv.Value - 1, vCUni)


            If vExisteLinea = False Then
                vPosition = lsTablas(iTAl).Insert(True)
                Grid.set_TextMatrix(sv.Value - 1, vCId, vPosition)
            Else
                lsTablas(iTAl).Update()
            End If

            Grid.set_TextMatrix(sv.Value - 1, vCNLin, vNLinea)


            If lsTablas(iTAl).Status = 0 Then
                '====================================================================================================
                'ACTUALIZAR STOCK
                '====================================================================================================
                Dim vUnidades As Double = CGrid.Value(sv.Value - 1, vCUni)  'Unidades a actualizar

                '---- Comprobar si la línea se esta modificando -----------------------
                '(para calcular el stock a actualizar)
                If CGrid.Value(sv.Value, vCUni) <> 0 Then
                    vUnidades = vUnidades - CGrid.Value(sv.Value, vCUni)
                End If
                '----------------------------------------------------------------------

                'actualizar stock de Almacen Origen
                'sbActualizaStock(aAlf(1).Text, CGrid.Text(sv.Value - 1, vCRef).ToString, vUnidades, CGrid.Text(sv.Value - 1, vCLot).ToString)

                'actualizar stock de Almacen Destino
                'sbActualizaStock(aAlf(2).Text, CGrid.Text(sv.Value - 1, vCRef).ToString, vUnidades, CGrid.Text(sv.Value - 1, vCLot).ToString, False)
                '====================================================================================================
            Else
                sbERRORES(lsTablas(iTAl), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Function
            End If
            '==========================================================================

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, 1, 8) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("¿Eliminar los movimientos del registro?.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            '---- Eliminar movimientos ------------------------------------------------------------------
            If lsTablas(iTAl).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iTAl).Tabla_Parseada & " WHERE numero='" & aAlf(0).Text & "'") = True Then
                '---- actualizar stock ----------------------------
                For vFila As Integer = 1 To sv.Maximum - 1
                    'actualizar almacen origen                    
                    'sbActualizaStock(aAlf(1).Text, CGrid.Text(vFila, vCRef), CGrid.Value(vFila, vCUni), CGrid.Text(vFila, vCLot), False)

                    'actualizar almacen destino
                    'sbActualizaStock(aAlf(2).Text, CGrid.Text(vFila, vCRef), CGrid.Value(vFila, vCUni), CGrid.Text(vFila, vCLot))
                Next
                '--------------------------------------------------
                CGrid.Borra_Grid()
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iTAl).Tabla & " eliminado.", vCodOper, "[Numero=" & aAlf(0).Text & "]")
            Else
                MsgBox("Error al eliminar registro.", MsgBoxStyle.Critical)
            End If

            aAlf(0).Focus()
            '--------------------------------------------------------------------------------------------
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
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
            LP.MaximoNumeroColumnas = 3
            LP.Columnas(0) = 3

            '---- Cargo los textos ----------------------------
            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = vConfig.vDisgitosReferencia

            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 50

            LP.Col(vCUni - 1, 0).Cabecera = "Cantidad"
            LP.Col(vCUni - 1, 0).Caracteres = 6
            LP.Col(vCUni - 1, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUni - 1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUni - 1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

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

            'Segunda cabecera
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Fecha Traspaso.: " & aFec(0).Text, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén Origen.: " & aAlf(0).Text & " - " & pnDesOrigen.Text, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén Destino: " & aAlf(1).Text & " - " & pnDesDestino.Text, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Operario.......: " & aAlf(2).Text & " - " & pnDesOperario.Text, "0000000000", "", "10SNN")

            LP.Titulo = "TRASPASO ENTRE ALMACENES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguracionGrid_Stock()

        Try
            '======================================================================================================================
            'CONFIGURAR GRID
            '======================================================================================================================            
            GridA.Rows = 1
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpFontBold, 0, 0, 0, GridA.Cols - 1) = True 'Poner Negrita a cabeceras
            GridA.set_ColHidden(vCCodAl, True) 'Ocultar columna 'Código Alamcén'

            '---- Tipo datos de columna ---------------------------------------------
            GridA.set_ColDataType(vCAU, GetType(Double)) 'Stock actual unidades
            '------------------------------------------------------------------------

            If vDecimales.Unidades > 0 Then
                GridA.set_ColFormat(vCAU, "#,##0." & StrDup(vDecimales.Unidades, "0"))
            Else
                GridA.set_ColFormat(vCAU, "#,##0")
            End If

            GridA.set_TextMatrix(0, vCAl, "Almacén")
            GridA.set_ColWidth(vCAl, 160)
            GridA.set_TextMatrix(0, vCAU, "Stock Actual") 'Actual                
            GridA.set_ColWidth(vCAU, 85)

            frmStock.Width = frmStock.Width - 60
            Me.Width = Me.Width - 60

            'Ancho Grid
            GridA.Width = GridA.get_ColWidth(vCAl) + GridA.get_ColWidth(vCAU)

            '---- Alineación de columnas -----------------------------------------------            
            GridA.set_FixedAlignment(vCAU, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignRightCenter)
            GridA.set_ColAlignment(vCAl, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignLeftCenter)
            '---------------------------------------------------------------------------
            '======================================================================================================================



            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    GridA.AddItem(lsTablas(iAlm).Fila("Codigo") & vbTab & lsTablas(iAlm).Fila("Nombre"))
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            If GridA.Rows < 5 Then GridA.Rows = 5
            GridA.Tag = lsTablas(iAlm).TotalRecords 'guardar el nº de almacenes cargados (para limpiar las celdas)
            '======================================================================================================================



            '======================================================================================================================
            'CONFIGURAR PROPIEDADES SEGUN LINEAS CARGADAS
            '======================================================================================================================
            'Color columnas stock actual
            GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpForeColor, 1, vCAU, GridA.Rows - 1, vCAU) = Color.Blue

            'Ajustar ancho de la grid según barra scroll
            If GridA.ScrollBarsVisible = ScrollBars.Both Or GridA.ScrollBarsVisible = ScrollBars.Vertical Then
                GridA.Width = GridA.Width + 17
            End If
            '======================================================================================================================
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Flechas = sv
            CGrid.Boton = FocoG
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.LabelCont = BotoneraG
            CGrid.AparienciaCajasAutomatica = False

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

            Dim vNLineas As Integer = Int((pnInferior.Height - (BotoneraG.Height + aAlfG(CGrid.PrimerText).Height + Grid.get_RowHeight(0))) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas - vRestarLineasGrid



            ' Titulos: Cabeceras de la Grid            
            '                     0          1        2      3      4    5 
            CGrid.Titulos = "Referencia|Descripción|Lote|Cantidad|NLinea|Id"


            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                0 1 2 3 4
            CGrid.NumCar = vConfig.vDisgitosReferencia.ToString.PadLeft(2, "0") & "502008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2                     3                               4
            CGrid.Decimales = "000000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234
            CGrid.Alinear = "0001"
            CGrid.AlinearCab = "2222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234
            CGrid.TipoCampo = "AAAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 6


            CGrid.ColInvisible = 2



            CGrid.Config_Grid()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(pLinea As Integer)

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCRef, 0).Detalle = Grid.get_TextMatrix(pLinea, vCRef)
            LP.Col(vCDes, 0).Detalle = Grid.get_TextMatrix(pLinea, vCDes)
            LP.Col(vCUni - 1, 0).Detalle = Grid.get_TextMatrix(pLinea, vCUni)

            vTotalUni = vTotalUni + Grid.get_ValueMatrix(pLinea, vCUni)


            LP.ImprimeDetalle(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        Try
            If fnMira_Acceso(eTipoAcceso.Modificacion, 1, 8) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If lsTablas(iTAl).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iTAl).Tabla_Parseada & " SET Fecha=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & ", Origen='" & aAlf(1).Text & "', Destino='" & aAlf(2).Text & "', Operario='" & aAlf(3).Text & "' WHERE numero='" & aAlf(0).Text & "'") = False Then
                MsgBox("Error al grabar registro.", MsgBoxStyle.Critical)
            End If
            aAlf(0).Focus()
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try
            vTotalUni = 0

            vCancela_Impresion = False

            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If vCancela_Impresion = True Then
                LP.FinListado()
                Exit Sub
            End If

            vCancela_Impresion = False

            For i As Integer = 1 To sv.Maximum - 1
                If vCancela_Impresion = True Then Exit For
                sbDetalle(i)
            Next

            If LP.HojasTotales > 0 Then
                '---- Total ----
                LP.Totales.ColumnasTotal = vCUni.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = vTotalUni
                LP.Totales.TotTexto = "Total:  "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                'LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                'LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)
                '---------------
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLeer()
        Dim vLineaGrid As Integer = 0

        ReDim Gridarray(0 To Grid.Cols - 1)
        CGrid.RefrescarScroll = False
        CGrid.Borra_Grid()

        aAlf(0).Tag = lsTablas(iTAl).Fila("Numero")
        aAlf(0).Text = lsTablas(iTAl).Fila("Numero")
        aFec(0).Text = fnValidaFecha(lsTablas(iTAl).Fila("Fecha"), SentidoFecha.F_Leer)
        aAlf(1).Text = lsTablas(iTAl).Fila("Origen")
        pnDesOrigen.Text = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "nombre", "codigo='" & aAlf(1).Text & "'")
        aAlf(2).Text = lsTablas(iTAl).Fila("Destino")
        pnDesDestino.Text = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "nombre", "codigo='" & aAlf(2).Text & "'")
        aAlf(3).Text = lsTablas(iTAl).Fila("Operario")
        pnDesOperario.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "nombre", "codigo='" & aAlf(3).Text & "'")

        '---- No se permite modificar los almacenes -------------------------
        '(Por que si graban una linea se actualiza el stock del almacen y si luego se modifica el almacen queda alterado el stock)
        aAlf(1).Texto_Enabled = False
        aAlf(2).Texto_Enabled = False
        '--------------------------------------------------------------------


        Dim vSQL As String = "SELECT * FROM " & lsTablas(iTAl).Tabla_Parseada & " WHERE Numero='" & aAlf(0).Text & "' ORDER BY Linea"

        fnAbreTablaAux(iAux1, iTAl, Me.Name)

        lsTablas(iAux1).Lector_Cargar(vSQL)

        Try

            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1

                Gridarray(vCRef) = lsTablas(iAux1).Lector("Referencia")
                Gridarray(vCDes) = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "Referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                Gridarray(vCLot) = lsTablas(iAux1).Lector("Lote")
                Gridarray(vCUni) = lsTablas(iAux1).Lector("Unidades")
                Gridarray(vCNLin) = lsTablas(iAux1).Lector("linea")
                Gridarray(vCId) = lsTablas(iAux1).Lector("Id")

                CGrid.CargaLineas(Gridarray, vLineaGrid)
            Loop

            CGrid.RefrescarScroll = True
            Grid.Row = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

    End Sub

    Private Sub sbLeerStockAlmacenes(pReferencia As String)

        Try

            sbLimpiarGridStock()

            If pReferencia = "" Then Exit Sub

            Dim vArr() As Double = fnDameStockArray(pReferencia)
            If vArr.Count = 1 Then Exit Sub
            For i = 1 To GridA.Rows - 1
                If GridA.get_TextMatrix(i, vCCodAl) = "" Then Exit For
                GridA.set_TextMatrix(i, vCAU, vArr(GridA.get_TextMatrix(i, vCCodAl)))
                If GridA.get_ValueMatrix(i, vCAU) = 0 Then GridA.set_TextMatrix(i, vCAU, "")
            Next

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLimpiarGridStock()

        'Limpiar Grid de Stock
        GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpText, 1, vCAU, SDbl(GridA.Tag), GridA.Cols - 1) = ""

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iTAl).DesBloquearRegistro()
            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGrid.Borra_Grid()
            sbLimpiarGridStock()

            aAlf(1).Texto_Enabled = True 'almacen origen
            aAlf(2).Texto_Enabled = True 'almacen destino

            pnDesOrigen.Text = ""
            pnDesDestino.Text = ""
            pnDesOperario.Text = ""
            vLineaInsertada = False
            aFec(0).Text = Now.Date

            aAlf(0).Text = fnProximoCodigo(lsTablas(iTAl), "NUMERO").ToString
            aAlf(0).SelectionStart_Texto = 0
            aAlf(0).SelectionLenght_Texto = aAlf(0).MaxLength

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 8)

    End Sub

#End Region



End Class