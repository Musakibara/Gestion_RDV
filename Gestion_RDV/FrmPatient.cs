using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_RDV
{
    
    public partial class FrmPatient : Form
    {
        private String radioTest = "";
        public FrmPatient()
        {
            InitializeComponent();
        }

        //Methode pour vider les champs du formulaire apres ou avant ajout d'un Patient
        public void ClearFields()
        {
            textCodePat.Clear();
            textNomPat.Clear();
            textAdresse.Clear();
            dateNaiss.Value = DateTime.Now;
            if (radioF.Checked)
            {
                radioF.Checked = false;
            }else
                radioM.Checked = false;

            // Place le curseur dans le champ Code Patient
            textCodePat.Focus();
        }

        // Bouton Chercher - Rechercher un patient par code
        private void search()
        {
            if (textCodePat.Text == "")
            {
                MessageBox.Show("Veuillez saisir un code patient à chercher", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textCodePat.Focus();
                return;
            }

            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "SELECT * FROM Patient WHERE CodePatient = @code";
                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", textCodePat.Text);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    textNomPat.Text = reader["NomPatient"].ToString();
                    textAdresse.Text = reader["AdressePatient"].ToString();
                    dateNaiss.Value = Convert.ToDateTime(reader["DateNaissance"]);
                    radioTest = reader["Sexepatient"].ToString();
                    if (radioTest == "F")
                    {
                        radioF.Checked = true;
                    }else
                        radioM.Checked = true;

                }
                else
                {
                    MessageBox.Show("Aucun patient trouvé avec ce code", "Attention",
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

        // Bouton Ajouter - Ajouter un nouveau patient
        private void AddPatient()
        {
            // Vérification du code patient
            if (textCodePat.Text == "")
            {
                MessageBox.Show("Veuillez saisir le code du patient", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textCodePat.Focus();
                return;
            }

            // Vérification du nom
            if (textNomPat.Text == "")
            {
                MessageBox.Show("Veuillez saisir le nom du patient", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textNomPat.Focus();
                return;
            }

            // Vérification de l'adresse
            if (textAdresse.Text == "")
            {
                MessageBox.Show("Veuillez saisir l'adresse du patient", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textAdresse.Focus();
                return;
            }

            // Vérification du sexe
            if ((!radioM.Checked) && (!radioF.Checked))
            {
                MessageBox.Show("Veuillez choisir le sexe du patient", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textAdresse.Focus();
                return;
            }

            // Insertion dans la base de données
            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                // Vérifier l'unicité du code patient
                string requeteVerif = "SELECT COUNT(*) FROM Patient WHERE CodePatient = @code";
                MySqlCommand cmdVerif = new MySqlCommand(requeteVerif, conn);
                cmdVerif.Parameters.AddWithValue("@code", textCodePat.Text);

                int count = Convert.ToInt32(cmdVerif.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Ce code patient existe déjà !", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textCodePat.Focus();
                    conn.Close();
                    return;
                }

                // Insertion
                string requete = "INSERT INTO Patient (CodePatient, NomPatient, AdressePatient, DateNaissance, Sexepatient) " +
                                 "VALUES (@code, @nom, @adresse, @dateNaissance, @sexe)";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", textCodePat.Text);
                cmd.Parameters.AddWithValue("@nom", textNomPat.Text);
                cmd.Parameters.AddWithValue("@adresse", textAdresse.Text);
                cmd.Parameters.AddWithValue("@dateNaissance", dateNaiss.Value.ToString("yyyy-MM-dd"));
                if (radioM.Checked)
                {
                    cmd.Parameters.AddWithValue("@sexe", radioM.Text);
                }else
                    cmd.Parameters.AddWithValue("@sexe", radioF.Text);


                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Patient ajouté avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Vider les champs
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton Modifier - Modifier un patient existant
        private void UpdatePat()
        {
            if (textCodePat.Text == "")
            {
                MessageBox.Show("Veuillez chercher un patient d'abord", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérifier que tous les champs sont remplis
            if (textNomPat.Text == "" || textAdresse.Text == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection conn = Connexion.GetConnection();
                conn.Open();

                string requete = "UPDATE Patient SET NomPatient = @nom, AdressePatient = @adresse, " +
                                 "DateNaissance = @dateNaissance, Sexepatient = @sexe " +
                                 "WHERE CodePatient = @code";

                MySqlCommand cmd = new MySqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@code", textCodePat.Text);
                cmd.Parameters.AddWithValue("@nom", textNomPat.Text);
                cmd.Parameters.AddWithValue("@adresse", textAdresse.Text);
                cmd.Parameters.AddWithValue("@dateNaissance", dateNaiss.Value.ToString("yyyy-MM-dd"));
                if (radioM.Checked)
                {
                    cmd.Parameters.AddWithValue("@sexe", radioM.Text);
                }
                else
                    cmd.Parameters.AddWithValue("@sexe", radioF.Text);


                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Patient modifié avec succès !", "Succès",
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
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton Supprimer - Supprimer un patient
        private void deletePat()
        {
            if (textCodePat.Text == "")
            {
                MessageBox.Show("Veuillez saisir un code patient à supprimer", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Êtes-vous sûr de vouloir supprimer ce patient ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    MySqlConnection conn = Connexion.GetConnection();
                    conn.Open();

                    string requete = "DELETE FROM Patient WHERE CodePatient = @code";
                    MySqlCommand cmd = new MySqlCommand(requete, conn);
                    cmd.Parameters.AddWithValue("@code", textCodePat.Text);

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Patient supprimé avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnNouveau_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Aucun patient trouvé avec ce code", "Attention",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (MySqlException ex)
                {
                    // Si le patient a des RDV, la suppression échouera à cause de la clé étrangère
                    if (ex.Number == 1451) // Code d'erreur MySQL pour violation de clé étrangère
                    {
                        MessageBox.Show("Impossible de supprimer ce patient car il a des rendez-vous enregistrés.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            search();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPatient();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdatePat();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            deletePat();
        }
    }
}
