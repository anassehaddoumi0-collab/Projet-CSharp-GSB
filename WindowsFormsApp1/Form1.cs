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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1seconnecter_Click(object sender, EventArgs e)
        {

            BD bd = new BD();
            bd.Load();

            string type = bd.ConnexionEmploye(
                textBoxMailconn.Text,
                textBoxMdpconn.Text
            );

            if (type == "utilisateur")
            {
                UtilisateurForm f = new UtilisateurForm();
                f.Show();
                this.Hide();
            }
            else if (type == "technicien")
            {
                TechnicienForm f = new TechnicienForm();
                f.Show();
                this.Hide();
            }
            else if (type == "responsable")
            {
                TechnicienForm f = new TechnicienForm();
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Mail ou mot de passe incorrect");
            }
        }
    
    }
}
