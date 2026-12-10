Public Class frmGestionRechazos

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 16
    Dim vAMenu As Short = 8
    '------------------------------

    '================================================ 
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
    '================================================

    '================================================
    'Declaraciones para Grid ORDENES
    '================================================    
    Dim CGridPed As New SicoClasesNET2013.clsGrid()
    Dim vCFecCab As Short = 0 'Col. Fecha 
    Dim vCHorCab As Short = 1 'Col. Hora
    Dim vCNSerCab As Short = 2 'Col. Nº serie    
    Dim vCRefCab As Short = 3 'Col. Referencia
    Dim vCDesCab As Short = 4 'Col. Descripcion
    Dim vCFaseCab As Short = 5 'Col. Fase
    Dim vCMotivo As Short = 6 'col. motivo
    Dim vCOpeCab As Short = 7 'Col. operario
    Dim vCNOrdenCab As Short = 8 'col. Nº orden    
    '================================================

    '================================================
    'Declaraciones para Grid Detalle
    '================================================    
    Dim CGridDet As New SicoClasesNET2013.clsGrid()
    Dim vCAccionDet As Short = 0 'col. accion detalle
    Dim vCRefDet As Short = 1 'Col. Referencia detalle
    Dim vCDesDet As Short = 2 'Col. descripcion detalle
    Dim vCCantDet As Short = 3 'Col. cantidad detalle
    Dim vCIdD As Short = 4 'col. Id
    Dim vCSubTipo As Short = 5 'col. SubTipo producto (para permitir crear rechazo de Carenados y Aluminios)
    Dim vCMot As Short = 6 'motivo del nuevo rechazo (para los intermedios)
    '================================================

    Dim StyloRojo As C1.Win.C1FlexGrid.CellStyle
    Dim StyloVerde As C1.Win.C1FlexGrid.CellStyle
    Dim StyloNaranja As C1.Win.C1FlexGrid.CellStyle
    Dim StyloAzul As C1.Win.C1FlexGrid.CellStyle
    Dim Rango As C1.Win.C1FlexGrid.CellRange

    Private Structure strAccionComponente
        Public Const Almacen = "ALMACÉN"
        Public Const Transformar = "TRANSFORMAR"
        Public Const Desechar = "DESECHAR"
        Public Const DevolucionProveedor = "DEVOLUCIÓN"
        Public Const GenerarRechazo = "RECHAZAR" 'generar nuevo rechazo (CA/C)
    End Structure

#End Region

    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGS = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGS", Me)
        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    AddHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

    'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
    Private Sub sbEliminar_Manejadores_Eventos()

        'For Each AlfGS As SicontrolesWindowsNET.Texto.SicoText In aAlfGS
        '    RemoveHandler AlfGS.SicoText_OnGotFocus, AddressOf Me.AlfGS_GotFocus
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next

    End Sub

#End Region


#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            Select Case oBotonera.SelectedIndex
                Case 0 'grabar rechazo manual
                    AbreSicoForm(frmRechazoManual, True)
                    frmRechazoManual.Dispose()

                    sbLeerOrdenes()



                Case 1 'fin
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBotonera.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Botones"

    Private Sub aBtn_Click(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
            Exit Sub
        End If

        If GDet.Rows = 1 Then Exit Sub

        Try

            Select Case vIndice
                Case 0 'almacen
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.Almacen
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloVerde



                Case 1 'Transformar
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.Transformar
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloAzul



                Case 2 'Desechar
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.Desechar
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloRojo



                Case 3 'devolución a proveedor
                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.DevolucionProveedor
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloNaranja



                Case 4 'grabar movimientos
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If



                    If MsgBox("¿Grabar movimientos seleccionados?.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub



                    '===================================================================================================================
                    'RECORRER EL ESCANDALLO PARA GESTIONAR LOS MOVIMIENTOS
                    '=================================================================================================================== 
                    For vFila As Short = 1 To GDet.Rows - 1
                        Select Case GDet(vFila, vCAccionDet).ToString
                            Case strAccionComponente.Almacen
                                If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                    'actualizar Rechazo (Tramitado='True')
                                    sbActualizarTramitado(GPed(GPed.Row, vCNOrdenCab).ToString, GPed(GPed.Row, vCNSerCab).ToString, GDet(vFila, vCRefDet).ToString)
                                    sbGrabarAccionUsuario(Name, "Rechazo tramitado --> Almacen", vCodOper, "[NumeroOF=" & GPed(GPed.Row, vCNOrdenCab).ToString & "][NSerie=" & GPed(GPed.Row, vCNSerCab).ToString & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "]")
                                End If



                            Case strAccionComponente.Transformar
                                '1.-Se graba registro [Pendiente_Transformacion]
                                '2.-Se genera movimiento "Entrada_Rechazo"
                                '3.-Se marca 'Tramitado=True' el registro del rechazo
                                With vRegistroCabTransformados
                                    .NumeroTrans = Now.ToString("yyyyMMdd") & Now.ToString("HHmmss") & vFila.ToString.PadLeft(2, "0")
                                    .Fecha = Now.ToString("dd/MM/yyyy")
                                    .Hora = Now.ToString("HH:mm:ss")
                                    .Operario = vCodOper  'Operario
                                    .Referencia = GDet(vFila, vCRefDet).ToString 'producto rechazado
                                    .Cantidad = GDet(vFila, vCCantDet).ToString 'cantidad rechazada
                                    .NumeroOF = GPed(GPed.Row, vCNOrdenCab).ToString  'Nº de orden de fabricación del elemento rechazado (Aluminio/Carenado).
                                    .NSerie = GPed(GPed.Row, vCNSerCab).ToString 'Nº de tag (aluminio) o Nº serie (Carenado)                 
                                    .FechaTransformacion = 0
                                    .HoraTransformacion = ""
                                    .OperarioTransformacion = ""
                                    .Almacen = vConfig.AlmacenDef
                                End With

                                If fnINSERT_CabTransformacion(vRegistroCabTransformados) = True Then 'grabar pendiente de transformacion (este movimiento resta de stock como "Salida transformacion")
                                    'Generar movimiento de "Entrada por Rechazo"
                                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                        'actualizar Rechazo (Tramitado='True')
                                        sbActualizarTramitado(GPed(GPed.Row, vCNOrdenCab).ToString, GPed(GPed.Row, vCNSerCab).ToString, GDet(vFila, vCRefDet).ToString)
                                        sbGrabarAccionUsuario(Name, "Rechazo tramitado --> Transformar", vCodOper, "[NumeroOF=" & GPed(GPed.Row, vCNOrdenCab).ToString & "][NSerie=" & GPed(GPed.Row, vCNSerCab).ToString & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "]")
                                    Else
                                        'Si da error al grabar el movimiento de "Entrada_Rechazo" --> Se elimina de Pendiente transformación y se sigue dejando pendiente de tramitar
                                        vSQL = "DELETE FROM " & lsTablas(iCabTrans).Tabla_Parseada & " WHERE NumeroTrans='" & vRegistroCabTransformados.NumeroTrans & "'"
                                        If lsTablas(iCabTrans).Ejecuta_SQL_Conexion(vSQL) = False Then
                                            sbERRORES(lsTablas(iCabTrans), Name, "[Eliminando pendiente transformacion][NumeroOF=" & vRegistroCabTransformados.NumeroOF & "][NSerie=" & vRegistroCabTransformados.NSerie & "][RefEscandallo=" & vRegistroCabTransformados.Referencia & "] - " & lsTablas(iCabTrans).ErrorSQL)
                                        End If
                                    End If
                                End If



                            Case strAccionComponente.DevolucionProveedor
                                With vRegistroDevProveedor
                                    .NumeroDev = Now.ToString("yyyyMMdd") & Now.ToString("HHmmss") & vFila.ToString.PadLeft(2, "0")
                                    .Fecha = Now.ToString("dd/MM/yyyy")
                                    .Hora = Now.ToString("HH:mm:ss")
                                    .Operario = vCodOper  'Operario
                                    .Referencia = GDet(vFila, vCRefDet).ToString 'producto rechazado
                                    .Cantidad = GDet(vFila, vCCantDet).ToString 'cantidad rechazada
                                    .NumeroOF = GPed(GPed.Row, vCNOrdenCab).ToString  'Nº de orden de fabricación del elemento rechazado (Aluminio/Carenado).
                                    .NSerie = GPed(GPed.Row, vCNSerCab).ToString 'Nº de tag (aluminio) o Nº serie (Carenado)                 
                                    .FechaDev = ""
                                    .HoraDev = ""
                                    .OperarioDev = ""
                                    .Almacen = vConfig.AlmacenDef
                                End With

                                If fnINSERT_DevProveedor(vRegistroDevProveedor) = True Then 'grabar pendiente de devolucion a proveedor (resta de stock)
                                    'Generar movimiento de "Entrada por Rechazo" 
                                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                        'actualizar Rechazo (Tramitado='True')
                                        sbActualizarTramitado(GPed(GPed.Row, vCNOrdenCab).ToString, GPed(GPed.Row, vCNSerCab).ToString, GDet(vFila, vCRefDet).ToString)
                                        sbGrabarAccionUsuario(Name, "Rechazo tramitado --> Devolucion proveedor", vCodOper, "[NumeroOF=" & GPed(GPed.Row, vCNOrdenCab).ToString & "][NSerie=" & GPed(GPed.Row, vCNSerCab).ToString & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "]")
                                    Else
                                        'Si da error al grabar el movimiento de "Entrada_Rechazo" --> Se elimina de Dev.Proveedor y se sigue dejando pendiente de tramitar
                                        vSQL = "DELETE FROM " & lsTablas(iDevPro).Tabla_Parseada & " WHERE NumeroDev='" & vRegistroDevProveedor.NumeroDev & "'"
                                        If lsTablas(iDevPro).Ejecuta_SQL_Conexion(vSQL) = False Then
                                            sbERRORES(lsTablas(iDevPro), Name, "[Eliminando devolucion a proveedor][NumeroOF=" & vRegistroDevProveedor.NumeroOF & "][NSerie=" & vRegistroDevProveedor.NSerie & "][RefEscandallo=" & vRegistroDevProveedor.Referencia & "] - " & lsTablas(iDevPro).ErrorSQL)
                                        End If
                                    End If
                                End If



                            Case strAccionComponente.Desechar
                                'Generar movimiento de "Entrada por rechazo" y luego la "Salida_Rechazo"
                                '(si no se genera la "Entrada_Rechazo" se generarian dos salidas "Salida_Fabricación" y "Salida_Rechazo")
                                If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                        'actualizar Rechazo (Tramitado='True')
                                        sbActualizarTramitado(GPed(GPed.Row, vCNOrdenCab).ToString, GPed(GPed.Row, vCNSerCab).ToString, GDet(vFila, vCRefDet).ToString)
                                        sbGrabarAccionUsuario(Name, "Rechazo tramitado --> Desechar", vCodOper, "[NumeroOF=" & GPed(GPed.Row, vCNOrdenCab).ToString & "][NSerie=" & GPed(GPed.Row, vCNSerCab).ToString & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "]")
                                    End If
                                End If



                            Case strAccionComponente.GenerarRechazo

                                '============================================================================================
                                'OBTENER DATOS DE LA FABRICACION DEL INTERMERMEDIO RECHAZADO (ALUMINIO/CARENADO)
                                '(Se hace esto primero, por si da error, que no genere los movimientos de rechazo
                                '============================================================================================
                                Dim vNumeroOF As String = ""
                                Dim vAñoOF As String = ""
                                Dim vNSerie As String = ""


                                Select Case GDet.get_TextMatrix(vFila, vCSubTipo)
                                    Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado 'IN-C (Carenado)
                                        '---- OBTENER DATOS DE FABRICACION DEL CARENADO --------------------
                                        Dim vSQL_SerieCarenado As String = "(SELECT NSerie_Carenado FROM " & lsTablas(iEmi).Tabla_Parseada & " WHERE NSerie='" & GPed.get_TextMatrix(GPed.Row, vCNSerCab) & "')"
                                        vSQL = "SELECT NSerie,NumeroOF,FechaFabricacion FROM " & lsTablas(iCar).Tabla_Parseada & " WHERE NSerie=" & vSQL_SerieCarenado
                                        Dim vRegCarenado As DataRow
                                        vRegCarenado = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                                        If IsNothing(vRegCarenado) = True Then
                                            MsgBox("No se pudo generar el rechazo de '" & GDet(vFila, vCDesDet).ToString & "' por el siguiente motivo:" & vbCrLf & vbCrLf & "No se ha encontrado el carenado del emisor rechazado '" & GPed.get_TextMatrix(GPed.Row, vCNSerCab) & "'.", MsgBoxStyle.Exclamation)
                                            Exit Sub
                                        End If

                                        vNSerie = vRegCarenado("NSerie")
                                        vNumeroOF = vRegCarenado("NumeroOF")
                                        vAñoOF = vRegCarenado("FechaFabricacion").ToString.Substring(0, 4)

                                        vRegCarenado = Nothing
                                        '---------------------------------------------------------------------

                                    Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cConjuntoAluminio 'IN-CA (Conjunto aluminio)
                                        '---- OBTENER DATOS DE FABRICACION DEL ALUMINIO -----------------------
                                        vSQL = "SELECT NumeroOF_Aluminio from " & lsTablas(iEmi).Tabla_Parseada & " where NSerie='" & GPed.get_TextMatrix(GPed.Row, vCNSerCab) & "'"
                                        Dim vRegEmisor As DataRow
                                        vRegEmisor = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
                                        If IsNothing(vRegEmisor) = True Then
                                            MsgBox("No se pudo generar el rechazo de '" & GDet(vFila, vCDesDet).ToString & "' por el siguiente motivo:" & vbCrLf & vbCrLf & "No se ha encontrado el emisor rechazado '" & GPed.get_TextMatrix(GPed.Row, vCNSerCab) & "'.", MsgBoxStyle.Exclamation)
                                            Exit Sub
                                        End If

                                        If vRegEmisor("NumeroOF_Aluminio") = "" Then
                                            MsgBox("No se pudo generar el rechazo de '" & GDet(vFila, vCDesDet).ToString & "' por el siguiente motivo:" & vbCrLf & vbCrLf & "El emisor '" & GPed.get_TextMatrix(GPed.Row, vCNSerCab) & "' no tiene número de orden de fabricación de aluminio, porque ha sido fabricado con una versión de la aplicación anterior a la 1.65 (Pongase en contacto con SICO para rellenar dicho dato).", MsgBoxStyle.Exclamation)
                                            Exit Sub
                                        End If

                                        vNSerie = "" 'aluminio no tiene Nserie
                                        vNumeroOF = vRegEmisor("NumeroOF_Aluminio")
                                        vAñoOF = "20" & vRegEmisor("NumeroOF_Aluminio").ToString.Substring(1, 2)

                                        vRegEmisor = Nothing
                                        '----------------------------------------------------------------------

                                    Case Else
                                        MsgBox("No se pudo generar el rechazo de '" & GDet(vFila, vCDesDet).ToString & "' por el siguiente motivo:" & vbCrLf & vbCrLf & "SubTipo de producto '" & GDet.get_TextMatrix(vFila, vCSubTipo) & "' no admitido en rechazo.", MsgBoxStyle.Exclamation)
                                        Exit Sub
                                End Select
                                '============================================================================================



                                '=============================================================================
                                'Generar movimiento de "Entrada por rechazo" y luego la "Salida_Rechazo"
                                '(si no se genera la "Entrada_Rechazo" se generarian dos salidas "Salida_Fabricación" y "Salida_Rechazo")
                                '=============================================================================
                                If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Salida_Rechazo, GDet(vFila, vCRefDet).ToString, SDbl(GDet(vFila, vCCantDet)), GPed(GPed.Row, vCNOrdenCab)) = True Then
                                        'actualizar Rechazo (Tramitado='True')
                                        sbActualizarTramitado(GPed(GPed.Row, vCNOrdenCab).ToString, GPed(GPed.Row, vCNSerCab).ToString, GDet(vFila, vCRefDet).ToString)
                                        sbGrabarAccionUsuario(Name, "Rechazo tramitado --> Desechar", vCodOper, "[NumeroOF=" & GPed(GPed.Row, vCNOrdenCab).ToString & "][NSerie=" & GPed(GPed.Row, vCNSerCab).ToString & "][RefEscandallo=" & GDet(vFila, vCRefDet).ToString & "]")
                                    End If
                                End If
                                '=============================================================================



                                '=============================================================================
                                'GRABAR REGISTRO DE RECHAZO
                                '=============================================================================
                                Dim vHora As String = Now.ToString("HH:mm:ss")
                                Dim vTablaEOF As String = "[" & vCodEmpre & vAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"

                                vSQL = "select * from " & vTablaEOF & " where NumeroOF='" & vNumeroOF & "' order by id"

                                Try
                                    lsTablas(iEOF).Lector_Cargar(vSQL)

                                    If IsNothing(lsTablas(iEOF).Lector) = False Then
                                        Do Until lsTablas(iEOF).Lector.Read = False
                                            With vRegistroRechazo
                                                .Fecha = Now.ToString("dd/MM/yyyy")
                                                .Hora = vHora
                                                .Referencia = GDet(vFila, vCRefDet).ToString
                                                .Operario = vCodOper
                                                .FaseRechazo = strParametrosInicio.Embalaje
                                                .NumeroOF = vNumeroOF
                                                .NSerie = vNSerie
                                                .RefEscandallo = lsTablas(iEOF).Lector("Referencia")
                                                .Cantidad = lsTablas(iEOF).Lector("CantidadUnidad")
                                                .MotivoRechazo = GDet.get_TextMatrix(vFila, vCMot)
                                            End With

                                            If fnINSERT_Rechazo(vRegistroRechazo) = True Then
                                                sbGrabarAccionUsuario(Name, "Registro " & lsTablas(iRechazo).Tabla_Parseada & " grabado.", vCodOper, "[Referencia rechazada=" & GDet(vFila, vCRefDet).ToString & "]")
                                            End If
                                        Loop
                                    End If
                                Catch ex As Exception
                                    sbOnERROR(Name, ex.Message, "[Grabar registro de rechazo][vSQL=" & vSQL & "] - " & ex.ToString)
                                End Try

                                lsTablas(iEOF).Lector_Cerrar()
                                '=============================================================================

                        End Select
                    Next
                    '=================================================================================================================== 

                    sbLeerOrdenes()

                    Tab.SelectTab(0)



                Case 5 'generar rechazo de producto intermedio (Conjunto aluminio / Carenado)
                    '---- comprobar motivo ---------
                    If aAlf(0).Text.Trim = "" Then
                        MsgBox("Introducir 'Motivo del nuevo rechazo'.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If
                    '-------------------------------

                    GDet(GDet.Row, vCAccionDet) = strAccionComponente.GenerarRechazo
                    GDet(GDet.Row, vCMot) = aAlf(0).Text
                    Rango = GDet.GetCellRange(GDet.Row, vCAccionDet)
                    Rango.Style = StyloRojo



                Case 6 'RECUPERAR CARENADO COMPLETO
                    If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                        Exit Sub
                    End If

                    If MsgBox("¿Recuperar carenado?.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel) = MsgBoxResult.Cancel Then Exit Sub

                    '=========================================================================================
                    'GRABAR MOVIMIENTO DE ENTRADA POR RECHAZO EN [Movimiento_Fabricacion]                        
                    '=========================================================================================
                    If fnGrabarMovimientosFabricacion(eTiposMoviminetosFabricacion.Entrada_Rechazo, GPed.get_TextMatrix(GPed.Row, vCRefCab), 1, GPed(GPed.Row, vCNOrdenCab).ToString) = False Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar movimiento de rechazo.", True, Color.Red)
                        Exit Sub
                    Else
                        If fnUPDATE_Registro(iRechazo, "Tramitado='True' WHERE NumeroOF='" & GPed(GPed.Row, vCNOrdenCab).ToString & "' AND NSerie='" & GPed(GPed.Row, vCNSerCab).ToString & "'") = True Then
                            sbGrabarAccionUsuario(Name, "Rechazo tramitado --> Carenado recuperado completo", vCodOper, "[NumeroOF=" & GPed(GPed.Row, vCNOrdenCab).ToString & "][NSerie=" & GPed(GPed.Row, vCNSerCab).ToString & "]")

                            ' Desvincular carenado del emisor.
                            If fnUPDATE_Registro(iEmi, "Nserie_Carenado='' WHERE  NSerie_Carenado='" & GPed(GPed.Row, vCNSerCab).ToString & "'") = True Then
                                sbGrabarAccionUsuario(Name, "Carenado Desvinculado del emisor", vCodOper, "[NSerie_Carenado=" & GPed(GPed.Row, vCNSerCab).ToString & "]")
                            Else
                                sbMostrarMensaje(eTipoMensaje.Info, True, "Error al desvincular carenado.", True, Color.Red)
                            End If

                        End If
                    End If
                    '=========================================================================================

                    sbLeerOrdenes()

                    Tab.SelectTab(0)

            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)
            CGridPed = Nothing
            CGridDet = Nothing
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '--- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            Me.Width = Me.Parent.ClientSize.Width
            Me.Height = Me.Parent.ClientSize.Height
            Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            Panel1.Size = Me.Size
            Panel1.BringToFront() 'Para tapar el repintado al cargar el formulario            
            '-----------------------------------------------------------            

            sbInicializarColoresEstado()

            If fnAbrirTablas() = False Then vSalir = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

        sbConfiguraTitulosGridCabRechazados()
        sbConfiguraTitulosGridDetalle()

        sbLeerOrdenes()

        Panel1.Visible = False

        Cursor = Cursors.Default

    End Sub

#End Region

#Region "Grid Detalle (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GridDetalle_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GDet.AfterRowColChange

        Try

            If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

            Select Case GDet.get_TextMatrix(e.NewRange.r1, vCSubTipo)
                Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cCarenado 'IN-C (Carenado)
                    aBtn(5).Text = "Generar Rechazo (Carenado)"
                    pnRechazoIntermedio.Visible = True
                    aBtn(3).Visible = False 'Dev.Proveedor (un intermedio no se devuelve a proveedor, es fabricación propia)

                Case strTiposProductosConstantes.cProductoIntermedio & "-" & strSubTiposProductosConstantes.cConjuntoAluminio  'IN-CA (Conjunto Aluminio)
                    aBtn(5).Text = "Generar Rechazo (Aluminio)"
                    pnRechazoIntermedio.Visible = True
                    aBtn(3).Visible = False 'Dev.Proveedor (un intermedio no se devuelve a proveedor, es fabricación propia)

                Case Else
                    pnRechazoIntermedio.Visible = False
                    aBtn(3).Visible = True
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub GridDetalle_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles GDet.MouseMove

        'If GDet.MouseCol = vCSit Then
        '    Select Case CGridDet.Text(GDet.MouseRow, vCSitD).ToString
        '        Case "0" 'En curso
        '            ToolTip1.Show("   En Curso  ", GDet)

        '        Case "1" 'recibido
        '            ToolTip1.Show("   Recibida  ", GDet)

        '        Case "2" 'anulado
        '            ToolTip1.Show("   Anulada  ", GDet)
        '    End Select
        'Else
        '    ToolTip1.Hide(GDet)
        'End If

    End Sub

#End Region

#Region "Grid Pedidos (Todos los eventos de los controles relacionados con la Grid)"

    Private Sub GridPedidos_AfterRowColChange(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles GPed.AfterRowColChange

        'Try

        '    If e.NewRange.r1 = e.OldRange.r1 Then Exit Sub

        '    If GPed.get_TextMatrix(e.NewRange.r1, vCId) <> "" Then
        '        tpDetalle.Parent = Tab
        '        Tab.TabPages(1).Text = "Escandallo"
        '    Else
        '        tpDetalle.Parent = Nothing
        '    End If

        'Catch ex As Exception
        '    sbOnERROR(Name, ex.Message, ex.ToString)
        'End Try

    End Sub

    Private Sub GridPedidos_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles GPed.MouseMove

        'If GPed.MouseCol = vCSit Then
        '    Select Case CGridPed.Text(GPed.MouseRow, vCSit).ToString
        '        Case "0" 'En curso
        '            ToolTip1.Show("   En Preparación  ", GPed)

        '        Case "1" 'recibido
        '            ToolTip1.Show("   Recibido  ", GPed)

        '        Case "2" 'anulado
        '            ToolTip1.Show("   Anulado  ", GPed)

        '        Case "3" 'En curso
        '            ToolTip1.Show("   En Curso  ", GPed)

        '    End Select
        'Else
        '    ToolTip1.Hide(GPed)
        'End If

    End Sub

#End Region

#Region "Label Motivo"
    Private Sub lbMotivo_Click(sender As Object, e As EventArgs) Handles lbMotivo.Click

        vIdxTablaBusca = iCRech

        Application.DoEvents()

        Cursor = Cursors.WaitCursor
        AbreForm(frmBusquedaSQL, True)
        frmBusquedaSQL.Dispose()
        Cursor = Cursors.Default

        If vTraspasa <> "" Then
            Dim vReg As DataRow
            vReg = lsTablas(iCRech).LeerRegistro_GetRow(lsTablas(iCRech).Tabla, "Codigo='" & vTraspasa & "'")
            If IsNothing(vReg) = False Then
                aAlf(0).Text = vReg("descripcion")
            Else
                aAlf(0).Text = ""
            End If
            vReg = Nothing
            vTraspasa = ""
            aAlf(0).Focus()
        Else
            aAlf(0).Focus()
        End If

    End Sub

#End Region

#Region "Tab"

    Private Sub Tab_Click(sender As Object, e As System.EventArgs) Handles Tab.Click

        Try

            Select Case Tab.SelectedIndex
                Case 0 'pedidos
                    GPed.Focus()

                Case 1 'detalle                    
                    sbLeerDetalle(GPed.get_TextMatrix(GPed.Row, vCNSerCab), GPed.get_TextMatrix(GPed.Row, vCNOrdenCab))
                    GDet.Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

    '=======================================================================================================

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

    Private Sub sbConfiguraTitulosGridDetalle()

        Try
            CGridDet.Tabla = GDet
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGridDet.Forma = Me
            CGridDet.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.ColumnaVacia
            CGridDet.AnchoColumnaFija = 125
            'CGridPed.LabelCont = BotoneraG
            CGridDet.MostrarCeroEnColumnas = ""
            CGridDet.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridDet)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            'Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            Dim vAlto As Integer = Tab.Height - (Tab.ItemSize.Height * 2) - GDet.Top
            Dim vNLineas As Integer = Int((vAlto - GDet.get_RowHeight(0)) / GDet.get_RowHeight(1))
            CGridDet.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                      0            1         2      3     4         5
            CGridDet.Titulos = "Referencia|Descripción|Cantidad|Id|SubTipo|MotivoNuevoRechazo"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2 
            CGridDet.NumCar = "020050008"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias

            '                      0 1                  2                                 
            CGridDet.Decimales = "0000" & vDecimales.Unidades.ToString.PadLeft(2, "0")



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   012
            CGridDet.Alinear = "001"
            CGridDet.AlinearCab = "001"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     012
            CGridDet.TipoCampo = "AAN"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDet.NumCol = 6
            CGridDet.ColInvisible = 3

            CGridDet.Config_Grid()

            'CGridDet.ListaDeImagenes(vCSitD, imageList1)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            GPed.ExtendLastCol = True

            Dim vAncho As Integer = 0
            For i As Integer = 0 To GDet.Cols - (CGridDet.ColInvisible + 1)
                vAncho = vAncho + GDet.ColumnCollection(i).Width
            Next
            GDet.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGridCabRechazados()

        Try
            CGridPed.Tabla = GPed
            'CGrid.Flechas = SV
            'CGrid.Boton = FocoGrid
            CGridPed.Forma = Me
            CGridPed.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            'CGridPed.LabelCont = BotoneraG
            CGridPed.MostrarCeroEnColumnas = ""
            CGridPed.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(CGridPed)

            'CGrid.CtrlTexto = aAlfG
            'CGrid.CtrlNumero = aNumG
            'CGrid.CtrlFecha = aFecG

            'CGrid.PrimerText = 0
            'CGrid.PrimerNum = 0
            'CGrid.PrimerFecha = 0

            Dim vNLineas As Integer = Int(tpPedidos.Height / GPed.get_RowHeight(1))
            CGridPed.NumLineas = vNLineas



            ' Titulos: Cabeceras de la Grid            
            '                     0     1      2        3          4        5     6       7        8     
            CGridPed.Titulos = "Fecha|Hora|Nº Serie|Referencia|Descripción|Fase|Motivo|Operario|Nº Orden"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4  5  6  7  
            CGridPed.NumCar = "012010016015040014030015"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0 1 2 3 4 5 6 7
            CGridPed.Decimales = "0000000000000000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01234567
            CGridPed.Alinear = "22000000"
            CGridPed.AlinearCab = "22000000"



            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01234567
            CGridPed.TipoCampo = "FAAAAAAA"



            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridPed.NumCol = 9
            CGridPed.ColInvisible = 1

            '---- estas dos lineas solo se ponen cuando se permite ordenar la Grid haciendo click en cabecera ----
            '(al ordenar la grid los colores de las lineas par/impar no se respetan)
            CGridPed.ColorLineaPar = Color.White
            CGridPed.ColorLineaImpar = Color.White
            '------------------------------------------------------------------------------------------------------          

            CGridPed.Config_Grid()

            'CGridPed.ListaDeImagenes(vCSit, imageList1)

            'BotoneraG.Left = Grid.Left
            'BotoneraG.Top = Grid.Top + Grid.Height

            'CGrid.CentrarGrid(SicoGroupGrid)

            '---- Ancho Grid --------------------------------------------
            GPed.ExtendLastCol = True

            'Dim vAncho As Integer = 0
            'For i As Integer = 0 To GPed.Cols - (CGridPed.ColInvisible + 1)
            '    vAncho = vAncho + GPed.ColumnCollection(i).Width
            'Next
            'GPed.Width = vAncho + 18 '+18 = ancho scroll
            '------------------------------------------------------------

            'GPed.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpPictureAlignment, 1, vCSit, GPed.Rows - 1, vCSit) = C1.Win.C1FlexGrid.Classic.AlignmentSettings.flexAlignCenterCenter
            GPed.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.SingleColumn
            GPed.ScrollBars = ScrollBars.Both
            GPed.FrozenCols = 4

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub


    Private Sub sbLeerDetalle(pNSerie As String, pNOrden As String)
        Dim vLineaGrid As Integer = 0
        Dim vSQLDesArticulo As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=r.refEscandallo),'<<REFERENCIA NO ENCONTRADA>>') AS DesArticulo"
        Dim vSQL As String = "SELECT RefEscandallo," & vSQLDesArticulo & ",Cantidad,id," & fnSQLTipoSubTipoArticulo("r.RefEscandallo") & " as TipoSubTipo FROM " & lsTablas(iRechazo).Tabla_Parseada & " r WHERE NumeroOf='" & pNOrden & "' and NSerie='" & pNSerie & "' and Tramitado='False' ORDER BY RefEscandallo"



        pnDescripcion.Text = GPed.get_TextMatrix(GPed.Row, vCDesCab)

        CGridDet.Borra_Grid()
        GDet.ScrollBars = ScrollBars.None
        GDet.EndUpdate()
        GDet.Rows = 100000
        GDet.BeginUpdate()

        Try

            lsTablas(iRechazo).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iRechazo).Lector) = True Then Exit Sub

            Do Until lsTablas(iRechazo).Lector.Read = False
                vLineaGrid = vLineaGrid + 1

                GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Almacen
                Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
                Rango.Style = StyloVerde

                GDet(vLineaGrid, vCRefDet) = lsTablas(iRechazo).Lector("RefEscandallo")
                GDet(vLineaGrid, vCDesDet) = lsTablas(iRechazo).Lector("DesArticulo")
                GDet(vLineaGrid, vCCantDet) = lsTablas(iRechazo).Lector("Cantidad")
                GDet(vLineaGrid, vCIdD) = lsTablas(iRechazo).Lector("id")
                GDet(vLineaGrid, vCSubTipo) = lsTablas(iRechazo).Lector("TipoSubTipo")
            Loop

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        lsTablas(iRechazo).Lector_Cerrar()



        '---- MOSTRAR/OCULTAR BOTON "RECUPERAR CARENADO COMPLETO" ---------------------------
        If (GPed(GPed.Row, vCNSerCab).ToString & "0000").ToString.Substring(0, 4) = strTipoTag.Carenado Then
            aBtn(6).Visible = True
        Else
            aBtn(6).Visible = False
        End If
        '------------------------------------------------------------------------------------



        ''***********************************************************
        ''DATOS DE PRUEBA
        ''***********************************************************
        'vLineaGrid = vLineaGrid + 1

        'GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Transformar
        'GDet(vLineaGrid, vCRefDet) = "R35013"
        'GDet(vLineaGrid, vCDesDet) = "Aluminio Rayco 350 mm 13 El"
        'GDet(vLineaGrid, vCCantDet) = "1,000"
        'GDet(vLineaGrid, vCIdD) = vLineaGrid

        ''GDet(vLineaGrid, vCAccionDet) = strEstadosFabricacion_Textos.Preparacion
        'Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
        'Rango.Style = StyloNaranja

        'vLineaGrid = vLineaGrid + 1

        'GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Almacen
        'GDet(vLineaGrid, vCRefDet) = "R13975W"
        'GDet(vLineaGrid, vCDesDet) = "Resistencia 13-350 - 975W - 230V - Cota 1015 mm"
        'GDet(vLineaGrid, vCCantDet) = "1,000"
        'GDet(vLineaGrid, vCIdD) = vLineaGrid

        ''GDet(vLineaGrid, vCAccionDet) = strEstadosFabricacion_Textos.Preparacion
        'Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
        'Rango.Style = StyloVerde

        'vLineaGrid = vLineaGrid + 1

        'GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Almacen
        'GDet(vLineaGrid, vCRefDet) = "TIB"
        'GDet(vLineaGrid, vCDesDet) = "Tapon Izquierda Blanco 42mm 1"
        'GDet(vLineaGrid, vCCantDet) = "2,000"
        'GDet(vLineaGrid, vCIdD) = vLineaGrid

        ''GDet(vLineaGrid, vCAccionDet) = strEstadosFabricacion_Textos.Preparacion
        'Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
        'Rango.Style = StyloVerde

        'vLineaGrid = vLineaGrid + 1

        'GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Desechar
        'GDet(vLineaGrid, vCRefDet) = "RHO300CC"
        'GDet(vLineaGrid, vCDesDet) = "Cartucho Silicona Rhodorseal 300CC"
        'GDet(vLineaGrid, vCCantDet) = "0,020"
        'GDet(vLineaGrid, vCIdD) = vLineaGrid

        ''GDet(vLineaGrid, vCAccionDet) = strEstadosFabricacion_Textos.Preparacion
        'Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
        'Rango.Style = StyloRojo

        'vLineaGrid = vLineaGrid + 1

        'GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Almacen
        'GDet(vLineaGrid, vCRefDet) = "ACEITE"
        'GDet(vLineaGrid, vCDesDet) = "Aceite Thermia OIL-B"
        'GDet(vLineaGrid, vCCantDet) = "4,615"
        'GDet(vLineaGrid, vCIdD) = vLineaGrid

        ''GDet(vLineaGrid, vCAccionDet) = strEstadosFabricacion_Textos.Preparacion
        'Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
        'Rango.Style = StyloVerde

        'vLineaGrid = vLineaGrid + 1

        'GDet(vLineaGrid, vCAccionDet) = strAccionComponente.Almacen
        'GDet(vLineaGrid, vCRefDet) = "TDB"
        'GDet(vLineaGrid, vCDesDet) = "Tapon Derecha Blanco 42 mm 1"
        'GDet(vLineaGrid, vCCantDet) = "1,000"
        'GDet(vLineaGrid, vCIdD) = vLineaGrid

        ''GDet(vLineaGrid, vCAccionDet) = strEstadosFabricacion_Textos.Preparacion
        'Rango = GDet.GetCellRange(vLineaGrid, vCAccionDet)
        'Rango.Style = StyloVerde
        ''***********************************************************



        GDet.EndUpdate()

        GDet.Rows = vLineaGrid + 1

        '---- scroll -------------------------
        If GDet.Rows > CGridDet.NumLineas Then
            GDet.ScrollBars = ScrollBars.Vertical
        End If
        '------------------------------------

        If GDet.Rows > 1 Then GDet.Row = 1

    End Sub

    Private Sub sbLeerOrdenes()
        Dim vLineaGrid As Short = 0
        Dim vSQLDesArticulo As String = "isnull((select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where referencia=r.referencia),r.referencia + ' - <<REFERENCIA NO ENCONTRADA>>') AS DesArticulo"
        Dim vSQLNombreOpe As String = "isnull((select nombre from " & lsTablas(iVen).Tabla_Parseada & " where codigo=r.operario),r.operario + ' - <<OPERARIO NO ENCONTRADO>>') AS NombreOpe"
        Dim vSQL As String = "SELECT Fecha,Hora,Referencia," & vSQLDesArticulo & ",Operario," & vSQLNombreOpe & ",FaseRechazo,Motivo,NumeroOF,NSerie FROM " & lsTablas(iRechazo).Tabla_Parseada & " r WHERE Tramitado='False' group by Fecha,Hora,Referencia,Operario,FaseRechazo,Motivo,NumeroOF,NSerie ORDER BY Fecha,Hora"

        'Dim vReaderSQL As SqlClient.SqlDataReader = lsTablas(iCOF).SeleccionarSQLaDataReader(vSQL)



        CGridPed.Borra_Grid()
        GPed.ScrollBars = ScrollBars.None
        GPed.EndUpdate()
        GPed.Rows = 100000
        GPed.BeginUpdate()

        lsTablas(iRechazo).Lector_Cargar(vSQL)

        Try
            If IsNothing(lsTablas(iRechazo).Lector) = False Then
                Do Until lsTablas(iRechazo).Lector.Read = False
                    vLineaGrid = vLineaGrid + 1
                    GPed(vLineaGrid, vCFecCab) = fnValidaFecha(lsTablas(iRechazo).Lector("fecha"), SentidoFecha.F_Leer)
                    GPed(vLineaGrid, vCHorCab) = lsTablas(iRechazo).Lector("Hora")
                    GPed(vLineaGrid, vCNSerCab) = lsTablas(iRechazo).Lector("Nserie")
                    GPed(vLineaGrid, vCRefCab) = lsTablas(iRechazo).Lector("Referencia")
                    GPed(vLineaGrid, vCDesCab) = lsTablas(iRechazo).Lector("DesArticulo")
                    GPed(vLineaGrid, vCFaseCab) = ""

                    Select Case lsTablas(iRechazo).Lector("FaseRechazo")
                        Case strParametrosInicio.Alimentacion
                            GPed(vLineaGrid, vCFaseCab) = "ALIMENTACION"

                        Case strParametrosInicio.Llenado
                            GPed(vLineaGrid, vCFaseCab) = "LLENADO"
                        Case strParametrosInicio.Tester

                            GPed(vLineaGrid, vCFaseCab) = "TESTER"

                        Case strParametrosInicio.Embalaje
                            GPed(vLineaGrid, vCFaseCab) = "EMBALAJE"
                    End Select

                    GPed(vLineaGrid, vCMotivo) = lsTablas(iRechazo).Lector("Motivo")
                    GPed(vLineaGrid, vCOpeCab) = lsTablas(iRechazo).Lector("NombreOpe")
                    GPed(vLineaGrid, vCNOrdenCab) = lsTablas(iRechazo).Lector("NumeroOF")
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        If IsNothing(lsTablas(iRechazo).Lector) = False Then
            lsTablas(iRechazo).Lector_Cerrar()
        End If



        ''****************************************************************************
        ''DATOS DE PRUEBAS
        ''****************************************************************************
        'vLineaGrid = vLineaGrid + 1

        'GPed(vLineaGrid, vCFecCab) = "25/05/2020"
        'GPed(vLineaGrid, vCHorCab) = "08:26:12"
        'GPed(vLineaGrid, vCNSerCab) = "0185"
        'GPed(vLineaGrid, vCRefCab) = "AT35013"
        'GPed(vLineaGrid, vCDesCab) = "Aluminio Taponado Rayco 2000 350 mm 13"
        'GPed(vLineaGrid, vCOpeCab) = "Pablo"
        'GPed(vLineaGrid, vCNOrdenCab) = "S200406083215"
        ''****************************************************************************



        GPed.EndUpdate()

        GPed.Rows = vLineaGrid + 1

        ''---- scroll -------------------------
        'If GPed.Rows > CGridPed.NumLineas Then
        '    GPed.ScrollBars = ScrollBars.Vertical
        'End If
        ''------------------------------------

        'GPed.Row = 2
        If GPed.Rows > 1 Then
            GPed.Row = 1 'se cambia de fila 2 a fila 1 para que salte "AfterRowColChange" y se cargue el detalle del pedido
        End If

        GPed.ScrollBars = ScrollBars.Both

    End Sub


    Private Sub sbInicializarColoresEstado()

        StyloVerde = GDet.Styles.Add("Verde")
        StyloRojo = GDet.Styles.Add("Rojo")
        StyloNaranja = GDet.Styles.Add("Naranja")
        StyloAzul = GDet.Styles.Add("Azul")

        '---- Para cambiar apariencia de filas, columnas y texto estado cabecera -----------------------
        StyloVerde.BackColor = Color.DarkGreen
        StyloVerde.ForeColor = Color.White
        StyloRojo.BackColor = Color.Red
        StyloRojo.ForeColor = Color.White
        StyloNaranja.BackColor = Color.FromArgb(255, 128, 0)
        StyloNaranja.ForeColor = Color.White
        StyloAzul.BackColor = Color.FromArgb(0, 0, 192)
        StyloAzul.ForeColor = Color.White
        '-----------------------------------------------------------------------------------------------

    End Sub


    Private Sub sbActualizarTramitado(pNumeroOF As String, pNSerie As String, pRefEscandallo As String)

        vSQL = "UPDATE " & lsTablas(iRechazo).Tabla_Parseada & " SET Tramitado='True' WHERE NumeroOF='" & pNumeroOF & "' and NSerie='" & pNSerie & "' and RefEscandallo='" & pRefEscandallo & "'"

        Try
            If lsTablas(iRechazo).Ejecuta_SQL_Conexion(vSQL) = False Then
                sbERRORES(lsTablas(iRechazo), Name, "[Actualizar gestión rechazo][vSQL=" & vSQL & "] - " & lsTablas(iRechazo).ErrorSQL)
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[vSQL=" & vSQL & "] - " & ex.ToString)
        End Try

    End Sub


#End Region

End Class
