Public Class frmsegualba
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL As String = ""
    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vcTipo As Short = 0 'Tipo Doc
    Dim vCSerie As Short = 1 'Serie
    Dim vCNumero As Short = 2 'Numero
    Dim vCNumInterno As Short = 3 'Numero Interno
    Dim vCFecha As Short = 4 'Fecha
    Dim vCHora As Short = 5 'Hora
    Dim vCOperario As Short = 6 'Operario
    Dim vCAccion As Short = 7 'Operario
    '================================================    

    Dim CGridAlba As New SicoClasesNET2013.clsGrid()
    Dim CGridIzda As New SicoClasesNET2013.clsGrid()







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





#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Actualiza
                    sbLectura()
                    Exit Sub
                Case 1 'Actualiza
                    Carga_Datos()
                    Exit Sub
                Case 2 'Actualiza
                    Imprime_Datos()
                    Exit Sub
                Case 3 'Fin
                    Me.Close()
                    Exit Sub
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            sbEliminar_Manejadores_Eventos()
            vSQLLectura = Nothing
            sbCerrarTablas(Me)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------
            Me.Width = frmMenu.Width - frmMenu.PanelIzquierdo_Ancho - 10
            Me.Height = frmMenu.Height - frmMenu.BarraMenu.Height - frmMenu.Barra.Height - 30
            Me.Top = frmMenu.BarraMenu.Top + frmMenu.BarraMenu.Height + 26
            Me.Left = frmMenu.PanelIzquierdo_Ancho + 5

            sbInicializacionListado(LP)
            LP.MuestraCero = False


            Centro.Items.Clear()
            Centro.Items.Add("**-Todos los Meses")
            Centro.Items.Add("01-Enero")
            Centro.Items.Add("02-Febrero")
            Centro.Items.Add("03-Marzo")
            Centro.Items.Add("04-Abril")
            Centro.Items.Add("05-Mayo")
            Centro.Items.Add("06-Junio")
            Centro.Items.Add("07-Julio")
            Centro.Items.Add("08-Agosto")
            Centro.Items.Add("09-Septiembre")
            Centro.Items.Add("10-Octubre")
            Centro.Items.Add("11-Noviembre")
            Centro.Items.Add("12-Diciembre")
            Centro.SelectedIndex = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If


        sbConfiguraTitulosGrid()

        Cursor = Cursors.Default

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

    Private Sub sbConfiguraTitulosGrid()

        Try

            sbInicializacionGrid(CGrid)

            CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGrid.Tabla = Grid
            CGrid.Forma = Me
            CGrid.NumLineas = 1

            Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            CGrid.NumLineas = vNLineas

            ' Titulos: Cabeceras de la Grid            
            '                  0    1      2      3
            CGrid.Titulos = "Doc|Serie|Numero|Numero Interno|Fecha|Hora|Usuario|Acción"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3
            CGrid.NumCar = "005005008008010008002100"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGrid.Decimales = "0000000000000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGrid.Alinear = "22222220"
            CGrid.AlinearCab = "22222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGrid.TipoCampo = "AAAAFAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 9
            CGrid.ColInvisible = 0

            CGrid.Config_Grid()

            Grid.ScrollBars = ScrollBars.Both

            ' Grid de la izquierda

            sbInicializacionGrid(CGridIzda)

            CGridIzda.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridIzda.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridIzda.Tabla = Gridizda
            CGridIzda.Forma = Me
            CGridIzda.NumLineas = 1

            Dim vNLineas1 As Integer = Int((Gridizda.Height - Gridizda.get_RowHeight(0)) / Gridizda.get_RowHeight(0))
            CGridIzda.NumLineas = vNLineas1

            ' Titulos: Cabeceras de la Grid            
            '                  0    1      2      3
            CGridIzda.Titulos = "Dupli|Doc|Serie|Numero"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3
            CGridIzda.NumCar = "0050050050100"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGridIzda.Decimales = "00000000"
            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGridIzda.Alinear = "2222"
            CGridIzda.AlinearCab = "2222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGridIzda.TipoCampo = "AAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridIzda.NumCol = 4
            CGridIzda.ColInvisible = 0

            CGridIzda.Config_Grid()

            Gridizda.ScrollBars = ScrollBars.Both



            ' Grid de Abajo

            sbInicializacionGrid(CGridAlba)
            CGridAlba.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridAlba.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridAlba.Tabla = Gridalba
            CGridIzda.Forma = Me
            CGridIzda.NumLineas = 1

            Dim vNLineas2 As Integer = Int((Gridalba.Height - Gridalba.get_RowHeight(0)) / Gridalba.get_RowHeight(0))
            CGridAlba.NumLineas = vNLineas2

            ' Titulos: Cabeceras de la Grid            
            '                     0    1     2      3    4      5       6       7         8          9         10         11
            CGridAlba.Titulos = "Ftra|Doc|Serie|Numero|Fecha|Cliente|Nombre|Nº Factura|F.Factura|F.Modifica|H.Modifi|Numero Interno"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3
            CGridAlba.NumCar = "001005005010010005035010010010010010"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3
            CGridAlba.Decimales = "0000000000000000000000"
            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123
            CGridAlba.Alinear = "222222022220"
            CGridAlba.AlinearCab = "22222222222"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123
            CGridAlba.TipoCampo = "AAAAAAAAAAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridAlba.NumCol = 12
            CGridAlba.ColInvisible = 0

            CGridAlba.Config_Grid()

            Gridalba.ScrollBars = ScrollBars.Both




        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Cursor = Cursors.WaitCursor
        Application.DoEvents()


        Dim vSR As New System.IO.StreamReader(vDirectorio & "\log\" & vAnoCurso & "usuario.log")
        Dim vCadena As String = ""
        Dim vTipo As String = ""
        Dim vSerie As String = ""
        Dim vNumero As String = ""
        Dim vNumInterno As String = ""
        Dim vFecha As String = ""
        Dim vHora As String = ""
        Dim vUsuario As String = ""
        Dim vAccion As String = ""
        Dim vGraba As Boolean
        Dim Posi As Integer = 0
        Dim vMes As String = ""

        vMes = fnLeft(Centro.Text, 2)

        Try
            lsTablas(IseguiAlba).VaciarTabla()

            Do Until vSR.EndOfStream

                vCadena = vSR.ReadLine

                Application.DoEvents()


                If vCadena.ToUpper.Contains("CABECERA_ALBARANES") = True Then
                    If SDbl(vMes) = SDbl(Mid(vCadena, 4, 2)) Or vMes = "**" Then

                        vFecha = vCadena.Substring(0, 10) 'fecha
                        vHora = vCadena.Substring(12, 8) 'hora
                        vUsuario = vCadena.Substring(22, 2) 'usuario
                        vAccion = vCadena.Substring(113) 'accion
                        vTipo = ""
                        Posi = InStr(vCadena, "Tipo Doc=")
                        If Posi <> 0 Then vTipo = Mid(vCadena, Posi + 9, 1) 'Tipo Documento
                        vSerie = ""
                        Posi = InStr(vCadena, "Serie=")
                        If Posi <> 0 Then vSerie = Mid(vCadena, Posi + 6, 3) 'Serie

                        vNumero = ""
                        Posi = InStr(vCadena, "Numero=")
                        If Posi <> 0 Then vNumero = Mid(vCadena, Posi + 7, 6) 'Numerp

                        vNumInterno = ""
                        Posi = InStr(vCadena, "Numero Interno=")
                        If Posi <> 0 Then vNumInterno = Mid(vCadena, Posi + 15, 8) 'Numerp

                        vGraba = False

                        ' If vNumero.Trim = "788031" Then Stop
                        'B-_26585
                        lsTablas(IseguiAlba).GetEqual("Tipo_Doc='" & vTipo.Trim & "' and Serie='" & vSerie.Trim & "' and Numero='" & vNumero.Trim & "' and Numero_Interno='" & vNumInterno.Trim & "'")

                        If lsTablas(IseguiAlba).Status = 4 Then vGraba = True
                        'If lsTablas(IseguiAlba).Status = 0 Then
                        'If lsTablas(IseguiAlba).Fila("Numero_Interno").ToString.Trim <> vNumInterno.Trim Then vGraba = True
                        'End If
                        If Mid(vNumInterno.Trim, 3, 1) <> "_" Or vTipo.Trim = "T" Then vGraba = False

                        If vGraba = True Then

                            lsTablas(IseguiAlba).AddNew()

                            lsTablas(IseguiAlba).Fila("Tipo_Doc") = vTipo.Trim
                            lsTablas(IseguiAlba).Fila("Serie") = vSerie.Trim
                            lsTablas(IseguiAlba).Fila("Numero") = vNumero.Trim
                            lsTablas(IseguiAlba).Fila("Numero_Interno") = vNumInterno.Trim
                            lsTablas(IseguiAlba).Fila("Fecha") = vFecha.Trim
                            lsTablas(IseguiAlba).Fila("Hora") = vHora.Trim
                            lsTablas(IseguiAlba).Fila("Operario") = vUsuario.Trim
                            lsTablas(IseguiAlba).Fila("Accion") = vAccion.Trim

                            lsTablas(IseguiAlba).Insert()

                            If lsTablas(IseguiAlba).Status <> 0 Then
                                sbERRORES(lsTablas(IseguiAlba), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                                Cursor = Cursors.Default
                                Exit Sub
                            End If

                        End If
                    End If
                End If
            Loop


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try


        vSR.Close()
        vSR.Dispose()



        Cursor = Cursors.Default
        Application.DoEvents()


    End Sub

    Private Sub Gridizda_Click(sender As Object, e As EventArgs) Handles Gridizda.Click
        Leer_datos()
    End Sub

    Sub Carga_Datos()


        Dim vLineaGrid As Integer = 0

        Try
            CGridIzda.Borra_Grid()
            Gridizda.Rows = 1000000
            Gridizda.BeginUpdate()


            '---- cargar IVAS anteriores -----
            vSQL = "SELECT count (id) as dupli ,tipo_doc,serie,numero FROM " & lsTablas(IseguiAlba).Tabla_Parseada & " group by tipo_doc,serie,numero order by Numero"

            lsTablas(IseguiAlba).Lector_Cargar(vSQL)
            Do Until lsTablas(IseguiAlba).Lector.Read = False
                If lsTablas(IseguiAlba).Lector("dupli") > 1 Then
                    vLineaGrid = vLineaGrid + 1

                    Gridizda(vLineaGrid, 0) = lsTablas(IseguiAlba).Lector("dupli")
                    Gridizda(vLineaGrid, 1) = lsTablas(IseguiAlba).Lector("Tipo_Doc")
                    Gridizda(vLineaGrid, 2) = lsTablas(IseguiAlba).Lector("Serie")
                    Gridizda(vLineaGrid, 3) = lsTablas(IseguiAlba).Lector("Numero")


                End If
            Loop
            '---------------------------------
            Gridizda.EndUpdate()
            Gridizda.Rows = vLineaGrid + 1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        lsTablas(IseguiAlba).Lector_Cerrar()







        Cursor = Cursors.Default
        Application.DoEvents()

    End Sub


    Sub Leer_datos()

        Dim vLineaGrid As Integer = 0

        Try
            CGrid.Borra_Grid()
            Grid.Rows = 10000000
            Grid.BeginUpdate()


            '---- cargar IVAS anteriores -----
            vSQL = "SELECT * from  " & lsTablas(IseguiAlba).Tabla_Parseada & " where tipo_Doc='" & Gridizda.get_TextMatrix(Gridizda.Row, 1).Trim & "' and Serie='" & Gridizda.get_TextMatrix(Gridizda.Row, 2).Trim & "' and numero='" & Gridizda.get_TextMatrix(Gridizda.Row, 3).Trim & "'"

            lsTablas(IseguiAlba).Lector_Cargar(vSQL)
            Do Until lsTablas(IseguiAlba).Lector.Read = False
                vLineaGrid = vLineaGrid + 1
                Grid(vLineaGrid, vcTipo) = lsTablas(IseguiAlba).Lector("Tipo_Doc")
                Grid(vLineaGrid, vCSerie) = lsTablas(IseguiAlba).Lector("Serie")
                Grid(vLineaGrid, vCNumero) = lsTablas(IseguiAlba).Lector("Numero")
                Grid(vLineaGrid, vCNumInterno) = lsTablas(IseguiAlba).Lector("Numero_Interno")
                Grid(vLineaGrid, vCFecha) = lsTablas(IseguiAlba).Lector("fecha")
                Grid(vLineaGrid, vCHora) = lsTablas(IseguiAlba).Lector("Hora")
                Grid(vLineaGrid, vCOperario) = lsTablas(IseguiAlba).Lector("Operario")
                Grid(vLineaGrid, vCAccion) = lsTablas(IseguiAlba).Lector("Accion")

            Loop
            '---------------------------------
            Grid.EndUpdate()
            Grid.Rows = vLineaGrid + 1
            Grid.ScrollBars = ScrollBars.Both


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(IseguiAlba).Lector_Cerrar()


        ' Leo la Cabecera
        vLineaGrid = 0

        Try
            CGridAlba.Borra_Grid()
            Gridalba.Rows = 1000000
            Gridalba.BeginUpdate()


            '---- cargar IVAS anteriores -----
            vSQL = "SELECT * from  " & lsTablas(Icab).Tabla_Parseada & " where tipoDoc='" & Gridizda.get_TextMatrix(Gridizda.Row, 1).Trim & "' and Serie='" & Gridizda.get_TextMatrix(Gridizda.Row, 2).Trim & "' and numero='" & Gridizda.get_TextMatrix(Gridizda.Row, 3).Trim & "'"

            lsTablas(Icab).Lector_Cargar(vSQL)
            Do Until lsTablas(Icab).Lector.Read = False
                vLineaGrid = vLineaGrid + 1


                Gridalba(vLineaGrid, 0) = lsTablas(Icab).Lector("Facturado")
                Gridalba(vLineaGrid, 1) = lsTablas(Icab).Lector("TipoDoc")
                Gridalba(vLineaGrid, 2) = lsTablas(Icab).Lector("Serie")
                Gridalba(vLineaGrid, 3) = lsTablas(Icab).Lector("Numero")
                Gridalba(vLineaGrid, 4) = fnValidaFecha(lsTablas(Icab).Lector("fecha"), SentidoFecha.F_Leer)
                Gridalba(vLineaGrid, 5) = lsTablas(Icab).Lector("Cliente")
                Gridalba(vLineaGrid, 6) = lsTablas(Icab).Lector("Nombre")
                Gridalba(vLineaGrid, 7) = lsTablas(Icab).Lector("Nfactura")
                Gridalba(vLineaGrid, 8) = fnValidaFecha(lsTablas(Icab).Lector("fechafactura"), SentidoFecha.F_Leer)
                Gridalba(vLineaGrid, 9) = fnValidaFecha(lsTablas(Icab).Lector("fechamod"), SentidoFecha.F_Leer)
                Gridalba(vLineaGrid, 10) = lsTablas(Icab).Lector("Horamod")
                Gridalba(vLineaGrid, 11) = lsTablas(Icab).Lector("Numero_interno")

            Loop
            '---------------------------------
            Gridalba.EndUpdate()
            Gridalba.Rows = vLineaGrid + 1


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(Icab).Lector_Cerrar()


    End Sub

    Sub Imprime_Datos()
        Try
            LP.Pantalla = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            For i As Integer = 1 To Gridizda.Rows - 1
                If LP.HojasTotales = 0 Then sbCabecera()
                If Gridizda(i, 0) = "" Then Exit For
                LP.Col(0, 0).Detalle = Gridizda(i, 0)
                LP.Col(1, 0).Detalle = Gridizda(i, 1)
                LP.Col(2, 0).Detalle = Gridizda(i, 2)
                LP.Col(3, 0).Detalle = Gridizda(i, 3)

                LP.Col(4, 0).Detalle = ""
                LP.Col(5, 0).Detalle = ""
                LP.Col(6, 0).Detalle = ""


                vSQL = "Select * from  " & lsTablas(Icab).Tabla_Parseada & " where tipoDoc='" & Gridizda(i, 1).Trim & "' and Serie='" & Gridizda(i, 2).Trim & "' and numero='" & Gridizda(i, 3).Trim & "'"

                lsTablas(Icab).Lector_Cargar(vSQL)
                Do Until lsTablas(Icab).Lector.Read = False
                    LP.Col(4, 0).Detalle = fnValidaFecha(lsTablas(Icab).Lector("fecha"), SentidoFecha.F_Leer)
                    LP.Col(5, 0).Detalle = lsTablas(Icab).Lector("Cliente")
                    LP.Col(6, 0).Detalle = lsTablas(Icab).Lector("Nombre")
                Loop
                lsTablas(Icab).Lector_Cerrar()


                LP.ImprimeDetalle(0)

            Next


            LP.FinListado()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCabecera()

        Application.DoEvents()

        Try

            '---------------------------------------------------------------

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 7
            LP.Columnas(0) = 7

            '---- Cargo los textos ----------------------------

            LP.Col(0, 0).Cabecera = "Dup."
            LP.Col(0, 0).Caracteres = 3

            LP.Col(1, 0).Cabecera = "Doc"
            LP.Col(1, 0).Caracteres = 1

            LP.Col(2, 0).Cabecera = "Serie"
            LP.Col(2, 0).Caracteres = 3

            LP.Col(3, 0).Cabecera = "Numero"
            LP.Col(3, 0).Caracteres = 6

            LP.Col(4, 0).Cabecera = "Fecha"
            LP.Col(4, 0).Caracteres = 10

            LP.Col(5, 0).Cabecera = "Cliente"
            LP.Col(5, 0).Caracteres = 5

            LP.Col(6, 0).Cabecera = "Nombre"
            LP.Col(6, 0).Caracteres = 35


            LP.Titulo = "INFORME ALBARANES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



    Private Sub LP_FinalListado() Handles LP.FinalListado
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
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




End Class