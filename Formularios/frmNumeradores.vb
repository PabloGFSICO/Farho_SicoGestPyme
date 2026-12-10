Public Class frmNumeradores

#Region "Definiciones"
    '---- control accesos ---------
    Dim vNMenu As Short = 10
    Dim vAMenu As Short = 2
    'Dim peF2 As ePermisosEspeciales
    'Dim peF3 As ePermisosEspeciales
    'Dim peF5 As ePermisosEspeciales
    '------------------------------

    '************************************************ 
    '* Declaracion de los arrays para los controles *
    '************************************************    
    Dim vIndice As Short
    '************************************************    

    Dim vIdDoc As Integer = 0   'id del registro de Numeradores Sin Año
    Dim vIdDocE As Integer = 0 'id del registro de Numeradores con Año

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

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter

        Try
            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'serie                
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        Try

            vIndice = aAlf.Index(sender)

            If vIndice <> 1 Then '1=serie
                aAlf(vIndice).Text = aAlf(vIndice).Text.PadLeft(aAlf(vIndice).MaxLength, "0")
            End If

            Select Case vIndice
                Case 0 'serie                  
                    sbLeer()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.Message)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)
        If fnCamposObligatoriosOK(Me, aAlf(vIndice).hWnd, aAlf(vIndice).TabIndex) = False Then Exit Sub

    End Sub

#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'GUARDAR                   
                    sbGrabar()

                Case 1 'BORRAR
                    sbBorrar()

                Case 2 'SALIR                                                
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
            lsTablas(iNDocE).DesBloquearRegistro()
            lsTablas(iNDoc).DesBloquearRegistro()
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

            If fnAbrirTablas() = False Then vSalir = True

            '---- Cargo los Almacenes ------------------------
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("")
            If lsTablas(iAlm).TotalRecords > 0 Then
                lsTablas(iAlm).MoveFrist()
                Do Until lsTablas(iAlm).Status = 9
                    aCbo(0).Items.Add(lsTablas(iAlm).Fila("Codigo") & "-" & lsTablas(iAlm).Fila("Nombre"))
                    lsTablas(iAlm).MoveNext()
                Loop
            End If

            If aCbo(0).Items.Count > 0 Then aCbo(0).SelectedIndex = 0
            '----------------------------------------------------

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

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

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, vNMenu, vAMenu) = False Then
                aAlf(2).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel + MsgBoxStyle.DefaultButton2, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(2).Focus()
                Exit Sub
            End If



            '==========================================================================================================
            'ELIMINAR NUMERADORES CON AÑO
            '==========================================================================================================
            If lsTablas(iNDocE).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iNDocE).Tabla_Parseada & " WHERE SERIE='" & aAlf(0).Text & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iNDocE).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "]")
            Else
                MsgBox(lsTablas(iNDocE).ErrorDesc, MsgBoxStyle.Critical)
            End If
            '==========================================================================================================



            '==========================================================================================================
            'ELIMINAR NUMERADORES SIN AÑO
            '==========================================================================================================
            If lsTablas(iNDoc).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iNDoc).Tabla_Parseada & " WHERE SERIE='" & aAlf(0).Text & "'") = True Then
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iNDoc).Tabla & " eliminado.", vCodOper, "[Serie=" & aAlf(0).Text & "]")
            Else
                MsgBox(lsTablas(iNDoc).ErrorDesc, MsgBoxStyle.Critical)
            End If
            '==========================================================================================================



            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()
        Dim vExiste As Boolean = False

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, vNMenu, vAMenu) = False Then
                aAlf(2).Focus()
                Exit Sub
            End If


            '=====================================================================================
            'NUMERADORES CON AÑO
            '=====================================================================================
            vExiste = False
            If lsTablas(iNDocE).GetEqual("SERIE='" & aAlf(0).Text & "'") = False Then
                lsTablas(iNDocE).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iNDocE).Fila("Serie") = aAlf(0).Text
            lsTablas(iNDocE).Fila("Letra") = aAlf(1).Text
            lsTablas(iNDocE).Fila("UltNumPPro") = aAlf(2).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumPProIni") = aChk(0).Checked
            lsTablas(iNDocE).Fila("UltNumB") = aAlf(3).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumBIni") = aChk(2).Checked
            lsTablas(iNDocE).Fila("UltNumC") = aAlf(4).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumCIni") = aChk(3).Checked
            lsTablas(iNDocE).Fila("UltNumS") = aAlf(14).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumSIni") = aChk(13).Checked
            lsTablas(iNDocE).Fila("UltNumA") = aAlf(5).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumAIni") = aChk(4).Checked
            lsTablas(iNDocE).Fila("UltNumF") = aAlf(6).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumFIni") = aChk(5).Checked
            lsTablas(iNDocE).Fila("UltNumFGir") = aAlf(7).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumFGirIni") = aChk(6).Checked
            lsTablas(iNDocE).Fila("UltNumD") = aAlf(8).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumDIni") = aChk(7).Checked
            lsTablas(iNDocE).Fila("UltNumDGir") = aAlf(9).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumDGirIni") = aChk(8).Checked
            lsTablas(iNDocE).Fila("UltNumT") = aAlf(10).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumTIni") = aChk(9).Checked
            lsTablas(iNDocE).Fila("UltNumR") = aAlf(11).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumRIni") = aChk(10).Checked
            lsTablas(iNDocE).Fila("UltNumPCli") = aAlf(12).Text.PadLeft(6, "0")
            lsTablas(iNDocE).Fila("NumPCliIni") = aChk(1).Checked
            lsTablas(iNDocE).Fila("NOFacturarAlbaranes") = aChk(12).Checked
            If aCbo(0).Text = "" Then
                lsTablas(iNDocE).Fila("AlmacenDeposito") = ""
            Else
                lsTablas(iNDocE).Fila("AlmacenDeposito") = aCbo(0).Text.Substring(0, 2)
            End If

            If vExiste = False Then
                lsTablas(iNDocE).Insert()
            Else
                lsTablas(iNDocE).Update()
            End If

            If lsTablas(iNDocE).Status <> 0 Then
                sbERRORES(lsTablas(iNDocE), Name, "[Numeradores con año]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Grabación Numeradores con año", vCodOper, "[Serie=" & aAlf(0).Text & "][Ped.Proveedor=" & aAlf(2).Text & "][A=" & aAlf(4).Text & "][B=" & aAlf(5).Text & "][C=" & aAlf(6).Text & "][D=" & aAlf(7).Text & "][F=" & aAlf(8).Text & "][R=" & aAlf(9).Text & "][T=" & aAlf(10).Text & "]")
            End If
            '=====================================================================================



            '=====================================================================================
            'NUMERADORES SIN AÑO
            '=====================================================================================
            vExiste = False
            If lsTablas(iNDoc).GetEqual("SERIE='" & aAlf(0).Text & "'") = False Then
                lsTablas(iNDoc).AddNew()
            Else
                vExiste = True
            End If

            lsTablas(iNDoc).Fila("Serie") = aAlf(0).Text
            lsTablas(iNDoc).Fila("Letra") = aAlf(1).Text
            lsTablas(iNDoc).Fila("UltNumOferta") = aAlf(13).Text.PadLeft(6, "0")
            lsTablas(iNDoc).Fila("NumOfertaIni") = aChk(11).Checked

            If vExiste = False Then
                lsTablas(iNDoc).Insert()
            Else
                lsTablas(iNDoc).Update()
            End If

            If lsTablas(iNDoc).Status <> 0 Then
                sbERRORES(lsTablas(iNDoc), Name, "[Numeradores sin año]", , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            Else
                sbGrabarAccionUsuario(Name, "Grabación Numeradores sin año", vCodOper, "[Serie=" & aAlf(0).Text & "][UltNumOferta=" & aAlf(13).Text & "]")
            End If
            '=====================================================================================

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

        lsTablas(iNDocE).DesBloquearRegistro()
        lsTablas(iNDoc).DesBloquearRegistro()

    End Sub

    Private Sub sbLeer()

        '============================================================================================
        'LEER NUMERADORES CON AÑO
        '============================================================================================
        Try

            If lsTablas(iNDocE).GetEqual("serie='" & aAlf(0).Text & "'") = True Then
                If fnControlBloqueos(iNDocE, "") = True Then Exit Sub
                aAlf(0).Tag = lsTablas(iNDocE).Fila("id").ToString
                aAlf(0).Text = lsTablas(iNDocE).Fila("Serie").ToString
                aAlf(1).Text = lsTablas(iNDocE).Fila("Letra").ToString
                aAlf(2).Text = lsTablas(iNDocE).Fila("UltNumPPro").ToString
                aChk(0).Checked = lsTablas(iNDocE).Fila("NumPProIni")
                aAlf(3).Text = lsTablas(iNDocE).Fila("UltNumB").ToString
                aChk(2).Checked = lsTablas(iNDocE).Fila("NumBIni")
                aAlf(4).Text = lsTablas(iNDocE).Fila("UltNumC").ToString
                aChk(3).Checked = lsTablas(iNDocE).Fila("NumCIni")
                aAlf(14).Text = lsTablas(iNDocE).Fila("UltNumS").ToString
                aChk(13).Checked = lsTablas(iNDocE).Fila("NumSIni")
                aAlf(5).Text = lsTablas(iNDocE).Fila("UltNumA").ToString
                aChk(4).Checked = lsTablas(iNDocE).Fila("NumAIni")
                aAlf(6).Text = lsTablas(iNDocE).Fila("UltNumF").ToString
                aChk(5).Checked = lsTablas(iNDocE).Fila("NumFIni")
                aAlf(7).Text = lsTablas(iNDocE).Fila("UltNumFGir").ToString
                aChk(6).Checked = lsTablas(iNDocE).Fila("NumFGirIni")
                aAlf(8).Text = lsTablas(iNDocE).Fila("UltNumD").ToString
                aChk(7).Checked = lsTablas(iNDocE).Fila("NumDIni")
                aAlf(9).Text = lsTablas(iNDocE).Fila("UltNumDGir").ToString
                aChk(8).Checked = lsTablas(iNDocE).Fila("NumDGirIni")
                aAlf(10).Text = lsTablas(iNDocE).Fila("UltNumT").ToString
                aChk(9).Checked = lsTablas(iNDocE).Fila("NumTIni")
                aAlf(11).Text = lsTablas(iNDocE).Fila("UltNumR").ToString
                aChk(10).Checked = lsTablas(iNDocE).Fila("NumRIni")
                aAlf(12).Text = lsTablas(iNDocE).Fila("UltNumPCli").ToString
                aChk(1).Checked = lsTablas(iNDocE).Fila("NumPCliIni")
                aChk(12).Checked = lsTablas(iNDocE).Fila("NOFacturarAlbaranes")
                Dim vIdx As Short = 0
                vIdx = aCbo(0).FindString(lsTablas(iNDocE).Fila("AlmacenDeposito") & "-")
                aCbo(0).SelectedIndex = IIf(vIdx < 0, 0, vIdx)
            Else
                If lsTablas(iNDocE).Status <> 0 And lsTablas(iNDocE).Status <> 4 Then
                    sbERRORES(lsTablas(iNDocE), Name, "[Numeradores con año][serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Numeradores con año] - " & ex.ToString)
        End Try
        '============================================================================================



        '============================================================================================
        'LEER NUMERADORES SIN AÑO
        '============================================================================================
        Try

            If lsTablas(iNDoc).GetEqual("serie='" & aAlf(0).Text & "'") = True Then
                If fnControlBloqueos(iNDoc, "") = True Then Exit Sub

                aAlf(13).Text = lsTablas(iNDoc).Fila("UltNumOferta").ToString
                aChk(11).Checked = lsTablas(iNDoc).Fila("NumOfertaIni")

            Else
                If lsTablas(iNDoc).Status <> 0 And lsTablas(iNDoc).Status <> 4 Then
                    sbERRORES(lsTablas(iNDoc), Name, "[Numeradores sin año][serie=" & aAlf(0).Text & "]", False, New StackTrace(True).GetFrames(0).GetFileLineNumber)
                End If
            End If

        Catch ex As Exception
            sbOnERROR(Name, ex.Message, "[Numeradores sin año] - " & ex.ToString)
        End Try
        '============================================================================================

    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iNDocE).DesBloquearRegistro()
            lsTablas(iNDoc).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        

            aCbo(0).SelectedIndex = 0

            aAlf(0).Tag = ""
            aAlf(0).Text = fnProximoCodigo(lsTablas(iNDocE), "Serie").ToString.PadLeft(aAlf(0).MaxLength, "0")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

#End Region

End Class
