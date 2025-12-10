using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WINFORMFIRSTPROJECT
{
    public partial class Form1 : Form
    {
        List<Personne>liste_personnes = new List<Personne>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        { 
            cmbClasse.SelectedIndex = 0;
            this.load_table();
        }
        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            Personne p = new Personne();

            p.Prenom = txtPrenom.Text;
            p.Nom = txtNom.Text;
            p.Age = int.Parse(txtAge.Text);

            p.Sexe = (rbFemme.Checked == true) ? "Femme" : "Homme";

            string temp = "";

            if (cbFr.Checked)
            {
                temp += " FR";
            }
            if (cbEng.Checked)
            {
                temp += " ENG";
            }
            if (cbArb.Checked)
            {
                temp += " ARB";
            }
            if (cbEsp.Checked)
            {
                temp += " ESP";
            }

            p.Langue = temp;

            p.Classe = cmbClasse.Text;

            p.Id = liste_personnes.Count + 1;
            liste_personnes.Add(p);

            MessageBox.Show("Personne ajoutée", "Enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.vider();
            this.load_table();

        }

        private void vider()
        {
            txtPrenom.Text = string.Empty;
            txtNom.Text = string.Empty;
            txtAge.Text = "";

            rbFemme.Checked = false;
            rbHomme.Checked = false;

            cbFr.Checked = false;
            cbEng.Checked = false;
            cbEsp.Checked = false;
            cbArb.Checked = false;

            cmbClasse.SelectedIndex = 0;

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.vider();
        }

        private void load_table()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = liste_personnes;
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez selectionner une personne a supprimer.",
                                "Suppression",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

        }
    }
}
