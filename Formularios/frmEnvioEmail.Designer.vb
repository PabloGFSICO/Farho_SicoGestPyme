<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnvioEmail
    'Inherits System.Windows.Forms.Form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEnvioEmail))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnAceptar = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnFin = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_03 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pnAdjuntar = New System.Windows.Forms.Label()
        Me.Mul_00 = New SicontrolesWindowsNET.Texto.SicoTextoMultilinea()
        Me.pnTrazabilidad = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.List1 = New System.Windows.Forms.ListBox()
        Me.GridDocAsociados = New C1.Win.C1FlexGrid.Classic.C1FlexGridClassic()
        Me.Btn_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.oBotonera.SuspendLayout()
        Me.pnTrazabilidad.SuspendLayout()
        CType(Me.GridDocAsociados, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnAceptar
        '
        Me.btnAceptar.Ajustar_Texto_Imagen = False
        Me.btnAceptar.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.btnAceptar.BCargando = False
        Me.btnAceptar.BevelWidth = 0
        Me.btnAceptar.BotonEscalarPicture = False
        Me.btnAceptar.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnAceptar.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnAceptar.CambioSentidoDegradado = 0
        Me.btnAceptar.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAceptar.Check_Checked = False
        Me.btnAceptar.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnAceptar.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnAceptar.Check_Usar = False
        Me.btnAceptar.CheckState = False
        Me.btnAceptar.CheckState_Usar = False
        Me.btnAceptar.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnAceptar.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnAceptar.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnAceptar.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnAceptar.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnAceptar.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAceptar.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnAceptar.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAceptar.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnAceptar.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnAceptar.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnAceptar.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnAceptar.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnAceptar.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnAceptar.Color_Solido = System.Drawing.Color.Red
        Me.btnAceptar.ColorFuente = System.Drawing.Color.Black
        Me.btnAceptar.Control_Foco = Nothing
        Me.btnAceptar.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnAceptar.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnAceptar.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnAceptar.Dibujar_Efecto_Hover = False
        Me.btnAceptar.Dibujar_Efecto_Presionado = True
        Me.btnAceptar.DibujarBorde = False
        Me.btnAceptar.EfectoHoverDefecto = True
        Me.btnAceptar.EfectoPresionadoDefecto = True
        Me.btnAceptar.EspecialTecla = 0
        Me.btnAceptar.EspecialValor = Nothing
        Me.btnAceptar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAceptar.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnAceptar.Font3D_Color = System.Drawing.Color.White
        Me.btnAceptar.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAceptar.HabilitaCursorAbajo = True
        Me.btnAceptar.HabilitaCursorArriba = True
        Me.btnAceptar.HabilitaEnter = False
        Me.btnAceptar.HabilitaTab = True
        Me.btnAceptar.Icono = CType(resources.GetObject("btnAceptar.Icono"), System.Drawing.Icon)
        Me.btnAceptar.Image = CType(resources.GetObject("btnAceptar.Image"), System.Drawing.Image)
        Me.btnAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAceptar.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btnAceptar.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnAceptar.Location = New System.Drawing.Point(0, 0)
        Me.btnAceptar.MuestraFoco = False
        Me.btnAceptar.Multilinea = False
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Orden = Nothing
        Me.btnAceptar.OutlookBar_AlineacionDerecha = False
        Me.btnAceptar.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnAceptar.Size = New System.Drawing.Size(114, 33)
        Me.btnAceptar.TabIndex = 102
        Me.btnAceptar.Tag1 = Nothing
        Me.btnAceptar.TamCajaEnter = New System.Drawing.SizeF(47.69303!, 13.82519!)
        Me.btnAceptar.TamCajaEnterRc = New System.Drawing.Rectangle(16, 13, 52, 13)
        Me.btnAceptar.Text = "Enviar E-mail"
        Me.btnAceptar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAceptar.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnAceptar.Texto2 = ""
        Me.btnAceptar.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnAceptar, "Copiar registros mostrados a otra tabla")
        Me.btnAceptar.UseVisualStyleBackColor = False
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
        Me.Alf_00.EspecialTecla = 0
        Me.Alf_00.EspecialValor = "F"
        Me.Alf_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_00.FocusSelect = False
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
        Me.Alf_00.Location = New System.Drawing.Point(111, 165)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 100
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
        Me.Alf_00.SinFiltro = True
        Me.Alf_00.Size = New System.Drawing.Size(603, 21)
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
        'oBotonera
        '
        Me.oBotonera.Ajustar_Fondo = False
        Me.oBotonera.Ajustar_Texto_Imagen = False
        Me.oBotonera.AjustarAlto = True
        Me.oBotonera.AjustarAncho = False
        Me.oBotonera.AjustarAnchoBotones = False
        Me.oBotonera.AjustarPosicionBotonesX = True
        Me.oBotonera.AjustarPosicionBotonesY = True
        Me.oBotonera.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.oBotonera.AnchoSeparador = 1
        Me.oBotonera.AplicaPropiedadesGenerales = False
        Me.oBotonera.AutoCentrado = False
        Me.oBotonera.BCargando = False
        Me.oBotonera.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBotonera.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.oBotonera.BevelWidth = 0
        Me.oBotonera.BotonDrcha = False
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnAceptar, Me.btnFin}
        Me.oBotonera.BotonesAlineacion = SicontrolesWindowsNET.eAlineacionHor.Izda
        Me.oBotonera.BotonEscalarPicture = False
        Me.oBotonera.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.oBotonera.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.oBotonera.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.oBotonera.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.oBotonera.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.oBotonera.Color_Borde_Plano = System.Drawing.Color.Gray
        Me.oBotonera.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.oBotonera.Color_Efecto_Pulsado = System.Drawing.Color.LightGreen
        Me.oBotonera.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBotonera.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.oBotonera.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBotonera.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.oBotonera.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.oBotonera.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.oBotonera.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.oBotonera.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.oBotonera.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.oBotonera.Color_Personalizado_Fin_Panel = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.oBotonera.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.oBotonera.Color_Personalizado_Ini_Panel = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.oBotonera.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.oBotonera.Color_Separador = System.Drawing.Color.Gray
        Me.oBotonera.Color_Separador_Claro = System.Drawing.Color.White
        Me.oBotonera.Color_Solido = System.Drawing.SystemColors.Control
        Me.oBotonera.Color_Solido_Panel = System.Drawing.SystemColors.Control
        Me.oBotonera.ColorFuente = System.Drawing.Color.Black
        Me.oBotonera.Columnas = 100
        Me.oBotonera.Controls.Add(Me.btnAceptar)
        Me.oBotonera.Controls.Add(Me.btnFin)
        Me.oBotonera.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.oBotonera.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.oBotonera.Dibujar_Efecto_Hover = True
        Me.oBotonera.Dibujar_Efecto_Presionado = True
        Me.oBotonera.DibujarBorde = False
        Me.oBotonera.Dock = System.Windows.Forms.DockStyle.Top
        Me.oBotonera.EfectoHoverDefecto = True
        Me.oBotonera.EfectoPresionadoDefecto = True
        Me.oBotonera.EfectoPulsado = False
        Me.oBotonera.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.oBotonera.Font3D_Color = System.Drawing.Color.White
        Me.oBotonera.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oBotonera.FontCaption_Color = System.Drawing.Color.White
        Me.oBotonera.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oBotonera.ForeColor_Pulsado = System.Drawing.Color.White
        Me.oBotonera.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.oBotonera.FormAnchoBarra = 20
        Me.oBotonera.FormBotonCerrar = False
        Me.oBotonera.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.oBotonera.GradosGiro_Texto = 0!
        Me.oBotonera.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBotonera.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.oBotonera.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.oBotonera.Location = New System.Drawing.Point(0, 0)
        Me.oBotonera.MuestraFoco = True
        Me.oBotonera.Multilinea = False
        Me.oBotonera.Name = "oBotonera"
        Me.oBotonera.Padding = New System.Windows.Forms.Padding(0)
        Me.oBotonera.PaddingBotones = False
        Me.oBotonera.PermitirSeparador = True
        Me.oBotonera.Personalizado = "..."
        Me.oBotonera.PrefijoSeparadores = "Sep"
        Me.oBotonera.SelectedIndex = -1
        Me.oBotonera.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.Sentido_GradientMode_Panel = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.SeparacionBotones = 3
        Me.oBotonera.SimilForm = False
        Me.oBotonera.Size = New System.Drawing.Size(767, 33)
        Me.oBotonera.StreechImagen = False
        Me.oBotonera.TabIndex = 100
        Me.oBotonera.TabStop = True
        Me.oBotonera.TamanoBotones = New System.Drawing.Size(150, 33)
        Me.oBotonera.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.oBotonera.TamanoSeparador = 20
        Me.oBotonera.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBotonera.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.oBotonera.Texto = ""
        Me.oBotonera.Texto_SimilForm = ""
        Me.oBotonera.TextoArribaAbajo = False
        Me.oBotonera.Timer_Activo = False
        Me.oBotonera.Timer_Tiempo = 500
        Me.oBotonera.XPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.oBotonera.XPEstilo_Panel = SicontrolesWindowsNET.XPStyle.Silver
        '
        'btnFin
        '
        Me.btnFin.Ajustar_Texto_Imagen = False
        Me.btnFin.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnFin.BCargando = False
        Me.btnFin.BevelWidth = 0
        Me.btnFin.BotonEscalarPicture = False
        Me.btnFin.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnFin.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnFin.CambioSentidoDegradado = 0
        Me.btnFin.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFin.Check_Checked = False
        Me.btnFin.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnFin.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnFin.Check_Usar = False
        Me.btnFin.CheckState = False
        Me.btnFin.CheckState_Usar = False
        Me.btnFin.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnFin.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnFin.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnFin.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnFin.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnFin.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFin.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnFin.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFin.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnFin.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnFin.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnFin.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnFin.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnFin.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnFin.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnFin.ColorFuente = System.Drawing.Color.Black
        Me.btnFin.Control_Foco = Nothing
        Me.btnFin.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnFin.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnFin.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnFin.Dibujar_Efecto_Hover = False
        Me.btnFin.Dibujar_Efecto_Presionado = True
        Me.btnFin.DibujarBorde = False
        Me.btnFin.EfectoHoverDefecto = True
        Me.btnFin.EfectoPresionadoDefecto = True
        Me.btnFin.EspecialTecla = 0
        Me.btnFin.EspecialValor = Nothing
        Me.btnFin.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFin.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnFin.Font3D_Color = System.Drawing.Color.White
        Me.btnFin.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFin.HabilitaCursorAbajo = True
        Me.btnFin.HabilitaCursorArriba = True
        Me.btnFin.HabilitaEnter = False
        Me.btnFin.HabilitaTab = True
        Me.btnFin.Icono = CType(resources.GetObject("btnFin.Icono"), System.Drawing.Icon)
        Me.btnFin.Image = CType(resources.GetObject("btnFin.Image"), System.Drawing.Image)
        Me.btnFin.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFin.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnFin.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnFin.Location = New System.Drawing.Point(693, 0)
        Me.btnFin.MuestraFoco = False
        Me.btnFin.Multilinea = False
        Me.btnFin.Name = "btnFin"
        Me.btnFin.Orden = Nothing
        Me.btnFin.OutlookBar_AlineacionDerecha = True
        Me.btnFin.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnFin.Size = New System.Drawing.Size(74, 33)
        Me.btnFin.TabIndex = 103
        Me.btnFin.Tag1 = Nothing
        Me.btnFin.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnFin.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnFin.Text = "&Fin"
        Me.btnFin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFin.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFin.Texto2 = ""
        Me.btnFin.TextoArribaAbajo = False
        Me.btnFin.UseVisualStyleBackColor = False
        '
        'Alf_03
        '
        Me.Alf_03.A_Mayusculas = False
        Me.Alf_03.A_Minusculas = False
        Me.Alf_03.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_03.AdmitirBlancos = False
        Me.Alf_03.AdmitirLetras = False
        Me.Alf_03.AdmitirNumeros = False
        Me.Alf_03.Ajusta_Alto_Boton = True
        Me.Alf_03.Ajustar_Texto_Imagen = False
        Me.Alf_03.AjustarAnchoCajaSinBoton = True
        Me.Alf_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_03.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_03.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_03.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_03.BackColorTexto = System.Drawing.Color.White
        Me.Alf_03.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_03.BevelWidth_Boton = 1
        Me.Alf_03.BotonBusqueda = False
        Me.Alf_03.BotonEscalarPicture = False
        Me.Alf_03.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Alf_03.BotonHeight = 18
        Me.Alf_03.BotonPicture = Nothing
        Me.Alf_03.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_03.BotonSeparacion = 2
        Me.Alf_03.BotonSiempreVisible = False
        Me.Alf_03.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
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
        Me.Alf_03.EspecialValor = Nothing
        Me.Alf_03.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_03.FocusSelect = False
        Me.Alf_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_03.Font3D_Color = System.Drawing.Color.White
        Me.Alf_03.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_03.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_03.HabilitaCursorAbajo = False
        Me.Alf_03.HabilitaCursorArriba = True
        Me.Alf_03.HabilitaEnter = True
        Me.Alf_03.HabilitaTab = True
        Me.Alf_03.HeightAutoajuste = False
        Me.Alf_03.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_03.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_03.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_03.Insert = False
        Me.Alf_03.Location = New System.Drawing.Point(111, 237)
        Me.Alf_03.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_03.MaxLength = 100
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
        Me.Alf_03.SinFiltro = True
        Me.Alf_03.Size = New System.Drawing.Size(603, 21)
        Me.Alf_03.TabIndex = 3
        Me.Alf_03.TablaCaracteres = ""
        Me.Alf_03.Tag1 = Nothing
        Me.Alf_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_03.Texto_Boton = "..."
        Me.Alf_03.Texto_Enabled = True
        Me.Alf_03.TextoToolTip = ""
        Me.Alf_03.TextoToolTipBoton = ""
        Me.Alf_03.UsarToolTip = False
        Me.Alf_03.UsarToolTipBoton = False
        Me.Alf_03.UtilizarTablaCaracteres = False
        Me.Alf_03.VacioValorPorDefecto = Nothing
        '
        'Alf_02
        '
        Me.Alf_02.A_Mayusculas = False
        Me.Alf_02.A_Minusculas = False
        Me.Alf_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_02.AdmitirBlancos = False
        Me.Alf_02.AdmitirLetras = False
        Me.Alf_02.AdmitirNumeros = False
        Me.Alf_02.Ajusta_Alto_Boton = True
        Me.Alf_02.Ajustar_Texto_Imagen = False
        Me.Alf_02.AjustarAnchoCajaSinBoton = True
        Me.Alf_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_02.BackColorTexto = System.Drawing.Color.White
        Me.Alf_02.BackColorTextoDisabled = System.Drawing.Color.White
        Me.Alf_02.BevelWidth_Boton = 1
        Me.Alf_02.BotonBusqueda = False
        Me.Alf_02.BotonEscalarPicture = False
        Me.Alf_02.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Alf_02.BotonHeight = 18
        Me.Alf_02.BotonPicture = Nothing
        Me.Alf_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_02.BotonSeparacion = 2
        Me.Alf_02.BotonSiempreVisible = False
        Me.Alf_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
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
        Me.Alf_02.EspecialValor = Nothing
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = False
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_02.HabilitaCursorAbajo = False
        Me.Alf_02.HabilitaCursorArriba = True
        Me.Alf_02.HabilitaEnter = True
        Me.Alf_02.HabilitaTab = False
        Me.Alf_02.HeightAutoajuste = False
        Me.Alf_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Alf_02.InactiveBorderColor = System.Drawing.Color.Black
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(111, 213)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 100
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
        Me.Alf_02.SinFiltro = True
        Me.Alf_02.Size = New System.Drawing.Size(603, 21)
        Me.Alf_02.TabIndex = 2
        Me.Alf_02.TablaCaracteres = ""
        Me.Alf_02.Tag1 = Nothing
        Me.Alf_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.Texto_Boton = "..."
        Me.Alf_02.Texto_Enabled = True
        Me.Alf_02.TextoToolTip = ""
        Me.Alf_02.TextoToolTipBoton = ""
        Me.Alf_02.UsarToolTip = False
        Me.Alf_02.UsarToolTipBoton = False
        Me.Alf_02.UtilizarTablaCaracteres = False
        Me.Alf_02.VacioValorPorDefecto = Nothing
        '
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = False
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = False
        Me.Alf_01.AdmitirLetras = True
        Me.Alf_01.AdmitirNumeros = True
        Me.Alf_01.Ajusta_Alto_Boton = True
        Me.Alf_01.Ajustar_Texto_Imagen = False
        Me.Alf_01.AjustarAnchoCajaSinBoton = True
        Me.Alf_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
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
        Me.Alf_01.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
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
        Me.Alf_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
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
        Me.Alf_01.EspecialValor = "F"
        Me.Alf_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_01.FocusSelect = False
        Me.Alf_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_01.Font3D_Color = System.Drawing.Color.White
        Me.Alf_01.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_01.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_01.HabilitaCursorAbajo = False
        Me.Alf_01.HabilitaCursorArriba = True
        Me.Alf_01.HabilitaEnter = True
        Me.Alf_01.HabilitaTab = True
        Me.Alf_01.HeightAutoajuste = False
        Me.Alf_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_01.Insert = False
        Me.Alf_01.Location = New System.Drawing.Point(111, 189)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 100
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
        Me.Alf_01.SinFiltro = True
        Me.Alf_01.Size = New System.Drawing.Size(603, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = Nothing
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = ""
        Me.Alf_01.Texto_Enabled = True
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = "Buscar (F2) - Direcciones del cliente"
        Me.Alf_01.UsarToolTip = True
        Me.Alf_01.UsarToolTipBoton = False
        Me.Alf_01.UtilizarTablaCaracteres = False
        Me.Alf_01.VacioValorPorDefecto = Nothing
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(26, 165)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 21)
        Me.Label1.TabIndex = 18018
        Me.Label1.Text = "Para"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(26, 189)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 21)
        Me.Label2.TabIndex = 18019
        Me.Label2.Text = "C.C."
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(26, 213)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 21)
        Me.Label3.TabIndex = 18020
        Me.Label3.Text = "C.C.O."
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(26, 237)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 21)
        Me.Label4.TabIndex = 18021
        Me.Label4.Text = "Asunto"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(26, 262)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(78, 21)
        Me.Label5.TabIndex = 18022
        Me.Label5.Text = "Adjuntar"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(26, 373)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 21)
        Me.Label6.TabIndex = 18023
        Me.Label6.Text = "Mensaje"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnAdjuntar
        '
        Me.pnAdjuntar.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pnAdjuntar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnAdjuntar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnAdjuntar.ForeColor = System.Drawing.Color.Blue
        Me.pnAdjuntar.Location = New System.Drawing.Point(111, 261)
        Me.pnAdjuntar.Name = "pnAdjuntar"
        Me.pnAdjuntar.Size = New System.Drawing.Size(603, 21)
        Me.pnAdjuntar.TabIndex = 18024
        Me.pnAdjuntar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Mul_00
        '
        Me.Mul_00.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Mul_00.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Mul_00.CaretaAlto = 18
        Me.Mul_00.CaretaAncho = 4
        Me.Mul_00.Control_Foco = Nothing
        Me.Mul_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Mul_00.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Mul_00.EOLTab = True
        Me.Mul_00.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Mul_00.FocusSelect = False
        Me.Mul_00.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mul_00.Location = New System.Drawing.Point(111, 373)
        Me.Mul_00.Multiline = True
        Me.Mul_00.Name = "Mul_00"
        Me.Mul_00.Read_Only = False
        Me.Mul_00.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.Mul_00.Size = New System.Drawing.Size(603, 148)
        Me.Mul_00.TabIndex = 4
        Me.Mul_00.Texto_Enabled = True
        '
        'pnTrazabilidad
        '
        Me.pnTrazabilidad.Ajustar_Fondo = False
        Me.pnTrazabilidad.Ajustar_Texto_Imagen = False
        Me.pnTrazabilidad.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.pnTrazabilidad.AutoCentrado = False
        Me.pnTrazabilidad.BCargando = False
        Me.pnTrazabilidad.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Alzado
        Me.pnTrazabilidad.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Hundido
        Me.pnTrazabilidad.BevelWidth = 2
        Me.pnTrazabilidad.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnTrazabilidad.Color_Form_Ini = System.Drawing.Color.DarkGreen
        Me.pnTrazabilidad.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.pnTrazabilidad.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.pnTrazabilidad.Color_Solido = System.Drawing.SystemColors.Control
        Me.pnTrazabilidad.Controls.Add(Me.List1)
        Me.pnTrazabilidad.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.pnTrazabilidad.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.pnTrazabilidad.Font3D_Color = System.Drawing.Color.Empty
        Me.pnTrazabilidad.FontCaption = New System.Drawing.Font("Arial Narrow", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTrazabilidad.FontCaption_Color = System.Drawing.Color.White
        Me.pnTrazabilidad.FontTextSimilForm = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnTrazabilidad.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.pnTrazabilidad.FormAnchoBarra = 16
        Me.pnTrazabilidad.FormBotonCerrar = False
        Me.pnTrazabilidad.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.pnTrazabilidad.GradosGiro_Texto = 0!
        Me.pnTrazabilidad.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.pnTrazabilidad.Location = New System.Drawing.Point(26, 39)
        Me.pnTrazabilidad.Multilinea = False
        Me.pnTrazabilidad.Name = "pnTrazabilidad"
        Me.pnTrazabilidad.Padding = New System.Windows.Forms.Padding(1, 16, 1, 1)
        Me.pnTrazabilidad.Personalizado = Nothing
        Me.pnTrazabilidad.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnTrazabilidad.SimilForm = True
        Me.pnTrazabilidad.Size = New System.Drawing.Size(688, 120)
        Me.pnTrazabilidad.StreechImagen = False
        Me.pnTrazabilidad.TabIndex = 18025
        Me.pnTrazabilidad.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.pnTrazabilidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.pnTrazabilidad.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopLeft
        Me.pnTrazabilidad.Texto = ""
        Me.pnTrazabilidad.Texto_SimilForm = "E-mails"
        Me.pnTrazabilidad.Timer_Activo = False
        Me.pnTrazabilidad.Timer_Tiempo = 500
        Me.pnTrazabilidad.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'List1
        '
        Me.List1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.List1.FormattingEnabled = True
        Me.List1.Location = New System.Drawing.Point(8, 26)
        Me.List1.Name = "List1"
        Me.List1.Size = New System.Drawing.Size(676, 82)
        Me.List1.TabIndex = 1001
        '
        'GridDocAsociados
        '
        Me.GridDocAsociados.AutoResize = True
        Me.GridDocAsociados.AutoSearchDelay = 2.0R
        Me.GridDocAsociados.BackColorBkg = System.Drawing.SystemColors.Control
        Me.GridDocAsociados.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle
        Me.GridDocAsociados.Cols = 4
        Me.GridDocAsociados.ColumnInfo = "4,1,0,0,0,100,Columns:"
        Me.GridDocAsociados.ExplorerBar = C1.Win.C1FlexGrid.Classic.ExplorerBarSettings.flexExNone
        Me.GridDocAsociados.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridDocAsociados.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.GridDocAsociados.Location = New System.Drawing.Point(26, 286)
        Me.GridDocAsociados.Name = "GridDocAsociados"
        Me.GridDocAsociados.NodeClosedPicture = Nothing
        Me.GridDocAsociados.NodeOpenPicture = Nothing
        Me.GridDocAsociados.OutlineCol = -1
        Me.GridDocAsociados.Size = New System.Drawing.Size(686, 81)
        Me.GridDocAsociados.StyleInfo = resources.GetString("GridDocAsociados.StyleInfo")
        Me.GridDocAsociados.TabIndex = 18026
        Me.GridDocAsociados.TreeColor = System.Drawing.Color.DarkGray
        '
        'Btn_02
        '
        Me.Btn_02.Ajustar_Texto_Imagen = False
        Me.Btn_02.AjustesLocalizacionTexto = New System.Drawing.Point(-20, 0)
        Me.Btn_02.BCargando = False
        Me.Btn_02.BevelWidth = 1
        Me.Btn_02.BotonEscalarPicture = False
        Me.Btn_02.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Btn_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.Btn_02.CambioSentidoDegradado = 0
        Me.Btn_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.Check_Checked = False
        Me.Btn_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Btn_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.Btn_02.Check_Usar = False
        Me.Btn_02.CheckState = False
        Me.Btn_02.CheckState_Usar = False
        Me.Btn_02.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Btn_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_02.Color_Solido = System.Drawing.Color.Red
        Me.Btn_02.ColorFuente = System.Drawing.Color.Black
        Me.Btn_02.Control_Foco = Nothing
        Me.Btn_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_02.Dibujar_Efecto_Hover = True
        Me.Btn_02.Dibujar_Efecto_Presionado = True
        Me.Btn_02.DibujarBorde = False
        Me.Btn_02.EfectoHoverDefecto = False
        Me.Btn_02.EfectoPresionadoDefecto = True
        Me.Btn_02.EspecialTecla = 0
        Me.Btn_02.EspecialValor = Nothing
        Me.Btn_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_02.Font3D_Color = System.Drawing.Color.White
        Me.Btn_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_02.HabilitaCursorAbajo = True
        Me.Btn_02.HabilitaCursorArriba = True
        Me.Btn_02.HabilitaEnter = True
        Me.Btn_02.HabilitaTab = True
        Me.Btn_02.Icono = CType(resources.GetObject("Btn_02.Icono"), System.Drawing.Icon)
        Me.Btn_02.Image = CType(resources.GetObject("Btn_02.Image"), System.Drawing.Image)
        Me.Btn_02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_02.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_02.Location = New System.Drawing.Point(723, 342)
        Me.Btn_02.MuestraFoco = True
        Me.Btn_02.Multilinea = False
        Me.Btn_02.Name = "Btn_02"
        Me.Btn_02.Orden = Nothing
        Me.Btn_02.OutlookBar_AlineacionDerecha = False
        Me.Btn_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_02.Size = New System.Drawing.Size(28, 27)
        Me.Btn_02.TabIndex = 18030
        Me.Btn_02.Tag1 = Nothing
        Me.Btn_02.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_02.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_02.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_02.Texto2 = ""
        Me.Btn_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.Btn_02, "Ver documento")
        Me.Btn_02.UseVisualStyleBackColor = False
        '
        'Btn_01
        '
        Me.Btn_01.Ajustar_Texto_Imagen = False
        Me.Btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(-5, 0)
        Me.Btn_01.BCargando = False
        Me.Btn_01.BevelWidth = 1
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
        Me.Btn_01.CheckState_Usar = False
        Me.Btn_01.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Btn_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_01.Color_Solido = System.Drawing.Color.Red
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
        Me.Btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_01.Font3D_Color = System.Drawing.Color.White
        Me.Btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_01.HabilitaCursorAbajo = True
        Me.Btn_01.HabilitaCursorArriba = True
        Me.Btn_01.HabilitaEnter = True
        Me.Btn_01.HabilitaTab = True
        Me.Btn_01.Icono = CType(resources.GetObject("Btn_01.Icono"), System.Drawing.Icon)
        Me.Btn_01.Image = CType(resources.GetObject("Btn_01.Image"), System.Drawing.Image)
        Me.Btn_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_01.Location = New System.Drawing.Point(723, 314)
        Me.Btn_01.MuestraFoco = True
        Me.Btn_01.Multilinea = False
        Me.Btn_01.Name = "Btn_01"
        Me.Btn_01.Orden = Nothing
        Me.Btn_01.OutlookBar_AlineacionDerecha = False
        Me.Btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_01.Size = New System.Drawing.Size(28, 27)
        Me.Btn_01.TabIndex = 18029
        Me.Btn_01.Tag1 = Nothing
        Me.Btn_01.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_01.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_01.Texto2 = ""
        Me.Btn_01.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.Btn_01, "Eliminar documento")
        Me.Btn_01.UseVisualStyleBackColor = False
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.Btn_00.BCargando = False
        Me.Btn_00.BevelWidth = 1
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
        Me.Btn_00.CheckState_Usar = False
        Me.Btn_00.Color_Borde_Hover_Claro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Btn_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Btn_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Btn_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Btn_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Btn_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Btn_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Btn_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Btn_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Btn_00.Color_Solido = System.Drawing.Color.Red
        Me.Btn_00.ColorFuente = System.Drawing.Color.Black
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = True
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = False
        Me.Btn_00.EfectoHoverDefecto = False
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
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
        Me.Btn_00.Location = New System.Drawing.Point(723, 286)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(28, 27)
        Me.Btn_00.TabIndex = 18028
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(5.0!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(10, 6, 10, 13)
        Me.Btn_00.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.Btn_00, "Adjuntar Documento")
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'frmEnvioEmail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(767, 532)
        Me.Controls.Add(Me.Btn_02)
        Me.Controls.Add(Me.Btn_01)
        Me.Controls.Add(Me.Btn_00)
        Me.Controls.Add(Me.GridDocAsociados)
        Me.Controls.Add(Me.pnTrazabilidad)
        Me.Controls.Add(Me.Mul_00)
        Me.Controls.Add(Me.pnAdjuntar)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Alf_01)
        Me.Controls.Add(Me.Alf_02)
        Me.Controls.Add(Me.Alf_03)
        Me.Controls.Add(Me.oBotonera)
        Me.Controls.Add(Me.Alf_00)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmEnvioEmail"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Envio de E-mails"
        Me.oBotonera.ResumeLayout(False)
        Me.pnTrazabilidad.ResumeLayout(False)
        CType(Me.GridDocAsociados, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnAceptar As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnFin As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_03 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents pnAdjuntar As System.Windows.Forms.Label
    Friend WithEvents Mul_00 As SicontrolesWindowsNET.Texto.SicoTextoMultilinea
    Friend WithEvents pnTrazabilidad As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents List1 As ListBox
    Friend WithEvents GridDocAsociados As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic
    Friend WithEvents Btn_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
