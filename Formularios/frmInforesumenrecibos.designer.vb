<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmInforesumenrecibos
    'Inherits System.Windows.Forms.Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInforesumenrecibos))
        Dim ClsTotalesListado1 As SicoLstNet2013.clsTotalesListado = New SicoLstNet2013.clsTotalesListado()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Fec_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.Fec_01 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.LP = New SicoLstNet2013.Listador()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnDesCliente = New System.Windows.Forms.Label()
        Me.Opt_01 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_00 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_02 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.pnl = New SicontrolesWindowsNET.Texto.SicoPanelSicoText(Me.components)
        Me.Label5 = New System.Windows.Forms.Label()
        Me.PanelPantalla = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.SicoLabel2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Registroactual = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Totalregistros = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Opt_03 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Chk_00 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_01 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.SicoGroupBox1 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.oBotonera.SuspendLayout()
        Me.alf_00.SuspendLayout()
        Me.PanelPantalla.SuspendLayout()
        Me.SicoGroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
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
        Me.btnOpciones_02.Color_Focus_Plano = System.Drawing.Color.Gray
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
        Me.btnOpciones_02.Dibujar_Efecto_Hover = True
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
        Me.btnOpciones_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_02.Location = New System.Drawing.Point(654, 0)
        Me.btnOpciones_02.MuestraFoco = True
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(86, 33)
        Me.btnOpciones_02.TabIndex = 105
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_02.Text = "&Fin"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_02, "Salir")
        Me.btnOpciones_02.UseVisualStyleBackColor = False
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
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_03, Me.btnOpciones_00, Me.btnOpciones_01, Me.btnOpciones_02}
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
        Me.oBotonera.Controls.Add(Me.btnOpciones_03)
        Me.oBotonera.Controls.Add(Me.btnOpciones_00)
        Me.oBotonera.Controls.Add(Me.btnOpciones_01)
        Me.oBotonera.Controls.Add(Me.btnOpciones_02)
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
        Me.oBotonera.GradosGiro_Texto = 0!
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
        Me.oBotonera.Size = New System.Drawing.Size(740, 33)
        Me.oBotonera.StreechImagen = False
        Me.oBotonera.TabIndex = 100
        Me.oBotonera.TabStop = True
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
        'btnOpciones_03
        '
        Me.btnOpciones_03.Ajustar_Texto_Imagen = False
        Me.btnOpciones_03.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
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
        Me.btnOpciones_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_03.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_03.MuestraFoco = False
        Me.btnOpciones_03.Multilinea = False
        Me.btnOpciones_03.Name = "btnOpciones_03"
        Me.btnOpciones_03.Orden = Nothing
        Me.btnOpciones_03.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_03.Size = New System.Drawing.Size(64, 33)
        Me.btnOpciones_03.TabIndex = 102
        Me.btnOpciones_03.Tag1 = Nothing
        Me.btnOpciones_03.TamCajaEnter = New System.Drawing.SizeF(0!, 0!)
        Me.btnOpciones_03.TamCajaEnterRc = New System.Drawing.Rectangle(0, 0, 0, 0)
        Me.btnOpciones_03.Text = "Excel"
        Me.btnOpciones_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_03.Texto2 = ""
        Me.btnOpciones_03.TextoArribaAbajo = False
        Me.btnOpciones_03.UseVisualStyleBackColor = False
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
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
        Me.btnOpciones_00.Location = New System.Drawing.Point(70, 0)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(95, 33)
        Me.btnOpciones_00.TabIndex = 103
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(67.21695!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(69, 11, 72, 13)
        Me.btnOpciones_00.Text = "&Impresora"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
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
        Me.btnOpciones_01.Image = CType(resources.GetObject("btnOpciones_01.Image"), System.Drawing.Image)
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(171, 0)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(90, 33)
        Me.btnOpciones_01.TabIndex = 104
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.btnOpciones_01.Text = "&Pantalla"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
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
        Me.Fec_00.EspecialTecla = 27
        Me.Fec_00.EspecialValor = "F"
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
        Me.Fec_00.Location = New System.Drawing.Point(171, 73)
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
        Me.Fec_00.Size = New System.Drawing.Size(78, 21)
        Me.Fec_00.TabIndex = 0
        Me.Fec_00.Tag1 = Nothing
        Me.Fec_00.Text = "/  /"
        Me.Fec_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.Texto_Boton = "..."
        Me.Fec_00.Texto_Enabled = True
        Me.Fec_00.UsarImagenPorDefecto = False
        Me.Fec_00.VacioValorPorDefecto = ""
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
        Me.Fec_01.EspecialTecla = 27
        Me.Fec_01.EspecialValor = "F"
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
        Me.Fec_01.Location = New System.Drawing.Point(171, 99)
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
        Me.Fec_01.Size = New System.Drawing.Size(78, 21)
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
        'LP
        '
        Me.LP.AccionLog = ""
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
        Me.LP.GrabarLog = False
        Me.LP.HojaMembrete = 0
        Me.LP.Impresora = ""
        Me.LP.InicioTemporal = "~GES"
        Me.LP.LineasPie = 5
        Me.LP.ListadoEnCurso = SicoLstNet2013.Listador.EstadoListado.St_LisInactivo
        Me.LP.Location = New System.Drawing.Point(321, 61)
        Me.LP.MargenIzdo = 0!
        Me.LP.MaximizeParentForm = True
        Me.LP.MembreteIzda = True
        Me.LP.ModuloLog = ""
        Me.LP.MostrarPantallaEspera_SeleccionImpresora = False
        Me.LP.MovimientoScrollRueda = 20
        Me.LP.MuestraCero = True
        Me.LP.MuestraFecha = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraHoja = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraPaginaDe = False
        Me.LP.Name = "LP"
        Me.LP.NumeroCabeceras = 0
        Me.LP.Pantalla = True
        Me.LP.PathLog = ""
        Me.LP.PermitirExportar = True
        Me.LP.ProcedimientoLog = ""
        Me.LP.ResalteLinea = SicoLstNet2013.Listador.TipoResalte.Res_Ninguno
        Me.LP.SegundaCabeceraRecta = False
        Me.LP.Size = New System.Drawing.Size(48, 48)
        Me.LP.TabIndex = 1034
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
        Me.LP.TxtFechaMembrete = Nothing
        Me.LP.TxtFrameImpresora = "Impresora Activa"
        Me.LP.TxtHojaMembrete = Nothing
        Me.LP.TxtLabelDe = "de"
        Me.LP.TxtLabelDesdeHoja = "Desde Hoja"
        Me.LP.TxtLabelHastaHoja = "HastaHoja"
        Me.LP.TxtLabelPagina = "Página"
        Me.LP.TxtLabelProgreso = "Progreso"
        Me.LP.TxtLinea1Ejecutando = Nothing
        Me.LP.TxtLinea1Temporal = Nothing
        Me.LP.TxtLinea2Ejecutando = Nothing
        Me.LP.TxtLinea2Temporal = Nothing
        Me.LP.UsuarioLog = ""
        Me.LP.ValoresLog = ""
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
        Me.Alf_01.Location = New System.Drawing.Point(171, 151)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 3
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
        Me.Alf_01.Size = New System.Drawing.Size(59, 21)
        Me.Alf_01.TabIndex = 3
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
        Me.Alf_01.UtilizarTablaCaracteres = True
        Me.Alf_01.VacioValorPorDefecto = Nothing
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(55, 73)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(112, 21)
        Me.Label2.TabIndex = 18005
        Me.Label2.Text = "Desde Fecha"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(55, 99)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(112, 21)
        Me.Label1.TabIndex = 18006
        Me.Label1.Text = "Hasta Fecha"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(55, 151)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(112, 21)
        Me.Label3.TabIndex = 18007
        Me.Label3.Text = "Código Zona"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnDesCliente
        '
        Me.pnDesCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesCliente.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesCliente.ForeColor = System.Drawing.Color.Blue
        Me.pnDesCliente.Location = New System.Drawing.Point(233, 151)
        Me.pnDesCliente.Name = "pnDesCliente"
        Me.pnDesCliente.Size = New System.Drawing.Size(451, 21)
        Me.pnDesCliente.TabIndex = 18009
        Me.pnDesCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Opt_01.Checked = False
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
        Me.Opt_01.Location = New System.Drawing.Point(25, 67)
        Me.Opt_01.MostrarHoverColor = True
        Me.Opt_01.Multilinea = False
        Me.Opt_01.Name = "Opt_01"
        Me.Opt_01.OptionAlign = System.Drawing.ContentAlignment.MiddleRight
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
        Me.Opt_01.Size = New System.Drawing.Size(137, 21)
        Me.Opt_01.TabIndex = 5
        Me.Opt_01.Tag1 = Nothing
        Me.Opt_01.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_01.Texto = "Giros"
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
        Me.Opt_00.Checked = True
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
        Me.Opt_00.Location = New System.Drawing.Point(25, 34)
        Me.Opt_00.MostrarHoverColor = True
        Me.Opt_00.Multilinea = False
        Me.Opt_00.Name = "Opt_00"
        Me.Opt_00.OptionAlign = System.Drawing.ContentAlignment.MiddleRight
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
        Me.Opt_00.Size = New System.Drawing.Size(137, 21)
        Me.Opt_00.TabIndex = 4
        Me.Opt_00.Tag1 = Nothing
        Me.Opt_00.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_00.Texto = "Recibos"
        Me.Opt_00.UpPicture = Nothing
        '
        'Opt_02
        '
        Me.Opt_02.Activo = True
        Me.Opt_02.Ajustar_Option_Texto = False
        Me.Opt_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_02.Aplicar_Borde3D = False
        Me.Opt_02.AplicarBackColorDisable = False
        Me.Opt_02.AplicarDegradado = False
        Me.Opt_02.AplicarDegradadoFondo = False
        Me.Opt_02.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_02.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_02.CambioSentidoDegradado = 0
        Me.Opt_02.Checked = False
        Me.Opt_02.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_02.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_02.Control_Foco = Nothing
        Me.Opt_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_02.DownPicture = Nothing
        Me.Opt_02.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_02.EspecialTecla = 0
        Me.Opt_02.EspecialValor = Nothing
        Me.Opt_02.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_02.EtiquetaEscalarPicture = False
        Me.Opt_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_02.Font3D_Color = System.Drawing.Color.White
        Me.Opt_02.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_02.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_02.HabilitaCursorAbajo = True
        Me.Opt_02.HabilitaCursorArriba = True
        Me.Opt_02.HabilitaEnter = True
        Me.Opt_02.HabilitaTab = False
        Me.Opt_02.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_02.Location = New System.Drawing.Point(25, 100)
        Me.Opt_02.MostrarHoverColor = True
        Me.Opt_02.Multilinea = False
        Me.Opt_02.Name = "Opt_02"
        Me.Opt_02.OptionAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Opt_02.OptionAnchoCircle = 6
        Me.Opt_02.OptionAplicarBackColorDisable = False
        Me.Opt_02.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_02.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_02.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_02.OptionColor = System.Drawing.Color.White
        Me.Opt_02.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_02.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_02.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_02.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_02.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_02.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_02.Orden = Nothing
        Me.Opt_02.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_02.Size = New System.Drawing.Size(137, 21)
        Me.Opt_02.TabIndex = 6
        Me.Opt_02.Tag1 = Nothing
        Me.Opt_02.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_02.Texto = "Contados"
        Me.Opt_02.UpPicture = Nothing
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(55, 125)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 21)
        Me.Label4.TabIndex = 18010
        Me.Label4.Text = "Serie"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.alf_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.alf_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.alf_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.alf_00.BackColorTexto = System.Drawing.Color.White
        Me.alf_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.alf_00.BevelWidth_Boton = 2
        Me.alf_00.BotonBusqueda = False
        Me.alf_00.BotonEscalarPicture = False
        Me.alf_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.alf_00.BotonHeight = 18
        Me.alf_00.BotonPicture = CType(resources.GetObject("alf_00.BotonPicture"), System.Drawing.Image)
        Me.alf_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.alf_00.BotonSeparacion = 1
        Me.alf_00.BotonSiempreVisible = False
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
        Me.alf_00.EspecialTecla = 0
        Me.alf_00.EspecialValor = ""
        Me.alf_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.alf_00.FocusSelect = True
        Me.alf_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.alf_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.alf_00.Font3D_Color = System.Drawing.Color.White
        Me.alf_00.ForeColorTexto = System.Drawing.Color.Black
        Me.alf_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.alf_00.HabilitaCursorAbajo = False
        Me.alf_00.HabilitaCursorArriba = True
        Me.alf_00.HabilitaEnter = True
        Me.alf_00.HabilitaTab = True
        Me.alf_00.HeightAutoajuste = False
        Me.alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.alf_00.Insert = False
        Me.alf_00.Location = New System.Drawing.Point(171, 126)
        Me.alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.alf_00.MaxLength = 3
        Me.alf_00.MaxLengthAutoAjuste = True
        Me.alf_00.MuestraFoco_Boton = True
        Me.alf_00.Multilinea_Boton = False
        Me.alf_00.Name = "alf_00"
        Me.alf_00.Obligatorio = False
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
        Me.alf_00.SinFiltro = False
        Me.alf_00.Size = New System.Drawing.Size(40, 21)
        Me.alf_00.TabIndex = 2
        Me.alf_00.TablaCaracteres = "0123456789*"
        Me.alf_00.Tag1 = Nothing
        Me.alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.alf_00.Texto_Boton = ""
        Me.alf_00.Texto_Enabled = True
        Me.alf_00.TextoToolTip = ""
        Me.alf_00.TextoToolTipBoton = ""
        Me.alf_00.UsarToolTip = True
        Me.alf_00.UsarToolTipBoton = False
        Me.alf_00.UtilizarTablaCaracteres = True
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
        Me.pnl.Size = New System.Drawing.Size(36, 21)
        Me.pnl.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Blue
        Me.Label5.Location = New System.Drawing.Point(217, 126)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(451, 21)
        Me.Label5.TabIndex = 18012
        Me.Label5.Text = "( *** = Todas las Series )"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.PanelPantalla.Controls.Add(Me.SicoLabel2)
        Me.PanelPantalla.Controls.Add(Me.SicoLabel1)
        Me.PanelPantalla.Controls.Add(Me.Registroactual)
        Me.PanelPantalla.Controls.Add(Me.Totalregistros)
        Me.PanelPantalla.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.PanelPantalla.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPantalla.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.PanelPantalla.Font3D_Color = System.Drawing.Color.Empty
        Me.PanelPantalla.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPantalla.FontCaption_Color = System.Drawing.Color.White
        Me.PanelPantalla.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelPantalla.ForeColor = System.Drawing.Color.Blue
        Me.PanelPantalla.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.PanelPantalla.FormAnchoBarra = 20
        Me.PanelPantalla.FormBotonCerrar = True
        Me.PanelPantalla.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.PanelPantalla.GradosGiro_Texto = 0!
        Me.PanelPantalla.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.PanelPantalla.Location = New System.Drawing.Point(114, 424)
        Me.PanelPantalla.Multilinea = False
        Me.PanelPantalla.Name = "PanelPantalla"
        Me.PanelPantalla.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.PanelPantalla.Personalizado = Nothing
        Me.PanelPantalla.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPantalla.SimilForm = True
        Me.PanelPantalla.Size = New System.Drawing.Size(442, 89)
        Me.PanelPantalla.StreechImagen = False
        Me.PanelPantalla.TabIndex = 18013
        Me.PanelPantalla.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.PanelPantalla.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.PanelPantalla.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.PanelPantalla.Texto = "Generando Excel."
        Me.PanelPantalla.Texto_SimilForm = "Proceso en Curso....."
        Me.PanelPantalla.Timer_Activo = False
        Me.PanelPantalla.Timer_Tiempo = 500
        Me.PanelPantalla.XPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        '
        'SicoLabel2
        '
        Me.SicoLabel2.Ajustar_Texto_Imagen = False
        Me.SicoLabel2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel2.Aplicar_Borde3D = False
        Me.SicoLabel2.AplicarDegradado = False
        Me.SicoLabel2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel2.BevelWidth = 1
        Me.SicoLabel2.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel2.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel2.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel2.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel2.EspecialTecla = 0
        Me.SicoLabel2.EspecialValor = Nothing
        Me.SicoLabel2.EtiquetaEscalarPicture = False
        Me.SicoLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel2.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel2.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel2.HabilitaCursorAbajo = True
        Me.SicoLabel2.HabilitaCursorArriba = True
        Me.SicoLabel2.HabilitaEnter = True
        Me.SicoLabel2.HabilitaTab = False
        Me.SicoLabel2.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel2.Location = New System.Drawing.Point(242, 54)
        Me.SicoLabel2.Mascara = ""
        Me.SicoLabel2.Multilinea = False
        Me.SicoLabel2.Name = "SicoLabel2"
        Me.SicoLabel2.Orden = Nothing
        Me.SicoLabel2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel2.Size = New System.Drawing.Size(103, 22)
        Me.SicoLabel2.TabIndex = 1141
        Me.SicoLabel2.Tag1 = Nothing
        Me.SicoLabel2.TagObject = Nothing
        Me.SicoLabel2.TagObjectSize = Nothing
        Me.SicoLabel2.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel2.Texto = "Registro Actual"
        Me.SicoLabel2.TextoToolTip = ""
        Me.SicoLabel2.UsarToolTip = False
        Me.SicoLabel2.VerCero = False
        '
        'SicoLabel1
        '
        Me.SicoLabel1.Ajustar_Texto_Imagen = False
        Me.SicoLabel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Aplicar_Borde3D = False
        Me.SicoLabel1.AplicarDegradado = False
        Me.SicoLabel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel1.BevelWidth = 1
        Me.SicoLabel1.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel1.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel1.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel1.EspecialTecla = 0
        Me.SicoLabel1.EspecialValor = Nothing
        Me.SicoLabel1.EtiquetaEscalarPicture = False
        Me.SicoLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel1.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel1.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel1.HabilitaCursorAbajo = True
        Me.SicoLabel1.HabilitaCursorArriba = True
        Me.SicoLabel1.HabilitaEnter = True
        Me.SicoLabel1.HabilitaTab = False
        Me.SicoLabel1.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Location = New System.Drawing.Point(13, 54)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = False
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Size = New System.Drawing.Size(86, 22)
        Me.SicoLabel1.TabIndex = 1140
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
        Me.SicoLabel1.TagObjectSize = Nothing
        Me.SicoLabel1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel1.Texto = "Nº Registros"
        Me.SicoLabel1.TextoToolTip = ""
        Me.SicoLabel1.UsarToolTip = False
        Me.SicoLabel1.VerCero = False
        '
        'Registroactual
        '
        Me.Registroactual.Ajustar_Texto_Imagen = False
        Me.Registroactual.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Registroactual.Aplicar_Borde3D = False
        Me.Registroactual.AplicarDegradado = False
        Me.Registroactual.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Registroactual.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Registroactual.BevelWidth = 1
        Me.Registroactual.BorderColor = System.Drawing.Color.Black
        Me.Registroactual.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Registroactual.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Registroactual.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Registroactual.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Registroactual.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Registroactual.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Registroactual.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Registroactual.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Registroactual.EspecialTecla = 0
        Me.Registroactual.EspecialValor = Nothing
        Me.Registroactual.EtiquetaEscalarPicture = False
        Me.Registroactual.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Registroactual.Font3D_Color = System.Drawing.Color.White
        Me.Registroactual.ForeColor = System.Drawing.Color.Red
        Me.Registroactual.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Registroactual.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Registroactual.HabilitaCursorAbajo = True
        Me.Registroactual.HabilitaCursorArriba = True
        Me.Registroactual.HabilitaEnter = True
        Me.Registroactual.HabilitaTab = False
        Me.Registroactual.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Registroactual.Location = New System.Drawing.Point(351, 54)
        Me.Registroactual.Mascara = "#,###"
        Me.Registroactual.Multilinea = False
        Me.Registroactual.Name = "Registroactual"
        Me.Registroactual.Orden = Nothing
        Me.Registroactual.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Registroactual.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Registroactual.Size = New System.Drawing.Size(79, 22)
        Me.Registroactual.TabIndex = 1139
        Me.Registroactual.Tag1 = Nothing
        Me.Registroactual.TagObject = Nothing
        Me.Registroactual.TagObjectSize = Nothing
        Me.Registroactual.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Registroactual.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Registroactual.Texto = ""
        Me.Registroactual.TextoToolTip = ""
        Me.Registroactual.UsarToolTip = False
        Me.Registroactual.VerCero = False
        '
        'Totalregistros
        '
        Me.Totalregistros.Ajustar_Texto_Imagen = False
        Me.Totalregistros.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Totalregistros.Aplicar_Borde3D = False
        Me.Totalregistros.AplicarDegradado = False
        Me.Totalregistros.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Totalregistros.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Totalregistros.BevelWidth = 1
        Me.Totalregistros.BorderColor = System.Drawing.Color.Black
        Me.Totalregistros.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.Totalregistros.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.Totalregistros.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.Totalregistros.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.Totalregistros.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Totalregistros.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Totalregistros.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Totalregistros.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Totalregistros.EspecialTecla = 0
        Me.Totalregistros.EspecialValor = Nothing
        Me.Totalregistros.EtiquetaEscalarPicture = False
        Me.Totalregistros.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Totalregistros.Font3D_Color = System.Drawing.Color.White
        Me.Totalregistros.ForeColor = System.Drawing.Color.Red
        Me.Totalregistros.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.Totalregistros.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Totalregistros.HabilitaCursorAbajo = True
        Me.Totalregistros.HabilitaCursorArriba = True
        Me.Totalregistros.HabilitaEnter = True
        Me.Totalregistros.HabilitaTab = False
        Me.Totalregistros.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Totalregistros.Location = New System.Drawing.Point(105, 54)
        Me.Totalregistros.Mascara = "#,###"
        Me.Totalregistros.Multilinea = False
        Me.Totalregistros.Name = "Totalregistros"
        Me.Totalregistros.Orden = Nothing
        Me.Totalregistros.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Totalregistros.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Totalregistros.Size = New System.Drawing.Size(82, 22)
        Me.Totalregistros.TabIndex = 1138
        Me.Totalregistros.Tag1 = Nothing
        Me.Totalregistros.TagObject = Nothing
        Me.Totalregistros.TagObjectSize = Nothing
        Me.Totalregistros.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Totalregistros.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Totalregistros.Texto = ""
        Me.Totalregistros.TextoToolTip = ""
        Me.Totalregistros.UsarToolTip = False
        Me.Totalregistros.VerCero = False
        '
        'Opt_03
        '
        Me.Opt_03.Activo = True
        Me.Opt_03.Ajustar_Option_Texto = False
        Me.Opt_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_03.Aplicar_Borde3D = False
        Me.Opt_03.AplicarBackColorDisable = False
        Me.Opt_03.AplicarDegradado = False
        Me.Opt_03.AplicarDegradadoFondo = False
        Me.Opt_03.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_03.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_03.CambioSentidoDegradado = 0
        Me.Opt_03.Checked = False
        Me.Opt_03.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_03.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_03.Control_Foco = Nothing
        Me.Opt_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_03.DownPicture = Nothing
        Me.Opt_03.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_03.EspecialTecla = 0
        Me.Opt_03.EspecialValor = Nothing
        Me.Opt_03.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_03.EtiquetaEscalarPicture = False
        Me.Opt_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_03.Font3D_Color = System.Drawing.Color.White
        Me.Opt_03.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_03.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_03.HabilitaCursorAbajo = True
        Me.Opt_03.HabilitaCursorArriba = True
        Me.Opt_03.HabilitaEnter = True
        Me.Opt_03.HabilitaTab = False
        Me.Opt_03.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_03.Location = New System.Drawing.Point(25, 133)
        Me.Opt_03.MostrarHoverColor = True
        Me.Opt_03.Multilinea = False
        Me.Opt_03.Name = "Opt_03"
        Me.Opt_03.OptionAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Opt_03.OptionAnchoCircle = 6
        Me.Opt_03.OptionAplicarBackColorDisable = False
        Me.Opt_03.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_03.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_03.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_03.OptionColor = System.Drawing.Color.White
        Me.Opt_03.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_03.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_03.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_03.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_03.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_03.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_03.Orden = Nothing
        Me.Opt_03.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_03.Size = New System.Drawing.Size(137, 21)
        Me.Opt_03.TabIndex = 7
        Me.Opt_03.Tag1 = Nothing
        Me.Opt_03.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_03.Texto = "Todos los Recibos "
        Me.Opt_03.UpPicture = Nothing
        '
        'Chk_00
        '
        Me.Chk_00.Activo = True
        Me.Chk_00.Ajustar_Check_Texto = False
        Me.Chk_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_00.Aplicar_Borde3D = False
        Me.Chk_00.AplicarBackColorDisble = False
        Me.Chk_00.AplicarDegradado = False
        Me.Chk_00.AplicarDegradadoFondo = False
        Me.Chk_00.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_00.CambioSentidoDegradado = 0
        Me.Chk_00.CentrarCheckConTexto = False
        Me.Chk_00.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_00.CheckAnchoCircle = 1
        Me.Chk_00.CheckAplicarBackColorDisable = False
        Me.Chk_00.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_00.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_00.CheckColor = System.Drawing.Color.White
        Me.Chk_00.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_00.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_00.Checked = False
        Me.Chk_00.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_00.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_00.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_00.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_00.Control_Foco = Nothing
        Me.Chk_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_00.DownPicture = Nothing
        Me.Chk_00.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_00.EspecialTecla = 27
        Me.Chk_00.EspecialValor = "F"
        Me.Chk_00.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_00.EtiquetaEscalarPicture = False
        Me.Chk_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_00.Font3D_Color = System.Drawing.Color.White
        Me.Chk_00.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_00.HabilitaCursorAbajo = True
        Me.Chk_00.HabilitaCursorArriba = True
        Me.Chk_00.HabilitaEnter = True
        Me.Chk_00.HabilitaTab = True
        Me.Chk_00.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_00.Location = New System.Drawing.Point(282, 199)
        Me.Chk_00.MostrarHoverColor = True
        Me.Chk_00.Multilinea = False
        Me.Chk_00.Name = "Chk_00"
        Me.Chk_00.Orden = Nothing
        Me.Chk_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_00.Size = New System.Drawing.Size(177, 22)
        Me.Chk_00.TabIndex = 8
        Me.Chk_00.Tag1 = Nothing
        Me.Chk_00.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_00.Texto = "Ordenado por Fecha Vto."
        Me.Chk_00.UpPicture = Nothing
        '
        'Chk_01
        '
        Me.Chk_01.Activo = True
        Me.Chk_01.Ajustar_Check_Texto = False
        Me.Chk_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_01.Aplicar_Borde3D = False
        Me.Chk_01.AplicarBackColorDisble = False
        Me.Chk_01.AplicarDegradado = False
        Me.Chk_01.AplicarDegradadoFondo = False
        Me.Chk_01.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_01.CambioSentidoDegradado = 0
        Me.Chk_01.CentrarCheckConTexto = False
        Me.Chk_01.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Chk_01.CheckAnchoCircle = 1
        Me.Chk_01.CheckAplicarBackColorDisable = False
        Me.Chk_01.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_01.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_01.CheckColor = System.Drawing.Color.White
        Me.Chk_01.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_01.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_01.Checked = False
        Me.Chk_01.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_01.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_01.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_01.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_01.Control_Foco = Nothing
        Me.Chk_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_01.DownPicture = Nothing
        Me.Chk_01.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_01.EspecialTecla = 27
        Me.Chk_01.EspecialValor = "F"
        Me.Chk_01.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_01.EtiquetaEscalarPicture = False
        Me.Chk_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_01.Font3D_Color = System.Drawing.Color.White
        Me.Chk_01.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_01.HabilitaCursorAbajo = True
        Me.Chk_01.HabilitaCursorArriba = True
        Me.Chk_01.HabilitaEnter = True
        Me.Chk_01.HabilitaTab = True
        Me.Chk_01.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_01.Location = New System.Drawing.Point(340, 227)
        Me.Chk_01.MostrarHoverColor = True
        Me.Chk_01.Multilinea = False
        Me.Chk_01.Name = "Chk_01"
        Me.Chk_01.Orden = Nothing
        Me.Chk_01.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_01.Size = New System.Drawing.Size(119, 22)
        Me.Chk_01.TabIndex = 9
        Me.Chk_01.Tag1 = Nothing
        Me.Chk_01.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_01.Texto = "Remesados"
        Me.Chk_01.UpPicture = Nothing
        '
        'SicoGroupBox1
        '
        Me.SicoGroupBox1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox1.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox1.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox1.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox1.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox1.Controls.Add(Me.Opt_00)
        Me.SicoGroupBox1.Controls.Add(Me.Opt_01)
        Me.SicoGroupBox1.Controls.Add(Me.Opt_02)
        Me.SicoGroupBox1.Controls.Add(Me.Opt_03)
        Me.SicoGroupBox1.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox1.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox1.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox1.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox1.Location = New System.Drawing.Point(55, 194)
        Me.SicoGroupBox1.Name = "SicoGroupBox1"
        Me.SicoGroupBox1.Orden = Nothing
        Me.SicoGroupBox1.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox1.Size = New System.Drawing.Size(187, 168)
        Me.SicoGroupBox1.TabIndex = 18014
        Me.SicoGroupBox1.Tag1 = Nothing
        Me.SicoGroupBox1.Texto = "Tipo de documento"
        '
        'frmInforesumenrecibos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(740, 393)
        Me.Controls.Add(Me.SicoGroupBox1)
        Me.Controls.Add(Me.Chk_01)
        Me.Controls.Add(Me.Chk_00)
        Me.Controls.Add(Me.PanelPantalla)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.alf_00)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.pnDesCliente)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Alf_01)
        Me.Controls.Add(Me.LP)
        Me.Controls.Add(Me.Fec_01)
        Me.Controls.Add(Me.Fec_00)
        Me.Controls.Add(Me.oBotonera)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmInforesumenrecibos"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Relación de Giros y Recibos"
        Me.oBotonera.ResumeLayout(False)
        Me.alf_00.ResumeLayout(False)
        Me.PanelPantalla.ResumeLayout(False)
        Me.SicoGroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Fec_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents Fec_01 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents LP As SicoLstNet2013.Listador
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents pnDesCliente As System.Windows.Forms.Label
    Friend WithEvents Opt_01 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_00 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_02 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Label4 As Label
    Friend WithEvents alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents pnl As SicontrolesWindowsNET.Texto.SicoPanelSicoText
    Friend WithEvents Label5 As Label
    Friend WithEvents PanelPantalla As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoLabel2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Registroactual As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Totalregistros As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents btnOpciones_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Opt_03 As SicontrolesWindowsNET.OptionButton.SicoOption
    Private WithEvents Chk_00 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_01 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents SicoGroupBox1 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
End Class
