<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConfigEtiquetaEmisores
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConfigEtiquetaEmisores))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Alf_04 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_03 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_05 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_08 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_07 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_06 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.FileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.FolderDialog = New System.Windows.Forms.FolderBrowserDialog()
        Me.pnAluminios = New System.Windows.Forms.Panel()
        Me.Teclado = New SicontrolesWindowsNET.Teclado.SICOTecladoTactil()
        Me.grpDiseñoEti = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.TLBotonera = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnAluminios.SuspendLayout()
        Me.grpDiseñoEti.SuspendLayout()
        Me.TLBotonera.SuspendLayout()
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
        'Alf_04
        '
        Me.Alf_04.A_Mayusculas = False
        Me.Alf_04.A_Minusculas = False
        Me.Alf_04.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_04.AdmitirBlancos = False
        Me.Alf_04.AdmitirLetras = False
        Me.Alf_04.AdmitirNumeros = True
        Me.Alf_04.Ajusta_Alto_Boton = True
        Me.Alf_04.Ajustar_Texto_Imagen = False
        Me.Alf_04.AjustarAnchoCajaSinBoton = True
        Me.Alf_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_04.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_04.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_04.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_04.BackColorTexto = System.Drawing.Color.White
        Me.Alf_04.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_04.BevelWidth_Boton = 2
        Me.Alf_04.BotonBusqueda = False
        Me.Alf_04.BotonEscalarPicture = False
        Me.Alf_04.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_04.BotonHeight = 18
        Me.Alf_04.BotonPicture = CType(resources.GetObject("Alf_04.BotonPicture"), System.Drawing.Image)
        Me.Alf_04.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_04.BotonSeparacion = 1
        Me.Alf_04.BotonSiempreVisible = True
        Me.Alf_04.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_04.BotonWidth = 22
        Me.Alf_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_04.CambioSentidoDegradado = 0
        Me.Alf_04.CaracterRellenar = ""
        Me.Alf_04.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_04.CaretaAlto = 13
        Me.Alf_04.CaretaAncho = 5
        Me.Alf_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_04.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_04.Control_Foco_Boton = Nothing
        Me.Alf_04.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_04.Control_Foco_Texto = Nothing
        Me.Alf_04.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_04.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_04.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_04.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_04.EfectoHoverDefecto = True
        Me.Alf_04.EfectoPresionadoDefecto = True
        Me.Alf_04.EOLTab = False
        Me.Alf_04.EspecialTecla = 0
        Me.Alf_04.EspecialValor = ""
        Me.Alf_04.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_04.FocusSelect = False
        Me.Alf_04.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_04.Font3D_Color = System.Drawing.Color.White
        Me.Alf_04.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_04.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_04.HabilitaCursorAbajo = True
        Me.Alf_04.HabilitaCursorArriba = True
        Me.Alf_04.HabilitaEnter = True
        Me.Alf_04.HabilitaTab = False
        Me.Alf_04.HeightAutoajuste = False
        Me.Alf_04.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_04.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_04.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_04.Insert = False
        Me.Alf_04.Location = New System.Drawing.Point(173, 130)
        Me.Alf_04.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_04.MaxLength = 3
        Me.Alf_04.MaxLengthAutoAjuste = False
        Me.Alf_04.MuestraFoco_Boton = True
        Me.Alf_04.Multilinea_Boton = False
        Me.Alf_04.Name = "Alf_04"
        Me.Alf_04.Obligatorio = False
        Me.Alf_04.Parent = Nothing
        Me.Alf_04.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_04.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_04.ReadOnly = False
        Me.Alf_04.RellenarConCaracteres = False
        Me.Alf_04.RellenarPorDelante = False
        Me.Alf_04.SelectionLenght_Texto = 0
        Me.Alf_04.SelectionStart_Texto = 0
        Me.Alf_04.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_04.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_04.SinFiltro = False
        Me.Alf_04.Size = New System.Drawing.Size(60, 48)
        Me.Alf_04.TabIndex = 4
        Me.Alf_04.TablaCaracteres = ""
        Me.Alf_04.Tag1 = Nothing
        Me.Alf_04.Text = "256"
        Me.Alf_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_04.Texto_Boton = ""
        Me.Alf_04.Texto_Enabled = True
        Me.Alf_04.TextoToolTip = ""
        Me.Alf_04.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_04, "F2 - Búsqueda")
        Me.Alf_04.UsarToolTip = False
        Me.Alf_04.UsarToolTipBoton = False
        Me.Alf_04.UtilizarTablaCaracteres = False
        Me.Alf_04.VacioValorPorDefecto = Nothing
        '
        'Alf_03
        '
        Me.Alf_03.A_Mayusculas = False
        Me.Alf_03.A_Minusculas = False
        Me.Alf_03.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_03.AdmitirBlancos = False
        Me.Alf_03.AdmitirLetras = False
        Me.Alf_03.AdmitirNumeros = True
        Me.Alf_03.Ajusta_Alto_Boton = True
        Me.Alf_03.Ajustar_Texto_Imagen = False
        Me.Alf_03.AjustarAnchoCajaSinBoton = True
        Me.Alf_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_03.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_03.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_03.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_03.BackColorTexto = System.Drawing.Color.White
        Me.Alf_03.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_03.BevelWidth_Boton = 2
        Me.Alf_03.BotonBusqueda = False
        Me.Alf_03.BotonEscalarPicture = False
        Me.Alf_03.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_03.BotonHeight = 18
        Me.Alf_03.BotonPicture = CType(resources.GetObject("Alf_03.BotonPicture"), System.Drawing.Image)
        Me.Alf_03.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_03.BotonSeparacion = 1
        Me.Alf_03.BotonSiempreVisible = True
        Me.Alf_03.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_03.BotonWidth = 22
        Me.Alf_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_03.CambioSentidoDegradado = 0
        Me.Alf_03.CaracterRellenar = ""
        Me.Alf_03.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_03.CaretaAlto = 13
        Me.Alf_03.CaretaAncho = 5
        Me.Alf_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_03.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_03.Control_Foco_Boton = Nothing
        Me.Alf_03.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_03.Control_Foco_Texto = Nothing
        Me.Alf_03.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_03.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_03.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_03.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_03.EfectoHoverDefecto = True
        Me.Alf_03.EfectoPresionadoDefecto = True
        Me.Alf_03.EOLTab = False
        Me.Alf_03.EspecialTecla = 0
        Me.Alf_03.EspecialValor = ""
        Me.Alf_03.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_03.FocusSelect = False
        Me.Alf_03.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_03.Font3D_Color = System.Drawing.Color.White
        Me.Alf_03.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_03.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_03.HabilitaCursorAbajo = True
        Me.Alf_03.HabilitaCursorArriba = True
        Me.Alf_03.HabilitaEnter = True
        Me.Alf_03.HabilitaTab = False
        Me.Alf_03.HeightAutoajuste = False
        Me.Alf_03.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_03.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_03.Insert = False
        Me.Alf_03.Location = New System.Drawing.Point(110, 130)
        Me.Alf_03.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_03.MaxLength = 3
        Me.Alf_03.MaxLengthAutoAjuste = False
        Me.Alf_03.MuestraFoco_Boton = True
        Me.Alf_03.Multilinea_Boton = False
        Me.Alf_03.Name = "Alf_03"
        Me.Alf_03.Obligatorio = False
        Me.Alf_03.Parent = Nothing
        Me.Alf_03.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_03.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_03.ReadOnly = False
        Me.Alf_03.RellenarConCaracteres = False
        Me.Alf_03.RellenarPorDelante = False
        Me.Alf_03.SelectionLenght_Texto = 0
        Me.Alf_03.SelectionStart_Texto = 0
        Me.Alf_03.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_03.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_03.SinFiltro = False
        Me.Alf_03.Size = New System.Drawing.Size(60, 48)
        Me.Alf_03.TabIndex = 3
        Me.Alf_03.TablaCaracteres = ""
        Me.Alf_03.Tag1 = Nothing
        Me.Alf_03.Text = "256"
        Me.Alf_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.Texto_Boton = ""
        Me.Alf_03.Texto_Enabled = True
        Me.Alf_03.TextoToolTip = ""
        Me.Alf_03.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_03, "F2 - Búsqueda")
        Me.Alf_03.UsarToolTip = False
        Me.Alf_03.UsarToolTipBoton = False
        Me.Alf_03.UtilizarTablaCaracteres = False
        Me.Alf_03.VacioValorPorDefecto = Nothing
        '
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = False
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = False
        Me.Alf_01.AdmitirLetras = False
        Me.Alf_01.AdmitirNumeros = True
        Me.Alf_01.Ajusta_Alto_Boton = True
        Me.Alf_01.Ajustar_Texto_Imagen = False
        Me.Alf_01.AjustarAnchoCajaSinBoton = True
        Me.Alf_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_01.BackColorTexto = System.Drawing.Color.White
        Me.Alf_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_01.BevelWidth_Boton = 2
        Me.Alf_01.BotonBusqueda = False
        Me.Alf_01.BotonEscalarPicture = False
        Me.Alf_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_01.BotonHeight = 18
        Me.Alf_01.BotonPicture = CType(resources.GetObject("Alf_01.BotonPicture"), System.Drawing.Image)
        Me.Alf_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_01.BotonSeparacion = 1
        Me.Alf_01.BotonSiempreVisible = True
        Me.Alf_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_01.BotonWidth = 22
        Me.Alf_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_01.CambioSentidoDegradado = 0
        Me.Alf_01.CaracterRellenar = ""
        Me.Alf_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_01.CaretaAlto = 13
        Me.Alf_01.CaretaAncho = 5
        Me.Alf_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_01.Control_Foco_Boton = Nothing
        Me.Alf_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_01.Control_Foco_Texto = Nothing
        Me.Alf_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_01.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_01.EfectoHoverDefecto = True
        Me.Alf_01.EfectoPresionadoDefecto = True
        Me.Alf_01.EOLTab = False
        Me.Alf_01.EspecialTecla = 0
        Me.Alf_01.EspecialValor = ""
        Me.Alf_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_01.FocusSelect = False
        Me.Alf_01.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_01.Font3D_Color = System.Drawing.Color.White
        Me.Alf_01.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_01.HabilitaCursorAbajo = True
        Me.Alf_01.HabilitaCursorArriba = True
        Me.Alf_01.HabilitaEnter = True
        Me.Alf_01.HabilitaTab = False
        Me.Alf_01.HeightAutoajuste = False
        Me.Alf_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(173, 79)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 3
        Me.Alf_01.MaxLengthAutoAjuste = False
        Me.Alf_01.MuestraFoco_Boton = True
        Me.Alf_01.Multilinea_Boton = False
        Me.Alf_01.Name = "Alf_01"
        Me.Alf_01.Obligatorio = False
        Me.Alf_01.Parent = Nothing
        Me.Alf_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_01.ReadOnly = False
        Me.Alf_01.RellenarConCaracteres = False
        Me.Alf_01.RellenarPorDelante = False
        Me.Alf_01.SelectionLenght_Texto = 0
        Me.Alf_01.SelectionStart_Texto = 0
        Me.Alf_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_01.SinFiltro = False
        Me.Alf_01.Size = New System.Drawing.Size(60, 48)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = Nothing
        Me.Alf_01.Text = "256"
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = ""
        Me.Alf_01.Texto_Enabled = True
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_01, "F2 - Búsqueda")
        Me.Alf_01.UsarToolTip = False
        Me.Alf_01.UsarToolTipBoton = False
        Me.Alf_01.UtilizarTablaCaracteres = False
        Me.Alf_01.VacioValorPorDefecto = Nothing
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = False
        Me.Alf_00.A_Minusculas = False
        Me.Alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_00.AdmitirBlancos = False
        Me.Alf_00.AdmitirLetras = False
        Me.Alf_00.AdmitirNumeros = True
        Me.Alf_00.Ajusta_Alto_Boton = True
        Me.Alf_00.Ajustar_Texto_Imagen = False
        Me.Alf_00.AjustarAnchoCajaSinBoton = True
        Me.Alf_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_00.BackColorTexto = System.Drawing.Color.White
        Me.Alf_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_00.BevelWidth_Boton = 2
        Me.Alf_00.BotonBusqueda = False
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
        Me.Alf_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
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
        Me.Alf_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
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
        Me.Alf_00.EspecialTecla = 0
        Me.Alf_00.EspecialValor = ""
        Me.Alf_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_00.FocusSelect = False
        Me.Alf_00.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_00.Font3D_Color = System.Drawing.Color.White
        Me.Alf_00.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_00.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_00.HabilitaCursorAbajo = True
        Me.Alf_00.HabilitaCursorArriba = True
        Me.Alf_00.HabilitaEnter = True
        Me.Alf_00.HabilitaTab = False
        Me.Alf_00.HeightAutoajuste = False
        Me.Alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(110, 79)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 3
        Me.Alf_00.MaxLengthAutoAjuste = False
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
        Me.Alf_00.SinFiltro = False
        Me.Alf_00.Size = New System.Drawing.Size(60, 48)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = Nothing
        Me.Alf_00.Text = "256"
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = ""
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_00, "F2 - Búsqueda")
        Me.Alf_00.UsarToolTip = False
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = False
        Me.Alf_00.VacioValorPorDefecto = Nothing
        '
        'Alf_02
        '
        Me.Alf_02.A_Mayusculas = False
        Me.Alf_02.A_Minusculas = False
        Me.Alf_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_02.AdmitirBlancos = False
        Me.Alf_02.AdmitirLetras = False
        Me.Alf_02.AdmitirNumeros = True
        Me.Alf_02.Ajusta_Alto_Boton = True
        Me.Alf_02.Ajustar_Texto_Imagen = False
        Me.Alf_02.AjustarAnchoCajaSinBoton = True
        Me.Alf_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_02.BackColorTexto = System.Drawing.Color.White
        Me.Alf_02.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_02.BevelWidth_Boton = 2
        Me.Alf_02.BotonBusqueda = False
        Me.Alf_02.BotonEscalarPicture = False
        Me.Alf_02.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_02.BotonHeight = 18
        Me.Alf_02.BotonPicture = CType(resources.GetObject("Alf_02.BotonPicture"), System.Drawing.Image)
        Me.Alf_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_02.BotonSeparacion = 1
        Me.Alf_02.BotonSiempreVisible = True
        Me.Alf_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_02.BotonWidth = 22
        Me.Alf_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_02.CambioSentidoDegradado = 0
        Me.Alf_02.CaracterRellenar = ""
        Me.Alf_02.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_02.CaretaAlto = 13
        Me.Alf_02.CaretaAncho = 5
        Me.Alf_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_02.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_02.Control_Foco_Boton = Nothing
        Me.Alf_02.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_02.Control_Foco_Texto = Nothing
        Me.Alf_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_02.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_02.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_02.EfectoHoverDefecto = True
        Me.Alf_02.EfectoPresionadoDefecto = True
        Me.Alf_02.EOLTab = False
        Me.Alf_02.EspecialTecla = 0
        Me.Alf_02.EspecialValor = ""
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = False
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_02.HabilitaCursorAbajo = True
        Me.Alf_02.HabilitaCursorArriba = True
        Me.Alf_02.HabilitaEnter = True
        Me.Alf_02.HabilitaTab = False
        Me.Alf_02.HeightAutoajuste = False
        Me.Alf_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(236, 79)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 2
        Me.Alf_02.MaxLengthAutoAjuste = False
        Me.Alf_02.MuestraFoco_Boton = True
        Me.Alf_02.Multilinea_Boton = False
        Me.Alf_02.Name = "Alf_02"
        Me.Alf_02.Obligatorio = False
        Me.Alf_02.Parent = Nothing
        Me.Alf_02.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_02.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_02.ReadOnly = False
        Me.Alf_02.RellenarConCaracteres = False
        Me.Alf_02.RellenarPorDelante = False
        Me.Alf_02.SelectionLenght_Texto = 0
        Me.Alf_02.SelectionStart_Texto = 0
        Me.Alf_02.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_02.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_02.SinFiltro = False
        Me.Alf_02.Size = New System.Drawing.Size(60, 48)
        Me.Alf_02.TabIndex = 2
        Me.Alf_02.TablaCaracteres = ""
        Me.Alf_02.Tag1 = Nothing
        Me.Alf_02.Text = "99"
        Me.Alf_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.Texto_Boton = ""
        Me.Alf_02.Texto_Enabled = True
        Me.Alf_02.TextoToolTip = ""
        Me.Alf_02.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_02, "F2 - Búsqueda")
        Me.Alf_02.UsarToolTip = False
        Me.Alf_02.UsarToolTipBoton = False
        Me.Alf_02.UtilizarTablaCaracteres = False
        Me.Alf_02.VacioValorPorDefecto = Nothing
        '
        'Alf_05
        '
        Me.Alf_05.A_Mayusculas = False
        Me.Alf_05.A_Minusculas = False
        Me.Alf_05.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_05.AdmitirBlancos = False
        Me.Alf_05.AdmitirLetras = False
        Me.Alf_05.AdmitirNumeros = True
        Me.Alf_05.Ajusta_Alto_Boton = True
        Me.Alf_05.Ajustar_Texto_Imagen = False
        Me.Alf_05.AjustarAnchoCajaSinBoton = True
        Me.Alf_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_05.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_05.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_05.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_05.BackColorTexto = System.Drawing.Color.White
        Me.Alf_05.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_05.BevelWidth_Boton = 2
        Me.Alf_05.BotonBusqueda = False
        Me.Alf_05.BotonEscalarPicture = False
        Me.Alf_05.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_05.BotonHeight = 18
        Me.Alf_05.BotonPicture = CType(resources.GetObject("Alf_05.BotonPicture"), System.Drawing.Image)
        Me.Alf_05.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_05.BotonSeparacion = 1
        Me.Alf_05.BotonSiempreVisible = True
        Me.Alf_05.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_05.BotonWidth = 22
        Me.Alf_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_05.CambioSentidoDegradado = 0
        Me.Alf_05.CaracterRellenar = ""
        Me.Alf_05.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_05.CaretaAlto = 13
        Me.Alf_05.CaretaAncho = 5
        Me.Alf_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_05.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_05.Control_Foco_Boton = Nothing
        Me.Alf_05.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_05.Control_Foco_Texto = Nothing
        Me.Alf_05.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_05.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_05.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_05.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_05.EfectoHoverDefecto = True
        Me.Alf_05.EfectoPresionadoDefecto = True
        Me.Alf_05.EOLTab = False
        Me.Alf_05.EspecialTecla = 0
        Me.Alf_05.EspecialValor = ""
        Me.Alf_05.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_05.FocusSelect = False
        Me.Alf_05.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_05.Font3D_Color = System.Drawing.Color.White
        Me.Alf_05.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_05.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_05.HabilitaCursorAbajo = True
        Me.Alf_05.HabilitaCursorArriba = True
        Me.Alf_05.HabilitaEnter = True
        Me.Alf_05.HabilitaTab = False
        Me.Alf_05.HeightAutoajuste = False
        Me.Alf_05.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_05.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_05.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_05.Insert = False
        Me.Alf_05.Location = New System.Drawing.Point(236, 130)
        Me.Alf_05.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_05.MaxLength = 2
        Me.Alf_05.MaxLengthAutoAjuste = False
        Me.Alf_05.MuestraFoco_Boton = True
        Me.Alf_05.Multilinea_Boton = False
        Me.Alf_05.Name = "Alf_05"
        Me.Alf_05.Obligatorio = False
        Me.Alf_05.Parent = Nothing
        Me.Alf_05.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_05.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_05.ReadOnly = False
        Me.Alf_05.RellenarConCaracteres = False
        Me.Alf_05.RellenarPorDelante = False
        Me.Alf_05.SelectionLenght_Texto = 0
        Me.Alf_05.SelectionStart_Texto = 0
        Me.Alf_05.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_05.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_05.SinFiltro = False
        Me.Alf_05.Size = New System.Drawing.Size(60, 48)
        Me.Alf_05.TabIndex = 5
        Me.Alf_05.TablaCaracteres = ""
        Me.Alf_05.Tag1 = Nothing
        Me.Alf_05.Text = "99"
        Me.Alf_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_05.Texto_Boton = ""
        Me.Alf_05.Texto_Enabled = True
        Me.Alf_05.TextoToolTip = ""
        Me.Alf_05.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_05, "F2 - Búsqueda")
        Me.Alf_05.UsarToolTip = False
        Me.Alf_05.UsarToolTipBoton = False
        Me.Alf_05.UtilizarTablaCaracteres = False
        Me.Alf_05.VacioValorPorDefecto = Nothing
        '
        'Alf_08
        '
        Me.Alf_08.A_Mayusculas = False
        Me.Alf_08.A_Minusculas = False
        Me.Alf_08.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_08.AdmitirBlancos = False
        Me.Alf_08.AdmitirLetras = False
        Me.Alf_08.AdmitirNumeros = True
        Me.Alf_08.Ajusta_Alto_Boton = True
        Me.Alf_08.Ajustar_Texto_Imagen = False
        Me.Alf_08.AjustarAnchoCajaSinBoton = True
        Me.Alf_08.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_08.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_08.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_08.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_08.BackColorTexto = System.Drawing.Color.White
        Me.Alf_08.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_08.BevelWidth_Boton = 2
        Me.Alf_08.BotonBusqueda = False
        Me.Alf_08.BotonEscalarPicture = False
        Me.Alf_08.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_08.BotonHeight = 18
        Me.Alf_08.BotonPicture = CType(resources.GetObject("Alf_08.BotonPicture"), System.Drawing.Image)
        Me.Alf_08.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_08.BotonSeparacion = 1
        Me.Alf_08.BotonSiempreVisible = True
        Me.Alf_08.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_08.BotonWidth = 22
        Me.Alf_08.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_08.CambioSentidoDegradado = 0
        Me.Alf_08.CaracterRellenar = ""
        Me.Alf_08.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_08.CaretaAlto = 13
        Me.Alf_08.CaretaAncho = 5
        Me.Alf_08.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_08.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_08.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_08.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_08.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_08.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_08.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_08.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_08.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_08.Control_Foco_Boton = Nothing
        Me.Alf_08.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_08.Control_Foco_Texto = Nothing
        Me.Alf_08.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_08.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_08.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_08.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_08.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_08.EfectoHoverDefecto = True
        Me.Alf_08.EfectoPresionadoDefecto = True
        Me.Alf_08.EOLTab = False
        Me.Alf_08.EspecialTecla = 0
        Me.Alf_08.EspecialValor = ""
        Me.Alf_08.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_08.FocusSelect = False
        Me.Alf_08.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_08.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_08.Font3D_Color = System.Drawing.Color.White
        Me.Alf_08.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_08.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_08.HabilitaCursorAbajo = True
        Me.Alf_08.HabilitaCursorArriba = True
        Me.Alf_08.HabilitaEnter = True
        Me.Alf_08.HabilitaTab = False
        Me.Alf_08.HeightAutoajuste = False
        Me.Alf_08.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_08.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_08.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_08.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_08.Insert = False
        Me.Alf_08.Location = New System.Drawing.Point(236, 196)
        Me.Alf_08.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_08.MaxLength = 2
        Me.Alf_08.MaxLengthAutoAjuste = False
        Me.Alf_08.MuestraFoco_Boton = True
        Me.Alf_08.Multilinea_Boton = False
        Me.Alf_08.Name = "Alf_08"
        Me.Alf_08.Obligatorio = False
        Me.Alf_08.Parent = Nothing
        Me.Alf_08.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_08.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_08.ReadOnly = False
        Me.Alf_08.RellenarConCaracteres = False
        Me.Alf_08.RellenarPorDelante = False
        Me.Alf_08.SelectionLenght_Texto = 0
        Me.Alf_08.SelectionStart_Texto = 0
        Me.Alf_08.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_08.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_08.SinFiltro = False
        Me.Alf_08.Size = New System.Drawing.Size(60, 48)
        Me.Alf_08.TabIndex = 8
        Me.Alf_08.TablaCaracteres = ""
        Me.Alf_08.Tag1 = Nothing
        Me.Alf_08.Text = "99"
        Me.Alf_08.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_08.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_08.Texto_Boton = ""
        Me.Alf_08.Texto_Enabled = True
        Me.Alf_08.TextoToolTip = ""
        Me.Alf_08.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_08, "F2 - Búsqueda")
        Me.Alf_08.UsarToolTip = False
        Me.Alf_08.UsarToolTipBoton = False
        Me.Alf_08.UtilizarTablaCaracteres = False
        Me.Alf_08.VacioValorPorDefecto = Nothing
        '
        'Alf_07
        '
        Me.Alf_07.A_Mayusculas = False
        Me.Alf_07.A_Minusculas = False
        Me.Alf_07.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_07.AdmitirBlancos = False
        Me.Alf_07.AdmitirLetras = False
        Me.Alf_07.AdmitirNumeros = True
        Me.Alf_07.Ajusta_Alto_Boton = True
        Me.Alf_07.Ajustar_Texto_Imagen = False
        Me.Alf_07.AjustarAnchoCajaSinBoton = True
        Me.Alf_07.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_07.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_07.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_07.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_07.BackColorTexto = System.Drawing.Color.White
        Me.Alf_07.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_07.BevelWidth_Boton = 2
        Me.Alf_07.BotonBusqueda = False
        Me.Alf_07.BotonEscalarPicture = False
        Me.Alf_07.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_07.BotonHeight = 18
        Me.Alf_07.BotonPicture = CType(resources.GetObject("Alf_07.BotonPicture"), System.Drawing.Image)
        Me.Alf_07.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_07.BotonSeparacion = 1
        Me.Alf_07.BotonSiempreVisible = True
        Me.Alf_07.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_07.BotonWidth = 22
        Me.Alf_07.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_07.CambioSentidoDegradado = 0
        Me.Alf_07.CaracterRellenar = ""
        Me.Alf_07.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_07.CaretaAlto = 13
        Me.Alf_07.CaretaAncho = 5
        Me.Alf_07.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_07.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_07.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_07.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_07.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_07.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_07.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_07.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_07.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_07.Control_Foco_Boton = Nothing
        Me.Alf_07.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_07.Control_Foco_Texto = Nothing
        Me.Alf_07.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_07.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_07.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_07.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_07.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_07.EfectoHoverDefecto = True
        Me.Alf_07.EfectoPresionadoDefecto = True
        Me.Alf_07.EOLTab = False
        Me.Alf_07.EspecialTecla = 0
        Me.Alf_07.EspecialValor = ""
        Me.Alf_07.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_07.FocusSelect = False
        Me.Alf_07.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_07.Font3D_Color = System.Drawing.Color.White
        Me.Alf_07.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_07.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_07.HabilitaCursorAbajo = True
        Me.Alf_07.HabilitaCursorArriba = True
        Me.Alf_07.HabilitaEnter = True
        Me.Alf_07.HabilitaTab = False
        Me.Alf_07.HeightAutoajuste = False
        Me.Alf_07.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_07.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_07.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_07.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_07.Insert = False
        Me.Alf_07.Location = New System.Drawing.Point(173, 196)
        Me.Alf_07.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_07.MaxLength = 3
        Me.Alf_07.MaxLengthAutoAjuste = False
        Me.Alf_07.MuestraFoco_Boton = True
        Me.Alf_07.Multilinea_Boton = False
        Me.Alf_07.Name = "Alf_07"
        Me.Alf_07.Obligatorio = False
        Me.Alf_07.Parent = Nothing
        Me.Alf_07.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_07.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_07.ReadOnly = False
        Me.Alf_07.RellenarConCaracteres = False
        Me.Alf_07.RellenarPorDelante = False
        Me.Alf_07.SelectionLenght_Texto = 0
        Me.Alf_07.SelectionStart_Texto = 0
        Me.Alf_07.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_07.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_07.SinFiltro = False
        Me.Alf_07.Size = New System.Drawing.Size(60, 48)
        Me.Alf_07.TabIndex = 7
        Me.Alf_07.TablaCaracteres = ""
        Me.Alf_07.Tag1 = Nothing
        Me.Alf_07.Text = "256"
        Me.Alf_07.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_07.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_07.Texto_Boton = ""
        Me.Alf_07.Texto_Enabled = True
        Me.Alf_07.TextoToolTip = ""
        Me.Alf_07.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_07, "F2 - Búsqueda")
        Me.Alf_07.UsarToolTip = False
        Me.Alf_07.UsarToolTipBoton = False
        Me.Alf_07.UtilizarTablaCaracteres = False
        Me.Alf_07.VacioValorPorDefecto = Nothing
        '
        'Alf_06
        '
        Me.Alf_06.A_Mayusculas = False
        Me.Alf_06.A_Minusculas = False
        Me.Alf_06.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_06.AdmitirBlancos = False
        Me.Alf_06.AdmitirLetras = False
        Me.Alf_06.AdmitirNumeros = True
        Me.Alf_06.Ajusta_Alto_Boton = True
        Me.Alf_06.Ajustar_Texto_Imagen = False
        Me.Alf_06.AjustarAnchoCajaSinBoton = True
        Me.Alf_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_06.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlCentro
        Me.Alf_06.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_06.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_06.BackColorTexto = System.Drawing.Color.White
        Me.Alf_06.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_06.BevelWidth_Boton = 2
        Me.Alf_06.BotonBusqueda = False
        Me.Alf_06.BotonEscalarPicture = False
        Me.Alf_06.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_06.BotonHeight = 18
        Me.Alf_06.BotonPicture = CType(resources.GetObject("Alf_06.BotonPicture"), System.Drawing.Image)
        Me.Alf_06.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_06.BotonSeparacion = 1
        Me.Alf_06.BotonSiempreVisible = True
        Me.Alf_06.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
        Me.Alf_06.BotonWidth = 22
        Me.Alf_06.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Alf_06.CambioSentidoDegradado = 0
        Me.Alf_06.CaracterRellenar = ""
        Me.Alf_06.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Alf_06.CaretaAlto = 13
        Me.Alf_06.CaretaAncho = 5
        Me.Alf_06.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Alf_06.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_06.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Alf_06.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Alf_06.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Alf_06.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Alf_06.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Alf_06.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Alf_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Alf_06.Control_Foco_Boton = Nothing
        Me.Alf_06.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Alf_06.Control_Foco_Texto = Nothing
        Me.Alf_06.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Alf_06.Cursor = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Alf_06.Dibujar_Efecto_Hover_Boton = True
        Me.Alf_06.Dibujar_Efecto_Presionado_Boton = True
        Me.Alf_06.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Alf_06.EfectoHoverDefecto = True
        Me.Alf_06.EfectoPresionadoDefecto = True
        Me.Alf_06.EOLTab = False
        Me.Alf_06.EspecialTecla = 0
        Me.Alf_06.EspecialValor = ""
        Me.Alf_06.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_06.FocusSelect = False
        Me.Alf_06.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_06.Font3D_Color = System.Drawing.Color.White
        Me.Alf_06.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_06.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_06.HabilitaCursorAbajo = True
        Me.Alf_06.HabilitaCursorArriba = True
        Me.Alf_06.HabilitaEnter = True
        Me.Alf_06.HabilitaTab = False
        Me.Alf_06.HeightAutoajuste = False
        Me.Alf_06.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_06.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_06.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_06.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_06.Insert = False
        Me.Alf_06.Location = New System.Drawing.Point(110, 196)
        Me.Alf_06.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_06.MaxLength = 3
        Me.Alf_06.MaxLengthAutoAjuste = False
        Me.Alf_06.MuestraFoco_Boton = True
        Me.Alf_06.Multilinea_Boton = False
        Me.Alf_06.Name = "Alf_06"
        Me.Alf_06.Obligatorio = False
        Me.Alf_06.Parent = Nothing
        Me.Alf_06.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Alf_06.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Alf_06.ReadOnly = False
        Me.Alf_06.RellenarConCaracteres = False
        Me.Alf_06.RellenarPorDelante = False
        Me.Alf_06.SelectionLenght_Texto = 0
        Me.Alf_06.SelectionStart_Texto = 0
        Me.Alf_06.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Alf_06.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Alf_06.SinFiltro = False
        Me.Alf_06.Size = New System.Drawing.Size(60, 48)
        Me.Alf_06.TabIndex = 6
        Me.Alf_06.TablaCaracteres = ""
        Me.Alf_06.Tag1 = Nothing
        Me.Alf_06.Text = "256"
        Me.Alf_06.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_06.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_06.Texto_Boton = ""
        Me.Alf_06.Texto_Enabled = True
        Me.Alf_06.TextoToolTip = ""
        Me.Alf_06.TextoToolTipBoton = ""
        Me.ToolTip1.SetToolTip(Me.Alf_06, "F2 - Búsqueda")
        Me.Alf_06.UsarToolTip = False
        Me.Alf_06.UsarToolTipBoton = False
        Me.Alf_06.UtilizarTablaCaracteres = False
        Me.Alf_06.VacioValorPorDefecto = Nothing
        '
        'FolderDialog
        '
        Me.FolderDialog.RootFolder = System.Environment.SpecialFolder.Startup
        '
        'pnAluminios
        '
        Me.pnAluminios.Controls.Add(Me.Label2)
        Me.pnAluminios.Controls.Add(Me.Teclado)
        Me.pnAluminios.Controls.Add(Me.grpDiseñoEti)
        Me.pnAluminios.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnAluminios.Location = New System.Drawing.Point(0, 0)
        Me.pnAluminios.Name = "pnAluminios"
        Me.pnAluminios.Size = New System.Drawing.Size(737, 282)
        Me.pnAluminios.TabIndex = 1043
        '
        'Teclado
        '
        Me.Teclado.BloqueoMayusculas = True
        Me.Teclado.Boton_Enter_EnviarKeyPress_Control = False
        Me.Teclado.Boton_Enter_Imagen = CType(resources.GetObject("Teclado.Boton_Enter_Imagen"), System.Drawing.Image)
        Me.Teclado.Boton_Enter_Imagen_Defecto = False
        Me.Teclado.Boton_Enter_Imagen_Defecto_48 = True
        Me.Teclado.Boton_TextoLibre = "CANCELAR"
        Me.Teclado.Boton_TextoLibre_Imagen = Nothing
        Me.Teclado.Boton_TextoLibre_Imagen_Defecto = False
        Me.Teclado.Boton_TextoLibre_Tag = "CANCELAR"
        Me.Teclado.CajaTextoAsociada = Nothing
        Me.Teclado.Estilo_Boton = System.Windows.Forms.FlatStyle.Flat
        Me.Teclado.Estilo_ColorFondo = System.Drawing.SystemColors.ButtonFace
        Me.Teclado.Estilo_ColorFondo_BloqMay = System.Drawing.SystemColors.ButtonHighlight
        Me.Teclado.Estilo_ColorFondo_Boton_TextoLibre = System.Drawing.SystemColors.ButtonFace
        Me.Teclado.Estilo_ColorFondo_May = System.Drawing.SystemColors.ButtonHighlight
        Me.Teclado.FuenteBotonesEspeciales = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Teclado.FuenteBotonesTexto = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Teclado.Location = New System.Drawing.Point(348, 17)
        Me.Teclado.Name = "Teclado"
        Me.Teclado.Size = New System.Drawing.Size(373, 251)
        Me.Teclado.TabIndex = 12
        Me.Teclado.TabStop = False
        Me.Teclado.Texto_Alt = "ALT"
        Me.Teclado.Texto_Alt_Gr = "ALTGR"
        Me.Teclado.Texto_Ctrl = "CTRL"
        Me.Teclado.TextoLibre_PegarTexto = False
        Me.Teclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico
        Me.Teclado.Ver_Alt = False
        Me.Teclado.Ver_Alt_Gr = False
        Me.Teclado.Ver_Control = False
        Me.Teclado.Ver_Punto_Numerico = False
        Me.Teclado.Ver_TextoLibre = False
        Me.Teclado.VerPulsacionesTeclado = False
        '
        'grpDiseñoEti
        '
        Me.grpDiseñoEti.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.grpDiseñoEti.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.grpDiseñoEti.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.grpDiseñoEti.ColorBordeClaro = System.Drawing.Color.White
        Me.grpDiseñoEti.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.grpDiseñoEti.Controls.Add(Me.Alf_08)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_07)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_06)
        Me.grpDiseñoEti.Controls.Add(Me.Label1)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_05)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_02)
        Me.grpDiseñoEti.Controls.Add(Me.Label12)
        Me.grpDiseñoEti.Controls.Add(Me.Label11)
        Me.grpDiseñoEti.Controls.Add(Me.Label8)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_04)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_03)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_01)
        Me.grpDiseñoEti.Controls.Add(Me.Alf_00)
        Me.grpDiseñoEti.Controls.Add(Me.Label18)
        Me.grpDiseñoEti.Controls.Add(Me.Label19)
        Me.grpDiseñoEti.Font_Color = System.Drawing.Color.Blue
        Me.grpDiseñoEti.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grpDiseñoEti.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.grpDiseñoEti.Font3D_Color = System.Drawing.Color.White
        Me.grpDiseñoEti.Fuente = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpDiseñoEti.Location = New System.Drawing.Point(17, 17)
        Me.grpDiseñoEti.Name = "grpDiseñoEti"
        Me.grpDiseñoEti.Orden = Nothing
        Me.grpDiseñoEti.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.grpDiseñoEti.Size = New System.Drawing.Size(309, 251)
        Me.grpDiseñoEti.TabIndex = 1056
        Me.grpDiseñoEti.Tag1 = Nothing
        Me.grpDiseñoEti.Texto = "Configuración Diseño Etiqueta"
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 196)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 48)
        Me.Label1.TabIndex = 15158
        Me.Label1.Text = "Nº Serie"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label12
        '
        Me.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label12.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(236, 28)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(60, 48)
        Me.Label12.TabIndex = 15154
        Me.Label12.Text = "Tamaño"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label11
        '
        Me.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label11.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(173, 28)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(60, 48)
        Me.Label11.TabIndex = 15153
        Me.Label11.Text = "Y"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label8
        '
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(110, 28)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(60, 48)
        Me.Label8.TabIndex = 15152
        Me.Label8.Text = "X"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label18
        '
        Me.Label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label18.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(16, 130)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(91, 48)
        Me.Label18.TabIndex = 15147
        Me.Label18.Text = "Descripción"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label19
        '
        Me.Label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label19.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(16, 79)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(91, 48)
        Me.Label19.TabIndex = 15146
        Me.Label19.Text = "Referencia"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TLBotonera
        '
        Me.TLBotonera.ColumnCount = 3
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLBotonera.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TLBotonera.Controls.Add(Me.Btn_02, 0, 0)
        Me.TLBotonera.Controls.Add(Me.Btn_01, 0, 0)
        Me.TLBotonera.Controls.Add(Me.Btn_00, 2, 0)
        Me.TLBotonera.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TLBotonera.Location = New System.Drawing.Point(0, 289)
        Me.TLBotonera.Name = "TLBotonera"
        Me.TLBotonera.RowCount = 1
        Me.TLBotonera.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLBotonera.Size = New System.Drawing.Size(737, 107)
        Me.TLBotonera.TabIndex = 1046
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, -5)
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
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_02.Location = New System.Drawing.Point(248, 3)
        Me.Btn_02.MuestraFoco = False
        Me.Btn_02.Multilinea = True
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(239, 101)
        Me.Btn_02.TabIndex = 12
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_02.Text = "PROBAR IMPRESION"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_02.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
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
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_01.Location = New System.Drawing.Point(3, 3)
        Me.Btn_01.MuestraFoco = False
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(239, 101)
        Me.Btn_01.TabIndex = 10
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_01.Text = "CANCELAR"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_01.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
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
        Me.Btn_00.ColorFuente = System.Drawing.Color.Green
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
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(48, 48)
        Me.Btn_00.Location = New System.Drawing.Point(493, 3)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = True
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(241, 101)
        Me.Btn_00.TabIndex = 11
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(49.37434!, 17.42431!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(23, 63, 54, 17)
        Me.Btn_00.Text = "GRABAR"
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.Btn_00.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Blue
        Me.Label2.Location = New System.Drawing.Point(140, 196)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(174, 13)
        Me.Label2.TabIndex = 15159
        Me.Label2.Text = "No imprimir = (Tamaño = 0 )"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmConfigEtiquetaEmisores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(737, 396)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnAluminios)
        Me.Controls.Add(Me.TLBotonera)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmConfigEtiquetaEmisores"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuración diseño de etiqueta RFID de Emisores"
        Me.pnAluminios.ResumeLayout(False)
        Me.pnAluminios.PerformLayout()
        Me.grpDiseñoEti.ResumeLayout(False)
        Me.TLBotonera.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents FileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents FolderDialog As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents pnAluminios As Panel
    Friend WithEvents TLBotonera As TableLayoutPanel
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents grpDiseñoEti As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Alf_04 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_03 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Alf_05 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Teclado As SicontrolesWindowsNET.Teclado.SICOTecladoTactil
    Friend WithEvents Alf_08 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_07 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_06 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label1 As Label
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label2 As Label
End Class
