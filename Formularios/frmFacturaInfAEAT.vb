Imports System.IO
Imports System.Security.Cryptography.X509Certificates

Imports System.Xml
Imports C1.Win.C1FlexGrid

Public Class frmFacturainfAeat

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos
    Dim lsTablasLocalSiconta() As SicoBBDD.BBDD.SQLServerBloqueos

    Structure strPeriodoLiquidacion
        Dim Año As String
        Dim Mes As String
    End Structure

    Dim vValorSit As New ComboBox

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim vPosi As Integer
    '================================================

    '================================================
    'Declaraciones para Grid 
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid() 'VENTAS
    Dim CGrid1 As New SicoClasesNET2013.clsGrid() 'COMPRAS
    Dim CGrid2 As New SicoClasesNET2013.clsGrid() 'BIENES DE INVERSION
    Dim CGrid3 As New SicoClasesNET2013.clsGrid() 'VENTAS EXTRANJERO
    Dim CGrid4 As New SicoClasesNET2013.clsGrid() 'COMPRAS INTRACOMUNITARIAS

    '================================================================
    'INDICES DE COLUMNAS COMUNES PARA TODAS LAS GRID        
    Dim colFab As Short = 0          ' Fab
    Dim colFra As Short = 1          ' Nº Factura
    Dim ColFecha As Short = 2        ' Fecha 
    Dim ColCli As Short = 3          ' Cliente
    Dim ColRectif As Short = 4       ' F.Rectificativa
    Dim colXML As Short = 5          ' Generado XMl
    Dim colEnvi As Short = 6         ' Enviada
    Dim colAcep As Short = 7         ' Aceptada
    Dim colSel As Short = 8          ' Seleccionada
    Dim colNifCli As Short = 9       ' NIf
    Dim colPais As Short = 10        ' Pais
    Dim colTipoId As Short = 11
    Dim colBase1 As Short = 12      ' Base Imponibe 1
    Dim colBase2 As Short = 13       ' Base Imponibe 2
    Dim colBase3 As Short = 14       ' Base Imponibe 3
    Dim colIva1 As Short = 15        ' % Iva 1
    Dim colIva2 As Short = 16        ' % Iva 2
    Dim colIva3 As Short = 17        ' % Iva 3
    Dim colImpIva1 As Short = 18     ' Importe Iva 1
    Dim colImpIva2 As Short = 19     ' Importe Iva 2
    Dim colImpIva3 As Short = 20     ' Importe Iva 3
    Dim colRec1 As Short = 21        ' % Recargo 1
    Dim colRec2 As Short = 22        ' % Recargo 2
    Dim colRec3 As Short = 23        ' % Recargo 3
    Dim colImpRec1 As Short = 24     ' Importe Recargo 1
    Dim colImpRec2 As Short = 25     ' Importe Recargo 2
    Dim colImpRec3 As Short = 26     ' Importe Recargo 3
    Dim colSup As Short = 27         ' Suplidos
    Dim colReten As Short = 28       ' % Retenciones
    Dim colImpReten As Short = 29    ' IMporte Retenciones
    Dim ColFechaFtra As Short = 30   ' Fecha Factura
    Dim colCtaInmueble As Short = 31 ' Cta. Inmueble
    Dim ColNasiento As Short = 32    ' Nº Asiento
    Dim ColSujetoPasivo As Short = 33 ' Sujeto Pasivo
    Dim ColFechaRec As Short = 34    ' Fecha ftra. Rectificativa
    Dim ColBaseRecti As Short = 35   ' Base Ftra. Rectificativa
    Dim ColCuotaRecti As Short = 36 ' Cuota Ftra. Rectificativa
    Dim ColRecaRecti As Short = 37   ' Recargo ftra. Rectificativa
    Dim colTotal As Short = 38       ' Total
    Dim colPorrata As Short = 39     ' Porrata B.Inversión
    Dim colFechaBinversion As Short = 40 ' Fecha Inicio B.Inversion
    Dim ColNomCtaBienes As Short = 41 ' Nombre Cta Bienes Inversión
    Dim colInmueble As Short = 42
    Dim colCodErr As Short = 43
    Dim colDesErr As Short = 44
    Dim colTipoCuenta As Short = 45 'Tipo de cuenta (I = Intracomunitaria / E = Extracomunitaria)
    Dim colAñoTablaMovi As Short = 46 'Año de la tabla de Movimientos (Siconta)
    Dim colUsarIvaPais As Short = 47 'Marca para saber si la fra es intracomunitaria y usa el iva del pais de destino ' Eduardo
    '================================================

    Dim VctaBienes As String
    Dim CodigoIva(,) As Double
    Dim iProcesados As Integer, iCorrectos As Integer, iErroneos As Integer
    Dim sNombreDirectorio As String = ""

    Dim dCuotaDeducible As Double

    ' Variable para la grabacion y lectura de fichero XML
    Dim vFicheroXML As FileStream
    Dim XMLWriter As XmlTextWriter


    Dim sVersion As String
    Dim sWsdl_Emitidas As String
    Dim sWsdl_Recibidas As String
    Dim sWsdl_Otras_Intra As String
    Dim sWsdl_Bienes As String
    Dim sCertificado As String
    Dim sDescripcionFras As String
    Dim sAlmacen As StoreName


    Enum eTipoFactura
        e_BienesInversion = 0
        e_Recibidas = 1
        e_Emitidas = 2
    End Enum

    Dim sCadenaFacturas As String
    Dim sSubdirectorio As String = ""
    Dim bFraAceptada As Boolean

    Dim bGridConfigurada As Boolean = False

    Dim vTablaSiconta As String = ""

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()




    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

    End Sub

#End Region

#Region "Fec"

    Private Sub Me__aFec_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnGotFocus
        vIndice = aFec.Index(sender)

        Try

            Select Case vIndice
                Case 0 'fecha

                    sbPoneBlancos()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub


#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'SALIR                                
                    Close()
                    Exit Select



                Case 1 ' Configuracion
                    AbreForm(frmConfigIss, True)
                    frmConfigIss = Nothing

                    If fnLeer_Configuracion() = False Then
                        MsgBox("Primero tiene que configurar los datos de envío SII.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    aFec(0).Focus()



                Case 2 ' Marcar todos
                    '---- VENTAS ----------------------
                    If Tab.SelectedIndex = 0 Then
                        sbMarcarDesmarcarTodos(True, Grid, CGrid)
                        'For i = 1 To Grid.Rows - 1
                        '    If CGrid.Text(i, colXML) = "4" And (CGrid.Text(i, colEnvi) <> "1" Or CGrid.Text(i, colAcep) <> "1") Then
                        '        CGrid.Text(i, colSel) = "1"
                        '        sbContadorSeleccionados(True)
                        '    End If
                        'Next i
                    End If
                    '----------------------------------

                    '---- VENTAS EXTRANJERO ----------------------
                    If Tab.SelectedIndex = 1 Then
                        sbMarcarDesmarcarTodos(True, Grid3, CGrid3)
                        'For i = 1 To Grid3.Rows - 1
                        '    If CGrid3.Text(i, colXML) = "4" And (CGrid3.Text(i, colEnvi) <> "1" Or CGrid3.Text(i, colAcep) <> "1") Then
                        '        CGrid3.Text(i, colSel) = "1"
                        '        sbContadorSeleccionados(True)
                        '    End If
                        'Next i
                    End If
                    '--------------------------------------------

                    '---- COMPRAS ---------------------
                    If Tab.SelectedIndex = 2 Then
                        sbMarcarDesmarcarTodos(True, Grid1, CGrid1)
                        'For i = 1 To Grid1.Rows - 1
                        '    If CGrid1.Text(i, colXML) = "4" And (CGrid1.Text(i, colEnvi) <> "1" Or CGrid1.Text(i, colAcep) <> "1") Then
                        '        CGrid1.Text(i, colSel) = "1"
                        '        sbContadorSeleccionados(True)
                        '    End If
                        'Next i
                    End If
                    '----------------------------------

                    '---- COMPRAS INTRACOMUNITARIAS ---------------------
                    If Tab.SelectedIndex = 3 Then
                        sbMarcarDesmarcarTodos(True, Grid4, CGrid4)
                        'For i = 1 To Grid4.Rows - 1
                        '    If CGrid4.Text(i, colXML) = "4" And (CGrid4.Text(i, colEnvi) <> "1" Or CGrid4.Text(i, colAcep) <> "1") Then
                        '        CGrid4.Text(i, colSel) = "1"
                        '        sbContadorSeleccionados(True)
                        '    End If
                        'Next i
                    End If
                    '----------------------------------

                    '---- BIENES DE INVERSION ------------
                    If Tab.SelectedIndex = 4 Then
                        sbMarcarDesmarcarTodos(True, Grid2, CGrid2)
                        'For i = 1 To Grid2.Rows - 1
                        '    If CGrid2.Text(i, colXML) = "4" And (CGrid2.Text(i, colEnvi) <> "1" Or CGrid2.Text(i, colAcep) <> "1") Then
                        '        CGrid2.Text(i, colSel) = "1"
                        '        sbContadorSeleccionados(True)
                        '    End If
                        'Next i
                    End If
                    '-------------------------------------



                Case 3 ' Desmarcar Todos
                    '---- VENTAS ----------------------
                    If Tab.SelectedIndex = 0 Then
                        sbMarcarDesmarcarTodos(False, Grid, CGrid)
                        'For i = 1 To Grid.Rows - 1
                        '    If CGrid.Text(i, colSel) = "1" Then
                        '        CGrid.Text(i, colSel) = "0"
                        '        sbContadorSeleccionados(False)
                        '    End If
                        'Next i
                    End If
                    '------------------------------------------------

                    '---- VENTAS EXTRANJERO ----------------------
                    If Tab.SelectedIndex = 1 Then
                        sbMarcarDesmarcarTodos(False, Grid3, CGrid3)
                        'For i = 1 To Grid3.Rows - 1
                        '    If CGrid3.Text(i, colSel) = "1" Then
                        '        CGrid3.Text(i, colSel) = "0"
                        '        sbContadorSeleccionados(False)
                        '    End If
                        'Next i
                    End If
                    '------------------------------------------------

                    '---- COMPRAS ----------------------
                    If Tab.SelectedIndex = 2 Then
                        sbMarcarDesmarcarTodos(False, Grid1, CGrid1)
                        'For i = 1 To Grid1.Rows - 1
                        '    If CGrid1.Text(i, colSel) = "1" Then
                        '        CGrid1.Text(i, colSel) = "0"
                        '        sbContadorSeleccionados(False)
                        '    End If
                        'Next i
                    End If
                    '------------------------------------------------

                    '---- COMPRAS INTRACOMUNITARIAS ----------------------
                    If Tab.SelectedIndex = 3 Then
                        sbMarcarDesmarcarTodos(False, Grid4, CGrid4)
                        'For i = 1 To Grid4.Rows - 1
                        '    If CGrid4.Text(i, colSel) = "1" Then
                        '        CGrid4.Text(i, colSel) = "0"
                        '        sbContadorSeleccionados(False)
                        '    End If
                        'Next i
                    End If
                    '------------------------------------------------

                    '---- BIENES DE INVERSION ----------------------
                    If Tab.SelectedIndex = 4 Then
                        sbMarcarDesmarcarTodos(False, Grid2, CGrid2)
                        'For i = 1 To Grid2.Rows - 1
                        '    If CGrid2.Text(i, colSel) = "1" Then
                        '        CGrid2.Text(i, colSel) = "0"
                        '        sbContadorSeleccionados(False)
                        '    End If
                        'Next i
                    End If
                    '------------------------------------------------



                Case 4 'otra consulta
                    aFec(0).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones Btn"
    Private Sub frmFacturaE_aBtn_SICOBoton_OnClick(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        Dim Proceso As New System.Diagnostics.Process

        vIndice = aBtn.Index(sender)

        Select Case vIndice
            Case 0 'Ejecutar                
                sbCargarDatos()



            Case 1 ' Generar Facturas XML

                Cursor = Cursors.WaitCursor

                Try

                    Select Case Tab.SelectedIndex
                        Case 0 'VENTAS
                            sbGenerar_Facturas_Ventas(Grid, CGrid)
                            sbMarcarDesmarcarTodos(False, Grid, CGrid)

                        Case 1 'VENTAS EXTRANJERO                        
                            sbGenerar_Facturas_Ventas(Grid3, CGrid3)
                            sbMarcarDesmarcarTodos(False, Grid3, CGrid3)

                        Case 2 'COMPRAS
                            sbGenerar_Facturas_Compras(Grid1, CGrid1)
                            sbMarcarDesmarcarTodos(False, Grid1, CGrid1)

                        Case 3 'COMPRAS INTRACOMUNITARIAS                        
                            sbGenerar_Facturas_Compras(Grid4, CGrid4)
                            sbMarcarDesmarcarTodos(False, Grid4, CGrid4)

                        Case 4 'BIENES INVERSION
                            sbGenerar_Facturas_BienesInversion()
                            sbMarcarDesmarcarTodos(False, Grid2, CGrid2)
                    End Select

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, ex.ToString)
                End Try

                Cursor = Cursors.Default

                pnEnv_03.Text = "0"



            Case 2 ' Enviar Facturas
                Cursor = Cursors.WaitCursor

                Try
                    Select Case Tab.SelectedIndex
                        Case 0 : sbEnviar_Facturas(sSubdirectorio, CGrid, Grid, sWsdl_Emitidas) 'VENTAS
                        Case 1 : sbEnviar_Facturas(sSubdirectorio, CGrid3, Grid3, sWsdl_Emitidas)'VENTAS EXTRANJERO
                        Case 2 : sbEnviar_Facturas(sSubdirectorio, CGrid1, Grid1, sWsdl_Recibidas)'COMPRAS
                        Case 3 : sbEnviar_Facturas(sSubdirectorio, CGrid4, Grid4, sWsdl_Recibidas)'COMPRAS INTRACOMUNITARIAS
                        Case 4 : sbEnviar_Facturas(sSubdirectorio, CGrid2, Grid2, sWsdl_Bienes) 'BIENES DE INVERSION
                    End Select
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, ex.ToString)
                End Try

                Cursor = Cursors.Default

                pnEnv_03.Text = "0"



            Case 3 ' Marcar como Enviadas Fras Seleccionadas

                Cursor = Cursors.WaitCursor

                Try
                    Select Case Tab.SelectedIndex
                        Case 0 : sbMarcar_ComoCorrectos(CGrid, Grid)'VENTAS
                        Case 1 : sbMarcar_ComoCorrectos(CGrid3, Grid3)'VENTAS EXTRANJERO
                        Case 2 : sbMarcar_ComoCorrectos(CGrid1, Grid1)'COMPRAS
                        Case 3 : sbMarcar_ComoCorrectos(CGrid4, Grid4)'COMPRAS INTRACOMUNITARIAS
                        Case 4 : sbMarcar_ComoCorrectos(CGrid2, Grid2) 'BIENES DE INVERSION
                    End Select
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, ex.ToString)
                End Try

                Cursor = Cursors.Default

                pnEnv_03.Text = "0"



            Case 4 ' Envios Erroneos
                'Leer_Facturas True
                Select Case Tab.SelectedIndex
                    Case 0
                        sbLeer_Facturas_Ventas(True, False) 'VENTAS
                        sbBuscar_Facturas_Generadas(sSubdirectorio, False)
                        sbMira_Xml_Generados(CGrid, Grid)

                    Case 1
                        sbLeer_Facturas_Ventas(True, True) 'VENTAS EXTRANJERO
                        sbBuscar_Facturas_Generadas(sSubdirectorio, True)
                        sbMira_Xml_Generados(CGrid3, Grid3)

                    Case 2
                        sbLeer_Facturas_Compras(True, False) 'COMPRAS
                        sbBuscar_Facturas_Generadas(sSubdirectorio, False)
                        sbMira_Xml_Generados(CGrid1, Grid1)

                    Case 3
                        sbLeer_Facturas_Compras(True, True) 'compras INTRACOMUNITARIAS
                        sbBuscar_Facturas_Generadas(sSubdirectorio, True)
                        sbMira_Xml_Generados(CGrid4, Grid4)

                    Case 4
                        sbLeer_Facturas_Bienes(True) 'BIENES DE INVERSION
                        sbBuscar_Facturas_Generadas(sSubdirectorio, False)
                        sbMira_Xml_Generados(CGrid2, Grid2)
                End Select

                pnEnv_03.Text = "0"

        End Select

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            'sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            sbCerrarTablasSiconta(Me)

            lsAperturasSiconta.Clear() ' Se eliminan todos. Porque cada vez que se entra se hace el ponelocation. UY al salir da error

            CGrid = Nothing
            CGrid1 = Nothing
            CGrid2 = Nothing

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            'sbConfigurar_ArraysCtrl()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Me.Top = (Me.Parent.ClientSize.Height - Me.Height) / 2
            '-----------------------------------------------------------            


            sSubdirectorio = "EMITIDAS"

            txtFra.Left = -100000
            txtRespuesta.Left = -100000
            PanelPantalla.Left = -100000
            pnWeb.Left = -100000
            Foco.Left = -100000

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        sbConfiguraTitulosGrid()
        Application.DoEvents()

        If vExisteSiconta = False Then
            MsgBox("No tiene SicontaPYME instalado.", MsgBoxStyle.Exclamation)
            Me.Close()
            Exit Sub
        End If


        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        'sbConfiguraTitulosGrid()



        'IcodEmpreSiconta = "0001"
        If vCodEmpreSiconta.Trim <> "" Then
            IcodEmpreSiconta = vCodEmpreSiconta
        Else
            IcodEmpreSiconta = vCodEmpre
        End If

        sbPoneLocationTablasSiconta(IcodEmpreSiconta)



        If fnAbrirTablas() = False Then vSalir = True



        Cursor = Cursors.Default

        If fnLeer_Configuracion() = False Then
            MsgBox("Primero tiene que configurar los datos de envío SII.", MsgBoxStyle.Information)
            Exit Sub
        End If

        'If sCertificado.Trim = "" Then
        '    MsgBox("Falta indicar Certificado a Usar. Vaya a Configuración y seleccione uno", MsgBoxStyle.Information)
        '    Exit Sub
        'End If


        aFec(0).Focus()

    End Sub

#End Region

#Region "Grid"
    Private Sub Grid_AfterRowColChange(sender As Object, e As RangeEventArgs) Handles Grid.AfterRowColChange

        If Not bGridConfigurada Then Exit Sub
        If Grid.Rows <= 1 Then Exit Sub

        'txtCodErr.Text = CGrid.Text(e.NewRange.r1, colCodErr)
        'txtDesErr.Text = CGrid.Text(e.NewRange.r1, colDesErr)

        'Application.DoEvents()

        'sbListar_FicherosRespuesta(e.NewRange.r1, CGrid)

        If e.OldRange.r1 = e.NewRange.r1 Then Exit Sub

        sbMostrarRespuesta(e.NewRange.r1, CGrid)

    End Sub

    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click

        Select Case Grid.Col
            Case colSel
                If CGrid.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "1"
                    sbContadorSeleccionados(True)
                ElseIf CGrid.Text(Grid.Row, Grid.Col).ToString = "1" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "0"
                    sbContadorSeleccionados(False)
                End If
        End Select

    End Sub

    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick

        Select Case Grid.Col
            Case ColRectif
                'SI ESTA ENVIADA CORRECTAMENTE --> NO VELVER A DEJAR ENTRAR '#EATE#
                If fnLeft(CGrid.Text(Grid.Row, colFab), 1) = "A" Then
                    vFacturasReciticativas.Tipo_Ftra = CGrid.Text(Grid.Row, colFab)
                    vFacturasReciticativas.Num_Ftra = CGrid.Text(Grid.Row, colFra)
                    vFacturasReciticativas.Fecha_Ftra = CGrid.Text(Grid.Row, ColFecha)
                    vPosi = InStr(CGrid.Text(Grid.Row, ColCli), "-")
                    If vPosi <> 0 Then
                        vFacturasReciticativas.Cliente_Ftra = fnLeft(CGrid.Text(Grid.Row, ColCli), vPosi - 1)
                        vFacturasReciticativas.Nombre_Cliente = Mid(CGrid.Text(Grid.Row, ColCli), vPosi + 1)
                        AbreForm(frmFtraReciticativas, True)
                        frmFtraReciticativas = Nothing
                    End If
                    Grid.set_TextMatrix(Grid.Row, Grid.Col, vClavePasa)
                    vClavePasa = ""
                End If

            Case colXML
                sbVer_Xml(sNombreDirectorio & "\" & "EMITIDAS" & "\" & CGrid.Text(Grid.Row, colFab) & "-" & fnReemplazar(CGrid.Text(Grid.Row, colFra)) & ".XML")
        End Select

    End Sub

    Private Sub Grid1_AfterRowColChange(sender As Object, e As RangeEventArgs) Handles Grid1.AfterRowColChange

        If Not bGridConfigurada Then Exit Sub
        If Grid1.Rows <= 1 Then Exit Sub

        'txtCodErr.Text = CGrid1.Text(e.NewRange.r1, colCodErr)
        'txtDesErr.Text = CGrid1.Text(e.NewRange.r1, colDesErr)

        'Application.DoEvents()

        'sbListar_FicherosRespuesta(e.NewRange.r1, CGrid1)

        If e.OldRange.r1 = e.NewRange.r1 Then Exit Sub

        sbMostrarRespuesta(e.NewRange.r1, CGrid1)

    End Sub

    Private Sub Grid1_Click(sender As Object, e As EventArgs) Handles Grid1.Click

        Select Case Grid1.Col
            Case colSel
                If CGrid1.Text(Grid1.Row, Grid1.Col).ToString = "0" Then
                    CGrid1.Text(Grid1.Row, Grid1.Col) = "1"
                ElseIf CGrid1.Text(Grid1.Row, Grid1.Col).ToString = "1" Then
                    CGrid1.Text(Grid1.Row, Grid1.Col) = "0"
                End If
        End Select

    End Sub

    Private Sub Grid1_DoubleClick(sender As Object, e As EventArgs) Handles Grid1.DoubleClick

        Dim vTabla

        Select Case Grid1.Col

            Case ColRectif
                'SI ESTA ENVIADA CORRECTAMENTE --> NO VELVER A DEJAR ENTRAR '#EATE#
                If fnLeft(CGrid1.Text(Grid1.Row, colFab), 1) = "A" Then
                    vFacturasReciticativas.Tipo_Ftra = CGrid1.Text(Grid1.Row, colFab)
                    vFacturasReciticativas.Num_Ftra = CGrid1.Text(Grid1.Row, colFra)
                    vFacturasReciticativas.Fecha_Ftra = CGrid1.Text(Grid1.Row, ColFecha)
                    vPosi = InStr(CGrid.Text(Grid1.Row, ColCli), "-")
                    If vPosi <> 0 Then
                        vFacturasReciticativas.Cliente_Ftra = fnLeft(CGrid1.Text(Grid1.Row, ColCli), vPosi - 1)
                        vFacturasReciticativas.Nombre_Cliente = Mid(CGrid1.Text(Grid1.Row, ColCli), vPosi + 1)
                        AbreForm(frmFtraReciticativas, True)
                        frmFtraReciticativas = Nothing
                    End If
                    Grid1.set_TextMatrix(Grid1.Row, Grid1.Col, vClavePasa)
                    vClavePasa = ""
                End If

            Case colXML
                vTabla = CGrid1.Text(Grid1.Row, ColCli).ToString.Split("-")
                sbVer_Xml(sNombreDirectorio & "\RECIBIDAS\" & CGrid1.Text(Grid1.Row, colFab) & "-" & fnReemplazar(CGrid1.Text(Grid1.Row, colFra)) & "-" & vTabla(0) & ".XML")
        End Select

    End Sub

    Private Sub Grid2_AfterRowColChange(sender As Object, e As RangeEventArgs) Handles Grid2.AfterRowColChange

        If Not bGridConfigurada Then Exit Sub
        If Grid2.Rows <= 1 Then Exit Sub

        ''txtCodErr.Text = CGrid2.Text(e.NewRange.r1, colCodErr)
        ''txtDesErr.Text = CGrid2.Text(e.NewRange.r1, colDesErr)

        ''Application.DoEvents()

        ''sbListar_FicherosRespuesta(e.NewRange.r1, CGrid2)

        If e.OldRange.r1 = e.NewRange.r1 Then Exit Sub

        sbMostrarRespuesta(e.NewRange.r1, CGrid2)

        Grid2.Focus()

    End Sub

    Private Sub Grid2_Click(sender As Object, e As EventArgs) Handles Grid2.Click

        Select Case Grid2.Col
            Case colSel
                If CGrid2.Text(Grid2.Row, Grid2.Col).ToString = "0" Then
                    CGrid2.Text(Grid2.Row, Grid2.Col) = "1"
                    sbContadorSeleccionados(True)
                ElseIf CGrid2.Text(Grid2.Row, Grid2.Col).ToString = "1" Then
                    CGrid2.Text(Grid2.Row, Grid2.Col) = "0"
                    sbContadorSeleccionados(False)
                End If
        End Select

    End Sub

    Private Sub Grid2_DoubleClick(sender As Object, e As EventArgs) Handles Grid2.DoubleClick

        Dim vTabla

        Select Case Grid2.Col
            Case ColRectif
                'SI ESTA ENVIADA CORRECTAMENTE --> NO VELVER A DEJAR ENTRAR '#EATE#
                If fnLeft(CGrid2.Text(Grid2.Row, colFab), 1) = "A" Then
                    vFacturasReciticativas.Tipo_Ftra = CGrid2.Text(Grid2.Row, colFab)
                    vFacturasReciticativas.Num_Ftra = CGrid2.Text(Grid2.Row, colFra)
                    vFacturasReciticativas.Fecha_Ftra = CGrid2.Text(Grid2.Row, ColFecha)
                    vPosi = InStr(CGrid.Text(Grid2.Row, ColCli), "-")
                    If vPosi <> 0 Then
                        vFacturasReciticativas.Cliente_Ftra = fnLeft(CGrid2.Text(Grid2.Row, ColCli), vPosi - 1)
                        vFacturasReciticativas.Nombre_Cliente = Mid(CGrid2.Text(Grid2.Row, ColCli), vPosi + 1)
                        AbreForm(frmFtraReciticativas, True)
                        frmFtraReciticativas = Nothing
                    End If
                    Grid2.set_TextMatrix(Grid2.Row, Grid2.Col, vClavePasa)
                    vClavePasa = ""
                End If

            Case colXML
                vTabla = CGrid2.Text(Grid2.Row, ColCli).ToString.Split("-")
                sbVer_Xml(sNombreDirectorio & "\BIENESINVERSION\" & CGrid2.Text(Grid2.Row, colFab) & "-" & fnReemplazar(CGrid2.Text(Grid2.Row, colFra)) & "-" & vTabla(0) & ".XML")
        End Select

    End Sub

    Private Sub Grid3_AfterRowColChange(sender As Object, e As RangeEventArgs) Handles Grid3.AfterRowColChange

        If Not bGridConfigurada Then Exit Sub
        If Grid3.Rows <= 1 Then Exit Sub

        'txtCodErr.Text = CGrid.Text(e.NewRange.r1, colCodErr)
        'txtDesErr.Text = CGrid.Text(e.NewRange.r1, colDesErr)

        'Application.DoEvents()

        'sbListar_FicherosRespuesta(e.NewRange.r1, CGrid)

        If e.OldRange.r1 = e.NewRange.r1 Then Exit Sub

        sbMostrarRespuesta(e.NewRange.r1, CGrid3)

        Grid3.Focus()

    End Sub

    Private Sub Grid3_Click(sender As Object, e As EventArgs) Handles Grid3.Click

        Select Case Grid3.Col
            Case colSel
                If CGrid3.Text(Grid3.Row, Grid3.Col).ToString = "0" Then
                    CGrid3.Text(Grid3.Row, Grid3.Col) = "1"
                    sbContadorSeleccionados(True)
                ElseIf CGrid3.Text(Grid3.Row, Grid3.Col).ToString = "1" Then
                    CGrid3.Text(Grid3.Row, Grid3.Col) = "0"
                    sbContadorSeleccionados(False)
                End If
        End Select

    End Sub

    Private Sub Grid3_DoubleClick(sender As Object, e As EventArgs) Handles Grid3.DoubleClick

        Select Case Grid3.Col
            Case ColRectif
                'SI ESTA ENVIADA CORRECTAMENTE --> NO VELVER A DEJAR ENTRAR '#EATE#
                If fnLeft(CGrid3.Text(Grid3.Row, colFab), 1) = "A" Then
                    vFacturasReciticativas.Tipo_Ftra = CGrid3.Text(Grid3.Row, colFab)
                    vFacturasReciticativas.Num_Ftra = CGrid3.Text(Grid3.Row, colFra)
                    vFacturasReciticativas.Fecha_Ftra = CGrid3.Text(Grid3.Row, ColFecha)
                    vPosi = InStr(CGrid3.Text(Grid3.Row, ColCli), "-")
                    If vPosi <> 0 Then
                        vFacturasReciticativas.Cliente_Ftra = fnLeft(CGrid3.Text(Grid3.Row, ColCli), vPosi - 1)
                        vFacturasReciticativas.Nombre_Cliente = Mid(CGrid3.Text(Grid3.Row, ColCli), vPosi + 1)
                        AbreForm(frmFtraReciticativas, True)
                        frmFtraReciticativas = Nothing
                    End If
                    Grid3.set_TextMatrix(Grid3.Row, Grid.Col, vClavePasa)
                    vClavePasa = ""
                End If

            Case colXML
                sbVer_Xml(sNombreDirectorio & "\" & "EMITIDAS" & "\" & CGrid3.Text(Grid3.Row, colFab) & "-" & fnReemplazar(CGrid3.Text(Grid3.Row, colFra)) & ".XML")
        End Select

    End Sub

    Private Sub Grid4_AfterRowColChange(sender As Object, e As RangeEventArgs) Handles Grid4.AfterRowColChange

        If Not bGridConfigurada Then Exit Sub
        If Grid4.Rows <= 1 Then Exit Sub

        'txtCodErr.Text = CGrid.Text(e.NewRange.r1, colCodErr)
        'txtDesErr.Text = CGrid.Text(e.NewRange.r1, colDesErr)

        'Application.DoEvents()

        'sbListar_FicherosRespuesta(e.NewRange.r1, CGrid)

        If e.OldRange.r1 = e.NewRange.r1 Then Exit Sub

        sbMostrarRespuesta(e.NewRange.r1, CGrid4)

        Grid4.Focus()

    End Sub

    Private Sub Grid4_Click(sender As Object, e As EventArgs) Handles Grid4.Click

        Select Case Grid4.Col
            Case colSel
                If CGrid4.Text(Grid4.Row, Grid4.Col).ToString = "0" Then
                    CGrid4.Text(Grid4.Row, Grid4.Col) = "1"
                    sbContadorSeleccionados(True)
                ElseIf CGrid4.Text(Grid4.Row, Grid4.Col).ToString = "1" Then
                    CGrid4.Text(Grid4.Row, Grid4.Col) = "0"
                    sbContadorSeleccionados(False)
                End If
        End Select

    End Sub

    Private Sub Grid4_DoubleClick(sender As Object, e As EventArgs) Handles Grid4.DoubleClick

        Select Case Grid4.Col
            Case ColRectif
                'SI ESTA ENVIADA CORRECTAMENTE --> NO VELVER A DEJAR ENTRAR '#EATE#
                If fnLeft(CGrid4.Text(Grid4.Row, colFab), 1) = "A" Then
                    vFacturasReciticativas.Tipo_Ftra = CGrid4.Text(Grid4.Row, colFab)
                    vFacturasReciticativas.Num_Ftra = CGrid4.Text(Grid4.Row, colFra)
                    vFacturasReciticativas.Fecha_Ftra = CGrid4.Text(Grid4.Row, ColFecha)
                    vPosi = InStr(CGrid4.Text(Grid4.Row, ColCli), "-")
                    If vPosi <> 0 Then
                        vFacturasReciticativas.Cliente_Ftra = fnLeft(CGrid4.Text(Grid4.Row, ColCli), vPosi - 1)
                        vFacturasReciticativas.Nombre_Cliente = Mid(CGrid4.Text(Grid4.Row, ColCli), vPosi + 1)
                        AbreForm(frmFtraReciticativas, True)
                        frmFtraReciticativas = Nothing
                    End If
                    Grid4.set_TextMatrix(Grid4.Row, Grid.Col, vClavePasa)
                    vClavePasa = ""
                End If

            Case colXML
                sbVer_Xml(sNombreDirectorio & "\" & "EMITIDAS" & "\" & CGrid4.Text(Grid4.Row, colFab) & "-" & fnReemplazar(CGrid4.Text(Grid4.Row, colFra)) & ".XML")
        End Select

    End Sub

#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As EventArgs) Handles Tab.Click

        Select Case Tab.SelectedIndex
            Case 0 'VENTAS
                sbMarcarDesmarcarTodos(False, Grid, CGrid)
                pnEnv_03.Text = "0"
                lstFichRespuesta.Items.Clear()
                If Grid.Rows <= 1 Then Exit Sub
                sSubdirectorio = "EMITIDAS"
                txtCodErr.Text = CGrid.Text(Grid.Row, colCodErr)
                txtDesErr.Text = CGrid.Text(Grid.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid.Row, CGrid)

                Grid.Focus()



            Case 1 'VENTAS EXTRANJERO                
                sbMarcarDesmarcarTodos(False, Grid3, CGrid3)
                pnEnv_03.Text = "0"
                lstFichRespuesta.Items.Clear()
                If Grid3.Rows <= 1 Then Exit Sub
                sSubdirectorio = "EMITIDAS"
                txtCodErr.Text = CGrid3.Text(Grid3.Row, colCodErr)
                txtDesErr.Text = CGrid3.Text(Grid3.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid3.Row, CGrid3)

                Grid3.Focus()



            Case 2 'COMPRAS
                sbMarcarDesmarcarTodos(False, Grid1, CGrid1)
                pnEnv_03.Text = "0"
                lstFichRespuesta.Items.Clear()
                If Grid1.Rows <= 1 Then Exit Sub
                sSubdirectorio = "RECIBIDAS"
                txtCodErr.Text = CGrid1.Text(Grid1.Row, colCodErr)
                txtDesErr.Text = CGrid1.Text(Grid1.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid1.Row, CGrid1)

                Grid1.Focus()



            Case 3 'COMPRAS INTRACOMUNITARIAS
                sbMarcarDesmarcarTodos(False, Grid4, CGrid4)
                pnEnv_03.Text = "0"
                lstFichRespuesta.Items.Clear()
                If Grid4.Rows <= 1 Then Exit Sub
                sSubdirectorio = "RECIBIDAS"
                txtCodErr.Text = CGrid4.Text(Grid4.Row, colCodErr)
                txtDesErr.Text = CGrid4.Text(Grid4.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid4.Row, CGrid4)

                Grid4.Focus()



            Case 4 'BIENES DE INVERSION
                sbMarcarDesmarcarTodos(False, Grid2, CGrid2)
                pnEnv_03.Text = "0"
                lstFichRespuesta.Items.Clear()
                If Grid2.Rows <= 1 Then Exit Sub
                sSubdirectorio = "BIENESINVERSION"
                txtCodErr.Text = CGrid2.Text(Grid2.Row, colCodErr)
                txtDesErr.Text = CGrid2.Text(Grid2.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid2.Row, CGrid2)

                Grid2.Focus()
        End Select

    End Sub

#End Region


#Region "PanelWeb"
    Private Sub pnWeb_Boton_OnClick(sender As Object, e As EventArgs) Handles pnWeb.Boton_OnClick
        pnWeb.Left = -1000000
        pnWeb.Enabled = False
    End Sub

#End Region


#Region "Lista Respuestas"

    Private Sub lstFichRespuesta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstFichRespuesta.SelectedIndexChanged

        Dim sFichero As String
        Dim sDirFichero As String

        Dim clsGrid As SicoClasesNET2013.clsGrid = Nothing
        Dim pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic = Nothing

        Dim TextoXmlR As System.IO.StreamReader

        Try
            Select Case sSubdirectorio
                Case "EMITIDAS"
                    If Tab.SelectedIndex = 0 Then 'VENTAS
                        clsGrid = CGrid
                        pGrid = Grid
                    Else 'VENTAS EXTRANJERO
                        clsGrid = CGrid3
                        pGrid = Grid3
                    End If

                Case "RECIBIDAS"
                    If Tab.SelectedIndex = 2 Then 'COMPRAS
                        clsGrid = CGrid1
                        pGrid = Grid1
                    Else 'COMPRAS INTRACOMUNITARIAS
                        clsGrid = CGrid4
                        pGrid = Grid4
                    End If

                Case "BIENESINVERSION"
                    clsGrid = CGrid2
                    pGrid = Grid2
            End Select

            clsGrid.Text(pGrid.Row, colCodErr) = ""
            clsGrid.Text(pGrid.Row, colDesErr) = ""

            Dim txtFichero As String
            Dim tFichero() As String
            txtFichero = Replace(Trim(lstFichRespuesta.Text), "    ", "|")
            tFichero = Split(txtFichero, "|")

            If tFichero.Length < 3 Then Exit Sub

            sDirFichero = Trim(tFichero(0))
            sFichero = Trim(tFichero(0)) & "-"
            sFichero = sFichero & tFichero(1).ToString.Substring(6)
            sFichero = sFichero & tFichero(1).ToString.Substring(3, 2)
            sFichero = sFichero & tFichero(1).ToString.Substring(0, 2)
            sFichero = sFichero & tFichero(2).ToString.Substring(0, 2)
            sFichero = sFichero & tFichero(2).ToString.Substring(3, 2)
            sFichero = sFichero & tFichero(2).ToString.Substring(6)
            sFichero = sFichero & ".XML"

            If sSubdirectorio <> "EMITIDAS" Then
                'sDirFichero = Left(sDirFichero, 3) & Left(clsGrid.Text(Grid.Row, ColCli), 8) & "-" & Mid(sDirFichero, 4)
                'sFichero = Left(sFichero, 3) & Left(clsGrid.Text(Grid.Row, ColCli), 8) & "-" & Mid(sFichero, 4)
            End If

            sFichero = sNombreDirectorio & "\" & sSubdirectorio & "\RespuestasAEAT\" & sDirFichero & "\" & sFichero

            TextoXmlR = New System.IO.StreamReader(sFichero)
            txtRespuesta.Text = TextoXmlR.ReadToEnd
            TextoXmlR.Close()

            sbComprobar_Envio_Fra(pGrid.Row, clsGrid, True)

            txtCodErr.Text = clsGrid.Text(pGrid.Row, colCodErr)
            txtDesErr.Text = clsGrid.Text(pGrid.Row, colDesErr)

            Application.DoEvents()

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.Message, "[clsGrid.TotalLineasGrid=" & clsGrid.TotalLineasGrid & "][pGrid.Rows=" & pGrid.Rows & "][pGrid.Name=" & pGrid.Name & "][lstFichRespuesta.Items.Count=" & lstFichRespuesta.Items.Count & "] - " & ex.ToString)
        End Try

    End Sub

    Private Sub lstFichRespuesta_DoubleClick(sender As Object, e As EventArgs) Handles lstFichRespuesta.DoubleClick

        Dim sFichero As String
        Dim sDirFichero As String

        Dim txtFichero As String
        Dim tFichero() As String

        Try

            txtFichero = Replace(Trim(lstFichRespuesta.Text), "    ", "|")
            tFichero = Split(txtFichero, "|")

            If tFichero.Length < 3 Then Exit Sub

            sDirFichero = Trim(tFichero(0))
            sFichero = Trim(tFichero(0)) & "-"
            sFichero = sFichero & tFichero(1).ToString.Substring(6)
            sFichero = sFichero & tFichero(1).ToString.Substring(3, 2)
            sFichero = sFichero & tFichero(1).ToString.Substring(0, 2)
            sFichero = sFichero & tFichero(2).ToString.Substring(0, 2)
            sFichero = sFichero & tFichero(2).ToString.Substring(3, 2)
            sFichero = sFichero & tFichero(2).ToString.Substring(6)
            sFichero = sFichero & ".XML"

            If sSubdirectorio <> "EMITIDAS" Then
                'sDirFichero = Left(sDirFichero, 3) & Left(clsGrid.Text(Grid.Row, ColCli), 8) & "-" & Mid(sDirFichero, 4)
                'sFichero = Left(sFichero, 3) & Left(clsGrid.Text(Grid.Row, ColCli), 8) & "-" & Mid(sFichero, 4)
            End If

            sFichero = sNombreDirectorio & "\" & sSubdirectorio & "\RespuestasAEAT\" & sDirFichero & "\" & sFichero

            sbVer_Xml(sFichero)
            Application.DoEvents()



        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try
    End Sub


#End Region


#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            'If fnAbreTablaAuxSiconta(iAuxIvaSiconta, iIVASiconta, Me.Name) = False Then Exit Function
            'If fnAbreTablaAuxSiconta(iAuxMovSiconta, iMoviSiconta, Me.Name) = False Then Exit Function
            'If fnAbreTablaAuxSiconta(iAuxSubSiconta, iSubCuenta, Me.Name) = False Then Exit Function
            'If fnAbreTablaAux(iAuxAeat, iFacAeat, Me.Name) = False Then Exit Function

            ReDim lsTablasLocalSiconta(lsTablasSiconta.Count)

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnReemplazar(Texto) As String
        Dim Tabla(0 To 1, 0 To 22)
        Tabla(0, 0) = "á" : Tabla(1, 0) = "a"
        Tabla(0, 1) = "Á" : Tabla(1, 1) = "A"
        Tabla(0, 2) = "é" : Tabla(1, 2) = "e"
        Tabla(0, 3) = "É" : Tabla(1, 3) = "E"
        Tabla(0, 4) = "í" : Tabla(1, 4) = "i"
        Tabla(0, 5) = "Í" : Tabla(1, 5) = "I"
        Tabla(0, 6) = "ó" : Tabla(1, 6) = "o"
        Tabla(0, 7) = "Ó" : Tabla(1, 7) = "O"
        Tabla(0, 8) = "ú" : Tabla(1, 8) = "u"
        Tabla(0, 9) = "Ú" : Tabla(1, 9) = "U"
        Tabla(0, 10) = "ñ" : Tabla(1, 10) = "ñ"
        Tabla(0, 11) = "Ñ" : Tabla(1, 11) = "Ñ"
        Tabla(0, 12) = "º" : Tabla(1, 12) = ""
        Tabla(0, 13) = "ª" : Tabla(1, 13) = ""
        Tabla(0, 14) = "\" : Tabla(1, 14) = "-"
        Tabla(0, 15) = "/" : Tabla(1, 15) = "-"
        Tabla(0, 16) = ":" : Tabla(1, 16) = "-"
        Tabla(0, 17) = "*" : Tabla(1, 17) = "-"
        Tabla(0, 18) = "?" : Tabla(1, 18) = "-"
        Tabla(0, 19) = "<" : Tabla(1, 19) = "-"
        Tabla(0, 20) = ">" : Tabla(1, 20) = "-"
        Tabla(0, 21) = "\" : Tabla(1, 21) = "-"
        Tabla(0, 22) = "." : Tabla(1, 22) = " "


        For i = 0 To 22
            Texto = Replace(Texto, Tabla(0, i), Tabla(1, i))
        Next i
        Return UCase(Texto)
    End Function

    Private Function fnLeer_Configuracion() As Boolean

        Dim vSQL As String = ""
        Dim vRegConf As DataRow

        Try

            fnLeer_Configuracion = False

            vSQL = "SELECT * FROM " & lsTablas(iCertiII).Tabla_Parseada & " WHERE Codigo='1'"

            vRegConf = lsTablas(iCertiII).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegConf) Then
                sVersion = vRegConf("Version")
                sWsdl_Emitidas = vRegConf("Wsdl_Emitidas")
                sWsdl_Recibidas = vRegConf("Wsdl_Recibidas")
                sWsdl_Otras_Intra = vRegConf("Wsdl_Rec_Intracomunitarias")
                sWsdl_Bienes = vRegConf("Wsdl_Inversión")
                sCertificado = vRegConf("Certificado")

                If SDbl(vRegConf("Almacen")) = 0 Then Exit Function
                sAlmacen = SDbl(vRegConf("Almacen"))

                fnLeer_Configuracion = True

                Me.Text = "Suministro Inmediato Informacion AEAT"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Function


#End Region

#Region "Procedimientos"

    Private Sub sbBuscar_Facturas_Generadas(ByVal sSubDir As String, pExtranjero As Boolean)

        Try
            sCadenaFacturas = "|"

            Dim clsGrid As SicoClasesNET2013.clsGrid
            Dim dGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
            Dim sRuta As String = sNombreDirectorio & "\" & sSubDir

            Select Case sSubDir
                Case "EMITIDAS"
                    If pExtranjero = True Then
                        clsGrid = CGrid3
                        dGrid = Grid3
                    Else
                        clsGrid = CGrid
                        dGrid = Grid
                    End If

                Case "RECIBIDAS"
                    If pExtranjero = True Then
                        clsGrid = CGrid4
                        dGrid = Grid4
                    Else
                        clsGrid = CGrid1
                        dGrid = Grid1
                    End If

                Case "BIENESINVERSION"
                    clsGrid = CGrid2
                    dGrid = Grid2
            End Select

            If Not System.IO.Directory.Exists(sRuta) Then
                System.IO.Directory.CreateDirectory(sRuta)
            End If

            For Each vArchivo In My.Computer.FileSystem.GetFiles(sRuta)
                sCadenaFacturas = sCadenaFacturas & vArchivo.Substring(sRuta.Length + 1, vArchivo.Length - sRuta.Length - 5) & "|"
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
    End Sub


    Private Sub sbConfiguraTitulosGrid()

        Try
            bGridConfigurada = False

            '---- Ventas -------------------------------------------------------------
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ForeColorColFija = Color.White
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------

            '---- VENTAS EXTRANJERO -------------------------------------------------
            CGrid3.Tabla = Grid3
            CGrid3.Forma = Me
            CGrid3.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid3.MostrarCeroEnColumnas = ""
            CGrid3.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid3.ForeColorColFija = Color.White
            CGrid3.ColorLineaImpar = Color.White
            CGrid3.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------

            '---- Compras ------------------------------------------------------------
            CGrid1.Tabla = Grid1
            CGrid1.Forma = Me
            CGrid1.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid1.MostrarCeroEnColumnas = ""
            CGrid1.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid1.ForeColorColFija = Color.White
            CGrid1.ColorLineaImpar = Color.White
            CGrid1.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------

            '---- Compras INTRACOMUNITARIAS --------------------------------------------
            CGrid4.Tabla = Grid4
            CGrid4.Forma = Me
            CGrid4.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid4.MostrarCeroEnColumnas = ""
            CGrid4.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid4.ForeColorColFija = Color.White
            CGrid4.ColorLineaImpar = Color.White
            CGrid4.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------

            '---- Bienes de Inversión ------------------------------------------------
            CGrid2.Tabla = Grid2
            CGrid2.Forma = Me
            CGrid2.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid2.MostrarCeroEnColumnas = ""
            CGrid2.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid2.ForeColorColFija = Color.White
            CGrid2.ColorLineaImpar = Color.White
            CGrid2.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------


            'sbInicializacionGrid(CGrid)


            Grid.Top = 0

            Dim vNLineas As Integer = Int(pnGrid.Height / Grid.get_RowHeight(0)) - 1
            CGrid.NumLineas = vNLineas
            CGrid1.NumLineas = vNLineas
            CGrid2.NumLineas = vNLineas
            CGrid3.NumLineas = vNLineas
            CGrid4.NumLineas = vNLineas

            ' Titulos: Cabeceras de la Grid            
            '                 0       1       2       3          4        5      6       7    8       9      10      11     12    13     14   15   16   17    18      19      20     21   22   23    24      25      26      27      28      29       30       31       32          33         34        35         36        37      38      39        40             41          42        43       44         45        46
            CGrid.Titulos = "Fab|Nº Factura|Fecha|Cliente|F.Rectificada| XML |Enviado|Estado|Sel|NifCliente|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|Fec.Fact|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr|TipoCuenta|AñoTablaMovi|UsarIvaPais"
            CGrid1.Titulos = "Fab|Nº Factura|Fecha|Proveedor|F.Rectificada| XML |Enviado|Estado|Sel|NifProv|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|Fec.Fact|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr|TipoCuenta|AñoTablaMovi|UsarIvaPais"
            CGrid2.Titulos = "Fab|Nº Factura|Fecha|Proveedor|F.Rectificada| XML |Enviado|Estado|Sel|NifProv|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|Fec.Fact|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr|TipoCuenta|AñoTablaMovi|UsarIvaPais"
            CGrid3.Titulos = "Fab|Nº Factura|Fecha|Cliente|F.Rectificada| XML |Enviado|Estado|Sel|NifProv|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|Fec.Fact|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr|TipoCuenta|AñoTablaMovi|UsarIvaPais"
            CGrid4.Titulos = "Fab|Nº Factura|Fecha|Proveedor|F.Rectificada| XML |Enviado|Estado|Sel|NifProv|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|Fec.Fact|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr|TipoCuenta|AñoTablaMovi|UsarIvaPais"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7  8  
            CGrid.NumCar = "002020010068010001001001001"
            CGrid1.NumCar = "002020010068010001001001001"
            CGrid2.NumCar = "002020010068010001001001001"
            CGrid3.NumCar = "002020010068010001001001001"
            CGrid4.NumCar = "002020010068010001001001001"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "000000000000000000"
            CGrid1.Decimales = "000000000000000000"
            CGrid2.Decimales = "000000000000000000"
            CGrid3.Decimales = "000000000000000000"
            CGrid4.Decimales = "000000000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGrid.Alinear = "202002222"
            CGrid.AlinearCab = "222222222"

            CGrid1.Alinear = "202002222"
            CGrid1.AlinearCab = "222222222"

            CGrid2.Alinear = "202002222"
            CGrid2.AlinearCab = "222222222"

            CGrid3.Alinear = "202002222"
            CGrid3.AlinearCab = "222222222"

            CGrid4.Alinear = "202002222"
            CGrid4.AlinearCab = "222222222"


            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  012345
            CGrid.TipoCampo = "AAFAAAAAA"
            CGrid1.TipoCampo = "AAFAAAAAA"
            CGrid2.TipoCampo = "AAFAAAAAA"
            CGrid3.TipoCampo = "AAFAAAAAA"
            CGrid4.TipoCampo = "AAFAAAAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 48 '47
            CGrid.ColInvisible = 39 '38

            CGrid1.NumCol = 48 '47
            CGrid1.ColInvisible = 39 '38

            CGrid2.NumCol = 48 '47
            CGrid2.ColInvisible = 39 '38

            CGrid3.NumCol = 48 '47
            CGrid3.ColInvisible = 39 '38

            CGrid4.NumCol = 48 '47
            CGrid4.ColInvisible = 39 '38

            CGrid.Config_Grid()
            CGrid1.Config_Grid()
            CGrid2.Config_Grid()
            CGrid3.Config_Grid()
            CGrid4.Config_Grid()

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True
            Grid1.ExtendLastCol = True
            Grid2.ExtendLastCol = True
            Grid3.ExtendLastCol = True
            Grid4.ExtendLastCol = True

            'Dim vAncho As Integer = 0
            'For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
            '    vAncho = vAncho + Grid.ColumnCollection(i).Width
            'Next
            'Grid.Width = vAncho + 18 '+18 = ancho scroll
            'Grid1.Width = vAncho + 18 '+18 = ancho scroll
            'Grid2.Width = vAncho + 18 '+18 = ancho scroll

            '------------------------------------------------------------



            '---- VENTAS -----------------------------------
            Grid.ScrollBars = ScrollBars.Vertical
            Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExMoveRows Or C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExSort
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colXML, Grid.Rows - 1, colXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colEnvi, Grid.Rows - 1, colEnvi) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colAcep, Grid.Rows - 1, colAcep) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colSel, Grid.Rows - 1, colSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

            CGrid.ListaDeImagenes(colXML, ImageList1)
            CGrid.ListaDeImagenes(colEnvi, ImageList1)
            CGrid.ListaDeImagenes(colAcep, ImageList1)
            CGrid.ListaDeImagenes(colSel, ImageList1)

            Grid.Rows = 1
            Grid.set_TextMatrix(0, colEnvi, "Enviado")
            Grid.set_TextMatrix(0, colAcep, "Estado")
            Grid.set_TextMatrix(0, colSel, "Sel")
            '------------------------------------------------

            '---- VENTAS EXTRANJERO -----------------------------------
            Grid3.ScrollBars = ScrollBars.Vertical
            Grid3.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExMoveRows Or C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExSort
            Grid3.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colXML, Grid3.Rows - 1, colXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid3.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colEnvi, Grid3.Rows - 1, colEnvi) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid3.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colAcep, Grid3.Rows - 1, colAcep) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid3.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colSel, Grid3.Rows - 1, colSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

            CGrid3.ListaDeImagenes(colXML, ImageList1)
            CGrid3.ListaDeImagenes(colEnvi, ImageList1)
            CGrid3.ListaDeImagenes(colAcep, ImageList1)
            CGrid3.ListaDeImagenes(colSel, ImageList1)

            Grid3.Rows = 1
            Grid3.set_TextMatrix(0, colEnvi, "Enviado")
            Grid3.set_TextMatrix(0, colAcep, "Estado")
            Grid3.set_TextMatrix(0, colSel, "Sel")
            '------------------------------------------------

            '----COMPRAS ------------------------------------------
            Grid1.ScrollBars = ScrollBars.Vertical
            Grid1.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExMoveRows Or C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExSort
            Grid1.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colXML, Grid1.Rows - 1, colXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid1.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colEnvi, Grid1.Rows - 1, colEnvi) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid1.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colAcep, Grid1.Rows - 1, colAcep) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid1.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colSel, Grid1.Rows - 1, colSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

            CGrid1.ListaDeImagenes(colXML, ImageList1)
            CGrid1.ListaDeImagenes(colEnvi, ImageList1)
            CGrid1.ListaDeImagenes(colAcep, ImageList1)
            CGrid1.ListaDeImagenes(colSel, ImageList1)

            Grid1.Rows = 1
            Grid1.set_TextMatrix(0, colEnvi, "Enviado")
            Grid1.set_TextMatrix(0, colAcep, "Estado")
            Grid1.set_TextMatrix(0, colSel, "Sel")
            '------------------------------------------------

            '----COMPRAS INTRACOMUNITARIAS -----------------------
            Grid4.ScrollBars = ScrollBars.Vertical
            Grid4.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExMoveRows Or C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExSort
            Grid4.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colXML, Grid4.Rows - 1, colXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid4.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colEnvi, Grid4.Rows - 1, colEnvi) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid4.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colAcep, Grid4.Rows - 1, colAcep) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid4.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colSel, Grid4.Rows - 1, colSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

            CGrid4.ListaDeImagenes(colXML, ImageList1)
            CGrid4.ListaDeImagenes(colEnvi, ImageList1)
            CGrid4.ListaDeImagenes(colAcep, ImageList1)
            CGrid4.ListaDeImagenes(colSel, ImageList1)

            Grid4.Rows = 1
            Grid4.set_TextMatrix(0, colEnvi, "Enviado")
            Grid4.set_TextMatrix(0, colAcep, "Estado")
            Grid4.set_TextMatrix(0, colSel, "Sel")
            '------------------------------------------------

            '---- BIENES DE INVERSION -----------------------
            Grid2.ScrollBars = ScrollBars.Vertical
            Grid2.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExMoveRows Or C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExSort
            Grid2.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colXML, Grid2.Rows - 1, colXML) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid2.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colEnvi, Grid2.Rows - 1, colEnvi) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid2.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colAcep, Grid2.Rows - 1, colAcep) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            Grid2.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, colSel, Grid2.Rows - 1, colSel) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter

            CGrid2.ListaDeImagenes(colXML, ImageList1)
            CGrid2.ListaDeImagenes(colEnvi, ImageList1)
            CGrid2.ListaDeImagenes(colAcep, ImageList1)
            CGrid2.ListaDeImagenes(colSel, ImageList1)

            Grid2.Rows = 1
            Grid2.set_TextMatrix(0, colEnvi, "Enviado")
            Grid2.set_TextMatrix(0, colAcep, "Estado")
            Grid2.set_TextMatrix(0, colSel, "Sel")
            '------------------------------------------------


            bGridConfigurada = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbComprobar_Envio_Fra(ByVal iLinea As Integer, ByVal clsGrid As SicoClasesNET2013.clsGrid, Optional bSoloLectura As Boolean = False)

        Dim iPosi As Integer, iPosi1 As Integer
        Dim sCodigo As String, sDescripcion As String

        Try

            ' Miro a ver si existe el codigo <env:Fault>
            ' Si es asi el envio fue erroneo
            sCodigo = "" : sDescripcion = ""

            sbGrabarAccionUsuario(Name, "Comprobando envio", vCodOper, "[txtRespuesta.Text=" & txtRespuesta.Text & "]")

            If InStr(txtRespuesta.Text, "<env:Fault>") <> 0 Then
                If Not bSoloLectura Then
                    clsGrid.Text(iLinea, colEnvi) = "3"
                End If

                iPosi = InStr(txtRespuesta.Text, "<faultcode>") + Len("<faultcode>")
                iPosi1 = InStr(txtRespuesta.Text, "</faultcode>")

                sCodigo = Mid(txtRespuesta.Text, iPosi, iPosi1 - iPosi)

                iPosi = InStr(txtRespuesta.Text, "<faultstring>") + Len("<faultstring>")
                iPosi1 = InStr(txtRespuesta.Text, "</faultstring>")

                sDescripcion = Mid(txtRespuesta.Text, iPosi, iPosi1 - iPosi)

                clsGrid.Text(iLinea, colCodErr) = sCodigo
                clsGrid.Text(iLinea, colDesErr) = sDescripcion

                If Not bSoloLectura Then
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, False) ' Envio Incorrecto
                    sbGrabar_Estado_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, False) ' Estado Incorrecto
                End If

                Exit Sub
            End If

            ' Miro a ver si no hay fallo pero el envio es incorrecto
            If InStr(txtRespuesta.Text, "<siiR:EstadoEnvio>Incorrecto</siiR:EstadoEnvio>") <> 0 Then
                If Not bSoloLectura Then
                    clsGrid.Text(iLinea, colEnvi) = "3"
                End If

                If InStr(txtRespuesta.Text, "<siiR:EstadoRegistro>Incorrecto</siiR:EstadoRegistro>") <> 0 Then
                    If Not bSoloLectura Then
                        clsGrid.Text(iLinea, colAcep) = "3"
                    End If

                    iPosi = InStr(txtRespuesta.Text, "<siiR:CodigoErrorRegistro>") + Len("<siiR:CodigoErrorRegistro>")
                    iPosi1 = InStr(txtRespuesta.Text, "</siiR:CodigoErrorRegistro>")

                    sCodigo = Mid(txtRespuesta.Text, iPosi, iPosi1 - iPosi)

                    iPosi = InStr(txtRespuesta.Text, "<siiR:DescripcionErrorRegistro>") + Len("<siiR:DescripcionErrorRegistro>")
                    iPosi1 = InStr(txtRespuesta.Text, "</siiR:DescripcionErrorRegistro>")

                    sDescripcion = Mid(txtRespuesta.Text, iPosi, iPosi1 - iPosi)

                    clsGrid.Text(iLinea, colCodErr) = sCodigo
                    clsGrid.Text(iLinea, colDesErr) = sDescripcion

                    If Not bSoloLectura Then
                        sbGrabar_Estado_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, False) ' Estado Incorrecto
                    End If
                End If

                If Not bSoloLectura Then
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, False) ' Envio Incorrecto
                End If

                Exit Sub
            Else
                If Not bSoloLectura Then
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, True) ' Envio correcto
                End If

                If InStr(txtRespuesta.Text, "<siiR:EstadoRegistro>Incorrecto</siiR:EstadoRegistro>") <> 0 Then
                    clsGrid.Text(iLinea, colAcep) = "3"

                    iPosi = InStr(txtRespuesta.Text, "<siiR:CodigoErrorRegistro>") + Len("<siiR:CodigoErrorRegistro>")
                    iPosi1 = InStr(txtRespuesta.Text, "</siiR:CodigoErrorRegistro>")

                    sCodigo = Mid(txtRespuesta.Text, iPosi, iPosi1 - iPosi)

                    iPosi = InStr(txtRespuesta.Text, "<siiR:DescripcionErrorRegistro>") + Len("<siiR:DescripcionErrorRegistro>")
                    iPosi1 = InStr(txtRespuesta.Text, "</siiR:DescripcionErrorRegistro>")

                    sDescripcion = Mid(txtRespuesta.Text, iPosi, iPosi1 - iPosi)

                    clsGrid.Text(iLinea, colCodErr) = sCodigo
                    clsGrid.Text(iLinea, colDesErr) = sDescripcion

                    If Not bSoloLectura Then
                        sbGrabar_Estado_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, False) ' Estado Incorrecto
                    End If
                    Exit Sub
                End If

            End If

            If InStr(txtRespuesta.Text, "<siiR:EstadoEnvio>Correcto</siiR:EstadoEnvio>") <> 0 Then
                If Not bSoloLectura Then
                    clsGrid.Text(iLinea, colEnvi) = "1"
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, True)
                End If
            End If

            If InStr(txtRespuesta.Text, "<siiR:EstadoRegistro>Correcto</siiR:EstadoRegistro>") <> 0 Then
                If Not bSoloLectura Then
                    clsGrid.Text(iLinea, colAcep) = "1"
                    sbGrabar_Estado_FraAEAT(iLinea, clsGrid, colAñoTablaMovi, True) 'estado=correcto
                    bFraAceptada = True
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try
    End Sub


    Private Sub sbDetalleIVA_Xml(ByVal iLinea As String, ByVal iTipoIva As Integer, iResta As Integer, clsGrid As SicoClasesNET2013.clsGrid, txtCuota As String)

        Dim colBase As Integer, colIva As Integer, colImpIva As Integer, colRec As Integer, colImpRec As Integer
        'Dim vCuotaDeducible As Double

        Try

            Select Case iTipoIva
                Case 1
                    colBase = colBase1
                    colIva = colIva1 : colImpIva = colImpIva1
                    colRec = colRec1 : colImpRec = colImpRec1

                Case 2
                    colBase = colBase2
                    colIva = colIva2 : colImpIva = colImpIva2
                    colRec = colRec2 : colImpRec = colImpRec2

                Case 3
                    colBase = colBase3
                    colIva = colIva3 : colImpIva = colImpIva3
                    colRec = colRec3 : colImpRec = colImpRec3
            End Select

            'vCuotaDeducible = vCuotaDeducible + (clsGrid.Value(iLinea, colImpIva) + clsGrid.Value(iLinea, colImpRec)) * iResta
            dCuotaDeducible = dCuotaDeducible + (clsGrid.Value(iLinea, colImpIva) + clsGrid.Value(iLinea, colImpRec)) * iResta

            XMLWriter.WriteStartElement("sii:DetalleIVA")
            XMLWriter.WriteElementString("sii:TipoImpositivo", Replace(Format(clsGrid.Value(iLinea, colIva), "#0.00"), ",", "."))
            XMLWriter.WriteElementString("sii:BaseImponible", Replace(Format(clsGrid.Value(iLinea, colBase) * iResta, "#0.00"), ",", "."))
            XMLWriter.WriteElementString("sii:" & txtCuota, Replace(Format(clsGrid.Value(iLinea, colImpIva) * iResta, "#0.00"), ",", "."))

            If clsGrid.Value(iLinea, colImpRec) <> 0 Then
                XMLWriter.WriteElementString("sii:TipoRecargoEquivalencia", Replace(Format(clsGrid.Value(iLinea, colRec), "#0.00"), ",", "."))
                XMLWriter.WriteElementString("sii:CuotaRecargoEquivalencia", Replace(Format(clsGrid.Value(iLinea, colImpRec) * iResta, "#0.00"), ",", "."))
            End If

            XMLWriter.WriteEndElement() 'sii:DetalleIVA

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub


    Private Sub sbEnviar_Facturas(ByVal vSubDir As String, ByVal clsGrid As SicoClasesNET2013.clsGrid, pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, ByVal sWsdl As String)

        Try

            Dim httpWebRequest As System.Net.HttpWebRequest
            Dim requestStream As Stream
            Dim Response As System.Net.HttpWebResponse
            Dim DataStream As Stream
            Dim bytes As Byte()

            Dim sNombreFichero As String = ""
            Dim sDirRespuesta As String
            Dim vTabla

            Dim Cert As X509Certificate

            Dim TextoXmlR As System.IO.StreamReader
            Dim TextoXmlW As System.IO.StreamWriter

            iProcesados = 0 : iCorrectos = 0 : iErroneos = 0

            pnEnvios.Visible = True
            pnEnv_00.Text = "" : pnEnv_01.Text = "" : pnEnv_02.Text = ""



            '===============================================================
            'SELECCIONAR CERTIFICADO
            '===============================================================
            Cert = fnSeleccionarCertificado(sAlmacen)

            If IsNothing(Cert) Then
                Exit Sub
            End If
            '===============================================================



            ' Se hace envio de Facturas
            ' Creo el directorio de Respuestas

            If System.IO.Directory.Exists(sNombreDirectorio & "\" & vSubDir & "\RespuestasAEAT") = False Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\" & vSubDir & "\RespuestasAEAT")
            End If

            sDirRespuesta = sNombreDirectorio & "\" & vSubDir & "\RespuestasAEAT"

            For I = 1 To pGrid.Rows - 1
                If clsGrid.Text(I, colFra) = "" Then Exit For

                If clsGrid.Text(I, colSel) = "1" And clsGrid.Text(I, colXML) = "4" Then

                    txtFra.Text = "" : txtRespuesta.Text = ""

                    clsGrid.Text(I, colCodErr) = ""
                    clsGrid.Text(I, colDesErr) = ""

                    Application.DoEvents()

                    ' *** Leo el fichero XML ***
                    If vSubDir = "EMITIDAS" Then
                        sNombreFichero = sNombreDirectorio & "\" & vSubDir & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & ".XML"
                    Else
                        vTabla = clsGrid.Text(I, ColCli).ToString.Split("-")
                        sNombreFichero = sNombreDirectorio & "\" & vSubDir & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & vTabla(0) & ".XML"
                    End If

                    '---- COMPROBAR SI EXISTE EL ARCHIVO -------
                    If IO.File.Exists(sNombreFichero) = False Then
                        MsgBox("No existe el archivo:" & vbCrLf & vbCrLf & "'" & sNombreFichero & "'", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    '-------------------------------------------

                    'TextoXml = System.IO.File.OpenText(sNombreFichero)
                    TextoXmlR = New System.IO.StreamReader(sNombreFichero)

                    txtFra.Text = TextoXmlR.ReadToEnd

                    TextoXmlR.Close()

                    ' *************************

                    TextoXmlR = Nothing

                    'objHttp = CreateObject("MSXML2.ServerXMLHTTP")
                    'XMLDoc = New Xml.XmlDocument 'MSXML2.DOMDocument60


                    'objHttp.Open("Post", sWsdl, False)
                    'objHttp.setRequestHeader("Content-Type", "text/xml")
                    'objHttp.SetOption(SXH_OPTION_SELECT_CLIENT_SSL_CERT, sCertificado)

                    'objHttp.send(Trim(txtFra.Text))


                    'objHttp.Headers.Add("Content-Type", "text/xml")
                    'objHttp.UploadString(sWsdl, Trim(txtFra.Text))
                    'objHttp.ClientCertificates.Add(Cert)


                    bytes = System.Text.Encoding.UTF8.GetBytes(txtFra.Text)

                    httpWebRequest = System.Net.WebRequest.Create(sWsdl)


                    httpWebRequest.Method = "POST"
                    httpWebRequest.ContentType = "text/xml; charset=utf-8"
                    httpWebRequest.ContentLength = CLng(bytes.Length)
                    httpWebRequest.ClientCertificates.Add(Cert)


                    requestStream = httpWebRequest.GetRequestStream()
                    requestStream.Write(bytes, 0, bytes.Length)
                    requestStream.Close()

                    Response = httpWebRequest.GetResponse()
                    DataStream = Response.GetResponseStream()

                    TextoXmlR = New System.IO.StreamReader(DataStream)
                    txtRespuesta.Text = TextoXmlR.ReadToEnd()

                    DataStream.Close()
                    TextoXmlR.Close()
                    Response.Close()

                    bFraAceptada = False ' Se pone a false la aceptacion de la fra

                    If Response.StatusDescription = "OK" Then
                        ' Lo genero con Fecha y Hora de Envio formato YYYYMMDDHHMMSS
                        ' Voy a crear una carpeta por cada fra para meter las respuestas en ella.
                        ' Esto es poruqe luego al cunsultar los ficheros de respuesta tarda mucho si hay muchos ficheros

                        If vSubDir = "EMITIDAS" Then
                            If System.IO.Directory.Exists(sDirRespuesta & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra))) = False Then
                                System.IO.Directory.CreateDirectory(sDirRespuesta & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)))
                            End If

                            sNombreFichero = sDirRespuesta & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra))

                        Else
                            vTabla = clsGrid.Text(I, ColCli).ToString.Split("-")
                            If System.IO.Directory.Exists(sDirRespuesta & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & vTabla(0)) = False Then
                                System.IO.Directory.CreateDirectory(sDirRespuesta & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & vTabla(0))
                            End If

                            sNombreFichero = sDirRespuesta & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & vTabla(0) & "\" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & vTabla(0)

                        End If

                        sNombreFichero = sNombreFichero & "-" & Format(Now.Date, "yyyyMMdd") & Format(Now, "HHmmss") & ".XML"

                        'If System.IO.File.Exists(sNombreFichero) = False Then
                        '    System.IO.File.CreateText(sNombreFichero)
                        'End If

                        TextoXmlW = New System.IO.StreamWriter(sNombreFichero)

                        TextoXmlW.Write(txtRespuesta.Text)

                        TextoXmlW.Close()

                        TextoXmlW = Nothing

                        ' Ahora he de comprobar si la factura se envio correctamente o no
                        sbComprobar_Envio_Fra(I, clsGrid)
                    Else
                        'MsgBox(XMLDoc.parseError.reason & vbCrLf & XMLDoc.parseError.Line & vbCrLf & XMLDoc.parseError.srcText)
                    End If


                    'XMLDoc.async = False
                    '        XMLDoc.Load(objHttp.responseXML)

                    '        bFraAceptada = False ' Se pone a false la aceptacion de la fra

                    '        If XMLDoc.parseError.errorCode = 0 Then
                    '            If XMLDoc.ReadyState = 4 Then
                    '                txtRespuesta = XMLDoc.DocumentElement.XML


                    '                ' Lo genero con Fecha y Hora de Envio formato YYYYMMDDHHMMSS
                    '                ' Voy a crear una carpeta por cada fra para meter las respuestas en ella.
                    '                ' Esto es poruqe luego al cunsultar los ficheros de respuesta tarda mucho si hay muchos ficheros

                    '                If vSubDir = "EMITIDAS" Then
                    '                    If System.IO.Directory.Exists(sDirRespuesta & "\" & fnReemplazar(clsGrid.Text(I, colFra))) = False Then
                    '                        System.IO.Directory.CreateDirectory(sDirRespuesta & "\" & fnReemplazar(clsGrid.Text(I, colFra)))
                    '                    End If

                    '                    sNombreFichero = sDirRespuesta & "\" & fnReemplazar(clsGrid.Text(I, colFra)) & "\" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & Format(Now.Date, "YYYYMMDD") & Format(Now, "HHNNSS") & ".XML"


                    '                Else
                    '                    If System.IO.Directory.Exists(sDirRespuesta & "\" & Left(clsGrid.Text(I, colFra), 3) & Left(clsGrid.Text(I, ColCli), 8) & "-" & fnReemplazar(Mid(clsGrid.Text(I, colFra), 4))) = False Then
                    '                        System.IO.Directory.CreateDirectory(sDirRespuesta & "\" & Left(clsGrid.Text(I, colFra), 3) & Left(clsGrid.Text(I, ColCli), 8) & "-" & fnReemplazar(Mid(clsGrid.Text(I, colFra), 4)))
                    '                    End If

                    '                    sNombreFichero = sDirRespuesta & "\" & Left(clsGrid.Text(I, colFra), 3) & Left(clsGrid.Text(I, ColCli), 8) & "-" & fnReemplazar(Mid(clsGrid.Text(I, colFra), 4)) & "\" & Left(clsGrid.Text(I, colFra), 3) & Left(clsGrid.Text(I, ColCli), 8) & "-" & CambiaCaracter(Mid(clsGrid.Text(I, colFra), 4)) & "-" & Format(Now.Date, "YYYYMMDD") & Format(Now, "HHNNSS") & ".XML"

                    '                End If

                    '                If System.IO.File.Exists(sNombreFichero) = False Then
                    '                    System.IO.File.CreateText(sNombreFichero)
                    '                End If

                    '                TextoXmlW = New System.IO.StreamWriter(sNombreFichero)

                    '                TextoXmlW.Write(txtRespuesta)

                    '                TextoXmlW.Close()

                    '                TextoXmlW = Nothing

                    '                ' Ahora he de comprobar si la factura se envio correctamente o no
                    '                sbComprobar_Envio_Fra(I, clsGrid)
                    '            End If
                    '        Else
                    '            MsgBox(XMLDoc.parseError.reason & vbCrLf & XMLDoc.parseError.Line & vbCrLf & XMLDoc.parseError.srcText)
                    '        End If

                    '        XMLDoc = Nothing
                    '        objHttp = Nothing

                    If bFraAceptada Then
                        clsGrid.Text(I, colSel) = "2"
                        iCorrectos = iCorrectos + 1
                        pnEnv_01.Text = Format(iCorrectos)
                        sbGrabarAccionUsuario(Name, "Documento enviado a SII correctamente.", vCodOper, "[Numero documento=" & clsGrid.Text(I, colFra) & "]")
                    Else
                        clsGrid.Text(I, colSel) = "0"
                        iErroneos = iErroneos + 1
                        pnEnv_02.Text = Format(iErroneos)
                        sbGrabarAccionUsuario(Name, "Envio a SII erroneo.", vCodOper, "[Numero documento=" & clsGrid.Text(I, colFra) & "]")
                    End If

                    iProcesados = iProcesados + 1
                    pnEnv_00.Text = Format(iProcesados)

                    Application.DoEvents()
                End If
            Next I


            'txtCodErr = clsGrid.Text(Grid.Row, colCodErr)
            'txtDesErr = clsGrid.Text(Grid.Row, colDesErr)

            'MsgBox("Envio Terminado" & vbCrLf & "Facturas Procesdas: " & Format(iProcesados) & vbCrLf & "Facturas Enviadas: " & Format(iCorrectos) & vbCrLf & "Facturas No Enviadas: " & Format(iErroneos))


            pnEnvios.Visible = False

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        sbMostrarRespuesta(pGrid.Row, clsGrid)

    End Sub


    Private Sub sbGenerar_Facturas_BienesInversion()

        Dim sNombreFichero As String = ""
        Dim vTabla

        iProcesados = 0 : iCorrectos = 0 : iErroneos = 0

        Try

            If Not System.IO.Directory.Exists(sNombreDirectorio & "\BIENESINVERSION") Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\BIENESINVERSION")
            End If

            ' Aquí se van a generar las facturas que no esten enviadas ya.
            ' O las Facturas enviadas erroneamente.
            For I = 1 To Grid2.Rows - 1
                If CGrid2.Text(I, colFra) = "" Then Exit For

                If CGrid2.Text(I, colSel) = "1" Then
                    If CGrid2.Text(I, colEnvi) = "2" Or CGrid2.Text(I, colAcep) = "2" _
                    Or CGrid2.Text(I, colEnvi) = "3" Or CGrid2.Text(I, colAcep) = "3" Then

                        vTabla = CGrid2.Text(I, ColCli).ToString.Split("-")
                        sNombreFichero = sNombreDirectorio & "\BIENESINVERSION\" & CGrid2.Text(I, colFab) & "-" & fnReemplazar(CGrid2.Text(I, colFra)) & "-" & vTabla(0) & ".XML"

                        '---- Formato XML ----
                        ' Se crea el fichero y el objeto para escribir el XML
                        vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
                        XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
                        XMLWriter.Formatting = Formatting.Indented

                        CGrid2.Text(I, colSel) = "0"

                        sbGenerar_Xml_BienesInversion(I)

                        CGrid2.Text(I, colXML) = "4"

                        CGrid2.Text(I, colCodErr) = ""
                        CGrid2.Text(I, colDesErr) = ""

                        vTabla = CGrid2.Text(I, ColCli).ToString.Split("-")
                        'sbGrabar_Fichero_FrasAEAT(CGrid2.Text(I, colFab), fnReemplazar(CGrid2.Text(I, colFra)), CGrid2.Text(I, ColFecha), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", CGrid2.Text(I, ColRectif), CGrid2.Text(I, ColFechaRec), CGrid2.Value(I, ColBaseRecti), CGrid2.Value(I, ColCuotaRecti), CGrid2.Value(I, ColRecaRecti))
                        sbGrabar_Fichero_FrasAEAT(CGrid2.Text(I, colFab), CGrid2.Text(I, colFra), CGrid2.Text(I, ColFechaFtra), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", CGrid2.Text(I, ColRectif), CGrid2.Text(I, ColFechaRec), CGrid2.Value(I, ColBaseRecti), CGrid2.Value(I, ColCuotaRecti), CGrid2.Value(I, ColRecaRecti), CGrid2.Value(I, colAñoTablaMovi))

                        iProcesados = iProcesados + 1
                        XMLWriter.Flush()
                        vFicheroXML.Close()
                    End If
                End If
            Next I

            sbMostrarRespuesta(Grid2.Row, CGrid2)

            MsgBox(Format(iProcesados) & " Ficheros XML generados.", MsgBoxStyle.Information)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGenerar_Facturas_Compras(pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, pClsGrid As SicoClasesNET2013.clsGrid)

        Dim sNombreFichero As String = ""
        Dim vTabla

        iProcesados = 0 : iCorrectos = 0 : iErroneos = 0

        Try

            If Not System.IO.Directory.Exists(sNombreDirectorio & "\RECIBIDAS") Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\RECIBIDAS")
            End If

            ' Aquí se van a generar las facturas que no esten enviadas ya.
            ' O las Facturas enviadas erroneamente.
            For i As Short = 1 To pGrid.Rows - 1
                If pClsGrid.Text(i, colFra) = "" Then Exit For

                If pClsGrid.Text(i, colSel) = "1" Then
                    If pClsGrid.Text(i, colAcep) = "2" Or pClsGrid.Text(i, colAcep) = "3" Then
                        vTabla = pClsGrid.Text(i, ColCli).ToString.Split("-")
                        sNombreFichero = sNombreDirectorio & "\RECIBIDAS\" & pClsGrid.Text(i, colFab) & "-" & fnReemplazar(pClsGrid.Text(i, colFra)) & "-" & vTabla(0) & ".XML"

                        '---- Formato XML ----
                        ' Se crea el fichero y el objeto para escribir el XML
                        vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
                        XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
                        XMLWriter.Formatting = Formatting.Indented

                        pClsGrid.Text(i, colSel) = "0"

                        'If pClsGrid.Text(i, 0).ToString.Substring(0, 2) = "FI" Or pClsGrid.Text(i, 0).ToString.Substring(0, 2) = "AI" Then
                        '    sbGenerar_Xml_Compras_Intracomunitarias(i) '(Documentación: Pag.241)
                        'Else
                        '    sbGenerar_Xml_compras(i, pClsGrid)
                        'End If

                        sbGenerar_Xml_compras(i, pClsGrid)

                        pClsGrid.Text(i, colXML) = "4"

                        pClsGrid.Text(i, colCodErr) = ""
                        pClsGrid.Text(i, colDesErr) = ""

                        vTabla = pClsGrid.Text(i, ColCli).ToString.Split("-")
                        'sbGrabar_Fichero_FrasAEAT(pClsGrid.Text(i, colFab), fnReemplazar(pClsGrid.Text(i, colFra)), pClsGrid.Text(i, ColFecha), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", pClsGrid.Text(i, ColRectif), pClsGrid.Text(i, ColFechaRec), pClsGrid.Value(i, ColBaseRecti), pClsGrid.Value(i, ColCuotaRecti), pClsGrid.Value(i, ColRecaRecti))
                        sbGrabar_Fichero_FrasAEAT(pClsGrid.Text(i, colFab), pClsGrid.Text(i, colFra), pClsGrid.Text(i, ColFechaFtra), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", pClsGrid.Text(i, ColRectif), pClsGrid.Text(i, ColFechaRec), pClsGrid.Value(i, ColBaseRecti), pClsGrid.Value(i, ColCuotaRecti), pClsGrid.Value(i, ColRecaRecti), pClsGrid.Value(i, colAñoTablaMovi))

                        iProcesados = iProcesados + 1
                        XMLWriter.Flush()
                        vFicheroXML.Close()
                    End If
                End If
            Next i

            sbMostrarRespuesta(pGrid.Row, pClsGrid)

            MsgBox(Format(iProcesados) & " Ficheros XML generados.", MsgBoxStyle.Information)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbGenerar_Facturas_Ventas(pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, pClsGrid As SicoClasesNET2013.clsGrid)

        Dim sNombreFichero As String = ""

        Dim vTabla

        iProcesados = 0 : iCorrectos = 0 : iErroneos = 0

        Try

            fnAbreTablaAuxLocalSiconta(lsTablasLocalSiconta(iAuxSubSiconta), iSubCuenta)

            If Not System.IO.Directory.Exists(sNombreDirectorio & "\EMITIDAS") Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\EMITIDAS")
            End If

            ' Aquí se van a generar las facturas que no esten enviadas ya.
            ' O las Facturas enviadas erroneamente.
            For i As Short = 1 To pGrid.Rows - 1
                If pClsGrid.Text(i, colFra) = "" Then Exit For

                If pClsGrid.Text(i, colSel) = "1" Then
                    If pClsGrid.Text(i, colAcep) = "2" Or pClsGrid.Text(i, colAcep) = "3" Then
                        sNombreFichero = sNombreDirectorio & "\EMITIDAS\" & pClsGrid.Text(i, colFab) & "-" & fnReemplazar(pClsGrid.Text(i, colFra)) & ".XML"

                        '---- Formato XML ----
                        ' Se crea el fichero y el objeto para escribir el XML
                        vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
                        XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
                        XMLWriter.Formatting = Formatting.Indented

                        pClsGrid.Text(i, colSel) = "0"

                        Dim vXMLGenerado As Boolean = False

                        Try

                            vXMLGenerado = fnGenerar_Xml_ventas(i, pClsGrid)

                            If vXMLGenerado = True Then
                                pClsGrid.Text(i, colXML) = "4"

                                pClsGrid.Text(i, colCodErr) = ""
                                pClsGrid.Text(i, colDesErr) = ""

                                vTabla = pClsGrid.Text(i, ColCli).ToString.Split("-")
                                'sbGrabar_Fichero_FrasAEAT(pClsGrid.Text(i, colFab), fnReemplazar(pClsGrid.Text(i, colFra)), pClsGrid.Text(i, ColFechaFtra), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", pClsGrid.Text(i, ColRectif), pClsGrid.Text(i, ColFechaRec), pClsGrid.Value(i, ColBaseRecti), pClsGrid.Value(i, ColCuotaRecti), pClsGrid.Value(i, ColRecaRecti))
                                sbGrabar_Fichero_FrasAEAT(pClsGrid.Text(i, colFab), pClsGrid.Text(i, colFra), pClsGrid.Text(i, ColFechaFtra), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", pClsGrid.Text(i, ColRectif), pClsGrid.Text(i, ColFechaRec), pClsGrid.Value(i, ColBaseRecti), pClsGrid.Value(i, ColCuotaRecti), pClsGrid.Value(i, ColRecaRecti), pClsGrid.Value(i, colAñoTablaMovi))

                                iProcesados = iProcesados + 1
                            End If

                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[P1] - " & ex.ToString)
                        End Try

                        XMLWriter.Flush()
                        vFicheroXML.Close()

                        If vXMLGenerado = False Then
                            IO.File.Delete(sNombreFichero)
                        End If
                    End If
                End If
            Next i

            sbMostrarRespuesta(pGrid.Row, pClsGrid)

            MsgBox(Format(iProcesados) & " Ficheros XML generados.", MsgBoxStyle.Information)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        fnCierraTablaAux(lsTablasLocalSiconta(iAuxSubSiconta))

    End Sub

    Private Sub sbGenerar_Xml_BienesInversion(ByVal iLinea As Integer)

        Try

            Dim sTipoFactura As String = ""
            Dim iResta As Integer = 0
            Dim sClaveRegimen As String = ""
            Dim sTipoDesgloseIni As String = ""
            Dim sTipoDesgloseFin As String = ""
            Dim sPrestacionServiciosIni As String = ""
            Dim sPrestacionServiciosFin As String = ""

            dCuotaDeducible = 0

            If CGrid2.Text(iLinea, 0).ToString.Substring(0, 2) = "FB" Or CGrid2.Text(iLinea, 0).ToString.Substring(0, 2) = "FX" Or CGrid2.Text(iLinea, 0).ToString.Substring(0, 2) = "FT" Then
                sTipoFactura = "F1" ' Factura
                iResta = 1
            Else
                sTipoFactura = "R1" ' Rectificativa puede ser R1,R2,R3,R4.
                iResta = -1
            End If

            '* Clave Regimen Especial
            '* 01 Operación de régimen general
            '* 02 Exportación
            '* 03 Operaciones a las que se aplique el régimen especial de bienes usados, objetos de arte, antigüedades y objetos de colección
            '* 04 Régimen especial del oro de inversión
            '* 05 Régimen especial de las agencias de viajes
            '* 06 Régimen especial grupo de entidades en IVA (Nivel Avanzado)
            '* 07 Régimen especial del criterio de caja
            '* 08 Operaciones sujetas al IPSI / IGIC (Impuesto sobre la Producción, los Servicios y la Importación / Impuesto General Indirecto Canario).
            '* 09 Facturación de las prestaciones de servicios de agencias de viaje que actúan como mediadoras en nombre y por cuenta ajena (Disposición adicional cuarta del Real Decreto 1619/2012, de 30 de noviembre)
            '* 10 Cobros por cuenta de terceros de honorarios profesionales o de derechos derivados de la propiedad industrial, de autor u otros por cuenta de sus socios, asociados o colegiados efectuados por sociedades, asociaciones, colegios profesionales u otras entidades que realicen estas funciones de cobro
            '* 11 Operaciones de arrendamiento de local de negocio sujetas a retención
            '* 12 Operaciones de arrendamiento de local de negocio no sujetos a retención
            '* 13 Operaciones de arrendamiento de local de negocio sujetas y no sujetas a retención
            '* 14 Factura con IVA pendiente de devengo en certificaciones de obra cuyo destinatario sea una Administración Pública.
            '* 15 Factura con IVA pendiente de devengo en operaciones de tracto sucesivo
            '* 16 Primer semestre 2017 Ventas
            '* 14 Primer Semestre 2017 Compras


            ' *** Inicio XML ****
            XMLWriter.WriteProcessingInstruction("xml", "version=" & Chr(34) & "1.0" & Chr(34) & " encoding=” & Chr(34) & "UTF-8" & Chr(34))
            XMLWriter.WriteStartElement("soapenv:Envelope")
            XMLWriter.WriteAttributeString("xmlns:soapenv", "http://schemas.xmlsoap.org/soap/envelope/")
            XMLWriter.WriteAttributeString("xmlns:siiLR", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroLR.xsd")
            XMLWriter.WriteAttributeString("xmlns:sii", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroInformacion.xsd")
            XMLWriter.WriteStartElement("soapenv:Header")
            XMLWriter.WriteEndElement() ' soapenv:Header
            ' ***************

            XMLWriter.WriteStartElement("soapenv:Body")
            XMLWriter.WriteStartElement("siiLR:SuministroLRBienesInversion")

            ' *** Cabecera Datos Titular del Fichero ****
            XMLWriter.WriteStartElement("sii:Cabecera")
            XMLWriter.WriteElementString("sii:IDVersionSii", sVersion) 'Version 
            XMLWriter.WriteStartElement("sii:Titular")
            XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(vRazEmpre)) 'Razon Social
            XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Cif Titular
            XMLWriter.WriteEndElement() ' sii:Titular
            XMLWriter.WriteElementString("sii:TipoComunicacion", "A0") ' A0 Alta. A1 Modificacion errores Registrados
            XMLWriter.WriteEndElement() ' sii:Cabcera
            ' ********************************************

            ' **** Datos Factura ****
            XMLWriter.WriteStartElement("siiLR:RegistroLRBienesInversion")

            '=========================================================================
            ' *** Periodo LIQUIDACION Factura ***
            '=========================================================================
            Dim vPeriodoLiquidacion As strPeriodoLiquidacion
            vPeriodoLiquidacion = fnPeriodoiquidacion(CGrid2.Text(iLinea, ColFechaFtra).ToString, CGrid2.Text(iLinea, ColFecha).ToString)

            If SDbl(sVersion) <= 10 Then XMLWriter.WriteStartElement("sii:PeriodoImpositivo") Else XMLWriter.WriteStartElement("sii:PeriodoLiquidacion")
            XMLWriter.WriteElementString("sii:Ejercicio", vPeriodoLiquidacion.Año) 'Ejercicio
            'XMLWriter.WriteElementString("sii:Periodo", CGrid2.Text(iLinea, ColFecha).ToString.Substring(3, 2)) 'MES
            XMLWriter.WriteElementString("sii:Periodo", "0A") '0A fijo
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion            
            '=========================================================================

            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("siiLR:IDFactura")
            XMLWriter.WriteStartElement("sii:IDEmisorFactura")
            XMLWriter.WriteElementString("sii:NombreRazon", CGrid2.Text(iLinea, ColCli).ToString.Split("-")(1))
            If CGrid2.Text(iLinea, colPais) = "ES" And CGrid2.Text(iLinea, colTipoId) = "02" Then
                'XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Nif
                XMLWriter.WriteElementString("sii:NIF", CGrid2.Text(iLinea, colNifCli))
            Else
                XMLWriter.WriteStartElement("siiLR:IDOtro")
                XMLWriter.WriteElementString("sii:CodigoPais", CGrid2.Text(iLinea, colPais)) 'Pais
                XMLWriter.WriteElementString("sii:IDType", CGrid2.Text(iLinea, colTipoId)) 'Tipo
                XMLWriter.WriteElementString("sii:ID", CGrid2.Text(iLinea, colPais) & CGrid2.Text(iLinea, colNifCli)) 'Id
                XMLWriter.WriteEndElement() ' sii:IDOtro
            End If
            XMLWriter.WriteEndElement() ' sii:IDEmisorFactura
            XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", CGrid2.Text(iLinea, colFra)) 'Numero factura
            XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(CGrid2.Text(iLinea, ColFecha), "/", "-")) 'Fecha
            XMLWriter.WriteEndElement() ' sii:IDFactura
            '****************************************

            '*** Datos Factura ***
            XMLWriter.WriteStartElement("siiLR:BienesInversion")
            XMLWriter.WriteElementString("sii:IdentificacionBien", fnReemplazar(CGrid2.Text(iLinea, ColNomCtaBienes)))
            XMLWriter.WriteElementString("sii:FechaInicioUtilizacion", Replace(CGrid2.Text(iLinea, colFechaBinversion), "/", "-"))
            XMLWriter.WriteElementString("sii:ProrrataAnualDefinitiva", Replace(Format(CGrid2.Text(iLinea, colPorrata), "0.00"), ",", "."))
            XMLWriter.WriteEndElement() ' siiLR:BienInvesion
            '*************************************************

            XMLWriter.WriteEndElement() ' siiLR:RegistroLRBienesInversion
            ' ****************************************************************************************

            ' **** Fin del Fichero. Cierre de todos los grupos abiertos **************************************
            XMLWriter.WriteEndElement() ' siiLR:SuministroLRBienesInversion
            XMLWriter.WriteEndElement() ' Soapenv:Body
            XMLWriter.WriteEndElement() ' Soapenv:Envelope
            ' *****************************************************************************

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbGenerar_Xml_compras(ByVal iLinea As Short, pClsGrid As SicoClasesNET2013.clsGrid)

        Try

            Dim sTipoFactura As String = ""
            Dim iResta As Integer = 0
            Dim sClaveRegimen As String = ""
            Dim sTipoDesgloseIni As String = ""
            Dim sTipoDesgloseFin As String = ""
            Dim sPrestacionServiciosIni As String = ""
            Dim sPrestacionServiciosFin As String = ""

            'sVersion = "0.7"

            dCuotaDeducible = 0

            If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FC" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FD" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FI" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FE" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FO" Then
                If pClsGrid.Text(iLinea, colTipoCuenta) = "E" Then 'D2-210
                    sTipoFactura = "F5" 'Importaciones DUA
                Else
                    sTipoFactura = "F1" 'Factura (art. 6, 7.2 y 7.3 del RD 1619/2012)
                End If
                iResta = 1
            Else
                sTipoFactura = "R1" ' Rectificativa puede ser R1,R2,R3,R4,R5.
                iResta = -1
            End If

            '* Clave Regimen Especial
            '* 01 Operación de régimen general
            '* 02 Exportación
            '* 03 Operaciones a las que se aplique el régimen especial de bienes usados, objetos de arte, antigüedades y objetos de colección
            '* 04 Régimen especial del oro de inversión
            '* 05 Régimen especial de las agencias de viajes
            '* 06 Régimen especial grupo de entidades en IVA (Nivel Avanzado)
            '* 07 Régimen especial del criterio de caja
            '* 08 Operaciones sujetas al IPSI / IGIC (Impuesto sobre la Producción, los Servicios y la Importación / Impuesto General Indirecto Canario).
            '* 09 Facturación de las prestaciones de servicios de agencias de viaje que actúan como mediadoras en nombre y por cuenta ajena (Disposición adicional cuarta del Real Decreto 1619/2012, de 30 de noviembre)
            '* 10 Cobros por cuenta de terceros de honorarios profesionales o de derechos derivados de la propiedad industrial, de autor u otros por cuenta de sus socios, asociados o colegiados efectuados por sociedades, asociaciones, colegios profesionales u otras entidades que realicen estas funciones de cobro
            '* 11 Operaciones de arrendamiento de local de negocio sujetas a retención
            '* 12 Operaciones de arrendamiento de local de negocio no sujetos a retención
            '* 13 Operaciones de arrendamiento de local de negocio sujetas y no sujetas a retención
            '* 14 Factura con IVA pendiente de devengo en certificaciones de obra cuyo destinatario sea una Administración Pública.
            '* 15 Factura con IVA pendiente de devengo en operaciones de tracto sucesivo
            '* 16 Primer semestre 2017 Ventas
            '* 14 Primer Semestre 2017 Compras

            If pClsGrid.Text(iLinea, colPais) = "ES" Then
                If pClsGrid.Text(iLinea, colInmueble) = "S" Then
                    sClaveRegimen = "12"
                Else
                    sClaveRegimen = "01"
                End If
            Else
                sClaveRegimen = "01" 'D2-210
                If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FI" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FO" Then sClaveRegimen = "09"
                If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FE" Then sClaveRegimen = "13"
            End If



            ' *** Inicio XML ****
            XMLWriter.WriteProcessingInstruction("xml", "version=" & Chr(34) & "1.0" & Chr(34) & " encoding=” & Chr(34) & "UTF-8" & Chr(34))
            XMLWriter.WriteStartElement("soapenv:Envelope")
            XMLWriter.WriteAttributeString("xmlns:soapenv", "http://schemas.xmlsoap.org/soap/envelope/")
            XMLWriter.WriteAttributeString("xmlns:siiLR", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroLR.xsd")
            XMLWriter.WriteAttributeString("xmlns:sii", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroInformacion.xsd")
            XMLWriter.WriteStartElement("soapenv:Header")
            XMLWriter.WriteEndElement() ' soapenv:Header
            ' ***************


            XMLWriter.WriteStartElement("soapenv:Body")
            XMLWriter.WriteStartElement("siiLR:SuministroLRFacturasRecibidas")

            ' *** Cabecera Datos Titular del Fichero ****
            XMLWriter.WriteStartElement("sii:Cabecera")
            XMLWriter.WriteElementString("sii:IDVersionSii", sVersion) 'Version 
            XMLWriter.WriteStartElement("sii:Titular")
            XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(vRazEmpre)) 'Razon Social
            XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Cif Titular
            XMLWriter.WriteEndElement() ' sii:Titular
            XMLWriter.WriteElementString("sii:TipoComunicacion", "A0") ' A0 Alta. A1 Modificacion errores Registrados
            XMLWriter.WriteEndElement() ' sii:Cabcera
            ' ********************************************

            ' **** Datos Factura ****
            XMLWriter.WriteStartElement("siiLR:RegistroLRFacturasRecibidas")

            '=========================================================================
            ' *** Periodo LIQUIDACION Factura ***
            '=========================================================================
            Dim vPeriodoLiquidacion As strPeriodoLiquidacion
            vPeriodoLiquidacion = fnPeriodoiquidacion(pClsGrid.Text(iLinea, ColFechaFtra).ToString, pClsGrid.Text(iLinea, ColFecha).ToString)

            If SDbl(sVersion) <= 10 Then XMLWriter.WriteStartElement("sii:PeriodoImpositivo") Else XMLWriter.WriteStartElement("sii:PeriodoLiquidacion")
            XMLWriter.WriteElementString("sii:Ejercicio", vPeriodoLiquidacion.Año) 'Ejercicio
            'XMLWriter.WriteElementString("sii:Periodo", CGrid1.Text(iLinea, ColFecha).ToString.Substring(3, 2)) 'Ejercicio
            XMLWriter.WriteElementString("sii:Periodo", vPeriodoLiquidacion.Mes) 'mes
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion            
            '=========================================================================



            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("siiLR:IDFactura")
            XMLWriter.WriteStartElement("sii:IDEmisorFactura")
            If pClsGrid.Text(iLinea, colPais) = "ES" And pClsGrid.Text(iLinea, colTipoId) = "02" Then
                XMLWriter.WriteElementString("sii:NIF", pClsGrid.Text(iLinea, colNifCli))
            Else
                XMLWriter.WriteStartElement("sii:IDOtro")
                XMLWriter.WriteElementString("sii:CodigoPais", pClsGrid.Text(iLinea, colPais)) 'Pais
                XMLWriter.WriteElementString("sii:IDType", pClsGrid.Text(iLinea, colTipoId)) 'Tipo
                XMLWriter.WriteElementString("sii:ID", pClsGrid.Text(iLinea, colPais) & pClsGrid.Text(iLinea, colNifCli)) 'Id
                XMLWriter.WriteEndElement() ' sii:IDOtro
            End If
            XMLWriter.WriteEndElement() ' sii:IDEmisorFactura
            XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", pClsGrid.Text(iLinea, colFra)) 'Numero factura
            XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(pClsGrid.Text(iLinea, ColFechaFtra), "/", "-")) 'Fecha factura
            XMLWriter.WriteEndElement() ' sii:IDFactura
            '****************************************

            '*** Datos Factura ***
            XMLWriter.WriteStartElement("siiLR:FacturaRecibida")

            XMLWriter.WriteElementString("sii:TipoFactura", sTipoFactura) ' Tipo Factura

            If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "AC" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "AD" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "AE" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "AI" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "AO" Then ' Si es Fra Rectificativa.
                If Trim(pClsGrid.Text(iLinea, ColRectif)) = "" Then
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "I")
                    XMLWriter.WriteElementString("sii:FechaOperacion", Replace(pClsGrid.Text(iLinea, ColFecha), "/", "-")) 'Fecha Operacion (fecha asiento). Opcional.
                Else
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "S")
                    XMLWriter.WriteElementString("sii:FechaOperacion", Replace(pClsGrid.Text(iLinea, ColFecha), "/", "-")) 'Fecha Operacion (fecha asiento). Opcional.
                    XMLWriter.WriteStartElement("siiLR:FacturasRectificadas")
                    XMLWriter.WriteStartElement("sii:IDFacturaRectificada")
                    XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", pClsGrid.Text(iLinea, ColRectif))
                    XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(pClsGrid.Text(iLinea, ColFechaRec), "/", "-")) 'Fecha
                    XMLWriter.WriteEndElement() ' sii:IDFacturaRectificada
                    XMLWriter.WriteEndElement() ' sii:FacturasRectificadas

                    XMLWriter.WriteStartElement("sii:ImporteRectificacion")
                    XMLWriter.WriteElementString("sii:BaseRectificada", Replace(Format(pClsGrid.Text(iLinea, ColBaseRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRectificada", Replace(Format(pClsGrid.Text(iLinea, ColCuotaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRecargoRectificado", Replace(Format(pClsGrid.Text(iLinea, ColRecaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteEndElement() ' sii:ImporteRectificacion
                End If
                ' Si es factura Rectificativa. Puede llevar la factura a la que rectifica. Es Opcional y va aqui.
            Else
                XMLWriter.WriteElementString("sii:FechaOperacion", Replace(pClsGrid.Text(iLinea, ColFecha), "/", "-")) 'Fecha Operacion (fecha asiento). Opcional.
            End If

            XMLWriter.WriteElementString("sii:ClaveRegimenEspecialOTrascendencia", sClaveRegimen) ' 01 Regimen Comun (Pag.200).
            'TextoXml.WriteLine "<sii:ImporteTotal>" & Replace(Format(CGrid.Value(iLinea, colTotal) * iResta, "#0.00"), ",", ".") & "</sii:ImporteTotal>"
            '*TextoXml.WriteLine "<sii:DescripcionOperacion>" & "" & "</sii:DescripcionOperacion>"

            '*TextoXml.WriteLine "<sii:DescripcionOperacion>" & "VENTA " & CGrid.Text(iLinea, 0) & "</sii:DescripcionOperacion>"
            If pClsGrid.Text(iLinea, colPais) = "ES" Then
                XMLWriter.WriteElementString("sii:DescripcionOperacion", "Compras")
            Else
                XMLWriter.WriteElementString("sii:DescripcionOperacion", "Compras intracomunitarias")
            End If



            ' *** Desglose Factura ***
            XMLWriter.WriteStartElement("sii:DesgloseFactura")

            If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FD" Or pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "AD" Then
                'sTipoDesgloseIni = "sii:InversionSujetoPasivo"
                XMLWriter.WriteStartElement("sii:InversionSujetoPasivo")

                ' *** Aquí se meten los distintos Ivas según tengan Base ***
                If SDbl(pClsGrid.Value(iLinea, colBase1)) <> 0 Then sbDetalleIVA_Xml(iLinea, 1, iResta, pClsGrid, "CuotaSoportada") ' Iva 1
                If SDbl(pClsGrid.Value(iLinea, colBase2)) <> 0 Then sbDetalleIVA_Xml(iLinea, 2, iResta, pClsGrid, "CuotaSoportada") ' Iva 2
                If SDbl(pClsGrid.Value(iLinea, colBase3)) <> 0 Then sbDetalleIVA_Xml(iLinea, 3, iResta, pClsGrid, "CuotaSoportada") ' Iva 3

                XMLWriter.WriteEndElement() 'sii:InversionSujetoPasivo
            End If

            'sTipoDesgloseIni = "sii:DesgloseIVA"
            XMLWriter.WriteStartElement("sii:DesgloseIVA")

            ' *** Aquí se meten los distintos Ivas según tengan Base ***
            If SDbl(pClsGrid.Value(iLinea, colBase1)) <> 0 Then sbDetalleIVA_Xml(iLinea, 1, iResta, pClsGrid, "CuotaSoportada") ' Iva 1
            If SDbl(pClsGrid.Value(iLinea, colBase2)) <> 0 Then sbDetalleIVA_Xml(iLinea, 2, iResta, pClsGrid, "CuotaSoportada") ' Iva 2
            If SDbl(pClsGrid.Value(iLinea, colBase3)) <> 0 Then sbDetalleIVA_Xml(iLinea, 3, iResta, pClsGrid, "CuotaSoportada") ' Iva 3
            XMLWriter.WriteEndElement() 'sii:DesgloseIVA
            XMLWriter.WriteEndElement() 'sii:DesgloseFactura



            ' *** Datos Cliente Factura ***
            ' Si el cliente no tiene nif no lo grabamos
            If Trim(pClsGrid.Text(iLinea, colNifCli)) <> "" Then
                XMLWriter.WriteStartElement("sii:Contraparte")
                XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(pClsGrid.Text(iLinea, ColCli).ToString.Split("-")(1)))

                ' Si es de españa y el tipo es nif. Se pone este.
                If pClsGrid.Text(iLinea, colPais) = "ES" And pClsGrid.Text(iLinea, colTipoId) = "02" Then
                    XMLWriter.WriteElementString("sii:NIF", pClsGrid.Text(iLinea, colNifCli))
                Else
                    ' SIno se identifica con IdOtro
                    XMLWriter.WriteStartElement("sii:IDOtro")
                    XMLWriter.WriteElementString("sii:CodigoPais", pClsGrid.Text(iLinea, colPais))
                    XMLWriter.WriteElementString("sii:IDType", pClsGrid.Text(iLinea, colTipoId)) 'Valores posibles: ver Pag.200 (L4)
                    XMLWriter.WriteElementString("sii:ID", pClsGrid.Text(iLinea, colPais) & pClsGrid.Text(iLinea, colNifCli))
                    XMLWriter.WriteEndElement() ' sii:IDOtro
                End If
                XMLWriter.WriteEndElement() ' sii:Contraparte
            End If
            ' ***********************************************************************



            '' *** Datos Cliente Factura ***
            'XMLWriter.WriteStartElement("sii:Contraparte")
            'XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(Mid(CGrid1.Text(iLinea, ColCli), 10)))
            '' Si es de españa y el tipo es nif. Se pone este.
            'If CGrid1.Text(iLinea, colPais) = "ES" And CGrid1.Text(iLinea, colTipoId) = "02" Then
            '    XMLWriter.WriteElementString("sii:NIF", CGrid1.Text(iLinea, colNifCli))

            'Else
            '    ' SIno se identifica con IdOtro
            '    XMLWriter.WriteStartElement("sii:IDOtro")
            '    XMLWriter.WriteElementString("sii:CodigoPais", CGrid1.Text(iLinea, colPais))
            '    XMLWriter.WriteElementString("sii:IDType", CGrid1.Text(iLinea, colTipoId))
            '    XMLWriter.WriteElementString("sii:ID", CGrid1.Text(iLinea, colNifCli))
            '    XMLWriter.WriteEndElement() 'sii:IDOtro
            'End If
            'XMLWriter.WriteEndElement() 'sii:Contraparte



            'If sClaveRegimen = "14" Then
            '    XMLWriter.WriteElementString("sii:FechaRegContable", "E2")
            '    XMLWriter.WriteElementString("sii:CuotaDeducible", Format(Now.Date, "dd-mm-yyyy"))
            'Else
            '    XMLWriter.WriteElementString("sii:FechaRegContable", Format(CGrid1.Text(iLinea, 1), "dd-mm-yyyy"))
            '    XMLWriter.WriteElementString("sii:CuotaDeducible", Replace(Format(dCuotaDeducible, "#0.00"), ",", "."))
            'End If

            XMLWriter.WriteElementString("sii:FechaRegContable", Replace(pClsGrid.Text(iLinea, ColFecha), "/", "-"))
            XMLWriter.WriteElementString("sii:CuotaDeducible", Replace(Format(dCuotaDeducible, "#0.00"), ",", "."))

            XMLWriter.WriteEndElement() ' siiLR:FacturaRecibida
            '*************************************************

            XMLWriter.WriteEndElement() ' siiLR:RegistroLRFacturasRecibidas
            ' ****************************************************************************************


            ' **** Fin del Fichero. Cierre de todos los grupos abiertos **************************************
            XMLWriter.WriteEndElement() ' siiLR:SuministroLRFacturasRecibidas
            XMLWriter.WriteEndElement() ' Soapenv:Body
            XMLWriter.WriteEndElement() ' Soapenv:Envelope
            ' *****************************************************************************

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbGenerar_Xml_Compras_Intracomunitarias_BORRAR____(ByVal iLinea As Short)

        Try

            'sVersion = "0.7"



            '* Clave Regimen Especial
            '* 01 Operación de régimen general
            '* 02 Exportación
            '* 03 Operaciones a las que se aplique el régimen especial de bienes usados, objetos de arte, antigüedades y objetos de colección
            '* 04 Régimen especial del oro de inversión
            '* 05 Régimen especial de las agencias de viajes
            '* 06 Régimen especial grupo de entidades en IVA (Nivel Avanzado)
            '* 07 Régimen especial del criterio de caja
            '* 08 Operaciones sujetas al IPSI / IGIC (Impuesto sobre la Producción, los Servicios y la Importación / Impuesto General Indirecto Canario).
            '* 09 Facturación de las prestaciones de servicios de agencias de viaje que actúan como mediadoras en nombre y por cuenta ajena (Disposición adicional cuarta del Real Decreto 1619/2012, de 30 de noviembre)
            '* 10 Cobros por cuenta de terceros de honorarios profesionales o de derechos derivados de la propiedad industrial, de autor u otros por cuenta de sus socios, asociados o colegiados efectuados por sociedades, asociaciones, colegios profesionales u otras entidades que realicen estas funciones de cobro
            '* 11 Operaciones de arrendamiento de local de negocio sujetas a retención
            '* 12 Operaciones de arrendamiento de local de negocio no sujetos a retención
            '* 13 Operaciones de arrendamiento de local de negocio sujetas y no sujetas a retención
            '* 14 Factura con IVA pendiente de devengo en certificaciones de obra cuyo destinatario sea una Administración Pública.
            '* 15 Factura con IVA pendiente de devengo en operaciones de tracto sucesivo
            '* 16 Primer semestre 2017 Ventas
            '* 14 Primer Semestre 2017 Compras



            ' *** Inicio XML ****
            XMLWriter.WriteProcessingInstruction("xml", "version=" & Chr(34) & "1.0" & Chr(34) & " encoding=” & Chr(34) & "UTF-8" & Chr(34))
            XMLWriter.WriteStartElement("soapenv:Envelope")
            XMLWriter.WriteAttributeString("xmlns:soapenv", "http://schemas.xmlsoap.org/soap/envelope/")
            XMLWriter.WriteAttributeString("xmlns:sum", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroLR.xsd")
            XMLWriter.WriteAttributeString("xmlns:sum1", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroInformacion.xsd")
            XMLWriter.WriteStartElement("soapenv:Header")
            XMLWriter.WriteEndElement() ' soapenv:Header
            ' *********************


            XMLWriter.WriteStartElement("soapenv:Body")
            XMLWriter.WriteStartElement("sum:SuministroLRDetOperacionIntracomunitaria")



            ' *** Cabecera Datos Titular del Fichero ****
            XMLWriter.WriteStartElement("sum1:Cabecera")
            XMLWriter.WriteElementString("sum1:IDVersionSii", sVersion) 'Version 
            XMLWriter.WriteStartElement("sum1:Titular")
            XMLWriter.WriteElementString("sum1:NombreRazon", fnReemplazar(vRazEmpre)) 'Razon Social
            XMLWriter.WriteElementString("sum1:NIF", vCIFEmpre) 'Cif Titular
            XMLWriter.WriteEndElement() ' sum1:Titular
            XMLWriter.WriteElementString("sum1:TipoComunicacion", "A0") ' A0 Alta. A1 Modificacion errores Registrados
            XMLWriter.WriteEndElement() ' sii:Cabcera
            ' ********************************************



            ' **** Datos Factura ****
            XMLWriter.WriteStartElement("sum:RegistroLRDetOperacionIntracomunitaria")



            '=========================================================================
            ' *** Periodo LIQUIDACION Factura ***
            '=========================================================================
            Dim vPeriodoLiquidacion As strPeriodoLiquidacion

            vPeriodoLiquidacion = fnPeriodoiquidacion(CGrid4.Text(iLinea, ColFechaFtra).ToString, CGrid4.Text(iLinea, ColFecha).ToString)

            If SDbl(sVersion) <= 10 Then XMLWriter.WriteStartElement("sum1:PeriodoImpositivo") Else XMLWriter.WriteStartElement("sum1:PeriodoLiquidacion")
            XMLWriter.WriteElementString("sum1:Ejercicio", vPeriodoLiquidacion.Año) 'Ejercicio            
            XMLWriter.WriteElementString("sum1:Periodo", vPeriodoLiquidacion.Mes) 'mes
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion
            ' ****************************



            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("sum:IDFactura")
            XMLWriter.WriteStartElement("sum1:IDEmisorFactura")
            XMLWriter.WriteElementString("sum1:NombreRazon", fnReemplazar(CGrid4.Text(iLinea, ColCli).ToString.Split("-")(1)))
            XMLWriter.WriteStartElement("sum1:IDOtro")
            XMLWriter.WriteElementString("sum1:CodigoPais", CGrid4.Text(iLinea, colPais))
            XMLWriter.WriteElementString("sum1:IDType", "02")
            XMLWriter.WriteElementString("sum1:ID", CGrid4.Text(iLinea, colPais) & CGrid4.Text(iLinea, colNifCli))
            XMLWriter.WriteEndElement() 'sum1:IDOtro
            XMLWriter.WriteEndElement() 'sum1:IDEmisorFactura

            XMLWriter.WriteElementString("sum1:NumSerieFacturaEmisor", CGrid4.Text(iLinea, colFra)) 'Numero factura
            XMLWriter.WriteElementString("sum1:FechaExpedicionFacturaEmisor", Replace(CGrid4.Text(iLinea, ColFechaFtra), "/", "-")) 'Fecha factura
            XMLWriter.WriteEndElement() ' sum:IDFactura
            ' ***********************************************************************



            ' *** Datos Cliente Factura ***            
            XMLWriter.WriteStartElement("sum:Contraparte")
            XMLWriter.WriteElementString("sum1:NombreRazon", fnReemplazar(vRazEmpre))
            XMLWriter.WriteElementString("sum1:NIF", vCIFEmpre)
            XMLWriter.WriteEndElement() ' sum:contraparte

            ' ***********************************************************************



            '*** OPERACION INTRACOMUNITARIA ************************
            '---- OBTENER DATOS DEL ASIENTO INTRACOMUNITARIO ----------
            Dim vReg As DataRow
            Dim vTipoOperacion As String = "B"
            Dim vClave As String = "D" 'D=DECLARANTE / R=REMITENTE
            Dim vDescripcion As String = "Compra intracomunitaria"
            Dim vDireccion As String = "Direccion operador"
            Dim vSQL As String = "select * from " & lsTablasSiconta(iAuxMovIntraSiconta).Tabla_Parseada & " WHERE N_Asiento='" & CGrid4.Text(iLinea, ColNasiento) & "'"

            vReg = lsTablasSiconta(iAuxMovIntraSiconta).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = False Then
                vTipoOperacion = vReg("TOperacion")
                vClave = vReg("COperacion")
                vDescripcion = vReg("Descripcion")
                vDireccion = vReg("domicilio")
            End If
            vReg = Nothing
            '----------------------------------------------------------

            XMLWriter.WriteStartElement("sum:OperacionIntracomunitaria")
            XMLWriter.WriteElementString("sum1:TipoOperacion", vTipoOperacion)
            XMLWriter.WriteElementString("sum1:ClaveDeclarado", vClave)
            XMLWriter.WriteElementString("sum1:EstadoMiembro", CGrid4.Text(iLinea, colPais)) 'Pais
            XMLWriter.WriteElementString("sum1:DescripcionBienes", vDescripcion) 'descripcion de bienes adquiridos
            XMLWriter.WriteElementString("sum1:DireccionOperador", vDireccion) 'direccion del operador intracomunitario
            XMLWriter.WriteEndElement() ' sum:OperacionIntracomunitaria
            ' ***********************************************************************



            ' **** Fin del Fichero. Cierre de todos los grupos abiertos ************************
            XMLWriter.WriteEndElement() 'sum:RegistroLRDetOperacionIntracomunitaria
            XMLWriter.WriteEndElement() 'sum:SuministroLRDetOperacionIntracomunitaria                        
            XMLWriter.WriteEndElement() ' Soapenv:Body
            XMLWriter.WriteEndElement() ' Soapenv:Envelope
            ' *****************************************************************************

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Function fnGenerar_Xml_ventas(ByVal iLinea As Short, pClsGrid As SicoClasesNET2013.clsGrid) As Boolean

        fnGenerar_Xml_ventas = False

        Try

            Dim sTipoFactura As String = ""
            Dim iResta As Integer = 0
            Dim sClaveRegimen As String = ""
            Dim sTipoDesgloseIni As String = ""
            Dim sTipoDesgloseFin As String = ""
            Dim sPrestacionServiciosIni As String = ""
            Dim sPrestacionServiciosFin As String = ""

            'sVersion = "0.7"


            '==================================================================================
            'TIPO FACTURA
            '   F1: Factura
            '   F2: Factura simplificada y factura sin identificación del destinatario.
            '   F3: Factura emitida en sustitución de facturas simplificadas facturadas y declaradas.
            '   F4: Asiento resumen
            '   R1: Factura rectificativa
            '   R2: Factura rectificativa (Art. 80.3)
            '   R3: Factura rectificativa (Art. 80.4)
            '   R4: Factura rectificativa (Resto)
            '   R5: Factura rectificativa en facturas simplificadas
            '==================================================================================
            If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) = "FV" Then
                If Trim(pClsGrid.Text(iLinea, colNifCli)) <> "" Then
                    sTipoFactura = "F1" ' Factura
                Else
                    sTipoFactura = "F2" 'Sin identificación del destinatario
                End If

                iResta = 1

            Else
                If Trim(pClsGrid.Text(iLinea, colNifCli)) <> "" Then
                    sTipoFactura = "R1" ' Rectificativa puede ser R1,R2,R3,R4,R5.
                Else
                    sTipoFactura = "R5" ' Rectificativa puede ser R1,R2,R3,R4,R5.
                End If

                iResta = -1
            End If
            '==================================================================================



            '* Clave Regimen Especial
            '* 01 Operación de régimen general
            '* 02 Exportación
            '* 03 Operaciones a las que se aplique el régimen especial de bienes usados, objetos de arte, antigüedades y objetos de colección
            '* 04 Régimen especial del oro de inversión
            '* 05 Régimen especial de las agencias de viajes
            '* 06 Régimen especial grupo de entidades en IVA (Nivel Avanzado)
            '* 07 Régimen especial del criterio de caja
            '* 08 Operaciones sujetas al IPSI / IGIC (Impuesto sobre la Producción, los Servicios y la Importación / Impuesto General Indirecto Canario).
            '* 09 Facturación de las prestaciones de servicios de agencias de viaje que actúan como mediadoras en nombre y por cuenta ajena (Disposición adicional cuarta del Real Decreto 1619/2012, de 30 de noviembre)
            '* 10 Cobros por cuenta de terceros de honorarios profesionales o de derechos derivados de la propiedad industrial, de autor u otros por cuenta de sus socios, asociados o colegiados efectuados por sociedades, asociaciones, colegios profesionales u otras entidades que realicen estas funciones de cobro
            '* 11 Operaciones de arrendamiento de local de negocio sujetas a retención
            '* 12 Operaciones de arrendamiento de local de negocio no sujetos a retención
            '* 13 Operaciones de arrendamiento de local de negocio sujetas y no sujetas a retención
            '* 14 Factura con IVA pendiente de devengo en certificaciones de obra cuyo destinatario sea una Administración Pública.
            '* 15 Factura con IVA pendiente de devengo en operaciones de tracto sucesivo
            '* 16 Primer semestre 2017
            '* 17 Operacion Acogida a algunos de los regimenes previstos en el Capitulo XI del Titulo IX(OSS e IOSS)

            'If pClsGrid.Text(iLinea, colPais) = "ES" Then sClaveRegimen = "01" Else sClaveRegimen = "02"
            sClaveRegimen = "01" 'siempre 01. Luego se comprueba si no es españa para el tipo de Exención

            '---- comprobar CP del cliente ------------------------- 'D3-209
            '(Si es Canarias la ClaveRegimen=08)
            Dim vRegCli As DataRow
            Dim vSQL As String = "select C_Postal,Pais,CtaIntraExtra from " & lsTablasLocalSiconta(iAuxSubSiconta).Tabla_Parseada & " where Cta='" & pClsGrid.Text(iLinea, ColCli).ToString.Split("-")(0) & "'"
            vRegCli = lsTablasLocalSiconta(iAuxSubSiconta).LeerRegistro_GetRow(vSQL)
            If IsNothing(vRegCli) = False Then
                If vRegCli("Pais") = "ES" And (vRegCli("C_Postal") & "00000").ToString.Substring(0, 2) = "35" Or (vRegCli("C_Postal") & "00000").ToString.Substring(0, 2) = "38" Then '35=Las Palmas / 38=Tenerife
                    sClaveRegimen = "08" '(Pag.199) Operaciones sujetas al IPSI / IGIC (Impuesto sobre la Producción, los Servicios y la Importación / Impuesto General Indirecto Canario).
                Else
                    If vRegCli("CtaIntraExtra") = "E" Then sClaveRegimen = "02" 'exportacion
                End If
            Else
                MsgBox("Error al generar archivo XML." & vbCrLf & vbCrLf & "No se ha encontrado la SubCuenta '" & pClsGrid.Text(iLinea, ColCli).ToString.Split("-")(0) & "'.", MsgBoxStyle.Critical)
                vRegCli = Nothing
                Exit Function
            End If
            vRegCli = Nothing
            '-------------------------------------------------------

            ' Eduardo
            '---------- Comprobar si se usa el iva del pais destino siendo intracomunitaria ---------
            If pClsGrid.Text(iLinea, colUsarIvaPais) = "S" Then
                sClaveRegimen = "17"
            End If
            '------------------

            ' *** Inicio XML ****
            XMLWriter.WriteProcessingInstruction("xml", "version=" & Chr(34) & "1.0" & Chr(34) & " encoding=” & Chr(34) & "UTF-8" & Chr(34))
            XMLWriter.WriteStartElement("soapenv:Envelope")
            XMLWriter.WriteAttributeString("xmlns:soapenv", "http://schemas.xmlsoap.org/soap/envelope/")
            XMLWriter.WriteAttributeString("xmlns:siiLR", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroLR.xsd")
            XMLWriter.WriteAttributeString("xmlns:sii", "https://www2.agenciatributaria.gob.es/static_files/common/internet/dep/aplicaciones/es/aeat/ssii/fact/ws/SuministroInformacion.xsd")
            XMLWriter.WriteStartElement("soapenv:Header")
            XMLWriter.WriteEndElement() ' soapenv:Header
            ' ***************


            XMLWriter.WriteStartElement("soapenv:Body")
            XMLWriter.WriteStartElement("siiLR:SuministroLRFacturasEmitidas")

            ' *** Cabecera Datos Titular del Fichero ****
            XMLWriter.WriteStartElement("sii:Cabecera")
            XMLWriter.WriteElementString("sii:IDVersionSii", sVersion) 'Version 
            XMLWriter.WriteStartElement("sii:Titular")
            XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(vRazEmpre)) 'Razon Social
            XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Cif Titular
            XMLWriter.WriteEndElement() ' sii:Titular
            XMLWriter.WriteElementString("sii:TipoComunicacion", "A0") ' A0 Alta. A1 Modificacion errores Registrados
            XMLWriter.WriteEndElement() ' sii:Cabcera
            ' ********************************************

            ' **** Datos Factura ****
            XMLWriter.WriteStartElement("siiLR:RegistroLRFacturasEmitidas")

            ' *** Periodo Factura ***
            If SDbl(sVersion) <= 10 Then XMLWriter.WriteStartElement("sii:PeriodoImpositivo") Else XMLWriter.WriteStartElement("sii:PeriodoLiquidacion")
            'XMLWriter.WriteElementString("sii:Ejercicio", vAnoCurso) 'Ejercicio

            Dim vPeriodoLiquidacion As strPeriodoLiquidacion
            vPeriodoLiquidacion = fnPeriodoiquidacion(pClsGrid.Text(iLinea, ColFechaFtra).ToString, pClsGrid.Text(iLinea, ColFecha).ToString)

            XMLWriter.WriteElementString("sii:Ejercicio", vPeriodoLiquidacion.Año)
            XMLWriter.WriteElementString("sii:Periodo", vPeriodoLiquidacion.Mes) 'mes
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion
            ' ****************************

            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("siiLR:IDFactura")
            XMLWriter.WriteStartElement("sii:IDEmisorFactura")
            XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Nif
            XMLWriter.WriteEndElement() ' sii:IDEmisorFactura
            XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", pClsGrid.Text(iLinea, colFra)) 'Numero factura

            XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(pClsGrid.Text(iLinea, ColFechaFtra), "/", "-")) 'Fecha
            XMLWriter.WriteEndElement() ' sii:IDFactura
            '****************************************

            '*** Datos Factura ***
            XMLWriter.WriteStartElement("siiLR:FacturaExpedida")

            XMLWriter.WriteElementString("sii:TipoFactura", sTipoFactura) ' Tipo Factura

            If pClsGrid.Text(iLinea, colFab).ToString.Substring(0, 2) <> "FV" Then ' Si es Fra Rectificativa. La hago por Diferencia.
                If Trim(pClsGrid.Text(iLinea, ColRectif)) = "" Then
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "I")
                Else
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "S")
                    XMLWriter.WriteStartElement("siiLR:FacturasRectificadas")
                    XMLWriter.WriteStartElement("sii:IDFacturaRectificada")
                    XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", pClsGrid.Text(iLinea, ColRectif))
                    XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(pClsGrid.Text(iLinea, ColFechaRec), "/", "-")) 'Fecha
                    XMLWriter.WriteEndElement() ' sii:IDFacturaRectificada
                    XMLWriter.WriteEndElement() ' sii:FacturasRectificadas

                    XMLWriter.WriteStartElement("sii:ImporteRectificacion")
                    XMLWriter.WriteElementString("sii:BaseRectificada", Replace(Format(pClsGrid.Text(iLinea, ColBaseRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRectificada", Replace(Format(pClsGrid.Text(iLinea, ColCuotaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRecargoRectificado", Replace(Format(pClsGrid.Text(iLinea, ColRecaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteEndElement() ' sii:ImporteRectificacion
                End If
                ' Si es factura Rectificativa. Puede llevar la factura a la que rectifica. Es Opcional y va aqui.
            End If

            XMLWriter.WriteElementString("sii:ClaveRegimenEspecialOTrascendencia", sClaveRegimen) ' 01 Regimen Comun
            'TextoXml.WriteLine "<sii:ImporteTotal>" & Replace(Format(CGrid.Value(iLinea, colTotal) * iResta, "#0.00"), ",", ".") & "</sii:ImporteTotal>"
            '*TextoXml.WriteLine "<sii:DescripcionOperacion>" & "" & "</sii:DescripcionOperacion>"

            '*TextoXml.WriteLine "<sii:DescripcionOperacion>" & "VENTA " & CGrid.Text(iLinea, 0) & "</sii:DescripcionOperacion>"
            XMLWriter.WriteElementString("sii:DescripcionOperacion", "Ventas")

            ' *** Datos Cliente Factura ***
            ' Si el cliente no tiene nif no lo grabamos
            If Trim(pClsGrid.Text(iLinea, colNifCli)) <> "" Then
                XMLWriter.WriteStartElement("sii:Contraparte")
                XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(pClsGrid.Text(iLinea, ColCli).ToString.Split("-")(1)))

                ' Si es de españa y el tipo es nif. Se pone este.
                If pClsGrid.Text(iLinea, colPais) = "ES" And pClsGrid.Text(iLinea, colTipoId) = "02" Then
                    XMLWriter.WriteElementString("sii:NIF", pClsGrid.Text(iLinea, colNifCli))
                Else
                    ' SIno se identifica con IdOtro
                    XMLWriter.WriteStartElement("sii:IDOtro")
                    XMLWriter.WriteElementString("sii:CodigoPais", pClsGrid.Text(iLinea, colPais))

                    'If sClaveRegimen = "02" Or pClsGrid.Text(iLinea, colPais) <> "ES" Then ' Si es Exportacion o pais distinto de españa no lleva iva y se pone idTYPE=02
                    If sClaveRegimen = "02" Then ' Si es Exportacion o pais distinto de españa no lleva iva y se pone idTYPE=04
                        XMLWriter.WriteElementString("sii:IDType", pClsGrid.Text(iLinea, colTipoId))
                    Else
                        XMLWriter.WriteElementString("sii:IDType", "02") 'D1-219
                    End If

                    XMLWriter.WriteElementString("sii:ID", pClsGrid.Text(iLinea, colPais) & pClsGrid.Text(iLinea, colNifCli))
                    XMLWriter.WriteEndElement() ' sii:IDOtro
                End If
                XMLWriter.WriteEndElement() ' sii:Contraparte
            End If
            ' ***********************************************************************

            ' *** Desglose Factura ***
            XMLWriter.WriteStartElement("sii:TipoDesglose")
            ' Si no es de españa y no es nif el tipo de desglose es por operacion de Prestacion de Servicios
            ' Si es factura o abono normal, no es nif( Extrajero) o nif empiece por N
            ' (Se añade un espacio al NIF, porque si viene vacio da error)
            If (sTipoFactura = "F1" Or sTipoFactura = "R1") And (pClsGrid.Text(iLinea, colTipoId) <> "02" Or (pClsGrid.Text(iLinea, colTipoId) = "02" And (pClsGrid.Text(iLinea, colNifCli) & " ").ToString.Substring(0, 1) = "N")) Then
                sTipoDesgloseIni = "sii:DesgloseTipoOperacion"
                sPrestacionServiciosIni = "sii:Entrega"
            Else
                sTipoDesgloseIni = "sii:DesgloseFactura"
                sPrestacionServiciosIni = ""
            End If

            XMLWriter.WriteStartElement(sTipoDesgloseIni)
            If Trim(sPrestacionServiciosIni) <> "" Then XMLWriter.WriteStartElement(sPrestacionServiciosIni)

            'If sClaveRegimen = "02" Or pClsGrid.Text(iLinea, colPais) <> "ES" Then ' Si es Exportacion o pais distinto de españa no lleva iva 'D3-209
            'If sClaveRegimen = "02" Or sClaveRegimen = "08" Or pClsGrid.Text(iLinea, colPais) <> "ES" Then ' Si es Exportacion o pais distinto de españa no lleva iva 'D3-209
            If sClaveRegimen = "02" Or sClaveRegimen = "08" Or sClaveRegimen = "17" Or pClsGrid.Text(iLinea, colPais) <> "ES" Then ' Si es Exportacion o pais distinto de españa no lleva iva 'D3-209. Eduardo Se añade intracomunitaria con iva del pais destino cod 17
                If sClaveRegimen = "08" Or sClaveRegimen = "17" Then '---- D3-209 ---------------------------- Eduardo. Añadido el cod 17
                    XMLWriter.WriteStartElement("sii:NoSujeta")
                    XMLWriter.WriteElementString("sii:ImporteTAIReglasLocalizacion", Replace(Format(pClsGrid.Value(iLinea, colBase1) + pClsGrid.Value(iLinea, colBase2) + pClsGrid.Value(iLinea, colBase3) * iResta, "#0.00"), ",", "."))
                    XMLWriter.WriteEndElement() 'sii:NoSujeta
                    '----------------------------------------
                Else
                    XMLWriter.WriteStartElement("sii:Sujeta")
                    XMLWriter.WriteStartElement("sii:Exenta")
                    XMLWriter.WriteStartElement("sii:DetalleExenta") ' Mod 14/08/2018. Ver 1.1

                    If pClsGrid.Text(iLinea, colTipoCuenta) = "I" Then 'Tipo de cuenta (I = Intracomunitaria / E = Extracomunitaria)
                        XMLWriter.WriteElementString("sii:CausaExencion", "E5") 'L9 (Pag.202)



                    Else 'E = Extracomunitaria
                        XMLWriter.WriteElementString("sii:CausaExencion", "E2") 'L9 (Pag.202)
                    End If

                    XMLWriter.WriteElementString("sii:BaseImponible", Replace(Format(pClsGrid.Value(iLinea, colBase1) + pClsGrid.Value(iLinea, colBase2) + pClsGrid.Value(iLinea, colBase3) * iResta, "#0.00"), ",", "."))
                    XMLWriter.WriteEndElement() 'sii:DetalleExenta
                    XMLWriter.WriteEndElement() 'sii:Exenta
                    XMLWriter.WriteEndElement() 'sii:Sujeta
                End If
            Else
                XMLWriter.WriteStartElement("sii:Sujeta")
                XMLWriter.WriteStartElement("sii:NoExenta")

                If pClsGrid.Text(iLinea, ColSujetoPasivo) <> "S" Then
                    XMLWriter.WriteElementString("sii:TipoNoExenta", "S1") 'S1 = No exenta- Sin inversion sujeto pasivo
                Else
                    XMLWriter.WriteElementString("sii:TipoNoExenta", "S2") 'S2 = No exenta - Con Inversion sujeto pasivo
                End If

                XMLWriter.WriteStartElement("sii:DesgloseIVA")

                ' Si la factura tiene importe 0 le grabo la linea del primer Iva con Importe 0
                If pClsGrid.Value(iLinea, colBase1) + pClsGrid.Value(iLinea, colBase2) + pClsGrid.Value(iLinea, colBase3) = 0 Then
                    sbDetalleIVA_Xml(iLinea, 1, iResta, pClsGrid, "CuotaRepercutida") ' Iva 1
                Else
                    ' *** Aquí se meten los distintos Ivas según tengan Base ***
                    If SDbl(pClsGrid.Value(iLinea, colBase1)) <> 0 Then sbDetalleIVA_Xml(iLinea, 1, iResta, pClsGrid, "CuotaRepercutida") ' Iva 1
                    If SDbl(pClsGrid.Value(iLinea, colBase2)) <> 0 Then sbDetalleIVA_Xml(iLinea, 2, iResta, pClsGrid, "CuotaRepercutida") ' Iva 2
                    If SDbl(pClsGrid.Value(iLinea, colBase3)) <> 0 Then sbDetalleIVA_Xml(iLinea, 3, iResta, pClsGrid, "CuotaRepercutida") ' Iva 3
                End If

                XMLWriter.WriteEndElement() 'sii:DesgloseIva
                XMLWriter.WriteEndElement() 'sii:NoExenta
                XMLWriter.WriteEndElement() 'sii:Sujeta
            End If


            If Trim(sPrestacionServiciosIni) <> "" Then XMLWriter.WriteEndElement() 'sii:Entrega
            XMLWriter.WriteEndElement() 'sii:DesgloseTipoOperacion/sii:DesgloseFactura

            XMLWriter.WriteEndElement() 'sii:TipoDesglose
            '*********************************************

            XMLWriter.WriteEndElement() ' siiLR:FacturaExpedida
            '*************************************************

            XMLWriter.WriteEndElement() ' siiLR:RegistroLRFacturasEmitidas
            ' ****************************************************************************************


            ' **** Fin del Fichero. Cierre de todos los grupos abiertos ******************************
            XMLWriter.WriteEndElement() ' siiLR:SuministroLRFacturasEmitidas
            XMLWriter.WriteEndElement() ' Soapenv:Body
            XMLWriter.WriteEndElement() ' Soapenv:Envelope
            ' ****************************************************************************************

            fnGenerar_Xml_ventas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try


    End Function

    Private Sub sbGrabar_Envio_FraAEAT(ByVal iLinea As Integer, ByVal clsGrid As SicoClasesNET2013.clsGrid, ByVal vAñoFtra As String, Optional ByVal sEstado As Boolean = False)

        Dim vTabla

        Dim vRegFra As DataRow
        Dim vSQL As String = ""
        Dim vIndiFic As Short

        If clsGrid.Text(iLinea, colAñoTablaMovi) <> vAnoCurso Then
            vIndiFic = iFacAeat1
        Else
            vIndiFic = iFacAeat
        End If


        Try
            vTabla = clsGrid.Text(iLinea, ColCli).ToString.Split("-")
            vSQL = "SELECT * FROM " & lsTablas(iFacAeat).Tabla_Parseada & " WHERE Tipo_Ftra='" & clsGrid.Text(iLinea, colFab) & "' AND Numero_Ftra='" & clsGrid.Text(iLinea, colFra) & "' AND Cliente='" & vTabla(0) & "'"

            vRegFra = lsTablas(iFacAeat).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegFra) Then

                vSQL = "UPDATE " & lsTablas(iFacAeat).Tabla_Parseada & " SET Enviada='" & sEstado & "', Fecha_Envio=" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & ", Hora_Envio='" & Format(Now, "HH:mm") & "'"
                vSQL = vSQL & " WHERE Tipo_Ftra='" & clsGrid.Text(iLinea, colFab) & "' AND Numero_Ftra='" & clsGrid.Text(iLinea, colFra) & "' AND Cliente='" & vTabla(0) & "'"

                If lsTablas(iFacAeat).Ejecuta_SQL_Conexion(vSQL) = False Then
                    MsgBox("Error al actualizar línea: " & lsTablas(iFacAeat).ErrorMsg, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(iFacAeat), Name, "[Tabla=" & lsTablas(iFacAeat).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try

    End Sub

    Private Sub sbGrabar_Estado_FraAEAT(ByVal iLinea As Integer, ByVal clsGrid As SicoClasesNET2013.clsGrid, vAñoFtra As String, Optional ByVal sEstado As Boolean = False)

        Dim vTabla

        Dim vRegFra As DataRow
        Dim vSQL As String = ""
        Dim vIndiFic As Short

        If clsGrid.Text(iLinea, colAñoTablaMovi) <> vAnoCurso Then
            vIndiFic = iFacAeat1
        Else
            vIndiFic = iFacAeat
        End If



        Try
            vTabla = clsGrid.Text(iLinea, ColCli).ToString.Split("-")
            vSQL = "SELECT * FROM " & lsTablas(iFacAeat).Tabla_Parseada & " WHERE Tipo_Ftra='" & clsGrid.Text(iLinea, colFab) & "' AND Numero_Ftra='" & clsGrid.Text(iLinea, colFra) & "' AND Cliente='" & vTabla(0) & "'"

            vRegFra = lsTablas(iFacAeat).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegFra) Then
                vSQL = "UPDATE " & lsTablas(iFacAeat).Tabla_Parseada & " SET Aceptada='" & sEstado & "', Fecha_Aceptada=" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & ", Hora_Aceptada='" & Format(Now, "HH:mm") & "'"
                vSQL = vSQL & " WHERE Tipo_Ftra='" & clsGrid.Text(iLinea, colFab) & "' AND Numero_Ftra='" & clsGrid.Text(iLinea, colFra) & "' AND Cliente='" & vTabla(0) & "'"

                If lsTablas(iFacAeat).Ejecuta_SQL_Conexion(vSQL) = False Then
                    MsgBox("Error al actualizar línea: " & lsTablas(iFacAeat).ErrorMsg, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(iFacAeat), Name, "[Tabla=" & lsTablas(iFacAeat).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Else
                    If sEstado = True Then
                        '====================================================================================
                        'GRABAR EL PERIODO EN SICONTA
                        '====================================================================================                        
                        Dim vPeriodoLiquidacion As strPeriodoLiquidacion
                        vPeriodoLiquidacion = fnPeriodoiquidacion(clsGrid.Text(iLinea, ColFechaFtra).ToString, clsGrid.Text(iLinea, ColFecha).ToString)

                        Dim vTablaUPDATE As String = "[" & vCodEmpre & clsGrid.Text(iLinea, colAñoTablaMovi) & fnQuitarEmpresaAñoTabla(lsTablasSiconta(iMoviSiconta).Tabla) & "]"
                        If fnExisteTablaSiconta(vTablaUPDATE) = True Then
                            vSQL = "UPDATE " & vTablaUPDATE & " SET Periodo_Sii='" & vPeriodoLiquidacion.Año & vPeriodoLiquidacion.Mes & "' WHERE N_asiento='" & clsGrid.Text(iLinea, ColNasiento) & "'"
                            If lsTablasSiconta(iMoviSiconta).Ejecuta_SQL_Conexion(vSQL) = False Then
                                sbERRORES(lsTablasSiconta(iMoviSiconta), Name, "[Tabla=" & vTablaSiconta & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                MsgBox("Error al grabar el periodo en Siconta." & vbCrLf & vbCrLf & lsTablasSiconta(iMoviSiconta).ErrorMsg, MsgBoxStyle.Critical)
                            Else
                                sbGrabarAccionUsuario(Name, "Factura enviada correctamente a SII", vCodOper, "[NAsiento=" & clsGrid.Text(iLinea, ColNasiento) & "][Periodo_Sii=" & vPeriodoLiquidacion.Año & vPeriodoLiquidacion.Mes & "] [vSQL=" & vSQL & "]")
                            End If
                        Else
                            MsgBox("Error al grabar el periodo en Siconta." & vbCrLf & vbCrLf & "La tabla " & vTablaUPDATE & " no existe.", MsgBoxStyle.Critical)
                        End If
                        '====================================================================================
                    End If
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try

    End Sub

    Private Sub sbGrabar_Fichero_FrasAEAT(ByVal vTipoFra As String, ByVal vNumeroFtra As String, ByVal vFechaFtra As String, ByVal vCliente As String, ByVal vNomcli As String, ByVal vEnviada As Integer, ByVal vFechaEnvio As String, ByVal vHoraEnvio As String, ByVal vAceptada As Integer, ByVal vFechaAceptada As String, ByVal vHoraAceptada As String, ByVal vDocuRectificativa As String, ByVal vFechaRecti As String, ByVal vBaseRecti As Double, vCuotaRecti As Double, ByVal vRecRecti As Double, VañoFtra As String)

        Dim vRegFra As DataRow
        Dim vSQL As String = ""
        Dim vIndiFic As Short

        If VañoFtra <> vAnoCurso Then
            vIndiFic = iFacAeat1
        Else
            vIndiFic = iFacAeat
        End If

        Try

            vSQL = "SELECT * FROM " & lsTablas(iFacAeat).Tabla_Parseada & " WHERE Tipo_Ftra='" & vTipoFra & "' AND Numero_Ftra='" & vNumeroFtra & "' AND Cliente='" & vCliente & "'"

            vRegFra = lsTablas(iFacAeat).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegFra) Then
                vSQL = "UPDATE " & lsTablas(iFacAeat).Tabla_Parseada & " SET Enviada=" & vEnviada & ", Fecha_Envio=" & vFechaEnvio & ", Hora_Envio='" & vHoraEnvio & "',Aceptada=" & vAceptada & ",Fecha_Aceptada=" & vFechaAceptada & ",Hora_Aceptada='" & vHoraAceptada & "'"
                vSQL = vSQL & ",Documento_Rectificativa='" & vDocuRectificativa & "', Fecha_Rectificativa=" & fnValidaFecha(vFechaRecti, SentidoFecha.F_Grabar) & ",Base_Rectificativa=" & vBaseRecti & ",Cuota_Rectificativa=" & vCuotaRecti & ",Recargo_Rectificativa=" & vRecRecti
                vSQL = vSQL & " WHERE Tipo_Ftra='" & vTipoFra & "' AND Numero_Ftra='" & vNumeroFtra & "' AND Cliente='" & vCliente & "'"

                If lsTablas(iFacAeat).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iFacAeat), Name, "[Tabla=" & lsTablas(iFacAeat).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al actualizar línea: " & lsTablas(iFacAeat).ErrorMsg, MsgBoxStyle.Critical)
                Else
                    sbGrabarAccionUsuario(Me.Name, "Archivo XML generada para envio SII.", vCodOper, "[Tipo_Ftra=" & vTipoFra & "][Numero_Ftra=" & vNumeroFtra & "][Cliente=" & vCliente & "]")
                End If
            Else
                vSQL = "INSERT INTO " & lsTablas(iFacAeat).Tabla_Parseada & " (Tipo_Ftra," &
                                                                               "Numero_Ftra," &
                                                                               "Fecha_Ftra," &
                                                                               "Cliente," &
                                                                               "Nombre," &
                                                                               "Enviada," &
                                                                               "Fecha_Envio," &
                                                                               "Hora_Envio," &
                                                                               "Aceptada," &
                                                                               "Fecha_Aceptada," &
                                                                               "Hora_Aceptada," &
                                                                               "Documento_Rectificativa," &
                                                                               "Fecha_Rectificativa," &
                                                                               "Base_Rectificativa," &
                                                                               "Cuota_Rectificativa," &
                                                                               "Recargo_Rectificativa," &
                                                                               "Extension_Fichero)" &
                                                                      " VALUES('" & vTipoFra & "'," & 'Facv
                                                                              "'" & vNumeroFtra & "'," & 'Numero Fra
                                                                              "'" & fnValidaFecha(vFechaFtra, SentidoFecha.F_Grabar) & "'," & 'Fecha Fra
                                                                              "'" & vCliente & "'," & 'Cliente
                                                                              "'" & vNomcli & "'," & 'Nombre
                                                                                vEnviada & "," & 'Enviada
                                                                               "'" & fnValidaFecha(vFechaEnvio, SentidoFecha.F_Grabar) & "'," & 'Fecha Envio
                                                                               "'" & vHoraEnvio & "'," & 'Hora Envio
                                                                                vAceptada & "," & 'Aceptada
                                                                               "'" & fnValidaFecha(vFechaAceptada, SentidoFecha.F_Grabar) & "'," & 'Fecha Aceptada
                                                                               "'" & vHoraAceptada & "'," & 'Hora Aceptada
                                                                               "'" & vDocuRectificativa & "'," & 'Documento Recti
                                                                               "'" & fnValidaFecha(vFechaRecti, SentidoFecha.F_Grabar) & "'," & 'Fecha Rectificada
                                                                                vBaseRecti & "," & 'Base Recti
                                                                                vCuotaRecti & "," & 'Cuota Recti
                                                                                vRecRecti & "," & 'Recargo Recti
                                                                              "'XML')" 'Extension
                If lsTablas(iFacAeat).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iFacAeat), Name, "[Tabla=" & lsTablas(iFacAeat).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    MsgBox("Error al grabar Factura AEAT.", MsgBoxStyle.Critical)
                    Exit Sub
                Else
                    sbGrabarAccionUsuario(Me.Name, "Archivo XML generada para envio SII.", vCodOper, "[Tipo_Ftra=" & vTipoFra & "][Numero_Ftra=" & vNumeroFtra & "][Cliente=" & vCliente & "]")
                End If

            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer_Facturas_Ventas(bSoloErroneos As Boolean, pExtranjero As Boolean)

        Dim dTotalFra As Double = 0
        Dim vSQL As String = ""

        'Panel.Enabled = False
        'Botonera.ENABLED = False

        Dim clsGrid As SicoClasesNET2013.clsGrid = Nothing
        Dim pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic = Nothing


        If pExtranjero = True Then
            clsGrid = CGrid3
            pGrid = Grid3
            'Tab.SelectTab(1)
            'Application.DoEvents()
            'PanelPantalla.Texto = "Facturas de ventas extranjero"
            'PanelPantalla.Texto_SimilForm = "Leyendo facturas extranjero"
            'PanelPantalla.AutoCentrado = True
            'Application.DoEvents()
        Else
            clsGrid = CGrid
            pGrid = Grid
            'Tab.SelectTab(0)
            'Application.DoEvents()
            'PanelPantalla.Texto = "Facturas de Ventas"
            'PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
            'PanelPantalla.AutoCentrado = True
            'Application.DoEvents()
        End If

        clsGrid.Borra_Grid()

        pGrid.ScrollBars = ScrollBars.None
        pGrid.EndUpdate()
        pGrid.Rows = 1000000
        pGrid.BeginUpdate()


        'Tab.SelectTab(0)
        'Application.DoEvents()
        'PanelPantalla.Texto = "Facturas de Ventas"
        'PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
        'PanelPantalla.AutoCentrado = True
        'Application.DoEvents()


        pnFrasLeidas.Text = ""

        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = "Fecha_Asiento>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Asiento<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"


        For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
            vTablaSiconta = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablasSiconta(iMoviSiconta).Tabla) & "]"

            Dim vTablaCab As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(Icab).Tabla) & "]"
            Dim vTablaFacAEAT As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iFacAeat).Tabla) & "]"
            Dim vTablaResu As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(IResu).Tabla) & "]"

            Dim vSQLNombreCli As String = "isnull((Select top 1 RazonSocial from " & sqlConexion.Database & ".dbo." & vTablaCab & " where Factura=SUBSTRING(m.Documento+' ',1,1) AND serieFac=SUBSTRING(m.Documento+'     ',2,3) and NFactura=SUBSTRING(m.Documento+'              ',8,6)),'') As RazonCli”
            Dim vSQLNIFCli As String = "isnull((Select top 1 NIF from " & sqlConexion.Database & ".dbo." & vTablaCab & " where Factura=SUBSTRING(m.Documento+' ',1,1) AND serieFac=SUBSTRING(m.Documento+'     ',2,3) and NFactura=SUBSTRING(m.Documento+'              ',8,6)),'') As NIFCli”
            Dim vSQLPaisCli As String = "isnull((Select Pais from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'')”
            Dim vSQLCtaInmueble As String = "isnull((Select Cta_Arrendamiento from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As CtaInmueble”
            Dim vSQLTipoCuenta As String = "isnull((Select CtaIntraExtra from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As TipoCuenta”

            Dim vSQLClientaAeat As String = "isnull((Select Cliente from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As CodCliAeat”
            Dim vSQLEnviadaAeat As String = "isnull((Select Enviada from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As EnviadaAeat”
            Dim vSQLAceptadaAeat As String = "isnull((Select Aceptada from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As AceptadaAeat”
            Dim vSQLFtraRectificativa As String = "isnull((Select Documento_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab And Numero_ftra=m.Documento And Cliente=m.Sub_Cta),'') As FtraRectificactiva”
            Dim vSQLFechaFtraRecitificativa As String = "isnull((Select Fecha_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As FechaRectificativa”
            Dim vSQLBaseFtraRecitificativa As String = "isnull((Select Base_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As BaseRectificativa”
            Dim vSQLCuotaFtraRecitificativa As String = "isnull((Select Cuota_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As CuotaRectificativa”
            Dim vSQLrecargoFtraRecitificativa As String = "isnull((Select Recargo_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As RecargoRectificativa”

            '---- incluirlas en la sentencia SQL cuando se añadan los campos a la tabla --------------------- #eate#
            Dim vSQLImportePorceReteAbono = "isnull((select PorceRet from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc='A' and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'0') as PorceReteAbono”
            Dim vSQLImporteReteAbono = "isnull((select ImporteRet from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc='A' and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'0') as ImporteReteAbono”
            Dim vSQLSujetoPasivoAbono = "isnull((select SujetoPasivo from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc='A' and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'') as SujetoPasivoAbono”
            Dim vSQLImportePorceReteFtra = "isnull((select PorceRet from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc='F' and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'0') as PorceReteFtra”
            Dim vSQLSujetoPasivoFtra = "isnull((select SujetoPasivo from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc='F' and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'') as SujetoPasivoFtra”
            '------------------------------------------------------------------------------------------------
            Dim vSQLImporteReteFtra = "isnull((select ImporteRet from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc='F' and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'0') as ImporteReteFtra”

            ' Eduardo nuevo por tema de Iva
            Dim vSQLUsarIvaPais = "isnull((select UsarIvaPais from " & sqlConexion.Database & ".dbo." & vTablaResu & " where TipoDoc=SUBSTRING(m.Documento+' ',1,1) and serie=SUBSTRING(m.Documento,2,3) and numero=SUBSTRING(m.Documento,8,6)),'false') as UsarIvaPais”

            'vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & "," & vSQLImporteReteFtra & ", * FROM " & lsTablasSiconta(iAuxMovSiconta).Tabla_Parseada & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FV' or Fab='AV') ORDER BY Fecha_Asiento"

            Dim vFiltroExtranjero As String = vSQLPaisCli & "='ES'"
            If pExtranjero = True Then vFiltroExtranjero = vSQLPaisCli & "<>'ES'"

            If fnExisteTablaSiconta(vTablaSiconta) = True And fnExisteTabla(vTablaResu) = True Then 'Comprobar si existe la tabla
                vSQL = "SELECT " & vSQLNombreCli & "," & vSQLNIFCli & "," & vSQLPaisCli & " as Pais," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & "," & vSQLImporteReteFtra & "," & vSQLImporteReteAbono & "," & vSQLImportePorceReteFtra & "," & vSQLImportePorceReteAbono & "," & vSQLSujetoPasivoFtra & "," & vSQLSujetoPasivoAbono & "," & vSQLTipoCuenta & "," & vSQLUsarIvaPais & ", * FROM " & vTablaSiconta & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FV' or Fab='AV') AND " & vFiltroExtranjero & " ORDER BY Fecha_Asiento,N_Asiento"

                Try
                    lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cargar(vSQL)
                    If IsNothing(lsTablasLocalSiconta(iAuxMovSiconta).Lector) = False Then
                        Do Until lsTablasLocalSiconta(iAuxMovSiconta).Lector.Read = False

                            vLineaGrid = vLineaGrid + 1

                            pGrid(vLineaGrid, colFab) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fab")
                            'pGrid(vLineaGrid, colFra) = Replace(lsTablasSiconta(iMoviSiconta).Lector("Documento"), "/", "-")
                            pGrid(vLineaGrid, colFra) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Documento")
                            pGrid(vLineaGrid, ColFecha) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Asiento").ToString, SentidoFecha.F_Leer)

                            '---- comprobar si e cliente es 'PLATAFORMA' (para mostrar Nombre de cabecera o nombre de cliente) ------------
                            Dim vReg As DataRow
                            Dim vDesCli As String = lsTablasLocalSiconta(iAuxMovSiconta).Lector("RazonCli")
                            Dim vNIFCli As String = lsTablasLocalSiconta(iAuxMovSiconta).Lector("NifCli")
                            Dim vSQLCli As String = ""

                            vSQLCli = "select RazonSocial,nif, Plataforma from " & lsTablas(iCli).Tabla_Parseada & " where CtaContable='" & lsTablasLocalSiconta(iAuxMovSiconta).Lector("Sub_Cta") & "' and codigo=facturarA"
                            vReg = lsTablas(iCli).LeerRegistro_GetRow(vSQLCli)
                            If IsNothing(vReg) = False Then
                                If vReg("plataforma") = False Then
                                    vDesCli = vReg("RazonSocial")
                                    vNIFCli = vReg("NIF")
                                End If
                            End If
                            vReg = Nothing
                            '-------------------------------------------------------------------------------------------------------------

                            pGrid(vLineaGrid, ColCli) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Sub_Cta") & "-" & vDesCli
                            pGrid(vLineaGrid, colNifCli) = vNIFCli
                            pGrid(vLineaGrid, ColRectif) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("FtraRectificactiva")

                            '---- Si es un abono y no tiene nada hay que leer de la cabecera de albaranes para sacar el numero de la factura rectificativa y añadirlo al fichero de facturas AEAT ------ #eate#
                            '#aki#

                            '---------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                            clsGrid.Text(vLineaGrid, colEnvi) = "2"
                            clsGrid.Text(vLineaGrid, colAcep) = "2"
                            clsGrid.Text(vLineaGrid, colSel) = "0"


                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("CodCliAeat") <> "" Then
                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("EnviadaAeat") = True Then
                                    clsGrid.Text(vLineaGrid, colEnvi) = "1"
                                Else
                                    clsGrid.Text(vLineaGrid, colEnvi) = "3"
                                End If

                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("AceptadaAeat") = True Then
                                    clsGrid.Text(vLineaGrid, colAcep) = "1"
                                    clsGrid.Text(vLineaGrid, colSel) = "2"
                                Else
                                    clsGrid.Text(vLineaGrid, colAcep) = "3"
                                End If
                            End If


                            pGrid(vLineaGrid, ColFechaRec) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("FechaRectificativa"), SentidoFecha.F_Leer)
                            pGrid(vLineaGrid, ColBaseRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("BaseRectificativa")
                            pGrid(vLineaGrid, ColBaseRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("CuotaRectificativa")
                            pGrid(vLineaGrid, ColRecaRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("RecargoRectificativa")


                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais") <> "" Then
                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais") = "ES" Then
                                    pGrid(vLineaGrid, colPais) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais")
                                    pGrid(vLineaGrid, colTipoId) = "02"
                                Else
                                    pGrid(vLineaGrid, colPais) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais")
                                    pGrid(vLineaGrid, colTipoId) = "04"
                                End If
                            Else
                                pGrid(vLineaGrid, colPais) = "ES"
                                pGrid(vLineaGrid, colTipoId) = "02"
                            End If


                            pGrid(vLineaGrid, colInmueble) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("CtaInmueble")

                            ' leo las Lineas del Asiento
                            sBLeer_Lineas_asiento(lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento"))


                            Dim vPos As Integer = 0

                            Try
                                For I As Integer = 0 To UBound(CodigoIva)
                                    If CodigoIva(I, 0) <> 0 Then
                                        Select Case vPos
                                            Case 0
                                                pGrid(vLineaGrid, colBase1) = CodigoIva(I, 1)
                                                pGrid(vLineaGrid, colIva1) = CodigoIva(I, 2)
                                                pGrid(vLineaGrid, colImpIva1) = CodigoIva(I, 4)
                                                pGrid(vLineaGrid, colRec1) = CodigoIva(I, 7)
                                                pGrid(vLineaGrid, colImpRec1) = CodigoIva(I, 6)
                                                vPos = vPos + 1
                                            Case 1
                                                pGrid(vLineaGrid, colBase2) = CodigoIva(I, 1)
                                                pGrid(vLineaGrid, colIva2) = CodigoIva(I, 2)
                                                pGrid(vLineaGrid, colImpIva2) = CodigoIva(I, 4)
                                                pGrid(vLineaGrid, colRec2) = CodigoIva(I, 7)
                                                pGrid(vLineaGrid, colImpRec2) = CodigoIva(I, 6)
                                                vPos = vPos + 1
                                            Case 2
                                                pGrid(vLineaGrid, colBase3) = CodigoIva(I, 1)
                                                pGrid(vLineaGrid, colIva3) = CodigoIva(I, 2)
                                                pGrid(vLineaGrid, colImpIva3) = CodigoIva(I, 4)
                                                pGrid(vLineaGrid, colRec3) = CodigoIva(I, 7)
                                                pGrid(vLineaGrid, colImpRec3) = CodigoIva(I, 6)
                                                vPos = vPos + 1
                                        End Select
                                    End If
                                Next I
                            Catch ex As Exception
                                sbOnERROR(Name, ex.Message, "[Cargando IVAS de asiento=[" & lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento") & "] - " & ex.ToString)
                            End Try

                            pGrid(vLineaGrid, colSup) = 0
                            pGrid(vLineaGrid, colReten) = 0
                            pGrid(vLineaGrid, colImpReten) = 0
                            pGrid(vLineaGrid, ColSujetoPasivo) = ""

                            '---- descomentar cuando se incluya en las tablas -------------------------------------------------- #eate#
                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fab") = "FV" Then
                                pGrid(vLineaGrid, colReten) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("PorceReteFtra") '0 'lsTablasLOCALSiconta(iAuxMovSiconta).Lector("PorceReteFtra")
                                pGrid(vLineaGrid, colImpReten) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("ImporteReteFtra")
                                pGrid(vLineaGrid, ColSujetoPasivo) = fnGrabarCheck(lsTablasLocalSiconta(iAuxMovSiconta).Lector("SujetoPasivoFtra")) '"" 'lsTablasLOCALSiconta(iAuxMovSiconta).Lector("SujetoPasivoFtra")
                            Else
                                pGrid(vLineaGrid, colReten) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("PorceReteAbono") '0 'lsTablasSiconta(iAuxMovSiconta).Lector("PorceReteAbono")
                                pGrid(vLineaGrid, colImpReten) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("ImporteReteAbono") '0 'lsTablasSiconta(iAuxMovSiconta).Lector("ImporteReteAbono")
                                pGrid(vLineaGrid, ColSujetoPasivo) = fnGrabarCheck(lsTablasLocalSiconta(iAuxMovSiconta).Lector("SujetoPasivoAbono")) '"" 'lsTablasSiconta(iAuxMovSiconta).Lector("SujetoPasivoAbono")
                            End If
                            '--------------------------------------------------------------------------------------------------------

                            pGrid(vLineaGrid, colTotal) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Importe")
                            pGrid(vLineaGrid, ColFechaFtra) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Factura"), SentidoFecha.F_Leer)
                            pGrid(vLineaGrid, colCodErr) = ""
                            pGrid(vLineaGrid, colDesErr) = ""
                            pGrid(vLineaGrid, ColNasiento) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento")
                            pGrid(vLineaGrid, colTipoCuenta) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("TipoCuenta") '"" / I = Intracomunitaria / E = Extracomunitaria
                            pGrid(vLineaGrid, colAñoTablaMovi) = a 'Año tabla movimientos Siconta
                            pGrid(vLineaGrid, colUsarIvaPais) = "" 'Indica si se usa el iva del pais destino en ventas intracomunitarias
                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("UsarIvaPais") Then
                                pGrid(vLineaGrid, colUsarIvaPais) = "S" 'Indica si se usa el iva del pais destino en ventas intracomunitarias
                            End If
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                End Try
            End If
        Next



        pGrid.EndUpdate()

        pGrid.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If pGrid.Rows > clsGrid.NumLineas Then
            pGrid.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Application.DoEvents()

        lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cerrar()

        If pGrid.Rows > 1 Then sbListar_FicherosRespuesta(1, clsGrid)

        'PanelPantalla.Left = -1000000


    End Sub

    Private Sub sbLeer_Facturas_Compras(pSoloErroneos As Boolean, pIntracomunitarias As Boolean)

        Dim dTotalFra As Double = 0
        Dim vSQL As String = ""
        Dim clsGrid As SicoClasesNET2013.clsGrid = Nothing
        Dim pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic = Nothing


        If pIntracomunitarias = True Then
            clsGrid = CGrid4
            pGrid = Grid4

            'Tab.SelectTab(3)
            'Application.DoEvents()
            'PanelPantalla.Texto = "Facturas de compras intracomunitarias"
            'PanelPantalla.Texto_SimilForm = "Leyendo facturas de compras intracomunitarias"
            'Application.DoEvents()
        Else
            clsGrid = CGrid1
            pGrid = Grid1

            'Tab.SelectTab(2)
            'Application.DoEvents()
            'PanelPantalla.Texto = "Facturas de Compras"
            'PanelPantalla.Texto_SimilForm = "Leyendo Facturas de compras"
            'Application.DoEvents()
        End If


        'Panel.Enabled = False
        'Botonera.ENABLED = False

        clsGrid.Borra_Grid()

        pGrid.ScrollBars = ScrollBars.None
        pGrid.EndUpdate()
        pGrid.Rows = 1000000
        pGrid.BeginUpdate()


        'Tab.SelectTab(1)
        'Application.DoEvents()
        'PanelPantalla.Texto = "Facturas de Compras"
        'PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
        'Application.DoEvents()

        'PanelPantalla.AutoCentrado = True

        pnFrasLeidas.Text = ""

        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = "Fecha_Asiento>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Asiento<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"



        For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
            vTablaSiconta = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablasSiconta(iMoviSiconta).Tabla) & "]"

            Dim vTablaFacAEAT As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iFacAeat).Tabla) & "]"

            Dim vSQLNOmbreCli As String = "isnull((Select Razon_Social from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As NomComercialcli”
            Dim vSQLPaisCli As String = "isnull((Select Pais from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As Pais”
            Dim vSQLTipoCuenta As String = "isnull((Select CtaIntraExtra from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As TipoCuenta”
            Dim vSQLCtaInmueble As String = "isnull((Select Cta_Arrendamiento from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As CtaInmueble”
            Dim vSQLClientaAeat As String = "isnull((Select Cliente from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As CodCliAeat”
            Dim vSQLEnviadaAeat As String = "isnull((Select Enviada from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As EnviadaAeat”
            Dim vSQLAceptadaAeat As String = "isnull((Select Aceptada from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As AceptadaAeat”
            Dim vSQLFtraRectificativa As String = "isnull((Select Documento_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab And Numero_ftra=m.Documento And Cliente=m.Sub_Cta),'') As FtraRectificactiva”
            Dim vSQLFechaFtraRecitificativa As String = "isnull((Select Fecha_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As FechaRectificativa”
            Dim vSQLBaseFtraRecitificativa As String = "isnull((Select Base_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As BaseRectificativa”
            Dim vSQLCuotaFtraRecitificativa As String = "isnull((Select Cuota_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As CuotaRectificativa”
            Dim vSQLrecargoFtraRecitificativa As String = "isnull((Select Recargo_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As RecargoRectificativa”

            Dim vFiltroIntracomunitaria As String = ""

            If pIntracomunitarias = True Then
                vFiltroIntracomunitaria = "(Fab='FI' or Fab='AI' or Fab='FO' or Fab='AO')"
            Else
                vFiltroIntracomunitaria = "(Fab='FC' or Fab='AC')"
            End If

            If fnExisteTablaSiconta(vTablaSiconta) = True And fnExisteTabla(vTablaFacAEAT) = True Then 'Comprobar si existe la tabla
                'vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & ", * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FC' or Fab='AC' or Fab='FD' or Fab='AD' or Fab='FE' or Fab='AE' or Fab='FI' or Fab='AI') ORDER BY Fecha_Asiento"
                vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & "," & vSQLTipoCuenta & ", * FROM " & vTablaSiconta & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND " & vFiltroIntracomunitaria & " ORDER BY Fecha_Asiento,N_asiento"

                Try
                    lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cargar(vSQL)
                    If IsNothing(lsTablasLocalSiconta(iAuxMovSiconta).Lector) = False Then
                        Do Until lsTablasLocalSiconta(iAuxMovSiconta).Lector.Read = False

                            vLineaGrid = vLineaGrid + 1
                            pGrid(vLineaGrid, colFab) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fab")
                            pGrid(vLineaGrid, colFra) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Documento")
                            pGrid(vLineaGrid, ColFecha) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Asiento").ToString, SentidoFecha.F_Leer)
                            pGrid(vLineaGrid, ColCli) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Sub_Cta") & "-" & lsTablasLocalSiconta(iAuxMovSiconta).Lector("NomComercialcli")
                            pGrid(vLineaGrid, ColRectif) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("FtraRectificactiva")

                            clsGrid.Text(vLineaGrid, colEnvi) = "2"
                            clsGrid.Text(vLineaGrid, colAcep) = "2"
                            clsGrid.Text(vLineaGrid, colSel) = "0"

                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("CodCliAeat") <> "" Then
                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("EnviadaAeat") = True Then
                                    clsGrid.Text(vLineaGrid, colEnvi) = "1"
                                ElseIf lsTablasLocalSiconta(iAuxMovSiconta).Lector("EnviadaAeat") = False Then
                                    clsGrid.Text(vLineaGrid, colEnvi) = "3"
                                End If

                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("AceptadaAeat") = True Then
                                    clsGrid.Text(vLineaGrid, colAcep) = "1"
                                    clsGrid.Text(vLineaGrid, colSel) = "2"
                                ElseIf lsTablasLocalSiconta(iAuxMovSiconta).Lector("AceptadaAeat") = False Then
                                    clsGrid.Text(vLineaGrid, colAcep) = "3"
                                End If
                            End If


                            pGrid(vLineaGrid, ColFechaRec) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("FechaRectificativa"), SentidoFecha.F_Leer)
                            pGrid(vLineaGrid, ColBaseRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("BaseRectificativa")
                            pGrid(vLineaGrid, ColBaseRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("CuotaRectificativa")
                            pGrid(vLineaGrid, ColRecaRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("RecargoRectificativa")

                            pGrid(vLineaGrid, colNifCli) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Nif")

                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais") <> "" Then
                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais") = "ES" Then
                                    pGrid(vLineaGrid, colPais) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais")
                                    pGrid(vLineaGrid, colTipoId) = "02"
                                Else
                                    pGrid(vLineaGrid, colPais) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais")
                                    If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Nif").ToString.Length < 5 Then 'D2-210
                                        pGrid(vLineaGrid, colTipoId) = "07"
                                    Else
                                        '---- D1-217 -------------------------------------
                                        'pGrid(vLineaGrid, colTipoId) = "04" 
                                        If pGrid(vLineaGrid, colFab) = "FI" Or pGrid(vLineaGrid, colFab) = "FO" Then
                                            pGrid(vLineaGrid, colTipoId) = "02"
                                        Else
                                            pGrid(vLineaGrid, colTipoId) = "04"
                                        End If
                                        '-------------------------------------------------
                                    End If
                                End If
                            Else
                                pGrid(vLineaGrid, colPais) = "ES"
                                pGrid(vLineaGrid, colTipoId) = "02"
                            End If

                            pGrid(vLineaGrid, colInmueble) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("CtaInmueble")

                            ' leo las Lineas del Asiento
                            sBLeer_Lineas_asiento(lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento"))

                            Dim vPos As Integer = 0

                            For I As Integer = 0 To UBound(CodigoIva)
                                If CodigoIva(I, 0) <> 0 Then
                                    Select Case vPos
                                        Case 0
                                            pGrid(vLineaGrid, colBase1) = CodigoIva(I, 1)
                                            pGrid(vLineaGrid, colIva1) = CodigoIva(I, 2)
                                            pGrid(vLineaGrid, colImpIva1) = CodigoIva(I, 4)
                                            pGrid(vLineaGrid, colRec1) = CodigoIva(I, 7)
                                            pGrid(vLineaGrid, colImpRec1) = CodigoIva(I, 6)
                                            vPos = vPos + 1
                                        Case 1
                                            pGrid(vLineaGrid, colBase2) = CodigoIva(I, 1)
                                            pGrid(vLineaGrid, colIva2) = CodigoIva(I, 2)
                                            pGrid(vLineaGrid, colImpIva2) = CodigoIva(I, 4)
                                            pGrid(vLineaGrid, colRec2) = CodigoIva(I, 7)
                                            pGrid(vLineaGrid, colImpRec2) = CodigoIva(I, 6)
                                            vPos = vPos + 1
                                        Case 2
                                            pGrid(vLineaGrid, colBase3) = CodigoIva(I, 1)
                                            pGrid(vLineaGrid, colIva3) = CodigoIva(I, 2)
                                            pGrid(vLineaGrid, colImpIva3) = CodigoIva(I, 4)
                                            pGrid(vLineaGrid, colRec3) = CodigoIva(I, 7)
                                            pGrid(vLineaGrid, colImpRec3) = CodigoIva(I, 6)
                                            vPos = vPos + 1
                                    End Select
                                End If
                            Next I

                            pGrid(vLineaGrid, colSup) = 0
                            pGrid(vLineaGrid, colReten) = 0
                            pGrid(vLineaGrid, colImpReten) = 0

                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fab") = "FD" Or lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fab") = "AD" Then
                                pGrid(vLineaGrid, ColSujetoPasivo) = "S"
                            Else
                                pGrid(vLineaGrid, ColSujetoPasivo) = ""
                            End If

                            pGrid(vLineaGrid, colTotal) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Importe")
                            pGrid(vLineaGrid, ColFechaFtra) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Factura").ToString, SentidoFecha.F_Leer)
                            pGrid(vLineaGrid, colCodErr) = ""
                            pGrid(vLineaGrid, colDesErr) = ""
                            pGrid(vLineaGrid, ColNasiento) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento")
                            pGrid(vLineaGrid, colTipoCuenta) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("TipoCuenta") ' "" / I = Intracomunitaria / E = Extracomunitaria
                            pGrid(vLineaGrid, colAñoTablaMovi) = a ' año tabla movimientos Siconta
                            pGrid(vLineaGrid, colUsarIvaPais) = "" ' Indca si usa iva pais ventas intracomunitarias
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                End Try
            End If
        Next



        pGrid.EndUpdate()


        pGrid.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If pGrid.Rows > clsGrid.NumLineas Then
            pGrid.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Application.DoEvents()

        lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cerrar()

        If pGrid.Rows > 1 Then sbListar_FicherosRespuesta(1, clsGrid)

        'PanelPantalla.Left = -1000000


    End Sub

    Private Sub sbLeer_Facturas_Bienes(Optional ByVal bSoloErroneos As Boolean = False)

        Dim dTotalFra As Double = 0
        Dim vSQL As String = ""



        'Panel.Enabled = False
        'Botonera.ENABLED = False

        CGrid2.Borra_Grid()

        Grid2.ScrollBars = ScrollBars.None
        Grid2.EndUpdate()
        Grid2.Rows = 1000000
        Grid2.BeginUpdate()


        'Tab.SelectTab(2)
        'Application.DoEvents()
        'PanelPantalla.Texto = "Facturas de B.Inversión"
        'PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
        'Application.DoEvents()
        ''PanelPantalla.AutoCentrado = True

        pnFrasLeidas.Text = ""

        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = "Fecha_Asiento>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Asiento<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"



        For a As Short = fnAñoInicialConsulta(aFec(0).Text) To Year(aFec(1).Text)
            vTablaSiconta = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablasSiconta(iMoviSiconta).Tabla) & "]"

            Dim vTablaFacAEAT As String = "[" & vCodEmpre & a & fnQuitarEmpresaAñoTabla(lsTablas(iFacAeat).Tabla) & "]"

            Dim vSQLNOmbreCli As String = "isnull((Select Razon_Social from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As NomComercialcli”
            Dim vSQLPaisCli As String = "isnull((Select Pais from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As Pais”
            Dim vSQLTipoCuenta As String = "isnull((Select CtaIntraExtra from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As TipoCuenta”
            Dim vSQLCtaInmueble As String = "isnull((Select Cta_Arrendamiento from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As CtaInmueble”
            Dim vSQLClientaAeat As String = "isnull((Select Cliente from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As CodCliAeat”
            Dim vSQLEnviadaAeat As String = "isnull((Select Enviada from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As EnviadaAeat”
            Dim vSQLAceptadaAeat As String = "isnull((Select Aceptada from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As AceptadaAeat”
            Dim vSQLFtraRectificativa As String = "isnull((Select Documento_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab And Numero_ftra=m.Documento And Cliente=m.Sub_Cta),'') As FtraRectificactiva”
            Dim vSQLFechaFtraRecitificativa As String = "isnull((Select Fecha_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As FechaRectificativa”
            Dim vSQLBaseFtraRecitificativa As String = "isnull((Select Base_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As BaseRectificativa”
            Dim vSQLCuotaFtraRecitificativa As String = "isnull((Select Cuota_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As CuotaRectificativa”
            Dim vSQLrecargoFtraRecitificativa As String = "isnull((Select Recargo_Rectificativa from " & sqlConexion.Database & ".dbo." & vTablaFacAEAT & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As RecargoRectificativa”

            If fnExisteTablaSiconta(vTablaSiconta) = True And fnExisteTabla(vTablaFacAEAT) = True Then 'Comprobar si existe la tabla
                vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & "," & vSQLTipoCuenta & ", * FROM " & vTablaSiconta & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FB' or Fab='AB' or Fab='FX' or Fab='AX' or Fab='FT' or Fab='AT') ORDER BY Fecha_Asiento,N_Asiento"

                Try
                    lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cargar(vSQL)
                    If IsNothing(lsTablasLocalSiconta(iAuxMovSiconta).Lector) = False Then
                        Do Until lsTablasLocalSiconta(iAuxMovSiconta).Lector.Read = False

                            vLineaGrid = vLineaGrid + 1

                            Grid2(vLineaGrid, colFab) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fab")
                            Grid2(vLineaGrid, colFra) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Documento")
                            Grid2(vLineaGrid, ColFecha) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Asiento").ToString, SentidoFecha.F_Leer)
                            Grid2(vLineaGrid, ColCli) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Sub_Cta") & "-" & lsTablasLocalSiconta(iAuxMovSiconta).Lector("NomComercialcli")
                            Grid2(vLineaGrid, ColRectif) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("FtraRectificactiva")

                            CGrid2.Text(vLineaGrid, colEnvi) = "2"
                            CGrid2.Text(vLineaGrid, colAcep) = "2"
                            CGrid2.Text(vLineaGrid, colSel) = "0"

                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("CodCliAeat") <> "" Then
                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("EnviadaAeat") = True Then
                                    CGrid2.Text(vLineaGrid, colEnvi) = "1"
                                ElseIf lsTablasLocalSiconta(iAuxMovSiconta).Lector("EnviadaAeat") = False Then
                                    CGrid2.Text(vLineaGrid, colEnvi) = "3"
                                End If

                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("AceptadaAeat") = True Then
                                    CGrid2.Text(vLineaGrid, colAcep) = "1"
                                    CGrid2.Text(vLineaGrid, colSel) = "2"
                                ElseIf lsTablasLocalSiconta(iAuxMovSiconta).Lector("AceptadaAeat") = False Then
                                    CGrid2.Text(vLineaGrid, colAcep) = "3"
                                End If
                            End If


                            Grid2(vLineaGrid, ColFechaRec) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("FechaRectificativa"), SentidoFecha.F_Leer)
                            Grid2(vLineaGrid, ColBaseRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("BaseRectificativa")
                            Grid2(vLineaGrid, ColBaseRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("CuotaRectificativa")
                            Grid2(vLineaGrid, ColRecaRecti) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("RecargoRectificativa")


                            Grid2(vLineaGrid, colNifCli) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Nif")

                            If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais") <> "" Then
                                If lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais") = "ES" Then
                                    Grid2(vLineaGrid, colPais) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais")
                                    Grid2(vLineaGrid, colTipoId) = "02"
                                Else
                                    Grid2(vLineaGrid, colPais) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Pais")
                                    Grid2(vLineaGrid, colTipoId) = "04"
                                End If
                            Else
                                Grid2(vLineaGrid, colPais) = "ES"
                                Grid2(vLineaGrid, colTipoId) = "02"
                            End If


                            Grid2(vLineaGrid, colInmueble) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("CtaInmueble")

                            ' leo las Lineas del Asiento
                            sBLeer_Lineas_asiento(lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento"))

                            Dim vPos As Integer = 0

                            For I As Integer = 0 To UBound(CodigoIva)
                                If CodigoIva(I, 0) <> 0 Then
                                    Select Case vPos
                                        Case 0
                                            Grid2(vLineaGrid, colBase1) = CodigoIva(I, 1)
                                            Grid2(vLineaGrid, colIva1) = CodigoIva(I, 2)
                                            Grid2(vLineaGrid, colImpIva1) = CodigoIva(I, 4)
                                            Grid2(vLineaGrid, colRec1) = CodigoIva(I, 7)
                                            Grid2(vLineaGrid, colImpRec1) = CodigoIva(I, 6)
                                            vPos = vPos + 1
                                        Case 1
                                            Grid2(vLineaGrid, colBase2) = CodigoIva(I, 1)
                                            Grid2(vLineaGrid, colIva2) = CodigoIva(I, 2)
                                            Grid2(vLineaGrid, colImpIva2) = CodigoIva(I, 4)
                                            Grid2(vLineaGrid, colRec2) = CodigoIva(I, 7)
                                            Grid2(vLineaGrid, colImpRec2) = CodigoIva(I, 6)
                                            vPos = vPos + 1
                                        Case 2
                                            Grid2(vLineaGrid, colBase3) = CodigoIva(I, 1)
                                            Grid2(vLineaGrid, colIva3) = CodigoIva(I, 2)
                                            Grid2(vLineaGrid, colImpIva3) = CodigoIva(I, 4)
                                            Grid2(vLineaGrid, colRec3) = CodigoIva(I, 7)
                                            Grid2(vLineaGrid, colImpRec3) = CodigoIva(I, 6)
                                            vPos = vPos + 1
                                    End Select
                                End If
                            Next I
                            Grid2(vLineaGrid, colSup) = 0
                            Grid2(vLineaGrid, colReten) = 0
                            Grid1(vLineaGrid, colImpReten) = 0
                            Grid2(vLineaGrid, ColSujetoPasivo) = ""

                            Grid2(vLineaGrid, ColNomCtaBienes) = ""
                            Grid2(vLineaGrid, colPorrata) = ""
                            Grid2(vLineaGrid, colFechaBinversion) = ""

                            If VctaBienes <> "" Then
                                If lsTablasLocalSiconta(iAuxSubSiconta).GetEqual("Cta='" & VctaBienes & "'") = True Then
                                    If lsTablasLocalSiconta(iAuxSubSiconta).Fila("CtaInversion") = "S" Then
                                        Grid2(vLineaGrid, ColNomCtaBienes) = lsTablasLocalSiconta(iAuxSubSiconta).Fila("Nombre_Comercial")
                                        '---- descomentar cuando se añada el campo a la contabilidad ------ '#eate#
                                        ' Hqy que crear este campo en Siconta
                                        Grid2(vLineaGrid, colPorrata) = lsTablasLocalSiconta(iAuxSubSiconta).Fila("Prorrata_Anual")
                                        '------------------------------------------------------------------
                                        Grid2(vLineaGrid, colFechaBinversion) = fnValidaFecha(lsTablasLocalSiconta(iAuxSubSiconta).Fila("Fecha_InicioInver"), SentidoFecha.F_Leer)
                                    End If
                                End If
                            End If

                            Grid2(vLineaGrid, colTotal) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("Importe")
                            Grid2(vLineaGrid, ColFechaFtra) = fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Factura"), SentidoFecha.F_Leer)
                            Grid2(vLineaGrid, colCodErr) = ""
                            Grid2(vLineaGrid, colDesErr) = ""
                            Grid2(vLineaGrid, ColNasiento) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento")
                            Grid2(vLineaGrid, colTipoCuenta) = lsTablasLocalSiconta(iAuxMovSiconta).Lector("TipoCuenta") ' "" / I =intracomunitaria / E = Extracomunitaria
                            Grid2(vLineaGrid, colAñoTablaMovi) = a ' año tabla movimientos Siconta
                            Grid2(vLineaGrid, colUsarIvaPais) = "" ' Indca si usa iva pais ventas intracomunitarias
                        Loop
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                End Try
            End If
        Next


        Grid2.EndUpdate()


        Grid2.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If Grid2.Rows > CGrid2.NumLineas Then
            Grid2.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Application.DoEvents()

        lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cerrar()

        If Grid2.Rows > 1 Then sbListar_FicherosRespuesta(1, CGrid2)

        PanelPantalla.Left = -1000000


    End Sub

    Private Sub sBLeer_Lineas_asiento(ByVal vNumeroasiento As String)
        Dim VsqlIva As String = ""
        Dim VsqlRec As String = ""
        Dim VsqlDatos As String = ""
        Dim vImp As Integer = 0
        Dim L1 As String = ""
        Dim Napunte As Integer = 1

        VctaBienes = ""

        ReDim CodigoIva(0 To 99, 0 To 7)
        For j1 = 0 To 99
            For J2 = 0 To 7
                CodigoIva(j1, J2) = 0
            Next J2
        Next j1


        Try
            VsqlIva = "isnull((Select Por_Iva from " & lsTablasSiconta(iIVASiconta).Tabla_Parseada & " where Codigo=M.Tipo_Iva),0) As PorceIva"
            VsqlRec = "isnull((Select Por_Recargo from " & lsTablasSiconta(iIVASiconta).Tabla_Parseada & " where Codigo=M.Tipo_Iva),0) As PorceRecargo"

            VsqlDatos = "Select " & VsqlIva & "," & VsqlRec & ", * from " & vTablaSiconta & " M where N_Asiento='" & vNumeroasiento & "' and Tipo_Asiento='DI' ORDER BY Numero_Apunte"

            lsTablasLocalSiconta(iAuxIvaSiconta).Lector_Cargar(VsqlDatos)

            If IsNothing(lsTablasLocalSiconta(iAuxIvaSiconta).Lector) = False Then
                Do Until lsTablasLocalSiconta(iAuxIvaSiconta).Lector.Read = False

                    If L1 = "" Then L1 = lsTablasLocalSiconta(iAuxIvaSiconta).Lector("N_Asiento").ToString.Trim & lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Numero_Apunte_Iva").ToString.Trim

                    If L1 <> lsTablasLocalSiconta(iAuxIvaSiconta).Lector("N_Asiento").ToString.Trim & lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Numero_Apunte_Iva").ToString.Trim Then
                        L1 = lsTablasLocalSiconta(iAuxIvaSiconta).Lector("N_Asiento").ToString.Trim & lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Numero_Apunte_Iva").ToString.Trim
                        Napunte = 1
                    End If

                    If Napunte = 1 Then  ' Importe Base
                        CodigoIva(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString, 0) = SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString)
                        CodigoIva(SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString), 1) = CodigoIva(SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString), 1) + lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Importe")
                        If VctaBienes = "" Then VctaBienes = lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Sub_Cta")
                        Napunte = Napunte + 1
                    ElseIf Napunte = 2 Then   ' Importe Iva
                        CodigoIva(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString, 2) = SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("PorceIva").ToString)
                        CodigoIva(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString, 3) = SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString)
                        CodigoIva(SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString), 4) = CodigoIva(SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString), 4) + lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Importe")
                        Napunte = Napunte + 1
                    ElseIf Napunte = 3 Then ' Importe Recargo
                        If lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "FI" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "AI" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "FX" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "AX" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "FO" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "AO" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "FD" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "AD" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "FF" Or lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Fab").ToString.Trim = "AF" Then Exit Do
                        If L1 = lsTablasLocalSiconta(iAuxIvaSiconta).Lector("N_Asiento").ToString.Trim & lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Numero_Apunte_Iva").ToString.Trim Then
                            CodigoIva(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString, 5) = SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString)
                            CodigoIva(SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString), 6) = CodigoIva(SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString), 6) + lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Importe")
                            CodigoIva(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("Tipo_Iva").ToString, 7) = SDbl(lsTablasLocalSiconta(iAuxIvaSiconta).Lector("PorceRecargo").ToString)
                        End If
                    End If
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[VsqldATOS=" & VsqlDatos & "] - " & ex.ToString)
        End Try

        lsTablasLocalSiconta(iAuxIvaSiconta).Lector_Cerrar()

    End Sub

    Private Sub sbListar_FicherosRespuesta(ByVal iLinea As Integer, clsGrid As SicoClasesNET2013.clsGrid)
        Dim fDirectorio As String
        Dim fFichero As String

        Dim sFecha As String, sHora As String, sNumero As String
        Dim vTabla
        Dim vTablaF()
        Dim iIdx As Integer

        lstFichRespuesta.Items.Clear()

        'If clsGrid.TotalLineasGrid = 0 Then Exit Sub 'D1-200
        If clsGrid.Text(iLinea, colFab).ToString = "" Then Exit Sub

        If sSubdirectorio = "EMITIDAS" Then
            If System.IO.Directory.Exists(sNombreDirectorio & "\" & sSubdirectorio & "\RespuestasAEAT\" & clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra))) = False Then Exit Sub
            fDirectorio = sNombreDirectorio & "\" & sSubdirectorio & "\RespuestasAEAT\" & clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra))
        Else
            vTabla = clsGrid.Text(iLinea, ColCli).ToString.Split("-")
            If System.IO.Directory.Exists(sNombreDirectorio & "\" & sSubdirectorio & "\RespuestasAEAT\" & clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra)) & "-" & vTabla(0)) = False Then Exit Sub
            fDirectorio = sNombreDirectorio & "\" & sSubdirectorio & "\RespuestasAEAT\" & clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra)) & "-" & vTabla(0)
        End If

        pnSuperior.Enabled = False
        Pnerrores.Enabled = False
        Tab.Enabled = False
        GroupBox2.Enabled = False

        For I = 1 To 4 : aBtn(I).Enabled = False : Next I
        oBar.Enabled = False

        PanelPantalla.Texto = "Leyendo Ficheros Respuesta"
        PanelPantalla.Texto_SimilForm = "Leyendo Ficheros Respuesta"
        PanelPantalla.Top = (Me.Height - PanelPantalla.Height) / 2
        PanelPantalla.Left = (Me.Width - PanelPantalla.Width) / 2
        PanelPantalla.BringToFront()
        pnFrasLeidas.Text = ""

        Application.DoEvents()

        For Each fFichero In System.IO.Directory.GetFiles(fDirectorio)

            ' Con esto tengo el nombre de la factura y fechahora
            ' El formato es Fab-NFra-Fecahhora-xml

            vTablaF = fnReemplazar(fFichero.Substring(fDirectorio.Length + 1, fFichero.Length - fDirectorio.Length - 5)).Split("-")
            iIdx = vTablaF.Count - 1

            ' Guardo el nombre de la factura
            sNumero = ""
            For i = 0 To iIdx - 1
                sNumero = sNumero & vTablaF(i) & "-"
            Next
            sNumero = sNumero.Substring(0, sNumero.Length - 1)

            ' Cojo del ultimo elemento de la tabla fecha y hora uy lo separo
            sFecha = vTablaF(iIdx).ToString.Substring(0, 8)
            sHora = vTablaF(iIdx).ToString.Substring(8, 6)
            sFecha = sFecha.Substring(6) & "/" & sFecha.Substring(4, 2) & "/" & sFecha.Substring(0, 4)
            sHora = sHora.Substring(0, 2) & ":" & sHora.Substring(2, 2) & ":" & sHora.Substring(4)
            '****

            If sSubdirectorio = "EMITIDAS" Then
                If sNumero = clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra)) Then
                    lstFichRespuesta.Items.Add(sNumero & "    " & sFecha & "    " & sHora)
                End If
            Else
                If sNumero > clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra)) & "-" & vTabla(0) Then Exit For
                If sNumero = clsGrid.Text(iLinea, colFab) & "-" & fnReemplazar(clsGrid.Text(iLinea, colFra)) & "-" & vTabla(0) Then
                    lstFichRespuesta.Items.Add(sNumero & "    " & sFecha & "    " & sHora)
                End If
            End If
        Next

        pnSuperior.Enabled = True
        Pnerrores.Enabled = True
        Tab.Enabled = True
        GroupBox2.Enabled = True
        For I = 1 To 4 : aBtn(I).Enabled = True : Next I
        oBar.Enabled = True
        PanelPantalla.Left = -1000000

        If lstFichRespuesta.Items.Count > 0 Then lstFichRespuesta.SelectedIndex = lstFichRespuesta.Items.Count - 1



    End Sub

    Private Sub sbMarcar_ComoCorrectos(ByVal clsGrid As SicoClasesNET2013.clsGrid, pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic)

        Try

            ' Aquí voy recorriendo la grid y si esta marcado y el envio estado es errorneo
            ' Lo pongo como correcto.

            For I As Short = 1 To pGrid.Rows - 1
                If clsGrid.Text(I, colFra) = "" Then Exit For

                If clsGrid.Text(I, colSel) = "1" Then
                    If clsGrid.Text(I, colXML) = "4" Then ' Si  hay xml,  se marca
                        If clsGrid.Text(I, colEnvi) = "2" Or clsGrid.Text(I, colAcep) = "2" Or clsGrid.Text(I, colEnvi) = "3" Or clsGrid.Text(I, colAcep) = "3" Then ' Si hay xml y hay error de envio,  se marca.
                            clsGrid.Text(I, colEnvi) = "1"
                            clsGrid.Text(I, colAcep) = "1"

                            sbGrabar_Estado_FraAEAT(I, clsGrid, colAñoTablaMovi, True) ' Estado Correcto
                            sbGrabar_Envio_FraAEAT(I, clsGrid, colAñoTablaMovi, True) ' Envio Correcto
                        End If
                    End If
                    clsGrid.Text(I, colSel) = "0"
                End If
            Next I

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMira_Xml_Generados(ByVal clsGrid As SicoClasesNET2013.clsGrid, ByVal pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic)

        Dim sFacturaComparar As String = ""
        Dim vTabla

        Try

            For I = 1 To pGrid.Rows - 1
                If clsGrid.Text(I, 0).ToString.Substring(0, 2) = "FV" Or clsGrid.Text(I, 0).ToString.Substring(0, 2) = "AV" Then
                    sFacturaComparar = "|" & clsGrid.Text(I, 0).ToString.Substring(0, 2) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "|"
                    If InStr(sCadenaFacturas, sFacturaComparar) > 0 Then
                        clsGrid.Text(I, colXML) = "4"
                    End If
                Else
                    vTabla = clsGrid.Text(I, ColCli).ToString.Split("-")
                    sFacturaComparar = "|" & clsGrid.Text(I, colFab) & "-" & fnReemplazar(clsGrid.Text(I, colFra)) & "-" & vTabla(0) & "|"
                    If InStr(sCadenaFacturas, sFacturaComparar) > 0 Then
                        clsGrid.Text(I, colXML) = "4"
                    End If
                End If
            Next I

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbPoneBlancos()

        Try

            CGrid.Borra_Grid()
            CGrid1.Borra_Grid()
            CGrid2.Borra_Grid()
            PanelPantalla.Left = -1000000
            pnFrasLeidas.Text = ""
            txtCodErr.Text = ""
            txtDesErr.Text = ""

            lstFichRespuesta.Items.Clear()
            sNombreDirectorio = vDirectorio & "\FACTURASAEAT" & vAnoCurso

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "")
        End Try

    End Sub

    Private Sub sbVer_Xml(ByVal sFichero As String)
        Try
            pnWeb.Texto_SimilForm = sFichero
            pnWeb.Left = 0 : pnWeb.Top = 0
            pnWeb.Height = Me.Height : pnWeb.Width = Me.Width - 10
            WebBrowser.Dock = DockStyle.Fill
            WebBrowser.Navigate(sFichero)
            pnWeb.Enabled = True
            pnWeb.BringToFront()

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbMostrarRespuesta(pFila As Short, clsGrid As SicoClasesNET2013.clsGrid)

        txtCodErr.Text = clsGrid.Text(pFila, colCodErr)
        txtDesErr.Text = clsGrid.Text(pFila, colDesErr)

        Application.DoEvents()

        sbListar_FicherosRespuesta(pFila, clsGrid)


    End Sub

    Private Function fnSeleccionarCertificado(pAlmacen As StoreName) As X509Certificate2
        '***********************
        Dim Certificate As X509Certificate2 = Nothing

        ' Read the certificate from the store

        'Dim store As New X509Store(StoreName.AddressBook, StoreLocation.LocalMachine)

        'Dim store As New X509Store(pAlmacen, StoreLocation.LocalMachine)
        Dim store As New X509Store(pAlmacen, StoreLocation.CurrentUser)

        store.Open(OpenFlags.[ReadOnly])

        Try

            ' Try to find the certificate

            ' based on its common name


            'Dim Results As X509Certificate2Collection = store.Certificates.Find(X509FindType.FindBySubjectDistinguishedName, “CN=Tom, CN=Clancy”, False)
            Dim Results As X509Certificate2Collection = X509Certificate2UI.SelectFromCollection(store.Certificates, "Certificates", "Seleccione Certificado", X509SelectionFlag.SingleSelection)
            If Results.Count = 0 Then

                'Throw New Exception(“No se encontró ningún certificado!”)
                MsgBox("No se encontró ningún certificado.", MsgBoxStyle.Exclamation)
            Else
                Certificate = Results(0)
            End If

        Finally

            store.Close()

        End Try
        '*********************
        Return Certificate
    End Function

    Private Sub sbContadorSeleccionados(pSumar As Boolean)

        Try

            If pSumar = False Then
                If SDbl(pnEnv_03.Text) = 0 Then Exit Sub
                pnEnv_03.Text = (SDbl(pnEnv_03.Text) - 1).ToString
            Else
                pnEnv_03.Text = (SDbl(pnEnv_03.Text) + 1).ToString
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbMarcarDesmarcarTodos(pMarcar As Boolean, pGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, pClsGrid As SicoClasesNET2013.clsGrid)

        Try

            For i As Short = 1 To pGrid.Rows - 1
                If pMarcar = True Then
                    If pClsGrid.Text(i, colSel) = "0" Then
                        pClsGrid.Text(i, colSel) = "1"
                        sbContadorSeleccionados(True)
                    End If
                Else 'DESMARCAR
                    If pClsGrid.Text(i, colSel) = "1" Then
                        pClsGrid.Text(i, colSel) = "0"
                        sbContadorSeleccionados(False)
                    End If
                End If
            Next i

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Function fnPeriodoiquidacion(pFechaFactura As String, pFechaAsiento As String) As strPeriodoLiquidacion
        'PERIODO LIQUIDACIÓN PARA COMPRAS 
        '(Ventas siempre es el año/mes de la emisión de la factura)

        Dim vPeriodo As strPeriodoLiquidacion

        vPeriodo.Año = ""  ' vAnoCurso
        vPeriodo.Mes = ""

        '(mes documento=mes contable): PERIODO = MES CONTABLE
        '(1ª QUINCENA MES CONTABLE): PERIODO = MES CONTABLE - 1
        '(2ª QUINCENA MES CONTABLE): PERIODO = MES CONTABLE

        Try

            'If pFechaAsiento.Substring(3, 2) = pFechaAsiento.ToString.Substring(3, 2) Then '(mes documento=mes contable): PERIODO = MES CONTABLE
            '    vPeriodo.Mes = pFechaFactura.ToString.Substring(3, 2)
            'Else
            '    '1ª QUINCENA
            '    If SDbl(pFechaAsiento.ToString.Substring(0, 2)) <= 15 Then
            '        vPeriodo.Mes = (SDbl(pFechaAsiento.ToString.Substring(3, 2)) - 1).ToString.PadLeft(2, "0")
            '    Else '2ª QUINCENA
            '        vPeriodo.Mes = (SDbl(pFechaAsiento.ToString.Substring(3, 2))).ToString.PadLeft(2, "0")
            '    End If
            'End If

            'If SDbl(vPeriodo.Mes) = 0 Then
            '    vPeriodo.Año = (SDbl(vAnoCurso) - 1).ToString
            '    vPeriodo.Mes = "12"
            'End If

            If Year(pFechaFactura) & Month(pFechaFactura).ToString.PadLeft(2, "0") = Year(pFechaAsiento) & Month(pFechaAsiento).ToString.PadLeft(2, "0") Then '(mes documento=mes contable): PERIODO = MES CONTABLE
                'vPeriodo.Mes = pFechaFactura.ToString.Substring(3, 2)
                vPeriodo.Mes = Month(pFechaFactura).ToString.PadLeft(2, "0")
                vPeriodo.Año = Year(pFechaAsiento)
            Else
                vPeriodo.Año = Year(pFechaAsiento)

                '1ª QUINCENA
                If SDbl(pFechaAsiento.ToString.Substring(0, 2)) <= 15 Then
                    vPeriodo.Mes = (SDbl(pFechaAsiento.ToString.Substring(3, 2)) - 1).ToString.PadLeft(2, "0")
                Else '2ª QUINCENA
                    vPeriodo.Mes = (SDbl(pFechaAsiento.ToString.Substring(3, 2))).ToString.PadLeft(2, "0")
                End If
            End If

            If SDbl(vPeriodo.Mes) = 0 Then
                'vPeriodo.Año = (SDbl(vAnoCurso) - 1).ToString
                vPeriodo.Año = (SDbl(vPeriodo.Año) - 1).ToString
                vPeriodo.Mes = "12"
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[pFechaFactura=" & pFechaFactura & "][pFechaAsiento=" & pFechaAsiento & "] - " & ex.ToString)
        End Try

        fnPeriodoiquidacion = vPeriodo

    End Function

    Private Sub sbCargarDatos()

        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando datos...")

        vTablaSiconta = "[" & vCodEmpre & vAnoCurso & fnQuitarEmpresaAñoTabla(lsTablasSiconta(iMoviSiconta).Tabla) & "]"
        pnEnv_03.Text = "0"


        Try

            '---- tABLAS SICONTA -----

            fnAbreTablaAuxLocalSiconta(lsTablasLocalSiconta(iAuxIvaSiconta), iMoviSiconta)
            fnAbreTablaAuxLocalSiconta(lsTablasLocalSiconta(iAuxMovSiconta), iMoviSiconta)
            fnAbreTablaAuxLocalSiconta(lsTablasLocalSiconta(iAuxSubSiconta), iSubCuenta)
            '-------------------------            



            '---- VENTAS -----------------------------
            Try

                sbLeer_Facturas_Ventas(False, False)
                sbBuscar_Facturas_Generadas("EMITIDAS", False)
                sbMira_Xml_Generados(CGrid, Grid)

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Ventas] - " & ex.ToString)
            End Try
            '-----------------------------------------



            '---- VENTAS EXTRANJERO-----------------------------
            Try

                sbLeer_Facturas_Ventas(False, True)
                sbBuscar_Facturas_Generadas("EMITIDAS", True)
                sbMira_Xml_Generados(CGrid3, Grid3)

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Ventas extranjero] - " & ex.ToString)
            End Try
            '-----------------------------------------



            '---- COMPRAS ----------------------------
            Try

                sbLeer_Facturas_Compras(False, False)
                sbBuscar_Facturas_Generadas("RECIBIDAS", False)
                sbMira_Xml_Generados(CGrid1, Grid1)

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Compras] - " & ex.ToString)
            End Try
            '-----------------------------------------------------------



            '---- COMPRAS INTRACOMUNITARIAS ----------------------------
            Try

                sbLeer_Facturas_Compras(False, True)
                sbBuscar_Facturas_Generadas("RECIBIDAS", True)
                sbMira_Xml_Generados(CGrid4, Grid4)

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Compras intracomunitarias] - " & ex.ToString)
            End Try
            '-----------------------------------------------------------



            '---- BIENES DE INVERSION ----------------
            Try

                sbLeer_Facturas_Bienes()
                sbBuscar_Facturas_Generadas("BIENESINVERSION", False)
                sbMira_Xml_Generados(CGrid2, Grid2)

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Ventas] - " & ex.ToString)
            End Try
            '-----------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        PanelPantalla.Left = -1000000
        Tab.SelectTab(0)

        sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)



        '---- tABLAS SICONTA -----
        fnCierraTablaAux(lsTablasLocalSiconta(iAuxIvaSiconta))
        fnCierraTablaAux(lsTablasLocalSiconta(iAuxMovSiconta))
        fnCierraTablaAux(lsTablasLocalSiconta(iAuxSubSiconta))
        '-------------------------


    End Sub

    Private Sub Foco_Enter(sender As Object, e As EventArgs) Handles Foco.Enter

        sbCargarDatos()

    End Sub

#End Region



    Private Sub Fec_00_KeyDown(sender As Object, e As KeyEventArgs) Handles Fec_00.SicoText_KeyDown

        'PROCESO PARA RELLENAR PERIODO_SII

        If e.KeyCode = Keys.L And e.Control Then 'Control+L
            If MsgBox("Ejecutar proceso?", MsgBoxStyle.Information + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

            '==========================================================================
            'RELLENAR CAMPO "PERIODO_SII" EN SICONTA
            '==========================================================================
            'fnAbreTablaAuxSiconta(iAuxIvaSiconta, iMoviSiconta, Me.Name)

            'fnAbreTablaAuxLocal(lsTablasLocal(iAuxIvaSiconta), iIVASiconta)
            'fnAbreTablaAuxLocal(lsTablasLocal(iAuxMovSiconta), iMoviSiconta)

            fnAbreTablaAuxLocalSiconta(lsTablasLocalSiconta(iAuxIvaSiconta), iIVASiconta)
            fnAbreTablaAuxLocalSiconta(lsTablasLocalSiconta(iAuxMovSiconta), iMoviSiconta)


            'vSQL = "SELECT * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " WHERE FAB<>'' order by N_Asiento" 'inicial
            'vSQL = "SELECT * FROM " & vTablaSiconta & " WHERE (FAB='AV' or FAB='FV') and periodo_sii=0 order by N_Asiento" 'posterior

            vSQL = "SELECT * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " WHERE FAB<>'' and fecha_asiento>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND Fecha_asiento<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & " order by N_Asiento" 'inicial
            lsTablasLocalSiconta(iAuxMovSiconta).Lector_Cargar(vSQL)

            If IsNothing(lsTablasLocalSiconta(iAuxMovSiconta).Lector) = False Then
                Do Until lsTablasLocalSiconta(iAuxMovSiconta).Lector.Read = False
                    '=========================================================================
                    ' *** Periodo LIQUIDACION Factura ***
                    '=========================================================================
                    Dim vPeriodoLiquidacion As strPeriodoLiquidacion
                    vPeriodoLiquidacion = fnPeriodoiquidacion(fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("fECHA_fACTURA"), SentidoFecha.F_Leer).ToString, fnValidaFecha(lsTablasLocalSiconta(iAuxMovSiconta).Lector("Fecha_Asiento"), SentidoFecha.F_Leer).ToString)

                    '' *** Periodo LIQUIDACION ***                        
                    'Dim vPeriodo As String = ""
                    ''(mes documento=mes contable): PERIODO = MES CONTABLE
                    ''(1ª QUINCENA MES CONTABLE): PERIODO = MES CONTABLE - 1
                    ''(2ª QUINCENA MES CONTABLE): PERIODO = MES CONTABLE

                    'If Month(fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("fECHA_fACTURA"), SentidoFecha.F_Leer)) = Month(fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento"), SentidoFecha.F_Leer)) Then '(mes documento=mes contable): PERIODO = MES CONTABLE
                    '    vPeriodo = Month(fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("fECHA_fACTURA"), SentidoFecha.F_Leer)).ToString.PadLeft(2, "0")
                    'Else
                    '    '1ª QUINCENA
                    '    If SDbl(fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento"), SentidoFecha.F_Leer).ToString.Split("/")(0)) <= 15 Then
                    '        vPeriodo = (Month(fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento"), SentidoFecha.F_Leer)) - 1).ToString.PadLeft(2, "0")
                    '    Else '2ª QUINCENA
                    '        vPeriodo = Month(fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento"), SentidoFecha.F_Leer)).ToString.PadLeft(2, "0")
                    '    End If
                    'End If

                    'If SDbl(vPeriodo) = 0 Then
                    '    vPeriodo = (SDbl(vAnoCurso) - 1).ToString & "12"
                    'Else
                    '    vPeriodo = vAnoCurso & vPeriodo
                    'End If
                    '=========================================================================

                    Dim vUpdate As String = "UPDATE " & vTablaSiconta & " set Periodo_SII='" & vPeriodoLiquidacion.Año & vPeriodoLiquidacion.Mes & "' where n_asiento='" & lsTablasLocalSiconta(iMoviSiconta).Lector("n_asiento") & "'"
                    If lsTablasLocalSiconta(iAuxIvaSiconta).Ejecuta_SQL_Conexion(vUpdate) = False Then
                        MsgBox(lsTablasLocalSiconta(iAuxIvaSiconta).ErrorDesc, MsgBoxStyle.Critical)
                    End If

                    Application.DoEvents()

                    Me.Text = lsTablasLocalSiconta(iAuxMovSiconta).Lector("N_Asiento")

                    Application.DoEvents()
                Loop

                MsgBox("Proceso finalizado.", MsgBoxStyle.Information)
            End If
            '==========================================================================

            fnCierraTablaAux(lsTablasLocalSiconta(iAuxMovSiconta))
            fnCierraTablaAux(lsTablasLocalSiconta(iAuxIvaSiconta))

        End If

    End Sub

End Class