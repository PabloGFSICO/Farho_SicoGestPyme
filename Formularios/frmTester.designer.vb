<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTester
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTester))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnCentral = New System.Windows.Forms.Panel()
        Me.TLAluminios = New System.Windows.Forms.TableLayoutPanel()
        Me.lbDesAluminio = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnAluminio = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbDesCarenado = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnCarenado = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.TLQuitar = New System.Windows.Forms.TableLayoutPanel()
        Me.lbNSerie = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbNTag = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCliente = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.TLBotonera = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnTitulo = New System.Windows.Forms.Label()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.txtLecturaCodBarras = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Btn_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnCentral.SuspendLayout()
        Me.TLAluminios.SuspendLayout()
        Me.TLQuitar.SuspendLayout()
        Me.TLBotonera.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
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
        Me.Btn_00.ColorFuente = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = False
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_00.EfectoHoverDefecto = True
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -20)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_00.Location = New System.Drawing.Point(4, 4)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(95, 111)
        Me.Btn_00.TabIndex = 5
        Me.Btn_00.TabStop = False
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_00.Text = "Atrás"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'pnCentral
        '
        Me.pnCentral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pnCentral.Controls.Add(Me.TLAluminios)
        Me.pnCentral.Controls.Add(Me.TLQuitar)
        Me.pnCentral.Controls.Add(Me.lbCliente)
        Me.pnCentral.Controls.Add(Me.TLBotonera)
        Me.pnCentral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnCentral.Location = New System.Drawing.Point(0, 89)
        Me.pnCentral.Name = "pnCentral"
        Me.pnCentral.Size = New System.Drawing.Size(1022, 677)
        Me.pnCentral.TabIndex = 18047
        '
        'TLAluminios
        '
        Me.TLAluminios.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TLAluminios.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TLAluminios.ColumnCount = 2
        Me.TLAluminios.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLAluminios.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLAluminios.Controls.Add(Me.lbDesAluminio, 0, 1)
        Me.TLAluminios.Controls.Add(Me.pnAluminio, 0, 0)
        Me.TLAluminios.Controls.Add(Me.lbDesCarenado, 0, 1)
        Me.TLAluminios.Controls.Add(Me.pnCarenado, 1, 0)
        Me.TLAluminios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TLAluminios.Location = New System.Drawing.Point(0, 0)
        Me.TLAluminios.Name = "TLAluminios"
        Me.TLAluminios.RowCount = 2
        Me.TLAluminios.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TLAluminios.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.TLAluminios.Size = New System.Drawing.Size(1022, 385)
        Me.TLAluminios.TabIndex = 2
        '
        'lbDesAluminio
        '
        Me.lbDesAluminio.Ajustar_Texto_Imagen = False
        Me.lbDesAluminio.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbDesAluminio.Aplicar_Borde3D = False
        Me.lbDesAluminio.AplicarDegradado = False
        Me.lbDesAluminio.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbDesAluminio.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbDesAluminio.BevelWidth = 1
        Me.lbDesAluminio.BorderColor = System.Drawing.SystemColors.Control
        Me.lbDesAluminio.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbDesAluminio.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbDesAluminio.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbDesAluminio.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbDesAluminio.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbDesAluminio.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbDesAluminio.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbDesAluminio.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbDesAluminio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbDesAluminio.EspecialTecla = 0
        Me.lbDesAluminio.EspecialValor = Nothing
        Me.lbDesAluminio.EtiquetaEscalarPicture = False
        Me.lbDesAluminio.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDesAluminio.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbDesAluminio.Font3D_Color = System.Drawing.Color.White
        Me.lbDesAluminio.ForeColor = System.Drawing.Color.Gray
        Me.lbDesAluminio.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbDesAluminio.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbDesAluminio.HabilitaCursorAbajo = True
        Me.lbDesAluminio.HabilitaCursorArriba = True
        Me.lbDesAluminio.HabilitaEnter = True
        Me.lbDesAluminio.HabilitaTab = False
        Me.lbDesAluminio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbDesAluminio.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbDesAluminio.Location = New System.Drawing.Point(4, 154)
        Me.lbDesAluminio.Mascara = ""
        Me.lbDesAluminio.Multilinea = True
        Me.lbDesAluminio.Name = "lbDesAluminio"
        Me.lbDesAluminio.Orden = Nothing
        Me.lbDesAluminio.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbDesAluminio.Size = New System.Drawing.Size(503, 230)
        Me.lbDesAluminio.TabIndex = 15261
        Me.lbDesAluminio.Tag1 = Nothing
        Me.lbDesAluminio.TagObject = Nothing
        Me.lbDesAluminio.TagObjectSize = Nothing
        Me.lbDesAluminio.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbDesAluminio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbDesAluminio.Texto = "ESPERANDO..."
        Me.lbDesAluminio.TextoToolTip = ""
        Me.lbDesAluminio.UsarToolTip = False
        Me.lbDesAluminio.VerCero = False
        '
        'pnAluminio
        '
        Me.pnAluminio.Ajustar_Texto_Imagen = False
        Me.pnAluminio.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnAluminio.Aplicar_Borde3D = False
        Me.pnAluminio.AplicarDegradado = False
        Me.pnAluminio.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnAluminio.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnAluminio.BevelWidth = 0
        Me.pnAluminio.BorderColor = System.Drawing.Color.Silver
        Me.pnAluminio.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.pnAluminio.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.pnAluminio.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.pnAluminio.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.pnAluminio.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.pnAluminio.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.pnAluminio.Color_Degradado_Ini = System.Drawing.Color.White
        Me.pnAluminio.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pnAluminio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnAluminio.EspecialTecla = 0
        Me.pnAluminio.EspecialValor = Nothing
        Me.pnAluminio.EtiquetaEscalarPicture = False
        Me.pnAluminio.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnAluminio.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnAluminio.Font3D_Color = System.Drawing.Color.White
        Me.pnAluminio.ForeColor = System.Drawing.Color.Black
        Me.pnAluminio.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.pnAluminio.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.pnAluminio.HabilitaCursorAbajo = True
        Me.pnAluminio.HabilitaCursorArriba = True
        Me.pnAluminio.HabilitaEnter = True
        Me.pnAluminio.HabilitaTab = False
        Me.pnAluminio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnAluminio.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.pnAluminio.Location = New System.Drawing.Point(4, 1)
        Me.pnAluminio.Mascara = ""
        Me.pnAluminio.Multilinea = True
        Me.pnAluminio.Name = "pnAluminio"
        Me.pnAluminio.Orden = Nothing
        Me.pnAluminio.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.pnAluminio.Size = New System.Drawing.Size(503, 152)
        Me.pnAluminio.TabIndex = 15257
        Me.pnAluminio.Tag1 = Nothing
        Me.pnAluminio.TagObject = Nothing
        Me.pnAluminio.TagObjectSize = Nothing
        Me.pnAluminio.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.pnAluminio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pnAluminio.Texto = "ALUMINIO"
        Me.pnAluminio.TextoToolTip = ""
        Me.pnAluminio.UsarToolTip = False
        Me.pnAluminio.VerCero = False
        '
        'lbDesCarenado
        '
        Me.lbDesCarenado.Ajustar_Texto_Imagen = False
        Me.lbDesCarenado.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbDesCarenado.Aplicar_Borde3D = False
        Me.lbDesCarenado.AplicarDegradado = False
        Me.lbDesCarenado.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbDesCarenado.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbDesCarenado.BevelWidth = 0
        Me.lbDesCarenado.BorderColor = System.Drawing.Color.Red
        Me.lbDesCarenado.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbDesCarenado.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbDesCarenado.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbDesCarenado.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbDesCarenado.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbDesCarenado.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbDesCarenado.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbDesCarenado.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbDesCarenado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbDesCarenado.EspecialTecla = 0
        Me.lbDesCarenado.EspecialValor = Nothing
        Me.lbDesCarenado.EtiquetaEscalarPicture = False
        Me.lbDesCarenado.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDesCarenado.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbDesCarenado.Font3D_Color = System.Drawing.Color.White
        Me.lbDesCarenado.ForeColor = System.Drawing.Color.Gray
        Me.lbDesCarenado.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbDesCarenado.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbDesCarenado.HabilitaCursorAbajo = True
        Me.lbDesCarenado.HabilitaCursorArriba = True
        Me.lbDesCarenado.HabilitaEnter = True
        Me.lbDesCarenado.HabilitaTab = False
        Me.lbDesCarenado.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbDesCarenado.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbDesCarenado.Location = New System.Drawing.Point(514, 154)
        Me.lbDesCarenado.Mascara = ""
        Me.lbDesCarenado.Multilinea = True
        Me.lbDesCarenado.Name = "lbDesCarenado"
        Me.lbDesCarenado.Orden = Nothing
        Me.lbDesCarenado.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbDesCarenado.Size = New System.Drawing.Size(504, 230)
        Me.lbDesCarenado.TabIndex = 15259
        Me.lbDesCarenado.Tag1 = Nothing
        Me.lbDesCarenado.TagObject = Nothing
        Me.lbDesCarenado.TagObjectSize = Nothing
        Me.lbDesCarenado.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbDesCarenado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbDesCarenado.Texto = "ESPERANDO..."
        Me.lbDesCarenado.TextoToolTip = ""
        Me.lbDesCarenado.UsarToolTip = False
        Me.lbDesCarenado.VerCero = False
        '
        'pnCarenado
        '
        Me.pnCarenado.Ajustar_Texto_Imagen = False
        Me.pnCarenado.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnCarenado.Aplicar_Borde3D = False
        Me.pnCarenado.AplicarDegradado = False
        Me.pnCarenado.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnCarenado.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnCarenado.BevelWidth = 0
        Me.pnCarenado.BorderColor = System.Drawing.Color.Silver
        Me.pnCarenado.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.pnCarenado.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.pnCarenado.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.pnCarenado.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.pnCarenado.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.pnCarenado.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.pnCarenado.Color_Degradado_Ini = System.Drawing.Color.White
        Me.pnCarenado.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pnCarenado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnCarenado.EspecialTecla = 0
        Me.pnCarenado.EspecialValor = Nothing
        Me.pnCarenado.EtiquetaEscalarPicture = False
        Me.pnCarenado.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnCarenado.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnCarenado.Font3D_Color = System.Drawing.Color.White
        Me.pnCarenado.ForeColor = System.Drawing.Color.Black
        Me.pnCarenado.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.pnCarenado.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.pnCarenado.HabilitaCursorAbajo = True
        Me.pnCarenado.HabilitaCursorArriba = True
        Me.pnCarenado.HabilitaEnter = True
        Me.pnCarenado.HabilitaTab = False
        Me.pnCarenado.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnCarenado.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.pnCarenado.Location = New System.Drawing.Point(514, 1)
        Me.pnCarenado.Mascara = ""
        Me.pnCarenado.Multilinea = True
        Me.pnCarenado.Name = "pnCarenado"
        Me.pnCarenado.Orden = Nothing
        Me.pnCarenado.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.pnCarenado.Size = New System.Drawing.Size(504, 152)
        Me.pnCarenado.TabIndex = 15260
        Me.pnCarenado.Tag1 = Nothing
        Me.pnCarenado.TagObject = Nothing
        Me.pnCarenado.TagObjectSize = Nothing
        Me.pnCarenado.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.pnCarenado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pnCarenado.Texto = "CARENADO (sin RFID)"
        Me.pnCarenado.TextoToolTip = ""
        Me.pnCarenado.UsarToolTip = False
        Me.pnCarenado.VerCero = False
        '
        'TLQuitar
        '
        Me.TLQuitar.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TLQuitar.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TLQuitar.ColumnCount = 2
        Me.TLQuitar.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLQuitar.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLQuitar.Controls.Add(Me.lbNSerie, 1, 0)
        Me.TLQuitar.Controls.Add(Me.lbNTag, 0, 0)
        Me.TLQuitar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TLQuitar.Location = New System.Drawing.Point(0, 385)
        Me.TLQuitar.Name = "TLQuitar"
        Me.TLQuitar.RowCount = 1
        Me.TLQuitar.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLQuitar.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82.0!))
        Me.TLQuitar.Size = New System.Drawing.Size(1022, 83)
        Me.TLQuitar.TabIndex = 15260
        '
        'lbNSerie
        '
        Me.lbNSerie.Ajustar_Texto_Imagen = False
        Me.lbNSerie.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbNSerie.Aplicar_Borde3D = False
        Me.lbNSerie.AplicarDegradado = False
        Me.lbNSerie.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNSerie.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNSerie.BevelWidth = 1
        Me.lbNSerie.BorderColor = System.Drawing.SystemColors.Control
        Me.lbNSerie.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNSerie.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNSerie.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNSerie.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNSerie.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNSerie.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNSerie.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNSerie.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbNSerie.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbNSerie.EspecialTecla = 0
        Me.lbNSerie.EspecialValor = Nothing
        Me.lbNSerie.EtiquetaEscalarPicture = False
        Me.lbNSerie.Font = New System.Drawing.Font("Verdana", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNSerie.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNSerie.Font3D_Color = System.Drawing.Color.White
        Me.lbNSerie.ForeColor = System.Drawing.Color.Green
        Me.lbNSerie.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNSerie.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNSerie.HabilitaCursorAbajo = True
        Me.lbNSerie.HabilitaCursorArriba = True
        Me.lbNSerie.HabilitaEnter = True
        Me.lbNSerie.HabilitaTab = False
        Me.lbNSerie.Image = CType(resources.GetObject("lbNSerie.Image"), System.Drawing.Image)
        Me.lbNSerie.ImagenAjustesLocalizacion = New System.Drawing.Point(-140, 0)
        Me.lbNSerie.Location = New System.Drawing.Point(514, 1)
        Me.lbNSerie.Mascara = ""
        Me.lbNSerie.Multilinea = True
        Me.lbNSerie.Name = "lbNSerie"
        Me.lbNSerie.Orden = Nothing
        Me.lbNSerie.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNSerie.Size = New System.Drawing.Size(504, 81)
        Me.lbNSerie.TabIndex = 15263
        Me.lbNSerie.Tag1 = Nothing
        Me.lbNSerie.TagObject = Nothing
        Me.lbNSerie.TagObjectSize = Nothing
        Me.lbNSerie.TamanoImagen = New System.Drawing.Size(32, 32)
        Me.lbNSerie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbNSerie.Texto = "FRHC00000000000"
        Me.lbNSerie.TextoToolTip = ""
        Me.lbNSerie.UsarToolTip = False
        Me.lbNSerie.VerCero = False
        '
        'lbNTag
        '
        Me.lbNTag.Ajustar_Texto_Imagen = False
        Me.lbNTag.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbNTag.Aplicar_Borde3D = False
        Me.lbNTag.AplicarDegradado = False
        Me.lbNTag.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNTag.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNTag.BevelWidth = 1
        Me.lbNTag.BorderColor = System.Drawing.SystemColors.Control
        Me.lbNTag.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNTag.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNTag.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNTag.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNTag.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbNTag.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbNTag.EspecialTecla = 0
        Me.lbNTag.EspecialValor = Nothing
        Me.lbNTag.EtiquetaEscalarPicture = False
        Me.lbNTag.Font = New System.Drawing.Font("Verdana", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNTag.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNTag.Font3D_Color = System.Drawing.Color.White
        Me.lbNTag.ForeColor = System.Drawing.Color.Green
        Me.lbNTag.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNTag.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNTag.HabilitaCursorAbajo = True
        Me.lbNTag.HabilitaCursorArriba = True
        Me.lbNTag.HabilitaEnter = True
        Me.lbNTag.HabilitaTab = False
        Me.lbNTag.Image = CType(resources.GetObject("lbNTag.Image"), System.Drawing.Image)
        Me.lbNTag.ImagenAjustesLocalizacion = New System.Drawing.Point(-50, 0)
        Me.lbNTag.Location = New System.Drawing.Point(4, 1)
        Me.lbNTag.Mascara = ""
        Me.lbNTag.Multilinea = True
        Me.lbNTag.Name = "lbNTag"
        Me.lbNTag.Orden = Nothing
        Me.lbNTag.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNTag.Size = New System.Drawing.Size(503, 81)
        Me.lbNTag.TabIndex = 15262
        Me.lbNTag.Tag1 = Nothing
        Me.lbNTag.TagObject = Nothing
        Me.lbNTag.TagObjectSize = Nothing
        Me.lbNTag.TamanoImagen = New System.Drawing.Size(32, 32)
        Me.lbNTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbNTag.Texto = "000"
        Me.lbNTag.TextoToolTip = ""
        Me.lbNTag.UsarToolTip = False
        Me.lbNTag.VerCero = False
        '
        'lbCliente
        '
        Me.lbCliente.Ajustar_Texto_Imagen = False
        Me.lbCliente.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCliente.Aplicar_Borde3D = False
        Me.lbCliente.AplicarDegradado = False
        Me.lbCliente.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCliente.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCliente.BevelWidth = 0
        Me.lbCliente.BorderColor = System.Drawing.Color.Silver
        Me.lbCliente.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCliente.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCliente.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCliente.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCliente.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCliente.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCliente.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCliente.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbCliente.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lbCliente.EspecialTecla = 0
        Me.lbCliente.EspecialValor = Nothing
        Me.lbCliente.EtiquetaEscalarPicture = False
        Me.lbCliente.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCliente.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCliente.Font3D_Color = System.Drawing.Color.White
        Me.lbCliente.ForeColor = System.Drawing.Color.Green
        Me.lbCliente.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCliente.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCliente.HabilitaCursorAbajo = True
        Me.lbCliente.HabilitaCursorArriba = True
        Me.lbCliente.HabilitaEnter = True
        Me.lbCliente.HabilitaTab = False
        Me.lbCliente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCliente.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCliente.Location = New System.Drawing.Point(0, 468)
        Me.lbCliente.Mascara = ""
        Me.lbCliente.Multilinea = True
        Me.lbCliente.Name = "lbCliente"
        Me.lbCliente.Orden = Nothing
        Me.lbCliente.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCliente.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbCliente.Size = New System.Drawing.Size(1022, 90)
        Me.lbCliente.TabIndex = 15258
        Me.lbCliente.Tag1 = Nothing
        Me.lbCliente.TagObject = Nothing
        Me.lbCliente.TagObjectSize = Nothing
        Me.lbCliente.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCliente.Texto = "INDUSTRIAS CALEFACTARIAS DEL PRINCIPADO"
        Me.lbCliente.TextoToolTip = ""
        Me.lbCliente.UsarToolTip = False
        Me.lbCliente.VerCero = False
        '
        'TLBotonera
        '
        Me.TLBotonera.BackColor = System.Drawing.SystemColors.Control
        Me.TLBotonera.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TLBotonera.ColumnCount = 4
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TLBotonera.Controls.Add(Me.Btn_04, 0, 0)
        Me.TLBotonera.Controls.Add(Me.Btn_00, 0, 0)
        Me.TLBotonera.Controls.Add(Me.Btn_01, 3, 0)
        Me.TLBotonera.Controls.Add(Me.Btn_02, 2, 0)
        Me.TLBotonera.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TLBotonera.Location = New System.Drawing.Point(0, 558)
        Me.TLBotonera.Name = "TLBotonera"
        Me.TLBotonera.RowCount = 1
        Me.TLBotonera.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLBotonera.Size = New System.Drawing.Size(1022, 119)
        Me.TLBotonera.TabIndex = 15261
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(30, 0)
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
        Me.Btn_04.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_04.ColorFuente = System.Drawing.Color.Black
        Me.Btn_04.Control_Foco = Nothing
        Me.Btn_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_04.Dibujar_Efecto_Hover = False
        Me.Btn_04.Dibujar_Efecto_Presionado = True
        Me.Btn_04.DibujarBorde = True
        Me.Btn_04.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_04.EfectoHoverDefecto = True
        Me.Btn_04.EfectoPresionadoDefecto = True
        Me.Btn_04.EspecialTecla = 0
        Me.Btn_04.EspecialValor = Nothing
        Me.Btn_04.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_04.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.HabilitaCursorAbajo = True
        Me.Btn_04.HabilitaCursorArriba = True
        Me.Btn_04.HabilitaEnter = True
        Me.Btn_04.HabilitaTab = True
        Me.Btn_04.Image = CType(resources.GetObject("Btn_04.Image"), System.Drawing.Image)
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(-100, 0)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_04.Location = New System.Drawing.Point(106, 4)
        Me.Btn_04.MuestraFoco = False
        Me.Btn_04.Multilinea = True
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(299, 111)
        Me.Btn_04.TabIndex = 9
        Me.Btn_04.TabStop = False
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_04.Text = "ÚLTIMOS TEST OK"
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_04.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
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
        Me.Btn_01.Color_Solido = System.Drawing.Color.Green
        Me.Btn_01.ColorFuente = System.Drawing.Color.White
        Me.Btn_01.Control_Foco = Nothing
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = False
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_01.EfectoHoverDefecto = True
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(-50, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(718, 4)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(300, 111)
        Me.Btn_01.TabIndex = 7
        Me.Btn_01.TabStop = False
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(243.5791!, 36.18896!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(26, 37, 248, 36)
        Me.Btn_01.Text = "ACEPTAR TEST"
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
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
        Me.Btn_02.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btn_02.ColorFuente = System.Drawing.Color.White
        Me.Btn_02.Control_Foco = Nothing
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = False
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_02.EfectoHoverDefecto = True
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(-50, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_02.Location = New System.Drawing.Point(412, 4)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(299, 111)
        Me.Btn_02.TabIndex = 8
        Me.Btn_02.TabStop = False
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(268.5224!, 36.18896!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(13, 37, 273, 36)
        Me.Btn_02.Text = "RECHAZAR TEST"
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'pnTitulo
        '
        Me.pnTitulo.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnTitulo.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTitulo.ForeColor = System.Drawing.Color.White
        Me.pnTitulo.Location = New System.Drawing.Point(108, 0)
        Me.pnTitulo.Name = "pnTitulo"
        Me.pnTitulo.Size = New System.Drawing.Size(678, 89)
        Me.pnTitulo.TabIndex = 1
        Me.pnTitulo.Text = "TESTER"
        Me.pnTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.txtLecturaCodBarras)
        Me.pnSuperior.Controls.Add(Me.pnTitulo)
        Me.pnSuperior.Controls.Add(Me.Btn_05)
        Me.pnSuperior.Controls.Add(Me.Btn_03)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(1022, 89)
        Me.pnSuperior.TabIndex = 15262
        '
        'txtLecturaCodBarras
        '
        Me.txtLecturaCodBarras.A_Mayusculas = False
        Me.txtLecturaCodBarras.A_Minusculas = False
        Me.txtLecturaCodBarras.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.txtLecturaCodBarras.AdmitirBlancos = True
        Me.txtLecturaCodBarras.AdmitirLetras = True
        Me.txtLecturaCodBarras.AdmitirNumeros = True
        Me.txtLecturaCodBarras.Ajusta_Alto_Boton = True
        Me.txtLecturaCodBarras.Ajustar_Texto_Imagen = False
        Me.txtLecturaCodBarras.AjustarAnchoCajaSinBoton = True
        Me.txtLecturaCodBarras.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.txtLecturaCodBarras.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.txtLecturaCodBarras.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.txtLecturaCodBarras.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.txtLecturaCodBarras.BackColorTexto = System.Drawing.Color.White
        Me.txtLecturaCodBarras.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.txtLecturaCodBarras.BevelWidth_Boton = 2
        Me.txtLecturaCodBarras.BotonBusqueda = False
        Me.txtLecturaCodBarras.BotonEscalarPicture = False
        Me.txtLecturaCodBarras.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.txtLecturaCodBarras.BotonHeight = 18
        Me.txtLecturaCodBarras.BotonPicture = Nothing
        Me.txtLecturaCodBarras.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.txtLecturaCodBarras.BotonSeparacion = 2
        Me.txtLecturaCodBarras.BotonSiempreVisible = False
        Me.txtLecturaCodBarras.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.txtLecturaCodBarras.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.txtLecturaCodBarras.CambioSentidoDegradado = 0
        Me.txtLecturaCodBarras.CaracterRellenar = ""
        Me.txtLecturaCodBarras.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.txtLecturaCodBarras.CaretaAlto = 13
        Me.txtLecturaCodBarras.CaretaAncho = 5
        Me.txtLecturaCodBarras.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.txtLecturaCodBarras.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.txtLecturaCodBarras.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.txtLecturaCodBarras.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtLecturaCodBarras.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.txtLecturaCodBarras.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.txtLecturaCodBarras.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.txtLecturaCodBarras.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.txtLecturaCodBarras.Color_Solido = System.Drawing.SystemColors.Control
        Me.txtLecturaCodBarras.Control_Foco_Boton = Nothing
        Me.txtLecturaCodBarras.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.txtLecturaCodBarras.Control_Foco_Texto = Nothing
        Me.txtLecturaCodBarras.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.txtLecturaCodBarras.Cursor = System.Windows.Forms.Cursors.Default
        Me.txtLecturaCodBarras.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.txtLecturaCodBarras.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.txtLecturaCodBarras.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.txtLecturaCodBarras.Dibujar_Efecto_Hover_Boton = True
        Me.txtLecturaCodBarras.Dibujar_Efecto_Presionado_Boton = True
        Me.txtLecturaCodBarras.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.txtLecturaCodBarras.EfectoHoverDefecto = True
        Me.txtLecturaCodBarras.EfectoPresionadoDefecto = True
        Me.txtLecturaCodBarras.EOLTab = False
        Me.txtLecturaCodBarras.EspecialTecla = 0
        Me.txtLecturaCodBarras.EspecialValor = ""
        Me.txtLecturaCodBarras.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.txtLecturaCodBarras.FocusSelect = False
        Me.txtLecturaCodBarras.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLecturaCodBarras.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.txtLecturaCodBarras.Font3D_Color = System.Drawing.Color.White
        Me.txtLecturaCodBarras.ForeColorTexto = System.Drawing.Color.Black
        Me.txtLecturaCodBarras.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.txtLecturaCodBarras.HabilitaCursorAbajo = True
        Me.txtLecturaCodBarras.HabilitaCursorArriba = True
        Me.txtLecturaCodBarras.HabilitaEnter = True
        Me.txtLecturaCodBarras.HabilitaTab = True
        Me.txtLecturaCodBarras.HeightAutoajuste = False
        Me.txtLecturaCodBarras.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.txtLecturaCodBarras.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.txtLecturaCodBarras.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.txtLecturaCodBarras.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.txtLecturaCodBarras.Insert = False
        Me.txtLecturaCodBarras.Location = New System.Drawing.Point(284, 3)
        Me.txtLecturaCodBarras.MargenTexto = New System.Drawing.Size(1, 1)
        Me.txtLecturaCodBarras.MaxLength = 100
        Me.txtLecturaCodBarras.MaxLengthAutoAjuste = False
        Me.txtLecturaCodBarras.MuestraFoco_Boton = True
        Me.txtLecturaCodBarras.Multilinea_Boton = False
        Me.txtLecturaCodBarras.Name = "txtLecturaCodBarras"
        Me.txtLecturaCodBarras.Obligatorio = True
        Me.txtLecturaCodBarras.Parent = Nothing
        Me.txtLecturaCodBarras.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtLecturaCodBarras.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.txtLecturaCodBarras.ReadOnly = False
        Me.txtLecturaCodBarras.RellenarConCaracteres = False
        Me.txtLecturaCodBarras.RellenarPorDelante = False
        Me.txtLecturaCodBarras.SelectionLenght_Texto = 0
        Me.txtLecturaCodBarras.SelectionStart_Texto = 0
        Me.txtLecturaCodBarras.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.txtLecturaCodBarras.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.txtLecturaCodBarras.SinFiltro = True
        Me.txtLecturaCodBarras.Size = New System.Drawing.Size(463, 21)
        Me.txtLecturaCodBarras.TabIndex = 18048
        Me.txtLecturaCodBarras.TablaCaracteres = "0123456789."
        Me.txtLecturaCodBarras.Tag1 = "Nombre"
        Me.txtLecturaCodBarras.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.txtLecturaCodBarras.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.txtLecturaCodBarras.Texto_Boton = "..."
        Me.txtLecturaCodBarras.Texto_Enabled = True
        Me.txtLecturaCodBarras.TextoToolTip = ""
        Me.txtLecturaCodBarras.TextoToolTipBoton = ""
        Me.txtLecturaCodBarras.UsarToolTip = False
        Me.txtLecturaCodBarras.UsarToolTipBoton = False
        Me.txtLecturaCodBarras.UtilizarTablaCaracteres = True
        Me.txtLecturaCodBarras.VacioValorPorDefecto = Nothing
        '
        'Btn_05
        '
        Me.Btn_05.Ajustar_Texto_Imagen = False
        Me.Btn_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
        Me.Btn_05.BCargando = False
        Me.Btn_05.BevelWidth = 0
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
        Me.Btn_05.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btn_05.ColorFuente = System.Drawing.Color.White
        Me.Btn_05.Control_Foco = Nothing
        Me.Btn_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Dibujar_Efecto_Hover = False
        Me.Btn_05.Dibujar_Efecto_Presionado = True
        Me.Btn_05.DibujarBorde = True
        Me.Btn_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_05.EfectoHoverDefecto = True
        Me.Btn_05.EfectoPresionadoDefecto = False
        Me.Btn_05.EspecialTecla = 0
        Me.Btn_05.EspecialValor = Nothing
        Me.Btn_05.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_05.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.HabilitaCursorAbajo = True
        Me.Btn_05.HabilitaCursorArriba = True
        Me.Btn_05.HabilitaEnter = True
        Me.Btn_05.HabilitaTab = True
        Me.Btn_05.Image = CType(resources.GetObject("Btn_05.Image"), System.Drawing.Image)
        Me.Btn_05.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_05.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_05.Location = New System.Drawing.Point(0, 0)
        Me.Btn_05.MuestraFoco = False
        Me.Btn_05.Multilinea = True
        Me.Btn_05.Name = "Btn_05"
        Me.Btn_05.Orden = Nothing
        Me.Btn_05.OutlookBar_AlineacionDerecha = False
        Me.Btn_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_05.Size = New System.Drawing.Size(108, 89)
        Me.Btn_05.TabIndex = 15263
        Me.Btn_05.TabStop = False
        Me.Btn_05.Tag1 = Nothing
        Me.Btn_05.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_05.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_05.Text = "Vaciar buffer"
        Me.Btn_05.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_05.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_05.Texto2 = ""
        Me.Btn_05.TextoArribaAbajo = False
        Me.Btn_05.UseVisualStyleBackColor = False
        '
        'Btn_03
        '
        Me.Btn_03.Ajustar_Texto_Imagen = False
        Me.Btn_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
        Me.Btn_03.BCargando = False
        Me.Btn_03.BevelWidth = 0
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
        Me.Btn_03.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_03.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btn_03.ColorFuente = System.Drawing.Color.Yellow
        Me.Btn_03.Control_Foco = Nothing
        Me.Btn_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Dibujar_Efecto_Hover = False
        Me.Btn_03.Dibujar_Efecto_Presionado = True
        Me.Btn_03.DibujarBorde = True
        Me.Btn_03.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_03.EfectoHoverDefecto = True
        Me.Btn_03.EfectoPresionadoDefecto = False
        Me.Btn_03.EspecialTecla = 0
        Me.Btn_03.EspecialValor = Nothing
        Me.Btn_03.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_03.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.HabilitaCursorAbajo = True
        Me.Btn_03.HabilitaCursorArriba = True
        Me.Btn_03.HabilitaEnter = True
        Me.Btn_03.HabilitaTab = True
        Me.Btn_03.Image = CType(resources.GetObject("Btn_03.Image"), System.Drawing.Image)
        Me.Btn_03.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_03.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_03.Location = New System.Drawing.Point(786, 0)
        Me.Btn_03.MuestraFoco = False
        Me.Btn_03.Multilinea = True
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(236, 89)
        Me.Btn_03.TabIndex = 15262
        Me.Btn_03.TabStop = False
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_03.Text = "Lecturas ignoradas"
        Me.Btn_03.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_03.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        Me.Btn_03.Visible = False
        '
        'frmTester
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1022, 766)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnCentral)
        Me.Controls.Add(Me.pnSuperior)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Moveable = False
        Me.Name = "frmTester"
        Me.QuitarBotonCerrar = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnCentral.ResumeLayout(False)
        Me.TLAluminios.ResumeLayout(False)
        Me.TLQuitar.ResumeLayout(False)
        Me.TLBotonera.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnCentral As Panel
    Friend WithEvents pnTitulo As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents TLAluminios As TableLayoutPanel
    Friend WithEvents lbDesCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents pnAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbDesAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents pnCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCliente As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents TLQuitar As TableLayoutPanel
    Friend WithEvents lbNSerie As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNTag As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents TLBotonera As TableLayoutPanel
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents txtLecturaCodBarras As SicontrolesWindowsNET.Texto.SicoText
End Class
