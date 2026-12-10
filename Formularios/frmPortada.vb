Public Class frmPortada
    'MOD PORTADA
    Public Event Formulario_Cerrando()
    Public WithEvents tmrCheck As New Timer()
    ''' <summary>
    ''' Define si se manejaran los eventos que lanze el frmportada. a True por defecto
    ''' </summary>
    ''' <remarks></remarks>
    Public Portada_VerMensajesProcesos As Boolean = False 'True



#Region "Eventos del formulario y controles"

    Private Sub frmPortada_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            RaiseEvent Formulario_Cerrando()
        Catch ex As Exception
            sbGrabarSicoLog(Me.Name, ex.Message)            
        End Try

    End Sub

    Private Sub frmPortada_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If e.KeyChar = Chr(13) Then
            Me.Close()        
        End If
    End Sub

    'TODO: Este formulario se puede establecer fácilmente como pantalla de presentación para la aplicación desde la ficha "Aplicación"
    '  del Diseñador de proyectos ("Propiedades" bajo el menú "Proyecto").
    Private Sub SplashScreen1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Configure el texto del cuadro de diálogo en tiempo de ejecución según la información del ensamblado de la aplicación.  

        'TODO: Personalice la información del ensamblado de la aplicación en el panel "Aplicación" del cuadro de diálogo 
        '  propiedades del proyecto (bajo el menú "Proyecto").

        'Título de la aplicación
        '        If My.Application.Info.Title <> "" Then
        ' ApplicationTitle.Text = My.Application.Info.Title
        ' Else
        'Si falta el título de la aplicación, utilice el nombre de la aplicación sin la extensión
        ' ApplicationTitle.Text = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
        ' End If

        'Dé formato a la información de versión usando el texto establecido en el control de versiones en tiempo de diseño como
        '  cadena de formato. Esto le permite una localización efectiva si lo desea.
        '  Se pudo incluir la información de compilación y revisión usando el siguiente código y cambiando el 
        '  texto en tiempo de diseño del control de versiones a "Versión {0}.{1:00}.{2}.{3}" o algo parecido. Consulte
        '  String.Format() en la Ayuda para obtener más información.
        '
        '    Version.Text = System.String.Format(Version.Text, My.Application.Info.Version.Major, My.Application.Info.Version.Minor, My.Application.Info.Version.Build, My.Application.Info.Version.Revision)

        'Version.Text = System.String.Format(Version.Text, My.Application.Info.Version.Major, My.Application.Info.Version.Minor)

        'Información de Copyright
        'Copyright.Text = My.Application.Info.Copyright

        If fnAplicacionAbierta(My.Application.Info.AssemblyName) = True Then
            MsgBox("La aplicación ya se esta ejecutando.", MsgBoxStyle.Information)
            End
        End If

        'MOD PORTADA
        Inicializar_Portada()
    End Sub

    Private Sub btnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalir.SICOBoton_OnClick        
        Me.Close()
    End Sub

#End Region



#Region "para modificación de portada"

    Protected Overrides Sub OnShown(e As System.EventArgs)
        MyBase.OnShown(e)
    End Sub

    ''' <summary>
    ''' 'MOD PORTADA
    ''' Inicializa los requisitos para la portada
    ''' </summary>
    ''' <remarks></remarks>
    Sub Inicializar_Portada()

        pgr.PosicionManual = 0

        If Not Portada_VerMensajesProcesos Then
            Me.Size = New Size(366, 524 - pnlProgreso.Height)
            pnlProgreso.Visible = False
        End If

        btnSalir.Focus()
        Application.DoEvents()
        btnSalir.Enabled = False
        tmrCheck.Interval = 500
        tmrCheck.Enabled = True

    End Sub

    'MOD PORTADA
    Private Sub tmrCheck_Tick(sender As Object, e As System.EventArgs) Handles tmrCheck.Tick

        btnSalir.Enabled = True
        tmrCheck.Enabled = False
        If Portada_VerMensajesProcesos Then
            Me.Size = New Size(366, 524 - pnlProgreso.Height)
            pnlProgreso.Visible = False
        End If
        'Close()

    End Sub

#End Region

     
End Class
