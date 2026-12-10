Public Class frmCreacionOrdenStock
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short

    Dim vGrabado As Boolean = False 'indica si se grabo algun registro (para recargar la grid al salir de esta pantalla)
    Dim vFechaEsc As Long = 0 'fecha del escandallo para actualizar 'Fabricado'
    Dim vModeloEsc As String = "" 'modelo del escandallo para actualizar 'Fabricado'

    '================================================
    'Declaraciones para Grid 'ESCANDALLO'
    '================================================    
    Dim CGridE As New SicoClasesNET2013.clsGrid()
    Dim vCStockE As Short = 0 'icono Stock        
    Dim vCCanE As Short = 1 'Cantidad escandallo  
    Dim vCRefE As Short = 2 'Referencia escandallo
    Dim vCDesE As Short = 3 'Descripcion escandallo
    Dim vCStockActualE As Short = 4 'Stock actual       
    Dim vCCtoE As Short = 5 'costo
    '================================================    

    '================================================
    'Declaraciones para Grid 'OPCIONALES'
    '================================================    
    Dim CGridO As New SicoClasesNET2013.clsGrid()
    Dim vCSelO As Short = 0 'icono check
    Dim vCStockO As Short = 1 'Stock        
    Dim vCCanO As Short = 2 'Cantidad opcionales    
    Dim vCRefO As Short = 3 'Referencia opcionales
    Dim vCDesO As Short = 4 'Descripcion opcionales
    Dim vCSelValorO As Short = 5 'valor seleccionado
    Dim vCStockActualO As Short = 6 'stock actual
    '================================================    

    '================================================
    'Declaraciones para Grid 'ADICIONALES'
    '================================================    
    Dim CGridA As New SicoClasesNET2013.clsGrid()
    Dim vCSelA As Short = 0 'icono check
    Dim vCStockA As Short = 1 'Stock estado
    Dim vCCanA As Short = 2 'Cantidad adicionales
    Dim vCRefA As Short = 3 'Referencia escandallo
    Dim vCDesA As Short = 4 'Descripcion 
    Dim vCSelValorA As Short = 5 'valor seleccionado
    Dim vCStockActualA As Short = 6 'stock actual
    Dim vCCtoA As Short = 7 'costo
    '================================================        

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()
        'abtnConsulta = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnConsulta", Me)

        ''Botones Consulta
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    AddHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        'Botones Consulta
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    RemoveHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'referencia                
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                    sbLeerReferencia()

                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'referencia
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt
                    'FILTRAR: solo mostrar 
                    '    TR = Producto terminado
                    '    IN = Producto intermedio                    
                    vFiltroBusca = "obsoleto<>'S' and (Tipo='" & strTiposProductosConstantes.cProductoTerminado & "' or Tipo='" & strTiposProductosConstantes.cProductoIntermedio & "')"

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
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        'Try
        '    vIndice = oBotonera.SelectedIndex

        '    Select Case vIndice
        '        Case 0 'grabar
        '            '=====================================================================================
        '            'COMPROBAR DATOS
        '            '=====================================================================================
        '            If aAlf(0).Text = "" Then
        '                MsgBox("Seleccionar 'Referencia a Fabricar'.", MsgBoxStyle.Information)
        '                aAlf(0).Focus()
        '                Exit Sub
        '            End If

        '            If aNum(0).Value <= 0 Then
        '                MsgBox("Introducir 'Cantidad a Fabricar'.", MsgBoxStyle.Information)
        '                aNum(0).Focus()
        '                Exit Sub
        '            End If
        '            '=====================================================================================

        '            If MsgBox("¿Crear orden de fabricación para Stock?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
        '                aAlf(0).Focus()
        '                Exit Sub
        '            End If

        '            If fnGrabarOF(strEstadosFabricacion_Codigos.Preparacion, fnValidaFecha(Now.Date, SentidoFecha.F_Grabar), Now.ToString("HH:mm"), aAlf(0).Tag, strTiposOF.Stock, "", 0, aAlf(0).Text, aNum(0).Value) = True Then
        '                vGrabado = True
        '                aAlf(0).Text = ""
        '                aAlf(0).Tag = "" 'tipo producto
        '                pnDesReferencia.Text = ""
        '                pnStock.Text = ""
        '                aNum(0).Text = ""
        '                MsgBox("Orden de fabricación para stock creada correctamente.", MsgBoxStyle.Information)
        '            End If

        '            aAlf(0).Focus()



        '        Case 1 'cerrar                    
        '            vTraspasa = ""
        '            If vGrabado = True Then
        '                vTraspasa = "S" 'para recargar la grid de ordenes
        '            End If

        '            Me.Close()
        '            Exit Sub
        '    End Select

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.ToString)
        'End Try

    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'CANCELAR
                    Close()



                Case 1 'Crear O.F.
                    '===================================================================================================
                    'comprobar stock de escandallo
                    '===================================================================================================
                    If cmbModelos.Items.Count = 0 Then
                        MsgBox("No hay Escandallo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    Dim vHayStock As Boolean = True
                    For f As Short = 1 To GridEsc.Rows - 1
                        If CGridE.Text(f, vCStockE) = "1" Then
                            vHayStock = False
                            Exit For
                        End If
                    Next

                    If vHayStock = False Then
                        MsgBox("No se puede crear la orden de fabricación." & vbCrLf & "Falta stock en alguno de los componentes del escandallo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '===================================================================================================




                    '===================================================================================================
                    'COMPROBAR SI SE SELECCIONO ALGUN OPCIONAL
                    '===================================================================================================
                    Dim vHayoPCIONAL As Boolean = False

                    If GridO.Rows - 1 = 0 Then
                        vHayoPCIONAL = True
                    Else
                        For f As Short = 1 To GridO.Rows - 1
                            If CGridO.Text(f, vCSelO) = "1" Then
                                vHayoPCIONAL = True
                                Exit For
                            End If
                        Next
                    End If

                    If vHayoPCIONAL = False Then
                        MsgBox("Seleccionar un 'Opcional'.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '===================================================================================================



                    If MsgBox("¿Crear Orden de Fabricación?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub



                    '===================================================================================================
                    'GRABAR CABECERA O.F.
                    '===================================================================================================
                    Dim vNumeroOF As String = ""

                    Try

                        vNumeroOF = fnGrabarOF(strEstadosFabricacion_Codigos.Preparacion, SDbl(Now.ToString("yyyyMMdd")), Now.ToString("HH:mm"), aAlf(0).Tag, strTiposOF.Stock, "", 0, aAlf(0).Text, aNum(0).Value, "")

                        If vNumeroOF = "" Then Exit Sub

                        sbGrabarAccionUsuario(Name, "Cabecera O.F. grabada.", vCodOper, "[NumeroOF=" & vNumeroOF & "][vTipoProducto=" & aAlf(0).Tag & "]")

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando CabeceraOF] - " & ex.ToString)
                        Exit Sub
                    End Try
                    '===================================================================================================



                    '===================================================================================================
                    'GRABAR ESCANDALLO O.F.
                    '(Escandallo de la referencia + Adicionales + opcionales)
                    '===================================================================================================
                    Try
                        For f As Short = 1 To GridEsc.Rows - 1
                            fnGrabarEscandalloOF(vNumeroOF, CGridE.Text(f, vCRefE), SDbl(GridEsc(f, vCCanE)), SDbl(GridEsc(f, vCCanE)) / aNum(0).Value, "", vModeloEsc, SDbl(GridEsc(f, vCCtoE)))
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando EscandalloOF] - " & ex.ToString)
                    End Try

                    '---- actualizar escandallo como 'Fabricado' para no permitir modificarlo ------------------
                    Try
                        If GridEsc.Rows > 1 Then
                            'sbEscandalloFabricado(vModeloEsc, vFechaEsc, aAlf(0).Text) '#borrar# - 28/12/2020 (unificado en fnUpdate_Registro)
                            fnUPDATE_Registro(iEArt, "Fabricado='True' WHERE Modelo='" & vModeloEsc & "' and Fecha=" & vFechaEsc & " and referencia='" & aAlf(0).Text & "'")
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualizar Escandallo] - [vFechaEsc=" & vFechaEsc & "][referencia=" & aAlf(0).Text & "] - " & ex.ToString)
                    End Try
                    '--------------------------------------------------------------------------------------
                    '===================================================================================================



                    '===================================================================================================
                    'GRABAR OPCIONALES                    
                    '===================================================================================================
                    Try
                        For f As Short = 1 To GridO.Rows - 1
                            If CGridO.Text(f, vCSelO) = "1" Then
                                fnGrabarEscandalloOF(vNumeroOF, CGridO.Text(f, vCRefO), SDbl(GridO(f, vCCanO)), SDbl(GridO(f, vCCanO)) / aNum(0).Value, "O", vModeloEsc, 0)
                            End If
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando Opcionales en EscandalloOF] - " & ex.ToString)
                    End Try
                    '===================================================================================================



                    '===================================================================================================
                    'GRABAR ADICIONALES
                    '===================================================================================================
                    Try
                        For f As Short = 1 To GridA.Rows - 1
                            If CGridA.Text(f, vCSelA) = "1" Then
                                fnGrabarEscandalloOF(vNumeroOF, CGridA.Text(f, vCRefA), SDbl(GridA(f, vCCanA)), SDbl(GridA(f, vCCanA)) / aNum(0).Value, "A", vModeloEsc, SDbl(GridA(f, vCCtoA)))
                            End If
                        Next
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Grabando Adicionales en EscandalloOF] - " & ex.ToString)
                    End Try
                    '===================================================================================================

                    vTraspasa = "S" 'para recargar la grid de ordenes

                    Close()



                Case 2 'continuar
                    '===========================================================================
                    'COMPROBAR DATDOS
                    '===========================================================================
                    '---- REFERENCIA ----------------------
                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir 'Referencia a Fabricar'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '--------------------------------------

                    '---- CANTIDAD ------------------------
                    If aNum(0).Value <= 0 Then
                        MsgBox("Introducir 'Cantidad a Fabricar'.", MsgBoxStyle.Exclamation)
                        aNum(0).Focus()
                        Exit Sub
                    End If
                    '--------------------------------------

                    '---- MODELO ESCANDALLO ----------------
                    If cmbModelos.Items.Count = 0 Then
                        MsgBox("No hay escandallo.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '---------------------------------------
                    '===========================================================================

                    sbLeerEscandallo() 'MOSTRAR ESCANDALLO/ADICIONALES/OPCIONALES

                    aBtn(2).Visible = False 'ocultar boton "continuar"
                    aBtn(3).Visible = True 'mostrar boton "modificar cantidad"
                    aNum(0).Enabled = False
                    LayoutEscandallo.Visible = True
                    grpInfoStock.Visible = True
                    aBtn(1).Visible = True



                Case 3 'modificar cantidad
                    aBtn(2).Visible = True 'mostrar boton "continuar"
                    aBtn(3).Visible = False 'ocultar boton "modificar cantidad"
                    aNum(0).Enabled = True
                    LayoutEscandallo.Visible = False
                    grpInfoStock.Visible = False
                    aBtn(1).Visible = False
                    aNum(0).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            sbQuitarInfo()

            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            sbConfiguraTitulosGrid_Escandallo()
            sbConfiguraTitulosGrid_Opcionales()
            sbConfiguraTitulosGrid_Adicionales()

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



#Region "Grid ESCANDALLO"

    Private Sub GridEsc_Click(sender As Object, e As EventArgs) Handles GridEsc.Click

        Try
            If GridEsc.Rows <= 1 Then Exit Sub
            If IsNothing(GridEsc.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, GridEsc.Row, vCStockE)) Then Exit Sub

            '---- Mostrar stock actual ------------------
            If GridEsc.Col = vCStockE Then
                MsgBox(GridEsc(GridEsc.Row, vCDesE) & vbCrLf & vbCrLf & "Stock actual: " & Format(SDbl(GridEsc(GridEsc.Row, vCStockActualE)), vDecimales.MascaraUnidades), MsgBoxStyle.Information)
            End If
            '--------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



#Region "Grid OPCIONALES"

    Private Sub GridO_Click(sender As Object, e As EventArgs) Handles GridO.Click

        Try
            If GridO.Rows <= 1 Then Exit Sub
            If IsNothing(GridO.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, GridO.Row, vCSelO)) Then Exit Sub

            If GridO.Col = vCSelO Then
                sbClickSeleccionar(GridO, GridO.Row)
            End If

            '---- Mostrar stock actual ------------------
            If GridO.Col = vCStockO Then
                MsgBox(GridO(GridO.Row, vCDesO) & vbCrLf & vbCrLf & "Stock actual: " & Format(SDbl(GridO(GridO.Row, vCStockActualO)), vDecimales.MascaraUnidades), MsgBoxStyle.Information)
            End If
            '--------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



#Region "Grid ADICIONALES"

    Private Sub GridA_Click(sender As Object, e As EventArgs) Handles GridA.Click

        Try

            If GridA.Rows <= 1 Then Exit Sub
            If IsNothing(GridA.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, GridA.Row, vCSelA)) Then Exit Sub

            If GridA.Col = vCSelA Then
                sbClickSeleccionar(GridA, GridA.Row)
            End If

            '---- Mostrar stock actual ------------------
            If GridA.Col = vCStockA Then
                MsgBox(GridA(GridA.Row , vCDesA)  & vbCrLf & vbCrLf &  "Stock actual: " & Format(SDbl(GridA(GridA.Row, vCStockActualA)), vDecimales.MascaraUnidades), MsgBoxStyle.Information)
            End If
            '--------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

#End Region



    '========================================================================================================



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


    Private Sub sbClickSeleccionar(pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, pFila As Short)

        Try

            Select Case pGrid.Name
                Case GridO.Name
                    '---- NO PERMITIR SELECCIONAR SI NO TIENE STOCK ---------
                    If CGridO.Text(pFila, vCStockO) = "1" Then Exit Sub
                    '--------------------------------------------------------

                    If CGridO.Text(pFila, vCSelValorO) = "1" Then
                        CGridO.Text(pFila, vCSelValorO) = "0"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelO) = imageList1.Images(0)
                    Else
                        CGridO.Text(pFila, vCSelValorO) = "1"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelO) = imageList1.Images(1)
                    End If

                    pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSelO) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter



                Case GridA.Name
                    '---- NO PERMITIR SELECCIONAR SI NO TIENE STOCK ---------
                    If CGridA.Text(pFila, vCStockA) = "1" Then Exit Sub
                    '--------------------------------------------------------

                    If CGridA.Text(pFila, vCSelValorA) = "1" Then
                        CGridA.Text(pFila, vCSelValorA) = "0"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelA) = imageList1.Images(0)
                    Else
                        CGridA.Text(pFila, vCSelValorA) = "1"
                        pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPicture, pFila, vCSelA) = imageList1.Images(1)
                    End If

                    pGrid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, pFila, vCSelA) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbPonerInfo()

        pnInfo.Dock = DockStyle.Fill
        pnInfo.BringToFront()

        Application.DoEvents()

    End Sub

    Private Sub sbQuitarInfo()

        pnInfo.Dock = DockStyle.None
        pnInfo.Left = pnInfo.Width * -1

        Application.DoEvents()

    End Sub

    Private Sub sbLeerReferencia()
        Dim vReg As DataRow
        Dim vSQL As String = "select Referencia,descripcion,Tipo,SubTipo from " & lsTablas(iArt).Tabla_Parseada & " where referencia='" & aAlf(0).Text & "'"

        Try

            vReg = lsTablas(iArt).LeerRegistro_GetRow(vSQL)

            If IsNothing(vReg) = False Then
                'comprobar el tipo
                If vReg("tipo") <> strTiposProductosConstantes.cProductoTerminado And vReg("tipo") <> strTiposProductosConstantes.cProductoIntermedio Then
                    MsgBox("El tipo de referencia seleccionada no es valida para fabricación." & vbCrLf & vbCrLf & "Tipos de referencias validos para fabricación:" & vbCrLf & "    - " & arrTiposArticulos(fnIndexTipoArticulo(strTiposProductosConstantes.cProductoTerminado)).Descripcion & vbCrLf & "    - " & arrTiposArticulos(fnIndexTipoArticulo(strTiposProductosConstantes.cProductoIntermedio)).Descripcion, MsgBoxStyle.Exclamation)
                    aAlf(0).Text = ""
                    aAlf(0).Tag = "" 'tipo producto
                    pnDesReferencia.Text = ""
                    cmbModelos.Items.Clear()
                Else
                    pnDesReferencia.Text = vReg("descripcion")
                    'pnStock.Text = fnDameStock(aAlf(0).Text)
                    'pnStock.Text = fnDameStock(aAlf(0).Text, "", False)    'D2-229
                    pnStock.Text = fnDameStock(aAlf(0).Text, vConfig.AlmacenDef, True)    'D2-229
                    If vReg("tipo") = strTiposProductosConstantes.cProductoIntermedio Then
                        'comprobar si es "CA" (conjunto aluminio) o "C" (carenado)
                        If vReg("SubTipo") = strSubTiposProductosConstantes.cConjuntoAluminio Or vReg("SubTipo") = strSubTiposProductosConstantes.cCarenado Then
                            aAlf(0).Tag = vReg("SubTipo") '(CA) / (C)
                        Else
                            aAlf(0).Tag = vReg("Tipo") 'intermedio (IN)
                        End If
                    Else
                        aAlf(0).Tag = vReg("tipo") 'producto terminado (TR)
                    End If

                    '                    sbLeerOpcionalesAdicionales() '#BORRAR# - (18/03/2020)

                    sbLeerEscandalloModelos()
                End If
            Else
                aAlf(0).Text = ""
                pnDesReferencia.Text = ""
                pnStock.Text = ""
                cmbModelos.Items.Clear()
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Escandallo()

        Try

            sbInicializacionGrid(CGridE)

            CGridE.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridE.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridE.Tabla = GridEsc
            CGridE.Forma = Me
            CGridE.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                      0         1         2       3         4        5
            'CGridE.Titulos = "Referencia|Descripción|Cantidad|Stock|StockActual"
            CGridE.Titulos = "Stock|Cantidad|Referencia|Descripción|StockActual|Costo"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridE.NumCar = "003008015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0                    1                                2 3
            CGridE.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridE.Alinear = "2100"
            CGridE.AlinearCab = "2200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridE.TipoCampo = "ANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridE.NumCol = 6
            CGridE.ColInvisible = 2

            CGridE.Config_Grid()

            GridEsc.ExtendLastCol = True
            GridEsc.ScrollBars = ScrollBars.Both

            CGridE.ListaDeImagenes(vCStockE, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Opcionales()

        Try

            sbInicializacionGrid(CGridO)

            CGridO.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridO.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridO.Tabla = GridO
            CGridO.Forma = Me
            CGridO.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                      0         1         2       3    4     5          6
            'CGridO.Titulos = "Referencia|Descripción|Cantidad|Stock| |SelecValor|StockActual"
            '                 0   1      2         3           4          5          6
            CGridO.Titulos = " |Stock|Cantidad|Referencia|Descripción|SelecValor|StockActual"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            'CGridO.NumCar = "020040006001001"
            CGridO.NumCar = "003001006015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                    2                                3 4
            CGridO.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridO.Alinear = "22100"
            CGridO.AlinearCab = "22200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridO.TipoCampo = "AANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridO.NumCol = 7
            CGridO.ColInvisible = 2

            CGridO.Config_Grid()

            GridO.ExtendLastCol = True
            GridO.ScrollBars = ScrollBars.Both

            CGridO.ListaDeImagenes(vCSelO, imageList1)
            CGridO.ListaDeImagenes(vCStockO, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Adicionales()

        Try

            sbInicializacionGrid(CGridA)

            CGridA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridA.Tabla = GridA
            CGridA.Forma = Me
            CGridA.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                 0   1      2          3          4          5          6         7
            CGridA.Titulos = " |Stock|Cantidad|Referencia|Descripción|SelecValor|StockActual|Costo"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3  4
            'CGridA.NumCar = "020040006001001"
            CGridA.NumCar = "003001006015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0 1                    2                                3 4            
            CGridA.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 01234
            CGridA.Alinear = "22100"
            CGridA.AlinearCab = "22200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   01234
            CGridA.TipoCampo = "AANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridA.NumCol = 8
            CGridA.ColInvisible = 3

            CGridA.Config_Grid()

            GridA.ExtendLastCol = True
            GridA.ScrollBars = ScrollBars.Both

            CGridA.ListaDeImagenes(vCSelA, imageList1)
            CGridA.ListaDeImagenes(vCStockA, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLeerEscandallo()
        Dim vLineaGrid As Short = 0
        Dim vSQLDes As String = ""
        Dim vSQLActAlmacen As String = ""
        Dim vSQLFechaEsc As String = "" 'fecha del escandallo
        Dim vSQL As String = ""
        'Dim vReg As DataRow

        sbPonerInfo()

        '======================================================================================================================
        'LEER ESCANDALLO
        '======================================================================================================================
        CGridE.Borra_Grid()
        GridEsc.Rows = 1000000
        GridEsc.BeginUpdate()

        vFechaEsc = 0 'fecha del escandallo para actualizar 'Fabricado'
        vModeloEsc = "" 'modelo del escandallo para actualizar 'Fabricado'
        vLineaGrid = 0

        Try

            vSQL = fnSQLEscandalloReferencia(cmbModelos.Text, aAlf(0).Text)

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridEsc(vLineaGrid, vCRefE) = lsTablas(iCOF).Lector("RefEscandallo")
                    GridEsc(vLineaGrid, vCDesE) = lsTablas(iCOF).Lector("Descripcion")
                    GridEsc(vLineaGrid, vCCanE) = lsTablas(iCOF).Lector("Cantidad") * aNum(0).Value
                    GridEsc(vLineaGrid, vCStockActualE) = "0"
                    GridEsc(vLineaGrid, vCCtoE) = lsTablas(iCOF).Lector("costo")
                    CGridE.Text(vLineaGrid, vCStockE) = "0" 'icono stock

                    '---- comprobar si el articulo tiene control de stock ---------------------------------------
                    If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                        Dim vStockReservadoFab As Double = fnReservadoFabricacion(lsTablas(iCOF).Lector("RefEscandallo")) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E) 'D3-154
                        GridEsc(vLineaGrid, vCStockActualE) = fnDameStock(lsTablas(iCOF).Lector("RefEscandallo"), "", False)
                        If SDbl(GridEsc(vLineaGrid, vCStockActualE)) - SDbl(GridEsc(vLineaGrid, vCCanE)) - vStockReservadoFab < 0 Then
                            CGridE.Text(vLineaGrid, vCStockE) = "1"
                        Else
                            CGridE.Text(vLineaGrid, vCStockE) = "0"
                        End If
                    End If
                    '--------------------------------------------------------------------------------------------

                    vFechaEsc = lsTablas(iCOF).Lector("fecha")
                    vModeloEsc = lsTablas(iCOF).Lector("Modelo")
                Loop
            End If

            GridEsc.EndUpdate()
            GridEsc.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iCOF).Lector_Cerrar()
        '======================================================================================================================


        sbLeerOpcionalesAdicionales()

        sbQuitarInfo()

    End Sub

    Private Sub sbLeerOpcionalesAdicionales()
        Dim vLineaGrid As Short = 0

        sbPonerInfo()

        '======================================================================================================================
        'LEER OPCIONALES
        '======================================================================================================================
        CGridO.Borra_Grid()
        GridO.Rows = 1000000
        GridO.BeginUpdate()

        vLineaGrid = 0

        Try
            '---- #borrar# - 13/01/2020 ---------------------------------
            'vSQLDes = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=o.RefOpcional),'<< NO EXISTE >>') as Descripcion"
            'vSQLActAlmacen = "isnull((select ActualizaAlmacen FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=o.RefOpcional),'N') as ActAlmacen"
            'vSQL = "SELECT *, " & vSQLDes & ", " & vSQLActAlmacen & " FROM " & lsTablas(iPOp).Tabla_Parseada & " o WHERE Referencia='" & aAlf(0).Text & "'"
            '---- #borrar# - 13/01/2020 ---------------------------------

            vSQL = fnSQLOpcionalesReferencia(aAlf(0).Text)

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridO(vLineaGrid, vCRefO) = lsTablas(iCOF).Lector("RefOpcional")
                    GridO(vLineaGrid, vCDesO) = lsTablas(iCOF).Lector("Descripcion")
                    GridO(vLineaGrid, vCCanO) = lsTablas(iCOF).Lector("Cantidad") * aNum(0).Value
                    GridO(vLineaGrid, vCStockActualO) = "0" 'stock actual
                    CGridO.Text(vLineaGrid, vCStockO) = "0" 'icono stock
                    GridO(vLineaGrid, vCSelValorO) = "0" 'valor check
                    CGridO.Text(vLineaGrid, vCSelO) = "0" 'icono check

                    '---- comprobar si el articulo tiene control de stock --------------------------------------------
                    If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                        Dim vStockReservadoFab As Double = fnReservadoFabricacion(lsTablas(iCOF).Lector("RefOpcional")) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E) 'D3-154
                        GridO(vLineaGrid, vCStockActualO) = fnDameStock(lsTablas(iCOF).Lector("RefOpcional"), "", False)
                        If SDbl(GridO(vLineaGrid, vCStockActualO)) - SDbl(GridO(vLineaGrid, vCCanO)) - vStockReservadoFab < 0 Then
                            CGridO.Text(vLineaGrid, vCStockO) = "1"
                        Else
                            CGridO.Text(vLineaGrid, vCStockO) = "0"
                        End If
                    End If
                    '-------------------------------------------------------------------------------------------------
                Loop
            End If

            GridO.EndUpdate()
            GridO.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iCOF).Lector_Cerrar()
        '======================================================================================================================



        '======================================================================================================================
        'LEER ADICIONALES
        '======================================================================================================================
        CGridA.Borra_Grid()
        GridA.Rows = 1000000
        GridA.BeginUpdate()

        vLineaGrid = 0

        Try
            '---- #borrar# - 13/01/2020 ------------------------------------------------
            'vSQLDes = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=a.RefAdicional),'<< NO EXISTE >>') as Descripcion"
            'vSQLActAlmacen = "isnull((select ActualizaAlmacen FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=o.RefAdicional),'N') as ActAlmacen"
            'vSQL = "SELECT *, " & vSQLDes & ", " & vSQLActAlmacen & " FROM " & lsTablas(iPAd).Tabla_Parseada & " a WHERE Referencia='" & aAlf(0).Text & "'"
            '---- #borrar# - 13/01/2020 ------------------------------------------------

            vSQL = fnSQLAdicionalesReferencia(aAlf(0).Text)

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GridA(vLineaGrid, vCRefA) = lsTablas(iCOF).Lector("RefAdicional")
                    GridA(vLineaGrid, vCDesA) = lsTablas(iCOF).Lector("Descripcion")
                    GridA(vLineaGrid, vCCanA) = lsTablas(iCOF).Lector("Cantidad") * aNum(0).Value
                    GridA(vLineaGrid, vCCtoA) = lsTablas(iCOF).Lector("Costo")
                    GridA(vLineaGrid, vCStockActualA) = "0" 'stock actual
                    CGridA.Text(vLineaGrid, vCStockA) = "0" 'icono stock
                    GridA(vLineaGrid, vCSelValorA) = "0" 'valor check
                    CGridA.Text(vLineaGrid, vCSelA) = "0" 'icono check

                    '---- comprobar si el articulo tiene control de stock --------------------------------------------
                    If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                        Dim vStockReservadoFab As Double = fnReservadoFabricacion(lsTablas(iCOF).Lector("RefAdicional")) 'stock reservado para fabricacion (Ordenes fabricacion pendientes estados: P, L, E) 'D3-154
                        GridA(vLineaGrid, vCStockActualA) = fnDameStock(lsTablas(iCOF).Lector("RefAdicional"), "", False)
                        If SDbl(GridA(vLineaGrid, vCStockActualA)) - SDbl(GridA(vLineaGrid, vCCanA)) - vStockReservadoFab < 0 Then
                            CGridA.Text(vLineaGrid, vCStockA) = "1"
                        Else
                            CGridA.Text(vLineaGrid, vCStockA) = "0"
                        End If
                    End If
                    '-------------------------------------------------------------------------------------------------
                Loop
            End If

            GridA.EndUpdate()
            GridA.Rows = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iCOF).Lector_Cerrar()
        '======================================================================================================================

        sbQuitarInfo()

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 16, 4)

    End Sub

    Private Sub sbLeerEscandalloModelos()
        Dim vSQL As String = ""

        '========================================================================
        'CARGAR LOS DIFERENTES MODELOS DE ESCANDALLOS
        '========================================================================
        cmbModelos.Items.Clear()

        fnAbreTablaAux(iAux1, iEArt, Me.Name)

        Try

            vSQL = fnSQLModelosEscandallo(aAlf(0).Text)
            lsTablas(iAux1).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    cmbModelos.Items.Add(lsTablas(iAux1).Lector("modelo"))
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()
        fnCierraTablaAux(lsTablas(iAux1))
        '========================================================================



        '========================================================================
        'LEER EL ESCANDALLO DE FECHA MAS RECIENTE
        '========================================================================
        If cmbModelos.Items.Count > 0 Then
            cmbModelos.SelectedIndex = 0
        End If
        '========================================================================

    End Sub

#End Region

End Class