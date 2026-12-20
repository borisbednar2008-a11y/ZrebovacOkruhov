namespace ZrebovacOkruhov
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gbSkuska = new System.Windows.Forms.GroupBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.lblOkruh = new System.Windows.Forms.Label();
            this.lblFaza = new System.Windows.Forms.Label();
            this.lblCas = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnZrebovat = new System.Windows.Forms.Button();
            this.btnDalej = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblPriprava = new System.Windows.Forms.Label();
            this.nudPriprava = new System.Windows.Forms.NumericUpDown();
            this.lblOdpoved = new System.Windows.Forms.Label();
            this.nudOdpoved = new System.Windows.Forms.NumericUpDown();
            this.lblZnamka = new System.Windows.Forms.Label();
            this.nudZnamka = new System.Windows.Forms.NumericUpDown();
            this.btnOhodnotit = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabOkruhy = new System.Windows.Forms.TabPage();
            this.dgvOkruhy = new System.Windows.Forms.DataGridView();
            this.colCast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNazov = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZnamka = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colListky = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNovaCast = new System.Windows.Forms.Label();
            this.cbNovaCast = new System.Windows.Forms.ComboBox();
            this.lblNovyOkruh = new System.Windows.Forms.Label();
            this.txtNovyOkruh = new System.Windows.Forms.TextBox();
            this.btnPridat = new System.Windows.Forms.Button();
            this.btnVymazat = new System.Windows.Forms.Button();
            this.tabKontrola = new System.Windows.Forms.TabPage();
            this.lblKontrola = new System.Windows.Forms.Label();
            this.clbBody = new System.Windows.Forms.CheckedListBox();
            this.lblSpomenute = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbSkuska.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriprava)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOdpoved)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudZnamka)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabOkruhy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOkruhy)).BeginInit();
            this.tabKontrola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbSkuska
            // 
            this.gbSkuska.Controls.Add(this.lblFilter);
            this.gbSkuska.Controls.Add(this.cbFilter);
            this.gbSkuska.Controls.Add(this.lblOkruh);
            this.gbSkuska.Controls.Add(this.lblFaza);
            this.gbSkuska.Controls.Add(this.lblCas);
            this.gbSkuska.Controls.Add(this.progressBar1);
            this.gbSkuska.Controls.Add(this.btnZrebovat);
            this.gbSkuska.Controls.Add(this.btnDalej);
            this.gbSkuska.Controls.Add(this.btnStop);
            this.gbSkuska.Controls.Add(this.lblPriprava);
            this.gbSkuska.Controls.Add(this.nudPriprava);
            this.gbSkuska.Controls.Add(this.lblOdpoved);
            this.gbSkuska.Controls.Add(this.nudOdpoved);
            this.gbSkuska.Controls.Add(this.lblZnamka);
            this.gbSkuska.Controls.Add(this.nudZnamka);
            this.gbSkuska.Controls.Add(this.btnOhodnotit);
            this.gbSkuska.Location = new System.Drawing.Point(12, 12);
            this.gbSkuska.Name = "gbSkuska";
            this.gbSkuska.Size = new System.Drawing.Size(440, 576);
            this.gbSkuska.TabIndex = 0;
            this.gbSkuska.TabStop = false;
            this.gbSkuska.Text = "Skúška";
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(16, 33);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(96, 23);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Žrebovať z:";
            // 
            // cbFilter
            // 
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.Location = new System.Drawing.Point(124, 30);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(300, 31);
            this.cbFilter.TabIndex = 1;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // lblOkruh
            // 
            this.lblOkruh.BackColor = System.Drawing.Color.White;
            this.lblOkruh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOkruh.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblOkruh.Location = new System.Drawing.Point(16, 70);
            this.lblOkruh.Name = "lblOkruh";
            this.lblOkruh.Padding = new System.Windows.Forms.Padding(8);
            this.lblOkruh.Size = new System.Drawing.Size(408, 130);
            this.lblOkruh.TabIndex = 2;
            this.lblOkruh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFaza
            // 
            this.lblFaza.Location = new System.Drawing.Point(16, 212);
            this.lblFaza.Name = "lblFaza";
            this.lblFaza.Size = new System.Drawing.Size(408, 24);
            this.lblFaza.TabIndex = 3;
            this.lblFaza.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCas
            // 
            this.lblCas.Font = new System.Drawing.Font("Segoe UI", 36F);
            this.lblCas.Location = new System.Drawing.Point(16, 236);
            this.lblCas.Name = "lblCas";
            this.lblCas.Size = new System.Drawing.Size(408, 70);
            this.lblCas.TabIndex = 4;
            this.lblCas.Text = "00:00";
            this.lblCas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(16, 312);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(408, 14);
            this.progressBar1.TabIndex = 5;
            // 
            // btnZrebovat
            // 
            this.btnZrebovat.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.btnZrebovat.Location = new System.Drawing.Point(16, 342);
            this.btnZrebovat.Name = "btnZrebovat";
            this.btnZrebovat.Size = new System.Drawing.Size(408, 46);
            this.btnZrebovat.TabIndex = 6;
            this.btnZrebovat.Text = "Žrebovať";
            this.btnZrebovat.UseVisualStyleBackColor = true;
            this.btnZrebovat.Click += new System.EventHandler(this.btnZrebovat_Click);
            // 
            // btnDalej
            // 
            this.btnDalej.Location = new System.Drawing.Point(16, 396);
            this.btnDalej.Name = "btnDalej";
            this.btnDalej.Size = new System.Drawing.Size(200, 34);
            this.btnDalej.TabIndex = 7;
            this.btnDalej.Text = "Ďalej";
            this.btnDalej.UseVisualStyleBackColor = true;
            this.btnDalej.Click += new System.EventHandler(this.btnDalej_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(224, 396);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(200, 34);
            this.btnStop.TabIndex = 8;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblPriprava
            // 
            this.lblPriprava.AutoSize = true;
            this.lblPriprava.Location = new System.Drawing.Point(16, 455);
            this.lblPriprava.Name = "lblPriprava";
            this.lblPriprava.Size = new System.Drawing.Size(120, 23);
            this.lblPriprava.TabIndex = 9;
            this.lblPriprava.Text = "Príprava (min):";
            // 
            // nudPriprava
            // 
            this.nudPriprava.Location = new System.Drawing.Point(146, 452);
            this.nudPriprava.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudPriprava.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPriprava.Name = "nudPriprava";
            this.nudPriprava.Size = new System.Drawing.Size(70, 30);
            this.nudPriprava.TabIndex = 10;
            this.nudPriprava.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblOdpoved
            // 
            this.lblOdpoved.AutoSize = true;
            this.lblOdpoved.Location = new System.Drawing.Point(224, 455);
            this.lblOdpoved.Name = "lblOdpoved";
            this.lblOdpoved.Size = new System.Drawing.Size(129, 23);
            this.lblOdpoved.TabIndex = 11;
            this.lblOdpoved.Text = "Odpoveď (min):";
            // 
            // nudOdpoved
            // 
            this.nudOdpoved.Location = new System.Drawing.Point(354, 452);
            this.nudOdpoved.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudOdpoved.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudOdpoved.Name = "nudOdpoved";
            this.nudOdpoved.Size = new System.Drawing.Size(70, 30);
            this.nudOdpoved.TabIndex = 12;
            this.nudOdpoved.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblZnamka
            // 
            this.lblZnamka.AutoSize = true;
            this.lblZnamka.Location = new System.Drawing.Point(16, 515);
            this.lblZnamka.Name = "lblZnamka";
            this.lblZnamka.Size = new System.Drawing.Size(117, 23);
            this.lblZnamka.TabIndex = 13;
            this.lblZnamka.Text = "Známka (1–5):";
            // 
            // nudZnamka
            // 
            this.nudZnamka.Location = new System.Drawing.Point(146, 512);
            this.nudZnamka.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudZnamka.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudZnamka.Name = "nudZnamka";
            this.nudZnamka.Size = new System.Drawing.Size(70, 30);
            this.nudZnamka.TabIndex = 14;
            this.nudZnamka.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // btnOhodnotit
            // 
            this.btnOhodnotit.Location = new System.Drawing.Point(224, 507);
            this.btnOhodnotit.Name = "btnOhodnotit";
            this.btnOhodnotit.Size = new System.Drawing.Size(200, 34);
            this.btnOhodnotit.TabIndex = 15;
            this.btnOhodnotit.Text = "Ohodnotiť";
            this.btnOhodnotit.UseVisualStyleBackColor = true;
            this.btnOhodnotit.Click += new System.EventHandler(this.btnOhodnotit_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabOkruhy);
            this.tabControl1.Controls.Add(this.tabKontrola);
            this.tabControl1.Location = new System.Drawing.Point(464, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(584, 576);
            this.tabControl1.TabIndex = 1;
            // 
            // tabOkruhy
            // 
            this.tabOkruhy.Controls.Add(this.dgvOkruhy);
            this.tabOkruhy.Controls.Add(this.lblNovaCast);
            this.tabOkruhy.Controls.Add(this.cbNovaCast);
            this.tabOkruhy.Controls.Add(this.lblNovyOkruh);
            this.tabOkruhy.Controls.Add(this.txtNovyOkruh);
            this.tabOkruhy.Controls.Add(this.btnPridat);
            this.tabOkruhy.Controls.Add(this.btnVymazat);
            this.tabOkruhy.Location = new System.Drawing.Point(4, 32);
            this.tabOkruhy.Name = "tabOkruhy";
            this.tabOkruhy.Size = new System.Drawing.Size(576, 540);
            this.tabOkruhy.TabIndex = 0;
            this.tabOkruhy.Text = "Okruhy";
            this.tabOkruhy.UseVisualStyleBackColor = true;
            // 
            // dgvOkruhy
            // 
            this.dgvOkruhy.AllowUserToAddRows = false;
            this.dgvOkruhy.AllowUserToDeleteRows = false;
            this.dgvOkruhy.AllowUserToResizeRows = false;
            this.dgvOkruhy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOkruhy.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvOkruhy.BackgroundColor = System.Drawing.Color.White;
            this.dgvOkruhy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOkruhy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCast,
            this.colNazov,
            this.colZnamka,
            this.colListky});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOkruhy.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOkruhy.Location = new System.Drawing.Point(16, 12);
            this.dgvOkruhy.MultiSelect = false;
            this.dgvOkruhy.Name = "dgvOkruhy";
            this.dgvOkruhy.ReadOnly = true;
            this.dgvOkruhy.RowHeadersVisible = false;
            this.dgvOkruhy.RowHeadersWidth = 51;
            this.dgvOkruhy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOkruhy.Size = new System.Drawing.Size(544, 400);
            this.dgvOkruhy.TabIndex = 0;
            this.dgvOkruhy.SelectionChanged += new System.EventHandler(this.dgvOkruhy_SelectionChanged);
            // 
            // colCast
            // 
            this.colCast.HeaderText = "Časť";
            this.colCast.MinimumWidth = 6;
            this.colCast.Name = "colCast";
            this.colCast.ReadOnly = true;
            this.colCast.Width = 105;
            // 
            // colNazov
            // 
            this.colNazov.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNazov.HeaderText = "Okruh";
            this.colNazov.MinimumWidth = 6;
            this.colNazov.Name = "colNazov";
            this.colNazov.ReadOnly = true;
            // 
            // colZnamka
            // 
            this.colZnamka.HeaderText = "Známka";
            this.colZnamka.MinimumWidth = 6;
            this.colZnamka.Name = "colZnamka";
            this.colZnamka.ReadOnly = true;
            this.colZnamka.Width = 80;
            // 
            // colListky
            // 
            this.colListky.HeaderText = "Lístky";
            this.colListky.MinimumWidth = 6;
            this.colListky.Name = "colListky";
            this.colListky.ReadOnly = true;
            this.colListky.ToolTipText = "Koľko lístkov má okruh v klobúku. Viac lístkov znamená väčšiu šancu.";
            this.colListky.Width = 70;
            // 
            // lblNovaCast
            // 
            this.lblNovaCast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNovaCast.AutoSize = true;
            this.lblNovaCast.Location = new System.Drawing.Point(16, 431);
            this.lblNovaCast.Name = "lblNovaCast";
            this.lblNovaCast.Size = new System.Drawing.Size(48, 23);
            this.lblNovaCast.TabIndex = 1;
            this.lblNovaCast.Text = "Časť:";
            // 
            // cbNovaCast
            // 
            this.cbNovaCast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cbNovaCast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNovaCast.Location = new System.Drawing.Point(80, 428);
            this.cbNovaCast.Name = "cbNovaCast";
            this.cbNovaCast.Size = new System.Drawing.Size(160, 31);
            this.cbNovaCast.TabIndex = 2;
            // 
            // lblNovyOkruh
            // 
            this.lblNovyOkruh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNovyOkruh.AutoSize = true;
            this.lblNovyOkruh.Location = new System.Drawing.Point(16, 465);
            this.lblNovyOkruh.Name = "lblNovyOkruh";
            this.lblNovyOkruh.Size = new System.Drawing.Size(61, 23);
            this.lblNovyOkruh.TabIndex = 3;
            this.lblNovyOkruh.Text = "Okruh:";
            // 
            // txtNovyOkruh
            // 
            this.txtNovyOkruh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNovyOkruh.Location = new System.Drawing.Point(80, 462);
            this.txtNovyOkruh.MaxLength = 200;
            this.txtNovyOkruh.Name = "txtNovyOkruh";
            this.txtNovyOkruh.Size = new System.Drawing.Size(464, 30);
            this.txtNovyOkruh.TabIndex = 4;
            this.txtNovyOkruh.TextChanged += new System.EventHandler(this.txtNovyOkruh_TextChanged);
            // 
            // btnPridat
            // 
            this.btnPridat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPridat.Location = new System.Drawing.Point(80, 502);
            this.btnPridat.Name = "btnPridat";
            this.btnPridat.Size = new System.Drawing.Size(140, 34);
            this.btnPridat.TabIndex = 5;
            this.btnPridat.Text = "Pridať";
            this.btnPridat.UseVisualStyleBackColor = true;
            this.btnPridat.Click += new System.EventHandler(this.btnPridat_Click);
            // 
            // btnVymazat
            // 
            this.btnVymazat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVymazat.Location = new System.Drawing.Point(228, 502);
            this.btnVymazat.Name = "btnVymazat";
            this.btnVymazat.Size = new System.Drawing.Size(140, 34);
            this.btnVymazat.TabIndex = 6;
            this.btnVymazat.Text = "Vymazať vybraný";
            this.btnVymazat.UseVisualStyleBackColor = true;
            this.btnVymazat.Click += new System.EventHandler(this.btnVymazat_Click);
            // 
            // tabKontrola
            // 
            this.tabKontrola.Controls.Add(this.lblKontrola);
            this.tabKontrola.Controls.Add(this.clbBody);
            this.tabKontrola.Controls.Add(this.lblSpomenute);
            this.tabKontrola.Location = new System.Drawing.Point(4, 32);
            this.tabKontrola.Name = "tabKontrola";
            this.tabKontrola.Size = new System.Drawing.Size(576, 540);
            this.tabKontrola.TabIndex = 1;
            this.tabKontrola.Text = "Kontrola odpovede";
            this.tabKontrola.UseVisualStyleBackColor = true;
            // 
            // lblKontrola
            // 
            this.lblKontrola.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKontrola.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblKontrola.Location = new System.Drawing.Point(16, 12);
            this.lblKontrola.Name = "lblKontrola";
            this.lblKontrola.Size = new System.Drawing.Size(544, 44);
            this.lblKontrola.TabIndex = 0;
            // 
            // clbBody
            // 
            this.clbBody.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.clbBody.CheckOnClick = true;
            this.clbBody.HorizontalScrollbar = true;
            this.clbBody.IntegralHeight = false;
            this.clbBody.Location = new System.Drawing.Point(16, 62);
            this.clbBody.Name = "clbBody";
            this.clbBody.Size = new System.Drawing.Size(544, 434);
            this.clbBody.TabIndex = 1;
            this.clbBody.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbBody_ItemCheck);
            // 
            // lblSpomenute
            // 
            this.lblSpomenute.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSpomenute.Location = new System.Drawing.Point(16, 508);
            this.lblSpomenute.Name = "lblSpomenute";
            this.lblSpomenute.Size = new System.Drawing.Size(544, 24);
            this.lblSpomenute.TabIndex = 2;
            // 
            // timer1
            // 
            this.timer1.Interval = 250;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 600);
            this.Controls.Add(this.gbSkuska);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1076, 639);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Žrebovač maturitných okruhov – slovenčina";
            this.gbSkuska.ResumeLayout(false);
            this.gbSkuska.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriprava)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOdpoved)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudZnamka)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabOkruhy.ResumeLayout(false);
            this.tabOkruhy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOkruhy)).EndInit();
            this.tabKontrola.ResumeLayout(false);
            this.tabKontrola.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSkuska;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label lblOkruh;
        private System.Windows.Forms.Label lblFaza;
        private System.Windows.Forms.Label lblCas;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnZrebovat;
        private System.Windows.Forms.Button btnDalej;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblPriprava;
        private System.Windows.Forms.NumericUpDown nudPriprava;
        private System.Windows.Forms.Label lblOdpoved;
        private System.Windows.Forms.NumericUpDown nudOdpoved;
        private System.Windows.Forms.Label lblZnamka;
        private System.Windows.Forms.NumericUpDown nudZnamka;
        private System.Windows.Forms.Button btnOhodnotit;
        private System.Windows.Forms.TabPage tabOkruhy;
        private System.Windows.Forms.DataGridView dgvOkruhy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCast;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNazov;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZnamka;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListky;
        private System.Windows.Forms.Label lblNovaCast;
        private System.Windows.Forms.ComboBox cbNovaCast;
        private System.Windows.Forms.Label lblNovyOkruh;
        private System.Windows.Forms.TextBox txtNovyOkruh;
        private System.Windows.Forms.Button btnPridat;
        private System.Windows.Forms.Button btnVymazat;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabKontrola;
        private System.Windows.Forms.Label lblKontrola;
        private System.Windows.Forms.CheckedListBox clbBody;
        private System.Windows.Forms.Label lblSpomenute;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
