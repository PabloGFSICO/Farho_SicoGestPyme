Public Class frmFACE

#Region "Definiciones"

    Dim PrimeraVez As Boolean

    '================================================
    'Declaracion de los arrays para los controles 
    '================================================
    Dim vIndice As Short
#End Region

#Region "Alf"

    Private Sub me_aAlf_SicoText_Enter(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_Enter
        vIndice = aAlf.Index(sender)
        aAlf(vIndice).SelectionStart_Texto = 0

        Try

            Select Case vIndice
                Case 0 'codigo                                        
                    If Me.Tag = "CERRAR" Then Exit Sub
                    aAlf(vIndice).Tag = ""
                    sbPoneBlancos(True)

            End Select
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub me_aAlf_SicoText_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.aAlf_SicoText_KeyDown

        Try
            Select Case e.KeyCode
                Case Keys.PageUp
                    sbAnterior()



                Case Keys.PageDown
                    sbSiguiente()



                Case Keys.F3 'Listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iCli, "Clientes")
                    Cursor = Cursors.Default



                Case Keys.F5 'Busqueda selectiva
                    sbBusquedaSelectiva()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_aAlf_SicoText_OnLostFocus(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnLostFocus

        If Me.Tag = "CERRAR" Then Exit Sub 'Porque si se cierra el formulario en la X vuelve a pasar por aquí

        Try
            vIndice = aAlf.Index(sender)

            Select Case vIndice
                Case 0 'CODIGO
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    If aAlf(vIndice).Text = "" Then aAlf(vIndice).Focus() : Exit Sub

                    If lsTablas(iFace).GetEqual("Unidad_Tramitacion='" & aAlf(vIndice).Text & "'") = True Then
                        sbLeer()
                    Else
                        If lsTablas(iFACE).Status <> 0 And lsTablas(iFACE).Status <> 4 Then
                            sbERRORES(lsTablas(iFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                            Exit Sub
                        End If

                        aAlf(0).Tag = "NO"
                    End If

                Case 8, 25, 45
                    If aAlf(vIndice).FocoSiguiente <> aAlf(vIndice + 1).hWnd Then Exit Sub
                    aAlf(vIndice + 1).Text = FnProvincia(fnLeft(aAlf(vIndice).Text, 2))

            End Select

            'If fnComprobarDatosAlf(Me, aAlf(vIndice)) = False Then Exit Sub

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub me_aAlf_Boton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.aAlf_SicoText_Boton_OnClick

        vIndice = aAlf.Index(sender)

        Try
            Select Case vIndice
                Case 0 'codigo
                    vIdxTablaBusca = iFACE

                    Application.DoEvents()

                    Cursor = Cursors.WaitCursor
                    AbreForm(frmBusquedaSQL, True)
                    frmBusquedaSQL.Dispose()
                    Cursor = Cursors.Default

                    If vTraspasa <> "" Then
                        aAlf(vIndice).Text = vTraspasa
                        vTraspasa = ""
                        aAlf(1).Focus()
                    Else
                        aAlf(vIndice).Focus()
                    End If

                Case 23
                    sbBorrar_Direciones("B")
                    For i As Integer = 23 To 39 : aAlf(i).Text = "" : Next i
                    aAlf(vIndice).Focus()

                Case 40
                    sbBorrar_Direciones("C")
                    For i As Integer = 40 To 56 : aAlf(i).Text = "" : Next i
                    aAlf(vIndice).Focus()
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub


    Private Sub Me_aAlf_SicoText_OnClick(sender As Object, e As System.EventArgs) Handles Me.aAlf_SicoText_OnClick

        vIndice = aAlf.Index(sender)

    End Sub


#End Region

#Region "Botonera"

    Private Sub obar_SICOBoton_OnClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles oBar.SICOBoton_OnClick

        Try
            Select Case oBar.SelectedIndex
                Case 0 'Listador
                    Cursor = Cursors.WaitCursor
                    sbAbrirListador(iCli, "Clientes")
                    Cursor = Cursors.Default
                    aAlf(0).Focus()


                Case 1 'Busqueda selectiva
                    sbBusquedaSelectiva()


                Case 2 'Grabar
                    sbGrabar()
                    Exit Select



                Case 3 'BORRAR                
                    sbBorrar()
                    Exit Select



                Case 4 'PRIMERO                
                    sbPrimero()
                    Exit Select



                Case 5 'ANTERIOR                
                    sbAnterior()
                    Exit Select



                Case 6 'SIGUIENTE                
                    sbSiguiente()
                    Exit Select



                Case 7 'ULTIMO                
                    sbUltimo()
                    Exit Select

                Case 8 'SALIR                                
                    Close()
                    Exit Select
            End Select

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[Opcion=" & oBar.SelectedIndex & "]")
        End Try

    End Sub

#End Region

#Region "Cbo"

    Private Sub Me_aCbo_SICOCombo_OnGotFocus(sender As Object, e As System.EventArgs) Handles Me.aCbo_SICOCombo_OnGotFocus

        vIndice = aCbo.Index(sender)
    End Sub



    Private Sub Me_aCbo_SelectedValueChanged(sender As Object, e As System.EventArgs) Handles Me.aCbo_SelectedValueChanged


        vIndice = aCbo.Index(sender)
        If PrimeraVez = True Then PrimeraVez = False : Exit Sub

        Select Case vIndice
            Case 0
                aAlf(10).Focus()

            Case 1
                aAlf(27).Focus()

            Case 2
                aAlf(44).Focus()
        End Select


    End Sub

#End Region

#Region "Formulario"

    Private Sub Me_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Try
            aCbo(0).DataSource = Nothing
            aCbo(1).DataSource = Nothing
            aCbo(2).DataSource = Nothing

            Me.Tag = "CERRAR"
            sbCerrarTablas(Me)

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            '--- Hacemos utilizar los Arrays ----

            Me.UsarArrysControles = True
            Me.InicializarArraysControles()

            '------------------------------------

            '---- Tamaño Formulario ------------------------------------
            '(Se establece el tamaño de formulario fijo. No se pone automaticamente maximizado para que no se pueda cambiar el tamaño)
            'Me.Width = Me.Parent.ClientSize.Width
            ' Me.Height = Me.Parent.ClientSize.Height
            ' Me.Left = (Me.Parent.ClientSize.Width - Me.Width) / 2
            '-----------------------------------------------------------            

            CentraForm()


            If fnAbrirTablas() = False Then vSalir = True : Exit Sub

            'CARGAR COMBO 'EXTENSIONES'
            cboExt.Items.Clear()
            cboExt.Items.Add("XSig")
            cboExt.Items.Add("Xml")

            '==========================================================================================
            'CARGAR COMBO 'PAISES'
            '==========================================================================================
            aCbo(0).Items.Clear()
            aCbo(0).Items.Add("(Seleccionar Pais)")
            aCbo(1).Items.Clear()
            aCbo(1).Items.Add("(Seleccionar Pais)")
            aCbo(2).Items.Clear()
            aCbo(2).Items.Add("(Seleccionar Pais)")

            Dim vDSet As New DataSet
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(0).DataSource = vDSet.Tables(0)
            aCbo(0).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(0).ValueMember = "Codigo" 'Campo del valor a guardar                        
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(1).DataSource = vDSet.Tables(0)
            aCbo(1).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(1).ValueMember = "Codigo" 'Campo del valor a guardar            
            vDSet = lsTablas(iPais).SeleccionarSQLaDataSet("SELECT Codigo,Descripcion FROM Paises ORDER BY Descripcion")
            aCbo(2).DataSource = vDSet.Tables(0)
            aCbo(2).DisplayMember = "Descripcion" 'Campo que se muestra en el combo            
            aCbo(2).ValueMember = "Codigo" 'Campo del valor a guardar            
            vDSet.Dispose()
            lsTablas(iCli).Ordenacion = "Id"
            '==========================================================================================

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub Me_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown

        If vSalir = True Then
            vSalir = False
            Me.Close()
            Exit Sub
        End If

    End Sub

#End Region

#Region "Tabs"

    Private Sub tbDirecciones_Click(sender As Object, e As System.EventArgs) Handles tbDirecciones.Click

        Select Case tbDirecciones.SelectedIndex
            Case 0 'Direccion Unidad Tramitacion
                aAlf(6).Focus()

            Case 1 'Direccion Organo Gestor
                aAlf(23).Focus()

            Case 2 'Direccion Oficina Contable
                aAlf(40).Focus()


        End Select

    End Sub

#End Region

    '=======================================================================================================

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

    Private Sub sbAnterior()

        Try
            If lsTablas(iFACE).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iCli).MoveLast()
            Else
                lsTablas(iFACE).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iFACE).MovePrevious()
            End If

            If lsTablas(iFACE).Status <> 0 And lsTablas(iFACE).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar()

        Try

            If fnMira_Acceso(eTipoAcceso.Borrado, 0, 2) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then aAlf(0).Focus() : Exit Sub

            If MsgBox("Confirme la eliminación del registro.", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, Me.Text) = MsgBoxResult.Cancel Then
                aAlf(1).Focus()
                Exit Sub
            End If

            lsTablas(iFACE).GetDirect(SDbl(aAlf(0).Tag))
            lsTablas(iFACE).Delete()

            If lsTablas(iCli).Status <> 0 Then
                sbERRORES(lsTablas(iFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
            Else
                'Eliminar direcciones
                lsTablas(iDirFace).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDirFace).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "'")

                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iFace).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBorrar_Direciones(ByVal Tipo As String)
        Try
            'Eliminar direcciones
            lsTablas(iDirFace).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDirFace).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and Tipo='" & Tipo & "'")

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbBusquedaSelectiva()

        Try
            sbAbrirBusquedaSelectiva(iFace, "FACE")

            If vTraspasa <> "" Then
                lsTablas(iFace).GetDirect(SDbl(vTraspasa))
                vTraspasa = ""
                sbLeer()
                aAlf(1).Focus()
            Else
                aAlf(0).Focus()
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabar()

        Try

            If fnMira_Acceso(eTipoAcceso.Modificacion, 0, 2) = False Then
                aAlf(1).Focus()
                Exit Sub
            End If

            '==================================================================================================
            'COMPROBAR DEMO
            '==================================================================================================
            If vNumeroLicencia = "DEMO" Then
                If lsTablas(iFace).TotalRecords >= vRegistrosDEMO Then
                    MsgBox("VERSION DEMOSTRACION." & vbCrLf & "Nº de registros limitado.", MsgBoxStyle.Information)
                    aAlf(0).Focus()
                    Exit Sub
                End If
            End If
            '==================================================================================================

            '---- Comprobar si se grabó un registro con el mismo código mientras se creaba este --------------
            If aAlf(0).Tag = "NO" Then
                If lsTablas(iFace).GetEqual("Unidad_Tramitacion='" & aAlf(0).Text & "'") = True Then
                    aAlf(0).Tag = lsTablas(iFace).Fila("Id").ToString
                End If
            End If
            '-------------------------------------------------------------------------------------------------

            If aAlf(0).Tag = "NO" Then
                lsTablas(iFace).AddNew()
            Else
                lsTablas(iFace).GetDirect(SDbl(aAlf(0).Tag))
            End If


            lsTablas(iFace).Fila("Unidad_Tramitacion") = aAlf(0).Text
            lsTablas(iFace).Fila("Descripcion_Unidad") = aAlf(1).Texto
            lsTablas(iFace).Fila("Organo_Gestor") = aAlf(2).Texto
            lsTablas(iFace).Fila("Descripcion_Organo") = aAlf(3).Texto
            lsTablas(iFace).Fila("Oficina_Contable") = aAlf(4).Texto
            lsTablas(iFace).Fila("Descripcion_Oficina") = aAlf(5).Text
            '*lsTablas(iFace).Fila("Extension_Fichero") = cboExt.SelectedValue.ToString
            lsTablas(iFace).Fila("Extension_Fichero") = cboExt.Value.ToString

            If aAlf(0).Tag = "NO" Then
                lsTablas(iFace).Insert()
            Else
                lsTablas(iFace).Update()
            End If

            If lsTablas(iFace).Status <> 0 Then
                sbERRORES(lsTablas(iFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbGrabarDirecciones() 'Grabar direcciones de Albaranes/Facturas/Recibos                
                sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iFace).Tabla & " grabado.", vCodOper, "[Codigo=" & aAlf(0).Text & "]")
            End If

            aAlf(0).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbGrabarDirecciones()
        Dim vNueva As Boolean

        Try
            '============================================================================================
            'GRABAR DIRECCION DE UNIDAD DE TRAMITACION SIEMPRE
            '============================================================================================

            vNueva = False
            If lsTablas(iDirFace).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='A'") = False Then
                lsTablas(iDirFace).AddNew()
                vNueva = True
            End If

            lsTablas(iDirFace).Fila("Codigo") = aAlf(0).Text 'codigo Unidad Tramitacion
            lsTablas(iDirFace).Fila("Tipo") = "A"  'A=Unidades Tramitacion / B=Organos Gestores / C=Oficinas Contables
            lsTablas(iDirFace).Fila("Direccion") = aAlf(6).Text
            lsTablas(iDirFace).Fila("Poblacion") = aAlf(7).Text
            lsTablas(iDirFace).Fila("C_Postal") = aAlf(8).Text
            lsTablas(iDirFace).Fila("Provincia") = aAlf(9).Text
            lsTablas(iDirFace).Fila("Pais") = aCbo(0).SelectedValue.ToString
            lsTablas(iDirFace).Fila("Nombre_Responsable") = aAlf(10).Text
            lsTablas(iDirFace).Fila("Apellido1_Responsable") = aAlf(11).Text
            lsTablas(iDirFace).Fila("Apellido2_Responsable") = aAlf(12).Text
            lsTablas(iDirFace).Fila("Telefono_Contacto") = aAlf(13).Text
            lsTablas(iDirFace).Fila("Fax_Contacto") = aAlf(14).Text
            lsTablas(iDirFace).Fila("Web_Contacto") = aAlf(15).Text
            lsTablas(iDirFace).Fila("Email_Contacto") = aAlf(16).Text
            lsTablas(iDirFace).Fila("Persona_Contacto") = aAlf(17).Text
            lsTablas(iDirFace).Fila("Cno_Cne_Contacto") = aAlf(18).Text
            lsTablas(iDirFace).Fila("Poblacion_Ine") = aAlf(19).Text
            lsTablas(iDirFace).Fila("Otros_Datos") = aAlf(20).Text
            lsTablas(iDirFace).Fila("Gnl_Fisico") = aAlf(21).Text
            lsTablas(iDirFace).Fila("Punto_Log_Oper") = aAlf(22).Text

            If vNueva = True Then
                lsTablas(iDirFace).Insert()
            Else
                lsTablas(iDirFace).Update()
            End If

            If lsTablas(iDirFace).Status <> 0 Then
                sbERRORES(lsTablas(iDirFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                Exit Sub
            End If


            '============================================================================================



            '============================================================================================
            'GRABAR DIRECCION DE ORGANO GESTOR
            '============================================================================================
            If (aAlf(23).Text & aAlf(24).Text & aAlf(25).Text & aAlf(26).Text).Trim = "" Then
                'Eliminar dirección de la tabla
                If lsTablas(iDirFace).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDirFace).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' AND Tipo='B'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDirFace).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "][Tipo=B]")
                End If
            Else
                vNueva = False
                If lsTablas(iDirFace).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='B'") = False Then
                    lsTablas(iDirFace).AddNew()
                    vNueva = True
                End If

                lsTablas(iDirFace).Fila("Codigo") = aAlf(0).Text 'codigo Unidad Tramitacion
                lsTablas(iDirFace).Fila("Tipo") = "B"  'A=Unidades Tramitacion / B=Organos Gestores / C=Oficinas Contables
                lsTablas(iDirFace).Fila("Direccion") = aAlf(23).Text
                lsTablas(iDirFace).Fila("Poblacion") = aAlf(24).Text
                lsTablas(iDirFace).Fila("C_Postal") = aAlf(25).Text
                lsTablas(iDirFace).Fila("Provincia") = aAlf(26).Text
                lsTablas(iDirFace).Fila("Pais") = aCbo(1).SelectedValue.ToString
                lsTablas(iDirFace).Fila("Nombre_Responsable") = aAlf(27).Text
                lsTablas(iDirFace).Fila("Apellido1_Responsable") = aAlf(28).Text
                lsTablas(iDirFace).Fila("Apellido2_Responsable") = aAlf(29).Text
                lsTablas(iDirFace).Fila("Telefono_Contacto") = aAlf(30).Text
                lsTablas(iDirFace).Fila("Fax_Contacto") = aAlf(31).Text
                lsTablas(iDirFace).Fila("Web_Contacto") = aAlf(32).Text
                lsTablas(iDirFace).Fila("Email_Contacto") = aAlf(33).Text
                lsTablas(iDirFace).Fila("Persona_Contacto") = aAlf(34).Text
                lsTablas(iDirFace).Fila("Cno_Cne_Contacto") = aAlf(35).Text
                lsTablas(iDirFace).Fila("Poblacion_Ine") = aAlf(36).Text
                lsTablas(iDirFace).Fila("Otros_Datos") = aAlf(37).Text
                lsTablas(iDirFace).Fila("Gnl_Fisico") = aAlf(38).Text
                lsTablas(iDirFace).Fila("Punto_Log_Oper") = aAlf(39).Text

                If vNueva = True Then
                    lsTablas(iDirFace).Insert()
                Else
                    lsTablas(iDirFace).Update()
                End If

                If lsTablas(iDirFace).Status <> 0 Then
                    sbERRORES(lsTablas(iDirFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If
            '============================================================================================



            '============================================================================================
            'GRABAR DIRECCION DE OFICINA CONTABLE
            '============================================================================================
            If (aAlf(40).Text & aAlf(41).Text & aAlf(42).Text & aAlf(43).Text).Trim = "" Then
                'Eliminar dirección de la tabla
                If lsTablas(iDirFace).Ejecuta_SQL_Conexion("DELETE FROM " & lsTablas(iDirFace).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' AND Tipo='C'") = True Then
                    sbGrabarAccionUsuario(Name, "Registro de " & lsTablas(iDirFace).Tabla & " eliminado.", vCodOper, "[Codigo=" & aAlf(0).Text & "][Tipo=C]")
                End If
            Else
                vNueva = False
                If lsTablas(iDirFace).GetEqual("Codigo='" & aAlf(0).Text & "' AND Tipo='C'") = False Then
                    lsTablas(iDirFace).AddNew()
                    vNueva = True
                End If

                lsTablas(iDirFace).Fila("Codigo") = aAlf(0).Text 'codigo Unidad Tramitacion
                lsTablas(iDirFace).Fila("Tipo") = "B"  'A=Unidades Tramitacion / B=Organos Gestores / C=Oficinas Contables
                lsTablas(iDirFace).Fila("Direccion") = aAlf(40).Text
                lsTablas(iDirFace).Fila("Poblacion") = aAlf(41).Text
                lsTablas(iDirFace).Fila("C_Postal") = aAlf(42).Text
                lsTablas(iDirFace).Fila("Provincia") = aAlf(43).Text
                lsTablas(iDirFace).Fila("Pais") = aCbo(2).SelectedValue.ToString
                lsTablas(iDirFace).Fila("Nombre_Responsable") = aAlf(44).Text
                lsTablas(iDirFace).Fila("Apellido1_Responsable") = aAlf(45).Text
                lsTablas(iDirFace).Fila("Apellido2_Responsable") = aAlf(46).Text
                lsTablas(iDirFace).Fila("Telefono_Contacto") = aAlf(47).Text
                lsTablas(iDirFace).Fila("Fax_Contacto") = aAlf(48).Text
                lsTablas(iDirFace).Fila("Web_Contacto") = aAlf(49).Text
                lsTablas(iDirFace).Fila("Email_Contacto") = aAlf(50).Text
                lsTablas(iDirFace).Fila("Persona_Contacto") = aAlf(51).Text
                lsTablas(iDirFace).Fila("Cno_Cne_Contacto") = aAlf(52).Text
                lsTablas(iDirFace).Fila("Poblacion_Ine") = aAlf(53).Text
                lsTablas(iDirFace).Fila("Otros_Datos") = aAlf(54).Text
                lsTablas(iDirFace).Fila("Gnl_Fisico") = aAlf(55).Text
                lsTablas(iDirFace).Fila("Punto_Log_Oper") = aAlf(56).Text

                If vNueva = True Then
                    lsTablas(iDirFace).Insert()
                Else
                    lsTablas(iDirFace).Update()
                End If

                If lsTablas(iDirFace).Status <> 0 Then
                    sbERRORES(lsTablas(iDirFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeer()

        Try
            If fnControlBloqueos(iFace, aAlf(0).Tag) = True Then Exit Sub

            aAlf(0).Tag = lsTablas(iFace).Fila("Id").ToString
            aAlf(0).Text = lsTablas(iFace).Fila("Unidad_Tramitacion").ToString
            aAlf(1).Text = lsTablas(iFace).Fila("Descripcion_Unidad").ToString
            aAlf(2).Text = lsTablas(iFace).Fila("Organo_Gestor").ToString
            aAlf(3).Text = lsTablas(iFace).Fila("Descripcion_Organo").ToString
            aAlf(4).Text = lsTablas(iFace).Fila("Oficina_Contable").ToString
            aAlf(5).Text = lsTablas(iFace).Fila("Descripcion_Oficina").ToString
            '*cboExt.SelectedValue = lsTablas(iFace).Fila("Extension_Fichero").ToString
            cboExt.Value = lsTablas(iFace).Fila("Extension_Fichero").ToString

            sbLeerDirecciones() 'Direcciones

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbLeerDirecciones()
        Dim vLineaGrid As Integer = 0
        Dim vSQL As SqlClient.SqlDataReader = lsTablas(iDirFace).SeleccionarSQLaDataReader("SELECT * FROM " & lsTablas(iDirFace).Tabla_Parseada & " WHERE Codigo='" & aAlf(0).Text & "' and (Tipo='C' or Tipo='B' or tipo='A') ORDER BY Tipo")


        Try
            If IsNothing(vSQL) = False Then
                Do Until vSQL.Read = False
                    Select Case vSQL("Tipo")
                        Case "A" 'Unidades Tramitacion
                            aAlf(6).Text = vSQL("Direccion")
                            aAlf(7).Text = vSQL("Poblacion")
                            aAlf(8).Text = vSQL("C_Postal")
                            aAlf(9).Text = vSQL("Provincia")
                            aCbo(0).SelectedValue = vSQL("Pais").ToString
                            aAlf(10).Text = vSQL("Nombre_Responsable")
                            aAlf(11).Text = vSQL("Apellido1_Responsable")
                            aAlf(12).Text = vSQL("Apellido2_Responsable")
                            aAlf(13).Text = vSQL("Telefono_Contacto")
                            aAlf(14).Text = vSQL("Fax_Contacto")
                            aAlf(15).Text = vSQL("Web_Contacto")
                            aAlf(16).Text = vSQL("Email_Contacto")
                            aAlf(17).Text = vSQL("Persona_Contacto")
                            aAlf(18).Text = vSQL("Cno_Cne_Contacto")
                            aAlf(19).Text = vSQL("Poblacion_Ine")
                            aAlf(20).Text = vSQL("Otros_Datos")
                            aAlf(21).Text = vSQL("Gnl_Fisico")
                            aAlf(22).Text = vSQL("Punto_Log_Oper")

                        Case "B" 'Organos Gestores
                            aAlf(23).Text = vSQL("Direccion")
                            aAlf(24).Text = vSQL("Poblacion")
                            aAlf(25).Text = vSQL("C_Postal")
                            aAlf(26).Text = vSQL("Provincia")
                            aCbo(1).SelectedValue = vSQL("Pais").ToString
                            aAlf(27).Text = vSQL("Nombre_Responsable")
                            aAlf(28).Text = vSQL("Apellido1_Responsable")
                            aAlf(29).Text = vSQL("Apellido2_Responsable")
                            aAlf(30).Text = vSQL("Telefono_Contacto")
                            aAlf(31).Text = vSQL("Fax_Contacto")
                            aAlf(32).Text = vSQL("Web_Contacto")
                            aAlf(33).Text = vSQL("Email_Contacto")
                            aAlf(34).Text = vSQL("Persona_Contacto")
                            aAlf(35).Text = vSQL("Cno_Cne_Contacto")
                            aAlf(36).Text = vSQL("Poblacion_Ine")
                            aAlf(37).Text = vSQL("Otros_Datos")
                            aAlf(38).Text = vSQL("Gnl_Fisico")
                            aAlf(39).Text = vSQL("Punto_Log_Oper")

                        Case "C" 'Oficinas Contables
                            aAlf(40).Text = vSQL("Direccion")
                            aAlf(41).Text = vSQL("Poblacion")
                            aAlf(42).Text = vSQL("C_Postal")
                            aAlf(43).Text = vSQL("Provincia")
                            aCbo(2).SelectedValue = vSQL("Pais").ToString
                            aAlf(44).Text = vSQL("Nombre_Responsable")
                            aAlf(45).Text = vSQL("Apellido1_Responsable")
                            aAlf(46).Text = vSQL("Apellido2_Responsable")
                            aAlf(47).Text = vSQL("Telefono_Contacto")
                            aAlf(48).Text = vSQL("Fax_Contacto")
                            aAlf(49).Text = vSQL("Web_Contacto")
                            aAlf(50).Text = vSQL("Email_Contacto")
                            aAlf(51).Text = vSQL("Persona_Contacto")
                            aAlf(52).Text = vSQL("Cno_Cne_Contacto")
                            aAlf(53).Text = vSQL("Poblacion_Ine")
                            aAlf(54).Text = vSQL("Otros_Datos")
                            aAlf(55).Text = vSQL("Gnl_Fisico")
                            aAlf(56).Text = vSQL("Punto_Log_Oper")

                    End Select
                Loop

                vSQL.Close()
                vSQL = Nothing

            End If
        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try


    End Sub

    Private Sub sbPoneBlancos(ByVal bPrimero As Boolean)

        Try
            lsTablas(iFACE).DesBloquearRegistro()

            Limpia_Campos_Arrays(bPrimero) 'sicoform        


            'aCbo(0).SelectedIndex = 0
            aCbo(0).SelectedValue = "ES"
            aCbo(1).SelectedValue = "ES"
            aCbo(2).SelectedValue = "ES"
            cboExt.SelectedIndex = 0


            vControlObligatorios = False 'se pone esto porque al hacer .SelectTab pierde el foco del control y sale mensaje de 'Obligatorio'
            tbDirecciones.SelectTab(0)
            vControlObligatorios = True  'se pone esto porque al hacer .SelectTab pierde el foco del control y sale mensaje de 'Obligatorio'

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString, "[bPrimero=" & bPrimero & "]")
        End Try

    End Sub

    Private Sub sbPrimero()

        Try
            If lsTablas(iFACE).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iFACE).MoveFrist()

            If lsTablas(iFACE).Status <> 0 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbSiguiente()

        Try
            If lsTablas(iFACE).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            If Not IsNumeric(aAlf(0).Tag) Then
                lsTablas(iFACE).MoveFrist()
            Else
                lsTablas(iFACE).GetDirect(SDbl(aAlf(0).Tag))
                lsTablas(iFACE).MoveNext()
            End If

            If lsTablas(iFACE).Status <> 0 And lsTablas(iFACE).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFace), Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

    Private Sub sbUltimo()

        Try
            If lsTablas(iFACE).TotalRecords = 0 Then
                MsgBox("No hay registros.", MsgBoxStyle.Information)
                aAlf(0).Focus()
                Exit Sub
            End If

            lsTablas(iFACE).MoveFrist() 'Se va al primero porque si se eliminó el último registro da error al volver al último
            lsTablas(iFACE).MoveLast()

            If lsTablas(iFACE).Status <> 0 And lsTablas(iFACE).Status <> 9 Then
                aAlf(0).Tag = "NO"
                sbERRORES(lsTablas(iFace), Me.Name, , , New StackTrace(True).GetFrames(0).GetFileLineNumber)
                aAlf(0).Focus()
                Exit Sub
            Else
                sbLeer()
            End If

            aAlf(1).Focus()

        Catch ex As Exception
            sbOnERROR(Name, ex.ToString)
        End Try

    End Sub

#End Region

End Class