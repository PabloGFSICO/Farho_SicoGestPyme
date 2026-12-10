Public Class frmBusquedaSQLSiconta



#Region "Declaraciones"

    '    Dim tBusca As SicoBBDD.BBDD.SQLServerBloqueos 'Tabla auxiliar
    Public ConsGrid As New SicoClasesNET2013.clsGrid

    Dim vPosi As Integer
    Dim vSaca As Short
    Dim vTextoClaves As String, vNombreClaves As String, vNCla As Integer
    Dim vPrimera As Boolean
    Dim vIndice As Short
    Dim vClaveBusca As String

    Dim aNumeroClave As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.OptionButton.SicoOption)
    Dim abtnOpciones As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)

#End Region

#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''' <summary>
    ''' Configura los eventos y los controles
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        abtnOpciones = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnOpciones", Me)

        'Botones
        ' * Aqui hay que poner todos los Eventos que vamos a Controlar. Si uno no se usa no se pone
        For Each btnOpciones As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
            AddHandler btnOpciones.SICOBoton_OnClick, AddressOf Me.btnOpciones_click
        Next

    End Sub


    ''' <summary>
    ''' Elimina los manejadores de eventos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler


        ' ****************************************************************************
        ' * Elimino los Option Butons creados en tiempo de Ejecución para las claves *
        Dim vIdx As Short
        vIdx = 0
        Do
            If frClaves.Controls.Item(vIdx).Name <> "optClave_00" Then
                frClaves.Controls.Remove(frClaves.Controls.Item(vIdx))
                vIdx = 0
            Else
                vIdx = vIdx + 1
            End If
        Loop Until frClaves.Controls.Count = 1
        ' ****************************************************************************

        'Option Button
        For Each vOpt As SicontrolesWindowsNET.OptionButton.SicoOption In aNumeroClave
            RemoveHandler vOpt.Click, AddressOf Me.NumeroClave_ValueChanged
        Next

        'Botones
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        For Each btnOpciones As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
            RemoveHandler btnOpciones.SICOBoton_OnClick, AddressOf Me.btnOpciones_click
        Next

    End Sub

#End Region

#Region "Botones"

    Sub btnOpciones_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            vIndice = abtnOpciones.Index(sender)

            Select Case vIndice
                Case 0  '   Seleccionar
                    Application.DoEvents()
                    sbSelecciona()

                Case 1  '   Salir
                    sbCierra()
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

#End Region

#Region "Caja de Texto"

    Private Sub Texto_Busca_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Texto_Busca.KeyDown

        Select Case e.KeyCode
            Case 13
                sbSelecciona() : Exit Sub

            Case 27
                sbCierra() : Exit Sub

            Case 40
                Lista1.Focus()
        End Select

    End Sub

    Private Sub Texto_Busca_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Texto_Busca.Enter

        'SendKeys.Send("{del}")
        Lista1.Select(Lista1.Row, Lista1.Col)

    End Sub

    Private Sub Texto_Busca_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Texto_Busca.SicoText_OnTextChanged
        sbBusca()
        Lista1.Select(Lista1.Row, Lista1.Col)
    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()
            sbConfigurar_Pantalla()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Cursor = Cursors.Default

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Texto_Busca.Focus()

    End Sub

    Private Sub Me_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            vOp = 0
            sbEliminar_Manejadores_Eventos()
            vOp = 1
            Texto_Busca.Text = ""
            vOp = 2
            ConsGrid.Buscando = False
            vOp = 3
            ConsGrid = Nothing
            vOp = 4
            sbCerrarTablas(Me)
            vOp = 5

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "OptionButton"

    Sub NumeroClave_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aNumeroClave.Index(sender)
        vClaveBusca = Devuelve_Valor(vIndice)

        sbBusca()

        Application.DoEvents()

        If vPrimera = False Then Texto_Busca.Focus()
        vPrimera = False

    End Sub

    Private Sub Me_aOpt_SicoOption_ValueChanged(sender As Object, e As System.EventArgs) Handles Me.aOpt_SicoOption_ValueChanged

        If aOpt(0).Checked = True Then
            vModoBusqueda = "I" 'buscar por inicio del campo
        Else
            vModoBusqueda = "C" 'buscar por cualquier parte del campo
        End If

        Texto_Busca.Focus()

    End Sub

#End Region

#Region "Grid"

    Private Sub Lista1_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Lista1.AfterRowColChange
        ConsGrid.LineaMouseUp = e.NewRange.r1
    End Sub

    Private Sub Lista1_DoubleClick(sender As Object, e As System.EventArgs) Handles Lista1.DoubleClick
        sbSelecciona() : Exit Sub
    End Sub

    Private Sub Lista1_GotFocus(sender As Object, e As System.EventArgs) Handles Lista1.GotFocus
        Lista1.Select(Lista1.Row, Lista1.Col)
    End Sub

    Private Sub Lista1_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Lista1.KeyDown
        e.Handled = False
        ConsGrid.GridKeyDown(e.KeyCode, e)
        Select Case e.KeyCode
            Case 13
                sbSelecciona() : Exit Sub
            Case 27
                sbCierra() : Exit Sub
        End Select
    End Sub

#End Region

    '=============================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            If fnAbreTablaAuxSiconta(iAuxBuscaSiconta, vIdxTablaBusca, Me.Name) = False Then Exit Function
            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbBusca()
        Dim vComodin As String = "%"
        Dim vSQL As String = ""

        ' ** Mod 09/08/2017. Variables para que en articulos se pueda poner Stock
        Dim sAliasTabla As String = ""
        Dim sOrdenTabla As String = ""
        Dim sNombreTabla As String = ""
        ' **********

        If aOpt(0).Checked = True Then vComodin = "" 'buscar solo por el inicio del campo

        Try
            vOp = 0
            If vDistinctBusca = True Then
                vOp = 1
                vDistinctBusca = False
                vOp = 2
                If vCampoDistin.Trim <> "" Then
                    vOp = 3
                    vSQL = "SELECT DISTINCT " & vCampoDistin
                Else
                    vOp = 4
                    vSQL = "SELECT DISTINCT " & vNombreClaves.Replace("|", ",")
                End If
            Else
                vOp = 5
                vSQL = "SELECT " & ConsGrid.CamposTambor
            End If

            vOp = 6

            vSQL = vSQL & " FROM " & lsTablasSiconta(iAuxBuscaSiconta).Tabla_Parseada & " " & sAliasTabla & " WHERE " & vClaveBusca & " Like '" & vComodin & Replace(Texto_Busca.Text, "'", "''") & "%'"


            '---- FILTRO BUSCA -----------------------
            If vFiltroBusca <> "" Then
                Texto_Busca.Tag = vFiltroBusca
                vFiltroBusca = ""
            End If

            If Texto_Busca.Tag <> "" Then
                vSQL = vSQL & " AND " & Texto_Busca.Tag
            End If
            '-----------------------------------------

            vSQL = vSQL & " ORDER BY " & sOrdenTabla & vClaveBusca

            Lista1.DataSource = lsTablasSiconta(iAuxBuscaSiconta).SeleccionarSQLaDataTableFill(vSQL)

            If lsTablasSiconta(iAuxBuscaSiconta).Status <> 0 Then
                sbERRORES(lsTablasSiconta(iAuxBuscaSiconta), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "][vOP=" & vOp & "][vNombreClaves=" & vNombreClaves & "][ConsGrid.CamposTambor=" & ConsGrid.CamposTambor & "]")
        End Try

    End Sub

    Private Sub sbConfigurar_Pantalla()
        Dim i As Integer
        Dim vTextoOption() As String

        Try
            ConsGrid.Buscando = True

            vPrimera = True
            vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""

            '=====================================================
            'CONFIGURACION MODO DE BUSQUEDA
            '=====================================================
            If vModoBusqueda = "I" Then
                aOpt(0).Checked = True 'buscar por inicio del campo
            Else
                aOpt(1).Checked = True 'buscar por cualquier parte del campo
            End If
            '=====================================================



            '=====================================================
            ' Con esto creo los Option Button Propiamente dichos. 
            '=====================================================
            Erase Devuelve_Valor
            Devuelve_Valor = Split(vNombreClaves, "|") 'nombres de los campos de busqueda
            vTextoOption = Split(vTextoClaves, "|")     'texto para los option

            For i = 0 To UBound(Devuelve_Valor)
                ' Ahora en los titulos de la clave lleva # y el numero del campo que es clave
                ' Aqui quito a devuelve_valor esto y le tbcpoclave le pongo en campo de la clave
                If i <> 0 Then
                    Dim NewOptBtn As New SicontrolesWindowsNET.OptionButton.SicoOption
                    NewOptBtn.Name = "optClave_" & Format(i, 0)
                    NewOptBtn.Height = optClave_00.Height
                    NewOptBtn.Width = optClave_00.Width
                    NewOptBtn.Visible = True
                    NewOptBtn.TextAlign = ContentAlignment.MiddleLeft
                    NewOptBtn.OptionAnchoCircle = optClave_00.OptionAnchoCircle
                    NewOptBtn.OptionFocusCircle = optClave_00.OptionFocusCircle
                    NewOptBtn.OptionFocusColor = optClave_00.OptionFocusColor
                    NewOptBtn.OptionHoverColor = optClave_00.OptionHoverColor
                    NewOptBtn.OptionChekedColor = optClave_00.OptionChekedColor
                    NewOptBtn.OptionColor = optClave_00.OptionColor
                    NewOptBtn.Font = optClave_00.Font
                    'NewOptBtn.Text = Devuelve_Valor(i)
                    NewOptBtn.Text = vTextoOption(i)
                    frClaves.Controls.Add(NewOptBtn)
                End If
            Next i


            '======================================================
            ' Ahora Creo el array de controles del option button  
            '======================================================
            aNumeroClave = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.OptionButton.SicoOption)("optClave", Me)

            ' Option Button
            For Each vopt As SicontrolesWindowsNET.OptionButton.SicoOption In aNumeroClave
                'AddHandler vopt.Click, AddressOf Me.NumeroClave_Click
                AddHandler vopt.SicoOption_ValueChanged, AddressOf Me.NumeroClave_ValueChanged
            Next

            For i = 0 To UBound(Devuelve_Valor)
                If i <> 0 Then
                    If i = 1 Then
                        aNumeroClave(i).Top = aNumeroClave(0).Top + aNumeroClave(0).Height + 2
                        aNumeroClave(i).Left = aNumeroClave(0).Left
                    End If

                    Select Case i Mod 2
                        Case 0
                            aNumeroClave(i).Top = aNumeroClave(0).Top
                            vPosi = i \ 2
                            aNumeroClave(i).Left = aNumeroClave(0).Left + (1 + aNumeroClave(0).Width) * vPosi
                        Case Else
                            vPosi = i \ 2
                            aNumeroClave(i).Top = aNumeroClave(1).Top
                            aNumeroClave(i).Left = aNumeroClave(1).Left + (1 + aNumeroClave(1).Width) * vPosi
                    End Select
                End If

                'aNumeroClave(i).Text = Devuelve_Valor(i)
                aNumeroClave(i).Text = "&" & i + 1 & "-" & vTextoOption(i)
                If Devuelve_Valor(i) = vClaveBusca Then vNCla = i
            Next i
            '======================================================

            aNumeroClave(vNCla).Checked = True

            If vPrimera = False Then Texto_Busca.Focus()
            vPrimera = False

            sbBusca()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()
        Static IndiFic As Integer
        Dim vNombreT As String 'Nombre de tabla sin empresa y año

        Try
            '---- Quitar empresa y año al nombre de la tabla, para buscar su configuracion -----
            vNombreT = Replace(lsTablasSiconta(iAuxBuscaSiconta).Tabla, vCodEmpre, "")
            vNombreT = Replace(vNombreT, vAnoCurso, "")
            '-----------------------------------------------------------------------------------

            ConsGrid.Tabla = Lista1
            ConsGrid.Forma = Me
            ConsGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            ConsGrid.ImagenColumnaFija = Nothing
            ConsGrid.MostrarCeroEnColumnas = ""
            ConsGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(ConsGrid)

            ConsGrid.Titulos = ""
            ConsGrid.NumCar = ""
            ConsGrid.Alinear = ""
            ConsGrid.AlinearCab = ""
            ConsGrid.TipoCampo = ""
            ConsGrid.Decimales = ""
            ConsGrid.NumLineas = 21
            ConsGrid.ColInvisible = 0
            ConsGrid.NumCol = 0

            ConsGrid.ColorLineaPar = fnPonColor(eColor.AmarilloClaro)
            ConsGrid.ColorLineaImpar = fnPonColor(eColor.AmarilloClaro)

            '---- Buscar la tabla de busqueda para leer su configuración ----------------------
            vSalir = True
            For IndiFic = 0 To UBound(tbClaveSiconta, 2)
                If vNombreT.ToUpper = tbClaveSiconta(0, IndiFic).ToUpper Then vSalir = False : Exit For
            Next
            If vSalir = True Then
                MsgBox("La tabla '" & vNombreT.ToUpper & "' no existe en la configuración de busqueda.", MsgBoxStyle.Critical)
                Exit Sub
            End If
            '----------------------------------------------------------------------------------

            Me.Text = tbClaveSiconta(2, IndiFic)
            vSaca = Val(tbClaveSiconta(3, IndiFic))
            ConsGrid.CamposTambor = tbClaveSiconta(4, IndiFic)
            vNombreClaves = tbClaveSiconta(5, IndiFic) 'Nombre interno de las claves (Base de datos)
            vTextoClaves = tbClaveSiconta(6, IndiFic) 'Nombre visible de las claves (Option.text)
            vClaveBusca = tbClaveSiconta(1, IndiFic)

            If InStr(vNombreClaves, vClaveBusca) = 0 Then
                MsgBox("La clave de búsqueda configurada '" & vClaveBusca & "' no existe.", MsgBoxStyle.Critical)
            End If

            ' ConsGrid.NumCol = 2

            ConsGrid.Config_Grid()
            Lista1.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExMove
            Lista1.BackColorFixed = Color.RoyalBlue
            Lista1.ForeColorFixed = Color.White
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbCierra()
        ' Función que ejecuta lo que tendria que ir en el boton de Fin.
        ' Poniendolo en funciones no necesitamos el envia_mensaje ya que llamamos a la fu
        Application.DoEvents()
        Me.Close() : Exit Sub
    End Sub

    Private Sub sbSelecciona()

        Application.DoEvents()
        vTraspasa = Lista1.get_TextMatrix(Lista1.Row, vSaca)
        sbCierra() : Exit Sub

    End Sub

#End Region



End Class