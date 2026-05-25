using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Incident
    {
        private int idIncident;
        private string type;
        private DateTime date;
        private string description;
        private string etat;

        public int IdIncident { get => idIncident; set => idIncident = value; }
        public string Type { get => type; set => type = value; }
        public DateTime Date { get => date; set => date = value; }
        public string Description { get => description; set => description = value; }
        public string Etat { get => etat; set => etat = value; }
        public Incident(int idIncident, string type, DateTime dateIncident, string description, string etat)
        {
            this.idIncident = idIncident;
            this.type = type;
            this.date = dateIncident;
            this.description = description;
            this.etat = etat;
        }
    }
}
