Public Class frmHistoricoReparacionNSerie

#Region "Definiciones"

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCFec As Short = 0 'Columna fecha
    Dim vCOpe As Short = 1 'Operario reparacion
    Dim vCDes As Short = 2 'Motivo reparación    
    '================================================        

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'cerrar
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
            sbCerrarTablas(Me)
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



            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Height = Screen.PrimaryScreen.WorkingArea.Height ' Me.Parent.ClientSize.Height
            Me.Left = (Screen.PrimaryScreen.WorkingArea.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid()

            pnNSerie.Text = vTraspasa
            vTraspasa = ""

            sbLeer()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        Try

            If vSalir = True Then
                vSalir = False
                Me.Close()
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



    '==================================================================================================================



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

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                  0      1           2     
            CGrid.Titulos = "Fecha|Operario|Motivo reparación"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2
            CGrid.NumCar = "012025050"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2
            CGrid.Decimales = "000000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                012
            CGrid.Alinear = "200"
            CGrid.AlinearCab = "200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  012
            CGrid.TipoCampo = "FAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 3
            CGrid.ColInvisible = 0

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGrid.ColorLineaPar = Color.White
            CGrid.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------

            CGrid.Config_Grid()

            Grid.ExtendLastCol = True
            'Grid.ScrollBars = ScrollBars.Vertical
            Grid.ScrollBars = ScrollBars.Both

            'CGrid.ListaDeImagenes(vCSel, imageList1)


            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

            'Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
            'Grid.ScrollBars = ScrollBars.Vertical

            Grid.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()
        Dim vLineaGrid As Integer = 0
        Dim vSQL As String = "select FechaFin, isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=r.operarioCierre),'') as OperarioCierre, MotivoReparacion FROM " & lsTablas(iRep).Tabla_Parseada & " r where NSerie='" & pnNSerie.Text & "' and FechaFin>0 ORDER BY FechaFin DESC,Numero_Reparacion DESC"

        sbMostrarMensaje(eTipoMensaje.Info, True, "Cargando historial...")

        Try

            CGrid.Borra_Grid()
            Grid.ScrollBars = ScrollBars.None
            Grid.Rows = 1000000
            Grid.BeginUpdate()

            lsTablas(iRep).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iRep).Lector) = False Then
                Do Until lsTablas(iRep).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablas(iRep).Lector("FechaFin"), SentidoFecha.F_Leer)
                    Grid(vLineaGrid, vCOpe) = lsTablas(iRep).Lector("OperarioCierre")
                    Grid(vLineaGrid, vCDes) = lsTablas(iRep).Lector("MotivoReparacion")
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        Grid.EndUpdate()
        Grid.Rows = vLineaGrid + 1
        Grid.ScrollBars = ScrollBars.Both

        lsTablas(iRep).Lector_Cerrar()

        sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)

    End Sub


#End Region

End Class
