<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmsuprimefacturas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmsuprimefacturas))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Desde_01 = New System.Windows.Forms.Label()
        Me.Desde_00 = New System.Windows.Forms.Label()
        Me.Desde_02 = New System.Windows.Forms.Label()
        Me.Desde_04 = New System.Windows.Forms.Label()
        Me.Desde_05 = New System.Windows.Forms.Label()
        Me.Desde_03 = New System.Windows.Forms.Label()
        Me.SicoPanel4 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnSerie = New System.Windows.Forms.Label()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.SicoGroupBox1 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.GridIVA = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Label70 = New System.Windows.Forms.Label()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Foco = New System.Windows.Forms.ListBox()
        Me.oBotonera.SuspendLayout()
        Me.SicoPanel4.SuspendLayout()
        Me.SicoGroupBox1.SuspendLayout()
        CType(Me.GridIVA, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.btnOpciones_02.Location = New System.Drawing.Point(759, 0)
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
        Me.oBotonera.Size = New System.Drawing.Size(845, 33)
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
        Me.btnOpciones_00.Text = "Suprimir"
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
        'Desde_01
        '
        Me.Desde_01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desde_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desde_01.ForeColor = System.Drawing.Color.Blue
        Me.Desde_01.Location = New System.Drawing.Point(12, 129)
        Me.Desde_01.Name = "Desde_01"
        Me.Desde_01.Size = New System.Drawing.Size(403, 21)
        Me.Desde_01.TabIndex = 18009
        Me.Desde_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desde_00
        '
        Me.Desde_00.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desde_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desde_00.ForeColor = System.Drawing.Color.Blue
        Me.Desde_00.Location = New System.Drawing.Point(12, 106)
        Me.Desde_00.Name = "Desde_00"
        Me.Desde_00.Size = New System.Drawing.Size(403, 21)
        Me.Desde_00.TabIndex = 18010
        Me.Desde_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desde_02
        '
        Me.Desde_02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desde_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desde_02.ForeColor = System.Drawing.Color.Blue
        Me.Desde_02.Location = New System.Drawing.Point(12, 153)
        Me.Desde_02.Name = "Desde_02"
        Me.Desde_02.Size = New System.Drawing.Size(403, 21)
        Me.Desde_02.TabIndex = 18011
        Me.Desde_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desde_04
        '
        Me.Desde_04.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desde_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desde_04.ForeColor = System.Drawing.Color.Blue
        Me.Desde_04.Location = New System.Drawing.Point(86, 178)
        Me.Desde_04.Name = "Desde_04"
        Me.Desde_04.Size = New System.Drawing.Size(328, 21)
        Me.Desde_04.TabIndex = 18012
        Me.Desde_04.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desde_05
        '
        Me.Desde_05.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desde_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desde_05.ForeColor = System.Drawing.Color.Blue
        Me.Desde_05.Location = New System.Drawing.Point(12, 203)
        Me.Desde_05.Name = "Desde_05"
        Me.Desde_05.Size = New System.Drawing.Size(403, 21)
        Me.Desde_05.TabIndex = 18013
        Me.Desde_05.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Desde_03
        '
        Me.Desde_03.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Desde_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Desde_03.ForeColor = System.Drawing.Color.Blue
        Me.Desde_03.Location = New System.Drawing.Point(12, 178)
        Me.Desde_03.Name = "Desde_03"
        Me.Desde_03.Size = New System.Drawing.Size(65, 21)
        Me.Desde_03.TabIndex = 18014
        Me.Desde_03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.SicoPanel4.Controls.Add(Me.Label4)
        Me.SicoPanel4.Controls.Add(Me.Label3)
        Me.SicoPanel4.Controls.Add(Me.Label2)
        Me.SicoPanel4.Controls.Add(Me.pnSerie)
        Me.SicoPanel4.Controls.Add(Me.Alf_02)
        Me.SicoPanel4.Controls.Add(Me.Alf_00)
        Me.SicoPanel4.Controls.Add(Me.Label1)
        Me.SicoPanel4.Controls.Add(Me.Alf_01)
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
        Me.SicoPanel4.Location = New System.Drawing.Point(12, 49)
        Me.SicoPanel4.Multilinea = False
        Me.SicoPanel4.Name = "SicoPanel4"
        Me.SicoPanel4.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel4.Personalizado = Nothing
        Me.SicoPanel4.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel4.SimilForm = True
        Me.SicoPanel4.Size = New System.Drawing.Size(403, 53)
        Me.SicoPanel4.StreechImagen = False
        Me.SicoPanel4.TabIndex = 18015
        Me.SicoPanel4.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel4.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel4.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel4.Texto = ""
        Me.SicoPanel4.Texto_SimilForm = ""
        Me.SicoPanel4.Timer_Activo = False
        Me.SicoPanel4.Timer_Tiempo = 500
        Me.SicoPanel4.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(272, 27)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 21)
        Me.Label4.TabIndex = 15194
        Me.Label4.Text = "Numero"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(141, 27)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 21)
        Me.Label3.TabIndex = 15193
        Me.Label3.Text = "Serie"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(9, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 21)
        Me.Label2.TabIndex = 15192
        Me.Label2.Text = "Factura / Abono"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnSerie
        '
        Me.pnSerie.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnSerie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnSerie.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnSerie.ForeColor = System.Drawing.Color.Green
        Me.pnSerie.Location = New System.Drawing.Point(232, 27)
        Me.pnSerie.Name = "pnSerie"
        Me.pnSerie.Size = New System.Drawing.Size(22, 21)
        Me.pnSerie.TabIndex = 15191
        Me.pnSerie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.Alf_02.Location = New System.Drawing.Point(337, 27)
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
        Me.Alf_02.Tag1 = ""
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
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(111, 27)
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
        Me.Alf_00.TablaCaracteres = "AaFf"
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
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(259, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(11, 17)
        Me.Label1.TabIndex = 15134
        Me.Label1.Text = "/"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.Alf_01.HabilitaTab = False
        Me.Alf_01.HeightAutoajuste = False
        Me.Alf_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(192, 27)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 3
        Me.Alf_01.MaxLengthAutoAjuste = True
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
        Me.Alf_01.Size = New System.Drawing.Size(37, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = ""
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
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
        'SicoGroupBox1
        '
        Me.SicoGroupBox1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox1.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox1.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox1.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox1.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox1.Controls.Add(Me.GridIVA)
        Me.SicoGroupBox1.Controls.Add(Me.Label70)
        Me.SicoGroupBox1.Controls.Add(Me.Num_00)
        Me.SicoGroupBox1.Font_Color = System.Drawing.Color.Red
        Me.SicoGroupBox1.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DRaised
        Me.SicoGroupBox1.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox1.Fuente = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox1.Location = New System.Drawing.Point(424, 38)
        Me.SicoGroupBox1.Name = "SicoGroupBox1"
        Me.SicoGroupBox1.Orden = Nothing
        Me.SicoGroupBox1.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmSobreBorde
        Me.SicoGroupBox1.Size = New System.Drawing.Size(414, 186)
        Me.SicoGroupBox1.TabIndex = 18016
        Me.SicoGroupBox1.Tag1 = Nothing
        Me.SicoGroupBox1.Texto = "Datos Factura"
        '
        'GridIVA
        '
        Me.GridIVA.AutoResize = True
        Me.GridIVA.AutoSearchDelay = 2.0R
        Me.GridIVA.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridIVA.Cols = 5
        Me.GridIVA.ColumnInfo = resources.GetString("GridIVA.ColumnInfo")
        Me.GridIVA.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridIVA.FixedCols = 0
        Me.GridIVA.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridIVA.GridColor = System.Drawing.Color.Black
        Me.GridIVA.GridColorFixed = System.Drawing.Color.Black
        Me.GridIVA.HighLight = C1.Win.C1FlexGrid.HighLightEnum.Never
        Me.GridIVA.Location = New System.Drawing.Point(12, 21)
        Me.GridIVA.Name = "GridIVA"
        Me.GridIVA.NodeClosedPicture = Nothing
        Me.GridIVA.NodeOpenPicture = Nothing
        Me.GridIVA.OutlineCol = -1
        Me.GridIVA.Rows = 4
        Me.GridIVA.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.GridIVA.Size = New System.Drawing.Size(390, 82)
        Me.GridIVA.StyleInfo = resources.GetString("GridIVA.StyleInfo")
        Me.GridIVA.TabIndex = 16004
        Me.GridIVA.TreeColor = System.Drawing.Color.DarkGray
        '
        'Label70
        '
        Me.Label70.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label70.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label70.Location = New System.Drawing.Point(8, 142)
        Me.Label70.Name = "Label70"
        Me.Label70.Size = New System.Drawing.Size(229, 33)
        Me.Label70.TabIndex = 16002
        Me.Label70.Text = "Total Documento "
        Me.Label70.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_00.Ajusta_Alto_Boton = True
        Me.Num_00.Ajustar_Texto_Imagen = False
        Me.Num_00.AjustarDerechaPerderFoco = True
        Me.Num_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_00.BackColor = System.Drawing.SystemColors.Control
        Me.Num_00.BackColorTexto = System.Drawing.Color.White
        Me.Num_00.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Num_00.BevelWidth_Boton = 1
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
        Me.Num_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Num_00.FocusSelect = True
        Me.Num_00.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_00.Font3D_Color = System.Drawing.Color.White
        Me.Num_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_00.ForeColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Num_00.HabilitaCursorAbajo = False
        Me.Num_00.HabilitaCursorArriba = True
        Me.Num_00.HabilitaEnter = True
        Me.Num_00.HabilitaTab = False
        Me.Num_00.HeightAutoajuste = False
        Me.Num_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_00.InactiveBorderColor = System.Drawing.Color.Black
        Me.Num_00.Insert = False
        Me.Num_00.Location = New System.Drawing.Point(244, 142)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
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
        Me.Num_00.Size = New System.Drawing.Size(158, 33)
        Me.Num_00.TabIndex = 16003
        Me.Num_00.TabStop = False
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.Text = "123.456,25"
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = False
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "123456,25"
        Me.Num_00.Value = 123456.25R
        Me.Num_00.VerCero = True
        '
        'Foco
        '
        Me.Foco.BackColor = System.Drawing.SystemColors.Control
        Me.Foco.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Foco.FormattingEnabled = True
        Me.Foco.Location = New System.Drawing.Point(356, 39)
        Me.Foco.Name = "Foco"
        Me.Foco.Size = New System.Drawing.Size(58, 17)
        Me.Foco.TabIndex = 3
        '
        'frmsuprimefacturas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(845, 238)
        Me.Controls.Add(Me.Foco)
        Me.Controls.Add(Me.SicoGroupBox1)
        Me.Controls.Add(Me.SicoPanel4)
        Me.Controls.Add(Me.Desde_03)
        Me.Controls.Add(Me.Desde_05)
        Me.Controls.Add(Me.Desde_04)
        Me.Controls.Add(Me.Desde_02)
        Me.Controls.Add(Me.Desde_00)
        Me.Controls.Add(Me.Desde_01)
        Me.Controls.Add(Me.oBotonera)
        Me.FocoActual = 0
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmsuprimefacturas"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Supresión de Facturas"
        Me.oBotonera.ResumeLayout(False)
        Me.SicoPanel4.ResumeLayout(False)
        Me.SicoGroupBox1.ResumeLayout(False)
        CType(Me.GridIVA, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Desde_01 As System.Windows.Forms.Label
    Friend WithEvents Desde_00 As System.Windows.Forms.Label
    Friend WithEvents Desde_02 As System.Windows.Forms.Label
    Friend WithEvents Desde_04 As System.Windows.Forms.Label
    Friend WithEvents Desde_05 As System.Windows.Forms.Label
    Friend WithEvents Desde_03 As System.Windows.Forms.Label
    Friend WithEvents SicoPanel4 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents pnSerie As System.Windows.Forms.Label
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents SicoGroupBox1 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents GridIVA As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Label70 As Label
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Foco As ListBox
End Class
