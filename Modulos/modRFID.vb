Imports System.Threading.Tasks
Imports RFIDImpinjLibSico
Imports Impinj.OctaneSdk

Module modRfid

#Region "Declaraciones"
    Public WithEvents rfidReader As Services.RFID.RFIDReader
    Public vUltimaLectura As String = "" 'tag de ultima lectura (para no mostrar varias veces el mensaje

    Public vTagIgnorados As New Collection

    Enum eOrigenLectura
        Alimentacion = 0
        Llenado = 1
        Tester = 2
        Embalaje = 3
        PruebasRFID = 4
    End Enum
    Public vOrigenLectura As eOrigenLectura

    Public Structure strControlesAlimentacion
        Dim lbNOrden As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbUniAli As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbUniResto As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbNTag As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbNTag2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim pnRechazo As Panel
        Dim btnLecturasIgnoradas As SicontrolesWindowsNET.Boton.SicoBoton
    End Structure
    Public vControlesAlimentacion As strControlesAlimentacion

    Public Structure strControlesLlenado
        Dim lbAluminioN1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAluminioN2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim btnBoton1 As SicontrolesWindowsNET.Boton.SicoBoton
        Dim btnBoton2 As SicontrolesWindowsNET.Boton.SicoBoton
        Dim lbCantidad As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim vCantidadN1 As Double
        Dim vCantidadN2 As Double
        Dim pnRechazo As Panel
        Dim btnLecturasIgnoradas As SicontrolesWindowsNET.Boton.SicoBoton
    End Structure
    Public vControlesLlenado As strControlesLlenado

    Public Structure strControlesTester
        Dim lbDesAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbDesCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbNTag As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbNSerie As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbCliente As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim btnLecturasIgnoradas As SicontrolesWindowsNET.Boton.SicoBoton
        Dim pnAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim pnCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
    End Structure
    Public vControlesTester As strControlesTester

    Public Structure strControlesEmbalaje
        Dim pnTitulo As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbEmisor As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbCarenado As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAluminio As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbNTag As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbSiguiente As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbOpcional1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbOpcional2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbOpcional3 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbOpcional4 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbOpcional5 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAdicional1 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAdicional2 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAdicional3 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAdicional4 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim lbAdicional5 As SicontrolesWindowsNET.Etiqueta.SicoLabel
        Dim btnLecturasIgnoradas As SicontrolesWindowsNET.Boton.SicoBoton
    End Structure
    Public vControlesEmbalaje As strControlesEmbalaje

    Public Structure strControlesPruebasRFID
        Dim lstLecturas As ListBox
        Dim pnNTags As Label
    End Structure
    Public vControlesPruebasRFID As strControlesPruebasRFID

    Structure strTipoTag
        Public Const Aluminio = "FRHA"
        Public Const Carenado = "FRHC"
        Public Const Emisor = "FRHE"
        Public Const PComercial = "FRHO"
    End Structure

    Structure strConfigRFID
        Public IP As String 'ip del lector RFID
        Public Potencia As Short 'potencia de lectura
        Public TipoTag As String  'tipo de Tag
        Public Modelo As ReaderModel 'modelo ImpPinj
        Public LecturaUnica As Boolean 'multiple lextura /solo una lectura
        Public RSSID_Maximo As Double 'Valor máximo de potencia de lectura admitida
    End Structure
    Public vConfigRFID As strConfigRFID

    Public vGrabandoEmbalaje As Boolean = False 'D2-146

    Structure strColaEmbalaje
        Public NSerie_Aluminio As String
        Public NSerie_Emisor As String
    End Structure
    Public vColaEmbalaje As strColaEmbalaje

#End Region



#Region "Funciones"

    Private Function fnGrabacionEmbalaje() As Boolean
        'SE COMPRUEBA SI HAY QUE GRABAR EMBALAJE.
        'DEVUELVE 'FALSE' SI DA ERROR AL GRABAR

        fnGrabacionEmbalaje = False

        '=========================================================================================================
        'COMPROBAR SI LA LECTURA ES LA PRIMERA DE UN NUEVO EMBALAJE
        'SI HAY EMBALAJE MOSTRADO --> GRABAMOS EL EMBALAJE QUE TENEMOS EN PANTALLA ANTES DE MOSTRAR EL SIGUIENTE
        '=========================================================================================================
        Try

            If vControlesEmbalaje.pnTitulo.Tag <> "" And vControlesEmbalaje.lbEmisor.Tag1 <> "" And vControlesEmbalaje.lbAluminio.Tag1 <> "" Then 'ya hay leido y aluminio
                If fnGrabarEmbalaje(vControlesEmbalaje.lbNTag.Tag, vControlesEmbalaje.lbEmisor.Tag, vControlesEmbalaje.lbEmisor.Tag1, vControlesEmbalaje.pnTitulo.Tag, vControlesEmbalaje.pnTitulo.Tag1) = False Then 'error al grabar embalaje
                    Exit Function
                Else
                    sbLimpiarDatosEmbalaje()
                End If
            End If

            fnGrabacionEmbalaje = True

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Grabar embalaje][NumeroOF=" & vControlesEmbalaje.pnTitulo.Tag & "][NSerie_Emisor=" & vControlesEmbalaje.lbEmisor.Tag1 & "][NTag=" & vControlesEmbalaje.lbNTag.Tag & "]", False)
            sbMostrarMensaje(eTipoMensaje.Info, True, "Error al grabar embalaje.", True, Color.Red)
            Exit Function
        End Try
        '==========================================================================================================

    End Function

    Public Function fnSeleccionarImpresoraRFID() As String
        'DEVUELVE EL NOMBRE DE ARCHIVO QUE INDICA POR QUE IMPRESORA IMPRIMIR

        fnSeleccionarImpresoraRFID = ""

        Try
            frmSelecImpresionRFID.ShowDialog()
            frmSelecImpresionRFID.Dispose()

            fnSeleccionarImpresoraRFID = vTraspasa
            vTraspasa = ""

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, ex.ToString)
        End Try

    End Function

    Public Function fnComprobar_IDENTIFICACION_ALUMINIOS(pNTag As String, pNSerie_Emisor As String) As DataRow
        Dim vReg As DataRow

        fnComprobar_IDENTIFICACION_ALUMINIOS = Nothing

        '===========================================================================================
        'Buscar el registro en [IDENTIFICACION_ALUMINIOS]
        '===========================================================================================
        Dim vSQLDesCar As String = "ISNULL((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=a.RefCarenado),'NULL') as DescripcionCar"
        Dim vSQLDesAlu As String = "ISNULL((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=a.RefAluminio),'NULL') as DescripcionAlu"
        Dim vFiltro As String = ""

        '---- CREAR FILTRO ---------------------------
        If pNSerie_Emisor <> "" Then
            vFiltro = "NSerie_Emisor='" & pNSerie_Emisor & "'"
        Else
            vFiltro = "NTag='" & pNTag & "'"
        End If
        '----------------------------------------------

        vSQL = "select SaltarLlenado, RefAluminio, RefEmisor, RefCarenado, AñoOF, NumeroOF, NTag, NSerie_Carenado, NSerie_Emisor, OperarioLle, OperarioTes, " & vSQLDesAlu & ", " & vSQLDesCar & " FROM " & lsTablas(iIDAlu).Tabla_Parseada & " a where " & vFiltro
        vReg = lsTablas(iIDAlu).LeerRegistro_GetRow(vSQL)
        If IsNothing(vReg) = True Then
            If pNTag <> "" Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(pNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
            End If

            If pNSerie_Emisor <> "" Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Emisor: " & pNSerie_Emisor & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
            End If

            Exit Function
        End If
        '===========================================================================================




        '===========================================================================================
        'COMPROBAR FASES ANTERIORES
        '===========================================================================================
        If vReg("RefAluminio") = "" Then 'comprobar si tiene aluminio asignado
            sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vReg("NTag")) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
            vReg = Nothing
            Exit Function
        End If

        If vReg("NumeroOF") = "" Then 'comprobar si el aluminio tiene Orden de Fabricación asignada
            sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vReg("NTag")) & vbCrLf & "No tiene Orden de Fabricación asignada.", True, Color.Red)
            vReg = Nothing
            Exit Function
        End If

        '---- comprobar si paso por fase de Llenado ----------------
        If vReg("SaltarLlenado") = False Then 'D1-112
            If vReg("OperarioLle") = "" Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vReg("NTag")) & vbCrLf & "Falta llenado.", True, Color.Red)
                vReg = Nothing
                Exit Function
            End If
        End If
        '-----------------------------------------------------------

        '---- comprobar si paso por fase de Tester ---------------------
        If vReg("OperarioTes") = "" Then
            sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vReg("NTag")) & vbCrLf & "Falta tester.", True, Color.Red)
            vReg = Nothing
            Exit Function
        End If
        '----------------------------------------------------------------
        '===========================================================================================

        fnComprobar_IDENTIFICACION_ALUMINIOS = vReg

    End Function

#End Region



#Region "FASES"

    Private Sub sbFaseAlimentacion(pTag As RFIDImpinjLibSico.Models.RFID.TagReadItem)

        '==================================================================                
        'PROCESAR LECTURA
        '==================================================================                
        Try

            If SDbl(vControlesAlimentacion.lbUniResto.Text) = 0 Then Exit Sub

            Dim vNTag As String = pTag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4)

            '---- comprobar referencia del aluminio -------------------------
            '(se comprueba si la referencia leida se corresponde con la de [escandallo_OF])
            Dim vDataRow As DataRow
            Dim vSQL As String = "select NTag,RefAluminio,NumeroOF FROM " & lsTablas(iIDAlu).Tabla_Parseada & " where NTag='" & vNTag & "' and Estado='F'"
            vDataRow = lsTablas(iIDAlu).LeerRegistro_GetRow(vSQL)
            If IsNothing(vDataRow) Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
                Exit Sub
            End If

            If vDataRow("RefAluminio") = "" Then 'comprobar si tiene aluminio asignado
                sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
                Exit Sub
            End If

            If vDataRow("NumeroOF") <> "" Then 'comprobar si el aluminio ya esta alimentado
                sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "Aluminio ya alimentado.", True, Color.Red)
                Exit Sub
            End If

            If vDataRow("RefAluminio") <> vControlesAlimentacion.lbAluminio.Tag Then 'comprobar si el aluminio es correcto
                sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "Aluminio incorrecto.", True, Color.Red)
                Exit Sub
            End If
            '-----------------------------------------------------------------

            '---- GRABAR EN [Identificacion_Aluminio] los datos de alimentacion --------                
            If fnActualizarIdentificacionAluminio(vDataRow("NTag"), "FechaHoraAli='" & Now.ToString("yyyyMMdd") & Now.ToString("HHmmss") & "',AñoOF='" & vControlesAlimentacion.lbNOrden.Tag1 & "',NumeroOF='" & vControlesAlimentacion.lbNOrden.Text & "',RefEmisor='" & vControlesAlimentacion.lbNOrden.Tag & "',RefCarenado='" & vControlesAlimentacion.lbUniAli.Tag & "',OperarioAli='" & vCodOper & "'") = False Then
                Exit Sub
            End If
            '--------------------------------------------------------------

            '---- ACTUALIZAR LAS UNIDADES ALIMENTADAS EN [CABECERA_OF] --------                
            If fnActualizarCabeceraOF(vControlesAlimentacion.lbNOrden.Text, vControlesAlimentacion.lbNOrden.Tag1, "Estado='" & strEstadosFabricacion_Codigos.EnCurso & "', Alimentadas=Alimentadas+1") = False Then
                Exit Sub
            End If
            '------------------------------------------------------------------



            '================================================================================================= 'D1-152
            'LEER UNIDADES ALIMENTADAS
            '(Se lee para tener controladas las unidades que se rechazan en otras fases)
            '=================================================================================================
            Dim vAñoOF As String = vControlesAlimentacion.lbNOrden.Tag1
            Dim vNumeroOF As String = vControlesAlimentacion.lbNOrden.Text
            Dim vTabla As String = "[" & vCodEmpre & vAñoOF & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"
            Dim vRegAli As DataRow
            Dim vCantidad As Short = 0
            Dim vAlimentadas As Short = 0

            Try

                vSQL = "select cantidad,alimentadas from " & vTabla & " where numeroOF='" & vNumeroOF & "'"
                vRegAli = lsTablas(iCOF).LeerRegistro_GetRow(vSQL)
                If IsNothing(vRegAli) = True Then
                    sbGrabarSQLlog(lsTablas(iCOF), "modRFID", "Numero de orden no encontrada: " & vNumeroOF)
                Else
                    vCantidad = vRegAli("cantidad")
                    vAlimentadas = vRegAli("alimentadas")
                End If

                vRegAli = Nothing

                'vControlesAlimentacion.lbUniAli.Text = SDbl(vControlesAlimentacion.lbUniAli.Text) + 1
                'vControlesAlimentacion.lbUniResto.Text = SDbl(vControlesAlimentacion.lbUniResto.Text) - 1
                'vControlesAlimentacion.lbNTag.Text = vNTag

                vControlesAlimentacion.lbUniAli.Text = vAlimentadas
                vControlesAlimentacion.lbUniResto.Text = vCantidad - vAlimentadas

                '---- D1-155 -----------------------------------------
                'vControlesAlimentacion.lbNTag.Text = vNTag
                'vControlesAlimentacion.lbNTag.Tag = pTag.EPC 'D1-154

                If vControlesAlimentacion.lbNTag.Text = "" Then 'primera lectura (todavia no hay última lectura)
                    vControlesAlimentacion.lbNTag.Text = vNTag
                    vControlesAlimentacion.lbNTag.Tag = pTag.EPC
                Else
                    'comprobar si ya hay segunda lectura
                    If vControlesAlimentacion.lbNTag2.Text = "" Then
                        vControlesAlimentacion.lbNTag2.Text = vNTag
                        vControlesAlimentacion.lbNTag2.Tag = pTag.EPC
                    Else 'ya hay dos lecturas
                        '(se quita la penultima lectura. Y pasa la ultima a penultima)
                        vControlesAlimentacion.lbNTag.Text = vControlesAlimentacion.lbNTag2.Text
                        vControlesAlimentacion.lbNTag.Tag = vControlesAlimentacion.lbNTag2.Tag
                        vControlesAlimentacion.lbNTag2.Text = vNTag
                        vControlesAlimentacion.lbNTag2.Tag = pTag.EPC
                    End If
                End If
                '-------------------------------------------------------

            Catch ex As Exception
                sbOnERROR("modRFID", ex.Message, "[Obteniendo unidades alimentadas][NumeroOF=" & vNumeroOF & "] - " & ex.ToString, False)
            End Try
            '=================================================================================================



            If SDbl(vControlesAlimentacion.lbUniResto.Text) = 0 Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Alimentación finalizada.", True, Color.Green)
            End If

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Tag.EPC=" & pTag.EPC & "]")
        End Try
        '==================================================================                

    End Sub

    Private Sub sbFaseLlenado(pTag As Models.RFID.TagReadItem)

        '==================================================================                
        'PROCESAR LECTURA
        '==================================================================                
        Try

            '---- comprobar si el Tag ya esta leído ------------------------------------
            '(al quitar uno de los aluminios, se vacia el buffer)
            If vControlesLlenado.lbAluminioN1.Tag1 = pTag.EPC Or vControlesLlenado.lbAluminioN2.Tag1 = pTag.EPC Then Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
            '---------------------------------------------------------------------------



            '========================================================================================================= 'D1-154
            'COMPROBAR SI ESTAN OCUPADAS LAS DOS BOCAS DE LLENADO
            '=========================================================================================================
            ''(Para mostrar lectura ignorada)
            'If vControlesLlenado.lbAluminioN1.Tag <> "" And vControlesLlenado.lbAluminioN2.Tag <> "" Then
            '    If vConfigRFID.LecturaUnica = True Then
            '        vControlesLlenado.btnLecturasIgnoradas.Width = 236 'se oculta/muestra cambiando el Width. Con Visible se bloquea.
            '    End If
            '    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
            'End If

            If vControlesLlenado.lbAluminioN1.Tag <> "" And vControlesLlenado.lbAluminioN2.Tag <> "" Then
                vTagIgnorados.Add(pTag.EPC) 'Guardar el tag ignorado                
                Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
            End If
            '=========================================================================================================



            Dim vNTag As String = pTag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4)

            '---- comprobar referencia del aluminio -------------------------
            '(se comprueba si el tag leido tiene aluminio asignado)
            Dim vDataRow As DataRow
            Dim vSQL As String = "Select saltarLlenado, RefAluminio, NumeroOF, AñoOF, OperarioLle FROM " & lsTablas(iIDAlu).Tabla_Parseada & " where NTag='" & vNTag & "'"
                vDataRow = lsTablas(iIDAlu).LeerRegistro_GetRow(vSQL)
                If IsNothing(vDataRow) Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
                    rfidReader.ClearBuffer()
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If

                If vDataRow("RefAluminio") = "" Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
                    rfidReader.ClearBuffer()
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If

                If vDataRow("NumeroOF") = "" Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene Orden de Fabricación asignada.", True, Color.Red)
                    rfidReader.ClearBuffer()
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
                '-----------------------------------------------------------------



                '---- IGNORAR SI EL TAG LEIDO YA ESTA LLENADO ------------            
                If vDataRow("OperarioLle") <> "" Then Exit Sub 'Por si lo vuelve a detectar la antena despues del llenado
                If vDataRow("SaltarLlenado") = True Then Exit Sub 'comprobar si se salta la fase LLENADO 'D1-112
                '---------------------------------------------------------



                '---- comprobar si ya ahi leido aluminio n1 --------------
                If vControlesLlenado.lbAluminioN1.Tag <> "" Then
                    vControlesLlenado.lbAluminioN2.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & vDataRow("RefAluminio") & "'")
                    vControlesLlenado.lbAluminioN2.Tag = vDataRow("RefAluminio")
                    vControlesLlenado.lbAluminioN2.Tag1 = pTag.EPC
                    'vControlesLlenado.vCantidadN2 = SDbl(fnBuscarAluminio(vDataRow("NumeroOF"), "cantidad"))
                    vControlesLlenado.vCantidadN2 = SDbl(fnBuscarComponenteEscandallo(strSubTiposProductosConstantes.cAceite, vDataRow("NumeroOF"), vDataRow("AñoOF"), "CantidadUnidad")) * 1000
                    vControlesLlenado.lbCantidad.Tag = vControlesLlenado.vCantidadN2.ToString
                    vControlesLlenado.btnBoton2.Text = Val(vNTag)
                Else
                    vControlesLlenado.lbAluminioN1.Text = lsTablas(iArt).Leer_Registro_Libre(lsTablas(iArt).Tabla, "descripcion", "referencia='" & vDataRow("RefAluminio") & "'")
                    vControlesLlenado.lbAluminioN1.Tag = vDataRow("RefAluminio")
                    vControlesLlenado.lbAluminioN1.Tag1 = pTag.EPC
                    'vControlesLlenado.vCantidadN1 = SDbl(fnBuscarAluminio(vDataRow("NumeroOF"), "cantidad"))
                    vControlesLlenado.vCantidadN1 = SDbl(fnBuscarComponenteEscandallo(strSubTiposProductosConstantes.cAceite, vDataRow("NumeroOF"), vDataRow("AñoOF"), "CantidadUnidad")) * 1000
                    vControlesLlenado.lbCantidad.Tag = vControlesLlenado.vCantidadN1.ToString
                    vControlesLlenado.btnBoton1.Text = Val(vNTag)
                End If
                '---------------------------------------------------------



                '---- comprobar si son iguales -----------            
                If vControlesLlenado.lbAluminioN1.Tag <> "" And vControlesLlenado.lbAluminioN2.Tag <> "" Then
                    'referencia
                    If vControlesLlenado.lbAluminioN1.Tag <> vControlesLlenado.lbAluminioN2.Tag Then
                        vControlesLlenado.lbCantidad.Text = "¡¡Detectados aluminios diferentes!!"
                        vControlesLlenado.lbCantidad.Tag = "" 'cantidad a llenar
                        vControlesLlenado.lbCantidad.Color_Solido = Color.Red
                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If

                    'cantidad
                    If vControlesLlenado.vCantidadN1 <> vControlesLlenado.vCantidadN2 Then
                        vControlesLlenado.lbCantidad.Text = "¡¡Las cantidades son diferentes!!"
                        vControlesLlenado.lbCantidad.Tag = "" 'cantidad a llenar
                        vControlesLlenado.lbCantidad.Color_Solido = Color.Red
                        Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    End If
                End If
                '-----------------------------------------

                vControlesLlenado.lbCantidad.Color_Solido = Color.Green
                vControlesLlenado.lbCantidad.Text = vControlesLlenado.lbCantidad.Tag & " ml."

            Catch ex As Exception
                sbOnERROR("modRFID", ex.Message, "[Tag.EPC=" & pTag.EPC & "]")
        End Try
        '==================================================================                

    End Sub

    Private Sub sbFaseTester(pTag As Models.RFID.TagReadItem, pTipoTag As String)
        Dim vReg As DataRow
        Dim vNTag As String = ""
        Dim vSQL As String = ""

        If pTag.EPC.Length < 12 Then Exit Sub



        ''========================================================================================================= #borrar# - 17/06/2020
        ''controlar si ya hay aluminio y carenado
        ''=========================================================================================================
        'If vControlesTester.lbNTag.Text <> "" And vControlesTester.lbNSerie.Text <> "" Then
        '    '---- avisar de lectura ignorada ----------------------
        '    If vConfigRFID.LecturaUnica = True Then
        '        vControlesTester.btnLecturasIgnoradas.Width = 236
        '    End If
        '    '------------------------------------------------------
        '    Exit Sub
        'End If
        ''=========================================================================================================



        '=========================================================================================================
        'PROCESAR LECTURA ALUMINIO
        '=========================================================================================================
        Try

            '---- comprobar si ya esta leido Aluminio ----
            If pTipoTag = strTipoTag.Aluminio Then
                If vControlesTester.lbNTag.Text <> "" Then
                    ''---- avisar de lectura ignorada ----------------------
                    'If vConfigRFID.LecturaUnica = True Then
                    '    vControlesTester.btnLecturasIgnoradas.Width = 236
                    'End If
                    ''------------------------------------------------------

                    vTagIgnorados.Add(pTag.EPC) 'Guardar el tag ignorado 'D1-154
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>                    
                End If

                vNTag = pTag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4)

                Try
                    '======================================================================
                    'Buscar aluminio 
                    '======================================================================
                    Dim vSQLDes As String = "(select isnull(Descripcion,'') FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=a.RefAluminio) as Descripcion"
                    vSQL = "select RefAluminio, RefEmisor, RefCarenado, AñoOF, NumeroOF, Operario, OperarioAli, OperarioLle, OperarioTes, " & vSQLDes & ", SaltarLlenado FROM " & lsTablas(iIDAlu).Tabla_Parseada & " a where NTag='" & vNTag & "'"

                    vReg = lsTablas(iIDAlu).LeerRegistro_GetRow(vSQL)
                    If IsNothing(vReg) = True Then
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
                        Exit Sub
                    End If

                    If vReg("RefAluminio") = "" Then 'comprobar si tiene aluminio asignado
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene aluminio asignado.", True, Color.Red)
                        Exit Sub
                    End If

                    If vReg("NumeroOF") = "" Then 'comprobar si el aluminio tiene Orden de Fabricación asignada
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "No tiene Orden de Fabricación asignada.", True, Color.Red)
                        Exit Sub
                    End If

                    '---- comprobar si paso por fase de Llenado -----------------
                    If vReg("SaltarLlenado") = False Then 'D1-112
                        If vReg("OperarioLle") = "" Then
                            sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & Val(vNTag) & vbCrLf & "Falta llenado.", True, Color.Red)
                            Exit Sub
                        End If
                    End If
                    '------------------------------------------------------------

                    '---- IGNORAR SI EL TAG LEIDO YA HA PASADO EL TEST ------------
                    '(Por si lo vuelve a detectar la antena despues del Tester)
                    If vReg("OperarioTes") <> "" Then Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                    '--------------------------------------------------------------

                    vControlesTester.lbCliente.Tag = vReg("RefAluminio")
                    vControlesTester.lbCliente.Tag1 = vReg("AñoOF")
                    vControlesTester.lbNTag.Text = Val(vNTag)
                    vControlesTester.lbNTag.Tag = vReg("NumeroOF")
                    vControlesTester.lbNTag.Tag1 = vReg("Operario") & "," & vReg("OperarioAli") & "," & vReg("OperarioLle") 'operarios fases                                        
                    vControlesTester.lbDesAluminio.Text = vReg("Descripcion")
                    vControlesTester.lbDesAluminio.ForeColor = Color.Green
                    vControlesTester.lbDesAluminio.Tag = vReg("RefEmisor")
                    vControlesTester.lbDesAluminio.Tag1 = vReg("RefCarenado")
                    vControlesTester.pnAluminio.Tag = pTag.EPC

                    '---- Mostrar los datos del carenado ------------------- D2-250
                    '(no se requiere lectura RFID del carenado)
                    If vConfig.Lectura_Carenado_Requerida = False Then
                        vControlesTester.lbNSerie.Text = ""
                        vControlesTester.lbDesCarenado.Tag = vReg("RefCarenado")
                        vControlesTester.lbDesCarenado.Text = lsTablas(iCar).Leer_Registro_Libre(lsTablas(iArt).Tabla_Parseada, "Descripcion", "Referencia='" & vReg("RefCarenado") & "'")
                        vControlesTester.lbDesCarenado.ForeColor = Color.Green
                        vControlesTester.lbNSerie.ForeColor = Color.Green
                        vControlesTester.pnCarenado.Tag = ""
                    End If
                    '-------------------------------------------------------
                    '======================================================================



                    '======================================================================
                    'BUSCAR EL CLIENTE
                    '======================================================================                    
                    Try
                        If vReg("NumeroOF").ToString.Substring(0, 1) = strTiposOF.Stock Then
                            vControlesTester.lbCliente.Text = "STOCK"
                        Else
                            Dim vNombreTabla As String = "[" & vCodEmpre & vReg("AñoOF") & fnQuitarEmpresaAñoTabla(lsTablas(iCOF).Tabla) & "]"
                            vControlesTester.lbCliente.Text = lsTablas(iCOF).Leer_Registro_Libre(vNombreTabla, "NombreCliente", "NumeroOF='" & vReg("NumeroOF") & "'")
                        End If
                    Catch ex As Exception
                        sbOnERROR("modRFID", ex.Message, "[Buscando cliente de OF][NTag=" & vControlesTester.lbNTag.Text & "] - " & ex.ToString)
                    End Try
                    '======================================================================

                Catch ex As Exception
                    sbOnERROR("modRFID", ex.Message, "[Buscando aluminio][NTag=" & vControlesTester.lbNTag.Text & "] - " & ex.ToString)
                End Try
                '----------------------------------------
            End If
            '---------------------------------------------

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Procesando lectura aluminio][Tag.EPC=" & pTag.EPC & "]")
        End Try
        '========================================================================================================================



        '=========================================================================================================
        'PROCESAR LECTURA CARENADO
        '=========================================================================================================
        Try
            If pTipoTag = strTipoTag.Carenado Then
                If vConfig.Lectura_Carenado_Requerida Then 'D2-250
                    sbLecturaCarenado(pTag.EPC)
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Procesando lectura carenado][Tag.EPC=" & pTag.EPC & "]")
        End Try
        '=========================================================================================================



        '======================================================================
        'COMPROBAR SI EL CARENADO LEIDO SE CORRESPONDE CON EL DE [ESCANDALLO_OF]
        '======================================================================                    
        Try

            If vControlesTester.lbDesAluminio.Tag1 <> "" And vControlesTester.lbDesCarenado.Tag <> "" Then
                If vControlesTester.lbDesAluminio.Tag1.ToString.ToUpper <> vControlesTester.lbDesCarenado.Tag.ToString.ToUpper Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Carenado '" & vControlesTester.lbNSerie.Text & "'" & vbCrLf & "No valido para esta orden.", True, Color.Red)

                    vControlesTester.lbNSerie.Text = ""
                    vControlesTester.lbDesCarenado.Tag = ""
                    vControlesTester.lbDesCarenado.Text = ""
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Comprobacion de carenado][NTag=" & vControlesTester.lbNTag.Text & "] - " & ex.ToString)
        End Try
        '======================================================================

    End Sub



    ''' <summary>
    ''' Lectura de carenado y verificación
    ''' (Se utiliza en lectura RFID y lectura Cod.Barras)
    ''' pLecturaCodigoBarras: Indica si se lee con lector codigo de barras
    '''     - En este caso NO viene en Hexadecimal y no se controlan los ignorados
    '''     
    ''' Autor: Pablo Glez.
    ''' Fecha: 07/12/2022
    ''' </summary>
    Public Sub sbLecturaCarenado(pNSerie As String, Optional pLecturaCodigoBarras As Boolean = False)
        Dim vReg As DataRow
        Dim vNTag As String = ""



        '=========================================================================================================
        'PROCESAR LECTURA CARENADO
        '=========================================================================================================
        Try

            '---- comprobar si ya esta leido Carenado --------------------------------------------------------------
            '(En lectura de Cod.Barras no se comprueba)
            If pLecturaCodigoBarras = False Then
                If vControlesTester.lbNSerie.Text <> "" Then
                    ''---- avisar de lectura ignorada ----------------------
                    'If vConfigRFID.LecturaUnica = True Then
                    '    vControlesTester.btnLecturasIgnoradas.Width = 236
                    'End If
                    ''------------------------------------------------------

                    vTagIgnorados.Add(pNSerie) 'Guardar el tag ignorado 'D1-154
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>                                        
                End If
            End If
            '---------------------------------------------------------------------------------------------------



            '---- Si se lee por Codigo de Barras, no viene en Hexadecimal (ya viene convertido) y ya viene con FRHC por delante -------------------------
            If (pLecturaCodigoBarras = False) Then
                vNTag = strTipoTag.Carenado & pNSerie.Substring(strTipoTag.Carenado.Length * 2, 11)
            Else
                vNTag = pNSerie
            End If
            '-------------------------------------------------------------------------------------------------------------------------------------------



            If vNTag = strTipoTag.Carenado & "00000000000" Then Exit Sub 'D3-206







            '---- Comprobar si el carenado esta ya asignado a algun emisor ---------------------------------
            Try
                'vSQL = "select NSerie_Carenado FROM " & lsTablas(iEmi).Tabla_Parseada & " where NSerie_Carenado='" & vNTag & "'" 'D1-165
                vSQL = "select NSerie_Carenado FROM " & lsTablas(iEmi).Tabla_Parseada & " where NSerie_Carenado='" & vNTag & "' and Rechazado='False'" 'D1-165
                vReg = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = False Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "El carenado '" & vNTag & "' ya esta asignado a un emisor.", True, Color.Red)
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If
            Catch ex As Exception
                sbOnERROR("modRFID", ex.Message, "[Buscando carenado en emisores][NSerie_carenado=" & vNTag & "] - " & ex.ToString)
            End Try
            '-----------------------------------------------------------------------------------------------

            '---- Buscar carenado -------------------
            Try

                Dim vSQLCarenadoRechazado As String = "isnull((select top 1 id FROM " & lsTablas(iRechazo).Tabla_Parseada & " where nserie=c.nserie and Tramitado='False'),'0') as Rechazado" 'D2-206
                Dim vSQLDesCa As String = "(select isnull(Descripcion,'') FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=c.Referencia) as Descripcion"
                vSQL = "select Referencia, " & vSQLDesCa & "," & vSQLCarenadoRechazado & " FROM " & lsTablas(iCar).Tabla_Parseada & " c where NSerie='" & vNTag & "'"
                vReg = lsTablas(iCar).LeerRegistro_GetRow(vSQL)
                If IsNothing(vReg) = True Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Carenado '" & vNTag & "'" & vbCrLf & "No encontrado.", True, Color.Red)
                    Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                End If

                '---- comprobar si esta rechazado ------------------------ 'D2-206
                If vReg("Rechazado") > 0 Then Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>                    
                '---------------------------------------------------------

                vControlesTester.lbNSerie.Text = vNTag
                vControlesTester.lbDesCarenado.Tag = vReg("referencia")
                vControlesTester.lbDesCarenado.Text = vReg("Descripcion")
                vControlesTester.lbDesCarenado.ForeColor = Color.Green
                vControlesTester.lbNSerie.ForeColor = Color.Green
                vControlesTester.pnCarenado.Tag = pNSerie

            Catch ex As Exception
                sbOnERROR("modRFID", ex.Message, "[Buscando carenado][NSerie=" & vNTag & "] - " & ex.ToString)
            End Try
            '----------------------------------------

            '---------------------------------------------

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Procesando lectura carenado][Tag.EPC=" & pNSerie & "]")
        End Try
        '=========================================================================================================



        '======================================================================
        'COMPROBAR SI EL CARENADO LEIDO SE CORRESPONDE CON EL DE [ESCANDALLO_OF]
        '======================================================================                    
        Try

            If vControlesTester.lbDesAluminio.Tag1 <> "" And vControlesTester.lbDesCarenado.Tag <> "" Then
                If vControlesTester.lbDesAluminio.Tag1.ToString.ToUpper <> vControlesTester.lbDesCarenado.Tag.ToString.ToUpper Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "Carenado '" & vControlesTester.lbNSerie.Text & "'" & vbCrLf & "No valido para esta orden.", True, Color.Red)

                    vControlesTester.lbNSerie.Text = ""
                    vControlesTester.lbDesCarenado.Tag = ""
                    vControlesTester.lbDesCarenado.Text = ""
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Comprobacion de carenado][NTag=" & vControlesTester.lbNTag.Text & "] - " & ex.ToString)
        End Try
        '======================================================================

    End Sub



    Private Sub sbIniciarFaseEmbalaje(pTag As Models.RFID.TagReadItem, pTipoTag As String)
        Dim vReg As DataRow
        Dim vNTag As String = ""
        Dim vNSerie_Emisor As String = ""
        Dim vSQL As String = ""


        'Se pone justo antes de llamar a este Sub. (07/05/2020) 
        'If tag.EPC.Length < 12 Then Exit Sub 

        '======================================================================
        'FILTRO PARA LEER EL TAG ALUMINIO
        '======================================================================
        Try

            If pTipoTag = strTipoTag.Aluminio Then
                vNTag = pTag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4)

                '---- Comprobar si el tag coincide con el orden de cola ---------------- 'D2-209
                If vConfig.ControlColaEmbalaje Then
                    If vColaEmbalaje.NSerie_Aluminio = "" Then 'Es la primera lectura de cola
                        sbLeerColaEmbalaje("", "Lectura aluminio-Inicial")
                        vControlesEmbalaje.lbSiguiente.Text = "(Siguiente: " & SDbl(vColaEmbalaje.NSerie_Aluminio) & ")"
                    End If

                    If vColaEmbalaje.NSerie_Aluminio = "" Then
                        rfidReader.InventoryStop()

                        vTagIgnorados.Add(pTag.EPC) 'Guardar el tag ignorado
                        vUltimaLectura = ""
                        sbGrabarArchivoInfo("Seguimiento_ColaEmbalaje", "[Aluminio leido:" & vNTag & "] - No hay Emisores con test OK.")
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Tag: " & vNTag & vbCrLf & "No hay Emisores con test OK.", True, Color.Red)

                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                        Exit Sub
                    End If

                    If vColaEmbalaje.NSerie_Aluminio <> vNTag Then
                        vTagIgnorados.Add(pTag.EPC) 'Guardar el tag ignorado 
                        sbGrabarArchivoInfo("Seguimiento_ColaEmbalaje", "[Aluminio de cola=" & vColaEmbalaje.NSerie_Aluminio & "][Aluminio leido:" & vNTag & "] - Fuera de cola.")
                        Exit Sub
                    End If
                End If
                '-----------------------------------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Filtro aluminio][NTag=" & vNTag & "] - " & ex.ToString)
        End Try
        '===========================================================================================



        '======================================================================
        'FILTRO PARA LEER EL TAG DE EMISOR
        '======================================================================
        Try

            If pTipoTag = strTipoTag.Emisor Then
                vNSerie_Emisor = strTipoTag.Emisor & pTag.EPC.Substring(strTipoTag.Emisor.Length * 2, 11)

                '---- Comprobar si el tag coincide con el orden de cola ---------------- 'D2-209
                If vConfig.ControlColaEmbalaje Then
                    If vColaEmbalaje.NSerie_Emisor = "" Then 'Es la primera lectura de cola
                        sbLeerColaEmbalaje("", "Lectura Emisor-Inicial")
                        vControlesEmbalaje.lbSiguiente.Text = "(Siguiente: " & SDbl(vColaEmbalaje.NSerie_Aluminio) & ")"
                    End If

                    If vColaEmbalaje.NSerie_Emisor = "" Then
                        rfidReader.InventoryStop()

                        vTagIgnorados.Add(pTag.EPC) 'Guardar el tag ignorado 
                        vUltimaLectura = ""
                        sbGrabarArchivoInfo("Seguimiento_ColaEmbalaje", "[Emisor leido:" & vNSerie_Emisor & "] - No hay Emisores con test OK.")
                        sbMostrarMensaje(eTipoMensaje.Info, True, "Emisor: " & vNSerie_Emisor & vbCrLf & "No hay Emisores con test OK.", True, Color.Red)

                        rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                        Exit Sub
                    End If

                    If vColaEmbalaje.NSerie_Emisor <> vNSerie_Emisor Then
                        vTagIgnorados.Add(pTag.EPC) 'Guardar el tag ignorado 
                        sbGrabarArchivoInfo("Seguimiento_ColaEmbalaje", "[Emisor leido:" & vNSerie_Emisor & "] - Fuera de cola.")
                        Exit Sub
                    End If
                End If
                '-----------------------------------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Filtro emisor][vNSerieEmisor=" & vNSerie_Emisor & "] - " & ex.ToString)
        End Try
        '===========================================================================================



        If fnFaseEmbalaje(vNTag, vNSerie_Emisor) = False Then Exit Sub



        sbLeerColaEmbalaje(vControlesEmbalaje.lbNTag.Tag, "Lectura despues de embalaje") 'D2-209
        vControlesEmbalaje.lbSiguiente.Text = "(Siguiente: " & SDbl(vColaEmbalaje.NSerie_Aluminio) & ")"

        sbVaciarBufferIgnorados("sbIniciarFaseEmbalaje") 'D1-224

        ' *** Pendiente de que lo revise Pablo y me diga si se descomenta. *****
        'vColaEmbalaje.NSerie_Aluminio = ""
        'vColaEmbalaje.NSerie_Emisor = ""
        ' ***********************************************************************

    End Sub

    Public Function fnFaseEmbalaje(pNTag As String, pNSerie_Emisor As String) As Boolean
        'DEVUELVE 'TRUE' si se completa correctamente la fase
        Dim vReg As DataRow
        Dim vNTag As String = ""
        Dim vNSerie_Emisor As String = ""



        fnFaseEmbalaje = False



        '===========================================================================================
        'Buscar el registro en [IDENTIFICACION_ALUMINIOS]
        'Comprobar Fases Anteriores
        '===========================================================================================
        Try
            vReg = fnComprobar_IDENTIFICACION_ALUMINIOS(pNTag, pNSerie_Emisor)
            If IsNothing(vReg) = True Then
                Exit Function
            End If
        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Comprobar IDENTIFICACION_ALUMINIOS][NTag=" & pNTag & "][NSerie_Emisor=" & pNSerie_Emisor & "] - " & ex.ToString)
            Exit Function
        End Try

        vNTag = vReg("NTag")
        vNSerie_Emisor = vReg("NSerie_Emisor")
        '===========================================================================================



        '=========================================================================================================
        'COMPROBAR SI LA LECTURA ES LA PRIMERA DE UN NUEVO EMBALAJE (ESTO ERA ANTES CUANDO SE LEIAN LOS DOS TAG (ALUMINIO Y EMISOR)
        '---------------------------------------------------------------------------------------------------------
        'SI HAY EMBALAJE MOSTRADO --> GRABAMOS EL EMBALAJE QUE TENEMOS EN PANTALLA ANTES DE MOSTRAR EL SIGUIENTE
        '=========================================================================================================
        Try
            If fnGrabacionEmbalaje() = False Then
                Exit Function
            End If
        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Grabar embalaje][NTag=" & vNTag & "][NSerie_Emisor=" & vNSerie_Emisor & "] - " & ex.ToString)
        End Try
        '==========================================================================================================



        '==========================================================================================================
        'MOSTRAR DATOS DE LECTURA DEL ALUMINIO
        '==========================================================================================================
        sbLimpiarOpcionalesEmbalaje()

        Try
            '---- Mostrar datos lectura aluminio --------------------------
            With vControlesEmbalaje
                .pnTitulo.Tag = vReg("NumeroOF")
                .pnTitulo.Tag1 = vReg("AñoOF")
                .lbCarenado.Text = vReg("DescripcionCar")
                .lbCarenado.Tag = vReg("RefCarenado")
                .lbCarenado.Tag1 = vReg("NSerie_Carenado")
                .lbCarenado.ForeColor = Color.Blue
                .lbAluminio.Text = vReg("DescripcionAlu")
                .lbAluminio.Tag = vReg("RefAluminio")
                .lbAluminio.Tag1 = vReg("NSerie_Emisor")  'nº serie de emisor asignado a aluminio (para verificar la lectura del tag de emisor)
                .lbAluminio.ForeColor = Color.Blue
                .lbNTag.Text = SDbl(vNTag)
                .lbNTag.Tag = vNTag
            End With
            '--------------------------------------------------------------
        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Datos lectura Registro ID_ALUMINIO ][NTag=" & vNTag & "][NSerie_Emisor=" & vNSerie_Emisor & "] - " & ex.ToString)
        End Try
        '==========================================================================================================



        '==========================================================================================================
        'MOSTRAR DATOS DEL EMISOR
        '==========================================================================================================
        Dim vSQLDesEmi As String = "ISNULL((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=a.RefEmisor),'NULL') as DescripcionEmi"

        Try
            vSQLDesEmi = "isnull((select Descripcion FROM " & lsTablas(iArt).Tabla_Parseada & " WHERE referencia=e.Referencia),'NULL') as DescripcionEmi"
            vSQL = "select Referencia, " & vSQLDesEmi & " FROM " & lsTablas(iEmi).Tabla_Parseada & " e where NSerie='" & vNSerie_Emisor & "'"
            vReg = lsTablas(iEmi).LeerRegistro_GetRow(vSQL)
            If IsNothing(vReg) = True Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "Emisor no encontrado." & vbCrLf & "'" & vNSerie_Emisor & "'.", True, Color.Red)
                Exit Function  '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
            End If

            With vControlesEmbalaje
                .lbEmisor.Text = vReg("DescripcionEmi")
                .lbEmisor.Tag = vReg("Referencia")
                .lbEmisor.Tag1 = vNSerie_Emisor
                .lbEmisor.ForeColor = Color.Blue
            End With
        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Datos del Emisor][NTag=" & vNTag & "][NSerie_Emisor=" & vNSerie_Emisor & "] - " & ex.ToString)
        End Try
        '==========================================================================================================



        '======================================================================
        'LEER OPCIONALES Y ADICIONALES
        '======================================================================                    
        Try

            Dim vNombreTablaArt As String = "[" & vCodEmpre & vControlesEmbalaje.pnTitulo.Tag1 & fnQuitarEmpresaAñoTabla(lsTablas(iArt).Tabla) & "]"
            Dim vNombreTablaEsc As String = "[" & vCodEmpre & vControlesEmbalaje.pnTitulo.Tag1 & fnQuitarEmpresaAñoTabla(lsTablas(iEOF).Tabla) & "]"
            Dim vSQLDesEScandallo As String = "isnull((select Descripcion FROM " & vNombreTablaArt & " WHERE referencia=e.Referencia),'NULL') as Descripcion"
            Dim vTexto As String = ""

            vSQL = "SELECT tipo, CantidadUnidad, " & vSQLDesEScandallo & " FROM " & vNombreTablaEsc & " e WHERE NumeroOF='" & vControlesEmbalaje.pnTitulo.Tag & "' and (tipo='A' or tipo='O') ORDER BY id"
            lsTablas(iEOF).Lector_Cargar(vSQL)
            If IsNothing(lsTablas(iEOF).Lector) = False Then
                Try

                    Do Until lsTablas(iEOF).Lector.Read = False
                        vTexto = ("(" & CInt(lsTablas(iEOF).Lector("CantidadUnidad")) & ")").PadRight(5, " ") & " - " & lsTablas(iEOF).Lector("Descripcion")
                        If lsTablas(iEOF).Lector("Tipo") = "O" Then 'OPCIONALES
                            If vControlesEmbalaje.lbOpcional1.Text = "" Then
                                vControlesEmbalaje.lbOpcional1.Text = vTexto
                            Else
                                If vControlesEmbalaje.lbOpcional2.Text = "" Then
                                    vControlesEmbalaje.lbOpcional2.Text = vTexto
                                Else
                                    If vControlesEmbalaje.lbOpcional3.Text = "" Then
                                        vControlesEmbalaje.lbOpcional3.Text = vTexto
                                    Else
                                        If vControlesEmbalaje.lbOpcional4.Text = "" Then
                                            vControlesEmbalaje.lbOpcional4.Text = vTexto
                                        Else
                                            vControlesEmbalaje.lbOpcional5.Text = vTexto
                                        End If
                                    End If
                                End If
                            End If
                        Else 'ADICIONALES
                            If vControlesEmbalaje.lbAdicional1.Text = "" Then
                                vControlesEmbalaje.lbAdicional1.Text = vTexto
                            Else
                                If vControlesEmbalaje.lbAdicional2.Text = "" Then
                                    vControlesEmbalaje.lbAdicional2.Text = vTexto
                                Else
                                    If vControlesEmbalaje.lbAdicional3.Text = "" Then
                                        vControlesEmbalaje.lbAdicional3.Text = vTexto
                                    Else
                                        If vControlesEmbalaje.lbAdicional4.Text = "" Then
                                            vControlesEmbalaje.lbAdicional4.Text = vTexto
                                        Else
                                            vControlesEmbalaje.lbAdicional5.Text = vTexto
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    Loop

                Catch ex As Exception
                    sbOnERROR("modRFID", ex.Message, "[Mostrando opcionales/adicionales][NumeroOF=" & vReg("numeroOF") & "] - " & ex.ToString)
                End Try
            End If

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, "[Lectura opcionales/adicionales][NTag=" & vNTag & "] - " & ex.ToString)
        End Try

        lsTablas(iEOF).Lector_Cerrar()
        '======================================================================

        fnFaseEmbalaje = True

    End Function

#End Region



#Region "Procedimientos"
    Public Sub sbLeerColaEmbalaje(pTagActual As String, Optional pOrigen As String = "")
        'DEVUELVE EL NSERIE QUE SE ESPERA PARA LEER

        Dim vRegCola As DataRow
        Dim vSQL As String = "select top 1 NTag, NSerie_Emisor FROM " & lsTablas(iIDAlu).Tabla_Parseada & " WHERE NTag<>'" & pTagActual & "' AND len(FechaHoraTest)=14 ORDER BY FechaHoraTest"

        Try

            vRegCola = lsTablas(iIDAlu).LeerRegistro_GetRow(vSQL)

            If IsNothing(vRegCola) = True Then
                vColaEmbalaje.NSerie_Aluminio = ""
                vColaEmbalaje.NSerie_Emisor = ""
            Else
                vColaEmbalaje.NSerie_Aluminio = vRegCola("NTag")
                vColaEmbalaje.NSerie_Emisor = vRegCola("NSerie_Emisor")
            End If

            sbGrabarArchivoInfo("Seguimiento_ColaEmbalaje", "[pTagActual=" & pTagActual & "][Tag devuelto por SQL=" & vColaEmbalaje.NSerie_Aluminio & "]-[vSQL=" & vSQL & "]")

        Catch ex As Exception
            sbGrabarSicoLog("modRFID", ex.Message, ex.ToString)
        End Try

        sbGrabarArchivoInfo("Seguimiento_LecturaCola", "[Origen=" & pOrigen & "][pTagActual=" & pTagActual & "][vColaEmbalaje.NSerie_Aluminio=" & vColaEmbalaje.NSerie_Aluminio & "][vColaEmbalaje.NSerieEmisor=" & vColaEmbalaje.NSerie_Emisor & "] [vSQL=" & vSQL & "]")

        vRegCola = Nothing

    End Sub

    Public Async Function sbConectarRFID() As Task

        If Not IsNothing(rfidReader) Then
            If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then
                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Ya esta conectado")
                'sbGrabarLogErrores(eTipoFichero.Rfid, "modGeneral", "Lector Ya Conectado")
                sbMostrarMensaje(eTipoMensaje.Sin_Mensaje, False)
                Return
            Else
                sbGrabarSicoLog("modRFID", "Error de conexion con lector RFID.", "[rfidReader.ConectionStatusRFID=" & rfidReader.ConectionStatusRFID.ToString & "]")
                sbMostrarMensaje(eTipoMensaje.Error_Conexion_Rfid)
                Return
            End If
        Else
            rfidReader = New RFIDImpinjLibSico.Services.RFID.RFIDReader

            '====================================================================================
            'COMPROBAR PARAMETROS DE CONEXION
            '====================================================================================
            'ip
            If vConfigRFID.IP.Trim = "" Then
                sbMostrarMensaje(eTipoMensaje.Info, True, "No hay IP configurada para el lector RFID.", True, Color.Red)
                Return
            Else
                If fnVerificarIP(vConfigRFID.IP) = False Then
                    sbMostrarMensaje(eTipoMensaje.Info, True, "La IP configurada para el lector RFID no es valida.", True, Color.Red)
                    Return
                End If
            End If
            '====================================================================================



            '====================================================================================            
            'ASIGNAR CONFIGURACION AL LECTOR
            '====================================================================================
            'rfidReader.RFID_POWER_MAX = 31 ' Potencia maxima - no obligatoria
            'rfidReader.RFID_POWER_MIN = 10 ' Potencia minima - no obligatoria

            rfidReader.RFID_Connection = vConfigRFID.IP ' Direccion IP

            If SDbl(vConfigRFID.Potencia) < 0 Then
                vConfigRFID.Potencia = 0
            End If

            If SDbl(vConfigRFID.Potencia) > 100 Then
                vConfigRFID.Potencia = 100
            End If

            rfidReader.ReadPower = vConfigRFID.Potencia  'Potencia de lectura actual            
            'rfidReader.ReadPower = 50  'Potencia de lectura actual            
            'rfidReader.ImpinjModel = ReaderModel.SpeedwayR120
            rfidReader.ImpinjModel = vConfigRFID.Modelo
            '====================================================================================

            vUltimaLectura = ""

            Await rfidReader.Connect()
            Await RFIDGetStatus()
        End If

    End Function

    Public Async Function sbDesconectarRFID() As Task

        If Not IsNothing(rfidReader) Then

            If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then

                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Desconectando.....")
                Await rfidReader.Disconnect()

                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Desconectado")
            End If

            rfidReader = Nothing

        End If

    End Function

    Public Async Function RFIDGetStatus() As Task

        If IsNothing(rfidReader) Then
            'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Desconectado")
            Return
        End If

        Select Case rfidReader.ConectionStatusRFID
            Case Models.RFID.EEstadoConexionRFID.Conectado
                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", IIf(rfidReader.ReaderReadStatus = Models.RFID.EEstadoLectura.Detenido, "Conectado: Detenido", "Conectado: Leyendo").ToString())
                sbMostrarMensaje(eTipoMensaje.Conectando_RFID, False)


            Case Models.RFID.EEstadoConexionRFID.Desconectado
                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Desconectado")


            Case Models.RFID.EEstadoConexionRFID.Conectando
                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Conectando............")


            Case Models.RFID.EEstadoConexionRFID.Desconectando
                'sbGrabarLog(eTipoFichero.Rfid, "Estado Lector", "Desconectando.........")


            Case Models.RFID.EEstadoConexionRFID.Error
                'sbGrabarLogErrores(eTipoFichero.Rfid, "modGeneral", "Erro en el Lector")                
                sbGrabarSicoLog("modRFID", "Error de conexion con lector RFID.")
                sbMostrarMensaje(eTipoMensaje.Error_Conexion_Rfid)
        End Select

        Return

    End Function

    Public Async Function fnComprobarConexionRFID() As Task(Of Boolean)

        Dim bHayConexion As Boolean = False

        sbMostrarMensaje(eTipoMensaje.Conectando_RFID, True, "", False, Color.Green)

        ' Se Conecta lector RFID
        Await sbConectarRFID()

        If rfidReader.ConectionStatusRFID = Models.RFID.EEstadoConexionRFID.Conectado Then
            bHayConexion = True
        Else
            ' Se cierra conexion de lector RFID
            Await sbDesconectarRFID()
        End If

        Return bHayConexion

    End Function

    Private Sub sbLimpiarDatosEmbalaje()

        With vControlesEmbalaje
            .pnTitulo.Tag = ""
            .pnTitulo.Tag1 = ""
            .lbEmisor.Text = "ESPERANDO LECTURA..."
            .lbEmisor.Tag = ""
            .lbEmisor.Tag1 = ""
            .lbEmisor.ForeColor = Color.Gray
            .lbCarenado.Text = "ESPERANDO LECTURA..."
            .lbCarenado.Tag = ""
            .lbCarenado.Tag1 = ""
            .lbCarenado.ForeColor = Color.Gray
            .lbAluminio.Text = "ESPERANDO LECTURA..."
            .lbAluminio.Tag = ""
            .lbAluminio.Tag1 = ""
            .lbAluminio.ForeColor = Color.Gray
            .lbNTag.Text = "- - -"
            .lbNTag.Tag = ""

            sbLimpiarOpcionalesEmbalaje()
        End With

    End Sub

    Private Sub sbLimpiarOpcionalesEmbalaje()

        With vControlesEmbalaje
            '---- LIMPIAR ADICIONALES Y OPCIONALES ----------
            .lbOpcional1.Text = ""
            .lbOpcional2.Text = ""
            .lbOpcional3.Text = ""
            .lbOpcional4.Text = ""
            .lbOpcional5.Text = ""

            .lbAdicional1.Text = ""
            .lbAdicional2.Text = ""
            .lbAdicional3.Text = ""
            .lbAdicional4.Text = ""
            .lbAdicional5.Text = ""
            '------------------------------------------------
        End With

    End Sub

    Public Sub sbVaciarBufferIgnorados(pOrigen As String)
        'ELIMINA DEL BUFFER LOS TAG LEIDOS PERO IGNORADOS

        Try
            If IsNothing(rfidReader) = False Then rfidReader.InventoryStop()

            For i As Short = 1 To vTagIgnorados.Count
                If IsNothing(rfidReader) = True Then
                    sbGrabarSicoLog("modRFID", "rfidReader=NOTHING", "[vTagIgnorados.count=" & vTagIgnorados.Count & "][i=" & i & "][pOrigen=" & pOrigen & "]") '#segumiento# 'D2-166
                    Exit For
                End If
                rfidReader.ClearBuffer(vTagIgnorados(i))
            Next

        Catch ex As Exception
            sbOnERROR("modRFID", ex.Message, ex.ToString)
        End Try

        vTagIgnorados.Clear()

        If IsNothing(rfidReader) = False Then rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

    End Sub

#End Region



#Region "EVENTOS LECTOR"
    Private Async Sub rfidReader_Tag_Read(sender As Object, e As EventArgs) Handles rfidReader.Tag_Read

        Try

            If TypeOf sender Is Models.RFID.TagReadItem Then
                Dim tag As Models.RFID.TagReadItem = sender '(Models.RFID.TagReadItem) sender

                '*** NO ES NECESARIO CON LA ULTIMA ACTUALIZACION DE LA LIBRERIA ********************************** '16/06/2020
                ''=================================================================================
                ''Controlar RSSID maxima (D1-134)
                ''=================================================================================
                'If vConfigRFID.RSSID_Maximo > 0 Then
                '    If tag.ReadPower * (-1) > vConfigRFID.RSSID_Maximo Then
                '        '---- mostrar botón Lecturas Ignoradas --------------
                '        Select Case vOrigenLectura
                '            Case eOrigenLectura.Alimentacion
                '                'vControlesAlimentacion.btnLecturasIgnoradas.Visible = True
                '                vControlesAlimentacion.btnLecturasIgnoradas.Width = 236 'se oculta/muestra cambiando el Width. Con Visible se bloquea.

                '            Case eOrigenLectura.Llenado
                '                'Application.DoEvents() '#para_prueba#
                '                'vControlesLlenado.btnLecturasIgnoradas.Visible = True
                '                vControlesLlenado.btnLecturasIgnoradas.Width = 236 'se oculta/muestra cambiando el Width. Con Visible se bloquea.

                '            Case eOrigenLectura.Tester
                '                'vControlesTester.btnLecturasIgnoradas.Visible = True
                '                vControlesTester.btnLecturasIgnoradas.Width = 236 'se oculta con Width porque con Visible se bloquea.

                '            Case eOrigenLectura.Embalaje
                '                'vControlesEmbalaje.btnLecturasIgnoradas.Visible = True
                '                vControlesEmbalaje.btnLecturasIgnoradas.Width = 236 'se oculta con Width porque con Visible se bloquea.
                '        End Select
                '        '-----------------------------------------------------
                '        Exit Sub
                '    End If
                'End If
                ''=================================================================================
                '*********************************************************************************************************



                If vUltimaLectura = tag.EPC Then
                    '---- D1-2140 -------------------------------------------
                    If vOrigenLectura = eOrigenLectura.Embalaje Then
                        If vConfig.ControlColaEmbalaje = True Then
                            vTagIgnorados.Add(tag.EPC) 'Guardar el tag ignorado 
                            sbGrabarArchivoInfo("Seguimiento_ColaEmbalaje.log", "[Ultima lectura ignorada:" & tag.EPC & "][FRHA=46524841][FRHE=46524845]")
                        End If
                    End If
                    '-------------------------------------------------------
                    Exit Sub
                End If

                vUltimaLectura = tag.EPC




                'If vMessage.Visible Then Exit Sub ' Si hay un mensaje de error en pantalla. Se omite las lecturas.



                '==================================================================
                'COMPROBAR TIPO DE TAG LEIDO
                '(Si no coincide con el tipo de tag que se desea leer, se ignora)
                '==================================================================                
                If vUltimaLectura.Length < 12 Then Exit Sub
                Dim vTipoLeido As String = fnPasar_Hexadecimal_ASCII(vUltimaLectura.Substring(0, 8))
                '==================================================================                



                Select Case vOrigenLectura
                    Case eOrigenLectura.Alimentacion
                        If vTipoLeido <> strTipoTag.Aluminio Then Exit Sub 'IGNORAR TAGS (no haria falta porque ya se inicia el reader con "rfidReader.EPC_Filter_Text")

                        '---- controlar rechazo ----
                        If vControlesAlimentacion.pnRechazo.Left >= 0 Then
                            Dim vNTag As String = tag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4)

                            Await rfidReader.InventoryStop()

                            If fnGestionarRechazo_Aluminio(vNTag) = True Then
                                vControlesAlimentacion.lbUniAli.Text = SDbl(vControlesAlimentacion.lbUniAli.Text) - 1
                                vControlesAlimentacion.lbUniResto.Text = SDbl(vControlesAlimentacion.lbUniResto.Text) + 1
                            Else
                                rfidReader.ClearBuffer(tag.EPC) 'D1-157
                            End If

                            vControlesAlimentacion.pnRechazo.Dock = DockStyle.None
                            vControlesAlimentacion.pnRechazo.Left = vControlesAlimentacion.pnRechazo.Width * -1

                            Await rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                            Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                        End If
                        '----------------------------

                        sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo datos...", False, Color.Green)

                        sbFaseAlimentacion(tag)

                        sbMostrarMensaje(eTipoMensaje.Info, False)



                    Case eOrigenLectura.Llenado
                        'If vTipoLeido <> strTipoTag.Aluminio Then Exit Sub 'IGNORAR TAGS

                        '---- controlar rechazo ----
                        If vControlesLlenado.pnRechazo.Left >= 0 Then
                            Dim vNTag As String = tag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4)

                            Await rfidReader.InventoryStop()

                            vRegistroRechazo.MotivoRechazo = "" 'En fase Llenado no hay seleccion de motivo.

                            If fnGestionarRechazo_Aluminio(vNTag) = True Then
                                '---- vaciar info del aluminio rechazado ----------------
                                If SDbl(vControlesLlenado.btnBoton1.Text) = Val(vNTag) Then
                                    vControlesLlenado.lbAluminioN1.Text = ""
                                    vControlesLlenado.lbAluminioN1.Tag = "" 'referencica del aluminio
                                    vControlesLlenado.lbAluminioN1.Tag1 = "" 'nº de tag leido (completo)
                                    vControlesLlenado.btnBoton1.Text = "" 'nº tag (solo ID_Aluminio)

                                    If vControlesLlenado.lbAluminioN2.Tag = "" Then
                                        vControlesLlenado.lbCantidad.Color_Solido = Color.FromArgb(192, 192, 0)
                                        vControlesLlenado.lbCantidad.Text = "Esperando lectura de aluminio..."
                                        vControlesLlenado.lbCantidad.Tag = "" 'cantidad a llenar                                
                                    Else
                                        vControlesLlenado.lbCantidad.Color_Solido = Color.Green
                                        vControlesLlenado.lbCantidad.Text = vControlesLlenado.vCantidadN2 & " ml."
                                        vControlesLlenado.lbCantidad.Tag = vControlesLlenado.vCantidadN2.ToString  'cantidad a llenar                                
                                    End If
                                Else
                                    If SDbl(vControlesLlenado.btnBoton2.Text) = Val(vNTag) Then
                                        vControlesLlenado.lbAluminioN2.Text = ""
                                        vControlesLlenado.lbAluminioN2.Tag = "" 'referencica del aluminio
                                        vControlesLlenado.lbAluminioN2.Tag1 = "" 'nº de tag leido (completo)
                                        vControlesLlenado.btnBoton2.Text = "" 'nº tag (solo ID_Aluminio)

                                        If vControlesLlenado.lbAluminioN1.Tag = "" Then
                                            vControlesLlenado.lbCantidad.Color_Solido = Color.FromArgb(192, 192, 0)
                                            vControlesLlenado.lbCantidad.Text = "Esperando lectura de aluminio..."
                                            vControlesLlenado.lbCantidad.Tag = "" 'cantidad a llenar                                
                                        Else
                                            vControlesLlenado.lbCantidad.Color_Solido = Color.Green
                                            vControlesLlenado.lbCantidad.Text = vControlesLlenado.vCantidadN1 & " ml."
                                            vControlesLlenado.lbCantidad.Tag = vControlesLlenado.vCantidadN1.ToString  'cantidad a llenar                                
                                        End If
                                    End If
                                End If
                                '--------------------------------------------------------

                                '---- Crear archivo de aviso de rechazo para puesto de alimentacion -----------
                                sbCrearAvisoRechazo()
                                '------------------------------------------------------------------------------
                            Else
                                rfidReader.ClearBuffer(tag.EPC) 'D1-157
                            End If

                            vControlesLlenado.pnRechazo.Dock = DockStyle.None
                            vControlesLlenado.pnRechazo.Left = vControlesLlenado.pnRechazo.Width * -1

                            'rfidReader.ClearBuffer()
                            'vUltimaLectura = ""

                            Await rfidReader.InventoryStart(vConfigRFID.LecturaUnica)

                            Exit Sub
                        End If
                        '----------------------------

                        Await rfidReader.InventoryStop()
                        'rfidReader.ClearBuffer() '#quitado_para_prueba#

                        sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo datos...", False, Color.Green)

                        sbFaseLlenado(tag)

                        sbMostrarMensaje(eTipoMensaje.Info, False)

                        Await rfidReader.InventoryStart(vConfigRFID.LecturaUnica)



                    Case eOrigenLectura.Tester
                        If vTipoLeido <> strTipoTag.Aluminio And vTipoLeido <> strTipoTag.Carenado Then Exit Sub 'IGNORAR TAGS                        

                        sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo datos...", False, Color.Green)

                        sbFaseTester(tag, vTipoLeido)

                        sbMostrarMensaje(eTipoMensaje.Info, False)



                    Case eOrigenLectura.Embalaje
                        '---- FILTRADO DE TAGS -----------------------------------
                        If tag.EPC.Length < 12 Then Exit Sub
                        If vTipoLeido <> strTipoTag.Aluminio And vTipoLeido <> strTipoTag.Emisor Then Exit Sub 'IGNORAR TAGS                        

                        If vTipoLeido = strTipoTag.Aluminio Then
                            If vControlesEmbalaje.lbNTag.Tag = tag.EPC.Substring(strTipoTag.Aluminio.Length * 2, 4) Then Exit Sub
                            '---- comprobar si el aluminio coincide con el orden de cola ------

                            '------------------------------------------------------------------
                        End If

                        If vTipoLeido = strTipoTag.Emisor Then
                            If vControlesEmbalaje.lbEmisor.Tag1 = strTipoTag.Emisor & tag.EPC.Substring(strTipoTag.Emisor.Length * 2, 11) Then Exit Sub
                        End If
                        '---------------------------------------------------------

                        '---- IGNORAR LECTURA SI SE ESTA GRABANDO EMBALAJE ---------------------- 'D2-146
                        If vGrabandoEmbalaje = True Then
                            'vControlesEmbalaje.btnLecturasIgnoradas.Width = 236 'se oculta con Width porque con Visible se bloquea.
                            vTagIgnorados.Add(tag.EPC) 'Guardar el tag ignorado 'D1-154
                            Exit Sub '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
                        End If
                        '------------------------------------------------------------------------

                        vGrabandoEmbalaje = True

                        Try

                            sbMostrarMensaje(eTipoMensaje.Info, True, "Leyendo datos...", False, Color.Green)

                            sbIniciarFaseEmbalaje(tag, vTipoLeido)

                        Catch ex As Exception
                            sbGrabarSicoLog("modRFID", ex.Message, "[Fase embalaje] - " & ex.ToString)
                        End Try

                        'sbVaciarBufferIgnorados("Tag_read") 'D1-154 / D1-224 (Se comenta linea)

                        sbMostrarMensaje(eTipoMensaje.Info, False)

                        vGrabandoEmbalaje = False

                    Case eOrigenLectura.PruebasRFID
                        vControlesPruebasRFID.lstLecturas.Items.Add((tag.ReadPower.ToString & "________").Substring(0, 8) & vTipoLeido & vUltimaLectura.Substring(8))
                        vControlesPruebasRFID.pnNTags.Text = vControlesPruebasRFID.lstLecturas.Items.Count
                End Select
            End If

        Catch ex As Exception
            sbGrabarSicoLog("modRFID", ex.Message, ex.ToString)
        End Try

    End Sub

    Private Sub rfidReader_ReaderConnectionError(sender As Object, e As EventArgs) Handles rfidReader.ReaderConnectionError
        Console.WriteLine(sender.ToString())
        'sbGrabarLog(eTipoFichero.Rfid, "Leer Tag", sender.ToString())
    End Sub

    Private Sub rfidReader_ReadStopped(sender As Object, e As EventArgs) Handles rfidReader.ReadStopped

        'sbGrabarLog(eTipoFichero.Rfid, "Leer Tag", "Lectura RFID detenida")

        If Not IsNothing(sender) Then

            'If (!string.IsNullOrEmpty(sender.ToString())) Then WriteConsoleError(sender.ToString())
        End If
    End Sub

    Private Sub rfidReader_ReadStarted(sender As Object, e As EventArgs) Handles rfidReader.ReadStarted
        'sbGrabarLog(eTipoFichero.Rfid, "Leer Tag", "Lectura RFID iniciada")
    End Sub

#End Region

End Module
