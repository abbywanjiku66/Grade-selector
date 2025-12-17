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
        lblgrade = New Label()
        txtgrade = New TextBox()
        btnGrade = New Button()
        lblgradingsystem = New Label()
        SuspendLayout()
        ' 
        ' lblgrade
        ' 
        lblgrade.AutoSize = True
        lblgrade.Location = New Point(43, 144)
        lblgrade.Margin = New Padding(4, 0, 4, 0)
        lblgrade.Name = "lblgrade"
        lblgrade.Size = New Size(212, 24)
        lblgrade.TabIndex = 0
        lblgrade.Text = "Enter student grade"
        ' 
        ' txtgrade
        ' 
        txtgrade.Location = New Point(294, 136)
        txtgrade.Margin = New Padding(4, 3, 4, 3)
        txtgrade.Name = "txtgrade"
        txtgrade.Size = New Size(263, 32)
        txtgrade.TabIndex = 1
        ' 
        ' btnGrade
        ' 
        btnGrade.Location = New Point(243, 259)
        btnGrade.Margin = New Padding(4, 3, 4, 3)
        btnGrade.Name = "btnGrade"
        btnGrade.Size = New Size(277, 64)
        btnGrade.TabIndex = 2
        btnGrade.Text = "Get grade"
        btnGrade.UseVisualStyleBackColor = True
        ' 
        ' lblgradingsystem
        ' 
        lblgradingsystem.AutoSize = True
        lblgradingsystem.Font = New Font("Tahoma", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblgradingsystem.Location = New Point(285, 19)
        lblgradingsystem.Name = "lblgradingsystem"
        lblgradingsystem.Size = New Size(476, 48)
        lblgradingsystem.TabIndex = 3
        lblgradingsystem.Text = "School grading system"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(13F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        BackgroundImage = My.Resources.Resources.download__6_
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1040, 432)
        Controls.Add(lblgradingsystem)
        Controls.Add(btnGrade)
        Controls.Add(txtgrade)
        Controls.Add(lblgrade)
        Font = New Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ForeColor = SystemColors.HotTrack
        Margin = New Padding(4, 3, 4, 3)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblgrade As Label
    Friend WithEvents txtgrade As TextBox
    Friend WithEvents btnGrade As Button
    Friend WithEvents lblgradingsystem As Label

End Class
