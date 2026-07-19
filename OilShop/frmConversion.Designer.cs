namespace OilShop
{
    partial class frmConversion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConversion));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.convno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.date1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.despr = new System.Windows.Forms.TextBox();
            this.editlabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.rawname = new System.Windows.Forms.ComboBox();
            this.rawinfo = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.rawqty = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.rawprice = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.rawamt = new System.Windows.Forms.TextBox();
            this.btnAddRaw = new System.Windows.Forms.Button();
            this.btnRemoveRaw = new System.Windows.Forms.Button();
            this.lines = new System.Windows.Forms.DataGridView();
            this.totalraw = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.finname = new System.Windows.Forms.ComboBox();
            this.fininfo = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.finqty = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.finprice = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.finamt = new System.Windows.Forms.TextBox();
            this.btnAddFin = new System.Windows.Forms.Button();
            this.btnRemoveFin = new System.Windows.Forms.Button();
            this.flines = new System.Windows.Forms.DataGridView();
            this.totalfin = new System.Windows.Forms.Label();
            this.lblremain = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.searchconv = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.history = new System.Windows.Forms.DataGridView();
            this.label15 = new System.Windows.Forms.Label();
            this.stockgrid = new System.Windows.Forms.DataGridView();
            this.hint = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.history)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockgrid)).BeginInit();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1358, 39);
            this.panel1.TabIndex = 0;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(14, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "CONVERSION";
            //
            // pictureBox1
            //
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1321, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(37, 39);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.btnClose_Click);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "CONV NO";
            //
            // convno
            //
            this.convno.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.convno.Location = new System.Drawing.Point(92, 52);
            this.convno.Name = "convno";
            this.convno.ReadOnly = true;
            this.convno.Size = new System.Drawing.Size(90, 25);
            this.convno.TabIndex = 2;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(200, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "DATE";
            //
            // date1
            //
            this.date1.CustomFormat = "dd/MM/yyyy";
            this.date1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date1.Location = new System.Drawing.Point(250, 52);
            this.date1.MaxDate = new System.DateTime(2027, 6, 30, 0, 0, 0, 0);
            this.date1.Name = "date1";
            this.date1.Size = new System.Drawing.Size(150, 25);
            this.date1.TabIndex = 4;
            this.date1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.date1_KeyDown);
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(420, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "DETAIL";
            //
            // despr
            //
            this.despr.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.despr.Location = new System.Drawing.Point(482, 52);
            this.despr.MaxLength = 80;
            this.despr.Name = "despr";
            this.despr.Size = new System.Drawing.Size(330, 25);
            this.despr.TabIndex = 6;
            this.despr.KeyDown += new System.Windows.Forms.KeyEventHandler(this.despr_KeyDown);
            //
            // editlabel
            //
            this.editlabel.AutoSize = true;
            this.editlabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editlabel.ForeColor = System.Drawing.Color.DarkRed;
            this.editlabel.Location = new System.Drawing.Point(830, 55);
            this.editlabel.Name = "editlabel";
            this.editlabel.Size = new System.Drawing.Size(0, 17);
            this.editlabel.TabIndex = 7;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.DarkRed;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(14, 90);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(180, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "  RAW / COST IN  ";
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(14, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 17);
            this.label6.TabIndex = 9;
            this.label6.Text = "ITEM";
            //
            // rawname
            //
            this.rawname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.rawname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.rawname.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rawname.FormattingEnabled = true;
            this.rawname.Location = new System.Drawing.Point(70, 119);
            this.rawname.Name = "rawname";
            this.rawname.Size = new System.Drawing.Size(200, 25);
            this.rawname.TabIndex = 10;
            this.rawname.SelectedIndexChanged += new System.EventHandler(this.rawname_SelectedIndexChanged);
            this.rawname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rawname_KeyDown);
            //
            // rawinfo
            //
            this.rawinfo.AutoSize = true;
            this.rawinfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rawinfo.ForeColor = System.Drawing.Color.Navy;
            this.rawinfo.Location = new System.Drawing.Point(285, 122);
            this.rawinfo.Name = "rawinfo";
            this.rawinfo.Size = new System.Drawing.Size(160, 17);
            this.rawinfo.TabIndex = 11;
            this.rawinfo.Text = "STOCK : 0    PRICE : 0";
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(14, 155);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "QTY";
            //
            // rawqty
            //
            this.rawqty.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rawqty.Location = new System.Drawing.Point(56, 152);
            this.rawqty.Name = "rawqty";
            this.rawqty.Size = new System.Drawing.Size(75, 25);
            this.rawqty.TabIndex = 13;
            this.rawqty.TextChanged += new System.EventHandler(this.rawcalc_TextChanged);
            this.rawqty.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rawqty_KeyDown);
            this.rawqty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number_KeyPress);
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(140, 155);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 17);
            this.label8.TabIndex = 14;
            this.label8.Text = "PRICE";
            //
            // rawprice
            //
            this.rawprice.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rawprice.Location = new System.Drawing.Point(192, 152);
            this.rawprice.Name = "rawprice";
            this.rawprice.Size = new System.Drawing.Size(80, 25);
            this.rawprice.TabIndex = 15;
            this.rawprice.TextChanged += new System.EventHandler(this.rawcalc_TextChanged);
            this.rawprice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rawprice_KeyDown);
            this.rawprice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number_KeyPress);
            //
            // label16
            //
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(280, 155);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(70, 17);
            this.label16.TabIndex = 16;
            this.label16.Text = "AMOUNT";
            //
            // rawamt
            //
            this.rawamt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rawamt.Location = new System.Drawing.Point(352, 152);
            this.rawamt.Name = "rawamt";
            this.rawamt.Size = new System.Drawing.Size(95, 25);
            this.rawamt.TabIndex = 17;
            this.rawamt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rawamt_KeyDown);
            this.rawamt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number_KeyPress);
            //
            // btnAddRaw
            //
            this.btnAddRaw.BackColor = System.Drawing.Color.DarkRed;
            this.btnAddRaw.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddRaw.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRaw.ForeColor = System.Drawing.Color.White;
            this.btnAddRaw.Location = new System.Drawing.Point(455, 151);
            this.btnAddRaw.Name = "btnAddRaw";
            this.btnAddRaw.Size = new System.Drawing.Size(75, 28);
            this.btnAddRaw.TabIndex = 18;
            this.btnAddRaw.Text = "ADD";
            this.btnAddRaw.UseVisualStyleBackColor = false;
            this.btnAddRaw.Click += new System.EventHandler(this.btnAddRaw_Click);
            //
            // btnRemoveRaw
            //
            this.btnRemoveRaw.BackColor = System.Drawing.Color.DarkRed;
            this.btnRemoveRaw.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRemoveRaw.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveRaw.ForeColor = System.Drawing.Color.White;
            this.btnRemoveRaw.Location = new System.Drawing.Point(538, 151);
            this.btnRemoveRaw.Name = "btnRemoveRaw";
            this.btnRemoveRaw.Size = new System.Drawing.Size(100, 28);
            this.btnRemoveRaw.TabIndex = 19;
            this.btnRemoveRaw.Text = "REMOVE";
            this.btnRemoveRaw.UseVisualStyleBackColor = false;
            this.btnRemoveRaw.Click += new System.EventHandler(this.btnRemoveRaw_Click);
            //
            // lines
            //
            this.lines.AllowUserToAddRows = false;
            this.lines.AllowUserToDeleteRows = false;
            this.lines.BackgroundColor = System.Drawing.Color.White;
            this.lines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lines.Location = new System.Drawing.Point(14, 187);
            this.lines.MultiSelect = false;
            this.lines.Name = "lines";
            this.lines.ReadOnly = true;
            this.lines.RowHeadersWidth = 30;
            this.lines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.lines.Size = new System.Drawing.Size(660, 180);
            this.lines.TabIndex = 20;
            this.lines.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lines_KeyDown);
            //
            // totalraw
            //
            this.totalraw.AutoSize = true;
            this.totalraw.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalraw.ForeColor = System.Drawing.Color.DarkRed;
            this.totalraw.Location = new System.Drawing.Point(14, 372);
            this.totalraw.Name = "totalraw";
            this.totalraw.Size = new System.Drawing.Size(140, 20);
            this.totalraw.TabIndex = 21;
            this.totalraw.Text = "RAW TOTAL : 0.00";
            //
            // label9
            //
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.DarkRed;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(694, 90);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(180, 17);
            this.label9.TabIndex = 22;
            this.label9.Text = "  FINISHED / OUT  ";
            //
            // label10
            //
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(694, 122);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 17);
            this.label10.TabIndex = 23;
            this.label10.Text = "ITEM";
            //
            // finname
            //
            this.finname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.finname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.finname.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.finname.FormattingEnabled = true;
            this.finname.Location = new System.Drawing.Point(750, 119);
            this.finname.Name = "finname";
            this.finname.Size = new System.Drawing.Size(200, 25);
            this.finname.TabIndex = 24;
            this.finname.SelectedIndexChanged += new System.EventHandler(this.finname_SelectedIndexChanged);
            this.finname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.finname_KeyDown);
            //
            // fininfo
            //
            this.fininfo.AutoSize = true;
            this.fininfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fininfo.ForeColor = System.Drawing.Color.Navy;
            this.fininfo.Location = new System.Drawing.Point(965, 122);
            this.fininfo.Name = "fininfo";
            this.fininfo.Size = new System.Drawing.Size(160, 17);
            this.fininfo.TabIndex = 25;
            this.fininfo.Text = "STOCK : 0    PRICE : 0";
            //
            // label11
            //
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(694, 155);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 17);
            this.label11.TabIndex = 26;
            this.label11.Text = "QTY";
            //
            // finqty
            //
            this.finqty.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.finqty.Location = new System.Drawing.Point(736, 152);
            this.finqty.Name = "finqty";
            this.finqty.Size = new System.Drawing.Size(75, 25);
            this.finqty.TabIndex = 27;
            this.finqty.TextChanged += new System.EventHandler(this.fincalc_TextChanged);
            this.finqty.KeyDown += new System.Windows.Forms.KeyEventHandler(this.finqty_KeyDown);
            this.finqty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number_KeyPress);
            //
            // label12
            //
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(820, 155);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(49, 17);
            this.label12.TabIndex = 28;
            this.label12.Text = "PRICE";
            //
            // finprice
            //
            this.finprice.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.finprice.Location = new System.Drawing.Point(872, 152);
            this.finprice.Name = "finprice";
            this.finprice.Size = new System.Drawing.Size(80, 25);
            this.finprice.TabIndex = 29;
            this.finprice.TextChanged += new System.EventHandler(this.fincalc_TextChanged);
            this.finprice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.finprice_KeyDown);
            this.finprice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number_KeyPress);
            //
            // label17
            //
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(960, 155);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(70, 17);
            this.label17.TabIndex = 30;
            this.label17.Text = "AMOUNT";
            //
            // finamt
            //
            this.finamt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.finamt.Location = new System.Drawing.Point(1032, 152);
            this.finamt.Name = "finamt";
            this.finamt.Size = new System.Drawing.Size(95, 25);
            this.finamt.TabIndex = 31;
            this.finamt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.finamt_KeyDown);
            this.finamt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number_KeyPress);
            //
            // btnAddFin
            //
            this.btnAddFin.BackColor = System.Drawing.Color.DarkRed;
            this.btnAddFin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddFin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFin.ForeColor = System.Drawing.Color.White;
            this.btnAddFin.Location = new System.Drawing.Point(1135, 151);
            this.btnAddFin.Name = "btnAddFin";
            this.btnAddFin.Size = new System.Drawing.Size(75, 28);
            this.btnAddFin.TabIndex = 32;
            this.btnAddFin.Text = "ADD";
            this.btnAddFin.UseVisualStyleBackColor = false;
            this.btnAddFin.Click += new System.EventHandler(this.btnAddFin_Click);
            //
            // btnRemoveFin
            //
            this.btnRemoveFin.BackColor = System.Drawing.Color.DarkRed;
            this.btnRemoveFin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRemoveFin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveFin.ForeColor = System.Drawing.Color.White;
            this.btnRemoveFin.Location = new System.Drawing.Point(1218, 151);
            this.btnRemoveFin.Name = "btnRemoveFin";
            this.btnRemoveFin.Size = new System.Drawing.Size(100, 28);
            this.btnRemoveFin.TabIndex = 33;
            this.btnRemoveFin.Text = "REMOVE";
            this.btnRemoveFin.UseVisualStyleBackColor = false;
            this.btnRemoveFin.Click += new System.EventHandler(this.btnRemoveFin_Click);
            //
            // flines
            //
            this.flines.AllowUserToAddRows = false;
            this.flines.AllowUserToDeleteRows = false;
            this.flines.BackgroundColor = System.Drawing.Color.White;
            this.flines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.flines.Location = new System.Drawing.Point(694, 187);
            this.flines.MultiSelect = false;
            this.flines.Name = "flines";
            this.flines.ReadOnly = true;
            this.flines.RowHeadersWidth = 30;
            this.flines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.flines.Size = new System.Drawing.Size(650, 180);
            this.flines.TabIndex = 34;
            this.flines.KeyDown += new System.Windows.Forms.KeyEventHandler(this.flines_KeyDown);
            //
            // totalfin
            //
            this.totalfin.AutoSize = true;
            this.totalfin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalfin.ForeColor = System.Drawing.Color.DarkRed;
            this.totalfin.Location = new System.Drawing.Point(694, 372);
            this.totalfin.Name = "totalfin";
            this.totalfin.Size = new System.Drawing.Size(180, 20);
            this.totalfin.TabIndex = 35;
            this.totalfin.Text = "FINISHED TOTAL : 0.00";
            //
            // lblremain
            //
            this.lblremain.AutoSize = true;
            this.lblremain.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblremain.ForeColor = System.Drawing.Color.Navy;
            this.lblremain.Location = new System.Drawing.Point(1000, 372);
            this.lblremain.Name = "lblremain";
            this.lblremain.Size = new System.Drawing.Size(190, 20);
            this.lblremain.TabIndex = 36;
            this.lblremain.Text = "DIFFERENCE : 0.00";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.DarkRed;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(14, 418);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 32);
            this.btnSave.TabIndex = 37;
            this.btnSave.Text = "SAVE  (F2)";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnNew
            //
            this.btnNew.BackColor = System.Drawing.Color.DarkRed;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNew.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(174, 418);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(150, 32);
            this.btnNew.TabIndex = 38;
            this.btnNew.Text = "NEW  (F3)";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnEdit
            //
            this.btnEdit.BackColor = System.Drawing.Color.DarkRed;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(334, 418);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(150, 32);
            this.btnEdit.TabIndex = 39;
            this.btnEdit.Text = "EDIT";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(494, 418);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 32);
            this.btnDelete.TabIndex = 40;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // label13
            //
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(690, 425);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 17);
            this.label13.TabIndex = 41;
            this.label13.Text = "CONV NO";
            //
            // searchconv
            //
            this.searchconv.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchconv.Location = new System.Drawing.Point(768, 421);
            this.searchconv.Name = "searchconv";
            this.searchconv.Size = new System.Drawing.Size(90, 25);
            this.searchconv.TabIndex = 42;
            this.searchconv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchconv_KeyDown);
            //
            // btnLoad
            //
            this.btnLoad.BackColor = System.Drawing.Color.DarkRed;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(868, 418);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(110, 32);
            this.btnLoad.TabIndex = 43;
            this.btnLoad.Text = "SHOW";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            //
            // btnClose
            //
            this.btnClose.BackColor = System.Drawing.Color.DarkRed;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1214, 418);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 32);
            this.btnClose.TabIndex = 44;
            this.btnClose.Text = "EXIT";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // label14
            //
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.DarkRed;
            this.label14.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(14, 458);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(180, 17);
            this.label14.TabIndex = 45;
            this.label14.Text = "  HISTORY (double-click to edit)  ";
            //
            // history
            //
            this.history.AllowUserToAddRows = false;
            this.history.AllowUserToDeleteRows = false;
            this.history.BackgroundColor = System.Drawing.Color.White;
            this.history.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.history.Location = new System.Drawing.Point(14, 480);
            this.history.MultiSelect = false;
            this.history.Name = "history";
            this.history.ReadOnly = true;
            this.history.RowHeadersWidth = 30;
            this.history.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.history.Size = new System.Drawing.Size(900, 165);
            this.history.TabIndex = 46;
            this.history.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.history_CellDoubleClick);
            //
            // label15
            //
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.DarkRed;
            this.label15.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(930, 458);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(120, 17);
            this.label15.TabIndex = 47;
            this.label15.Text = "  LIVE STOCK  ";
            //
            // stockgrid
            //
            this.stockgrid.AllowUserToAddRows = false;
            this.stockgrid.AllowUserToDeleteRows = false;
            this.stockgrid.BackgroundColor = System.Drawing.Color.White;
            this.stockgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.stockgrid.Location = new System.Drawing.Point(930, 480);
            this.stockgrid.MultiSelect = false;
            this.stockgrid.Name = "stockgrid";
            this.stockgrid.ReadOnly = true;
            this.stockgrid.RowHeadersWidth = 30;
            this.stockgrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.stockgrid.Size = new System.Drawing.Size(414, 165);
            this.stockgrid.TabIndex = 48;
            //
            // hint
            //
            this.hint.AutoSize = true;
            this.hint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hint.ForeColor = System.Drawing.Color.Gray;
            this.hint.Location = new System.Drawing.Point(14, 396);
            this.hint.Name = "hint";
            this.hint.Size = new System.Drawing.Size(600, 15);
            this.hint.TabIndex = 49;
            this.hint.Text = "ENTER moves to the next box - ENTER on AMOUNT adds the line. Leave QTY empty and type only AMOUNT for milling / wastage / expense lines.";
            //
            // frmConversion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1358, 656);
            this.ControlBox = false;
            this.Controls.Add(this.hint);
            this.Controls.Add(this.stockgrid);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.history);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.searchconv);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblremain);
            this.Controls.Add(this.totalfin);
            this.Controls.Add(this.flines);
            this.Controls.Add(this.btnRemoveFin);
            this.Controls.Add(this.btnAddFin);
            this.Controls.Add(this.finamt);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.finprice);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.finqty);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.fininfo);
            this.Controls.Add(this.finname);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.totalraw);
            this.Controls.Add(this.lines);
            this.Controls.Add(this.btnRemoveRaw);
            this.Controls.Add(this.btnAddRaw);
            this.Controls.Add(this.rawamt);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.rawprice);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.rawqty);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.rawinfo);
            this.Controls.Add(this.rawname);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.editlabel);
            this.Controls.Add(this.despr);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.date1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.convno);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmConversion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CONVERSION";
            this.Load += new System.EventHandler(this.frmConversion_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmConversion_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.history)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockgrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox convno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker date1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox despr;
        private System.Windows.Forms.Label editlabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox rawname;
        private System.Windows.Forms.Label rawinfo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox rawqty;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox rawprice;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox rawamt;
        private System.Windows.Forms.Button btnAddRaw;
        private System.Windows.Forms.Button btnRemoveRaw;
        private System.Windows.Forms.DataGridView lines;
        private System.Windows.Forms.Label totalraw;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox finname;
        private System.Windows.Forms.Label fininfo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox finqty;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox finprice;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox finamt;
        private System.Windows.Forms.Button btnAddFin;
        private System.Windows.Forms.Button btnRemoveFin;
        private System.Windows.Forms.DataGridView flines;
        private System.Windows.Forms.Label totalfin;
        private System.Windows.Forms.Label lblremain;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox searchconv;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView history;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DataGridView stockgrid;
        private System.Windows.Forms.Label hint;
    }
}
