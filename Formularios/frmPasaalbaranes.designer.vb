<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPasaalbaranes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPasaalbaranes))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.SicoPanel1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.SicoLabel8 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SicoLabel4 = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.PGB = New System.Windows.Forms.ProgressBar()
        Me.Actual = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Total = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Mensaje = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.List1 = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'SicoPanel1
        '
        Me.SicoPanel1.Ajustar_Fondo = False
        Me.SicoPanel1.Ajustar_Texto_Imagen = False
        Me.SicoPanel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel1.AutoCentrado = False
        Me.SicoPanel1.BackColor = System.Drawing.SystemColors.Control
        Me.SicoPanel1.BCargando = False
        Me.SicoPanel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.SicoPanel1.BevelWidth = 0
        Me.SicoPanel1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel1.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel1.Color_Solido = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SicoPanel1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel1.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel1.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel1.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.ForeColor = System.Drawing.Color.White
        Me.SicoPanel1.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel1.FormAnchoBarra = 20
        Me.SicoPanel1.FormBotonCerrar = False
        Me.SicoPanel1.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel1.GradosGiro_Texto = 0!
        Me.SicoPanel1.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.Location = New System.Drawing.Point(6, 10)
        Me.SicoPanel1.Multilinea = True
        Me.SicoPanel1.Name = "SicoPanel1"
        Me.SicoPanel1.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel1.Personalizado = Nothing
        Me.SicoPanel1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel1.SimilForm = False
        Me.SicoPanel1.Size = New System.Drawing.Size(584, 53)
        Me.SicoPanel1.StreechImagen = False
        Me.SicoPanel1.TabIndex = 15126
        Me.SicoPanel1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoPanel1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.SicoPanel1.Texto = " ANTES DE EJECUTAR ESTE PROCESO ASEGURESE QUE NO HAY NADIE TRABAJANDO EN OTRO TER" &
    "MINAL"
        Me.SicoPanel1.Texto_SimilForm = ""
        Me.SicoPanel1.Timer_Activo = False
        Me.SicoPanel1.Timer_Tiempo = 500
        Me.SicoPanel1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'SicoLabel8
        '
        Me.SicoLabel8.Ajustar_Texto_Imagen = False
        Me.SicoLabel8.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel8.Aplicar_Borde3D = False
        Me.SicoLabel8.AplicarDegradado = False
        Me.SicoLabel8.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel8.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel8.BevelWidth = 1
        Me.SicoLabel8.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel8.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel8.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel8.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel8.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel8.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel8.EspecialTecla = 0
        Me.SicoLabel8.EspecialValor = Nothing
        Me.SicoLabel8.EtiquetaEscalarPicture = False
        Me.SicoLabel8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel8.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel8.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel8.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel8.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel8.HabilitaCursorAbajo = True
        Me.SicoLabel8.HabilitaCursorArriba = True
        Me.SicoLabel8.HabilitaEnter = True
        Me.SicoLabel8.HabilitaTab = False
        Me.SicoLabel8.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel8.Location = New System.Drawing.Point(409, 111)
        Me.SicoLabel8.Mascara = ""
        Me.SicoLabel8.Multilinea = False
        Me.SicoLabel8.Name = "SicoLabel8"
        Me.SicoLabel8.Orden = Nothing
        Me.SicoLabel8.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel8.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoLabel8.Size = New System.Drawing.Size(99, 20)
        Me.SicoLabel8.TabIndex = 15176
        Me.SicoLabel8.Tag1 = Nothing
        Me.SicoLabel8.TagObject = Nothing
        Me.SicoLabel8.TagObjectSize = Nothing
        Me.SicoLabel8.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoLabel8.Texto = "Registro Actual"
        Me.SicoLabel8.TextoToolTip = ""
        Me.SicoLabel8.UsarToolTip = False
        Me.SicoLabel8.VerCero = False
        '
        'SicoLabel4
        '
        Me.SicoLabel4.Ajustar_Texto_Imagen = False
        Me.SicoLabel4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoLabel4.Aplicar_Borde3D = False
        Me.SicoLabel4.AplicarDegradado = False
        Me.SicoLabel4.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel4.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoLabel4.BevelWidth = 1
        Me.SicoLabel4.BorderColor = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.SicoLabel4.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.SicoLabel4.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.SicoLabel4.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.SicoLabel4.Color_Degradado_Ini = System.Drawing.Color.White
        Me.SicoLabel4.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoLabel4.EspecialTecla = 0
        Me.SicoLabel4.EspecialValor = Nothing
        Me.SicoLabel4.EtiquetaEscalarPicture = False
        Me.SicoLabel4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoLabel4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoLabel4.Font3D_Color = System.Drawing.Color.White
        Me.SicoLabel4.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.SicoLabel4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.SicoLabel4.HabilitaCursorAbajo = True
        Me.SicoLabel4.HabilitaCursorArriba = True
        Me.SicoLabel4.HabilitaEnter = True
        Me.SicoLabel4.HabilitaTab = False
        Me.SicoLabel4.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.SicoLabel4.Location = New System.Drawing.Point(7, 111)
        Me.SicoLabel4.Mascara = ""
        Me.SicoLabel4.Multilinea = False
        Me.SicoLabel4.Name = "SicoLabel4"
        Me.SicoLabel4.Orden = Nothing
        Me.SicoLabel4.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.SicoLabel4.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.SicoLabel4.Size = New System.Drawing.Size(99, 20)
        Me.SicoLabel4.TabIndex = 15175
        Me.SicoLabel4.Tag1 = Nothing
        Me.SicoLabel4.TagObject = Nothing
        Me.SicoLabel4.TagObjectSize = Nothing
        Me.SicoLabel4.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.SicoLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoLabel4.Texto = "Total Registros"
        Me.SicoLabel4.TextoToolTip = ""
        Me.SicoLabel4.UsarToolTip = False
        Me.SicoLabel4.VerCero = False
        '
        'PGB
        '
        Me.PGB.Location = New System.Drawing.Point(7, 137)
        Me.PGB.Name = "PGB"
        Me.PGB.Size = New System.Drawing.Size(581, 24)
        Me.PGB.TabIndex = 15174
        '
        'Actual
        '
        Me.Actual.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Actual.Ajusta_Alto_Boton = True
        Me.Actual.Ajustar_Texto_Imagen = False
        Me.Actual.AjustarDerechaPerderFoco = True
        Me.Actual.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Actual.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Actual.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Actual.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Actual.BackColorTexto = System.Drawing.SystemColors.ControlText
        Me.Actual.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Actual.BevelWidth_Boton = 1
        Me.Actual.BotonBusqueda = False
        Me.Actual.BotonEscalarPicture = False
        Me.Actual.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Actual.BotonHeight = 35
        Me.Actual.BotonPicture = Nothing
        Me.Actual.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Actual.BotonSeparacion = 2
        Me.Actual.BotonSiempreVisible = False
        Me.Actual.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Actual.BotonWidth = 25
        Me.Actual.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Actual.CambioSentidoDegradado = 0
        Me.Actual.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Actual.CaretaAlto = 13
        Me.Actual.CaretaAncho = 1
        Me.Actual.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Actual.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Actual.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Actual.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Actual.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Actual.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Actual.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Actual.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Actual.Color_Solido = System.Drawing.SystemColors.Control
        Me.Actual.Control_Foco_Boton = Nothing
        Me.Actual.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Actual.Control_Foco_Texto = Nothing
        Me.Actual.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Actual.Cursor = System.Windows.Forms.Cursors.Default
        Me.Actual.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Actual.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Actual.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Actual.Dibujar_Efecto_Hover_Boton = True
        Me.Actual.Dibujar_Efecto_Presionado_Boton = True
        Me.Actual.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Actual.EfectoHoverDefecto = True
        Me.Actual.EfectoPresionadoDefecto = True
        Me.Actual.EOLTab = False
        Me.Actual.EspecialTecla = 0
        Me.Actual.EspecialValor = Nothing
        Me.Actual.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Actual.FocusSelect = True
        Me.Actual.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Actual.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Actual.Font3D_Color = System.Drawing.Color.White
        Me.Actual.ForeColor = System.Drawing.Color.Red
        Me.Actual.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Actual.ForeColorTextoDisabled = System.Drawing.Color.Red
        Me.Actual.HabilitaCursorAbajo = True
        Me.Actual.HabilitaCursorArriba = True
        Me.Actual.HabilitaEnter = False
        Me.Actual.HabilitaTab = True
        Me.Actual.HeightAutoajuste = False
        Me.Actual.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Actual.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Actual.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Actual.InactiveBorderColor = System.Drawing.Color.Black
        Me.Actual.Insert = False
        Me.Actual.Location = New System.Drawing.Point(511, 111)
        Me.Actual.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Actual.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Actual.MaxLength = 5
        Me.Actual.MaxLengthAutoAjuste = False
        Me.Actual.MuestraFoco_Boton = True
        Me.Actual.Multilinea_Boton = False
        Me.Actual.Name = "Actual"
        Me.Actual.NumDecimales = 0
        Me.Actual.NumEnteros = 5
        Me.Actual.Obligatorio = False
        Me.Actual.Parent = Nothing
        Me.Actual.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Actual.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Actual.ReadOnly = False
        Me.Actual.SelectionLenght_Texto = 0
        Me.Actual.SelectionStart_Texto = 0
        Me.Actual.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Actual.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Actual.SepDecimales = ","
        Me.Actual.SepMiles = "."
        Me.Actual.Size = New System.Drawing.Size(78, 20)
        Me.Actual.TabIndex = 15173
        Me.Actual.TabStop = False
        Me.Actual.Tag1 = Nothing
        Me.Actual.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Actual.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Actual.Texto_Boton = "..."
        Me.Actual.Texto_Enabled = False
        Me.Actual.VacioValorPorDefecto = Nothing
        Me.Actual.ValorDecimal = "0"
        Me.Actual.Value = 0R
        Me.Actual.VerCero = False
        '
        'Total
        '
        Me.Total.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Total.Ajusta_Alto_Boton = True
        Me.Total.Ajustar_Texto_Imagen = False
        Me.Total.AjustarDerechaPerderFoco = True
        Me.Total.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Total.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Total.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Total.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Total.BackColorTexto = System.Drawing.SystemColors.ControlText
        Me.Total.BackColorTextoDisabled = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Total.BevelWidth_Boton = 1
        Me.Total.BotonBusqueda = False
        Me.Total.BotonEscalarPicture = False
        Me.Total.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Total.BotonHeight = 35
        Me.Total.BotonPicture = Nothing
        Me.Total.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Total.BotonSeparacion = 2
        Me.Total.BotonSiempreVisible = False
        Me.Total.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Total.BotonWidth = 25
        Me.Total.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Total.CambioSentidoDegradado = 0
        Me.Total.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Total.CaretaAlto = 13
        Me.Total.CaretaAncho = 1
        Me.Total.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Total.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Total.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Total.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Total.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Total.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Total.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Total.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Total.Color_Solido = System.Drawing.SystemColors.Control
        Me.Total.Control_Foco_Boton = Nothing
        Me.Total.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Total.Control_Foco_Texto = Nothing
        Me.Total.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Total.Cursor = System.Windows.Forms.Cursors.Default
        Me.Total.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Total.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Total.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Total.Dibujar_Efecto_Hover_Boton = True
        Me.Total.Dibujar_Efecto_Presionado_Boton = True
        Me.Total.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Total.EfectoHoverDefecto = True
        Me.Total.EfectoPresionadoDefecto = True
        Me.Total.EOLTab = False
        Me.Total.EspecialTecla = 0
        Me.Total.EspecialValor = Nothing
        Me.Total.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Total.FocusSelect = True
        Me.Total.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Total.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Total.Font3D_Color = System.Drawing.Color.White
        Me.Total.ForeColor = System.Drawing.Color.Red
        Me.Total.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Total.ForeColorTextoDisabled = System.Drawing.Color.Red
        Me.Total.HabilitaCursorAbajo = True
        Me.Total.HabilitaCursorArriba = True
        Me.Total.HabilitaEnter = False
        Me.Total.HabilitaTab = True
        Me.Total.HeightAutoajuste = False
        Me.Total.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Total.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Total.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Total.InactiveBorderColor = System.Drawing.Color.Black
        Me.Total.Insert = False
        Me.Total.Location = New System.Drawing.Point(109, 111)
        Me.Total.MargenTexto = New System.Drawing.Size(0, 0)
        Me.Total.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Total.MaxLength = 5
        Me.Total.MaxLengthAutoAjuste = False
        Me.Total.MuestraFoco_Boton = True
        Me.Total.Multilinea_Boton = False
        Me.Total.Name = "Total"
        Me.Total.NumDecimales = 0
        Me.Total.NumEnteros = 5
        Me.Total.Obligatorio = False
        Me.Total.Parent = Nothing
        Me.Total.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Total.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Total.ReadOnly = False
        Me.Total.SelectionLenght_Texto = 0
        Me.Total.SelectionStart_Texto = 0
        Me.Total.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Total.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Total.SepDecimales = ","
        Me.Total.SepMiles = "."
        Me.Total.Size = New System.Drawing.Size(78, 20)
        Me.Total.TabIndex = 15172
        Me.Total.TabStop = False
        Me.Total.Tag1 = Nothing
        Me.Total.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Total.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Total.Texto_Boton = "..."
        Me.Total.Texto_Enabled = False
        Me.Total.VacioValorPorDefecto = Nothing
        Me.Total.ValorDecimal = "0"
        Me.Total.Value = 0R
        Me.Total.VerCero = False
        '
        'Mensaje
        '
        Me.Mensaje.Ajustar_Fondo = False
        Me.Mensaje.Ajustar_Texto_Imagen = False
        Me.Mensaje.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Mensaje.AutoCentrado = False
        Me.Mensaje.BackColor = System.Drawing.SystemColors.Control
        Me.Mensaje.BCargando = False
        Me.Mensaje.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.Mensaje.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.Mensaje.BevelWidth = 0
        Me.Mensaje.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Mensaje.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.Mensaje.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Mensaje.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Mensaje.Color_Solido = System.Drawing.SystemColors.Control
        Me.Mensaje.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.Mensaje.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mensaje.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Mensaje.Font3D_Color = System.Drawing.Color.Empty
        Me.Mensaje.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mensaje.FontCaption_Color = System.Drawing.Color.White
        Me.Mensaje.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mensaje.ForeColor = System.Drawing.Color.Red
        Me.Mensaje.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.Mensaje.FormAnchoBarra = 20
        Me.Mensaje.FormBotonCerrar = False
        Me.Mensaje.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.Mensaje.GradosGiro_Texto = 0!
        Me.Mensaje.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.Mensaje.Location = New System.Drawing.Point(6, 77)
        Me.Mensaje.Multilinea = False
        Me.Mensaje.Name = "Mensaje"
        Me.Mensaje.Outline = SicontrolesWindowsNET.eOutlineLabel.PanelOL_Externo
        Me.Mensaje.Padding = New System.Windows.Forms.Padding(1)
        Me.Mensaje.Personalizado = Nothing
        Me.Mensaje.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Mensaje.SimilForm = False
        Me.Mensaje.Size = New System.Drawing.Size(584, 28)
        Me.Mensaje.StreechImagen = False
        Me.Mensaje.TabIndex = 15177
        Me.Mensaje.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.Mensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Mensaje.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Mensaje.Texto = ""
        Me.Mensaje.Texto_SimilForm = ""
        Me.Mensaje.Timer_Activo = False
        Me.Mensaje.Timer_Tiempo = 500
        Me.Mensaje.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Btn_01.BCargando = False
        Me.Btn_01.BevelWidth = 2
        Me.Btn_01.BotonEscalarPicture = False
        Me.Btn_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_01.Dibujar_Efecto_Hover = True
        Me.Btn_01.Dibujar_Efecto_Presionado = True
        Me.Btn_01.DibujarBorde = False
        Me.Btn_01.EfectoHoverDefecto = False
        Me.Btn_01.EfectoPresionadoDefecto = True
        Me.Btn_01.EspecialTecla = 0
        Me.Btn_01.EspecialValor = Nothing
        Me.Btn_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_01.Location = New System.Drawing.Point(497, 189)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = False
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(91, 30)
        Me.Btn_01.TabIndex = 15179
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(39.01871!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(22, 8, 44, 13)
        Me.Btn_01.Text = "   &Fin"
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Btn_00.BCargando = False
        Me.Btn_00.BevelWidth = 2
        Me.Btn_00.BotonEscalarPicture = False
        Me.Btn_00.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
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
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = False
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = False
        Me.Btn_00.EfectoHoverDefecto = False
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = True
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_00.Location = New System.Drawing.Point(369, 189)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(122, 30)
        Me.Btn_00.TabIndex = 15178
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(51.47965!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(7, 8, 56, 13)
        Me.Btn_00.Text = "     &Pasa Albaranes"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'List1
        '
        Me.List1.FormattingEnabled = True
        Me.List1.Location = New System.Drawing.Point(632, 13)
        Me.List1.Name = "List1"
        Me.List1.Size = New System.Drawing.Size(309, 199)
        Me.List1.TabIndex = 15182
        '
        'frmPasaalbaranes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(599, 225)
        Me.Controls.Add(Me.List1)
        Me.Controls.Add(Me.Btn_01)
        Me.Controls.Add(Me.Btn_00)
        Me.Controls.Add(Me.Mensaje)
        Me.Controls.Add(Me.SicoLabel8)
        Me.Controls.Add(Me.SicoLabel4)
        Me.Controls.Add(Me.PGB)
        Me.Controls.Add(Me.Actual)
        Me.Controls.Add(Me.Total)
        Me.Controls.Add(Me.SicoPanel1)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmPasaalbaranes"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pasa Albaranes de un Año a Otro"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents SicoPanel1 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoLabel8 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents SicoLabel4 As SicontrolesWindowsNET.Etiqueta.SicoLabel
    Friend WithEvents PGB As ProgressBar
    Friend WithEvents Actual As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Total As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Mensaje As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents List1 As ListBox
End Class
