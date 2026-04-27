<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Archive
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
        Me.dgv3 = New System.Windows.Forms.DataGridView()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.transacremove = New System.Windows.Forms.Button()
        Me.transacprint = New System.Windows.Forms.Button()
        Me.transacsearch = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.transac = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.out2 = New System.Windows.Forms.Button()
        CType(Me.dgv3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv3
        '
        Me.dgv3.AllowUserToAddRows = False
        Me.dgv3.AllowUserToDeleteRows = False
        Me.dgv3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgv3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv3.Location = New System.Drawing.Point(76, 68)
        Me.dgv3.Name = "dgv3"
        Me.dgv3.ReadOnly = True
        Me.dgv3.Size = New System.Drawing.Size(843, 619)
        Me.dgv3.TabIndex = 47
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label7.Location = New System.Drawing.Point(374, 34)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(241, 31)
        Me.Label7.TabIndex = 46
        Me.Label7.Text = "TRANSACTIONS"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label3.Font = New System.Drawing.Font("MV Boli", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label3.Location = New System.Drawing.Point(1101, 274)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 62)
        Me.Label3.TabIndex = 65
        Me.Label3.Text = "Breakfast" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Corner" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'transacremove
        '
        Me.transacremove.BackColor = System.Drawing.Color.Bisque
        Me.transacremove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.transacremove.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.transacremove.ForeColor = System.Drawing.Color.SaddleBrown
        Me.transacremove.Location = New System.Drawing.Point(1080, 438)
        Me.transacremove.Name = "transacremove"
        Me.transacremove.Size = New System.Drawing.Size(68, 28)
        Me.transacremove.TabIndex = 61
        Me.transacremove.Text = "Remove"
        Me.transacremove.UseVisualStyleBackColor = False
        '
        'transacprint
        '
        Me.transacprint.BackColor = System.Drawing.Color.Bisque
        Me.transacprint.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.transacprint.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.transacprint.ForeColor = System.Drawing.Color.SaddleBrown
        Me.transacprint.Location = New System.Drawing.Point(1154, 438)
        Me.transacprint.Name = "transacprint"
        Me.transacprint.Size = New System.Drawing.Size(68, 28)
        Me.transacprint.TabIndex = 60
        Me.transacprint.Text = "Print"
        Me.transacprint.UseVisualStyleBackColor = False
        '
        'transacsearch
        '
        Me.transacsearch.BackColor = System.Drawing.Color.Bisque
        Me.transacsearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.transacsearch.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.transacsearch.ForeColor = System.Drawing.Color.SaddleBrown
        Me.transacsearch.Location = New System.Drawing.Point(1006, 438)
        Me.transacsearch.Name = "transacsearch"
        Me.transacsearch.Size = New System.Drawing.Size(68, 28)
        Me.transacsearch.TabIndex = 59
        Me.transacsearch.Text = "Search"
        Me.transacsearch.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label1.Location = New System.Drawing.Point(1056, 378)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(118, 18)
        Me.Label1.TabIndex = 57
        Me.Label1.Text = "Transaction ID"
        '
        'transac
        '
        Me.transac.Location = New System.Drawing.Point(993, 399)
        Me.transac.Name = "transac"
        Me.transac.Size = New System.Drawing.Size(243, 20)
        Me.transac.TabIndex = 56
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Possystem.My.Resources.Resources.toast
        Me.PictureBox1.Location = New System.Drawing.Point(998, 250)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(99, 86)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 64
        Me.PictureBox1.TabStop = False
        '
        'out2
        '
        Me.out2.BackColor = System.Drawing.Color.Bisque
        Me.out2.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.out2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.out2.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.out2.ForeColor = System.Drawing.Color.SaddleBrown
        Me.out2.Location = New System.Drawing.Point(1524, 677)
        Me.out2.Name = "out2"
        Me.out2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.out2.Size = New System.Drawing.Size(68, 28)
        Me.out2.TabIndex = 66
        Me.out2.Text = "Close"
        Me.out2.UseVisualStyleBackColor = False
        '
        'Archive
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1604, 717)
        Me.Controls.Add(Me.out2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.transacremove)
        Me.Controls.Add(Me.transacprint)
        Me.Controls.Add(Me.transacsearch)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.transac)
        Me.Controls.Add(Me.dgv3)
        Me.Controls.Add(Me.Label7)
        Me.Name = "Archive"
        Me.Text = "Archive"
        CType(Me.dgv3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgv3 As System.Windows.Forms.DataGridView
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents transacremove As System.Windows.Forms.Button
    Friend WithEvents transacprint As System.Windows.Forms.Button
    Friend WithEvents transacsearch As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents transac As System.Windows.Forms.TextBox
    Friend WithEvents out2 As System.Windows.Forms.Button
End Class
