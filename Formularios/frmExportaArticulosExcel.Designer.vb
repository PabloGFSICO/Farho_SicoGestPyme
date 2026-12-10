<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmExportaArticulosExcel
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmExportaArticulosExcel))
        Me.PanelImpre = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.NomImpre = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.btnParar = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnBotonera = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.SicoPanel1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Tree = New System.Windows.Forms.TreeView()
        Me.SicoPanel2 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.PnCab1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.PnCab2 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.List2 = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.SicoPanel3 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Combo1 = New SicontrolesWindowsNET.Combos.SicoComboBox()
        Me.SicoPanel5 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Limite_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.SicoPanel7 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Limite_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.SicoPanel6 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.FDSave = New System.Windows.Forms.SaveFileDialog()
        Me.PanelImpre.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.pnBotonera.SuspendLayout()
        Me.SicoPanel1.SuspendLayout()
        Me.SicoPanel2.SuspendLayout()
        CType(Me.List2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SicoPanel3.SuspendLayout()
        Me.SicoPanel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelImpre
        '
        Me.PanelImpre.Ajustar_Fondo = False
        Me.PanelImpre.Ajustar_Texto_Imagen = False
        Me.PanelImpre.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.PanelImpre.AutoCentrado = False
        Me.PanelImpre.BCargando = False
        Me.PanelImpre.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.PanelImpre.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PanelImpre.BevelWidth = 1
        Me.PanelImpre.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.PanelImpre.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.PanelImpre.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.PanelImpre.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.PanelImpre.Color_Solido = System.Drawing.SystemColors.Control
        Me.PanelImpre.Controls.Add(Me.GroupBox1)
        Me.PanelImpre.Controls.Add(Me.btnParar)
        Me.PanelImpre.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.PanelImpre.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.PanelImpre.Font3D_Color = System.Drawing.Color.Empty
        Me.PanelImpre.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelImpre.FontCaption_Color = System.Drawing.Color.White
        Me.PanelImpre.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelImpre.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.PanelImpre.FormAnchoBarra = 22
        Me.PanelImpre.FormBotonCerrar = False
        Me.PanelImpre.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.PanelImpre.GradosGiro_Texto = 0.0!
        Me.PanelImpre.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.PanelImpre.Location = New System.Drawing.Point(59, 711)
        Me.PanelImpre.Multilinea = False
        Me.PanelImpre.Name = "PanelImpre"
        Me.PanelImpre.Personalizado = Nothing
        Me.PanelImpre.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelImpre.SimilForm = True
        Me.PanelImpre.Size = New System.Drawing.Size(405, 211)
        Me.PanelImpre.StreechImagen = False
        Me.PanelImpre.TabIndex = 8
        Me.PanelImpre.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.PanelImpre.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.PanelImpre.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.PanelImpre.Texto = ""
        Me.PanelImpre.Texto_SimilForm = "Proceso de Impresion"
        Me.PanelImpre.Timer_Activo = False
        Me.PanelImpre.Timer_Tiempo = 500
        Me.PanelImpre.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.NomImpre)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(22, 39)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(362, 78)
        Me.GroupBox1.TabIndex = 102
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Impresora Seleccionada"
        '
        'NomImpre
        '
        Me.NomImpre.Ajustar_Fondo = False
        Me.NomImpre.Ajustar_Texto_Imagen = False
        Me.NomImpre.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.NomImpre.AutoCentrado = False
        Me.NomImpre.BCargando = False
        Me.NomImpre.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.NomImpre.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.NomImpre.BevelWidth = 0
        Me.NomImpre.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.NomImpre.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.NomImpre.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.NomImpre.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.NomImpre.Color_Solido = System.Drawing.SystemColors.Control
        Me.NomImpre.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.NomImpre.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NomImpre.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.NomImpre.Font3D_Color = System.Drawing.Color.Empty
        Me.NomImpre.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NomImpre.FontCaption_Color = System.Drawing.Color.White
        Me.NomImpre.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NomImpre.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.NomImpre.FormAnchoBarra = 20
        Me.NomImpre.FormBotonCerrar = False
        Me.NomImpre.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.NomImpre.GradosGiro_Texto = 0.0!
        Me.NomImpre.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.NomImpre.Location = New System.Drawing.Point(6, 21)
        Me.NomImpre.Multilinea = False
        Me.NomImpre.Name = "NomImpre"
        Me.NomImpre.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.NomImpre.Personalizado = Nothing
        Me.NomImpre.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.NomImpre.SimilForm = False
        Me.NomImpre.Size = New System.Drawing.Size(351, 41)
        Me.NomImpre.StreechImagen = False
        Me.NomImpre.TabIndex = 102
        Me.NomImpre.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.NomImpre.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.NomImpre.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.NomImpre.Texto = ""
        Me.NomImpre.Texto_SimilForm = ""
        Me.NomImpre.Timer_Activo = False
        Me.NomImpre.Timer_Tiempo = 500
        Me.NomImpre.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'btnParar
        '
        Me.btnParar.Ajustar_Texto_Imagen = False
        Me.btnParar.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnParar.BCargando = False
        Me.btnParar.BevelWidth = 1
        Me.btnParar.BotonEscalarPicture = False
        Me.btnParar.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnParar.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnParar.CambioSentidoDegradado = 0
        Me.btnParar.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnParar.Check_Checked = False
        Me.btnParar.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnParar.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnParar.Check_Usar = False
        Me.btnParar.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnParar.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnParar.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnParar.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnParar.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnParar.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnParar.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnParar.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnParar.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnParar.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnParar.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnParar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnParar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnParar.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnParar.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnParar.ColorFuente = System.Drawing.Color.Black
        Me.btnParar.Control_Foco = Nothing
        Me.btnParar.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnParar.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnParar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnParar.Dibujar_Efecto_Hover = True
        Me.btnParar.Dibujar_Efecto_Presionado = True
        Me.btnParar.DibujarBorde = False
        Me.btnParar.EfectoHoverDefecto = True
        Me.btnParar.EfectoPresionadoDefecto = True
        Me.btnParar.EspecialTecla = 0
        Me.btnParar.EspecialValor = Nothing
        Me.btnParar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnParar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnParar.Font3D_Color = System.Drawing.Color.White
        Me.btnParar.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnParar.HabilitaCursorAbajo = True
        Me.btnParar.HabilitaCursorArriba = True
        Me.btnParar.HabilitaEnter = True
        Me.btnParar.HabilitaTab = True
        Me.btnParar.Icono = CType(resources.GetObject("btnParar.Icono"), System.Drawing.Icon)
        Me.btnParar.Image = CType(resources.GetObject("btnParar.Image"), System.Drawing.Image)
        Me.btnParar.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnParar.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.btnParar.Location = New System.Drawing.Point(79, 134)
        Me.btnParar.MuestraFoco = True
        Me.btnParar.Multilinea = False
        Me.btnParar.Name = "btnParar"
        Me.btnParar.Orden = Nothing
        Me.btnParar.OutlookBar_AlineacionDerecha = False
        Me.btnParar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnParar.Size = New System.Drawing.Size(259, 71)
        Me.btnParar.TabIndex = 100
        Me.btnParar.Tag1 = Nothing
        Me.btnParar.TamCajaEnter = New System.Drawing.SizeF(134.3377!, 16.33886!)
        Me.btnParar.TamCajaEnterRc = New System.Drawing.Rectangle(60, 26, 139, 16)
        Me.btnParar.Text = "&Cancelar Impresión"
        Me.btnParar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnParar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnParar.Texto2 = ""
        Me.btnParar.TextoArribaAbajo = False
        Me.btnParar.UseVisualStyleBackColor = False
        '
        'pnBotonera
        '
        Me.pnBotonera.Ajustar_Fondo = False
        Me.pnBotonera.Ajustar_Texto_Imagen = False
        Me.pnBotonera.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnBotonera.AutoCentrado = False
        Me.pnBotonera.BCargando = False
        Me.pnBotonera.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnBotonera.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnBotonera.BevelWidth = 0
        Me.pnBotonera.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.pnBotonera.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.pnBotonera.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnBotonera.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnBotonera.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnBotonera.Controls.Add(Me.btnOpciones_00)
        Me.pnBotonera.Controls.Add(Me.btnOpciones_01)
        Me.pnBotonera.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnBotonera.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnBotonera.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnBotonera.Font3D_Color = System.Drawing.Color.Empty
        Me.pnBotonera.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnBotonera.FontCaption_Color = System.Drawing.Color.White
        Me.pnBotonera.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnBotonera.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnBotonera.FormAnchoBarra = 20
        Me.pnBotonera.FormBotonCerrar = False
        Me.pnBotonera.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnBotonera.GradosGiro_Texto = 0.0!
        Me.pnBotonera.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnBotonera.Location = New System.Drawing.Point(0, 0)
        Me.pnBotonera.Multilinea = False
        Me.pnBotonera.Name = "pnBotonera"
        Me.pnBotonera.Padding = New System.Windows.Forms.Padding(1)
        Me.pnBotonera.Personalizado = Nothing
        Me.pnBotonera.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnBotonera.SimilForm = False
        Me.pnBotonera.Size = New System.Drawing.Size(568, 35)
        Me.pnBotonera.StreechImagen = False
        Me.pnBotonera.TabIndex = 101
        Me.pnBotonera.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnBotonera.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnBotonera.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.pnBotonera.Texto = ""
        Me.pnBotonera.Texto_SimilForm = ""
        Me.pnBotonera.Timer_Activo = False
        Me.pnBotonera.Timer_Tiempo = 500
        Me.pnBotonera.XPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnOpciones_00.BCargando = False
        Me.btnOpciones_00.BevelWidth = 1
        Me.btnOpciones_00.BotonEscalarPicture = False
        Me.btnOpciones_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnOpciones_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_00.CambioSentidoDegradado = 0
        Me.btnOpciones_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.Check_Checked = False
        Me.btnOpciones_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_00.Check_Usar = False
        Me.btnOpciones_00.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnOpciones_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Dibujar_Efecto_Hover = True
        Me.btnOpciones_00.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_00.DibujarBorde = False
        Me.btnOpciones_00.EfectoHoverDefecto = True
        Me.btnOpciones_00.EfectoPresionadoDefecto = True
        Me.btnOpciones_00.EspecialTecla = 0
        Me.btnOpciones_00.EspecialValor = Nothing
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
        Me.btnOpciones_00.Location = New System.Drawing.Point(2, 2)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(131, 31)
        Me.btnOpciones_00.TabIndex = 109
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(7, 13, 71, 13)
        Me.btnOpciones_00.Text = "Marcar Todos"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_01
        '
        Me.btnOpciones_01.Ajustar_Texto_Imagen = False
        Me.btnOpciones_01.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnOpciones_01.BCargando = False
        Me.btnOpciones_01.BevelWidth = 1
        Me.btnOpciones_01.BotonEscalarPicture = False
        Me.btnOpciones_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnOpciones_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_01.CambioSentidoDegradado = 0
        Me.btnOpciones_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.Check_Checked = False
        Me.btnOpciones_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_01.Check_Usar = False
        Me.btnOpciones_01.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnOpciones_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_01.Dibujar_Efecto_Hover = True
        Me.btnOpciones_01.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_01.DibujarBorde = False
        Me.btnOpciones_01.EfectoHoverDefecto = True
        Me.btnOpciones_01.EfectoPresionadoDefecto = True
        Me.btnOpciones_01.EspecialTecla = 0
        Me.btnOpciones_01.EspecialValor = Nothing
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
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(133, 2)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(131, 31)
        Me.btnOpciones_01.TabIndex = 107
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(7, 13, 71, 13)
        Me.btnOpciones_01.Text = "Desmarcar Todos"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'SicoPanel1
        '
        Me.SicoPanel1.Ajustar_Fondo = False
        Me.SicoPanel1.Ajustar_Texto_Imagen = False
        Me.SicoPanel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel1.AutoCentrado = False
        Me.SicoPanel1.BCargando = False
        Me.SicoPanel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel1.BevelWidth = 0
        Me.SicoPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SicoPanel1.Color_Form_Ini = System.Drawing.Color.Blue
        Me.SicoPanel1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel1.Controls.Add(Me.Tree)
        Me.SicoPanel1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel1.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel1.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel1.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel1.FormAnchoBarra = 20
        Me.SicoPanel1.FormBotonCerrar = False
        Me.SicoPanel1.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel1.GradosGiro_Texto = 0.0!
        Me.SicoPanel1.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.Location = New System.Drawing.Point(2, 39)
        Me.SicoPanel1.Multilinea = False
        Me.SicoPanel1.Name = "SicoPanel1"
        Me.SicoPanel1.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel1.Personalizado = Nothing
        Me.SicoPanel1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.SicoPanel1.SimilForm = True
        Me.SicoPanel1.Size = New System.Drawing.Size(278, 336)
        Me.SicoPanel1.StreechImagen = False
        Me.SicoPanel1.TabIndex = 102
        Me.SicoPanel1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel1.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel1.Texto = ""
        Me.SicoPanel1.Texto_SimilForm = "Selección de Campos"
        Me.SicoPanel1.Timer_Activo = False
        Me.SicoPanel1.Timer_Tiempo = 500
        Me.SicoPanel1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Tree
        '
        Me.Tree.CheckBoxes = True
        Me.Tree.Location = New System.Drawing.Point(3, 22)
        Me.Tree.Name = "Tree"
        Me.Tree.Size = New System.Drawing.Size(270, 306)
        Me.Tree.TabIndex = 104
        '
        'SicoPanel2
        '
        Me.SicoPanel2.Ajustar_Fondo = False
        Me.SicoPanel2.Ajustar_Texto_Imagen = False
        Me.SicoPanel2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel2.AutoCentrado = False
        Me.SicoPanel2.BCargando = False
        Me.SicoPanel2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel2.BevelWidth = 0
        Me.SicoPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel2.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SicoPanel2.Color_Form_Ini = System.Drawing.Color.Green
        Me.SicoPanel2.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel2.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel2.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel2.Controls.Add(Me.PnCab1)
        Me.SicoPanel2.Controls.Add(Me.PnCab2)
        Me.SicoPanel2.Controls.Add(Me.List2)
        Me.SicoPanel2.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel2.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel2.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel2.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel2.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel2.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel2.FormAnchoBarra = 20
        Me.SicoPanel2.FormBotonCerrar = False
        Me.SicoPanel2.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel2.GradosGiro_Texto = 0.0!
        Me.SicoPanel2.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel2.Location = New System.Drawing.Point(286, 39)
        Me.SicoPanel2.Multilinea = False
        Me.SicoPanel2.Name = "SicoPanel2"
        Me.SicoPanel2.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel2.Personalizado = Nothing
        Me.SicoPanel2.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.SicoPanel2.SimilForm = True
        Me.SicoPanel2.Size = New System.Drawing.Size(278, 336)
        Me.SicoPanel2.StreechImagen = False
        Me.SicoPanel2.TabIndex = 103
        Me.SicoPanel2.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel2.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel2.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel2.Texto = ""
        Me.SicoPanel2.Texto_SimilForm = "Campos Seleccionados"
        Me.SicoPanel2.Timer_Activo = False
        Me.SicoPanel2.Timer_Tiempo = 500
        Me.SicoPanel2.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'PnCab1
        '
        Me.PnCab1.Ajustar_Fondo = False
        Me.PnCab1.Ajustar_Texto_Imagen = False
        Me.PnCab1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.PnCab1.AutoCentrado = False
        Me.PnCab1.BackColor = System.Drawing.Color.Teal
        Me.PnCab1.BCargando = False
        Me.PnCab1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PnCab1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PnCab1.BevelWidth = 0
        Me.PnCab1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PnCab1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.PnCab1.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.PnCab1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.PnCab1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.PnCab1.Color_Solido = System.Drawing.Color.Teal
        Me.PnCab1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.PnCab1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PnCab1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.PnCab1.Font3D_Color = System.Drawing.Color.Empty
        Me.PnCab1.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PnCab1.FontCaption_Color = System.Drawing.Color.White
        Me.PnCab1.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PnCab1.ForeColor = System.Drawing.Color.White
        Me.PnCab1.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.PnCab1.FormAnchoBarra = 20
        Me.PnCab1.FormBotonCerrar = False
        Me.PnCab1.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.PnCab1.GradosGiro_Texto = 0.0!
        Me.PnCab1.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.PnCab1.Location = New System.Drawing.Point(3, 23)
        Me.PnCab1.Multilinea = False
        Me.PnCab1.Name = "PnCab1"
        Me.PnCab1.Padding = New System.Windows.Forms.Padding(1)
        Me.PnCab1.Personalizado = Nothing
        Me.PnCab1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PnCab1.SimilForm = False
        Me.PnCab1.Size = New System.Drawing.Size(209, 23)
        Me.PnCab1.StreechImagen = False
        Me.PnCab1.TabIndex = 103
        Me.PnCab1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.PnCab1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.PnCab1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.PnCab1.Texto = "Campo"
        Me.PnCab1.Texto_SimilForm = ""
        Me.PnCab1.Timer_Activo = False
        Me.PnCab1.Timer_Tiempo = 500
        Me.PnCab1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'PnCab2
        '
        Me.PnCab2.Ajustar_Fondo = False
        Me.PnCab2.Ajustar_Texto_Imagen = False
        Me.PnCab2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.PnCab2.AutoCentrado = False
        Me.PnCab2.BackColor = System.Drawing.Color.Teal
        Me.PnCab2.BCargando = False
        Me.PnCab2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PnCab2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.PnCab2.BevelWidth = 0
        Me.PnCab2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PnCab2.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.PnCab2.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.PnCab2.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.PnCab2.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.PnCab2.Color_Solido = System.Drawing.Color.Teal
        Me.PnCab2.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.PnCab2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PnCab2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.PnCab2.Font3D_Color = System.Drawing.Color.Empty
        Me.PnCab2.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PnCab2.FontCaption_Color = System.Drawing.Color.White
        Me.PnCab2.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PnCab2.ForeColor = System.Drawing.Color.White
        Me.PnCab2.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.PnCab2.FormAnchoBarra = 20
        Me.PnCab2.FormBotonCerrar = False
        Me.PnCab2.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.PnCab2.GradosGiro_Texto = 0.0!
        Me.PnCab2.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.PnCab2.Location = New System.Drawing.Point(216, 23)
        Me.PnCab2.Multilinea = False
        Me.PnCab2.Name = "PnCab2"
        Me.PnCab2.Padding = New System.Windows.Forms.Padding(1)
        Me.PnCab2.Personalizado = Nothing
        Me.PnCab2.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PnCab2.SimilForm = False
        Me.PnCab2.Size = New System.Drawing.Size(46, 23)
        Me.PnCab2.StreechImagen = False
        Me.PnCab2.TabIndex = 104
        Me.PnCab2.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.PnCab2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.PnCab2.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.PnCab2.Texto = "Tamaño"
        Me.PnCab2.Texto_SimilForm = ""
        Me.PnCab2.Timer_Activo = False
        Me.PnCab2.Timer_Tiempo = 500
        Me.PnCab2.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'List2
        '
        Me.List2.AutoResize = True
        Me.List2.AutoSearchDelay = 2.0R
        Me.List2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.List2.BackColorAlternate = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.List2.BackColorFixed = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.List2.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.List2.Cols = 4
        Me.List2.ColumnInfo = "4,0,0,0,0,95,Columns:"
        Me.List2.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
        Me.List2.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.List2.FixedCols = 0
        Me.List2.FixedRows = 0
        Me.List2.GridColor = System.Drawing.Color.Black
        Me.List2.GridColorFixed = System.Drawing.Color.Black
        Me.List2.GridLines = C1.Win.C1FlexGrid.Classic.GridStyleSettings.flexGridFlatVert
        Me.List2.GridLinesFixed = C1.Win.C1FlexGrid.Classic.GridStyleSettings.flexGridNone
        Me.List2.Location = New System.Drawing.Point(3, 46)
        Me.List2.Name = "List2"
        Me.List2.NodeClosedPicture = Nothing
        Me.List2.NodeOpenPicture = Nothing
        Me.List2.OutlineCol = -1
        Me.List2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.List2.Size = New System.Drawing.Size(259, 282)
        Me.List2.StyleInfo = resources.GetString("List2.StyleInfo")
        Me.List2.TabIndex = 102
        Me.List2.TreeColor = System.Drawing.Color.DarkGray
        '
        'SicoPanel3
        '
        Me.SicoPanel3.Ajustar_Fondo = False
        Me.SicoPanel3.Ajustar_Texto_Imagen = False
        Me.SicoPanel3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel3.AutoCentrado = False
        Me.SicoPanel3.BCargando = False
        Me.SicoPanel3.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel3.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel3.BevelWidth = 0
        Me.SicoPanel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel3.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SicoPanel3.Color_Form_Ini = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoPanel3.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel3.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel3.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel3.Controls.Add(Me.Combo1)
        Me.SicoPanel3.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel3.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel3.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel3.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel3.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel3.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel3.FormAnchoBarra = 20
        Me.SicoPanel3.FormBotonCerrar = False
        Me.SicoPanel3.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel3.GradosGiro_Texto = 0.0!
        Me.SicoPanel3.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel3.Location = New System.Drawing.Point(2, 378)
        Me.SicoPanel3.Multilinea = False
        Me.SicoPanel3.Name = "SicoPanel3"
        Me.SicoPanel3.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel3.Personalizado = Nothing
        Me.SicoPanel3.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.SicoPanel3.SimilForm = True
        Me.SicoPanel3.Size = New System.Drawing.Size(562, 94)
        Me.SicoPanel3.StreechImagen = False
        Me.SicoPanel3.TabIndex = 104
        Me.SicoPanel3.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel3.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel3.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel3.Texto = ""
        Me.SicoPanel3.Texto_SimilForm = "Campo orden"
        Me.SicoPanel3.Timer_Activo = False
        Me.SicoPanel3.Timer_Tiempo = 500
        Me.SicoPanel3.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Combo1
        '
        Me.Combo1.Control_Foco = Nothing
        Me.Combo1.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Combo1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo1.EspecialTecla = 0
        Me.Combo1.EspecialValor = Nothing
        Me.Combo1.EstiloBorde = System.Windows.Forms.FlatStyle.Flat
        Me.Combo1.FocusSelect = True
        Me.Combo1.FormattingEnabled = True
        Me.Combo1.HabilitaCursorAbajo = True
        Me.Combo1.HabilitaCursorArriba = True
        Me.Combo1.HabilitaEnter = True
        Me.Combo1.HabilitaTab = True
        Me.Combo1.Location = New System.Drawing.Point(3, 26)
        Me.Combo1.Name = "Combo1"
        Me.Combo1.Orden = Nothing
        Me.Combo1.PermitirEscribir = False
        Me.Combo1.Size = New System.Drawing.Size(550, 21)
        Me.Combo1.TabIndex = 112
        Me.Combo1.Tag1 = Nothing
        Me.Combo1.Texto = ""
        '
        'SicoPanel5
        '
        Me.SicoPanel5.Ajustar_Fondo = False
        Me.SicoPanel5.Ajustar_Texto_Imagen = False
        Me.SicoPanel5.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel5.AutoCentrado = False
        Me.SicoPanel5.BCargando = False
        Me.SicoPanel5.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel5.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel5.BevelWidth = 0
        Me.SicoPanel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel5.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SicoPanel5.Color_Form_Ini = System.Drawing.Color.Teal
        Me.SicoPanel5.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel5.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel5.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel5.Controls.Add(Me.Limite_01)
        Me.SicoPanel5.Controls.Add(Me.SicoPanel7)
        Me.SicoPanel5.Controls.Add(Me.Limite_00)
        Me.SicoPanel5.Controls.Add(Me.SicoPanel6)
        Me.SicoPanel5.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel5.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel5.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel5.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel5.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel5.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel5.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel5.FormAnchoBarra = 20
        Me.SicoPanel5.FormBotonCerrar = False
        Me.SicoPanel5.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel5.GradosGiro_Texto = 0.0!
        Me.SicoPanel5.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel5.Location = New System.Drawing.Point(2, 478)
        Me.SicoPanel5.Multilinea = False
        Me.SicoPanel5.Name = "SicoPanel5"
        Me.SicoPanel5.Padding = New System.Windows.Forms.Padding(1, 20, 1, 1)
        Me.SicoPanel5.Personalizado = Nothing
        Me.SicoPanel5.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.SicoPanel5.SimilForm = True
        Me.SicoPanel5.Size = New System.Drawing.Size(502, 94)
        Me.SicoPanel5.StreechImagen = False
        Me.SicoPanel5.TabIndex = 106
        Me.SicoPanel5.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel5.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel5.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel5.Texto = ""
        Me.SicoPanel5.Texto_SimilForm = "Limites"
        Me.SicoPanel5.Timer_Activo = False
        Me.SicoPanel5.Timer_Tiempo = 500
        Me.SicoPanel5.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Limite_01
        '
        Me.Limite_01.A_Mayusculas = False
        Me.Limite_01.A_Minusculas = False
        Me.Limite_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Limite_01.AdmitirBlancos = False
        Me.Limite_01.AdmitirLetras = False
        Me.Limite_01.AdmitirNumeros = False
        Me.Limite_01.Ajusta_Alto_Boton = True
        Me.Limite_01.Ajustar_Texto_Imagen = False
        Me.Limite_01.AjustarAnchoCajaSinBoton = True
        Me.Limite_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Limite_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Limite_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlArriba
        Me.Limite_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Limite_01.BackColorTexto = System.Drawing.Color.White
        Me.Limite_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Limite_01.BevelWidth_Boton = 2
        Me.Limite_01.BotonBusqueda = False
        Me.Limite_01.BotonEscalarPicture = False
        Me.Limite_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Limite_01.BotonHeight = 18
        Me.Limite_01.BotonPicture = Nothing
        Me.Limite_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Limite_01.BotonSeparacion = 2
        Me.Limite_01.BotonSiempreVisible = False
        Me.Limite_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Limite_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Limite_01.CambioSentidoDegradado = 0
        Me.Limite_01.CaracterRellenar = ""
        Me.Limite_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Limite_01.CaretaAlto = 13
        Me.Limite_01.CaretaAncho = 5
        Me.Limite_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Limite_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Limite_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Limite_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Limite_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Limite_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Limite_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Limite_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Limite_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Limite_01.Control_Foco_Boton = Nothing
        Me.Limite_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Limite_01.Control_Foco_Texto = Nothing
        Me.Limite_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Limite_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Limite_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Limite_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Limite_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Limite_01.Dibujar_Efecto_Hover_Boton = True
        Me.Limite_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Limite_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Limite_01.EfectoHoverDefecto = True
        Me.Limite_01.EfectoPresionadoDefecto = True
        Me.Limite_01.EOLTab = False
        Me.Limite_01.EspecialTecla = 13
        Me.Limite_01.EspecialValor = "G"
        Me.Limite_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Limite_01.FocusSelect = True
        Me.Limite_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Limite_01.Font3D_Color = System.Drawing.Color.White
        Me.Limite_01.ForeColorTexto = System.Drawing.Color.Black
        Me.Limite_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Limite_01.HabilitaCursorAbajo = False
        Me.Limite_01.HabilitaCursorArriba = True
        Me.Limite_01.HabilitaEnter = False
        Me.Limite_01.HabilitaTab = False
        Me.Limite_01.HeightAutoajuste = False
        Me.Limite_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Limite_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Limite_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Limite_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Limite_01.Insert = False
        Me.Limite_01.Location = New System.Drawing.Point(122, 58)
        Me.Limite_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Limite_01.MaxLength = 250
        Me.Limite_01.MaxLengthAutoAjuste = False
        Me.Limite_01.MuestraFoco_Boton = True
        Me.Limite_01.Multilinea_Boton = False
        Me.Limite_01.Name = "Limite_01"
        Me.Limite_01.Obligatorio = False
        Me.Limite_01.Parent = Nothing
        Me.Limite_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Limite_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Limite_01.ReadOnly = False
        Me.Limite_01.RellenarConCaracteres = False
        Me.Limite_01.RellenarPorDelante = False
        Me.Limite_01.SelectionLenght_Texto = 0
        Me.Limite_01.SelectionStart_Texto = 0
        Me.Limite_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Limite_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Limite_01.SinFiltro = True
        Me.Limite_01.Size = New System.Drawing.Size(371, 21)
        Me.Limite_01.TabIndex = 32
        Me.Limite_01.TablaCaracteres = ""
        Me.Limite_01.Tag1 = Nothing
        Me.Limite_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Limite_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Limite_01.Texto_Boton = "..."
        Me.Limite_01.Texto_Enabled = True
        Me.Limite_01.TextoToolTip = ""
        Me.Limite_01.TextoToolTipBoton = ""
        Me.Limite_01.UsarToolTip = False
        Me.Limite_01.UsarToolTipBoton = False
        Me.Limite_01.UtilizarTablaCaracteres = False
        Me.Limite_01.VacioValorPorDefecto = Nothing
        '
        'SicoPanel7
        '
        Me.SicoPanel7.Ajustar_Fondo = False
        Me.SicoPanel7.Ajustar_Texto_Imagen = False
        Me.SicoPanel7.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel7.AutoCentrado = False
        Me.SicoPanel7.BCargando = False
        Me.SicoPanel7.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel7.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel7.BevelWidth = 1
        Me.SicoPanel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel7.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel7.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel7.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel7.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel7.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel7.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel7.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel7.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel7.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel7.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel7.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel7.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel7.FormAnchoBarra = 20
        Me.SicoPanel7.FormBotonCerrar = False
        Me.SicoPanel7.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel7.GradosGiro_Texto = 0.0!
        Me.SicoPanel7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SicoPanel7.Location = New System.Drawing.Point(9, 58)
        Me.SicoPanel7.Multilinea = False
        Me.SicoPanel7.Name = "SicoPanel7"
        Me.SicoPanel7.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel7.Personalizado = Nothing
        Me.SicoPanel7.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel7.SimilForm = False
        Me.SicoPanel7.Size = New System.Drawing.Size(107, 21)
        Me.SicoPanel7.StreechImagen = False
        Me.SicoPanel7.TabIndex = 103
        Me.SicoPanel7.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel7.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel7.Texto = "Hasta"
        Me.SicoPanel7.Texto_SimilForm = ""
        Me.SicoPanel7.Timer_Activo = False
        Me.SicoPanel7.Timer_Tiempo = 500
        Me.SicoPanel7.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Limite_00
        '
        Me.Limite_00.A_Mayusculas = False
        Me.Limite_00.A_Minusculas = False
        Me.Limite_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Limite_00.AdmitirBlancos = False
        Me.Limite_00.AdmitirLetras = False
        Me.Limite_00.AdmitirNumeros = False
        Me.Limite_00.Ajusta_Alto_Boton = True
        Me.Limite_00.Ajustar_Texto_Imagen = False
        Me.Limite_00.AjustarAnchoCajaSinBoton = True
        Me.Limite_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Limite_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Limite_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlArriba
        Me.Limite_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Limite_00.BackColorTexto = System.Drawing.Color.White
        Me.Limite_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Limite_00.BevelWidth_Boton = 2
        Me.Limite_00.BotonBusqueda = False
        Me.Limite_00.BotonEscalarPicture = False
        Me.Limite_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Limite_00.BotonHeight = 18
        Me.Limite_00.BotonPicture = Nothing
        Me.Limite_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Limite_00.BotonSeparacion = 2
        Me.Limite_00.BotonSiempreVisible = False
        Me.Limite_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Limite_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Limite_00.CambioSentidoDegradado = 0
        Me.Limite_00.CaracterRellenar = ""
        Me.Limite_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Limite_00.CaretaAlto = 13
        Me.Limite_00.CaretaAncho = 5
        Me.Limite_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Limite_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Limite_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Limite_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Limite_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Limite_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Limite_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Limite_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Limite_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Limite_00.Control_Foco_Boton = Nothing
        Me.Limite_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Limite_00.Control_Foco_Texto = Nothing
        Me.Limite_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Limite_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Limite_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Limite_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Limite_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Limite_00.Dibujar_Efecto_Hover_Boton = True
        Me.Limite_00.Dibujar_Efecto_Presionado_Boton = True
        Me.Limite_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Limite_00.EfectoHoverDefecto = True
        Me.Limite_00.EfectoPresionadoDefecto = True
        Me.Limite_00.EOLTab = False
        Me.Limite_00.EspecialTecla = 0
        Me.Limite_00.EspecialValor = ""
        Me.Limite_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Limite_00.FocusSelect = True
        Me.Limite_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Limite_00.Font3D_Color = System.Drawing.Color.White
        Me.Limite_00.ForeColorTexto = System.Drawing.Color.Black
        Me.Limite_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Limite_00.HabilitaCursorAbajo = False
        Me.Limite_00.HabilitaCursorArriba = False
        Me.Limite_00.HabilitaEnter = True
        Me.Limite_00.HabilitaTab = True
        Me.Limite_00.HeightAutoajuste = False
        Me.Limite_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Limite_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Limite_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Limite_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Limite_00.Insert = False
        Me.Limite_00.Location = New System.Drawing.Point(122, 31)
        Me.Limite_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Limite_00.MaxLength = 250
        Me.Limite_00.MaxLengthAutoAjuste = False
        Me.Limite_00.MuestraFoco_Boton = True
        Me.Limite_00.Multilinea_Boton = False
        Me.Limite_00.Name = "Limite_00"
        Me.Limite_00.Obligatorio = False
        Me.Limite_00.Parent = Nothing
        Me.Limite_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Limite_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Limite_00.ReadOnly = False
        Me.Limite_00.RellenarConCaracteres = False
        Me.Limite_00.RellenarPorDelante = False
        Me.Limite_00.SelectionLenght_Texto = 0
        Me.Limite_00.SelectionStart_Texto = 0
        Me.Limite_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Limite_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Limite_00.SinFiltro = True
        Me.Limite_00.Size = New System.Drawing.Size(371, 21)
        Me.Limite_00.TabIndex = 31
        Me.Limite_00.TablaCaracteres = ""
        Me.Limite_00.Tag1 = Nothing
        Me.Limite_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Limite_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Limite_00.Texto_Boton = "..."
        Me.Limite_00.Texto_Enabled = True
        Me.Limite_00.TextoToolTip = ""
        Me.Limite_00.TextoToolTipBoton = ""
        Me.Limite_00.UsarToolTip = False
        Me.Limite_00.UsarToolTipBoton = False
        Me.Limite_00.UtilizarTablaCaracteres = False
        Me.Limite_00.VacioValorPorDefecto = Nothing
        '
        'SicoPanel6
        '
        Me.SicoPanel6.Ajustar_Fondo = False
        Me.SicoPanel6.Ajustar_Texto_Imagen = False
        Me.SicoPanel6.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel6.AutoCentrado = False
        Me.SicoPanel6.BCargando = False
        Me.SicoPanel6.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel6.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel6.BevelWidth = 1
        Me.SicoPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel6.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel6.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel6.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel6.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel6.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel6.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel6.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel6.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel6.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel6.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel6.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel6.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel6.FormAnchoBarra = 20
        Me.SicoPanel6.FormBotonCerrar = False
        Me.SicoPanel6.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel6.GradosGiro_Texto = 0.0!
        Me.SicoPanel6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SicoPanel6.Location = New System.Drawing.Point(9, 31)
        Me.SicoPanel6.Multilinea = False
        Me.SicoPanel6.Name = "SicoPanel6"
        Me.SicoPanel6.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel6.Personalizado = Nothing
        Me.SicoPanel6.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel6.SimilForm = False
        Me.SicoPanel6.Size = New System.Drawing.Size(107, 21)
        Me.SicoPanel6.StreechImagen = False
        Me.SicoPanel6.TabIndex = 101
        Me.SicoPanel6.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel6.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel6.Texto = "Desde"
        Me.SicoPanel6.Texto_SimilForm = ""
        Me.SicoPanel6.Timer_Activo = False
        Me.SicoPanel6.Timer_Tiempo = 500
        Me.SicoPanel6.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnOpciones_02.BCargando = False
        Me.btnOpciones_02.BevelWidth = 1
        Me.btnOpciones_02.BotonEscalarPicture = False
        Me.btnOpciones_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnOpciones_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_02.CambioSentidoDegradado = 0
        Me.btnOpciones_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.Check_Checked = False
        Me.btnOpciones_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_02.Check_Usar = False
        Me.btnOpciones_02.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_02.Dibujar_Efecto_Hover = True
        Me.btnOpciones_02.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_02.DibujarBorde = False
        Me.btnOpciones_02.EfectoHoverDefecto = True
        Me.btnOpciones_02.EfectoPresionadoDefecto = True
        Me.btnOpciones_02.EspecialTecla = 0
        Me.btnOpciones_02.EspecialValor = Nothing
        Me.btnOpciones_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_02.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_02.HabilitaCursorAbajo = True
        Me.btnOpciones_02.HabilitaCursorArriba = True
        Me.btnOpciones_02.HabilitaEnter = True
        Me.btnOpciones_02.HabilitaTab = True
        Me.btnOpciones_02.Icono = CType(resources.GetObject("btnOpciones_02.Icono"), System.Drawing.Icon)
        Me.btnOpciones_02.Image = CType(resources.GetObject("btnOpciones_02.Image"), System.Drawing.Image)
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.btnOpciones_02.Location = New System.Drawing.Point(510, 477)
        Me.btnOpciones_02.MuestraFoco = True
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(54, 48)
        Me.btnOpciones_02.TabIndex = 108
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(7, 13, 71, 13)
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_02, "Exporta Excel")
        Me.btnOpciones_02.UseVisualStyleBackColor = False
        '
        'btnOpciones_05
        '
        Me.btnOpciones_05.Ajustar_Texto_Imagen = False
        Me.btnOpciones_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnOpciones_05.BCargando = False
        Me.btnOpciones_05.BevelWidth = 1
        Me.btnOpciones_05.BotonEscalarPicture = False
        Me.btnOpciones_05.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnOpciones_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_05.CambioSentidoDegradado = 0
        Me.btnOpciones_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_05.Check_Checked = False
        Me.btnOpciones_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_05.Check_Usar = False
        Me.btnOpciones_05.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_05.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_05.Control_Foco = Nothing
        Me.btnOpciones_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.btnOpciones_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_05.Dibujar_Efecto_Hover = True
        Me.btnOpciones_05.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_05.DibujarBorde = False
        Me.btnOpciones_05.EfectoHoverDefecto = True
        Me.btnOpciones_05.EfectoPresionadoDefecto = True
        Me.btnOpciones_05.EspecialTecla = 0
        Me.btnOpciones_05.EspecialValor = Nothing
        Me.btnOpciones_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_05.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_05.HabilitaCursorAbajo = True
        Me.btnOpciones_05.HabilitaCursorArriba = True
        Me.btnOpciones_05.HabilitaEnter = True
        Me.btnOpciones_05.HabilitaTab = True
        Me.btnOpciones_05.Icono = CType(resources.GetObject("btnOpciones_05.Icono"), System.Drawing.Icon)
        Me.btnOpciones_05.Image = CType(resources.GetObject("btnOpciones_05.Image"), System.Drawing.Image)
        Me.btnOpciones_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_05.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.btnOpciones_05.Location = New System.Drawing.Point(510, 524)
        Me.btnOpciones_05.MuestraFoco = True
        Me.btnOpciones_05.Multilinea = False
        Me.btnOpciones_05.Name = "btnOpciones_05"
        Me.btnOpciones_05.Orden = Nothing
        Me.btnOpciones_05.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_05.Size = New System.Drawing.Size(54, 48)
        Me.btnOpciones_05.TabIndex = 111
        Me.btnOpciones_05.Tag1 = Nothing
        Me.btnOpciones_05.TamCajaEnter = New System.Drawing.SizeF(66.67984!, 13.82519!)
        Me.btnOpciones_05.TamCajaEnterRc = New System.Drawing.Rectangle(7, 13, 71, 13)
        Me.btnOpciones_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.btnOpciones_05.Texto2 = ""
        Me.btnOpciones_05.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_05, "Cerrar")
        Me.btnOpciones_05.UseVisualStyleBackColor = False
        '
        'frmExportaArticulosExcel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(568, 584)
        Me.Controls.Add(Me.btnOpciones_05)
        Me.Controls.Add(Me.btnOpciones_02)
        Me.Controls.Add(Me.SicoPanel5)
        Me.Controls.Add(Me.SicoPanel3)
        Me.Controls.Add(Me.SicoPanel2)
        Me.Controls.Add(Me.SicoPanel1)
        Me.Controls.Add(Me.pnBotonera)
        Me.Controls.Add(Me.PanelImpre)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmExportaArticulosExcel"
        Me.Text = "Exporta Articulos a Excel"
        Me.PanelImpre.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.pnBotonera.ResumeLayout(False)
        Me.SicoPanel1.ResumeLayout(False)
        Me.SicoPanel2.ResumeLayout(False)
        CType(Me.List2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SicoPanel3.ResumeLayout(False)
        Me.SicoPanel5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelImpre As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents NomImpre As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents btnParar As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnBotonera As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents SicoPanel1 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoPanel2 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Tree As System.Windows.Forms.TreeView
    Friend WithEvents List2 As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents SicoPanel3 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoPanel5 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Combo1 As SicontrolesWindowsNET.Combos.SicoComboBox
    Friend WithEvents Limite_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents SicoPanel7 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Limite_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents SicoPanel6 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents PnCab1 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents PnCab2 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents FDSave As System.Windows.Forms.SaveFileDialog
End Class
