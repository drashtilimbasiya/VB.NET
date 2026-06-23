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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        TextBox1 = New TextBox()
        RadioButton1 = New RadioButton()
        Label2 = New Label()
        RadioButton2 = New RadioButton()
        RadioButton3 = New RadioButton()
        Label3 = New Label()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        Label4 = New Label()
        ComboBox1 = New ComboBox()
        Label5 = New Label()
        ListBox1 = New ListBox()
        Label6 = New Label()
        CheckedListBox1 = New CheckedListBox()
        Label7 = New Label()
        PictureBox1 = New PictureBox()
        DateTimePicker1 = New DateTimePicker()
        ToolTip1 = New ToolTip(components)
        RichTextBox1 = New RichTextBox()
        MaskedTextBox1 = New MaskedTextBox()
        NotifyIcon1 = New NotifyIcon(components)
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 34)
        Label1.Name = "Label1"
        Label1.Size = New Size(59, 25)
        Label1.TabIndex = 0
        Label1.Text = "Name"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(90, 31)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(150, 31)
        TextBox1.TabIndex = 1
        ToolTip1.SetToolTip(TextBox1, "Enter your name:")
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(94, 82)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(67, 29)
        RadioButton1.TabIndex = 2
        RadioButton1.TabStop = True
        RadioButton1.Text = "Red"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 84)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 25)
        Label2.TabIndex = 3
        Label2.Text = "Color"
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(246, 84)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(83, 29)
        RadioButton2.TabIndex = 4
        RadioButton2.TabStop = True
        RadioButton2.Text = "Green"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Location = New Point(398, 84)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(70, 29)
        RadioButton3.TabIndex = 5
        RadioButton3.TabStop = True
        RadioButton3.Text = "Blue"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 137)
        Label3.Name = "Label3"
        Label3.Size = New Size(67, 25)
        Label3.TabIndex = 6
        Label3.Text = "Course"
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(90, 137)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(71, 29)
        CheckBox1.TabIndex = 7
        CheckBox1.Text = "BCA"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(246, 133)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(70, 29)
        CheckBox2.TabIndex = 8
        CheckBox2.Text = "BBA"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(398, 133)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(89, 29)
        CheckBox3.TabIndex = 9
        CheckBox3.Text = "BCOM"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 185)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 25)
        Label4.TabIndex = 10
        Label4.Text = "City"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Surat", "Vadodara", "Ahmedabad", "Vapi", "Kim"})
        ComboBox1.Location = New Point(90, 177)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(182, 33)
        ComboBox1.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(12, 232)
        Label5.Name = "Label5"
        Label5.Size = New Size(51, 25)
        Label5.TabIndex = 12
        Label5.Text = "Days"
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        ListBox1.Items.AddRange(New Object() {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"})
        ListBox1.Location = New Point(90, 232)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(166, 79)
        ListBox1.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 335)
        Label6.Name = "Label6"
        Label6.Size = New Size(51, 25)
        Label6.TabIndex = 14
        Label6.Text = "Days"
        ' 
        ' CheckedListBox1
        ' 
        CheckedListBox1.FormattingEnabled = True
        CheckedListBox1.Items.AddRange(New Object() {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"})
        CheckedListBox1.Location = New Point(90, 326)
        CheckedListBox1.Name = "CheckedListBox1"
        CheckedListBox1.Size = New Size(182, 88)
        CheckedListBox1.TabIndex = 15
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Cursor = Cursors.SizeNESW
        Label7.Location = New Point(657, 37)
        Label7.Name = "Label7"
        Label7.Size = New Size(62, 25)
        Label7.TabIndex = 16
        Label7.Text = "Image"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(738, 38)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(274, 149)
        PictureBox1.TabIndex = 17
        PictureBox1.TabStop = False
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Cursor = Cursors.SizeNESW
        DateTimePicker1.Location = New Point(398, 197)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(300, 31)
        DateTimePicker1.TabIndex = 18
        DateTimePicker1.TabStop = False
        DateTimePicker1.Value = New Date(2026, 1, 9, 0, 0, 0, 0)
        ' 
        ' ToolTip1
        ' 
        ToolTip1.ToolTipIcon = ToolTipIcon.Info
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.Location = New Point(398, 243)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(300, 144)
        RichTextBox1.TabIndex = 19
        RichTextBox1.Text = ""
        ' 
        ' MaskedTextBox1
        ' 
        MaskedTextBox1.BeepOnError = True
        MaskedTextBox1.Location = New Point(738, 199)
        MaskedTextBox1.Mask = "00:00"
        MaskedTextBox1.Name = "MaskedTextBox1"
        MaskedTextBox1.Size = New Size(274, 31)
        MaskedTextBox1.TabIndex = 20
        MaskedTextBox1.ValidatingType = GetType(Date)
        ' 
        ' NotifyIcon1
        ' 
        NotifyIcon1.Icon = CType(resources.GetObject("NotifyIcon1.Icon"), Icon)
        NotifyIcon1.Text = "NotifyIcon1"
        NotifyIcon1.Visible = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        ClientSize = New Size(1264, 806)
        Controls.Add(MaskedTextBox1)
        Controls.Add(RichTextBox1)
        Controls.Add(DateTimePicker1)
        Controls.Add(PictureBox1)
        Controls.Add(Label7)
        Controls.Add(CheckedListBox1)
        Controls.Add(Label6)
        Controls.Add(ListBox1)
        Controls.Add(Label5)
        Controls.Add(ComboBox1)
        Controls.Add(Label4)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(Label3)
        Controls.Add(RadioButton3)
        Controls.Add(RadioButton2)
        Controls.Add(Label2)
        Controls.Add(RadioButton1)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        ForeColor = Color.Black
        Name = "Form1"
        Text = "Form1"
        TopMost = True
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Label6 As Label
    Friend WithEvents CheckedListBox1 As CheckedListBox
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents RichTextBox1 As RichTextBox

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

    End Sub

    Friend WithEvents MaskedTextBox1 As MaskedTextBox
    Friend WithEvents NotifyIcon1 As NotifyIcon

    Private Sub NotifyIcon1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        NotifyIcon1.Visible = True
        NotifyIcon1.ShowBalloonTip(5000)

        If Me.WindowState = FormWindowState.Minimized Then
            Me.ShowInTaskbar = False
        End If
    End Sub

    Private Sub NotifyIcon1_DoubleClick(sender As Object, e As EventArgs) Handles NotifyIcon1.DoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Normal
        Me.ShowInTaskbar = True
    End Sub
End Class
