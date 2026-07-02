namespace OilShop
{
    partial class frmWazan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBand = new System.Windows.Forms.Label();
            this.lblBill = new System.Windows.Forms.Label();
            this.lblBakaya = new System.Windows.Forms.Label();
            this.lblMatti = new System.Windows.Forms.Label();
            this.lblBardana = new System.Windows.Forms.Label();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.tbBand = new System.Windows.Forms.TextBox();
            this.tbBill = new System.Windows.Forms.TextBox();
            this.tbBakaya = new System.Windows.Forms.TextBox();
            this.tbMatti = new System.Windows.Forms.TextBox();
            this.tbBardana = new System.Windows.Forms.TextBox();
            this.tbRemarks = new System.Windows.Forms.TextBox();
            this.btnSaveWazan = new System.Windows.Forms.Button();
            this.btnCancelWazan = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTop
            //
            this.panelTop.BackColor = System.Drawing.Color.DarkRed;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(344, 39);
            this.panelTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "WAZAN DETAIL";
            //
            // lblBand
            //
            this.lblBand.AutoSize = true;
            this.lblBand.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBand.Location = new System.Drawing.Point(15, 58);
            this.lblBand.Name = "lblBand";
            this.lblBand.Size = new System.Drawing.Size(130, 17);
            this.lblBand.TabIndex = 1;
            this.lblBand.Text = "Band Wazan Wasul";
            //
            // tbBand
            //
            this.tbBand.Location = new System.Drawing.Point(160, 55);
            this.tbBand.Name = "tbBand";
            this.tbBand.Size = new System.Drawing.Size(160, 25);
            this.tbBand.TabIndex = 0;
            this.tbBand.TextChanged += new System.EventHandler(this.tb_ComputeBakaya);
            //
            // lblBill
            //
            this.lblBill.AutoSize = true;
            this.lblBill.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBill.Location = new System.Drawing.Point(15, 93);
            this.lblBill.Name = "lblBill";
            this.lblBill.Size = new System.Drawing.Size(120, 17);
            this.lblBill.TabIndex = 3;
            this.lblBill.Text = "Bill Wazan Wasul";
            //
            // tbBill
            //
            this.tbBill.Location = new System.Drawing.Point(160, 90);
            this.tbBill.Name = "tbBill";
            this.tbBill.Size = new System.Drawing.Size(160, 25);
            this.tbBill.TabIndex = 1;
            this.tbBill.TextChanged += new System.EventHandler(this.tb_ComputeBakaya);
            //
            // lblBakaya
            //
            this.lblBakaya.AutoSize = true;
            this.lblBakaya.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBakaya.Location = new System.Drawing.Point(15, 128);
            this.lblBakaya.Name = "lblBakaya";
            this.lblBakaya.Size = new System.Drawing.Size(58, 17);
            this.lblBakaya.TabIndex = 5;
            this.lblBakaya.Text = "Bakaya";
            //
            // tbBakaya
            //
            this.tbBakaya.Location = new System.Drawing.Point(160, 125);
            this.tbBakaya.Name = "tbBakaya";
            this.tbBakaya.Size = new System.Drawing.Size(160, 25);
            this.tbBakaya.TabIndex = 2;
            this.tbBakaya.ReadOnly = true;
            this.tbBakaya.TabStop = false;
            this.tbBakaya.BackColor = System.Drawing.Color.WhiteSmoke;
            //
            // lblMatti
            //
            this.lblMatti.AutoSize = true;
            this.lblMatti.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatti.Location = new System.Drawing.Point(15, 163);
            this.lblMatti.Name = "lblMatti";
            this.lblMatti.Size = new System.Drawing.Size(43, 17);
            this.lblMatti.TabIndex = 7;
            this.lblMatti.Text = "Matti";
            //
            // tbMatti
            //
            this.tbMatti.Location = new System.Drawing.Point(160, 160);
            this.tbMatti.Name = "tbMatti";
            this.tbMatti.Size = new System.Drawing.Size(160, 25);
            this.tbMatti.TabIndex = 3;
            //
            // lblBardana
            //
            this.lblBardana.AutoSize = true;
            this.lblBardana.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBardana.Location = new System.Drawing.Point(15, 198);
            this.lblBardana.Name = "lblBardana";
            this.lblBardana.Size = new System.Drawing.Size(64, 17);
            this.lblBardana.TabIndex = 9;
            this.lblBardana.Text = "Bardana";
            //
            // tbBardana
            //
            this.tbBardana.Location = new System.Drawing.Point(160, 195);
            this.tbBardana.Name = "tbBardana";
            this.tbBardana.Size = new System.Drawing.Size(160, 25);
            this.tbBardana.TabIndex = 4;
            //
            // lblRemarks
            //
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarks.Location = new System.Drawing.Point(15, 233);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(66, 17);
            this.lblRemarks.TabIndex = 11;
            this.lblRemarks.Text = "Remarks";
            this.lblRemarks.Visible = false;
            //
            // tbRemarks
            //
            this.tbRemarks.Location = new System.Drawing.Point(160, 230);
            this.tbRemarks.Multiline = true;
            this.tbRemarks.Name = "tbRemarks";
            this.tbRemarks.Size = new System.Drawing.Size(160, 60);
            this.tbRemarks.TabIndex = 5;
            this.tbRemarks.Visible = false;
            //
            // btnSaveWazan
            //
            this.btnSaveWazan.BackColor = System.Drawing.Color.DarkRed;
            this.btnSaveWazan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveWazan.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveWazan.ForeColor = System.Drawing.Color.White;
            this.btnSaveWazan.Location = new System.Drawing.Point(160, 305);
            this.btnSaveWazan.Name = "btnSaveWazan";
            this.btnSaveWazan.Size = new System.Drawing.Size(75, 38);
            this.btnSaveWazan.TabIndex = 6;
            this.btnSaveWazan.Text = "SAVE";
            this.btnSaveWazan.UseVisualStyleBackColor = false;
            this.btnSaveWazan.Click += new System.EventHandler(this.btnSaveWazan_Click);
            //
            // btnCancelWazan
            //
            this.btnCancelWazan.BackColor = System.Drawing.Color.Gray;
            this.btnCancelWazan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelWazan.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelWazan.ForeColor = System.Drawing.Color.White;
            this.btnCancelWazan.Location = new System.Drawing.Point(245, 305);
            this.btnCancelWazan.Name = "btnCancelWazan";
            this.btnCancelWazan.Size = new System.Drawing.Size(75, 38);
            this.btnCancelWazan.TabIndex = 7;
            this.btnCancelWazan.Text = "CANCEL";
            this.btnCancelWazan.UseVisualStyleBackColor = false;
            this.btnCancelWazan.Click += new System.EventHandler(this.btnCancelWazan_Click);
            //
            // frmWazan
            //
            this.AcceptButton = this.btnSaveWazan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancelWazan;
            this.ClientSize = new System.Drawing.Size(344, 360);
            this.Controls.Add(this.btnCancelWazan);
            this.Controls.Add(this.btnSaveWazan);
            this.Controls.Add(this.tbRemarks);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.tbBardana);
            this.Controls.Add(this.lblBardana);
            this.Controls.Add(this.tbMatti);
            this.Controls.Add(this.lblMatti);
            this.Controls.Add(this.tbBakaya);
            this.Controls.Add(this.lblBakaya);
            this.Controls.Add(this.tbBill);
            this.Controls.Add(this.lblBill);
            this.Controls.Add(this.tbBand);
            this.Controls.Add(this.lblBand);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmWazan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Wazan Detail";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBand;
        private System.Windows.Forms.Label lblBill;
        private System.Windows.Forms.Label lblBakaya;
        private System.Windows.Forms.Label lblMatti;
        private System.Windows.Forms.Label lblBardana;
        private System.Windows.Forms.Label lblRemarks;
        public System.Windows.Forms.TextBox tbBand;
        public System.Windows.Forms.TextBox tbBill;
        public System.Windows.Forms.TextBox tbBakaya;
        public System.Windows.Forms.TextBox tbMatti;
        public System.Windows.Forms.TextBox tbBardana;
        public System.Windows.Forms.TextBox tbRemarks;
        private System.Windows.Forms.Button btnSaveWazan;
        private System.Windows.Forms.Button btnCancelWazan;
    }
}
