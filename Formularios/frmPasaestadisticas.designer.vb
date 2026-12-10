<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPasaestadisticas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPasaestadisticas))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Mespase = New SicontrolesWindowsNET.Combos.SicoComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Mensaje = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.SicoLabel8 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel4 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.PGB = New System.Windows.Forms.ProgressBar()
        Me.Actual = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Total = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.SicoPanel1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.oBotonera.SuspendLayout()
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
        Me.btnOpciones_02.Location = New System.Drawing.Point(532, 0)
        Me.btnOpciones_02.MuestraFoco = True
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(75, 33)
        Me.btnOpciones_02.TabIndex = 103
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
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_02}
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
        Me.oBotonera.Size = New System.Drawing.Size(607, 33)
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
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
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
        Me.btnOpciones_00.Text = "Acumular"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'Mespase
        '
        Me.Mespase.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Mespase.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Mespase.BackColor = System.Drawing.Color.White
        Me.Mespase.BorderColor = System.Drawing.Color.Black
        Me.Mespase.CausesValidation = False
        Me.Mespase.Control_Foco = Nothing
        Me.Mespase.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Mespase.Cursor = System.Windows.Forms.Cursors.Default
        Me.Mespase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Mespase.EspecialTecla = 0
        Me.Mespase.EspecialValor = Nothing
        Me.Mespase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Mespase.FocusSelect = True
        Me.Mespase.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mespase.FormattingEnabled = True
        Me.Mespase.HabilitaCursorAbajo = False
        Me.Mespase.HabilitaCursorArriba = False
        Me.Mespase.HabilitaEnter = True
        Me.Mespase.HabilitaTab = True
        Me.Mespase.Location = New System.Drawing.Point(245, 75)
        Me.Mespase.Name = "Mespase"
        Me.Mespase.Orden = Nothing
        Me.Mespase.PermitirEscribir = True
        Me.Mespase.Size = New System.Drawing.Size(249, 21)
        Me.Mespase.TabIndex = 0
        Me.Mespase.Tag1 = Nothing
        Me.Mespase.Texto = ""
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(61, 76)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(183, 20)
        Me.Label3.TabIndex = 18015
        Me.Label3.Text = "Selecciones Mes a Acumular"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Mensaje
        '
        Me.Mensaje.Ajustar_Fondo = False
        Me.Mensaje.Ajustar_Texto_Imagen = False
        Me.Mensaje.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Mensaje.AutoCentrado = False
        Me.Mensaje.BackColor = System.Drawing.SystemColors.Control
        Me.Mensaje.BCargando = False
        Me.Mensaje.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Mensaje.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.Mensaje.BevelWidth = 0
        Me.Mensaje.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Mensaje.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.Mensaje.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Mensaje.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Mensaje.Color_Solido = System.Drawing.SystemColors.Control
        Me.Mensaje.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.Mensaje.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mensaje.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Mensaje.Font3D_Color = System.Drawing.Color.Empty
        Me.Mensaje.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mensaje.FontCaption_Color = System.Drawing.Color.White
        Me.Mensaje.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mensaje.ForeColor = System.Drawing.Color.Red
        Me.Mensaje.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.Mensaje.FormAnchoBarra = 20
        Me.Mensaje.FormBotonCerrar = False
        Me.Mensaje.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.Mensaje.GradosGiro_Texto = 0!
        Me.Mensaje.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.Mensaje.Location = New System.Drawing.Point(9, 160)
        Me.Mensaje.Multilinea = False
        Me.Mensaje.Name = "Mensaje"
        Me.Mensaje.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Mensaje.Padding = New System.Windows.Forms.Padding(1)
        Me.Mensaje.Personalizado = Nothing
        Me.Mensaje.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Mensaje.SimilForm = False
        Me.Mensaje.Size = New System.Drawing.Size(584, 28)
        Me.Mensaje.StreechImagen = False
        Me.Mensaje.TabIndex = 18021
        Me.Mensaje.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.Mensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Mensaje.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Mensaje.Texto = ""
        Me.Mensaje.Texto_SimilForm = ""
        Me.Mensaje.Timer_Activo = False
        Me.Mensaje.Timer_Tiempo = 500
        Me.Mensaje.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'SicoLabel8
        '
        Me.SicoLabel8.Ajustar_Texto_Imagen = False
        Me.SicoLabel8.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel8.Aplicar_Borde3D = False
        Me.SicoLabel8.AplicarDegradado = False
        Me.SicoLabel8.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel8.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel8.BevelWidth = 1
        Me.SicoLabel8.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel8.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel8.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel8.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel8.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel8.EspecialTecla = 0
        Me.SicoLabel8.EspecialValor = Nothing
        Me.SicoLabel8.EtiquetaEscalarPicture = False
        Me.SicoLabel8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel8.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel8.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel8.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel8.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel8.HabilitaCursorAbajo = True
        Me.SicoLabel8.HabilitaCursorArriba = True
        Me.SicoLabel8.HabilitaEnter = True
        Me.SicoLabel8.HabilitaTab = False
        Me.SicoLabel8.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel8.Location = New System.Drawing.Point(409, 194)
        Me.SicoLabel8.Mascara = ""
        Me.SicoLabel8.Multilinea = False
        Me.SicoLabel8.Name = "SicoLabel8"
        Me.SicoLabel8.Orden = Nothing
        Me.SicoLabel8.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel8.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoLabel8.Size = New System.Drawing.Size(99, 20)
        Me.SicoLabel8.TabIndex = 18020
        Me.SicoLabel8.Tag1 = Nothing
        Me.SicoLabel8.TagObject = Nothing
        Me.SicoLabel8.TagObjectSize = Nothing
        Me.SicoLabel8.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoLabel8.Texto = "Registro Actual"
        Me.SicoLabel8.TextoToolTip = ""
        Me.SicoLabel8.UsarToolTip = False
        Me.SicoLabel8.VerCero = False
        '
        'SicoLabel4
        '
        Me.SicoLabel4.Ajustar_Texto_Imagen = False
        Me.SicoLabel4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel4.Aplicar_Borde3D = False
        Me.SicoLabel4.AplicarDegradado = False
        Me.SicoLabel4.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel4.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel4.BevelWidth = 1
        Me.SicoLabel4.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel4.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel4.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel4.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel4.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel4.EspecialTecla = 0
        Me.SicoLabel4.EspecialValor = Nothing
        Me.SicoLabel4.EtiquetaEscalarPicture = False
        Me.SicoLabel4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel4.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel4.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel4.HabilitaCursorAbajo = True
        Me.SicoLabel4.HabilitaCursorArriba = True
        Me.SicoLabel4.HabilitaEnter = True
        Me.SicoLabel4.HabilitaTab = False
        Me.SicoLabel4.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel4.Location = New System.Drawing.Point(10, 194)
        Me.SicoLabel4.Mascara = ""
        Me.SicoLabel4.Multilinea = False
        Me.SicoLabel4.Name = "SicoLabel4"
        Me.SicoLabel4.Orden = Nothing
        Me.SicoLabel4.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel4.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoLabel4.Size = New System.Drawing.Size(99, 20)
        Me.SicoLabel4.TabIndex = 18019
        Me.SicoLabel4.Tag1 = Nothing
        Me.SicoLabel4.TagObject = Nothing
        Me.SicoLabel4.TagObjectSize = Nothing
        Me.SicoLabel4.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoLabel4.Texto = "Total Registros"
        Me.SicoLabel4.TextoToolTip = ""
        Me.SicoLabel4.UsarToolTip = False
        Me.SicoLabel4.VerCero = False
        '
        'PGB
        '
        Me.PGB.Location = New System.Drawing.Point(10, 220)
        Me.PGB.Name = "PGB"
        Me.PGB.Size = New System.Drawing.Size(581, 24)
        Me.PGB.TabIndex = 18018
        '
        'Actual
        '
        Me.Actual.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Actual.Ajusta_Alto_Boton = True
        Me.Actual.Ajustar_Texto_Imagen = False
        Me.Actual.AjustarDerechaPerderFoco = True
        Me.Actual.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Actual.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Actual.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Actual.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Actual.BackColorTexto = System.Drawing.SystemColors.ControlText
        Me.Actual.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Actual.BevelWidth_Boton = 1
        Me.Actual.BotonBusqueda = False
        Me.Actual.BotonEscalarPicture = False
        Me.Actual.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Actual.BotonHeight = 35
        Me.Actual.BotonPicture = Nothing
        Me.Actual.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Actual.BotonSeparacion = 2
        Me.Actual.BotonSiempreVisible = False
        Me.Actual.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Actual.BotonWidth = 25
        Me.Actual.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Actual.CambioSentidoDegradado = 0
        Me.Actual.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Actual.CaretaAlto = 13
        Me.Actual.CaretaAncho = 1
        Me.Actual.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Actual.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Actual.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Actual.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Actual.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Actual.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Actual.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Actual.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Actual.Color_Solido = System.Drawing.SystemColors.Control
        Me.Actual.Control_Foco_Boton = Nothing
        Me.Actual.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Actual.Control_Foco_Texto = Nothing
        Me.Actual.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Actual.Cursor = System.Windows.Forms.Cursors.Default
        Me.Actual.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Actual.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Actual.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Actual.Dibujar_Efecto_Hover_Boton = True
        Me.Actual.Dibujar_Efecto_Presionado_Boton = True
        Me.Actual.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Actual.EfectoHoverDefecto = True
        Me.Actual.EfectoPresionadoDefecto = True
        Me.Actual.EOLTab = False
        Me.Actual.EspecialTecla = 0
        Me.Actual.EspecialValor = Nothing
        Me.Actual.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Actual.FocusSelect = True
        Me.Actual.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Actual.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Actual.Font3D_Color = System.Drawing.Color.White
        Me.Actual.ForeColor = System.Drawing.Color.Red
        Me.Actual.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Actual.ForeColorTextoDisabled = System.Drawing.Color.Red
        Me.Actual.HabilitaCursorAbajo = True
        Me.Actual.HabilitaCursorArriba = True
        Me.Actual.HabilitaEnter = False
        Me.Actual.HabilitaTab = True
        Me.Actual.HeightAutoajuste = False
        Me.Actual.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Actual.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Actual.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Actual.InactiveBorderColor = System.Drawing.Color.Black
        Me.Actual.Insert = False
        Me.Actual.Location = New System.Drawing.Point(514, 194)
        Me.Actual.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Actual.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Actual.MaxLength = 5
        Me.Actual.MaxLengthAutoAjuste = False
        Me.Actual.MuestraFoco_Boton = True
        Me.Actual.Multilinea_Boton = False
        Me.Actual.Name = "Actual"
        Me.Actual.NumDecimales = 0
        Me.Actual.NumEnteros = 5
        Me.Actual.Obligatorio = False
        Me.Actual.Parent = Nothing
        Me.Actual.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Actual.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Actual.ReadOnly = False
        Me.Actual.SelectionLenght_Texto = 0
        Me.Actual.SelectionStart_Texto = 0
        Me.Actual.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Actual.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Actual.SepDecimales = ","
        Me.Actual.SepMiles = "."
        Me.Actual.Size = New System.Drawing.Size(78, 20)
        Me.Actual.TabIndex = 18017
        Me.Actual.TabStop = False
        Me.Actual.Tag1 = Nothing
        Me.Actual.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Actual.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Actual.Texto_Boton = "..."
        Me.Actual.Texto_Enabled = False
        Me.Actual.VacioValorPorDefecto = Nothing
        Me.Actual.ValorDecimal = "0"
        Me.Actual.Value = 0R
        Me.Actual.VerCero = False
        '
        'Total
        '
        Me.Total.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Total.Ajusta_Alto_Boton = True
        Me.Total.Ajustar_Texto_Imagen = False
        Me.Total.AjustarDerechaPerderFoco = True
        Me.Total.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Total.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Total.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Total.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Total.BackColorTexto = System.Drawing.SystemColors.ControlText
        Me.Total.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Total.BevelWidth_Boton = 1
        Me.Total.BotonBusqueda = False
        Me.Total.BotonEscalarPicture = False
        Me.Total.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Total.BotonHeight = 35
        Me.Total.BotonPicture = Nothing
        Me.Total.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Total.BotonSeparacion = 2
        Me.Total.BotonSiempreVisible = False
        Me.Total.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Total.BotonWidth = 25
        Me.Total.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Total.CambioSentidoDegradado = 0
        Me.Total.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Total.CaretaAlto = 13
        Me.Total.CaretaAncho = 1
        Me.Total.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Total.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Total.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Total.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Total.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Total.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Total.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Total.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Total.Color_Solido = System.Drawing.SystemColors.Control
        Me.Total.Control_Foco_Boton = Nothing
        Me.Total.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Total.Control_Foco_Texto = Nothing
        Me.Total.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Total.Cursor = System.Windows.Forms.Cursors.Default
        Me.Total.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Total.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Total.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Total.Dibujar_Efecto_Hover_Boton = True
        Me.Total.Dibujar_Efecto_Presionado_Boton = True
        Me.Total.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Total.EfectoHoverDefecto = True
        Me.Total.EfectoPresionadoDefecto = True
        Me.Total.EOLTab = False
        Me.Total.EspecialTecla = 0
        Me.Total.EspecialValor = Nothing
        Me.Total.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Total.FocusSelect = True
        Me.Total.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Total.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Total.Font3D_Color = System.Drawing.Color.White
        Me.Total.ForeColor = System.Drawing.Color.Red
        Me.Total.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Total.ForeColorTextoDisabled = System.Drawing.Color.Red
        Me.Total.HabilitaCursorAbajo = True
        Me.Total.HabilitaCursorArriba = True
        Me.Total.HabilitaEnter = False
        Me.Total.HabilitaTab = True
        Me.Total.HeightAutoajuste = False
        Me.Total.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Total.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Total.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Total.InactiveBorderColor = System.Drawing.Color.Black
        Me.Total.Insert = False
        Me.Total.Location = New System.Drawing.Point(115, 194)
        Me.Total.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Total.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Total.MaxLength = 5
        Me.Total.MaxLengthAutoAjuste = False
        Me.Total.MuestraFoco_Boton = True
        Me.Total.Multilinea_Boton = False
        Me.Total.Name = "Total"
        Me.Total.NumDecimales = 0
        Me.Total.NumEnteros = 5
        Me.Total.Obligatorio = False
        Me.Total.Parent = Nothing
        Me.Total.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Total.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Total.ReadOnly = False
        Me.Total.SelectionLenght_Texto = 0
        Me.Total.SelectionStart_Texto = 0
        Me.Total.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Total.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Total.SepDecimales = ","
        Me.Total.SepMiles = "."
        Me.Total.Size = New System.Drawing.Size(78, 20)
        Me.Total.TabIndex = 18016
        Me.Total.TabStop = False
        Me.Total.Tag1 = Nothing
        Me.Total.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Total.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Total.Texto_Boton = "..."
        Me.Total.Texto_Enabled = False
        Me.Total.VacioValorPorDefecto = Nothing
        Me.Total.ValorDecimal = "0"
        Me.Total.Value = 0R
        Me.Total.VerCero = False
        '
        'SicoPanel1
        '
        Me.SicoPanel1.Ajustar_Fondo = False
        Me.SicoPanel1.Ajustar_Texto_Imagen = False
        Me.SicoPanel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel1.AutoCentrado = False
        Me.SicoPanel1.BackColor = System.Drawing.SystemColors.Control
        Me.SicoPanel1.BCargando = False
        Me.SicoPanel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.SicoPanel1.BevelWidth = 0
        Me.SicoPanel1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel1.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.SicoPanel1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel1.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel1.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel1.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.ForeColor = System.Drawing.Color.Blue
        Me.SicoPanel1.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel1.FormAnchoBarra = 20
        Me.SicoPanel1.FormBotonCerrar = False
        Me.SicoPanel1.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel1.GradosGiro_Texto = 0!
        Me.SicoPanel1.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.Location = New System.Drawing.Point(0, 278)
        Me.SicoPanel1.Multilinea = False
        Me.SicoPanel1.Name = "SicoPanel1"
        Me.SicoPanel1.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoPanel1.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel1.Personalizado = Nothing
        Me.SicoPanel1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel1.SimilForm = False
        Me.SicoPanel1.Size = New System.Drawing.Size(607, 28)
        Me.SicoPanel1.StreechImagen = False
        Me.SicoPanel1.TabIndex = 18022
        Me.SicoPanel1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoPanel1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel1.Texto = "(Solo se acumularán datos facturados)"
        Me.SicoPanel1.Texto_SimilForm = ""
        Me.SicoPanel1.Timer_Activo = False
        Me.SicoPanel1.Timer_Tiempo = 500
        Me.SicoPanel1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'frmPasaestadisticas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(607, 306)
        Me.Controls.Add(Me.SicoPanel1)
        Me.Controls.Add(Me.Mensaje)
        Me.Controls.Add(Me.SicoLabel8)
        Me.Controls.Add(Me.SicoLabel4)
        Me.Controls.Add(Me.PGB)
        Me.Controls.Add(Me.Actual)
        Me.Controls.Add(Me.Total)
        Me.Controls.Add(Me.Mespase)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.oBotonera)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmPasaestadisticas"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Acumulación Mensual Estadisticas"
        Me.oBotonera.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Mespase As SicontrolesWindowsNET.Combos.SicoComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Mensaje As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoLabel8 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel4 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents PGB As ProgressBar
    Friend WithEvents Actual As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Total As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents SicoPanel1 As SicontrolesWindowsNET.Panel.SicoPanel
End Class
