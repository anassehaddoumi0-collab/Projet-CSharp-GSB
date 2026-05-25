using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Materiel
    {
        private int idMateriel;
        private string nomMat;
        private string type;
        private DateTime dateAchat;
        private string description;

        public int IdMateriel { get => idMateriel; set => idMateriel = value; }
        public string NomMat { get => nomMat; set => nomMat = value; }
        public string Type { get => type; set => type = value; }
        public DateTime DateAchat { get => dateAchat; set => dateAchat = value; }
        public string Description { get => description; set => description = value; }
        public Materiel(int idMateriel, string nomMat, string type, DateTime dateAchat, string description)
        {
            this.idMateriel = idMateriel;
            this.nomMat = nomMat;
            this.type = type;
            this.dateAchat = dateAchat;
            this.description = description;
        }
    }
}
