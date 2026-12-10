<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIVAS_anteriores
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmIVAS_anteriores))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BtnGrid_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.NumG_01 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.NumG_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.SV = New System.Windows.Forms.VScrollBar()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.BotoneraG = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.FecG_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.FocoGrid = New System.Windows.Forms.ListBox()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.lblCodIva = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lblPais = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.AlfG_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.lblCabecera = New System.Windows.Forms.Label()
        Me.Alfg_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnl = New SicontrolesWindowsNET.Texto.SicoPanelSicoText(Me.components)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BotoneraG.SuspendLayout()
        Me.oBar.SuspendLayout()
        Me.Alfg_01.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.ForeColor = System.Drawing.Color.Green
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ShowAlways = True
        '
        'BtnGrid_00
        '
        Me.BtnGrid_00.Ajustar_Texto_Imagen = False
        Me.BtnGrid_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_00.BCargando = False
        Me.BtnGrid_00.BevelWidth = 1
        Me.BtnGrid_00.BotonEscalarPicture = False
        Me.BtnGrid_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_00.CambioSentidoDegradado = 0
        Me.BtnGrid_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_00.Check_Checked = False
        Me.BtnGrid_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_00.Check_Usar = False
        Me.BtnGrid_00.CheckState = False
        Me.BtnGrid_00.CheckState_Color = False
        Me.BtnGrid_00.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_00.CheckState_Usar = False
        Me.BtnGrid_00.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_00.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_00.Control_Foco = Nothing
        Me.BtnGrid_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_00.Dibujar_Efecto_Hover = True
        Me.BtnGrid_00.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_00.DibujarBorde = False
        Me.BtnGrid_00.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_00.EfectoHoverDefecto = False
        Me.BtnGrid_00.EfectoPresionadoDefecto = True
        Me.BtnGrid_00.EspecialTecla = 0
        Me.BtnGrid_00.EspecialValor = Nothing
        Me.BtnGrid_00.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_00.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_00.HabilitaCursorAbajo = True
        Me.BtnGrid_00.HabilitaCursorArriba = True
        Me.BtnGrid_00.HabilitaEnter = True
        Me.BtnGrid_00.HabilitaTab = True
        Me.BtnGrid_00.Image = CType(resources.GetObject("BtnGrid_00.Image"), System.Drawing.Image)
        Me.BtnGrid_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_00.Location = New System.Drawing.Point(1, 1)
        Me.BtnGrid_00.MuestraFoco = True
        Me.BtnGrid_00.Multilinea = False
        Me.BtnGrid_00.Name = "BtnGrid_00"
        Me.BtnGrid_00.Orden = Nothing
        Me.BtnGrid_00.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_00.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_00.TabIndex = 10011
        Me.BtnGrid_00.Tag1 = Nothing
        Me.BtnGrid_00.TamCajaEnter = New System.Drawing.SizeF(38.25602!, 13.66406!)
        Me.BtnGrid_00.TamCajaEnterRc = New System.Drawing.Rectangle(-2, 4, 43, 13)
        Me.BtnGrid_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_00.Texto2 = ""
        Me.BtnGrid_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_00, "Primera línea")
        Me.BtnGrid_00.UseVisualStyleBackColor = False
        '
        'BtnGrid_06
        '
        Me.BtnGrid_06.Ajustar_Texto_Imagen = False
        Me.BtnGrid_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_06.BCargando = False
        Me.BtnGrid_06.BevelWidth = 1
        Me.BtnGrid_06.BotonEscalarPicture = False
        Me.BtnGrid_06.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_06.CambioSentidoDegradado = 0
        Me.BtnGrid_06.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_06.Check_Checked = False
        Me.BtnGrid_06.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_06.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_06.Check_Usar = False
        Me.BtnGrid_06.CheckState = False
        Me.BtnGrid_06.CheckState_Color = False
        Me.BtnGrid_06.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_06.CheckState_Usar = False
        Me.BtnGrid_06.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_06.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_06.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_06.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_06.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_06.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_06.Control_Foco = Nothing
        Me.BtnGrid_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_06.Dibujar_Efecto_Hover = True
        Me.BtnGrid_06.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_06.DibujarBorde = False
        Me.BtnGrid_06.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_06.EfectoHoverDefecto = False
        Me.BtnGrid_06.EfectoPresionadoDefecto = True
        Me.BtnGrid_06.EspecialTecla = 0
        Me.BtnGrid_06.EspecialValor = Nothing
        Me.BtnGrid_06.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_06.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_06.HabilitaCursorAbajo = True
        Me.BtnGrid_06.HabilitaCursorArriba = True
        Me.BtnGrid_06.HabilitaEnter = True
        Me.BtnGrid_06.HabilitaTab = True
        Me.BtnGrid_06.Image = CType(resources.GetObject("BtnGrid_06.Image"), System.Drawing.Image)
        Me.BtnGrid_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_06.Location = New System.Drawing.Point(199, 1)
        Me.BtnGrid_06.MuestraFoco = True
        Me.BtnGrid_06.Multilinea = False
        Me.BtnGrid_06.Name = "BtnGrid_06"
        Me.BtnGrid_06.Orden = Nothing
        Me.BtnGrid_06.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_06.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_06.TabIndex = 10025
        Me.BtnGrid_06.Tag1 = Nothing
        Me.BtnGrid_06.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGrid_06.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGrid_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_06.Texto2 = ""
        Me.BtnGrid_06.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_06, "Grabar línea")
        Me.BtnGrid_06.UseVisualStyleBackColor = False
        '
        'BtnGrid_01
        '
        Me.BtnGrid_01.Ajustar_Texto_Imagen = False
        Me.BtnGrid_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_01.BCargando = False
        Me.BtnGrid_01.BevelWidth = 1
        Me.BtnGrid_01.BotonEscalarPicture = False
        Me.BtnGrid_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_01.CambioSentidoDegradado = 0
        Me.BtnGrid_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_01.Check_Checked = False
        Me.BtnGrid_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_01.Check_Usar = False
        Me.BtnGrid_01.CheckState = False
        Me.BtnGrid_01.CheckState_Color = False
        Me.BtnGrid_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_01.CheckState_Usar = False
        Me.BtnGrid_01.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_01.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_01.Control_Foco = Nothing
        Me.BtnGrid_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_01.Dibujar_Efecto_Hover = True
        Me.BtnGrid_01.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_01.DibujarBorde = False
        Me.BtnGrid_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_01.EfectoHoverDefecto = False
        Me.BtnGrid_01.EfectoPresionadoDefecto = True
        Me.BtnGrid_01.EspecialTecla = 0
        Me.BtnGrid_01.EspecialValor = Nothing
        Me.BtnGrid_01.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_01.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_01.HabilitaCursorAbajo = True
        Me.BtnGrid_01.HabilitaCursorArriba = True
        Me.BtnGrid_01.HabilitaEnter = True
        Me.BtnGrid_01.HabilitaTab = True
        Me.BtnGrid_01.Image = CType(resources.GetObject("BtnGrid_01.Image"), System.Drawing.Image)
        Me.BtnGrid_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_01.Location = New System.Drawing.Point(34, 1)
        Me.BtnGrid_01.MuestraFoco = True
        Me.BtnGrid_01.Multilinea = False
        Me.BtnGrid_01.Name = "BtnGrid_01"
        Me.BtnGrid_01.Orden = Nothing
        Me.BtnGrid_01.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_01.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_01.TabIndex = 10022
        Me.BtnGrid_01.Tag1 = Nothing
        Me.BtnGrid_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGrid_01.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGrid_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_01.Texto2 = ""
        Me.BtnGrid_01.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_01, "Ultima línea")
        Me.BtnGrid_01.UseVisualStyleBackColor = False
        '
        'BtnGrid_04
        '
        Me.BtnGrid_04.Ajustar_Texto_Imagen = False
        Me.BtnGrid_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_04.BCargando = False
        Me.BtnGrid_04.BevelWidth = 1
        Me.BtnGrid_04.BotonEscalarPicture = False
        Me.BtnGrid_04.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_04.CambioSentidoDegradado = 0
        Me.BtnGrid_04.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_04.Check_Checked = False
        Me.BtnGrid_04.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_04.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_04.Check_Usar = False
        Me.BtnGrid_04.CheckState = False
        Me.BtnGrid_04.CheckState_Color = False
        Me.BtnGrid_04.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_04.CheckState_Usar = False
        Me.BtnGrid_04.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_04.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_04.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_04.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_04.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_04.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_04.Control_Foco = Nothing
        Me.BtnGrid_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_04.Dibujar_Efecto_Hover = True
        Me.BtnGrid_04.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_04.DibujarBorde = False
        Me.BtnGrid_04.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_04.EfectoHoverDefecto = False
        Me.BtnGrid_04.EfectoPresionadoDefecto = True
        Me.BtnGrid_04.EspecialTecla = 0
        Me.BtnGrid_04.EspecialValor = Nothing
        Me.BtnGrid_04.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_04.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_04.HabilitaCursorAbajo = True
        Me.BtnGrid_04.HabilitaCursorArriba = True
        Me.BtnGrid_04.HabilitaEnter = True
        Me.BtnGrid_04.HabilitaTab = True
        Me.BtnGrid_04.Image = CType(resources.GetObject("BtnGrid_04.Image"), System.Drawing.Image)
        Me.BtnGrid_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_04.Location = New System.Drawing.Point(133, 1)
        Me.BtnGrid_04.MuestraFoco = True
        Me.BtnGrid_04.Multilinea = False
        Me.BtnGrid_04.Name = "BtnGrid_04"
        Me.BtnGrid_04.Orden = Nothing
        Me.BtnGrid_04.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_04.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_04.TabIndex = 10023
        Me.BtnGrid_04.Tag1 = Nothing
        Me.BtnGrid_04.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGrid_04.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGrid_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_04.Texto2 = ""
        Me.BtnGrid_04.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_04, "Insertar línea")
        Me.BtnGrid_04.UseVisualStyleBackColor = False
        Me.BtnGrid_04.Visible = False
        '
        'BtnGrid_05
        '
        Me.BtnGrid_05.Ajustar_Texto_Imagen = False
        Me.BtnGrid_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_05.BCargando = False
        Me.BtnGrid_05.BevelWidth = 1
        Me.BtnGrid_05.BotonEscalarPicture = False
        Me.BtnGrid_05.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_05.CambioSentidoDegradado = 0
        Me.BtnGrid_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_05.Check_Checked = False
        Me.BtnGrid_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_05.Check_Usar = False
        Me.BtnGrid_05.CheckState = False
        Me.BtnGrid_05.CheckState_Color = False
        Me.BtnGrid_05.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_05.CheckState_Usar = False
        Me.BtnGrid_05.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_05.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_05.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_05.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_05.Control_Foco = Nothing
        Me.BtnGrid_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_05.Dibujar_Efecto_Hover = True
        Me.BtnGrid_05.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_05.DibujarBorde = False
        Me.BtnGrid_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_05.EfectoHoverDefecto = False
        Me.BtnGrid_05.EfectoPresionadoDefecto = True
        Me.BtnGrid_05.EspecialTecla = 0
        Me.BtnGrid_05.EspecialValor = Nothing
        Me.BtnGrid_05.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_05.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_05.HabilitaCursorAbajo = True
        Me.BtnGrid_05.HabilitaCursorArriba = True
        Me.BtnGrid_05.HabilitaEnter = True
        Me.BtnGrid_05.HabilitaTab = True
        Me.BtnGrid_05.Image = CType(resources.GetObject("BtnGrid_05.Image"), System.Drawing.Image)
        Me.BtnGrid_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_05.Location = New System.Drawing.Point(166, 1)
        Me.BtnGrid_05.MuestraFoco = True
        Me.BtnGrid_05.Multilinea = False
        Me.BtnGrid_05.Name = "BtnGrid_05"
        Me.BtnGrid_05.Orden = Nothing
        Me.BtnGrid_05.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_05.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_05.TabIndex = 10024
        Me.BtnGrid_05.Tag1 = Nothing
        Me.BtnGrid_05.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGrid_05.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGrid_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_05.Texto2 = ""
        Me.BtnGrid_05.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_05, "Eliminar línea")
        Me.BtnGrid_05.UseVisualStyleBackColor = False
        '
        'BtnGrid_03
        '
        Me.BtnGrid_03.Ajustar_Texto_Imagen = False
        Me.BtnGrid_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_03.BCargando = False
        Me.BtnGrid_03.BevelWidth = 1
        Me.BtnGrid_03.BotonEscalarPicture = False
        Me.BtnGrid_03.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_03.CambioSentidoDegradado = 0
        Me.BtnGrid_03.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_03.Check_Checked = False
        Me.BtnGrid_03.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_03.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_03.Check_Usar = False
        Me.BtnGrid_03.CheckState = False
        Me.BtnGrid_03.CheckState_Color = False
        Me.BtnGrid_03.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_03.CheckState_Usar = False
        Me.BtnGrid_03.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_03.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_03.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_03.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_03.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_03.Control_Foco = Nothing
        Me.BtnGrid_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_03.Dibujar_Efecto_Hover = True
        Me.BtnGrid_03.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_03.DibujarBorde = False
        Me.BtnGrid_03.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_03.EfectoHoverDefecto = False
        Me.BtnGrid_03.EfectoPresionadoDefecto = True
        Me.BtnGrid_03.EspecialTecla = 0
        Me.BtnGrid_03.EspecialValor = Nothing
        Me.BtnGrid_03.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_03.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_03.HabilitaCursorAbajo = True
        Me.BtnGrid_03.HabilitaCursorArriba = True
        Me.BtnGrid_03.HabilitaEnter = True
        Me.BtnGrid_03.HabilitaTab = True
        Me.BtnGrid_03.Image = CType(resources.GetObject("BtnGrid_03.Image"), System.Drawing.Image)
        Me.BtnGrid_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_03.Location = New System.Drawing.Point(100, 1)
        Me.BtnGrid_03.MuestraFoco = True
        Me.BtnGrid_03.Multilinea = False
        Me.BtnGrid_03.Name = "BtnGrid_03"
        Me.BtnGrid_03.Orden = Nothing
        Me.BtnGrid_03.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_03.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_03.TabIndex = 1003
        Me.BtnGrid_03.Tag1 = Nothing
        Me.BtnGrid_03.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGrid_03.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGrid_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_03.Texto2 = ""
        Me.BtnGrid_03.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_03, "Línea anterior")
        Me.BtnGrid_03.UseVisualStyleBackColor = False
        '
        'BtnGrid_02
        '
        Me.BtnGrid_02.Ajustar_Texto_Imagen = False
        Me.BtnGrid_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGrid_02.BCargando = False
        Me.BtnGrid_02.BevelWidth = 1
        Me.BtnGrid_02.BotonEscalarPicture = False
        Me.BtnGrid_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGrid_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGrid_02.CambioSentidoDegradado = 0
        Me.BtnGrid_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGrid_02.Check_Checked = False
        Me.BtnGrid_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGrid_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGrid_02.Check_Usar = False
        Me.BtnGrid_02.CheckState = False
        Me.BtnGrid_02.CheckState_Color = False
        Me.BtnGrid_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.BtnGrid_02.CheckState_Usar = False
        Me.BtnGrid_02.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGrid_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGrid_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGrid_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.BtnGrid_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.BtnGrid_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGrid_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGrid_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGrid_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGrid_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGrid_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGrid_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGrid_02.ColorFuente = System.Drawing.Color.Black
        Me.BtnGrid_02.Control_Foco = Nothing
        Me.BtnGrid_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGrid_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGrid_02.Dibujar_Efecto_Hover = True
        Me.BtnGrid_02.Dibujar_Efecto_Presionado = True
        Me.BtnGrid_02.DibujarBorde = False
        Me.BtnGrid_02.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_02.EfectoHoverDefecto = False
        Me.BtnGrid_02.EfectoPresionadoDefecto = True
        Me.BtnGrid_02.EspecialTecla = 0
        Me.BtnGrid_02.EspecialValor = Nothing
        Me.BtnGrid_02.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGrid_02.Font3D_Color = System.Drawing.Color.White
        Me.BtnGrid_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGrid_02.HabilitaCursorAbajo = True
        Me.BtnGrid_02.HabilitaCursorArriba = True
        Me.BtnGrid_02.HabilitaEnter = True
        Me.BtnGrid_02.HabilitaTab = True
        Me.BtnGrid_02.Image = CType(resources.GetObject("BtnGrid_02.Image"), System.Drawing.Image)
        Me.BtnGrid_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGrid_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGrid_02.Location = New System.Drawing.Point(67, 1)
        Me.BtnGrid_02.MuestraFoco = True
        Me.BtnGrid_02.Multilinea = False
        Me.BtnGrid_02.Name = "BtnGrid_02"
        Me.BtnGrid_02.Orden = Nothing
        Me.BtnGrid_02.OutlookBar_AlineacionDerecha = False
        Me.BtnGrid_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGrid_02.Size = New System.Drawing.Size(33, 26)
        Me.BtnGrid_02.TabIndex = 1004
        Me.BtnGrid_02.Tag1 = Nothing
        Me.BtnGrid_02.TamCajaEnter = New System.Drawing.SizeF(43.92789!, 13.66406!)
        Me.BtnGrid_02.TamCajaEnterRc = New System.Drawing.Rectangle(-7, 7, 48, 13)
        Me.BtnGrid_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGrid_02.Texto2 = ""
        Me.BtnGrid_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGrid_02, "Línea siguiente")
        Me.BtnGrid_02.UseVisualStyleBackColor = False
        '
        'NumG_01
        '
        Me.NumG_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.NumG_01.Ajusta_Alto_Boton = True
        Me.NumG_01.Ajustar_Texto_Imagen = False
        Me.NumG_01.AjustarDerechaPerderFoco = True
        Me.NumG_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.NumG_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.NumG_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.NumG_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.NumG_01.BackColorTexto = System.Drawing.Color.White
        Me.NumG_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.NumG_01.BevelWidth_Boton = 1
        Me.NumG_01.BotonBusqueda = False
        Me.NumG_01.BotonEscalarPicture = False
        Me.NumG_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.NumG_01.BotonHeight = 35
        Me.NumG_01.BotonPicture = Nothing
        Me.NumG_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.NumG_01.BotonSeparacion = 2
        Me.NumG_01.BotonSiempreVisible = False
        Me.NumG_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.NumG_01.BotonWidth = 25
        Me.NumG_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.NumG_01.CambioSentidoDegradado = 0
        Me.NumG_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.NumG_01.CaretaAlto = 13
        Me.NumG_01.CaretaAncho = 5
        Me.NumG_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.NumG_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.NumG_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.NumG_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.NumG_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.NumG_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.NumG_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.NumG_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.NumG_01.Color_Solido = System.Drawing.Color.White
        Me.NumG_01.Control_Foco_Boton = Nothing
        Me.NumG_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.NumG_01.Control_Foco_Texto = Nothing
        Me.NumG_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.NumG_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.NumG_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.NumG_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.NumG_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.NumG_01.Dibujar_Efecto_Hover_Boton = True
        Me.NumG_01.Dibujar_Efecto_Presionado_Boton = True
        Me.NumG_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.NumG_01.EfectoHoverDefecto = True
        Me.NumG_01.EfectoPresionadoDefecto = True
        Me.NumG_01.EOLTab = False
        Me.NumG_01.EspecialTecla = 0
        Me.NumG_01.EspecialValor = Nothing
        Me.NumG_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.NumG_01.FocusSelect = True
        Me.NumG_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumG_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.NumG_01.Font3D_Color = System.Drawing.Color.White
        Me.NumG_01.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.NumG_01.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.NumG_01.HabilitaCursorAbajo = False
        Me.NumG_01.HabilitaCursorArriba = True
        Me.NumG_01.HabilitaEnter = True
        Me.NumG_01.HabilitaTab = False
        Me.NumG_01.HeightAutoajuste = False
        Me.NumG_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.NumG_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.NumG_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.NumG_01.Insert = False
        Me.NumG_01.Location = New System.Drawing.Point(48, 219)
        Me.NumG_01.MargenTexto = New System.Drawing.Size(3, 0)
        Me.NumG_01.MaxLength = 5
        Me.NumG_01.MaxLengthAutoAjuste = False
        Me.NumG_01.MuestraFoco_Boton = True
        Me.NumG_01.Multilinea_Boton = False
        Me.NumG_01.Name = "NumG_01"
        Me.NumG_01.NumDecimales = 0
        Me.NumG_01.NumEnteros = 5
        Me.NumG_01.Obligatorio = False
        Me.NumG_01.Parent = Nothing
        Me.NumG_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.NumG_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.NumG_01.ReadOnly = False
        Me.NumG_01.SelectionLenght_Texto = 0
        Me.NumG_01.SelectionStart_Texto = 0
        Me.NumG_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.NumG_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.NumG_01.SepDecimales = ","
        Me.NumG_01.SepMiles = "."
        Me.NumG_01.Size = New System.Drawing.Size(26, 21)
        Me.NumG_01.TabIndex = 1
        Me.NumG_01.Tag1 = Nothing
        Me.NumG_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_01.Texto_Boton = "..."
        Me.NumG_01.Texto_Enabled = True
        Me.NumG_01.VacioValorPorDefecto = Nothing
        Me.NumG_01.ValorDecimal = "0"
        Me.NumG_01.Value = 0R
        Me.NumG_01.VerCero = False
        '
        'NumG_00
        '
        Me.NumG_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.NumG_00.Ajusta_Alto_Boton = True
        Me.NumG_00.Ajustar_Texto_Imagen = False
        Me.NumG_00.AjustarDerechaPerderFoco = True
        Me.NumG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.NumG_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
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
        Me.NumG_00.EspecialTecla = 27
        Me.NumG_00.EspecialValor = "F"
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
        Me.NumG_00.Location = New System.Drawing.Point(16, 218)
        Me.NumG_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.NumG_00.MaxLength = 5
        Me.NumG_00.MaxLengthAutoAjuste = False
        Me.NumG_00.MuestraFoco_Boton = True
        Me.NumG_00.Multilinea_Boton = False
        Me.NumG_00.Name = "NumG_00"
        Me.NumG_00.NumDecimales = 0
        Me.NumG_00.NumEnteros = 5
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
        Me.NumG_00.Size = New System.Drawing.Size(26, 21)
        Me.NumG_00.TabIndex = 0
        Me.NumG_00.Tag1 = Nothing
        Me.NumG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.NumG_00.Texto_Boton = "..."
        Me.NumG_00.Texto_Enabled = True
        Me.NumG_00.VacioValorPorDefecto = Nothing
        Me.NumG_00.ValorDecimal = "0"
        Me.NumG_00.Value = 0R
        Me.NumG_00.VerCero = False
        '
        'SV
        '
        Me.SV.Location = New System.Drawing.Point(244, 123)
        Me.SV.Name = "SV"
        Me.SV.Size = New System.Drawing.Size(14, 90)
        Me.SV.TabIndex = 1017
        '
        'Grid
        '
        Me.Grid.AutoResize = True
        Me.Grid.AutoSearchDelay = 2.0R
        Me.Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Grid.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid.Location = New System.Drawing.Point(20, 123)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionByRow
        Me.Grid.Size = New System.Drawing.Size(215, 90)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 1016
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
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
        Me.BotoneraG.Controls.Add(Me.BtnGrid_06)
        Me.BotoneraG.Controls.Add(Me.BtnGrid_05)
        Me.BotoneraG.Controls.Add(Me.BtnGrid_04)
        Me.BotoneraG.Controls.Add(Me.BtnGrid_03)
        Me.BotoneraG.Controls.Add(Me.BtnGrid_02)
        Me.BotoneraG.Controls.Add(Me.BtnGrid_01)
        Me.BotoneraG.Controls.Add(Me.BtnGrid_00)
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
        Me.BotoneraG.Location = New System.Drawing.Point(7, 243)
        Me.BotoneraG.Multilinea = False
        Me.BotoneraG.Name = "BotoneraG"
        Me.BotoneraG.Padding = New System.Windows.Forms.Padding(1)
        Me.BotoneraG.Personalizado = Nothing
        Me.BotoneraG.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BotoneraG.SimilForm = False
        Me.BotoneraG.Size = New System.Drawing.Size(233, 28)
        Me.BotoneraG.StreechImagen = False
        Me.BotoneraG.TabIndex = 15066
        Me.BotoneraG.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.BotoneraG.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraG.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.BotoneraG.Texto = ""
        Me.BotoneraG.Texto_SimilForm = ""
        Me.BotoneraG.Timer_Activo = False
        Me.BotoneraG.Timer_Tiempo = 500
        Me.BotoneraG.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00}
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
        Me.oBar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.oBar.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.oBar.Dibujar_Efecto_Hover = False
        Me.oBar.Dibujar_Efecto_Presionado = True
        Me.oBar.DibujarBorde = False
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
        Me.oBar.MuestraFoco = False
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
        Me.oBar.Size = New System.Drawing.Size(453, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 15067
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
        Me.btnOpciones_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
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
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(368, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_00.TabIndex = 15069
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_00.Text = "&Fin"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'FecG_00
        '
        Me.FecG_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.FecG_00.Ajusta_Alto_Boton = True
        Me.FecG_00.Ajustar_Texto_Imagen = False
        Me.FecG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.FecG_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.FecG_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.FecG_00.BackColorTexto = System.Drawing.Color.White
        Me.FecG_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.FecG_00.BevelWidth_Boton = 1
        Me.FecG_00.BorrarSiIncorrecta = False
        Me.FecG_00.BotonBusqueda = False
        Me.FecG_00.BotonEscalarPicture = False
        Me.FecG_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.FecG_00.BotonHeight = 35
        Me.FecG_00.BotonPicture = Nothing
        Me.FecG_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.FecG_00.BotonSeparacion = 2
        Me.FecG_00.BotonSiempreVisible = False
        Me.FecG_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.FecG_00.BotonWidth = 25
        Me.FecG_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.FecG_00.CambioSentidoDegradado = 0
        Me.FecG_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.FecG_00.CaretaAlto = 13
        Me.FecG_00.CaretaAncho = 5
        Me.FecG_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.FecG_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.FecG_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.FecG_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.FecG_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.FecG_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.FecG_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.FecG_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.FecG_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.FecG_00.Control_Foco_Boton = Nothing
        Me.FecG_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.FecG_00.Control_Foco_Texto = Nothing
        Me.FecG_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.FecG_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.FecG_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.FecG_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.FecG_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.FecG_00.Dibujar_Efecto_Hover_Boton = True
        Me.FecG_00.Dibujar_Efecto_Presionado_Boton = True
        Me.FecG_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.FecG_00.EfectoHoverDefecto = True
        Me.FecG_00.EfectoPresionadoDefecto = True
        Me.FecG_00.EOLTab = False
        Me.FecG_00.EspecialTecla = 0
        Me.FecG_00.EspecialValor = Nothing
        Me.FecG_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.FecG_00.FocusSelect = True
        Me.FecG_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FecG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.FecG_00.Font3D_Color = System.Drawing.Color.White
        Me.FecG_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.FecG_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.FecG_00.FormatoFecha = "dd/MM/yyyy"
        Me.FecG_00.HabilitaCursorAbajo = False
        Me.FecG_00.HabilitaCursorArriba = True
        Me.FecG_00.HabilitaEnter = True
        Me.FecG_00.HabilitaTab = True
        Me.FecG_00.HeightAutoajuste = False
        Me.FecG_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.FecG_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.FecG_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.FecG_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.FecG_00.Insert = True
        Me.FecG_00.Location = New System.Drawing.Point(81, 220)
        Me.FecG_00.MargenTexto = New System.Drawing.Size(0, 0)
        Me.FecG_00.MaxLength = 10
        Me.FecG_00.MaxLengthAutoAjuste = False
        Me.FecG_00.MuestraFoco_Boton = True
        Me.FecG_00.Multilinea_Boton = False
        Me.FecG_00.Name = "FecG_00"
        Me.FecG_00.Obligatorio = False
        Me.FecG_00.Parent = Nothing
        Me.FecG_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.FecG_00.PermitirCalendario = False
        Me.FecG_00.PosicionCalendario = SicontrolesWindowsNET.Texto.SicoFecha.eTipoPosicion.Derecha
        Me.FecG_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.FecG_00.PromptChar_SiempreVisible = True
        Me.FecG_00.ReadOnly = False
        Me.FecG_00.RellenarSiVacio = False
        Me.FecG_00.SelectionLenght_Texto = 0
        Me.FecG_00.SelectionStart_Texto = 0
        Me.FecG_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.FecG_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.FecG_00.SeparadorFecha = "/"
        Me.FecG_00.Size = New System.Drawing.Size(78, 21)
        Me.FecG_00.TabIndex = 2
        Me.FecG_00.Tag1 = Nothing
        Me.FecG_00.Text = "/  /"
        Me.FecG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.FecG_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.FecG_00.Texto_Boton = "..."
        Me.FecG_00.Texto_Enabled = True
        Me.FecG_00.UsarImagenPorDefecto = False
        Me.FecG_00.VacioValorPorDefecto = Nothing
        '
        'FocoGrid
        '
        Me.FocoGrid.BackColor = System.Drawing.SystemColors.Control
        Me.FocoGrid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoGrid.FormattingEnabled = True
        Me.FocoGrid.Location = New System.Drawing.Point(257, 222)
        Me.FocoGrid.Name = "FocoGrid"
        Me.FocoGrid.Size = New System.Drawing.Size(58, 17)
        Me.FocoGrid.TabIndex = 5
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "clock.png")
        Me.imageList1.Images.SetKeyName(1, "check.png")
        Me.imageList1.Images.SetKeyName(2, "delete.png")
        '
        'lblCodIva
        '
        Me.lblCodIva.Ajustar_Texto_Imagen = False
        Me.lblCodIva.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lblCodIva.Aplicar_Borde3D = False
        Me.lblCodIva.AplicarDegradado = False
        Me.lblCodIva.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lblCodIva.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lblCodIva.BevelWidth = 1
        Me.lblCodIva.BorderColor = System.Drawing.Color.Black
        Me.lblCodIva.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lblCodIva.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lblCodIva.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lblCodIva.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lblCodIva.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lblCodIva.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lblCodIva.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lblCodIva.Color_Solido = System.Drawing.SystemColors.Control
        Me.lblCodIva.EspecialTecla = 0
        Me.lblCodIva.EspecialValor = Nothing
        Me.lblCodIva.EtiquetaEscalarPicture = False
        Me.lblCodIva.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodIva.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lblCodIva.Font3D_Color = System.Drawing.Color.White
        Me.lblCodIva.ForeColor = System.Drawing.Color.Blue
        Me.lblCodIva.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lblCodIva.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lblCodIva.HabilitaCursorAbajo = True
        Me.lblCodIva.HabilitaCursorArriba = True
        Me.lblCodIva.HabilitaEnter = True
        Me.lblCodIva.HabilitaTab = False
        Me.lblCodIva.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lblCodIva.Location = New System.Drawing.Point(17, 36)
        Me.lblCodIva.Mascara = ""
        Me.lblCodIva.Multilinea = False
        Me.lblCodIva.Name = "lblCodIva"
        Me.lblCodIva.Orden = Nothing
        Me.lblCodIva.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lblCodIva.Size = New System.Drawing.Size(472, 24)
        Me.lblCodIva.TabIndex = 15068
        Me.lblCodIva.Tag1 = Nothing
        Me.lblCodIva.TagObject = Nothing
        Me.lblCodIva.TagObjectSize = Nothing
        Me.lblCodIva.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lblCodIva.Texto = "Codigo Iva: 01"
        Me.lblCodIva.TextoToolTip = ""
        Me.lblCodIva.UsarToolTip = False
        Me.lblCodIva.VerCero = False
        '
        'lblPais
        '
        Me.lblPais.Ajustar_Texto_Imagen = False
        Me.lblPais.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lblPais.Aplicar_Borde3D = False
        Me.lblPais.AplicarDegradado = False
        Me.lblPais.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lblPais.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lblPais.BevelWidth = 1
        Me.lblPais.BorderColor = System.Drawing.Color.Black
        Me.lblPais.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lblPais.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lblPais.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lblPais.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lblPais.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lblPais.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lblPais.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lblPais.Color_Solido = System.Drawing.SystemColors.Control
        Me.lblPais.EspecialTecla = 0
        Me.lblPais.EspecialValor = Nothing
        Me.lblPais.EtiquetaEscalarPicture = False
        Me.lblPais.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPais.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lblPais.Font3D_Color = System.Drawing.Color.White
        Me.lblPais.ForeColor = System.Drawing.Color.Blue
        Me.lblPais.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lblPais.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lblPais.HabilitaCursorAbajo = True
        Me.lblPais.HabilitaCursorArriba = True
        Me.lblPais.HabilitaEnter = True
        Me.lblPais.HabilitaTab = False
        Me.lblPais.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lblPais.Location = New System.Drawing.Point(17, 62)
        Me.lblPais.Mascara = ""
        Me.lblPais.Multilinea = False
        Me.lblPais.Name = "lblPais"
        Me.lblPais.Orden = Nothing
        Me.lblPais.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lblPais.Size = New System.Drawing.Size(472, 24)
        Me.lblPais.TabIndex = 15069
        Me.lblPais.Tag1 = Nothing
        Me.lblPais.TagObject = Nothing
        Me.lblPais.TagObjectSize = Nothing
        Me.lblPais.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lblPais.Texto = "ES- ESPAÑA"
        Me.lblPais.TextoToolTip = ""
        Me.lblPais.UsarToolTip = False
        Me.lblPais.VerCero = False
        '
        'AlfG_00
        '
        Me.AlfG_00.A_Mayusculas = False
        Me.AlfG_00.A_Minusculas = False
        Me.AlfG_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.AlfG_00.AdmitirBlancos = False
        Me.AlfG_00.AdmitirLetras = True
        Me.AlfG_00.AdmitirNumeros = False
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
        Me.AlfG_00.EspecialTecla = 0
        Me.AlfG_00.EspecialValor = ""
        Me.AlfG_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfG_00.FocusSelect = True
        Me.AlfG_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.AlfG_00.Font3D_Color = System.Drawing.Color.White
        Me.AlfG_00.ForeColorTexto = System.Drawing.Color.Black
        Me.AlfG_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.AlfG_00.HabilitaCursorAbajo = False
        Me.AlfG_00.HabilitaCursorArriba = True
        Me.AlfG_00.HabilitaEnter = True
        Me.AlfG_00.HabilitaTab = False
        Me.AlfG_00.HeightAutoajuste = False
        Me.AlfG_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.AlfG_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.AlfG_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.AlfG_00.Insert = False
        Me.AlfG_00.Location = New System.Drawing.Point(165, 219)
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
        Me.AlfG_00.Size = New System.Drawing.Size(51, 20)
        Me.AlfG_00.TabIndex = 3
        Me.AlfG_00.TablaCaracteres = ""
        Me.AlfG_00.Tag1 = ""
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
        'lblCabecera
        '
        Me.lblCabecera.BackColor = System.Drawing.Color.Silver
        Me.lblCabecera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblCabecera.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.lblCabecera.ForeColor = System.Drawing.Color.Black
        Me.lblCabecera.Location = New System.Drawing.Point(122, 98)
        Me.lblCabecera.Name = "lblCabecera"
        Me.lblCabecera.Size = New System.Drawing.Size(120, 26)
        Me.lblCabecera.TabIndex = 18101
        Me.lblCabecera.Text = "Cod. Contabilidad"
        Me.lblCabecera.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Alfg_01
        '
        Me.Alfg_01.A_Mayusculas = False
        Me.Alfg_01.A_Minusculas = False
        Me.Alfg_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alfg_01.AdmitirBlancos = False
        Me.Alfg_01.AdmitirLetras = True
        Me.Alfg_01.AdmitirNumeros = False
        Me.Alfg_01.Ajusta_Alto_Boton = True
        Me.Alfg_01.Ajustar_Texto_Imagen = False
        Me.Alfg_01.AjustarAnchoCajaSinBoton = True
        Me.Alfg_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alfg_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alfg_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alfg_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alfg_01.BackColorTexto = System.Drawing.Color.White
        Me.Alfg_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alfg_01.BevelWidth_Boton = 2
        Me.Alfg_01.BotonBusqueda = True
        Me.Alfg_01.BotonEscalarPicture = False
        Me.Alfg_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alfg_01.BotonHeight = 18
        Me.Alfg_01.BotonPicture = CType(resources.GetObject("Alfg_01.BotonPicture"), System.Drawing.Image)
        Me.Alfg_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alfg_01.BotonSeparacion = 1
        Me.Alfg_01.BotonSiempreVisible = False
        Me.Alfg_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alfg_01.BotonWidth = 22
        Me.Alfg_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alfg_01.CambioSentidoDegradado = 0
        Me.Alfg_01.CaracterRellenar = ""
        Me.Alfg_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alfg_01.CaretaAlto = 13
        Me.Alfg_01.CaretaAncho = 5
        Me.Alfg_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alfg_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alfg_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alfg_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alfg_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alfg_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alfg_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alfg_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alfg_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alfg_01.Control_Foco_Boton = Nothing
        Me.Alfg_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alfg_01.Control_Foco_Texto = Nothing
        Me.Alfg_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alfg_01.Controls.Add(Me.pnl)
        Me.Alfg_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alfg_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alfg_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alfg_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alfg_01.Dibujar_Efecto_Hover_Boton = True
        Me.Alfg_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Alfg_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alfg_01.EfectoHoverDefecto = True
        Me.Alfg_01.EfectoPresionadoDefecto = True
        Me.Alfg_01.EOLTab = False
        Me.Alfg_01.EspecialTecla = 0
        Me.Alfg_01.EspecialValor = ""
        Me.Alfg_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alfg_01.FocusSelect = True
        Me.Alfg_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alfg_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alfg_01.Font3D_Color = System.Drawing.Color.White
        Me.Alfg_01.ForeColorTexto = System.Drawing.Color.Black
        Me.Alfg_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alfg_01.HabilitaCursorAbajo = False
        Me.Alfg_01.HabilitaCursorArriba = True
        Me.Alfg_01.HabilitaEnter = True
        Me.Alfg_01.HabilitaTab = False
        Me.Alfg_01.HeightAutoajuste = False
        Me.Alfg_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alfg_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alfg_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alfg_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alfg_01.Insert = False
        Me.Alfg_01.Location = New System.Drawing.Point(222, 218)
        Me.Alfg_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alfg_01.MaxLength = 2
        Me.Alfg_01.MaxLengthAutoAjuste = True
        Me.Alfg_01.MuestraFoco_Boton = True
        Me.Alfg_01.Multilinea_Boton = False
        Me.Alfg_01.Name = "Alfg_01"
        Me.Alfg_01.Obligatorio = False
        Me.Alfg_01.Parent = Nothing
        Me.Alfg_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alfg_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alfg_01.ReadOnly = False
        Me.Alfg_01.RellenarConCaracteres = False
        Me.Alfg_01.RellenarPorDelante = False
        Me.Alfg_01.SelectionLenght_Texto = 0
        Me.Alfg_01.SelectionStart_Texto = 0
        Me.Alfg_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alfg_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alfg_01.SinFiltro = True
        Me.Alfg_01.Size = New System.Drawing.Size(51, 20)
        Me.Alfg_01.TabIndex = 4
        Me.Alfg_01.TablaCaracteres = ""
        Me.Alfg_01.Tag1 = ""
        Me.Alfg_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alfg_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alfg_01.Texto_Boton = ""
        Me.Alfg_01.Texto_Enabled = True
        Me.Alfg_01.TextoToolTip = ""
        Me.Alfg_01.TextoToolTipBoton = "Buscar (F2)"
        Me.Alfg_01.UsarToolTip = True
        Me.Alfg_01.UsarToolTipBoton = False
        Me.Alfg_01.UtilizarTablaCaracteres = False
        Me.Alfg_01.VacioValorPorDefecto = Nothing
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
        Me.pnl.Size = New System.Drawing.Size(28, 20)
        Me.pnl.TabIndex = 2
        '
        'frmIVAS_anteriores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(453, 342)
        Me.Controls.Add(Me.Alfg_01)
        Me.Controls.Add(Me.lblCabecera)
        Me.Controls.Add(Me.AlfG_00)
        Me.Controls.Add(Me.lblPais)
        Me.Controls.Add(Me.lblCodIva)
        Me.Controls.Add(Me.FocoGrid)
        Me.Controls.Add(Me.FecG_00)
        Me.Controls.Add(Me.oBar)
        Me.Controls.Add(Me.BotoneraG)
        Me.Controls.Add(Me.NumG_01)
        Me.Controls.Add(Me.NumG_00)
        Me.Controls.Add(Me.SV)
        Me.Controls.Add(Me.Grid)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmIVAS_anteriores"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Configuración de IVAS anteiores"
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BotoneraG.ResumeLayout(False)
        Me.oBar.ResumeLayout(False)
        Me.Alfg_01.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents NumG_01 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents NumG_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents SV As System.Windows.Forms.VScrollBar
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents BotoneraG As SicontrolesWindowsNET.Panel.SicoPanel
    Private WithEvents BtnGrid_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGrid_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGrid_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGrid_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGrid_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGrid_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGrid_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents FecG_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents FocoGrid As System.Windows.Forms.ListBox
    Private WithEvents imageList1 As System.Windows.Forms.ImageList
    Friend WithEvents lblCodIva As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lblPais As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents AlfG_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents lblCabecera As Label
    Friend WithEvents Alfg_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnl As SicontrolesWindowsNET.Texto.SicoPanelSicoText
End Class
