using MySql.Data.MySqlClient;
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
    public partial class FrmListAll : Form
    {
        public FrmListAll()
        {
            InitializeComponent();

            // Configuration du DataGridView
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            // Cocher "Médecins" par défaut
            radioMed.Checked = true;
        }

        private void radioMed_CheckedChanged(object sender, EventArgs e)
        {
            if (radioMed.Checked)
            {
                AfficherMedecins();
            }
        }

        private void radioPat_CheckedChanged(object sender, EventArgs e)
        {
            if (radioPat.Checked)
            {
                AfficherPatients();
            }
        }

        private void radioRdv_CheckedChanged(object sender, EventArgs e)
        {
            if (radioRdv.Checked)
            {
                AfficherRDV();
            }
        }

        // Méthode pour afficher tous les médecins
        private void AfficherMedecins()
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT CodeMedecin AS 'Code Médecin', " +
                                 "NomMedecin AS 'Nom', " +
                                 "TelMedecin AS 'Téléphone', " +
                                 "DateEmbauche AS 'Date Embauche', " +
                                 "SpecialiteMedecin AS 'Spécialité' " +
                                 "FROM Medecin " +
                                 "ORDER BY CodeMedecin";

                MySqlDataAdapter adapter = new MySqlDataAdapter(requete, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();

                // Message dans la barre de titre ou un label (optionnel)
                this.Text = "Afficher tout - " + dt.Rows.Count + " médecin(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Méthode pour afficher tous les patients
        private void AfficherPatients()
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT CodePatient AS 'Code Patient', " +
                                 "NomPatient AS 'Nom', " +
                                 "AdressePatient AS 'Adresse', " +
                                 "DateNaissance AS 'Date Naissance', " +
                                 "Sexepatient AS 'Sexe' " +
                                 "FROM Patient " +
                                 "ORDER BY CodePatient";

                MySqlDataAdapter adapter = new MySqlDataAdapter(requete, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();

                this.Text = "Afficher tout - " + dt.Rows.Count + " patient(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Méthode pour afficher tous les RDV
        private void AfficherRDV()
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                // Requête avec jointure pour avoir les noms
                //string requete = "SELECT r.NumeroRDV AS 'N° RDV', " +
                //                 "r.CodePatient AS 'Code Patient', " +
                //                 "p.NomPatient AS 'Patient', " +
                //                 "r.CodeMedecin AS 'Code Médecin', " +
                //                 "m.NomMedecin AS 'Médecin', " +
                //                 "r.DateRDV AS 'Date RDV', " +
                //                 "r.HeureRDV AS 'Heure RDV' " +
                //                 "FROM rendez_vous r " +
                //                 "INNER JOIN Patient p ON r.CodePatient = p.CodePatient " +
                //                 "INNER JOIN Medecin m ON r.CodeMedecin = m.CodeMedecin " +
                //                 "ORDER BY r.DateRDV DESC, r.HeureRDV DESC";

                // Requête avec l'ordre demandé : NumRDV, HeureRDV, DateRDV, NomPatient, NomMedecin
                string requete = "SELECT r.NumeroRDV AS 'N° RDV', " +
                                 "r.HeureRDV AS 'Heure RDV', " +
                                 "r.DateRDV AS 'Date RDV', " +
                                 "p.NomPatient AS 'Nom Patient', " +
                                 "m.NomMedecin AS 'Nom Médecin' " +
                                 "FROM rendez_vous r " +
                                 "INNER JOIN Patient p ON r.CodePatient = p.CodePatient " +
                                 "INNER JOIN Medecin m ON r.CodeMedecin = m.CodeMedecin " +
                                 "ORDER BY r.DateRDV DESC, r.HeureRDV DESC";


                MySqlDataAdapter adapter = new MySqlDataAdapter(requete, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();

                this.Text = "Afficher tout - " + dt.Rows.Count + " rendez-vous";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmListAll_Load(object sender, EventArgs e)
        {

        }
    }
}
