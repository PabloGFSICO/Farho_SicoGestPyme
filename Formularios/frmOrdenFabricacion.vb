Public Class frmOrdenFabricacion

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 16
    Dim vAMenu As Short = 1
    'Dim peF2Cli As ePermisosEspeciales
    'Dim peF2Art As ePermisosEspeciales
    '------------------------------

    Dim vIndice As Short

    '================================================
    'Declaraciones para Grid 'ESCANDALLO'
    '================================================    
    Dim CGridE As New SicoClasesNET2013.clsGrid()
    Dim vCStockE As Short = 0 'Stock        
    Dim vCCanE As Short = 1 'Cantidad escandallo  
    Dim vCRefE As Short = 2 'Referencia escandallo
    Dim vCDesE As Short = 3 'Descripcion escandallo
    Dim vCStockActualE As Short = 4 'Stock actual       
    '================================================    

    '================================================
    'Declaraciones para Grid 'OPCIONALES'
    '================================================    
    Dim CGridO As New SicoClasesNET2013.clsGrid()
    Dim vCStockO As Short = 0 'Stock        
    Dim vCCanO As Short = 1 'Cantidad opcionales    
    Dim vCRefO As Short = 2 'Referencia opcionales
    Dim vCDesO As Short = 3 'Descripcion opcionales
    Dim vCStockActualO As Short = 4 'stock actual
    '================================================    

    '================================================
    'Declaraciones para Grid 'ADICIONALES'
    '================================================    
    Dim CGridA As New SicoClasesNET2013.clsGrid()
    Dim vCStockA As Short = 0 'Stock estado
    Dim vCCanA As Short = 1 'Cantidad adicionales
    Dim vCRefA As Short = 2 'Referencia escandallo
    Dim vCDesA As Short = 3 'Descripcion 
    Dim vCStockActualA As Short = 4 'stock actual
    '================================================    

    Dim vHayStock As Boolean = True 'indica si hay stock de todos los componentes

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'CANCELAR
                    Close()



                Case 1 'FABRICAR
                    '===================================================================================================
                    'comprobar si hay stock de todos los componentes
                    '===================================================================================================
                    '---- #borrar# - 13/01/2020 ------------------------------------------------------
                    'Dim vHayStock As Boolean = True

                    'For f As Short = 1 To GridEsc.Rows - 1
                    '    If CGridE.Text(f, vCStockE) = "1" Then
                    '        vHayStock = False
                    '        Exit For
                    '    End If
                    'Next

                    'If vHayStock = True Then
                    '    For f As Short = 1 To GridO.Rows - 1
                    '        If CGridO.Text(f, vCStockO) = "1" Then
                    '            vHayStock = False
                    '            Exit For
                    '        End If
                    '    Next
                    'End If

                    'If vHayStock = True Then
                    '    For f As Short = 1 To GridA.Rows - 1
                    '        If CGridA.Text(f, vCStockA) = "1" Then
                    '            vHayStock = False
                    '            Exit For
                    '        End If
                    '    Next
                    'End If
                    '---- #borrar# - 13/01/2020 ------------------------------------------------------

                    If vHayStock = False Then
                        MsgBox("No se puede enviar a 'FABRICACIÓN'." & vbCrLf & "Falta stock en alguno de los componentes.", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    '===================================================================================================



                    If MsgBox("¿Enviar a 'FABRICACIÓN'?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub



                    '===================================================================================================
                    'ACTUALIZAR ESTADO CABECERA
                    '===================================================================================================
                    Try
                        If fnActualizarCabeceraOF(pnNOrden.Text, pnNOrden.Tag.ToString.Split("|")(0), "Estado='" & strEstadosFabricacion_Codigos.Linea & "'") = False Then
                            Exit Sub
                        End If
                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Actualización de CabeceraOF] - [NOrden=" & pnNOrden.Text & "] - " & ex.ToString)
                        Exit Sub
                    End Try
                    '===================================================================================================

                    vTraspasa = "S" 'para recargar la grid de ordenes

                    Close()



                Case 2 'finalizar fabricacion
                    If MsgBox("¿Confirmar finalización de producción?" & vbCrLf & vbCrLf & "Cantidad: " & pnPendiente.Text & vbCrLf & "Descripción: " & pnDescripcion.Text, MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    sbFinalizarOF()

                    vTraspasa = "S" 'para recargar la grid de ordenes
                    Close()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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

            Application.DoEvents()
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            Application.DoEvents()

            If fnAbrirTablas() = False Then vSalir = True

            sbConfiguraTitulosGrid_Escandallo()
            sbConfiguraTitulosGrid_Opcionales()
            sbConfiguraTitulosGrid_Adicionales()

            pnNOrden.Tag = vTraspasa 'año tabla | id
            vTraspasa = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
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



        Try
            sbLeerOrden(pnNOrden.Tag.ToString.Split("|")(0), pnNOrden.Tag.ToString.Split("|")(1))
        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

        Panel1.Visible = False

        Cursor = Cursors.Default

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

    Private Function fnNombreClientePedido(pNPedido As String) As String
        Exit Function

        Dim vAño As String = ""
        Dim vSerie As String = ""
        Dim vNumero As String = ""
        Dim vTabla As String = fnQuitarEmpresaAñoTabla(lsTablas(iCPCli).Tabla)

        fnNombreClientePedido = ""

        Try

            If pNPedido.Split("-").Length < 3 Then
                MsgBox("Error en el formato de 'Nº Pedido'.", MsgBoxStyle.Exclamation)
                Exit Function
            End If

            vAño = pNPedido.Split("-")(0)
            vSerie = pNPedido.Split("-")(1)
            vNumero = pNPedido.Split("-")(2)

            vTabla = "[" & vCodEmpre & vAño & vTabla & "]"

            fnNombreClientePedido = lsTablas(iCPCli).Leer_Registro_Libre(vTabla, "NombreCli", "Año='" & vAño & "' and serie='" & vSerie & "' and numero='" & vNumero & "'")

            If lsTablas(iCPCli).Status <> 0 And lsTablas(iCPCli).Status <> 4 Then
                sbERRORES(lsTablas(iCPCli), Name, "[Año=" & vAño & "][serie=" & vSerie & "][numero=" & vNumero & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[NPedido=" & pNPedido & "] - " & ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbConfiguraTitulosGrid_Escandallo()

        Try

            sbInicializacionGrid(CGridE)

            CGridE.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridE.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridE.Tabla = GridEsc
            CGridE.Forma = Me
            CGridE.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                   0      1         2           3          4
            CGridE.Titulos = "Stock|Cantidad|Referencia|Descripción|StockActual"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridE.NumCar = "003008015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0                  1                                  2 3
            CGridE.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridE.Alinear = "2100"
            CGridE.AlinearCab = "2200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridE.TipoCampo = "ANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridE.NumCol = 5
            CGridE.ColInvisible = 1

            CGridE.Config_Grid()

            GridEsc.ExtendLastCol = True
            GridEsc.ScrollBars = ScrollBars.Both

            CGridE.ListaDeImagenes(vCStockE, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Opcionales()

        Try

            sbInicializacionGrid(CGridO)

            CGridO.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridO.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridO.Tabla = GridO
            CGridO.Forma = Me
            CGridO.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                   0      1         2           3          4
            CGridO.Titulos = "Stock|Cantidad|Referencia|Descripción|StockActual"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridO.NumCar = "001006015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0                  1                                  2 3                                   
            CGridO.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridO.Alinear = "2100"
            CGridO.AlinearCab = "2200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridO.TipoCampo = "ANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridO.NumCol = 5
            CGridO.ColInvisible = 1

            CGridO.Config_Grid()

            GridO.ExtendLastCol = True
            GridO.ScrollBars = ScrollBars.Both

            CGridO.ListaDeImagenes(vCStockO, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_Adicionales()

        Try

            sbInicializacionGrid(CGridA)

            CGridA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridA.Tabla = GridA
            CGridA.Forma = Me
            CGridA.NumLineas = 1

            'Dim vNLineas As Integer = Int((Grid.Height - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
            'CGrid.NumLineas = vNLineas - vRestarLineasGrid

            ' Titulos: Cabeceras de la Grid            
            '                   0       1        2          3           4 
            CGridA.Titulos = "Stock|Cantidad|Referencia|Descripción|StockActual"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0  1  2  3
            CGridA.NumCar = "001006015035"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                    0                  1                                  2 3                                
            CGridA.Decimales = "00" & vDecimales.Unidades.ToString.PadLeft(2, "0") & "0000"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                 0123
            CGridA.Alinear = "2100"
            CGridA.AlinearCab = "2200"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                   0123
            CGridA.TipoCampo = "ANAA"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridA.NumCol = 5
            CGridA.ColInvisible = 1

            CGridA.Config_Grid()

            GridA.ExtendLastCol = True
            GridA.ScrollBars = ScrollBars.Both

            CGridA.ListaDeImagenes(vCStockA, imgStock)

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- MOSTRAR CERO EN COLUMNAS ---------------------------------------------------------
            '(Cuando la Grid no se carga con la clase, no muestra el 0. Entonces hay que hacer esto)
            'GridTra.set_ColFormat(vCSITr, "0")
            'GridTra.set_ColFormat(vCSATr, "0")
            '---------------------------------------------------------------------------------------            

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLeerOrden(pAñoTabla As Short, pId As Integer)
        Dim vLineaGridE As Short = 0
        Dim vLineaGridO As Short = 0
        Dim vLineaGridA As Short = 0
        Dim vSQL As String = ""
        Dim vRegOF As DataRow
        Dim vTablaOF As String = "[" & vCodEmpre & pAñoTabla & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"
        Dim vTablaEOF As String = "[" & vCodEmpre & pAñoTabla & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
        Dim vTablaArt As String = "[" & vCodEmpre & pAñoTabla & fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla) & "]"
        Dim vSQLDes As String = ""
        Dim vSQLActAlmacen As String = ""

        '======================================================================================================================
        'LEER CABECERA OF
        '======================================================================================================================
        Try
            vSQLDes = "isnull((Select Descripcion FROM " & vTablaArt & " where referencia=o.referencia),'<< NO EXISTE >>') as Descripcion"
            vSQL = "SELECT *," & vSQLDes & " from " & vTablaOF & " o where id=" & pId
            vRegOF = lsTablas(iCOF).LeerRegistro_GetRow(vSQL)
            If IsNothing(vRegOF) = True Then
                sbERRORES(lsTablas(iCOF), Name, "[vSQL=" & vSQL & "]")
                Exit Sub
            End If

            If vRegOF("TipoOF") = strTiposOF.Cliente Then
                pnPara.Text = vRegOF("NombreCliente")
            Else
                pnPara.Text = "STOCK"
            End If

            pnNOrden.Text = vRegOF("NumeroOF")
            pnFechaHora.Text = fnValidaFecha(vRegOF("FechaOF"), SentidoFecha.F_Leer) & " - " & vRegOF("HoraOF")
            pnReferencia.Text = vRegOF("referencia")
            pnReferencia.Tag = vRegOF("TipoProducto")
            pnDescripcion.Text = vRegOF("Descripcion")
            pnCantidad.Text = SDbl(vRegOF("cantidad"))
            pnFabricado.Text = SDbl(vRegOF("Fabricadas"))
            pnPendiente.Text = vRegOF("cantidad") - SDbl(pnFabricado.Text)
            pnEstado.Text = "?"
            pnEstado.Tag = vRegOF("estado")

            Select Case vRegOF("estado")
                Case strEstadosFabricacion_Codigos.Preparacion
                    pnEstado.Text = strEstadosFabricacion_Textos.Preparacion
                    pnEstado.BackColor = Color.Red
                    aBtn(1).Visible = True
                    aBtn(2).Visible = False

                Case strEstadosFabricacion_Codigos.Linea
                    pnEstado.Text = strEstadosFabricacion_Textos.Linea
                    pnEstado.BackColor = Color.FromArgb(192, 192, 0)
                    aBtn(1).Visible = False
                    aBtn(2).Visible = False

                    If pnReferencia.Tag = strTiposProductosConstantes.cProductoIntermedio Then
                        aBtn(2).Visible = True
                    End If

                Case strEstadosFabricacion_Codigos.EnCurso
                    pnEstado.Text = strEstadosFabricacion_Textos.EnCurso
                    pnEstado.BackColor = Color.Green
                    aBtn(1).Visible = False
                    aBtn(2).Visible = False

                    If pnReferencia.Tag = strTiposProductosConstantes.cProductoIntermedio Then
                        aBtn(2).Visible = True
                    End If

                Case strEstadosFabricacion_Codigos.Terminado
                    pnEstado.Text = strEstadosFabricacion_Textos.Terminado
                    pnEstado.BackColor = Color.LightGray
                    aBtn(1).Visible = False
                    aBtn(2).Visible = False
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Lectura CabeceraOF] - " & ex.ToString)
        End Try
        '======================================================================================================================



        '======================================================================================================================
        'LEER ESCANDALLO O.F. (Escandallo / Opcionales / Adicionales)
        '======================================================================================================================
        CGridE.Borra_Grid()
        GridEsc.Rows = 1000000
        GridEsc.BeginUpdate()

        CGridO.Borra_Grid()
        GridO.Rows = 1000000
        GridO.BeginUpdate()

        CGridA.Borra_Grid()
        GridA.Rows = 1000000
        GridA.BeginUpdate()

        vLineaGridE = 0
        vLineaGridO = 0
        vLineaGridA = 0

        Try
            vSQLDes = "isnull((select Descripcion FROM " & vTablaArt & " where referencia=e.referencia),'<< NO EXISTE >>') as Descripcion"
            vSQLActAlmacen = "isnull((select ActualizaAlmacen FROM " & vTablaArt & " where referencia=e.referencia),'N') as ActualizaAlmacen"
            vSQL = "SELECT *, " & vSQLDes & ", " & vSQLActAlmacen & " FROM " & vTablaEOF & " e WHERE NumeroOF='" & pnNOrden.Text & "' ORDER BY id"

            lsTablas(iCOF).Lector_Cargar(vSQL)

            If IsNothing(lsTablas(iCOF).Lector) = False Then
                Do Until lsTablas(iCOF).Lector.Read = False
                    Select Case lsTablas(iCOF).Lector("tipo")
                        Case "O" 'producto opcional
                            vLineaGridO = vLineaGridO + 1
                            GridO(vLineaGridO, vCRefO) = lsTablas(iCOF).Lector("Referencia")
                            GridO(vLineaGridO, vCDesO) = lsTablas(iCOF).Lector("Descripcion")
                            GridO(vLineaGridO, vCCanO) = lsTablas(iCOF).Lector("Cantidad")
                            GridO(vLineaGridO, vCStockActualO) = "0" 'stock actual
                            CGridO.Text(vLineaGridO, vCStockO) = "0" 'icono stock

                            '========================================================================================================== '01/12/2020: Se quita control de stock (Ralentiza mucho la lectura) 'D1-207
                            ''---- comprobar si el articulo tiene control de stock --------------------------------------------
                            'If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                            '    GridO(vLineaGridO, vCStockActualO) = fnDameStock(lsTablas(iCOF).Lector("Referencia"))
                            '    If SDbl(GridO(vLineaGridO, vCStockActualO)) - SDbl(GridO(vLineaGridO, vCCanO)) < 0 Then
                            '        CGridO.Text(vLineaGridO, vCStockO) = "1"
                            '        vHayStock = False
                            '    Else
                            '        CGridO.Text(vLineaGridO, vCStockO) = "0"
                            '    End If
                            'End If
                            ''-------------------------------------------------------------------------------------------------
                            '========================================================================================================== '01/12/2020: Se quita control de stock (Ralentiza mucho la lectura)



                        Case "A" 'producto adicional
                            vLineaGridA = vLineaGridA + 1
                            GridA(vLineaGridA, vCRefA) = lsTablas(iCOF).Lector("Referencia")
                            GridA(vLineaGridA, vCDesA) = lsTablas(iCOF).Lector("Descripcion")
                            GridA(vLineaGridA, vCCanA) = lsTablas(iCOF).Lector("Cantidad")
                            GridA(vLineaGridA, vCStockActualA) = "0" 'stock actual
                            CGridA.Text(vLineaGridA, vCStockA) = "0" 'icono stock

                            '========================================================================================================== '01/12/2020: Se quita control de stock (Ralentiza mucho la lectura) 'D1-207
                            ''---- comprobar si el articulo tiene control de stock --------------------------------------------
                            'If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                            '    GridA(vLineaGridA, vCStockActualA) = fnDameStock(lsTablas(iCOF).Lector("Referencia"))
                            '    If SDbl(GridA(vLineaGridA, vCStockActualA)) - SDbl(GridA(vLineaGridA, vCCanA)) < 0 Then
                            '        CGridA.Text(vLineaGridA, vCStockA) = "1"
                            '        vHayStock = False
                            '    Else
                            '        CGridA.Text(vLineaGridA, vCStockA) = "0"
                            '    End If
                            'End If
                            ''-------------------------------------------------------------------------------------------------
                            '========================================================================================================== '01/12/2020: Se quita control de stock (Ralentiza mucho la lectura) 



                        Case Else 'producto de escandallo
                            vLineaGridE = vLineaGridE + 1
                            GridEsc(vLineaGridE, vCRefE) = lsTablas(iCOF).Lector("Referencia")
                            GridEsc(vLineaGridE, vCDesE) = lsTablas(iCOF).Lector("Descripcion")
                            GridEsc(vLineaGridE, vCCanE) = lsTablas(iCOF).Lector("Cantidad")
                            GridEsc(vLineaGridE, vCStockActualE) = "0"
                            CGridE.Text(vLineaGridE, vCStockE) = "0" 'icono stock

                            '========================================================================================================== '01/12/2020: Se quita control de stock (Ralentiza mucho la lectura) 'D1-207
                            ''---- comprobar si el articulo tiene control de stock ---------------------------------------
                            'If lsTablas(iCOF).Lector("ActualizaAlmacen") = "S" Then
                            '    GridEsc(vLineaGridE, vCStockActualE) = fnDameStock(lsTablas(iCOF).Lector("Referencia"))
                            '    If SDbl(GridEsc(vLineaGridE, vCStockActualE)) - SDbl(GridEsc(vLineaGridE, vCCanE)) < 0 Then
                            '        CGridE.Text(vLineaGridE, vCStockE) = "1"
                            '        vHayStock = False
                            '    Else
                            '        CGridE.Text(vLineaGridE, vCStockE) = "0"
                            '    End If
                            'End If
                            ''--------------------------------------------------------------------------------------------
                            '========================================================================================================== '01/12/2020: Se quita control de stock (Ralentiza mucho la lectura) 
                    End Select
                Loop
            End If

            GridEsc.EndUpdate()
            GridEsc.Rows = vLineaGridE + 1

            GridO.EndUpdate()
            GridO.Rows = vLineaGridO + 1

            GridA.EndUpdate()
            GridA.Rows = vLineaGridA + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Lectura EscandalloOF] - " & ex.ToString)
        End Try

        If IsNothing(lsTablas(iCOF).Lector) = False Then
            lsTablas(iCOF).Lector_Cerrar()
        End If
        '======================================================================================================================



        '---- Se quita control de stock (Relentiza mucho la lectura) ---- 'D1-207
        GridEsc.set_ColWidth(vCStockE, 0)
        GridO.set_ColWidth(vCStockO, 0)
        GridA.set_ColWidth(vCStockA, 0)
        '----------------------------------------------------------------

    End Sub

    Private Sub sbFinalizarOF()
        ' Mod 29/01/2022. Se cambia para que coja el año de la Orden. Porque si coje el de apertura. da error en la ordenes de antes del cierre
        'Dim vAñoOF As String = Year(pnFechaHora.Text.Split("-")(0).Trim)
        Dim vAñoOF As String = pnNOrden.Tag.ToString.Split("|")(0)


        '=====================================================================
        'GRABAR MOVIMIENTOS DE FABRICACION
        '=====================================================================
        Try
            '---- MOVIMIENTO DE ENTRADA DEL PRODUCTO FABRICADO -------------
            If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada, pnReferencia.Text, SDbl(pnPendiente.Text), pnNOrden.Text) = False Then
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Fabricación finalizada manualmente.", vCodOper, "[NOrden=" & pnNOrden.Text & "][AñoOF=" & vAnoCurso & "]")
            End If
            '-------------------------------------------------------------

            '---- MOVIMIENTOS DE SALIDA DEL ESCANDALLO_OF  -----------------------------
            Dim vSQL As String = "select referencia,cantidadUnidad from [" & vCodEmpre & vAnoCurso & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] where numeroOF='" & pnNOrden.Text & "'"
            fnAbreTablaAux(iAux1, iEOF, Name)

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida, lsTablas(iAux1).Lector("referencia"), SDbl(pnPendiente.Text) * lsTablas(iAux1).Lector("cantidadUnidad"), pnNOrden.Text)
                    Loop
                End If

            Catch ex As Exception
                If IsNothing(lsTablas(iAux1).Lector) = False Then lsTablas(iAux1).Lector_Cerrar()

                sbOnERROR(Name, ex.Message, "[Grabando movimientos de salida del escandallo] - [vSQL=" & vSQL & "]", False)
                MsgBox("Error al grabar movimientos de escandallo.", MsgBoxStyle.Critical)
                Exit Sub
            End Try

            If IsNothing(lsTablas(iAux1).Lector) = False Then lsTablas(iAux1).Lector_Cerrar()
            '-------------------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando movimientos de fabricacion] - " & ex.ToString, False)
            MsgBox("Error al grabar movimientos de fabricación.", MsgBoxStyle.Critical)
            Exit Sub
        End Try
        ''=====================================================================



        '=====================================================================
        'ELIMINAR REGISTRO DE [IDENTIFICACION_ALUMINIO]
        '=====================================================================
        Try

            Dim vSQL As String = "DELETE FROM " & lsTablas(iIDAlu).Tabla_Parseada & " WHERE NumeroOF='" & pnNOrden.Text & "'"

            If lsTablas(iIDAlu).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iIDAlu), Name, "[vSQL=" & vSQL & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Eliminando Identificacion_Aluminio] - " & ex.ToString)
        End Try
        '=====================================================================



        '=====================================================================
        'ACTUALIZAR "Cantidad fabricada" y "Estado" en [CABECERA_OF]                
        '=====================================================================
        Try

            If fnActualizarCabeceraOF(pnNOrden.Text, vAñoOF, "Fabricadas=Fabricadas+" & SDbl(pnPendiente.Text) & ", Estado=CASE WHEN Fabricadas+" & SDbl(pnPendiente.Text) & ">=Cantidad THEN '" & strEstadosFabricacion_Codigos.Terminado & "' ELSE '" & strEstadosFabricacion_Codigos.EnCurso & "' END") = False Then
                MsgBox("Error al actualizar orden de fabricación.", MsgBoxStyle.Critical)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Grabando movimientos de fabricacion] - " & ex.ToString, False)
        End Try
        '=====================================================================

    End Sub

#End Region

End Class
