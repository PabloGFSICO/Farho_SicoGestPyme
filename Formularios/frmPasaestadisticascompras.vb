Public Class frmPasaestadisticascompras
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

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
        Dim vFiltroMovimientos As String = ""
        Dim vFiltroReferencia As String = ""

        Try

            VMes = vValorMes.Items(Mespase.SelectedIndex)

            ' Compruebo que el Mes no esta pasado

            VregVen = lsTablas(IcomprasProv).LeerRegistro_GetRow(lsTablas(IcomprasProv).Tabla_Parseada, "Mes ='" & VMes & "'")

            If IsNothing(VregVen) = False Then
                MsgBox("Este mes ya está pasado a Estadísticas." & vbCrLf & "Para volver a acumularlo debe primero vaciarlo.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If


            Cursor = Cursors.WaitCursor
            Application.DoEvents()


            ' Leo la cabecera

            fnAbreTablaAux(iAux1, iDRec, Me.Name)

            vFiltro = " SUBSTRING(STR(FechaRecep),7,2)='" & VMes & "'"

            vFiltroMovimientos = " And anopedido <> '30' and anopedido <> '40'"

            vFiltroReferencia = " And referencia <> '.' and referencia <> 'NR' and referencia <> 'NRSC' "

            vSQL = "Select * FROM " & lsTablas(iAux1).Tabla_Parseada & " Where " & vFiltro & vFiltroMovimientos & vFiltroReferencia & " ORDER BY FechaRecep"

            Mensaje.Texto = "Acumulando Estadistica del Mes de " & Mespase.Text

            Application.DoEvents()

            Total.Text = lsTablas(iAux1).SeleccionarSQLaDataSet(vSQL).Tables(0).Rows.Count

            PGB.Minimum = 0 : PGB.Maximum = 100 : vContador = 0
            vNumeroRegistros = Total.Value


            lsTablas(iAux1).Lector_Cargar(vSQL)

            Try
                Do Until lsTablas(iAux1).Lector.Read = False

                    vContador = vContador + 1
                    If vContador <= vNumeroRegistros Then PGB.Value = Int(vContador * 100 / vNumeroRegistros)
                    Application.DoEvents()
                    Actual.Value = vContador
                    Application.DoEvents()

                    sBgraba_Estadistica()

                Loop

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default
        Application.DoEvents()


    End Sub

    Sub sBgraba_Estadistica()
        Dim vFamilia As String = "NR"



        Try

            vFamilia = "NR"

            ' Leo los Articulos

            VregArticulo = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla_Parseada, "Referencia='" & lsTablas(iAux1).Lector("referencia") & "'")

            If IsNothing(VregArticulo) = False Then
                If VregArticulo("Familia") <> "" Then vFamilia = VregArticulo("Familia")
            End If

            ' Compruebo que sea Devolución
            If lsTablas(iAux1).Lector("Anopedido") = "20" Then
                If lsTablas(iAux1).Lector("Precio") <> 0 Then
                    vunidad = lsTablas(iAux1).Lector("Unidades") * -1
                    vRegalo = 0
                    vVenta = lsTablas(iAux1).Lector("ImporteLinea") * -1
                Else
                    vunidad = 0
                    vRegalo = lsTablas(iAux1).Lector("ImporteLinea") * -1
                    vVenta = 0
                End If
                vResta = -1
            Else
                If lsTablas(iAux1).Lector("Precio") <> 0 Then
                    vunidad = lsTablas(iAux1).Lector("Unidades")
                    vRegalo = 0
                    vVenta = lsTablas(iAux1).Lector("ImporteLinea")
                Else
                    vunidad = 0
                    vRegalo = lsTablas(iAux1).Lector("ImporteLinea")
                    vVenta = 0
                End If
                vResta = 1
            End If


            ' Leo el Fichero Venta Articulos y proveedor
            vFUnidad = 0 : vFRegalo = 0 : vFCosto = 0

            VregCliArti = lsTablas(IcomArtProv).LeerRegistro_GetRow(lsTablas(IcomArtProv).Tabla_Parseada, "Codigo='" & lsTablas(iAux1).Lector("Proveedor") & "' and  Referencia='" & lsTablas(iAux1).Lector("referencia") & "' And Familia='" & vFamilia & "' and Mes='" & VMes & "'")

            If IsNothing(VregCliArti) = True Then
                vExis = False
                vFUnidad = vunidad
                vFRegalo = vRegalo
                vFCosto = vVenta
            Else
                vExis = True
                vFUnidad = VregCliArti("Unidades_Cto") + vunidad
                vFRegalo = VregCliArti("Unidades_Reg") + vRegalo
                vFCosto = VregCliArti("Costo") + vVenta
            End If


            vFUnidad = fnCalculoDecimales(vFUnidad, vDecimales.Unidades)
            vFRegalo = fnCalculoDecimales(vFRegalo, vDecimales.Unidades)
            vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)


            If vExis = False Then
                If lsTablas(IcomArtProv).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IcomArtProv).Tabla_Parseada & " (Codigo, " &
                                                                                                                "Referencia," &
                                                                                                                 "Familia," &
                                                                                                                 "Mes," &
                                                                                                                 "Unidades_Reg," &
                                                                                                                 "Unidades_Cto," &
                                                                                                                 "Costo)" &
                                                                                                         " Values('" & lsTablas(iAux1).Lector("Proveedor") & "'," &
                                                                                                                 "'" & lsTablas(iAux1).Lector("Referencia") & "'," &
                                                                                                                 "'" & vFamilia & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "')") = False Then
                    MsgBox("Error al Insertarr Archivo Venta Proveedor y Articulo." & vbCrLf & lsTablas(IcomArtProv).ErrorDesc, MsgBoxStyle.Critical)
                End If
            Else
                If lsTablas(IcomArtProv).Ejecuta_SQL_Conexion("Update " & lsTablas(IcomArtProv).Tabla_Parseada &
                                                                                                             "Set Unidades_Reg = " & Replace(fnCalculoDecimales(vFRegalo, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Unidades_Cto= " & Replace(fnCalculoDecimales(vFUnidad, vDecimales.Unidades), ",", ".") & "," &
                                                                                                                  "Costo= " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") &
                                                                                                                  " Where Codigo='" & lsTablas(iAux1).Lector("Proveedor") & "' and Referencia='" & lsTablas(iAux1).Lector("referencia") & "' and Familia='" & vFamilia & "' and Mes='" & VMes & "'") = False Then
                    MsgBox("Error al actualizar Archivo Venta Proveedor y Articulo." & vbCrLf & lsTablas(IcomArtProv).ErrorDesc, MsgBoxStyle.Critical)
                End If
            End If




            ' Compra Proveedores

            vFCosto = 0

            VregVenCli = lsTablas(IcomprasProv).LeerRegistro_GetRow(lsTablas(IcomprasProv).Tabla_Parseada, "Codigo='" & lsTablas(iAux1).Lector("Proveedor") & "' and Mes='" & VMes & "'")

            If IsNothing(VregVenCli) = True Then
                vExis = False
                vFCosto = vVenta
            Else
                vExis = True
                vFCosto = VregVenCli("Costo") + vVenta
            End If

            vFCosto = fnCalculoDecimales(vFCosto, vDecimales.Costo)


            If vExis = False Then
                If lsTablas(IcomprasProv).Ejecuta_SQL_Conexion("Insert into " & lsTablas(IcomprasProv).Tabla_Parseada & " (Codigo, " &
                                                                                                                 "Mes," &
                                                                                                                 "Costo)" &
                                                                                                         " Values('" & lsTablas(iAux1).Lector("Proveedor") & "'," &
                                                                                                                 "'" & VMes & "'," &
                                                                                                                 "'" & Replace(fnCalculoDecimales(vFCosto, vDecimales.Costo), ",", ".") & "')") = False Then
                    MsgBox("Error al Insertarr Archivo Compra Proveedor." & vbCrLf & lsTablas(IcomprasProv).ErrorDesc, MsgBoxStyle.Critical)
                End If
            Else
                If lsTablas(IcomprasProv).Ejecuta_SQL_Conexion("Update " & lsTablas(IcomprasProv).Tabla_Parseada &
                                                                                                             "Set Costo = " & Replace(fnCalculoDecimales(vFCosto, vDecimales.Unidades), ",", ".") &
                                                                                                                  " Where Codigo='" & lsTablas(iAux1).Lector("Proveedor") & "' and Mes='" & VMes & "'") = False Then
                    MsgBox("Error al actualizar Archivo Compra Proveedor." & vbCrLf & lsTablas(IcomprasProv).ErrorDesc, MsgBoxStyle.Critical)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

#End Region




End Class