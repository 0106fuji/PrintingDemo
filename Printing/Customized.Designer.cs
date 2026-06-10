namespace Printing
{
    partial class Customized
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Customized));
            this.nightForm1 = new ReaLTaiizor.Forms.NightForm();
            this.btn_upload = new ReaLTaiizor.Controls.ParrotButton();
            this.lbl_pname = new System.Windows.Forms.Label();
            this.txt_price = new ReaLTaiizor.Controls.BigTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            this.btn_cart = new ReaLTaiizor.Controls.ParrotButton();
            this.txt_note = new ReaLTaiizor.Controls.CrownTextBox();
            this.foxLabel1 = new ReaLTaiizor.Controls.FoxLabel();
            this.foxLabel2 = new ReaLTaiizor.Controls.FoxLabel();
            this.panel2 = new ReaLTaiizor.Controls.LostBorderPanel();
            this.nightForm1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // nightForm1
            // 
            this.nightForm1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(48)))), ((int)(((byte)(51)))));
            this.nightForm1.Controls.Add(this.panel2);
            this.nightForm1.Controls.Add(this.foxLabel2);
            this.nightForm1.Controls.Add(this.foxLabel1);
            this.nightForm1.Controls.Add(this.txt_note);
            this.nightForm1.Controls.Add(this.btn_cart);
            this.nightForm1.Controls.Add(this.btn_upload);
            this.nightForm1.Controls.Add(this.txt_price);
            this.nightForm1.Controls.Add(this.panel1);
            this.nightForm1.Controls.Add(this.metroControlBox1);
            this.nightForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nightForm1.DrawIcon = false;
            this.nightForm1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nightForm1.HeadColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(58)))), ((int)(((byte)(61)))));
            this.nightForm1.Location = new System.Drawing.Point(0, 0);
            this.nightForm1.MinimumSize = new System.Drawing.Size(100, 42);
            this.nightForm1.Name = "nightForm1";
            this.nightForm1.Padding = new System.Windows.Forms.Padding(0, 31, 0, 0);
            this.nightForm1.Size = new System.Drawing.Size(350, 672);
            this.nightForm1.TabIndex = 0;
            this.nightForm1.TextAlignment = ReaLTaiizor.Forms.NightForm.Alignment.Left;
            this.nightForm1.TitleBarTextColor = System.Drawing.Color.Gainsboro;
            // 
            // btn_upload
            // 
            this.btn_upload.BackgroundColor = System.Drawing.Color.DimGray;
            this.btn_upload.ButtonImage = ((System.Drawing.Image)(resources.GetObject("btn_upload.ButtonImage")));
            this.btn_upload.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btn_upload.ButtonText = "上傳檔案";
            this.btn_upload.ClickBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(195)))), ((int)(((byte)(195)))));
            this.btn_upload.ClickTextColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_upload.CornerRadius = 5;
            this.btn_upload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_upload.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_upload.Horizontal_Alignment = System.Drawing.StringAlignment.Center;
            this.btn_upload.HoverBackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btn_upload.HoverTextColor = System.Drawing.Color.DodgerBlue;
            this.btn_upload.ImagePosition = ReaLTaiizor.Controls.ParrotButton.ImgPosition.Left;
            this.btn_upload.Location = new System.Drawing.Point(12, 545);
            this.btn_upload.Name = "btn_upload";
            this.btn_upload.Size = new System.Drawing.Size(121, 32);
            this.btn_upload.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.btn_upload.TabIndex = 0;
            this.btn_upload.TextColor = System.Drawing.Color.White;
            this.btn_upload.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.btn_upload.Vertical_Alignment = System.Drawing.StringAlignment.Center;
            this.btn_upload.Click += new System.EventHandler(this.btn_upload_Click);
            // 
            // lbl_pname
            // 
            this.lbl_pname.AutoSize = true;
            this.lbl_pname.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pname.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lbl_pname.Location = new System.Drawing.Point(15, 20);
            this.lbl_pname.Name = "lbl_pname";
            this.lbl_pname.Size = new System.Drawing.Size(75, 26);
            this.lbl_pname.TabIndex = 1;
            this.lbl_pname.Text = "label1";
            // 
            // txt_price
            // 
            this.txt_price.BackColor = System.Drawing.Color.Transparent;
            this.txt_price.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_price.ForeColor = System.Drawing.Color.DimGray;
            this.txt_price.Image = null;
            this.txt_price.Location = new System.Drawing.Point(12, 494);
            this.txt_price.MaxLength = 32767;
            this.txt_price.Multiline = false;
            this.txt_price.Name = "txt_price";
            this.txt_price.ReadOnly = false;
            this.txt_price.Size = new System.Drawing.Size(121, 45);
            this.txt_price.TabIndex = 5;
            this.txt_price.Text = "總金額";
            this.txt_price.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_price.UseSystemPasswordChar = false;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Location = new System.Drawing.Point(0, 115);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(350, 350);
            this.panel1.TabIndex = 4;
            // 
            // metroControlBox1
            // 
            this.metroControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.metroControlBox1.CloseHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.metroControlBox1.CloseHoverForeColor = System.Drawing.Color.White;
            this.metroControlBox1.CloseNormalForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.metroControlBox1.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            this.metroControlBox1.DisabledForeColor = System.Drawing.Color.DimGray;
            this.metroControlBox1.IsDerivedStyle = true;
            this.metroControlBox1.Location = new System.Drawing.Point(250, 0);
            this.metroControlBox1.MaximizeBox = true;
            this.metroControlBox1.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.metroControlBox1.MaximizeHoverForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.MaximizeNormalForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.MinimizeBox = true;
            this.metroControlBox1.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.metroControlBox1.MinimizeHoverForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.MinimizeNormalForeColor = System.Drawing.Color.Gray;
            this.metroControlBox1.Name = "metroControlBox1";
            this.metroControlBox1.Size = new System.Drawing.Size(100, 25);
            this.metroControlBox1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.metroControlBox1.StyleManager = null;
            this.metroControlBox1.TabIndex = 0;
            this.metroControlBox1.Text = "metroControlBox1";
            this.metroControlBox1.ThemeAuthor = "Taiizor";
            this.metroControlBox1.ThemeName = "MetroLight";
            // 
            // btn_cart
            // 
            this.btn_cart.BackgroundColor = System.Drawing.Color.Olive;
            this.btn_cart.ButtonImage = ((System.Drawing.Image)(resources.GetObject("btn_cart.ButtonImage")));
            this.btn_cart.ButtonStyle = ReaLTaiizor.Controls.ParrotButton.Style.MaterialRounded;
            this.btn_cart.ButtonText = "加入購物車";
            this.btn_cart.ClickBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(195)))), ((int)(((byte)(195)))));
            this.btn_cart.ClickTextColor = System.Drawing.Color.YellowGreen;
            this.btn_cart.CornerRadius = 5;
            this.btn_cart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_cart.Horizontal_Alignment = System.Drawing.StringAlignment.Center;
            this.btn_cart.HoverBackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btn_cart.HoverTextColor = System.Drawing.Color.DodgerBlue;
            this.btn_cart.ImagePosition = ReaLTaiizor.Controls.ParrotButton.ImgPosition.Left;
            this.btn_cart.Location = new System.Drawing.Point(110, 621);
            this.btn_cart.Name = "btn_cart";
            this.btn_cart.Size = new System.Drawing.Size(121, 32);
            this.btn_cart.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.btn_cart.TabIndex = 0;
            this.btn_cart.TextColor = System.Drawing.Color.White;
            this.btn_cart.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.btn_cart.Vertical_Alignment = System.Drawing.StringAlignment.Center;
            this.btn_cart.Click += new System.EventHandler(this.btn_cart_Click);
            // 
            // txt_note
            // 
            this.txt_note.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(73)))), ((int)(((byte)(74)))));
            this.txt_note.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_note.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.txt_note.Location = new System.Drawing.Point(150, 494);
            this.txt_note.Multiline = true;
            this.txt_note.Name = "txt_note";
            this.txt_note.Size = new System.Drawing.Size(188, 83);
            this.txt_note.TabIndex = 0;
            // 
            // foxLabel1
            // 
            this.foxLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxLabel1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxLabel1.ForeColor = System.Drawing.Color.White;
            this.foxLabel1.Location = new System.Drawing.Point(12, 469);
            this.foxLabel1.Name = "foxLabel1";
            this.foxLabel1.Size = new System.Drawing.Size(81, 19);
            this.foxLabel1.TabIndex = 7;
            this.foxLabel1.Text = "總金額";
            // 
            // foxLabel2
            // 
            this.foxLabel2.BackColor = System.Drawing.Color.Transparent;
            this.foxLabel2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxLabel2.ForeColor = System.Drawing.Color.White;
            this.foxLabel2.Location = new System.Drawing.Point(150, 469);
            this.foxLabel2.Name = "foxLabel2";
            this.foxLabel2.Size = new System.Drawing.Size(81, 19);
            this.foxLabel2.TabIndex = 8;
            this.foxLabel2.Text = "備註欄";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.panel2.BorderColor = System.Drawing.Color.AliceBlue;
            this.panel2.Controls.Add(this.lbl_pname);
            this.panel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.panel2.ForeColor = System.Drawing.Color.White;
            this.panel2.Location = new System.Drawing.Point(3, 43);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(5);
            this.panel2.ShowText = true;
            this.panel2.Size = new System.Drawing.Size(344, 66);
            this.panel2.TabIndex = 9;
            // 
            // Customized
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 672);
            this.Controls.Add(this.nightForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1920, 1040);
            this.Name = "Customized";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customized";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Load += new System.EventHandler(this.Customized_Load);
            this.nightForm1.ResumeLayout(false);
            this.nightForm1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Forms.NightForm nightForm1;
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
        private System.Windows.Forms.Label lbl_pname;
        private System.Windows.Forms.Panel panel1;
        private ReaLTaiizor.Controls.BigTextBox txt_price;
        private ReaLTaiizor.Controls.ParrotButton btn_upload;
        private ReaLTaiizor.Controls.ParrotButton btn_cart;
        private ReaLTaiizor.Controls.CrownTextBox txt_note;
        private ReaLTaiizor.Controls.FoxLabel foxLabel2;
        private ReaLTaiizor.Controls.FoxLabel foxLabel1;
        private ReaLTaiizor.Controls.LostBorderPanel panel2;
    }
}