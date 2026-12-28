Imports System.ComponentModel
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports Softelvdm.SftBoxNET

Public Class Form1

    Private strLastEvent As String = ""
    Private fLastEventDup As Boolean = False

    ' This is a small helper routine to show all properties and fields of an object
    Private Sub DumpValues(ByVal title As String, ByVal o As Object)

        Dim s As String = ""

        If strLastEvent = title Then
            If Not fLastEventDup Then
                s = "Additional " + title + " events ... now suppressed"
                fLastEventDup = True
            Else
                Return
            End If
        Else
            strLastEvent = title
            fLastEventDup = False

            Dim api() As PropertyInfo = o.GetType().GetProperties()
            For Each pi As PropertyInfo In api
                s += pi.Name + "=" + Describe(pi.GetValue(o, New Object() {})) + " "
            Next
            Dim afi() As FieldInfo = o.GetType().GetFields()
            For Each fi As FieldInfo In afi
                s += fi.Name + "=" + Describe(fi.GetValue(o)) + " "
            Next
        End If

        Dim item As ListViewItem = ListView1.Items.Add(New ListViewItem(New String() {title, s}))
        ListView1.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    Private Function Describe(ByVal value As Object) As String
        If value Is Nothing Then
            Return "Nothing"
        End If
        Return value.ToString()
    End Function

    Private Sub ButtonClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonClear.Click
        ListView1.Items.Clear()
        strLastEvent = ""
        fLastEventDup = False
    End Sub

    ' The text of the selected item, as the combo box shows it
    Private Function Selection(ByVal box As SftBox) As String
        If box.SelectedItem Is Nothing Then
            Return "none"
        End If
        Return box.DisplayText(box.SelectedItem)
    End Function

    ' SftBox1 - an edit field with a dropdown; typing completes the name of a fruit

    Private Sub SftBox1_SelectedItemChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.SelectedItemChanged
        DumpValues("SftBox1.SelectedItemChanged (" + Selection(SftBox1) + ")", e)
    End Sub

    Private Sub SftBox1_SelectionCommitted(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.SelectionCommitted
        DumpValues("SftBox1.SelectionCommitted (" + Selection(SftBox1) + ")", e)
    End Sub

    Private Sub SftBox1_SelectedValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.SelectedValueChanged
        DumpValues("SftBox1.SelectedValueChanged", e)
    End Sub

    Private Sub SftBox1_EditTextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.EditTextChanged
        DumpValues("SftBox1.EditTextChanged (" + SftBox1.Text + ")", e)
    End Sub

    Private Sub SftBox1_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.TextChanged
        DumpValues("SftBox1.TextChanged (" + SftBox1.Text + ")", e)
    End Sub

    Private Sub SftBox1_DropDownOpening(ByVal sender As Object, ByVal e As CancelEventArgs) Handles SftBox1.DropDownOpening
        e.Cancel = CheckBlock.Checked
        DumpValues("SftBox1.DropDownOpening" + If(e.Cancel, " (canceled)", ""), e)
    End Sub

    Private Sub SftBox1_DropDownOpened(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.DropDownOpened
        DumpValues("SftBox1.DropDownOpened", e)
    End Sub

    Private Sub SftBox1_DropDownClosed(ByVal sender As Object, ByVal e As DropDownClosedEventArgs) Handles SftBox1.DropDownClosed
        DumpValues("SftBox1.DropDownClosed", e)
    End Sub

    Private Sub SftBox1_DropDownResized(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.DropDownResized
        DumpValues("SftBox1.DropDownResized (" & SftBox1.DropDownSize.Width & " x " & SftBox1.DropDownSize.Height & ")", e)
    End Sub

    Private Sub SftBox1_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.Enter
        DumpValues("SftBox1.Enter", e)
    End Sub

    Private Sub SftBox1_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox1.Leave
        DumpValues("SftBox1.Leave", e)
    End Sub

    Private Sub SftBox1_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles SftBox1.KeyDown
        DumpValues("SftBox1.KeyDown", e)
    End Sub

    ' SftBox2 - a list of countries with two columns, without an edit field

    Private Sub SftBox2_SelectedItemChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.SelectedItemChanged
        DumpValues("SftBox2.SelectedItemChanged (" + Selection(SftBox2) + ")", e)
    End Sub

    Private Sub SftBox2_SelectionCommitted(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.SelectionCommitted
        DumpValues("SftBox2.SelectionCommitted (" + Selection(SftBox2) + ")", e)
    End Sub

    Private Sub SftBox2_SelectedValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.SelectedValueChanged
        DumpValues("SftBox2.SelectedValueChanged", e)
    End Sub

    Private Sub SftBox2_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.TextChanged
        DumpValues("SftBox2.TextChanged (" + SftBox2.Text + ")", e)
    End Sub

    Private Sub SftBox2_DropDownOpening(ByVal sender As Object, ByVal e As CancelEventArgs) Handles SftBox2.DropDownOpening
        e.Cancel = CheckBlock.Checked
        DumpValues("SftBox2.DropDownOpening" + If(e.Cancel, " (canceled)", ""), e)
    End Sub

    Private Sub SftBox2_DropDownOpened(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.DropDownOpened
        DumpValues("SftBox2.DropDownOpened", e)
    End Sub

    Private Sub SftBox2_DropDownClosed(ByVal sender As Object, ByVal e As DropDownClosedEventArgs) Handles SftBox2.DropDownClosed
        DumpValues("SftBox2.DropDownClosed", e)
    End Sub

    Private Sub SftBox2_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.Enter
        DumpValues("SftBox2.Enter", e)
    End Sub

    Private Sub SftBox2_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftBox2.Leave
        DumpValues("SftBox2.Leave", e)
    End Sub

    Private Sub SftBox2_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles SftBox2.KeyDown
        DumpValues("SftBox2.KeyDown", e)
    End Sub

    ' Windows Forms scales a ListView with its form, but not the widths of its columns.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        For Each column As ColumnHeader In ListView1.Columns
            column.Width = CInt(Math.Round(column.Width * e.DeviceDpiNew / CSng(e.DeviceDpiOld)))
        Next
    End Sub

    ' Windows Forms gives a ListView its new font without drawing it again.
    Private Sub ListView1_DpiChangedAfterParent(ByVal sender As Object, ByVal e As EventArgs) Handles ListView1.DpiChangedAfterParent
        ListView1.Invalidate(True)
    End Sub

    ' Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
    ' for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
    ' It is sent before the Load event, whose handlers can then measure texts in the scaled font.
    Protected Overrides Sub OnLoad(e As EventArgs)
        Dim dpi As Integer = CInt(GetDpiForWindow(Handle))
        If dpi <> DeviceDpi Then
            Dim factor As Single = dpi / CSng(DeviceDpi)
            Dim size As Size = SizeFromClientSize(ClientSize)
            Dim bounds As New RECT With {.left = Me.Left, .top = Me.Top, .right = Me.Left + CInt(Math.Round(size.Width * factor)), .bottom = Me.Top + CInt(Math.Round(size.Height * factor))}
            SendMessage(Handle, WM_DPICHANGED, New IntPtr(dpi << 16 Or dpi), bounds)
        End If
        MyBase.OnLoad(e)
    End Sub

    ' The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
    Protected Overrides Sub CreateHandle()
        Dim client As Size = ClientSize
        SuspendLayout()
        MyBase.CreateHandle()
        If GetDpiForWindow(Handle) <> DeviceDpi AndAlso WindowState = FormWindowState.Normal Then
            Me.Size += client - ClientSize
        End If
        ResumeLayout()
    End Sub

    Private Const WM_DPICHANGED As Integer = &H2E0
    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public left, top, right, bottom As Integer
    End Structure
    <DllImport("user32.dll")>
    Private Shared Function GetDpiForWindow(hwnd As IntPtr) As UInteger
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hwnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As RECT) As IntPtr
    End Function
End Class
