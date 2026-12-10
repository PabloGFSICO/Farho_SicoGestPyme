Public Class frmBuscaSinNumero

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid de 'Documentos'
    '================================================    
    Dim CGridP As New SicoClasesNET2013.clsGrid()
    Dim vCCliP As Integer = 0 'Columna cLIENTE
    Dim vCNumP As Integer = 1 'Columna Numero documento
    Dim vCFecP As Integer = 2 'Columna fecha 
    Dim vCNPedP As Integer = 3 'Columna nº pedido
    Dim vCImpP As Integer = 4 'Columna importe    
    '================================================

    '================================================
    'Declaraciones para Grid de 'Detalle'
    '================================================    
    Dim CGridD As New SicoClasesNET2013.clsGrid()
    Dim vCRefD As Integer = 0 'Columna Referencia Detalle
    Dim vCDesD As Integer = 1 'Columna Descripción Detalle
    Dim vCUniD As Integer = 2 'Columna Unidades Detalle
    Dim vCPreD As Integer = 3 'Columna Precio Detalle
    '================================================

    Dim vDocDebitos As String = ""
    Dim vTipoDocu As String = ""
    Dim vSerie As String = ""
    Dim vNumInterno As String = ""
    Dim vNumerador As String = ""
    Dim vCodCliente As String = ""
    Dim vFecha As String = ""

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

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'seleccionar     
                    If GridDocumentos.Rows = 1 Then Exit Sub
                    If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then Exit Sub

                    If MsgBox("¿Recuperar el documento seleccionado?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    sbActualizarNumerador()

                    sbLeerDocumentos()



                Case 1 'eliminar documento
                    If GridDocumentos.Rows = 1 Then Exit Sub
                    If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then Exit Sub

                    If MsgBox("¿ELIMINAR el documento seleccionado?", MsgBoxStyle.Exclamation + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    sbEliminarDocumento()

                    sbLeerDocumentos()


                Case 2 'cerrar
                    vTraspasa = ""
                    vTraspasa1 = ""
                    vTraspasa2 = ""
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

            If fnAbrirTablas() = False Then vSalir = True

            vTraspasa = "" : vTraspasa1 = "" : vTraspasa2 = ""

            sbConfiguraTitulosGrid_Documentos()

            sbConfiguraTitulosGrid_Detalle()

            sbLeerDocumentos()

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

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridDocumentos.AfterRowColChange

        Try
            If e.NewRange.r1 < 0 Then Exit Sub
            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            If GridDocumentos(e.NewRange.r1, vCNumP) = "" Then
                sbBorrarDetalle()
                Exit Sub
            End If

            sbLeerDetalle(GridDocumentos(e.NewRange.r1, vCNumP).ToString.Substring(0, 1), GridDocumentos(e.NewRange.r1, vCNumP).ToString.Substring(2, 3), GridDocumentos(e.NewRange.r1, vCNumP).ToString.Substring(6))

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridDocumentos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridDocumentos.KeyDown

        Try

            If e.KeyCode = Keys.Enter Then
                If GridDocumentos.Rows = 1 Then Exit Sub
                If GridDocumentos(GridDocumentos.Row, vCNumP) = "" Then Exit Sub

                If MsgBox("¿Recuperar el documento seleccionado?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                sbActualizarNumerador()

                Close()
                Me.Dispose()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

#End Region

#Region "Procedimientos"

    Private Sub sbActualizarNumerador()

        Try

            vCodCliente = GridDocumentos(GridDocumentos.Row, vCCliP).ToString.Substring(0, 5) 'codigo cliente
            vTipoDocu = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 1) 'tipo documento
            vSerie = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(2, 3) 'serie            
            vNumInterno = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(6) 'numero interno
            vFecha = GridDocumentos(GridDocumentos.Row, vCFecP).ToString 'fecha

            If lsTablas(iNDocE).GetEqual("Serie='" & vSerie & "'") = True Then
                Select Case vTipoDocu
                    Case "A" : vNumerador = (lsTablas(iNDocE).Fila("UltNumA") + 1).ToString.PadLeft(6, "0")
                    Case "B" : vNumerador = (lsTablas(iNDocE).Fila("UltNumB") + 1).ToString.PadLeft(6, "0")
                    Case "C" : vNumerador = (lsTablas(iNDocE).Fila("UltNumC") + 1).ToString.PadLeft(6, "0")
                    Case "D" : vNumerador = (lsTablas(iNDocE).Fila("UltNumD") + 1).ToString.PadLeft(6, "0")
                    Case "E", "F" : vNumerador = (lsTablas(iNDocE).Fila("UltNumF") + 1).ToString.PadLeft(6, "0")
                    Case "T" : vNumerador = (lsTablas(iNDocE).Fila("UltNumT") + 1).ToString.PadLeft(6, "0")
                    Case "R" : vNumerador = (lsTablas(iNDocE).Fila("UltNumR") + 1).ToString.PadLeft(6, "0")
                End Select

                '=============================================================================================
                'Comprobar si existe documento con el nuevo numerador 
                '=============================================================================================
                Dim vTDoc As String = IIf(vTipoDocu = "E" Or vTipoDocu = "F", "F", vTipoDocu)

                If vTDoc = "F" Then
                    Do Until lsTablas(Icab).GetEqual("Factura='F' AND SerieFac='" & vSerie & "' AND NFactura=" & vNumerador) = False
                        vNumerador = vNumerador + 1
                    Loop
                Else
                    Do Until lsTablas(Icab).GetEqual("TipoDoc='" & vTDoc & "' AND Serie='" & vSerie & "' AND Numero='" & vNumerador & "'") = False
                        vNumerador = vNumerador + 1
                    Loop
                End If
                '=============================================================================================

                Select Case vTipoDocu
                    Case "A" : lsTablas(iNDocE).Fila("UltNumA") = vNumerador
                    Case "B" : lsTablas(iNDocE).Fila("UltNumB") = vNumerador
                    Case "C" : lsTablas(iNDocE).Fila("UltNumC") = vNumerador
                    Case "D" : lsTablas(iNDocE).Fila("UltNumD") = vNumerador
                    Case "E", "F" : lsTablas(iNDocE).Fila("UltNumF") = vNumerador
                    Case "T" : lsTablas(iNDocE).Fila("UltNumT") = vNumerador
                    Case "R" : lsTablas(iNDocE).Fila("UltNumR") = vNumerador
                End Select

                lsTablas(iNDocE).Update()
                If lsTablas(iNDocE).Status <> 0 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "]")
                End If
            End If

            If IsNumeric(vNumerador) = True Then
                sbActualizarNumeradorInterno()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbActualizarNumeradorInterno()

        Try

            '==============================================================================================================
            'ACTUALIZAR EL NUMERADOR INTERNO AL DOCUMENTO GRABADO
            '==============================================================================================================
            '---- CABECERA -------------
            If lsTablas(Icab).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Numero='" & vNumerador & "' WHERE TipoDoc='" & vTipoDocu & "' AND Serie='" & vSerie & "' and Numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(Icab), Name, "[Tabla=" & lsTablas(Icab).Tabla_Parseada & "][Tipo Doc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumerador & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------

            '---- DETALLE --------------
            If lsTablas(Idet).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Idet).Tabla_Parseada & " SET Numero='" & vNumerador & "' WHERE TipoDoc='" & vTipoDocu & "' AND Serie='" & vSerie & "' and Numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(Idet), Name, "[Tabla=" & lsTablas(Idet).Tabla_Parseada & "][Tipo Doc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumerador & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '---------------------------



            If vTipoDocu = "F" Or vTipoDocu = "E" Or vTipoDocu = "D" Or vTipoDocu = "R" Or vTipoDocu = "T" Then
                Dim vTDoc As String = vTipoDocu
                '---- RESUMEN FACTURACION -------------
                If vTDoc = "E" Then
                    vTDoc = "F"
                ElseIf vTDoc = "D" Then
                    vTDoc = "A"
                End If

                If lsTablas(Iresu).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Iresu).Tabla_Parseada & " SET Numero='" & vNumerador & "' WHERE TipoDoc='" & vTDoc & "' AND Serie='" & vSerie & "' and Numero='" & vNumInterno & "'") = False Then
                    sbERRORES(lsTablas(Iresu), Name, "[Tabla=" & lsTablas(Iresu).Tabla_Parseada & "][Tipo Doc=" & vTDoc & "][Serie=" & vSerie & "][Numero=" & vNumerador & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
                '--------------------------------------

                '---- Debitos -------------
                If vTipoDocu = "F" Or vTipoDocu = "E" Or vTipoDocu = "D" And vCodCliente <> "99999" Then
                    If vTipoDocu = "D" Then vDocDebitos = "A" Else vDocDebitos = vTipoDocu
                    If lsTablas(Idebitos).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Idebitos).Tabla_Parseada & " SET Numero_Ftra='" & vNumerador & "' WHERE Tipo_Doc='" & vDocDebitos & "' and Año='" & vFecha.Substring(6, 4) & "' and Serie='" & vSerie & "' and Numero_Ftra='" & vNumInterno & "'") = False Then
                        sbERRORES(lsTablas(Idebitos), Name, "[Tabla=" & lsTablas(Idebitos).Tabla_Parseada & "][Tipo Doc=" & vDocDebitos & "][Serie=" & vSerie & "][Numero=" & vNumerador & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Sub
                    End If
                    '--------------------------------------

                    If vTipoDocu = "F" Then
                        If lsTablas(Icobros).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Icobros).Tabla_Parseada & " SET Numero_Factura='" & vNumerador & "' WHERE Tipo_Ftra='" & vDocDebitos & "' and Año='" & vFecha.Substring(6, 4) & "' and Serie='" & vSerie & "' and Numero_Factura='" & vNumInterno & "'") = False Then
                            sbERRORES(lsTablas(Icobros), Name, "[Tabla=" & lsTablas(Icobros).Tabla_Parseada & "][Tipo_Ftra=" & vDocDebitos & "][Serie=" & vSerie & "][Numero=" & vNumerador & "][vNumInterno=" & vNumInterno & "]", True)
                            Exit Sub
                        End If
                        '--------------------------------------
                    End If
                End If
            End If

            '---- ESCANDALLO VENTA -------------
            If lsTablas(iEVta).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iEVta).Tabla_Parseada & " SET Numero='" & vNumerador & "' WHERE TipoDoc='" & vTipoDocu & "' AND Serie='" & vSerie & "' and Numero='" & vNumInterno & "'") = False Then
                sbERRORES(lsTablas(iEVta), Name, "[Tabla=" & lsTablas(iEVta).Tabla_Parseada & "][TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumerador & "][vNumInterno=" & vNumInterno & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If
            '--------------------------------------
            '==============================================================================================================

            MsgBox("Documento recuperado con el Nº " & vTipoDocu & "-" & vSerie & "/" & vNumerador, MsgBoxStyle.Information)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrarDetalle()

        CGridD.Borra_Grid()
        GridDetalle.Rows = 1

    End Sub

    Private Sub sbConfiguraTitulosGrid_Detalle()

        Try
            sbInicializacionGrid(CGridD)

            CGridD.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridD.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridD.Tabla = GridDetalle
            CGridD.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridD.NumLineas = 1



            ' Titulos: Cabeceras de la Grid            
            '                      0          1         2        3
            CGridD.Titulos = "Referencia|Descripción|Unidades|Precio"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridD.NumCar = "020055012009"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                         2                                          3
            CGridD.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0")

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridD.Alinear = "0011"
            CGridD.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridD.TipoCampo = "AANN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridD.NumCol = 4
            CGridD.ColInvisible = 0

            CGridD.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridDetalle.ExtendLastCol = True
            GridDetalle.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------

            GridDetalle.Rows = 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Documentos()

        Try
            sbInicializacionGrid(CGridP)

            CGridP.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridP.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridP.Tabla = GridDocumentos
            CGridP.Forma = Me

            'Dim vNLineas As Integer = Int((tbOtrosDatos.Height - (tbOtrosDatos.ItemSize.Height * 2) - GridOf.Top - GridOf.get_RowHeight(0)) / GridOf.get_RowHeight(1))
            CGridP.NumLineas = 14



            ' Titulos: Cabeceras de la Grid            
            '                     0          1        2        3       4   
            CGridP.Titulos = "Cliente|Nº Documento|Fecha|Nº Pedido|Importe"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            CGridP.NumCar = "045012010020010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1 2 3 4
            CGridP.Decimales = "0000000002"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridP.Alinear = "02201"
            CGridP.AlinearCab = "22222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridP.TipoCampo = "AAFAN"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridP.NumCol = 5
            CGridP.ColInvisible = 0

            CGridP.Config_Grid()

            '---- Poner ancho a la Grid --------------------------------
            'For i As Integer = 0 To GridTra.Cols - 1
            '    vAncho = vAncho + GridTra.get_ColWidth(i)
            'Next

            ''Controlar scroll
            'If GridTra.Rows > CGridTra.NumLineas Then
            '    vAncho = vAncho + 18
            'End If

            'GridTra.Width = vAncho
            GridDocumentos.ExtendLastCol = True
            GridDocumentos.ScrollBars = ScrollBars.Vertical
            '-----------------------------------------------------------



            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbEliminarDocumento()

        Try

            vCodCliente = GridDocumentos(GridDocumentos.Row, vCCliP).ToString.Substring(0, 5) 'codigo cliente
            vTipoDocu = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 1) 'tipo documento
            vSerie = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(2, 3) 'serie            
            vNumInterno = GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(6) 'numero interno
            vFecha = GridDocumentos(GridDocumentos.Row, vCFecP).ToString 'fecha

            '---- ELIMINAR CABECERA -------------------
            If lsTablas(Icab).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE TipoDoc='" & vTipoDocu & "' AND Serie='" & vSerie & "' AND Numero='" & vNumInterno & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icab).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumInterno & "]")
            End If
            '------------------------------------------



            '---- Eliminar líneas ---------------
            If lsTablas(Idet).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE TipoDoc='" & vTipoDocu & "' AND Serie='" & vSerie & "' AND Numero='" & vNumInterno & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idet).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumInterno & "]")
            End If
            '--------------------------------------

            '---- Eliminar líneas Escandallo ------
            If lsTablas(iEVta).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iEVta).Tabla_Parseada & " WHERE TipoDoc='" & vTipoDocu & "' AND Serie='" & vSerie & "' AND Numero='" & vNumInterno & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iEVta).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumInterno & "]")
            End If
            '--------------------------------------


            '---- eliminar resumen facturacion -------------
            If vTipoDocu = "F" Or vTipoDocu = "E" Or vTipoDocu = "D" Or vTipoDocu = "R" Or vTipoDocu = "T" Then
                If lsTablas(Iresu).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Iresu).Tabla_Parseada & " WHERE TipoDoc='" & IIf(vTipoDocu = "D", "A", vTipoDocu) & "' AND Serie='" & vSerie & "' AND Numero='" & vNumInterno & "'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Iresu).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & vTipoDocu & "][Serie=" & vSerie & "][Numero=" & vNumInterno & "]")
                End If

                ' Borro los debitos
                If vTipoDocu = "F" Or vTipoDocu = "E" Or vTipoDocu = "D" And vCodCliente <> "99999" Then
                    If vTipoDocu = "D" Then vDocDebitos = "A" Else vDocDebitos = vTipoDocu
                    If lsTablas(Idebitos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE Tipo_Doc='" & vDocDebitos & "' and Año='" & vFecha.Substring(6, 4) & "' and Serie='" & vSerie & "' and Numero_Ftra='" & vNumInterno & "'") = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idebitos).Tabla & " eliminado.", vCodOper, "[TipoDoc=" & vDocDebitos & "][Serie=" & vSerie & "][Numero=" & vNumInterno & "]")
                    End If

                    If vDocDebitos = "F" Then
                        If lsTablas(Icobros).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE Tipo_Ftra='" & vDocDebitos & "' and Año='" & vFecha.Substring(6, 4) & "' and Serie='" & vSerie & "' and Numero_Factura='" & vNumInterno & "'") = True Then
                            sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[Tipo_Ftra=" & vDocDebitos & "][Serie=" & vSerie & "][Numero=" & vNumInterno & "]")
                        End If
                    End If
                End If
            End If
            '------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDetalle(pTipoDoc As String, pSerie As String, pNumero As String)
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, Idet, Me.Name)
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iAux1).SeleccionarSQLaDataReader("select referencia,descripcion,unidades,precio FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE TipoDoc='" & pTipoDoc & "' and serie='" & pSerie & "' and Numero='" & pNumero & "' ORDER BY Linea")

        CGridD.Borra_Grid()
        GridDetalle.ScrollBars = ScrollBars.None
        GridDetalle.EndUpdate()
        GridDetalle.Rows = 100000
        GridDetalle.BeginUpdate()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1

                    GridDetalle(vLineaGrid, vCRefD) = vSQL("referencia")
                    GridDetalle(vLineaGrid, vCDesD) = vSQL("descripcion")
                    GridDetalle(vLineaGrid, vCUniD) = vSQL("unidades")
                    GridDetalle(vLineaGrid, vCPreD) = vSQL("precio")
                Loop

                vSQL.Close()
                vSQL = Nothing
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        GridDetalle.EndUpdate()
        GridDetalle.Rows = vLineaGrid + 1

    End Sub

    Private Sub sbLeerDocumentos()
        Dim vLineaGrid As Integer = 0

        fnAbreTablaAux(iAux1, Icab, Me.Name)
        lsTablas(iAux1).Lector_Cargar("Cliente, Nombre, (TipoDoc + '-' + serie + '/' + numero) as NDocumento, Fecha, Pedido, Liquido", lsTablas(iAux1).Tabla, "numero<'0'", "Fecha DESC,Serie,Numero DESC")

        CGridP.Borra_Grid()
        GridDocumentos.ScrollBars = ScrollBars.None
        GridDocumentos.EndUpdate()
        GridDocumentos.Rows = 100000
        GridDocumentos.BeginUpdate()

        Try

            Do Until lsTablas(iAux1).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                GridDocumentos(vLineaGrid, vCCliP) = lsTablas(iAux1).Lector("Cliente") & "-" & lsTablas(iAux1).Lector("nombre")
                GridDocumentos(vLineaGrid, vCNumP) = lsTablas(iAux1).Lector("NDocumento")
                GridDocumentos(vLineaGrid, vCFecP) = IIf(lsTablas(iAux1).Lector("fecha") = 0, Nothing, fnValidaFecha(lsTablas(iAux1).Lector("fecha"), SentidoFecha.F_Leer))
                GridDocumentos(vLineaGrid, vCNPedP) = lsTablas(iAux1).Lector("pedido")
                GridDocumentos(vLineaGrid, vCImpP) = lsTablas(iAux1).Lector("liquido")
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        GridDocumentos.EndUpdate()
        GridDocumentos.Rows = vLineaGrid + 1
        GridDocumentos.ScrollBars = ScrollBars.Vertical

        If GridDocumentos.Rows > 1 Then
            sbLeerDetalle(GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(0, 1), GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(2, 3), GridDocumentos(GridDocumentos.Row, vCNumP).ToString.Substring(6))
        Else
            sbBorrarDetalle()
        End If

        GridDocumentos.Focus()

    End Sub

    Private Sub sbPoneBlancos()

        Try

            CGridP.Borra_Grid()
            GridDocumentos.Rows = 1
            sbBorrarDetalle()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

End Class
