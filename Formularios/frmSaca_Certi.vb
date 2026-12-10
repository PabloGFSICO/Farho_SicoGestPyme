Public Class frmSaca_Certi

#Region "Definiciones"
    Dim vCert As New SicoCertificadosV6.Certificados
    Dim vFormLoad As Boolean = True
    Dim sDatosCertificado As String, sNombreCertificado As String

    '================================================
    'Declaraciones para Grid
    '================================================    
    Dim cGrid As New SicoClasesNET2013.clsGrid

    Dim vCNom As Integer = 0 'Columna Nombre Certificado
    Dim vCFec As Integer = 1 'Columna Fecha Expiracion
    Dim vCCla As Integer = 2 'Columna Clave
    Dim vCCer As Integer = 3 'Columna Certificado Completo
    '================================================

    Private Structure tDatosCert
        Dim sId As String
        Dim sNombre As String
        Dim sDetalleCert As String
        Dim sRutaExportaCert As String
        Dim sRutaOrigen As String
        Dim sRutaDestino As String
        Dim sRutaCertificado As String
    End Structure

    Dim vDatosCert As tDatosCert
    Dim sNombreDirectorio As String
    Dim lstMsg As New List(Of String)

#End Region


#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                   
                    sbFirmar_Xml()

                Case 1 'SALIR                                                
                    Close()
            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try


            sbCerrarTablas(Me)

            Me.Tag = "CERRAR"

            vSalir = False
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()

            '-------------------------------------

            CentraForm()

            If fnAbrirTablas() = False Then vSalir = True


            sbConfiguraTitulosGrid()

            sNombreDirectorio = vDirectorio & "\FACTURASELECTRONICAS" & vAnoCurso
            vDatosCert.sRutaOrigen = sNombreDirectorio & "\" & frmFacturaE.cboFac.Text
            vDatosCert.sRutaDestino = sNombreDirectorio & "\facturafirmada.xml"
            vDatosCert.sRutaCertificado = vDirectorio & "\copiacert.pfx"
            vDatosCert.sRutaExportaCert = vDirectorio & "\copiacert.pfx"

            sbCargarCertificados()

            vFormLoad = False

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

#Region "Grid Certificados"

    Private Sub Grid_DoubleClick(sender As Object, e As EventArgs) Handles Grid.DoubleClick
        sDatosCertificado = cGrid.Text(Grid.Row, 3)
        sbCarga_Datos()
        sNombreCertificado = cGrid.Text(Grid.Row, 0)

        sbExporta_Firma
    End Sub

#End Region

    '==================================================================================================================

#Region "Funciones"

    Private Function fnAbrirTablas() As Boolean

        fnAbrirTablas = False

        Try

            '================================================================
            'ABRIR TABLAS AUXILIARES 
            '================================================================

            '================================================================            

            fnAbrirTablas = True

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Function

#End Region



#Region "Procedimientos"

    Private Sub sbActualiza_Recapitulativo()
        Dim sTipoDocu As String, sSerie As String, sNumero As String
        Try
            sTipoDocu = Mid(frmFacturaE.cboFac.Text, 7, 1)
            sSerie = Mid(frmFacturaE.cboFac.Text, 8, 3)
            sNumero = Mid(frmFacturaE.cboFac.Text, 11, 6)

            If lsTablas(IResu).GetEqual("TipoDoc='" & sTipoDocu & "' And Serie='" & sSerie & "' And Numero='" & sNumero & "'") = True Then

                lsTablas(IResu).Fila("Firmada") = True
                lsTablas(IResu).Update()

            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCargarCertificados()
        Dim vFechaCert As String
        Dim vFechaXMl As String
        Dim tbCert() As String
        Dim vPosi1 As Integer, vPosi2 As Integer
        Dim sNombreCert As String

        Dim vLineaGrid As Integer = 1

        ReDim Gridarray(0 To Grid.Cols - 1)
        'cGrid.RefrescarScroll = False
        cGrid.Borra_Grid()


        Try

            vFechaXMl = Format(Date.Today, "dd/MM/yyyy")

            tbCert = vCert.GetCertificados()

            ''======================================================================================================================
            ''CARGAR CERTIFICADOS INSTALADOS EN EL EQUIPO
            ''======================================================================================================================

            For i = 0 To UBound(tbCert) - 1
                vFechaCert = fnLeft(fnRight(tbCert(i), 19), 10)
                If fnValidaFecha(vFechaCert, SentidoFecha.F_Grabar) >= fnValidaFecha(vFechaXMl, SentidoFecha.F_Grabar) Then
                    ' Miro a ver si el Codigo CN= esta antes o despues del codigo O=
                    ' Si está antes son certificados anteriores al 2017.
                    ' Si esta despues son posteriores
                    ' Si son anteriores pongo la Entidad como CN=
                    ' Si son Posteriores pongo la Entidad como O=

                    vPosi1 = InStr(tbCert(i), "CN=")
                    vPosi2 = InStr(tbCert(i), "O=")

                    If vPosi1 <> 0 And vPosi2 <> 0 Then
                        If vPosi1 < vPosi2 Then
                            ' Anteriores al 2017
                            vPosi2 = InStr(vPosi1, tbCert(i), "-")
                            sNombreCert = Mid(tbCert(i), vPosi1 + 3, vPosi2 - vPosi1)
                        Else
                            vPosi1 = InStr(vPosi2 + 2, tbCert(i), ",")
                            sNombreCert = Mid(tbCert(i), vPosi2 + 2, vPosi1 - vPosi2)

                            vPosi1 = InStr(tbCert(i), "CN=")
                            vPosi2 = InStr(vPosi1, tbCert(i), ", ")

                            sNombreCert = sNombreCert & "(" & Mid(tbCert(i), vPosi1 + 3, vPosi2 - vPosi1 - 3) & ")"
                        End If

                        Gridarray(vCNom) = sNombreCert
                        Gridarray(vCFec) = vFechaCert
                        Gridarray(vCCla) = ""
                        Gridarray(vCCer) = tbCert(i)

                        cGrid.CargaLineas(Gridarray, vLineaGrid)
                        vLineaGrid = vLineaGrid + 1

                    End If
                End If

            Next i

            sbLeerFicheroCertificados()



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbCarga_Datos()
        Dim Valor() As String
        Dim ValorCert() As String
        Dim i As Integer

        Try
            Valor = Split(sDatosCertificado, "|")
            vDatosCert.sId = Valor(0)
            vDatosCert.sNombre = Valor(1)
            valorcert = vCert.InfoCertificado(vDatosCert.sId)
            vDatosCert.sDetalleCert = "ID|Persona|Emisor|ValidoDesde|ValidoHasta|TamClave|NumeroSerie"

            For i = 0 To UBound(valorcert) - 1
                vDatosCert.sDetalleCert = vDatosCert.sDetalleCert & Chr(13) & Chr(10) & valorcert(i)
            Next

            lstMsg.Add("Carga Detalles - Mensajes:" & vCert.Mensajes)
            lstMsg.Add("Carga Detalles - Ultimo Error:" & vCert.MensajeError)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbConfiguraTitulosGrid()
        Try
            cGrid.Tabla = Grid
            cGrid.Forma = Me
            cGrid.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            cGrid.MostrarCeroEnColumnas = ""
            cGrid.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla

            sbInicializacionGrid(cGrid)



            cGrid.NumLineas = 9

            ' Titulos: Cabeceras de la Grid            
            '                       0          1          2          3           4  
            cGrid.Titulos = "Emitido para|Fecha Expiración |Descripcion|Certi"



            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0  1  2  3  4
            cGrid.NumCar = "090010"



            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                     0 1 2 3 4
            cGrid.Decimales = "0000"



            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   01234
            cGrid.Alinear = "02"
            cGrid.AlinearCab = "22"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     01
            cGrid.TipoCampo = "AF"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            cGrid.NumCol = 4
            cGrid.ColInvisible = 2

            cGrid.Config_Grid()

            Grid.ScrollBars = ScrollBars.Vertical

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try
    End Sub

    Private Sub sbExporta_Firma()
        Dim Valor() As String

        Valor = Split(sDatosCertificado, "|")

        If vCert.ExportarCertificado(Valor(0), vDatosCert.sRutaExportaCert, cGrid.Text(Grid.Row, 2)) Then
            lstMsg.Add("Exportar - Firmado")
        Else
            lstMsg.Add("Exportar - Ultimo Error:" & vCert.MensajeError)
        End If

    End Sub

    Private Sub sbFirmar_Xml()
        Dim vFichero As New SicoClases.Ficheros.clsArchivos

        Try

            If vCert.FirmarDocumento(vDatosCert.sRutaOrigen, vDatosCert.sRutaDestino, vDatosCert.sRutaCertificado, cGrid.Text(Grid.Row, 2)) Then
                lstMsg.Add("Firmar - Firmado")
                MsgBox("La Factura ha sido << FIRMADA >>", 0, vNombreAplicacion + " Control Errores")

                sbActualiza_Recapitulativo()

                System.IO.File.Copy(vDatosCert.sRutaDestino, vDatosCert.sRutaOrigen, True)
                System.IO.File.Delete(vDatosCert.sRutaDestino)

            Else
                lstMsg.Add("Firmar - Ultimo Error:" & vCert.MensajeError)
                MsgBox("La Factura NO ha sido << FIRMADA >>", 0, vNombreAplicacion + " Control Errores")
            End If


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerFicheroCertificados()

        Try

            ''======================================================================================================================
            ''LEER FICHERO DE CERTIFICADOS PARA OBTENER LA CLAVE SI LA HUBIESE
            ''======================================================================================================================

            For i = 1 To Grid.Rows - 1
                If Grid.get_TextMatrix(i, 0).Trim = "" Then Exit For

                If lsTablas(iCert).GetEqual("Nombre='" & Grid.get_TextMatrix(i, 0) & "'") = True Then
                    Grid.set_TextMatrix(i, 2, fnDesEncriptar(lsTablas(iCert).Fila("Clave").ToString.Trim))
                End If
            Next i

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



#End Region
End Class