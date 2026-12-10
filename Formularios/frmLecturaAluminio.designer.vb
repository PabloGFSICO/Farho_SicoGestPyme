<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLecturaAluminio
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLecturaAluminio))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnCentral = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.lbUniResto = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_04 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbNOrden = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_02 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_01 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCol1_00 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbCliente = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAluminio = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbUniFab = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbUniAli = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.TLUltimos = New System.Windows.Forms.TableLayoutPanel()
        Me.lbQuitaLeido = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbNTag = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbNTag2 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnBotonera = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_04 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnTitulo = New System.Windows.Forms.Label()
        Me.lbTextoRechazo = New System.Windows.Forms.Label()
        Me.pnRechazo = New System.Windows.Forms.Panel()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnSuperior = New System.Windows.Forms.Panel()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.timerReloj = New System.Windows.Forms.Timer(Me.components)
        Me.pnCentral.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TLUltimos.SuspendLayout()
        Me.pnBotonera.SuspendLayout()
        Me.pnRechazo.SuspendLayout()
        Me.pnSuperior.SuspendLayout()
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
        Me.pnCentral.Controls.Add(Me.TLUltimos)
        Me.pnCentral.Controls.Add(Me.pnBotonera)
        Me.pnCentral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnCentral.Location = New System.Drawing.Point(0, 89)
        Me.pnCentral.Name = "pnCentral"
        Me.pnCentral.Size = New System.Drawing.Size(1022, 677)
        Me.pnCentral.TabIndex = 18047
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.lbUniResto, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_04, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lbNOrden, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_02, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_01, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.SicoLabel1, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.SicoLabel2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCol1_00, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.lbCliente, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.lbAluminio, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.lbUniFab, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.lbUniAli, 1, 4)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 6
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1022, 430)
        Me.TableLayoutPanel1.TabIndex = 2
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
        Me.lbUniResto.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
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
        Me.lbUniResto.Location = New System.Drawing.Point(412, 356)
        Me.lbUniResto.Mascara = ""
        Me.lbUniResto.Multilinea = True
        Me.lbUniResto.Name = "lbUniResto"
        Me.lbUniResto.Orden = Nothing
        Me.lbUniResto.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbUniResto.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbUniResto.Size = New System.Drawing.Size(606, 73)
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
        'lbCol1_04
        '
        Me.lbCol1_04.Ajustar_Texto_Imagen = False
        Me.lbCol1_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCol1_04.Aplicar_Borde3D = False
        Me.lbCol1_04.AplicarDegradado = False
        Me.lbCol1_04.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_04.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_04.BevelWidth = 1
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
        Me.lbCol1_04.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbCol1_04.Size = New System.Drawing.Size(401, 70)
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
        Me.lbNOrden.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbNOrden.Size = New System.Drawing.Size(606, 70)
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
        Me.lbCol1_02.Location = New System.Drawing.Point(4, 356)
        Me.lbCol1_02.Mascara = ""
        Me.lbCol1_02.Multilinea = True
        Me.lbCol1_02.Name = "lbCol1_02"
        Me.lbCol1_02.Orden = Nothing
        Me.lbCol1_02.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_02.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbCol1_02.Size = New System.Drawing.Size(401, 73)
        Me.lbCol1_02.TabIndex = 15260
        Me.lbCol1_02.Tag1 = Nothing
        Me.lbCol1_02.TagObject = Nothing
        Me.lbCol1_02.TagObjectSize = Nothing
        Me.lbCol1_02.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_02.Texto = "RESTO"
        Me.lbCol1_02.TextoToolTip = ""
        Me.lbCol1_02.UsarToolTip = False
        Me.lbCol1_02.VerCero = False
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
        Me.lbCol1_01.Location = New System.Drawing.Point(4, 285)
        Me.lbCol1_01.Mascara = ""
        Me.lbCol1_01.Multilinea = True
        Me.lbCol1_01.Name = "lbCol1_01"
        Me.lbCol1_01.Orden = Nothing
        Me.lbCol1_01.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_01.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbCol1_01.Size = New System.Drawing.Size(401, 70)
        Me.lbCol1_01.TabIndex = 15259
        Me.lbCol1_01.Tag1 = Nothing
        Me.lbCol1_01.TagObject = Nothing
        Me.lbCol1_01.TagObjectSize = Nothing
        Me.lbCol1_01.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_01.Texto = "UNIDADES ALIMENTADAS"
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
        Me.SicoLabel1.Location = New System.Drawing.Point(4, 214)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = True
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoLabel1.Size = New System.Drawing.Size(401, 70)
        Me.SicoLabel1.TabIndex = 15271
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
        Me.SicoLabel1.TagObjectSize = Nothing
        Me.SicoLabel1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoLabel1.Texto = "UNIDADES A FABRICAR"
        Me.SicoLabel1.TextoToolTip = ""
        Me.SicoLabel1.UsarToolTip = False
        Me.SicoLabel1.VerCero = False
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
        Me.SicoLabel2.BorderColor = System.Drawing.SystemColors.Control
        Me.SicoLabel2.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel2.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel2.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel2.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel2.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SicoLabel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SicoLabel2.EspecialTecla = 0
        Me.SicoLabel2.EspecialValor = Nothing
        Me.SicoLabel2.EtiquetaEscalarPicture = False
        Me.SicoLabel2.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel2.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel2.ForeColor = System.Drawing.Color.Black
        Me.SicoLabel2.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel2.HabilitaCursorAbajo = True
        Me.SicoLabel2.HabilitaCursorArriba = True
        Me.SicoLabel2.HabilitaEnter = True
        Me.SicoLabel2.HabilitaTab = False
        Me.SicoLabel2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoLabel2.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel2.Location = New System.Drawing.Point(4, 72)
        Me.SicoLabel2.Mascara = ""
        Me.SicoLabel2.Multilinea = True
        Me.SicoLabel2.Name = "SicoLabel2"
        Me.SicoLabel2.Orden = Nothing
        Me.SicoLabel2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel2.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoLabel2.Size = New System.Drawing.Size(401, 70)
        Me.SicoLabel2.TabIndex = 15272
        Me.SicoLabel2.Tag1 = Nothing
        Me.SicoLabel2.TagObject = Nothing
        Me.SicoLabel2.TagObjectSize = Nothing
        Me.SicoLabel2.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoLabel2.Texto = "CLIENTE"
        Me.SicoLabel2.TextoToolTip = ""
        Me.SicoLabel2.UsarToolTip = False
        Me.SicoLabel2.VerCero = False
        '
        'lbCol1_00
        '
        Me.lbCol1_00.Ajustar_Texto_Imagen = False
        Me.lbCol1_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCol1_00.Aplicar_Borde3D = False
        Me.lbCol1_00.AplicarDegradado = False
        Me.lbCol1_00.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_00.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCol1_00.BevelWidth = 1
        Me.lbCol1_00.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCol1_00.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCol1_00.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCol1_00.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCol1_00.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCol1_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCol1_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCol1_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCol1_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbCol1_00.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCol1_00.EspecialTecla = 0
        Me.lbCol1_00.EspecialValor = Nothing
        Me.lbCol1_00.EtiquetaEscalarPicture = False
        Me.lbCol1_00.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCol1_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCol1_00.Font3D_Color = System.Drawing.Color.White
        Me.lbCol1_00.ForeColor = System.Drawing.Color.Black
        Me.lbCol1_00.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCol1_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCol1_00.HabilitaCursorAbajo = True
        Me.lbCol1_00.HabilitaCursorArriba = True
        Me.lbCol1_00.HabilitaEnter = True
        Me.lbCol1_00.HabilitaTab = False
        Me.lbCol1_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCol1_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCol1_00.Location = New System.Drawing.Point(4, 143)
        Me.lbCol1_00.Mascara = ""
        Me.lbCol1_00.Multilinea = True
        Me.lbCol1_00.Name = "lbCol1_00"
        Me.lbCol1_00.Orden = Nothing
        Me.lbCol1_00.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCol1_00.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbCol1_00.Size = New System.Drawing.Size(401, 70)
        Me.lbCol1_00.TabIndex = 15258
        Me.lbCol1_00.Tag1 = Nothing
        Me.lbCol1_00.TagObject = Nothing
        Me.lbCol1_00.TagObjectSize = Nothing
        Me.lbCol1_00.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCol1_00.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCol1_00.Texto = "ALUMINIO"
        Me.lbCol1_00.TextoToolTip = ""
        Me.lbCol1_00.UsarToolTip = False
        Me.lbCol1_00.VerCero = False
        '
        'lbCliente
        '
        Me.lbCliente.Ajustar_Texto_Imagen = False
        Me.lbCliente.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbCliente.Aplicar_Borde3D = False
        Me.lbCliente.AplicarDegradado = False
        Me.lbCliente.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCliente.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbCliente.BevelWidth = 1
        Me.lbCliente.BorderColor = System.Drawing.SystemColors.Control
        Me.lbCliente.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbCliente.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbCliente.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbCliente.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbCliente.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbCliente.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbCliente.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbCliente.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lbCliente.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbCliente.EspecialTecla = 0
        Me.lbCliente.EspecialValor = Nothing
        Me.lbCliente.EtiquetaEscalarPicture = False
        Me.lbCliente.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCliente.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbCliente.Font3D_Color = System.Drawing.Color.White
        Me.lbCliente.ForeColor = System.Drawing.Color.Blue
        Me.lbCliente.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbCliente.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbCliente.HabilitaCursorAbajo = True
        Me.lbCliente.HabilitaCursorArriba = True
        Me.lbCliente.HabilitaEnter = True
        Me.lbCliente.HabilitaTab = False
        Me.lbCliente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbCliente.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbCliente.Location = New System.Drawing.Point(412, 72)
        Me.lbCliente.Mascara = ""
        Me.lbCliente.Multilinea = True
        Me.lbCliente.Name = "lbCliente"
        Me.lbCliente.Orden = Nothing
        Me.lbCliente.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbCliente.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbCliente.Size = New System.Drawing.Size(606, 70)
        Me.lbCliente.TabIndex = 15273
        Me.lbCliente.Tag1 = Nothing
        Me.lbCliente.TagObject = Nothing
        Me.lbCliente.TagObjectSize = Nothing
        Me.lbCliente.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbCliente.Texto = "NOMBRE CLIENTE"
        Me.lbCliente.TextoToolTip = ""
        Me.lbCliente.UsarToolTip = False
        Me.lbCliente.VerCero = False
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
        Me.lbAluminio.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAluminio.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAluminio.Font3D_Color = System.Drawing.Color.White
        Me.lbAluminio.ForeColor = System.Drawing.Color.Blue
        Me.lbAluminio.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAluminio.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAluminio.HabilitaCursorAbajo = True
        Me.lbAluminio.HabilitaCursorArriba = True
        Me.lbAluminio.HabilitaEnter = True
        Me.lbAluminio.HabilitaTab = False
        Me.lbAluminio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAluminio.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAluminio.Location = New System.Drawing.Point(412, 143)
        Me.lbAluminio.Mascara = ""
        Me.lbAluminio.Multilinea = True
        Me.lbAluminio.Name = "lbAluminio"
        Me.lbAluminio.Orden = Nothing
        Me.lbAluminio.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAluminio.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbAluminio.Size = New System.Drawing.Size(606, 70)
        Me.lbAluminio.TabIndex = 15266
        Me.lbAluminio.Tag1 = Nothing
        Me.lbAluminio.TagObject = Nothing
        Me.lbAluminio.TagObjectSize = Nothing
        Me.lbAluminio.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAluminio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbAluminio.Texto = "DESCRIPCION"
        Me.lbAluminio.TextoToolTip = ""
        Me.lbAluminio.UsarToolTip = False
        Me.lbAluminio.VerCero = False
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
        Me.lbUniFab.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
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
        Me.lbUniFab.Location = New System.Drawing.Point(412, 214)
        Me.lbUniFab.Mascara = ""
        Me.lbUniFab.Multilinea = True
        Me.lbUniFab.Name = "lbUniFab"
        Me.lbUniFab.Orden = Nothing
        Me.lbUniFab.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbUniFab.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbUniFab.Size = New System.Drawing.Size(606, 70)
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
        Me.lbUniAli.Color_Solido = System.Drawing.SystemColors.Control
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
        Me.lbUniAli.Location = New System.Drawing.Point(412, 285)
        Me.lbUniAli.Mascara = ""
        Me.lbUniAli.Multilinea = True
        Me.lbUniAli.Name = "lbUniAli"
        Me.lbUniAli.Orden = Nothing
        Me.lbUniAli.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbUniAli.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbUniAli.Size = New System.Drawing.Size(606, 70)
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
        'TLUltimos
        '
        Me.TLUltimos.BackColor = System.Drawing.SystemColors.Control
        Me.TLUltimos.ColumnCount = 3
        Me.TLUltimos.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLUltimos.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLUltimos.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLUltimos.Controls.Add(Me.lbQuitaLeido, 0, 0)
        Me.TLUltimos.Controls.Add(Me.lbNTag, 1, 0)
        Me.TLUltimos.Controls.Add(Me.lbNTag2, 2, 0)
        Me.TLUltimos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TLUltimos.Location = New System.Drawing.Point(0, 430)
        Me.TLUltimos.Name = "TLUltimos"
        Me.TLUltimos.RowCount = 1
        Me.TLUltimos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLUltimos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 138.0!))
        Me.TLUltimos.Size = New System.Drawing.Size(1022, 138)
        Me.TLUltimos.TabIndex = 4
        '
        'lbQuitaLeido
        '
        Me.lbQuitaLeido.Ajustar_Texto_Imagen = False
        Me.lbQuitaLeido.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbQuitaLeido.Aplicar_Borde3D = False
        Me.lbQuitaLeido.AplicarDegradado = False
        Me.lbQuitaLeido.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbQuitaLeido.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbQuitaLeido.BevelWidth = 1
        Me.lbQuitaLeido.BorderColor = System.Drawing.SystemColors.Control
        Me.lbQuitaLeido.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbQuitaLeido.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbQuitaLeido.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbQuitaLeido.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbQuitaLeido.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbQuitaLeido.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbQuitaLeido.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbQuitaLeido.Color_Solido = System.Drawing.Color.Green
        Me.lbQuitaLeido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbQuitaLeido.EspecialTecla = 0
        Me.lbQuitaLeido.EspecialValor = Nothing
        Me.lbQuitaLeido.EtiquetaEscalarPicture = False
        Me.lbQuitaLeido.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbQuitaLeido.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbQuitaLeido.Font3D_Color = System.Drawing.Color.White
        Me.lbQuitaLeido.ForeColor = System.Drawing.Color.White
        Me.lbQuitaLeido.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbQuitaLeido.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbQuitaLeido.HabilitaCursorAbajo = True
        Me.lbQuitaLeido.HabilitaCursorArriba = True
        Me.lbQuitaLeido.HabilitaEnter = True
        Me.lbQuitaLeido.HabilitaTab = False
        Me.lbQuitaLeido.Image = CType(resources.GetObject("lbQuitaLeido.Image"), System.Drawing.Image)
        Me.lbQuitaLeido.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbQuitaLeido.ImagenAjustesLocalizacion = New System.Drawing.Point(40, 0)
        Me.lbQuitaLeido.Location = New System.Drawing.Point(3, 0)
        Me.lbQuitaLeido.Mascara = ""
        Me.lbQuitaLeido.Multilinea = True
        Me.lbQuitaLeido.Name = "lbQuitaLeido"
        Me.lbQuitaLeido.Orden = Nothing
        Me.lbQuitaLeido.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbQuitaLeido.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbQuitaLeido.Size = New System.Drawing.Size(334, 138)
        Me.lbQuitaLeido.TabIndex = 15261
        Me.lbQuitaLeido.Tag1 = Nothing
        Me.lbQuitaLeido.TagObject = Nothing
        Me.lbQuitaLeido.TagObjectSize = Nothing
        Me.lbQuitaLeido.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbQuitaLeido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbQuitaLeido.Texto = "ÚLTIMOS"
        Me.lbQuitaLeido.TextoToolTip = ""
        Me.lbQuitaLeido.UsarToolTip = False
        Me.lbQuitaLeido.VerCero = False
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
        Me.lbNTag.BorderColor = System.Drawing.SystemColors.Control
        Me.lbNTag.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNTag.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNTag.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNTag.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNTag.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNTag.Color_Solido = System.Drawing.Color.Green
        Me.lbNTag.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbNTag.EspecialTecla = 0
        Me.lbNTag.EspecialValor = Nothing
        Me.lbNTag.EtiquetaEscalarPicture = False
        Me.lbNTag.Font = New System.Drawing.Font("Verdana", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNTag.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNTag.Font3D_Color = System.Drawing.Color.White
        Me.lbNTag.ForeColor = System.Drawing.Color.White
        Me.lbNTag.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNTag.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNTag.HabilitaCursorAbajo = True
        Me.lbNTag.HabilitaCursorArriba = True
        Me.lbNTag.HabilitaEnter = True
        Me.lbNTag.HabilitaTab = False
        Me.lbNTag.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbNTag.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbNTag.Location = New System.Drawing.Point(343, 0)
        Me.lbNTag.Mascara = ""
        Me.lbNTag.Multilinea = True
        Me.lbNTag.Name = "lbNTag"
        Me.lbNTag.Orden = Nothing
        Me.lbNTag.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNTag.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbNTag.Size = New System.Drawing.Size(334, 138)
        Me.lbNTag.TabIndex = 15264
        Me.lbNTag.Tag1 = Nothing
        Me.lbNTag.TagObject = Nothing
        Me.lbNTag.TagObjectSize = Nothing
        Me.lbNTag.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbNTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbNTag.Texto = "0589"
        Me.lbNTag.TextoToolTip = ""
        Me.lbNTag.UsarToolTip = False
        Me.lbNTag.VerCero = False
        '
        'lbNTag2
        '
        Me.lbNTag2.Ajustar_Texto_Imagen = False
        Me.lbNTag2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbNTag2.Aplicar_Borde3D = False
        Me.lbNTag2.AplicarDegradado = False
        Me.lbNTag2.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNTag2.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbNTag2.BevelWidth = 1
        Me.lbNTag2.BorderColor = System.Drawing.SystemColors.Control
        Me.lbNTag2.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbNTag2.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbNTag2.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbNTag2.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbNTag2.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbNTag2.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbNTag2.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbNTag2.Color_Solido = System.Drawing.Color.Green
        Me.lbNTag2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbNTag2.EspecialTecla = 0
        Me.lbNTag2.EspecialValor = Nothing
        Me.lbNTag2.EtiquetaEscalarPicture = False
        Me.lbNTag2.Font = New System.Drawing.Font("Verdana", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNTag2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbNTag2.Font3D_Color = System.Drawing.Color.White
        Me.lbNTag2.ForeColor = System.Drawing.Color.White
        Me.lbNTag2.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbNTag2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbNTag2.HabilitaCursorAbajo = True
        Me.lbNTag2.HabilitaCursorArriba = True
        Me.lbNTag2.HabilitaEnter = True
        Me.lbNTag2.HabilitaTab = False
        Me.lbNTag2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbNTag2.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbNTag2.Location = New System.Drawing.Point(683, 0)
        Me.lbNTag2.Mascara = ""
        Me.lbNTag2.Multilinea = True
        Me.lbNTag2.Name = "lbNTag2"
        Me.lbNTag2.Orden = Nothing
        Me.lbNTag2.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbNTag2.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.lbNTag2.Size = New System.Drawing.Size(336, 138)
        Me.lbNTag2.TabIndex = 15265
        Me.lbNTag2.Tag1 = Nothing
        Me.lbNTag2.TagObject = Nothing
        Me.lbNTag2.TagObjectSize = Nothing
        Me.lbNTag2.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbNTag2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbNTag2.Texto = "0590"
        Me.lbNTag2.TextoToolTip = ""
        Me.lbNTag2.UsarToolTip = False
        Me.lbNTag2.VerCero = False
        '
        'pnBotonera
        '
        Me.pnBotonera.BackColor = System.Drawing.SystemColors.Control
        Me.pnBotonera.ColumnCount = 3
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.pnBotonera.Controls.Add(Me.Btn_00, 0, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_04, 1, 0)
        Me.pnBotonera.Controls.Add(Me.Btn_01, 2, 0)
        Me.pnBotonera.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnBotonera.Location = New System.Drawing.Point(0, 568)
        Me.pnBotonera.Name = "pnBotonera"
        Me.pnBotonera.RowCount = 1
        Me.pnBotonera.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnBotonera.Size = New System.Drawing.Size(1022, 109)
        Me.pnBotonera.TabIndex = 3
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(30, 0)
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
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(-130, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_00.Location = New System.Drawing.Point(3, 3)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(334, 103)
        Me.Btn_00.TabIndex = 9
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_00.Text = "PARAR ALIMENTACIÓN"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Btn_04
        '
        Me.Btn_04.Ajustar_Texto_Imagen = False
        Me.Btn_04.AjustesLocalizacionTexto = New System.Drawing.Point(30, 0)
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
        Me.Btn_04.ColorFuente = System.Drawing.Color.Black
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
        Me.Btn_04.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_04.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_04.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_04.HabilitaCursorAbajo = True
        Me.Btn_04.HabilitaCursorArriba = True
        Me.Btn_04.HabilitaEnter = True
        Me.Btn_04.HabilitaTab = True
        Me.Btn_04.Image = CType(resources.GetObject("Btn_04.Image"), System.Drawing.Image)
        Me.Btn_04.ImagenAjustesLocalizacion = New System.Drawing.Point(-110, 0)
        Me.Btn_04.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_04.Location = New System.Drawing.Point(343, 3)
        Me.Btn_04.MuestraFoco = False
        Me.Btn_04.Multilinea = True
        Me.Btn_04.Name = "Btn_04"
        Me.Btn_04.Orden = Nothing
        Me.Btn_04.OutlookBar_AlineacionDerecha = False
        Me.Btn_04.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_04.Size = New System.Drawing.Size(334, 103)
        Me.Btn_04.TabIndex = 11
        Me.Btn_04.Tag1 = Nothing
        Me.Btn_04.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_04.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_04.Text = "ÚLTIMAS LECTURAS"
        Me.Btn_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_04.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_04.Texto2 = ""
        Me.Btn_04.TextoArribaAbajo = False
        Me.Btn_04.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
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
        Me.Btn_01.ColorFuente = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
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
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(-50, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(683, 3)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(336, 103)
        Me.Btn_01.TabIndex = 10
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_01.Text = "RECHAZO"
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'pnTitulo
        '
        Me.pnTitulo.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnTitulo.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTitulo.ForeColor = System.Drawing.Color.White
        Me.pnTitulo.Location = New System.Drawing.Point(0, 0)
        Me.pnTitulo.Name = "pnTitulo"
        Me.pnTitulo.Size = New System.Drawing.Size(696, 89)
        Me.pnTitulo.TabIndex = 1
        Me.pnTitulo.Text = "LECTURA DE ALUMINIO"
        Me.pnTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbTextoRechazo
        '
        Me.lbTextoRechazo.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTextoRechazo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbTextoRechazo.Font = New System.Drawing.Font("Verdana", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTextoRechazo.ForeColor = System.Drawing.Color.White
        Me.lbTextoRechazo.Location = New System.Drawing.Point(0, 0)
        Me.lbTextoRechazo.Name = "lbTextoRechazo"
        Me.lbTextoRechazo.Size = New System.Drawing.Size(500, 95)
        Me.lbTextoRechazo.TabIndex = 11
        Me.lbTextoRechazo.Text = "ESPERANDO LECTURA PARA RECHAZO..."
        Me.lbTextoRechazo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnRechazo
        '
        Me.pnRechazo.BackColor = System.Drawing.SystemColors.Control
        Me.pnRechazo.Controls.Add(Me.lbTextoRechazo)
        Me.pnRechazo.Controls.Add(Me.Btn_02)
        Me.pnRechazo.Location = New System.Drawing.Point(391, 200)
        Me.pnRechazo.Name = "pnRechazo"
        Me.pnRechazo.Size = New System.Drawing.Size(500, 198)
        Me.pnRechazo.TabIndex = 18048
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(80, 0)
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
        Me.Btn_02.ColorFuente = System.Drawing.Color.Black
        Me.Btn_02.Control_Foco = Nothing
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = False
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = True
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Btn_02.EfectoHoverDefecto = True
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.Black
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(440, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_02.Location = New System.Drawing.Point(0, 95)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(500, 103)
        Me.Btn_02.TabIndex = 12
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_02.Text = "CANCELAR"
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'pnSuperior
        '
        Me.pnSuperior.Controls.Add(Me.pnTitulo)
        Me.pnSuperior.Controls.Add(Me.Btn_03)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Size = New System.Drawing.Size(1022, 89)
        Me.pnSuperior.TabIndex = 4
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
        Me.Btn_03.Color_Solido = System.Drawing.Color.Yellow
        Me.Btn_03.ColorFuente = System.Drawing.Color.Red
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
        Me.Btn_03.Location = New System.Drawing.Point(696, 0)
        Me.Btn_03.MuestraFoco = False
        Me.Btn_03.Multilinea = True
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(326, 89)
        Me.Btn_03.TabIndex = 11
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_03.Text = "Nuevo Rechazo"
        Me.Btn_03.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_03.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        Me.Btn_03.Visible = False
        '
        'timerReloj
        '
        Me.timerReloj.Interval = 1000
        '
        'frmLecturaAluminio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1022, 766)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnRechazo)
        Me.Controls.Add(Me.pnCentral)
        Me.Controls.Add(Me.pnSuperior)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Moveable = False
        Me.Name = "frmLecturaAluminio"
        Me.QuitarBotonCerrar = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnCentral.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TLUltimos.ResumeLayout(False)
        Me.pnBotonera.ResumeLayout(False)
        Me.pnRechazo.ResumeLayout(False)
        Me.pnSuperior.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents pnCentral As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents lbCol1_02 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_01 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_00 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCol1_04 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents pnBotonera As TableLayoutPanel
    Friend WithEvents pnTitulo As Label
    Friend WithEvents lbUniResto As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNOrden As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbUniFab As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbUniAli As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbCliente As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbTextoRechazo As Label
    Friend WithEvents pnRechazo As Panel
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnSuperior As Panel
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents TLUltimos As TableLayoutPanel
    Friend WithEvents lbQuitaLeido As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNTag As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbNTag2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_04 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents timerReloj As Timer
End Class
