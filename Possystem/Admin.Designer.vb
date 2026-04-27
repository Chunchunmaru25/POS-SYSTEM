<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin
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
        Me.components = New System.ComponentModel.Container()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dgv1 = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.price = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.itemname = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.itemid = New System.Windows.Forms.TextBox()
        Me.delete = New System.Windows.Forms.Button()
        Me.search = New System.Windows.Forms.Button()
        Me.edit = New System.Windows.Forms.Button()
        Me.save = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.category = New System.Windows.Forms.ComboBox()
        Me.printi = New System.Windows.Forms.Button()
        Me.crew = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DataSet1 = New Possystem.DataSet1()
        Me.DataSet1BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.transac = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.logout = New System.Windows.Forms.Button()
        CType(Me.dgv1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSet1BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label6.Location = New System.Drawing.Point(573, 285)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(76, 18)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Category"
        '
        'dgv1
        '
        Me.dgv1.AllowUserToAddRows = False
        Me.dgv1.AllowUserToDeleteRows = False
        Me.dgv1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv1.Location = New System.Drawing.Point(759, 60)
        Me.dgv1.Name = "dgv1"
        Me.dgv1.ReadOnly = True
        Me.dgv1.Size = New System.Drawing.Size(445, 465)
        Me.dgv1.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label1.Location = New System.Drawing.Point(588, 347)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 18)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Price"
        '
        'price
        '
        Me.price.Location = New System.Drawing.Point(536, 368)
        Me.price.Name = "price"
        Me.price.Size = New System.Drawing.Size(146, 20)
        Me.price.TabIndex = 13
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label4.Location = New System.Drawing.Point(412, 347)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(89, 18)
        Me.Label4.TabIndex = 20
        Me.Label4.Text = "Item Name"
        '
        'itemname
        '
        Me.itemname.Location = New System.Drawing.Point(380, 368)
        Me.itemname.Name = "itemname"
        Me.itemname.Size = New System.Drawing.Size(146, 20)
        Me.itemname.TabIndex = 19
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label5.Location = New System.Drawing.Point(426, 285)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 18)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Item ID"
        '
        'itemid
        '
        Me.itemid.Location = New System.Drawing.Point(380, 306)
        Me.itemid.Name = "itemid"
        Me.itemid.Size = New System.Drawing.Size(146, 20)
        Me.itemid.TabIndex = 17
        '
        'delete
        '
        Me.delete.BackColor = System.Drawing.Color.Bisque
        Me.delete.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.delete.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.delete.ForeColor = System.Drawing.Color.SaddleBrown
        Me.delete.Location = New System.Drawing.Point(614, 405)
        Me.delete.Name = "delete"
        Me.delete.Size = New System.Drawing.Size(68, 28)
        Me.delete.TabIndex = 23
        Me.delete.Text = "Delete"
        Me.delete.UseVisualStyleBackColor = False
        '
        'search
        '
        Me.search.BackColor = System.Drawing.Color.Bisque
        Me.search.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.search.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.search.ForeColor = System.Drawing.Color.SaddleBrown
        Me.search.Location = New System.Drawing.Point(458, 405)
        Me.search.Name = "search"
        Me.search.Size = New System.Drawing.Size(68, 28)
        Me.search.TabIndex = 24
        Me.search.Text = "Search"
        Me.search.UseVisualStyleBackColor = False
        '
        'edit
        '
        Me.edit.BackColor = System.Drawing.Color.Bisque
        Me.edit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.edit.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.edit.ForeColor = System.Drawing.Color.SaddleBrown
        Me.edit.Location = New System.Drawing.Point(536, 405)
        Me.edit.Name = "edit"
        Me.edit.Size = New System.Drawing.Size(68, 28)
        Me.edit.TabIndex = 25
        Me.edit.Text = "Edit"
        Me.edit.UseVisualStyleBackColor = False
        '
        'save
        '
        Me.save.BackColor = System.Drawing.Color.Bisque
        Me.save.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.save.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.save.ForeColor = System.Drawing.Color.SaddleBrown
        Me.save.Location = New System.Drawing.Point(380, 405)
        Me.save.Name = "save"
        Me.save.Size = New System.Drawing.Size(68, 28)
        Me.save.TabIndex = 26
        Me.save.Text = "Save"
        Me.save.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label7.Location = New System.Drawing.Point(925, 26)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(102, 31)
        Me.Label7.TabIndex = 27
        Me.Label7.Text = "ITEMS"
        '
        'category
        '
        Me.category.FormattingEnabled = True
        Me.category.Items.AddRange(New Object() {"Food", "Drink", "Addon"})
        Me.category.Location = New System.Drawing.Point(536, 306)
        Me.category.Name = "category"
        Me.category.Size = New System.Drawing.Size(146, 21)
        Me.category.TabIndex = 28
        '
        'printi
        '
        Me.printi.BackColor = System.Drawing.Color.Bisque
        Me.printi.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.printi.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.printi.ForeColor = System.Drawing.Color.SaddleBrown
        Me.printi.Location = New System.Drawing.Point(943, 531)
        Me.printi.Name = "printi"
        Me.printi.Size = New System.Drawing.Size(68, 28)
        Me.printi.TabIndex = 29
        Me.printi.Text = "Print"
        Me.printi.UseVisualStyleBackColor = False
        '
        'crew
        '
        Me.crew.BackColor = System.Drawing.Color.Bisque
        Me.crew.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.crew.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.crew.ForeColor = System.Drawing.Color.SaddleBrown
        Me.crew.Location = New System.Drawing.Point(853, 531)
        Me.crew.Name = "crew"
        Me.crew.Size = New System.Drawing.Size(84, 28)
        Me.crew.TabIndex = 30
        Me.crew.Text = "Crew Form"
        Me.crew.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label3.Font = New System.Drawing.Font("MV Boli", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.SandyBrown
        Me.Label3.Location = New System.Drawing.Point(530, 176)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 62)
        Me.Label3.TabIndex = 32
        Me.Label3.Text = "Breakfast" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Corner" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'DataSet1
        '
        Me.DataSet1.DataSetName = "DataSet1"
        Me.DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DataSet1BindingSource
        '
        Me.DataSet1BindingSource.DataSource = Me.DataSet1
        Me.DataSet1BindingSource.Position = 0
        '
        'transac
        '
        Me.transac.BackColor = System.Drawing.Color.Bisque
        Me.transac.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.transac.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.transac.ForeColor = System.Drawing.Color.SaddleBrown
        Me.transac.Location = New System.Drawing.Point(1017, 531)
        Me.transac.Name = "transac"
        Me.transac.Size = New System.Drawing.Size(84, 28)
        Me.transac.TabIndex = 33
        Me.transac.Text = "Transactions"
        Me.transac.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Possystem.My.Resources.Resources.toast
        Me.PictureBox1.Location = New System.Drawing.Point(427, 152)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(99, 86)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 31
        Me.PictureBox1.TabStop = False
        '
        'logout
        '
        Me.logout.BackColor = System.Drawing.Color.Bisque
        Me.logout.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.logout.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.logout.ForeColor = System.Drawing.Color.SaddleBrown
        Me.logout.Location = New System.Drawing.Point(1505, 619)
        Me.logout.Name = "logout"
        Me.logout.Size = New System.Drawing.Size(68, 28)
        Me.logout.TabIndex = 34
        Me.logout.Text = "Log Out "
        Me.logout.UseVisualStyleBackColor = False
        '
        'Admin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1585, 659)
        Me.Controls.Add(Me.logout)
        Me.Controls.Add(Me.transac)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.crew)
        Me.Controls.Add(Me.printi)
        Me.Controls.Add(Me.category)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.save)
        Me.Controls.Add(Me.edit)
        Me.Controls.Add(Me.search)
        Me.Controls.Add(Me.delete)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.itemname)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.itemid)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.price)
        Me.Controls.Add(Me.dgv1)
        Me.Controls.Add(Me.Label6)
        Me.Name = "Admin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Admin"
        CType(Me.dgv1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSet1BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents dgv1 As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents delete As System.Windows.Forms.Button
    Friend WithEvents search As System.Windows.Forms.Button
    Friend WithEvents edit As System.Windows.Forms.Button
    Friend WithEvents save As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents printi As System.Windows.Forms.Button
    Friend WithEvents crew As System.Windows.Forms.Button
    Public WithEvents price As System.Windows.Forms.TextBox
    Public WithEvents itemname As System.Windows.Forms.TextBox
    Public WithEvents itemid As System.Windows.Forms.TextBox
    Public WithEvents category As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents DataSet1BindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DataSet1 As Possystem.DataSet1
    Friend WithEvents transac As System.Windows.Forms.Button
    Friend WithEvents logout As System.Windows.Forms.Button

End Class
