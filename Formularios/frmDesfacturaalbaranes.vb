Public Class frmDesfacturaalbaranes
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

        Try

            Select Case vIndice
                Case 0 'Tipo
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Text = "B"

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
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                    aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

                    '============================================================================================================
                    'LEEO CABECERA
                    '============================================================================================================
                    If lsTablas(Icab).GetEqual("TipoDoc='" & aAlf(0).Text & "' AND Serie='" & aAlf(1).Text & "' AND Numero='" & aAlf(2).Text & "'") = False Then
                        MsgBox("Documento no Existe.", MsgBoxStyle.Exclamation)
                        aAlf(2).Focus() : Exit Sub
                    Else
                        If lsTablas(Icab).Fila("NFactura") = 0 Then
                            MsgBox("El albarán '" & aAlf(0).Text & "-" & aAlf(1).Text & "-" & pnSerie.Text & "/" & aAlf(2).Text & "' no esta facturado.", MsgBoxStyle.Information)
                            aAlf(0).Focus()
                            Exit Sub
                        End If

                        aAlf(0).Tag = lsTablas(Icab).Fila("Id")
                        Desde_00.Text = lsTablas(Icab).Fila("Nombre").ToString
                        Desde_01.Text = lsTablas(Icab).Fila("RazonSocial").ToString
                        Desde_02.Text = lsTablas(Icab).Fila("Direccion").ToString
                        Desde_03.Text = lsTablas(Icab).Fila("CP").ToString
                        Desde_04.Text = lsTablas(Icab).Fila("Poblacion").ToString
                        Desde_05.Text = lsTablas(Icab).Fila("Provincia").ToString
                    End If

                    GridIVA.set_TextMatrix(1, 0, IIf(lsTablas(Icab).Fila("Base1") = 0, "", Format(lsTablas(Icab).Fila("Base1"), "#,##0.00"))) 'base
                    GridIVA.set_TextMatrix(1, 1, IIf(lsTablas(Icab).Fila("IVA1") = 0, "", Format(lsTablas(Icab).Fila("IVA1"), "0.00"))) '%IVA
                    GridIVA.set_TextMatrix(1, 2, IIf(lsTablas(Icab).Fila("ImporteIVA1") = 0, "", Format(lsTablas(Icab).Fila("ImporteIVA1"), "#,##0.00"))) 'Cuota IVA
                    GridIVA.set_TextMatrix(1, 3, IIf(lsTablas(Icab).Fila("Rec1") = 0, "", Format(lsTablas(Icab).Fila("Rec1"), "0.00"))) '%Rec
                    GridIVA.set_TextMatrix(1, 4, IIf(lsTablas(Icab).Fila("ImporteRec1") = 0, "", Format(lsTablas(Icab).Fila("ImporteRec1"), "#,##0.00"))) 'Cuota REC

                    GridIVA.set_TextMatrix(2, 0, IIf(lsTablas(Icab).Fila("Base2") = 0, "", Format(lsTablas(Icab).Fila("Base2"), "#,##0.00"))) 'base
                    GridIVA.set_TextMatrix(2, 1, IIf(lsTablas(Icab).Fila("IVA2") = 0, "", Format(lsTablas(Icab).Fila("IVA2"), "0.00"))) '%IVA
                    GridIVA.set_TextMatrix(2, 2, IIf(lsTablas(Icab).Fila("ImporteIVA2") = 0, "", Format(lsTablas(Icab).Fila("ImporteIVA2"), "#,##0.00"))) 'Cuota IVA
                    GridIVA.set_TextMatrix(2, 3, IIf(lsTablas(Icab).Fila("Rec2") = 0, "", Format(lsTablas(Icab).Fila("Rec2"), "0.00"))) '%Rec
                    GridIVA.set_TextMatrix(2, 4, IIf(lsTablas(Icab).Fila("ImporteRec2") = 0, "", Format(lsTablas(Icab).Fila("ImporteRec2"), "#,##0.00"))) 'Cuota REC

                    GridIVA.set_TextMatrix(3, 0, IIf(lsTablas(Icab).Fila("Base3") = 0, "", Format(lsTablas(Icab).Fila("Base3"), "#,##0.00"))) 'base
                    GridIVA.set_TextMatrix(3, 1, IIf(lsTablas(Icab).Fila("IVA3") = 0, "", Format(lsTablas(Icab).Fila("IVA3"), "0.00"))) '%IVA
                    GridIVA.set_TextMatrix(3, 2, IIf(lsTablas(Icab).Fila("ImporteIVA3") = 0, "", Format(lsTablas(Icab).Fila("ImporteIVA3"), "#,##0.00"))) 'Cuota IVA
                    GridIVA.set_TextMatrix(3, 3, IIf(lsTablas(Icab).Fila("Rec3") = 0, "", Format(lsTablas(Icab).Fila("Rec3"), "0.00"))) '%Rec
                    GridIVA.set_TextMatrix(3, 4, IIf(lsTablas(Icab).Fila("ImporteRec3") = 0, "", Format(lsTablas(Icab).Fila("ImporteRec3"), "#,##0.00"))) 'Cuota REC

                    aNum(0).Text = lsTablas(Icab).Fila("Liquido")

                    pnNFactura.Text = lsTablas(Icab).Fila("Factura") & "-" & lsTablas(Icab).Fila("serieFac") & "-" & lsTablas(Icab).Fila("Letra_SerieFac") & "/" & lsTablas(Icab).Fila("NFactura").ToString.PadLeft(6, "0")
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'Borra Factura
                    If IsNumeric(aAlf(0).Tag) = False Then aAlf(0).Focus() : Exit Sub

                    If pnNFactura.Text = "" Then
                        MsgBox("El albarán no pertenece a ninguna factura.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If MsgBox("¿Desfacturar el albarán?", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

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
            pnNFactura.Text = ""

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Sub sBborra_Facturas()

        Try

            '=========================================================================
            'COMPROBAR SI LA FACTURA SOLO TIENE ESTE ALBARAN
            '=========================================================================
            Dim vSQL As String = "select count(id) as NumAlbaranes FROM " & lsTablas(Icab).Tabla_Parseada & " where factura='" & pnNFactura.Text.Substring(0, 1) & "' and seriefac='" & pnNFactura.Text.Substring(2, 3) & "' and nFactura=" & SDbl(pnNFactura.Text.Substring(8)) & " group by factura,seriefac,nfactura"
            Dim vNumAlbaranes As Short = 0 'nº de albaranes de la factura

            fnAbreTablaAux(iAux3, Icab, Name)
            lsTablas(iAux3).Lector_Cargar(vSQL)
            Do Until lsTablas(iAux3).Lector.Read = False
                vNumAlbaranes = lsTablas(iAux3).Lector("NumAlbaranes")
                Exit Do
            Loop
            lsTablas(iAux3).Lector_Cerrar()
            fnCierraTablaAux(lsTablas(iAux3))

            If vNumAlbaranes <= 1 Then
                If lsTablas(IResu).GetEqual("TipoDoc='" & pnNFactura.Text.Substring(0, 1) & "' and serie='" & pnNFactura.Text.Substring(2, 3) & "' and numero='" & pnNFactura.Text.Substring(8) & "'") = True Then
                    MsgBox("La factura solo tiene este albarán." & vbCrLf & "Hay que eliminar la factura en lugar de desfacturar el albarán.", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If
            '=========================================================================



            '=========================================================================
            'Actualizo la cabecera
            '=========================================================================
            If lsTablas(Icab).Ejecuta_SQL_Conexion("UPDATE " & lsTablas(Icab).Tabla_Parseada & " Set Facturado='',Factura='',SerieFac='',Letra_SerieFac='',NFactura='0',FechaFactura='0' WHERE Id='" & aAlf(0).Tag & "'") = False Then
                sbERRORES(lsTablas(Icab), Name, "[Tipo=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                MsgBox("Error al actualizar la Situación en la cabecera Albaranes." & vbCrLf & lsTablas(Icab).ErrorDesc, MsgBoxStyle.Critical)
            Else
                sbGrabarAccionUsuario(Name, "Albarán desfacturado.", vCodOper, "[Tipo=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "][pnNFactura=" & pnNFactura.Text & "]")
            End If
            '=========================================================================



            '=========================================================================
            'Actualizo el RESUMEN DE FACTURACION
            '=========================================================================
            If lsTablas(Iresu).GetEqual("TipoDoc='" & pnNFactura.Text.Substring(0, 1) & "' and serie='" & pnNFactura.Text.Substring(2, 3) & "' and numero='" & pnNFactura.Text.Substring(8) & "'") = True Then
                '---- BASE1 --------------------------------------------------------------
                If lsTablas(Iresu).Fila("Base1") - GridIVA.get_ValueMatrix(1, 0) = 0 Then
                    lsTablas(Iresu).Fila("IVA1") = 0
                    lsTablas(Iresu).Fila("Rec1") = 0
                End If
                lsTablas(Iresu).Fila("Base1") = fnCalculoDecimales(lsTablas(Iresu).Fila("Base1") - GridIVA.get_ValueMatrix(1, 0), 2)
                lsTablas(Iresu).Fila("ImporteIVA1") = fnCalculoDecimales(lsTablas(Iresu).Fila("ImporteIVA1") - GridIVA.get_ValueMatrix(1, 2), 2)
                lsTablas(Iresu).Fila("ImporteRec1") = fnCalculoDecimales(lsTablas(Iresu).Fila("ImporteRec1") - GridIVA.get_ValueMatrix(1, 4), 2)
                '------------------------------------------------------------------------

                '---- BASE2 --------------------------------------------------------------
                If lsTablas(Iresu).Fila("Base2") - GridIVA.get_ValueMatrix(2, 0) = 0 Then
                    lsTablas(Iresu).Fila("IVA2") = 0
                    lsTablas(Iresu).Fila("Rec2") = 0
                End If
                lsTablas(Iresu).Fila("Base2") = fnCalculoDecimales(lsTablas(Iresu).Fila("Base2") - GridIVA.get_ValueMatrix(2, 0), 2)
                lsTablas(Iresu).Fila("ImporteIVA2") = fnCalculoDecimales(lsTablas(Iresu).Fila("ImporteIVA2") - GridIVA.get_ValueMatrix(2, 2), 2)
                lsTablas(Iresu).Fila("ImporteRec2") = fnCalculoDecimales(lsTablas(Iresu).Fila("ImporteRec2") - GridIVA.get_ValueMatrix(2, 4), 2)
                '------------------------------------------------------------------------

                '---- BASE3 --------------------------------------------------------------
                If lsTablas(Iresu).Fila("Base3") - GridIVA.get_ValueMatrix(3, 0) = 0 Then
                    lsTablas(Iresu).Fila("IVA3") = 0
                    lsTablas(Iresu).Fila("Rec3") = 0
                End If
                lsTablas(Iresu).Fila("Base3") = fnCalculoDecimales(lsTablas(Iresu).Fila("Base3") - GridIVA.get_ValueMatrix(3, 0), 2)
                lsTablas(Iresu).Fila("ImporteIVA3") = fnCalculoDecimales(lsTablas(Iresu).Fila("ImporteIVA3") - GridIVA.get_ValueMatrix(3, 2), 2)
                lsTablas(Iresu).Fila("ImporteRec3") = fnCalculoDecimales(lsTablas(Iresu).Fila("ImporteRec3") - GridIVA.get_ValueMatrix(3, 4), 2)
                '------------------------------------------------------------------------

                lsTablas(Iresu).Fila("ImporteNeto") = fnCalculoDecimales(lsTablas(Iresu).Fila("Base1") + lsTablas(Iresu).Fila("Base2") + lsTablas(Iresu).Fila("Base3") + lsTablas(Iresu).Fila("ImporteDto"), 2)

                lsTablas(Iresu).Update()
                If lsTablas(Iresu).Status <> 0 Then sbERRORES(lsTablas(Iresu), Name, "[Tipo=" & aAlf(0).Text & "][Serie=" & aAlf(1).Text & "][Numero=" & aAlf(2).Text & "][pnNFactura=" & pnNFactura.Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If
            '=========================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

End Class