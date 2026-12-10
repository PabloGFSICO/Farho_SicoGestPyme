<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmOrdenFabricacion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOrdenFabricacion))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.pnDescripcion = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.pnEstado = New System.Windows.Forms.Label()
        Me.pnPendiente = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.pnFabricado = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.pnCantidad = New System.Windows.Forms.Label()
        Me.pnReferencia = New System.Windows.Forms.Label()
        Me.pnFechaHora = New System.Windows.Forms.Label()
        Me.pnNOrden = New System.Windows.Forms.Label()
        Me.pnPara = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.SicoGroupBox1 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.SicoGroupBox4 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.imgStock = New System.Windows.Forms.ImageList(Me.components)
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnMedio = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.pnAdicionales = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GridA = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnEscandallo = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GridEsc = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnOpcionales = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GridO = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnProgreso = New System.Windows.Forms.Label()
        Me.pnSuperior.SuspendLayout()
        Me.pnInferior.SuspendLayout()
        Me.SicoGroupBox1.SuspendLayout()
        Me.SicoGroupBox4.SuspendLayout()
        Me.pnMedio.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.pnAdicionales.SuspendLayout()
        CType(Me.GridA, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnEscandallo.SuspendLayout()
        CType(Me.GridEsc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnOpcionales.SuspendLayout()
        CType(Me.GridO, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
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
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, -5)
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
        Me.Btn_00.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Right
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
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_00.Location = New System.Drawing.Point(662, 0)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(107, 78)
        Me.Btn_00.TabIndex = 1040
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_00.Text = "Atrás"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, -5)
        Me.Btn_01.BCargando = False
        Me.Btn_01.BevelWidth = 1
        Me.Btn_01.BotonEscalarPicture = False
        Me.Btn_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_01.CambioSentidoDegradado = 0
        Me.Btn_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_01.Check_Checked = False
        Me.Btn_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_01.Check_Usar = False
        Me.Btn_01.CheckState = False
        Me.Btn_01.CheckState_Color = False
        Me.Btn_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_01.CheckState_Usar = False
        Me.Btn_01.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_01.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_01.Color_Solido = System.Drawing.SystemColors.ButtonFace
        Me.Btn_01.ColorFuente = System.Drawing.Color.Black
        Me.Btn_01.Control_Foco = Nothing
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = True
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_01.EfectoHoverDefecto = False
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 27
        Me.Btn_01.EspecialValor = "F"
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Icono = CType(resources.GetObject("Btn_01.Icono"), System.Drawing.Icon)
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 10)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_01.Location = New System.Drawing.Point(876, 0)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(107, 78)
        Me.Btn_01.TabIndex = 1041
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_01.Text = "Fabricar"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.pnDescripcion)
        Me.pnSuperior.Controls.Add(Me.Label8)
        Me.pnSuperior.Controls.Add(Me.pnEstado)
        Me.pnSuperior.Controls.Add(Me.pnPendiente)
        Me.pnSuperior.Controls.Add(Me.Label13)
        Me.pnSuperior.Controls.Add(Me.pnFabricado)
        Me.pnSuperior.Controls.Add(Me.Label11)
        Me.pnSuperior.Controls.Add(Me.pnCantidad)
        Me.pnSuperior.Controls.Add(Me.pnReferencia)
        Me.pnSuperior.Controls.Add(Me.pnFechaHora)
        Me.pnSuperior.Controls.Add(Me.pnNOrden)
        Me.pnSuperior.Controls.Add(Me.pnPara)
        Me.pnSuperior.Controls.Add(Me.Label4)
        Me.pnSuperior.Controls.Add(Me.Label3)
        Me.pnSuperior.Controls.Add(Me.Label2)
        Me.pnSuperior.Controls.Add(Me.Label1)
        Me.pnSuperior.Controls.Add(Me.Label28)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(983, 171)
        Me.pnSuperior.TabIndex = 18024
        '
        'pnDescripcion
        '
        Me.pnDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDescripcion.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDescripcion.ForeColor = System.Drawing.Color.Blue
        Me.pnDescripcion.Location = New System.Drawing.Point(116, 113)
        Me.pnDescripcion.Name = "pnDescripcion"
        Me.pnDescripcion.Size = New System.Drawing.Size(633, 51)
        Me.pnDescripcion.TabIndex = 18038
        Me.pnDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label8
        '
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(9, 113)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(108, 51)
        Me.Label8.TabIndex = 18037
        Me.Label8.Text = "Descripción"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnEstado
        '
        Me.pnEstado.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnEstado.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEstado.ForeColor = System.Drawing.Color.White
        Me.pnEstado.Location = New System.Drawing.Point(757, 9)
        Me.pnEstado.Name = "pnEstado"
        Me.pnEstado.Size = New System.Drawing.Size(214, 103)
        Me.pnEstado.TabIndex = 18030
        Me.pnEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnPendiente
        '
        Me.pnPendiente.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnPendiente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnPendiente.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnPendiente.ForeColor = System.Drawing.Color.Red
        Me.pnPendiente.Location = New System.Drawing.Point(899, 137)
        Me.pnPendiente.Name = "pnPendiente"
        Me.pnPendiente.Size = New System.Drawing.Size(72, 27)
        Me.pnPendiente.TabIndex = 15259
        Me.pnPendiente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label13
        '
        Me.Label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(899, 113)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(72, 25)
        Me.Label13.TabIndex = 15258
        Me.Label13.Text = "Pendiente"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnFabricado
        '
        Me.pnFabricado.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnFabricado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnFabricado.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnFabricado.ForeColor = System.Drawing.Color.Green
        Me.pnFabricado.Location = New System.Drawing.Point(828, 137)
        Me.pnFabricado.Name = "pnFabricado"
        Me.pnFabricado.Size = New System.Drawing.Size(72, 27)
        Me.pnFabricado.TabIndex = 15257
        Me.pnFabricado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.SystemColors.Control
        Me.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(828, 113)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(72, 25)
        Me.Label11.TabIndex = 15256
        Me.Label11.Text = "Fabricado"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnCantidad
        '
        Me.pnCantidad.BackColor = System.Drawing.SystemColors.Control
        Me.pnCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnCantidad.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnCantidad.ForeColor = System.Drawing.Color.Blue
        Me.pnCantidad.Location = New System.Drawing.Point(757, 137)
        Me.pnCantidad.Name = "pnCantidad"
        Me.pnCantidad.Size = New System.Drawing.Size(72, 27)
        Me.pnCantidad.TabIndex = 15255
        Me.pnCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnReferencia
        '
        Me.pnReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnReferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnReferencia.ForeColor = System.Drawing.Color.Blue
        Me.pnReferencia.Location = New System.Drawing.Point(116, 87)
        Me.pnReferencia.Name = "pnReferencia"
        Me.pnReferencia.Size = New System.Drawing.Size(633, 25)
        Me.pnReferencia.TabIndex = 15254
        Me.pnReferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnFechaHora
        '
        Me.pnFechaHora.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnFechaHora.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnFechaHora.ForeColor = System.Drawing.Color.Blue
        Me.pnFechaHora.Location = New System.Drawing.Point(116, 61)
        Me.pnFechaHora.Name = "pnFechaHora"
        Me.pnFechaHora.Size = New System.Drawing.Size(633, 25)
        Me.pnFechaHora.TabIndex = 15253
        Me.pnFechaHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnNOrden
        '
        Me.pnNOrden.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnNOrden.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnNOrden.ForeColor = System.Drawing.Color.Blue
        Me.pnNOrden.Location = New System.Drawing.Point(116, 35)
        Me.pnNOrden.Name = "pnNOrden"
        Me.pnNOrden.Size = New System.Drawing.Size(633, 25)
        Me.pnNOrden.TabIndex = 15252
        Me.pnNOrden.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnPara
        '
        Me.pnPara.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnPara.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnPara.ForeColor = System.Drawing.Color.Blue
        Me.pnPara.Location = New System.Drawing.Point(116, 9)
        Me.pnPara.Name = "pnPara"
        Me.pnPara.Size = New System.Drawing.Size(633, 25)
        Me.pnPara.TabIndex = 15251
        Me.pnPara.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(757, 113)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 25)
        Me.Label4.TabIndex = 15250
        Me.Label4.Text = "Cantidad"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 25)
        Me.Label3.TabIndex = 15249
        Me.Label3.Text = "Referencia"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(9, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 25)
        Me.Label2.TabIndex = 15248
        Me.Label2.Text = "Fecha - Hora"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(108, 25)
        Me.Label1.TabIndex = 15247
        Me.Label1.Text = "Nº de Orden"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label28
        '
        Me.Label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(9, 9)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(108, 25)
        Me.Label28.TabIndex = 15246
        Me.Label28.Text = "Fabricación para"
        Me.Label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.BackColor = System.Drawing.SystemColors.Control
        Me.Label37.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.Location = New System.Drawing.Point(47, 57)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(192, 12)
        Me.Label37.TabIndex = 18036
        Me.Label37.Text = "En Curso (Alguna cantidad fabricada)"
        Me.Label37.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.BackColor = System.Drawing.SystemColors.Control
        Me.Label36.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.Location = New System.Drawing.Point(47, 39)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(178, 12)
        Me.Label36.TabIndex = 18035
        Me.Label36.Text = "Fabricando (Enviada a fabricación)"
        Me.Label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.BackColor = System.Drawing.SystemColors.Control
        Me.Label34.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(48, 21)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(193, 12)
        Me.Label34.TabIndex = 18034
        Me.Label34.Text = "Preparación (Sin enviar a fabricación)"
        Me.Label34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label30
        '
        Me.Label30.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(31, 38)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(15, 15)
        Me.Label30.TabIndex = 18033
        Me.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label29
        '
        Me.Label29.BackColor = System.Drawing.Color.Green
        Me.Label29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(31, 56)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(15, 15)
        Me.Label29.TabIndex = 18032
        Me.Label29.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label23
        '
        Me.Label23.BackColor = System.Drawing.Color.Red
        Me.Label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(31, 20)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(15, 15)
        Me.Label23.TabIndex = 18031
        Me.Label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.SicoGroupBox1)
        Me.pnInferior.Controls.Add(Me.SicoGroupBox4)
        Me.pnInferior.Controls.Add(Me.Btn_00)
        Me.pnInferior.Controls.Add(Me.Btn_02)
        Me.pnInferior.Controls.Add(Me.Btn_01)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnInferior.Location = New System.Drawing.Point(0, 494)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(983, 78)
        Me.pnInferior.TabIndex = 18027
        '
        'SicoGroupBox1
        '
        Me.SicoGroupBox1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox1.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox1.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox1.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox1.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox1.Controls.Add(Me.Label36)
        Me.SicoGroupBox1.Controls.Add(Me.Label23)
        Me.SicoGroupBox1.Controls.Add(Me.Label37)
        Me.SicoGroupBox1.Controls.Add(Me.Label29)
        Me.SicoGroupBox1.Controls.Add(Me.Label30)
        Me.SicoGroupBox1.Controls.Add(Me.Label34)
        Me.SicoGroupBox1.Dock = System.Windows.Forms.DockStyle.Left
        Me.SicoGroupBox1.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox1.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox1.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox1.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox1.Location = New System.Drawing.Point(177, 0)
        Me.SicoGroupBox1.Name = "SicoGroupBox1"
        Me.SicoGroupBox1.Orden = Nothing
        Me.SicoGroupBox1.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox1.Size = New System.Drawing.Size(269, 78)
        Me.SicoGroupBox1.TabIndex = 1043
        Me.SicoGroupBox1.Tag1 = Nothing
        Me.SicoGroupBox1.Texto = "Información Estados"
        '
        'SicoGroupBox4
        '
        Me.SicoGroupBox4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox4.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox4.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox4.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox4.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox4.Controls.Add(Me.Label6)
        Me.SicoGroupBox4.Controls.Add(Me.Label5)
        Me.SicoGroupBox4.Dock = System.Windows.Forms.DockStyle.Left
        Me.SicoGroupBox4.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox4.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox4.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox4.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox4.Location = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox4.Name = "SicoGroupBox4"
        Me.SicoGroupBox4.Orden = Nothing
        Me.SicoGroupBox4.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox4.Size = New System.Drawing.Size(177, 78)
        Me.SicoGroupBox4.TabIndex = 1042
        Me.SicoGroupBox4.Tag1 = Nothing
        Me.SicoGroupBox4.Texto = "Información Stock"
        Me.SicoGroupBox4.Visible = False
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label6.ImageIndex = 1
        Me.Label6.ImageList = Me.imgStock
        Me.Label6.Location = New System.Drawing.Point(23, 43)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(128, 20)
        Me.Label6.TabIndex = 15260
        Me.Label6.Text = "Stock insuficiente"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'imgStock
        '
        Me.imgStock.ImageStream = CType(resources.GetObject("imgStock.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgStock.TransparentColor = System.Drawing.Color.Transparent
        Me.imgStock.Images.SetKeyName(0, "LuzVerde16x16.ico")
        Me.imgStock.Images.SetKeyName(1, "LuzRoja16x16.ico")
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label5.ImageIndex = 0
        Me.Label5.ImageList = Me.imgStock
        Me.Label5.Location = New System.Drawing.Point(23, 23)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(121, 20)
        Me.Label5.TabIndex = 15259
        Me.Label5.Text = "Stock disponible"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Btn_02.BCargando = False
        Me.Btn_02.BevelWidth = 1
        Me.Btn_02.BotonEscalarPicture = False
        Me.Btn_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_02.CambioSentidoDegradado = 0
        Me.Btn_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.Check_Checked = False
        Me.Btn_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_02.Check_Usar = False
        Me.Btn_02.CheckState = False
        Me.Btn_02.CheckState_Color = False
        Me.Btn_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_02.CheckState_Usar = False
        Me.Btn_02.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_02.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_02.Color_Solido = System.Drawing.SystemColors.ButtonFace
        Me.Btn_02.ColorFuente = System.Drawing.Color.Black
        Me.Btn_02.Control_Foco = Nothing
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = True
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_02.EfectoHoverDefecto = False
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 27
        Me.Btn_02.EspecialValor = "F"
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Icono = CType(resources.GetObject("Btn_02.Icono"), System.Drawing.Icon)
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_02.Location = New System.Drawing.Point(769, 0)
        Me.Btn_02.MuestraFoco = True
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(107, 78)
        Me.Btn_02.TabIndex = 1044
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_02.Text = "Finalizar Fabricación"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'pnMedio
        '
        Me.pnMedio.Controls.Add(Me.TableLayoutPanel1)
        Me.pnMedio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnMedio.Location = New System.Drawing.Point(0, 171)
        Me.pnMedio.Name = "pnMedio"
        Me.pnMedio.Size = New System.Drawing.Size(983, 323)
        Me.pnMedio.TabIndex = 18028
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Controls.Add(Me.pnAdicionales, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.pnEscandallo, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.pnOpcionales, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(983, 323)
        Me.TableLayoutPanel1.TabIndex = 18029
        '
        'pnAdicionales
        '
        Me.pnAdicionales.Ajustar_Fondo = False
        Me.pnAdicionales.Ajustar_Texto_Imagen = False
        Me.pnAdicionales.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnAdicionales.AutoCentrado = False
        Me.pnAdicionales.BCargando = False
        Me.pnAdicionales.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.pnAdicionales.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.pnAdicionales.BevelWidth = 2
        Me.pnAdicionales.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnAdicionales.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.pnAdicionales.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnAdicionales.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnAdicionales.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnAdicionales.Controls.Add(Me.GridA)
        Me.pnAdicionales.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnAdicionales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnAdicionales.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnAdicionales.Font3D_Color = System.Drawing.Color.Empty
        Me.pnAdicionales.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnAdicionales.FontCaption_Color = System.Drawing.Color.White
        Me.pnAdicionales.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnAdicionales.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnAdicionales.FormAnchoBarra = 30
        Me.pnAdicionales.FormBotonCerrar = False
        Me.pnAdicionales.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnAdicionales.GradosGiro_Texto = 0!
        Me.pnAdicionales.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnAdicionales.Location = New System.Drawing.Point(657, 3)
        Me.pnAdicionales.Multilinea = False
        Me.pnAdicionales.Name = "pnAdicionales"
        Me.pnAdicionales.Padding = New System.Windows.Forms.Padding(1, 30, 1, 1)
        Me.pnAdicionales.Personalizado = Nothing
        Me.pnAdicionales.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnAdicionales.SimilForm = True
        Me.pnAdicionales.Size = New System.Drawing.Size(323, 317)
        Me.pnAdicionales.StreechImagen = False
        Me.pnAdicionales.TabIndex = 18027
        Me.pnAdicionales.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnAdicionales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnAdicionales.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnAdicionales.Texto = ""
        Me.pnAdicionales.Texto_SimilForm = "Adicionales"
        Me.pnAdicionales.Timer_Activo = False
        Me.pnAdicionales.Timer_Tiempo = 500
        Me.pnAdicionales.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'GridA
        '
        Me.GridA.AutoResize = True
        Me.GridA.AutoSearchDelay = 2.0R
        Me.GridA.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridA.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridA.Cols = 3
        Me.GridA.ColumnInfo = "3,1,0,0,0,100,Columns:"
        Me.GridA.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridA.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridA.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridA.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridA.Location = New System.Drawing.Point(1, 30)
        Me.GridA.Name = "GridA"
        Me.GridA.NodeClosedPicture = Nothing
        Me.GridA.NodeOpenPicture = Nothing
        Me.GridA.OutlineCol = -1
        Me.GridA.Rows = 1
        Me.GridA.Size = New System.Drawing.Size(321, 286)
        Me.GridA.StyleInfo = resources.GetString("GridA.StyleInfo")
        Me.GridA.TabIndex = 1002
        Me.GridA.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnEscandallo
        '
        Me.pnEscandallo.Ajustar_Fondo = False
        Me.pnEscandallo.Ajustar_Texto_Imagen = False
        Me.pnEscandallo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnEscandallo.AutoCentrado = False
        Me.pnEscandallo.BCargando = False
        Me.pnEscandallo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.pnEscandallo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.pnEscandallo.BevelWidth = 2
        Me.pnEscandallo.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnEscandallo.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.pnEscandallo.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnEscandallo.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnEscandallo.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnEscandallo.Controls.Add(Me.GridEsc)
        Me.pnEscandallo.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnEscandallo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnEscandallo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnEscandallo.Font3D_Color = System.Drawing.Color.Empty
        Me.pnEscandallo.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEscandallo.FontCaption_Color = System.Drawing.Color.White
        Me.pnEscandallo.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnEscandallo.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnEscandallo.FormAnchoBarra = 30
        Me.pnEscandallo.FormBotonCerrar = False
        Me.pnEscandallo.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnEscandallo.GradosGiro_Texto = 0!
        Me.pnEscandallo.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnEscandallo.Location = New System.Drawing.Point(3, 3)
        Me.pnEscandallo.Multilinea = False
        Me.pnEscandallo.Name = "pnEscandallo"
        Me.pnEscandallo.Padding = New System.Windows.Forms.Padding(1, 30, 1, 1)
        Me.pnEscandallo.Personalizado = Nothing
        Me.pnEscandallo.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnEscandallo.SimilForm = True
        Me.pnEscandallo.Size = New System.Drawing.Size(321, 317)
        Me.pnEscandallo.StreechImagen = False
        Me.pnEscandallo.TabIndex = 18025
        Me.pnEscandallo.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnEscandallo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnEscandallo.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnEscandallo.Texto = ""
        Me.pnEscandallo.Texto_SimilForm = "Escandallo"
        Me.pnEscandallo.Timer_Activo = False
        Me.pnEscandallo.Timer_Tiempo = 500
        Me.pnEscandallo.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'GridEsc
        '
        Me.GridEsc.AutoResize = True
        Me.GridEsc.AutoSearchDelay = 2.0R
        Me.GridEsc.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridEsc.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridEsc.Cols = 3
        Me.GridEsc.ColumnInfo = "3,1,0,0,0,100,Columns:"
        Me.GridEsc.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridEsc.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridEsc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridEsc.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridEsc.Location = New System.Drawing.Point(1, 30)
        Me.GridEsc.Name = "GridEsc"
        Me.GridEsc.NodeClosedPicture = Nothing
        Me.GridEsc.NodeOpenPicture = Nothing
        Me.GridEsc.OutlineCol = -1
        Me.GridEsc.Rows = 1
        Me.GridEsc.Size = New System.Drawing.Size(319, 286)
        Me.GridEsc.StyleInfo = resources.GetString("GridEsc.StyleInfo")
        Me.GridEsc.TabIndex = 1001
        Me.GridEsc.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnOpcionales
        '
        Me.pnOpcionales.Ajustar_Fondo = False
        Me.pnOpcionales.Ajustar_Texto_Imagen = False
        Me.pnOpcionales.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnOpcionales.AutoCentrado = False
        Me.pnOpcionales.BCargando = False
        Me.pnOpcionales.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.pnOpcionales.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.pnOpcionales.BevelWidth = 2
        Me.pnOpcionales.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnOpcionales.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.pnOpcionales.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnOpcionales.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnOpcionales.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnOpcionales.Controls.Add(Me.GridO)
        Me.pnOpcionales.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnOpcionales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnOpcionales.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnOpcionales.Font3D_Color = System.Drawing.Color.Empty
        Me.pnOpcionales.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnOpcionales.FontCaption_Color = System.Drawing.Color.White
        Me.pnOpcionales.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnOpcionales.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnOpcionales.FormAnchoBarra = 30
        Me.pnOpcionales.FormBotonCerrar = False
        Me.pnOpcionales.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnOpcionales.GradosGiro_Texto = 0!
        Me.pnOpcionales.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnOpcionales.Location = New System.Drawing.Point(330, 3)
        Me.pnOpcionales.Multilinea = False
        Me.pnOpcionales.Name = "pnOpcionales"
        Me.pnOpcionales.Padding = New System.Windows.Forms.Padding(1, 30, 1, 1)
        Me.pnOpcionales.Personalizado = Nothing
        Me.pnOpcionales.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnOpcionales.SimilForm = True
        Me.pnOpcionales.Size = New System.Drawing.Size(321, 317)
        Me.pnOpcionales.StreechImagen = False
        Me.pnOpcionales.TabIndex = 18026
        Me.pnOpcionales.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnOpcionales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnOpcionales.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnOpcionales.Texto = ""
        Me.pnOpcionales.Texto_SimilForm = "Opcionales"
        Me.pnOpcionales.Timer_Activo = False
        Me.pnOpcionales.Timer_Tiempo = 500
        Me.pnOpcionales.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'GridO
        '
        Me.GridO.AutoResize = True
        Me.GridO.AutoSearchDelay = 2.0R
        Me.GridO.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridO.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridO.Cols = 3
        Me.GridO.ColumnInfo = "3,1,0,0,0,100,Columns:"
        Me.GridO.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridO.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridO.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridO.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridO.Location = New System.Drawing.Point(1, 30)
        Me.GridO.Name = "GridO"
        Me.GridO.NodeClosedPicture = Nothing
        Me.GridO.NodeOpenPicture = Nothing
        Me.GridO.OutlineCol = -1
        Me.GridO.Rows = 1
        Me.GridO.Size = New System.Drawing.Size(319, 286)
        Me.GridO.StyleInfo = resources.GetString("GridO.StyleInfo")
        Me.GridO.TabIndex = 1002
        Me.GridO.TreeColor = System.Drawing.Color.DarkGray
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Controls.Add(Me.pnProgreso)
        Me.Panel1.Location = New System.Drawing.Point(0, 10000)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(146, 34)
        Me.Panel1.TabIndex = 18029
        '
        'pnProgreso
        '
        Me.pnProgreso.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnProgreso.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnProgreso.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnProgreso.Location = New System.Drawing.Point(0, 0)
        Me.pnProgreso.Name = "pnProgreso"
        Me.pnProgreso.Size = New System.Drawing.Size(146, 34)
        Me.pnProgreso.TabIndex = 18018
        Me.pnProgreso.Text = "Cargando..."
        Me.pnProgreso.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmOrdenFabricacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.CancelButton = Me.Btn_00
        Me.ClientSize = New System.Drawing.Size(983, 572)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnMedio)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.pnSuperior)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Moveable = False
        Me.Name = "frmOrdenFabricacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Orden de Fabricación seleccionada"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnSuperior.ResumeLayout(False)
        Me.pnInferior.ResumeLayout(False)
        Me.SicoGroupBox1.ResumeLayout(False)
        Me.SicoGroupBox1.PerformLayout()
        Me.SicoGroupBox4.ResumeLayout(False)
        Me.pnMedio.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.pnAdicionales.ResumeLayout(False)
        CType(Me.GridA, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnEscandallo.ResumeLayout(False)
        CType(Me.GridEsc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnOpcionales.ResumeLayout(False)
        CType(Me.GridO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents pnInferior As Panel
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnMedio As Panel
    Friend WithEvents pnPendiente As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents pnFabricado As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents pnCantidad As Label
    Friend WithEvents pnReferencia As Label
    Friend WithEvents pnFechaHora As Label
    Friend WithEvents pnNOrden As Label
    Friend WithEvents pnPara As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents pnEstado As Label
    Friend WithEvents SicoGroupBox4 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Private WithEvents imgStock As ImageList
    Friend WithEvents Label37 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnProgreso As Label
    Friend WithEvents pnDescripcion As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents SicoGroupBox1 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents pnAdicionales As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GridA As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnEscandallo As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GridEsc As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnOpcionales As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GridO As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
