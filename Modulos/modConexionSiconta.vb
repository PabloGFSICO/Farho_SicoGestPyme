Module modConexionSiconta

#Region "DEFINICIONES"

    Public sqlConexionSiconta As New SqlClient.SqlConnection
    Public vCadenaConexionSiconta As String
    Public lsTablasSiconta As New List(Of SicoBBDD.BBDD.SQLServerBloqueos)
    Public lsAperturasSiconta As New List(Of String) 'Para guardar en cada indice de tabla los formularios en los que se esta utilizando [Formulario1][Formulario2][Formulario3]...    
    Public vTablasConAñoSiconta() As String = "MOVIMIENTOS_ANUALES|MOVIINTRACOMUNITARIA|NUMERADORES".Split("|")

    'TABLAS QUE NO LLEVAN EMPRESA
    Public vTablasSinEmpresaSiconta() As String = "EMPRESAS|".Split("|")

    '========================================================================================================
    'DEFINICION DE INDICES PARA LAS TABLAS    
    '========================================================================================================
    Public iIVASiconta As Short          'IvasSiconta
    Public iSubCuenta As Short           'Subcuentas
    Public iEmpreSiconta As Short        'Empresas
    Public iMoviSiconta As Short         'Movimientos
    Public iMoviSicontaIntra As Short         'Movimientos intracomunitarios
    Public iNumSiconta As Short          'Numeradores
    '---- Auxiliares ---------------------------
    Public vInicioAuxiliaresSiconta As Short
    Public iAuxBuscaSiconta As Integer      'Auxiliar para busqueda
    Public iAuxIvaSiconta As Integer        'Auxiliar para Iva
    Public iAuxMovSiconta As Integer        'Auxiliar para Asientos
    Public iAuxMovIntraSiconta As Integer        'Auxiliar para Asientos intracomunitarios
    Public iAuxSubSiconta As Integer        'Auxiliar para Subcuentas
    Public IcodEmpreSiconta As String = ""
    '-------------------------------------------
    '========================================================================================================

    Public vNumeroAsiento As String
    Public vNumeroEntrada As String

    Public Function fnControlBloqueosSiconta(iTabla As Integer, IdTag As String) As Boolean

        fnControlBloqueosSiconta = False

        If IsNothing(lsTablasSiconta(iTabla).Fila("id")) Then Exit Function  'cuando se llama a la funcion de bloqueo y no se esta posicionado en ningún registro viene Nothing.

        Try
            If lsTablasSiconta(iTabla).EstaBloqueado(lsTablasSiconta(iTabla).Fila("Id")) = True And lsTablasSiconta(iTabla).EstaBloqueadoPropio(lsTablasSiconta(iTabla).Fila("Id")) = False Then
                MsgBox("Registro bloqueado por '" & lsTablasSiconta(iTabla).RegistroBloqueo("NombreBloqueo").ToString() & "'", MsgBoxStyle.Information)
                fnControlBloqueosSiconta = True
                If IsNumeric(IdTag) Then
                    lsTablasSiconta(iTabla).GetDirect(IdTag)
                End If
                Exit Function
            Else
                If IsNumeric(IdTag) Then
                    If lsTablasSiconta(iTabla).DesBloquearRegistro(lsTablasSiconta(iTabla).Tabla, SDbl(IdTag)) <> 0 Then
                        MsgBox("Error al desbloquear registro.", MsgBoxStyle.Critical)
                        fnControlBloqueosSiconta = True
                        Exit Function
                    End If
                End If

                lsTablasSiconta(iTabla).BloqueaRegistro()
                If lsTablasSiconta(iTabla).Status <> 0 Then
                    MsgBox("Error al bloquear registro.", MsgBoxStyle.Critical)
                    fnControlBloqueosSiconta = True
                    Exit Function
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modConexionSiconta", ex.Message, "[Tabla=" & lsTablasSiconta(iTabla).Tabla & "][IdTag=" & IdTag & "] - " & ex.ToString)
        End Try

    End Function



#End Region

    Public Function fnExisteTablaSiconta(pTabla As String) As Boolean
        Dim lsTablaAux As New SicoBBDD.BBDD.SQLServerBloqueos

        fnExisteTablaSiconta = False

        Try
            fnAbreTablaAuxLocalSiconta(lsTablaAux, 0)
            fnExisteTablaSiconta = lsTablaAux.ExisteTabla(pTabla)
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

        fnCierraTablaAux(lsTablaAux)

        lsTablaAux = Nothing

    End Function

    Public Sub sbAbreTablaSiconta(vIndice As Integer)

        Try

            If vIndice > lsTablasSiconta.Count - 1 Then
                MsgBox("Indice de tabla excedido en apertura.", MsgBoxStyle.Critical, "Control Errores")
                Exit Sub
            End If

            lsTablasSiconta(vIndice).IdBloqueo = vIdentificadorBloqueos
            lsTablasSiconta(vIndice).NombrePC = My.Computer.Name

            lsTablasSiconta(vIndice).AbreTabla()
            If lsTablasSiconta(vIndice).Status <> 0 And lsTablasSiconta(vIndice).Status <> 4 And lsTablasSiconta(vIndice).Status <> 9 Then
                If lsTablasSiconta(vIndice).Status = 26 Then
                    MsgBox("No Existe la Tabla '" & lsTablasSiconta(vIndice).Tabla & "' en SicontaPyme.", MsgBoxStyle.Critical)
                Else
                    sbGrabarSQLlog(lsTablasSiconta(vIndice), "modConexionSiconta", "[Tabla=" & lsTablasSiconta(vIndice).Tabla & "]")
                    MsgBox("Error al abrir la tabla '" & lsTablasSiconta(vIndice).Tabla & "'." & vbCrLf & vbCrLf & lsTablasSiconta(vIndice).Status & " - " & lsTablasSiconta(vIndice).ErrorMsg, MsgBoxStyle.Critical)
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSiconta", ex.ToString)
        End Try

    End Sub

    Public Function fnAbreTablaAuxSiconta(pIndiceAux As Integer, pIndiceOriginal As Integer, pFormApertura As String, Optional pAno As String = "", Optional pEmpresa As String = "") As Boolean

        fnAbreTablaAuxSiconta = False

        Try
            '=====================================================================================================
            'COMPROBAR SI YA ESTA ABIERTA LA TABLA 
            '=====================================================================================================
            If IsNothing(lsTablasSiconta(pIndiceAux)) = False Then
                If lsTablasSiconta(pIndiceAux).ToString <> "" Then
                    '---- Comprobar si el Auxiliar se utilizo con otra tabla ----------------
                    '(para cerrar y abrirlo con la nueva tabla)
                    If lsTablasSiconta(pIndiceAux).Tabla <> lsTablasSiconta(pIndiceOriginal).Tabla Then
                        fnCierraTablaAux(lsTablasSiconta(pIndiceAux))
                        If lsAperturasSiconta(pIndiceAux).ToString <> "" Then
                            lsAperturasSiconta(pIndiceAux) = Replace(lsAperturasSiconta(pIndiceAux), "[" & pFormApertura & "]", "") 'quitar el nombre del formulario de los que tienen el indice abierto
                        End If
                    Else
                        fnAbreTablaAuxSiconta = True
                        If InStr(lsAperturasSiconta(pIndiceAux).ToString, "[" & pFormApertura & "]") = 0 Then
                            lsAperturasSiconta(pIndiceAux) = lsAperturasSiconta(pIndiceAux).ToString & "[" & pFormApertura & "]"
                        End If
                        Exit Function
                    End If
                    '-------------------------------------------------------------------------
                End If
            End If

            fnCierraTablaAux(lsTablasSiconta(pIndiceAux))
            '=====================================================================================================

            lsTablasSiconta(pIndiceAux) = New SicoBBDD.BBDD.SQLServerBloqueos()
            lsTablasSiconta(pIndiceAux).CadenaConexion = vCadenaConexionSiconta

            lsTablasSiconta(pIndiceAux).Tabla = lsTablasSiconta(pIndiceOriginal).Tabla

            If pEmpresa <> "" Then
                lsTablasSiconta(pIndiceAux).Tabla = lsTablasSiconta(pIndiceOriginal).Tabla.Replace(vCodEmpre, pEmpresa)
            End If

            If pAno <> "" Then
                lsTablasSiconta(pIndiceAux).Tabla = lsTablasSiconta(pIndiceOriginal).Tabla.Replace(vAnoCurso, pAno)
            End If

            lsTablasSiconta(pIndiceAux).CampoCodigo = lsTablasSiconta(pIndiceOriginal).CampoCodigo
            lsTablasSiconta(pIndiceAux).Campos = lsTablasSiconta(pIndiceOriginal).Campos
            lsTablasSiconta(pIndiceAux).Filtro = lsTablasSiconta(pIndiceOriginal).Filtro
            lsTablasSiconta(pIndiceAux).Ordenacion = lsTablasSiconta(pIndiceOriginal).Ordenacion

            lsTablasSiconta(pIndiceAux).AbrirCon()

            lsTablasSiconta(pIndiceAux).AbreTabla()
            If lsTablasSiconta(pIndiceAux).Status <> 0 And lsTablasSiconta(pIndiceAux).Status <> 4 And lsTablasSiconta(pIndiceAux).Status <> 9 Then
                sbGrabarSQLlog(lsTablasSiconta(pIndiceAux), "modConexionSQL", "[Tabla=" & lsTablasSiconta(pIndiceAux).Tabla & "]")
                MsgBox("Error al abrir la tabla '" & lsTablasSiconta(pIndiceAux).Tabla & "'." & vbCrLf & vbCrLf & lsTablasSiconta(pIndiceAux).Status & " - " & lsTablasSiconta(pIndiceAux).ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            Else
                lsAperturasSiconta(pIndiceAux) = ""
                lsAperturasSiconta(pIndiceAux) = lsAperturasSiconta(pIndiceAux).ToString & "[" & pFormApertura & "]"
                fnAbreTablaAuxSiconta = True
            End If
        Catch ex As Exception
            sbOnERROR("fnAbreTablaAuxSiconta", ex.ToString)
        End Try

    End Function

    Public Function fnAbreTablaAuxLocalSiconta(ByRef vConexion As SicoBBDD.BBDD.SQLServerBloqueos, pIndiceOriginal As Integer, Optional pAno As String = "", Optional pEmpresa As String = "") As Boolean

        fnAbreTablaAuxLocalSiconta = False

        Try
            '=====================================================================================================
            'COMPROBAR SI YA ESTA ABIERTA LA TABLA 
            '=====================================================================================================
            fnCierraTablaAux(vConexion)
            '=====================================================================================================

            vConexion = New SicoBBDD.BBDD.SQLServerBloqueos()
            vConexion.CadenaConexion = vCadenaConexionSiconta

            vConexion.Tabla = lsTablasSiconta(pIndiceOriginal).Tabla

            If pEmpresa <> "" Then
                vConexion.Tabla = lsTablasSiconta(pIndiceOriginal).Tabla.Replace(vCodEmpre, pEmpresa)
            End If

            If pAno <> "" Then
                If pEmpresa <> "" Then
                    vConexion.Tabla = lsTablasSiconta(pIndiceOriginal).Tabla.Replace(pEmpresa & vAnoCurso, pEmpresa & pAno)
                Else
                    vConexion.Tabla = lsTablasSiconta(pIndiceOriginal).Tabla.Replace(vCodEmpre & vAnoCurso, vCodEmpre & pAno)
                End If
            End If

            vConexion.CampoCodigo = lsTablasSiconta(pIndiceOriginal).CampoCodigo
            vConexion.Campos = lsTablasSiconta(pIndiceOriginal).Campos
            vConexion.Filtro = lsTablasSiconta(pIndiceOriginal).Filtro
            vConexion.Ordenacion = lsTablasSiconta(pIndiceOriginal).Ordenacion

            vConexion.AbrirCon()

            vConexion.AbreTabla()

            If vConexion.Status <> 0 And vConexion.Status <> 4 And vConexion.Status <> 9 Then
                sbGrabarSQLlog(vConexion, "modConexionSQL", "[Tabla=" & vConexion.Tabla & "]")
                MsgBox("Error al abrir la tabla '" & vConexion.Tabla & "'." & vbCrLf & vbCrLf & vConexion.Status & " - " & vConexion.ErrorMsg, MsgBoxStyle.Critical)
                Exit Function
            Else
                fnAbreTablaAuxLocalSiconta = True
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSQL", ex.Message, ex.ToString)
        End Try

    End Function

    Public Sub sbCerrarTablasSiconta(vFormCierre As Form)
        Dim IndiApertura As Integer = vInicioAuxiliaresSiconta

        Try

            Do Until IndiApertura > lsAperturasSiconta.Count - 1
                If lsAperturasSiconta(IndiApertura).ToString <> "" Then
                    If vFormCierre.Name.ToUpper = "FRMMENU" Then 'cerrar todas las conexiones auxiliares
                        lsAperturasSiconta(IndiApertura) = ""
                    Else
                        lsAperturasSiconta(IndiApertura) = Replace(lsAperturasSiconta(IndiApertura), "[" & vFormCierre.Name & "]", "") 'quitar el nombre del formulario de los que tienen el indice abierto
                    End If
                End If

                '====================================================================================
                'CERRAR LAS CONEXIONES AUXILIARES
                '====================================================================================
                If IsNothing(lsTablasSiconta(IndiApertura)) = False Then
                    If lsAperturasSiconta(IndiApertura).ToString = "" Then
                        If lsTablasSiconta(IndiApertura).EstadoConexion <> SicoBBDD.BBDD.BBDDDefiniciones.TipoEstadoConexion.Cerrada Then
                            fnCierraTablaAux(lsTablasSiconta(IndiApertura))
                        End If
                    End If
                End If
                '====================================================================================

                IndiApertura = IndiApertura + 1
            Loop

        Catch ex As Exception
            sbOnERROR("modConexionSiconta", ex.Message, "[IndiApertura=" & IndiApertura & "][lsAperturasSiconta.Count=" & lsAperturasSiconta.Count & "][lsTablasSiconta.Count=" & lsTablasSiconta.Count & "] - " & ex.ToString, False)
        End Try

        vSalir = False

    End Sub

    Public Function fnAbrirConexionSiconta() As Boolean

        Try

            vCadenaConexionSiconta = Replace(vConfig.CadenaConexion, "=" & sqlConexion.Database & ";", "=Sicontapyme;")

            If sqlConexionSiconta.State = ConnectionState.Closed Then
                sqlConexionSiconta.ConnectionString = vCadenaConexionSiconta
                sqlConexionSiconta.Open()
            End If

            Return True

        Catch ex As Exception
            MsgBox("Error al abrir la conexión de Siconta." & vbCrLf & vbCrLf & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try

    End Function

    Private Sub sbPoneLocation(pTabla As String, Optional pCampoOrden As String = "", Optional vCodEmpresiconta As String = "")
        Dim tmpTabla As SicoBBDD.BBDD.SQLServerBloqueos

        tmpTabla = New SicoBBDD.BBDD.SQLServerBloqueos()

        sbConfigurarTabla(tmpTabla, pTabla, "Id", pCampoOrden,,,, True, vCodEmpresiconta)

        lsTablasSiconta.Add(tmpTabla)
        lsAperturasSiconta.Add("") 'Para indicar en que formularios esta en uso cada tabla                        
        tmpTabla = Nothing

        If pTabla.ToUpper <> "AUXILIAR" Then
            sbAbreTablaSiconta(lsTablasSiconta.Count - 1)
        End If

    End Sub

    Public Sub sbPoneLocationTablasSiconta(vCodEmpresaSiconta As String)
        Dim tmpTablas As New SicoBBDD.BBDD.SQLServerBloqueos
        Dim tmpTabla As SicoBBDD.BBDD.SQLServerBloqueos
        Dim vListaTablasBD As New List(Of SicoBBDD.BBDD.TablaBBDD)
        Dim vCampoOrden As String = "" 'Campo por el que se ordena la tabla al abrirla        

        Try
            tmpTablas.Set_SQLConexion(sqlConexionSiconta)
            tmpTablas.UsarParticiones = True 'False = SQL Azure

            lsTablasSiconta.Clear()
            lsAperturasSiconta.Clear()

            '=======================================================================================================================
            'CONFIGURAR LAS TABLAS 
            '=======================================================================================================================
            tmpTablas.CrearTablaVersiones(False)

            sbPoneLocation("IVA",, vCodEmpresaSiconta) : iIVASiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("SUBCUENTAS",, vCodEmpresaSiconta) : iSubCuenta = lsTablasSiconta.Count - 1
            sbPoneLocation("EMPRESAS",, vCodEmpresaSiconta) : iEmpreSiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("MOVIMIENTOS_ANUALES",, vCodEmpresaSiconta) : iMoviSiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("MOVIINTRACOMUNITARIA",, vCodEmpresaSiconta) : iMoviSicontaIntra = lsTablasSiconta.Count - 1
            sbPoneLocation("NUMERADORES", , vCodEmpresaSiconta) : iNumSiconta = lsTablasSiconta.Count - 1
            '=======================================================================================================================



            '=======================================================================================================================
            'Inicializar los tambores auxiliares 
            '=======================================================================================================================
            vInicioAuxiliaresSiconta = lsTablasSiconta.Count
            sbPoneLocation("Auxiliar") : iAuxBuscaSiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("Auxiliar") : iAuxIvaSiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("Auxiliar") : iAuxMovSiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("Auxiliar") : iAuxSubSiconta = lsTablasSiconta.Count - 1
            sbPoneLocation("Auxiliar") : iAuxMovIntraSiconta = lsTablasSiconta.Count - 1
            '=======================================================================================================================

            tmpTabla = Nothing

        Catch ex As Exception
            sbOnERROR("modConexionSiconta", ex.Message, ex.ToString)
        End Try

        tmpTablas = Nothing
        vListaTablasBD = Nothing

        'lsTablasSiconta(iOrg).DesBloquearRegistro_PorIdentificador_Todas(vIdentificadorBloqueos)

    End Sub

    Public Function fnLlevaAñoSiconta(vNombreTabla As String) As Boolean

        fnLlevaAñoSiconta = False

        Try
            For i As Integer = 0 To vTablasConAñoSiconta.Length - 1
                If vTablasConAñoSiconta(i).ToString.ToUpper = vNombreTabla.ToUpper Then
                    fnLlevaAñoSiconta = True
                    Exit For
                End If
            Next
        Catch ex As Exception
            sbOnERROR("modConexionSiconta")
        End Try

    End Function

    'COMPROBAR SI LA TABLA LLEVA EMPRESA
    Public Function fnLlevaEmpresasiconta(vNombreTabla As String) As Boolean

        fnLlevaEmpresasiconta = True

        Try
            For i As Integer = 0 To vTablasSinEmpresaSiconta.Length - 1
                If vTablasSinEmpresaSiconta(i).ToString.ToUpper = vNombreTabla.ToUpper Then
                    fnLlevaEmpresasiconta = False
                    Exit For
                End If
            Next

        Catch ex As Exception
            sbOnERROR("modConexionSiconta")
        End Try

    End Function

    Public Function fnComponerNombreTablasSiconta(pTabla As String, vCodEmpresiconta As String, Optional pAño As String = "") As String
        Dim vNombre As String = pTabla

        Try

            '===================================================================================================================                
            'COMPONER EL NOMBRE DE LA TABLA CON EMPRESA Y AÑO
            '===================================================================================================================
            If fnLlevaAñoSiconta(pTabla) = True Then
                If pAño = "" Then
                    vNombre = vAnoCurso & vNombre
                Else
                    vNombre = pAño & vNombre
                End If
            End If



            If fnLlevaEmpresasiconta(pTabla) = True Then
                vNombre = vCodEmpresiconta & vNombre
            End If
            '===================================================================================================================





        Catch ex As Exception
            sbOnERROR("modConexioniconta", ex.ToString)
        End Try

        fnComponerNombreTablasSiconta = vNombre

    End Function

    Public Sub Graba_Asiento(ByVal N_Asiento As String, ByVal vLineaAsiento As Integer, ByVal Fecha_Asiento As String, ByVal Tipo_Asiento As String, ByVal Canal As String,
                          ByVal Fab As String, ByVal Sub_Cta As String, ByVal Nif As String, ByVal Documento As String, ByVal Fecha_Factura As String,
                          ByVal Concepto As String, ByVal Importe As Double, ByVal Debe_Haber As String, ByVal Tipo_Iva As String, ByVal Numero_Entrada As String, ByVal vNumeroapunte As Integer, ByVal p6000 As String)

        Try

            'Tipo_Asiento = "CI"  Cabecera Asientos de Iva
            'Tipo_Asiento = "DI"  Detalle Asientos de Iva
            'Tipo_Asiento = "GE"  Asientos Generales

            lsTablasSiconta(iMoviSiconta).AddNew()

            lsTablasSiconta(iMoviSiconta).Fila("N_Asiento") = N_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Apunte") = vLineaAsiento
            lsTablasSiconta(iMoviSiconta).Fila("Fecha_Asiento") = Fecha_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Tipo_Asiento") = Tipo_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Canal") = Canal
            lsTablasSiconta(iMoviSiconta).Fila("Fab") = Fab
            lsTablasSiconta(iMoviSiconta).Fila("Sub_Cta") = Sub_Cta
            lsTablasSiconta(iMoviSiconta).Fila("Nif") = Nif
            lsTablasSiconta(iMoviSiconta).Fila("Documento") = Documento
            lsTablasSiconta(iMoviSiconta).Fila("Fecha_Factura") = Fecha_Factura
            lsTablasSiconta(iMoviSiconta).Fila("Clave_Operacion") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Serie") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Desde") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Hasta") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Concepto") = Concepto
            lsTablasSiconta(iMoviSiconta).Fila("Importe") = Importe
            lsTablasSiconta(iMoviSiconta).Fila("Debe_Haber") = Debe_Haber
            lsTablasSiconta(iMoviSiconta).Fila("Tipo_Iva") = Tipo_Iva
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Entrada") = Numero_Entrada
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Apunte_Iva") = vNumeroapunte
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Efecto_cartera") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Amortizacion") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Asiento_Cierre_Apertura") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Pasado_Gestion") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Punteado") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Declarar_6000") = p6000
            lsTablasSiconta(iMoviSiconta).Fila("Criterio_Caja") = ""
            lsTablasSiconta(iMoviSiconta).Fila("Usuario") = vCodOper
            lsTablasSiconta(iMoviSiconta).Fila("Numero_Asiento_Original") = N_Asiento
            lsTablasSiconta(iMoviSiconta).Fila("Periodo_Sii") = 0

            lsTablasSiconta(iMoviSiconta).Insert()

            If lsTablasSiconta(iMoviSiconta).Status = 0 Then
                sbGrabarAccionUsuario("modConexionSiconta", "Registro de " & lsTablasSiconta(iMoviSiconta).Tabla & " Grabado Asiento.", vCodOper, "[Asiento=" & N_Asiento & "][Tipo Asiento=" & Tipo_Asiento & "][Subcuenta=" & Sub_Cta & "][Importe=" & Importe & "]")
            Else
                sbERRORES(lsTablasSiconta(iMoviSiconta), "Graba Asiento", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSiconta", ex.Message, "[Graba Asiento] - " & ex.ToString)
        End Try

    End Sub

    Public Sub sbLeer_Numerador_Siconta(pLlevaNumEntrada As Boolean)

        vNumeroAsiento = ""
        vNumeroEntrada = ""

        Try
            lsTablasSiconta(iNumSiconta).GetEqual("Codigo='1'")

            If lsTablasSiconta(iNumSiconta).Status = 0 Then
                '========================================================== 'D1-213
                'BLOQUEAR NUMERADOR DE SICONTA
                '==========================================================
                Do Until fnControlBloqueosSiconta(iNumSiconta, lsTablasSiconta(iNumSiconta).Fila("Id")) = False
                    'bloqueo
                Loop
                '==========================================================

                vNumeroAsiento = Format(lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento").ToString.Trim + 1, "000000") : lsTablasSiconta(iNumSiconta).Fila("Numero_Asiento") = vNumeroAsiento

                If pLlevaNumEntrada = True Then
                    vNumeroEntrada = Format(lsTablasSiconta(iNumSiconta).Fila("Numero_Repercutido").ToString.Trim + 1, "000000")
                    lsTablasSiconta(iNumSiconta).Fila("Numero_Repercutido") = vNumeroEntrada
                End If

                lsTablasSiconta(iNumSiconta).Update()

                If lsTablasSiconta(iNumSiconta).Status <> 0 Then
                    sbERRORES(lsTablasSiconta(iNumSiconta), "Actualiza Numerador", , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If

            Else
                MsgBox("No existe Numerador de Asientos en SicontaPYME.", MsgBoxStyle.Exclamation)
            End If

        Catch ex As Exception
            sbOnERROR("modConexionSiconta", ex.Message, ex.ToString)
        End Try

        lsTablasSiconta(iNumSiconta).DesBloquearRegistro()

    End Sub


End Module
