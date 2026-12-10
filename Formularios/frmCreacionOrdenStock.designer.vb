<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCreacionOrdenStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCreacionOrdenStock))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnStock = New System.Windows.Forms.Label()
        Me.pnSuperior = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbModelos = New SicontrolesWindowsNET.Combos.SicoComboBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Btn_03 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.pnDesReferencia = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pnInferior = New System.Windows.Forms.Panel()
        Me.grpInfoStock = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.imgStock = New System.Windows.Forms.ImageList(Me.components)
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.LayoutEscandallo = New System.Windows.Forms.TableLayoutPanel()
        Me.pnAdicionales = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GridA = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnEscandallo = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GridEsc = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnOpcionales = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.GridO = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.pnInfo = New System.Windows.Forms.Panel()
        Me.pnProgreso = New System.Windows.Forms.Label()
        Me.pnSuperior.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnInferior.SuspendLayout()
        Me.grpInfoStock.SuspendLayout()
        Me.LayoutEscandallo.SuspendLayout()
        Me.pnAdicionales.SuspendLayout()
        CType(Me.GridA, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnEscandallo.SuspendLayout()
        CType(Me.GridEsc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnOpcionales.SuspendLayout()
        CType(Me.GridO, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = True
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
        Me.Alf_00.Location = New System.Drawing.Point(127, 42)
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
        Me.Alf_00.SinFiltro = False
        Me.Alf_00.Size = New System.Drawing.Size(181, 21)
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
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(291, 144)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(125, 21)
        Me.Label2.TabIndex = 15132
        Me.Label2.Text = "Cantidad a Fabricar"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.Color.Black
        Me.Num_00.Ajusta_Alto_Boton = True
        Me.Num_00.Ajustar_Texto_Imagen = False
        Me.Num_00.AjustarDerechaPerderFoco = True
        Me.Num_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_00.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_00.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_00.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_00.BackColor = System.Drawing.SystemColors.Control
        Me.Num_00.BackColorTexto = System.Drawing.Color.White
        Me.Num_00.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_00.BevelWidth_Boton = 1
        Me.Num_00.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_00.BotonBusqueda = False
        Me.Num_00.BotonEscalarPicture = False
        Me.Num_00.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_00.BotonHeight = 35
        Me.Num_00.BotonPicture = Nothing
        Me.Num_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_00.BotonSeparacion = 2
        Me.Num_00.BotonSiempreVisible = False
        Me.Num_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_00.BotonWidth = 25
        Me.Num_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_00.CambioSentidoDegradado = 0
        Me.Num_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_00.CaretaAlto = 13
        Me.Num_00.CaretaAncho = 5
        Me.Num_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_00.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_00.Color_Solido = System.Drawing.Color.Blue
        Me.Num_00.Control_Foco_Boton = Nothing
        Me.Num_00.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_00.Control_Foco_Texto = Nothing
        Me.Num_00.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_00.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_00.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_00.Dibujar_Efecto_Hover_Boton = True
        Me.Num_00.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_00.EfectoHoverDefecto = True
        Me.Num_00.EfectoPresionadoDefecto = True
        Me.Num_00.EOLTab = False
        Me.Num_00.EspecialTecla = 0
        Me.Num_00.EspecialValor = Nothing
        Me.Num_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_00.FocusSelect = True
        Me.Num_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_00.Font3D_Color = System.Drawing.Color.White
        Me.Num_00.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_00.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_00.HabilitaCursorAbajo = False
        Me.Num_00.HabilitaCursorArriba = True
        Me.Num_00.HabilitaEnter = True
        Me.Num_00.HabilitaTab = True
        Me.Num_00.HeightAutoajuste = False
        Me.Num_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_00.Insert = False
        Me.Num_00.Location = New System.Drawing.Point(415, 144)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.MaxLength = 6
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 0
        Me.Num_00.NumEnteros = 6
        Me.Num_00.Obligatorio = False
        Me.Num_00.Parent = Nothing
        Me.Num_00.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_00.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_00.ReadOnly = False
        Me.Num_00.SelectionLenght_Texto = 0
        Me.Num_00.SelectionStart_Texto = 0
        Me.Num_00.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_00.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_00.SepDecimales = ","
        Me.Num_00.SepMiles = "."
        Me.Num_00.Size = New System.Drawing.Size(67, 21)
        Me.Num_00.TabIndex = 2
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = True
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "0"
        Me.Num_00.Value = 0R
        Me.Num_00.VerCero = False
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(10, 120)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(115, 21)
        Me.Label3.TabIndex = 15133
        Me.Label3.Text = "Stock actual"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnStock
        '
        Me.pnStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnStock.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnStock.ForeColor = System.Drawing.Color.Blue
        Me.pnStock.Location = New System.Drawing.Point(127, 120)
        Me.pnStock.Name = "pnStock"
        Me.pnStock.Size = New System.Drawing.Size(66, 21)
        Me.pnStock.TabIndex = 15134
        Me.pnStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnSuperior
        '
        Me.pnSuperior.Ajustar_Fondo = False
        Me.pnSuperior.Ajustar_Texto_Imagen = False
        Me.pnSuperior.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnSuperior.AutoCentrado = False
        Me.pnSuperior.BCargando = False
        Me.pnSuperior.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.pnSuperior.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.pnSuperior.BevelWidth = 2
        Me.pnSuperior.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnSuperior.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.pnSuperior.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnSuperior.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnSuperior.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnSuperior.Controls.Add(Me.Label1)
        Me.pnSuperior.Controls.Add(Me.cmbModelos)
        Me.pnSuperior.Controls.Add(Me.Panel1)
        Me.pnSuperior.Controls.Add(Me.pnStock)
        Me.pnSuperior.Controls.Add(Me.Label3)
        Me.pnSuperior.Controls.Add(Me.Alf_00)
        Me.pnSuperior.Controls.Add(Me.pnDesReferencia)
        Me.pnSuperior.Controls.Add(Me.Num_00)
        Me.pnSuperior.Controls.Add(Me.Label2)
        Me.pnSuperior.Controls.Add(Me.Label7)
        Me.pnSuperior.Controls.Add(Me.Label4)
        Me.pnSuperior.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnSuperior.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnSuperior.Font3D_Color = System.Drawing.Color.Empty
        Me.pnSuperior.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnSuperior.FontCaption_Color = System.Drawing.Color.White
        Me.pnSuperior.FontTextSimilForm = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnSuperior.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnSuperior.FormAnchoBarra = 30
        Me.pnSuperior.FormBotonCerrar = False
        Me.pnSuperior.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnSuperior.GradosGiro_Texto = 0!
        Me.pnSuperior.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnSuperior.Location = New System.Drawing.Point(0, 0)
        Me.pnSuperior.Multilinea = False
        Me.pnSuperior.Name = "pnSuperior"
        Me.pnSuperior.Padding = New System.Windows.Forms.Padding(1, 30, 1, 1)
        Me.pnSuperior.Personalizado = Nothing
        Me.pnSuperior.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnSuperior.SimilForm = True
        Me.pnSuperior.Size = New System.Drawing.Size(983, 174)
        Me.pnSuperior.StreechImagen = False
        Me.pnSuperior.TabIndex = 18027
        Me.pnSuperior.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnSuperior.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnSuperior.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnSuperior.Texto = ""
        Me.pnSuperior.Texto_SimilForm = "Producto a Fabricar"
        Me.pnSuperior.Timer_Activo = False
        Me.pnSuperior.Timer_Tiempo = 500
        Me.pnSuperior.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(10, 145)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 20)
        Me.Label1.TabIndex = 15267
        Me.Label1.Text = "Modelo Escandallo"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbModelos
        '
        Me.cmbModelos.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbModelos.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbModelos.BackColor = System.Drawing.Color.White
        Me.cmbModelos.BorderColor = System.Drawing.Color.Black
        Me.cmbModelos.CausesValidation = False
        Me.cmbModelos.Control_Foco = Nothing
        Me.cmbModelos.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.cmbModelos.Cursor = System.Windows.Forms.Cursors.Default
        Me.cmbModelos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbModelos.EspecialTecla = 0
        Me.cmbModelos.EspecialValor = Nothing
        Me.cmbModelos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbModelos.FocusSelect = True
        Me.cmbModelos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbModelos.FormattingEnabled = True
        Me.cmbModelos.HabilitaCursorAbajo = False
        Me.cmbModelos.HabilitaCursorArriba = True
        Me.cmbModelos.HabilitaEnter = True
        Me.cmbModelos.HabilitaTab = True
        Me.cmbModelos.Location = New System.Drawing.Point(126, 144)
        Me.cmbModelos.Name = "cmbModelos"
        Me.cmbModelos.Orden = Nothing
        Me.cmbModelos.PermitirEscribir = True
        Me.cmbModelos.Size = New System.Drawing.Size(146, 21)
        Me.cmbModelos.TabIndex = 1
        Me.cmbModelos.Tag1 = Nothing
        Me.cmbModelos.Texto = ""
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Btn_03)
        Me.Panel1.Controls.Add(Me.Btn_02)
        Me.Panel1.Location = New System.Drawing.Point(487, 144)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(260, 21)
        Me.Panel1.TabIndex = 15265
        '
        'Btn_03
        '
        Me.Btn_03.Ajustar_Texto_Imagen = False
        Me.Btn_03.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.Btn_03.BCargando = False
        Me.Btn_03.BevelWidth = 1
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
        Me.Btn_03.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Borde_Hover_Plano = System.Drawing.SystemColors.Highlight
        Me.Btn_03.Color_Borde_Plano = System.Drawing.SystemColors.ActiveBorder
        Me.Btn_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_03.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Btn_03.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Btn_03.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_03.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_03.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_03.Color_Solido = System.Drawing.SystemColors.ButtonFace
        Me.Btn_03.ColorFuente = System.Drawing.Color.Black
        Me.Btn_03.Control_Foco = Nothing
        Me.Btn_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_03.Dibujar_Efecto_Hover = True
        Me.Btn_03.Dibujar_Efecto_Presionado = True
        Me.Btn_03.DibujarBorde = True
        Me.Btn_03.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_03.EfectoHoverDefecto = False
        Me.Btn_03.EfectoPresionadoDefecto = True
        Me.Btn_03.EspecialTecla = 0
        Me.Btn_03.EspecialValor = Nothing
        Me.Btn_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_03.Font3D_Color = System.Drawing.Color.White
        Me.Btn_03.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_03.HabilitaCursorAbajo = True
        Me.Btn_03.HabilitaCursorArriba = True
        Me.Btn_03.HabilitaEnter = True
        Me.Btn_03.HabilitaTab = True
        Me.Btn_03.Icono = CType(resources.GetObject("Btn_03.Icono"), System.Drawing.Icon)
        Me.Btn_03.Image = CType(resources.GetObject("Btn_03.Image"), System.Drawing.Image)
        Me.Btn_03.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_03.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_03.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_03.Location = New System.Drawing.Point(102, 0)
        Me.Btn_03.MuestraFoco = True
        Me.Btn_03.Multilinea = False
        Me.Btn_03.Name = "Btn_03"
        Me.Btn_03.Orden = Nothing
        Me.Btn_03.OutlookBar_AlineacionDerecha = False
        Me.Btn_03.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_03.Size = New System.Drawing.Size(136, 21)
        Me.Btn_03.TabIndex = 15265
        Me.Btn_03.Tag1 = Nothing
        Me.Btn_03.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_03.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_03.Text = "Modificar cantidad"
        Me.Btn_03.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_03.Texto2 = ""
        Me.Btn_03.TextoArribaAbajo = False
        Me.Btn_03.UseVisualStyleBackColor = False
        Me.Btn_03.Visible = False
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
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
        Me.Btn_02.Dock = System.Windows.Forms.DockStyle.Left
        Me.Btn_02.EfectoHoverDefecto = False
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Icono = CType(resources.GetObject("Btn_02.Icono"), System.Drawing.Icon)
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(-5, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_02.Location = New System.Drawing.Point(0, 0)
        Me.Btn_02.MuestraFoco = True
        Me.Btn_02.Multilinea = False
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(102, 21)
        Me.Btn_02.TabIndex = 3
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_02.Text = "Continuar"
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'pnDesReferencia
        '
        Me.pnDesReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesReferencia.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesReferencia.ForeColor = System.Drawing.Color.Blue
        Me.pnDesReferencia.Location = New System.Drawing.Point(127, 66)
        Me.pnDesReferencia.Name = "pnDesReferencia"
        Me.pnDesReferencia.Size = New System.Drawing.Size(805, 51)
        Me.pnDesReferencia.TabIndex = 15263
        Me.pnDesReferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label7
        '
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(10, 66)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(115, 51)
        Me.Label7.TabIndex = 15262
        Me.Label7.Text = "Descripción"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(10, 42)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(115, 21)
        Me.Label4.TabIndex = 15249
        Me.Label4.Text = "Referencia"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnInferior
        '
        Me.pnInferior.Controls.Add(Me.grpInfoStock)
        Me.pnInferior.Controls.Add(Me.Btn_00)
        Me.pnInferior.Controls.Add(Me.Btn_01)
        Me.pnInferior.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnInferior.Location = New System.Drawing.Point(0, 506)
        Me.pnInferior.Name = "pnInferior"
        Me.pnInferior.Size = New System.Drawing.Size(983, 66)
        Me.pnInferior.TabIndex = 18028
        '
        'grpInfoStock
        '
        Me.grpInfoStock.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.grpInfoStock.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.grpInfoStock.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.grpInfoStock.ColorBordeClaro = System.Drawing.Color.White
        Me.grpInfoStock.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.grpInfoStock.Controls.Add(Me.Label6)
        Me.grpInfoStock.Controls.Add(Me.Label5)
        Me.grpInfoStock.Dock = System.Windows.Forms.DockStyle.Left
        Me.grpInfoStock.Font_Color = System.Drawing.Color.Blue
        Me.grpInfoStock.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grpInfoStock.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.grpInfoStock.Font3D_Color = System.Drawing.Color.White
        Me.grpInfoStock.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpInfoStock.Location = New System.Drawing.Point(0, 0)
        Me.grpInfoStock.Name = "grpInfoStock"
        Me.grpInfoStock.Orden = Nothing
        Me.grpInfoStock.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.grpInfoStock.Size = New System.Drawing.Size(177, 66)
        Me.grpInfoStock.TabIndex = 1042
        Me.grpInfoStock.Tag1 = Nothing
        Me.grpInfoStock.Texto = "Información Stock"
        Me.grpInfoStock.Visible = False
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label6.ImageIndex = 1
        Me.Label6.ImageList = Me.imgStock
        Me.Label6.Location = New System.Drawing.Point(25, 39)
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
        Me.Label5.Location = New System.Drawing.Point(25, 19)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(121, 20)
        Me.Label5.TabIndex = 15259
        Me.Label5.Text = "Stock disponible"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_00.Location = New System.Drawing.Point(684, 0)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(94, 66)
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
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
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
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 5)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(32, 32)
        Me.Btn_01.Location = New System.Drawing.Point(778, 0)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = True
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(205, 66)
        Me.Btn_01.TabIndex = 1041
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_01.Text = "Crear Orden de Fabricación"
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.Btn_01.UseVisualStyleBackColor = False
        Me.Btn_01.Visible = False
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.imageList1.Images.SetKeyName(0, "CheckNo16x16.png")
        Me.imageList1.Images.SetKeyName(1, "CheckOk16x16.png")
        '
        'LayoutEscandallo
        '
        Me.LayoutEscandallo.ColumnCount = 3
        Me.LayoutEscandallo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.LayoutEscandallo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.LayoutEscandallo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.LayoutEscandallo.Controls.Add(Me.pnAdicionales, 2, 0)
        Me.LayoutEscandallo.Controls.Add(Me.pnEscandallo, 0, 0)
        Me.LayoutEscandallo.Controls.Add(Me.pnOpcionales, 1, 0)
        Me.LayoutEscandallo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutEscandallo.Location = New System.Drawing.Point(0, 174)
        Me.LayoutEscandallo.Name = "LayoutEscandallo"
        Me.LayoutEscandallo.RowCount = 1
        Me.LayoutEscandallo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.LayoutEscandallo.Size = New System.Drawing.Size(983, 332)
        Me.LayoutEscandallo.TabIndex = 18029
        Me.LayoutEscandallo.Visible = False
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
        Me.pnAdicionales.Size = New System.Drawing.Size(323, 326)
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
        Me.GridA.Size = New System.Drawing.Size(321, 295)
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
        Me.pnEscandallo.Size = New System.Drawing.Size(321, 326)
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
        Me.GridEsc.Size = New System.Drawing.Size(319, 295)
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
        Me.pnOpcionales.Size = New System.Drawing.Size(321, 326)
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
        Me.GridO.Size = New System.Drawing.Size(319, 295)
        Me.GridO.StyleInfo = resources.GetString("GridO.StyleInfo")
        Me.GridO.TabIndex = 1002
        Me.GridO.TreeColor = System.Drawing.Color.DarkGray
        '
        'pnInfo
        '
        Me.pnInfo.BackColor = System.Drawing.SystemColors.Control
        Me.pnInfo.Controls.Add(Me.pnProgreso)
        Me.pnInfo.Location = New System.Drawing.Point(418, 269)
        Me.pnInfo.Name = "pnInfo"
        Me.pnInfo.Size = New System.Drawing.Size(146, 34)
        Me.pnInfo.TabIndex = 18030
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
        'frmCreacionOrdenStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.Btn_00
        Me.ClientSize = New System.Drawing.Size(983, 572)
        Me.Controls.Add(Me.pnInfo)
        Me.Controls.Add(Me.LayoutEscandallo)
        Me.Controls.Add(Me.pnInferior)
        Me.Controls.Add(Me.pnSuperior)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Moveable = False
        Me.Name = "frmCreacionOrdenStock"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Creación de orden de fabricación para stock"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnSuperior.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnInferior.ResumeLayout(False)
        Me.grpInfoStock.ResumeLayout(False)
        Me.LayoutEscandallo.ResumeLayout(False)
        Me.pnAdicionales.ResumeLayout(False)
        CType(Me.GridA, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnEscandallo.ResumeLayout(False)
        CType(Me.GridEsc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnOpcionales.ResumeLayout(False)
        CType(Me.GridO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnInfo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label2 As Label
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Label3 As Label
    Friend WithEvents pnStock As Label
    Friend WithEvents pnSuperior As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents pnDesReferencia As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents pnInferior As Panel
    Friend WithEvents grpInfoStock As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Private WithEvents imgStock As ImageList
    Private WithEvents imageList1 As ImageList
    Friend WithEvents LayoutEscandallo As TableLayoutPanel
    Friend WithEvents pnAdicionales As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GridA As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnEscandallo As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GridEsc As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents pnOpcionales As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents GridO As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents pnInfo As Panel
    Friend WithEvents pnProgreso As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Btn_03 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbModelos As SicontrolesWindowsNET.Combos.SicoComboBox
End Class
