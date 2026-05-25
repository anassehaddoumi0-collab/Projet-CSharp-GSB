using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UtilisateurForm : Form
    {
        public UtilisateurForm()
        {
            InitializeComponent();
        }

        private void UtilisateurForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttondeclarerutilisateur_Click(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();

            Incident i =
            new Incident(
                0,
                textBoxtypeutili.Text,
                dateTimePicker2.Value,
                textBoxdescri.Text,
                "déclaré"
            );

            bd.AjouterIncident(i);

            MessageBox.Show(
            "Incident déclaré");
        }

        private void buttonafficheretatutilisateur_Click(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();

            label1seule.Text =
            bd.VoirIncidents(
            comboBoxincidentutilisateur.Text);
        }
    }
}
