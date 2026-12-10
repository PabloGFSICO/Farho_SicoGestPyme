Public Class frmInnegativos
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim vTituloAlmacen As String
    Dim vStockActual As Double = 0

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
            LP.MuestraCero = True

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            '---- Cargar almacenes ---------------------------------------------
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        lstAlmacenes.Items.Add(lsTablas(iAlm).Fila("codigo") & " - " & lsTablas(iAlm).Fila("Nombre"), True)
                    End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            '-------------------------------------------------------------------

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
                If fnDialogoSeleccionaImpresora(10, 11) = True Then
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
            LP.Col(0, 0).Cabecera = "Referencia"
            LP.Col(1, 0).Cabecera = "Descripción"
            LP.Col(2, 0).Cabecera = "Cantidad"


            LP.Col(0, 0).Cabecera = "Referencia"
            LP.Col(0, 0).Caracteres = 20
            LP.Col(0, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(0, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda


            LP.Col(1, 0).Cabecera = "Descripción"
            LP.Col(1, 0).Caracteres = 50
            LP.Col(1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Texto
            LP.Col(1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Izquierda

            LP.Col(2, 0).Cabecera = "Cantidad"
            LP.Col(2, 0).Caracteres = 10
            LP.Col(2, 0).Decimales = vDecimales.Unidades
            LP.Col(2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Titulo = "INFORME ARTICULOS EN NEGATIVO"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("referencia")
            LP.Col(1, 0).Detalle = lsTablas(iAux1).Lector("descripcion")
            LP.Col(2, 0).Detalle = vStockActual

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroDestino As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroOrigen As String = "" 'filtro para crear la SQL de Traspasos Almacen
        Dim vFiltroDeposito As String = "" 'filtro para almacen deposito


        '============================================================================
        'COMPROBAR PARAMETROS OBLIGATORIOS
        '============================================================================
        '---- comprobar si hay almacén seleccionado ------------------------
        If lstAlmacenes.CheckedIndices.Count = 0 Then
            MsgBox("Seleccionar almacén.", MsgBoxStyle.Exclamation)
            lstAlmacenes.Focus()
            Exit Sub
        End If
        '-------------------------------------------------------------------
        '============================================================================



        Try

            '===================================================================================
            'CREAR EL FILTRO
            '===================================================================================
            '---- Almacenes -------------------            
            vTituloAlmacen = ""
            For i As Short = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = " AND (almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDestino = " AND (Destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroOrigen = " AND (Origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDeposito = " AND (AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDestino = vFiltroDestino & " OR destino='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroOrigen = vFiltroOrigen & " OR origen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                        vFiltroDeposito = vFiltroDeposito & " OR AlmacenDeposito='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If

                    If vTituloAlmacen = "" Then
                        vTituloAlmacen = lstAlmacenes.Items(i).ToString.Substring(5)
                    Else
                        vTituloAlmacen = vTituloAlmacen & ", " & lstAlmacenes.Items(i).ToString.Substring(5)
                    End If
                End If
            Next
            vFiltroAlmacen = vFiltroAlmacen & ")"
            vFiltroDestino = vFiltroDestino & ")"
            vFiltroOrigen = vFiltroOrigen & ")"
            vFiltroDeposito = vFiltroDeposito & ")"
            '----------------------------------
            '===================================================================================



            Dim vSQLStock As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, True, vFiltroDeposito) & " as StockActual"
            Dim vSQL As String = "SELECT a.referencia, a.descripcion, " & vSQLStock & " FROM " & lsTablas(iArt).Tabla_Parseada & " A WHERE a.ActualizaAlmacen='S' and escandallo='false' and referencia<>'NR' and referencia<>'NRSC' and referencia<>'.' order by referencia"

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
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            Try
                lsTablas(iAux1).Lector_Cargar(vSQL)

                Do Until lsTablas(iAux1).Lector.Read = False
                    vStockActual = fnCalculoDecimales(lsTablas(iAux1).Lector("StockActual"), vDecimales.Unidades)
                    If vStockActual < 0 Then sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
            '=====================================================================================================

            lsTablas(iAux1).Lector_Cerrar()

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

#End Region




End Class