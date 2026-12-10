Module modAcceso



#Region "Declaraciones"

    Public tbClave(0, 0) As String
    Public tbClaveNotas(0, 0) As String
    Public tbClaveSiconta(0, 0) As String
    Public tbAcceso(0 To 17) As String
    Public tbClaveEtiquetas(0, 0) As String
    '===============================================================================
    ' Variables para la Busqueda            
    '===============================================================================    
    Public vIdxTablaBusca As String = "" 'Indice de la tabla sobre la que se va a hacer la busqueda
    Public vFiltroBusca As String = "" 'Filtro para añadir a la SQL de la busqueda
    Public vDistinctBusca As Boolean = False  'Filtro para hacer la SQL de la busqueda con DISTINCT de los campos clave
    Public vCampoDistin As String = "" ' Para que saque solo el que queremos en la busqueda selectiva
    '===============================================================================
    Public vRefeLote As String = ""
    Public vVerLotecero As Boolean = True  ' Si esta a False no saca en la busqueda los lotes que esten a cero

    Public Structure strMenusAccesosLOPD
        Dim Cli_BusquedaF2 As Short 'F2
        Dim Cli_LisConfigF3 As Short 'F3
        Dim Cli_BusquedaSelecF5 As Short 'F5
        Dim Pro_BusquedaF2 As Short 'F2
        Dim Pro_LisConfigF3 As Short 'F3
        Dim Pro_BusquedaSelecF5 As Short 'F5
        Dim Art_BusquedaF2 As Short 'F2
        Dim Art_LisConfigF3 As Short 'F3
        Dim Art_BusquedaSelecF5 As Short 'F5
    End Structure
    Public vMenusAccesosLOPD As strMenusAccesosLOPD

#End Region



#Region "Funciones"

    '------------------------------- #borrar#
    'Public Function fnLeerImpresora(pNumeroMenu As String, pAccesoMenu As String, Optional pDocumento As ID_DOC_IMPRESORA = 0, Optional pNumCopias As Integer = 1) As String
    '    Dim IMPRESORA_Seleccionada As String = ""
    '    Dim vConfirmaImpresora As Boolean = True

    '    fnLeerImpresora = ""

    '    Try

    '        If lsTablas(iCImp).GetEqual("Numero='" & pNumeroMenu.PadLeft(2, "0") & pAccesoMenu.PadLeft(2, "0") & CInt(pDocumento).ToString.PadLeft(2, "0") & "'") = True Then
    '            IMPRESORA_Seleccionada = lsTablas(iCImp).Fila("Impresora")
    '            vConfirmaImpresora = fnLeerCheck(lsTablas(iCImp).Fila("Confirmar"))
    '        End If

    '        Informes.Impresos.Impresion_Documentos_Dialogo = New Informes.frmDialogoImpresion()
    '        Informes.Impresos.Impresion_Documentos_Dialogo.DetectarTerminalServer = True
    '        Informes.Impresos.Impresion_Documentos_Dialogo.CargarImpresorasSesionTerminalServer = True

    '        If IMPRESORA_Seleccionada = "" Then
    '            Informes.Impresos.Impresion_Documentos_Dialogo.RecuperarImpresoraPredefinida = True
    '        Else
    '            Informes.Impresos.Impresion_Documentos_Dialogo.RecuperarImpresoraPredefinida = False
    '            Informes.Impresos.IMPRESORA_PorDefecto = "PDFCreator"
    '        End If

    '        Informes.Impresos.Impresion_Documentos_Dialogo.StartPosition = FormStartPosition.CenterScreen
    '        Informes.Impresos.Impresion_Documentos_Dialogo.MarcarImpresoraPredefinida = True
    '        Informes.Impresos.Impresion_Documentos_Dialogo.NumeroCopias = pNumCopias

    '        If Informes.Impresos.Impresion_Documentos_Dialogo.ShowDialog() = Windows.Forms.DialogResult.Yes Then
    '            IMPRESORA_Seleccionada = Informes.Impresos.Impresion_Documentos_Dialogo.ImpresoraSeleccionada
    '        Else
    '            IMPRESORA_Seleccionada = ""                
    '        End If

    '    Catch ex As Exception
    '        sbOnERROR("modAcceso", ex.Message)
    '    End Try

    'End Function
    '-------------------------- #borrar#

    Public Function fnMira_Acceso(ByVal vTipoAcceso As eTipoAcceso, pNumeroMenu As Short, pAccesoMenu As Short, Optional pMostrarMensaje As Boolean = True) As Boolean
        Dim vAccesoOper As String
        Dim vAccesoTotal As String, vAccesoModif As String, vAccesoBorrar As String
        Dim vMen As String = "Este usuario no está autorizado para realizar esta operación."

        fnMira_Acceso = True

        Try
            vAccesoOper = tbAcceso(pNumeroMenu)
            vAccesoTotal = Mid(vAccesoOper, ((pAccesoMenu - 1) * 3) + 1, 1)
            vAccesoModif = Mid(vAccesoOper, ((pAccesoMenu - 1) * 3) + 2, 1)
            vAccesoBorrar = Mid(vAccesoOper, ((pAccesoMenu - 1) * 3) + 3, 1)

            Select Case vTipoAcceso
                Case eTipoAcceso.Acceso
                    If vAccesoTotal <> "S" Then
                        fnMira_Acceso = False
                        If pMostrarMensaje = True Then MsgBox("Acceso no permitido a usuario.", MsgBoxStyle.Exclamation, "Control de Accesos")
                    End If

                Case eTipoAcceso.Borrado
                    If vAccesoBorrar <> "S" Then
                        fnMira_Acceso = False
                        If pMostrarMensaje = True Then MsgBox(vMen, MsgBoxStyle.Exclamation, "Control de Accesos")
                    End If

                Case eTipoAcceso.Modificacion
                    If vAccesoModif <> "S" Then
                        fnMira_Acceso = False
                        If pMostrarMensaje = True Then MsgBox(vMen, MsgBoxStyle.Exclamation, "Control de Accesos")
                    End If
            End Select

        Catch ex As Exception
            sbOnERROR("modAcceso", ex.ToString, "[vTipoacceso=" & vTipoAcceso & "]")
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Public Sub sbCargaClaves(ByVal tDatos As SicoBBDD.BBDD.SQLServerBloqueos, ByVal vCodigoUsuario As String)
        Dim vIdx As Short
        Dim vClave As String = ""

        '==================================================================
        'Descripcion de las Columnas de la Tabla
        '==================================================================
        '   0 - Nombre de la Tabla
        '   1 - Campo de busqueda por defecto
        '   2 - Titulo del Form de Busqueda
        '   3 - Indice del campo que tenemos que traspasar (ID)
        '   4 - Campos a presentar en la consulta (vidxces)        
        '   5 - Nombre interno de las claves (Base de datos)
        '   6 - Nombre visible de las Claves (Text de los Option)
        '==================================================================

        Try
            Erase tbClave

            '---- Acreedores -----------------------------------------------
            vIdx = 0
            ReDim tbClave(6, vIdx)
            tbClave(0, vIdx) = "ACREEDORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "NombreComercial" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Acreedores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, NombreComercial as 'Nombre Comercial', RazonSocial as 'Razón Social', NIF" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|NombreComercial|RazonSocial|NIF" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|NombreComercial|Razón Social|NIF" 'Texto de los options
            '---------------------------------------------------------------

            '---- Agencias de Transporte -----------------------------------            
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "AGENCIASTRANSPORTE" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Agencias de Transporte" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Almacenes ------------------------------------------------            
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "ALMACENES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Almacenes" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Articulos ------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "ARTICULOS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Articulos" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (referencia)
            tbClave(4, vIdx) = "Referencia,RefProveedor as 'Ref.Proveedor' ,Descripcion as 'Descripción',Stock,Precioventa as 'Precio Venta'" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Referencia|RefProveedor|Descripcion" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Referencia|Ref.Proveedor|Descripción" 'Texto de los options
            '---------------------------------------------------------------

            '---- Bancos ---------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "BANCOS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Bancos" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Cabecera Ofertas -----------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CABECERA_OFERTAS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Numero" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Ofertas" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "5" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Serie, Numero as 'Número', Sufijo, Cliente, " & fnFormateaFechaSQL("Fecha") & " as 'Fecha', Id" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Numero|Cliente|Serie+Numero" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Número|Cliente|Serie+Numero" 'Texto de los options
            '---------------------------------------------------------------

            '---- Cabecera Pedidos Proveedores -----------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CABECERA_PED_PROVEEDORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Numero" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Pedidos a Proveedores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "4" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Serie, Numero as 'Número', Proveedor, " & fnFormateaFechaSQL("Fecha") & " as 'Fecha', Id" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Numero|Proveedor" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Número|Proveedor" 'Texto de los options
            '---------------------------------------------------------------

            '---- Cabecera Pedidos Clientes -----------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CABECERA_PED_CLIENTES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Numero" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Pedidos de Clientes" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "4" 'Indice (de la SQL) del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Serie, Numero as 'Número', Cliente, " & fnFormateaFechaSQL("Fecha") & " as 'Fecha', Id" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Numero|Cliente" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Número|Cliente" 'Texto de los options
            '---------------------------------------------------------------

            '---- Cabecera Recepciones -------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CABECERA_RECEPCIONES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Numero" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Recepciones" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "3" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Numero as 'Número', Proveedor, " & fnFormateaFechaSQL("Fecha") & " as 'Fecha', Id" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Numero|Proveedor" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Número|Proveedor" 'Texto de los options
            '---------------------------------------------------------------

            '---- Cabecera Albaranes ---------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CLIENTES_99999" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Clientes de Contado" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Id,Nombre, RazonSocial as 'Razón Social', NIF "
            tbClave(5, vIdx) = "Id|Nombre|RazonSocial|NIF" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Id|Nombre|Razón Social|NIF" 'Texto de los options
            '---------------------------------------------------------------

            '---- Cabecera Ofertases ---------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "OFERTAS_99999" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Clientes de Contado" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Id,Nombre, RazonSocial as 'Razón Social', NIF "
            tbClave(5, vIdx) = "Id|Nombre|RazonSocial|NIF" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Id|Nombre|Razón Social|NIF" 'Texto de los options
            '---------------------------------------------------------------


            '---- Clientes -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CLIENTES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "NombreComercial" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Clientes" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (código)
            tbClave(4, vIdx) = "Codigo as Código, NombreComercial as 'Nombre Comercial', RazonSocial as 'Razón Social', NIF" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|NombreComercial|RazonSocial|NIF" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|NombreComercial|Razón Social|NIF" 'Texto de los options
            '---------------------------------------------------------------

            '---- Compañias de Riesgo --------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "COMPAÑIAS_RIESGO" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Compañías de Riesgo" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Contactos Proveedores ------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CONTACTOS_PROVEEDORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Contactos de Proveedores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (nombre)
            tbClave(4, vIdx) = "Nombre, Cargo" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Nombre|Cargo" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Nombre|Cargo" 'Texto de los options
            '---------------------------------------------------------------

            '---- Direcciones ----------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "DIRECCIONES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "RazonSocial" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda Direcciones Clientes" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "3" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "RazonSocial as 'Razón Social', Direccion as Dirección, Poblacion as Población, Id" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "RazonSocial|Direccion|Poblacion|Id" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Descripción|Dirección|Población|Id" 'Texto de los options
            '---------------------------------------------------------------

            '---- Familias -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "FAMILIAS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Familias" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Formas de Pago ----------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "FORMAS_PAGO" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Formas de Pago" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- IVAS -----------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "IVAS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "IVA" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de IVAS" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, IVA as '%IVA', REC as '%REC'" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|IVA" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|IVA" 'Texto de los options
            '---------------------------------------------------------------

            '---- Lotes ----------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "LOTES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Lote" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Lotes" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (ID)
            tbClave(4, vIdx) = "Lote,Stock, " & fnFormateaFechaSQL("FechaLote") & " as 'F.Lote', " & fnFormateaFechaSQL("FechaCad") & " as 'F.Caducidad'" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Lote" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Lote" 'Texto de los options
            '---------------------------------------------------------------

            '---- Proveedores -----------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "PROVEEDORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "NombreComercial" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Proveedores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, NombreComercial as 'Nombre Comercial', RazonSocial as 'Razón Social'" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|NombreComercial|RazonSocial" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|NombreComercial|Razón Social" 'Texto de los options
            '---------------------------------------------------------------

            '---- Productos -----------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "PRODUCTOS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Producto" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Condiciones" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Producto, Condiciones" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Producto|Condiciones" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Producto|Condiciones" 'Texto de los options
            '---------------------------------------------------------------

            '---- Residuos ------------------------------------------------            
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "RESIDUOS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Reciclajes" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Descripcion as Descripción" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Descripcion" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Descripción" 'Texto de los options
            '---------------------------------------------------------------

            '---- Sectores -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "SECTORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Sectores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Tarifas --------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "TARIFAS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Tarifas" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Tipos de Pago -------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "TIPOSPAGO" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Tipos de Pago" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Vendedores ---------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "VENDEDORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Vendedores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- Zonas -----------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "ZONAS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Zonas" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Nombre" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Nombre" 'Texto de los options
            '---------------------------------------------------------------

            '---- DIRECCIONES EMPRESA ----------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "DIRECIONES_EMPRESA" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Nombre" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Direcciones Centros" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Nombre,Nombre_Empresa as 'Nombre Empresa'" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Nombre" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Nombre" 'Texto de los options
            '---------------------------------------------------------------


            '---- Reparaciones ----------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "REPARACIONES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Cliente" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Reparaciones" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "N_Reparacion as 'Nº Reparación',Cliente, Articulo" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Cliente|Articulo" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Cliente|Articulo" 'Texto de los options
            '---------------------------------------------------------------

            '---- FACE ----------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "FACE" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Unidad_Tramitacion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Unidades Tramitacion" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Unidad_Tramitacion as 'Unidad Tramitacion',Descripcion_Unidad as Descripcion" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Unidad_Tramitacion|Descripcion_Unidad" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Codigo|Descripcion" 'Texto de los options
            '---------------------------------------------------------------

            '---- ETIQUETAS ----------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CABECERAETIQUETAS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Etiquetas" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Descripcion as Descripción" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Descripcion" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Descripción" 'Texto de los options
            '---------------------------------------------------------------

            '---- EMISORES ---------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "EMISORES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "NSerie" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Emisores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "NSerie as 'Nº de Serie', Referencia" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "NSerie|Referencia" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Nº de Serie|Referencia" 'Texto de los options
            '---------------------------------------------------------------

            '---- PRODUCTOS COMERCIALES ---------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "PRODUCTOS_COMERCIALES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "NSerie" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Emisores" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "NSerie as 'Nº de Serie', Referencia" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "NSerie|Referencia" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Nº de Serie|Referencia" 'Texto de los options
            '---------------------------------------------------------------

            '---- CARENADOS ---------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CARENADOS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "NSerie" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Carenados" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "NSerie as 'Nº de Serie', Referencia" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "NSerie|Referencia" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Nº de Serie|Referencia" 'Texto de los options
            '---------------------------------------------------------------

            '---- CONCEPTOS RECHAZOS -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CONCEPTOS_RECHAZOS" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Conceptos Rechazo" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Descripcion as Descripción" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Descripcion" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Descripción" 'Texto de los options
            '---------------------------------------------------------------

            '---- CONCEPTOS RECHAZOS -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "CONCEPTOS_REPARACIONES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Conceptos Reparaciones" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Descripcion as Descripción" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Descripcion" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Descripción" 'Texto de los options
            '---------------------------------------------------------------

            '---- Agencias de Transporte -----------------------------------            
            vIdx = vIdx + 1
            ReDim Preserve tbClave(0 To 6, 0 To vIdx)
            tbClave(0, vIdx) = "PAISES" 'Nombre de la Tabla
            tbClave(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClave(2, vIdx) = "Búsqueda de Pais" 'Titulo del Form de Busqueda
            tbClave(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClave(4, vIdx) = "Codigo as Código, Descripcion as Descripción" 'Campos a presentar en la consulta
            tbClave(5, vIdx) = "Codigo|Descripcion" 'Nombre interno de los campos
            tbClave(6, vIdx) = "Código|Descripcion" 'Texto de los options
            '---------------------------------------------------------------

            For i As Integer = 0 To UBound(tbClave, 2)
                vClave = tDatos.Leer_Registro_Libre(tDatos.Tabla_Parseada, "Campo", "Tabla='" & tbClave(0, i) & "' AND Usuario='" & vCodigoUsuario & "'")
                If vClave <> "" Then
                    tbClave(1, i) = vClave
                End If
            Next i

        Catch ex As Exception
            sbOnERROR("modAcceso", ex.Message)
        End Try

    End Sub

    Public Sub sbCargaClavesNotas(ByVal tDatos As SicoBBDD.BBDD.SQLServerBloqueos, ByVal vCodigoUsuario As String)
        Dim vIdx As Short
        Dim vClave As String = ""

        '==================================================================
        'Descripcion de las Columnas de la Tabla
        '==================================================================
        '   0 - Nombre de la Tabla
        '   1 - Campo de busqueda por defecto
        '   2 - Titulo del Form de Busqueda
        '   3 - Indice del campo que tenemos que traspasar (ID)
        '   4 - Campos a presentar en la consulta (vidxces)        
        '   5 - Nombre interno de las claves (Base de datos)
        '   6 - Nombre visible de las Claves (Text de los Option)
        '==================================================================

        Try
            Erase tbClaveNotas

            '---- Acreedores -----------------------------------------------
            vIdx = 0
            ReDim tbClaveNotas(6, vIdx)
            tbClaveNotas(0, vIdx) = "ACREEDORES" 'Nombre de la Tabla
            tbClaveNotas(1, vIdx) = "NombreComercial" 'Campo de busqueda por defecto
            tbClaveNotas(2, vIdx) = "Búsqueda de Acreedores" 'Titulo del Form de Busqueda
            tbClaveNotas(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (codigo)
            tbClaveNotas(4, vIdx) = "Codigo as Código, NombreComercial as 'Nombre Comercial', Notas" 'Campos a presentar en la consulta
            tbClaveNotas(5, vIdx) = "Codigo|NombreComercial" 'Nombre interno de los campos
            tbClaveNotas(6, vIdx) = "Código|Nombre Comercial" 'Texto de los options
            '---------------------------------------------------------------

            '---- Articulos -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClaveNotas(0 To 6, 0 To vIdx)
            tbClaveNotas(0, vIdx) = "ARTICULOS" 'Nombre de la Tabla
            tbClaveNotas(1, vIdx) = "Descripcion" 'Campo de busqueda por defecto
            tbClaveNotas(2, vIdx) = "Búsqueda de Artículos" 'Titulo del Form de Busqueda
            tbClaveNotas(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (código)
            tbClaveNotas(4, vIdx) = "Referencia, Descripcion as 'Descripción', Notas" 'Campos a presentar en la consulta
            tbClaveNotas(5, vIdx) = "Referencia|Descripcion" 'Nombre interno de los campos
            tbClaveNotas(6, vIdx) = "Referencia|Descripción" 'Texto de los options
            '---------------------------------------------------------------

            '---- Clientes -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClaveNotas(0 To 6, 0 To vIdx)
            tbClaveNotas(0, vIdx) = "CLIENTES" 'Nombre de la Tabla
            tbClaveNotas(1, vIdx) = "NombreComercial" 'Campo de busqueda por defecto
            tbClaveNotas(2, vIdx) = "Búsqueda de Clientes" 'Titulo del Form de Busqueda
            tbClaveNotas(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (código)
            tbClaveNotas(4, vIdx) = "Codigo as Código, NombreComercial as 'Nombre Comercial', Notas" 'Campos a presentar en la consulta
            tbClaveNotas(5, vIdx) = "Codigo|NombreComercial" 'Nombre interno de los campos
            tbClaveNotas(6, vIdx) = "Código|Nombre Comercial" 'Texto de los options
            '---------------------------------------------------------------

            '---- Proveedores -------------------------------------------------
            vIdx = vIdx + 1
            ReDim Preserve tbClaveNotas(0 To 6, 0 To vIdx)
            tbClaveNotas(0, vIdx) = "PROVEEDORES" 'Nombre de la Tabla
            tbClaveNotas(1, vIdx) = "NombreComercial" 'Campo de busqueda por defecto
            tbClaveNotas(2, vIdx) = "Búsqueda de Proveedores" 'Titulo del Form de Busqueda
            tbClaveNotas(3, vIdx) = "0" 'Indice del campo que tenemos que traspasar (código)
            tbClaveNotas(4, vIdx) = "Codigo as Código, NombreComercial as 'Nombre Comercial', Notas" 'Campos a presentar en la consulta
            tbClaveNotas(5, vIdx) = "Codigo|NombreComercial" 'Nombre interno de los campos
            tbClaveNotas(6, vIdx) = "Código|Nombre Comercial" 'Texto de los options
            '---------------------------------------------------------------


            For i As Integer = 0 To UBound(tbClaveNotas, 2)
                vClave = tDatos.Leer_Registro_Libre(tDatos.Tabla_Parseada, "Campo", "Tabla='" & tbClaveNotas(0, i) & "' AND Usuario='" & vCodigoUsuario & "'")
                If vClave <> "" Then
                    tbClaveNotas(1, i) = vClave
                End If
            Next i

        Catch ex As Exception
            sbOnERROR("modAcceso")
        End Try

    End Sub

    Public Sub sbCargaClavesSiconta(ByVal tDatos As SicoBBDD.BBDD.SQLServerBloqueos, ByVal vCodigoUsuario As String)
        Dim vIdx As Short
        Dim vClave As String = ""

        '==================================================================
        'Descripcion de las Columnas de la Tabla
        '   0 - Nombre de la Tabla
        '   1 - Clave de busqueda por defecto
        '   2 - Titulo de la Form de Busqueda
        '   3 - Campo que tenemos que traspasar (vidxce)
        '   4 - Campos a presentar en la consulta (vidxces)        
        '   5 - Nombre interno de las claves (Base de datos)
        '   6 - Nombre visible de las Claves (Text de los Option)
        '==================================================================

        Erase tbClaveSiconta

        vIdx = 0
        ReDim Preserve tbClaveSiconta(0 To 6, 0 To vIdx)
        tbClaveSiconta(0, vIdx) = "IVA"
        tbClaveSiconta(1, vIdx) = "Codigo"
        tbClaveSiconta(2, vIdx) = "Busqueda de Tipos de I.V.A."
        tbClaveSiconta(3, vIdx) = "0"
        tbClaveSiconta(4, vIdx) = "Codigo as 'Código',Descripcion as 'Descripción',Por_Iva as 'I.V.A.',Por_Recargo as 'Reca.'"
        tbClaveSiconta(5, vIdx) = "Codigo|Descripcion"
        tbClaveSiconta(6, vIdx) = "Código|Descripción"

        '   Fichero de Subcuentas
        vIdx = vIdx + 1
        ReDim Preserve tbClaveSiconta(0 To 6, 0 To vIdx)
        tbClaveSiconta(0, vIdx) = "SUBCUENTAS"
        tbClaveSiconta(1, vIdx) = "Nombre_Comercial"
        tbClaveSiconta(2, vIdx) = "Busqueda de Subcuentas"
        tbClaveSiconta(3, vIdx) = "0"
        tbClaveSiconta(4, vIdx) = "Cta as 'Código',Nombre_Comercial as 'Nombre Comercial',Nif"
        tbClaveSiconta(5, vIdx) = "Cta|Nombre_Comercial|Nif"
        tbClaveSiconta(6, vIdx) = "Código|Nombre Comercial|Nif"

        For i = 0 To UBound(tbClaveSiconta, 2)
            vClave = tDatos.Leer_Registro_Libre(lsTablas(iCBus).Tabla, "Campo", "Tabla='" & tbClaveSiconta(0, i) & "' AND Usuario='" & vCodigoUsuario & "'")
            If vClave <> "" Then
                tbClaveSiconta(1, i) = vClave
            End If
        Next i


    End Sub

    Public Sub sbCargaTablas(ByRef tbLineaMenu As String(,), ByVal ListaMenus As ListBox, ByVal EsAcceso As Boolean)        
        Dim vImprime As String, vNoImprime As String, vImprimeAlbaran As String, vImprimeMaestros As String

        Try
            If EsAcceso = True Then
                '==============================================================================================
                'CARGAR MENUS
                '==============================================================================================
                ListaMenus.Items.Clear()
                ListaMenus.Items.Add("- Maestros")              'Tabla 0
                ListaMenus.Items.Add("- Almacén")               'Tabla 1                
                ListaMenus.Items.Add("- Ofertas")               'Tabla 2
                ListaMenus.Items.Add("- Pedidos a Proveedores") 'Tabla 3
                ListaMenus.Items.Add("- Venta")                 'Tabla 4
                ListaMenus.Items.Add("- Facturación")           'Tabla 5
                ListaMenus.Items.Add("- Recibos")               'Tabla 6
                ListaMenus.Items.Add("- Cobros")                'Tabla 7
                ListaMenus.Items.Add("- Reparaciones")          'Tabla 8
                ListaMenus.Items.Add("- Estadísticas")          'Tabla 9
                ListaMenus.Items.Add("- Utilidades")            'Tabla 10
                ListaMenus.Items.Add("- Cierre Ejercicio")      'Tabla 11
                ListaMenus.Items.Add("- Editor de Textos")      'Tabla 12
                ListaMenus.Items.Add("- Copia de Seguridad")    'Tabla 13
                ListaMenus.Items.Add("- Avisos LOPD por e-mail")     'Tabla 14
                ListaMenus.Items.Add("- Pedidos de Clientes")   'Tabla 15
                ListaMenus.Items.Add("- Fabricación")           'Tabla 16
                ListaMenus.Items.Add("- Expediciones")          'Tabla 17
                '==============================================================================================

                vImprime = ""
                vNoImprime = ""
                vImprimeAlbaran = ""
                vImprimeMaestros = ""                
            Else
                vImprime = "S"
                vNoImprime = " "
                vImprimeAlbaran = "A"
                vImprimeMaestros = "M"                
            End If



            ReDim tbLineaMenu(0 To 18, 0 To 49)



            '=================================================================================================
            'MAESTROS
            '=================================================================================================
            tbLineaMenu(0, 0) = vImprimeMaestros + "01AMBEmpresas"
            tbLineaMenu(0, 1) = vNoImprime + "02AMBClientes"
            tbLineaMenu(0, 2) = vNoImprime + "14A  Búsqueda [F2]"
            tbLineaMenu(0, 3) = vNoImprime + "15A  Listado configurable [F3]"
            tbLineaMenu(0, 4) = vNoImprime + "16A  Búsqueda selectiva [F5]"
            tbLineaMenu(0, 5) = vNoImprime + "03AMBProveedores"
            tbLineaMenu(0, 6) = vNoImprime + "17A  Búsqueda [F2]"
            tbLineaMenu(0, 7) = vNoImprime + "18A  Listado configurable [F3]"
            tbLineaMenu(0, 8) = vNoImprime + "19A  Búsqueda selectiva [F5]"
            tbLineaMenu(0, 9) = vNoImprime + "04AMBAcreedores"
            tbLineaMenu(0, 10) = vNoImprime + "05AMBOperarios y Vendedores"
            tbLineaMenu(0, 11) = vNoImprime + "06AMBFormas de Pago"
            tbLineaMenu(0, 12) = vNoImprime + "07AMBBancos"
            tbLineaMenu(0, 13) = vNoImprime + "08AMBZonas"
            tbLineaMenu(0, 14) = vNoImprime + "09AMBSectores"
            tbLineaMenu(0, 15) = vNoImprime + "10AMBAgencias de Transporte"
            tbLineaMenu(0, 16) = vNoImprime + "11AMBCompañias de Riesgo"
            tbLineaMenu(0, 17) = vNoImprime + "12AMBTipos de IVA"
            tbLineaMenu(0, 18) = vNoImprime + "13AMBDirecciones Centros"
            '=================================================================================================



            '=================================================================================================
            'ALMACEN
            '=================================================================================================
            tbLineaMenu(1, 0) = vNoImprime + "01AMBArtículos"
            tbLineaMenu(1, 1) = vNoImprime + "24A  Búsqueda [F2]"
            tbLineaMenu(1, 2) = vNoImprime + "25A  Listado configurable [F3]"
            tbLineaMenu(1, 3) = vNoImprime + "26A  Búsqueda selectiva [F5]"
            tbLineaMenu(1, 4) = vNoImprime + "02AMBFamilias"
            tbLineaMenu(1, 5) = vNoImprime + "03AMBAlmacenes"
            tbLineaMenu(1, 6) = vNoImprime + "04AMBReciclajes"
            tbLineaMenu(1, 7) = vNoImprime + "09   Trazabilidad"
            tbLineaMenu(1, 8) = vNoImprime + "10A B     Lotes"
            tbLineaMenu(1, 9) = vImprime + "11A       Libro de Movimientos con Proveedores"
            tbLineaMenu(1, 10) = vImprime + "12A       Libro de Movimientos con Clientes"
            tbLineaMenu(1, 11) = vImprime + "13A       Informe de Caducidades Próximas"
            tbLineaMenu(1, 12) = vImprime + "21A       Informe de Lotes"
            tbLineaMenu(1, 13) = vImprime + "05AMBTarifas"
            tbLineaMenu(1, 14) = vImprime + "06A  Listado de P.V.P."
            tbLineaMenu(1, 15) = vImprime + "07AMBDescuentos de Clientes"
            tbLineaMenu(1, 16) = vImprime + "18A  Variación de Precios"
            tbLineaMenu(1, 17) = vImprime + "19A  Modificación de Precios"
            tbLineaMenu(1, 18) = vImprime + "08AMBTraspaso entre Almacenes"
            tbLineaMenu(1, 19) = vImprime + "14A  Informe de Inventario"
            tbLineaMenu(1, 20) = vImprime + "15A  Inventario para Pedidos"
            tbLineaMenu(1, 21) = vImprime + "16A  Artículos en situación mínima o máxima"
            tbLineaMenu(1, 22) = vImprime + "23A  Informe de reciclaje"
            tbLineaMenu(1, 23) = vImprime + "22A  Supresión de Referencias"
            tbLineaMenu(1, 24) = vImprime + "20A  Impresión Etiquetas"
            tbLineaMenu(1, 25) = vImprime + "17A  Seguimiento de artículos"
            tbLineaMenu(1, 26) = vImprime + "27A  Asignación de recuentos"
            tbLineaMenu(1, 27) = vNoImprime + "28A  Validación de recuentos"
            tbLineaMenu(1, 28) = vImprime + "29A  Informe de recuentos validados"
            tbLineaMenu(1, 29) = vNoImprime + "30A  Borrar recuentos validados"
            '=================================================================================================



            '=================================================================================================
            'OFERTAS
            '=================================================================================================
            tbLineaMenu(2, 0) = vImprime + "01AMBGestión de Ofertas"
            tbLineaMenu(2, 1) = vImprime + "02A  Informe de Ofertas"
            '=================================================================================================



            '=================================================================================================
            'PEDIDOS DE PROVEEDORES
            '=================================================================================================
            tbLineaMenu(3, 0) = vImprime + "01AMBGestión de Pedidos a Proveedores"
            tbLineaMenu(3, 1) = vNoImprime + "02A  Consulta de Pedidos a Proveedores"
            tbLineaMenu(3, 2) = vNoImprime + "03A  Artículos Pendientes de Recibir"
            tbLineaMenu(3, 3) = vImprime + "04A  Necesidades de Compra"
            tbLineaMenu(3, 4) = vImprime + "05A  Informe de Pedidos a Proveedores"
            tbLineaMenu(3, 5) = vImprime + "06A  Informe de Pedidos a Proveedores en Cartera"
            tbLineaMenu(3, 6) = vImprime + "07AMBRecepción de Compras/Pedidos"
            tbLineaMenu(3, 7) = vImprime + "08A  Consulta Recepciones"
            '=================================================================================================



            '=================================================================================================
            'VENTA
            '=================================================================================================
            tbLineaMenu(4, 0) = vImprime + "01AMBGrabación Albaranes y Facturas"
            tbLineaMenu(4, 1) = vImprime + "02A  Consulta Albaranes sin Facturar"
            tbLineaMenu(4, 2) = vImprime + "03A  Consulta Documentos por Vendedor"
            tbLineaMenu(4, 3) = vImprime + "04A  Consulta Articulos no Valorados"
            tbLineaMenu(4, 4) = vImprime + "05A  Informe Albaranes Descuadrados"
            tbLineaMenu(4, 5) = vImprime + "06A  Informe Clientes a Facturar"
            tbLineaMenu(4, 6) = vImprime + "07A  Generar Albaranes Archivo Documental"
            '=================================================================================================



            '=================================================================================================
            'FACTURACION
            '=================================================================================================
            tbLineaMenu(5, 0) = vNoImprime + "01A  Facturación de Albaranes"
            tbLineaMenu(5, 1) = vNoImprime + "02A  Facturación Albaranes Selectivo"
            tbLineaMenu(5, 2) = vNoImprime + "03A  Reimpresión de Facturas"
            tbLineaMenu(5, 3) = vNoImprime + "04A  Supresión de Facturas"
            tbLineaMenu(5, 4) = vNoImprime + "05A  Desfacturar Albaranes"
            tbLineaMenu(5, 5) = vImprime + "06A  Informe Mensual Facturación"
            tbLineaMenu(5, 6) = vImprime + "07A  Informe Mensual de Retenciones"
            tbLineaMenu(5, 7) = vImprime + "08A  Informe Mensual de Reciclajes"
            tbLineaMenu(5, 8) = vImprime + "09A  Informe Facturas por Cliente"
            tbLineaMenu(5, 9) = vImprime + "14A  Informe Facturación por Vendedor"
            tbLineaMenu(5, 10) = vImprime + "10A  Generar Facturas Archivo Documental"
            tbLineaMenu(5, 11) = vImprime + "11A  Facturación Electronica"
            tbLineaMenu(5, 12) = vNoImprime + "13A  Suministro inmediato información IAEAT"
            tbLineaMenu(5, 13) = vImprime + "12A  Pase Facturas a Contabilidad"
            '=================================================================================================



            '=================================================================================================
            'RECIBOS
            '=================================================================================================
            tbLineaMenu(6, 0) = vNoImprime + "01A  Calculo de Giros y Recibos"
            tbLineaMenu(6, 1) = vImprime + "02A  Impresión de Giros y Recibos"
            tbLineaMenu(6, 2) = vNoImprime + "03A  Modificación de Giros y Recibos"
            tbLineaMenu(6, 3) = vImprime + "04A  Relación de Giros y Recibos"
            tbLineaMenu(6, 4) = vImprime + "05A  Remesas al Banco"
            tbLineaMenu(6, 5) = vImprime + "06A  Pase Remesas a Contabilidad"
            '=================================================================================================



            '=================================================================================================
            'COBROS
            '=================================================================================================
            tbLineaMenu(7, 0) = vNoImprime + "01AMBGestión de Cobros"
            tbLineaMenu(7, 1) = vImprime + "02A  Informe Gestión de Cobros"
            tbLineaMenu(7, 2) = vNoImprime + "03A  Borrar Facturas Cobradas"
            tbLineaMenu(7, 3) = vNoImprime + "04A  Pase de cobros a contabilidad"
            '=================================================================================================



            '=================================================================================================
            'Reparaciones
            '=================================================================================================
            tbLineaMenu(8, 0) = vNoImprime + "01AMBGestión de Reparaciones"
            tbLineaMenu(8, 1) = vNoImprime + "02AMBConceptos Reparaciones"
            '=================================================================================================



            '=================================================================================================
            'ESTADISTICAS
            '=================================================================================================
            tbLineaMenu(9, 0) = vNoImprime + "01A  Acumulación Mensual Estadisiticas"
            tbLineaMenu(9, 1) = vNoImprime + "02A  Vaciado Mensual Estadisticas"
            tbLineaMenu(9, 2) = vImprime + "03A  Estadistica Mensual Vendedores"
            tbLineaMenu(9, 3) = vImprime + "04A  Estadistica Mensual Clientes"
            tbLineaMenu(9, 4) = vImprime + "05A  Estadistica Mensual Articulos"
            tbLineaMenu(9, 5) = vImprime + "06A  Estadistica Mensual Clientes y Articulos"
            tbLineaMenu(9, 6) = vImprime + "07A  Estadistica Mensual Vendedores y Articulos"
            tbLineaMenu(9, 7) = vImprime + "08A  Consulta Ventas por Cliente y Articulo"
            tbLineaMenu(9, 8) = vImprime + "13A  Informe Compra-Venta Articulos"
            tbLineaMenu(9, 9) = vImprime + "14A  Informe Ventas de Clientes"
            tbLineaMenu(9, 10) = vNoImprime + "09A  Acumulación Mensual Estadisticas de Compras"
            tbLineaMenu(9, 11) = vNoImprime + "10A  Vaciado Mensual Estadisticas de Compras"
            tbLineaMenu(9, 12) = vImprime + "11A  Estadistica Compras por Proveedor"
            tbLineaMenu(9, 13) = vImprime + "12A  Estadistica Compras por Proveedor y Articulo"
            '=================================================================================================



            '=================================================================================================
            'UTILIDADES
            '=================================================================================================
            tbLineaMenu(10, 0) = vNoImprime + "01AMBArchivo Documental"
            tbLineaMenu(10, 1) = vNoImprime + "02AMBNumeradores"
            tbLineaMenu(10, 2) = vNoImprime + "03A  Configuración de Documentos"
            tbLineaMenu(10, 3) = vNoImprime + "04A  Configuración de Ticket"
            tbLineaMenu(10, 4) = vNoImprime + "05A  Duplicación de Documentos"
            tbLineaMenu(10, 5) = vNoImprime + "06AMBCreación Etiquetas"
            tbLineaMenu(10, 6) = vImprime + "07A  Impresión Etiquetas"
            tbLineaMenu(10, 7) = vNoImprime + "08A  Regularización Precio Medio de Costo"
            tbLineaMenu(10, 8) = vNoImprime + "09A  Almacén a Cero"
            tbLineaMenu(10, 9) = vImprime + "10A  Informe Articulos en Negativo"
            tbLineaMenu(10, 10) = vImprime + "11A  Comprobación Almacén"
            tbLineaMenu(10, 11) = vImprime + "12A  Consulta E-Mails Enviados"
            tbLineaMenu(10, 12) = vImprime + "13A  Informe Clientes sin Ventas"
            tbLineaMenu(10, 13) = vNoImprime + "16A  Registro Log"
            tbLineaMenu(10, 14) = vNoImprime + "14A  Pase Datos a Contabilidad"
            tbLineaMenu(10, 15) = vNoImprime + "15A  Abrir control remoto"
            tbLineaMenu(10, 16) = vNoImprime + "17AM Configuraciones generales"
            '=================================================================================================


            '=================================================================================================
            'CIERRE EJERCICIO
            '=================================================================================================
            tbLineaMenu(11, 0) = vNoImprime + "01A  Cierre Ejercicio"
            tbLineaMenu(11, 1) = vNoImprime + "02A  Pase Albaranes de un año a Otro"
            '=================================================================================================



            '=================================================================================================
            'EDITOR DE TEXTOS
            '=================================================================================================
            tbLineaMenu(12, 0) = vNoImprime + "01AMB"
            '=================================================================================================



            '=================================================================================================
            'COPIA DE SEGURIDAD
            '=================================================================================================
            tbLineaMenu(13, 0) = vNoImprime + "01A  "
            '=================================================================================================



            '=================================================================================================
            'AVISOS POR EMAIL
            '=================================================================================================
            '---- Menú Maestros ---------------------------------------------------
            tbLineaMenu(14, 0) = vNoImprime + "01A  Busqueda [F2] Clientes"
            tbLineaMenu(14, 1) = vNoImprime + "02A  Listado Configurable [F3] Clientes"
            tbLineaMenu(14, 2) = vNoImprime + "03A  Busqueda Selectiva [F5] Clientes"
            tbLineaMenu(14, 3) = vNoImprime + "04A  Busqueda [F2] Proveedores"
            tbLineaMenu(14, 4) = vNoImprime + "05A  Listado Configurable [F3] Proveedores"
            tbLineaMenu(14, 5) = vNoImprime + "06A  Busqueda Selectiva [F5] Proveedores"
            tbLineaMenu(14, 6) = vNoImprime + "07A  Busqueda [F2] Acreedores"
            tbLineaMenu(14, 7) = vNoImprime + "08A  Listado Configurable [F3] Acreedores"
            tbLineaMenu(14, 8) = vNoImprime + "09A  Busqueda Selectiva [F5] Acreedores"
            '-------------------------------------------------------------------------

            '---- Menú Almacén -----------------------------------------------------
            tbLineaMenu(14, 9) = vNoImprime + "10A  Busqueda [F2] Artículos"
            tbLineaMenu(14, 10) = vNoImprime + "11A  Listado Configurable [F3] Artículos"
            tbLineaMenu(14, 11) = vNoImprime + "12A  Busqueda Selectiva [F5] Artículos"
            tbLineaMenu(14, 12) = vNoImprime + "49A  Descuentos de clientes"
            tbLineaMenu(14, 13) = vNoImprime + "13A  Listado de P.V.P."
            tbLineaMenu(14, 14) = vNoImprime + "14A  Informe de Inventario"
            tbLineaMenu(14, 15) = vNoImprime + "15A  Inventario para Pedidos"
            tbLineaMenu(14, 16) = vNoImprime + "16A  Artículos en situación mínima o máxima"
            tbLineaMenu(14, 17) = vNoImprime + "17A  Informe de reciclaje"
            tbLineaMenu(14, 18) = vNoImprime + "18A  Seguimiento de artículos"
            '-------------------------------------------------------------------------

            '---- Menú Compras ------------------------------------------------------
            tbLineaMenu(14, 19) = vNoImprime + "19A  Consulta de Pedidos a Proveedores"
            tbLineaMenu(14, 20) = vNoImprime + "20A  Artículos Pendientes de Recibir"
            tbLineaMenu(14, 21) = vNoImprime + "21A  Necesidades de Compra"
            tbLineaMenu(14, 22) = vNoImprime + "22A  Informe de Pedidos Realizados"
            tbLineaMenu(14, 23) = vNoImprime + "23A  Informe de Pedidos en Cartera"
            tbLineaMenu(14, 24) = vNoImprime + "24A  Consulta Recepciones"
            '-------------------------------------------------------------------------

            '---- Menú Ofertas -------------------------------------------------------
            tbLineaMenu(14, 25) = vNoImprime + "25A  Informe de ofertas"
            '-------------------------------------------------------------------------

            '---- Menú Ped.Clientes --------------------------------------------------
            tbLineaMenu(14, 26) = vNoImprime + "26A  Informe de Pedidos de clientes"
            tbLineaMenu(14, 27) = vNoImprime + "27A  Informe de Pedidos de clientes en cartera"
            '-------------------------------------------------------------------------

            '---- Menú Venta ---------------------------------------------------------
            tbLineaMenu(14, 28) = vNoImprime + "28A  Consulta Albaranes sin Facturar"
            tbLineaMenu(14, 29) = vNoImprime + "29A  Consulta Documentos por Vendedor"
            tbLineaMenu(14, 30) = vNoImprime + "30A  Consulta Articulos no Valorados"
            tbLineaMenu(14, 31) = vNoImprime + "31A  Informe Albaranes Descuadrados"
            tbLineaMenu(14, 32) = vNoImprime + "32A  Informe Clientes a Facturar"
            '------------------------------------------------------------------------

            '---- Menú Facturación --------------------------------------------------
            tbLineaMenu(14, 33) = vNoImprime + "33A  Informe Mensual Facturación"
            tbLineaMenu(14, 34) = vNoImprime + "34A  Informe Mensual de Retenciones"
            tbLineaMenu(14, 35) = vNoImprime + "35A  Informe Mensual de Reciclajes"
            tbLineaMenu(14, 36) = vNoImprime + "36A  Informe Facturas por Cliente"
            '-------------------------------------------------------------------------

            '---- Menú Recibos -------------------------------------------------------
            tbLineaMenu(14, 37) = vNoImprime + "37A  Impresión de Giros y Recibos"
            tbLineaMenu(14, 38) = vNoImprime + "38A  Relación de Giros y Recibos"
            '-------------------------------------------------------------------------

            '---- Menú Cobros -------------------------------------------------------
            tbLineaMenu(14, 39) = vNoImprime + "39A  Informe Gestión de cobros"
            '-------------------------------------------------------------------------

            '---- Menú Estadisticas --------------------------------------------------
            tbLineaMenu(14, 40) = vNoImprime + "40A  Estadistica Mensual Vendedores"
            tbLineaMenu(14, 41) = vNoImprime + "41A  Estadistica Mensual Clientes"
            tbLineaMenu(14, 42) = vNoImprime + "42A  Estadistica Mensual Artículos"
            tbLineaMenu(14, 43) = vNoImprime + "43A  Estadistica Mensual Artículos y Clientes"
            tbLineaMenu(14, 44) = vNoImprime + "44A  Estadistica Mensual Artículos y Vendedores"
            tbLineaMenu(14, 45) = vNoImprime + "45A  Consulta Ventas por Cliente y Articulo"
            tbLineaMenu(14, 46) = vNoImprime + "46A  Informe Compras-Ventas de Articulos"

            tbLineaMenu(14, 47) = vNoImprime + "47A  Estadistica Mensual de compras a Proveedores"
            tbLineaMenu(14, 48) = vNoImprime + "48A  Estadistica Mensual de compras de Artículos y Proveedor"
            '-------------------------------------------------------------------------
            '=================================================================================================



            '=================================================================================================
            'PEDIDOS DE CLIENTES
            '=================================================================================================
            tbLineaMenu(15, 0) = vImprime + "01AMBGestión de Pedidos de Clientes"
            'tbLineaMenu(15, 1) = vImprime + "06A  Preparación de Pedidos"
            'tbLineaMenu(15, 2) = vImprime + "02A  Consulta de Pedidos de Clientes"
            'tbLineaMenu(15, 3) = vNoImprime + "03A  Consulta de artículos Pendientes de Servir"
            tbLineaMenu(15, 1) = vImprime + "02A  Informe de Pedidos de Clientes"
            tbLineaMenu(15, 2) = vImprime + "03A  Informe de Pedidos de Clientes en Cartera"
            tbLineaMenu(15, 3) = vImprime + "04A  Importar Pedidos de Amazon"
            '=================================================================================================



            '=================================================================================================
            'FABRICACION
            '=================================================================================================
            tbLineaMenu(16, 0) = vNoImprime + "01AM Gestión de ordenes de fabricación"
            tbLineaMenu(16, 1) = vNoImprime + "07A  Histórico de ordenes de fabricación"
            tbLineaMenu(16, 2) = vNoImprime + "04A  Crear orden de fabricación para stock"
            tbLineaMenu(16, 3) = vImprime + "06A  Consulta de Fabricación"
            tbLineaMenu(16, 4) = vNoImprime + "08AM Gestión de Rechazos"
            tbLineaMenu(16, 5) = vNoImprime + "05AMBConceptos rechazo"
            tbLineaMenu(16, 6) = vNoImprime + "09AM Gestión de transformados"
            tbLineaMenu(16, 7) = vNoImprime + "10AM Devoluciones a proveedores"
            tbLineaMenu(16, 8) = vNoImprime + "03A  Consulta de Tags asignados a aluminios"
            tbLineaMenu(16, 9) = vNoImprime + "02A  Impresión de etiquetas RFID"
            '=================================================================================================



            '=================================================================================================
            'EXPEDICIONES
            '=================================================================================================
            tbLineaMenu(17, 0) = vImprime + "01AM Gestión de Expediciones"
            tbLineaMenu(17, 1) = vNoImprime + "02A  Pre-Facturación de Expediciones"
            tbLineaMenu(17, 2) = vImprime + "03A  Histórico de Expediciones"
            '=================================================================================================

        Catch ex As Exception
            sbOnERROR("modAcceso", ex.Message, "[EsAcceso=" & EsAcceso & "] - " & ex.ToString)
        End Try

    End Sub

    Public Sub sbCargaClavesEtiquetas()
        Dim vIdx As Short
        Dim vClave As String = ""

        '==================================================================
        'Descripcion de las Columnas de la Tabla
        '   0 - Nombre de la Tabla
        '   1 - Clave de busqueda por defecto
        '   2 - Titulo de la Form de Busqueda
        '   3 - Campo que tenemos que traspasar (vidxce)
        '   4 - Campos a presentar en la consulta (vidxces)        
        '   5 - Nombre interno de las claves (Base de datos)
        '   6 - Nombre visible de las Claves (Text de los Option)
        '==================================================================

        Erase tbClaveEtiquetas

        '---- Fichero Articulos---------------------------------
        vIdx = 0
        ReDim tbClaveEtiquetas(6, vIdx)


        tbClaveEtiquetas(0, vIdx) = vCodEmpre & vAnoCurso & "Articulos"
        tbClaveEtiquetas(1, vIdx) = "Referencia"
        tbClaveEtiquetas(2, vIdx) = "Busqueda de Artículos"
        tbClaveEtiquetas(3, vIdx) = "0" 'Codigo
        tbClaveEtiquetas(4, vIdx) = "Referencia,RefProveedor,Descripcion"
        tbClaveEtiquetas(5, vIdx) = "Referencia|RefProveedor|Descripcion"
        tbClaveEtiquetas(6, vIdx) = "Referencia|RefProveedor|Descripcion"
        ''--------------------------------------------------------------

        '---- Fichero Clientes ------------------------------------------
        vIdx = vIdx + 1
        ReDim Preserve tbClaveEtiquetas(0 To 6, 0 To vIdx)
        tbClaveEtiquetas(0, vIdx) = vCodEmpre & "Clientes"
        tbClaveEtiquetas(1, vIdx) = "Codigo"
        tbClaveEtiquetas(2, vIdx) = "Búsqueda de Clientes"
        tbClaveEtiquetas(3, vIdx) = "0" 'Codigo
        tbClaveEtiquetas(4, vIdx) = "Codigo,NombreComercial,RazonSocial"
        tbClaveEtiquetas(5, vIdx) = "Codigo|NombreComercial|RazonSocial"
        tbClaveEtiquetas(6, vIdx) = "Código|Nombre Comercial|Razón Social"
        '--------------------------------------------------------------


    End Sub

#End Region

End Module
