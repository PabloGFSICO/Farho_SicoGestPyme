Public Class frmVaciaestadisticas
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
                    Mensaje.Texto = ""
                    MsgBox("Proceso finalizado.", MsgBoxStyle.Information)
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


            Mensaje.Texto = "Vaciando Estadística del Mes de " & Mespase.Text

            Cursor = Cursors.WaitCursor
            Application.DoEvents()

            If lsTablas(IvtaArtiCli).Ejecuta_SQL_Conexion("Delete " & lsTablas(IvtaArtiCli).Tabla_Parseada & " WHERE Mes='" & VMes & "'") = False Then
                MsgBox("Error al vaciar Ventas Clientes-Articulos." & vbCrLf & lsTablas(IvtaArtiCli).ErrorDesc, MsgBoxStyle.Critical)
            End If

            If lsTablas(IvtaArticulos).Ejecuta_SQL_Conexion("Delete " & lsTablas(IvtaArticulos).Tabla_Parseada & " WHERE Mes='" & VMes & "'") = False Then
                MsgBox("Error al vaciar Ventas Articulos." & vbCrLf & lsTablas(IvtaArticulos).ErrorDesc, MsgBoxStyle.Critical)
            End If

            If lsTablas(IvtaArtiVen).Ejecuta_SQL_Conexion("Delete " & lsTablas(IvtaArtiVen).Tabla_Parseada & " WHERE Mes='" & VMes & "'") = False Then
                MsgBox("Error al vaciar Ventas Vendedores-Articulos." & vbCrLf & lsTablas(IvtaArtiVen).ErrorDesc, MsgBoxStyle.Critical)
            End If

            If lsTablas(IvtaVendedor).Ejecuta_SQL_Conexion("Delete " & lsTablas(IvtaVendedor).Tabla_Parseada & " WHERE Mes='" & VMes & "'") = False Then
                MsgBox("Error al vaciar Ventas Vendedores." & vbCrLf & lsTablas(IvtaVendedor).ErrorDesc, MsgBoxStyle.Critical)
            End If

            If lsTablas(IvtaClientes).Ejecuta_SQL_Conexion("Delete " & lsTablas(IvtaClientes).Tabla_Parseada & " WHERE Mes='" & VMes & "'") = False Then
                MsgBox("Error al vaciar Ventas Clientes." & vbCrLf & lsTablas(IvtaClientes).ErrorDesc, MsgBoxStyle.Critical)
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default
        Application.DoEvents()


    End Sub

#End Region




End Class