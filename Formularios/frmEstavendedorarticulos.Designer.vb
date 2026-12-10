<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEstavendedorarticulos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEstavendedorarticulos))
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Series3 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_07 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_08 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.Sep00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Desvendedor = New System.Windows.Forms.Label()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.FocoR = New System.Windows.Forms.ListBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Alma = New SicontrolesWindowsNET.Combos.SicoComboBox()
        Me.Grafico = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Desarticulos = New System.Windows.Forms.Label()
        Me.alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnl = New SicontrolesWindowsNET.Texto.SicoPanelSicoText(Me.components)
        Me.oBar.SuspendLayout()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Grafico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.alf_00.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.ForeColor = System.Drawing.Color.Green
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ShowAlways = True
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.btnOpciones_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_00.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_00.HabilitaCursorAbajo = True
        Me.btnOpciones_00.HabilitaCursorArriba = True
        Me.btnOpciones_00.HabilitaEnter = False
        Me.btnOpciones_00.HabilitaTab = True
        Me.btnOpciones_00.Icono = CType(resources.GetObject("btnOpciones_00.Icono"), System.Drawing.Icon)
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(20, 20)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(31, 33)
        Me.btnOpciones_00.TabIndex = 231
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(10, 13, 10, 13)
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_00, "Informe Mensual Ventas de Articulos")
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.Btn_00.BCargando = False
        Me.Btn_00.BevelWidth = 1
        Me.Btn_00.BotonEscalarPicture = False
        Me.Btn_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_00.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_00.Dibujar_Efecto_Hover = False
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = False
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
        Me.Btn_00.HabilitaEnter = False
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_00.Location = New System.Drawing.Point(423, 92)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(85, 20)
        Me.Btn_00.TabIndex = 18021
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_00.Text = "Buscar"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.Btn_00, "Ejecutar Consulta")
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_04
        '
        Me.btnOpciones_04.Ajustar_Texto_Imagen = False
        Me.btnOpciones_04.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.btnOpciones_04.BCargando = False
        Me.btnOpciones_04.BevelWidth = 0
        Me.btnOpciones_04.BotonEscalarPicture = False
        Me.btnOpciones_04.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_04.CambioSentidoDegradado = 0
        Me.btnOpciones_04.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_04.Check_Checked = False
        Me.btnOpciones_04.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_04.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_04.Check_Usar = False
        Me.btnOpciones_04.CheckState = False
        Me.btnOpciones_04.CheckState_Color = False
        Me.btnOpciones_04.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_04.CheckState_Usar = False
        Me.btnOpciones_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_04.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_04.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_04.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_04.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_04.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_04.Control_Foco = Nothing
        Me.btnOpciones_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_04.Dibujar_Efecto_Hover = False
        Me.btnOpciones_04.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_04.DibujarBorde = False
        Me.btnOpciones_04.EfectoHoverDefecto = True
        Me.btnOpciones_04.EfectoPresionadoDefecto = True
        Me.btnOpciones_04.EspecialTecla = 0
        Me.btnOpciones_04.EspecialValor = Nothing
        Me.btnOpciones_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_04.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_04.HabilitaCursorAbajo = True
        Me.btnOpciones_04.HabilitaCursorArriba = True
        Me.btnOpciones_04.HabilitaEnter = False
        Me.btnOpciones_04.HabilitaTab = True
        Me.btnOpciones_04.Icono = CType(resources.GetObject("btnOpciones_04.Icono"), System.Drawing.Icon)
        Me.btnOpciones_04.Image = CType(resources.GetObject("btnOpciones_04.Image"), System.Drawing.Image)
        Me.btnOpciones_04.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_04.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_04.Location = New System.Drawing.Point(44, 0)
        Me.btnOpciones_04.MuestraFoco = False
        Me.btnOpciones_04.Multilinea = False
        Me.btnOpciones_04.Name = "btnOpciones_04"
        Me.btnOpciones_04.Orden = Nothing
        Me.btnOpciones_04.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_04.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_04.TabIndex = 233
        Me.btnOpciones_04.Tag1 = Nothing
        Me.btnOpciones_04.TamCajaEnter = New System.Drawing.SizeF(55.94302!, 13.82519!)
        Me.btnOpciones_04.TamCajaEnterRc = New System.Drawing.Rectangle(12, 13, 60, 13)
        Me.btnOpciones_04.Text = "&Primero"
        Me.btnOpciones_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_04.Texto2 = ""
        Me.btnOpciones_04.TextoArribaAbajo = False
        Me.btnOpciones_04.UseVisualStyleBackColor = False
        '
        'btnOpciones_05
        '
        Me.btnOpciones_05.Ajustar_Texto_Imagen = False
        Me.btnOpciones_05.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.btnOpciones_05.BCargando = False
        Me.btnOpciones_05.BevelWidth = 0
        Me.btnOpciones_05.BotonEscalarPicture = False
        Me.btnOpciones_05.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_05.CambioSentidoDegradado = 0
        Me.btnOpciones_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_05.Check_Checked = False
        Me.btnOpciones_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_05.Check_Usar = False
        Me.btnOpciones_05.CheckState = False
        Me.btnOpciones_05.CheckState_Color = False
        Me.btnOpciones_05.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_05.CheckState_Usar = False
        Me.btnOpciones_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_05.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_05.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_05.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_05.Control_Foco = Nothing
        Me.btnOpciones_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_05.Dibujar_Efecto_Hover = False
        Me.btnOpciones_05.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_05.DibujarBorde = False
        Me.btnOpciones_05.EfectoHoverDefecto = True
        Me.btnOpciones_05.EfectoPresionadoDefecto = True
        Me.btnOpciones_05.EspecialTecla = 0
        Me.btnOpciones_05.EspecialValor = Nothing
        Me.btnOpciones_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_05.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_05.HabilitaCursorAbajo = True
        Me.btnOpciones_05.HabilitaCursorArriba = True
        Me.btnOpciones_05.HabilitaEnter = False
        Me.btnOpciones_05.HabilitaTab = True
        Me.btnOpciones_05.Icono = CType(resources.GetObject("btnOpciones_05.Icono"), System.Drawing.Icon)
        Me.btnOpciones_05.Image = CType(resources.GetObject("btnOpciones_05.Image"), System.Drawing.Image)
        Me.btnOpciones_05.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_05.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_05.Location = New System.Drawing.Point(135, 0)
        Me.btnOpciones_05.MuestraFoco = False
        Me.btnOpciones_05.Multilinea = False
        Me.btnOpciones_05.Name = "btnOpciones_05"
        Me.btnOpciones_05.Orden = Nothing
        Me.btnOpciones_05.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_05.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_05.TabIndex = 234
        Me.btnOpciones_05.Tag1 = Nothing
        Me.btnOpciones_05.TamCajaEnter = New System.Drawing.SizeF(55.95377!, 13.82519!)
        Me.btnOpciones_05.TamCajaEnterRc = New System.Drawing.Rectangle(12, 13, 60, 13)
        Me.btnOpciones_05.Text = "&Anterior"
        Me.btnOpciones_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_05.Texto2 = ""
        Me.btnOpciones_05.TextoArribaAbajo = False
        Me.btnOpciones_05.UseVisualStyleBackColor = False
        '
        'btnOpciones_06
        '
        Me.btnOpciones_06.Ajustar_Texto_Imagen = False
        Me.btnOpciones_06.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.btnOpciones_06.BCargando = False
        Me.btnOpciones_06.BevelWidth = 0
        Me.btnOpciones_06.BotonEscalarPicture = False
        Me.btnOpciones_06.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_06.CambioSentidoDegradado = 0
        Me.btnOpciones_06.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_06.Check_Checked = False
        Me.btnOpciones_06.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_06.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_06.Check_Usar = False
        Me.btnOpciones_06.CheckState = False
        Me.btnOpciones_06.CheckState_Color = False
        Me.btnOpciones_06.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_06.CheckState_Usar = False
        Me.btnOpciones_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_06.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_06.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_06.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_06.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_06.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_06.Control_Foco = Nothing
        Me.btnOpciones_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_06.Dibujar_Efecto_Hover = False
        Me.btnOpciones_06.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_06.DibujarBorde = False
        Me.btnOpciones_06.EfectoHoverDefecto = True
        Me.btnOpciones_06.EfectoPresionadoDefecto = True
        Me.btnOpciones_06.EspecialTecla = 0
        Me.btnOpciones_06.EspecialValor = Nothing
        Me.btnOpciones_06.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_06.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_06.HabilitaCursorAbajo = True
        Me.btnOpciones_06.HabilitaCursorArriba = True
        Me.btnOpciones_06.HabilitaEnter = False
        Me.btnOpciones_06.HabilitaTab = True
        Me.btnOpciones_06.Icono = CType(resources.GetObject("btnOpciones_06.Icono"), System.Drawing.Icon)
        Me.btnOpciones_06.Image = CType(resources.GetObject("btnOpciones_06.Image"), System.Drawing.Image)
        Me.btnOpciones_06.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_06.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_06.Location = New System.Drawing.Point(226, 0)
        Me.btnOpciones_06.MuestraFoco = False
        Me.btnOpciones_06.Multilinea = False
        Me.btnOpciones_06.Name = "btnOpciones_06"
        Me.btnOpciones_06.Orden = Nothing
        Me.btnOpciones_06.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_06.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_06.TabIndex = 235
        Me.btnOpciones_06.Tag1 = Nothing
        Me.btnOpciones_06.TamCajaEnter = New System.Drawing.SizeF(63.59683!, 13.82519!)
        Me.btnOpciones_06.TamCajaEnterRc = New System.Drawing.Rectangle(8, 13, 68, 13)
        Me.btnOpciones_06.Text = "&Siguiente"
        Me.btnOpciones_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_06.Texto2 = ""
        Me.btnOpciones_06.TextoArribaAbajo = False
        Me.btnOpciones_06.UseVisualStyleBackColor = False
        '
        'btnOpciones_07
        '
        Me.btnOpciones_07.Ajustar_Texto_Imagen = False
        Me.btnOpciones_07.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.btnOpciones_07.BCargando = False
        Me.btnOpciones_07.BevelWidth = 0
        Me.btnOpciones_07.BotonEscalarPicture = False
        Me.btnOpciones_07.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_07.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_07.CambioSentidoDegradado = 0
        Me.btnOpciones_07.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_07.Check_Checked = False
        Me.btnOpciones_07.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_07.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_07.Check_Usar = False
        Me.btnOpciones_07.CheckState = False
        Me.btnOpciones_07.CheckState_Color = False
        Me.btnOpciones_07.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_07.CheckState_Usar = False
        Me.btnOpciones_07.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_07.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_07.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_07.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_07.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_07.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_07.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_07.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_07.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_07.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_07.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_07.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_07.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_07.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_07.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_07.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_07.Control_Foco = Nothing
        Me.btnOpciones_07.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_07.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_07.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_07.Dibujar_Efecto_Hover = False
        Me.btnOpciones_07.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_07.DibujarBorde = False
        Me.btnOpciones_07.EfectoHoverDefecto = True
        Me.btnOpciones_07.EfectoPresionadoDefecto = True
        Me.btnOpciones_07.EspecialTecla = 0
        Me.btnOpciones_07.EspecialValor = Nothing
        Me.btnOpciones_07.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_07.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_07.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_07.HabilitaCursorAbajo = True
        Me.btnOpciones_07.HabilitaCursorArriba = True
        Me.btnOpciones_07.HabilitaEnter = False
        Me.btnOpciones_07.HabilitaTab = True
        Me.btnOpciones_07.Icono = CType(resources.GetObject("btnOpciones_07.Icono"), System.Drawing.Icon)
        Me.btnOpciones_07.Image = CType(resources.GetObject("btnOpciones_07.Image"), System.Drawing.Image)
        Me.btnOpciones_07.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_07.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_07.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_07.Location = New System.Drawing.Point(317, 0)
        Me.btnOpciones_07.MuestraFoco = False
        Me.btnOpciones_07.Multilinea = False
        Me.btnOpciones_07.Name = "btnOpciones_07"
        Me.btnOpciones_07.Orden = Nothing
        Me.btnOpciones_07.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_07.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_07.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_07.TabIndex = 236
        Me.btnOpciones_07.Tag1 = Nothing
        Me.btnOpciones_07.TamCajaEnter = New System.Drawing.SizeF(48.45572!, 13.82519!)
        Me.btnOpciones_07.TamCajaEnterRc = New System.Drawing.Rectangle(16, 13, 53, 13)
        Me.btnOpciones_07.Text = "&Ultimo"
        Me.btnOpciones_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_07.Texto2 = ""
        Me.btnOpciones_07.TextoArribaAbajo = False
        Me.btnOpciones_07.UseVisualStyleBackColor = False
        '
        'btnOpciones_08
        '
        Me.btnOpciones_08.Ajustar_Texto_Imagen = False
        Me.btnOpciones_08.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.btnOpciones_08.BCargando = False
        Me.btnOpciones_08.BevelWidth = 0
        Me.btnOpciones_08.BotonEscalarPicture = False
        Me.btnOpciones_08.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_08.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_08.CambioSentidoDegradado = 0
        Me.btnOpciones_08.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_08.Check_Checked = False
        Me.btnOpciones_08.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_08.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_08.Check_Usar = False
        Me.btnOpciones_08.CheckState = False
        Me.btnOpciones_08.CheckState_Color = False
        Me.btnOpciones_08.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_08.CheckState_Usar = False
        Me.btnOpciones_08.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_08.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_08.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_08.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_08.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_08.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_08.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_08.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_08.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_08.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_08.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_08.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_08.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_08.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_08.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_08.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_08.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_08.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_08.Control_Foco = Nothing
        Me.btnOpciones_08.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_08.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_08.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_08.Dibujar_Efecto_Hover = False
        Me.btnOpciones_08.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_08.DibujarBorde = False
        Me.btnOpciones_08.EfectoHoverDefecto = True
        Me.btnOpciones_08.EfectoPresionadoDefecto = True
        Me.btnOpciones_08.EspecialTecla = 0
        Me.btnOpciones_08.EspecialValor = Nothing
        Me.btnOpciones_08.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_08.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_08.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_08.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_08.HabilitaCursorAbajo = True
        Me.btnOpciones_08.HabilitaCursorArriba = True
        Me.btnOpciones_08.HabilitaEnter = False
        Me.btnOpciones_08.HabilitaTab = True
        Me.btnOpciones_08.Icono = CType(resources.GetObject("btnOpciones_08.Icono"), System.Drawing.Icon)
        Me.btnOpciones_08.Image = CType(resources.GetObject("btnOpciones_08.Image"), System.Drawing.Image)
        Me.btnOpciones_08.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_08.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_08.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_08.Location = New System.Drawing.Point(1112, 0)
        Me.btnOpciones_08.MuestraFoco = False
        Me.btnOpciones_08.Multilinea = False
        Me.btnOpciones_08.Name = "btnOpciones_08"
        Me.btnOpciones_08.Orden = Nothing
        Me.btnOpciones_08.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_08.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_08.Size = New System.Drawing.Size(75, 33)
        Me.btnOpciones_08.TabIndex = 237
        Me.btnOpciones_08.Tag1 = Nothing
        Me.btnOpciones_08.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_08.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_08.Text = "&Fin"
        Me.btnOpciones_08.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_08.Texto2 = ""
        Me.btnOpciones_08.TextoArribaAbajo = False
        Me.btnOpciones_08.UseVisualStyleBackColor = False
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.Sep00, Me.btnOpciones_04, Me.btnOpciones_05, Me.btnOpciones_06, Me.btnOpciones_07, Me.btnOpciones_08}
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
        Me.oBar.Controls.Add(Me.Sep00)
        Me.oBar.Controls.Add(Me.btnOpciones_04)
        Me.oBar.Controls.Add(Me.btnOpciones_05)
        Me.oBar.Controls.Add(Me.btnOpciones_06)
        Me.oBar.Controls.Add(Me.btnOpciones_07)
        Me.oBar.Controls.Add(Me.btnOpciones_08)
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
        Me.oBar.Size = New System.Drawing.Size(1187, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 229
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
        'Sep00
        '
        Me.Sep00.Ajustar_Texto_Imagen = False
        Me.Sep00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Sep00.BCargando = False
        Me.Sep00.BevelWidth = 0
        Me.Sep00.BotonEscalarPicture = False
        Me.Sep00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Sep00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Custom
        Me.Sep00.CambioSentidoDegradado = 0
        Me.Sep00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Sep00.Check_Checked = False
        Me.Sep00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Sep00.Check_Size = New System.Drawing.Size(32, 32)
        Me.Sep00.Check_Usar = False
        Me.Sep00.CheckState = False
        Me.Sep00.CheckState_Color = False
        Me.Sep00.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Sep00.CheckState_Usar = False
        Me.Sep00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Sep00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Sep00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Sep00.Color_Borde_Plano = System.Drawing.Color.Gray
        Me.Sep00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Sep00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Sep00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Sep00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Sep00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Sep00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Sep00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Sep00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Sep00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Sep00.Color_Personalizado_Fin = System.Drawing.Color.Gray
        Me.Sep00.Color_Personalizado_Ini = System.Drawing.Color.White
        Me.Sep00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Sep00.Color_Solido = System.Drawing.Color.Gray
        Me.Sep00.ColorFuente = System.Drawing.Color.Black
        Me.Sep00.Control_Foco = Nothing
        Me.Sep00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Sep00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Sep00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Sep00.Dibujar_Efecto_Hover = False
        Me.Sep00.Dibujar_Efecto_Presionado = False
        Me.Sep00.DibujarBorde = False
        Me.Sep00.EfectoHoverDefecto = False
        Me.Sep00.EfectoPresionadoDefecto = False
        Me.Sep00.EspecialTecla = 0
        Me.Sep00.EspecialValor = Nothing
        Me.Sep00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Sep00.Font3D_Color = System.Drawing.Color.White
        Me.Sep00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sep00.HabilitaCursorAbajo = False
        Me.Sep00.HabilitaCursorArriba = False
        Me.Sep00.HabilitaEnter = False
        Me.Sep00.HabilitaTab = False
        Me.Sep00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Sep00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Sep00.Location = New System.Drawing.Point(37, 0)
        Me.Sep00.MuestraFoco = False
        Me.Sep00.Multilinea = False
        Me.Sep00.Name = "Sep00"
        Me.Sep00.Orden = Nothing
        Me.Sep00.OutlookBar_AlineacionDerecha = False
        Me.Sep00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Sep00.Size = New System.Drawing.Size(1, 33)
        Me.Sep00.TabIndex = 1231
        Me.Sep00.TabStop = False
        Me.Sep00.Tag1 = Nothing
        Me.Sep00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Sep00.TamCajaEnterRc = New System.Drawing.Rectangle(-4, 10, 10, 13)
        Me.Sep00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Sep00.Texto2 = ""
        Me.Sep00.TextoArribaAbajo = False
        Me.Sep00.UseVisualStyleBackColor = False
        '
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = True
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = True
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
        Me.Alf_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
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
        Me.Alf_01.EspecialTecla = 27
        Me.Alf_01.EspecialValor = "F"
        Me.Alf_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_01.FocusSelect = True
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
        Me.Alf_01.Location = New System.Drawing.Point(132, 68)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 20
        Me.Alf_01.MaxLengthAutoAjuste = True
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
        Me.Alf_01.Size = New System.Drawing.Size(181, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = "Código"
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
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 44)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 21)
        Me.Label1.TabIndex = 18011
        Me.Label1.Text = "Código Vendedor"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desvendedor
        '
        Me.Desvendedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desvendedor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desvendedor.ForeColor = System.Drawing.Color.Blue
        Me.Desvendedor.Location = New System.Drawing.Point(197, 44)
        Me.Desvendedor.Name = "Desvendedor"
        Me.Desvendedor.Size = New System.Drawing.Size(440, 21)
        Me.Desvendedor.TabIndex = 18013
        Me.Desvendedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Grid
        '
        Me.Grid.AllowBigSelection = False
        Me.Grid.AllowSelection = False
        Me.Grid.AllowUserResizing = C1.Win.C1FlexGrid.Classic.AllowUserResizeSettings.flexResizeNone
        Me.Grid.AutoResize = True
        Me.Grid.AutoSearchDelay = 2.0R
        Me.Grid.AutoSizeMode = C1.Win.C1FlexGrid.Classic.AutoSizeSettings.flexAutoSizeRowHeight
        Me.Grid.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Grid.BackColorAlternate = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Grid.BackColorBkg = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Grid.BackColorFixed = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Grid.BackColorSel = System.Drawing.Color.White
        Me.Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid.Cols = 8
        Me.Grid.ColumnInfo = "8,6,0,0,0,100,Columns:0{Style:""Font:Verdana, 8.25pt, style=Bold;Margins:1, 0, 0, " &
    "0;TextEffect:Flat;TextDirection:Normal;Trimming:None;"";}" & Global.Microsoft.VisualBasic.ChrW(9)
        Me.Grid.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
        Me.Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid.FixedCols = 6
        Me.Grid.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Grid.GridColor = System.Drawing.Color.Black
        Me.Grid.GridColorFixed = System.Drawing.Color.Black
        Me.Grid.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
        Me.Grid.Location = New System.Drawing.Point(12, 121)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Rows = 5
        Me.Grid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.Grid.SheetBorder = System.Drawing.Color.Black
        Me.Grid.Size = New System.Drawing.Size(567, 272)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 18018
        Me.Grid.Tree.LineColor = System.Drawing.Color.Gray
        Me.Grid.TreeColor = System.Drawing.Color.Gray
        '
        'FocoR
        '
        Me.FocoR.BackColor = System.Drawing.SystemColors.Control
        Me.FocoR.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoR.FormattingEnabled = True
        Me.FocoR.Location = New System.Drawing.Point(554, 92)
        Me.FocoR.Name = "FocoR"
        Me.FocoR.Size = New System.Drawing.Size(58, 17)
        Me.FocoR.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 92)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 21)
        Me.Label4.TabIndex = 18020
        Me.Label4.Text = "Almacén"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alma
        '
        Me.Alma.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Alma.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Alma.BackColor = System.Drawing.Color.White
        Me.Alma.BorderColor = System.Drawing.Color.Black
        Me.Alma.CausesValidation = False
        Me.Alma.Control_Foco = Nothing
        Me.Alma.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alma.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Alma.EspecialTecla = 0
        Me.Alma.EspecialValor = Nothing
        Me.Alma.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Alma.FocusSelect = True
        Me.Alma.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alma.FormattingEnabled = True
        Me.Alma.HabilitaCursorAbajo = False
        Me.Alma.HabilitaCursorArriba = False
        Me.Alma.HabilitaEnter = True
        Me.Alma.HabilitaTab = True
        Me.Alma.Location = New System.Drawing.Point(132, 91)
        Me.Alma.Name = "Alma"
        Me.Alma.Orden = Nothing
        Me.Alma.PermitirEscribir = True
        Me.Alma.Size = New System.Drawing.Size(285, 21)
        Me.Alma.TabIndex = 2
        Me.Alma.Tag1 = Nothing
        Me.Alma.Texto = ""
        '
        'Grafico
        '
        Me.Grafico.BackColor = System.Drawing.SystemColors.Control
        Me.Grafico.BackSecondaryColor = System.Drawing.Color.White
        ChartArea1.Area3DStyle.Inclination = 0
        ChartArea1.Area3DStyle.LightStyle = System.Windows.Forms.DataVisualization.Charting.LightStyle.None
        ChartArea1.Area3DStyle.WallWidth = 0
        ChartArea1.AxisX.Interval = 1.0R
        ChartArea1.Name = "ChartArea1"
        Me.Grafico.ChartAreas.Add(ChartArea1)
        Legend1.BackColor = System.Drawing.SystemColors.Control
        Legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top
        Legend1.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Legend1.IsTextAutoFit = False
        Legend1.Name = "Legend1"
        Me.Grafico.Legends.Add(Legend1)
        Me.Grafico.Location = New System.Drawing.Point(585, 120)
        Me.Grafico.Name = "Grafico"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Unidades"
        Series2.ChartArea = "ChartArea1"
        Series2.Legend = "Legend1"
        Series2.Name = "Uni.S/C"
        Series3.ChartArea = "ChartArea1"
        Series3.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Series3.Legend = "Legend1"
        Series3.Name = "Costo"
        Series4.ChartArea = "ChartArea1"
        Series4.Legend = "Legend1"
        Series4.Name = "Venta"
        Me.Grafico.Series.Add(Series1)
        Me.Grafico.Series.Add(Series2)
        Me.Grafico.Series.Add(Series3)
        Me.Grafico.Series.Add(Series4)
        Me.Grafico.Size = New System.Drawing.Size(572, 272)
        Me.Grafico.TabIndex = 18022
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(116, 21)
        Me.Label2.TabIndex = 18023
        Me.Label2.Text = "Referencia"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desarticulos
        '
        Me.Desarticulos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desarticulos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desarticulos.ForeColor = System.Drawing.Color.Blue
        Me.Desarticulos.Location = New System.Drawing.Point(319, 68)
        Me.Desarticulos.Name = "Desarticulos"
        Me.Desarticulos.Size = New System.Drawing.Size(440, 21)
        Me.Desarticulos.TabIndex = 18024
        Me.Desarticulos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'alf_00
        '
        Me.alf_00.A_Mayusculas = False
        Me.alf_00.A_Minusculas = False
        Me.alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.alf_00.AdmitirBlancos = False
        Me.alf_00.AdmitirLetras = False
        Me.alf_00.AdmitirNumeros = True
        Me.alf_00.Ajusta_Alto_Boton = True
        Me.alf_00.Ajustar_Texto_Imagen = False
        Me.alf_00.AjustarAnchoCajaSinBoton = True
        Me.alf_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.alf_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.alf_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.alf_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.alf_00.BackColorTexto = System.Drawing.Color.White
        Me.alf_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.alf_00.BevelWidth_Boton = 2
        Me.alf_00.BotonBusqueda = True
        Me.alf_00.BotonEscalarPicture = False
        Me.alf_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.alf_00.BotonHeight = 18
        Me.alf_00.BotonPicture = CType(resources.GetObject("alf_00.BotonPicture"), System.Drawing.Image)
        Me.alf_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.alf_00.BotonSeparacion = 1
        Me.alf_00.BotonSiempreVisible = True
        Me.alf_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.alf_00.BotonWidth = 22
        Me.alf_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.alf_00.CambioSentidoDegradado = 0
        Me.alf_00.CaracterRellenar = ""
        Me.alf_00.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
        Me.alf_00.CaretaAlto = 13
        Me.alf_00.CaretaAncho = 5
        Me.alf_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.alf_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.alf_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.alf_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.alf_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.alf_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.alf_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.alf_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.alf_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.alf_00.Control_Foco_Boton = Nothing
        Me.alf_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.alf_00.Control_Foco_Texto = Nothing
        Me.alf_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
        Me.alf_00.Controls.Add(Me.pnl)
        Me.alf_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.alf_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.alf_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.alf_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.alf_00.Dibujar_Efecto_Hover_Boton = True
        Me.alf_00.Dibujar_Efecto_Presionado_Boton = True
        Me.alf_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.alf_00.EfectoHoverDefecto = True
        Me.alf_00.EfectoPresionadoDefecto = True
        Me.alf_00.EOLTab = False
        Me.alf_00.EspecialTecla = 27
        Me.alf_00.EspecialValor = "F"
        Me.alf_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.alf_00.FocusSelect = True
        Me.alf_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.alf_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.alf_00.Font3D_Color = System.Drawing.Color.White
        Me.alf_00.ForeColorTexto = System.Drawing.Color.Black
        Me.alf_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.alf_00.HabilitaCursorAbajo = False
        Me.alf_00.HabilitaCursorArriba = False
        Me.alf_00.HabilitaEnter = True
        Me.alf_00.HabilitaTab = True
        Me.alf_00.HeightAutoajuste = False
        Me.alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.alf_00.Insert = False
        Me.alf_00.Location = New System.Drawing.Point(132, 44)
        Me.alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.alf_00.MaxLength = 2
        Me.alf_00.MaxLengthAutoAjuste = True
        Me.alf_00.MuestraFoco_Boton = True
        Me.alf_00.Multilinea_Boton = False
        Me.alf_00.Name = "alf_00"
        Me.alf_00.Obligatorio = True
        Me.alf_00.Parent = Nothing
        Me.alf_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.alf_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.alf_00.ReadOnly = False
        Me.alf_00.RellenarConCaracteres = False
        Me.alf_00.RellenarPorDelante = False
        Me.alf_00.SelectionLenght_Texto = 0
        Me.alf_00.SelectionStart_Texto = 0
        Me.alf_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.alf_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.alf_00.SinFiltro = True
        Me.alf_00.Size = New System.Drawing.Size(60, 21)
        Me.alf_00.TabIndex = 0
        Me.alf_00.TablaCaracteres = ""
        Me.alf_00.Tag1 = "Código"
        Me.alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.alf_00.Texto_Boton = ""
        Me.alf_00.Texto_Enabled = True
        Me.alf_00.TextoToolTip = ""
        Me.alf_00.TextoToolTipBoton = "Buscar (F2)"
        Me.alf_00.UsarToolTip = True
        Me.alf_00.UsarToolTipBoton = False
        Me.alf_00.UtilizarTablaCaracteres = False
        Me.alf_00.VacioValorPorDefecto = Nothing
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
        Me.pnl.Size = New System.Drawing.Size(158, 21)
        Me.pnl.TabIndex = 2
        '
        'frmEstavendedorarticulos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1187, 405)
        Me.Controls.Add(Me.alf_00)
        Me.Controls.Add(Me.Desarticulos)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Grafico)
        Me.Controls.Add(Me.Btn_00)
        Me.Controls.Add(Me.Alma)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.FocoR)
        Me.Controls.Add(Me.Grid)
        Me.Controls.Add(Me.Desvendedor)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Alf_01)
        Me.Controls.Add(Me.oBar)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmEstavendedorarticulos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Estadistica Mensual de Articulos y Vendedor"
        Me.oBar.ResumeLayout(False)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Grafico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.alf_00.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Sep00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_07 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_08 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Desvendedor As Label
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents FocoR As ListBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Alma As SicontrolesWindowsNET.Combos.SicoComboBox
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Grafico As DataVisualization.Charting.Chart
    Friend WithEvents Label2 As Label
    Friend WithEvents Desarticulos As Label
    Friend WithEvents alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnl As SicontrolesWindowsNET.Texto.SicoPanelSicoText
End Class
