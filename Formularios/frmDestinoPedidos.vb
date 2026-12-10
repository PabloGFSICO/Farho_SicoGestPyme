Public Class frmDestinoPedidos
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    Dim peF2Cli As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Private vIndice As Short

    '---- Controles para Grid Cliente Articulo ----------------------------------
    Dim aBtnGCA As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '----------------------------------------------------------------------------

    '================================================
    Dim CGridCA As New SicoClasesNET2013.clsGrid()
    '==========================================================
    Dim vLineaID As Integer
    Dim SumaPedido As Double
    Dim TestArray() As String
    Dim vSQL As SqlClient.SqlDataReader

#End Region


    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        aBtnGCA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGCA", Me)
        For Each BtnGCA As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGCA
            AddHandler BtnGCA.SICOBoton_OnClick, AddressOf Me.BtnGCA_Click
        Next

    End Sub

    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()

        aBtnGCA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGCA", Me)
        For Each BtnGCA As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGCA
            AddHandler BtnGCA.SICOBoton_OnClick, AddressOf Me.BtnGCA_Click
        Next

    End Sub

#End Region


#Region "Alf"

    Private Sub Me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
                    aAlf(vIndice).Text = ""


            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'cliente Articulo               
                If aAlf(vIndice).FocoSiguiente <> aAlf(2).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                aAlf(1).Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If
                '=========================================================================================
                'COMPROBAR SI YA ESTA CARGADO EL CLIENTE
                '=========================================================================================
                For i As Integer = 1 To svCA.Maximum
                    If CGridCA.Text(i, 0).ToString.ToUpper = aAlf(0).Text.ToUpper Then
                        If i <> svCA.Value Then
                            svCA.Value = i
                            MsgBox("El Cliente ya Existe.", MsgBoxStyle.Exclamation)
                            aAlf(0).Focus()
                            Exit Sub
                        End If
                    End If
                Next

            Case 2
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(6, "0")
                    aAlf(3).Text = "001"
                    aAlf(4).Text = "01"
                End If
            Case 3
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(3, "0")
                End If
            Case 4
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text <> "" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(2, "0")
                End If
                ' Leo para comprobar que esista la oferta
                If aAlf(2).Text <> "" And aAlf(3).Text <> "" And aAlf(4).Text <> "" Then
                    If lsTablas(iCOfe).GetEqual("Serie='" & aAlf(3).Text & "' AND Numero='" & aAlf(2).Text & "' AND Sufijo='" & aAlf(4).Text & "'") = False Then
                        MsgBox("Esta Oferta no Existe.", MsgBoxStyle.Exclamation)
                        aAlf(4).Focus() : Exit Sub
                    End If
                    ' Compruebo que no este 
                    If lsTablas(iCOfe).Fila("Situacion") <> "P" Then
                        MsgBox("Esta Oferta no esta Pendiente.", MsgBoxStyle.Exclamation)
                        aAlf(4).Focus() : Exit Sub
                    End If
                    ' Compruebo que se haya pedido esa referencia en esa oferta
                    If lsTablas(iDOfe).GetEqual("Serie='" & aAlf(3).Text & "' AND Numero='" & aAlf(2).Text & "' AND Sufijo='" & aAlf(4).Text & "'and referencia='" & pndesref.Text.Trim & "'") = False Then
                        MsgBox("Esta Referencia no existe en esta Oferta.", MsgBoxStyle.Exclamation)
                        aAlf(4).Focus() : Exit Sub
                    End If
                End If

        End Select

    End Sub
    Private Sub ME_aAlf_SicoText_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown
        vIndice = aAlf.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridCA.PrimerText Then CGridCA.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridCA.PrimerText Then CGridCA.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridCA.PrimerText Then svCA.Value = svCA.Maximum

                Case 36 'Inicio
                    If vIndice = CGridCA.PrimerText Then svCA.Value = 1

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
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
                        aAlf(2).Focus()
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

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Select Case vIndice

            Case 0 'Cliente
                '---- Comprobar si hay líneas --------------
                If svCA.Maximum > 1 Then
                    If MsgBox("¿Esta seguro de Borrar los Datos..?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        lsTablas(iDestinoPedidos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDestinoPedidos).Tabla_Parseada & " WHERE Serie='" & Pnserie.Text & "' and Numero='" & Pnumeropedido.Text & "' and Año='" & Pnaño.Text & "' and Linea_Pedido='" & Plineapedido.Text & "'")
                        CGridCA.Borra_Grid()
                        aAlf(0).Text = ""
                    End If
                End If
                '-------------------------------------------
                aAlf(0).Focus()
                Exit Sub




            Case 1 ' Fin                
                Me.Close()
                Exit Sub
        End Select

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            sbConfiguraTitulosGrid()

            If vNumeroPedido.Trim <> "" Then
                TestArray = Split(vNumeroPedido.Trim, "|")
                Pnaño.Text = TestArray(0)
                Pnserie.Text = TestArray(1)
                Pnumeropedido.Text = TestArray(2)
                Plineapedido.Text = TestArray(3)
                aNum(1).Value = TestArray(4)
                pndesref.Text = TestArray(5)
            Else
                vSalir = True
            End If
            aNum(1).NumDecimales = vDecimales.Unidades 'stock actual

            If fnAbrirTablas() = False Then vSalir = True

            sbLeer()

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

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region


    Private Sub BtnGCA_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGCA.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svCA.Value = 1

                Case 1 'fin
                    svCA.Value = svCA.Maximum

                Case 2 'RePag                
                    CGridCA.LineaAtras()

                Case 3 'AvPag
                    CGridCA.LineaAlante()

                Case 5 'Sup

                    If lsTablas(iDestinoPedidos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDestinoPedidos).Tabla_Parseada & " WHERE Id=" & SDbl(CGridCA.Text(svCA.Value, vLineaID))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDestinoPedidos).Tabla & " eliminado.", vCodOper, "[Cliente=" & aAlf(0).Text & "]")
                        CGridCA.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    aAlf(0).Focus() : Exit Sub
            End Select

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub FocoGCA_Enter(sender As Object, e As System.EventArgs) Handles FocoGCA.Enter

        If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
        If aNum(0).Value = 0 Then aNum(0).Focus() : Exit Sub
        ' Compruebo que la suma no sobrepase lo pedido
        SumaPedido = 0
        For i As Integer = 1 To svCA.Maximum
            SumaPedido = SumaPedido + CGridCA.Value(i, 5)
        Next

        SumaPedido = SumaPedido + aNum(0).Value
        If SumaPedido > aNum(1).Value Then
            MsgBox("La Cantidad Introducida Supera a la Pedida.", MsgBoxStyle.Exclamation)
            aNum(0).Focus() : Exit Sub
        End If

        Try
            CGridCA.BotonGrabarLinea()

            fnGrabarLineaCA()

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridCA_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridCA.AfterRowColChange
        Try
            CGridCA.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridCA_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridCA.Click
        aAlf(0).Focus()
    End Sub

    Private Sub SVCA_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svCA.Scroll
        SVCA_ValueChanged(sender, e)
    End Sub

    Private Sub SVCA_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svCA.ValueChanged
        CGridCA.MueveScroll()
    End Sub


#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Sub fnGrabarLineaCA()
        Dim vExiste As Boolean = False


        Try


            If lsTablas(iDestinoPedidos).GetEqual("Id='" & CGridCA.Text(svCA.Value - 1, vLineaID) & "'") = False Then
                lsTablas(iDestinoPedidos).AddNew()
            Else
                vExiste = True
            End If
            lsTablas(iDestinoPedidos).Fila("Serie") = Pnserie.Text
            lsTablas(iDestinoPedidos).Fila("Numero") = Pnumeropedido.Text
            lsTablas(iDestinoPedidos).Fila("Año") = Pnaño.Text
            lsTablas(iDestinoPedidos).Fila("Linea_Pedido") = Plineapedido.Text
            lsTablas(iDestinoPedidos).Fila("Cliente") = CGridCA.Text(svCA.Value - 1, 0).ToString
            lsTablas(iDestinoPedidos).Fila("Numero_Oferta") = CGridCA.Text(svCA.Value - 1, 2).ToString
            lsTablas(iDestinoPedidos).Fila("Serie_Oferta") = CGridCA.Text(svCA.Value - 1, 3)
            lsTablas(iDestinoPedidos).Fila("Sufijo_Oferta") = CGridCA.Text(svCA.Value - 1, 4)
            lsTablas(iDestinoPedidos).Fila("Pedido_Cliente") = CGridCA.Text(svCA.Value - 1, 5)
            lsTablas(iDestinoPedidos).Fila("Cantidad") = CGridCA.Value(svCA.Value - 1, 6)

            If vExiste = False Then
                vPosition = lsTablas(iDestinoPedidos).Insert(True)
                GridCA.set_TextMatrix(svCA.Value - 1, vLineaID, vPosition)
            Else
                lsTablas(iDestinoPedidos).Update()
            End If

            If lsTablas(iDestinoPedidos).Status <> 0 Then
                sbERRORES(lsTablas(iDestinoPedidos), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

#Region "Procedimientos"



    Private Sub sbConfiguraTitulosGrid()

        Try
            CGridCA.Tabla = GridCA
            CGridCA.Flechas = svCA
            CGridCA.Boton = FocoGCA
            CGridCA.Forma = Me
            CGridCA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridCA.LabelCont = BotoneraGCA
            CGridCA.AparienciaCajasAutomatica = False
            If CfgGriD.CapturaEnGrid = True Then
                CGridCA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridCA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridCA)

            CGridCA.CtrlTexto = aAlf
            CGridCA.CtrlNumero = aNum
            CGridCA.PrimerText = 0
            CGridCA.PrimerNum = 0

            CGridCA.NumLineas = 18



            ' Titulos: Cabeceras de la Grid            
            '                      0          1             2      3      4            5         6      7
            CGridCA.Titulos = "Cliente|Nombre Comercial|Nº Oferta|Serie|Sufij.|Pedido.Cliente|Cantidad|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3
            CGridCA.NumCar = "05500603021510"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2                     3
            CGridCA.Decimales = "000000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  0123
            CGridCA.Alinear = "0022201"
            CGridCA.AlinearCab = "2222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    0123
            CGridCA.TipoCampo = "AAAAAAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridCA.NumCol = 8
            CGridCA.ColInvisible = 1
            vLineaID = 7
            CGridCA.Config_Grid()
            GridCA.ScrollBars = ScrollBars.Both
            aNum(1).Left = GridCA.Width - aNum(1).Width 'BotoneraGCA.Left + BotoneraGCA.Width - aNum(1).Width - 10
            Pdesven.Left = aNum(1).Left - Pdesven.Width

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



    Private Sub sbLeer()
        Dim vLineaGrid As Integer = 0
        Dim vSQLLectura As String = ""


        ReDim Gridarray(0 To GridCA.Cols - 1)
        CGridCA.Borra_Grid()

        Dim Desnombre As String = "(Select NombreComercial from " & lsTablas(iCli).Tabla_Parseada & " where Codigo=Dernom.Cliente) as Desnom"

        vSQLLectura = "SELECT " & Desnombre & ",* FROM " & lsTablas(iDestinoPedidos).Tabla_Parseada & " Dernom WHERE Serie='" & Pnserie.Text & "' and Numero='" & Pnumeropedido.Text & "' and año='" & Pnaño.Text & "' And linea_Pedido='" & Plineapedido.Text & "' ORDER BY Cliente"

        '----------------------------------------------------

        vSQL = lsTablas(iDestinoPedidos).SeleccionarSQLaDataReader(vSQLLectura)

        Try
            Do Until vSQL.Read = False
                vLineaGrid = vLineaGrid + 1
                Gridarray(0) = vSQL("Cliente")
                Gridarray(1) = vSQL("Desnom") & "'"
                Gridarray(2) = vSQL("Numero_Oferta")
                Gridarray(3) = vSQL("Serie_Oferta")
                Gridarray(4) = vSQL("Sufijo_Oferta")
                Gridarray(5) = vSQL("Pedido_cliente")
                Gridarray(6) = vSQL("Cantidad")
                Gridarray(vLineaID) = vSQL("Id")
                CGridCA.CargaLineas(Gridarray, vLineaGrid)
            Loop
            vSQL.Close()
            '    End If

            GridCA.Row = vLineaGrid + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)

        ' Pongo el Acceso del Articulo
        'fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

#End Region



End Class