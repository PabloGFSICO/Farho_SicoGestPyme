Public Class frmInfInventarioParaPedidos
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Pro As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vCompara As String = "" 'para controlar el cambio            
    Dim vCompara2 As String = ""

    '=====================================================
    'Indices para las columnas del informe 
    '=====================================================
    Dim vCRef As Short = 0 'referencia    
    Dim vCDes As Short = 1 'Descripción
    Dim vCVen As Short = 2 'ventas año curso
    Dim vCVenA As Short = 3 'ventas año anterior
    Dim vCStock As Short = 4 'stock actual
    Dim vCCto As Short = 5 'costo año actual
    Dim vCValV As Short = 6 'valoracion venta año actual
    Dim vCBen As Short = 7 'beneficio año actual
    Dim vCCtoA As Short = 8 'costo año anterior
    Dim vCValVA As Short = 9 'valoracion venta año anterior
    Dim vCBenA As Short = 10 'beneficio año anterior
    '=====================================================

    Dim vTituloAlmacen As String
    Dim vStock As Double = 0
    Dim vAñoAnterior As Boolean = False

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
            Case 0 'proveedores
                aAlf(0).Text = "" : aAlf(1).Text = ""
                pnDesProveedor.Text = "( ***** = Todos los Proveedores )"

            Case 1 'familia
                pnDesFamilia.Text = "( ********** = Todas las Familias )"
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'proveedor
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = StrDup(aAlf(vIndice).MaxLength, "*****")

                If aAlf(vIndice).Text <> StrDup(aAlf(vIndice).MaxLength, "*") Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If


            Case 1 'familia                
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = StrDup(aAlf(vIndice).MaxLength, "**********")

                If aAlf(vIndice).Text <> StrDup(aAlf(vIndice).MaxLength, "*") Then
                    pnDesFamilia.Text = lsTablas(iFam).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iFam).Status = 4 Then
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'proveedor
                    If Not peF2Pro.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Pro.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iPro).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iPro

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



                Case 1 'familia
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

            sbMirarPermisosEspeciales() 'lopd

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

            pnDesFamilia.Text = "(*) - Todas las Familias"
            pnDesProveedor.Text = "(*) - Todos los Proveedores"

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
        aAlf(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 16) = True Then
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
            LP.MaximoNumeroColumnas = 11
            LP.Columnas(0) = 11

            '---- Cargo los textos ----------------------------
            LP.Col(vCRef, 0).Cabecera = "Referencia"
            LP.Col(vCRef, 0).Caracteres = vConfig.vDisgitosReferencia

            LP.Col(vCDes, 0).Cabecera = "Descripción"
            LP.Col(vCDes, 0).Caracteres = 40

            LP.Col(vCVen, 0).Cabecera = vAnoCurso
            LP.Col(vCVen, 0).Caracteres = 8
            LP.Col(vCVen, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCVen, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCVen, 0).Decimales = vDecimales.Unidades

            LP.Col(vCVenA, 0).Cabecera = vAnoCurso - 1
            LP.Col(vCVenA, 0).Caracteres = 8
            LP.Col(vCVenA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCVenA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCVenA, 0).Decimales = vDecimales.Unidades

            LP.Col(vCStock, 0).Cabecera = "Stock"
            LP.Col(vCStock, 0).Caracteres = 10
            LP.Col(vCStock, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCStock, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCStock, 0).Decimales = vDecimales.Unidades

            If aChk(1).Checked = False Then
                LP.Col(vCCto, 0).Cabecera = ""
                LP.Col(vCCto, 0).Caracteres = 0
                LP.Col(vCValV, 0).Cabecera = ""
                LP.Col(vCValV, 0).Caracteres = 0
                LP.Col(vCBen, 0).Cabecera = ""
                LP.Col(vCBen, 0).Caracteres = 0
                LP.Col(vCCtoA, 0).Cabecera = ""
                LP.Col(vCCtoA, 0).Caracteres = 0
                LP.Col(vCValVA, 0).Cabecera = ""
                LP.Col(vCValVA, 0).Caracteres = 0
                LP.Col(vCBenA, 0).Cabecera = ""
                LP.Col(vCBenA, 0).Caracteres = 0
            Else
                LP.Col(vCCto, 0).Cabecera = "Costo"
                LP.Col(vCCto, 0).Caracteres = 10
                LP.Col(vCCto, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCCto, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
                LP.Col(vCCto, 0).Decimales = 2
                LP.Col(vCValV, 0).Cabecera = "Venta"
                LP.Col(vCValV, 0).Caracteres = 10
                LP.Col(vCValV, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCValV, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
                LP.Col(vCValV, 0).Decimales = 2
                LP.Col(vCBen, 0).Cabecera = "%Benef."
                LP.Col(vCBen, 0).Caracteres = 6
                LP.Col(vCBen, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCBen, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
                LP.Col(vCBen, 0).Decimales = 2

                LP.Col(vCCtoA, 0).Cabecera = "Costo"
                LP.Col(vCCtoA, 0).Caracteres = 10
                LP.Col(vCCtoA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCCtoA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
                LP.Col(vCCtoA, 0).Decimales = 2
                LP.Col(vCValVA, 0).Cabecera = "Venta"
                LP.Col(vCValVA, 0).Caracteres = 10
                LP.Col(vCValVA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCValVA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
                LP.Col(vCValVA, 0).Decimales = 2
                LP.Col(vCBenA, 0).Cabecera = "%Benef."
                LP.Col(vCBenA, 0).Caracteres = 10
                LP.Col(vCBenA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
                LP.Col(vCBenA, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
                LP.Col(vCBenA, 0).Decimales = 2
            End If
            '--------------------------------------------------

            'Segunda cabecera
            If aChk(1).Checked = False Then 'valoracion
                LP.SegundaCabecera(0, "Ventas", "0203")
            Else
                LP.SegundaCabecera(0, "Ventas|Valoración " & vAnoCurso & "|Valoración " & vAnoCurso - 1, "0203|0507|0810")
            End If


            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor: " & IIf(aAlf(0).Text.Substring(0, 1) = "*", pnDesProveedor.Text, aAlf(0).Text & " - " & pnDesProveedor.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Familia..: " & IIf(aAlf(1).Text.Substring(0, 1) = "*", pnDesFamilia.Text, aAlf(1).Text & " - " & pnDesFamilia.Text), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Stock....: " & IIf(aOpt(0).Checked = True, "Actual", "Virtual"), "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén..: " & vTituloAlmacen, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INVENTARIO PARA PEDIDOS"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()
        Dim vUniVenta As Double = 0
        Dim vUniVentaA As Double = 0

        Try
            Application.DoEvents()

            If aChk(0).Checked = False Then 'referencias sin existencias
                If aOpt(0).Checked = True Then
                    If vSQLLectura("StockActual") = 0 Then Exit Sub
                Else
                    If vSQLLectura("StockVirtual") = 0 Then Exit Sub
                End If
            End If

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCRef, 0).Detalle = vSQLLectura("referencia")
            If Len(vSQLLectura("descripcion")) > 40 Then
                LP.Col(vCDes, 0).Detalle = vSQLLectura("descripcion").ToString.Substring(0, 40)
            Else
                LP.Col(vCDes, 0).Detalle = vSQLLectura("descripcion")
            End If


            vUniVenta = vSQLLectura("UniVentas") + vSQLLectura("UniVentasEsc") - vSQLLectura("UniAbonos") - vSQLLectura("UniAbonosEsc")
            LP.Col(vCVen, 0).Detalle = vUniVenta

            If vAñoAnterior = True Then
                vUniVentaA = vSQLLectura("UniVentasAnterior") + vSQLLectura("UniVentasEscAnterior") - vSQLLectura("UniAbonosAnterior") - vSQLLectura("UniAbonosEscAnterior")
                LP.Col(vCVenA, 0).Detalle = vUniVentaA
            Else
                LP.Col(vCVenA, 0).Detalle = 0
            End If

            LP.Col(vCStock, 0).Detalle = IIf(aOpt(0).Checked = True, vSQLLectura("StockActual"), vSQLLectura("StockVirtual"))

            If aChk(1).Checked = True Then
                Dim vValorCto As Double = IIf(vSQLLectura("PMCosto") = 0, fnCalculoDecimales(vSQLLectura("UltimoCosto") * vUniVenta, 2), fnCalculoDecimales(vSQLLectura("PMCosto") * vUniVenta, 2))
                Dim vValorVenta As Double = vSQLLectura("ImpVentas") - vSQLLectura("ImpAbonos")
                Dim vBeneficio As Double = (vValorVenta - vValorCto) * 100
                If vBeneficio <> 0 Then
                    'vBeneficio = fnCalculoDecimales(vBeneficio / vValorVenta, 2) 'D3-159
                    If vValorVenta <> 0 Then 'D3-159                    
                        vBeneficio = fnCalculoDecimales(vBeneficio / vValorVenta, 2)
                    End If
                End If

                LP.Col(vCCto, 0).Detalle = vValorCto
                LP.Col(vCValV, 0).Detalle = vValorVenta
                LP.Col(vCBen, 0).Detalle = vBeneficio
                If vAñoAnterior = True Then
                    vValorCto = IIf(vSQLLectura("PMCostoAnterior") = 0, fnCalculoDecimales(vSQLLectura("UltimoCostoAnterior") * vUniVentaA, 2), fnCalculoDecimales(vSQLLectura("PMCostoAnterior") * vUniVentaA, 2))
                    vValorVenta = vSQLLectura("ImpVentasAnterior") - vSQLLectura("ImpAbonosAnterior")
                    vBeneficio = (vValorVenta - vValorCto) * 100
                    If vBeneficio <> 0 Then
                        'vBeneficio = fnCalculoDecimales(vBeneficio / vValorVenta, 2)'D3-159
                        If vValorVenta <> 0 Then 'D3-159                    
                            vBeneficio = fnCalculoDecimales(vBeneficio / vValorVenta, 2)
                        End If
                    End If
                    LP.Col(vCCtoA, 0).Detalle = vValorCto
                    LP.Col(vCValVA, 0).Detalle = vValorVenta
                    LP.Col(vCBenA, 0).Detalle = vBeneficio
                Else
                    LP.Col(vCCtoA, 0).Detalle = 0
                    LP.Col(vCValVA, 0).Detalle = 0
                    LP.Col(vCBenA, 0).Detalle = 0
                End If
            Else
                LP.Col(vCCto, 0).Detalle = ""
                LP.Col(vCValV, 0).Detalle = ""
                LP.Col(vCBen, 0).Detalle = ""
                LP.Col(vCCtoA, 0).Detalle = ""
                LP.Col(vCValVA, 0).Detalle = ""
                LP.Col(vCBenA, 0).Detalle = ""
            End If

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltro As String = "" 'filtro Proveedor y Familia
        Dim vFiltroAlmacen As String = ""
        Dim vFiltroDestino As String = ""
        Dim vFiltroOrigen As String = ""
        Dim vFiltroDeposito As String = ""
        Dim vFiltroDocVenta As String = "(TipoDoc='B' or TipoDoc='C' or TipoDoc='E' or TipoDoc='F' or TipoDoc='T')"
        Dim vFiltroDocAbono As String = "(TipoDoc='A' or TipoDoc='D' or TipoDoc='R')"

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

        If aAlf(0).Text = "" Then
            aAlf(0).Text = StrDup(aAlf(0).MaxLength, "*")
            pnDesProveedor.Text = "Todos los Proveedores"
        End If

        If aAlf(1).Text = "" Then
            aAlf(1).Text = StrDup(aAlf(1).MaxLength, "*")
            pnDesFamilia.Text = "Todas las Familias"
        End If
        '============================================================================

        If aChk(1).Checked = True Then
            LP.Apaisado = True
        Else
            LP.Apaisado = False
        End If

        Try

            '=====================================================================================
            'CREAR EL FILTRO
            '=====================================================================================                        
            If aAlf(0).Text.Substring(0, 1) <> "*" Then
                vFiltro = vFiltro & " and proveedor='" & aAlf(0).Text & "'"
            End If

            If aAlf(1).Text.Substring(0, 1) <> "*" Then 'familia                
                vFiltro = vFiltro & " and Familia='" & aAlf(1).Text & "'"
            End If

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
            '=====================================================================================



            '=========================================================================================
            'CREAR LAS SUB CONSULTAS
            '=========================================================================================
            Dim vSQLStockActual As String = fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, True, vFiltroDeposito) & " as StockActual"
            Dim vSQLStockVirtual As String = "isnull((" & fnSQLStockActual(vFiltroAlmacen, vFiltroOrigen, vFiltroDestino, True, vFiltroDeposito) & "+" & fnSQLStockPendienteRecibir() & "-" & fnSQLStockPendienteServir() & "+" & fnSQLStockPendienteFabricar() & "-" & fnSQLStockReservadoFabricacion() & "),0) as StockVirtual"

            Dim vSQLVentasCurso As String = "" 'unidades vendidas en año en curso
            Dim vSQLImpVentasCurso As String = "" 'importe ventas año curso
            Dim vSQLAbonosCurso As String = "" 'unidades abonadas en año en curso
            Dim vSQLImpAbonosCurso As String = "" 'importe abonos año curso
            Dim vSQLVentasEscCurso As String = "" 'unidades de escandallo vendidas en año en curso
            Dim vSQLAbonosEscCurso As String = "" 'unidades de escandallo abonadas en año en curso
            Dim vSQLUltCostoAnterior As String = "" 'ultimo costo año anterior
            Dim vSQLPMCostoAnterior As String = "" 'Prec.Med. costo año anterior
            Dim vSQLVentasAnterior As String = "" 'unidades vendidas en año anterior
            Dim vSQLImpVentasAnterior As String = "" 'importe ventas año anterior
            Dim vSQLAbonosAnterior As String = "" 'unidades abonadas en año anterior
            Dim vSQLImpAbonosAnterior As String = "" 'importe abonos año anterior
            Dim vSQLVentasEscAnterior As String = "" 'unidades de escandallo vendidas en año anterior
            Dim vSQLAbonosEscAnterior As String = "" 'unidades de escandallo abonadas en año anterior
            Dim vSQLAnterior As String = "" 'consultas de año anterior
            Dim vTablaAñoAnterior As String = ""

            vSQLVentasCurso = ""
            vAñoAnterior = False

            'Unidades Ventas
            vSQLVentasCurso = "(SELECT isnull(SUM(Unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocVenta & vFiltroAlmacen & ") as UniVentas"

            'Importe ventas
            vSQLImpVentasCurso = "(SELECT isnull(SUM(TotalLinea),0) FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocVenta & vFiltroAlmacen & ") as ImpVentas"

            'Unidades Abonos            
            vSQLAbonosCurso = "(SELECT isnull(SUM(Unidades),0) FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocAbono & vFiltroAlmacen & ") as UniAbonos"

            'Importe Abonos            
            vSQLImpAbonosCurso = "(SELECT isnull(SUM(TotalLinea),0) FROM " & lsTablas(Idet).Tabla_Parseada & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocAbono & vFiltroAlmacen & ") as ImpAbonos"

            'Ventas Escandallo
            vSQLVentasEscCurso = "(SELECT isnull(SUM(UnidadesDesc),0) FROM " & lsTablas(iEVta).Tabla_Parseada & " WHERE A.Referencia=Referencia and " & vFiltroDocVenta & vFiltroAlmacen & ") as UniVentasEsc"

            'Abonos Escandallo
            vSQLAbonosEscCurso = "(SELECT isnull(SUM(UnidadesDesc),0) FROM " & lsTablas(iEVta).Tabla_Parseada & " WHERE A.Referencia=Referencia and " & vFiltroDocAbono & vFiltroAlmacen & ") as UniAbonosEsc"

            '---- año anterior -----------------------------------------
            'UltimoCosto y PMCosto
            vTablaAñoAnterior = "[" & vCodEmpre & (vAnoCurso - 1) & lsTablas(iArt).Tabla.Substring(8) & "]"
            If fnExisteTabla(vTablaAñoAnterior) = True Then
                'UltimoCosto
                vSQLUltCostoAnterior = "isnull((select UltimoCosto from " & vTablaAñoAnterior & " where Referencia=a.Referencia),UltimoCosto) AS UltimoCostoAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLUltCostoAnterior
                'PMCosto
                vSQLPMCostoAnterior = "isnull((select PMCosto from " & vTablaAñoAnterior & " where Referencia=a.Referencia),PMCosto) AS PMCostoAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLPMCostoAnterior

                vAñoAnterior = True
            End If

            'Ventas y Abonos
            vTablaAñoAnterior = "[" & vCodEmpre & (vAnoCurso - 1) & lsTablas(Idet).Tabla.Substring(8) & "]"
            If fnExisteTabla(vTablaAñoAnterior) = True Then
                'unidades ventas
                vSQLVentasAnterior = "(SELECT isnull(SUM(Unidades),0) FROM " & vTablaAñoAnterior & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocVenta & vFiltroAlmacen & ") as UniVentasAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLVentasAnterior
                'importe ventas
                vSQLImpVentasAnterior = "(SELECT isnull(SUM(TotalLinea),0) FROM " & vTablaAñoAnterior & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocVenta & vFiltroAlmacen & ") as ImpVentasAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLImpVentasAnterior

                'unidades abonos
                vSQLAbonosAnterior = "(SELECT isnull(SUM(Unidades),0) FROM " & vTablaAñoAnterior & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocAbono & vFiltroAlmacen & ") as UniAbonosAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLAbonosAnterior
                'importe abonos
                vSQLImpAbonosAnterior = "(SELECT isnull(SUM(TotalLinea),0) FROM " & vTablaAñoAnterior & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocAbono & vFiltroAlmacen & ") as ImpAbonosAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLImpAbonosAnterior
            End If

            'Ventas Escandallo y Abonos Escandallo
            vTablaAñoAnterior = "[" & vCodEmpre & (vAnoCurso - 1) & lsTablas(iEVta).Tabla.Substring(8) & "]"
            If fnExisteTabla(vTablaAñoAnterior) = True Then
                'Ventas escandallo
                vSQLVentasEscAnterior = "(SELECT isnull(SUM(Unidades),0) FROM " & vTablaAñoAnterior & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocVenta & vFiltroAlmacen & ") as UniVentasEscAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLVentasEscAnterior
                'Abonos escandallo
                vSQLVentasEscAnterior = "(SELECT isnull(SUM(Unidades),0) FROM " & vTablaAñoAnterior & " WHERE A.Referencia=Referencia and Escandallo=0 and " & vFiltroDocAbono & vFiltroAlmacen & ") as UniAbonosEscAnterior"
                vSQLAnterior = vSQLAnterior & "," & vSQLVentasEscAnterior
            End If
            '------------------------------------------------------------
            '=========================================================================================

            vSQL = "SELECT referencia,descripcion,UltimoCosto,PMCosto," & vSQLStockActual & "," & vSQLStockVirtual & "," & vSQLVentasCurso & "," & vSQLImpVentasCurso & "," & vSQLAbonosCurso & "," & vSQLImpAbonosCurso & "," & vSQLVentasEscCurso & "," & vSQLAbonosEscCurso & vSQLAnterior & " FROM " & lsTablas(iArt).Tabla_Parseada & " a WHERE a.ActualizaAlmacen='S' " & vFiltro & " ORDER BY Referencia"


            vCancela_Impresion = False
            LP.CancelaListado = False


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

            sbIniciarValoresLogLOPD(LP, Name, "Informe de inventario para pedidos", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If



            '=====================================================================================================
            'LEER DATOS
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iArt, Me.Name)

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    If vSQLLectura.IsClosed = False Then
                        Do Until vSQLLectura.Read = False
                            'vStock = fnCalculoDecimales(vSQLLectura("StockInicial") + vSQLLectura("TotalCompras") - vSQLLectura("TotalVenta") - vSQLLectura("TotalEscandallo") + vSQLLectura("Traspasos"), vDecimales.Unidades)
                            sbDetalle()
                            If vCancela_Impresion = True Then Exit Do
                        Loop
                    End If
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 15, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 15)

    End Sub

#End Region


End Class