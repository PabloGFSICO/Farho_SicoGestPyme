<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNSeriesCompras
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNSeriesCompras))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BtnGrid_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGrid_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.AlfG_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.SV = New System.Windows.Forms.VScrollBar()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.BotoneraG = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.FocoGrid = New System.Windows.Forms.ListBox()
        Me.grpDatosDocumento = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.pnFaltan = New System.Windows.Forms.Label()
        Me.pnDescripcion = New System.Windows.Forms.Label()
        Me.pnNDocumento = New System.Windows.Forms.Label()
        Me.pnProveedor = New System.Windows.Forms.Label()
        Me.lbCliente = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BotoneraG.SuspendLayout()
        Me.grpDatosDocumento.SuspendLayout()
        Me.oBar.SuspendLayout()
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
        Me.BtnGrid_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_00.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_00.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_00.DibujarBorde = True
        Me.BtnGrid_00.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_00.EfectoHoverDefecto = True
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
        Me.BtnGrid_06.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_06.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_06.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_06.DibujarBorde = True
        Me.BtnGrid_06.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_06.EfectoHoverDefecto = True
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
        Me.BtnGrid_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_01.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_01.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_01.DibujarBorde = True
        Me.BtnGrid_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_01.EfectoHoverDefecto = True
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
        Me.BtnGrid_04.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_04.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_04.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_04.DibujarBorde = True
        Me.BtnGrid_04.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_04.EfectoHoverDefecto = True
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
        Me.BtnGrid_05.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_05.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_05.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_05.DibujarBorde = True
        Me.BtnGrid_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_05.EfectoHoverDefecto = True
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
        Me.BtnGrid_03.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_03.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_03.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_03.DibujarBorde = True
        Me.BtnGrid_03.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_03.EfectoHoverDefecto = True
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
        Me.BtnGrid_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.BtnGrid_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.BtnGrid_02.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.BtnGrid_02.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.BtnGrid_02.DibujarBorde = True
        Me.BtnGrid_02.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGrid_02.EfectoHoverDefecto = True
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
        'AlfG_00
        '
        Me.AlfG_00.A_Mayusculas = True
        Me.AlfG_00.A_Minusculas = False
        Me.AlfG_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.AlfG_00.AdmitirBlancos = False
        Me.AlfG_00.AdmitirLetras = True
        Me.AlfG_00.AdmitirNumeros = True
        Me.AlfG_00.Ajusta_Alto_Boton = True
        Me.AlfG_00.Ajustar_Texto_Imagen = False
        Me.AlfG_00.AjustarAnchoCajaSinBoton = True
        Me.AlfG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.AlfG_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.AlfG_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlArriba
        Me.AlfG_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.AlfG_00.BackColorTexto = System.Drawing.Color.White
        Me.AlfG_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.AlfG_00.BevelWidth_Boton = 1
        Me.AlfG_00.BotonBusqueda = True
        Me.AlfG_00.BotonEscalarPicture = False
        Me.AlfG_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.AlfG_00.BotonHeight = 18
        Me.AlfG_00.BotonPicture = CType(resources.GetObject("AlfG_00.BotonPicture"), System.Drawing.Image)
        Me.AlfG_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.AlfG_00.BotonSeparacion = 2
        Me.AlfG_00.BotonSiempreVisible = False
        Me.AlfG_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.AlfG_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.AlfG_00.CambioSentidoDegradado = 0
        Me.AlfG_00.CaracterRellenar = ""
        Me.AlfG_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.AlfG_00.CaretaAlto = 13
        Me.AlfG_00.CaretaAncho = 1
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
        Me.AlfG_00.EspecialValor = "F"
        Me.AlfG_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfG_00.FocusSelect = False
        Me.AlfG_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.AlfG_00.Font3D_Color = System.Drawing.Color.White
        Me.AlfG_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.AlfG_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.AlfG_00.HabilitaCursorAbajo = False
        Me.AlfG_00.HabilitaCursorArriba = False
        Me.AlfG_00.HabilitaEnter = True
        Me.AlfG_00.HabilitaTab = False
        Me.AlfG_00.HeightAutoajuste = False
        Me.AlfG_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.AlfG_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.AlfG_00.InactiveBorderColor = System.Drawing.Color.Gainsboro
        Me.AlfG_00.Insert = False
        Me.AlfG_00.Location = New System.Drawing.Point(20, 304)
        Me.AlfG_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.AlfG_00.MaxLength = 10
        Me.AlfG_00.MaxLengthAutoAjuste = False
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
        Me.AlfG_00.SinFiltro = False
        Me.AlfG_00.Size = New System.Drawing.Size(58, 22)
        Me.AlfG_00.TabIndex = 0
        Me.AlfG_00.TablaCaracteres = ""
        Me.AlfG_00.Tag1 = Nothing
        Me.AlfG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_00.Texto_Boton = ""
        Me.AlfG_00.Texto_Enabled = True
        Me.AlfG_00.TextoToolTip = ""
        Me.AlfG_00.TextoToolTipBoton = ""
        Me.AlfG_00.UsarToolTip = False
        Me.AlfG_00.UsarToolTipBoton = False
        Me.AlfG_00.UtilizarTablaCaracteres = False
        Me.AlfG_00.VacioValorPorDefecto = Nothing
        '
        'SV
        '
        Me.SV.Location = New System.Drawing.Point(358, 208)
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
        Me.Grid.Location = New System.Drawing.Point(7, 181)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.SelectionMode = C1.Win.C1FlexGrid.Classic.SelModeSettings.flexSelectionByRow
        Me.Grid.Size = New System.Drawing.Size(348, 90)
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
        Me.BotoneraG.Location = New System.Drawing.Point(7, 328)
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
        'FocoGrid
        '
        Me.FocoGrid.BackColor = System.Drawing.SystemColors.Control
        Me.FocoGrid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoGrid.FormattingEnabled = True
        Me.FocoGrid.Location = New System.Drawing.Point(219, 307)
        Me.FocoGrid.Name = "FocoGrid"
        Me.FocoGrid.Size = New System.Drawing.Size(58, 17)
        Me.FocoGrid.TabIndex = 1
        '
        'grpDatosDocumento
        '
        Me.grpDatosDocumento.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.grpDatosDocumento.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.grpDatosDocumento.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.grpDatosDocumento.ColorBordeClaro = System.Drawing.Color.White
        Me.grpDatosDocumento.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.grpDatosDocumento.Controls.Add(Me.pnDescripcion)
        Me.grpDatosDocumento.Controls.Add(Me.pnNDocumento)
        Me.grpDatosDocumento.Controls.Add(Me.pnProveedor)
        Me.grpDatosDocumento.Controls.Add(Me.lbCliente)
        Me.grpDatosDocumento.Controls.Add(Me.Label1)
        Me.grpDatosDocumento.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpDatosDocumento.Font_Color = System.Drawing.Color.Blue
        Me.grpDatosDocumento.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grpDatosDocumento.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.grpDatosDocumento.Font3D_Color = System.Drawing.Color.White
        Me.grpDatosDocumento.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpDatosDocumento.Location = New System.Drawing.Point(0, 33)
        Me.grpDatosDocumento.Name = "grpDatosDocumento"
        Me.grpDatosDocumento.Orden = Nothing
        Me.grpDatosDocumento.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.grpDatosDocumento.Size = New System.Drawing.Size(381, 137)
        Me.grpDatosDocumento.TabIndex = 18017
        Me.grpDatosDocumento.Tag1 = Nothing
        Me.grpDatosDocumento.Texto = ""
        '
        'pnFaltan
        '
        Me.pnFaltan.BackColor = System.Drawing.Color.Red
        Me.pnFaltan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnFaltan.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnFaltan.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnFaltan.ForeColor = System.Drawing.Color.White
        Me.pnFaltan.Location = New System.Drawing.Point(0, 666)
        Me.pnFaltan.Name = "pnFaltan"
        Me.pnFaltan.Size = New System.Drawing.Size(381, 21)
        Me.pnFaltan.TabIndex = 18021
        Me.pnFaltan.Text = "FALTAN 12 NUMEROS DE SERIE"
        Me.pnFaltan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnDescripcion
        '
        Me.pnDescripcion.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDescripcion.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnDescripcion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDescripcion.ForeColor = System.Drawing.Color.White
        Me.pnDescripcion.Location = New System.Drawing.Point(0, 0)
        Me.pnDescripcion.Name = "pnDescripcion"
        Me.pnDescripcion.Size = New System.Drawing.Size(381, 27)
        Me.pnDescripcion.TabIndex = 18020
        Me.pnDescripcion.Text = "Descripción"
        Me.pnDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnNDocumento
        '
        Me.pnNDocumento.BackColor = System.Drawing.SystemColors.Control
        Me.pnNDocumento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnNDocumento.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnNDocumento.ForeColor = System.Drawing.Color.Blue
        Me.pnNDocumento.Location = New System.Drawing.Point(11, 57)
        Me.pnNDocumento.Name = "pnNDocumento"
        Me.pnNDocumento.Size = New System.Drawing.Size(361, 21)
        Me.pnNDocumento.TabIndex = 18019
        Me.pnNDocumento.Text = "F-001-012345"
        Me.pnNDocumento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnProveedor
        '
        Me.pnProveedor.BackColor = System.Drawing.SystemColors.Control
        Me.pnProveedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnProveedor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnProveedor.ForeColor = System.Drawing.Color.Blue
        Me.pnProveedor.Location = New System.Drawing.Point(11, 104)
        Me.pnProveedor.Name = "pnProveedor"
        Me.pnProveedor.Size = New System.Drawing.Size(361, 21)
        Me.pnProveedor.TabIndex = 18018
        Me.pnProveedor.Text = "Nombre Proveedor"
        Me.pnProveedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbCliente
        '
        Me.lbCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lbCliente.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCliente.ForeColor = System.Drawing.Color.Black
        Me.lbCliente.Location = New System.Drawing.Point(11, 84)
        Me.lbCliente.Name = "lbCliente"
        Me.lbCliente.Size = New System.Drawing.Size(361, 21)
        Me.lbCliente.TabIndex = 18017
        Me.lbCliente.Text = "Proveedor"
        Me.lbCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(11, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(361, 21)
        Me.Label1.TabIndex = 18016
        Me.Label1.Text = "Nº Documento"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.oBar.Dibujar_Efecto_Hover = False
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
        Me.oBar.SeparacionBotones = 5
        Me.oBar.SimilForm = False
        Me.oBar.Size = New System.Drawing.Size(381, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 18029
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
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(173, 33)
        Me.btnOpciones_00.TabIndex = 18031
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.btnOpciones_00.Text = "Imprimir etiquetas RFID"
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
        Me.btnOpciones_01.Location = New System.Drawing.Point(296, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_01.TabIndex = 18032
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'frmNSeriesCompras
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(381, 687)
        Me.Controls.Add(Me.pnFaltan)
        Me.Controls.Add(Me.grpDatosDocumento)
        Me.Controls.Add(Me.FocoGrid)
        Me.Controls.Add(Me.oBar)
        Me.Controls.Add(Me.BotoneraG)
        Me.Controls.Add(Me.AlfG_00)
        Me.Controls.Add(Me.SV)
        Me.Controls.Add(Me.Grid)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmNSeriesCompras"
        Me.QuitarBotonCerrar = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Grabación de números de serie"
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BotoneraG.ResumeLayout(False)
        Me.grpDatosDocumento.ResumeLayout(False)
        Me.oBar.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents AlfG_00 As SicontrolesWindowsNET.Texto.SicoText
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
    Friend WithEvents FocoGrid As System.Windows.Forms.ListBox
    Friend WithEvents grpDatosDocumento As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents pnNDocumento As Label
    Friend WithEvents pnProveedor As Label
    Friend WithEvents lbCliente As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pnDescripcion As Label
    Friend WithEvents pnFaltan As Label
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
