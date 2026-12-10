Public Class frmCertificados



#Region "Definiciones"
    Dim vCert As New SicoCertificadosV6.Certificados
    Dim vFormLoad As Boolean = True

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim NavGr As New SicoClasesNET2013.clsNavegaGrid()

    Dim vCNom As Integer = 0 'Columna Nombre Certificado
    Dim vCFec As Integer = 1 'Columna Fecha Expiracion
    Dim vCCla As Integer = 2 'Columna Clave
    Dim vCCer As Integer = 3 'Columna Certificado Completo

    '================================================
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
                Case 0 'GUARDAR                   
                    sbGrabar()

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


            sbCerrarTablas(Me)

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

            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True


            sbConfiguraTitulosGrid()

            vFormLoad = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid Certificados"

    Private Sub Grid_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grid.AfterRowColChange

        If vFormLoad = True Then Exit Sub

        If Grid.get_TextMatrix(e.NewRange.r1, vCNom) = "" Then
            Grid.Row = e.OldRange.r1
            Grid.Col = e.OldRange.c1
        End If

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

    Private Sub sbGrabar()
        Dim vExiste As Boolean = False

        Try

            'If fnMira_Acceso(eTipoAcceso.Modificacion, 11, 1) = False Then
            '    Grid.Focus()
            '    Exit Sub
            'End If


            For i = 1 To Grid.Rows - 1
                If Grid.get_TextMatrix(i, 0).Trim = "" Then Exit For

                If lsTablas(iCert).Ejecuta_SQL_Conexion("TRUNCATE TABLE " & lsTablas(iCert).Tabla_Parseada) = True Then
                    sbGrabarAccionUsuario(Name, "Registros de " & lsTablas(iCert).Tabla & " eliminados.", vCodOper, "[Todos los Registros]")
                End If

                If Grid.get_TextMatrix(i, 0).Trim <> "" Then
                    vExiste = False
                    If lsTablas(iCert).GetEqual("Nombre='" & Grid.get_TextMatrix(i, 0) & "'") = False Then
                        lsTablas(iCert).AddNew()
                    Else
                        vExiste = True
                    End If
                End If

                lsTablas(iCert).Fila("Nombre") = Grid.get_TextMatrix(i, 0).Trim             ' Nombre
                lsTablas(iCert).Fila("Clave") = fnEncriptar(Grid.get_TextMatrix(i, 2).ToString.Trim) ' Clave
                lsTablas(iCert).Fila("Validacion") = aAlf(0).Text.Trim                      ' Direccion Validacion
                lsTablas(iCert).Fila("Visualizacion") = aAlf(1).Text.Trim                  ' Direccion Visualizacion

                If vExiste = False Then
                    lsTablas(iCert).Insert()
                Else
                    lsTablas(iCert).Update()
                End If

                If lsTablas(iCert).Status <> 0 Then
                    sbERRORES(lsTablas(iCert), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                Else
                    sbGrabarAccionUsuario(Name, "Grabación Certificados", vCodOper, "[Nombre=" & Grid.get_TextMatrix(i, 0) & "]")
                End If

            Next i

            Close()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCargarCertificados()
        Dim vFechaCert As String
        Dim vFechaXMl As String
        Dim tbCert() As String
        Dim vPosi1 As Integer, vPosi2 As Integer
        Dim sNombreCert As String

        Try

            vFechaXMl = Format(Date.Today, "dd/MM/yyyy")

            tbCert = vCert.GetCertificados()

            ''======================================================================================================================
            ''CARGAR CERTIFICADOS INSTALADOS EN EL EQUIPO
            ''======================================================================================================================

            For i = 0 To UBound(tbCert) - 1
                vFechaCert = fnLeft(fnRight(tbCert(i), 19), 10)

                If Not IsDate(vFechaCert) Then
                    vFechaCert = fnLeft(fnRight(tbCert(i), 18), 10)
                End If

                If fnValidaFecha(vFechaCert, SentidoFecha.F_Grabar) >= fnValidaFecha(vFechaXMl, SentidoFecha.F_Grabar) Then
                    ' Miro a ver si el Codigo CN= esta antes o despues del codigo O=
                    ' Si está antes son certificados anteriores al 2017.
                    ' Si esta despues son posteriores
                    ' Si son anteriores pongo la Entidad como CN=
                    ' Si son Posteriores pongo la Entidad como O=

                    vPosi1 = InStr(tbCert(i), "CN=")
                    vPosi2 = InStr(tbCert(i), "O=")

                    If vPosi1 <> 0 Then

                        If vPosi1 <> 0 Or vPosi2 <> 0 Then

                            If vPosi1 < vPosi2 Or vPosi2 = 0 Then
                                ' Anteriores al 2017
                                vPosi2 = InStr(vPosi1, tbCert(i), "-")
                                sNombreCert = Mid(tbCert(i), vPosi1 + 3, vPosi2 - vPosi1)
                            Else
                                vPosi1 = InStr(vPosi2 + 2, tbCert(i), ",")
                                sNombreCert = Mid(tbCert(i), vPosi2 + 2, vPosi1 - vPosi2)

                                vPosi1 = InStr(tbCert(i), "CN=")
                                vPosi2 = InStr(vPosi1, tbCert(i), ", ")

                                sNombreCert = sNombreCert & "(" & Mid(tbCert(i), vPosi1 + 3, vPosi2 - vPosi1 - 3) & ")"
                            End If

                            Grid.AddItem(sNombreCert & vbTab & vFechaCert & vbTab & "" & vbTab & tbCert(i))
                        End If
                    End If
                End If

            Next i

            If Grid.Rows < 10 Then
                Grid.Rows = 10
            End If

            sbLeerFicheroCertificados



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()


        Try

            Grid.Rows = 1
            Grid.Cols = vCCer + 1

            Grid.set_ColHidden(vCCer, True) 'Ocultar columna 'Certificado Completo'

            Grid.set_MergeRow(0, True)

            '---- Textos de cabecera -------------------------------------------------------
            Grid.set_TextMatrix(0, vCNom, "Emitido Para")
            Grid.set_ColWidth(vCNom, 500)
            Grid.set_TextMatrix(0, vCFec, "Fecha Expiracion") 'Inicial año Und.
            Grid.set_ColWidth(vCFec, 120)
            Grid.set_TextMatrix(0, vCCla, "Clave") 'Calve
            Grid.set_ColWidth(vCCla, 200)

            'Ancho Grid
            Grid.Width = Grid.get_ColWidth(vCNom) + Grid.get_ColWidth(vCFec) + Grid.get_ColWidth(vCCla)
            '-------------------------------------------------------------------------------

            '---- Alineación de columnas -----------------------------------------------            
            Grid.set_FixedAlignment(vCNom, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            Grid.set_FixedAlignment(vCFec, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            Grid.set_FixedAlignment(vCCla, C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter)
            '---------------------------------------------------------------------------

            sbCargarCertificados()

            Grid.Height = Grid.get_RowHeight(0) + Grid.get_RowHeight(1) * (Grid.Rows - 1) + 2

            '---- Aplicar configuración -------------------------------------------------
            With NavGr
                .Grid = Grid
                .ColumnasNoTocar = "|00|01|"
                '               012345
                .TipoColumna = "AAA"
                .Longitud = "601020"
                .Decimales = "000000"

                .FocoAnterior = Grid
                .FocoSiguiente = aAlf(0)

                .BackColorCabecera = Color.FromArgb(255, 255, 192)
                .BackColorNoTocar = Color.FromArgb(255, 255, 192)
                .ForeColorNoTocar = Color.Blue

            End With

            Grid.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpFontBold, 0, 0, 0, Grid.Cols - 1) = True 'Poner Negrita a cabeceras
            '-----------------------------------------------------------------------------


            'Ajustar ancho de la grid según barra scroll
            If Grid.ScrollBarsVisible = ScrollBars.Both Or Grid.ScrollBarsVisible = ScrollBars.Vertical Then
                Grid.Width = Grid.Width + 19
            End If
            '======================================================================================================================
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerFicheroCertificados()

        Try

            ''======================================================================================================================
            ''LEER FICHERO DE CERTIFICADOS PARA OBTENER LA CLAVE SI LA HUBIESE
            ''======================================================================================================================

            For i = 1 To Grid.Rows - 1
                If Grid.get_TextMatrix(i, 0).Trim = "" Then Exit For

                If lsTablas(iCert).GetEqual("Nombre='" & Grid.get_TextMatrix(i, 0) & "'") = True Then
                    Grid.set_TextMatrix(i, 2, fnDesEncriptar(lsTablas(iCert).Fila("Clave").ToString.Trim))
                    aAlf(0).Text = lsTablas(iCert).Fila("Validacion").ToString.Trim
                    aAlf(1).Text = lsTablas(iCert).Fila("Visualizacion").ToString.Trim
                End If
            Next i

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region
End Class