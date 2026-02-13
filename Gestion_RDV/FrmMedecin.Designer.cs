namespace Gestion_RDV
{
    partial class FrmMedecin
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
            this.code = new System.Windows.Forms.Label();
            this.textCodeMed = new System.Windows.Forms.TextBox();
            this.textNomMed = new System.Windows.Forms.TextBox();
            this.Lblnom = new System.Windows.Forms.Label();
            this.Lbltel = new System.Windows.Forms.Label();
            this.LbldateEm = new System.Windows.Forms.Label();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.dateEmbauche = new System.Windows.Forms.DateTimePicker();
            this.maskedTextTel = new System.Windows.Forms.MaskedTextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.cmbSpecialite = new System.Windows.Forms.ComboBox();
            this.Lblspecialite = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnQuitter);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.cmbSpecialite);
            this.groupBox1.Controls.Add(this.maskedTextTel);
            this.groupBox1.Controls.Add(this.dateEmbauche);
            this.groupBox1.Controls.Add(this.btnNouveau);
            this.groupBox1.Controls.Add(this.Lblspecialite);
            this.groupBox1.Controls.Add(this.LbldateEm);
            this.groupBox1.Controls.Add(this.Lbltel);
            this.groupBox1.Controls.Add(this.textNomMed);
            this.groupBox1.Controls.Add(this.Lblnom);
            this.groupBox1.Controls.Add(this.textCodeMed);
            this.groupBox1.Controls.Add(this.code);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(38, 49);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(714, 357);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "GESTION DES MEDECINS";
            // 
            // code
            // 
            this.code.AutoSize = true;
            this.code.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.code.Location = new System.Drawing.Point(43, 53);
            this.code.Name = "code";
            this.code.Size = new System.Drawing.Size(58, 20);
            this.code.TabIndex = 0;
            this.code.Text = "CODE";
            // 
            // textCodeMed
            // 
            this.textCodeMed.Location = new System.Drawing.Point(271, 47);
            this.textCodeMed.Name = "textCodeMed";
            this.textCodeMed.Size = new System.Drawing.Size(191, 28);
            this.textCodeMed.TabIndex = 2;
            // 
            // textNomMed
            // 
            this.textNomMed.Location = new System.Drawing.Point(271, 94);
            this.textNomMed.Name = "textNomMed";
            this.textNomMed.Size = new System.Drawing.Size(191, 28);
            this.textNomMed.TabIndex = 4;
            // 
            // Lblnom
            // 
            this.Lblnom.AutoSize = true;
            this.Lblnom.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lblnom.Location = new System.Drawing.Point(43, 97);
            this.Lblnom.Name = "Lblnom";
            this.Lblnom.Size = new System.Drawing.Size(51, 20);
            this.Lblnom.TabIndex = 3;
            this.Lblnom.Text = "NOM";
            // 
            // Lbltel
            // 
            this.Lbltel.AutoSize = true;
            this.Lbltel.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbltel.Location = new System.Drawing.Point(43, 148);
            this.Lbltel.Name = "Lbltel";
            this.Lbltel.Size = new System.Drawing.Size(43, 20);
            this.Lbltel.TabIndex = 5;
            this.Lbltel.Text = "TEL";
            // 
            // LbldateEm
            // 
            this.LbldateEm.AutoSize = true;
            this.LbldateEm.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbldateEm.Location = new System.Drawing.Point(43, 195);
            this.LbldateEm.Name = "LbldateEm";
            this.LbldateEm.Size = new System.Drawing.Size(160, 20);
            this.LbldateEm.TabIndex = 7;
            this.LbldateEm.Text = "DATE EMBAUCHE";
            // 
            // btnNouveau
            // 
            this.btnNouveau.Location = new System.Drawing.Point(524, 46);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(167, 35);
            this.btnNouveau.TabIndex = 10;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // dateEmbauche
            // 
            this.dateEmbauche.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateEmbauche.Location = new System.Drawing.Point(271, 195);
            this.dateEmbauche.Name = "dateEmbauche";
            this.dateEmbauche.Size = new System.Drawing.Size(191, 28);
            this.dateEmbauche.TabIndex = 11;
            // 
            // maskedTextTel
            // 
            this.maskedTextTel.Location = new System.Drawing.Point(271, 145);
            this.maskedTextTel.Mask = "99999";
            this.maskedTextTel.Name = "maskedTextTel";
            this.maskedTextTel.RejectInputOnFirstFailure = true;
            this.maskedTextTel.Size = new System.Drawing.Size(191, 28);
            this.maskedTextTel.TabIndex = 12;
            this.maskedTextTel.ValidatingType = typeof(int);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(524, 90);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(167, 35);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Recherche";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(524, 141);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(167, 35);
            this.btnAdd.TabIndex = 15;
            this.btnAdd.Text = "Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(524, 188);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(167, 35);
            this.btnUpdate.TabIndex = 16;
            this.btnUpdate.Text = "Modifier";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(524, 242);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(167, 35);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "Supprimer";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(524, 300);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(167, 35);
            this.btnQuitter.TabIndex = 18;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // cmbSpecialite
            // 
            this.cmbSpecialite.FormattingEnabled = true;
            this.cmbSpecialite.Location = new System.Drawing.Point(271, 249);
            this.cmbSpecialite.Name = "cmbSpecialite";
            this.cmbSpecialite.Size = new System.Drawing.Size(191, 28);
            this.cmbSpecialite.TabIndex = 13;
            // 
            // Lblspecialite
            // 
            this.Lblspecialite.AutoSize = true;
            this.Lblspecialite.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lblspecialite.Location = new System.Drawing.Point(43, 249);
            this.Lblspecialite.Name = "Lblspecialite";
            this.Lblspecialite.Size = new System.Drawing.Size(111, 20);
            this.Lblspecialite.TabIndex = 9;
            this.Lblspecialite.Text = "SPECIALITE";
            // 
            // FrmMedecin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 428);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMedecin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des médecins";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label LbldateEm;
        private System.Windows.Forms.Label Lbltel;
        private System.Windows.Forms.TextBox textNomMed;
        private System.Windows.Forms.Label Lblnom;
        private System.Windows.Forms.TextBox textCodeMed;
        private System.Windows.Forms.Label code;
        private System.Windows.Forms.DateTimePicker dateEmbauche;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.MaskedTextBox maskedTextTel;
        private System.Windows.Forms.ComboBox cmbSpecialite;
        private System.Windows.Forms.Label Lblspecialite;
    }
}