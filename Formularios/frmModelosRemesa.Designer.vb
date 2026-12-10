<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmModelosRemesa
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmModelosRemesa))
        Me.CboModelo = New SicontrolesWindowsNET.Combos.SicoComboBox()
        Me.chkAdeudo = New SicontrolesWindowsNET.CheckBox.SicoCheck()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.SuspendLayout()
        '
        'CboModelo
        '
        Me.CboModelo.BackColor = System.Drawing.Color.White
        Me.CboModelo.BorderColor = System.Drawing.Color.Black
        Me.CboModelo.Control_Foco = Nothing
        Me.CboModelo.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.CboModelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboModelo.EspecialTecla = 0
        Me.CboModelo.EspecialValor = Nothing
        Me.CboModelo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CboModelo.FocusSelect = True
        Me.CboModelo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboModelo.FormattingEnabled = True
        Me.CboModelo.HabilitaCursorAbajo = False
        Me.CboModelo.HabilitaCursorArriba = True
        Me.CboModelo.HabilitaEnter = True
        Me.CboModelo.HabilitaTab = True
        Me.CboModelo.Items.AddRange(New Object() {""})
        Me.CboModelo.Location = New System.Drawing.Point(38, 42)
        Me.CboModelo.MaxDropDownItems = 12
        Me.CboModelo.Name = "CboModelo"
        Me.CboModelo.Orden = Nothing
        Me.CboModelo.PermitirEscribir = True
        Me.CboModelo.Size = New System.Drawing.Size(219, 21)
        Me.CboModelo.TabIndex = 5
        Me.CboModelo.Tag1 = Nothing
        Me.CboModelo.Texto = ""
        '
        'chkAdeudo
        '
        Me.chkAdeudo.Activo = True
        Me.chkAdeudo.Ajustar_Check_Texto = False
        Me.chkAdeudo.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.chkAdeudo.Aplicar_Borde3D = False
        Me.chkAdeudo.AplicarBackColorDisble = False
        Me.chkAdeudo.AplicarDegradado = False
        Me.chkAdeudo.AplicarDegradadoFondo = False
        Me.chkAdeudo.BackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.chkAdeudo.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.chkAdeudo.CambioSentidoDegradado = 0
        Me.chkAdeudo.CentrarCheckConTexto = False
        Me.chkAdeudo.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkAdeudo.CheckAnchoCircle = 1
        Me.chkAdeudo.CheckAplicarBackColorDisable = False
        Me.chkAdeudo.CheckBackColorDisable = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.chkAdeudo.CheckBorderColor = System.Drawing.Color.Black
        Me.chkAdeudo.CheckColor = System.Drawing.Color.White
        Me.chkAdeudo.CheckColorDegradadoFin = System.Drawing.Color.Red
        Me.chkAdeudo.CheckColorDegradadoIni = System.Drawing.Color.White
        Me.chkAdeudo.Checked = False
        Me.chkAdeudo.CheckFocusCircle = System.Drawing.Color.Black
        Me.chkAdeudo.CheckFocusColor = System.Drawing.Color.Red
        Me.chkAdeudo.CheckHoverColor = System.Drawing.Color.Gray
        Me.chkAdeudo.CheckStyle = SicontrolesWindowsNET.eCheckStyle.Normal
        Me.chkAdeudo.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.chkAdeudo.Color_Degradado_Ini = System.Drawing.Color.White
        Me.chkAdeudo.Color_Solido = System.Drawing.SystemColors.Control
        Me.chkAdeudo.Control_Foco = Nothing
        Me.chkAdeudo.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.chkAdeudo.DownPicture = Nothing
        Me.chkAdeudo.EfectoBordeHover_Check = SicontrolesWindowsNET.eEfectoBordeHover.Defecto
        Me.chkAdeudo.EspecialTecla = 0
        Me.chkAdeudo.EspecialValor = Nothing
        Me.chkAdeudo.Estilo_Check = SicontrolesWindowsNET.CheckShape.Plano
        Me.chkAdeudo.EtiquetaEscalarPicture = False
        Me.chkAdeudo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAdeudo.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.chkAdeudo.Font3D_Color = System.Drawing.Color.White
        Me.chkAdeudo.ForeColorDisable = System.Drawing.Color.Gray
        Me.chkAdeudo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.chkAdeudo.HabilitaCursorAbajo = True
        Me.chkAdeudo.HabilitaCursorArriba = True
        Me.chkAdeudo.HabilitaEnter = True
        Me.chkAdeudo.HabilitaTab = True
        Me.chkAdeudo.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkAdeudo.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.chkAdeudo.Location = New System.Drawing.Point(56, 85)
        Me.chkAdeudo.MostrarHoverColor = True
        Me.chkAdeudo.Multilinea = False
        Me.chkAdeudo.Name = "chkAdeudo"
        Me.chkAdeudo.Orden = Nothing
        Me.chkAdeudo.Sentido_Degradado = System.Drawing.Drawing2D.LinearGradientMode.Horizontal
        Me.chkAdeudo.Size = New System.Drawing.Size(157, 29)
        Me.chkAdeudo.TabIndex = 6
        Me.chkAdeudo.Tag1 = Nothing
        Me.chkAdeudo.Tamano_Check = New System.Drawing.Size(16, 16)
        Me.chkAdeudo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkAdeudo.Texto = "Adeudos Financiados"
        Me.chkAdeudo.UpPicture = Nothing
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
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
        Me.Btn_00.EfectoHoverDefecto = True
        Me.Btn_00.EfectoPresionadoDefecto = True
        Me.Btn_00.EspecialTecla = 0
        Me.Btn_00.EspecialValor = Nothing
        Me.Btn_00.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.Btn_00.Font3D_Color = System.Drawing.Color.White
        Me.Btn_00.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_00.HabilitaCursorAbajo = True
        Me.Btn_00.HabilitaCursorArriba = True
        Me.Btn_00.HabilitaEnter = False
        Me.Btn_00.HabilitaTab = True
        Me.Btn_00.Image = CType(resources.GetObject("Btn_00.Image"), System.Drawing.Image)
        Me.Btn_00.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_00.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.Btn_00.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.Btn_00.Location = New System.Drawing.Point(80, 133)
        Me.Btn_00.MuestraFoco = True
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(117, 47)
        Me.Btn_00.TabIndex = 18040
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_00.Text = "&Aceptar"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'frmModelosRemesa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 207)
        Me.Controls.Add(Me.Btn_00)
        Me.Controls.Add(Me.chkAdeudo)
        Me.Controls.Add(Me.CboModelo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmModelosRemesa"
        Me.Text = "Modelos CSB"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents CboModelo As SicontrolesWindowsNET.Combos.SicoComboBox
    Friend WithEvents chkAdeudo As SicontrolesWindowsNET.CheckBox.SicoCheck
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
End Class
