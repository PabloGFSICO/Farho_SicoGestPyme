<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmConsultaventas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConsultaventas))
        Dim ClsTotalesListado1 As SicoLstNet2013.clsTotalesListado = New SicoLstNet2013.clsTotalesListado()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.Pnunidades = New System.Windows.Forms.Label()
        Me.Num_01 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.pnTotal = New System.Windows.Forms.Label()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnDescli = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.FocoR = New System.Windows.Forms.ListBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Fec_01 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Fec_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.SicoGroupBox4 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.lstAlmacenes = New System.Windows.Forms.CheckedListBox()
        Me.LP = New SicoLstNet2013.Listador()
        Me.oBar.SuspendLayout()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnInferior.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
        Me.SicoGroupBox4.SuspendLayout()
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
        Me.Btn_00.Location = New System.Drawing.Point(431, 84)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(85, 24)
        Me.Btn_00.TabIndex = 50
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
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(920, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_01.TabIndex = 234
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_02, Me.btnOpciones_03, Me.btnOpciones_01}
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
        Me.oBar.Controls.Add(Me.btnOpciones_02)
        Me.oBar.Controls.Add(Me.btnOpciones_03)
        Me.oBar.Controls.Add(Me.btnOpciones_01)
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
        Me.oBar.Size = New System.Drawing.Size(1005, 33)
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
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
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
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(96, 33)
        Me.btnOpciones_00.TabIndex = 231
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(58.42447!, 14.74365!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(1, 9, 63, 14)
        Me.btnOpciones_00.Text = "Imprimir"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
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
        Me.btnOpciones_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.btnOpciones_02.Location = New System.Drawing.Point(102, 0)
        Me.btnOpciones_02.MuestraFoco = False
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(133, 33)
        Me.btnOpciones_02.TabIndex = 232
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(0!, 0!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(0, 0, 0, 0)
        Me.btnOpciones_02.Text = "Otra Consulta"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.btnOpciones_02.UseVisualStyleBackColor = False
        '
        'btnOpciones_03
        '
        Me.btnOpciones_03.Ajustar_Texto_Imagen = False
        Me.btnOpciones_03.AjustesLocalizacionTexto = New System.Drawing.Point(40, 0)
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
        Me.btnOpciones_03.DibujarBorde = False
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
        Me.btnOpciones_03.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_03.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_03.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.btnOpciones_03.Location = New System.Drawing.Point(241, 0)
        Me.btnOpciones_03.MuestraFoco = False
        Me.btnOpciones_03.Multilinea = False
        Me.btnOpciones_03.Name = "btnOpciones_03"
        Me.btnOpciones_03.Orden = Nothing
        Me.btnOpciones_03.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_03.Size = New System.Drawing.Size(187, 33)
        Me.btnOpciones_03.TabIndex = 233
        Me.btnOpciones_03.Tag1 = Nothing
        Me.btnOpciones_03.TamCajaEnter = New System.Drawing.SizeF(142.568!, 14.74365!)
        Me.btnOpciones_03.TamCajaEnterRc = New System.Drawing.Rectangle(30, 9, 147, 14)
        Me.btnOpciones_03.Text = "Seleccionar Documento"
        Me.btnOpciones_03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_03.Texto2 = ""
        Me.btnOpciones_03.TextoArribaAbajo = False
        Me.btnOpciones_03.UseVisualStyleBackColor = False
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
        Me.Grid.Location = New System.Drawing.Point(12, 6)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Size = New System.Drawing.Size(795, 153)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 15073
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "clock.png")
        Me.imageList1.Images.SetKeyName(1, "check.png")
        Me.imageList1.Images.SetKeyName(2, "delete.png")
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Location = New System.Drawing.Point(27, 440)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 110)
        Me.Panel1.TabIndex = 18047
        '
        'pnInferior
        '
        Me.pnInferior.BackColor = System.Drawing.SystemColors.Control
        Me.pnInferior.Controls.Add(Me.Pnunidades)
        Me.pnInferior.Controls.Add(Me.Num_01)
        Me.pnInferior.Controls.Add(Me.Num_00)
        Me.pnInferior.Controls.Add(Me.pnTotal)
        Me.pnInferior.Controls.Add(Me.Grid)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnInferior.Location = New System.Drawing.Point(0, 170)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(1005, 416)
        Me.pnInferior.TabIndex = 18048
        '
        'Pnunidades
        '
        Me.Pnunidades.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pnunidades.Location = New System.Drawing.Point(291, 193)
        Me.Pnunidades.Name = "Pnunidades"
        Me.Pnunidades.Size = New System.Drawing.Size(109, 21)
        Me.Pnunidades.TabIndex = 18041
        Me.Pnunidades.Text = "Total Unidades"
        Me.Pnunidades.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Num_01.Location = New System.Drawing.Point(432, 193)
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
        Me.Num_01.Size = New System.Drawing.Size(109, 21)
        Me.Num_01.TabIndex = 18040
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
        Me.Num_00.Location = New System.Drawing.Point(642, 193)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.MaxLength = 9
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 2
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
        Me.Num_00.Size = New System.Drawing.Size(109, 21)
        Me.Num_00.TabIndex = 18039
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
        Me.pnTotal.Location = New System.Drawing.Point(547, 193)
        Me.pnTotal.Name = "pnTotal"
        Me.pnTotal.Size = New System.Drawing.Size(48, 21)
        Me.pnTotal.TabIndex = 18038
        Me.pnTotal.Text = "Total:"
        Me.pnTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnSuperior
        '
        Me.pnSuperior.BackColor = System.Drawing.SystemColors.Control
        Me.pnSuperior.Controls.Add(Me.Alf_02)
        Me.pnSuperior.Controls.Add(Me.Alf_01)
        Me.pnSuperior.Controls.Add(Me.pnDescli)
        Me.pnSuperior.Controls.Add(Me.Label4)
        Me.pnSuperior.Controls.Add(Me.Label5)
        Me.pnSuperior.Controls.Add(Me.Btn_00)
        Me.pnSuperior.Controls.Add(Me.FocoR)
        Me.pnSuperior.Controls.Add(Me.Label6)
        Me.pnSuperior.Controls.Add(Me.Fec_01)
        Me.pnSuperior.Controls.Add(Me.Label7)
        Me.pnSuperior.Controls.Add(Me.Fec_00)
        Me.pnSuperior.Controls.Add(Me.Alf_00)
        Me.pnSuperior.Controls.Add(Me.Label8)
        Me.pnSuperior.Controls.Add(Me.SicoGroupBox4)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 33)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(1005, 137)
        Me.pnSuperior.TabIndex = 18049
        '
        'Alf_02
        '
        Me.Alf_02.A_Mayusculas = False
        Me.Alf_02.A_Minusculas = False
        Me.Alf_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_02.AdmitirBlancos = False
        Me.Alf_02.AdmitirLetras = True
        Me.Alf_02.AdmitirNumeros = True
        Me.Alf_02.Ajusta_Alto_Boton = True
        Me.Alf_02.Ajustar_Texto_Imagen = False
        Me.Alf_02.AjustarAnchoCajaSinBoton = True
        Me.Alf_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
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
        Me.Alf_02.BotonSiempreVisible = True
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
        Me.Alf_02.EspecialTecla = 0
        Me.Alf_02.EspecialValor = ""
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = True
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_02.HabilitaCursorAbajo = False
        Me.Alf_02.HabilitaCursorArriba = True
        Me.Alf_02.HabilitaEnter = True
        Me.Alf_02.HabilitaTab = False
        Me.Alf_02.HeightAutoajuste = False
        Me.Alf_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(478, 56)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 20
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
        Me.Alf_02.SinFiltro = True
        Me.Alf_02.Size = New System.Drawing.Size(218, 21)
        Me.Alf_02.TabIndex = 2
        Me.Alf_02.TablaCaracteres = ""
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
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = False
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = False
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
        Me.Alf_01.EspecialTecla = 0
        Me.Alf_01.EspecialValor = ""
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
        Me.Alf_01.HabilitaTab = False
        Me.Alf_01.HeightAutoajuste = False
        Me.Alf_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(131, 56)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 20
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
        Me.Alf_01.SinFiltro = True
        Me.Alf_01.Size = New System.Drawing.Size(218, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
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
        'pnDescli
        '
        Me.pnDescli.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDescli.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDescli.ForeColor = System.Drawing.Color.Blue
        Me.pnDescli.Location = New System.Drawing.Point(204, 27)
        Me.pnDescli.Name = "pnDescli"
        Me.pnDescli.Size = New System.Drawing.Size(492, 21)
        Me.pnDescli.TabIndex = 18078
        Me.pnDescli.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(359, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 21)
        Me.Label4.TabIndex = 18077
        Me.Label4.Text = "Hasta Referencia"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 56)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(116, 21)
        Me.Label5.TabIndex = 18076
        Me.Label5.Text = "Desde Referencia"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FocoR
        '
        Me.FocoR.BackColor = System.Drawing.SystemColors.Control
        Me.FocoR.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FocoR.FormattingEnabled = True
        Me.FocoR.Location = New System.Drawing.Point(586, 89)
        Me.FocoR.Name = "FocoR"
        Me.FocoR.Size = New System.Drawing.Size(58, 17)
        Me.FocoR.TabIndex = 5
        '
        'Label6
        '
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(226, 85)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 21)
        Me.Label6.TabIndex = 18074
        Me.Label6.Text = "Hasta Fecha"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Fec_01.Location = New System.Drawing.Point(312, 85)
        Me.Fec_01.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Fec_01.MaxLength = 10
        Me.Fec_01.MaxLengthAutoAjuste = False
        Me.Fec_01.MuestraFoco_Boton = True
        Me.Fec_01.Multilinea_Boton = False
        Me.Fec_01.Name = "Fec_01"
        Me.Fec_01.Obligatorio = True
        Me.Fec_01.Parent = Nothing
        Me.Fec_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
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
        Me.Fec_01.TabIndex = 4
        Me.Fec_01.Tag1 = Nothing
        Me.Fec_01.Text = "14/03/2015"
        Me.Fec_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_01.Texto_Boton = "..."
        Me.Fec_01.Texto_Enabled = True
        Me.Fec_01.VacioValorPorDefecto = Nothing
        '
        'Label7
        '
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 85)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 21)
        Me.Label7.TabIndex = 18073
        Me.Label7.Text = "Desde Fecha"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Fec_00.Location = New System.Drawing.Point(131, 85)
        Me.Fec_00.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Fec_00.MaxLength = 10
        Me.Fec_00.MaxLengthAutoAjuste = False
        Me.Fec_00.MuestraFoco_Boton = True
        Me.Fec_00.Multilinea_Boton = False
        Me.Fec_00.Name = "Fec_00"
        Me.Fec_00.Obligatorio = True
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
        Me.Fec_00.Size = New System.Drawing.Size(80, 21)
        Me.Fec_00.TabIndex = 3
        Me.Fec_00.Tag1 = Nothing
        Me.Fec_00.Text = "14/03/2015"
        Me.Fec_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.Texto_Boton = "..."
        Me.Fec_00.Texto_Enabled = True
        Me.Fec_00.VacioValorPorDefecto = Nothing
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
        Me.Alf_00.Location = New System.Drawing.Point(131, 27)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 5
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
        Me.Alf_00.Size = New System.Drawing.Size(69, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = "0123456789*"
        Me.Alf_00.Tag1 = ""
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = ""
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_00.UsarToolTip = True
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = True
        Me.Alf_00.VacioValorPorDefecto = Nothing
        '
        'Label8
        '
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(12, 27)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(116, 21)
        Me.Label8.TabIndex = 18072
        Me.Label8.Text = "Cliente"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SicoGroupBox4
        '
        Me.SicoGroupBox4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox4.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox4.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox4.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox4.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox4.Controls.Add(Me.lstAlmacenes)
        Me.SicoGroupBox4.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox4.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox4.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox4.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox4.Location = New System.Drawing.Point(726, 27)
        Me.SicoGroupBox4.Name = "SicoGroupBox4"
        Me.SicoGroupBox4.Orden = Nothing
        Me.SicoGroupBox4.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox4.Size = New System.Drawing.Size(271, 105)
        Me.SicoGroupBox4.TabIndex = 15060
        Me.SicoGroupBox4.Tag1 = Nothing
        Me.SicoGroupBox4.Texto = "Almacenes"
        '
        'lstAlmacenes
        '
        Me.lstAlmacenes.BackColor = System.Drawing.SystemColors.Control
        Me.lstAlmacenes.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstAlmacenes.CheckOnClick = True
        Me.lstAlmacenes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstAlmacenes.FormattingEnabled = True
        Me.lstAlmacenes.Location = New System.Drawing.Point(13, 21)
        Me.lstAlmacenes.Name = "lstAlmacenes"
        Me.lstAlmacenes.Size = New System.Drawing.Size(248, 80)
        Me.lstAlmacenes.TabIndex = 2
        Me.lstAlmacenes.TabStop = False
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
        Me.LP.Location = New System.Drawing.Point(478, 269)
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
        Me.LP.TabIndex = 18050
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
        'frmConsultaventas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1005, 586)
        Me.Controls.Add(Me.LP)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.oBar)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmConsultaventas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Consulta Ventas de Clientes"
        Me.oBar.ResumeLayout(False)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnInferior.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.SicoGroupBox4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents imageList1 As System.Windows.Forms.ImageList
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pnInferior As System.Windows.Forms.Panel
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents pnTotal As System.Windows.Forms.Label
    Friend WithEvents pnSuperior As System.Windows.Forms.Panel
    Friend WithEvents SicoGroupBox4 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents lstAlmacenes As System.Windows.Forms.CheckedListBox
    Friend WithEvents LP As SicoLstNet2013.Listador
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnDescli As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents FocoR As ListBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Fec_01 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Label7 As Label
    Friend WithEvents Fec_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label8 As Label
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Pnunidades As Label
    Friend WithEvents Num_01 As SicontrolesWindowsNET.Texto.SicoNum
End Class
