namespace EventViewer {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.sftBox1 = new Softelvdm.SftBoxNET.SftBox();
            this.label2 = new System.Windows.Forms.Label();
            this.sftBox2 = new Softelvdm.SftBoxNET.SftBox();
            this.checkBlock = new System.Windows.Forms.CheckBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.sftBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftBox2)).BeginInit();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&Fruit (type to search):";
            //
            // sftBox1
            //
            this.sftBox1.Contents = ((Softelvdm.SftBoxNET.ContentsClass)(resources.GetObject("sftBox1.Contents")));
            this.sftBox1.DropDownClosed += new Softelvdm.SftBoxNET.DropDownClosedEventHandler(this.sftBox1_DropDownClosed);
            this.sftBox1.DropDownOpened += new System.EventHandler(this.sftBox1_DropDownOpened);
            this.sftBox1.DropDownOpening += new System.ComponentModel.CancelEventHandler(this.sftBox1_DropDownOpening);
            this.sftBox1.DropDownResizable = true;
            this.sftBox1.DropDownResized += new System.EventHandler(this.sftBox1_DropDownResized);
            this.sftBox1.EditTextChanged += new System.EventHandler(this.sftBox1_EditTextChanged);
            this.sftBox1.Enter += new System.EventHandler(this.sftBox1_Enter);
            this.sftBox1.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch;
            this.sftBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftBox1_KeyDown);
            this.sftBox1.Leave += new System.EventHandler(this.sftBox1_Leave);
            this.sftBox1.Location = new System.Drawing.Point(200, 12);
            this.sftBox1.Name = "sftBox1";
            this.sftBox1.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch;
            this.sftBox1.Placeholder = "Type a fruit";
            this.sftBox1.SearchMode = Softelvdm.SftBoxNET.SearchModeEnum.AutoComplete;
            this.sftBox1.SelectedItemChanged += new System.EventHandler(this.sftBox1_SelectedItemChanged);
            this.sftBox1.SelectedValueChanged += new System.EventHandler(this.sftBox1_SelectedValueChanged);
            this.sftBox1.SelectionCommitted += new System.EventHandler(this.sftBox1_SelectionCommitted);
            this.sftBox1.Size = new System.Drawing.Size(300, 22);
            this.sftBox1.TabIndex = 1;
            this.sftBox1.TextChanged += new System.EventHandler(this.sftBox1_TextChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "C&ountry:";
            //
            // sftBox2
            //
            this.sftBox2.Contents = ((Softelvdm.SftBoxNET.ContentsClass)(resources.GetObject("sftBox2.Contents")));
            this.sftBox2.DropDownClosed += new Softelvdm.SftBoxNET.DropDownClosedEventHandler(this.sftBox2_DropDownClosed);
            this.sftBox2.DropDownOpened += new System.EventHandler(this.sftBox2_DropDownOpened);
            this.sftBox2.DropDownOpening += new System.ComponentModel.CancelEventHandler(this.sftBox2_DropDownOpening);
            this.sftBox2.DropDownWidthMode = Softelvdm.SftBoxNET.DropDownWidthModeEnum.Optimal;
            this.sftBox2.Enter += new System.EventHandler(this.sftBox2_Enter);
            this.sftBox2.ImageScaling = Softelvdm.SftBoxNET.Controls.ImageScalingEnum.Stretch;
            this.sftBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftBox2_KeyDown);
            this.sftBox2.Leave += new System.EventHandler(this.sftBox2_Leave);
            this.sftBox2.Location = new System.Drawing.Point(200, 46);
            this.sftBox2.Name = "sftBox2";
            this.sftBox2.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch;
            this.sftBox2.SelectedItemChanged += new System.EventHandler(this.sftBox2_SelectedItemChanged);
            this.sftBox2.SelectedValueChanged += new System.EventHandler(this.sftBox2_SelectedValueChanged);
            this.sftBox2.SelectionCommitted += new System.EventHandler(this.sftBox2_SelectionCommitted);
            this.sftBox2.Size = new System.Drawing.Size(300, 22);
            this.sftBox2.Style = Softelvdm.SftBoxNET.BoxStyleEnum.DropDownList;
            this.sftBox2.TabIndex = 3;
            this.sftBox2.TextChanged += new System.EventHandler(this.sftBox2_TextChanged);
            //
            // checkBlock
            //
            this.checkBlock.AutoSize = true;
            this.checkBlock.Location = new System.Drawing.Point(530, 15);
            this.checkBlock.Name = "checkBlock";
            this.checkBlock.Size = new System.Drawing.Size(282, 17);
            this.checkBlock.TabIndex = 4;
            this.checkBlock.Text = "&Block the dropdowns (DropDownOpening cancels them)";
            this.checkBlock.UseVisualStyleBackColor = true;
            //
            // buttonClear
            //
            this.buttonClear.Location = new System.Drawing.Point(12, 84);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 5;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // listView1
            //
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 120);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(876, 468);
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            //
            // columnEvent
            //
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 280;
            //
            // columnValues
            //
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 580;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sftBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.sftBox2);
            this.Controls.Add(this.checkBlock);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftBox/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Softelvdm.SftBoxNET.SftBox sftBox1;
        private System.Windows.Forms.Label label2;
        private Softelvdm.SftBoxNET.SftBox sftBox2;
        private System.Windows.Forms.CheckBox checkBlock;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
    }
}
