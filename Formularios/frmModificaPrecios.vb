Public Class frmModificaPrecios
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    Dim peF2Pro As ePermisosEspeciales
    Dim peF2Art As ePermisosEspeciales

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim vRegArti As DataRow

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim Vsql As String = ""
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


    Private Sub frmModificaPrecios_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0, 2
                aAlf(0).Text = "" : aAlf(1).Text = "" : aAlf(2).Text = ""
                aNum(0).Text = "" : aNum(1).Text = "" : aAlf(3).Text = ""
                Precio_00.Text = "" : Precio_01.Text = "" : C_Barras.Text = ""
                pnDesProveedor.Text = "" : pnDesFamiliaPro.Text = "" : Refpro.Text = "" : pnDesFamilia.Text = ""

        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Proveedor
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                pnDesProveedor.Text = lsTablas(iPro).Leer_Registro_Libre(lsTablas(iPro).Tabla, "NombreComercial", "Codigo='" & aAlf(vIndice).Text & "'")
                If lsTablas(iPro).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesProveedor.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If


            Case 1 'Referencia
                If aAlf(vIndice).FocoSiguiente <> aNum(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                pnDesFamiliaPro.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Text = ""
                    pnDesFamiliaPro.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                Else
                    Leer_Datos(aAlf(0).Text, aAlf(1).Text)

                End If

        End Select

    End Sub


    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0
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



            Case 1 'referencia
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
                    aNum(0).Focus()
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
                    Focor.Focus()
                Else
                    aAlf(vIndice).Focus()
                End If
        End Select

    End Sub

    Private Sub Focor_GotFocus(sender As Object, e As EventArgs) Handles Focor.GotFocus
        If aAlf(2).Text = "" Then aAlf(2).Focus() : Exit Sub
        pnDesFamilia.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(2).Text & "'")
        If lsTablas(iArt).Status = 4 Then
            aAlf(vIndice).Text = ""
            pnDesFamilia.Text = ""
            aAlf(vIndice).Focus() : Exit Sub
        Else
            Leer_Datos("", aAlf(2).Text)
        End If

    End Sub

    Private Sub FocoG_GotFocus(sender As Object, e As EventArgs) Handles FocoG.GotFocus
        Try
            If Tab.SelectedIndex = 0 Then
                Graba_Datos(aAlf(1).Text)
            Else
                Graba_Datos(aAlf(2).Text)
            End If

            lsTablas(iAux1).MoveNext()

            Pon_Datos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Sub Leer_Datos(ByVal vPro As String, Vref As String)
        Dim vOrder As String = ""
        Try

            fnAbreTablaAux(iAux1, iArt, Me.Name)

            If vPro = "" Then
                Vsql = "Referencia>='" & Vref & "'"
                vOrder = "Referencia"
            Else
                Vsql = "Proveedor='" & vPro & "' and  referencia>='" & Vref & "'"
                vOrder = "Proveedor,Referencia"
            End If


            lsTablas(iAux1).Campos = "*"
            lsTablas(iAux1).Filtro = Vsql
            lsTablas(iAux1).Ordenacion = vOrder
            lsTablas(iAux1).AbreTabla()
            If lsTablas(iAux1).Status = 0 Then
                lsTablas(iAux1).MoveFrist()
            End If

            Pon_Datos()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub Pon_Datos()
        Try



            If lsTablas(iAux1).Status <> 0 Then
                If Tab.SelectedIndex = 0 Then
                    aAlf(0).Focus() : Exit Sub
                Else
                    aAlf(2).Focus() : Exit Sub
                End If
            End If


            If Tab.SelectedIndex = 0 Then
                aAlf(1).Text = lsTablas(iAux1).Fila("referencia")
                pnDesFamiliaPro.Text = lsTablas(iAux1).Fila("Descripcion")
            Else
                aAlf(2).Text = lsTablas(iAux1).Fila("referencia")
                pnDesFamilia.Text = lsTablas(iAux1).Fila("Descripcion")
            End If
            Refpro.Text = lsTablas(iAux1).Fila("RefProveedor")
            Precio_00.Value = lsTablas(iAux1).Fila("PrecioVenta")
            Precio_01.Value = lsTablas(iAux1).Fila("Minimo")
            C_Barras.Text = lsTablas(iAux1).Fila("CodBarras")
            U_Medida.Text = lsTablas(iAux1).Fila("Unidad_Medida")
            U_Caja.Value = lsTablas(iAux1).Fila("Unidades_Caja")
            aNum(0).Value = lsTablas(iAux1).Fila("PrecioVenta")
            aNum(1).Value = lsTablas(iAux1).Fila("Minimo")
            aAlf(3).Text = lsTablas(iAux1).Fila("CodBarras")
            Umedida.Text = lsTablas(iAux1).Fila("Unidad_Medida")
            aNum(2).Value = lsTablas(iAux1).Fila("Unidades_Caja")
            aNum(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

    End Sub

    Sub Graba_Datos(ByVal vRefe As String)

        Try

            If lsTablas(iArt).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iArt).Tabla_Parseada &
                                            " SET PrecioVenta=" & Replace(aNum(0).Value, ",", ".") & "," &
                                            " Minimo=" & Replace(aNum(1).Value, ",", ".") & "," &
                                            " CodBarras='" & aAlf(3).Text & "'," &
                                            " Unidad_Medida='" & Umedida.Text & "'," &
                                            " Unidades_Caja=" & Replace(aNum(2).Value, ",", ".") &
                                            " WHERE referencia='" & vRefe & "'") = False Then
                MsgBox("Error al actualizar El Articulo." & vbCrLf & lsTablas(iArt).ErrorDesc, MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region




#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Select Case vIndice
            Case 0 'impresora

            Case 1 'pantalla

            Case 2 ' Fin                
                Me.Close()
                Exit Sub
        End Select



        Select Case TAB.SelectedIndex
            Case 0 'Proveedor
                aAlf(0).Focus()
            Case 1 'Referencia
                aAlf(2).Focus()
        End Select

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------

            sbMirarPermisosEspeciales() 'LOPD

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub


            Precio_00.NumDecimales = vDecimales.Venta
            Precio_01.NumDecimales = vDecimales.Unidades
            aNum(0).NumDecimales = vDecimales.Venta
            aNum(1).NumDecimales = vDecimales.Unidades
            Umedida.Items.Add("Unidades")
            Umedida.Items.Add("Cajas")
            Umedida.SelectedIndex = 0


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






#Region "Tabs"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Select Case TAB.SelectedIndex
            Case 0 'Por Familia
                aAlf(0).Focus()

            Case 1 'Por Proveedor                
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



#End Region



#Region "Procedimientos"


    Private Sub sbMirarPermisosEspeciales()
        ' Aquí se mira si tiene permisos para hacer F2, F3, F5
        ' y Si hay que enviar un email al Supervisor cada vez que haga un F2, F3, F5

        peF2Art.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Art_BusquedaF2, False)
        peF2Art.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 10, False)
        peF2Pro.Acceso = fnMira_Acceso(eTipoAcceso.Acceso, 1, vMenusAccesosLOPD.Pro_BusquedaF2, False)
        peF2Pro.Email = fnMira_Acceso(eTipoAcceso.Acceso, 14, 4, False)

        ' Pongo el Acceso
        fnMira_Acceso(eTipoAcceso.Acceso, 1, 19)

    End Sub




#End Region



End Class