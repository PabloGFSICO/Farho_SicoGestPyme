Imports C1.Win.C1FlexGrid

'Imports System.Threading.Tasks

Public Class frmFabricacionCarenado

#Region "Definiciones"


    '==========================================================================
    'Declaracion de los arrays para los controles
    '==========================================================================
    Dim vIndice As Short
    '==========================================================================

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()


    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()


    End Sub

#End Region

#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try

            Select Case vIndice
                Case 0 'cancelar
                    vTraspasa = ""
                    sbCerrar()



                Case 1, 2 'fabricar +1 / +4                    
                    '                    If MsgBox(lbModelo.Text & vbCrLf & vbCrLf & "¿ FABRICAR +1 ?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    Dim vFabricar As Short = 0

                    If vIndice = 1 Then
                        vFabricar = 1 'fabricar +1
                    Else
                        vFabricar = 4 'fabricar +4
                    End If



                    '---- COMPROBAR UNIDADES RESTANTES --------------------------
                    If SDbl(lbUniResto.Text) < vFabricar Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "No se pueden fabricar " & vFabricar & " unidades." & vbCrLf & vbCrLf & "Cantidad restante inferior.", True, Color.Red)
                        Exit Sub
                    End If
                    '------------------------------------------------------------



                    '=====================================================================
                    'IDENTIFICACION DE OPERARIO
                    '=====================================================================
                    AbreForm(frmSelecOperario, True)
                    frmSelecOperario.Dispose()

                    If vCodOper = "" Then Exit Sub
                    '=====================================================================



                    sbMostrarMensaje(eTipoMensaje.Info, True, "Grabando carenado...", False, Color.Green)



                    For c As Short = 1 To vFabricar
                        '=====================================================================
                        'GRABAR REGISTRO EN CARENADOS
                        '=====================================================================
                        Dim vNSerie As String = ""
                        vNSerie = fnGrabarCarenado(vCodOper, lbModelo.Tag, lbNOrden.Text)
                        If vNSerie = "" Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar carenado.", True, Color.Red)
                            Exit Sub
                        End If
                        '=====================================================================



                        '=====================================================================
                        'GRABAR MOVIMIENTOS DE FABRICACION
                        '=====================================================================
                        'Carenado
                        If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada, lbModelo.Tag, 1, lbNOrden.Text) = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, False)
                            Exit Sub
                        End If

                        '---- movimientos del escandallo -----------------------------
                        Dim vSQL As String = "select referencia,cantidadUnidad from [" & vCodEmpre & lbNOrden.Tag & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "] where numeroOF='" & lbNOrden.Text & "'"
                        fnAbreTablaAux(iAux1, iEOF, Me.Name)

                        Try
                            lsTablas(iAux1).Lector_Cargar(vSQL)

                            If IsNothing(lsTablas(iAux1).Lector) = False Then
                                Do Until lsTablas(iAux1).Lector.Read = False
                                    fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida, lsTablas(iAux1).Lector("referencia"), lsTablas(iAux1).Lector("cantidadUnidad"), lbNOrden.Text)
                                Loop
                            End If

                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "]")
                        End Try

                        If IsNothing(lsTablas(iAux1).Lector) = False Then lsTablas(iAux1).Lector_Cerrar()
                        '-------------------------------------------------------------
                        '=====================================================================



                        '=====================================================================
                        'Actualizar "unidades fabricadas" y "Estado" en [CABECERA_OF]
                        '=====================================================================
                        If fnActualizarCabeceraOF(lbNOrden.Text, lbNOrden.Tag, "Alimentadas=Alimentadas+1, Fabricadas=Fabricadas+1, Estado=CASE WHEN Fabricadas+1>=Cantidad THEN '" & strEstadosFabricacion_Codigos.Terminado & "' ELSE '" & strEstadosFabricacion_Codigos.EnCurso & "' END") = False Then
                            sbMostrarMensaje(eTipoMensaje.Info, False)
                            Exit Sub
                        End If
                        '=====================================================================



                        lbUniAli.Text = SDbl(lbUniAli.Text) + 1
                        lbUniResto.Text = SDbl(lbUniResto.Text) - 1



                        '=====================================================================
                        'CREAR FICHERO "FRHC.ZPL"
                        '=====================================================================

                        Try
                            Dim vAñadir As Boolean = IIf(c > 1, True, False)
                            If fnCrearCarenadoZPL(lbModelo.Tag, lbModelo.Text, vNSerie, strTipoTag.Carenado, vAñadir) = False Then
                                sbMostrarMensaje(eTipoMensaje.Info, True, "Error al imprimir etiqueta.", True, Color.Red)
                                Exit Sub
                            End If
                        Catch ex As Exception
                            sbOnERROR(Name, ex.Message, "[Creando fichero '" & strTipoTag.Carenado & ".zpl" & "'] - " & ex.ToString)
                        End Try
                        '=====================================================================
                    Next



                    If vConfig.Imprimir_Etiqueta_Carenado Then 'D2-250
                        sbImprimirEtiquetaRFID(strTipoTag.Carenado)
                    End If



                    sbMostrarMensaje(eTipoMensaje.Info, False)



                    '=====================================================================
                    'COMPROBAR SI LA ORDEN ESTA COMPLETA
                    '=====================================================================
                    If SDbl(lbUniResto.Text) = 0 Then
                        vTraspasa = ""
                        sbCerrar()
                    End If
                    '=====================================================================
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



            CheckForIllegalCrossThreadCalls = False 'Permitir acceso a un control desde un subproceso distinto a aquel en que lo creó.



            If fnAbrirTablas() = False Then vSalir = True



            '======================================================================
            'MOSTRAR DATOS SELECCIONADOS
            '======================================================================
            Dim vIdx As Short = SDbl(vTraspasa) 'indice de la OF en el array

            lbNOrden.Text = arrAlimentacion(vIdx).NumeroOF
            lbNOrden.Tag = arrAlimentacion(vIdx).AñoOF 'año OF
            lbModelo.Text = arrAlimentacion(vIdx).Descripcion 'descripción del carenado
            lbModelo.Tag = arrAlimentacion(vIdx).Referencia  'referencia del carenado
            lbUniFab.Text = arrAlimentacion(vIdx).Cantidad
            lbUniAli.Text = arrAlimentacion(vIdx).Alimentadas
            lbUniResto.Text = SDbl(lbUniFab.Text) - SDbl(lbUniAli.Text)
            '======================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try



        vTraspasa = ""


    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles MyBase.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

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

    Private Sub sbCerrar()

        Close()

    End Sub

    Private Sub Btn_02_Click(sender As Object, e As EventArgs) Handles Btn_02.Click

    End Sub


#End Region



End Class


