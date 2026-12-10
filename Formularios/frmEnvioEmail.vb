Public Class frmEnvioEmail
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"

    Private vIndice As Short
    Dim WithEvents vSicoEMail As New SicoRed.Inet.SicoEmail
    Dim CGridDoc As New SicoClasesNET2013.clsGrid()
    Dim vCNomDoc As Integer = 0 'Nombre Documento
    Dim vCIdDoc As Integer = 1 'Columna Id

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

    Private Sub Me_aAlf_SicoText_Boton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Select Case vIndice
            Case 0 'Buscar Para

        End Select

    End Sub

    Private Sub Me_aAlf_SicoText_OnTextChanged(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnTextChanged

        vIndice = aAlf.Index(sender)

        Try

            Select Case vIndice
                Case 0, 1, 2 'para, cc,cco
                    sbVerificaEmail(aAlf(vIndice), Color.Red, Color.Black)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Alf(" & vIndice & ")_OnTextChanged=" & aAlf(vIndice).Text & "]")
        End Try

    End Sub

#End Region

#Region "Lista"

    Private Sub List1_Click(sender As Object, e As EventArgs) Handles List1.Click

        Try

            If aAlf(0).Text = "" Then
                aAlf(0).Text = List1.Text
                Exit Sub
            End If

            If aAlf(1).Text = "" Then
                aAlf(1).Text = List1.Text
            Else
                aAlf(1).Text = aAlf(1).Text & ";" & List1.Text
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[aAlf(0).text=" & aAlf(0).Text & "][aAlf(1).text=" & aAlf(1).Text & "][List1.text=" & List1.Text & "]")
        End Try

    End Sub

#End Region

#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Try

            Select Case vIndice
                Case 0 'Enviar e-mail
                    sbVerificaEmail(aAlf(0), Color.Red, Color.Black)

                    If aAlf(0).Text = "" Then
                        MsgBox("Introducir destinatario.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(0).ForeColorTexto = Color.Red Then
                        MsgBox("E-mail introducido en 'Para' no es valido.", MsgBoxStyle.Exclamation)
                        aAlf(0).Focus()
                        Exit Sub
                    End If

                    If aAlf(1).ForeColorTexto = Color.Red Then
                        MsgBox("E-mail introducido en 'C.C.' no es valido.", MsgBoxStyle.Exclamation)
                        aAlf(1).Focus()
                        Exit Sub
                    End If

                    If aAlf(2).ForeColorTexto = Color.Red Then
                        MsgBox("E-mail introducido en 'C.C.O.' no es valido.", MsgBoxStyle.Exclamation)
                        aAlf(2).Focus()
                        Exit Sub
                    End If

                    With vSicoEMail
                        .ServidorSMTP = vCorreo.ServidorSMTP
                        .SSL = vCorreo.ConexionSSL
                        .PuertoSMTP = SDbl(vCorreo.PuertoSMTP)
                        .Usuario = vCorreo.UsuarioCorreo
                        .Codigo = vCorreo.ClaveCorreo
                        .De = vCorreo.Email
                        .Para = aAlf(0).Text
                        .CC = aAlf(1).Text
                        .CCO = aAlf(2).Text                        
                        .TituloCorreo = aAlf(3).Text
                        .CuerpoCorreo = aMul(0).Text
                        .CuerpoCorreoHTML = aMul(0).Text.Replace(ControlChars.CrLf, "<BR>")

                        Try

                            If pnAdjuntar.Text <> "" Then .Adjuntos = vArchivosTenmporales & "\" & pnAdjuntar.Text
                            ' Compruebo si tiene algo mas que adjuntar
                            For i As Integer = 1 To GridDocAsociados.Rows - 1
                                If .Adjuntos <> "" Then
                                    .Adjuntos = .Adjuntos & ";" & GridDocAsociados(i, vCIdDoc)
                                Else
                                    .Adjuntos = GridDocAsociados(i, vCIdDoc)
                                End If
                            Next

                        Catch ex As Exception
                            sbOnERROR(Name, ex.ToString, "[vOP=1]")
                        End Try

                        .ContentType = ""
                        .ConfirmacionLectura = vCorreo.Acuserecibo
                        .EnviarCorreo()
                    End With

                    Me.Close()



                Case 1 ' Fin                
                    vTraspasa = ""
                    Me.Close()
            End Select

        Catch ex As Exception
            vTraspasa = ""
            sbOnERROR(Name, ex.ToString, "[vSicoEmail.RutaError=" & vSicoEMail.RutaError & "][vSicoEmail.Status=" & vSicoEMail.Status & "]")
        End Try

    End Sub

#End Region

#Region "Envio Email"

    Private Sub vSicoEMail_SendFail(Mensaje As String) Handles vSicoEMail.SendFail

        sbGrabarSicoLog(Name, "Fallo al enviar e-mail.", "[Mensaje=" & Mensaje & "]")
        MsgBox(Mensaje, vbCritical, "Fallo de envio")

    End Sub

    Private Sub vSicoEMail_SendSuccesfull(Mensaje As String) Handles vSicoEMail.SendSuccesfull

        '---- guardar datos para guardar el envio -------
        With vRegInternet
            .Para = aAlf(0).Text
            .CC = aAlf(1).Text
            .CCO = aAlf(2).Text
        End With
        '------------------------------------------------

        vTraspasa = "OK"
        MsgBox("Email enviado correctamente.", vbInformation)        

    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try

            vSicoEMail = Nothing
            sbEliminar_Manejadores_Eventos()
            sbCerrarTablas(Me)

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

        '=========================================================================================== 'D1-181
        'ELIMINAR ARCHIVOS TEMPORALES
        '===========================================================================================
        Try

            If pnAdjuntar.Text <> "" Then
                IO.File.Delete(vArchivosTenmporales & "\" & pnAdjuntar.Text)
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Eliminando archivo temporal][Archivo:" & vArchivosTenmporales & "\" & pnAdjuntar.Text & "] - " & ex.ToString)
        End Try
        '===========================================================================================

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ------------------
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------------------------------------

            sbConfiguraTitulosGrid()

            If fnAbrirTablas() = False Then vSalir = True

            With vRegInternet
                'aAlf(0).Text = .Para
                'aAlf(1).Text = .CC
                'aAlf(2).Text = .CCO
                aAlf(3).Text = .Asunto
                pnAdjuntar.Text = .Adjuntar
                aMul(0).Text = .Mensaje
            End With

            List1.Items.Clear()

            If vEnvioEmail = "C" Then
                If vEmailCliente.Trim <> "" Then
                    'List1.Items.Add(vEmailCliente)
                    aAlf(0).Text = vEmailCliente
                End If

                '---- LEER EMAILS DE CONTACTOS -------------------
                '(Se ponen en CC)
                Dim vSQL As SqlClient.SqlDataReader
                Try
                    vSQL = lsTablas(iCCli).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iCCli).Tabla_Parseada & " where  Cliente='" & VCodigoEmail & "' and Email <> '' ORDER BY Nombre")
                    If IsNothing(vSQL) = False Then
                        Do Until vSQL.Read = False
                            If vSQL("Ftra_Email") = True Then
                                If aAlf(1).Text <> "" Then aAlf(1).Text = aAlf(1).Text & ";"
                                aAlf(1).Text = aAlf(1).Text & vSQL("Email")
                            Else
                                List1.Items.Add(vSQL("Email"))
                            End If
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

                If IsNothing(vSQL) = False Then
                    If vSQL.IsClosed = False Then vSQL.Close()
                    vSQL = Nothing
                End If
                '--------------------------------------------------
            Else
                If vEmailProveedor.Trim <> "" Then
                    'List1.Items.Add(vEmailProveedor)
                    aAlf(0).Text = vEmailProveedor
                End If

                '---- LEER EMAILS DE CONTACTOS -------------------
                '(Se ponen en CC)
                Dim vSQL As SqlClient.SqlDataReader
                Try
                    vSQL = lsTablas(iCPro).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iCPro).Tabla_Parseada & " where Proveedor='" & VCodigoEmail & "' and Email <> '' ORDER BY Nombre")
                    If IsNothing(vSQL) = False Then
                        Do Until vSQL.Read = False
                            If vSQL("Ftra_Email") = True Then
                                If aAlf(1).Text <> "" Then aAlf(1).Text = aAlf(1).Text & ";"
                                aAlf(1).Text = aAlf(1).Text & vSQL("Email")
                            Else
                                List1.Items.Add(vSQL("Email"))
                            End If
                        Loop
                    End If
                Catch ex As Exception
                    sbOnERROR(Name, ex.ToString)
                End Try

                If IsNothing(vSQL) = False Then
                    If vSQL.IsClosed = False Then vSQL.Close()
                    vSQL = Nothing
                End If
                '--------------------------------------------------
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Form_Load]")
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

    '=========================================================================================================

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


#End Region
    Private Sub sbConfiguraTitulosGrid()
        Dim vAncho As Integer = 0

        Try
            sbInicializacionGrid(CGridDoc)
            CGridDoc.FormatoGrid = SicoClasesNET2013.clsGrid.TipoGrid.ConsultaPorPantalla
            CGridDoc.ConfigurarColumnaFija = SicoClasesNET2013.clsGrid.ColumnaFija.SinColumna
            CGridDoc.ColorLineaImpar = Color.White
            CGridDoc.ColorLineaPar = Color.White
            CGridDoc.Tabla = GridDocAsociados
            CGridDoc.Forma = Me

            CGridDoc.NumLineas = 3



            ' Titulos: Cabeceras de la Grid            
            CGridDoc.Titulos = "Nombre Archivo|Id"

            ' NumCar: Longitud en caracteres de cada columna. Se usa junto con
            ' Decimales. Si el Número de Caracteres es menor que la cabecera,
            ' se ajusta a la cabecera
            ' Cuando es Cliente y una las Referencias
            '                    0 
            CGridDoc.NumCar = "100"

            ' Decimales: Número de decimales de los TextBox numéricos. Se cogen de dos
            ' en dos y en el tipo Alfanumérico se suman los decimales al número de
            ' caracteres para dar el MaxCharacters de la TexBox
            ' Cuando es Cliente y una las Referencias
            '                      0
            CGridDoc.Decimales = "00"

            ' Alinear y AlinearCab son para justificar las columnas y cabeceras
            ' Alinear justifica también los TextBox
            ' 0 Izquierda
            ' 1 Derecha
            ' 2 Centro........ el 1 y el 2 cambian en los text automaticamente
            ' Cuando es Cliente y una las Referencias
            '                   0
            CGridDoc.Alinear = "0"
            CGridDoc.AlinearCab = "2"

            ' Tipo de Campo
            '   -A: Alfanumérico
            '   -T: Texto Numérico
            '   -L: Texto Alfabético
            '   -N: Numérico
            '   -F: Fecha
            '   -S: S/N
            '                     0
            CGridDoc.TipoCampo = "A"

            '   Número de columnas de la Grid. Va desde 0 hasta McCCom - 1
            CGridDoc.NumCol = 2

            CGridDoc.ColInvisible = 1

            CGridDoc.Config_Grid()


            GridDocAsociados.Rows = 1
            GridDocAsociados.BackColor = Color.White
            GridDocAsociados.ExtendLastCol = False
            '-----------------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#Region "Botones"

    Private Sub Botones_aBtn_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'seleccionar nuevo documento
                    '==============================================================================
                    'SELECCIONAR ARCHIVO
                    '==============================================================================
                    Dim vRutaArchivo As String = sbDialogoSeleccionaAbrir("Seleccione Documento a Adjuntar", "|*.*", vDirectorio) 'ruta completa del archivo seleccionado
                    Dim vNombreArchivo As String = ""

                    If vRutaArchivo = "" Then Exit Sub
                    vNombreArchivo = vRutaArchivo.Substring(vRutaArchivo.LastIndexOf("\") + 1) 'nombre del archivo seleccionado
                    '==============================================================================
                    GridDocAsociados.AddItem(vNombreArchivo & vbTab & vRutaArchivo)

                Case 1 'eliminar documento asociado
                    If GridDocAsociados.Row > 0 Then GridDocAsociados.RemoveItem(GridDocAsociados.Row)

                Case 2 'ver documento
                    If GridDocAsociados.Row > 0 Then sbVerDocumento()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbVerDocumento()

        Try

            If GridDocAsociados(GridDocAsociados.Row, vCIdDoc) = "" Then Exit Sub

            Dim Proceso As New System.Diagnostics.Process

            Proceso.StartInfo.FileName = GridDocAsociados(GridDocAsociados.Row, vCIdDoc)
            Proceso.Start()

            Proceso.Dispose()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

End Class