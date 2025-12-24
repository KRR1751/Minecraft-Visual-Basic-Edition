<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        PictureBox1 = New PictureBox()
        GameLoopTimer = New Timer(components)
        Panel_Main = New Panel()
        Label3 = New Label()
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnQuitGame = New Button()
        btnOptions = New Button()
        btnPlaySingleplayer = New Button()
        Panel_Worlds = New Panel()
        ListView1 = New ListView()
        Panel4 = New Panel()
        btnDeleteWorld = New Button()
        btnCloneWorld = New Button()
        btnLoadWorld = New Button()
        btnPlayWorld = New Button()
        btnCreateWorld = New Button()
        btnBackWorld = New Button()
        Panel_PauseScreen = New Panel()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        Button1 = New Button()
        Label5 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel_Main.SuspendLayout()
        Panel_Worlds.SuspendLayout()
        Panel4.SuspendLayout()
        Panel_PauseScreen.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(714, 371)
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        PictureBox1.Visible = False
        ' 
        ' GameLoopTimer
        ' 
        GameLoopTimer.Interval = 20
        ' 
        ' Panel_Main
        ' 
        Panel_Main.BackgroundImage = My.Resources.Resources.dirt
        Panel_Main.Controls.Add(Label3)
        Panel_Main.Controls.Add(Label4)
        Panel_Main.Controls.Add(Label2)
        Panel_Main.Controls.Add(Label1)
        Panel_Main.Controls.Add(btnQuitGame)
        Panel_Main.Controls.Add(btnOptions)
        Panel_Main.Controls.Add(btnPlaySingleplayer)
        Panel_Main.Dock = DockStyle.Fill
        Panel_Main.Location = New Point(0, 0)
        Panel_Main.Name = "Panel_Main"
        Panel_Main.Size = New Size(714, 371)
        Panel_Main.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Dock = DockStyle.Bottom
        Label3.Location = New Point(0, 356)
        Label3.Name = "Label3"
        Label3.Size = New Size(663, 15)
        Label3.TabIndex = 5
        Label3.Text = "This is a Fan-made game not associated with Mojang AB.!"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Dock = DockStyle.Right
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(663, 109)
        Label4.Name = "Label4"
        Label4.Size = New Size(51, 262)
        Label4.TabIndex = 6
        Label4.Text = "v0.0.1"
        Label4.TextAlign = ContentAlignment.BottomRight
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Dock = DockStyle.Top
        Label2.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(0, 80)
        Label2.Name = "Label2"
        Label2.Size = New Size(714, 29)
        Label2.TabIndex = 4
        Label2.Text = "Visual Basic Edition"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Gainsboro
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(714, 80)
        Label1.TabIndex = 3
        Label1.Text = "Minecraft"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnQuitGame
        ' 
        btnQuitGame.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnQuitGame.ForeColor = SystemColors.ControlText
        btnQuitGame.Location = New Point(163, 265)
        btnQuitGame.Name = "btnQuitGame"
        btnQuitGame.Size = New Size(392, 37)
        btnQuitGame.TabIndex = 2
        btnQuitGame.Text = "Quit Game"
        btnQuitGame.UseVisualStyleBackColor = True
        ' 
        ' btnOptions
        ' 
        btnOptions.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnOptions.ForeColor = SystemColors.ControlText
        btnOptions.Location = New Point(163, 206)
        btnOptions.Name = "btnOptions"
        btnOptions.Size = New Size(392, 37)
        btnOptions.TabIndex = 1
        btnOptions.Text = "Options"
        btnOptions.UseVisualStyleBackColor = True
        ' 
        ' btnPlaySingleplayer
        ' 
        btnPlaySingleplayer.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnPlaySingleplayer.ForeColor = SystemColors.ControlText
        btnPlaySingleplayer.Location = New Point(163, 163)
        btnPlaySingleplayer.Name = "btnPlaySingleplayer"
        btnPlaySingleplayer.Size = New Size(392, 37)
        btnPlaySingleplayer.TabIndex = 0
        btnPlaySingleplayer.Text = "Play Singleplayer"
        btnPlaySingleplayer.UseVisualStyleBackColor = True
        ' 
        ' Panel_Worlds
        ' 
        Panel_Worlds.Controls.Add(ListView1)
        Panel_Worlds.Controls.Add(Panel4)
        Panel_Worlds.Dock = DockStyle.Fill
        Panel_Worlds.Location = New Point(0, 0)
        Panel_Worlds.Name = "Panel_Worlds"
        Panel_Worlds.Size = New Size(714, 371)
        Panel_Worlds.TabIndex = 4
        Panel_Worlds.Visible = False
        ' 
        ' ListView1
        ' 
        ListView1.BackgroundImage = My.Resources.Resources.dirt
        ListView1.BackgroundImageTiled = True
        ListView1.BorderStyle = BorderStyle.None
        ListView1.Dock = DockStyle.Fill
        ListView1.ForeColor = Color.White
        ListView1.FullRowSelect = True
        ListView1.Location = New Point(0, 0)
        ListView1.MultiSelect = False
        ListView1.Name = "ListView1"
        ListView1.ShowItemToolTips = True
        ListView1.Size = New Size(714, 284)
        ListView1.TabIndex = 0
        ListView1.UseCompatibleStateImageBehavior = False
        ListView1.View = View.Tile
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.SaddleBrown
        Panel4.Controls.Add(btnDeleteWorld)
        Panel4.Controls.Add(btnCloneWorld)
        Panel4.Controls.Add(btnLoadWorld)
        Panel4.Controls.Add(btnPlayWorld)
        Panel4.Controls.Add(btnCreateWorld)
        Panel4.Controls.Add(btnBackWorld)
        Panel4.Dock = DockStyle.Bottom
        Panel4.ForeColor = SystemColors.ControlText
        Panel4.Location = New Point(0, 284)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(714, 87)
        Panel4.TabIndex = 1
        ' 
        ' btnDeleteWorld
        ' 
        btnDeleteWorld.Anchor = AnchorStyles.Top
        btnDeleteWorld.Enabled = False
        btnDeleteWorld.Location = New Point(368, 47)
        btnDeleteWorld.Name = "btnDeleteWorld"
        btnDeleteWorld.Size = New Size(101, 37)
        btnDeleteWorld.TabIndex = 5
        btnDeleteWorld.Text = "Delete"
        btnDeleteWorld.UseVisualStyleBackColor = True
        ' 
        ' btnCloneWorld
        ' 
        btnCloneWorld.Anchor = AnchorStyles.Top
        btnCloneWorld.Enabled = False
        btnCloneWorld.Location = New Point(261, 47)
        btnCloneWorld.Name = "btnCloneWorld"
        btnCloneWorld.Size = New Size(101, 37)
        btnCloneWorld.TabIndex = 4
        btnCloneWorld.Text = "Clone"
        btnCloneWorld.UseVisualStyleBackColor = True
        ' 
        ' btnLoadWorld
        ' 
        btnLoadWorld.Anchor = AnchorStyles.Top
        btnLoadWorld.Location = New Point(154, 47)
        btnLoadWorld.Name = "btnLoadWorld"
        btnLoadWorld.Size = New Size(101, 37)
        btnLoadWorld.TabIndex = 3
        btnLoadWorld.Text = "Load"
        btnLoadWorld.UseVisualStyleBackColor = True
        ' 
        ' btnPlayWorld
        ' 
        btnPlayWorld.Anchor = AnchorStyles.Top
        btnPlayWorld.Enabled = False
        btnPlayWorld.Location = New Point(368, 6)
        btnPlayWorld.Name = "btnPlayWorld"
        btnPlayWorld.Size = New Size(208, 37)
        btnPlayWorld.TabIndex = 2
        btnPlayWorld.Text = "Play selected"
        btnPlayWorld.UseVisualStyleBackColor = True
        ' 
        ' btnCreateWorld
        ' 
        btnCreateWorld.Anchor = AnchorStyles.Top
        btnCreateWorld.Location = New Point(154, 6)
        btnCreateWorld.Name = "btnCreateWorld"
        btnCreateWorld.Size = New Size(208, 37)
        btnCreateWorld.TabIndex = 1
        btnCreateWorld.Text = "Create New World"
        btnCreateWorld.UseVisualStyleBackColor = True
        ' 
        ' btnBackWorld
        ' 
        btnBackWorld.Anchor = AnchorStyles.Top
        btnBackWorld.Location = New Point(475, 47)
        btnBackWorld.Name = "btnBackWorld"
        btnBackWorld.Size = New Size(101, 37)
        btnBackWorld.TabIndex = 6
        btnBackWorld.Text = "Back"
        btnBackWorld.UseVisualStyleBackColor = True
        ' 
        ' Panel_PauseScreen
        ' 
        Panel_PauseScreen.BackColor = Color.Transparent
        Panel_PauseScreen.BackgroundImageLayout = ImageLayout.None
        Panel_PauseScreen.Controls.Add(Button4)
        Panel_PauseScreen.Controls.Add(Button3)
        Panel_PauseScreen.Controls.Add(Button2)
        Panel_PauseScreen.Controls.Add(Button1)
        Panel_PauseScreen.Controls.Add(Label5)
        Panel_PauseScreen.Dock = DockStyle.Fill
        Panel_PauseScreen.Location = New Point(0, 0)
        Panel_PauseScreen.Name = "Panel_PauseScreen"
        Panel_PauseScreen.Size = New Size(714, 371)
        Panel_PauseScreen.TabIndex = 5
        Panel_PauseScreen.Visible = False
        ' 
        ' Button4
        ' 
        Button4.Anchor = AnchorStyles.Left
        Button4.ForeColor = SystemColors.ControlText
        Button4.Location = New Point(163, 178)
        Button4.Name = "Button4"
        Button4.Size = New Size(187, 37)
        Button4.TabIndex = 2
        Button4.Text = "Options"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Anchor = AnchorStyles.Right
        Button3.Enabled = False
        Button3.ForeColor = SystemColors.ControlText
        Button3.Location = New Point(368, 178)
        Button3.Name = "Button3"
        Button3.Size = New Size(187, 37)
        Button3.TabIndex = 3
        Button3.Text = "World Options"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Button2.ForeColor = SystemColors.ControlText
        Button2.Location = New Point(163, 221)
        Button2.Name = "Button2"
        Button2.Size = New Size(392, 37)
        Button2.TabIndex = 4
        Button2.Text = "Save and go to Homepage"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Button1.ForeColor = SystemColors.ControlText
        Button1.Location = New Point(163, 135)
        Button1.Name = "Button1"
        Button1.Size = New Size(392, 37)
        Button1.TabIndex = 1
        Button1.Text = "Back to the Game"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.Dock = DockStyle.Top
        Label5.Font = New Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(0, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(714, 52)
        Label5.TabIndex = 0
        Label5.Text = "Game Paused."
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(714, 371)
        Controls.Add(Panel_Main)
        Controls.Add(Panel_Worlds)
        Controls.Add(Panel_PauseScreen)
        Controls.Add(PictureBox1)
        ForeColor = Color.White
        MinimumSize = New Size(730, 410)
        Name = "Form1"
        Text = "Minecraft: Visual Basic Edition"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel_Main.ResumeLayout(False)
        Panel_Worlds.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel_PauseScreen.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GameLoopTimer As Timer
    Friend WithEvents Panel_Main As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnQuitGame As Button
    Friend WithEvents btnOptions As Button
    Friend WithEvents btnPlaySingleplayer As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel_Worlds As Panel
    Friend WithEvents ListView1 As ListView
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnBackWorld As Button
    Friend WithEvents btnCloneWorld As Button
    Friend WithEvents btnLoadWorld As Button
    Friend WithEvents btnPlayWorld As Button
    Friend WithEvents btnCreateWorld As Button
    Friend WithEvents btnDeleteWorld As Button
    Friend WithEvents Panel_PauseScreen As Panel
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label5 As Label

End Class
