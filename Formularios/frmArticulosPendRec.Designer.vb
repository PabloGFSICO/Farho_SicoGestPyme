<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmArticulosPendRec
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmArticulosPendRec))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_08 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.pnDesArticulo = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.FocoG = New System.Windows.Forms.ListBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Fec_01 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Fec_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnMedio = New System.Windows.Forms.Panel()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.Num_02 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_01 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.pnTotal = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.oBar.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnMedio.SuspendLayout()
        Me.pnInferior.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.AutomaticDelay = 100
        Me.ToolTip1.ForeColor = System.Drawing.Color.Black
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
        Me.Btn_00.Location = New System.Drawing.Point(371, 44)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(85, 23)
        Me.Btn_00.TabIndex = 18039
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_00.Text = "Ejecutar"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.Btn_00, "Ejecutar Consulta")
        Me.Btn_00.UseVisualStyleBackColor = False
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
        Me.btnOpciones_08.Location = New System.Drawing.Point(856, 0)
        Me.btnOpciones_08.MuestraFoco = False
        Me.btnOpciones_08.Multilinea = False
        Me.btnOpciones_08.Name = "btnOpciones_08"
        Me.btnOpciones_08.Orden = Nothing
        Me.btnOpciones_08.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_08.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_08.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_08.TabIndex = 231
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_08}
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
        Me.oBar.Size = New System.Drawing.Size(941, 33)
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
        'pnDesArticulo
        '
        Me.pnDesArticulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesArticulo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesArticulo.ForeColor = System.Drawing.Color.Blue
        Me.pnDesArticulo.Location = New System.Drawing.Point(309, 18)
        Me.pnDesArticulo.Name = "pnDesArticulo"
        Me.pnDesArticulo.Size = New System.Drawing.Size(513, 21)
        Me.pnDesArticulo.TabIndex = 18032
        Me.pnDesArticulo.Text = "pnDesArticulo"
        Me.pnDesArticulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label21
        '
        Me.Label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label21.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(17, 18)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(83, 21)
        Me.Label21.TabIndex = 18026
        Me.Label21.Text = "Articulo"
        Me.Label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = True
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
        Me.Alf_00.HabilitaTab = True
        Me.Alf_00.HeightAutoajuste = False
        Me.Alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(103, 18)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 15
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
        Me.Alf_00.Size = New System.Drawing.Size(205, 21)
        Me.Alf_00.TabIndex = 0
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
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "clock.png")
        Me.imageList1.Images.SetKeyName(1, "check.png")
        Me.imageList1.Images.SetKeyName(2, "delete.png")
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.Btn_00)
        Me.pnSuperior.Controls.Add(Me.FocoG)
        Me.pnSuperior.Controls.Add(Me.Label2)
        Me.pnSuperior.Controls.Add(Me.Fec_01)
        Me.pnSuperior.Controls.Add(Me.Label1)
        Me.pnSuperior.Controls.Add(Me.Fec_00)
        Me.pnSuperior.Controls.Add(Me.pnDesArticulo)
        Me.pnSuperior.Controls.Add(Me.Alf_00)
        Me.pnSuperior.Controls.Add(Me.Label21)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 33)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(941, 83)
        Me.pnSuperior.TabIndex = 0
        '
        'FocoG
        '
        Me.FocoG.BackColor = System.Drawing.SystemColors.Control
        Me.FocoG.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoG.FormattingEnabled = True
        Me.FocoG.Location = New System.Drawing.Point(816, 50)
        Me.FocoG.Name = "FocoG"
        Me.FocoG.Size = New System.Drawing.Size(58, 17)
        Me.FocoG.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(198, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 21)
        Me.Label2.TabIndex = 18037
        Me.Label2.Text = "Hasta Fecha"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Fec_01
        '
        Me.Fec_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Fec_01.Ajusta_Alto_Boton = True
        Me.Fec_01.Ajustar_Texto_Imagen = False
        Me.Fec_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Fec_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Fec_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Fec_01.BackColorTexto = System.Drawing.Color.White
        Me.Fec_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Fec_01.BevelWidth_Boton = 1
        Me.Fec_01.BorrarSiIncorrecta = True
        Me.Fec_01.BotonBusqueda = False
        Me.Fec_01.BotonEscalarPicture = False
        Me.Fec_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Fec_01.BotonHeight = 35
        Me.Fec_01.BotonPicture = Nothing
        Me.Fec_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Fec_01.BotonSeparacion = 2
        Me.Fec_01.BotonSiempreVisible = False
        Me.Fec_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Fec_01.BotonWidth = 25
        Me.Fec_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Fec_01.CambioSentidoDegradado = 0
        Me.Fec_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Fec_01.CaretaAlto = 13
        Me.Fec_01.CaretaAncho = 5
        Me.Fec_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Fec_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Fec_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Fec_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Fec_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Fec_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Fec_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Fec_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Fec_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Fec_01.Control_Foco_Boton = Nothing
        Me.Fec_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Fec_01.Control_Foco_Texto = Nothing
        Me.Fec_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Fec_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Fec_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Fec_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Fec_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Fec_01.Dibujar_Efecto_Hover_Boton = True
        Me.Fec_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Fec_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Fec_01.EfectoHoverDefecto = True
        Me.Fec_01.EfectoPresionadoDefecto = True
        Me.Fec_01.EOLTab = False
        Me.Fec_01.EspecialTecla = 0
        Me.Fec_01.EspecialValor = Nothing
        Me.Fec_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Fec_01.FocusSelect = False
        Me.Fec_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Fec_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Fec_01.Font3D_Color = System.Drawing.Color.White
        Me.Fec_01.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Fec_01.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Fec_01.FormatoFecha = "dd/MM/yyyy"
        Me.Fec_01.HabilitaCursorAbajo = True
        Me.Fec_01.HabilitaCursorArriba = True
        Me.Fec_01.HabilitaEnter = True
        Me.Fec_01.HabilitaTab = True
        Me.Fec_01.HeightAutoajuste = False
        Me.Fec_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Fec_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Fec_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Fec_01.Insert = True
        Me.Fec_01.Location = New System.Drawing.Point(284, 45)
        Me.Fec_01.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Fec_01.MaxLength = 10
        Me.Fec_01.MaxLengthAutoAjuste = False
        Me.Fec_01.MuestraFoco_Boton = True
        Me.Fec_01.Multilinea_Boton = False
        Me.Fec_01.Name = "Fec_01"
        Me.Fec_01.Obligatorio = False
        Me.Fec_01.Parent = Nothing
        Me.Fec_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Fec_01.PermitirCalendario = False
        Me.Fec_01.PosicionCalendario = SicontrolesWindowsNET.Texto.SicoFecha.eTipoPosicion.Derecha
        Me.Fec_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Fec_01.PromptChar_SiempreVisible = True
        Me.Fec_01.ReadOnly = False
        Me.Fec_01.RellenarSiVacio = True
        Me.Fec_01.SelectionLenght_Texto = 0
        Me.Fec_01.SelectionStart_Texto = 0
        Me.Fec_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Fec_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Fec_01.SeparadorFecha = "/"
        Me.Fec_01.Size = New System.Drawing.Size(80, 21)
        Me.Fec_01.TabIndex = 2
        Me.Fec_01.Tag1 = Nothing
        Me.Fec_01.Text = "14/03/2015"
        Me.Fec_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.Texto_Boton = "..."
        Me.Fec_01.Texto_Enabled = True
        Me.Fec_01.UsarImagenPorDefecto = False
        Me.Fec_01.VacioValorPorDefecto = Nothing
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(17, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 21)
        Me.Label1.TabIndex = 18035
        Me.Label1.Text = "Desde Fecha"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Fec_00.FocusSelect = False
        Me.Fec_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Fec_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Fec_00.Font3D_Color = System.Drawing.Color.White
        Me.Fec_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Fec_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Fec_00.FormatoFecha = "dd/MM/yyyy"
        Me.Fec_00.HabilitaCursorAbajo = True
        Me.Fec_00.HabilitaCursorArriba = True
        Me.Fec_00.HabilitaEnter = True
        Me.Fec_00.HabilitaTab = True
        Me.Fec_00.HeightAutoajuste = False
        Me.Fec_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Fec_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Fec_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Fec_00.Insert = True
        Me.Fec_00.Location = New System.Drawing.Point(103, 45)
        Me.Fec_00.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Fec_00.MaxLength = 10
        Me.Fec_00.MaxLengthAutoAjuste = False
        Me.Fec_00.MuestraFoco_Boton = True
        Me.Fec_00.Multilinea_Boton = False
        Me.Fec_00.Name = "Fec_00"
        Me.Fec_00.Obligatorio = False
        Me.Fec_00.Parent = Nothing
        Me.Fec_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Fec_00.PermitirCalendario = False
        Me.Fec_00.PosicionCalendario = SicontrolesWindowsNET.Texto.SicoFecha.eTipoPosicion.Derecha
        Me.Fec_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Fec_00.PromptChar_SiempreVisible = True
        Me.Fec_00.ReadOnly = False
        Me.Fec_00.RellenarSiVacio = True
        Me.Fec_00.SelectionLenght_Texto = 0
        Me.Fec_00.SelectionStart_Texto = 0
        Me.Fec_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Fec_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Fec_00.SeparadorFecha = "/"
        Me.Fec_00.Size = New System.Drawing.Size(80, 21)
        Me.Fec_00.TabIndex = 1
        Me.Fec_00.Tag1 = Nothing
        Me.Fec_00.Text = "14/03/2015"
        Me.Fec_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.Texto_Boton = "..."
        Me.Fec_00.Texto_Enabled = True
        Me.Fec_00.UsarImagenPorDefecto = False
        Me.Fec_00.VacioValorPorDefecto = Nothing
        '
        'Grid
        '
        Me.Grid.AutoResize = True
        Me.Grid.AutoSearchDelay = 2.0R
        Me.Grid.BackColorBkg = System.Drawing.SystemColors.Control
        Me.Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid.Cols = 5
        Me.Grid.ColumnInfo = "5,1,0,0,0,100,Columns:"
        Me.Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Grid.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid.Location = New System.Drawing.Point(0, 0)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Size = New System.Drawing.Size(938, 448)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 15074
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnMedio
        '
        Me.pnMedio.Controls.Add(Me.Grid)
        Me.pnMedio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnMedio.Location = New System.Drawing.Point(0, 116)
        Me.pnMedio.Name = "pnMedio"
        Me.pnMedio.Size = New System.Drawing.Size(941, 470)
        Me.pnMedio.TabIndex = 15075
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.Num_02)
        Me.pnInferior.Controls.Add(Me.Num_01)
        Me.pnInferior.Controls.Add(Me.Num_00)
        Me.pnInferior.Controls.Add(Me.pnTotal)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnInferior.Location = New System.Drawing.Point(0, 564)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(941, 22)
        Me.pnInferior.TabIndex = 15076
        '
        'Num_02
        '
        Me.Num_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_02.Ajusta_Alto_Boton = True
        Me.Num_02.Ajustar_Texto_Imagen = False
        Me.Num_02.AjustarDerechaPerderFoco = False
        Me.Num_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_02.BackColor = System.Drawing.SystemColors.Control
        Me.Num_02.BackColorTexto = System.Drawing.Color.White
        Me.Num_02.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Num_02.BevelWidth_Boton = 1
        Me.Num_02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_02.BotonBusqueda = False
        Me.Num_02.BotonEscalarPicture = False
        Me.Num_02.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_02.BotonHeight = 35
        Me.Num_02.BotonPicture = Nothing
        Me.Num_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_02.BotonSeparacion = 2
        Me.Num_02.BotonSiempreVisible = False
        Me.Num_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_02.BotonWidth = 25
        Me.Num_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_02.CambioSentidoDegradado = 0
        Me.Num_02.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_02.CaretaAlto = 13
        Me.Num_02.CaretaAncho = 5
        Me.Num_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_02.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_02.Color_Solido = System.Drawing.Color.Blue
        Me.Num_02.Control_Foco_Boton = Nothing
        Me.Num_02.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_02.Control_Foco_Texto = Nothing
        Me.Num_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_02.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_02.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_02.Dibujar_Efecto_Hover_Boton = True
        Me.Num_02.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_02.EfectoHoverDefecto = True
        Me.Num_02.EfectoPresionadoDefecto = True
        Me.Num_02.EOLTab = False
        Me.Num_02.EspecialTecla = 0
        Me.Num_02.EspecialValor = Nothing
        Me.Num_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_02.FocusSelect = True
        Me.Num_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_02.Font3D_Color = System.Drawing.Color.White
        Me.Num_02.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Num_02.HabilitaCursorAbajo = False
        Me.Num_02.HabilitaCursorArriba = True
        Me.Num_02.HabilitaEnter = True
        Me.Num_02.HabilitaTab = False
        Me.Num_02.HeightAutoajuste = False
        Me.Num_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_02.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_02.Insert = False
        Me.Num_02.Location = New System.Drawing.Point(511, 1)
        Me.Num_02.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_02.MaxLength = 10
        Me.Num_02.MaxLengthAutoAjuste = False
        Me.Num_02.MuestraFoco_Boton = True
        Me.Num_02.Multilinea_Boton = False
        Me.Num_02.Name = "Num_02"
        Me.Num_02.NumDecimales = 3
        Me.Num_02.NumEnteros = 6
        Me.Num_02.Obligatorio = False
        Me.Num_02.Parent = Nothing
        Me.Num_02.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_02.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_02.ReadOnly = False
        Me.Num_02.SelectionLenght_Texto = 0
        Me.Num_02.SelectionStart_Texto = 0
        Me.Num_02.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_02.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_02.SepDecimales = ","
        Me.Num_02.SepMiles = "."
        Me.Num_02.Size = New System.Drawing.Size(71, 21)
        Me.Num_02.TabIndex = 18039
        Me.Num_02.Tag1 = Nothing
        Me.Num_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_02.Texto_Boton = "..."
        Me.Num_02.Texto_Enabled = False
        Me.Num_02.VacioValorPorDefecto = Nothing
        Me.Num_02.ValorDecimal = "0"
        Me.Num_02.Value = 0R
        Me.Num_02.VerCero = False
        '
        'Num_01
        '
        Me.Num_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_01.Ajusta_Alto_Boton = True
        Me.Num_01.Ajustar_Texto_Imagen = False
        Me.Num_01.AjustarDerechaPerderFoco = False
        Me.Num_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_01.BackColor = System.Drawing.SystemColors.Control
        Me.Num_01.BackColorTexto = System.Drawing.Color.White
        Me.Num_01.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Num_01.BevelWidth_Boton = 1
        Me.Num_01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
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
        Me.Num_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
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
        Me.Num_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_01.Insert = False
        Me.Num_01.Location = New System.Drawing.Point(421, 1)
        Me.Num_01.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_01.MaxLength = 10
        Me.Num_01.MaxLengthAutoAjuste = False
        Me.Num_01.MuestraFoco_Boton = True
        Me.Num_01.Multilinea_Boton = False
        Me.Num_01.Name = "Num_01"
        Me.Num_01.NumDecimales = 3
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
        Me.Num_01.Size = New System.Drawing.Size(71, 21)
        Me.Num_01.TabIndex = 18038
        Me.Num_01.Tag1 = Nothing
        Me.Num_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.Texto_Boton = "..."
        Me.Num_01.Texto_Enabled = False
        Me.Num_01.VacioValorPorDefecto = Nothing
        Me.Num_01.ValorDecimal = "0"
        Me.Num_01.Value = 0R
        Me.Num_01.VerCero = False
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_00.Ajusta_Alto_Boton = True
        Me.Num_00.Ajustar_Texto_Imagen = False
        Me.Num_00.AjustarDerechaPerderFoco = False
        Me.Num_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_00.BackColor = System.Drawing.SystemColors.Control
        Me.Num_00.BackColorTexto = System.Drawing.Color.White
        Me.Num_00.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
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
        Me.Num_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_00.Font3D_Color = System.Drawing.Color.White
        Me.Num_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_00.ForeColorTextoDisabled = System.Drawing.Color.Black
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
        Me.Num_00.Location = New System.Drawing.Point(312, 1)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.MaxLength = 10
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 3
        Me.Num_00.NumEnteros = 6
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
        Me.Num_00.Size = New System.Drawing.Size(71, 21)
        Me.Num_00.TabIndex = 18037
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = False
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "0"
        Me.Num_00.Value = 0R
        Me.Num_00.VerCero = False
        '
        'pnTotal
        '
        Me.pnTotal.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTotal.Location = New System.Drawing.Point(223, 1)
        Me.pnTotal.Name = "pnTotal"
        Me.pnTotal.Size = New System.Drawing.Size(65, 21)
        Me.pnTotal.TabIndex = 18036
        Me.pnTotal.Text = "Totales:"
        Me.pnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Location = New System.Drawing.Point(-148, -27)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1209, 640)
        Me.Panel1.TabIndex = 18047
        '
        'frmArticulosPendRec
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(941, 586)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.pnMedio)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.oBar)
        Me.Controls.Add(Me.Panel1)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmArticulosPendRec"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Artículos Pendientes de Recibir"
        Me.oBar.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnMedio.ResumeLayout(False)
        Me.pnInferior.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_08 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Private WithEvents imageList1 As System.Windows.Forms.ImageList
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents pnDesArticulo As System.Windows.Forms.Label
    Friend WithEvents pnSuperior As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Fec_01 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Fec_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents FocoG As System.Windows.Forms.ListBox
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnMedio As System.Windows.Forms.Panel
    Friend WithEvents pnInferior As System.Windows.Forms.Panel
    Friend WithEvents pnTotal As System.Windows.Forms.Label
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_01 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_02 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
End Class
