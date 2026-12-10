<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSelecExpedicion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelecExpedicion))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnDetalle = New System.Windows.Forms.Panel()
        Me.GridDetalle = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnTituloDetalle = New System.Windows.Forms.Label()
        Me.GridPedidos = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.Btn_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnMedio = New System.Windows.Forms.Panel()
        Me.pnDetalleLinea = New System.Windows.Forms.Panel()
        Me.pnNSeries = New System.Windows.Forms.Panel()
        Me.GridNSeries = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnMarcarDesMarcar = New System.Windows.Forms.Panel()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnCantPreparada = New System.Windows.Forms.Panel()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnDetalle.SuspendLayout()
        CType(Me.GridDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridPedidos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnSuperior.SuspendLayout()
        Me.pnInferior.SuspendLayout()
        Me.pnMedio.SuspendLayout()
        Me.pnDetalleLinea.SuspendLayout()
        Me.pnNSeries.SuspendLayout()
        CType(Me.GridNSeries, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnMarcarDesMarcar.SuspendLayout()
        Me.pnCantPreparada.SuspendLayout()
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
        'pnDetalle
        '
        Me.pnDetalle.Controls.Add(Me.GridDetalle)
        Me.pnDetalle.Controls.Add(Me.pnTituloDetalle)
        Me.pnDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnDetalle.Location = New System.Drawing.Point(0, 0)
        Me.pnDetalle.Name = "pnDetalle"
        Me.pnDetalle.Size = New System.Drawing.Size(879, 354)
        Me.pnDetalle.TabIndex = 18027
        '
        'GridDetalle
        '
        Me.GridDetalle.AutoResize = True
        Me.GridDetalle.AutoSearchDelay = 2.0R
        Me.GridDetalle.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridDetalle.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridDetalle.Cols = 4
        Me.GridDetalle.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.GridDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridDetalle.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridDetalle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridDetalle.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridDetalle.Location = New System.Drawing.Point(0, 26)
        Me.GridDetalle.Name = "GridDetalle"
        Me.GridDetalle.NodeClosedPicture = Nothing
        Me.GridDetalle.NodeOpenPicture = Nothing
        Me.GridDetalle.OutlineCol = -1
        Me.GridDetalle.SheetBorder = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.GridDetalle.Size = New System.Drawing.Size(879, 328)
        Me.GridDetalle.StyleInfo = resources.GetString("GridDetalle.StyleInfo")
        Me.GridDetalle.TabIndex = 1
        Me.GridDetalle.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnTituloDetalle
        '
        Me.pnTituloDetalle.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnTituloDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnTituloDetalle.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTituloDetalle.ForeColor = System.Drawing.Color.White
        Me.pnTituloDetalle.Location = New System.Drawing.Point(0, 0)
        Me.pnTituloDetalle.Name = "pnTituloDetalle"
        Me.pnTituloDetalle.Size = New System.Drawing.Size(879, 26)
        Me.pnTituloDetalle.TabIndex = 18026
        Me.pnTituloDetalle.Text = "Detalle del Pedido"
        Me.pnTituloDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GridPedidos
        '
        Me.GridPedidos.AutoResize = True
        Me.GridPedidos.AutoSearchDelay = 2.0R
        Me.GridPedidos.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridPedidos.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridPedidos.Cols = 4
        Me.GridPedidos.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.GridPedidos.Dock = System.Windows.Forms.DockStyle.Top
        Me.GridPedidos.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridPedidos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridPedidos.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridPedidos.Location = New System.Drawing.Point(0, 0)
        Me.GridPedidos.Name = "GridPedidos"
        Me.GridPedidos.NodeClosedPicture = Nothing
        Me.GridPedidos.NodeOpenPicture = Nothing
        Me.GridPedidos.OutlineCol = -1
        Me.GridPedidos.Rows = 9
        Me.GridPedidos.Size = New System.Drawing.Size(1094, 183)
        Me.GridPedidos.StyleInfo = resources.GetString("GridPedidos.StyleInfo")
        Me.GridPedidos.TabIndex = 0
        Me.GridPedidos.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.GridPedidos)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(1094, 186)
        Me.pnSuperior.TabIndex = 18026
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.Btn_05)
        Me.pnInferior.Controls.Add(Me.Btn_00)
        Me.pnInferior.Controls.Add(Me.Btn_01)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnInferior.Location = New System.Drawing.Point(0, 540)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(1094, 46)
        Me.pnInferior.TabIndex = 18027
        '
        'Btn_05
        '
        Me.Btn_05.Ajustar_Texto_Imagen = False
        Me.Btn_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, -5)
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
        Me.Btn_05.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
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
        Me.Btn_05.Dibujar_Efecto_Hover = False
        Me.Btn_05.Dibujar_Efecto_Presionado = True
        Me.Btn_05.DibujarBorde = True
        Me.Btn_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_05.EfectoHoverDefecto = True
        Me.Btn_05.EfectoPresionadoDefecto = True
        Me.Btn_05.EspecialTecla = 0
        Me.Btn_05.EspecialValor = Nothing
        Me.Btn_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_05.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.HabilitaCursorAbajo = True
        Me.Btn_05.HabilitaCursorArriba = True
        Me.Btn_05.HabilitaEnter = True
        Me.Btn_05.HabilitaTab = True
        Me.Btn_05.Image = CType(resources.GetObject("Btn_05.Image"), System.Drawing.Image)
        Me.Btn_05.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_05.Location = New System.Drawing.Point(159, 0)
        Me.Btn_05.MuestraFoco = False
        Me.Btn_05.Multilinea = True
        Me.Btn_05.Name = "Btn_05"
        Me.Btn_05.Orden = Nothing
        Me.Btn_05.OutlookBar_AlineacionDerecha = False
        Me.Btn_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_05.Size = New System.Drawing.Size(159, 46)
        Me.Btn_05.TabIndex = 9
        Me.Btn_05.Tag1 = Nothing
        Me.Btn_05.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_05.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_05.Text = "Refrescar Pedidos"
        Me.Btn_05.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_05.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_05.Texto2 = ""
        Me.Btn_05.TextoArribaAbajo = False
        Me.Btn_05.UseVisualStyleBackColor = False
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, -5)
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
        Me.Btn_00.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_00.ColorFuente = System.Drawing.Color.Black
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = False
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_00.EfectoHoverDefecto = True
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_00.Location = New System.Drawing.Point(879, 0)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(215, 46)
        Me.Btn_00.TabIndex = 8
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_00.Text = "Crear documentación de entrega"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, -5)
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
        Me.Btn_01.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_01.ColorFuente = System.Drawing.Color.Black
        Me.Btn_01.Control_Foco = Nothing
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = False
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_01.EfectoHoverDefecto = True
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_01.Location = New System.Drawing.Point(0, 0)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(159, 46)
        Me.Btn_01.TabIndex = 7
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_01.Text = "Cerrar"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'pnMedio
        '
        Me.pnMedio.Controls.Add(Me.pnDetalle)
        Me.pnMedio.Controls.Add(Me.pnDetalleLinea)
        Me.pnMedio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnMedio.Location = New System.Drawing.Point(0, 186)
        Me.pnMedio.Name = "pnMedio"
        Me.pnMedio.Size = New System.Drawing.Size(1094, 354)
        Me.pnMedio.TabIndex = 18028
        '
        'pnDetalleLinea
        '
        Me.pnDetalleLinea.Controls.Add(Me.pnNSeries)
        Me.pnDetalleLinea.Controls.Add(Me.pnCantPreparada)
        Me.pnDetalleLinea.Controls.Add(Me.Btn_02)
        Me.pnDetalleLinea.Controls.Add(Me.Label1)
        Me.pnDetalleLinea.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnDetalleLinea.Location = New System.Drawing.Point(879, 0)
        Me.pnDetalleLinea.Name = "pnDetalleLinea"
        Me.pnDetalleLinea.Size = New System.Drawing.Size(215, 354)
        Me.pnDetalleLinea.TabIndex = 18028
        '
        'pnNSeries
        '
        Me.pnNSeries.Controls.Add(Me.GridNSeries)
        Me.pnNSeries.Controls.Add(Me.pnMarcarDesMarcar)
        Me.pnNSeries.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnNSeries.Location = New System.Drawing.Point(0, 26)
        Me.pnNSeries.Name = "pnNSeries"
        Me.pnNSeries.Size = New System.Drawing.Size(215, 254)
        Me.pnNSeries.TabIndex = 18027
        '
        'GridNSeries
        '
        Me.GridNSeries.AutoResize = True
        Me.GridNSeries.AutoSearchDelay = 2.0R
        Me.GridNSeries.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridNSeries.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridNSeries.Cols = 4
        Me.GridNSeries.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.GridNSeries.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridNSeries.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridNSeries.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridNSeries.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridNSeries.Location = New System.Drawing.Point(0, 32)
        Me.GridNSeries.Name = "GridNSeries"
        Me.GridNSeries.NodeClosedPicture = Nothing
        Me.GridNSeries.NodeOpenPicture = Nothing
        Me.GridNSeries.OutlineCol = -1
        Me.GridNSeries.SheetBorder = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.GridNSeries.Size = New System.Drawing.Size(215, 222)
        Me.GridNSeries.StyleInfo = resources.GetString("GridNSeries.StyleInfo")
        Me.GridNSeries.TabIndex = 1
        Me.GridNSeries.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnMarcarDesMarcar
        '
        Me.pnMarcarDesMarcar.Controls.Add(Me.Btn_03)
        Me.pnMarcarDesMarcar.Controls.Add(Me.Btn_04)
        Me.pnMarcarDesMarcar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnMarcarDesMarcar.Location = New System.Drawing.Point(0, 0)
        Me.pnMarcarDesMarcar.Name = "pnMarcarDesMarcar"
        Me.pnMarcarDesMarcar.Size = New System.Drawing.Size(215, 32)
        Me.pnMarcarDesMarcar.TabIndex = 18028
        '
        'Btn_03
        '
        Me.Btn_03.Ajustar_Texto_Imagen = False
        Me.Btn_03.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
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
        Me.Btn_03.Color_Focus_Plano = System.Drawing.Color.Gray
        Me.Btn_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_03.ColorFuente = System.Drawing.Color.Black
        Me.Btn_03.Control_Foco = Nothing
        Me.Btn_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Dibujar_Efecto_Hover = True
        Me.Btn_03.Dibujar_Efecto_Presionado = True
        Me.Btn_03.DibujarBorde = True
        Me.Btn_03.EfectoHoverDefecto = True
        Me.Btn_03.EfectoPresionadoDefecto = True
        Me.Btn_03.EspecialTecla = 0
        Me.Btn_03.EspecialValor = Nothing
        Me.Btn_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_03.Font3D_Color = System.Drawing.Color.White
        Me.Btn_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.HabilitaCursorAbajo = True
        Me.Btn_03.HabilitaCursorArriba = True
        Me.Btn_03.HabilitaEnter = False
        Me.Btn_03.HabilitaTab = True
        Me.Btn_03.Icono = CType(resources.GetObject("Btn_03.Icono"), System.Drawing.Icon)
        Me.Btn_03.Image = CType(resources.GetObject("Btn_03.Image"), System.Drawing.Image)
        Me.Btn_03.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_03.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_03.Location = New System.Drawing.Point(3, 3)
        Me.Btn_03.MuestraFoco = True
        Me.Btn_03.Multilinea = False
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(70, 26)
        Me.Btn_03.TabIndex = 18032
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.Btn_03.Text = "Todos"
        Me.Btn_03.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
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
        Me.Btn_04.Color_Focus_Plano = System.Drawing.Color.Gray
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
        Me.Btn_04.HabilitaEnter = False
        Me.Btn_04.HabilitaTab = True
        Me.Btn_04.Image = CType(resources.GetObject("Btn_04.Image"), System.Drawing.Image)
        Me.Btn_04.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_04.Location = New System.Drawing.Point(143, 3)
        Me.Btn_04.MuestraFoco = True
        Me.Btn_04.Multilinea = False
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(70, 26)
        Me.Btn_04.TabIndex = 18033
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(90.69937!, 14.74365!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(0, 0, 0, 0)
        Me.Btn_04.Text = "Todos"
        Me.Btn_04.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
        '
        'pnCantPreparada
        '
        Me.pnCantPreparada.Controls.Add(Me.Num_00)
        Me.pnCantPreparada.Controls.Add(Me.Label2)
        Me.pnCantPreparada.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnCantPreparada.Location = New System.Drawing.Point(0, 280)
        Me.pnCantPreparada.Name = "pnCantPreparada"
        Me.pnCantPreparada.Size = New System.Drawing.Size(215, 44)
        Me.pnCantPreparada.TabIndex = 18027
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.Color.Black
        Me.Num_00.Ajusta_Alto_Boton = True
        Me.Num_00.Ajustar_Texto_Imagen = False
        Me.Num_00.AjustarDerechaPerderFoco = True
        Me.Num_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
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
        Me.Num_00.FocusSelect = True
        Me.Num_00.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.Num_00.Location = New System.Drawing.Point(74, 9)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Num_00.MaxLength = 4
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 0
        Me.Num_00.NumEnteros = 4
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
        Me.Num_00.Size = New System.Drawing.Size(54, 26)
        Me.Num_00.TabIndex = 18028
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.Text = "5.986"
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = True
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "5986"
        Me.Num_00.Value = 5986.0R
        Me.Num_00.VerCero = False
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(0, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 26)
        Me.Label2.TabIndex = 18027
        Me.Label2.Text = "Cantidad"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.Btn_02.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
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
        Me.Btn_02.Dibujar_Efecto_Hover = False
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Btn_02.EfectoHoverDefecto = True
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(40, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_02.Location = New System.Drawing.Point(0, 324)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(215, 30)
        Me.Btn_02.TabIndex = 18027
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_02.Text = "Actualizar línea"
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Green
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(215, 26)
        Me.Label1.TabIndex = 18026
        Me.Label1.Text = "Preparado Línea"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "CheckNo16x16.png")
        Me.imageList1.Images.SetKeyName(1, "CheckOk16x16.png")
        Me.imageList1.Images.SetKeyName(2, "wrench.png")
        '
        'frmSelecExpedicion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1094, 586)
        Me.Controls.Add(Me.pnMedio)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.pnInferior)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSelecExpedicion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Seleccionar pedido a preparar"
        Me.pnDetalle.ResumeLayout(False)
        CType(Me.GridDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridPedidos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnSuperior.ResumeLayout(False)
        Me.pnInferior.ResumeLayout(False)
        Me.pnMedio.ResumeLayout(False)
        Me.pnDetalleLinea.ResumeLayout(False)
        Me.pnNSeries.ResumeLayout(False)
        CType(Me.GridNSeries, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnMarcarDesMarcar.ResumeLayout(False)
        Me.pnCantPreparada.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnDetalle As System.Windows.Forms.Panel
    Friend WithEvents GridDetalle As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnTituloDetalle As System.Windows.Forms.Label
    Friend WithEvents GridPedidos As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents pnInferior As Panel
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnMedio As Panel
    Friend WithEvents pnCantPreparada As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents pnDetalleLinea As Panel
    Friend WithEvents GridNSeries As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label1 As Label
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents pnMarcarDesMarcar As Panel
    Friend WithEvents pnNSeries As Panel
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents imageList1 As ImageList
    Friend WithEvents Btn_05 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
