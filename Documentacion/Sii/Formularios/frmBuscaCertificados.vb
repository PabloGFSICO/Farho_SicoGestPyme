Public Class frmBuscaCertificados



#Region "Definiciones"
    Dim vCert As New SicoCertificadosV6.Certificados
    Dim vFormLoad As Boolean = True

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()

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
                Case 0 'Seleccionar

                    vTraspasa = Grid.get_TextMatrix(Grid.Row, Grid.Col)

                    Close()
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

            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True


            sbConfiguraTitulosGrid()
            sbCargarCertificados()

            vFormLoad = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid Certificados"

    Private Sub Grid_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs)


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

                        Grid.AddItem(sNombreCert & vbTab & vFechaCert)
                    End If
                End If

            Next i





        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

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


            Dim vNLineas As Integer = Int(pnGrid.Height / Grid.get_RowHeight(0)) - 1
            CGrid.NumLineas = vNLineas

            ' Titulos: Cabeceras de la Grid            
            '                  0             1     
            CGrid.Titulos = "Emitido Para|Fecha Expiración"

                ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
                ' Decimales. Si el Número de Caracteres es menor que la cabecera,
                ' se ajusta a la cabecera
                ' Cuando es Cliente y una las Referencias
                '                    0  1  2  3  4  5
                CGrid.NumCar = "080020"



                ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
                ' en dos y en el tipo Alfanumérico se suman los decimales al número de
                ' caracteres para dar el MaxCharacters de la TexBox
                ' Cuando es Cliente y una las Referencias
                '                   0 1 2 3 4 5
                CGrid.Decimales = "0000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012345
            CGrid.Alinear = "02"
            CGrid.AlinearCab = "22"


            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012345
            CGrid.TipoCampo = "AA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 2
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()


            Grid.Rows = 1

            Grid.ScrollBars = ScrollBars.Vertical


        Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

    End Sub



#End Region
End Class