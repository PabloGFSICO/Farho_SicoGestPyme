<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTraspasoAlmacenes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTraspasoAlmacenes))
        Dim ClsTotalesListado1 As SicoLstNet2013.clsTotalesListado = New SicoLstNet2013.clsTotalesListado()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BtnG_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.BtnG_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_08 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.LP = New SicoLstNet2013.Listador()
        Me.BotoneraG = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.AlfG_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.FocoG = New System.Windows.Forms.ListBox()
        Me.sv = New System.Windows.Forms.VScrollBar()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.NumG_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Fec_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Alf_03 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.AlfG_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.Sep00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_07 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.AlfG_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.frmStock = New System.Windows.Forms.GroupBox()
        Me.GridA = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.pnDesOrigen = New System.Windows.Forms.Label()
        Me.pnDesDestino = New System.Windows.Forms.Label()
        Me.pnDesOperario = New System.Windows.Forms.Label()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BotoneraG.SuspendLayout()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.oBar.SuspendLayout()
        Me.frmStock.SuspendLayout()
        CType(Me.GridA, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnInferior.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
        Me.SuspendLayout()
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
        Me.BtnG_06.CheckState_Usar = False
        Me.BtnG_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_06.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_06.Location = New System.Drawing.Point(199, 1)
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
        Me.ToolTip1.SetToolTip(Me.BtnG_06, "Grabar ")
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
        Me.BtnG_05.CheckState_Usar = False
        Me.BtnG_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_05.Location = New System.Drawing.Point(166, 1)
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
        Me.BtnG_04.CheckState_Usar = False
        Me.BtnG_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_04.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_04.Location = New System.Drawing.Point(133, 1)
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
        Me.BtnG_03.CheckState_Usar = False
        Me.BtnG_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_03.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_03.Location = New System.Drawing.Point(100, 1)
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
        Me.BtnG_02.CheckState_Usar = False
        Me.BtnG_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_02.Location = New System.Drawing.Point(67, 1)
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
        Me.BtnG_01.CheckState_Usar = False
        Me.BtnG_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_01.Location = New System.Drawing.Point(34, 1)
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
        Me.BtnG_00.CheckState_Usar = False
        Me.BtnG_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.BtnG_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.BtnG_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.BtnG_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.BtnG_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.BtnG_00.Location = New System.Drawing.Point(1, 1)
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
        Me.Alf_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_00.BackColorTexto = System.Drawing.Color.White
        Me.Alf_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_00.BevelWidth_Boton = 2
        Me.Alf_00.BotonBusqueda = False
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
        Me.Alf_00.Location = New System.Drawing.Point(137, 26)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 6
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
        Me.Alf_00.SinFiltro = False
        Me.Alf_00.Size = New System.Drawing.Size(54, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = Nothing
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = ""
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_00, "F2 - Búsqueda")
        Me.Alf_00.UsarToolTip = False
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = False
        Me.Alf_00.VacioValorPorDefecto = Nothing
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
        Me.btnOpciones_00.CheckState_Usar = False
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
        Me.btnOpciones_00.Size = New System.Drawing.Size(34, 33)
        Me.btnOpciones_00.TabIndex = 15111
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(10, 13, 10, 13)
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_00, "Imprimir Traspasos")
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_08
        '
        Me.btnOpciones_08.Ajustar_Texto_Imagen = False
        Me.btnOpciones_08.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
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
        Me.btnOpciones_08.CheckState_Usar = False
        Me.btnOpciones_08.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_08.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_08.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_08.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_08.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_08.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_08.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_08.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_08.HabilitaCursorAbajo = True
        Me.btnOpciones_08.HabilitaCursorArriba = True
        Me.btnOpciones_08.HabilitaEnter = False
        Me.btnOpciones_08.HabilitaTab = True
        Me.btnOpciones_08.Image = CType(resources.GetObject("btnOpciones_08.Image"), System.Drawing.Image)
        Me.btnOpciones_08.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_08.ImagenAjustesTamaño = New System.Drawing.Size(20, 20)
        Me.btnOpciones_08.Location = New System.Drawing.Point(40, 0)
        Me.btnOpciones_08.MuestraFoco = False
        Me.btnOpciones_08.Multilinea = False
        Me.btnOpciones_08.Name = "btnOpciones_08"
        Me.btnOpciones_08.Orden = Nothing
        Me.btnOpciones_08.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_08.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_08.Size = New System.Drawing.Size(34, 33)
        Me.btnOpciones_08.TabIndex = 15112
        Me.btnOpciones_08.Tag1 = Nothing
        Me.btnOpciones_08.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_08.TamCajaEnterRc = New System.Drawing.Rectangle(-3, 10, 71, 13)
        Me.btnOpciones_08.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_08.Texto2 = ""
        Me.btnOpciones_08.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_08, "Informe de Traspasos")
        Me.btnOpciones_08.UseVisualStyleBackColor = False
        '
        'LP
        '
        Me.LP.AjustarAnchoAltoPantalla = False
        Me.LP.AlineaMuestraFecha = SicoLstNet2013.Listador.AlineaTextoLibre.Txt_Derecho
        Me.LP.AlineaMuestraHoja = SicoLstNet2013.Listador.AlineaTextoLibre.Txt_Centro
        Me.LP.AltoTituloProgreso = 22
        Me.LP.AnularCabecera = False
        Me.LP.Apaisado = False
        Me.LP.BackColor = System.Drawing.SystemColors.Control
        Me.LP.BackColorTituloFuenteProgreso = System.Drawing.Color.DarkBlue
        Me.LP.BarraProgresoAuto = True
        Me.LP.BmpMembrete = Nothing
        Me.LP.BmpMembreteDcha = Nothing
        Me.LP.CancelaListado = False
        Me.LP.ColorCabecera = System.Drawing.Color.LightGray
        Me.LP.ColorearCabecera = False
        Me.LP.ColorFondoPantalla = System.Drawing.Color.White
        Me.LP.ColorPautado = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.LP.DockFill = False
        Me.LP.EncuadraTitulo = True
        Me.LP.FechaMembrete = ""
        Me.LP.ForeColorBotonCancelarImpresion = System.Drawing.Color.Empty
        Me.LP.ForeColorBotonCancelarProgreso = System.Drawing.Color.Empty
        Me.LP.ForeColorFuenteProgreso = System.Drawing.Color.Black
        Me.LP.ForeColorTituloFuenteProgreso = System.Drawing.Color.White
        Me.LP.FormatoFecha = "dd/MM/yyyy"
        Me.LP.FuenteBotonCancelarImpresion = Nothing
        Me.LP.FuenteBotonCancelarProgreso = Nothing
        Me.LP.FuenteImpresora = New System.Drawing.Font("Arial", 10.0!)
        Me.LP.FuentePantalla = New System.Drawing.Font("Times New Roman", 10.0!)
        Me.LP.FuenteProgreso = New System.Drawing.Font("Arial", 18.0!)
        Me.LP.FuentesMembretes = CType(resources.GetObject("LP.FuentesMembretes"), System.Collections.Generic.List(Of System.Drawing.Font))
        Me.LP.FuenteTituloProgreso = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LP.HojaMembrete = 0
        Me.LP.Impresora = ""
        Me.LP.InicioTemporal = "~GES"
        Me.LP.LineasPie = 5
        Me.LP.ListadoEnCurso = SicoLstNet2013.Listador.EstadoListado.St_LisInactivo
        Me.LP.Location = New System.Drawing.Point(499, 39)
        Me.LP.MargenIzdo = 0!
        Me.LP.MaximizeParentForm = True
        Me.LP.MembreteIzda = True
        Me.LP.MostrarPantallaEspera_SeleccionImpresora = False
        Me.LP.MovimientoScrollRueda = 20
        Me.LP.MuestraCero = True
        Me.LP.MuestraFecha = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraHoja = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraPaginaDe = False
        Me.LP.Name = "LP"
        Me.LP.NumeroCabeceras = 0
        Me.LP.Pantalla = True
        Me.LP.ResalteLinea = SicoLstNet2013.Listador.TipoResalte.Res_Ninguno
        Me.LP.SegundaCabeceraRecta = False
        Me.LP.Size = New System.Drawing.Size(48, 48)
        Me.LP.TabIndex = 15045
        Me.LP.TerceraCabeceraRecta = False
        Me.LP.TipoCabecera = SicoLstNet2013.Listador.ResalteCabecera.Cab_Sombreado
        Me.LP.TipoDetalle = SicoLstNet2013.Listador.TipoResalte.Res_Ninguno
        Me.LP.Titulo = ""
        Me.LP.TituloPosicion0 = False
        Me.LP.ToolTipDetener = Nothing
        Me.LP.ToolTipExportarExcel = Nothing
        Me.LP.ToolTipExportarFichero = Nothing
        Me.LP.ToolTipImprimir = Nothing
        Me.LP.ToolTipPagAnterior = Nothing
        Me.LP.ToolTipPagSiguiente = Nothing
        Me.LP.ToolTipPrimeraPag = Nothing
        Me.LP.ToolTipSalir = Nothing
        Me.LP.ToolTipUltimaPag = Nothing
        Me.LP.ToolTipZoom = Nothing
        ClsTotalesListado1.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
        ClsTotalesListado1.Color = CType(12632256, Long)
        ClsTotalesListado1.Colorear = False
        ClsTotalesListado1.ColorearLineaCompleta = False
        ClsTotalesListado1.ColumnasTotal = ""
        ClsTotalesListado1.ColumnaTexto = -1
        ClsTotalesListado1.Cuadro = False
        ClsTotalesListado1.Detalle = ""
        ClsTotalesListado1.ForeColor = CType(-16777216, Long)
        ClsTotalesListado1.Fuente = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        ClsTotalesListado1.Linea = True
        ClsTotalesListado1.MargenCuadroTotal = 0
        ClsTotalesListado1.SaltoTotales = False
        ClsTotalesListado1.SepararTotales = False
        ClsTotalesListado1.TotTexto = ""
        Me.LP.Totales = ClsTotalesListado1
        Me.LP.TxtBotonImpresora = Nothing
        Me.LP.TxtCaptionEjecutando = Nothing
        Me.LP.TxtCaptionImpresora = "Control Impresion"
        Me.LP.TxtCaptionTemporal = Nothing
        Me.LP.TxtFrameImpresora = "Impresora Activa"
        Me.LP.TxtLabelDe = "de"
        Me.LP.TxtLabelDesdeHoja = "Desde Hoja"
        Me.LP.TxtLabelHastaHoja = "HastaHoja"
        Me.LP.TxtLabelPagina = "Página"
        Me.LP.TxtLabelProgreso = "Progreso"
        Me.LP.TxtLinea1Ejecutando = Nothing
        Me.LP.TxtLinea1Temporal = Nothing
        Me.LP.TxtLinea2Ejecutando = Nothing
        Me.LP.TxtLinea2Temporal = Nothing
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
        Me.BotoneraG.Location = New System.Drawing.Point(11, 214)
        Me.BotoneraG.Multilinea = False
        Me.BotoneraG.Name = "BotoneraG"
        Me.BotoneraG.Padding = New System.Windows.Forms.Padding(1)
        Me.BotoneraG.Personalizado = Nothing
        Me.BotoneraG.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BotoneraG.SimilForm = False
        Me.BotoneraG.Size = New System.Drawing.Size(238, 28)
        Me.BotoneraG.StreechImagen = False
        Me.BotoneraG.TabIndex = 15098
        Me.BotoneraG.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.BotoneraG.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraG.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.BotoneraG.Texto = ""
        Me.BotoneraG.Texto_SimilForm = ""
        Me.BotoneraG.Timer_Activo = False
        Me.BotoneraG.Timer_Tiempo = 500
        Me.BotoneraG.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'AlfG_00
        '
        Me.AlfG_00.A_Mayusculas = False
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
        Me.AlfG_00.Location = New System.Drawing.Point(13, 187)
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
        Me.AlfG_00.TabIndex = 5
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
        Me.FocoG.Location = New System.Drawing.Point(307, 187)
        Me.FocoG.Name = "FocoG"
        Me.FocoG.Size = New System.Drawing.Size(58, 17)
        Me.FocoG.TabIndex = 9
        '
        'sv
        '
        Me.sv.Location = New System.Drawing.Point(307, 28)
        Me.sv.Name = "sv"
        Me.sv.Size = New System.Drawing.Size(15, 148)
        Me.sv.TabIndex = 15097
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
        Me.Grid.Location = New System.Drawing.Point(11, 9)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Size = New System.Drawing.Size(268, 141)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 15096
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'NumG_00
        '
        Me.NumG_00.ActiveBorderColor = System.Drawing.Color.Black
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
        Me.NumG_00.InactiveBorderColor = System.Drawing.Color.Black
        Me.NumG_00.Insert = False
        Me.NumG_00.Location = New System.Drawing.Point(187, 187)
        Me.NumG_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.NumG_00.MaxLength = 6
        Me.NumG_00.MaxLengthAutoAjuste = False
        Me.NumG_00.MuestraFoco_Boton = True
        Me.NumG_00.Multilinea_Boton = False
        Me.NumG_00.Name = "NumG_00"
        Me.NumG_00.NumDecimales = 2
        Me.NumG_00.NumEnteros = 3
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
        Me.NumG_00.TabIndex = 8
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
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = False
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = False
        Me.Alf_01.AdmitirLetras = False
        Me.Alf_01.AdmitirNumeros = True
        Me.Alf_01.Ajusta_Alto_Boton = True
        Me.Alf_01.Ajustar_Texto_Imagen = False
        Me.Alf_01.AjustarAnchoCajaSinBoton = True
        Me.Alf_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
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
        Me.Alf_01.BotonSiempreVisible = False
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
        Me.Alf_01.ForeColorTextoDisabled = System.Drawing.Color.Blue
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
        Me.Alf_01.Location = New System.Drawing.Point(137, 80)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 2
        Me.Alf_01.MaxLengthAutoAjuste = True
        Me.Alf_01.MuestraFoco_Boton = True
        Me.Alf_01.Multilinea_Boton = False
        Me.Alf_01.Name = "Alf_01"
        Me.Alf_01.Obligatorio = False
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
        Me.Alf_01.SinFiltro = False
        Me.Alf_01.Size = New System.Drawing.Size(54, 21)
        Me.Alf_01.TabIndex = 2
        Me.Alf_01.TablaCaracteres = "0123456789*"
        Me.Alf_01.Tag1 = Nothing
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
        Me.Alf_02.BotonSiempreVisible = False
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
        Me.Alf_02.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_02.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_02.EfectoHoverDefecto = True
        Me.Alf_02.EfectoPresionadoDefecto = True
        Me.Alf_02.EOLTab = False
        Me.Alf_02.EspecialTecla = 27
        Me.Alf_02.EspecialValor = "F"
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = True
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Blue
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
        Me.Alf_02.Location = New System.Drawing.Point(137, 107)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 2
        Me.Alf_02.MaxLengthAutoAjuste = True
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
        Me.Alf_02.Size = New System.Drawing.Size(54, 21)
        Me.Alf_02.TabIndex = 3
        Me.Alf_02.TablaCaracteres = "0123456789*"
        Me.Alf_02.Tag1 = Nothing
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
        'Fec_00
        '
        Me.Fec_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Fec_00.Ajusta_Alto_Boton = True
        Me.Fec_00.Ajustar_Texto_Imagen = False
        Me.Fec_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Fec_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Fec_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Fec_00.BackColorTexto = System.Drawing.Color.White
        Me.Fec_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Fec_00.BevelWidth_Boton = 1
        Me.Fec_00.BorrarSiIncorrecta = True
        Me.Fec_00.BotonBusqueda = False
        Me.Fec_00.BotonEscalarPicture = False
        Me.Fec_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Fec_00.BotonHeight = 35
        Me.Fec_00.BotonPicture = Nothing
        Me.Fec_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Fec_00.BotonSeparacion = 2
        Me.Fec_00.BotonSiempreVisible = False
        Me.Fec_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Fec_00.BotonWidth = 25
        Me.Fec_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Fec_00.CambioSentidoDegradado = 0
        Me.Fec_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Fec_00.CaretaAlto = 13
        Me.Fec_00.CaretaAncho = 5
        Me.Fec_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Fec_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Fec_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Fec_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Fec_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Fec_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Fec_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Fec_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Fec_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Fec_00.Control_Foco_Boton = Nothing
        Me.Fec_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Fec_00.Control_Foco_Texto = Nothing
        Me.Fec_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Fec_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Fec_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Fec_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Fec_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Fec_00.Dibujar_Efecto_Hover_Boton = True
        Me.Fec_00.Dibujar_Efecto_Presionado_Boton = True
        Me.Fec_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Fec_00.EfectoHoverDefecto = True
        Me.Fec_00.EfectoPresionadoDefecto = True
        Me.Fec_00.EOLTab = False
        Me.Fec_00.EspecialTecla = 0
        Me.Fec_00.EspecialValor = Nothing
        Me.Fec_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Fec_00.FocusSelect = True
        Me.Fec_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Fec_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Fec_00.Font3D_Color = System.Drawing.Color.White
        Me.Fec_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Fec_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Fec_00.FormatoFecha = "dd/MM/yyyy"
        Me.Fec_00.HabilitaCursorAbajo = False
        Me.Fec_00.HabilitaCursorArriba = True
        Me.Fec_00.HabilitaEnter = True
        Me.Fec_00.HabilitaTab = True
        Me.Fec_00.HeightAutoajuste = False
        Me.Fec_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Fec_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Fec_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Fec_00.Insert = True
        Me.Fec_00.Location = New System.Drawing.Point(137, 53)
        Me.Fec_00.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Fec_00.MaxLength = 10
        Me.Fec_00.MaxLengthAutoAjuste = False
        Me.Fec_00.MuestraFoco_Boton = True
        Me.Fec_00.Multilinea_Boton = False
        Me.Fec_00.Name = "Fec_00"
        Me.Fec_00.Obligatorio = False
        Me.Fec_00.Parent = Nothing
        Me.Fec_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Fec_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Fec_00.PromptChar_SiempreVisible = True
        Me.Fec_00.ReadOnly = False
        Me.Fec_00.RellenarSiVacio = True
        Me.Fec_00.SelectionLenght_Texto = 0
        Me.Fec_00.SelectionStart_Texto = 0
        Me.Fec_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Fec_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Fec_00.SeparadorFecha = "/"
        Me.Fec_00.Size = New System.Drawing.Size(78, 21)
        Me.Fec_00.TabIndex = 1
        Me.Fec_00.Tag1 = Nothing
        Me.Fec_00.Text = "/  /"
        Me.Fec_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.Texto_Boton = "..."
        Me.Fec_00.Texto_Enabled = True
        Me.Fec_00.VacioValorPorDefecto = Nothing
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
        Me.Alf_03.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_03.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_03.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_03.BackColorTexto = System.Drawing.Color.White
        Me.Alf_03.BackColorTextoDisabled = System.Drawing.SystemColors.Control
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
        Me.Alf_03.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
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
        Me.Alf_03.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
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
        Me.Alf_03.EspecialTecla = 27
        Me.Alf_03.EspecialValor = "F"
        Me.Alf_03.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_03.FocusSelect = True
        Me.Alf_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_03.Font3D_Color = System.Drawing.Color.White
        Me.Alf_03.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_03.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_03.HabilitaCursorAbajo = False
        Me.Alf_03.HabilitaCursorArriba = True
        Me.Alf_03.HabilitaEnter = True
        Me.Alf_03.HabilitaTab = True
        Me.Alf_03.HeightAutoajuste = False
        Me.Alf_03.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_03.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_03.Insert = False
        Me.Alf_03.Location = New System.Drawing.Point(137, 134)
        Me.Alf_03.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_03.MaxLength = 2
        Me.Alf_03.MaxLengthAutoAjuste = True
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
        Me.Alf_03.Size = New System.Drawing.Size(54, 21)
        Me.Alf_03.TabIndex = 4
        Me.Alf_03.TablaCaracteres = "0123456789*"
        Me.Alf_03.Tag1 = Nothing
        Me.Alf_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.Texto_Boton = ""
        Me.Alf_03.Texto_Enabled = True
        Me.Alf_03.TextoToolTip = ""
        Me.Alf_03.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_03.UsarToolTip = True
        Me.Alf_03.UsarToolTipBoton = False
        Me.Alf_03.UtilizarTablaCaracteres = False
        Me.Alf_03.VacioValorPorDefecto = Nothing
        '
        'AlfG_02
        '
        Me.AlfG_02.A_Mayusculas = False
        Me.AlfG_02.A_Minusculas = False
        Me.AlfG_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.AlfG_02.AdmitirBlancos = True
        Me.AlfG_02.AdmitirLetras = True
        Me.AlfG_02.AdmitirNumeros = True
        Me.AlfG_02.Ajusta_Alto_Boton = True
        Me.AlfG_02.Ajustar_Texto_Imagen = False
        Me.AlfG_02.AjustarAnchoCajaSinBoton = True
        Me.AlfG_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.AlfG_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.AlfG_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.AlfG_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.AlfG_02.BackColorTexto = System.Drawing.Color.White
        Me.AlfG_02.BackColorTextoDisabled = System.Drawing.Color.White
        Me.AlfG_02.BevelWidth_Boton = 2
        Me.AlfG_02.BotonBusqueda = True
        Me.AlfG_02.BotonEscalarPicture = False
        Me.AlfG_02.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.AlfG_02.BotonHeight = 18
        Me.AlfG_02.BotonPicture = CType(resources.GetObject("AlfG_02.BotonPicture"), System.Drawing.Image)
        Me.AlfG_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.AlfG_02.BotonSeparacion = 1
        Me.AlfG_02.BotonSiempreVisible = False
        Me.AlfG_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.AlfG_02.BotonWidth = 22
        Me.AlfG_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.AlfG_02.CambioSentidoDegradado = 0
        Me.AlfG_02.CaracterRellenar = ""
        Me.AlfG_02.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.AlfG_02.CaretaAlto = 13
        Me.AlfG_02.CaretaAncho = 5
        Me.AlfG_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.AlfG_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.AlfG_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.AlfG_02.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.AlfG_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.AlfG_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.AlfG_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.AlfG_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.AlfG_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.AlfG_02.Control_Foco_Boton = Nothing
        Me.AlfG_02.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.AlfG_02.Control_Foco_Texto = Nothing
        Me.AlfG_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.AlfG_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.AlfG_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.AlfG_02.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.AlfG_02.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.AlfG_02.Dibujar_Efecto_Hover_Boton = True
        Me.AlfG_02.Dibujar_Efecto_Presionado_Boton = True
        Me.AlfG_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.AlfG_02.EfectoHoverDefecto = True
        Me.AlfG_02.EfectoPresionadoDefecto = True
        Me.AlfG_02.EOLTab = False
        Me.AlfG_02.EspecialTecla = 27
        Me.AlfG_02.EspecialValor = "F"
        Me.AlfG_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfG_02.FocusSelect = True
        Me.AlfG_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfG_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.AlfG_02.Font3D_Color = System.Drawing.Color.White
        Me.AlfG_02.ForeColorTexto = System.Drawing.Color.Black
        Me.AlfG_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.AlfG_02.HabilitaCursorAbajo = False
        Me.AlfG_02.HabilitaCursorArriba = True
        Me.AlfG_02.HabilitaEnter = True
        Me.AlfG_02.HabilitaTab = False
        Me.AlfG_02.HeightAutoajuste = False
        Me.AlfG_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.AlfG_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.AlfG_02.InactiveBorderColor = System.Drawing.Color.Black
        Me.AlfG_02.Insert = False
        Me.AlfG_02.Location = New System.Drawing.Point(130, 187)
        Me.AlfG_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.AlfG_02.MaxLength = 2
        Me.AlfG_02.MaxLengthAutoAjuste = True
        Me.AlfG_02.MuestraFoco_Boton = True
        Me.AlfG_02.Multilinea_Boton = False
        Me.AlfG_02.Name = "AlfG_02"
        Me.AlfG_02.Obligatorio = False
        Me.AlfG_02.Parent = Nothing
        Me.AlfG_02.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.AlfG_02.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.AlfG_02.ReadOnly = False
        Me.AlfG_02.RellenarConCaracteres = False
        Me.AlfG_02.RellenarPorDelante = False
        Me.AlfG_02.SelectionLenght_Texto = 0
        Me.AlfG_02.SelectionStart_Texto = 0
        Me.AlfG_02.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlfG_02.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.AlfG_02.SinFiltro = True
        Me.AlfG_02.Size = New System.Drawing.Size(49, 21)
        Me.AlfG_02.TabIndex = 7
        Me.AlfG_02.TablaCaracteres = ""
        Me.AlfG_02.Tag1 = Nothing
        Me.AlfG_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_02.Texto_Boton = ""
        Me.AlfG_02.Texto_Enabled = True
        Me.AlfG_02.TextoToolTip = ""
        Me.AlfG_02.TextoToolTipBoton = "Buscar (F2)"
        Me.AlfG_02.UsarToolTip = True
        Me.AlfG_02.UsarToolTipBoton = False
        Me.AlfG_02.UtilizarTablaCaracteres = False
        Me.AlfG_02.VacioValorPorDefecto = Nothing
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_08, Me.Sep00, Me.btnOpciones_01, Me.btnOpciones_02, Me.btnOpciones_07}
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
        Me.oBar.Controls.Add(Me.btnOpciones_08)
        Me.oBar.Controls.Add(Me.Sep00)
        Me.oBar.Controls.Add(Me.btnOpciones_01)
        Me.oBar.Controls.Add(Me.btnOpciones_02)
        Me.oBar.Controls.Add(Me.btnOpciones_07)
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
        Me.oBar.Size = New System.Drawing.Size(928, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 15109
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
        Me.Sep00.CheckState_Usar = False
        Me.Sep00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Sep00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Sep00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Sep00.Color_Borde_Plano = System.Drawing.Color.Gray
        Me.Sep00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.Sep00.Location = New System.Drawing.Point(80, 0)
        Me.Sep00.MuestraFoco = False
        Me.Sep00.Multilinea = False
        Me.Sep00.Name = "Sep00"
        Me.Sep00.Orden = Nothing
        Me.Sep00.OutlookBar_AlineacionDerecha = False
        Me.Sep00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Sep00.Size = New System.Drawing.Size(1, 33)
        Me.Sep00.TabIndex = 16112
        Me.Sep00.TabStop = False
        Me.Sep00.Tag1 = Nothing
        Me.Sep00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Sep00.TamCajaEnterRc = New System.Drawing.Rectangle(-4, 10, 10, 13)
        Me.Sep00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Sep00.Texto2 = ""
        Me.Sep00.TextoArribaAbajo = False
        Me.Sep00.UseVisualStyleBackColor = False
        '
        'btnOpciones_01
        '
        Me.btnOpciones_01.Ajustar_Texto_Imagen = False
        Me.btnOpciones_01.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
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
        Me.btnOpciones_01.CheckState_Usar = False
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
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(87, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_01.TabIndex = 15114
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.btnOpciones_01.Text = "&Grabar"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnOpciones_02.BCargando = False
        Me.btnOpciones_02.BevelWidth = 0
        Me.btnOpciones_02.BotonEscalarPicture = False
        Me.btnOpciones_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_02.CambioSentidoDegradado = 0
        Me.btnOpciones_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.Check_Checked = False
        Me.btnOpciones_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_02.Check_Usar = False
        Me.btnOpciones_02.CheckState = False
        Me.btnOpciones_02.CheckState_Usar = False
        Me.btnOpciones_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_02.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_02.Control_Foco = Nothing
        Me.btnOpciones_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_02.Dibujar_Efecto_Hover = False
        Me.btnOpciones_02.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_02.DibujarBorde = False
        Me.btnOpciones_02.EfectoHoverDefecto = True
        Me.btnOpciones_02.EfectoPresionadoDefecto = True
        Me.btnOpciones_02.EspecialTecla = 0
        Me.btnOpciones_02.EspecialValor = Nothing
        Me.btnOpciones_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_02.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_02.HabilitaCursorAbajo = True
        Me.btnOpciones_02.HabilitaCursorArriba = True
        Me.btnOpciones_02.HabilitaEnter = False
        Me.btnOpciones_02.HabilitaTab = True
        Me.btnOpciones_02.Icono = CType(resources.GetObject("btnOpciones_02.Icono"), System.Drawing.Icon)
        Me.btnOpciones_02.Image = CType(resources.GetObject("btnOpciones_02.Image"), System.Drawing.Image)
        Me.btnOpciones_02.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_02.Location = New System.Drawing.Point(178, 0)
        Me.btnOpciones_02.MuestraFoco = False
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_02.TabIndex = 15115
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(47.69303!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(16, 13, 52, 13)
        Me.btnOpciones_02.Text = "&Borrar"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.btnOpciones_02.UseVisualStyleBackColor = False
        '
        'btnOpciones_07
        '
        Me.btnOpciones_07.Ajustar_Texto_Imagen = False
        Me.btnOpciones_07.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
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
        Me.btnOpciones_07.CheckState_Usar = False
        Me.btnOpciones_07.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_07.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_07.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_07.Location = New System.Drawing.Point(848, 0)
        Me.btnOpciones_07.MuestraFoco = False
        Me.btnOpciones_07.Multilinea = False
        Me.btnOpciones_07.Name = "btnOpciones_07"
        Me.btnOpciones_07.Orden = Nothing
        Me.btnOpciones_07.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_07.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_07.Size = New System.Drawing.Size(80, 33)
        Me.btnOpciones_07.TabIndex = 15116
        Me.btnOpciones_07.Tag1 = Nothing
        Me.btnOpciones_07.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_07.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_07.Text = "&Fin"
        Me.btnOpciones_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_07.Texto2 = ""
        Me.btnOpciones_07.TextoArribaAbajo = False
        Me.btnOpciones_07.UseVisualStyleBackColor = False
        '
        'AlfG_01
        '
        Me.AlfG_01.A_Mayusculas = False
        Me.AlfG_01.A_Minusculas = False
        Me.AlfG_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.AlfG_01.AdmitirBlancos = False
        Me.AlfG_01.AdmitirLetras = False
        Me.AlfG_01.AdmitirNumeros = True
        Me.AlfG_01.Ajusta_Alto_Boton = True
        Me.AlfG_01.Ajustar_Texto_Imagen = False
        Me.AlfG_01.AjustarAnchoCajaSinBoton = True
        Me.AlfG_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.AlfG_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.AlfG_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.AlfG_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.AlfG_01.BackColorTexto = System.Drawing.Color.White
        Me.AlfG_01.BackColorTextoDisabled = System.Drawing.Color.White
        Me.AlfG_01.BevelWidth_Boton = 2
        Me.AlfG_01.BotonBusqueda = False
        Me.AlfG_01.BotonEscalarPicture = False
        Me.AlfG_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.AlfG_01.BotonHeight = 18
        Me.AlfG_01.BotonPicture = CType(resources.GetObject("AlfG_01.BotonPicture"), System.Drawing.Image)
        Me.AlfG_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.AlfG_01.BotonSeparacion = 1
        Me.AlfG_01.BotonSiempreVisible = True
        Me.AlfG_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.AlfG_01.BotonWidth = 22
        Me.AlfG_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.AlfG_01.CambioSentidoDegradado = 0
        Me.AlfG_01.CaracterRellenar = ""
        Me.AlfG_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.AlfG_01.CaretaAlto = 13
        Me.AlfG_01.CaretaAncho = 5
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
        Me.AlfG_01.EspecialValor = ""
        Me.AlfG_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfG_01.FocusSelect = False
        Me.AlfG_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfG_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.AlfG_01.Font3D_Color = System.Drawing.Color.White
        Me.AlfG_01.ForeColorTexto = System.Drawing.Color.Black
        Me.AlfG_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.AlfG_01.HabilitaCursorAbajo = False
        Me.AlfG_01.HabilitaCursorArriba = False
        Me.AlfG_01.HabilitaEnter = True
        Me.AlfG_01.HabilitaTab = False
        Me.AlfG_01.HeightAutoajuste = False
        Me.AlfG_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.AlfG_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.AlfG_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.AlfG_01.Insert = False
        Me.AlfG_01.Location = New System.Drawing.Point(68, 187)
        Me.AlfG_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.AlfG_01.MaxLength = 6
        Me.AlfG_01.MaxLengthAutoAjuste = True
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
        Me.AlfG_01.SinFiltro = False
        Me.AlfG_01.Size = New System.Drawing.Size(54, 21)
        Me.AlfG_01.TabIndex = 6
        Me.AlfG_01.TablaCaracteres = ""
        Me.AlfG_01.TabStop = False
        Me.AlfG_01.Tag1 = Nothing
        Me.AlfG_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.AlfG_01.Texto_Boton = ""
        Me.AlfG_01.Texto_Enabled = True
        Me.AlfG_01.TextoToolTip = ""
        Me.AlfG_01.TextoToolTipBoton = ""
        Me.AlfG_01.UsarToolTip = False
        Me.AlfG_01.UsarToolTipBoton = False
        Me.AlfG_01.UtilizarTablaCaracteres = False
        Me.AlfG_01.VacioValorPorDefecto = Nothing
        '
        'frmStock
        '
        Me.frmStock.Controls.Add(Me.GridA)
        Me.frmStock.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.frmStock.ForeColor = System.Drawing.Color.Blue
        Me.frmStock.Location = New System.Drawing.Point(554, 26)
        Me.frmStock.Name = "frmStock"
        Me.frmStock.Size = New System.Drawing.Size(359, 129)
        Me.frmStock.TabIndex = 15111
        Me.frmStock.TabStop = False
        Me.frmStock.Text = "Stock Actual de Referencia seleccionada"
        '
        'GridA
        '
        Me.GridA.AllowBigSelection = False
        Me.GridA.AllowSelection = False
        Me.GridA.AllowUserResizing = C1.Win.C1FlexGrid.Classic.AllowUserResizeSettings.flexResizeNone
        Me.GridA.AutoResize = True
        Me.GridA.AutoSearchDelay = 2.0R
        Me.GridA.AutoSizeMode = C1.Win.C1FlexGrid.Classic.AutoSizeSettings.flexAutoSizeRowHeight
        Me.GridA.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridA.BackColorFixed = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.GridA.BackColorSel = System.Drawing.Color.White
        Me.GridA.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridA.Cols = 8
        Me.GridA.ColumnInfo = "8,6,0,0,0,100,Columns:"
        Me.GridA.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
        Me.GridA.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridA.FixedCols = 6
        Me.GridA.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridA.GridColor = System.Drawing.Color.Black
        Me.GridA.GridColorFixed = System.Drawing.Color.Black
        Me.GridA.GridLines = C1.Win.C1FlexGrid.Classic.GridStyleSettings.flexGridNone
        Me.GridA.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
        Me.GridA.Location = New System.Drawing.Point(13, 22)
        Me.GridA.Name = "GridA"
        Me.GridA.NodeClosedPicture = Nothing
        Me.GridA.NodeOpenPicture = Nothing
        Me.GridA.OutlineCol = -1
        Me.GridA.Rows = 5
        Me.GridA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.GridA.SheetBorder = System.Drawing.Color.Black
        Me.GridA.Size = New System.Drawing.Size(313, 100)
        Me.GridA.StyleInfo = resources.GetString("GridA.StyleInfo")
        Me.GridA.TabIndex = 15114
        Me.GridA.Tree.LineColor = System.Drawing.Color.Gray
        Me.GridA.TreeColor = System.Drawing.Color.Gray
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(17, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(115, 21)
        Me.Label2.TabIndex = 18013
        Me.Label2.Text = "Número"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(17, 53)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 21)
        Me.Label1.TabIndex = 18014
        Me.Label1.Text = "Fecha Traspaso"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(17, 80)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(115, 21)
        Me.Label3.TabIndex = 18015
        Me.Label3.Text = "Almacén Origen"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(17, 107)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(115, 21)
        Me.Label4.TabIndex = 18016
        Me.Label4.Text = "Almacén Destino"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(17, 134)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(115, 21)
        Me.Label5.TabIndex = 18017
        Me.Label5.Text = "Operario"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnDesOrigen
        '
        Me.pnDesOrigen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesOrigen.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesOrigen.ForeColor = System.Drawing.Color.Blue
        Me.pnDesOrigen.Location = New System.Drawing.Point(194, 80)
        Me.pnDesOrigen.Name = "pnDesOrigen"
        Me.pnDesOrigen.Size = New System.Drawing.Size(331, 21)
        Me.pnDesOrigen.TabIndex = 18018
        Me.pnDesOrigen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnDesDestino
        '
        Me.pnDesDestino.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesDestino.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesDestino.ForeColor = System.Drawing.Color.Blue
        Me.pnDesDestino.Location = New System.Drawing.Point(194, 107)
        Me.pnDesDestino.Name = "pnDesDestino"
        Me.pnDesDestino.Size = New System.Drawing.Size(331, 21)
        Me.pnDesDestino.TabIndex = 18019
        Me.pnDesDestino.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnDesOperario
        '
        Me.pnDesOperario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesOperario.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesOperario.ForeColor = System.Drawing.Color.Blue
        Me.pnDesOperario.Location = New System.Drawing.Point(194, 134)
        Me.pnDesOperario.Name = "pnDesOperario"
        Me.pnDesOperario.Size = New System.Drawing.Size(331, 21)
        Me.pnDesOperario.TabIndex = 18020
        Me.pnDesOperario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.Grid)
        Me.pnInferior.Controls.Add(Me.NumG_00)
        Me.pnInferior.Controls.Add(Me.sv)
        Me.pnInferior.Controls.Add(Me.FocoG)
        Me.pnInferior.Controls.Add(Me.AlfG_00)
        Me.pnInferior.Controls.Add(Me.BotoneraG)
        Me.pnInferior.Controls.Add(Me.AlfG_02)
        Me.pnInferior.Controls.Add(Me.AlfG_01)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnInferior.Location = New System.Drawing.Point(0, 203)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(928, 383)
        Me.pnInferior.TabIndex = 18021
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.Label2)
        Me.pnSuperior.Controls.Add(Me.Alf_01)
        Me.pnSuperior.Controls.Add(Me.pnDesOperario)
        Me.pnSuperior.Controls.Add(Me.Alf_02)
        Me.pnSuperior.Controls.Add(Me.pnDesDestino)
        Me.pnSuperior.Controls.Add(Me.Alf_00)
        Me.pnSuperior.Controls.Add(Me.pnDesOrigen)
        Me.pnSuperior.Controls.Add(Me.Fec_00)
        Me.pnSuperior.Controls.Add(Me.Label5)
        Me.pnSuperior.Controls.Add(Me.Alf_03)
        Me.pnSuperior.Controls.Add(Me.Label4)
        Me.pnSuperior.Controls.Add(Me.frmStock)
        Me.pnSuperior.Controls.Add(Me.Label3)
        Me.pnSuperior.Controls.Add(Me.Label1)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 33)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(928, 170)
        Me.pnSuperior.TabIndex = 18022
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Location = New System.Drawing.Point(-140, -27)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1056, 638)
        Me.Panel1.TabIndex = 18023
        '
        'frmTraspasoAlmacenes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(928, 586)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.oBar)
        Me.Controls.Add(Me.LP)
        Me.Controls.Add(Me.Panel1)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmTraspasoAlmacenes"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Traspaso entre almacenes"
        Me.BotoneraG.ResumeLayout(False)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.oBar.ResumeLayout(False)
        Me.frmStock.ResumeLayout(False)
        CType(Me.GridA, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnInferior.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents LP As SicoLstNet2013.Listador
    Friend WithEvents BotoneraG As SicontrolesWindowsNET.Panel.SicoPanel
    Private WithEvents BtnG_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents BtnG_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents AlfG_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents FocoG As System.Windows.Forms.ListBox
    Friend WithEvents sv As System.Windows.Forms.VScrollBar
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents NumG_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Fec_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Alf_03 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents AlfG_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Sep00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_07 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_08 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents AlfG_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents frmStock As System.Windows.Forms.GroupBox
    Friend WithEvents GridA As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents pnDesOrigen As System.Windows.Forms.Label
    Friend WithEvents pnDesDestino As System.Windows.Forms.Label
    Friend WithEvents pnDesOperario As System.Windows.Forms.Label
    Friend WithEvents pnInferior As System.Windows.Forms.Panel
    Friend WithEvents pnSuperior As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
End Class
