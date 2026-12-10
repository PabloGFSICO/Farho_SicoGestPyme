Public Class frmdescuentaOfertas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim vCancela_Impresion As Boolean

    Dim vSQLLectura As SqlClient.SqlDataReader


#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"
    ''    ''' <summary>
    ''    ''' Configura los eventos y los controles
    ''    ''' </summary>
    ''    ''' <remarks></remarks>
    Private Sub sbConfigurar_ArraysCtrl()
        'abtnConsulta = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("btnConsulta", Me)

        ''Botones Consulta
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    AddHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub


    '    ''' <summary>
    '    ''' Elimina los manejadores de eventos
    '    ''' </summary>
    '    ''' <remarks></remarks>
    Private Sub sbEliminar_Manejadores_Eventos()
        'RemoveHandler

        'Botones Consulta
        ' * Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each btnConsulta As SicontrolesWindowsNET.Boton.SicoBoton In abtnConsulta
        '    RemoveHandler btnConsulta.SICOBoton_OnClick, AddressOf Me.btnConsulta_Click
        'Next
    End Sub

#End Region



#Region "Alf"
    Private Sub me_aBtn_SICOBoton_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aBtn_SICOBoton_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
    End Sub


    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'serie                                                
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "001"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
                If lsTablas(iNDoc).GetEqual("Serie='" & aAlf(0).Text & "'") = True Then
                    pnSerie.Text = lsTablas(iNDoc).Fila("Letra")
                Else
                    pnSerie.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If

            Case 1 'Numero
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 2 'Sufijo
                If aAlf(vIndice).FocoSiguiente <> aCbo(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                '============================================================================================================
                'LEER OFERTA
                '============================================================================================================
                If lsTablas(iCOfe).GetEqual("Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo='" & aAlf(2).Text & "'") = False Then
                    MsgBox("Oferta no Existe.", MsgBoxStyle.Exclamation)
                    aAlf(2).Focus() : Exit Sub
                Else

                    If lsTablas(iCOfe).Fila("Situacion") <> "P" Then
                        MsgBox("Esta Oferta esta Aceptada/Rechazada.", MsgBoxStyle.Exclamation)
                        aAlf(2).Focus() : Exit Sub
                    Else
                        aAlf(0).Tag = lsTablas(iCOfe).Fila("Id")
                        If lsTablas(iCli).GetEqual("Codigo='" & lsTablas(iCOfe).Fila("Cliente").ToString & "'") = True Then
                            Desde_00.Text = lsTablas(iCli).Fila("NombreComercial").ToString
                            Desde_01.Text = lsTablas(iCli).Fila("RazonSocial").ToString
                            Desde_02.Text = lsTablas(iCli).Fila("Direccion").ToString
                            Desde_03.Text = lsTablas(iCli).Fila("CP").ToString
                            Desde_04.Text = lsTablas(iCli).Fila("Poblacion").ToString
                            Desde_05.Text = lsTablas(iCli).Fila("Provincia").ToString
                        Else
                            Desde_00.Text = ""
                            Desde_01.Text = ""
                            Desde_02.Text = ""
                            Desde_03.Text = ""
                            Desde_04.Text = ""
                            Desde_05.Text = ""
                        End If
                    End If
                End If
        End Select

    End Sub
#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Impresora
                    Descuenta_Almacen()
                    If aCbo(1).Text <> "" Then Marca_Aceptadas()

                    Me.Close()
                    Exit Sub

                Case 2 'Fin
                    vNumeroOferta = ""
                    Me.Close()
                    Exit Sub
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region





#Region "Formulario"



    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            sbEliminar_Manejadores_Eventos()
            vSQLLectura = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------

            vSalir = False
            '======================================================================================================================
            'CARGAR ALMACENES
            '======================================================================================================================
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    If lsTablas(iAlm).Fila("Actualiza") = True Then
                        aCbo(0).Items.Add(lsTablas(iAlm).Fila("Codigo") & "-" & lsTablas(iAlm).Fila("Nombre"))
                    End If
                    lsTablas(iAlm).MoveNext()
                Loop
            End If
            If aCbo(0).Items.Count > 0 Then aCbo(0).SelectedIndex = 0

            aCbo(1).Items.Add("")
            aCbo(1).Items.Add("Aceptada")
            aCbo(1).Items.Add("Aceptadas Todas las Lineas")
            aCbo(1).Items.Add("Rechazada")
            If aCbo(1).Items.Count > 0 Then aCbo(1).SelectedIndex = 0

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        Cursor = Cursors.Default

    End Sub

#End Region

    Sub Marca_Aceptadas()

        Try

            If aCbo(1).Text = "Aceptada" Then
                ' Actualizo la cabecera
                If lsTablas(iCOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Situacion='A',FechaSituacion=" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                    MsgBox("Error al actualizar la Situación en la cabecera de la Oferta." & vbCrLf & lsTablas(iCOfe).ErrorDesc, MsgBoxStyle.Critical)
                End If

            End If

            If aCbo(1).Text = "Aceptadas Todas las Lineas" Then
                ' Actualizo la cabecera
                If lsTablas(iCOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Situacion='A',FechaSituacion=" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                    MsgBox("Error al actualizar la Situación en la cabecera de la Oferta." & vbCrLf & lsTablas(iCOfe).ErrorDesc, MsgBoxStyle.Critical)
                End If

                ' Actualizo el Detalle
                If lsTablas(iDOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iDOfe).Tabla_Parseada & " SET Aceptado='1' WHERE Numero='" & aAlf(1).Text & "' and Serie='" & aAlf(0).Text & "' and sufijo='" & aAlf(2).Text & "'") = False Then
                    MsgBox("Error al actualizar la Situación en el detalle de la Oferta." & vbCrLf & lsTablas(iDOfe).ErrorDesc, MsgBoxStyle.Critical)
                End If

            End If

            If aCbo(1).Text = "Rechazada" Then
                ' Actualizo la cabecera
                If lsTablas(iCOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Situacion='R',FechaSituacion=" & fnValidaFecha(Now.Date, SentidoFecha.F_Grabar) & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                    MsgBox("Error al actualizar la Situación en la cabecera de la Oferta." & vbCrLf & lsTablas(iCOfe).ErrorDesc, MsgBoxStyle.Critical)
                End If
            End If



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub


    Sub Descuenta_Almacen()
        Dim vFiltroSQL As String = ""
        Try

            ' Descuento del Almacén
            fnAbreTablaAux(iAux1, iDOfe, Me.Name) 'Auxiliar para leer lineas
            vFiltroSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " WHERE Serie='" & aAlf(0).Text & "' AND Numero='" & aAlf(1).Text & "' AND Sufijo='" & aAlf(2).Text & "' ORDER BY Linea"
            vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vFiltroSQL)

            Try
                If IsNothing(vSQLLectura) = False Then
                    Do Until vSQLLectura.Read = False
                        'sbActualizaStock(fnLeft(aCbo(0).Text, 2), vSQLLectura("Referencia"), vSQLLectura("Unidades"), , True)
                    Loop
                    vSQLLectura.Close()
                    vSQLLectura = Nothing
                End If
            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try


            ' Actualizo la cabecera
            If lsTablas(iCOfe).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(iCOfe).Tabla_Parseada & " SET Descuenta_Almacen='True' " & " WHERE Id=" & SDbl(aAlf(0).Tag)) = False Then
                MsgBox("Error al actualizar la Situación en la cabecera de la Oferta." & vbCrLf & lsTablas(iCOfe).ErrorDesc, MsgBoxStyle.Critical)
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub




End Class