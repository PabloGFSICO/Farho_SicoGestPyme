Public Class frmStock
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean
    Dim vReg As DataRow

    Dim vSQLLectura As SqlClient.SqlDataReader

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
                aAlf(0).Text = "" : aCbo(0).SelectedIndex = 0 : pnDesFamilia.Text = "" : aAlf(0).Tag = ""
                For i = 0 To aNum.Count - 1 : aNum(i).Text = "" : Next i

        End Select
    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus
        vIndice = aAlf.Index(sender)

        Select Case vIndice

            Case 0 'Articulos
                If aAlf(vIndice).FocoSiguiente <> aCbo(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                pnDesFamilia.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "Descripcion", "Referencia='" & aAlf(vIndice).Text & "'")
                If lsTablas(iArt).Status = 4 Then
                    aAlf(vIndice).Focus() : Exit Sub
                End If

        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0 'Articulos
                    vIdxTablaBusca = iArt

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aCbo(0).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region



#Region "Num"

    Private Sub me_aNum_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aNum_SicoText_OnGotFocus
        vIndice = aNum.Index(sender)
        aNum(vIndice).SelectionStart_Texto = 0

        Select Case vIndice
            Case 2
                vReg = lsTablas(IArAl).LeerRegistro_GetRow(lsTablas(IArAl).Tabla, "referencia='" & aAlf(0).Text & "' AND Almacen='" & fnLeft(aCbo(0).Text, 2) & "'")
                If IsNothing(vReg) = False Then
                    aAlf(0).Tag = vReg("Id")
                    aNum(0).Value = vReg("StockInicial")
                    aNum(1).Value = vReg("StockActual")
                    aNum(2).Text = ""
                    aNum(3).Text = ""
                End If


        End Select

    End Sub

#End Region
#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Impresora
                    If IsNumeric(aAlf(0).Tag) = True Then sbActualiza()
                    aAlf(0).Focus()
                Case 1 'Fin
                    Me.Close()
                    Exit Sub
            End Select



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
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


            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        aCbo(0).Items.Add(lsTablas(iAlm).Fila("Codigo") & "-" & lsTablas(iAlm).Fila("Nombre"))
                    End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            If aCbo(0).Items.Count > 0 Then aCbo(0).SelectedIndex = 0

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

    Private Sub sbActualiza()

        Dim vSQLCommand As New SqlClient.SqlCommand("UPDATE " & lsTablas(IArAl).Tabla_Parseada &
                                         " SET StockInicial=" & Replace(aNum(2).Value, ",", ".") & ", StockActual=" & Replace(aNum(3).Value, ",", ".") &
                                         " WHERE referencia='" & aAlf(0).Text & "' and almacen='" & fnLeft(aCbo(0).Text, 2) & "'", sqlConexion)


        Try
            If vSQLCommand.ExecuteNonQuery() = 0 Then 'si no existe el registro se crea
                vSQLCommand.CommandText = "INSERT INTO " & lsTablas(IArAl).Tabla_Parseada & " (Referencia," &
                                                                                             " Almacen," &
                                                                                             " StockInicial," &
                                                                                             " StockActual)" &
                                                                                   " VALUES('" & aAlf(0).Text & "'," &
                                                                                           "'" & fnLeft(aCbo(0).Text, 2) & "'," &
                                                                                           "'" & aNum(2).Value & "'," &
                                                                                           "'" & aNum(3).Value & "')"
                sbGrabarSicoLog("modSicoGest", "Cambia Datos Manuales Stock", "[Almacen=" & aCbo(0).Text & "][Referencia=" & aAlf(0).Text & "][Cantidad Inicial=" & aNum(2).Value & "  ] Cantidad Actual=" & aNum(3).Value & "]")
            Else
                sbGrabarSicoLog("modSicoGest", "Cambia Datos Manuales Stock", "[Almacen=" & aCbo(0).Text & "][Referencia=" & aAlf(0).Text & "][Cantidad Inicial=" & aNum(2).Value & "  ] Cantidad Actual=" & aNum(3).Value & "]")
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub


#End Region




End Class