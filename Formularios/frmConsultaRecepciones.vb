Public Class frmConsultaRecepciones

#Region "Definiciones"
    Dim lsTablasLocal(lsTablas.Count) As SicoBBDD.BBDD.SQLServerBloqueos

    Dim vCancela_Impresion As Boolean

    Dim peF2Pro As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales
    Dim peImpr As ePermisosEspeciales

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '===========================================================
    'Indices de columnas para Grid de recepciones por Documento
    '===========================================================    
    Dim CGrid As New SicoClasesNET2013.clsGrid()
    Dim vCNPed As Integer = 0 'Col. Nº pedido
    Dim vCDoc As Integer = 1 'Col. documento
    Dim vCFec As Integer = 2 'col. Fecha
    Dim vCRef As Integer = 3 'Col. referencia
    Dim vCAl As Integer = 4 'Col. almacén
    Dim vCUPed As Integer = 5 'Col. unidades pedidas
    Dim vCKgPed As Integer = 6 'Col. kg pedidos
    Dim vCURec As Integer = 7 'Col. unidades recibidas
    Dim vCKgRec As Integer = 8 'Col. kg recibidos
    Dim vCPrec As Integer = 9 'Col. precio
    Dim vCDt1 As Integer = 10 'Col. %Dto1
    Dim vCDt2 As Integer = 11 'Col. %Dto2
    Dim vCDt3 As Integer = 12 'Col. %Dto3
    Dim vCDt4 As Integer = 13 'Col. %Dto4
    Dim vCTot As Integer = 14 'Col. Total
    Dim vCDes As Integer = 15 'col. Descripción
    Dim vCPro As Integer = 16 'col. codigo Proveedor
    Dim vCNomPro As Integer = 17 'col. Nombre Proveedor
    '===========================================================

    '===========================================================
    'Indices de columnas para el informe
    '===========================================================    
    Dim vCINPed As Integer
    Dim vCIDoc As Integer
    Dim vCIFec As Integer
    Dim vCIRef As Integer
    Dim vCIDes As Integer
    Dim vCIAl As Integer
    Dim vCIUPed As Integer
    Dim vCIKgPed As Integer
    Dim vCIURec As Integer
    Dim vCIKgRec As Integer
    Dim vCIPre As Integer
    Dim vCIDt1 As Integer
    Dim vCIDt2 As Integer
    Dim vCIDt3 As Integer
    Dim vCIDt4 As Integer
    Dim vCITot As Integer
    Dim vCIPro As Integer
    '===========================================================    

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0, 3 'proveedor
                    If Me.Tag = "CERRAR" Then Exit Sub
                    sbPoneBlancos(True)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf=" & aAlf.Index(sender) & "]")
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'proveedor DOCUMENTO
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
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 3 'PROVEEDOR REFERENCIA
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
                        aAlf(4).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If



                Case 4, 5 'Desde Referencia, Hasta referencia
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

                        If vIndice = 4 Then
                            aAlf(5).Focus()
                        Else
                            aFec(2).Focus()
                        End If
                    Else
                        aAlf(vIndice).Focus()
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'proveedor
                If aAlf(vIndice).FocoSiguiente <> aAlf(1).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedorD.Text = "Todos los Proveedores"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesProveedorD.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iPro).Status = 4 Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedorD.Text = "Todos los Proveedores"
                End If



            Case 2, 5 '2=Hasta Documento / 5=hasta referencia
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = StrDup(aAlf(vIndice).MaxLength, "Z")



            Case 3 'PROVEEDOR REFERENCIA
                If aAlf(vIndice).FocoSiguiente <> aAlf(4).hWnd Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "*****"
                If aAlf(vIndice).Text.Substring(0, 1) = "*" Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedorR.Text = "Todos los Proveedores"
                    Exit Sub
                End If

                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesProveedorR.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iPro).Status = 4 Then
                    aAlf(vIndice).Text = "*****"
                    pnDesProveedorR.Text = "Todos los Proveedores"
                End If
        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try

            Select Case oBar.SelectedIndex
                Case 0 'imprimir
                    If Tab.SelectedIndex = 0 Then
                        sbLecturaImpresion_Documento()
                    Else
                        sbLecturaImpresion_Referencia()
                    End If

                Case 1 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Ejecutar consulta lectura por documento
                    'sbLecturaSQL(True, Year(aFec(0).Text), Year(aFec(1).Text))
                    sbLecturaSQL(True, fnAñoInicialConsulta(aFec(0).Text), Year(aFec(1).Text))

                Case 1 'Ejecutar consulta lectura por referencia
                    'sbLecturaSQL(False, Year(aFec(2).Text), Year(aFec(3).Text))
                    sbLecturaSQL(False, fnAñoInicialConsulta(aFec(2).Text), Year(aFec(3).Text))
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            If Me.WindowState <> FormWindowState.Minimized Then e.Cancel = LP.EstadoCancelarListado
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGrid = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            sbInicializacionListado(LP)
            LP.MuestraCero = False

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            If fnAbrirTablas() = False Then vSalir = True

            FocoD.Left = FocoD.Width * -1
            FocoR.Left = FocoR.Width * -1

            '===================================================================================
            'Cargar almacenes
            '===================================================================================
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        lstAlmacenes.Items.Add(lsTablas(iAlm).Fila("codigo") & "-" & lsTablas(iAlm).Fila("Nombre"), True)
                    End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If            
            '===================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraGrid()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Foco"

    Private Sub FocoD_Enter(sender As Object, e As System.EventArgs) Handles FocoD.Enter

        Try
            'sbLecturaSQL(True, fnRight(aFec(0).Text, 4), fnRight(aFec(1).Text, 4))
            sbLecturaSQL(True, fnAñoInicialConsulta(aFec(0).Text), fnRight(aFec(1).Text, 4))
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub FocoR_Enter(sender As Object, e As System.EventArgs) Handles FocoR.Enter

        Try
            'sbLecturaSQL(False, fnRight(aFec(2).Text, 4), fnRight(aFec(3).Text, 4))
            sbLecturaSQL(False, fnAñoInicialConsulta(aFec(2).Text), fnRight(aFec(3).Text, 4))
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid"

    Private Sub Grid_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Grid.MouseMove

        Try
            If Grid.MouseRow <= 0 Then Exit Sub

            If Grid(Grid.MouseRow, vCDoc) = "" Then Exit Sub

            Select Case Grid.MouseCol
                Case vCRef 'referencia
                    ToolTip1.Show(" " & Grid(Grid.MouseRow, vCDes) & " ", Grid)

                Case vCDoc  'nº documento
                    ToolTip1.Show(" " & Grid(Grid.MouseRow, vCPro) & "-" & Grid(Grid.MouseRow, vCNomPro) & " ", Grid)

                Case Else
                    ToolTip1.Show("", Grid)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Try

            Select Case Tab.SelectedIndex
                Case 0 'por Documento                    
                    sbConfiguraTitulosGrid_Documento()

                    aAlf(0).Focus()



                Case 1 'por Referencia
                    sbConfiguraTitulosGrid_Referencia()

                    aAlf(3).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

    '=======================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbCabecera_Documento()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            '---- indices para las columnas --------------------------------
            vCINPed = 0
            vCIDoc = 1
            vCIFec = 2
            vCIRef = 3
            vCIDes = 4
            vCIAl = 5
            vCIUPed = 6
            vCIURec = 7
            vCIPre = 8
            vCIDt1 = 9
            vCIDt2 = 10
            vCIDt3 = 11
            vCIDt4 = 12
            vCITot = 13
            '---------------------------------------------------------------

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 14
            LP.Columnas(0) = 14


            '---- Cargo los textos ----------------------------
            LP.Col(vCINPed, 0).Cabecera = "Nº Pedido"
            LP.Col(vCINPed, 0).Caracteres = 15

            LP.Col(vCIDoc, 0).Cabecera = "Documento"
            LP.Col(vCIDoc, 0).Caracteres = 15

            LP.Col(vCIFec, 0).Cabecera = "Fecha"
            LP.Col(vCIFec, 0).Caracteres = 8
            LP.Col(vCIFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(vCIFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCIFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCIRef, 0).Cabecera = "Referencia"
            LP.Col(vCIRef, 0).Caracteres = 15

            LP.Col(vCIDes, 0).Cabecera = "Descripción"
            LP.Col(vCIDes, 0).Caracteres = 50

            LP.Col(vCIAl, 0).Cabecera = "Al"
            LP.Col(vCIAl, 0).Caracteres = 2
            LP.Col(vCIAl, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCIAl, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCIUPed, 0).Cabecera = "Pedidas"
            LP.Col(vCIUPed, 0).Caracteres = 8
            LP.Col(vCIUPed, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIUPed, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIUPed, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIUPed, 0).Decimales = vDecimales.Unidades

            LP.Col(vCIURec, 0).Cabecera = "Recibidas"
            LP.Col(vCIURec, 0).Caracteres = 8
            LP.Col(vCIURec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIURec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIURec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIURec, 0).Decimales = vDecimales.Unidades

            LP.Col(vCIPre, 0).Cabecera = "Precio"
            LP.Col(vCIPre, 0).Caracteres = 8
            LP.Col(vCIPre, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIPre, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIPre, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIPre, 0).Decimales = vDecimales.Costo

            LP.Col(vCIDt1, 0).Cabecera = "%Dto"
            LP.Col(vCIDt1, 0).Caracteres = 5
            LP.Col(vCIDt1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt1, 0).Decimales = 2

            LP.Col(vCIDt2, 0).Cabecera = "%Dto"
            LP.Col(vCIDt2, 0).Caracteres = 5
            LP.Col(vCIDt2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt2, 0).Decimales = 2

            LP.Col(vCIDt3, 0).Cabecera = "%Dto"
            LP.Col(vCIDt3, 0).Caracteres = 5
            LP.Col(vCIDt3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt3, 0).Decimales = 2

            LP.Col(vCIDt4, 0).Cabecera = "%Dto"
            LP.Col(vCIDt4, 0).Caracteres = 5
            LP.Col(vCIDt4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt4, 0).Decimales = 2

            LP.Col(vCITot, 0).Cabecera = "Total"
            LP.Col(vCITot, 0).Caracteres = 10
            LP.Col(vCITot, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCITot, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCITot, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCITot, 0).Decimales = vDecimales.Costo
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Unidades", "0607")
            
            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor: " & aAlf(0).Text & "-" & pnDesProveedorD.Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Doc.: " & aAlf(1).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Doc.: " & aAlf(2).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(0).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(1).Text, "0000000000", "", "08SNN")

            LP.Titulo = "INFORME DE RECEPCIONES POR DOCUMENTO"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCabecera_Referencia()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            '---- indices para las columnas --------------------------------
            vCIPro = 0
            vCINPed = 1
            vCIDoc = 2
            vCIFec = 3
            vCIRef = 4
            vCIDes = 5
            vCIAl = 6
            vCIUPed = 7
            vCIURec = 8
            vCIPre = 9
            vCIDt1 = 10
            vCIDt2 = 11
            vCIDt3 = 12
            vCIDt4 = 13
            vCITot = 14
            '---------------------------------------------------------------

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 15
            LP.Columnas(0) = 15


            '---- Cargo los textos ----------------------------
            LP.Col(vCIPro, 0).Cabecera = "Proveedor"
            LP.Col(vCIPro, 0).Caracteres = 40

            LP.Col(vCINPed, 0).Cabecera = "Nº Pedido"
            LP.Col(vCINPed, 0).Caracteres = 15

            LP.Col(vCIDoc, 0).Cabecera = "Documento"
            LP.Col(vCIDoc, 0).Caracteres = 15

            LP.Col(vCIFec, 0).Cabecera = "Fecha"
            LP.Col(vCIFec, 0).Caracteres = 8
            LP.Col(vCIFec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Fecha
            LP.Col(vCIFec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCIFec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCIRef, 0).Cabecera = "Referencia"
            LP.Col(vCIRef, 0).Caracteres = 15

            LP.Col(vCIDes, 0).Cabecera = "Descripción"
            LP.Col(vCIDes, 0).Caracteres = 50

            LP.Col(vCIAl, 0).Cabecera = "Al"
            LP.Col(vCIAl, 0).Caracteres = 2
            LP.Col(vCIAl, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro
            LP.Col(vCIAl, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Centro

            LP.Col(vCIUPed, 0).Cabecera = "Pedidas"
            LP.Col(vCIUPed, 0).Caracteres = 8
            LP.Col(vCIUPed, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIUPed, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIUPed, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIUPed, 0).Decimales = vDecimales.Unidades

            LP.Col(vCIURec, 0).Cabecera = "Recibidas"
            LP.Col(vCIURec, 0).Caracteres = 8
            LP.Col(vCIURec, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIURec, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIURec, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIURec, 0).Decimales = vDecimales.Unidades

            LP.Col(vCIPre, 0).Cabecera = "Precio"
            LP.Col(vCIPre, 0).Caracteres = 12
            LP.Col(vCIPre, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIPre, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIPre, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIPre, 0).Decimales = vDecimales.Costo

            LP.Col(vCIDt1, 0).Cabecera = "%Dto"
            LP.Col(vCIDt1, 0).Caracteres = 5
            LP.Col(vCIDt1, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt1, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt1, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt1, 0).Decimales = 2

            LP.Col(vCIDt2, 0).Cabecera = "%Dto"
            LP.Col(vCIDt2, 0).Caracteres = 5
            LP.Col(vCIDt2, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt2, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt2, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt2, 0).Decimales = 2

            LP.Col(vCIDt3, 0).Cabecera = "%Dto"
            LP.Col(vCIDt3, 0).Caracteres = 5
            LP.Col(vCIDt3, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt3, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt3, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt3, 0).Decimales = 2

            LP.Col(vCIDt4, 0).Cabecera = "%Dto"
            LP.Col(vCIDt4, 0).Caracteres = 5
            LP.Col(vCIDt4, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCIDt4, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt4, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCIDt4, 0).Decimales = 2

            LP.Col(vCITot, 0).Cabecera = "Total"
            LP.Col(vCITot, 0).Caracteres = 12
            LP.Col(vCITot, 0).TipoCol = SicoLstNet2013.clsColumnaListado.TipoColumna.Tipo_Numero
            LP.Col(vCITot, 0).AlinearCabecera = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCITot, 0).AlinearDetalle = SicoLstNet2013.clsColumnaListado.AlinearCol.Col_Derecha
            LP.Col(vCITot, 0).Decimales = vDecimales.Costo
            '--------------------------------------------------

            'Segunda cabecera
            LP.SegundaCabecera(0, "Unidades", "0708")

            LP.PropiedadesTxtLibre(0, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Proveedor..: " & aAlf(3).Text & "-" & pnDesProveedorD.Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(1, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Ref..: " & aAlf(4).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(2, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Ref..: " & aAlf(5).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(3, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Desde Fecha: " & aFec(2).Text, "0000000000", "", "08SNN")
            LP.PropiedadesTxtLibre(4, SicoLstNet2013.Listador.TipoLinea.TipoInfo, "Hasta Fecha: " & aFec(3).Text, "0000000000", "", "08SNN")

            LP.Titulo = "INFORME DE RECEPCIONES POR REFERENCIA"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraGrid()

        CGrid.Tabla = Grid
        'CGrid.Flechas = SV
        'CGrid.Boton = FocoGrid
        CGrid.Forma = Me
        CGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
        'CGridPed.LabelCont = BotoneraG
        CGrid.MostrarCeroEnColumnas = ""
        CGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

        sbInicializacionGrid(CGrid)

        'CGrid.CtrlTexto = aAlfG
        'CGrid.CtrlNumero = aNumG
        'CGrid.CtrlFecha = aFecG

        'CGrid.PrimerText = 0
        'CGrid.PrimerNum = 0
        'CGrid.PrimerFecha = 0

        'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
        Dim vAlto As Integer = pnInferior.Height - Grid.Top - aNum(0).Height
        Dim vNLineas As Integer = Int((vAlto - Grid.get_RowHeight(0)) / Grid.get_RowHeight(0))
        CGrid.NumLineas = vNLineas

        Select Case Tab.SelectedIndex
            Case 0 'Por documento
                sbConfiguraTitulosGrid_Documento()
                


            Case 1 'por Referencia
                sbConfiguraTitulosGrid_Referencia()
        End Select

    End Sub

    Private Sub sbConfiguraTitulosGrid_Documento()

        Try            
            '---- Para tapar el repintado al configurar grid  ------------
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.Visible = True
            Panel1.BringToFront()
            '--------------------------------------------------------------

            ' Titulos: Cabeceras de la Grid            
            '                    0         1       2        3      4     5     6     7      8      9      10     11      12    [ ocultas
            CGrid.Titulos = "Nº Pedido|Documento|Fecha|Referencia| Al |U.Ped|U.Rec|Precio| %Dto | %Dto | %Dto | %Dto |  Total  |Descripcion|Cod proveedor|NombreProveedor"

            vCNPed = 0
            vCDoc = 1
            vCFec = 2
            vCRef = 3
            vCAl = 4
            vCUPed = 5
            vCURec = 6
            vCPrec = 7
            vCDt1 = 8
            vCDt2 = 9
            vCDt3 = 10
            vCDt4 = 11
            vCTot = 12
            vCDes = 13
            vCPro = 14
            vCNomPro = 15


            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7  8  9 10 11 12
            CGrid.NumCar = "015015010020002010010012005005005005015"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4                     5                                            6                                           7                                 8 9 0 1                           2
            CGrid.Decimales = "0000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & "02020202" & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                0123456789012
            CGrid.Alinear = "0020211111111"
            CGrid.AlinearCab = "2222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  0123456789012
            CGrid.TipoCampo = "AAFAANNNNNNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 16
            CGrid.ColInvisible = 3

            CGrid.Config_Grid()

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

            '---- colocar controles de totales --------------------------
            aNum(0).Width = Grid.ColumnCollection(vCTot).Width + 1 + 16
            aNum(0).Left = Grid.ColumnCollection(vCTot).Left + Grid.Left
            aNum(0).Top = Grid.Top + Grid.Height - 1
            pnTotal.Left = aNum(0).Left - pnTotal.Width
            pnTotal.Top = aNum(0).Top + 1
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False

    End Sub


    Private Sub sbConfiguraTitulosGrid_Referencia()

        Try
            '---- Para tapar el repintado al configurar la grid ---------
            Panel1.Size = Me.Size
            Panel1.Top = 0
            Panel1.Left = 0
            Panel1.Visible = True
            Panel1.BringToFront()
            '-------------------------------------------------------------
            ' Titulos: Cabeceras de la Grid            
            '                    0         1         2       3       4        5    6     7     8      9      10     11     12      13    [ ocultas
            CGrid.Titulos = "Proveedor|Nº Pedido|Documento|Fecha|Referencia| Al |U.Ped|U.Rec|Precio| %Dto | %Dto | %Dto | %Dto |  Total  |Descripcion|NombreProveedor"

            vCPro = 0
            vCNPed = 1
            vCDoc = 2
            vCFec = 3
            vCRef = 4
            vCAl = 5
            vCUPed = 6
            vCURec = 7
            vCPrec = 8
            vCDt1 = 9
            vCDt2 = 10
            vCDt3 = 11
            vCDt4 = 12
            vCTot = 13
            vCDes = 14
            vCNomPro = 15

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                 0  1  2  3  4  5  6  7  8  9 10 11 12 13
            CGrid.NumCar = "005015015010020002010010012005005005005015"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                   0 1 2 3 4 5                       6                                           7                                         8                                  9 0 1 2                         3
            CGrid.Decimales = "000000000000" & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Unidades.ToString.PadLeft(2, "0") & vDecimales.Costo.ToString.PadLeft(2, "0") & "02020202" & vDecimales.TotLineaVenta.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                01234567890123
            CGrid.Alinear = "20020211111111"
            CGrid.AlinearCab = "22222222222222"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                  01234567890123
            CGrid.TipoCampo = "AAAFAANNNNNNNN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGrid.NumCol = 16
            CGrid.ColInvisible = 2

            CGrid.Config_Grid()

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            Grid.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To Grid.Cols - (CGrid.ColInvisible + 1)
                vAncho = vAncho + Grid.ColumnCollection(i).Width
            Next
            Grid.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

            '---- colocar controles de totales --------------------------
            aNum(0).Width = Grid.ColumnCollection(vCTot).Width + 1 + 16
            aNum(0).Left = Grid.ColumnCollection(vCTot).Left + Grid.Left
            aNum(0).Top = Grid.Top + Grid.Height - 1
            pnTotal.Left = aNum(0).Left - pnTotal.Width
            pnTotal.Top = aNum(0).Top + 1
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Panel1.Visible = False

    End Sub


#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub

    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        Try
            If String.IsNullOrEmpty(DestinoListado) Then
                If fnDialogoSeleccionaImpresora(3, 8) = True Then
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

    Private Sub sbImprimirTotal()

        Try

            LP.Totales.ColumnasTotal = vCITot.ToString.PadLeft(2, "0")
            LP.Totales.Detalle = aNum(0).Value

            LP.Totales.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Derecha

            LP.Totales.TotTexto = "Total Recepciones: "
            LP.Totales.Linea = True
            LP.ImprimeTotal(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbLecturaImpresion_Documento()

        Try

            If Grid(1, vCINPed) = "" Then
                MsgBox("La consulta no tiene registros para imprimir.", MsgBoxStyle.Exclamation)
                Exit Sub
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

            sbIniciarValoresLogLOPD(LP, Name, "Consulta de Recepciones", peImpr.Email)
            '================================================================================

            LP.CancelaListado = False
            LP.Apaisado = True
            LP.Pantalla = False

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            For i As Integer = 1 To Grid.Rows - 1
                If vCancela_Impresion = True Then Exit For
                If LP.HojasTotales = 0 Then sbCabecera_Documento()
                If Grid(i, vCNPed) = "" Then Exit For

                LP.Col(vCINPed, 0).Detalle = Grid(i, vCNPed)
                LP.Col(vCIDoc, 0).Detalle = Grid(i, vCDoc)
                LP.Col(vCIFec, 0).Detalle = Grid(i, vCFec)
                LP.Col(vCIRef, 0).Detalle = Grid(i, vCRef)
                LP.Col(vCIDes, 0).Detalle = Grid(i, vCDes)
                LP.Col(vCIAl, 0).Detalle = Grid(i, vCAl)
                LP.Col(vCIUPed, 0).Detalle = Grid(i, vCUPed)
                LP.Col(vCIURec, 0).Detalle = Grid(i, vCURec)
                LP.Col(vCIPre, 0).Detalle = Grid(i, vCPrec)
                LP.Col(vCIDt1, 0).Detalle = Grid(i, vCDt1)
                LP.Col(vCIDt2, 0).Detalle = Grid(i, vCDt2)
                LP.Col(vCIDt3, 0).Detalle = Grid(i, vCDt3)
                LP.Col(vCIDt4, 0).Detalle = Grid(i, vCDt4)
                LP.Col(vCITot, 0).Detalle = Grid(i, vCTot)

                LP.ImprimeDetalle(0)
            Next

            sbImprimirTotal()

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaImpresion_Referencia()

        Try

            If Grid(1, vCINPed) = "" Then
                MsgBox("La consulta no tiene registros para imprimir.", MsgBoxStyle.Exclamation)
                Exit Sub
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

            sbIniciarValoresLogLOPD(LP, Name, "Consulta de Recepciones", peImpr.Email)
            '================================================================================

            LP.CancelaListado = False
            LP.Pantalla = False
            LP.Apaisado = True

            LP.IniciarListado(vImpresoraListador.Impresora, vImpresoraListador.PrintableArea, vImpresoraListador.PaperSize)

            If LP.CancelaListado = True Then
                LP.FinListado()
                Exit Sub
            End If

            For i As Integer = 1 To Grid.Rows - 1
                If vCancela_Impresion = True Then Exit For
                If LP.HojasTotales = 0 Then sbCabecera_Referencia()
                If Grid(i, vCNPed) = "" Then Exit For

                LP.Col(vCIPro, 0).Detalle = Grid(i, vCPro) & "-" & Grid(i, vCNomPro)
                LP.Col(vCINPed, 0).Detalle = Grid(i, vCNPed)
                LP.Col(vCIDoc, 0).Detalle = Grid(i, vCDoc)
                LP.Col(vCIFec, 0).Detalle = Grid(i, vCFec)
                LP.Col(vCIRef, 0).Detalle = Grid(i, vCRef)
                LP.Col(vCIDes, 0).Detalle = Grid(i, vCDes)
                LP.Col(vCIAl, 0).Detalle = Grid(i, vCAl)
                LP.Col(vCIUPed, 0).Detalle = Grid(i, vCUPed)
                LP.Col(vCIURec, 0).Detalle = Grid(i, vCURec)
                LP.Col(vCIPre, 0).Detalle = Grid(i, vCPrec)
                LP.Col(vCIDt1, 0).Detalle = Grid(i, vCDt1)
                LP.Col(vCIDt2, 0).Detalle = Grid(i, vCDt2)
                LP.Col(vCIDt3, 0).Detalle = Grid(i, vCDt3)
                LP.Col(vCIDt4, 0).Detalle = Grid(i, vCDt4)
                LP.Col(vCITot, 0).Detalle = Grid(i, vCTot)

                LP.ImprimeDetalle(0)
            Next

            sbImprimirTotal()

            LP.FinListado()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            LP.ListadoEnCurso = 1
        End Try

    End Sub

    Private Sub sbLecturaSQL(pFiltroDocumento As Boolean, ByVal vDesdeFecha As String, ByVal vHastaFecha As String)
        Dim vTotal As Double = 0
        Dim vLineaGrid As Integer = 0
        Dim vFiltroProveedor As String = ""
        Dim vFiltroFecha As String = ""
        Dim vFiltroAlmacen As String = ""
        Dim vFiltro As String = ""
        Dim vSQL As String = ""
        Dim vSQLNombrePro As String = "(select NombreComercial from " & lsTablas(iPro).Tabla_Parseada & " where codigo=dr.Proveedor) AS NombreProveedor"
        Dim vTabla As String = fnQuitarEmpresaAñoTabla(lsTablas(iDRec).Tabla)
        Dim vTablaPedido As String = fnQuitarEmpresaAñoTabla(lsTablas(iDPPro).Tabla)

        '------------------------------------------------

        If pFiltroDocumento = True Then
            '---- comprobar fechas --------------------------
            If IsDate(aFec(0).Text) = False Then aFec(0).Text = Now.ToString("dd/MM/yyyy")
            If IsDate(aFec(1).Text) = False Then aFec(1).Text = Now.ToString("dd/MM/yyyy")
            vFiltroProveedor = IIf(aAlf(0).Texto = "*****", "", " AND Proveedor='" & aAlf(0).Texto & "'")
            vFiltro = "numero>='" & aAlf(1).Texto & "' and numero<='" & aAlf(2).Texto & "'"
            vFiltroFecha = "FechaRecep>=" & fnValidaFecha(aFec(0).Text, SentidoFecha.F_Grabar) & " And FechaRecep<=" & fnValidaFecha(aFec(1).Text, SentidoFecha.F_Grabar)
        Else
            '---- comprobar fechas --------------------------
            If IsDate(aFec(2).Text) = False Then aFec(2).Text = Now.ToString("dd/MM/yyyy")
            If IsDate(aFec(3).Text) = False Then aFec(3).Text = Now.ToString("dd/MM/yyyy")
            '------------------------------------------------
            vFiltroProveedor = IIf(aAlf(3).Texto = "*****", "", " AND Proveedor='" & aAlf(3).Texto & "'")
            vFiltro = "referencia>='" & aAlf(4).Texto & "' and referencia<='" & aAlf(5).Texto & "'"
            vFiltroFecha = "FechaRecep>=" & fnValidaFecha(aFec(2).Text, SentidoFecha.F_Grabar) & " And FechaRecep<=" & fnValidaFecha(aFec(3).Text, SentidoFecha.F_Grabar)
        End If

        '---- FILTRO ALMACEN --------------------
        For a As Integer = 0 To lstAlmacenes.CheckedItems.Count - 1
            If a = 0 Then
                vFiltroAlmacen = " AND ("
            Else
                vFiltroAlmacen = vFiltroAlmacen & " OR "
            End If
            vFiltroAlmacen = vFiltroAlmacen & "Almacen='" & lstAlmacenes.CheckedItems(a).ToString.Substring(0, 2) & "'"
        Next a

        If vFiltroAlmacen.Trim <> "" Then
            vFiltroAlmacen = vFiltroAlmacen & ")"
        End If
        '----------------------------------------

        CGrid.Borra_Grid()
        Grid.ScrollBars = ScrollBars.None
        Grid.EndUpdate()
        Grid.Rows = 1000000
        Grid.BeginUpdate()

        fnAbreTablaAuxLocal(lsTablasLocal(iAux1), iDRec)

        For i As Short = vDesdeFecha To vHastaFecha
            Dim vSQLUnidadesPedidas As String = "isnull((select unidades from [" & fnComponerNombreTabla(vTablaPedido, i.ToString) & "] where serie=SUBSTRING(dr.NumPedido,1,3) and numero=SUBSTRING(dr.NumPedido,5,6) and linea=dr.lineapedido and año=dr.anopedido),0) as unidadesPedidas"

            If fnExisteTabla(fnComponerNombreTabla(vTabla, i.ToString)) = True Then 'Comprobar si existe la tabla
                vSQL = "SELECT *," & vSQLNombrePro & "," & vSQLUnidadesPedidas & " FROM [" & fnComponerNombreTabla(vTabla, i.ToString) & "] dr WHERE " & vFiltro & " and " & vFiltroFecha & vFiltroProveedor & vFiltroAlmacen & " order by FechaRecep,Numero,Referencia"

                Cursor = Cursors.WaitCursor

                Try
                    lsTablasLocal(iAux1).Lector_Cargar(vSQL)
                    If IsNothing(lsTablasLocal(iAux1).Lector) = False Then
                        Do Until lsTablasLocal(iAux1).Lector.Read = False
                            vLineaGrid = vLineaGrid + 1

                            If lsTablasLocal(iAux1).Lector("TipoDocu") = "R" Then
                                Grid(vLineaGrid, vCNPed) = lsTablasLocal(iAux1).Lector("AnoPedido") & "/" & lsTablasLocal(iAux1).Lector("NumPedido")
                                Grid(vLineaGrid, vCUPed) = IIf(lsTablasLocal(iAux1).Lector("unidadesPedidas") = 0, "", lsTablasLocal(iAux1).Lector("unidadesPedidas")) 'unidades pedidas
                            Else
                                Select Case lsTablasLocal(iAux1).Lector("AnoPedido")
                                    Case "10" 'compra
                                        Grid(vLineaGrid, vCNPed) = "Compra"

                                    Case "20" 'decolucion
                                        Grid(vLineaGrid, vCNPed) = "Devolución"

                                    Case "30" 'Entrada ajuste
                                        Grid(vLineaGrid, vCNPed) = "Entrada Ajuste"

                                    Case "40" 'salida ajuste
                                        Grid(vLineaGrid, vCNPed) = "Salida Ajuste"
                                End Select
                            End If

                            Grid(vLineaGrid, vCDoc) = lsTablasLocal(iAux1).Lector("numero")
                            Grid(vLineaGrid, vCFec) = fnValidaFecha(lsTablasLocal(iAux1).Lector("FechaRecep"), SentidoFecha.F_Leer)
                            Grid(vLineaGrid, vCRef) = lsTablasLocal(iAux1).Lector("referencia")
                            Grid(vLineaGrid, vCAl) = lsTablasLocal(iAux1).Lector("Almacen")
                            Grid(vLineaGrid, vCUPed) = IIf(lsTablasLocal(iAux1).Lector("unidadesPedidas") = 0, "", lsTablasLocal(iAux1).Lector("unidadesPedidas")) 'unidades Pedidas
                            Grid(vLineaGrid, vCURec) = IIf(lsTablasLocal(iAux1).Lector("unidades") = 0, "", lsTablasLocal(iAux1).Lector("unidades")) 'unidades recibidas
                            Grid(vLineaGrid, vCPrec) = IIf(lsTablasLocal(iAux1).Lector("precio") = 0, "", lsTablasLocal(iAux1).Lector("precio"))
                            Grid(vLineaGrid, vCDt1) = IIf(lsTablasLocal(iAux1).Lector("Dto1") = 0, "", lsTablasLocal(iAux1).Lector("Dto1"))
                            Grid(vLineaGrid, vCDt2) = IIf(lsTablasLocal(iAux1).Lector("Dto2") = 0, "", lsTablasLocal(iAux1).Lector("Dto2"))
                            Grid(vLineaGrid, vCDt3) = IIf(lsTablasLocal(iAux1).Lector("Dto3") = 0, "", lsTablasLocal(iAux1).Lector("Dto3"))
                            Grid(vLineaGrid, vCDt4) = IIf(lsTablasLocal(iAux1).Lector("Dto4") = 0, "", lsTablasLocal(iAux1).Lector("Dto4"))
                            Grid(vLineaGrid, vCTot) = IIf(lsTablasLocal(iAux1).Lector("ImporteLinea") = 0, "", lsTablasLocal(iAux1).Lector("ImporteLinea"))
                            Grid(vLineaGrid, vCDes) = lsTablasLocal(iAux1).Lector("Descripcion")
                            Grid(vLineaGrid, vCPro) = lsTablasLocal(iAux1).Lector("Proveedor")
                            Grid(vLineaGrid, vCNomPro) = lsTablasLocal(iAux1).Lector("NombreProveedor")

                            vTotal = vTotal + lsTablasLocal(iAux1).Lector("ImporteLinea")
                        Loop
                    End If

                    aNum(0).Text = vTotal

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

                lsTablasLocal(iAux1).Lector_Cerrar()
            End If
        Next i

        fnCierraTablaAux(lsTablasLocal(iAux1))

        Grid.EndUpdate()

        If CGrid.NumLineas > vLineaGrid + 1 Then
            Grid.Rows = CGrid.NumLineas
        Else
            Grid.Rows = vLineaGrid + 1
        End If

        '---- scroll -------------------------
        If Grid.Rows > CGrid.NumLineas Then
            Grid.ScrollBars = ScrollBars.Vertical
            aNum(0).Width = Grid.ColumnCollection(vCTot).Width
        Else
            aNum(0).Width = Grid.ColumnCollection(vCTot).Width + 1 + 16
        End If
        '------------------------------------

        Grid.Row = 1

        Cursor = Cursors.Default

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try

            Limpia_Campos_Arrays(bPrimero) 'sicoform        
            CGrid.Borra_Grid()
            aNum(0).Width = Grid.ColumnCollection(vCTot).Width + 1 + 16
            pnDesProveedorD.Text = "(*****) - Todos los Proveedores"
            pnDesProveedorR.Text = "(*****) - Todos los Proveedores"

            If Tab.SelectedIndex = 0 Then 'por documento
                aAlf(0).Focus()
            Else 'por referencia
                aAlf(3).Focus()
            End If

            aFec(0).Text = DateAdd(DateInterval.Month, -1, Now.Date)
            aFec(1).Text = Now.Date

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 0, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)
        peImpr.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 24, False)

        ' Pongo el Acceso del Articulo
        fnMira_Acceso(eTipoAcceso.Acceso, 3, 8)

    End Sub

#End Region

End Class
