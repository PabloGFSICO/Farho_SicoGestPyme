<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmImportacionPedidosAmazon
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmImportacionPedidosAmazon))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnBotonera = New System.Windows.Forms.Panel()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnl = New SicontrolesWindowsNET.Texto.SicoPanelSicoText(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnResumen = New System.Windows.Forms.Panel()
        Me.lstResumen = New System.Windows.Forms.ListBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btn_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.PrintDoc = New System.Drawing.Printing.PrintDocument()
        Me.pnDesError = New System.Windows.Forms.Label()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnBotonera.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
        Me.Alf_00.SuspendLayout()
        Me.pnResumen.SuspendLayout()
        Me.Panel3.SuspendLayout()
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
        Me.Grid.Location = New System.Drawing.Point(0, 91)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Rows = 1
        Me.Grid.Size = New System.Drawing.Size(983, 443)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 1
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "CheckNo16x16.png")
        Me.imageList1.Images.SetKeyName(1, "CheckOk16x16.png")
        Me.imageList1.Images.SetKeyName(2, "error.png")
        '
        'pnBotonera
        '
        Me.pnBotonera.Controls.Add(Me.Btn_03)
        Me.pnBotonera.Controls.Add(Me.Btn_02)
        Me.pnBotonera.Controls.Add(Me.Btn_01)
        Me.pnBotonera.Controls.Add(Me.Btn_00)
        Me.pnBotonera.Controls.Add(Me.Btn_05)
        Me.pnBotonera.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnBotonera.Location = New System.Drawing.Point(0, 0)
        Me.pnBotonera.Name = "pnBotonera"
        Me.pnBotonera.Size = New System.Drawing.Size(983, 38)
        Me.pnBotonera.TabIndex = 18028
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
        Me.Btn_03.Location = New System.Drawing.Point(892, 0)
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
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Left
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
        Me.Btn_02.Location = New System.Drawing.Point(370, 0)
        Me.Btn_02.MuestraFoco = True
        Me.Btn_02.Multilinea = False
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(95, 38)
        Me.Btn_02.TabIndex = 60
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_02.Text = "Importar"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_01.Location = New System.Drawing.Point(232, 0)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = False
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(138, 38)
        Me.Btn_01.TabIndex = 58
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_01.Text = "Desmarcar todos"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_00.Location = New System.Drawing.Point(120, 0)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(112, 38)
        Me.Btn_00.TabIndex = 57
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(64.78922!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(24, 6, 69, 13)
        Me.Btn_00.Text = "Marcar todos"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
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
        Me.Btn_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Dibujar_Efecto_Hover = True
        Me.Btn_05.Dibujar_Efecto_Presionado = True
        Me.Btn_05.DibujarBorde = True
        Me.Btn_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_05.EfectoHoverDefecto = False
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
        Me.Btn_05.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_05.Location = New System.Drawing.Point(0, 0)
        Me.Btn_05.MuestraFoco = True
        Me.Btn_05.Multilinea = False
        Me.Btn_05.Name = "Btn_05"
        Me.Btn_05.Orden = Nothing
        Me.Btn_05.OutlookBar_AlineacionDerecha = False
        Me.Btn_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_05.Size = New System.Drawing.Size(120, 38)
        Me.Btn_05.TabIndex = 61
        Me.Btn_05.Tag1 = Nothing
        Me.Btn_05.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_05.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_05.Text = "Configuración"
        Me.Btn_05.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_05.Texto2 = ""
        Me.Btn_05.TextoArribaAbajo = False
        Me.Btn_05.UseVisualStyleBackColor = False
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.Alf_00)
        Me.pnSuperior.Controls.Add(Me.Label2)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 38)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(983, 53)
        Me.pnSuperior.TabIndex = 18029
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = False
        Me.Alf_00.A_Minusculas = False
        Me.Alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_00.AdmitirBlancos = True
        Me.Alf_00.AdmitirLetras = True
        Me.Alf_00.AdmitirNumeros = True
        Me.Alf_00.Ajusta_Alto_Boton = True
        Me.Alf_00.Ajustar_Texto_Imagen = False
        Me.Alf_00.AjustarAnchoCajaSinBoton = True
        Me.Alf_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_00.BackColor = System.Drawing.SystemColors.Control
        Me.Alf_00.BackColorTexto = System.Drawing.Color.White
        Me.Alf_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_00.BevelWidth_Boton = 1
        Me.Alf_00.BotonBusqueda = True
        Me.Alf_00.BotonEscalarPicture = False
        Me.Alf_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_00.BotonHeight = 18
        Me.Alf_00.BotonPicture = CType(resources.GetObject("Alf_00.BotonPicture"), System.Drawing.Image)
        Me.Alf_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Izquierda
        Me.Alf_00.BotonSeparacion = 1
        Me.Alf_00.BotonSiempreVisible = True
        Me.Alf_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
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
        Me.Alf_00.HabilitaCursorAbajo = False
        Me.Alf_00.HabilitaCursorArriba = False
        Me.Alf_00.HabilitaEnter = True
        Me.Alf_00.HabilitaTab = True
        Me.Alf_00.HeightAutoajuste = False
        Me.Alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(111, 17)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 200
        Me.Alf_00.MaxLengthAutoAjuste = False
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
        Me.Alf_00.Size = New System.Drawing.Size(842, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = Nothing
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = ""
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = ""
        Me.Alf_00.UsarToolTip = False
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
        Me.pnl.Location = New System.Drawing.Point(21, 0)
        Me.pnl.Name = "pnl"
        Me.pnl.Size = New System.Drawing.Size(642, 21)
        Me.pnl.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 21)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 13)
        Me.Label2.TabIndex = 15019
        Me.Label2.Text = "Archivo origen:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnResumen
        '
        Me.pnResumen.Controls.Add(Me.lstResumen)
        Me.pnResumen.Controls.Add(Me.Panel3)
        Me.pnResumen.Location = New System.Drawing.Point(44, 158)
        Me.pnResumen.Name = "pnResumen"
        Me.pnResumen.Size = New System.Drawing.Size(909, 256)
        Me.pnResumen.TabIndex = 18030
        '
        'lstResumen
        '
        Me.lstResumen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstResumen.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstResumen.FormattingEnabled = True
        Me.lstResumen.ItemHeight = 15
        Me.lstResumen.Location = New System.Drawing.Point(0, 38)
        Me.lstResumen.MultiColumn = True
        Me.lstResumen.Name = "lstResumen"
        Me.lstResumen.ScrollAlwaysVisible = True
        Me.lstResumen.Size = New System.Drawing.Size(909, 218)
        Me.lstResumen.TabIndex = 6
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Btn_04)
        Me.Panel3.Controls.Add(Me.Btn_06)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(909, 38)
        Me.Panel3.TabIndex = 5
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.Btn_04.BCargando = False
        Me.Btn_04.BevelWidth = 1
        Me.Btn_04.BotonEscalarPicture = False
        Me.Btn_04.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_04.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_04.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_04.EfectoHoverDefecto = False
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
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_04.Location = New System.Drawing.Point(737, 0)
        Me.Btn_04.MuestraFoco = True
        Me.Btn_04.Multilinea = True
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(86, 38)
        Me.Btn_04.TabIndex = 6
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(74.77408!, 13.66406!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(45, 9, 79, 13)
        Me.Btn_04.Text = "Imprimir"
        Me.Btn_04.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label1.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Green
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(731, 38)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "RESUMEN DE LA IMPORTACIÓN"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Btn_06
        '
        Me.Btn_06.Ajustar_Texto_Imagen = False
        Me.Btn_06.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.Btn_06.BCargando = False
        Me.Btn_06.BevelWidth = 1
        Me.Btn_06.BotonEscalarPicture = False
        Me.Btn_06.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_06.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_06.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_06.EfectoHoverDefecto = False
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
        Me.Btn_06.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_06.Location = New System.Drawing.Point(823, 0)
        Me.Btn_06.MuestraFoco = True
        Me.Btn_06.Multilinea = True
        Me.Btn_06.Name = "Btn_06"
        Me.Btn_06.Orden = Nothing
        Me.Btn_06.OutlookBar_AlineacionDerecha = False
        Me.Btn_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_06.Size = New System.Drawing.Size(86, 38)
        Me.Btn_06.TabIndex = 4
        Me.Btn_06.Tag1 = Nothing
        Me.Btn_06.TamCajaEnter = New System.Drawing.SizeF(74.77408!, 13.66406!)
        Me.Btn_06.TamCajaEnterRc = New System.Drawing.Rectangle(45, 9, 79, 13)
        Me.Btn_06.Text = "Cerrar"
        Me.Btn_06.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_06.Texto2 = ""
        Me.Btn_06.TextoArribaAbajo = False
        Me.Btn_06.UseVisualStyleBackColor = False
        '
        'pnDesError
        '
        Me.pnDesError.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnDesError.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesError.ForeColor = System.Drawing.Color.Red
        Me.pnDesError.Location = New System.Drawing.Point(0, 534)
        Me.pnDesError.Name = "pnDesError"
        Me.pnDesError.Size = New System.Drawing.Size(983, 38)
        Me.pnDesError.TabIndex = 18031
        '
        'frmImportacionPedidosAmazon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(983, 572)
        Me.Controls.Add(Me.pnResumen)
        Me.Controls.Add(Me.Grid)
        Me.Controls.Add(Me.pnDesError)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.pnBotonera)
        Me.FocoInicial = 0
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmImportacionPedidosAmazon"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Importación de Pedidos de Amazon"
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnBotonera.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.pnSuperior.PerformLayout()
        Me.Alf_00.ResumeLayout(False)
        Me.pnResumen.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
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
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnl As SicontrolesWindowsNET.Texto.SicoPanelSicoText
    Friend WithEvents Label2 As Label
    Friend WithEvents pnResumen As Panel
    Friend WithEvents lstResumen As ListBox
    Friend WithEvents Panel3 As Panel
    Private WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label1 As Label
    Private WithEvents Btn_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents PrintDoc As Printing.PrintDocument
    Friend WithEvents pnDesError As Label
End Class
