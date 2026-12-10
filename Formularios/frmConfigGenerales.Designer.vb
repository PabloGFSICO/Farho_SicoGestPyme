<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConfigGenerales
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConfigGenerales))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.FileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.FolderDialog = New System.Windows.Forms.FolderBrowserDialog()
        Me.Label45 = New System.Windows.Forms.Label()
        Me.Hor_00 = New SicontrolesWindowsNET.Texto.SicoHora()
        Me.SicoGroupBox1 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Hor_01 = New SicontrolesWindowsNET.Texto.SicoHora()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.pnInfo = New System.Windows.Forms.Label()
        Me.SicoGroupBox2 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Chk_00 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.SicoGroupBox3 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Chk_05 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_04 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_03 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_02 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_01 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_06 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.oBar.SuspendLayout()
        Me.SicoGroupBox1.SuspendLayout()
        Me.SicoGroupBox2.SuspendLayout()
        Me.SicoGroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.ForeColor = System.Drawing.Color.Black
        Me.ToolTip1.InitialDelay = 500
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ShowAlways = True
        '
        'oBar
        '
        Me.oBar.Ajustar_Fondo = False
        Me.oBar.Ajustar_Texto_Imagen = False
        Me.oBar.AjustarAlto = True
        Me.oBar.AjustarAncho = False
        Me.oBar.AjustarAnchoBotones = False
        Me.oBar.AjustarPosicionBotonesX = True
        Me.oBar.AjustarPosicionBotonesY = True
        Me.oBar.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.oBar.AnchoSeparador = 1
        Me.oBar.AplicaPropiedadesGenerales = False
        Me.oBar.AutoCentrado = False
        Me.oBar.BCargando = False
        Me.oBar.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBar.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBar.BevelWidth = 0
        Me.oBar.BotonDrcha = False
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_01}
        Me.oBar.BotonesAlineacion = SicontrolesWindowsNET.eAlineacionHor.Izda
        Me.oBar.BotonEscalarPicture = False
        Me.oBar.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.oBar.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.oBar.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.oBar.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.oBar.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.oBar.Color_Borde_Plano = System.Drawing.Color.Gray
        Me.oBar.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.oBar.Color_Efecto_Pulsado = System.Drawing.Color.LightGreen
        Me.oBar.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBar.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.oBar.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBar.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.oBar.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.oBar.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.oBar.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBar.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.oBar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.oBar.Color_Personalizado_Fin_Panel = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.oBar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.oBar.Color_Personalizado_Ini_Panel = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.oBar.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.oBar.Color_Separador = System.Drawing.Color.Gray
        Me.oBar.Color_Separador_Claro = System.Drawing.Color.White
        Me.oBar.Color_Solido = System.Drawing.SystemColors.Control
        Me.oBar.Color_Solido_Panel = System.Drawing.SystemColors.Control
        Me.oBar.ColorFuente = System.Drawing.Color.Black
        Me.oBar.Columnas = 100
        Me.oBar.Controls.Add(Me.btnOpciones_00)
        Me.oBar.Controls.Add(Me.btnOpciones_01)
        Me.oBar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.oBar.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.oBar.Dibujar_Efecto_Hover = True
        Me.oBar.Dibujar_Efecto_Presionado = True
        Me.oBar.DibujarBorde = True
        Me.oBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.oBar.EfectoHoverDefecto = True
        Me.oBar.EfectoPresionadoDefecto = True
        Me.oBar.EfectoPulsado = False
        Me.oBar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.oBar.Font3D_Color = System.Drawing.Color.White
        Me.oBar.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oBar.FontCaption_Color = System.Drawing.Color.White
        Me.oBar.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oBar.ForeColor_Pulsado = System.Drawing.Color.White
        Me.oBar.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.oBar.FormAnchoBarra = 20
        Me.oBar.FormBotonCerrar = False
        Me.oBar.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.oBar.GradosGiro_Texto = 0!
        Me.oBar.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBar.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.oBar.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.oBar.Location = New System.Drawing.Point(0, 0)
        Me.oBar.MuestraFoco = True
        Me.oBar.Multilinea = False
        Me.oBar.Name = "oBar"
        Me.oBar.Padding = New System.Windows.Forms.Padding(1)
        Me.oBar.PaddingBotones = False
        Me.oBar.PermitirSeparador = True
        Me.oBar.Personalizado = "..."
        Me.oBar.PrefijoSeparadores = "Sep"
        Me.oBar.SelectedIndex = -1
        Me.oBar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBar.Sentido_GradientMode_Panel = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBar.SeparacionBotones = 3
        Me.oBar.SimilForm = False
        Me.oBar.Size = New System.Drawing.Size(442, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 101
        Me.oBar.TabStop = True
        Me.oBar.TamanoBotones = New System.Drawing.Size(150, 33)
        Me.oBar.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.oBar.TamanoSeparador = 20
        Me.oBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBar.Texto = ""
        Me.oBar.Texto_SimilForm = ""
        Me.oBar.TextoArribaAbajo = False
        Me.oBar.Timer_Activo = False
        Me.oBar.Timer_Tiempo = 500
        Me.oBar.XPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.oBar.XPEstilo_Panel = SicontrolesWindowsNET.XPStyle.Silver
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.BCargando = False
        Me.btnOpciones_00.BevelWidth = 0
        Me.btnOpciones_00.BotonEscalarPicture = False
        Me.btnOpciones_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_00.CambioSentidoDegradado = 0
        Me.btnOpciones_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.Check_Checked = False
        Me.btnOpciones_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_00.Check_Usar = False
        Me.btnOpciones_00.CheckState = False
        Me.btnOpciones_00.CheckState_Color = False
        Me.btnOpciones_00.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_00.CheckState_Usar = False
        Me.btnOpciones_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_00.Color_Focus_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_00.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_00.Control_Foco = Nothing
        Me.btnOpciones_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Dibujar_Efecto_Hover = True
        Me.btnOpciones_00.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_00.DibujarBorde = False
        Me.btnOpciones_00.EfectoHoverDefecto = True
        Me.btnOpciones_00.EfectoPresionadoDefecto = True
        Me.btnOpciones_00.EspecialTecla = 0
        Me.btnOpciones_00.EspecialValor = Nothing
        Me.btnOpciones_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_00.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_00.HabilitaCursorAbajo = True
        Me.btnOpciones_00.HabilitaCursorArriba = True
        Me.btnOpciones_00.HabilitaEnter = False
        Me.btnOpciones_00.HabilitaTab = True
        Me.btnOpciones_00.Icono = CType(resources.GetObject("btnOpciones_00.Icono"), System.Drawing.Icon)
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_00.TabIndex = 103
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.btnOpciones_00.Text = "&Grabar"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_01
        '
        Me.btnOpciones_01.Ajustar_Texto_Imagen = False
        Me.btnOpciones_01.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.btnOpciones_01.BCargando = False
        Me.btnOpciones_01.BevelWidth = 0
        Me.btnOpciones_01.BotonEscalarPicture = False
        Me.btnOpciones_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_01.CambioSentidoDegradado = 0
        Me.btnOpciones_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.Check_Checked = False
        Me.btnOpciones_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_01.Check_Usar = False
        Me.btnOpciones_01.CheckState = False
        Me.btnOpciones_01.CheckState_Color = False
        Me.btnOpciones_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_01.CheckState_Usar = False
        Me.btnOpciones_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_01.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_01.Control_Foco = Nothing
        Me.btnOpciones_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_01.Dibujar_Efecto_Hover = True
        Me.btnOpciones_01.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_01.DibujarBorde = False
        Me.btnOpciones_01.EfectoHoverDefecto = True
        Me.btnOpciones_01.EfectoPresionadoDefecto = True
        Me.btnOpciones_01.EspecialTecla = 0
        Me.btnOpciones_01.EspecialValor = Nothing
        Me.btnOpciones_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_01.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_01.HabilitaCursorAbajo = True
        Me.btnOpciones_01.HabilitaCursorArriba = True
        Me.btnOpciones_01.HabilitaEnter = False
        Me.btnOpciones_01.HabilitaTab = True
        Me.btnOpciones_01.Icono = CType(resources.GetObject("btnOpciones_01.Icono"), System.Drawing.Icon)
        Me.btnOpciones_01.Image = CType(resources.GetObject("btnOpciones_01.Image"), System.Drawing.Image)
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(357, 0)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_01.TabIndex = 104
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'FolderDialog
        '
        Me.FolderDialog.RootFolder = System.Environment.SpecialFolder.Startup
        '
        'Label45
        '
        Me.Label45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label45.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.Location = New System.Drawing.Point(15, 31)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(80, 21)
        Me.Label45.TabIndex = 18019
        Me.Label45.Text = "Hora inicial"
        Me.Label45.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Hor_00
        '
        Me.Hor_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Hor_00.Ajusta_Alto_Boton = True
        Me.Hor_00.Ajustar_Texto_Imagen = False
        Me.Hor_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Hor_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Hor_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Hor_00.BackColorTexto = System.Drawing.Color.White
        Me.Hor_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Hor_00.BevelWidth_Boton = 1
        Me.Hor_00.BotonBusqueda = False
        Me.Hor_00.BotonEscalarPicture = False
        Me.Hor_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Hor_00.BotonHeight = 35
        Me.Hor_00.BotonPicture = Nothing
        Me.Hor_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Hor_00.BotonSeparacion = 2
        Me.Hor_00.BotonSiempreVisible = False
        Me.Hor_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Hor_00.BotonWidth = 25
        Me.Hor_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Hor_00.CambioSentidoDegradado = 0
        Me.Hor_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Hor_00.CaretaAlto = 13
        Me.Hor_00.CaretaAncho = 5
        Me.Hor_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Hor_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Hor_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Hor_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Hor_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Hor_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Hor_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Hor_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Hor_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Hor_00.Control_Foco_Boton = Nothing
        Me.Hor_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Hor_00.Control_Foco_Texto = Nothing
        Me.Hor_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Hor_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Hor_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Hor_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Hor_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Hor_00.Dibujar_Efecto_Hover_Boton = True
        Me.Hor_00.Dibujar_Efecto_Presionado_Boton = True
        Me.Hor_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Hor_00.EfectoHoverDefecto = True
        Me.Hor_00.EfectoPresionadoDefecto = True
        Me.Hor_00.EOLTab = False
        Me.Hor_00.EspecialTecla = 0
        Me.Hor_00.EspecialValor = Nothing
        Me.Hor_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Hor_00.FocusSelect = True
        Me.Hor_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Hor_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Hor_00.Font3D_Color = System.Drawing.Color.White
        Me.Hor_00.ForeColorTexto = System.Drawing.Color.Black
        Me.Hor_00.ForeColorTextoDisabled = System.Drawing.Color.DarkGray
        Me.Hor_00.FormatoHora = "HH:mm"
        Me.Hor_00.HabilitaCursorAbajo = True
        Me.Hor_00.HabilitaCursorArriba = True
        Me.Hor_00.HabilitaEnter = True
        Me.Hor_00.HabilitaTab = True
        Me.Hor_00.HeightAutoajuste = False
        Me.Hor_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Hor_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Hor_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Hor_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Hor_00.Insert = False
        Me.Hor_00.Location = New System.Drawing.Point(96, 31)
        Me.Hor_00.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Hor_00.MaxLength = 5
        Me.Hor_00.MaxLengthAutoAjuste = False
        Me.Hor_00.MuestraFoco_Boton = True
        Me.Hor_00.Multilinea_Boton = False
        Me.Hor_00.Name = "Hor_00"
        Me.Hor_00.Obligatorio = False
        Me.Hor_00.Parent = Nothing
        Me.Hor_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Hor_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Hor_00.ReadOnly = False
        Me.Hor_00.RellenarSiVacio = False
        Me.Hor_00.SelectionLenght_Texto = 0
        Me.Hor_00.SelectionStart_Texto = 0
        Me.Hor_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Hor_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Hor_00.SeparadorHora = ":"
        Me.Hor_00.Size = New System.Drawing.Size(56, 21)
        Me.Hor_00.TabIndex = 0
        Me.Hor_00.Tag1 = Nothing
        Me.Hor_00.Text = ":"
        Me.Hor_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Hor_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Hor_00.Texto_Boton = "..."
        Me.Hor_00.Texto_Enabled = True
        Me.Hor_00.VacioValorPorDefecto = Nothing
        '
        'SicoGroupBox1
        '
        Me.SicoGroupBox1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox1.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox1.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox1.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox1.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox1.Controls.Add(Me.Hor_01)
        Me.SicoGroupBox1.Controls.Add(Me.Label14)
        Me.SicoGroupBox1.Controls.Add(Me.Hor_00)
        Me.SicoGroupBox1.Controls.Add(Me.Label45)
        Me.SicoGroupBox1.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox1.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox1.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox1.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox1.Location = New System.Drawing.Point(26, 52)
        Me.SicoGroupBox1.Name = "SicoGroupBox1"
        Me.SicoGroupBox1.Orden = Nothing
        Me.SicoGroupBox1.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox1.Size = New System.Drawing.Size(376, 91)
        Me.SicoGroupBox1.TabIndex = 0
        Me.SicoGroupBox1.TabStop = True
        Me.SicoGroupBox1.Tag1 = Nothing
        Me.SicoGroupBox1.Texto = "Intervalo de horas para cierre automático de SicoGest"
        '
        'Hor_01
        '
        Me.Hor_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Hor_01.Ajusta_Alto_Boton = True
        Me.Hor_01.Ajustar_Texto_Imagen = False
        Me.Hor_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Hor_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Hor_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Hor_01.BackColorTexto = System.Drawing.Color.White
        Me.Hor_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Hor_01.BevelWidth_Boton = 1
        Me.Hor_01.BotonBusqueda = False
        Me.Hor_01.BotonEscalarPicture = False
        Me.Hor_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Hor_01.BotonHeight = 35
        Me.Hor_01.BotonPicture = Nothing
        Me.Hor_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Hor_01.BotonSeparacion = 2
        Me.Hor_01.BotonSiempreVisible = False
        Me.Hor_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Hor_01.BotonWidth = 25
        Me.Hor_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Hor_01.CambioSentidoDegradado = 0
        Me.Hor_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Hor_01.CaretaAlto = 13
        Me.Hor_01.CaretaAncho = 5
        Me.Hor_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Hor_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Hor_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Hor_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Hor_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Hor_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Hor_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Hor_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Hor_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Hor_01.Control_Foco_Boton = Nothing
        Me.Hor_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Hor_01.Control_Foco_Texto = Nothing
        Me.Hor_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Hor_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Hor_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Hor_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Hor_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Hor_01.Dibujar_Efecto_Hover_Boton = True
        Me.Hor_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Hor_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Hor_01.EfectoHoverDefecto = True
        Me.Hor_01.EfectoPresionadoDefecto = True
        Me.Hor_01.EOLTab = False
        Me.Hor_01.EspecialTecla = 0
        Me.Hor_01.EspecialValor = Nothing
        Me.Hor_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Hor_01.FocusSelect = True
        Me.Hor_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Hor_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Hor_01.Font3D_Color = System.Drawing.Color.White
        Me.Hor_01.ForeColorTexto = System.Drawing.Color.Black
        Me.Hor_01.ForeColorTextoDisabled = System.Drawing.Color.DarkGray
        Me.Hor_01.FormatoHora = "HH:mm"
        Me.Hor_01.HabilitaCursorAbajo = True
        Me.Hor_01.HabilitaCursorArriba = True
        Me.Hor_01.HabilitaEnter = True
        Me.Hor_01.HabilitaTab = True
        Me.Hor_01.HeightAutoajuste = False
        Me.Hor_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Hor_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Hor_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Hor_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Hor_01.Insert = False
        Me.Hor_01.Location = New System.Drawing.Point(96, 56)
        Me.Hor_01.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Hor_01.MaxLength = 5
        Me.Hor_01.MaxLengthAutoAjuste = False
        Me.Hor_01.MuestraFoco_Boton = True
        Me.Hor_01.Multilinea_Boton = False
        Me.Hor_01.Name = "Hor_01"
        Me.Hor_01.Obligatorio = False
        Me.Hor_01.Parent = Nothing
        Me.Hor_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Hor_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Hor_01.ReadOnly = False
        Me.Hor_01.RellenarSiVacio = False
        Me.Hor_01.SelectionLenght_Texto = 0
        Me.Hor_01.SelectionStart_Texto = 0
        Me.Hor_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Hor_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Hor_01.SeparadorHora = ":"
        Me.Hor_01.Size = New System.Drawing.Size(56, 21)
        Me.Hor_01.TabIndex = 1
        Me.Hor_01.Tag1 = Nothing
        Me.Hor_01.Text = ":"
        Me.Hor_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Hor_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Hor_01.Texto_Boton = "..."
        Me.Hor_01.Texto_Enabled = True
        Me.Hor_01.VacioValorPorDefecto = Nothing
        '
        'Label14
        '
        Me.Label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(15, 56)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(80, 21)
        Me.Label14.TabIndex = 15145
        Me.Label14.Text = "Hora final"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnInfo
        '
        Me.pnInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnInfo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnInfo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnInfo.ForeColor = System.Drawing.Color.Gray
        Me.pnInfo.Location = New System.Drawing.Point(0, 560)
        Me.pnInfo.Name = "pnInfo"
        Me.pnInfo.Size = New System.Drawing.Size(442, 34)
        Me.pnInfo.TabIndex = 15209
        Me.pnInfo.Text = "Configuraciones generales que se aplican a todas las empresas, todos los usuario " &
    "y todos los equipos."
        Me.pnInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SicoGroupBox2
        '
        Me.SicoGroupBox2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox2.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox2.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox2.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox2.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox2.Controls.Add(Me.Num_00)
        Me.SicoGroupBox2.Controls.Add(Me.Label2)
        Me.SicoGroupBox2.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox2.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox2.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox2.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox2.Location = New System.Drawing.Point(26, 160)
        Me.SicoGroupBox2.Name = "SicoGroupBox2"
        Me.SicoGroupBox2.Orden = Nothing
        Me.SicoGroupBox2.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox2.Size = New System.Drawing.Size(376, 66)
        Me.SicoGroupBox2.TabIndex = 15210
        Me.SicoGroupBox2.TabStop = True
        Me.SicoGroupBox2.Tag1 = Nothing
        Me.SicoGroupBox2.Texto = "Impresión de Hoja de Consignación"
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_00.Ajusta_Alto_Boton = True
        Me.Num_00.Ajustar_Texto_Imagen = False
        Me.Num_00.AjustarDerechaPerderFoco = False
        Me.Num_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Num_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_00.BackColor = System.Drawing.SystemColors.Control
        Me.Num_00.BackColorTexto = System.Drawing.Color.White
        Me.Num_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_00.BevelWidth_Boton = 1
        Me.Num_00.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_00.BotonBusqueda = False
        Me.Num_00.BotonEscalarPicture = False
        Me.Num_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_00.BotonHeight = 35
        Me.Num_00.BotonPicture = Nothing
        Me.Num_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_00.BotonSeparacion = 2
        Me.Num_00.BotonSiempreVisible = False
        Me.Num_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_00.BotonWidth = 25
        Me.Num_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_00.CambioSentidoDegradado = 0
        Me.Num_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_00.CaretaAlto = 13
        Me.Num_00.CaretaAncho = 5
        Me.Num_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_00.Color_Solido = System.Drawing.Color.Blue
        Me.Num_00.Control_Foco_Boton = Nothing
        Me.Num_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_00.Control_Foco_Texto = Nothing
        Me.Num_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_00.Dibujar_Efecto_Hover_Boton = True
        Me.Num_00.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_00.EfectoHoverDefecto = True
        Me.Num_00.EfectoPresionadoDefecto = True
        Me.Num_00.EOLTab = False
        Me.Num_00.EspecialTecla = 0
        Me.Num_00.EspecialValor = Nothing
        Me.Num_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_00.FocusSelect = False
        Me.Num_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_00.Font3D_Color = System.Drawing.Color.White
        Me.Num_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_00.HabilitaCursorAbajo = False
        Me.Num_00.HabilitaCursorArriba = True
        Me.Num_00.HabilitaEnter = True
        Me.Num_00.HabilitaTab = False
        Me.Num_00.HeightAutoajuste = False
        Me.Num_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_00.Insert = False
        Me.Num_00.Location = New System.Drawing.Point(159, 31)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.MaxLength = 2
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 0
        Me.Num_00.NumEnteros = 2
        Me.Num_00.Obligatorio = False
        Me.Num_00.Parent = Nothing
        Me.Num_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_00.ReadOnly = False
        Me.Num_00.SelectionLenght_Texto = 0
        Me.Num_00.SelectionStart_Texto = 0
        Me.Num_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_00.SepDecimales = ","
        Me.Num_00.SepMiles = "."
        Me.Num_00.Size = New System.Drawing.Size(31, 21)
        Me.Num_00.TabIndex = 2
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = True
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "0"
        Me.Num_00.Value = 0R
        Me.Num_00.VerCero = False
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(15, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(141, 21)
        Me.Label2.TabIndex = 18019
        Me.Label2.Text = "Nº de líneas de detalle"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Chk_00
        '
        Me.Chk_00.Activo = True
        Me.Chk_00.Ajustar_Check_Texto = False
        Me.Chk_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_00.Aplicar_Borde3D = False
        Me.Chk_00.AplicarBackColorDisble = False
        Me.Chk_00.AplicarDegradado = False
        Me.Chk_00.AplicarDegradadoFondo = False
        Me.Chk_00.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_00.CambioSentidoDegradado = 0
        Me.Chk_00.CentrarCheckConTexto = False
        Me.Chk_00.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_00.CheckAnchoCircle = 4
        Me.Chk_00.CheckAplicarBackColorDisable = False
        Me.Chk_00.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_00.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_00.CheckColor = System.Drawing.Color.White
        Me.Chk_00.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_00.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_00.Checked = True
        Me.Chk_00.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_00.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_00.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_00.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_00.Control_Foco = Nothing
        Me.Chk_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_00.DownPicture = Nothing
        Me.Chk_00.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_00.EspecialTecla = 27
        Me.Chk_00.EspecialValor = "F"
        Me.Chk_00.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_00.EtiquetaEscalarPicture = False
        Me.Chk_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_00.Font3D_Color = System.Drawing.Color.White
        Me.Chk_00.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_00.HabilitaCursorAbajo = True
        Me.Chk_00.HabilitaCursorArriba = True
        Me.Chk_00.HabilitaEnter = True
        Me.Chk_00.HabilitaTab = True
        Me.Chk_00.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_00.Location = New System.Drawing.Point(18, 30)
        Me.Chk_00.MostrarHoverColor = True
        Me.Chk_00.Multilinea = False
        Me.Chk_00.Name = "Chk_00"
        Me.Chk_00.Orden = Nothing
        Me.Chk_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_00.Size = New System.Drawing.Size(265, 26)
        Me.Chk_00.TabIndex = 15212
        Me.Chk_00.Tag1 = Nothing
        Me.Chk_00.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_00.Texto = "Control cola embalaje"
        Me.Chk_00.UpPicture = Nothing
        '
        'SicoGroupBox3
        '
        Me.SicoGroupBox3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox3.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox3.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox3.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox3.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox3.Controls.Add(Me.Chk_06)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_05)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_04)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_03)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_02)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_01)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_00)
        Me.SicoGroupBox3.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox3.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox3.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox3.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox3.Location = New System.Drawing.Point(26, 247)
        Me.SicoGroupBox3.Name = "SicoGroupBox3"
        Me.SicoGroupBox3.Orden = Nothing
        Me.SicoGroupBox3.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox3.Size = New System.Drawing.Size(376, 295)
        Me.SicoGroupBox3.TabIndex = 15213
        Me.SicoGroupBox3.TabStop = True
        Me.SicoGroupBox3.Tag1 = Nothing
        Me.SicoGroupBox3.Texto = "Configuraciones fabricación"
        '
        'Chk_05
        '
        Me.Chk_05.Activo = True
        Me.Chk_05.Ajustar_Check_Texto = False
        Me.Chk_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_05.Aplicar_Borde3D = False
        Me.Chk_05.AplicarBackColorDisble = False
        Me.Chk_05.AplicarDegradado = False
        Me.Chk_05.AplicarDegradadoFondo = False
        Me.Chk_05.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_05.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_05.CambioSentidoDegradado = 0
        Me.Chk_05.CentrarCheckConTexto = False
        Me.Chk_05.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_05.CheckAnchoCircle = 4
        Me.Chk_05.CheckAplicarBackColorDisable = False
        Me.Chk_05.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_05.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_05.CheckColor = System.Drawing.Color.White
        Me.Chk_05.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_05.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_05.Checked = True
        Me.Chk_05.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_05.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_05.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_05.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_05.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_05.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_05.Control_Foco = Nothing
        Me.Chk_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_05.DownPicture = Nothing
        Me.Chk_05.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_05.EspecialTecla = 27
        Me.Chk_05.EspecialValor = "F"
        Me.Chk_05.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_05.EtiquetaEscalarPicture = False
        Me.Chk_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_05.Font3D_Color = System.Drawing.Color.White
        Me.Chk_05.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_05.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_05.HabilitaCursorAbajo = True
        Me.Chk_05.HabilitaCursorArriba = True
        Me.Chk_05.HabilitaEnter = True
        Me.Chk_05.HabilitaTab = True
        Me.Chk_05.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_05.Location = New System.Drawing.Point(18, 139)
        Me.Chk_05.MostrarHoverColor = True
        Me.Chk_05.Multilinea = False
        Me.Chk_05.Name = "Chk_05"
        Me.Chk_05.Orden = Nothing
        Me.Chk_05.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_05.Size = New System.Drawing.Size(265, 26)
        Me.Chk_05.TabIndex = 15217
        Me.Chk_05.Tag1 = Nothing
        Me.Chk_05.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_05.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_05.Texto = "Imprimir etiqueta Carenado"
        Me.Chk_05.UpPicture = Nothing
        '
        'Chk_04
        '
        Me.Chk_04.Activo = True
        Me.Chk_04.Ajustar_Check_Texto = False
        Me.Chk_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_04.Aplicar_Borde3D = False
        Me.Chk_04.AplicarBackColorDisble = False
        Me.Chk_04.AplicarDegradado = False
        Me.Chk_04.AplicarDegradadoFondo = False
        Me.Chk_04.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_04.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_04.CambioSentidoDegradado = 0
        Me.Chk_04.CentrarCheckConTexto = False
        Me.Chk_04.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_04.CheckAnchoCircle = 4
        Me.Chk_04.CheckAplicarBackColorDisable = False
        Me.Chk_04.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_04.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_04.CheckColor = System.Drawing.Color.White
        Me.Chk_04.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_04.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_04.Checked = True
        Me.Chk_04.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_04.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_04.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_04.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_04.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_04.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_04.Control_Foco = Nothing
        Me.Chk_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_04.DownPicture = Nothing
        Me.Chk_04.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_04.EspecialTecla = 27
        Me.Chk_04.EspecialValor = "F"
        Me.Chk_04.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_04.EtiquetaEscalarPicture = False
        Me.Chk_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_04.Font3D_Color = System.Drawing.Color.White
        Me.Chk_04.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_04.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_04.HabilitaCursorAbajo = True
        Me.Chk_04.HabilitaCursorArriba = True
        Me.Chk_04.HabilitaEnter = True
        Me.Chk_04.HabilitaTab = True
        Me.Chk_04.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_04.Location = New System.Drawing.Point(18, 254)
        Me.Chk_04.MostrarHoverColor = True
        Me.Chk_04.Multilinea = False
        Me.Chk_04.Name = "Chk_04"
        Me.Chk_04.Orden = Nothing
        Me.Chk_04.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_04.Size = New System.Drawing.Size(265, 26)
        Me.Chk_04.TabIndex = 15216
        Me.Chk_04.Tag1 = Nothing
        Me.Chk_04.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_04.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_04.Texto = "Grabar RFID en etiqueta P. Comercial"
        Me.Chk_04.UpPicture = Nothing
        '
        'Chk_03
        '
        Me.Chk_03.Activo = True
        Me.Chk_03.Ajustar_Check_Texto = False
        Me.Chk_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_03.Aplicar_Borde3D = False
        Me.Chk_03.AplicarBackColorDisble = False
        Me.Chk_03.AplicarDegradado = False
        Me.Chk_03.AplicarDegradadoFondo = False
        Me.Chk_03.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_03.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_03.CambioSentidoDegradado = 0
        Me.Chk_03.CentrarCheckConTexto = False
        Me.Chk_03.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_03.CheckAnchoCircle = 4
        Me.Chk_03.CheckAplicarBackColorDisable = False
        Me.Chk_03.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_03.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_03.CheckColor = System.Drawing.Color.White
        Me.Chk_03.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_03.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_03.Checked = True
        Me.Chk_03.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_03.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_03.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_03.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_03.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_03.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_03.Control_Foco = Nothing
        Me.Chk_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_03.DownPicture = Nothing
        Me.Chk_03.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_03.EspecialTecla = 27
        Me.Chk_03.EspecialValor = "F"
        Me.Chk_03.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_03.EtiquetaEscalarPicture = False
        Me.Chk_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_03.Font3D_Color = System.Drawing.Color.White
        Me.Chk_03.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_03.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_03.HabilitaCursorAbajo = True
        Me.Chk_03.HabilitaCursorArriba = True
        Me.Chk_03.HabilitaEnter = True
        Me.Chk_03.HabilitaTab = True
        Me.Chk_03.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_03.Location = New System.Drawing.Point(18, 177)
        Me.Chk_03.MostrarHoverColor = True
        Me.Chk_03.Multilinea = False
        Me.Chk_03.Name = "Chk_03"
        Me.Chk_03.Orden = Nothing
        Me.Chk_03.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_03.Size = New System.Drawing.Size(265, 26)
        Me.Chk_03.TabIndex = 15215
        Me.Chk_03.Tag1 = Nothing
        Me.Chk_03.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_03.Texto = "Grabar RFID en etiqueta Carenado"
        Me.Chk_03.UpPicture = Nothing
        '
        'Chk_02
        '
        Me.Chk_02.Activo = True
        Me.Chk_02.Ajustar_Check_Texto = False
        Me.Chk_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_02.Aplicar_Borde3D = False
        Me.Chk_02.AplicarBackColorDisble = False
        Me.Chk_02.AplicarDegradado = False
        Me.Chk_02.AplicarDegradadoFondo = False
        Me.Chk_02.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_02.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_02.CambioSentidoDegradado = 0
        Me.Chk_02.CentrarCheckConTexto = False
        Me.Chk_02.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_02.CheckAnchoCircle = 4
        Me.Chk_02.CheckAplicarBackColorDisable = False
        Me.Chk_02.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_02.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_02.CheckColor = System.Drawing.Color.White
        Me.Chk_02.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_02.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_02.Checked = True
        Me.Chk_02.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_02.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_02.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_02.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_02.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_02.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_02.Control_Foco = Nothing
        Me.Chk_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_02.DownPicture = Nothing
        Me.Chk_02.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_02.EspecialTecla = 27
        Me.Chk_02.EspecialValor = "F"
        Me.Chk_02.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_02.EtiquetaEscalarPicture = False
        Me.Chk_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_02.Font3D_Color = System.Drawing.Color.White
        Me.Chk_02.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_02.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_02.HabilitaCursorAbajo = True
        Me.Chk_02.HabilitaCursorArriba = True
        Me.Chk_02.HabilitaEnter = True
        Me.Chk_02.HabilitaTab = True
        Me.Chk_02.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_02.Location = New System.Drawing.Point(18, 103)
        Me.Chk_02.MostrarHoverColor = True
        Me.Chk_02.Multilinea = False
        Me.Chk_02.Name = "Chk_02"
        Me.Chk_02.Orden = Nothing
        Me.Chk_02.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_02.Size = New System.Drawing.Size(265, 26)
        Me.Chk_02.TabIndex = 15214
        Me.Chk_02.Tag1 = Nothing
        Me.Chk_02.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_02.Texto = "Grabar RFID en etiqueta Emisor"
        Me.Chk_02.UpPicture = Nothing
        '
        'Chk_01
        '
        Me.Chk_01.Activo = True
        Me.Chk_01.Ajustar_Check_Texto = False
        Me.Chk_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_01.Aplicar_Borde3D = False
        Me.Chk_01.AplicarBackColorDisble = False
        Me.Chk_01.AplicarDegradado = False
        Me.Chk_01.AplicarDegradadoFondo = False
        Me.Chk_01.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_01.CambioSentidoDegradado = 0
        Me.Chk_01.CentrarCheckConTexto = False
        Me.Chk_01.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_01.CheckAnchoCircle = 4
        Me.Chk_01.CheckAplicarBackColorDisable = False
        Me.Chk_01.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_01.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_01.CheckColor = System.Drawing.Color.White
        Me.Chk_01.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_01.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_01.Checked = True
        Me.Chk_01.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_01.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_01.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_01.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_01.Control_Foco = Nothing
        Me.Chk_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_01.DownPicture = Nothing
        Me.Chk_01.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_01.EspecialTecla = 27
        Me.Chk_01.EspecialValor = "F"
        Me.Chk_01.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_01.EtiquetaEscalarPicture = False
        Me.Chk_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_01.Font3D_Color = System.Drawing.Color.White
        Me.Chk_01.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_01.HabilitaCursorAbajo = True
        Me.Chk_01.HabilitaCursorArriba = True
        Me.Chk_01.HabilitaEnter = True
        Me.Chk_01.HabilitaTab = True
        Me.Chk_01.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_01.Location = New System.Drawing.Point(18, 67)
        Me.Chk_01.MostrarHoverColor = True
        Me.Chk_01.Multilinea = False
        Me.Chk_01.Name = "Chk_01"
        Me.Chk_01.Orden = Nothing
        Me.Chk_01.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_01.Size = New System.Drawing.Size(265, 26)
        Me.Chk_01.TabIndex = 15213
        Me.Chk_01.Tag1 = Nothing
        Me.Chk_01.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_01.Texto = "Grabar RFID en etiqueta Embalaje"
        Me.Chk_01.UpPicture = Nothing
        '
        'Chk_06
        '
        Me.Chk_06.Activo = True
        Me.Chk_06.Ajustar_Check_Texto = False
        Me.Chk_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_06.Aplicar_Borde3D = False
        Me.Chk_06.AplicarBackColorDisble = False
        Me.Chk_06.AplicarDegradado = False
        Me.Chk_06.AplicarDegradadoFondo = False
        Me.Chk_06.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_06.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_06.CambioSentidoDegradado = 0
        Me.Chk_06.CentrarCheckConTexto = False
        Me.Chk_06.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_06.CheckAnchoCircle = 4
        Me.Chk_06.CheckAplicarBackColorDisable = False
        Me.Chk_06.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_06.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_06.CheckColor = System.Drawing.Color.White
        Me.Chk_06.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_06.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_06.Checked = True
        Me.Chk_06.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_06.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_06.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_06.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Cuadrado
        Me.Chk_06.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_06.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_06.Control_Foco = Nothing
        Me.Chk_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_06.DownPicture = Nothing
        Me.Chk_06.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_06.EspecialTecla = 27
        Me.Chk_06.EspecialValor = "F"
        Me.Chk_06.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_06.EtiquetaEscalarPicture = False
        Me.Chk_06.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_06.Font3D_Color = System.Drawing.Color.White
        Me.Chk_06.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_06.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_06.HabilitaCursorAbajo = True
        Me.Chk_06.HabilitaCursorArriba = True
        Me.Chk_06.HabilitaEnter = True
        Me.Chk_06.HabilitaTab = True
        Me.Chk_06.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_06.Location = New System.Drawing.Point(18, 215)
        Me.Chk_06.MostrarHoverColor = True
        Me.Chk_06.Multilinea = False
        Me.Chk_06.Name = "Chk_06"
        Me.Chk_06.Orden = Nothing
        Me.Chk_06.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_06.Size = New System.Drawing.Size(265, 26)
        Me.Chk_06.TabIndex = 15218
        Me.Chk_06.Tag1 = Nothing
        Me.Chk_06.Tamano_Check = New System.Drawing.Size(20, 20)
        Me.Chk_06.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_06.Texto = "Lectura de etiqueta Carenado requerida"
        Me.Chk_06.UpPicture = Nothing
        '
        'frmConfigGenerales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(442, 594)
        Me.Controls.Add(Me.SicoGroupBox3)
        Me.Controls.Add(Me.SicoGroupBox2)
        Me.Controls.Add(Me.pnInfo)
        Me.Controls.Add(Me.SicoGroupBox1)
        Me.Controls.Add(Me.oBar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmConfigGenerales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuraciones generales"
        Me.oBar.ResumeLayout(False)
        Me.SicoGroupBox1.ResumeLayout(False)
        Me.SicoGroupBox2.ResumeLayout(False)
        Me.SicoGroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents FileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents FolderDialog As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents Hor_00 As SicontrolesWindowsNET.Texto.SicoHora
    Friend WithEvents SicoGroupBox1 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Hor_01 As SicontrolesWindowsNET.Texto.SicoHora
    Friend WithEvents Label14 As Label
    Friend WithEvents pnInfo As Label
    Friend WithEvents SicoGroupBox2 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Private WithEvents Chk_00 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents SicoGroupBox3 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Private WithEvents Chk_01 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_03 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_02 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_04 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_05 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_06 As SicontrolesWindowsNET.CheckBox.SicoCheck
End Class
