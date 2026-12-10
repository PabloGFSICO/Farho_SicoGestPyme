Public Class frmPasaremesas


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    
    Dim tOrgSiconta As SicoBBDD.BBDD.SQLServerBloqueos

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCBanco As Integer = 0 'Col. Banco
    Dim vCdBanco As Integer = 1 'Col. nombre Banco
    Dim vCFecha As Integer = 2 'Col. Fecha
    Dim vCnRemesa As Integer = 3 'Col. Remesa
    Dim vCnImpo As Integer = 4 'Col. Importe Remesa
    Dim vCConta As Integer = 5 'Col. Contabilizado
    Dim vCOk As Integer = 6 'Col. Contabiliza
    '================================================

    Dim iLineaGrid As Integer


    Dim vRegCab As DataRow

    Dim vFiltroPasadas As String = ""
    Dim vNombreCliente As String = ""
    Dim vNifCliente As String = ""
    Dim vConcepto As String = ""
    Dim vBaseCalculo1, vBaseCalculo2, vBaseCalculo3 As Double
    Dim vBase1, vBase2, vBase3 As Double
    Dim vIva1, vIva2, vIva3 As Double
    Dim vReca, vReca1, vReca2, vReca3 As Double
    Dim VBasePverde As Double
    Dim vIvaPVerde As Double
    Dim vRecPVerde As Double
    Dim vBasePortes As Double
    Dim vIvaPortes As Double
    Dim vRecPortes As Double
    Dim vBaseDtos As Double
    Dim vIvaDtos As Double
    Dim vRecDtos As Double
    Dim vPorceDto As Double

    '---- Pasado a "modCoenxionSiconta" ---- (21/12/2020)
    'Dim vNumeroAsiento As String
    'Dim vNumeroEntrada As String
    '---------------------------------------

    Dim vBaseDto1, vBaseDto2, vBaseDto3 As Double
    Dim vIvaDto1, vIvaDto2, vIvaDto3 As Double
    Dim vRecaDto1, vRecaDto2, vRecaDto3 As Double
    Dim vNumdigitosConta As String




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

#Region "Fec"

    Private Sub me_afec_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_Enter

        Try

            vIndice = aFec.Index(sender)

            Select Case vIndice
                Case 0 'serie                
                    If Me.Tag = "CERRAR" Then Exit Sub
                    CGrid.Borra_Grid()
                    Caja.Checked = False

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_afec_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aFec_SicoText_OnLostFocus


        Try

            vIndice = aFec.Index(sender)


            Select Case vIndice

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        Try

            sBleer()

            Grid.Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'calcular
                    If aAlf(0).Text = "" Then
                        MsgBox("No tiene Concepto Remesa.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    Else
                        sBLeer_Grid()
                    End If

                    Cursor = Cursors.Default
                    Application.DoEvents()

                    aFec(0).Focus()

                Case 1 'SALIR                                                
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

            FocoG.Left = -100000

            If fnAbrirTablas() = False Then vSalir = True

            Canal.Items.Add("0")
            Canal.Items.Add("1")
            Canal.Items.Add("2")
            Canal.Items.Add("3")
            Canal.Items.Add("4")
            Canal.Items.Add("5")
            Canal.Items.Add("6")
            Canal.Items.Add("7")
            Canal.Items.Add("8")
            Canal.Items.Add("9")
            Canal.SelectedIndex = 0

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        sbConfiguraTitulosGrid()

        If vExisteSiconta = False Then
            MsgBox("No tiene SicontaPYME Instalado.", MsgBoxStyle.Exclamation)
            Me.Close()
            Exit Sub
        End If


        If lsTablas(iConfigSiconta).GetEqual("Codigo='1'") = False Then
            MsgBox("No hay Configuración para el Pase SicontaPYME.", MsgBoxStyle.Exclamation)

        End If

        sBcargaEmpresas()

        Canal.Focus()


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


    'Private Function fnGrabarRecibo(pNumeroRecibo As String, pFecha As String, pTotalImporte As Double, pCliente As String, pFormaPago As String, pDia1 As Short, pDia2 As Short, pDia3 As Short) As Boolean
    '    Dim vTipoGiro As String = "C" 'C=Contado / R=Recibo / G=Giro        
    '    Dim vVencimientos As New SicoClasesNET2013.clsVencimientos
    '    Dim vTipoFac As String = pNumeroRecibo.Substring(0, 1) 'A=Abono / F=Factura
    '    Dim vNum_Giro As String = pNumeroRecibo.Substring(1, 9) 'Serie+NumeroFactura
    '    Dim vSQLGiro As String = ""

    '    fnGrabarRecibo = False

    '    Try

    '        If pFormaPago <> "FC" Then
    '            sbCalculoVencimientos(pFecha, pTotalImporte, pDia1, pDia2, pDia3, pFormaPago, vVencimientos)
    '            vTipoGiro = vVencimientos.TipoVto
    '        End If

    '        '---- eliminar los recibos existentes del numero a guardar --------------------------
    '        If lsTablas(iGiros).Ejecuta_SQL_Conexion("delete FROM " & lsTablas(iGiros).Tabla_Parseada & " where documento='" & vTipoFac & "' and año='" & vAnoCurso & "' and numero_Giro>='" & vNum_Giro & "/01' and numero_Giro<='" & vNum_Giro & "/12'") = False Then
    '            sbERRORES(lsTablas(iGiros), Name, "[pNumeroRecibo=" & pNumeroRecibo.Substring(0, 10) & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '            MsgBox("No se ha podido grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & "Se produjo un error al eliminar recibos existentes." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
    '            Exit Function
    '        End If
    '        '------------------------------------------------------------------------------------

    '        If vVencimientos.NumVtos = 0 Then
    '            vSQLGiro = "INSERT INTO " & lsTablas(iGiros).Tabla_Parseada & " (Documento," &
    '                                                                            "Numero_Giro," &
    '                                                                            "LetraSerie," &
    '                                                                            "Cliente," &
    '                                                                            "TipoDoc," &
    '                                                                            "Fecha_Expedi," &
    '                                                                            "Fecha_Vto," &
    '                                                                            "Importe," &
    '                                                                            "Codigo_Banco," &
    '                                                                            "Fecha_Remesa," &
    '                                                                            "Forma_Pago," &
    '                                                                            "Num_Remesa," &
    '                                                                            "PasadoConta," &
    '                                                                            "Año," &
    '                                                                            "Pagare_Recibido)" &
    '                                                                    " VALUES('" & pNumeroRecibo.Substring(0, 1) & "'," & 'tipo documento
    '                                                                            "'" & pNumeroRecibo.Substring(1, 9) & "/01'," & 'numero giro
    '                                                                            "'" & pNumeroRecibo.Substring(10, 1) & "'," & 'letra serie
    '                                                                            "'" & pCliente & "'," &
    '                                                                            "'" & vTipoGiro & "'," &
    '                                                                            "'" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & "'," &
    '                                                                            "'0'," & 'fecha vto
    '                                                                            "'" & Replace(pTotalImporte, ",", ".") & "'," &
    '                                                                            "''," & 'codigo_banco
    '                                                                            "'0'," & 'fecha_remesa
    '                                                                            "'" & pFormaPago & "'," &
    '                                                                            "''," &'num remesa
    '                                                                            "'0'," & 'pasado conta
    '                                                                            "'" & vAnoCurso & "'," &
    '                                                                            "'false')"
    '            If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQLGiro) = False Then
    '                sbERRORES(lsTablas(Iresu), Me.Name, "[pNumeroRecibo=" & pNumeroRecibo & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '                MsgBox("Error al grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
    '                fnGrabarRecibo = False
    '            Else
    '                fnGrabarRecibo = True
    '            End If
    '        Else
    '            For v As Short = 1 To vVencimientos.NumVtos
    '                vSQLGiro = "INSERT INTO " & lsTablas(iGiros).Tabla_Parseada & " (Documento," &
    '                                                                            "Numero_Giro," &
    '                                                                            "LetraSerie," &
    '                                                                            "Cliente," &
    '                                                                            "TipoDoc," &
    '                                                                            "Fecha_Expedi," &
    '                                                                            "Fecha_Vto," &
    '                                                                            "Importe," &
    '                                                                            "Codigo_Banco," &
    '                                                                            "Fecha_Remesa," &
    '                                                                            "Forma_Pago," &
    '                                                                            "Num_Remesa," &
    '                                                                            "PasadoConta," &
    '                                                                            "Año," &
    '                                                                            "Pagare_Recibido)" &
    '                                                                    " VALUES('" & pNumeroRecibo.Substring(0, 1) & "'," & 'tipo documento
    '                                                                            "'" & pNumeroRecibo.Substring(1, 9) & "/" & v.ToString.PadLeft(2, "0") & "'," & 'numero giro
    '                                                                            "'" & pNumeroRecibo.Substring(10, 1) & "'," & 'letra serie
    '                                                                            "'" & pCliente & "'," &
    '                                                                            "'" & vTipoGiro & "'," &
    '                                                                            "'" & fnValidaFecha(pFecha, SentidoFecha.F_Grabar) & "'," &
    '                                                                            "'" & fnValidaFecha(vVencimientos.FechaVto(v), SentidoFecha.F_Grabar) & "'," & 'fecha vto
    '                                                                            "'" & Replace(vVencimientos.ImpoVto(v), ",", ".") & "'," &
    '                                                                            "''," & 'codigo_banco
    '                                                                            "'0'," & 'fecha_remesa
    '                                                                            "'" & pFormaPago & "'," &
    '                                                                            "''," &'num remesa
    '                                                                            "'0'," & 'pasado conta
    '                                                                            "'" & vAnoCurso & "'," &
    '                                                                            "'false')"
    '                If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQLGiro) = False Then
    '                    sbERRORES(lsTablas(iGiros), Me.Name, "[pNumeroRecibo=" & pNumeroRecibo & "][pFecha=" & pFecha & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '                    MsgBox("Error al grabar el recibo '" & pNumeroRecibo & "'." & vbCrLf & vbCrLf & lsTablas(iGiros).ErrorMsg, MsgBoxStyle.Critical)
    '                    fnGrabarRecibo = False
    '                Else
    '                    fnGrabarRecibo = True
    '                End If
    '            Next
    '        End If

    '    Catch ex As Exception
    '        sbOnERROR(Name, ex.ToString)
    '        fnGrabarRecibo = False
    '    End Try

    'End Function

#End Region

#Region "Procedimientos"

#Region "Grid"
    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ForeColorColFija = Color.White
            CGrid.ColorLineaImpar = Color.White
            CGrid.ColorLineaImpar = Color.White
            'sbInicializacionGrid(CGrid)


            Grid.Top = 0

            Dim vNLineas As Integer = Int(Pnmedio.Height / Grid.get_RowHeight(0)) - 1
            CGrid.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                  0       1              2           3         4          5 
            CGrid.Titulos = "Banco|Nombre Banco|Fecha Remesa|Nº Remesa|Imp.Remesa|Contabilizada|Conta."



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5
            CGrid.NumCar = "010090008001015001001"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5
            CGrid.Decimales = "00000000020000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGrid.Alinear = "0022122"
            CGrid.AlinearCab = "2222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGrid.TipoCampo = "AAFANAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 7
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCConta, ImageList1)
            CGrid.ListaDeImagenes(vCOk, ImageList1)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18

            'Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCConta, Grid.Rows - 1, vCConta) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            'Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCOk, Grid.Rows - 1, vCOk) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick
        Dim sNumRemesa As String = ""

        Select Case Grid.Col
            Case vCOk
                If CGrid.Text(Grid.Row, Grid.Col).ToString = "0" Then
                    CGrid.Text(Grid.Row, Grid.Col) = "1"
                Else
                    CGrid.Text(Grid.Row, Grid.Col) = "0"
                End If
        End Select

    End Sub

#End Region

    Private Sub Btn_00_Click(sender As Object, e As EventArgs) Handles Btn_00.Click
        Cursor = Cursors.WaitCursor
        AbreForm(frmConfigPaseconta, True)
        frmConfigPaseconta.Dispose()
        Cursor = Cursors.Default

        lsTablas(iConfigSiconta).GetEqual("Codigo='1'")

        CboEmpresa.Focus()

    End Sub

    Private Sub CboEmpresa_SelectedValueChanged(sender As Object, e As EventArgs) Handles CboEmpresa.SelectedValueChanged

        If CboEmpresa.Text = "" Then Exit Sub

        sbPoneLocationTablasSiconta(CboEmpresa.Text.Substring(0, 4))

    End Sub

    Private Sub sBcargaEmpresas()
        Try

            tOrgSiconta = New SicoBBDD.BBDD.SQLServerBloqueos
            tOrgSiconta.Set_SQLConexion(sqlConexionSiconta)
            sbConfigurarTabla(tOrgSiconta, "EMPRESAS",,,,,, True)

            tOrgSiconta.AbreTabla()

            If tOrgSiconta.Status <> 0 And tOrgSiconta.Status <> 9 Then
                sbGrabarSQLlog(tOrgSiconta, Name, "[Tabla=" & tOrgSiconta.Tabla & "]")
                MsgBox("Error al abrir la tabla '" & tOrgSiconta.Tabla & "'." & vbCrLf & vbCrLf & tOrgSiconta.Status & " - " & tOrgSiconta.ErrorMsg, MsgBoxStyle.Critical)
                Exit Sub
            End If

            If tOrgSiconta.TotalRecords > 0 Then
                tOrgSiconta.MoveFrist()
                Do Until tOrgSiconta.Status = 9
                    If tOrgSiconta.Status <> 0 Then
                        sbERRORES(tOrgSiconta, Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                        Exit Do
                    End If

                    CboEmpresa.Items.Add(tOrgSiconta.Fila("Codigo").ToString & " - " & tOrgSiconta.Fila("Nombre_Comercial").ToString)

                    tOrgSiconta.MoveNext()
                Loop
            End If
            '==================================================================================================

            tOrgSiconta = Nothing

            If CboEmpresa.Items.Count > 0 Then
                CboEmpresa.SelectedIndex = 0

                For I As Integer = 0 To CboEmpresa.Items.Count - 1
                    If vCodEmpre = fnLeft(CboEmpresa.Items(I).ToString, 4) Then
                        CboEmpresa.SelectedIndex = I
                        Exit For
                    End If
                Next

            End If


            Canal.Focus()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sBleer()

        Try

            ' Leo la Empresa para saber si lleva el numero de entrada
            lsTablasSiconta(iEmpreSiconta).GetEqual("Codigo='" & CboEmpresa.Text.Substring(0, 4) & "'")
            If lsTablasSiconta(iEmpreSiconta).Status = 0 Then
                vNumdigitosConta = lsTablasSiconta(iEmpreSiconta).Fila("Numerodigitos")
            End If

            sBleer_Remesas()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sBleer_Remesas()


        Dim vHayPase As Boolean = False
        Dim vFiltroPasadas As String = ""

        Dim vFiltroBanco = "isnull((Select Nombre from " & lsTablas(IBan).Tabla_Parseada & " where Codigo=R.Codigo_Banco),'') As NombreBanco”

        Dim vFiltro As String = "(Fecha_Remesa>='" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & "' and Fecha_Remesa<='" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & "')"

        Dim vFiltroAgrupa As String = "Codigo_Banco,Fecha_Remesa,Num_Remesa,PasadoConta"

        If aChk(0).Checked = True Then
            vFiltroPasadas = " and PasadoConta='False'"
        End If

        Dim vSQL As String = "SELECT " & vFiltroBanco & "," & vFiltroAgrupa & " FROM " & lsTablas(iGiros).Tabla_Parseada & " R  WHERE " & vFiltro & vFiltroPasadas & " group by " & vFiltroAgrupa & " order by Codigo_Banco,Fecha_Remesa,Num_Remesa"

        CGrid.Borra_Grid()

        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        iLineaGrid = 1



        Application.DoEvents()
        Cursor = Cursors.WaitCursor
        Application.DoEvents()

        Try



            fnAbreTablaAux(iAux1, iGiros, Me.Name)
            fnAbreTablaAux(iAux2, iGiros, Me.Name)

            lsTablas(iAux1).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux1).Lector.Read = False


                Grid(iLineaGrid, vCBanco) = lsTablas(iAux1).Lector("Codigo_Banco").ToString
                Grid(iLineaGrid, vCdBanco) = lsTablas(iAux1).Lector("NombreBanco").ToString
                Grid(iLineaGrid, vCFecha) = fnValidaFecha(lsTablas(iAux1).Lector("Fecha_Remesa"), SentidoFecha.F_Leer)
                Grid(iLineaGrid, vCnRemesa) = lsTablas(iAux1).Lector("Num_Remesa").ToString
                Grid(iLineaGrid, vCnImpo) = sbImpoRemesa(lsTablas(iAux1).Lector("Codigo_Banco"), lsTablas(iAux1).Lector("Fecha_Remesa"), lsTablas(iAux1).Lector("Num_Remesa"))

                If lsTablas(iAux1).Lector("PasadoConta") = False Then
                    CGrid.Text(iLineaGrid, vCConta) = "0"
                Else
                    CGrid.Text(iLineaGrid, vCConta) = "1"
                End If

                CGrid.Text(iLineaGrid, vCOk) = "0"

                iLineaGrid = iLineaGrid + 1

            Loop

            lsTablas(iAux1).Lector_Cerrar()

            Grid.EndUpdate()


            Grid.Rows = iLineaGrid '+ 1

            '---- scroll -------------------------
            If Grid.Rows > CGrid.NumLineas Then
                Grid.ScrollBars = ScrollBars.Vertical
            End If
            '------------------------------------



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default



    End Sub

    Sub sBLeer_Grid()

        Cursor = Cursors.WaitCursor
        Application.DoEvents()

        Try
            For F = 1 To Grid.Rows - 1
                If CGrid.GridATexto(F, vCOk) = "1" Then

                    sBgraba_Remesas(CGrid.GridATexto(F, vCBanco), CGrid.GridATexto(F, vCFecha), CGrid.GridATexto(F, vCnRemesa))

                End If
            Next F


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub


    Sub sBgraba_Remesas(ByVal vBanco As String, vFechaRemesa As String, ByVal vNumReme As String)

        Dim vNumeroCuenta As String = ""
        Dim vCtaSiconta As String = ""
        Dim vNumdigitos As Integer = 0
        Dim vNapunte As Integer = 0
        Dim vNumApunteIva As Integer = 0
        Dim vLeerNumerador As Boolean = False
        Dim vSumaRemesa As Double = 0
        Dim vDocumento As String = ""
        Dim vCaja As String = ""
        Caja.Checked = False
        ' If Caja.Checked = True Then vCaja = "S"

        ' La cuenta contable está en el cliente. no es la misma que el codigo de cliente.
        ' Asi que hay que hacer subconsulta

        'Dim vSQL As String = "SELECT * FROM " & lsTablas(iGiros).Tabla_Parseada & " WHERE Codigo_Banco='" & vBanco & "' and fecha_remesa='" & fnValidaFecha(vFechaRemesa, SentidoFecha.F_Grabar) & "' and Num_Remesa='" & vNumReme & "' order by numero_giro"
        Dim vSQL As String = "SELECT (SELECT CtaContable FROM " & lsTablas(iCli).Tabla_Parseada & " WHERE Codigo=Cliente) as CtaContable,* FROM " & lsTablas(iGiros).Tabla_Parseada & " WHERE Codigo_Banco='" & vBanco & "' and fecha_remesa='" & fnValidaFecha(vFechaRemesa, SentidoFecha.F_Grabar) & "' and Num_Remesa='" & vNumReme & "' order by numero_giro"

        Try

            fnAbreTablaAux(iAux1, iGiros, Me.Name)

            lsTablas(iAux1).Lector_Cargar(vSQL)

            vNapunte = 0


            Do Until lsTablas(iAux1).Lector.Read = False

                ' Leo el Nuerador
                If vLeerNumerador = False Then
                    vLeerNumerador = True
                    sbLeer_Numerador_Siconta(False)
                End If

                'If lsTablas(iAux1).Lector("cliente") = "99999" Then vNumeroCuenta = "09999" Else vNumeroCuenta = lsTablas(iAux1).Lector("cliente")
                If lsTablas(iAux1).Lector("CtaContable") <> "" Then
                    vCtaSiconta = lsTablas(iAux1).Lector("CtaContable")
                Else
                    If lsTablas(iAux1).Lector("cliente") = "99999" Then vNumeroCuenta = "09999" Else vNumeroCuenta = lsTablas(iAux1).Lector("cliente")

                    vNumdigitos = vNumdigitosConta - 7
                    vCtaSiconta = "43" + StrDup(vNumdigitos, "0") & vNumeroCuenta
                End If


                vNapunte = vNapunte + 100
                If vNumApunteIva = 0 Then vNumApunteIva = vNapunte
                vDocumento = lsTablas(iAux1).Lector("Documento").ToString.Trim & "-" & fnLeft(lsTablas(iAux1).Lector("Numero_Giro"), 3) & "-" & lsTablas(iAux1).Lector("Letraserie") & "/" & lsTablas(iAux1).Lector("Numero_Giro").ToString.Substring(3)

                If fnLeft(lsTablas(iAux1).Lector("Documento").ToString.Trim, 1) = "F" Then
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha_Remesa"), "GE", Canal.Text, "", vCtaSiconta, "", vDocumento, "0", lsTablas(iConfigSiconta).Fila("Concepto_Remesas"), lsTablas(iAux1).Lector("Importe"), "H", "", "", vNumApunteIva, vCaja)
                    vSumaRemesa = vSumaRemesa + lsTablas(iAux1).Lector("Importe")
                Else
                    Graba_Asiento(vNumeroAsiento, vNapunte, lsTablas(iAux1).Lector("Fecha_Remesa"), "GE", Canal.Text, "", vCtaSiconta, "", vDocumento, "0", lsTablas(iConfigSiconta).Fila("Concepto_Remesas"), lsTablas(iAux1).Lector("Importe"), "D", "", "", vNumApunteIva, vCaja)
                    vSumaRemesa = vSumaRemesa - lsTablas(iAux1).Lector("Importe")
                End If
            Loop

            lsTablas(iAux1).Lector_Cerrar()


            ' Grabo el Banco
            If vSumaRemesa <> 0 Then

                vNumdigitos = vNumdigitosConta - 8
                vCtaSiconta = fnLeft(vBanco, 3) + StrDup(vNumdigitos, "0") & fnRight(vBanco, 5)

                vNapunte = vNapunte + 100

                Graba_Asiento(vNumeroAsiento, vNapunte, fnValidaFecha(vFechaRemesa, SentidoFecha.F_Grabar), "GE", Canal.Text, "", vCtaSiconta, "", "", "0", aAlf(0).Text, vSumaRemesa, "D", "", "", vNumApunteIva, "")

            End If



            ' Marco las Facturas como pasadas a Siconta
            Try
                vSQL = "UPDATE " & lsTablas(iGiros).Tabla_Parseada & " SET PasadoConta='True' WHERE Codigo_Banco='" & vBanco & "' and fecha_remesa='" & fnValidaFecha(vFechaRemesa, SentidoFecha.F_Grabar) & "' and Num_Remesa='" & vNumReme & "'"
                If lsTablas(iGiros).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(iGiros), Name, "[Tabla=" & lsTablas(iGiros).Tabla_Parseada & "][Banco=" & vBanco & "][vFecha" & vFechaRemesa & "][Nº Remesa=" & vNumReme & "]", True, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    'Sub sBleer_Numerador() 'Pasado a "modSicontaPyme" (21/12/2020)


    '    vNumeroAsiento = ""

    '    Try
    '        lsTablasSiconta(iNumSiconta).GetEqual("Codigo='1'")
    '        If lsTablasSiconta(iNumSiconta).Status = 0 Then
    '            vNumeroAsiento = Format(lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento").ToString.Trim + 1, "000000") : lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento") = vNumeroAsiento

    '            lsTablasSiconta(iNumSiconta).Update()

    '            If lsTablasSiconta(iNumSiconta).Status <> 0 Then
    '                sbERRORES(lsTablasSiconta(iNumSiconta), "Actualiza Numerador", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
    '                Exit Sub
    '            End If

    '        Else
    '            MsgBox("No existe Numerador de Asientos en SicontaPYME.", MsgBoxStyle.Exclamation)
    '            Me.Close()
    '        End If

    '    Catch ex As Exception
    '        sbOnERROR(Name, ex.ToString)
    '    End Try
    'End Sub


    Function sbImpoRemesa(ByVal vBanco As String, vFecha As Integer, vNumReme As String) As Double
        Dim vSQL As String
        Dim vImpoRemesa As Double = 0

        sbImpoRemesa = 0

        Try

            vSQL = "SELECT * FROM " & lsTablas(iAux2).Tabla_Parseada & " where Codigo_Banco='" & vBanco & "' and Fecha_Remesa='" & vFecha & "' and Num_Remesa='" & vNumReme & "'"


            lsTablas(iAux2).Lector_Cargar(vSQL)

            Do Until lsTablas(iAux2).Lector.Read = False
                If lsTablas(iAux2).Lector("Documento") = "F" Then
                    vImpoRemesa = vImpoRemesa + lsTablas(iAux2).Lector("Importe")
                Else
                    vImpoRemesa = vImpoRemesa - lsTablas(iAux2).Lector("Importe")
                End If
            Loop

            sbImpoRemesa = vImpoRemesa

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux2).Lector_Cerrar()


    End Function


#End Region

End Class
