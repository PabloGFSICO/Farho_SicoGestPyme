<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPonpaiscbarras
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPonpaiscbarras))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Bt_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Bt_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Pndesde = New System.Windows.Forms.Label()
        Me.SicoPanel6 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.SicoPanel5 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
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
        'Bt_02
        '
        Me.Bt_02.Ajustar_Texto_Imagen = False
        Me.Bt_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Bt_02.BCargando = False
        Me.Bt_02.BevelWidth = 1
        Me.Bt_02.BotonEscalarPicture = False
        Me.Bt_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Bt_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.Bt_02.CambioSentidoDegradado = 0
        Me.Bt_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_02.Check_Checked = False
        Me.Bt_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Bt_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.Bt_02.Check_Usar = False
        Me.Bt_02.CheckState = False
        Me.Bt_02.CheckState_Color = False
        Me.Bt_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Bt_02.CheckState_Usar = False
        Me.Bt_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Bt_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Bt_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Bt_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Bt_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Bt_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_02.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Bt_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Bt_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Bt_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Bt_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Bt_02.ColorFuente = System.Drawing.Color.Black
        Me.Bt_02.Control_Foco = Nothing
        Me.Bt_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Bt_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Bt_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Bt_02.Dibujar_Efecto_Hover = True
        Me.Bt_02.Dibujar_Efecto_Presionado = True
        Me.Bt_02.DibujarBorde = False
        Me.Bt_02.EfectoHoverDefecto = True
        Me.Bt_02.EfectoPresionadoDefecto = True
        Me.Bt_02.EspecialTecla = 0
        Me.Bt_02.EspecialValor = Nothing
        Me.Bt_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Bt_02.Font3D_Color = System.Drawing.Color.White
        Me.Bt_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_02.HabilitaCursorAbajo = True
        Me.Bt_02.HabilitaCursorArriba = True
        Me.Bt_02.HabilitaEnter = True
        Me.Bt_02.HabilitaTab = True
        Me.Bt_02.Icono = CType(resources.GetObject("Bt_02.Icono"), System.Drawing.Icon)
        Me.Bt_02.Image = CType(resources.GetObject("Bt_02.Image"), System.Drawing.Image)
        Me.Bt_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Bt_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Bt_02.Location = New System.Drawing.Point(551, 209)
        Me.Bt_02.MuestraFoco = True
        Me.Bt_02.Multilinea = False
        Me.Bt_02.Name = "Bt_02"
        Me.Bt_02.Orden = Nothing
        Me.Bt_02.OutlookBar_AlineacionDerecha = False
        Me.Bt_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Bt_02.Size = New System.Drawing.Size(61, 25)
        Me.Bt_02.TabIndex = 3
        Me.Bt_02.Tag1 = Nothing
        Me.Bt_02.TamCajaEnter = New System.Drawing.SizeF(24.47379!, 13.82519!)
        Me.Bt_02.TamCajaEnterRc = New System.Drawing.Rectangle(34, 6, 29, 13)
        Me.Bt_02.Text = "Fin"
        Me.Bt_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bt_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Bt_02.Texto2 = ""
        Me.Bt_02.TextoArribaAbajo = False
        Me.Bt_02.UseVisualStyleBackColor = False
        '
        'Bt_01
        '
        Me.Bt_01.Ajustar_Texto_Imagen = False
        Me.Bt_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Bt_01.BCargando = False
        Me.Bt_01.BevelWidth = 1
        Me.Bt_01.BotonEscalarPicture = False
        Me.Bt_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Bt_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.Bt_01.CambioSentidoDegradado = 0
        Me.Bt_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_01.Check_Checked = False
        Me.Bt_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.Bt_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.Bt_01.Check_Usar = False
        Me.Bt_01.CheckState = False
        Me.Bt_01.CheckState_Color = False
        Me.Bt_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.Bt_01.CheckState_Usar = False
        Me.Bt_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Bt_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.Bt_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.Bt_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Bt_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.Bt_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.Bt_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Bt_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Bt_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Bt_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Bt_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Bt_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.Bt_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Bt_01.ColorFuente = System.Drawing.Color.Black
        Me.Bt_01.Control_Foco = Nothing
        Me.Bt_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Bt_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Bt_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Bt_01.Dibujar_Efecto_Hover = True
        Me.Bt_01.Dibujar_Efecto_Presionado = True
        Me.Bt_01.DibujarBorde = False
        Me.Bt_01.EfectoHoverDefecto = True
        Me.Bt_01.EfectoPresionadoDefecto = True
        Me.Bt_01.EspecialTecla = 0
        Me.Bt_01.EspecialValor = Nothing
        Me.Bt_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Bt_01.Font3D_Color = System.Drawing.Color.White
        Me.Bt_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_01.HabilitaCursorAbajo = True
        Me.Bt_01.HabilitaCursorArriba = True
        Me.Bt_01.HabilitaEnter = True
        Me.Bt_01.HabilitaTab = True
        Me.Bt_01.Icono = CType(resources.GetObject("Bt_01.Icono"), System.Drawing.Icon)
        Me.Bt_01.Image = CType(resources.GetObject("Bt_01.Image"), System.Drawing.Image)
        Me.Bt_01.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Bt_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Bt_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Bt_01.Location = New System.Drawing.Point(431, 209)
        Me.Bt_01.MuestraFoco = True
        Me.Bt_01.Multilinea = False
        Me.Bt_01.Name = "Bt_01"
        Me.Bt_01.Orden = Nothing
        Me.Bt_01.OutlookBar_AlineacionDerecha = False
        Me.Bt_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Bt_01.Size = New System.Drawing.Size(117, 25)
        Me.Bt_01.TabIndex = 2
        Me.Bt_01.Tag1 = Nothing
        Me.Bt_01.TamCajaEnter = New System.Drawing.SizeF(124.6715!, 13.82519!)
        Me.Bt_01.TamCajaEnterRc = New System.Drawing.Rectangle(26, 6, 129, 13)
        Me.Bt_01.Text = "Graba Cambio"
        Me.Bt_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bt_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Bt_01.Texto2 = ""
        Me.Bt_01.TextoArribaAbajo = False
        Me.Bt_01.UseVisualStyleBackColor = False
        '
        'Alf_00
        '
        Me.Alf_00.A_Mayusculas = True
        Me.Alf_00.A_Minusculas = False
        Me.Alf_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_00.AdmitirBlancos = False
        Me.Alf_00.AdmitirLetras = False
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
        Me.Alf_00.BotonEscalarPicture = True
        Me.Alf_00.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_00.BotonHeight = 18
        Me.Alf_00.BotonPicture = CType(resources.GetObject("Alf_00.BotonPicture"), System.Drawing.Image)
        Me.Alf_00.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_00.BotonSeparacion = 2
        Me.Alf_00.BotonSiempreVisible = False
        Me.Alf_00.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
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
        Me.Alf_00.FocusSelect = True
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
        Me.Alf_00.Location = New System.Drawing.Point(136, 77)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 5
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
        Me.Alf_00.Size = New System.Drawing.Size(71, 21)
        Me.Alf_00.TabIndex = 0
        Me.Alf_00.TablaCaracteres = ""
        Me.Alf_00.Tag1 = Nothing
        Me.Alf_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.Texto_Boton = "..."
        Me.Alf_00.Texto_Enabled = True
        Me.Alf_00.TextoToolTip = ""
        Me.Alf_00.TextoToolTipBoton = ""
        Me.Alf_00.UsarToolTip = False
        Me.Alf_00.UsarToolTipBoton = False
        Me.Alf_00.UtilizarTablaCaracteres = False
        Me.Alf_00.VacioValorPorDefecto = Nothing
        '
        'Pndesde
        '
        Me.Pndesde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Pndesde.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pndesde.ForeColor = System.Drawing.Color.Blue
        Me.Pndesde.Location = New System.Drawing.Point(212, 77)
        Me.Pndesde.Name = "Pndesde"
        Me.Pndesde.Size = New System.Drawing.Size(410, 21)
        Me.Pndesde.TabIndex = 18024
        Me.Pndesde.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SicoPanel6
        '
        Me.SicoPanel6.Ajustar_Fondo = False
        Me.SicoPanel6.Ajustar_Texto_Imagen = False
        Me.SicoPanel6.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel6.AutoCentrado = False
        Me.SicoPanel6.BCargando = False
        Me.SicoPanel6.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel6.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel6.BevelWidth = 1
        Me.SicoPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel6.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel6.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel6.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel6.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel6.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel6.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel6.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel6.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel6.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel6.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel6.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel6.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel6.FormAnchoBarra = 20
        Me.SicoPanel6.FormBotonCerrar = False
        Me.SicoPanel6.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel6.GradosGiro_Texto = 0!
        Me.SicoPanel6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SicoPanel6.Location = New System.Drawing.Point(14, 77)
        Me.SicoPanel6.Multilinea = False
        Me.SicoPanel6.Name = "SicoPanel6"
        Me.SicoPanel6.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel6.Personalizado = "..."
        Me.SicoPanel6.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel6.SimilForm = False
        Me.SicoPanel6.Size = New System.Drawing.Size(119, 21)
        Me.SicoPanel6.StreechImagen = False
        Me.SicoPanel6.TabIndex = 10053
        Me.SicoPanel6.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel6.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel6.Texto = "Código Proveedor"
        Me.SicoPanel6.Texto_SimilForm = ""
        Me.SicoPanel6.Timer_Activo = False
        Me.SicoPanel6.Timer_Tiempo = 500
        Me.SicoPanel6.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'SicoPanel5
        '
        Me.SicoPanel5.Ajustar_Fondo = False
        Me.SicoPanel5.Ajustar_Texto_Imagen = False
        Me.SicoPanel5.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel5.AutoCentrado = False
        Me.SicoPanel5.BCargando = False
        Me.SicoPanel5.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel5.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel5.BevelWidth = 1
        Me.SicoPanel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SicoPanel5.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel5.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel5.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel5.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel5.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel5.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel5.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel5.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel5.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel5.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel5.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel5.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel5.FormAnchoBarra = 20
        Me.SicoPanel5.FormBotonCerrar = False
        Me.SicoPanel5.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel5.GradosGiro_Texto = 0!
        Me.SicoPanel5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SicoPanel5.Location = New System.Drawing.Point(14, 104)
        Me.SicoPanel5.Multilinea = False
        Me.SicoPanel5.Name = "SicoPanel5"
        Me.SicoPanel5.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel5.Personalizado = "..."
        Me.SicoPanel5.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel5.SimilForm = False
        Me.SicoPanel5.Size = New System.Drawing.Size(119, 21)
        Me.SicoPanel5.StreechImagen = False
        Me.SicoPanel5.TabIndex = 10053
        Me.SicoPanel5.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel5.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleLeft
        Me.SicoPanel5.Texto = "Código Pais"
        Me.SicoPanel5.Texto_SimilForm = ""
        Me.SicoPanel5.Timer_Activo = False
        Me.SicoPanel5.Timer_Tiempo = 500
        Me.SicoPanel5.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'Alf_01
        '
        Me.Alf_01.A_Mayusculas = True
        Me.Alf_01.A_Minusculas = False
        Me.Alf_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_01.AdmitirBlancos = True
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
        Me.Alf_01.BotonEscalarPicture = True
        Me.Alf_01.BotonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.Alf_01.BotonHeight = 18
        Me.Alf_01.BotonPicture = CType(resources.GetObject("Alf_01.BotonPicture"), System.Drawing.Image)
        Me.Alf_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Alf_01.BotonSeparacion = 2
        Me.Alf_01.BotonSiempreVisible = False
        Me.Alf_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.F2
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
        Me.Alf_01.FocusSelect = True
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
        Me.Alf_01.Location = New System.Drawing.Point(136, 104)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 1
        Me.Alf_01.MaxLengthAutoAjuste = True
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
        Me.Alf_01.Size = New System.Drawing.Size(28, 21)
        Me.Alf_01.TabIndex = 1
        Me.Alf_01.TablaCaracteres = ""
        Me.Alf_01.Tag1 = Nothing
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = "..."
        Me.Alf_01.Texto_Enabled = True
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = ""
        Me.Alf_01.UsarToolTip = False
        Me.Alf_01.UsarToolTipBoton = False
        Me.Alf_01.UtilizarTablaCaracteres = False
        Me.Alf_01.VacioValorPorDefecto = Nothing
        '
        'frmPonpaiscbarras
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(647, 246)
        Me.Controls.Add(Me.Alf_00)
        Me.Controls.Add(Me.Bt_02)
        Me.Controls.Add(Me.Alf_01)
        Me.Controls.Add(Me.Pndesde)
        Me.Controls.Add(Me.SicoPanel5)
        Me.Controls.Add(Me.Bt_01)
        Me.Controls.Add(Me.SicoPanel6)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmPonpaiscbarras"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Añade Código Pais al Código de Barras"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Bt_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Bt_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Pndesde As System.Windows.Forms.Label
    Friend WithEvents SicoPanel6 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents SicoPanel5 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
End Class
