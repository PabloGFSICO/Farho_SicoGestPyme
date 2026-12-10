Public Class frmInfRecuentosValidados

    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

    '---- Indices para las columnas del informe -------------
    Dim vCFec As Integer = 0 'Fecha Validacion
    Dim vCFecR As Integer = 1 'Fecha Recuento
    Dim vCAlm As Integer = 2 'Almacen
    Dim vCRef As Integer = 3 'Referencia    
    Dim vCstk As Integer = 4 'Stock
    Dim vCUni As Integer = 5 'Unidades
    Dim vCDif As Integer = 6 'Diferencia Stock
    Dim vCCto As Integer = 7 'Precio Cto Unitario
    Dim vCImC As Integer = 8 'Precio Importe Cto
    Dim vCVta As Integer = 9 'Precio Vta Unitatio
    Dim vCImV As Integer = 10 'Precio Importe Vta


    '--------------------------------------------------------

    Dim vTotalCto As Double
    Dim vTotalVta As Double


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

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'almacen origen / almacen destino
                    vIdxTablaBusca = iAlm

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        btnOpciones_01.Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_Leave(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Leave

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Almacen
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text = "*" Then
                    pnDesOrigen.Text = "Todos los Almacenes"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesOrigen.Text = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iAlm).Status = 4 Then
                    aAlf(vIndice).Text = "*"
                    pnDesOrigen.Text = "Todos los Almacenes"
                    aAlf(vIndice).Focus() : Exit Sub
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'almacen
                If aAlf(vIndice).Text = "" Then pnDesOrigen.Text = "(*) - Todos los Almacenes"
        End Select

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

            If fnAbrirTablas() = False Then vSalir = True

            pnDesOrigen.Text = "(*) - Todos los Almacenes"

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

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
        aFec(0).Focus()
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 8) = True Then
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

            LP.Col(vCFec, 0).Cabecera = "Fecha Valida."
            LP.Col(vCFec, 0).Caracteres = 8
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFecR, 0).Cabecera = "Fecha Rcto."
            LP.Col(vCFecR, 0).Caracteres = 8
            LP.Col(vCFecR, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFecR, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFecR, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            If aAlf(0).Text = "*" Then
                LP.Col(vCAlm, 0).Cabecera = "Almacén"
                LP.Col(vCAlm, 0).Caracteres = 15
            Else
                LP.Col(vCAlm, 0).Cabecera = ""
                LP.Col(vCAlm, 0).Caracteres = 0
            End If


            LP.Col(vCRef, 0).Cabecera = "Referencia - Descripción"
            LP.Col(vCRef, 0).Caracteres = 75


            LP.Col(vCstk, 0).Cabecera = "Stock"
            LP.Col(vCstk, 0).Caracteres = 6
            LP.Col(vCstk, 0).Decimales = vDecimales.Unidades
            LP.Col(vCstk, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCstk, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCUni, 0).Cabecera = "Rcto."
            LP.Col(vCUni, 0).Caracteres = 6
            LP.Col(vCUni, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUni, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUni, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCDif, 0).Cabecera = "Dif."
            LP.Col(vCDif, 0).Caracteres = 6
            LP.Col(vCDif, 0).Decimales = vDecimales.Unidades
            LP.Col(vCDif, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCDif, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCCto, 0).Cabecera = "Precio"
            LP.Col(vCCto, 0).Caracteres = 12
            LP.Col(vCCto, 0).Decimales = vDecimales.Costo
            LP.Col(vCCto, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCCto, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCImC, 0).Cabecera = "Importe"
            LP.Col(vCImC, 0).Caracteres = 12
            LP.Col(vCImC, 0).Decimales = vDecimales.Costo
            LP.Col(vCImC, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCImC, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCVta, 0).Cabecera = "Precio"
            LP.Col(vCVta, 0).Caracteres = 12
            LP.Col(vCVta, 0).Decimales = vDecimales.TotLineaVenta
            LP.Col(vCVta, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCVta, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCImV, 0).Cabecera = "Importe"
            LP.Col(vCImV, 0).Caracteres = 12
            LP.Col(vCImV, 0).Decimales = vDecimales.Costo
            LP.Col(vCImV, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCImV, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha



            '--------------------------------------------------

            'Segunda cabecera
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén....: " & aAlf(0).Text & " - " & pnDesOrigen.Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME DE RECUENTOS VALIDADOS"
            LP.SegundaCabecera(0, "Unidades|Costo|Venta", vCstk.ToString.PadLeft(2, "0") & vCDif.ToString.PadLeft(2, "0") & "|" & vCCto.ToString.PadLeft(2, "0") & vCImC.ToString.PadLeft(2, "0") & "|" & vCVta.ToString.PadLeft(2, "0") & vCImV.ToString.PadLeft(2, "0"))

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Dim sCpoCto As String = ""
        Dim dCto As Double = 0
        Dim dVta As Double = 0

        Try
            Application.DoEvents()

            If vSQLLectura("Referencia").ToString.Length = 7 Then Exit Sub ' Si la llongitud es 7 es que es la linea padre de los articulos, donde esta solo la referncia y cantidad total
            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCFec, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)
            LP.Col(vCFecR, 0).Detalle = fnValidaFecha(vSQLLectura("FechaRecuentoOriginal"), SentidoFecha.F_Leer)

            If aAlf(0).Text = "*" Then
                LP.Col(vCAlm, 0).Detalle = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "nombre", "codigo='" & vSQLLectura("Almacen") & "'") 'almacen origen                
            End If

            LP.Col(vCRef, 0).Detalle = vSQLLectura("referencia") & " - " & lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & vSQLLectura("referencia").ToString & "'") 'descripcion        
            LP.Col(vCUni, 0).Detalle = vSQLLectura("unidades")

            dCto = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "UltimoCosto", "Referencia='" & vSQLLectura("referencia") & "'")
            dVta = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "PrecioVenta", "Referencia='" & vSQLLectura("referencia") & "'")

            LP.Col(vCCto, 0).Detalle = dCto ' Precio total Costo
            LP.Col(vCVta, 0).Detalle = dVta ' Precio Venta

            If vSQLLectura("Movimiento") = "10" Then
                LP.Col(vCstk, 0).Detalle = vSQLLectura("Unidades") - vSQLLectura("UnidadesAjuste") ' Se contaron mas de lo que habia en Stock
                LP.Col(vCDif, 0).Detalle = vSQLLectura("UnidadesAjuste")  ' Se contaron mas de lo que habia en Stock
                LP.Col(vCImC, 0).Detalle = dCto * vSQLLectura("UnidadesAjuste") ' Precio total Costo
                LP.Col(vCImV, 0).Detalle = dVta * vSQLLectura("UnidadesAjuste") ' Precio Venta
            Else
                LP.Col(vCstk, 0).Detalle = vSQLLectura("Unidades") + vSQLLectura("UnidadesAjuste") ' Se contaron mas de lo que habia en Stock
                LP.Col(vCDif, 0).Detalle = vSQLLectura("UnidadesAjuste") * -1 ' Se conto menos de lo que habia en Stock
                LP.Col(vCImC, 0).Detalle = (dCto * vSQLLectura("UnidadesAjuste")) * -1  ' Precio total Costo
                LP.Col(vCImV, 0).Detalle = (dVta * vSQLLectura("UnidadesAjuste")) * -1 ' Precio Venta
            End If

            vTotalCto = vTotalCto + SDbl(LP.Col(vCImC, 0).Detalle)
            vTotalVta = vTotalVta + SDbl(LP.Col(vCImV, 0).Detalle)

            LP.ImprimeDetalle(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try

            vTotalCto = 0
            vTotalVta = 0


            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = True
            LP.MuestraCero = True


            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then
                aFec(0).Text = Now.ToString("dd/MM/yyyy")
            End If

            If IsDate(aFec(1).Text) = False Then
                aFec(1).Text = Now.ToString("dd/MM/yyyy")
            End If
            '------------------------------------------------



            '---- Crear el filtro ----------------------------------------------------------------
            'almacen origen
            If aAlf(0).Text <> "*" Then
                vFiltroSQL = vFiltroSQL & " AND Almacen='" & aAlf(0).Text & "'"
            End If

            '--------------------------------------------------------------------------------------



            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iRecu, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & vFiltroSQL & " ORDER BY Fecha,Almacen,Linea"

            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)
            Try
                Do Until vSQLLectura.Read = False
                    sbDetalle()
                    If vCancela_Impresion = True Then Exit Do
                Loop
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            vSQLLectura.Close()
            '=====================================================================================================



            If LP.HojasTotales > 0 Then
                '---- Total ----
                LP.Totales.ColumnasTotal = vCImC.ToString.PadLeft(2, "0") & "|" & vCImV.ToString.PadLeft(2, "0")
                LP.Totales.Detalle = vTotalCto & "|" & vTotalVta
                LP.Totales.TotTexto = "Total:  "
                LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha
                LP.Totales.Linea = True
                LP.Totales.Fuente = New Font(LP.FuentePantalla, FontStyle.Bold)
                LP.ImprimeTotal(0)
                '---------------
            End If

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

#End Region

End Class