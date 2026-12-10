<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPortada
    Inherits SicontrolesWindowsNET.Forms.SICOForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPortada))
        Me.btnSalir = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pgr = New SicontrolesWindowsNET.Progreso.SicoProgreso()
        Me.pnlProgreso = New System.Windows.Forms.Panel()
        Me.lblMensaje = New System.Windows.Forms.Label()
        Me.pnlProgreso.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnSalir
        '
        Me.btnSalir.Ajustar_Texto_Imagen = False
        Me.btnSalir.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnSalir.BCargando = False
        Me.btnSalir.BevelWidth = 1
        Me.btnSalir.BotonEscalarPicture = False
        Me.btnSalir.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnSalir.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnSalir.CambioSentidoDegradado = 0
        Me.btnSalir.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnSalir.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnSalir.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnSalir.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnSalir.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnSalir.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSalir.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnSalir.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSalir.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnSalir.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnSalir.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnSalir.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnSalir.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnSalir.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnSalir.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnSalir.ColorFuente = System.Drawing.Color.Black
        Me.btnSalir.Control_Foco = Nothing
        Me.btnSalir.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnSalir.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnSalir.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnSalir.Dibujar_Efecto_Hover = True
        Me.btnSalir.Dibujar_Efecto_Presionado = True
        Me.btnSalir.DibujarBorde = False
        Me.btnSalir.EfectoHoverDefecto = True
        Me.btnSalir.EfectoPresionadoDefecto = True
        Me.btnSalir.EspecialTecla = 0
        Me.btnSalir.EspecialValor = Nothing
        Me.btnSalir.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnSalir.Font3D_Color = System.Drawing.Color.White
        Me.btnSalir.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.HabilitaCursorAbajo = True
        Me.btnSalir.HabilitaCursorArriba = True
        Me.btnSalir.HabilitaEnter = True
        Me.btnSalir.HabilitaTab = True
        Me.btnSalir.Image = CType(resources.GetObject("btnSalir.Image"), System.Drawing.Image)
        Me.btnSalir.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnSalir.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.btnSalir.Location = New System.Drawing.Point(303, 418)
        Me.btnSalir.MuestraFoco = True
        Me.btnSalir.Multilinea = False
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Orden = Nothing
        Me.btnSalir.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnSalir.Size = New System.Drawing.Size(55, 55)
        Me.btnSalir.TabIndex = 0
        Me.btnSalir.Tag1 = Nothing
        Me.btnSalir.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.btnSalir.TamCajaEnterRc = New System.Drawing.Rectangle(22, 21, 10, 13)
        Me.btnSalir.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnSalir.Texto2 = ""
        Me.btnSalir.TextoArribaAbajo = False
        Me.btnSalir.UseVisualStyleBackColor = False
        '
        'pgr
        '
        Me.pgr.Dock = System.Windows.Forms.DockStyle.Top
        Me.pgr.ElementoColor = System.Drawing.Color.Gray
        Me.pgr.EspecialTecla = 0
        Me.pgr.EspecialValor = Nothing
        Me.pgr.HabilitaCursorAbajo = True
        Me.pgr.HabilitaCursorArriba = True
        Me.pgr.HabilitaEnter = True
        Me.pgr.HabilitaTab = False
        Me.pgr.ImageSeleccionada = Nothing
        Me.pgr.Location = New System.Drawing.Point(0, 0)
        Me.pgr.MarcadoColor = System.Drawing.Color.Gray
        Me.pgr.Multilinea = False
        Me.pgr.Name = "pgr"
        Me.pgr.NPosicion = 0
        Me.pgr.Orden = Nothing
        Me.pgr.Posicion = 0
        Me.pgr.PosicionManual = 0
        Me.pgr.PosicionManualMaximo = 100
        Me.pgr.PosicionManualMinimo = 0
        Me.pgr.Size = New System.Drawing.Size(364, 21)
        Me.pgr.TabIndex = 2
        Me.pgr.Tag1 = Nothing
        Me.pgr.TipoProgreso = SicontrolesWindowsNET.eTipoFormaProgreso.ProgTipo_XP
        Me.pgr.UsoManual = True
        '
        'pnlProgreso
        '
        Me.pnlProgreso.Controls.Add(Me.lblMensaje)
        Me.pnlProgreso.Controls.Add(Me.pgr)
        Me.pnlProgreso.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlProgreso.Location = New System.Drawing.Point(0, 479)
        Me.pnlProgreso.Name = "pnlProgreso"
        Me.pnlProgreso.Size = New System.Drawing.Size(364, 43)
        Me.pnlProgreso.TabIndex = 3
        '
        'lblMensaje
        '
        Me.lblMensaje.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblMensaje.Location = New System.Drawing.Point(0, 24)
        Me.lblMensaje.Name = "lblMensaje"
        Me.lblMensaje.Size = New System.Drawing.Size(364, 19)
        Me.lblMensaje.TabIndex = 4
        Me.lblMensaje.Text = "Inicializando entorno de SicoGestPyme"
        Me.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmPortada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(364, 522)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnlProgreso)
        Me.Controls.Add(Me.btnSalir)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPortada"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlProgreso.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnSalir As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pgr As SicontrolesWindowsNET.Progreso.SicoProgreso
    Friend WithEvents pnlProgreso As System.Windows.Forms.Panel
    Friend WithEvents lblMensaje As System.Windows.Forms.Label

End Class
