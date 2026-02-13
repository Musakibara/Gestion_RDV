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
    public partial class FrmRDVPatient : Form
    {
        public FrmRDVPatient()
        {
            InitializeComponent();
            ChargerCodesMedecins();
            radioM.Enabled = false;
            radioF.Enabled = false;

        }

        public void ClearFields()
        {
            textCodePat.Clear();
            textNomPat.Clear();
            textDateNaiss.Clear();
            textAdrPat.Clear();

            textNumrdv.Clear();
            //cmbCodeMed.Items.Clear();
            timerdv.Value = DateTime.Now;
            daterdv.Value = DateTime.Now;
            if (radioF.Checked==true)
            {
                radioF.Checked = false;
            }else
                radioM.Checked = false;

            dataGridViewRDV.DataSource = null;

            textCodePat.Focus();
        }

        // Charger les codes médecins dans le ComboBox
        private void ChargerCodesMedecins()
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT CodeMedecin FROM Medecin ORDER BY CodeMedecin";
                MySqlCommand cmd = new MySqlCommand(requete, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                cmbCodeMed.Items.Clear();
                while (reader.Read())
                {
                    cmbCodeMed.Items.Add(reader["CodeMedecin"].ToString());
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des médecins : " + ex.Message);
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
                    textDateNaiss.Text = Convert.ToDateTime(reader["DateNaissance"]).ToString("dd/MM/yyyy");
                    textAdrPat.Text = reader["AdressePatient"].ToString();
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
                else
                {
                    MessageBox.Show("Aucun patient trouvé avec ce code", "Attention",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClearFields();
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Méthode pour charger tous les RDV d'un patient
        private void ChargerRDVPatient(string codePat)
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT r.NumeroRDV AS 'N° RDV', " +
                                 "r.DateRDV AS 'Date RDV', " +
                                 "TIME_FORMAT(r.HeureRDV, '%H:%i') AS 'Heure', " +
                                 "r.CodeMedecin AS 'Code Médecin', " +
                                 "m.SpecialiteMedecin AS 'Spécialité' " +
                                 "FROM rendez_vous r " +
                                 "INNER JOIN Medecin m ON r.CodeMedecin = m.CodeMedecin " +
                                 "WHERE r.CodePatient = @codePat " +
                                 "ORDER BY r.DateRDV DESC, r.HeureRDV DESC";  // Ordre décroissant

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@codePat", codePat);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridViewRDV.DataSource = dt;

                conn.Close();

                // Formater la colonne Date
                if (dataGridViewRDV.Columns["Date RDV"] != null)
                {
                    dataGridViewRDV.Columns["Date RDV"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridViewRDV.Columns["Date RDV"].Width = 100;
                }

                if (dataGridViewRDV.Columns["Heure"] != null)
                {
                    dataGridViewRDV.Columns["Heure"].Width = 80;
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Ce patient n'a aucun rendez-vous", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //MessageBox.Show(dt.Rows.Count + " rendez-vous trouvé(s)", "Succès",
                    //    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Sélectionner la première ligne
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
                    // Récupérer les informations du RDV sélectionné
                    textNumrdv.Text = dataGridViewRDV.SelectedRows[0].Cells["N° RDV"].Value.ToString();
                    cmbCodeMed.Text = dataGridViewRDV.SelectedRows[0].Cells["Code Médecin"].Value.ToString();
                    //cmbCodeMed.Text = dataGridViewRDV.SelectedRows[0].Cells["Code Médecin"].Value.ToString();

                    // Date RDV
                    DateTime dateRdv = Convert.ToDateTime(dataGridViewRDV.SelectedRows[0].Cells["Date RDV"].Value);
                    daterdv.Value = dateRdv;

                    // Heure RDV
                    string heure = dataGridViewRDV.SelectedRows[0].Cells["Heure"].Value.ToString();
                    timerdv.Text = heure;
                }
                catch (Exception)
                {
                    // Ignorer l'erreur si pas de sélection valide
                }
            }
        }

        // Méthode pour afficher les informations d'un médecin
        private void AfficherInfoMedecin(string codeMed)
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
                    string info = "Informations du Médecin\n\n" +
                                  "Code : " + reader["CodeMedecin"].ToString() + "\n" +
                                  "Nom : " + reader["NomMedecin"].ToString() + "\n" +
                                  "Téléphone : " + reader["TelMedecin"].ToString() + "\n" +
                                  "Spécialité : " + reader["SpecialiteMedecin"].ToString();

                    MessageBox.Show(info, "Médecin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // Événement CellClick pour afficher les infos du médecin
        private void dataGridViewRDV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
         
            // Vérifier si on a cliqué sur la colonne "Code Médecin"
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string columnName = dataGridViewRDV.Columns[e.ColumnIndex].Name;

                if (columnName == "Code Médecin")
                {
                    string codeMed = dataGridViewRDV.Rows[e.RowIndex].Cells["Code Médecin"].Value.ToString();

                    // Ouvrir le formulaire de gestion médecin
                    FrmMedecin frmMed = new FrmMedecin(codeMed);
                    frmMed.Show();
                }
            }
        }



        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textCodePat.Text))
            {
                MessageBox.Show("Veuillez saisir un code patient", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textCodePat.Focus();
                return;
            }

            // Charger les informations du patient
            ChargerInfoPatient(textCodePat.Text);

            // Charger les RDV du patient
            ChargerRDVPatient(textCodePat.Text);
        }

        private void btnAddrdv_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textNumrdv.Text))
            {
                MessageBox.Show("Veuillez sélectionner un rendez-vous à modifier", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //// Vérifier que l'heure est valide
            //if (!timerdv.MaskFull)
            //{
            //    MessageBox.Show("Veuillez saisir une heure valide (HH:MM)", "Erreur",
            //        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    maskedTextHeureRDV.Focus();
            //    return;
            //}

            // Validation de l'heure
            string[] parties = timerdv.Text.Split(':');
            int heures = int.Parse(parties[0]);
            int minutes = int.Parse(parties[1]);

            if (heures > 23 || minutes > 59)
            {
                MessageBox.Show("Heure invalide ! L'heure doit être entre 00:00 et 23:59", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                timerdv.Focus();
                return;
            }

            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "UPDATE rendez_vous SET " +
                                 "DateRDV = @dateRDV, " +
                                 "HeureRDV = @heureRDV, " +
                                 "CodeMedecin = @codeMed " +
                                 "WHERE NumeroRDV = @numRDV";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@numRDV", textNumrdv.Text);
                cmd.Parameters.AddWithValue("@dateRDV", daterdv.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@heureRDV", timerdv.Text + ":00");
                cmd.Parameters.AddWithValue("@codeMed", cmbCodeMed.Text);

                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Rendez-vous modifié avec succès !", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Rafraîchir la liste
                    ChargerRDVPatient(textCodePat.Text);
                }
                else
                {
                    MessageBox.Show("Aucune modification effectuée", "Attention",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleterdv_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textNumrdv.Text))
            {
                MessageBox.Show("Veuillez sélectionner un rendez-vous à supprimer", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Êtes-vous sûr de vouloir supprimer ce rendez-vous ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    MySqlConnection conn = Connexion.GetConnection();
                    conn.Open();

                    string requete = "DELETE FROM rendez_vous WHERE NumeroRDV = @numRDV";
                    MySqlCommand cmd = new MySqlCommand(requete, conn);
                    cmd.Parameters.AddWithValue("@numRDV", textNumrdv.Text);

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Rendez-vous supprimé avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Rafraîchir la liste
                        ChargerRDVPatient(textCodePat.Text);

                        // Vider la zone RDV
                        textNumrdv.Clear();
                        cmbCodeMed.Items.Clear();
                        timerdv.Value = DateTime.Now;
                        daterdv.Value = DateTime.Now;
                    }
                    else
                    {
                        MessageBox.Show("Aucun rendez-vous supprimé", "Attention",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
