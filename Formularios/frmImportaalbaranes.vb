Public Class frmImportaalbaranes
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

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

    Private Sub frmImportaalbaranes_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                Application.DoEvents()
                pnTipoDoc.Visible = True

        End Select

    End Sub


    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Tipo
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "B"
                pnTipoDoc.Visible = False
            Case 1 'serie                                                
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "001"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(3, "0")
                If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(vIndice).Text & "'") = True Then
                    pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
                Else
                    pnSerie.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If

            Case 2 'Numero
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                '============================================================================================================
                'LEER EL ALBARAN
                '============================================================================================================
                If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'") = False Then
                    MsgBox("Documento no Existe.", MsgBoxStyle.Exclamation)
                    aAlf(1).Focus() : Exit Sub
                Else
                    aAlf(0).Tag = lsTablas(Icab).Fila("Id")
                    If lsTablas(iCli).GetEqual("Codigo='" & lsTablas(Icab).Fila("Cliente").ToString & "'") = True Then
                        Desde_00.Text = lsTablas(iCli).Fila("NombreComercial").ToString
                        Desde_01.Text = lsTablas(iCli).Fila("RazonSocial").ToString
                        Desde_02.Text = lsTablas(iCli).Fila("Direccion").ToString
                        Desde_03.Text = lsTablas(iCli).Fila("CP").ToString
                        Desde_04.Text = lsTablas(iCli).Fila("Poblacion").ToString
                        Desde_05.Text = lsTablas(iCli).Fila("Provincia").ToString
                    Else
                        Desde_00.Text = ""
                        Desde_01.Text = ""
                        Desde_02.Text = ""
                        Desde_03.Text = ""
                        Desde_04.Text = ""
                        Desde_05.Text = ""
                    End If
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

                    vNumeroOferta = aAlf(0).Text & "|" & aAlf(1).Text & "|" & aAlf(2).Text & "|" & fnLeft(aCbo(0).Text, 2)
                    Me.Close()
                    Exit Sub

                Case 2 'Fin
                    vNumeroOferta = ""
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

            vSalir = False

            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    'If lsTablas(iAlm).Fila("Actualiza") = True Then
                    aCbo(0).Items.Add(lsTablas(iAlm).Fila("Codigo") & "-" & lsTablas(iAlm).Fila("Nombre"))
                    'End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If

            If aCbo(0).Items.Count > 0 Then
                aCbo(0).SelectedIndex = 0
                For i = 0 To aCbo(0).Items.Count - 1
                    If vConfig.AlmacenDef = fnLeft(aCbo(0).Items(i), 2) Then
                        aCbo(0).SelectedIndex = i
                        Exit For
                    End If
                Next
            End If

            pnTipoDoc.Visible = False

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

    Private Sub Alf_02_Load(sender As Object, e As EventArgs) Handles Alf_02.Load

    End Sub


#End Region



End Class