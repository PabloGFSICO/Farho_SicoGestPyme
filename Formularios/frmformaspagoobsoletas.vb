Public Class frmformaspagoobsoletas


#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    Dim Mete As Boolean
    Dim Contador As Double, NumeroRegistros As Double
    Dim Posi As Integer

    '************************************************   
    Dim vCancela_Impresion As Boolean
    Dim vSQLCadena As String
    Dim vCadenaSQL As String
    Dim Vsql As String

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()


    End Sub

#End Region




#Region "Eventos Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 3 'GUARDAR                                       
                    Busca_Formas_Pago()
                    Exit Select
                Case 2 'SALIR                                
                    Close()
                    Exit Select
            End Select


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)

        End Try


    End Sub

#End Region



#Region "Eventos del Formulario"


    Private Sub me_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated

    End Sub

    Private Sub me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()

            '---- CERRAR TABLAS ----------------------
            sbCerrarTablas(Me)
            '-----------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
    End Sub

    Private Sub me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            vSalir = False

            '---- Hacemos utilizar los Arrays ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-------------------------------------
            Total.Text = ""
            If fnAbrirTablas() = False Then vSalir = True

            sbInicializacionListado(LP)
            LP.MuestraCero = False


        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
        If vSalir = True Then
            vSalir = False
            Me.Close()
        End If

    End Sub

#End Region




    Public Sub New()

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Sub Busca_Formas_Pago()
        LIst1.Items.Clear()
        Application.DoEvents()

        Contador = 0

        Cursor = Cursors.WaitCursor

        oBar.Enabled = False

        fnAbreTablaAux(iAux1, iFPa, Me.Name)

        vCadenaSQL = "SELECT * FROM " & lsTablas(iAux1).Tabla_Parseada & " order by Codigo"

        Total.Text = lsTablas(iFPa).RecordCount

        PGB.Minimum = 0 : PGB.Maximum = 100 : Contador = 0
        NumeroRegistros = SDbl(Total.Text)


        lsTablas(iAux1).Lector_Cargar(vCadenaSQL)


        Try
            If IsNothing(lsTablas(iAux1).Lector) = False Then
                Do Until lsTablas(iAux1).Lector.Read = False
                    Contador = Contador + 1
                    If Contador <= NumeroRegistros Then PGB.Value = Int(Contador * 100 / NumeroRegistros)
                    Application.DoEvents()
                    Busca_Fpago(lsTablas(iAux1).Lector("Codigo"), lsTablas(iAux1).Lector("Nombre"))
                Loop
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux1).Lector_Cerrar()

        If LIst1.Items.Count > 0 Then LIst1.SelectedIndex = 0

        Total.Text = ""
        PGB.Value = 0
        Application.DoEvents()
        Cursor = Cursors.Default
        oBar.Enabled = True

    End Sub

    Sub Busca_Fpago(ByVal vCod As String, ByVal VDescri As String)
        Dim vFpago As Integer = 0

        Cursor = Cursors.WaitCursor

        fnAbreTablaAux(iAux2, iCli, Me.Name)


        Vsql = "SELECT * FROM " & lsTablas(iAux2).Tabla_Parseada & "  WHERE FormaPago='" & vCod & "'"


        Application.DoEvents()

        lsTablas(iAux2).Lector_Cargar(Vsql)

        Try
            If IsNothing(lsTablas(iAux2).Lector) = False Then
                Do Until lsTablas(iAux2).Lector.Read = False
                    vFpago = 1
                    Exit Do
                Loop
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iAux2).Lector_Cerrar()


        If vFpago = 0 Then
            LIst1.Items.Add(vCod & " - " & VDescri)
        End If

    End Sub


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
    Private Sub me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick
        vIndice = aBtn.Index(sender)

        Select Case vIndice
            Case 0
                For i = 0 To LIst1.Items.Count - 1
                    LIst1.SetItemChecked(i, True)
                Next
                If LIst1.Items.Count > 0 Then LIst1.SelectedIndex = 0
            Case 1
                For i = 0 To LIst1.Items.Count - 1
                    LIst1.SetItemChecked(i, False)
                Next
                If LIst1.Items.Count > 0 Then LIst1.SelectedIndex = 0
            Case 2
                Borra_Clientes()
                LIst1.Items.Clear()
            Case 3
                Lectura()
        End Select

    End Sub

#Region "LP"

    Private Sub LP_FinalListado() Handles LP.FinalListado
    End Sub

    Private Sub LP_ListadoCancelado() Handles LP.ListadoCancelado
        vCancela_Impresion = True
    End Sub
    Private Sub LP_SeleccionarImpresora(ByVal DestinoListado As String) Handles LP.SeleccionarImpresora

        If String.IsNullOrEmpty(DestinoListado) Then
            If fnDialogoSeleccionaImpresora(10, 13) = True Then
                LP.Impresora = vIMPRESORA_Seleccionada
            End If
        Else
            vCancela_Impresion = True
        End If

    End Sub



#End Region

#Region "Impresión"

    Private Sub sbCabecera()

        Application.DoEvents()

        Try
            If vConfig.LogoInformes <> "" Then
                If IO.File.Exists(vDirectorio & "\Imagenes\" & vConfig.LogoInformes) = True Then
                    LP.BmpMembrete = Image.FromFile(vDirectorio & "\Imagenes\" & vConfig.LogoInformes)
                Else
                    LP.BmpMembrete = Nothing
                End If
            End If

            LP.MargenIzdo = vMargenIzquierdo
            LP.NumeroCabeceras = 1
            LP.MaximoNumeroColumnas = 3
            LP.Columnas(0) = 3


            '---- Cargo los textos ----------------------------
            LP.Col(0, 0).Cabecera = "Código"
            LP.Col(0, 0).Caracteres = 5

            LP.Col(1, 0).Cabecera = "Descripción"
            LP.Col(1, 0).Caracteres = 60



            '---- Establecer tipo de letra a cada columna de Detalle ----
            'For i As Integer = 0 To LP.Columnas(0) - 1
            '    LP.Col(i, 0).FuenteCabecera = New Font(LP.FuentePantalla.Name, LP.FuentePantalla.Size, FontStyle.Bold)
            'Next i


            '------------------------------------------------------------

            LP.Titulo = "Informe Formas de Pago sin Asignar"

            LP.ImprimeCabecera(0)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbDetalle(ByVal Cta As String)

        Try
            Application.DoEvents()


            If LP.HojasTotales = 0 Then sbCabecera()
            Posi = InStr(Cta, " - ")
            If Posi = 0 Then Exit Sub

            LP.Col(0, 0).Detalle = fnLeft(Cta, Posi - 1)
            LP.Col(1, 0).Detalle = Mid(Cta, Posi + 1)

            LP.ImprimeDetalle(0)



        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try



    End Sub

    Private Sub Lectura()
        Dim L1 As String = ""

        Try


            vCancela_Impresion = False

            LP.CancelaListado = False
            LP.Apaisado = False
            LP.Pantalla = False

            LP.IniciarListado()

            If vCancela_Impresion = True Then
                LP.FinListado()
                Exit Sub
            End If




            For k As Integer = 0 To LIst1.Items.Count - 1

                If vCancela_Impresion = True Then Exit For

                sbDetalle(LIst1.Items(k).ToString)

            Next k

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


        LP.FinListado()


    End Sub

#End Region

#Region "Borra Clientes"

    Sub Borra_Clientes()



        Posi = 0

        For i = 0 To LIst1.Items.Count - 1
            If LIst1.GetItemChecked(i) = True Then
                Application.DoEvents()
                lsTablas(iFPa).GetEqual("Codigo='" & LIst1.Items(i).ToString.Substring(0, 2) & "'")
                If lsTablas(iFPa).Status = 0 Then
                    lsTablas(iFPa).Delete()
                    If lsTablas(iFPa).Status <> 0 Then
                        sbERRORES(lsTablas(iFPa), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    End If
                End If
            End If
        Next i



    End Sub

#End Region

End Class
