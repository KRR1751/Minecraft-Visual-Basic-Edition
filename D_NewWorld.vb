Imports System.IO
Imports System.Windows.Forms

Public Class D_NewWorld

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        Form1.newX = NumericUpDown3.Value
        Form1.newY = NumericUpDown4.Value
        Form1.newZ = NumericUpDown5.Value

        Form1.WorldTime = NumericUpDown2.Value

        Form1.WorldSeed = NumericUpDown1.Value

        Form1.worldName = TextBox1.Text
        If CheckBox4.Checked = True Then Form1.worldPath = ComboBox2.Text Else Form1.worldPath = Application.StartupPath

        Form1.worldType = ComboBox1.SelectedIndex

        Form1.LoadNewWorld()

        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub D_NewWorld_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.SelectedIndex = 0

        If Form1.worldPath = String.Empty Then
            ComboBox2.Text = Application.StartupPath
        Else
            ComboBox2.Text = Form1.worldPath
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = 0 Then
            Panel1.Enabled = True
        Else
            Panel1.Enabled = False
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = True Then Panel2.Enabled = False Else Panel2.Enabled = True
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        ComboBox2.Enabled = CheckBox4.Checked
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged, ComboBox2.TextChanged, CheckBox4.CheckedChanged
        Dim invalidChars As Char() = Path.GetInvalidFileNameChars()

        If TextBox1.Text = "" OrElse TextBox1.Text.IndexOfAny(invalidChars) >= 0 Then
            OK_Button.Enabled = False
        Else
            If CheckBox4.Enabled = True Then
                If ComboBox2.Text = "" AndAlso Directory.Exists(ComboBox2.Text.Trim) = False Then
                    OK_Button.Enabled = False
                Else
                    OK_Button.Enabled = True
                End If
            Else
                OK_Button.Enabled = True
            End If
        End If
    End Sub
End Class
