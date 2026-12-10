<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBusquedaSQL
    '*Inherits System.Windows.Forms.Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBusquedaSQL))
        Me.pnbotonera = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.frClaves = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.optClave_00 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Lista1 = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Texto_Busca = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Opt_01 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_00 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.ChkTipo = New System.Windows.Forms.CheckBox()
        Me.pnbotonera.SuspendLayout()
        Me.frClaves.SuspendLayout()
        CType(Me.Lista1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnbotonera
        '
        Me.pnbotonera.Ajustar_Fondo = False
        Me.pnbotonera.Ajustar_Texto_Imagen = False
        Me.pnbotonera.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnbotonera.AutoCentrado = False
        Me.pnbotonera.BCargando = False
        Me.pnbotonera.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnbotonera.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnbotonera.BevelWidth = 1
        Me.pnbotonera.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.pnbotonera.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.pnbotonera.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnbotonera.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnbotonera.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnbotonera.Controls.Add(Me.btnOpciones_01)
        Me.pnbotonera.Controls.Add(Me.btnOpciones_00)
        Me.pnbotonera.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnbotonera.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnbotonera.Font3D_Color = System.Drawing.Color.Empty
        Me.pnbotonera.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnbotonera.FontCaption_Color = System.Drawing.Color.White
        Me.pnbotonera.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnbotonera.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnbotonera.FormAnchoBarra = 20
        Me.pnbotonera.FormBotonCerrar = False
        Me.pnbotonera.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnbotonera.GradosGiro_Texto = 0!
        Me.pnbotonera.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnbotonera.Location = New System.Drawing.Point(10, 10)
        Me.pnbotonera.Multilinea = False
        Me.pnbotonera.Name = "pnbotonera"
        Me.pnbotonera.Padding = New System.Windows.Forms.Padding(1)
        Me.pnbotonera.Personalizado = Nothing
        Me.pnbotonera.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnbotonera.SimilForm = False
        Me.pnbotonera.Size = New System.Drawing.Size(193, 35)
        Me.pnbotonera.StreechImagen = False
        Me.pnbotonera.TabIndex = 0
        Me.pnbotonera.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnbotonera.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnbotonera.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.pnbotonera.Texto = ""
        Me.pnbotonera.Texto_SimilForm = ""
        Me.pnbotonera.Timer_Activo = False
        Me.pnbotonera.Timer_Tiempo = 500
        Me.pnbotonera.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'btnOpciones_01
        '
        Me.btnOpciones_01.Ajustar_Texto_Imagen = False
        Me.btnOpciones_01.AjustesLocalizacionTexto = New System.Drawing.Point(-15, 0)
        Me.btnOpciones_01.BCargando = False
        Me.btnOpciones_01.BevelWidth = 1
        Me.btnOpciones_01.BotonEscalarPicture = False
        Me.btnOpciones_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.btnOpciones_01.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.btnOpciones_01.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.btnOpciones_01.Dibujar_Efecto_Hover = True
        Me.btnOpciones_01.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_01.DibujarBorde = True
        Me.btnOpciones_01.Dock = System.Windows.Forms.DockStyle.Right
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
        Me.btnOpciones_01.HabilitaEnter = True
        Me.btnOpciones_01.HabilitaTab = True
        Me.btnOpciones_01.Icono = CType(resources.GetObject("btnOpciones_01.Icono"), System.Drawing.Icon)
        Me.btnOpciones_01.Image = CType(resources.GetObject("btnOpciones_01.Image"), System.Drawing.Image)
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(10, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(118, 1)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(74, 33)
        Me.btnOpciones_01.TabIndex = 103
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(7, 13, 71, 13)
        Me.btnOpciones_01.Text = "&Fin"
        Me.btnOpciones_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.btnOpciones_00.BCargando = False
        Me.btnOpciones_00.BevelWidth = 1
        Me.btnOpciones_00.BotonEscalarPicture = False
        Me.btnOpciones_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.btnOpciones_00.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.btnOpciones_00.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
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
        Me.btnOpciones_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnOpciones_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Dibujar_Efecto_Hover = True
        Me.btnOpciones_00.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_00.DibujarBorde = True
        Me.btnOpciones_00.Dock = System.Windows.Forms.DockStyle.Left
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
        Me.btnOpciones_00.HabilitaEnter = True
        Me.btnOpciones_00.HabilitaTab = True
        Me.btnOpciones_00.Icono = CType(resources.GetObject("btnOpciones_00.Icono"), System.Drawing.Icon)
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(1, 1)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(111, 33)
        Me.btnOpciones_00.TabIndex = 15104
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(7, 13, 71, 13)
        Me.btnOpciones_00.Text = "&Seleccionar"
        Me.btnOpciones_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'frClaves
        '
        Me.frClaves.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.frClaves.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.frClaves.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.frClaves.ColorBordeClaro = System.Drawing.Color.White
        Me.frClaves.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.frClaves.Controls.Add(Me.optClave_00)
        Me.frClaves.Font_Color = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.frClaves.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.frClaves.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.frClaves.Font3D_Color = System.Drawing.Color.White
        Me.frClaves.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.frClaves.Location = New System.Drawing.Point(483, 1)
        Me.frClaves.Name = "frClaves"
        Me.frClaves.Orden = Nothing
        Me.frClaves.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmSobreBorde
        Me.frClaves.Size = New System.Drawing.Size(570, 81)
        Me.frClaves.TabIndex = 1
        Me.frClaves.Tag1 = Nothing
        Me.frClaves.Texto = "Campo Búsqueda"
        '
        'optClave_00
        '
        Me.optClave_00.Activo = True
        Me.optClave_00.Ajustar_Option_Texto = False
        Me.optClave_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.optClave_00.Aplicar_Borde3D = False
        Me.optClave_00.AplicarBackColorDisable = False
        Me.optClave_00.AplicarDegradado = False
        Me.optClave_00.AplicarDegradadoFondo = False
        Me.optClave_00.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.optClave_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.optClave_00.CambioSentidoDegradado = 0
        Me.optClave_00.Checked = False
        Me.optClave_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.optClave_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.optClave_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.optClave_00.Control_Foco = Nothing
        Me.optClave_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.optClave_00.DownPicture = Nothing
        Me.optClave_00.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.optClave_00.EspecialTecla = 0
        Me.optClave_00.EspecialValor = Nothing
        Me.optClave_00.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.optClave_00.EtiquetaEscalarPicture = False
        Me.optClave_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optClave_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.optClave_00.Font3D_Color = System.Drawing.Color.White
        Me.optClave_00.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.optClave_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.optClave_00.HabilitaCursorAbajo = True
        Me.optClave_00.HabilitaCursorArriba = True
        Me.optClave_00.HabilitaEnter = True
        Me.optClave_00.HabilitaTab = False
        Me.optClave_00.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.optClave_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.optClave_00.Location = New System.Drawing.Point(12, 21)
        Me.optClave_00.MostrarHoverColor = True
        Me.optClave_00.Multilinea = False
        Me.optClave_00.Name = "optClave_00"
        Me.optClave_00.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.optClave_00.OptionAnchoCircle = 8
        Me.optClave_00.OptionAplicarBackColorDisable = False
        Me.optClave_00.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.optClave_00.OptionBorderColor = System.Drawing.Color.Black
        Me.optClave_00.OptionChekedColor = System.Drawing.Color.White
        Me.optClave_00.OptionColor = System.Drawing.Color.White
        Me.optClave_00.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.optClave_00.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.optClave_00.OptionFocusCircle = System.Drawing.Color.Red
        Me.optClave_00.OptionFocusColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.optClave_00.OptionHoverColor = System.Drawing.Color.White
        Me.optClave_00.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.optClave_00.Orden = Nothing
        Me.optClave_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.optClave_00.Size = New System.Drawing.Size(147, 24)
        Me.optClave_00.TabIndex = 3
        Me.optClave_00.Tag1 = Nothing
        Me.optClave_00.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.optClave_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.optClave_00.Texto = "Nombre"
        Me.optClave_00.UpPicture = Nothing
        '
        'Lista1
        '
        Me.Lista1.AutoResize = True
        Me.Lista1.AutoSearchDelay = 2.0R
        Me.Lista1.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Lista1.ColumnInfo = "10,1,0,0,0,100,Columns:"
        Me.Lista1.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Lista1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lista1.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Lista1.Location = New System.Drawing.Point(10, 127)
        Me.Lista1.Name = "Lista1"
        Me.Lista1.NodeClosedPicture = Nothing
        Me.Lista1.NodeOpenPicture = Nothing
        Me.Lista1.OutlineCol = -1
        Me.Lista1.Size = New System.Drawing.Size(1043, 424)
        Me.Lista1.StyleInfo = resources.GetString("Lista1.StyleInfo")
        Me.Lista1.TabIndex = 1
        Me.Lista1.TreeColor = System.Drawing.Color.DarkGray
        '
        'Texto_Busca
        '
        Me.Texto_Busca.A_Mayusculas = False
        Me.Texto_Busca.A_Minusculas = False
        Me.Texto_Busca.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Texto_Busca.AdmitirBlancos = False
        Me.Texto_Busca.AdmitirLetras = False
        Me.Texto_Busca.AdmitirNumeros = False
        Me.Texto_Busca.Ajusta_Alto_Boton = True
        Me.Texto_Busca.Ajustar_Texto_Imagen = False
        Me.Texto_Busca.AjustarAnchoCajaSinBoton = True
        Me.Texto_Busca.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Texto_Busca.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Texto_Busca.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlArriba
        Me.Texto_Busca.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Texto_Busca.BackColorTexto = System.Drawing.Color.White
        Me.Texto_Busca.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Texto_Busca.BevelWidth_Boton = 1
        Me.Texto_Busca.BotonBusqueda = False
        Me.Texto_Busca.BotonEscalarPicture = False
        Me.Texto_Busca.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Texto_Busca.BotonHeight = 18
        Me.Texto_Busca.BotonPicture = Nothing
        Me.Texto_Busca.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Texto_Busca.BotonSeparacion = 2
        Me.Texto_Busca.BotonSiempreVisible = False
        Me.Texto_Busca.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Texto_Busca.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Texto_Busca.CambioSentidoDegradado = 0
        Me.Texto_Busca.CaracterRellenar = ""
        Me.Texto_Busca.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Texto_Busca.CaretaAlto = 13
        Me.Texto_Busca.CaretaAncho = 1
        Me.Texto_Busca.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Texto_Busca.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Texto_Busca.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Texto_Busca.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Texto_Busca.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Texto_Busca.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Texto_Busca.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Texto_Busca.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Texto_Busca.Color_Solido = System.Drawing.SystemColors.Control
        Me.Texto_Busca.Control_Foco_Boton = Nothing
        Me.Texto_Busca.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Texto_Busca.Control_Foco_Texto = Nothing
        Me.Texto_Busca.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Texto_Busca.Cursor = System.Windows.Forms.Cursors.Default
        Me.Texto_Busca.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Texto_Busca.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Texto_Busca.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Texto_Busca.Dibujar_Efecto_Hover_Boton = True
        Me.Texto_Busca.Dibujar_Efecto_Presionado_Boton = True
        Me.Texto_Busca.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Texto_Busca.EfectoHoverDefecto = True
        Me.Texto_Busca.EfectoPresionadoDefecto = True
        Me.Texto_Busca.EOLTab = False
        Me.Texto_Busca.EspecialTecla = 27
        Me.Texto_Busca.EspecialValor = "F"
        Me.Texto_Busca.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Texto_Busca.FocusSelect = True
        Me.Texto_Busca.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Texto_Busca.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Texto_Busca.Font3D_Color = System.Drawing.Color.White
        Me.Texto_Busca.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Texto_Busca.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Texto_Busca.HabilitaCursorAbajo = False
        Me.Texto_Busca.HabilitaCursorArriba = False
        Me.Texto_Busca.HabilitaEnter = False
        Me.Texto_Busca.HabilitaTab = False
        Me.Texto_Busca.HeightAutoajuste = False
        Me.Texto_Busca.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Texto_Busca.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Texto_Busca.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Texto_Busca.InactiveBorderColor = System.Drawing.Color.Gainsboro
        Me.Texto_Busca.Insert = False
        Me.Texto_Busca.Location = New System.Drawing.Point(114, 103)
        Me.Texto_Busca.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Texto_Busca.MaxLength = 255
        Me.Texto_Busca.MaxLengthAutoAjuste = False
        Me.Texto_Busca.MuestraFoco_Boton = True
        Me.Texto_Busca.Multilinea_Boton = False
        Me.Texto_Busca.Name = "Texto_Busca"
        Me.Texto_Busca.Obligatorio = False
        Me.Texto_Busca.Parent = Nothing
        Me.Texto_Busca.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Texto_Busca.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Texto_Busca.ReadOnly = False
        Me.Texto_Busca.RellenarConCaracteres = False
        Me.Texto_Busca.RellenarPorDelante = False
        Me.Texto_Busca.SelectionLenght_Texto = 0
        Me.Texto_Busca.SelectionStart_Texto = 0
        Me.Texto_Busca.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Texto_Busca.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Texto_Busca.SinFiltro = True
        Me.Texto_Busca.Size = New System.Drawing.Size(939, 21)
        Me.Texto_Busca.TabIndex = 15
        Me.Texto_Busca.TablaCaracteres = ""
        Me.Texto_Busca.Tag1 = Nothing
        Me.Texto_Busca.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Texto_Busca.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Texto_Busca.Texto_Boton = "..."
        Me.Texto_Busca.Texto_Enabled = True
        Me.Texto_Busca.TextoToolTip = ""
        Me.Texto_Busca.TextoToolTipBoton = ""
        Me.Texto_Busca.UsarToolTip = False
        Me.Texto_Busca.UsarToolTipBoton = False
        Me.Texto_Busca.UtilizarTablaCaracteres = False
        Me.Texto_Busca.VacioValorPorDefecto = Nothing
        '
        'Label7
        '
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(10, 103)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(102, 21)
        Me.Label7.TabIndex = 15203
        Me.Label7.Text = "Texto Búsqueda"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Opt_01.AutoSize = True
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
        Me.Opt_01.Location = New System.Drawing.Point(218, 51)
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
        Me.Opt_01.OptionFocusCircle = System.Drawing.Color.Red
        Me.Opt_01.OptionFocusColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_01.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_01.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_01.Orden = Nothing
        Me.Opt_01.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_01.Size = New System.Drawing.Size(248, 28)
        Me.Opt_01.TabIndex = 15205
        Me.Opt_01.Tag1 = Nothing
        Me.Opt_01.Tamano_Radio = New System.Drawing.Size(14, 14)
        Me.Opt_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_01.Texto = "Buscar por cualquier parte del campo"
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
        Me.Opt_00.AutoSize = True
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
        Me.Opt_00.Location = New System.Drawing.Point(8, 51)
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
        Me.Opt_00.OptionFocusCircle = System.Drawing.Color.Red
        Me.Opt_00.OptionFocusColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_00.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_00.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_00.Orden = Nothing
        Me.Opt_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_00.Size = New System.Drawing.Size(223, 28)
        Me.Opt_00.TabIndex = 15204
        Me.Opt_00.Tag1 = Nothing
        Me.Opt_00.Tamano_Radio = New System.Drawing.Size(14, 14)
        Me.Opt_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_00.Texto = "Buscar por el inicio del campo"
        Me.Opt_00.UpPicture = Nothing
        '
        'ChkTipo
        '
        Me.ChkTipo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkTipo.Location = New System.Drawing.Point(484, 84)
        Me.ChkTipo.Name = "ChkTipo"
        Me.ChkTipo.Size = New System.Drawing.Size(267, 18)
        Me.ChkTipo.TabIndex = 15207
        Me.ChkTipo.Text = "Solo Productos Terminados y Comerciales"
        Me.ChkTipo.UseVisualStyleBackColor = True
        Me.ChkTipo.Visible = False
        '
        'frmBusquedaSQL
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1065, 557)
        Me.Controls.Add(Me.ChkTipo)
        Me.Controls.Add(Me.Opt_01)
        Me.Controls.Add(Me.Opt_00)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Texto_Busca)
        Me.Controls.Add(Me.Lista1)
        Me.Controls.Add(Me.frClaves)
        Me.Controls.Add(Me.pnbotonera)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBusquedaSQL"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Búsqueda"
        Me.pnbotonera.ResumeLayout(False)
        Me.frClaves.ResumeLayout(False)
        CType(Me.Lista1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnbotonera As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents frClaves As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents optClave_00 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Lista1 As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Texto_Busca As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Opt_01 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_00 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents ChkTipo As CheckBox
End Class
