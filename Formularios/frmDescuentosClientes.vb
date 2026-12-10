Public Class frmDescuentosClientes
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim vNMenu As Short = 1
    Dim vAMenu As Short = 7
    Dim peF2Art As ePermisosEspeciales
    Dim peF2Cli As ePermisosEspeciales
    Dim peF2Pro As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    Dim vCancela_Impresion As Boolean
    Dim vSQL As SqlClient.SqlDataReader

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Private vIndice As Short

    '---- Controles para Grid Cliente Articulo ----------------------------------
    Dim aAlfGCA As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumGCA As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnGCA As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '----------------------------------------------------------------------------

    '---- Controles para Grid Familia Cliente ----------------------------------
    Dim aAlfGFC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    Dim aNumGFC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)
    Dim aBtnGFC As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
    '----------------------------------------------------------------------------

    '---- Controles para Grid Cliente Proveedor ----------------------------------
    '----------------------------------------------------------------------------
    '================================================

    '================================================
    'Declaraciones para Grid de 'Cliente Articulo'
    '================================================    
    Dim CGridCA As New SicoClasesNET2013.clsGrid()
    Dim vCRefCA As Integer = 0 'Columna Referencia
    Dim vCDesfCA As Integer = 1 'Columna Referencia
    Dim vCDtoCA As Integer = 2 'Columna Dto
    Dim vCDto2CA As Integer = 3 'Columna Dto2
    Dim vCDto3CA As Integer = 4 'Columna Dto3
    Dim vCPreCA As Integer = 5 'Columna Precio
    Dim vCIdCA As Integer = 6  'Columna Id
    '================================================

    '================================================
    'Declaraciones para Grid de 'Familia Cliente'
    '================================================    
    Dim CGridFC As New SicoClasesNET2013.clsGrid()
    Dim vCFamFC As Integer = 0 'Columna Familia
    Dim vCdesFC As Integer = 1 'Columna Familia
    Dim vCDtoFC As Integer = 2 'Columna Dto
    Dim vCDto2FC As Integer = 3 'Columna Dto
    Dim vCDto3FC As Integer = 4 'Columna Dto
    Dim vCPreFC As Integer = 5 'Columna Precio
    Dim vCIdFC As Integer = 6  'Columna Id
    '================================================

    '==========================================================
    'Indices para las columnas del informe Cliente y Articulo
    '==========================================================
    Dim vColCodCA As Integer = 0 'codigo
    Dim vColDesCA As Integer = 1 'Descripcion
    Dim vColDtoCA As Integer = 2 '%Dto
    Dim vColDto2CA As Integer = 3 '%Dto2
    Dim vColDto3CA As Integer = 4 '%Dto3
    Dim vColNetCA As Integer = 5  'Neto
    '==========================================================

    '==========================================================
    'Indices para las columnas del informe Familia y Cliente
    '==========================================================
    Dim vColCodFC As Integer = 0 'codigo
    Dim vColDesFC As Integer = 1 'Descripcion
    Dim vColDtoFC As Integer = 2 '%Dto
    Dim vColDto2FC As Integer = 3 '%Dto
    Dim vColDto3FC As Integer = 4 '%Dto
    Dim vColNetFC As Integer = 5  'Neto
    '==========================================================

    '==========================================================
    'Indices para las columnas del informe Cliente y Proveedor
    '==========================================================
    Dim vColCodCP As Integer = 0 'codigo
    Dim vColDesCP As Integer = 1 'Descripcion
    Dim vColDtoCP As Integer = 2 '%Dto
    Dim vColNetCP As Integer = 3  'Neto
    '==========================================================

#End Region


    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        aAlfGCA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGCA", Me)
        For Each AlfGCA As SicontrolesWindowsNET.Texto.SicoText In aAlfGCA
            AddHandler AlfGCA.SicoText_OnLostFocus, AddressOf Me.aAlfGCA_OnLostFocus
            AddHandler AlfGCA.Boton_OnClick, AddressOf Me.aAlfGCA_Boton_OnClick
            AddHandler AlfGCA.SicoText_OnGotFocus, AddressOf Me.aAlfGCA_GotFocus
            AddHandler AlfGCA.SicoText_KeyDown, AddressOf Me.aAlfGCA_KeyDown
        Next

        aAlfGFC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGFC", Me)
        For Each AlfGFC As SicontrolesWindowsNET.Texto.SicoText In aAlfGFC
            AddHandler AlfGFC.SicoText_OnLostFocus, AddressOf Me.aAlfGFC_OnLostFocus
            AddHandler AlfGFC.Boton_OnClick, AddressOf Me.aAlfGFC_Boton_OnClick
            AddHandler AlfGFC.SicoText_OnGotFocus, AddressOf Me.aAlfGFC_GotFocus
            AddHandler AlfGFC.KeyDown, AddressOf Me.aAlfGFC_KeyDown
        Next


        aNumGCA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGCA", Me)
        For Each NumGCA As SicontrolesWindowsNET.Texto.SicoNum In aNumGCA
            AddHandler NumGCA.KeyDown, AddressOf Me.aNumGCA_KeyDown
        Next

        aNumGFC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoNum)("NumGFC", Me)
        For Each NumGFC As SicontrolesWindowsNET.Texto.SicoNum In aNumGFC
            AddHandler NumGFC.KeyDown, AddressOf Me.aNumGFC_KeyDown
        Next


        aBtnGCA = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGCA", Me)
        For Each BtnGCA As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGCA
            AddHandler BtnGCA.SICOBoton_OnClick, AddressOf Me.BtnGCA_Click
        Next

        aBtnGFC = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGFC", Me)
        For Each BtnGFC As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGFC
            AddHandler BtnGFC.SICOBoton_OnClick, AddressOf Me.BtnGFC_Click
        Next


    End Sub

    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()

        For Each AlfGCA As SicontrolesWindowsNET.Texto.SicoText In aAlfGCA
            RemoveHandler AlfGCA.SicoText_OnLostFocus, AddressOf Me.aAlfGCA_OnLostFocus
            RemoveHandler AlfGCA.KeyDown, AddressOf Me.aAlfGCA_KeyDown
            RemoveHandler AlfGCA.Boton_OnClick, AddressOf Me.aAlfGCA_Boton_OnClick
            RemoveHandler AlfGCA.SicoText_OnGotFocus, AddressOf Me.aAlfGCA_GotFocus
            RemoveHandler AlfGCA.SicoText_KeyDown, AddressOf Me.aAlfGCA_KeyDown
        Next

        For Each AlfGFC As SicontrolesWindowsNET.Texto.SicoText In aAlfGFC
            RemoveHandler AlfGFC.SicoText_OnLostFocus, AddressOf Me.aAlfGFC_OnLostFocus
            RemoveHandler AlfGFC.KeyDown, AddressOf Me.aAlfGFC_KeyDown
            RemoveHandler AlfGFC.Boton_OnClick, AddressOf Me.aAlfGFC_Boton_OnClick
            RemoveHandler AlfGFC.SicoText_OnGotFocus, AddressOf Me.aAlfGFC_GotFocus
        Next

        For Each NumGCA As SicontrolesWindowsNET.Texto.SicoNum In aNumGCA
            RemoveHandler NumGCA.KeyDown, AddressOf Me.aNumGCA_KeyDown
        Next

        For Each NumGFC As SicontrolesWindowsNET.Texto.SicoNum In aNumGFC
            RemoveHandler NumGFC.KeyDown, AddressOf Me.aNumGFC_KeyDown
        Next

        For Each BtnGCA As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGCA
            RemoveHandler BtnGCA.SICOBoton_OnClick, AddressOf Me.BtnGCA_Click
        Next


    End Sub

#End Region


#Region "Alf"

    Private Sub Me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
                    aAlf(vIndice).Text = ""
                    pnDesCliente.Text = ""
                    CGridCA.Borra_Grid()


                Case 1 'Cliente
                    aAlf(vIndice).Text = ""
                    aAlf(vIndice + 1).Text = ""
                    Descli.Text = "(*****) - Todos los Clientes"
                    Despro.Text = "(******) - Todos los Proveedores"
                    CGridFC.Borra_Grid()

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'cliente Articulo               

                If aAlf(vIndice).FocoSiguiente <> aAlfGCA(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesCliente.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iCli).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If

                sbLeer_DtoClienteArticulo()

            Case 1 'cliente
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text <> "*****" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    Descli.Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iCli).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        Descli.Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                Else
                    Descli.Text = "(*****) - Todos los Clientes"
                End If

            Case 2 'Proveedor
                If aAlf(vIndice).FocoSiguiente <> aAlfGFC(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text <> "*****" Then
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                    Despro.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                    If lsTablas(iPro).Status = 4 Then
                        aAlf(vIndice).Text = ""
                        aAlf(vIndice).Focus() : Exit Sub
                    End If
                Else
                    Despro.Text = "(******) - Todos los Proveedores"
                End If

                sbLeer_DtoFamiliaCliente()

        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0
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
                        aAlfGCA(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 1 'Cliente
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



                Case 2 'Proveedor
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
                        aAlfGFC(0).Focus()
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

        vIndice = oBotonera.SelectedIndex

        Select Case vIndice
            Case 0 ' Copia Precios a otros clientes
                Cursor = Cursors.WaitCursor
                If Tab.SelectedIndex = 0 Then
                    If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub
                Else
                    If aAlf(1).Text = "" Then aAlf(1).Focus() : Exit Sub
                    If aAlf(2).Text = "" Then aAlf(2).Focus() : Exit Sub
                End If

                If Tab.SelectedIndex = 0 Then
                    vTraspasa = aAlf(0).Text
                    vCopiaDtosFam = False
                Else
                    vTraspasa = aAlf(1).Text
                    vTraspasa1 = aAlf(2).Text
                    vCopiaDtosFam = True
                End If
                AbreForm(New frmCopiadtos, True)

                frmCopiadtos.Dispose()
                Cursor = Cursors.Default
                vTraspasa = ""
                vTraspasa1 = ""
                If Tab.SelectedIndex = 0 Then
                    aAlf(0).Focus()
                Else
                    aAlf(1).Focus()
                End If

            Case 1 ' Variación de Precios

                Cursor = Cursors.WaitCursor

                vTraspasa2 = "Dtos"
                AbreForm(New frmVariacionPrecios, True)

                frmVariacionPrecios.Dispose()
                Cursor = Cursors.Default
                vTraspasa2 = ""
                aAlf(0).Focus()


            Case 2 'Imprimir
                LP.Pantalla = False

                Select Case Tab.SelectedIndex
                    Case 0 'Cliente articulo
                        sbLecturaCA()

                    Case 1 'Familia cliente
                        sbLecturaFC()

                End Select



            Case 3 'Borrar
                Select Case Tab.SelectedIndex
                    Case 0 'Cliente Articulo
                        If aAlf(0).Text <> "" Then
                            '---- Comprobar si hay líneas --------------
                            If svCA.Maximum > 1 Then
                                If MsgBox("¿Eliminar todos los descuentos del cliente seleccionado?" & vbCrLf & vbCrLf & "'" & pnDesCliente.Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                                    lsTablas(iDtCliArt).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDtCliArt).Tabla_Parseada & " WHERE Cliente='" & aAlf(0).Text & "'")
                                    CGridCA.Borra_Grid()
                                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDtCliArt).Tabla & " eliminado.", vCodOper, "[Cliente=" & aAlf(0).Text & "]")
                                    aAlf(0).Text = "" : pnDesCliente.Text = ""
                                End If
                            End If
                            '-------------------------------------------
                        End If
                        aAlf(0).Focus()
                        Exit Sub



                    Case 1 'Familia Cliente
                        If aAlf(1).Text <> "" Then
                            '---- Comprobar si hay líneas --------------
                            If svFC.Maximum > 1 Then
                                If MsgBox("¿Eliminar todos los descuentos de la familia seleccionada?" & vbCrLf & vbCrLf & "'" & Descli.Text & "'", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                                    lsTablas(iDtFaCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDtFaCli).Tabla_Parseada & " WHERE Cliente='" & aAlf(1).Text & "' and Proveedor='" & aAlf(2).Text & "'")
                                    CGridFC.Borra_Grid()
                                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDtFaCli).Tabla & " eliminado.", vCodOper, "[Cliente" & aAlf(1).Text & "]")
                                    aAlf(1).Text = "" : aAlf(2).Text = ""
                                    Descli.Text = "" : Despro.Text = ""
                                End If
                            End If
                            '-------------------------------------------
                        End If

                        aAlf(1).Focus()
                        Exit Sub

                End Select

            Case 4 ' Fin                
                Me.Close()
                Exit Sub
        End Select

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

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            sbMirarPermisosEspeciales() 'LOPD

            sbInicializacionListado(LP)
            LP.MuestraCero = False
            If fnAbrirTablas() = False Then vSalir = True

            Despro.Text = "(*****) - Todos los Proveedores"

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGrid_ClienteArticulo()
        sbConfiguraTitulosGrid_FamiliaCliente()

        Cursor = Cursors.Default

    End Sub

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGridCA = Nothing
            CGridFC = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Grid Cliente Articulo (Todos los eventos de los controles relacionados con la Grid)"


    Private Sub aAlfGCA_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGCA.Index(sender)
        aAlfGCA(vIndice).SelectionStart_Texto = 0

        Try
            Select Case vIndice
                Case 0 'Ref

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGCA_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            vIndice = aAlfGCA.Index(sender)

            Select Case vIndice
                Case 0 'referencia                    
                    If aAlfGCA(vIndice).FocoSiguiente <> aNumGCA(0).hWnd Then Exit Sub
                    If aAlfGCA(vIndice).Text = "" Then aAlfGCA(vIndice).Focus() : Exit Sub
                    '=========================================================================================
                    'COMPROBAR SI YA ESTA CARGADA LA REFERENCIA
                    '=========================================================================================
                    For i As Integer = 1 To svCA.Maximum
                        If CGridCA.Text(i, vCRefCA).ToString.ToUpper = aAlfGCA(0).Text.ToUpper Then
                            If i <> svCA.Value Then
                                svCA.Value = i
                                MsgBox("La Referencia ya Existe.", MsgBoxStyle.Exclamation)
                                aAlfGCA(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next
                    '=========================================================================================

                    aAlfGCA(1).Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlfGCA(vIndice).Text & "'")
                    If lsTablas(iArt).Status = 4 Then
                        aAlfGCA(vIndice).Text = ""
                        aAlfGCA(vIndice + 1).Text = ""
                        aAlfGCA(vIndice).Focus() : Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGCA_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGCA.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridCA.PrimerText Then CGridCA.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridCA.PrimerText Then CGridCA.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridCA.PrimerText Then svCA.Value = svCA.Maximum

                Case 36 'Inicio
                    If vIndice = CGridCA.PrimerText Then svCA.Value = 1

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGCA_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGCA.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Referencia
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
                        aAlfGCA(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNumGCA(0).Focus()
                    Else
                        aAlfGCA(vIndice).Focus()
                    End If
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGCA_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        vIndice = aNumGCA.Index(sender)
    End Sub

    Private Sub BtnGCA_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGCA.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svCA.Value = 1

                Case 1 'fin
                    svCA.Value = svCA.Maximum

                Case 2 'RePag                
                    CGridCA.LineaAtras()

                Case 3 'AvPag
                    CGridCA.LineaAlante()

                Case 4 'Insert
                    CGridCA.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGCA(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iDtCliArt).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDtCliArt).Tabla_Parseada & " WHERE Id=" & SDbl(CGridCA.Text(svCA.Value, vCIdCA))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDtCliArt).Tabla & " eliminado.", vCodOper, "[Cliente=" & aAlf(0).Text & "][Referencia=" & aAlfGCA(0).Text & "]")
                        CGridCA.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    aAlf(0).Focus() : Exit Sub
            End Select

            aAlfGCA(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGCA_Enter(sender As Object, e As System.EventArgs) Handles FocoGCA.Enter

        If aAlfGCA(0).Text = "" Then aAlfGCA(0).Focus() : Exit Sub

        '=========================================================================================
        'COMPROBAR DATOS OBLIGATORIOS
        '=========================================================================================
        'Comprobar Cliente
        If aAlf(0).Text = "" Then
            MsgBox("Introducir 'Cliente'.", MsgBoxStyle.Exclamation)
            aAlf(0).Focus()
            Exit Sub
        End If


        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGCA(0).Focus()
            Exit Sub
        End If



        Try
            CGridCA.BotonGrabarLinea()

            fnGrabarLineaCA()

            aAlfGCA(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridClienteArticulo_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridCA.AfterRowColChange

        Try
            CGridCA.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridClienteArticulo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridCA.Click
        aAlfGCA(0).Focus()
    End Sub

    Private Sub SVCA_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svCA.Scroll
        SVCA_ValueChanged(sender, e)
    End Sub

    Private Sub SVCA_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svCA.ValueChanged
        CGridCA.MueveScroll()
    End Sub

#End Region



#Region "Grid Cliente,Proveedor,Familia (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub aAlfGFC_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGFC.Index(sender)
        aAlfGFC(vIndice).SelectionStart_Texto = 0

        Try
            Select Case vIndice
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGFC_OnLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Try

            vIndice = aAlfGFC.Index(sender)

            Select Case vIndice
                Case 0 'Familia
                    If aAlfGFC(vIndice).FocoSiguiente <> aNumGFC(0).hWnd Then Exit Sub

                    If aAlfGFC(vIndice).Text = "" Then aAlfGFC(vIndice).Text = "**********"

                    '=========================================================================================
                    'COMPROBAR SI YA ESTA CARGADA LA REFERENCIA
                    '=========================================================================================
                    For i As Integer = 1 To svFC.Maximum
                        If CGridFC.Text(i, vCFamFC).ToString.ToUpper = aAlfGFC(0).Text.ToUpper Then
                            If i <> svFC.Value Then
                                svFC.Value = i
                                MsgBox("La Familia ya Existe", MsgBoxStyle.Exclamation)
                                aAlfGFC(0).Focus()
                                Exit Sub
                            End If
                        End If
                    Next
                    '=========================================================================================


                    If aAlfGFC(vIndice).Text.Substring(0, 1) = "*" Then
                        aAlfGFC(vIndice).Text = "**********"
                        aAlfGFC(vIndice + 1).Text = "Todas las Familias"
                        Exit Sub
                    End If

                    aAlfGFC(1).Text = lsTablas(iCli).Leer_Registro_Libre(lsTablas(iFam).Tabla, "Nombre", "codigo='" & aAlfGFC(vIndice).Text & "'")
                    If lsTablas(iCli).Status = 4 Then
                        aAlfGFC(vIndice).Text = ""
                        aAlfGFC(vIndice + 1).Text = ""
                        aAlfGFC(vIndice).Focus()
                        Exit Sub
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aAlfGFC_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aAlfGFC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'Familia
                    vIdxTablaBusca = iFam

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlfGFC(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aNumGFC(0).Focus()
                    Else
                        aAlfGFC(vIndice).Focus()
                    End If

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub aAlfGFC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        vIndice = aAlfGFC.Index(sender)

        Try
            Select Case e.KeyCode
                Case 33 'RePag
                    If vIndice = CGridFC.PrimerNum Then CGridFC.LineaAtras()

                Case 34 'AvPág
                    If vIndice = CGridFC.PrimerNum Then CGridFC.LineaAlante()

                Case 35 'Fin
                    If vIndice = CGridFC.PrimerNum Then svFC.Value = svFC.Maximum

                Case 36 'Inicio
                    If vIndice = CGridFC.PrimerNum Then svFC.Value = 1
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub aNumGFC_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        vIndice = aNumGFC.Index(sender)
    End Sub

    Private Sub BtnGFC_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        vIndice = aBtnGFC.Index(sender)

        Try
            Select Case vIndice
                Case 0 'inicio
                    svFC.Value = 1

                Case 1 'fin
                    svFC.Value = svFC.Maximum

                Case 2 'RePag                
                    CGridFC.LineaAtras()

                Case 3 'AvPag
                    CGridFC.LineaAlante()

                Case 4 'Insert
                    CGridFC.BotonInsertarLinea(1)

                Case 5 'Sup
                    If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                        aAlfGFC(0).Focus()
                        Exit Sub
                    End If

                    If lsTablas(iDtFaCli).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDtFaCli).Tabla_Parseada & " WHERE Id=" & SDbl(CGridFC.Text(svFC.Value, vCIdFC))) = True Then
                        sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDtFaCli).Tabla & " eliminado.", vCodOper, "[Familia=" & aAlf(0).Text & "][Cliente=" & aAlfGFC(0).Text & "]")
                        CGridFC.BotonSuprimirLinea()
                    End If

                Case 6 'Grabar línea                                        
                    aAlf(1).Focus() : Exit Sub
            End Select

            aAlfGFC(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoGFC_Enter(sender As Object, e As System.EventArgs) Handles FocoGFC.Enter

        If aAlfGFC(0).Text = "" Then aAlfGFC(0).Focus() : Exit Sub
        If aAlf(1).Text = "" Then aAlf(1).Focus() : Exit Sub
        If aAlf(2).Text = "" Then aAlf(2).Focus() : Exit Sub


        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            aAlfGFC(0).Focus()
            Exit Sub
        End If


        Try

            CGridFC.BotonGrabarLinea()

            fnGrabarLineaFC()

            aAlfGFC(0).Focus()
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridFamiliaCliente_AfterRowColChange(ByVal sender As Object, ByVal e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GridFC.AfterRowColChange

        Try
            CGridFC.MoverALineaConRaton(e.OldRange.r1, e.OldRange.c1, e.NewRange.r1, e.NewRange.c1)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub GridFamiliaCliente_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridFC.Click
        aAlfGFC(0).Focus()
    End Sub

    Private Sub SVFC_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles svFC.Scroll
        SVFC_ValueChanged(sender, e)
    End Sub

    Private Sub SVFC_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles svFC.ValueChanged
        CGridFC.MueveScroll()
    End Sub

#End Region

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado

        Select Case Tab.SelectedIndex
            Case 0 'Cliente Articulo
                aAlf(0).Focus()

            Case 1 'Familia Cliente
                aAlf(1).Focus()

        End Select

    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(vNMenu, vAMenu) = True Then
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

#Region "Tabs"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Select Case Tab.SelectedIndex
            Case 0 'Cliente Articulo
                aAlf(0).Focus()

            Case 1 'Familia Cliente
                aAlf(1).Focus()

            Case 2 'Cliente Proveedor                
                aAlf(2).Focus()
        End Select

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

    Sub fnGrabarLineaCA()
        Dim vExiste As Boolean = False

        Try

            If lsTablas(iDtCliArt).GetEqual("Id='" & CGridCA.Text(svCA.Value - 1, vCIdCA) & "'") = False Then
                lsTablas(iDtCliArt).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iDtCliArt).Fila("Cliente") = aAlf(0).Text
            lsTablas(iDtCliArt).Fila("Referencia") = CGridCA.Text(svCA.Value - 1, vCRefCA).ToString
            lsTablas(iDtCliArt).Fila("Dto") = CGridCA.Value(svCA.Value - 1, vCDtoCA)
            lsTablas(iDtCliArt).Fila("Dto2") = CGridCA.Value(svCA.Value - 1, vCDto2CA)
            lsTablas(iDtCliArt).Fila("Dto3") = CGridCA.Value(svCA.Value - 1, vCDto3CA)
            lsTablas(iDtCliArt).Fila("Precio") = CGridCA.Value(svCA.Value - 1, vCPreCA)

            If vExiste = False Then
                vPosition = lsTablas(iDtCliArt).Insert(True)
                GridCA.set_TextMatrix(svCA.Value - 1, vCIdCA, vPosition)
            Else
                lsTablas(iDtCliArt).Update()
            End If

            If lsTablas(iDtCliArt).Status <> 0 Then
                sbERRORES(lsTablas(iDtCliArt), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub fnGrabarLineaFC()
        Dim vExiste As Boolean = False


        Try

            If lsTablas(iDtFaCli).GetEqual("Id='" & CGridFC.Text(svFC.Value - 1, vCIdFC) & "'") = False Then
                lsTablas(iDtFaCli).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iDtFaCli).Fila("Cliente") = aAlf(1).Text
            lsTablas(iDtFaCli).Fila("Proveedor") = aAlf(2).Text
            lsTablas(iDtFaCli).Fila("Familia") = CGridFC.Text(svFC.Value - 1, vCFamFC).ToString
            lsTablas(iDtFaCli).Fila("Dto") = CGridFC.Value(svFC.Value - 1, vCDtoFC)
            lsTablas(iDtFaCli).Fila("Dto2") = CGridFC.Value(svFC.Value - 1, vCDto2FC)
            lsTablas(iDtFaCli).Fila("Dto3") = CGridFC.Value(svFC.Value - 1, vCDto3FC)
            lsTablas(iDtFaCli).Fila("Precio") = CGridFC.Value(svFC.Value - 1, vCPreFC)

            If vExiste = False Then
                vPosition = lsTablas(iDtFaCli).Insert(True)
                GridFC.set_TextMatrix(svFC.Value - 1, vCIdFC, vPosition)

            Else
                lsTablas(iDtFaCli).Update()
            End If

            If lsTablas(iDtFaCli).Status <> 0 Then
                sbERRORES(lsTablas(iDtFaCli), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Procedimientos"

    Private Sub sbCabeceraCA()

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
            LP.MaximoNumeroColumnas = 6
            LP.Columnas(0) = 6

            '---- Cargo los textos ----------------------------
            LP.Col(vColCodCA, 0).Cabecera = "Referencia"
            LP.Col(vColCodCA, 0).Caracteres = 20

            LP.Col(vColDesCA, 0).Cabecera = "Descripción"
            LP.Col(vColDesCA, 0).Caracteres = 40

            LP.Col(vColDtoCA, 0).Cabecera = "%Dto.1"
            LP.Col(vColDtoCA, 0).Caracteres = 5
            LP.Col(vColDtoCA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColDtoCA, 0).Decimales = 2

            LP.Col(vColDto2CA, 0).Cabecera = "%Dto.2"
            LP.Col(vColDto2CA, 0).Caracteres = 5
            LP.Col(vColDto2CA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColDto2CA, 0).Decimales = 2

            LP.Col(vColDto3CA, 0).Cabecera = "%Dto.3"
            LP.Col(vColDto3CA, 0).Caracteres = 5
            LP.Col(vColDto3CA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColDto3CA, 0).Decimales = 2

            LP.Col(vColNetCA, 0).Cabecera = "Neto"
            LP.Col(vColNetCA, 0).Caracteres = 8
            LP.Col(vColNetCA, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColNetCA, 0).Decimales = vDecimales.Venta
            '--------------------------------------------------

            'Segunda cabecera
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente: " & aAlf(0).Text & " - " & pnDesCliente.Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "DESCUENTOS DE CLIENTES POR ARTICULO"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCabeceraFC()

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
            LP.MaximoNumeroColumnas = 6
            LP.Columnas(0) = 6

            '---- Cargo los textos ----------------------------
            LP.Col(vColCodFC, 0).Cabecera = "Familia"
            LP.Col(vColCodFC, 0).Caracteres = 5

            LP.Col(vColDesFC, 0).Cabecera = "Descripción"
            LP.Col(vColDesFC, 0).Caracteres = 40

            LP.Col(vColDtoFC, 0).Cabecera = "%Dto.1"
            LP.Col(vColDtoFC, 0).Caracteres = 5
            LP.Col(vColDtoFC, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColDtoFC, 0).Decimales = 2
            LP.Col(vColDtoFC, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vColDto2FC, 0).Cabecera = "%Dto.2"
            LP.Col(vColDto2FC, 0).Caracteres = 5
            LP.Col(vColDto2FC, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColDto2FC, 0).Decimales = 2
            LP.Col(vColDto2FC, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vColDto3FC, 0).Cabecera = "%Dto.3"
            LP.Col(vColDto3FC, 0).Caracteres = 5
            LP.Col(vColDto3FC, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColDto3FC, 0).Decimales = 2
            LP.Col(vColDto3FC, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha

            LP.Col(vColNetFC, 0).Cabecera = "Neto"
            LP.Col(vColNetFC, 0).Caracteres = 8
            LP.Col(vColNetFC, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vColNetFC, 0).Decimales = vDecimales.Venta
            LP.Col(vColNetFC, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            '--------------------------------------------------

            'Segunda cabecera
            'LP.SegundaCabecera(0, "Inicio Alarma|Fin Alarma", "0405|0607")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Cliente..: " & aAlf(1).Text & " - " & Descli.Text, "0000000000", "Consolas", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor: " & aAlf(2).Text & " - " & Despro.Text, "0000000000", "Consolas", "08SNN")

            LP.Titulo = "DESCUENTOS POR CLIENTE, PROVEEDOR Y FAMILIA"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalleCA(pLinea As Integer)

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabeceraCA()

            LP.Col(vColCodCA, 0).Detalle = GridCA.get_TextMatrix(pLinea, vCRefCA)
            LP.Col(vColDesCA, 0).Detalle = GridCA.get_TextMatrix(pLinea, vCDesfCA)
            LP.Col(vColDtoCA, 0).Detalle = SDbl(GridCA.get_TextMatrix(pLinea, vCDtoCA))
            LP.Col(vColDto2CA, 0).Detalle = SDbl(GridCA.get_TextMatrix(pLinea, vCDto2CA))
            LP.Col(vColDto3CA, 0).Detalle = SDbl(GridCA.get_TextMatrix(pLinea, vCDto3CA))
            LP.Col(vColNetCA, 0).Detalle = SDbl(GridCA.get_TextMatrix(pLinea, vCPreCA))

            LP.ImprimeDetalle(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalleFC(pLinea As Integer)

        Try
            Application.DoEvents()

            If LP.HojasTotales = 0 Then sbCabeceraFC()

            LP.Col(vColCodFC, 0).Detalle = GridFC(pLinea, 0)
            LP.Col(vColDesFC, 0).Detalle = GridFC(pLinea, 1)
            LP.Col(vColDtoFC, 0).Detalle = GridFC(pLinea, vCDtoFC)
            LP.Col(vColDto2FC, 0).Detalle = GridFC(pLinea, vCDto2FC)
            LP.Col(vColDto3FC, 0).Detalle = GridFC(pLinea, vCDto3FC)
            LP.Col(vColNetFC, 0).Detalle = GridFC(pLinea, vCPreFC)

            LP.ImprimeDetalle(0)

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_ClienteArticulo()

        Try
            CGridCA.Tabla = GridCA
            CGridCA.Flechas = svCA
            CGridCA.Boton = FocoGCA
            CGridCA.Forma = Me
            CGridCA.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridCA.LabelCont = BotoneraGCA
            CGridCA.AparienciaCajasAutomatica = False
            If CfgGriD.CapturaEnGrid = True Then
                CGridCA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridCA.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridCA)

            CGridCA.CtrlTexto = aAlfGCA
            CGridCA.CtrlNumero = aNumGCA
            CGridCA.PrimerText = 0
            CGridCA.PrimerNum = 0

            Dim vNLineas As Short = Int((Tab.Height - Tab.ItemSize.Height - BotoneraGCA.Height - aAlfGCA(CGridCA.PrimerText).Height - GridCA.Top - GridCA.get_RowHeight(0)) / GridCA.get_RowHeight(1))
            CGridCA.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0          1           2       3        4       5    6
            CGridCA.Titulos = "Referencia|Descripción| %Dto.1 | %Dto.2 | %Dto.3 |Precio|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3 4 5
            CGridCA.NumCar = "155005050512"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4                   5
            CGridCA.Decimales = "0000020202" & vDecimales.Venta.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012345
            CGridCA.Alinear = "001111"
            CGridCA.AlinearCab = "222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    012345
            CGridCA.TipoCampo = "AANNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridCA.NumCol = 7
            CGridCA.ColInvisible = 1

            CGridCA.Config_Grid()

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid_FamiliaCliente()

        Try
            CGridFC.Tabla = GridFC
            CGridFC.Flechas = svFC
            CGridFC.Boton = FocoGFC
            CGridFC.Forma = Me
            CGridFC.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridFC.LabelCont = BotoneraGFC
            CGridFC.AparienciaCajasAutomatica = False
            If CfgGriD.CapturaEnGrid = True Then
                CGridFC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.CapturaEnGrid
            Else
                CGridFC.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConCapturaDeDatos
            End If

            sbInicializacionGrid(CGridFC)

            CGridFC.CtrlTexto = aAlfGFC
            CGridFC.CtrlNumero = aNumGFC
            CGridFC.PrimerText = 0
            CGridFC.PrimerNum = 0

            Dim vNLineas As Short = Int((Tab.Height - Tab.ItemSize.Height - BotoneraGFC.Height - aAlfGFC(CGridFC.PrimerText).Height - GridFC.Top - GridFC.get_RowHeight(0)) / GridFC.get_RowHeight(1))
            CGridFC.NumLineas = vNLineas

            'CGridFC.NumLineas = 16



            ' Titulos: Cabeceras de la Grid            
            '                     0         1         2        3        4        5    6
            CGridFC.Titulos = "Familia|Descripción| %Dto.1 | %Dto.2 | %Dto.3 |Precio|Id"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                  0 1 2 3 4 5
            CGridFC.NumCar = "105005050512"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4                   5
            CGridFC.Decimales = "0000020202" & vDecimales.Venta.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                  012345
            CGridFC.Alinear = "001111"
            CGridFC.AlinearCab = "222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                    012345
            CGridFC.TipoCampo = "AANNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridFC.NumCol = 7
            CGridFC.ColInvisible = 1

            CGridFC.Config_Grid()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLecturaCA()

        Try
            If svCA.Maximum = 1 Then
                MsgBox("No hay registros de descuentos por Cliente y Articulo.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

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

            sbIniciarValoresLogLOPD(LP, Name, "Descuentos de clientes", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            For i As Integer = 1 To svCA.Maximum - 1
                sbDetalleCA(i)
                If vCancela_Impresion = True Then Exit For
            Next

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaFC()

        Try
            If svFC.Maximum = 1 Then
                MsgBox("No hay registros de descuentos por Cliente, Proveedor y Familia.", MsgBoxStyle.Information)
                aAlf(1).Focus()
                Exit Sub
            End If

            vCancela_Impresion = False
            LP.CancelaListado = False
            LP.Apaisado = False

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

            sbIniciarValoresLogLOPD(LP, Name, "Descuentos de clientes", peImpr.Email)
            '================================================================================

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            For i As Integer = 1 To svFC.Maximum - 1
                sbDetalleFC(i)
                If vCancela_Impresion = True Then Exit For
            Next

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLeer_DtoClienteArticulo()
        Dim vLineaGrid As Integer = 0
        Dim DescriArti As String = "(Select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=Derfe.referencia) as Descriref"
        Dim vCadenaSQL As String = "SELECT " & DescriArti & ", * FROM " & lsTablas(iDtCliArt).Tabla_Parseada & " Derfe WHERE Cliente='" & aAlf(0).Text & "' ORDER BY Referencia"

        vSQL = lsTablas(iDtCliArt).SeleccionarSQLaDataReader(vCadenaSQL)

        ReDim Gridarray(0 To GridCA.Cols - 1)
        CGridCA.Borra_Grid()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCRefCA) = vSQL("Referencia")
                    Gridarray(vCDesfCA) = vSQL("Descriref") & ""
                    Gridarray(vCDtoCA) = vSQL("Dto")
                    Gridarray(vCDto2CA) = vSQL("Dto2")
                    Gridarray(vCDto3CA) = vSQL("Dto3")
                    Gridarray(vCPreCA) = vSQL("precio")
                    Gridarray(vCIdCA) = vSQL("Id")

                    CGridCA.CargaLineas(Gridarray, vLineaGrid)
                Loop
                vSQL.Close()

            End If

            GridCA.Row = CGridCA.NumLineasCargadas + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer_DtoFamiliaCliente()
        Dim vLineaGrid As Integer = 0
        Dim DescriFam As String = "(Select Nombre from " & lsTablas(iFam).Tabla_Parseada & " where Codigo=Desfam.Familia) as Descrifamilia"
        Dim vCadenaSQL As String = "SELECT " & DescriFam & ", * FROM " & lsTablas(iDtFaCli).Tabla_Parseada & " Desfam WHERE Cliente='" & aAlf(1).Text & "' and Proveedor='" & aAlf(2).Text & "' ORDER BY Familia"

        vSQL = lsTablas(iDtFaCli).SeleccionarSQLaDataReader(vCadenaSQL)

        ReDim Gridarray(0 To GridFC.Cols - 1)
        CGridFC.Borra_Grid()

        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    vLineaGrid = vLineaGrid + 1
                    Gridarray(vCFamFC) = vSQL("Familia")
                    Gridarray(vCdesFC) = vSQL("descriFamilia") & ""
                    Gridarray(vCDtoFC) = vSQL("Dto")
                    Gridarray(vCDto2FC) = vSQL("Dto2")
                    Gridarray(vCDto3FC) = vSQL("Dto3")
                    Gridarray(vCPreFC) = vSQL("precio")
                    Gridarray(vCIdFC) = vSQL("Id")

                    CGridFC.CargaLineas(Gridarray, vLineaGrid)
                Loop

                vSQL.Close()
            End If

            GridFC.Row = CGridFC.NumLineasCargadas + 1

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Cli.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Cli_BusquedaF2, False)
        peF2Cli.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 1, False)
        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 49, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, vNMenu, vAMenu)

    End Sub

#End Region



End Class