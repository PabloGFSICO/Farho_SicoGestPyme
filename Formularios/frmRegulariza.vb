Public Class frmRegulariza
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short

    Dim vSQLLectura As SqlClient.SqlDataReader
    Dim vSQL As String = ""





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





#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Actualiza
                    sbLectura()
                    Me.Close()
                    Exit Sub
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

            Total.Text = "" : Actual.Text = ""

            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            Lb.Texto = "Orden del Proceso" & vbCrLf & "1º Iguala la Cantidad Actual a Inicial Año" & vbCrLf & "2º Actualiza las Compras" & vbCrLf & "3º Actualiza las Ventas" & vbCrLf & "4º Regulariza P.M.Costo ( Si se Selecciona )"

            '---- Cargar almacenes ---------------------------------------------
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        If lsTablas(iAlm).Fila("Actualiza") = True Then
                            lstAlmacenes.Items.Add(lsTablas(iAlm).Fila("codigo") & " - " & lsTablas(iAlm).Fila("Nombre"), True)
                        End If
                    End If
                        lsTablas(iAlm).MoveNext()
                Loop
            End If
            '-------------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        If MsgBox(" ? ATENCION ¿ Debe Hacer una Copia de Seguridad" + Chr(10) + Chr(13) + "               Antes de ejecutar este Proceso", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
            Me.Close()
            Exit Sub
        End If


        Cursor = Cursors.Default

    End Sub

#End Region



    '========================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try
            fnAbreTablaAux(iAux2, iCRec, Me.Name)

            fnAbreTablaAux(iAuxStk, IArAl, Me.Name)

            fnAbrirTablas = True
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"


    Private Sub sbLectura()
        Total.Text = "" : Actual.Text = ""

        Try
            Cursor = Cursors.WaitCursor
            Application.DoEvents()

            lsTablas(IregulaPmc).VaciarTabla(lsTablas(IregulaPmc).Tabla)
            vFiltroAlmacen = ""
            '---- Almacenes -------------------            
            For i As Integer = 0 To lstAlmacenes.Items.Count - 1
                If lstAlmacenes.GetItemChecked(i) = True Then
                    If vFiltroAlmacen = "" Then
                        vFiltroAlmacen = " (almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    Else
                        vFiltroAlmacen = vFiltroAlmacen & " OR almacen='" & lstAlmacenes.Items(i).ToString.Substring(0, 2) & "'"
                    End If
                End If
            Next
            If vFiltroAlmacen <> "" Then
                vFiltroAlmacen = vFiltroAlmacen & ")"

                If aChk(1).Checked = True Then
                    sbCrea_IPmcmedio(PGB, Mensaje, Total, Actual)
                    sbRegulariza_PMC(PGB, Mensaje, Total, Actual)
                    Exit Sub
                End If

                If aChk(0).Checked = True Then
                    sbRegulariza_Almacen(PGB, Mensaje, Total, Actual)
                End If



            End If




        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default
        Application.DoEvents()



    End Sub

#End Region




End Class