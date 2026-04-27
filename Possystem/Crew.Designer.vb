<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Crewform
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
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.order = New System.Windows.Forms.TextBox()
        Me.dgv2 = New System.Windows.Forms.DataGridView()
        Me.dgv1 = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.additem = New System.Windows.Forms.Button()
        Me.selectitem = New System.Windows.Forms.Button()
        Me.editorder = New System.Windows.Forms.Button()
        Me.removeitem = New System.Windows.Forms.Button()
        Me.Q = New System.Windows.Forms.Label()
        Me.quantity = New System.Windows.Forms.TextBox()
        Me.printo = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.datetime = New System.Windows.Forms.DateTimePicker()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.out = New System.Windows.Forms.Button()
        Me.logout2 = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.transacid = New System.Windows.Forms.TextBox()
        CType(Me.dgv2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label7.Location = New System.Drawing.Point(369, 24)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(102, 31)
        Me.Label7.TabIndex = 42
        Me.Label7.Text = "ITEMS"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label1.Location = New System.Drawing.Point(1009, 236)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 18)
        Me.Label1.TabIndex = 33
        Me.Label1.Text = "Item ID"
        '
        'order
        '
        Me.order.Location = New System.Drawing.Point(968, 257)
        Me.order.Name = "order"
        Me.order.Size = New System.Drawing.Size(142, 20)
        Me.order.TabIndex = 32
        '
        'dgv2
        '
        Me.dgv2.AllowUserToAddRows = False
        Me.dgv2.AllowUserToDeleteRows = False
        Me.dgv2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv2.Location = New System.Drawing.Point(670, 384)
        Me.dgv2.Name = "dgv2"
        Me.dgv2.ReadOnly = True
        Me.dgv2.Size = New System.Drawing.Size(881, 259)
        Me.dgv2.TabIndex = 31
        '
        'dgv1
        '
        Me.dgv1.AllowUserToAddRows = False
        Me.dgv1.AllowUserToDeleteRows = False
        Me.dgv1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv1.Location = New System.Drawing.Point(200, 58)
        Me.dgv1.Name = "dgv1"
        Me.dgv1.ReadOnly = True
        Me.dgv1.Size = New System.Drawing.Size(443, 619)
        Me.dgv1.TabIndex = 45
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label2.Location = New System.Drawing.Point(973, 347)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(137, 31)
        Me.Label2.TabIndex = 46
        Me.Label2.Text = "ORDERS"
        '
        'additem
        '
        Me.additem.BackColor = System.Drawing.Color.Bisque
        Me.additem.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.additem.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.additem.ForeColor = System.Drawing.Color.SaddleBrown
        Me.additem.Location = New System.Drawing.Point(894, 295)
        Me.additem.Name = "additem"
        Me.additem.Size = New System.Drawing.Size(68, 28)
        Me.additem.TabIndex = 47
        Me.additem.Text = "Add"
        Me.additem.UseVisualStyleBackColor = False
        '
        'selectitem
        '
        Me.selectitem.BackColor = System.Drawing.Color.Bisque
        Me.selectitem.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.selectitem.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.selectitem.ForeColor = System.Drawing.Color.SaddleBrown
        Me.selectitem.Location = New System.Drawing.Point(968, 295)
        Me.selectitem.Name = "selectitem"
        Me.selectitem.Size = New System.Drawing.Size(68, 28)
        Me.selectitem.TabIndex = 48
        Me.selectitem.Text = "Select"
        Me.selectitem.UseVisualStyleBackColor = False
        '
        'editorder
        '
        Me.editorder.BackColor = System.Drawing.Color.Bisque
        Me.editorder.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.editorder.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.editorder.ForeColor = System.Drawing.Color.SaddleBrown
        Me.editorder.Location = New System.Drawing.Point(1042, 295)
        Me.editorder.Name = "editorder"
        Me.editorder.Size = New System.Drawing.Size(68, 28)
        Me.editorder.TabIndex = 49
        Me.editorder.Text = "Edit"
        Me.editorder.UseVisualStyleBackColor = False
        '
        'removeitem
        '
        Me.removeitem.BackColor = System.Drawing.Color.Bisque
        Me.removeitem.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.removeitem.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.removeitem.ForeColor = System.Drawing.Color.SaddleBrown
        Me.removeitem.Location = New System.Drawing.Point(1116, 295)
        Me.removeitem.Name = "removeitem"
        Me.removeitem.Size = New System.Drawing.Size(68, 28)
        Me.removeitem.TabIndex = 50
        Me.removeitem.Text = "Remove"
        Me.removeitem.UseVisualStyleBackColor = False
        '
        'Q
        '
        Me.Q.AutoSize = True
        Me.Q.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Q.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Q.Location = New System.Drawing.Point(1151, 236)
        Me.Q.Name = "Q"
        Me.Q.Size = New System.Drawing.Size(70, 18)
        Me.Q.TabIndex = 52
        Me.Q.Text = "Quantity"
        '
        'quantity
        '
        Me.quantity.Location = New System.Drawing.Point(1116, 257)
        Me.quantity.Name = "quantity"
        Me.quantity.Size = New System.Drawing.Size(142, 20)
        Me.quantity.TabIndex = 51
        '
        'printo
        '
        Me.printo.BackColor = System.Drawing.Color.Bisque
        Me.printo.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.printo.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.printo.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.printo.ForeColor = System.Drawing.Color.SaddleBrown
        Me.printo.Location = New System.Drawing.Point(1007, 649)
        Me.printo.Name = "printo"
        Me.printo.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.printo.Size = New System.Drawing.Size(68, 28)
        Me.printo.TabIndex = 53
        Me.printo.Text = "Print"
        Me.printo.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label3.Font = New System.Drawing.Font("MV Boli", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label3.Location = New System.Drawing.Point(1036, 135)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 62)
        Me.Label3.TabIndex = 55
        Me.Label3.Text = "Breakfast" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Corner" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'datetime
        '
        Me.datetime.Location = New System.Drawing.Point(1215, 358)
        Me.datetime.Name = "datetime"
        Me.datetime.Size = New System.Drawing.Size(198, 20)
        Me.datetime.TabIndex = 56
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Possystem.My.Resources.Resources.toast
        Me.PictureBox1.Location = New System.Drawing.Point(933, 111)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(99, 86)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 54
        Me.PictureBox1.TabStop = False
        '
        'out
        '
        Me.out.BackColor = System.Drawing.Color.Bisque
        Me.out.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.out.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.out.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.out.ForeColor = System.Drawing.Color.SaddleBrown
        Me.out.Location = New System.Drawing.Point(1550, 674)
        Me.out.Name = "out"
        Me.out.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.out.Size = New System.Drawing.Size(68, 28)
        Me.out.TabIndex = 58
        Me.out.Text = "Close"
        Me.out.UseVisualStyleBackColor = False
        '
        'logout2
        '
        Me.logout2.BackColor = System.Drawing.Color.Bisque
        Me.logout2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.logout2.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.logout2.ForeColor = System.Drawing.Color.SaddleBrown
        Me.logout2.Location = New System.Drawing.Point(1550, 674)
        Me.logout2.Name = "logout2"
        Me.logout2.Size = New System.Drawing.Size(68, 28)
        Me.logout2.TabIndex = 59
        Me.logout2.Text = "Log Out "
        Me.logout2.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label4.Location = New System.Drawing.Point(834, 236)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(109, 18)
        Me.Label4.TabIndex = 61
        Me.Label4.Text = "Transation ID"
        '
        'transacid
        '
        Me.transacid.Location = New System.Drawing.Point(820, 257)
        Me.transacid.Name = "transacid"
        Me.transacid.Size = New System.Drawing.Size(142, 20)
        Me.transacid.TabIndex = 60
        '
        'Crewform
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ClientSize = New System.Drawing.Size(1630, 714)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.transacid)
        Me.Controls.Add(Me.out)
        Me.Controls.Add(Me.datetime)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.printo)
        Me.Controls.Add(Me.Q)
        Me.Controls.Add(Me.quantity)
        Me.Controls.Add(Me.removeitem)
        Me.Controls.Add(Me.editorder)
        Me.Controls.Add(Me.selectitem)
        Me.Controls.Add(Me.additem)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgv1)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.order)
        Me.Controls.Add(Me.dgv2)
        Me.Controls.Add(Me.logout2)
        Me.DoubleBuffered = True
        Me.Name = "Crewform"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Crew"
        CType(Me.dgv2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents order As System.Windows.Forms.TextBox
    Friend WithEvents dgv2 As System.Windows.Forms.DataGridView
    Friend WithEvents dgv1 As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents additem As System.Windows.Forms.Button
    Friend WithEvents selectitem As System.Windows.Forms.Button
    Friend WithEvents editorder As System.Windows.Forms.Button
    Friend WithEvents removeitem As System.Windows.Forms.Button
    Friend WithEvents Q As System.Windows.Forms.Label
    Friend WithEvents quantity As System.Windows.Forms.TextBox
    Friend WithEvents printo As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents datetime As System.Windows.Forms.DateTimePicker
    Friend WithEvents out As System.Windows.Forms.Button
    Friend WithEvents logout2 As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents transacid As System.Windows.Forms.TextBox
End Class
