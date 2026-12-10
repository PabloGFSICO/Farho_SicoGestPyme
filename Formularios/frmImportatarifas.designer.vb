<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImportatarifas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmImportatarifas))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Lb_02 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Lbpro = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.SicoPanel2 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.FicheroPasar = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Bt_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Bt_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Bt_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Pnsuperior = New System.Windows.Forms.Panel()
        Me.Pninferior = New System.Windows.Forms.Panel()
        Me.SicoLabel2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Registroactual = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Totalregistros = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.Pnmedio = New System.Windows.Forms.Panel()
        Me.SicoPanel1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Tarifa_00 = New SicontrolesWindowsNET.Combos.SicoComboBox()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Pnsuperior.SuspendLayout()
        Me.Pninferior.SuspendLayout()
        Me.Pnmedio.SuspendLayout()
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
        'Grid
        '
        Me.Grid.AutoResize = True
        Me.Grid.AutoSearchDelay = 2.0R
        Me.Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.Grid.ColumnInfo = "10,1,0,0,0,95,Columns:"
        Me.Grid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Grid.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.Grid.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.Grid.Location = New System.Drawing.Point(0, 0)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Size = New System.Drawing.Size(1023, 349)
        Me.Grid.TabIndex = 1089
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'Lb_02
        '
        Me.Lb_02.Ajustar_Fondo = False
        Me.Lb_02.Ajustar_Texto_Imagen = False
        Me.Lb_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Lb_02.AutoCentrado = False
        Me.Lb_02.BCargando = False
        Me.Lb_02.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lb_02.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lb_02.BevelWidth = 0
        Me.Lb_02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Lb_02.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Lb_02.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.Lb_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Lb_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Lb_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Lb_02.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.Lb_02.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lb_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lb_02.Font3D_Color = System.Drawing.Color.Empty
        Me.Lb_02.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lb_02.FontCaption_Color = System.Drawing.Color.White
        Me.Lb_02.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lb_02.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.Lb_02.FormAnchoBarra = 20
        Me.Lb_02.FormBotonCerrar = False
        Me.Lb_02.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.Lb_02.GradosGiro_Texto = 0.0!
        Me.Lb_02.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.Lb_02.Location = New System.Drawing.Point(3, 3)
        Me.Lb_02.Multilinea = False
        Me.Lb_02.Name = "Lb_02"
        Me.Lb_02.Padding = New System.Windows.Forms.Padding(1)
        Me.Lb_02.Personalizado = Nothing
        Me.Lb_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Lb_02.SimilForm = False
        Me.Lb_02.Size = New System.Drawing.Size(999, 24)
        Me.Lb_02.StreechImagen = False
        Me.Lb_02.TabIndex = 1090
        Me.Lb_02.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.Lb_02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Lb_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Lb_02.Texto = "Atención este Proceso Importa Tarifas"
        Me.Lb_02.Texto_SimilForm = ""
        Me.Lb_02.Timer_Activo = False
        Me.Lb_02.Timer_Tiempo = 500
        Me.Lb_02.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Lbpro
        '
        Me.Lbpro.Ajustar_Fondo = False
        Me.Lbpro.Ajustar_Texto_Imagen = False
        Me.Lbpro.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Lbpro.AutoCentrado = False
        Me.Lbpro.BCargando = False
        Me.Lbpro.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbpro.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Lbpro.BevelWidth = 0
        Me.Lbpro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Lbpro.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Lbpro.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.Lbpro.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Lbpro.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Lbpro.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Lbpro.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.Lbpro.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbpro.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Lbpro.Font3D_Color = System.Drawing.Color.Empty
        Me.Lbpro.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbpro.FontCaption_Color = System.Drawing.Color.White
        Me.Lbpro.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbpro.ForeColor = System.Drawing.Color.Red
        Me.Lbpro.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.Lbpro.FormAnchoBarra = 20
        Me.Lbpro.FormBotonCerrar = False
        Me.Lbpro.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.Lbpro.GradosGiro_Texto = 0.0!
        Me.Lbpro.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Lbpro.Location = New System.Drawing.Point(3, 33)
        Me.Lbpro.Multilinea = False
        Me.Lbpro.Name = "Lbpro"
        Me.Lbpro.Padding = New System.Windows.Forms.Padding(1)
        Me.Lbpro.Personalizado = Nothing
        Me.Lbpro.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Lbpro.SimilForm = False
        Me.Lbpro.Size = New System.Drawing.Size(999, 101)
        Me.Lbpro.StreechImagen = False
        Me.Lbpro.TabIndex = 1091
        Me.Lbpro.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.Lbpro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lbpro.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Lbpro.Texto = ""
        Me.Lbpro.Texto_SimilForm = ""
        Me.Lbpro.Timer_Activo = False
        Me.Lbpro.Timer_Tiempo = 500
        Me.Lbpro.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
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
        Me.SicoPanel2.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel2.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel2.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel2.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel2.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel2.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.SicoPanel2.Location = New System.Drawing.Point(12, 6)
        Me.SicoPanel2.Multilinea = False
        Me.SicoPanel2.Name = "SicoPanel2"
        Me.SicoPanel2.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoPanel2.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel2.Personalizado = Nothing
        Me.SicoPanel2.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel2.SimilForm = False
        Me.SicoPanel2.Size = New System.Drawing.Size(119, 22)
        Me.SicoPanel2.StreechImagen = False
        Me.SicoPanel2.TabIndex = 1092
        Me.SicoPanel2.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel2.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel2.Texto = "Fichero a Importar"
        Me.SicoPanel2.Texto_SimilForm = ""
        Me.SicoPanel2.Timer_Activo = False
        Me.SicoPanel2.Timer_Tiempo = 500
        Me.SicoPanel2.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'FicheroPasar
        '
        Me.FicheroPasar.Ajustar_Fondo = False
        Me.FicheroPasar.Ajustar_Texto_Imagen = False
        Me.FicheroPasar.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.FicheroPasar.AutoCentrado = False
        Me.FicheroPasar.BCargando = False
        Me.FicheroPasar.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.FicheroPasar.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.FicheroPasar.BevelWidth = 0
        Me.FicheroPasar.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.FicheroPasar.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.FicheroPasar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.FicheroPasar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.FicheroPasar.Color_Solido = System.Drawing.SystemColors.Control
        Me.FicheroPasar.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.FicheroPasar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FicheroPasar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.FicheroPasar.Font3D_Color = System.Drawing.Color.Empty
        Me.FicheroPasar.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FicheroPasar.FontCaption_Color = System.Drawing.Color.White
        Me.FicheroPasar.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FicheroPasar.ForeColor = System.Drawing.Color.Red
        Me.FicheroPasar.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.FicheroPasar.FormAnchoBarra = 20
        Me.FicheroPasar.FormBotonCerrar = False
        Me.FicheroPasar.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.FicheroPasar.GradosGiro_Texto = 0.0!
        Me.FicheroPasar.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.FicheroPasar.Location = New System.Drawing.Point(137, 6)
        Me.FicheroPasar.Multilinea = False
        Me.FicheroPasar.Name = "FicheroPasar"
        Me.FicheroPasar.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.FicheroPasar.Padding = New System.Windows.Forms.Padding(1)
        Me.FicheroPasar.Personalizado = Nothing
        Me.FicheroPasar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.FicheroPasar.SimilForm = False
        Me.FicheroPasar.Size = New System.Drawing.Size(566, 22)
        Me.FicheroPasar.StreechImagen = False
        Me.FicheroPasar.TabIndex = 1093
        Me.FicheroPasar.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.FicheroPasar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.FicheroPasar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.FicheroPasar.Texto = ""
        Me.FicheroPasar.Texto_SimilForm = ""
        Me.FicheroPasar.Timer_Activo = False
        Me.FicheroPasar.Timer_Tiempo = 500
        Me.FicheroPasar.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Bt_02
        '
        Me.Bt_02.Ajustar_Texto_Imagen = False
        Me.Bt_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Bt_02.BCargando = False
        Me.Bt_02.BevelWidth = 1
        Me.Bt_02.BotonEscalarPicture = False
        Me.Bt_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Bt_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.Bt_02.CambioSentidoDegradado = 0
        Me.Bt_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_02.Check_Checked = False
        Me.Bt_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Bt_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.Bt_02.Check_Usar = False
        Me.Bt_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Bt_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Bt_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Bt_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Bt_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Bt_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Bt_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Bt_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Bt_02.ColorFuente = System.Drawing.Color.Black
        Me.Bt_02.Control_Foco = Nothing
        Me.Bt_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Bt_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Bt_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Bt_02.Dibujar_Efecto_Hover = True
        Me.Bt_02.Dibujar_Efecto_Presionado = True
        Me.Bt_02.DibujarBorde = False
        Me.Bt_02.EfectoHoverDefecto = True
        Me.Bt_02.EfectoPresionadoDefecto = True
        Me.Bt_02.EspecialTecla = 0
        Me.Bt_02.EspecialValor = Nothing
        Me.Bt_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Bt_02.Font3D_Color = System.Drawing.Color.White
        Me.Bt_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_02.HabilitaCursorAbajo = True
        Me.Bt_02.HabilitaCursorArriba = True
        Me.Bt_02.HabilitaEnter = True
        Me.Bt_02.HabilitaTab = True
        Me.Bt_02.Icono = CType(resources.GetObject("Bt_02.Icono"), System.Drawing.Icon)
        Me.Bt_02.Image = CType(resources.GetObject("Bt_02.Image"), System.Drawing.Image)
        Me.Bt_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Bt_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Bt_02.Location = New System.Drawing.Point(957, 6)
        Me.Bt_02.MuestraFoco = True
        Me.Bt_02.Multilinea = False
        Me.Bt_02.Name = "Bt_02"
        Me.Bt_02.Orden = Nothing
        Me.Bt_02.OutlookBar_AlineacionDerecha = False
        Me.Bt_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Bt_02.Size = New System.Drawing.Size(61, 22)
        Me.Bt_02.TabIndex = 1098
        Me.Bt_02.Tag1 = Nothing
        Me.Bt_02.TamCajaEnter = New System.Drawing.SizeF(24.47379!, 13.82519!)
        Me.Bt_02.TamCajaEnterRc = New System.Drawing.Rectangle(34, 6, 29, 13)
        Me.Bt_02.Text = "Fin"
        Me.Bt_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bt_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Bt_02.Texto2 = ""
        Me.Bt_02.TextoArribaAbajo = False
        Me.Bt_02.UseVisualStyleBackColor = False
        '
        'Bt_01
        '
        Me.Bt_01.Ajustar_Texto_Imagen = False
        Me.Bt_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Bt_01.BCargando = False
        Me.Bt_01.BevelWidth = 1
        Me.Bt_01.BotonEscalarPicture = False
        Me.Bt_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Bt_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.Bt_01.CambioSentidoDegradado = 0
        Me.Bt_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_01.Check_Checked = False
        Me.Bt_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Bt_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.Bt_01.Check_Usar = False
        Me.Bt_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Bt_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Bt_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Bt_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Bt_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Bt_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Bt_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Bt_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Bt_01.ColorFuente = System.Drawing.Color.Black
        Me.Bt_01.Control_Foco = Nothing
        Me.Bt_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Bt_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Bt_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Bt_01.Dibujar_Efecto_Hover = True
        Me.Bt_01.Dibujar_Efecto_Presionado = True
        Me.Bt_01.DibujarBorde = False
        Me.Bt_01.EfectoHoverDefecto = True
        Me.Bt_01.EfectoPresionadoDefecto = True
        Me.Bt_01.EspecialTecla = 0
        Me.Bt_01.EspecialValor = Nothing
        Me.Bt_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Bt_01.Font3D_Color = System.Drawing.Color.White
        Me.Bt_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_01.HabilitaCursorAbajo = True
        Me.Bt_01.HabilitaCursorArriba = True
        Me.Bt_01.HabilitaEnter = True
        Me.Bt_01.HabilitaTab = True
        Me.Bt_01.Icono = CType(resources.GetObject("Bt_01.Icono"), System.Drawing.Icon)
        Me.Bt_01.Image = CType(resources.GetObject("Bt_01.Image"), System.Drawing.Image)
        Me.Bt_01.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Bt_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Bt_01.Location = New System.Drawing.Point(826, 6)
        Me.Bt_01.MuestraFoco = True
        Me.Bt_01.Multilinea = False
        Me.Bt_01.Name = "Bt_01"
        Me.Bt_01.Orden = Nothing
        Me.Bt_01.OutlookBar_AlineacionDerecha = False
        Me.Bt_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Bt_01.Size = New System.Drawing.Size(130, 22)
        Me.Bt_01.TabIndex = 1097
        Me.Bt_01.Tag1 = Nothing
        Me.Bt_01.TamCajaEnter = New System.Drawing.SizeF(124.6715!, 13.82519!)
        Me.Bt_01.TamCajaEnterRc = New System.Drawing.Rectangle(26, 6, 129, 13)
        Me.Bt_01.Text = "Importa Tarifa"
        Me.Bt_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bt_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Bt_01.Texto2 = ""
        Me.Bt_01.TextoArribaAbajo = False
        Me.Bt_01.UseVisualStyleBackColor = False
        '
        'Bt_00
        '
        Me.Bt_00.Ajustar_Texto_Imagen = False
        Me.Bt_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Bt_00.BCargando = False
        Me.Bt_00.BevelWidth = 1
        Me.Bt_00.BotonEscalarPicture = False
        Me.Bt_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Bt_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.Bt_00.CambioSentidoDegradado = 0
        Me.Bt_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_00.Check_Checked = False
        Me.Bt_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Bt_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.Bt_00.Check_Usar = False
        Me.Bt_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Bt_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Bt_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Bt_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Bt_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Bt_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Bt_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Bt_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Bt_00.ColorFuente = System.Drawing.Color.Black
        Me.Bt_00.Control_Foco = Nothing
        Me.Bt_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Bt_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Bt_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Bt_00.Dibujar_Efecto_Hover = True
        Me.Bt_00.Dibujar_Efecto_Presionado = True
        Me.Bt_00.DibujarBorde = False
        Me.Bt_00.EfectoHoverDefecto = True
        Me.Bt_00.EfectoPresionadoDefecto = True
        Me.Bt_00.EspecialTecla = 0
        Me.Bt_00.EspecialValor = Nothing
        Me.Bt_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Bt_00.Font3D_Color = System.Drawing.Color.White
        Me.Bt_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_00.HabilitaCursorAbajo = True
        Me.Bt_00.HabilitaCursorArriba = True
        Me.Bt_00.HabilitaEnter = True
        Me.Bt_00.HabilitaTab = True
        Me.Bt_00.Icono = CType(resources.GetObject("Bt_00.Icono"), System.Drawing.Icon)
        Me.Bt_00.Image = CType(resources.GetObject("Bt_00.Image"), System.Drawing.Image)
        Me.Bt_00.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Bt_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Bt_00.Location = New System.Drawing.Point(709, 6)
        Me.Bt_00.MuestraFoco = True
        Me.Bt_00.Multilinea = False
        Me.Bt_00.Name = "Bt_00"
        Me.Bt_00.Orden = Nothing
        Me.Bt_00.OutlookBar_AlineacionDerecha = False
        Me.Bt_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Bt_00.Size = New System.Drawing.Size(116, 22)
        Me.Bt_00.TabIndex = 1096
        Me.Bt_00.Tag1 = Nothing
        Me.Bt_00.TamCajaEnter = New System.Drawing.SizeF(84.78043!, 13.82519!)
        Me.Bt_00.TamCajaEnterRc = New System.Drawing.Rectangle(13, 6, 89, 13)
        Me.Bt_00.Text = "Buscar Archivo"
        Me.Bt_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bt_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bt_00.Texto2 = ""
        Me.Bt_00.TextoArribaAbajo = False
        Me.Bt_00.UseVisualStyleBackColor = False
        '
        'Pnsuperior
        '
        Me.Pnsuperior.Controls.Add(Me.Lb_02)
        Me.Pnsuperior.Controls.Add(Me.Lbpro)
        Me.Pnsuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.Pnsuperior.Location = New System.Drawing.Point(0, 0)
        Me.Pnsuperior.Name = "Pnsuperior"
        Me.Pnsuperior.Size = New System.Drawing.Size(1023, 137)
        Me.Pnsuperior.TabIndex = 1106
        '
        'Pninferior
        '
        Me.Pninferior.Controls.Add(Me.Tarifa_00)
        Me.Pninferior.Controls.Add(Me.SicoPanel1)
        Me.Pninferior.Controls.Add(Me.SicoLabel2)
        Me.Pninferior.Controls.Add(Me.SicoLabel1)
        Me.Pninferior.Controls.Add(Me.Registroactual)
        Me.Pninferior.Controls.Add(Me.Totalregistros)
        Me.Pninferior.Controls.Add(Me.SicoPanel2)
        Me.Pninferior.Controls.Add(Me.FicheroPasar)
        Me.Pninferior.Controls.Add(Me.Bt_00)
        Me.Pninferior.Controls.Add(Me.Bt_01)
        Me.Pninferior.Controls.Add(Me.Bt_02)
        Me.Pninferior.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Pninferior.Location = New System.Drawing.Point(0, 486)
        Me.Pninferior.Name = "Pninferior"
        Me.Pninferior.Size = New System.Drawing.Size(1023, 97)
        Me.Pninferior.TabIndex = 1107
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
        Me.SicoLabel2.Location = New System.Drawing.Point(192, 66)
        Me.SicoLabel2.Mascara = ""
        Me.SicoLabel2.Multilinea = False
        Me.SicoLabel2.Name = "SicoLabel2"
        Me.SicoLabel2.Orden = Nothing
        Me.SicoLabel2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel2.Size = New System.Drawing.Size(103, 22)
        Me.SicoLabel2.TabIndex = 1145
        Me.SicoLabel2.Tag1 = Nothing
        Me.SicoLabel2.TagObject = Nothing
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
        Me.SicoLabel1.Location = New System.Drawing.Point(12, 66)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = False
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Size = New System.Drawing.Size(86, 22)
        Me.SicoLabel1.TabIndex = 1144
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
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
        Me.Registroactual.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.Registroactual.Location = New System.Drawing.Point(301, 66)
        Me.Registroactual.Mascara = "#,###"
        Me.Registroactual.Multilinea = False
        Me.Registroactual.Name = "Registroactual"
        Me.Registroactual.Orden = Nothing
        Me.Registroactual.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Registroactual.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Registroactual.Size = New System.Drawing.Size(79, 22)
        Me.Registroactual.TabIndex = 1143
        Me.Registroactual.Tag1 = Nothing
        Me.Registroactual.TagObject = Nothing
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
        Me.Totalregistros.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.Totalregistros.Location = New System.Drawing.Point(104, 66)
        Me.Totalregistros.Mascara = "#,###"
        Me.Totalregistros.Multilinea = False
        Me.Totalregistros.Name = "Totalregistros"
        Me.Totalregistros.Orden = Nothing
        Me.Totalregistros.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.Totalregistros.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Totalregistros.Size = New System.Drawing.Size(82, 22)
        Me.Totalregistros.TabIndex = 1142
        Me.Totalregistros.Tag1 = Nothing
        Me.Totalregistros.TagObject = Nothing
        Me.Totalregistros.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.Totalregistros.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Totalregistros.Texto = ""
        Me.Totalregistros.TextoToolTip = ""
        Me.Totalregistros.UsarToolTip = False
        Me.Totalregistros.VerCero = False
        '
        'Pnmedio
        '
        Me.Pnmedio.Controls.Add(Me.Grid)
        Me.Pnmedio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Pnmedio.Location = New System.Drawing.Point(0, 137)
        Me.Pnmedio.Name = "Pnmedio"
        Me.Pnmedio.Size = New System.Drawing.Size(1023, 349)
        Me.Pnmedio.TabIndex = 1108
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
        Me.SicoPanel1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel1.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.SicoPanel1.Location = New System.Drawing.Point(12, 34)
        Me.SicoPanel1.Multilinea = False
        Me.SicoPanel1.Name = "SicoPanel1"
        Me.SicoPanel1.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoPanel1.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel1.Personalizado = Nothing
        Me.SicoPanel1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel1.SimilForm = False
        Me.SicoPanel1.Size = New System.Drawing.Size(119, 21)
        Me.SicoPanel1.StreechImagen = False
        Me.SicoPanel1.TabIndex = 1146
        Me.SicoPanel1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel1.Texto = "Seleccione Tarifa"
        Me.SicoPanel1.Texto_SimilForm = ""
        Me.SicoPanel1.Timer_Activo = False
        Me.SicoPanel1.Timer_Tiempo = 500
        Me.SicoPanel1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Tarifa_00
        '
        Me.Tarifa_00.Control_Foco = Nothing
        Me.Tarifa_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Tarifa_00.EspecialTecla = 0
        Me.Tarifa_00.EspecialValor = Nothing
        Me.Tarifa_00.EstiloBorde = System.Windows.Forms.FlatStyle.Flat
        Me.Tarifa_00.FocusSelect = True
        Me.Tarifa_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tarifa_00.FormattingEnabled = True
        Me.Tarifa_00.HabilitaCursorAbajo = True
        Me.Tarifa_00.HabilitaCursorArriba = True
        Me.Tarifa_00.HabilitaEnter = True
        Me.Tarifa_00.HabilitaTab = True
        Me.Tarifa_00.Location = New System.Drawing.Point(137, 34)
        Me.Tarifa_00.Name = "Tarifa_00"
        Me.Tarifa_00.Orden = Nothing
        Me.Tarifa_00.PermitirEscribir = False
        Me.Tarifa_00.Size = New System.Drawing.Size(566, 21)
        Me.Tarifa_00.TabIndex = 1147
        Me.Tarifa_00.Tag1 = Nothing
        Me.Tarifa_00.Texto = ""
        '
        'frmImportatarifas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1023, 583)
        Me.Controls.Add(Me.Pnmedio)
        Me.Controls.Add(Me.Pnsuperior)
        Me.Controls.Add(Me.Pninferior)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmImportatarifas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Importa Tarifas"
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Pnsuperior.ResumeLayout(False)
        Me.Pninferior.ResumeLayout(False)
        Me.Pnmedio.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Lb_02 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Lbpro As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoPanel2 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents FicheroPasar As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Bt_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Bt_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Bt_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Pnsuperior As System.Windows.Forms.Panel
    Friend WithEvents Pninferior As System.Windows.Forms.Panel
    Friend WithEvents Pnmedio As System.Windows.Forms.Panel
    Friend WithEvents SicoLabel2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Registroactual As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Totalregistros As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoPanel1 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Tarifa_00 As SicontrolesWindowsNET.Combos.SicoComboBox
End Class
