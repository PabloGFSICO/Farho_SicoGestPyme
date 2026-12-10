Public Class frmIVAS_anteriores



#Region "Definiciones"

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aFecG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)
    Dim aBtnGrid As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '================================================

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCCod As Integer 'Columna Código Conta
    Dim vCCodR As Integer 'Columna Código Conta Recargo
    Dim vCIVA As Integer 'Columna %IVA
    Dim vCREC As Integer 'Columna %REC
    Dim vCFin As Integer 'Columna Fecha Fin
    Dim vCId As Integer  'index Columna Id
    '================================================

#End Region



    'Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aAlfG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfG", Me)
        For Each AlfG As SicontrolesWindowsNET.Texto.SicoText In aAlfG
            AddHandler AlfG.KeyDown, AddressOf Me.AlfG_KeyDown
            AddHandler AlfG.Boton_OnClick, AddressOf Me.aAlfG_Boton_OnClick

        Next

        aNumG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumG", Me)
        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            AddHandler NumG.KeyDown, AddressOf Me.NumG_KeyDown            
        Next

        aFecG = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoFecha)("FecG", Me)
        For Each FecG As SicontrolesWindowsNET.Texto.SicoFecha In aFecG
            'AddHandler FecG.Enter, AddressOf Me.FecG_Enter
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

        Next

        For Each NumG As SicontrolesWindowsNET.Texto.SicoNum In aNumG
            RemoveHandler NumG.KeyDown, AddressOf Me.NumG_KeyDown            
        Next

        For Each FecG As SicontrolesWindowsNET.Texto.SicoFecha In aFecG
            'RemoveHandler FecG.Enter, AddressOf Me.FecG_Enter
        Next

        For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
            RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        Next

    End Sub

#End Region



#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'SALIR                                
                    Close()
                    Exit Select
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
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbConfiguraTitulosGrid()
            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            With vTrasIva
                lblCodIva.Text = "Codigo Iva: " & .Codigo
                lblCodIva.Tag = .Codigo
                lblPais.Tag = .Pais
                lblPais.Text = .DescripcionPais
            End With

            sbLeer()
            'aAlfG(0).Focus()
            aNumG(0).Focus()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region



#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfG_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfG.Index(sender)

        Try
            Select Case vIndice
                Case 0, 1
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
                        If vIndice = 0 Then
                            aAlfG(1).Focus()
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
                        aNumG(0).Focus() 'aAlfG(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iIVAa).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iIVAa).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iIVAa).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlfG(0).Text & "]")
                        CGrid.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                    
                    FocoGrid_Enter(sender, e)
            End Select

            'aAlfG(0).Focus()
            aNumG(0).Focus()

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
        'aAlfG(CGrid.PrimerText).Focus()
        aNumG(0).Focus()
    End Sub

    Private Sub FocoGrid_Enter(sender As Object, e As System.EventArgs) Handles FocoGrid.Enter
        Dim vID As Integer

        If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 12) = False Then
            aNumG(0).Focus() 'aAlfG(0).Focus()
            Exit Sub
        End If

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'Comprobar si se introdujo Código
        'If aAlfG(CGrid.PrimerText).Text = "" Then aAlfG(CGrid.PrimerText).Focus() : Exit Sub

        'comprobar Fecha Fin
        If IsDate(aFecG(0).Text) = False Then aFecG(0).Focus() : Exit Sub
        '=========================================================================================


        ' Compruebo que se haya metido un iva
        If aAlfG(0).Text.Trim = "" Then
            MsgBox("Debe introducir un Codigo de Iva de Contabilidad", MsgBoxStyle.Information)
            aAlfG(0).Focus()
            Exit Sub
        End If

        ' Miro a ver si exites el Iva
        Try

            lsTablasSiconta(iIVASiconta).GetEqual("Codigo='" & aAlfG(0).Text.Trim & "'")
            If lsTablasSiconta(iIVASiconta).Status = 4 Then
                MsgBox("Debe introducir un Codigo de Iva de Contabilidad Valido", MsgBoxStyle.Information)
                aAlfG(0).Focus()
                Exit Sub
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If aAlfG(1).Text.Trim <> "" Then
            ' Miro a ver si exites el Iva
            Try

                lsTablasSiconta(iIVASiconta).GetEqual("Codigo='" & aAlfG(1).Text.Trim & "'")
                If lsTablasSiconta(iIVASiconta).Status = 4 Then
                    MsgBox("Debe introducir un Codigo de Iva de Contabilidad Valido", MsgBoxStyle.Information)
                    aAlfG(1).Focus()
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

            aNumG(0).Focus() 'aAlfG(0).Focus()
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

    'Devuelve el ID de la línea
    Private Function fnGrabarLinea() As Integer
        Dim vExiste As Boolean = False

        fnGrabarLinea = 0

        Try
            '---- Tres líneas como máximo -----------------------
            'If SV.Maximum = 4 Then
            '    MsgBox("Límite de líneas alcanzado.", MsgBoxStyle.Information)
            '    Exit Function
            'End If
            '----------------------------------------------------

            If lsTablas(iIVAa).GetEqual("Id='" & CGrid.Text(Grid.Row, vCId) & "'") = False Then
                lsTablas(iIVAa).AddNew()
            Else
                vExiste = True
            End If


            lsTablas(iIVAa).Fila("Codigo") = lblCodIva.Tag
            lsTablas(iIVAa).Fila("IVA") = aNumG(0).Value
            lsTablas(iIVAa).Fila("REC") = aNumG(1).Value
            lsTablas(iIVAa).Fila("FechaFin") = fnValidaFecha(aFecG(0).Text, SentidoFecha.F_Grabar)
            lsTablas(iIVAa).Fila("Pais") = lblPais.Tag
            lsTablas(iIVAa).Fila("Codigo_Contabilidad") = aAlfG(0).Text
            lsTablas(iIVAa).Fila("Codigo_ContabilidadRec") = aAlfG(1).Text
            If vExiste = False Then
                fnGrabarLinea = lsTablas(iIVAa).Insert(True)
            Else
                fnGrabarLinea = lsTablas(iIVAa).Fila("Id")
                lsTablas(iIVAa).Update()
            End If

            If lsTablas(iIVAa).Status <> 0 Then
                fnGrabarLinea = 0
                sbERRORES(lsTablas(iIVAa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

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
            CGrid.CtrlFecha = aFecG

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0
            CGrid.PrimerFecha = 0

            CGrid.NumLineas = 6



            ' Titulos: Cabeceras de la Grid            
            '                  0       1       2       3      4
            CGrid.Titulos = " % IVA | % REC |Fecha Fin|Sin Rec.|Con Rec.|Id"

            vCIVA = 0 'Columna %IVA
            vCREC = 1 'Columna %REC
            vCFin = 2 'Columna Fecha Fin
            vCCod = 3 'Columna Código Conta
            vCCodR = 4 'Columna Código Conta Recargo
            vCId = 5  'Columna Id



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                0 1 2 3
            CGrid.NumCar = "0404100202"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGrid.Decimales = "0202000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGrid.Alinear = "22222"
            CGrid.AlinearCab = "22222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "NNFAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 6
            CGrid.ColInvisible = 1

            CGrid.Config_Grid()
            'CGrid.CentrarGrid(SicoGroupGrid)

            lblCabecera.Top = Grid.Top - lblCabecera.Height
            lblCabecera.Width = Grid.Width - Grid.get_ColPos(vCCod)
            lblCabecera.Left = Grid.Left + Grid.get_ColPos(vCCod)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()
        Dim vLineaGrid As Integer = 1

        Try

            ReDim Gridarray(Grid.Cols - 1)

            If lsTablas(iIVAa).TotalRecords = 0 Then Exit Sub

            lsTablas(iIVAa).MoveFrist()
            Do Until lsTablas(iIVAa).Status = 9
                Gridarray(vCCod) = lsTablas(iIVAa).Fila("Codigo_Contabilidad").ToString
                Gridarray(vCCodR) = lsTablas(iIVAa).Fila("Codigo_ContabilidadRec").ToString
                Gridarray(vCIVA) = lsTablas(iIVAa).Fila("IVA").ToString
                Gridarray(vCREC) = lsTablas(iIVAa).Fila("REC").ToString
                Gridarray(vCFin) = fnValidaFecha(lsTablas(iIVAa).Fila("FechaFin").ToString, SentidoFecha.F_Leer)
                Gridarray(vCId) = lsTablas(iIVAa).Fila("Id").ToString

                CGrid.CargaLineas(Gridarray, vLineaGrid)
                vLineaGrid = vLineaGrid + 1

                lsTablas(iIVAa).MoveNext()
            Loop

            SV.Value = SV.Maximum

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



End Class
