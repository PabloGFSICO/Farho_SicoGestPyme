Public Class frmCopiadtos


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim Vsql As SqlClient.SqlDataReader
    Dim vCadenaSQL As String
    Dim vIndice As Short
    Dim vCheck As Boolean = False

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
                Case 0
                    Marcatodos()
                Case 1
                    Desmarca()
                Case 3 'GUARDAR                                       
                    Copia_Dtos()
                    Desmarca()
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

    Private Sub frmRenumeragrupos_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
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

    Private Sub frmRenumeragrupos_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
    End Sub

    Private Sub frmRenumeragrupos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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

    Private Sub frmRenumeragrupos_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If
    End Sub

#End Region

    Sub Carga_Listas()

        LIst1.Items.Clear()

        vCadenaSQL = "Select * FROM [" & lsTablas(iCli).Tabla & "]  where Codigo <> '" & vTraspasa & "' ORDER BY Codigo"

        Vsql = lsTablas(iCli).SeleccionarSQLaDataReader(vCadenaSQL)

        Try

            If IsNothing(Vsql) = False Then
                Do Until Vsql.Read = False
                    If Vsql.Item("Nombrecomercial").ToString.Trim <> "" Then
                        LIst1.Items.Add(Vsql.Item("Codigo").ToString.Trim & "-" & Vsql.Item("Nombrecomercial").ToString.Trim)
                    Else
                        LIst1.Items.Add(Vsql.Item("Codigo").ToString.Trim & "-" & Vsql.Item("Razonsocial").ToString.Trim)
                    End If
                Loop
                Vsql.Close()
                Vsql = Nothing
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub

    Sub Marcatodos()
        If LIst1.Items.Count = 0 Then Exit Sub
        For i = 0 To LIst1.Items.Count - 1
            LIst1.SetItemChecked(i, True)
        Next i
        LIst1.SelectedIndex = 0
    End Sub

    Sub Desmarca()
        If LIst1.Items.Count = 0 Then Exit Sub
        For i = 0 To LIst1.Items.Count - 1
            LIst1.SetItemChecked(i, False)
        Next i
        LIst1.SelectedIndex = 0
    End Sub


    Sub Copia_Dtos()

        If vCopiaDtosFam = False Then
            Dim datos As DataSet = lsTablas(iDtCliArt).SeleccionarSQLaDataSet("SELECT * FROM " & lsTablas(iDtCliArt).Tabla_Parseada & " WHERE Cliente='" & vTraspasa & "'")
            Try
                For i As Integer = 0 To LIst1.CheckedItems.Count - 1

                    If lsTablas(iDtCliArt).DsetCorrecto(datos) Then
                        For idatos As Integer = 0 To datos.Tables(0).Rows.Count - 1
                            Graba_Dtos(fnLeft(LIst1.CheckedItems.Item(i), 5), datos.Tables(0).Rows(idatos))
                        Next

                    End If
                Next
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try
        Else
            Dim datos As DataSet = lsTablas(iDtFaCli).SeleccionarSQLaDataSet("SELECT * FROM " & lsTablas(iDtFaCli).Tabla_Parseada & " WHERE Cliente='" & vTraspasa & "' and Proveedor='" & vTraspasa1 & "'")
            Try
                For i As Integer = 0 To LIst1.CheckedItems.Count - 1

                    If lsTablas(iDtFaCli).DsetCorrecto(datos) Then
                        For idatos As Integer = 0 To datos.Tables(0).Rows.Count - 1
                            Graba_Dtos_Familia(fnLeft(LIst1.CheckedItems.Item(i), 5), datos.Tables(0).Rows(idatos))
                        Next

                    End If
                Next
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

        End If

    End Sub

    Sub Graba_Dtos(ByVal vCli As String, fila As DataRow)
        Dim vExiste As Boolean = False

        Try


            If lsTablas(iDtCliArt).GetEqual("Cliente='" & vCli & "' and Referencia='" & fila("Referencia").ToString & "'") = False Then
                lsTablas(iDtCliArt).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iDtCliArt).Fila("Cliente") = vCli
            lsTablas(iDtCliArt).Fila("Referencia") = fila("Referencia").ToString
            lsTablas(iDtCliArt).Fila("Dto") = fila("Dto")
            lsTablas(iDtCliArt).Fila("Dto2") = fila("Dto2")
            lsTablas(iDtCliArt).Fila("Dto3") = fila("Dto3")
            lsTablas(iDtCliArt).Fila("Precio") = fila("Precio")

            If vExiste = False Then
                lsTablas(iDtCliArt).Insert()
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

    Sub Graba_Dtos_Familia(ByVal vCli As String, fila As DataRow)
        Dim vExiste As Boolean = False

        Try


            If lsTablas(iDtFaCli).GetEqual("Cliente='" & vCli & "' and Proveedor='" & fila("Proveedor").ToString & "' and Familia='" & fila("Familia").ToString & "'") = False Then
                lsTablas(iDtFaCli).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iDtFaCli).Fila("Cliente") = vCli
            lsTablas(iDtFaCli).Fila("Proveedor") = fila("Proveedor").ToString
            lsTablas(iDtFaCli).Fila("Familia") = fila("Familia").ToString
            lsTablas(iDtFaCli).Fila("Dto") = fila("Dto")
            lsTablas(iDtFaCli).Fila("Dto2") = fila("Dto2")
            lsTablas(iDtFaCli).Fila("Dto3") = fila("Dto3")
            lsTablas(iDtFaCli).Fila("Precio") = fila("Precio")

            If vExiste = False Then
                lsTablas(iDtFaCli).Insert()
            Else
                lsTablas(iDtFaCli).Update()
            End If

            If lsTablas(iDtFaCli).Status <> 0 Then
                sbERRORES(lsTablas(iDtFaCli), Name)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub


End Class
