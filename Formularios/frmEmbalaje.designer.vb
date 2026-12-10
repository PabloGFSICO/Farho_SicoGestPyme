<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEmbalaje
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEmbalaje))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnCentral = New System.Windows.Forms.Panel()
        Me.tlAdicionales = New System.Windows.Forms.TableLayoutPanel()
        Me.lbOpcional5 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAdicional5 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbOpcional1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAdicional1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbOpcional2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAdicional2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbOpcional3 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAdicional3 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbOpcional4 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAdicional4 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnDatosCabecera = New System.Windows.Forms.Panel()
        Me.tlDatosEmisor = New System.Windows.Forms.TableLayoutPanel()
        Me.lbEmisor = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_04 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCarenado = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_01 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAluminio = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnTagAluminio = New System.Windows.Forms.Panel()
        Me.lbNTag = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbSiguiente = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnBotonera = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnTitulo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnSaltarInsertarLectura = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_06 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_05 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_07 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnCentral.SuspendLayout()
        Me.tlAdicionales.SuspendLayout()
        Me.pnDatosCabecera.SuspendLayout()
        Me.tlDatosEmisor.SuspendLayout()
        Me.pnTagAluminio.SuspendLayout()
        Me.pnBotonera.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
        Me.pnSaltarInsertarLectura.SuspendLayout()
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
        'pnCentral
        '
        Me.pnCentral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pnCentral.Controls.Add(Me.tlAdicionales)
        Me.pnCentral.Controls.Add(Me.pnDatosCabecera)
        Me.pnCentral.Controls.Add(Me.pnBotonera)
        Me.pnCentral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnCentral.Location = New System.Drawing.Point(0, 89)
        Me.pnCentral.Name = "pnCentral"
        Me.pnCentral.Size = New System.Drawing.Size(1022, 677)
        Me.pnCentral.TabIndex = 18047
        '
        'tlAdicionales
        '
        Me.tlAdicionales.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.tlAdicionales.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.tlAdicionales.ColumnCount = 2
        Me.tlAdicionales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlAdicionales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlAdicionales.Controls.Add(Me.lbOpcional5, 0, 4)
        Me.tlAdicionales.Controls.Add(Me.lbAdicional5, 0, 4)
        Me.tlAdicionales.Controls.Add(Me.lbOpcional1, 0, 0)
        Me.tlAdicionales.Controls.Add(Me.lbAdicional1, 1, 0)
        Me.tlAdicionales.Controls.Add(Me.lbOpcional2, 0, 1)
        Me.tlAdicionales.Controls.Add(Me.lbAdicional2, 1, 1)
        Me.tlAdicionales.Controls.Add(Me.lbOpcional3, 0, 2)
        Me.tlAdicionales.Controls.Add(Me.lbAdicional3, 1, 2)
        Me.tlAdicionales.Controls.Add(Me.lbOpcional4, 0, 3)
        Me.tlAdicionales.Controls.Add(Me.lbAdicional4, 1, 3)
        Me.tlAdicionales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlAdicionales.Location = New System.Drawing.Point(0, 218)
        Me.tlAdicionales.Name = "tlAdicionales"
        Me.tlAdicionales.RowCount = 5
        Me.tlAdicionales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlAdicionales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlAdicionales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlAdicionales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlAdicionales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlAdicionales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlAdicionales.Size = New System.Drawing.Size(1022, 350)
        Me.tlAdicionales.TabIndex = 4
        '
        'lbOpcional5
        '
        Me.lbOpcional5.Ajustar_Texto_Imagen = False
        Me.lbOpcional5.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbOpcional5.Aplicar_Borde3D = False
        Me.lbOpcional5.AplicarDegradado = False
        Me.lbOpcional5.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional5.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional5.BevelWidth = 1
        Me.lbOpcional5.BorderColor = System.Drawing.SystemColors.Control
        Me.lbOpcional5.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbOpcional5.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbOpcional5.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbOpcional5.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbOpcional5.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbOpcional5.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbOpcional5.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbOpcional5.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbOpcional5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbOpcional5.EspecialTecla = 0
        Me.lbOpcional5.EspecialValor = Nothing
        Me.lbOpcional5.EtiquetaEscalarPicture = False
        Me.lbOpcional5.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOpcional5.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbOpcional5.Font3D_Color = System.Drawing.Color.White
        Me.lbOpcional5.ForeColor = System.Drawing.Color.Green
        Me.lbOpcional5.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbOpcional5.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbOpcional5.HabilitaCursorAbajo = True
        Me.lbOpcional5.HabilitaCursorArriba = True
        Me.lbOpcional5.HabilitaEnter = True
        Me.lbOpcional5.HabilitaTab = False
        Me.lbOpcional5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional5.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbOpcional5.Location = New System.Drawing.Point(4, 277)
        Me.lbOpcional5.Mascara = ""
        Me.lbOpcional5.Multilinea = True
        Me.lbOpcional5.Name = "lbOpcional5"
        Me.lbOpcional5.Orden = Nothing
        Me.lbOpcional5.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbOpcional5.Size = New System.Drawing.Size(503, 72)
        Me.lbOpcional5.TabIndex = 15273
        Me.lbOpcional5.Tag1 = Nothing
        Me.lbOpcional5.TagObject = Nothing
        Me.lbOpcional5.TagObjectSize = Nothing
        Me.lbOpcional5.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbOpcional5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional5.Texto = "AAAAAAAAAA"
        Me.lbOpcional5.TextoToolTip = ""
        Me.lbOpcional5.UsarToolTip = False
        Me.lbOpcional5.VerCero = False
        '
        'lbAdicional5
        '
        Me.lbAdicional5.Ajustar_Texto_Imagen = False
        Me.lbAdicional5.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAdicional5.Aplicar_Borde3D = False
        Me.lbAdicional5.AplicarDegradado = False
        Me.lbAdicional5.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional5.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional5.BevelWidth = 1
        Me.lbAdicional5.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAdicional5.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAdicional5.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAdicional5.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAdicional5.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAdicional5.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAdicional5.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAdicional5.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAdicional5.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbAdicional5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAdicional5.EspecialTecla = 0
        Me.lbAdicional5.EspecialValor = Nothing
        Me.lbAdicional5.EtiquetaEscalarPicture = False
        Me.lbAdicional5.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAdicional5.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAdicional5.Font3D_Color = System.Drawing.Color.White
        Me.lbAdicional5.ForeColor = System.Drawing.Color.Green
        Me.lbAdicional5.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAdicional5.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAdicional5.HabilitaCursorAbajo = True
        Me.lbAdicional5.HabilitaCursorArriba = True
        Me.lbAdicional5.HabilitaEnter = True
        Me.lbAdicional5.HabilitaTab = False
        Me.lbAdicional5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional5.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAdicional5.Location = New System.Drawing.Point(514, 277)
        Me.lbAdicional5.Mascara = ""
        Me.lbAdicional5.Multilinea = True
        Me.lbAdicional5.Name = "lbAdicional5"
        Me.lbAdicional5.Orden = Nothing
        Me.lbAdicional5.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAdicional5.Size = New System.Drawing.Size(504, 72)
        Me.lbAdicional5.TabIndex = 15272
        Me.lbAdicional5.Tag1 = Nothing
        Me.lbAdicional5.TagObject = Nothing
        Me.lbAdicional5.TagObjectSize = Nothing
        Me.lbAdicional5.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAdicional5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional5.Texto = "AAAAAAAAAA"
        Me.lbAdicional5.TextoToolTip = ""
        Me.lbAdicional5.UsarToolTip = False
        Me.lbAdicional5.VerCero = False
        '
        'lbOpcional1
        '
        Me.lbOpcional1.Ajustar_Texto_Imagen = False
        Me.lbOpcional1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbOpcional1.Aplicar_Borde3D = False
        Me.lbOpcional1.AplicarDegradado = False
        Me.lbOpcional1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional1.BevelWidth = 1
        Me.lbOpcional1.BorderColor = System.Drawing.SystemColors.Control
        Me.lbOpcional1.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbOpcional1.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbOpcional1.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbOpcional1.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbOpcional1.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbOpcional1.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbOpcional1.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbOpcional1.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbOpcional1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbOpcional1.EspecialTecla = 0
        Me.lbOpcional1.EspecialValor = Nothing
        Me.lbOpcional1.EtiquetaEscalarPicture = False
        Me.lbOpcional1.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOpcional1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbOpcional1.Font3D_Color = System.Drawing.Color.White
        Me.lbOpcional1.ForeColor = System.Drawing.Color.Green
        Me.lbOpcional1.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbOpcional1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbOpcional1.HabilitaCursorAbajo = True
        Me.lbOpcional1.HabilitaCursorArriba = True
        Me.lbOpcional1.HabilitaEnter = True
        Me.lbOpcional1.HabilitaTab = False
        Me.lbOpcional1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional1.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbOpcional1.Location = New System.Drawing.Point(4, 1)
        Me.lbOpcional1.Mascara = ""
        Me.lbOpcional1.Multilinea = True
        Me.lbOpcional1.Name = "lbOpcional1"
        Me.lbOpcional1.Orden = Nothing
        Me.lbOpcional1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbOpcional1.Size = New System.Drawing.Size(503, 68)
        Me.lbOpcional1.TabIndex = 15264
        Me.lbOpcional1.Tag1 = Nothing
        Me.lbOpcional1.TagObject = Nothing
        Me.lbOpcional1.TagObjectSize = Nothing
        Me.lbOpcional1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbOpcional1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional1.Texto = "AAAAAAAAAA"
        Me.lbOpcional1.TextoToolTip = ""
        Me.lbOpcional1.UsarToolTip = False
        Me.lbOpcional1.VerCero = False
        '
        'lbAdicional1
        '
        Me.lbAdicional1.Ajustar_Texto_Imagen = False
        Me.lbAdicional1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAdicional1.Aplicar_Borde3D = False
        Me.lbAdicional1.AplicarDegradado = False
        Me.lbAdicional1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional1.BevelWidth = 1
        Me.lbAdicional1.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAdicional1.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAdicional1.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAdicional1.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAdicional1.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAdicional1.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAdicional1.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAdicional1.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAdicional1.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbAdicional1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAdicional1.EspecialTecla = 0
        Me.lbAdicional1.EspecialValor = Nothing
        Me.lbAdicional1.EtiquetaEscalarPicture = False
        Me.lbAdicional1.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAdicional1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAdicional1.Font3D_Color = System.Drawing.Color.White
        Me.lbAdicional1.ForeColor = System.Drawing.Color.Green
        Me.lbAdicional1.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAdicional1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAdicional1.HabilitaCursorAbajo = True
        Me.lbAdicional1.HabilitaCursorArriba = True
        Me.lbAdicional1.HabilitaEnter = True
        Me.lbAdicional1.HabilitaTab = False
        Me.lbAdicional1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional1.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAdicional1.Location = New System.Drawing.Point(514, 1)
        Me.lbAdicional1.Mascara = ""
        Me.lbAdicional1.Multilinea = True
        Me.lbAdicional1.Name = "lbAdicional1"
        Me.lbAdicional1.Orden = Nothing
        Me.lbAdicional1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAdicional1.Size = New System.Drawing.Size(504, 68)
        Me.lbAdicional1.TabIndex = 15265
        Me.lbAdicional1.Tag1 = Nothing
        Me.lbAdicional1.TagObject = Nothing
        Me.lbAdicional1.TagObjectSize = Nothing
        Me.lbAdicional1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAdicional1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional1.Texto = "AAAAAAAAAA"
        Me.lbAdicional1.TextoToolTip = ""
        Me.lbAdicional1.UsarToolTip = False
        Me.lbAdicional1.VerCero = False
        '
        'lbOpcional2
        '
        Me.lbOpcional2.Ajustar_Texto_Imagen = False
        Me.lbOpcional2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbOpcional2.Aplicar_Borde3D = False
        Me.lbOpcional2.AplicarDegradado = False
        Me.lbOpcional2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional2.BevelWidth = 1
        Me.lbOpcional2.BorderColor = System.Drawing.SystemColors.Control
        Me.lbOpcional2.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbOpcional2.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbOpcional2.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbOpcional2.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbOpcional2.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbOpcional2.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbOpcional2.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbOpcional2.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbOpcional2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbOpcional2.EspecialTecla = 0
        Me.lbOpcional2.EspecialValor = Nothing
        Me.lbOpcional2.EtiquetaEscalarPicture = False
        Me.lbOpcional2.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOpcional2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbOpcional2.Font3D_Color = System.Drawing.Color.White
        Me.lbOpcional2.ForeColor = System.Drawing.Color.Green
        Me.lbOpcional2.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbOpcional2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbOpcional2.HabilitaCursorAbajo = True
        Me.lbOpcional2.HabilitaCursorArriba = True
        Me.lbOpcional2.HabilitaEnter = True
        Me.lbOpcional2.HabilitaTab = False
        Me.lbOpcional2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional2.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbOpcional2.Location = New System.Drawing.Point(4, 70)
        Me.lbOpcional2.Mascara = ""
        Me.lbOpcional2.Multilinea = True
        Me.lbOpcional2.Name = "lbOpcional2"
        Me.lbOpcional2.Orden = Nothing
        Me.lbOpcional2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbOpcional2.Size = New System.Drawing.Size(503, 68)
        Me.lbOpcional2.TabIndex = 15267
        Me.lbOpcional2.Tag1 = Nothing
        Me.lbOpcional2.TagObject = Nothing
        Me.lbOpcional2.TagObjectSize = Nothing
        Me.lbOpcional2.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbOpcional2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional2.Texto = "AAAAAAAAAA"
        Me.lbOpcional2.TextoToolTip = ""
        Me.lbOpcional2.UsarToolTip = False
        Me.lbOpcional2.VerCero = False
        '
        'lbAdicional2
        '
        Me.lbAdicional2.Ajustar_Texto_Imagen = False
        Me.lbAdicional2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAdicional2.Aplicar_Borde3D = False
        Me.lbAdicional2.AplicarDegradado = False
        Me.lbAdicional2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional2.BevelWidth = 0
        Me.lbAdicional2.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAdicional2.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAdicional2.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAdicional2.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAdicional2.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAdicional2.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAdicional2.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAdicional2.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAdicional2.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbAdicional2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAdicional2.EspecialTecla = 0
        Me.lbAdicional2.EspecialValor = Nothing
        Me.lbAdicional2.EtiquetaEscalarPicture = False
        Me.lbAdicional2.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAdicional2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAdicional2.Font3D_Color = System.Drawing.Color.White
        Me.lbAdicional2.ForeColor = System.Drawing.Color.Green
        Me.lbAdicional2.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAdicional2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAdicional2.HabilitaCursorAbajo = True
        Me.lbAdicional2.HabilitaCursorArriba = True
        Me.lbAdicional2.HabilitaEnter = True
        Me.lbAdicional2.HabilitaTab = False
        Me.lbAdicional2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional2.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAdicional2.Location = New System.Drawing.Point(514, 70)
        Me.lbAdicional2.Mascara = ""
        Me.lbAdicional2.Multilinea = True
        Me.lbAdicional2.Name = "lbAdicional2"
        Me.lbAdicional2.Orden = Nothing
        Me.lbAdicional2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAdicional2.Size = New System.Drawing.Size(504, 68)
        Me.lbAdicional2.TabIndex = 15266
        Me.lbAdicional2.Tag1 = Nothing
        Me.lbAdicional2.TagObject = Nothing
        Me.lbAdicional2.TagObjectSize = Nothing
        Me.lbAdicional2.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAdicional2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional2.Texto = "AAAAAAAAAA"
        Me.lbAdicional2.TextoToolTip = ""
        Me.lbAdicional2.UsarToolTip = False
        Me.lbAdicional2.VerCero = False
        '
        'lbOpcional3
        '
        Me.lbOpcional3.Ajustar_Texto_Imagen = False
        Me.lbOpcional3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbOpcional3.Aplicar_Borde3D = False
        Me.lbOpcional3.AplicarDegradado = False
        Me.lbOpcional3.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional3.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional3.BevelWidth = 1
        Me.lbOpcional3.BorderColor = System.Drawing.SystemColors.Control
        Me.lbOpcional3.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbOpcional3.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbOpcional3.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbOpcional3.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbOpcional3.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbOpcional3.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbOpcional3.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbOpcional3.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbOpcional3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbOpcional3.EspecialTecla = 0
        Me.lbOpcional3.EspecialValor = Nothing
        Me.lbOpcional3.EtiquetaEscalarPicture = False
        Me.lbOpcional3.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOpcional3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbOpcional3.Font3D_Color = System.Drawing.Color.White
        Me.lbOpcional3.ForeColor = System.Drawing.Color.Green
        Me.lbOpcional3.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbOpcional3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbOpcional3.HabilitaCursorAbajo = True
        Me.lbOpcional3.HabilitaCursorArriba = True
        Me.lbOpcional3.HabilitaEnter = True
        Me.lbOpcional3.HabilitaTab = False
        Me.lbOpcional3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional3.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbOpcional3.Location = New System.Drawing.Point(4, 139)
        Me.lbOpcional3.Mascara = ""
        Me.lbOpcional3.Multilinea = True
        Me.lbOpcional3.Name = "lbOpcional3"
        Me.lbOpcional3.Orden = Nothing
        Me.lbOpcional3.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbOpcional3.Size = New System.Drawing.Size(503, 68)
        Me.lbOpcional3.TabIndex = 15268
        Me.lbOpcional3.Tag1 = Nothing
        Me.lbOpcional3.TagObject = Nothing
        Me.lbOpcional3.TagObjectSize = Nothing
        Me.lbOpcional3.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbOpcional3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional3.Texto = "AAAAAAAAAA"
        Me.lbOpcional3.TextoToolTip = ""
        Me.lbOpcional3.UsarToolTip = False
        Me.lbOpcional3.VerCero = False
        '
        'lbAdicional3
        '
        Me.lbAdicional3.Ajustar_Texto_Imagen = False
        Me.lbAdicional3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAdicional3.Aplicar_Borde3D = False
        Me.lbAdicional3.AplicarDegradado = False
        Me.lbAdicional3.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional3.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional3.BevelWidth = 1
        Me.lbAdicional3.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAdicional3.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAdicional3.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAdicional3.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAdicional3.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAdicional3.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAdicional3.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAdicional3.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAdicional3.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbAdicional3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAdicional3.EspecialTecla = 0
        Me.lbAdicional3.EspecialValor = Nothing
        Me.lbAdicional3.EtiquetaEscalarPicture = False
        Me.lbAdicional3.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAdicional3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAdicional3.Font3D_Color = System.Drawing.Color.White
        Me.lbAdicional3.ForeColor = System.Drawing.Color.Green
        Me.lbAdicional3.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAdicional3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAdicional3.HabilitaCursorAbajo = True
        Me.lbAdicional3.HabilitaCursorArriba = True
        Me.lbAdicional3.HabilitaEnter = True
        Me.lbAdicional3.HabilitaTab = False
        Me.lbAdicional3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional3.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAdicional3.Location = New System.Drawing.Point(514, 139)
        Me.lbAdicional3.Mascara = ""
        Me.lbAdicional3.Multilinea = True
        Me.lbAdicional3.Name = "lbAdicional3"
        Me.lbAdicional3.Orden = Nothing
        Me.lbAdicional3.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAdicional3.Size = New System.Drawing.Size(504, 68)
        Me.lbAdicional3.TabIndex = 15269
        Me.lbAdicional3.Tag1 = Nothing
        Me.lbAdicional3.TagObject = Nothing
        Me.lbAdicional3.TagObjectSize = Nothing
        Me.lbAdicional3.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAdicional3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional3.Texto = "AAAAAAAAAA"
        Me.lbAdicional3.TextoToolTip = ""
        Me.lbAdicional3.UsarToolTip = False
        Me.lbAdicional3.VerCero = False
        '
        'lbOpcional4
        '
        Me.lbOpcional4.Ajustar_Texto_Imagen = False
        Me.lbOpcional4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbOpcional4.Aplicar_Borde3D = False
        Me.lbOpcional4.AplicarDegradado = False
        Me.lbOpcional4.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional4.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbOpcional4.BevelWidth = 0
        Me.lbOpcional4.BorderColor = System.Drawing.Color.Red
        Me.lbOpcional4.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbOpcional4.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbOpcional4.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbOpcional4.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbOpcional4.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbOpcional4.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbOpcional4.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbOpcional4.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbOpcional4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbOpcional4.EspecialTecla = 0
        Me.lbOpcional4.EspecialValor = Nothing
        Me.lbOpcional4.EtiquetaEscalarPicture = False
        Me.lbOpcional4.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOpcional4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbOpcional4.Font3D_Color = System.Drawing.Color.White
        Me.lbOpcional4.ForeColor = System.Drawing.Color.Green
        Me.lbOpcional4.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbOpcional4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbOpcional4.HabilitaCursorAbajo = True
        Me.lbOpcional4.HabilitaCursorArriba = True
        Me.lbOpcional4.HabilitaEnter = True
        Me.lbOpcional4.HabilitaTab = False
        Me.lbOpcional4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional4.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbOpcional4.Location = New System.Drawing.Point(4, 208)
        Me.lbOpcional4.Mascara = ""
        Me.lbOpcional4.Multilinea = True
        Me.lbOpcional4.Name = "lbOpcional4"
        Me.lbOpcional4.Orden = Nothing
        Me.lbOpcional4.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbOpcional4.Size = New System.Drawing.Size(503, 68)
        Me.lbOpcional4.TabIndex = 15270
        Me.lbOpcional4.Tag1 = Nothing
        Me.lbOpcional4.TagObject = Nothing
        Me.lbOpcional4.TagObjectSize = Nothing
        Me.lbOpcional4.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbOpcional4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbOpcional4.Texto = "AAAAAAAAAA"
        Me.lbOpcional4.TextoToolTip = ""
        Me.lbOpcional4.UsarToolTip = False
        Me.lbOpcional4.VerCero = False
        '
        'lbAdicional4
        '
        Me.lbAdicional4.Ajustar_Texto_Imagen = False
        Me.lbAdicional4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAdicional4.Aplicar_Borde3D = False
        Me.lbAdicional4.AplicarDegradado = False
        Me.lbAdicional4.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional4.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAdicional4.BevelWidth = 1
        Me.lbAdicional4.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAdicional4.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAdicional4.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAdicional4.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAdicional4.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAdicional4.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAdicional4.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAdicional4.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAdicional4.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbAdicional4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAdicional4.EspecialTecla = 0
        Me.lbAdicional4.EspecialValor = Nothing
        Me.lbAdicional4.EtiquetaEscalarPicture = False
        Me.lbAdicional4.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAdicional4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAdicional4.Font3D_Color = System.Drawing.Color.White
        Me.lbAdicional4.ForeColor = System.Drawing.Color.Green
        Me.lbAdicional4.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAdicional4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAdicional4.HabilitaCursorAbajo = True
        Me.lbAdicional4.HabilitaCursorArriba = True
        Me.lbAdicional4.HabilitaEnter = True
        Me.lbAdicional4.HabilitaTab = False
        Me.lbAdicional4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional4.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAdicional4.Location = New System.Drawing.Point(514, 208)
        Me.lbAdicional4.Mascara = ""
        Me.lbAdicional4.Multilinea = True
        Me.lbAdicional4.Name = "lbAdicional4"
        Me.lbAdicional4.Orden = Nothing
        Me.lbAdicional4.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAdicional4.Size = New System.Drawing.Size(504, 68)
        Me.lbAdicional4.TabIndex = 15271
        Me.lbAdicional4.Tag1 = Nothing
        Me.lbAdicional4.TagObject = Nothing
        Me.lbAdicional4.TagObjectSize = Nothing
        Me.lbAdicional4.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAdicional4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAdicional4.Texto = "AAAAAAAAAA"
        Me.lbAdicional4.TextoToolTip = ""
        Me.lbAdicional4.UsarToolTip = False
        Me.lbAdicional4.VerCero = False
        '
        'pnDatosCabecera
        '
        Me.pnDatosCabecera.Controls.Add(Me.tlDatosEmisor)
        Me.pnDatosCabecera.Controls.Add(Me.pnTagAluminio)
        Me.pnDatosCabecera.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnDatosCabecera.Location = New System.Drawing.Point(0, 0)
        Me.pnDatosCabecera.Name = "pnDatosCabecera"
        Me.pnDatosCabecera.Size = New System.Drawing.Size(1022, 218)
        Me.pnDatosCabecera.TabIndex = 5
        '
        'tlDatosEmisor
        '
        Me.tlDatosEmisor.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.tlDatosEmisor.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.tlDatosEmisor.ColumnCount = 2
        Me.tlDatosEmisor.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlDatosEmisor.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75.0!))
        Me.tlDatosEmisor.Controls.Add(Me.lbEmisor, 1, 0)
        Me.tlDatosEmisor.Controls.Add(Me.lbCol1_04, 0, 0)
        Me.tlDatosEmisor.Controls.Add(Me.lbCarenado, 1, 1)
        Me.tlDatosEmisor.Controls.Add(Me.lbCol1_01, 0, 1)
        Me.tlDatosEmisor.Controls.Add(Me.SicoLabel1, 0, 2)
        Me.tlDatosEmisor.Controls.Add(Me.lbAluminio, 1, 2)
        Me.tlDatosEmisor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlDatosEmisor.Location = New System.Drawing.Point(248, 0)
        Me.tlDatosEmisor.Name = "tlDatosEmisor"
        Me.tlDatosEmisor.RowCount = 3
        Me.tlDatosEmisor.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlDatosEmisor.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlDatosEmisor.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlDatosEmisor.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlDatosEmisor.Size = New System.Drawing.Size(774, 218)
        Me.tlDatosEmisor.TabIndex = 2
        '
        'lbEmisor
        '
        Me.lbEmisor.Ajustar_Texto_Imagen = False
        Me.lbEmisor.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbEmisor.Aplicar_Borde3D = False
        Me.lbEmisor.AplicarDegradado = False
        Me.lbEmisor.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbEmisor.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbEmisor.BevelWidth = 1
        Me.lbEmisor.BorderColor = System.Drawing.SystemColors.Control
        Me.lbEmisor.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbEmisor.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbEmisor.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbEmisor.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbEmisor.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbEmisor.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbEmisor.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbEmisor.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbEmisor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbEmisor.EspecialTecla = 0
        Me.lbEmisor.EspecialValor = Nothing
        Me.lbEmisor.EtiquetaEscalarPicture = False
        Me.lbEmisor.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEmisor.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbEmisor.Font3D_Color = System.Drawing.Color.White
        Me.lbEmisor.ForeColor = System.Drawing.Color.Gray
        Me.lbEmisor.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbEmisor.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbEmisor.HabilitaCursorAbajo = True
        Me.lbEmisor.HabilitaCursorArriba = True
        Me.lbEmisor.HabilitaEnter = True
        Me.lbEmisor.HabilitaTab = False
        Me.lbEmisor.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbEmisor.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbEmisor.Location = New System.Drawing.Point(197, 1)
        Me.lbEmisor.Mascara = ""
        Me.lbEmisor.Multilinea = True
        Me.lbEmisor.Name = "lbEmisor"
        Me.lbEmisor.Orden = Nothing
        Me.lbEmisor.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbEmisor.Size = New System.Drawing.Size(573, 71)
        Me.lbEmisor.TabIndex = 15263
        Me.lbEmisor.Tag1 = Nothing
        Me.lbEmisor.TagObject = Nothing
        Me.lbEmisor.TagObjectSize = Nothing
        Me.lbEmisor.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbEmisor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbEmisor.Texto = "ESPERANDO LECTURA..."
        Me.lbEmisor.TextoToolTip = ""
        Me.lbEmisor.UsarToolTip = False
        Me.lbEmisor.VerCero = False
        '
        'lbCol1_04
        '
        Me.lbCol1_04.Ajustar_Texto_Imagen = False
        Me.lbCol1_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCol1_04.Aplicar_Borde3D = False
        Me.lbCol1_04.AplicarDegradado = False
        Me.lbCol1_04.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_04.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_04.BevelWidth = 0
        Me.lbCol1_04.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCol1_04.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCol1_04.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCol1_04.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCol1_04.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCol1_04.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCol1_04.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCol1_04.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCol1_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbCol1_04.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCol1_04.EspecialTecla = 0
        Me.lbCol1_04.EspecialValor = Nothing
        Me.lbCol1_04.EtiquetaEscalarPicture = False
        Me.lbCol1_04.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCol1_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCol1_04.Font3D_Color = System.Drawing.Color.White
        Me.lbCol1_04.ForeColor = System.Drawing.Color.Black
        Me.lbCol1_04.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCol1_04.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCol1_04.HabilitaCursorAbajo = True
        Me.lbCol1_04.HabilitaCursorArriba = True
        Me.lbCol1_04.HabilitaEnter = True
        Me.lbCol1_04.HabilitaTab = False
        Me.lbCol1_04.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCol1_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCol1_04.Location = New System.Drawing.Point(4, 1)
        Me.lbCol1_04.Mascara = ""
        Me.lbCol1_04.Multilinea = True
        Me.lbCol1_04.Name = "lbCol1_04"
        Me.lbCol1_04.Orden = Nothing
        Me.lbCol1_04.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_04.Size = New System.Drawing.Size(186, 71)
        Me.lbCol1_04.TabIndex = 15262
        Me.lbCol1_04.Tag1 = Nothing
        Me.lbCol1_04.TagObject = Nothing
        Me.lbCol1_04.TagObjectSize = Nothing
        Me.lbCol1_04.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_04.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_04.Texto = "EMISOR"
        Me.lbCol1_04.TextoToolTip = ""
        Me.lbCol1_04.UsarToolTip = False
        Me.lbCol1_04.VerCero = False
        '
        'lbCarenado
        '
        Me.lbCarenado.Ajustar_Texto_Imagen = False
        Me.lbCarenado.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCarenado.Aplicar_Borde3D = False
        Me.lbCarenado.AplicarDegradado = False
        Me.lbCarenado.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCarenado.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCarenado.BevelWidth = 1
        Me.lbCarenado.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCarenado.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCarenado.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCarenado.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCarenado.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCarenado.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCarenado.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCarenado.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCarenado.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbCarenado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCarenado.EspecialTecla = 0
        Me.lbCarenado.EspecialValor = Nothing
        Me.lbCarenado.EtiquetaEscalarPicture = False
        Me.lbCarenado.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCarenado.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCarenado.Font3D_Color = System.Drawing.Color.White
        Me.lbCarenado.ForeColor = System.Drawing.Color.Gray
        Me.lbCarenado.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCarenado.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCarenado.HabilitaCursorAbajo = True
        Me.lbCarenado.HabilitaCursorArriba = True
        Me.lbCarenado.HabilitaEnter = True
        Me.lbCarenado.HabilitaTab = False
        Me.lbCarenado.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCarenado.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCarenado.Location = New System.Drawing.Point(197, 73)
        Me.lbCarenado.Mascara = ""
        Me.lbCarenado.Multilinea = True
        Me.lbCarenado.Name = "lbCarenado"
        Me.lbCarenado.Orden = Nothing
        Me.lbCarenado.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCarenado.Size = New System.Drawing.Size(573, 71)
        Me.lbCarenado.TabIndex = 15265
        Me.lbCarenado.Tag1 = Nothing
        Me.lbCarenado.TagObject = Nothing
        Me.lbCarenado.TagObjectSize = Nothing
        Me.lbCarenado.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCarenado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCarenado.Texto = "ESPERANDO LECTURA..."
        Me.lbCarenado.TextoToolTip = ""
        Me.lbCarenado.UsarToolTip = False
        Me.lbCarenado.VerCero = False
        '
        'lbCol1_01
        '
        Me.lbCol1_01.Ajustar_Texto_Imagen = False
        Me.lbCol1_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCol1_01.Aplicar_Borde3D = False
        Me.lbCol1_01.AplicarDegradado = False
        Me.lbCol1_01.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_01.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_01.BevelWidth = 1
        Me.lbCol1_01.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCol1_01.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCol1_01.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCol1_01.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCol1_01.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCol1_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCol1_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCol1_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCol1_01.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbCol1_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCol1_01.EspecialTecla = 0
        Me.lbCol1_01.EspecialValor = Nothing
        Me.lbCol1_01.EtiquetaEscalarPicture = False
        Me.lbCol1_01.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCol1_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCol1_01.Font3D_Color = System.Drawing.Color.White
        Me.lbCol1_01.ForeColor = System.Drawing.Color.Black
        Me.lbCol1_01.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCol1_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCol1_01.HabilitaCursorAbajo = True
        Me.lbCol1_01.HabilitaCursorArriba = True
        Me.lbCol1_01.HabilitaEnter = True
        Me.lbCol1_01.HabilitaTab = False
        Me.lbCol1_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCol1_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCol1_01.Location = New System.Drawing.Point(4, 73)
        Me.lbCol1_01.Mascara = ""
        Me.lbCol1_01.Multilinea = True
        Me.lbCol1_01.Name = "lbCol1_01"
        Me.lbCol1_01.Orden = Nothing
        Me.lbCol1_01.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_01.Size = New System.Drawing.Size(186, 71)
        Me.lbCol1_01.TabIndex = 15259
        Me.lbCol1_01.Tag1 = Nothing
        Me.lbCol1_01.TagObject = Nothing
        Me.lbCol1_01.TagObjectSize = Nothing
        Me.lbCol1_01.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_01.Texto = "CARENADO"
        Me.lbCol1_01.TextoToolTip = ""
        Me.lbCol1_01.UsarToolTip = False
        Me.lbCol1_01.VerCero = False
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
        Me.SicoLabel1.BorderColor = System.Drawing.Color.Silver
        Me.SicoLabel1.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel1.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel1.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel1.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SicoLabel1.EspecialTecla = 0
        Me.SicoLabel1.EspecialValor = Nothing
        Me.SicoLabel1.EtiquetaEscalarPicture = False
        Me.SicoLabel1.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel1.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel1.ForeColor = System.Drawing.Color.Black
        Me.SicoLabel1.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel1.HabilitaCursorAbajo = True
        Me.SicoLabel1.HabilitaCursorArriba = True
        Me.SicoLabel1.HabilitaEnter = True
        Me.SicoLabel1.HabilitaTab = False
        Me.SicoLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoLabel1.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Location = New System.Drawing.Point(4, 145)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = True
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Size = New System.Drawing.Size(186, 72)
        Me.SicoLabel1.TabIndex = 15271
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
        Me.SicoLabel1.TagObjectSize = Nothing
        Me.SicoLabel1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoLabel1.Texto = "ALUMINIO"
        Me.SicoLabel1.TextoToolTip = ""
        Me.SicoLabel1.UsarToolTip = False
        Me.SicoLabel1.VerCero = False
        '
        'lbAluminio
        '
        Me.lbAluminio.Ajustar_Texto_Imagen = False
        Me.lbAluminio.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAluminio.Aplicar_Borde3D = False
        Me.lbAluminio.AplicarDegradado = False
        Me.lbAluminio.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAluminio.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAluminio.BevelWidth = 1
        Me.lbAluminio.BorderColor = System.Drawing.Color.Silver
        Me.lbAluminio.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAluminio.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAluminio.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAluminio.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAluminio.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAluminio.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAluminio.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAluminio.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbAluminio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAluminio.EspecialTecla = 0
        Me.lbAluminio.EspecialValor = Nothing
        Me.lbAluminio.EtiquetaEscalarPicture = False
        Me.lbAluminio.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAluminio.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAluminio.Font3D_Color = System.Drawing.Color.White
        Me.lbAluminio.ForeColor = System.Drawing.Color.Gray
        Me.lbAluminio.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAluminio.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAluminio.HabilitaCursorAbajo = True
        Me.lbAluminio.HabilitaCursorArriba = True
        Me.lbAluminio.HabilitaEnter = True
        Me.lbAluminio.HabilitaTab = False
        Me.lbAluminio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAluminio.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAluminio.Location = New System.Drawing.Point(197, 145)
        Me.lbAluminio.Mascara = ""
        Me.lbAluminio.Multilinea = True
        Me.lbAluminio.Name = "lbAluminio"
        Me.lbAluminio.Orden = Nothing
        Me.lbAluminio.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAluminio.Size = New System.Drawing.Size(573, 72)
        Me.lbAluminio.TabIndex = 15266
        Me.lbAluminio.Tag1 = Nothing
        Me.lbAluminio.TagObject = Nothing
        Me.lbAluminio.TagObjectSize = Nothing
        Me.lbAluminio.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAluminio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAluminio.Texto = "ESPERANDO LECTURA..."
        Me.lbAluminio.TextoToolTip = ""
        Me.lbAluminio.UsarToolTip = False
        Me.lbAluminio.VerCero = False
        '
        'pnTagAluminio
        '
        Me.pnTagAluminio.Controls.Add(Me.lbNTag)
        Me.pnTagAluminio.Controls.Add(Me.lbSiguiente)
        Me.pnTagAluminio.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnTagAluminio.Location = New System.Drawing.Point(0, 0)
        Me.pnTagAluminio.Name = "pnTagAluminio"
        Me.pnTagAluminio.Size = New System.Drawing.Size(248, 218)
        Me.pnTagAluminio.TabIndex = 0
        '
        'lbNTag
        '
        Me.lbNTag.Ajustar_Texto_Imagen = False
        Me.lbNTag.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbNTag.Aplicar_Borde3D = False
        Me.lbNTag.AplicarDegradado = False
        Me.lbNTag.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNTag.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNTag.BevelWidth = 1
        Me.lbNTag.BorderColor = System.Drawing.Color.Silver
        Me.lbNTag.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNTag.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNTag.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNTag.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNTag.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbNTag.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbNTag.EspecialTecla = 0
        Me.lbNTag.EspecialValor = Nothing
        Me.lbNTag.EtiquetaEscalarPicture = False
        Me.lbNTag.Font = New System.Drawing.Font("Verdana", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNTag.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNTag.Font3D_Color = System.Drawing.Color.White
        Me.lbNTag.ForeColor = System.Drawing.Color.Blue
        Me.lbNTag.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNTag.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNTag.HabilitaCursorAbajo = True
        Me.lbNTag.HabilitaCursorArriba = True
        Me.lbNTag.HabilitaEnter = True
        Me.lbNTag.HabilitaTab = False
        Me.lbNTag.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbNTag.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbNTag.Location = New System.Drawing.Point(0, 72)
        Me.lbNTag.Mascara = ""
        Me.lbNTag.Multilinea = True
        Me.lbNTag.Name = "lbNTag"
        Me.lbNTag.Orden = Nothing
        Me.lbNTag.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNTag.Size = New System.Drawing.Size(248, 146)
        Me.lbNTag.TabIndex = 15273
        Me.lbNTag.Tag1 = Nothing
        Me.lbNTag.TagObject = Nothing
        Me.lbNTag.TagObjectSize = Nothing
        Me.lbNTag.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbNTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbNTag.Texto = "256"
        Me.lbNTag.TextoToolTip = ""
        Me.lbNTag.UsarToolTip = False
        Me.lbNTag.VerCero = False
        '
        'lbSiguiente
        '
        Me.lbSiguiente.Ajustar_Texto_Imagen = False
        Me.lbSiguiente.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbSiguiente.Aplicar_Borde3D = False
        Me.lbSiguiente.AplicarDegradado = False
        Me.lbSiguiente.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbSiguiente.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbSiguiente.BevelWidth = 1
        Me.lbSiguiente.BorderColor = System.Drawing.Color.Yellow
        Me.lbSiguiente.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbSiguiente.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbSiguiente.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbSiguiente.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbSiguiente.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbSiguiente.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbSiguiente.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbSiguiente.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbSiguiente.Dock = System.Windows.Forms.DockStyle.Top
        Me.lbSiguiente.EspecialTecla = 0
        Me.lbSiguiente.EspecialValor = Nothing
        Me.lbSiguiente.EtiquetaEscalarPicture = False
        Me.lbSiguiente.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSiguiente.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbSiguiente.Font3D_Color = System.Drawing.Color.White
        Me.lbSiguiente.ForeColor = System.Drawing.Color.Blue
        Me.lbSiguiente.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbSiguiente.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbSiguiente.HabilitaCursorAbajo = True
        Me.lbSiguiente.HabilitaCursorArriba = True
        Me.lbSiguiente.HabilitaEnter = True
        Me.lbSiguiente.HabilitaTab = False
        Me.lbSiguiente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbSiguiente.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbSiguiente.Location = New System.Drawing.Point(0, 0)
        Me.lbSiguiente.Mascara = ""
        Me.lbSiguiente.Multilinea = True
        Me.lbSiguiente.Name = "lbSiguiente"
        Me.lbSiguiente.Orden = Nothing
        Me.lbSiguiente.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbSiguiente.Size = New System.Drawing.Size(248, 72)
        Me.lbSiguiente.TabIndex = 15272
        Me.lbSiguiente.Tag1 = Nothing
        Me.lbSiguiente.TagObject = Nothing
        Me.lbSiguiente.TagObjectSize = Nothing
        Me.lbSiguiente.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbSiguiente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbSiguiente.Texto = "(Siguiente: 0000)"
        Me.lbSiguiente.TextoToolTip = ""
        Me.lbSiguiente.UsarToolTip = False
        Me.lbSiguiente.VerCero = False
        '
        'pnBotonera
        '
        Me.pnBotonera.BackColor = System.Drawing.SystemColors.Control
        Me.pnBotonera.ColumnCount = 4
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnBotonera.Controls.Add(Me.Btn_04, 0, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_02, 0, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_00, 0, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_01, 3, 0)
        Me.pnBotonera.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnBotonera.Location = New System.Drawing.Point(0, 568)
        Me.pnBotonera.Name = "pnBotonera"
        Me.pnBotonera.RowCount = 1
        Me.pnBotonera.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnBotonera.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 109.0!))
        Me.pnBotonera.Size = New System.Drawing.Size(1022, 109)
        Me.pnBotonera.TabIndex = 3
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
        Me.Btn_04.BCargando = False
        Me.Btn_04.BevelWidth = 1
        Me.Btn_04.BotonEscalarPicture = False
        Me.Btn_04.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_04.CambioSentidoDegradado = 0
        Me.Btn_04.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_04.Check_Checked = False
        Me.Btn_04.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_04.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_04.Check_Usar = False
        Me.Btn_04.CheckState = False
        Me.Btn_04.CheckState_Color = False
        Me.Btn_04.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_04.CheckState_Usar = False
        Me.Btn_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_04.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_04.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_04.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_04.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_04.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_04.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_04.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_04.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_04.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_04.ColorFuente = System.Drawing.SystemColors.Highlight
        Me.Btn_04.Control_Foco = Nothing
        Me.Btn_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_04.Dibujar_Efecto_Hover = False
        Me.Btn_04.Dibujar_Efecto_Presionado = True
        Me.Btn_04.DibujarBorde = True
        Me.Btn_04.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_04.EfectoHoverDefecto = True
        Me.Btn_04.EfectoPresionadoDefecto = True
        Me.Btn_04.EspecialTecla = 0
        Me.Btn_04.EspecialValor = Nothing
        Me.Btn_04.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_04.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.HabilitaCursorAbajo = True
        Me.Btn_04.HabilitaCursorArriba = True
        Me.Btn_04.HabilitaEnter = True
        Me.Btn_04.HabilitaTab = True
        Me.Btn_04.Image = CType(resources.GetObject("Btn_04.Image"), System.Drawing.Image)
        Me.Btn_04.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 10)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_04.Location = New System.Drawing.Point(513, 3)
        Me.Btn_04.MuestraFoco = False
        Me.Btn_04.Multilinea = True
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(249, 103)
        Me.Btn_04.TabIndex = 11
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_04.Text = "SALTAR / INSERTAR LECTURA"
        Me.Btn_04.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_04.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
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
        Me.Btn_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_02.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_02.ColorFuente = System.Drawing.Color.Red
        Me.Btn_02.Control_Foco = Nothing
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = False
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_02.EfectoHoverDefecto = True
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 10)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_02.Location = New System.Drawing.Point(258, 3)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(249, 103)
        Me.Btn_02.TabIndex = 10
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_02.Text = "RECHAZAR"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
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
        Me.Btn_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_00.ColorFuente = System.Drawing.SystemColors.Highlight
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = False
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_00.EfectoHoverDefecto = True
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 10)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_00.Location = New System.Drawing.Point(3, 3)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(249, 103)
        Me.Btn_00.TabIndex = 8
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_00.Text = "LIMPIAR / ATRÁS"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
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
        Me.Btn_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_01.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_01.ColorFuente = System.Drawing.Color.Green
        Me.Btn_01.Control_Foco = Nothing
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = False
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_01.EfectoHoverDefecto = True
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 10)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(768, 3)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(251, 103)
        Me.Btn_01.TabIndex = 9
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_01.Text = "FINALIZAR EMBALAJE"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'pnTitulo
        '
        Me.pnTitulo.Ajustar_Texto_Imagen = False
        Me.pnTitulo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnTitulo.Aplicar_Borde3D = False
        Me.pnTitulo.AplicarDegradado = False
        Me.pnTitulo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnTitulo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.pnTitulo.BevelWidth = 1
        Me.pnTitulo.BorderColor = System.Drawing.SystemColors.Control
        Me.pnTitulo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.pnTitulo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.pnTitulo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.pnTitulo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.pnTitulo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.pnTitulo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.pnTitulo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.pnTitulo.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnTitulo.EspecialTecla = 0
        Me.pnTitulo.EspecialValor = Nothing
        Me.pnTitulo.EtiquetaEscalarPicture = False
        Me.pnTitulo.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTitulo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnTitulo.Font3D_Color = System.Drawing.Color.White
        Me.pnTitulo.ForeColor = System.Drawing.Color.White
        Me.pnTitulo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.pnTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.pnTitulo.HabilitaCursorAbajo = True
        Me.pnTitulo.HabilitaCursorArriba = True
        Me.pnTitulo.HabilitaEnter = True
        Me.pnTitulo.HabilitaTab = False
        Me.pnTitulo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnTitulo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.pnTitulo.Location = New System.Drawing.Point(0, 0)
        Me.pnTitulo.Mascara = ""
        Me.pnTitulo.Multilinea = True
        Me.pnTitulo.Name = "pnTitulo"
        Me.pnTitulo.Orden = Nothing
        Me.pnTitulo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.pnTitulo.Size = New System.Drawing.Size(786, 89)
        Me.pnTitulo.TabIndex = 15264
        Me.pnTitulo.Tag1 = Nothing
        Me.pnTitulo.TagObject = Nothing
        Me.pnTitulo.TagObjectSize = Nothing
        Me.pnTitulo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.pnTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.pnTitulo.Texto = "EMBALAJE"
        Me.pnTitulo.TextoToolTip = ""
        Me.pnTitulo.UsarToolTip = False
        Me.pnTitulo.VerCero = False
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.pnTitulo)
        Me.pnSuperior.Controls.Add(Me.Btn_03)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(1022, 89)
        Me.pnSuperior.TabIndex = 18048
        '
        'Btn_03
        '
        Me.Btn_03.Ajustar_Texto_Imagen = False
        Me.Btn_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, -10)
        Me.Btn_03.BCargando = False
        Me.Btn_03.BevelWidth = 0
        Me.Btn_03.BotonEscalarPicture = False
        Me.Btn_03.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_03.CambioSentidoDegradado = 0
        Me.Btn_03.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_03.Check_Checked = False
        Me.Btn_03.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_03.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_03.Check_Usar = False
        Me.Btn_03.CheckState = False
        Me.Btn_03.CheckState_Color = False
        Me.Btn_03.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_03.CheckState_Usar = False
        Me.Btn_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_03.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_03.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_03.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btn_03.ColorFuente = System.Drawing.Color.Yellow
        Me.Btn_03.Control_Foco = Nothing
        Me.Btn_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Dibujar_Efecto_Hover = False
        Me.Btn_03.Dibujar_Efecto_Presionado = True
        Me.Btn_03.DibujarBorde = True
        Me.Btn_03.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_03.EfectoHoverDefecto = True
        Me.Btn_03.EfectoPresionadoDefecto = False
        Me.Btn_03.EspecialTecla = 0
        Me.Btn_03.EspecialValor = Nothing
        Me.Btn_03.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_03.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.HabilitaCursorAbajo = True
        Me.Btn_03.HabilitaCursorArriba = True
        Me.Btn_03.HabilitaEnter = True
        Me.Btn_03.HabilitaTab = True
        Me.Btn_03.Image = CType(resources.GetObject("Btn_03.Image"), System.Drawing.Image)
        Me.Btn_03.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Btn_03.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_03.Location = New System.Drawing.Point(786, 0)
        Me.Btn_03.MuestraFoco = False
        Me.Btn_03.Multilinea = True
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(236, 89)
        Me.Btn_03.TabIndex = 15265
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_03.Text = "Lecturas ignoradas"
        Me.Btn_03.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_03.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        Me.Btn_03.Visible = False
        '
        'pnSaltarInsertarLectura
        '
        Me.pnSaltarInsertarLectura.BackColor = System.Drawing.SystemColors.Control
        Me.pnSaltarInsertarLectura.ColumnCount = 1
        Me.pnSaltarInsertarLectura.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnSaltarInsertarLectura.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.pnSaltarInsertarLectura.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.pnSaltarInsertarLectura.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.pnSaltarInsertarLectura.Controls.Add(Me.Btn_06, 0, 1)
        Me.pnSaltarInsertarLectura.Controls.Add(Me.Btn_05, 0, 2)
        Me.pnSaltarInsertarLectura.Controls.Add(Me.Btn_07, 0, 0)
        Me.pnSaltarInsertarLectura.Location = New System.Drawing.Point(0, 0)
        Me.pnSaltarInsertarLectura.Name = "pnSaltarInsertarLectura"
        Me.pnSaltarInsertarLectura.RowCount = 3
        Me.pnSaltarInsertarLectura.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnSaltarInsertarLectura.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnSaltarInsertarLectura.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnSaltarInsertarLectura.Size = New System.Drawing.Size(1022, 63)
        Me.pnSaltarInsertarLectura.TabIndex = 12
        '
        'Btn_06
        '
        Me.Btn_06.Ajustar_Texto_Imagen = False
        Me.Btn_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 25)
        Me.Btn_06.BCargando = False
        Me.Btn_06.BevelWidth = 1
        Me.Btn_06.BotonEscalarPicture = False
        Me.Btn_06.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_06.CambioSentidoDegradado = 0
        Me.Btn_06.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_06.Check_Checked = False
        Me.Btn_06.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_06.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_06.Check_Usar = False
        Me.Btn_06.CheckState = False
        Me.Btn_06.CheckState_Color = False
        Me.Btn_06.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_06.CheckState_Usar = False
        Me.Btn_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_06.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_06.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_06.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_06.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_06.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_06.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_06.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_06.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_06.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_06.ColorFuente = System.Drawing.Color.Green
        Me.Btn_06.Control_Foco = Nothing
        Me.Btn_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_06.Dibujar_Efecto_Hover = False
        Me.Btn_06.Dibujar_Efecto_Presionado = True
        Me.Btn_06.DibujarBorde = True
        Me.Btn_06.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_06.EfectoHoverDefecto = True
        Me.Btn_06.EfectoPresionadoDefecto = True
        Me.Btn_06.EspecialTecla = 0
        Me.Btn_06.EspecialValor = Nothing
        Me.Btn_06.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_06.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_06.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_06.HabilitaCursorAbajo = True
        Me.Btn_06.HabilitaCursorArriba = True
        Me.Btn_06.HabilitaEnter = True
        Me.Btn_06.HabilitaTab = True
        Me.Btn_06.Image = CType(resources.GetObject("Btn_06.Image"), System.Drawing.Image)
        Me.Btn_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -25)
        Me.Btn_06.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_06.Location = New System.Drawing.Point(3, 24)
        Me.Btn_06.MuestraFoco = False
        Me.Btn_06.Multilinea = True
        Me.Btn_06.Name = "Btn_06"
        Me.Btn_06.Orden = Nothing
        Me.Btn_06.OutlookBar_AlineacionDerecha = False
        Me.Btn_06.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_06.Size = New System.Drawing.Size(1016, 15)
        Me.Btn_06.TabIndex = 11
        Me.Btn_06.Tag1 = Nothing
        Me.Btn_06.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_06.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_06.Text = "INSERTAR LECTURA"
        Me.Btn_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_06.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_06.Texto2 = ""
        Me.Btn_06.TextoArribaAbajo = False
        Me.Btn_06.UseVisualStyleBackColor = False
        '
        'Btn_05
        '
        Me.Btn_05.Ajustar_Texto_Imagen = False
        Me.Btn_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 25)
        Me.Btn_05.BCargando = False
        Me.Btn_05.BevelWidth = 1
        Me.Btn_05.BotonEscalarPicture = False
        Me.Btn_05.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_05.CambioSentidoDegradado = 0
        Me.Btn_05.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_05.Check_Checked = False
        Me.Btn_05.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_05.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_05.Check_Usar = False
        Me.Btn_05.CheckState = False
        Me.Btn_05.CheckState_Color = False
        Me.Btn_05.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_05.CheckState_Usar = False
        Me.Btn_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_05.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_05.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_05.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_05.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_05.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_05.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_05.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_05.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_05.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_05.ColorFuente = System.Drawing.SystemColors.Highlight
        Me.Btn_05.Control_Foco = Nothing
        Me.Btn_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_05.Dibujar_Efecto_Hover = False
        Me.Btn_05.Dibujar_Efecto_Presionado = True
        Me.Btn_05.DibujarBorde = True
        Me.Btn_05.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_05.EfectoHoverDefecto = True
        Me.Btn_05.EfectoPresionadoDefecto = True
        Me.Btn_05.EspecialTecla = 0
        Me.Btn_05.EspecialValor = Nothing
        Me.Btn_05.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_05.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_05.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_05.HabilitaCursorAbajo = True
        Me.Btn_05.HabilitaCursorArriba = True
        Me.Btn_05.HabilitaEnter = True
        Me.Btn_05.HabilitaTab = True
        Me.Btn_05.Image = CType(resources.GetObject("Btn_05.Image"), System.Drawing.Image)
        Me.Btn_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -25)
        Me.Btn_05.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_05.Location = New System.Drawing.Point(3, 45)
        Me.Btn_05.MuestraFoco = False
        Me.Btn_05.Multilinea = True
        Me.Btn_05.Name = "Btn_05"
        Me.Btn_05.Orden = Nothing
        Me.Btn_05.OutlookBar_AlineacionDerecha = False
        Me.Btn_05.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_05.Size = New System.Drawing.Size(1016, 15)
        Me.Btn_05.TabIndex = 8
        Me.Btn_05.Tag1 = Nothing
        Me.Btn_05.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_05.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_05.Text = "ATRÁS"
        Me.Btn_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_05.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_05.Texto2 = ""
        Me.Btn_05.TextoArribaAbajo = False
        Me.Btn_05.UseVisualStyleBackColor = False
        '
        'Btn_07
        '
        Me.Btn_07.Ajustar_Texto_Imagen = False
        Me.Btn_07.AjustesLocalizacionTexto = New System.Drawing.Point(0, 25)
        Me.Btn_07.BCargando = False
        Me.Btn_07.BevelWidth = 1
        Me.Btn_07.BotonEscalarPicture = False
        Me.Btn_07.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Btn_07.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        Me.Btn_07.CambioSentidoDegradado = 0
        Me.Btn_07.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_07.Check_Checked = False
        Me.Btn_07.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_07.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_07.Check_Usar = False
        Me.Btn_07.CheckState = False
        Me.Btn_07.CheckState_Color = False
        Me.Btn_07.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Btn_07.CheckState_Usar = False
        Me.Btn_07.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Btn_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_07.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_07.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_07.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_07.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_07.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_07.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_07.Color_Focus_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_07.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_07.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_07.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_07.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_07.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_07.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_07.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_07.ColorFuente = System.Drawing.Color.Red
        Me.Btn_07.Control_Foco = Nothing
        Me.Btn_07.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_07.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_07.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_07.Dibujar_Efecto_Hover = False
        Me.Btn_07.Dibujar_Efecto_Presionado = True
        Me.Btn_07.DibujarBorde = True
        Me.Btn_07.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_07.EfectoHoverDefecto = True
        Me.Btn_07.EfectoPresionadoDefecto = True
        Me.Btn_07.EspecialTecla = 0
        Me.Btn_07.EspecialValor = Nothing
        Me.Btn_07.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_07.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_07.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_07.HabilitaCursorAbajo = True
        Me.Btn_07.HabilitaCursorArriba = True
        Me.Btn_07.HabilitaEnter = True
        Me.Btn_07.HabilitaTab = True
        Me.Btn_07.Image = CType(resources.GetObject("Btn_07.Image"), System.Drawing.Image)
        Me.Btn_07.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -25)
        Me.Btn_07.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_07.Location = New System.Drawing.Point(3, 3)
        Me.Btn_07.MuestraFoco = False
        Me.Btn_07.Multilinea = True
        Me.Btn_07.Name = "Btn_07"
        Me.Btn_07.Orden = Nothing
        Me.Btn_07.OutlookBar_AlineacionDerecha = False
        Me.Btn_07.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_07.Size = New System.Drawing.Size(1016, 15)
        Me.Btn_07.TabIndex = 10
        Me.Btn_07.Tag1 = Nothing
        Me.Btn_07.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_07.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_07.Text = "SALTAR LECTURA"
        Me.Btn_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_07.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_07.Texto2 = ""
        Me.Btn_07.TextoArribaAbajo = False
        Me.Btn_07.UseVisualStyleBackColor = False
        '
        'frmEmbalaje
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1022, 766)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnSaltarInsertarLectura)
        Me.Controls.Add(Me.pnCentral)
        Me.Controls.Add(Me.pnSuperior)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Moveable = False
        Me.Name = "frmEmbalaje"
        Me.QuitarBotonCerrar = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnCentral.ResumeLayout(False)
        Me.tlAdicionales.ResumeLayout(False)
        Me.pnDatosCabecera.ResumeLayout(False)
        Me.tlDatosEmisor.ResumeLayout(False)
        Me.pnTagAluminio.ResumeLayout(False)
        Me.pnBotonera.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.pnSaltarInsertarLectura.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnCentral As Panel
    Friend WithEvents tlDatosEmisor As TableLayoutPanel
    Friend WithEvents lbCol1_01 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_04 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents pnBotonera As TableLayoutPanel
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents lbEmisor As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents tlAdicionales As TableLayoutPanel
    Friend WithEvents lbOpcional5 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAdicional5 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbOpcional1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAdicional1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbOpcional2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAdicional2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbOpcional3 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAdicional3 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbOpcional4 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAdicional4 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnTitulo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbSiguiente As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNTag As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents pnDatosCabecera As Panel
    Friend WithEvents pnTagAluminio As Panel
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnSaltarInsertarLectura As TableLayoutPanel
    Friend WithEvents Btn_06 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_07 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_05 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
