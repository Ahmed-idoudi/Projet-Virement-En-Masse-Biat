namespace ProjetBiat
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnClose3 = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblPreviewSection = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblCompanySection = new System.Windows.Forms.Label();
            this.cboCompanies = new System.Windows.Forms.ComboBox();
            this.btnNewCompany = new System.Windows.Forms.Button();
            this.btnSaveCompany = new System.Windows.Forms.Button();
            this.btnDeleteCompany = new System.Windows.Forms.Button();
            this.txtCategorie = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMatriculeFiscal = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRibSociete = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtActivite = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRaisonSociale = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panelCopyright = new System.Windows.Forms.Panel();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnSelectExcel = new System.Windows.Forms.Button();
            this.txtExcelPath = new System.Windows.Forms.TextBox();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.pictureBoxSagePartner = new System.Windows.Forms.PictureBox();
            this.pictureBoxSoftway = new System.Windows.Forms.PictureBox();
            this.panelTop.SuspendLayout();
            this.panelCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panelCopyright.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSagePartner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSoftway)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.panelTop.Controls.Add(this.btnClose3);
            this.panelTop.Controls.Add(this.pictureBoxSagePartner);
            this.panelTop.Controls.Add(this.lblSubtitle);
            this.panelTop.Controls.Add(this.pictureBoxSoftway);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 0;
            // 
            // btnClose3
            // 
            this.btnClose3.BackColor = System.Drawing.Color.Red;
            this.btnClose3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose3.ForeColor = System.Drawing.Color.White;
            this.btnClose3.Location = new System.Drawing.Point(1152, 21);
            this.btnClose3.Name = "btnClose3";
            this.btnClose3.Size = new System.Drawing.Size(28, 39);
            this.btnClose3.TabIndex = 100;
            this.btnClose3.Text = "x";
            this.btnClose3.UseVisualStyleBackColor = false;
            this.btnClose3.Click += new System.EventHandler(this.btnClose3_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(500, 20);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(271, 28);
            this.lblSubtitle.TabIndex = 4;
            this.lblSubtitle.Text = "Votre réussite, Notre expertise";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(279, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(343, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Gestion de virement BIAT";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // panelCenter
            // 
            this.panelCenter.BackColor = System.Drawing.Color.White;
            this.panelCenter.Controls.Add(this.button1);
            this.panelCenter.Controls.Add(this.button2);
            this.panelCenter.Controls.Add(this.button3);
            this.panelCenter.Controls.Add(this.label1);
            this.panelCenter.Controls.Add(this.dataGridView1);
            this.panelCenter.Controls.Add(this.lblPreviewSection);
            this.panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenter.Location = new System.Drawing.Point(0, 60);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Size = new System.Drawing.Size(1200, 540);
            this.panelCenter.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(941, 700);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(142, 28);
            this.button1.TabIndex = 14;
            this.button1.Text = "Voir log";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(1105, 700);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(80, 30);
            this.button2.TabIndex = 13;
            this.button2.Text = "Effacer";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(322, 700);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(120, 30);
            this.button3.TabIndex = 12;
            this.button3.Text = "Générer";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(470, 707);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "Prêt";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView1.Location = new System.Drawing.Point(330, 126);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1044, 541);
            this.dataGridView1.TabIndex = 0;
            // 
            // lblPreviewSection
            // 
            this.lblPreviewSection.AutoSize = true;
            this.lblPreviewSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPreviewSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPreviewSection.Location = new System.Drawing.Point(20, 20);
            this.lblPreviewSection.Name = "lblPreviewSection";
            this.lblPreviewSection.Size = new System.Drawing.Size(202, 28);
            this.lblPreviewSection.TabIndex = 1;
            this.lblPreviewSection.Text = "Aperçu des données";
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.lblCompanySection);
            this.panelRight.Controls.Add(this.cboCompanies);
            this.panelRight.Controls.Add(this.btnNewCompany);
            this.panelRight.Controls.Add(this.btnSaveCompany);
            this.panelRight.Controls.Add(this.btnDeleteCompany);
            this.panelRight.Controls.Add(this.txtCategorie);
            this.panelRight.Controls.Add(this.label7);
            this.panelRight.Controls.Add(this.txtMatriculeFiscal);
            this.panelRight.Controls.Add(this.label6);
            this.panelRight.Controls.Add(this.txtRibSociete);
            this.panelRight.Controls.Add(this.label5);
            this.panelRight.Controls.Add(this.txtActivite);
            this.panelRight.Controls.Add(this.label4);
            this.panelRight.Controls.Add(this.txtAdresse);
            this.panelRight.Controls.Add(this.label3);
            this.panelRight.Controls.Add(this.txtRaisonSociale);
            this.panelRight.Controls.Add(this.label2);
            this.panelRight.Controls.Add(this.panelCopyright);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelRight.Location = new System.Drawing.Point(0, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(300, 540);
            this.panelRight.TabIndex = 3;
            // 
            // lblCompanySection
            // 
            this.lblCompanySection.AutoSize = true;
            this.lblCompanySection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCompanySection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCompanySection.Location = new System.Drawing.Point(24, 78);
            this.lblCompanySection.Name = "lblCompanySection";
            this.lblCompanySection.Size = new System.Drawing.Size(81, 28);
            this.lblCompanySection.TabIndex = 12;
            this.lblCompanySection.Text = "Société";
            // 
            // cboCompanies
            // 
            this.cboCompanies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCompanies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboCompanies.FormattingEnabled = true;
            this.cboCompanies.Location = new System.Drawing.Point(25, 149);
            this.cboCompanies.Name = "cboCompanies";
            this.cboCompanies.Size = new System.Drawing.Size(200, 28);
            this.cboCompanies.TabIndex = 13;
            this.cboCompanies.SelectedIndexChanged += new System.EventHandler(this.cboCompanies_SelectedIndexChanged);
            // 
            // btnNewCompany
            // 
            this.btnNewCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnNewCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewCompany.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnNewCompany.ForeColor = System.Drawing.Color.White;
            this.btnNewCompany.Location = new System.Drawing.Point(235, 149);
            this.btnNewCompany.Name = "btnNewCompany";
            this.btnNewCompany.Size = new System.Drawing.Size(50, 23);
            this.btnNewCompany.TabIndex = 14;
            this.btnNewCompany.Text = "+";
            this.btnNewCompany.UseVisualStyleBackColor = false;
            this.btnNewCompany.Click += new System.EventHandler(this.btnNewCompany_Click);
            // 
            // btnSaveCompany
            // 
            this.btnSaveCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnSaveCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCompany.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSaveCompany.ForeColor = System.Drawing.Color.White;
            this.btnSaveCompany.Location = new System.Drawing.Point(25, 519);
            this.btnSaveCompany.Name = "btnSaveCompany";
            this.btnSaveCompany.Size = new System.Drawing.Size(120, 30);
            this.btnSaveCompany.TabIndex = 15;
            this.btnSaveCompany.Text = "Sauvegarder";
            this.btnSaveCompany.UseVisualStyleBackColor = false;
            this.btnSaveCompany.Click += new System.EventHandler(this.btnSaveCompany_Click);
            // 
            // btnDeleteCompany
            // 
            this.btnDeleteCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCompany.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDeleteCompany.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCompany.Location = new System.Drawing.Point(165, 519);
            this.btnDeleteCompany.Name = "btnDeleteCompany";
            this.btnDeleteCompany.Size = new System.Drawing.Size(120, 30);
            this.btnDeleteCompany.TabIndex = 16;
            this.btnDeleteCompany.Text = "Supprimer";
            this.btnDeleteCompany.UseVisualStyleBackColor = false;
            this.btnDeleteCompany.Click += new System.EventHandler(this.btnDeleteCompany_Click);
            // 
            // txtCategorie
            // 
            this.txtCategorie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCategorie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCategorie.Location = new System.Drawing.Point(25, 479);
            this.txtCategorie.Name = "txtCategorie";
            this.txtCategorie.Size = new System.Drawing.Size(260, 27);
            this.txtCategorie.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label7.Location = new System.Drawing.Point(25, 459);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 20);
            this.label7.TabIndex = 10;
            this.label7.Text = "Catégorie:";
            // 
            // txtMatriculeFiscal
            // 
            this.txtMatriculeFiscal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatriculeFiscal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMatriculeFiscal.Location = new System.Drawing.Point(25, 419);
            this.txtMatriculeFiscal.Name = "txtMatriculeFiscal";
            this.txtMatriculeFiscal.Size = new System.Drawing.Size(260, 27);
            this.txtMatriculeFiscal.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label6.Location = new System.Drawing.Point(25, 399);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 20);
            this.label6.TabIndex = 8;
            this.label6.Text = "Matricule Fiscal:";
            // 
            // txtRibSociete
            // 
            this.txtRibSociete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRibSociete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRibSociete.Location = new System.Drawing.Point(25, 359);
            this.txtRibSociete.Name = "txtRibSociete";
            this.txtRibSociete.Size = new System.Drawing.Size(260, 27);
            this.txtRibSociete.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(25, 339);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 20);
            this.label5.TabIndex = 6;
            this.label5.Text = "RIB Société:";
            // 
            // txtActivite
            // 
            this.txtActivite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtActivite.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtActivite.Location = new System.Drawing.Point(25, 299);
            this.txtActivite.Name = "txtActivite";
            this.txtActivite.Size = new System.Drawing.Size(260, 27);
            this.txtActivite.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(25, 279);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Activité:";
            // 
            // txtAdresse
            // 
            this.txtAdresse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdresse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAdresse.Location = new System.Drawing.Point(25, 249);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.Size = new System.Drawing.Size(260, 27);
            this.txtAdresse.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(21, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Adresse:";
            // 
            // txtRaisonSociale
            // 
            this.txtRaisonSociale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRaisonSociale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRaisonSociale.Location = new System.Drawing.Point(25, 199);
            this.txtRaisonSociale.Name = "txtRaisonSociale";
            this.txtRaisonSociale.Size = new System.Drawing.Size(260, 27);
            this.txtRaisonSociale.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(25, 179);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Raison Sociale:";
            // 
            // panelCopyright
            // 
            this.panelCopyright.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelCopyright.Controls.Add(this.lblCopyright);
            this.panelCopyright.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCopyright.Location = new System.Drawing.Point(0, 512);
            this.panelCopyright.Name = "panelCopyright";
            this.panelCopyright.Size = new System.Drawing.Size(300, 28);
            this.panelCopyright.TabIndex = 101;
            // 
            // lblCopyright
            // 
            this.lblCopyright.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCopyright.AutoSize = true;
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCopyright.Location = new System.Drawing.Point(10, 5);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(291, 20);
            this.lblCopyright.TabIndex = 0;
            this.lblCopyright.Text = "Etat virement BIAT © Softway Tunisie 2025";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.btnSelectExcel);
            this.panelHeader.Controls.Add(this.txtExcelPath);
            this.panelHeader.Controls.Add(this.pictureBoxLogo);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(300, 60);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 120);
            this.panelHeader.TabIndex = 100;
            // 
            // btnSelectExcel
            // 
            this.btnSelectExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSelectExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSelectExcel.ForeColor = System.Drawing.Color.White;
            this.btnSelectExcel.Location = new System.Drawing.Point(47, 79);
            this.btnSelectExcel.Name = "btnSelectExcel";
            this.btnSelectExcel.Size = new System.Drawing.Size(181, 27);
            this.btnSelectExcel.TabIndex = 8;
            this.btnSelectExcel.Text = "Parcourir";
            this.btnSelectExcel.UseVisualStyleBackColor = false;
            this.btnSelectExcel.Click += new System.EventHandler(this.btnSelectExcel_Click);
            // 
            // txtExcelPath
            // 
            this.txtExcelPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtExcelPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtExcelPath.Location = new System.Drawing.Point(245, 79);
            this.txtExcelPath.Name = "txtExcelPath";
            this.txtExcelPath.ReadOnly = true;
            this.txtExcelPath.Size = new System.Drawing.Size(518, 27);
            this.txtExcelPath.TabIndex = 7;
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::ProjetBiat.Properties.Resources.Biat;
            this.pictureBoxLogo.Location = new System.Drawing.Point(228, 13);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(40, 40);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop = false;
            // 
            // pictureBoxSagePartner
            // 
            this.pictureBoxSagePartner.Location = new System.Drawing.Point(947, 10);
            this.pictureBoxSagePartner.Name = "pictureBoxSagePartner";
            this.pictureBoxSagePartner.Size = new System.Drawing.Size(134, 40);
            this.pictureBoxSagePartner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSagePartner.TabIndex = 3;
            this.pictureBoxSagePartner.TabStop = false;
            // 
            // pictureBoxSoftway
            // 
            this.pictureBoxSoftway.Location = new System.Drawing.Point(20, 10);
            this.pictureBoxSoftway.Name = "pictureBoxSoftway";
            this.pictureBoxSoftway.Size = new System.Drawing.Size(163, 40);
            this.pictureBoxSoftway.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxSoftway.TabIndex = 2;
            this.pictureBoxSoftway.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelCenter);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1000, 500);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Virement en masse ou multiple BIAT";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelCopyright.ResumeLayout(false);
            this.panelCopyright.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSagePartner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSoftway)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Label lblPreviewSection;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblCompanySection;
        private System.Windows.Forms.ComboBox cboCompanies;
        private System.Windows.Forms.Button btnNewCompany;
        private System.Windows.Forms.Button btnSaveCompany;
        private System.Windows.Forms.Button btnDeleteCompany;
        private System.Windows.Forms.TextBox txtCategorie;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMatriculeFiscal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRibSociete;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtActivite;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRaisonSociale;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClose3;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBoxSagePartner;
        private System.Windows.Forms.PictureBox pictureBoxSoftway;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Button btnSelectExcel;
        private System.Windows.Forms.TextBox txtExcelPath;
        private System.Windows.Forms.Panel panelCopyright;
        private System.Windows.Forms.Label lblCopyright;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label1;
    }
}

