Public Class frmCambiaAno

#Region "Definiciones"
    Private vIndice As Short
    ' ************************************************ 
    ' * Declaracion de los arrays para los controles *
    ' ************************************************

    'Dim abtnOpciones As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)
#End Region

#Region "Configuracion de controles"
    ''' <summary>
    ''' Configura los eventos y los controles
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()

        'abtnOpciones = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnOpciones", Me)


        '' Botones
        'For Each btn As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
        '    AddHandler btn.SICOBoton_OnClick, AddressOf Me.btnOpciones_Click
        'Next
    End Sub


    ''' <summary>
    ''' Elimina los manejadores de eventos
    ''' </summary>
    ''' <remarks></remarks>
    ''' 
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler
        'Cajas de texto
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()

        '' Botones
        'For Each btn As SicontrolesWindowsNET.Boton.SicoBoton In abtnOpciones
        '    RemoveHandler btn.SICOBoton_OnClick, AddressOf Me.btnOpciones_Click
        'Next
    End Sub

#End Region

#Region "Eventos del Formulario"

    Private Sub me_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        sbEliminar_Manejadores_Eventos()
    End Sub

    Private Sub me_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        'sbConfigurar_ArraysCtrl()

        Me.UsarArrysControles = True
        Me.PREFIJO_Array_SicoBoton = "btnOpciones"
        Me.InicializarArraysControles()

        Me.Left = (frmMenu.Barra.Panels(0).Width + frmMenu.Barra.Panels(1).Width + frmMenu.Barra.Panels(2).Width) - Me.Width
        Me.Top = frmMenu.Height - frmMenu.Barra.Height - Me.Height - 2

    End Sub

#End Region

#Region "Eventos del Texto"
    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter
        aAlf(0).Text = vAnoCurso
        aAlf(0).SelectionStart_Texto = 0 : aAlf(0).SelectionLenght_Texto = Len(aAlf(0).Text)
    End Sub
#End Region

#Region "Eventos de los Botones"
    Private Sub me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Select Case vIndice
            Case 0  '   Aceptar
                If Val(aAlf(0).Text) < 1990 Or Val(aAlf(0).Text) > 2040 Then
                    Application.DoEvents()
                    aAlf(0).Text = vAnoCurso
                    aAlf(0).Focus()
                    aAlf(0).SelectionStart_Texto = 0 : aAlf(0).SelectionLenght_Texto = Len(aAlf(0).Text)
                    Exit Sub
                End If

                '===========================================================================
                'COMPROBAR SI EXISTEN TABLAS DEL AÑO QUE DESEA ABRIR
                '===========================================================================
                If fnExisteTabla("[" & vCodEmpre & aAlf(0).Text & fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla) & "]") = False Then
                    MsgBox("No existen tablas para el año '" & aAlf(0).Text & "'", MsgBoxStyle.Exclamation)
                    Application.DoEvents()
                    aAlf(0).Text = vAnoCurso
                    aAlf(0).Focus()
                    aAlf(0).SelectionStart_Texto = 0 : aAlf(0).SelectionLenght_Texto = Len(aAlf(0).Text)
                    Exit Sub
                End If
                '===========================================================================

                vAnoCurso = Val(aAlf(0).Text)

                ' Para archivo documental
                If vRutaArchivoDocumental.ArchivoDocumental.Trim <> "" Then sbConfiguracionArchivoDocumental(vRutaArchivoDocumental.ArchivoDocumental.Trim)

                sbCerrarTablas(Me)

        End Select

        Me.Close()

    End Sub
#End Region

End Class