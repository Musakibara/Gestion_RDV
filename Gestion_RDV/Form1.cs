using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_RDV
{
    public partial class Form1 : Form
    {
        public string codeMedecin;
        public Form1()
        {
            InitializeComponent();
        }

        private void medecinsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //instancier le formulaire FrmMedecin
            FrmMedecin frm = new FrmMedecin(codeMedecin);
            //definir le formulaire medecin comme enfant du formulaire principal (formulaire parent)
            frm.MdiParent = this;
            //afficher le formulaire medecin
            lblwelcome.Text = "";
            frm.Show();
        }

        private void medecinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRDV frm = new FrmRDV();
            frm.MdiParent = this;
            lblwelcome.Text = "";
            frm.Show();
        }

        private void patientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPatient frm = new FrmPatient();
            frm.MdiParent = this;
            lblwelcome.Text = "";
            frm.Show();
        }

        private void ajouterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmListAll frm = new FrmListAll();
            frm.MdiParent = this;
            lblwelcome.Text = "";
            frm.Show();
        }

        private void rechercherRDVParDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRechercherRDVParDate frm = new FrmRechercherRDVParDate();
            frm.MdiParent = this;
            lblwelcome.Text = "";
            frm.Show();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void afficherLesRDVDunPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRDVPatient frm = new FrmRDVPatient();
            frm.MdiParent = this;
            lblwelcome.Text = "";
            frm.Show();
        }
    }
}
