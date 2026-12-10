Public Class frmPasaestadisticas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos
    Private vIndice As Short
    Public VregArticulo As DataRow
    Public VregCli As DataRow
    Public VregVenCli As DataRow
    Public VregVen As DataRow
    Public VregArti As DataRow
    Public VregVenArti As DataRow
    Public VregCliArti As DataRow

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vValorMes As New ComboBox
    Dim vFUnidad As Double, vFRegalo As Double, vFCosto As Double, vFventa As Double
    Dim vPmedio As Double, vunidad As Double, vRegalo As Double, vVenta As Double, vCosto As Double, vResta As Integer, Vdto As Double
    Dim VMes As String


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
                    PGB.Value = 0 : Total.Text = "" : Actual.Text = "" : Mensaje.Texto = ""
                    Mespase.Focus()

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

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            If vConfig.SistemaFiscalInternacional = True Then
                Mespase.Items.Add("Abril") : vValorMes.Items.Add("04")
                Mespase.Items.Add("Mayo") : vValorMes.Items.Add("05")
                Mespase.Items.Add("Junio") : vValorMes.Items.Add("06")
                Mespase.Items.Add("Julio") : vValorMes.Items.Add("07")
                Mespase.Items.Add("Agosto") : vValorMes.Items.Add("08")
                Mespase.Items.Add("Septiembre") : vValorMes.Items.Add("09")
                Mespase.Items.Add("Octubre") : vValorMes.Items.Add("10")
                Mespase.Items.Add("Noviembre") : vValorMes.Items.Add("11")
                Mespase.Items.Add("Diciembre") : vValorMes.Items.Add("12")
                Mespase.Items.Add("Enero") : vValorMes.Items.Add("01")
                Mespase.Items.Add("Febrero") : vValorMes.Items.Add("02")
                Mespase.Items.Add("Marzo") : vValorMes.Items.Add("03")
            Else
                Mespase.Items.Add("Enero") : vValorMes.Items.Add("01")
                Mespase.Items.Add("Febrero") : vValorMes.Items.Add("02")
                Mespase.Items.Add("Marzo") : vValorMes.Items.Add("03")
                Mespase.Items.Add("Abril") : vValorMes.Items.Add("04")
                Mespase.Items.Add("Mayo") : vValorMes.Items.Add("05")
                Mespase.Items.Add("Junio") : vValorMes.Items.Add("06")
                Mespase.Items.Add("Julio") : vValorMes.Items.Add("07")
                Mespase.Items.Add("Agosto") : vValorMes.Items.Add("08")
                Mespase.Items.Add("Septiembre") : vValorMes.Items.Add("09")
                Mespase.Items.Add("Octubre") : vValorMes.Items.Add("10")
                Mespase.Items.Add("Noviembre") : vValorMes.Items.Add("11")
                Mespase.Items.Add("Diciembre") : vValorMes.Items.Add("12")
            End If

            Mespase.SelectedIndex = 0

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

    Private Sub sbLectura()
        Dim vFiltro As String = ""

        Try

            VMes = vValorMes.Items(Mespase.SelectedIndex)

            ' Compruebo que el Mes no esta pasado

            VregVen = lsTablas(IvtaVendedor).LeerRegistro_GetRow(lsTablas(IvtaVendedor).Tabla_Parseada, "Mes ='" & VMes & "'")

            If IsNothing(VregVen) = False Then
                MsgBox("Este mes ya está pasado a Estadísticas." & vbCrLf & "Para volver a acumularlo debe primero vaciarlo.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If


            Cursor = Cursors.WaitCursor
            Application.DoEvents()


            ' Leo la cabecera

            fnAbreTablaAuxLocal(lsTablasLocal(iAux1), Icab)
            fnAbreTablaAuxLocal(lsTablasLocal(iAux2), Idet)

            vFiltro = " SUBSTRING(STR(FechaFactura),7,2)='" & VMes & "' AND FACTURADO='S'"

            vSQL = "Select * FROM " & lsTablasLocal(iAux1).Tabla_Parseada & " Where " & vFiltro & " ORDER BY NFACTURA"

            Mensaje.Texto = "Acumulando estadística del Mes de '" & Mespase.Text & "'..."

            Application.DoEvents()

            Total.Text = lsTablasLocal(iAux1).SeleccionarSQLaDataSet(vSQL).Tables(0).Rows.Count

            PGB.Minimum = 0 : PGB.Maximum = 100 : vContador = 0
            vNumeroRegistros = Total.Value

            Try
                lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                    Do Until lsTablasLocal(iAux1).Lector.Read = False

                        vContador = vContador + 1
                        If vContador <= vNumeroRegistros Then PGB.Value = Int(vContador * 100 / vNumeroRegistros)
                        Application.DoEvents()
                        Actual.Value = vContador
                        Application.DoEvents()

                        sBgraba_Estadistica(lsTablasLocal(iAux1).Lector("Tipodoc"), lsTablasLocal(iAux1).Lector("Serie"), lsTablasLocal(iAux1).Lector("Numero"), lsTablasLocal(iAux1).Lector("VendedorCli"), lsTablasLocal(iAux1).Lector("TotalNeto"), lsTablasLocal(iAux1).Lector("ImporteDto"))
                    Loop
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablasLocal(iAux1).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

        Cursor = Cursors.Default
        Application.DoEvents()

        fnCierraTablaAux(lsTablasLocal(iAux1))
        fnCierraTablaAux(lsTablasLocal(iAux2))

    End Sub

    Sub sBgraba_Estadistica(ByVal VtipoDoc As String, ByVal vSerie As String, ByVal vNumero As String, ByVal vVendedor As String, ByVal vImpoFac As Double, ByVal Vimpodto As Double)
        Dim vFamilia As String = "NR"
        Dim vZona As String = "001"


        'If vVendedor = "" Then vVendedor = "01"

        ' Miro si tiene dto.p.pago
        If Vimpodto = 0 Then Vdto = 0 Else Vdto = Vimpodto / vImpoFac

        Try
            ' Leeer el Detalle
            vSQL = "Select * FROM " & lsTablasLocal(iAux2).Tabla_Parseada & " Where Tipodoc='" & VtipoDoc & "' and Serie='" & vSerie & "' and Numero='" & vNumero & "' and Referencia<>'.' and unidades<>'0' AND NReparacion='' Order by Linea"

            Try
                lsTablasLocal(iAux2).Lector_Cargar(vSQL)
                If IsNothing(lsTablasLocal(iAux2).Lector) = False Then
                    Do Until lsTablasLocal(iAux2).Lector.Read = False

                        vFamilia = "NR"
                        vPmedio = 0


                        ' Leo los Articulos
                        If lsTablasLocal(iAux2).Lector("referencia") <> "NR" And lsTablasLocal(iAux2).Lector("referencia") <> "NRSC" Then
                            VregArticulo = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla_Parseada, "Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "'")

                            If IsNothing(VregArticulo) = False Then
                                If VregArticulo("Familia") <> "" Then vFamilia = VregArticulo("Familia")
                                If VregArticulo("PMCosto") <> 0 Then vPmedio = VregArticulo("PMCosto") Else vPmedio = VregArticulo("UltimoCosto")
                            End If
                        End If

                        ' Compruebo que sea abono
                        If lsTablasLocal(iAux2).Lector("tipodoc") = "A" Or lsTablasLocal(iAux2).Lector("tipodoc") = "D" Or lsTablasLocal(iAux2).Lector("tipodoc") = "R" Then
                            If lsTablasLocal(iAux2).Lector("TotalLinea") <> 0 Then
                                vunidad = lsTablasLocal(iAux2).Lector("Unidades") * -1
                                vRegalo = 0
                                vVenta = lsTablasLocal(iAux2).Lector("TotalLinea") * -1
                            Else
                                vunidad = 0
                                vRegalo = lsTablasLocal(iAux2).Lector("Unidades") * -1
                                vVenta = 0
                            End If
                            vResta = -1
                        Else
                            If lsTablasLocal(iAux2).Lector("TotalLinea") <> 0 Then
                                vunidad = lsTablasLocal(iAux2).Lector("Unidades")
                                vRegalo = 0
                                vVenta = lsTablasLocal(iAux2).Lector("TotalLinea")
                            Else
                                vunidad = 0
                                vRegalo = lsTablasLocal(iAux2).Lector("Unidades")
                                vVenta = 0
                            End If
                            vResta = 1
                        End If

                        ' Calculo el Costo
                        If vPmedio = 0 Then vCosto = 0

                        If vPmedio <> 0 Then
                            vCosto = ((vPmedio) * lsTablasLocal(iAux2).Lector("Unidades") * 100) : vCosto = ((vCosto / 100) * vResta)
                        End If

                        vCosto = fnCalculoDecimales(vCosto, vDecimales.Costo)
                        vVenta = fnCalculoDecimales(vVenta, vDecimales.Venta)

                        ' Miro si tiene dt.p.pago y lo calculo por linea detalle
                        If Vdto <> 0 Then
                            If lsTablasLocal(iAux2).Lector("TotalLinea") <> 0 Then
                                vVenta = (vVenta - (vVenta * Vdto))
                            End If
                        End If

                        ' Leo el Fichero Venta Articulos
                        vFUnidad = 0 : vFRegalo = 0 : vFCosto = 0 : vFventa = 0

                        VregArti = lsTablas(IvtaArticulos).LeerRegistro_GetRow(lsTablas(IvtaArticulos).Tabla_Parseada, "Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "' and Familia='" & vFamilia & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'")

                        If IsNothing(VregArti) = True Then
                            vExis = False
                            vFUnidad = vunidad
                            vFRegalo = vRegalo
                            vFCosto = vCosto
                            vFventa = vVenta
                        Else
                            vExis = True
                            vFUnidad = VregArti("Unidades_Vta") + vunidad
                            vFRegalo = VregArti("Unidades_Reg") + vRegalo
                            vFCosto = VregArti("Costo") + vCosto
                            vFventa = VregArti("Venta") + vVenta
                        End If

                        vFUnidad = fnCalculoDecimales(vFUnidad, vDecimales.Unidades)
                        vFRegalo = fnCalculoDecimales(vFRegalo, vDecimales.Unidades)
                        vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)
                        vFventa = fnCalculoDecimales(vFventa, vDecimales.Venta)


                        If vExis = False Then
                            If lsTablas(IvtaArticulos).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IvtaArticulos).Tabla_Parseada & " (Referencia, " &
                                                                                                                "Familia," &
                                                                                                                 "Almacen," &
                                                                                                                 "Mes," &
                                                                                                                 "Unidades_Reg," &
                                                                                                                 "Unidades_Vta," &
                                                                                                                 "Costo," &
                                                                                                                 "Venta)" &
                                                                                                         " Values('" & lsTablasLocal(iAux2).Lector("referencia") & "'," &
                                                                                                                 "'" & vFamilia & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Almacen") & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") & "')") = False Then
                                MsgBox("Error al Insertar Archivo Venta Articulos." & vbCrLf & lsTablas(IvtaArticulos).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        Else
                            If lsTablas(IvtaArticulos).Ejecuta_SQL_Conexion("Update " & lsTablas(IvtaArticulos).Tabla_Parseada &
                                                                                                             "Set Unidades_Reg = " & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Unidades_Vta= " & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Costo= " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "," &
                                                                                                                  "Venta= " & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") &
                                                                                                                  " Where Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "' and Familia='" & vFamilia & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'") = False Then
                                MsgBox("Error al actualizar Archivo Venta Articulos." & vbCrLf & lsTablas(IvtaArticulos).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        End If


                        ' Leo el Fichero Venta Articulos y Clientes
                        vFUnidad = 0 : vFRegalo = 0 : vFCosto = 0 : vFventa = 0

                        VregCliArti = lsTablas(IvtaArtiCli).LeerRegistro_GetRow(lsTablas(IvtaArtiCli).Tabla_Parseada, "Codigo='" & lsTablasLocal(iAux2).Lector("Cliente") & "' and  Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "' and Familia='" & vFamilia & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'")

                        If IsNothing(VregCliArti) = True Then
                            vExis = False
                            vFUnidad = vunidad
                            vFRegalo = vRegalo
                            vFCosto = vCosto
                            vFventa = vVenta
                        Else
                            vExis = True
                            vFUnidad = VregCliArti("Unidades_Vta") + vunidad
                            vFRegalo = VregCliArti("Unidades_Reg") + vRegalo
                            vFCosto = VregCliArti("Costo") + vCosto
                            vFventa = VregCliArti("Venta") + vVenta
                        End If


                        vFUnidad = fnCalculoDecimales(vFUnidad, vDecimales.Unidades)
                        vFRegalo = fnCalculoDecimales(vFRegalo, vDecimales.Unidades)
                        vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)
                        vFventa = fnCalculoDecimales(vFventa, vDecimales.Venta)


                        If vExis = False Then
                            If lsTablas(IvtaArtiCli).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IvtaArtiCli).Tabla_Parseada & " (Codigo, " &
                                                                                                                "Referencia," &
                                                                                                                "Familia," &
                                                                                                                 "Almacen," &
                                                                                                                 "Mes," &
                                                                                                                 "Unidades_Reg," &
                                                                                                                 "Unidades_Vta," &
                                                                                                                 "Costo," &
                                                                                                                 "Venta)" &
                                                                                                         " Values('" & lsTablasLocal(iAux2).Lector("Cliente") & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Referencia") & "'," &
                                                                                                                 "'" & vFamilia & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Almacen") & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") & "')") = False Then
                                MsgBox("Error al Insertarr Archivo Venta Cliente y Articulo." & vbCrLf & lsTablas(IvtaArtiCli).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        Else
                            If lsTablas(IvtaArtiCli).Ejecuta_SQL_Conexion("Update " & lsTablas(IvtaArtiCli).Tabla_Parseada &
                                                                                                             "Set Unidades_Reg = " & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Unidades_Vta= " & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Costo= " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "," &
                                                                                                                  "Venta= " & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") &
                                                                                                                  " Where Codigo='" & lsTablasLocal(iAux2).Lector("Cliente") & "' and Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "' and Familia='" & vFamilia & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'") = False Then
                                MsgBox("Error al actualizar Archivo Venta Cliente y Articulo." & vbCrLf & lsTablas(IvtaArtiCli).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        End If



                        '=================================================================================================
                        ' Leo el Fichero Venta Articulos y Vendedores
                        '=================================================================================================
                        vFUnidad = 0 : vFRegalo = 0 : vFCosto = 0 : vFventa = 0

                        VregVenArti = lsTablas(IvtaArtiVen).LeerRegistro_GetRow(lsTablas(IvtaArtiVen).Tabla_Parseada, "Codigo='" & vVendedor & "' and  Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "' and Familia='" & vFamilia & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'")

                        If IsNothing(VregVenArti) = True Then
                            vExis = False
                            vFUnidad = vunidad
                            vFRegalo = vRegalo
                            vFCosto = vCosto
                            vFventa = vVenta
                        Else
                            vExis = True
                            vFUnidad = VregVenArti("Unidades_Vta") + vunidad
                            vFRegalo = VregVenArti("Unidades_Reg") + vRegalo
                            vFCosto = VregVenArti("Costo") + vCosto
                            vFventa = VregVenArti("Venta") + vVenta
                        End If

                        vFUnidad = fnCalculoDecimales(vFUnidad, vDecimales.Unidades)
                        vFRegalo = fnCalculoDecimales(vFRegalo, vDecimales.Unidades)
                        vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)
                        vFventa = fnCalculoDecimales(vFventa, vDecimales.Venta)


                        If vExis = False Then
                            If lsTablas(IvtaArtiVen).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IvtaArtiVen).Tabla_Parseada & " (Codigo, " &
                                                                                                                "Referencia," &
                                                                                                                "Familia," &
                                                                                                                 "Almacen," &
                                                                                                                 "Mes," &
                                                                                                                 "Unidades_Reg," &
                                                                                                                 "Unidades_Vta," &
                                                                                                                 "Costo," &
                                                                                                                 "Venta)" &
                                                                                                         " Values('" & vVendedor & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Referencia") & "'," &
                                                                                                                 "'" & vFamilia & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Almacen") & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") & "')") = False Then
                                MsgBox("Error al Insertarr Archivo Venta Vendedor y Articulo." & vbCrLf & lsTablas(IvtaArtiVen).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        Else
                            If lsTablas(IvtaArtiVen).Ejecuta_SQL_Conexion("Update " & lsTablas(IvtaArtiVen).Tabla_Parseada &
                                                                                                             "Set Unidades_Reg = " & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Unidades_Vta= " & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Costo= " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "," &
                                                                                                                  "Venta= " & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") &
                                                                                                                  " Where Codigo='" & vVendedor & "' and Referencia='" & lsTablasLocal(iAux2).Lector("referencia") & "' and Familia='" & vFamilia & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'") = False Then
                                MsgBox("Error al actualizar Archivo Venta Vendedor y Articulo." & vbCrLf & lsTablas(IvtaArtiVen).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        End If
                        '=================================================================================================



                        vZona = "001"

                        ' Leo los Clientes para sacar la zona
                        VregCli = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iCli).Tabla_Parseada, "Codigo='" & lsTablasLocal(iAux2).Lector("Cliente") & "'")

                        If IsNothing(VregCli) = False Then
                            If VregCli("Zona") <> "" Then vZona = VregCli("Zona")
                        End If



                        ' Venta Vendedorees

                        vFUnidad = 0 : vFRegalo = 0 : vFCosto = 0 : vFventa = 0

                        VregVen = lsTablas(IvtaVendedor).LeerRegistro_GetRow(lsTablas(IvtaVendedor).Tabla_Parseada, "Codigo='" & vVendedor & "' and Zona='" & vZona & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'")

                        If IsNothing(VregVen) = True Then
                            vExis = False
                            vFCosto = vCosto
                            vFventa = vVenta
                        Else
                            vExis = True
                            vFCosto = VregVen("Costo") + vCosto
                            vFventa = VregVen("Venta") + vVenta
                        End If

                        vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)
                        vFventa = fnCalculoDecimales(vFventa, vDecimales.Venta)


                        If vExis = False Then
                            If lsTablas(IvtaVendedor).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IvtaVendedor).Tabla_Parseada & " (Codigo, " &
                                                                                                                "Zona," &
                                                                                                                 "Almacen," &
                                                                                                                 "Mes," &
                                                                                                                 "Costo," &
                                                                                                                 "Venta)" &
                                                                                                         " Values('" & vVendedor & "'," &
                                                                                                                 "'" & vZona & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Almacen") & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") & "')") = False Then
                                MsgBox("Error al Insertarr Archivo Venta Vendedor." & vbCrLf & lsTablas(IvtaVendedor).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        Else
                            If lsTablas(IvtaVendedor).Ejecuta_SQL_Conexion("Update " & lsTablas(IvtaVendedor).Tabla_Parseada &
                                                                                                             "Set Costo = " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Venta= " & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") &
                                                                                                                  " Where Codigo='" & vVendedor & "' and Zona='" & vZona & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'") = False Then
                                MsgBox("Error al actualizar Archivo Venta Vendedor.." & vbCrLf & lsTablas(IvtaVendedor).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        End If



                        ' Venta Clientes

                        vFUnidad = 0 : vFRegalo = 0 : vFCosto = 0 : vFventa = 0

                        VregVenCli = lsTablas(IvtaClientes).LeerRegistro_GetRow(lsTablas(IvtaClientes).Tabla_Parseada, "Codigo='" & lsTablasLocal(iAux2).Lector("Cliente") & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'")

                        If IsNothing(VregVenCli) = True Then
                            vExis = False
                            vFCosto = vCosto
                            vFventa = vVenta
                        Else
                            vExis = True
                            vFCosto = VregVenCli("Costo") + vCosto
                            vFventa = VregVenCli("Venta") + vVenta
                        End If

                        vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)
                        vFventa = fnCalculoDecimales(vFventa, vDecimales.Venta)


                        If vExis = False Then
                            If lsTablas(IvtaClientes).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IvtaClientes).Tabla_Parseada & " (Codigo, " &
                                                                                                                 "Almacen," &
                                                                                                                 "Mes," &
                                                                                                                 "Costo," &
                                                                                                                 "Venta)" &
                                                                                                         " Values('" & lsTablasLocal(iAux2).Lector("Cliente") & "'," &
                                                                                                                 "'" & lsTablasLocal(iAux2).Lector("Almacen") & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") & "')") = False Then
                                MsgBox("Error al Insertarr Archivo Venta Cliente." & vbCrLf & lsTablas(IvtaClientes).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        Else
                            If lsTablas(IvtaClientes).Ejecuta_SQL_Conexion("Update " & lsTablas(IvtaClientes).Tabla_Parseada &
                                                                                                             "Set Costo = " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Venta= " & Replace(fnCalculoDecimales(vFventa, vDecimales.Venta), ",", ".") &
                                                                                                                  " Where Codigo='" & lsTablasLocal(iAux2).Lector("Cliente") & "' and Almacen='" & lsTablasLocal(iAux2).Lector("Almacen") & "' and Mes='" & VMes & "'") = False Then
                                MsgBox("Error al actualizar Archivo Venta Cliente." & vbCrLf & lsTablas(IvtaClientes).ErrorDesc, MsgBoxStyle.Critical)
                            End If
                        End If
                    Loop
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Grabando] [vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablasLocal(iAux2).Lector_Cerrar()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region




End Class