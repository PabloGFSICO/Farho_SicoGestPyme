<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAcercaDe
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAcercaDe))
        Me.btnCerrar = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lbVersion = New System.Windows.Forms.Label()
        Me.btnLicencia = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel3 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbNombreLicencia = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbServidor = New System.Windows.Forms.Label()
        Me.lbBBDD = New System.Windows.Forms.Label()
        Me.lbSQL = New System.Windows.Forms.Label()
        Me.lbSO = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnCerrar
        '
        Me.btnCerrar.Ajustar_Texto_Imagen = False
        Me.btnCerrar.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.btnCerrar.BCargando = False
        Me.btnCerrar.BevelWidth = 1
        Me.btnCerrar.BotonEscalarPicture = False
        Me.btnCerrar.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnCerrar.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.btnCerrar.CambioSentidoDegradado = 0
        Me.btnCerrar.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCerrar.Check_Checked = False
        Me.btnCerrar.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnCerrar.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnCerrar.Check_Usar = False
        Me.btnCerrar.CheckState = False
        Me.btnCerrar.CheckState_Color = False
        Me.btnCerrar.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnCerrar.CheckState_Usar = False
        Me.btnCerrar.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnCerrar.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnCerrar.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.btnCerrar.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.btnCerrar.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnCerrar.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnCerrar.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnCerrar.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCerrar.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnCerrar.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCerrar.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnCerrar.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnCerrar.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnCerrar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnCerrar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnCerrar.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnCerrar.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnCerrar.ColorFuente = System.Drawing.Color.Black
        Me.btnCerrar.Control_Foco = Nothing
        Me.btnCerrar.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnCerrar.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnCerrar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnCerrar.Dibujar_Efecto_Hover = True
        Me.btnCerrar.Dibujar_Efecto_Presionado = True
        Me.btnCerrar.DibujarBorde = True
        Me.btnCerrar.EfectoHoverDefecto = True
        Me.btnCerrar.EfectoPresionadoDefecto = True
        Me.btnCerrar.EspecialTecla = 0
        Me.btnCerrar.EspecialValor = Nothing
        Me.btnCerrar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCerrar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnCerrar.Font3D_Color = System.Drawing.Color.White
        Me.btnCerrar.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCerrar.HabilitaCursorAbajo = True
        Me.btnCerrar.HabilitaCursorArriba = True
        Me.btnCerrar.HabilitaEnter = False
        Me.btnCerrar.HabilitaTab = True
        Me.btnCerrar.Image = CType(resources.GetObject("btnCerrar.Image"), System.Drawing.Image)
        Me.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCerrar.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnCerrar.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnCerrar.Location = New System.Drawing.Point(626, 361)
        Me.btnCerrar.MuestraFoco = True
        Me.btnCerrar.Multilinea = False
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Orden = Nothing
        Me.btnCerrar.OutlookBar_AlineacionDerecha = False
        Me.btnCerrar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnCerrar.Size = New System.Drawing.Size(130, 35)
        Me.btnCerrar.TabIndex = 126
        Me.btnCerrar.Tag1 = Nothing
        Me.btnCerrar.TamCajaEnter = New System.Drawing.SizeF(40.75895!, 13.82519!)
        Me.btnCerrar.TamCajaEnterRc = New System.Drawing.Rectangle(40, 11, 45, 13)
        Me.btnCerrar.Text = "Cerrar"
        Me.btnCerrar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnCerrar.Texto2 = ""
        Me.btnCerrar.TextoArribaAbajo = False
        Me.btnCerrar.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(26, 5)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(329, 300)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 127
        Me.PictureBox1.TabStop = False
        '
        'lbVersion
        '
        Me.lbVersion.BackColor = System.Drawing.Color.Transparent
        Me.lbVersion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVersion.Location = New System.Drawing.Point(427, 46)
        Me.lbVersion.Name = "lbVersion"
        Me.lbVersion.Size = New System.Drawing.Size(329, 19)
        Me.lbVersion.TabIndex = 0
        Me.lbVersion.Text = "Version"
        Me.lbVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnLicencia
        '
        Me.btnLicencia.Ajustar_Texto_Imagen = False
        Me.btnLicencia.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.btnLicencia.BCargando = False
        Me.btnLicencia.BevelWidth = 1
        Me.btnLicencia.BotonEscalarPicture = False
        Me.btnLicencia.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnLicencia.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.btnLicencia.CambioSentidoDegradado = 0
        Me.btnLicencia.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLicencia.Check_Checked = False
        Me.btnLicencia.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnLicencia.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnLicencia.Check_Usar = False
        Me.btnLicencia.CheckState = False
        Me.btnLicencia.CheckState_Color = False
        Me.btnLicencia.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnLicencia.CheckState_Usar = False
        Me.btnLicencia.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnLicencia.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnLicencia.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.btnLicencia.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.btnLicencia.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnLicencia.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnLicencia.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnLicencia.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnLicencia.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnLicencia.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnLicencia.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnLicencia.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnLicencia.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnLicencia.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnLicencia.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnLicencia.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnLicencia.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnLicencia.ColorFuente = System.Drawing.Color.Black
        Me.btnLicencia.Control_Foco = Nothing
        Me.btnLicencia.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnLicencia.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnLicencia.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnLicencia.Dibujar_Efecto_Hover = True
        Me.btnLicencia.Dibujar_Efecto_Presionado = True
        Me.btnLicencia.DibujarBorde = True
        Me.btnLicencia.EfectoHoverDefecto = True
        Me.btnLicencia.EfectoPresionadoDefecto = True
        Me.btnLicencia.EspecialTecla = 0
        Me.btnLicencia.EspecialValor = Nothing
        Me.btnLicencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLicencia.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnLicencia.Font3D_Color = System.Drawing.Color.White
        Me.btnLicencia.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLicencia.HabilitaCursorAbajo = True
        Me.btnLicencia.HabilitaCursorArriba = True
        Me.btnLicencia.HabilitaEnter = False
        Me.btnLicencia.HabilitaTab = True
        Me.btnLicencia.Image = CType(resources.GetObject("btnLicencia.Image"), System.Drawing.Image)
        Me.btnLicencia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLicencia.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnLicencia.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnLicencia.Location = New System.Drawing.Point(626, 320)
        Me.btnLicencia.MuestraFoco = True
        Me.btnLicencia.Multilinea = False
        Me.btnLicencia.Name = "btnLicencia"
        Me.btnLicencia.Orden = Nothing
        Me.btnLicencia.OutlookBar_AlineacionDerecha = False
        Me.btnLicencia.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnLicencia.Size = New System.Drawing.Size(130, 35)
        Me.btnLicencia.TabIndex = 131
        Me.btnLicencia.Tag1 = Nothing
        Me.btnLicencia.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.btnLicencia.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.btnLicencia.Text = "Registrar licencia"
        Me.btnLicencia.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnLicencia.Texto2 = ""
        Me.btnLicencia.TextoArribaAbajo = False
        Me.btnLicencia.UseVisualStyleBackColor = False
        Me.btnLicencia.Visible = False
        '
        'SicoLabel1
        '
        Me.SicoLabel1.Ajustar_Texto_Imagen = False
        Me.SicoLabel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Aplicar_Borde3D = False
        Me.SicoLabel1.AplicarDegradado = False
        Me.SicoLabel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel1.BevelWidth = 1
        Me.SicoLabel1.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel1.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel1.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel1.Color_Solido = System.Drawing.Color.Transparent
        Me.SicoLabel1.EspecialTecla = 0
        Me.SicoLabel1.EspecialValor = Nothing
        Me.SicoLabel1.EtiquetaEscalarPicture = False
        Me.SicoLabel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel1.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel1.ForeColor = System.Drawing.Color.Black
        Me.SicoLabel1.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel1.HabilitaCursorAbajo = True
        Me.SicoLabel1.HabilitaCursorArriba = True
        Me.SicoLabel1.HabilitaEnter = True
        Me.SicoLabel1.HabilitaTab = False
        Me.SicoLabel1.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Location = New System.Drawing.Point(43, 307)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = True
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Size = New System.Drawing.Size(294, 83)
        Me.SicoLabel1.TabIndex = 132
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
        Me.SicoLabel1.TagObjectSize = Nothing
        Me.SicoLabel1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.SicoLabel1.Texto = resources.GetString("SicoLabel1.Texto")
        Me.SicoLabel1.TextoToolTip = ""
        Me.SicoLabel1.UsarToolTip = False
        Me.SicoLabel1.VerCero = False
        '
        'SicoLabel2
        '
        Me.SicoLabel2.Ajustar_Texto_Imagen = False
        Me.SicoLabel2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel2.Aplicar_Borde3D = False
        Me.SicoLabel2.AplicarDegradado = False
        Me.SicoLabel2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel2.BevelWidth = 1
        Me.SicoLabel2.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel2.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel2.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel2.Color_Solido = System.Drawing.Color.Transparent
        Me.SicoLabel2.EspecialTecla = 0
        Me.SicoLabel2.EspecialValor = Nothing
        Me.SicoLabel2.EtiquetaEscalarPicture = False
        Me.SicoLabel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel2.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoLabel2.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel2.HabilitaCursorAbajo = True
        Me.SicoLabel2.HabilitaCursorArriba = True
        Me.SicoLabel2.HabilitaEnter = True
        Me.SicoLabel2.HabilitaTab = False
        Me.SicoLabel2.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel2.Location = New System.Drawing.Point(388, 218)
        Me.SicoLabel2.Mascara = ""
        Me.SicoLabel2.Multilinea = True
        Me.SicoLabel2.Name = "SicoLabel2"
        Me.SicoLabel2.Orden = Nothing
        Me.SicoLabel2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel2.Size = New System.Drawing.Size(368, 87)
        Me.SicoLabel2.TabIndex = 133
        Me.SicoLabel2.Tag1 = Nothing
        Me.SicoLabel2.TagObject = Nothing
        Me.SicoLabel2.TagObjectSize = Nothing
        Me.SicoLabel2.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel2.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoLabel2.Texto = resources.GetString("SicoLabel2.Texto")
        Me.SicoLabel2.TextoToolTip = ""
        Me.SicoLabel2.UsarToolTip = False
        Me.SicoLabel2.VerCero = False
        '
        'SicoLabel3
        '
        Me.SicoLabel3.Ajustar_Texto_Imagen = False
        Me.SicoLabel3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel3.Aplicar_Borde3D = False
        Me.SicoLabel3.AplicarDegradado = False
        Me.SicoLabel3.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel3.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel3.BevelWidth = 1
        Me.SicoLabel3.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel3.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel3.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel3.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel3.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel3.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel3.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel3.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel3.Color_Solido = System.Drawing.Color.Transparent
        Me.SicoLabel3.EspecialTecla = 0
        Me.SicoLabel3.EspecialValor = Nothing
        Me.SicoLabel3.EtiquetaEscalarPicture = False
        Me.SicoLabel3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel3.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel3.ForeColor = System.Drawing.Color.Black
        Me.SicoLabel3.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel3.HabilitaCursorAbajo = True
        Me.SicoLabel3.HabilitaCursorArriba = True
        Me.SicoLabel3.HabilitaEnter = True
        Me.SicoLabel3.HabilitaTab = False
        Me.SicoLabel3.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel3.Location = New System.Drawing.Point(415, 5)
        Me.SicoLabel3.Mascara = ""
        Me.SicoLabel3.Multilinea = True
        Me.SicoLabel3.Name = "SicoLabel3"
        Me.SicoLabel3.Orden = Nothing
        Me.SicoLabel3.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel3.Size = New System.Drawing.Size(341, 18)
        Me.SicoLabel3.TabIndex = 134
        Me.SicoLabel3.Tag1 = Nothing
        Me.SicoLabel3.TagObject = Nothing
        Me.SicoLabel3.TagObjectSize = Nothing
        Me.SicoLabel3.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SicoLabel3.Texto = "Esta aplicación ha sido concedida bajo licencia a:"
        Me.SicoLabel3.TextoToolTip = ""
        Me.SicoLabel3.UsarToolTip = False
        Me.SicoLabel3.VerCero = False
        '
        'lbNombreLicencia
        '
        Me.lbNombreLicencia.Ajustar_Texto_Imagen = False
        Me.lbNombreLicencia.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbNombreLicencia.Aplicar_Borde3D = False
        Me.lbNombreLicencia.AplicarDegradado = False
        Me.lbNombreLicencia.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNombreLicencia.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNombreLicencia.BevelWidth = 1
        Me.lbNombreLicencia.BorderColor = System.Drawing.Color.Black
        Me.lbNombreLicencia.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNombreLicencia.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNombreLicencia.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNombreLicencia.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNombreLicencia.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNombreLicencia.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNombreLicencia.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNombreLicencia.Color_Solido = System.Drawing.Color.Transparent
        Me.lbNombreLicencia.EspecialTecla = 0
        Me.lbNombreLicencia.EspecialValor = Nothing
        Me.lbNombreLicencia.EtiquetaEscalarPicture = False
        Me.lbNombreLicencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lbNombreLicencia.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNombreLicencia.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNombreLicencia.Font3D_Color = System.Drawing.Color.White
        Me.lbNombreLicencia.ForeColor = System.Drawing.Color.Green
        Me.lbNombreLicencia.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNombreLicencia.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNombreLicencia.HabilitaCursorAbajo = True
        Me.lbNombreLicencia.HabilitaCursorArriba = True
        Me.lbNombreLicencia.HabilitaEnter = True
        Me.lbNombreLicencia.HabilitaTab = False
        Me.lbNombreLicencia.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbNombreLicencia.Location = New System.Drawing.Point(415, 24)
        Me.lbNombreLicencia.Mascara = ""
        Me.lbNombreLicencia.Multilinea = True
        Me.lbNombreLicencia.Name = "lbNombreLicencia"
        Me.lbNombreLicencia.Orden = Nothing
        Me.lbNombreLicencia.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNombreLicencia.Size = New System.Drawing.Size(341, 23)
        Me.lbNombreLicencia.TabIndex = 135
        Me.lbNombreLicencia.Tag1 = Nothing
        Me.lbNombreLicencia.TagObject = Nothing
        Me.lbNombreLicencia.TagObjectSize = Nothing
        Me.lbNombreLicencia.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbNombreLicencia.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbNombreLicencia.Texto = "VERSION DEMOSTRACION"
        Me.lbNombreLicencia.TextoToolTip = ""
        Me.lbNombreLicencia.UsarToolTip = False
        Me.lbNombreLicencia.VerCero = False
        '
        'lbServidor
        '
        Me.lbServidor.BackColor = System.Drawing.Color.Transparent
        Me.lbServidor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbServidor.Location = New System.Drawing.Point(427, 65)
        Me.lbServidor.Name = "lbServidor"
        Me.lbServidor.Size = New System.Drawing.Size(329, 19)
        Me.lbServidor.TabIndex = 136
        Me.lbServidor.Text = "Servidor"
        Me.lbServidor.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbBBDD
        '
        Me.lbBBDD.BackColor = System.Drawing.Color.Transparent
        Me.lbBBDD.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbBBDD.Location = New System.Drawing.Point(427, 84)
        Me.lbBBDD.Name = "lbBBDD"
        Me.lbBBDD.Size = New System.Drawing.Size(329, 19)
        Me.lbBBDD.TabIndex = 137
        Me.lbBBDD.Text = "BBDD"
        Me.lbBBDD.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbSQL
        '
        Me.lbSQL.BackColor = System.Drawing.Color.Transparent
        Me.lbSQL.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSQL.Location = New System.Drawing.Point(427, 103)
        Me.lbSQL.Name = "lbSQL"
        Me.lbSQL.Size = New System.Drawing.Size(329, 19)
        Me.lbSQL.TabIndex = 138
        Me.lbSQL.Text = "Versión SQL"
        Me.lbSQL.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbSO
        '
        Me.lbSO.BackColor = System.Drawing.Color.Transparent
        Me.lbSO.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSO.Location = New System.Drawing.Point(427, 122)
        Me.lbSO.Name = "lbSO"
        Me.lbSO.Size = New System.Drawing.Size(329, 19)
        Me.lbSO.TabIndex = 139
        Me.lbSO.Text = "Versión SO"
        Me.lbSO.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'frmAcercaDe
        '
        Me.AutoCentrarInicio = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(760, 401)
        Me.Controls.Add(Me.lbSO)
        Me.Controls.Add(Me.lbSQL)
        Me.Controls.Add(Me.lbBBDD)
        Me.Controls.Add(Me.lbServidor)
        Me.Controls.Add(Me.lbNombreLicencia)
        Me.Controls.Add(Me.SicoLabel3)
        Me.Controls.Add(Me.SicoLabel2)
        Me.Controls.Add(Me.SicoLabel1)
        Me.Controls.Add(Me.lbVersion)
        Me.Controls.Add(Me.btnLicencia)
        Me.Controls.Add(Me.btnCerrar)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAcercaDe"
        Me.Padding = New System.Windows.Forms.Padding(1)
        Me.QuitarBotonCerrar = True
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Acerca de SicoGest"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnCerrar As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btnLicencia As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents lbVersion As System.Windows.Forms.Label
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel3 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNombreLicencia As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbServidor As Label
    Friend WithEvents lbBBDD As Label
    Friend WithEvents lbSQL As Label
    Friend WithEvents lbSO As Label
End Class
