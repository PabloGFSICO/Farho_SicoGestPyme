Public Class frmCompruebaAlmacen
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL As String = ""
    Dim vTotEnt, vTotsal As Double
    Dim vCantiStock As Double
    Dim vPrimerStock As Double
    Dim vTituloAlmacen As String
    Dim vStockInicial As Boolean
    Dim vTablaIntermedia As String = "[0001ABC19216807]"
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
                Case 0 'Impresora
                    LP.Pantalla = False

                Case 1 'Pantalla                
                    LP.Pantalla = True

                Case 2 'Fin
                    Me.Close()
                    Exit Sub
            End Select

            sbLectura()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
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

            sbInicializacionListado(LP)
            LP.MuestraCero = False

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

    End Sub

#End Region



#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 17) = True Then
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



    '========================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================
            If fnAbreTablaAux(iAuxStk, IArAl, Me.Name) = False Then Exit Function
            '================================================================            

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbCabecera()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 3
            LP.Columnas(0) = 3

            '---- Cargo los textos ----------------------------

            LP.Col(0, 0).Cabecera = "REFERENCIA"
            LP.Col(0, 0).Caracteres = 20


            LP.Col(1, 0).Cabecera = "STOCK" & "-" & vAnoCurso
            LP.Col(1, 0).Caracteres = 15
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(1, 0).Decimales = vDecimales.Unidades

            LP.Col(2, 0).Cabecera = "STOCK" & "-" & vAnoCurso + 1
            LP.Col(2, 0).Caracteres = 15
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(2, 0).Decimales = vDecimales.Unidades


            LP.Titulo = "COMPROBACIÓN ALMACEN"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()
        Dim vStockActual As Double = 0

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()


            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Referencia")
            LP.Col(1, 0).Detalle = lsTablas(iAux1).Lector("Actual")
            LP.Col(2, 0).Detalle = lsTablas(iAux1).Lector("Inicial")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()

        Cursor = Cursors.WaitCursor

        Application.DoEvents()

        Dim vSQLStock As String = ""

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If


            '=====================================================================================================
            'LEER DATOS
            '=====================================================================================================
            fnAbreTablaAux(iAux1, IArAl, Me.Name, vAnoCurso + 1)
            Dim vSql1 As New SicoBBDD.BBDD.SQLPropiedades(vConfig.CadenaConexion)

            If vSql1.ExisteTabla(lsTablas(iAux1).Tabla_Parseada) = False Then
                Exit Sub
            End If


            Dim vSQLStockActual As String = fnSQLStockActual("", "", "", True, "")

            vSQL = "Select aral.REFERENCIA, sum(aral.stockinicial) as Inicial, " & vSQLStockActual & " as Actual FROM " & lsTablas(iArt).Tabla_Parseada & " a, " & lsTablas(iAux1).Tabla_Parseada & " aral where a.referencia=aral.referencia group by aral.referencia,a.referencia,a.actualizaalmacen having sum(aral.stockinicial)<>" & vSQLStockActual & " ORDER BY Referencia"

            lsTablas(iAux1).Lector_Cargar(vSQL)

            Try

                Do Until lsTablas(iAux1).Lector.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
            '=====================================================================================================

            lsTablas(iAux1).Lector_Cerrar()

            If LP.HojasTotales = 0 Then
                MsgBox("No hay diferencias entre el cierre y la apertura del Año.", MsgBoxStyle.Information)

            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub




#End Region



End Class