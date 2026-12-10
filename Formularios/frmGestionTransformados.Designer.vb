<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGestionTransformados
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGestionTransformados))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BtnG_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_07 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.GPed = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.AlfG_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.FocoG = New System.Windows.Forms.ListBox()
        Me.NumG_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.BotoneraG = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.sv = New System.Windows.Forms.VScrollBar()
        Me.GDet = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.AlfG_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.grpTransformacion = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        CType(Me.GPed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BotoneraG.SuspendLayout()
        CType(Me.GDet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpTransformacion.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.oBotonera.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.AutomaticDelay = 100
        Me.ToolTip1.ForeColor = System.Drawing.Color.Black
        '
        'BtnG_06
        '
        Me.BtnG_06.Ajustar_Texto_Imagen = False
        Me.BtnG_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_06.BCargando = False
        Me.BtnG_06.BevelWidth = 1
        Me.BtnG_06.BotonEscalarPicture = False
        Me.BtnG_06.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_06.CambioSentidoDegradado = 0
        Me.BtnG_06.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_06.Check_Checked = False
        Me.BtnG_06.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_06.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_06.Check_Usar = False
        Me.BtnG_06.CheckState = False
        Me.BtnG_06.CheckState_Color = False
        Me.BtnG_06.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_06.CheckState_Usar = False
        Me.BtnG_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_06.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_06.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_06.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_06.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_06.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_06.Control_Foco = Nothing
        Me.BtnG_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_06.Dibujar_Efecto_Hover = True
        Me.BtnG_06.Dibujar_Efecto_Presionado = True
        Me.BtnG_06.DibujarBorde = False
        Me.BtnG_06.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_06.EfectoHoverDefecto = False
        Me.BtnG_06.EfectoPresionadoDefecto = True
        Me.BtnG_06.EspecialTecla = 0
        Me.BtnG_06.EspecialValor = Nothing
        Me.BtnG_06.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_06.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_06.HabilitaCursorAbajo = True
        Me.BtnG_06.HabilitaCursorArriba = True
        Me.BtnG_06.HabilitaEnter = True
        Me.BtnG_06.HabilitaTab = True
        Me.BtnG_06.Image = CType(resources.GetObject("BtnG_06.Image"), System.Drawing.Image)
        Me.BtnG_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_06.Location = New System.Drawing.Point(363, 1)
        Me.BtnG_06.MuestraFoco = True
        Me.BtnG_06.Multilinea = False
        Me.BtnG_06.Name = "BtnG_06"
        Me.BtnG_06.Orden = Nothing
        Me.BtnG_06.OutlookBar_AlineacionDerecha = False
        Me.BtnG_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_06.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_06.TabIndex = 10025
        Me.BtnG_06.Tag1 = Nothing
        Me.BtnG_06.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnG_06.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnG_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_06.Texto2 = ""
        Me.BtnG_06.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_06, "Grabar línea")
        Me.BtnG_06.UseVisualStyleBackColor = False
        Me.BtnG_06.Visible = False
        '
        'BtnG_05
        '
        Me.BtnG_05.Ajustar_Texto_Imagen = False
        Me.BtnG_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_05.BCargando = False
        Me.BtnG_05.BevelWidth = 1
        Me.BtnG_05.BotonEscalarPicture = False
        Me.BtnG_05.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_05.CambioSentidoDegradado = 0
        Me.BtnG_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_05.Check_Checked = False
        Me.BtnG_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_05.Check_Usar = False
        Me.BtnG_05.CheckState = False
        Me.BtnG_05.CheckState_Color = False
        Me.BtnG_05.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_05.CheckState_Usar = False
        Me.BtnG_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_05.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_05.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_05.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_05.Control_Foco = Nothing
        Me.BtnG_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_05.Dibujar_Efecto_Hover = True
        Me.BtnG_05.Dibujar_Efecto_Presionado = True
        Me.BtnG_05.DibujarBorde = False
        Me.BtnG_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_05.EfectoHoverDefecto = False
        Me.BtnG_05.EfectoPresionadoDefecto = True
        Me.BtnG_05.EspecialTecla = 0
        Me.BtnG_05.EspecialValor = Nothing
        Me.BtnG_05.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_05.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_05.HabilitaCursorAbajo = True
        Me.BtnG_05.HabilitaCursorArriba = True
        Me.BtnG_05.HabilitaEnter = True
        Me.BtnG_05.HabilitaTab = True
        Me.BtnG_05.Image = CType(resources.GetObject("BtnG_05.Image"), System.Drawing.Image)
        Me.BtnG_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_05.Location = New System.Drawing.Point(330, 1)
        Me.BtnG_05.MuestraFoco = True
        Me.BtnG_05.Multilinea = False
        Me.BtnG_05.Name = "BtnG_05"
        Me.BtnG_05.Orden = Nothing
        Me.BtnG_05.OutlookBar_AlineacionDerecha = False
        Me.BtnG_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_05.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_05.TabIndex = 10024
        Me.BtnG_05.Tag1 = Nothing
        Me.BtnG_05.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnG_05.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnG_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_05.Texto2 = ""
        Me.BtnG_05.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_05, "Eliminar línea")
        Me.BtnG_05.UseVisualStyleBackColor = False
        '
        'BtnG_04
        '
        Me.BtnG_04.Ajustar_Texto_Imagen = False
        Me.BtnG_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_04.BCargando = False
        Me.BtnG_04.BevelWidth = 1
        Me.BtnG_04.BotonEscalarPicture = False
        Me.BtnG_04.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_04.CambioSentidoDegradado = 0
        Me.BtnG_04.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_04.Check_Checked = False
        Me.BtnG_04.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_04.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_04.Check_Usar = False
        Me.BtnG_04.CheckState = False
        Me.BtnG_04.CheckState_Color = False
        Me.BtnG_04.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_04.CheckState_Usar = False
        Me.BtnG_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_04.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_04.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_04.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_04.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_04.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_04.Control_Foco = Nothing
        Me.BtnG_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_04.Dibujar_Efecto_Hover = True
        Me.BtnG_04.Dibujar_Efecto_Presionado = True
        Me.BtnG_04.DibujarBorde = False
        Me.BtnG_04.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_04.EfectoHoverDefecto = False
        Me.BtnG_04.EfectoPresionadoDefecto = True
        Me.BtnG_04.EspecialTecla = 0
        Me.BtnG_04.EspecialValor = Nothing
        Me.BtnG_04.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_04.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_04.HabilitaCursorAbajo = True
        Me.BtnG_04.HabilitaCursorArriba = True
        Me.BtnG_04.HabilitaEnter = True
        Me.BtnG_04.HabilitaTab = True
        Me.BtnG_04.Image = CType(resources.GetObject("BtnG_04.Image"), System.Drawing.Image)
        Me.BtnG_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_04.Location = New System.Drawing.Point(297, 1)
        Me.BtnG_04.MuestraFoco = True
        Me.BtnG_04.Multilinea = False
        Me.BtnG_04.Name = "BtnG_04"
        Me.BtnG_04.Orden = Nothing
        Me.BtnG_04.OutlookBar_AlineacionDerecha = False
        Me.BtnG_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_04.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_04.TabIndex = 10023
        Me.BtnG_04.Tag1 = Nothing
        Me.BtnG_04.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnG_04.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnG_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_04.Texto2 = ""
        Me.BtnG_04.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_04, "Insertar línea")
        Me.BtnG_04.UseVisualStyleBackColor = False
        '
        'BtnG_03
        '
        Me.BtnG_03.Ajustar_Texto_Imagen = False
        Me.BtnG_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_03.BCargando = False
        Me.BtnG_03.BevelWidth = 1
        Me.BtnG_03.BotonEscalarPicture = False
        Me.BtnG_03.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_03.CambioSentidoDegradado = 0
        Me.BtnG_03.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_03.Check_Checked = False
        Me.BtnG_03.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_03.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_03.Check_Usar = False
        Me.BtnG_03.CheckState = False
        Me.BtnG_03.CheckState_Color = False
        Me.BtnG_03.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_03.CheckState_Usar = False
        Me.BtnG_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_03.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_03.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_03.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_03.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_03.Control_Foco = Nothing
        Me.BtnG_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_03.Dibujar_Efecto_Hover = True
        Me.BtnG_03.Dibujar_Efecto_Presionado = True
        Me.BtnG_03.DibujarBorde = False
        Me.BtnG_03.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_03.EfectoHoverDefecto = False
        Me.BtnG_03.EfectoPresionadoDefecto = True
        Me.BtnG_03.EspecialTecla = 0
        Me.BtnG_03.EspecialValor = Nothing
        Me.BtnG_03.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_03.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_03.HabilitaCursorAbajo = True
        Me.BtnG_03.HabilitaCursorArriba = True
        Me.BtnG_03.HabilitaEnter = True
        Me.BtnG_03.HabilitaTab = True
        Me.BtnG_03.Image = CType(resources.GetObject("BtnG_03.Image"), System.Drawing.Image)
        Me.BtnG_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_03.Location = New System.Drawing.Point(264, 1)
        Me.BtnG_03.MuestraFoco = True
        Me.BtnG_03.Multilinea = False
        Me.BtnG_03.Name = "BtnG_03"
        Me.BtnG_03.Orden = Nothing
        Me.BtnG_03.OutlookBar_AlineacionDerecha = False
        Me.BtnG_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_03.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_03.TabIndex = 1004
        Me.BtnG_03.Tag1 = Nothing
        Me.BtnG_03.TamCajaEnter = New System.Drawing.SizeF(43.92789!, 13.66406!)
        Me.BtnG_03.TamCajaEnterRc = New System.Drawing.Rectangle(-7, 7, 48, 13)
        Me.BtnG_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_03.Texto2 = ""
        Me.BtnG_03.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_03, "Línea siguiente")
        Me.BtnG_03.UseVisualStyleBackColor = False
        '
        'BtnG_02
        '
        Me.BtnG_02.Ajustar_Texto_Imagen = False
        Me.BtnG_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_02.BCargando = False
        Me.BtnG_02.BevelWidth = 1
        Me.BtnG_02.BotonEscalarPicture = False
        Me.BtnG_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_02.CambioSentidoDegradado = 0
        Me.BtnG_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_02.Check_Checked = False
        Me.BtnG_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_02.Check_Usar = False
        Me.BtnG_02.CheckState = False
        Me.BtnG_02.CheckState_Color = False
        Me.BtnG_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_02.CheckState_Usar = False
        Me.BtnG_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_02.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_02.Control_Foco = Nothing
        Me.BtnG_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_02.Dibujar_Efecto_Hover = True
        Me.BtnG_02.Dibujar_Efecto_Presionado = True
        Me.BtnG_02.DibujarBorde = False
        Me.BtnG_02.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_02.EfectoHoverDefecto = False
        Me.BtnG_02.EfectoPresionadoDefecto = True
        Me.BtnG_02.EspecialTecla = 0
        Me.BtnG_02.EspecialValor = Nothing
        Me.BtnG_02.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_02.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_02.HabilitaCursorAbajo = True
        Me.BtnG_02.HabilitaCursorArriba = True
        Me.BtnG_02.HabilitaEnter = True
        Me.BtnG_02.HabilitaTab = True
        Me.BtnG_02.Image = CType(resources.GetObject("BtnG_02.Image"), System.Drawing.Image)
        Me.BtnG_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_02.Location = New System.Drawing.Point(231, 1)
        Me.BtnG_02.MuestraFoco = True
        Me.BtnG_02.Multilinea = False
        Me.BtnG_02.Name = "BtnG_02"
        Me.BtnG_02.Orden = Nothing
        Me.BtnG_02.OutlookBar_AlineacionDerecha = False
        Me.BtnG_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_02.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_02.TabIndex = 1003
        Me.BtnG_02.Tag1 = Nothing
        Me.BtnG_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnG_02.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnG_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_02.Texto2 = ""
        Me.BtnG_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_02, "Línea anterior")
        Me.BtnG_02.UseVisualStyleBackColor = False
        '
        'BtnG_01
        '
        Me.BtnG_01.Ajustar_Texto_Imagen = False
        Me.BtnG_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_01.BCargando = False
        Me.BtnG_01.BevelWidth = 1
        Me.BtnG_01.BotonEscalarPicture = False
        Me.BtnG_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_01.CambioSentidoDegradado = 0
        Me.BtnG_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_01.Check_Checked = False
        Me.BtnG_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_01.Check_Usar = False
        Me.BtnG_01.CheckState = False
        Me.BtnG_01.CheckState_Color = False
        Me.BtnG_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_01.CheckState_Usar = False
        Me.BtnG_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_01.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_01.Control_Foco = Nothing
        Me.BtnG_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_01.Dibujar_Efecto_Hover = True
        Me.BtnG_01.Dibujar_Efecto_Presionado = True
        Me.BtnG_01.DibujarBorde = False
        Me.BtnG_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_01.EfectoHoverDefecto = False
        Me.BtnG_01.EfectoPresionadoDefecto = True
        Me.BtnG_01.EspecialTecla = 0
        Me.BtnG_01.EspecialValor = Nothing
        Me.BtnG_01.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_01.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_01.HabilitaCursorAbajo = True
        Me.BtnG_01.HabilitaCursorArriba = True
        Me.BtnG_01.HabilitaEnter = True
        Me.BtnG_01.HabilitaTab = True
        Me.BtnG_01.Image = CType(resources.GetObject("BtnG_01.Image"), System.Drawing.Image)
        Me.BtnG_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_01.Location = New System.Drawing.Point(198, 1)
        Me.BtnG_01.MuestraFoco = True
        Me.BtnG_01.Multilinea = False
        Me.BtnG_01.Name = "BtnG_01"
        Me.BtnG_01.Orden = Nothing
        Me.BtnG_01.OutlookBar_AlineacionDerecha = False
        Me.BtnG_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_01.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_01.TabIndex = 10022
        Me.BtnG_01.Tag1 = Nothing
        Me.BtnG_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnG_01.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnG_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_01.Texto2 = ""
        Me.BtnG_01.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_01, "Ultima línea")
        Me.BtnG_01.UseVisualStyleBackColor = False
        '
        'BtnG_00
        '
        Me.BtnG_00.Ajustar_Texto_Imagen = False
        Me.BtnG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_00.BCargando = False
        Me.BtnG_00.BevelWidth = 1
        Me.BtnG_00.BotonEscalarPicture = False
        Me.BtnG_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnG_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnG_00.CambioSentidoDegradado = 0
        Me.BtnG_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_00.Check_Checked = False
        Me.BtnG_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_00.Check_Usar = False
        Me.BtnG_00.CheckState = False
        Me.BtnG_00.CheckState_Color = False
        Me.BtnG_00.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_00.CheckState_Usar = False
        Me.BtnG_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnG_00.ColorFuente = System.Drawing.Color.Black
        Me.BtnG_00.Control_Foco = Nothing
        Me.BtnG_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnG_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_00.Dibujar_Efecto_Hover = True
        Me.BtnG_00.Dibujar_Efecto_Presionado = True
        Me.BtnG_00.DibujarBorde = False
        Me.BtnG_00.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_00.EfectoHoverDefecto = False
        Me.BtnG_00.EfectoPresionadoDefecto = True
        Me.BtnG_00.EspecialTecla = 0
        Me.BtnG_00.EspecialValor = Nothing
        Me.BtnG_00.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_00.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_00.HabilitaCursorAbajo = True
        Me.BtnG_00.HabilitaCursorArriba = True
        Me.BtnG_00.HabilitaEnter = True
        Me.BtnG_00.HabilitaTab = True
        Me.BtnG_00.Image = CType(resources.GetObject("BtnG_00.Image"), System.Drawing.Image)
        Me.BtnG_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnG_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnG_00.Location = New System.Drawing.Point(165, 1)
        Me.BtnG_00.MuestraFoco = True
        Me.BtnG_00.Multilinea = False
        Me.BtnG_00.Name = "BtnG_00"
        Me.BtnG_00.Orden = Nothing
        Me.BtnG_00.OutlookBar_AlineacionDerecha = False
        Me.BtnG_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_00.Size = New System.Drawing.Size(33, 26)
        Me.BtnG_00.TabIndex = 10011
        Me.BtnG_00.Tag1 = Nothing
        Me.BtnG_00.TamCajaEnter = New System.Drawing.SizeF(38.25602!, 13.66406!)
        Me.BtnG_00.TamCajaEnterRc = New System.Drawing.Rectangle(-2, 4, 43, 13)
        Me.BtnG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_00.Texto2 = ""
        Me.BtnG_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_00, "Primera línea")
        Me.BtnG_00.UseVisualStyleBackColor = False
        '
        'BtnG_07
        '
        Me.BtnG_07.Ajustar_Texto_Imagen = False
        Me.BtnG_07.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnG_07.BCargando = False
        Me.BtnG_07.BevelWidth = 1
        Me.BtnG_07.BotonEscalarPicture = False
        Me.BtnG_07.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnG_07.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.BtnG_07.CambioSentidoDegradado = 0
        Me.BtnG_07.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnG_07.Check_Checked = False
        Me.BtnG_07.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnG_07.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnG_07.Check_Usar = False
        Me.BtnG_07.CheckState = False
        Me.BtnG_07.CheckState_Color = False
        Me.BtnG_07.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnG_07.CheckState_Usar = False
        Me.BtnG_07.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_07.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnG_07.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.BtnG_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_07.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnG_07.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnG_07.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_07.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_07.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_07.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnG_07.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnG_07.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnG_07.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnG_07.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnG_07.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnG_07.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BtnG_07.ColorFuente = System.Drawing.Color.White
        Me.BtnG_07.Control_Foco = Nothing
        Me.BtnG_07.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.BtnG_07.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnG_07.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnG_07.Dibujar_Efecto_Hover = True
        Me.BtnG_07.Dibujar_Efecto_Presionado = True
        Me.BtnG_07.DibujarBorde = True
        Me.BtnG_07.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnG_07.EfectoHoverDefecto = False
        Me.BtnG_07.EfectoPresionadoDefecto = True
        Me.BtnG_07.EspecialTecla = 27
        Me.BtnG_07.EspecialValor = "F"
        Me.BtnG_07.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnG_07.Font3D_Color = System.Drawing.Color.White
        Me.BtnG_07.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnG_07.HabilitaCursorAbajo = True
        Me.BtnG_07.HabilitaCursorArriba = True
        Me.BtnG_07.HabilitaEnter = True
        Me.BtnG_07.HabilitaTab = True
        Me.BtnG_07.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnG_07.ImagenAjustesLocalizacion = New System.Drawing.Point(20, 0)
        Me.BtnG_07.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.BtnG_07.Location = New System.Drawing.Point(1, 1)
        Me.BtnG_07.MuestraFoco = True
        Me.BtnG_07.Multilinea = True
        Me.BtnG_07.Name = "BtnG_07"
        Me.BtnG_07.Orden = Nothing
        Me.BtnG_07.OutlookBar_AlineacionDerecha = False
        Me.BtnG_07.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnG_07.Size = New System.Drawing.Size(164, 26)
        Me.BtnG_07.TabIndex = 18055
        Me.BtnG_07.Tag1 = Nothing
        Me.BtnG_07.TamCajaEnter = New System.Drawing.SizeF(159.8468!, 14.74365!)
        Me.BtnG_07.TamCajaEnterRc = New System.Drawing.Rectangle(0, 6, 164, 14)
        Me.BtnG_07.Text = "Devolución a Proveedor"
        Me.BtnG_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnG_07.Texto2 = ""
        Me.BtnG_07.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnG_07, "Marcar línea para enviar a Gestión de devoluciones")
        Me.BtnG_07.UseVisualStyleBackColor = False
        '
        'GPed
        '
        Me.GPed.AutoResize = True
        Me.GPed.AutoSearchDelay = 2.0R
        Me.GPed.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GPed.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.GPed.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GPed.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GPed.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GPed.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GPed.Location = New System.Drawing.Point(0, 26)
        Me.GPed.Name = "GPed"
        Me.GPed.NodeClosedPicture = Nothing
        Me.GPed.NodeOpenPicture = Nothing
        Me.GPed.OutlineCol = -1
        Me.GPed.Size = New System.Drawing.Size(671, 523)
        Me.GPed.StyleInfo = resources.GetString("GPed.StyleInfo")
        Me.GPed.TabIndex = 15073
        Me.GPed.TreeColor = System.Drawing.Color.DarkGray
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(-20, 0)
        Me.Btn_00.BCargando = False
        Me.Btn_00.BevelWidth = 1
        Me.Btn_00.BotonEscalarPicture = False
        Me.Btn_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_00.CambioSentidoDegradado = 0
        Me.Btn_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_00.Check_Checked = False
        Me.Btn_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_00.Check_Usar = False
        Me.Btn_00.CheckState = False
        Me.Btn_00.CheckState_Color = False
        Me.Btn_00.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_00.CheckState_Usar = False
        Me.Btn_00.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_00.ColorFuente = System.Drawing.Color.Green
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.EfectoHoverDefecto = False
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 27
        Me.Btn_00.EspecialValor = "F"
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(20, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.Btn_00.Location = New System.Drawing.Point(169, 229)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(247, 50)
        Me.Btn_00.TabIndex = 18044
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(79.19563!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(75, 24, 84, 17)
        Me.Btn_00.Text = "Grabar transformación"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "clock.png")
        Me.imageList1.Images.SetKeyName(1, "check.png")
        Me.imageList1.Images.SetKeyName(2, "delete.png")
        Me.imageList1.Images.SetKeyName(3, "asientost.png")
        '
        'AlfG_00
        '
        Me.AlfG_00.A_Mayusculas = True
        Me.AlfG_00.A_Minusculas = False
        Me.AlfG_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.AlfG_00.AdmitirBlancos = True
        Me.AlfG_00.AdmitirLetras = True
        Me.AlfG_00.AdmitirNumeros = True
        Me.AlfG_00.Ajusta_Alto_Boton = True
        Me.AlfG_00.Ajustar_Texto_Imagen = False
        Me.AlfG_00.AjustarAnchoCajaSinBoton = True
        Me.AlfG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.AlfG_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.AlfG_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.AlfG_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.AlfG_00.BackColorTexto = System.Drawing.Color.White
        Me.AlfG_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.AlfG_00.BevelWidth_Boton = 2
        Me.AlfG_00.BotonBusqueda = True
        Me.AlfG_00.BotonEscalarPicture = False
        Me.AlfG_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.AlfG_00.BotonHeight = 18
        Me.AlfG_00.BotonPicture = CType(resources.GetObject("AlfG_00.BotonPicture"), System.Drawing.Image)
        Me.AlfG_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.AlfG_00.BotonSeparacion = 1
        Me.AlfG_00.BotonSiempreVisible = False
        Me.AlfG_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.AlfG_00.BotonWidth = 22
        Me.AlfG_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.AlfG_00.CambioSentidoDegradado = 0
        Me.AlfG_00.CaracterRellenar = ""
        Me.AlfG_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.AlfG_00.CaretaAlto = 13
        Me.AlfG_00.CaretaAncho = 5
        Me.AlfG_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.AlfG_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.AlfG_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.AlfG_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.AlfG_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.AlfG_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.AlfG_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.AlfG_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.AlfG_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.AlfG_00.Control_Foco_Boton = Nothing
        Me.AlfG_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.AlfG_00.Control_Foco_Texto = Nothing
        Me.AlfG_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.AlfG_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.AlfG_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.AlfG_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.AlfG_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.AlfG_00.Dibujar_Efecto_Hover_Boton = True
        Me.AlfG_00.Dibujar_Efecto_Presionado_Boton = True
        Me.AlfG_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.AlfG_00.EfectoHoverDefecto = True
        Me.AlfG_00.EfectoPresionadoDefecto = True
        Me.AlfG_00.EOLTab = False
        Me.AlfG_00.EspecialTecla = 27
        Me.AlfG_00.EspecialValor = "F"
        Me.AlfG_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfG_00.FocusSelect = True
        Me.AlfG_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.AlfG_00.Font3D_Color = System.Drawing.Color.White
        Me.AlfG_00.ForeColorTexto = System.Drawing.Color.Black
        Me.AlfG_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.AlfG_00.HabilitaCursorAbajo = True
        Me.AlfG_00.HabilitaCursorArriba = True
        Me.AlfG_00.HabilitaEnter = True
        Me.AlfG_00.HabilitaTab = False
        Me.AlfG_00.HeightAutoajuste = False
        Me.AlfG_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.AlfG_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.AlfG_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.AlfG_00.Insert = False
        Me.AlfG_00.Location = New System.Drawing.Point(23, 152)
        Me.AlfG_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.AlfG_00.MaxLength = 2
        Me.AlfG_00.MaxLengthAutoAjuste = True
        Me.AlfG_00.MuestraFoco_Boton = True
        Me.AlfG_00.Multilinea_Boton = False
        Me.AlfG_00.Name = "AlfG_00"
        Me.AlfG_00.Obligatorio = False
        Me.AlfG_00.Parent = Nothing
        Me.AlfG_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.AlfG_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.AlfG_00.ReadOnly = False
        Me.AlfG_00.RellenarConCaracteres = False
        Me.AlfG_00.RellenarPorDelante = False
        Me.AlfG_00.SelectionLenght_Texto = 0
        Me.AlfG_00.SelectionStart_Texto = 0
        Me.AlfG_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlfG_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.AlfG_00.SinFiltro = True
        Me.AlfG_00.Size = New System.Drawing.Size(49, 21)
        Me.AlfG_00.TabIndex = 0
        Me.AlfG_00.TablaCaracteres = ""
        Me.AlfG_00.Tag1 = Nothing
        Me.AlfG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.Texto_Boton = ""
        Me.AlfG_00.Texto_Enabled = True
        Me.AlfG_00.TextoToolTip = ""
        Me.AlfG_00.TextoToolTipBoton = "Buscar (F2)"
        Me.AlfG_00.UsarToolTip = True
        Me.AlfG_00.UsarToolTipBoton = False
        Me.AlfG_00.UtilizarTablaCaracteres = False
        Me.AlfG_00.VacioValorPorDefecto = Nothing
        '
        'FocoG
        '
        Me.FocoG.BackColor = System.Drawing.SystemColors.Control
        Me.FocoG.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoG.FormattingEnabled = True
        Me.FocoG.Location = New System.Drawing.Point(415, 158)
        Me.FocoG.Name = "FocoG"
        Me.FocoG.Size = New System.Drawing.Size(51, 17)
        Me.FocoG.TabIndex = 3
        '
        'NumG_00
        '
        Me.NumG_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.NumG_00.Ajusta_Alto_Boton = True
        Me.NumG_00.Ajustar_Texto_Imagen = False
        Me.NumG_00.AjustarDerechaPerderFoco = False
        Me.NumG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.NumG_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.NumG_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.NumG_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.NumG_00.BackColor = System.Drawing.SystemColors.Control
        Me.NumG_00.BackColorTexto = System.Drawing.Color.White
        Me.NumG_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.NumG_00.BevelWidth_Boton = 1
        Me.NumG_00.BotonBusqueda = False
        Me.NumG_00.BotonEscalarPicture = False
        Me.NumG_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.NumG_00.BotonHeight = 35
        Me.NumG_00.BotonPicture = Nothing
        Me.NumG_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.NumG_00.BotonSeparacion = 2
        Me.NumG_00.BotonSiempreVisible = False
        Me.NumG_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.NumG_00.BotonWidth = 25
        Me.NumG_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.NumG_00.CambioSentidoDegradado = 0
        Me.NumG_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.NumG_00.CaretaAlto = 13
        Me.NumG_00.CaretaAncho = 5
        Me.NumG_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.NumG_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.NumG_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.NumG_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.NumG_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.NumG_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.NumG_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.NumG_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.NumG_00.Color_Solido = System.Drawing.Color.Blue
        Me.NumG_00.Control_Foco_Boton = Nothing
        Me.NumG_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.NumG_00.Control_Foco_Texto = Nothing
        Me.NumG_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.NumG_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.NumG_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.NumG_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.NumG_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.NumG_00.Dibujar_Efecto_Hover_Boton = True
        Me.NumG_00.Dibujar_Efecto_Presionado_Boton = True
        Me.NumG_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.NumG_00.EfectoHoverDefecto = True
        Me.NumG_00.EfectoPresionadoDefecto = True
        Me.NumG_00.EOLTab = False
        Me.NumG_00.EspecialTecla = 0
        Me.NumG_00.EspecialValor = Nothing
        Me.NumG_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.NumG_00.FocusSelect = True
        Me.NumG_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.NumG_00.Font3D_Color = System.Drawing.Color.White
        Me.NumG_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.NumG_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.NumG_00.HabilitaCursorAbajo = False
        Me.NumG_00.HabilitaCursorArriba = True
        Me.NumG_00.HabilitaEnter = True
        Me.NumG_00.HabilitaTab = False
        Me.NumG_00.HeightAutoajuste = False
        Me.NumG_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.NumG_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.NumG_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.NumG_00.Insert = False
        Me.NumG_00.Location = New System.Drawing.Point(360, 152)
        Me.NumG_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.NumG_00.MaxLength = 7
        Me.NumG_00.MaxLengthAutoAjuste = False
        Me.NumG_00.MuestraFoco_Boton = True
        Me.NumG_00.Multilinea_Boton = False
        Me.NumG_00.Name = "NumG_00"
        Me.NumG_00.NumDecimales = 2
        Me.NumG_00.NumEnteros = 4
        Me.NumG_00.Obligatorio = False
        Me.NumG_00.Parent = Nothing
        Me.NumG_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.NumG_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.NumG_00.ReadOnly = False
        Me.NumG_00.SelectionLenght_Texto = 0
        Me.NumG_00.SelectionStart_Texto = 0
        Me.NumG_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.NumG_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.NumG_00.SepDecimales = ","
        Me.NumG_00.SepMiles = "."
        Me.NumG_00.Size = New System.Drawing.Size(49, 21)
        Me.NumG_00.TabIndex = 2
        Me.NumG_00.Tag1 = Nothing
        Me.NumG_00.Text = "0,00"
        Me.NumG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_00.Texto_Boton = "..."
        Me.NumG_00.Texto_Enabled = True
        Me.NumG_00.VacioValorPorDefecto = Nothing
        Me.NumG_00.ValorDecimal = "0"
        Me.NumG_00.Value = 0R
        Me.NumG_00.VerCero = True
        '
        'BotoneraG
        '
        Me.BotoneraG.Ajustar_Fondo = False
        Me.BotoneraG.Ajustar_Texto_Imagen = False
        Me.BotoneraG.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BotoneraG.AutoCentrado = False
        Me.BotoneraG.BCargando = False
        Me.BotoneraG.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.BotoneraG.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.BotoneraG.BevelWidth = 1
        Me.BotoneraG.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.BotoneraG.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.BotoneraG.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BotoneraG.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BotoneraG.Color_Solido = System.Drawing.SystemColors.Control
        Me.BotoneraG.Controls.Add(Me.BtnG_06)
        Me.BotoneraG.Controls.Add(Me.BtnG_05)
        Me.BotoneraG.Controls.Add(Me.BtnG_04)
        Me.BotoneraG.Controls.Add(Me.BtnG_03)
        Me.BotoneraG.Controls.Add(Me.BtnG_02)
        Me.BotoneraG.Controls.Add(Me.BtnG_01)
        Me.BotoneraG.Controls.Add(Me.BtnG_00)
        Me.BotoneraG.Controls.Add(Me.BtnG_07)
        Me.BotoneraG.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.BotoneraG.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BotoneraG.Font3D_Color = System.Drawing.Color.Empty
        Me.BotoneraG.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotoneraG.FontCaption_Color = System.Drawing.Color.White
        Me.BotoneraG.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotoneraG.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.BotoneraG.FormAnchoBarra = 20
        Me.BotoneraG.FormBotonCerrar = False
        Me.BotoneraG.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.BotoneraG.GradosGiro_Texto = 0!
        Me.BotoneraG.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraG.Location = New System.Drawing.Point(25, 180)
        Me.BotoneraG.Multilinea = False
        Me.BotoneraG.Name = "BotoneraG"
        Me.BotoneraG.Padding = New System.Windows.Forms.Padding(1)
        Me.BotoneraG.Personalizado = Nothing
        Me.BotoneraG.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BotoneraG.SimilForm = False
        Me.BotoneraG.Size = New System.Drawing.Size(406, 28)
        Me.BotoneraG.StreechImagen = False
        Me.BotoneraG.TabIndex = 18054
        Me.BotoneraG.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.BotoneraG.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraG.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.BotoneraG.Texto = ""
        Me.BotoneraG.Texto_SimilForm = ""
        Me.BotoneraG.Timer_Activo = False
        Me.BotoneraG.Timer_Tiempo = 500
        Me.BotoneraG.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'sv
        '
        Me.sv.Location = New System.Drawing.Point(450, 28)
        Me.sv.Name = "sv"
        Me.sv.Size = New System.Drawing.Size(15, 148)
        Me.sv.TabIndex = 18053
        '
        'GDet
        '
        Me.GDet.AutoResize = True
        Me.GDet.AutoSearchDelay = 2.0R
        Me.GDet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GDet.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.GDet.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GDet.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GDet.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GDet.Location = New System.Drawing.Point(9, 28)
        Me.GDet.Name = "GDet"
        Me.GDet.NodeClosedPicture = Nothing
        Me.GDet.NodeOpenPicture = Nothing
        Me.GDet.OutlineCol = -1
        Me.GDet.Size = New System.Drawing.Size(422, 109)
        Me.GDet.StyleInfo = resources.GetString("GDet.StyleInfo")
        Me.GDet.TabIndex = 18052
        Me.GDet.TreeColor = System.Drawing.Color.DarkGray
        '
        'AlfG_01
        '
        Me.AlfG_01.A_Mayusculas = False
        Me.AlfG_01.A_Minusculas = False
        Me.AlfG_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.AlfG_01.AdmitirBlancos = False
        Me.AlfG_01.AdmitirLetras = False
        Me.AlfG_01.AdmitirNumeros = False
        Me.AlfG_01.Ajusta_Alto_Boton = True
        Me.AlfG_01.Ajustar_Texto_Imagen = False
        Me.AlfG_01.AjustarAnchoCajaSinBoton = True
        Me.AlfG_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.AlfG_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.AlfG_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.AlfG_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.AlfG_01.BackColorTexto = System.Drawing.Color.White
        Me.AlfG_01.BackColorTextoDisabled = System.Drawing.Color.White
        Me.AlfG_01.BevelWidth_Boton = 1
        Me.AlfG_01.BotonBusqueda = False
        Me.AlfG_01.BotonEscalarPicture = False
        Me.AlfG_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.AlfG_01.BotonHeight = 18
        Me.AlfG_01.BotonPicture = Nothing
        Me.AlfG_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.AlfG_01.BotonSeparacion = 2
        Me.AlfG_01.BotonSiempreVisible = False
        Me.AlfG_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.AlfG_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.AlfG_01.CambioSentidoDegradado = 0
        Me.AlfG_01.CaracterRellenar = ""
        Me.AlfG_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.AlfG_01.CaretaAlto = 13
        Me.AlfG_01.CaretaAncho = 1
        Me.AlfG_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.AlfG_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.AlfG_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.AlfG_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.AlfG_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.AlfG_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.AlfG_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.AlfG_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.AlfG_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.AlfG_01.Control_Foco_Boton = Nothing
        Me.AlfG_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.AlfG_01.Control_Foco_Texto = Nothing
        Me.AlfG_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.AlfG_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.AlfG_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.AlfG_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.AlfG_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.AlfG_01.Dibujar_Efecto_Hover_Boton = True
        Me.AlfG_01.Dibujar_Efecto_Presionado_Boton = True
        Me.AlfG_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.AlfG_01.EfectoHoverDefecto = True
        Me.AlfG_01.EfectoPresionadoDefecto = True
        Me.AlfG_01.EOLTab = False
        Me.AlfG_01.EspecialTecla = 0
        Me.AlfG_01.EspecialValor = Nothing
        Me.AlfG_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfG_01.FocusSelect = True
        Me.AlfG_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfG_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.AlfG_01.Font3D_Color = System.Drawing.Color.White
        Me.AlfG_01.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.AlfG_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.AlfG_01.HabilitaCursorAbajo = False
        Me.AlfG_01.HabilitaCursorArriba = False
        Me.AlfG_01.HabilitaEnter = False
        Me.AlfG_01.HabilitaTab = False
        Me.AlfG_01.HeightAutoajuste = False
        Me.AlfG_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.AlfG_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.AlfG_01.InactiveBorderColor = System.Drawing.Color.Black
        Me.AlfG_01.Insert = False
        Me.AlfG_01.Location = New System.Drawing.Point(92, 152)
        Me.AlfG_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.AlfG_01.MaxLength = 10
        Me.AlfG_01.MaxLengthAutoAjuste = False
        Me.AlfG_01.MuestraFoco_Boton = True
        Me.AlfG_01.Multilinea_Boton = False
        Me.AlfG_01.Name = "AlfG_01"
        Me.AlfG_01.Obligatorio = False
        Me.AlfG_01.Parent = Nothing
        Me.AlfG_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.AlfG_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.AlfG_01.ReadOnly = False
        Me.AlfG_01.RellenarConCaracteres = False
        Me.AlfG_01.RellenarPorDelante = False
        Me.AlfG_01.SelectionLenght_Texto = 0
        Me.AlfG_01.SelectionStart_Texto = 0
        Me.AlfG_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlfG_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.AlfG_01.SinFiltro = True
        Me.AlfG_01.Size = New System.Drawing.Size(213, 23)
        Me.AlfG_01.TabIndex = 1
        Me.AlfG_01.TablaCaracteres = ""
        Me.AlfG_01.TabStop = False
        Me.AlfG_01.Tag1 = Nothing
        Me.AlfG_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_01.Texto_Boton = "..."
        Me.AlfG_01.Texto_Enabled = False
        Me.AlfG_01.TextoToolTip = ""
        Me.AlfG_01.TextoToolTipBoton = ""
        Me.AlfG_01.UsarToolTip = False
        Me.AlfG_01.UsarToolTipBoton = False
        Me.AlfG_01.UtilizarTablaCaracteres = False
        Me.AlfG_01.VacioValorPorDefecto = Nothing
        '
        'grpTransformacion
        '
        Me.grpTransformacion.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.grpTransformacion.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.grpTransformacion.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.grpTransformacion.ColorBordeClaro = System.Drawing.Color.White
        Me.grpTransformacion.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.grpTransformacion.Controls.Add(Me.GDet)
        Me.grpTransformacion.Controls.Add(Me.Btn_00)
        Me.grpTransformacion.Controls.Add(Me.AlfG_01)
        Me.grpTransformacion.Controls.Add(Me.sv)
        Me.grpTransformacion.Controls.Add(Me.AlfG_00)
        Me.grpTransformacion.Controls.Add(Me.BotoneraG)
        Me.grpTransformacion.Controls.Add(Me.FocoG)
        Me.grpTransformacion.Controls.Add(Me.NumG_00)
        Me.grpTransformacion.Font_Color = System.Drawing.Color.Blue
        Me.grpTransformacion.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grpTransformacion.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.grpTransformacion.Font3D_Color = System.Drawing.Color.White
        Me.grpTransformacion.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpTransformacion.Location = New System.Drawing.Point(683, 48)
        Me.grpTransformacion.Name = "grpTransformacion"
        Me.grpTransformacion.Orden = Nothing
        Me.grpTransformacion.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.grpTransformacion.Size = New System.Drawing.Size(591, 294)
        Me.grpTransformacion.TabIndex = 18055
        Me.grpTransformacion.Tag1 = Nothing
        Me.grpTransformacion.Texto = "Transformación"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GPed)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 37)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(671, 549)
        Me.Panel1.TabIndex = 18056
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(671, 26)
        Me.Label1.TabIndex = 15074
        Me.Label1.Text = "PENDIENTES DE TRANSFORMACIÓN"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'oBotonera
        '
        Me.oBotonera.Ajustar_Fondo = False
        Me.oBotonera.Ajustar_Texto_Imagen = False
        Me.oBotonera.AjustarAlto = True
        Me.oBotonera.AjustarAncho = False
        Me.oBotonera.AjustarAnchoBotones = False
        Me.oBotonera.AjustarPosicionBotonesX = True
        Me.oBotonera.AjustarPosicionBotonesY = True
        Me.oBotonera.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.oBotonera.AnchoSeparador = 1
        Me.oBotonera.AplicaPropiedadesGenerales = False
        Me.oBotonera.AutoCentrado = False
        Me.oBotonera.BCargando = False
        Me.oBotonera.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBotonera.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBotonera.BevelWidth = 0
        Me.oBotonera.BotonDrcha = False
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_01}
        Me.oBotonera.BotonesAlineacion = SicontrolesWindowsNET.eAlineacionHor.Izda
        Me.oBotonera.BotonEscalarPicture = False
        Me.oBotonera.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.oBotonera.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.oBotonera.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.oBotonera.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.oBotonera.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.oBotonera.Color_Borde_Plano = System.Drawing.Color.Gray
        Me.oBotonera.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.oBotonera.Color_Efecto_Pulsado = System.Drawing.Color.LightGreen
        Me.oBotonera.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBotonera.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.oBotonera.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBotonera.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.oBotonera.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.oBotonera.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.oBotonera.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBotonera.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.oBotonera.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.oBotonera.Color_Personalizado_Fin_Panel = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.oBotonera.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.oBotonera.Color_Personalizado_Ini_Panel = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.oBotonera.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.oBotonera.Color_Separador = System.Drawing.Color.Gray
        Me.oBotonera.Color_Separador_Claro = System.Drawing.Color.White
        Me.oBotonera.Color_Solido = System.Drawing.SystemColors.Control
        Me.oBotonera.Color_Solido_Panel = System.Drawing.SystemColors.Control
        Me.oBotonera.ColorFuente = System.Drawing.Color.Black
        Me.oBotonera.Columnas = 100
        Me.oBotonera.Controls.Add(Me.btnOpciones_00)
        Me.oBotonera.Controls.Add(Me.btnOpciones_01)
        Me.oBotonera.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.oBotonera.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.oBotonera.Dibujar_Efecto_Hover = False
        Me.oBotonera.Dibujar_Efecto_Presionado = True
        Me.oBotonera.DibujarBorde = True
        Me.oBotonera.Dock = System.Windows.Forms.DockStyle.Top
        Me.oBotonera.EfectoHoverDefecto = True
        Me.oBotonera.EfectoPresionadoDefecto = True
        Me.oBotonera.EfectoPulsado = False
        Me.oBotonera.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.oBotonera.Font3D_Color = System.Drawing.Color.White
        Me.oBotonera.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oBotonera.FontCaption_Color = System.Drawing.Color.White
        Me.oBotonera.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oBotonera.ForeColor_Pulsado = System.Drawing.Color.White
        Me.oBotonera.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.oBotonera.FormAnchoBarra = 20
        Me.oBotonera.FormBotonCerrar = False
        Me.oBotonera.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.oBotonera.GradosGiro_Texto = 0!
        Me.oBotonera.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBotonera.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.oBotonera.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.oBotonera.Location = New System.Drawing.Point(0, 0)
        Me.oBotonera.MuestraFoco = False
        Me.oBotonera.Multilinea = False
        Me.oBotonera.Name = "oBotonera"
        Me.oBotonera.Padding = New System.Windows.Forms.Padding(1)
        Me.oBotonera.PaddingBotones = False
        Me.oBotonera.PermitirSeparador = True
        Me.oBotonera.Personalizado = "..."
        Me.oBotonera.PrefijoSeparadores = "Sep"
        Me.oBotonera.SelectedIndex = -1
        Me.oBotonera.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.Sentido_GradientMode_Panel = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.SeparacionBotones = 10
        Me.oBotonera.SimilForm = False
        Me.oBotonera.Size = New System.Drawing.Size(1280, 37)
        Me.oBotonera.StreechImagen = False
        Me.oBotonera.TabIndex = 18057
        Me.oBotonera.TabStop = True
        Me.oBotonera.TamanoBotones = New System.Drawing.Size(150, 33)
        Me.oBotonera.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.oBotonera.TamanoSeparador = 20
        Me.oBotonera.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBotonera.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBotonera.Texto = ""
        Me.oBotonera.Texto_SimilForm = ""
        Me.oBotonera.TextoArribaAbajo = False
        Me.oBotonera.Timer_Activo = False
        Me.oBotonera.Timer_Tiempo = 500
        Me.oBotonera.XPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.oBotonera.XPEstilo_Panel = SicontrolesWindowsNET.XPStyle.Silver
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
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
        Me.btnOpciones_00.Dibujar_Efecto_Hover = False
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
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(242, 37)
        Me.btnOpciones_00.TabIndex = 18059
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.btnOpciones_00.Text = "Nuevo registro para transformación"
        Me.btnOpciones_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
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
        Me.btnOpciones_01.Dibujar_Efecto_Hover = False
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
        Me.btnOpciones_01.Location = New System.Drawing.Point(1195, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 37)
        Me.btnOpciones_01.TabIndex = 18060
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'frmGestionTransformados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1280, 586)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.grpTransformacion)
        Me.Controls.Add(Me.oBotonera)
        Me.FocoInicial = 0
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmGestionTransformados"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Gestión de transformados"
        CType(Me.GPed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BotoneraG.ResumeLayout(False)
        CType(Me.GDet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpTransformacion.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.oBotonera.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Private WithEvents imageList1 As System.Windows.Forms.ImageList
    Friend WithEvents GPed As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents AlfG_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents FocoG As ListBox
    Friend WithEvents NumG_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents BotoneraG As SicontrolesWindowsNET.Panel.SicoPanel
    Private WithEvents BtnG_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents sv As VScrollBar
    Friend WithEvents GDet As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents AlfG_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents grpTransformacion As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnG_07 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
