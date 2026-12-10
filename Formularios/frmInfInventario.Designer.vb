<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInfInventario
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInfInventario))
        Dim ClsTotalesListado1 As SicoLstNet2013.clsTotalesListado = New SicoLstNet2013.clsTotalesListado()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Tab = New System.Windows.Forms.TabControl()
        Me.tbFamilia = New System.Windows.Forms.TabPage()
        Me.pnDesFamilia = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.tbProveedor = New System.Windows.Forms.TabPage()
        Me.pnDesFamiliaPro = New System.Windows.Forms.Label()
        Me.pnDesProveedor = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Alf_02 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.LP = New SicoLstNet2013.Listador()
        Me.lstAlmacenes = New System.Windows.Forms.CheckedListBox()
        Me.SicoGroupBox5 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Opt_01 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_00 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.SicoGroupBox1 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Opt_09 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Chk_01 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Opt_08 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_07 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Chk_00 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.SicoGroupBox2 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Opt_14 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_13 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_12 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_11 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_10 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.SicoGroupBox3 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Chk_04 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Chk_03 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Opt_03 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_02 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.grpValoracion = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.Chk_02 = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Opt_06 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_05 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.Opt_04 = New SicontrolesWindowsNET.OptionButton.SicoOption()
        Me.SicoGroupBox4 = New SicontrolesWindowsNET.GroupBox.SicoGroupBox()
        Me.tbArticulo = New System.Windows.Forms.TabPage()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Tab.SuspendLayout()
        Me.tbFamilia.SuspendLayout()
        Me.tbProveedor.SuspendLayout()
        Me.oBotonera.SuspendLayout()
        Me.SicoGroupBox5.SuspendLayout()
        Me.SicoGroupBox1.SuspendLayout()
        Me.SicoGroupBox2.SuspendLayout()
        Me.SicoGroupBox3.SuspendLayout()
        Me.grpValoracion.SuspendLayout()
        Me.SicoGroupBox4.SuspendLayout()
        Me.tbArticulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnOpciones_02
        '
        Me.btnOpciones_02.Ajustar_Texto_Imagen = False
        Me.btnOpciones_02.AjustesLocalizacionTexto = New System.Drawing.Point(-10, 0)
        Me.btnOpciones_02.BCargando = False
        Me.btnOpciones_02.BevelWidth = 0
        Me.btnOpciones_02.BotonEscalarPicture = False
        Me.btnOpciones_02.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_02.CambioSentidoDegradado = 0
        Me.btnOpciones_02.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.Check_Checked = False
        Me.btnOpciones_02.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_02.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_02.Check_Usar = False
        Me.btnOpciones_02.CheckState = False
        Me.btnOpciones_02.CheckState_Color = False
        Me.btnOpciones_02.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_02.CheckState_Usar = False
        Me.btnOpciones_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_02.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_02.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_02.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_02.Color_Focus_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_02.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_02.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_02.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_02.Control_Foco = Nothing
        Me.btnOpciones_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_02.Dibujar_Efecto_Hover = True
        Me.btnOpciones_02.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_02.DibujarBorde = False
        Me.btnOpciones_02.EfectoHoverDefecto = True
        Me.btnOpciones_02.EfectoPresionadoDefecto = True
        Me.btnOpciones_02.EspecialTecla = 0
        Me.btnOpciones_02.EspecialValor = Nothing
        Me.btnOpciones_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_02.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_02.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_02.HabilitaCursorAbajo = True
        Me.btnOpciones_02.HabilitaCursorArriba = True
        Me.btnOpciones_02.HabilitaEnter = False
        Me.btnOpciones_02.HabilitaTab = True
        Me.btnOpciones_02.Icono = CType(resources.GetObject("btnOpciones_02.Icono"), System.Drawing.Icon)
        Me.btnOpciones_02.Image = CType(resources.GetObject("btnOpciones_02.Image"), System.Drawing.Image)
        Me.btnOpciones_02.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_02.Location = New System.Drawing.Point(607, 0)
        Me.btnOpciones_02.MuestraFoco = True
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(74, 33)
        Me.btnOpciones_02.TabIndex = 22
        Me.btnOpciones_02.Tag1 = Nothing
        Me.btnOpciones_02.TamCajaEnter = New System.Drawing.SizeF(32.03092!, 13.82519!)
        Me.btnOpciones_02.TamCajaEnterRc = New System.Drawing.Rectangle(24, 13, 37, 13)
        Me.btnOpciones_02.Text = "&Fin"
        Me.btnOpciones_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_02.Texto2 = ""
        Me.btnOpciones_02.TextoArribaAbajo = False
        Me.ToolTip1.SetToolTip(Me.btnOpciones_02, "Salir")
        Me.btnOpciones_02.UseVisualStyleBackColor = False
        '
        'Tab
        '
        Me.Tab.Controls.Add(Me.tbFamilia)
        Me.Tab.Controls.Add(Me.tbProveedor)
        Me.Tab.Controls.Add(Me.tbArticulo)
        Me.Tab.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab.ItemSize = New System.Drawing.Size(110, 30)
        Me.Tab.Location = New System.Drawing.Point(12, 48)
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedIndex = 0
        Me.Tab.Size = New System.Drawing.Size(655, 124)
        Me.Tab.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight
        Me.Tab.TabIndex = 15025
        '
        'tbFamilia
        '
        Me.tbFamilia.BackColor = System.Drawing.SystemColors.Control
        Me.tbFamilia.Controls.Add(Me.pnDesFamilia)
        Me.tbFamilia.Controls.Add(Me.Label2)
        Me.tbFamilia.Controls.Add(Me.Alf_00)
        Me.tbFamilia.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbFamilia.Location = New System.Drawing.Point(4, 34)
        Me.tbFamilia.Name = "tbFamilia"
        Me.tbFamilia.Padding = New System.Windows.Forms.Padding(3)
        Me.tbFamilia.Size = New System.Drawing.Size(647, 86)
        Me.tbFamilia.TabIndex = 0
        Me.tbFamilia.Text = "Por Familia"
        '
        'pnDesFamilia
        '
        Me.pnDesFamilia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesFamilia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesFamilia.ForeColor = System.Drawing.Color.Blue
        Me.pnDesFamilia.Location = New System.Drawing.Point(220, 22)
        Me.pnDesFamilia.Name = "pnDesFamilia"
        Me.pnDesFamilia.Size = New System.Drawing.Size(414, 21)
        Me.pnDesFamilia.TabIndex = 15130
        Me.pnDesFamilia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(7, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 21)
        Me.Label2.TabIndex = 15129
        Me.Label2.Text = "Familia"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Alf_00.HabilitaCursorArriba = True
        Me.Alf_00.HabilitaEnter = True
        Me.Alf_00.HabilitaTab = True
        Me.Alf_00.HeightAutoajuste = False
        Me.Alf_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_00.Insert = False
        Me.Alf_00.Location = New System.Drawing.Point(98, 22)
        Me.Alf_00.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_00.MaxLength = 10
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
        Me.Alf_00.SinFiltro = True
        Me.Alf_00.Size = New System.Drawing.Size(117, 21)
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
        'tbProveedor
        '
        Me.tbProveedor.BackColor = System.Drawing.SystemColors.Control
        Me.tbProveedor.Controls.Add(Me.pnDesFamiliaPro)
        Me.tbProveedor.Controls.Add(Me.pnDesProveedor)
        Me.tbProveedor.Controls.Add(Me.Label3)
        Me.tbProveedor.Controls.Add(Me.Label1)
        Me.tbProveedor.Controls.Add(Me.Alf_02)
        Me.tbProveedor.Controls.Add(Me.Alf_01)
        Me.tbProveedor.Location = New System.Drawing.Point(4, 34)
        Me.tbProveedor.Name = "tbProveedor"
        Me.tbProveedor.Size = New System.Drawing.Size(647, 86)
        Me.tbProveedor.TabIndex = 2
        Me.tbProveedor.Text = "Por Proveedor"
        '
        'pnDesFamiliaPro
        '
        Me.pnDesFamiliaPro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesFamiliaPro.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesFamiliaPro.ForeColor = System.Drawing.Color.Blue
        Me.pnDesFamiliaPro.Location = New System.Drawing.Point(219, 51)
        Me.pnDesFamiliaPro.Name = "pnDesFamiliaPro"
        Me.pnDesFamiliaPro.Size = New System.Drawing.Size(414, 21)
        Me.pnDesFamiliaPro.TabIndex = 15133
        Me.pnDesFamiliaPro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnDesProveedor
        '
        Me.pnDesProveedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesProveedor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesProveedor.ForeColor = System.Drawing.Color.Blue
        Me.pnDesProveedor.Location = New System.Drawing.Point(177, 22)
        Me.pnDesProveedor.Name = "pnDesProveedor"
        Me.pnDesProveedor.Size = New System.Drawing.Size(456, 21)
        Me.pnDesProveedor.TabIndex = 15132
        Me.pnDesProveedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(7, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 21)
        Me.Label3.TabIndex = 15131
        Me.Label3.Text = "Proveedor"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 51)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 21)
        Me.Label1.TabIndex = 15130
        Me.Label1.Text = "Familia"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Alf_02
        '
        Me.Alf_02.A_Mayusculas = False
        Me.Alf_02.A_Minusculas = False
        Me.Alf_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Alf_02.AdmitirBlancos = False
        Me.Alf_02.AdmitirLetras = True
        Me.Alf_02.AdmitirNumeros = True
        Me.Alf_02.Ajusta_Alto_Boton = True
        Me.Alf_02.Ajustar_Texto_Imagen = False
        Me.Alf_02.AjustarAnchoCajaSinBoton = True
        Me.Alf_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Alf_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.Alf_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Alf_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Alf_02.BackColorTexto = System.Drawing.Color.White
        Me.Alf_02.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Alf_02.BevelWidth_Boton = 2
        Me.Alf_02.BotonBusqueda = True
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
        Me.Alf_02.Careta = SicontrolesWindowsNET.eTipoCareta.CPersonalizada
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
        Me.Alf_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Control_Seleccionado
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
        Me.Alf_02.EspecialTecla = 27
        Me.Alf_02.EspecialValor = "F"
        Me.Alf_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_02.FocusSelect = True
        Me.Alf_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Alf_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Alf_02.Font3D_Color = System.Drawing.Color.White
        Me.Alf_02.ForeColorTexto = System.Drawing.Color.Black
        Me.Alf_02.ForeColorTextoDisabled = System.Drawing.Color.Black
        Me.Alf_02.HabilitaCursorAbajo = False
        Me.Alf_02.HabilitaCursorArriba = True
        Me.Alf_02.HabilitaEnter = True
        Me.Alf_02.HabilitaTab = True
        Me.Alf_02.HeightAutoajuste = False
        Me.Alf_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Alf_02.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Alf_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Alf_02.Insert = False
        Me.Alf_02.Location = New System.Drawing.Point(98, 51)
        Me.Alf_02.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_02.MaxLength = 10
        Me.Alf_02.MaxLengthAutoAjuste = True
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
        Me.Alf_02.Size = New System.Drawing.Size(117, 21)
        Me.Alf_02.TabIndex = 101
        Me.Alf_02.TablaCaracteres = ""
        Me.Alf_02.Tag1 = Nothing
        Me.Alf_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_02.Texto_Boton = ""
        Me.Alf_02.Texto_Enabled = True
        Me.Alf_02.TextoToolTip = ""
        Me.Alf_02.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_02.UsarToolTip = True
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
        Me.Alf_01.AdmitirLetras = False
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
        Me.Alf_01.BotonBusqueda = True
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
        Me.Alf_01.EspecialTecla = 27
        Me.Alf_01.EspecialValor = "F"
        Me.Alf_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.Alf_01.FocusSelect = True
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
        Me.Alf_01.Location = New System.Drawing.Point(98, 22)
        Me.Alf_01.MargenTexto = New System.Drawing.Size(1, 1)
        Me.Alf_01.MaxLength = 5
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
        Me.Alf_01.SinFiltro = False
        Me.Alf_01.Size = New System.Drawing.Size(75, 21)
        Me.Alf_01.TabIndex = 100
        Me.Alf_01.TablaCaracteres = "0123456789*"
        Me.Alf_01.Tag1 = Nothing
        Me.Alf_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Alf_01.Texto_Boton = ""
        Me.Alf_01.Texto_Enabled = True
        Me.Alf_01.TextoToolTip = ""
        Me.Alf_01.TextoToolTipBoton = "Buscar (F2)"
        Me.Alf_01.UsarToolTip = True
        Me.Alf_01.UsarToolTipBoton = False
        Me.Alf_01.UtilizarTablaCaracteres = True
        Me.Alf_01.VacioValorPorDefecto = Nothing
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
        Me.oBotonera.Botones = New SicontrolesWindowsNET.Boton.SicoBoton() {Me.btnOpciones_00, Me.btnOpciones_01, Me.btnOpciones_02}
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
        Me.oBotonera.Color_Focus_Plano = System.Drawing.Color.Gray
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
        Me.oBotonera.Controls.Add(Me.btnOpciones_01)
        Me.oBotonera.Controls.Add(Me.btnOpciones_00)
        Me.oBotonera.Controls.Add(Me.btnOpciones_02)
        Me.oBotonera.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.oBotonera.DesvioBoton = New System.Drawing.Size(0, 0)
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
        Me.oBotonera.Padding = New System.Windows.Forms.Padding(1)
        Me.oBotonera.PaddingBotones = False
        Me.oBotonera.PermitirSeparador = True
        Me.oBotonera.Personalizado = "..."
        Me.oBotonera.PrefijoSeparadores = "Sep"
        Me.oBotonera.SelectedIndex = -1
        Me.oBotonera.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.Sentido_GradientMode_Panel = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.oBotonera.SeparacionBotones = 3
        Me.oBotonera.SimilForm = False
        Me.oBotonera.Size = New System.Drawing.Size(681, 33)
        Me.oBotonera.StreechImagen = False
        Me.oBotonera.TabIndex = 18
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
        'btnOpciones_00
        '
        Me.btnOpciones_00.Ajustar_Texto_Imagen = False
        Me.btnOpciones_00.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.btnOpciones_00.BCargando = False
        Me.btnOpciones_00.BevelWidth = 0
        Me.btnOpciones_00.BotonEscalarPicture = False
        Me.btnOpciones_00.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_00.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_00.CambioSentidoDegradado = 0
        Me.btnOpciones_00.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_00.Check_Checked = False
        Me.btnOpciones_00.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_00.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_00.Check_Usar = False
        Me.btnOpciones_00.CheckState = False
        Me.btnOpciones_00.CheckState_Color = False
        Me.btnOpciones_00.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_00.CheckState_Usar = False
        Me.btnOpciones_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_00.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_00.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_00.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_00.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_00.Color_Focus_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_00.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_00.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_00.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_00.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_00.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_00.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_00.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_00.Control_Foco = Nothing
        Me.btnOpciones_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_00.Dibujar_Efecto_Hover = True
        Me.btnOpciones_00.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_00.DibujarBorde = False
        Me.btnOpciones_00.EfectoHoverDefecto = True
        Me.btnOpciones_00.EfectoPresionadoDefecto = True
        Me.btnOpciones_00.EspecialTecla = 0
        Me.btnOpciones_00.EspecialValor = Nothing
        Me.btnOpciones_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_00.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_00.HabilitaCursorAbajo = True
        Me.btnOpciones_00.HabilitaCursorArriba = True
        Me.btnOpciones_00.HabilitaEnter = False
        Me.btnOpciones_00.HabilitaTab = True
        Me.btnOpciones_00.Image = CType(resources.GetObject("btnOpciones_00.Image"), System.Drawing.Image)
        Me.btnOpciones_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_00.Location = New System.Drawing.Point(0, 0)
        Me.btnOpciones_00.MuestraFoco = True
        Me.btnOpciones_00.Multilinea = False
        Me.btnOpciones_00.Name = "btnOpciones_00"
        Me.btnOpciones_00.Orden = Nothing
        Me.btnOpciones_00.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_00.Size = New System.Drawing.Size(95, 33)
        Me.btnOpciones_00.TabIndex = 20
        Me.btnOpciones_00.Tag1 = Nothing
        Me.btnOpciones_00.TamCajaEnter = New System.Drawing.SizeF(67.21695!, 13.82519!)
        Me.btnOpciones_00.TamCajaEnterRc = New System.Drawing.Rectangle(69, 11, 72, 13)
        Me.btnOpciones_00.Text = "&Impresora"
        Me.btnOpciones_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_00.Texto2 = ""
        Me.btnOpciones_00.TextoArribaAbajo = False
        Me.btnOpciones_00.UseVisualStyleBackColor = False
        '
        'btnOpciones_01
        '
        Me.btnOpciones_01.Ajustar_Texto_Imagen = False
        Me.btnOpciones_01.AjustesLocalizacionTexto = New System.Drawing.Point(5, 0)
        Me.btnOpciones_01.BCargando = False
        Me.btnOpciones_01.BevelWidth = 0
        Me.btnOpciones_01.BotonEscalarPicture = False
        Me.btnOpciones_01.botonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.btnOpciones_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btnOpciones_01.CambioSentidoDegradado = 0
        Me.btnOpciones_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpciones_01.Check_Checked = False
        Me.btnOpciones_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btnOpciones_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.btnOpciones_01.Check_Usar = False
        Me.btnOpciones_01.CheckState = False
        Me.btnOpciones_01.CheckState_Color = False
        Me.btnOpciones_01.CheckState_Color_Checked = System.Drawing.Color.White
        Me.btnOpciones_01.CheckState_Usar = False
        Me.btnOpciones_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Border_Disabled = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.btnOpciones_01.Color_Disabled = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_01.Color_Focus_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btnOpciones_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnOpciones_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btnOpciones_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btnOpciones_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btnOpciones_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btnOpciones_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.btnOpciones_01.ColorFuente = System.Drawing.Color.Black
        Me.btnOpciones_01.Control_Foco = Nothing
        Me.btnOpciones_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btnOpciones_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btnOpciones_01.Dibujar_Efecto_Hover = True
        Me.btnOpciones_01.Dibujar_Efecto_Presionado = True
        Me.btnOpciones_01.DibujarBorde = False
        Me.btnOpciones_01.EfectoHoverDefecto = True
        Me.btnOpciones_01.EfectoPresionadoDefecto = True
        Me.btnOpciones_01.EspecialTecla = 0
        Me.btnOpciones_01.EspecialValor = Nothing
        Me.btnOpciones_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btnOpciones_01.Font3D_Color = System.Drawing.Color.White
        Me.btnOpciones_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpciones_01.HabilitaCursorAbajo = True
        Me.btnOpciones_01.HabilitaCursorArriba = True
        Me.btnOpciones_01.HabilitaEnter = False
        Me.btnOpciones_01.HabilitaTab = True
        Me.btnOpciones_01.Image = CType(resources.GetObject("btnOpciones_01.Image"), System.Drawing.Image)
        Me.btnOpciones_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpciones_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.btnOpciones_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btnOpciones_01.Location = New System.Drawing.Point(101, 0)
        Me.btnOpciones_01.MuestraFoco = True
        Me.btnOpciones_01.Multilinea = False
        Me.btnOpciones_01.Name = "btnOpciones_01"
        Me.btnOpciones_01.Orden = Nothing
        Me.btnOpciones_01.OutlookBar_AlineacionDerecha = False
        Me.btnOpciones_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_01.Size = New System.Drawing.Size(90, 33)
        Me.btnOpciones_01.TabIndex = 21
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.btnOpciones_01.Text = "&Pantalla"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'LP
        '
        Me.LP.AccionLog = ""
        Me.LP.AjustarAnchoAltoPantalla = False
        Me.LP.AlineaMuestraFecha = SicoLstNet2013.Listador.AlineaTextoLibre.Txt_Derecho
        Me.LP.AlineaMuestraHoja = SicoLstNet2013.Listador.AlineaTextoLibre.Txt_Centro
        Me.LP.AltoTituloProgreso = 22
        Me.LP.AnularCabecera = False
        Me.LP.Apaisado = False
        Me.LP.BackColor = System.Drawing.SystemColors.Control
        Me.LP.BackColorTituloFuenteProgreso = System.Drawing.Color.DarkBlue
        Me.LP.BarraProgresoAuto = True
        Me.LP.BmpMembrete = Nothing
        Me.LP.BmpMembreteDcha = Nothing
        Me.LP.CancelaListado = False
        Me.LP.ColorCabecera = System.Drawing.Color.LightGray
        Me.LP.ColorearCabecera = False
        Me.LP.ColorFondoPantalla = System.Drawing.Color.White
        Me.LP.ColorPautado = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.LP.DockFill = False
        Me.LP.EncuadraTitulo = True
        Me.LP.FechaMembrete = ""
        Me.LP.ForeColorBotonCancelarImpresion = System.Drawing.Color.Empty
        Me.LP.ForeColorBotonCancelarProgreso = System.Drawing.Color.Empty
        Me.LP.ForeColorFuenteProgreso = System.Drawing.Color.Black
        Me.LP.ForeColorTituloFuenteProgreso = System.Drawing.Color.White
        Me.LP.FormatoFecha = "dd/MM/yyyy"
        Me.LP.FuenteBotonCancelarImpresion = Nothing
        Me.LP.FuenteBotonCancelarProgreso = Nothing
        Me.LP.FuenteImpresora = New System.Drawing.Font("Arial", 10.0!)
        Me.LP.FuentePantalla = New System.Drawing.Font("Times New Roman", 10.0!)
        Me.LP.FuenteProgreso = New System.Drawing.Font("Arial", 18.0!)
        Me.LP.FuentesMembretes = CType(resources.GetObject("LP.FuentesMembretes"), System.Collections.Generic.List(Of System.Drawing.Font))
        Me.LP.FuenteTituloProgreso = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LP.GrabarLog = False
        Me.LP.HojaMembrete = 0
        Me.LP.Impresora = ""
        Me.LP.InicioTemporal = "~GES"
        Me.LP.LineasPie = 5
        Me.LP.ListadoEnCurso = SicoLstNet2013.Listador.EstadoListado.St_LisInactivo
        Me.LP.Location = New System.Drawing.Point(-10, 28)
        Me.LP.MargenIzdo = 0!
        Me.LP.MaximizeParentForm = True
        Me.LP.MembreteIzda = True
        Me.LP.ModuloLog = ""
        Me.LP.MostrarPantallaEspera_SeleccionImpresora = False
        Me.LP.MovimientoScrollRueda = 20
        Me.LP.MuestraCero = True
        Me.LP.MuestraFecha = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraHoja = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraPaginaDe = False
        Me.LP.Name = "LP"
        Me.LP.NumeroCabeceras = 0
        Me.LP.Pantalla = True
        Me.LP.PathLog = ""
        Me.LP.PermitirExportar = True
        Me.LP.PermitirImprimir = True
        Me.LP.ProcedimientoLog = ""
        Me.LP.ResalteLinea = SicoLstNet2013.Listador.TipoResalte.Res_Ninguno
        Me.LP.SegundaCabeceraRecta = False
        Me.LP.Size = New System.Drawing.Size(48, 48)
        Me.LP.TabIndex = 15045
        Me.LP.TerceraCabeceraRecta = False
        Me.LP.TipoCabecera = SicoLstNet2013.Listador.ResalteCabecera.Cab_Sombreado
        Me.LP.TipoDetalle = SicoLstNet2013.Listador.TipoResalte.Res_Ninguno
        Me.LP.Titulo = ""
        Me.LP.TituloPosicion0 = False
        Me.LP.ToolTipDetener = Nothing
        Me.LP.ToolTipExportarExcel = Nothing
        Me.LP.ToolTipExportarFichero = Nothing
        Me.LP.ToolTipImprimir = Nothing
        Me.LP.ToolTipPagAnterior = Nothing
        Me.LP.ToolTipPagSiguiente = Nothing
        Me.LP.ToolTipPrimeraPag = Nothing
        Me.LP.ToolTipSalir = Nothing
        Me.LP.ToolTipUltimaPag = Nothing
        Me.LP.ToolTipZoom = Nothing
        ClsTotalesListado1.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
        ClsTotalesListado1.Color = CType(12632256, Long)
        ClsTotalesListado1.Colorear = False
        ClsTotalesListado1.ColorearLineaCompleta = False
        ClsTotalesListado1.ColumnasTotal = ""
        ClsTotalesListado1.ColumnaTexto = -1
        ClsTotalesListado1.Cuadro = False
        ClsTotalesListado1.Detalle = ""
        ClsTotalesListado1.ForeColor = CType(-16777216, Long)
        ClsTotalesListado1.Fuente = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        ClsTotalesListado1.Linea = True
        ClsTotalesListado1.MargenCuadroTotal = 0
        ClsTotalesListado1.SaltoTotales = False
        ClsTotalesListado1.SepararTotales = False
        ClsTotalesListado1.TotTexto = ""
        Me.LP.Totales = ClsTotalesListado1
        Me.LP.TxtBotonImpresora = Nothing
        Me.LP.TxtCaptionEjecutando = Nothing
        Me.LP.TxtCaptionImpresora = "Control Impresion"
        Me.LP.TxtCaptionTemporal = Nothing
        Me.LP.TxtFechaMembrete = Nothing
        Me.LP.TxtFrameImpresora = "Impresora Activa"
        Me.LP.TxtHojaMembrete = Nothing
        Me.LP.TxtLabelDe = "de"
        Me.LP.TxtLabelDesdeHoja = "Desde Hoja"
        Me.LP.TxtLabelHastaHoja = "HastaHoja"
        Me.LP.TxtLabelPagina = "Página"
        Me.LP.TxtLabelProgreso = "Progreso"
        Me.LP.TxtLinea1Ejecutando = Nothing
        Me.LP.TxtLinea1Temporal = Nothing
        Me.LP.TxtLinea2Ejecutando = Nothing
        Me.LP.TxtLinea2Temporal = Nothing
        Me.LP.UsuarioLog = ""
        Me.LP.ValoresLog = ""
        '
        'lstAlmacenes
        '
        Me.lstAlmacenes.BackColor = System.Drawing.SystemColors.Control
        Me.lstAlmacenes.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstAlmacenes.CheckOnClick = True
        Me.lstAlmacenes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstAlmacenes.FormattingEnabled = True
        Me.lstAlmacenes.Location = New System.Drawing.Point(13, 21)
        Me.lstAlmacenes.Name = "lstAlmacenes"
        Me.lstAlmacenes.Size = New System.Drawing.Size(243, 128)
        Me.lstAlmacenes.TabIndex = 1000
        Me.lstAlmacenes.TabStop = False
        '
        'SicoGroupBox5
        '
        Me.SicoGroupBox5.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox5.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox5.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox5.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox5.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox5.Controls.Add(Me.Opt_01)
        Me.SicoGroupBox5.Controls.Add(Me.Opt_00)
        Me.SicoGroupBox5.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox5.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox5.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox5.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox5.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox5.Location = New System.Drawing.Point(495, 188)
        Me.SicoGroupBox5.Name = "SicoGroupBox5"
        Me.SicoGroupBox5.Orden = Nothing
        Me.SicoGroupBox5.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox5.Size = New System.Drawing.Size(172, 159)
        Me.SicoGroupBox5.TabIndex = 15053
        Me.SicoGroupBox5.Tag1 = Nothing
        Me.SicoGroupBox5.Texto = "Orden"
        '
        'Opt_01
        '
        Me.Opt_01.Activo = True
        Me.Opt_01.Ajustar_Option_Texto = False
        Me.Opt_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_01.Aplicar_Borde3D = False
        Me.Opt_01.AplicarBackColorDisable = False
        Me.Opt_01.AplicarDegradado = False
        Me.Opt_01.AplicarDegradadoFondo = False
        Me.Opt_01.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_01.CambioSentidoDegradado = 0
        Me.Opt_01.Checked = False
        Me.Opt_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_01.Control_Foco = Nothing
        Me.Opt_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_01.DownPicture = Nothing
        Me.Opt_01.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_01.EspecialTecla = 0
        Me.Opt_01.EspecialValor = Nothing
        Me.Opt_01.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_01.EtiquetaEscalarPicture = False
        Me.Opt_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_01.Font3D_Color = System.Drawing.Color.White
        Me.Opt_01.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_01.HabilitaCursorAbajo = True
        Me.Opt_01.HabilitaCursorArriba = True
        Me.Opt_01.HabilitaEnter = True
        Me.Opt_01.HabilitaTab = False
        Me.Opt_01.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_01.Location = New System.Drawing.Point(15, 52)
        Me.Opt_01.MostrarHoverColor = True
        Me.Opt_01.Multilinea = False
        Me.Opt_01.Name = "Opt_01"
        Me.Opt_01.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_01.OptionAnchoCircle = 6
        Me.Opt_01.OptionAplicarBackColorDisable = False
        Me.Opt_01.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_01.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_01.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_01.OptionColor = System.Drawing.Color.White
        Me.Opt_01.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_01.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_01.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_01.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_01.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_01.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_01.Orden = Nothing
        Me.Opt_01.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_01.Size = New System.Drawing.Size(98, 25)
        Me.Opt_01.TabIndex = 7
        Me.Opt_01.Tag1 = Nothing
        Me.Opt_01.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_01.Texto = "Descripción"
        Me.Opt_01.UpPicture = Nothing
        '
        'Opt_00
        '
        Me.Opt_00.Activo = True
        Me.Opt_00.Ajustar_Option_Texto = False
        Me.Opt_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_00.Aplicar_Borde3D = False
        Me.Opt_00.AplicarBackColorDisable = False
        Me.Opt_00.AplicarDegradado = False
        Me.Opt_00.AplicarDegradadoFondo = False
        Me.Opt_00.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_00.CambioSentidoDegradado = 0
        Me.Opt_00.Checked = True
        Me.Opt_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_00.Control_Foco = Nothing
        Me.Opt_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_00.DownPicture = Nothing
        Me.Opt_00.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_00.EspecialTecla = 0
        Me.Opt_00.EspecialValor = Nothing
        Me.Opt_00.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_00.EtiquetaEscalarPicture = False
        Me.Opt_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_00.Font3D_Color = System.Drawing.Color.White
        Me.Opt_00.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_00.HabilitaCursorAbajo = True
        Me.Opt_00.HabilitaCursorArriba = True
        Me.Opt_00.HabilitaEnter = True
        Me.Opt_00.HabilitaTab = False
        Me.Opt_00.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_00.Location = New System.Drawing.Point(15, 28)
        Me.Opt_00.MostrarHoverColor = True
        Me.Opt_00.Multilinea = False
        Me.Opt_00.Name = "Opt_00"
        Me.Opt_00.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_00.OptionAnchoCircle = 6
        Me.Opt_00.OptionAplicarBackColorDisable = False
        Me.Opt_00.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_00.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_00.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_00.OptionColor = System.Drawing.Color.White
        Me.Opt_00.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_00.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_00.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_00.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_00.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_00.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_00.Orden = Nothing
        Me.Opt_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_00.Size = New System.Drawing.Size(98, 24)
        Me.Opt_00.TabIndex = 6
        Me.Opt_00.Tag1 = Nothing
        Me.Opt_00.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_00.Texto = "Referencia"
        Me.Opt_00.UpPicture = Nothing
        '
        'SicoGroupBox1
        '
        Me.SicoGroupBox1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox1.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox1.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox1.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox1.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox1.Controls.Add(Me.Opt_09)
        Me.SicoGroupBox1.Controls.Add(Me.Chk_01)
        Me.SicoGroupBox1.Controls.Add(Me.Opt_08)
        Me.SicoGroupBox1.Controls.Add(Me.Opt_07)
        Me.SicoGroupBox1.Controls.Add(Me.Chk_00)
        Me.SicoGroupBox1.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox1.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox1.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox1.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox1.Location = New System.Drawing.Point(12, 352)
        Me.SicoGroupBox1.Name = "SicoGroupBox1"
        Me.SicoGroupBox1.Orden = Nothing
        Me.SicoGroupBox1.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox1.Size = New System.Drawing.Size(469, 111)
        Me.SicoGroupBox1.TabIndex = 15055
        Me.SicoGroupBox1.Tag1 = Nothing
        Me.SicoGroupBox1.Texto = "Datos a Mostrar"
        '
        'Opt_09
        '
        Me.Opt_09.Activo = True
        Me.Opt_09.Ajustar_Option_Texto = False
        Me.Opt_09.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_09.Aplicar_Borde3D = False
        Me.Opt_09.AplicarBackColorDisable = False
        Me.Opt_09.AplicarDegradado = False
        Me.Opt_09.AplicarDegradadoFondo = False
        Me.Opt_09.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_09.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_09.CambioSentidoDegradado = 0
        Me.Opt_09.Checked = True
        Me.Opt_09.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_09.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_09.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_09.Control_Foco = Nothing
        Me.Opt_09.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_09.DownPicture = Nothing
        Me.Opt_09.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_09.EspecialTecla = 0
        Me.Opt_09.EspecialValor = Nothing
        Me.Opt_09.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_09.EtiquetaEscalarPicture = False
        Me.Opt_09.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_09.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_09.Font3D_Color = System.Drawing.Color.White
        Me.Opt_09.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_09.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_09.HabilitaCursorAbajo = True
        Me.Opt_09.HabilitaCursorArriba = True
        Me.Opt_09.HabilitaEnter = True
        Me.Opt_09.HabilitaTab = False
        Me.Opt_09.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_09.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_09.Location = New System.Drawing.Point(15, 76)
        Me.Opt_09.MostrarHoverColor = True
        Me.Opt_09.Multilinea = False
        Me.Opt_09.Name = "Opt_09"
        Me.Opt_09.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_09.OptionAnchoCircle = 6
        Me.Opt_09.OptionAplicarBackColorDisable = False
        Me.Opt_09.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_09.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_09.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_09.OptionColor = System.Drawing.Color.White
        Me.Opt_09.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_09.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_09.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_09.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_09.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_09.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_09.Orden = Nothing
        Me.Opt_09.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_09.Size = New System.Drawing.Size(161, 24)
        Me.Opt_09.TabIndex = 10
        Me.Opt_09.Tag1 = Nothing
        Me.Opt_09.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_09.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_09.Texto = "Todos"
        Me.Opt_09.UpPicture = Nothing
        '
        'Chk_01
        '
        Me.Chk_01.Activo = True
        Me.Chk_01.Ajustar_Check_Texto = False
        Me.Chk_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_01.Aplicar_Borde3D = False
        Me.Chk_01.AplicarBackColorDisble = False
        Me.Chk_01.AplicarDegradado = False
        Me.Chk_01.AplicarDegradadoFondo = False
        Me.Chk_01.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_01.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_01.CambioSentidoDegradado = 0
        Me.Chk_01.CentrarCheckConTexto = False
        Me.Chk_01.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_01.CheckAnchoCircle = 1
        Me.Chk_01.CheckAplicarBackColorDisable = False
        Me.Chk_01.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_01.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_01.CheckColor = System.Drawing.Color.White
        Me.Chk_01.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_01.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_01.Checked = False
        Me.Chk_01.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_01.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_01.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_01.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_01.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_01.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_01.Control_Foco = Nothing
        Me.Chk_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_01.DownPicture = Nothing
        Me.Chk_01.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_01.EspecialTecla = 27
        Me.Chk_01.EspecialValor = "F"
        Me.Chk_01.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_01.EtiquetaEscalarPicture = False
        Me.Chk_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_01.Font3D_Color = System.Drawing.Color.White
        Me.Chk_01.ForeColor = System.Drawing.Color.Black
        Me.Chk_01.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_01.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_01.HabilitaCursorAbajo = True
        Me.Chk_01.HabilitaCursorArriba = True
        Me.Chk_01.HabilitaEnter = True
        Me.Chk_01.HabilitaTab = True
        Me.Chk_01.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_01.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_01.Location = New System.Drawing.Point(300, 48)
        Me.Chk_01.MostrarHoverColor = True
        Me.Chk_01.Multilinea = False
        Me.Chk_01.Name = "Chk_01"
        Me.Chk_01.Orden = Nothing
        Me.Chk_01.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_01.Size = New System.Drawing.Size(127, 21)
        Me.Chk_01.TabIndex = 12
        Me.Chk_01.Tag1 = Nothing
        Me.Chk_01.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_01.Texto = "Ref. Proveedor"
        Me.Chk_01.UpPicture = Nothing
        '
        'Opt_08
        '
        Me.Opt_08.Activo = True
        Me.Opt_08.Ajustar_Option_Texto = False
        Me.Opt_08.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_08.Aplicar_Borde3D = False
        Me.Opt_08.AplicarBackColorDisable = False
        Me.Opt_08.AplicarDegradado = False
        Me.Opt_08.AplicarDegradadoFondo = False
        Me.Opt_08.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_08.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_08.CambioSentidoDegradado = 0
        Me.Opt_08.Checked = False
        Me.Opt_08.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_08.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_08.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_08.Control_Foco = Nothing
        Me.Opt_08.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_08.DownPicture = Nothing
        Me.Opt_08.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_08.EspecialTecla = 0
        Me.Opt_08.EspecialValor = Nothing
        Me.Opt_08.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_08.EtiquetaEscalarPicture = False
        Me.Opt_08.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_08.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_08.Font3D_Color = System.Drawing.Color.White
        Me.Opt_08.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_08.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_08.HabilitaCursorAbajo = True
        Me.Opt_08.HabilitaCursorArriba = True
        Me.Opt_08.HabilitaEnter = True
        Me.Opt_08.HabilitaTab = False
        Me.Opt_08.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_08.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_08.Location = New System.Drawing.Point(15, 51)
        Me.Opt_08.MostrarHoverColor = True
        Me.Opt_08.Multilinea = False
        Me.Opt_08.Name = "Opt_08"
        Me.Opt_08.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_08.OptionAnchoCircle = 6
        Me.Opt_08.OptionAplicarBackColorDisable = False
        Me.Opt_08.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_08.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_08.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_08.OptionColor = System.Drawing.Color.White
        Me.Opt_08.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_08.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_08.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_08.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_08.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_08.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_08.Orden = Nothing
        Me.Opt_08.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_08.Size = New System.Drawing.Size(204, 24)
        Me.Opt_08.TabIndex = 9
        Me.Opt_08.Tag1 = Nothing
        Me.Opt_08.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_08.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_08.Texto = "Solo artículos sin existencias"
        Me.Opt_08.UpPicture = Nothing
        '
        'Opt_07
        '
        Me.Opt_07.Activo = True
        Me.Opt_07.Ajustar_Option_Texto = False
        Me.Opt_07.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_07.Aplicar_Borde3D = False
        Me.Opt_07.AplicarBackColorDisable = False
        Me.Opt_07.AplicarDegradado = False
        Me.Opt_07.AplicarDegradadoFondo = False
        Me.Opt_07.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_07.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_07.CambioSentidoDegradado = 0
        Me.Opt_07.Checked = False
        Me.Opt_07.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_07.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_07.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_07.Control_Foco = Nothing
        Me.Opt_07.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_07.DownPicture = Nothing
        Me.Opt_07.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_07.EspecialTecla = 0
        Me.Opt_07.EspecialValor = Nothing
        Me.Opt_07.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_07.EtiquetaEscalarPicture = False
        Me.Opt_07.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_07.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_07.Font3D_Color = System.Drawing.Color.White
        Me.Opt_07.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_07.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_07.HabilitaCursorAbajo = True
        Me.Opt_07.HabilitaCursorArriba = True
        Me.Opt_07.HabilitaEnter = True
        Me.Opt_07.HabilitaTab = False
        Me.Opt_07.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_07.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_07.Location = New System.Drawing.Point(15, 26)
        Me.Opt_07.MostrarHoverColor = True
        Me.Opt_07.Multilinea = False
        Me.Opt_07.Name = "Opt_07"
        Me.Opt_07.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_07.OptionAnchoCircle = 6
        Me.Opt_07.OptionAplicarBackColorDisable = False
        Me.Opt_07.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_07.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_07.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_07.OptionColor = System.Drawing.Color.White
        Me.Opt_07.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_07.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_07.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_07.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_07.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_07.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_07.Orden = Nothing
        Me.Opt_07.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_07.Size = New System.Drawing.Size(204, 24)
        Me.Opt_07.TabIndex = 8
        Me.Opt_07.Tag1 = Nothing
        Me.Opt_07.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_07.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_07.Texto = "Solo artículos con existencias"
        Me.Opt_07.UpPicture = Nothing
        '
        'Chk_00
        '
        Me.Chk_00.Activo = True
        Me.Chk_00.Ajustar_Check_Texto = False
        Me.Chk_00.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_00.Aplicar_Borde3D = False
        Me.Chk_00.AplicarBackColorDisble = False
        Me.Chk_00.AplicarDegradado = False
        Me.Chk_00.AplicarDegradadoFondo = False
        Me.Chk_00.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_00.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_00.CambioSentidoDegradado = 0
        Me.Chk_00.CentrarCheckConTexto = False
        Me.Chk_00.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_00.CheckAnchoCircle = 1
        Me.Chk_00.CheckAplicarBackColorDisable = False
        Me.Chk_00.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_00.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_00.CheckColor = System.Drawing.Color.White
        Me.Chk_00.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_00.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_00.Checked = False
        Me.Chk_00.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_00.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_00.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_00.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_00.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_00.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_00.Control_Foco = Nothing
        Me.Chk_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_00.DownPicture = Nothing
        Me.Chk_00.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_00.EspecialTecla = 27
        Me.Chk_00.EspecialValor = "F"
        Me.Chk_00.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_00.EtiquetaEscalarPicture = False
        Me.Chk_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_00.Font3D_Color = System.Drawing.Color.White
        Me.Chk_00.ForeColor = System.Drawing.Color.Black
        Me.Chk_00.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_00.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_00.HabilitaCursorAbajo = True
        Me.Chk_00.HabilitaCursorArriba = True
        Me.Chk_00.HabilitaEnter = True
        Me.Chk_00.HabilitaTab = True
        Me.Chk_00.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_00.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_00.Location = New System.Drawing.Point(300, 26)
        Me.Chk_00.MostrarHoverColor = True
        Me.Chk_00.Multilinea = False
        Me.Chk_00.Name = "Chk_00"
        Me.Chk_00.Orden = Nothing
        Me.Chk_00.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_00.Size = New System.Drawing.Size(127, 21)
        Me.Chk_00.TabIndex = 11
        Me.Chk_00.Tag1 = Nothing
        Me.Chk_00.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_00.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_00.Texto = "Stock Inicial"
        Me.Chk_00.UpPicture = Nothing
        '
        'SicoGroupBox2
        '
        Me.SicoGroupBox2.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox2.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox2.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox2.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox2.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox2.Controls.Add(Me.Opt_14)
        Me.SicoGroupBox2.Controls.Add(Me.Opt_13)
        Me.SicoGroupBox2.Controls.Add(Me.Opt_12)
        Me.SicoGroupBox2.Controls.Add(Me.Opt_11)
        Me.SicoGroupBox2.Controls.Add(Me.Opt_10)
        Me.SicoGroupBox2.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox2.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox2.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox2.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox2.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox2.Location = New System.Drawing.Point(289, 188)
        Me.SicoGroupBox2.Name = "SicoGroupBox2"
        Me.SicoGroupBox2.Orden = Nothing
        Me.SicoGroupBox2.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox2.Size = New System.Drawing.Size(192, 159)
        Me.SicoGroupBox2.TabIndex = 15056
        Me.SicoGroupBox2.Tag1 = Nothing
        Me.SicoGroupBox2.Texto = "Situación Articulo"
        '
        'Opt_14
        '
        Me.Opt_14.Activo = True
        Me.Opt_14.Ajustar_Option_Texto = False
        Me.Opt_14.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_14.Aplicar_Borde3D = False
        Me.Opt_14.AplicarBackColorDisable = False
        Me.Opt_14.AplicarDegradado = False
        Me.Opt_14.AplicarDegradadoFondo = False
        Me.Opt_14.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_14.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_14.CambioSentidoDegradado = 0
        Me.Opt_14.Checked = False
        Me.Opt_14.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_14.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_14.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_14.Control_Foco = Nothing
        Me.Opt_14.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_14.DownPicture = Nothing
        Me.Opt_14.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_14.EspecialTecla = 0
        Me.Opt_14.EspecialValor = Nothing
        Me.Opt_14.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_14.EtiquetaEscalarPicture = False
        Me.Opt_14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_14.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_14.Font3D_Color = System.Drawing.Color.White
        Me.Opt_14.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_14.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_14.HabilitaCursorAbajo = True
        Me.Opt_14.HabilitaCursorArriba = True
        Me.Opt_14.HabilitaEnter = True
        Me.Opt_14.HabilitaTab = False
        Me.Opt_14.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_14.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_14.Location = New System.Drawing.Point(8, 125)
        Me.Opt_14.MostrarHoverColor = True
        Me.Opt_14.Multilinea = False
        Me.Opt_14.Name = "Opt_14"
        Me.Opt_14.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_14.OptionAnchoCircle = 6
        Me.Opt_14.OptionAplicarBackColorDisable = False
        Me.Opt_14.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_14.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_14.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_14.OptionColor = System.Drawing.Color.White
        Me.Opt_14.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_14.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_14.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_14.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_14.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_14.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_14.Orden = Nothing
        Me.Opt_14.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_14.Size = New System.Drawing.Size(170, 24)
        Me.Opt_14.TabIndex = 5
        Me.Opt_14.Tag1 = Nothing
        Me.Opt_14.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_14.Texto = "Obsoleto (+365 días)"
        Me.Opt_14.UpPicture = Nothing
        '
        'Opt_13
        '
        Me.Opt_13.Activo = True
        Me.Opt_13.Ajustar_Option_Texto = False
        Me.Opt_13.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_13.Aplicar_Borde3D = False
        Me.Opt_13.AplicarBackColorDisable = False
        Me.Opt_13.AplicarDegradado = False
        Me.Opt_13.AplicarDegradadoFondo = False
        Me.Opt_13.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_13.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_13.CambioSentidoDegradado = 0
        Me.Opt_13.Checked = False
        Me.Opt_13.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_13.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_13.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_13.Control_Foco = Nothing
        Me.Opt_13.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_13.DownPicture = Nothing
        Me.Opt_13.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_13.EspecialTecla = 0
        Me.Opt_13.EspecialValor = Nothing
        Me.Opt_13.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_13.EtiquetaEscalarPicture = False
        Me.Opt_13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_13.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_13.Font3D_Color = System.Drawing.Color.White
        Me.Opt_13.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_13.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_13.HabilitaCursorAbajo = True
        Me.Opt_13.HabilitaCursorArriba = True
        Me.Opt_13.HabilitaEnter = True
        Me.Opt_13.HabilitaTab = False
        Me.Opt_13.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_13.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_13.Location = New System.Drawing.Point(8, 99)
        Me.Opt_13.MostrarHoverColor = True
        Me.Opt_13.Multilinea = False
        Me.Opt_13.Name = "Opt_13"
        Me.Opt_13.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_13.OptionAnchoCircle = 6
        Me.Opt_13.OptionAplicarBackColorDisable = False
        Me.Opt_13.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_13.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_13.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_13.OptionColor = System.Drawing.Color.White
        Me.Opt_13.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_13.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_13.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_13.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_13.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_13.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_13.Orden = Nothing
        Me.Opt_13.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_13.Size = New System.Drawing.Size(170, 24)
        Me.Opt_13.TabIndex = 4
        Me.Opt_13.Tag1 = Nothing
        Me.Opt_13.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_13.Texto = "Muerto (60 - 365 días)"
        Me.Opt_13.UpPicture = Nothing
        '
        'Opt_12
        '
        Me.Opt_12.Activo = True
        Me.Opt_12.Ajustar_Option_Texto = False
        Me.Opt_12.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_12.Aplicar_Borde3D = False
        Me.Opt_12.AplicarBackColorDisable = False
        Me.Opt_12.AplicarDegradado = False
        Me.Opt_12.AplicarDegradadoFondo = False
        Me.Opt_12.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_12.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_12.CambioSentidoDegradado = 0
        Me.Opt_12.Checked = False
        Me.Opt_12.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_12.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_12.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_12.Control_Foco = Nothing
        Me.Opt_12.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_12.DownPicture = Nothing
        Me.Opt_12.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_12.EspecialTecla = 0
        Me.Opt_12.EspecialValor = Nothing
        Me.Opt_12.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_12.EtiquetaEscalarPicture = False
        Me.Opt_12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_12.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_12.Font3D_Color = System.Drawing.Color.White
        Me.Opt_12.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_12.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_12.HabilitaCursorAbajo = True
        Me.Opt_12.HabilitaCursorArriba = True
        Me.Opt_12.HabilitaEnter = True
        Me.Opt_12.HabilitaTab = False
        Me.Opt_12.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_12.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_12.Location = New System.Drawing.Point(8, 73)
        Me.Opt_12.MostrarHoverColor = True
        Me.Opt_12.Multilinea = False
        Me.Opt_12.Name = "Opt_12"
        Me.Opt_12.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_12.OptionAnchoCircle = 6
        Me.Opt_12.OptionAplicarBackColorDisable = False
        Me.Opt_12.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_12.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_12.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_12.OptionColor = System.Drawing.Color.White
        Me.Opt_12.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_12.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_12.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_12.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_12.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_12.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_12.Orden = Nothing
        Me.Opt_12.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_12.Size = New System.Drawing.Size(170, 24)
        Me.Opt_12.TabIndex = 3
        Me.Opt_12.Tag1 = Nothing
        Me.Opt_12.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_12.Texto = "Durmiente (30 - 60 días)"
        Me.Opt_12.UpPicture = Nothing
        '
        'Opt_11
        '
        Me.Opt_11.Activo = True
        Me.Opt_11.Ajustar_Option_Texto = False
        Me.Opt_11.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_11.Aplicar_Borde3D = False
        Me.Opt_11.AplicarBackColorDisable = False
        Me.Opt_11.AplicarDegradado = False
        Me.Opt_11.AplicarDegradadoFondo = False
        Me.Opt_11.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_11.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_11.CambioSentidoDegradado = 0
        Me.Opt_11.Checked = False
        Me.Opt_11.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_11.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_11.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_11.Control_Foco = Nothing
        Me.Opt_11.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_11.DownPicture = Nothing
        Me.Opt_11.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_11.EspecialTecla = 0
        Me.Opt_11.EspecialValor = Nothing
        Me.Opt_11.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_11.EtiquetaEscalarPicture = False
        Me.Opt_11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_11.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_11.Font3D_Color = System.Drawing.Color.White
        Me.Opt_11.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_11.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_11.HabilitaCursorAbajo = True
        Me.Opt_11.HabilitaCursorArriba = True
        Me.Opt_11.HabilitaEnter = True
        Me.Opt_11.HabilitaTab = False
        Me.Opt_11.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_11.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_11.Location = New System.Drawing.Point(8, 47)
        Me.Opt_11.MostrarHoverColor = True
        Me.Opt_11.Multilinea = False
        Me.Opt_11.Name = "Opt_11"
        Me.Opt_11.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_11.OptionAnchoCircle = 6
        Me.Opt_11.OptionAplicarBackColorDisable = False
        Me.Opt_11.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_11.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_11.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_11.OptionColor = System.Drawing.Color.White
        Me.Opt_11.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_11.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_11.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_11.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_11.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_11.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_11.Orden = Nothing
        Me.Opt_11.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_11.Size = New System.Drawing.Size(170, 24)
        Me.Opt_11.TabIndex = 2
        Me.Opt_11.Tag1 = Nothing
        Me.Opt_11.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_11.Texto = "Vivo (<30 días)"
        Me.Opt_11.UpPicture = Nothing
        '
        'Opt_10
        '
        Me.Opt_10.Activo = True
        Me.Opt_10.Ajustar_Option_Texto = False
        Me.Opt_10.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_10.Aplicar_Borde3D = False
        Me.Opt_10.AplicarBackColorDisable = False
        Me.Opt_10.AplicarDegradado = False
        Me.Opt_10.AplicarDegradadoFondo = False
        Me.Opt_10.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_10.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_10.CambioSentidoDegradado = 0
        Me.Opt_10.Checked = True
        Me.Opt_10.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_10.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_10.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_10.Control_Foco = Nothing
        Me.Opt_10.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_10.DownPicture = Nothing
        Me.Opt_10.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_10.EspecialTecla = 0
        Me.Opt_10.EspecialValor = Nothing
        Me.Opt_10.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_10.EtiquetaEscalarPicture = False
        Me.Opt_10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_10.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_10.Font3D_Color = System.Drawing.Color.White
        Me.Opt_10.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_10.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_10.HabilitaCursorAbajo = True
        Me.Opt_10.HabilitaCursorArriba = True
        Me.Opt_10.HabilitaEnter = True
        Me.Opt_10.HabilitaTab = False
        Me.Opt_10.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_10.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_10.Location = New System.Drawing.Point(8, 21)
        Me.Opt_10.MostrarHoverColor = True
        Me.Opt_10.Multilinea = False
        Me.Opt_10.Name = "Opt_10"
        Me.Opt_10.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_10.OptionAnchoCircle = 6
        Me.Opt_10.OptionAplicarBackColorDisable = False
        Me.Opt_10.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_10.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_10.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_10.OptionColor = System.Drawing.Color.White
        Me.Opt_10.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_10.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_10.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_10.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_10.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_10.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_10.Orden = Nothing
        Me.Opt_10.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_10.Size = New System.Drawing.Size(170, 24)
        Me.Opt_10.TabIndex = 1
        Me.Opt_10.Tag1 = Nothing
        Me.Opt_10.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_10.Texto = "Todos"
        Me.Opt_10.UpPicture = Nothing
        '
        'SicoGroupBox3
        '
        Me.SicoGroupBox3.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox3.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox3.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox3.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox3.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox3.Controls.Add(Me.Chk_04)
        Me.SicoGroupBox3.Controls.Add(Me.Chk_03)
        Me.SicoGroupBox3.Controls.Add(Me.Opt_03)
        Me.SicoGroupBox3.Controls.Add(Me.Opt_02)
        Me.SicoGroupBox3.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox3.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox3.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox3.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox3.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox3.Location = New System.Drawing.Point(495, 352)
        Me.SicoGroupBox3.Name = "SicoGroupBox3"
        Me.SicoGroupBox3.Orden = Nothing
        Me.SicoGroupBox3.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox3.Size = New System.Drawing.Size(172, 111)
        Me.SicoGroupBox3.TabIndex = 15057
        Me.SicoGroupBox3.Tag1 = Nothing
        Me.SicoGroupBox3.Texto = "Tipo Informe"
        '
        'Chk_04
        '
        Me.Chk_04.Activo = True
        Me.Chk_04.Ajustar_Check_Texto = False
        Me.Chk_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_04.Aplicar_Borde3D = False
        Me.Chk_04.AplicarBackColorDisble = False
        Me.Chk_04.AplicarDegradado = False
        Me.Chk_04.AplicarDegradadoFondo = False
        Me.Chk_04.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_04.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_04.CambioSentidoDegradado = 0
        Me.Chk_04.CentrarCheckConTexto = False
        Me.Chk_04.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_04.CheckAnchoCircle = 1
        Me.Chk_04.CheckAplicarBackColorDisable = False
        Me.Chk_04.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_04.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_04.CheckColor = System.Drawing.Color.White
        Me.Chk_04.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_04.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_04.Checked = False
        Me.Chk_04.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_04.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_04.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_04.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_04.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_04.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_04.Control_Foco = Nothing
        Me.Chk_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_04.DownPicture = Nothing
        Me.Chk_04.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_04.EspecialTecla = 27
        Me.Chk_04.EspecialValor = "F"
        Me.Chk_04.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_04.EtiquetaEscalarPicture = False
        Me.Chk_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_04.Font3D_Color = System.Drawing.Color.White
        Me.Chk_04.ForeColor = System.Drawing.Color.Black
        Me.Chk_04.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_04.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_04.HabilitaCursorAbajo = True
        Me.Chk_04.HabilitaCursorArriba = True
        Me.Chk_04.HabilitaEnter = True
        Me.Chk_04.HabilitaTab = True
        Me.Chk_04.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_04.Location = New System.Drawing.Point(29, 62)
        Me.Chk_04.MostrarHoverColor = True
        Me.Chk_04.Multilinea = False
        Me.Chk_04.Name = "Chk_04"
        Me.Chk_04.Orden = Nothing
        Me.Chk_04.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_04.Size = New System.Drawing.Size(137, 19)
        Me.Chk_04.TabIndex = 16
        Me.Chk_04.Tag1 = Nothing
        Me.Chk_04.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_04.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_04.Texto = "Ver stock fabricado"
        Me.Chk_04.UpPicture = Nothing
        '
        'Chk_03
        '
        Me.Chk_03.Activo = True
        Me.Chk_03.Ajustar_Check_Texto = False
        Me.Chk_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_03.Aplicar_Borde3D = False
        Me.Chk_03.AplicarBackColorDisble = False
        Me.Chk_03.AplicarDegradado = False
        Me.Chk_03.AplicarDegradadoFondo = False
        Me.Chk_03.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_03.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_03.CambioSentidoDegradado = 0
        Me.Chk_03.CentrarCheckConTexto = False
        Me.Chk_03.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_03.CheckAnchoCircle = 1
        Me.Chk_03.CheckAplicarBackColorDisable = False
        Me.Chk_03.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_03.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_03.CheckColor = System.Drawing.Color.White
        Me.Chk_03.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_03.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_03.Checked = False
        Me.Chk_03.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_03.CheckFocusColor = System.Drawing.Color.Red
        Me.Chk_03.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_03.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_03.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_03.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_03.Control_Foco = Nothing
        Me.Chk_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_03.DownPicture = Nothing
        Me.Chk_03.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_03.EspecialTecla = 27
        Me.Chk_03.EspecialValor = "F"
        Me.Chk_03.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_03.EtiquetaEscalarPicture = False
        Me.Chk_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_03.Font3D_Color = System.Drawing.Color.White
        Me.Chk_03.ForeColor = System.Drawing.Color.Black
        Me.Chk_03.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_03.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_03.HabilitaCursorAbajo = True
        Me.Chk_03.HabilitaCursorArriba = True
        Me.Chk_03.HabilitaEnter = True
        Me.Chk_03.HabilitaTab = True
        Me.Chk_03.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_03.Location = New System.Drawing.Point(29, 43)
        Me.Chk_03.MostrarHoverColor = True
        Me.Chk_03.Multilinea = False
        Me.Chk_03.Name = "Chk_03"
        Me.Chk_03.Orden = Nothing
        Me.Chk_03.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_03.Size = New System.Drawing.Size(137, 19)
        Me.Chk_03.TabIndex = 15
        Me.Chk_03.Tag1 = Nothing
        Me.Chk_03.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_03.Texto = "Ver stock virtual"
        Me.Chk_03.UpPicture = Nothing
        '
        'Opt_03
        '
        Me.Opt_03.Activo = True
        Me.Opt_03.Ajustar_Option_Texto = False
        Me.Opt_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_03.Aplicar_Borde3D = False
        Me.Opt_03.AplicarBackColorDisable = False
        Me.Opt_03.AplicarDegradado = False
        Me.Opt_03.AplicarDegradadoFondo = False
        Me.Opt_03.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_03.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_03.CambioSentidoDegradado = 0
        Me.Opt_03.Checked = False
        Me.Opt_03.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_03.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_03.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_03.Control_Foco = Nothing
        Me.Opt_03.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_03.DownPicture = Nothing
        Me.Opt_03.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_03.EspecialTecla = 0
        Me.Opt_03.EspecialValor = Nothing
        Me.Opt_03.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_03.EtiquetaEscalarPicture = False
        Me.Opt_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_03.Font3D_Color = System.Drawing.Color.White
        Me.Opt_03.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_03.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_03.HabilitaCursorAbajo = True
        Me.Opt_03.HabilitaCursorArriba = True
        Me.Opt_03.HabilitaEnter = True
        Me.Opt_03.HabilitaTab = False
        Me.Opt_03.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_03.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_03.Location = New System.Drawing.Point(8, 82)
        Me.Opt_03.MostrarHoverColor = True
        Me.Opt_03.Multilinea = False
        Me.Opt_03.Name = "Opt_03"
        Me.Opt_03.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_03.OptionAnchoCircle = 6
        Me.Opt_03.OptionAplicarBackColorDisable = False
        Me.Opt_03.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_03.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_03.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_03.OptionColor = System.Drawing.Color.White
        Me.Opt_03.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_03.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_03.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_03.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_03.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_03.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_03.Orden = Nothing
        Me.Opt_03.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_03.Size = New System.Drawing.Size(142, 25)
        Me.Opt_03.TabIndex = 14
        Me.Opt_03.Tag1 = Nothing
        Me.Opt_03.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_03.Texto = "Inventario Valorado"
        Me.Opt_03.UpPicture = Nothing
        '
        'Opt_02
        '
        Me.Opt_02.Activo = True
        Me.Opt_02.Ajustar_Option_Texto = False
        Me.Opt_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_02.Aplicar_Borde3D = False
        Me.Opt_02.AplicarBackColorDisable = False
        Me.Opt_02.AplicarDegradado = False
        Me.Opt_02.AplicarDegradadoFondo = False
        Me.Opt_02.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_02.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_02.CambioSentidoDegradado = 0
        Me.Opt_02.Checked = True
        Me.Opt_02.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_02.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_02.Control_Foco = Nothing
        Me.Opt_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_02.DownPicture = Nothing
        Me.Opt_02.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_02.EspecialTecla = 0
        Me.Opt_02.EspecialValor = Nothing
        Me.Opt_02.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_02.EtiquetaEscalarPicture = False
        Me.Opt_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_02.Font3D_Color = System.Drawing.Color.White
        Me.Opt_02.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_02.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_02.HabilitaCursorAbajo = True
        Me.Opt_02.HabilitaCursorArriba = True
        Me.Opt_02.HabilitaEnter = True
        Me.Opt_02.HabilitaTab = False
        Me.Opt_02.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_02.Location = New System.Drawing.Point(8, 21)
        Me.Opt_02.MostrarHoverColor = True
        Me.Opt_02.Multilinea = False
        Me.Opt_02.Name = "Opt_02"
        Me.Opt_02.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_02.OptionAnchoCircle = 6
        Me.Opt_02.OptionAplicarBackColorDisable = False
        Me.Opt_02.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_02.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_02.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_02.OptionColor = System.Drawing.Color.White
        Me.Opt_02.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_02.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_02.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_02.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_02.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_02.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_02.Orden = Nothing
        Me.Opt_02.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_02.Size = New System.Drawing.Size(144, 24)
        Me.Opt_02.TabIndex = 13
        Me.Opt_02.Tag1 = Nothing
        Me.Opt_02.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_02.Texto = "Inventario Recuento"
        Me.Opt_02.UpPicture = Nothing
        '
        'grpValoracion
        '
        Me.grpValoracion.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.grpValoracion.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.grpValoracion.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.grpValoracion.ColorBordeClaro = System.Drawing.Color.White
        Me.grpValoracion.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.grpValoracion.Controls.Add(Me.Chk_02)
        Me.grpValoracion.Controls.Add(Me.Opt_06)
        Me.grpValoracion.Controls.Add(Me.Opt_05)
        Me.grpValoracion.Controls.Add(Me.Opt_04)
        Me.grpValoracion.Font_Color = System.Drawing.Color.Blue
        Me.grpValoracion.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grpValoracion.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.grpValoracion.Font3D_Color = System.Drawing.Color.White
        Me.grpValoracion.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpValoracion.Location = New System.Drawing.Point(12, 468)
        Me.grpValoracion.Name = "grpValoracion"
        Me.grpValoracion.Orden = Nothing
        Me.grpValoracion.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.grpValoracion.Size = New System.Drawing.Size(655, 111)
        Me.grpValoracion.TabIndex = 15058
        Me.grpValoracion.Tag1 = Nothing
        Me.grpValoracion.Texto = "Valoración"
        '
        'Chk_02
        '
        Me.Chk_02.Activo = True
        Me.Chk_02.Ajustar_Check_Texto = False
        Me.Chk_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Chk_02.Aplicar_Borde3D = False
        Me.Chk_02.AplicarBackColorDisble = False
        Me.Chk_02.AplicarDegradado = False
        Me.Chk_02.AplicarDegradadoFondo = False
        Me.Chk_02.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_02.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Chk_02.CambioSentidoDegradado = 0
        Me.Chk_02.CentrarCheckConTexto = False
        Me.Chk_02.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_02.CheckAnchoCircle = 1
        Me.Chk_02.CheckAplicarBackColorDisable = False
        Me.Chk_02.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Chk_02.CheckBorderColor = System.Drawing.Color.Black
        Me.Chk_02.CheckColor = System.Drawing.Color.White
        Me.Chk_02.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.Chk_02.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.Chk_02.Checked = False
        Me.Chk_02.CheckFocusCircle = System.Drawing.Color.Black
        Me.Chk_02.CheckFocusColor = System.Drawing.Color.Yellow
        Me.Chk_02.CheckHoverColor = System.Drawing.Color.White
        Me.Chk_02.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.Chk_02.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Chk_02.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Chk_02.Color_Solido = System.Drawing.SystemColors.Control
        Me.Chk_02.Control_Foco = Nothing
        Me.Chk_02.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Chk_02.DownPicture = Nothing
        Me.Chk_02.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Chk_02.EspecialTecla = 27
        Me.Chk_02.EspecialValor = "F"
        Me.Chk_02.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.Chk_02.EtiquetaEscalarPicture = False
        Me.Chk_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Chk_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Chk_02.Font3D_Color = System.Drawing.Color.White
        Me.Chk_02.ForeColor = System.Drawing.Color.Black
        Me.Chk_02.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Chk_02.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Chk_02.HabilitaCursorAbajo = True
        Me.Chk_02.HabilitaCursorArriba = True
        Me.Chk_02.HabilitaEnter = True
        Me.Chk_02.HabilitaTab = True
        Me.Chk_02.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Chk_02.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Chk_02.Location = New System.Drawing.Point(458, 81)
        Me.Chk_02.MostrarHoverColor = True
        Me.Chk_02.Multilinea = False
        Me.Chk_02.Name = "Chk_02"
        Me.Chk_02.Orden = Nothing
        Me.Chk_02.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Chk_02.Size = New System.Drawing.Size(183, 21)
        Me.Chk_02.TabIndex = 18
        Me.Chk_02.Tag1 = Nothing
        Me.Chk_02.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.Chk_02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Chk_02.Texto = "Mostrar valoración a P.V.P."
        Me.Chk_02.UpPicture = Nothing
        '
        'Opt_06
        '
        Me.Opt_06.Activo = True
        Me.Opt_06.Ajustar_Option_Texto = False
        Me.Opt_06.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_06.Aplicar_Borde3D = False
        Me.Opt_06.AplicarBackColorDisable = False
        Me.Opt_06.AplicarDegradado = False
        Me.Opt_06.AplicarDegradadoFondo = False
        Me.Opt_06.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_06.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_06.CambioSentidoDegradado = 0
        Me.Opt_06.Checked = False
        Me.Opt_06.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_06.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_06.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_06.Control_Foco = Nothing
        Me.Opt_06.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_06.DownPicture = Nothing
        Me.Opt_06.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_06.EspecialTecla = 0
        Me.Opt_06.EspecialValor = Nothing
        Me.Opt_06.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_06.EtiquetaEscalarPicture = False
        Me.Opt_06.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_06.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_06.Font3D_Color = System.Drawing.Color.White
        Me.Opt_06.ForeColorDisable = System.Drawing.Color.Gray
        Me.Opt_06.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_06.HabilitaCursorAbajo = True
        Me.Opt_06.HabilitaCursorArriba = True
        Me.Opt_06.HabilitaEnter = True
        Me.Opt_06.HabilitaTab = False
        Me.Opt_06.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_06.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_06.Location = New System.Drawing.Point(15, 81)
        Me.Opt_06.MostrarHoverColor = True
        Me.Opt_06.Multilinea = False
        Me.Opt_06.Name = "Opt_06"
        Me.Opt_06.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_06.OptionAnchoCircle = 6
        Me.Opt_06.OptionAplicarBackColorDisable = False
        Me.Opt_06.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_06.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_06.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_06.OptionColor = System.Drawing.Color.White
        Me.Opt_06.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_06.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_06.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_06.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_06.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_06.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_06.Orden = Nothing
        Me.Opt_06.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_06.Size = New System.Drawing.Size(272, 24)
        Me.Opt_06.TabIndex = 17
        Me.Opt_06.Tag1 = Nothing
        Me.Opt_06.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_06.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_06.Texto = "Valorar a Último Precio Costo"
        Me.Opt_06.UpPicture = Nothing
        '
        'Opt_05
        '
        Me.Opt_05.Activo = True
        Me.Opt_05.Ajustar_Option_Texto = False
        Me.Opt_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_05.Aplicar_Borde3D = False
        Me.Opt_05.AplicarBackColorDisable = False
        Me.Opt_05.AplicarDegradado = False
        Me.Opt_05.AplicarDegradadoFondo = False
        Me.Opt_05.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_05.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_05.CambioSentidoDegradado = 0
        Me.Opt_05.Checked = True
        Me.Opt_05.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_05.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_05.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_05.Control_Foco = Nothing
        Me.Opt_05.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_05.DownPicture = Nothing
        Me.Opt_05.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_05.EspecialTecla = 0
        Me.Opt_05.EspecialValor = Nothing
        Me.Opt_05.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_05.EtiquetaEscalarPicture = False
        Me.Opt_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_05.Font3D_Color = System.Drawing.Color.White
        Me.Opt_05.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_05.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_05.HabilitaCursorAbajo = True
        Me.Opt_05.HabilitaCursorArriba = True
        Me.Opt_05.HabilitaEnter = True
        Me.Opt_05.HabilitaTab = False
        Me.Opt_05.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_05.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_05.Location = New System.Drawing.Point(15, 53)
        Me.Opt_05.MostrarHoverColor = True
        Me.Opt_05.Multilinea = False
        Me.Opt_05.Name = "Opt_05"
        Me.Opt_05.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_05.OptionAnchoCircle = 6
        Me.Opt_05.OptionAplicarBackColorDisable = False
        Me.Opt_05.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_05.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_05.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_05.OptionColor = System.Drawing.Color.White
        Me.Opt_05.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_05.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_05.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_05.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_05.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_05.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_05.Orden = Nothing
        Me.Opt_05.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_05.Size = New System.Drawing.Size(272, 25)
        Me.Opt_05.TabIndex = 16
        Me.Opt_05.Tag1 = Nothing
        Me.Opt_05.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_05.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_05.Texto = "Valorar a Precio Medio Costo"
        Me.Opt_05.UpPicture = Nothing
        '
        'Opt_04
        '
        Me.Opt_04.Activo = True
        Me.Opt_04.Ajustar_Option_Texto = False
        Me.Opt_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Opt_04.Aplicar_Borde3D = False
        Me.Opt_04.AplicarBackColorDisable = False
        Me.Opt_04.AplicarDegradado = False
        Me.Opt_04.AplicarDegradadoFondo = False
        Me.Opt_04.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_04.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.Opt_04.CambioSentidoDegradado = 0
        Me.Opt_04.Checked = False
        Me.Opt_04.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.Opt_04.Color_Degradado_Ini = System.Drawing.Color.White
        Me.Opt_04.Color_Solido = System.Drawing.SystemColors.Control
        Me.Opt_04.Control_Foco = Nothing
        Me.Opt_04.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Opt_04.DownPicture = Nothing
        Me.Opt_04.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.Opt_04.EspecialTecla = 0
        Me.Opt_04.EspecialValor = Nothing
        Me.Opt_04.Estilo_Option = SicontrolesWindowsNET.OptionShape.Plano
        Me.Opt_04.EtiquetaEscalarPicture = False
        Me.Opt_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Opt_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Opt_04.Font3D_Color = System.Drawing.Color.White
        Me.Opt_04.ForeColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Opt_04.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.Opt_04.HabilitaCursorAbajo = True
        Me.Opt_04.HabilitaCursorArriba = True
        Me.Opt_04.HabilitaEnter = True
        Me.Opt_04.HabilitaTab = False
        Me.Opt_04.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Opt_04.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.Opt_04.Location = New System.Drawing.Point(15, 26)
        Me.Opt_04.MostrarHoverColor = True
        Me.Opt_04.Multilinea = False
        Me.Opt_04.Name = "Opt_04"
        Me.Opt_04.OptionAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_04.OptionAnchoCircle = 6
        Me.Opt_04.OptionAplicarBackColorDisable = False
        Me.Opt_04.OptionBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.Opt_04.OptionBorderColor = System.Drawing.Color.Black
        Me.Opt_04.OptionChekedColor = System.Drawing.Color.White
        Me.Opt_04.OptionColor = System.Drawing.Color.White
        Me.Opt_04.OptionColorDegradadoFin = System.Drawing.Color.Red
        Me.Opt_04.OptionColorDegradadoIni = System.Drawing.Color.White
        Me.Opt_04.OptionFocusCircle = System.Drawing.Color.Black
        Me.Opt_04.OptionFocusColor = System.Drawing.Color.Red
        Me.Opt_04.OptionHoverColor = System.Drawing.Color.White
        Me.Opt_04.OptionStyle = SicontrolesWindowsNET.eOptionStyle.Normal
        Me.Opt_04.Orden = Nothing
        Me.Opt_04.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.Opt_04.Size = New System.Drawing.Size(272, 24)
        Me.Opt_04.TabIndex = 15
        Me.Opt_04.Tag1 = Nothing
        Me.Opt_04.Tamano_Radio = New System.Drawing.Size(16, 16)
        Me.Opt_04.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Opt_04.Texto = "Valorar a Precio Medio Costo (Inicial Año)"
        Me.Opt_04.UpPicture = Nothing
        '
        'SicoGroupBox4
        '
        Me.SicoGroupBox4.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoGroupBox4.AlineacionTexto = SicontrolesWindowsNET.eTipoAlineacionTextoGroupBox.FrmTextoArribaIzquierda
        Me.SicoGroupBox4.BordeGroupBox = SicontrolesWindowsNET.eTipoBordeGroupBox.Redondeado
        Me.SicoGroupBox4.ColorBordeClaro = System.Drawing.Color.White
        Me.SicoGroupBox4.ColorBordeOscuro = System.Drawing.Color.Gray
        Me.SicoGroupBox4.Controls.Add(Me.lstAlmacenes)
        Me.SicoGroupBox4.Font_Color = System.Drawing.Color.Blue
        Me.SicoGroupBox4.Font_Color_Disable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SicoGroupBox4.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoGroupBox4.Font3D_Color = System.Drawing.Color.White
        Me.SicoGroupBox4.Fuente = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoGroupBox4.Location = New System.Drawing.Point(12, 188)
        Me.SicoGroupBox4.Name = "SicoGroupBox4"
        Me.SicoGroupBox4.Orden = Nothing
        Me.SicoGroupBox4.PosicionTexto = SicontrolesWindowsNET.eTipoPosicionTextoGroupBox.FrmDentro
        Me.SicoGroupBox4.Size = New System.Drawing.Size(265, 159)
        Me.SicoGroupBox4.TabIndex = 15059
        Me.SicoGroupBox4.Tag1 = Nothing
        Me.SicoGroupBox4.Texto = "Almacenes"
        '
        'tbArticulo
        '
        Me.tbArticulo.BackColor = System.Drawing.SystemColors.Control
        Me.tbArticulo.Controls.Add(Me.Label4)
        Me.tbArticulo.Location = New System.Drawing.Point(4, 34)
        Me.tbArticulo.Name = "tbArticulo"
        Me.tbArticulo.Size = New System.Drawing.Size(647, 86)
        Me.tbArticulo.TabIndex = 3
        Me.tbArticulo.Text = "Por Articulo"
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Blue
        Me.Label4.Location = New System.Drawing.Point(6, 26)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(386, 35)
        Me.Label4.TabIndex = 15134
        Me.Label4.Text = "(Sin filtrar)"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmInfInventario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(681, 586)
        Me.Controls.Add(Me.LP)
        Me.Controls.Add(Me.SicoGroupBox4)
        Me.Controls.Add(Me.grpValoracion)
        Me.Controls.Add(Me.SicoGroupBox3)
        Me.Controls.Add(Me.SicoGroupBox2)
        Me.Controls.Add(Me.SicoGroupBox1)
        Me.Controls.Add(Me.SicoGroupBox5)
        Me.Controls.Add(Me.oBotonera)
        Me.Controls.Add(Me.Tab)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmInfInventario"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Informe de Inventario"
        Me.Tab.ResumeLayout(False)
        Me.tbFamilia.ResumeLayout(False)
        Me.tbProveedor.ResumeLayout(False)
        Me.oBotonera.ResumeLayout(False)
        Me.SicoGroupBox5.ResumeLayout(False)
        Me.SicoGroupBox1.ResumeLayout(False)
        Me.SicoGroupBox2.ResumeLayout(False)
        Me.SicoGroupBox3.ResumeLayout(False)
        Me.grpValoracion.ResumeLayout(False)
        Me.SicoGroupBox4.ResumeLayout(False)
        Me.tbArticulo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Tab As System.Windows.Forms.TabControl
    Friend WithEvents tbFamilia As System.Windows.Forms.TabPage
    Friend WithEvents tbProveedor As System.Windows.Forms.TabPage
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents LP As SicoLstNet2013.Listador
    Friend WithEvents Alf_02 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents lstAlmacenes As System.Windows.Forms.CheckedListBox
    Friend WithEvents SicoGroupBox5 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Opt_01 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_00 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents SicoGroupBox1 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Private WithEvents Chk_00 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents SicoGroupBox2 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents SicoGroupBox3 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Opt_03 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_02 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents grpValoracion As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Friend WithEvents Opt_06 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_05 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_04 As SicontrolesWindowsNET.OptionButton.SicoOption
    Private WithEvents Chk_02 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents SicoGroupBox4 As SicontrolesWindowsNET.GroupBox.SicoGroupBox
    Private WithEvents Chk_01 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents Opt_09 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_08 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_07 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents pnDesFamilia As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents pnDesFamiliaPro As System.Windows.Forms.Label
    Friend WithEvents pnDesProveedor As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Opt_14 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_13 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_12 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_11 As SicontrolesWindowsNET.OptionButton.SicoOption
    Friend WithEvents Opt_10 As SicontrolesWindowsNET.OptionButton.SicoOption
    Private WithEvents Chk_03 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Private WithEvents Chk_04 As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents tbArticulo As TabPage
    Friend WithEvents Label4 As Label
End Class
