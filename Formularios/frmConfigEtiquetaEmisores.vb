Public Class frmConfigEtiquetaEmisores



#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************        

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGIna = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGIna", Me)
        'For Each AlfGIna As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    AddHandler AlfGIna.Enter, AddressOf Me.AlfGIna_Enter
        '    AddHandler AlfGIna.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGina As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    RemoveHandler AlfGina.Enter, AddressOf Me.AlfGIna_Enter
        '    RemoveHandler AlfGina.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region



#Region "Alf"

    Private Sub Me_aAlf_SicoText_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnGotFocus

        vIndice = aAlf.Index(sender)
        Teclado.CajaTextoAsociada = aAlf(vIndice)

    End Sub

#End Region


#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'grabar
                    sbGrabar()



                Case 1 'cancelar
                    vTraspasa = ""



                Case 2 'probar impresion
                    sbGrabar()

                    '=======================================================
                    'SELECCIONAR IMPRESORA RFID
                    '=======================================================                                
                    Dim vTipoImpresora As String = ""

                    vTipoImpresora = fnSeleccionarImpresoraRFID()
                    If vTipoImpresora = "" Then Exit Sub
                    '=======================================================                                



                    '=====================================================================
                    'CREAR FICHERO ".ZPL"
                    '=====================================================================
                    Try
                        Dim vEmbalaje As Boolean = False
                        Dim vValorOA As String = "[A][O]"  'triangulo / circulo

                        If vParametro = strParametrosInicio.Embalaje Then vEmbalaje = True

                        If fnCrearEmisorZPL("Referencia", "DESCRIPCION DEL EMISOR", strTipoTag.Emisor & "00000000000", "Vatios", "Descripcion voltaje", "1234567890123", vTipoImpresora, False, vEmbalaje, vValorOA) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                            Exit Sub
                        End If

                    Catch ex As Exception
                        sbOnERROR(Name, ex.Message, "[Creando fichero '" & vTipoImpresora & ".zpl" & "'] - " & ex.ToString)
                    End Try
                    '=====================================================================

                    sbImprimirEtiquetaRFID(vTipoImpresora)

                    sbMostrarMensaje(eTipoMensaje.Info, True, "Prueba de impresión finalizada.", True, Color.Green)
                    Exit Sub
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vIndice=" & vIndice & "] - " & ex.ToString)
        End Try

        Close()

    End Sub


#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSalir = False
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            sbLeer()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Teclado.CajaTextoAsociada = aAlf(0)
        Teclado.TipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico

    End Sub

#End Region



    '==================================================================================================================



#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try


            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbGrabar()

        Try

            '===========================================================================
            'CONFIGURACION DISEÑO ETIQUETA
            '===========================================================================
            Try

                If vParametro = strParametrosInicio.Embalaje Then 'CONFIGURACIÓN ETIQUETA RFID DE EMBALAJE
                    '---- codigo ----------------
                    fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Referencia_XY, aAlf(0).Text & "," & aAlf(1).Text)
                    fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Referencia_Size, aAlf(2).Text)
                    '----------------------------

                    '---- DESCRIPCION ----------------------
                    fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Descripcion_XY, aAlf(3).Text & "," & aAlf(4).Text)
                    fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Descripcion_Size, aAlf(5).Text)
                    '---------------------------------------

                    '---- Nº serie ----------------------
                    fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.NSerie_XY, aAlf(6).Text & "," & aAlf(7).Text)
                    fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.NSerie_Size, aAlf(8).Text)
                    '---------------------------------------

                    ''---- Vatios -------------------------
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Vatios_XY)
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Vatios_Size)
                    ''-------------------------------------

                    ''---- Voltaje -------------------------
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Voltaje_XY)
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.Voltaje_Size)
                    ''-------------------------------------

                    ''---- CodBarras -------------------------
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.CodBarras_XY)
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.CodBarras_Proporcion)
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.CodBarras_Ancho)
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.CodBarras_VerTexto)
                    ''-------------------------------------

                    ''---- id adicional/opcional --------------
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.ID_AdicionalOpcional_XY)
                    'fnConfigEtiquetaEmbalajeRFID(True, eConfigEtiquetaEmbalajeRFID.ID_AdicionalOpcional_Size)
                    ''-----------------------------------------
                Else
                    '---- codigo ----------------
                    fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Referencia_XY, aAlf(0).Text & "," & aAlf(1).Text)
                    fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Referencia_Size, aAlf(2).Text)
                    '----------------------------

                    '---- DESCRIPCION ----------------------
                    fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Descripcion_XY, aAlf(3).Text & "," & aAlf(4).Text)
                    fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Descripcion_Size, aAlf(5).Text)
                    '---------------------------------------

                    '---- Nº serie ----------------------
                    fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.NSerie_XY, aAlf(6).Text & "," & aAlf(7).Text)
                    fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.NSerie_Size, aAlf(8).Text)
                    '---------------------------------------

                    ''---- Vatios -------------------------
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Vatios_XY)
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Vatios_Size)
                    ''-------------------------------------

                    ''---- Voltaje -------------------------
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Voltaje_XY)
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.Voltaje_Size)
                    ''-------------------------------------

                    ''---- CodBarras -------------------------
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.CodBarras_XY)
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.CodBarras_Proporcion)
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.CodBarras_Ancho)
                    'fnConfigEtiquetaEmisor(True, eConfigEtiquetaEmisor.CodBarras_VerTexto)
                    ''-------------------------------------
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Diseño etiqueta] - " & ex.Message)
            End Try
            '===========================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        '===========================================================================
        'CONFIGURACION DISEÑO ETIQUETA
        '===========================================================================
        Try
            If vParametro = strParametrosInicio.Embalaje Then 'CONFIGURACIÓN ETIQUETA RFID DE EMBALAJE
                '---- codigo ----------------
                Dim vXY() As String = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Referencia_XY, "50,170").Split(",")
                aAlf(0).Text = vXY(0)
                aAlf(1).Text = vXY(1)
                aAlf(2).Text = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Referencia_Size, "20")
                '----------------------------

                '---- DESCRIPCION ----------------------
                vXY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Descripcion_XY, "50,110").Split(",")
                aAlf(3).Text = vXY(0)
                aAlf(4).Text = vXY(1)
                aAlf(5).Text = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.Descripcion_Size, "40")
                '---------------------------------------

                '---- nº serie ----------------------
                vXY = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.NSerie_XY, "400,170").Split(",")
                aAlf(6).Text = vXY(0)
                aAlf(7).Text = vXY(1)
                aAlf(8).Text = fnConfigEtiquetaEmbalajeRFID(False, eConfigEtiquetaEmbalajeRFID.NSerie_Size, "25")
                '---------------------------------------
            Else
                '---- codigo ----------------
                Dim vXY() As String = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Referencia_XY, "50,0").Split(",")
                aAlf(0).Text = vXY(0)
                aAlf(1).Text = vXY(1)
                aAlf(2).Text = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Referencia_Size, "30")
                '----------------------------

                '---- DESCRIPCION ----------------------
                vXY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Descripcion_XY, "50,200").Split(",")
                aAlf(3).Text = vXY(0)
                aAlf(4).Text = vXY(1)
                aAlf(5).Text = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.Descripcion_Size, "20")
                '---------------------------------------

                '---- nº serie ----------------------
                vXY = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.NSerie_XY, "50,100").Split(",")
                aAlf(6).Text = vXY(0)
                aAlf(7).Text = vXY(1)
                aAlf(8).Text = fnConfigEtiquetaEmisor(False, eConfigEtiquetaEmisor.NSerie_Size, "48")
                '---------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Diseño etiqueta] - " & ex.Message)
        End Try
        '===========================================================================

    End Sub


#End Region



End Class
