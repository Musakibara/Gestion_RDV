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
    public partial class FrmMedecin : Form
    {
        public FrmMedecin(string codeMed)
        {
            InitializeComponent();

            // Configuration du téléphone ICI pour être sûr
            maskedTextTel.Mask = "0000000000";
            maskedTextTel.PromptChar = '_';
            maskedTextTel.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            maskedTextTel.RejectInputOnFirstFailure = true;
            maskedTextTel.BeepOnError = true;

            // Charger les spécialités ICI pour être sûr
            cmbSpecialite.Items.Clear();
            cmbSpecialite.Items.Add("Cardiologie");
            cmbSpecialite.Items.Add("Chirurgie");
            cmbSpecialite.Items.Add("Dermatologie");
            cmbSpecialite.Items.Add("Généraliste");
            cmbSpecialite.Items.Add("Pédiatrie");
            cmbSpecialite.Items.Add("Psyschiatrie");
            cmbSpecialite.Items.Add("Allergologie");
            cmbSpecialite.Items.Add("Ophtalmologue");
            cmbSpecialite.Items.Add("Dentiste");
            
            ChargerMedecin(codeMed);
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Charger les informations d'un médecin lorsqu'on appel le formulaire a partir d'un autre
        private void ChargerMedecin(string codeMed)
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
                    textCodeMed.Text = reader["CodeMedecin"].ToString();
                    textNomMed.Text = reader["NomMedecin"].ToString();
                    maskedTextTel.Text = reader["TelMedecin"].ToString();
                    dateEmbauche.Value = Convert.ToDateTime(reader["DateEmbauche"]);
                    cmbSpecialite.Text = reader["SpecialiteMedecin"].ToString();

                    // Mettre le code en lecture seule pour éviter les modifications
                    textCodeMed.ReadOnly = true;
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du médecin : " + ex.Message);
            }
        }


        //Methode pour vider les champs du formulaire apres ajout d'un médecin
        public void ClearFields()
        {
            textCodeMed.Clear();
            textNomMed.Clear();
            maskedTextTel.Clear();
            dateEmbauche.Value = DateTime.Now;
            cmbSpecialite.SelectedIndex = -1;

            // Place le curseur dans le champ Code médecin
            textCodeMed.Focus();
        }

        //Methode pour ajouter un médecin à la base de données
        public void AddMedecinToDB()
        {
            // Insertion dans la base de données
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                // Vérifier l'unicité du code médecin
                string requeteVerif = "SELECT COUNT(*) FROM Medecin WHERE CodeMedecin = @code";
                MySqlCommand cmdVerif = new MySqlCommand(requeteVerif, conn);
                cmdVerif.Parameters.AddWithValue("@code", textCodeMed.Text);

                int count = Convert.ToInt32(cmdVerif.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Ce code médecin existe déjà !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textCodeMed.Focus();
                    conn.Close();
                    return;
                }

                // Insertion
                string requete = "INSERT INTO Medecin (CodeMedecin, NomMedecin, TelMedecin, DateEmbauche, SpecialiteMedecin) " +
                                 "VALUES (@code, @nom, @tel, @date, @specialite)";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", textCodeMed.Text);
                cmd.Parameters.AddWithValue("@nom", textNomMed.Text);
                cmd.Parameters.AddWithValue("@tel", maskedTextTel.Text);
                cmd.Parameters.AddWithValue("@date", dateEmbauche.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@specialite", cmbSpecialite.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Médecin ajouté avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearFields();
        }

        //Methoe pour rechercher un médecin dans la base de données
        public void searchMed()
        {
            
            if (textCodeMed.Text == "")
            {
                MessageBox.Show("Veuillez saisir un code médecin à chercher");
                textCodeMed.Focus();
                return;
            }

            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT * FROM Medecin WHERE CodeMedecin = @code";
                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", textCodeMed.Text);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textNomMed.Text = reader["NomMedecin"].ToString();
                    maskedTextTel.Text = reader["TelMedecin"].ToString();
                    dateEmbauche.Value = Convert.ToDateTime(reader["DateEmbauche"]);
                    cmbSpecialite.Text = reader["SpecialiteMedecin"].ToString();

                    //MessageBox.Show("Médecin trouvé !", "Succès",
                    //    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Aucun médecin trouvé avec ce code", "Attention",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        //Methode pour modifier les infos d'un médecin dans la base de données
        private void updateMed()
        {
            if (textCodeMed.Text == "")
            {
                MessageBox.Show("Veuillez chercher un médecin d'abord");
                return;
            }

            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "UPDATE Medecin SET NomMedecin = @nom, TelMedecin = @tel, " +
                                 "DateEmbauche = @date, SpecialiteMedecin = @specialite " +
                                 "WHERE CodeMedecin = @code";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", textCodeMed.Text);
                cmd.Parameters.AddWithValue("@nom", textNomMed.Text);
                cmd.Parameters.AddWithValue("@tel", maskedTextTel.Text);
                cmd.Parameters.AddWithValue("@date", dateEmbauche.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@specialite", cmbSpecialite.Text);

                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Médecin modifié avec succès !", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Aucune modification effectuée", "Attention",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        //Methoe pour supprimer un médecin de la base de données
        private void deleteMed()
        {
            if (textCodeMed.Text == "")
            {
                MessageBox.Show("Veuillez saisir un code médecin à supprimer");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Êtes-vous sûr de vouloir supprimer ce médecin ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    MySqlConnection conn = Connexion.GetConnection();
                    conn.Open();

                    string requete = "DELETE FROM Medecin WHERE CodeMedecin = @code";
                    MySqlCommand cmd = new MySqlCommand(requete, conn);
                    cmd.Parameters.AddWithValue("@code", textCodeMed.Text);

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Médecin supprimé avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnNouveau_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Aucun médecin trouvé avec ce code", "Attention",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            // Ferme uniquement le formulaire Médecin
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            // Vérifie si le champ Code médecin est vide
            if (textCodeMed.Text == "")
            {
                MessageBox.Show("Veuillez saisir le code du médecin");
                textCodeMed.Focus();
                return; // Arrête l'exécution
            }

            // Vérifie si le champ Nom est vide
            if (textNomMed.Text == "")
            {
                MessageBox.Show("Veuillez saisir le nom du médecin");
                textNomMed.Focus();
                return;
            }

            // Vérifie si le numéro de téléphone est complètement saisi
            if (!maskedTextTel.MaskFull)
            {
                MessageBox.Show("Le numéro de téléphone doit contenir 10 chiffres");
                maskedTextTel.Focus();
                return;
            }

            // Vérifie si la date d'embauche est sélectionnée (non vide)
            //if (dateEmbauche.Text == "")
            //{
            //    MessageBox.Show("Veuillez saisir la date d'embauche");
            //    dateEmbauche.Focus();
            //    return;
            //}

            // Vérifie si une spécialité est sélectionnée
            if (cmbSpecialite.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez choisir une spécialité");
                cmbSpecialite.Focus();
                return;
            }

            AddMedecinToDB();
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            searchMed();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            updateMed();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            deleteMed();
        }
    }
}
