Public Class frmInfConsultaFabricacion
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vCompara As String = "" 'para controlar el cambio        

    '=====================================================
    'columnas del informe
    '=====================================================
    Dim vCVacia As Short = 0 '
    Dim vCRef As Short = 1 'referencia
    Dim vCDes As Short = 2 'Descripcion
    Dim vCCan As Short = 3 'Cantidad
    '=====================================================

    '---- DATOS DE LA ORDEN ------------------------
    Private Structure strDatosOrden
        Dim NOrden As String
        Dim FechaOrden As String
        Dim Tipo As String  'Cliente / Stock
        Dim NombreCliente As String
        Dim NPedido As String
    End Structure
    Dim vDatosOrden As strDatosOrden
    '-----------------------------------------------

    '---- DATOS DE FABRICACION ---------------------
    Private Structure strFabricacion
        Dim FechaHora As String 'Fecha-Hora
        Dim Alimentacion As String 'operario
        Dim Llenado As String 'operario
        Dim Tester As String 'operario
        Dim Embalaje As String 'operario
    End Structure
    Dim vDatosFabricacion As strFabricacion
    '-----------------------------------------------

    '---- ESCANDALLO -------------------------------
    Private Structure strEscandallo
        Dim Referencia As String
        Dim Descripcion As String
        Dim Cantidad As Double
        Dim Tipo As String 'O=Opcional / A=Adicional
    End Structure
    Dim vEscandallo As New List(Of strEscandallo)
    '-----------------------------------------------

    '---- DATOS CARENADO ---------------------------
    Private Structure strCarenado
        Dim Referencia As String 'Ref. - Descripcion
        Dim NSerie As String
        Dim FechaHoraFab As String 'Fecha - Hora Fabricacion
        Dim FabricadoPor As String 'Cod.Operario - Nombre
        Dim NOF_Carenado As String 'Nº orden carenado
        Dim Escandallo As List(Of strEscandallo)
    End Structure
    Dim vDatosCarenado As strCarenado
    '-----------------------------------------------

    Private Structure strDatosVenta
        Dim NPedido As String 'nº pedido        
        Dim OperarioExp As String 'operario expedicion
        Dim NDocumento As String 'nº documento venta        
    End Structure
    Dim vDatosVenta As strDatosVenta

    Dim vRegNSerie As DataRow
    Dim vAñoOrden As String = ""
    Dim vInformeAutomatico As Boolean = False 'indica si se lanza automaticamente desde frmConsultaHistoricoOF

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

    Private Sub Me_aAlf_SicoText_Leave(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Leave

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'NSerie
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                '==========================================================================================================
                'LEER Nº DE SERIE
                '==========================================================================================================
                'Dim vTabla As String = ""
                Dim vSQLDesArticulo As String = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " where referencia=t.referencia),'<<NO ENCONTRADO>>') as Descripcion"

                Select Case aAlf(0).Text.PadRight(aAlf(0).MaxLength, "0").Substring(0, 4)
                    Case strTipoTag.Emisor
                        Dim vSQLNombreOpeAlu As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.OperarioAlu),'') as NombreOpeAlu" 'Nombre operario aluminio
                        Dim vSQLNombreOpeAli As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.OperarioAli),'') as NombreOpeAli" 'Nombre operario alimentación
                        Dim vSQLNombreOpeLle As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.OperarioLle),'') as NombreOpeLle" 'Nombre operario llenado
                        Dim vSQLNombreOpeTes As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.OperarioTes),'') as NombreOpeTes" 'Nombre operario tester
                        Dim vSQLNombreOpeEmb As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.OperarioEmb),'') as NombreOpeEmb" 'Nombre operario embalaje
                        Dim vSQLNombreOpeExp As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.OperarioExp),'') as NombreOpeExp" 'Nombre operario expedición

                        vSQL = "SELECT " & vSQLNombreOpeAlu & "," & vSQLNombreOpeAli & "," & vSQLNombreOpeLle & "," & vSQLNombreOpeTes & "," & vSQLNombreOpeEmb & "," & vSQLNombreOpeExp & "," & vSQLDesArticulo & ", * FROM " & lsTablas(iEmi).Tabla_Parseada & " t WHERE NSerie='" & aAlf(0).Text & "'"
                        pnReferencia.Tag = strTipoTag.Emisor

                    Case strTipoTag.Carenado
                        Dim vSQLNombreOpe As String = "isnull((SELECT nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=t.Operario),'') as NombreOpe" 'Nombre operario expedición
                        vSQL = "SELECT " & vSQLNombreOpe & "," & vSQLDesArticulo & ", * FROM " & lsTablas(iCar).Tabla_Parseada & " t WHERE NSerie='" & aAlf(0).Text & "'"
                        pnReferencia.Tag = strTipoTag.Carenado

                    Case Else
                        pnReferencia.Tag = ""
                        MsgBox("Nº de Serie incorrecto." & vbCrLf & vbCrLf & "Tipos de Nº de serie admitidos:" & vbCrLf & "    - " & strTipoTag.Emisor & vbCrLf & "    - " & strTipoTag.Carenado, MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                End Select



                Try

                    vRegNSerie = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vRegNSerie) = True Then
                        MsgBox("Nº de serie '" & aAlf(0).Text & "' no encontrado.", MsgBoxStyle.Information)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    pnReferencia.Text = vRegNSerie("Referencia")
                    pnDesArticulo.Text = vRegNSerie("Descripcion")

                    '---- DATOS DE VENTA --------------------------
                    vDatosVenta.NPedido = ""
                    If vRegNSerie("NPedido") <> "" Then
                        vDatosVenta.NPedido = vRegNSerie("NPedido").ToString.Substring(0, 4) & "-" & vRegNSerie("NPedido").ToString.Substring(4, 3) & "-" & vRegNSerie("NPedido").ToString.Substring(7)
                    End If

                    vDatosVenta.OperarioExp = ""
                    If vRegNSerie("OperarioExp").ToString <> "" Then
                        vDatosVenta.OperarioExp = vRegNSerie("OperarioExp") & " - " & vRegNSerie("NombreOpeExp")
                    End If

                    vDatosVenta.NDocumento = ""
                    If vRegNSerie("NDocumento") <> "" Then
                        vDatosVenta.NDocumento = vRegNSerie("NDocumento").ToString.Substring(0, 4) & "/" & vRegNSerie("NDocumento").ToString.Substring(4, 1) & "-" & vRegNSerie("NDocumento").ToString.Substring(5, 3) & "-" & vRegNSerie("NDocumento").ToString.Substring(9)
                    End If
                    '----------------------------------------------

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
                End Try
                '==========================================================================================================

        End Select

    End Sub

#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Select Case vIndice
            Case 0 'impresora
                LP.Pantalla = False

            Case 1 'pantalla
                LP.Pantalla = True

            Case 2 ' Fin                
                Me.Close()
                Exit Sub
        End Select

        sbLectura()

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------            

            sbInicializacionListado(LP)

            If fnAbrirTablas() = False Then vSalir = True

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

        '===============================================
        'COMPROBAR ACCESO DESDE HISTORICO DE ORDENES DE FABRICACION
        '(Para lanzar el informe automáticamente)
        '===============================================
        If vTraspasa <> "" Then
            vInformeAutomatico = True
            aAlf(0).Text = vTraspasa
            vTraspasa = ""
            btnOpciones_01.Focus()

            LP.Pantalla = True
            sbLectura()
        End If
        '===============================================

    End Sub

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado

        If vInformeAutomatico = True Then
            Close()
        Else
            aAlf(0).Focus()
        End If

    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado        
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(1, 13) = True Then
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



    '=========================================================================================================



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

            LP.MaximoNumeroColumnas = 4
            LP.Columnas(0) = 4



            '---- Cargo los textos ----------------------------
            LP.Col(vCVacia, 0).Cabecera = ""
            LP.Col(vCVacia, 0).Caracteres = 10

            LP.Col(vCRef, 0).Cabecera = ""
            LP.Col(vCRef, 0).Caracteres = 20

            LP.Col(vCDes, 0).Cabecera = ""
            LP.Col(vCDes, 0).Caracteres = 50

            LP.Col(vCCan, 0).Cabecera = ""
            LP.Col(vCCan, 0).Caracteres = 8
            LP.Col(vCCan, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCCan, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            '--------------------------------------------------



            '---- Establecer tipo de letra a cada columna de Detalle ----
            Dim vEstilo As New FontStyle

            For c As Integer = 0 To LP.Columnas(0) - 1
                LP.Col(c, 0).FuenteCabecera = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold) 'Cabecera en Negrita

                vEstilo = FontStyle.Regular

                If LP.FuentePantalla.Bold Then vEstilo = vEstilo + FontStyle.Bold
                If LP.FuentePantalla.Italic Then vEstilo = vEstilo + FontStyle.Italic

                LP.Col(c, 0).Fuente = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, vEstilo)
            Next c
            '------------------------------------------------------------



            'Segunda cabecera
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Nº de Serie: " & aAlf(0).Text, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Referencia.: " & pnReferencia.Text, "0000000000", "", "10SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, " Descripción: " & pnDesArticulo.Text, "0000000000", "", "10SNN")

            LP.Titulo = "CONSULTA DE FABRICACION"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle()
        Dim vTipoEsc As String = "" 'Tipo Escandallo

        Application.DoEvents()

        Try

            If LP.HojasTotales = 0 Then sbCabecera()



            '=============================================================================================
            'DATOS DE LA ORDEN
            '=============================================================================================
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "DATOS DE LA ORDEN", "0000000000", "", "12SNN", 0, True)
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Nº de Orden: " & vDatosOrden.NOrden, "0000000000", "", "10NNN")
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Fecha Orden: " & vDatosOrden.FechaOrden, "0000000000", "", "10NNN")

            Select Case vDatosOrden.Tipo
                Case strTiposOF.Cliente
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Tipo.......: Cliente", "0000000000", "", "10NNN")
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "                " & vDatosOrden.NombreCliente, "0000000000", "", "10NNN")
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "                " & vDatosOrden.NPedido, "0000000000", "", "10NNN")

                Case strTiposOF.Stock
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Tipo.......: Stock", "0000000000", "", "10NNN")

                Case Else 'P=Entrada por compra
                    LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Tipo.......: Entrada por compra", "0000000000", "", "10NNN")
            End Select

            LP.ImprimeDetalle(0)
            '=============================================================================================



            '=============================================================================================
            'DATOS DE FABRICACION
            '=============================================================================================
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "DATOS DE FABRICACION", "0000000000", "", "12SNN", 0, True)
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Fecha / Hora: " & vDatosFabricacion.FechaHora, "0000000000", "", "10NNN")

            If pnReferencia.Tag = strTipoTag.Emisor Then
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Alimentación: " & vDatosFabricacion.Alimentacion, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Llenado.....: " & vDatosFabricacion.Llenado, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Tester......: " & vDatosFabricacion.Tester, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Embalaje....: " & vDatosFabricacion.Embalaje, "0000000000", "", "10NNN")
            Else
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Operario....: " & vDatosFabricacion.Alimentacion, "0000000000", "", "10NNN")
            End If

            LP.ImprimeDetalle(0)
            '=============================================================================================



            '=============================================================================================
            'ESCANDALLO
            '=============================================================================================
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "ESCANDALLO", "0000000000", "", "12SNN", 0, True)

            LP.Col(vCVacia, 0).Detalle = ""
            LP.Col(vCRef, 0).Detalle = "Referencia"
            LP.Col(vCDes, 0).Detalle = "Descripción"
            LP.Col(vCCan, 0).Detalle = "Cantidad"
            LP.ImprimeDetalle(0)

            LP.ImprimeLinea()

            vTipoEsc = ""

            If IsNothing(vEscandallo) = False Then
                For e As Short = 0 To vEscandallo.Count - 1
                    LP.Col(vCVacia, 0).Detalle = ""

                    If vTipoEsc <> vEscandallo(e).Tipo Then
                        Select Case vEscandallo(e).Tipo
                            Case "O" 'opcional
                                LP.Col(vCVacia, 0).Detalle = "OPCIONALES"
                                vTipoEsc = "O"

                            Case "A" 'adicional
                                LP.Col(vCVacia, 0).Detalle = "ADICIONALES"
                                vTipoEsc = "A"
                        End Select
                    End If

                    LP.Col(vCRef, 0).Detalle = vEscandallo(e).Referencia
                    LP.Col(vCDes, 0).Detalle = vEscandallo(e).Descripcion
                    LP.Col(vCCan, 0).Detalle = Format(vEscandallo(e).Cantidad, "0" & IIf(vDecimales.Unidades = 0, "", "." & StrDup(vDecimales.Unidades, "0")))

                    LP.ImprimeDetalle(0)
                Next
            End If
            '=============================================================================================



            '=============================================================================================
            'CARENADO
            '=============================================================================================
            If pnReferencia.Tag = strTipoTag.Emisor Then
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "CARENADO", "0000000000", "", "12SNN", 0, True)
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Referencia...: " & vDatosCarenado.Referencia, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Nº de Serie..: " & vDatosCarenado.NSerie, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Nº de Orden..: " & vDatosCarenado.NOF_Carenado, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Fabricado por: " & vDatosCarenado.FabricadoPor, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Fecha - Hora.: " & vDatosCarenado.FechaHoraFab, "0000000000", "", "10NNN")

                LP.Col(vCVacia, 0).Detalle = ""
                LP.Col(vCRef, 0).Detalle = ""
                LP.Col(vCDes, 0).Detalle = ""
                LP.Col(vCCan, 0).Detalle = ""

                LP.ImprimeDetalle(0)

                LP.Col(vCVacia, 0).Detalle = ""
                LP.Col(vCRef, 0).Detalle = "Referencia"
                LP.Col(vCDes, 0).Detalle = "Descripción"
                LP.Col(vCCan, 0).Detalle = "Cantidad"

                LP.ImprimeDetalle(0)
                LP.ImprimeLinea()

                '---- Escandallo del carenado ----------
                vTipoEsc = ""

                If IsNothing(vDatosCarenado.Escandallo) = False Then
                    For e As Short = 0 To vDatosCarenado.Escandallo.Count - 1
                        LP.Col(vCVacia, 0).Detalle = ""

                        If vTipoEsc <> vDatosCarenado.Escandallo(e).Tipo Then
                            Select Case vDatosCarenado.Escandallo(e).Tipo
                                Case "O" 'opcional
                                    LP.Col(vCVacia, 0).Detalle = "OPCIONALES"
                                    vTipoEsc = "O"

                                Case "A" 'adicional
                                    LP.Col(vCVacia, 0).Detalle = "ADICIONALES"
                                    vTipoEsc = "A"
                            End Select
                        End If

                        LP.Col(vCRef, 0).Detalle = vDatosCarenado.Escandallo(e).Referencia
                        LP.Col(vCDes, 0).Detalle = vDatosCarenado.Escandallo(e).Descripcion
                        LP.Col(vCCan, 0).Detalle = Format(vDatosCarenado.Escandallo(e).Cantidad, "0" & IIf(vDecimales.Unidades = 0, "", "." & StrDup(vDecimales.Unidades, "0")))

                        LP.ImprimeDetalle(0)
                    Next
                End If
            End If
            '=============================================================================================



            '=============================================================================================
            'DATOS DE VENTA
            '=============================================================================================
            If pnReferencia.Tag = strTipoTag.Emisor Or (pnReferencia.Tag = strTipoTag.Carenado And vDatosVenta.NPedido <> "") Then
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, "DATOS DE VENTA", "0000000000", "", "12SNN", 0, True)
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Nº Pedido............: " & vDatosVenta.NPedido, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Operario Expedición..: " & vDatosVenta.OperarioExp, "0000000000", "", "10NNN")
                LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoTexto, " - Nº Documento Venta...: " & vDatosVenta.NDocumento, "0000000000", "", "10NNN")

                LP.Col(vCVacia, 0).Detalle = ""
                LP.Col(vCRef, 0).Detalle = ""
                LP.Col(vCDes, 0).Detalle = ""
                LP.Col(vCCan, 0).Detalle = ""

                LP.ImprimeDetalle(0)
            End If
            '=============================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLectura()
        Dim vSQL As String = ""
        Dim vFiltroSQL As String = ""
        Dim vReg As DataRow
        Dim vTablaLectura As String = ""

        If IsNothing(vRegNSerie) = True Then Exit Sub

        Try

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If



            '==========================================================================================================
            'LEER DATOS DE LA ORDEN
            '==========================================================================================================
            With vDatosOrden
                .NOrden = vRegNSerie("NumeroOF")
                vAñoOrden = "20" & .NOrden.Substring(1, 2)
                .Tipo = .NOrden.Substring(0, 1)
                .FechaOrden = ""
                .NombreCliente = ""
                .NPedido = ""
            End With

            If vDatosOrden.Tipo <> strTiposOF.Cliente And vDatosOrden.Tipo <> strTiposOF.Stock Then
                'NO ES FABRICADO (ALTA DESDE REPARACIONES / ENTRADA POR COMPRAS)

            Else 'BUSCAR DATOS DE LA ORDEN
                vTablaLectura = "[" & vCodEmpre & vAñoOrden & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"

                vSQL = "SELECT NombreCliente,NPedido,FechaOF,HoraOF FROM " & vTablaLectura & " where NumeroOF='" & vDatosOrden.NOrden & "'"
                vReg = lsTablas(iCOF).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    vDatosOrden.FechaOrden = fnValidaFecha(vReg("FechaOF"), SentidoFecha.F_Leer) & " - " & vReg("HoraOF")
                    If vDatosOrden.Tipo = strTiposOF.Cliente Then
                        vDatosOrden.NombreCliente = vReg("NombreCliente")
                        vDatosOrden.NPedido = vReg("NPedido")
                    End If
                End If

                '---- Si no se encuentra la orden, buscar el año anterior -------------
                vAñoOrden = vAñoOrden - 1
                vTablaLectura = "[" & vCodEmpre & vAñoOrden & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"
                vSQL = "SELECT NombreCliente,NPedido,FechaOF,HoraOF FROM " & vTablaLectura & " where NumeroOF='" & vDatosOrden.NOrden & "'"
                vReg = lsTablas(iCOF).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    vDatosOrden.FechaOrden = fnValidaFecha(vReg("FechaOF"), SentidoFecha.F_Leer) & " - " & vReg("HoraOF")
                    If vDatosOrden.Tipo = strTiposOF.Cliente Then
                        vDatosOrden.NombreCliente = vReg("NombreCliente")
                        vDatosOrden.NPedido = vReg("NPedido")
                    End If
                End If
                '-----------------------------------------------------------------------
            End If
            '==========================================================================================================



            '==========================================================================================================
            'DATOS DE FABRICACION
            '==========================================================================================================
            With vDatosFabricacion
                .FechaHora = ""
                .Alimentacion = ""
                .Llenado = ""
                .Tester = ""
                .Embalaje = ""

                Select Case pnReferencia.Tag
                    Case strTipoTag.Emisor
                        .FechaHora = fnValidaFecha(vRegNSerie("Fecha_Fab"), SentidoFecha.F_Leer) & " - " & vRegNSerie("Hora_Fab")
                        .Alimentacion = vRegNSerie("OperarioAli") & " - " & vRegNSerie("NombreOpeAli")
                        .Llenado = vRegNSerie("OperarioLle") & " - " & vRegNSerie("NombreOpeLle")
                        .Tester = vRegNSerie("OperarioTes") & " - " & vRegNSerie("NombreOpeTes")
                        .Embalaje = vRegNSerie("OperarioEmb") & " - " & vRegNSerie("NombreOpeEmb")

                    Case strTipoTag.Carenado
                        .FechaHora = fnValidaFecha(vRegNSerie("FechaFabricacion"), SentidoFecha.F_Leer) & " - " & vRegNSerie("HoraFabricacion")
                        .Alimentacion = vRegNSerie("Operario") & " - " & vRegNSerie("NombreOpe")
                End Select
            End With
            '==========================================================================================================



            '==========================================================================================================
            'ESCANDALLO
            '==========================================================================================================            
            Try
                Dim vEsc As New strEscandallo
                Dim vSQLDes As String = "isnull((select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.referencia),'') as Descripcion"

                vEscandallo.Clear()

                fnAbreTablaAux(iAux1, iEOF, Name)
                vSQL = "select *," & vSQLDes & " from [" & vCodEmpre & vAñoOrden & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] e where NumeroOF='" & vDatosOrden.NOrden & "' order by tipo"
                lsTablas(iAux1).Lector_Cargar(vSQL)
                If IsNothing(lsTablas(iAux1).Lector) = False Then
                    Do Until lsTablas(iAux1).Lector.Read = False
                        vEsc.Referencia = lsTablas(iAux1).Lector("referencia")
                        vEsc.Descripcion = lsTablas(iAux1).Lector("descripcion")
                        vEsc.Cantidad = lsTablas(iAux1).Lector("cantidadUnidad")
                        vEsc.Tipo = lsTablas(iAux1).Lector("tipo")
                        vEscandallo.Add(vEsc)
                    Loop
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Lectura de Escandallo_OF][vSQL=" & vSQL & "] - " & ex.ToString)
            End Try

            lsTablas(iAux1).Lector_Cerrar()
            '==========================================================================================================



            '==========================================================================================================
            'CARENADO
            '==========================================================================================================
            If pnReferencia.Tag = strTipoTag.Emisor Then
                Dim vSQLDesCarenado As String = "(select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=c.referencia) as Descripcion"
                Dim vSQLOpeCarenado As String = "(select Nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=c.operario) as NombreOperario"

                Try
                    vSQL = "select *," & vSQLDesCarenado & "," & vSQLOpeCarenado & " FROM " & lsTablas(iCar).Tabla_Parseada & " c where NSerie='" & vRegNSerie("NSerie_Carenado") & "'"
                    vReg = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = False Then
                        vDatosCarenado.Referencia = vReg("referencia") & " - " & vReg("descripcion")
                        vDatosCarenado.NSerie = vReg("NSerie")
                        vDatosCarenado.NOF_Carenado = vReg("NumeroOF")
                        vDatosCarenado.FechaHoraFab = fnValidaFecha(vReg("FechaFabricacion"), SentidoFecha.F_Leer) & " - " & vReg("HoraFabricacion")
                        vDatosCarenado.FabricadoPor = vReg("operario") & " - " & vReg("NombreOperario")

                        '---- ESCANDALLO DEL CARENADO -------------------
                        Try
                            Dim vEsc As New strEscandallo
                            Dim vSQLDes As String = "(select descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=e.referencia) as Descripcion"

                            vDatosCarenado.Escandallo = New List(Of strEscandallo)
                            vDatosCarenado.Escandallo.Clear()

                            fnAbreTablaAux(iAux1, iEOF, Name)

                            If (vReg("NumeroOF") & "--").ToString.Substring(0, 1) = strTiposOF.Cliente Or (vReg("NumeroOF") & "--").ToString.Substring(0, 1) = strTiposOF.Stock Then
                                vAñoOrden = "20" & vReg("NumeroOF").ToString.Substring(1, 2)
                                vSQL = "select *," & vSQLDes & " from [" & vCodEmpre & vAñoOrden & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] e where NumeroOF='" & vReg("NumeroOF") & "' order by tipo"
                                lsTablas(iAux1).Lector_Cargar(vSQL)
                                If IsNothing(lsTablas(iAux1).Lector) = False Then
                                    Do Until lsTablas(iAux1).Lector.Read = False
                                        vEsc.Referencia = lsTablas(iAux1).Lector("referencia")
                                        vEsc.Descripcion = lsTablas(iAux1).Lector("descripcion")
                                        vEsc.Cantidad = lsTablas(iAux1).Lector("cantidadUnidad")
                                        vEsc.Tipo = lsTablas(iAux1).Lector("tipo")
                                        vDatosCarenado.Escandallo.Add(vEsc)
                                    Loop
                                Else
                                    '---- Buscar la orden en año anterior -------------
                                    vAñoOrden = vAñoOrden - 1
                                    vSQL = "select *," & vSQLDes & " from [" & vCodEmpre & vAñoOrden & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] e where NumeroOF='" & vReg("NumeroOF") & "' order by tipo"
                                    lsTablas(iAux1).Lector_Cargar(vSQL)
                                    If IsNothing(lsTablas(iAux1).Lector) = False Then
                                        Do Until lsTablas(iAux1).Lector.Read = False
                                            vEsc.Referencia = lsTablas(iAux1).Lector("referencia")
                                            vEsc.Descripcion = lsTablas(iAux1).Lector("descripcion")
                                            vEsc.Cantidad = lsTablas(iAux1).Lector("cantidadUnidad")
                                            vEsc.Tipo = lsTablas(iAux1).Lector("tipo")
                                            vDatosCarenado.Escandallo.Add(vEsc)
                                        Loop
                                    End If
                                    '--------------------------------------------------
                                End If
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Lectura de Escandallo del carenado][vSQL=" & vSQL & "] - " & ex.ToString)
                        End Try

                        lsTablas(iAux1).Lector_Cerrar()
                        '------------------------------------------------
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Lectura de CARENADO][vSQL=" & vSQL & "] - " & ex.ToString)
                End Try
            End If
            '==========================================================================================================



            sbDetalle()

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub


#End Region



End Class