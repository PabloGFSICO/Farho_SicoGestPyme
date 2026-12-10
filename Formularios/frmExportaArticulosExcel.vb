Imports Microsoft.Office.Interop
Public Class frmExportaArticulosExcel



#Region "Declaraciones"

    '-------------------------------------------------------------------------------------------------------------
    ' Declaracion de los arrays para los controles 
    '-------------------------------------------------------------------------------------------------------------
    Dim aLimite As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim abtnOpciones As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    Dim aTImpre As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.OptionButton.SicoOption)
    '-------------------------------------------------------------------------------------------------------------

    '#borrar# Public tAuxLis As SicoBBDD.BBDD.SQLServerBloqueos 'Apertura de tabla auxiliar

    Dim vIndice As Short
    Dim vIdNodo As Integer = 0 'Id de los elementos del Nodo
    Dim vImpreLinea As Boolean
    Dim vPrimero As Boolean
    Dim vIndi As Integer = 0
    Dim vNumLineasList2 As Integer
    Dim vNodo As System.Windows.Forms.TreeNode   'Para cargar los campos en el Tree
    Dim vPulsado As Boolean, vAdemas As Short, vNumDec As Short, vNumero As String
    Dim vAnchoColTama As Short = 50
    Dim vAnchoScroll As Short = 20
    Dim vInicio As String, vFinal As String
    Dim vMaestrosCargados As String 'Para cuando se incluye más de un campo de un SubMaestro, cargar solo una vez el maestro
    Dim vCancela_Impresion As Boolean
    Dim vNomFichero As String
    Dim LetraIncialExcel As Integer = 65
    Dim LetraFinalExcel As String = ""
    Dim vFila As Integer = 0

#End Region



#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''' <summary>
    ''' Configura los eventos y los controles
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()
        aLimite = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("Limite", Me)
        abtnOpciones = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnOpciones", Me)
        aTImpre = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.OptionButton.SicoOption)("TImpre", Me)

        'Caja de Texto
        For Each txt As SicontrolesWindowsNET.Texto.SicoText In aLimite
            ' AddHandler txt.KeyPress, AddressOf Me.alf_KeyPress //En este Formulario no uso el KeyPress asi que no lo pongo
            AddHandler txt.SicoText_OnGotFocus, AddressOf Me.Limite_GotFocus
            AddHandler txt.KeyDown, AddressOf Me.Limite_KeyDown
        Next

        'Botones
        ' * Aqui hay que poner todos los Eventos que vamos a Controlar. Si uno no se usa no se pone
        For Each btnOpciones As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
            AddHandler btnOpciones.SICOBoton_OnClick, AddressOf Me.btnOpciones_Click
        Next
    End Sub


    ''' <summary>
    ''' Elimina los manejadores de eventos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        'Caja de Texto
        For Each txt As SicontrolesWindowsNET.Texto.SicoText In aLimite
            RemoveHandler txt.SicoText_OnGotFocus, AddressOf Me.Limite_GotFocus
            RemoveHandler txt.KeyDown, AddressOf Me.Limite_KeyDown
        Next

        'Botones
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        For Each btnOpciones As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
            RemoveHandler btnOpciones.SICOBoton_OnClick, AddressOf Me.btnOpciones_Click
        Next
    End Sub

#End Region



#Region "Botones"

    Private Sub btnOpciones_Click(sender As System.Object, e As System.EventArgs)
        Dim X As Integer

        vIndice = abtnOpciones.Index(sender)

        Try
            Select Case vIndice
                Case 0  'Marcar Todos los Campos
                    List2.Clear()

                    List2.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDNone
                    For X = 0 To Tree.Nodes.Count - 1
                        Tree.Nodes.Item(X).Checked = True
                    Next X

                    List2.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDDirect
                    List2.set_ColWidth(0, List2.Width - vAnchoColTama - vAnchoScroll)
                    List2.set_ColWidth(1, vAnchoColTama)

                    List2.set_ColHidden(2, True)
                    List2.set_ColHidden(3, True)
                    List2.FixedCols = 1
                    List2.Col = 1
                    List2.Refresh()
                    List2.Row = 0



                Case 1  'Desmarcar Todos los Campos
                    List2.Clear()

                    List2.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDNone
                    For X = 0 To Tree.Nodes.Count - 1
                        Tree.Nodes.Item(X).Checked = False
                    Next X
                    List2.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDDirect
                    List2.set_ColWidth(0, List2.Width - vAnchoColTama - vAnchoScroll)
                    List2.set_ColWidth(1, vAnchoColTama)
                    List2.set_ColHidden(2, True)
                    List2.set_ColHidden(3, True)
                    List2.FixedCols = 1
                    List2.Col = 0
                    List2.Refresh()




                Case 2  'Exporta Excell

                    vCancela_Unload = True

                    vImpreLinea = True

                    Dim i As Integer
                    For i = 0 To List2.Rows - 1
                        List2.Row = i : List2.Col = 0
                        If Trim(List2.Text) = "" Then Exit For
                    Next i
                    vIndi = i

                    If vIndi = 0 Then MsgBox("No hay campos seleccionados.", MsgBoxStyle.Information) : vCancela_Unload = True : Exit Sub

                    vCancela_Impresion = False
                    vListado_Campos = "" : vListado_Cabeceras = "" : vListado_Caracteres = ""
                    ReDim tbListCabecera(0 To 2, 0 To vIndi)
                    For i = 0 To vIndi - 1
                        List2.Row = i : List2.Col = 0
                        If Trim(List2.Text) <> "" Then
                            tbListCabecera(0, i) = List2.Text 'Nombre campo
                            List2.Col = 1
                            tbListCabecera(1, i) = List2.Text 'Tamaño del Campo                        
                            If IsNumeric(tbListCabecera(1, i)) = False Then
                                tbListCabecera(1, i) = vAnchoColTama
                            End If

                            'List2.Col = 2  'Indice Nodo
                            List2.Col = 3
                            tbListCabecera(2, i) = List2.Text 'Tipo Campo
                        End If
                    Next i

                    Cursor = Cursors.WaitCursor

                    sbCrea_Listado()

                    Cursor = Cursors.Default

                Case 5  '   Salir
                    Me.Close()
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub btnParar_Click(sender As Object, e As System.EventArgs) Handles btnParar.Click
        vImpreLinea = False
        PanelImpre.Visible = False
    End Sub

#End Region



#Region "Formulario"

    Private Sub frmListadorMaestros_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        '---- Configurar array de controles -------------------
        sbConfigurar_ArraysCtrl()
        Me.UsarArrysControles = True
        Me.InicializarArraysControles()
        '------------------------------------------------------

        vSalir = False
        vPulsado = False

        Me.CentraForm()

        Try
            If fnAbrirTablas() = False Then vSalir = True

            List2.HighLight = False
            List2.set_ColWidth(0, List2.Width - vAnchoColTama - vAnchoScroll) 'Nombre campo
            List2.set_ColWidth(1, vAnchoColTama) 'Ancho campo
            List2.set_ColHidden(2, True) 'Indice Nodo
            List2.set_ColHidden(3, True) 'Nombre tabla SubMaestro            
            List2.FixedCols = 1
            vNumLineasList2 = 0

            '---- Colocar paneles de campos seleccionados ------------
            PnCab1.Left = List2.Left
            PnCab1.Width = List2.get_ColWidth(0)
            PnCab2.Width = List2.get_ColWidth(1)
            PnCab2.Left = PnCab1.Left + PnCab1.Width
            '--------------------------------------------------------


            '------------------------------------------------------------------------------
            ' Cargar los campos en List y combo
            '------------------------------------------------------------------------------
            sbCargarCampos()

            List2.Rows = vNumLineasList2 'Tree.Nodes.Count
            If Combo1.Items.Count > 0 Then Combo1.SelectedIndex = 0
            '------------------------------------------------------------------------------

            vPrimero = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Tabla=" & lsTablas(iAuxLis).Tabla & "]")
        End Try
    End Sub

    Private Sub frmListadorMaestros_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
        Cursor = Cursors.Default
    End Sub

    Private Sub frmListadorMaestros_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            sbEliminar_Manejadores_Eventos()

            vListado_Cabeceras = "" : vListado_Caracteres = "" : vListado_Alinear = "" : vListado_AlinearCab = "" : vListado_TipoCampo = "" : vListado_Decimales = "" : MaxCol = 0 : MaxRow = 0
            vCancela_Unload = False
            vNodo = Nothing

            sbCerrarTablas(Me)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Texto Limite"

    Private Sub Limite_GotFocus(sender As System.Object, e As System.EventArgs)
        vIndice = aLimite.Index(sender)
        aLimite(vIndice).SelectionStart_Texto = 0
    End Sub

    Private Sub Limite_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs)
        vIndice = aLimite.Index(sender)
    End Sub

#End Region



#Region "Treeview"

    Private Sub Tree_AfterCheck(sender As Object, e As System.Windows.Forms.TreeViewEventArgs) Handles Tree.AfterCheck
        Dim i As Integer, X As Integer
        Dim tTMP

        If vPulsado = True Then Exit Sub
        List2.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDNone

        Select Case e.Node.Checked
            Case True   'Campo seleccionado
                If e.Node.GetNodeCount(False) = 0 Then  'Comprobar si es campo
                    If vPrimero = True Then
                        vPrimero = False
                        lsTablas(iAuxLis).MoveFrist()
                    End If

                    List2.Col = 2
                    For i = 0 To List2.Rows - 1
                        List2.Row = i : List2.Col = 2
                        List2.set_ColAlignment(0, 0)
                        If Trim(List2.Text) = "" Then Exit For
                    Next i
                    List2.Row = i

                    '---- Cargar en la columna 1 del List2 el indice de la posición del campo en el Tree ----
                    'Para cuando se pase del List2 al Tree volver a ponerlo en la misma posicion de la lista
                    'Columna 0 = Nombre del campo
                    tTMP = Split(e.Node.Tag, "|")
                    List2.Col = 0
                    List2.Text = e.Node.FullPath
                    List2.Col = 1
                    List2.Text = tTMP(1)
                    List2.Col = 2
                    List2.Text = e.Node.Index
                    List2.Col = 3   'Nombre del fichero maestro del SubCampo
                    List2.Text = tTMP(0)
                    'List2.Col = 0 ' Me vulevo a posicionar en la columna 0 para que al cargarlo de esta manera desplaza hacia la dcha la grid
                    '-----------------------------------------------------------------------------------------

                    '---- Desmarcar el Maestro del campo ---- 
                    Dim vTodosMarcados = True

                    If Not IsNothing(e.Node.Parent) Then
                        For X = 0 To e.Node.Parent.Nodes.Count - 1
                            If e.Node.Parent.Nodes(X).Checked = False Then
                                vTodosMarcados = False
                            End If
                        Next

                        If vTodosMarcados Then
                            vPulsado = True
                            e.Node.Parent.Checked = True
                            vPulsado = False
                        End If
                    End If
                Else
                    '---- Marcar todos los campos del Maestro seleccionado ----
                    For X = 0 To e.Node.Nodes.Count - 1
                        ' Solo marco los que no esten marcados de antemano.
                        If e.Node.Nodes(X).Checked = False Then e.Node.Nodes(X).Checked = True
                    Next X
                    '----------------------------------------------------------
                End If



            Case False  'Campo desseleccionado
                If e.Node.GetNodeCount(False) = 0 Then
                    '---- Buscar el index del Nodo en la List2 para quitarlo ----
                    For i = 0 To List2.Rows - 1
                        List2.Row = i
                        List2.Col = 2

                        If Trim(List2.get_TextMatrix(i, 0)) = Trim(e.Node.FullPath) Then
                            List2.RemoveItem(i)          'Eliminar el campo seleccionado del List2
                            List2.Rows = List2.Rows + 1 'Mantener el mismo nº de líneas
                            List2.Col = 0
                            Exit For
                        End If
                    Next i
                    '------------------------------------------------------------

                    '---- Desmarcar el Maestro del campo ----                    
                    Dim vTodosMarcados = True

                    If Not IsNothing(e.Node.Parent) Then
                        For X = 0 To e.Node.Parent.Nodes.Count - 1
                            If e.Node.Parent.Nodes(X).Checked = False Then
                                vTodosMarcados = False
                            End If
                        Next X

                        If Not vTodosMarcados Then
                            vPulsado = True
                            e.Node.Parent.Checked = False
                            vPulsado = False
                        End If
                    End If
                    '----------------------------------------
                Else
                    '----Desseleccionar todos los campos del maestro seleccionado ----
                    For X = 0 To e.Node.Nodes.Count - 1
                        '---- Buscar el index del Nodo en la List2 para quitarlo ----
                        If InStr(e.Node.Nodes(X).FullPath, "\") <> 0 Then
                            For i = 0 To List2.Rows - 1
                                List2.Row = i
                                List2.Col = 2
                                If InStr(List2.get_TextMatrix(i, 0), "\") <> 0 Then
                                    If Trim(List2.get_TextMatrix(i, 0)) = Trim(e.Node.Nodes(X).FullPath) Then
                                        List2.RemoveItem(i)          'Eliminar el campo seleccionado del List2
                                        List2.Rows = List2.Rows + 1 'Mantener el mismo nº de líneas
                                        List2.Col = 0
                                        i = 0
                                        Exit For
                                    End If
                                End If
                            Next i

                            vPulsado = True
                            e.Node.Nodes(X).Checked = False
                            vPulsado = False
                        End If
                        '------------------------------------------------------------
                    Next X
                    List2.Col = 0
                    '-----------------------------------------------------------------
                End If
        End Select
        List2.Redraw = C1.Win.C1FlexGrid.Classic.RedrawSettings.flexRDDirect
    End Sub

#End Region



    '====================================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            If fnAbreTablaAux(iAuxLis, iArt, Me.Name) = False Then Exit Function

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    'CARGAR CAMPOS DE TABLA
    Private Sub sbCargarCampos()
        Try
            Dim vCampos() As String = fnLeerCamposTabla(lsTablas(iAuxLis).Tabla)
            Dim vTipoCampo As strTipoDatosCampo

            For i As Integer = 0 To vCampos.Length - 1

                vTipoCampo = fnTipoDatos(lsTablas(iAuxLis).Tabla, vCampos(i))
                vIdNodo = vIdNodo + 1
                vNodo = Tree.Nodes.Add("C" & vIdNodo.ToString, vCampos(i))
                vNodo.Tag = vTipoCampo.TipoDatos.ToString & "|" & Convert.ToString(vTipoCampo.Longitud)
                vNumLineasList2 = vNumLineasList2 + 1

                'Cargar el combo del campo de orden
                Combo1.Items.Add(vCampos(i))

            Next
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub



    Sub sbCrea_Listado()

        Dim Vfiltro1 As String = ""
        Dim Ndatos As String = ""
        Dim Nnumeros As Double = 0
        Dim HayDatos As Boolean = False


        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add


        Try

            ' vExcel.Visible = False 'TRUE = Mostrar excel

            '---- Limites -------------------------------------------------------
            vInicio = aLimite(0).Text
            vFinal = aLimite(1).Text

            If IsDate(vInicio) = True Then
                vInicio = fnValidaFecha(vInicio, SentidoFecha.F_Grabar)
            End If

            If IsDate(vFinal) = True Then
                vFinal = fnValidaFecha(vFinal, SentidoFecha.F_Grabar)
            End If

            If vInicio.Trim <> "" Then
                vInicio = "'" & vInicio & "'"
            End If

            If vFinal.Trim <> "" Then
                vFinal = "'" & vFinal & "'"
            End If



            '---- Leer registros---------------------------------------------------
            Dim vRegistro As Integer = 1
            Dim vSQLLectura As SqlClient.SqlDataReader
            Dim vFiltro As String = "with Filas as (select row_number() over(order by " & Combo1.Text & " desc) as 'nfila', * from " & lsTablas(iAuxLis).Tabla_Parseada

            '----- CONSTRUIR CONSULTA --------------
            If vInicio.Trim <> "" Then
                Vfiltro1 = Combo1.Text & ">=" & vInicio
            End If

            If vFinal.Trim <> "" Then
                If Vfiltro1.Trim <> "" Then
                    Vfiltro1 = Vfiltro1 & " AND " & Combo1.Text & "<=" & vFinal
                Else
                    Vfiltro1 = Combo1.Text & "<=" & vFinal
                End If
            End If

            If Vfiltro1.Trim <> "" Then
                vFiltro = vFiltro & " where " & Vfiltro1
            End If

            vFiltro = vFiltro & ")"


            vFiltro = vFiltro & " select * from Filas order by NFila Desc "


            vSQLLectura = lsTablas(iAuxLis).SeleccionarSQLaDataReader(vFiltro)

            vFila = 0

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        Application.DoEvents()
                        '-----------------------------
                        ' Componer Cadena de Detalle
                        '-----------------------------
                        HayDatos = True

                        For i = 0 To UBound(tbListCabecera, 2) - 1
                            If vFila = 0 Then
                                Compon_Cabecera()
                                vFila = vFila + 1
                            End If

                            Ndatos = vSQLLectura(tbListCabecera(0, i)).ToString
                            If fnLeft(tbListCabecera(2, i).ToString, 1) = "F" Then
                                Ndatos = fnValidaFecha(vSQLLectura(tbListCabecera(0, i)).ToString, SentidoFecha.F_Leer)
                                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).Value = Ndatos.ToString
                            ElseIf fnLeft(tbListCabecera(2, i).ToString, 1) = "N" Then
                                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).numberformat = "#,##0.00"
                                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).Value = vSQLLectura(tbListCabecera(0, i))
                            Else
                                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).numberformat = "@"
                                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).Value = Ndatos.ToString
                            End If
                        Next

                        vFila = vFila + 1

                        If vImpreLinea = False Then Exit Do

                    Loop

                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If

            Catch ex As Exception
                If vSQLLectura.IsClosed = False Then
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If
                sbOnERROR(Name, ex.ToString)
            End Try
            '---------------------------------------------------------------------

            If HayDatos = True Then
                With oSheet.Range("A1" & ":" & LetraFinalExcel & vFila)
                    .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter 'Alineación
                    .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea superior del rango
                    .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea inferior del rango
                    .Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea izquierda del rango
                    .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous 'Linea derecha del rango
                    .Borders(Excel.XlBordersIndex.xlInsideHorizontal).LineStyle = Excel.XlLineStyle.xlContinuous 'Lineas horizontales del interior del rango
                    .Borders(Excel.XlBordersIndex.xlInsideVertical).LineStyle = Excel.XlLineStyle.xlContinuous 'Lineas verticales del interior del rango
                End With


                fnDialogoGuardarArchivo("Guardar Como", "Libro de Excel|")

                If vNomFichero.ToString <> "" Then

                    If vNomFichero.Trim <> "" Then oBook.SaveAs(vNomFichero)

                End If

            End If

            oBook.Close(False)
            oBook = Nothing
            oExcel.Quit()
            oExcel = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



    Sub Compon_Cabecera()

        Try

            oSheet = oBook.Worksheets(1)

            For i As Integer = 0 To UBound(tbListCabecera, 2) - 1
                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).Value = tbListCabecera(0, i)
                oSheet.Range(Chr(LetraIncialExcel + i).ToString & (vFila + 1)).ColumnWidth = tbListCabecera(1, i)
                LetraFinalExcel = Chr(LetraIncialExcel + i).ToString & (vFila + 1)
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDialogoAbrirTextos(TituloDialogo As String, DialogoFiltro As String)
        Dim vResultado As System.Windows.Forms.DialogResult

        Try
            FDSave.Title = TituloDialogo
            FDSave.Filter = DialogoFiltro
            FDSave.FileName = ""
            vResultado = FDSave.ShowDialog()

            Select Case vResultado
                Case DialogResult.Abort, DialogResult.Cancel
                    vCancela_Impresion = True

                Case Else
                    vCancela_Impresion = False
            End Select
        Catch
            '*If Err() = 32755 Then
            vCancela_Impresion = True
            ChDrive(fnLeft(vDirectorio, 2))
            ChDir(vDirectorio)
            Exit Sub
            '*End If
        End Try

    End Sub

#End Region



End Class