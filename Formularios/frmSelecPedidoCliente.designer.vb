<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSelecPedidoCliente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSelecPedidoCliente))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnProveedor = New System.Windows.Forms.Label()
        Me.GridPedidos = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.SicoGroupBox5 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Opt_01 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_00 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.GridDetalle = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnDetalle = New System.Windows.Forms.Label()
        Me.oBar.SuspendLayout()
        CType(Me.GridPedidos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnSuperior.SuspendLayout()
        Me.SicoGroupBox5.SuspendLayout()
        Me.pnInferior.SuspendLayout()
        CType(Me.GridDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.oBar.SeparacionBotones = 3
        Me.oBar.SimilForm = False
        Me.oBar.Size = New System.Drawing.Size(872, 33)
        Me.oBar.StreechImagen = False
        Me.oBar.TabIndex = 100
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
        Me.btnOpciones_00.Size = New System.Drawing.Size(101, 33)
        Me.btnOpciones_00.TabIndex = 102
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.btnOpciones_00.Text = "&Seleccionar"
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
        Me.btnOpciones_01.Location = New System.Drawing.Point(787, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_01.TabIndex = 103
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 21)
        Me.Label3.TabIndex = 18014
        Me.Label3.Text = "Cliente"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnProveedor
        '
        Me.pnProveedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnProveedor.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnProveedor.ForeColor = System.Drawing.Color.Blue
        Me.pnProveedor.Location = New System.Drawing.Point(77, 14)
        Me.pnProveedor.Name = "pnProveedor"
        Me.pnProveedor.Size = New System.Drawing.Size(437, 21)
        Me.pnProveedor.TabIndex = 18015
        Me.pnProveedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GridPedidos
        '
        Me.GridPedidos.AutoResize = True
        Me.GridPedidos.AutoSearchDelay = 2.0R
        Me.GridPedidos.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridPedidos.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridPedidos.Cols = 4
        Me.GridPedidos.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.GridPedidos.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridPedidos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridPedidos.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridPedidos.Location = New System.Drawing.Point(0, 47)
        Me.GridPedidos.Name = "GridPedidos"
        Me.GridPedidos.NodeClosedPicture = Nothing
        Me.GridPedidos.NodeOpenPicture = Nothing
        Me.GridPedidos.OutlineCol = -1
        Me.GridPedidos.Size = New System.Drawing.Size(869, 176)
        Me.GridPedidos.StyleInfo = resources.GetString("GridPedidos.StyleInfo")
        Me.GridPedidos.TabIndex = 0
        Me.GridPedidos.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.SicoGroupBox5)
        Me.pnSuperior.Controls.Add(Me.GridPedidos)
        Me.pnSuperior.Controls.Add(Me.pnProveedor)
        Me.pnSuperior.Controls.Add(Me.Label3)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 33)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(872, 223)
        Me.pnSuperior.TabIndex = 18026
        '
        'SicoGroupBox5
        '
        Me.SicoGroupBox5.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox5.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox5.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox5.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox5.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox5.Controls.Add(Me.Label1)
        Me.SicoGroupBox5.Controls.Add(Me.Opt_01)
        Me.SicoGroupBox5.Controls.Add(Me.Opt_00)
        Me.SicoGroupBox5.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox5.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox5.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox5.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox5.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox5.Location = New System.Drawing.Point(520, 6)
        Me.SicoGroupBox5.Name = "SicoGroupBox5"
        Me.SicoGroupBox5.Orden = Nothing
        Me.SicoGroupBox5.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox5.Size = New System.Drawing.Size(345, 36)
        Me.SicoGroupBox5.TabIndex = 18016
        Me.SicoGroupBox5.Tag1 = Nothing
        Me.SicoGroupBox5.Texto = ""
        Me.SicoGroupBox5.Visible = False
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(8, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 19)
        Me.Label1.TabIndex = 18016
        Me.Label1.Text = "Mostrar:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Opt_01
        '
        Me.Opt_01.Activo = True
        Me.Opt_01.Ajustar_Option_Texto = False
        Me.Opt_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_01.Aplicar_Borde3D = False
        Me.Opt_01.AplicarBackColorDisable = False
        Me.Opt_01.AplicarDegradado = False
        Me.Opt_01.AplicarDegradadoFondo = False
        Me.Opt_01.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_01.CambioSentidoDegradado = 0
        Me.Opt_01.Checked = True
        Me.Opt_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_01.Control_Foco = Nothing
        Me.Opt_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_01.DownPicture = Nothing
        Me.Opt_01.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_01.EspecialTecla = 0
        Me.Opt_01.EspecialValor = Nothing
        Me.Opt_01.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_01.EtiquetaEscalarPicture = False
        Me.Opt_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_01.Font3D_Color = System.Drawing.Color.White
        Me.Opt_01.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_01.HabilitaCursorAbajo = True
        Me.Opt_01.HabilitaCursorArriba = True
        Me.Opt_01.HabilitaEnter = True
        Me.Opt_01.HabilitaTab = False
        Me.Opt_01.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_01.Location = New System.Drawing.Point(177, 8)
        Me.Opt_01.MostrarHoverColor = True
        Me.Opt_01.Multilinea = False
        Me.Opt_01.Name = "Opt_01"
        Me.Opt_01.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_01.OptionAnchoCircle = 6
        Me.Opt_01.OptionAplicarBackColorDisable = False
        Me.Opt_01.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_01.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_01.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_01.OptionColor = System.Drawing.Color.White
        Me.Opt_01.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_01.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_01.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_01.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_01.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_01.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_01.Orden = Nothing
        Me.Opt_01.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_01.Size = New System.Drawing.Size(158, 20)
        Me.Opt_01.TabIndex = 7
        Me.Opt_01.Tag1 = Nothing
        Me.Opt_01.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_01.Texto = "En Expedición"
        Me.Opt_01.UpPicture = Nothing
        '
        'Opt_00
        '
        Me.Opt_00.Activo = True
        Me.Opt_00.Ajustar_Option_Texto = False
        Me.Opt_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_00.Aplicar_Borde3D = False
        Me.Opt_00.AplicarBackColorDisable = False
        Me.Opt_00.AplicarDegradado = False
        Me.Opt_00.AplicarDegradadoFondo = False
        Me.Opt_00.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_00.CambioSentidoDegradado = 0
        Me.Opt_00.Checked = False
        Me.Opt_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_00.Control_Foco = Nothing
        Me.Opt_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_00.DownPicture = Nothing
        Me.Opt_00.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_00.EspecialTecla = 0
        Me.Opt_00.EspecialValor = Nothing
        Me.Opt_00.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_00.EtiquetaEscalarPicture = False
        Me.Opt_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_00.Font3D_Color = System.Drawing.Color.White
        Me.Opt_00.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_00.HabilitaCursorAbajo = True
        Me.Opt_00.HabilitaCursorArriba = True
        Me.Opt_00.HabilitaEnter = True
        Me.Opt_00.HabilitaTab = False
        Me.Opt_00.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_00.Location = New System.Drawing.Point(73, 8)
        Me.Opt_00.MostrarHoverColor = True
        Me.Opt_00.Multilinea = False
        Me.Opt_00.Name = "Opt_00"
        Me.Opt_00.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_00.OptionAnchoCircle = 6
        Me.Opt_00.OptionAplicarBackColorDisable = False
        Me.Opt_00.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_00.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_00.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_00.OptionColor = System.Drawing.Color.White
        Me.Opt_00.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_00.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_00.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_00.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_00.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_00.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_00.Orden = Nothing
        Me.Opt_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_00.Size = New System.Drawing.Size(98, 20)
        Me.Opt_00.TabIndex = 6
        Me.Opt_00.Tag1 = Nothing
        Me.Opt_00.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_00.Texto = "Preparados"
        Me.Opt_00.UpPicture = Nothing
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.GridDetalle)
        Me.pnInferior.Controls.Add(Me.pnDetalle)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnInferior.Location = New System.Drawing.Point(0, 256)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(872, 330)
        Me.pnInferior.TabIndex = 18027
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
        Me.GridDetalle.Size = New System.Drawing.Size(872, 304)
        Me.GridDetalle.StyleInfo = resources.GetString("GridDetalle.StyleInfo")
        Me.GridDetalle.TabIndex = 1
        Me.GridDetalle.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnDetalle
        '
        Me.pnDetalle.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDetalle.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnDetalle.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDetalle.ForeColor = System.Drawing.Color.White
        Me.pnDetalle.Location = New System.Drawing.Point(0, 0)
        Me.pnDetalle.Name = "pnDetalle"
        Me.pnDetalle.Size = New System.Drawing.Size(872, 26)
        Me.pnDetalle.TabIndex = 18026
        Me.pnDetalle.Text = "Detalle del Pedido"
        Me.pnDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmSelecPedidoCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(872, 586)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.oBar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSelecPedidoCliente"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seleccionar Pedido a Importar"
        Me.oBar.ResumeLayout(False)
        CType(Me.GridPedidos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnSuperior.ResumeLayout(False)
        Me.SicoGroupBox5.ResumeLayout(False)
        Me.pnInferior.ResumeLayout(False)
        CType(Me.GridDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents pnProveedor As System.Windows.Forms.Label
    Friend WithEvents GridPedidos As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnSuperior As System.Windows.Forms.Panel
    Friend WithEvents pnInferior As System.Windows.Forms.Panel
    Friend WithEvents GridDetalle As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnDetalle As System.Windows.Forms.Label
    Friend WithEvents SicoGroupBox5 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Opt_01 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_00 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Label1 As Label
End Class
