Imports C1.Win.C1FlexGrid
Public Class frmConsultaventas

#Region "Definiciones"
    Dim vCancela_Impresion As Boolean

    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '===========================================================
    'Indices de columnas para Grid de recepciones por Documento
    '===========================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCDoc As Integer = 0 'Col. documento
    Dim vCFec As Integer = 1 'col. Fecha
    Dim vCcli As Integer = 2 'col. Cliente
    Dim vCnom As Integer = 3 'col. Nombre Cliente
    Dim vCRef As Integer = 4 'Col. referencia
    Dim vCdesRef As Integer = 5 'Col. Descripción
    Dim vCRefPro As Integer = 6 'Col. Referencia Protveedor
    Dim vCAl As Integer = 7 'Col. almacén
    Dim vCant As Integer = 8 'Col. Cantidad
    Dim vCPrec As Integer = 9 'Col. precio
    Dim vCDt1 As Integer = 10 'Col. %Dto1
    Dim vCNto As Integer = 11 'Col. Neto
    Dim vCImp As Integer = 12 'Col. Importe
    Dim vCDes As Integer = 13 'col. Descripción
    Dim vCNomCli As Integer = 14 'col. Nombre Cliente
    '===========================================================

    '===========================================================
    'Indices de columnas para el informe
    '===========================================================    
    Dim vCIDoc As Integer = 0
    Dim vCIFec As Integer = 1
    Dim vCIlie As Integer = 2
    Dim vCIRef As Integer = 3
    Dim vCIdesRef As Integer = 4
    Dim vCIAl As Integer = 5
    Dim vCanti As Integer = 6
    Dim vCIPre As Integer = 7
    Dim vCIDto As Integer = 8
    Dim vCNeto As Integer = 9
    Dim vCTotal As Integer = 10
    '===========================================================    

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If


                Case 1, 2 'Desde Referencia, Hasta referencia
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""

                        If vIndice = 1 Then
                            aAlf(2).Focus()
                        Else
                            aFec(0).Focus()
                        End If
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

        Select Case vIndice
            Case 0 'proveedor
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*****"
                    pnDescli.Text = "Todos los Clientes"
                Else
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDescli.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Focus()
                        Exit Sub
                    End If
                End If


            Case 2
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = StrDup(aAlf(vIndice).MaxLength, "Z")

        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'imprimir
                    sbLecturaImpresion_Referencia()

                Case 1 'Seleccionar otro Cliente
                    aAlf(0).Focus()
                    Exit Sub

                Case 2 'imprimirSeleccionamos Documento
                    If VienedeAlbaranes = True Then
                        If Grid.get_TextMatrix(Grid.Row, 0).Trim <> "" Then
                            vTraspasa = Grid.get_TextMatrix(Grid.Row, 0).Substring(0, 1)
                            vTraspasa1 = Grid.get_TextMatrix(Grid.Row, 0).Substring(2, 3)
                            vTraspasa2 = fnRight(Grid.get_TextMatrix(Grid.Row, 0), 6)
                        End If
                        Close()
                        Exit Select
                    End If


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

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Ejecutar consulta lectura por documento
                    sbLecturaSQL(fnRight(aFec(0).Text, 4), fnRight(aFec(1).Text, 4))
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
            VienedeAlbaranes = False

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

            sbMirarPermisosEspeciales() 'LOPD

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            If VienedeAlbaranes = True Then
                Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
                Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
                Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
                Me.Left = frmMenu.PanelIzquierdo_Ancho + 5

            Else
                Me.Width = Me.Parent.ClientSize.Width
                Me.Height = Me.Parent.ClientSize.Height
                btnOpciones_03.Visible = False
            End If
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            FocoR.Left = FocoR.Width * -1

            '===================================================================================
            'Cargar almacenes
            '===================================================================================
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    lstAlmacenes.Items.Add(lsTablas(iAlm).Fila("codigo") & "-" & lsTablas(iAlm).Fila("Nombre"), True)
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            '===================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraGrid()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Foco"


    Private Sub FocoR_Enter(sender As Object, e As System.EventArgs) Handles FocoR.Enter

        Try
            sbLecturaSQL(fnRight(aFec(0).Text, 4), fnRight(aFec(1).Text, 4))
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Grid.MouseMove

        Try

            If Grid.MouseRow <= 0 Then Exit Sub

            If Grid(Grid.MouseRow, vCDoc) = "" Then Exit Sub

            Select Case Grid.MouseCol
                Case vCRef 'referencia
                    ToolTip1.Show(" " & Grid(Grid.MouseRow, vCDes) & " ", Grid)

                Case vCcli  ' Cliente
                    ToolTip1.Show(" " & Grid(Grid.MouseRow, vCcli) & "-" & Grid(Grid.MouseRow, vCNomCli) & " ", Grid)

                Case Else
                    ToolTip1.Show("", Grid)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub Grid_AfterResizeColumn(sender As Object, e As RowColEventArgs) Handles Grid.AfterResizeColumn
        Grid.ScrollBars = ScrollBars.Both
    End Sub


#End Region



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


    Private Sub sbCabecera_Referencia()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            '---------------------------------------------------------------

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 11
            LP.Columnas(0) = 11

            '---- Cargo los textos ----------------------------
            LP.Col(vCIDoc, 0).Cabecera = "Documento"
            LP.Col(vCIDoc, 0).Caracteres = 15

            LP.Col(vCIFec, 0).Cabecera = "Fecha"
            LP.Col(vCIFec, 0).Caracteres = 8
            LP.Col(vCIFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(vCIFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCIFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro


            LP.Col(vCIlie, 0).Cabecera = "Cliente"
            LP.Col(vCIlie, 0).Caracteres = 5

            LP.Col(vCIRef, 0).Cabecera = "Referencia"
            LP.Col(vCIRef, 0).Caracteres = 15

            LP.Col(vCIdesRef, 0).Cabecera = "Descripción"
            LP.Col(vCIdesRef, 0).Caracteres = 50

            LP.Col(vCIAl, 0).Cabecera = "Al"
            LP.Col(vCIAl, 0).Caracteres = 2
            LP.Col(vCIAl, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCIAl, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCanti, 0).Cabecera = "Cantidad"
            LP.Col(vCanti, 0).Caracteres = 10
            LP.Col(vCanti, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCanti, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCanti, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCanti, 0).Decimales = vDecimales.Unidades

            LP.Col(vCIPre, 0).Cabecera = "Precio"
            LP.Col(vCIPre, 0).Caracteres = 14
            LP.Col(vCIPre, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIPre, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIPre, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIPre, 0).Decimales = vDecimales.Venta

            LP.Col(vCIDto, 0).Cabecera = "%Dto"
            LP.Col(vCIDto, 0).Caracteres = 6
            LP.Col(vCIDto, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDto, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDto, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDto, 0).Decimales = 2

            LP.Col(vCNeto, 0).Cabecera = "Neto"
            LP.Col(vCNeto, 0).Caracteres = 12
            LP.Col(vCNeto, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCNeto, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCNeto, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCNeto, 0).Decimales = vDecimales.Venta

            LP.Col(vCTotal, 0).Cabecera = "Importe"
            LP.Col(vCTotal, 0).Caracteres = 12
            LP.Col(vCTotal, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCTotal, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCTotal, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCTotal, 0).Decimales = vDecimales.TotLineaVenta


            '--------------------------------------------------

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente: " & aAlf(0).Text & "-" & pnDescli.Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Ref.: " & aAlf(1).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Ref.: " & aAlf(2).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "", "08SNN")

            LP.Titulo = "INFORME VENTAS DE CLIENTES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraGrid()

        CGrid.Tabla = Grid
        CGrid.Forma = Me
        CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
        CGrid.MostrarCeroEnColumnas = ""
        CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

        sbInicializacionGrid(CGrid)

        Dim vAlto As Integer = pnInferior.Height - Grid.Top - aNum(0).Height
        Dim vNLineas As Integer = Int((vAlto - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
        CGrid.NumLineas = vNLineas

        '---- Para tapar el repintado al configurar la grid ---------
        Panel1.Size = Me.Size
        Panel1.Top = 0
        Panel1.Left = 0
        Panel1.Visible = True
        Panel1.BringToFront()
        '-------------------------------------------------------------
        ' Titulos: Cabeceras de la Grid            
        '                    0        1     2          3               4           5          6          7     8       9      10     11      12          13          14       
        CGrid.Titulos = "Documento|Fecha|Cliente| |Referencia| |Ref.Proveedor| Al |Cantidad|Precio| %Dto | Neto | Importe |Descripcion|Nombre Cliente"

        ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
        ' Decimales. Si el Número de Caracteres es menor que la cabecera,
        ' se ajusta a la cabecera
        ' Cuando es Cliente y una las Referencias
        '                 0  1  2  3  4  5  6  7  8  9 10 11 12
        CGrid.NumCar = "015010005002020002020002014014005014014050050"



        ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
        ' en dos y en el tipo Alfanumérico se suman los decimales al número de
        ' caracteres para dar el MaxCharacters de la TexBox
        ' Cuando es Cliente y una las Referencias
        '                   0 1 2 3 4 5 6 7                     8                                           9                             10                  11                                                  12                                  9 0 1 2                         3
        CGrid.Decimales = "0000000000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Venta.ToString.PadLeft(2, "0") & "02" & vDecimales.Venta.ToString.PadLeft(2, "0") & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0")



        ' Alinear y AlinearCab son para justificar las columnas y cabeceras
        ' Alinear justifica también los TextBox
        ' 0 Izquierda
        ' 1 Derecha
        ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
        ' Cuando es Cliente y una las Referencias
        '                01234567890
        CGrid.Alinear = "2220000211111"
        CGrid.AlinearCab = "2222222222222"



        ' Tipo de Campo
        '   -A: Alfanumérico
        '   -T: Texto Numérico
        '   -L: Texto Alfabético
        '   -N: Numérico
        '   -F: Fecha
        '   -S: S/N
        '                  01234567890
        CGrid.TipoCampo = "AFAAAAAANNNNN"



        '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
        CGrid.NumCol = 15
        CGrid.ColInvisible = 2

        CGrid.Config_Grid()

        Grid.AllowResizing = C1.Win.C1FlexGrid.AllowResizingEnum.Columns
        Grid.ExtendLastCol = True
        Grid.ScrollBars = ScrollBars.Both
        Grid.ExplorerBar = Classic.ExplorerBarSettings.flexExMoveRows Or Classic.ExplorerBarSettings.flexExSortAndMove


        Dim vAncho As Integer = 0
        For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
            vAncho = vAncho + Grid.ColumnCollection(i).Width
        Next
        Grid.Width = vAncho + 18 '+18 = ancho scroll
        '------------------------------------------------------------

        '---- colocar controles de totales --------------------------

        aNum(1).Width = Grid.ColumnCollection(vCant).Width + 1
        aNum(1).Left = Grid.ColumnCollection(vCant).Left + Grid.Left
        aNum(1).Top = Grid.Top + Grid.Height - 1
        Pnunidades.Left = aNum(1).Left - Pnunidades.Width
        Pnunidades.Top = aNum(1).Top + 1


        aNum(0).Width = Grid.ColumnCollection(vCImp).Width + 1 + 16
        aNum(0).Left = Grid.ColumnCollection(vCImp).Left + Grid.Left
        aNum(0).Top = Grid.Top + Grid.Height - 1
        pnTotal.Left = aNum(0).Left - pnTotal.Width
        pnTotal.Top = aNum(0).Top + 1
        '------------------------------------------------------------
        Panel1.Visible = False


    End Sub

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(9, 8) = True Then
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


    Private Sub sbImprimirTotal()

        Try

            LP.Totales.ColumnasTotal = vCTotal.ToString.PadLeft(2, "0")
            LP.Totales.Detalle = aNum(0).Value

            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha

            LP.Totales.TotTexto = "Total Ventas: "
            LP.Totales.Linea = True
            LP.ImprimeTotal(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub


    Private Sub sbLecturaImpresion_Referencia()

        Try
            If Grid(1, vCDoc) = "" Then
                MsgBox("La consulta no tiene registros para imprimir.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            LP.Pantalla = False
            LP.CancelaListado = False
            LP.Apaisado = True

            '================================================================================
            ' Valores para que grabe el fichero log
            '================================================================================
            'Dim vEvento As New System.Diagnostics.StackTrace()
            'LP.GrabarLog = True
            'LP.ModuloLog = Name
            'LP.ProcedimientoLog = vEvento.GetFrame(1).GetMethod.Name '"sbLectura"
            'LP.AccionLog = "Consulta recepciones"
            'LP.UsuarioLog = vCodOper
            'LP.PathLog = vDirectorio & "\log"

            sbIniciarValoresLogLOPD(LP, Name, "Consulta ventas por cliente y articulo", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            For i As Integer = 1 To Grid.Rows - 1
                If vCancela_Impresion = True Then Exit For
                If LP.HojasTotales = 0 Then sbCabecera_Referencia()
                If Grid(i, vCDoc) = "" Then Exit For
                LP.Col(vCIDoc, 0).Detalle = Grid(i, vCDoc)
                LP.Col(vCIFec, 0).Detalle = Grid(i, vCFec)
                LP.Col(vCIlie, 0).Detalle = Grid(i, vCcli)
                LP.Col(vCIFec, 0).Detalle = Grid(i, vCFec)
                LP.Col(vCIRef, 0).Detalle = Grid(i, vCRef)
                LP.Col(vCIdesRef, 0).Detalle = Grid(i, vCdesRef)
                LP.Col(vCIAl, 0).Detalle = Grid(i, vCAl)
                LP.Col(vCanti, 0).Detalle = Grid(i, vCant)
                LP.Col(vCIPre, 0).Detalle = Grid(i, vCPrec)
                LP.Col(vCIDto, 0).Detalle = Grid(i, vCDt1)
                LP.Col(vCNeto, 0).Detalle = Grid(i, vCNto)
                LP.Col(vCTotal, 0).Detalle = Grid(i, vCImp)

                LP.ImprimeDetalle(0)
            Next

            sbImprimirTotal()

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaSQL(ByVal vDesdeFecha As String, ByVal vHastaFecha As String)
        Dim vTotal As Double = 0
        Dim vUnidades As Double = 0
        Dim vLineaGrid As Integer = 0
        Dim vFiltroCliente As String = ""
        Dim vFiltroFecha As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vFiltro As String = ""
        Dim vSQL As String = ""
        Dim vTablaArt As String = fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla)
        Dim vImportelinea As Double = 0
        Dim vSQLNombreCli As String = "(select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where codigo=dr.Cliente) AS NombreCliente"
        Dim vSQLRefpro As String = "(select RefProveedor from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=dr.Referencia) AS Refpro"
        Dim vTablaDet As String = fnQuitarEmpresaAñoTabla(lsTablas(Idet).Tabla)
        '---- variables para lectura de escandallo ------        
        Dim vSQLEsc As String = ""
        Dim vFiltroEsc As String = ""
        Dim vTablaEsc As String = fnQuitarEmpresaAñoTabla(lsTablas(iEVta).Tabla)
        Dim vTablaNum As String = fnQuitarEmpresaAñoTabla(lsTablas(iNDocE).Tabla)
        Dim vEscLeido As Boolean = False
        '------------------------------------------------

        '---- comprobar fechas --------------------------
        If IsDate(aFec(0).Text) = False Then aFec(1).Text = Now.ToString("dd/MM/yyyy")
        If IsDate(aFec(0).Text) = False Then aFec(1).Text = Now.ToString("dd/MM/yyyy")
        '------------------------------------------------
        vFiltroCliente = IIf(aAlf(0).Texto = "*****", "", " AND Cliente='" & aAlf(0).Texto & "'")
        vFiltro = "referencia>='" & aAlf(1).Texto & "' and referencia<='" & aAlf(2).Texto & "' and referencia <> '.'"
        vFiltroEsc = "refEscandallo>='" & aAlf(1).Texto & "' and refEscandallo<='" & aAlf(2).Texto & "'"
        'vFiltro = "referencia>='" & aAlf(1).Texto & "' and referencia<='" & aAlf(2).Texto & "'"
        vFiltroFecha = "Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)

        '---- FILTRO ALMACEN --------------------
        For a As Integer = 0 To lstAlmacenes.CheckedItems.Count - 1
            If a = 0 Then
                vFiltroAlmacen = " AND ("
            Else
                vFiltroAlmacen = vFiltroAlmacen & " OR "
            End If
            vFiltroAlmacen = vFiltroAlmacen & "Almacen='" & lstAlmacenes.CheckedItems(a).ToString.Substring(0, 2) & "'"
        Next a

        If vFiltroAlmacen.Trim <> "" Then
            vFiltroAlmacen = vFiltroAlmacen & ")"
        End If
        '----------------------------------------
        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        'Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        For i As Integer = vDesdeFecha To vHastaFecha
            Dim vSQLDescEsc As String = "(select Descripcion from [" & fnComponerNombreTabla(vTablaArt, i.ToString) & "] where referencia=dr.refEscandallo) AS Descripcion"
            Dim vSQLLetraEsc As String = "(select Letra from [" & fnComponerNombreTabla(vTablaNum, i.ToString) & "] where serie=dr.serie) AS LetraSerie"

            If fnExisteTabla(fnComponerNombreTabla(vTablaDet, i.ToString)) = True Then 'Comprobar si existe la tabla
                vSQL = "SELECT *," & vSQLNombreCli & ", " & vSQLRefpro & " FROM [" & fnComponerNombreTabla(vTablaDet, i.ToString) & "] dr WHERE " & vFiltro & " and " & vFiltroFecha & vFiltroCliente & vFiltroAlmacen & " order by Fecha"
                vSQLEsc = "SELECT *," & vSQLNombreCli & ", " & vSQLDescEsc & ", " & vSQLLetraEsc & " FROM [" & fnComponerNombreTabla(vTablaEsc, i.ToString) & "] dr WHERE " & vFiltroEsc & " and " & vFiltroFecha & vFiltroCliente & vFiltroAlmacen & " order by Fecha"

                Cursor = Cursors.WaitCursor

                '---- LEER ESCANDALLO -----
                fnAbreTablaAux(iAux2, iEVta, Me.Name) 'AUXILIAR PARA LEER DETALLE escandallo venta
                lsTablas(iAux2).Lector_Cargar(vSQLEsc)
                If lsTablas(iAux2).Lector.Read Then vEscLeido = True
                '---------------------------

                'Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(Idet).SeleccionarSQLaDataReader(vSQL)
                fnAbreTablaAux(iAux1, Idet, Me.Name) 'AUXILIAR PARA LEER DETALLE

                Try
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            If lsTablas(iAux1).Lector("Numero").ToString.Substring(0, 1) <> "_" Then
                                '---- COMPROBAR FECHA DEL DETALLE Y DEL ESCANDALLO PARA CARGAR LOS REGISTROS EN ORDEN ------
                                If vEscLeido = True Then
                                    Do Until lsTablas(iAux1).Lector("Fecha") <= lsTablas(iAux2).Lector("Fecha")
                                        '---- CARGAR ESCANDALLO --------------------------
                                        vLineaGrid = vLineaGrid + 1
                                        Grid(vLineaGrid, vCDoc) = lsTablas(iAux2).Lector("TipoDoc") & "-" & lsTablas(iAux2).Lector("Serie") & "-" & lsTablas(iAux2).Lector("LetraSerie") & "-" & lsTablas(iAux2).Lector("Numero")
                                        Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iAux2).Lector("Fecha"), SentidoFecha.F_Leer)
                                        Grid(vLineaGrid, vCcli) = lsTablas(iAux2).Lector("Cliente")
                                        Grid(vLineaGrid, vCnom) = lsTablas(iAux2).Lector("NombreCliente")
                                        Grid(vLineaGrid, vCRef) = lsTablas(iAux2).Lector("refEscandallo")
                                        Grid(vLineaGrid, vCdesRef) = lsTablas(iAux2).Lector("Descripcion")
                                        Grid(vLineaGrid, vCRefPro) = ""
                                        Grid(vLineaGrid, vCAl) = lsTablas(iAux2).Lector("Almacen")
                                        Grid(vLineaGrid, vCant) = lsTablas(iAux2).Lector("UnidadesDesc")
                                        Grid(vLineaGrid, vCPrec) = 0
                                        Grid(vLineaGrid, vCDt1) = 0
                                        Grid(vLineaGrid, vCNto) = 0
                                        Grid(vLineaGrid, vCImp) = 0
                                        Grid(vLineaGrid, vCDes) = lsTablas(iAux2).Lector("Descripcion")
                                        Grid(vLineaGrid, vCNomCli) = lsTablas(iAux2).Lector("NombreCliente")
                                        vUnidades = vUnidades + lsTablas(iAux2).Lector("UnidadesDesc")
                                        '--------------------------------------------------

                                        vEscLeido = lsTablas(iAux2).Lector.Read
                                        If vEscLeido = False Then Exit Do
                                    Loop
                                End If
                                '--------------------------------------------------------------------------------------------

                                '---- CARGAR DETALLE ---------------------------
                                vLineaGrid = vLineaGrid + 1
                                Grid(vLineaGrid, vCDoc) = lsTablas(iAux1).Lector("TipoDoc") & "-" & lsTablas(iAux1).Lector("Serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "-" & lsTablas(iAux1).Lector("Numero")
                                Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha"), SentidoFecha.F_Leer)
                                Grid(vLineaGrid, vCcli) = lsTablas(iAux1).Lector("Cliente")
                                Grid(vLineaGrid, vCnom) = lsTablas(iAux1).Lector("NombreCliente")
                                Grid(vLineaGrid, vCRef) = lsTablas(iAux1).Lector("referencia")
                                Grid(vLineaGrid, vCdesRef) = lsTablas(iAux1).Lector("Descripcion")
                                Grid(vLineaGrid, vCRefPro) = lsTablas(iAux1).Lector("Refpro")
                                Grid(vLineaGrid, vCAl) = lsTablas(iAux1).Lector("Almacen")
                                Grid(vLineaGrid, vCant) = lsTablas(iAux1).Lector("Unidades")
                                Grid(vLineaGrid, vCPrec) = lsTablas(iAux1).Lector("precio")
                                Grid(vLineaGrid, vCDt1) = lsTablas(iAux1).Lector("Dto")
                                Grid(vLineaGrid, vCNto) = lsTablas(iAux1).Lector("NetoUnitario")

                                vImportelinea = lsTablas(iAux1).Lector("TotalLinea")

                                If lsTablas(iAux1).Lector("TipoDoc") = "A" Or lsTablas(iAux1).Lector("TipoDoc") = "D" Or lsTablas(iAux1).Lector("TipoDoc") = "R" Then
                                    vImportelinea = vImportelinea * -1
                                End If

                                Grid(vLineaGrid, vCImp) = vImportelinea

                                Grid(vLineaGrid, vCDes) = lsTablas(iAux1).Lector("Descripcion")
                                Grid(vLineaGrid, vCNomCli) = lsTablas(iAux1).Lector("NombreCliente")

                                vUnidades = vUnidades + lsTablas(iAux1).Lector("Unidades")
                                '--------------------------------------------------

                                vTotal = vTotal + vImportelinea
                            End If
                        Loop
                    End If

                    '---- COMPROBAR SI HAY MAS REGISTROS DE ESCANDALLO ------
                    If vEscLeido = True Then
                        Do
                            '---- CARGAR ESCANDALLO --------------------------
                            vLineaGrid = vLineaGrid + 1
                            Grid(vLineaGrid, vCDoc) = lsTablas(iAux2).Lector("TipoDoc") & "-" & lsTablas(iAux2).Lector("Serie") & "-" & lsTablas(iAux2).Lector("LetraSerie") & "-" & lsTablas(iAux2).Lector("Numero")
                            Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iAux2).Lector("Fecha"), SentidoFecha.F_Leer)
                            Grid(vLineaGrid, vCcli) = lsTablas(iAux2).Lector("Cliente")
                            Grid(vLineaGrid, vCnom) = lsTablas(iAux2).Lector("NombreCliente")
                            Grid(vLineaGrid, vCRef) = lsTablas(iAux2).Lector("refEscandallo")
                            Grid(vLineaGrid, vCdesRef) = lsTablas(iAux2).Lector("Descripcion")
                            Grid(vLineaGrid, vCRefPro) = ""
                            Grid(vLineaGrid, vCAl) = lsTablas(iAux2).Lector("Almacen")
                            Grid(vLineaGrid, vCant) = lsTablas(iAux2).Lector("UnidadesDesc")
                            Grid(vLineaGrid, vCPrec) = 0
                            Grid(vLineaGrid, vCDt1) = 0
                            Grid(vLineaGrid, vCNto) = 0
                            Grid(vLineaGrid, vCImp) = 0
                            Grid(vLineaGrid, vCDes) = lsTablas(iAux2).Lector("Descripcion")
                            Grid(vLineaGrid, vCNomCli) = lsTablas(iAux2).Lector("NombreCliente")
                            vUnidades = vUnidades + lsTablas(iAux2).Lector("UnidadesDesc")
                            '--------------------------------------------------

                            If lsTablas(iAux2).Lector.Read = False Then Exit Do
                        Loop
                    End If
                    '--------------------------------------------------------------------------------------------

                    aNum(1).Text = vUnidades
                    aNum(0).Text = vTotal

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString, "[Lineagrid=" & vLineaGrid & "]")

                End Try

                lsTablas(iAux1).Lector_Cerrar()
                lsTablas(iAux2).Lector_Cerrar()
            End If
        Next i
        Grid.EndUpdate()

        If CGrid.NumLineas > vLineaGrid + 1 Then
            Grid.Rows = CGrid.NumLineas
        Else
            Grid.Rows = vLineaGrid + 1
        End If

        '---- scroll -------------------------
        If Grid.Rows > CGrid.NumLineas Then
            Grid.ScrollBars = ScrollBars.Vertical
            aNum(0).Width = Grid.ColumnCollection(vCImp).Width
        Else
            aNum(0).Width = Grid.ColumnCollection(vCImp).Width + 1 + 16
        End If
        '------------------------------------

        Grid.Row = 1

        Cursor = Cursors.Default

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGrid.Borra_Grid()
            aNum(0).Width = Grid.ColumnCollection(vCImp).Width + 1 + 16
            pnDescli.Text = "(*****) - Todos los Clientes"

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 45, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 9, 8)

    End Sub

#End Region

End Class
