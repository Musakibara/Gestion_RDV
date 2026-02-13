namespace Gestion_RDV
{
    partial class FrmListAll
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
            this.radioRdv = new System.Windows.Forms.RadioButton();
            this.radioPat = new System.Windows.Forms.RadioButton();
            this.radioMed = new System.Windows.Forms.RadioButton();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioRdv);
            this.groupBox1.Controls.Add(this.radioPat);
            this.groupBox1.Controls.Add(this.radioMed);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(55, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(697, 67);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CHOIX";
            // 
            // radioRdv
            // 
            this.radioRdv.AutoSize = true;
            this.radioRdv.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioRdv.Location = new System.Drawing.Point(545, 27);
            this.radioRdv.Name = "radioRdv";
            this.radioRdv.Size = new System.Drawing.Size(135, 21);
            this.radioRdv.TabIndex = 2;
            this.radioRdv.TabStop = true;
            this.radioRdv.Text = "TOUT LES RDV";
            this.radioRdv.UseVisualStyleBackColor = true;
            this.radioRdv.CheckedChanged += new System.EventHandler(this.radioRdv_CheckedChanged);
            // 
            // radioPat
            // 
            this.radioPat.AutoSize = true;
            this.radioPat.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioPat.Location = new System.Drawing.Point(318, 27);
            this.radioPat.Name = "radioPat";
            this.radioPat.Size = new System.Drawing.Size(171, 21);
            this.radioPat.TabIndex = 1;
            this.radioPat.TabStop = true;
            this.radioPat.Text = "TOUT LES PATIENTS";
            this.radioPat.UseVisualStyleBackColor = true;
            this.radioPat.CheckedChanged += new System.EventHandler(this.radioPat_CheckedChanged);
            // 
            // radioMed
            // 
            this.radioMed.AutoSize = true;
            this.radioMed.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioMed.Location = new System.Drawing.Point(91, 27);
            this.radioMed.Name = "radioMed";
            this.radioMed.Size = new System.Drawing.Size(179, 21);
            this.radioMed.TabIndex = 0;
            this.radioMed.TabStop = true;
            this.radioMed.Text = "TOUT LES MEDECINS";
            this.radioMed.UseVisualStyleBackColor = true;
            this.radioMed.CheckedChanged += new System.EventHandler(this.radioMed_CheckedChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 117);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(776, 290);
            this.dataGridView1.TabIndex = 1;
            // 
            // FrmListAll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 428);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmListAll";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Afficher Tout";
            this.Load += new System.EventHandler(this.FrmListAll_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioRdv;
        private System.Windows.Forms.RadioButton radioPat;
        private System.Windows.Forms.RadioButton radioMed;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}