Public Class frmsuprimefacturas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim TotalFac As Double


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

    Private Sub me_aAlf_SicoText_OnGotFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnGotFocus
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0
        Select Case vIndice
            Case 0
                Application.DoEvents()
                sbPoneBlancos()


        End Select

    End Sub


    Private Sub me_aAlf_SicoText_OnLostFocus(sender As Object, e As EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Tipo
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "F"

            Case 1 'serie                                                
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "001"
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(3, "0")
                If lsTablas(iNDocE).GetEqual("Serie='" & aAlf(vIndice).Text & "'") = True Then
                    pnSerie.Text = lsTablas(iNDocE).Fila("Letra")
                Else
                    pnSerie.Text = ""
                    aAlf(vIndice).Focus() : Exit Sub
                End If

            Case 2 'Numero
                If aAlf(vIndice).FocoSiguiente <> Foco.Handle Then Exit Sub

                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")



                '============================================================================================================ 'D1-212
                'COMPROBAR QUE LA FACTURA A ELIMINAR NO SEA FACTURA DIRECTA
                '============================================================================================================
                Dim vReg As DataRow
                Dim vFiltroTipoDoc As String = ""
                Dim vSQL As String = ""

                If aAlf(0).Text = "A" Then
                    vFiltroTipoDoc = "TipoDoc='D'"
                Else
                    vFiltroTipoDoc = "(TipoDoc='F' or TipoDoc='E')"
                End If

                vSQL = "select id from " & lsTablas(Icab).Tabla_Parseada & " where " & vFiltroTipoDoc & " AND Serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'"

                vReg = lsTablas(Icab).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    vReg = Nothing
                    MsgBox("La factura introducida es una factura directa." & vbCrLf & "(Este tipo de facturas tienen que eliminarse desde la 'Grabación de albaranes').", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If

                vReg = Nothing
                '============================================================================================================



                '============================================================================================================
                'LEO EL RECAPITULATIVO
                '============================================================================================================
                If lsTablas(Iresu).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'") = False Then
                    MsgBox("Factura/Abono no Existe.", MsgBoxStyle.Exclamation)
                    aAlf(2).Focus() : Exit Sub
                Else
                    aAlf(0).Tag = lsTablas(Iresu).Fila("Id")
                    If lsTablas(Iresu).Fila("Cliente").ToString <> "99999" Then
                        If lsTablas(iCli).GetEqual("Codigo='" & lsTablas(Iresu).Fila("Cliente").ToString & "'") = True Then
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
                    Else
                        If lsTablas(Icab).GetEqual("Factura='" & aAlf(0).Text & "' AND SerieFac='" & aAlf(1).Text & "' AND NFactura='" & aAlf(2).Text & "'") = True Then
                            Desde_00.Text = lsTablas(Icab).Fila("Nombre").ToString
                            Desde_01.Text = lsTablas(Icab).Fila("RazonSocial").ToString
                            Desde_02.Text = lsTablas(Icab).Fila("Direccion").ToString
                            Desde_03.Text = lsTablas(Icab).Fila("CP").ToString
                            Desde_04.Text = lsTablas(Icab).Fila("Poblacion").ToString
                            Desde_05.Text = lsTablas(Icab).Fila("Provincia").ToString
                        Else
                            Desde_00.Text = ""
                            Desde_01.Text = ""
                            Desde_02.Text = ""
                            Desde_03.Text = ""
                            Desde_04.Text = ""
                            Desde_05.Text = ""
                        End If
                    End If

                    If lsTablas(Iresu).Fila("Base1") + lsTablas(Iresu).Fila("Base2") + lsTablas(Iresu).Fila("Base3") <> 0 Then
                        GridIVA.set_TextMatrix(1, 0, IIf(lsTablas(Iresu).Fila("Base1") = 0, "", Format(lsTablas(Iresu).Fila("Base1"), "#,##0.00"))) 'base
                        GridIVA.set_TextMatrix(1, 1, IIf(lsTablas(Iresu).Fila("IVA1") = 0, "", Format(lsTablas(Iresu).Fila("IVA1"), "0.00"))) '%IVA
                        GridIVA.set_TextMatrix(1, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA1") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA1"), "#,##0.00"))) 'Cuota IVA
                        GridIVA.set_TextMatrix(1, 3, IIf(lsTablas(Iresu).Fila("Rec1") = 0, "", Format(lsTablas(Iresu).Fila("Rec1"), "0.00"))) '%Rec
                        GridIVA.set_TextMatrix(1, 4, IIf(lsTablas(Iresu).Fila("ImporteRec1") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec1"), "#,##0.00"))) 'Cuota REC

                        GridIVA.set_TextMatrix(2, 0, IIf(lsTablas(Iresu).Fila("Base2") = 0, "", Format(lsTablas(Iresu).Fila("Base2"), "#,##0.00"))) 'base
                        GridIVA.set_TextMatrix(2, 1, IIf(lsTablas(Iresu).Fila("IVA2") = 0, "", Format(lsTablas(Iresu).Fila("IVA2"), "0.00"))) '%IVA
                        GridIVA.set_TextMatrix(2, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA2") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA2"), "#,##0.00"))) 'Cuota IVA
                        GridIVA.set_TextMatrix(2, 3, IIf(lsTablas(Iresu).Fila("Rec2") = 0, "", Format(lsTablas(Iresu).Fila("Rec2"), "0.00"))) '%Rec
                        GridIVA.set_TextMatrix(2, 4, IIf(lsTablas(Iresu).Fila("ImporteRec2") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec2"), "#,##0.00"))) 'Cuota REC

                        GridIVA.set_TextMatrix(3, 0, IIf(lsTablas(Iresu).Fila("Base3") = 0, "", Format(lsTablas(Iresu).Fila("Base3"), "#,##0.00"))) 'base
                        GridIVA.set_TextMatrix(3, 1, IIf(lsTablas(Iresu).Fila("IVA3") = 0, "", Format(lsTablas(Iresu).Fila("IVA3"), "0.00"))) '%IVA
                        GridIVA.set_TextMatrix(3, 2, IIf(lsTablas(Iresu).Fila("ImporteIVA3") = 0, "", Format(lsTablas(Iresu).Fila("ImporteIVA3"), "#,##0.00"))) 'Cuota IVA
                        GridIVA.set_TextMatrix(3, 3, IIf(lsTablas(Iresu).Fila("Rec3") = 0, "", Format(lsTablas(Iresu).Fila("Rec3"), "0.00"))) '%Rec
                        GridIVA.set_TextMatrix(3, 4, IIf(lsTablas(Iresu).Fila("ImporteRec3") = 0, "", Format(lsTablas(Iresu).Fila("ImporteRec3"), "#,##0.00"))) 'Cuota REC

                        TotalFac = lsTablas(Iresu).Fila("ImporteNeto") + lsTablas(Iresu).Fila("ImportePortes") - lsTablas(Iresu).Fila("ImporteDto") + lsTablas(Iresu).Fila("ImporteIVA1") + lsTablas(Iresu).Fila("ImporteRec1") + lsTablas(Iresu).Fila("ImporteIVA2") + lsTablas(Iresu).Fila("ImporteRec2") + lsTablas(Iresu).Fila("ImporteIVA3") + lsTablas(Iresu).Fila("ImporteRec3") + lsTablas(Iresu).Fila("Impo_Recicla") + lsTablas(Iresu).Fila("Impo_Acumula") - lsTablas(Iresu).Fila("ImporteRet")


                    Else
                        TotalFac = lsTablas(Iresu).Fila("ImporteNeto") + lsTablas(Iresu).Fila("ImportePortes") - lsTablas(Iresu).Fila("ImporteDto")
                    End If

                    aNum(0).Text = TotalFac

                End If
        End Select

    End Sub
#End Region



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try
            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Borra Factura
                    If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() : Exit Sub

                    If MsgBox("¿Esta seguro que quiere borrar la Factura?", MsgBoxStyle.Question + vbYesNo, "Supresión de Facturas") = vbNo Then Exit Sub

                    sBborra_Facturas()
                    aAlf(0).Focus()
                    Exit Sub

                Case 2 'Fin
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

            Foco.Left = -1000000

            vSalir = False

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

    Private Sub sbPoneBlancos()

        Try

            For i As Short = 0 To aAlf.Count - 1
                aAlf(i).Text = ""
            Next

            For i As Short = 0 To aNum.Count - 1
                aNum(i).Text = ""
            Next

            aAlf(0).Tag = ""
            '---- Limpiar Grid IVAS ----
            For f As Short = 1 To 3
                For c As Short = 0 To 4
                    GridIVA.set_TextMatrix(f, c, "")
                Next
            Next
            '---------------------------
            Desde_00.Text = ""
            Desde_01.Text = ""
            Desde_02.Text = ""
            Desde_03.Text = ""
            Desde_04.Text = ""
            Desde_05.Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Sub sBborra_Facturas()

        '---- Actualizo la cabecera ---------
        Try
            If lsTablas(Icab).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Icab).Tabla_Parseada & " SET Facturado='',Factura='',SerieFac='',Letra_SerieFac='',NFactura='0',FechaFactura='0' WHERE Factura='" & aAlf(0).Text & "' and SerieFac='" & aAlf(1).Text & "' and NFactura='" & aAlf(2).Text & "'") = False Then
                MsgBox("Error al actualizar la Situación en la cabecera Albaranes." & vbCrLf & lsTablas(Icab).ErrorDesc, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "Actualizando " & lsTablas(Icab).Tabla_Parseada & " - " & ex.ToString)
        End Try
        '-------------------------------------

        '---- Elimino cabecera (por si es factura directa) -------------------
        Dim vTipoDirecta As String = IIf(aAlf(0).Text = "A", "D", "F")

        Try
            If lsTablas(Icab).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icab).Tabla_Parseada & " WHERE TipoDoc='" & vTipoDirecta & "' AND serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icab).Tabla & " eliminado.", vCodOper, "[Documento=" & vTipoDirecta & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "Borrando " & lsTablas(Icab).Tabla_Parseada & " - " & ex.ToString)
        End Try
        '-------------------------------------



        '---- Borro el Resumen de Facturación ----------
        Try
            If lsTablas(IResu).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(IResu).Tabla_Parseada & " WHERE Id='" & aAlf(0).Tag & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(IResu).Tabla & " eliminado.", vCodOper, "[Documento=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "Borrando " & lsTablas(IResu).Tabla_Parseada & " - " & ex.ToString)
        End Try
        '-------------------------------------



        '---- Borro Los Debitos --------------
        Try
            If lsTablas(Idebitos).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Idebitos).Tabla_Parseada & " WHERE Tipo_Doc='" & aAlf(0).Text & "' and Serie='" & aAlf(1).Text & "' and Numero_Ftra='" & aAlf(2).Text & "' and año='" & vAnoCurso & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Idebitos).Tabla & " eliminado.", vCodOper, "[Documento=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "Borrando " & lsTablas(Idebitos).Tabla_Parseada & " - " & ex.ToString)
        End Try
        '-------------------------------------



        '---- Borro los Cobros ------------
        Try
            If lsTablas(Icobros).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(Icobros).Tabla_Parseada & " WHERE Tipo_Ftra='" & aAlf(0).Text & "' and Serie='" & aAlf(1).Text & "' and Numero_Factura='" & aAlf(2).Text & "' and año='" & vAnoCurso & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[Documento=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "Borrando " & lsTablas(Icobros).Tabla_Parseada & " - " & ex.ToString)
        End Try
        '-------------------------------------



        '---- Borro el registro en Facturas_AEAT (Envios a SII) ----------
        Try
            If lsTablas(iFacAeat).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iFacAeat).Tabla_Parseada & " WHERE Tipo_Ftra='FV' and Numero_Ftra='" & aAlf(0).Text & aAlf(1).Text & "-" & pnSerie.Text & "/" & aAlf(2).Text & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(Icobros).Tabla & " eliminado.", vCodOper, "[Documento=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "]")
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "Borrando " & lsTablas(iFacAeat).Tabla_Parseada & " - " & ex.ToString)
        End Try
        '-------------------------------------

    End Sub

End Class