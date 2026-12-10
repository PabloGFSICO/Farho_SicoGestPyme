Imports Microsoft.Office.Interop

Public Class frmBorrapreciotarifa


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim vCheck As Boolean = False
    Dim Mete As Boolean
    Dim ngrup As Integer
    Dim Vsql As SqlClient.SqlDataReader
    Dim vCadenaSQL As String

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"



    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()


    End Sub

#End Region






#Region "Eventos Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick
        Try
            Select Case oBar.SelectedIndex
                Case 3 'Borra
                    Borra_Tarifa_Precios()
                Case 2 'SALIR                                
                    Close()
                    Exit Select
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try


    End Sub

#End Region



#Region "Eventos del Formulario"

    Private Sub me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

            '---- CERRAR TABLAS ----------------------
            sbCerrarTablas(Me)
            '-----------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
    End Sub

    Private Sub me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            vSalir = False

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------
            Carga_Listas()


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If
    End Sub

#End Region

    Sub Carga_Listas()

        Dim Vselect As String = "( Select Nombre from " & lsTablas(iTar).Tabla_Parseada & " Where Codigo=p.Tarifa ) as DesTarifa"

        LIst1.Items.Clear()


        vCadenaSQL = "Select DISTINCT Tarifa as codigo, " & Vselect & " from " & lsTablas(iPre).Tabla_Parseada & " p"

        Vsql = lsTablas(iPre).SeleccionarSQLaDataReader(vCadenaSQL)

        Try
            If IsNothing(Vsql) = False Then
                Do Until Vsql.Read = False
                    LIst1.Items.Add(Vsql.Item("Codigo").ToString.Trim & " - " & Vsql.Item("Destarifa"))
                Loop
                Vsql.Close()
                Vsql = Nothing
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
        Cursor = Cursors.Default

    End Sub

    Sub Borra_Tarifa_Precios()

        Cursor = Cursors.Arrow
        Try
            For i As Integer = 0 To LIst1.CheckedItems.Count - 1

                lsTablas(iPre).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iPre).Tabla_Parseada & " WHERE Tarifa='" & fnLeft(LIst1.CheckedItems.Item(i), 2) & "'")

            Next

            Carga_Listas()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub
End Class
