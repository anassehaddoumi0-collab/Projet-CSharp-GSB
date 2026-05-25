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
    public partial class ResponsableForm : Form
    {
        public ResponsableForm()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
    BD bd = new BD();

    bd.Load();

    Employe emp =
    new Employe(
        comboBox1dansresponsables.SelectedIndex + 1,
        textBoxtyperesponsab2.Text,
        textBoxnomresponsable2.Text,
        textBoxpreresponsable2.Text,
        textBoxmailresponsable2.Text
    );

    bd.ModifierEmploye(emp);

    MessageBox.Show(
    "Employé modifié");
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void buttonajouterdansresponsable_Click(object sender, EventArgs e)
        {
            BD bd = new BD();
            bd.Load();

            Employe emp = new Employe(
                0,
                textBoxtyperesponsab.Text,
                textBoxnomresponsable.Text,
                textBoxprenomresponsable.Text,
                textBoxmailresponsable.Text
            );

            bd.AjouterEmploye(emp);

            MessageBox.Show("Employé ajouté");
        }

        private void ResponsableForm_Load(object sender, EventArgs e)
        {
            BD bd = new BD();

            bd.Load();

            comboBox1dansresponsables.Items.Clear();
            comboBox2.Items.Clear();

            foreach (string employe
            in bd.VoirEmployes())
            {
                comboBox1dansresponsables.Items.Add(
                employe);

                comboBox2.Items.Add(
                employe);
            }
        }

        private void buttonsupprimerdansresponsable_Click(object sender, EventArgs e)
        {
            BD bd = new BD();
            bd.Load();

            int id = comboBox2.SelectedIndex + 1;

            bd.SupprimerEmploye(id);

            MessageBox.Show("Employé supprimé");
        }
    }
}
