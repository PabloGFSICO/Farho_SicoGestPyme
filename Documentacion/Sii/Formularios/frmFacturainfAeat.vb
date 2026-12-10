Imports System.IO
Imports System.Security.Cryptography.X509Certificates

Imports System.Xml
Imports C1.Win.C1FlexGrid

Public Class frmFacturainfAeat

#Region "Definiciones"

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
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim CGrid1 As New SicoClasesNET2013.clsGrid()
    Dim CGrid2 As New SicoClasesNET2013.clsGrid()

    Dim colFab As Integer = 0          ' Fab
    Dim colFra As Integer = 1          ' Nº Factura
    Dim ColFecha As Integer = 2        ' Fecha Factura
    Dim ColCli As Integer = 3          ' Cliente
    Dim ColRectif As Integer = 4       ' F.Rectificativa
    Dim colXML As Integer = 5          ' Generado XMl
    Dim colEnvi As Integer = 6         ' Enviada
    Dim colAcep As Integer = 7         ' Aceptada
    Dim colSel As Integer = 8          ' Seleccionada
    Dim colNifCli As Integer = 9       ' NIf
    Dim colPais As Integer = 10        ' Pais
    Dim colTipoId As Integer = 11
    Dim colBase1 As Integer = 12       ' Base Imponibe 1
    Dim colBase2 As Integer = 13       ' Base Imponibe 2
    Dim colBase3 As Integer = 14       ' Base Imponibe 3
    Dim colIva1 As Integer = 15        ' % Iva 1
    Dim colIva2 As Integer = 16        ' % Iva 2
    Dim colIva3 As Integer = 17        ' % Iva 3
    Dim colImpIva1 As Integer = 18     ' Importe Iva 1
    Dim colImpIva2 As Integer = 19     ' Importe Iva 2
    Dim colImpIva3 As Integer = 20     ' Importe Iva 3
    Dim colRec1 As Integer = 21        ' % Recargo 1
    Dim colRec2 As Integer = 22        ' % Recargo 2
    Dim colRec3 As Integer = 23        ' % Recargo 3
    Dim colImpRec1 As Integer = 24     ' Importe Recargo 1
    Dim colImpRec2 As Integer = 25     ' Importe Recargo 2
    Dim colImpRec3 As Integer = 26     ' Importe Recargo 3
    Dim colSup As Integer = 27         ' Suplidos
    Dim colReten As Integer = 28       ' % Retenciones
    Dim colImpReten As Integer = 29    ' IMporte Retenciones
    Dim ColFechaFtra As Integer = 30   ' Fecha Factura
    Dim colCtaInmueble As Integer = 31 ' Cta. Inmueble
    Dim ColNasiento As Integer = 32    ' Nº Asiento
    Dim ColSujetoPasivo As Integer = 33 ' Sujeto Pasivo
    Dim ColFechaRec As Integer = 34    ' Fecha ftra. Rectificativa
    Dim ColBaseRecti As Integer = 35   ' Base Ftra. Rectificativa
    Dim ColCuotaRecti As Integer = 36 ' Cuota Ftra. Rectificativa
    Dim ColRecaRecti As Integer = 37   ' Recargo ftra. Rectificativa
    Dim colTotal As Integer = 38       ' Total
    Dim colPorrata As Integer = 39     ' Porrata B.Inversión
    Dim colFechaBinversion As Integer = 40 ' Fecha Inicio B.Inversion
    Dim ColNomCtaBienes As Integer = 41 ' Nombre Cta Bienes Inversión
    Dim colInmueble As Integer = 42
    Dim colCodErr As Integer = 43
    Dim colDesErr As Integer = 44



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
    Dim sWsdl_Bienes As String
    Dim sCertificado As String
    Dim sDescripcionFras As String

    Enum eTipoFactura
        e_BienesInversion = 0
        e_Recibidas = 1
        e_Emitidas = 2
    End Enum

    Dim sCadenaFacturas As String
    Dim sSubdirectorio As String = ""
    Dim bFraAceptada As Boolean



    Dim bGridConfigurada As Boolean = False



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

                Case 1 ' Certificados
                    AbreForm(frmConfigIss, True)
                    frmConfigIss = Nothing

                    aFec(0).Focus()

                Case 2 ' Marcar todos
                    If Tab.SelectedIndex = 0 Then
                        For i = 1 To Grid.Rows - 1
                            CGrid.Text(i, colSel) = "1"
                        Next i
                    End If
                    If Tab.SelectedIndex = 1 Then
                        For i = 1 To Grid1.Rows - 1
                            CGrid1.Text(i, colSel) = "1"
                        Next i
                    End If
                    If Tab.SelectedIndex = 2 Then
                        For i = 1 To Grid2.Rows - 1
                            CGrid2.Text(i, colSel) = "1"
                        Next i
                    End If

                Case 3 ' Desmarcar Todos
                    If Tab.SelectedIndex = 0 Then
                        For i = 1 To Grid.Rows - 1
                            CGrid.Text(i, colSel) = "0"
                        Next i
                    End If
                    If Tab.SelectedIndex = 1 Then
                        For i = 1 To Grid1.Rows - 1
                            CGrid1.Text(i, colSel) = "0"
                        Next i
                    End If
                    If Tab.SelectedIndex = 2 Then
                        For i = 1 To Grid2.Rows - 1
                            CGrid2.Text(i, colSel) = "0"
                        Next i
                    End If


                Case 4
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

                sbLeer_Facturas_Ventas()
                sbBuscar_Facturas_Generadas("EMITIDAS")
                sbMira_Xml_Generados(CGrid, Grid)
                sbLeer_Facturas_Compras()
                sbBuscar_Facturas_Generadas("RECIBIDAS")
                sbMira_Xml_Generados(CGrid1, Grid1)
                sbLeer_Facturas_Bienes()
                sbBuscar_Facturas_Generadas("BIENESINVERSION")
                sbMira_Xml_Generados(CGrid2, Grid2)
                PanelPantalla.Left = -1000000
                Tab.SelectTab(0)

            Case 1 ' Generar Facturas XML
                Select Case Tab.SelectedIndex
                    Case 0
                        sbGenerar_Facturas_Ventas()

                    Case 1
                        sbGenerar_Facturas_Compras()

                    Case 2
                        sbGenerar_Facturas_BienesInversion()
                End Select

            Case 2 ' Enviar Facturas
                Select Case Tab.SelectedIndex
                    Case 0 : sbEnviar_Facturas(sSubdirectorio, CGrid, Grid, sWsdl_Emitidas)
                    Case 1 : sbEnviar_Facturas(sSubdirectorio, CGrid1, Grid1, sWsdl_Recibidas)
                    Case 2 : sbEnviar_Facturas(sSubdirectorio, CGrid2, Grid2, sWsdl_Bienes)
                End Select

            Case 3 ' Marcar como Enviadas Fras Seleccionadas
                Select Case Tab.SelectedIndex
                    Case 0 : sbMarcar_ComoCorrectos(CGrid, Grid)
                    Case 1 : sbMarcar_ComoCorrectos(CGrid1, Grid1)
                    Case 2 : sbMarcar_ComoCorrectos(CGrid2, Grid2)
                End Select

            Case 4 ' Envios Erroneos
                'Leer_Facturas True
                Select Case Tab.SelectedIndex
                    Case 0 : sbLeer_Facturas_Ventas(True)
                    Case 1 : sbLeer_Facturas_Compras(True)
                    Case 2 : sbLeer_Facturas_Bienes(True)
                End Select

                sbBuscar_Facturas_Generadas(sSubdirectorio)

                Select Case Tab.SelectedIndex
                    Case 0 : sbMira_Xml_Generados(CGrid, Grid)
                    Case 1 : sbMira_Xml_Generados(CGrid1, Grid1)
                    Case 2 : sbMira_Xml_Generados(CGrid2, Grid2)
                End Select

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


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        sbConfiguraTitulosGrid()
        Application.DoEvents()

        If vExisteSiconta = False Then
            MsgBox("No tiene SicontaPYME Instalado.", MsgBoxStyle.Exclamation)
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
            MsgBox("Primero Tiene que Configurar los datos de Envio SII", MsgBoxStyle.Information)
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
        txtCodErr.Text = CGrid.Text(e.NewRange.r1, colCodErr)
        txtDesErr.Text = CGrid.Text(e.NewRange.r1, colDesErr)
        Application.DoEvents()
        sbListar_FicherosRespuesta(e.NewRange.r1, CGrid)
    End Sub
    Private Sub Grid_Click(sender As Object, e As EventArgs) Handles Grid.Click
        Select Case Grid.Col

            Case colSel
                If CGrid.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "1"
                Else
                    CGrid.Text(Grid.Row, Grid.Col) = "0"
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
        txtCodErr.Text = CGrid1.Text(e.NewRange.r1, colCodErr)
        txtDesErr.Text = CGrid1.Text(e.NewRange.r1, colDesErr)
        Application.DoEvents()
        sbListar_FicherosRespuesta(e.NewRange.r1, CGrid1)
    End Sub

    Private Sub Grid1_Click(sender As Object, e As EventArgs) Handles Grid1.Click
        Select Case Grid1.Col

            Case colSel
                If CGrid1.Text(Grid1.Row, Grid1.Col).ToString = "0" Then
                    CGrid1.Text(Grid1.Row, Grid1.Col) = "1"
                Else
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
        txtCodErr.Text = CGrid2.Text(e.NewRange.r1, colCodErr)
        txtDesErr.Text = CGrid2.Text(e.NewRange.r1, colDesErr)
        Application.DoEvents()
        sbListar_FicherosRespuesta(e.NewRange.r1, CGrid2)
    End Sub

    Private Sub Grid2_Click(sender As Object, e As EventArgs) Handles Grid2.Click
        Select Case Grid2.Col

            Case colSel
                If CGrid2.Text(Grid2.Row, Grid2.Col).ToString = "0" Then
                    CGrid2.Text(Grid2.Row, Grid2.Col) = "1"
                Else
                    CGrid2.Text(Grid2.Row, Grid2.Col) = "0"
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


#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As EventArgs) Handles Tab.Click
        Select Case Tab.SelectedIndex
            Case 0
                If Grid.Rows <= 1 Then Exit Sub
                sSubdirectorio = "EMITIDAS"
                txtCodErr.Text = CGrid.Text(Grid.Row, colCodErr)
                txtDesErr.Text = CGrid.Text(Grid.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid.Row, CGrid)

            Case 1
                If Grid1.Rows <= 1 Then Exit Sub
                sSubdirectorio = "RECIBIDAS"
                txtCodErr.Text = CGrid1.Text(Grid1.Row, colCodErr)
                txtDesErr.Text = CGrid1.Text(Grid1.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid1.Row, CGrid1)

            Case 2
                If Grid2.Rows <= 1 Then Exit Sub
                sSubdirectorio = "BIENESINVERSION"
                txtCodErr.Text = CGrid2.Text(Grid2.Row, colCodErr)
                txtDesErr.Text = CGrid2.Text(Grid2.Row, colDesErr)
                Application.DoEvents()
                sbListar_FicherosRespuesta(Grid2.Row, CGrid2)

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
                    clsGrid = CGrid
                    pGrid = Grid

                Case "RECIBIDAS"
                    clsGrid = CGrid1
                    pGrid = Grid1

                Case "BIENESINVERSION"
                    clsGrid = CGrid2
                    pGrid = Grid2
            End Select

            clsGrid.Text(pGrid.Row, colCodErr) = ""
            clsGrid.Text(pGrid.Row, colDesErr) = ""

            Dim txtFichero As String
            Dim tFichero
            txtFichero = Replace(Trim(lstFichRespuesta.Text), "    ", "|")
            tFichero = Split(txtFichero, "|")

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

            txtCodErr.Text = clsGrid.Text(Grid.Row, colCodErr)
            txtDesErr.Text = clsGrid.Text(Grid.Row, colDesErr)
            Application.DoEvents()



        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try
    End Sub

    Private Sub lstFichRespuesta_DoubleClick(sender As Object, e As EventArgs) Handles lstFichRespuesta.DoubleClick

        Dim sFichero As String
        Dim sDirFichero As String

        Dim txtFichero As String
        Dim tFichero

        Try

            txtFichero = Replace(Trim(lstFichRespuesta.Text), "    ", "|")
            tFichero = Split(txtFichero, "|")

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
            If fnAbreTablaAuxSiconta(iAuxIvaSiconta, iIVASiconta, Me.Name) = False Then Exit Function
            If fnAbreTablaAuxSiconta(iAuxMovSiconta, iMoviSiconta, Me.Name) = False Then Exit Function
            If fnAbreTablaAuxSiconta(iAuxSubSiconta, iSubCuenta, Me.Name) = False Then Exit Function
            If fnAbreTablaAux(iAuxAeat, iFacAeat, Me.Name) = False Then Exit Function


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
        Tabla(0, 22) = "." : Tabla(1, 22) = "-"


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
                sWsdl_Bienes = vRegConf("Wsdl_Inversión")
                sCertificado = vRegConf("Certificado")
                fnLeer_Configuracion = True

                Me.Text = "Suministro Inmediato Informacion AEAT"
            End If




        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Function




#End Region

#Region "Procedimientos"

    Private Sub sbBuscar_Facturas_Generadas(ByVal sSubDir As String)


        Try
            sCadenaFacturas = "|"

            Dim clsGrid As SicoClasesNET2013.clsGrid
            Dim dGrid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
            Dim sRuta As String = sNombreDirectorio & "\" & sSubDir

            Select Case sSubDir
                Case "EMITIDAS"

                    clsGrid = CGrid
                    dGrid = Grid

                Case "RECIBIDAS"
                    clsGrid = CGrid1
                    dGrid = Grid1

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
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub


    Private Sub sbConfiguraTitulosGrid()

        Try
            bGridConfigurada = False

            ' Ventas
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ForeColorColFija = Color.White
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaImpar = Color.White

            ' Compras
            CGrid1.Tabla = Grid1
            CGrid1.Forma = Me
            CGrid1.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid1.MostrarCeroEnColumnas = ""
            CGrid1.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid1.ForeColorColFija = Color.White
            CGrid1.ColorLineaImpar = Color.White
            CGrid1.ColorLineaImpar = Color.White

            ' Bienes de Inversión
            CGrid2.Tabla = Grid2
            CGrid2.Forma = Me
            CGrid2.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid2.MostrarCeroEnColumnas = ""
            CGrid2.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid2.ForeColorColFija = Color.White
            CGrid2.ColorLineaImpar = Color.White
            CGrid2.ColorLineaImpar = Color.White


            'sbInicializacionGrid(CGrid)


            Grid.Top = 0

            Dim vNLineas As Integer = Int(pnGrid.Height / Grid.get_RowHeight(0)) - 1
            CGrid.NumLineas = vNLineas
            CGrid1.NumLineas = vNLineas
            CGrid2.NumLineas = vNLineas

            ' Titulos: Cabeceras de la Grid            
            '                  0       1     2        3           4       5     6     7       8       9     10      11    12    13    14   15  16      17     18      19     20  21    22    23      24       25     26      27    28        29         30       31       32           33        34          35        36      37    38           39            40         41        42       43      44                                                                                          
            CGrid.Titulos = "Fab|Nº Factura|Fecha|Cliente|F.Rectificada| XML |Enviado|Estado|Sel|NifCliente|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|FechaFtra|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr"
            CGrid1.Titulos = "Fab|Nº Factura|Fecha|Cliente|F.Rectificada| XML |Enviado|Estado|Sel|NifCliente|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|FechaFtra|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr"
            CGrid2.Titulos = "Fab|Nº Factura|Fecha|Cliente|F.Rectificada| XML |Enviado|Estado|Sel|NifCliente|Pais|colTipoId|Base1|Base2|Base3|Iva1|Iva2|Iva3|ImpIva1|ImpIva2|ImpIva3|Rec1|Rec2|Rec3|ImpRec1|ImpRec2|ImpRec3|Suplidos|Reten|ImpReten|FechaFtra|Inmueble|Nasiento|SujetoPasivo|FechaRecti|BaseRecti|CuotaRecti|RecaRecti|Total|Porrata|FechaBinversion|NomCtaBienes|Inmueble|colCodErr|colDesErr"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5
            CGrid.NumCar = "002020010068010001001001001"
            CGrid1.NumCar = "002020010068010001001001001"
            CGrid2.NumCar = "002020010068010001001001001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "000000000000000000"
            CGrid1.Decimales = "000000000000000000"
            CGrid2.Decimales = "000000000000000000"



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



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGrid.TipoCampo = "AAFAAAAAA"
            CGrid1.TipoCampo = "AAFAAAAAA"
            CGrid2.TipoCampo = "AAFAAAAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 45
            CGrid.ColInvisible = 36

            CGrid1.NumCol = 45
            CGrid1.ColInvisible = 36

            CGrid2.NumCol = 45
            CGrid2.ColInvisible = 36

            CGrid.Config_Grid()
            CGrid1.Config_Grid()
            CGrid2.Config_Grid()



            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True
            Grid1.ExtendLastCol = True
            Grid2.ExtendLastCol = True

            'Dim vAncho As Integer = 0
            'For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
            '    vAncho = vAncho + Grid.ColumnCollection(i).Width
            'Next
            'Grid.Width = vAncho + 18 '+18 = ancho scroll
            'Grid1.Width = vAncho + 18 '+18 = ancho scroll
            'Grid2.Width = vAncho + 18 '+18 = ancho scroll

            '------------------------------------------------------------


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



            Grid.Rows = 1
            Grid.set_TextMatrix(0, colEnvi, "Enviado")
            Grid.set_TextMatrix(0, colAcep, "Estado")
            Grid.set_TextMatrix(0, colSel, "Sel")

            Grid1.Rows = 1
            Grid1.set_TextMatrix(0, colEnvi, "Enviado")
            Grid1.set_TextMatrix(0, colAcep, "Estado")
            Grid1.set_TextMatrix(0, colSel, "Sel")

            Grid2.Rows = 1
            Grid2.set_TextMatrix(0, colEnvi, "Enviado")
            Grid2.set_TextMatrix(0, colAcep, "Estado")
            Grid2.set_TextMatrix(0, colSel, "Sel")




            bGridConfigurada = True


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbComprobar_Envio_Fra(ByVal iLinea As Integer, ByVal clsGrid As SicoClasesNET2013.clsGrid, Optional bSoloLectura As Boolean = False)

        Dim iPosi As Integer, iPosi1 As Integer
        Dim sCodigo As String, sDescripcion As String

        Try



            ' Miro a ver si existe el codigo <env:Fault>
            ' Si es asi el envio fue erroneo
            sCodigo = "" : sDescripcion = ""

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
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, False) ' Envio Incorrecto
                    sbGrabar_Estado_FraAEAT(iLinea, clsGrid, False) ' Estado Incorrecto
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
                        sbGrabar_Estado_FraAEAT(iLinea, clsGrid, False) ' Estado Incorrecto
                    End If
                End If

                If Not bSoloLectura Then
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, False) ' Envio Incorrecto
                End If

                Exit Sub
            Else

                If Not bSoloLectura Then
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, True) ' Envio Incorrecto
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
                        sbGrabar_Estado_FraAEAT(iLinea, clsGrid, False) ' Estado Incorrecto
                    End If

                    Exit Sub
                End If

            End If

            If InStr(txtRespuesta.Text, "<siiR:EstadoEnvio>Correcto</siiR:EstadoEnvio>") <> 0 Then
                If Not bSoloLectura Then
                    clsGrid.Text(iLinea, colEnvi) = "1"
                    sbGrabar_Envio_FraAEAT(iLinea, clsGrid, True)
                End If
            End If

            If InStr(txtRespuesta.Text, "<siiR:EstadoRegistro>Correcto</siiR:EstadoRegistro>") <> 0 Then
                If Not bSoloLectura Then
                    clsGrid.Text(iLinea, colAcep) = "1"
                    sbGrabar_Estado_FraAEAT(iLinea, clsGrid, True)
                End If

            End If



        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try
    End Sub


    Private Sub sbDetalleIVA_Xml(ByVal iLinea As String, ByVal iTipoIva As Integer, iResta As Integer, clsGrid As SicoClasesNET2013.clsGrid, txtCuota As String)

        Dim colBase As Integer, colIva As Integer, colImpIva As Integer, colRec As Integer, colImpRec As Integer
        Dim vCuotaDeducible As Double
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

            vCuotaDeducible = vCuotaDeducible + (clsGrid.Value(iLinea, colImpIva) + clsGrid.Value(iLinea, colImpRec)) * iResta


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


    Private Sub sbEnviar_Facturas(ByVal vSubDir As String, ByVal clsGrid As SicoClasesNET2013.clsGrid, Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic, ByVal sWsdl As String)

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


            Cert = fnSeleccionarCertificado()

            If IsNothing(Cert) Then
                Exit Sub
            End If

            ' Se hace envio de Facturas
            ' Creo el directorio de Respuestas

            If System.IO.Directory.Exists(sNombreDirectorio & "\" & vSubDir & "\RespuestasAEAT") = False Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\" & vSubDir & "\RespuestasAEAT")
            End If

            sDirRespuesta = sNombreDirectorio & "\" & vSubDir & "\RespuestasAEAT"

            For I = 1 To Grid.Rows - 1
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
                    Else
                        clsGrid.Text(I, colSel) = "0"
                    iErroneos = iErroneos + 1
                    pnEnv_02.Text = Format(iErroneos)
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
            sbOnERROR(Name, ex.ToString)
        End Try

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
                        sbGrabar_Fichero_FrasAEAT(CGrid2.Text(I, colFab), fnReemplazar(CGrid2.Text(I, colFra)), CGrid2.Text(I, ColFecha), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", CGrid2.Text(I, ColRectif), CGrid2.Text(I, ColFechaRec), CGrid2.Value(I, ColBaseRecti), CGrid2.Value(I, ColCuotaRecti), CGrid2.Value(I, ColRecaRecti))
                        'Grabar_Fichero_FrasAEAT Left$(CGrid1.Text(I, colFra), 2), mid$(CGrid1.Text(I, colFra), 4), CGrid1.Text(I, ColFecha), Left$(CGrid1.Text(I, ColCli), 8), mid$(CGrid1.Text(I, ColCli), 10), "", "0", "", "", "0", "", CGrid1.Text(I, ColRectif), CGrid1.Text(I, ColFechaRec), CGrid1.Text(I, ColBaseRecti), CGrid1.Text(I, ColCuotaRecti), CGrid1.Text(I, ColRecaRecti)

                        iProcesados = iProcesados + 1
                        XMLWriter.Flush()
                        vFicheroXML.Close()


                    End If
                End If
            Next I

            MsgBox(Format(iProcesados) & " Ficheros Xml Generados", MsgBoxStyle.Information)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbGenerar_Facturas_Compras()

        Dim sNombreFichero As String = ""
        Dim vTabla

        iProcesados = 0 : iCorrectos = 0 : iErroneos = 0

        Try

            If Not System.IO.Directory.Exists(sNombreDirectorio & "\RECIBIDAS") Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\RECIBIDAS")

            End If
            ' Aquí se van a generar las facturas que no esten enviadas ya.
            ' O las Facturas enviadas erroneamente.
            For I = 1 To Grid1.Rows - 1
                If CGrid1.Text(I, colFra) = "" Then Exit For

                If CGrid1.Text(I, colSel) = "1" Then
                    If CGrid1.Text(I, colEnvi) = "2" Or CGrid1.Text(I, colAcep) = "2" _
                    Or CGrid1.Text(I, colEnvi) = "3" Or CGrid1.Text(I, colAcep) = "3" Then

                        vTabla = CGrid1.Text(I, ColCli).ToString.Split("-")
                        sNombreFichero = sNombreDirectorio & "\RECIBIDAS\" & CGrid1.Text(I, colFab) & "-" & fnReemplazar(CGrid1.Text(I, colFra)) & "-" & vTabla(0) & ".XML"

                        '---- Formato XML ----
                        ' Se crea el fichero y el objeto para escribir el XML
                        vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
                        XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
                        XMLWriter.Formatting = Formatting.Indented

                        CGrid1.Text(I, colSel) = "0"

                        sbGenerar_Xml_compras(I)

                        CGrid1.Text(I, colXML) = "4"

                        CGrid1.Text(I, colCodErr) = ""
                        CGrid1.Text(I, colDesErr) = ""

                        vTabla = CGrid1.Text(I, ColCli).ToString.Split("-")
                        sbGrabar_Fichero_FrasAEAT(CGrid1.Text(I, colFab), fnReemplazar(CGrid1.Text(I, colFra)), CGrid1.Text(I, ColFecha), vTabla(0), vTabla(1), 0, "0", "", 0, "0", "", CGrid1.Text(I, ColRectif), CGrid1.Text(I, ColFechaRec), CGrid1.Value(I, ColBaseRecti), CGrid1.Value(I, ColCuotaRecti), CGrid1.Value(I, ColRecaRecti))
                        'Grabar_Fichero_FrasAEAT Left$(CGrid1.Text(I, colFra), 2), mid$(CGrid1.Text(I, colFra), 4), CGrid1.Text(I, ColFecha), Left$(CGrid1.Text(I, ColCli), 8), mid$(CGrid1.Text(I, ColCli), 10), "", "0", "", "", "0", "", CGrid1.Text(I, ColRectif), CGrid1.Text(I, ColFechaRec), CGrid1.Text(I, ColBaseRecti), CGrid1.Text(I, ColCuotaRecti), CGrid1.Text(I, ColRecaRecti)

                        iProcesados = iProcesados + 1
                        XMLWriter.Flush()
                        vFicheroXML.Close()


                    End If
                End If
            Next I

            MsgBox(Format(iProcesados) & " Ficheros Xml Generados", MsgBoxStyle.Information)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub


    Private Sub sbGenerar_Facturas_Ventas()

        Dim sNombreFichero As String = ""

        Dim vtabla

        iProcesados = 0 : iCorrectos = 0 : iErroneos = 0

        Try

            If Not System.IO.Directory.Exists(sNombreDirectorio & "\EMITIDAS") Then
                System.IO.Directory.CreateDirectory(sNombreDirectorio & "\EMITIDAS")

            End If
            ' Aquí se van a generar las facturas que no esten enviadas ya.
            ' O las Facturas enviadas erroneamente.
            For I = 1 To Grid.Rows - 1
                If CGrid.Text(I, colFra) = "" Then Exit For

                If CGrid.Text(I, colSel) = "1" Then
                    If CGrid.Text(I, colEnvi) = "2" Or CGrid.Text(I, colAcep) = "2" _
                    Or CGrid.Text(I, colEnvi) = "3" Or CGrid.Text(I, colAcep) = "3" Then


                        sNombreFichero = sNombreDirectorio & "\EMITIDAS\" & CGrid.Text(I, colFab) & "-" & fnReemplazar(CGrid.Text(I, colFra)) & ".XML"

                        '---- Formato XML ----
                        ' Se crea el fichero y el objeto para escribir el XML
                        vFicheroXML = New FileStream(sNombreFichero, FileMode.Create)
                        XMLWriter = New XmlTextWriter(vFicheroXML, System.Text.Encoding.Default)
                        XMLWriter.Formatting = Formatting.Indented


                        Try


                            CGrid.Text(I, colSel) = "0"

                            sbGenerar_Xml_ventas(I)

                            CGrid.Text(I, colXML) = "4"

                            CGrid.Text(I, colCodErr) = ""
                            CGrid.Text(I, colDesErr) = ""

                            vtabla = CGrid.Text(I, ColCli).ToString.Split("-")
                            sbGrabar_Fichero_FrasAEAT(CGrid.Text(I, colFab), fnReemplazar(CGrid.Text(I, colFra)), CGrid.Text(I, ColFecha), vtabla(0), vtabla(1), 0, "0", "", 0, "0", "", CGrid.Text(I, ColRectif), CGrid.Text(I, ColFechaRec), CGrid.Value(I, ColBaseRecti), CGrid.Value(I, ColCuotaRecti), CGrid.Value(I, ColRecaRecti))

                        Catch ex As Exception
                            sbOnERROR(Name, ex.ToString)
                        End Try

                        iProcesados = iProcesados + 1
                        XMLWriter.Flush()
                        vFicheroXML.Close()


                    End If
                End If
            Next I

            MsgBox(Format(iProcesados) & " Ficheros Xml Generados", MsgBoxStyle.Information)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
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


            If CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FB" Or CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FX" Or CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FT" Then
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

            ' *** Periodo Factura ***
            If SDbl(sVersion) <= 10 Then XMLWriter.WriteStartElement("sii:PeriodoImpositivo") Else XMLWriter.WriteStartElement("sii:PeriodoLiquidacion")
            XMLWriter.WriteElementString("sii:Ejercicio", vAnoCurso) 'Ejercicio
            XMLWriter.WriteElementString("sii:Periodo", CGrid2.Text(iLinea, ColFecha).ToString.Substring(3, 2)) 'Ejercicio
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion
            ' ****************************

            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("siiLR:IDFactura")
            XMLWriter.WriteStartElement("siiLR:IDEmisorFactura")
            If CGrid1.Text(iLinea, colPais) = "ES" And CGrid2.Text(iLinea, colTipoId) = "02" Then
                XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Nif
            Else
                XMLWriter.WriteStartElement("siiLR:IDOtro")
                XMLWriter.WriteElementString("sii:CodigoPais", CGrid2.Text(iLinea, colPais)) 'Pais
                XMLWriter.WriteElementString("sii:IDType", CGrid2.Text(iLinea, colTipoId)) 'Tipo
                XMLWriter.WriteElementString("sii:ID", CGrid2.Text(iLinea, colNifCli)) 'Id
                XMLWriter.WriteEndElement() ' sii:IDOtro
            End If
            XMLWriter.WriteEndElement() ' sii:IDEmisorFactura
            XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", CGrid2.Text(iLinea, colFra)) 'Numero factura
            XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(CGrid2.Text(iLinea, ColFecha), "/", "-")) 'Fecha
            XMLWriter.WriteEndElement() ' sii:IDFactura
            '****************************************

            '*** Datos Factura ***
            XMLWriter.WriteStartElement("siiLR:BienesInversion")
            XMLWriter.WriteElementString("sii:IdentificacioBien", fnReemplazar(CGrid2.Text(iLinea, ColNomCtaBienes)))
            XMLWriter.WriteElementString("sii:FechaIncioUtilizacion", Format(CGrid2.Text(iLinea, colFechaBinversion), "dd-mm-yyyy"))
            XMLWriter.WriteElementString("sii:ProrrataAnualDefinitiva", Replace(Format(CGrid2.Text(iLinea, colPorrata), "#0.00"), ",", "."))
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

    Private Sub sbGenerar_Xml_compras(ByVal iLinea As Integer)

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


            If CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FC" Or CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FD" Or CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FI" Or CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FE" Then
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

            If CGrid1.Text(iLinea, colPais) = "ES" Then
                If CGrid1.Text(iLinea, colInmueble) = "S" Then
                    sClaveRegimen = "12"
                Else
                    sClaveRegimen = "01"
                End If
            Else
                If CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FI" Then sClaveRegimen = "09"
                If CGrid1.Text(iLinea, 0).ToString.Substring(0, 2) = "FE" Then sClaveRegimen = "13"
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

            ' *** Periodo Factura ***
            If SDbl(sVersion) <= 10 Then XMLWriter.WriteStartElement("sii:PeriodoImpositivo") Else XMLWriter.WriteStartElement("sii:PeriodoLiquidacion")
            XMLWriter.WriteElementString("sii:Ejercicio", vAnoCurso) 'Ejercicio
            XMLWriter.WriteElementString("sii:Periodo", CGrid1.Text(iLinea, ColFecha).ToString.Substring(3, 2)) 'Ejercicio
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion
            ' ****************************

            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("siiLR:IDFactura")
            XMLWriter.WriteStartElement("siiLR:IDEmisorFactura")
            If CGrid1.Text(iLinea, colPais) = "ES" And CGrid1.Text(iLinea, colTipoId) = "02" Then
                XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Nif
            Else
                XMLWriter.WriteStartElement("siiLR:IDOtro")
                XMLWriter.WriteElementString("sii:CodigoPais", CGrid1.Text(iLinea, colPais)) 'Pais
                XMLWriter.WriteElementString("sii:IDType", CGrid1.Text(iLinea, colTipoId)) 'Tipo
                XMLWriter.WriteElementString("sii:ID", CGrid1.Text(iLinea, colNifCli)) 'Id
                XMLWriter.WriteEndElement() ' sii:IDOtro
            End If
            XMLWriter.WriteEndElement() ' sii:IDEmisorFactura
            XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", CGrid1.Text(iLinea, colFra)) 'Numero factura
            XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(CGrid1.Text(iLinea, ColFecha), "/", "-")) 'Fecha
            XMLWriter.WriteEndElement() ' sii:IDFactura
            '****************************************

            '*** Datos Factura ***
            XMLWriter.WriteStartElement("siiLR:FacturaRecibida")

            XMLWriter.WriteElementString("sii:TipoFactura", sTipoFactura) ' Tipo Factura

            If CGrid1.Text(iLinea, colFab).ToString.Substring(0, 2) = "AC" Or CGrid1.Text(iLinea, colFab).ToString.Substring(0, 2) = "AD" Or CGrid1.Text(iLinea, colFab).ToString.Substring(0, 2) = "AI" Or CGrid1.Text(iLinea, colFab).ToString.Substring(0, 2) = "AE" Then ' Si es Fra Rectificativa.
                If Trim(CGrid1.Text(iLinea, ColRectif)) = "" Then
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "I")

                Else
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "S")
                    XMLWriter.WriteStartElement("siiLR:FacturasRectificadas")
                    XMLWriter.WriteStartElement("sii:IDFacturaRectificada")
                    XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", CGrid1.Text(iLinea, ColRectif))
                    XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(CGrid1.Text(iLinea, ColFechaRec), "/", "-")) 'Fecha
                    XMLWriter.WriteEndElement() ' sii:IDFacturaRectificada
                    XMLWriter.WriteEndElement() ' sii:FacturasRectificadas

                    XMLWriter.WriteStartElement("sii:ImporteRectificacion")
                    XMLWriter.WriteElementString("sii:BaseRectificada", Replace(Format(CGrid1.Text(iLinea, ColBaseRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRectificada", Replace(Format(CGrid1.Text(iLinea, ColCuotaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRecargoRectificado", Replace(Format(CGrid1.Text(iLinea, ColRecaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteEndElement() ' sii:ImporteRectificacion
                End If
                ' Si es factura Rectificativa. Puede llevar la factura a la que rectifica. Es Opcional y va aqui.
            End If

            XMLWriter.WriteElementString("sii:ClaveRegimenEspecialOTrascendencia", sClaveRegimen) ' 01 Regimen Comun
            'TextoXml.WriteLine "<sii:ImporteTotal>" & Replace(Format(CGrid.Value(iLinea, colTotal) * iResta, "#0.00"), ",", ".") & "</sii:ImporteTotal>"
            '*TextoXml.WriteLine "<sii:DescripcionOperacion>" & "" & "</sii:DescripcionOperacion>"

            '*TextoXml.WriteLine "<sii:DescripcionOperacion>" & "VENTA " & CGrid.Text(iLinea, 0) & "</sii:DescripcionOperacion>"
            XMLWriter.WriteElementString("sii:DescripcionOperacion", "Compras")

            ' *** Datos Cliente Factura ***
            ' Si el cliente no tiene nif no lo grabamos
            If Trim(CGrid1.Text(iLinea, colNifCli)) <> "" Then

                XMLWriter.WriteStartElement("sii:Contraparte")
                XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(Mid(CGrid1.Text(iLinea, ColCli), 10)))

                ' Si es de españa y el tipo es nif. Se pone este.
                If CGrid1.Text(iLinea, colPais) = "ES" And CGrid1.Text(iLinea, colTipoId) = "02" Then
                    XMLWriter.WriteElementString("sii:NIF", CGrid1.Text(iLinea, colNifCli))

                Else
                    ' SIno se identifica con IdOtro
                    XMLWriter.WriteStartElement("sii:IDOtro")
                    XMLWriter.WriteElementString("sii:CodigoPais", CGrid1.Text(iLinea, colPais))
                    XMLWriter.WriteElementString("sii:IDType", CGrid1.Text(iLinea, colTipoId))
                    XMLWriter.WriteElementString("sii:ID", CGrid1.Text(iLinea, colNifCli))
                    XMLWriter.WriteEndElement() ' sii:IDOtro
                End If
                XMLWriter.WriteEndElement() ' sii:Contraparte

            End If
            ' ***********************************************************************

            ' *** Desglose Factura ***
            XMLWriter.WriteStartElement("sii:DesgloseFactura")
            If CGrid1.Text(iLinea, colFab).ToString.Substring(0, 2) = "FD" Or CGrid1.Text(iLinea, colFab).ToString.Substring(0, 2) = "AD" Then
                sTipoDesgloseIni = "sii:InversionSujetoPasivo"
            Else
                sTipoDesgloseIni = "sii:DesgloseIVA"
            End If
            XMLWriter.WriteStartElement(sTipoDesgloseIni)
            ' *** Aquí se meten los distintos Ivas según tengan Base ***
            If SDbl(CGrid1.Value(iLinea, colBase1)) <> 0 Then sbDetalleIVA_Xml(iLinea, 1, iResta, CGrid1, "CuotaSoportada") ' Iva 1
            If SDbl(CGrid1.Value(iLinea, colBase2)) <> 0 Then sbDetalleIVA_Xml(iLinea, 2, iResta, CGrid1, "CuotaSoportada") ' Iva 2
            If SDbl(CGrid1.Value(iLinea, colBase3)) <> 0 Then sbDetalleIVA_Xml(iLinea, 3, iResta, CGrid1, "CuotaSoportada") ' Iva 3
            XMLWriter.WriteEndElement() 'sii:TipoDesglose
            XMLWriter.WriteEndElement() 'sii:DesgloseFactura


            ' *** Datos Cliente Factura ***
            XMLWriter.WriteStartElement("sii:Contraparte")
            XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(Mid(CGrid1.Text(iLinea, ColCli), 10)))
            ' Si es de españa y el tipo es nif. Se pone este.
            If CGrid1.Text(iLinea, colPais) = "ES" And CGrid1.Text(iLinea, colTipoId) = "02" Then
                XMLWriter.WriteElementString("sii:NIF", CGrid1.Text(iLinea, colNifCli))

            Else
                ' SIno se identifica con IdOtro
                XMLWriter.WriteStartElement("sii:IDOtro")
                XMLWriter.WriteElementString("sii:CodigoPais", CGrid1.Text(iLinea, colPais))
                XMLWriter.WriteElementString("sii:IDType", CGrid1.Text(iLinea, colTipoId))
                XMLWriter.WriteElementString("sii:ID", CGrid1.Text(iLinea, colNifCli))
                XMLWriter.WriteEndElement() 'sii:IDOtro
            End If
            XMLWriter.WriteEndElement() 'sii:Contraparte

            If sClaveRegimen = "14" Then
                XMLWriter.WriteElementString("sii:FechaRegContable", "E2")
                XMLWriter.WriteElementString("sii:CuotaDeducible", Format(Now.Date, "dd-mm-yyyy"))
            Else
                XMLWriter.WriteElementString("sii:FechaRegContable", Format(CGrid1.Text(iLinea, 1), "dd-mm-yyyy"))
                XMLWriter.WriteElementString("sii:CuotaDeducible", Replace(Format(dCuotaDeducible, "#0.00"), ",", "."))
            End If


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
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbGenerar_Xml_ventas(ByVal iLinea As Integer)

        Try

            Dim sTipoFactura As String = ""
            Dim iResta As Integer = 0
            Dim sClaveRegimen As String = ""
            Dim sTipoDesgloseIni As String = ""
            Dim sTipoDesgloseFin As String = ""
            Dim sPrestacionServiciosIni As String = ""
            Dim sPrestacionServiciosFin As String = ""

            'sVersion = "0.7"



            If CGrid.Text(iLinea, 0).ToString.Substring(0, 2) = "FV" Then
                If Trim(CGrid.Text(iLinea, colNifCli)) <> "" Then
                    sTipoFactura = "F1" ' Factura
                Else
                    sTipoFactura = "F4" ' Factura Resumen
                End If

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
            '* 16 Primer semestre 2017

            If CGrid.Text(iLinea, colPais) = "ES" Then sClaveRegimen = "01" Else sClaveRegimen = "02"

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
            XMLWriter.WriteElementString("sii:Ejercicio", vAnoCurso) 'Ejercicio
            XMLWriter.WriteElementString("sii:Periodo", CGrid.Text(iLinea, ColFecha).ToString.Substring(3, 2)) 'Ejercicio
            XMLWriter.WriteEndElement() ' sii:PeriodoImpositivo/PeriodoLiquidacion
            ' ****************************

            ' *** Identificacion Factura ***
            XMLWriter.WriteStartElement("siiLR:IDFactura")
            XMLWriter.WriteStartElement("siiLR:IDEmisorFactura")
            XMLWriter.WriteElementString("sii:NIF", vCIFEmpre) 'Nif
            XMLWriter.WriteEndElement() ' sii:IDEmisorFactura
            XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", CGrid.Text(iLinea, colFra)) 'Numero factura
            XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(CGrid.Text(iLinea, ColFecha), "/", "-")) 'Fecha
            XMLWriter.WriteEndElement() ' sii:IDFactura
            '****************************************

            '*** Datos Factura ***
            XMLWriter.WriteStartElement("siiLR:FacturaExpedida")

            XMLWriter.WriteElementString("sii:TipoFactura", sTipoFactura) ' Tipo Factura

            If CGrid.Text(iLinea, colFab).ToString.Substring(0, 2) <> "FV" Then ' Si es Fra Rectificativa. La hago por Diferencia.
                If Trim(CGrid.Text(iLinea, ColRectif)) = "" Then
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "I")

                Else
                    XMLWriter.WriteElementString("sii:TipoRectificativa", "S")
                    XMLWriter.WriteStartElement("siiLR:FacturasRectificadas")
                    XMLWriter.WriteStartElement("sii:IDFacturaRectificada")
                    XMLWriter.WriteElementString("sii:NumSerieFacturaEmisor", CGrid.Text(iLinea, ColRectif))
                    XMLWriter.WriteElementString("sii:FechaExpedicionFacturaEmisor", Replace(CGrid.Text(iLinea, ColFechaRec), "/", "-")) 'Fecha
                    XMLWriter.WriteEndElement() ' sii:IDFacturaRectificada
                    XMLWriter.WriteEndElement() ' sii:FacturasRectificadas

                    XMLWriter.WriteStartElement("sii:ImporteRectificacion")
                    XMLWriter.WriteElementString("sii:BaseRectificada", Replace(Format(CGrid.Text(iLinea, ColBaseRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRectificada", Replace(Format(CGrid.Text(iLinea, ColCuotaRecti), "#0.00"), ",", "."))
                    XMLWriter.WriteElementString("sii:CuotaRecargoRectificado", Replace(Format(CGrid.Text(iLinea, ColRecaRecti), "#0.00"), ",", "."))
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
            If Trim(CGrid.Text(iLinea, colNifCli)) <> "" Then

                XMLWriter.WriteStartElement("sii:Contraparte")
                XMLWriter.WriteElementString("sii:NombreRazon", fnReemplazar(Mid(CGrid.Text(iLinea, ColCli), 10)))

                ' Si es de españa y el tipo es nif. Se pone este.
                If CGrid.Text(iLinea, colPais) = "ES" And CGrid.Text(iLinea, colTipoId) = "02" Then
                    XMLWriter.WriteElementString("sii:NIF", CGrid.Text(iLinea, colNifCli))

                Else
                    ' SIno se identifica con IdOtro
                    XMLWriter.WriteStartElement("sii:IDOtro")
                    XMLWriter.WriteElementString("sii:CodigoPais", CGrid.Text(iLinea, colPais))
                    XMLWriter.WriteElementString("sii:IDType", CGrid.Text(iLinea, colTipoId))
                    XMLWriter.WriteElementString("sii:ID", CGrid.Text(iLinea, colNifCli))
                    XMLWriter.WriteEndElement() ' sii:IDOtro
                End If
                XMLWriter.WriteEndElement() ' sii:Contraparte

            End If
            ' ***********************************************************************

            ' *** Desglose Factura ***
            XMLWriter.WriteStartElement("sii:TipoDesglose")
            ' Si no es de españa y no es nif el tipo de desglose es por operacion de Prestacion de Servicios
            ' Si es factura o abono normal, no es nif( Extrajero) o nif empiece por N
            If (sTipoFactura = "F1" Or sTipoFactura = "R1") And (CGrid.Text(iLinea, colTipoId) <> "02" Or (CGrid.Text(iLinea, colTipoId) = "02" And CGrid.Text(iLinea, colNifCli).ToString.Substring(0, 1) = "N")) Then
                sTipoDesgloseIni = "sii:DesgloseTipoOperacion"
                sPrestacionServiciosIni = "sii:Entrega"
            Else
                sTipoDesgloseIni = "sii:DesgloseFactura"
                sPrestacionServiciosIni = ""
            End If

            XMLWriter.WriteStartElement(sTipoDesgloseIni)
            If Trim(sPrestacionServiciosIni) <> "" Then XMLWriter.WriteStartElement(sPrestacionServiciosIni)
            XMLWriter.WriteStartElement("sii:Sujeta")

            If sClaveRegimen = "02" Then ' Si es Exportacion no lleva iva

                XMLWriter.WriteStartElement("sii:Exenta")
                XMLWriter.WriteStartElement("sii:DetalleExenta") ' Mod 14/08/2018. Ver 1.1
                XMLWriter.WriteElementString("sii:CausaExencion", "E2")
                XMLWriter.WriteElementString("sii:BaseImponible", Replace(Format(CGrid.Value(iLinea, colBase1) + CGrid.Value(iLinea, colBase2) + CGrid.Value(iLinea, colBase3) * iResta, "#0.00"), ",", "."))
                XMLWriter.WriteEndElement() 'sii:DetalleExenta
                XMLWriter.WriteEndElement() 'sii:Exenta
            Else
                XMLWriter.WriteStartElement("sii:NoExenta")

                If CGrid.Text(iLinea, ColSujetoPasivo) <> "S" Then
                    XMLWriter.WriteElementString("sii:TipoNoExenta", "S1")
                Else
                    XMLWriter.WriteElementString("sii:TipoNoExenta", "S2")
                End If

                XMLWriter.WriteStartElement("sii:DesgloseIVA")

                ' Si la factura tiene importe 0 le grabo la linea del primer Iva con Importe 0
                If CGrid.Value(iLinea, colBase1) + CGrid.Value(iLinea, colBase2) + CGrid.Value(iLinea, colBase3) = 0 Then
                    sbDetalleIVA_Xml(iLinea, 1, iResta, CGrid, "CuotaRepercutida") ' Iva 1
                Else
                    ' *** Aquí se meten los distintos Ivas según tengan Base ***
                    If SDbl(CGrid.Value(iLinea, colBase1)) <> 0 Then sbDetalleIVA_Xml(iLinea, 1, iResta, CGrid, "CuotaRepercutida") ' Iva 1
                    If SDbl(CGrid.Value(iLinea, colBase2)) <> 0 Then sbDetalleIVA_Xml(iLinea, 2, iResta, CGrid, "CuotaRepercutida") ' Iva 2
                    If SDbl(CGrid.Value(iLinea, colBase3)) <> 0 Then sbDetalleIVA_Xml(iLinea, 3, iResta, CGrid, "CuotaRepercutida") ' Iva 3
                End If

                XMLWriter.WriteEndElement() 'sii:DesgloseIva
                XMLWriter.WriteEndElement() 'sii:NoExenta
            End If


            XMLWriter.WriteEndElement() 'sii:Sujeta
            If Trim(sPrestacionServiciosIni) <> "" Then XMLWriter.WriteEndElement() 'sii:Entrega
            XMLWriter.WriteEndElement() 'sii:DesgloseTipoOperacion/sii:DesgloseFactura



            XMLWriter.WriteEndElement() 'sii:TipoDesglose
            '*********************************************

            XMLWriter.WriteEndElement() ' siiLR:FacturaExpedida
            '*************************************************

            XMLWriter.WriteEndElement() ' siiLR:RegistroLRFacturasEmitidas
            ' ****************************************************************************************


            ' **** Fin del Fichero. Cierre de todos los grupos abiertos **************************************
            XMLWriter.WriteEndElement() ' siiLR:SuministroLRFacturasEmitidas
            XMLWriter.WriteEndElement() ' Soapenv:Body
            XMLWriter.WriteEndElement() ' Soapenv:Envelope
            ' *****************************************************************************

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbGrabar_Envio_FraAEAT(ByVal iLinea As Integer, ByVal clsGrid As SicoClasesNET2013.clsGrid, Optional ByVal sEstado As Boolean = False)

        Dim vTabla

        Dim vRegFra As DataRow
        Dim vSQL As String = ""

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

    Private Sub sbGrabar_Estado_FraAEAT(ByVal iLinea As Integer, ByVal clsGrid As SicoClasesNET2013.clsGrid, Optional ByVal sEstado As Boolean = False)

        Dim vTabla

        Dim vRegFra As DataRow
        Dim vSQL As String = ""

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

                End If


            End If



        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString())
        End Try



    End Sub

    Private Sub sbGrabar_Fichero_FrasAEAT(ByVal vTipoFra As String, ByVal vNumeroFtra As String, ByVal vFechaFtra As String, ByVal vCliente As String, ByVal vNomcli As String, ByVal vEnviada As Integer, ByVal vFechaEnvio As String, ByVal vHoraEnvio As String, ByVal vAceptada As Integer, ByVal vFechaAceptada As String, ByVal vHoraAceptada As String, ByVal vDocuRectificativa As String, ByVal vFechaRecti As String, ByVal vBaseRecti As Double, vCuotaRecti As Double, ByVal vRecRecti As Double)

        Dim vRegFra As DataRow
        Dim vSQL As String = ""

        Try

            vSQL = "SELECT * FROM " & lsTablas(iFacAeat).Tabla_Parseada & " WHERE Tipo_Ftra='" & vTipoFra & "' AND Numero_Ftra='" & vNumeroFtra & "' AND Cliente='" & vCliente & "'"


            vRegFra = lsTablas(iFacAeat).LeerRegistro_GetRow(vSQL)

            If Not IsNothing(vRegFra) Then

                vSQL = "UPDATE " & lsTablas(iFacAeat).Tabla_Parseada & " SET Enviada=" & vEnviada & ", Fecha_Envio=" & vFechaEnvio & ", Hora_Envio='" & vHoraEnvio & "',Aceptada=" & vAceptada & ",Fecha_Aceptada=" & vFechaAceptada & ",Hora_Aceptada='" & vHoraAceptada & "'"
                vSQL = vSQL & ",Documento_Rectificativa='" & vDocuRectificativa & "', Fecha_Rectificativa=" & fnValidaFecha(vFechaRecti, SentidoFecha.F_Grabar) & ",Base_Rectificativa=" & vBaseRecti & ",Cuota_Rectificativa=" & vCuotaRecti & ",Recargo_Rectificativa=" & vRecRecti
                vSQL = vSQL & " WHERE Tipo_Ftra='" & vTipoFra & "' AND Numero_Ftra='" & vNumeroFtra & "' AND Cliente='" & vCliente & "'"

                If lsTablas(iFacAeat).Ejecuta_SQL_Conexion(vSQL) = False Then

                    MsgBox("Error al actualizar línea: " & lsTablas(iFacAeat).ErrorMsg, MsgBoxStyle.Critical)
                    sbERRORES(lsTablas(iFacAeat), Name, "[Tabla=" & lsTablas(iFacAeat).Tabla_Parseada & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)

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
                    MsgBox("Error al grabar Factura AETA.", MsgBoxStyle.Critical)
                    Exit Sub
                End If

            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer_Facturas_Ventas(Optional ByVal bSoloErroneos As Boolean = False)

        Dim dTotalFra As Double = 0
        Dim vSQL As String = ""



        'Panel.Enabled = False
        'Botonera.ENABLED = False

        CGrid.Borra_Grid()

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()


        Tab.SelectTab(0)
        Application.DoEvents()
        PanelPantalla.Texto = "Facturas de Ventas"
        PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
        PanelPantalla.AutoCentrado = True
        Application.DoEvents()

        pnFrasLeidas.Text = ""

        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = "Fecha_Asiento>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Asiento<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"
        Dim vSQLNOmbreCli As String = "isnull((Select Nombre_Comercial from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As NomComercialcli”
        Dim vSQLPaisCli As String = "isnull((Select Pais from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As Pais”
        Dim vSQLCtaInmueble As String = "isnull((Select Cta_Arrendamiento from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As CtaInmueble”

        Dim vSQLClientaAeat As String = "isnull((Select Cliente from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'') As CodCliAeat”
        Dim vSQLEnviadaAeat As String = "isnull((Select Enviada from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'') As EnviadaAeat”
        Dim vSQLAceptadaAeat As String = "isnull((Select Aceptada from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'') As AceptadaAeat”
        Dim vSQLFtraRectificativa As String = "isnull((Select Documento_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab And Numero_ftra=Replace(m.Documento,'/','-') And Cliente=m.Sub_Cta),'') As FtraRectificactiva”
        Dim vSQLFechaFtraRecitificativa As String = "isnull((Select Fecha_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'0') As FechaRectificativa”
        Dim vSQLBaseFtraRecitificativa As String = "isnull((Select Base_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'0') As BaseRectificativa”
        Dim vSQLCuotaFtraRecitificativa As String = "isnull((Select Cuota_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'0') As CuotaRectificativa”
        Dim vSQLrecargoFtraRecitificativa As String = "isnull((Select Recargo_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=Replace(m.Documento,'/','-') and Cliente=m.Sub_Cta),'0') As RecargoRectificativa”

        '---- incluirlas en la sentencia SQL cuando se añadan los campos a la tabla --------------------- #eate#
        Dim vSQLImportePorceReteAbono = "isnull((select PorceRet from " & sqlConexion.Database & ".dbo." & lsTablas(Iresu).Tabla_Parseada & " where TipoDoc='A' and serie=SUBSTRING(m.Documento,1,3) and numero=SUBSTRING(m.Documento,7,6)),'0') as PorceReteAbono”
        Dim vSQLImporteReteAbono = "isnull((select ImporteRet from " & sqlConexion.Database & ".dbo." & lsTablas(Iresu).Tabla_Parseada & " where TipoDoc='A' and serie=SUBSTRING(m.Documento,1,3) and numero=SUBSTRING(m.Documento,7,6)),'0') as ImporteReteAbono”
        Dim vSQLSujetoPasivoAbono = "isnull((select SujetoPasivo from " & sqlConexion.Database & ".dbo." & lsTablas(Iresu).Tabla_Parseada & " where TipoDoc='A' and serie=SUBSTRING(m.Documento,1,3) and numero=SUBSTRING(m.Documento,7,6)),'') as SujetoPasivoAbono”
        Dim vSQLImportePorceReteFtra = "isnull((select PorceRet from " & sqlConexion.Database & ".dbo." & lsTablas(Iresu).Tabla_Parseada & " where TipoDoc='F' and serie=SUBSTRING(m.Documento,1,3) and numero=SUBSTRING(m.Documento,7,6)),'0') as PorceReteFtra”
        Dim vSQLSujetoPasivoFtra = "isnull((select SujetoPasivo from " & sqlConexion.Database & ".dbo." & lsTablas(Iresu).Tabla_Parseada & " where TipoDoc='F' and serie=SUBSTRING(m.Documento,1,3) and numero=SUBSTRING(m.Documento,7,6)),'') as SujetoPasivoFtra”
        '------------------------------------------------------------------------------------------------

        Dim vSQLImporteReteFtra = "isnull((select ImporteRet from " & sqlConexion.Database & ".dbo." & lsTablas(Iresu).Tabla_Parseada & " where TipoDoc='F' and serie=SUBSTRING(m.Documento,1,3) and numero=SUBSTRING(m.Documento,7,6)),'0') as ImporteReteFtra”

        'vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & "," & vSQLImporteReteFtra & ", * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FV' or Fab='AV') ORDER BY Fecha_Asiento"
        vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & "," & vSQLImporteReteFtra & "," & vSQLImporteReteAbono & "," & vSQLImportePorceReteFtra & "," & vSQLImportePorceReteAbono & "," & vSQLSujetoPasivoFtra & "," & vSQLSujetoPasivoAbono & ", * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FV' or Fab='AV') ORDER BY Fecha_Asiento"

        lsTablasSiconta(iMoviSiconta).Lector_Cargar(vSQL)


        Try

            Do Until lsTablasSiconta(iMoviSiconta).Lector.Read = False

                vLineaGrid = vLineaGrid + 1

                Grid(vLineaGrid, colFab) = lsTablasSiconta(iMoviSiconta).Lector("Fab")
                Grid(vLineaGrid, colFra) = Replace(lsTablasSiconta(iMoviSiconta).Lector("Documento"), "/", "-")
                Grid(vLineaGrid, ColFecha) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento").ToString, SentidoFecha.F_Leer)
                Grid(vLineaGrid, ColCli) = lsTablasSiconta(iMoviSiconta).Lector("Sub_Cta") & "-" & lsTablasSiconta(iMoviSiconta).Lector("NomComercialcli")
                Grid(vLineaGrid, ColRectif) = lsTablasSiconta(iMoviSiconta).Lector("FtraRectificactiva")

                '---- Si es un abono y no tiene nada hay que leer de la cabecera de albaranes para sacar el numero de la factura rectificativa y añadirlo al fichero de facturas AEAT ------ #eate#
                '#aki#

                '---------------------------------------------------------------------------------------------------------------------------------------------------------------------------

                CGrid.Text(vLineaGrid, colEnvi) = "2"
                CGrid.Text(vLineaGrid, colAcep) = "2"
                CGrid.Text(vLineaGrid, colSel) = "0"


                If lsTablasSiconta(iMoviSiconta).Lector("CodCliAeat") <> "" Then
                    If lsTablasSiconta(iMoviSiconta).Lector("EnviadaAeat") = True Then
                        CGrid.Text(vLineaGrid, colEnvi) = "1"
                    ElseIf lsTablasSiconta(iMoviSiconta).Lector("EnviadaAeat") = False Then
                        CGrid.Text(vLineaGrid, colEnvi) = "3"
                    End If

                    If lsTablasSiconta(iMoviSiconta).Lector("AceptadaAeat") = True Then
                        CGrid.Text(vLineaGrid, colAcep) = "1"
                        CGrid.Text(vLineaGrid, colSel) = "2"
                    ElseIf lsTablasSiconta(iMoviSiconta).Lector("AceptadaAeat") = False Then
                        CGrid.Text(vLineaGrid, colAcep) = "3"
                    End If
                End If


                Grid(vLineaGrid, ColFechaRec) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("FechaRectificativa"), SentidoFecha.F_Leer)
                Grid(vLineaGrid, ColBaseRecti) = lsTablasSiconta(iMoviSiconta).Lector("BaseRectificativa")
                Grid(vLineaGrid, ColBaseRecti) = lsTablasSiconta(iMoviSiconta).Lector("CuotaRectificativa")
                Grid(vLineaGrid, ColRecaRecti) = lsTablasSiconta(iMoviSiconta).Lector("RecargoRectificativa")


                Grid(vLineaGrid, colNifCli) = lsTablasSiconta(iMoviSiconta).Lector("Nif")

                If lsTablasSiconta(iMoviSiconta).Lector("Pais") <> "" Then
                    If lsTablasSiconta(iMoviSiconta).Lector("Pais") = "ES" Then
                        Grid(vLineaGrid, colPais) = lsTablasSiconta(iMoviSiconta).Lector("Pais")
                        Grid(vLineaGrid, colTipoId) = "02"
                    Else
                        Grid(vLineaGrid, colPais) = lsTablasSiconta(iMoviSiconta).Lector("Pais")
                        Grid(vLineaGrid, colTipoId) = "04"
                    End If
                Else
                    Grid(vLineaGrid, colPais) = "ES"
                    Grid(vLineaGrid, colTipoId) = "02"
                End If


                Grid(vLineaGrid, colInmueble) = lsTablasSiconta(iMoviSiconta).Lector("CtaInmueble")

                ' leo las Lineas del Asiento
                sBLeer_Lineas_asiento(lsTablasSiconta(iMoviSiconta).Lector("N_Asiento"))


                Dim vPos As Integer = 0

                For I As Integer = 0 To UBound(CodigoIva)
                    If CodigoIva(I, 0) <> 0 Then
                        Select Case vPos
                            Case 0
                                Grid(vLineaGrid, colBase1) = CodigoIva(I, 1)
                                Grid(vLineaGrid, colIva1) = CodigoIva(I, 2)
                                Grid(vLineaGrid, colImpIva1) = CodigoIva(I, 4)
                                Grid(vLineaGrid, colRec1) = CodigoIva(I, 7)
                                Grid(vLineaGrid, colImpRec1) = CodigoIva(I, 6)
                                vPos = vPos + 1
                            Case 1
                                Grid(vLineaGrid, colBase2) = CodigoIva(I, 1)
                                Grid(vLineaGrid, colIva2) = CodigoIva(I, 2)
                                Grid(vLineaGrid, colImpIva2) = CodigoIva(I, 4)
                                Grid(vLineaGrid, colRec2) = CodigoIva(I, 7)
                                Grid(vLineaGrid, colImpRec2) = CodigoIva(I, 6)
                                vPos = vPos + 1
                            Case 2
                                Grid(vLineaGrid, colBase3) = CodigoIva(I, 1)
                                Grid(vLineaGrid, colIva3) = CodigoIva(I, 2)
                                Grid(vLineaGrid, colImpIva3) = CodigoIva(I, 4)
                                Grid(vLineaGrid, colRec3) = CodigoIva(I, 7)
                                Grid(vLineaGrid, colImpRec3) = CodigoIva(I, 6)
                                vPos = vPos + 1
                        End Select
                    End If
                Next I


                Grid(vLineaGrid, colSup) = 0
                Grid(vLineaGrid, colReten) = 0
                Grid(vLineaGrid, colImpReten) = 0
                Grid(vLineaGrid, ColSujetoPasivo) = ""

                '---- descomentar cuando se incluya en las tablas -------------------------------------------------- #eate#
                If lsTablasSiconta(iMoviSiconta).Lector("Fab") = "FV" Then
                    Grid(vLineaGrid, colReten) = lsTablasSiconta(iMoviSiconta).Lector("PorceReteFtra") '0 'lsTablasSiconta(iMoviSiconta).Lector("PorceReteFtra")
                    Grid(vLineaGrid, colImpReten) = lsTablasSiconta(iMoviSiconta).Lector("ImporteReteFtra")
                    Grid(vLineaGrid, ColSujetoPasivo) = lsTablasSiconta(iMoviSiconta).Lector("SujetoPasivoFtra") '"" 'lsTablasSiconta(iMoviSiconta).Lector("SujetoPasivoFtra")
                Else
                    Grid(vLineaGrid, colReten) = lsTablasSiconta(iMoviSiconta).Lector("PorceReteAbono") '0 'lsTablasSiconta(iMoviSiconta).Lector("PorceReteAbono")
                    Grid(vLineaGrid, colImpReten) = lsTablasSiconta(iMoviSiconta).Lector("ImporteReteAbono") '0 'lsTablasSiconta(iMoviSiconta).Lector("ImporteReteAbono")
                    Grid(vLineaGrid, ColSujetoPasivo) = lsTablasSiconta(iMoviSiconta).Lector("SujetoPasivoAbono") '"" 'lsTablasSiconta(iMoviSiconta).Lector("SujetoPasivoAbono")
                End If
                '--------------------------------------------------------------------------------------------------------

                Grid(vLineaGrid, colTotal) = lsTablasSiconta(iMoviSiconta).Lector("Importe")
                Grid(vLineaGrid, ColFechaFtra) = lsTablasSiconta(iMoviSiconta).Lector("Fecha_Factura")
                Grid(vLineaGrid, colCodErr) = ""
                Grid(vLineaGrid, colDesErr) = ""



            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


        Grid.EndUpdate()


        Grid.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If Grid.Rows > CGrid.NumLineas Then
            Grid.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Application.DoEvents()




        lsTablasSiconta(iMoviSiconta).Lector.Close()

        If Grid.Rows > 1 Then sbListar_FicherosRespuesta(1, CGrid)

        'PanelPantalla.Left = -1000000



    End Sub


    Private Sub sbLeer_Facturas_Compras(Optional ByVal bSoloErroneos As Boolean = False)

        Dim dTotalFra As Double = 0
        Dim vSQL As String = ""



        'Panel.Enabled = False
        'Botonera.ENABLED = False

        CGrid1.Borra_Grid()

        Grid1.ScrollBars = ScrollBars.None
        Grid1.EndUpdate()
        Grid1.Rows = 1000000
        Grid1.BeginUpdate()


        Tab.SelectTab(1)
        Application.DoEvents()
        PanelPantalla.Texto = "Facturas de Compras"
        PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
        Application.DoEvents()

        'PanelPantalla.AutoCentrado = True

        pnFrasLeidas.Text = ""

        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = "Fecha_Asiento>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Asiento<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"
        Dim vSQLNOmbreCli As String = "isnull((Select Nombre_Comercial from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As NomComercialcli”
        Dim vSQLPaisCli As String = "isnull((Select Pais from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As Pais”
        Dim vSQLCtaInmueble As String = "isnull((Select Cta_Arrendamiento from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As CtaInmueble”
        Dim vSQLClientaAeat As String = "isnull((Select Cliente from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As CodCliAeat”
        Dim vSQLEnviadaAeat As String = "isnull((Select Enviada from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As EnviadaAeat”
        Dim vSQLAceptadaAeat As String = "isnull((Select Aceptada from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As AceptadaAeat”
        Dim vSQLFtraRectificativa As String = "isnull((Select Documento_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab And Numero_ftra=m.Documento And Cliente=m.Sub_Cta),'') As FtraRectificactiva”
        Dim vSQLFechaFtraRecitificativa As String = "isnull((Select Fecha_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As FechaRectificativa”
        Dim vSQLBaseFtraRecitificativa As String = "isnull((Select Base_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As BaseRectificativa”
        Dim vSQLCuotaFtraRecitificativa As String = "isnull((Select Cuota_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As CuotaRectificativa”
        Dim vSQLrecargoFtraRecitificativa As String = "isnull((Select Recargo_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As RecargoRectificativa”

        vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & ", * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FC' or Fab='AC' or Fab='FD' or Fab='AD' or Fab='FE' or Fab='AE' or Fab='FI' or Fab='AI') ORDER BY Fecha_Asiento"


        lsTablasSiconta(iMoviSiconta).Lector_Cargar(vSQL)


        Try

            Do Until lsTablasSiconta(iMoviSiconta).Lector.Read = False

                vLineaGrid = vLineaGrid + 1

                Grid1(vLineaGrid, colFab) = lsTablasSiconta(iMoviSiconta).Lector("Fab")
                Grid1(vLineaGrid, colFra) = lsTablasSiconta(iMoviSiconta).Lector("Documento")
                Grid1(vLineaGrid, ColFecha) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento").ToString, SentidoFecha.F_Leer)
                Grid1(vLineaGrid, ColCli) = lsTablasSiconta(iMoviSiconta).Lector("Sub_Cta") & "-" & lsTablasSiconta(iMoviSiconta).Lector("NomComercialcli")
                Grid1(vLineaGrid, ColRectif) = lsTablasSiconta(iMoviSiconta).Lector("FtraRectificactiva")

                CGrid1.Text(vLineaGrid, colEnvi) = "2"
                CGrid1.Text(vLineaGrid, colAcep) = "2"
                CGrid1.Text(vLineaGrid, colSel) = "0"

                If lsTablasSiconta(iMoviSiconta).Lector("CodCliAeat") <> "" Then
                    If lsTablasSiconta(iMoviSiconta).Lector("EnviadaAeat") = True Then
                        CGrid1.Text(vLineaGrid, colEnvi) = "1"
                    ElseIf lsTablasSiconta(iMoviSiconta).Lector("EnviadaAeat") = False Then
                        CGrid1.Text(vLineaGrid, colEnvi) = "3"
                    End If

                    If lsTablasSiconta(iMoviSiconta).Lector("AceptadaAeat") = True Then
                        CGrid1.Text(vLineaGrid, colAcep) = "1"
                        CGrid1.Text(vLineaGrid, colSel) = "2"
                    ElseIf lsTablasSiconta(iMoviSiconta).Lector("AceptadaAeat") = False Then
                        CGrid1.Text(vLineaGrid, colAcep) = "3"
                    End If
                End If


                Grid1(vLineaGrid, ColFechaRec) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("FechaRectificativa"), SentidoFecha.F_Leer)
                Grid1(vLineaGrid, ColBaseRecti) = lsTablasSiconta(iMoviSiconta).Lector("BaseRectificativa")
                Grid1(vLineaGrid, ColBaseRecti) = lsTablasSiconta(iMoviSiconta).Lector("CuotaRectificativa")
                Grid1(vLineaGrid, ColRecaRecti) = lsTablasSiconta(iMoviSiconta).Lector("RecargoRectificativa")


                Grid1(vLineaGrid, colNifCli) = lsTablasSiconta(iMoviSiconta).Lector("Nif")

                If lsTablasSiconta(iMoviSiconta).Lector("Pais") <> "" Then
                    If lsTablasSiconta(iMoviSiconta).Lector("Pais") = "ES" Then
                        Grid1(vLineaGrid, colPais) = lsTablasSiconta(iMoviSiconta).Lector("Pais")
                        Grid1(vLineaGrid, colTipoId) = "02"
                    Else
                        Grid1(vLineaGrid, colPais) = lsTablasSiconta(iMoviSiconta).Lector("Pais")
                        Grid1(vLineaGrid, colTipoId) = "04"
                    End If
                Else
                    Grid1(vLineaGrid, colPais) = "ES"
                    Grid1(vLineaGrid, colTipoId) = "02"
                End If


                Grid1(vLineaGrid, colInmueble) = lsTablasSiconta(iMoviSiconta).Lector("CtaInmueble")

                ' leo las Lineas del Asiento
                sBLeer_Lineas_asiento(lsTablasSiconta(iMoviSiconta).Lector("N_Asiento"))

                Dim vPos As Integer = 0

                For I As Integer = 0 To UBound(CodigoIva)
                    If CodigoIva(I, 0) <> 0 Then
                        Select Case vPos
                            Case 0
                                Grid1(vLineaGrid, colBase1) = CodigoIva(I, 1)
                                Grid1(vLineaGrid, colIva1) = CodigoIva(I, 2)
                                Grid1(vLineaGrid, colImpIva1) = CodigoIva(I, 4)
                                Grid1(vLineaGrid, colRec1) = CodigoIva(I, 7)
                                Grid1(vLineaGrid, colImpRec1) = CodigoIva(I, 6)
                                vPos = vPos + 1
                            Case 1
                                Grid1(vLineaGrid, colBase2) = CodigoIva(I, 1)
                                Grid1(vLineaGrid, colIva2) = CodigoIva(I, 2)
                                Grid1(vLineaGrid, colImpIva2) = CodigoIva(I, 4)
                                Grid1(vLineaGrid, colRec2) = CodigoIva(I, 7)
                                Grid1(vLineaGrid, colImpRec2) = CodigoIva(I, 6)
                                vPos = vPos + 1
                            Case 2
                                Grid1(vLineaGrid, colBase3) = CodigoIva(I, 1)
                                Grid1(vLineaGrid, colIva3) = CodigoIva(I, 2)
                                Grid1(vLineaGrid, colImpIva3) = CodigoIva(I, 4)
                                Grid1(vLineaGrid, colRec3) = CodigoIva(I, 7)
                                Grid1(vLineaGrid, colImpRec3) = CodigoIva(I, 6)
                                vPos = vPos + 1
                        End Select
                    End If
                Next I
                Grid1(vLineaGrid, colSup) = 0
                Grid1(vLineaGrid, colReten) = 0
                Grid1(vLineaGrid, colImpReten) = 0
                If lsTablasSiconta(iMoviSiconta).Lector("Fab") = "FD" Or lsTablasSiconta(iMoviSiconta).Lector("Fab") = "AD" Then
                    Grid1(vLineaGrid, ColSujetoPasivo) = "S"
                Else
                    Grid1(vLineaGrid, ColSujetoPasivo) = ""
                End If

                Grid1(vLineaGrid, colTotal) = lsTablasSiconta(iMoviSiconta).Lector("Importe")
                Grid1(vLineaGrid, ColFechaFtra) = lsTablasSiconta(iMoviSiconta).Lector("Fecha_Factura")
                Grid1(vLineaGrid, colCodErr) = ""
                Grid1(vLineaGrid, colDesErr) = ""

            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Grid1.EndUpdate()


        Grid1.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If Grid1.Rows > CGrid1.NumLineas Then
            Grid1.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Application.DoEvents()


        lsTablasSiconta(iMoviSiconta).Lector.Close()

        If Grid1.Rows > 1 Then sbListar_FicherosRespuesta(1, CGrid1)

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


        Tab.SelectTab(2)
        Application.DoEvents()
        PanelPantalla.Texto = "Facturas de B.Inversión"
        PanelPantalla.Texto_SimilForm = "Leyendo Facturas"
        Application.DoEvents()
        'PanelPantalla.AutoCentrado = True

        pnFrasLeidas.Text = ""

        Dim vLineaGrid As Integer = 0
        Dim vFiltroFecha As String = "Fecha_Asiento>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Asiento<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "'"
        Dim vSQLNOmbreCli As String = "isnull((Select Nombre_Comercial from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As NomComercialcli”
        Dim vSQLPaisCli As String = "isnull((Select Pais from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As Pais”
        Dim vSQLCtaInmueble As String = "isnull((Select Cta_Arrendamiento from " & lsTablasSiconta(iSubCuenta).Tabla_Parseada & " where Cta=m.Sub_Cta),'') As CtaInmueble”
        Dim vSQLClientaAeat As String = "isnull((Select Cliente from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As CodCliAeat”
        Dim vSQLEnviadaAeat As String = "isnull((Select Enviada from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As EnviadaAeat”
        Dim vSQLAceptadaAeat As String = "isnull((Select Aceptada from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'') As AceptadaAeat”
        Dim vSQLFtraRectificativa As String = "isnull((Select Documento_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab And Numero_ftra=m.Documento And Cliente=m.Sub_Cta),'') As FtraRectificactiva”
        Dim vSQLFechaFtraRecitificativa As String = "isnull((Select Fecha_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As FechaRectificativa”
        Dim vSQLBaseFtraRecitificativa As String = "isnull((Select Base_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As BaseRectificativa”
        Dim vSQLCuotaFtraRecitificativa As String = "isnull((Select Cuota_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As CuotaRectificativa”
        Dim vSQLrecargoFtraRecitificativa As String = "isnull((Select Recargo_Rectificativa from " & sqlConexion.Database & ".dbo." & lsTablas(iFacAeat).Tabla_Parseada & " where Tipo_Ftra=m.Fab and Numero_ftra=m.Documento and Cliente=m.Sub_Cta),'0') As RecargoRectificativa”

        vSQL = "SELECT " & vSQLNOmbreCli & "," & vSQLPaisCli & "," & vSQLCtaInmueble & "," & vSQLClientaAeat & "," & vSQLEnviadaAeat & "," & vSQLAceptadaAeat & "," & vSQLFtraRectificativa & "," & vSQLFechaFtraRecitificativa & "," & vSQLBaseFtraRecitificativa & "," & vSQLCuotaFtraRecitificativa & "," & vSQLrecargoFtraRecitificativa & ", * FROM " & lsTablasSiconta(iMoviSiconta).Tabla_Parseada & " m WHERE " & vFiltroFecha & " And Tipo_Asiento='CI' AND (Fab='FB' or Fab='AB' or Fab='FX' or Fab='AX' or Fab='FT' or Fab='AT') ORDER BY Fecha_Asiento"

        lsTablasSiconta(iMoviSiconta).Lector_Cargar(vSQL)


        Try

            Do Until lsTablasSiconta(iMoviSiconta).Lector.Read = False

                vLineaGrid = vLineaGrid + 1

                Grid2(vLineaGrid, colFab) = lsTablasSiconta(iMoviSiconta).Lector("Fab")
                Grid2(vLineaGrid, colFra) = lsTablasSiconta(iMoviSiconta).Lector("Documento")
                Grid2(vLineaGrid, ColFecha) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Asiento").ToString, SentidoFecha.F_Leer)
                Grid2(vLineaGrid, ColCli) = lsTablasSiconta(iMoviSiconta).Lector("Sub_Cta") & "-" & lsTablasSiconta(iMoviSiconta).Lector("NomComercialcli")
                Grid2(vLineaGrid, ColRectif) = lsTablasSiconta(iMoviSiconta).Lector("FtraRectificactiva")

                CGrid2.Text(vLineaGrid, colEnvi) = "2"
                CGrid2.Text(vLineaGrid, colAcep) = "2"
                CGrid2.Text(vLineaGrid, colSel) = "0"

                If lsTablasSiconta(iMoviSiconta).Lector("CodCliAeat") <> "" Then
                    If lsTablasSiconta(iMoviSiconta).Lector("EnviadaAeat") = True Then
                        CGrid2.Text(vLineaGrid, colEnvi) = "1"
                    ElseIf lsTablasSiconta(iMoviSiconta).Lector("EnviadaAeat") = False Then
                        CGrid2.Text(vLineaGrid, colEnvi) = "3"
                    End If

                    If lsTablasSiconta(iMoviSiconta).Lector("AceptadaAeat") = True Then
                        CGrid2.Text(vLineaGrid, colAcep) = "1"
                        CGrid2.Text(vLineaGrid, colSel) = "2"
                    ElseIf lsTablasSiconta(iMoviSiconta).Lector("AceptadaAeat") = False Then
                        CGrid2.Text(vLineaGrid, colAcep) = "3"
                    End If
                End If


                Grid2(vLineaGrid, ColFechaRec) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("FechaRectificativa"), SentidoFecha.F_Leer)
                Grid2(vLineaGrid, ColBaseRecti) = lsTablasSiconta(iMoviSiconta).Lector("BaseRectificativa")
                Grid2(vLineaGrid, ColBaseRecti) = lsTablasSiconta(iMoviSiconta).Lector("CuotaRectificativa")
                Grid2(vLineaGrid, ColRecaRecti) = lsTablasSiconta(iMoviSiconta).Lector("RecargoRectificativa")


                Grid2(vLineaGrid, colNifCli) = lsTablasSiconta(iMoviSiconta).Lector("Nif")

                If lsTablasSiconta(iMoviSiconta).Lector("Pais") <> "" Then
                    If lsTablasSiconta(iMoviSiconta).Lector("Pais") = "ES" Then
                        Grid2(vLineaGrid, colPais) = lsTablasSiconta(iMoviSiconta).Lector("Pais")
                        Grid2(vLineaGrid, colTipoId) = "02"
                    Else
                        Grid2(vLineaGrid, colPais) = lsTablasSiconta(iMoviSiconta).Lector("Pais")
                        Grid2(vLineaGrid, colTipoId) = "04"
                    End If
                Else
                    Grid2(vLineaGrid, colPais) = "ES"
                    Grid2(vLineaGrid, colTipoId) = "02"
                End If


                Grid2(vLineaGrid, colInmueble) = lsTablasSiconta(iMoviSiconta).Lector("CtaInmueble")

                ' leo las Lineas del Asiento
                sBLeer_Lineas_asiento(lsTablasSiconta(iMoviSiconta).Lector("N_Asiento"))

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
                    If lsTablasSiconta(iAuxSubSiconta).GetEqual("Cta='" & VctaBienes & "'") = True Then
                        If lsTablasSiconta(iAuxSubSiconta).Fila("CtaInversion") = "S" Then
                            Grid2(vLineaGrid, ColNomCtaBienes) = lsTablasSiconta(iAuxSubSiconta).Fila("Razon_Social")
                            '---- descomentar cuando se añada el campo a la contabilidad ------ '#eate#
                            ' Hqy que crear este campo en Siconta
                            Grid2(vLineaGrid, colPorrata) = lsTablasSiconta(iAuxSubSiconta).Fila("Prorrata_Anual")
                            '------------------------------------------------------------------
                            Grid2(vLineaGrid, colFechaBinversion) = fnValidaFecha(lsTablasSiconta(iAuxSubSiconta).Fila("Fecha_InicioInver"), SentidoFecha.F_Leer)
                        End If
                    End If
                End If

                Grid2(vLineaGrid, colTotal) = lsTablasSiconta(iMoviSiconta).Lector("Importe")
                Grid2(vLineaGrid, ColFechaFtra) = fnValidaFecha(lsTablasSiconta(iMoviSiconta).Lector("Fecha_Factura"), SentidoFecha.F_Leer)
                Grid2(vLineaGrid, colCodErr) = ""
                Grid2(vLineaGrid, colDesErr) = ""

            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Grid2.EndUpdate()


        Grid2.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If Grid2.Rows > CGrid2.NumLineas Then
            Grid2.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        Application.DoEvents()


        lsTablasSiconta(iMoviSiconta).Lector.Close()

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

            VsqlDatos = "Select " & VsqlIva & "," & VsqlRec & ", * from " & lsTablasSiconta(iAuxMovSiconta).Tabla_Parseada & " M where N_Asiento='" & vNumeroasiento & "' and Tipo_Asiento='DI' ORDER BY Numero_Apunte"


            lsTablasSiconta(iAuxMovSiconta).Lector_Cargar(VsqlDatos)

            'If vNumeroasiento = "000426" Then Stop

            Do Until lsTablasSiconta(iAuxMovSiconta).Lector.Read = False

                If L1 = "" Then L1 = lsTablasSiconta(iAuxMovSiconta).Lector("N_Asiento").ToString.Trim & lsTablasSiconta(iAuxMovSiconta).Lector("Numero_Apunte_Iva").ToString.Trim

                If L1 <> lsTablasSiconta(iAuxMovSiconta).Lector("N_Asiento").ToString.Trim & lsTablasSiconta(iAuxMovSiconta).Lector("Numero_Apunte_Iva").ToString.Trim Then
                    L1 = lsTablasSiconta(iAuxMovSiconta).Lector("N_Asiento").ToString.Trim & lsTablasSiconta(iAuxMovSiconta).Lector("Numero_Apunte_Iva").ToString.Trim
                    Napunte = 1
                End If

                If Napunte = 1 Then  ' Importe Base
                    CodigoIva(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString, 0) = SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString)
                    CodigoIva(SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString), 1) = CodigoIva(SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString), 1) + lsTablasSiconta(iAuxMovSiconta).Lector("Importe")
                    If VctaBienes = "" Then VctaBienes = lsTablasSiconta(iAuxMovSiconta).Lector("Sub_Cta")
                    Napunte = Napunte + 1
                ElseIf Napunte = 2 Then   ' Importe Iva
                    CodigoIva(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString, 2) = SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("PorceIva").ToString)
                    CodigoIva(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString, 3) = SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString)
                    CodigoIva(SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString), 4) = CodigoIva(SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString), 4) + lsTablasSiconta(iAuxMovSiconta).Lector("Importe")
                    Napunte = Napunte + 1
                ElseIf Napunte = 3 Then ' Importe Recargo
                    If lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "FI" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "AI" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "FX" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "AX" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "FO" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "AO" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "FD" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "AD" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "FF" Or lsTablasSiconta(iAuxMovSiconta).Lector("Fab").ToString.Trim = "AF" Then Exit Do
                    If L1 = lsTablasSiconta(iAuxMovSiconta).Lector("N_Asiento").ToString.Trim & lsTablasSiconta(iAuxMovSiconta).Lector("Numero_Apunte_Iva").ToString.Trim Then
                        CodigoIva(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString, 5) = SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString)
                        CodigoIva(SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString), 6) = CodigoIva(SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString), 6) + lsTablasSiconta(iAuxMovSiconta).Lector("Importe")
                        CodigoIva(lsTablasSiconta(iAuxMovSiconta).Lector("Tipo_Iva").ToString, 7) = SDbl(lsTablasSiconta(iAuxMovSiconta).Lector("PorceRecargo").ToString)
                    End If
                End If
            Loop


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablasSiconta(iAuxMovSiconta).Lector_Cerrar()

    End Sub

    Private Sub sbListar_FicherosRespuesta(ByVal iLinea As Integer, clsGrid As SicoClasesNET2013.clsGrid)
        Dim fDirectorio As String
        Dim fFichero As String

        Dim sFecha As String, sHora As String, sNumero As String
        Dim vTabla
        Dim vTablaF()
        Dim iIdx As Integer

        lstFichRespuesta.Items.Clear()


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



    End Sub




    Private Sub sbMarcar_ComoCorrectos(ByVal clsGrid As SicoClasesNET2013.clsGrid, Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic)

        Try

            ' Aquí voy recorriendo la grid y si esta marcado y el envio estado es errorneo
            ' Lo pongo como correcto.

            For I = 1 To Grid.Rows - 1
                If clsGrid.Text(I, colFra) = "" Then Exit For

                If clsGrid.Text(I, colSel) = "1" Then
                    If clsGrid.Text(I, colXML) = "4" Then ' Si  hay xml,  se marca
                        If clsGrid.Text(I, colEnvi) = "3" Or clsGrid.Text(I, colAcep) = "3" Then ' Si hay xml y hay error de envio,  se marca.
                            clsGrid.Text(I, colEnvi) = "1"
                            clsGrid.Text(I, colAcep) = "1"

                            sbGrabar_Estado_FraAEAT(I, clsGrid, True) ' Estado Correcto
                            sbGrabar_Envio_FraAEAT(I, clsGrid, True) ' Envio Correcto
                        End If
                    End If
                    clsGrid.Text(I, colSel) = "0"
                End If
            Next I

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "")
        End Try

    End Sub


    Private Sub sbMira_Xml_Generados(ByVal clsGrid As SicoClasesNET2013.clsGrid, ByVal Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic)

        Dim sFacturaComparar As String = ""
        Dim vTabla

        Try


            For I = 1 To Grid.Rows - 1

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
            sbOnERROR(Name, ex.ToString)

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

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "")
        End Try

    End Sub





    Private Sub sbVer_Xml(ByVal sFichero As String)
        Try
            pnWeb.Texto_SimilForm = sFichero
            pnWeb.Left = 0 : pnWeb.Top = 0
            pnWeb.Height = Me.Height : pnWeb.Width = Me.Width
            WebBrowser.Dock = DockStyle.Fill
            WebBrowser.Navigate(sFichero)
            pnWeb.Enabled = True
            pnWeb.BringToFront()

        Catch ex As Exception
            sbOnERROR(Me.Name, ex.ToString)
        End Try
    End Sub


    Private Function fnSeleccionarCertificado() As X509Certificate2
        '***********************
        Dim Certificate As X509Certificate2 = Nothing

        ' Read the certificate from the store

        Dim store As New X509Store(StoreName.My, StoreLocation.LocalMachine)

        store.Open(OpenFlags.[ReadOnly])

        Try

            ' Try to find the certificate

            ' based on its common name


            'Dim Results As X509Certificate2Collection = store.Certificates.Find(X509FindType.FindBySubjectDistinguishedName, “CN=Tom, CN=Clancy”, False)
            Dim Results As X509Certificate2Collection = X509Certificate2UI.SelectFromCollection(store.Certificates, "Certificates", "Seleccione Certificado", X509SelectionFlag.SingleSelection)
            If Results.Count = 0 Then

                Throw New Exception(“No se encontró ningún certificado!”)

            Else

                Certificate = Results(0)

            End If

        Finally

            store.Close()

        End Try
        '*********************
        Return Certificate
    End Function

#End Region
End Class