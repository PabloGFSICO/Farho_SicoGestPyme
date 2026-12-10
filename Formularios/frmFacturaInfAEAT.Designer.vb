<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFacturainfAeat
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFacturainfAeat))
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lstFichRespuesta = New System.Windows.Forms.ListBox()
        Me.Pnlista = New System.Windows.Forms.Label()
        Me.pnGrid = New System.Windows.Forms.Panel()
        Me.Tab = New SicontrolesWindowsNET.Tab.SicoTabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.Grid3 = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.Grid1 = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.Grid4 = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.Grid2 = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Pnderecha = New System.Windows.Forms.Panel()
        Me.Fec_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Fec_01 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.Foco = New System.Windows.Forms.ListBox()
        Me.pnEnvios = New System.Windows.Forms.Panel()
        Me.pnEnv_03 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.pnEnv_02 = New System.Windows.Forms.Label()
        Me.pnEnv_01 = New System.Windows.Forms.Label()
        Me.pnEnv_00 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Pnerrores = New System.Windows.Forms.Panel()
        Me.txtDesErr = New SicontrolesWindowsNET.Texto.SicoTextoMultilinea()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtCodErr = New SicontrolesWindowsNET.Texto.SicoTextoMultilinea()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Pngeneral = New System.Windows.Forms.Panel()
        Me.pnWeb = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.WebBrowser = New System.Windows.Forms.WebBrowser()
        Me.PanelPantalla = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.pnFrasLeidas = New System.Windows.Forms.Label()
        Me.txtRespuesta = New ImpresionEtiquetas.Etiquetas.CustomTextBox()
        Me.txtFra = New ImpresionEtiquetas.Etiquetas.CustomTextBox()
        Me.oBar.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnGrid.SuspendLayout()
        Me.Tab.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage5.SuspendLayout()
        CType(Me.Grid3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage4.SuspendLayout()
        CType(Me.Grid4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        CType(Me.Grid2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Pnderecha.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
        Me.pnEnvios.SuspendLayout()
        Me.Pnerrores.SuspendLayout()
        Me.Pngeneral.SuspendLayout()
        Me.pnWeb.SuspendLayout()
        Me.PanelPantalla.SuspendLayout()
        Me.SuspendLayout()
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_01, Me.btnOpciones_02, Me.btnOpciones_03, Me.btnOpciones_04}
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
        Me.oBar.Controls.Add(Me.btnOpciones_02)
        Me.oBar.Controls.Add(Me.btnOpciones_03)
        Me.oBar.Controls.Add(Me.btnOpciones_04)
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
        Me.oBar.Size = New System.Drawing.Size(1443, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 1071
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
        Me.btnOpciones_00.Location = New System.Drawing.Point(1358, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_00.TabIndex = 1073
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_00.Text = "&Fin"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_01
        '
        Me.btnOpciones_01.Ajustar_Texto_Imagen = False
        Me.btnOpciones_01.AjustesLocalizacionTexto = New System.Drawing.Point(-11, 0)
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
        Me.btnOpciones_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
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
        Me.btnOpciones_01.Image = CType(resources.GetObject("btnOpciones_01.Image"), System.Drawing.Image)
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(127, 33)
        Me.btnOpciones_01.TabIndex = 1074
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(76.17056!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(-1, 10, 81, 13)
        Me.btnOpciones_01.Text = "&Configuración"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(-9, 0)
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
        Me.btnOpciones_02.CheckState_Color = False
        Me.btnOpciones_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_02.CheckState_Usar = False
        Me.btnOpciones_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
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
        Me.btnOpciones_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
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
        Me.btnOpciones_02.Image = CType(resources.GetObject("btnOpciones_02.Image"), System.Drawing.Image)
        Me.btnOpciones_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_02.Location = New System.Drawing.Point(133, 0)
        Me.btnOpciones_02.MuestraFoco = False
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(122, 33)
        Me.btnOpciones_02.TabIndex = 1075
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(126.4762!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(-21, 10, 131, 13)
        Me.btnOpciones_02.Text = "&Marcar Todo"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.btnOpciones_02.UseVisualStyleBackColor = False
        '
        'btnOpciones_03
        '
        Me.btnOpciones_03.Ajustar_Texto_Imagen = False
        Me.btnOpciones_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnOpciones_03.BCargando = False
        Me.btnOpciones_03.BevelWidth = 0
        Me.btnOpciones_03.BotonEscalarPicture = False
        Me.btnOpciones_03.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_03.CambioSentidoDegradado = 0
        Me.btnOpciones_03.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_03.Check_Checked = False
        Me.btnOpciones_03.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_03.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_03.Check_Usar = False
        Me.btnOpciones_03.CheckState = False
        Me.btnOpciones_03.CheckState_Color = False
        Me.btnOpciones_03.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_03.CheckState_Usar = False
        Me.btnOpciones_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_03.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_03.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_03.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_03.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_03.Control_Foco = Nothing
        Me.btnOpciones_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnOpciones_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_03.Dibujar_Efecto_Hover = False
        Me.btnOpciones_03.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_03.DibujarBorde = True
        Me.btnOpciones_03.EfectoHoverDefecto = True
        Me.btnOpciones_03.EfectoPresionadoDefecto = True
        Me.btnOpciones_03.EspecialTecla = 0
        Me.btnOpciones_03.EspecialValor = Nothing
        Me.btnOpciones_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_03.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_03.HabilitaCursorAbajo = True
        Me.btnOpciones_03.HabilitaCursorArriba = True
        Me.btnOpciones_03.HabilitaEnter = False
        Me.btnOpciones_03.HabilitaTab = True
        Me.btnOpciones_03.Image = CType(resources.GetObject("btnOpciones_03.Image"), System.Drawing.Image)
        Me.btnOpciones_03.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_03.Location = New System.Drawing.Point(261, 0)
        Me.btnOpciones_03.MuestraFoco = False
        Me.btnOpciones_03.Multilinea = False
        Me.btnOpciones_03.Name = "btnOpciones_03"
        Me.btnOpciones_03.Orden = Nothing
        Me.btnOpciones_03.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_03.Size = New System.Drawing.Size(152, 33)
        Me.btnOpciones_03.TabIndex = 1076
        Me.btnOpciones_03.Tag1 = Nothing
        Me.btnOpciones_03.TamCajaEnter = New System.Drawing.SizeF(105.4269!, 14.74365!)
        Me.btnOpciones_03.TamCajaEnterRc = New System.Drawing.Rectangle(16, 9, 110, 14)
        Me.btnOpciones_03.Text = "&Desmarca Todo"
        Me.btnOpciones_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_03.Texto2 = ""
        Me.btnOpciones_03.TextoArribaAbajo = False
        Me.btnOpciones_03.UseVisualStyleBackColor = False
        '
        'btnOpciones_04
        '
        Me.btnOpciones_04.Ajustar_Texto_Imagen = False
        Me.btnOpciones_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.btnOpciones_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnOpciones_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_04.Dibujar_Efecto_Hover = False
        Me.btnOpciones_04.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_04.DibujarBorde = True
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
        Me.btnOpciones_04.Image = CType(resources.GetObject("btnOpciones_04.Image"), System.Drawing.Image)
        Me.btnOpciones_04.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_04.Location = New System.Drawing.Point(419, 0)
        Me.btnOpciones_04.MuestraFoco = False
        Me.btnOpciones_04.Multilinea = False
        Me.btnOpciones_04.Name = "btnOpciones_04"
        Me.btnOpciones_04.Orden = Nothing
        Me.btnOpciones_04.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_04.Size = New System.Drawing.Size(134, 33)
        Me.btnOpciones_04.TabIndex = 1077
        Me.btnOpciones_04.Tag1 = Nothing
        Me.btnOpciones_04.TamCajaEnter = New System.Drawing.SizeF(95.31314!, 14.74365!)
        Me.btnOpciones_04.TamCajaEnterRc = New System.Drawing.Rectangle(19, 9, 100, 14)
        Me.btnOpciones_04.Text = "&Otra Consulta"
        Me.btnOpciones_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_04.Texto2 = ""
        Me.btnOpciones_04.TextoArribaAbajo = False
        Me.btnOpciones_04.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Btn_01.BCargando = False
        Me.Btn_01.BevelWidth = 1
        Me.Btn_01.BotonEscalarPicture = False
        Me.Btn_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_01.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_01.Dibujar_Efecto_Hover = False
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = False
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Top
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
        Me.Btn_01.HabilitaEnter = False
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_01.Location = New System.Drawing.Point(0, 0)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(321, 66)
        Me.Btn_01.TabIndex = 18040
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_01.Text = "&Generar Facturas XML"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Btn_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_02.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = False
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = False
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_02.EfectoHoverDefecto = True
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = False
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_02.Location = New System.Drawing.Point(0, 66)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(321, 66)
        Me.Btn_02.TabIndex = 18041
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_02.Text = "&Enviar XML"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'Btn_03
        '
        Me.Btn_03.Ajustar_Texto_Imagen = False
        Me.Btn_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Btn_03.BCargando = False
        Me.Btn_03.BevelWidth = 1
        Me.Btn_03.BotonEscalarPicture = False
        Me.Btn_03.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_03.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Dibujar_Efecto_Hover = False
        Me.Btn_03.Dibujar_Efecto_Presionado = True
        Me.Btn_03.DibujarBorde = False
        Me.Btn_03.Dock = System.Windows.Forms.DockStyle.Top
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
        Me.Btn_03.Image = CType(resources.GetObject("Btn_03.Image"), System.Drawing.Image)
        Me.Btn_03.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_03.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_03.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_03.Location = New System.Drawing.Point(0, 132)
        Me.Btn_03.MuestraFoco = False
        Me.Btn_03.Multilinea = True
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(321, 66)
        Me.Btn_03.TabIndex = 18042
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_03.Text = "Marcar como Enviadas Fras Seleccionadas"
        Me.Btn_03.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.Btn_04.Dibujar_Efecto_Hover = False
        Me.Btn_04.Dibujar_Efecto_Presionado = True
        Me.Btn_04.DibujarBorde = False
        Me.Btn_04.Dock = System.Windows.Forms.DockStyle.Top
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
        Me.Btn_04.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_04.Location = New System.Drawing.Point(0, 198)
        Me.Btn_04.MuestraFoco = False
        Me.Btn_04.Multilinea = True
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(321, 66)
        Me.Btn_04.TabIndex = 18043
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_04.Text = "E&nvios Erroneos"
        Me.Btn_04.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
        Me.Btn_04.Visible = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Panel1)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(0, 264)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(321, 412)
        Me.GroupBox2.TabIndex = 18047
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Ficheros Respuesta"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lstFichRespuesta)
        Me.Panel1.Controls.Add(Me.Pnlista)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 17)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(315, 392)
        Me.Panel1.TabIndex = 18038
        '
        'lstFichRespuesta
        '
        Me.lstFichRespuesta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstFichRespuesta.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstFichRespuesta.FormattingEnabled = True
        Me.lstFichRespuesta.Location = New System.Drawing.Point(0, 21)
        Me.lstFichRespuesta.Name = "lstFichRespuesta"
        Me.lstFichRespuesta.Size = New System.Drawing.Size(315, 371)
        Me.lstFichRespuesta.TabIndex = 18038
        '
        'Pnlista
        '
        Me.Pnlista.BackColor = System.Drawing.Color.Blue
        Me.Pnlista.Dock = System.Windows.Forms.DockStyle.Top
        Me.Pnlista.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pnlista.ForeColor = System.Drawing.Color.White
        Me.Pnlista.Location = New System.Drawing.Point(0, 0)
        Me.Pnlista.Name = "Pnlista"
        Me.Pnlista.Size = New System.Drawing.Size(315, 21)
        Me.Pnlista.TabIndex = 18039
        Me.Pnlista.Text = "Factura         Fecha            Hora"
        Me.Pnlista.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnGrid
        '
        Me.pnGrid.Controls.Add(Me.Tab)
        Me.pnGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnGrid.Location = New System.Drawing.Point(0, 45)
        Me.pnGrid.Name = "pnGrid"
        Me.pnGrid.Size = New System.Drawing.Size(1122, 496)
        Me.pnGrid.TabIndex = 15076
        '
        'Tab
        '
        Me.Tab.AplicarDegradado = False
        Me.Tab.Appearance = System.Windows.Forms.TabAppearance.FlatButtons
        Me.Tab.BackColorTexto = System.Drawing.SystemColors.Control
        Me.Tab.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Tab.Color_EfectoPresionado = System.Drawing.Color.Blue
        Me.Tab.Color_Personalizado_Fin = System.Drawing.Color.Silver
        Me.Tab.Color_Personalizado_Fin_Disabled = System.Drawing.Color.Silver
        Me.Tab.Color_Personalizado_Ini = System.Drawing.Color.White
        Me.Tab.Color_Personalizado_Ini_Disabled = System.Drawing.Color.White
        Me.Tab.Controls.Add(Me.TabPage1)
        Me.Tab.Controls.Add(Me.TabPage5)
        Me.Tab.Controls.Add(Me.TabPage2)
        Me.Tab.Controls.Add(Me.TabPage4)
        Me.Tab.Controls.Add(Me.TabPage3)
        Me.Tab.Dibujar_Efecto_Presionado = True
        Me.Tab.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Tab.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed
        Me.Tab.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab.ForeColorTexto = System.Drawing.Color.Black
        Me.Tab.ForeColorTextoDisabled = System.Drawing.Color.Gray
        Me.Tab.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Tab.ItemSize = New System.Drawing.Size(70, 30)
        Me.Tab.Location = New System.Drawing.Point(0, 0)
        Me.Tab.Name = "Tab"
        Me.Tab.PaddingTabButton = New System.Windows.Forms.Padding(1)
        Me.Tab.SelectedIndex = 0
        Me.Tab.Size = New System.Drawing.Size(1122, 496)
        Me.Tab.TabIndex = 1071
        Me.Tab.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage1.Controls.Add(Me.Grid)
        Me.TabPage1.Location = New System.Drawing.Point(4, 34)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1114, 458)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Ventas"
        '
        'Grid
        '
        Me.Grid.AutoResize = True
        Me.Grid.AutoSearchDelay = 2.0R
        Me.Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Grid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid.Location = New System.Drawing.Point(3, 3)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Size = New System.Drawing.Size(1108, 452)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 15076
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'TabPage5
        '
        Me.TabPage5.Controls.Add(Me.Grid3)
        Me.TabPage5.Location = New System.Drawing.Point(4, 34)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Size = New System.Drawing.Size(1114, 458)
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "Ventas extranjero"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'Grid3
        '
        Me.Grid3.AutoResize = True
        Me.Grid3.AutoSearchDelay = 2.0R
        Me.Grid3.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid3.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Grid3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid3.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid3.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid3.Location = New System.Drawing.Point(0, 0)
        Me.Grid3.Name = "Grid3"
        Me.Grid3.NodeClosedPicture = Nothing
        Me.Grid3.NodeOpenPicture = Nothing
        Me.Grid3.OutlineCol = -1
        Me.Grid3.Size = New System.Drawing.Size(1114, 458)
        Me.Grid3.StyleInfo = resources.GetString("Grid3.StyleInfo")
        Me.Grid3.TabIndex = 15079
        Me.Grid3.TreeColor = System.Drawing.Color.DarkGray
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage2.Controls.Add(Me.Grid1)
        Me.TabPage2.Location = New System.Drawing.Point(4, 34)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1114, 458)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Compras"
        '
        'Grid1
        '
        Me.Grid1.AutoResize = True
        Me.Grid1.AutoSearchDelay = 2.0R
        Me.Grid1.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid1.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Grid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid1.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid1.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid1.Location = New System.Drawing.Point(3, 3)
        Me.Grid1.Name = "Grid1"
        Me.Grid1.NodeClosedPicture = Nothing
        Me.Grid1.NodeOpenPicture = Nothing
        Me.Grid1.OutlineCol = -1
        Me.Grid1.Size = New System.Drawing.Size(1108, 452)
        Me.Grid1.StyleInfo = resources.GetString("Grid1.StyleInfo")
        Me.Grid1.TabIndex = 15077
        Me.Grid1.TreeColor = System.Drawing.Color.DarkGray
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.Grid4)
        Me.TabPage4.Location = New System.Drawing.Point(4, 34)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Size = New System.Drawing.Size(1114, 458)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Compras Intracomunitarias"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'Grid4
        '
        Me.Grid4.AutoResize = True
        Me.Grid4.AutoSearchDelay = 2.0R
        Me.Grid4.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid4.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Grid4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid4.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid4.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid4.Location = New System.Drawing.Point(0, 0)
        Me.Grid4.Name = "Grid4"
        Me.Grid4.NodeClosedPicture = Nothing
        Me.Grid4.NodeOpenPicture = Nothing
        Me.Grid4.OutlineCol = -1
        Me.Grid4.Size = New System.Drawing.Size(1114, 458)
        Me.Grid4.StyleInfo = resources.GetString("Grid4.StyleInfo")
        Me.Grid4.TabIndex = 15078
        Me.Grid4.TreeColor = System.Drawing.Color.DarkGray
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage3.Controls.Add(Me.Grid2)
        Me.TabPage3.Location = New System.Drawing.Point(4, 34)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1114, 458)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Bienes Inversión"
        '
        'Grid2
        '
        Me.Grid2.AutoResize = True
        Me.Grid2.AutoSearchDelay = 2.0R
        Me.Grid2.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid2.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Grid2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid2.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid2.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid2.Location = New System.Drawing.Point(3, 3)
        Me.Grid2.Name = "Grid2"
        Me.Grid2.NodeClosedPicture = Nothing
        Me.Grid2.NodeOpenPicture = Nothing
        Me.Grid2.OutlineCol = -1
        Me.Grid2.Size = New System.Drawing.Size(1108, 452)
        Me.Grid2.StyleInfo = resources.GetString("Grid2.StyleInfo")
        Me.Grid2.TabIndex = 15078
        Me.Grid2.TreeColor = System.Drawing.Color.DarkGray
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "CheckNo24x24.png")
        Me.ImageList1.Images.SetKeyName(1, "CheckOk24x24.png")
        Me.ImageList1.Images.SetKeyName(2, "Blanco16x16.png")
        Me.ImageList1.Images.SetKeyName(3, "CheckCancel16x16.png")
        Me.ImageList1.Images.SetKeyName(4, "marcaxlm16x16.png")
        '
        'Pnderecha
        '
        Me.Pnderecha.Controls.Add(Me.GroupBox2)
        Me.Pnderecha.Controls.Add(Me.Btn_04)
        Me.Pnderecha.Controls.Add(Me.Btn_03)
        Me.Pnderecha.Controls.Add(Me.Btn_02)
        Me.Pnderecha.Controls.Add(Me.Btn_01)
        Me.Pnderecha.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Pnderecha.Location = New System.Drawing.Point(1122, 33)
        Me.Pnderecha.Name = "Pnderecha"
        Me.Pnderecha.Size = New System.Drawing.Size(321, 694)
        Me.Pnderecha.TabIndex = 15077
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
        Me.Fec_00.HabilitaCursorArriba = False
        Me.Fec_00.HabilitaEnter = True
        Me.Fec_00.HabilitaTab = True
        Me.Fec_00.HeightAutoajuste = False
        Me.Fec_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Fec_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Fec_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Fec_00.Insert = True
        Me.Fec_00.Location = New System.Drawing.Point(96, 12)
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
        Me.Fec_00.TabIndex = 0
        Me.Fec_00.Tag1 = Nothing
        Me.Fec_00.Text = "/  /"
        Me.Fec_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.Texto_Boton = "..."
        Me.Fec_00.Texto_Enabled = True
        Me.Fec_00.UsarImagenPorDefecto = False
        Me.Fec_00.VacioValorPorDefecto = Nothing
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 21)
        Me.Label1.TabIndex = 18035
        Me.Label1.Text = "Desde Fecha"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Fec_01.Location = New System.Drawing.Point(274, 12)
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
        Me.Fec_01.TabIndex = 1
        Me.Fec_01.Tag1 = Nothing
        Me.Fec_01.Text = "/  /"
        Me.Fec_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.Texto_Boton = "..."
        Me.Fec_01.Texto_Enabled = True
        Me.Fec_01.UsarImagenPorDefecto = False
        Me.Fec_01.VacioValorPorDefecto = Nothing
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(190, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 21)
        Me.Label2.TabIndex = 18037
        Me.Label2.Text = "Hasta Fecha"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Btn_00.Location = New System.Drawing.Point(360, 11)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(85, 24)
        Me.Btn_00.TabIndex = 2
        Me.Btn_00.TabStop = False
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_00.Text = "Buscar"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.Foco)
        Me.pnSuperior.Controls.Add(Me.pnEnvios)
        Me.pnSuperior.Controls.Add(Me.Btn_00)
        Me.pnSuperior.Controls.Add(Me.Label2)
        Me.pnSuperior.Controls.Add(Me.Fec_01)
        Me.pnSuperior.Controls.Add(Me.Label1)
        Me.pnSuperior.Controls.Add(Me.Fec_00)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(1122, 45)
        Me.pnSuperior.TabIndex = 1070
        '
        'Foco
        '
        Me.Foco.BackColor = System.Drawing.SystemColors.Control
        Me.Foco.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Foco.FormattingEnabled = True
        Me.Foco.Location = New System.Drawing.Point(371, 28)
        Me.Foco.Name = "Foco"
        Me.Foco.Size = New System.Drawing.Size(58, 17)
        Me.Foco.TabIndex = 2
        '
        'pnEnvios
        '
        Me.pnEnvios.Controls.Add(Me.pnEnv_03)
        Me.pnEnvios.Controls.Add(Me.Label9)
        Me.pnEnvios.Controls.Add(Me.pnEnv_02)
        Me.pnEnvios.Controls.Add(Me.pnEnv_01)
        Me.pnEnvios.Controls.Add(Me.pnEnv_00)
        Me.pnEnvios.Controls.Add(Me.Label5)
        Me.pnEnvios.Controls.Add(Me.Label4)
        Me.pnEnvios.Controls.Add(Me.Label3)
        Me.pnEnvios.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnEnvios.Location = New System.Drawing.Point(451, 0)
        Me.pnEnvios.Name = "pnEnvios"
        Me.pnEnvios.Size = New System.Drawing.Size(671, 45)
        Me.pnEnvios.TabIndex = 18038
        '
        'pnEnv_03
        '
        Me.pnEnv_03.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnEnv_03.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnEnv_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEnv_03.Location = New System.Drawing.Point(157, 12)
        Me.pnEnv_03.Name = "pnEnv_03"
        Me.pnEnv_03.Size = New System.Drawing.Size(46, 21)
        Me.pnEnv_03.TabIndex = 18043
        Me.pnEnv_03.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(35, 12)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(127, 21)
        Me.Label9.TabIndex = 18042
        Me.Label9.Text = "Reg. Seleccionados"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnEnv_02
        '
        Me.pnEnv_02.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnEnv_02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnEnv_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEnv_02.ForeColor = System.Drawing.Color.Red
        Me.pnEnv_02.Location = New System.Drawing.Point(618, 12)
        Me.pnEnv_02.Name = "pnEnv_02"
        Me.pnEnv_02.Size = New System.Drawing.Size(46, 21)
        Me.pnEnv_02.TabIndex = 18041
        Me.pnEnv_02.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnEnv_01
        '
        Me.pnEnv_01.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnEnv_01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnEnv_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEnv_01.ForeColor = System.Drawing.Color.Green
        Me.pnEnv_01.Location = New System.Drawing.Point(467, 12)
        Me.pnEnv_01.Name = "pnEnv_01"
        Me.pnEnv_01.Size = New System.Drawing.Size(46, 21)
        Me.pnEnv_01.TabIndex = 18040
        Me.pnEnv_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnEnv_00
        '
        Me.pnEnv_00.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnEnv_00.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnEnv_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEnv_00.Location = New System.Drawing.Point(312, 12)
        Me.pnEnv_00.Name = "pnEnv_00"
        Me.pnEnv_00.Size = New System.Drawing.Size(46, 21)
        Me.pnEnv_00.TabIndex = 18039
        Me.pnEnv_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label5
        '
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(512, 12)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(107, 21)
        Me.Label5.TabIndex = 18038
        Me.Label5.Text = "Envios Erroneos"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(357, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(111, 21)
        Me.Label4.TabIndex = 18037
        Me.Label4.Text = "Envios Correctos"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(202, 12)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(111, 21)
        Me.Label3.TabIndex = 18036
        Me.Label3.Text = "Fras. Procesadas"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Pnerrores
        '
        Me.Pnerrores.Controls.Add(Me.txtDesErr)
        Me.Pnerrores.Controls.Add(Me.Label8)
        Me.Pnerrores.Controls.Add(Me.txtCodErr)
        Me.Pnerrores.Controls.Add(Me.Label7)
        Me.Pnerrores.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Pnerrores.Location = New System.Drawing.Point(0, 541)
        Me.Pnerrores.Name = "Pnerrores"
        Me.Pnerrores.Size = New System.Drawing.Size(1122, 153)
        Me.Pnerrores.TabIndex = 15078
        '
        'txtDesErr
        '
        Me.txtDesErr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesErr.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.txtDesErr.CaretaAlto = 13
        Me.txtDesErr.CaretaAncho = 1
        Me.txtDesErr.Control_Foco = Nothing
        Me.txtDesErr.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.txtDesErr.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.txtDesErr.EOLTab = True
        Me.txtDesErr.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.txtDesErr.FocusSelect = False
        Me.txtDesErr.Location = New System.Drawing.Point(121, 68)
        Me.txtDesErr.Multiline = True
        Me.txtDesErr.Name = "txtDesErr"
        Me.txtDesErr.Read_Only = False
        Me.txtDesErr.Size = New System.Drawing.Size(969, 73)
        Me.txtDesErr.TabIndex = 18040
        Me.txtDesErr.Texto_Enabled = True
        '
        'Label8
        '
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(4, 68)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(111, 21)
        Me.Label8.TabIndex = 18039
        Me.Label8.Text = "Descripcion Error"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtCodErr
        '
        Me.txtCodErr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodErr.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.txtCodErr.CaretaAlto = 13
        Me.txtCodErr.CaretaAncho = 1
        Me.txtCodErr.Control_Foco = Nothing
        Me.txtCodErr.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.txtCodErr.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.txtCodErr.EOLTab = True
        Me.txtCodErr.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.txtCodErr.FocusSelect = False
        Me.txtCodErr.Location = New System.Drawing.Point(121, 3)
        Me.txtCodErr.Multiline = True
        Me.txtCodErr.Name = "txtCodErr"
        Me.txtCodErr.Read_Only = False
        Me.txtCodErr.Size = New System.Drawing.Size(969, 57)
        Me.txtCodErr.TabIndex = 18038
        Me.txtCodErr.Texto_Enabled = True
        '
        'Label7
        '
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(4, 4)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(111, 21)
        Me.Label7.TabIndex = 18037
        Me.Label7.Text = "Código Error"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Pngeneral
        '
        Me.Pngeneral.Controls.Add(Me.pnGrid)
        Me.Pngeneral.Controls.Add(Me.pnSuperior)
        Me.Pngeneral.Controls.Add(Me.Pnerrores)
        Me.Pngeneral.Dock = System.Windows.Forms.DockStyle.Left
        Me.Pngeneral.Location = New System.Drawing.Point(0, 33)
        Me.Pngeneral.Name = "Pngeneral"
        Me.Pngeneral.Size = New System.Drawing.Size(1122, 694)
        Me.Pngeneral.TabIndex = 15079
        '
        'pnWeb
        '
        Me.pnWeb.Ajustar_Fondo = False
        Me.pnWeb.Ajustar_Texto_Imagen = False
        Me.pnWeb.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnWeb.AutoCentrado = False
        Me.pnWeb.BCargando = False
        Me.pnWeb.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnWeb.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnWeb.BevelWidth = 0
        Me.pnWeb.Color_Form_Fin = System.Drawing.Color.Red
        Me.pnWeb.Color_Form_Ini = System.Drawing.Color.Red
        Me.pnWeb.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnWeb.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnWeb.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnWeb.Controls.Add(Me.WebBrowser)
        Me.pnWeb.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnWeb.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnWeb.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnWeb.Font3D_Color = System.Drawing.Color.Empty
        Me.pnWeb.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnWeb.FontCaption_Color = System.Drawing.Color.White
        Me.pnWeb.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnWeb.ForeColor = System.Drawing.Color.Blue
        Me.pnWeb.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnWeb.FormAnchoBarra = 20
        Me.pnWeb.FormBotonCerrar = True
        Me.pnWeb.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnWeb.GradosGiro_Texto = 0!
        Me.pnWeb.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnWeb.Location = New System.Drawing.Point(1463, 345)
        Me.pnWeb.Multilinea = False
        Me.pnWeb.Name = "pnWeb"
        Me.pnWeb.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.pnWeb.Personalizado = Nothing
        Me.pnWeb.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnWeb.SimilForm = True
        Me.pnWeb.Size = New System.Drawing.Size(329, 157)
        Me.pnWeb.StreechImagen = False
        Me.pnWeb.TabIndex = 15135
        Me.pnWeb.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnWeb.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.pnWeb.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.pnWeb.Texto = ""
        Me.pnWeb.Texto_SimilForm = ""
        Me.pnWeb.Timer_Activo = False
        Me.pnWeb.Timer_Tiempo = 500
        Me.pnWeb.XPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        '
        'WebBrowser
        '
        Me.WebBrowser.Location = New System.Drawing.Point(11, 23)
        Me.WebBrowser.MinimumSize = New System.Drawing.Size(20, 20)
        Me.WebBrowser.Name = "WebBrowser"
        Me.WebBrowser.Size = New System.Drawing.Size(314, 119)
        Me.WebBrowser.TabIndex = 1001
        '
        'PanelPantalla
        '
        Me.PanelPantalla.Ajustar_Fondo = False
        Me.PanelPantalla.Ajustar_Texto_Imagen = False
        Me.PanelPantalla.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.PanelPantalla.AutoCentrado = False
        Me.PanelPantalla.BCargando = False
        Me.PanelPantalla.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PanelPantalla.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PanelPantalla.BevelWidth = 0
        Me.PanelPantalla.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.PanelPantalla.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.PanelPantalla.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.PanelPantalla.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.PanelPantalla.Color_Solido = System.Drawing.SystemColors.Control
        Me.PanelPantalla.Controls.Add(Me.pnFrasLeidas)
        Me.PanelPantalla.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.PanelPantalla.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPantalla.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.PanelPantalla.Font3D_Color = System.Drawing.Color.Empty
        Me.PanelPantalla.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPantalla.FontCaption_Color = System.Drawing.Color.White
        Me.PanelPantalla.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPantalla.ForeColor = System.Drawing.Color.Blue
        Me.PanelPantalla.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.PanelPantalla.FormAnchoBarra = 20
        Me.PanelPantalla.FormBotonCerrar = False
        Me.PanelPantalla.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.PanelPantalla.GradosGiro_Texto = 0!
        Me.PanelPantalla.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.PanelPantalla.Location = New System.Drawing.Point(1463, 250)
        Me.PanelPantalla.Multilinea = False
        Me.PanelPantalla.Name = "PanelPantalla"
        Me.PanelPantalla.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.PanelPantalla.Personalizado = Nothing
        Me.PanelPantalla.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPantalla.SimilForm = True
        Me.PanelPantalla.Size = New System.Drawing.Size(318, 89)
        Me.PanelPantalla.StreechImagen = False
        Me.PanelPantalla.TabIndex = 15136
        Me.PanelPantalla.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.PanelPantalla.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.PanelPantalla.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.PanelPantalla.Texto = "Generando XML"
        Me.PanelPantalla.Texto_SimilForm = "Proceso en Curso....."
        Me.PanelPantalla.Timer_Activo = False
        Me.PanelPantalla.Timer_Tiempo = 500
        Me.PanelPantalla.XPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        '
        'pnFrasLeidas
        '
        Me.pnFrasLeidas.BackColor = System.Drawing.SystemColors.Control
        Me.pnFrasLeidas.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnFrasLeidas.Location = New System.Drawing.Point(90, 64)
        Me.pnFrasLeidas.Name = "pnFrasLeidas"
        Me.pnFrasLeidas.Size = New System.Drawing.Size(143, 21)
        Me.pnFrasLeidas.TabIndex = 18040
        Me.pnFrasLeidas.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtRespuesta
        '
        Me.txtRespuesta.BorderColor = System.Drawing.Color.Black
        Me.txtRespuesta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRespuesta.Location = New System.Drawing.Point(1454, 145)
        Me.txtRespuesta.Multiline = True
        Me.txtRespuesta.Name = "txtRespuesta"
        Me.txtRespuesta.PosicionZIndex = 0
        Me.txtRespuesta.Size = New System.Drawing.Size(331, 90)
        Me.txtRespuesta.TabIndex = 15134
        Me.txtRespuesta.TagObject = CType(resources.GetObject("txtRespuesta.TagObject"), Object)
        '
        'txtFra
        '
        Me.txtFra.BorderColor = System.Drawing.Color.Black
        Me.txtFra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFra.Location = New System.Drawing.Point(1443, 49)
        Me.txtFra.Multiline = True
        Me.txtFra.Name = "txtFra"
        Me.txtFra.PosicionZIndex = 0
        Me.txtFra.Size = New System.Drawing.Size(331, 90)
        Me.txtFra.TabIndex = 15133
        Me.txtFra.TagObject = CType(resources.GetObject("txtFra.TagObject"), Object)
        '
        'frmFacturainfAeat
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1443, 727)
        Me.Controls.Add(Me.pnWeb)
        Me.Controls.Add(Me.PanelPantalla)
        Me.Controls.Add(Me.txtRespuesta)
        Me.Controls.Add(Me.txtFra)
        Me.Controls.Add(Me.Pnderecha)
        Me.Controls.Add(Me.Pngeneral)
        Me.Controls.Add(Me.oBar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmFacturainfAeat"
        Me.Text = "Suministro Inmediato Informacion AEAT"
        Me.oBar.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnGrid.ResumeLayout(False)
        Me.Tab.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage5.ResumeLayout(False)
        CType(Me.Grid3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage4.ResumeLayout(False)
        CType(Me.Grid4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        CType(Me.Grid2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Pnderecha.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.pnEnvios.ResumeLayout(False)
        Me.Pnerrores.ResumeLayout(False)
        Me.Pnerrores.PerformLayout()
        Me.Pngeneral.ResumeLayout(False)
        Me.pnWeb.ResumeLayout(False)
        Me.PanelPantalla.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents pnGrid As Panel
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Pnderecha As Panel
    Friend WithEvents Tab As SicontrolesWindowsNET.Tab.SicoTabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Grid1 As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents btnOpciones_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents pnEnvios As Panel
    Friend WithEvents pnEnv_02 As Label
    Friend WithEvents pnEnv_01 As Label
    Friend WithEvents pnEnv_00 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label2 As Label
    Friend WithEvents Fec_01 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Label1 As Label
    Friend WithEvents Fec_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Pnerrores As Panel
    Friend WithEvents txtDesErr As SicontrolesWindowsNET.Texto.SicoTextoMultilinea
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCodErr As SicontrolesWindowsNET.Texto.SicoTextoMultilinea
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Pnlista As Label
    Friend WithEvents lstFichRespuesta As ListBox
    Friend WithEvents Pngeneral As Panel
    Friend WithEvents pnWeb As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents WebBrowser As WebBrowser
    Friend WithEvents PanelPantalla As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents txtRespuesta As ImpresionEtiquetas.Etiquetas.CustomTextBox
    Friend WithEvents txtFra As ImpresionEtiquetas.Etiquetas.CustomTextBox
    Friend WithEvents pnFrasLeidas As Label
    Friend WithEvents Grid2 As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents Grid4 As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Grid3 As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnEnv_03 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Foco As ListBox
End Class
