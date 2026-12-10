Public Class clsNavegaGrid

#Region "Declaraciones"
    Private WithEvents Grd As C1.Win.C1FlexGrid.Classic.C1FlexGridClassic


    Private FocoAnterior_ As Object
    Private FocoSiguiente_ As Object
    Private ColumnasNoTocar_ As String
    Private TipoColumna_ As String
    Dim UltimaCol As Long, PrimeraCol As Long

    'variables locales que contienen valores de propiedad
    Private Decimales_ As String 'copia local
    Private Longitud_ As String 'copia local
    Dim NumCars As Integer, NumDecs As Integer

    'variables locales que contienen valores de propiedad
    Private InsertarLineas_ As Boolean 'copia local
    Private SuprimirLineas_ As Boolean 'copia local

    Dim vCancelaEvento As Boolean

    'variables locales que contienen valores de propiedad
    Private ValorAnterior_ As Object 'copia local

#Region "Eventos"
    Public Event CambioDeLinea(ByVal OldRow As Long, ByVal NewRow As Long)
    Public Event AntesFinalCapturaLinea(Cancel As Boolean)
#End Region
#End Region

#Region "Propiedades"
    Public Property ColumnasNoTocar() As String
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.ColumnasNoTocar
            Return ColumnasNoTocar_
        End Get

        Set(ByVal vData As String)
            'se usa cuando se asigna un valor a una propiedad, en el lado izquierdo de la asignación.
            'Syntax: X.ColumnasNoTocar = 5
            ColumnasNoTocar_ = vData
        End Set
    End Property

    Public Property Decimales() As String
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.Decimales
            Return Decimales_
        End Get


        Set(ByVal vData As String)
            'se usa cuando se asigna un valor a una propiedad, en el lado izquierdo de la asignación.
            'Syntax: X.Decimales = 5
            Decimales_ = vData
        End Set
    End Property

    Public Property FocoAnterior() As Object
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.FocoAnterior
            Return FocoAnterior_
        End Get

        Set(ByVal vData As Object)
            'se usa cuando se asigna un objeto a una propiedad, en el lado izquierdo de la instrucción Set.
            'Syntax: Set x.FocoAnterior = Form1
            FocoAnterior_ = vData
        End Set
    End Property

    Public Property FocoSiguiente() As Object
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.FocoSiguiente
            Return FocoSiguiente_
        End Get

        Set(ByVal vData As Object)
            'se usa cuando se asigna un objeto a una propiedad, en el lado izquierdo de la instrucción Set.
            'Syntax: Set x.FocoSiguiente = Form1
            FocoSiguiente_ = vData
        End Set
    End Property

    Public Property Grid() As Object
        Get
            Return Grd
        End Get

        Set(ByVal vData As Object)
            Grd = vData
        End Set
    End Property

    Public Property InsertarLineas() As Boolean
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.InsertarLineas
            Return (InsertarLineas_)
        End Get

        Set(ByVal vData As Boolean)
            'se usa cuando se asigna un valor a una propiedad, en el lado izquierdo de la asignación.
            'Syntax: X.InsertarLineas = 5
            InsertarLineas_ = vData
        End Set
    End Property

    Public Property Longitud() As String
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.Longitud
            Return Longitud_
        End Get

        Set(ByVal vData As String)
            'se usa cuando se asigna un valor a una propiedad, en el lado izquierdo de la asignación.
            'Syntax: X.Longitud = 5
            Longitud_ = vData
        End Set
    End Property

    Public Property SuprimirLineas() As Boolean
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.SuprimirLineas
            Return SuprimirLineas_
        End Get
        Set(ByVal vData As Boolean)
            'se usa cuando se asigna un valor a una propiedad, en el lado izquierdo de la asignación.
            'Syntax: X.SuprimirLineas = 5
            SuprimirLineas_ = vData
        End Set
    End Property

    Public Property TipoColumna() As String
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.TipoColumna
            Return TipoColumna_
        End Get

        Set(ByVal vData As String)
            'se usa cuando se asigna un valor a una propiedad, en el lado izquierdo de la asignación.
            'Syntax: X.TipoColumna = 5
            TipoColumna_ = vData
        End Set
    End Property

    Public Property ValorAnterior() As Object
        Get
            'se usa cuando se asigna un valor a una propiedad, en el lado derecho de la asignación.
            'Syntax: Debug.Print X.ValorAnterior

            Return ValorAnterior_

        End Get
        Set(ByVal vData As Object)
            'se usa cuando se asigna un objeto a una propiedad, en el lado izquierdo de la instrucción Set.
            'Syntax: Set x.ValorAnterior = Form1
            ValorAnterior_ = vData
        End Set
    End Property

#End Region

#Region "Eventos de la Clase"
    Public Sub New()
        UltimaCol = -1
        PrimeraCol = -1
        InsertarLineas_ = False
        SuprimirLineas_ = False
    End Sub
#End Region

#Region "Eventos de la Grid"

    Private Sub Grd_AfterRowColChange1(sender As Object, e As C1.Win.C1FlexGrid.RangeEventArgs) Handles Grd.AfterRowColChange
        Dim vPosi As Short
        If e.OldRange.r1 = 0 Or e.OldRange.c1 < PrimeraCol Then Exit Sub

        If e.OldRange.c1 <> e.NewRange.c1 Or e.OldRange.r1 <> e.NewRange.r1 Then

            If Mid(TipoColumna_, e.OldRange.c1 + 1, 1) = "N" Then
                If Not IsNumeric(Grd.get_TextMatrix(e.OldRange.r1, e.OldRange.c1)) And Grd.get_TextMatrix(e.OldRange.r1, e.OldRange.c1) <> "" Then
                    Grd.Row = e.OldRange.r1 : Grd.Col = e.OldRange.c1
                    Grd.EditCell()
                    Exit Sub
                End If
                vPosi = InStr(Grd.get_TextMatrix(e.OldRange.r1, e.OldRange.c1), ",")
                ' Comprobación para solo dos decimales
                If vPosi <> 0 Then
                    '*If Len(Mid(Grd.EditText, vPosi + 1)) > NumDecs - 1 Then e.Handled = True
                    If vPosi > NumCars - (NumDecs) Then
                        Grd.Col = e.OldRange.c1 : Grd.Row = e.OldRange.r1
                        Grd.EditCell()
                        Exit Sub
                    End If
                End If
                ' Compruebo los enteros
                If vPosi = 0 Then
                    If Len(Grd.get_TextMatrix(e.OldRange.r1, e.OldRange.c1)) > Val(Mid(Longitud_, e.OldRange.c1 * 2 + 1, 2)) - (Val(Mid$(Decimales_, e.OldRange.c1 * 2 + 1, 2))) Then
                        Grd.Col = e.OldRange.c1 : Grd.Row = e.OldRange.r1
                        Grd.EditCell()
                        Exit Sub
                    End If
                End If
            End If
        End If

        If e.OldRange.r1 <> e.NewRange.r1 Then RaiseEvent CambioDeLinea(e.OldRange.r1, e.NewRange.r1)
    End Sub

    Private Sub Grd_BeforeEdit1(sender As Object, e As C1.Win.C1FlexGrid.RowColEventArgs) Handles Grd.BeforeEdit
        NumCars = 0 : NumDecs = 0
        NumCars = Val(Mid(Longitud_, e.Col * 2 + 1, 2))
        NumDecs = Val(Mid(Decimales_, e.Col * 2 + 1, 2))
        ' Esto no se como va
        'If NumDecs > 0 Then
        '    Grd.EditMaxLength = NumCars + 1 '   Por la Coma

        'Else
        '    Grd.EditMaxLength = NumCars
        'End If
    End Sub

    Private Sub Grd_EnterCell1(sender As Object, e As System.EventArgs) Handles Grd.EnterCell
        ValorAnterior_ = Grd.Text
        If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cGrisMuyClaro Then
            Grd.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDNone
            Grd.EditCell()
            Grd.EditSelStart = 0
            Exit Sub
        End If
        Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cVerdeClaro
        If Mid$(TipoColumna_, Grd.Col + 1, 1) <> "C" Then
            Grd.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
            Grd.EditCell()
            Grd.EditSelStart = 0
            Grd.EditSelLength = Len(Grd.get_TextMatrix(Grd.Row, Grd.Col))
        Else
            Grd.Editable = C1.Win.C1FlexGrid.Classic.EditableSettings.flexEDKbdMouse
        End If
    End Sub

    Private Sub Grd_GotFocus1(sender As Object, e As System.EventArgs) Handles Grd.GotFocus
        UltimaCol = fnGetUltimaColumna() : PrimeraCol = fnGetPrimeraColumna()
        If Grd.Row = 0 Then
            Grd.Row = 1
        Else
            Grd.EditCell()
        End If
        If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cGrisMuyClaro Then Exit Sub
        Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cVerdeClaro
    End Sub

    Private Sub Grd_KeyDown1(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Grd.KeyDown
        Dim C As Long, R As Long
        C = Grd.Col : R = Grd.Row
        Select Case e.KeyCode
            Case 46 '   Suprimir
                If Grd.Row = 0 Then Exit Sub
                If Not SuprimirLineas_ Then Exit Sub
                Grd.RemoveItem(R)
            Case 45 '   Insertar Linea
                If Grd.Row = 0 Then
                    Grd.AddItem("", 1)
                    Grd.Row = 1 : Grd.Col = PrimeraCol
                Else
                    Grd.AddItem("", Grd.Row)
                    Grd.Col = PrimeraCol
                End If
                'GridCampos.EditCell
            Case 38
                e.Handled = True
                sbPulsado_38()
                
            Case 13, 40
                e.Handled = True
                sbPulsado_1340()
                
        End Select
    End Sub

    Private Sub Grd_KeyDownEdit1(sender As Object, e As C1.Win.C1FlexGrid.KeyEditEventArgs) Handles Grd.KeyDownEdit
        Select Case e.KeyCode
            Case 38
                sbPulsado_38()
                e.Handled = True
            Case 13, 40
                sbPulsado_1340()
                e.Handled = True
            Case 37
                If Grd.EditSelStart = 0 Then e.Handled = True
            Case Else
                If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, e.Row, e.Col) = cGrisMuyClaro Then e.Handled = True : Exit Sub
        End Select
    End Sub

    Private Sub Grd_KeyPressEdit1(sender As Object, e As C1.Win.C1FlexGrid.KeyPressEditEventArgs) Handles Grd.KeyPressEdit
        Dim CadenaControl As String
        Dim vPosi As Short
        If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, e.Row, e.Col) = cGrisMuyClaro Then e.Handled = True : Exit Sub

        If Mid(TipoColumna_, e.Col + 1, 1) = "N" Then

            If e.KeyChar = Chr(13) Or e.KeyChar = Chr(8) Then Exit Sub
            CadenaControl = "-0123456789"
            If NumDecs > 0 Then CadenaControl = ",.-0123456789"
            If InStr(CadenaControl, e.KeyChar) = 0 Then e.Handled = True : Exit Sub
            If e.KeyChar = "." Then e.KeyChar = ","
            If e.KeyChar = "," Then
                vPosi = InStr(Grd.EditText, e.KeyChar)
                If InStr(Grd.EditText, e.KeyChar) <> 0 Then
                    e.Handled = True : Exit Sub
                End If
            End If
            If Grd.EditSelLength <> 0 Then Exit Sub

            If e.KeyChar = "," Then Exit Sub
            vPosi = InStr(Grd.EditText, ",")
            If vPosi < NumCars - NumDecs And vPosi > 0 And Grd.EditSelStart < vPosi Then Exit Sub

            ' Comprobación para solo dos decimales
            If vPosi <> 0 Then
                If Len(Mid(Grd.EditText, vPosi + 1)) > NumDecs - 1 Then e.Handled = True
            End If
            ' Compruebo los enteros
            If vPosi = 0 Then
                If Len(Grd.EditText) > NumCars - NumDecs Then e.Handled = True
            End If

            If e.KeyChar = "-" And Grd.EditSelStart <> 0 Then e.Handled = True

        End If
    End Sub

    Private Sub Grd_LeaveCell1(sender As Object, e As System.EventArgs) Handles Grd.LeaveCell
        If Grd.Row = 0 Or Grd.Col < PrimeraCol Then Exit Sub
        If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cGrisMuyClaro Then Exit Sub
        Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cBlanco
    End Sub

    Private Sub Grd_LostFocus1(sender As Object, e As System.EventArgs) Handles Grd.LostFocus
        If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cGrisMuyClaro Then Exit Sub
        If Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) <> cBlanco Then
            Grd.Cell(C1.Win.C1FlexGrid.Classic.CellPropertySettings.flexcpBackColor, Grd.Row, Grd.Col) = cBlanco
        End If
    End Sub

#End Region

#Region "Funciones"
    Private Function fnGetUltimaColumna() As Long
        Dim UltC As Long

        If UltimaCol >= 0 Then
            Return UltimaCol
            Exit Function
        End If

        UltC = Grd.Cols - 1
        Do
            If InStr(ColumnasNoTocar, "|" & Format$(UltC, "00") & "|") = 0 Or UltC = 0 Then Exit Do
            UltC = UltC - 1
        Loop
        Return UltC
    End Function

    Private Function fnGetPrimeraColumna() As Long
        Dim PrimC As Integer

        If PrimeraCol >= 0 Then
            Return PrimeraCol
            Exit Function
        End If

        PrimC = Grd.FixedRows
        Do
            If InStr(ColumnasNoTocar, "|" & Format$(PrimC, "00") & "|") = 0 Or PrimC = Grd.Cols - 1 Then Exit Do
            PrimC = PrimC + 1
        Loop
        Return PrimC
    End Function
#End Region

#Region "Procedimientos"

    Sub sbPulsado_38()
        Dim C As Long, R As Long
        C = Grd.Col : R = Grd.Row
        Do
            If C = PrimeraCol Then
                If R <= 1 Then FocoAnterior_.SetFocus() : Exit Sub
                R = R - 1
                If Not InsertarLineas_ Then C = Grd.Cols - 1
            Else
                C = C - 1
            End If
            If InStr(ColumnasNoTocar_, "|" & Format$(C, "00")) = 0 Then
                If Grd.Row <> R Then Grd.Row = R
                If Grd.Col <> C Then Grd.Col = C
                'Grd.Row = R: Grd.Col = C
                Exit Do
            End If
        Loop
    End Sub

    Sub sbPulsado_1340()
        Dim C As Long, R As Long
        C = Grd.Col : R = Grd.Row
        Do
            If C = PrimeraCol And InsertarLineas_ Then
                R = R + 1
                If R > Grd.Rows - 1 Then Exit Do
            End If
            If C = UltimaCol Then
                If R = Grd.Rows - 1 Then
                    If Not InsertarLineas_ Then
                        FocoSiguiente_.SetFocus() : Exit Sub
                    Else
                        vCancelaEvento = False
                        RaiseEvent AntesFinalCapturaLinea(vCancelaEvento)
                        If vCancelaEvento Then Exit Sub
                        Grd.AddItem("")
                    End If
                End If
                R = R + 1
                C = PrimeraCol
            Else
                If C = UltimaCol Then
                    R = R + 1
                Else
                    C = C + 1
                End If
            End If
            If InStr(ColumnasNoTocar_, "|" & (C).ToString.PadLeft(2, "0")) = 0 Then
                If Grd.Row <> R Then Grd.Row = R
                If Grd.Col <> C Then Grd.Col = C
                Exit Do
            End If
        Loop
    End Sub

#End Region

End Class
