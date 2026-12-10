Module modArchivoDocumental

#Region "Declaraciones"
    Private vCarpArchDocu As SicoDocumental.clsCarpeta
    Public vArchDocu As New SicoDocumental.ArchivoDocumental

    '=================================================================================================================================
    'Rutas de documentos del Archivo Documental
    '=================================================================================================================================
    Structure strRutasArchivoDocumental
        Public ArchivoDocumental As String  'Carpeta principal del archivo documental
        Public PdfPedProveedores As Boolean 'Genera pdf Ped.Proveedores
        Public PdfPedClientes As Boolean 'genera pdf Ped.Clientes
        Public PdfFacturas As Boolean 'genera pdf facturas
        Public Compras As String            'Ruta completa de carpeta compras
        Public PedidosProveedor As String   'Ruta completa de carpeta Pedidos Proveedor
        Public PedidosClientes As String    'Ruta completa de carpeta Pedidos Clientes
        Public Ofertas As String            'Ruta completa de carpeta Ofertas
        Public Albaranes As String          'Ruta completa de carpeta Albaranes
        Public Facturas As String           'Ruta completa de carpeta Facturas
        Public Proveedores As String        'Ruta completa de Proveedores
        Public Clientes As String           'Ruta completa de Clientes
    End Structure
    Public vRutaArchivoDocumental As strRutasArchivoDocumental
    '=================================================================================================================================

#End Region


#Region "Procedimientos"

    Public Sub sbConfiguracionArchivoDocumental(ByVal pRuta As String, Optional ByVal pCarpetas As String = "")

        Dim tCarpetas() As String
        Dim tValores() As String

        Try

        Catch ex As Exception
            sbOnERROR("modArchivo", ex.Message, ex.ToString)
        End Try

        If pCarpetas.Trim <> "" Then

            tCarpetas = pCarpetas.Split("|")

            ' Con esto se Configuran las Carpetas del sistema
            For i = 0 To tCarpetas.Count - 1

                If tCarpetas(i).Trim = "" Then Exit For

                tValores = tCarpetas(i).Split("#")

                vCarpArchDocu = New SicoDocumental.clsCarpeta
                vCarpArchDocu.Nombre = tValores(0) '"Ventas"
                vCarpArchDocu.LlevaAño = tValores(1) ' True
                vCarpArchDocu.LlevaNumerador = tValores(2) 'False
                vCarpArchDocu.TipoCarpeta = Val(tValores(3)) ' Tipo Carpeta

                vArchDocu.CarpetasSistema.Add(vCarpArchDocu)
                vCarpArchDocu = Nothing

            Next

        End If

        vArchDocu.RutaArchDocumental = pRuta & "\" & vCodEmpre
        vArchDocu.Empresa = vCodEmpre
        vArchDocu.Ejercicio = vAnoCurso
        vArchDocu.TablaClaves = tbClave
        vArchDocu.Usuario = vCodOper
        vArchDocu.DigitosReferencia = vConfig.vDisgitosReferencia

        vArchDocu.TablaAcreedores = lsTablas(iAcr)
        vArchDocu.TablaArticulos = lsTablas(iArt)
        vArchDocu.TablaClientes = lsTablas(iCli)
        vArchDocu.TablaProveedores = lsTablas(iPro)
        vArchDocu.FromularioMenu = frmMenu

        ' Esto es lo unico que habria que cambiar para poner el codigo de acceso que corresponda
        vArchDocu.AccesoBorrar = fnMira_Acceso(eTipoAcceso.Borrado, 10, 1, False)
        vArchDocu.AccesoModificar = fnMira_Acceso(eTipoAcceso.Modificacion, 10, 1, False)


        ' Aqui se comprueba si Existen las carpetas del Sistema en el Archivo Documental
        vArchDocu.ComprobarCarpetas()

        ' Aqui se van creando las carpetas Físicas
        vArchDocu.CrearCarpetasFisicas()
    End Sub

    Public Sub sbAbrirArchivoDocumental(ByVal pTipoCarpeta As SicoDocumental.ArchivoDocumental.eTipoCarpeta, ByVal pNumero As String, Optional ByVal pEsAcreedor As Boolean = False)

        Dim frmTipoDocu As New SicoDocumental.frmTipoDocumento
        Dim frmTipoDocuArch As New SicontrolesWindowsNET.Forms.SICOForm

        If pTipoCarpeta <> vArchDocu.eTipoCarpeta.Articulos Then ' Si no es Articulos Saco pantalla para pedir facturas o Documentos.

            vArchDocu.CarpetaSeleccionada = pTipoCarpeta ' Guardo el tipo de la carpeta seleccionada para sacar la pantalla de Facturas/Documentos o Comrpas/Documentos

            frmTipoDocuArch.AbreForm(frmTipoDocu, True)
            frmTipoDocu.Dispose()

            Select Case vArchDocu.DocumentoSeleccionado
                Case vArchDocu.eTipoDocumento.Facturas

                    Select Case pTipoCarpeta
                        Case vArchDocu.eTipoCarpeta.Acreedores
                            vArchDocu.AbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Compras, pNumero, frmMenu, pEsAcreedor)

                        Case vArchDocu.eTipoCarpeta.Clientes
                            vArchDocu.AbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Ventas, pNumero, frmMenu)

                        Case vArchDocu.eTipoCarpeta.Proveedores
                            vArchDocu.AbrirArchivoDocumental(vArchDocu.eTipoCarpeta.Compras, pNumero, frmMenu)
                    End Select

                Case vArchDocu.eTipoDocumento.Otros
                    vArchDocu.AbrirArchivoDocumental(pTipoCarpeta, pNumero, frmMenu)

                Case vArchDocu.eTipoDocumento.Ninguno
                    Exit Sub
            End Select

        Else
            vArchDocu.AbrirArchivoDocumental(pTipoCarpeta, pNumero, frmMenu)
        End If
    End Sub

#End Region

End Module
