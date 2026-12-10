Imports Impinj.OctaneSdk

Module modConfiguraciones

#Region "DEFINICIONES"
    '=================================================================================================================================
    'IMPRESORAS DISPONIBLES PARA IMPRESIÓN DE ETIQUETAS RFID [EMPRESA]SICO.INI
    '=================================================================================================================================
    Public Enum eConfigImpresorasRFID
        Nombres = 0 'Nombres para identificar cada impresora (CARENADOS|TESTER|ETC...)
        ArchivosBAT = 1 'nombre del archivo BAT de cada impresora que ejecuta la impresión (FRHC|FRHE|...)
    End Enum

    '=================================================================================================================================
    'PARAMETROS DE CONFIGURACION DEL INI LOCAL
    '=================================================================================================================================
    Public Enum eConfigVariasLocales
        RutaRemoto = 0 'ruta de la aplicación para control remoto        
        Empresa = 1 'codigo de empresa        
        ImpresoraRFID = 2 'impresora RFID (ultima utilizada por cada equipo)                
    End Enum

    Public Enum eConfigEndPointOPCServer
        URL = 0
        EndPoint = 1
        Interval = 2
    End Enum

    Public Enum eConfigImportacionAmazon
        Serie = 0 'serie para el pedido
        Cliente = 1 'cod.cliente para el pedido
    End Enum

    Public Enum eConfigGenerales '(configuraciones sin empresa)        
        HoraCierreSicoGest = 0 'Hora para cierre automático de SicoGest
        LineasHojaConsignacion = 1 'nº de lineas del detalle de la Hoja de Consignación
        ControlColaEmbalaje = 2 'control de ordend e cola para embalaje
        GrabarRFID_EtiquetaEmbalaje = 3 'Indica si se graba RFID en la etiqueta de embalaje
        GrabarRFID_EtiquetaEmisor = 4 'Indica si se graba RFID en la etiqueta de emisor
        GrabarRFID_EtiquetaCarenado = 5 'Indica si se graba RFID en la etiqueta de carenado
        GrabarRFID_EtiquetaPComercial = 6 'Indica si se graba RFID en la etiqueta de carenado
        Imprimir_Etiqueta_Carenado = 7 'indica si se imprime la etiqueta de carenado
        Lectura_Carenado_Requerida = 8 'indica si es obligatorio leer etiqueta carenado
    End Enum

    Public Enum eConfigEtiquetaEmisor
        Referencia_XY = 0
        Referencia_Size = 1
        Descripcion_XY = 2
        Descripcion_Size = 3
        NSerie_XY = 4
        NSerie_Size = 5
        Vatios_XY = 6
        Vatios_Size = 7
        Voltaje_XY = 8
        Voltaje_Size = 9
        CodBarras_XY = 10
        CodBarras_Proporcion = 11
        CodBarras_Ancho = 12
        CodBarras_VerTexto = 13
        MadeInSpain_XY = 14
        MadeInSpain_Size = 15
    End Enum

    Public Enum eConfigEtiquetaEmbalajeRFID
        Referencia_XY = 0
        Referencia_Size = 1
        Descripcion_XY = 2
        Descripcion_Size = 3
        NSerie_XY = 4
        NSerie_Size = 5
        Vatios_XY = 6
        Vatios_Size = 7
        Voltaje_XY = 8
        Voltaje_Size = 9
        CodBarras_XY = 10
        CodBarras_Proporcion = 11
        CodBarras_Ancho = 12
        CodBarras_VerTexto = 13
        ID_AdicionalOpcional_XY = 14
        ID_AdicionalOpcional_Size = 15
        NCopias = 16
        MadeInSpain_XY = 17
        MadeInSpain_Size = 18
    End Enum

    Public Enum eConfigEtiquetaCarenado
        Referencia_XY = 0
        Referencia_Size = 1
        Descripcion_XY = 2
        Descripcion_Size = 3
        NSerie_XY = 4
        NSerie_Size = 5
        CodBarras_XY = 6
        CodBarras_Alto = 7
    End Enum

    Public Enum eConfigEtiquetaPComercial
        Referencia_XY = 0
        Referencia_Size = 1
        Descripcion_XY = 2
        Descripcion_Size = 3
        NSerie_XY = 4
        NSerie_Size = 5
    End Enum

    Public Enum eConfigEtiquetaAluminio
        Codigo_XY = 0
        CodigoInv_XY = 1
        Codigo_Size = 2
        Texto_XY = 3
        Texto_Size = 4
    End Enum

    Public Enum eConfigImpresionEmbalaje
        Impresora = 0
        Etiqueta = 1
        CodBarras = 2
        NSerie = 3
        Referencia = 4
        Descripcion = 5
        Vatios = 6
        Voltaje = 7
        CodBarras2 = 8
        EAN = 9
        EAN2 = 10
        NSerie2 = 11
        Referencia2 = 12
        Descripcion2 = 13
        Vatios2 = 14
        Voltaje2 = 15
        LogoOA = 16
        LogoOA2 = 17
        ImpresionRFID = 18
    End Enum
    '=================================================================================================================================



    Public Enum eConfigRFID
        IP = 0 'ip de lector RFID
        Potencia = 1 'Potencia de lectura
        TipoTag = 2 'Tipo tag
        Modelo = 3 'Modelo impinj
        LecturaUnica = 4 'Multiplelectura / Una sola lectura
        RSSID_Maximo = 5 'valor máximo para señal de lectura (para ignorar lecturas con valor superior)
    End Enum
    '=================================================================================================================================

#End Region


#Region "FUNCIONES"

    Public Function fnConfigEtiquetaCarenado(pGrabar As Boolean, pPropiedad As eConfigEtiquetaCarenado, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Etiqueta Carenado"
        Dim vKey(10) As String
        Dim vValorDef(10) As String
        Dim vValor As String = ""



        fnConfigEtiquetaCarenado = ""



        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Referencia_XY" : vValorDef(0) = "50,190"
        vKey(1) = "Referencia_Size" : vValorDef(1) = "20"
        vKey(2) = "Descripcion_XY" : vValorDef(2) = "50,220"
        vKey(3) = "Descripcion_Size" : vValorDef(3) = "20"
        vKey(4) = "NSerie_XY" : vValorDef(4) = "50,120"
        vKey(5) = "NSerie_Size" : vValorDef(5) = "48"
        vKey(6) = "CodBarras_XY" : vValorDef(6) = "300,30"
        vKey(7) = "CodBarras_Alto" : vValorDef(7) = "60"
        '============================================================================



        '============================================================================
        'VALOR POR DEFECTO
        '============================================================================
        If pValor = "" Then
            pValor = vValorDef(pPropiedad)
        End If
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigEtiquetaCarenado = vValor

    End Function

    Public Function fnConfigEtiquetaPComercial(pGrabar As Boolean, pPropiedad As eConfigEtiquetaPComercial, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Etiqueta PComercial"
        Dim vKey(6) As String
        Dim vValorDef(6) As String
        Dim vValor As String = ""



        fnConfigEtiquetaPComercial = ""



        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Referencia_XY" : vValorDef(0) = "50,0"
        vKey(1) = "Referencia_Size" : vValorDef(1) = "30"
        vKey(2) = "Descripcion_XY" : vValorDef(2) = "50,200"
        vKey(3) = "Descripcion_Size" : vValorDef(3) = "20"
        vKey(4) = "NSerie_XY" : vValorDef(4) = "50,100"
        vKey(5) = "NSerie_Size" : vValorDef(5) = "48"
        '============================================================================



        '============================================================================
        'VALOR POR DEFECTO
        '============================================================================
        If pValor = "" Then
            pValor = vValorDef(pPropiedad)
        End If
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigEtiquetaPComercial = vValor

    End Function

    Public Function fnConfigEtiquetaEmbalajeRFID(pGrabar As Boolean, pPropiedad As eConfigEtiquetaEmbalajeRFID, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Etiqueta Embalaje RFID"
        Dim vKey(18) As String
        Dim vValorDef(18) As String
        Dim vValor As String = ""



        fnConfigEtiquetaEmbalajeRFID = ""



        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Referencia_XY" : vValorDef(0) = "50,170"
        vKey(1) = "Referencia_Size" : vValorDef(1) = "20"
        vKey(2) = "Descripcion_XY" : vValorDef(2) = "50,100"
        vKey(3) = "Descripcion_Size" : vValorDef(3) = "45"
        vKey(4) = "NSerie_XY" : vValorDef(4) = "400,170"
        vKey(5) = "NSerie_Size" : vValorDef(5) = "25"
        vKey(6) = "Vatios_XY" : vValorDef(6) = "50,210"
        vKey(7) = "Vatios_Size" : vValorDef(7) = "20"
        vKey(8) = "Voltaje_XY" : vValorDef(8) = "400,210"
        vKey(9) = "Voltaje_Size" : vValorDef(9) = "20"
        vKey(10) = "CodBarras_XY" : vValorDef(10) = "570,0"
        vKey(11) = "CodBarras_Proporcion" : vValorDef(11) = "2"
        vKey(12) = "CodBarras_Ancho" : vValorDef(12) = "50"
        vKey(13) = "CodBarras_VerTexto" : vValorDef(13) = "N"
        vKey(14) = "AdicionalOpcional_XY" : vValorDef(14) = "220,40"
        vKey(15) = "AdicionalOpcional_Size" : vValorDef(15) = "40"
        vKey(16) = "NCopias" : vValorDef(16) = "2"
        vKey(17) = "MadeInSpain_XY" : vValorDef(17) = "400,210"
        vKey(18) = "MadeInSpain_Size" : vValorDef(18) = "20"
        '============================================================================



        '============================================================================
        'VALOR POR DEFECTO
        '============================================================================
        If pValor = "" Then
            pValor = vValorDef(pPropiedad)
        End If
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigEtiquetaEmbalajeRFID = vValor

    End Function

    Public Function fnConfigEtiquetaEmisor(pGrabar As Boolean, pPropiedad As eConfigEtiquetaEmisor, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Etiqueta Emisor"
        Dim vKey(15) As String
        Dim vValorDef(15) As String
        Dim vValor As String = ""



        fnConfigEtiquetaEmisor = ""



        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Referencia_XY" : vValorDef(0) = "50,190"
        vKey(1) = "Referencia_Size" : vValorDef(1) = "20"
        vKey(2) = "Descripcion_XY" : vValorDef(2) = "50,100"
        vKey(3) = "Descripcion_Size" : vValorDef(3) = "0"
        vKey(4) = "NSerie_XY" : vValorDef(4) = "50,140"
        vKey(5) = "NSerie_Size" : vValorDef(5) = "30"
        vKey(6) = "Vatios_XY" : vValorDef(6) = "450,160"
        vKey(7) = "Vatios_Size" : vValorDef(7) = "20"
        vKey(8) = "Voltaje_XY" : vValorDef(8) = "450,190"
        vKey(9) = "Voltaje_Size" : vValorDef(9) = "20"
        vKey(10) = "CodBarras_XY" : vValorDef(10) = "570,0"
        vKey(11) = "CodBarras_Proporcion" : vValorDef(11) = "2"
        vKey(12) = "CodBarras_Ancho" : vValorDef(12) = "50"
        vKey(13) = "CodBarras_VerTexto" : vValorDef(13) = "N"
        vKey(14) = "MadeInSpain_XY" : vValorDef(14) = "420,130"
        vKey(15) = "MadeInSpain_Size" : vValorDef(15) = "20"
        '============================================================================



        '============================================================================
        'VALOR POR DEFECTO
        '============================================================================
        If pValor = "" Then
            pValor = vValorDef(pPropiedad)
        End If
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigEtiquetaEmisor = vValor

    End Function

    Public Function fnConfigEtiquetaAluminio(pGrabar As Boolean, pPropiedad As eConfigEtiquetaAluminio, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Etiqueta Aluminio"
        Dim vKey(10) As String
        Dim vValorDef(10) As String
        Dim vValor As String = ""

        fnConfigEtiquetaAluminio = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Codigo_XY" : vValorDef(0) = "50,70"
        vKey(1) = "CodigoInv_XY" : vValorDef(1) = "480,35"
        vKey(2) = "Codigo_Size" : vValorDef(2) = "150"
        vKey(3) = "Texto_XY" : vValorDef(3) = "320,0"
        vKey(4) = "Texto_Size" : vValorDef(4) = "20"
        '============================================================================



        '============================================================================
        'VALOR POR DEFECTO
        '============================================================================
        If pValor = "" Then
            pValor = vValorDef(pPropiedad)
        End If
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigEtiquetaAluminio = vValor

    End Function

    Public Function fnConfigEndPointOPCServer(pGrabar As Boolean, pPropiedad As eConfigEndPointOPCServer, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "OPC Server"
        Dim vKey(10) As String
        Dim vValor As String = ""

        fnConfigEndPointOPCServer = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "URL"
        vKey(1) = "EndPoint"
        vKey(2) = "TiempoRefresco"
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINILocal.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINILocal.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigEndPointOPCServer = vValor

    End Function

    Public Function fnConfigRFID(pGrabar As Boolean, pPropiedad As eConfigRFID, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "RFID"
        Dim vKey(10) As String
        Dim vValor As String = ""

        fnConfigRFID = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "IP"
        vKey(1) = "Potencia"
        vKey(2) = "TipoTag"
        vKey(3) = "Modelo"
        vKey(4) = "LecturaUnica"
        vKey(5) = "RSSID_Maximo"
        vKey(6) = "Impresora"
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINILocal.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINILocal.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigRFID = vValor

    End Function

    Public Function fnConfigImpresionEmbalaje(pGrabar As Boolean, pPropiedad As eConfigImpresionEmbalaje, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Impresion Embalaje"
        Dim vKey(18) As String
        Dim vValor As String = ""

        fnConfigImpresionEmbalaje = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Impresora"
        vKey(1) = "Etiqueta"
        vKey(2) = "CodBarras"
        vKey(3) = "NSerie"
        vKey(4) = "Referencia"
        vKey(5) = "Descripcion"
        vKey(6) = "Vatios"
        vKey(7) = "Voltaje"
        vKey(8) = "CodBarras2"
        vKey(9) = "EAN"
        vKey(10) = "EAN2"
        vKey(11) = "NSerie2"
        vKey(12) = "Referencia2"
        vKey(13) = "Descripcion2"
        vKey(14) = "Vatios2"
        vKey(15) = "Voltaje2"
        vKey(16) = "LogoOA"
        vKey(17) = "LogoOA2"
        vKey(18) = "Impresion RFID"
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                If pPropiedad = eConfigImpresionEmbalaje.Impresora Then
                    vINILocal.Write(vSeccion, vKey(pPropiedad), pValor)
                Else
                    vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
                End If
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            If pPropiedad = eConfigImpresionEmbalaje.Impresora Then
                vValor = vINILocal.ReadString(vSeccion, vKey(pPropiedad), pValor)
            Else
                vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigImpresionEmbalaje = vValor

    End Function

    Public Function fnConfigVarias(pGrabar As Boolean, pPropiedad As eConfigVariasLocales, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Configuraciones"
        Dim vKey(10) As String
        Dim vValor As String = ""

        fnConfigVarias = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Ruta remoto"
        vKey(1) = "Empresa"
        vKey(2) = "ImpresoraRFID"
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINILocal.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINILocal.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigVarias = vValor

    End Function

    Public Function fnConfigImportacionAmazon(pGrabar As Boolean, pPropiedad As eConfigImportacionAmazon, Optional pValor As String = "") As String
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Importacion Pedidos Amazon"
        Dim vKey(10) As String
        Dim vValor As String = ""

        fnConfigImportacionAmazon = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Serie"
        vKey(1) = "Cliente"
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINIEmpresa.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigImportacionAmazon = vValor

    End Function

    Public Function fnConfigGenerales(pGrabar As Boolean, pPropiedad As eConfigGenerales, Optional pValor As String = "") As String
        '(CONFIGURACIONES PARA TODAS LAS EMPREAS)
        'GRABRA (SI SE INDICA) Y DEVUELVE EL VALOR DE LA PROPIEDAD PASADA
        Dim vSeccion As String = "Configuraciones"
        Dim vKey(10) As String
        Dim vValor As String = ""

        fnConfigGenerales = ""

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "HoraCierreSicoGest"
        vKey(1) = "LineasHojaConsignacion"
        vKey(2) = "ControlColaEmbalaje"
        vKey(3) = "GrabarRFID_EtiquetaEmbalaje"
        vKey(4) = "GrabarRFID_EtiquetaEmisor"
        vKey(5) = "GrabarRFID_EtiquetaCarenado"
        vKey(6) = "GrabarRFID_EtiquetaPComercial"
        vKey(7) = "Imprimir_Etiqueta_Carenado"
        vKey(8) = "Lectura_Carenado_Requerida"
        '============================================================================



        '============================================================================
        'GRABAR VALOR
        '============================================================================
        Try
            If pGrabar = True Then
                vINISico.Write(vSeccion, vKey(pPropiedad), pValor)
            End If
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[1] - [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================



        '============================================================================
        'LEER VALOR
        '============================================================================
        Try
            vValor = vINISico.ReadString(vSeccion, vKey(pPropiedad), pValor)
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[2] [pGrabar=" & pGrabar & "][pPropiedad=" & pPropiedad & "][pValor=" & pValor & "]")
        End Try
        '============================================================================

        fnConfigGenerales = vValor

    End Function

    Public Function fnConfigImpresorasRFID(pPropiedad As eConfigImpresorasRFID) As String
        'DEVUELVE EL VALOR DE LA PROPIEDAD INDICADA

        Dim vSeccion As String = "Impresoras RFID"
        Dim vKey(1) As String
        Dim vValor As String = ""

        fnConfigImpresorasRFID = vValor

        '============================================================================
        'NOMBRES DE CLAVES DE LA SECCION
        '============================================================================
        vKey(0) = "Nombres"
        vKey(1) = "ArchivosBAT"
        '============================================================================

        Try
            vValor = vINIEmpresa.ReadString(vSeccion, vKey(pPropiedad), "")
            If vValor = "" Then vINIEmpresa.Write(vSeccion, vKey(pPropiedad), "")
        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.ToString, "[pPropiedad=" & pPropiedad & "]")
        End Try

        fnConfigImpresorasRFID = vValor

    End Function

#End Region



#Region "PROCEDIMIENTOS"

    Public Sub sbLeerConfigGenerales()
        'LEER CONFIGURACIONES GENERALES (SIN EMPRESA)

        vINISico.Filename = vDirectorio & "\Sico.ini"

        '======================================================================================
        'CONFIGURACIONES VARIAS 
        '======================================================================================
        Try

            With vConfig
                .HoraCierreSicoGest = fnConfigGenerales(False, eConfigGenerales.HoraCierreSicoGest, "|")
                .LineasHojaConsignacion = SDbl(fnConfigGenerales(False, eConfigGenerales.LineasHojaConsignacion, "28"))
                .ControlColaEmbalaje = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.ControlColaEmbalaje, "N"))
                .GrabarRFID_EtiquetaEmbalaje = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.GrabarRFID_EtiquetaEmbalaje, "S"))
                .GrabarRFID_EtiquetaEmisor = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.GrabarRFID_EtiquetaEmisor, "S"))
                .GrabarRFID_EtiquetaCarenado = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.GrabarRFID_EtiquetaCarenado, "S"))
                .GrabarRFID_EtiquetaPcomercial = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.GrabarRFID_EtiquetaPComercial, "S"))
                .Imprimir_Etiqueta_Carenado = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.Imprimir_Etiqueta_Carenado, "S"))
                .Lectura_Carenado_Requerida = fnLeerCheck(fnConfigGenerales(False, eConfigGenerales.Lectura_Carenado_Requerida, "S"))
            End With

        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.Message, "[Configuraciones generales] - " & ex.ToString)
        End Try
        '======================================================================================        

    End Sub


    Public Sub sbLeerConfigLocales()
        'LEER CONFIGURACIONES LOCALES DE EQUIPO

        vINILocal.Filename = vDirectorio & "\" & My.Computer.Name.Replace(" ", "") & ".ini"

        '======================================================================================
        'CONFIGURACIONES VARIAS 
        '======================================================================================
        Try

            With vConfig
                .RutaRemoto = fnConfigVarias(False, eConfigVariasLocales.RutaRemoto)
                .ImpresoraRFID = fnConfigVarias(False, eConfigVariasLocales.ImpresoraRFID)

                '---- Leer codigo de la empresa ------------
                '(Equipos de cadena fabricacion)
                If vCodEmpre = "" Then
                    vCodEmpre = fnConfigVarias(False, eConfigVariasLocales.Empresa, "0001")
                    If SDbl(vCodEmpre) = 0 Then vCodEmpre = "0001"
                End If
                vINIEmpresa.Filename = vDirectorio & "\" & vCodEmpre & "Sico.ini" 'ini con Empresa                
                '-------------------------------------------
            End With

        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.Message, "[Configuraciones varias] - " & ex.ToString)
        End Try
        '======================================================================================        



        '======================================================================================
        'CONFIGURACIONES RFID 
        '======================================================================================
        Try

            With vConfigRFID
                .IP = fnConfigRFID(False, eConfigRFID.IP)
                .Potencia = SDbl(fnConfigRFID(False, eConfigRFID.Potencia, "5"))
                .TipoTag = fnConfigRFID(False, eConfigRFID.TipoTag, "8") 'por defecto 8=EPC
                .LecturaUnica = fnLeerCheck(fnConfigRFID(False, eConfigRFID.LecturaUnica, "S")) 'Multiple lectura / solo una lectura
                .RSSID_Maximo = SDbl(fnConfigRFID(False, eConfigRFID.RSSID_Maximo, "0")) 'por defecto 60

                Dim vMod As String = fnConfigRFID(False, eConfigRFID.Modelo, ReaderModel.SpeedwayR120)

                Select Case vMod
                    Case ReaderModel.SpeedwayR120.ToString
                        .Modelo = ReaderModel.SpeedwayR120

                    Case ReaderModel.SpeedwayR220.ToString
                        .Modelo = ReaderModel.SpeedwayR220

                    Case ReaderModel.SpeedwayR420.ToString
                        .Modelo = ReaderModel.SpeedwayR420

                    Case ReaderModel.XArray
                        .Modelo = ReaderModel.XArray

                    Case ReaderModel.XArrayEAP
                        .Modelo = ReaderModel.XArrayEAP

                    Case ReaderModel.XArrayWM
                        .Modelo = ReaderModel.XArrayWM

                    Case ReaderModel.XPortal
                        .Modelo = ReaderModel.XPortal

                    Case ReaderModel.XSpan
                        .Modelo = ReaderModel.XSpan
                End Select
            End With

        Catch ex As Exception
            sbOnERROR("modConfiguraciones", ex.Message, "[Configuraciones RFID] - " & ex.ToString)
        End Try
        '======================================================================================

    End Sub

#End Region


End Module
