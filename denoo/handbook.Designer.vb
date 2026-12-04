<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class handbook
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
        Me.cmdback = New System.Windows.Forms.Button()
        Me.webViewHandbook = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.SuspendLayout()
        '
        'cmdback
        '
        Me.cmdback.BackColor = System.Drawing.Color.Aqua
        Me.cmdback.FlatAppearance.BorderSize = 0
        Me.cmdback.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdback.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdback.ForeColor = System.Drawing.Color.DimGray
        Me.cmdback.Location = New System.Drawing.Point(12, 12)
        Me.cmdback.Name = "cmdback"
        Me.cmdback.Size = New System.Drawing.Size(88, 36)
        Me.cmdback.TabIndex = 0
        Me.cmdback.Text = "Back"
        Me.cmdback.UseVisualStyleBackColor = False
        '
        'webViewHandbook
        '
        Me.webViewHandbook.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.webViewHandbook.Location = New System.Drawing.Point(12, 60)
        Me.webViewHandbook.Name = "webViewHandbook"
        Me.webViewHandbook.Size = New System.Drawing.Size(794, 400)
        Me.webViewHandbook.TabIndex = 1
        '
        'handbook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.ClientSize = New System.Drawing.Size(818, 472)
        Me.Controls.Add(Me.webViewHandbook)
        Me.Controls.Add(Me.cmdback)
        Me.Name = "handbook"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Staff Handbook"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdback As System.Windows.Forms.Button
    Friend WithEvents webViewHandbook As Microsoft.Web.WebView2.WinForms.WebView2
End Class
