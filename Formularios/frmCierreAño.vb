Public Class frmCierreAño
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    Private vIndice As Short

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL1 As String = ""
    Dim vNombreTablaOrigen As String = ""
    Dim vNombreTablaDestino As String = ""
    Dim vAñoDestino As String = ""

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

#Region "Botones"

    Private Sub me_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Actualiza
                    If List2.Items.Count > 0 Or List3.Items.Count > 0 Then
                        MsgBox("¡¡ATENCION!!" & vbCrLf & vbCrLf & "Tiene articulos duplicados o documentos sin Número.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    sbLectura()

                    MsgBox("Cierre de año finalizado.", MsgBoxStyle.Information)

                    Me.Close()
                    Exit Sub

                Case 1 'Fin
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

            Total.Text = "" : Actual.Text = ""

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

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

        MsgBox("¡¡ATENCION!!" & vbCrLf & "Debe hacer una Copia de Seguridad antes de ejecutar este proceso.", MsgBoxStyle.Information)

        sbBusca_Duplicados


    End Sub

#End Region

    '========================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            fnAbreTablaAux(iAux2, iCRec, Me.Name)

            fnAbreTablaAux(iAuxStk, IArAl, Me.Name)

            fnAbreTablaAux(iAuxLot, iLot, Me.Name)

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbLectura()

        Total.Text = "" : Actual.Text = ""
        vAñoDestino = SDbl(vAnoCurso) + 1

        Try

            Cursor = Cursors.WaitCursor
            Application.DoEvents()

            ' Regulariza el Precio Medio de Costo
            If aChk(1).Checked = True Then
                lsTablas(IregulaPmc).VaciarTabla(lsTablas(IregulaPmc).Tabla)
                vFiltroAlmacen = ""
                sbCrea_IPmcmedio(PGB, Mensaje, Total, Actual)
                sbRegulariza_PMC(PGB, Mensaje, Total, Actual)
            End If

            ' Borra Stock Lotes y facturas sin numero
            Borra_Datos()

            ' Paso los Numeradores
            Pasa_Numeradores()

            ' Paso Los Articulos
            Pasa_Articulos()

            ' Paso Articulos Almacen
            Pasa_Articulos_Almacen()

            ' Paso Articulos Almacen
            Pasa_Stock_Lotes()

            ' Paso la Cebecera y Detalle de los Pedidos
            Pasa_Pedidos()

            '---- PASAR ALBARANES PENDIENTES AL AÑO NUEVO -------------
            If aChk(0).Checked = True Then
                Pasa_Albaranes()
            End If
            '----------------------------------------------------------

            'actualizar el año a los registros de Usuarios y empresa.
            sbActualizarAñoUsuarios()

            'inicializar numeradores
            sbIniciarNumeradores()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

        sbGrabarAccionUsuario(Name, "Cierre de año finalizado.", vCodOper, "[Empresa=" & vCodEmpre & "][Año=" & vAnoCurso & "]")

        Mensaje.Texto = ""

        Application.DoEvents()

    End Sub

    Sub Pasa_Articulos()
        Try
            '====================================================================================================
            'COPIAR TABLA
            '====================================================================================================

            vNombreTablaOrigen = lsTablas(iArt).Tabla
            vNombreTablaDestino = Replace(lsTablas(iArt).Tabla, vAnoCurso, vAñoDestino)


            Dim vSql As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql.ExisteTabla(vNombreTablaDestino) = True Then
                If MsgBox("Ya existe el Archivo con Datos [" & vNombreTablaDestino & "]." & vbCrLf & "¿Desea sobreescribir los Datos Existentes..?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                    Exit Sub
                End If
            Else
                If lsTablas(iArt).Ejecuta_SQL_Conexion(fnCrearTabla("ARTICULOS", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If


            If vSql.CopiarTabla(vNombreTablaOrigen, vNombreTablaDestino, True, True) = False Then
                MsgBox(vSql.ErrorMsg, MsgBoxStyle.Critical)
            End If

            Try
                If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE [" & vNombreTablaDestino & "] SET PMCostoIni=PMCosto") = False Then
                    MsgBox("Error al actualizar El Articulo PMCincial=PMCActual.", MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                sbOnERROR("sbIguala_Precio_Medio_Costo_Inicial_Actual", ex.ToString)
            End Try


            '====================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Pasa_Articulos_Almacen()

        Dim vSQL As String = ""
        Dim vSQLStock As String = ""

        Try

            vNombreTablaDestino = Replace(lsTablas(IArAl).Tabla, vAnoCurso, vAñoDestino)

            Dim vSql1 As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql1.ExisteTabla(vNombreTablaDestino) = True Then
                If MsgBox("Ya existe el archivo con datos [" & vNombreTablaDestino & "]." & vbCrLf & "¿Desea sobreescribir los datos existentes?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                    Exit Sub
                End If
            Else
                If lsTablas(IArAl).Ejecuta_SQL_Conexion(fnCrearTabla("ARTICULOS_ALMACEN", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If

            lsTablas(IArAl).VaciarTabla(vNombreTablaDestino)

            '====================================================================================================
            'ACTUALIZAR LA CANTIDAD INICIAL AÑO
            '====================================================================================================
            vSQLStock = fnSQLStockActual("and almacen=artAlm.codigo", "and codigo=artAlm.codigo", " and codigo=artAlm.codigo", True, " AND AlmacenDeposito=artAlm.codigo")
            vSQL = "INSERT INTO [" & vNombreTablaDestino & "] (referencia, almacen, StockInicial) (SELECT a.referencia, ArtAlm.codigo, (" & vSQLStock & ") as StockActual1 FROM " & lsTablas(iArt).Tabla_Parseada & " A, " & lsTablas(iAlm).Tabla_Parseada & " ArtAlm WHERE a.actualizaAlmacen='S' and (" & vSQLStock & ")<>0)"
            If lsTablas(IArAl).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbGrabarSQLlog(lsTablas(IArAl), Name, "[vSQL=" & vSQL & "]")
                MsgBox("Error al actualizar el Almacén Inicial." & vbCrLf & lsTablas(IArAl).ErrorMsg, MsgBoxStyle.Critical)
            End If
            '====================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Pasa_Stock_Lotes()
        Dim StckInicial As Double = 0
        Dim vSqlStok As String = ""

        Try
            '====================================================================================================
            'COPIAR TABLA
            '====================================================================================================

            vNombreTablaOrigen = lsTablas(iStLot).Tabla
            vNombreTablaDestino = Replace(lsTablas(iStLot).Tabla, vAnoCurso, vAñoDestino)

            Mensaje.Texto = "Regularizando Stock Lotes"

            Dim vSql As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql.ExisteTabla(vNombreTablaDestino) = True Then
                If MsgBox("Ya existe el Archivo con Datos [" & vNombreTablaDestino & "]." & vbCrLf & "¿Desea sobreescribir los Datos Existentes..?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                    Exit Sub
                End If
            Else
                If lsTablas(iStLot).Ejecuta_SQL_Conexion(fnCrearTabla("STOCK_LOTES", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If

            lsTablas(iStLot).VaciarTabla(vNombreTablaDestino)


            ' Pongo la Cantidad inical

            fnAbreTablaAux(iAux1, iLot, Me.Name, vAnoCurso)


            vSQL1 = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " ORDER BY Referencia,Lote"

            Application.DoEvents()

            Total.Text = lsTablas(iAux1).TotalRecords

            PGB.Minimum = 0 : PGB.Maximum = 100 : vContador = 0
            vNumeroRegistros = lsTablas(iAux1).TotalRecords

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL1)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False

                        vContador = vContador + 1
                        If vContador <= vNumeroRegistros Then PGB.Value = Int(vContador * 100 / vNumeroRegistros)
                        Actual.Text = vContador
                        Application.DoEvents()
                        ' Leo el Stock y si es diferente de 0 lo actualizo el stock Inicial    
                        StckInicial = fnDameStockLotes(vSQLLectura("Referencia"), vSQLLectura("Lote"))
                        If StckInicial <> 0 Then
                            vSqlStok = "INSERT INTO [" & vNombreTablaDestino & "] (Referencia," &
                                                                         "Lote," &
                                                                         "StockInicial)" &
                                                             " VALUES('" & vSQLLectura("Referencia") & "'," &
                                                                     "'" & vSQLLectura("Lote") & "'," &
                                                                     "'" & Replace(SDbl(StckInicial), ",", ".") & "')"
                            If lsTablas(iStLot).Ejecuta_SQL_Conexion(vSqlStok) = False Then
                                sbGrabarSQLlog(lsTablas(iStLot), Name, "[vSqlStok=" & vSqlStok & "]")
                                MsgBox("Error al actualizar El Stock Inicial ." & vbCrLf & lsTablas(iStLot).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        End If
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing

                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            fnCierraTablaAux(lsTablas(iAux1))
            '====================================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Pasa_Pedidos()

        Try
            ' Paso la Cabecera

            Mensaje.Texto = "Pasando Cabecera Pedidos"
            Application.DoEvents()


            vNombreTablaOrigen = lsTablas(iCPPro).Tabla
            vNombreTablaDestino = Replace(lsTablas(iCPPro).Tabla, vAnoCurso, vAñoDestino)

            Dim vSql As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql.ExisteTabla(vNombreTablaDestino) = False Then
                If lsTablas(iCPPro).Ejecuta_SQL_Conexion(fnCrearTabla("CABECERA_PED_PROVEEDORES", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If

            End If


            vNombreTablaOrigen = lsTablas(iDPPro).Tabla
            vNombreTablaDestino = Replace(lsTablas(iDPPro).Tabla, vAnoCurso, vAñoDestino)

            If vSql.ExisteTabla(vNombreTablaDestino) = False Then
                If lsTablas(iDPPro).Ejecuta_SQL_Conexion(fnCrearTabla("DETALLE_PED_PROVEEDORES", "[" & vNombreTablaDestino & "]")) = False Then
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]", MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If

            fnAbreTablaAux(iAux1, iCPPro, Me.Name, vAñoDestino)

            ' Compruebo que no tenga ya pedidos
            If lsTablas(iAux1).RecordCount > 0 Then
                MsgBox("El Archivo Pedidos ya tiene Datos.")
                Exit Sub
            End If


            vSQL1 = "SELECT * FROM " & lsTablas(iCPPro).Tabla_Parseada & " where situacion='0' or situacion='3' "

            Application.DoEvents()

            Total.Text = lsTablas(iAux2).SeleccionarSQLaDataSet(vSQL1).Tables(0).Rows.Count


            PGB.Minimum = 0 : PGB.Maximum = 100 : vContador = 0

            vNumeroRegistros = SDbl(Total.Text)

            If vNumeroRegistros > 0 Then

                vSQLLectura = lsTablas(iCPPro).SeleccionarSQLaDataReader(vSQL1)


                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False

                            vContador = vContador + 1
                            If vContador <= vNumeroRegistros Then PGB.Value = Int(vContador * 100 / vNumeroRegistros)
                            Actual.Text = vContador
                            Application.DoEvents()

                            If lsTablas(iAux1).Ejecuta_SQL_Conexion("Insert into " & lsTablas(iAux1).Tabla_Parseada & " (Serie," &
                                                                                                                     "Numero," &
                                                                                                                     "Año," &
                                                                                                                     "Fecha," &
                                                                                                                     "Situacion," &
                                                                                                                     "FechaSituacion," &
                                                                                                                     "Proveedor," &
                                                                                                                     "TramitadoPor," &
                                                                                                                     "MedioEnvio," &
                                                                                                                     "FormaPago," &
                                                                                                                     "AgenciaTransporte," &
                                                                                                                     "Urgente," &
                                                                                                                     "FechaEntrega," &
                                                                                                                     "LugarEntrega," &
                                                                                                                     "DirEntrega," &
                                                                                                                     "PobEntrega," &
                                                                                                                     "CPEntrega," &
                                                                                                                     "ProvEntrega," &
                                                                                                                     "TipoPortes," &
                                                                                                                     "Fecha1Recep," &
                                                                                                                     "FechaUltRecep," &
                                                                                                                     "AtencionDe," &
                                                                                                                     "Observaciones," &
                                                                                                                     "ObservaSituacion," &
                                                                                                                     "Centro," &
                                                                                                                     "Total)" &
                                                                                                             " Values('" & vSQLLectura("Serie") & "'," &
                                                                                                                          "'" & vSQLLectura("Numero") & "'," &
                                                                                                                           "'" & vSQLLectura("Año") & "'," &
                                                                                                                           "'" & vSQLLectura("Fecha") & "'," &
                                                                                                                           "'" & vSQLLectura("Situacion") & "'," &
                                                                                                                           "'" & vSQLLectura("FechaSituacion") & "'," &
                                                                                                                           "'" & vSQLLectura("Proveedor") & "'," &
                                                                                                                           "'" & vSQLLectura("TramitadoPor") & "'," &
                                                                                                                           "'" & vSQLLectura("MedioEnvio") & "'," &
                                                                                                                           "'" & vSQLLectura("FormaPago") & "'," &
                                                                                                                           "'" & vSQLLectura("AgenciaTransporte") & "'," &
                                                                                                                           "'" & vSQLLectura("Urgente") & "'," &
                                                                                                                           "'" & vSQLLectura("FechaEntrega") & "'," &
                                                                                                                           "'" & vSQLLectura("LugarEntrega") & "'," &
                                                                                                                           "'" & vSQLLectura("DirEntrega") & "'," &
                                                                                                                           "'" & vSQLLectura("PobEntrega") & "'," &
                                                                                                                           "'" & vSQLLectura("CPEntrega") & "'," &
                                                                                                                           "'" & vSQLLectura("ProvEntrega") & "'," &
                                                                                                                           "'" & vSQLLectura("TipoPortes") & "'," &
                                                                                                                           "'" & vSQLLectura("Fecha1Recep") & "'," &
                                                                                                                           "'" & vSQLLectura("FechaUltRecep") & "'," &
                                                                                                                           "'" & vSQLLectura("AtencionDe") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Observaciones"), "'", "''") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("ObservaSituacion"), "'", "''") & "'," &
                                                                                                                           "'" & vSQLLectura("Centro") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Total"), ",", ".") & "')") = False Then
                                MsgBox("Error al Insertarr Cabecera Pedidos." & vbCrLf & lsTablas(iAux1).ErrorDesc, MsgBoxStyle.Critical)
                            End If

                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing

                    End If



                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try


                fnCierraTablaAux(lsTablas(iAux1))
                '====================================================================================================


                Mensaje.Texto = "Pasando Detalle Pedidos"
                Application.DoEvents()


                fnAbreTablaAux(iAux1, iDPPro, Me.Name, vAñoDestino)

                vSQL1 = "SELECT * FROM " & lsTablas(iDPPro).Tabla_Parseada & " where situacion='0' or situacion='3' "


                Application.DoEvents()

                Total.Text = lsTablas(iAux2).SeleccionarSQLaDataSet(vSQL1).Tables(0).Rows.Count

                PGB.Minimum = 0 : PGB.Maximum = 100 : vContador = 0
                vNumeroRegistros = SDbl(Total.Text)


                vSQLLectura = lsTablas(iDPPro).SeleccionarSQLaDataReader(vSQL1)


                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False

                            vContador = vContador + 1
                            If vContador <= vNumeroRegistros Then PGB.Value = Int(vContador * 100 / vNumeroRegistros)
                            Actual.Text = vContador
                            Application.DoEvents()

                            If lsTablas(iAux1).Ejecuta_SQL_Conexion("Insert into " & lsTablas(iAux1).Tabla_Parseada & " (Serie, " &
                                                                                                                         "Numero, " &
                                                                                                                         "Año, " &
                                                                                                                         "Linea," &
                                                                                                                         "Situacion," &
                                                                                                                         "Referencia," &
                                                                                                                         "Descripcion," &
                                                                                                                         "Unidades," &
                                                                                                                         "Precio," &
                                                                                                                         "Dto1," &
                                                                                                                         "Dto2," &
                                                                                                                         "Dto3," &
                                                                                                                         "Dto4," &
                                                                                                                         "NetoUnitario," &
                                                                                                                         "TotalLinea," &
                                                                                                                         "FechaEntrega, " &
                                                                                                                         "UniRecep," &
                                                                                                                         "Fecha1Recep," &
                                                                                                                         "FechaUltRecep," &
                                                                                                                         "Proveedor," &
                                                                                                                         "RefProveedor," &
                                                                                                                         "Vendedor," &
                                                                                                                         "Oferta)" &
                                                                                                             " Values('" & vSQLLectura("Serie") & "'," &
                                                                                                                          "'" & vSQLLectura("Numero") & "'," &
                                                                                                                           "'" & vSQLLectura("Año") & "'," &
                                                                                                                           "'" & vSQLLectura("Linea") & "'," &
                                                                                                                           "'" & vSQLLectura("Situacion") & "'," &
                                                                                                                           "'" & vSQLLectura("Referencia") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Descripcion"), "'", "''") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Unidades"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Precio"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Dto1"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Dto2"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Dto3"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("Dto4"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("NetoUnitario"), ",", ".") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("TotalLinea"), ",", ".") & "'," &
                                                                                                                           "'" & vSQLLectura("FechaEntrega") & "'," &
                                                                                                                           "'" & Replace(vSQLLectura("UniRecep"), ",", ".") & "'," &
                                                                                                                           "'" & vSQLLectura("Fecha1Recep") & "'," &
                                                                                                                           "'" & vSQLLectura("FechaUltRecep") & "'," &
                                                                                                                           "'" & vSQLLectura("Proveedor") & "'," &
                                                                                                                           "'" & vSQLLectura("RefProveedor") & "'," &
                                                                                                                           "'" & vSQLLectura("Vendedor") & "'," &
                                                                                                                           "'" & vSQLLectura("Oferta") & "')") = False Then
                                MsgBox("Error al Insertarr Detalle Pedidos." & vbCrLf & lsTablas(iAux1).ErrorDesc, MsgBoxStyle.Critical)
                            End If

                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing

                    End If

                    ' Borro los pasados
                    If lsTablas(iCPPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iCPPro).Tabla_Parseada & " WHERE Situacion='0' or situacion='3'") = True Then
                        sbGrabarAccionUsuario(Name, "Eliminando Cabecera Pedidos ( CIERRE )", vCodOper, "[Situacion=0 o Situacion=3]")
                    Else
                        MsgBox("Error al eliminar las Cabeceras del Pedido." & vbCrLf & lsTablas(iCPPro).ErrorDesc, MsgBoxStyle.Critical)
                        sbERRORES(lsTablas(iCPPro), Name, "[Cierre..: Situacion=0 o Situacion=3]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If

                    If lsTablas(iDPPro).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDPPro).Tabla_Parseada & "WHERE Situacion='0' or situacion='3'") = True Then
                        sbGrabarAccionUsuario(Name, "Eliminando Detalle Pedidos ( CIERRE )", vCodOper, "[Situacion=0 o Situacion=3]")
                    Else
                        MsgBox("Error al eliminar las líneas del pedido." & vbCrLf & lsTablas(iDPPro).ErrorDesc, MsgBoxStyle.Critical)
                        sbERRORES(lsTablas(iDPPro), Name, "[Cierre..: Situacion=0 o Situacion=3]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

            End If

            fnCierraTablaAux(lsTablas(iAux1))
            '====================================================================================================


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub

    Sub Pasa_Albaranes()
        Try

            sbPasaAlbaranes(PGB, Mensaje, Total, Actual, List1, vAñoDestino)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Pasa_Numeradores()

        Try
            '====================================================================================================
            'COPIAR TABLA
            '====================================================================================================

            vNombreTablaOrigen = lsTablas(iNDocE).Tabla
            vNombreTablaDestino = Replace(lsTablas(iNDocE).Tabla, vAnoCurso, vAñoDestino)

            Dim vSql As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql.ExisteTabla(vNombreTablaDestino) = True Then
                If MsgBox("Ya existe el Archivo con Datos [" & vNombreTablaDestino & "]." & vbCrLf & "¿Desea sobreescribir los datos existentes?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then
                    Exit Sub
                End If
            Else
                If lsTablas(iNDocE).Ejecuta_SQL_Conexion(fnCrearTabla("NUMERADOR_DOCUMENTOS_EJERCICIO", "[" & vNombreTablaDestino & "]")) = False Then
                    sbERRORES(lsTablas(iNDocE), Name, "vNombreTablaDestino=[" & vNombreTablaDestino & "] - " & lsTablas(iNDocE).ErrorMsg, False)
                    MsgBox("Error al crear la tabla [" & vNombreTablaDestino & "]" & vbCrLf & vbCrLf & lsTablas(iNDocE).ErrorMsg, MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If

            If vSql.CopiarTabla(vNombreTablaOrigen, vNombreTablaDestino, True, True) = False Then
                MsgBox(vSql.ErrorMsg, MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sbBusca_Duplicados()
        Dim VsqlLectura As String = ""

        Try

            List2.Items.Clear()
            List3.Items.Clear()

            ' Busco los Duplicados de referencias
            fnAbreTablaAux(iAux1, iArt, Me.Name)


            VsqlLectura = "Select count(id) As id,referencia FROM " & lsTablas(iAux1).Tabla_Parseada & " group by referencia having count (id) > 1 order by referencia"


            lsTablas(iAux1).Lector_Cargar(VsqlLectura)

            Try

                Do Until lsTablas(iAux1).Lector.Read = False
                    List2.Items.Add(lsTablas(iAux1).Lector("Referencia"))
                Loop

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()


            fnAbreTablaAux(iAux1, Icab, Me.Name)

            ' Busco los documentos sin numero
            lsTablas(iAux1).Lector_Cargar("Cliente, Nombre, (TipoDoc + '-' + serie + '/' + numero) as NDocumento, Fecha, Pedido, Liquido", lsTablas(iAux1).Tabla, "numero<'0'", "Fecha DESC,Serie,Numero DESC")

            Try

                Do Until lsTablas(iAux1).Lector.Read = False
                    List3.Items.Add(lsTablas(iAux1).Lector("NDocumento"))
                Loop

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try






    End Sub

    Sub Borra_Datos()
        Try
            ' Borro el stock lotes que no tenga lotes
            If lsTablas(iStLot).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iStLot).Tabla_Parseada & " WHERE  Lote =''") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Iresu).Tabla & " eliminado.", vCodOper, "[Cierre Almacen..Stock Lotes]")
            End If

            ' Borro el Resumen de Facturación que no tenga numero
            If lsTablas(Iresu).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Iresu).Tabla_Parseada & " WHERE  left(Numero,1) ='_'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Iresu).Tabla & " eliminado.", vCodOper, "[Cierre Almacen..Resumen Facturación]")
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbActualizarAñoUsuarios()
        Dim vSQL As String = ""

        Mensaje.Texto = "Actualizando año en curso"
        Application.DoEvents()

        '---- actualizar el año de cada usuario ----------------------------------------------------------
        Try

            vSQL = "update " & lsTablas(iAcc).Tabla_Parseada & " set Año_Curso='" & vAñoDestino & "'"
            If lsTablas(iAcc).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iAcc), Name, "[vSQL=" & vSQL & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
        End Try
        '------------------------------------------------------------------------------------------------

        '---- actualizar el año de la empresa en curso --------------------------------------------------
        Try

            vSQL = "update " & lsTablas(iOrg).Tabla_Parseada & " set EjercicioActual='" & vAñoDestino & "' where codigo='" & vCodEmpre & "'"
            If lsTablas(iOrg).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iOrg), Name, "[vSQL=" & vSQL & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
        End Try
        '------------------------------------------------------------------------------------------------

    End Sub

    Private Sub sbIniciarNumeradores()
        'COMPROBAR SI SE INICIALIZAN NUMERADORES
        Dim vNPPro As String = "000000" 'pedido proveedor
        Dim vNPCli As String = "000000" 'pedido cliente
        Dim vNA As String = "000000" 'albaran abono
        Dim vNB As String = "000000" 'albaran credito
        Dim vNC As String = "000000" 'albaran contado
        Dim vNS As String = "000000" 'albaran deposito
        Dim vND As String = "000000" 'factura rectificativa
        Dim vNF As String = "000000" 'factura
        Dim vNT As String = "000000" 'ticket
        Dim vNR As String = "000000" 'ticket abono
        Dim vNFG As String = "000000" 'factura girada
        Dim vNDG As String = "000000" 'factura rectificativa girada
        Dim vSQL As String = ""

        Mensaje.Texto = "Inicializando numeradores..."
        Application.DoEvents()



        Try

            lsTablas(iNDocE).MoveFrist()
            Do Until lsTablas(iNDocE).Status = 9 'Or lsTablas(iNDocE).EOF
                vNPPro = fnRight(vAñoDestino, 2) & "0000" 'pedido proveedor
                vNPCli = fnRight(vAñoDestino, 2) & "0000" 'pedido cliente
                vNA = fnRight(vAñoDestino, 2) & "0000" 'albaran abono
                vNB = fnRight(vAñoDestino, 2) & "0000" 'albaran credito
                vNC = fnRight(vAñoDestino, 2) & "0000" 'albaran contado
                vNS = fnRight(vAñoDestino, 2) & "0000" 'albaran deposito
                vND = fnRight(vAñoDestino, 2) & "0000" 'factura rectificativa
                vNF = fnRight(vAñoDestino, 2) & "0000" 'factura
                vNT = fnRight(vAñoDestino, 2) & "0000" 'ticket
                vNR = fnRight(vAñoDestino, 2) & "0000" 'ticket abono
                vNFG = fnRight(vAñoDestino, 2) & "0000" 'factura girada
                vNDG = fnRight(vAñoDestino, 2) & "0000" 'factura rectificativa girada

                '---- PEDIDOS PROVEEDORES ------------------------
                If lsTablas(iNDocE).Fila("NumPProIni") = False Then
                    vNPPro = lsTablas(iNDocE).Fila("UltNumPPro")
                End If
                '-------------------------------------------------

                '---- PEDIDOS PEDIDOS CLIENTES ------------------------
                If lsTablas(iNDocE).Fila("NumPCliIni") = False Then
                    vNPCli = lsTablas(iNDocE).Fila("UltNumPCli")
                End If
                '-------------------------------------------------

                '---- ALBARANES ABONO  ------------------------
                If lsTablas(iNDocE).Fila("NumAIni") = False Then
                    vNA = lsTablas(iNDocE).Fila("UltNumA")
                End If
                '-------------------------------------------------

                '---- ALBARANES CREDITO  ------------------------
                If lsTablas(iNDocE).Fila("NumBIni") = False Then
                    vNB = lsTablas(iNDocE).Fila("UltNumB")
                End If
                '-------------------------------------------------

                '---- ALBARANES CONTADO ------------------------
                If lsTablas(iNDocE).Fila("NumCIni") = False Then
                    vNC = lsTablas(iNDocE).Fila("UltNumC")
                End If
                '-------------------------------------------------

                '---- ALBARANES DEPOSITO ------------------------
                If lsTablas(iNDocE).Fila("NumSIni") = False Then
                    vNS = lsTablas(iNDocE).Fila("UltNumS")
                End If
                '-------------------------------------------------

                '---- FACTURAS RECTIFICATIVAS ------------------------
                If lsTablas(iNDocE).Fila("NumDIni") = False Then
                    vND = lsTablas(iNDocE).Fila("UltNumD")
                End If
                '-------------------------------------------------

                '---- FACTURAS -----------------------------------
                If lsTablas(iNDocE).Fila("NumFIni") = False Then
                    vNF = lsTablas(iNDocE).Fila("UltNumF")
                End If
                '-------------------------------------------------

                '---- TICKETS ------------------------
                If lsTablas(iNDocE).Fila("NumTIni") = False Then
                    vNT = lsTablas(iNDocE).Fila("UltNumT")
                End If
                '-------------------------------------------------

                '---- TICKETS ABONO ------------------------
                If lsTablas(iNDocE).Fila("NumRIni") = False Then
                    vNR = lsTablas(iNDocE).Fila("UltNumR")
                End If
                '-------------------------------------------------

                '---- FACTURAS GIRADAS ------------------------
                If lsTablas(iNDocE).Fila("NumFGirIni") = False Then
                    vNFG = lsTablas(iNDocE).Fila("UltNumFGir")
                End If
                '-------------------------------------------------

                '---- FACTURAS RECTIFICATIVAS GIRADAS ------------------------
                If lsTablas(iNDocE).Fila("NumDGirIni") = False Then
                    vNDG = lsTablas(iNDocE).Fila("UltNumDGir")
                End If
                '-------------------------------------------------

                vNombreTablaDestino = Replace(lsTablas(iNDocE).Tabla, vAnoCurso, vAñoDestino)

                vSQL = "update [" & vNombreTablaDestino & "] set UltNumPPro='" & vNPPro & "'," &
                                                                          "UltNumPCli='" & vNPCli & "'," &
                                                                          "UltNumA='" & vNA & "'," &
                                                                          "UltNumB='" & vNB & "'," &
                                                                          "UltNumC='" & vNC & "'," &
                                                                          "UltNumS='" & vNS & "'," &
                                                                          "UltNumD='" & vND & "'," &
                                                                          "UltNumF='" & vNF & "'," &
                                                                          "UltNumT='" & vNT & "'," &
                                                                          "UltNumR='" & vNR & "'," &
                                                                          "UltNumFGir='" & vNFG & "'," &
                                                                          "UltNumDGir='" & vNDG & "'" &
                                                                " where serie='" & lsTablas(iNDocE).Fila("serie") & "'"
                If lsTablas(0).Ejecuta_SQL_Conexion(vSQL) = False Then
                    sbERRORES(lsTablas(0), Name, "[vSQL=" & vSQL & "]")
                End If

                lsTablas(iNDocE).MoveNext()
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vSQL=" & vSQL & "]")
        End Try

    End Sub

#End Region

End Class