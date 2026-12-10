Public Class frmNotas
    ' Para usar el sicoform hay que entrar en el codigo del designer del formulario y cambiar
    ' Inherits System.Windows.Forms.Form
    ' por
    ' Inherits SicontrolesWindowsNET.Forms.SICOForm

#Region "Declaraciones"
    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************
    Private vIndice As Short
    'Dim aAlfG As SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)
    '************************************************    

    Dim vCadenaImpresion As String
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



#Region "Botonera"

    Private Sub oBotonera_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBotonera.SICOBoton_OnClick

        vIndice = oBotonera.SelectedIndex

        Try
            Select Case vIndice
                Case 0 'imprimir
                    Dim frm As New SicoLstNet2013.frmDialogoImpresion()
                    Dim vImp As String

                    frm.SeleccionarImpresoraPredefinida = False

                    If frm.ShowDialog() = Windows.Forms.DialogResult.Yes Then
                        vImp = frm.ImpresoraSeleccionada

                        If vImp.Trim = "" Then
                            vImp = vImpresoraPorDefecto
                        End If

                        vCadenaImpresion = Me.Text & vbCrLf & StrDup(120, "-")
                        vCadenaImpresion = vCadenaImpresion & vbCrLf & vbCrLf & fnPartirTexto()

                        PrintDoc.PrinterSettings.PrinterName = vImp
                        PrintDoc.Print()
                    End If



                Case 1  'Grabar
                    vTraspasa = AlfNotas.Text
                    Me.Close()



                Case 2 'Borrar
                    vRespuesta = MsgBox("Confirme la eliminación del Registro", 36, "Control de Bajas")
                    If vRespuesta <> 6 Then AlfNotas.Focus() : Exit Sub
                    AlfNotas.Text = ""
                    vTraspasa = ""

                    Me.Close()



                Case 3 'Fin
                    vTraspasa = vTraspasa
                    Me.Close()
            End Select
        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '---- Hacemos que se usen los arrays de controles ----
            Me.UsarArrysControles = True
            Me.InicializarArraysControles()
            sbConfigurar_ArraysCtrl()
            '-----------------------------------------------------

            CentraForm()

            Me.Text = "Notas: " & vClavePasa & " - " & vNombrePasa
            AlfNotas.Text = vTraspasa

        Catch ex As Exception
           sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        sbEliminar_Manejadores_Eventos()
    End Sub

#End Region



#Region "Printer"

    Private Sub PrintDoc_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDoc.PrintPage
        e.Graphics.DrawString(vCadenaImpresion, AlfNotas.Font, Brushes.Black, 150, 150)
    End Sub

#End Region



    '================================================================================================



#Region "Funciones"

    Private Function fnPartirTexto() As String
        Dim vLongitud As Integer = 70
        Dim vTexto As String = ""
        Dim vPalabras() As String
        Dim vTextoAux As String = ""

        For Each linea As String In AlfNotas.Lines
            If linea.Length > vLongitud Then
                vPalabras = Split(linea.ToString)
                vTextoAux = ""
                For i As Integer = 0 To vPalabras.Length - 1
                    If Len(vTextoAux & vPalabras(i)) > vLongitud Then
                        vTexto = vTexto & vTextoAux & vbCrLf
                        vTextoAux = vPalabras(i)
                    Else
                        vTextoAux = vTextoAux & vPalabras(i) & " "
                    End If
                Next i
                vTexto = vTexto & vTextoAux & vbCrLf
            Else
                vTexto = vTexto & linea.ToString & vbCrLf
            End If
        Next

        fnPartirTexto = vTexto

    End Function

#End Region



#Region "Procedimientos"


#End Region


End Class