Public Class frmConfigEtiquetaAluminios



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

                '---- codigo ----------------                
                fnConfigEtiquetaAluminio(True, eConfigEtiquetaAluminio.Codigo_XY, aAlf(0).Text & "," & aAlf(1).Text)
                fnConfigEtiquetaAluminio(True, eConfigEtiquetaAluminio.Codigo_Size, aAlf(2).Text)
                '----------------------------

                '---- codigo INVERTIDO ----------------                
                fnConfigEtiquetaAluminio(True, eConfigEtiquetaAluminio.CodigoInv_XY, aAlf(6).Text & "," & aAlf(7).Text)
                '----------------------------

                '---- DESCRIPCION ----------------------
                fnConfigEtiquetaAluminio(True, eConfigEtiquetaAluminio.Texto_XY, aAlf(3).Text & "," & aAlf(4).Text)
                fnConfigEtiquetaAluminio(True, eConfigEtiquetaAluminio.Texto_Size, aAlf(5).Text)
                '---------------------------------------

            Catch ex As Exception
                sbOnERROR(Name, ex.Message, "[Diseño etiqueta] - " & ex.ToString)
            End Try
            '===========================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        Close()

    End Sub

    Private Sub sbLeer()

        '===========================================================================
        'CONFIGURACION DISEÑO ETIQUETA
        '===========================================================================
        Try
            '---- codigo ----------------
            Dim vXY() As String = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Codigo_XY).Split(",")
            aAlf(0).Text = vXY(0)
            aAlf(1).Text = vXY(1)
            aAlf(2).Text = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Codigo_Size)
            '----------------------------

            '---- CODIGO INVERTIDO ----------------------
            vXY = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.CodigoInv_XY).Split(",")
            aAlf(6).Text = vXY(0)
            aAlf(7).Text = vXY(1)
            '---------------------------------------

            '---- DESCRIPCION ----------------------
            vXY = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Texto_XY).Split(",")
            aAlf(3).Text = vXY(0)
            aAlf(4).Text = vXY(1)
            aAlf(5).Text = fnConfigEtiquetaAluminio(False, eConfigEtiquetaAluminio.Texto_Size)
            '---------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Diseño etiqueta] - " & ex.ToString)
        End Try
        '===========================================================================

    End Sub


#End Region



End Class
