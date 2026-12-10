<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBorrarFrasCobradas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmBorrarFrasCobradas))
        Me.CboAnios = New SicontrolesWindowsNET.Combos.SicoComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Btn_00 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.btn_01 = New SicontrolesWindowsNET.Boton.SicoBoton()
        Me.SicoPanel1 = New SicontrolesWindowsNET.Panel.SicoPanel()
        Me.lblMsg = New SicontrolesWindowsNET.Etiqueta.SicoLabel()
        Me.SuspendLayout()
        '
        'CboAnios
        '
        Me.CboAnios.BackColor = System.Drawing.Color.White
        Me.CboAnios.BorderColor = System.Drawing.Color.Black
        Me.CboAnios.Control_Foco = Nothing
        Me.CboAnios.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.CboAnios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboAnios.EspecialTecla = 0
        Me.CboAnios.EspecialValor = Nothing
        Me.CboAnios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CboAnios.FocusSelect = True
        Me.CboAnios.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAnios.FormattingEnabled = True
        Me.CboAnios.HabilitaCursorAbajo = False
        Me.CboAnios.HabilitaCursorArriba = True
        Me.CboAnios.HabilitaEnter = True
        Me.CboAnios.HabilitaTab = True
        Me.CboAnios.Items.AddRange(New Object() {""})
        Me.CboAnios.Location = New System.Drawing.Point(185, 108)
        Me.CboAnios.MaxDropDownItems = 12
        Me.CboAnios.Name = "CboAnios"
        Me.CboAnios.Orden = Nothing
        Me.CboAnios.PermitirEscribir = True
        Me.CboAnios.Size = New System.Drawing.Size(74, 21)
        Me.CboAnios.TabIndex = 18039
        Me.CboAnios.Tag1 = Nothing
        Me.CboAnios.Texto = ""
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(99, 108)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 21)
        Me.Label3.TabIndex = 18040
        Me.Label3.Text = "Año"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Btn_00
        '
        Me.Btn_00.Ajustar_Texto_Imagen = False
        Me.Btn_00.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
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
        Me.Btn_00.Color_Borde_Hover_Claro = System.Drawing.Color.White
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
        Me.Btn_00.Color_Solido = System.Drawing.SystemColors.Control
        Me.Btn_00.ColorFuente = System.Drawing.Color.Black
        Me.Btn_00.Control_Foco = Nothing
        Me.Btn_00.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.Btn_00.Cursor = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.Btn_00.Dibujar_Efecto_Hover = False
        Me.Btn_00.Dibujar_Efecto_Presionado = True
        Me.Btn_00.DibujarBorde = False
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
        Me.Btn_00.Location = New System.Drawing.Point(67, 180)
        Me.Btn_00.MuestraFoco = False
        Me.Btn_00.Multilinea = False
        Me.Btn_00.Name = "Btn_00"
        Me.Btn_00.Orden = Nothing
        Me.Btn_00.OutlookBar_AlineacionDerecha = False
        Me.Btn_00.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Btn_00.Size = New System.Drawing.Size(112, 51)
        Me.Btn_00.TabIndex = 18041
        Me.Btn_00.Tag1 = Nothing
        Me.Btn_00.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.Btn_00.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.Btn_00.Text = "&Ejecutar"
        Me.Btn_00.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.Btn_00.Texto2 = ""
        Me.Btn_00.TextoArribaAbajo = False
        Me.Btn_00.UseVisualStyleBackColor = False
        '
        'btn_01
        '
        Me.btn_01.Ajustar_Texto_Imagen = False
        Me.btn_01.AjustesLocalizacionTexto = New System.Drawing.Point(10, 0)
        Me.btn_01.BCargando = False
        Me.btn_01.BevelWidth = 1
        Me.btn_01.BotonEscalarPicture = False
        Me.btn_01.botonForma = SicontrolesWindowsNET.BtnShape.Rectangular
        Me.btn_01.botonXPEstilo = SicontrolesWindowsNET.XPStyle.Silver
        Me.btn_01.CambioSentidoDegradado = 0
        Me.btn_01.Check_Align = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_01.Check_Checked = False
        Me.btn_01.Check_Margenes = New System.Drawing.Point(2, 2)
        Me.btn_01.Check_Size = New System.Drawing.Size(32, 32)
        Me.btn_01.Check_Usar = False
        Me.btn_01.Color_Borde_Hover_Claro = System.Drawing.Color.White
        Me.btn_01.Color_Borde_Hover_Oscuro = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btn_01.Color_Borde_Hover_Plano = System.Drawing.Color.Gray
        Me.btn_01.Color_Borde_Plano = System.Drawing.Color.Black
        Me.btn_01.Color_Borde_Presionado = System.Drawing.Color.FromArgb(CType(CType(137, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btn_01.Color_Focus_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btn_01.Color_Focus_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btn_01.Color_Focus_Plano = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btn_01.Color_Hover_Office_Borde = System.Drawing.Color.DarkBlue
        Me.btn_01.Color_Hover_Office_Fin = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btn_01.Color_Hover_Office_Ini = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.btn_01.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.btn_01.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.btn_01.Color_Press_Office = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.btn_01.Color_Solido = System.Drawing.SystemColors.Control
        Me.btn_01.ColorFuente = System.Drawing.Color.Black
        Me.btn_01.Control_Foco = Nothing
        Me.btn_01.Control_Foco_Opciones = SicontrolesWindowsNET.eOpcionesFocosEventos.Siguiente_Tabulacion
        Me.btn_01.Cursor = System.Windows.Forms.Cursors.Default
        Me.btn_01.Cursor_Boton = System.Windows.Forms.Cursors.Default
        Me.btn_01.Dibujar_Efecto_Hover = False
        Me.btn_01.Dibujar_Efecto_Presionado = True
        Me.btn_01.DibujarBorde = False
        Me.btn_01.EfectoHoverDefecto = True
        Me.btn_01.EfectoPresionadoDefecto = True
        Me.btn_01.EspecialTecla = 0
        Me.btn_01.EspecialValor = Nothing
        Me.btn_01.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_01.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.btn_01.Font3D_Color = System.Drawing.Color.White
        Me.btn_01.FuenteTexto2 = New System.Drawing.Font("Verdana", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_01.HabilitaCursorAbajo = True
        Me.btn_01.HabilitaCursorArriba = True
        Me.btn_01.HabilitaEnter = False
        Me.btn_01.HabilitaTab = True
        Me.btn_01.Image = CType(resources.GetObject("btn_01.Image"), System.Drawing.Image)
        Me.btn_01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_01.ImagenAjustesLocalizacion = New System.Drawing.Point(5, 0)
        Me.btn_01.ImagenAjustesTamaño = New System.Drawing.Size(16, 16)
        Me.btn_01.Location = New System.Drawing.Point(185, 180)
        Me.btn_01.MuestraFoco = False
        Me.btn_01.Multilinea = False
        Me.btn_01.Name = "btn_01"
        Me.btn_01.Orden = Nothing
        Me.btn_01.OutlookBar_AlineacionDerecha = False
        Me.btn_01.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.btn_01.Size = New System.Drawing.Size(112, 51)
        Me.btn_01.TabIndex = 18042
        Me.btn_01.Tag1 = Nothing
        Me.btn_01.TamCajaEnter = New System.Drawing.SizeF(43.92252!, 13.82519!)
        Me.btn_01.TamCajaEnterRc = New System.Drawing.Rectangle(8, 10, 48, 13)
        Me.btn_01.Text = "&Salir"
        Me.btn_01.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.MiddleCenter
        Me.btn_01.Texto2 = ""
        Me.btn_01.TextoArribaAbajo = False
        Me.btn_01.UseVisualStyleBackColor = False
        '
        'SicoPanel1
        '
        Me.SicoPanel1.Ajustar_Fondo = False
        Me.SicoPanel1.Ajustar_Texto_Imagen = False
        Me.SicoPanel1.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.SicoPanel1.AutoCentrado = False
        Me.SicoPanel1.BCargando = False
        Me.SicoPanel1.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel1.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.SicoPanel1.BevelWidth = 0
        Me.SicoPanel1.Color_Form_Fin = System.Drawing.Color.FromArgb(CType(CType(166, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.SicoPanel1.Color_Form_Ini = System.Drawing.SystemColors.ActiveCaption
        Me.SicoPanel1.Color_Personalizado_Fin = System.Drawing.Color.White
        Me.SicoPanel1.Color_Personalizado_Ini = System.Drawing.SystemColors.ButtonFace
        Me.SicoPanel1.Color_Solido = System.Drawing.SystemColors.Control
        Me.SicoPanel1.DesvioBoton = New System.Drawing.Size(7, 7)
        Me.SicoPanel1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.SicoPanel1.Font3D_Color = System.Drawing.Color.Empty
        Me.SicoPanel1.FontCaption = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FontCaption_Color = System.Drawing.Color.White
        Me.SicoPanel1.FontTextSimilForm = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SicoPanel1.FormAlCaption = SicontrolesWindowsNET.eFormAlCaption.CapForm_Izquierda
        Me.SicoPanel1.FormAnchoBarra = 20
        Me.SicoPanel1.FormBotonCerrar = False
        Me.SicoPanel1.FormPosBarra = SicontrolesWindowsNET.eFormPosBarra.BarraForm_Arriba
        Me.SicoPanel1.GradosGiro_Texto = 0!
        Me.SicoPanel1.ImageAlign = System.Drawing.ContentAlignment.TopRight
        Me.SicoPanel1.Location = New System.Drawing.Point(13, 12)
        Me.SicoPanel1.Multilinea = True
        Me.SicoPanel1.Name = "SicoPanel1"
        Me.SicoPanel1.Padding = New System.Windows.Forms.Padding(1)
        Me.SicoPanel1.Personalizado = Nothing
        Me.SicoPanel1.Sentido_GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.SicoPanel1.SimilForm = False
        Me.SicoPanel1.Size = New System.Drawing.Size(347, 71)
        Me.SicoPanel1.StreechImagen = False
        Me.SicoPanel1.TabIndex = 18043
        Me.SicoPanel1.TamañoImagen = New System.Drawing.Size(16, 16)
        Me.SicoPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SicoPanel1.TextAlign_AjustaBoton = System.Drawing.ContentAlignment.TopCenter
        Me.SicoPanel1.Texto = "Este Proceso Borra de la Gestión de Facturas Pendientes de Cobros las Facturas qu" &
    "e ya han sido cobradas"
        Me.SicoPanel1.Texto_SimilForm = ""
        Me.SicoPanel1.Timer_Activo = False
        Me.SicoPanel1.Timer_Tiempo = 500
        Me.SicoPanel1.XPEstilo = SicontrolesWindowsNET.XPStyle.Solid
        '
        'lblMsg
        '
        Me.lblMsg.Ajustar_Texto_Imagen = False
        Me.lblMsg.AjustesLocalizacionTexto = New System.Drawing.Point(0, 0)
        Me.lblMsg.Aplicar_Borde3D = False
        Me.lblMsg.AplicarDegradado = False
        Me.lblMsg.BevelExterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lblMsg.BevelInterno = SicontrolesWindowsNET.eBevelPanel.Bevel_Ninguno
        Me.lblMsg.BevelWidth = 1
        Me.lblMsg.BorderColor = System.Drawing.Color.Black
        Me.lblMsg.BorderColor_3D_Abajo = System.Drawing.Color.Black
        Me.lblMsg.BorderColor_3D_Arriba = System.Drawing.Color.Black
        Me.lblMsg.BorderColor_3D_Derecha = System.Drawing.Color.Black
        Me.lblMsg.BorderColor_3D_Izquierda = System.Drawing.Color.Black
        Me.lblMsg.BorderStyle = System.Windows.Forms.Border3DStyle.Flat
        Me.lblMsg.Color_Degradado_Fin = System.Drawing.SystemColors.Control
        Me.lblMsg.Color_Degradado_Ini = System.Drawing.Color.White
        Me.lblMsg.Color_Solido = System.Drawing.SystemColors.Control
        Me.lblMsg.EspecialTecla = 0
        Me.lblMsg.EspecialValor = Nothing
        Me.lblMsg.EtiquetaEscalarPicture = False
        Me.lblMsg.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsg.Font3D = SicontrolesWindowsNET.eFont3D.Font3DNone
        Me.lblMsg.Font3D_Color = System.Drawing.Color.White
        Me.lblMsg.Forma_Etiqueta = SicontrolesWindowsNET.eTipoLabel.Label_Personalizada
        Me.lblMsg.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.lblMsg.HabilitaCursorAbajo = True
        Me.lblMsg.HabilitaCursorArriba = True
        Me.lblMsg.HabilitaEnter = True
        Me.lblMsg.HabilitaTab = False
        Me.lblMsg.ImagenAjustesLocalizacion = New System.Drawing.Point(0, 0)
        Me.lblMsg.Location = New System.Drawing.Point(18, 138)
        Me.lblMsg.Mascara = ""
        Me.lblMsg.Multilinea = False
        Me.lblMsg.Name = "lblMsg"
        Me.lblMsg.Orden = Nothing
        Me.lblMsg.OrientacionLabel = SicontrolesWindowsNET.eOrientacionLabel.Horizontal
        Me.lblMsg.Size = New System.Drawing.Size(339, 30)
        Me.lblMsg.TabIndex = 18044
        Me.lblMsg.Tag1 = Nothing
        Me.lblMsg.TagObject = Nothing
        Me.lblMsg.TagObjectSize = Nothing
        Me.lblMsg.TamanoImagen = New System.Drawing.Size(10, 10)
        Me.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblMsg.Texto = "Eliminando Facturas y Cobros"
        Me.lblMsg.TextoToolTip = ""
        Me.lblMsg.UsarToolTip = False
        Me.lblMsg.VerCero = False
        '
        'FrmBorrarFrasCobradas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(375, 243)
        Me.Controls.Add(Me.lblMsg)
        Me.Controls.Add(Me.SicoPanel1)
        Me.Controls.Add(Me.btn_01)
        Me.Controls.Add(Me.Btn_00)
        Me.Controls.Add(Me.CboAnios)
        Me.Controls.Add(Me.Label3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmBorrarFrasCobradas"
        Me.Text = "Borrar Facturas Cobradas"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CboAnios As SicontrolesWindowsNET.Combos.SicoComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Btn_00 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents btn_01 As SicontrolesWindowsNET.Boton.SicoBoton
    Friend WithEvents SicoPanel1 As SicontrolesWindowsNET.Panel.SicoPanel
    Friend WithEvents lblMsg As SicontrolesWindowsNET.Etiqueta.SicoLabel
End Class
