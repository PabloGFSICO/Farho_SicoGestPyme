<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
 Partial Class frmDestinoPedidos
    'Inherits System.Windows.Forms.Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDestinoPedidos))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnGCA_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.BotoneraGCA = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Num_01 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Pdesven = New System.Windows.Forms.Label()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.FocoGCA = New System.Windows.Forms.ListBox()
        Me.svCA = New System.Windows.Forms.VScrollBar()
        Me.GridCA = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_03 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_04 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Pnumeropedido = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Lebel50 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Pnaño = New System.Windows.Forms.Label()
        Me.Pnserie = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Plineapedido = New System.Windows.Forms.Label()
        Me.pndesref = New System.Windows.Forms.Label()
        Me.Alf_05 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.oBotonera.SuspendLayout()
        Me.BotoneraGCA.SuspendLayout()
        CType(Me.GridCA, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.btnOpciones_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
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
        Me.btnOpciones_01.Location = New System.Drawing.Point(844, 0)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(86, 33)
        Me.btnOpciones_01.TabIndex = 15029
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_01, "Salir")
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'BtnGCA_06
        '
        Me.BtnGCA_06.Ajustar_Texto_Imagen = False
        Me.BtnGCA_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_06.BCargando = False
        Me.BtnGCA_06.BevelWidth = 1
        Me.BtnGCA_06.BotonEscalarPicture = False
        Me.BtnGCA_06.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_06.CambioSentidoDegradado = 0
        Me.BtnGCA_06.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_06.Check_Checked = False
        Me.BtnGCA_06.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_06.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_06.Check_Usar = False
        Me.BtnGCA_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_06.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_06.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_06.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_06.Control_Foco = Nothing
        Me.BtnGCA_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_06.Dibujar_Efecto_Hover = True
        Me.BtnGCA_06.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_06.DibujarBorde = False
        Me.BtnGCA_06.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_06.EfectoHoverDefecto = False
        Me.BtnGCA_06.EfectoPresionadoDefecto = True
        Me.BtnGCA_06.EspecialTecla = 0
        Me.BtnGCA_06.EspecialValor = Nothing
        Me.BtnGCA_06.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_06.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_06.HabilitaCursorAbajo = True
        Me.BtnGCA_06.HabilitaCursorArriba = True
        Me.BtnGCA_06.HabilitaEnter = True
        Me.BtnGCA_06.HabilitaTab = True
        Me.BtnGCA_06.Image = CType(resources.GetObject("BtnGCA_06.Image"), System.Drawing.Image)
        Me.BtnGCA_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_06.Location = New System.Drawing.Point(199, 1)
        Me.BtnGCA_06.MuestraFoco = True
        Me.BtnGCA_06.Multilinea = False
        Me.BtnGCA_06.Name = "BtnGCA_06"
        Me.BtnGCA_06.Orden = Nothing
        Me.BtnGCA_06.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_06.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_06.TabIndex = 10025
        Me.BtnGCA_06.Tag1 = Nothing
        Me.BtnGCA_06.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGCA_06.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGCA_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_06.Texto2 = ""
        Me.BtnGCA_06.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_06, "Otro Cliente")
        Me.BtnGCA_06.UseVisualStyleBackColor = False
        Me.BtnGCA_06.Visible = False
        '
        'BtnGCA_05
        '
        Me.BtnGCA_05.Ajustar_Texto_Imagen = False
        Me.BtnGCA_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_05.BCargando = False
        Me.BtnGCA_05.BevelWidth = 1
        Me.BtnGCA_05.BotonEscalarPicture = False
        Me.BtnGCA_05.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_05.CambioSentidoDegradado = 0
        Me.BtnGCA_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_05.Check_Checked = False
        Me.BtnGCA_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_05.Check_Usar = False
        Me.BtnGCA_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_05.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_05.Control_Foco = Nothing
        Me.BtnGCA_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_05.Dibujar_Efecto_Hover = True
        Me.BtnGCA_05.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_05.DibujarBorde = False
        Me.BtnGCA_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_05.EfectoHoverDefecto = False
        Me.BtnGCA_05.EfectoPresionadoDefecto = True
        Me.BtnGCA_05.EspecialTecla = 0
        Me.BtnGCA_05.EspecialValor = Nothing
        Me.BtnGCA_05.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_05.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_05.HabilitaCursorAbajo = True
        Me.BtnGCA_05.HabilitaCursorArriba = True
        Me.BtnGCA_05.HabilitaEnter = True
        Me.BtnGCA_05.HabilitaTab = True
        Me.BtnGCA_05.Image = CType(resources.GetObject("BtnGCA_05.Image"), System.Drawing.Image)
        Me.BtnGCA_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_05.Location = New System.Drawing.Point(166, 1)
        Me.BtnGCA_05.MuestraFoco = True
        Me.BtnGCA_05.Multilinea = False
        Me.BtnGCA_05.Name = "BtnGCA_05"
        Me.BtnGCA_05.Orden = Nothing
        Me.BtnGCA_05.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_05.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_05.TabIndex = 10024
        Me.BtnGCA_05.Tag1 = Nothing
        Me.BtnGCA_05.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGCA_05.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGCA_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_05.Texto2 = ""
        Me.BtnGCA_05.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_05, "Eliminar línea")
        Me.BtnGCA_05.UseVisualStyleBackColor = False
        '
        'BtnGCA_04
        '
        Me.BtnGCA_04.Ajustar_Texto_Imagen = False
        Me.BtnGCA_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_04.BCargando = False
        Me.BtnGCA_04.BevelWidth = 1
        Me.BtnGCA_04.BotonEscalarPicture = False
        Me.BtnGCA_04.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_04.CambioSentidoDegradado = 0
        Me.BtnGCA_04.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_04.Check_Checked = False
        Me.BtnGCA_04.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_04.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_04.Check_Usar = False
        Me.BtnGCA_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_04.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_04.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_04.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_04.Control_Foco = Nothing
        Me.BtnGCA_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_04.Dibujar_Efecto_Hover = True
        Me.BtnGCA_04.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_04.DibujarBorde = False
        Me.BtnGCA_04.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_04.EfectoHoverDefecto = False
        Me.BtnGCA_04.EfectoPresionadoDefecto = True
        Me.BtnGCA_04.EspecialTecla = 0
        Me.BtnGCA_04.EspecialValor = Nothing
        Me.BtnGCA_04.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_04.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_04.HabilitaCursorAbajo = True
        Me.BtnGCA_04.HabilitaCursorArriba = True
        Me.BtnGCA_04.HabilitaEnter = True
        Me.BtnGCA_04.HabilitaTab = True
        Me.BtnGCA_04.Image = CType(resources.GetObject("BtnGCA_04.Image"), System.Drawing.Image)
        Me.BtnGCA_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_04.Location = New System.Drawing.Point(133, 1)
        Me.BtnGCA_04.MuestraFoco = True
        Me.BtnGCA_04.Multilinea = False
        Me.BtnGCA_04.Name = "BtnGCA_04"
        Me.BtnGCA_04.Orden = Nothing
        Me.BtnGCA_04.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_04.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_04.TabIndex = 10023
        Me.BtnGCA_04.Tag1 = Nothing
        Me.BtnGCA_04.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGCA_04.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGCA_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_04.Texto2 = ""
        Me.BtnGCA_04.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_04, "Insertar línea")
        Me.BtnGCA_04.UseVisualStyleBackColor = False
        Me.BtnGCA_04.Visible = False
        '
        'BtnGCA_03
        '
        Me.BtnGCA_03.Ajustar_Texto_Imagen = False
        Me.BtnGCA_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_03.BCargando = False
        Me.BtnGCA_03.BevelWidth = 1
        Me.BtnGCA_03.BotonEscalarPicture = False
        Me.BtnGCA_03.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_03.CambioSentidoDegradado = 0
        Me.BtnGCA_03.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_03.Check_Checked = False
        Me.BtnGCA_03.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_03.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_03.Check_Usar = False
        Me.BtnGCA_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_03.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_03.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_03.Control_Foco = Nothing
        Me.BtnGCA_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_03.Dibujar_Efecto_Hover = True
        Me.BtnGCA_03.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_03.DibujarBorde = False
        Me.BtnGCA_03.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_03.EfectoHoverDefecto = False
        Me.BtnGCA_03.EfectoPresionadoDefecto = True
        Me.BtnGCA_03.EspecialTecla = 0
        Me.BtnGCA_03.EspecialValor = Nothing
        Me.BtnGCA_03.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_03.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_03.HabilitaCursorAbajo = True
        Me.BtnGCA_03.HabilitaCursorArriba = True
        Me.BtnGCA_03.HabilitaEnter = True
        Me.BtnGCA_03.HabilitaTab = True
        Me.BtnGCA_03.Image = CType(resources.GetObject("BtnGCA_03.Image"), System.Drawing.Image)
        Me.BtnGCA_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_03.Location = New System.Drawing.Point(100, 1)
        Me.BtnGCA_03.MuestraFoco = True
        Me.BtnGCA_03.Multilinea = False
        Me.BtnGCA_03.Name = "BtnGCA_03"
        Me.BtnGCA_03.Orden = Nothing
        Me.BtnGCA_03.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_03.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_03.TabIndex = 1004
        Me.BtnGCA_03.Tag1 = Nothing
        Me.BtnGCA_03.TamCajaEnter = New System.Drawing.SizeF(43.92789!, 13.66406!)
        Me.BtnGCA_03.TamCajaEnterRc = New System.Drawing.Rectangle(-7, 7, 48, 13)
        Me.BtnGCA_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_03.Texto2 = ""
        Me.BtnGCA_03.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_03, "Línea siguiente")
        Me.BtnGCA_03.UseVisualStyleBackColor = False
        '
        'BtnGCA_02
        '
        Me.BtnGCA_02.Ajustar_Texto_Imagen = False
        Me.BtnGCA_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_02.BCargando = False
        Me.BtnGCA_02.BevelWidth = 1
        Me.BtnGCA_02.BotonEscalarPicture = False
        Me.BtnGCA_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_02.CambioSentidoDegradado = 0
        Me.BtnGCA_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_02.Check_Checked = False
        Me.BtnGCA_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_02.Check_Usar = False
        Me.BtnGCA_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_02.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_02.Control_Foco = Nothing
        Me.BtnGCA_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_02.Dibujar_Efecto_Hover = True
        Me.BtnGCA_02.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_02.DibujarBorde = False
        Me.BtnGCA_02.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_02.EfectoHoverDefecto = False
        Me.BtnGCA_02.EfectoPresionadoDefecto = True
        Me.BtnGCA_02.EspecialTecla = 0
        Me.BtnGCA_02.EspecialValor = Nothing
        Me.BtnGCA_02.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_02.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_02.HabilitaCursorAbajo = True
        Me.BtnGCA_02.HabilitaCursorArriba = True
        Me.BtnGCA_02.HabilitaEnter = True
        Me.BtnGCA_02.HabilitaTab = True
        Me.BtnGCA_02.Image = CType(resources.GetObject("BtnGCA_02.Image"), System.Drawing.Image)
        Me.BtnGCA_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_02.Location = New System.Drawing.Point(67, 1)
        Me.BtnGCA_02.MuestraFoco = True
        Me.BtnGCA_02.Multilinea = False
        Me.BtnGCA_02.Name = "BtnGCA_02"
        Me.BtnGCA_02.Orden = Nothing
        Me.BtnGCA_02.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_02.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_02.TabIndex = 1003
        Me.BtnGCA_02.Tag1 = Nothing
        Me.BtnGCA_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGCA_02.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGCA_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_02.Texto2 = ""
        Me.BtnGCA_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_02, "Línea anterior")
        Me.BtnGCA_02.UseVisualStyleBackColor = False
        '
        'BtnGCA_01
        '
        Me.BtnGCA_01.Ajustar_Texto_Imagen = False
        Me.BtnGCA_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_01.BCargando = False
        Me.BtnGCA_01.BevelWidth = 1
        Me.BtnGCA_01.BotonEscalarPicture = False
        Me.BtnGCA_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_01.CambioSentidoDegradado = 0
        Me.BtnGCA_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_01.Check_Checked = False
        Me.BtnGCA_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_01.Check_Usar = False
        Me.BtnGCA_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_01.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_01.Control_Foco = Nothing
        Me.BtnGCA_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_01.Dibujar_Efecto_Hover = True
        Me.BtnGCA_01.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_01.DibujarBorde = False
        Me.BtnGCA_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_01.EfectoHoverDefecto = False
        Me.BtnGCA_01.EfectoPresionadoDefecto = True
        Me.BtnGCA_01.EspecialTecla = 0
        Me.BtnGCA_01.EspecialValor = Nothing
        Me.BtnGCA_01.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_01.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_01.HabilitaCursorAbajo = True
        Me.BtnGCA_01.HabilitaCursorArriba = True
        Me.BtnGCA_01.HabilitaEnter = True
        Me.BtnGCA_01.HabilitaTab = True
        Me.BtnGCA_01.Image = CType(resources.GetObject("BtnGCA_01.Image"), System.Drawing.Image)
        Me.BtnGCA_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_01.Location = New System.Drawing.Point(34, 1)
        Me.BtnGCA_01.MuestraFoco = True
        Me.BtnGCA_01.Multilinea = False
        Me.BtnGCA_01.Name = "BtnGCA_01"
        Me.BtnGCA_01.Orden = Nothing
        Me.BtnGCA_01.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_01.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_01.TabIndex = 10022
        Me.BtnGCA_01.Tag1 = Nothing
        Me.BtnGCA_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.BtnGCA_01.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.BtnGCA_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_01.Texto2 = ""
        Me.BtnGCA_01.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_01, "Ultima línea")
        Me.BtnGCA_01.UseVisualStyleBackColor = False
        '
        'BtnGCA_00
        '
        Me.BtnGCA_00.Ajustar_Texto_Imagen = False
        Me.BtnGCA_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BtnGCA_00.BCargando = False
        Me.BtnGCA_00.BevelWidth = 1
        Me.BtnGCA_00.BotonEscalarPicture = False
        Me.BtnGCA_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.BtnGCA_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.BtnGCA_00.CambioSentidoDegradado = 0
        Me.BtnGCA_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnGCA_00.Check_Checked = False
        Me.BtnGCA_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.BtnGCA_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.BtnGCA_00.Check_Usar = False
        Me.BtnGCA_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnGCA_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnGCA_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnGCA_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnGCA_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.BtnGCA_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.BtnGCA_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.BtnGCA_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BtnGCA_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BtnGCA_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.BtnGCA_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.BtnGCA_00.ColorFuente = System.Drawing.Color.Black
        Me.BtnGCA_00.Control_Foco = Nothing
        Me.BtnGCA_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.BtnGCA_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.BtnGCA_00.Dibujar_Efecto_Hover = True
        Me.BtnGCA_00.Dibujar_Efecto_Presionado = True
        Me.BtnGCA_00.DibujarBorde = False
        Me.BtnGCA_00.Dock = System.Windows.Forms.DockStyle.Left
        Me.BtnGCA_00.EfectoHoverDefecto = False
        Me.BtnGCA_00.EfectoPresionadoDefecto = True
        Me.BtnGCA_00.EspecialTecla = 0
        Me.BtnGCA_00.EspecialValor = Nothing
        Me.BtnGCA_00.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BtnGCA_00.Font3D_Color = System.Drawing.Color.White
        Me.BtnGCA_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGCA_00.HabilitaCursorAbajo = True
        Me.BtnGCA_00.HabilitaCursorArriba = True
        Me.BtnGCA_00.HabilitaEnter = True
        Me.BtnGCA_00.HabilitaTab = True
        Me.BtnGCA_00.Image = CType(resources.GetObject("BtnGCA_00.Image"), System.Drawing.Image)
        Me.BtnGCA_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.BtnGCA_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.BtnGCA_00.Location = New System.Drawing.Point(1, 1)
        Me.BtnGCA_00.MuestraFoco = True
        Me.BtnGCA_00.Multilinea = False
        Me.BtnGCA_00.Name = "BtnGCA_00"
        Me.BtnGCA_00.Orden = Nothing
        Me.BtnGCA_00.OutlookBar_AlineacionDerecha = False
        Me.BtnGCA_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BtnGCA_00.Size = New System.Drawing.Size(33, 26)
        Me.BtnGCA_00.TabIndex = 10011
        Me.BtnGCA_00.Tag1 = Nothing
        Me.BtnGCA_00.TamCajaEnter = New System.Drawing.SizeF(38.25602!, 13.66406!)
        Me.BtnGCA_00.TamCajaEnterRc = New System.Drawing.Rectangle(-2, 4, 43, 13)
        Me.BtnGCA_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.BtnGCA_00.Texto2 = ""
        Me.BtnGCA_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.BtnGCA_00, "Primera línea")
        Me.BtnGCA_00.UseVisualStyleBackColor = False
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
        Me.oBotonera.DesvioBoton = New System.Drawing.Size(0, 0)
        Me.oBotonera.Dibujar_Efecto_Hover = False
        Me.oBotonera.Dibujar_Efecto_Presionado = True
        Me.oBotonera.DibujarBorde = False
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
        Me.oBotonera.GradosGiro_Texto = 0.0!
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
        Me.oBotonera.SeparacionBotones = 3
        Me.oBotonera.SimilForm = False
        Me.oBotonera.Size = New System.Drawing.Size(930, 33)
        Me.oBotonera.StreechImagen = False
        Me.oBotonera.TabIndex = 15026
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
        Me.btnOpciones_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(82, 33)
        Me.btnOpciones_00.TabIndex = 15028
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.btnOpciones_00.Text = "&Borrar"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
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
        Me.Alf_00.BotonSiempreVisible = False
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
        Me.Alf_00.EspecialTecla = 27
        Me.Alf_00.EspecialValor = "F"
        Me.Alf_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_00.FocusSelect = True
        Me.Alf_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_00.Font3D_Color = System.Drawing.Color.White
        Me.Alf_00.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_00.HabilitaCursorAbajo = False
        Me.Alf_00.HabilitaCursorArriba = False
        Me.Alf_00.HabilitaEnter = True
        Me.Alf_00.HabilitaTab = False
        Me.Alf_00.HeightAutoajuste = False
        Me.Alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(12, 339)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 2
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
        Me.Alf_00.Size = New System.Drawing.Size(49, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = ""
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
        'BotoneraGCA
        '
        Me.BotoneraGCA.Ajustar_Fondo = False
        Me.BotoneraGCA.Ajustar_Texto_Imagen = False
        Me.BotoneraGCA.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BotoneraGCA.AutoCentrado = False
        Me.BotoneraGCA.BCargando = False
        Me.BotoneraGCA.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.BotoneraGCA.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.BotoneraGCA.BevelWidth = 1
        Me.BotoneraGCA.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.BotoneraGCA.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.BotoneraGCA.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BotoneraGCA.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BotoneraGCA.Color_Solido = System.Drawing.SystemColors.Control
        Me.BotoneraGCA.Controls.Add(Me.Num_01)
        Me.BotoneraGCA.Controls.Add(Me.Pdesven)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_06)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_05)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_04)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_03)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_02)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_01)
        Me.BotoneraGCA.Controls.Add(Me.BtnGCA_00)
        Me.BotoneraGCA.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.BotoneraGCA.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BotoneraGCA.Font3D_Color = System.Drawing.Color.Empty
        Me.BotoneraGCA.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotoneraGCA.FontCaption_Color = System.Drawing.Color.White
        Me.BotoneraGCA.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotoneraGCA.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.BotoneraGCA.FormAnchoBarra = 20
        Me.BotoneraGCA.FormBotonCerrar = False
        Me.BotoneraGCA.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.BotoneraGCA.GradosGiro_Texto = 0.0!
        Me.BotoneraGCA.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraGCA.Location = New System.Drawing.Point(23, 379)
        Me.BotoneraGCA.Multilinea = False
        Me.BotoneraGCA.Name = "BotoneraGCA"
        Me.BotoneraGCA.Padding = New System.Windows.Forms.Padding(1)
        Me.BotoneraGCA.Personalizado = Nothing
        Me.BotoneraGCA.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BotoneraGCA.SimilForm = False
        Me.BotoneraGCA.Size = New System.Drawing.Size(500, 28)
        Me.BotoneraGCA.StreechImagen = False
        Me.BotoneraGCA.TabIndex = 15095
        Me.BotoneraGCA.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.BotoneraGCA.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraGCA.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.BotoneraGCA.Texto = ""
        Me.BotoneraGCA.Texto_SimilForm = ""
        Me.BotoneraGCA.Timer_Activo = False
        Me.BotoneraGCA.Timer_Tiempo = 500
        Me.BotoneraGCA.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Num_01
        '
        Me.Num_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_01.Ajusta_Alto_Boton = True
        Me.Num_01.Ajustar_Texto_Imagen = False
        Me.Num_01.AjustarDerechaPerderFoco = True
        Me.Num_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_01.BackColor = System.Drawing.SystemColors.Control
        Me.Num_01.BackColorTexto = System.Drawing.Color.White
        Me.Num_01.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Num_01.BevelWidth_Boton = 1
        Me.Num_01.BotonBusqueda = False
        Me.Num_01.BotonEscalarPicture = False
        Me.Num_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_01.BotonHeight = 35
        Me.Num_01.BotonPicture = Nothing
        Me.Num_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_01.BotonSeparacion = 2
        Me.Num_01.BotonSiempreVisible = False
        Me.Num_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_01.BotonWidth = 25
        Me.Num_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_01.CambioSentidoDegradado = 0
        Me.Num_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_01.CaretaAlto = 13
        Me.Num_01.CaretaAncho = 5
        Me.Num_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_01.Color_Solido = System.Drawing.Color.Blue
        Me.Num_01.Control_Foco_Boton = Nothing
        Me.Num_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_01.Control_Foco_Texto = Nothing
        Me.Num_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_01.Dibujar_Efecto_Hover_Boton = True
        Me.Num_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_01.EfectoHoverDefecto = True
        Me.Num_01.EfectoPresionadoDefecto = True
        Me.Num_01.EOLTab = False
        Me.Num_01.EspecialTecla = 0
        Me.Num_01.EspecialValor = Nothing
        Me.Num_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Num_01.FocusSelect = True
        Me.Num_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_01.Font3D_Color = System.Drawing.Color.White
        Me.Num_01.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Num_01.HabilitaCursorAbajo = False
        Me.Num_01.HabilitaCursorArriba = True
        Me.Num_01.HabilitaEnter = True
        Me.Num_01.HabilitaTab = False
        Me.Num_01.HeightAutoajuste = False
        Me.Num_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_01.InactiveBorderColor = System.Drawing.Color.Black
        Me.Num_01.Insert = False
        Me.Num_01.Location = New System.Drawing.Point(362, 3)
        Me.Num_01.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_01.MaxLength = 9
        Me.Num_01.MaxLengthAutoAjuste = False
        Me.Num_01.MuestraFoco_Boton = True
        Me.Num_01.Multilinea_Boton = False
        Me.Num_01.Name = "Num_01"
        Me.Num_01.NumDecimales = 2
        Me.Num_01.NumEnteros = 6
        Me.Num_01.Obligatorio = False
        Me.Num_01.Parent = Nothing
        Me.Num_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_01.ReadOnly = False
        Me.Num_01.SelectionLenght_Texto = 0
        Me.Num_01.SelectionStart_Texto = 0
        Me.Num_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_01.SepDecimales = ","
        Me.Num_01.SepMiles = "."
        Me.Num_01.Size = New System.Drawing.Size(76, 21)
        Me.Num_01.TabIndex = 15237
        Me.Num_01.TabStop = False
        Me.Num_01.Tag1 = Nothing
        Me.Num_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.Texto_Boton = "..."
        Me.Num_01.Texto_Enabled = False
        Me.Num_01.VacioValorPorDefecto = Nothing
        Me.Num_01.ValorDecimal = "0"
        Me.Num_01.Value = 0.0R
        Me.Num_01.VerCero = False
        '
        'Pdesven
        '
        Me.Pdesven.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Pdesven.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pdesven.ForeColor = System.Drawing.Color.Blue
        Me.Pdesven.Location = New System.Drawing.Point(301, 3)
        Me.Pdesven.Name = "Pdesven"
        Me.Pdesven.Size = New System.Drawing.Size(55, 21)
        Me.Pdesven.TabIndex = 15236
        Me.Pdesven.Text = "Suma"
        Me.Pdesven.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = False
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = False
        Me.Alf_01.AdmitirLetras = False
        Me.Alf_01.AdmitirNumeros = False
        Me.Alf_01.Ajusta_Alto_Boton = True
        Me.Alf_01.Ajustar_Texto_Imagen = False
        Me.Alf_01.AjustarAnchoCajaSinBoton = True
        Me.Alf_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_01.BackColorTexto = System.Drawing.Color.White
        Me.Alf_01.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_01.BevelWidth_Boton = 1
        Me.Alf_01.BotonBusqueda = False
        Me.Alf_01.BotonEscalarPicture = False
        Me.Alf_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Alf_01.BotonHeight = 18
        Me.Alf_01.BotonPicture = Nothing
        Me.Alf_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_01.BotonSeparacion = 2
        Me.Alf_01.BotonSiempreVisible = False
        Me.Alf_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_01.CambioSentidoDegradado = 0
        Me.Alf_01.CaracterRellenar = ""
        Me.Alf_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_01.CaretaAlto = 13
        Me.Alf_01.CaretaAncho = 1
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
        Me.Alf_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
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
        Me.Alf_01.EspecialValor = Nothing
        Me.Alf_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_01.FocusSelect = True
        Me.Alf_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_01.Font3D_Color = System.Drawing.Color.White
        Me.Alf_01.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_01.HabilitaCursorAbajo = False
        Me.Alf_01.HabilitaCursorArriba = False
        Me.Alf_01.HabilitaEnter = False
        Me.Alf_01.HabilitaTab = False
        Me.Alf_01.HeightAutoajuste = False
        Me.Alf_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_01.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(67, 339)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 10
        Me.Alf_01.MaxLengthAutoAjuste = False
        Me.Alf_01.MuestraFoco_Boton = True
        Me.Alf_01.Multilinea_Boton = False
        Me.Alf_01.Name = "Alf_01"
        Me.Alf_01.Obligatorio = False
        Me.Alf_01.Parent = Nothing
        Me.Alf_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_01.ReadOnly = True
        Me.Alf_01.RellenarConCaracteres = False
        Me.Alf_01.RellenarPorDelante = False
        Me.Alf_01.SelectionLenght_Texto = 0
        Me.Alf_01.SelectionStart_Texto = 0
        Me.Alf_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_01.SinFiltro = True
        Me.Alf_01.Size = New System.Drawing.Size(56, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.TabStop = False
        Me.Alf_01.Tag1 = Nothing
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = "..."
        Me.Alf_01.Texto_Enabled = False
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = ""
        Me.Alf_01.UsarToolTip = False
        Me.Alf_01.UsarToolTipBoton = False
        Me.Alf_01.UtilizarTablaCaracteres = False
        Me.Alf_01.VacioValorPorDefecto = Nothing
        '
        'FocoGCA
        '
        Me.FocoGCA.BackColor = System.Drawing.SystemColors.Control
        Me.FocoGCA.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoGCA.FormattingEnabled = True
        Me.FocoGCA.Location = New System.Drawing.Point(490, 339)
        Me.FocoGCA.Name = "FocoGCA"
        Me.FocoGCA.Size = New System.Drawing.Size(58, 17)
        Me.FocoGCA.TabIndex = 7
        '
        'svCA
        '
        Me.svCA.Location = New System.Drawing.Point(522, 83)
        Me.svCA.Name = "svCA"
        Me.svCA.Size = New System.Drawing.Size(15, 148)
        Me.svCA.TabIndex = 15094
        '
        'GridCA
        '
        Me.GridCA.AutoResize = True
        Me.GridCA.AutoSearchDelay = 2.0R
        Me.GridCA.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridCA.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.GridCA.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridCA.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridCA.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridCA.Location = New System.Drawing.Point(12, 83)
        Me.GridCA.Name = "GridCA"
        Me.GridCA.NodeClosedPicture = Nothing
        Me.GridCA.NodeOpenPicture = Nothing
        Me.GridCA.OutlineCol = -1
        Me.GridCA.Size = New System.Drawing.Size(268, 141)
        Me.GridCA.StyleInfo = resources.GetString("GridCA.StyleInfo")
        Me.GridCA.TabIndex = 15093
        Me.GridCA.TreeColor = System.Drawing.Color.DarkGray
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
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
        Me.Num_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Num_00.FocusSelect = True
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
        Me.Num_00.Location = New System.Drawing.Point(403, 340)
        Me.Num_00.MargenTexto = New System.Drawing.Size(1, 0)
        Me.Num_00.MaxLength = 6
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 2
        Me.Num_00.NumEnteros = 3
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
        Me.Num_00.Size = New System.Drawing.Size(49, 21)
        Me.Num_00.TabIndex = 6
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = True
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "0"
        Me.Num_00.Value = 0.0R
        Me.Num_00.VerCero = False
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
        Me.Alf_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_02.BackColorTexto = System.Drawing.Color.White
        Me.Alf_02.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_02.BevelWidth_Boton = 1
        Me.Alf_02.BotonBusqueda = False
        Me.Alf_02.BotonEscalarPicture = False
        Me.Alf_02.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Alf_02.BotonHeight = 18
        Me.Alf_02.BotonPicture = Nothing
        Me.Alf_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_02.BotonSeparacion = 2
        Me.Alf_02.BotonSiempreVisible = False
        Me.Alf_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_02.CambioSentidoDegradado = 0
        Me.Alf_02.CaracterRellenar = ""
        Me.Alf_02.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_02.CaretaAlto = 13
        Me.Alf_02.CaretaAncho = 1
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
        Me.Alf_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_02.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_02.EfectoHoverDefecto = True
        Me.Alf_02.EfectoPresionadoDefecto = True
        Me.Alf_02.EOLTab = False
        Me.Alf_02.EspecialTecla = 0
        Me.Alf_02.EspecialValor = Nothing
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = True
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_02.HabilitaCursorAbajo = False
        Me.Alf_02.HabilitaCursorArriba = True
        Me.Alf_02.HabilitaEnter = True
        Me.Alf_02.HabilitaTab = True
        Me.Alf_02.HeightAutoajuste = False
        Me.Alf_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_02.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(129, 340)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 10
        Me.Alf_02.MaxLengthAutoAjuste = False
        Me.Alf_02.MuestraFoco_Boton = True
        Me.Alf_02.Multilinea_Boton = False
        Me.Alf_02.Name = "Alf_02"
        Me.Alf_02.Obligatorio = False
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
        Me.Alf_02.Size = New System.Drawing.Size(56, 21)
        Me.Alf_02.TabIndex = 2
        Me.Alf_02.TablaCaracteres = ""
        Me.Alf_02.Tag1 = Nothing
        Me.Alf_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.Texto_Boton = "..."
        Me.Alf_02.Texto_Enabled = True
        Me.Alf_02.TextoToolTip = ""
        Me.Alf_02.TextoToolTipBoton = ""
        Me.Alf_02.UsarToolTip = False
        Me.Alf_02.UsarToolTipBoton = False
        Me.Alf_02.UtilizarTablaCaracteres = False
        Me.Alf_02.VacioValorPorDefecto = Nothing
        '
        'Alf_03
        '
        Me.Alf_03.A_Mayusculas = False
        Me.Alf_03.A_Minusculas = False
        Me.Alf_03.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_03.AdmitirBlancos = False
        Me.Alf_03.AdmitirLetras = False
        Me.Alf_03.AdmitirNumeros = True
        Me.Alf_03.Ajusta_Alto_Boton = True
        Me.Alf_03.Ajustar_Texto_Imagen = False
        Me.Alf_03.AjustarAnchoCajaSinBoton = True
        Me.Alf_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_03.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_03.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_03.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_03.BackColorTexto = System.Drawing.Color.White
        Me.Alf_03.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_03.BevelWidth_Boton = 1
        Me.Alf_03.BotonBusqueda = False
        Me.Alf_03.BotonEscalarPicture = False
        Me.Alf_03.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Alf_03.BotonHeight = 18
        Me.Alf_03.BotonPicture = Nothing
        Me.Alf_03.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_03.BotonSeparacion = 2
        Me.Alf_03.BotonSiempreVisible = False
        Me.Alf_03.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Alf_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_03.CambioSentidoDegradado = 0
        Me.Alf_03.CaracterRellenar = ""
        Me.Alf_03.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_03.CaretaAlto = 13
        Me.Alf_03.CaretaAncho = 1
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
        Me.Alf_03.EspecialValor = Nothing
        Me.Alf_03.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_03.FocusSelect = True
        Me.Alf_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_03.Font3D_Color = System.Drawing.Color.White
        Me.Alf_03.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_03.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_03.HabilitaCursorAbajo = False
        Me.Alf_03.HabilitaCursorArriba = True
        Me.Alf_03.HabilitaEnter = True
        Me.Alf_03.HabilitaTab = True
        Me.Alf_03.HeightAutoajuste = False
        Me.Alf_03.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_03.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_03.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_03.Insert = False
        Me.Alf_03.Location = New System.Drawing.Point(191, 340)
        Me.Alf_03.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_03.MaxLength = 10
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
        Me.Alf_03.SinFiltro = False
        Me.Alf_03.Size = New System.Drawing.Size(56, 21)
        Me.Alf_03.TabIndex = 3
        Me.Alf_03.TablaCaracteres = ""
        Me.Alf_03.Tag1 = Nothing
        Me.Alf_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.Texto_Boton = "..."
        Me.Alf_03.Texto_Enabled = True
        Me.Alf_03.TextoToolTip = ""
        Me.Alf_03.TextoToolTipBoton = ""
        Me.Alf_03.UsarToolTip = False
        Me.Alf_03.UsarToolTipBoton = False
        Me.Alf_03.UtilizarTablaCaracteres = False
        Me.Alf_03.VacioValorPorDefecto = Nothing
        '
        'Alf_04
        '
        Me.Alf_04.A_Mayusculas = False
        Me.Alf_04.A_Minusculas = False
        Me.Alf_04.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_04.AdmitirBlancos = False
        Me.Alf_04.AdmitirLetras = False
        Me.Alf_04.AdmitirNumeros = True
        Me.Alf_04.Ajusta_Alto_Boton = True
        Me.Alf_04.Ajustar_Texto_Imagen = False
        Me.Alf_04.AjustarAnchoCajaSinBoton = True
        Me.Alf_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_04.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_04.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_04.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_04.BackColorTexto = System.Drawing.Color.White
        Me.Alf_04.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_04.BevelWidth_Boton = 1
        Me.Alf_04.BotonBusqueda = False
        Me.Alf_04.BotonEscalarPicture = False
        Me.Alf_04.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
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
        Me.Alf_04.CaretaAncho = 1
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
        Me.Alf_04.EspecialValor = Nothing
        Me.Alf_04.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_04.FocusSelect = True
        Me.Alf_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_04.Font3D_Color = System.Drawing.Color.White
        Me.Alf_04.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_04.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_04.HabilitaCursorAbajo = False
        Me.Alf_04.HabilitaCursorArriba = True
        Me.Alf_04.HabilitaEnter = True
        Me.Alf_04.HabilitaTab = True
        Me.Alf_04.HeightAutoajuste = False
        Me.Alf_04.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_04.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_04.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_04.Insert = False
        Me.Alf_04.Location = New System.Drawing.Point(253, 339)
        Me.Alf_04.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_04.MaxLength = 10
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
        Me.Alf_04.SinFiltro = False
        Me.Alf_04.Size = New System.Drawing.Size(56, 21)
        Me.Alf_04.TabIndex = 4
        Me.Alf_04.TablaCaracteres = ""
        Me.Alf_04.Tag1 = Nothing
        Me.Alf_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.Texto_Boton = "..."
        Me.Alf_04.Texto_Enabled = True
        Me.Alf_04.TextoToolTip = ""
        Me.Alf_04.TextoToolTipBoton = ""
        Me.Alf_04.UsarToolTip = False
        Me.Alf_04.UsarToolTipBoton = False
        Me.Alf_04.UtilizarTablaCaracteres = False
        Me.Alf_04.VacioValorPorDefecto = Nothing
        '
        'Pnumeropedido
        '
        Me.Pnumeropedido.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Pnumeropedido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Pnumeropedido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pnumeropedido.Location = New System.Drawing.Point(301, 46)
        Me.Pnumeropedido.Name = "Pnumeropedido"
        Me.Pnumeropedido.Size = New System.Drawing.Size(67, 21)
        Me.Pnumeropedido.TabIndex = 15203
        Me.Pnumeropedido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(225, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 21)
        Me.Label2.TabIndex = 15204
        Me.Label2.Text = "Nº Pedido"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Lebel50
        '
        Me.Lebel50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Lebel50.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lebel50.Location = New System.Drawing.Point(112, 46)
        Me.Lebel50.Name = "Lebel50"
        Me.Lebel50.Size = New System.Drawing.Size(49, 21)
        Me.Lebel50.TabIndex = 15205
        Me.Lebel50.Text = "Serie"
        Me.Lebel50.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 21)
        Me.Label1.TabIndex = 15206
        Me.Label1.Text = "Año"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Pnaño
        '
        Me.Pnaño.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Pnaño.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Pnaño.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pnaño.Location = New System.Drawing.Point(55, 46)
        Me.Pnaño.Name = "Pnaño"
        Me.Pnaño.Size = New System.Drawing.Size(51, 21)
        Me.Pnaño.TabIndex = 15207
        Me.Pnaño.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Pnserie
        '
        Me.Pnserie.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Pnserie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Pnserie.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pnserie.Location = New System.Drawing.Point(168, 46)
        Me.Pnserie.Name = "Pnserie"
        Me.Pnserie.Size = New System.Drawing.Size(51, 21)
        Me.Pnserie.TabIndex = 15208
        Me.Pnserie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(373, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 21)
        Me.Label3.TabIndex = 15209
        Me.Label3.Text = "Linea Pedido"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Plineapedido
        '
        Me.Plineapedido.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Plineapedido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Plineapedido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Plineapedido.Location = New System.Drawing.Point(472, 46)
        Me.Plineapedido.Name = "Plineapedido"
        Me.Plineapedido.Size = New System.Drawing.Size(51, 21)
        Me.Plineapedido.TabIndex = 15210
        Me.Plineapedido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pndesref
        '
        Me.pndesref.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pndesref.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pndesref.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pndesref.Location = New System.Drawing.Point(549, 46)
        Me.pndesref.Name = "pndesref"
        Me.pndesref.Size = New System.Drawing.Size(221, 21)
        Me.pndesref.TabIndex = 15211
        Me.pndesref.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pndesref.Visible = False
        '
        'Alf_05
        '
        Me.Alf_05.A_Mayusculas = False
        Me.Alf_05.A_Minusculas = False
        Me.Alf_05.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_05.AdmitirBlancos = True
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
        Me.Alf_05.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_05.BevelWidth_Boton = 1
        Me.Alf_05.BotonBusqueda = False
        Me.Alf_05.BotonEscalarPicture = False
        Me.Alf_05.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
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
        Me.Alf_05.CaretaAncho = 1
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
        Me.Alf_05.EspecialValor = Nothing
        Me.Alf_05.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_05.FocusSelect = True
        Me.Alf_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_05.Font3D_Color = System.Drawing.Color.White
        Me.Alf_05.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_05.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_05.HabilitaCursorAbajo = False
        Me.Alf_05.HabilitaCursorArriba = True
        Me.Alf_05.HabilitaEnter = True
        Me.Alf_05.HabilitaTab = True
        Me.Alf_05.HeightAutoajuste = False
        Me.Alf_05.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_05.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_05.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_05.Insert = False
        Me.Alf_05.Location = New System.Drawing.Point(315, 340)
        Me.Alf_05.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_05.MaxLength = 10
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
        Me.Alf_05.Size = New System.Drawing.Size(56, 21)
        Me.Alf_05.TabIndex = 5
        Me.Alf_05.TablaCaracteres = ""
        Me.Alf_05.Tag1 = Nothing
        Me.Alf_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.Texto_Boton = "..."
        Me.Alf_05.Texto_Enabled = True
        Me.Alf_05.TextoToolTip = ""
        Me.Alf_05.TextoToolTipBoton = ""
        Me.Alf_05.UsarToolTip = False
        Me.Alf_05.UsarToolTipBoton = False
        Me.Alf_05.UtilizarTablaCaracteres = False
        Me.Alf_05.VacioValorPorDefecto = Nothing
        '
        'frmDestinoPedidos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(930, 586)
        Me.Controls.Add(Me.Alf_05)
        Me.Controls.Add(Me.pndesref)
        Me.Controls.Add(Me.Plineapedido)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Pnserie)
        Me.Controls.Add(Me.Pnaño)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Lebel50)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Pnumeropedido)
        Me.Controls.Add(Me.Alf_04)
        Me.Controls.Add(Me.Alf_03)
        Me.Controls.Add(Me.Alf_02)
        Me.Controls.Add(Me.Alf_00)
        Me.Controls.Add(Me.BotoneraGCA)
        Me.Controls.Add(Me.Alf_01)
        Me.Controls.Add(Me.FocoGCA)
        Me.Controls.Add(Me.svCA)
        Me.Controls.Add(Me.GridCA)
        Me.Controls.Add(Me.Num_00)
        Me.Controls.Add(Me.oBotonera)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmDestinoPedidos"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Destino Pedidos"
        Me.oBotonera.ResumeLayout(False)
        Me.BotoneraGCA.ResumeLayout(False)
        CType(Me.GridCA, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents BotoneraGCA As SicontrolesWindowsNET.Panel.SicoPanel
    Private WithEvents BtnGCA_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGCA_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGCA_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGCA_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGCA_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGCA_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnGCA_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents FocoGCA As System.Windows.Forms.ListBox
    Friend WithEvents svCA As System.Windows.Forms.VScrollBar
    Friend WithEvents GridCA As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_03 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_04 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Pnumeropedido As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Lebel50 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Pnaño As System.Windows.Forms.Label
    Friend WithEvents Pnserie As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Plineapedido As System.Windows.Forms.Label
    Friend WithEvents Pdesven As System.Windows.Forms.Label
    Friend WithEvents Num_01 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents pndesref As System.Windows.Forms.Label
    Friend WithEvents Alf_05 As SicontrolesWindowsNET.Texto.SicoText
End Class
