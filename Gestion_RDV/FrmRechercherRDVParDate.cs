using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Gestion_RDV
{
    public partial class FrmRechercherRDVParDate : Form
    {
        public FrmRechercherRDVParDate()
        {
            InitializeComponent();

            // Configuration du DataGridView
            dataGridViewRDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRDV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRDV.ReadOnly = true;
            dataGridViewRDV.AllowUserToAddRows = false;
            dataGridViewRDV.AllowUserToDeleteRows = false;
            dataGridViewRDV.MultiSelect = false;
            radioM.Enabled = false;
            radioF.Enabled = false;

        }

        // Méthode pour vider tous les champs
        private void ClearFields()
        {
            dateSearch.Value = DateTime.Now;
            textNomPat.Clear();
            textNomMed.Clear();
            textSpecialite.Clear();
            textDateNaiss.Clear();

            if (radioM.Checked == true)
            {
                radioM.Checked = false;
            }
            else
            {
                radioF.Checked = false;
            }

            dataGridViewRDV.DataSource = null;
        }

        // Bouton OK - Rechercher
        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT r.NumeroRDV AS 'N° RDV', " +
                                "r.dateRDV AS 'DateRDV', " +
                                 "TIME_FORMAT(r.HeureRDV, '%H:%i') AS 'HeureRDV', " +  // Formatter l'heure directement en SQL
                                 "r.CodePatient AS 'Code Patient', " +
                                 "r.CodeMedecin AS 'Code Médecin', " +
                                 "m.SpecialiteMedecin AS 'Spécialité' " +
                                 "FROM rendez_vous r " +
                                 "INNER JOIN Patient p ON r.CodePatient = p.CodePatient " +
                                 "INNER JOIN Medecin m ON r.CodeMedecin = m.CodeMedecin " +
                                 "WHERE r.DateRDV = @dateRDV " +
                                 "ORDER BY r.HeureRDV";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@dateRDV", dateSearch.Value.ToString("yyyy-MM-dd"));

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridViewRDV.DataSource = dt;

                conn.Close();

                // PAS BESOIN DE FORMATER - déjà fait en SQL
                // Juste ajuster la largeur
                if (dataGridViewRDV.Columns["Heure"] != null)
                {
                    dataGridViewRDV.Columns["Heure"].Width = 80;
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Aucun rendez-vous trouvé pour cette date.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                else
                {
                    //MessageBox.Show(dt.Rows.Count + " rendez-vous trouvé(s) pour cette date.", "Succès",
                    //    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Sélectionner la première ligne automatiquement
                    if (dataGridViewRDV.Rows.Count > 0)
                    {
                        dataGridViewRDV.Rows[0].Selected = true;
                        dataGridViewRDV_SelectionChanged(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Événement quand on sélectionne un RDV dans la grille
        private void dataGridViewRDV_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRDV.SelectedRows.Count > 0)
            {
                try
                {
                    // Récupérer les codes du RDV sélectionné
                    string codePat = dataGridViewRDV.SelectedRows[0].Cells["Code Patient"].Value.ToString();
                    string codeMed = dataGridViewRDV.SelectedRows[0].Cells["Code Médecin"].Value.ToString();

                    // Charger les informations
                    ChargerInfoPatient(codePat);
                    ChargerInfoMedecin(codeMed);
                }
                catch (Exception)
                {
                    // Ignorer l'erreur si pas de sélection valide
                }
            }
        }

        // Méthode pour charger les informations d'un patient
        private void ChargerInfoPatient(string codePat)
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT * FROM Patient WHERE CodePatient = @code";
                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", codePat);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textNomPat.Text = reader["NomPatient"].ToString();

                    // Formater la date correctement
                    if (reader["DateNaissance"] != DBNull.Value)
                    {
                        textDateNaiss.Text = Convert.ToDateTime(reader["DateNaissance"]).ToString("dd/MM/yyyy");
                    }

                    string sexe = reader["Sexepatient"].ToString();
                    if (sexe == "M")
                    {
                        radioM.Checked = true;
                        radioF.Checked = false;
                    }
                    else
                    {
                        radioF.Checked = true;
                        radioM.Checked = false;
                    }
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du patient : " + ex.Message);
            }
        }

        // Méthode pour charger les informations d'un médecin
        private void ChargerInfoMedecin(string codeMed)
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT * FROM Medecin WHERE CodeMedecin = @code";
                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", codeMed);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textNomMed.Text = reader["NomMedecin"].ToString();
                    textSpecialite.Text = reader["SpecialiteMedecin"].ToString();
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du médecin : " + ex.Message);
            }
        }

        // Bouton Annuler
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Chargement du formulaire
        private void FrmRechercherRDVParDate_Load(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}