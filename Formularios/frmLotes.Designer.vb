<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLotes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLotes))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnG_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBar = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.Sep00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Grid = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.BotoneraG = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Foco = New System.Windows.Forms.ListBox()
        Me.pnDesArticulo = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.oBar.SuspendLayout()
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BotoneraG.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.ForeColor = System.Drawing.Color.Green
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ShowAlways = True
        '
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.BCargando = False
        Me.btnOpciones_00.BevelWidth = 0
        Me.btnOpciones_00.BotonEscalarPicture = False
        Me.btnOpciones_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_00.CambioSentidoDegradado = 0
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
        Me.btnOpciones_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_00.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_00.HabilitaCursorAbajo = True
        Me.btnOpciones_00.HabilitaCursorArriba = True
        Me.btnOpciones_00.HabilitaEnter = False
        Me.btnOpciones_00.HabilitaTab = True
        Me.btnOpciones_00.Icono = CType(resources.GetObject("btnOpciones_00.Icono"), System.Drawing.Icon)
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(20, 20)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = False
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(31, 33)
        Me.btnOpciones_00.TabIndex = 231
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(10, 13, 10, 13)
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_00, "F3 - Listador Configurable")
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnG_06
        '
        Me.btnG_06.Ajustar_Texto_Imagen = False
        Me.btnG_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_06.BCargando = False
        Me.btnG_06.BevelWidth = 1
        Me.btnG_06.BotonEscalarPicture = False
        Me.btnG_06.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_06.CambioSentidoDegradado = 0
        Me.btnG_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_06.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_06.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_06.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_06.ColorFuente = System.Drawing.Color.Black
        Me.btnG_06.Control_Foco = Nothing
        Me.btnG_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_06.Dibujar_Efecto_Hover = True
        Me.btnG_06.Dibujar_Efecto_Presionado = True
        Me.btnG_06.DibujarBorde = False
        Me.btnG_06.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_06.EfectoHoverDefecto = False
        Me.btnG_06.EfectoPresionadoDefecto = True
        Me.btnG_06.EspecialTecla = 0
        Me.btnG_06.EspecialValor = Nothing
        Me.btnG_06.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_06.Font3D_Color = System.Drawing.Color.White
        Me.btnG_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_06.HabilitaCursorAbajo = True
        Me.btnG_06.HabilitaCursorArriba = True
        Me.btnG_06.HabilitaEnter = True
        Me.btnG_06.HabilitaTab = True
        Me.btnG_06.Image = CType(resources.GetObject("btnG_06.Image"), System.Drawing.Image)
        Me.btnG_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_06.Location = New System.Drawing.Point(199, 1)
        Me.btnG_06.MuestraFoco = True
        Me.btnG_06.Multilinea = False
        Me.btnG_06.Name = "btnG_06"
        Me.btnG_06.Orden = Nothing
        Me.btnG_06.OutlookBar_AlineacionDerecha = False
        Me.btnG_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_06.Size = New System.Drawing.Size(33, 26)
        Me.btnG_06.TabIndex = 10025
        Me.btnG_06.Tag1 = Nothing
        Me.btnG_06.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.btnG_06.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.btnG_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_06.Texto2 = ""
        Me.btnG_06.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_06, "Grabar línea")
        Me.btnG_06.UseVisualStyleBackColor = False
        Me.btnG_06.Visible = False
        '
        'btnG_05
        '
        Me.btnG_05.Ajustar_Texto_Imagen = False
        Me.btnG_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_05.BCargando = False
        Me.btnG_05.BevelWidth = 1
        Me.btnG_05.BotonEscalarPicture = False
        Me.btnG_05.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_05.CambioSentidoDegradado = 0
        Me.btnG_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_05.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_05.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_05.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_05.ColorFuente = System.Drawing.Color.Black
        Me.btnG_05.Control_Foco = Nothing
        Me.btnG_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_05.Dibujar_Efecto_Hover = True
        Me.btnG_05.Dibujar_Efecto_Presionado = True
        Me.btnG_05.DibujarBorde = False
        Me.btnG_05.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_05.EfectoHoverDefecto = False
        Me.btnG_05.EfectoPresionadoDefecto = True
        Me.btnG_05.EspecialTecla = 0
        Me.btnG_05.EspecialValor = Nothing
        Me.btnG_05.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_05.Font3D_Color = System.Drawing.Color.White
        Me.btnG_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_05.HabilitaCursorAbajo = True
        Me.btnG_05.HabilitaCursorArriba = True
        Me.btnG_05.HabilitaEnter = True
        Me.btnG_05.HabilitaTab = True
        Me.btnG_05.Image = CType(resources.GetObject("btnG_05.Image"), System.Drawing.Image)
        Me.btnG_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_05.Location = New System.Drawing.Point(133, 1)
        Me.btnG_05.MuestraFoco = True
        Me.btnG_05.Multilinea = False
        Me.btnG_05.Name = "btnG_05"
        Me.btnG_05.Orden = Nothing
        Me.btnG_05.OutlookBar_AlineacionDerecha = False
        Me.btnG_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_05.Size = New System.Drawing.Size(33, 26)
        Me.btnG_05.TabIndex = 10024
        Me.btnG_05.Tag1 = Nothing
        Me.btnG_05.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.btnG_05.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.btnG_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_05.Texto2 = ""
        Me.btnG_05.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_05, "Eliminar línea")
        Me.btnG_05.UseVisualStyleBackColor = False
        '
        'btnG_04
        '
        Me.btnG_04.Ajustar_Texto_Imagen = False
        Me.btnG_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_04.BCargando = False
        Me.btnG_04.BevelWidth = 1
        Me.btnG_04.BotonEscalarPicture = False
        Me.btnG_04.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_04.CambioSentidoDegradado = 0
        Me.btnG_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_04.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_04.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_04.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_04.ColorFuente = System.Drawing.Color.Black
        Me.btnG_04.Control_Foco = Nothing
        Me.btnG_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_04.Dibujar_Efecto_Hover = True
        Me.btnG_04.Dibujar_Efecto_Presionado = True
        Me.btnG_04.DibujarBorde = False
        Me.btnG_04.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_04.EfectoHoverDefecto = False
        Me.btnG_04.EfectoPresionadoDefecto = True
        Me.btnG_04.EspecialTecla = 0
        Me.btnG_04.EspecialValor = Nothing
        Me.btnG_04.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_04.Font3D_Color = System.Drawing.Color.White
        Me.btnG_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_04.HabilitaCursorAbajo = True
        Me.btnG_04.HabilitaCursorArriba = True
        Me.btnG_04.HabilitaEnter = True
        Me.btnG_04.HabilitaTab = True
        Me.btnG_04.Image = CType(resources.GetObject("btnG_04.Image"), System.Drawing.Image)
        Me.btnG_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_04.Location = New System.Drawing.Point(166, 1)
        Me.btnG_04.MuestraFoco = True
        Me.btnG_04.Multilinea = False
        Me.btnG_04.Name = "btnG_04"
        Me.btnG_04.Orden = Nothing
        Me.btnG_04.OutlookBar_AlineacionDerecha = False
        Me.btnG_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_04.Size = New System.Drawing.Size(33, 26)
        Me.btnG_04.TabIndex = 10023
        Me.btnG_04.Tag1 = Nothing
        Me.btnG_04.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.btnG_04.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.btnG_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_04.Texto2 = ""
        Me.btnG_04.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_04, "Insertar línea")
        Me.btnG_04.UseVisualStyleBackColor = False
        Me.btnG_04.Visible = False
        '
        'btnG_03
        '
        Me.btnG_03.Ajustar_Texto_Imagen = False
        Me.btnG_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_03.BCargando = False
        Me.btnG_03.BevelWidth = 1
        Me.btnG_03.BotonEscalarPicture = False
        Me.btnG_03.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_03.CambioSentidoDegradado = 0
        Me.btnG_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_03.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_03.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_03.ColorFuente = System.Drawing.Color.Black
        Me.btnG_03.Control_Foco = Nothing
        Me.btnG_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_03.Dibujar_Efecto_Hover = True
        Me.btnG_03.Dibujar_Efecto_Presionado = True
        Me.btnG_03.DibujarBorde = False
        Me.btnG_03.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_03.EfectoHoverDefecto = False
        Me.btnG_03.EfectoPresionadoDefecto = True
        Me.btnG_03.EspecialTecla = 0
        Me.btnG_03.EspecialValor = Nothing
        Me.btnG_03.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_03.Font3D_Color = System.Drawing.Color.White
        Me.btnG_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_03.HabilitaCursorAbajo = True
        Me.btnG_03.HabilitaCursorArriba = True
        Me.btnG_03.HabilitaEnter = True
        Me.btnG_03.HabilitaTab = True
        Me.btnG_03.Image = CType(resources.GetObject("btnG_03.Image"), System.Drawing.Image)
        Me.btnG_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_03.Location = New System.Drawing.Point(100, 1)
        Me.btnG_03.MuestraFoco = True
        Me.btnG_03.Multilinea = False
        Me.btnG_03.Name = "btnG_03"
        Me.btnG_03.Orden = Nothing
        Me.btnG_03.OutlookBar_AlineacionDerecha = False
        Me.btnG_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_03.Size = New System.Drawing.Size(33, 26)
        Me.btnG_03.TabIndex = 1004
        Me.btnG_03.Tag1 = Nothing
        Me.btnG_03.TamCajaEnter = New System.Drawing.SizeF(43.92789!, 13.66406!)
        Me.btnG_03.TamCajaEnterRc = New System.Drawing.Rectangle(-7, 7, 48, 13)
        Me.btnG_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_03.Texto2 = ""
        Me.btnG_03.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_03, "Línea siguiente")
        Me.btnG_03.UseVisualStyleBackColor = False
        '
        'btnG_02
        '
        Me.btnG_02.Ajustar_Texto_Imagen = False
        Me.btnG_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_02.BCargando = False
        Me.btnG_02.BevelWidth = 1
        Me.btnG_02.BotonEscalarPicture = False
        Me.btnG_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_02.CambioSentidoDegradado = 0
        Me.btnG_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_02.ColorFuente = System.Drawing.Color.Black
        Me.btnG_02.Control_Foco = Nothing
        Me.btnG_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_02.Dibujar_Efecto_Hover = True
        Me.btnG_02.Dibujar_Efecto_Presionado = True
        Me.btnG_02.DibujarBorde = False
        Me.btnG_02.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_02.EfectoHoverDefecto = False
        Me.btnG_02.EfectoPresionadoDefecto = True
        Me.btnG_02.EspecialTecla = 0
        Me.btnG_02.EspecialValor = Nothing
        Me.btnG_02.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_02.Font3D_Color = System.Drawing.Color.White
        Me.btnG_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_02.HabilitaCursorAbajo = True
        Me.btnG_02.HabilitaCursorArriba = True
        Me.btnG_02.HabilitaEnter = True
        Me.btnG_02.HabilitaTab = True
        Me.btnG_02.Image = CType(resources.GetObject("btnG_02.Image"), System.Drawing.Image)
        Me.btnG_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_02.Location = New System.Drawing.Point(67, 1)
        Me.btnG_02.MuestraFoco = True
        Me.btnG_02.Multilinea = False
        Me.btnG_02.Name = "btnG_02"
        Me.btnG_02.Orden = Nothing
        Me.btnG_02.OutlookBar_AlineacionDerecha = False
        Me.btnG_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_02.Size = New System.Drawing.Size(33, 26)
        Me.btnG_02.TabIndex = 1003
        Me.btnG_02.Tag1 = Nothing
        Me.btnG_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.btnG_02.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.btnG_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_02.Texto2 = ""
        Me.btnG_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_02, "Línea anterior")
        Me.btnG_02.UseVisualStyleBackColor = False
        '
        'btnG_01
        '
        Me.btnG_01.Ajustar_Texto_Imagen = False
        Me.btnG_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_01.BCargando = False
        Me.btnG_01.BevelWidth = 1
        Me.btnG_01.BotonEscalarPicture = False
        Me.btnG_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_01.CambioSentidoDegradado = 0
        Me.btnG_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_01.ColorFuente = System.Drawing.Color.Black
        Me.btnG_01.Control_Foco = Nothing
        Me.btnG_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_01.Dibujar_Efecto_Hover = True
        Me.btnG_01.Dibujar_Efecto_Presionado = True
        Me.btnG_01.DibujarBorde = False
        Me.btnG_01.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_01.EfectoHoverDefecto = False
        Me.btnG_01.EfectoPresionadoDefecto = True
        Me.btnG_01.EspecialTecla = 0
        Me.btnG_01.EspecialValor = Nothing
        Me.btnG_01.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_01.Font3D_Color = System.Drawing.Color.White
        Me.btnG_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_01.HabilitaCursorAbajo = True
        Me.btnG_01.HabilitaCursorArriba = True
        Me.btnG_01.HabilitaEnter = True
        Me.btnG_01.HabilitaTab = True
        Me.btnG_01.Image = CType(resources.GetObject("btnG_01.Image"), System.Drawing.Image)
        Me.btnG_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_01.Location = New System.Drawing.Point(34, 1)
        Me.btnG_01.MuestraFoco = True
        Me.btnG_01.Multilinea = False
        Me.btnG_01.Name = "btnG_01"
        Me.btnG_01.Orden = Nothing
        Me.btnG_01.OutlookBar_AlineacionDerecha = False
        Me.btnG_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_01.Size = New System.Drawing.Size(33, 26)
        Me.btnG_01.TabIndex = 10022
        Me.btnG_01.Tag1 = Nothing
        Me.btnG_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.66406!)
        Me.btnG_01.TamCajaEnterRc = New System.Drawing.Rectangle(11, 7, 10, 13)
        Me.btnG_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_01.Texto2 = ""
        Me.btnG_01.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_01, "Ultima línea")
        Me.btnG_01.UseVisualStyleBackColor = False
        '
        'btnG_00
        '
        Me.btnG_00.Ajustar_Texto_Imagen = False
        Me.btnG_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.btnG_00.BCargando = False
        Me.btnG_00.BevelWidth = 1
        Me.btnG_00.BotonEscalarPicture = False
        Me.btnG_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btnG_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.btnG_00.CambioSentidoDegradado = 0
        Me.btnG_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnG_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnG_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnG_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnG_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnG_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnG_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnG_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnG_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnG_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnG_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnG_00.ColorFuente = System.Drawing.Color.Black
        Me.btnG_00.Control_Foco = Nothing
        Me.btnG_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnG_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnG_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnG_00.Dibujar_Efecto_Hover = True
        Me.btnG_00.Dibujar_Efecto_Presionado = True
        Me.btnG_00.DibujarBorde = False
        Me.btnG_00.Dock = System.Windows.Forms.DockStyle.Left
        Me.btnG_00.EfectoHoverDefecto = False
        Me.btnG_00.EfectoPresionadoDefecto = True
        Me.btnG_00.EspecialTecla = 0
        Me.btnG_00.EspecialValor = Nothing
        Me.btnG_00.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnG_00.Font3D_Color = System.Drawing.Color.White
        Me.btnG_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnG_00.HabilitaCursorAbajo = True
        Me.btnG_00.HabilitaCursorArriba = True
        Me.btnG_00.HabilitaEnter = True
        Me.btnG_00.HabilitaTab = True
        Me.btnG_00.Image = CType(resources.GetObject("btnG_00.Image"), System.Drawing.Image)
        Me.btnG_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnG_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnG_00.Location = New System.Drawing.Point(1, 1)
        Me.btnG_00.MuestraFoco = True
        Me.btnG_00.Multilinea = False
        Me.btnG_00.Name = "btnG_00"
        Me.btnG_00.Orden = Nothing
        Me.btnG_00.OutlookBar_AlineacionDerecha = False
        Me.btnG_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnG_00.Size = New System.Drawing.Size(33, 26)
        Me.btnG_00.TabIndex = 10011
        Me.btnG_00.Tag1 = Nothing
        Me.btnG_00.TamCajaEnter = New System.Drawing.SizeF(38.25602!, 13.66406!)
        Me.btnG_00.TamCajaEnterRc = New System.Drawing.Rectangle(-2, 4, 43, 13)
        Me.btnG_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnG_00.Texto2 = ""
        Me.btnG_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnG_00, "Primera línea")
        Me.btnG_00.UseVisualStyleBackColor = False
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
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(44, 0)
        Me.btnOpciones_01.MuestraFoco = False
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_01.TabIndex = 233
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(47.69303!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(16, 13, 52, 13)
        Me.btnOpciones_01.Text = "&Borrar"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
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
        Me.btnOpciones_02.Location = New System.Drawing.Point(269, 0)
        Me.btnOpciones_02.MuestraFoco = False
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(85, 33)
        Me.btnOpciones_02.TabIndex = 234
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_02.Text = "&Fin"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.btnOpciones_02.UseVisualStyleBackColor = False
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
        Me.oBar.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.Sep00, Me.btnOpciones_01, Me.btnOpciones_02}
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
        Me.oBar.Controls.Add(Me.btnOpciones_02)
        Me.oBar.Controls.Add(Me.btnOpciones_01)
        Me.oBar.Controls.Add(Me.Sep00)
        Me.oBar.Controls.Add(Me.btnOpciones_00)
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
        Me.oBar.GradosGiro_Texto = 0.0!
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
        Me.oBar.Size = New System.Drawing.Size(354, 33)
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
        'Sep00
        '
        Me.Sep00.Ajustar_Texto_Imagen = False
        Me.Sep00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Sep00.BCargando = False
        Me.Sep00.BevelWidth = 0
        Me.Sep00.BotonEscalarPicture = False
        Me.Sep00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Sep00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Custom
        Me.Sep00.CambioSentidoDegradado = 0
        Me.Sep00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Sep00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Sep00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Sep00.Color_Borde_Plano = System.Drawing.Color.Gray
        Me.Sep00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Sep00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Sep00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Sep00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Sep00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Sep00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Sep00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Sep00.Color_Personalizado_Fin = System.Drawing.Color.Gray
        Me.Sep00.Color_Personalizado_Ini = System.Drawing.Color.White
        Me.Sep00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Sep00.Color_Solido = System.Drawing.Color.Gray
        Me.Sep00.ColorFuente = System.Drawing.Color.Black
        Me.Sep00.Control_Foco = Nothing
        Me.Sep00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Sep00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Sep00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Sep00.Dibujar_Efecto_Hover = False
        Me.Sep00.Dibujar_Efecto_Presionado = False
        Me.Sep00.DibujarBorde = False
        Me.Sep00.EfectoHoverDefecto = False
        Me.Sep00.EfectoPresionadoDefecto = False
        Me.Sep00.EspecialTecla = 0
        Me.Sep00.EspecialValor = Nothing
        Me.Sep00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Sep00.Font3D_Color = System.Drawing.Color.White
        Me.Sep00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sep00.HabilitaCursorAbajo = False
        Me.Sep00.HabilitaCursorArriba = False
        Me.Sep00.HabilitaEnter = False
        Me.Sep00.HabilitaTab = False
        Me.Sep00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Sep00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Sep00.Location = New System.Drawing.Point(37, 0)
        Me.Sep00.MuestraFoco = False
        Me.Sep00.Multilinea = False
        Me.Sep00.Name = "Sep00"
        Me.Sep00.Orden = Nothing
        Me.Sep00.OutlookBar_AlineacionDerecha = False
        Me.Sep00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Sep00.Size = New System.Drawing.Size(1, 33)
        Me.Sep00.TabIndex = 1231
        Me.Sep00.TabStop = False
        Me.Sep00.Tag1 = Nothing
        Me.Sep00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Sep00.TamCajaEnterRc = New System.Drawing.Rectangle(-4, 10, 10, 13)
        Me.Sep00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Sep00.Texto2 = ""
        Me.Sep00.TextoArribaAbajo = False
        Me.Sep00.UseVisualStyleBackColor = False
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = False
        Me.Alf_00.A_Minusculas = False
        Me.Alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_00.AdmitirBlancos = False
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
        Me.Alf_00.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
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
        Me.Alf_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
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
        Me.Alf_00.Location = New System.Drawing.Point(108, 56)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 20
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
        Me.Alf_00.SinFiltro = True
        Me.Alf_00.Size = New System.Drawing.Size(225, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = Nothing
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = ""
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_00.UsarToolTip = True
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = False
        Me.Alf_00.VacioValorPorDefecto = Nothing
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
        Me.Grid.Location = New System.Drawing.Point(20, 114)
        Me.Grid.Name = "Grid"
        Me.Grid.NodeClosedPicture = Nothing
        Me.Grid.NodeOpenPicture = Nothing
        Me.Grid.OutlineCol = -1
        Me.Grid.Size = New System.Drawing.Size(313, 141)
        Me.Grid.StyleInfo = resources.GetString("Grid.StyleInfo")
        Me.Grid.TabIndex = 15065
        Me.Grid.TreeColor = System.Drawing.Color.DarkGray
        '
        'BotoneraG
        '
        Me.BotoneraG.Ajustar_Fondo = False
        Me.BotoneraG.Ajustar_Texto_Imagen = False
        Me.BotoneraG.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.BotoneraG.AutoCentrado = False
        Me.BotoneraG.BCargando = False
        Me.BotoneraG.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.BotoneraG.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.BotoneraG.BevelWidth = 1
        Me.BotoneraG.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.BotoneraG.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.BotoneraG.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.BotoneraG.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.BotoneraG.Color_Solido = System.Drawing.SystemColors.Control
        Me.BotoneraG.Controls.Add(Me.btnG_06)
        Me.BotoneraG.Controls.Add(Me.btnG_04)
        Me.BotoneraG.Controls.Add(Me.btnG_05)
        Me.BotoneraG.Controls.Add(Me.btnG_03)
        Me.BotoneraG.Controls.Add(Me.btnG_02)
        Me.BotoneraG.Controls.Add(Me.btnG_01)
        Me.BotoneraG.Controls.Add(Me.btnG_00)
        Me.BotoneraG.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.BotoneraG.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.BotoneraG.Font3D_Color = System.Drawing.Color.Empty
        Me.BotoneraG.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotoneraG.FontCaption_Color = System.Drawing.Color.White
        Me.BotoneraG.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotoneraG.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.BotoneraG.FormAnchoBarra = 20
        Me.BotoneraG.FormBotonCerrar = False
        Me.BotoneraG.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.BotoneraG.GradosGiro_Texto = 0.0!
        Me.BotoneraG.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraG.Location = New System.Drawing.Point(20, 270)
        Me.BotoneraG.Multilinea = False
        Me.BotoneraG.Name = "BotoneraG"
        Me.BotoneraG.Padding = New System.Windows.Forms.Padding(1)
        Me.BotoneraG.Personalizado = Nothing
        Me.BotoneraG.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.BotoneraG.SimilForm = False
        Me.BotoneraG.Size = New System.Drawing.Size(238, 28)
        Me.BotoneraG.StreechImagen = False
        Me.BotoneraG.TabIndex = 15067
        Me.BotoneraG.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.BotoneraG.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.BotoneraG.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.BotoneraG.Texto = ""
        Me.BotoneraG.Texto_SimilForm = ""
        Me.BotoneraG.Timer_Activo = False
        Me.BotoneraG.Timer_Tiempo = 500
        Me.BotoneraG.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Foco
        '
        Me.Foco.BackColor = System.Drawing.SystemColors.Control
        Me.Foco.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Foco.FormattingEnabled = True
        Me.Foco.Location = New System.Drawing.Point(356, 83)
        Me.Foco.Name = "Foco"
        Me.Foco.Size = New System.Drawing.Size(52, 17)
        Me.Foco.TabIndex = 1
        '
        'pnDesArticulo
        '
        Me.pnDesArticulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesArticulo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesArticulo.ForeColor = System.Drawing.Color.Blue
        Me.pnDesArticulo.Location = New System.Drawing.Point(20, 83)
        Me.pnDesArticulo.Name = "pnDesArticulo"
        Me.pnDesArticulo.Size = New System.Drawing.Size(313, 21)
        Me.pnDesArticulo.TabIndex = 18015
        Me.pnDesArticulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(20, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 21)
        Me.Label1.TabIndex = 18016
        Me.Label1.Text = "Referencia"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmLotes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(354, 586)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pnDesArticulo)
        Me.Controls.Add(Me.Foco)
        Me.Controls.Add(Me.BotoneraG)
        Me.Controls.Add(Me.Grid)
        Me.Controls.Add(Me.Alf_00)
        Me.Controls.Add(Me.oBar)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmLotes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Archivo de Lotes"
        Me.oBar.ResumeLayout(False)
        CType(Me.Grid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BotoneraG.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents oBar As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Sep00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Grid As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents BotoneraG As SicontrolesWindowsNET.Panel.SicoPanel
    Private WithEvents btnG_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnG_05 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnG_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnG_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnG_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnG_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents btnG_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Foco As System.Windows.Forms.ListBox
    Friend WithEvents pnDesArticulo As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
