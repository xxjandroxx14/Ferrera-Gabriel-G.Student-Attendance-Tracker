<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lstStudents = New System.Windows.Forms.ListBox()
        Me.btnMarkPresent = New System.Windows.Forms.Button()
        Me.btnMarkAbsent = New System.Windows.Forms.Button()
        Me.btnShowRecords = New System.Windows.Forms.Button()
        Me.lstAttendance = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'lstStudents
        '
        Me.lstStudents.FormattingEnabled = True
        Me.lstStudents.Location = New System.Drawing.Point(273, 75)
        Me.lstStudents.Name = "lstStudents"
        Me.lstStudents.Size = New System.Drawing.Size(120, 95)
        Me.lstStudents.TabIndex = 0
        '
        'btnMarkPresent
        '
        Me.btnMarkPresent.Location = New System.Drawing.Point(410, 312)
        Me.btnMarkPresent.Name = "btnMarkPresent"
        Me.btnMarkPresent.Size = New System.Drawing.Size(89, 23)
        Me.btnMarkPresent.TabIndex = 1
        Me.btnMarkPresent.Text = "MarkPresent"
        Me.btnMarkPresent.UseVisualStyleBackColor = True
        '
        'btnMarkAbsent
        '
        Me.btnMarkAbsent.Location = New System.Drawing.Point(410, 341)
        Me.btnMarkAbsent.Name = "btnMarkAbsent"
        Me.btnMarkAbsent.Size = New System.Drawing.Size(89, 23)
        Me.btnMarkAbsent.TabIndex = 2
        Me.btnMarkAbsent.Text = "Mark Absent"
        Me.btnMarkAbsent.UseVisualStyleBackColor = True
        '
        'btnShowRecords
        '
        Me.btnShowRecords.Location = New System.Drawing.Point(410, 380)
        Me.btnShowRecords.Name = "btnShowRecords"
        Me.btnShowRecords.Size = New System.Drawing.Size(106, 23)
        Me.btnShowRecords.TabIndex = 3
        Me.btnShowRecords.Text = "ShowAttendance"
        Me.btnShowRecords.UseVisualStyleBackColor = True
        '
        'lstAttendance
        '
        Me.lstAttendance.FormattingEnabled = True
        Me.lstAttendance.Location = New System.Drawing.Point(476, 75)
        Me.lstAttendance.Name = "lstAttendance"
        Me.lstAttendance.Size = New System.Drawing.Size(120, 95)
        Me.lstAttendance.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lstAttendance)
        Me.Controls.Add(Me.btnShowRecords)
        Me.Controls.Add(Me.btnMarkAbsent)
        Me.Controls.Add(Me.btnMarkPresent)
        Me.Controls.Add(Me.lstStudents)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstStudents As ListBox
    Friend WithEvents btnMarkPresent As Button
    Friend WithEvents btnMarkAbsent As Button
    Friend WithEvents btnShowRecords As Button
    Friend WithEvents lstAttendance As ListBox
End Class
