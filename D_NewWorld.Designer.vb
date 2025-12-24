<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class D_NewWorld
    Inherits System.Windows.Forms.Form

    'Formulář přepisuje metodu Dispose, aby vyčistil seznam součástí.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Vyžadováno Návrhářem Windows Form
    Private components As System.ComponentModel.IContainer

    'POZNÁMKA: Následující procedura je vyžadována Návrhářem Windows Form
    'Může být upraveno pomocí Návrháře Windows Form.  
    'Neupravovat pomocí editoru kódu
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(D_NewWorld))
        OK_Button = New Button()
        Cancel_Button = New Button()
        GroupBox1 = New GroupBox()
        Panel1 = New Panel()
        CheckBox2 = New CheckBox()
        CheckBox1 = New CheckBox()
        Label1 = New Label()
        NumericUpDown1 = New NumericUpDown()
        NumericUpDown2 = New NumericUpDown()
        Label3 = New Label()
        ComboBox1 = New ComboBox()
        Label2 = New Label()
        GroupBox2 = New GroupBox()
        GroupBox3 = New GroupBox()
        RadioButton4 = New RadioButton()
        RadioButton3 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        CheckBox3 = New CheckBox()
        Panel2 = New Panel()
        Label4 = New Label()
        NumericUpDown3 = New NumericUpDown()
        NumericUpDown5 = New NumericUpDown()
        NumericUpDown4 = New NumericUpDown()
        ToolTip1 = New ToolTip(components)
        CheckBox4 = New CheckBox()
        GroupBox4 = New GroupBox()
        ComboBox2 = New ComboBox()
        Label5 = New Label()
        TextBox1 = New TextBox()
        Controller = New Timer(components)
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        Panel2.SuspendLayout()
        CType(NumericUpDown3, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown5, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown4, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' OK_Button
        ' 
        OK_Button.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        OK_Button.Enabled = False
        OK_Button.Location = New Point(215, 275)
        OK_Button.Margin = New Padding(4, 3, 4, 3)
        OK_Button.Name = "OK_Button"
        OK_Button.Size = New Size(132, 27)
        OK_Button.TabIndex = 0
        OK_Button.Text = "Create World!"
        ' 
        ' Cancel_Button
        ' 
        Cancel_Button.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Cancel_Button.Location = New Point(355, 275)
        Cancel_Button.Margin = New Padding(4, 3, 4, 3)
        Cancel_Button.Name = "Cancel_Button"
        Cancel_Button.Size = New Size(77, 27)
        Cancel_Button.TabIndex = 1
        Cancel_Button.Text = "Cancel"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Panel1)
        GroupBox1.Controls.Add(NumericUpDown2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(ComboBox1)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(193, 167)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        GroupBox1.Text = "World Generation"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(CheckBox2)
        Panel1.Controls.Add(CheckBox1)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(NumericUpDown1)
        Panel1.Location = New Point(6, 90)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(181, 72)
        Panel1.TabIndex = 6
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Checked = True
        CheckBox2.CheckState = CheckState.Checked
        CheckBox2.Enabled = False
        CheckBox2.Location = New Point(67, 48)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(62, 19)
        CheckBox2.TabIndex = 3
        CheckBox2.Text = "Caves?"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Checked = True
        CheckBox1.CheckState = CheckState.Checked
        CheckBox1.Enabled = False
        CheckBox1.Location = New Point(3, 48)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(58, 19)
        CheckBox1.TabIndex = 2
        CheckBox1.Text = "Trees?"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(0, 1)
        Label1.Name = "Label1"
        Label1.Size = New Size(35, 15)
        Label1.TabIndex = 1
        Label1.Text = "Seed:"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(0, 19)
        NumericUpDown1.Maximum = New Decimal(New Integer() {0, 0, 1, 0})
        NumericUpDown1.Minimum = New Decimal(New Integer() {0, 0, 1, Integer.MinValue})
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(181, 23)
        NumericUpDown1.TabIndex = 0
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.Location = New Point(45, 61)
        NumericUpDown2.Maximum = New Decimal(New Integer() {8000, 0, 0, 0})
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New Size(142, 23)
        NumericUpDown2.TabIndex = 4
        NumericUpDown2.Value = New Decimal(New Integer() {6000, 0, 0, 0})
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 63)
        Label3.Name = "Label3"
        Label3.Size = New Size(37, 15)
        Label3.TabIndex = 5
        Label3.Text = "Time:"
        ToolTip1.SetToolTip(Label3, "0 = Midnight" & vbCrLf & "2000 = Night" & vbCrLf & "4000 = Morning (Day)" & vbCrLf & "6000 = Noon" & vbCrLf & "8000 = Afternoon")
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Normal", "Skyblock", "No generation (you will fall to the void)"})
        ComboBox1.Location = New Point(6, 37)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(181, 23)
        ComboBox1.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 19)
        Label2.Name = "Label2"
        Label2.Size = New Size(35, 15)
        Label2.TabIndex = 2
        Label2.Text = "Type:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(GroupBox3)
        GroupBox2.Controls.Add(CheckBox3)
        GroupBox2.Controls.Add(Panel2)
        GroupBox2.Location = New Point(215, 12)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(217, 167)
        GroupBox2.TabIndex = 3
        GroupBox2.TabStop = False
        GroupBox2.Text = "Player Options"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(RadioButton4)
        GroupBox3.Controls.Add(RadioButton3)
        GroupBox3.Controls.Add(RadioButton2)
        GroupBox3.Controls.Add(RadioButton1)
        GroupBox3.Enabled = False
        GroupBox3.Location = New Point(108, 14)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(103, 118)
        GroupBox3.TabIndex = 9
        GroupBox3.TabStop = False
        GroupBox3.Text = "Gamemodes"
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.Location = New Point(6, 95)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(75, 19)
        RadioButton4.TabIndex = 3
        RadioButton4.TabStop = True
        RadioButton4.Text = "Spectator"
        RadioButton4.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Location = New Point(6, 70)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(80, 19)
        RadioButton3.TabIndex = 2
        RadioButton3.TabStop = True
        RadioButton3.Text = "Adventure"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(6, 45)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(66, 19)
        RadioButton2.TabIndex = 1
        RadioButton2.TabStop = True
        RadioButton2.Text = "Survival"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Checked = True
        RadioButton1.Location = New Point(6, 22)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(68, 19)
        RadioButton1.TabIndex = 0
        RadioButton1.TabStop = True
        RadioButton1.Text = "Creative"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Checked = True
        CheckBox3.CheckState = CheckState.Checked
        CheckBox3.Location = New Point(6, 21)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(106, 19)
        CheckBox3.TabIndex = 8
        CheckBox3.Text = "Spawn random"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(NumericUpDown3)
        Panel2.Controls.Add(NumericUpDown5)
        Panel2.Controls.Add(NumericUpDown4)
        Panel2.Enabled = False
        Panel2.Location = New Point(6, 41)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(92, 91)
        Panel2.TabIndex = 7
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(7, 7)
        Label4.Name = "Label4"
        Label4.Size = New Size(17, 75)
        Label4.TabIndex = 7
        Label4.Text = "X:" & vbCrLf & vbCrLf & "Y:" & vbCrLf & vbCrLf & "Z:"
        ' 
        ' NumericUpDown3
        ' 
        NumericUpDown3.Location = New Point(30, 5)
        NumericUpDown3.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        NumericUpDown3.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        NumericUpDown3.Name = "NumericUpDown3"
        NumericUpDown3.Size = New Size(57, 23)
        NumericUpDown3.TabIndex = 4
        ' 
        ' NumericUpDown5
        ' 
        NumericUpDown5.Location = New Point(30, 63)
        NumericUpDown5.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        NumericUpDown5.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        NumericUpDown5.Name = "NumericUpDown5"
        NumericUpDown5.Size = New Size(57, 23)
        NumericUpDown5.TabIndex = 6
        ' 
        ' NumericUpDown4
        ' 
        NumericUpDown4.Location = New Point(30, 34)
        NumericUpDown4.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        NumericUpDown4.Minimum = New Decimal(New Integer() {1000, 0, 0, Integer.MinValue})
        NumericUpDown4.Name = "NumericUpDown4"
        NumericUpDown4.Size = New Size(57, 23)
        NumericUpDown4.TabIndex = 5
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Location = New Point(9, 51)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(98, 19)
        CheckBox4.TabIndex = 2
        CheckBox4.Text = "Custom Path:"
        ToolTip1.SetToolTip(CheckBox4, resources.GetString("CheckBox4.ToolTip"))
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(ComboBox2)
        GroupBox4.Controls.Add(CheckBox4)
        GroupBox4.Controls.Add(Label5)
        GroupBox4.Controls.Add(TextBox1)
        GroupBox4.Location = New Point(12, 185)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(420, 81)
        GroupBox4.TabIndex = 4
        GroupBox4.TabStop = False
        GroupBox4.Text = "World Save Options"
        ' 
        ' ComboBox2
        ' 
        ComboBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ComboBox2.AutoCompleteSource = AutoCompleteSource.FileSystemDirectories
        ComboBox2.Enabled = False
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(112, 49)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(302, 23)
        ComboBox2.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(6, 25)
        Label5.Name = "Label5"
        Label5.Size = New Size(77, 15)
        Label5.TabIndex = 1
        Label5.Text = "World Name:"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(87, 22)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(327, 23)
        TextBox1.TabIndex = 0
        ' 
        ' Controller
        ' 
        Controller.Interval = 1
        ' 
        ' D_NewWorld
        ' 
        AcceptButton = OK_Button
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = Cancel_Button
        ClientSize = New Size(445, 314)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(Cancel_Button)
        Controls.Add(OK_Button)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "D_NewWorld"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "New World Wizard"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(NumericUpDown3, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown5, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown4, ComponentModel.ISupportInitialize).EndInit()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        ResumeLayout(False)

    End Sub
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents NumericUpDown2 As NumericUpDown
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents Panel1 As Panel
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents NumericUpDown3 As NumericUpDown
    Friend WithEvents NumericUpDown5 As NumericUpDown
    Friend WithEvents NumericUpDown4 As NumericUpDown
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Controller As Timer

End Class
