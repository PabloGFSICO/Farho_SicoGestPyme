<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmListadoPVP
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmListadoPVP))
        Dim ClsTotalesListado2 As SicoLstNet2013.clsTotalesListado = New SicoLstNet2013.clsTotalesListado()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnOpciones_02 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Tab = New System.Windows.Forms.TabControl()
        Me.tbFamilia = New System.Windows.Forms.TabPage()
        Me.pnDesFamilia = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Alf_00 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.tbProveedor = New System.Windows.Forms.TabPage()
        Me.pnDesProveedor = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Alf_01 = New SicontrolesWindowsNET.Texto.SicoText()
        Me.tbDescripcion = New System.Windows.Forms.TabPage()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.oBotonera = New SicontrolesWindowsNET.OutlookBar.SICOOutlookBar()
        Me.btnOpciones_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btnOpciones_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.Num_00 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_01 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_02 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_03 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_04 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.Num_05 = New SicontrolesWindowsNET.Texto.SicoNum()
        Me.LP = New SicoLstNet2013.Listador()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Tab.SuspendLayout()
        Me.tbFamilia.SuspendLayout()
        Me.tbProveedor.SuspendLayout()
        Me.tbDescripcion.SuspendLayout()
        Me.oBotonera.SuspendLayout()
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
        Me.btnOpciones_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_02.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_02.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_02.Location = New System.Drawing.Point(546, 0)
        Me.btnOpciones_02.MuestraFoco = True
        Me.btnOpciones_02.Multilinea = False
        Me.btnOpciones_02.Name = "btnOpciones_02"
        Me.btnOpciones_02.Orden = Nothing
        Me.btnOpciones_02.OutlookBar_AlineacionDerecha = True
        Me.btnOpciones_02.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btnOpciones_02.Size = New System.Drawing.Size(81, 33)
        Me.btnOpciones_02.TabIndex = 104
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
        Me.Tab.Controls.Add(Me.tbDescripcion)
        Me.Tab.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab.ItemSize = New System.Drawing.Size(110, 30)
        Me.Tab.Location = New System.Drawing.Point(12, 48)
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedIndex = 0
        Me.Tab.Size = New System.Drawing.Size(603, 97)
        Me.Tab.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight
        Me.Tab.TabIndex = 15025
        '
        'tbFamilia
        '
        Me.tbFamilia.BackColor = System.Drawing.SystemColors.Control
        Me.tbFamilia.Controls.Add(Me.pnDesFamilia)
        Me.tbFamilia.Controls.Add(Me.Label3)
        Me.tbFamilia.Controls.Add(Me.Alf_00)
        Me.tbFamilia.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbFamilia.Location = New System.Drawing.Point(4, 34)
        Me.tbFamilia.Name = "tbFamilia"
        Me.tbFamilia.Padding = New System.Windows.Forms.Padding(3)
        Me.tbFamilia.Size = New System.Drawing.Size(595, 59)
        Me.tbFamilia.TabIndex = 0
        Me.tbFamilia.Text = "Por Familia"
        '
        'pnDesFamilia
        '
        Me.pnDesFamilia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesFamilia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesFamilia.ForeColor = System.Drawing.Color.Blue
        Me.pnDesFamilia.Location = New System.Drawing.Point(226, 22)
        Me.pnDesFamilia.Name = "pnDesFamilia"
        Me.pnDesFamilia.Size = New System.Drawing.Size(361, 21)
        Me.pnDesFamilia.TabIndex = 18014
        Me.pnDesFamilia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(11, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 21)
        Me.Label3.TabIndex = 18009
        Me.Label3.Text = "Familia"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Alf_00.Location = New System.Drawing.Point(104, 22)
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
        Me.tbProveedor.Controls.Add(Me.pnDesProveedor)
        Me.tbProveedor.Controls.Add(Me.Label14)
        Me.tbProveedor.Controls.Add(Me.Alf_01)
        Me.tbProveedor.Location = New System.Drawing.Point(4, 34)
        Me.tbProveedor.Name = "tbProveedor"
        Me.tbProveedor.Size = New System.Drawing.Size(595, 59)
        Me.tbProveedor.TabIndex = 2
        Me.tbProveedor.Text = "Por Proveedor"
        '
        'pnDesProveedor
        '
        Me.pnDesProveedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDesProveedor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnDesProveedor.ForeColor = System.Drawing.Color.Blue
        Me.pnDesProveedor.Location = New System.Drawing.Point(181, 22)
        Me.pnDesProveedor.Name = "pnDesProveedor"
        Me.pnDesProveedor.Size = New System.Drawing.Size(402, 21)
        Me.pnDesProveedor.TabIndex = 18015
        Me.pnDesProveedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label14
        '
        Me.Label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(11, 22)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(88, 21)
        Me.Label14.TabIndex = 18010
        Me.Label14.Text = "Proveedor"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Alf_01.Location = New System.Drawing.Point(102, 22)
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
        Me.Alf_01.TabIndex = 1095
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
        'tbDescripcion
        '
        Me.tbDescripcion.BackColor = System.Drawing.SystemColors.Control
        Me.tbDescripcion.Controls.Add(Me.Label15)
        Me.tbDescripcion.Location = New System.Drawing.Point(4, 34)
        Me.tbDescripcion.Name = "tbDescripcion"
        Me.tbDescripcion.Padding = New System.Windows.Forms.Padding(3)
        Me.tbDescripcion.Size = New System.Drawing.Size(595, 59)
        Me.tbDescripcion.TabIndex = 1
        Me.tbDescripcion.Text = "Por Descripción"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Blue
        Me.Label15.Location = New System.Drawing.Point(23, 23)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(265, 16)
        Me.Label15.TabIndex = 18016
        Me.Label15.Text = "Se listara ordenado por Descripción"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.oBotonera.GradosGiro_Texto = 0.0!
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
        Me.oBotonera.Size = New System.Drawing.Size(627, 33)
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
        Me.btnOpciones_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_00.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_00.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_00.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_00.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_00.TabIndex = 102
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
        Me.btnOpciones_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btnOpciones_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnOpciones_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btnOpciones_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btnOpciones_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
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
        Me.btnOpciones_01.TabIndex = 103
        Me.btnOpciones_01.Tag1 = Nothing
        Me.btnOpciones_01.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.btnOpciones_01.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.btnOpciones_01.Text = "&Pantalla"
        Me.btnOpciones_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnOpciones_01.Texto2 = ""
        Me.btnOpciones_01.TextoArribaAbajo = False
        Me.btnOpciones_01.UseVisualStyleBackColor = False
        '
        'Num_00
        '
        Me.Num_00.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_00.Ajusta_Alto_Boton = True
        Me.Num_00.Ajustar_Texto_Imagen = False
        Me.Num_00.AjustarDerechaPerderFoco = False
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
        Me.Num_00.HabilitaCursorArriba = False
        Me.Num_00.HabilitaEnter = True
        Me.Num_00.HabilitaTab = False
        Me.Num_00.HeightAutoajuste = False
        Me.Num_00.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_00.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_00.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_00.Insert = False
        Me.Num_00.Location = New System.Drawing.Point(117, 168)
        Me.Num_00.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_00.MaxLength = 6
        Me.Num_00.MaxLengthAutoAjuste = False
        Me.Num_00.MuestraFoco_Boton = True
        Me.Num_00.Multilinea_Boton = False
        Me.Num_00.Name = "Num_00"
        Me.Num_00.NumDecimales = 2
        Me.Num_00.NumEnteros = 3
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
        Me.Num_00.Size = New System.Drawing.Size(49, 21)
        Me.Num_00.TabIndex = 1
        Me.Num_00.Tag1 = Nothing
        Me.Num_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_00.Texto_Boton = "..."
        Me.Num_00.Texto_Enabled = True
        Me.Num_00.VacioValorPorDefecto = Nothing
        Me.Num_00.ValorDecimal = "0"
        Me.Num_00.Value = 0.0R
        Me.Num_00.VerCero = False
        '
        'Num_01
        '
        Me.Num_01.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_01.Ajusta_Alto_Boton = True
        Me.Num_01.Ajustar_Texto_Imagen = False
        Me.Num_01.AjustarDerechaPerderFoco = False
        Me.Num_01.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_01.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_01.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_01.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_01.BackColor = System.Drawing.SystemColors.Control
        Me.Num_01.BackColorTexto = System.Drawing.Color.White
        Me.Num_01.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_01.BevelWidth_Boton = 1
        Me.Num_01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_01.BotonBusqueda = False
        Me.Num_01.BotonEscalarPicture = False
        Me.Num_01.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_01.BotonHeight = 35
        Me.Num_01.BotonPicture = Nothing
        Me.Num_01.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_01.BotonSeparacion = 2
        Me.Num_01.BotonSiempreVisible = False
        Me.Num_01.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_01.BotonWidth = 25
        Me.Num_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_01.CambioSentidoDegradado = 0
        Me.Num_01.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_01.CaretaAlto = 13
        Me.Num_01.CaretaAncho = 5
        Me.Num_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_01.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_01.Color_Solido = System.Drawing.Color.Blue
        Me.Num_01.Control_Foco_Boton = Nothing
        Me.Num_01.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_01.Control_Foco_Texto = Nothing
        Me.Num_01.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_01.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_01.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_01.Dibujar_Efecto_Hover_Boton = True
        Me.Num_01.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_01.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_01.EfectoHoverDefecto = True
        Me.Num_01.EfectoPresionadoDefecto = True
        Me.Num_01.EOLTab = False
        Me.Num_01.EspecialTecla = 0
        Me.Num_01.EspecialValor = Nothing
        Me.Num_01.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_01.FocusSelect = True
        Me.Num_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_01.Font3D_Color = System.Drawing.Color.White
        Me.Num_01.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_01.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_01.HabilitaCursorAbajo = False
        Me.Num_01.HabilitaCursorArriba = True
        Me.Num_01.HabilitaEnter = True
        Me.Num_01.HabilitaTab = False
        Me.Num_01.HeightAutoajuste = False
        Me.Num_01.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_01.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_01.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_01.Insert = False
        Me.Num_01.Location = New System.Drawing.Point(117, 195)
        Me.Num_01.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_01.MaxLength = 6
        Me.Num_01.MaxLengthAutoAjuste = False
        Me.Num_01.MuestraFoco_Boton = True
        Me.Num_01.Multilinea_Boton = False
        Me.Num_01.Name = "Num_01"
        Me.Num_01.NumDecimales = 2
        Me.Num_01.NumEnteros = 3
        Me.Num_01.Obligatorio = False
        Me.Num_01.Parent = Nothing
        Me.Num_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_01.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_01.ReadOnly = False
        Me.Num_01.SelectionLenght_Texto = 0
        Me.Num_01.SelectionStart_Texto = 0
        Me.Num_01.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_01.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_01.SepDecimales = ","
        Me.Num_01.SepMiles = "."
        Me.Num_01.Size = New System.Drawing.Size(49, 21)
        Me.Num_01.TabIndex = 2
        Me.Num_01.Tag1 = Nothing
        Me.Num_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_01.Texto_Boton = "..."
        Me.Num_01.Texto_Enabled = True
        Me.Num_01.VacioValorPorDefecto = Nothing
        Me.Num_01.ValorDecimal = "0"
        Me.Num_01.Value = 0.0R
        Me.Num_01.VerCero = False
        '
        'Num_02
        '
        Me.Num_02.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_02.Ajusta_Alto_Boton = True
        Me.Num_02.Ajustar_Texto_Imagen = False
        Me.Num_02.AjustarDerechaPerderFoco = False
        Me.Num_02.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_02.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_02.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_02.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_02.BackColor = System.Drawing.SystemColors.Control
        Me.Num_02.BackColorTexto = System.Drawing.Color.White
        Me.Num_02.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_02.BevelWidth_Boton = 1
        Me.Num_02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_02.BotonBusqueda = False
        Me.Num_02.BotonEscalarPicture = False
        Me.Num_02.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_02.BotonHeight = 35
        Me.Num_02.BotonPicture = Nothing
        Me.Num_02.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_02.BotonSeparacion = 2
        Me.Num_02.BotonSiempreVisible = False
        Me.Num_02.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_02.BotonWidth = 25
        Me.Num_02.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_02.CambioSentidoDegradado = 0
        Me.Num_02.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_02.CaretaAlto = 13
        Me.Num_02.CaretaAncho = 5
        Me.Num_02.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_02.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_02.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_02.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_02.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_02.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_02.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_02.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_02.Color_Solido = System.Drawing.Color.Blue
        Me.Num_02.Control_Foco_Boton = Nothing
        Me.Num_02.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_02.Control_Foco_Texto = Nothing
        Me.Num_02.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_02.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_02.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_02.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_02.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_02.Dibujar_Efecto_Hover_Boton = True
        Me.Num_02.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_02.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_02.EfectoHoverDefecto = True
        Me.Num_02.EfectoPresionadoDefecto = True
        Me.Num_02.EOLTab = False
        Me.Num_02.EspecialTecla = 0
        Me.Num_02.EspecialValor = Nothing
        Me.Num_02.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_02.FocusSelect = True
        Me.Num_02.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_02.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_02.Font3D_Color = System.Drawing.Color.White
        Me.Num_02.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_02.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_02.HabilitaCursorAbajo = False
        Me.Num_02.HabilitaCursorArriba = True
        Me.Num_02.HabilitaEnter = True
        Me.Num_02.HabilitaTab = False
        Me.Num_02.HeightAutoajuste = False
        Me.Num_02.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_02.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_02.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_02.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_02.Insert = False
        Me.Num_02.Location = New System.Drawing.Point(117, 222)
        Me.Num_02.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_02.MaxLength = 6
        Me.Num_02.MaxLengthAutoAjuste = False
        Me.Num_02.MuestraFoco_Boton = True
        Me.Num_02.Multilinea_Boton = False
        Me.Num_02.Name = "Num_02"
        Me.Num_02.NumDecimales = 2
        Me.Num_02.NumEnteros = 3
        Me.Num_02.Obligatorio = False
        Me.Num_02.Parent = Nothing
        Me.Num_02.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_02.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_02.ReadOnly = False
        Me.Num_02.SelectionLenght_Texto = 0
        Me.Num_02.SelectionStart_Texto = 0
        Me.Num_02.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_02.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_02.SepDecimales = ","
        Me.Num_02.SepMiles = "."
        Me.Num_02.Size = New System.Drawing.Size(49, 21)
        Me.Num_02.TabIndex = 3
        Me.Num_02.Tag1 = Nothing
        Me.Num_02.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_02.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_02.Texto_Boton = "..."
        Me.Num_02.Texto_Enabled = True
        Me.Num_02.VacioValorPorDefecto = Nothing
        Me.Num_02.ValorDecimal = "0"
        Me.Num_02.Value = 0.0R
        Me.Num_02.VerCero = False
        '
        'Num_03
        '
        Me.Num_03.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_03.Ajusta_Alto_Boton = True
        Me.Num_03.Ajustar_Texto_Imagen = False
        Me.Num_03.AjustarDerechaPerderFoco = False
        Me.Num_03.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_03.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_03.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_03.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_03.BackColor = System.Drawing.SystemColors.Control
        Me.Num_03.BackColorTexto = System.Drawing.Color.White
        Me.Num_03.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_03.BevelWidth_Boton = 1
        Me.Num_03.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_03.BotonBusqueda = False
        Me.Num_03.BotonEscalarPicture = False
        Me.Num_03.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_03.BotonHeight = 35
        Me.Num_03.BotonPicture = Nothing
        Me.Num_03.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_03.BotonSeparacion = 2
        Me.Num_03.BotonSiempreVisible = False
        Me.Num_03.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_03.BotonWidth = 25
        Me.Num_03.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_03.CambioSentidoDegradado = 0
        Me.Num_03.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_03.CaretaAlto = 13
        Me.Num_03.CaretaAncho = 5
        Me.Num_03.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_03.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_03.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_03.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_03.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_03.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_03.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_03.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_03.Color_Solido = System.Drawing.Color.Blue
        Me.Num_03.Control_Foco_Boton = Nothing
        Me.Num_03.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_03.Control_Foco_Texto = Nothing
        Me.Num_03.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_03.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_03.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_03.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_03.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_03.Dibujar_Efecto_Hover_Boton = True
        Me.Num_03.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_03.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_03.EfectoHoverDefecto = True
        Me.Num_03.EfectoPresionadoDefecto = True
        Me.Num_03.EOLTab = False
        Me.Num_03.EspecialTecla = 0
        Me.Num_03.EspecialValor = Nothing
        Me.Num_03.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_03.FocusSelect = True
        Me.Num_03.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_03.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_03.Font3D_Color = System.Drawing.Color.White
        Me.Num_03.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_03.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_03.HabilitaCursorAbajo = False
        Me.Num_03.HabilitaCursorArriba = True
        Me.Num_03.HabilitaEnter = True
        Me.Num_03.HabilitaTab = False
        Me.Num_03.HeightAutoajuste = False
        Me.Num_03.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_03.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_03.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_03.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_03.Insert = False
        Me.Num_03.Location = New System.Drawing.Point(117, 249)
        Me.Num_03.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_03.MaxLength = 6
        Me.Num_03.MaxLengthAutoAjuste = False
        Me.Num_03.MuestraFoco_Boton = True
        Me.Num_03.Multilinea_Boton = False
        Me.Num_03.Name = "Num_03"
        Me.Num_03.NumDecimales = 2
        Me.Num_03.NumEnteros = 3
        Me.Num_03.Obligatorio = False
        Me.Num_03.Parent = Nothing
        Me.Num_03.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_03.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_03.ReadOnly = False
        Me.Num_03.SelectionLenght_Texto = 0
        Me.Num_03.SelectionStart_Texto = 0
        Me.Num_03.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_03.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_03.SepDecimales = ","
        Me.Num_03.SepMiles = "."
        Me.Num_03.Size = New System.Drawing.Size(49, 21)
        Me.Num_03.TabIndex = 4
        Me.Num_03.Tag1 = Nothing
        Me.Num_03.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_03.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_03.Texto_Boton = "..."
        Me.Num_03.Texto_Enabled = True
        Me.Num_03.VacioValorPorDefecto = Nothing
        Me.Num_03.ValorDecimal = "0"
        Me.Num_03.Value = 0.0R
        Me.Num_03.VerCero = False
        '
        'Num_04
        '
        Me.Num_04.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_04.Ajusta_Alto_Boton = True
        Me.Num_04.Ajustar_Texto_Imagen = False
        Me.Num_04.AjustarDerechaPerderFoco = False
        Me.Num_04.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_04.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_04.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_04.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_04.BackColor = System.Drawing.SystemColors.Control
        Me.Num_04.BackColorTexto = System.Drawing.Color.White
        Me.Num_04.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_04.BevelWidth_Boton = 1
        Me.Num_04.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_04.BotonBusqueda = False
        Me.Num_04.BotonEscalarPicture = False
        Me.Num_04.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_04.BotonHeight = 35
        Me.Num_04.BotonPicture = Nothing
        Me.Num_04.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_04.BotonSeparacion = 2
        Me.Num_04.BotonSiempreVisible = False
        Me.Num_04.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_04.BotonWidth = 25
        Me.Num_04.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_04.CambioSentidoDegradado = 0
        Me.Num_04.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_04.CaretaAlto = 13
        Me.Num_04.CaretaAncho = 5
        Me.Num_04.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_04.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_04.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_04.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_04.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_04.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_04.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_04.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_04.Color_Solido = System.Drawing.Color.Blue
        Me.Num_04.Control_Foco_Boton = Nothing
        Me.Num_04.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_04.Control_Foco_Texto = Nothing
        Me.Num_04.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_04.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_04.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_04.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_04.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_04.Dibujar_Efecto_Hover_Boton = True
        Me.Num_04.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_04.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_04.EfectoHoverDefecto = True
        Me.Num_04.EfectoPresionadoDefecto = True
        Me.Num_04.EOLTab = False
        Me.Num_04.EspecialTecla = 0
        Me.Num_04.EspecialValor = Nothing
        Me.Num_04.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_04.FocusSelect = True
        Me.Num_04.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_04.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_04.Font3D_Color = System.Drawing.Color.White
        Me.Num_04.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_04.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_04.HabilitaCursorAbajo = False
        Me.Num_04.HabilitaCursorArriba = True
        Me.Num_04.HabilitaEnter = True
        Me.Num_04.HabilitaTab = False
        Me.Num_04.HeightAutoajuste = False
        Me.Num_04.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_04.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_04.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_04.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_04.Insert = False
        Me.Num_04.Location = New System.Drawing.Point(117, 276)
        Me.Num_04.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_04.MaxLength = 6
        Me.Num_04.MaxLengthAutoAjuste = False
        Me.Num_04.MuestraFoco_Boton = True
        Me.Num_04.Multilinea_Boton = False
        Me.Num_04.Name = "Num_04"
        Me.Num_04.NumDecimales = 2
        Me.Num_04.NumEnteros = 3
        Me.Num_04.Obligatorio = False
        Me.Num_04.Parent = Nothing
        Me.Num_04.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_04.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_04.ReadOnly = False
        Me.Num_04.SelectionLenght_Texto = 0
        Me.Num_04.SelectionStart_Texto = 0
        Me.Num_04.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_04.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_04.SepDecimales = ","
        Me.Num_04.SepMiles = "."
        Me.Num_04.Size = New System.Drawing.Size(49, 21)
        Me.Num_04.TabIndex = 5
        Me.Num_04.Tag1 = Nothing
        Me.Num_04.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_04.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_04.Texto_Boton = "..."
        Me.Num_04.Texto_Enabled = True
        Me.Num_04.VacioValorPorDefecto = Nothing
        Me.Num_04.ValorDecimal = "0"
        Me.Num_04.Value = 0.0R
        Me.Num_04.VerCero = False
        '
        'Num_05
        '
        Me.Num_05.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.Num_05.Ajusta_Alto_Boton = True
        Me.Num_05.Ajustar_Texto_Imagen = False
        Me.Num_05.AjustarDerechaPerderFoco = False
        Me.Num_05.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.Num_05.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlDerecha
        Me.Num_05.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.Num_05.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.Num_05.BackColor = System.Drawing.SystemColors.Control
        Me.Num_05.BackColorTexto = System.Drawing.Color.White
        Me.Num_05.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.Num_05.BevelWidth_Boton = 1
        Me.Num_05.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Num_05.BotonBusqueda = False
        Me.Num_05.BotonEscalarPicture = False
        Me.Num_05.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.Num_05.BotonHeight = 35
        Me.Num_05.BotonPicture = Nothing
        Me.Num_05.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.Num_05.BotonSeparacion = 2
        Me.Num_05.BotonSiempreVisible = False
        Me.Num_05.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.Num_05.BotonWidth = 25
        Me.Num_05.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.Num_05.CambioSentidoDegradado = 0
        Me.Num_05.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.Num_05.CaretaAlto = 13
        Me.Num_05.CaretaAncho = 5
        Me.Num_05.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.Num_05.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_05.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.Num_05.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Num_05.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.Num_05.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.Num_05.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.Num_05.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.Num_05.Color_Solido = System.Drawing.Color.Blue
        Me.Num_05.Control_Foco_Boton = Nothing
        Me.Num_05.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.Num_05.Control_Foco_Texto = Nothing
        Me.Num_05.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Num_05.Cursor = System.Windows.Forms.Cursors.Default
        Me.Num_05.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Num_05.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.Num_05.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.Num_05.Dibujar_Efecto_Hover_Boton = True
        Me.Num_05.Dibujar_Efecto_Presionado_Boton = True
        Me.Num_05.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.Num_05.EfectoHoverDefecto = True
        Me.Num_05.EfectoPresionadoDefecto = True
        Me.Num_05.EOLTab = False
        Me.Num_05.EspecialTecla = 0
        Me.Num_05.EspecialValor = Nothing
        Me.Num_05.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Sin_Borde
        Me.Num_05.FocusSelect = True
        Me.Num_05.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Num_05.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Num_05.Font3D_Color = System.Drawing.Color.White
        Me.Num_05.ForeColorTexto = System.Drawing.SystemColors.WindowText
        Me.Num_05.ForeColorTextoDisabled = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num_05.HabilitaCursorAbajo = False
        Me.Num_05.HabilitaCursorArriba = True
        Me.Num_05.HabilitaEnter = True
        Me.Num_05.HabilitaTab = False
        Me.Num_05.HeightAutoajuste = False
        Me.Num_05.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_05.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.Num_05.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.Num_05.InactiveBorderColor = System.Drawing.SystemColors.ControlDark
        Me.Num_05.Insert = False
        Me.Num_05.Location = New System.Drawing.Point(117, 303)
        Me.Num_05.MargenTexto = New System.Drawing.Size(3, 0)
        Me.Num_05.MaxLength = 6
        Me.Num_05.MaxLengthAutoAjuste = False
        Me.Num_05.MuestraFoco_Boton = True
        Me.Num_05.Multilinea_Boton = False
        Me.Num_05.Name = "Num_05"
        Me.Num_05.NumDecimales = 2
        Me.Num_05.NumEnteros = 3
        Me.Num_05.Obligatorio = False
        Me.Num_05.Parent = Nothing
        Me.Num_05.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.Num_05.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.Num_05.ReadOnly = False
        Me.Num_05.SelectionLenght_Texto = 0
        Me.Num_05.SelectionStart_Texto = 0
        Me.Num_05.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Num_05.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.Num_05.SepDecimales = ","
        Me.Num_05.SepMiles = "."
        Me.Num_05.Size = New System.Drawing.Size(49, 21)
        Me.Num_05.TabIndex = 6
        Me.Num_05.Tag1 = Nothing
        Me.Num_05.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_05.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Num_05.Texto_Boton = "..."
        Me.Num_05.Texto_Enabled = True
        Me.Num_05.VacioValorPorDefecto = Nothing
        Me.Num_05.ValorDecimal = "0"
        Me.Num_05.Value = 0.0R
        Me.Num_05.VerCero = False
        '
        'LP
        '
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
        Me.LP.HojaMembrete = 0
        Me.LP.Impresora = ""
        Me.LP.InicioTemporal = "~GES"
        Me.LP.LineasPie = 5
        Me.LP.ListadoEnCurso = SicoLstNet2013.Listador.EstadoListado.St_LisInactivo
        Me.LP.Location = New System.Drawing.Point(373, 198)
        Me.LP.MargenIzdo = 0.0!
        Me.LP.MaximizeParentForm = True
        Me.LP.MembreteIzda = True
        Me.LP.MostrarPantallaEspera_SeleccionImpresora = False
        Me.LP.MovimientoScrollRueda = 20
        Me.LP.MuestraCero = True
        Me.LP.MuestraFecha = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraHoja = SicoLstNet2013.Listador.ImprimirHoja.h_Arriba
        Me.LP.MuestraPaginaDe = False
        Me.LP.Name = "LP"
        Me.LP.NumeroCabeceras = 0
        Me.LP.Pantalla = True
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
        ClsTotalesListado2.AlineaTexto = SicoLstNet2013.clsTotalesListado.AlinearTexto.Tot_Izquierda
        ClsTotalesListado2.Color = CType(12632256, Long)
        ClsTotalesListado2.Colorear = False
        ClsTotalesListado2.ColorearLineaCompleta = False
        ClsTotalesListado2.ColumnasTotal = ""
        ClsTotalesListado2.ColumnaTexto = -1
        ClsTotalesListado2.Cuadro = False
        ClsTotalesListado2.Detalle = ""
        ClsTotalesListado2.ForeColor = CType(-16777216, Long)
        ClsTotalesListado2.Fuente = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        ClsTotalesListado2.Linea = True
        ClsTotalesListado2.MargenCuadroTotal = 0
        ClsTotalesListado2.TotTexto = ""
        Me.LP.Totales = ClsTotalesListado2
        Me.LP.TxtBotonImpresora = Nothing
        Me.LP.TxtCaptionEjecutando = Nothing
        Me.LP.TxtCaptionImpresora = "Control Impresion"
        Me.LP.TxtCaptionTemporal = Nothing
        Me.LP.TxtFrameImpresora = "Impresora Activa"
        Me.LP.TxtLabelDe = "de"
        Me.LP.TxtLabelDesdeHoja = "Desde Hoja"
        Me.LP.TxtLabelHastaHoja = "HastaHoja"
        Me.LP.TxtLabelPagina = "Página"
        Me.LP.TxtLabelProgreso = "Progreso"
        Me.LP.TxtLinea1Ejecutando = Nothing
        Me.LP.TxtLinea1Temporal = Nothing
        Me.LP.TxtLinea2Ejecutando = Nothing
        Me.LP.TxtLinea2Temporal = Nothing
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 168)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(97, 21)
        Me.Label1.TabIndex = 18010
        Me.Label1.Text = "% I.V.A."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 195)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 21)
        Me.Label2.TabIndex = 18011
        Me.Label2.Text = "% Descuento 1"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(16, 222)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 21)
        Me.Label4.TabIndex = 18012
        Me.Label4.Text = "% Descuento 2"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(16, 249)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 21)
        Me.Label5.TabIndex = 18013
        Me.Label5.Text = "% Descuento 3"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(16, 276)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(97, 21)
        Me.Label6.TabIndex = 18014
        Me.Label6.Text = "% Descuento 4"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label7
        '
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(16, 303)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(97, 21)
        Me.Label7.TabIndex = 18015
        Me.Label7.Text = "% Descuento 5"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmListadoPVP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(627, 341)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LP)
        Me.Controls.Add(Me.Num_05)
        Me.Controls.Add(Me.Num_04)
        Me.Controls.Add(Me.Num_03)
        Me.Controls.Add(Me.Num_02)
        Me.Controls.Add(Me.Num_01)
        Me.Controls.Add(Me.Num_00)
        Me.Controls.Add(Me.oBotonera)
        Me.Controls.Add(Me.Tab)
        Me.FocoInicial = 0
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmListadoPVP"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tarifa de Precios"
        Me.Tab.ResumeLayout(False)
        Me.tbFamilia.ResumeLayout(False)
        Me.tbProveedor.ResumeLayout(False)
        Me.tbDescripcion.ResumeLayout(False)
        Me.tbDescripcion.PerformLayout()
        Me.oBotonera.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Tab As System.Windows.Forms.TabControl
    Friend WithEvents tbFamilia As System.Windows.Forms.TabPage
    Friend WithEvents tbDescripcion As System.Windows.Forms.TabPage
    Friend WithEvents tbProveedor As System.Windows.Forms.TabPage
    Friend WithEvents oBotonera As SicontrolesWindowsNET.OutlookBar.SICOOutlookBar
    Friend WithEvents btnOpciones_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_02 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btnOpciones_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents Alf_00 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Alf_01 As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Num_00 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_01 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_02 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_03 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_04 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents Num_05 As SicontrolesWindowsNET.Texto.SicoNum
    Friend WithEvents LP As SicoLstNet2013.Listador
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents pnDesFamilia As System.Windows.Forms.Label
    Friend WithEvents pnDesProveedor As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
End Class
