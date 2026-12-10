<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTecladoNumerico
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTecladoNumerico))
        Me.txtTecleo = New SicontrolesWindowsNET.Texto.SicoText()
        Me.Teclado = New SicontrolesWindowsNET.Teclado.SICOTecladoTactil()
        Me.timerReloj = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'txtTecleo
        '
        Me.txtTecleo.A_Mayusculas = False
        Me.txtTecleo.A_Minusculas = False
        Me.txtTecleo.ActiveBorderColor = System.Drawing.SystemColors.ControlDarkDark
        Me.txtTecleo.AdmitirBlancos = True
        Me.txtTecleo.AdmitirLetras = True
        Me.txtTecleo.AdmitirNumeros = True
        Me.txtTecleo.Ajusta_Alto_Boton = True
        Me.txtTecleo.Ajustar_Texto_Imagen = False
        Me.txtTecleo.AjustarAnchoCajaSinBoton = True
        Me.txtTecleo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.txtTecleo.Alineacion = SicontrolesWindowsNET.eAlineacionTexto.AlIzquierda
        Me.txtTecleo.Alineacion_Vertical = SicontrolesWindowsNET.eAlineacionVerticalTexto.AlCentro
        Me.txtTecleo.AlineacionCareta = SicontrolesWindowsNET.eTipoAlineacionCareta.Derecha
        Me.txtTecleo.BackColor = System.Drawing.Color.Black
        Me.txtTecleo.BackColorTexto = System.Drawing.Color.Black
        Me.txtTecleo.BackColorTextoDisabled = System.Drawing.SystemColors.Control
        Me.txtTecleo.BevelWidth_Boton = 1
        Me.txtTecleo.BotonBusqueda = False
        Me.txtTecleo.BotonEscalarPicture = False
        Me.txtTecleo.BotonForma = SicontrolesWindowsNET.BtnShape.Plano
        Me.txtTecleo.BotonHeight = 18
        Me.txtTecleo.BotonPicture = Nothing
        Me.txtTecleo.BotonPosicion = SicontrolesWindowsNET.ePosicionBoton.btn_Derecha
        Me.txtTecleo.BotonSeparacion = 2
        Me.txtTecleo.BotonSiempreVisible = False
        Me.txtTecleo.BotonTRapida = SicontrolesWindowsNET.eBotonTRapida.Sin_Tecla
        Me.txtTecleo.botonXPEstilo = SicontrolesWindowsNET.XPStyle.[Default]
        Me.txtTecleo.CambioSentidoDegradado = 0
        Me.txtTecleo.CaracterRellenar = ""
        Me.txtTecleo.Careta = SicontrolesWindowsNET.eTipoCareta.CAjustarLetras
        Me.txtTecleo.CaretaAlto = 13
        Me.txtTecleo.CaretaAncho = 5
        Me.txtTecleo.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.txtTecleo.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.txtTecleo.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.txtTecleo.Color_Hover_Office = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.txtTecleo.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.txtTecleo.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.txtTecleo.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.txtTecleo.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.txtTecleo.Color_Solido = System.Drawing.Color.Black
        Me.txtTecleo.Control_Foco_Boton = Nothing
        Me.txtTecleo.Control_Foco_Boton_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Sin_Opcion
        Me.txtTecleo.Control_Foco_Texto = Nothing
        Me.txtTecleo.Control_Foco_Texto_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.txtTecleo.Cursor = System.Windows.Forms.Cursors.Default
        Me.txtTecleo.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.txtTecleo.Cursor_Controls = System.Windows.Forms.Cursors.Default
        Me.txtTecleo.Cursor_Texto = System.Windows.Forms.Cursors.Default
        Me.txtTecleo.Dibujar_Efecto_Hover_Boton = True
        Me.txtTecleo.Dibujar_Efecto_Presionado_Boton = True
        Me.txtTecleo.Dock = System.Windows.Forms.DockStyle.Top
        Me.txtTecleo.EfectoBorde = SicontrolesWindowsNET.eEfectoBorde.Borde_Ninguno
        Me.txtTecleo.EfectoHoverDefecto = True
        Me.txtTecleo.EfectoPresionadoDefecto = True
        Me.txtTecleo.EOLTab = False
        Me.txtTecleo.EspecialTecla = 0
        Me.txtTecleo.EspecialValor = Nothing
        Me.txtTecleo.EstiloBorde = SicontrolesWindowsNET.eEstiloBorde.Normal
        Me.txtTecleo.FocusSelect = False
        Me.txtTecleo.Font = New System.Drawing.Font("Verdana", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTecleo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.txtTecleo.Font3D_Color = System.Drawing.Color.White
        Me.txtTecleo.ForeColorTexto = System.Drawing.Color.Lime
        Me.txtTecleo.ForeColorTextoDisabled = System.Drawing.Color.DarkGray
        Me.txtTecleo.HabilitaCursorAbajo = False
        Me.txtTecleo.HabilitaCursorArriba = False
        Me.txtTecleo.HabilitaEnter = False
        Me.txtTecleo.HabilitaTab = False
        Me.txtTecleo.HeightAutoajuste = False
        Me.txtTecleo.ImageAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.txtTecleo.ImagenAjustesLocalizacion_Boton = New System.Drawing.Point(0, 0)
        Me.txtTecleo.ImagenAjustesTamaño = New System.Drawing.Size(0, 0)
        Me.txtTecleo.InactiveBorderColor = System.Drawing.Color.Gainsboro
        Me.txtTecleo.Insert = False
        Me.txtTecleo.Location = New System.Drawing.Point(0, 0)
        Me.txtTecleo.MargenTexto = New System.Drawing.Size(1, 1)
        Me.txtTecleo.MaxLength = 50
        Me.txtTecleo.MaxLengthAutoAjuste = False
        Me.txtTecleo.MuestraFoco_Boton = True
        Me.txtTecleo.Multilinea_Boton = False
        Me.txtTecleo.Name = "txtTecleo"
        Me.txtTecleo.Obligatorio = False
        Me.txtTecleo.Parent = Nothing
        Me.txtTecleo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtTecleo.PromptChar = Global.Microsoft.VisualBasic.ChrW(95)
        Me.txtTecleo.ReadOnly = False
        Me.txtTecleo.RellenarConCaracteres = False
        Me.txtTecleo.RellenarPorDelante = False
        Me.txtTecleo.SelectionLenght_Texto = 0
        Me.txtTecleo.SelectionStart_Texto = 0
        Me.txtTecleo.Sentido_GradientMode_Boton = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.txtTecleo.SentidoEdicion = SicontrolesWindowsNET.eSentidoEdicion.Izda_Drcha
        Me.txtTecleo.SinFiltro = True
        Me.txtTecleo.Size = New System.Drawing.Size(970, 50)
        Me.txtTecleo.TabIndex = 0
        Me.txtTecleo.TablaCaracteres = ""
        Me.txtTecleo.Tag1 = Nothing
        Me.txtTecleo.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.txtTecleo.TextAlign_Boton = System.Drawing.ContentAlignment.MiddleCenter
        Me.txtTecleo.Texto_Boton = "..."
        Me.txtTecleo.Texto_Enabled = True
        Me.txtTecleo.TextoToolTip = ""
        Me.txtTecleo.TextoToolTipBoton = ""
        Me.txtTecleo.UsarToolTip = False
        Me.txtTecleo.UsarToolTipBoton = False
        Me.txtTecleo.UtilizarTablaCaracteres = False
        Me.txtTecleo.VacioValorPorDefecto = Nothing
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
        Me.Teclado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Teclado.Estilo_Boton = System.Windows.Forms.FlatStyle.Flat
        Me.Teclado.Estilo_ColorFondo = System.Drawing.SystemColors.ButtonFace
        Me.Teclado.Estilo_ColorFondo_BloqMay = System.Drawing.SystemColors.ButtonHighlight
        Me.Teclado.Estilo_ColorFondo_Boton_TextoLibre = System.Drawing.SystemColors.ButtonFace
        Me.Teclado.Estilo_ColorFondo_May = System.Drawing.SystemColors.ButtonHighlight
        Me.Teclado.FuenteBotonesEspeciales = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Teclado.FuenteBotonesTexto = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Teclado.Location = New System.Drawing.Point(0, 50)
        Me.Teclado.Name = "Teclado"
        Me.Teclado.Size = New System.Drawing.Size(970, 460)
        Me.Teclado.TabIndex = 2
        Me.Teclado.Texto_Alt = "ALT"
        Me.Teclado.Texto_Alt_Gr = "ALTGR"
        Me.Teclado.Texto_Ctrl = "CTRL"
        Me.Teclado.TextoLibre_PegarTexto = False
        Me.Teclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico
        Me.Teclado.Ver_Alt = False
        Me.Teclado.Ver_Alt_Gr = False
        Me.Teclado.Ver_Control = False
        Me.Teclado.Ver_Punto_Numerico = False
        Me.Teclado.Ver_TextoLibre = True
        Me.Teclado.VerPulsacionesTeclado = True
        '
        'timerReloj
        '
        Me.timerReloj.Interval = 1000
        '
        'frmTecladoNumerico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(970, 510)
        Me.Controls.Add(Me.Teclado)
        Me.Controls.Add(Me.txtTecleo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmTecladoNumerico"
        Me.QuitarBotonCerrar = True
        Me.QuitarControlBox = True
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmTeclado"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtTecleo As SicontrolesWindowsNET.Texto.SicoText
    Friend WithEvents Teclado As SicontrolesWindowsNET.Teclado.SICOTecladoTactil
    Friend WithEvents timerReloj As Timer
End Class
