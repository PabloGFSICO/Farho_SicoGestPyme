<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRechazoTest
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRechazoTest))
        Me.pnImprimirEtiqueta = New System.Windows.Forms.Panel()
        Me.TLMotivosCarenado = New System.Windows.Forms.TableLayoutPanel()
        Me.cmbConceptosRechazo = New System.Windows.Forms.ComboBox()
        Me.TLMotivosAluminio = New System.Windows.Forms.TableLayoutPanel()
        Me.lbPotenciaMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAluminioMal = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbPotencia = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbFugaMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbTierraMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbFuga = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbTierra = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbRigidez = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAislamiento = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAislamientoMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbRigidezMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbPerdidaAceite = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbPerdidaMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbAluminioMotivo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.TLTipoRechazo = New System.Windows.Forms.TableLayoutPanel()
        Me.lbTipoCarenado = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.lbTipoAluminio = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.TLBotones = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.SicoLabel1 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.imageList48x48 = New System.Windows.Forms.ImageList(Me.components)
        Me.lbAtrasTipoRechazo = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.pnImprimirEtiqueta.SuspendLayout()
        Me.TLMotivosCarenado.SuspendLayout()
        Me.TLMotivosAluminio.SuspendLayout()
        Me.TLTipoRechazo.SuspendLayout()
        Me.TLBotones.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnImprimirEtiqueta
        '
        Me.pnImprimirEtiqueta.Controls.Add(Me.TLTipoRechazo)
        Me.pnImprimirEtiqueta.Controls.Add(Me.TLMotivosCarenado)
        Me.pnImprimirEtiqueta.Controls.Add(Me.TLMotivosAluminio)
        Me.pnImprimirEtiqueta.Controls.Add(Me.TLBotones)
        Me.pnImprimirEtiqueta.Controls.Add(Me.SicoLabel1)
        Me.pnImprimirEtiqueta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnImprimirEtiqueta.Location = New System.Drawing.Point(0, 0)
        Me.pnImprimirEtiqueta.Name = "pnImprimirEtiqueta"
        Me.pnImprimirEtiqueta.Size = New System.Drawing.Size(1367, 762)
        Me.pnImprimirEtiqueta.TabIndex = 18047
        '
        'TLMotivosCarenado
        '
        Me.TLMotivosCarenado.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TLMotivosCarenado.ColumnCount = 1
        Me.TLMotivosCarenado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLMotivosCarenado.Controls.Add(Me.cmbConceptosRechazo, 0, 0)
        Me.TLMotivosCarenado.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TLMotivosCarenado.Location = New System.Drawing.Point(0, 468)
        Me.TLMotivosCarenado.Name = "TLMotivosCarenado"
        Me.TLMotivosCarenado.RowCount = 1
        Me.TLMotivosCarenado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLMotivosCarenado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 134.0!))
        Me.TLMotivosCarenado.Size = New System.Drawing.Size(1367, 135)
        Me.TLMotivosCarenado.TabIndex = 18039
        '
        'cmbConceptosRechazo
        '
        Me.cmbConceptosRechazo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.cmbConceptosRechazo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbConceptosRechazo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbConceptosRechazo.FormattingEnabled = True
        Me.cmbConceptosRechazo.Location = New System.Drawing.Point(4, 78)
        Me.cmbConceptosRechazo.Name = "cmbConceptosRechazo"
        Me.cmbConceptosRechazo.Size = New System.Drawing.Size(1359, 53)
        Me.cmbConceptosRechazo.TabIndex = 0
        '
        'TLMotivosAluminio
        '
        Me.TLMotivosAluminio.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TLMotivosAluminio.ColumnCount = 2
        Me.TLMotivosAluminio.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
        Me.TLMotivosAluminio.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.0!))
        Me.TLMotivosAluminio.Controls.Add(Me.lbPotenciaMotivo, 1, 4)
        Me.TLMotivosAluminio.Controls.Add(Me.lbAluminioMal, 0, 6)
        Me.TLMotivosAluminio.Controls.Add(Me.lbPotencia, 0, 4)
        Me.TLMotivosAluminio.Controls.Add(Me.lbFugaMotivo, 1, 1)
        Me.TLMotivosAluminio.Controls.Add(Me.lbTierraMotivo, 1, 0)
        Me.TLMotivosAluminio.Controls.Add(Me.lbFuga, 0, 1)
        Me.TLMotivosAluminio.Controls.Add(Me.lbTierra, 0, 0)
        Me.TLMotivosAluminio.Controls.Add(Me.lbRigidez, 0, 3)
        Me.TLMotivosAluminio.Controls.Add(Me.lbAislamiento, 0, 2)
        Me.TLMotivosAluminio.Controls.Add(Me.lbAislamientoMotivo, 1, 2)
        Me.TLMotivosAluminio.Controls.Add(Me.lbRigidezMotivo, 1, 3)
        Me.TLMotivosAluminio.Controls.Add(Me.lbPerdidaAceite, 0, 5)
        Me.TLMotivosAluminio.Controls.Add(Me.lbPerdidaMotivo, 1, 5)
        Me.TLMotivosAluminio.Controls.Add(Me.lbAluminioMotivo, 1, 6)
        Me.TLMotivosAluminio.Location = New System.Drawing.Point(0, 79)
        Me.TLMotivosAluminio.Name = "TLMotivosAluminio"
        Me.TLMotivosAluminio.RowCount = 7
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.TLMotivosAluminio.Size = New System.Drawing.Size(1367, 242)
        Me.TLMotivosAluminio.TabIndex = 18037
        '
        'lbPotenciaMotivo
        '
        Me.lbPotenciaMotivo.Ajustar_Texto_Imagen = False
        Me.lbPotenciaMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbPotenciaMotivo.Aplicar_Borde3D = False
        Me.lbPotenciaMotivo.AplicarDegradado = False
        Me.lbPotenciaMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPotenciaMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPotenciaMotivo.BevelWidth = 1
        Me.lbPotenciaMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbPotenciaMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbPotenciaMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbPotenciaMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbPotenciaMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbPotenciaMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbPotenciaMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbPotenciaMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbPotenciaMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbPotenciaMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbPotenciaMotivo.EspecialTecla = 0
        Me.lbPotenciaMotivo.EspecialValor = Nothing
        Me.lbPotenciaMotivo.EtiquetaEscalarPicture = False
        Me.lbPotenciaMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPotenciaMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbPotenciaMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbPotenciaMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbPotenciaMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbPotenciaMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbPotenciaMotivo.HabilitaCursorAbajo = True
        Me.lbPotenciaMotivo.HabilitaCursorArriba = True
        Me.lbPotenciaMotivo.HabilitaEnter = True
        Me.lbPotenciaMotivo.HabilitaTab = False
        Me.lbPotenciaMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbPotenciaMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbPotenciaMotivo.Location = New System.Drawing.Point(482, 137)
        Me.lbPotenciaMotivo.Mascara = ""
        Me.lbPotenciaMotivo.Multilinea = True
        Me.lbPotenciaMotivo.Name = "lbPotenciaMotivo"
        Me.lbPotenciaMotivo.Orden = Nothing
        Me.lbPotenciaMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbPotenciaMotivo.Size = New System.Drawing.Size(881, 33)
        Me.lbPotenciaMotivo.TabIndex = 18044
        Me.lbPotenciaMotivo.Tag1 = Nothing
        Me.lbPotenciaMotivo.TagObject = Nothing
        Me.lbPotenciaMotivo.TagObjectSize = Nothing
        Me.lbPotenciaMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbPotenciaMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbPotenciaMotivo.Texto = "MOTIVO"
        Me.lbPotenciaMotivo.TextoToolTip = ""
        Me.lbPotenciaMotivo.UsarToolTip = False
        Me.lbPotenciaMotivo.VerCero = False
        '
        'lbAluminioMal
        '
        Me.lbAluminioMal.Ajustar_Texto_Imagen = False
        Me.lbAluminioMal.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbAluminioMal.Aplicar_Borde3D = False
        Me.lbAluminioMal.AplicarDegradado = False
        Me.lbAluminioMal.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAluminioMal.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAluminioMal.BevelWidth = 1
        Me.lbAluminioMal.BorderColor = System.Drawing.Color.Black
        Me.lbAluminioMal.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAluminioMal.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAluminioMal.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAluminioMal.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAluminioMal.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAluminioMal.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAluminioMal.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAluminioMal.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbAluminioMal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAluminioMal.EspecialTecla = 0
        Me.lbAluminioMal.EspecialValor = Nothing
        Me.lbAluminioMal.EtiquetaEscalarPicture = False
        Me.lbAluminioMal.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAluminioMal.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAluminioMal.Font3D_Color = System.Drawing.Color.White
        Me.lbAluminioMal.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAluminioMal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAluminioMal.HabilitaCursorAbajo = True
        Me.lbAluminioMal.HabilitaCursorArriba = True
        Me.lbAluminioMal.HabilitaEnter = True
        Me.lbAluminioMal.HabilitaTab = False
        Me.lbAluminioMal.Image = CType(resources.GetObject("lbAluminioMal.Image"), System.Drawing.Image)
        Me.lbAluminioMal.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbAluminioMal.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbAluminioMal.Location = New System.Drawing.Point(4, 205)
        Me.lbAluminioMal.Mascara = ""
        Me.lbAluminioMal.Multilinea = False
        Me.lbAluminioMal.Name = "lbAluminioMal"
        Me.lbAluminioMal.Orden = Nothing
        Me.lbAluminioMal.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAluminioMal.Size = New System.Drawing.Size(471, 36)
        Me.lbAluminioMal.TabIndex = 18046
        Me.lbAluminioMal.Tag1 = Nothing
        Me.lbAluminioMal.TagObject = Nothing
        Me.lbAluminioMal.TagObjectSize = Nothing
        Me.lbAluminioMal.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbAluminioMal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAluminioMal.Texto = "Aluminio mal estado"
        Me.lbAluminioMal.TextoToolTip = ""
        Me.lbAluminioMal.UsarToolTip = False
        Me.lbAluminioMal.VerCero = False
        '
        'lbPotencia
        '
        Me.lbPotencia.Ajustar_Texto_Imagen = False
        Me.lbPotencia.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbPotencia.Aplicar_Borde3D = False
        Me.lbPotencia.AplicarDegradado = False
        Me.lbPotencia.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPotencia.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPotencia.BevelWidth = 1
        Me.lbPotencia.BorderColor = System.Drawing.Color.Black
        Me.lbPotencia.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbPotencia.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbPotencia.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbPotencia.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbPotencia.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbPotencia.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbPotencia.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbPotencia.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbPotencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbPotencia.EspecialTecla = 0
        Me.lbPotencia.EspecialValor = Nothing
        Me.lbPotencia.EtiquetaEscalarPicture = False
        Me.lbPotencia.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPotencia.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbPotencia.Font3D_Color = System.Drawing.Color.White
        Me.lbPotencia.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbPotencia.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbPotencia.HabilitaCursorAbajo = True
        Me.lbPotencia.HabilitaCursorArriba = True
        Me.lbPotencia.HabilitaEnter = True
        Me.lbPotencia.HabilitaTab = False
        Me.lbPotencia.Image = CType(resources.GetObject("lbPotencia.Image"), System.Drawing.Image)
        Me.lbPotencia.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbPotencia.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbPotencia.Location = New System.Drawing.Point(4, 137)
        Me.lbPotencia.Mascara = ""
        Me.lbPotencia.Multilinea = False
        Me.lbPotencia.Name = "lbPotencia"
        Me.lbPotencia.Orden = Nothing
        Me.lbPotencia.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbPotencia.Size = New System.Drawing.Size(471, 33)
        Me.lbPotencia.TabIndex = 18041
        Me.lbPotencia.Tag1 = Nothing
        Me.lbPotencia.TagObject = Nothing
        Me.lbPotencia.TagObjectSize = Nothing
        Me.lbPotencia.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbPotencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbPotencia.Texto = "Potencia"
        Me.lbPotencia.TextoToolTip = ""
        Me.lbPotencia.UsarToolTip = False
        Me.lbPotencia.VerCero = False
        '
        'lbFugaMotivo
        '
        Me.lbFugaMotivo.Ajustar_Texto_Imagen = False
        Me.lbFugaMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbFugaMotivo.Aplicar_Borde3D = False
        Me.lbFugaMotivo.AplicarDegradado = False
        Me.lbFugaMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbFugaMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbFugaMotivo.BevelWidth = 1
        Me.lbFugaMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbFugaMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbFugaMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbFugaMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbFugaMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbFugaMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbFugaMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbFugaMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbFugaMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbFugaMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbFugaMotivo.EspecialTecla = 0
        Me.lbFugaMotivo.EspecialValor = Nothing
        Me.lbFugaMotivo.EtiquetaEscalarPicture = False
        Me.lbFugaMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbFugaMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbFugaMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbFugaMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbFugaMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbFugaMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbFugaMotivo.HabilitaCursorAbajo = True
        Me.lbFugaMotivo.HabilitaCursorArriba = True
        Me.lbFugaMotivo.HabilitaEnter = True
        Me.lbFugaMotivo.HabilitaTab = False
        Me.lbFugaMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbFugaMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbFugaMotivo.Location = New System.Drawing.Point(482, 35)
        Me.lbFugaMotivo.Mascara = ""
        Me.lbFugaMotivo.Multilinea = True
        Me.lbFugaMotivo.Name = "lbFugaMotivo"
        Me.lbFugaMotivo.Orden = Nothing
        Me.lbFugaMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbFugaMotivo.Size = New System.Drawing.Size(881, 33)
        Me.lbFugaMotivo.TabIndex = 18038
        Me.lbFugaMotivo.Tag1 = Nothing
        Me.lbFugaMotivo.TagObject = Nothing
        Me.lbFugaMotivo.TagObjectSize = Nothing
        Me.lbFugaMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbFugaMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbFugaMotivo.Texto = "MOTIVO"
        Me.lbFugaMotivo.TextoToolTip = ""
        Me.lbFugaMotivo.UsarToolTip = False
        Me.lbFugaMotivo.VerCero = False
        '
        'lbTierraMotivo
        '
        Me.lbTierraMotivo.Ajustar_Texto_Imagen = False
        Me.lbTierraMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbTierraMotivo.Aplicar_Borde3D = False
        Me.lbTierraMotivo.AplicarDegradado = False
        Me.lbTierraMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTierraMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTierraMotivo.BevelWidth = 1
        Me.lbTierraMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbTierraMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbTierraMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbTierraMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbTierraMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbTierraMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbTierraMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbTierraMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbTierraMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbTierraMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbTierraMotivo.EspecialTecla = 0
        Me.lbTierraMotivo.EspecialValor = Nothing
        Me.lbTierraMotivo.EtiquetaEscalarPicture = False
        Me.lbTierraMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTierraMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbTierraMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbTierraMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbTierraMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbTierraMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbTierraMotivo.HabilitaCursorAbajo = True
        Me.lbTierraMotivo.HabilitaCursorArriba = True
        Me.lbTierraMotivo.HabilitaEnter = True
        Me.lbTierraMotivo.HabilitaTab = False
        Me.lbTierraMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbTierraMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbTierraMotivo.Location = New System.Drawing.Point(482, 1)
        Me.lbTierraMotivo.Mascara = ""
        Me.lbTierraMotivo.Multilinea = True
        Me.lbTierraMotivo.Name = "lbTierraMotivo"
        Me.lbTierraMotivo.Orden = Nothing
        Me.lbTierraMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbTierraMotivo.Size = New System.Drawing.Size(881, 33)
        Me.lbTierraMotivo.TabIndex = 18037
        Me.lbTierraMotivo.Tag1 = Nothing
        Me.lbTierraMotivo.TagObject = Nothing
        Me.lbTierraMotivo.TagObjectSize = Nothing
        Me.lbTierraMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbTierraMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbTierraMotivo.Texto = "MOTIVO"
        Me.lbTierraMotivo.TextoToolTip = ""
        Me.lbTierraMotivo.UsarToolTip = False
        Me.lbTierraMotivo.VerCero = False
        '
        'lbFuga
        '
        Me.lbFuga.Ajustar_Texto_Imagen = False
        Me.lbFuga.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbFuga.Aplicar_Borde3D = False
        Me.lbFuga.AplicarDegradado = False
        Me.lbFuga.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbFuga.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbFuga.BevelWidth = 1
        Me.lbFuga.BorderColor = System.Drawing.Color.Black
        Me.lbFuga.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbFuga.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbFuga.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbFuga.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbFuga.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbFuga.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbFuga.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbFuga.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbFuga.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbFuga.EspecialTecla = 0
        Me.lbFuga.EspecialValor = Nothing
        Me.lbFuga.EtiquetaEscalarPicture = False
        Me.lbFuga.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbFuga.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbFuga.Font3D_Color = System.Drawing.Color.White
        Me.lbFuga.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbFuga.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbFuga.HabilitaCursorAbajo = True
        Me.lbFuga.HabilitaCursorArriba = True
        Me.lbFuga.HabilitaEnter = True
        Me.lbFuga.HabilitaTab = False
        Me.lbFuga.Image = CType(resources.GetObject("lbFuga.Image"), System.Drawing.Image)
        Me.lbFuga.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbFuga.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbFuga.Location = New System.Drawing.Point(4, 35)
        Me.lbFuga.Mascara = ""
        Me.lbFuga.Multilinea = False
        Me.lbFuga.Name = "lbFuga"
        Me.lbFuga.Orden = Nothing
        Me.lbFuga.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbFuga.Size = New System.Drawing.Size(471, 33)
        Me.lbFuga.TabIndex = 18036
        Me.lbFuga.Tag1 = Nothing
        Me.lbFuga.TagObject = Nothing
        Me.lbFuga.TagObjectSize = Nothing
        Me.lbFuga.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbFuga.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbFuga.Texto = "Fuga"
        Me.lbFuga.TextoToolTip = ""
        Me.lbFuga.UsarToolTip = False
        Me.lbFuga.VerCero = False
        '
        'lbTierra
        '
        Me.lbTierra.Ajustar_Texto_Imagen = False
        Me.lbTierra.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbTierra.Aplicar_Borde3D = False
        Me.lbTierra.AplicarDegradado = False
        Me.lbTierra.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTierra.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTierra.BevelWidth = 1
        Me.lbTierra.BorderColor = System.Drawing.Color.Black
        Me.lbTierra.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbTierra.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbTierra.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbTierra.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbTierra.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbTierra.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbTierra.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbTierra.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbTierra.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbTierra.EspecialTecla = 0
        Me.lbTierra.EspecialValor = Nothing
        Me.lbTierra.EtiquetaEscalarPicture = False
        Me.lbTierra.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTierra.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbTierra.Font3D_Color = System.Drawing.Color.White
        Me.lbTierra.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbTierra.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbTierra.HabilitaCursorAbajo = True
        Me.lbTierra.HabilitaCursorArriba = True
        Me.lbTierra.HabilitaEnter = True
        Me.lbTierra.HabilitaTab = False
        Me.lbTierra.Image = CType(resources.GetObject("lbTierra.Image"), System.Drawing.Image)
        Me.lbTierra.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbTierra.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbTierra.Location = New System.Drawing.Point(4, 1)
        Me.lbTierra.Mascara = ""
        Me.lbTierra.Multilinea = False
        Me.lbTierra.Name = "lbTierra"
        Me.lbTierra.Orden = Nothing
        Me.lbTierra.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbTierra.Size = New System.Drawing.Size(471, 33)
        Me.lbTierra.TabIndex = 18036
        Me.lbTierra.Tag1 = Nothing
        Me.lbTierra.TagObject = Nothing
        Me.lbTierra.TagObjectSize = Nothing
        Me.lbTierra.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbTierra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbTierra.Texto = "Tierra"
        Me.lbTierra.TextoToolTip = ""
        Me.lbTierra.UsarToolTip = False
        Me.lbTierra.VerCero = False
        '
        'lbRigidez
        '
        Me.lbRigidez.Ajustar_Texto_Imagen = False
        Me.lbRigidez.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbRigidez.Aplicar_Borde3D = False
        Me.lbRigidez.AplicarDegradado = False
        Me.lbRigidez.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbRigidez.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbRigidez.BevelWidth = 1
        Me.lbRigidez.BorderColor = System.Drawing.Color.Black
        Me.lbRigidez.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbRigidez.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbRigidez.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbRigidez.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbRigidez.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbRigidez.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbRigidez.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbRigidez.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbRigidez.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbRigidez.EspecialTecla = 0
        Me.lbRigidez.EspecialValor = Nothing
        Me.lbRigidez.EtiquetaEscalarPicture = False
        Me.lbRigidez.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbRigidez.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbRigidez.Font3D_Color = System.Drawing.Color.White
        Me.lbRigidez.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbRigidez.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbRigidez.HabilitaCursorAbajo = True
        Me.lbRigidez.HabilitaCursorArriba = True
        Me.lbRigidez.HabilitaEnter = True
        Me.lbRigidez.HabilitaTab = False
        Me.lbRigidez.Image = CType(resources.GetObject("lbRigidez.Image"), System.Drawing.Image)
        Me.lbRigidez.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbRigidez.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbRigidez.Location = New System.Drawing.Point(4, 103)
        Me.lbRigidez.Mascara = ""
        Me.lbRigidez.Multilinea = False
        Me.lbRigidez.Name = "lbRigidez"
        Me.lbRigidez.Orden = Nothing
        Me.lbRigidez.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbRigidez.Size = New System.Drawing.Size(471, 33)
        Me.lbRigidez.TabIndex = 18039
        Me.lbRigidez.Tag1 = Nothing
        Me.lbRigidez.TagObject = Nothing
        Me.lbRigidez.TagObjectSize = Nothing
        Me.lbRigidez.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbRigidez.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbRigidez.Texto = "Rigidez"
        Me.lbRigidez.TextoToolTip = ""
        Me.lbRigidez.UsarToolTip = False
        Me.lbRigidez.VerCero = False
        '
        'lbAislamiento
        '
        Me.lbAislamiento.Ajustar_Texto_Imagen = False
        Me.lbAislamiento.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbAislamiento.Aplicar_Borde3D = False
        Me.lbAislamiento.AplicarDegradado = False
        Me.lbAislamiento.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAislamiento.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAislamiento.BevelWidth = 1
        Me.lbAislamiento.BorderColor = System.Drawing.Color.Black
        Me.lbAislamiento.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAislamiento.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAislamiento.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAislamiento.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAislamiento.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAislamiento.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAislamiento.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAislamiento.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbAislamiento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAislamiento.EspecialTecla = 0
        Me.lbAislamiento.EspecialValor = Nothing
        Me.lbAislamiento.EtiquetaEscalarPicture = False
        Me.lbAislamiento.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAislamiento.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAislamiento.Font3D_Color = System.Drawing.Color.White
        Me.lbAislamiento.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAislamiento.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAislamiento.HabilitaCursorAbajo = True
        Me.lbAislamiento.HabilitaCursorArriba = True
        Me.lbAislamiento.HabilitaEnter = True
        Me.lbAislamiento.HabilitaTab = False
        Me.lbAislamiento.Image = CType(resources.GetObject("lbAislamiento.Image"), System.Drawing.Image)
        Me.lbAislamiento.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbAislamiento.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbAislamiento.Location = New System.Drawing.Point(4, 69)
        Me.lbAislamiento.Mascara = ""
        Me.lbAislamiento.Multilinea = False
        Me.lbAislamiento.Name = "lbAislamiento"
        Me.lbAislamiento.Orden = Nothing
        Me.lbAislamiento.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAislamiento.Size = New System.Drawing.Size(471, 33)
        Me.lbAislamiento.TabIndex = 18040
        Me.lbAislamiento.Tag1 = Nothing
        Me.lbAislamiento.TagObject = Nothing
        Me.lbAislamiento.TagObjectSize = Nothing
        Me.lbAislamiento.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbAislamiento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAislamiento.Texto = "Aislamiento"
        Me.lbAislamiento.TextoToolTip = ""
        Me.lbAislamiento.UsarToolTip = False
        Me.lbAislamiento.VerCero = False
        '
        'lbAislamientoMotivo
        '
        Me.lbAislamientoMotivo.Ajustar_Texto_Imagen = False
        Me.lbAislamientoMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAislamientoMotivo.Aplicar_Borde3D = False
        Me.lbAislamientoMotivo.AplicarDegradado = False
        Me.lbAislamientoMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAislamientoMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAislamientoMotivo.BevelWidth = 1
        Me.lbAislamientoMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAislamientoMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAislamientoMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAislamientoMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAislamientoMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAislamientoMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAislamientoMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAislamientoMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAislamientoMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbAislamientoMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAislamientoMotivo.EspecialTecla = 0
        Me.lbAislamientoMotivo.EspecialValor = Nothing
        Me.lbAislamientoMotivo.EtiquetaEscalarPicture = False
        Me.lbAislamientoMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAislamientoMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAislamientoMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbAislamientoMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbAislamientoMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAislamientoMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAislamientoMotivo.HabilitaCursorAbajo = True
        Me.lbAislamientoMotivo.HabilitaCursorArriba = True
        Me.lbAislamientoMotivo.HabilitaEnter = True
        Me.lbAislamientoMotivo.HabilitaTab = False
        Me.lbAislamientoMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAislamientoMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAislamientoMotivo.Location = New System.Drawing.Point(482, 69)
        Me.lbAislamientoMotivo.Mascara = ""
        Me.lbAislamientoMotivo.Multilinea = True
        Me.lbAislamientoMotivo.Name = "lbAislamientoMotivo"
        Me.lbAislamientoMotivo.Orden = Nothing
        Me.lbAislamientoMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAislamientoMotivo.Size = New System.Drawing.Size(881, 33)
        Me.lbAislamientoMotivo.TabIndex = 18042
        Me.lbAislamientoMotivo.Tag1 = Nothing
        Me.lbAislamientoMotivo.TagObject = Nothing
        Me.lbAislamientoMotivo.TagObjectSize = Nothing
        Me.lbAislamientoMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAislamientoMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAislamientoMotivo.Texto = "MOTIVO"
        Me.lbAislamientoMotivo.TextoToolTip = ""
        Me.lbAislamientoMotivo.UsarToolTip = False
        Me.lbAislamientoMotivo.VerCero = False
        '
        'lbRigidezMotivo
        '
        Me.lbRigidezMotivo.Ajustar_Texto_Imagen = False
        Me.lbRigidezMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbRigidezMotivo.Aplicar_Borde3D = False
        Me.lbRigidezMotivo.AplicarDegradado = False
        Me.lbRigidezMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbRigidezMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbRigidezMotivo.BevelWidth = 1
        Me.lbRigidezMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbRigidezMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbRigidezMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbRigidezMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbRigidezMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbRigidezMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbRigidezMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbRigidezMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbRigidezMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbRigidezMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbRigidezMotivo.EspecialTecla = 0
        Me.lbRigidezMotivo.EspecialValor = Nothing
        Me.lbRigidezMotivo.EtiquetaEscalarPicture = False
        Me.lbRigidezMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbRigidezMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbRigidezMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbRigidezMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbRigidezMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbRigidezMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbRigidezMotivo.HabilitaCursorAbajo = True
        Me.lbRigidezMotivo.HabilitaCursorArriba = True
        Me.lbRigidezMotivo.HabilitaEnter = True
        Me.lbRigidezMotivo.HabilitaTab = False
        Me.lbRigidezMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbRigidezMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbRigidezMotivo.Location = New System.Drawing.Point(482, 103)
        Me.lbRigidezMotivo.Mascara = ""
        Me.lbRigidezMotivo.Multilinea = True
        Me.lbRigidezMotivo.Name = "lbRigidezMotivo"
        Me.lbRigidezMotivo.Orden = Nothing
        Me.lbRigidezMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbRigidezMotivo.Size = New System.Drawing.Size(881, 33)
        Me.lbRigidezMotivo.TabIndex = 18043
        Me.lbRigidezMotivo.Tag1 = Nothing
        Me.lbRigidezMotivo.TagObject = Nothing
        Me.lbRigidezMotivo.TagObjectSize = Nothing
        Me.lbRigidezMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbRigidezMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbRigidezMotivo.Texto = "MOTIVO"
        Me.lbRigidezMotivo.TextoToolTip = ""
        Me.lbRigidezMotivo.UsarToolTip = False
        Me.lbRigidezMotivo.VerCero = False
        '
        'lbPerdidaAceite
        '
        Me.lbPerdidaAceite.Ajustar_Texto_Imagen = False
        Me.lbPerdidaAceite.AjustesLocalizacionTexto = New System.Drawing.Point(20, 0)
        Me.lbPerdidaAceite.Aplicar_Borde3D = False
        Me.lbPerdidaAceite.AplicarDegradado = False
        Me.lbPerdidaAceite.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPerdidaAceite.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPerdidaAceite.BevelWidth = 1
        Me.lbPerdidaAceite.BorderColor = System.Drawing.Color.Black
        Me.lbPerdidaAceite.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbPerdidaAceite.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbPerdidaAceite.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbPerdidaAceite.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbPerdidaAceite.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbPerdidaAceite.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbPerdidaAceite.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbPerdidaAceite.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbPerdidaAceite.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbPerdidaAceite.EspecialTecla = 0
        Me.lbPerdidaAceite.EspecialValor = Nothing
        Me.lbPerdidaAceite.EtiquetaEscalarPicture = False
        Me.lbPerdidaAceite.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPerdidaAceite.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbPerdidaAceite.Font3D_Color = System.Drawing.Color.White
        Me.lbPerdidaAceite.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbPerdidaAceite.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbPerdidaAceite.HabilitaCursorAbajo = True
        Me.lbPerdidaAceite.HabilitaCursorArriba = True
        Me.lbPerdidaAceite.HabilitaEnter = True
        Me.lbPerdidaAceite.HabilitaTab = False
        Me.lbPerdidaAceite.Image = CType(resources.GetObject("lbPerdidaAceite.Image"), System.Drawing.Image)
        Me.lbPerdidaAceite.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lbPerdidaAceite.ImagenAjustesLocalizacion = New System.Drawing.Point(-20, 0)
        Me.lbPerdidaAceite.Location = New System.Drawing.Point(4, 171)
        Me.lbPerdidaAceite.Mascara = ""
        Me.lbPerdidaAceite.Multilinea = False
        Me.lbPerdidaAceite.Name = "lbPerdidaAceite"
        Me.lbPerdidaAceite.Orden = Nothing
        Me.lbPerdidaAceite.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbPerdidaAceite.Size = New System.Drawing.Size(471, 33)
        Me.lbPerdidaAceite.TabIndex = 18045
        Me.lbPerdidaAceite.Tag1 = Nothing
        Me.lbPerdidaAceite.TagObject = Nothing
        Me.lbPerdidaAceite.TagObjectSize = Nothing
        Me.lbPerdidaAceite.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbPerdidaAceite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbPerdidaAceite.Texto = "Perdida aceite"
        Me.lbPerdidaAceite.TextoToolTip = ""
        Me.lbPerdidaAceite.UsarToolTip = False
        Me.lbPerdidaAceite.VerCero = False
        '
        'lbPerdidaMotivo
        '
        Me.lbPerdidaMotivo.Ajustar_Texto_Imagen = False
        Me.lbPerdidaMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbPerdidaMotivo.Aplicar_Borde3D = False
        Me.lbPerdidaMotivo.AplicarDegradado = False
        Me.lbPerdidaMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPerdidaMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbPerdidaMotivo.BevelWidth = 1
        Me.lbPerdidaMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbPerdidaMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbPerdidaMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbPerdidaMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbPerdidaMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbPerdidaMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbPerdidaMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbPerdidaMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbPerdidaMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbPerdidaMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbPerdidaMotivo.EspecialTecla = 0
        Me.lbPerdidaMotivo.EspecialValor = Nothing
        Me.lbPerdidaMotivo.EtiquetaEscalarPicture = False
        Me.lbPerdidaMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPerdidaMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbPerdidaMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbPerdidaMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbPerdidaMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbPerdidaMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbPerdidaMotivo.HabilitaCursorAbajo = True
        Me.lbPerdidaMotivo.HabilitaCursorArriba = True
        Me.lbPerdidaMotivo.HabilitaEnter = True
        Me.lbPerdidaMotivo.HabilitaTab = False
        Me.lbPerdidaMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbPerdidaMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbPerdidaMotivo.Location = New System.Drawing.Point(482, 171)
        Me.lbPerdidaMotivo.Mascara = ""
        Me.lbPerdidaMotivo.Multilinea = True
        Me.lbPerdidaMotivo.Name = "lbPerdidaMotivo"
        Me.lbPerdidaMotivo.Orden = Nothing
        Me.lbPerdidaMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbPerdidaMotivo.Size = New System.Drawing.Size(881, 33)
        Me.lbPerdidaMotivo.TabIndex = 18047
        Me.lbPerdidaMotivo.Tag1 = Nothing
        Me.lbPerdidaMotivo.TagObject = Nothing
        Me.lbPerdidaMotivo.TagObjectSize = Nothing
        Me.lbPerdidaMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbPerdidaMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbPerdidaMotivo.Texto = "MOTIVO"
        Me.lbPerdidaMotivo.TextoToolTip = ""
        Me.lbPerdidaMotivo.UsarToolTip = False
        Me.lbPerdidaMotivo.VerCero = False
        '
        'lbAluminioMotivo
        '
        Me.lbAluminioMotivo.Ajustar_Texto_Imagen = False
        Me.lbAluminioMotivo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbAluminioMotivo.Aplicar_Borde3D = False
        Me.lbAluminioMotivo.AplicarDegradado = False
        Me.lbAluminioMotivo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAluminioMotivo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAluminioMotivo.BevelWidth = 1
        Me.lbAluminioMotivo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAluminioMotivo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAluminioMotivo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAluminioMotivo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAluminioMotivo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAluminioMotivo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAluminioMotivo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAluminioMotivo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAluminioMotivo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbAluminioMotivo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAluminioMotivo.EspecialTecla = 0
        Me.lbAluminioMotivo.EspecialValor = Nothing
        Me.lbAluminioMotivo.EtiquetaEscalarPicture = False
        Me.lbAluminioMotivo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAluminioMotivo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAluminioMotivo.Font3D_Color = System.Drawing.Color.White
        Me.lbAluminioMotivo.ForeColor = System.Drawing.Color.Blue
        Me.lbAluminioMotivo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAluminioMotivo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAluminioMotivo.HabilitaCursorAbajo = True
        Me.lbAluminioMotivo.HabilitaCursorArriba = True
        Me.lbAluminioMotivo.HabilitaEnter = True
        Me.lbAluminioMotivo.HabilitaTab = False
        Me.lbAluminioMotivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAluminioMotivo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbAluminioMotivo.Location = New System.Drawing.Point(482, 205)
        Me.lbAluminioMotivo.Mascara = ""
        Me.lbAluminioMotivo.Multilinea = True
        Me.lbAluminioMotivo.Name = "lbAluminioMotivo"
        Me.lbAluminioMotivo.Orden = Nothing
        Me.lbAluminioMotivo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAluminioMotivo.Size = New System.Drawing.Size(881, 36)
        Me.lbAluminioMotivo.TabIndex = 18048
        Me.lbAluminioMotivo.Tag1 = Nothing
        Me.lbAluminioMotivo.TagObject = Nothing
        Me.lbAluminioMotivo.TagObjectSize = Nothing
        Me.lbAluminioMotivo.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbAluminioMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbAluminioMotivo.Texto = "MOTIVO"
        Me.lbAluminioMotivo.TextoToolTip = ""
        Me.lbAluminioMotivo.UsarToolTip = False
        Me.lbAluminioMotivo.VerCero = False
        '
        'TLTipoRechazo
        '
        Me.TLTipoRechazo.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TLTipoRechazo.ColumnCount = 1
        Me.TLTipoRechazo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLTipoRechazo.Controls.Add(Me.lbAtrasTipoRechazo, 0, 2)
        Me.TLTipoRechazo.Controls.Add(Me.lbTipoCarenado, 0, 1)
        Me.TLTipoRechazo.Controls.Add(Me.lbTipoAluminio, 0, 0)
        Me.TLTipoRechazo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TLTipoRechazo.Location = New System.Drawing.Point(0, 79)
        Me.TLTipoRechazo.Name = "TLTipoRechazo"
        Me.TLTipoRechazo.RowCount = 3
        Me.TLTipoRechazo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLTipoRechazo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLTipoRechazo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLTipoRechazo.Size = New System.Drawing.Size(1367, 389)
        Me.TLTipoRechazo.TabIndex = 18038
        '
        'lbTipoCarenado
        '
        Me.lbTipoCarenado.Ajustar_Texto_Imagen = False
        Me.lbTipoCarenado.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbTipoCarenado.Aplicar_Borde3D = False
        Me.lbTipoCarenado.AplicarDegradado = False
        Me.lbTipoCarenado.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTipoCarenado.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTipoCarenado.BevelWidth = 1
        Me.lbTipoCarenado.BorderColor = System.Drawing.SystemColors.Control
        Me.lbTipoCarenado.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbTipoCarenado.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbTipoCarenado.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbTipoCarenado.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbTipoCarenado.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbTipoCarenado.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbTipoCarenado.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbTipoCarenado.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbTipoCarenado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbTipoCarenado.EspecialTecla = 0
        Me.lbTipoCarenado.EspecialValor = Nothing
        Me.lbTipoCarenado.EtiquetaEscalarPicture = False
        Me.lbTipoCarenado.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTipoCarenado.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbTipoCarenado.Font3D_Color = System.Drawing.Color.White
        Me.lbTipoCarenado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTipoCarenado.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbTipoCarenado.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbTipoCarenado.HabilitaCursorAbajo = True
        Me.lbTipoCarenado.HabilitaCursorArriba = True
        Me.lbTipoCarenado.HabilitaEnter = True
        Me.lbTipoCarenado.HabilitaTab = False
        Me.lbTipoCarenado.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbTipoCarenado.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbTipoCarenado.Location = New System.Drawing.Point(4, 130)
        Me.lbTipoCarenado.Mascara = ""
        Me.lbTipoCarenado.Multilinea = True
        Me.lbTipoCarenado.Name = "lbTipoCarenado"
        Me.lbTipoCarenado.Orden = Nothing
        Me.lbTipoCarenado.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbTipoCarenado.Size = New System.Drawing.Size(1359, 128)
        Me.lbTipoCarenado.TabIndex = 18046
        Me.lbTipoCarenado.Tag1 = Nothing
        Me.lbTipoCarenado.TagObject = Nothing
        Me.lbTipoCarenado.TagObjectSize = Nothing
        Me.lbTipoCarenado.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbTipoCarenado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbTipoCarenado.Texto = "CARENADO"
        Me.lbTipoCarenado.TextoToolTip = ""
        Me.lbTipoCarenado.UsarToolTip = False
        Me.lbTipoCarenado.VerCero = False
        '
        'lbTipoAluminio
        '
        Me.lbTipoAluminio.Ajustar_Texto_Imagen = False
        Me.lbTipoAluminio.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lbTipoAluminio.Aplicar_Borde3D = False
        Me.lbTipoAluminio.AplicarDegradado = False
        Me.lbTipoAluminio.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTipoAluminio.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbTipoAluminio.BevelWidth = 1
        Me.lbTipoAluminio.BorderColor = System.Drawing.SystemColors.Control
        Me.lbTipoAluminio.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbTipoAluminio.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbTipoAluminio.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbTipoAluminio.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbTipoAluminio.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbTipoAluminio.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbTipoAluminio.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbTipoAluminio.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbTipoAluminio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbTipoAluminio.EspecialTecla = 0
        Me.lbTipoAluminio.EspecialValor = Nothing
        Me.lbTipoAluminio.EtiquetaEscalarPicture = False
        Me.lbTipoAluminio.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTipoAluminio.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbTipoAluminio.Font3D_Color = System.Drawing.Color.White
        Me.lbTipoAluminio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTipoAluminio.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbTipoAluminio.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbTipoAluminio.HabilitaCursorAbajo = True
        Me.lbTipoAluminio.HabilitaCursorArriba = True
        Me.lbTipoAluminio.HabilitaEnter = True
        Me.lbTipoAluminio.HabilitaTab = False
        Me.lbTipoAluminio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lbTipoAluminio.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lbTipoAluminio.Location = New System.Drawing.Point(4, 1)
        Me.lbTipoAluminio.Mascara = ""
        Me.lbTipoAluminio.Multilinea = True
        Me.lbTipoAluminio.Name = "lbTipoAluminio"
        Me.lbTipoAluminio.Orden = Nothing
        Me.lbTipoAluminio.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbTipoAluminio.Size = New System.Drawing.Size(1359, 128)
        Me.lbTipoAluminio.TabIndex = 18045
        Me.lbTipoAluminio.Tag1 = Nothing
        Me.lbTipoAluminio.TagObject = Nothing
        Me.lbTipoAluminio.TagObjectSize = Nothing
        Me.lbTipoAluminio.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lbTipoAluminio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbTipoAluminio.Texto = "ALUMINIO"
        Me.lbTipoAluminio.TextoToolTip = ""
        Me.lbTipoAluminio.UsarToolTip = False
        Me.lbTipoAluminio.VerCero = False
        '
        'TLBotones
        '
        Me.TLBotones.ColumnCount = 2
        Me.TLBotones.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLBotones.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLBotones.Controls.Add(Me.Btn_00, 0, 0)
        Me.TLBotones.Controls.Add(Me.Btn_01, 1, 0)
        Me.TLBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TLBotones.Location = New System.Drawing.Point(0, 603)
        Me.TLBotones.Name = "TLBotones"
        Me.TLBotones.RowCount = 1
        Me.TLBotones.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLBotones.Size = New System.Drawing.Size(1367, 159)
        Me.TLBotones.TabIndex = 18033
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 25)
        Me.Btn_00.BCargando = False
        Me.Btn_00.BevelWidth = 1
        Me.Btn_00.BotonEscalarPicture = False
        Me.Btn_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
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
        Me.Btn_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_00.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_00.ColorFuente = System.Drawing.Color.Black
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = True
        Me.Btn_00.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_00.EfectoHoverDefecto = False
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -25)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_00.Location = New System.Drawing.Point(3, 3)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(677, 153)
        Me.Btn_00.TabIndex = 18032
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(79.62597!, 29.4873!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(-2, 4, 43, 13)
        Me.Btn_00.Text = "Cancelar"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 25)
        Me.Btn_01.BCargando = False
        Me.Btn_01.BevelWidth = 1
        Me.Btn_01.BotonEscalarPicture = False
        Me.Btn_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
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
        Me.Btn_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_01.Color_Borde_Plano = System.Drawing.Color.Black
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
        Me.Btn_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_01.ColorFuente = System.Drawing.Color.Black
        Me.Btn_01.Control_Foco = Nothing
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = True
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = True
        Me.Btn_01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_01.EfectoHoverDefecto = False
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, -25)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(686, 3)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(678, 153)
        Me.Btn_01.TabIndex = 18031
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(254.882!, 46.91161!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(452, 91, 259, 46)
        Me.Btn_01.Text = "Grabar"
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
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
        Me.SicoLabel1.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoLabel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.SicoLabel1.EspecialTecla = 0
        Me.SicoLabel1.EspecialValor = Nothing
        Me.SicoLabel1.EtiquetaEscalarPicture = False
        Me.SicoLabel1.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel1.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel1.ForeColor = System.Drawing.Color.White
        Me.SicoLabel1.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel1.HabilitaCursorAbajo = True
        Me.SicoLabel1.HabilitaCursorArriba = True
        Me.SicoLabel1.HabilitaEnter = True
        Me.SicoLabel1.HabilitaTab = False
        Me.SicoLabel1.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Location = New System.Drawing.Point(0, 0)
        Me.SicoLabel1.Mascara = ""
        Me.SicoLabel1.Multilinea = False
        Me.SicoLabel1.Name = "SicoLabel1"
        Me.SicoLabel1.Orden = Nothing
        Me.SicoLabel1.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel1.Size = New System.Drawing.Size(1367, 79)
        Me.SicoLabel1.TabIndex = 18032
        Me.SicoLabel1.Tag1 = Nothing
        Me.SicoLabel1.TagObject = Nothing
        Me.SicoLabel1.TagObjectSize = Nothing
        Me.SicoLabel1.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoLabel1.Texto = "MOTIVO RECHAZO DEL TEST"
        Me.SicoLabel1.TextoToolTip = ""
        Me.SicoLabel1.UsarToolTip = False
        Me.SicoLabel1.VerCero = False
        '
        'imageList48x48
        '
        Me.imageList48x48.ImageStream = CType(resources.GetObject("imageList48x48.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList48x48.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList48x48.Images.SetKeyName(0, "CheckNo48x48.png")
        Me.imageList48x48.Images.SetKeyName(1, "CheckOk48x48.png")
        '
        'lbAtrasTipoRechazo
        '
        Me.lbAtrasTipoRechazo.Ajustar_Texto_Imagen = False
        Me.lbAtrasTipoRechazo.AjustesLocalizacionTexto = New System.Drawing.Point(50, 0)
        Me.lbAtrasTipoRechazo.Aplicar_Borde3D = False
        Me.lbAtrasTipoRechazo.AplicarDegradado = False
        Me.lbAtrasTipoRechazo.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAtrasTipoRechazo.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lbAtrasTipoRechazo.BevelWidth = 1
        Me.lbAtrasTipoRechazo.BorderColor = System.Drawing.SystemColors.Control
        Me.lbAtrasTipoRechazo.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lbAtrasTipoRechazo.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lbAtrasTipoRechazo.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lbAtrasTipoRechazo.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lbAtrasTipoRechazo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lbAtrasTipoRechazo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lbAtrasTipoRechazo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lbAtrasTipoRechazo.Color_Solido = System.Drawing.SystemColors.Control
        Me.lbAtrasTipoRechazo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAtrasTipoRechazo.EspecialTecla = 0
        Me.lbAtrasTipoRechazo.EspecialValor = Nothing
        Me.lbAtrasTipoRechazo.EtiquetaEscalarPicture = False
        Me.lbAtrasTipoRechazo.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAtrasTipoRechazo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lbAtrasTipoRechazo.Font3D_Color = System.Drawing.Color.White
        Me.lbAtrasTipoRechazo.ForeColor = System.Drawing.Color.Black
        Me.lbAtrasTipoRechazo.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lbAtrasTipoRechazo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lbAtrasTipoRechazo.HabilitaCursorAbajo = True
        Me.lbAtrasTipoRechazo.HabilitaCursorArriba = True
        Me.lbAtrasTipoRechazo.HabilitaEnter = True
        Me.lbAtrasTipoRechazo.HabilitaTab = False
        Me.lbAtrasTipoRechazo.Image = CType(resources.GetObject("lbAtrasTipoRechazo.Image"), System.Drawing.Image)
        Me.lbAtrasTipoRechazo.ImagenAjustesLocalizacion = New System.Drawing.Point(-100, 0)
        Me.lbAtrasTipoRechazo.Location = New System.Drawing.Point(4, 259)
        Me.lbAtrasTipoRechazo.Mascara = ""
        Me.lbAtrasTipoRechazo.Multilinea = True
        Me.lbAtrasTipoRechazo.Name = "lbAtrasTipoRechazo"
        Me.lbAtrasTipoRechazo.Orden = Nothing
        Me.lbAtrasTipoRechazo.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lbAtrasTipoRechazo.Size = New System.Drawing.Size(1359, 129)
        Me.lbAtrasTipoRechazo.TabIndex = 18047
        Me.lbAtrasTipoRechazo.Tag1 = Nothing
        Me.lbAtrasTipoRechazo.TagObject = Nothing
        Me.lbAtrasTipoRechazo.TagObjectSize = Nothing
        Me.lbAtrasTipoRechazo.TamanoImagen = New System.Drawing.Size(48, 48)
        Me.lbAtrasTipoRechazo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lbAtrasTipoRechazo.Texto = "ATRÁS"
        Me.lbAtrasTipoRechazo.TextoToolTip = ""
        Me.lbAtrasTipoRechazo.UsarToolTip = False
        Me.lbAtrasTipoRechazo.VerCero = False
        '
        'frmRechazoTest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1367, 762)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnImprimirEtiqueta)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Moveable = False
        Me.Name = "frmRechazoTest"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnImprimirEtiqueta.ResumeLayout(False)
        Me.TLMotivosCarenado.ResumeLayout(False)
        Me.TLMotivosAluminio.ResumeLayout(False)
        Me.TLTipoRechazo.ResumeLayout(False)
        Me.TLBotones.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnImprimirEtiqueta As Panel
    Friend WithEvents lbFuga As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbTierra As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents TLBotones As TableLayoutPanel
    Private WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents SicoLabel1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents TLMotivosAluminio As TableLayoutPanel
    Friend WithEvents lbFugaMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbTierraMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Private WithEvents imageList48x48 As ImageList
    Friend WithEvents lbPotencia As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbRigidez As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAislamiento As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbPotenciaMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAislamientoMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbRigidezMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents TLTipoRechazo As TableLayoutPanel
    Friend WithEvents lbTipoCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbTipoAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents TLMotivosCarenado As TableLayoutPanel
    Friend WithEvents cmbConceptosRechazo As ComboBox
    Friend WithEvents lbAluminioMal As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbPerdidaAceite As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbPerdidaMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAluminioMotivo As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents lbAtrasTipoRechazo As SicontrolesWindowsNET.Etiqueta.SicoLabel
End Class
