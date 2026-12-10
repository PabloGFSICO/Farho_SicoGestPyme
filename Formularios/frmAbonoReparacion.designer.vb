<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAbonoReparacion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAbonoReparacion))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnNReparacion = New System.Windows.Forms.Label()
        Me.SicoPanel4 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.pnDesDoc = New System.Windows.Forms.Label()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.SicoPanel2 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Fec_00 = New SicontrolesWindowsNET.Texto.SicoFecha()
        Me.SicoPanel1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.pnSerie = New System.Windows.Forms.Label()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SicoGroupBox3 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.pnCliente = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.pnTipoDoc = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnR = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnD = New System.Windows.Forms.Label()
        Me.pnA = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnDesGestor = New System.Windows.Forms.Label()
        Me.Alf_03 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.oBotonera.SuspendLayout()
        Me.SicoPanel4.SuspendLayout()
        Me.SicoPanel2.SuspendLayout()
        Me.SicoPanel1.SuspendLayout()
        Me.SicoGroupBox3.SuspendLayout()
        Me.pnTipoDoc.SuspendLayout()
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
        Me.btnOpciones_02.Location = New System.Drawing.Point(631, 0)
        Me.btnOpciones_02.MuestraFoco = True
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(86, 33)
        Me.btnOpciones_02.TabIndex = 104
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
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_01, Me.btnOpciones_02}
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
        Me.oBotonera.Size = New System.Drawing.Size(717, 33)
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
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(95, 33)
        Me.btnOpciones_00.TabIndex = 102
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(67.21695!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(69, 11, 72, 13)
        Me.btnOpciones_00.Text = "Importar"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        Me.btnOpciones_00.Visible = False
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
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(101, 0)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(90, 33)
        Me.btnOpciones_01.TabIndex = 103
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 14.74365!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(45, 9, 10, 14)
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        Me.btnOpciones_01.Visible = False
        '
        'pnNReparacion
        '
        Me.pnNReparacion.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnNReparacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnNReparacion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnNReparacion.ForeColor = System.Drawing.Color.Blue
        Me.pnNReparacion.Location = New System.Drawing.Point(150, 29)
        Me.pnNReparacion.Name = "pnNReparacion"
        Me.pnNReparacion.Size = New System.Drawing.Size(143, 21)
        Me.pnNReparacion.TabIndex = 18010
        Me.pnNReparacion.Text = "(Varias)"
        Me.pnNReparacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SicoPanel4
        '
        Me.SicoPanel4.Ajustar_Fondo = False
        Me.SicoPanel4.Ajustar_Texto_Imagen = False
        Me.SicoPanel4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel4.AutoCentrado = False
        Me.SicoPanel4.BCargando = False
        Me.SicoPanel4.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.SicoPanel4.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.SicoPanel4.BevelWidth = 2
        Me.SicoPanel4.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoPanel4.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.SicoPanel4.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel4.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel4.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel4.Controls.Add(Me.pnDesDoc)
        Me.SicoPanel4.Controls.Add(Me.Alf_00)
        Me.SicoPanel4.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel4.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel4.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel4.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel4.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel4.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel4.FormAnchoBarra = 20
        Me.SicoPanel4.FormBotonCerrar = False
        Me.SicoPanel4.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel4.GradosGiro_Texto = 0!
        Me.SicoPanel4.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel4.Location = New System.Drawing.Point(18, 158)
        Me.SicoPanel4.Multilinea = False
        Me.SicoPanel4.Name = "SicoPanel4"
        Me.SicoPanel4.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel4.Personalizado = Nothing
        Me.SicoPanel4.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel4.SimilForm = True
        Me.SicoPanel4.Size = New System.Drawing.Size(173, 52)
        Me.SicoPanel4.StreechImagen = False
        Me.SicoPanel4.TabIndex = 0
        Me.SicoPanel4.TabStop = True
        Me.SicoPanel4.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel4.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel4.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel4.Texto = ""
        Me.SicoPanel4.Texto_SimilForm = "Tipo Documento"
        Me.SicoPanel4.Timer_Activo = False
        Me.SicoPanel4.Timer_Tiempo = 500
        Me.SicoPanel4.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'pnDesDoc
        '
        Me.pnDesDoc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesDoc.ForeColor = System.Drawing.Color.Blue
        Me.pnDesDoc.Location = New System.Drawing.Point(39, 26)
        Me.pnDesDoc.Name = "pnDesDoc"
        Me.pnDesDoc.Size = New System.Drawing.Size(129, 21)
        Me.pnDesDoc.TabIndex = 15200
        Me.pnDesDoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = True
        Me.Alf_00.A_Minusculas = False
        Me.Alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_00.AdmitirBlancos = False
        Me.Alf_00.AdmitirLetras = True
        Me.Alf_00.AdmitirNumeros = False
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
        Me.Alf_00.BotonPicture = Nothing
        Me.Alf_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_00.BotonSeparacion = 2
        Me.Alf_00.BotonSiempreVisible = False
        Me.Alf_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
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
        Me.Alf_00.EOLTab = True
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
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(10, 26)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 2
        Me.Alf_00.MaxLengthAutoAjuste = True
        Me.Alf_00.MuestraFoco_Boton = True
        Me.Alf_00.Multilinea_Boton = False
        Me.Alf_00.Name = "Alf_00"
        Me.Alf_00.Obligatorio = True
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
        Me.Alf_00.Size = New System.Drawing.Size(25, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = "ADRadr"
        Me.Alf_00.Tag1 = ""
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = "..."
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = ""
        Me.Alf_00.UsarToolTip = False
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = True
        Me.Alf_00.VacioValorPorDefecto = Nothing
        '
        'SicoPanel2
        '
        Me.SicoPanel2.Ajustar_Fondo = False
        Me.SicoPanel2.Ajustar_Texto_Imagen = False
        Me.SicoPanel2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel2.AutoCentrado = False
        Me.SicoPanel2.BCargando = False
        Me.SicoPanel2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.SicoPanel2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.SicoPanel2.BevelWidth = 2
        Me.SicoPanel2.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoPanel2.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.SicoPanel2.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel2.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel2.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel2.Controls.Add(Me.Fec_00)
        Me.SicoPanel2.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel2.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel2.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel2.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel2.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel2.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel2.FormAnchoBarra = 20
        Me.SicoPanel2.FormBotonCerrar = False
        Me.SicoPanel2.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel2.GradosGiro_Texto = 0!
        Me.SicoPanel2.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel2.Location = New System.Drawing.Point(335, 158)
        Me.SicoPanel2.Multilinea = False
        Me.SicoPanel2.Name = "SicoPanel2"
        Me.SicoPanel2.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel2.Personalizado = Nothing
        Me.SicoPanel2.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel2.SimilForm = True
        Me.SicoPanel2.Size = New System.Drawing.Size(94, 52)
        Me.SicoPanel2.StreechImagen = False
        Me.SicoPanel2.TabIndex = 18017
        Me.SicoPanel2.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel2.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel2.Texto = ""
        Me.SicoPanel2.Texto_SimilForm = "    Fecha"
        Me.SicoPanel2.Timer_Activo = False
        Me.SicoPanel2.Timer_Tiempo = 500
        Me.SicoPanel2.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.Fec_00.Location = New System.Drawing.Point(7, 26)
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
        Me.Fec_00.TabIndex = 3
        Me.Fec_00.Tag1 = Nothing
        Me.Fec_00.Text = "14/03/2015"
        Me.Fec_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Fec_00.Texto_Boton = "..."
        Me.Fec_00.Texto_Enabled = True
        Me.Fec_00.UsarImagenPorDefecto = False
        Me.Fec_00.VacioValorPorDefecto = Nothing
        '
        'SicoPanel1
        '
        Me.SicoPanel1.Ajustar_Fondo = False
        Me.SicoPanel1.Ajustar_Texto_Imagen = False
        Me.SicoPanel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel1.AutoCentrado = False
        Me.SicoPanel1.BCargando = False
        Me.SicoPanel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.SicoPanel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.SicoPanel1.BevelWidth = 2
        Me.SicoPanel1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoPanel1.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.SicoPanel1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel1.Controls.Add(Me.pnSerie)
        Me.SicoPanel1.Controls.Add(Me.Alf_01)
        Me.SicoPanel1.Controls.Add(Me.Alf_02)
        Me.SicoPanel1.Controls.Add(Me.Label5)
        Me.SicoPanel1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel1.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel1.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel1.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel1.FormAnchoBarra = 20
        Me.SicoPanel1.FormBotonCerrar = False
        Me.SicoPanel1.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel1.GradosGiro_Texto = 0!
        Me.SicoPanel1.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.Location = New System.Drawing.Point(194, 158)
        Me.SicoPanel1.Multilinea = False
        Me.SicoPanel1.Name = "SicoPanel1"
        Me.SicoPanel1.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel1.Personalizado = Nothing
        Me.SicoPanel1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel1.SimilForm = True
        Me.SicoPanel1.Size = New System.Drawing.Size(137, 52)
        Me.SicoPanel1.StreechImagen = False
        Me.SicoPanel1.TabIndex = 18018
        Me.SicoPanel1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel1.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel1.Texto = ""
        Me.SicoPanel1.Texto_SimilForm = "Serie       Número"
        Me.SicoPanel1.Timer_Activo = False
        Me.SicoPanel1.Timer_Tiempo = 500
        Me.SicoPanel1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'pnSerie
        '
        Me.pnSerie.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.pnSerie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnSerie.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnSerie.ForeColor = System.Drawing.Color.Green
        Me.pnSerie.Location = New System.Drawing.Point(39, 26)
        Me.pnSerie.Name = "pnSerie"
        Me.pnSerie.Size = New System.Drawing.Size(22, 21)
        Me.pnSerie.TabIndex = 15191
        Me.pnSerie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.Alf_01.BotonBusqueda = False
        Me.Alf_01.BotonEscalarPicture = False
        Me.Alf_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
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
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(8, 26)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 3
        Me.Alf_01.MaxLengthAutoAjuste = False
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
        Me.Alf_01.SinFiltro = False
        Me.Alf_01.Size = New System.Drawing.Size(32, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = "Serie"
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = "..."
        Me.Alf_01.Texto_Enabled = True
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = ""
        Me.Alf_01.UsarToolTip = False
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
        Me.Alf_02.BotonBusqueda = False
        Me.Alf_02.BotonEscalarPicture = False
        Me.Alf_02.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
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
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(72, 26)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 6
        Me.Alf_02.MaxLengthAutoAjuste = True
        Me.Alf_02.MuestraFoco_Boton = True
        Me.Alf_02.Multilinea_Boton = False
        Me.Alf_02.Name = "Alf_02"
        Me.Alf_02.Obligatorio = True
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
        Me.Alf_02.Size = New System.Drawing.Size(58, 21)
        Me.Alf_02.TabIndex = 2
        Me.Alf_02.TablaCaracteres = ""
        Me.Alf_02.Tag1 = "Nº Documento"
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
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(61, 28)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(11, 17)
        Me.Label5.TabIndex = 15134
        Me.Label5.Text = "/"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SicoGroupBox3
        '
        Me.SicoGroupBox3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox3.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox3.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox3.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox3.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox3.Controls.Add(Me.pnCliente)
        Me.SicoGroupBox3.Controls.Add(Me.Label1)
        Me.SicoGroupBox3.Controls.Add(Me.Label10)
        Me.SicoGroupBox3.Controls.Add(Me.pnNReparacion)
        Me.SicoGroupBox3.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox3.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox3.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox3.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox3.Location = New System.Drawing.Point(18, 50)
        Me.SicoGroupBox3.Name = "SicoGroupBox3"
        Me.SicoGroupBox3.Orden = Nothing
        Me.SicoGroupBox3.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox3.Size = New System.Drawing.Size(680, 85)
        Me.SicoGroupBox3.TabIndex = 18019
        Me.SicoGroupBox3.Tag1 = Nothing
        Me.SicoGroupBox3.Texto = "Reparación seleccionada"
        '
        'pnCliente
        '
        Me.pnCliente.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnCliente.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnCliente.ForeColor = System.Drawing.Color.Blue
        Me.pnCliente.Location = New System.Drawing.Point(150, 53)
        Me.pnCliente.Name = "pnCliente"
        Me.pnCliente.Size = New System.Drawing.Size(515, 21)
        Me.pnCliente.TabIndex = 18027
        Me.pnCliente.Text = "2008-256326"
        Me.pnCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(17, 53)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(131, 21)
        Me.Label1.TabIndex = 18026
        Me.Label1.Text = "Cliente"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label10
        '
        Me.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(17, 29)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(131, 21)
        Me.Label10.TabIndex = 18025
        Me.Label10.Text = "Número Reparación"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnTipoDoc
        '
        Me.pnTipoDoc.BackColor = System.Drawing.SystemColors.Control
        Me.pnTipoDoc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnTipoDoc.Controls.Add(Me.Label2)
        Me.pnTipoDoc.Controls.Add(Me.pnR)
        Me.pnTipoDoc.Controls.Add(Me.Label3)
        Me.pnTipoDoc.Controls.Add(Me.pnD)
        Me.pnTipoDoc.Controls.Add(Me.pnA)
        Me.pnTipoDoc.Controls.Add(Me.Label13)
        Me.pnTipoDoc.Location = New System.Drawing.Point(19, 211)
        Me.pnTipoDoc.Name = "pnTipoDoc"
        Me.pnTipoDoc.Size = New System.Drawing.Size(241, 91)
        Me.pnTipoDoc.TabIndex = 18020
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Gray
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Yellow
        Me.Label2.Location = New System.Drawing.Point(1, 1)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(236, 21)
        Me.Label2.TabIndex = 15235
        Me.Label2.Text = "Tipo Documento"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnR
        '
        Me.pnR.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnR.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.pnR.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnR.ForeColor = System.Drawing.Color.White
        Me.pnR.Location = New System.Drawing.Point(120, 67)
        Me.pnR.Name = "pnR"
        Me.pnR.Size = New System.Drawing.Size(118, 21)
        Me.pnR.TabIndex = 15233
        Me.pnR.Text = "R = Rect. Simpli."
        Me.pnR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Gray
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Yellow
        Me.Label3.Location = New System.Drawing.Point(120, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(118, 21)
        Me.Label3.TabIndex = 15232
        Me.Label3.Text = "FACTURAS"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnD
        '
        Me.pnD.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnD.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnD.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.pnD.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnD.ForeColor = System.Drawing.Color.White
        Me.pnD.Location = New System.Drawing.Point(120, 45)
        Me.pnD.Name = "pnD"
        Me.pnD.Size = New System.Drawing.Size(118, 21)
        Me.pnD.TabIndex = 15229
        Me.pnD.Text = "D = Rectificativa"
        Me.pnD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnA
        '
        Me.pnA.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnA.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnA.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.pnA.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnA.ForeColor = System.Drawing.Color.White
        Me.pnA.Location = New System.Drawing.Point(1, 45)
        Me.pnA.Name = "pnA"
        Me.pnA.Size = New System.Drawing.Size(118, 21)
        Me.pnA.TabIndex = 15208
        Me.pnA.Text = "A = Abono"
        Me.pnA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Gray
        Me.Label13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label13.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Yellow
        Me.Label13.Location = New System.Drawing.Point(1, 23)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(118, 21)
        Me.Label13.TabIndex = 15202
        Me.Label13.Text = "ALBARANES"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
        Me.Btn_00.BCargando = False
        Me.Btn_00.BevelWidth = 1
        Me.Btn_00.BotonEscalarPicture = False
        Me.Btn_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.Btn_00.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.Btn_00.Color_Solido = System.Drawing.SystemColors.ButtonFace
        Me.Btn_00.ColorFuente = System.Drawing.Color.Black
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.EfectoHoverDefecto = False
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 27
        Me.Btn_00.EspecialValor = "F"
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Icono = CType(resources.GetObject("Btn_00.Icono"), System.Drawing.Icon)
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 10)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.Btn_00.Location = New System.Drawing.Point(444, 158)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(99, 81)
        Me.Btn_00.TabIndex = 18021
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_00.Text = "Grabar"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'pnDesGestor
        '
        Me.pnDesGestor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesGestor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesGestor.ForeColor = System.Drawing.Color.Blue
        Me.pnDesGestor.Location = New System.Drawing.Point(160, 218)
        Me.pnDesGestor.Name = "pnDesGestor"
        Me.pnDesGestor.Size = New System.Drawing.Size(269, 21)
        Me.pnDesGestor.TabIndex = 18024
        Me.pnDesGestor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Alf_03.EspecialTecla = 0
        Me.Alf_03.EspecialValor = ""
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
        Me.Alf_03.Location = New System.Drawing.Point(111, 218)
        Me.Alf_03.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_03.MaxLength = 2
        Me.Alf_03.MaxLengthAutoAjuste = True
        Me.Alf_03.MuestraFoco_Boton = True
        Me.Alf_03.Multilinea_Boton = False
        Me.Alf_03.Name = "Alf_03"
        Me.Alf_03.Obligatorio = True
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
        Me.Alf_03.Size = New System.Drawing.Size(48, 21)
        Me.Alf_03.TabIndex = 4
        Me.Alf_03.TablaCaracteres = ""
        Me.Alf_03.Tag1 = "Gestor"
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
        'Label6
        '
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(20, 218)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 21)
        Me.Label6.TabIndex = 18023
        Me.Label6.Text = "Tramitado Por"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmAbonoReparacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(717, 318)
        Me.Controls.Add(Me.pnTipoDoc)
        Me.Controls.Add(Me.Btn_00)
        Me.Controls.Add(Me.Alf_03)
        Me.Controls.Add(Me.pnDesGestor)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.SicoGroupBox3)
        Me.Controls.Add(Me.SicoPanel1)
        Me.Controls.Add(Me.SicoPanel2)
        Me.Controls.Add(Me.SicoPanel4)
        Me.Controls.Add(Me.oBotonera)
        Me.FocoActual = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmAbonoReparacion"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Crear abono de reparación"
        Me.oBotonera.ResumeLayout(False)
        Me.SicoPanel4.ResumeLayout(False)
        Me.SicoPanel2.ResumeLayout(False)
        Me.SicoPanel1.ResumeLayout(False)
        Me.SicoGroupBox3.ResumeLayout(False)
        Me.pnTipoDoc.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnNReparacion As System.Windows.Forms.Label
    Friend WithEvents SicoPanel4 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents SicoPanel2 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Fec_00 As SicontrolesWindowsNET.Texto.SicoFecha
    Friend WithEvents SicoPanel1 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents pnSerie As Label
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label5 As Label
    Friend WithEvents pnDesDoc As Label
    Friend WithEvents SicoGroupBox3 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents pnCliente As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents pnTipoDoc As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents pnR As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents pnD As Label
    Friend WithEvents pnA As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnDesGestor As Label
    Friend WithEvents Alf_03 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label6 As Label
End Class
