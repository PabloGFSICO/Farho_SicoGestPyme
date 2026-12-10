<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNotas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNotas))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnImprimir = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnGuardar = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnBorrar = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnFin = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.PrintDoc = New System.Drawing.Printing.PrintDocument()
        Me.AlfNotas = New SicontrolesWindowsNET.Texto.SicoTextoMultilinea()
        Me.oBotonera.SuspendLayout()
        Me.SuspendLayout()
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "CheckNo16x16.png")
        Me.imageList1.Images.SetKeyName(1, "Ok16x16.png")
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
        Me.oBotonera.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.oBotonera.AnchoSeparador = 1
        Me.oBotonera.AplicaPropiedadesGenerales = False
        Me.oBotonera.AutoCentrado = False
        Me.oBotonera.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.oBotonera.BCargando = False
        Me.oBotonera.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBotonera.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBotonera.BevelWidth = 0
        Me.oBotonera.BotonDrcha = False
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnImprimir, Me.btnGuardar, Me.btnBorrar, Me.btnFin}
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
        Me.oBotonera.Color_Solido_Panel = System.Drawing.Color.Yellow
        Me.oBotonera.ColorFuente = System.Drawing.Color.Black
        Me.oBotonera.Columnas = 10
        Me.oBotonera.Controls.Add(Me.btnImprimir)
        Me.oBotonera.Controls.Add(Me.btnGuardar)
        Me.oBotonera.Controls.Add(Me.btnBorrar)
        Me.oBotonera.Controls.Add(Me.btnFin)
        Me.oBotonera.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.oBotonera.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.oBotonera.Dibujar_Efecto_Hover = True
        Me.oBotonera.Dibujar_Efecto_Presionado = True
        Me.oBotonera.DibujarBorde = True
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
        Me.oBotonera.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.oBotonera.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.oBotonera.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.oBotonera.Location = New System.Drawing.Point(0, 0)
        Me.oBotonera.MuestraFoco = True
        Me.oBotonera.Multilinea = False
        Me.oBotonera.Name = "oBotonera"
        Me.oBotonera.Padding = New System.Windows.Forms.Padding(0)
        Me.oBotonera.PaddingBotones = False
        Me.oBotonera.PermitirSeparador = True
        Me.oBotonera.Personalizado = Nothing
        Me.oBotonera.PrefijoSeparadores = "Sep"
        Me.oBotonera.SelectedIndex = -1
        Me.oBotonera.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.Sentido_GradientMode_Panel = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.SeparacionBotones = 3
        Me.oBotonera.SimilForm = False
        Me.oBotonera.Size = New System.Drawing.Size(892, 33)
        Me.oBotonera.StreechImagen = False
        Me.oBotonera.TabIndex = 214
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
        'btnImprimir
        '
        Me.btnImprimir.Ajustar_Texto_Imagen = False
        Me.btnImprimir.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnImprimir.AutoSize = True
        Me.btnImprimir.BCargando = False
        Me.btnImprimir.BevelWidth = 0
        Me.btnImprimir.BotonEscalarPicture = False
        Me.btnImprimir.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnImprimir.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnImprimir.CambioSentidoDegradado = 0
        Me.btnImprimir.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnImprimir.Check_Checked = False
        Me.btnImprimir.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnImprimir.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnImprimir.Check_Usar = False
        Me.btnImprimir.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnImprimir.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnImprimir.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnImprimir.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnImprimir.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnImprimir.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnImprimir.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnImprimir.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnImprimir.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnImprimir.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnImprimir.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnImprimir.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnImprimir.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnImprimir.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnImprimir.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnImprimir.ColorFuente = System.Drawing.Color.Black
        Me.btnImprimir.Control_Foco = Nothing
        Me.btnImprimir.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnImprimir.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnImprimir.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnImprimir.Dibujar_Efecto_Hover = False
        Me.btnImprimir.Dibujar_Efecto_Presionado = True
        Me.btnImprimir.DibujarBorde = False
        Me.btnImprimir.EfectoHoverDefecto = True
        Me.btnImprimir.EfectoPresionadoDefecto = True
        Me.btnImprimir.EspecialTecla = 0
        Me.btnImprimir.EspecialValor = Nothing
        Me.btnImprimir.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnImprimir.Font3D_Color = System.Drawing.Color.White
        Me.btnImprimir.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimir.HabilitaCursorAbajo = True
        Me.btnImprimir.HabilitaCursorArriba = True
        Me.btnImprimir.HabilitaEnter = False
        Me.btnImprimir.HabilitaTab = True
        Me.btnImprimir.Icono = CType(resources.GetObject("btnImprimir.Icono"), System.Drawing.Icon)
        Me.btnImprimir.Image = CType(resources.GetObject("btnImprimir.Image"), System.Drawing.Image)
        Me.btnImprimir.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnImprimir.ImagenAjustesTamaño = New System.Drawing.Size(24, 24)
        Me.btnImprimir.Location = New System.Drawing.Point(0, 0)
        Me.btnImprimir.MuestraFoco = False
        Me.btnImprimir.Multilinea = False
        Me.btnImprimir.Name = "btnImprimir"
        Me.btnImprimir.Orden = Nothing
        Me.btnImprimir.OutlookBar_AlineacionDerecha = False
        Me.btnImprimir.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnImprimir.Size = New System.Drawing.Size(40, 33)
        Me.btnImprimir.TabIndex = 216
        Me.btnImprimir.Tag1 = Nothing
        Me.btnImprimir.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.btnImprimir.TamCajaEnterRc = New System.Drawing.Rectangle(37, 10, 10, 13)
        Me.btnImprimir.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnImprimir.Texto2 = ""
        Me.btnImprimir.TextoArribaAbajo = False
        Me.btnImprimir.UseVisualStyleBackColor = False
        '
        'btnGuardar
        '
        Me.btnGuardar.Ajustar_Texto_Imagen = False
        Me.btnGuardar.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnGuardar.BCargando = False
        Me.btnGuardar.BevelWidth = 0
        Me.btnGuardar.BotonEscalarPicture = False
        Me.btnGuardar.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnGuardar.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnGuardar.CambioSentidoDegradado = 0
        Me.btnGuardar.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnGuardar.Check_Checked = False
        Me.btnGuardar.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnGuardar.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnGuardar.Check_Usar = False
        Me.btnGuardar.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnGuardar.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnGuardar.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnGuardar.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnGuardar.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnGuardar.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGuardar.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnGuardar.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGuardar.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnGuardar.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnGuardar.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnGuardar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnGuardar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnGuardar.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnGuardar.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnGuardar.ColorFuente = System.Drawing.Color.Black
        Me.btnGuardar.Control_Foco = Nothing
        Me.btnGuardar.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnGuardar.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnGuardar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnGuardar.Dibujar_Efecto_Hover = False
        Me.btnGuardar.Dibujar_Efecto_Presionado = True
        Me.btnGuardar.DibujarBorde = False
        Me.btnGuardar.EfectoHoverDefecto = True
        Me.btnGuardar.EfectoPresionadoDefecto = True
        Me.btnGuardar.EspecialTecla = 0
        Me.btnGuardar.EspecialValor = Nothing
        Me.btnGuardar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGuardar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnGuardar.Font3D_Color = System.Drawing.Color.White
        Me.btnGuardar.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGuardar.HabilitaCursorAbajo = True
        Me.btnGuardar.HabilitaCursorArriba = True
        Me.btnGuardar.HabilitaEnter = False
        Me.btnGuardar.HabilitaTab = True
        Me.btnGuardar.Icono = CType(resources.GetObject("btnGuardar.Icono"), System.Drawing.Icon)
        Me.btnGuardar.Image = CType(resources.GetObject("btnGuardar.Image"), System.Drawing.Image)
        Me.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnGuardar.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnGuardar.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnGuardar.Location = New System.Drawing.Point(46, 0)
        Me.btnGuardar.MuestraFoco = False
        Me.btnGuardar.Multilinea = False
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Orden = Nothing
        Me.btnGuardar.OutlookBar_AlineacionDerecha = False
        Me.btnGuardar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnGuardar.Size = New System.Drawing.Size(85, 33)
        Me.btnGuardar.TabIndex = 217
        Me.btnGuardar.Tag1 = Nothing
        Me.btnGuardar.TamCajaEnter = New System.Drawing.SizeF(50.22281!, 13.82519!)
        Me.btnGuardar.TamCajaEnterRc = New System.Drawing.Rectangle(47, 13, 55, 13)
        Me.btnGuardar.Text = "&Grabar"
        Me.btnGuardar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnGuardar.Texto2 = ""
        Me.btnGuardar.TextoArribaAbajo = False
        Me.btnGuardar.UseVisualStyleBackColor = False
        '
        'btnBorrar
        '
        Me.btnBorrar.Ajustar_Texto_Imagen = False
        Me.btnBorrar.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnBorrar.BCargando = False
        Me.btnBorrar.BevelWidth = 0
        Me.btnBorrar.BotonEscalarPicture = False
        Me.btnBorrar.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnBorrar.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnBorrar.CambioSentidoDegradado = 0
        Me.btnBorrar.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBorrar.Check_Checked = False
        Me.btnBorrar.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnBorrar.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnBorrar.Check_Usar = False
        Me.btnBorrar.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnBorrar.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnBorrar.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnBorrar.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnBorrar.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnBorrar.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnBorrar.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnBorrar.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnBorrar.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnBorrar.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnBorrar.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnBorrar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnBorrar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnBorrar.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnBorrar.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnBorrar.ColorFuente = System.Drawing.Color.Black
        Me.btnBorrar.Control_Foco = Nothing
        Me.btnBorrar.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnBorrar.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnBorrar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnBorrar.Dibujar_Efecto_Hover = False
        Me.btnBorrar.Dibujar_Efecto_Presionado = True
        Me.btnBorrar.DibujarBorde = False
        Me.btnBorrar.EfectoHoverDefecto = True
        Me.btnBorrar.EfectoPresionadoDefecto = True
        Me.btnBorrar.EspecialTecla = 0
        Me.btnBorrar.EspecialValor = Nothing
        Me.btnBorrar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBorrar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnBorrar.Font3D_Color = System.Drawing.Color.White
        Me.btnBorrar.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBorrar.HabilitaCursorAbajo = True
        Me.btnBorrar.HabilitaCursorArriba = True
        Me.btnBorrar.HabilitaEnter = False
        Me.btnBorrar.HabilitaTab = True
        Me.btnBorrar.Icono = CType(resources.GetObject("btnBorrar.Icono"), System.Drawing.Icon)
        Me.btnBorrar.Image = CType(resources.GetObject("btnBorrar.Image"), System.Drawing.Image)
        Me.btnBorrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBorrar.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnBorrar.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnBorrar.Location = New System.Drawing.Point(137, 0)
        Me.btnBorrar.MuestraFoco = False
        Me.btnBorrar.Multilinea = False
        Me.btnBorrar.Name = "btnBorrar"
        Me.btnBorrar.Orden = Nothing
        Me.btnBorrar.OutlookBar_AlineacionDerecha = False
        Me.btnBorrar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnBorrar.Size = New System.Drawing.Size(85, 33)
        Me.btnBorrar.TabIndex = 218
        Me.btnBorrar.Tag1 = Nothing
        Me.btnBorrar.TamCajaEnter = New System.Drawing.SizeF(40.1359!, 13.82519!)
        Me.btnBorrar.TamCajaEnterRc = New System.Drawing.Rectangle(52, 13, 45, 13)
        Me.btnBorrar.Text = "&Borrar"
        Me.btnBorrar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnBorrar.Texto2 = ""
        Me.btnBorrar.TextoArribaAbajo = False
        Me.btnBorrar.UseVisualStyleBackColor = False
        '
        'btnFin
        '
        Me.btnFin.Ajustar_Texto_Imagen = False
        Me.btnFin.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.btnFin.BCargando = False
        Me.btnFin.BevelWidth = 0
        Me.btnFin.BotonEscalarPicture = False
        Me.btnFin.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnFin.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnFin.CambioSentidoDegradado = 0
        Me.btnFin.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFin.Check_Checked = False
        Me.btnFin.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnFin.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnFin.Check_Usar = False
        Me.btnFin.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnFin.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnFin.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnFin.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnFin.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnFin.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFin.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnFin.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFin.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnFin.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFin.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnFin.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnFin.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnFin.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnFin.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnFin.ColorFuente = System.Drawing.Color.Black
        Me.btnFin.Control_Foco = Nothing
        Me.btnFin.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnFin.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnFin.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnFin.Dibujar_Efecto_Hover = False
        Me.btnFin.Dibujar_Efecto_Presionado = True
        Me.btnFin.DibujarBorde = False
        Me.btnFin.EfectoHoverDefecto = True
        Me.btnFin.EfectoPresionadoDefecto = True
        Me.btnFin.EspecialTecla = 0
        Me.btnFin.EspecialValor = Nothing
        Me.btnFin.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFin.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnFin.Font3D_Color = System.Drawing.Color.White
        Me.btnFin.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFin.HabilitaCursorAbajo = True
        Me.btnFin.HabilitaCursorArriba = True
        Me.btnFin.HabilitaEnter = False
        Me.btnFin.HabilitaTab = True
        Me.btnFin.Icono = CType(resources.GetObject("btnFin.Icono"), System.Drawing.Icon)
        Me.btnFin.Image = CType(resources.GetObject("btnFin.Image"), System.Drawing.Image)
        Me.btnFin.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFin.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnFin.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnFin.Location = New System.Drawing.Point(807, 0)
        Me.btnFin.MuestraFoco = False
        Me.btnFin.Multilinea = False
        Me.btnFin.Name = "btnFin"
        Me.btnFin.Orden = Nothing
        Me.btnFin.OutlookBar_AlineacionDerecha = True
        Me.btnFin.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnFin.Size = New System.Drawing.Size(85, 33)
        Me.btnFin.TabIndex = 219
        Me.btnFin.Tag1 = Nothing
        Me.btnFin.TamCajaEnter = New System.Drawing.SizeF(0!, 0!)
        Me.btnFin.TamCajaEnterRc = New System.Drawing.Rectangle(0, 0, 0, 0)
        Me.btnFin.Text = "&Fin"
        Me.btnFin.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnFin.Texto2 = ""
        Me.btnFin.TextoArribaAbajo = False
        Me.btnFin.UseVisualStyleBackColor = False
        '
        'PrintDoc
        '
        '
        'AlfNotas
        '
        Me.AlfNotas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.AlfNotas.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.AlfNotas.CaretaAlto = 18
        Me.AlfNotas.CaretaAncho = 4
        Me.AlfNotas.Control_Foco = Nothing
        Me.AlfNotas.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.AlfNotas.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.AlfNotas.EOLTab = True
        Me.AlfNotas.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.AlfNotas.FocusSelect = False
        Me.AlfNotas.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AlfNotas.Location = New System.Drawing.Point(2, 37)
        Me.AlfNotas.Multiline = True
        Me.AlfNotas.Name = "AlfNotas"
        Me.AlfNotas.Read_Only = False
        Me.AlfNotas.Size = New System.Drawing.Size(878, 411)
        Me.AlfNotas.TabIndex = 0
        Me.AlfNotas.Texto_Enabled = True
        '
        'frmNotas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(892, 460)
        Me.Controls.Add(Me.AlfNotas)
        Me.Controls.Add(Me.oBotonera)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmNotas"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Notas"
        Me.oBotonera.ResumeLayout(False)
        Me.oBotonera.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Private WithEvents imageList1 As System.Windows.Forms.ImageList
    Private WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Private WithEvents btnGuardar As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnBorrar As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnFin As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnImprimir As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents PrintDoc As System.Drawing.Printing.PrintDocument
    Friend WithEvents AlfNotas As SicontrolesWindowsNET.Texto.SicoTextoMultilinea
End Class
