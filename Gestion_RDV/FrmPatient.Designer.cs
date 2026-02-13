namespace Gestion_RDV
{
    partial class FrmPatient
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioF = new System.Windows.Forms.RadioButton();
            this.radioM = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dateNaiss = new System.Windows.Forms.DateTimePicker();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.Lbltel = new System.Windows.Forms.Label();
            this.textNomPat = new System.Windows.Forms.TextBox();
            this.Lblnom = new System.Windows.Forms.Label();
            this.textCodePat = new System.Windows.Forms.TextBox();
            this.code = new System.Windows.Forms.Label();
            this.LbldateEm = new System.Windows.Forms.Label();
            this.textAdresse = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textAdresse);
            this.groupBox1.Controls.Add(this.radioF);
            this.groupBox1.Controls.Add(this.radioM);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnQuitter);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.dateNaiss);
            this.groupBox1.Controls.Add(this.btnNouveau);
            this.groupBox1.Controls.Add(this.LbldateEm);
            this.groupBox1.Controls.Add(this.Lbltel);
            this.groupBox1.Controls.Add(this.textNomPat);
            this.groupBox1.Controls.Add(this.Lblnom);
            this.groupBox1.Controls.Add(this.textCodePat);
            this.groupBox1.Controls.Add(this.code);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(42, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(725, 364);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "GESTION DES PATIENTS";
            // 
            // radioF
            // 
            this.radioF.AutoSize = true;
            this.radioF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioF.Location = new System.Drawing.Point(431, 279);
            this.radioF.Name = "radioF";
            this.radioF.Size = new System.Drawing.Size(40, 24);
            this.radioF.TabIndex = 37;
            this.radioF.TabStop = true;
            this.radioF.Text = "F";
            this.radioF.UseVisualStyleBackColor = true;
            // 
            // radioM
            // 
            this.radioM.AutoSize = true;
            this.radioM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioM.Location = new System.Drawing.Point(302, 283);
            this.radioM.Name = "radioM";
            this.radioM.Size = new System.Drawing.Size(47, 24);
            this.radioM.TabIndex = 36;
            this.radioM.TabStop = true;
            this.radioM.Text = "M";
            this.radioM.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(52, 283);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 20);
            this.label2.TabIndex = 35;
            this.label2.Text = "SEXE";
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(533, 306);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(167, 35);
            this.btnQuitter.TabIndex = 34;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(533, 248);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(167, 35);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.Text = "Supprimer";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(533, 194);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(167, 35);
            this.btnUpdate.TabIndex = 32;
            this.btnUpdate.Text = "Modifier";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(533, 147);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(167, 35);
            this.btnAdd.TabIndex = 31;
            this.btnAdd.Text = "Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(533, 96);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(167, 35);
            this.btnSearch.TabIndex = 30;
            this.btnSearch.Text = "Recherche";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dateNaiss
            // 
            this.dateNaiss.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateNaiss.Location = new System.Drawing.Point(302, 209);
            this.dateNaiss.Name = "dateNaiss";
            this.dateNaiss.Size = new System.Drawing.Size(169, 28);
            this.dateNaiss.TabIndex = 27;
            // 
            // btnNouveau
            // 
            this.btnNouveau.Location = new System.Drawing.Point(533, 52);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(167, 35);
            this.btnNouveau.TabIndex = 26;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // Lbltel
            // 
            this.Lbltel.AutoSize = true;
            this.Lbltel.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbltel.Location = new System.Drawing.Point(52, 162);
            this.Lbltel.Name = "Lbltel";
            this.Lbltel.Size = new System.Drawing.Size(88, 20);
            this.Lbltel.TabIndex = 23;
            this.Lbltel.Text = "ADRESSE";
            // 
            // textNomPat
            // 
            this.textNomPat.Location = new System.Drawing.Point(302, 103);
            this.textNomPat.Name = "textNomPat";
            this.textNomPat.Size = new System.Drawing.Size(169, 28);
            this.textNomPat.TabIndex = 22;
            // 
            // Lblnom
            // 
            this.Lblnom.AutoSize = true;
            this.Lblnom.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lblnom.Location = new System.Drawing.Point(52, 111);
            this.Lblnom.Name = "Lblnom";
            this.Lblnom.Size = new System.Drawing.Size(51, 20);
            this.Lblnom.TabIndex = 21;
            this.Lblnom.Text = "NOM";
            // 
            // textCodePat
            // 
            this.textCodePat.Location = new System.Drawing.Point(302, 53);
            this.textCodePat.Name = "textCodePat";
            this.textCodePat.Size = new System.Drawing.Size(169, 28);
            this.textCodePat.TabIndex = 20;
            // 
            // code
            // 
            this.code.AutoSize = true;
            this.code.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.code.Location = new System.Drawing.Point(52, 61);
            this.code.Name = "code";
            this.code.Size = new System.Drawing.Size(58, 20);
            this.code.TabIndex = 19;
            this.code.Text = "CODE";
            // 
            // LbldateEm
            // 
            this.LbldateEm.AutoSize = true;
            this.LbldateEm.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbldateEm.Location = new System.Drawing.Point(52, 215);
            this.LbldateEm.Name = "LbldateEm";
            this.LbldateEm.Size = new System.Drawing.Size(188, 20);
            this.LbldateEm.TabIndex = 24;
            this.LbldateEm.Text = "DATE DE NAISSANCE";
            // 
            // textAdresse
            // 
            this.textAdresse.Location = new System.Drawing.Point(302, 154);
            this.textAdresse.Name = "textAdresse";
            this.textAdresse.Size = new System.Drawing.Size(169, 28);
            this.textAdresse.TabIndex = 38;
            // 
            // FrmPatient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 428);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPatient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des Patients";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DateTimePicker dateNaiss;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Label Lbltel;
        private System.Windows.Forms.TextBox textNomPat;
        private System.Windows.Forms.Label Lblnom;
        private System.Windows.Forms.TextBox textCodePat;
        private System.Windows.Forms.Label code;
        private System.Windows.Forms.RadioButton radioF;
        private System.Windows.Forms.RadioButton radioM;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LbldateEm;
        private System.Windows.Forms.TextBox textAdresse;
    }
}