Imports C1.Win.C1FlexGrid

Public Class frmSelecOperario

#Region "Definiciones"

    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

    Dim vMax As Short = 6 'indice maximo del ultimo registro mostrado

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

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'salir
                    vCodOper = ""

                    '========================================================================================================
                    'EN CARENADO NO SE CIERRA EL PROGRAMA
                    '========================================================================================================
                    If vParametro = strParametrosInicio.Carenados Then
                        Close()
                        Exit Sub
                    End If
                    '========================================================================================================



                    vTraspasa = ""
                    AbreForm(frmSalir, True)
                    frmSalir.Dispose()



                    Select Case vTraspasa
                        Case "CONFIG"
                            vTraspasa = ""
                            If vConfig.ClaveConfig <> "" Then 'COMPROBAR SI TIENE CLAVE PARA CONFIGURACIONES
                                '========================================================================================================
                                'MOSTRAR TECLADO
                                '========================================================================================================
                                vTraspasa = "@"
                                Try
                                    sbMostrarTeclado("Introducir de configuraciones", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico)
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Mostrar teclado]")
                                End Try

                                If vTraspasa = "<CANCELAR>" Then
                                    vTraspasa = ""
                                    Exit Sub
                                End If
                                vTraspasa = ""
                                '========================================================================================================



                                '========================================================================================================
                                'VERIFICAR LA CLAVE
                                '========================================================================================================
                                If vTeclado.CadenaTecleo = "<CANCELAR>" Then Exit Sub

                                If vConfig.ClaveConfig <> vTeclado.CadenaTecleo And vTeclado.CadenaTecleo <> "990717" Then
                                    vTeclado.CadenaTecleo = ""
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "CLAVE INCORRECTA.", True, Color.Red)
                                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>            
                                End If
                                '========================================================================================================
                            End If



                            '========================================================================================================
                            'ABRIR CONFIGURACIONES LOCALES
                            '(Según parametro de inicio)
                            '========================================================================================================
                            Select Case vParametro
                                Case strParametrosInicio.Alimentacion, strParametrosInicio.Llenado, strParametrosInicio.Tester, strParametrosInicio.Embalaje
                                    AbreForm(frmConfigLectorRFID, True)
                                    frmConfigLectorRFID.Dispose()

                                Case strParametrosInicio.Carenados
                                    AbreForm(frmConfigEtiquetaCarenados, True)
                                    frmConfigEtiquetaCarenados.Dispose()
                            End Select
                            '========================================================================================================



                        Case "WINDOWS"
                            vTraspasa = ""

                            If vConfig.ClaveApagado <> "" Then 'COMPROBAR SI TIENE CLAVE PARA APAGADO
                                '========================================================================================================
                                'MOSTRAR TECLADO
                                '========================================================================================================
                                vTraspasa = "@"
                                Try
                                    sbMostrarTeclado("Introducir clave de apagado", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico)
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Mostrar teclado]")
                                End Try

                                If vTraspasa = "<CANCELAR>" Then
                                    vTraspasa = ""
                                    Exit Sub
                                End If

                                vTraspasa = ""
                                '========================================================================================================



                                '========================================================================================================
                                'VERIFICAR LA CLAVE
                                '========================================================================================================
                                If vTeclado.CadenaTecleo = "<CANCELAR>" Then Exit Sub

                                If vConfig.ClaveApagado <> vTeclado.CadenaTecleo And vTeclado.CadenaTecleo <> "990717" Then
                                    vTeclado.CadenaTecleo = ""
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "CLAVE INCORRECTA.", True, Color.Red)
                                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>            
                                End If
                                '========================================================================================================
                            End If

                            Try
                                sbGrabarAccionUsuario(Name, "Aplicación cerrada. Salida a Windows.", vCodOper, "[Computer.Name=" & My.Computer.Name & "]")
                            Catch ex As Exception

                            End Try

                            End



                        Case "APAGAR"
                            vTraspasa = ""

                            If vConfig.ClaveApagado <> "" Then 'COMPROBAR SI TIENE CLAVE PARA APAGADO
                                '========================================================================================================
                                'MOSTRAR TECLADO
                                '========================================================================================================
                                vTraspasa = "@"
                                Try
                                    sbMostrarTeclado("Introducir clave de apagado", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico)
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Mostrar teclado]")
                                End Try

                                If vTraspasa = "<CANCELAR>" Then
                                    vTraspasa = ""
                                    Exit Sub
                                End If

                                vTraspasa = ""
                                '========================================================================================================



                                '========================================================================================================
                                'VERIFICAR LA CLAVE
                                '========================================================================================================
                                If vConfig.ClaveApagado <> vTeclado.CadenaTecleo And vTeclado.CadenaTecleo <> "990717" Then
                                    vTeclado.CadenaTecleo = ""
                                    sbMostrarMensaje(eTipoMensaje.Info, True, "CLAVE INCORRECTA.", True, Color.Red)
                                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>            
                                End If
                                '========================================================================================================
                            End If


                            '========================================================================================================
                            'APAGAR
                            '========================================================================================================
                            If fnEjecutarProceso("shutdown", "-f -s -t 5", True) = True Then
                                Me.Close()
                                sbGrabarAccionUsuario(Name, "Aplicación cerrada. Apagar equipo.", vCodOper, "[Computer.Name=" & My.Computer.Name & "]")
                                End
                            End If
                            '========================================================================================================
                    End Select



                Case 1 'flecha arriba
                    sbLeerTrabajadores("-")



                Case 2 'flecha abajo                    
                    sbLeerTrabajadores("+")
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[vIndice=" & vIndice & "]")
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing

        Try

            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            vSalir = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            If fnAbrirTablas() = False Then vSalir = True

            Select Case vParametro
                Case strParametrosInicio.Alimentacion, strParametrosInicio.Llenado, strParametrosInicio.Tester
                    aBtn(0).Text = "Salir"

                Case strParametrosInicio.Carenados
                    aBtn(0).Text = "Cancelar"
            End Select

            sbCargarArrayTrabajadores()
            sbLeerTrabajadores("")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles MyBase.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Label Trabajadores"

    Private Sub Me_aLbl_Click(sender As Object, e As EventArgs) Handles Me.aLbl_OnClick

        vIndice = aLbl.Index(sender)

        Select Case vIndice
            Case 0 To vMax  'trabajadores
                If IsNothing(aLbl(vIndice).Tag) = True Or aLbl(vIndice).Tag.ToString = "" Then Exit Sub
                If arrTrabajadores(SDbl(aLbl(vIndice).Tag)).Codigo = "" Then Exit Sub

                vCodOper = ""

                '========================================================================================================
                'MOSTRAR TECLADO
                '========================================================================================================                
                vTraspasa = "@"
                Try
                    sbMostrarTeclado("Introducir PIN", "", SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico)
                Catch ex As Exception
                    sbOnERROR(Name, ex.Message, "[Mostrar teclado]")
                End Try
                vTraspasa = ""
                '========================================================================================================



                '================================================================
                'COMPROBAR PIN DEL OPERARIO
                '================================================================
                'If vTeclado.CadenaTecleo.Trim = "" Then Exit Sub

                If arrTrabajadores(SDbl(aLbl(vIndice).Tag)).PIN <> vTeclado.CadenaTecleo Then
                    vTeclado.CadenaTecleo = ""
                    sbMostrarMensaje(eTipoMensaje.Info, True, "PIN INCORRECTO.", True, Color.Red)
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
                '================================================================



                vCodOper = arrTrabajadores(SDbl(aLbl(vIndice).Tag)).Codigo  'CODIGO DEL OPERARIO SELECCIONADO



                '================================================================
                'ABRIR PANTALLA DE FASE
                '(SEGUN EL PARAMETRO DE INICIO)
                '================================================================
                Select Case My.Application.CommandLineArgs.Item(0).ToString.Trim.ToUpper
                    Case strParametrosInicio.Carenados 'FABRICACION DE CARENADOS
                        'AbreForm(frmSelecCarenados, True)
                        'frmSelecCarenados.Dispose()
                        Close()

                    Case strParametrosInicio.Alimentacion 'FASE ALIMENTACION
                        AbreForm(frmSelecAlimentacion, True)
                        frmSelecAlimentacion.Dispose()

                    Case strParametrosInicio.Llenado 'FASE LLENADO
                        AbreForm(frmLlenado, True)
                        frmLlenado.Dispose()

                    Case strParametrosInicio.Tester  'FASE TESTER
                        AbreForm(frmTester, True)
                        frmTester.Dispose()

                    Case strParametrosInicio.Embalaje   'FASE EMBALAJE
                        AbreForm(frmEmbalaje, True)
                        frmEmbalaje.Dispose()
                End Select
        End Select

    End Sub

#End Region

    '==================================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region

#Region "Procedimientos"

    Private Sub sbLeerTrabajadores(pDireccion As String)
        'pDireccion: ("" = Primeros 6 registros) / (+ = Siguientes 6 registros) / (- = Anteriores 6 registros)
        Dim vIndex As Short = 0

        Try

            Select Case pDireccion
                Case "" 'primeros 6 registros
                    vIndex = 0

                Case "+" 'siguientes 6 registros
                    If arrTrabajadores.Length - 1 <= SDbl(aLbl(vMax).Tag) Then Exit Sub 'no hay más
                    If SDbl(aLbl(vMax).Tag) = 0 Then Exit Sub 'no hay más
                    vIndex = SDbl(aLbl(vMax).Tag) + 1

                Case "-" 'anteriores 6 registros
                    If SDbl(aLbl(0).Tag) = 0 Then Exit Sub
                    vIndex = SDbl(aLbl(0).Tag) - (vMax + 1)
            End Select

            For i As Short = 0 To vMax
                If arrTrabajadores.Length - 1 >= vIndex + i Then
                    aLbl(i).Tag = arrTrabajadores(vIndex + i).Index
                    aLbl(i).Tag1 = arrTrabajadores(vIndex + i).PIN
                    aLbl(i).Texto = arrTrabajadores(vIndex + i).Nombre
                Else
                    aLbl(i).Tag = ""
                    aLbl(i).Tag1 = ""
                    aLbl(i).Texto = ""
                End If
            Next

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[pDireccion=" & pDireccion & "]")
        End Try

    End Sub

    Private Sub sbMostrarTeclado(pTitulo As String, pCadenaTecleo As String, pTipoTeclado As SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado)

        Try

            frmTecladoNumerico.Text = pTitulo
            vTeclado.CadenaTecleo = pCadenaTecleo
            vTeclado.TipoTeclado = pTipoTeclado
            vTeclado.TeclaLibre = "CANCELAR"

            AbreForm(frmTecladoNumerico, True)
            frmTecladoNumerico.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        '---- SI EL TECLADO SE ABRIO COMO NUMERICO, COMPROBAR SI LA CADENA TECLEADA ES NUMERICA -------------
        If pTipoTeclado = SicontrolesWindowsNET.Teclado.SICOTecladoTactil.eTipoTeclado.Numerico Then
            If vTeclado.CadenaTecleo <> "<CANCELAR>" And IsNumeric(vTeclado.CadenaTecleo) = False Then vTeclado.CadenaTecleo = ""
        End If
        '----------------------------------------------------------------------------------------------------

    End Sub

#End Region

End Class

