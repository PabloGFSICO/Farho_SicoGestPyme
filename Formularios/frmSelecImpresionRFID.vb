Public Class frmSelecImpresionRFID



#Region "Definiciones"

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    

    Dim arrImpresoras() As String
    Dim arrArchivosBAT() As String

#End Region



    ' Esta region Se puede omitir si solo se crea un array para cada tipo, ya que se puede coger del formulario
#Region "Configuracion de controles (Obligatorio para hacer array de controles)"

    Private Sub sbConfigurar_ArraysCtrl()
        'aAlfGIna = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Texto.SicoText)("AlfGIna", Me)
        'For Each AlfGIna As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    AddHandler AlfGIna.Enter, AddressOf Me.AlfGIna_Enter
        '    AddHandler AlfGIna.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'aBtnGrid = New SicontrolesWindowsNET.General.ArrayControles(Of SicontrolesWindowsNET.Boton.SicoBoton)("BtnGrid", Me)
        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    AddHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

    Private Sub sbEliminar_Manejadores_Eventos()
        'Aqui se destruyen los eventos definidos en el Configurar_ArrayCtrl()
        'For Each AlfGina As SicontrolesWindowsNET.Texto.SicoText In aAlfGIna
        '    RemoveHandler AlfGina.Enter, AddressOf Me.AlfGIna_Enter
        '    RemoveHandler AlfGina.KeyDown, AddressOf Me.AlfGIna_KeyDown
        'Next

        'For Each BtnGrid As SicontrolesWindowsNET.Boton.SicoBoton In aBtnGrid
        '    RemoveHandler BtnGrid.SICOBoton_OnClick, AddressOf Me.BtnGrid_Click
        'Next
    End Sub

#End Region



#Region "Botones"

    Private Sub Me_aBtn_SICOBoton_OnClick(sender As Object, e As System.EventArgs) Handles Me.aBtn_SICOBoton_OnClick

        vIndice = aBtn.Index(sender)

        Try
            Select Case vIndice
                Case 0 'CANCELAR
                    vTraspasa = ""

                Case 1 'ACEPTAR
                    vConfig.ImpresoraRFID = fnConfigVarias(True, eConfigVariasLocales.ImpresoraRFID, aCbo(0).Text)
                    vTraspasa = arrArchivosBAT(aCbo(0).SelectedIndex)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        Close()

    End Sub

#End Region



#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            Me.Tag = "CERRAR"
            sbEliminar_Manejadores_Eventos()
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
            sbConfigurar_ArraysCtrl()
            '-------------------------------------

            '=============================================
            'LEER IMPRESORAS
            '=============================================
            arrArchivosBAT = fnConfigImpresorasRFID(eConfigImpresorasRFID.ArchivosBAT).Split("|")
            arrImpresoras = fnConfigImpresorasRFID(eConfigImpresorasRFID.Nombres).Split("|")
            For i As Short = 0 To arrImpresoras.Length - 1
                aCbo(0).Items.Add(arrImpresoras(i))
            Next
            If arrImpresoras.Length - 1 > 0 Then aCbo(0).SelectedIndex = 0

            '---- poner por defecto la ultima utilizada -----
            Dim idx As Short = 0
            idx = aCbo(0).FindStringExact(vConfig.ImpresoraRFID)
            If idx >= 0 Then aCbo(0).SelectedIndex = idx
            '------------------------------------------------
            '=============================================

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, ex.ToString)
        End Try

    End Sub

#End Region



    '==================================================================================================================



#Region "Procedimientos"


#End Region



End Class
