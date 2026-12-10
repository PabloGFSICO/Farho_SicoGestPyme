<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBuscaSinNumero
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBuscaSinNumero))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.GridDocumentos = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.GridDetalle = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnDetalle = New System.Windows.Forms.Label()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBar.SuspendLayout()
        CType(Me.GridDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnSuperior.SuspendLayout()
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_01, Me.btnOpciones_02}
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
        Me.oBar.Size = New System.Drawing.Size(821, 33)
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
        Me.btnOpciones_00.Size = New System.Drawing.Size(162, 33)
        Me.btnOpciones_00.TabIndex = 102
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(14, 13, 56, 13)
        Me.btnOpciones_00.Text = "Recuperar documento"
        Me.btnOpciones_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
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
        Me.btnOpciones_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_02.Location = New System.Drawing.Point(736, 0)
        Me.btnOpciones_02.MuestraFoco = False
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_02.TabIndex = 104
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_02.Text = "&Fin"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.btnOpciones_02.UseVisualStyleBackColor = False
        '
        'GridDocumentos
        '
        Me.GridDocumentos.AutoResize = True
        Me.GridDocumentos.AutoSearchDelay = 2.0R
        Me.GridDocumentos.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridDocumentos.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridDocumentos.Cols = 4
        Me.GridDocumentos.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.GridDocumentos.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridDocumentos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridDocumentos.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridDocumentos.Location = New System.Drawing.Point(0, 3)
        Me.GridDocumentos.Name = "GridDocumentos"
        Me.GridDocumentos.NodeClosedPicture = Nothing
        Me.GridDocumentos.NodeOpenPicture = Nothing
        Me.GridDocumentos.OutlineCol = -1
        Me.GridDocumentos.Size = New System.Drawing.Size(821, 299)
        Me.GridDocumentos.StyleInfo = resources.GetString("GridDocumentos.StyleInfo")
        Me.GridDocumentos.TabIndex = 1
        Me.GridDocumentos.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.GridDocumentos)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 33)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(821, 303)
        Me.pnSuperior.TabIndex = 0
        Me.pnSuperior.TabStop = True
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.GridDetalle)
        Me.pnInferior.Controls.Add(Me.pnDetalle)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnInferior.Location = New System.Drawing.Point(0, 336)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(821, 250)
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
        Me.GridDetalle.Location = New System.Drawing.Point(0, 25)
        Me.GridDetalle.Name = "GridDetalle"
        Me.GridDetalle.NodeClosedPicture = Nothing
        Me.GridDetalle.NodeOpenPicture = Nothing
        Me.GridDetalle.OutlineCol = -1
        Me.GridDetalle.SheetBorder = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.GridDetalle.Size = New System.Drawing.Size(821, 225)
        Me.GridDetalle.StyleInfo = resources.GetString("GridDetalle.StyleInfo")
        Me.GridDetalle.TabIndex = 2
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
        Me.pnDetalle.Size = New System.Drawing.Size(821, 25)
        Me.pnDetalle.TabIndex = 18026
        Me.pnDetalle.Text = "Detalle"
        Me.pnDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(168, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(147, 33)
        Me.btnOpciones_01.TabIndex = 103
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(0!, 0!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(0, 0, 0, 0)
        Me.btnOpciones_01.Text = "Eliminar documento"
        Me.btnOpciones_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'frmBuscaSinNumero
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(821, 586)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.pnSuperior)
        Me.Controls.Add(Me.oBar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmBuscaSinNumero"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Busqueda de Albarán/Factura"
        Me.oBar.ResumeLayout(False)
        CType(Me.GridDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnSuperior.ResumeLayout(False)
        Me.pnInferior.ResumeLayout(False)
        CType(Me.GridDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents GridDocumentos As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnSuperior As System.Windows.Forms.Panel
    Friend WithEvents pnInferior As System.Windows.Forms.Panel
    Friend WithEvents GridDetalle As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnDetalle As System.Windows.Forms.Label
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
