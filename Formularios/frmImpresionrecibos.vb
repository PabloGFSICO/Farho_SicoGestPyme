Public Class frmImpresionrecibos
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm


#Region "Declaraciones"

    Private vIndice As Short
    Dim print As New Informes.Impresos.clsImprimir()
    Dim VregCli As DataRow
    Dim VregCab As DataRow
    Dim vRegDir As DataRow
    Dim vNombrecliente As String = ""
    Dim vRazonSocial As String = ""
    Dim vDireccióncliente As String = ""
    Dim vCvPostal As String = ""
    Dim vPoblacion As String = ""
    Dim vProvincia As String = ""
    Dim vNIF As String = ""
    Dim vBanco As String = ""
    Dim vDireccionBanco As String = ""
    Dim viban As String = ""
    Dim vBic As String = ""
    Dim vEnti As String = ""
    Dim vSucu As String = ""
    Dim vDC As String = ""
    Dim vNumCuenta As String = ""
    Dim vCantidadLetra As String = ""
    Dim Vfacturas As String = ""
    Dim vTextoExp As String = ""
    Dim vTextoVto As String = ""
    Dim vDiaexp As String = ""
    Dim vMesxp As String = ""
    Dim vAnoexp As String = ""
    Dim vImporecibo As Double = 0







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
            Case 0 ' Año
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 1 ' Serie
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 2 ' Desde Factura
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 3 ' Extensión
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Or SDbl(aAlf(vIndice).Text) > 12 Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 4 ' Hasta Factura
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 5 ' Extensión
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Or SDbl(aAlf(vIndice).Text) > 12 Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 6 ' Desde Abono
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 7 ' Extensión
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Or SDbl(aAlf(vIndice).Text) > 12 Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 8 ' Hasta Abono
                If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

            Case 9 ' Extensión
                If aAlf(vIndice).FocoSiguiente <> aChk(0).hWnd Then Exit Sub
                If aAlf(vIndice).Text = "" Or SDbl(aAlf(vIndice).Text) > 12 Then aAlf(vIndice).Focus() : Exit Sub
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")

        End Select

    End Sub

#End Region

#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        Try

            vIndice = oBotonera.SelectedIndex

            Select Case vIndice
                Case 0 'impresora
                    '---------------------------------------------------


                    sbImprimir()

                    aAlf(0).Focus()
                    Exit Sub


                Case 1 'Fin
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


#Region "Procedimientos"


    Private Sub sbImprimir()

        Dim vFiltroNumero As String = ""
        Dim vSQLDocumentos As String = ""

        ' Giros/recibos/contados
        For i As Integer = 0 To 2
            If aChk(i).Checked = True Then
                If vSQLDocumentos.Trim = "" Then
                    vSQLDocumentos = "(Tipodoc='" & aChk(i).Tag & "'"
                Else
                    vSQLDocumentos = vSQLDocumentos & " or Tipodoc='" & aChk(i).Tag & "'"
                End If

            End If
        Next

        If vSQLDocumentos.Trim = "" Then aChk(0).Focus()

        vSQLDocumentos = vSQLDocumentos & ")"

        Try

            Informes.Impresos.Inicializar_Impresion_Documentos(vConfig.CadenaConexion, vCodEmpre & Informes.Impresos.TablaFiguras_NombreDefecto)
            sbCargaTablaImpresos()


            Print.Inicializar() '-INICIALIZAR EL OBJETO
            print.CargaImpreso(strDocumentos.DOC_RECIBO, False)
            fnDialogoSeleccionaImpresora(6, 2)
            print.Impresora = vIMPRESORA_Seleccionada


            fnAbreTablaAux(iAux1, iGiros, Me.Name)
            fnAbreTablaAux(iAux2, Iresu, Me.Name)

            ' Leo las Facturas

            If SDbl(aAlf(2).Text) <> 0 And SDbl(aAlf(4).Text) <> 0 Then
                vFiltroNumero = "Numero_Giro>='" & aAlf(1).Text & aAlf(2).Text & "/" & aAlf(3).Text & "' And Numero_Giro<='" & aAlf(1).Text & aAlf(4).Text & "/" & aAlf(5).Text & "'"

                vSQL = "Select * FROM " & lsTablas(iAux1).Tabla_Parseada & "  where Documento ='F' and " & vFiltroNumero & " and " & vSQLDocumentos & " And Año='" & aAlf(0).Text & "' order by Numero_Giro"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)


                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            sbImprime_Recibo()
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

            End If


            ' Leo los Abonos

            If SDbl(aAlf(6).Text) <> 0 And SDbl(aAlf(8).Text) <> 0 Then

                vFiltroNumero = "Numero_Giro>='" & aAlf(1).Text & aAlf(6).Text & "/" & aAlf(7).Text & "' And Numero_Giro<='" & aAlf(1).Text & aAlf(8).Text & "/" & aAlf(9).Text & "'"

                vSQL = "Select * FROM " & lsTablas(iAux1).Tabla_Parseada & "  where Documento ='A' and " & vFiltroNumero & " and " & vSQLDocumentos & " And Año='" & aAlf(0).Text & "' order by Numero_Giro"

                vSQLLectura = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL)


                Try
                    If IsNothing(vSQLLectura) = False Then
                        Do Until vSQLLectura.Read = False
                            sbImprime_Recibo()
                        Loop
                        vSQLLectura.Close()
                        vSQLLectura = Nothing
                    End If

                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub sbImprime_Recibo()
        Try


            '=========================================================================================
            'DATOS CLIENTE
            '=========================================================================================
            'C. Cliente|Nombre cliente|Razon Social|Dirección cliente|C.Postal|Poblacion|Provincia|NIF
            '=========================================================================================
            vNombrecliente = ""
            vRazonSocial = ""
            vDireccióncliente = ""
            vCvPostal = ""
            vPoblacion = ""
            vProvincia = ""
            vNIF = ""
            vBanco = ""
            vDireccionBanco = ""
            vIban = ""
            vBic = ""
            vEnti = ""
            vSucu = ""
            vDC = ""
            vNumCuenta = ""

            If vSQLLectura("Cliente") = "99999" Then
                VregCab = lsTablas(Icab).LeerRegistro_GetRow(lsTablas(Icab).Tabla_Parseada, "Factura='" & vSQLLectura("Documento") & "' and  Seriefac='" & vSQLLectura("NUmero_Giro").ToString.Substring(0, 3) & "' and Letra_seriefac='" & vSQLLectura("letraserie") & "' and nfactura='" & vSQLLectura("NUmero_Giro").ToString.Substring(3, 6) & "'")
                If IsNothing(VregCab) = False Then
                    vNombrecliente = VregCab("Nombre")
                    vRazonSocial = VregCab("RazonSocial")
                    vDireccióncliente = VregCab("Direccion")
                    vCvPostal = VregCab("CP")
                    vPoblacion = VregCab("Poblacion")
                    vProvincia = VregCab("Provincia")
                    vNIF = VregCab("NIF")
                End If
            Else
                VregCli = lsTablas(iCli).LeerRegistro_GetRow(lsTablas(iCli).Tabla_Parseada, "Codigo='" & vSQLLectura("Cliente") & "'")
                If IsNothing(VregCli) = False Then
                    vNombrecliente = VregCli("NombreComercial")
                    vRazonSocial = VregCli("RazonSocial")
                    vDireccióncliente = VregCli("Direccion")
                    vCvPostal = VregCli("CP")
                    vPoblacion = VregCli("Poblacion")
                    vProvincia = VregCli("Provincia")
                    vNIF = VregCli("NIF")
                    vBanco = VregCli("Banco").ToString.Trim
                    vDireccionBanco = VregCli("Agencia").ToString.Trim
                    viban = VregCli("IBAN").ToString.Trim
                    vBic = VregCli("BIC").ToString.Trim
                    vEnti = VregCli("Entidad").ToString.Trim
                    vSucu = VregCli("Oficina").ToString.Trim
                    vDC = VregCli("DC").ToString.Trim
                    vNumCuenta = VregCli("NCuenta").ToString.Trim
                End If


                vRegDir = lsTablas(iDir).LeerRegistro_GetRow(lsTablas(iDir).Tabla, "Tipo='R' and codigo='" & vSQLLectura("Cliente") & "'")
                If IsNothing(vRegDir) = False Then
                    vRazonSocial = vRegDir("RazonSocial")
                    vDireccióncliente = vRegDir("Direccion")
                    vCvPostal = vRegDir("CP")
                    vPoblacion = vRegDir("Poblacion")
                    vProvincia = vRegDir("Provincia")
                End If

            End If

            vVariableImpresion = vSQLLectura("Cliente") & "|" & vNombrecliente & "|" & vRazonSocial & "|" & vDireccióncliente & "|" & vCvPostal & "|" & vPoblacion & "|" & vProvincia & "|" & vNIF
            print.ImprimeGrupo("Datos Cliente", vVariableImpresion)

            vCantidadLetra = ""

            '=========================================================================================
            'DATOS DOCUMENTO
            '=========================================================================================
            'Letra|Serie|Nº Giro|Fecha Libramiento|Fecha Vencimiento|Cantidad en letra|Persona o Entidad|Dirección|Iban|Bic|Enti|Sucu|DC|Num. Cuenta|Importe

            vDiaexp = vSQLLectura("Fecha_Expedi").ToString.Substring(6, 2)
            vMesxp = vSQLLectura("Fecha_Expedi").ToString.Substring(4, 2)
            vAnoexp = vSQLLectura("Fecha_Expedi").ToString.Substring(0, 4)

            vTextoExp = vDiaexp & " DE " & MonthName(vMesxp) & " DEL " & vAnoexp


            If vSQLLectura("TipoDoc") = "C" Then
                vTextoVto = " C O N T A D O"
            ElseIf vSQLLectura("TipoDoc") = "R" Then
                vTextoVto = " R E C I B O "
            ElseIf vSQLLectura("TipoDoc") = "G" Then
                vDiaexp = vSQLLectura("Fecha_Vto").ToString.Substring(6, 2)
                vMesxp = vSQLLectura("Fecha_Vto").ToString.Substring(4, 2)
                vAnoexp = vSQLLectura("Fecha_Vto").ToString.Substring(0, 4)

                vTextoVto = vDiaexp & " DE " & MonthName(vMesxp) & " DEL " & vAnoexp

            End If

            vImporecibo = vSQLLectura("Importe")
            If vImporecibo < 0 Then vImporecibo = vImporecibo * -1

            vCantidadLetra = fnImporteLetra(vImporecibo)

            vVariableImpresion = vSQLLectura("LetraSerie") & "|" & vSQLLectura("Numero_Giro").ToString.Substring(0, 3) & "|" & vSQLLectura("Numero_Giro").ToString.Substring(3, 6) & "|" & vTextoExp & "|" & vTextoVto & "|" & vCantidadLetra & "|" & vBanco & "|" & vDireccionBanco & "|" & viban & "|" & vBic & "|" & vEnti & "|" & vSucu & "|" & vDC & "|" & vNumCuenta & "|" & fNcBlancos(vSQLLectura("Importe"), "#,##0.00")
            print.ImprimeGrupo("Datos Documento", vVariableImpresion)
            '=========================================================================================

            '=========================================================================================
            'DETALLE
            '=========================================================================================
            'Nº Factura

            Vfacturas = "Relacción Facturas"

            vSQL1 = "Select * FROM " & lsTablas(iAux2).Tabla_Parseada & "  where NRecibo ='" & vSQLLectura("Numero_Giro") & "'"

            vSQLLectura1 = lsTablas(iAux1).SeleccionarSQLaDataReader(vSQL1)

            Try
                If IsNothing(vSQLLectura1) = False Then
                    Do Until vSQLLectura1.Read = False
                        If Vfacturas <> "" Then
                            print.ImprimeGrupo("Membrete", Vfacturas)
                            Vfacturas = ""
                        End If
                        vVariableImpresion = vSQLLectura1("TipoDoc") & "-" & vSQLLectura1("Serie") & "-" & vSQLLectura1("LetraSerie") & "/" & vSQLLectura1("Numero")
                        print.ImprimeGrupo("Detalle", vVariableImpresion)
                    Loop
                    vSQLLectura1.Close()
                    vSQLLectura1 = Nothing
                End If

            Catch ex As Exception
                sbOnERROR(Name, ex.ToString)
            End Try

            print.Imprimiendo() '-GENERA EL DOCUMENTO
            print.m_PrintDocument.Print()
            print.NuevoDocumento()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub



    Private Sub sbPoneBlancos()


        aAlf(0).Text = vAnoCurso
        aAlf(1).Text = "001"
        aAlf(3).Text = "01"
        aAlf(5).Text = "12"
        aAlf(7).Text = "01"
        aAlf(9).Text = "12"

        aChk(0).Checked = False
        aChk(1).Checked = False
        aChk(2).Checked = False

        aAlf(0).Tag = ""

    End Sub

#End Region

End Class