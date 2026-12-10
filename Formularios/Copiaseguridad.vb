Imports System.IO




Public Class Copiaseguridad
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    '********************************************** 
    ' Declaracion de los arrays para los controles 
    '**********************************************
    Private vIndice As Short
    '**********************************************
    Dim startPath As String
    Dim zipPath As String
    Dim NomZip As String
    Dim czip As New SicoClases.ZIP.SicoZip()

#End Region


        ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Property sourceFiles As Object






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
                    Case 0 'Pantalla                

                    Case 1 'Fin
                        Me.Close()
                        Exit Sub

                    Case 2 'Impresora
                End Select

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)

            End Try
        End Sub
#End Region


#Region "Formulario"

        Private Sub me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            Try
                '---- Hacemos que se usen los arrays de controles ----
                Me.UsarArrysControles = True
                Me.InicializarArraysControles()
                sbConfigurar_ArraysCtrl()
                '-----------------------------------------------------
                Tab.SelectTab(0)

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)

            End Try

        End Sub

        Private Sub me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

            Try
                sbEliminar_Manejadores_Eventos()
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

        End Sub

#End Region


        Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick
            Try
                Select Case aAlf.Index(sender)
                    Case 0 ' Busca Directorio
                        FolderDialog.ShowDialog()
                        aAlf(0).Text = FolderDialog.SelectedPath

                    Case 1 ' Busca Directorio
                        FolderDialog.ShowDialog()
                        aAlf(1).Text = FolderDialog.SelectedPath


                End Select
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try



        End Sub



        Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click
            vIndice = Tab.SelectedIndex
            Try
                Select Case vIndice
                    Case 0
                        Tab.SelectTab(0)
                        Alf_00.Focus()
                    Case 1
                        Tab.SelectTab(1)
                        Alf_01.Focus()
                End Select

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)

            End Try
        End Sub





        Private Sub Bt_01_Click(sender As System.Object, e As System.EventArgs) Handles Bt_01.Click



        If aAlf(0).Text = "" Then aAlf(0).Focus() : Exit Sub

            Cursor = Cursors.WaitCursor

        Try

            startPath = vDirectorio & "\Archivo Documental"
            zipPath = aAlf(0).Text & "\Archivo_Documental.zip"

            ' Compruebo si existe para borralo
            If Not System.IO.Directory.Exists(zipPath) Then
                System.IO.File.Delete(zipPath)
            End If

            czip.ComprimeCarpeta(startPath, aAlf(0).Text & "\", "Archivo_Documental.zip")

            startPath = vDirectorio & "\DocumentosArticulos"
            zipPath = aAlf(0).Text & "\DocumentosArticulos.zip"

            ' Compruebo si existe para borralo
            If Not System.IO.Directory.Exists(zipPath) Then
                System.IO.File.Delete(zipPath)
            End If

            czip.ComprimeCarpeta(startPath, aAlf(0).Text & "\", "DocumentosArticulos.zip")

            startPath = vDirectorio & "\DocumentosReparaciones"
            zipPath = aAlf(0).Text & "\DocumentosReparaciones.zip"

            ' Compruebo si existe para borralo
            If Not System.IO.Directory.Exists(zipPath) Then
                System.IO.File.Delete(zipPath)
            End If

            czip.ComprimeCarpeta(startPath, aAlf(0).Text & "\", "DocumentosReparaciones.zip")


            startPath = vDirectorio & "\Imagenes"
            zipPath = aAlf(0).Text & "\Imagenes.zip"

            ' Compruebo si existe para borralo
            If Not System.IO.Directory.Exists(zipPath) Then
                System.IO.File.Delete(zipPath)
            End If

            czip.ComprimeCarpeta(startPath, aAlf(0).Text & "\", "Imagenes.zip")



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try

        Try

            If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Detener) <> SicoClases.Servicios.ServiceState.Stop Then
                MsgBox("No se puede hacer la copia." & vbCrLf & "El servicio no esta detenido.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Cursor = Cursors.Default
            Exit Sub
        End Try



        ' Comprimo los directorios


        System.Threading.Thread.Sleep(15000)

        Try

            System.IO.File.Copy(vDirectorio & "\" & sqlConexion.Database & ".MDF", aAlf(0).Text & "\" & sqlConexion.Database & ".MDF", True)
            System.IO.File.Copy(vDirectorio & "\" & sqlConexion.Database & "_log.LDF", aAlf(0).Text & "\" & sqlConexion.Database & "_log.LDF", True)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


        Try

            If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Iniciar) <> SicoClases.Servicios.ServiceState.Run Then
                MsgBox("No se pudo iniciar el servicio.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            MsgBox("La copia ha Finalizado.", MsgBoxStyle.Exclamation)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


        Cursor = Cursors.Default

    End Sub

    Sub Bt_02_Click(sender As System.Object, e As System.EventArgs) Handles Bt_02.Click

        If aAlf(1).Text = "" Then aAlf(1).Focus() : Exit Sub

        Cursor = Cursors.WaitCursor

        Try

            If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Detener) <> SicoClases.Servicios.ServiceState.Stop Then
                MsgBox("No se puede restaurar la copia." & vbCrLf & "El servicio no esta detenido.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
            Cursor = Cursors.Default
            Exit Sub
        End Try



        System.Threading.Thread.Sleep(15000)
        Try
            System.IO.File.Copy(aAlf(1).Text & "\" & sqlConexion.Database & ".MDF", vDirectorio & "\" & sqlConexion.Database & ".MDF", True)
            System.IO.File.Copy(aAlf(1).Text & "\" & sqlConexion.Database & "_log.LDF", vDirectorio & "\" & sqlConexion.Database & "_log.LDF", True)
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Try

            If fnControlServicios(vNombreServicioSQL, eAccionesServicios.Iniciar) <> SicoClases.Servicios.ServiceState.Run Then
                MsgBox("No se pudo iniciar el servicio.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            MsgBox("La copia se ha Restaurado.", MsgBoxStyle.Exclamation)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Cursor = Cursors.Default

    End Sub




End Class