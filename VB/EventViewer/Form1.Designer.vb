<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftBox1 = New Softelvdm.SftBoxNET.SftBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SftBox2 = New Softelvdm.SftBoxNET.SftBox()
        Me.CheckBlock = New System.Windows.Forms.CheckBox()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = New System.Windows.Forms.ColumnHeader()
        Me.ColumnValues = New System.Windows.Forms.ColumnHeader()
        CType(Me.SftBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(119, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&Fruit (type to search):"
        '
        'SftBox1
        '
        Me.SftBox1.Contents = CType(resources.GetObject("SftBox1.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox1.DropDownResizable = True
        Me.SftBox1.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox1.Location = New System.Drawing.Point(200, 12)
        Me.SftBox1.Name = "SftBox1"
        Me.SftBox1.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox1.Placeholder = "Type a fruit"
        Me.SftBox1.SearchMode = Softelvdm.SftBoxNET.SearchModeEnum.AutoComplete
        Me.SftBox1.Size = New System.Drawing.Size(300, 22)
        Me.SftBox1.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "C&ountry:"
        '
        'SftBox2
        '
        Me.SftBox2.Contents = CType(resources.GetObject("SftBox2.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox2.DropDownWidthMode = Softelvdm.SftBoxNET.DropDownWidthModeEnum.Optimal
        Me.SftBox2.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox2.Location = New System.Drawing.Point(200, 46)
        Me.SftBox2.Name = "SftBox2"
        Me.SftBox2.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox2.Size = New System.Drawing.Size(300, 22)
        Me.SftBox2.Style = Softelvdm.SftBoxNET.BoxStyleEnum.DropDownList
        Me.SftBox2.TabIndex = 3
        '
        'CheckBlock
        '
        Me.CheckBlock.AutoSize = True
        Me.CheckBlock.Location = New System.Drawing.Point(530, 15)
        Me.CheckBlock.Name = "CheckBlock"
        Me.CheckBlock.Size = New System.Drawing.Size(282, 17)
        Me.CheckBlock.TabIndex = 4
        Me.CheckBlock.Text = "&Block the dropdowns (DropDownOpening cancels them)"
        Me.CheckBlock.UseVisualStyleBackColor = True
        '
        'ButtonClear
        '
        Me.ButtonClear.Location = New System.Drawing.Point(12, 84)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(100, 25)
        Me.ButtonClear.TabIndex = 5
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'ListView1
        '
        Me.ListView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 120)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(876, 468)
        Me.ListView1.TabIndex = 6
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 280
        '
        'ColumnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 580
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.SftBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.SftBox2)
        Me.Controls.Add(Me.CheckBlock)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.ListView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftBox/NET 3.0 - Event Viewer"
        CType(Me.SftBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents SftBox1 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SftBox2 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents CheckBlock As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader

End Class
