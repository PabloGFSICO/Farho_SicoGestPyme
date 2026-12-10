Imports C1.Win.C1FlexGrid

Public Class frmSelecCarenados

#Region "Definiciones"

    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

    Dim aLbCol1 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 1
    Dim aLbCol2 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 2
    Dim aLbCol3 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 3
    Dim aLbCol4 As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel) ''COLUMNA 4

    Dim vMax As Short = 5 'indice maximo del ultimo registro mostrado

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()

        aLbCol1 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol1", Me)
        For Each lbCol1 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol1
            AddHandler lbCol1.Click, AddressOf Me.LbCol1_Click
        Next

        aLbCol2 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol2", Me)
        For Each lbCol2 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol2
            AddHandler lbCol2.Click, AddressOf Me.LbCol2_Click
        Next

        aLbCol3 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol3", Me)
        For Each lbCol3 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol3
            AddHandler lbCol3.Click, AddressOf Me.LbCol3_Click
        Next

        aLbCol4 = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Etiqueta.SicoLabel)("lbCol4", Me)
        For Each lbCol4 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol4
            AddHandler lbCol4.Click, AddressOf Me.LbCol4_Click
        Next

    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()

        For Each lbCol1 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol1
            RemoveHandler lbCol1.Click, AddressOf Me.LbCol1_Click
        Next

        For Each lbCol2 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol2
            RemoveHandler lbCol2.Click, AddressOf Me.LbCol2_Click
        Next

        For Each lbCol3 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol3
            RemoveHandler lbCol3.Click, AddressOf Me.LbCol3_Click
        Next

        For Each lbCol4 As SicontrolesWindowsNET.Etiqueta.SicoLabel In aLbCol4
            RemoveHandler lbCol4.Click, AddressOf Me.LbCol4_Click
        Next

    End Sub

#End Region

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cancelar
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
                                Case strParametrosInicio.Alimentacion, strParametrosInicio.Llenado, strParametrosInicio.Tester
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

                            sbGrabarAccionUsuario(Name, "Aplicación cerrada. Salida a Windows.", vCodOper, "[Computer.Name=" & My.Computer.Name & "]")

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
                    sbLeerOrdenes("-")



                Case 2 'flecha abajo                    
                    sbLeerOrdenes("+")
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

            sbCargarArrayOrdenesCarenados()
            sbLeerOrdenes("")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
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

#Region "Label Ordenes"

    Private Sub LbCol1_Click(sender As Object, e As EventArgs)
        'COLUMNA 1

        vIndice = aLbCol1.Index(sender)

        Select Case vIndice
            Case 0 To vMax  'orden
                sbClickSeleccion(vIndice)
        End Select

    End Sub

    Private Sub LbCol2_Click(sender As Object, e As EventArgs)
        'COLUMNA 2

        vIndice = aLbCol2.Index(sender)

        Select Case vIndice
            Case 0 To vMax  'orden
                sbClickSeleccion(vIndice)
        End Select

    End Sub

    Private Sub LbCol3_Click(sender As Object, e As EventArgs)
        'COLUMNA 3

        vIndice = aLbCol3.Index(sender)

        Select Case vIndice
            Case 0 To vMax  'orden
                sbClickSeleccion(vIndice)
        End Select

    End Sub

    Private Sub LbCol4_Click(sender As Object, e As EventArgs)
        'COLUMNA 4

        vIndice = aLbCol4.Index(sender)

        Select Case vIndice
            Case 0 To vMax  'orden
                sbClickSeleccion(vIndice)
        End Select

    End Sub

#End Region

#Region "Timer"

    Private Sub timerReloj_Tick(sender As Object, e As EventArgs) Handles timerReloj.Tick

        timerReloj.Enabled = False

        '=================================================================
        'CARGAR ORDENES
        '=================================================================
        Try

            sbCargarArrayOrdenesCarenados()
            sbLeerOrdenes("")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '=================================================================

        timerReloj.Enabled = True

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

    Private Sub sbClickSeleccion(pIndex As Short)
        'EN EL lbCol1.Tag es donde guardamos el indice del array

        '============================================================================================
        'DATOS SELECCIONADOS
        '============================================================================================
        Try

            If IsNothing(aLbCol1(pIndex)) = True Or aLbCol1(pIndex).Tag.ToString = "" Then Exit Sub
            If arrAlimentacion(SDbl(aLbCol1(pIndex).Tag)).NumeroOF = "" Then Exit Sub

            vTraspasa = aLbCol1(pIndex).Tag 'se pasa el indice del array (para cargar los datos en el siguiente Form)

            'Debug.WriteLine(vTraspasa)

            'Me.Close()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '============================================================================================



        timerReloj.Enabled = False



        '=================================================================
        'ABRIR FABRICACION DE CARENADO
        '=================================================================
        Try

            AbreForm(frmFabricacionCarenado, True)
            frmFabricacionCarenado.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '=================================================================



        vTraspasa = ""



        '=================================================================
        'CARGAR ORDENES
        '=================================================================
        Try

            sbCargarArrayOrdenesCarenados()
            sbLeerOrdenes("")

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try
        '=================================================================

    End Sub

    Private Sub sbLeerOrdenes(pDireccion As String)
        'pDireccion: ("" = Primeros 6 registros) / (+ = Siguientes 6 registros) / (- = Anteriores 6 registros)
        Dim vIndex As Short = 0

        timerReloj.Enabled = True

        Try

            Select Case pDireccion
                Case "" 'primeros 6 registros
                    vIndex = 0



                Case "+" 'siguientes 6 registros
                    If arrAlimentacion.Length - 1 <= SDbl(aLbCol1(vMax).Tag) Then Exit Sub 'no hay más
                    If SDbl(aLbCol1(vMax).Tag) = 0 Then Exit Sub 'no hay más
                    vIndex = SDbl(aLbCol1(vMax).Tag) + 1



                Case "-" 'anteriores 6 registros
                    If SDbl(aLbCol1(0).Tag) = 0 Then Exit Sub
                    vIndex = SDbl(aLbCol1(0).Tag) - (vMax + 1)
            End Select



            For i As Short = 0 To vMax
                If arrAlimentacion.Length - 1 >= vIndex + i Then
                    aLbCol1(i).Tag = arrAlimentacion(vIndex + i).Index
                    aLbCol1(i).Texto = arrAlimentacion(vIndex + i).NumeroOF  'columna 1
                    aLbCol2(i).Texto = arrAlimentacion(vIndex + i).Descripcion  'columna 2
                    aLbCol3(i).Texto = ""
                    aLbCol4(i).Texto = ""

                    If aLbCol1(i).Texto <> "" Then
                        aLbCol3(i).Texto = arrAlimentacion(vIndex + i).Cantidad   'columna 3
                        aLbCol4(i).Texto = arrAlimentacion(vIndex + i).Alimentadas   'columna 4
                    End If
                Else
                    aLbCol1(i).Tag = ""
                    aLbCol1(i).Texto = ""
                    aLbCol2(i).Texto = ""
                    aLbCol3(i).Texto = ""
                    aLbCol4(i).Texto = ""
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

