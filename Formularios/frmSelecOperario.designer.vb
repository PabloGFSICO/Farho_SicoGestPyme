<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSelecOperario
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelecOperario))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnCentral = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Lbl_06 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Lbl_05 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Lbl_04 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Lbl_03 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Lbl_02 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Lbl_01 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Lbl_00 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnBotoneraDer = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnTitulo = New System.Windows.Forms.Label()
        Me.pnCentral.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.pnBotoneraDer.SuspendLayout()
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
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 30)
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
        Me.Btn_00.ColorFuente = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_00.EfectoHoverDefecto = True
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageKey = "CheckOk16x16.png"
        Me.Btn_00.ImageList = Me.imageList1
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -10)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_00.Location = New System.Drawing.Point(3, 529)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(100, 144)
        Me.Btn_00.TabIndex = 5
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(43.60432!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(26, 93, 48, 17)
        Me.Btn_00.Text = "Salir"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "CheckNo16x16.png")
        Me.imageList1.Images.SetKeyName(1, "CheckOk16x16.png")
        '
        'pnCentral
        '
        Me.pnCentral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pnCentral.Controls.Add(Me.TableLayoutPanel1)
        Me.pnCentral.Controls.Add(Me.pnBotoneraDer)
        Me.pnCentral.Controls.Add(Me.pnTitulo)
        Me.pnCentral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnCentral.Location = New System.Drawing.Point(0, 0)
        Me.pnCentral.Name = "pnCentral"
        Me.pnCentral.Size = New System.Drawing.Size(1022, 766)
        Me.pnCentral.TabIndex = 18047
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.SystemColors.Control
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_06, 0, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_05, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_04, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_03, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_02, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_01, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Lbl_00, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 90)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 7
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(916, 676)
        Me.TableLayoutPanel1.TabIndex = 2
        '
        'Lbl_06
        '
        Me.Lbl_06.Ajustar_Texto_Imagen = False
        Me.Lbl_06.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_06.Aplicar_Borde3D = False
        Me.Lbl_06.AplicarDegradado = False
        Me.Lbl_06.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_06.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_06.BevelWidth = 1
        Me.Lbl_06.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_06.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_06.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_06.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_06.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_06.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_06.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_06.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Lbl_06.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_06.EspecialTecla = 0
        Me.Lbl_06.EspecialValor = Nothing
        Me.Lbl_06.EtiquetaEscalarPicture = False
        Me.Lbl_06.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_06.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_06.ForeColor = System.Drawing.Color.Black
        Me.Lbl_06.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_06.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_06.HabilitaCursorAbajo = True
        Me.Lbl_06.HabilitaCursorArriba = True
        Me.Lbl_06.HabilitaEnter = True
        Me.Lbl_06.HabilitaTab = False
        Me.Lbl_06.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_06.Location = New System.Drawing.Point(4, 577)
        Me.Lbl_06.Mascara = ""
        Me.Lbl_06.Multilinea = True
        Me.Lbl_06.Name = "Lbl_06"
        Me.Lbl_06.Orden = Nothing
        Me.Lbl_06.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_06.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_06.Size = New System.Drawing.Size(908, 98)
        Me.Lbl_06.TabIndex = 15263
        Me.Lbl_06.Tag1 = Nothing
        Me.Lbl_06.TagObject = Nothing
        Me.Lbl_06.TagObjectSize = Nothing
        Me.Lbl_06.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Lbl_06.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_06.Texto = "MEDICO"
        Me.Lbl_06.TextoToolTip = ""
        Me.Lbl_06.UsarToolTip = False
        Me.Lbl_06.VerCero = False
        '
        'Lbl_05
        '
        Me.Lbl_05.Ajustar_Texto_Imagen = False
        Me.Lbl_05.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_05.Aplicar_Borde3D = False
        Me.Lbl_05.AplicarDegradado = False
        Me.Lbl_05.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_05.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_05.BevelWidth = 1
        Me.Lbl_05.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_05.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_05.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_05.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_05.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_05.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_05.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_05.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_05.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Lbl_05.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_05.EspecialTecla = 0
        Me.Lbl_05.EspecialValor = Nothing
        Me.Lbl_05.EtiquetaEscalarPicture = False
        Me.Lbl_05.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_05.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_05.ForeColor = System.Drawing.Color.Black
        Me.Lbl_05.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_05.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_05.HabilitaCursorAbajo = True
        Me.Lbl_05.HabilitaCursorArriba = True
        Me.Lbl_05.HabilitaEnter = True
        Me.Lbl_05.HabilitaTab = False
        Me.Lbl_05.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_05.Location = New System.Drawing.Point(4, 481)
        Me.Lbl_05.Mascara = ""
        Me.Lbl_05.Multilinea = True
        Me.Lbl_05.Name = "Lbl_05"
        Me.Lbl_05.Orden = Nothing
        Me.Lbl_05.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_05.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_05.Size = New System.Drawing.Size(908, 95)
        Me.Lbl_05.TabIndex = 15262
        Me.Lbl_05.Tag1 = Nothing
        Me.Lbl_05.TagObject = Nothing
        Me.Lbl_05.TagObjectSize = Nothing
        Me.Lbl_05.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Lbl_05.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_05.Texto = "MEDICO"
        Me.Lbl_05.TextoToolTip = ""
        Me.Lbl_05.UsarToolTip = False
        Me.Lbl_05.VerCero = False
        '
        'Lbl_04
        '
        Me.Lbl_04.Ajustar_Texto_Imagen = False
        Me.Lbl_04.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_04.Aplicar_Borde3D = False
        Me.Lbl_04.AplicarDegradado = False
        Me.Lbl_04.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_04.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_04.BevelWidth = 1
        Me.Lbl_04.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_04.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_04.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_04.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_04.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_04.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_04.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_04.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Lbl_04.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_04.EspecialTecla = 0
        Me.Lbl_04.EspecialValor = Nothing
        Me.Lbl_04.EtiquetaEscalarPicture = False
        Me.Lbl_04.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_04.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_04.ForeColor = System.Drawing.Color.Black
        Me.Lbl_04.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_04.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_04.HabilitaCursorAbajo = True
        Me.Lbl_04.HabilitaCursorArriba = True
        Me.Lbl_04.HabilitaEnter = True
        Me.Lbl_04.HabilitaTab = False
        Me.Lbl_04.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_04.Location = New System.Drawing.Point(4, 385)
        Me.Lbl_04.Mascara = ""
        Me.Lbl_04.Multilinea = True
        Me.Lbl_04.Name = "Lbl_04"
        Me.Lbl_04.Orden = Nothing
        Me.Lbl_04.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_04.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_04.Size = New System.Drawing.Size(908, 95)
        Me.Lbl_04.TabIndex = 15261
        Me.Lbl_04.Tag1 = Nothing
        Me.Lbl_04.TagObject = Nothing
        Me.Lbl_04.TagObjectSize = Nothing
        Me.Lbl_04.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Lbl_04.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_04.Texto = "MEDICO"
        Me.Lbl_04.TextoToolTip = ""
        Me.Lbl_04.UsarToolTip = False
        Me.Lbl_04.VerCero = False
        '
        'Lbl_03
        '
        Me.Lbl_03.Ajustar_Texto_Imagen = False
        Me.Lbl_03.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_03.Aplicar_Borde3D = False
        Me.Lbl_03.AplicarDegradado = False
        Me.Lbl_03.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_03.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_03.BevelWidth = 1
        Me.Lbl_03.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_03.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_03.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_03.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_03.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_03.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_03.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_03.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_03.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Lbl_03.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_03.EspecialTecla = 0
        Me.Lbl_03.EspecialValor = Nothing
        Me.Lbl_03.EtiquetaEscalarPicture = False
        Me.Lbl_03.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_03.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_03.ForeColor = System.Drawing.Color.Black
        Me.Lbl_03.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_03.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_03.HabilitaCursorAbajo = True
        Me.Lbl_03.HabilitaCursorArriba = True
        Me.Lbl_03.HabilitaEnter = True
        Me.Lbl_03.HabilitaTab = False
        Me.Lbl_03.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_03.Location = New System.Drawing.Point(4, 289)
        Me.Lbl_03.Mascara = ""
        Me.Lbl_03.Multilinea = True
        Me.Lbl_03.Name = "Lbl_03"
        Me.Lbl_03.Orden = Nothing
        Me.Lbl_03.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_03.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_03.Size = New System.Drawing.Size(908, 95)
        Me.Lbl_03.TabIndex = 15260
        Me.Lbl_03.Tag1 = Nothing
        Me.Lbl_03.TagObject = Nothing
        Me.Lbl_03.TagObjectSize = Nothing
        Me.Lbl_03.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Lbl_03.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_03.Texto = "MEDICO"
        Me.Lbl_03.TextoToolTip = ""
        Me.Lbl_03.UsarToolTip = False
        Me.Lbl_03.VerCero = False
        '
        'Lbl_02
        '
        Me.Lbl_02.Ajustar_Texto_Imagen = False
        Me.Lbl_02.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_02.Aplicar_Borde3D = False
        Me.Lbl_02.AplicarDegradado = False
        Me.Lbl_02.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_02.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_02.BevelWidth = 1
        Me.Lbl_02.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_02.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_02.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_02.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_02.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_02.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_02.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_02.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Lbl_02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_02.EspecialTecla = 0
        Me.Lbl_02.EspecialValor = Nothing
        Me.Lbl_02.EtiquetaEscalarPicture = False
        Me.Lbl_02.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_02.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_02.ForeColor = System.Drawing.Color.Black
        Me.Lbl_02.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_02.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_02.HabilitaCursorAbajo = True
        Me.Lbl_02.HabilitaCursorArriba = True
        Me.Lbl_02.HabilitaEnter = True
        Me.Lbl_02.HabilitaTab = False
        Me.Lbl_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_02.Location = New System.Drawing.Point(4, 193)
        Me.Lbl_02.Mascara = ""
        Me.Lbl_02.Multilinea = True
        Me.Lbl_02.Name = "Lbl_02"
        Me.Lbl_02.Orden = Nothing
        Me.Lbl_02.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_02.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_02.Size = New System.Drawing.Size(908, 95)
        Me.Lbl_02.TabIndex = 15259
        Me.Lbl_02.Tag1 = Nothing
        Me.Lbl_02.TagObject = Nothing
        Me.Lbl_02.TagObjectSize = Nothing
        Me.Lbl_02.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Lbl_02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_02.Texto = "MEDICO"
        Me.Lbl_02.TextoToolTip = ""
        Me.Lbl_02.UsarToolTip = False
        Me.Lbl_02.VerCero = False
        '
        'Lbl_01
        '
        Me.Lbl_01.Ajustar_Texto_Imagen = False
        Me.Lbl_01.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_01.Aplicar_Borde3D = False
        Me.Lbl_01.AplicarDegradado = False
        Me.Lbl_01.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_01.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_01.BevelWidth = 1
        Me.Lbl_01.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_01.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_01.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_01.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_01.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_01.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Lbl_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_01.EspecialTecla = 0
        Me.Lbl_01.EspecialValor = Nothing
        Me.Lbl_01.EtiquetaEscalarPicture = False
        Me.Lbl_01.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_01.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_01.ForeColor = System.Drawing.Color.Black
        Me.Lbl_01.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_01.HabilitaCursorAbajo = True
        Me.Lbl_01.HabilitaCursorArriba = True
        Me.Lbl_01.HabilitaEnter = True
        Me.Lbl_01.HabilitaTab = False
        Me.Lbl_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_01.Location = New System.Drawing.Point(4, 97)
        Me.Lbl_01.Mascara = ""
        Me.Lbl_01.Multilinea = True
        Me.Lbl_01.Name = "Lbl_01"
        Me.Lbl_01.Orden = Nothing
        Me.Lbl_01.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_01.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_01.Size = New System.Drawing.Size(908, 95)
        Me.Lbl_01.TabIndex = 15258
        Me.Lbl_01.Tag1 = Nothing
        Me.Lbl_01.TagObject = Nothing
        Me.Lbl_01.TagObjectSize = Nothing
        Me.Lbl_01.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Lbl_01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_01.Texto = "MEDICO"
        Me.Lbl_01.TextoToolTip = ""
        Me.Lbl_01.UsarToolTip = False
        Me.Lbl_01.VerCero = False
        '
        'Lbl_00
        '
        Me.Lbl_00.Ajustar_Texto_Imagen = False
        Me.Lbl_00.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.Lbl_00.Aplicar_Borde3D = False
        Me.Lbl_00.AplicarDegradado = False
        Me.Lbl_00.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_00.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbl_00.BevelWidth = 1
        Me.Lbl_00.BorderColor = System.Drawing.SystemColors.Control
        Me.Lbl_00.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Lbl_00.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Lbl_00.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Lbl_00.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Lbl_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Lbl_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Lbl_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Lbl_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Lbl_00.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Lbl_00.EspecialTecla = 0
        Me.Lbl_00.EspecialValor = Nothing
        Me.Lbl_00.EtiquetaEscalarPicture = False
        Me.Lbl_00.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbl_00.Font3D_Color = System.Drawing.Color.White
        Me.Lbl_00.ForeColor = System.Drawing.Color.Black
        Me.Lbl_00.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Lbl_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Lbl_00.HabilitaCursorAbajo = True
        Me.Lbl_00.HabilitaCursorArriba = True
        Me.Lbl_00.HabilitaEnter = True
        Me.Lbl_00.HabilitaTab = False
        Me.Lbl_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbl_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Lbl_00.Location = New System.Drawing.Point(4, 1)
        Me.Lbl_00.Mascara = ""
        Me.Lbl_00.Multilinea = True
        Me.Lbl_00.Name = "Lbl_00"
        Me.Lbl_00.Orden = Nothing
        Me.Lbl_00.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Lbl_00.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Lbl_00.Size = New System.Drawing.Size(908, 95)
        Me.Lbl_00.TabIndex = 15257
        Me.Lbl_00.Tag1 = Nothing
        Me.Lbl_00.TagObject = Nothing
        Me.Lbl_00.TagObjectSize = Nothing
        Me.Lbl_00.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.Lbl_00.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lbl_00.Texto = "MEDICO"
        Me.Lbl_00.TextoToolTip = ""
        Me.Lbl_00.UsarToolTip = False
        Me.Lbl_00.VerCero = False
        '
        'pnBotoneraDer
        '
        Me.pnBotoneraDer.BackColor = System.Drawing.SystemColors.Control
        Me.pnBotoneraDer.ColumnCount = 1
        Me.pnBotoneraDer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnBotoneraDer.Controls.Add(Me.Btn_00, 0, 2)
        Me.pnBotoneraDer.Controls.Add(Me.Btn_02, 0, 1)
        Me.pnBotoneraDer.Controls.Add(Me.Btn_01, 0, 0)
        Me.pnBotoneraDer.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnBotoneraDer.Location = New System.Drawing.Point(916, 90)
        Me.pnBotoneraDer.Name = "pnBotoneraDer"
        Me.pnBotoneraDer.RowCount = 3
        Me.pnBotoneraDer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnBotoneraDer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnBotoneraDer.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150.0!))
        Me.pnBotoneraDer.Size = New System.Drawing.Size(106, 676)
        Me.pnBotoneraDer.TabIndex = 3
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
        Me.Btn_02.Dibujar_Efecto_Hover = True
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_02.EfectoHoverDefecto = True
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_02.Location = New System.Drawing.Point(3, 266)
        Me.Btn_02.MuestraFoco = True
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(100, 257)
        Me.Btn_02.TabIndex = 8
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 0!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(45, 141, 10, 0)
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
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
        Me.Btn_01.Dibujar_Efecto_Hover = True
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_01.EfectoHoverDefecto = True
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(3, 3)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(100, 257)
        Me.Btn_01.TabIndex = 7
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 0!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(45, 141, 10, 0)
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'pnTitulo
        '
        Me.pnTitulo.BackColor = System.Drawing.Color.Green
        Me.pnTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnTitulo.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTitulo.ForeColor = System.Drawing.Color.White
        Me.pnTitulo.Location = New System.Drawing.Point(0, 0)
        Me.pnTitulo.Name = "pnTitulo"
        Me.pnTitulo.Size = New System.Drawing.Size(1022, 90)
        Me.pnTitulo.TabIndex = 1
        Me.pnTitulo.Text = "IDENTIFICACIÓN"
        Me.pnTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmSelecOperario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1022, 766)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnCentral)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Moveable = False
        Me.Name = "frmSelecOperario"
        Me.QuitarBotonCerrar = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnCentral.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.pnBotoneraDer.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnCentral As Panel
    Friend WithEvents pnTitulo As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnBotoneraDer As TableLayoutPanel
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Lbl_05 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Lbl_04 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Lbl_03 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Lbl_02 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Lbl_01 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Lbl_00 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Lbl_06 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Private WithEvents imageList1 As ImageList
End Class
