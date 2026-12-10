Module modImpresionFactura
    Public vNombreDoc As String = "" 'Nombre del archivo PDF para guardar en archivo documental o enviar por e-mail    
    Dim PuntoVerde(0) As TipoVerde
    Dim vTextoMoneda As String = "€"
    Dim Cargatotales As Boolean = False
    Dim vTextDocu As String
    'Dim vVencimientos As New SicoClasesNET2013.clsVencimientos
    Dim vDesFPago As String = ""
    Public vFacturas_Imprimir As New List(Of String) 'Lista de facturas a imprimir (TipoDocumento|Serie|Letra|Numero|Copias|NombreCliente|CodCliente|Fecha Factura)
    Public vFacturas_Email As New List(Of String) 'Lista de facturas a enviar por e-mail (TipoDocumento|Serie|Letra|Numero|NombreCliente|Emails|CodCliente|Fecha Factura)

    Public Sub sbImprimirFactura(print As Informes.Impresos.clsImprimir, pTipo As String, pSerie As String, pNumero As String, Optional pPantalla As Boolean = False, Optional pEsCopia As Boolean = False, Optional pNCopias As Short = 1, Optional pFacturaDirecta As Boolean = False, Optional pNombrePuntoVenta As String = "", Optional pNPedido As String = "")

        Try

            sbCarga_Residuos(PuntoVerde)

            If vConfig.ImprimirAlbaranA5 = True Then
                'sbImprimirFactura_A5(strDocumentos.DOC_ALBARAN_A5,vEmail)
            Else
                sbImprimirFactura_A4(print, pTipo, pSerie, pNumero, pPantalla, pEsCopia, pNCopias, pFacturaDirecta, pNombrePuntoVenta, pNPedido)
            End If

        Catch ex As Exception
            sbOnERROR("modImpresionFactura", ex.ToString, "[pTipo=" & pTipo & "][pSerie=" & pSerie & "][pNumero=" & pNumero & "]")
        End Try

    End Sub

    Private Sub sbImprimirFactura_A4(print As Informes.Impresos.clsImprimir, pTipo As String, pSerie As String, pNumero As String, Optional pPantalla As Boolean = False, Optional pEsCopia As Boolean = False, Optional pNCopias As Short = 1, Optional pFacturaDirecta As Boolean = False, Optional pNombrePuntoVenta As String = "", Optional pNPedido As String = "")
        Dim vFiltroSQL As String = ""
        Dim vRegAlb As DataRow
        Dim vRegCli As DataRow
        Dim vRegDir As DataRow
        Dim vRegResu As DataRow
        Dim vReg As DataRow
        Dim vDatosCliente As String = ""
        Dim vImprimirLeyenda As Boolean = True
        Dim vCantiEscanda As Double = 0 'cantidad escandallo
        Dim vTexto As String = " "
        Dim vMascaraUni As String = IIf(vDecimales.Unidades = 0, "#,##0", "#,##0." & StrDup(vDecimales.Unidades, "0"))
        Dim vMascaraPrec As String = IIf(vDecimales.Venta = 0, "#,##0", "#,##0." & StrDup(vDecimales.Venta, "0"))
        Dim vMascaraTotL As String = IIf(vDecimales.TotLineaVenta = 0, "#,##0", "#,##0." & StrDup(vDecimales.TotLineaVenta, "0"))
        Dim vImprimirDatosPago As Boolean = True  'Indica si se imprimen los datos de pago y vencimientos
        Dim vCodFPago As String = " "
        Dim vVencimientos As New SicoClasesNET2013.clsVencimientos
        Dim vNombreComercial As String = " "
        Dim vRazonSocial As String = " "
        Dim vDireccion As String = " "
        Dim vCP As String = " "
        Dim vPoblacion As String = " "
        Dim vProvincia As String = " "
        Dim vCodPro As String = " "
        Dim vRazonSocialDepa As String = " "
        Dim vDireccionDepa As String = " "
        Dim vCPDepa As String = " "
        Dim vPoblacionDepa As String = " "
        Dim vProvinciaDepa As String = " "
        Dim vDia1Pago As Short
        Dim vDia2Pago As Short
        Dim vDia3Pago As Short
        Dim vBanco As String = " "
        Dim vAgencia As String = " "
        Dim vEntidad As String = " "
        Dim vOficina As String = " "
        Dim vDC As String = " "
        Dim vNCuenta As String = " "
        Dim vIBAN As String = " "
        Dim vBIC As String = " "
        Dim vExentoReciclaje As Boolean = False
        Dim VImpr_Escan As Boolean = False
        Dim vVaciapverde As Boolean = True

        Try

            vRegResu = lsTablas(IResu).LeerRegistro_GetRow(lsTablas(IResu).Tabla, "TipoDoc='" & pTipo & "' and serie='" & pSerie & "' and numero='" & pNumero & "'")
            If IsNothing(vRegResu) = True Then
                ' sbGrabarSQLlog(lsTablas(Iresu), "modImpresionFactura", "Factura no encontrada:[pTipo=" & pTipo & "][pSerie=" & pSerie & "][pNumero=" & pNumero & "]")
                Exit Sub
            End If

            '=========================================================================================
            'DATOS CLIENTE
            '=========================================================================================
            'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono
            vExentoReciclaje = False

            If vRegResu("cliente") <> "99999" Then
                vRegCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla, "codigo='" & vRegResu("cliente") & "'")
                If IsNothing(vRegCli) = True Then
                    sbGrabarSQLlog(lsTablas(iCli), "modImpresionFactura", "Cliente no encontrado: [codigo=" & vRegResu("cliente") & "]")
                Else
                    vTextoMoneda = vRegCli("TextoMoneda").ToString.Trim
                    VImpr_Escan = vRegCli("Impr_Escan")

                    If vRegCli("Plataforma") = True Then 'cliente de PLATAFORMA
                        'Leer datos del cliente de la cabecera del albaran
                        GoTo gtDatosAlbaran
                    Else 'cliente codificado
                        vNombreComercial = vRegCli("nombreComercial")
                        vRazonSocial = vRegCli("RazonSocial")
                        vDireccion = vRegCli("Direccion")
                        vCP = vRegCli("CP")
                        vPoblacion = vRegCli("Poblacion")
                        vProvincia = vRegCli("Provincia")
                        vCodPro = vRegCli("CodProveedor")
                        vDia1Pago = vRegCli("Dia1Pago")
                        vDia2Pago = vRegCli("Dia2Pago")
                        vDia3Pago = vRegCli("Dia3Pago")
                        vBanco = vRegCli("Banco")
                        vAgencia = vRegCli("Agencia")
                        vEntidad = vRegCli("Entidad")
                        vOficina = vRegCli("Oficina")
                        vDC = vRegCli("DC")
                        vNCuenta = vRegCli("NCuenta")
                        vIBAN = vRegCli("IBAN")
                        vBIC = vRegCli("BIC")
                        vExentoReciclaje = vRegCli("ExentoReciclaje")
                    End If

                    vRegDir = lsTablas(iDir).LeerRegistro_GetRow(lsTablas(iDir).Tabla, "Tipo='F' and codigo='" & vRegResu("Cliente") & "'")
                    If IsNothing(vRegDir) = False Then
                        vRazonSocial = vRegDir("RazonSocial")
                        vDireccion = vRegDir("Direccion")
                        vCP = vRegDir("CP")
                        vPoblacion = vRegDir("Poblacion")
                        vProvincia = vRegDir("Provincia")
                    End If

                    vRegDir = lsTablas(iDir).LeerRegistro_GetRow(lsTablas(iDir).Tabla, "Tipo='D' and codigo='" & vRegResu("Cliente") & "'")
                    If IsNothing(vRegDir) = False Then
                        vRazonSocialDepa = vRegDir("RazonSocial")
                        vDireccionDepa = vRegDir("Direccion")
                        vCPDepa = vRegDir("CP")
                        vPoblacionDepa = vRegDir("Poblacion")
                        vProvinciaDepa = vRegDir("Provincia")
                    End If

                    vDatosCliente = vRegCli("codigo") & "|" & vNombreComercial & "|" & vRazonSocial & "|" & vDireccion & "|" & vCP & "|" & vPoblacion & "|" & vProvincia & "|" & vRegCli("NIF") & "|" & vRegCli("Telefono") & "|" & vRazonSocialDepa & "|" & vDireccionDepa & "|" & vCPDepa & "|" & vPoblacionDepa & "|" & vProvinciaDepa
                End If
            Else
gtDatosAlbaran:
                '---- Leer el Albaran por el numero de Factura -------------------
                vRegAlb = lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla, "Factura='" & vRegResu("TipoDoc") & "' and SerieFac='" & vRegResu("Serie") & "' and NFactura='" & vRegResu("Numero") & "'")
                If IsNothing(vRegAlb) = True Then
                    sbGrabarSQLlog(lsTablas(Icab), "modImpresionFactura", "Cabecera Albaran no encontrado: [Factura=" & vRegResu("TipoDoc") & "-" & vRegResu("Serie") & "/" & vRegResu("Numero") & "]")
                Else
                    vDatosCliente = vRegAlb("Cliente") & "|" & vRegAlb("Nombre") & "|" & vRegAlb("RazonSocial") & "|" & vRegAlb("Direccion") & "|" & vRegAlb("CP") & "|" & vRegAlb("Poblacion") & "|" & vRegAlb("Provincia") & "|" & vRegAlb("NIF") & "|||||" & ""
                    vTextoMoneda = "€"
                End If
                '-----------------------------------------------------------------
            End If
            '=========================================================================================



            For c As Integer = 1 To pNCopias
                '=========================================================================================
                'DATOS EMPRESA            
                '=========================================================================================
                'Nombre Empresa|Razon Social|Direccion|C.Postal|Población|Provincia|NIF|Teléfono|Fax
                vVariableImpresion = fnDatosEmpresaImprimibles()
                print.ImprimeGrupo("Datos Empresa", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS CLIENTE                
                '=========================================================================================
                'Cod.Cliente|Nombre|Razon Social|Direccion|C.Postal|Poblacion|Provincia|NIF|Telefono|RazonSocialDepa|DireccionDepa|CPostal Depa|PoblacionDepa|ProvinciaDepa|NombrePuntoVenta                
                vVariableImpresion = vDatosCliente & "|" & pNombrePuntoVenta
                print.ImprimeGrupo("Datos Cliente", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DATOS DOCUMENTO
                '=========================================================================================
                '#Hoja|Documento|Fecha|Nº Documento|Gestor|Enviado por|Nº Pedido|Nº Proveedor
                'If vRegResu("Tipodoc") = "A" Then vTextDocu = "F.RECTIFI." Else vTextDocu = "FACTURA"

                'Select Case vRegResu("TipoDoc")
                '    Case "A"
                '        vTextDocu = "FRA. RECTIFICATIVA"

                '    Case "F"
                '        vTextDocu = "FACTURA"

                '    Case "T"
                '        vTextDocu = "FRA. SIMPLIFICADA"

                '    Case "R"
                '        vTextDocu = "FRA.SIMPLIFICADA RECTIFICATIVA"
                'End Select

                vTextDocu = fnLeerTipoDoc(IIf(vRegResu("TipoDoc") = "A", "D", vRegResu("TipoDoc")), True)

                vVariableImpresion = "0" & "|" & vTextDocu & "|" & fnValidaFecha(vRegResu("Fecha"), SentidoFecha.F_Leer) & "|" & vRegResu("Tipodoc") & "-" & vRegResu("serie") & "-" & vRegResu("LetraSerie") & "/" & vRegResu("numero") & "|||" & pNPedido & "|" & vCodPro
                print.ImprimeGrupo("Datos Documento", vVariableImpresion)
                '=========================================================================================



                '=========================================================================================
                'DETALLE
                '=========================================================================================
                '    1       2           3          4        5     6     7     8       9          10
                'Nº Linea|Referencia|Descripcion|Unidades|Precio|%Dto1|%Dto2|%Dto3|Importe línea|%IVA
                '---- Leer cabecera ---------------------------------
                SumaReciclaje = 0 'D1-147
                SumaAcumulado = 0 'D1-147
                vVaciapverde = True

                '---- D1-166 -----------
                'Controlar si hay distintos %Dto en pie de albaran
                '(Solo se imprime el %Dto cuando es el mismo %Dto en todos los albaranes)
                Dim vImprimeDto As Boolean = True
                Dim vDto As String = ""
                '-----------------------

                fnAbreTablaAux(iAux1, Icab, "modImpresionFactura")
                lsTablas(iAux1).Lector_Cargar("select * from " & lsTablas(iAux1).Tabla_Parseada & " where Factura='" & vRegResu("TipoDoc") & "' and serieFac='" & vRegResu("serie") & "' and NFactura=" & SDbl(vRegResu("numero")) & " order by TipoDoc,Serie,Numero")
                Do Until lsTablas(iAux1).Lector.Read = False
                    'Se quita esta linea para permitir imprimir leyenda de Pedido en Facturas directas (D2-129)
                    'If lsTablas(iAux1).Lector("TipoDoc") = "F" Or lsTablas(iAux1).Lector("TipoDoc") = "D" Or lsTablas(iAux1).Lector("TipoDoc") = "E" Then vImprimirLeyenda = False Else vImprimirLeyenda = True  'no imprimir leyenda en Facturas Directas                                       
                    If vImprimirLeyenda = True Then
                        If lsTablas(iAux1).Lector("Pedido").ToString.Trim <> "" Then
                            vVariableImpresion = "SU PEDIDO Nº " & lsTablas(iAux1).Lector("Pedido").ToString.Trim
                            print.ImprimeGrupo("Detalle", vVariableImpresion & "|_LP")
                        End If

                        If pFacturaDirecta = False Then 'se comprueba si es factura directa (para no imprimir leyenda)
                            vVariableImpresion = "Albarán " & lsTablas(iAux1).Lector("TipoDoc") & "-" & lsTablas(iAux1).Lector("serie") & "-" & lsTablas(iAux1).Lector("LetraSerie") & "/" & lsTablas(iAux1).Lector("numero") & " de Fecha " & fnValidaFecha(lsTablas(iAux1).Lector("Fecha"), SentidoFecha.F_Leer)
                            print.ImprimeGrupo("Detalle", vVariableImpresion & "|_LA")
                            'vImprimirLeyenda = False
                        End If

                        'If lsTablas(iAux1).Lector("TipoDoc") = "B" Then
                        '    vImprimirDatosPago = True
                        'Else
                        '    vImprimirDatosPago = False
                        'End If                        
                    End If

                    '---- D1-166 -----------
                    'Controlar si hay distintos %Dto en pie de albaran
                    '(Solo se imprime el %Dto cuando es el mismo %Dto en todos los albaranes)
                    If vImprimeDto = True Then
                        If SDbl(vDto) = 0 Then
                            vDto = lsTablas(iAux1).Lector("Dto").ToString
                        Else
                            If SDbl(vDto) <> lsTablas(iAux1).Lector("Dto") Then
                                vImprimeDto = False
                                vDto = ""
                            End If
                        End If
                    End If
                    '---- D1-166 -------------

                    '---- Leer detalle del albaran -----------------
                    Dim vItem As Short = 1
                    ReDim TablaDividir(0)
                    fnAbreTablaAux(iAux2, Idet, "modImpresionFactura")
                    Dim vSQLDetalle As String = "select * from " & lsTablas(iAux2).Tabla_Parseada & " where TipoDoc='" & lsTablas(iAux1).Lector("TipoDoc") & "' and serie='" & lsTablas(iAux1).Lector("serie") & "' and numero='" & lsTablas(iAux1).Lector("numero") & "' ORDER BY Linea"
                    lsTablas(iAux2).Lector_Cargar(vSQLDetalle)
                    Do Until lsTablas(iAux2).Lector.Read = False
                        vVariableImpresion = vItem.ToString.PadLeft(3, "0")

                        If lsTablas(iAux2).Lector("referencia") = "." Then
                            vVariableImpresion = vVariableImpresion & "||" & lsTablas(iAux2).Lector("Descripcion") & "|||||||"
                        Else
                            If lsTablas(iAux2).Lector("referencia") = "NR" Or lsTablas(iAux2).Lector("referencia") = "NRSC" Then
                                vVariableImpresion = vVariableImpresion & "||" & lsTablas(iAux2).Lector("descripcion")
                            Else
                                '---- buscar por Referencia del Cliente ---------------------------------------------------------------------------------
                                vReg = lsTablas(iRefCli).LeerRegistro_GetRow(lsTablas(iRefCli).Tabla, "Cliente='" & vRegResu("cliente") & "' AND Referencia='" & lsTablas(iAux2).Lector("referencia") & "'")
                                If IsNothing(vReg) = False Then
                                    If vReg("DesCli").ToString.Length <= 50 Then
                                        vVariableImpresion = vVariableImpresion & "|" & vReg("RefCliente") & "|" & vReg("DesCli").ToString
                                    Else
                                        DescriLarga = vReg("DesCli")
                                        sbDividir_Texto(DescriLarga, 50)
                                        vVariableImpresion = vVariableImpresion & "|" & vReg("RefCliente") & "|" & TablaDividir(0)
                                    End If
                                Else
                                    ' Compruebo que tenga la descripción Larga
                                    vReg = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & lsTablas(iAux2).Lector("referencia") & "'")
                                    If IsNothing(vReg) = False Then
                                        If vReg("Descri_Larga").ToString.Trim <> "" Then
                                            DescriLarga = vReg("Descri_Larga").ToString.Trim()
                                            sbDividir_Texto(DescriLarga, 50)
                                            vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux2).Lector("referencia") & "|" & TablaDividir(0)
                                        Else
                                            vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux2).Lector("referencia") & "|" & lsTablas(iAux2).Lector("descripcion")
                                        End If
                                    Else
                                        vVariableImpresion = vVariableImpresion & "|" & lsTablas(iAux2).Lector("referencia") & "|" & lsTablas(iAux2).Lector("descripcion")
                                    End If
                                End If
                                '-----------------------------------------------------------------------------------------------------------------------

                                If vExentoReciclaje = False Then
                                    sbCalculaTotalResiduos(lsTablas(iAux2).Lector("referencia"), lsTablas(iAux2).Lector("Unidades"), lsTablas(iAux2).Lector("Impo_Recicla"), lsTablas(iAux2).Lector("Impo_Acumula"), vVaciapverde)
                                    vVaciapverde = False
                                End If
                            End If

                            vVariableImpresion = vVariableImpresion & "|" & Format(lsTablas(iAux2).Lector("unidades"), vMascaraUni)  'Cantidad
                            vVariableImpresion = vVariableImpresion & "|" & Format(lsTablas(iAux2).Lector("precio"), vMascaraPrec) & "|" & Format(lsTablas(iAux2).Lector("dto"), "0.00") & "|" & Format(lsTablas(iAux2).Lector("dto2"), "0.00") & "|" & Format(lsTablas(iAux2).Lector("dto3"), "0.00") & "|" & Format(lsTablas(iAux2).Lector("TotalLinea"), vMascaraTotL) & "|" & lsTablas(iAux2).Lector("iva")  'Precio|%Dto|Importe|%IVA
                        End If

                        print.ImprimeGrupo("Detalle", vVariableImpresion)

                        For J As Short = 1 To UBound(TablaDividir)
                            vVariableImpresion = "||" & TablaDividir(J) & "||||||||"
                            print.ImprimeGrupo("Detalle", vVariableImpresion)
                        Next J

                        '---- Miro si tiene escandallo y lo tiene que imprimir ------------------------------------------
                        If lsTablas(iAux2).Lector("referencia") <> "." And lsTablas(iAux2).Lector("referencia").ToString.ToUpper <> "NR" And lsTablas(iAux2).Lector("referencia").ToString.ToUpper <> "NRSC" Then
                            If VImpr_Escan = True And lsTablas(iAux2).Lector("Escandallo") = True Then
                                Dim vSQLDesrec As String = "(select Descripcion from " & lsTablas(iArt).Tabla_Parseada & " where Referencia=dr.Refescandallo) AS vDscriRef "
                                Dim vSQL1 As String = "Select *," & vSQLDesrec & " FROM " & lsTablas(iAuxEsc).Tabla_Parseada & " dr WHERE Referencia='" & lsTablas(iAux2).Lector("referencia") & "' order by orden"

                                lsTablas(iAuxEsc).Lector_Cargar(vSQL1)

                                Try

                                    Do Until lsTablas(iAuxEsc).Lector.Read = False
                                        vVariableImpresion = "|" & lsTablas(iAuxEsc).Lector("RefEscandallo") & "|" & lsTablas(iAuxEsc).Lector("vDscriRef") & "|"
                                        vCantiEscanda = lsTablas(iAuxEsc).Lector("Unidades") * lsTablas(iAux2).Lector("unidades")
                                        vVariableImpresion = vVariableImpresion & Format(vCantiEscanda, vMascaraUni) & "||||||"
                                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                                    Loop

                                Catch ex As Exception
                                    sbOnERROR("modImpresionFactura", ex.ToString)
                                End Try

                                lsTablas(iAuxEsc).Lector_Cerrar()
                            End If
                        End If
                        '-------------------------------------------------------------------------------------------------

                        vItem = vItem + 1
                    Loop
                    lsTablas(iAux2).Lector_Cerrar()
                    '-----------------------------------------------
                Loop
                lsTablas(iAux1).Lector_Cerrar()
                '----------------------------------------------------
                '========================================================================================= 'Fin Detalle

                '=========================================================================================
                ' Miro  si tiene punto Verde
                '=========================================================================================
                Dim vSalto As Boolean = True
                If Idx <> 0 Then
                    For j As Short = 0 To UBound(PuntoVerde)
                        If PuntoVerde(j).Unidades <> 0 Then
                            If vSalto = True Then
                                vVariableImpresion = "|||||||"
                                print.ImprimeGrupo("Detalle", vVariableImpresion)
                                vSalto = False
                            End If
                            vVariableImpresion = "||"
                            vVariableImpresion = vVariableImpresion + PuntoVerde(j).Descripcion + "|"
                            If PuntoVerde(j).Unidades <> 0 Then vTexto = Format(PuntoVerde(j).Unidades, vMascaraUni) Else vTexto = ""
                            vVariableImpresion = vVariableImpresion + vTexto + "|"
                            If PuntoVerde(j).Precio <> 0 Then vTexto = Format(PuntoVerde(j).Precio, vMascaraPrec) Else vTexto = ""
                            vVariableImpresion = vVariableImpresion + vTexto + "|"
                            vVariableImpresion = vVariableImpresion + "|||" 'dto|dto2|dto3
                            If PuntoVerde(j).ImporteTipo <> 0 Then vTexto = Format(PuntoVerde(j).ImporteTipo, vMascaraTotL) Else vTexto = ""
                            vVariableImpresion = vVariableImpresion + vTexto + "|"
                            print.ImprimeGrupo("Detalle", vVariableImpresion)
                        End If
                    Next j
                End If
                '=========================================================================================



                '=========================================================================================
                'IMPORTES
                '=========================================================================================
                '     1          2            3         4      5       6      7       8        9      10    11     12    13        14 
                'Total Neto|Imp.Residuos|Imp.Res.Acum|Portes|%Dto.|Imp.Dto.|%Ret.|Imp.Ret.|Base.Impo|%Iva|Imp.Iva|%Rec|Impo-Rec|Total Documento
                Cargatotales = True

                Dim vTotalFactura As Double = vRegResu("ImporteNeto") - vRegResu("ImporteDto") + vRegResu("ImportePortes") + vRegResu("ImporteIVA1") + vRegResu("ImporteRec1") + vRegResu("ImporteIVA2") + vRegResu("ImporteRec2") + vRegResu("ImporteIVA3") + vRegResu("ImporteRec3") + vRegResu("Impo_Recicla") + vRegResu("Impo_Acumula") - vRegResu("ImporteRet")

                '---- D1-166 --------------------
                'vVariableImpresion = vRegResu("ImporteNeto") & "|" & vRegResu("Impo_Recicla") & "|" & vRegResu("Impo_Acumula") & "|" & vRegResu("ImportePortes") & "||" & vRegResu("ImporteDto") & "||" & vRegResu("ImporteRet") & "|"
                vVariableImpresion = vRegResu("ImporteNeto") & "|" & vRegResu("Impo_Recicla") & "|" & vRegResu("Impo_Acumula") & "|" & vRegResu("ImportePortes") & "|" & vDto & "|" & vRegResu("ImporteDto") & "||" & vRegResu("ImporteRet") & "|"
                '--------------------------------

                ' 1ª Base
                If vRegResu("Base1") <> 0 Then
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("Base1"), "#,##0.00") + "|"
                    ' % Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("IVA1"), "##0.00") + "|"
                    ' Importe Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("ImporteIVA1"), "#,##0.00") + "|"
                    ' % Recargo
                    If vRegResu("ImporteRec1") <> 0 Then 'D1-256
                        vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("Rec1"), "##0.00") + "|"
                    Else
                        vVariableImpresion = vVariableImpresion + "" + "|"
                    End If

                    ' Importe Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("ImporteRec1"), "#,##0.00") + "|"
                    ' Totales
                    sbCarga_Totales(vRegResu("TipoDoc"), vTotalFactura)
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If


                ' Compruebo que se puso el total
                If Cargatotales = False Then vVariableImpresion = "||||||||"

                ' 2ª Base
                If vRegResu("Base2") <> 0 Then
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("Base2"), "#,##0.00") + "|"
                    ' % Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("IVA2"), "##0.00") + "|"
                    ' Importe Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("ImporteIVA2"), "#,##0.00") + "|"
                    ' % Recargo
                    If vRegResu("ImporteRec2") <> 0 Then 'D1-256
                        vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("Rec2"), "##0.00") + "|"
                    Else
                        vVariableImpresion = vVariableImpresion + "" + "|"
                    End If

                    ' Importe Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("ImporteRec2"), "#,##0.00") + "|"
                    ' Totales                    
                    sbCarga_Totales(vRegResu("TipoDoc"), vTotalFactura)
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If
                ' Compruebo que se puso el total
                If Cargatotales = False Then vVariableImpresion = "||||||||"

                ' 3ª Base
                If vRegResu("Base3") <> 0 Then
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("Base3"), "#,##0.00") + "|"
                    ' % Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("IVA3"), "##0.00") + "|"
                    ' Importe Iva
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("ImporteIVA3"), "#,##0.00") + "|"
                    ' % Recargo
                    If vRegResu("ImporteRec3") <> 0 Then 'D1-256
                        vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("Rec3"), "##0.00") + "|"
                    Else
                        vVariableImpresion = vVariableImpresion + "" + "|"
                    End If

                    ' Importe Recargo
                    vVariableImpresion = vVariableImpresion + fnCBlancos(vRegResu("ImporteRec3"), "#,##0.00") + "|"
                    ' Totales
                    sbCarga_Totales(vRegResu("TipoDoc"), vTotalFactura)
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If


                ' Imprimo cuando no tiene Ivas
                'Total Neto|Imp.Residuos|Imp.Res.Acum|Portes|%Dto.|Imp.Dto.|%Ret.|Imp.Ret.|Base.Impo|%Iva|Imp.Iva|%Rec|Impo-Rec|Total Documento
                If vRegResu("Base1") + vRegResu("Base2") + vRegResu("Base3") = 0 Then
                    vVariableImpresion = vVariableImpresion + "|||||"
                    ' Totales
                    vTotalFactura = vRegResu("ImporteNeto") + vRegResu("ImportePortes") - vRegResu("ImporteDto") - vRegResu("ImporteRet")
                    sbCarga_Totales(vRegResu("Tipodoc"), vTotalFactura)
                    print.ImprimeGrupo("Importes", vVariableImpresion)
                End If
                '========================================================================================= 'Fin Importes



                '=========================================================================================
                'VENCIMIENTOS
                '=========================================================================================
                'Vto.01|Vto.02|Vto.03|Vto.04|Vto.05|Vto.06|Vto.07|Vto.08|Vto.09|Vto.10|Vto.11|Vto.12|ImpVto.01|ImpVto.02|ImpVto.03|ImpVto.04|ImpVto.05|ImpVto.06|ImpVto.07|ImpVto.08|ImpVto.09|ImpVto.10|ImpVto.11|ImpVto.12|Forma Pago|Banco|Agencia|Entidad|Oficina|DC|Num.Cuenta|IBAN|BIC
                If vImprimirDatosPago = True Then
                    vCodFPago = vRegResu("FPago")
                    vDesFPago = lsTablas(iFPa).Leer_Registro_Libre(lsTablas(iFPa).Tabla, "Nombre", "codigo='" & vCodFPago & "'")

                    If vRegResu("TipoDoc") <> "A" Then
                        sbCalculoVencimientos(fnValidaFecha(vRegResu("Fecha"), SentidoFecha.F_Leer), vTotalFactura, vDia1Pago, vDia2Pago, vDia3Pago, vCodFPago, vVencimientos)

                        '---- Cargo las fechas ------
                        vVariableImpresion = ""
                        For f As Short = 1 To 12
                            vVariableImpresion = vVariableImpresion & vVencimientos.FechaVto(f) & "|"
                        Next
                        '----------------------------

                        '---- Cargo los importes ----                    
                        For i As Short = 1 To 12
                            If vVencimientos.ImpoVto(i) <> 0 Then
                                vVariableImpresion = vVariableImpresion & Format(vVencimientos.ImpoVto(i), "#,##0.00") & "|"
                            Else
                                vVariableImpresion = vVariableImpresion & "|"
                            End If
                        Next
                        '----------------------------                    

                        vVariableImpresion = vVariableImpresion & vDesFPago & "|" & vBanco & "|" & vAgencia & "|" & vEntidad & "|" & vOficina & "|" & vDC & "|" & vNCuenta & "|" & vIBAN & "|" & vBIC
                    Else 'ABONO                    
                        vVariableImpresion = "||||||||||||||||||||||||" & vDesFPago & "|" & vBanco & "|" & vAgencia & "|" & vEntidad & "|" & vOficina & "|" & vDC & "|" & vNCuenta & "|" & vIBAN & "|" & vBIC
                    End If

                    print.ImprimeGrupo("Vencimientos", vVariableImpresion)
                End If
                '=========================================================================================



                If c > 1 Or pEsCopia = True Then
                    print.EsCopia = True
                Else
                    print.EsCopia = False
                End If

                print.DocumentName = vRegResu("TipoDoc") & "-" & vRegResu("serie") & "-" & vRegResu("LetraSerie") & "-" & vRegResu("Numero")
                vNombreDoc = print.DocumentName

                If pPantalla = True Then
                    print.Impresora = vPrinterSettings.PrinterName
                End If

                print.Imprimiendo()
                If pPantalla = False Then
                    print.m_PrintDocument.Print()
                End If
                print.NuevoDocumento()

            Next

        Catch ex As Exception
            sbOnERROR("modImpresionFactura", ex.ToString)
        End Try

    End Sub

    Private Sub sbCalculaTotalResiduos(pRef As String, pCantidad As Double, pImpResiduo As Double, pImpAcumula As Double, ByVal vVaciapverde As Boolean)

        Try
            'SumaReciclaje = 0  'D1-147
            'SumaAcumulado = 0  'D1-147

            vRegResiduos = lsTablas(iArt).LeerRegistro_GetRow(lsTablas(iArt).Tabla, "referencia='" & pRef & "'")
            If IsNothing(vRegResiduos) = False Then
                If vRegResiduos("Reciclaje").ToString.Trim <> "" Then
                    SbCalcula_Residuos(pCantidad, PuntoVerde, vRegResiduos("Reciclaje"), "", pImpResiduo, True, False, vVaciapverde)
                End If

                If vRegResiduos("Acumula").ToString.Trim <> "" Then
                    SbCalcula_Residuos(pCantidad, PuntoVerde, "", vRegResiduos("Acumula"), pImpAcumula, False, True, vVaciapverde)
                End If
            End If

        Catch ex As Exception
            sbOnERROR("modImpresionFactura", ex.ToString, "[pRef=" & pRef & "]")
        End Try

    End Sub

    Private Sub sbCarga_Totales(pTipoDoc As String, pTotal As Double)
        Dim vTexto As String

        Try

            If vTextoMoneda = "" Then vTextoMoneda = "€"

            If Cargatotales Then
                If pTipoDoc = "A" Or pTipoDoc = "D" Or pTipoDoc = "R" Then
                    If pTotal <> 0 Then vTexto = vTextoMoneda + " -" + fnCBlancos(pTotal, "#,##0.00") Else vTexto = ""
                Else
                    If pTotal <> 0 Then vTexto = vTextoMoneda + " " + fnCBlancos(pTotal, "#,##0.00") Else vTexto = ""
                End If
                vVariableImpresion = vVariableImpresion + vTexto + "|"
                Cargatotales = False
            Else
                vTexto = "" : vVariableImpresion = vVariableImpresion + vTexto + "|"
            End If

        Catch ex As Exception
            sbOnERROR("modImpresionFactura", ex.Message)
        End Try

    End Sub

    Public Sub sbCalculoVencimientos(pFechaFactura As String, pImporteFactura As Double, pDia1 As Short, pDia2 As Short, pDia3 As Short, pCodFPago As String, ByRef pVencimientos As SicoClasesNET2013.clsVencimientos)
        Dim vRegFPago As DataRow

        Try

            If pCodFPago = "" Then Exit Sub

            vRegFPago = lsTablas(iFPa).LeerRegistro_GetRow(lsTablas(iFPa).Tabla, "codigo='" & pCodFPago & "'")
            If IsNothing(vRegFPago) = True Then Exit Sub

            vDesFPago = vRegFPago("nombre")

            With pVencimientos
                .TipoVencimiento = vConfig.vTipoVencimientos

                For v As Short = 3 To 14
                    .Vencimiento = SDbl(vRegFPago(v))
                Next

                .FechaFra = pFechaFactura
                .DiaFijo = pDia1
                .DiaFijo = pDia2
                .DiaFijo = pDia3
                .ImporteFactura = pImporteFactura
                .DecimalesRedondeo = 2
                .CalculaVencimiento()
            End With

        Catch ex As Exception
            sbOnERROR("modImpresionFactura", ex.Message, "[FPago=" & pCodFPago & "][FechaFactura=" & pFechaFactura & "][ImporteFactura=" & pImporteFactura & "][Dia1=" & pDia1 & "][Dia2=" & pDia2 & "][Dia3=" & pDia3 & "] - " & ex.ToString)
        End Try

    End Sub

End Module
