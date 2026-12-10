Public Class frmInfventascliaticulos
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Cli As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim VMes As String
    Dim vBene As Double = 0
    Public Vregistro As DataRow
    '=====================================================
    Dim vValorMes As New ComboBox
    Dim vTituloAlmacen As String
    Dim vSumaUniVta As Double = 0
    Dim vSumaUniReg As Double = 0
    Dim vSumaCosto As Double = 0
    Dim vSumaVentas As Double = 0

    Dim vMesvta As Integer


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



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                aAlf(0).Text = ""
                Desvendedor.Text = "( ***** = Todos los Clientes )"
                Desfamilia.Text = "( ********** = Todas las Familias )"
            Case 1

        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'cliente
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"

                If aAlf(vIndice).Text <> "*****" Then
                    aAlf(vIndice).Text = aAlf(0).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    Desvendedor.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If

            Case 1 'Familias
                'If aAlf(vIndice).FocoSiguiente <> aOpt(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = StrDup(aAlf(vIndice).MaxLength, "*")

                If aAlf(vIndice).Text <> StrDup(aAlf(vIndice).MaxLength, "*") Then
                    Desfamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                Else
                    Desfamilia.Text = "( " & StrDup(aAlf(vIndice).MaxLength, "*") & " - Todas las Familias )"
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cliente
                    If Not peF2Cli.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Cli.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iCli).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iCli

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(vIndice + 1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'Familia
                    vIdxTablaBusca = iFam

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aOpt(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

            sbMirarPermisosEspeciales() 'lopd

            sbInicializacionListado(LP)
            LP.MuestraCero = True

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            Mespase.Items.Add("Todos los Meses") : vValorMes.Items.Add("00")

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


            Desvendedor.Text = "( *****  - Todos los Clientes )"
            Desfamilia.Text = "( " & StrDup(aAlf(1).MaxLength, "*") & " - Todas las Familias )"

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
        Mespase.Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(9, 3) = True Then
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

            LP.MaximoNumeroColumnas = 9
            LP.Columnas(0) = 9


            '---- Cargo los textos ----------------------------

            LP.Col(0, 0).Cabecera = "Familia"
            LP.Col(0, 0).Caracteres = 10

            LP.Col(1, 0).Cabecera = "Referencia"
            LP.Col(1, 0).Caracteres = 20

            LP.Col(2, 0).Cabecera = "Descripción Articulo"
            LP.Col(2, 0).Caracteres = 50

            LP.Col(3, 0).Cabecera = "Uni.Vta"
            LP.Col(3, 0).Caracteres = 10
            LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

            LP.Col(4, 0).Cabecera = "Uni.S/C"
            LP.Col(4, 0).Caracteres = 10
            LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).Decimales = 2

            LP.Col(5, 0).Cabecera = "Costo"
            LP.Col(5, 0).Caracteres = 10
            LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).Decimales = 2

            LP.Col(6, 0).Cabecera = "Venta"
            LP.Col(6, 0).Caracteres = 10
            LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).Decimales = 2

            LP.Col(7, 0).Cabecera = "Beneficio"
            LP.Col(7, 0).Caracteres = 10
            LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(7, 0).Decimales = 2

            LP.Col(8, 0).Cabecera = "%Ben."
            LP.Col(8, 0).Caracteres = 6
            LP.Col(8, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(8, 0).Decimales = 2


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Mes......: " & Mespase.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente..: " & aAlf(0).Text & "-" & Desvendedor.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia..: " & aAlf(1).Text & "-" & Desfamilia.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME MENSUAL VENTAS DE ARTICULOS Y CLIENTE"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub
    Private Sub sbCabecera_Unidades()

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


            '---- Cargo los textos ----------------------------

            If Mespase.Text <> "Todos los Meses" Then
                LP.MaximoNumeroColumnas = 4
                LP.Columnas(0) = 4

                LP.Col(0, 0).Cabecera = "Familia"
                LP.Col(0, 0).Caracteres = 10

                LP.Col(1, 0).Cabecera = "Referencia"
                LP.Col(1, 0).Caracteres = 20

                LP.Col(2, 0).Cabecera = "Descripción Articulo"
                LP.Col(2, 0).Caracteres = 60

                LP.Col(3, 0).Cabecera = "Unidades"
                LP.Col(3, 0).Caracteres = 10
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

            Else

                LP.MaximoNumeroColumnas = 16
                LP.Columnas(0) = 16

                LP.Col(0, 0).Cabecera = "Familia"
                LP.Col(0, 0).Caracteres = 10

                LP.Col(1, 0).Cabecera = "Referencia"
                LP.Col(1, 0).Caracteres = 20

                LP.Col(2, 0).Cabecera = "Descripción"
                LP.Col(2, 0).Caracteres = 35

                If vConfig.SistemaFiscalInternacional = True Then
                    LP.Col(3, 0).Cabecera = "Abril"
                    LP.Col(4, 0).Cabecera = "Mayo"
                    LP.Col(5, 0).Cabecera = "Junio"
                    LP.Col(6, 0).Cabecera = "Julio"
                    LP.Col(7, 0).Cabecera = "Agosto"
                    LP.Col(8, 0).Cabecera = "Septiembre"
                    LP.Col(9, 0).Cabecera = "Octubre"
                    LP.Col(10, 0).Cabecera = "Noviembre"
                    LP.Col(11, 0).Cabecera = "Diciembre"
                    LP.Col(12, 0).Cabecera = "Enero"
                    LP.Col(13, 0).Cabecera = "Febrero"
                    LP.Col(14, 0).Cabecera = "Marzo"
                Else
                    LP.Col(3, 0).Cabecera = "Enero"
                    LP.Col(4, 0).Cabecera = "Febrero"
                    LP.Col(5, 0).Cabecera = "Marzo"
                    LP.Col(6, 0).Cabecera = "Abril"
                    LP.Col(7, 0).Cabecera = "Mayo"
                    LP.Col(8, 0).Cabecera = "Junio"
                    LP.Col(9, 0).Cabecera = "Julio"
                    LP.Col(10, 0).Cabecera = "Agosto"
                    LP.Col(11, 0).Cabecera = "Septiembre"
                    LP.Col(12, 0).Cabecera = "Octubre"
                    LP.Col(13, 0).Cabecera = "Noviembre"
                    LP.Col(14, 0).Cabecera = "Diciembre"
                End If

                LP.Col(3, 0).Caracteres = 10
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

                LP.Col(4, 0).Caracteres = 10
                LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).Decimales = 2

                LP.Col(5, 0).Caracteres = 10
                LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).Decimales = 2

                LP.Col(6, 0).Caracteres = 10
                LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).Decimales = 2

                LP.Col(7, 0).Caracteres = 10
                LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(7, 0).Decimales = 2

                LP.Col(8, 0).Caracteres = 10
                LP.Col(8, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(8, 0).Decimales = 2

                LP.Col(9, 0).Caracteres = 10
                LP.Col(9, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(9, 0).Decimales = 2

                LP.Col(10, 0).Caracteres = 10
                LP.Col(10, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(10, 0).Decimales = 2

                LP.Col(11, 0).Caracteres = 10
                LP.Col(11, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(11, 0).Decimales = 2

                LP.Col(12, 0).Caracteres = 10
                LP.Col(12, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(12, 0).Decimales = 2

                LP.Col(13, 0).Caracteres = 10
                LP.Col(13, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(13, 0).Decimales = 2

                LP.Col(14, 0).Caracteres = 10
                LP.Col(14, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(14, 0).Decimales = 2

                LP.Col(15, 0).Cabecera = "Total Año"
                LP.Col(15, 0).Caracteres = 14
                LP.Col(15, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(15, 0).Decimales = 2


            End If
            '--------------------------------------------------

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Mes......: " & Mespase.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente..: " & aAlf(0).Text & "-" & Desvendedor.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia..: " & aAlf(1).Text & "-" & Desfamilia.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME MENSUAL VENTAS DE ARTICULOS Y CLIENTE { UNIDADES }"



            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCabecera_Ventas()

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


            '---- Cargo los textos ----------------------------

            If Mespase.Text <> "Todos los Meses" Then
                LP.MaximoNumeroColumnas = 4
                LP.Columnas(0) = 4

                LP.Col(0, 0).Cabecera = "Familia"
                LP.Col(0, 0).Caracteres = 10

                LP.Col(1, 0).Cabecera = "Referencia"
                LP.Col(1, 0).Caracteres = 20

                LP.Col(2, 0).Cabecera = "Descripción Articulo"
                LP.Col(2, 0).Caracteres = 60

                LP.Col(3, 0).Cabecera = "Ventas"
                LP.Col(3, 0).Caracteres = 10
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

            Else

                LP.MaximoNumeroColumnas = 16
                LP.Columnas(0) = 16

                LP.Col(0, 0).Cabecera = "Familia"
                LP.Col(0, 0).Caracteres = 10

                LP.Col(1, 0).Cabecera = "Referencia"
                LP.Col(1, 0).Caracteres = 20

                LP.Col(2, 0).Cabecera = "Descripción"
                LP.Col(2, 0).Caracteres = 35

                If vConfig.SistemaFiscalInternacional = True Then
                    LP.Col(3, 0).Cabecera = "Abril"
                    LP.Col(4, 0).Cabecera = "Mayo"
                    LP.Col(5, 0).Cabecera = "Junio"
                    LP.Col(6, 0).Cabecera = "Julio"
                    LP.Col(7, 0).Cabecera = "Agosto"
                    LP.Col(8, 0).Cabecera = "Septiembre"
                    LP.Col(9, 0).Cabecera = "Octubre"
                    LP.Col(10, 0).Cabecera = "Noviembre"
                    LP.Col(11, 0).Cabecera = "Diciembre"
                    LP.Col(12, 0).Cabecera = "Enero"
                    LP.Col(13, 0).Cabecera = "Febrero"
                    LP.Col(14, 0).Cabecera = "Marzo"
                Else
                    LP.Col(3, 0).Cabecera = "Enero"
                    LP.Col(4, 0).Cabecera = "Febrero"
                    LP.Col(5, 0).Cabecera = "Marzo"
                    LP.Col(6, 0).Cabecera = "Abril"
                    LP.Col(7, 0).Cabecera = "Mayo"
                    LP.Col(8, 0).Cabecera = "Junio"
                    LP.Col(9, 0).Cabecera = "Julio"
                    LP.Col(10, 0).Cabecera = "Agosto"
                    LP.Col(11, 0).Cabecera = "Septiembre"
                    LP.Col(12, 0).Cabecera = "Octubre"
                    LP.Col(13, 0).Cabecera = "Noviembre"
                    LP.Col(14, 0).Cabecera = "Diciembre"
                End If

                LP.Col(3, 0).Caracteres = 10
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

                LP.Col(4, 0).Caracteres = 10
                LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).Decimales = 2

                LP.Col(5, 0).Caracteres = 10
                LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).Decimales = 2

                LP.Col(6, 0).Caracteres = 10
                LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).Decimales = 2

                LP.Col(7, 0).Caracteres = 10
                LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(7, 0).Decimales = 2

                LP.Col(8, 0).Caracteres = 10
                LP.Col(8, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(8, 0).Decimales = 2

                LP.Col(9, 0).Caracteres = 10
                LP.Col(9, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(9, 0).Decimales = 2

                LP.Col(10, 0).Caracteres = 10
                LP.Col(10, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(10, 0).Decimales = 2

                LP.Col(11, 0).Caracteres = 10
                LP.Col(11, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(11, 0).Decimales = 2

                LP.Col(12, 0).Caracteres = 10
                LP.Col(12, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(12, 0).Decimales = 2

                LP.Col(13, 0).Caracteres = 10
                LP.Col(13, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(13, 0).Decimales = 2

                LP.Col(14, 0).Caracteres = 10
                LP.Col(14, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(14, 0).Decimales = 2

                LP.Col(15, 0).Cabecera = "Total Año"
                LP.Col(15, 0).Caracteres = 14
                LP.Col(15, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(15, 0).Decimales = 2


            End If
            '--------------------------------------------------

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Mes......: " & Mespase.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente..: " & aAlf(0).Text & "-" & Desvendedor.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia..: " & aAlf(1).Text & "-" & Desfamilia.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME MENSUAL VENTAS DE ARTICULOS Y CLIENTE { VENTAS }"



            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Familia")
            LP.Col(1, 0).Detalle = lsTablas(iAux1).Lector("referencia")
            If lsTablas(iAux1).Lector("referencia") <> "NR" And lsTablas(iAux1).Lector("referencia") <> "NRCS" Then
                Vregistro = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla_Parseada, "referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                If IsNothing(Vregistro) = False Then
                    LP.Col(2, 0).Detalle = Vregistro("Descripcion")
                Else
                    LP.Col(2, 0).Detalle = "Referencia no Existe"
                End If
            Else
                LP.Col(2, 0).Detalle = "Articulo no Referenciado"
            End If

            LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta")
            LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotUniReg")
            LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotCosto")
            LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotVenta")
            LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotVenta") - lsTablas(iAux1).Lector("TotCosto")

            If lsTablas(iAux1).Lector("TotVenta") = 0 Then vBene = 0 Else vBene = ((lsTablas(iAux1).Lector("TotVenta") * 100) - (lsTablas(iAux1).Lector("TotCosto") * 100)) / lsTablas(iAux1).Lector("TotVenta")
            LP.Col(8, 0).Detalle = vBene

            vSumaUniVta = vSumaUniVta + lsTablas(iAux1).Lector("TotUniVta")
            vSumaUniReg = vSumaUniReg + lsTablas(iAux1).Lector("TotUniReg")
            vSumaCosto = vSumaCosto + lsTablas(iAux1).Lector("TotCosto")
            vSumaVentas = vSumaVentas + lsTablas(iAux1).Lector("TotVenta")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle_Unidades()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera_Unidades()


            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Familia")
            LP.Col(1, 0).Detalle = lsTablas(iAux1).Lector("referencia")
            If lsTablas(iAux1).Lector("referencia") <> "NR" And lsTablas(iAux1).Lector("referencia") <> "NRCS" Then
                Vregistro = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla_Parseada, "referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                If IsNothing(Vregistro) = False Then
                    LP.Col(2, 0).Detalle = Vregistro("Descripcion")
                Else
                    LP.Col(2, 0).Detalle = "Referencia no Existe"
                End If
            Else
                LP.Col(2, 0).Detalle = "Articulo no Referenciado"
            End If

            If Mespase.Text <> "Todos los Meses" Then
                LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta") + lsTablas(iAux1).Lector("TotUniReg")
                vSumaUniVta = vSumaUniVta + lsTablas(iAux1).Lector("TotUniVta") + lsTablas(iAux1).Lector("TotUniReg")

            Else
                If vConfig.SistemaFiscalInternacional = True Then
                    LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta04") + lsTablas(iAux1).Lector("TotUniReg04")
                    LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta05") + lsTablas(iAux1).Lector("TotUniReg05")
                    LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta06") + lsTablas(iAux1).Lector("TotUniReg06")
                    LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta07") + lsTablas(iAux1).Lector("TotUniReg07")
                    LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta08") + lsTablas(iAux1).Lector("TotUniReg08")
                    LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta09") + lsTablas(iAux1).Lector("TotUniReg09")
                    LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta10") + lsTablas(iAux1).Lector("TotUniReg10")
                    LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta11") + lsTablas(iAux1).Lector("TotUniReg11")
                    LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta12") + lsTablas(iAux1).Lector("TotUniReg12")
                    LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta01") + lsTablas(iAux1).Lector("TotUniReg01")
                    LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta02") + lsTablas(iAux1).Lector("TotUniReg02")
                    LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta03") + lsTablas(iAux1).Lector("TotUniReg03")
                Else
                    LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta01") + lsTablas(iAux1).Lector("TotUniReg01")
                    LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta02") + lsTablas(iAux1).Lector("TotUniReg02")
                    LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta03") + lsTablas(iAux1).Lector("TotUniReg03")
                    LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta04") + lsTablas(iAux1).Lector("TotUniReg04")
                    LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta05") + lsTablas(iAux1).Lector("TotUniReg05")
                    LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta06") + lsTablas(iAux1).Lector("TotUniReg06")
                    LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta07") + lsTablas(iAux1).Lector("TotUniReg07")
                    LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta08") + lsTablas(iAux1).Lector("TotUniReg08")
                    LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta09") + lsTablas(iAux1).Lector("TotUniReg09")
                    LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta10") + lsTablas(iAux1).Lector("TotUniReg10")
                    LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta11") + lsTablas(iAux1).Lector("TotUniReg11")
                    LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotUniVta12") + lsTablas(iAux1).Lector("TotUniReg12")
                End If

                vMesvta = 2 : vSumaVentas = 0

                For m As Short = 1 To 12
                    vMesvta = vMesvta + 1
                    vSumaVentas = vSumaVentas + SDbl(LP.Col(vMesvta, 0).Detalle)
                Next

                LP.Col(15, 0).Detalle = vSumaVentas
            End If

            LP.ImprimeDetalle(0)


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle_Ventas()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera_Ventas()

            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Familia")
            LP.Col(1, 0).Detalle = lsTablas(iAux1).Lector("referencia")
            If lsTablas(iAux1).Lector("referencia") <> "NR" And lsTablas(iAux1).Lector("referencia") <> "NRCS" Then
                Vregistro = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla_Parseada, "referencia='" & lsTablas(iAux1).Lector("referencia") & "'")
                If IsNothing(Vregistro) = False Then
                    LP.Col(2, 0).Detalle = Vregistro("Descripcion")
                Else
                    LP.Col(2, 0).Detalle = "Referencia no Existe"
                End If
            Else
                LP.Col(2, 0).Detalle = "Articulo no Referenciado"
            End If

            If Mespase.Text <> "Todos los Meses" Then
                LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotVentas")
                vSumaUniVta = vSumaUniVta + lsTablas(iAux1).Lector("TotVentas")

            Else
                If vConfig.SistemaFiscalInternacional = True Then
                    LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotVentas04")
                    LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotVentas05")
                    LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotVentas06")
                    LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotVentas07")
                    LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotVentas08")
                    LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotVentas09")
                    LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotVentas10")
                    LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotVentas11")
                    LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotVentas12")
                    LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotVentas01")
                    LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotVentas02")
                    LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotVentas03")
                Else
                    LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotVentas01")
                    LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotVentas02")
                    LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotVentas03")
                    LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotVentas04")
                    LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotVentas05")
                    LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotVentas06")
                    LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotVentas07")
                    LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotVentas08")
                    LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotVentas09")
                    LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotVentas10")
                    LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotVentas11")
                    LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotVentas12")
                End If

                vMesvta = 2 : vSumaVentas = 0

                For m As Short = 1 To 12
                    vMesvta = vMesvta + 1
                    vSumaVentas = vSumaVentas + SDbl(LP.Col(vMesvta, 0).Detalle)
                Next

                LP.Col(15, 0).Detalle = vSumaVentas
            End If


            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vFiltroVendedor As String = ""
        Dim vFiltroFamilia As String = ""
        Dim vFiltroMes As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroSuma As String = ""
        Dim vFiltro As String = ""
        Dim vFiltroTodosMEses As String = ""
        Dim vFiltroCliente As String = ""
        Dim VfiltroCampos As String = "referencia,Familia,"
        Dim vFiltroGrupBy As String = "referencia,Familia"

        Try
            vCancela_Impresion = False
            LP.CancelaListado = False

            LP.Apaisado = False

            If aOpt(1).Checked = True Or aOpt(2).Checked = True And Mespase.Text = "Todos los Meses" Then
                LP.Apaisado = True
            End If

            '================================================================================
            ' Valores para que grabe el fichero log
            '================================================================================
            'Dim vEvento As New System.Diagnostics.StackTrace()
            'LP.GrabarLog = True
            'LP.ModuloLog = Name
            'LP.ProcedimientoLog = vEvento.GetFrame(1).GetMethod.Name '"sbLectura"
            'LP.AccionLog = "Consulta recepciones"
            'LP.UsuarioLog = vCodOper
            'LP.PathLog = vDirectorio & "\log"

            sbIniciarValoresLogLOPD(LP, Name, "Informe estadistica Clientes Artículos", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            vSumaCosto = 0 : vSumaVentas = 0 : vSumaUniVta = 0 : vSumaUniReg = 0




            '=====================================================================================
            'CREAR EL FILTRO
            '=====================================================================================

            ' Mes
            If Mespase.Text <> "Todos los Meses" Then
                VMes = vValorMes.Items(Mespase.SelectedIndex)
                vFiltroMes = "Mes='" & VMes & "'"
            End If

            ' Cliente
            If aAlf(0).Text <> "*****" Then
                vFiltroVendedor = " Codigo='" & aAlf(0).Text & "'"
                vFiltroCliente = " and Codigo=a.codigo"
                VfiltroCampos = "codigo,referencia,Familia,"
                vFiltroGrupBy = "codigo,referencia,Familia"
            End If

            ' Familia
            If aAlf(1).Text <> "**********" Then
                vFiltroFamilia = " Familia='" & aAlf(1).Text & "'"
            End If

            '---- Almacenes -------------------            
            vTituloAlmacen = ""
            For i As Integer = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = "(almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If

                    If vTituloAlmacen = "" Then
                        vTituloAlmacen = lstAlmacenes.Items(i).ToString.Substring(0, 2)
                    Else
                        vTituloAlmacen = vTituloAlmacen & "-" & lstAlmacenes.Items(i).ToString.Substring(0, 2)
                    End If
                End If
            Next

            vFiltroAlmacen = vFiltroAlmacen & ")"

            '=====================================================================================

            If Mespase.Text <> "Todos los Meses" Then
                vFiltro = vFiltroMes
            End If

            If vFiltroVendedor <> "" Then
                If vFiltro <> "" Then
                    vFiltro = vFiltro & " and "
                End If
                vFiltro = vFiltro & vFiltroVendedor
            End If

            If vFiltroFamilia <> "" Then
                If vFiltro <> "" Then
                    vFiltro = vFiltro & " and "
                End If
                vFiltro = vFiltro & vFiltroFamilia
            End If


            If vFiltro <> "" Then
                vFiltro = vFiltro & " and "
            End If

            vFiltro = vFiltro & vFiltroAlmacen

            fnAbreTablaAux(iAux1, IvtaArtiCli, Me.Name)

            If aOpt(0).Checked = True Then
                If Mespase.Text <> "Todos los Meses" Then

                    vFiltroSuma = "Referencia,familia,mes, isnull(sum(Unidades_Vta),0) as TotUnivta,isnull(sum(Unidades_Reg),0) as TotUniReg,isnull(sum(costo),0) as TotCosto, isnull(sum(venta),0) as TotVenta"

                    vSQL = "SELECT " & vFiltroSuma & " FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltro & " Group by referencia,familia,mes ORDER BY referencia,Mes "

                Else

                    vFiltroSuma = "Referencia,familia,isnull(sum(Unidades_Vta),0) as TotUnivta,isnull(sum(Unidades_Reg),0) as TotUniReg,isnull(sum(costo),0) as TotCosto, isnull(sum(venta),0) as TotVenta"

                    vSQL = "SELECT " & vFiltroSuma & " FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltro & " Group by referencia,familia ORDER BY referencia "

                End If


                Try
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            sbDetalle()
                            If vCancela_Impresion = True Then Exit Do
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

            Else
                vFiltroTodosMEses = ""
                If Mespase.Text <> "Todos los Meses" Then

                    If aOpt(1).Checked = True Then

                        vFiltroSuma = "Referencia,familia,mes, isnull(sum(Unidades_Vta),0) as TotUnivta,isnull(sum(Unidades_Reg),0) as TotUniReg"

                        vSQL = "Select " & vFiltroSuma & " FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltro & " Group by referencia,familia,mes ORDER BY Codigo,referencia,Mes "

                    End If

                    If aOpt(2).Checked = True Then

                        vFiltroSuma = "Codigo,Referencia,familia,mes, isnull(sum(Venta),0) as TotVentas"

                        vSQL = "Select " & vFiltroSuma & " FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltro & " Group by referencia,familia,mes ORDER BY Codigo,referencia,Mes "

                    End If
                Else
                    If aOpt(1).Checked = True Then
                        vFiltroTodosMEses = ""
                        For I As Integer = 1 To 12
                            If vFiltroTodosMEses = "" Then
                                vFiltroTodosMEses = "(Select isnull(sum(Unidades_Vta),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' " & vFiltroCliente & " AND " & vFiltroAlmacen & " and referencia=a.referencia) as TotUniVta" & I.ToString.PadLeft(2, "0")
                            Else
                                vFiltroTodosMEses = vFiltroTodosMEses + ",(select isnull(sum(Unidades_Vta),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' " & vFiltroCliente & " AND " & vFiltroAlmacen & " and referencia=a.referencia) as TotUniVta" & I.ToString.PadLeft(2, "0")
                            End If
                            vFiltroTodosMEses = vFiltroTodosMEses + ",(select isnull(sum(Unidades_Reg),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' " & vFiltroCliente & " AND " & vFiltroAlmacen & " and Referencia=a.referencia) as TotUniReg" & I.ToString.PadLeft(2, "0")
                        Next

                        'vSQL = "SELECT referencia,Familia," & vFiltroTodosMEses & " FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE " & vFiltro & " Group by referencia,Familia ORDER BY referencia "
                        vSQL = "SELECT " & VfiltroCampos & vFiltroTodosMEses & " FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE " & vFiltro & " Group by " & vFiltroGrupBy & " ORDER BY referencia "

                    End If

                    If aOpt(2).Checked = True Then
                        vFiltroTodosMEses = ""
                        For I As Integer = 1 To 12
                            If vFiltroTodosMEses = "" Then
                                vFiltroTodosMEses = "(Select isnull(sum(Venta),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' and " & vFiltroAlmacen & " and referencia=a.referencia) as Totventas" & I.ToString.PadLeft(2, "0")
                            Else
                                vFiltroTodosMEses = vFiltroTodosMEses + ",(select isnull(sum(venta),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' and " & vFiltroAlmacen & " and referencia=a.referencia) as Totventas" & I.ToString.PadLeft(2, "0")
                            End If
                        Next

                        'vSQL = "SELECT referencia,Familia," & vFiltroTodosMEses & " FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE " & vFiltro & " Group by referencia,Familia ORDER BY referencia "
                        vSQL = "SELECT " & VfiltroCampos & vFiltroTodosMEses & " FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE " & vFiltro & " Group by " & vFiltroGrupBy & " ORDER BY referencia "

                    End If
                End If


                Try
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            If aOpt(1).Checked = True Then sbDetalle_Unidades()
                            If aOpt(2).Checked = True Then sbDetalle_Ventas()
                            If vCancela_Impresion = True Then Exit Do
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try
            End If

            lsTablas(iAux1).Lector_Cerrar()
            '=====================================================================================================

            If LP.HojasTotales > 0 Then
                If aOpt(0).Checked = True Then
                    LP.Totales.ColumnasTotal = "03|04|05|06|07|08"
                    If vSumaVentas = 0 Then vBene = 0 Else vBene = ((vSumaVentas * 100) - (vSumaCosto * 100)) / vSumaVentas
                    LP.Totales.Detalle = Format(vSumaUniVta) + "|" + Format(vSumaUniReg) + "|" + Format(vSumaCosto) + "|" + Format(vSumaVentas) + "|" + Format(vSumaVentas - vSumaCosto) + "|" + Format(vBene)
                    LP.Totales.ColumnaTexto = 2
                    LP.Totales.TotTexto = "Total Ventas.:"
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                End If
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 43, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 9, 6)

    End Sub

#End Region




End Class