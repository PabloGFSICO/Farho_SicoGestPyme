Public Class frmCobrosAPlazos
#Region "Declaraciones"

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    Dim aPnDatos As SicontrolesWindowsNET.General.ArrayControles(Of System.Windows.Forms.Label)

    '================================================
    'Declaraciones para Grid
    '================================================        
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim iLineagrid As Integer

    '---- Indices de columnas -----------------------
    Dim vCFCobro As Integer = 1  'Columna Fecha Cobro
    Dim vCImp As Integer = 2  'Columna Importe
    Dim vCTC As Integer = 3   'Columna TC
    Dim vCObs As Integer = 4  'Columna Observaciones
    Dim vCLiq As Integer = 5  'Columna Liquidos
    Dim vCId As Integer = 6   'Columna Id
    Dim vCTipo As Integer = 7 'Columna Tipo
    Dim vCImpAnt As Integer = 8 'Columna Importe Anterior
    '------------------------------------------------
    Dim bCargandoForm As Boolean

    Private Enum eOperacion
        Grabar = 0
        Borrar = 1
    End Enum

#End Region

#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aPnDatos = New SicontrolesWindowsNET.General.ArrayControles(Of System.Windows.Forms.Label)("pnDatos", Me)


    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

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
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"

            sbCerrarTablas(Me)
            sbEliminar_Manejadores_Eventos()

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
            bCargandoForm = True

            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid()

        sbInicio_Cobros()

        Cursor = Cursors.Default

        bCargandoForm = False

    End Sub

#End Region

#Region "Grid (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub frmCobrosAPlazos_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub

                If aAlf(vIndice).Text.Trim = "" Then aAlf(vIndice).Text = "C"
        End Select

    End Sub

    Private Sub frmCobrosAPlazos_aFec_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aFec_SicoText_OnGotFocus
        vIndice = aFec.Index(sender)

        If bCargandoForm Then Exit Sub

        CGrid.Carga_Box()

    End Sub

    Private Sub frmCobrosAPlazos_aFec_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.aFec_SicoText_KeyDown

        vIndice = aFec.Index(sender)

        Try

            Select Case e.KeyCode
                Case 33 'RePag
                    CGrid.LineaAtras()

                Case 34 'AvPág
                    CGrid.LineaAlante()

                Case 35 'Fin
                    sv.Value = sv.Maximum

                Case 36 'Inicio
                    sv.Value = 1

            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub frmcobrosaplazos_aBtn_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    sv.Value = 1

                Case 1 'fin
                    sv.Value = sv.Maximum

                Case 2 'RePag                
                    CGrid.LineaAtras()

                Case 3 'AvPag
                    CGrid.LineaAlante()

                Case 4 'Sup

                    If lsTablas(Icobros).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE Id=" & SDbl(CGrid.Text(Grid.Row, vCId))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[NumFra=" & aPnDatos(0).Text & "]")

                        sbActualizar_CobrosDebitos(eOperacion.Borrar)

                    End If


            End Select

            aFec(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoG_Enter(sender As Object, e As System.EventArgs) Handles FocoG.Enter

        Try

            ' Si meto una linea nueva. Primero miro a ver si hay una linea con la marca de liquidada.
            ' Si es así no dejo meter la linea nueva, ya que esta liquidada
            If CGrid.Text(sv.Value, vCId) = "" Then
                If fnFacturaLiquidada() Then
                    MsgBox("La factura ya está liquidad. No se puede Grabar otro Cobro", MsgBoxStyle.Information, "Control de Cobros")
                    aFec(0).Focus()
                    Exit Sub
                End If
            End If

            sbActualizar_CobrosDebitos(eOperacion.Grabar)

            aFec(0).Focus()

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
        aFec(0).Focus()
    End Sub

    Private Sub SV_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles sv.Scroll
        SV_ValueChanged(sender, e)
    End Sub

    Private Sub SV_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles sv.ValueChanged
        Try

            CGrid.MueveScroll()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

#End Region

#Region "Num"
    Private Sub frmCobrosAPlazos_aNum_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aNum_SicoText_OnGotFocus
        vIndice = aNum.Index(sender)

        If aNum(vIndice).Text.Trim = "" Then
            aNum(vIndice).Text = pnTotPendiente.Text
            aChk(0).Checked = True
        End If

        aNum(vIndice).SelectionStart_Texto = 0
        aNum(vIndice).SelectionLenght_Texto = aNum(vIndice).Text.Length
    End Sub

    Private Sub frmCobrosAPlazos_aNum_SicoText_OnTextChanged(sender As Object, e As EventArgs) Handles Me.aNum_SicoText_OnTextChanged
        vIndice = aNum.Index(sender)

        If SDbl(aNum(vIndice).Text) >= SDbl(pnTotPendiente.Text) Then
            aChk(0).Checked = True
        Else
            aChk(0).Checked = False
        End If

    End Sub
#End Region

#Region "Funciones"
    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

    Private Function fnFacturaLiquidada() As Boolean

        fnFacturaLiquidada = False

        For i = 1 To Grid.Rows - 1
            If CGrid.Text(i, vCFCobro).trim = "" Then Exit For

            If CGrid.Text(i, vCLiq) = "1" Then
                fnFacturaLiquidada = True
                Exit For
            End If

        Next

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbActualizar_CobrosDebitos(ByVal vOperacion As eOperacion)

        ' vOperacion=0 Grabar
        ' vOperacion=1 Borrar

        Dim sTipo As String, sTipoDoc As String, sAnio As String
        Dim sSerie As String, sLetraSerie As String, sNFra As String
        Dim iFechaFra As Integer, sCliente As String, iFechaCob As Integer
        Dim dImporteFra As Double, dTotalCobrado As Double, dImporteCob As Double, dImporteCobAnt As Double
        Dim bLiquidar As Boolean, sTipoCobro As String, sObservaciones As String
        Dim iId As Integer
        Dim bCobrado As Boolean

        If fnMira_Acceso(eTipoAcceso.Modificacion, 2, 1) = False Then
            aFec(0).Focus()
            Exit Sub
        End If

        Try

            ' En estas variables guardamos lo que hay que pasarle a la sub para grabar el cobro
            sTipoDoc = fnLeft(vDtosDebito.Factura, 1)
            sSerie = vDtosDebito.Factura.Substring(2, 3)
            sNFra = vDtosDebito.Factura.Substring(6, 6)
            sLetraSerie = vDtosDebito.LetraSerie
            sAnio = vDtosDebito.Anio
            sCliente = fnLeft(vDtosDebito.Cliente, 5)
            iFechaFra = fnValidaFecha(vDtosDebito.Fecha, SentidoFecha.F_Grabar)
            If aChk(0).Checked = True Then bLiquidar = True Else bLiquidar = False

            iFechaCob = fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar)
            sTipoCobro = aAlf(0).Text
            sObservaciones = aAlf(1).Text
            dImporteFra = vDtosDebito.Importe                ' Importe Factura
            dImporteCobAnt = CGrid.Value(sv.Value, vCImpAnt) ' Importe Cobrado Original
            dImporteCob = aNum(0).Value                      ' Importe Cobrado
            dTotalCobrado = SDbl(pnTotCobrado.Text)          ' Importe Total Cobrado

            ' Quito el importe Anterior del cobro a actualizar.
            If CGrid.Text(sv.Value, vCId) <> "" Then

                ' Actualizamos el Debito
                sbGraba_Debitos(sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaFra, sCliente, dImporteFra, False, True, dTotalCobrado - dImporteCobAnt)

                ' Actualizo el total de lo cobrado
                dTotalCobrado = dTotalCobrado - dImporteCobAnt
            End If

            Select Case vOperacion
                Case eOperacion.Grabar ' Grabar
                    CGrid.BotonGrabarLinea()

                    If SDbl(pnTotCobrado.Text) <> 0 Then sTipo = "P" Else sTipo = "T"

                    If bLiquidar Then sTipo = "T"

                    ' Actualizo el cobro
                    iId = fnGraba_Cobros(sTipo, sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaCob, sCliente, dImporteCob, bLiquidar, sTipoCobro, sObservaciones, CGrid.Text(sv.Value - 1, vCId))

                    CGrid.Text(sv.Value - 1, vCImpAnt) = CGrid.Text(sv.Value - 1, vCImp) ' Pongo el importe anterior el mismo.
                    CGrid.Text(sv.Value - 1, vCTipo) = sTipo      ' Tipo Cobro.
                    CGrid.Text(sv.Value - 1, vCId) = iId.ToString ' ID del Registro

                    If (dTotalCobrado + dImporteCob) >= dImporteFra Then bCobrado = True Else bCobrado = False

                    ' Si hay marcada alguna linea como liquidada se marca como cobrada la factura.
                    If fnFacturaLiquidada() Then bCobrado = True

                    'Actualizo el Debito
                    sbGraba_Debitos(sTipoDoc, sAnio, sSerie, sLetraSerie, sNFra, iFechaFra, sCliente, dImporteFra, bCobrado, True, dTotalCobrado + dImporteCob)

                Case eOperacion.Borrar
                    CGrid.BotonSuprimirLinea()
            End Select

            sbCalcularTotales()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbCalcularTotales()
        Dim dTotalPdte As Double = 0
        Dim dtotalCobrado As Double = 0

        Try

            ' Pongo como total pdte en Total de la fra. Al leer los cobros se va descontando de lo pdte.
            ' Lo hago asi. Porque si no hay cobros, no salia el pdte.
            dTotalPdte = vDtosDebito.Importe

            For i = 1 To Grid.Rows - 1
                If CGrid.Value(i, vCImp) = 0 Then Exit For

                dtotalCobrado = dtotalCobrado + CGrid.Value(i, vCImp)
                dTotalPdte = dTotalPdte - CGrid.Value(i, vCImp)
            Next

            pnTotCobrado.Text = Format(dtotalCobrado, "#,##0.00")
            pnTotPendiente.Text = Format(dTotalPdte, "#,##0.00")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()

        Try
            CGrid.Tabla = Grid
            CGrid.Flechas = sv
            CGrid.Boton = FocoG
            CGrid.Forma = Me
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaConNumero
            CGrid.AnchoColumnaFija = 30
            CGrid.LabelCont = BotoneraG
            CGrid.MostrarCeroEnColumnas = ""
            CGrid.AparienciaCajasAutomatica = False

            If CfgGriD.CapturaEnGrid = True Then
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGrid)

            CGrid.CtrlTexto = aAlf
            CGrid.CtrlNumero = aNum
            CGrid.CtrlCheck = aChk
            CGrid.CtrlFecha = aFec

            CGrid.PrimerText = 0
            CGrid.PrimerNum = 0
            CGrid.PrimerCheck = 0
            CGrid.PrimerFecha = 0

            CGrid.NumLineas = 10

            ' Titulos: Cabeceras de la Grid            
            '                     1          2      3       4     5      6    7
            CGrid.Titulos = "Fecha|Importe|T.C.|Observaciones|Liquidar" '| Id |Tipo|Importe Anterior


            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                1 2 3 4 5 6 7 8 9
            CGrid.NumCar = "1010012501"


            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   1 2 3                       4                                 5                                      6                          7                                                  8                                 9 
            CGrid.Decimales = "0002000000"


            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                123456789
            CGrid.AlinearCab = "22222"
            CGrid.Alinear = "21212"


            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  123456789
            CGrid.TipoCampo = "FNAAC"


            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 8
            CGrid.ColInvisible = 3

            CGrid.Config_Grid()

            CGrid.ListaDeImagenes(vCLiq, ImageList1)
            'aAlf(1).BringToFront()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbInicio_Cobros()
        Try

            aPnDatos(0).Text = vDtosDebito.Factura
            aPnDatos(1).Text = vDtosDebito.Fecha
            aPnDatos(1).Tag = vDtosDebito.Anio
            aPnDatos(2).Text = Format(vDtosDebito.Importe, "#,##0.00")
            aPnDatos(3).Text = vDtosDebito.Cliente

            sbLeer_Cobros()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer_Cobros()
        Dim dImpFra As Double = 0
        Dim dImpCobrado As Double = 0
        Dim dPendiente As Double = 0


        Dim vFiltroAnio As String = "Año='" & vDtosDebito.Anio & "'"
        Dim vFiltroTipoFra As String = "Tipo_Ftra='" & fnLeft(vDtosDebito.Factura, 1) & "'"
        Dim vFiltroSerieFra As String = "Serie='" & vDtosDebito.Factura.Substring(2, 3) & "'"
        Dim vFiltroNumeroFra As String = "Numero_Factura='" & vDtosDebito.Factura.Substring(6, 6) & "'"

        Dim vSQL As String


        vSQL = "Select * FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE " & vFiltroAnio & " AND " & vFiltroTipoFra & " AND " & vFiltroSerieFra & " AND " & vFiltroNumeroFra & " ORDER BY Fecha_Cobro,Tipo,Id"

        lsTablas(Icobros).Lector_Cargar(vSQL)

        ReDim Gridarray(0 To Grid.Cols - 1)
        CGrid.RefrescarScroll = False
        sv.Maximum = 1
        CGrid.Borra_Grid()

        iLineagrid = 0


        Try

            ' ---- Lectura de Recibos ----
            Do Until lsTablas(Icobros).Lector.Read = False

                iLineagrid = iLineagrid + 1
                ' Se calcula lo pendiente.
                dImpFra = vDtosDebito.Importe
                dImpCobrado = lsTablas(Icobros).Lector("Importe_Cobro")
                dPendiente = dImpFra - dImpCobrado

                Gridarray(vCFCobro) = fnValidaFecha(lsTablas(Icobros).Lector("Fecha_Cobro").ToString, SentidoFecha.F_Leer)
                Gridarray(vCImp) = dImpCobrado

                Gridarray(vCTC) = lsTablas(Icobros).Lector("Tipo_Cobro").ToString
                Gridarray(vCObs) = lsTablas(Icobros).Lector("Observaciones").ToString
                If lsTablas(Icobros).Lector("Liquidar_Ftra") = True Then
                    Gridarray(vCLiq) = "1"
                Else
                    Gridarray(vCLiq) = "0"
                End If

                Gridarray(vCId) = lsTablas(Icobros).Lector("Id").ToString
                Gridarray(vCTipo) = lsTablas(Icobros).Lector("Tipo").ToString
                Gridarray(vCImpAnt) = dImpCobrado

                CGrid.CargaLineas(Gridarray, iLineagrid)

            Loop

            CGrid.FinCargaLineas(iLineagrid + 1)
            CGrid.RefrescarScroll = True
            sv.Value = iLineagrid + 1

            lsTablas(Icobros).Lector.Close()

            sbCalcularTotales()

            aFec(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub


#End Region

End Class