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
        Me.GroupBoxes = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftBox1 = New Softelvdm.SftBoxNET.SftBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SftBox2 = New Softelvdm.SftBoxNET.SftBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.SftBox3 = New Softelvdm.SftBoxNET.SftBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SftBox4 = New Softelvdm.SftBoxNET.SftBox()
        Me.LabelPreview = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SftBox5 = New Softelvdm.SftBoxNET.SftBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.SftBox6 = New Softelvdm.SftBoxNET.SftBox()
        Me.LabelOrder = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.SftBox7 = New Softelvdm.SftBoxNET.SftBox()
        Me.LabelBoxes = New System.Windows.Forms.Label()
        Me.GroupOptions = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ComboSearch = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ComboAlignment = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ComboPosition = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ComboNumbering = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ComboHighContrast = New System.Windows.Forms.ComboBox()
        Me.CheckHeaders = New System.Windows.Forms.CheckBox()
        Me.CheckResizable = New System.Windows.Forms.CheckBox()
        Me.CheckHotTrack = New System.Windows.Forms.CheckBox()
        Me.CheckDropOnFocus = New System.Windows.Forms.CheckBox()
        Me.GroupBoxes.SuspendLayout()
        CType(Me.SftBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupOptions.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBoxes
        '
        Me.GroupBoxes.Controls.Add(Me.Label1)
        Me.GroupBoxes.Controls.Add(Me.SftBox1)
        Me.GroupBoxes.Controls.Add(Me.Label2)
        Me.GroupBoxes.Controls.Add(Me.SftBox2)
        Me.GroupBoxes.Controls.Add(Me.Label3)
        Me.GroupBoxes.Controls.Add(Me.SftBox3)
        Me.GroupBoxes.Controls.Add(Me.Label4)
        Me.GroupBoxes.Controls.Add(Me.SftBox4)
        Me.GroupBoxes.Controls.Add(Me.LabelPreview)
        Me.GroupBoxes.Controls.Add(Me.Label5)
        Me.GroupBoxes.Controls.Add(Me.SftBox5)
        Me.GroupBoxes.Controls.Add(Me.Label6)
        Me.GroupBoxes.Controls.Add(Me.SftBox6)
        Me.GroupBoxes.Controls.Add(Me.LabelOrder)
        Me.GroupBoxes.Controls.Add(Me.Label7)
        Me.GroupBoxes.Controls.Add(Me.SftBox7)
        Me.GroupBoxes.Location = New System.Drawing.Point(12, 12)
        Me.GroupBoxes.Name = "GroupBoxes"
        Me.GroupBoxes.Size = New System.Drawing.Size(560, 460)
        Me.GroupBoxes.TabIndex = 0
        Me.GroupBoxes.TabStop = False
        Me.GroupBoxes.Text = "SftBox combo boxes"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&Country (columns):"
        '
        'SftBox1
        '
        Me.SftBox1.Contents = CType(resources.GetObject("SftBox1.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox1.DropDownWidthMode = Softelvdm.SftBoxNET.DropDownWidthModeEnum.Optimal
        Me.SftBox1.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox1.Location = New System.Drawing.Point(150, 25)
        Me.SftBox1.Name = "SftBox1"
        Me.SftBox1.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox1.Size = New System.Drawing.Size(390, 22)
        Me.SftBox1.Style = Softelvdm.SftBoxNET.BoxStyleEnum.DropDownList
        Me.SftBox1.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(113, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "C&ategory (hierarchy):"
        '
        'SftBox2
        '
        Me.SftBox2.Contents = CType(resources.GetObject("SftBox2.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox2.DropDownItems = 12
        Me.SftBox2.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox2.Location = New System.Drawing.Point(150, 59)
        Me.SftBox2.Name = "SftBox2"
        Me.SftBox2.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox2.SearchMode = Softelvdm.SftBoxNET.SearchModeEnum.AutoComplete
        Me.SftBox2.Size = New System.Drawing.Size(390, 22)
        Me.SftBox2.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 97)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(31, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "&Font:"
        '
        'SftBox3
        '
        Me.SftBox3.Contents = CType(resources.GetObject("SftBox3.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox3.DropDownItems = 12
        Me.SftBox3.DropDownResizable = True
        Me.SftBox3.DropDownWidth = 300
        Me.SftBox3.DropDownWidthMode = Softelvdm.SftBoxNET.DropDownWidthModeEnum.Fixed
        Me.SftBox3.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox3.Location = New System.Drawing.Point(150, 93)
        Me.SftBox3.Name = "SftBox3"
        Me.SftBox3.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox3.SelectionDisplay = Softelvdm.SftBoxNET.SelectionDisplayEnum.Text
        Me.SftBox3.Size = New System.Drawing.Size(250, 22)
        Me.SftBox3.Style = Softelvdm.SftBoxNET.BoxStyleEnum.DropDownList
        Me.SftBox3.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(412, 97)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(30, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Si&ze:"
        '
        'SftBox4
        '
        Me.SftBox4.Contents = CType(resources.GetObject("SftBox4.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox4.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox4.Location = New System.Drawing.Point(450, 93)
        Me.SftBox4.Name = "SftBox4"
        Me.SftBox4.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox4.Size = New System.Drawing.Size(90, 22)
        Me.SftBox4.TabIndex = 7
        Me.SftBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabelPreview
        '
        Me.LabelPreview.Location = New System.Drawing.Point(150, 121)
        Me.LabelPreview.Name = "LabelPreview"
        Me.LabelPreview.Size = New System.Drawing.Size(390, 40)
        Me.LabelPreview.TabIndex = 8
        Me.LabelPreview.Text = "AaBbCcXxYyZz 0123"
        Me.LabelPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 175)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "C&ity (filter):"
        '
        'SftBox5
        '
        Me.SftBox5.Contents = CType(resources.GetObject("SftBox5.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox5.DropDownItems = 10
        Me.SftBox5.DropOnInput = True
        Me.SftBox5.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox5.Location = New System.Drawing.Point(150, 171)
        Me.SftBox5.Name = "SftBox5"
        Me.SftBox5.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox5.Placeholder = "Type part of a city name"
        Me.SftBox5.SearchMode = Softelvdm.SftBoxNET.SearchModeEnum.Filter
        Me.SftBox5.ShowClearButton = True
        Me.SftBox5.Size = New System.Drawing.Size(390, 22)
        Me.SftBox5.TabIndex = 10
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 209)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(90, 13)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "&Lookup (bound):"
        '
        'SftBox6
        '
        Me.SftBox6.Contents = CType(resources.GetObject("SftBox6.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox6.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox6.Location = New System.Drawing.Point(150, 205)
        Me.SftBox6.Name = "SftBox6"
        Me.SftBox6.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox6.Size = New System.Drawing.Size(390, 22)
        Me.SftBox6.Style = Softelvdm.SftBoxNET.BoxStyleEnum.DropDownList
        Me.SftBox6.TabIndex = 12
        '
        'LabelOrder
        '
        Me.LabelOrder.AutoSize = True
        Me.LabelOrder.Location = New System.Drawing.Point(150, 233)
        Me.LabelOrder.Name = "LabelOrder"
        Me.LabelOrder.Size = New System.Drawing.Size(96, 13)
        Me.LabelOrder.TabIndex = 13
        Me.LabelOrder.Text = "order.CountryId = "
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(12, 263)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(73, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "&Simple (tasks):"
        '
        'SftBox7
        '
        Me.SftBox7.Contents = CType(resources.GetObject("SftBox7.Contents"), Softelvdm.SftBoxNET.ContentsClass)
        Me.SftBox7.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch
        Me.SftBox7.Location = New System.Drawing.Point(150, 259)
        Me.SftBox7.Name = "SftBox7"
        Me.SftBox7.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch
        Me.SftBox7.Size = New System.Drawing.Size(390, 180)
        Me.SftBox7.Style = Softelvdm.SftBoxNET.BoxStyleEnum.Simple
        Me.SftBox7.TabIndex = 15
        '
        'LabelBoxes
        '
        Me.LabelBoxes.Location = New System.Drawing.Point(12, 480)
        Me.LabelBoxes.Name = "LabelBoxes"
        Me.LabelBoxes.Size = New System.Drawing.Size(956, 30)
        Me.LabelBoxes.TabIndex = 1
        Me.LabelBoxes.Text = "The list of every SftBox combo box can have columns with headers, images, a hierarchy, check boxes and row numbers. Type into a combo box to search its list; F4 or Alt+Down opens the dropdown."
        '
        'GroupOptions
        '
        Me.GroupOptions.Controls.Add(Me.Label8)
        Me.GroupOptions.Controls.Add(Me.ComboSearch)
        Me.GroupOptions.Controls.Add(Me.Label9)
        Me.GroupOptions.Controls.Add(Me.ComboAlignment)
        Me.GroupOptions.Controls.Add(Me.Label10)
        Me.GroupOptions.Controls.Add(Me.ComboPosition)
        Me.GroupOptions.Controls.Add(Me.Label11)
        Me.GroupOptions.Controls.Add(Me.ComboNumbering)
        Me.GroupOptions.Controls.Add(Me.Label12)
        Me.GroupOptions.Controls.Add(Me.ComboDarkMode)
        Me.GroupOptions.Controls.Add(Me.Label13)
        Me.GroupOptions.Controls.Add(Me.ComboHighContrast)
        Me.GroupOptions.Controls.Add(Me.CheckHeaders)
        Me.GroupOptions.Controls.Add(Me.CheckResizable)
        Me.GroupOptions.Controls.Add(Me.CheckHotTrack)
        Me.GroupOptions.Controls.Add(Me.CheckDropOnFocus)
        Me.GroupOptions.Location = New System.Drawing.Point(584, 12)
        Me.GroupOptions.Name = "GroupOptions"
        Me.GroupOptions.Size = New System.Drawing.Size(384, 460)
        Me.GroupOptions.TabIndex = 2
        Me.GroupOptions.TabStop = False
        Me.GroupOptions.Text = "Options"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 29)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(103, 13)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Searc&h mode (City):"
        '
        'ComboSearch
        '
        Me.ComboSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboSearch.FormattingEnabled = True
        Me.ComboSearch.Location = New System.Drawing.Point(160, 25)
        Me.ComboSearch.Name = "ComboSearch"
        Me.ComboSearch.Size = New System.Drawing.Size(200, 21)
        Me.ComboSearch.TabIndex = 1
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 63)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(105, 13)
        Me.Label9.TabIndex = 2
        Me.Label9.Text = "Dropdown alig&nment:"
        '
        'ComboAlignment
        '
        Me.ComboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboAlignment.FormattingEnabled = True
        Me.ComboAlignment.Location = New System.Drawing.Point(160, 59)
        Me.ComboAlignment.Name = "ComboAlignment"
        Me.ComboAlignment.Size = New System.Drawing.Size(200, 21)
        Me.ComboAlignment.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(12, 97)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(97, 13)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "Dropdown &position:"
        '
        'ComboPosition
        '
        Me.ComboPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboPosition.FormattingEnabled = True
        Me.ComboPosition.Location = New System.Drawing.Point(160, 93)
        Me.ComboPosition.Name = "ComboPosition"
        Me.ComboPosition.Size = New System.Drawing.Size(200, 21)
        Me.ComboPosition.TabIndex = 5
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(12, 131)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(103, 13)
        Me.Label11.TabIndex = 6
        Me.Label11.Text = "&Row numbers (tasks):"
        '
        'ComboNumbering
        '
        Me.ComboNumbering.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboNumbering.FormattingEnabled = True
        Me.ComboNumbering.Location = New System.Drawing.Point(160, 127)
        Me.ComboNumbering.Name = "ComboNumbering"
        Me.ComboNumbering.Size = New System.Drawing.Size(200, 21)
        Me.ComboNumbering.TabIndex = 7
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(12, 165)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(60, 13)
        Me.Label12.TabIndex = 8
        Me.Label12.Text = "&Dark mode:"
        '
        'ComboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(160, 161)
        Me.ComboDarkMode.Name = "ComboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(200, 21)
        Me.ComboDarkMode.TabIndex = 9
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(12, 199)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(74, 13)
        Me.Label13.TabIndex = 10
        Me.Label13.Text = "Hi&gh contrast:"
        '
        'ComboHighContrast
        '
        Me.ComboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHighContrast.FormattingEnabled = True
        Me.ComboHighContrast.Location = New System.Drawing.Point(160, 195)
        Me.ComboHighContrast.Name = "ComboHighContrast"
        Me.ComboHighContrast.Size = New System.Drawing.Size(200, 21)
        Me.ComboHighContrast.TabIndex = 11
        '
        'CheckHeaders
        '
        Me.CheckHeaders.AutoSize = True
        Me.CheckHeaders.Checked = True
        Me.CheckHeaders.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckHeaders.Location = New System.Drawing.Point(15, 236)
        Me.CheckHeaders.Name = "CheckHeaders"
        Me.CheckHeaders.Size = New System.Drawing.Size(226, 17)
        Me.CheckHeaders.TabIndex = 12
        Me.CheckHeaders.Text = "Column h&eaders in the Country list"
        Me.CheckHeaders.UseVisualStyleBackColor = True
        '
        'CheckResizable
        '
        Me.CheckResizable.AutoSize = True
        Me.CheckResizable.Location = New System.Drawing.Point(15, 262)
        Me.CheckResizable.Name = "CheckResizable"
        Me.CheckResizable.Size = New System.Drawing.Size(212, 17)
        Me.CheckResizable.TabIndex = 13
        Me.CheckResizable.Text = "Dropdowns &with a size grip"
        Me.CheckResizable.UseVisualStyleBackColor = True
        '
        'CheckHotTrack
        '
        Me.CheckHotTrack.AutoSize = True
        Me.CheckHotTrack.Checked = True
        Me.CheckHotTrack.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckHotTrack.Location = New System.Drawing.Point(15, 288)
        Me.CheckHotTrack.Name = "CheckHotTrack"
        Me.CheckHotTrack.Size = New System.Drawing.Size(226, 17)
        Me.CheckHotTrack.TabIndex = 14
        Me.CheckHotTrack.Text = "Select the item under the &mouse"
        Me.CheckHotTrack.UseVisualStyleBackColor = True
        '
        'CheckDropOnFocus
        '
        Me.CheckDropOnFocus.AutoSize = True
        Me.CheckDropOnFocus.Location = New System.Drawing.Point(15, 314)
        Me.CheckDropOnFocus.Name = "CheckDropOnFocus"
        Me.CheckDropOnFocus.Size = New System.Drawing.Size(196, 17)
        Me.CheckDropOnFocus.TabIndex = 15
        Me.CheckDropOnFocus.Text = "Open the dropdown on f&ocus"
        Me.CheckDropOnFocus.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(980, 520)
        Me.Controls.Add(Me.GroupBoxes)
        Me.Controls.Add(Me.LabelBoxes)
        Me.Controls.Add(Me.GroupOptions)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.Text = "SftBox/NET 3.0 - Demo Sample"
        Me.GroupBoxes.ResumeLayout(False)
        Me.GroupBoxes.PerformLayout()
        CType(Me.SftBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftBox7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupOptions.ResumeLayout(False)
        Me.GroupOptions.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBoxes As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents SftBox1 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SftBox2 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents SftBox3 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents SftBox4 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents LabelPreview As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents SftBox5 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents SftBox6 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents LabelOrder As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents SftBox7 As Softelvdm.SftBoxNET.SftBox
    Friend WithEvents LabelBoxes As System.Windows.Forms.Label
    Friend WithEvents GroupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ComboSearch As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ComboAlignment As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents ComboPosition As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents ComboNumbering As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents ComboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents CheckHeaders As System.Windows.Forms.CheckBox
    Friend WithEvents CheckResizable As System.Windows.Forms.CheckBox
    Friend WithEvents CheckHotTrack As System.Windows.Forms.CheckBox
    Friend WithEvents CheckDropOnFocus As System.Windows.Forms.CheckBox

End Class
