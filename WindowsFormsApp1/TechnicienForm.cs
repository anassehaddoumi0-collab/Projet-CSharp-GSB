using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace WindowsFormsApp1
{
    public partial class TechnicienForm : Form
    {
        public TechnicienForm()
        {
            InitializeComponent();
        }

        private void buttonajoutermateriel_Click(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();

            listBoxconsultermateriel.Items.Clear();

            foreach (string materiel
            in bd.VoirMateriels())
            {
                if (materiel ==
                comboBoxconsultermat.Text)
                {
                    listBoxconsultermateriel.Items.Add(
                    materiel);
                }
            }
        }

        private void buttonconsultermateriel_Click(object sender, EventArgs e)
        {
            listBoxconsultermateriel.Items.Clear();

            listBoxconsultermateriel.Items.Add(
            comboBoxconsultermat.SelectedItem
            );

        }

        private void TechnicienForm_Load(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();
            ///:: remplissage des combo boc consulter et supprimer et liste ne foncionne pas

            BD bd = new BD();

            bd.Load();

            comboBoxconsultermat.Items.Clear();
            comboBoxsuppmateriel.Items.Clear();
            comboBoxconsulterincident.Items.Clear();

            foreach (string materiel
            in bd.VoirMateriels())
            {
                comboBoxconsultermat.Items.Add(
                materiel);

                comboBoxsuppmateriel.Items.Add(
                materiel);
            }

            foreach (string incident
            in bd.VoirIncidents())
            {
                comboBoxconsulterincident.Items.Add(
                incident);
            }
        }

        private void buttonsupprimermateriel_Click(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();

            int id =
            comboBoxsuppmateriel.SelectedIndex + 1;

            bd.SupprimerMateriel(id);

            MessageBox.Show(
            "Matériel supprimé");
        }

        private void buttonconsulterincident_Click(object sender, EventArgs e)
        {
            BD bd = new BD();
            bd.Load();

            listBoxincidentaffiche.Items.Clear();

            foreach (string incident in bd.VoirIncidents())
            {
                listBoxincidentaffiche.Items.Add(incident);
            }
        }

        private void buttonmodifieretat_Click(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();

            int id =
            comboBoxmodifierincident.SelectedIndex + 1;

            if (textBoxetattechnicien.Text ==
            "en charge")
            {
                bd.PrendreIncident(id);
            }

            else if (
            textBoxetattechnicien.Text ==
            "résolu")
            {
                bd.ResoudreIncident(id);
            }

            MessageBox.Show(
            "Etat modifié");
        }
    }
}
