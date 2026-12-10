Public Class frmInfventasvendedores
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim VMes As String
    Dim vBene As Double = 0
    Public Vregistro As DataRow
    '=====================================================
    Dim vValorMes As New ComboBox
    Dim vTituloAlmacen As String
    Dim vSumaCosto As Double = 0
    Dim vSumaVentas As Double = 0
    Dim vVentas(12)
    Dim vCosto(12)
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
                aAlf(0).Text = "" : aAlf(1).Text = ""
                Desvendedor.Text = "( ** = Todos los Vendedores )"
            Case 1

                Deszona.Text = "( *** = Todas las Zonas )"
        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Vendedores
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "**"

                If aAlf(vIndice).Text <> "**" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    Desvendedor.Text = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iVen).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If


            Case 1 'Zonas
                If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "***"

                If aAlf(vIndice).Text <> "***" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    Deszona.Text = lsTablas(iZon).Leer_Registro_Libre(lsTablas(iZon).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iZon).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If


        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Vendedor
                    vIdxTablaBusca = iVen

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



                Case 1 'Zona
                    vIdxTablaBusca = iZon

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aChk(0).Focus()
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

            sbMirarPermisosEspeciales()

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


            Desvendedor.Text = "( **  - Todos los Vendedores )"
            Deszona.Text = "( ***  - Todas las Zonas )"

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

            If Mespase.Text <> "Todos los Meses" Then
                If aChk(0).Checked = True Then
                    LP.MaximoNumeroColumnas = 6
                    LP.Columnas(0) = 6
                Else
                    LP.MaximoNumeroColumnas = 4
                    LP.Columnas(0) = 4
                End If
            Else
                LP.MaximoNumeroColumnas = 16
                LP.Columnas(0) = 16
            End If


            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Cód."
            LP.Col(0, 0).Caracteres = 2

            LP.Col(1, 0).Cabecera = "Nombre"
            LP.Col(1, 0).Caracteres = 60

            LP.Col(2, 0).Cabecera = "Alm."
            LP.Col(2, 0).Caracteres = 2


            If Mespase.Text <> "Todos los Meses" Then
                If aChk(0).Checked = True Then
                    LP.Col(3, 0).Cabecera = "Costo"
                    LP.Col(3, 0).Caracteres = 10
                    LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

                    LP.Col(4, 0).Cabecera = "Venta"
                    LP.Col(4, 0).Caracteres = 10
                    LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).Decimales = 2

                    LP.Col(5, 0).Cabecera = "% Ben."
                    LP.Col(5, 0).Caracteres = 10
                    LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).Decimales = 2

                Else
                    LP.Col(3, 0).Cabecera = "Venta"
                    LP.Col(3, 0).Caracteres = 10
                    LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2
                End If
            Else
                LP.Col(0, 0).Cabecera = "Código"
                LP.Col(0, 0).Caracteres = 2

                LP.Col(1, 0).Cabecera = "Nombre"
                LP.Col(1, 0).Caracteres = 25

                LP.Col(2, 0).Cabecera = "Alm."
                LP.Col(2, 0).Caracteres = 2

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



                LP.Col(3, 0).Caracteres = 12
                LP.Col(3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(3, 0).Decimales = 2

                LP.Col(4, 0).Caracteres = 12
                LP.Col(4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(4, 0).Decimales = 2

                LP.Col(5, 0).Caracteres = 12
                LP.Col(5, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(5, 0).Decimales = 2

                LP.Col(6, 0).Caracteres = 12
                LP.Col(6, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(6, 0).Decimales = 2

                LP.Col(7, 0).Caracteres = 12
                LP.Col(7, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(7, 0).Decimales = 2

                LP.Col(8, 0).Caracteres = 12
                LP.Col(8, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(8, 0).Decimales = 2

                LP.Col(9, 0).Caracteres = 12
                LP.Col(9, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(9, 0).Decimales = 2

                LP.Col(10, 0).Caracteres = 12
                LP.Col(10, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(10, 0).Decimales = 2

                LP.Col(11, 0).Caracteres = 12
                LP.Col(11, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(11, 0).Decimales = 2

                LP.Col(12, 0).Caracteres = 12
                LP.Col(12, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(12, 0).Decimales = 2

                LP.Col(13, 0).Caracteres = 12
                LP.Col(13, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(13, 0).Decimales = 2

                LP.Col(14, 0).Caracteres = 12
                LP.Col(14, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(14, 0).Decimales = 2

                LP.Col(15, 0).Cabecera = "Total Año"
                LP.Col(15, 0).Caracteres = 14
                LP.Col(15, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero : LP.Col(15, 0).Decimales = 2
            End If
            '--------------------------------------------------

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Mes......: " & Mespase.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Vendedor.: " & aAlf(0).Text & "-" & Desvendedor.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Zona.....: " & aAlf(1).Text & "-" & Deszona.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME MENSUAL VENTAS DE VENDEDORES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Codigo")
            Vregistro = lsTablas(iVen).LeerRegistro_GetRow(lsTablas(iVen).Tabla_Parseada, "Codigo='" & lsTablas(iAux1).Lector("Codigo") & "'")
            If IsNothing(Vregistro) = False Then
                LP.Col(1, 0).Detalle = Vregistro("Nombre")
            Else
                LP.Col(1, 0).Detalle = "Vendedor no Existe"
            End If

            LP.Col(2, 0).Detalle = lsTablas(iAux1).Lector("almacen")

            If aChk(0).Checked = True Then
                LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotCosto")
                LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotVenta")
                If lsTablas(iAux1).Lector("TotVenta") = 0 Then vBene = 0 Else vBene = ((lsTablas(iAux1).Lector("TotVenta") * 100) - (lsTablas(iAux1).Lector("TotCosto") * 100)) / lsTablas(iAux1).Lector("TotVenta")
                LP.Col(5, 0).Detalle = vBene
            Else
                LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotVenta")
            End If

            vSumaCosto = vSumaCosto + lsTablas(iAux1).Lector("TotCosto")
            vSumaVentas = vSumaVentas + lsTablas(iAux1).Lector("TotVenta")

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle_Meses()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(0, 0).Detalle = lsTablas(iAux1).Lector("Codigo")
            Vregistro = lsTablas(iVen).LeerRegistro_GetRow(lsTablas(iVen).Tabla_Parseada, "Codigo='" & lsTablas(iAux1).Lector("Codigo") & "'")
            If IsNothing(Vregistro) = False Then
                LP.Col(1, 0).Detalle = Vregistro("Nombre")
            Else
                LP.Col(1, 0).Detalle = "Vendedor no Existe"
            End If

            LP.Col(2, 0).Detalle = lsTablas(iAux1).Lector("almacen")

            If vConfig.SistemaFiscalInternacional = True Then
                LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotVenta04")
                LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotVenta05")
                LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotVenta06")
                LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotVenta07")
                LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotVenta08")
                LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotVenta09")
                LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotVenta10")
                LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotVenta11")
                LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotVenta12")
                LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotVenta01")
                LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotVenta02")
                LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotVenta03")
            Else
                LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotVenta01")
                LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotVenta02")
                LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotVenta03")
                LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotVenta04")
                LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotVenta05")
                LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotVenta06")
                LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotVenta07")
                LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotVenta08")
                LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotVenta09")
                LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotVenta10")
                LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotVenta11")
                LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotVenta12")
            End If

            vSumaVentas = lsTablas(iAux1).Lector("TotVenta01") + lsTablas(iAux1).Lector("TotVenta02") + lsTablas(iAux1).Lector("TotVenta03") + lsTablas(iAux1).Lector("TotVenta04") + lsTablas(iAux1).Lector("TotVenta05") + lsTablas(iAux1).Lector("TotVenta06") + lsTablas(iAux1).Lector("TotVenta07") + lsTablas(iAux1).Lector("TotVenta08") + lsTablas(iAux1).Lector("TotVenta09") + lsTablas(iAux1).Lector("TotVenta10") + lsTablas(iAux1).Lector("TotVenta11") + lsTablas(iAux1).Lector("TotVenta12")
            LP.Col(15, 0).Detalle = vSumaVentas
            LP.ImprimeDetalle(0)

            If aChk(0).Checked = True Then
                LP.Col(0, 0).Detalle = ""
                LP.Col(1, 0).Detalle = ""
                LP.Col(2, 0).Detalle = ""
                If vConfig.SistemaFiscalInternacional = True Then
                    LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotCosto04")
                    LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotCosto05")
                    LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotCosto06")
                    LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotCosto07")
                    LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotCosto08")
                    LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotCosto09")
                    LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotCosto10")
                    LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotCosto11")
                    LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotCosto12")
                    LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotCosto01")
                    LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotCosto02")
                    LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotCosto03")
                Else
                    LP.Col(3, 0).Detalle = lsTablas(iAux1).Lector("TotCosto01")
                    LP.Col(4, 0).Detalle = lsTablas(iAux1).Lector("TotCosto02")
                    LP.Col(5, 0).Detalle = lsTablas(iAux1).Lector("TotCosto03")
                    LP.Col(6, 0).Detalle = lsTablas(iAux1).Lector("TotCosto04")
                    LP.Col(7, 0).Detalle = lsTablas(iAux1).Lector("TotCosto05")
                    LP.Col(8, 0).Detalle = lsTablas(iAux1).Lector("TotCosto06")
                    LP.Col(9, 0).Detalle = lsTablas(iAux1).Lector("TotCosto07")
                    LP.Col(10, 0).Detalle = lsTablas(iAux1).Lector("TotCosto08")
                    LP.Col(11, 0).Detalle = lsTablas(iAux1).Lector("TotCosto09")
                    LP.Col(12, 0).Detalle = lsTablas(iAux1).Lector("TotCosto10")
                    LP.Col(13, 0).Detalle = lsTablas(iAux1).Lector("TotCosto11")
                    LP.Col(14, 0).Detalle = lsTablas(iAux1).Lector("TotCosto12")
                End If

                vSumaCosto = lsTablas(iAux1).Lector("TotCosto01") + lsTablas(iAux1).Lector("TotCosto02") + lsTablas(iAux1).Lector("TotCosto03") + lsTablas(iAux1).Lector("TotCosto04") + lsTablas(iAux1).Lector("TotCosto05") + lsTablas(iAux1).Lector("TotCosto06") + lsTablas(iAux1).Lector("TotCosto07") + lsTablas(iAux1).Lector("TotCosto08") + lsTablas(iAux1).Lector("TotCosto09") + lsTablas(iAux1).Lector("TotCosto10") + lsTablas(iAux1).Lector("TotCosto11") + lsTablas(iAux1).Lector("TotCosto12")
                LP.Col(15, 0).Detalle = vSumaCosto
                LP.ImprimeDetalle(0)

                If vSumaVentas = 0 Then vBene = 0 Else vBene = ((vSumaVentas * 100) - (vSumaCosto * 100)) / vSumaVentas
                LP.Totales.ColumnasTotal = "14|15"
                LP.Totales.Detalle = Format(vSumaVentas - vSumaCosto) + "|" + Format(vBene)
                LP.Totales.ColumnaTexto = 12
                LP.Totales.SepararTotales = False
                LP.Totales.TotTexto = "Total Beneficio..:"
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                LP.ImprimeTotal(0)

            End If

            vMesvta = 0
            For m As Integer = 2 To 24 Step 2
                vMesvta = vMesvta + 1
                vCosto(vMesvta) = vCosto(vMesvta) + lsTablas(iAux1).Lector(m)
                vVentas(vMesvta) = vVentas(vMesvta) + lsTablas(iAux1).Lector(m + 1)
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub sbLectura()
        Dim vFiltroVendedor As String = ""
        Dim vFiltroMes As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroZona As String = ""
        Dim vFiltroSuma As String = ""
        Dim vFiltro As String = ""
        Dim vFiltroTodosMEses As String = ""

        Try
            vCancela_Impresion = False
            LP.CancelaListado = False
            If Mespase.Text <> "Todos los Meses" Then
                LP.Apaisado = False
            Else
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

            sbIniciarValoresLogLOPD(LP, Name, "Informe estadistica vendedores", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            vSumaCosto = 0 : vSumaVentas = 0

            For i As Short = 0 To 12
                vVentas(i) = 0
                vCosto(i) = 0
            Next


            '=====================================================================================
            'CREAR EL FILTRO
            '=====================================================================================

            ' Mes
            If Mespase.Text <> "Todos los Meses" Then
                VMes = vValorMes.Items(Mespase.SelectedIndex)
                vFiltroMes = "Mes='" & VMes & "'"
            End If
            ' Vendedor
            If aAlf(0).Text <> "**" Then
                vFiltroVendedor = " Codigo='" & aAlf(0).Text & "'"
            End If

            ' Zona
            If aAlf(1).Text <> "***" Then
                vFiltroZona = " Zona='" & aAlf(1).Text & "'"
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

            vFiltroSuma = "codigo,almacen,mes, isnull(sum(costo),0) as TotCosto, isnull(sum(venta),0) as TotVenta"

            If Mespase.Text <> "Todos los Meses" Then
                vFiltro = vFiltroMes
            End If

            If vFiltroVendedor <> "" Then
                If vFiltro <> "" Then
                    vFiltro = vFiltro & " and "
                End If
                vFiltro = vFiltro & vFiltroVendedor
            End If

            If vFiltroZona <> "" Then
                If vFiltro <> "" Then
                    vFiltro = vFiltro & " and "
                End If
                vFiltro = vFiltro & vFiltroZona
            End If

            If vFiltro <> "" Then
                vFiltro = vFiltro & " and "
            End If

            vFiltro = vFiltro & vFiltroAlmacen

            fnAbreTablaAux(iAux1, IvtaVendedor, Me.Name)
            If Mespase.Text <> "Todos los Meses" Then
                vSQL = "SELECT " & vFiltroSuma & " FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE " & vFiltro & " Group by codigo,almacen,mes ORDER BY codigo,almacen,Mes "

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

                lsTablas(iAux1).Lector_Cerrar()
            Else
                vFiltroTodosMEses = ""
                For I As Integer = 1 To 12
                    If vFiltroTodosMEses = "" Then
                        vFiltroTodosMEses = "(select isnull(sum(costo),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' and " & vFiltroAlmacen & " and codigo=a.codigo and almacen=a.almacen) as TotCosto" & I.ToString.PadLeft(2, "0")
                    Else
                        vFiltroTodosMEses = vFiltroTodosMEses + ",(select isnull(sum(costo),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' and " & vFiltroAlmacen & " and codigo=a.codigo and almacen=a.almacen) as TotCosto" & I.ToString.PadLeft(2, "0")
                    End If
                    vFiltroTodosMEses = vFiltroTodosMEses + ",(select isnull(sum(Venta),0) from " & lsTablas(iAux1).Tabla_Parseada & " WHERE Mes='" & I.ToString.PadLeft(2, "0") & "' and " & vFiltroAlmacen & " and codigo=a.codigo and almacen=a.almacen) as Totventa" & I.ToString.PadLeft(2, "0")
                Next

                vSQL = "SELECT codigo,almacen," & vFiltroTodosMEses & " FROM " & lsTablas(iAux1).Tabla_Parseada & " a WHERE " & vFiltro & " Group by codigo,almacen ORDER BY codigo,almacen "

                Try
                    lsTablas(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                        Do Until lsTablas(iAux1).Lector.Read = False
                            sbDetalle_Meses()
                            If vCancela_Impresion = True Then Exit Do
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try
                lsTablas(iAux1).Lector_Cerrar()
            End If
            '=====================================================================================================



            If LP.HojasTotales > 0 Then
                If Mespase.Text <> "Todos los Meses" Then
                    If aChk(0).Checked = True Then
                        LP.Totales.ColumnasTotal = "03|04|05"
                        If vSumaVentas = 0 Then vBene = 0 Else vBene = ((vSumaVentas * 100) - (vSumaCosto * 100)) / vSumaVentas
                        LP.Totales.Detalle = Format(vSumaCosto) + "|" + Format(vSumaVentas) + "|" + Format(vBene)
                    Else
                        LP.Totales.ColumnasTotal = "03"
                        LP.Totales.Detalle = Format(vSumaVentas)
                    End If
                    LP.Totales.ColumnaTexto = 1
                    LP.Totales.TotTexto = "Total Ventas.:"
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)
                Else
                    LP.Totales.ColumnasTotal = "03|04|05|06|07|08|09|10|11|12|13|14|15"
                    Dim vCadenaSuma As String = ""
                    vSumaVentas = 0

                    If vConfig.SistemaFiscalInternacional = True Then
                        '---- ABRIR - DICIEMBRE ----------------------------------
                        For m As Short = 4 To 12
                            If vCadenaSuma = "" Then
                                vCadenaSuma = Format(vVentas(m))
                            Else
                                vCadenaSuma = vCadenaSuma + "|" + Format(vVentas(m))
                            End If
                            vSumaVentas = vSumaVentas + vVentas(m)
                        Next
                        '----------------------------------------------------------

                        '---- ENERO - MARZO ---------------------------------------
                        For m As Short = 1 To 3
                            If vCadenaSuma = "" Then
                                vCadenaSuma = Format(vVentas(m))
                            Else
                                vCadenaSuma = vCadenaSuma + "|" + Format(vVentas(m))
                            End If
                            vSumaVentas = vSumaVentas + vVentas(m)
                        Next
                        '----------------------------------------------------------
                    Else
                        For m As Short = 1 To 12
                            If vCadenaSuma = "" Then
                                vCadenaSuma = Format(vVentas(m))
                            Else
                                vCadenaSuma = vCadenaSuma + "|" + Format(vVentas(m))
                            End If
                            vSumaVentas = vSumaVentas + vVentas(m)
                        Next
                    End If

                    LP.Totales.Detalle = vCadenaSuma + "|" + Format(vSumaVentas)
                    LP.Totales.ColumnaTexto = 1

                    LP.Totales.TotTexto = "Total Ventas.:"
                    LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                    LP.Totales.Linea = True
                    LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                    LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                    LP.ImprimeTotal(0)

                    If aChk(0).Checked = True Then
                        vCadenaSuma = ""
                        vSumaCosto = 0

                        If vConfig.SistemaFiscalInternacional = True Then
                            '---- ABRIR - DICIEMBRE -----------------------------------------
                            For m As Short = 4 To 12
                                If vCadenaSuma = "" Then
                                    vCadenaSuma = Format(vCosto(m))
                                Else
                                    vCadenaSuma = vCadenaSuma + "|" + Format(vCosto(m))
                                End If
                                vSumaCosto = vSumaCosto + vCosto(m)
                            Next
                            '-----------------------------------------------------------------

                            '---- ENERO - MARZO -----------------------------------------
                            For m As Short = 1 To 3
                                If vCadenaSuma = "" Then
                                    vCadenaSuma = Format(vCosto(m))
                                Else
                                    vCadenaSuma = vCadenaSuma + "|" + Format(vCosto(m))
                                End If
                                vSumaCosto = vSumaCosto + vCosto(m)
                            Next
                            '-----------------------------------------------------------------
                        Else
                            For m As Short = 1 To 12
                                If vCadenaSuma = "" Then
                                    vCadenaSuma = Format(vCosto(m))
                                Else
                                    vCadenaSuma = vCadenaSuma + "|" + Format(vCosto(m))
                                End If
                                vSumaCosto = vSumaCosto + vCosto(m)
                            Next
                        End If

                        LP.Totales.Detalle = vCadenaSuma + "|" + Format(vSumaCosto)
                        LP.Totales.ColumnaTexto = 1

                        LP.Totales.TotTexto = "Total Costo.:"
                        LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                        LP.Totales.Linea = True
                        LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                        LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                        LP.ImprimeTotal(0)

                        If vSumaVentas = 0 Then vBene = 0 Else vBene = ((vSumaVentas * 100) - (vSumaCosto * 100)) / vSumaVentas
                        LP.Totales.ColumnasTotal = "14|15"
                        LP.Totales.Detalle = Format(vSumaVentas - vSumaCosto) + "|" + Format(vBene)
                        LP.Totales.ColumnaTexto = 12
                        LP.Totales.TotTexto = "Total Beneficio..:"
                        LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
                        LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                        LP.Totales.Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita                
                        LP.ImprimeTotal(0)

                    End If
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

        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 40, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 9, 3)

    End Sub

#End Region




End Class