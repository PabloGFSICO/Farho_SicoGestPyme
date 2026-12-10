<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFabricacionCarenado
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFabricacionCarenado))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnCentral = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.lbNOrden = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_04 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbModelo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_01 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbUniFab = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_02 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbUniAli = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbUniResto = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_03 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnBotonera = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnTitulo = New System.Windows.Forms.Label()
        Me.pnCentral.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.pnBotonera.SuspendLayout()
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
        Me.pnCentral.Controls.Add(Me.TableLayoutPanel1)
        Me.pnCentral.Controls.Add(Me.pnBotonera)
        Me.pnCentral.Controls.Add(Me.pnTitulo)
        Me.pnCentral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnCentral.Location = New System.Drawing.Point(0, 0)
        Me.pnCentral.Name = "pnCentral"
        Me.pnCentral.Size = New System.Drawing.Size(1022, 766)
        Me.pnCentral.TabIndex = 18047
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.lbNOrden, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_04, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lbModelo, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.SicoLabel1, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_01, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.lbUniFab, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_02, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.lbUniAli, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.lbUniResto, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_03, 0, 4)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 90)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 6
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66583!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66583!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66583!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66583!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66583!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67084!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1022, 567)
        Me.TableLayoutPanel1.TabIndex = 2
        '
        'lbNOrden
        '
        Me.lbNOrden.Ajustar_Texto_Imagen = False
        Me.lbNOrden.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbNOrden.Aplicar_Borde3D = False
        Me.lbNOrden.AplicarDegradado = False
        Me.lbNOrden.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNOrden.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNOrden.BevelWidth = 1
        Me.lbNOrden.BorderColor = System.Drawing.SystemColors.Control
        Me.lbNOrden.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNOrden.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNOrden.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNOrden.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNOrden.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNOrden.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNOrden.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNOrden.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbNOrden.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbNOrden.EspecialTecla = 0
        Me.lbNOrden.EspecialValor = Nothing
        Me.lbNOrden.EtiquetaEscalarPicture = False
        Me.lbNOrden.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNOrden.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNOrden.Font3D_Color = System.Drawing.Color.White
        Me.lbNOrden.ForeColor = System.Drawing.Color.Blue
        Me.lbNOrden.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNOrden.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNOrden.HabilitaCursorAbajo = True
        Me.lbNOrden.HabilitaCursorArriba = True
        Me.lbNOrden.HabilitaEnter = True
        Me.lbNOrden.HabilitaTab = False
        Me.lbNOrden.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbNOrden.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbNOrden.Location = New System.Drawing.Point(412, 1)
        Me.lbNOrden.Mascara = ""
        Me.lbNOrden.Multilinea = True
        Me.lbNOrden.Name = "lbNOrden"
        Me.lbNOrden.Orden = Nothing
        Me.lbNOrden.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNOrden.Size = New System.Drawing.Size(606, 93)
        Me.lbNOrden.TabIndex = 15263
        Me.lbNOrden.Tag1 = Nothing
        Me.lbNOrden.TagObject = Nothing
        Me.lbNOrden.TagObjectSize = Nothing
        Me.lbNOrden.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbNOrden.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbNOrden.Texto = "AAAAAAAAAA"
        Me.lbNOrden.TextoToolTip = ""
        Me.lbNOrden.UsarToolTip = False
        Me.lbNOrden.VerCero = False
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
        Me.lbCol1_04.Size = New System.Drawing.Size(401, 93)
        Me.lbCol1_04.TabIndex = 15262
        Me.lbCol1_04.Tag1 = Nothing
        Me.lbCol1_04.TagObject = Nothing
        Me.lbCol1_04.TagObjectSize = Nothing
        Me.lbCol1_04.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_04.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_04.Texto = "Nº ORDEN DE FABRICACIÓN"
        Me.lbCol1_04.TextoToolTip = ""
        Me.lbCol1_04.UsarToolTip = False
        Me.lbCol1_04.VerCero = False
        '
        'lbModelo
        '
        Me.lbModelo.Ajustar_Texto_Imagen = False
        Me.lbModelo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbModelo.Aplicar_Borde3D = False
        Me.lbModelo.AplicarDegradado = False
        Me.lbModelo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbModelo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbModelo.BevelWidth = 1
        Me.lbModelo.BorderColor = System.Drawing.Color.Silver
        Me.lbModelo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbModelo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbModelo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbModelo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbModelo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbModelo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbModelo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbModelo.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbModelo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbModelo.EspecialTecla = 0
        Me.lbModelo.EspecialValor = Nothing
        Me.lbModelo.EtiquetaEscalarPicture = False
        Me.lbModelo.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbModelo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbModelo.Font3D_Color = System.Drawing.Color.White
        Me.lbModelo.ForeColor = System.Drawing.Color.Blue
        Me.lbModelo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbModelo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbModelo.HabilitaCursorAbajo = True
        Me.lbModelo.HabilitaCursorArriba = True
        Me.lbModelo.HabilitaEnter = True
        Me.lbModelo.HabilitaTab = False
        Me.lbModelo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbModelo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbModelo.Location = New System.Drawing.Point(412, 95)
        Me.lbModelo.Mascara = ""
        Me.lbModelo.Multilinea = True
        Me.lbModelo.Name = "lbModelo"
        Me.lbModelo.Orden = Nothing
        Me.lbModelo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbModelo.Size = New System.Drawing.Size(606, 93)
        Me.lbModelo.TabIndex = 15266
        Me.lbModelo.Tag1 = Nothing
        Me.lbModelo.TagObject = Nothing
        Me.lbModelo.TagObjectSize = Nothing
        Me.lbModelo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbModelo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbModelo.Texto = "DESCRIPCION"
        Me.lbModelo.TextoToolTip = ""
        Me.lbModelo.UsarToolTip = False
        Me.lbModelo.VerCero = False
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
        Me.SicoLabel1.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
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
        Me.SicoLabel1.Location = New System.Drawing.Point(4, 95)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = True
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Size = New System.Drawing.Size(401, 93)
        Me.SicoLabel1.TabIndex = 15271
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
        Me.SicoLabel1.TagObjectSize = Nothing
        Me.SicoLabel1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoLabel1.Texto = "MODELO"
        Me.SicoLabel1.TextoToolTip = ""
        Me.SicoLabel1.UsarToolTip = False
        Me.SicoLabel1.VerCero = False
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
        Me.lbCol1_01.Color_Solido = System.Drawing.SystemColors.Control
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
        Me.lbCol1_01.Location = New System.Drawing.Point(4, 189)
        Me.lbCol1_01.Mascara = ""
        Me.lbCol1_01.Multilinea = True
        Me.lbCol1_01.Name = "lbCol1_01"
        Me.lbCol1_01.Orden = Nothing
        Me.lbCol1_01.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_01.Size = New System.Drawing.Size(401, 93)
        Me.lbCol1_01.TabIndex = 15259
        Me.lbCol1_01.Tag1 = Nothing
        Me.lbCol1_01.TagObject = Nothing
        Me.lbCol1_01.TagObjectSize = Nothing
        Me.lbCol1_01.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_01.Texto = "UNIDADES A FABRICAR"
        Me.lbCol1_01.TextoToolTip = ""
        Me.lbCol1_01.UsarToolTip = False
        Me.lbCol1_01.VerCero = False
        '
        'lbUniFab
        '
        Me.lbUniFab.Ajustar_Texto_Imagen = False
        Me.lbUniFab.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbUniFab.Aplicar_Borde3D = False
        Me.lbUniFab.AplicarDegradado = False
        Me.lbUniFab.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbUniFab.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbUniFab.BevelWidth = 1
        Me.lbUniFab.BorderColor = System.Drawing.SystemColors.Control
        Me.lbUniFab.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbUniFab.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbUniFab.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbUniFab.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbUniFab.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbUniFab.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbUniFab.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbUniFab.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbUniFab.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbUniFab.EspecialTecla = 0
        Me.lbUniFab.EspecialValor = Nothing
        Me.lbUniFab.EtiquetaEscalarPicture = False
        Me.lbUniFab.Font = New System.Drawing.Font("Verdana", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbUniFab.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbUniFab.Font3D_Color = System.Drawing.Color.White
        Me.lbUniFab.ForeColor = System.Drawing.Color.Blue
        Me.lbUniFab.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbUniFab.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbUniFab.HabilitaCursorAbajo = True
        Me.lbUniFab.HabilitaCursorArriba = True
        Me.lbUniFab.HabilitaEnter = True
        Me.lbUniFab.HabilitaTab = False
        Me.lbUniFab.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbUniFab.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbUniFab.Location = New System.Drawing.Point(412, 189)
        Me.lbUniFab.Mascara = ""
        Me.lbUniFab.Multilinea = True
        Me.lbUniFab.Name = "lbUniFab"
        Me.lbUniFab.Orden = Nothing
        Me.lbUniFab.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbUniFab.Size = New System.Drawing.Size(606, 93)
        Me.lbUniFab.TabIndex = 15265
        Me.lbUniFab.Tag1 = Nothing
        Me.lbUniFab.TagObject = Nothing
        Me.lbUniFab.TagObjectSize = Nothing
        Me.lbUniFab.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbUniFab.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbUniFab.Texto = "999.999"
        Me.lbUniFab.TextoToolTip = ""
        Me.lbUniFab.UsarToolTip = False
        Me.lbUniFab.VerCero = False
        '
        'lbCol1_02
        '
        Me.lbCol1_02.Ajustar_Texto_Imagen = False
        Me.lbCol1_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCol1_02.Aplicar_Borde3D = False
        Me.lbCol1_02.AplicarDegradado = False
        Me.lbCol1_02.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_02.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_02.BevelWidth = 1
        Me.lbCol1_02.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCol1_02.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCol1_02.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCol1_02.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCol1_02.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCol1_02.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCol1_02.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCol1_02.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCol1_02.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbCol1_02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCol1_02.EspecialTecla = 0
        Me.lbCol1_02.EspecialValor = Nothing
        Me.lbCol1_02.EtiquetaEscalarPicture = False
        Me.lbCol1_02.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCol1_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCol1_02.Font3D_Color = System.Drawing.Color.White
        Me.lbCol1_02.ForeColor = System.Drawing.Color.Black
        Me.lbCol1_02.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCol1_02.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCol1_02.HabilitaCursorAbajo = True
        Me.lbCol1_02.HabilitaCursorArriba = True
        Me.lbCol1_02.HabilitaEnter = True
        Me.lbCol1_02.HabilitaTab = False
        Me.lbCol1_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCol1_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCol1_02.Location = New System.Drawing.Point(4, 283)
        Me.lbCol1_02.Mascara = ""
        Me.lbCol1_02.Multilinea = True
        Me.lbCol1_02.Name = "lbCol1_02"
        Me.lbCol1_02.Orden = Nothing
        Me.lbCol1_02.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_02.Size = New System.Drawing.Size(401, 93)
        Me.lbCol1_02.TabIndex = 15260
        Me.lbCol1_02.Tag1 = Nothing
        Me.lbCol1_02.TagObject = Nothing
        Me.lbCol1_02.TagObjectSize = Nothing
        Me.lbCol1_02.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_02.Texto = "UNIDADES FABRICADAS"
        Me.lbCol1_02.TextoToolTip = ""
        Me.lbCol1_02.UsarToolTip = False
        Me.lbCol1_02.VerCero = False
        '
        'lbUniAli
        '
        Me.lbUniAli.Ajustar_Texto_Imagen = False
        Me.lbUniAli.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbUniAli.Aplicar_Borde3D = False
        Me.lbUniAli.AplicarDegradado = False
        Me.lbUniAli.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbUniAli.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbUniAli.BevelWidth = 1
        Me.lbUniAli.BorderColor = System.Drawing.SystemColors.Control
        Me.lbUniAli.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbUniAli.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbUniAli.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbUniAli.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbUniAli.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbUniAli.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbUniAli.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbUniAli.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbUniAli.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbUniAli.EspecialTecla = 0
        Me.lbUniAli.EspecialValor = Nothing
        Me.lbUniAli.EtiquetaEscalarPicture = False
        Me.lbUniAli.Font = New System.Drawing.Font("Verdana", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbUniAli.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbUniAli.Font3D_Color = System.Drawing.Color.White
        Me.lbUniAli.ForeColor = System.Drawing.Color.Green
        Me.lbUniAli.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbUniAli.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbUniAli.HabilitaCursorAbajo = True
        Me.lbUniAli.HabilitaCursorArriba = True
        Me.lbUniAli.HabilitaEnter = True
        Me.lbUniAli.HabilitaTab = False
        Me.lbUniAli.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbUniAli.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbUniAli.Location = New System.Drawing.Point(412, 283)
        Me.lbUniAli.Mascara = ""
        Me.lbUniAli.Multilinea = True
        Me.lbUniAli.Name = "lbUniAli"
        Me.lbUniAli.Orden = Nothing
        Me.lbUniAli.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbUniAli.Size = New System.Drawing.Size(606, 93)
        Me.lbUniAli.TabIndex = 15266
        Me.lbUniAli.Tag1 = Nothing
        Me.lbUniAli.TagObject = Nothing
        Me.lbUniAli.TagObjectSize = Nothing
        Me.lbUniAli.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbUniAli.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbUniAli.Texto = "999.999"
        Me.lbUniAli.TextoToolTip = ""
        Me.lbUniAli.UsarToolTip = False
        Me.lbUniAli.VerCero = False
        '
        'lbUniResto
        '
        Me.lbUniResto.Ajustar_Texto_Imagen = False
        Me.lbUniResto.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbUniResto.Aplicar_Borde3D = False
        Me.lbUniResto.AplicarDegradado = False
        Me.lbUniResto.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbUniResto.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbUniResto.BevelWidth = 1
        Me.lbUniResto.BorderColor = System.Drawing.SystemColors.Control
        Me.lbUniResto.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbUniResto.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbUniResto.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbUniResto.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbUniResto.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbUniResto.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbUniResto.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbUniResto.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbUniResto.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbUniResto.EspecialTecla = 0
        Me.lbUniResto.EspecialValor = Nothing
        Me.lbUniResto.EtiquetaEscalarPicture = False
        Me.lbUniResto.Font = New System.Drawing.Font("Verdana", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbUniResto.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbUniResto.Font3D_Color = System.Drawing.Color.White
        Me.lbUniResto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbUniResto.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbUniResto.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbUniResto.HabilitaCursorAbajo = True
        Me.lbUniResto.HabilitaCursorArriba = True
        Me.lbUniResto.HabilitaEnter = True
        Me.lbUniResto.HabilitaTab = False
        Me.lbUniResto.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbUniResto.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbUniResto.Location = New System.Drawing.Point(412, 377)
        Me.lbUniResto.Mascara = ""
        Me.lbUniResto.Multilinea = True
        Me.lbUniResto.Name = "lbUniResto"
        Me.lbUniResto.Orden = Nothing
        Me.lbUniResto.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbUniResto.Size = New System.Drawing.Size(606, 93)
        Me.lbUniResto.TabIndex = 15269
        Me.lbUniResto.Tag1 = Nothing
        Me.lbUniResto.TagObject = Nothing
        Me.lbUniResto.TagObjectSize = Nothing
        Me.lbUniResto.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbUniResto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbUniResto.Texto = "999.999"
        Me.lbUniResto.TextoToolTip = ""
        Me.lbUniResto.UsarToolTip = False
        Me.lbUniResto.VerCero = False
        '
        'lbCol1_03
        '
        Me.lbCol1_03.Ajustar_Texto_Imagen = False
        Me.lbCol1_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCol1_03.Aplicar_Borde3D = False
        Me.lbCol1_03.AplicarDegradado = False
        Me.lbCol1_03.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_03.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_03.BevelWidth = 1
        Me.lbCol1_03.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCol1_03.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCol1_03.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCol1_03.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCol1_03.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCol1_03.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCol1_03.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCol1_03.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCol1_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbCol1_03.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCol1_03.EspecialTecla = 0
        Me.lbCol1_03.EspecialValor = Nothing
        Me.lbCol1_03.EtiquetaEscalarPicture = False
        Me.lbCol1_03.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCol1_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCol1_03.Font3D_Color = System.Drawing.Color.White
        Me.lbCol1_03.ForeColor = System.Drawing.Color.Black
        Me.lbCol1_03.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCol1_03.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCol1_03.HabilitaCursorAbajo = True
        Me.lbCol1_03.HabilitaCursorArriba = True
        Me.lbCol1_03.HabilitaEnter = True
        Me.lbCol1_03.HabilitaTab = False
        Me.lbCol1_03.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCol1_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCol1_03.Location = New System.Drawing.Point(4, 377)
        Me.lbCol1_03.Mascara = ""
        Me.lbCol1_03.Multilinea = True
        Me.lbCol1_03.Name = "lbCol1_03"
        Me.lbCol1_03.Orden = Nothing
        Me.lbCol1_03.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_03.Size = New System.Drawing.Size(401, 93)
        Me.lbCol1_03.TabIndex = 15261
        Me.lbCol1_03.Tag1 = Nothing
        Me.lbCol1_03.TagObject = Nothing
        Me.lbCol1_03.TagObjectSize = Nothing
        Me.lbCol1_03.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_03.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_03.Texto = "RESTO"
        Me.lbCol1_03.TextoToolTip = ""
        Me.lbCol1_03.UsarToolTip = False
        Me.lbCol1_03.VerCero = False
        '
        'pnBotonera
        '
        Me.pnBotonera.BackColor = System.Drawing.SystemColors.Control
        Me.pnBotonera.ColumnCount = 3
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnBotonera.Controls.Add(Me.Btn_02, 0, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_01, 0, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_00, 0, 0)
        Me.pnBotonera.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnBotonera.Location = New System.Drawing.Point(0, 657)
        Me.pnBotonera.Name = "pnBotonera"
        Me.pnBotonera.RowCount = 1
        Me.pnBotonera.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnBotonera.Size = New System.Drawing.Size(1022, 109)
        Me.pnBotonera.TabIndex = 3
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(30, 0)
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
        Me.Btn_02.ColorFuente = System.Drawing.Color.Green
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
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(-30, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_02.Location = New System.Drawing.Point(683, 3)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(336, 103)
        Me.Btn_02.TabIndex = 10
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_02.Text = "4"
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(30, 0)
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
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(-30, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(343, 3)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(334, 103)
        Me.Btn_01.TabIndex = 9
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_01.Text = "1"
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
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
        Me.Btn_00.ColorFuente = System.Drawing.Color.DodgerBlue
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
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.Btn_00.Size = New System.Drawing.Size(334, 103)
        Me.Btn_00.TabIndex = 8
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_00.Text = "ATRÁS"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'pnTitulo
        '
        Me.pnTitulo.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnTitulo.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTitulo.ForeColor = System.Drawing.Color.White
        Me.pnTitulo.Location = New System.Drawing.Point(0, 0)
        Me.pnTitulo.Name = "pnTitulo"
        Me.pnTitulo.Size = New System.Drawing.Size(1022, 90)
        Me.pnTitulo.TabIndex = 1
        Me.pnTitulo.Text = "FABRICACIÓN DE CARENADO"
        Me.pnTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmFabricacionCarenado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1022, 766)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnCentral)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Moveable = False
        Me.Name = "frmFabricacionCarenado"
        Me.QuitarBotonCerrar = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnCentral.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.pnBotonera.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnCentral As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents lbCol1_03 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_02 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_01 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_04 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents pnBotonera As TableLayoutPanel
    Friend WithEvents pnTitulo As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents lbUniResto As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNOrden As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbUniFab As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbUniAli As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbModelo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
