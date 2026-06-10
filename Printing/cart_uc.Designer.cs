namespace Printing
{
    partial class cart_uc
    {
        /// <summary> 
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cart_uc));
            this.lbl_options = new ReaLTaiizor.Controls.NightLabel();
            this.lbl_name = new System.Windows.Forms.Label();
            this.btn_delete = new ReaLTaiizor.Controls.Button();
            this.txt__subtotal = new ReaLTaiizor.Controls.MetroTextBox();
            this.lbl_quantity = new ReaLTaiizor.Controls.NightLabel();
            this.panel1 = new ReaLTaiizor.Controls.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_options
            // 
            this.lbl_options.AutoEllipsis = true;
            this.lbl_options.BackColor = System.Drawing.Color.Transparent;
            this.lbl_options.Font = new System.Drawing.Font("微軟正黑體", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_options.ForeColor = System.Drawing.Color.Silver;
            this.lbl_options.Location = new System.Drawing.Point(9, 54);
            this.lbl_options.Name = "lbl_options";
            this.lbl_options.Size = new System.Drawing.Size(145, 28);
            this.lbl_options.TabIndex = 0;
            this.lbl_options.Text = "選項 選項";
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbl_name.ForeColor = System.Drawing.SystemColors.Control;
            this.lbl_name.Location = new System.Drawing.Point(6, 29);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(96, 26);
            this.lbl_name.TabIndex = 1;
            this.lbl_name.Text = "商品名稱";
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.Transparent;
            this.btn_delete.BorderColor = System.Drawing.Color.Transparent;
            this.btn_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_delete.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_delete.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_delete.Image = ((System.Drawing.Image)(resources.GetObject("btn_delete.Image")));
            this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_delete.InactiveColor = System.Drawing.Color.Transparent;
            this.btn_delete.Location = new System.Drawing.Point(205, 33);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_delete.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_delete.Size = new System.Drawing.Size(27, 33);
            this.btn_delete.TabIndex = 4;
            this.btn_delete.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btn_delete.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt__subtotal
            // 
            this.txt__subtotal.AutoCompleteCustomSource = null;
            this.txt__subtotal.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.txt__subtotal.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.txt__subtotal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.txt__subtotal.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.txt__subtotal.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.txt__subtotal.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            this.txt__subtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txt__subtotal.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.txt__subtotal.Image = null;
            this.txt__subtotal.IsDerivedStyle = true;
            this.txt__subtotal.Lines = null;
            this.txt__subtotal.Location = new System.Drawing.Point(150, 38);
            this.txt__subtotal.MaxLength = 32767;
            this.txt__subtotal.Multiline = false;
            this.txt__subtotal.Name = "txt__subtotal";
            this.txt__subtotal.ReadOnly = false;
            this.txt__subtotal.Size = new System.Drawing.Size(47, 21);
            this.txt__subtotal.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.txt__subtotal.StyleManager = null;
            this.txt__subtotal.TabIndex = 5;
            this.txt__subtotal.Text = "0.00";
            this.txt__subtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt__subtotal.ThemeAuthor = "Taiizor";
            this.txt__subtotal.ThemeName = "MetroLight";
            this.txt__subtotal.UseSystemPasswordChar = false;
            this.txt__subtotal.WatermarkText = "";
            // 
            // lbl_quantity
            // 
            this.lbl_quantity.AutoSize = true;
            this.lbl_quantity.BackColor = System.Drawing.Color.Transparent;
            this.lbl_quantity.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbl_quantity.ForeColor = System.Drawing.Color.Silver;
            this.lbl_quantity.Location = new System.Drawing.Point(182, 3);
            this.lbl_quantity.Name = "lbl_quantity";
            this.lbl_quantity.Size = new System.Drawing.Size(59, 17);
            this.lbl_quantity.TabIndex = 6;
            this.lbl_quantity.Text = "數量 : 10";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Controls.Add(this.lbl_quantity);
            this.panel1.EdgeColor = System.Drawing.Color.Transparent;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(5);
            this.panel1.Size = new System.Drawing.Size(250, 23);
            this.panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel1.TabIndex = 7;
            this.panel1.Text = "panel1";
            // 
            // cart_uc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txt__subtotal);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.lbl_name);
            this.Controls.Add(this.lbl_options);
            this.Name = "cart_uc";
            this.Size = new System.Drawing.Size(250, 80);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.NightLabel lbl_options;
        private System.Windows.Forms.Label lbl_name;
        private ReaLTaiizor.Controls.Button btn_delete;
        private ReaLTaiizor.Controls.MetroTextBox txt__subtotal;
        private ReaLTaiizor.Controls.NightLabel lbl_quantity;
        private ReaLTaiizor.Controls.Panel panel1;
    }
}
