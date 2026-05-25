using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Employe
    {

        private int idEmploye;
        private String type;
        private String nom;
        private String prenom;
        private String mail;




        public int IdEmploye { get => idEmploye; set => idEmploye = value; }
        public String Type { get => type; set => type = value; }
        public String Nom { get => nom; set => nom = value; }
        public String Prenom { get => prenom; set => prenom = value; }
        public String Mail { get => mail; set => mail = value; }
        public Employe(int idEmploye, string type, string nom, string prenom, string mail)
        {
            this.idEmploye = idEmploye;
            this.type = type;
            this.nom = nom;
            this.prenom = prenom;
            this.mail = mail;
        }
    }
}
