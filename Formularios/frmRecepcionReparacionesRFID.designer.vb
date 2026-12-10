<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRecepcionReparacionesRFID
    Inherits SicontrolesWindowsNET.Forms.SICOForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRecepcionReparacionesRFID))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnBotonera = New System.Windows.Forms.Panel()
        Me.Btn_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_07 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.TabDatosCliente = New System.Windows.Forms.TabControl()
        Me.Tab1 = New System.Windows.Forms.TabPage()
        Me.FocoCli = New System.Windows.Forms.ListBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_10 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Alf_09 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_08 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_07 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Alf_06 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_05 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_04 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_03 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnModificarDatos = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.TabMotivo = New System.Windows.Forms.TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.FocoMot = New System.Windows.Forms.ListBox()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.TabDatosTransporte = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Alf_11 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Btn_08 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_09 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnl = New SicontrolesWindowsNET.Texto.SicoPanelSicoText(Me.components)
        Me.pnDesTransporte = New System.Windows.Forms.Label()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnBotonera.SuspendLayout()
        Me.TabDatosCliente.SuspendLayout()
        Me.Tab1.SuspendLayout()
        Me.pnModificarDatos.SuspendLayout()
        Me.TabMotivo.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabDatosTransporte.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Alf_00.SuspendLayout()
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
        'Grid
        '
        Me.Grid.AutoResize = True
        Me.Grid.AutoSearchDelay = 2.0R
        Me.Grid.BackColorBkg = System.Drawing.SystemColors.Control
        Me.Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid.Cols = 4
        Me.Grid.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.Grid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Grid.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid.Location = New System.Drawing.Point(0, 38)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Rows = 1
        Me.Grid.Size = New System.Drawing.Size(1172, 534)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 6
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "CheckNo16x16.png")
        Me.imageList1.Images.SetKeyName(1, "CheckOk16x16.png")
        '
        'pnBotonera
        '
        Me.pnBotonera.Controls.Add(Me.Btn_05)
        Me.pnBotonera.Controls.Add(Me.Btn_06)
        Me.pnBotonera.Controls.Add(Me.Btn_04)
        Me.pnBotonera.Controls.Add(Me.Btn_07)
        Me.pnBotonera.Controls.Add(Me.Btn_02)
        Me.pnBotonera.Controls.Add(Me.Btn_03)
        Me.pnBotonera.Controls.Add(Me.Btn_00)
        Me.pnBotonera.Controls.Add(Me.Btn_01)
        Me.pnBotonera.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnBotonera.Location = New System.Drawing.Point(0, 0)
        Me.pnBotonera.Name = "pnBotonera"
        Me.pnBotonera.Size = New System.Drawing.Size(1172, 38)
        Me.pnBotonera.TabIndex = 18028
        '
        'Btn_05
        '
        Me.Btn_05.Ajustar_Texto_Imagen = False
        Me.Btn_05.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_05.BCargando = False
        Me.Btn_05.BevelWidth = 1
        Me.Btn_05.BotonEscalarPicture = False
        Me.Btn_05.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_05.CambioSentidoDegradado = 0
        Me.Btn_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_05.Check_Checked = False
        Me.Btn_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_05.Check_Usar = False
        Me.Btn_05.CheckState = False
        Me.Btn_05.CheckState_Color = False
        Me.Btn_05.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_05.CheckState_Usar = False
        Me.Btn_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_05.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_05.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_05.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_05.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_05.ColorFuente = System.Drawing.Color.Black
        Me.Btn_05.Control_Foco = Nothing
        Me.Btn_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Dibujar_Efecto_Hover = True
        Me.Btn_05.Dibujar_Efecto_Presionado = True
        Me.Btn_05.DibujarBorde = True
        Me.Btn_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_05.EfectoHoverDefecto = True
        Me.Btn_05.EfectoPresionadoDefecto = True
        Me.Btn_05.EspecialTecla = 0
        Me.Btn_05.EspecialValor = Nothing
        Me.Btn_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_05.Font3D_Color = System.Drawing.Color.White
        Me.Btn_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.HabilitaCursorAbajo = True
        Me.Btn_05.HabilitaCursorArriba = True
        Me.Btn_05.HabilitaEnter = True
        Me.Btn_05.HabilitaTab = True
        Me.Btn_05.Image = CType(resources.GetObject("Btn_05.Image"), System.Drawing.Image)
        Me.Btn_05.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_05.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.Btn_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_05.Location = New System.Drawing.Point(730, 0)
        Me.Btn_05.MuestraFoco = True
        Me.Btn_05.Multilinea = False
        Me.Btn_05.Name = "Btn_05"
        Me.Btn_05.Orden = Nothing
        Me.Btn_05.OutlookBar_AlineacionDerecha = False
        Me.Btn_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_05.Size = New System.Drawing.Size(210, 38)
        Me.Btn_05.TabIndex = 62
        Me.Btn_05.Tag1 = Nothing
        Me.Btn_05.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_05.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_05.Text = "Modificar datos TRANSPORTE"
        Me.Btn_05.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_05.Texto2 = ""
        Me.Btn_05.TextoArribaAbajo = False
        Me.Btn_05.UseVisualStyleBackColor = False
        '
        'Btn_06
        '
        Me.Btn_06.Ajustar_Texto_Imagen = False
        Me.Btn_06.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_06.BCargando = False
        Me.Btn_06.BevelWidth = 1
        Me.Btn_06.BotonEscalarPicture = False
        Me.Btn_06.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_06.CambioSentidoDegradado = 0
        Me.Btn_06.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_06.Check_Checked = False
        Me.Btn_06.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_06.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_06.Check_Usar = False
        Me.Btn_06.CheckState = False
        Me.Btn_06.CheckState_Color = False
        Me.Btn_06.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_06.CheckState_Usar = False
        Me.Btn_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_06.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_06.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_06.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_06.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_06.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_06.ColorFuente = System.Drawing.Color.Black
        Me.Btn_06.Control_Foco = Nothing
        Me.Btn_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_06.Dibujar_Efecto_Hover = True
        Me.Btn_06.Dibujar_Efecto_Presionado = True
        Me.Btn_06.DibujarBorde = True
        Me.Btn_06.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_06.EfectoHoverDefecto = True
        Me.Btn_06.EfectoPresionadoDefecto = True
        Me.Btn_06.EspecialTecla = 0
        Me.Btn_06.EspecialValor = Nothing
        Me.Btn_06.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_06.Font3D_Color = System.Drawing.Color.White
        Me.Btn_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_06.HabilitaCursorAbajo = True
        Me.Btn_06.HabilitaCursorArriba = True
        Me.Btn_06.HabilitaEnter = True
        Me.Btn_06.HabilitaTab = True
        Me.Btn_06.Image = CType(resources.GetObject("Btn_06.Image"), System.Drawing.Image)
        Me.Btn_06.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_06.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.Btn_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_06.Location = New System.Drawing.Point(584, 0)
        Me.Btn_06.MuestraFoco = True
        Me.Btn_06.Multilinea = False
        Me.Btn_06.Name = "Btn_06"
        Me.Btn_06.Orden = Nothing
        Me.Btn_06.OutlookBar_AlineacionDerecha = False
        Me.Btn_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_06.Size = New System.Drawing.Size(146, 38)
        Me.Btn_06.TabIndex = 63
        Me.Btn_06.Tag1 = Nothing
        Me.Btn_06.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_06.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_06.Text = "Modificar MOTIVO"
        Me.Btn_06.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_06.Texto2 = ""
        Me.Btn_06.TextoArribaAbajo = False
        Me.Btn_06.UseVisualStyleBackColor = False
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_04.BCargando = False
        Me.Btn_04.BevelWidth = 1
        Me.Btn_04.BotonEscalarPicture = False
        Me.Btn_04.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_04.CambioSentidoDegradado = 0
        Me.Btn_04.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_04.Check_Checked = False
        Me.Btn_04.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_04.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_04.Check_Usar = False
        Me.Btn_04.CheckState = False
        Me.Btn_04.CheckState_Color = False
        Me.Btn_04.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_04.CheckState_Usar = False
        Me.Btn_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_04.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_04.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_04.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_04.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_04.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_04.ColorFuente = System.Drawing.Color.Black
        Me.Btn_04.Control_Foco = Nothing
        Me.Btn_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_04.Dibujar_Efecto_Hover = True
        Me.Btn_04.Dibujar_Efecto_Presionado = True
        Me.Btn_04.DibujarBorde = True
        Me.Btn_04.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_04.EfectoHoverDefecto = True
        Me.Btn_04.EfectoPresionadoDefecto = True
        Me.Btn_04.EspecialTecla = 0
        Me.Btn_04.EspecialValor = Nothing
        Me.Btn_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_04.Font3D_Color = System.Drawing.Color.White
        Me.Btn_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.HabilitaCursorAbajo = True
        Me.Btn_04.HabilitaCursorArriba = True
        Me.Btn_04.HabilitaEnter = True
        Me.Btn_04.HabilitaTab = True
        Me.Btn_04.Image = CType(resources.GetObject("Btn_04.Image"), System.Drawing.Image)
        Me.Btn_04.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_04.Location = New System.Drawing.Point(438, 0)
        Me.Btn_04.MuestraFoco = True
        Me.Btn_04.Multilinea = False
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(146, 38)
        Me.Btn_04.TabIndex = 61
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_04.Text = "Modificar CLIENTE"
        Me.Btn_04.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
        '
        'Btn_07
        '
        Me.Btn_07.Ajustar_Texto_Imagen = False
        Me.Btn_07.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_07.BCargando = False
        Me.Btn_07.BevelWidth = 1
        Me.Btn_07.BotonEscalarPicture = False
        Me.Btn_07.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_07.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_07.CambioSentidoDegradado = 0
        Me.Btn_07.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_07.Check_Checked = False
        Me.Btn_07.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_07.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_07.Check_Usar = False
        Me.Btn_07.CheckState = False
        Me.Btn_07.CheckState_Color = False
        Me.Btn_07.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_07.CheckState_Usar = False
        Me.Btn_07.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_07.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_07.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_07.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_07.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_07.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_07.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_07.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_07.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_07.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_07.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_07.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_07.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_07.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_07.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_07.ColorFuente = System.Drawing.Color.Black
        Me.Btn_07.Control_Foco = Nothing
        Me.Btn_07.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_07.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_07.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_07.Dibujar_Efecto_Hover = True
        Me.Btn_07.Dibujar_Efecto_Presionado = True
        Me.Btn_07.DibujarBorde = True
        Me.Btn_07.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_07.EfectoHoverDefecto = True
        Me.Btn_07.EfectoPresionadoDefecto = True
        Me.Btn_07.EspecialTecla = 0
        Me.Btn_07.EspecialValor = Nothing
        Me.Btn_07.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_07.Font3D_Color = System.Drawing.Color.White
        Me.Btn_07.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_07.HabilitaCursorAbajo = True
        Me.Btn_07.HabilitaCursorArriba = True
        Me.Btn_07.HabilitaEnter = True
        Me.Btn_07.HabilitaTab = True
        Me.Btn_07.Image = CType(resources.GetObject("Btn_07.Image"), System.Drawing.Image)
        Me.Btn_07.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_07.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.Btn_07.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_07.Location = New System.Drawing.Point(265, 0)
        Me.Btn_07.MuestraFoco = True
        Me.Btn_07.Multilinea = False
        Me.Btn_07.Name = "Btn_07"
        Me.Btn_07.Orden = Nothing
        Me.Btn_07.OutlookBar_AlineacionDerecha = False
        Me.Btn_07.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_07.Size = New System.Drawing.Size(173, 38)
        Me.Btn_07.TabIndex = 64
        Me.Btn_07.Tag1 = Nothing
        Me.Btn_07.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_07.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_07.Text = "Eliminar seleccionados"
        Me.Btn_07.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_07.Texto2 = ""
        Me.Btn_07.TextoArribaAbajo = False
        Me.Btn_07.UseVisualStyleBackColor = False
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_02.BCargando = False
        Me.Btn_02.BevelWidth = 1
        Me.Btn_02.BotonEscalarPicture = False
        Me.Btn_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_02.CambioSentidoDegradado = 0
        Me.Btn_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.Check_Checked = False
        Me.Btn_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_02.Check_Usar = False
        Me.Btn_02.CheckState = False
        Me.Btn_02.CheckState_Color = False
        Me.Btn_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_02.CheckState_Usar = False
        Me.Btn_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_02.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_02.ColorFuente = System.Drawing.Color.Black
        Me.Btn_02.Control_Foco = Nothing
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = True
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_02.EfectoHoverDefecto = False
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_02.Location = New System.Drawing.Point(924, 0)
        Me.Btn_02.MuestraFoco = True
        Me.Btn_02.Multilinea = False
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(157, 38)
        Me.Btn_02.TabIndex = 60
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_02.Text = "Grabar reparaciones"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'Btn_03
        '
        Me.Btn_03.Ajustar_Texto_Imagen = False
        Me.Btn_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Btn_03.BCargando = False
        Me.Btn_03.BevelWidth = 1
        Me.Btn_03.BotonEscalarPicture = False
        Me.Btn_03.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_03.CambioSentidoDegradado = 0
        Me.Btn_03.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_03.Check_Checked = False
        Me.Btn_03.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_03.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_03.Check_Usar = False
        Me.Btn_03.CheckState = False
        Me.Btn_03.CheckState_Color = False
        Me.Btn_03.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_03.CheckState_Usar = False
        Me.Btn_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_03.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_03.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_03.ColorFuente = System.Drawing.Color.Black
        Me.Btn_03.Control_Foco = Nothing
        Me.Btn_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Dibujar_Efecto_Hover = True
        Me.Btn_03.Dibujar_Efecto_Presionado = True
        Me.Btn_03.DibujarBorde = True
        Me.Btn_03.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_03.EfectoHoverDefecto = False
        Me.Btn_03.EfectoPresionadoDefecto = True
        Me.Btn_03.EspecialTecla = 0
        Me.Btn_03.EspecialValor = Nothing
        Me.Btn_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_03.Font3D_Color = System.Drawing.Color.White
        Me.Btn_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.HabilitaCursorAbajo = True
        Me.Btn_03.HabilitaCursorArriba = True
        Me.Btn_03.HabilitaEnter = True
        Me.Btn_03.HabilitaTab = True
        Me.Btn_03.Image = CType(resources.GetObject("Btn_03.Image"), System.Drawing.Image)
        Me.Btn_03.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_03.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_03.Location = New System.Drawing.Point(1081, 0)
        Me.Btn_03.MuestraFoco = True
        Me.Btn_03.Multilinea = False
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(91, 38)
        Me.Btn_03.TabIndex = 59
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_03.Text = "Fin"
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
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
        Me.Btn_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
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
        Me.Btn_00.ColorFuente = System.Drawing.Color.Black
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_00.EfectoHoverDefecto = True
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_00.Location = New System.Drawing.Point(144, 0)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(121, 38)
        Me.Btn_00.TabIndex = 57
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_00.Text = "Marcar todos"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_01.BCargando = False
        Me.Btn_01.BevelWidth = 1
        Me.Btn_01.BotonEscalarPicture = False
        Me.Btn_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_01.CambioSentidoDegradado = 0
        Me.Btn_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_01.Check_Checked = False
        Me.Btn_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_01.Check_Usar = False
        Me.Btn_01.CheckState = False
        Me.Btn_01.CheckState_Color = False
        Me.Btn_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_01.CheckState_Usar = False
        Me.Btn_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_01.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_01.ColorFuente = System.Drawing.Color.Black
        Me.Btn_01.Control_Foco = Nothing
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = True
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_01.EfectoHoverDefecto = True
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_01.Location = New System.Drawing.Point(0, 0)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = False
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(144, 38)
        Me.Btn_01.TabIndex = 58
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_01.Text = "Desmarcar todos"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'TabDatosCliente
        '
        Me.TabDatosCliente.Controls.Add(Me.Tab1)
        Me.TabDatosCliente.Dock = System.Windows.Forms.DockStyle.Top
        Me.TabDatosCliente.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabDatosCliente.Location = New System.Drawing.Point(1, 40)
        Me.TabDatosCliente.Multiline = True
        Me.TabDatosCliente.Name = "TabDatosCliente"
        Me.TabDatosCliente.SelectedIndex = 0
        Me.TabDatosCliente.Size = New System.Drawing.Size(814, 168)
        Me.TabDatosCliente.TabIndex = 18029
        '
        'Tab1
        '
        Me.Tab1.BackColor = System.Drawing.SystemColors.Control
        Me.Tab1.Controls.Add(Me.FocoCli)
        Me.Tab1.Controls.Add(Me.Label11)
        Me.Tab1.Controls.Add(Me.Alf_02)
        Me.Tab1.Controls.Add(Me.Alf_10)
        Me.Tab1.Controls.Add(Me.Label8)
        Me.Tab1.Controls.Add(Me.Alf_09)
        Me.Tab1.Controls.Add(Me.Alf_08)
        Me.Tab1.Controls.Add(Me.Alf_07)
        Me.Tab1.Controls.Add(Me.Label28)
        Me.Tab1.Controls.Add(Me.Label27)
        Me.Tab1.Controls.Add(Me.Label26)
        Me.Tab1.Controls.Add(Me.Label25)
        Me.Tab1.Controls.Add(Me.Label16)
        Me.Tab1.Controls.Add(Me.Label12)
        Me.Tab1.Controls.Add(Me.Label3)
        Me.Tab1.Controls.Add(Me.Alf_06)
        Me.Tab1.Controls.Add(Me.Alf_05)
        Me.Tab1.Controls.Add(Me.Alf_04)
        Me.Tab1.Controls.Add(Me.Alf_03)
        Me.Tab1.Location = New System.Drawing.Point(4, 22)
        Me.Tab1.Name = "Tab1"
        Me.Tab1.Padding = New System.Windows.Forms.Padding(3)
        Me.Tab1.Size = New System.Drawing.Size(806, 142)
        Me.Tab1.TabIndex = 0
        Me.Tab1.Text = "Datos de cliente"
        '
        'FocoCli
        '
        Me.FocoCli.BackColor = System.Drawing.SystemColors.Control
        Me.FocoCli.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoCli.FormattingEnabled = True
        Me.FocoCli.Location = New System.Drawing.Point(163, 13)
        Me.FocoCli.Name = "FocoCli"
        Me.FocoCli.Size = New System.Drawing.Size(58, 17)
        Me.FocoCli.TabIndex = 101
        '
        'Label11
        '
        Me.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(3, 9)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(83, 21)
        Me.Label11.TabIndex = 18031
        Me.Label11.Text = "Código"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_02
        '
        Me.Alf_02.A_Mayusculas = False
        Me.Alf_02.A_Minusculas = False
        Me.Alf_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_02.AdmitirBlancos = False
        Me.Alf_02.AdmitirLetras = False
        Me.Alf_02.AdmitirNumeros = True
        Me.Alf_02.Ajusta_Alto_Boton = True
        Me.Alf_02.Ajustar_Texto_Imagen = False
        Me.Alf_02.AjustarAnchoCajaSinBoton = True
        Me.Alf_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_02.BackColorTexto = System.Drawing.Color.White
        Me.Alf_02.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_02.BevelWidth_Boton = 2
        Me.Alf_02.BotonBusqueda = True
        Me.Alf_02.BotonEscalarPicture = False
        Me.Alf_02.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_02.BotonHeight = 18
        Me.Alf_02.BotonPicture = CType(resources.GetObject("Alf_02.BotonPicture"), System.Drawing.Image)
        Me.Alf_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_02.BotonSeparacion = 1
        Me.Alf_02.BotonSiempreVisible = True
        Me.Alf_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_02.BotonWidth = 22
        Me.Alf_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_02.CambioSentidoDegradado = 0
        Me.Alf_02.CaracterRellenar = ""
        Me.Alf_02.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
        Me.Alf_02.CaretaAlto = 13
        Me.Alf_02.CaretaAncho = 5
        Me.Alf_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_02.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_02.Control_Foco_Boton = Nothing
        Me.Alf_02.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_02.Control_Foco_Texto = Nothing
        Me.Alf_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
        Me.Alf_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Dibujar_Efecto_Hover_Boton = False
        Me.Alf_02.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_02.EfectoHoverDefecto = True
        Me.Alf_02.EfectoPresionadoDefecto = True
        Me.Alf_02.EOLTab = False
        Me.Alf_02.EspecialTecla = 0
        Me.Alf_02.EspecialValor = ""
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = True
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_02.HabilitaCursorAbajo = False
        Me.Alf_02.HabilitaCursorArriba = True
        Me.Alf_02.HabilitaEnter = True
        Me.Alf_02.HabilitaTab = True
        Me.Alf_02.HeightAutoajuste = False
        Me.Alf_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(85, 9)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 5
        Me.Alf_02.MaxLengthAutoAjuste = True
        Me.Alf_02.MuestraFoco_Boton = False
        Me.Alf_02.Multilinea_Boton = False
        Me.Alf_02.Name = "Alf_02"
        Me.Alf_02.Obligatorio = True
        Me.Alf_02.Parent = Nothing
        Me.Alf_02.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_02.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_02.ReadOnly = False
        Me.Alf_02.RellenarConCaracteres = False
        Me.Alf_02.RellenarPorDelante = False
        Me.Alf_02.SelectionLenght_Texto = 0
        Me.Alf_02.SelectionStart_Texto = 0
        Me.Alf_02.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_02.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_02.SinFiltro = False
        Me.Alf_02.Size = New System.Drawing.Size(72, 21)
        Me.Alf_02.TabIndex = 100
        Me.Alf_02.TablaCaracteres = ""
        Me.Alf_02.Tag1 = "Cliente"
        Me.Alf_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.Texto_Boton = ""
        Me.Alf_02.Texto_Enabled = True
        Me.Alf_02.TextoToolTip = ""
        Me.Alf_02.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_02.UsarToolTip = True
        Me.Alf_02.UsarToolTipBoton = False
        Me.Alf_02.UtilizarTablaCaracteres = False
        Me.Alf_02.VacioValorPorDefecto = Nothing
        '
        'Alf_10
        '
        Me.Alf_10.A_Mayusculas = False
        Me.Alf_10.A_Minusculas = False
        Me.Alf_10.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_10.AdmitirBlancos = False
        Me.Alf_10.AdmitirLetras = True
        Me.Alf_10.AdmitirNumeros = True
        Me.Alf_10.Ajusta_Alto_Boton = True
        Me.Alf_10.Ajustar_Texto_Imagen = False
        Me.Alf_10.AjustarAnchoCajaSinBoton = True
        Me.Alf_10.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_10.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_10.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_10.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_10.BackColorTexto = System.Drawing.Color.White
        Me.Alf_10.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_10.BevelWidth_Boton = 2
        Me.Alf_10.BotonBusqueda = False
        Me.Alf_10.BotonEscalarPicture = False
        Me.Alf_10.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_10.BotonHeight = 18
        Me.Alf_10.BotonPicture = Nothing
        Me.Alf_10.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_10.BotonSeparacion = 2
        Me.Alf_10.BotonSiempreVisible = False
        Me.Alf_10.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_10.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_10.CambioSentidoDegradado = 0
        Me.Alf_10.CaracterRellenar = ""
        Me.Alf_10.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_10.CaretaAlto = 13
        Me.Alf_10.CaretaAncho = 5
        Me.Alf_10.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_10.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_10.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_10.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_10.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_10.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_10.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_10.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_10.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_10.Control_Foco_Boton = Nothing
        Me.Alf_10.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_10.Control_Foco_Texto = Nothing
        Me.Alf_10.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_10.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_10.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_10.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_10.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_10.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_10.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_10.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_10.EfectoHoverDefecto = True
        Me.Alf_10.EfectoPresionadoDefecto = True
        Me.Alf_10.EOLTab = False
        Me.Alf_10.EspecialTecla = 0
        Me.Alf_10.EspecialValor = ""
        Me.Alf_10.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_10.FocusSelect = False
        Me.Alf_10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_10.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_10.Font3D_Color = System.Drawing.Color.White
        Me.Alf_10.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_10.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_10.HabilitaCursorAbajo = False
        Me.Alf_10.HabilitaCursorArriba = True
        Me.Alf_10.HabilitaEnter = True
        Me.Alf_10.HabilitaTab = False
        Me.Alf_10.HeightAutoajuste = False
        Me.Alf_10.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_10.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_10.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_10.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_10.Insert = False
        Me.Alf_10.Location = New System.Drawing.Point(247, 111)
        Me.Alf_10.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_10.MaxLength = 40
        Me.Alf_10.MaxLengthAutoAjuste = False
        Me.Alf_10.MuestraFoco_Boton = True
        Me.Alf_10.Multilinea_Boton = False
        Me.Alf_10.Name = "Alf_10"
        Me.Alf_10.Obligatorio = False
        Me.Alf_10.Parent = Nothing
        Me.Alf_10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_10.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_10.ReadOnly = False
        Me.Alf_10.RellenarConCaracteres = False
        Me.Alf_10.RellenarPorDelante = False
        Me.Alf_10.SelectionLenght_Texto = 0
        Me.Alf_10.SelectionStart_Texto = 0
        Me.Alf_10.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_10.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_10.SinFiltro = True
        Me.Alf_10.Size = New System.Drawing.Size(233, 21)
        Me.Alf_10.TabIndex = 109
        Me.Alf_10.TablaCaracteres = ""
        Me.Alf_10.Tag1 = Nothing
        Me.Alf_10.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_10.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_10.Texto_Boton = "..."
        Me.Alf_10.Texto_Enabled = False
        Me.Alf_10.TextoToolTip = ""
        Me.Alf_10.TextoToolTipBoton = ""
        Me.Alf_10.UsarToolTip = False
        Me.Alf_10.UsarToolTipBoton = False
        Me.Alf_10.UtilizarTablaCaracteres = True
        Me.Alf_10.VacioValorPorDefecto = Nothing
        '
        'Label8
        '
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(186, 111)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(62, 21)
        Me.Label8.TabIndex = 15233
        Me.Label8.Text = "Teléfono"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_09
        '
        Me.Alf_09.A_Mayusculas = False
        Me.Alf_09.A_Minusculas = False
        Me.Alf_09.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_09.AdmitirBlancos = False
        Me.Alf_09.AdmitirLetras = True
        Me.Alf_09.AdmitirNumeros = True
        Me.Alf_09.Ajusta_Alto_Boton = True
        Me.Alf_09.Ajustar_Texto_Imagen = False
        Me.Alf_09.AjustarAnchoCajaSinBoton = True
        Me.Alf_09.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_09.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_09.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_09.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_09.BackColorTexto = System.Drawing.Color.White
        Me.Alf_09.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_09.BevelWidth_Boton = 2
        Me.Alf_09.BotonBusqueda = False
        Me.Alf_09.BotonEscalarPicture = False
        Me.Alf_09.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_09.BotonHeight = 18
        Me.Alf_09.BotonPicture = Nothing
        Me.Alf_09.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_09.BotonSeparacion = 2
        Me.Alf_09.BotonSiempreVisible = False
        Me.Alf_09.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_09.CambioSentidoDegradado = 0
        Me.Alf_09.CaracterRellenar = ""
        Me.Alf_09.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_09.CaretaAlto = 13
        Me.Alf_09.CaretaAncho = 5
        Me.Alf_09.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_09.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_09.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_09.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_09.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_09.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_09.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_09.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_09.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_09.Control_Foco_Boton = Nothing
        Me.Alf_09.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_09.Control_Foco_Texto = Nothing
        Me.Alf_09.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_09.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_09.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_09.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_09.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_09.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_09.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_09.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_09.EfectoHoverDefecto = True
        Me.Alf_09.EfectoPresionadoDefecto = True
        Me.Alf_09.EOLTab = False
        Me.Alf_09.EspecialTecla = 0
        Me.Alf_09.EspecialValor = ""
        Me.Alf_09.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_09.FocusSelect = False
        Me.Alf_09.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_09.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_09.Font3D_Color = System.Drawing.Color.White
        Me.Alf_09.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_09.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_09.HabilitaCursorAbajo = False
        Me.Alf_09.HabilitaCursorArriba = True
        Me.Alf_09.HabilitaEnter = True
        Me.Alf_09.HabilitaTab = False
        Me.Alf_09.HeightAutoajuste = False
        Me.Alf_09.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_09.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_09.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_09.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_09.Insert = False
        Me.Alf_09.Location = New System.Drawing.Point(85, 111)
        Me.Alf_09.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_09.MaxLength = 15
        Me.Alf_09.MaxLengthAutoAjuste = False
        Me.Alf_09.MuestraFoco_Boton = True
        Me.Alf_09.Multilinea_Boton = False
        Me.Alf_09.Name = "Alf_09"
        Me.Alf_09.Obligatorio = False
        Me.Alf_09.Parent = Nothing
        Me.Alf_09.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_09.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_09.ReadOnly = False
        Me.Alf_09.RellenarConCaracteres = False
        Me.Alf_09.RellenarPorDelante = False
        Me.Alf_09.SelectionLenght_Texto = 0
        Me.Alf_09.SelectionStart_Texto = 0
        Me.Alf_09.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_09.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_09.SinFiltro = True
        Me.Alf_09.Size = New System.Drawing.Size(102, 21)
        Me.Alf_09.TabIndex = 108
        Me.Alf_09.TablaCaracteres = ""
        Me.Alf_09.Tag1 = Nothing
        Me.Alf_09.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_09.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_09.Texto_Boton = "..."
        Me.Alf_09.Texto_Enabled = False
        Me.Alf_09.TextoToolTip = ""
        Me.Alf_09.TextoToolTipBoton = ""
        Me.Alf_09.UsarToolTip = False
        Me.Alf_09.UsarToolTipBoton = False
        Me.Alf_09.UtilizarTablaCaracteres = True
        Me.Alf_09.VacioValorPorDefecto = Nothing
        '
        'Alf_08
        '
        Me.Alf_08.A_Mayusculas = False
        Me.Alf_08.A_Minusculas = False
        Me.Alf_08.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_08.AdmitirBlancos = False
        Me.Alf_08.AdmitirLetras = True
        Me.Alf_08.AdmitirNumeros = True
        Me.Alf_08.Ajusta_Alto_Boton = True
        Me.Alf_08.Ajustar_Texto_Imagen = False
        Me.Alf_08.AjustarAnchoCajaSinBoton = True
        Me.Alf_08.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_08.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_08.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_08.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_08.BackColorTexto = System.Drawing.Color.White
        Me.Alf_08.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_08.BevelWidth_Boton = 2
        Me.Alf_08.BotonBusqueda = False
        Me.Alf_08.BotonEscalarPicture = False
        Me.Alf_08.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_08.BotonHeight = 18
        Me.Alf_08.BotonPicture = Nothing
        Me.Alf_08.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_08.BotonSeparacion = 2
        Me.Alf_08.BotonSiempreVisible = False
        Me.Alf_08.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_08.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_08.CambioSentidoDegradado = 0
        Me.Alf_08.CaracterRellenar = ""
        Me.Alf_08.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_08.CaretaAlto = 13
        Me.Alf_08.CaretaAncho = 5
        Me.Alf_08.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_08.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_08.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_08.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_08.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_08.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_08.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_08.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_08.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_08.Control_Foco_Boton = Nothing
        Me.Alf_08.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_08.Control_Foco_Texto = Nothing
        Me.Alf_08.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_08.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_08.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_08.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_08.EfectoHoverDefecto = True
        Me.Alf_08.EfectoPresionadoDefecto = True
        Me.Alf_08.EOLTab = False
        Me.Alf_08.EspecialTecla = 0
        Me.Alf_08.EspecialValor = ""
        Me.Alf_08.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_08.FocusSelect = False
        Me.Alf_08.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_08.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_08.Font3D_Color = System.Drawing.Color.White
        Me.Alf_08.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_08.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_08.HabilitaCursorAbajo = False
        Me.Alf_08.HabilitaCursorArriba = True
        Me.Alf_08.HabilitaEnter = True
        Me.Alf_08.HabilitaTab = False
        Me.Alf_08.HeightAutoajuste = False
        Me.Alf_08.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_08.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_08.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_08.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_08.Insert = False
        Me.Alf_08.Location = New System.Drawing.Point(341, 91)
        Me.Alf_08.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_08.MaxLength = 40
        Me.Alf_08.MaxLengthAutoAjuste = False
        Me.Alf_08.MuestraFoco_Boton = True
        Me.Alf_08.Multilinea_Boton = False
        Me.Alf_08.Name = "Alf_08"
        Me.Alf_08.Obligatorio = False
        Me.Alf_08.Parent = Nothing
        Me.Alf_08.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_08.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_08.ReadOnly = False
        Me.Alf_08.RellenarConCaracteres = False
        Me.Alf_08.RellenarPorDelante = False
        Me.Alf_08.SelectionLenght_Texto = 0
        Me.Alf_08.SelectionStart_Texto = 0
        Me.Alf_08.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_08.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_08.SinFiltro = True
        Me.Alf_08.Size = New System.Drawing.Size(139, 21)
        Me.Alf_08.TabIndex = 107
        Me.Alf_08.TablaCaracteres = ""
        Me.Alf_08.Tag1 = Nothing
        Me.Alf_08.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_08.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_08.Texto_Boton = "..."
        Me.Alf_08.Texto_Enabled = False
        Me.Alf_08.TextoToolTip = ""
        Me.Alf_08.TextoToolTipBoton = ""
        Me.Alf_08.UsarToolTip = False
        Me.Alf_08.UsarToolTipBoton = False
        Me.Alf_08.UtilizarTablaCaracteres = True
        Me.Alf_08.VacioValorPorDefecto = Nothing
        '
        'Alf_07
        '
        Me.Alf_07.A_Mayusculas = False
        Me.Alf_07.A_Minusculas = False
        Me.Alf_07.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_07.AdmitirBlancos = False
        Me.Alf_07.AdmitirLetras = True
        Me.Alf_07.AdmitirNumeros = True
        Me.Alf_07.Ajusta_Alto_Boton = True
        Me.Alf_07.Ajustar_Texto_Imagen = False
        Me.Alf_07.AjustarAnchoCajaSinBoton = True
        Me.Alf_07.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_07.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_07.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_07.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_07.BackColorTexto = System.Drawing.Color.White
        Me.Alf_07.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_07.BevelWidth_Boton = 2
        Me.Alf_07.BotonBusqueda = False
        Me.Alf_07.BotonEscalarPicture = False
        Me.Alf_07.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_07.BotonHeight = 18
        Me.Alf_07.BotonPicture = Nothing
        Me.Alf_07.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_07.BotonSeparacion = 2
        Me.Alf_07.BotonSiempreVisible = False
        Me.Alf_07.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_07.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_07.CambioSentidoDegradado = 0
        Me.Alf_07.CaracterRellenar = ""
        Me.Alf_07.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_07.CaretaAlto = 13
        Me.Alf_07.CaretaAncho = 5
        Me.Alf_07.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_07.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_07.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_07.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_07.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_07.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_07.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_07.Control_Foco_Boton = Nothing
        Me.Alf_07.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_07.Control_Foco_Texto = Nothing
        Me.Alf_07.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_07.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_07.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_07.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_07.EfectoHoverDefecto = True
        Me.Alf_07.EfectoPresionadoDefecto = True
        Me.Alf_07.EOLTab = False
        Me.Alf_07.EspecialTecla = 0
        Me.Alf_07.EspecialValor = ""
        Me.Alf_07.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_07.FocusSelect = False
        Me.Alf_07.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_07.Font3D_Color = System.Drawing.Color.White
        Me.Alf_07.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_07.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_07.HabilitaCursorAbajo = False
        Me.Alf_07.HabilitaCursorArriba = True
        Me.Alf_07.HabilitaEnter = True
        Me.Alf_07.HabilitaTab = False
        Me.Alf_07.HeightAutoajuste = False
        Me.Alf_07.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_07.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_07.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_07.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_07.Insert = False
        Me.Alf_07.Location = New System.Drawing.Point(85, 91)
        Me.Alf_07.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_07.MaxLength = 50
        Me.Alf_07.MaxLengthAutoAjuste = False
        Me.Alf_07.MuestraFoco_Boton = True
        Me.Alf_07.Multilinea_Boton = False
        Me.Alf_07.Name = "Alf_07"
        Me.Alf_07.Obligatorio = False
        Me.Alf_07.Parent = Nothing
        Me.Alf_07.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_07.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_07.ReadOnly = False
        Me.Alf_07.RellenarConCaracteres = False
        Me.Alf_07.RellenarPorDelante = False
        Me.Alf_07.SelectionLenght_Texto = 0
        Me.Alf_07.SelectionStart_Texto = 0
        Me.Alf_07.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_07.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_07.SinFiltro = True
        Me.Alf_07.Size = New System.Drawing.Size(198, 21)
        Me.Alf_07.TabIndex = 106
        Me.Alf_07.TablaCaracteres = ""
        Me.Alf_07.Tag1 = Nothing
        Me.Alf_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_07.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_07.Texto_Boton = "..."
        Me.Alf_07.Texto_Enabled = False
        Me.Alf_07.TextoToolTip = ""
        Me.Alf_07.TextoToolTipBoton = ""
        Me.Alf_07.UsarToolTip = False
        Me.Alf_07.UsarToolTipBoton = False
        Me.Alf_07.UtilizarTablaCaracteres = True
        Me.Alf_07.VacioValorPorDefecto = Nothing
        '
        'Label28
        '
        Me.Label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(3, 111)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(83, 21)
        Me.Label28.TabIndex = 15232
        Me.Label28.Text = "C.I.F."
        Me.Label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label27
        '
        Me.Label27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(282, 91)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(62, 21)
        Me.Label27.TabIndex = 15231
        Me.Label27.Text = "Provincia"
        Me.Label27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label26
        '
        Me.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label26.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(3, 91)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(83, 21)
        Me.Label26.TabIndex = 15230
        Me.Label26.Text = "Población"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label25
        '
        Me.Label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(375, 71)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(31, 21)
        Me.Label25.TabIndex = 15229
        Me.Label25.Text = "C.P."
        Me.Label25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label16
        '
        Me.Label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(3, 71)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(83, 21)
        Me.Label16.TabIndex = 15228
        Me.Label16.Text = "Dirección"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label12
        '
        Me.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(3, 51)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(83, 21)
        Me.Label12.TabIndex = 15227
        Me.Label12.Text = "Razón Social"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(3, 31)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 21)
        Me.Label3.TabIndex = 15226
        Me.Label3.Text = "Nombre"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_06
        '
        Me.Alf_06.A_Mayusculas = True
        Me.Alf_06.A_Minusculas = False
        Me.Alf_06.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_06.AdmitirBlancos = False
        Me.Alf_06.AdmitirLetras = True
        Me.Alf_06.AdmitirNumeros = True
        Me.Alf_06.Ajusta_Alto_Boton = True
        Me.Alf_06.Ajustar_Texto_Imagen = False
        Me.Alf_06.AjustarAnchoCajaSinBoton = True
        Me.Alf_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_06.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_06.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_06.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_06.BackColorTexto = System.Drawing.Color.White
        Me.Alf_06.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_06.BevelWidth_Boton = 2
        Me.Alf_06.BotonBusqueda = False
        Me.Alf_06.BotonEscalarPicture = False
        Me.Alf_06.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_06.BotonHeight = 18
        Me.Alf_06.BotonPicture = Nothing
        Me.Alf_06.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_06.BotonSeparacion = 2
        Me.Alf_06.BotonSiempreVisible = False
        Me.Alf_06.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_06.CambioSentidoDegradado = 0
        Me.Alf_06.CaracterRellenar = ""
        Me.Alf_06.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_06.CaretaAlto = 13
        Me.Alf_06.CaretaAncho = 5
        Me.Alf_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_06.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_06.Control_Foco_Boton = Nothing
        Me.Alf_06.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_06.Control_Foco_Texto = Nothing
        Me.Alf_06.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_06.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_06.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_06.EfectoHoverDefecto = True
        Me.Alf_06.EfectoPresionadoDefecto = True
        Me.Alf_06.EOLTab = False
        Me.Alf_06.EspecialTecla = 0
        Me.Alf_06.EspecialValor = ""
        Me.Alf_06.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_06.FocusSelect = False
        Me.Alf_06.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_06.Font3D_Color = System.Drawing.Color.White
        Me.Alf_06.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_06.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_06.HabilitaCursorAbajo = False
        Me.Alf_06.HabilitaCursorArriba = True
        Me.Alf_06.HabilitaEnter = True
        Me.Alf_06.HabilitaTab = False
        Me.Alf_06.HeightAutoajuste = False
        Me.Alf_06.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_06.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_06.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_06.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_06.Insert = False
        Me.Alf_06.Location = New System.Drawing.Point(405, 71)
        Me.Alf_06.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_06.MaxLength = 15
        Me.Alf_06.MaxLengthAutoAjuste = False
        Me.Alf_06.MuestraFoco_Boton = True
        Me.Alf_06.Multilinea_Boton = False
        Me.Alf_06.Name = "Alf_06"
        Me.Alf_06.Obligatorio = False
        Me.Alf_06.Parent = Nothing
        Me.Alf_06.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_06.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_06.ReadOnly = False
        Me.Alf_06.RellenarConCaracteres = False
        Me.Alf_06.RellenarPorDelante = False
        Me.Alf_06.SelectionLenght_Texto = 0
        Me.Alf_06.SelectionStart_Texto = 0
        Me.Alf_06.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_06.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_06.SinFiltro = True
        Me.Alf_06.Size = New System.Drawing.Size(75, 21)
        Me.Alf_06.TabIndex = 105
        Me.Alf_06.TablaCaracteres = ""
        Me.Alf_06.Tag1 = Nothing
        Me.Alf_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_06.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_06.Texto_Boton = "..."
        Me.Alf_06.Texto_Enabled = False
        Me.Alf_06.TextoToolTip = ""
        Me.Alf_06.TextoToolTipBoton = ""
        Me.Alf_06.UsarToolTip = False
        Me.Alf_06.UsarToolTipBoton = False
        Me.Alf_06.UtilizarTablaCaracteres = True
        Me.Alf_06.VacioValorPorDefecto = Nothing
        '
        'Alf_05
        '
        Me.Alf_05.A_Mayusculas = False
        Me.Alf_05.A_Minusculas = False
        Me.Alf_05.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_05.AdmitirBlancos = False
        Me.Alf_05.AdmitirLetras = True
        Me.Alf_05.AdmitirNumeros = True
        Me.Alf_05.Ajusta_Alto_Boton = True
        Me.Alf_05.Ajustar_Texto_Imagen = False
        Me.Alf_05.AjustarAnchoCajaSinBoton = True
        Me.Alf_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_05.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_05.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_05.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_05.BackColorTexto = System.Drawing.Color.White
        Me.Alf_05.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_05.BevelWidth_Boton = 2
        Me.Alf_05.BotonBusqueda = False
        Me.Alf_05.BotonEscalarPicture = False
        Me.Alf_05.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_05.BotonHeight = 18
        Me.Alf_05.BotonPicture = Nothing
        Me.Alf_05.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_05.BotonSeparacion = 2
        Me.Alf_05.BotonSiempreVisible = False
        Me.Alf_05.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_05.CambioSentidoDegradado = 0
        Me.Alf_05.CaracterRellenar = ""
        Me.Alf_05.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_05.CaretaAlto = 13
        Me.Alf_05.CaretaAncho = 5
        Me.Alf_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_05.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_05.Control_Foco_Boton = Nothing
        Me.Alf_05.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_05.Control_Foco_Texto = Nothing
        Me.Alf_05.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_05.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_05.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_05.EfectoHoverDefecto = True
        Me.Alf_05.EfectoPresionadoDefecto = True
        Me.Alf_05.EOLTab = False
        Me.Alf_05.EspecialTecla = 0
        Me.Alf_05.EspecialValor = ""
        Me.Alf_05.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_05.FocusSelect = False
        Me.Alf_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_05.Font3D_Color = System.Drawing.Color.White
        Me.Alf_05.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_05.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_05.HabilitaCursorAbajo = False
        Me.Alf_05.HabilitaCursorArriba = True
        Me.Alf_05.HabilitaEnter = True
        Me.Alf_05.HabilitaTab = False
        Me.Alf_05.HeightAutoajuste = False
        Me.Alf_05.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_05.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_05.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_05.Insert = False
        Me.Alf_05.Location = New System.Drawing.Point(85, 71)
        Me.Alf_05.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_05.MaxLength = 50
        Me.Alf_05.MaxLengthAutoAjuste = False
        Me.Alf_05.MuestraFoco_Boton = True
        Me.Alf_05.Multilinea_Boton = False
        Me.Alf_05.Name = "Alf_05"
        Me.Alf_05.Obligatorio = False
        Me.Alf_05.Parent = Nothing
        Me.Alf_05.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_05.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_05.ReadOnly = False
        Me.Alf_05.RellenarConCaracteres = False
        Me.Alf_05.RellenarPorDelante = False
        Me.Alf_05.SelectionLenght_Texto = 0
        Me.Alf_05.SelectionStart_Texto = 0
        Me.Alf_05.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_05.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_05.SinFiltro = True
        Me.Alf_05.Size = New System.Drawing.Size(291, 21)
        Me.Alf_05.TabIndex = 104
        Me.Alf_05.TablaCaracteres = ""
        Me.Alf_05.Tag1 = Nothing
        Me.Alf_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.Texto_Boton = "..."
        Me.Alf_05.Texto_Enabled = False
        Me.Alf_05.TextoToolTip = ""
        Me.Alf_05.TextoToolTipBoton = ""
        Me.Alf_05.UsarToolTip = False
        Me.Alf_05.UsarToolTipBoton = False
        Me.Alf_05.UtilizarTablaCaracteres = True
        Me.Alf_05.VacioValorPorDefecto = Nothing
        '
        'Alf_04
        '
        Me.Alf_04.A_Mayusculas = False
        Me.Alf_04.A_Minusculas = False
        Me.Alf_04.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_04.AdmitirBlancos = False
        Me.Alf_04.AdmitirLetras = True
        Me.Alf_04.AdmitirNumeros = True
        Me.Alf_04.Ajusta_Alto_Boton = True
        Me.Alf_04.Ajustar_Texto_Imagen = False
        Me.Alf_04.AjustarAnchoCajaSinBoton = True
        Me.Alf_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_04.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_04.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_04.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_04.BackColorTexto = System.Drawing.Color.White
        Me.Alf_04.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_04.BevelWidth_Boton = 2
        Me.Alf_04.BotonBusqueda = False
        Me.Alf_04.BotonEscalarPicture = False
        Me.Alf_04.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_04.BotonHeight = 18
        Me.Alf_04.BotonPicture = Nothing
        Me.Alf_04.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_04.BotonSeparacion = 2
        Me.Alf_04.BotonSiempreVisible = False
        Me.Alf_04.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_04.CambioSentidoDegradado = 0
        Me.Alf_04.CaracterRellenar = ""
        Me.Alf_04.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_04.CaretaAlto = 13
        Me.Alf_04.CaretaAncho = 5
        Me.Alf_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_04.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_04.Control_Foco_Boton = Nothing
        Me.Alf_04.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_04.Control_Foco_Texto = Nothing
        Me.Alf_04.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_04.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_04.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_04.EfectoHoverDefecto = True
        Me.Alf_04.EfectoPresionadoDefecto = True
        Me.Alf_04.EOLTab = False
        Me.Alf_04.EspecialTecla = 0
        Me.Alf_04.EspecialValor = ""
        Me.Alf_04.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_04.FocusSelect = False
        Me.Alf_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_04.Font3D_Color = System.Drawing.Color.White
        Me.Alf_04.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_04.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_04.HabilitaCursorAbajo = False
        Me.Alf_04.HabilitaCursorArriba = True
        Me.Alf_04.HabilitaEnter = True
        Me.Alf_04.HabilitaTab = False
        Me.Alf_04.HeightAutoajuste = False
        Me.Alf_04.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_04.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_04.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_04.Insert = False
        Me.Alf_04.Location = New System.Drawing.Point(85, 51)
        Me.Alf_04.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_04.MaxLength = 50
        Me.Alf_04.MaxLengthAutoAjuste = False
        Me.Alf_04.MuestraFoco_Boton = True
        Me.Alf_04.Multilinea_Boton = False
        Me.Alf_04.Name = "Alf_04"
        Me.Alf_04.Obligatorio = False
        Me.Alf_04.Parent = Nothing
        Me.Alf_04.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_04.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_04.ReadOnly = False
        Me.Alf_04.RellenarConCaracteres = False
        Me.Alf_04.RellenarPorDelante = False
        Me.Alf_04.SelectionLenght_Texto = 0
        Me.Alf_04.SelectionStart_Texto = 0
        Me.Alf_04.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_04.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_04.SinFiltro = True
        Me.Alf_04.Size = New System.Drawing.Size(373, 21)
        Me.Alf_04.TabIndex = 103
        Me.Alf_04.TablaCaracteres = ""
        Me.Alf_04.Tag1 = Nothing
        Me.Alf_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.Texto_Boton = "..."
        Me.Alf_04.Texto_Enabled = False
        Me.Alf_04.TextoToolTip = ""
        Me.Alf_04.TextoToolTipBoton = ""
        Me.Alf_04.UsarToolTip = False
        Me.Alf_04.UsarToolTipBoton = False
        Me.Alf_04.UtilizarTablaCaracteres = True
        Me.Alf_04.VacioValorPorDefecto = Nothing
        '
        'Alf_03
        '
        Me.Alf_03.A_Mayusculas = False
        Me.Alf_03.A_Minusculas = False
        Me.Alf_03.ActiveBorderColor = System.Drawing.Color.Black
        Me.Alf_03.AdmitirBlancos = False
        Me.Alf_03.AdmitirLetras = True
        Me.Alf_03.AdmitirNumeros = True
        Me.Alf_03.Ajusta_Alto_Boton = True
        Me.Alf_03.Ajustar_Texto_Imagen = False
        Me.Alf_03.AjustarAnchoCajaSinBoton = True
        Me.Alf_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_03.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_03.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_03.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_03.BackColorTexto = System.Drawing.Color.White
        Me.Alf_03.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Alf_03.BevelWidth_Boton = 2
        Me.Alf_03.BotonBusqueda = True
        Me.Alf_03.BotonEscalarPicture = False
        Me.Alf_03.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_03.BotonHeight = 18
        Me.Alf_03.BotonPicture = CType(resources.GetObject("Alf_03.BotonPicture"), System.Drawing.Image)
        Me.Alf_03.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_03.BotonSeparacion = 1
        Me.Alf_03.BotonSiempreVisible = False
        Me.Alf_03.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_03.BotonWidth = 22
        Me.Alf_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_03.CambioSentidoDegradado = 0
        Me.Alf_03.CaracterRellenar = ""
        Me.Alf_03.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_03.CaretaAlto = 13
        Me.Alf_03.CaretaAncho = 5
        Me.Alf_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_03.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_03.Control_Foco_Boton = Nothing
        Me.Alf_03.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_03.Control_Foco_Texto = Nothing
        Me.Alf_03.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_03.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_03.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_03.EfectoHoverDefecto = True
        Me.Alf_03.EfectoPresionadoDefecto = True
        Me.Alf_03.EOLTab = False
        Me.Alf_03.EspecialTecla = 0
        Me.Alf_03.EspecialValor = ""
        Me.Alf_03.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_03.FocusSelect = True
        Me.Alf_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_03.Font3D_Color = System.Drawing.Color.White
        Me.Alf_03.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_03.ForeColorTextoDisabled = System.Drawing.Color.Blue
        Me.Alf_03.HabilitaCursorAbajo = False
        Me.Alf_03.HabilitaCursorArriba = True
        Me.Alf_03.HabilitaEnter = True
        Me.Alf_03.HabilitaTab = False
        Me.Alf_03.HeightAutoajuste = False
        Me.Alf_03.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_03.InactiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_03.Insert = False
        Me.Alf_03.Location = New System.Drawing.Point(85, 31)
        Me.Alf_03.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_03.MaxLength = 50
        Me.Alf_03.MaxLengthAutoAjuste = False
        Me.Alf_03.MuestraFoco_Boton = True
        Me.Alf_03.Multilinea_Boton = False
        Me.Alf_03.Name = "Alf_03"
        Me.Alf_03.Obligatorio = False
        Me.Alf_03.Parent = Nothing
        Me.Alf_03.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_03.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_03.ReadOnly = False
        Me.Alf_03.RellenarConCaracteres = False
        Me.Alf_03.RellenarPorDelante = False
        Me.Alf_03.SelectionLenght_Texto = 0
        Me.Alf_03.SelectionStart_Texto = 0
        Me.Alf_03.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_03.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_03.SinFiltro = True
        Me.Alf_03.Size = New System.Drawing.Size(396, 21)
        Me.Alf_03.TabIndex = 102
        Me.Alf_03.TablaCaracteres = ""
        Me.Alf_03.Tag1 = Nothing
        Me.Alf_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.Texto_Boton = ""
        Me.Alf_03.Texto_Enabled = False
        Me.Alf_03.TextoToolTip = ""
        Me.Alf_03.TextoToolTipBoton = ""
        Me.Alf_03.UsarToolTip = False
        Me.Alf_03.UsarToolTipBoton = False
        Me.Alf_03.UtilizarTablaCaracteres = True
        Me.Alf_03.VacioValorPorDefecto = Nothing
        '
        'pnModificarDatos
        '
        Me.pnModificarDatos.Ajustar_Fondo = False
        Me.pnModificarDatos.Ajustar_Texto_Imagen = False
        Me.pnModificarDatos.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnModificarDatos.AutoCentrado = False
        Me.pnModificarDatos.BCargando = False
        Me.pnModificarDatos.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.pnModificarDatos.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.pnModificarDatos.BevelWidth = 2
        Me.pnModificarDatos.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnModificarDatos.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.pnModificarDatos.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnModificarDatos.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnModificarDatos.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnModificarDatos.Controls.Add(Me.TabMotivo)
        Me.pnModificarDatos.Controls.Add(Me.TabDatosTransporte)
        Me.pnModificarDatos.Controls.Add(Me.Panel1)
        Me.pnModificarDatos.Controls.Add(Me.TabDatosCliente)
        Me.pnModificarDatos.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnModificarDatos.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnModificarDatos.Font3D_Color = System.Drawing.Color.Empty
        Me.pnModificarDatos.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnModificarDatos.FontCaption_Color = System.Drawing.Color.White
        Me.pnModificarDatos.FontTextSimilForm = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnModificarDatos.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnModificarDatos.FormAnchoBarra = 40
        Me.pnModificarDatos.FormBotonCerrar = False
        Me.pnModificarDatos.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnModificarDatos.GradosGiro_Texto = 0!
        Me.pnModificarDatos.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnModificarDatos.Location = New System.Drawing.Point(163, 91)
        Me.pnModificarDatos.Multilinea = False
        Me.pnModificarDatos.Name = "pnModificarDatos"
        Me.pnModificarDatos.Padding = New System.Windows.Forms.Padding(1, 40, 1, 1)
        Me.pnModificarDatos.Personalizado = Nothing
        Me.pnModificarDatos.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnModificarDatos.SimilForm = True
        Me.pnModificarDatos.Size = New System.Drawing.Size(816, 424)
        Me.pnModificarDatos.StreechImagen = False
        Me.pnModificarDatos.TabIndex = 18030
        Me.pnModificarDatos.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnModificarDatos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnModificarDatos.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.pnModificarDatos.Texto = ""
        Me.pnModificarDatos.Texto_SimilForm = "Modificar datos"
        Me.pnModificarDatos.Timer_Activo = False
        Me.pnModificarDatos.Timer_Tiempo = 500
        Me.pnModificarDatos.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'TabMotivo
        '
        Me.TabMotivo.Controls.Add(Me.TabPage2)
        Me.TabMotivo.Dock = System.Windows.Forms.DockStyle.Top
        Me.TabMotivo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabMotivo.Location = New System.Drawing.Point(1, 303)
        Me.TabMotivo.Multiline = True
        Me.TabMotivo.Name = "TabMotivo"
        Me.TabMotivo.SelectedIndex = 0
        Me.TabMotivo.Size = New System.Drawing.Size(814, 68)
        Me.TabMotivo.TabIndex = 18033
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage2.Controls.Add(Me.FocoMot)
        Me.TabPage2.Controls.Add(Me.Alf_01)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(806, 42)
        Me.TabPage2.TabIndex = 0
        Me.TabPage2.Text = "Motivo"
        '
        'FocoMot
        '
        Me.FocoMot.BackColor = System.Drawing.SystemColors.Control
        Me.FocoMot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoMot.FormattingEnabled = True
        Me.FocoMot.Location = New System.Drawing.Point(387, 3)
        Me.FocoMot.Name = "FocoMot"
        Me.FocoMot.Size = New System.Drawing.Size(58, 17)
        Me.FocoMot.TabIndex = 301
        '
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = False
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = False
        Me.Alf_01.AdmitirLetras = True
        Me.Alf_01.AdmitirNumeros = True
        Me.Alf_01.Ajusta_Alto_Boton = True
        Me.Alf_01.Ajustar_Texto_Imagen = False
        Me.Alf_01.AjustarAnchoCajaSinBoton = True
        Me.Alf_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_01.BackColorTexto = System.Drawing.Color.White
        Me.Alf_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_01.BevelWidth_Boton = 2
        Me.Alf_01.BotonBusqueda = True
        Me.Alf_01.BotonEscalarPicture = False
        Me.Alf_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_01.BotonHeight = 18
        Me.Alf_01.BotonPicture = CType(resources.GetObject("Alf_01.BotonPicture"), System.Drawing.Image)
        Me.Alf_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Izquierda
        Me.Alf_01.BotonSeparacion = 1
        Me.Alf_01.BotonSiempreVisible = True
        Me.Alf_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_01.BotonWidth = 22
        Me.Alf_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_01.CambioSentidoDegradado = 0
        Me.Alf_01.CaracterRellenar = ""
        Me.Alf_01.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
        Me.Alf_01.CaretaAlto = 13
        Me.Alf_01.CaretaAncho = 5
        Me.Alf_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_01.Control_Foco_Boton = Nothing
        Me.Alf_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_01.Control_Foco_Texto = Nothing
        Me.Alf_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
        Me.Alf_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_01.EfectoHoverDefecto = True
        Me.Alf_01.EfectoPresionadoDefecto = True
        Me.Alf_01.EOLTab = False
        Me.Alf_01.EspecialTecla = 0
        Me.Alf_01.EspecialValor = ""
        Me.Alf_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_01.FocusSelect = False
        Me.Alf_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_01.Font3D_Color = System.Drawing.Color.White
        Me.Alf_01.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_01.HabilitaCursorAbajo = False
        Me.Alf_01.HabilitaCursorArriba = True
        Me.Alf_01.HabilitaEnter = True
        Me.Alf_01.HabilitaTab = True
        Me.Alf_01.HeightAutoajuste = False
        Me.Alf_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(14, 11)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 100
        Me.Alf_01.MaxLengthAutoAjuste = False
        Me.Alf_01.MuestraFoco_Boton = True
        Me.Alf_01.Multilinea_Boton = False
        Me.Alf_01.Name = "Alf_01"
        Me.Alf_01.Obligatorio = True
        Me.Alf_01.Parent = Nothing
        Me.Alf_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_01.ReadOnly = False
        Me.Alf_01.RellenarConCaracteres = False
        Me.Alf_01.RellenarPorDelante = False
        Me.Alf_01.SelectionLenght_Texto = 0
        Me.Alf_01.SelectionStart_Texto = 0
        Me.Alf_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_01.SinFiltro = True
        Me.Alf_01.Size = New System.Drawing.Size(786, 21)
        Me.Alf_01.TabIndex = 300
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = "Recepcionado por"
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = ""
        Me.Alf_01.Texto_Enabled = True
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_01.UsarToolTip = True
        Me.Alf_01.UsarToolTipBoton = False
        Me.Alf_01.UtilizarTablaCaracteres = False
        Me.Alf_01.VacioValorPorDefecto = Nothing
        '
        'TabDatosTransporte
        '
        Me.TabDatosTransporte.Controls.Add(Me.TabPage1)
        Me.TabDatosTransporte.Dock = System.Windows.Forms.DockStyle.Top
        Me.TabDatosTransporte.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabDatosTransporte.Location = New System.Drawing.Point(1, 208)
        Me.TabDatosTransporte.Multiline = True
        Me.TabDatosTransporte.Name = "TabDatosTransporte"
        Me.TabDatosTransporte.SelectedIndex = 0
        Me.TabDatosTransporte.Size = New System.Drawing.Size(814, 95)
        Me.TabDatosTransporte.TabIndex = 18032
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage1.Controls.Add(Me.Alf_00)
        Me.TabPage1.Controls.Add(Me.pnDesTransporte)
        Me.TabPage1.Controls.Add(Me.Alf_11)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(806, 69)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Transporte"
        '
        'Alf_11
        '
        Me.Alf_11.A_Mayusculas = True
        Me.Alf_11.A_Minusculas = False
        Me.Alf_11.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_11.AdmitirBlancos = False
        Me.Alf_11.AdmitirLetras = True
        Me.Alf_11.AdmitirNumeros = True
        Me.Alf_11.Ajusta_Alto_Boton = True
        Me.Alf_11.Ajustar_Texto_Imagen = False
        Me.Alf_11.AjustarAnchoCajaSinBoton = True
        Me.Alf_11.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_11.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_11.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_11.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_11.BackColorTexto = System.Drawing.Color.White
        Me.Alf_11.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_11.BevelWidth_Boton = 2
        Me.Alf_11.BotonBusqueda = False
        Me.Alf_11.BotonEscalarPicture = False
        Me.Alf_11.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_11.BotonHeight = 18
        Me.Alf_11.BotonPicture = CType(resources.GetObject("Alf_11.BotonPicture"), System.Drawing.Image)
        Me.Alf_11.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_11.BotonSeparacion = 1
        Me.Alf_11.BotonSiempreVisible = True
        Me.Alf_11.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_11.BotonWidth = 22
        Me.Alf_11.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_11.CambioSentidoDegradado = 0
        Me.Alf_11.CaracterRellenar = ""
        Me.Alf_11.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
        Me.Alf_11.CaretaAlto = 13
        Me.Alf_11.CaretaAncho = 5
        Me.Alf_11.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_11.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_11.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_11.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_11.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_11.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_11.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_11.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_11.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_11.Control_Foco_Boton = Nothing
        Me.Alf_11.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_11.Control_Foco_Texto = Nothing
        Me.Alf_11.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
        Me.Alf_11.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_11.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_11.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_11.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_11.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_11.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_11.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_11.EfectoHoverDefecto = True
        Me.Alf_11.EfectoPresionadoDefecto = True
        Me.Alf_11.EOLTab = False
        Me.Alf_11.EspecialTecla = 0
        Me.Alf_11.EspecialValor = "F"
        Me.Alf_11.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_11.FocusSelect = True
        Me.Alf_11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_11.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_11.Font3D_Color = System.Drawing.Color.White
        Me.Alf_11.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_11.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_11.HabilitaCursorAbajo = False
        Me.Alf_11.HabilitaCursorArriba = True
        Me.Alf_11.HabilitaEnter = True
        Me.Alf_11.HabilitaTab = True
        Me.Alf_11.HeightAutoajuste = False
        Me.Alf_11.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_11.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_11.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_11.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_11.Insert = False
        Me.Alf_11.Location = New System.Drawing.Point(130, 39)
        Me.Alf_11.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_11.MaxLength = 30
        Me.Alf_11.MaxLengthAutoAjuste = True
        Me.Alf_11.MuestraFoco_Boton = True
        Me.Alf_11.Multilinea_Boton = False
        Me.Alf_11.Name = "Alf_11"
        Me.Alf_11.Obligatorio = False
        Me.Alf_11.Parent = Nothing
        Me.Alf_11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_11.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_11.ReadOnly = False
        Me.Alf_11.RellenarConCaracteres = False
        Me.Alf_11.RellenarPorDelante = False
        Me.Alf_11.SelectionLenght_Texto = 0
        Me.Alf_11.SelectionStart_Texto = 0
        Me.Alf_11.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_11.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_11.SinFiltro = True
        Me.Alf_11.Size = New System.Drawing.Size(329, 21)
        Me.Alf_11.TabIndex = 302
        Me.Alf_11.TablaCaracteres = "0123456789*"
        Me.Alf_11.Tag1 = Nothing
        Me.Alf_11.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_11.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_11.Texto_Boton = ""
        Me.Alf_11.Texto_Enabled = True
        Me.Alf_11.TextoToolTip = ""
        Me.Alf_11.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_11.UsarToolTip = True
        Me.Alf_11.UsarToolTipBoton = False
        Me.Alf_11.UtilizarTablaCaracteres = False
        Me.Alf_11.VacioValorPorDefecto = Nothing
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(14, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 21)
        Me.Label1.TabIndex = 18030
        Me.Label1.Text = "Nº expedición"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Btn_08)
        Me.Panel1.Controls.Add(Me.Btn_09)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(1, 385)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(814, 38)
        Me.Panel1.TabIndex = 18031
        '
        'Btn_08
        '
        Me.Btn_08.Ajustar_Texto_Imagen = False
        Me.Btn_08.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_08.BCargando = False
        Me.Btn_08.BevelWidth = 1
        Me.Btn_08.BotonEscalarPicture = False
        Me.Btn_08.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_08.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_08.CambioSentidoDegradado = 0
        Me.Btn_08.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_08.Check_Checked = False
        Me.Btn_08.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_08.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_08.Check_Usar = False
        Me.Btn_08.CheckState = False
        Me.Btn_08.CheckState_Color = False
        Me.Btn_08.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_08.CheckState_Usar = False
        Me.Btn_08.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_08.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_08.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_08.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_08.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_08.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_08.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_08.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_08.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_08.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_08.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_08.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_08.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_08.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_08.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_08.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_08.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_08.ColorFuente = System.Drawing.Color.Black
        Me.Btn_08.Control_Foco = Nothing
        Me.Btn_08.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_08.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_08.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_08.Dibujar_Efecto_Hover = True
        Me.Btn_08.Dibujar_Efecto_Presionado = True
        Me.Btn_08.DibujarBorde = True
        Me.Btn_08.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_08.EfectoHoverDefecto = False
        Me.Btn_08.EfectoPresionadoDefecto = True
        Me.Btn_08.EspecialTecla = 0
        Me.Btn_08.EspecialValor = Nothing
        Me.Btn_08.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_08.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_08.Font3D_Color = System.Drawing.Color.White
        Me.Btn_08.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_08.HabilitaCursorAbajo = True
        Me.Btn_08.HabilitaCursorArriba = True
        Me.Btn_08.HabilitaEnter = True
        Me.Btn_08.HabilitaTab = True
        Me.Btn_08.Image = CType(resources.GetObject("Btn_08.Image"), System.Drawing.Image)
        Me.Btn_08.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_08.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_08.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_08.Location = New System.Drawing.Point(0, 0)
        Me.Btn_08.MuestraFoco = True
        Me.Btn_08.Multilinea = False
        Me.Btn_08.Name = "Btn_08"
        Me.Btn_08.Orden = Nothing
        Me.Btn_08.OutlookBar_AlineacionDerecha = False
        Me.Btn_08.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_08.Size = New System.Drawing.Size(90, 38)
        Me.Btn_08.TabIndex = 60
        Me.Btn_08.Tag1 = Nothing
        Me.Btn_08.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_08.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_08.Text = "Grabar"
        Me.Btn_08.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_08.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_08.Texto2 = ""
        Me.Btn_08.TextoArribaAbajo = False
        Me.Btn_08.UseVisualStyleBackColor = False
        '
        'Btn_09
        '
        Me.Btn_09.Ajustar_Texto_Imagen = False
        Me.Btn_09.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_09.BCargando = False
        Me.Btn_09.BevelWidth = 1
        Me.Btn_09.BotonEscalarPicture = False
        Me.Btn_09.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_09.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_09.CambioSentidoDegradado = 0
        Me.Btn_09.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_09.Check_Checked = False
        Me.Btn_09.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_09.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_09.Check_Usar = False
        Me.Btn_09.CheckState = False
        Me.Btn_09.CheckState_Color = False
        Me.Btn_09.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_09.CheckState_Usar = False
        Me.Btn_09.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_09.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_09.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_09.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_09.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_09.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_09.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_09.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_09.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_09.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_09.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_09.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_09.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_09.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_09.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_09.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_09.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_09.ColorFuente = System.Drawing.Color.Black
        Me.Btn_09.Control_Foco = Nothing
        Me.Btn_09.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_09.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_09.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_09.Dibujar_Efecto_Hover = True
        Me.Btn_09.Dibujar_Efecto_Presionado = True
        Me.Btn_09.DibujarBorde = True
        Me.Btn_09.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_09.EfectoHoverDefecto = False
        Me.Btn_09.EfectoPresionadoDefecto = True
        Me.Btn_09.EspecialTecla = 0
        Me.Btn_09.EspecialValor = Nothing
        Me.Btn_09.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_09.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_09.Font3D_Color = System.Drawing.Color.White
        Me.Btn_09.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_09.HabilitaCursorAbajo = True
        Me.Btn_09.HabilitaCursorArriba = True
        Me.Btn_09.HabilitaEnter = True
        Me.Btn_09.HabilitaTab = True
        Me.Btn_09.Image = CType(resources.GetObject("Btn_09.Image"), System.Drawing.Image)
        Me.Btn_09.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_09.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_09.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_09.Location = New System.Drawing.Point(717, 0)
        Me.Btn_09.MuestraFoco = True
        Me.Btn_09.Multilinea = False
        Me.Btn_09.Name = "Btn_09"
        Me.Btn_09.Orden = Nothing
        Me.Btn_09.OutlookBar_AlineacionDerecha = False
        Me.Btn_09.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_09.Size = New System.Drawing.Size(97, 38)
        Me.Btn_09.TabIndex = 59
        Me.Btn_09.Tag1 = Nothing
        Me.Btn_09.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_09.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_09.Text = "Cancelar"
        Me.Btn_09.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_09.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_09.Texto2 = ""
        Me.Btn_09.TextoArribaAbajo = False
        Me.Btn_09.UseVisualStyleBackColor = False
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = False
        Me.Alf_00.A_Minusculas = False
        Me.Alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_00.AdmitirBlancos = False
        Me.Alf_00.AdmitirLetras = False
        Me.Alf_00.AdmitirNumeros = True
        Me.Alf_00.Ajusta_Alto_Boton = True
        Me.Alf_00.Ajustar_Texto_Imagen = False
        Me.Alf_00.AjustarAnchoCajaSinBoton = True
        Me.Alf_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_00.BackColorTexto = System.Drawing.Color.White
        Me.Alf_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_00.BevelWidth_Boton = 2
        Me.Alf_00.BotonBusqueda = True
        Me.Alf_00.BotonEscalarPicture = False
        Me.Alf_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_00.BotonHeight = 18
        Me.Alf_00.BotonPicture = CType(resources.GetObject("Alf_00.BotonPicture"), System.Drawing.Image)
        Me.Alf_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_00.BotonSeparacion = 1
        Me.Alf_00.BotonSiempreVisible = True
        Me.Alf_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_00.BotonWidth = 22
        Me.Alf_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_00.CambioSentidoDegradado = 0
        Me.Alf_00.CaracterRellenar = ""
        Me.Alf_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_00.CaretaAlto = 13
        Me.Alf_00.CaretaAncho = 5
        Me.Alf_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_00.Control_Foco_Boton = Nothing
        Me.Alf_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_00.Control_Foco_Texto = Nothing
        Me.Alf_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_00.Controls.Add(Me.pnl)
        Me.Alf_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_00.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_00.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_00.EfectoHoverDefecto = True
        Me.Alf_00.EfectoPresionadoDefecto = True
        Me.Alf_00.EOLTab = False
        Me.Alf_00.EspecialTecla = 0
        Me.Alf_00.EspecialValor = ""
        Me.Alf_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_00.FocusSelect = False
        Me.Alf_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_00.Font3D_Color = System.Drawing.Color.White
        Me.Alf_00.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_00.HabilitaCursorAbajo = True
        Me.Alf_00.HabilitaCursorArriba = True
        Me.Alf_00.HabilitaEnter = True
        Me.Alf_00.HabilitaTab = False
        Me.Alf_00.HeightAutoajuste = False
        Me.Alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(14, 11)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 4
        Me.Alf_00.MaxLengthAutoAjuste = True
        Me.Alf_00.MuestraFoco_Boton = True
        Me.Alf_00.Multilinea_Boton = False
        Me.Alf_00.Name = "Alf_00"
        Me.Alf_00.Obligatorio = False
        Me.Alf_00.Parent = Nothing
        Me.Alf_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_00.ReadOnly = False
        Me.Alf_00.RellenarConCaracteres = False
        Me.Alf_00.RellenarPorDelante = False
        Me.Alf_00.SelectionLenght_Texto = 0
        Me.Alf_00.SelectionStart_Texto = 0
        Me.Alf_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_00.SinFiltro = True
        Me.Alf_00.Size = New System.Drawing.Size(69, 21)
        Me.Alf_00.TabIndex = 301
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = Nothing
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = ""
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_00.UsarToolTip = True
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = False
        Me.Alf_00.VacioValorPorDefecto = Nothing
        '
        'pnl
        '
        Me.pnl.Activo = True
        Me.pnl.Back_Color = System.Drawing.Color.White
        Me.pnl.BackColor = System.Drawing.Color.White
        Me.pnl.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.pnl.BorderColor = System.Drawing.Color.Black
        Me.pnl.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.pnl.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.pnl.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.pnl.Location = New System.Drawing.Point(0, 0)
        Me.pnl.Name = "pnl"
        Me.pnl.Size = New System.Drawing.Size(46, 21)
        Me.pnl.TabIndex = 2
        '
        'pnDesTransporte
        '
        Me.pnDesTransporte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesTransporte.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesTransporte.ForeColor = System.Drawing.Color.Blue
        Me.pnDesTransporte.Location = New System.Drawing.Point(87, 11)
        Me.pnDesTransporte.Name = "pnDesTransporte"
        Me.pnDesTransporte.Size = New System.Drawing.Size(698, 21)
        Me.pnDesTransporte.TabIndex = 18032
        Me.pnDesTransporte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmRecepcionReparacionesRFID
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1172, 572)
        Me.Controls.Add(Me.pnModificarDatos)
        Me.Controls.Add(Me.Grid)
        Me.Controls.Add(Me.pnBotonera)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Moveable = False
        Me.Name = "frmRecepcionReparacionesRFID"
        Me.QuitarControlBox = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Recepción de reparaciones con RFID"
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnBotonera.ResumeLayout(False)
        Me.TabDatosCliente.ResumeLayout(False)
        Me.Tab1.ResumeLayout(False)
        Me.pnModificarDatos.ResumeLayout(False)
        Me.TabMotivo.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabDatosTransporte.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Alf_00.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Private WithEvents imageList1 As ImageList
    Friend WithEvents pnBotonera As Panel
    Private WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_07 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents TabDatosCliente As TabControl
    Friend WithEvents Tab1 As TabPage
    Friend WithEvents Alf_10 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label8 As Label
    Friend WithEvents Alf_09 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_08 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_07 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label28 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Alf_06 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_05 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_04 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_03 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnModificarDatos As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents TabDatosTransporte As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Btn_08 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_09 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents TabMotivo As TabControl
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Label11 As Label
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents FocoCli As ListBox
    Friend WithEvents Alf_11 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label1 As Label
    Friend WithEvents FocoMot As ListBox
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnl As SicontrolesWindowsNET.Texto.SicoPanelSicoText
    Friend WithEvents pnDesTransporte As Label
End Class
