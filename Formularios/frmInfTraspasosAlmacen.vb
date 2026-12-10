Public Class frmInfTraspasosAlmacen
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader

    '---- Indices para las columnas del informe -------------
    Dim vCNum As Integer = 0 'numero
    Dim vCFec As Integer = 1 'fecha
    Dim vCOpe As Integer = 2 'operario
    Dim vCAO As Integer = 3  'almacen origen
    Dim vCAD As Integer = 4  'almacen destino
    Dim vCRef As Integer = 5 'referencia    
    Dim vCUni As Integer = 6 'unidades
    Dim vCKg As Integer = 7 'kg
    '--------------------------------------------------------

    Dim vTotalUni As Double
    Dim vTotalKg As Double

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
                Case 0, 1 'almacen origen / almacen destino
                    vIdxTablaBusca = iAlm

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



                Case 2 'referencia
                    If Not peF2Art.Acceso Then
                        MsgBox("No tiene permiso para realizar este proceso.", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    If peF2Art.Email Then
                        sbEnvioAlarmaEmail(vCodOper, "Busqueda [F2] de " & lsTablas(iArt).Tabla_Parseada & " en " & Me.Text)
                    End If

                    vIdxTablaBusca = iArt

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
            Case 0 'Almacen origen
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



            Case 1 'almacen destino
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text = "*" Then
                    pnDesDestino.Text = "Todos los Almacenes"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesDestino.Text = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "Nombre", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iAlm).Status = 4 Then
                    aAlf(vIndice).Text = "*"
                    pnDesDestino.Text = "Todos los Almacenes"
                    aAlf(vIndice).Focus() : Exit Sub
                End If



            Case 2 'referencia                
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*"
                If aAlf(vIndice).Text = "*" Then
                    pnDesArticulo.Text = "Todos los Artículos"
                    Exit Sub
                End If

                pnDesArticulo.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Text = "*"
                    pnDesArticulo.Text = "Todos los Artículos"
                    aAlf(vIndice).Focus() : Exit Sub
                End If
        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'almacen origen
                If aAlf(vIndice).Text = "" Then pnDesOrigen.Text = "(*) - Todos los Almacenes"

            Case 1 'almacen destino
                If aAlf(vIndice).Text = "" Then pnDesDestino.Text = "(*) - Todos los Almacenes"

            Case 2 'referencia
                If aAlf(vIndice).Text = "" Then pnDesArticulo.Text = "(*) - Todos los Artículos"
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

            sbMirarPermisosEspeciales() 'LOPD

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            If fnAbrirTablas() = False Then vSalir = True

            pnDesOrigen.Text = "(*) - Todos los Almacenes"
            pnDesDestino.Text = "(*) - Todos los Almacenes"
            pnDesArticulo.Text = "(*) - Todos los Artículos"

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
            LP.MaximoNumeroColumnas = 8
            LP.Columnas(0) = 8

            '---- Cargo los textos ----------------------------
            LP.Col(vCNum, 0).Cabecera = "Número"
            LP.Col(vCNum, 0).Caracteres = 5
            LP.Col(vCNum, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCNum, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCFec, 0).Cabecera = "Fecha"
            LP.Col(vCFec, 0).Caracteres = 8
            LP.Col(vCFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha : LP.Col(vCFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro : LP.Col(vCFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCOpe, 0).Cabecera = "Operario"
            LP.Col(vCOpe, 0).Caracteres = 15

            If aAlf(0).Text = "*" Then
                LP.Col(vCAO, 0).Cabecera = "Almacén Origen"
                LP.Col(vCAO, 0).Caracteres = 15
            Else
                LP.Col(vCAO, 0).Cabecera = ""
                LP.Col(vCAO, 0).Caracteres = 0
            End If

            If aAlf(1).Text = "*" Then
                LP.Col(vCAD, 0).Cabecera = "Almacén Destino"
                LP.Col(vCAD, 0).Caracteres = 15
            Else
                LP.Col(vCAD, 0).Cabecera = ""
                LP.Col(vCAD, 0).Caracteres = 0
            End If

            If aAlf(2).Text = "*" Then
                LP.Col(vCRef, 0).Cabecera = "Referencia - Descripción"
                LP.Col(vCRef, 0).Caracteres = 30
            Else
                LP.Col(vCRef, 0).Cabecera = ""
                LP.Col(vCRef, 0).Caracteres = 0
            End If

            LP.Col(vCUni, 0).Cabecera = "Cantidad"
            LP.Col(vCUni, 0).Caracteres = 6
            LP.Col(vCUni, 0).Decimales = vDecimales.Unidades
            LP.Col(vCUni, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCUni, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vCKg, 0).Cabecera = ""
            LP.Col(vCKg, 0).Caracteres = 0
            LP.Col(vCKg, 0).Decimales = 0
            LP.Col(vCKg, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCKg, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            '--------------------------------------------------

            'Segunda cabecera
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha....: " & aFec(0).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha....: " & aFec(1).Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén Origen.: " & aAlf(0).Text & " - " & pnDesOrigen.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Almacén Destino: " & aAlf(1).Text & " - " & pnDesDestino.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Referencia.....: " & aAlf(2).Text & " - " & pnDesArticulo.Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "INFORME TRASPASOS ENTRE ALMACENES"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabecera()

            LP.Col(vCNum, 0).Detalle = vSQLLectura("Numero")
            LP.Col(vCFec, 0).Detalle = fnValidaFecha(vSQLLectura("Fecha"), SentidoFecha.F_Leer)
            LP.Col(vCOpe, 0).Detalle = lsTablas(iVen).Leer_Registro_Libre(lsTablas(iVen).Tabla, "nombre", "codigo='" & vSQLLectura("operario") & "'") 'nombre operario

            If aAlf(0).Text = "*" Then
                LP.Col(vCAO, 0).Detalle = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "nombre", "codigo='" & vSQLLectura("origen") & "'") 'almacen origen                
            End If

            If aAlf(1).Text = "*" Then
                LP.Col(vCAD, 0).Detalle = lsTablas(iAlm).Leer_Registro_Libre(lsTablas(iAlm).Tabla, "nombre", "codigo='" & vSQLLectura("Destino") & "'") 'almacen destino
            End If

            If aAlf(2).Text = "*" Then
                LP.Col(vCRef, 0).Detalle = vSQLLectura("referencia") & " - " & lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & vSQLLectura("referencia") & "'") 'descripcion                
            End If

            LP.Col(vCUni, 0).Detalle = vSQLLectura("unidades")
            vTotalUni = vTotalUni + vSQLLectura("unidades")

            LP.Col(vCKg, 0).Detalle = ""

            LP.ImprimeDetalle(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""

        Try

            vTotalUni = 0
            vTotalKg = 0

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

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
                vFiltroSQL = vFiltroSQL & " AND Origen='" & aAlf(0).Text & "'"
            End If

            If aAlf(1).Text <> "*" Then
                vFiltroSQL = vFiltroSQL & " AND Destino='" & aAlf(1).Text & "'"
            End If

            If aAlf(2).Text <> "*" Then
                vFiltroSQL = vFiltroSQL & " AND Referencia='" & aAlf(2).Text & "'"
            End If
            '--------------------------------------------------------------------------------------



            '=====================================================================================================
            ' Leer datos 
            '=====================================================================================================
            fnAbreTablaAux(iAux1, iTAl, Me.Name)

            'Crear SQL para la lectura
            vSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Fecha>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " AND Fecha<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar) & vFiltroSQL & " ORDER BY Fecha,Numero"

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
                LP.Totales.ColumnasTotal = "06"
                LP.Totales.Detalle = vTotalUni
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

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 8)

    End Sub

#End Region



End Class