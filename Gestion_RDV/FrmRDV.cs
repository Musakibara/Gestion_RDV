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
    public partial class FrmRDV : Form
    {
        public String radioTest;
        public FrmRDV()
        {
            InitializeComponent();
            radioM.Enabled = false;
            radioF.Enabled = false;

            ChargerCodesPatientsEtMedecins();
        }

        public void clearFields()
        {
            cmbCodePat.SelectedIndex = -1;
            cmbCodeMed.SelectedIndex = -1;
            textNomPat.Clear();
            textNomMed.Clear();
            textSpecialite.Clear();
            daterdv.Value = DateTime.Now;
            timerdv.Value = DateTime.Now;
            if (radioF.Checked)
            {
                radioF.Checked = false;
            }
            else
                radioM.Checked = false;

            cmbCodePat.Focus();
        }

        // Charger les codes des patients et médecins dans les ComboBox
        private void ChargerCodesPatientsEtMedecins()
        {
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                // Charger les codes patients
                string requetePat = "SELECT CodePatient FROM Patient ORDER BY CodePatient";
                MySqlCommand cmdPat = new MySqlCommand(requetePat, conn);
                MySqlDataReader readerPat = cmdPat.ExecuteReader();

                cmbCodePat.Items.Clear();
                while (readerPat.Read())
                {
                    cmbCodePat.Items.Add(readerPat["CodePatient"].ToString());
                }
                readerPat.Close();

                // Charger les codes médecins
                string requeteMed = "SELECT CodeMedecin FROM Medecin ORDER BY CodeMedecin";
                MySqlCommand cmdMed = new MySqlCommand(requeteMed, conn);
                MySqlDataReader readerMed = cmdMed.ExecuteReader();

                cmbCodeMed.Items.Clear();
                while (readerMed.Read())
                {
                    cmbCodeMed.Items.Add(readerMed["CodeMedecin"].ToString());
                }
                readerMed.Close();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnquit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        // Événement quand on sélectionne un code patient
        private void cmbCodePat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCodePat.SelectedIndex != -1)
            {
                try
                {
                    MySqlConnection conn = Connexion.GetConnection();
                    conn.Open();

                    string requete = "SELECT NomPatient, Sexepatient FROM Patient WHERE CodePatient = @code";
                    MySqlCommand cmd = new MySqlCommand(requete, conn);
                    cmd.Parameters.AddWithValue("@code", cmbCodePat.Text);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        textNomPat.Text = reader["NomPatient"].ToString();
                        radioTest = reader["Sexepatient"].ToString();
                        if (radioTest == "M")
                        {
                            radioM.Checked = true;
                        }else
                            radioF.Checked = true;
                        
                    }

                    reader.Close();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void cmbCodeMed_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCodeMed.SelectedIndex != -1)
            {
                try
                {
                    MySqlConnection conn = Connexion.GetConnection();
                    conn.Open();

                    string requete = "SELECT NomMedecin, SpecialiteMedecin FROM Medecin WHERE CodeMedecin = @code";
                    MySqlCommand cmd = new MySqlCommand(requete, conn);
                    cmd.Parameters.AddWithValue("@code", cmbCodeMed.Text);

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
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        // Methode pour Ajouter un RDV
        private void AddRDV()
        {
            // Vérification du code patient
            if (cmbCodePat.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un patient", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCodePat.Focus();
                return;
            }

            // Vérification du code médecin
            if (cmbCodeMed.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un médecin", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCodeMed.Focus();
                return;
            }

            //// Vérification de l'heure
            //if (timerdv.Value="")
            //{
            //    MessageBox.Show("Veuillez saisir une heure valide (HH:MM)", "Erreur",
            //        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    maskedTextHeureRDV.Focus();
            //    return;
            //}

            //// Validation de l'heure (entre 00:00 et 23:59)
            //string heure = maskedTextHeureRDV.Text;
            //string[] parties = heure.Split(':');
            //int heures = int.Parse(parties[0]);
            //int minutes = int.Parse(parties[1]);

            //if (heures > 23 || minutes > 59)
            //{
            //    MessageBox.Show("Heure invalide ! L'heure doit être entre 00:00 et 23:59", "Erreur",
            //        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    maskedTextHeureRDV.Focus();
            //    return;
            //}

            // Insertion dans la base de données
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                // 1. VÉRIFIER SI CE RDV EXISTE DÉJÀ (même patient, même médecin, même date, même heure)
                string requeteDoublon = "SELECT COUNT(*) FROM rendez_vous " +
                                        "WHERE CodePatient = @codePat " +
                                        "AND CodeMedecin = @codeMed " +
                                        "AND DateRDV = @dateRDV " +
                                        "AND HeureRDV = @heureRDV";

                MySqlCommand cmdDoublon = new MySqlCommand(requeteDoublon, conn);
                cmdDoublon.Parameters.AddWithValue("@codePat", cmbCodePat.Text);
                cmdDoublon.Parameters.AddWithValue("@codeMed", cmbCodeMed.Text);
                cmdDoublon.Parameters.AddWithValue("@dateRDV", daterdv.Value.ToString("yyyy-MM-dd"));
                cmdDoublon.Parameters.AddWithValue("@heureRDV", timerdv.Text + ":00");

                int countDoublon = Convert.ToInt32(cmdDoublon.ExecuteScalar());

                if (countDoublon > 0)
                {
                    MessageBox.Show("Ce rendez-vous existe déjà !", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    conn.Close();
                    return;
                }

                // 2. VÉRIFIER SI LE MÉDECIN EST DÉJÀ OCCUPÉ À CETTE HEURE
                string requeteConflitMedecin = "SELECT COUNT(*) FROM rendez_vous " +
                                               "WHERE CodeMedecin = @codeMed " +
                                               "AND DateRDV = @dateRDV " +
                                               "AND HeureRDV = @heureRDV";

                MySqlCommand cmdConflitMed = new MySqlCommand(requeteConflitMedecin, conn);
                cmdConflitMed.Parameters.AddWithValue("@codeMed", cmbCodeMed.Text);
                cmdConflitMed.Parameters.AddWithValue("@dateRDV", daterdv.Value.ToString("yyyy-MM-dd"));
                cmdConflitMed.Parameters.AddWithValue("@heureRDV", timerdv.Text + ":00");

                int countConflitMed = Convert.ToInt32(cmdConflitMed.ExecuteScalar());

                if (countConflitMed > 0)
                {
                    MessageBox.Show("Le médecin a déjà un rendez-vous à cette date et heure !\n\n" +
                                  "Veuillez choisir une autre heure.", "Conflit d'horaire",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    timerdv.Focus();
                    conn.Close();
                    return;
                }


                // 3. VÉRIFIER SI LE PATIENT A DÉJÀ UN RDV À CETTE HEURE (optionnel)
                string requeteConflitPatient = "SELECT COUNT(*) FROM rendez_vous " +
                                               "WHERE CodePatient = @codePat " +
                                               "AND DateRDV = @dateRDV " +
                                               "AND HeureRDV = @heureRDV";

                MySqlCommand cmdConflitPat = new MySqlCommand(requeteConflitPatient, conn);
                cmdConflitPat.Parameters.AddWithValue("@codePat", cmbCodePat.Text);
                cmdConflitPat.Parameters.AddWithValue("@dateRDV", daterdv.Value.ToString("yyyy-MM-dd"));
                cmdConflitPat.Parameters.AddWithValue("@heureRDV", timerdv.Text + ":00");

                int countConflitPat = Convert.ToInt32(cmdConflitPat.ExecuteScalar());

                if (countConflitPat > 0)
                {
                    MessageBox.Show("Ce patient a déjà un rendez-vous à cette date et heure !\n\n" +
                                  "Veuillez choisir une autre heure.", "Conflit d'horaire",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    timerdv.Focus();
                    conn.Close();
                    return;
                }


                // ========== INSERTION SI TOUT EST OK ==========
                string requete = "INSERT INTO rendez_vous (CodeMedecin, CodePatient, DateRDV, HeureRDV) " +
                                 "VALUES (@codeMed, @codePat, @dateRDV, @heureRDV)";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@codeMed", cmbCodeMed.Text);
                cmd.Parameters.AddWithValue("@codePat", cmbCodePat.Text);
                cmd.Parameters.AddWithValue("@dateRDV", daterdv.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@heureRDV", timerdv.Text + ":00"); // Format HH:MM:SS

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Rendez-vous ajouté avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);




                //string requete2 = "SELECT * FROM Medecin M, rendez_vous R, Patient P WHERE R.CodeMedecin = @codeMed " +
                //                    " AND R.HeureRDV = @timerdv AND ";
                //MySqlCommand cmd2 = new MySqlCommand(requete, conn);
                //cmd.Parameters.AddWithValue("@codeMed", cmbCodeMed.Items);
                //cmd.Parameters.AddWithValue("@timerdv", timerdv.Text);

                //MySqlDataReader reader = cmd.ExecuteReader();

                //if (reader.Read())
                //{
                //    textNomMed.Text = reader["NomMedecin"].ToString();
                //    maskedTextTel.Text = reader["TelMedecin"].ToString();
                //    dateEmbauche.Value = Convert.ToDateTime(reader["DateEmbauche"]);
                //    cmbSpecialite.Text = reader["SpecialiteMedecin"].ToString();

                //    MessageBox.Show("Médecin trouvé !", "Succès",
                //        MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
                //else
                //{
                //    MessageBox.Show("Aucun médecin trouvé avec ce code", "Attention",
                //        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //}



                // Vider les champs
                clearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton Quitter
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddrdv_Click(object sender, EventArgs e)
        {
            AddRDV();
        }
    }
}
